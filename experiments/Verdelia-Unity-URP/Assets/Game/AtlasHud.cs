using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Verdelia;
using U=UnityEngine;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  static readonly Color AtlasInk=Color.FromArgb(45,41,33),Paper=Color.FromArgb(245,237,219),Copper=Color.FromArgb(186,113,71);
  static readonly string[] AtlasTabs={"Bâtiments","Évolution","Produire","Fleuve","Chemins"};
  HudPane atlasBrand,atlasDock,atlasCard,atlasFacts;
  Bitmap atlasArt,atlasTerrain,atlasPortraits;
  bool atlasDrawer,atlasCatalog,atlasStats;
  int atlasKind;
  internal void EnableAtlas(){
   var asset=U.Resources.Load<U.TextAsset>("AtlasHud/art");
   using(var stream=new MemoryStream(asset.bytes))using(var source=new Bitmap(stream))atlasArt=new Bitmap(source);
   var portraits=U.Resources.Load<U.TextAsset>("AtlasHud/portraits");
   using(var stream=new MemoryStream(portraits.bytes))using(var source=new Bitmap(stream))atlasPortraits=new Bitmap(source);
   atlasBrand=AtlasPane("AtlasMarque",Brand);atlasDock=AtlasPane("AtlasCommandes",Dock);
   atlasCard=AtlasPane("AtlasConstruction",Construction);atlasFacts=AtlasPane("AtlasIndicateurs",Facts);
   header.Draw=Ledger;miniMap.Draw=Chart;
   LayoutAtlas();SyncAtlas();
  }
  HudPane AtlasPane(string name,Action<Graphics> draw){
   var p=new HudPane{Name=name,Draw=draw,Owner=Controls};Controls.Add(p);return p;
  }
  void LayoutAtlas(){
   if(atlasBrand==null)return;
   int w=ClientSize.Width,h=ClientSize.Height;
   Scene.Bounds=new Rectangle(0,0,w,h);
   atlasBrand.Bounds=new Rectangle(18,15,262,64);
   header.Bounds=new Rectangle(w-648,16,632,49);
   atlasDock.Bounds=new Rectangle((w-586)/2,h-59,586,45);
   atlasCard.Bounds=new Rectangle(14,h-366,257,350);
   miniMap.Bounds=new Rectangle(w-187,h-172,173,158);
   sidebar.Bounds=new Rectangle(12,h-291,w-24,222);
   atlasFacts.Bounds=new Rectangle(12,81,w-24,86);
   footer.Bounds=new Rectangle(14,h-88,Math.Min(560,w-280),24);
   buildingCard.Bounds=new Rectangle(w-400,86,386,Math.Min(610,h-172));
   riverNotice.Bounds=new Rectangle(w-362,77,346,54);
   buildingCard.BringToFront();
  }
  void SyncAtlas(){
   if(atlasBrand==null)return;
   bool commands=atlasDrawer||Inspected!=null||World.AwaitingFoundation;
   sidebar.Visible=commands;
   atlasCard.Visible=!commands&&(atlasCatalog||Selected>=0);
   miniMap.Visible=!commands;atlasFacts.Visible=atlasStats;
   footer.Visible=!commands&&!atlasCard.Visible&&Status!="Une tribu, une vallée. Une nouvelle dimension.";
  }
  void AtlasTab(int i){
   bool wasOpen=Tab==i&&(atlasDrawer||atlasCatalog);
   Key(U.KeyCode.Escape,false);Tab=i;atlasKind=0;
   atlasCatalog=i==0&&!wasOpen;atlasDrawer=i!=0&&!wasOpen;
   SyncAtlas();atlasDock.Invalidate();atlasCard.Invalidate();sidebar.Invalidate();
  }
  void DrawAsset(Graphics g,Rectangle src,Rectangle dest){g.DrawImage(atlasArt,dest,src,GraphicsUnit.Pixel);}
  static void Round(Graphics g,HudPane p,Color fill,Color border){
   int w=p.Width-2,h=p.Height-2,r=14;
   using(var path=new GraphicsPath())using(var brush=new SolidBrush(fill))using(var pen=new Pen(border)){
    path.AddArc(1,1,r,r,180,90);path.AddArc(w-r,1,r,r,270,90);path.AddArc(w-r,h-r,r,r,0,90);path.AddArc(1,h-r,r,r,90,90);
    path.CloseFigure();g.FillPath(brush,path);g.DrawPath(pen,path);
   }
  }
  static void Serif(Graphics g,string s,int x,int y,int size,Color color){
   using(var font=new Font("Georgia",size,FontStyle.Regular,GraphicsUnit.Pixel))using(var br=new SolidBrush(color))g.DrawString(s,font,br,x,y);
  }
  void Facts(Graphics g){
   Round(g,atlasFacts,AtlasInk,Muted);var e=World.Calculate();
   string[] info={"Savoir   "+N(World.Data.Knowledge),"Énergie   "+N(e.Power)+" / "+N(e.PowerDemand),"Bien-être   "+N(e.Happiness)+" %","Pollution   "+N(e.Pollution),"Nourriture   "+N(e.FoodSupply*100)+" %","Emplois   "+N(e.Employment*100)+" %"};
   for(int i=0;i<6;i++){
    int x=12+i*(atlasFacts.Width-24)/6;
    DrawText(g,info[i],x,9,14,Paper,true);
    double rate=i<4?(World.LogisticsEnabled?World.DepotRates[i]:e.Production[i])*60:i==4?e.Net:e.Growth*60;
    DrawText(g,(i<4?Rules.ResourceNames[i]:i==4?"Trésor":"Population")+"   "+Signed(rate)+(i==4?" / s":" / min"),x,34,12,Paper,false);
   }
   FitText(g,SaveStatus+"    ·    "+Status,new RectangleF(12,57,atlasFacts.Width-24,22),12,Paper,false);
  }
  void Brand(Graphics g){
   Round(g,atlasBrand,Color.FromArgb(198,36,38,30),Color.FromArgb(105,151,139,111));
   DrawAsset(g,new Rectangle(250,220,99,72),new Rectangle(9,13,52,38));
   Serif(g,"Verdélia",70,2,31,Paper);DrawText(g,Rules.Ages[World.Data.Age].Name.ToUpperInvariant(),74,41,12,Paper,true);
   atlasBrand.Buttons.Add(new HudButton(atlasBrand.ClientRectangle,()=>{atlasStats=!atlasStats;SyncAtlas();atlasFacts.Invalidate();},"Afficher ou masquer les indicateurs de la ville"));
  }
  void Ledger(Graphics g){
   Round(g,header,AtlasInk,Muted);var economy=World.Calculate();
   for(int i=0;i<6;i++){
    int x=8+i*103;
    DrawAsset(g,new Rectangle(i*40,220,36,32),new Rectangle(x,10,29,26));
    string val=i<4?N(World.Data.Resources[i]):i==4?N(World.Data.Money):N(Math.Floor(World.Data.Population))+"/"+economy.Capacity;
    FitText(g,val,new RectangleF(x+33,6,67,37),15,Paper,true);
    if(i>0)Stroke(g,Line,x-4,10,x-4,38);
    header.Buttons.Add(new HudButton(new Rectangle(x,2,98,44),()=>{atlasStats=!atlasStats;SyncAtlas();atlasFacts.Invalidate();},i<4?Rules.ResourceNames[i]:i==4?"Trésor":"Population"));
   }
  }
  void Dock(Graphics g){
   Round(g,atlasDock,AtlasInk,Muted);
   int[] widths={127,122,113,99,119};int x=3;
   for(int i=0;i<5;i++){
    int index=i,w=widths[i];
    DrawAsset(g,new Rectangle(i*40,265,36,34),new Rectangle(x+9,9,26,25));
    DrawText(g,AtlasTabs[i],x+39,12,14,Paper,false);
    if(i==Tab&&(atlasCatalog||atlasDrawer||Selected>=0))Fill(g,Copper,new Rectangle(x+10,39,w-18,3));
    if(i>0)Stroke(g,Line,x,10,x,34);
    atlasDock.Buttons.Add(new HudButton(new Rectangle(x,1,w,43),()=>AtlasTab(index),AtlasTabs[i]){Label=AtlasTabs[i]});x+=w;
   }
  }
  readonly Bitmap[] buildingSheets=new Bitmap[Rules.Ages.Length];
  void DrawAtlasBuilding(Graphics g,int kind,int era,RectangleF bounds){
   Bitmap source;
   Rectangle crop;
   if(era==0&&kind==0){source=atlasArt;crop=new Rectangle(0,0,333,213);}
   else if(era==0&&(kind==1||kind==2||kind==5)){
    source=atlasPortraits;int h=source.Height/3;
    crop=new Rectangle(0,(kind==5?2:kind-1)*h,source.Width,h);
   }else{
    source=buildingSheets[era];
    if(source==null){
     var asset=U.Resources.Load<U.TextAsset>("AtlasHud/Buildings/age-"+era);
     if(asset==null)throw new InvalidDataException("Planche de constructions absente : "+era);
     using(var stream=new MemoryStream(asset.bytes))using(var decoded=new Bitmap(stream))source=new Bitmap(decoded);
     buildingSheets[era]=source;
     U.Resources.UnloadAsset(asset);
    }
    int w=source.Width/4,h=source.Height/4;
    crop=new Rectangle(kind%4*w,kind/4*h,w,h);
   }
   float scale=Math.Min(bounds.Width/crop.Width,bounds.Height/crop.Height);
   float width=crop.Width*scale,height=crop.Height*scale;
   g.DrawImage(source,new RectangleF(bounds.X+(bounds.Width-width)/2,bounds.Y+(bounds.Height-height)/2,width,height),crop,GraphicsUnit.Pixel);
  }
  internal void ExportAtlasProofs(string directory){
   for(int age=0;age<Rules.Ages.Length;age++){
    using(var page=new Bitmap(960,780))using(var g=Graphics.FromImage(page)){
     g.Clear(Paper);Serif(g,Rules.Ages[age].Name,15,5,27,AtlasInk);
     for(int kind=0;kind<Rules.Types.Length;kind++){
      int x=kind%4*240,y=42+kind/4*184;
      DrawAtlasBuilding(g,kind,age,new RectangleF(x+4,y,232,148));
      Serif(g,Rules.Name(age,kind),x+8,y+150,16,AtlasInk);
     }
     page.Save(Path.Combine(directory,"atlas-"+age+".png"),System.Drawing.Imaging.ImageFormat.Png);
    }
   }
  }
  void Construction(Graphics g){
   int kind=Selected>=0?Selected:atlasKind,age=World.Data.Age;
   Round(g,atlasCard,Paper,Muted);
   Serif(g,Rules.Name(age,kind),14,12,22,AtlasInk);Fill(g,Copper,new Rectangle(17,45,46,3));
   DrawAtlasBuilding(g,kind,age,new RectangleF(8,55,241,154));
   int count=World.LogisticsEnabled?8:7;
   for(int s=-1;s<=1;s+=2){
    int step=s;var r=new Rectangle(s<0?9:222,209,27,26);
    DrawText(g,s<0?"‹":"›",r.X+5,r.Y-3,22,AtlasInk,true);
    atlasCard.Buttons.Add(new HudButton(r,()=>{int k=kind==Rules.Warehouse?7:kind;k=(k+step+count)%count;atlasKind=k==7?Rules.Warehouse:k;Selected=-1;atlasCatalog=true;overlayKey=null;atlasCard.Invalidate();},"Parcourir les bâtiments"));
   }
   FitText(g,"CATALOGUE   /   "+(kind==Rules.Warehouse?8:kind+1)+" · "+count,new RectangleF(63,208,145,27),10,AtlasInk,true);
   Stroke(g,Muted,17,239,240,239);
   FitText(g,N(World.Price(kind))+" pièces",new RectangleF(17,243,220,20),14,AtlasInk,true);
   FitText(g,World.CostText(World.BuildCost(kind)),new RectangleF(17,265,226,20),13,AtlasInk,false);
   var action=new Rectangle(15,302,227,34);Fill(g,AtlasInk,action);
   bool unlocked=age>=Rules.Types[kind].Unlock;
   string label=!unlocked?"Époque requise":Selected==kind?"Choisir une parcelle":"Construire";
   FitText(g,label,new RectangleF(33,305,210,25),15,Paper,true);
   atlasCard.Buttons.Add(new HudButton(action,unlocked?(Action)(()=>{SelectConstruction(kind);atlasCard.Invalidate();}):null,label){Label=label});
   if(Selected>=0&&HoverX>=0){string error=World.CanBuild(kind,HoverX,HoverY);if(error!=null)FitText(g,error,new RectangleF(16,282,225,19),10,Copper,true);}
  }
  static void AtlasCorners(Mesh m,int x,int y,bool blocked){
   Color c=blocked?Color.FromArgb(218,110,79):Color.White;
   for(int i=0;i<2;i++)for(int j=0;j<2;j++){
    float xx=x+(i==0?.014f:.963f),yy=y+(j==0?.014f:.963f);
    m.Box(i==0?xx:xx-.20f,yy,.048f,.224f,.024f,.012f,c);
    m.Box(xx,j==0?yy:yy-.20f,.048f,.024f,.224f,.012f,c);
   }
  }
  void Chart(Graphics g){
   Round(g,miniMap,Paper,Muted);
   if(atlasTerrain==null){
    atlasTerrain=new Bitmap(192,192);
    for(int y=0;y<192;y++)for(int x=0;x<192;x++){
     float a=(x+.5f)*Rules.MapSize/192,b=(y+.5f)*Rules.MapSize/192,h=Landscape.Height(a,b);
     bool contour=(int)Math.Floor(h*3)!=(int)Math.Floor(Landscape.Height(a+.30f,b+.30f)*3);
     atlasTerrain.SetPixel(x,y,h<Landscape.WaterLevel?Color.FromArgb(131,166,166):contour?Color.FromArgb(178,161,128):Color.FromArgb(228,215,185));
    }
   }
   var r=new Rectangle(6,6,161,146);g.DrawImage(atlasTerrain,r);
   float dx=r.Width/(float)Rules.MapSize,dy=r.Height/(float)Rules.MapSize;
   foreach(Building b in World.Data.Buildings)Fill(g,AtlasInk,new RectangleF(r.X+b.X*dx,r.Y+b.Y*dy,2.5f,2.5f));
   if(World.Data.Convoy!=null)Fill(g,Copper,new RectangleF(r.X+World.ConvoyX*dx,r.Y+World.ConvoyY*dy,4,4));
   using(var pen=new Pen(Copper,2)){g.DrawEllipse(pen,r.X+Camera.X*dx-4,r.Y+Camera.Y*dy-4,8,8);}
   var corners=new PointF[4];bool all=true;
   int[] sx={0,Scene.Width,Scene.Width,0},sy={0,0,Scene.Height,Scene.Height};
   for(int i=0;i<4;i++){
    V3 p;if(!Camera.Ground(sx[i],sy[i],Scene.Width,Scene.Height,out p)){all=false;break;}
    corners[i]=new PointF(r.X+p.X*dx,r.Y+p.Y*dy);
   }
   if(all){var saved=g.Save();g.SetClip(r);using(var pen=new Pen(Color.FromArgb(155,99,68,43),1))g.DrawPolygon(pen,corners);g.Restore(saved);}
   DrawText(g,"N",144,8,13,AtlasInk,true);
   miniMap.Buttons.Add(new HudButton(r,()=>{Camera.X=Math.Max(0,Math.Min(Rules.MapSize-1,(miniMap.Pointer.X-r.X)/dx));Camera.Y=Math.Max(0,Math.Min(Rules.MapSize-1,(miniMap.Pointer.Y-r.Y)/dy));miniMap.Invalidate();},"Déplacer la caméra"));
  }
 }
}
