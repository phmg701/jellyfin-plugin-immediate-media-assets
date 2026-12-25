# Design

Status: **0.1.0 minimal plugin**, released publicly as `v0.1.0.0` and verified
on a disposable Jellyfin 12.4 instance.

## Goals

- Prepare a missing primary image, chapter images and trickplay shortly after a
  video is discovered, so new media is recognizable at a glance and complete
  when opened.
- Never block or slow a library scan.
- Reuse Jellyfin's managers; never call FFmpeg directly.
- No plugin settings, status endpoint, readiness state or backfill task.
  Diagnostics use Jellyfin's normal Serilog levels (`Debug` lines).
- Never enable, change or default a library option.

## Non-goals

Media segments, subtitles, metadata repair/reporting, a filesystem watcher,
changing library options and transcoding. Jellyfin's scheduled tasks remain the
safety net.

## Components

| Component | Responsibility |
| --- | --- |
| `Plugin` | Identity only (`Guid` unchanged), no settings page. |
| `PluginServiceRegistrator` | Registers one hosted service. |
| `AssetCoordinator` | Events, dedupe, one worker, short retry, manager calls. |
| `AssetPolicyResolver` | Maps library options to artwork/chapters/trickplay. |

## Flow

1. `ItemAdded`/`ItemUpdated` fires. The handler queues `Video` ids and returns.
2. One worker re-resolves the item and reads fresh `LibraryOptions`.
3. Chapters: wait briefly for `GetChapters`, then call
   `IChapterManager.RefreshChapterImages(..., saveChapters: true)`.
4. Trickplay: wait briefly for runtime and streams, skip existing resolutions,
   allow 2 s grace for non-blocking scan generation, then call
   `ITrickplayManager.RefreshTrickplayDataAsync(..., replace: false, ...)`.
5. Artwork: if there is no primary image and the item is unlocked, call
   `IProviderManager.RefreshSingleItem` with metadata mode `None`, image mode
   `FullRefresh` and no replacement. Re-check and warn if no image was produced.
   For plain folder items (folder-based libraries), copy the poster to the
   folder when it has no image and is unlocked.
6. Up to 3 attempts at 2 s cover the probe; failures are logged at `Warning`
   and core tasks retry later.

Library options (including per-type image options) are the only enable gate.
Server `TrickplayOptions` control interval, widths and scan behaviour.

## Validation

Unit tests cover identity and option gating. `testenv.ps1 verify` publishes a
unique chaptered probe and asserts four chapter images and trickplay tiles.
