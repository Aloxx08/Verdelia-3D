using System;
using System.Drawing;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void MarketChecks(){
  World w=LogisticsWorld();Building home=w.At(11,11),market=new Building(1,1,11){Era=0};w.Data.Buildings.Add(market);
  Check(w.HasMarket(home),"Marché : frontière de 10 parcelles incluse");market.Y=12;Check(!w.HasMarket(home),"Marché : distance diagonale au-delà du rayon exclue");market.X=5;market.Y=3;Check(w.HasMarket(home),"Marché : rayon euclidien 6-8-10");market.ConstructionTotal=20;market.ConstructionRemaining=1;Check(!w.HasMarket(home),"Marché : chantier sans service");market.ConstructionRemaining=0;
  w.Data.Money=10000;for(int r=0;r<4;r++)w.At(9,11).LocalStock[r]=200;w.SyncDepotTotals();market.X=1;market.Y=1;Check(w.CanUpgrade(home)=="Aucun marché à proximité","Marché : amélioration refusée hors couverture");double money=w.Data.Money;Check(w.Upgrade(home)!=null&&home.Level==1&&w.Data.Money==money,"Marché : refus sans dépense ni mutation");market.X=10;market.Y=10;Check(w.Upgrade(home)==null&&home.Level==2,"Marché : amélioration possible sous couverture");market.X=1;market.Y=1;Check(home.Level==2&&!w.HasMarket(home),"Marché : niveau conservé après perte de couverture");
  home.Kind=6;Check(!w.HasMarket(home),"Marché : quartiers denses concernés");market.X=10;market.Y=10;bool covered=w.HasMarket(home);w.Data.Buildings.Add(new Building(1,10,9){Era=0});Check(covered&&w.HasMarket(home),"Marché : couverture booléenne sans cumul");
  w=LegacyWorld();w.Data.Buildings.Add(new Building(1,1,1){Era=0});Check(w.HasMarket(w.At(11,11)),"Marché : portée historique globale conservée");
 }
 static void MarketPreviews(){World w=LogisticsWorld();Building market=new Building(1,8,10){Era=0};w.Data.Buildings.Add(market);
  using(PrototypeWindow game=new PrototypeWindow(w,true)){game.CreateControl();game.InitializeRenderer();game.Camera.X=9;game.Camera.Y=10;game.Camera.Distance=31;game.Inspected=market;FullPreview(game,"marche-selection.png");int selected=game.Scene.Renderer.Overlay.Count;game.Inspected=null;game.RenderScene();Check(selected>game.Scene.Renderer.Overlay.Count,"Marché : zone visible à la sélection");game.Selected=1;game.HoverX=8;game.HoverY=10;FullPreview(game,"marche-placement.png");Check(game.Scene.Renderer.Overlay.Count>0,"Marché : zone visible au placement");game.Selected=-1;game.Inspected=w.At(11,11);game.ShowBuildingDetails(0,game.Inspected);foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}){game.ClientSize=size;FullPreview(game,"marche-fiche-"+size.Width+".png");CheckHud((HudPane)game.Controls["BuildingDetails"],"Marché fiche "+size.Width);}}
 }
}
