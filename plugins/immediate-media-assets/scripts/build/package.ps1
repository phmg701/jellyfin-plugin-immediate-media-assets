#!/usr/bin/env pwsh
# Builds a Release plugin package (DLL + meta.json) and zips it under artifacts/.
# Usage: ./plugins/immediate-media-assets/scripts/build/package.ps1 [-Configuration Release]
param(
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

function Get-RepoRoot {
    $dir = $PSScriptRoot
    while ($dir) {
        if (Test-Path -LiteralPath (Join-Path $dir 'global.json')) {
            return $dir
        }

        $dir = Split-Path -Parent $dir
    }

    throw 'Cannot find the repository root (global.json).'
}

$root = Get-RepoRoot
$scriptsDir = Split-Path -Parent $PSScriptRoot
$pluginDir = Split-Path -Parent $scriptsDir

. (Join-Path $root 'scripts/toolchain/env.ps1')

$assemblyName = 'Jellyfin.Plugin.ImmediateMediaAssets'
$project = Join-Path $pluginDir "$assemblyName/$assemblyName.csproj"
$buildYaml = Join-Path $pluginDir 'build.yaml'
$artifacts = Join-Path $pluginDir 'artifacts'

function Get-BuildYamlValue([string]$key) {
    $lines = Get-Content $buildYaml
    $pattern = '^\s*' + [regex]::Escape($key) + ':\s*(.*)$'
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -notmatch $pattern) {
            continue
        }

        $raw = $Matches[1].Trim()
        if ($raw -match '^[>|][+-]?$') {
            $block = [System.Collections.Generic.List[string]]::new()
            for ($j = $i + 1; $j -lt $lines.Count; $j++) {
                $line = $lines[$j]
                if ($line -match '^\s*$') {
                    $block.Add('')
                    continue
                }

                if ($line -notmatch '^\s+') {
                    break
                }

                $block.Add($line.Trim())
            }

            while ($block.Count -gt 0 -and $block[$block.Count - 1] -eq '') {
                $block.RemoveAt($block.Count - 1)
            }

            # Folded scalars join lines with spaces and keep blank lines as
            # paragraph breaks; literal scalars keep line breaks.
            if ($raw.StartsWith('>')) {
                $text = ''
                foreach ($part in $block) {
                    if ($part -eq '') {
                        $text += "`n`n"
                    }
                    elseif ($text -and -not $text.EndsWith("`n")) {
                        $text += ' '
                        $text += $part
                    }
                    else {
                        $text += $part
                    }
                }

                return $text.Trim()
            }

            return ($block -join "`n").Trim()
        }

        return $raw.Trim('"').Trim("'")
    }

    throw "Missing '$key' in build.yaml."
}

& (Join-Path $root 'scripts/toolchain/dotnet.ps1') build $project -c $Configuration --nologo
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$dll = Join-Path $pluginDir "$assemblyName/bin/$Configuration/net10.0/$assemblyName.dll"
if (-not (Test-Path $dll)) {
    throw "Build output not found: $dll"
}

$version = (Get-Item $dll).VersionInfo.FileVersion
$declaredVersion = Get-BuildYamlValue 'version'
if ($version -ne $declaredVersion) {
    throw "Assembly version $version does not match build.yaml version $declaredVersion."
}

$packageName = "${assemblyName}_$version"
$staging = Join-Path $artifacts $packageName

# artifacts/ is disposable and git-ignored. Keep it limited to the current
# package so repeated builds do not accumulate old versions; previous releases
# remain available from GitHub.
foreach ($prefix in @($assemblyName, 'Jellyfin.Plugin.ImmediateChapterImages')) {
    Get-ChildItem -Path $artifacts -Directory -Filter "${prefix}_*" -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -ne $packageName } |
        Remove-Item -Recurse -Force
    Get-ChildItem -Path $artifacts -File -Filter "${prefix}_*.zip" -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -ne "$packageName.zip" } |
        Remove-Item -Force
}

if (Test-Path $staging) {
    Remove-Item $staging -Recurse -Force
}

New-Item -ItemType Directory -Path $staging -Force | Out-Null
Copy-Item $dll $staging

$pdb = [IO.Path]::ChangeExtension($dll, '.pdb')
if (Test-Path $pdb) {
    Copy-Item $pdb $staging
}

$overview = Get-BuildYamlValue 'overview'
$manifest = [ordered]@{
    guid = Get-BuildYamlValue 'guid'
    name = Get-BuildYamlValue 'name'
    description = (Get-BuildYamlValue 'description')
    overview = $overview
    owner = Get-BuildYamlValue 'owner'
    category = Get-BuildYamlValue 'category'
    targetAbi = Get-BuildYamlValue 'targetAbi'
    version = $version
    changelog = (Get-BuildYamlValue 'changelog')
    status = 'Active'
    autoUpdate = $false
    assemblies = @("$assemblyName.dll")
}

$imageSource = Join-Path $pluginDir 'assets/icon.png'
if (-not (Test-Path $imageSource)) {
    throw "Plugin image not found: $imageSource"
}

$imageName = Split-Path -Leaf $imageSource
Copy-Item $imageSource (Join-Path $staging $imageName)
$manifest.imagePath = $imageName

$manifest | ConvertTo-Json -Depth 4 | Set-Content (Join-Path $staging 'meta.json') -Encoding utf8

$zip = Join-Path $artifacts "$packageName.zip"
if (Test-Path $zip) {
    Remove-Item $zip -Force
}

Compress-Archive -Path (Join-Path $staging '*') -DestinationPath $zip -CompressionLevel Optimal

Write-Host "Package folder: $staging"
Write-Host "Package archive: $zip"

