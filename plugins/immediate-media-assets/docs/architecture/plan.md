# Delivery plan

Last updated: 2026-12-17. Version 0.1.0.0 — first public release.

- [x] One hosted coordinator: chapters, trickplay, missing primary image and
      parent-folder poster propagation.
- [x] Library options are the only asset gate; no plugin settings. Diagnostics
      use Jellyfin's normal Serilog levels.
- [x] Unit tests and disposable-server checks for movies, TV, music videos,
      home videos/folders, mixed and audio-only libraries.
- [ ] Publish 0.1.0.0 cleanly after the private archive is separated.

## Decisions

- Keep the Guid and 12.4 ABI.
- No status endpoint, readiness state, backfill or asset toggles.
- Existing images and locked items are never replaced.
