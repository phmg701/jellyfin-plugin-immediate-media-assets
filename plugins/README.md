# Plugins

The repository root is a container for sub-projects. Each plugin owns its
source, tests, scripts, documentation and disposable state in its own directory.
Shared build infrastructure (SDK pin, NuGet config, shared compiler settings,
`scripts/toolchain/` and `docs/reference/`) stays at the root.

## Directory map

- [`immediate-media-assets/`](immediate-media-assets/) — the shipped Immediate
  Media Assets plugin: source (`Jellyfin.Plugin.ImmediateMediaAssets/`), tests,
  `build.yaml`, solution, plugin scripts (`scripts/build`, `scripts/release`,
  `scripts/testenv`) and [`docs/`](immediate-media-assets/docs/). Version is
  owned by its local `Directory.Build.props`; the root props hold shared
  compiler settings only.

The canonical published icon remains at `assets/icon.png` in the repository
root so existing GitHub release manifests keep resolving; each plugin also has
a local copy for packaging.
