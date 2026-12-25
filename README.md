# Immediate Media Assets

A Jellyfin 12.4 plugin that prepares a poster, chapter images and trickplay previews for new videos.

![Library view with generated posters](plugins/immediate-media-assets/docs/releases/screenshots/06-library-browse.jpg)

## Features

- Fills a missing **primary image** (poster) for a new video.
- In folder-based libraries, copies the poster to the parent **Folder**. The folder tile then shows the contents.
- Starts **chapter images** and **trickplay previews** after discovery. The plugin does not wait for nightly tasks.
- Does not replace an image that it finds. Does not change locked items.

## Requirements

In the library settings, enable **chapter images** or **trickplay**, and enable **"real-time monitoring"** for immediate discovery. The plugin does not turn these options on and does not change them. Library options are the only enable gate.

Primary images use the image providers that you configure in Jellyfin, for example **Embedded Image Extractor** and **Screen Grabber**. Server → Playback → Trickplay controls the preview interval and size.

## Diagnostics

The plugin has no settings. Its per-item `Debug` lines follow the Jellyfin Serilog configuration. Set `MinimumLevel.Default` to `Debug`, or add an override for the plugin namespace in `logging.json`:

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

Read the [diagnostic guide](plugins/immediate-media-assets/docs/troubleshooting.md) for the usual causes of a missing poster, chapter image or trickplay preview.

## Install

1. Download the zip from the [latest release](https://github.com/phmg701/jellyfin-plugin-immediate-media-assets/releases/latest).
2. Stop Jellyfin. Extract the zip into `<Jellyfin data>/plugins/`. Keep the versioned folder.
3. Start Jellyfin. Enable the plugin in Dashboard → Plugins.

A manual install shows a repository details error. This error has no effect on the plugin. Add this repository's `manifest.json` as a Jellyfin plugin repository to remove the error.

The plugin requires Jellyfin 12.4. The plugin Guid stays the same across releases. Updates keep your install.

## Screenshots and docs

[Release notes and screenshots](plugins/immediate-media-assets/docs/releases/0.1.0.md) ·
[Design](plugins/immediate-media-assets/docs/architecture/design.md) ·
[Test environment](plugins/immediate-media-assets/docs/testing/test-environment.md) ·
[Release procedure](plugins/immediate-media-assets/docs/operations/release.md) ·
[AGENTS.md](AGENTS.md).

## License

GPL-2.0. Read [`LICENSE`](LICENSE).

For developers:

```powershell
./scripts/toolchain/dotnet.ps1 test plugins/immediate-media-assets/Jellyfin.Plugin.ImmediateMediaAssets.slnx
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
```
