#!/usr/bin/env pwsh
# Runs the project-local .NET SDK, installing it first when necessary.
# Usage: ./scripts/toolchain/dotnet.ps1 build
# Deliberately uses $args instead of a parameter block: -o, -v, -c and other
# dotnet switches must pass through untouched.
$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'env.ps1')

$dotnetExe = Join-Path $env:DOTNET_ROOT $(if ($env:OS -eq 'Windows_NT') { 'dotnet.exe' } else { 'dotnet' })

if (-not (Test-Path $dotnetExe)) {
    & (Join-Path $PSScriptRoot 'install-dotnet.ps1')
}

& $dotnetExe @args
exit $LASTEXITCODE
