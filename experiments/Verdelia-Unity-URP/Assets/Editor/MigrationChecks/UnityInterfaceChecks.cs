using System;
using System.Drawing;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void Paint(HudPane pane){if(pane.Width<1)return;using(var b=new Bitmap(pane.Width,pane.Height))using(var g=Graphics.FromImage(b)){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;pane.Buttons.Clear();pane.Draw(g);}}
 static void UnityInterfaceChecks() {
  string original=System.IO.Path.Combine(TestRoot,"import-original.xml"),copy=System.IO.Path.Combine(TestRoot,"import-unity.xml");
  try {
   SaveStore.Save(LogisticsWorld(),original);string before=System.IO.File.ReadAllText(original);
   World imported=UnitySaveImport.Copy(original,copy);Check(imported.Data.Porters.Count==2&&System.IO.File.ReadAllText(original)==before,"Unity import : copie valide et original intact");
   bool refused=false;try{UnitySaveImport.Copy(original,copy);}catch(System.IO.IOException){refused=true;}Check(refused&&System.IO.File.ReadAllText(original)==before,"Unity import : partie existante protégée");
   refused=false;try{UnitySaveImport.Copy(original,original);}catch(System.IO.IOException){refused=true;}Check(refused,"Unity import : écriture sur l'original refusée");
  }finally{foreach(string path in new[]{original,copy})foreach(string suffix in new[]{"",".bak",".tmp"})if(System.IO.File.Exists(path+suffix))System.IO.File.Delete(path+suffix);}
  var world=LogisticsWorld();world.Data.Money=10000;
  using(var game=new PrototypeWindow(world,"unused",true)) {
   foreach(var size in new[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}) {
    game.ClientSize=size;
    for(int tab=0;tab<5;tab++) {
     game.Tab=tab;foreach(var pane in game.Controls)if(pane.Visible)Paint(pane);
     var panel=game.Controls.Find(p=>p.Name=="Commands");bool bounds=true;
     foreach(var b in panel.Buttons)bounds&=b.Rect.Left>=0&&b.Rect.Top>=0&&b.Rect.Right<=panel.Width&&b.Rect.Bottom<=panel.Height;
     Check(bounds,"Unity interface : onglet "+tab+" à "+size.Width);
    }
    game.ShowBuildingDetails(2,null);var card=game.Controls.Find(p=>p.Name=="BuildingDetails");Paint(card);Check(card.Visible&&card.Buttons.Count>=2,"Unity fiche défilante à "+size.Width);
   }
   game.ClientSize=new Size(1500,940);game.Tab=2;game.Inspected=null;
   var commands=game.Controls.Find(p=>p.Name=="Commands");Paint(commands);
   var build=commands.Buttons.Find(b=>b.Label=="Construire");Check(build!=null&&build.Action!=null,"Unity bouton de production relié");build.Action();
   Check(game.Selected==7,"Unity choix du bûcheron par le bouton réel");
   var point=game.Camera.Project(new V3(7.5f,9.5f,Landscape.Surface(7.5f,9.5f)),game.Scene.Width,game.Scene.Height);
   game.ClickScene((int)point.X,(int)point.Y);Check(world.At(7,9)!=null&&world.At(7,9).UnderConstruction,"Unity clic terrain lance le chantier");
   game.Key(UnityEngine.KeyCode.Escape,false);Check(game.Selected<0&&!game.RoadMode,"Unity Échap annule le placement");
   double money=world.Data.Money;game.Key(UnityEngine.KeyCode.Space,false);Check(world.Data.Money==money,"Unity : Espace ne donne plus d’or");
   game.Tab=4;Paint(commands);commands.Buttons.Find(b=>b.Label=="Tracer : 1 or / parcelle").Action();
   point=game.Camera.Project(new V3(8.5f,9.5f,Landscape.Surface(8.5f,9.5f)),game.Scene.Width,game.Scene.Height);money=world.Data.Money;
   game.ClickScene((int)point.X,(int)point.Y);Check(!world.HasRoad(8,9)&&world.Data.Money==money,"Unity chemin : aperçu sans débit");game.ConfirmRoadStroke();Check(world.HasRoad(8,9)&&world.Data.Money==money-1,"Unity chemin : confirmation et débit unique");
  }
 }
}
