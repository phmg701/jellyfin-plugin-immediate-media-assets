# Troubleshooting

## Enable diagnostics

The plugin has **no settings**. Its per-item messages are `Debug` lines, filtered
by Jellyfin's normal Serilog configuration in
`<Jellyfin config dir>/logging.json`.

Enable everything globally:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug"
    }
  }
}
```

Or enable only the plugin namespace, keeping the rest of the file unchanged:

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

`logging.json` reloads at runtime; no restart is required.

Useful lines:

| Line | Meaning |
| --- | --- |
| `Immediate asset coordinator started.` | Plugin loaded successfully. |
| `Queued "<name>" (<id>) for immediate assets.` | A library video event was received. |
| `Preparing "<name>" (<id>): ...` | The worker resolved the item and library options. |
| `Primary image ready ...` / `Primary image copied to folder ...` | Poster filled and folder tile updated. |
| `Chapter images ready ...` | Chapter extraction completed. |
| `Requesting trickplay ...` | No existing resolutions; trickplay requested. |
| `Warning: No primary image was produced ...` | Jellyfin's image providers returned nothing. |
| `Warning: Chapter image extraction failed ...` | Chapter manager failed; core task will retry. |
| `Error: Asset work failed for <id>.` | Unexpected worker exception; see stack trace. |

## Nothing happens

1. Confirm the plugin is enabled and logs `Immediate asset coordinator started.`
2. In the library settings, enable **Extract chapter images** and/or
   **Extract trickplay images**; for posters, check the per-type **Image
   fetchers** (for example `Embedded Image Extractor` and `Screen Grabber`).
3. Enable **real-time monitoring** for immediate discovery. Without it, new files
   wait until the next library scan.
4. The plugin is event-driven: existing items are not backfilled. Run a library
   scan or refresh metadata on old items once.

## Poster is missing

- The plugin only fills a **missing** primary image. It never replaces existing
  artwork and skips locked items.
- For a folder-based library the library browser shows the **Folder** item; the
  plugin copies the child poster to a plain parent `Folder` when it has no image.
  `CollectionFolder`, Series and Season items are left to Jellyfin metadata.
- If logs say `No primary image was produced`, Jellyfin's configured image
  providers failed or are disabled for that item type.
- New posters can take until the media probe finishes (or longer for large
  files). Client-side caches may need a refresh.

## Chapter images are missing

Check whether the file actually contains chapters:

```powershell
ffprobe -v error -show_chapters -of json "path\to\video.mp4"
```

An empty `chapters` array means there is nothing to extract; the plugin logs
`No chapters yet ... retrying.` and then skips. Re-encode with chapters or use a
file that has them.

## Trickplay is missing

- Requires **Extract trickplay images** on the library; Server → Playback →
  Trickplay controls interval, widths and scan behaviour.
- Existing resolutions are skipped. Core may already generate trickplay during
  the scan when **Extract trickplay images during the library scan** is enabled.

## Confusing core messages

- `"<library>" will be refreshed.` — Jellyfin's `LibraryMonitor` refreshes the
  library root when a new subfolder is added; this is core behavior, not the
  plugin.
- `Error in "Probe Provider" ... ffprobe failed - streams and format are both
  null.` — that media file is corrupt/unreadable to FFprobe. Core retries when
  the library refreshes; replace or remove the file.

## Reproduce in the disposable environment

```powershell
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
```

`verify-library-types` covers movies, TV, music videos, home videos/folders,
mixed libraries and audio-only libraries.
