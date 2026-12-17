# Documentation

The repository root is a container for plugins. Shared reference material lives
here; each plugin owns its architecture, testing, operations and release notes
under [`plugins/`](../plugins/).

- **Shared reference**
  - [`conventions.md`](conventions.md) — official sources, coding style, logging
    rules summarised by `AGENTS.md`.
  - [`reference/jellyfin-12-api-notes.md`](reference/jellyfin-12-api-notes.md) —
    source-verified Jellyfin 12.4 facts.
- **Plugins**
  - [`plugins/immediate-media-assets/`](../plugins/immediate-media-assets/) —
    shipped plugin. Architecture:
    [`design.md`](../plugins/immediate-media-assets/docs/architecture/design.md),
    [`plan.md`](../plugins/immediate-media-assets/docs/architecture/plan.md),
    [`implementation-rules.md`](../plugins/immediate-media-assets/docs/architecture/implementation-rules.md);
    testing:
    [`test-environment.md`](../plugins/immediate-media-assets/docs/testing/test-environment.md),
    [`manual-testing.md`](../plugins/immediate-media-assets/docs/testing/manual-testing.md);
    release: [`release.md`](../plugins/immediate-media-assets/docs/operations/release.md).

See the top-level [`README.md`](../README.md) and [`AGENTS.md`](../AGENTS.md) for
the project overview and contributor rules.
