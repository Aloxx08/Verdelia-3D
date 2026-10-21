using System;
using System.Drawing;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  HudPane riverNotice;public int RiverMode,TradeQuantity=5;
  void CreateRiverHud(){riverNotice=new HudPane();riverNotice.Visible=false;riverNotice.Draw=DrawRiverNotice;Controls.Add(riverNotice);}
  void LayoutRiverHud(){if(riverNotice!=null)riverNotice.Bounds=new Rectangle(Scene.Left+14,Scene.Top+12,346,54);}
  void OpenRiverCommerce(){Tab=3;RiverMode=0;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();}
  void DrawRiverNotice(Graphics g){ConvoyState c=World.Data.Convoy;if(c==null)return;Fill(g,Back,riverNotice.ClientRectangle);DrawText(g,World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s",12,7,14,Gold,true);DrawText(g,RiverRules.ConvoyNames[c.Era]+" · cliquer pour les offres",12,31,11,Ink,false);riverNotice.Buttons.Add(new HudButton(riverNotice.ClientRectangle,OpenRiverCommerce));}
  void FollowConvoy(){if(World.Data.Convoy==null)return;Camera.X=World.ConvoyX;Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,World.ConvoyY));Camera.Distance=13;InvalidateHud();}
  void CompleteTrade(int resource,bool buy){int amount=TradeQuantity;string error=World.Trade(resource,amount,buy);Status=error??(buy?"Achat : ":"Vente : ")+amount+" "+Rules.ResourceNames[resource].ToLowerInvariant()+".";if(error==null)Save();InvalidateHud();}
  void DrawRiverSidebar(Graphics g,float footerY){
   Button(g,sidebar,"Commerce",new RectangleF(23,121,134,28),delegate{RiverMode=0;InvalidateHud();},RiverMode==0);
   Button(g,sidebar,"Construire",new RectangleF(167,121,136,28),delegate{RiverMode=1;InvalidateHud();},RiverMode==1);
   if(RiverMode==1){
    for(int i=0;i<2;i++){int kind=10+i;float y=164+i*101;DrawBuildingIcon(g,kind,new RectangleF(23,y,30,30),true,true);DrawText(g,Rules.Name(World.Data.Age,kind),63,y,14,Ink,true);DrawText(g,N(World.Price(kind))+" pièces · "+World.CostText(World.BuildCost(kind)),23,y+31,10,Gold,false);DrawText(g,kind==10?"Berge de rivière · convois marchands":"Rivière ou lac · nourriture",23,y+50,11,Muted,false);Button(g,sidebar,"Construire",new RectangleF(23,y+70,220,26),delegate{SelectConstruction(kind);},false);Button(g,sidebar,"i",new RectangleF(253,y+70,50,26),delegate{Selected=-1;Inspected=null;ShowBuildingDetails(kind,null);},false);}
    return;
   }
   ConvoyState c=World.Data.Convoy;DrawText(g,World.ConvoyPhase,23,158,16,World.ConvoyDocked?Green:Gold,true);
   DrawText(g,(c==null?"Prochain passage":World.ConvoyDocked?"Départ":c.PortX>=0&&World.Data.Seconds<c.Arrives?"Arrivée":"Fin du passage")+" dans "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s",23,182,11,Muted,false);
   int[] quantities={1,5,10};for(int i=0;i<3;i++){int amount=quantities[i];Button(g,sidebar,"×"+amount,new RectangleF(23+i*50,204,44,24),delegate{TradeQuantity=amount;InvalidateHud();},TradeQuantity==amount);}
   Button(g,sidebar,"Voir le convoi",new RectangleF(183,204,120,24),c==null?null:(Action)FollowConvoy,false);
   if(c==null){Wrap(g,"Les marchands naviguent régulièrement sur la rivière. Construis un port sur une berge pour organiser une escale de 55 secondes.\n\nLes pêcheries fournissent de la nourriture, y compris sur les rives du lac.",new RectangleF(23,245,280,145),12,Ink);return;}
   for(int i=0;i<4;i++){int resource=i;float y=236+i*41;DrawText(g,Rules.ResourceNames[i]+" · "+c.Stock[i]+" disponibles · recherche "+c.Demand[i],23,y,10,Ink,true);
    string buyError=World.CanTrade(i,TradeQuantity,true),sellError=World.CanTrade(i,TradeQuantity,false);
    Button(g,sidebar,"Acheter "+TradeQuantity+" · "+N((double)c.BuyPrice[i]*TradeQuantity)+" p.",new RectangleF(23,y+15,135,23),buyError==null?(Action)delegate{CompleteTrade(resource,true);}:null,false);sidebar.Buttons[sidebar.Buttons.Count-1].Hint=buyError??"Les ressources viennent du convoi ; les pièces sont débitées à la ville.";
    Button(g,sidebar,"Vendre "+TradeQuantity+" · "+N((double)c.SellPrice[i]*TradeQuantity)+" p.",new RectangleF(168,y+15,135,23),sellError==null?(Action)delegate{CompleteTrade(resource,false);}:null,false);sidebar.Buttons[sidebar.Buttons.Count-1].Hint=sellError??"Les ressources quittent la ville ; les pièces sont versées au trésor.";
   }
  }
  bool PickConvoy(int x,int y){if(World.Data.Convoy==null)return false;PointF p=Camera.Project(new V3(World.ConvoyX,World.ConvoyY,Landscape.WaterLevel+.3f),Scene.Width,Scene.Height);float radius=Math.Max(12,Scene.Height/Camera.Distance*.5f);if(Math.Abs(x-p.X)>radius||Math.Abs(y-p.Y)>radius)return false;OpenRiverCommerce();return true;}
 }
}
