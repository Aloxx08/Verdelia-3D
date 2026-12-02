using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 // CPU geometry and GPU buffers are retained by region for the lifetime of a scene.
 internal sealed class StaticSceneCache {
  const int Size=8;
  readonly string[,] states=new string[Rules.MapSize,Rules.MapSize];
  readonly Mesh scratch=new Mesh();
  bool initialized;
  public int RegionsUpdated {get;private set;}
  public int TerrainBuilds {get;private set;}
  public void Update(World world,Renderer gpu){
   int regions=(Rules.MapSize+Size-1)/Size;
   if(!initialized){
    scratch.Clear();Models.Terrain(scratch);gpu.Upload(gpu.Land,scratch,false);
    scratch.Clear();Models.Water(scratch);gpu.Upload(gpu.Water,scratch,false);
    scratch.Clear();
    for(int x=-3;x<Rules.MapSize+4;x+=3)for(int y=-3;y<Rules.MapSize+4;y+=3)
     if((x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)&&!World.Water(x,y))Models.Tree(scratch,x+.4f,y+.2f,1.9f+(x*y+40)%3*.3f,false);
    gpu.Upload(gpu.Objects,scratch,false);
    gpu.Objects.Parts=new Renderer.Batch[regions*regions];
    for(int i=0;i<gpu.Objects.Parts.Length;i++)gpu.Objects.Parts[i]=new Renderer.Batch();
    TerrainBuilds++;
   }
   Building[,] buildings=new Building[Rules.MapSize,Rules.MapSize];
   bool[,] paths=RoadVisuals.Network(world);
   foreach(Building b in world.Data.Buildings)buildings[b.X,b.Y]=b;
   foreach(Building b in world.Data.Buildings)for(int d=-1;d<=1;d++){
    int x=b.X+d,y=b.Y+1;
    if(x>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!World.Water(x,y)&&buildings[x,y]==null)paths[x,y]=true;
   }
   bool[,] dirty=new bool[regions,regions];
   for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++){
    Building b=buildings[x,y];
    int mask=(paths[x,y]?1:0)|(world.HasRoad(x,y)?32:0);
    if(paths[x,y]){if(x>0&&paths[x-1,y])mask|=2;if(x+1<Rules.MapSize&&paths[x+1,y])mask|=4;if(y>0&&paths[x,y-1])mask|=8;if(y+1<Rules.MapSize&&paths[x,y+1])mask|=16;}
    string state=mask+"/"+(b==null?"":b.Kind+"/"+b.Level+"/"+(b.UnderConstruction?1:0)+"/"+(b.Era<0?world.Data.Age:b.Era));
    if(states[x,y]!=state){dirty[x/Size,y/Size]=true;states[x,y]=state;}
   }
   RegionsUpdated=0;
   for(int rx=0;rx<regions;rx++)for(int ry=0;ry<regions;ry++)if(dirty[rx,ry]){
    scratch.Clear();
    for(int x=rx*Size;x<Math.Min((rx+1)*Size,Rules.MapSize);x++)for(int y=ry*Size;y<Math.Min((ry+1)*Size,Rules.MapSize);y++)Cell(world,scratch,x,y,buildings[x,y]!=null,paths,gpu);
    foreach(Building b in world.Data.Buildings)if(b.X/Size==rx&&b.Y/Size==ry&&(b.UnderConstruction||(!TentPilotAssets.Matches(b,world.Data.Age)&&!ArchitectureAssets.Matches(b,world.Data.Age))))Models.Building(scratch,b,world.Data.Age);
    gpu.Upload(gpu.Objects.Parts[rx*regions+ry],scratch,false);RegionsUpdated++;
   }
   initialized=true;
  }
  static void Cell(World world,Mesh m,int x,int y,bool occupied,bool[,] paths,Renderer gpu){
   if(x==BroadleafTrial.X && y==BroadleafTrial.Y)gpu.HideTrialTree();
   if(!occupied&&!paths[x,y]&&!world.HasRoad(x,y))SoftRealism.Meadow(m,x,y);
   if(world.HasRoad(x,y))return;
   if(!occupied)Models.GroundDetails(m,x,y);
   if(occupied&&SoftRealism.Study(x,y)){if(paths[x,y])RoadVisuals.Entrance(m,x,y);}
   else if(paths[x,y]){m.Ox=m.Oy=m.Oz=m.Angle=0;RoadVisuals.Surface(m,x,y,paths);}
   else if(!occupied&&!World.Water(x,y)&&world.IsDeposit(x,y)){
    m.Ox=x;m.Oy=y;m.Oz=Landscape.Height(x+.5f,y+.5f);m.Angle=0;
    m.LowSphere(.45f,.5f,.12f,.29f,.22f,.25f,Color.FromArgb(145,144,132));m.LowSphere(.7f,.36f,.07f,.14f,.17f,.15f,Color.FromArgb(174,171,150));
   }else if(!occupied&&!World.Water(x,y)&&world.IsForest(x,y)){if(TreePilotAssets.Replaces(x,y))return;if(x==BroadleafTrial.X && y==BroadleafTrial.Y && BroadleafTrial.Enabled){gpu.ShowTrialTree();return;} Models.Tree(m,x+.22f+Landscape.Seed(x+21,y)*.56f,y+.22f+Landscape.Seed(x,y+17)*.56f,1.25f+(x+y)%3*.3f,false);}
  }
 }
}
