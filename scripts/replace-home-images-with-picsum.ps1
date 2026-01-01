# Replace all JPG images in wwwroot/images/home with high-resolution picsum photos
# Backs up originals into wwwroot/images/home/backup_before_replace
# Usage: powershell -ExecutionPolicy Bypass -File .\scripts\replace-home-images-with-picsum.ps1

$imagesDir = Join-Path (Get-Location) 'wwwroot\images\home'
if (-not (Test-Path $imagesDir)) { Write-Host "Directory not found: $imagesDir"; exit 1 }

$backupDir = Join-Path $imagesDir 'backup_before_replace'
if (-not (Test-Path $backupDir)) { New-Item -ItemType Directory -Path $backupDir | Out-Null }

$files = Get-ChildItem -Path $imagesDir -Filter '*.jpg' -File -ErrorAction SilentlyContinue
if (-not $files) { Write-Host "No JPG files found in $imagesDir"; exit 0 }

Write-Host "Found $($files.Count) jpg files. Backing up and replacing..."

foreach ($f in $files) {
    $full = $f.FullName
    $base = $f.BaseName
    # seed based on filename (course1 -> course1) or filename
    $seed = [System.Uri]::EscapeDataString($base)
    # choose high-res size
    $width = 1600
    $height = 900
    $url = "https://picsum.photos/seed/$seed/$width/$height"

    # backup original
    $destBackup = Join-Path $backupDir $f.Name
    try {
        Copy-Item -Path $full -Destination $destBackup -Force
    } catch {
        Write-Host "Warning: could not backup $($f.Name): $_" -ForegroundColor Yellow
    }

    # download replacement
    try {
        Write-Host "Replacing $($f.Name) with picsum seed=$seed ($width x $height)"
        Invoke-WebRequest -Uri $url -OutFile $full -UseBasicParsing -ErrorAction Stop
    } catch {
        Write-Host "ERROR: failed to download $url for $($f.Name): $_" -ForegroundColor Red
    }
}

Write-Host "Done. Originals are in: $backupDir"
Write-Host "Restart the app to serve the new images."