using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static void LandscapeChecks(){
  Check(Rules.MapSize==64&&Rules.MapSize*Rules.MapSize>576*7,"Carte de 64 x 64 : plus de sept fois la surface initiale");
  bool legacy=true;for(int x=0;x<24;x++)for(int y=0;y<24;y++){bool old=x>=19+(y<7?1:0)&&x<=21+(y<7?1:0);if(World.Water(x,y)!=old)legacy=false;}Check(legacy,"Toutes les anciennes parcelles de terre et de riviere restent compatibles");
  float peak=0;int bx=-1,by=-1,sx=-1,sy=-1;for(int x=25;x<Rules.MapSize;x++)for(int y=1;y<Rules.MapSize-1;y++){peak=Math.Max(peak,Landscape.Height(x+.5f,y+.5f));if(!World.Water(x,y)&&Landscape.Slope(x,y)>.6f){sx=x;sy=y;}if(!World.Water(x,y)&&Landscape.Slope(x,y)<.35f&&Landscape.Height(x+.5f,y+.5f)>1){bx=x;by=y;}}
  Check(peak>9&&Landscape.Height(11.5f,11.5f)==0,"Reliefs marques et plaine de depart preservee");Check(World.Water(47,43)&&World.Water(23,60)&&!World.Water(20,60),"Lac et prolongement sinueux de la riviere");
  World world=LegacyWorld();world.Data.Money=10000;world.Data.Resources=new double[]{1000,1000,1000,1000};Check(bx>=24&&world.Build(0,bx,by)==null,"Construction possible au-dela de l'ancienne limite");double money=world.Data.Money;Check(sx>=0&&world.Build(0,sx,sy)!=null&&world.Data.Money==money,"Pentes trop fortes refusees sans debit");
  Camera camera=new Camera(){X=bx+.5f,Y=by+.5f,Distance=12};V3 hit;Check(camera.Ground(600,400,1200,800,out hit)&&Math.Abs(hit.Z-Landscape.Surface(hit.X,hit.Y))<.001f,"Rayon de placement suit le relief reel");
  Mesh m=new Mesh();Models.Resident(m,new AmbientActor(){X=bx+.5f,Y=by+.5f},4);float low=float.MaxValue;float[] data=m.Data();for(int i=0;i<data.Length;i+=11)low=Math.Min(low,data[i+2]);Check(Math.Abs(low-Landscape.Height(bx+.5f,by+.5f))<.03f,"Habitants poses sur le sol en altitude");
  bool[,] paths=new bool[Rules.MapSize,Rules.MapSize];paths[bx,by]=true;m.Clear();Models.Path(m,bx,by,paths);bool follows=true;data=m.Data();for(int i=0;i<data.Length;i+=11)if(Math.Abs(data[i+2]-Landscape.Height(data[i],data[i+1]))>.02f)follows=false;Check(follows,"Chemins epousent les pentes sans flotter");
  string path=Path.Combine(TestRoot,"terrain-test-"+Guid.NewGuid().ToString("N")+".xml");try{SaveStore.Save(world,path);string message;World loaded=SaveStore.Load(path,out message);Check(loaded.At(bx,by)!=null,"Sauvegarde des constructions sur la carte agrandie");}finally{if(File.Exists(path))File.Delete(path);}
 }
}