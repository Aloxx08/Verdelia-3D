using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Verdelia;
namespace Verdelia3D {
 public partial class PrototypeWindow {
  HudPane modernInspection; Building modernBuilding; float modernRefresh;
  static void ModernSurface(Graphics g,RectangleF rect,Color fill,Color border){
   float r=Math.Min(16,Math.Min(rect.Width,rect.Height)-2);
   rect.Inflate(-1,-1);
   using(var path=new GraphicsPath())using(var brush=new SolidBrush(fill))using(var pen=new Pen(border)){
    path.AddArc(rect.Left,rect.Top,r,r,180,90);path.AddArc(rect.Right-r,rect.Top,r,r,270,90);
    path.AddArc(rect.Right-r,rect.Bottom-r,r,r,0,90);path.AddArc(rect.Left,rect.Bottom-r,r,r,90,90);
    path.CloseFigure();g.FillPath(brush,path);g.DrawPath(pen,path);
   }
  }
  void DrawPanelOriginal(Graphics g,RectangleF rect){ModernSurface(g,rect,AtlasInk,Line);}
  void Button(Graphics g,HudPane pane,string text,RectangleF rect,Action action,bool primary){
   bool hover=action!=null&&rect.Contains(pane.Pointer);
   Color fill=action==null?Color.FromArgb(57,61,61):hover?Color.FromArgb(91,85,64):primary?Color.FromArgb(82,72,48):Color.FromArgb(48,54,53);
   ModernSurface(g,rect,fill,action!=null&&(hover||primary)?Gold:Line);
   using(var brush=new SolidBrush(action==null?Muted:Ink))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap})g.DrawString(text,F(12,true),brush,rect,format);
   pane.Buttons.Add(new HudButton(rect,action){Label=text});
  }
  void SyncModernInspection(){
   if(modernInspection==null)modernInspection=AtlasPane("ModernInspection",DrawModernInspection);
   modernInspection.Bounds=new Rectangle(ClientSize.Width-310,108,296,Math.Min(520,ClientSize.Height-180));
   if(Inspected!=null&&!World.AwaitingFoundation){sidebar.Visible=false;miniMap.Visible=true;}
   modernInspection.Visible=Inspected!=null&&!World.AwaitingFoundation&&!detailsOpen;
   if(modernInspection.Visible){sidebar.Visible=false;atlasCard.Visible=false;miniMap.Visible=true;if(modernBuilding!=Inspected||UnityEngine.Time.unscaledTime>=modernRefresh){modernBuilding=Inspected;modernRefresh=UnityEngine.Time.unscaledTime+.2f;modernInspection.Invalidate();}}
  }
  void DrawModernInspection(Graphics g){
   var b=Inspected;if(b==null)return;int era=World.BuildingEra(b);float width=modernInspection.Width;
   Round(g,modernInspection,AtlasInk,Line);
   FitText(g,Rules.Name(era,b.Kind),new RectangleF(18,16,width-66,30),23,Paper,true);
   Button(g,modernInspection,"×",new RectangleF(width-40,12,28,28),()=>{Inspected=null;CloseBuildingDetails();overlayKey=null;SyncAtlas();},false);
   DrawText(g,"Niveau "+b.Level+"  ·  "+Rules.Ages[era].Name,19,49,12,Muted,false);
   DrawPortrait(g,b.Kind,era,b.Level,new RectangleF(60,77,width-120,107));
   float y=195;
   if(b.UnderConstruction){DrawConstructionProgress(g,b,new RectangleF(18,y,width-36,128));}
   else {
    var effects=World.Describe(b);int resource=b.Kind==2?3:World.ResourceIndex(b.Kind);
    if(resource>=0){DrawResourceIcon(g,resource,new RectangleF(18,y,27,27));DrawText(g,"Production",54,y,14,Paper,true);DrawText(g,Rules.ResourceNames[resource]+"  "+Signed(effects.Output[resource])+" / min",54,y+23,16,Green,true);}
    else if(effects.Capacity>0){DrawText(g,"Logements",18,y,14,Paper,true);DrawText(g,effects.Capacity+" habitants",18,y+24,17,Green,true);}
    else if(World.IsDepot(b)){DrawText(g,"Dépôt du village",18,y,17,Paper,true);}
    else {DrawText(g,"Revenus  "+Signed(effects.Revenue)+" or / min",18,y,16,Green,true);DrawText(g,"Savoir  "+Signed(effects.Science)+" / min",18,y+26,14,Paper,false);}
    y+=58;
    string status=World.LogisticsEnabled&&(World.IsDepot(b)||resource>=0)?World.LogisticsStatus(b):"Emplois : "+effects.Jobs+" · Énergie : "+effects.Demand;
    Wrap(g,status,new RectangleF(18,y,width-36,42),13,Muted);
    y+=48;Stroke(g,Line,18,y,width-18,y);
    if(b.Kind!=Rules.MainBuilding&&b.Kind!=Rules.Warehouse){
     string error=World.CanUpgrade(b);bool maximum=b.Level>=3&&era==World.Data.Age;
     DrawText(g,maximum?"Amélioration":"Coût d'amélioration",18,y+10,12,Muted,true);
     Wrap(g,maximum?"Niveau maximal pour cette époque.":N(World.UpgradePrice(b))+" or · "+World.CostText(World.UpgradeCost(b)),new RectangleF(18,y+32,width-36,40),13,Paper);
     if(error!=null&&!maximum){ModernSurface(g,new RectangleF(18,y+76,width-36,56),Color.FromArgb(73,56,29),Gold);Wrap(g,error,new RectangleF(25,y+80,width-50,48),13,Gold);}
     float bottom=modernInspection.Height-84;
     Button(g,modernInspection,era<World.Data.Age?"Moderniser":"Améliorer",new RectangleF(18,bottom,width-36,34),error==null?(Action)(()=>{Status=World.Upgrade(b)??"Bâtiment amélioré.";Save();InvalidateHud();}):null,true);
    }
   }
   Button(g,modernInspection,"Tous les détails",new RectangleF(18,modernInspection.Height-42,width-36,28),()=>ShowBuildingDetails(b.Kind,b),false);
  }
 }
}
