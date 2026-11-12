param([string]$SourceRoot = (Join-Path $PSScriptRoot '..\..\..'))
$ErrorActionPreference = 'Stop'
$repo = [IO.Path]::GetFullPath($SourceRoot)
if (!(Test-Path (Join-Path $repo 'build\Common.rsp'))) { throw 'Indiquer -SourceRoot avec le dossier du jeu original.' }
$output = Join-Path $repo 'artifacts\unity-export'
New-Item -ItemType Directory -Force $output | Out-Null
Push-Location $repo
try {
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:exe /main:ExportScene "/out:$output\ExportScene.exe" '@build\Common.rsp' (Join-Path $PSScriptRoot 'ExportScene.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Compilation export impossible' }
    & "$output\ExportScene.exe" (Join-Path $PSScriptRoot '..\Assets\Resources\Verdelia')
    if ($LASTEXITCODE -ne 0) { throw 'Export impossible' }
} finally { Pop-Location }
