using System;
using System.Drawing;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  HudPane riverNotice;public int RiverMode,TradeQuantity=5;
  void CreateRiverHud(){riverNotice=new HudPane(){Name="RiverNotice"};riverNotice.Visible=false;riverNotice.Draw=DrawRiverNotice;Controls.Add(riverNotice);}
  void LayoutRiverHud(){if(riverNotice!=null)riverNotice.Bounds=new Rectangle(Math.Max(12,Scene.Right-360),Scene.Top+12,346,54);}
  void OpenRiverCommerce(){Tab=3;RiverMode=0;Selected=-1;Inspected=null;CloseBuildingDetails();overlayKey=null;InvalidateHud();}
  void DrawRiverNotice(Graphics g){ConvoyState c=World.Data.Convoy;if(c==null)return;DrawPanel(g,riverNotice.ClientRectangle);DrawText(g,World.ConvoyPhase+" · "+N(Math.Ceiling(World.ConvoyTimeLeft))+" s",12,7,14,Gold,true);DrawText(g,RiverRules.ConvoyNames[c.Era]+" · cliquer pour les offres",12,31,11,Ink,false);riverNotice.Buttons.Add(new HudButton(riverNotice.ClientRectangle,OpenRiverCommerce));}
  void FollowConvoy(){if(World.Data.Convoy==null)return;Camera.X=World.ConvoyX;Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,World.ConvoyY));Camera.Distance=13;InvalidateHud();}
  void CompleteTrade(int resource,bool buy){int amount=TradeQuantity;string error=World.Trade(resource,amount,buy);Status=error??(buy?"Achat : ":"Vente : ")+amount+" "+Rules.ResourceNames[resource].ToLowerInvariant()+".";if(error==null)Save();InvalidateHud();}
  bool PickConvoy(int x,int y){if(World.Data.Convoy==null)return false;PointF p=Camera.Project(new V3(World.ConvoyX,World.ConvoyY,Landscape.WaterLevel+.3f),Scene.Width,Scene.Height);float radius=Math.Max(12,Scene.Height/Camera.Distance*.5f);if(Math.Abs(x-p.X)>radius||Math.Abs(y-p.Y)>radius)return false;OpenRiverCommerce();return true;}
 }
}


