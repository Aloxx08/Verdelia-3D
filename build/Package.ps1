$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$version = (Get-Content -LiteralPath (Join-Path $root 'VERSION') -Raw).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Version invalide.' }
if (-not (Test-Path -LiteralPath (Join-Path $root 'Verdelia3D.exe'))) {
    throw 'Compiler le jeu avec Compiler.cmd avant de préparer une archive.'
}

# Preserve the source tree and documentation; exclude local results and saves.
$folders = @('src', 'tests', 'assets', 'build', 'docs')
$files = @('Verdelia3D.exe', 'Jouer-3D.cmd', 'Compiler.cmd', 'Verifier-3D.cmd',
    'README.md', 'VERSION', 'AGENTS.md', 'REFERENCE_VERROUILLEE_2026-10-21.txt',
    'EVOLUTIONS_APPROUVEES.md', '.gitattributes', '.gitignore')
$inputs = @($folders + $files | ForEach-Object { Join-Path $root $_ })
$destination = Join-Path $root 'dist'
New-Item -ItemType Directory -Path $destination -Force | Out-Null
$archive = Join-Path $destination "Verdelia-3D-$version-Windows.zip"
if (Test-Path -LiteralPath $archive) {
    throw "Cette archive existe déjà : $archive. Conserver les livraisons précédentes."
}
Compress-Archive -LiteralPath $inputs -DestinationPath $archive -CompressionLevel Optimal
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
Set-Content -LiteralPath ($archive + '.sha256') -Value ($hash + '  ' + (Split-Path $archive -Leaf)) -Encoding ascii
Write-Output $archive
