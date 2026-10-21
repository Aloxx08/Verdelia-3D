using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  void DrawRiverSidebar(Graphics g,float unused) {
   RectangleF area=CommandArea;
   Button(g,sidebar,"Commerce",new RectangleF(area.X,area.Y,112,26),delegate{RiverMode=0;InvalidateHud();},RiverMode==0);
   Button(g,sidebar,"Construire",new RectangleF(area.X+119,area.Y,112,26),delegate{RiverMode=1;InvalidateHud();},RiverMode==1);
   if(RiverMode==1) {
    float width=(area.Width-14)/2;
    for(int i=0;i<2;i++) {
     int kind=10+i;float x=area.X+i*(width+14),y=area.Y+38;
     DrawPortrait(g,kind,World.Data.Age,1,new RectangleF(x,y,49,49));
     FitText(g,Rules.Name(World.Data.Age,kind),new RectangleF(x+56,y,width-56,21),12,Ink,true);
     FitText(g,N(World.Price(kind))+" pièces",new RectangleF(x+56,y+25,width-56,18),11,Gold,false);
     FitText(g,World.CostText(World.BuildCost(kind)),new RectangleF(x,y+57,width,18),10,Muted,false);
     Button(g,sidebar,"Construire",new RectangleF(x,area.Bottom-31,width-34,28),delegate{SelectConstruction(kind);},false);
     Button(g,sidebar,"i",new RectangleF(x+width-28,area.Bottom-31,28,28),delegate{ShowBuildingDetails(kind,null);},false);
    }
    return;
   }
   int[] quantities={1,5,10};
   for(int i=0;i<3;i++){int quantity=quantities[i];Button(g,sidebar,"×"+quantity,new RectangleF(area.Right-148+i*50,area.Y,44,26),delegate{TradeQuantity=quantity;InvalidateHud();},TradeQuantity==quantity);}
   ConvoyState convoy=World.Data.Convoy;
   if(convoy==null) {
    Title(g,"Le fleuve ouvre de nouveaux échanges",new RectangleF(area.X,area.Y+43,area.Width,23),15,Gold);
    Wrap(g,"Construis un port pour accueillir les convois marchands. Les pêcheries produisent de la nourriture sur les rives de la rivière ou du lac.",new RectangleF(area.X,area.Y+75,area.Width,43),12,Ink);
    FitText(g,"Prochain passage dans "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s",new RectangleF(area.X,area.Bottom-23,area.Width,19),11,Muted,false);
    return;
   }
   float cell=(area.Width-18)/4;
   for(int i=0;i<4;i++) {
    int resource=i;float x=area.X+i*(cell+6),y=area.Y+35;
    DrawResourceIcon(g,i,new RectangleF(x,y,20,20));
    FitText(g,Rules.ResourceNames[i],new RectangleF(x+26,y,cell-26,19),11,Ink,true);
    FitText(g,"Stock "+convoy.Stock[i]+" · demande "+convoy.Demand[i],new RectangleF(x,y+23,cell,17),9.5f,Muted,false);
    string buyError=World.CanTrade(i,TradeQuantity,true),sellError=World.CanTrade(i,TradeQuantity,false);
    Button(g,sidebar,"Acheter "+TradeQuantity+" · "+N((double)convoy.BuyPrice[i]*TradeQuantity)+" p.",new RectangleF(x,y+47,cell,26),buyError==null?(Action)delegate{CompleteTrade(resource,true);}:null,false);
    sidebar.Buttons[sidebar.Buttons.Count-1].Hint=buyError??"Acheter au convoi pour la ville.";
    Button(g,sidebar,"Vendre "+TradeQuantity+" · "+N((double)convoy.SellPrice[i]*TradeQuantity)+" p.",new RectangleF(x,y+79,cell,26),sellError==null?(Action)delegate{CompleteTrade(resource,false);}:null,false);
    sidebar.Buttons[sidebar.Buttons.Count-1].Hint=sellError??"Vendre les surplus de la ville.";
   }
   FitText(g,World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s",new RectangleF(area.X,area.Bottom-14,area.Width,14),10,World.ConvoyDocked?Green:Gold,false);
  }
 }
}
