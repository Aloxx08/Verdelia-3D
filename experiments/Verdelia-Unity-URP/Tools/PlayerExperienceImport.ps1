param([string]$Name,[string]$Text)
# Unity-only adaptations. Historical sources and save defaults stay untouched.
switch ($Name) {
 'SurfaceGeometry.cs' {
  $Text=$Text.Replace('public void LeafCluster(','internal void OriginalLeafCluster(')
 }
 'MainBuildingModels.cs' {
  $Text=$Text.Replace('m.Material=7;m.Sphere(.5f,.42f,.11f','m.Material=SoftRealism.Enabled?13:7;m.Sphere(.5f,.42f,.11f')
 }
 'HudTheme.cs' {
  $Text=$Text.Replace('void DrawPanelOriginal(','void LegacyDrawPanelOriginal(').Replace('void Button(','void LegacyButton(').Replace('new Font("Georgia",','new Font("Segoe UI",')
 }
 'Hud.cs' {
  $Text=$Text.Replace('Color.FromArgb(88,77,56)','Color.FromArgb(83,91,87)').Replace('Color.FromArgb(176,168,148)','Color.FromArgb(172,183,177)').Replace('Color.FromArgb(237,228,208)','Color.FromArgb(238,242,235)')
 }
 'FoundationHud.cs' {
  $Text=$Text.Replace('   DrawPortrait(g,Rules.MainBuilding,0,1,new RectangleF(18,58,112,112));','   using(var paper=new SolidBrush(Paper))g.FillRectangle(paper,18,58,112,112);'+"`n"+'   DrawPortrait(g,Rules.MainBuilding,0,1,new RectangleF(18,58,112,112));')
 }
 'BuildingPortraits.cs' {
  $Text=$Text.Replace('   g.DrawImage(portrait,rect);','   float scale=Math.Min(rect.Width/portrait.Width,rect.Height/portrait.Height);'+"`n"+'   g.DrawImage(portrait,new RectangleF(rect.X+(rect.Width-portrait.Width*scale)/2,rect.Y+(rect.Height-portrait.Height*scale)/2,portrait.Width*scale,portrait.Height*scale));')
 }
 'GameModel.cs' {
  $Text=$Text.Replace('Data=new SaveData(){FoundingState=1};','Data=new SaveData(){FoundingState=1};StartVillage();')
  $Text=$Text.Replace('public void Harvest(int resource){if(AwaitingFoundation||resource<0||resource>2)return;ChangeResource(resource,resource==2?4:3);}','public void Harvest(int resource) { /* Manual resource clicks are disabled in Unity. */ }')
  $Text=$Text.Replace('public void Gather() { if(!AwaitingFoundation)Data.Money+=ClickValue; }','public void Gather() { /* Income comes from the village economy. */ }')
  $Text=$Text.Replace('return (3+Math.Floor(Data.Population/25))*(1+Data.Age*.65);','return 0;')
  $Text=$Text.Replace('if(Data.Money<Price(kind))return "Il manque de l''argent pour cette construction.";','')
  $Text=$Text.Replace('return Missing(BuildCost(kind));','return BuildBudgetError(kind);')
  $Text=$Text.Replace('if(Data.Money<UpgradePrice(b))return "Il manque de l''argent pour améliorer.";','')
  $Text=$Text.Replace('return Missing(UpgradeCost(b));','return BudgetError(UpgradePrice(b),UpgradeCost(b));')
  $Text=$Text.Replace('if(Data.Knowledge<ResearchScience(slot)||Data.Money<ResearchMoney(slot))return "Il manque de l''argent ou des points de savoir.";','string budget=BudgetError(ResearchMoney(slot),null,ResearchScience(slot));if(budget!=null)return budget;')
  $Text=$Text.Replace('for(int i=0;i<4;i++)if(Data.Resources[i]<cost[i])return "Il manque "+Math.Ceiling(cost[i]-Data.Resources[i])+" "+Rules.ResourceNames[i].ToLowerInvariant()+".";return null;','var missing=BudgetShortages(0,cost);return missing.Length==0?null:"Il manque : "+string.Join(" · ",missing);')
  $Text=[regex]::Replace($Text,'(?m)^[\t ]+\r?$','')
 }
 'StrategyHud.cs' {
  $Text=$Text.Replace('   Button(g,sidebar,"Mobiliser +"+N(World.ClickValue),new RectangleF(actions,10,144,28),delegate{World.Gather();InvalidateHud();},true);','')
  $Text=$Text.Replace('    Button(g,sidebar,i==2?"Cueillir +4":"Récolter +3",new RectangleF(x,area.Y+95,width,28),delegate{World.Harvest(resource);InvalidateHud();},false);','    Wrap(g,"Production automatique · relier au dépôt par un accès libre.",new RectangleF(x,area.Y+96,width,42),12,Muted);')
  $Text=$Text.Replace('RoadMode=false;','RoadMode=false;CancelRoadStroke();')
  $Text=$Text.Replace('FitText(g,error??"Les conditions sont réunies pour cette amélioration.",new RectangleF(area.X,area.Y+83,area.Width,20),11,error==null?Green:Muted,false);','Wrap(g,error??"Les conditions sont réunies pour cette amélioration.",new RectangleF(area.X,area.Y+79,area.Width,38),15,error==null?Green:Gold);')
  $Text=$Text.Replace('FitText(g,N(World.ResearchMoney(i))+" pièces · "+N(World.ResearchScience(i))+" savoir",new RectangleF(x,area.Y+24,width,18),11,Muted,false);','FitText(g,(!done?World.BudgetError(World.ResearchMoney(i),null,World.ResearchScience(i)):null)??(N(World.ResearchMoney(i))+" or · "+N(World.ResearchScience(i))+" savoir"),new RectangleF(x,area.Y+24,width,21),14,Gold,true);')
 }
 'RoadHud.cs' {
  $Text=$Text.Replace('void StartRoad(bool','void LegacyStartRoad(bool').Replace('void DrawRoadCommands(Graphics','void LegacyDrawRoadCommands(Graphics')
 }
 'SceneRendering.cs' {
  $Text=$Text.Replace('Life.Sync();int signature','Life.Sync();gpu.SyncResidents(Life,World.Data.Age);int signature')
  $Text=$Text.Replace('if(actor.Kind==AmbientKind.Villager)Models.Resident(actors,actor,World.Data.Age,Camera.Distance<14&&Math.Abs(actor.X-Camera.X)<4&&Math.Abs(actor.Y-Camera.Y)<4);else Models.Animal(actors,actor);','if(actor.Kind!=AmbientKind.Villager)Models.Animal(actors,actor);')
  $Text=$Text.Replace('overlay.Clear();DrawRoadNetwork(overlay);','overlay.Clear();DrawRoadPreview(overlay);')
  $Text=$Text.Replace('string key=World.RoadRevision+"/"','string key=roadPreviewRevision+"/"+World.RoadRevision+"/"')
  $Text=$Text.Replace('UpdateOverlay();gpu.DrawFrame','UpdateRoadScene();UpdateLogisticsPaths();UpdateOverlay();gpu.DrawFrame')
  $Text=$Text.Replace('gpu.SyncBuilders(World);bool articulated=gpu.SyncPorters(World);','gpu.UpdateSites(World,(float)debt);gpu.SyncBuilders(World,(float)debt);bool articulated=gpu.SyncPorters(World,(float)(debt/.1));')
  $Text=$Text.Replace('b.ConstructionStage*1000000','(b.UnderConstruction?1:0)*1000000').Replace('Life.Time-lastActorTime>=.032','Life.Time>lastActorTime')
  $Text=$Text.Replace('int signature=World.Data.Age;','int signature=World.Data.Age+World.RoadRevision*17;')
 }
 'StaticSceneCache.cs' {
  $Text=$Text.Replace('if(b.X/Size==rx&&b.Y/Size==ry)Models.Building','if(b.X/Size==rx&&b.Y/Size==ry&&(b.UnderConstruction||(!TentPilotAssets.Matches(b,world.Data.Age)&&!ArchitectureAssets.Matches(b,world.Data.Age))))Models.Building')
  $Text=$Text.Replace('}else if(!occupied&&!World.Water(x,y)&&world.IsForest(x,y)){','}else if(!occupied&&!World.Water(x,y)&&world.IsForest(x,y)){if(TreePilotAssets.Replaces(x,y))return;')
  $Text=$Text.Replace('   if(!occupied)Models.GroundDetails','   if(!occupied&&!paths[x,y]&&!world.HasRoad(x,y))SoftRealism.Meadow(m,x,y);'+"`n"+'   if(!occupied)Models.GroundDetails')
  $Text=$Text.Replace('bool[,] paths=new bool[Rules.MapSize,Rules.MapSize];','bool[,] paths=RoadVisuals.Network(world);')
  $Text=$Text.Replace('Models.Path(m,x,y,paths);','RoadVisuals.Surface(m,x,y,paths);')
  $Text=$Text.Replace('if(paths[x,y]){m.Ox=m.Oy=m.Oz=m.Angle=0;RoadVisuals.Surface(m,x,y,paths);}', 'if(occupied&&SoftRealism.Study(x,y)){if(paths[x,y])RoadVisuals.Entrance(m,x,y);}else if(paths[x,y]){m.Ox=m.Oy=m.Oz=m.Angle=0;RoadVisuals.Surface(m,x,y,paths);}')
  $Text=$Text.Replace('b.ConstructionStage','(b.UnderConstruction?1:0)')
  $Text=$Text.Replace('int mask=paths[x,y]?1:0;','int mask=(paths[x,y]?1:0)|(world.HasRoad(x,y)?32:0);')
  $Text=$Text.Replace('   if(!occupied)Models.GroundDetails','   if(world.HasRoad(x,y))return;'+"`n"+'   if(!occupied)Models.GroundDetails')
 }
 'ConstructionModels.cs' {
  $Text=$Text.Replace('   Mesh finished=new Mesh();FinishedBuilding(finished,site,age);','')
  $Text=$Text.Replace('   mesh.AppendConstructionPart(finished,site.ConstructionStage*.23f);','')
  $Text=$Text.Replace('float h=.65f+site.ConstructionStage*.22f;','float h=1.31f;')
 }
 'ResidentModels.cs' {
  $Text=$Text.Replace('Color cloth=age<2?Color.FromArgb(151,132,104):age==3?Cream:Garments[actor.Id%Garments.Length];','Color cloth=CharacterWardrobe.DrawingCloth(age,actor.Id%6);')
 }
}
$Text
