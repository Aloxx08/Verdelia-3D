using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;

using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static void RoadChecks(){World w=LogisticsWorld();double money=w.Data.Money;Check(w.SetRoad(5,5,false)==null&&w.Data.Money==money-1,"Chemin : pose immédiate pour une pièce");Check(w.SetRoad(5,5,false)!=null&&w.Data.Money==money-1,"Chemin : doublon sans débit");Check(w.SetRoad(5,5,true)==null&&!w.HasRoad(5,5)&&w.Data.Money==money-1,"Chemin : retrait sans remboursement");Check(w.SetRoad(11,11,false)!=null&&w.SetRoad(-1,4,false)!=null,"Chemin : bâtiment et hors carte refusés");bool water=false;for(int x=0;x<64&&!water;x++)for(int y=0;y<64&&!water;y++)if(World.Water(x,y)){water=w.SetRoad(x,y,false)!=null;}Check(water,"Chemin : eau refusée");w.Data.Money=0;Check(w.SetRoad(5,5,false)!=null&&!w.HasRoad(5,5),"Chemin : fonds insuffisants sans mutation");w.Data.Money=100;w.SetRoad(5,5,false);Check(w.CanBuild(0,5,5)!=null,"Chemin : retirer avant de construire un bâtiment");Check(Math.Abs(w.PorterSpeed(5,5)/w.PorterSpeed(5,6)-1.5)<1e-9,"Chemin : vitesse exactement +50 %");
  Building target=new Building(7,15,5){Era=0};w.Data.Buildings.Add(target);for(int x=5;x<=14;x++)w.SetRoad(x,4,false);w.SetRoad(14,5,false);List<Point> route=w.LogisticsRoute(5,5,target);Check(route.Exists(delegate(Point p){return p.Y==4;}),"Chemin : détour plus rapide préféré au trajet direct");
  string path=Path.Combine(TestRoot,"roads-"+Guid.NewGuid()+".xml");try{SaveStore.Save(w,path);string message;World loaded=SaveStore.Load(path,out message);Check(loaded.HasRoad(5,5)&&loaded.HasRoad(14,4),"Chemin : réseau conservé après sauvegarde");}finally{if(File.Exists(path))File.Delete(path);}
  w.Data.Roads=new bool[2];bool bad=false;try{World.Validate(w.Data);}catch(InvalidDataException){bad=true;}Check(bad,"Chemin : réseau corrompu rejeté");
  World slow=LogisticsWorld(),fast=LogisticsWorld();foreach(World city in new World[]{slow,fast}){city.Data.Buildings.Add(new Building(7,5,11){Era=0});city.At(5,11).LocalStock[0]=20;city.Data.Population=0;city.At(11,11).Kind=3;}for(int x=5;x<=10;x++)for(int y=10;y<=12;y++)if(fast.At(x,y)==null)fast.SetRoad(x,y,false);Advance(slow,20);Advance(fast,20);Check(fast.Data.Resources[0]>slow.Data.Resources[0],"Chemin : livraison réelle accélérée");Check(Math.Abs(LogisticsTotal(fast,0)-60)<1e-8&&Math.Abs(LogisticsTotal(slow,0)-60)<1e-8,"Chemin : marchandises conservées avec et sans réseau");
 }
}