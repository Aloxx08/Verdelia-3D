using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  public void RenderScene(){Renderer gpu=Scene.Renderer;if(gpu==null)return;Life.Sync();int signature=World.Data.Age;unchecked{foreach(Building b in World.Data.Buildings)signature=signature*31+b.Kind*600+b.X*Rules.MapSize+b.Y+b.Level*17000+(b.Era+1)*100000;}
   if(signature!=sceneSignature){RebuildScene();sceneSignature=signature;overlayKey=null;lastActorTime=-1;}
   bool detailed=Camera.Distance<14;if(lastActorTime<0||Life.Time-lastActorTime>=.032||lastActorCount!=Life.Actors.Count||detailed!=actorsDetailed||lastConvoyId!=(World.Data.Convoy==null?0:World.Data.Convoy.Id)){actors.Clear();foreach(AmbientActor actor in Life.Actors)if(actor.Kind==AmbientKind.Villager)Models.Resident(actors,actor,World.Data.Age,Camera.Distance<14&&Math.Abs(actor.X-Camera.X)<4&&Math.Abs(actor.Y-Camera.Y)<4);else Models.Animal(actors,actor);
   foreach(Building b in World.Data.Buildings)if(b.Kind==5&&(b.Era<0?World.Data.Age:b.Era)==4){actors.Ox=b.X;actors.Oy=b.Y;actors.Oz=Landscape.BuildingBase(b.X,b.Y);actors.Angle=0;float a=(float)Life.Time*.55f;for(int i=0;i<4;i++){float angle=a+i*(float)Math.PI/2;V3 hub=new V3(.49f,.8f,1.31f),tip=hub+new V3((float)Math.Cos(angle)*.75f,0,(float)Math.Sin(angle)*.75f);actors.Beam(hub,tip,.018f,Color.FromArgb(110,78,46));V3 side=new V3(-(float)Math.Sin(angle)*.15f,0,(float)Math.Cos(angle)*.15f),inner=hub+(tip-hub)*.35f;actors.Quad(inner,inner+side,tip+side,tip,Color.FromArgb(218,200,158));}}
   Models.RiverConvoy(actors,World,Life.Time,debt);lastConvoyId=World.Data.Convoy==null?0:World.Data.Convoy.Id;gpu.Upload(gpu.Actors,actors,true);lastActorTime=Life.Time;lastActorCount=Life.Actors.Count;actorsDetailed=detailed;}UpdateOverlay();gpu.DrawFrame(Camera,Scene.ClientSize.Width,Scene.ClientSize.Height,Life.Time,Selected<0?.32f:.48f,Shadows);
  }
  void RebuildScene(){terrain.Clear();objects.Clear();water.Clear();Models.Terrain(terrain);Models.Water(water);bool[,] occupied=new bool[Rules.MapSize,Rules.MapSize],paths=new bool[Rules.MapSize,Rules.MapSize];foreach(Building b in World.Data.Buildings)occupied[b.X,b.Y]=true;
   foreach(Building b in World.Data.Buildings)for(int d=-1;d<=1;d++){int x=b.X+d,y=b.Y+1;if(x>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!World.Water(x,y)&&!occupied[x,y])paths[x,y]=true;}
   for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++){if(!occupied[x,y])Models.GroundDetails(objects,x,y);if(paths[x,y]){objects.Ox=objects.Oy=objects.Oz=objects.Angle=0;Models.Path(objects,x,y,paths);}else if(!occupied[x,y]&&!World.Water(x,y)&&World.IsDeposit(x,y)){objects.Ox=x;objects.Oy=y;objects.Oz=Landscape.Height(x+.5f,y+.5f);objects.Angle=0;objects.LowSphere(.45f,.5f,.12f,.29f,.22f,.25f,Color.FromArgb(145,144,132));objects.LowSphere(.7f,.36f,.07f,.14f,.17f,.15f,Color.FromArgb(174,171,150));}else if(!occupied[x,y]&&!World.Water(x,y)&&World.IsForest(x,y))Models.Tree(objects,x+.22f+Landscape.Seed(x+21,y)*.56f,y+.22f+Landscape.Seed(x,y+17)*.56f,1.25f+(x+y)%3*.3f,false);}
   for(int x=-3;x<Rules.MapSize+4;x+=3)for(int y=-3;y<Rules.MapSize+4;y+=3)if((x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)&&!World.Water(x,y))Models.Tree(objects,x+.4f,y+.2f,1.9f+(x*y+40)%3*.3f,false);
   foreach(Building b in World.Data.Buildings)Models.Building(objects,b,World.Data.Age);Renderer gpu=Scene.Renderer;gpu.Upload(gpu.Land,terrain,false);gpu.Upload(gpu.Objects,objects,false);gpu.Upload(gpu.Water,water,false);StaticRebuilds++;
  }
  void UpdateOverlay(){int x=Selected>=0?HoverX:Inspected==null?-1:Inspected.X,y=Selected>=0?HoverY:Inspected==null?-1:Inspected.Y;string error=Selected>=0?World.CanBuild(Selected,x,y):null;string key=Selected+"/"+x+"/"+y+"/"+World.Data.Age+"/"+error;if(key==overlayKey)return;overlayKey=key;overlay.Clear();if(x>=0&&x<Rules.MapSize&&y>=0&&y<Rules.MapSize){overlay.Ox=overlay.Oy=overlay.Oz=overlay.Angle=0;Color color=Selected<0?Color.FromArgb(225,192,111):error==null?Color.FromArgb(106,191,134):Color.FromArgb(211,89,72);overlay.FollowTerrain=true;overlay.Box(x+.015f,y+.015f,.023f,.97f,.97f,.012f,color);overlay.FollowTerrain=false;if(Selected>=0&&!World.Water(x,y)&&World.At(x,y)==null)Models.Building(overlay,new Building(Selected,x,y),World.Data.Age);}Scene.Renderer.Upload(Scene.Renderer.Overlay,overlay,true);}
 }
}

