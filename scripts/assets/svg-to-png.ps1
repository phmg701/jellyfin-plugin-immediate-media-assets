#!/usr/bin/env pwsh
# Convert an SVG asset to a square PNG with the pinned .NET SDK.
# Usage: ./scripts/assets/svg-to-png.ps1 -Svg path.svg -Png path.png [-Size 512]
param(
    [Parameter(Mandatory)][string]$Svg,
    [Parameter(Mandatory)][string]$Png,
    [int]$Size = 512
)

$root = (Get-Item $PSScriptRoot).Parent.Parent.FullName
$project = Join-Path $PSScriptRoot 'svg-to-png/SvgToPng.csproj'
& (Join-Path $root 'scripts/toolchain/dotnet.ps1') run --project $project -- $Svg $Png $Size
if ($LASTEXITCODE -ne 0) { throw "SVG conversion failed ($LASTEXITCODE)." }
