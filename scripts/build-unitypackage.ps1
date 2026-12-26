# template-version: 1
# Canonical template: .agents/skills/unity-tool-maintainer/templates/build-unitypackage.ps1
# If PowerShell execution policy blocks direct runs, invoke with: powershell -ExecutionPolicy Bypass -File .\scripts\build-unitypackage.ps1
# Only edit the top `param(...)` default values per tool; keep the body identical across tools.

param(
    [string]$OutputDir = "",
    [string]$PkgId = "io.github.hitomiruneko.mesh-uvmaskcuttool",
    [string]$AssetsFolder = "MeshUVMaskCutTool",
    [string]$UpkgPrefix = "MeshUVMaskCutTool"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path $PSScriptRoot -Parent
$pkgDir = Join-Path $repoRoot ("Packages\" + $PkgId)
$pkgJsonPath = Join-Path $pkgDir "package.json"

if (-not (Test-Path $pkgJsonPath)) {
    throw "package.json not found: $pkgJsonPath"
}

$pkgMeta = (Get-Content $pkgJsonPath -Raw -Encoding UTF8) | ConvertFrom-Json
$version = $pkgMeta.version

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Split-Path $repoRoot -Parent
}
if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
}

$outFile = Join-Path $OutputDir "$UpkgPrefix-v$version.unitypackage"
if (Test-Path $outFile) {
    Remove-Item -Force $outFile
}

$stagingDir = Join-Path ([System.IO.Path]::GetTempPath()) ("vpm_upkg_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $stagingDir | Out-Null
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

try {
    # Deterministic 32-hex GUID for root Assets/<AssetsFolder> folder
    $md5 = [System.Security.Cryptography.MD5]::Create()
    $hashBytes = $md5.ComputeHash([System.Text.Encoding]::UTF8.GetBytes("Assets/$AssetsFolder|$PkgId"))
    $rootGuid = ([System.BitConverter]::ToString($hashBytes)).Replace("-", "").ToLowerInvariant()
    $md5.Dispose()

    $rootStage = Join-Path $stagingDir $rootGuid
    New-Item -ItemType Directory -Force -Path $rootStage | Out-Null
    [System.IO.File]::WriteAllText((Join-Path $rootStage "pathname"), "Assets/$AssetsFolder", $utf8NoBom)
    $rootMeta = @"
fileFormatVersion: 2
guid: $rootGuid
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@ -replace "`r`n", "`n"
    [System.IO.File]::WriteAllText((Join-Path $rootStage "asset.meta"), $rootMeta, $utf8NoBom)

    $items = Get-ChildItem $pkgDir -Recurse | Where-Object {
        $_.Extension -ne ".meta" -and $_.Name -ne "package.json"
    }

    $pkgPrefixLen = $pkgDir.TrimEnd('\', '/').Length + 1
    foreach ($item in $items) {
        $metaPath = $item.FullName + ".meta"
        if (-not (Test-Path $metaPath)) {
            throw "Missing .meta file for: $($item.FullName)"
        }

        $metaText = [System.IO.File]::ReadAllText($metaPath, $utf8NoBom)
        if ($metaText -notmatch 'guid:\s*([0-9a-fA-F]{32})') {
            throw "Could not parse guid from: $metaPath"
        }
        $guid = $Matches[1].ToLowerInvariant()

        $relPath = $item.FullName.Substring($pkgPrefixLen).Replace('\', '/')
        $unityPath = "Assets/$AssetsFolder/$relPath"

        $itemStage = Join-Path $stagingDir $guid
        New-Item -ItemType Directory -Force -Path $itemStage | Out-Null
        [System.IO.File]::WriteAllText((Join-Path $itemStage "pathname"), $unityPath, $utf8NoBom)
        [System.IO.File]::Copy($metaPath, (Join-Path $itemStage "asset.meta"), $true)

        if (-not $item.PSIsContainer) {
            [System.IO.File]::Copy($item.FullName, (Join-Path $itemStage "asset"), $true)
        }
    }

    $tempTar = Join-Path ([System.IO.Path]::GetTempPath()) ("vpm_upkg_" + [guid]::NewGuid().ToString("N") + ".tar")
    try {
        Push-Location $stagingDir
        try {
            $guidDirs = Get-ChildItem -Directory | Select-Object -ExpandProperty Name
            & tar --format ustar -cf $tempTar @guidDirs
            if ($LASTEXITCODE -ne 0) {
                throw "tar exited with code $LASTEXITCODE"
            }
        }
        finally {
            Pop-Location
        }

        # Compress tar with .NET GZipStream (standard 10-byte gzip header, FLG=0x00, no FNAME, UNI-024).
        $inStream = [System.IO.File]::OpenRead($tempTar)
        try {
            $outStream = [System.IO.File]::Create($outFile)
            try {
                $gzStream = New-Object System.IO.Compression.GZipStream($outStream, [System.IO.Compression.CompressionLevel]::Optimal)
                try {
                    $inStream.CopyTo($gzStream)
                }
                finally {
                    $gzStream.Dispose()
                }
            }
            finally {
                $outStream.Dispose()
            }
        }
        finally {
            $inStream.Dispose()
        }
    }
    finally {
        if (Test-Path $tempTar) {
            Remove-Item -Force $tempTar
        }
    }

    # Post-build self-check: gzip FLG must be 0x00 and entries > 0
    $hdr = New-Object byte[] 10
    $fs = [System.IO.File]::OpenRead($outFile)
    try {
        $readBytes = $fs.Read($hdr, 0, 10)
    }
    finally {
        $fs.Dispose()
    }
    if ($readBytes -lt 10 -or $hdr[0] -ne 0x1F -or $hdr[1] -ne 0x8B -or $hdr[3] -ne 0x00) {
        throw ("Invalid gzip header FLG=0x{0:X2} (expected 0x00)" -f $hdr[3])
    }
    if ($guidDirs.Count -le 0) {
        throw "No entries packed into $outFile"
    }

    Write-Output "Built: $outFile (Entries=$($guidDirs.Count), FLG=0x00)"
}
finally {
    if (Test-Path $stagingDir) {
        Remove-Item -Recurse -Force $stagingDir
    }
}
