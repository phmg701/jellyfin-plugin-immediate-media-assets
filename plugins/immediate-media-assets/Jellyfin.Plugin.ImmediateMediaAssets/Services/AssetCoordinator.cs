using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Jellyfin.Plugin.ImmediateMediaAssets.Configuration;
using MediaBrowser.Controller.Chapters;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Controller.Trickplay;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.IO;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Services;

/// <summary>
/// Prepares chapter images and trickplay for newly discovered videos.
/// </summary>
/// <remarks>
/// Library options are the only gate. Item events do no I/O; one background
/// worker deduplicates items and gives the metadata probe a short chance to
/// finish before calling Jellyfin's managers.
/// </remarks>
internal sealed class AssetCoordinator : IHostedService, IDisposable
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _scanGrace = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _artworkTimeout = TimeSpan.FromMinutes(2);

    private readonly ILibraryManager _libraryManager;
    private readonly IChapterManager _chapterManager;
    private readonly ITrickplayManager _trickplayManager;
    private readonly IProviderManager _providerManager;
    private readonly IServerConfigurationManager _serverConfiguration;
    private readonly IFileSystem _fileSystem;
    private readonly Func<PluginConfiguration> _configurationProvider;
    private readonly ILogger<AssetCoordinator> _logger;
    private readonly ConcurrentDictionary<Guid, byte> _queued = new();
    private readonly ConcurrentDictionary<Guid, byte> _artworkAttempted = new();
    private readonly Channel<WorkItem> _queue = Channel.CreateUnbounded<WorkItem>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

    private readonly CancellationTokenSource _stopping = new();

    private Task? _worker;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetCoordinator"/> class.
    /// </summary>
    /// <param name="libraryManager">The library manager.</param>
    /// <param name="chapterManager">The chapter manager.</param>
    /// <param name="trickplayManager">The trickplay manager.</param>
    /// <param name="providerManager">The provider manager.</param>
    /// <param name="serverConfiguration">The server configuration.</param>
    /// <param name="fileSystem">The file system.</param>
    /// <param name="configurationProvider">Provides the current plugin configuration.</param>
    /// <param name="logger">The logger.</param>
    public AssetCoordinator(
        ILibraryManager libraryManager,
        IChapterManager chapterManager,
        ITrickplayManager trickplayManager,
        IProviderManager providerManager,
        IServerConfigurationManager serverConfiguration,
        IFileSystem fileSystem,
        Func<PluginConfiguration> configurationProvider,
        ILogger<AssetCoordinator> logger)
    {
        _libraryManager = libraryManager;
        _chapterManager = chapterManager;
        _trickplayManager = trickplayManager;
        _providerManager = providerManager;
        _serverConfiguration = serverConfiguration;
        _fileSystem = fileSystem;
        _configurationProvider = configurationProvider;
        _logger = logger;
    }

    private bool Verbose => _configurationProvider().EnableVerboseLogging;

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _libraryManager.ItemAdded += OnItemChanged;
        _libraryManager.ItemUpdated += OnItemChanged;
        _worker = RunAsync(_stopping.Token);
        _logger.LogInformation("Immediate asset coordinator started.");
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _libraryManager.ItemAdded -= OnItemChanged;
        _libraryManager.ItemUpdated -= OnItemChanged;
        _queue.Writer.TryComplete();
        await _stopping.CancelAsync().ConfigureAwait(false);

        if (_worker is not null)
        {
            try
            {
                await _worker.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown.
            }
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _stopping.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void OnItemChanged(object? sender, ItemChangeEventArgs e)
    {
        try
        {
            if (e.Item is Video video && _queued.TryAdd(video.Id, 0))
            {
                _queue.Writer.TryWrite(new WorkItem(video.Id, 0));
                if (Verbose)
                {
                    _logger.LogDebug("Queued {ItemName} ({ItemId}) for immediate assets.", video.Name, video.Id);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to queue an item for immediate asset work.");
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (await _queue.Reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
            {
                while (_queue.Reader.TryRead(out var work))
                {
                    var keepQueued = false;
                    try
                    {
                        var retry = await PrepareAsync(work.ItemId, cancellationToken).ConfigureAwait(false);
                        if (retry && work.Attempt + 1 < MaxAttempts)
                        {
                            await Task.Delay(_retryDelay, cancellationToken).ConfigureAwait(false);
                            keepQueued = _queue.Writer.TryWrite(new WorkItem(work.ItemId, work.Attempt + 1));
                        }
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Asset work failed for {ItemId}.", work.ItemId);
                    }
                    finally
                    {
                        if (!keepQueued)
                        {
                            _queued.TryRemove(work.ItemId, out _);
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected during shutdown.
        }
    }

    private async Task<bool> PrepareAsync(Guid itemId, CancellationToken cancellationToken)
    {
        if (_libraryManager.GetItemById(itemId) is not Video video)
        {
            return false;
        }

        var libraryOptions = _libraryManager.GetLibraryOptions(video);
        if (libraryOptions is null)
        {
            return false;
        }

        var kinds = AssetPolicyResolver.Resolve(libraryOptions, video);
        if (Verbose)
        {
            _logger.LogDebug(
                "Preparing {ItemName} ({ItemId}): {Kinds}.",
                video.Name,
                video.Id,
                kinds);
        }

        var retry = false;

        if ((kinds & AssetKinds.Chapters) != 0)
        {
            retry |= await PrepareChaptersAsync(video, cancellationToken).ConfigureAwait(false);
        }

        if ((kinds & AssetKinds.Trickplay) != 0)
        {
            retry |= await PrepareTrickplayAsync(video, libraryOptions, cancellationToken).ConfigureAwait(false);
        }

        if ((kinds & AssetKinds.Artwork) != 0)
        {
            retry |= await PrepareArtworkAsync(video, cancellationToken).ConfigureAwait(false);
        }

        return retry;
    }

    private async Task<bool> PrepareChaptersAsync(Video video, CancellationToken cancellationToken)
    {
        var chapters = _chapterManager.GetChapters(video.Id);
        if (chapters.Count == 0)
        {
            if (Verbose)
            {
                _logger.LogDebug("No chapters yet for {ItemName} ({ItemId}); retrying.", video.Name, video.Id);
            }

            return true;
        }

        if (Verbose)
        {
            _logger.LogDebug("Found {Count} chapter(s) for {ItemName} ({ItemId}).", chapters.Count, video.Name, video.Id);
        }

        var success = await _chapterManager
            .RefreshChapterImages(
                video,
                new DirectoryService(_fileSystem),
                chapters,
                true,
                true,
                cancellationToken)
            .ConfigureAwait(false);

        if (!success)
        {
            _logger.LogWarning(
                "Chapter image extraction failed for {ItemName} ({ItemId}); the scheduled task will retry.",
                video.Name,
                video.Id);
        }
        else if (Verbose)
        {
            _logger.LogDebug("Chapter images ready for {ItemName} ({ItemId}).", video.Name, video.Id);
        }

        return false;
    }

    private async Task<bool> PrepareTrickplayAsync(
        Video video,
        LibraryOptions libraryOptions,
        CancellationToken cancellationToken)
    {
        if (!video.RunTimeTicks.HasValue || video.GetMediaStreams().Count == 0)
        {
            if (Verbose)
            {
                _logger.LogDebug("Probe not ready for {ItemName} ({ItemId}); retrying trickplay.", video.Name, video.Id);
            }

            return true;
        }

        if ((await _trickplayManager.GetTrickplayResolutions(video.Id).ConfigureAwait(false)).Count > 0)
        {
            if (Verbose)
            {
                _logger.LogDebug("Trickplay already exists for {ItemName} ({ItemId}).", video.Name, video.Id);
            }

            return false;
        }

        if (libraryOptions.ExtractTrickplayImagesDuringLibraryScan
            && _serverConfiguration.Configuration.TrickplayOptions.ScanBehavior == TrickplayScanBehavior.NonBlocking)
        {
            await Task.Delay(_scanGrace, cancellationToken).ConfigureAwait(false);
            if ((await _trickplayManager.GetTrickplayResolutions(video.Id).ConfigureAwait(false)).Count > 0)
            {
                return false;
            }
        }

        if (Verbose)
        {
            _logger.LogDebug("Requesting trickplay for {ItemName} ({ItemId}).", video.Name, video.Id);
        }

        await _trickplayManager
            .RefreshTrickplayDataAsync(video, false, libraryOptions, cancellationToken)
            .ConfigureAwait(false);
        return false;
    }

    private async Task<bool> PrepareArtworkAsync(Video video, CancellationToken cancellationToken)
    {
        if (video.IsLocked)
        {
            return false;
        }

        if (ParentFolderArtwork.HasPrimaryImage(video))
        {
            await ApplyPosterToParentFolderAsync(video, cancellationToken).ConfigureAwait(false);
            if (Verbose)
            {
                _logger.LogDebug(
                    "Primary image not needed for {ItemName} ({ItemId}).",
                    video.Name,
                    video.Id);
            }

            return false;
        }

        if (!video.DefaultVideoStreamIndex.HasValue)
        {
            if (Verbose)
            {
                _logger.LogDebug(
                    "Probe not ready for {ItemName} ({ItemId}); retrying primary image.",
                    video.Name,
                    video.Id);
            }

            return true;
        }

        if (!_artworkAttempted.TryAdd(video.Id, 0))
        {
            return false;
        }

        if (Verbose)
        {
            _logger.LogDebug(
                "Requesting a primary image for {ItemName} ({ItemId}).",
                video.Name,
                video.Id);
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_artworkTimeout);

        // Image FullRefresh runs dynamic providers (Screen Grabber) even for
        // already-refreshed items. ReplaceAllImages stays false, so existing
        // images are never replaced.
        var options = new MetadataRefreshOptions(new DirectoryService(_fileSystem))
        {
            MetadataRefreshMode = MetadataRefreshMode.None,
            ImageRefreshMode = MetadataRefreshMode.FullRefresh,
            ReplaceAllImages = false,
            IsAutomated = true
        };

        try
        {
            await _providerManager
                .RefreshSingleItem(video, options, timeoutCts.Token)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(
                "Primary image refresh timed out for {ItemName} ({ItemId}).",
                video.Name,
                video.Id);
            return false;
        }

        var refreshed = _libraryManager.GetItemById(video.Id) as Video;
        if (refreshed is not null && ParentFolderArtwork.HasPrimaryImage(refreshed))
        {
            if (Verbose)
            {
                _logger.LogDebug("Primary image ready for {ItemName} ({ItemId}).", video.Name, video.Id);
            }

            await ApplyPosterToParentFolderAsync(refreshed, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _logger.LogWarning(
                "No primary image was produced for {ItemName} ({ItemId}); the scan can retry later.",
                video.Name,
                video.Id);
        }

        return false;
    }

    private async Task ApplyPosterToParentFolderAsync(Video video, CancellationToken cancellationToken)
    {
        var parent = _libraryManager.GetItemById(video.ParentId);
        if (parent is not Folder folder || !ParentFolderArtwork.CanApply(parent, video))
        {
            return;
        }

        var source = video.PrimaryImagePath;
        var folderPath = folder.GetInternalMetadataPath();
        Directory.CreateDirectory(folderPath);
        var destination = Path.Combine(folderPath, Path.GetFileName(source));
        File.Copy(source, destination, true);

        folder.SetImagePath(ImageType.Primary, 0, _fileSystem.GetFileSystemInfo(destination));
        await _libraryManager
            .UpdateItemAsync(folder, folder.GetParent(), ItemUpdateType.ImageUpdate, cancellationToken)
            .ConfigureAwait(false);

        if (Verbose)
        {
            _logger.LogDebug(
                "Primary image copied to folder {FolderName} ({FolderId}).",
                folder.Name,
                folder.Id);
        }
    }

    private sealed record WorkItem(Guid ItemId, int Attempt);
}
