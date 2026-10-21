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
 static void ModelChecks(){
  Mesh m=new Mesh();bool valid=true;for(int age=0;age<8;age++)for(int kind=0;kind<Rules.Types.Length;kind++)for(int level=1;level<=3;level++){m.Clear();Models.Building(m,new Building(kind,10,10){Era=age,Level=level},age);float[] data=m.Data();valid&=data.Length==m.Count*11&&m.Count>0;for(int i=0;i<data.Length;i++)if(float.IsNaN(data[i])||float.IsInfinity(data[i]))valid=false;}Check(valid,"Geometrie et materiaux valides pour les 288 variantes de batiments");
  m.Clear();Models.Resident(m,new AmbientActor(){Id=1,X=0,Y=0},4,false);int distant=m.Count;m.Clear();Models.Resident(m,new AmbientActor(){Id=1,X=0,Y=0},4,true);Check(m.Count>distant,"Details du visage reserves au zoom rapproche");
  m.Clear();m.Sphere(0,0,0,1,1,1,Color.White);float[] sphere=m.Data();bool smooth=true;for(int i=0;i<sphere.Length;i+=11){float dot=sphere[i]*sphere[i+3]+sphere[i+1]*sphere[i+4]+sphere[i+2]*sphere[i+5];if(dot<.99f)smooth=false;}Check(smooth,"Normales lissees orientees vers l'exterieur des surfaces courbes");
  bool peopleValid=true;for(int age=0;age<8;age++)for(int id=0;id<6;id++)for(int lod=0;lod<2;lod++){m.Clear();Models.Resident(m,new AmbientActor(){Id=id,X=0,Y=0},age,lod==1);peopleValid&=FiniteModel(m);}
  Check(peopleValid,"Habitants detailles valides pour huit epoques, six variantes et deux niveaux de detail");
  bool treesValid=true;for(int i=0;i<8;i++){m.Clear();Models.Tree(m,i,i+2,1.2f+i*.1f,i%2==0);treesValid&=FiniteModel(m)&&m.Count<12000;}
  Check(treesValid,"Arbres feuillus et coniferes valides avec un budget de geometrie borne");
  m.Clear();Models.Tree(m,10,12,1.7f,true);float[] crown=m.Data();m.Clear();Models.Tree(m,10,12,1.7f,true);float[] repeated=m.Data();bool stable=crown.Length==repeated.Length;for(int i=0;stable&&i<crown.Length;i++)stable=crown[i]==repeated[i];
  Check(stable,"Geometrie vegetale reproductible sans variation aleatoire au redessin");
 }
 static bool FiniteModel(Mesh model){float[] vertices=model.Data();if(vertices.Length==0)return false;foreach(float value in vertices)if(float.IsNaN(value)||float.IsInfinity(value))return false;for(int i=0;i<vertices.Length;i+=11){float length=vertices[i+3]*vertices[i+3]+vertices[i+4]*vertices[i+4]+vertices[i+5]*vertices[i+5];if(length<.9f||length>1.1f)return false;}return true;}
 static void DetailPreviews(){
  using(PrototypeWindow game=new PrototypeWindow(Demo(4,12),true)){game.CreateControl();game.InitializeRenderer();game.Camera.X=10;game.Camera.Y=8;game.Camera.Distance=8;game.Camera.Pitch=.62f;game.Camera.Yaw=1.2f;game.Life.Tick(2);FullPreview(game,"apercu-3d-architecture-detail.png");
   game.Camera.X=7.5f;game.Camera.Y=7.5f;game.Camera.Distance=4.2f;game.Camera.Pitch=.47f;game.Camera.Yaw=1.04f;FullPreview(game,"apercu-3d-maison-realiste.png");
   Mesh stage=new Mesh(),people=new Mesh(),empty=new Mesh();stage.Material=10;stage.Box(8,8,-.06f,6,6,.055f,Color.FromArgb(146,134,111));
   int[] ages={0,4,7};for(int i=0;i<3;i++)Models.Resident(people,new AmbientActor(){Id=i+1,X=10+i*.65f,Y=11,DirectionX=0,DirectionY=1},ages[i],true);
   game.Scene.Renderer.Upload(game.Scene.Renderer.Land,stage,false);game.Scene.Renderer.Upload(game.Scene.Renderer.Objects,empty,false);game.Scene.Renderer.Upload(game.Scene.Renderer.Water,empty,false);game.Scene.Renderer.Upload(game.Scene.Renderer.Actors,people,true);game.Scene.Renderer.Upload(game.Scene.Renderer.Overlay,empty,true);
   game.Camera.X=10.65f;game.Camera.Y=11;game.Camera.Yaw=1.57f;game.Camera.Pitch=.24f;game.Camera.Distance=2.6f;game.Scene.Renderer.DrawFrame(game.Camera,game.Scene.Width,game.Scene.Height,3,0,true);using(Bitmap image=game.Scene.Renderer.Capture(game.Scene.Width,game.Scene.Height))image.Save("apercu-3d-habitants-detail.png",ImageFormat.Png);
  }
 }
}

