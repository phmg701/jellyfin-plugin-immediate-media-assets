#!/usr/bin/env pwsh
# Activates the project-local SDK in the current shell:
#
#   . ./scripts/toolchain/activate.ps1
#
# Afterwards `dotnet ...` resolves to <repo>/.dotnet.

$ErrorActionPreference = 'Stop'

$__repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$__dotnetExe = Join-Path (Join-Path $__repoRoot '.dotnet') $(if ($env:OS -eq 'Windows_NT') { 'dotnet.exe' } else { 'dotnet' })

if (-not (Test-Path $__dotnetExe)) {
    & (Join-Path $PSScriptRoot 'install-dotnet.ps1')
}

. (Join-Path $PSScriptRoot 'env.ps1')

Write-Host "Using .NET SDK $(& $__dotnetExe --version) from $env:DOTNET_ROOT"

Remove-Variable __repoRoot, __dotnetExe -ErrorAction SilentlyContinue
