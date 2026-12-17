using System;
using Jellyfin.Plugin.ImmediateMediaAssets.Configuration;
using Jellyfin.Plugin.ImmediateMediaAssets.Services;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.ImmediateMediaAssets;

/// <summary>
/// Registers the plugin's background coordinator.
/// </summary>
public sealed class PluginServiceRegistrator : IPluginServiceRegistrator
{
    /// <inheritdoc />
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddSingleton<Func<PluginConfiguration>>(
            _ => static () => Plugin.Instance?.Configuration ?? new PluginConfiguration());
        serviceCollection.AddHostedService<AssetCoordinator>();
    }
}
