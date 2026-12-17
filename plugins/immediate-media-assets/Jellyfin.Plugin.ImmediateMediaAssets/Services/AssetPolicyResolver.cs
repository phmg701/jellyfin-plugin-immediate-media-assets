using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Services;

/// <summary>
/// Maps Jellyfin library options to the work the plugin may do.
/// </summary>
internal static class AssetPolicyResolver
{
    /// <summary>
    /// Resolves the allowed assets. Library options are the only policy source.
    /// </summary>
    /// <param name="libraryOptions">The library options.</param>
    /// <param name="item">The item, when its type options matter.</param>
    /// <returns>The allowed assets.</returns>
    public static AssetKinds Resolve(LibraryOptions libraryOptions, BaseItem? item = null)
    {
        var kinds = AssetKinds.None;
        if (libraryOptions.EnableChapterImageExtraction)
        {
            kinds |= AssetKinds.Chapters;
        }

        if (libraryOptions.EnableTrickplayImageExtraction)
        {
            kinds |= AssetKinds.Trickplay;
        }

        if (item is not null)
        {
            var typeOptions = libraryOptions.GetTypeOptions(item.GetType().Name);
            if (typeOptions is null || typeOptions.IsEnabled(ImageType.Primary))
            {
                kinds |= AssetKinds.Artwork;
            }
        }

        return kinds;
    }
}
