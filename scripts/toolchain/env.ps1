#!/usr/bin/env pwsh
# Sets the project-local .NET SDK and package cache for the current session.
# Use directly (dot-source) or through activate.ps1.
$__repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$__dotnetRoot = Join-Path $__repoRoot '.dotnet'

$env:DOTNET_ROOT = $__dotnetRoot
$env:NUGET_PACKAGES = Join-Path $__repoRoot '.packages'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'

$__pathEntries = $env:PATH -split [System.IO.Path]::PathSeparator
if ($__pathEntries -notcontains $__dotnetRoot) {
    $env:PATH = "$__dotnetRoot$([System.IO.Path]::PathSeparator)$env:PATH"
}

Remove-Variable __repoRoot, __dotnetRoot, __pathEntries -ErrorAction SilentlyContinue
