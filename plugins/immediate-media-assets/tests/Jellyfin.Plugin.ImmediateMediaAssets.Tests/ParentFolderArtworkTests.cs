using System;
using System.IO;
using Jellyfin.Plugin.ImmediateMediaAssets.Services;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Model.Entities;
using Xunit;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Tests;

public sealed class ParentFolderArtworkTests
{
    [Fact]
    public void CanApply_PlainFolderWithMovie_IsTrue()
    {
        var videoPath = CreateImageFile();
        var movie = WithImage(new Movie(), videoPath);
        var folder = new Folder();

        Assert.True(ParentFolderArtwork.CanApply(folder, movie));

        File.Delete(videoPath);
    }

    [Fact]
    public void CanApply_PlainFolderWithEpisode_IsTrue()
    {
        var videoPath = CreateImageFile();
        var episode = WithImage(new Episode(), videoPath);
        var folder = new Folder();

        Assert.True(ParentFolderArtwork.CanApply(folder, episode));

        File.Delete(videoPath);
    }

    [Fact]
    public void CanApply_PlainFolderWithGenericVideo_IsTrue()
    {
        var videoPath = CreateImageFile();
        var video = WithImage(new Video(), videoPath);
        var folder = new Folder();

        Assert.True(ParentFolderArtwork.CanApply(folder, video));

        File.Delete(videoPath);
    }

    [Fact]
    public void CanApply_FolderWithExistingImage_IsFalse()
    {
        var videoPath = CreateImageFile();
        var folderPath = CreateImageFile();
        var video = WithImage(new Video(), videoPath);
        var folder = WithImage(new Folder(), folderPath);

        Assert.False(ParentFolderArtwork.CanApply(folder, video));

        File.Delete(videoPath);
        File.Delete(folderPath);
    }

    [Fact]
    public void CanApply_LockedFolder_IsFalse()
    {
        var videoPath = CreateImageFile();
        var video = WithImage(new Video(), videoPath);
        var folder = new Folder { IsLocked = true };

        Assert.False(ParentFolderArtwork.CanApply(folder, video));

        File.Delete(videoPath);
    }

    [Fact]
    public void CanApply_CollectionFolder_IsFalse()
    {
        var videoPath = CreateImageFile();
        var video = WithImage(new Video(), videoPath);
        var libraryRoot = new CollectionFolder();

        Assert.False(ParentFolderArtwork.CanApply(libraryRoot, video));

        File.Delete(videoPath);
    }

    [Fact]
    public void CanApply_NonVideoChild_IsFalse()
    {
        var imagePath = CreateImageFile();
        var folder = new Folder();
        var child = WithImage(new Folder(), imagePath);

        Assert.False(ParentFolderArtwork.CanApply(folder, child));

        File.Delete(imagePath);
    }

    [Fact]
    public void CanApply_VideoWithMissingFile_IsFalse()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"ima-missing-{Guid.NewGuid():N}.jpg");
        var video = WithImage(new Video(), missingPath);
        var folder = new Folder();

        Assert.False(ParentFolderArtwork.CanApply(folder, video));
    }

    [Fact]
    public void CanApply_NoParent_IsFalse()
    {
        var videoPath = CreateImageFile();
        var video = WithImage(new Video(), videoPath);

        Assert.False(ParentFolderArtwork.CanApply(null, video));

        File.Delete(videoPath);
    }

    private static string CreateImageFile()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ima-{Guid.NewGuid():N}.jpg");
        File.WriteAllBytes(path, [1, 2, 3]);
        return path;
    }

    private static T WithImage<T>(T item, string path)
        where T : BaseItem
    {
        item.ImageInfos =
        [
            new ItemImageInfo
            {
                Type = ImageType.Primary,
                Path = path
            }
        ];
        return item;
    }
}
