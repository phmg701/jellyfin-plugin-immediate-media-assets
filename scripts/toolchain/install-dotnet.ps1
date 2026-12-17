#!/usr/bin/env pwsh
# Installs the .NET SDK pinned by global.json into <repo>/.dotnet.
# This is the closest equivalent to a Python venv: the SDK lives inside the
# checkout and is ignored by git. The machine-wide dotnet installation is not
# modified.
[CmdletBinding()]
param(
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$globalJson = Get-Content (Join-Path $repoRoot 'global.json') -Raw | ConvertFrom-Json
$version = $globalJson.sdk.version
$installDir = Join-Path $repoRoot '.dotnet'
$sdkDir = Join-Path $installDir (Join-Path 'sdk' $version)
$dotnetExe = Join-Path $installDir $(if ($env:OS -eq 'Windows_NT') { 'dotnet.exe' } else { 'dotnet' })

if (-not $Force -and (Test-Path $sdkDir)) {
    Write-Host ".NET SDK $version is already installed in $installDir"
    exit 0
}

$tempScript = Join-Path ([System.IO.Path]::GetTempPath()) "dotnet-install-$([guid]::NewGuid().ToString('N')).ps1"

try {
    Write-Host "Downloading the official dotnet-install script..."
    Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile $tempScript -UseBasicParsing

    Write-Host "Installing .NET SDK $version into $installDir"
    & $tempScript -Version $version -InstallDir $installDir -NoPath
}
finally {
    Remove-Item $tempScript -Force -ErrorAction SilentlyContinue
}

if (-not (Test-Path $sdkDir) -or -not (Test-Path $dotnetExe)) {
    throw "SDK $version was not installed into $installDir."
}

Write-Host "Installed SDK $(& $dotnetExe --version) at $installDir"
