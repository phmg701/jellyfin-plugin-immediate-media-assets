#!/usr/bin/env pwsh
# Opens VS Code with the project-local SDK on PATH, so the C# tooling and
# integrated terminals use the same SDK as scripts/toolchain/dotnet.ps1.
$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'activate.ps1')

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
& code $repoRoot
