# Scripts

The root `scripts/` directory holds only shared toolchain wrappers. Each plugin
owns its build, release and test-environment scripts under
`plugins/<id>/scripts/`.

- **Toolchain** — project-local SDK and environment wrappers:
  - [`toolchain/install-dotnet.ps1`](toolchain/install-dotnet.ps1)
  - [`toolchain/dotnet.ps1`](toolchain/dotnet.ps1)
  - [`toolchain/env.ps1`](toolchain/env.ps1)
  - [`toolchain/activate.ps1`](toolchain/activate.ps1)
  - [`toolchain/code.ps1`](toolchain/code.ps1)
- **Assets** — shared asset tools:
  - [`assets/svg-to-png.ps1`](assets/svg-to-png.ps1) — render an SVG to a square
    PNG with the pinned .NET SDK (`Svg.Skia`).
- **Immediate Media Assets** — plugin-specific scripts:
  - [`../plugins/immediate-media-assets/scripts/build/package.ps1`](../plugins/immediate-media-assets/scripts/build/package.ps1)
    — Release build, `meta.json`, icon and zip under the plugin's `artifacts/`.
  - [`../plugins/immediate-media-assets/scripts/testenv/testenv.ps1`](../plugins/immediate-media-assets/scripts/testenv/testenv.ps1)
    — disposable Jellyfin 12.4 server and verification commands.
  - [`../plugins/immediate-media-assets/scripts/testenv/testenv-media.ps1`](../plugins/immediate-media-assets/scripts/testenv/testenv-media.ps1)
    — pinned test fixture.
  - [`../plugins/immediate-media-assets/scripts/release/release.ps1`](../plugins/immediate-media-assets/scripts/release/release.ps1)
    — local GitHub release pipeline.
  - [`../plugins/immediate-media-assets/scripts/release/manifest.ps1`](../plugins/immediate-media-assets/scripts/release/manifest.ps1)
    — Jellyfin repository manifest generator/merger.

See
[`../plugins/immediate-media-assets/docs/operations/release.md`](../plugins/immediate-media-assets/docs/operations/release.md)
and
[`../plugins/immediate-media-assets/docs/testing/test-environment.md`](../plugins/immediate-media-assets/docs/testing/test-environment.md)
for the workflows.
