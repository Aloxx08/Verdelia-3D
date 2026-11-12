param([string]$Editor = 'F:\Unity\Editors\6000.3.7f1\Editor\Unity.exe', [string]$Method = 'MigrationSetup.Build')
$ErrorActionPreference = 'Stop'
$project = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (!(Test-Path $Editor)) { throw 'Éditeur Unity absent.' }
$env:UPM_CACHE_ROOT = 'F:\Unity\PackageCache'
New-Item -ItemType Directory -Force $env:UPM_CACHE_ROOT | Out-Null
$arguments = '-batchmode -nographics -quit -projectPath "' + $project + '" -executeMethod ' + $Method + ' -logFile "' + (Join-Path $project 'unity-build.log') + '"'
$process = Start-Process -FilePath $Editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0) { throw "Échec Unity ($($process.ExitCode)), consulter unity-build.log" }
