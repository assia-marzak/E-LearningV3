# Move corrupted or tiny JPG/PNG images from wwwroot/images/home to backup folder
# Usage: from repo root run: powershell -ExecutionPolicy Bypass -File .\scripts\remove-corrupted-or-tiny-images.ps1

$imagesDir = Join-Path (Get-Location) 'wwwroot\images\home'
if (-not (Test-Path $imagesDir)) { Write-Host "Directory not found: $imagesDir"; exit 1 }

$backupDir = Join-Path $imagesDir 'backup_corrupted'
if (-not (Test-Path $backupDir)) { New-Item -ItemType Directory -Path $backupDir | Out-Null }

$thresholdBytes = 20KB
$moved = @()

Get-ChildItem -Path $imagesDir -Include *.jpg,*.jpeg,*.png -File -Recurse | ForEach-Object {
    $file = $_
    $full = $file.FullName
    $size = $file.Length
    $valid = $false

    try {
        # quick size check
        if ($size -ge $thresholdBytes) {
            $fs = [System.IO.File]::OpenRead($full)
            $bytes = New-Object byte[] 8
            $read = $fs.Read($bytes, 0, $bytes.Length)
            $fs.Close()

            # JPEG magic FF D8
            if ($read -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xD8) { $valid = $true }
            # PNG signature 89 50 4E 47 0D 0A 1A 0A
            if (-not $valid -and $read -ge 8 -and $bytes[0] -eq 0x89 -and $bytes[1] -eq 0x50 -and $bytes[2] -eq 0x4E -and $bytes[3] -eq 0x47) { $valid = $true }
        }
    } catch {
        $valid = $false
    }

    if (-not $valid) {
        $dest = Join-Path $backupDir $file.Name
        # ensure unique
        $i = 1
        while (Test-Path $dest) { $dest = Join-Path $backupDir ("$($file.BaseName)-$i$($file.Extension)"); $i++ }
        try {
            Move-Item -Path $full -Destination $dest -ErrorAction Stop
            $moved += $file.Name
            Write-Host "Moved corrupted/tiny file: $($file.Name) -> backup_corrupted/" -ForegroundColor Yellow
        } catch {
            Write-Host "Failed to move $($file.Name): $_" -ForegroundColor Red
        }
    } else {
        Write-Host "OK: $($file.Name) (size: $size)" -ForegroundColor Green
    }
}

Write-Host "Done. Moved $($moved.Count) files to $backupDir"
if ($moved.Count -gt 0) { $moved | ForEach-Object { Write-Host " - $_" } }
Write-Host "Restart the app to serve updated images."