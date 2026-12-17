# Immediate Media Assets

A tiny Jellyfin 12.4 plugin that makes new media ready as soon as it appears: a
poster, chapter thumbnails and trickplay previews.

![Library browsing with generated posters](plugins/immediate-media-assets/docs/releases/screenshots/06-library-browse.jpg)

## What it does

- Fills a missing **primary image** (poster) for a new video.
- In folder-based libraries, gives the parent **Folder** the same poster so the
  tile in library browsing shows what is inside.
- Generates **chapter images** and **trickplay previews** shortly after
  discovery, instead of waiting for nightly tasks.
- Never replaces existing images and never touches locked items.

## Requirements

In the library settings, enable **chapter images** and/or **trickplay** and
enable **real-time monitoring** for immediate discovery. The plugin never turns
these options on or changes them; library options are the only enable gate.

Primary images use Jellyfin's configured image providers (for example
**Embedded Image Extractor** and **Screen Grabber**). Server → Playback →
Trickplay controls preview size and timing.

## Logging and troubleshooting

There are no plugin settings. Per-item Debug lines follow Jellyfin's normal
logging config: set `MinimumLevel.Default` to `Debug` globally, or override just
the plugin namespace in `logging.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Override": {
        "Jellyfin.Plugin.ImmediateMediaAssets": "Debug"
      }
    }
  }
}
```

See [troubleshooting](plugins/immediate-media-assets/docs/troubleshooting.md) for
common causes when a poster, chapter image or trickplay preview is missing.

## Install

1. Download the zip from the [latest release](https://github.com/phmg701/jellyfin-plugin-immediate-media-assets/releases/latest).
2. Stop Jellyfin and unzip it into `<Jellyfin data>/plugins/`, keeping the versioned folder.
3. Start Jellyfin and enable it in Dashboard → Plugins.

A manually installed plugin shows "An error occurred while getting the plugin
details from the repository" because it was not installed from a catalogue. It
is harmless; adding this repository's `manifest.json` as a Jellyfin plugin
repository removes the warning.

Requires Jellyfin 12.4. The plugin Guid is unchanged, so upgrades keep working.

## Screenshots and docs

[Release notes and screenshots](plugins/immediate-media-assets/docs/releases/0.1.0.md) ·
[Design](plugins/immediate-media-assets/docs/architecture/design.md) ·
[Testing](plugins/immediate-media-assets/docs/testing/test-environment.md) ·
[Releasing](plugins/immediate-media-assets/docs/operations/release.md) ·
[AGENTS.md](AGENTS.md).

## License

GPL-2.0. See [`LICENSE`](LICENSE).

For developers:

```powershell
./scripts/toolchain/dotnet.ps1 test plugins/immediate-media-assets/Jellyfin.Plugin.ImmediateMediaAssets.slnx
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
```
