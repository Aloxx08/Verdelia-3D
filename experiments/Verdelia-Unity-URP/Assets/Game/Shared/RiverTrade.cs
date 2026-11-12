using System;
using System.IO;

namespace Verdelia {
 public class ConvoyState {
  public int Id,Era,PortX=-1,PortY=-1,PortLevel=1;
  public double Started,Arrives,Departs,Ends;
  public int[] Stock=new int[4],Demand=new int[4],BuyPrice=new int[4],SellPrice=new int[4];
 }
 public static class RiverRules {
  public static readonly string[] PortNames={"Embarcadère de troc","Embarcadère du village","Comptoir fluvial","Port antique","Port marchand","Port de commerce","Port à vapeur","Terminal fluvial"};
  public static readonly string[] FishingNames={"Camp de pêche","Cabane de pêche","Pêcherie artisanale","Pêcherie antique","Maison des pêcheurs","Pêcherie marchande","Pêcherie mécanisée","Pêcherie moderne"};
  public static readonly string[] ConvoyNames={"Pirogues de troc","Barques du village","Barques de commerce","Caboteurs antiques","Coches marchands","Gabares marchandes","Chalands à vapeur","Barges motorisées"};
  public static bool Shore(int x,int y){return !World.Water(x,y)&&(Wet(x-1,y)||Wet(x+1,y)||Wet(x,y-1)||Wet(x,y+1));}
  static bool Wet(int x,int y){return x>=0&&y>=0&&x<Rules.MapSize&&y<Rules.MapSize&&World.Water(x,y);}
  public static bool RiverBank(int x,int y){return Shore(x,y)&&Math.Abs(x+.5f-Landscape.RiverCenter(y+.5f))<3.3f;}
  public static void ShoreDirection(int x,int y,out int dx,out int dy){dx=0;dy=1;if(Wet(x+1,y)){dx=1;dy=0;}else if(Wet(x-1,y)){dx=-1;dy=0;}else if(Wet(x,y-1))dy=-1;}
  public static float SailingX(float y){if(y>6.25f&&y<7.75f){float t=(y-6.25f)/1.5f;return 21.5f-t*t*(3-2*t);}return Landscape.RiverCenter(y);}
  static bool Valid(double n){return !double.IsNaN(n)&&!double.IsInfinity(n)&&n>=0;}
  public static void Validate(SaveData d){
   if(d.ConvoyCount<0||d.ConvoyCount>10000000||!Valid(d.NextConvoyAt))throw new InvalidDataException("Calendrier fluvial invalide.");
   ConvoyState c=d.Convoy;if(c==null)return;
   if(c.Id<1||c.Id>d.ConvoyCount||c.Era<0||c.Era>d.Age||c.PortLevel<1||c.PortLevel>3||!Valid(c.Started)||!Valid(c.Arrives)||!Valid(c.Departs)||!Valid(c.Ends)||c.Started>c.Arrives||c.Arrives>c.Departs||c.Departs>c.Ends||c.Ends-c.Started>200||c.Stock==null||c.Demand==null||c.BuyPrice==null||c.SellPrice==null||c.Stock.Length!=4||c.Demand.Length!=4||c.BuyPrice.Length!=4||c.SellPrice.Length!=4)throw new InvalidDataException("Convoi invalide.");
   if((c.PortX==-1)!=(c.PortY==-1)||c.PortX< -1||c.PortY< -1||c.PortX>=Rules.MapSize||c.PortY>=Rules.MapSize)throw new InvalidDataException("Escale invalide.");
   if(c.PortX>=0&&!RiverBank(c.PortX,c.PortY))throw new InvalidDataException("Escale hors riviere.");
   for(int i=0;i<4;i++)if(c.Stock[i]<0||c.Stock[i]>100000||c.Demand[i]<0||c.Demand[i]>100000||c.BuyPrice[i]<1||c.BuyPrice[i]>100000||c.SellPrice[i]<1||c.SellPrice[i]>=c.BuyPrice[i])throw new InvalidDataException("Offres fluviales invalides.");
  }
 }
 public partial class World {
  public Building TradingPort {get{Building best=null;foreach(Building b in Data.Buildings)if(b.Kind==10&&!b.UnderConstruction&&RiverRules.RiverBank(b.X,b.Y)&&(best==null||b.Level>best.Level))best=b;return best;}}
  public bool ConvoyDocked {get{ConvoyState c=Data.Convoy;return c!=null&&c.PortX>=0&&Data.Seconds>=c.Arrives&&Data.Seconds<c.Departs&&Data.Buildings.Exists(delegate(Building b){return b.Kind==10&&!b.UnderConstruction&&b.X==c.PortX&&b.Y==c.PortY;});}}
  public string ConvoyPhase {get{ConvoyState c=Data.Convoy;return c==null?"Fleuve calme":ConvoyDocked?"Marchands à quai":c.PortX<0?"Convoi de passage":Data.Seconds<c.Arrives?"Convoi en approche":"Convoi en partance";}}
  public double ConvoyTimeLeft {get{ConvoyState c=Data.Convoy;return Math.Max(0,c==null?Data.NextConvoyAt-Data.Seconds:ConvoyDocked?c.Departs-Data.Seconds:Data.Seconds<c.Arrives&&c.PortX>=0?c.Arrives-Data.Seconds:c.Ends-Data.Seconds);}}
  public float ConvoyY {get{float x,y;ConvoyPosition(Data.Seconds,out x,out y);return y;}}
  public float ConvoyX {get{float x,y;ConvoyPosition(Data.Seconds,out x,out y);return x;}}
  public void ConvoyPosition(double time,out float x,out float y){
   ConvoyState c=Data.Convoy;if(c==null){x=0;y=-8;return;}time=Math.Max(c.Started,Math.Min(c.Ends,time));
   if(c.PortX<0)y=-8+(Rules.MapSize+20)*(float)((time-c.Started)/(c.Ends-c.Started));
   else if(time<c.Arrives)y=-8+(c.PortY+8.5f)*(float)((time-c.Started)/(c.Arrives-c.Started));
   else if(time<c.Departs)y=c.PortY+.5f;
   else y=c.PortY+.5f+(Rules.MapSize+12-c.PortY-.5f)*(float)((time-c.Departs)/(c.Ends-c.Departs));
   x=RiverRules.SailingX(y);if(c.PortX>=0){float side=c.PortX+.5f<x?-1:1;float near=Math.Max(0,1-Math.Abs(y-(c.PortY+.5f))/2);x+=side*.45f*near;}
  }
  void UpdateRiverTraffic(){
   ConvoyState c=Data.Convoy;
   if(c!=null&&Data.Seconds>=c.Ends){Data.Convoy=null;Data.NextConvoyAt=Data.Seconds+90;return;}
   if(c!=null||Data.Seconds<Data.NextConvoyAt)return;
   Building port=TradingPort;c=new ConvoyState(){Id=++Data.ConvoyCount,Era=Data.Age,Started=Data.Seconds,Arrives=Data.Seconds+25,Departs=Data.Seconds+80,Ends=Data.Seconds+105};
   if(port!=null){c.PortX=port.X;c.PortY=port.Y;c.PortLevel=port.Level;}else{c.Departs=c.Arrives;c.Ends=Data.Seconds+60;}
   int[] prices={5,7,4,18};for(int i=0;i<4;i++){double variation=.85+Landscape.Seed(c.Id*17+i,c.Era+31)*.35;c.BuyPrice[i]=Math.Max(2,(int)Math.Ceiling(prices[i]*(1+c.Era*.18)*variation));c.SellPrice[i]=Math.Max(1,(int)Math.Floor(c.BuyPrice[i]*.6));c.Stock[i]=15+c.Era*8+c.PortLevel*5+(int)(Landscape.Seed(c.Id,i+13)*20);c.Demand[i]=20+c.Era*10+c.PortLevel*5+(int)(Landscape.Seed(c.Id+51,i+79)*25);}
   Data.Convoy=c;
  }
  public string CanTrade(int resource,int quantity,bool buy){if(AwaitingFoundation)return FoundationRequired;
   if(resource<0||resource>=4||quantity<1||quantity>1000)return "Quantité ou ressource invalide.";
   if(!ConvoyDocked)return "Les échanges sont possibles uniquement pendant l'escale au port.";
   ConvoyState c=Data.Convoy;if(buy){if(LogisticsEnabled&&DepotSpace(resource)<quantity)return "Dépôt plein.";if(c.Stock[resource]<quantity)return "Le convoi n'a plus assez de cette ressource.";if(Data.Money<(double)c.BuyPrice[resource]*quantity)return "Il manque des pièces pour cet achat.";}
   else{if(c.Demand[resource]<quantity)return "Le marchand n'achète plus autant de cette ressource.";if(Data.Resources[resource]<quantity)return "Le stock de la ville est insuffisant.";}return null;
  }
  public string Trade(int resource,int quantity,bool buy){string error=CanTrade(resource,quantity,buy);if(error!=null)return error;ConvoyState c=Data.Convoy;if(buy){Data.Money-=(double)c.BuyPrice[resource]*quantity;ChangeResource(resource,quantity);c.Stock[resource]-=quantity;}else{Data.Money+=(double)c.SellPrice[resource]*quantity;ChangeResource(resource,-quantity);c.Demand[resource]-=quantity;}return null;}
 }
}
