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
}