using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  static void HarborBuilding(Mesh m,Building b,int age){
   int dx,dy;RiverRules.ShoreDirection(b.X,b.Y,out dx,out dy);float baseZ=Landscape.BuildingBase(b.X,b.Y);m.Ox=b.X+.5f;m.Oy=b.Y+.5f;m.Oz=baseZ;m.Angle=(float)Math.Atan2(dy,dx)-(float)Math.PI/2;m.Material=0;
   bool port=b.Kind==10;Color wall=age>=6?Brick:age<2?Timber:Cream;float width=port?.7f:.55f;
   m.Box(-.44f,-.44f,Landscape.CellLow(b.X,b.Y)-baseZ,.88f,.88f,baseZ-Landscape.CellLow(b.X,b.Y)+.04f,Stone);
   for(int i=0;i<12;i++)m.Box(-width*.5f,-.06f+i*.1f,.04f,width,.09f,.045f,age==7?Stone:Timber);
   for(int side=-1;side<=1;side+=2)for(int i=0;i<3;i++){float y=.05f+i*.47f;m.Taper(new V3(side*width*.43f,y,Landscape.WaterLevel-baseZ-.4f),new V3(side*width*.43f,y,.16f),.028f,.023f,age<6?Timber:Stone,10);}
   m.Box(-.29f,-.39f,.04f,.58f,.38f,port?.53f:.4f,wall);
   if(age<7)m.Roof(-.3f,-.4f,port?.57f:.44f,.6f,.4f,age<2?.2f:.28f,age<2?Straw:Slate);else m.Box(-.33f,-.42f,port?.57f:.44f,.66f,.45f,.04f,Cream);
   m.Box(-.095f,.002f,.055f,.19f,.012f,.31f,Color.FromArgb(50,44,36));
   if(port){
    Barrel(m,-.32f,.2f,.09f,.065f,.18f);Barrel(m,.3f,.42f,.09f,.06f,.17f);m.Box(-.1f,.5f,.09f,.2f,.21f,.17f,Timber);
    if(age>=2){Color metal=age>=6?Color.FromArgb(177,148,68):Timber;m.Taper(new V3(-.31f,.72f,.09f),new V3(-.31f,.72f,.85f),.025f,.02f,metal,10);m.Beam(new V3(-.31f,.72f,.85f),new V3(.23f,.96f,.88f),.023f,metal);m.Beam(new V3(.23f,.96f,.88f),new V3(.23f,.96f,.3f),.005f,Slate);m.Taper(new V3(-.31f,.72f,.4f),new V3(.23f,.96f,.88f),.012f,.01f,metal,7);}
    m.Taper(new V3(.35f,-.35f,.04f),new V3(.35f,-.35f,.9f),.012f,.01f,Timber,8);m.Quad(new V3(.35f,-.35f,.85f),new V3(.58f,-.32f,.82f),new V3(.58f,-.32f,.66f),new V3(.35f,-.35f,.68f),GoldFlag);
    if(age==7){m.Box(-.3f,-.37f,.66f,.26f,.25f,.18f,Cream);m.Box(-.305f,-.1f,.7f,.27f,.012f,.09f,Glass);}
   }else{
    for(int i=0;i<4;i++){m.Beam(new V3(-.22f+i*.12f,.16f,.16f),new V3(-.22f+i*.12f,.48f,.38f),.003f,Cream);m.Beam(new V3(-.24f,.17f+i*.08f,.17f+i*.055f),new V3(.17f,.17f+i*.08f,.17f+i*.055f),.003f,Cream);}
    Barrel(m,.31f,.06f,.08f,.06f,.16f);m.Box(-.16f,.7f,.085f,.32f,.16f,.025f,Timber);for(int i=0;i<3;i++)m.LowSphere(-.09f+i*.085f,.78f,.12f,.018f,.055f,.012f,Color.FromArgb(161,177,175));
   }m.Material=0;
  }
  static readonly Color GoldFlag=Color.FromArgb(184,141,72);
  static void BoatHull(Mesh m,float length,float width,int age){
   float[] y={-length*.5f,-length*.32f,length*.24f,length*.5f},r={width*.35f,width*.5f,width*.5f,width*.04f};Color hull=age>=6?Color.FromArgb(69,86,91):Timber;m.Material=age>=6?2:3;
   for(int i=0;i<3;i++){V3 a=new V3(-r[i],y[i],.16f),b=new V3(-r[i+1],y[i+1],.16f),c=new V3(r[i+1],y[i+1],.16f),d=new V3(r[i],y[i],.16f),aa=new V3(-r[i]*.6f,y[i],-.1f),bb=new V3(-r[i+1]*.6f,y[i+1],-.1f),cc=new V3(r[i+1]*.6f,y[i+1],-.1f),dd=new V3(r[i]*.6f,y[i],-.1f);m.Quad(a,b,c,d,age>=6?Stone:Tint(Timber,1.3f));m.Quad(aa,bb,b,a,hull);m.Quad(d,c,cc,dd,hull);m.Beam(a,b,.012f,Tint(hull,1.4f));m.Beam(d,c,.012f,Tint(hull,1.4f));}
   m.Quad(new V3(-r[0],y[0],.16f),new V3(r[0],y[0],.16f),new V3(r[0]*.6f,y[0],-.1f),new V3(-r[0]*.6f,y[0],-.1f),hull);m.Material=0;
  }
  public static void MerchantBoat(Mesh m,float x,float y,int era,double time,int seed){
   float length=era<2?1.05f:era<4?1.4f:era<6?1.7f:era==6?2.05f:2.35f,width=era<2?.4f:era<6?.55f:.68f;
   m.Ox=x;m.Oy=y;m.Oz=Landscape.WaterLevel+.025f+(float)Math.Sin(time*1.8+seed)*.012f;m.Angle=-(float)Math.Atan2(RiverRules.SailingX(y+.15f)-RiverRules.SailingX(y-.15f),.3f);BoatHull(m,length,width,era);
   if(era<2){for(int i=0;i<3;i++)Barrel(m,0,-.25f+i*.2f,.17f,.075f,.12f);m.Beam(new V3(-width*.6f,.1f,.28f),new V3(width,.35f,.02f),.012f,Timber);}
   else if(era<6){m.Taper(new V3(0,.08f,.16f),new V3(0,.08f,1.12f),.015f,.009f,Timber,10);m.Material=7;m.Tri(new V3(.02f,.08f,1.04f),new V3(.47f,.11f,.4f),new V3(.02f,.08f,.4f),Cream);m.Material=0;m.Beam(new V3(0,.08f,1.08f),new V3(-width*.45f,-length*.4f,.17f),.003f,Timber);for(int i=0;i<3;i++)Barrel(m,-.09f,-.5f+i*.22f,.17f,.065f,.17f);m.Roof(-.18f,.25f,.36f,.36f,.3f,.1f,Straw);}
   else if(era==6){m.Box(-.22f,-.65f,.17f,.44f,.4f,.3f,Cream);m.Box(-.225f,-.25f,.3f,.45f,.015f,.1f,Glass);m.Cylinder(.1f,-.04f,.17f,.07f,.62f,Slate,14);m.Cylinder(.1f,-.04f,.77f,.09f,.04f,Timber,14);for(int i=0;i<3;i++)m.Box(-.18f,.23f+i*.2f,.17f,.36f,.17f,.2f,Timber);}
   else{m.Box(-.25f,-.93f,.16f,.5f,.35f,.28f,Cream);m.Box(-.18f,-.88f,.44f,.36f,.25f,.17f,Cream);m.Box(-.185f,-.62f,.48f,.37f,.012f,.1f,Glass);Color[] cargo={Color.FromArgb(91,123,139),Color.FromArgb(155,90,62),Color.FromArgb(148,139,82)};for(int i=0;i<3;i++){m.Box(-.23f,-.4f+i*.43f,.17f,.46f,.38f,.24f,cargo[(i+seed)%3]);for(int j=0;j<4;j++)m.Box(-.234f,-.36f+i*.43f+j*.08f,.19f,.008f,.012f,.2f,Tint(cargo[(i+seed)%3],.8f));}m.Beam(new V3(0,-.75f,.62f),new V3(0,-.75f,.9f),.006f,Slate);}
   m.Material=7;m.LowSphere(.09f,-length*.35f,.34f,.035f,.026f,.07f,Color.FromArgb(85,109,125));m.Material=8;m.LowSphere(.09f,-length*.35f,.435f,.025f,.024f,.03f,Color.FromArgb(193,150,111));m.Material=0;m.Oz=0;
  }
  public static void RiverConvoy(Mesh m,World world,double time,double fraction=0){ConvoyState c=world.Data.Convoy;if(c==null)return;float leadX,lead;world.ConvoyPosition(world.Data.Seconds+fraction,out leadX,out lead);float spacing=c.Era<2?1.65f:c.Era<6?2.3f:3;for(int i=0;i<1+c.Era/3;i++){float y=lead-i*spacing;float x=i==0?leadX:RiverRules.SailingX(y);MerchantBoat(m,x,y,c.Era,time,c.Id+i);}}
 }
}
