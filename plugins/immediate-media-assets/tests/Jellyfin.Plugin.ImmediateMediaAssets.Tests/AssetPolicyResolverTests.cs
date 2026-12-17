using Jellyfin.Plugin.ImmediateMediaAssets.Services;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Entities;
using Xunit;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Tests;

public sealed class AssetPolicyResolverTests
{
    [Fact]
    public void Resolve_UsesLibraryOptionsAsTheOnlyGate()
    {
        var options = new LibraryOptions
        {
            EnableChapterImageExtraction = true,
            EnableTrickplayImageExtraction = false
        };

        Assert.Equal(AssetKinds.Chapters, AssetPolicyResolver.Resolve(options));
    }

    [Fact]
    public void Resolve_AllowsTrickplayWhenLibraryAllowsIt()
    {
        var options = new LibraryOptions
        {
            EnableTrickplayImageExtraction = true
        };

        Assert.Equal(AssetKinds.Trickplay, AssetPolicyResolver.Resolve(options));
    }

    [Fact]
    public void Resolve_AllowsNothingWhenLibraryOptionsAreOff()
    {
        Assert.Equal(AssetKinds.None, AssetPolicyResolver.Resolve(new LibraryOptions()));
    }

    [Fact]
    public void Resolve_AllowsArtworkByDefaultForMovieEpisodeAndVideo()
    {
        Assert.Equal(
            AssetKinds.Artwork,
            AssetPolicyResolver.Resolve(new LibraryOptions(), new Movie()));
        Assert.Equal(
            AssetKinds.Artwork,
            AssetPolicyResolver.Resolve(new LibraryOptions(), new Episode()));
        Assert.Equal(
            AssetKinds.Artwork,
            AssetPolicyResolver.Resolve(new LibraryOptions(), new Video()));
    }

    [Fact]
    public void Resolve_RespectsDisabledPrimaryImageTypeOption()
    {
        var options = new LibraryOptions
        {
            TypeOptions =
            [
                new TypeOptions
                {
                    Type = nameof(Movie),
                    ImageOptions =
                    [
                        new ImageOption { Type = ImageType.Primary, Limit = 0 }
                    ]
                }
            ]
        };

        Assert.Equal(AssetKinds.None, AssetPolicyResolver.Resolve(options, new Movie()));
    }
}
