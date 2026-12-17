# Jellyfin 12 API notes

Source-verified facts from the pinned clone, not memory or 13.x.

- Source: `source/jellyfin`, branch `release-12.z`, commit `805600b`
  (`12.4.0`). Never use `master` (13.x) as an API reference for this plugin.
- .NET 10; NuGet packages `Jellyfin.Controller`/`Jellyfin.Model` `12.4.0`.

## Plugin surface

- `BasePlugin` / `BasePlugin<TConfiguration>`:
  `MediaBrowser.Common/Plugins/BasePlugin.cs`, `BasePluginOfT.cs`.
  The generic base constructor sets assembly/version attributes; the plugin
  uses an empty `PluginConfiguration`.
- `IPluginServiceRegistrator`
  (`MediaBrowser.Controller/Plugins/IPluginServiceRegistrator.cs`) is created
  with `Activator.CreateInstance`; register the hosted coordinator there.
- `IHostedService` is the server pattern for long-running subscribers.

## Library events and timing

- `ILibraryManager` exposes `ItemAdded`, `ItemUpdated` and `ItemRemoved`
  (`MediaBrowser.Controller/Library/ILibraryManager.cs:36-46`).
- `ItemAdded` is raised synchronously on the scan thread in
  `LibraryManager.CreateItems`
  (`Emby.Server.Implementations/Library/LibraryManager.cs:2504-2529`), before
  metadata probing. Only `SourceType.Library` items; handler exceptions are
  logged and swallowed.
- `ItemUpdated` is raised in `LibraryManager.UpdateItemsAsync` (`:2732-2758`)
  after the probe saves chapters/streams. Both events can fire for one item.
- Event handlers must do a type check and queue only; never await in them.

## Chapter extraction

- `IChapterManager.RefreshChapterImages(Video, IDirectoryService,
  IReadOnlyList<ChapterInfo>, bool extractImages, bool saveChapters, CancellationToken)`
  (`MediaBrowser.Controller/Chapters/IChapterManager.cs:55`).
- Implementation: `Emby.Server.Implementations/Chapters/ChapterManager.cs`.
  - Eligibility (`:73-97`): not a placeholder, library
    `EnableChapterImageExtraction` on, not a shortcut, complete media, video
    stream present.
  - If the option is off, `extractImages` is forced false (`:125-128`) and the
    manager can clear `ChapterInfo.ImagePath` (`:207-224`). Gate before calling.
  - Existing images are reused (`:156`); saves only when changed (`:232-235`).
  - Image path: `<internal metadata>/chapters/{DateModified.Ticks}_{position}.jpg`
    (`PathManager.cs:106-117`).
- `ChapterImagesTask` (`RefreshChapterImages`, daily 02:00) is the safety net.
- Use a fresh `DirectoryService(_fileSystem)` per item to avoid stale listings.

## Trickplay

- `ITrickplayManager.RefreshTrickplayDataAsync(Video, bool replace,
  LibraryOptions, CancellationToken)`
  (`MediaBrowser.Controller/Trickplay/ITrickplayManager.cs:24`); existing
  resolutions via `GetTrickplayResolutions(Guid)` (`:44`).
- Implementation: `Jellyfin.Server.Implementations/Trickplay/TrickplayManager.cs`.
  - Needs `RunTimeTicks` and media streams (`CanGenerateTrickplay`, `:637-667`).
  - With the library extraction option off it can prune data (`:306-335`).
    Gate before calling; pass `replace: false`.
  - Discovers existing tiles first (`:292-297`) and skips existing resolutions
    (`:438-448`); generation is serialised (`_resourcePool`, `:45`, `:394`).
- Scan-time provider `MediaBrowser.Providers/Trickplay/TrickplayProvider.cs`
  runs only when `ExtractTrickplayImagesDuringLibraryScan` is true and follows
  `ServerConfiguration.TrickplayOptions.ScanBehavior`
  (`TrickplayScanBehavior.Blocking`/`NonBlocking`, default `NonBlocking`).
- `TrickplayImagesTask` (`RefreshTrickplayImages`, daily 03:00) is the safety
  net; it passes `replace: false`.

## Settings and tasks

- `LibraryOptions` (`MediaBrowser.Model/Configuration/LibraryOptions.cs`):
  `EnableChapterImageExtraction` (`:51`),
  `ExtractChapterImagesDuringLibraryScan` (`:53`),
  `EnableTrickplayImageExtraction` (`:55`),
  `ExtractTrickplayImagesDuringLibraryScan` (`:57`),
  `SaveTrickplayWithMedia` (`:118`). All default false.
- Server `TrickplayOptions` (`ServerConfiguration.cs:285`, `TrickplayOptions.cs`):
  interval, widths, tile size and `ScanBehavior` (default `NonBlocking`).
- Plugin `IScheduledTask` exports are registered at startup
  (`ApplicationHost.cs:424`).
- `ILocalizationManager` has no plugin string registration API; plugin pages
  and task metadata stay English until upstream adds one.

## Test server lifecycle (12.4)

- Setup host shares the port and serves `/System/Info/Public` with
  `StartupWizardCompleted=false`; main host returns `503` until startup
  completes. Wait for `Main: Startup complete` in the log.
- Authenticating requires client metadata in the `Authorization` header
  (`MediaBrowser Client=...`), even though the endpoint is anonymous.
- Realtime monitoring is debounced by `ServerConfiguration.LibraryMonitorDelay`
  (default 60 s); the disposable harness lowers it.
- Chapter image folder: `<datadir>/metadata/library/<id[0..2]>/<id>/chapters/`.

## Local toolchain

`global.json` pins SDK `10.0.404`; `.dotnet/` and `.packages/` are git-ignored.
Use `./scripts/toolchain/dotnet.ps1` or `activate.ps1`.
