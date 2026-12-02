using System;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 internal static class RoadVisuals {
  internal static bool[,] Network(World world){
   var paths=new bool[Rules.MapSize,Rules.MapSize];
   for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++)paths[x,y]=world.HasRoad(x,y);
   foreach(var b in world.Data.Buildings)for(int d=-1;d<=1;d++){
    int x=b.X+d,y=b.Y+1;
    if(x>=0&&y>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!World.Water(x,y)&&world.At(x,y)==null)paths[x,y]=true;
   }
   foreach(var b in world.Data.Buildings)if(SoftRealism.Study(b.X,b.Y)&&b.Y+1<Rules.MapSize&&paths[b.X,b.Y+1])paths[b.X,b.Y]=true;
   return paths;
  }
  internal static void Entrance(Mesh m,int x,int y){
   if(!SoftRealism.Study(x,y))return;
   m.Ox=m.Oy=m.Oz=m.Angle=0;m.FollowTerrain=true;m.Material=10;
   for(int j=0;j<8;j++){
    float a=y+.56f+j*.055f,b=a+.055f;
    m.Quad(SoftRealism.RoadPoint(x+.28f,a,.026f),SoftRealism.RoadPoint(x+.72f,a,.026f),SoftRealism.RoadPoint(x+.72f,b,.026f),SoftRealism.RoadPoint(x+.28f,b,.026f),Color.FromArgb(129,108,79));
   }
   m.Material=0;m.FollowTerrain=false;
  }
  internal static void Surface(Mesh m,int x,int y,bool[,] paths){
   if(SoftRealism.Study(x,y)){Trail(m,x,y,paths);return;}
   bool west=x>0&&paths[x-1,y],east=x+1<Rules.MapSize&&paths[x+1,y],north=y>0&&paths[x,y-1],south=y+1<Rules.MapSize&&paths[x,y+1];
   float left=west?0:.14f,right=east?1:.86f,top=north?0:.14f,bottom=south?1:.86f;
   m.Ox=m.Oy=m.Oz=m.Angle=0;m.FollowTerrain=true;m.Material=2;
   const int steps=12;
   for(int i=0;i<steps;i++)for(int j=0;j<steps;j++){
    float u=(i+.5f)/steps,v=(j+.5f)/steps;
    if(!((u>=left&&u<=right&&v>=.14f&&v<=.86f)||(v>=top&&v<=bottom&&u>=.14f&&u<=.86f)))continue;
    int seed=Math.Abs((x*steps+i)*7381^(y*steps+j)*193),shade=seed%9;
    float a=x+i/(float)steps,b=y+j/(float)steps,c=a+1f/steps,d=b+1f/steps;
    const float z=.035f;
    var color=Color.FromArgb(143+shade,125+shade,95+shade);
    m.Quad(SoftRealism.RoadPoint(a,b,z),SoftRealism.RoadPoint(c,b,z),SoftRealism.RoadPoint(c,d,z),SoftRealism.RoadPoint(a,d,z),color);
    // Low, irregular shoulders soften the exposed edges without a raised slab.
    var rim=Color.FromArgb(122,118,80);
    if(i==2&&!west)m.Quad(SoftRealism.RoadPoint(a-.035f,b,.008f),SoftRealism.RoadPoint(a,b,z),SoftRealism.RoadPoint(a,d,z),SoftRealism.RoadPoint(a-.035f,d,.008f),rim);
    if(i==9&&!east)m.Quad(SoftRealism.RoadPoint(c,b,z),SoftRealism.RoadPoint(c+.035f,b,.008f),SoftRealism.RoadPoint(c+.035f,d,.008f),SoftRealism.RoadPoint(c,d,z),rim);
    if(j==2&&!north)m.Quad(SoftRealism.RoadPoint(a,b-.035f,.008f),SoftRealism.RoadPoint(c,b-.035f,.008f),SoftRealism.RoadPoint(c,b,z),SoftRealism.RoadPoint(a,b,z),rim);
    if(j==9&&!south)m.Quad(SoftRealism.RoadPoint(a,d,z),SoftRealism.RoadPoint(c,d,z),SoftRealism.RoadPoint(c,d+.035f,.008f),SoftRealism.RoadPoint(a,d+.035f,.008f),rim);
    if(seed%19==0){m.Material=0;m.LowSphere(x+u,y+v,z+.004f,.013f,.01f,.007f,Color.FromArgb(166,153,126));m.Material=2;}
   }
   m.Material=0;m.FollowTerrain=false;
  }
  static void Trail(Mesh m,int x,int y,bool[,] paths){
   bool west=x>0&&paths[x-1,y],east=x+1<Rules.MapSize&&paths[x+1,y],north=y>0&&paths[x,y-1],south=y+1<Rules.MapSize&&paths[x,y+1];
   m.Ox=m.Oy=m.Oz=m.Angle=0;m.FollowTerrain=true;m.Material=10;
   const int n=16;
   for(int i=0;i<n;i++)for(int j=0;j<n;j++){
    float u=(i+.5f)/n,v=(j+.5f)/n,dx=u-.5f,dy=v-.5f;
    bool inside=dx*dx+dy*dy<.27f*.27f||(Math.Abs(dy)<.25f&&((west&&u<.5f)||(east&&u>.5f)))||(Math.Abs(dx)<.25f&&((north&&v<.5f)||(south&&v>.5f)));
    if(!inside)continue;
    float a=x+i/(float)n,b=y+j/(float)n,c=a+1f/n,d=b+1f/n;
    int seed=Math.Abs((x*n+i)*7381^(y*n+j)*193);
    m.Quad(SoftRealism.RoadPoint(a,b,.026f),SoftRealism.RoadPoint(c,b,.026f),SoftRealism.RoadPoint(c,d,.026f),SoftRealism.RoadPoint(a,d,.026f),Color.FromArgb(129,108,79));
    if(seed%43==0){m.Material=0;m.LowSphere(a+.03f,b+.03f,.031f,.011f,.008f,.005f,Color.FromArgb(141,132,109));m.Material=10;}
   }
   m.Material=0;m.FollowTerrain=false;
  }
 }
}
