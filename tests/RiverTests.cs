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
 static World RiverWorld(int age){World w=LegacyWorld();w.Data.Age=age;w.Data.Money=100000;w.Data.Resources=new double[]{1000,1000,1000,1000};for(int i=0;i<age*2;i++)w.Data.Research[i]=true;if(w.Build(10,18,11)!=null||w.Build(11,18,14)!=null)throw new Exception("Sites de demonstration fluviale invalides.");FinishSites(w);return w;}
 static void RiverChecks(){
  World w=RiverWorld(4);Check(w.At(18,11).Kind==10&&w.CanBuild(10,10,10)!=null&&w.CanBuild(11,10,10)!=null,"Port et peche imposent une berge valide");
  int lakeX=-1,lakeY=-1;for(int x=39;x<55&&lakeX<0;x++)for(int y=35;y<52;y++)if(RiverRules.Shore(x,y)&&!RiverRules.RiverBank(x,y)&&Landscape.Slope(x,y)<.5f){lakeX=x;lakeY=y;break;}Check(lakeX>=0&&w.Build(11,lakeX,lakeY)==null&&w.CanBuild(10,lakeX,lakeY)!=null,"Peche autorisee sur le lac, port reserve a la riviere navigable");
  Building fish=w.At(18,14);double rate=w.Describe(fish).Output[2];Check(rate>0,"Pecherie produit de la nourriture");w.Upgrade(fish);Check(w.Describe(fish).Output[2]>rate,"Ameliorer la pecherie augmente la production");
  Advance(w,35);ConvoyState c=w.Data.Convoy;Check(c!=null&&c.Era==4&&c.PortX==18&&!w.ConvoyDocked&&w.CanTrade(0,5,true)!=null,"Convoi apparait et approche avant de permettre les echanges");Advance(w,26);Check(w.ConvoyDocked,"Escale active au port apres le trajet");
  double money=w.Data.Money,wood=w.Data.Resources[0];int stock=c.Stock[0];Check(w.Trade(0,5,true)==null&&w.Data.Money==money-c.BuyPrice[0]*5&&w.Data.Resources[0]==wood+5&&c.Stock[0]==stock-5,"Achat debite le tresor et la cargaison, credite le stock de ville");
  money=w.Data.Money;wood=w.Data.Resources[0];int demand=c.Demand[0];Check(w.Trade(0,2,false)==null&&w.Data.Money==money+c.SellPrice[0]*2&&w.Data.Resources[0]==wood-2&&c.Demand[0]==demand-2,"Vente debite le stock de ville et la demande, credite le tresor");
  money=w.Data.Money;w.Data.Money=0;stock=c.Stock[1];double stone=w.Data.Resources[1];Check(w.Trade(1,5,true)!=null&&c.Stock[1]==stock&&w.Data.Resources[1]==stone,"Achat refuse sans argent, sans debit partiel");w.Data.Money=money;double food=w.Data.Resources[2];w.Data.Resources[2]=0;demand=c.Demand[2];Check(w.Trade(2,5,false)!=null&&c.Demand[2]==demand,"Vente refusee sans ressources, sans modifier la demande");w.Data.Resources[2]=food;
  Check(w.Trade(-1,5,true)!=null&&w.Trade(4,5,true)!=null&&w.Trade(0,0,true)!=null&&w.Trade(0,int.MaxValue,true)!=null,"Echanges refusent les ressources et quantites invalides");
  bool spread=true;for(int i=0;i<4;i++)spread&=c.SellPrice[i]<c.BuyPrice[i];Check(spread,"Prix de revente inferieur au prix d'achat");
  for(int i=c.Stock[0];i>0;i--)w.Trade(0,1,true);for(int i=c.Demand[1];i>0;i--)w.Trade(1,1,false);Check(c.Stock[0]==0&&w.CanTrade(0,1,true)!=null&&c.Demand[1]==0&&w.CanTrade(1,1,false)!=null,"Cargaison et demande epuisees ne permettent plus de transactions");
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"convoi-test-"+Guid.NewGuid().ToString("N")+".xml");try{SaveStore.Save(w,path);string message;World restored=SaveStore.Load(path,out message);Check(restored.ConvoyDocked&&restored.Data.Convoy.Stock[0]==0&&restored.Data.Convoy.Demand[1]==0&&restored.Data.Convoy.BuyPrice[2]==c.BuyPrice[2],"Rechargement conserve escale, prix et offres deja consommees");}finally{if(File.Exists(path))File.Delete(path);}
  double oldTime=w.Data.Seconds;w.Data.Seconds=c.Departs;money=w.Data.Money;Check(w.Trade(2,1,false)!=null&&w.Data.Money==money,"Transaction refusee des le depart, meme si le bateau reste visible");w.Data.Seconds=oldTime;
  int sell=c.SellPrice[2];c.SellPrice[2]=c.BuyPrice[2];bool rejected=false;try{World.Validate(w.Data);}catch(InvalidDataException){rejected=true;}c.SellPrice[2]=sell;Check(rejected,"Sauvegarde refuse des prix de convoi incoherents");
  w.Upgrade(w.TradingPort);int previousId=c.Id;Advance(w,c.Ends-w.Data.Seconds+1);Check(w.Data.Convoy==null&&w.CanTrade(0,1,true)!=null,"Depart du convoi ferme le commerce");w.Data.Age=5;w.Data.Research[8]=w.Data.Research[9]=true;Advance(w,w.Data.NextConvoyAt-w.Data.Seconds);Check(w.Data.Convoy!=null&&w.Data.Convoy.Id>previousId&&w.Data.Convoy.Era==5&&w.Data.Convoy.PortLevel==2&&w.At(18,11).Era==4,"Prochain convoi suit la nouvelle epoque et le niveau du port sans modernisation automatique");
  World passing=LegacyWorld();Advance(passing,35);Check(passing.Data.Convoy!=null&&passing.Data.Convoy.PortX==-1&&!passing.ConvoyDocked&&passing.CanTrade(0,1,true)!=null,"Sans port les convois passent sans autoriser les echanges");
  World fishingCity=RiverWorld(0);fishingCity.Build(0,10,11);fishingCity.Build(1,9,11);fishingCity.Build(2,8,11);fishingCity.Build(7,7,11);fishingCity.Build(8,6,11);FinishSites(fishingCity);fishingCity.Upgrade(fishingCity.At(11,11));fishingCity.Upgrade(fishingCity.At(10,11));fishingCity.Data.Population=20;fishingCity.Data.Knowledge=10000;fishingCity.Research(0);fishingCity.Research(1);Check(fishingCity.Count(9)==0&&fishingCity.Advance()==null,"La peche satisfait la filiere alimentaire pour changer d'epoque");
 }
 static void RiverPreviews(){
  foreach(int age in new int[]{0,4,6,7})using(PrototypeWindow game=new PrototypeWindow(RiverWorld(age),true)){game.CreateControl();game.InitializeRenderer();Advance(game.World,61);game.Life.Tick(1);game.Camera.X=19.6f;game.Camera.Y=12;game.Camera.Distance=10;game.Camera.Pitch=.65f;game.Camera.Yaw=1.1f;game.Tab=3;FullPreview(game,"apercu-3d-port-epoque-"+age+".png");if(age==4){game.ClientSize=new Size(1120,740);FullPreview(game,"apercu-3d-commerce-compact.png");HudPane side=null;foreach(Control control in game.Controls)if(control is HudPane&&control.Name=="Commands")side=(HudPane)control;CheckHud(side,"Commerce en petite fenetre");game.RiverMode=1;FullPreview(game,"apercu-3d-port-construction.png");CheckHud(side,"Construction du port et de la peche en petite fenetre");game.ShowBuildingDetails(11,game.World.At(18,14));FullPreview(game,"apercu-3d-fiche-peche.png");}}
 }
}


