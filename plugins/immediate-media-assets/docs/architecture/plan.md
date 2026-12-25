# Delivery plan

Last updated: 2026-12-25. Version 0.1.0.0 — first public release.

- [x] One hosted coordinator: chapters, trickplay, missing primary image and
      parent-folder poster propagation.
- [x] Library options are the only asset gate; no plugin settings. Diagnostics
      use Jellyfin's normal Serilog levels.
- [x] Unit tests and disposable-server checks for movies, TV, music videos,
      home videos/folders, mixed and audio-only libraries.
- [x] Publish 0.1.0.0 on a clean public repository with GPL-2.0.
- [x] Verify the GA path from the public repository (add repository, catalog
      install, restart, `verify` and `verify-library-types`).
- [x] Apply ASD-STE100 Simplified Technical English to public text and record
      the rule in contributor conventions.
- [ ] Third-party listing PR (`jellyfin/jellyfin.org#2148`) under review.

## Decisions

- Keep the Guid and 12.4 ABI.
- No status endpoint, readiness state, backfill or asset toggles.
- Existing images and locked items are never replaced.
