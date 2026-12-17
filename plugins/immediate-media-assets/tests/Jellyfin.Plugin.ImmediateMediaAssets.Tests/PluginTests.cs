using System;
using Jellyfin.Plugin.ImmediateMediaAssets.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Model.Serialization;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Tests;

public sealed class PluginTests
{
    [Fact]
    public void Plugin_HasStableIdentity()
    {
        var paths = Mock.Of<IApplicationPaths>(x => x.PluginsPath == "plugins");
        var plugin = new Plugin(paths, Mock.Of<IXmlSerializer>());

        Assert.Equal("Immediate Media Assets", plugin.Name);
        Assert.Equal(Guid.Parse("352431ee-a4a4-47c5-a608-783d1254a5ca"), plugin.Id);
        Assert.False(new PluginConfiguration().EnableVerboseLogging);
    }
}
