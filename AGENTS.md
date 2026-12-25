# AGENTS.md

Guidance for AI agents and contributors. The repository root is a container for
plugins; the shipped one is **Immediate Media Assets** (Jellyfin 12.4, .NET 10).

## Start here

- Read [`design.md`](plugins/immediate-media-assets/docs/architecture/design.md)
  and [`jellyfin-12-api-notes.md`](docs/reference/jellyfin-12-api-notes.md)
  before changing behaviour. The notes are source-verified, not memory.
- Follow [`implementation-rules.md`](plugins/immediate-media-assets/docs/architecture/implementation-rules.md):
  non-negotiable constraints (event handlers return immediately, library options
  are a hard ceiling, one asset pipeline, no metadata repair).
- Follow [`conventions.md`](docs/conventions.md): official Jellyfin sources
  first, coding style, logging, and ASD-STE100 Simplified Technical English for
  all user-facing text. No official mechanism means record the gap in
  `design.md` and get approval before adding a custom one.
- Progress: [`plan.md`](plugins/immediate-media-assets/docs/architecture/plan.md).

## Repository layout

```
.
├── AGENTS.md, README.md, Directory.Build.props, global.json, nuget.config
├── manifest.json                  # generated Jellyfin repository manifest
├── assets/                        # canonical published icon URL
├── docs/{README.md,conventions.md,reference/}
├── plugins/
│   ├── immediate-media-assets/
│   │   ├── Jellyfin.Plugin.ImmediateMediaAssets/{Configuration,Plugin.cs,Services}
│   │   ├── tests/                 # unit tests
│   │   ├── docs/                  # architecture, testing, operations, releases
│   │   ├── scripts/{build,release,testenv}/
│   │   ├── assets/, artifacts/, testenv/
│   │   ├── Directory.Build.props  # plugin version
│   │   └── build.yaml, *.slnx
├── scripts/toolchain/             # SDK + environment wrappers
├── .vscode/                       # terminal env + build task
└── source/                        # pinned Jellyfin 12.4 clone, read-only
```

`source/` is pinned to `release-12.z` (12.4); never edit or commit it, and never
use `master` (13.x) as an API reference. Each `plugins/<id>/` owns its source,
tests, scripts, docs and disposable state; the root keeps only shared
toolchain, SDK/NuGet config, shared reference docs and the published manifest.
Script paths are derived from the tree, not hard-coded to a depth.

## Toolchain

- Use `./scripts/toolchain/dotnet.ps1 ...` for all .NET commands; it bootstraps
  `.dotnet/` and forwards arguments untouched (`-o`, `-v`, `-c`).
- Interactive shell: dot-source `./scripts/toolchain/activate.ps1`. VS Code: use
  `./scripts/toolchain/code.ps1` or the committed `.vscode/settings.json` env
  (keep all three platforms consistent).
- `global.json` and `scripts/toolchain/install-dotnet.ps1` must stay in sync;
  restore output is `.packages/`. `.dotnet/`, `.packages/` and `source/` are
  git-ignored; do not add them.
- Version lives in the plugin's `Directory.Build.props` and `build.yaml`; the
  root props hold shared compiler settings only. Package with
  `./plugins/immediate-media-assets/scripts/build/package.ps1` (disposable
  `artifacts/`). Release with
  `./plugins/immediate-media-assets/scripts/release/release.ps1 -DryRun` first;
  never tag or create releases by hand. See
  [`release.md`](plugins/immediate-media-assets/docs/operations/release.md).

## Build and verify

```powershell
./scripts/toolchain/dotnet.ps1 build
./scripts/toolchain/dotnet.ps1 test plugins/immediate-media-assets/Jellyfin.Plugin.ImmediateMediaAssets.slnx
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify          # setup first
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
```

A change is done only when the build is warning-free and tests pass with the
pinned SDK. Tests use xUnit v3, Moq, `NullLogger<T>` and
`TestContext.Current.CancellationToken`; internals are visible to the test
project, and `ILogger<T>` is never mocked.

## Test environment

`./plugins/immediate-media-assets/scripts/testenv/testenv.ps1` runs a disposable
Jellyfin 12.4 server on `127.0.0.1` (`18096`/`18920`) using only that plugin's
`testenv/`. Never point it at a live server, data directory or port. `verify`
must pass after event-handling, extraction or packaging changes. Full details:
[`test-environment.md`](plugins/immediate-media-assets/docs/testing/test-environment.md)
and [`manual-testing.md`](plugins/immediate-media-assets/docs/testing/manual-testing.md).

## Workflow

- Work one step at a time; keep each change reviewable.
- Update [`plan.md`](plugins/immediate-media-assets/docs/architecture/plan.md)
  and [`design.md`](plugins/immediate-media-assets/docs/architecture/design.md)
  when a step starts/finishes or a decision changes. Do not leave stale text.
- Commit messages: imperative, scoped. Git identity is repository-local
  (`phmg701` + GitHub noreply); do not change it globally.

## Current open decisions

Keep scope minimal; reopen a new asset or setting only by explicit decision.
