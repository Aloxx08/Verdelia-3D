param([string]$SourceRoot=(Join-Path $PSScriptRoot '..\..\..'))
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath($SourceRoot)
$output=Join-Path $PSScriptRoot '..\Assets\Editor\MigrationChecks'
New-Item -ItemType Directory -Force $output | Out-Null
foreach($name in @('FoundationTests','ConstructionTests','LogisticsTests','RoadTests','NatureCoverageTests','KnowledgeCoverageTests','MarketCoverageTests','LandscapeTests','RiverTests','EconomyTests','ModelTests','MeshBufferTests','RayPickingTests','BuildingDetailsTests')) {
 $text=[IO.File]::ReadAllText((Join-Path $repo "tests\$name.cs"))
 $match=[regex]::Match($text,'\s+static void \w*Previews\(')
 if($match.Success){$text=$text.Substring(0,$match.Index)+"`n}"}
 $text=$text.Replace('using System.Windows.Forms;','').Replace('AppDomain.CurrentDomain.BaseDirectory','TestRoot')
 if($name -eq 'FoundationTests'){$text=$text.Replace('w.Data.Money==160&&w.Data.Resources[0]==40&&w.Data.Resources[1]==30&&w.Data.Resources[2]==40&&w.Data.Resources[3]==10','w.Data.Money==600&&w.Data.Resources[0]==100&&w.Data.Resources[1]==80&&w.Data.Resources[2]==100&&w.Data.Resources[3]==20')}
 if($name -eq 'ConstructionTests'){$text=$text.Replace('main.Data.Money==160','main.Data.Money==600').Replace('main.Data.Resources[2]==40','main.Data.Resources[2]==100')}
 # Keep the established logistics fixtures at their original stock levels;
 # PlayerExperienceChecks separately exercises the complete new-village grant.
 if($name -eq 'LogisticsTests'){$text=$text.Replace('World w=new World();w.Data.Buildings.Add','World w=new World();w.Data.Money=160;w.Data.Resources=new double[]{40,30,40,10};w.Data.Buildings.Add')}
 if($name -eq 'EconomyTests'){$text=$text.Replace('w.Data.Resources[0]==3,"Recolte manuelle de secours"','w.Data.Resources[0]==0,"Les clics ne créent plus de ressources"')}
 [IO.File]::WriteAllText((Join-Path $output "$name.cs"),$text)
}
