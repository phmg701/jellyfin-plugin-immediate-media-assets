using System;

namespace Jellyfin.Plugin.ImmediateMediaAssets.Services;

/// <summary>
/// The playback assets this plugin prepares.
/// </summary>
[Flags]
internal enum AssetKinds
{
    /// <summary>
    /// No asset.
    /// </summary>
    None = 0,

    /// <summary>
    /// Chapter thumbnails.
    /// </summary>
    Chapters = 1,

    /// <summary>
    /// Trickplay scrubbing previews.
    /// </summary>
    Trickplay = 2,

    /// <summary>
    /// Missing primary artwork.
    /// </summary>
    Artwork = 4,

    /// <summary>
    /// Every supported asset.
    /// </summary>
    All = Chapters | Trickplay | Artwork
}
