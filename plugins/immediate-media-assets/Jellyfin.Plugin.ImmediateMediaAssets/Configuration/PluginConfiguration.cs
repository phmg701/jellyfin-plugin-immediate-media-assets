using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Configuration;

/// <summary>
/// The only plugin setting: opt-in per-item debug logging.
/// </summary>
public sealed class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>
    /// Gets or sets a value indicating whether per-item decisions are logged at
    /// Debug level. Library options remain the only asset gate.
    /// </summary>
    public bool EnableVerboseLogging { get; set; }
}
