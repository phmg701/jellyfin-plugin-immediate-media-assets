using System;
using Jellyfin.Plugin.ImmediateMediaAssets.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.ImmediateMediaAssets;

/// <summary>
/// Prepares chapter images and trickplay for newly discovered videos.
/// </summary>
public sealed class Plugin : BasePlugin<PluginConfiguration>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Plugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">The application paths.</param>
    /// <param name="xmlSerializer">The XML serializer.</param>
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
    }

    /// <inheritdoc />
    public override string Name => "Immediate Media Assets";

    /// <inheritdoc />
    public override string Description => "Prepares chapter images and trickplay for new videos as soon as they are discovered.";

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("352431ee-a4a4-47c5-a608-783d1254a5ca");
}
