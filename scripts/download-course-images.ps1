# Script PowerShell pour télécharger 20 images libres de droits depuis Unsplash (source.unsplash.com)
# Exécution : ouvrir PowerShell à la racine du repo et lancer :
#   .\scripts\download-course-images.ps1
# Remarques :
# - Ce script télécharge des images dynamiques depuis source.unsplash.com (prototypage).
# - Si vous préférez d'autres sources (Pexels, Pixabay), remplacez les URLs et ajoutez une clé API si nécessaire.
# - Arrêtez votre application avant d'exécuter le script pour éviter que les fichiers soient verrouillés.

$imagesDir = Join-Path (Get-Location) 'wwwroot\images\home'

if (-not (Test-Path $imagesDir)) {
    New-Item -ItemType Directory -Path $imagesDir | Out-Null
}

# Liste des requêtes Unsplash correspondant aux 20 cours
$queries = @(
    'python,code',
    'ux,design',
    'data,science,machine-learning',
    'digital,marketing',
    'reactjs,web,development',
    'database,sql',
    'cloud,aws',
    'photography,camera',
    'nodejs,backend',
    'angular,frontend',
    'docker,containers',
    'cybersecurity,security',
    'product,management',
    'deep-learning,ai',
    'presentation,communication',
    'excel,spreadsheet',
    'android,app,development',
    'agile,scrum,kanban',
    'graphql,api',
    'css,animation,ui'
)

Write-Host "Downloading $($queries.Count) images to $imagesDir ..."

for ($i=0; $i -lt $queries.Count; $i++) {
  $idx = $i + 1
  $file = Join-Path $imagesDir ("course{0}.jpg" -f $idx)
  $url = "https://source.unsplash.com/800x400/?$($queries[$i])"

  try {
    # head request to check content-type
    $head = Invoke-WebRequest -Uri $url -Method Head -MaximumRedirection 10 -ErrorAction Stop
    $ct = $head.Headers.'Content-Type'
  } catch {
    $ct = $null
  }

  if ($ct -and $ct -like 'image/*') {
    Invoke-WebRequest -Uri $url -OutFile $file -MaximumRedirection 10 -ErrorAction SilentlyContinue
    Write-Host "[$idx] Unsplash OK -> $file"
  } else {
    # fallback stable
    $fallback = "https://picsum.photos/800/400"
    Invoke-WebRequest -Uri $fallback -OutFile $file -UseBasicParsing -MaximumRedirection 10 -ErrorAction SilentlyContinue
    Write-Host "[$idx] Fallback picsum -> $file"
  }
}

Write-Host "Téléchargement terminé. Vérifiez $imagesDir"
Write-Host "Redémarrez votre application pour servir les nouvelles images."