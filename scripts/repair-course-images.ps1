# Repair/replace corrupted or tiny course images in wwwroot/images/home
# Usage: Open PowerShell in repo root and run: .\scripts\repair-course-images.ps1

$imagesDir = Join-Path (Get-Location) 'wwwroot\images\home'
if (-not (Test-Path $imagesDir)) { Write-Host "Directory not found: $imagesDir"; exit 1 }

$thresholdBytes = 20KB
$replaced = @()

$files = Get-ChildItem -Path $imagesDir -Filter '*.jpg' -File -ErrorAction SilentlyContinue
if (-not $files) { Write-Host "No JPG files found in $imagesDir"; exit 0 }

function IsImageValid($path) {
    try {
        $fs = [System.IO.File]::OpenRead($path)
        $bytes = New-Object byte[] 8
        $read = $fs.Read($bytes, 0, 8)
        $fs.Close()
        if ($read -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xD8) { return $true } # JPEG
        if ($read -ge 8 -and $bytes[0] -eq 0x89 -and $bytes[1] -eq 0x50 -and $bytes[2] -eq 0x4E -and $bytes[3] -eq 0x47) { return $true } # PNG
        return $false
    } catch {
        return $false
    }
}

Write-Host "Scanning $($files.Count) jpg files in $imagesDir ..."
foreach ($f in $files) {
    $full = $f.FullName
    $size = $f.Length
    $valid = $false
    if ($size -ge $thresholdBytes) { $valid = IsImageValid $full }
    if (-not $valid) {
        Write-Host "Replacing $($f.Name) (size: $size bytes, valid: $valid) ..."
        $seed = [System.Uri]::EscapeDataString(("course{0}" -f $f.BaseName))
        $url = "https://picsum.photos/seed/$seed/900/500"
        try {
            Invoke-WebRequest -Uri $url -OutFile $full -UseBasicParsing -ErrorAction Stop
            $replaced += $f.Name
            Write-Host "-> Replaced with picsum seed=$seed"
        } catch {
            Write-Host "ERROR downloading picsum for $($f.Name): $_" -ForegroundColor Red
        }
    } else {
        Write-Host "OK $($f.Name) (size: $size)"
    }
}

Write-Host "Done. Replaced $($replaced.Count) files."
if ($replaced.Count -gt 0) { $replaced | ForEach-Object { Write-Host " - $_" } }
Write-Host "Restart your application to serve the new images."