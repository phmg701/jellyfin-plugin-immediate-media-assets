# Releasing

Releases are built locally and published to GitHub with `gh`. The script
builds, tests, packages, generates a repository manifest, tags and creates the
release, then verifies the uploaded checksum.

## Preflight

- Clean working tree on `main`, with `HEAD` equal to `origin/main`.
- `gh` authenticated; `Directory.Build.props` and `build.yaml` agree on the version.
- Release notes at `docs/releases/<version>.md` (e.g. `0.1.0.md`).
- Tag `v<version>` and the GitHub release do not exist.

```powershell
./plugins/immediate-media-assets/scripts/release/release.ps1 -DryRun   # local checks only
./plugins/immediate-media-assets/scripts/release/release.ps1          # publish
```

`-DryRun` still builds, tests, packages and generates the manifest; it never
tags or publishes. Never tag or create a release by hand.

## Options

| Option | Effect |
| --- | --- |
| `-Version <version>` | Override the version (must match both version files). |
| `-NotesFile <path>` | Use a specific release-notes file. |
| `-SkipTests` | Skip `dotnet test`. |
| `-Verify` | Install the package into the disposable server and run `testenv.ps1 verify`. |
| `-PublishManifest` | Commit the regenerated root `manifest.json` with the release. |
| `-DryRun` / `-Yes` | Local-only preflight / skip confirmation. |

## Versioning

Bump minor for capabilities, patch for fixes; keep the plugin Guid unchanged.
Older versions stay in `manifest.json` so servers on earlier ABIs can still
find their build. `manifest.ps1` regenerates the top-level entry from
`build.yaml` and merges versions newest first.

Use `-PublishManifest` to host the manifest in the repository; without it, the
manifest is only a release asset. Manual installation from the zip always works.

## Notes

- Release notes should be short and include the generic AI-assistance disclosure.
- Do not paste LLM output into the PR body or issue comments; describe changes
  in the maintainer's own words and disclose code assistance in the PR template.
- If a release fails before the tag is pushed, fix and rerun. After publication,
  bump the version: never reuse or delete a published release.

Manual packaging without publishing:

```powershell
./scripts/toolchain/dotnet.ps1 build plugins/immediate-media-assets/Jellyfin.Plugin.ImmediateMediaAssets.slnx
./scripts/toolchain/dotnet.ps1 test plugins/immediate-media-assets/Jellyfin.Plugin.ImmediateMediaAssets.slnx
./plugins/immediate-media-assets/scripts/build/package.ps1
./plugins/immediate-media-assets/scripts/release/manifest.ps1 -Version 0.1.0.0
```
