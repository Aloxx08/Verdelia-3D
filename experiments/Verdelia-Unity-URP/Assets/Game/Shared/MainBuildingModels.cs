using System;
using System.Drawing;

namespace Verdelia3D {
 public static partial class Models {
  // Huit architectures originales, contenues dans la parcelle existante.
  static void MainBuilding(Mesh m,int age) {
   m.Material=2;m.Box(.09f,.09f,.015f,.82f,.82f,.07f,Stone);
   if(age==0) {
    m.Material=SoftRealism.Enabled?13:7;m.Sphere(.5f,.42f,.11f,.35f,.3f,.64f,Color.FromArgb(163,139,106));
    m.Material=3;
    for(int i=0;i<9;i++) {
     float a=i*(float)Math.PI*2/9;
     m.Beam(new V3(.5f+.35f*(float)Math.Cos(a),.42f+.3f*(float)Math.Sin(a),.08f),new V3(.5f,.42f,.81f),.012f,Timber);
    }
    m.Box(.39f,.71f,.08f,.22f,.015f,.33f,Color.FromArgb(48,39,30));
    m.Quad(new V3(.3f,.69f,.5f),new V3(.7f,.69f,.5f),new V3(.74f,.9f,.4f),new V3(.26f,.9f,.4f),Straw);
    for(int i=0;i<2;i++)m.Cylinder(.28f+i*.44f,.88f,.08f,.018f,.34f,Timber,8);
    m.Cylinder(.85f,.21f,.08f,.025f,.94f,Timber,8);
    m.Material=7;m.Box(.73f,.205f,.8f,.12f,.015f,.15f,Color.FromArgb(183,151,94));
   } else if(age==1) {
    m.Material=4;m.Cylinder(.5f,.42f,.08f,.32f,.49f,Cream,24);
    m.Material=12;m.Cone(.5f,.42f,.57f,.4f,.52f,Straw,24);ConicalCover(m,new V3(.5f,.42f,.57f),.4f,.52f,Straw,true);
    m.Material=3;m.Box(.39f,.735f,.08f,.22f,.025f,.35f,Timber);
    MainPorch(m,.48f,Straw);Barrel(m,.83f,.67f,.08f,.055f,.15f);
   } else {
    float h=age==2?.59f:age==3?.68f:age==4?.75f:age==5?.8f:age==6?.9f:.78f;
    Color wall=age==2?Color.FromArgb(174,151,116):age==6?Brick:Cream;
    m.Material=age==6?11:4;m.Box(.16f,.15f,.08f,.68f,.55f,h,wall);
    if(age==7) {
     m.Material=2;m.Box(.11f,.1f,h+.08f,.78f,.65f,.075f,Stone);
     m.Material=8;m.Box(.2f,.706f,.28f,.6f,.014f,.42f,Glass);
     m.Material=2;for(int i=0;i<5;i++)m.Box(.2f+i*.15f,.722f,.27f,.015f,.018f,.45f,Cream);
     m.Box(.24f,.23f,h+.16f,.48f,.33f,.23f,Cream);
     m.Material=8;m.Box(.27f,.566f,h+.19f,.42f,.015f,.15f,Glass);
    } else {
     Color roof=age<3?Straw:age==3?Red:Slate;
     MainRoof(m,.1f,.09f,h+.08f,.8f,.67f,age==3?.25f:.35f,roof,age<3);
     m.Material=3;m.Box(.42f,.705f,.08f,.16f,.018f,.38f,Timber);
     for(int i=0;i<2;i++) {
      float x=.25f+i*.43f;m.Material=8;m.Box(x,.705f,.34f,.09f,.018f,.17f,Glass);
      m.Material=2;m.Box(x-.012f,.73f,.32f,.114f,.03f,.025f,Stone);
     }
     if(age==2||age==4){m.Material=3;for(int i=0;i<4;i++)m.Box(.17f+i*.21f,.718f,.1f,.025f,.025f,h-.03f,Timber);m.Box(.16f,.718f,.55f,.68f,.025f,.025f,Timber);}
     if(age==3){for(int i=0;i<4;i++){m.Material=2;m.Cylinder(.21f+i*.19f,.85f,.08f,.023f,.53f,Cream,12);}MainRoof(m,.13f,.68f,.61f,.74f,.25f,.16f,Red,false);}
     else MainPorch(m,.49f,roof);
     if(age>=4){m.Material=age==6?11:2;m.Box(.38f,.29f,h+.22f,.24f,.24f,.35f,age==6?Brick:Stone);MainRoof(m,.34f,.25f,h+.57f,.32f,.32f,.24f,Slate,false);m.Material=7;m.Cylinder(.5f,.534f,h+.43f,.055f,.012f,GoldStone,12);}
     if(age==5){m.Material=2;for(int i=0;i<2;i++)m.Box(.14f+i*.68f,.14f,.08f,.035f,.57f,h,Cream);}
     if(age==6){m.Material=11;m.Box(.75f,.2f,h+.18f,.06f,.08f,.34f,Brick);}
    }
   }
   m.Material=2;m.Box(.33f,.84f,.025f,.34f,.12f,.045f,Stone);m.Material=0;
  }
  static readonly Color GoldStone=Color.FromArgb(204,185,137);
  static void MainPorch(Mesh m,float height,Color roof) {
   m.Material=3;for(int i=0;i<2;i++)m.Cylinder(.32f+i*.36f,.86f,.08f,.018f,height-.08f,Timber,8);
   MainRoof(m,.27f,.65f,height,.46f,.26f,.15f,roof,roof==Straw);
  }
  static void MainRoof(Mesh m,float x,float y,float z,float w,float d,float h,Color color,bool straw) {
   m.Material=straw?12:5;m.Roof(x,y,z,w,d,h,color);
  }
 }
}
