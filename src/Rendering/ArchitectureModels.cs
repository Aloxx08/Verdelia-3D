using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  // Facade coordinates are shared by all four sides, including the rear.
  static void FacadeBox(Mesh m,int face,float u,float z,float width,float height,
                       float offset,float depth,Color color) {
   if(face==0)m.Box(u,.8f+offset,z,width,depth,height,color);
   else if(face==1)m.Box(.8f+offset,u,z,depth,width,height,color);
   else if(face==2)m.Box(u,.14f-offset-depth,z,width,depth,height,color);
   else m.Box(.15f-offset-depth,u,z,depth,width,height,color);
  }

  static void Windows(Mesh m,float h,int age,int floors) {
   float storey=(h-.15f)/floors;
   for(int face=0;face<4;face++)for(int floor=0;floor<floors;floor++)for(int i=0;i<2;i++) {
    float x=.21f+i*.38f,z=.15f+floor*storey+Math.Min(.28f,storey*.4f);
    float height=Math.Min(.24f,storey*.51f),width=.155f;
    Color frame=age==7?Slate:Timber;
    m.Material=2;
    FacadeBox(m,face,x-.022f,z-.024f,width+.044f,height+.05f,.001f,.008f,Tint(Stone,.72f));
    m.Material=9;
    FacadeBox(m,face,x,z,width,height,.01f,.008f,age<3?Color.FromArgb(51,53,48):age<6?Color.FromArgb(61,71,68):Glass);
    m.Material=age==7?2:3;
    FacadeBox(m,face,x-.012f,z-.012f,.012f,height+.024f,.018f,.02f,frame);
    FacadeBox(m,face,x+width,z-.012f,.012f,height+.024f,.018f,.02f,frame);
    FacadeBox(m,face,x-.012f,z+height,width+.024f,.012f,.018f,.02f,frame);
    FacadeBox(m,face,x+width*.5f-.003f,z,.006f,height,.019f,.012f,frame);
    FacadeBox(m,face,x,z+height*.53f,width,.006f,.019f,.012f,frame);
    m.Material=2;
    FacadeBox(m,face,x-.028f,z-.027f,width+.056f,.022f,.006f,.059f,Stone);
    if(age==4||age==5) {
     m.Material=3;
     for(int side=0;side<2;side++) {
      float shutter=x+(side==0?-.077f:width+.02f);
      for(int plank=0;plank<3;plank++)
       FacadeBox(m,face,shutter+plank*.019f,z,.017f,height,.013f,.015f,Tint(Timber,1.03f+plank*.045f));
      FacadeBox(m,face,shutter,z+.035f,.055f,.009f,.029f,.008f,Slate);
      FacadeBox(m,face,shutter,z+height-.045f,.055f,.009f,.029f,.008f,Slate);
     }
    }
   }
   m.Material=0;
  }

  static void Entrance(Mesh m,int age) {
   m.Material=2;
   m.Box(.368f,.796f,.145f,.245f,.018f,.54f,Tint(Stone,.65f));
   m.Material=3;
   for(int plank=0;plank<6;plank++)
    m.Box(.39f+plank*.032f,.819f,.15f,.03f,.014f,.49f,Tint(Timber,.79f+Noise(plank,age)*.27f));
   m.Box(.374f,.827f,.15f,.014f,.025f,.51f,Timber);
   m.Box(.587f,.827f,.15f,.014f,.025f,.51f,Timber);
   m.Box(.374f,.827f,.65f,.227f,.025f,.022f,Timber);
   m.Material=2;
   for(int band=0;band<2;band++)m.Box(.395f,.836f,.25f+band*.24f,.185f,.008f,.012f,Slate);
   m.Taper(new V3(.55f,.852f,.385f),new V3(.55f,.867f,.385f),.008f,.008f,Slate,8);
   m.Box(.36f,.825f,.12f,.255f,.08f,.026f,Stone);
   m.Material=0;
  }

  static void ArchitectureDetails(Mesh m,Building b,int age,float height,Color wall,Color roof) {
   float top=height+.145f;
   m.Material=2;
   for(int face=0;face<4;face++)for(int course=0;course<2;course++)for(int block=0;block<7;block++) {
    float x=.15f+block*.093f;
    FacadeBox(m,face,x,.05f+course*.044f,.088f,.039f,.002f,.013f,
     Tint(Stone,.82f+Noise(b.X+block,b.Y+course)*.25f));
   }
   if(age<7) {
    m.Material=3;
    // Eaves have visible thickness and a row of supporting rafter tails.
    for(int side=0;side<2;side++)for(int rafter=0;rafter<9;rafter++)
     m.Box(.145f+rafter*.076f,side==0?.073f:.785f,top-.035f,.018f,.085f,.027f,Timber);
    m.Box(.13f,.096f,top-.04f,.7f,.025f,.04f,Timber);
    m.Box(.13f,.797f,top-.04f,.7f,.025f,.04f,Timber);
    if(b.Kind==0||b.Kind==6) {
     m.Material=2;
     m.Box(.345f,.84f,.025f,.29f,.14f,.045f,Stone);
     m.Box(.373f,.84f,.07f,.235f,.105f,.035f,Stone);
     if(age>=4) {
      m.Material=3;
      m.Taper(new V3(.34f,.95f,.04f),new V3(.34f,.95f,.72f),.013f,.011f,Timber,10);
      m.Taper(new V3(.65f,.95f,.04f),new V3(.65f,.95f,.72f),.013f,.011f,Timber,10);
      m.Roof(.31f,.79f,.72f,.37f,.19f,.1f,roof);
     }
    }
    if(age>=4&&b.Level>=2) {
     float z=height+.27f;
     m.Material=4;m.Box(.28f,.62f,z,.18f,.17f,.16f,wall);
     m.Material=9;m.Box(.314f,.799f,z+.025f,.1f,.012f,.1f,Glass);
     m.Roof(.265f,.605f,z+.16f,.21f,.2f,.12f,roof);
    }
    if(age==3) {
     m.Material=2;
     for(int i=0;i<2;i++) {
      float x=.33f+i*.32f;
      m.Cylinder(x,.91f,.05f,.036f,.045f,Stone,12);
      m.Taper(new V3(x,.91f,.095f),new V3(x,.91f,.65f),.024f,.019f,Cream,16);
      m.Box(x-.035f,.875f,.64f,.07f,.07f,.035f,Cream);
     }
     m.Box(.28f,.85f,.68f,.43f,.1f,.04f,Cream);
    }
    // Gutters and downpipes read as separate objects rather than painted lines.
    if(age>=5) {
     m.Material=2;
     m.Taper(new V3(.11f,.833f,top),new V3(.86f,.833f,top),.009f,.009f,Slate,8);
     m.Taper(new V3(.845f,.837f,.14f),new V3(.845f,.837f,top),.007f,.007f,Slate,8);
    }
   } else {
    for(float z=.65f;z<height;z+=.5f) {
     m.Material=4;m.Box(.14f,.81f,z,.66f,.11f,.023f,Cream);
     m.Material=2;
     m.Beam(new V3(.16f,.91f,z+.18f),new V3(.78f,.91f,z+.18f),.005f,Slate);
     for(int i=0;i<6;i++)m.Beam(new V3(.17f+i*.12f,.91f,z+.02f),new V3(.17f+i*.12f,.91f,z+.18f),.003f,Slate);
    }
    m.Material=2;m.Box(.67f,.19f,top+.085f,.11f,.21f,.1f,Slate);
    for(int i=0;i<5;i++)m.Box(.675f,.2f+i*.036f,top+.19f,.1f,.012f,.004f,Color.FromArgb(139,147,144));
   }
   m.Material=0;
  }

  static void MillDetails(Mesh m) {
   ConicalCover(m,new V3(.49f,.46f,1.5f),.3f,.48f,Slate,false);
   m.Material=2;
   for(int band=0;band<3;band++) {
    float z=.15f+band*.42f,radius=.307f-band*.0215f;
    for(int i=0;i<18;i++) {
     float a=i*(float)Math.PI/9,b=(i+1)*(float)Math.PI/9;
     m.Beam(new V3(.49f+(float)Math.Cos(a)*radius,.46f+(float)Math.Sin(a)*radius,z),
      new V3(.49f+(float)Math.Cos(b)*radius,.46f+(float)Math.Sin(b)*radius,z),.008f,Stone);
    }
   }
   m.Material=9;m.Box(.456f,.716f,.95f,.065f,.013f,.12f,Glass);
   m.Material=3;m.Box(.447f,.729f,1.07f,.083f,.018f,.012f,Timber);
   m.Material=0;
  }

  static void ConicalCover(Mesh m,V3 center,float radius,float height,Color color,bool straw) {
   int previous=m.Material;m.Material=straw?12:5;
   const int rows=7;
   for(int row=0;row<rows;row++) {
    float t0=row/(float)rows,t1=Math.Min(1,(row+1.08f)/rows);
    float r0=radius*(1-t0)+.005f,r1=radius*(1-t1)+.002f;
    m.Taper(center+new V3(0,0,height*t0+.002f),center+new V3(0,0,height*t1+.003f),
     r0,r1,Tint(color,.94f+Noise(row,radius)*.09f),32);
   }
   m.Material=previous;
  }
 }
}
