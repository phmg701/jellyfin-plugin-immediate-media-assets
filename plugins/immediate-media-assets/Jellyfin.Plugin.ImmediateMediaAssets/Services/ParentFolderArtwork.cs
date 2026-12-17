using System.IO;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Services;

/// <summary>
/// Shared poster-file checks and parent-folder eligibility for folder-based
/// libraries.
/// </summary>
internal static class ParentFolderArtwork
{
    /// <summary>
    /// Returns whether a video's poster should be copied to its parent folder.
    /// Only plain Folder items (as created for folder-based libraries) qualify;
    /// CollectionFolder, Series, Season and other folder subtypes are left alone.
    /// </summary>
    /// <param name="parent">The candidate parent item.</param>
    /// <param name="video">The video that owns the poster.</param>
    /// <returns><c>true</c> when the poster may be copied.</returns>
    public static bool CanApply(BaseItem? parent, BaseItem video)
        => parent is Folder folder
            && video is Video
            && folder.GetType() == typeof(Folder)
            && !folder.IsLocked
            && !HasPrimaryImage(folder)
            && HasPrimaryImage(video);

    /// <summary>
    /// Checks that a registered primary image file actually exists on disk.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns><c>true</c> when the primary image is registered and present.</returns>
    public static bool HasPrimaryImage(BaseItem item)
    {
        var path = item.PrimaryImagePath;
        return item.HasImage(ImageType.Primary)
            && !string.IsNullOrEmpty(path)
            && File.Exists(path);
    }
}
