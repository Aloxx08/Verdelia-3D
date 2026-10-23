using System;
using System.Drawing;
using System.Collections.Generic;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static void AddTriangles(Dictionary<long,int> result,float[] data,int vertices){
  for(int i=0;i<vertices*11;i+=33){long hash=17;unchecked{for(int j=0;j<33;j++)hash=hash*31+data[i+j].GetHashCode();}int count;result.TryGetValue(hash,out count);result[hash]=count+1;}
 }
 static void BatchTriangles(Dictionary<long,int> result,Renderer.Batch batch){AddTriangles(result,batch.Data,batch.VertexCount);if(batch.Parts!=null)foreach(Renderer.Batch part in batch.Parts)BatchTriangles(result,part);}
 static void CheckStaticGeometry(PrototypeWindow game,string label){
  Mesh reference=ReferenceObjects(game.World);Dictionary<long,int> expected=new Dictionary<long,int>(),actual=new Dictionary<long,int>();
  AddTriangles(expected,reference.Data(),reference.Count);BatchTriangles(actual,game.Scene.Renderer.Objects);
  bool same=expected.Count==actual.Count;foreach(KeyValuePair<long,int> pair in expected){int count;if(!actual.TryGetValue(pair.Key,out count)||count!=pair.Value)same=false;}
  Check(same,"Cache statique : geometrie, couleurs et materiaux identiques — "+label);
 }
 static void StaticSceneChecks(){
  World world=LegacyWorld();world.Data.Money=100000;world.Data.Resources=new double[]{10000,10000,10000,10000};
  using(PrototypeWindow game=new PrototypeWindow(world,true)){
   game.CreateControl();game.InitializeRenderer();game.RenderScene();CheckStaticGeometry(game,"initialisation");
   float[] land=game.Scene.Renderer.Land.Data,water=game.Scene.Renderer.Water.Data;
   int shadows=game.Scene.Renderer.ShadowPasses;
   Check(world.Build(0,7,7)==null,"Cache : placement en bordure de region");game.RenderScene();
   Check(game.TerrainBuilds==1&&ReferenceEquals(land,game.Scene.Renderer.Land.Data)&&ReferenceEquals(water,game.Scene.Renderer.Water.Data)&&game.LastRegionsUpdated<=4,"Cache : terrain/eau conserves et au plus quatre regions reconstruites");
   Check(game.Scene.Renderer.ShadowPasses>shadows,"Cache : ombres actualisees apres construction");CheckStaticGeometry(game,"construction et chemins entre regions");
   Building building=world.At(7,7);FinishSites(world);building.Level=3;building.Era=4;game.RenderScene();Check(game.LastRegionsUpdated==1,"Cache : amelioration limitee a une region");CheckStaticGeometry(game,"amelioration");
   world.Data.Age=6;game.RenderScene();CheckStaticGeometry(game,"changement d'age");
   world.Data.Buildings.Remove(building);game.RenderScene();CheckStaticGeometry(game,"retrait et restauration du decor");
   world.Data.Buildings.Clear();game.RenderScene();CheckStaticGeometry(game,"carte sans batiments");
  }
 }
 // Reference monolithique anterieure : oracle de conservation du rendu.
 static Mesh ReferenceObjects(World world){Mesh objects=new Mesh();bool[,] occupied=new bool[Rules.MapSize,Rules.MapSize],paths=new bool[Rules.MapSize,Rules.MapSize];foreach(Building b in world.Data.Buildings)occupied[b.X,b.Y]=true;
   foreach(Building b in world.Data.Buildings)for(int d=-1;d<=1;d++){int x=b.X+d,y=b.Y+1;if(x>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!World.Water(x,y)&&!occupied[x,y])paths[x,y]=true;}
   for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++){if(!occupied[x,y])Models.GroundDetails(objects,x,y);if(paths[x,y]){objects.Ox=objects.Oy=objects.Oz=objects.Angle=0;Models.Path(objects,x,y,paths);}else if(!occupied[x,y]&&!World.Water(x,y)&&world.IsDeposit(x,y)){objects.Ox=x;objects.Oy=y;objects.Oz=Landscape.Height(x+.5f,y+.5f);objects.Angle=0;objects.LowSphere(.45f,.5f,.12f,.29f,.22f,.25f,Color.FromArgb(145,144,132));objects.LowSphere(.7f,.36f,.07f,.14f,.17f,.15f,Color.FromArgb(174,171,150));}else if(!occupied[x,y]&&!World.Water(x,y)&&world.IsForest(x,y))Models.Tree(objects,x+.22f+Landscape.Seed(x+21,y)*.56f,y+.22f+Landscape.Seed(x,y+17)*.56f,1.25f+(x+y)%3*.3f,false);}
   for(int x=-3;x<Rules.MapSize+4;x+=3)for(int y=-3;y<Rules.MapSize+4;y+=3)if((x<0||y<0||x>=Rules.MapSize||y>=Rules.MapSize)&&!World.Water(x,y))Models.Tree(objects,x+.4f,y+.2f,1.9f+(x*y+40)%3*.3f,false);
   foreach(Building b in world.Data.Buildings)Models.Building(objects,b,world.Data.Age);return objects;}
}
