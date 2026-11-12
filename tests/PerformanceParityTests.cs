using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Xml.Serialization;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static bool SameRoute(List<Point> a,List<Point> b){if(a==null||b==null)return a==b;if(a.Count!=b.Count)return false;for(int i=0;i<a.Count;i++)if(a[i]!=b[i])return false;return true;}
 static string State(World w){using(StringWriter writer=new StringWriter()){new XmlSerializer(typeof(SaveData)).Serialize(writer,w.Data);return writer.ToString();}}
 static void PerformanceParity(){  bool geometry=true;for(int age=0;age<8;age++)foreach(bool detailed in new bool[]{false,true}){Mesh original=new Mesh(){UncachedRounds=true},cached=new Mesh();AmbientActor actor=new AmbientActor(){Id=3,X=10.2f,Y=9.8f,Phase=1.3f,DirectionX=.7f,DirectionY=.3f};Models.Resident(original,actor,age,detailed);Models.Resident(cached,actor,age,detailed);float[] first=original.Data(),second=cached.Data();geometry&=first.Length==second.Length;for(int i=0;i<first.Length&&geometry;i++)geometry&=first[i]==second[i];}Check(geometry,"Formes arrondies : sommets, normales, couleurs et matériaux identiques aux huit époques");
  World w=LogisticsWorld();Building target=new Building(7,5,5){Era=0};w.Data.Buildings.Add(target);
  for(int network=0;network<2;network++){if(network==1)for(int x=3;x<16;x++)w.SetRoad(x,6,false);bool equal=true;for(int x=2;x<18;x+=2)for(int y=2;y<18;y+=2){equal&=SameRoute(w.LogisticsRoute(x,y,target),w.UncachedLogisticsRoute(x,y,target));equal&=SameRoute(w.LogisticsRoute(x,y,target),w.UncachedLogisticsRoute(x,y,target));}Check(equal,"Optimisation : trajets identiques, réseau "+network);}
  List<Point> route=w.LogisticsRoute(10,10,target);if(route!=null)route.Clear();Check(SameRoute(w.LogisticsRoute(10,10,target),w.UncachedLogisticsRoute(10,10,target)),"Cache : la liste retournée reste indépendante");
  Building obstacle=new Building(3,6,5);w.Data.Buildings.Add(obstacle);Check(SameRoute(w.LogisticsRoute(10,10,target),w.UncachedLogisticsRoute(10,10,target)),"Cache : construction invalide les trajets");
  obstacle.X=7;target.Y=4;w.Data.Roads[3*64+6]=false;Check(SameRoute(w.LogisticsRoute(10,10,target),w.UncachedLogisticsRoute(10,10,target)),"Cache : déplacement et retrait de chemin détectés");
  World a=LogisticsWorld(),b=LogisticsWorld();b.UncachedRoutes=true;foreach(World city in new World[]{a,b}){city.Data.Buildings.Add(new Building(7,5,11){Era=0});city.Data.Buildings.Add(new Building(2,7,9){Era=0});for(int x=4;x<12;x++)city.SetRoad(x,10,false);}
  bool identical=true;for(int i=0;i<600;i++){if(i==200){a.SetRoad(6,10,true);b.SetRoad(6,10,true);}a.Tick(.1);b.Tick(.1);if(i%100==0)identical&=State(a)==State(b);}Check(identical&&State(a)==State(b),"Optimisation : état sauvegardé identique après 600 pas et retrait de chemin");
  using(PrototypeWindow game=new PrototypeWindow(a,true)){game.CreateControl();game.InitializeRenderer();
   foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}){game.ClientSize=size;bool same=true;foreach(System.Windows.Forms.Control c in game.Controls)if(c is HudPane){HudPane pane=(HudPane)c;using(Bitmap original=new Bitmap(c.Width,c.Height))using(Bitmap cached=new Bitmap(c.Width,c.Height)){foreach(bool cache in new bool[]{false,true})using(Graphics g=Graphics.FromImage(cache?cached:original)){g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;game.UncachedPanels=!cache;pane.Buttons.Clear();pane.Draw(g);}same&=ImageHash(original)==ImageHash(cached);}}Check(same,"Cache interface : pixels identiques à "+size.Width);}
   foreach(float distance in new float[]{8,22,100}){game.Camera.Distance=distance;foreach(float yaw in new float[]{.1f,1.7f,3.8f}){game.Camera.Yaw=yaw;game.Scene.Renderer.Unculled=true;typeof(Renderer).GetField("shadowDirty",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(game.Scene.Renderer,true);game.RenderScene();using(Bitmap original=game.Scene.Renderer.Capture(game.Scene.Width,game.Scene.Height)){game.Scene.Renderer.Unculled=false;typeof(Renderer).GetField("shadowDirty",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(game.Scene.Renderer,true);game.RenderScene();using(Bitmap optimized=game.Scene.Renderer.Capture(game.Scene.Width,game.Scene.Height))Check(ImageHash(original)==ImageHash(optimized),"Visibilité : pixels et ombres identiques, distance "+distance+", angle "+yaw);}}}
  }
 }
}
