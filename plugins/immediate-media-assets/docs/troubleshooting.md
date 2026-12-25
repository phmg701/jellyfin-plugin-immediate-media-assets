# Troubleshooting

## Enable diagnostics

The plugin has **no settings**. Its per-item lines are `Debug` lines. Jellyfin Serilog controls them through `<Jellyfin config dir>/logging.json`.

Set all levels to `Debug`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug"
    }
  }
}
```

Or add an override for the plugin namespace. Do not change other lines of the file:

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

`logging.json` reloads during operation. A restart is not necessary.

Lines to find:

| Line | Meaning |
| --- | --- |
| `Immediate asset coordinator started.` | The plugin loaded. |
| `Queued "<name>" (<id>) for immediate assets.` | The plugin received a library video event. |
| `Preparing "<name>" (<id>): ...` | The worker found the item and the library options. |
| `Primary image ready ...` / `Primary image copied to folder ...` | The plugin filled the poster or updated the folder tile. |
| `Chapter images ready ...` | The chapter extraction finished. |
| `Requesting trickplay ...` | No trickplay resolution is present. The plugin requested trickplay. |
| `Warning: No primary image was produced ...` | The Jellyfin image providers returned no image. |
| `Warning: Chapter image extraction failed ...` | The chapter manager failed. The Jellyfin scheduled task can retry. |
| `Error: Asset work failed for <id>.` | The worker gave an unexpected exception. Read the stack trace. |

## No assets appear

1. Make sure that the plugin is enabled and logs `Immediate asset coordinator started.`
2. In the library settings, enable **Extract chapter images** or **Extract trickplay images**. For posters, check the per-type **Image fetchers**, for example `Embedded Image Extractor` and `Screen Grabber`.
3. Enable **"real-time monitoring"** for immediate discovery. Without it, new files wait until the next library scan.
4. The plugin uses events. It does not backfill items in the library. Run a library scan or refresh metadata on those items.

## Poster is missing

- The plugin only fills a **missing** primary image. It does not replace artwork that it finds and it skips locked items.
- In a folder-based library, the library browser shows the **Folder** item. The plugin copies the child poster to a plain parent `Folder` when that item has no image. The plugin does not change `CollectionFolder`, Series and Season items.
- If the logs show `No primary image was produced`, the Jellyfin image providers failed or are off for that item type.
- A new poster can wait until the media probe finishes for large files. Refresh the client caches.

## Chapter images are missing

Check the file chapters:

```powershell
ffprobe -v error -show_chapters -of json "path\to\video.mp4"
```

An empty `chapters` array shows that the file has no chapters to extract. The plugin logs `No chapters yet ... retrying.` and then skips the item. Use a file with chapters or add chapters to the file.

## Trickplay is missing

- Enable **Extract trickplay images** on the library. Server → Playback → Trickplay controls the interval and width.
- The plugin skips trickplay resolutions that it finds. Jellyfin can generate trickplay during the library scan when **Extract trickplay images during the library scan** is enabled.

## Jellyfin core lines

- `"<library>" will be refreshed.` — Jellyfin's `LibraryMonitor` refreshes the library root when you add a subfolder. Jellyfin core creates this line. The plugin does not.
- `Error in "Probe Provider" ... ffprobe failed - streams and format are both null.` — FFprobe cannot read that media file. Jellyfin retries when the library refreshes. Replace the file or remove it.

## Check in the disposable environment

```powershell
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
```

`verify-library-types` covers movies, TV, music videos, home videos, folder posters, mixed libraries and audio-only libraries.
