using System;
using System.Drawing;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void KnowledgeChecks(){
  World w=LogisticsWorld();Building home=w.At(11,11),school=new Building(4,23,11){Era=0};w.Data.Buildings.Add(school);w.Data.Buildings.Add(new Building(1,10,11){Era=0});w.Data.Money=10000;for(int r=0;r<4;r++)w.At(9,11).LocalStock[r]=200;w.SyncDepotTotals();
  Check(w.HasKnowledgeService(home),"Savoir : frontière 12 incluse");school.Y++;Check(!w.HasKnowledgeService(home),"Savoir : diagonale hors rayon exclue");school.X=10;school.Y=9;school.ConstructionTotal=20;school.ConstructionRemaining=1;Check(!w.HasKnowledgeService(home),"Savoir : chantier sans couverture");
  Check(w.Upgrade(home)==null&&home.Level==2,"Savoir : niveau 2 accessible sans service");double money=w.Data.Money;Check(w.Upgrade(home)!=null&&home.Level==2&&money==w.Data.Money,"Savoir : niveau 3 refusé sans dépense hors couverture");school.ConstructionRemaining=0;Check(w.Upgrade(home)==null&&home.Level==3,"Savoir : niveau 3 accessible sous couverture");
  w.Data.Age=1;school.X=30;Check(w.CanUpgrade(home)=="Aucun lieu de savoir à proximité"&&home.Level==3&&home.Era==0,"Savoir : modernisation du niveau 3 bloquée, niveau acquis conservé");school.X=10;Check(w.Upgrade(home)==null&&home.Level==3&&home.Era==1,"Savoir : modernisation du niveau 3 sous couverture");
  home.Level=2;home.Era=0;school.X=30;Check(w.CanUpgrade(home)==null,"Savoir : modernisation restant au niveau 2 sans service");home.Kind=6;home.Level=3;Check(w.CanUpgrade(home)=="Aucun lieu de savoir à proximité","Savoir : quartier dense niveau 3 concerné");
  w=LegacyWorld();w.Data.Buildings.Add(new Building(4,30,30){Era=0});Check(w.HasKnowledgeService(w.At(11,11)),"Savoir : portée historique globale conservée");
 }
 static void KnowledgePreviews(){World w=LogisticsWorld();Building school=new Building(4,8,10){Era=0};w.Data.Buildings.Add(school);using(PrototypeWindow game=new PrototypeWindow(w,true)){game.CreateControl();game.InitializeRenderer();game.Camera.X=10;game.Camera.Y=11;game.Camera.Distance=34;game.Inspected=school;FullPreview(game,"savoir-selection.png");int count=game.Scene.Renderer.Overlay.Count;game.Inspected=null;game.RenderScene();Check(count>game.Scene.Renderer.Overlay.Count,"Savoir : zone à la sélection");game.Selected=4;game.HoverX=8;game.HoverY=10;FullPreview(game,"savoir-placement.png");Check(game.Scene.Renderer.Overlay.Count>0,"Savoir : zone au placement");game.Selected=-1;game.Inspected=w.At(11,11);game.ShowBuildingDetails(0,game.Inspected);foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}){game.ClientSize=size;FullPreview(game,"savoir-fiche-"+size.Width+".png");CheckHud((HudPane)game.Controls["BuildingDetails"],"Savoir fiche "+size.Width);}}}
}
