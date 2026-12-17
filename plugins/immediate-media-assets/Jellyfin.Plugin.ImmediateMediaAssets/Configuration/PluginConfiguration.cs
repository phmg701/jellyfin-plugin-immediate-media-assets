using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Configuration;

/// <summary>
/// Empty configuration required by the plugin base class. The plugin has no
/// settings; library options are the only policy source.
/// </summary>
public sealed class PluginConfiguration : BasePluginConfiguration
{
}
