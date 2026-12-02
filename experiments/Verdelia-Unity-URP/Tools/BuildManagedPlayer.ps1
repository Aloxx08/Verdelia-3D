param(
 [string]$Player='F:\Verdelia-Unity-URP\Builds\Game',
 [string]$EditorData='F:\Unity\Editors\6000.3.7f1\Editor\Data',
 [string]$Output=(Join-Path $PSScriptRoot '..\..\..\artifacts\player-experience')
)
$ErrorActionPreference='Stop'
$project=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$Output=[IO.Path]::GetFullPath($Output)
$Player=[IO.Path]::GetFullPath($Player)
if($Output -eq $Player){throw 'La sortie doit être une copie distincte du lecteur existant.'}
$managed=Join-Path $Player 'Verdelia-Unity_Data\Managed'
if(!(Test-Path -LiteralPath (Join-Path $managed 'Assembly-CSharp.dll'))){throw 'Lecteur Unity Mono compatible absent.'}
$report=[IO.Path]::GetFullPath((Join-Path $project '..\..\artifacts\test-results\unity-experience'))
New-Item -ItemType Directory -Path $report -Force | Out-Null
$references=Get-ChildItem -LiteralPath $managed -File -Filter '*.dll' | Where-Object {$_.Name -notlike 'Assembly-CSharp*'}
$common=@('/nostdlib+','/target:library','/langversion:latest','/optimize+','/deterministic+')
foreach($reference in $references){$common+=('/reference:"'+$reference.FullName+'"')}
$main=Join-Path $report 'Assembly-CSharp.dll'
$response=$common+@('/out:"'+$main+'"')
Get-ChildItem -LiteralPath (Join-Path $project 'Assets') -Recurse -File -Filter '*.cs' | Where-Object {$_.FullName -notmatch '\\Editor\\'} | ForEach-Object {$response+=('"'+$_.FullName+'"')}
$rsp=Join-Path $report 'player.rsp'
[IO.File]::WriteAllLines($rsp,$response,[Text.UTF8Encoding]::new($false))
& (Join-Path $EditorData 'NetCoreRuntime\dotnet.exe') (Join-Path $EditorData 'DotNetSdkRoslyn\csc.dll') ('@'+$rsp)
if($LASTEXITCODE -ne 0){throw 'Compilation C# du joueur échouée.'}
# Reuse the already built native player and unchanged imported resources. This
# does not run Unity Editor or rebuild/import assets. Keep the ordinary Build.ps1
# workflow for a complete Unity build and for any future resource changes.
New-Item -ItemType Directory -Path $Output -Force | Out-Null
foreach($name in @('Verdelia-Unity.exe','UnityPlayer.dll','UnityCrashHandler64.exe')){Copy-Item -LiteralPath (Join-Path $Player $name) -Destination (Join-Path $Output $name) -Force}
foreach($name in @('Verdelia-Unity_Data','MonoBleedingEdge')){
 & robocopy (Join-Path $Player $name) (Join-Path $Output $name) /E /R:1 /W:1 /NFL /NDL /NP /NJH /NJS
 if($LASTEXITCODE -ge 8){throw "Copie du lecteur échouée : $name"}
}
Copy-Item -LiteralPath $main -Destination (Join-Path $Output 'Verdelia-Unity_Data\Managed\Assembly-CSharp.dll') -Force
$checkSource=Join-Path $project 'Assets\Editor\MigrationChecks'
$runner=[IO.File]::ReadAllText((Join-Path $checkSource 'Runner.cs')).Replace('TerrainTextureChecks();','')
$runnerPath=Join-Path $report 'RuntimeRunner.cs';[IO.File]::WriteAllText($runnerPath,$runner,[Text.UTF8Encoding]::new($false))
$testAssembly=Join-Path $Output 'Assembly-CSharp-Editor.dll'
$response=$common+@('/reference:"'+$main+'"','/out:"'+$testAssembly+'"','"'+$runnerPath+'"')
Get-ChildItem -LiteralPath $checkSource -Filter '*.cs' -File | Where-Object {$_.Name -notin @('Runner.cs','TerrainTextureChecks.cs')} | ForEach-Object {$response+=('"'+$_.FullName+'"')}
$rsp=Join-Path $report 'runtime-checks.rsp';[IO.File]::WriteAllLines($rsp,$response,[Text.UTF8Encoding]::new($false))
& (Join-Path $EditorData 'NetCoreRuntime\dotnet.exe') (Join-Path $EditorData 'DotNetSdkRoslyn\csc.dll') ('@'+$rsp)
if($LASTEXITCODE -ne 0){throw 'Compilation des contrôles du joueur échouée.'}
Write-Output "Lecteur préparé : $Output"
