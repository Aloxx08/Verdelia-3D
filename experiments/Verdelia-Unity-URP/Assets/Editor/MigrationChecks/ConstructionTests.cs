using System;
using System.Drawing;
using System.IO;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 // Fixtures for older economy/river checks require already completed buildings.
 static void FinishSites(World world){foreach(Building b in world.Data.Buildings)b.ConstructionRemaining=0;if(world.Data.FoundingState==3)world.Data.FoundingState=2;}
 static void ConstructionChecks(){
  World main=new World();Check(main.Build(Rules.MainBuilding,10,10)==null,"Chantier principal : lancement");
  Building site=main.At(10,10);Check(site.ConstructionRemaining==30&&main.AwaitingFoundation&&!main.NeedsFoundationPlacement,"Chantier principal : duree 30 s et placement unique");
  main.Tick(double.NaN);main.Tick(-1);Check(site.ConstructionRemaining==30,"Chantier : deltas invalides ignores");
  Advance(main,29);Check(site.UnderConstruction&&main.Data.Seconds==0&&main.Data.Money==600&&main.Data.Knowledge==0&&main.Data.Resources[2]==100,"Chantier principal : economie figee pendant les travaux");
  Check(main.Build(0,8,8)!=null&&main.Build(Rules.MainBuilding,9,9)!=null,"Chantier principal : autres constructions bloquees");
  string path=Path.Combine(TestRoot,"chantier-"+Guid.NewGuid().ToString("N")+".xml");
  try{
   SaveStore.Save(main,path);string message;World loaded=SaveStore.Load(path,out message);
   Check(loaded.FoundationSite!=null&&loaded.FoundationSite.ConstructionRemaining==1&&loaded.Data.Seconds==0,"Chantier principal : reprise exacte apres sauvegarde");
   loaded.Tick(1);Check(!loaded.AwaitingFoundation&&!loaded.At(10,10).UnderConstruction&&loaded.Data.Seconds==0,"Chantier principal : fin a 30 secondes");loaded.Tick(1);Check(loaded.Data.Seconds==1&&loaded.Data.Knowledge>0,"Chantier principal : demarrage de la simulation apres livraison");
   SaveStore.Save(loaded,path);loaded=SaveStore.Load(path,out message);Check(!loaded.At(10,10).UnderConstruction,"Chantier termine : persistance");
   site.ConstructionRemaining=double.NaN;bool invalid=false;try{World.Validate(main.Data);}catch(InvalidDataException){invalid=true;}Check(invalid,"Chantier : sauvegarde corrompue refusee");site.ConstructionRemaining=1;
  }finally{foreach(string suffix in new string[]{"",".bak",".tmp"})if(File.Exists(path+suffix))File.Delete(path+suffix);}
  World w=LegacyWorld();w.Data.Money=10000;w.Data.Resources=new double[]{1000,1000,1000,1000};int capacity=w.Calculate().Capacity;double money=w.Data.Money,price=w.Price(0),wood=w.Data.Resources[0];
  Check(w.Build(0,8,8)==null&&w.Data.Money==money-price&&w.Data.Resources[0]==wood-10,"Chantier : paiement unique au lancement");
  Building house=w.At(8,8);Check(house.ConstructionRemaining==20&&w.Calculate().Capacity==capacity&&w.Describe(house).Capacity==0&&w.CanUpgrade(house)!=null,"Chantier habitat : aucune capacite ni amelioration avant livraison");
  Advance(w,19);Check(house.UnderConstruction&&w.Calculate().Capacity==capacity,"Chantier habitat : toujours inactif a 19 secondes");w.Tick(1);Check(!house.UnderConstruction&&w.Calculate().Capacity==capacity+12,"Chantier habitat : actif a 20 secondes");
  w.Build(1,9,8);Check(w.CompletedCount(1)==0&&w.CanUpgrade(w.At(11,11))!=null,"Chantier marche : ne satisfait pas les besoins avant livraison");Advance(w,20);Check(w.CompletedCount(1)==1&&w.CanUpgrade(w.At(11,11))==null,"Marche termine : besoins satisfaits");
  w.Build(10,18,11);Check(w.TradingPort==null,"Chantier port : aucune escale avant livraison");Advance(w,20);Check(w.TradingPort!=null,"Port termine : escales disponibles");
  World producer=LegacyWorld();producer.Data.Money=10000;producer.Build(7,8,8);double startingWood=producer.Data.Resources[0];Advance(producer,20);
  Check(producer.Data.Resources[0]==startingWood,"Chantier : aucune production attribuee retroactivement au tick de livraison");producer.Tick(1);Check(producer.Data.Resources[0]>startingWood,"Chantier : production active apres livraison");
  Check(new Building(0,1,1).ConstructionProgress==1&&!new Building(0,1,1).UnderConstruction,"Ancien batiment sans champs de chantier : deja termine");
 }
}