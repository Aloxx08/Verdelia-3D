using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;

using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  public void RenderScene(){Renderer gpu=Scene.Renderer;if(gpu==null)return;gpu.UpdateSites(World,(float)debt);gpu.SyncBuilders(World,(float)debt);bool articulated=gpu.SyncPorters(World,(float)(debt/.1));Life.Sync();gpu.SyncResidents(Life,World.Data.Age);int signature=World.Data.Age+World.RoadRevision*17;unchecked{foreach(Building b in World.Data.Buildings)signature=signature*31+b.Kind*600+b.X*Rules.MapSize+b.Y+b.Level*17000+(b.Era+1)*100000+(b.UnderConstruction?1:0)*1000000;}
   if(signature!=sceneSignature){RebuildScene();sceneSignature=signature;overlayKey=null;lastActorTime=-1;}
   bool detailed=Camera.Distance<14;if(lastActorTime<0||Life.Time>lastActorTime||lastActorCount!=Life.Actors.Count||detailed!=actorsDetailed||lastConvoyId!=(World.Data.Convoy==null?0:World.Data.Convoy.Id)){actors.Clear();foreach(AmbientActor actor in Life.Actors)if(actor.Kind!=AmbientKind.Villager)Models.Animal(actors,actor);
   foreach(Building b in World.Data.Buildings)if(!b.UnderConstruction&&b.Kind==5&&(b.Era<0?World.Data.Age:b.Era)==4){actors.Ox=b.X;actors.Oy=b.Y;actors.Oz=Landscape.BuildingBase(b.X,b.Y);actors.Angle=0;float a=(float)Life.Time*.55f;for(int i=0;i<4;i++){float angle=a+i*(float)Math.PI/2;V3 hub=new V3(.49f,.8f,1.31f),tip=hub+new V3((float)Math.Cos(angle)*.75f,0,(float)Math.Sin(angle)*.75f);actors.Beam(hub,tip,.018f,Color.FromArgb(110,78,46));V3 side=new V3(-(float)Math.Sin(angle)*.15f,0,(float)Math.Cos(angle)*.15f),inner=hub+(tip-hub)*.35f;actors.Quad(inner,inner+side,tip+side,tip,Color.FromArgb(218,200,158));}}
   foreach(Building site in World.Data.Buildings)if(site.UnderConstruction&&!gpu.ArticulatedBuilders)Models.ConstructionWorkers(actors,site,World.BuildingEra(site));
   if(!articulated)Models.LogisticsPorters(actors,World);Models.RiverConvoy(actors,World,Life.Time,debt);lastConvoyId=World.Data.Convoy==null?0:World.Data.Convoy.Id;gpu.Upload(gpu.Actors,actors,true);lastActorTime=Life.Time;lastActorCount=Life.Actors.Count;actorsDetailed=detailed;}UpdateRoadScene();UpdateLogisticsPaths();UpdateOverlay();gpu.DrawFrame(Camera,Scene.ClientSize.Width,Scene.ClientSize.Height,Life.Time,Selected<0?.32f:.48f,Shadows);
  }
  readonly StaticSceneCache staticScene=new StaticSceneCache();
  public int LastRegionsUpdated {get{return staticScene.RegionsUpdated;}}
  public int TerrainBuilds {get{return staticScene.TerrainBuilds;}}
  void RebuildScene(){staticScene.Update(World,Scene.Renderer);StaticRebuilds++;}
  void UpdateOverlay(){int x=RoadMode||Selected>=0?HoverX:Inspected==null?-1:Inspected.X,y=RoadMode||Selected>=0?HoverY:Inspected==null?-1:Inspected.Y;string error=RoadMode?World.CanRoad(x,y,RemoveRoad):Selected>=0?World.CanBuild(Selected,x,y):null;string key=roadPreviewRevision+"/"+World.RoadRevision+"/"+RoadMode+"/"+RemoveRoad+"/"+Selected+"/"+x+"/"+y+"/"+World.Data.Age+"/"+error;if(key==overlayKey)return;overlayKey=key;overlay.Clear();DrawRoadPreview(overlay);if(x>=0&&x<Rules.MapSize&&y>=0&&y<Rules.MapSize){overlay.Ox=overlay.Oy=overlay.Oz=overlay.Angle=0;Color color=Selected<0&&!RoadMode?Color.FromArgb(225,192,111):error==null?Color.FromArgb(106,191,134):Color.FromArgb(211,89,72);overlay.FollowTerrain=true;if(atlasBrand!=null&&!RoadMode)AtlasCorners(overlay,x,y,error!=null);else overlay.Box(x+.015f,y+.015f,.023f,.97f,.97f,.012f,color);overlay.FollowTerrain=false;if(World.LocalMarkets&&(Selected==1||Selected<0&&Inspected!=null&&Inspected.Kind==1&&!Inspected.UnderConstruction))DrawMarketCoverage(overlay,x,y);if(World.LocalKnowledge&&(Selected==4||Selected<0&&Inspected!=null&&Inspected.Kind==4&&!Inspected.UnderConstruction))DrawKnowledgeCoverage(overlay,x,y);if(World.LocalNature&&(Selected==3||Selected<0&&Inspected!=null&&Inspected.Kind==3&&!Inspected.UnderConstruction))DrawNatureCoverage(overlay,x,y);if(Selected==Rules.Warehouse)DrawDepotCoverage(overlay,x,y);if(Selected>=0&&!World.Water(x,y)&&World.At(x,y)==null)Models.Building(overlay,new Building(Selected,x,y),World.Data.Age);}Scene.Renderer.Upload(Scene.Renderer.Overlay,overlay,true);}
 }
}

