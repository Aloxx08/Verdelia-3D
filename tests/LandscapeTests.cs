using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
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
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"terrain-test-"+Guid.NewGuid().ToString("N")+".xml");try{SaveStore.Save(world,path);string message;World loaded=SaveStore.Load(path,out message);Check(loaded.At(bx,by)!=null,"Sauvegarde des constructions sur la carte agrandie");}finally{if(File.Exists(path))File.Delete(path);}
 }
 static void LandscapePreviews(){
  using(PrototypeWindow game=new PrototypeWindow(Demo(4,12),true)){game.CreateControl();game.InitializeRenderer();game.Camera.X=32;game.Camera.Y=32;game.Camera.Distance=104;game.Camera.Pitch=.88f;game.Camera.Yaw=1.25f;FullPreview(game,"apercu-3d-carte-etendue.png");game.Camera.X=46;game.Camera.Y=34;game.Camera.Distance=40;game.Camera.Pitch=.58f;game.Camera.Yaw=1.8f;FullPreview(game,"apercu-3d-reliefs-lac.png");
   HudPane map=null;foreach(Control c in game.Controls)if(c is HudPane&&c.Name=="MiniMap")map=(HudPane)c;CheckHud(map,"Mini-carte cliquable");map.Pointer=new Point(140,145);int count=game.World.Data.Buildings.Count;map.Buttons[0].Action();Check(game.Camera.X>24&&game.Camera.Y>24&&game.World.Data.Buildings.Count==count,"Mini-carte deplace la camera sans construire");
   game.World.Data.Money=10000;game.World.Data.Resources=new double[]{1000,1000,1000,1000};Building elevated=null;for(int x=45;x<58&&elevated==null;x++)for(int y=8;y<20;y++)if(Landscape.Height(x+.5f,y+.5f)>5&&game.World.CanBuild(0,x,y)==null){game.World.Build(0,x,y);elevated=game.World.At(x,y);break;}
   Check(elevated!=null,"Habitat constructible sur les plateaux en altitude");game.Camera.X=elevated.X+.5f;game.Camera.Y=elevated.Y+.5f;game.Camera.Distance=10;game.Camera.Pitch=.65f;game.Camera.Yaw=1.3f;FullPreview(game,"apercu-3d-construction-relief.png");PointF roof=game.Camera.Project(new V3(elevated.X+.5f,elevated.Y+.5f,Landscape.BuildingBase(elevated.X,elevated.Y)+.7f),game.Scene.Width,game.Scene.Height);Check(game.PickAt((int)roof.X,(int)roof.Y)==elevated,"Selection d'un batiment en altitude respecte son socle");
  }
 }
}


