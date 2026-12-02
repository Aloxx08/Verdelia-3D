param([string]$SourceRoot = (Join-Path $PSScriptRoot '..\..\..'))
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath($SourceRoot)
$project=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$destination=Join-Path $project 'Assets\Game\Shared'
New-Item -ItemType Directory -Force $destination | Out-Null
$files=@(Get-ChildItem (Join-Path $repo 'src\Simulation') -Filter *.cs)
$files+=Get-ChildItem (Join-Path $repo 'src\Rendering') -Filter *.cs | Where-Object Name -notin @('Renderer.cs')
$files+=Get-ChildItem (Join-Path $repo 'src\Interface') -Filter *.cs | Where-Object Name -notin @('GameWindow.cs','SceneInteraction.cs')
$manifest=@()
foreach($file in $files) {
    $text=[IO.File]::ReadAllText($file.FullName)
    $text=$text.Replace('using System.Windows.Forms;','')
    if($file.Name -eq 'MeshBuffer.cs') {
        $text=$text.Replace('vertices[i+1]=p.Y;vertices[i+2]=p.Z;','vertices[i+1]=UnityOrder?p.Z:p.Y;vertices[i+2]=UnityOrder?p.Y:p.Z;')
        $text=$text.Replace('vertices[i+4]=normal.Y;vertices[i+5]=normal.Z;','vertices[i+4]=UnityOrder?normal.Z:normal.Y;vertices[i+5]=UnityOrder?normal.Y:normal.Z;')
    }
    if($file.Name -eq 'SceneRendering.cs'){
        $text=$text.Replace('overlay.Box(x+.015f,y+.015f,.023f,.97f,.97f,.012f,color);','if(atlasBrand!=null&&!RoadMode)AtlasCorners(overlay,x,y,error!=null);else overlay.Box(x+.015f,y+.015f,.023f,.97f,.97f,.012f,color);')
        $text=$text.Replace('Life.Sync();int signature','gpu.SyncBuilders(World);bool articulated=gpu.SyncPorters(World);Life.Sync();int signature').Replace('Models.LogisticsPorters(actors,World);','if(!articulated)Models.LogisticsPorters(actors,World);')
    }
    if($file.Name -eq 'BuildingPortraits.cs'){$text=$text.Replace('   int key=era*1000','   if(atlasArt!=null&&level==1){DrawAtlasBuilding(g,kind,era,rect);return;}'+[Environment]::NewLine+'   int key=era*1000')}
    if($file.Name -eq 'SceneRendering.cs'){$text=$text.Replace('if(site.UnderConstruction)Models.ConstructionWorkers','if(site.UnderConstruction&&!gpu.ArticulatedBuilders)Models.ConstructionWorkers')}
    if($file.Name -eq 'Geometry.cs') {$text=$text.Replace('public void Body(float[] heights','internal void BodyUncached(float[] heights')}
    if($file.Name -eq 'ResidentModels.cs') {$text=$text.Replace('public static void Resident(Mesh m,','internal static void ResidentUncached(Mesh m,')}
    if($file.Name -eq 'Models.cs') {
        $text=$text.Replace('m.Material=7;m.Sphere(.5f,.46f,.1f','m.Material=kind==0&&ShelterMaterials.Enabled?13:7;m.Sphere(.5f,.46f,.1f')
        $text=$text.Replace('m.Material=3;for(int i=0;i<9;i++){float a=i*(float)Math.PI*2/9;V3 last','m.Material=kind==0&&ShelterMaterials.Enabled?14:3;for(int i=0;i<9;i++){float a=i*(float)Math.PI*2/9;V3 last')
        $text=$text.Replace('m.Material=3;m.Taper(new V3(.37f,.79f,.05f)','m.Material=kind==0&&ShelterMaterials.Enabled?14:3;m.Taper(new V3(.37f,.79f,.05f)')
    }
    if($file.Name -eq 'Models.cs') {$text=$text.Replace('public static void Building(Mesh m,','internal static void BuildingContents(Mesh m,')}
    if($file.Name -eq 'MeshBuffer.cs') {$text=$text.Replace('void Clear(){vertexLength=0;','void Clear(){ClearCharacterUV();vertexLength=0;')}
    if($file.Name -eq 'StaticSceneCache.cs') {
        $text=$text.Replace('Cell(world,scratch,x,y,buildings[x,y]!=null,paths)','Cell(world,scratch,x,y,buildings[x,y]!=null,paths,gpu)').Replace('bool occupied,bool[,] paths){','bool occupied,bool[,] paths,Renderer gpu){')
        $text=$text.Replace('   if(!occupied)Models.GroundDetails','   if(x==BroadleafTrial.X && y==BroadleafTrial.Y)gpu.HideTrialTree();'+[Environment]::NewLine+'   if(!occupied)Models.GroundDetails')
        $text=$text.Replace('))Models.Tree(m,x+.22f',')){if(x==BroadleafTrial.X && y==BroadleafTrial.Y && BroadleafTrial.Enabled){gpu.ShowTrialTree();return;} Models.Tree(m,x+.22f').Replace('1.25f+(x+y)%3*.3f,false);','1.25f+(x+y)%3*.3f,false);}')
    }
    if($file.Name -eq 'Hud.cs') {
        $start=$text.IndexOf(' public sealed class HudPane:Control')
        $end=$text.IndexOf(' public partial class PrototypeWindow', $start)
        if($start -lt 0 -or $end -lt 0){throw 'Structure Hud.cs inattendue'}
        $text=$text.Remove($start,$end-$start)
    }
    $text=& (Join-Path $PSScriptRoot "PorterImport.ps1") $file.Name $text
    $text=& (Join-Path $PSScriptRoot "PlayerExperienceImport.ps1") $file.Name $text
    [IO.File]::WriteAllText((Join-Path $destination $file.Name),$text,[Text.UTF8Encoding]::new($false))
    $manifest+=($file.FullName.Substring($repo.Length+1)+' '+(Get-FileHash $file.FullName).Hash)
}
[IO.File]::WriteAllLines((Join-Path $project 'SOURCE_IMPORT.sha256'),$manifest)
$plugins=Join-Path $project 'Assets\Plugins'
New-Item -ItemType Directory -Force $plugins | Out-Null
Copy-Item 'F:\Unity\Editors\6000.3.7f1\Editor\Data\MonoBleedingEdge\lib\mono\unityjit-win32\System.Drawing.dll' $plugins -Force




