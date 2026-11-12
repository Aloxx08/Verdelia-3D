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
 [IO.File]::WriteAllText((Join-Path $output "$name.cs"),$text)
}
