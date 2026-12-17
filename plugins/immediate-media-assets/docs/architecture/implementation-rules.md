# Implementation rules

Non-negotiable constraints for the minimal plugin. Keep it lean.

1. **Event handlers return immediately.** `ItemAdded` runs on the scan thread.
   Type-check, queue the id and return; never await or do I/O there.
2. **Library options are the only gate.** `EnableChapterImageExtraction` and
   `EnableTrickplayImageExtraction` are read at execution time. The plugin never
   enables, changes or defaults them; with both off it does nothing. Never call
   a manager when its option is off (it can prune existing data).
3. **Idempotent.** Duplicate events merge by item id; managers skip existing
   files/resolutions. Do not add a second detector or queue.
4. **Bounded retry.** The probe may not be finished on `ItemAdded`; retry a few
   times with a short delay, then let later events/tasks cover it.
5. **Cancellation.** `StopAsync` unsubscribes, completes the queue, cancels and
   awaits the worker.
6. **One worker, one setting.** `EnableVerboseLogging` is the only plugin
   option. Do not add asset toggles, pages or endpoints.
7. **Reuse core managers.** No direct FFmpeg, metadata scraping, transcoding or
   filesystem watcher.
8. **Artwork is missing-image only.** Use image-only `RefreshSingleItem`
   (`MetadataRefreshMode.None`, `ImageRefreshMode.FullRefresh`,
   `ReplaceAllImages=false`), gate on the primary image file and `IsLocked`,
   never replace an existing image. Copy the poster to a plain parent `Folder`
   only when eligible; never to `CollectionFolder`, series or seasons.
9. **No new assets without a scope decision.** Subtitles, metadata, segments,
   readiness and backfill are out of scope.
10. **Tests and verification.** Build warning-free, keep tests passing and run
    `testenv.ps1 verify` after event, gating or packaging changes.
11. **No plugin localization workaround.** 12.4 has no official plugin string
    API; the plugin uses English-only identity text.
