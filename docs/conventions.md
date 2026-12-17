# Contributor conventions

Detailed conventions referenced by [`AGENTS.md`](../AGENTS.md). Keep
`AGENTS.md` compact; update this document when a convention changes.

## Official Jellyfin sources first

Always ground behaviour, APIs and UI in **official Jellyfin documentation,
guidelines and conventions** before changing code:

- <https://jellyfin.org/docs/> — server, plugin, task, library, settings and
  development documentation.
- The official [`jellyfin-plugin-template`](https://github.com/jellyfin/jellyfin-plugin-template)
  and active official plugins for plugin shape, packaging and UI patterns.
- The pinned `source/jellyfin` `release-12.z` tree (12.4) for behaviour that the
  docs do not spell out. Never use `master` (13.x) as an API reference.
- [`reference/jellyfin-12-api-notes.md`](reference/jellyfin-12-api-notes.md) for
  facts already verified against the pinned source.

Rules:

- Prefer a documented Jellyfin API or pattern over a custom mechanism.
- If the official docs and template are silent on a capability, say so
  explicitly; do not present a plugin-owned workaround as official.
- If no official mechanism exists, record the gap in
  [`design.md`](../plugins/immediate-media-assets/docs/architecture/design.md)
  and get explicit approval before adding a custom one. Keep such a workaround
  minimal, fallback-safe and easy to remove.
- Cite the official source (URL or pinned file/line) when a decision depends on
  it.

## Jellyfin upstream conventions

Match the patterns used by `Jellyfin/jellyfin` and the official plugin template:

- `net10.0`, nullable enabled, implicit usings, file-scoped namespaces.
- StyleCop analyzers + Jellyfin's `.editorconfig` (copy the template's), XML
  documentation on every public member, `TreatWarningsAsErrors`.
- `sealed` classes unless inheritance is required.
- Async all the way: `ConfigureAwait(false)` in library code, no `.Result`,
  `.Wait()` or `Task.Run` for I/O.
- `ILogger<T>` structured logging; no interpolated log messages. Follow the
  level split used by the plugin: `Information` for lifecycle and summaries,
  `Debug` for per-item/stage decisions, `Trace` only for optional queue detail,
  `Warning` for a recoverable stage/manager failure, `Error` for infrastructure
  failures.
- Plugin shape: `Plugin : BasePlugin` (or `BasePlugin<TConfiguration>`), stable
  `Guid Id`, `build.yaml` with `targetAbi: "12.4.0.0"` and
  `framework: "net10.0"`.
- Register services through `IPluginServiceRegistrator` (parameterless
  constructor required). Long-running work is an `IHostedService`.
- Do not reimplement core services. Prefer `IChapterManager`, `ILibraryManager`,
  `IPathManager`, `IFileSystem`.
- Do not invoke `ffmpeg` directly.
- UI strings stay English-only until Jellyfin provides official plugin
  localization; do not add a plugin-owned translation layer. See the
  "Localization" section of
  [`design.md`](../plugins/immediate-media-assets/docs/architecture/design.md).
