$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$version = (Get-Content -LiteralPath (Join-Path $root 'VERSION') -Raw).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Version invalide.' }
if (-not (Test-Path -LiteralPath (Join-Path $root 'artifacts\ancien-prototype\Verdelia3D.exe'))) {
    throw 'Compiler le jeu avec Compiler.cmd avant de préparer une archive.'
}

# Preserve the source tree and documentation; exclude local results and saves.
$folders = @('src', 'tests', 'assets', 'build', 'docs')
$files = @('artifacts\ancien-prototype\Verdelia3D.exe', 'Compiler.cmd', 'Verifier-3D.cmd',
    'README.md', 'VERSION',
    '.gitattributes', '.gitignore')
$inputs = @($folders + $files | ForEach-Object { Join-Path $root $_ })
$destination = Join-Path $root 'dist'
New-Item -ItemType Directory -Path $destination -Force | Out-Null
$archive = Join-Path $destination "Verdelia-3D-$version-Windows.zip"
if (Test-Path -LiteralPath $archive) {
    throw "Cette archive existe déjà : $archive. Conserver les livraisons précédentes."
}
# Preserve relative paths, including the archived prototype executable.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::Open($archive, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($inputPath in $inputs) {
        $entries = if (Test-Path -LiteralPath $inputPath -PathType Container) { Get-ChildItem -LiteralPath $inputPath -Recurse -File } else { Get-Item -LiteralPath $inputPath }
        foreach ($entry in $entries) {
            $name = $entry.FullName.Substring($root.Length + 1).Replace('\', '/')
            if ($name -match '^docs/references/|^docs/RESSOURCES_GRAPHIQUES_UNITY\.md$|^build/(Publier|Nettoyer)-GitHub\.') { continue }
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $entry.FullName, $name, [IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    }
    # Historical delivery retains its documented launcher without cluttering the workspace root.
    $launcher = $zip.CreateEntry('Jouer-3D.cmd')
    $writer = [IO.StreamWriter]::new($launcher.Open())
    try { $writer.Write("@echo off`r`ncall `"%~dp0build\Jouer-ancien-prototype.cmd`"`r`n") }
    finally { $writer.Dispose() }
}
finally { $zip.Dispose() }
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash
Set-Content -LiteralPath ($archive + '.sha256') -Value ($hash + '  ' + (Split-Path $archive -Leaf)) -Encoding ascii
Write-Output $archive
