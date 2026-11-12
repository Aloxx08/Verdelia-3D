using System;
using System.Drawing;
using Verdelia;
namespace Verdelia3D {
 public static partial class Models {
  static void Warehouse(Mesh m,int age){
   Color wall=age<2?Cream:age<4?Stone:age<6?Cream:age==6?Brick:Color.FromArgb(174,184,181);
   m.Material=age<2?4:2;m.Box(.13f,.12f,.04f,.72f,.62f,.48f+age*.025f,wall);
   float h=.52f+age*.025f;m.Material=3;
   if(age==0)m.Roof(.07f,.06f,h,.84f,.74f,.24f,Straw);
   else if(age==1)m.HipRoof(.07f,.06f,h,.84f,.74f,.34f,Straw);
   else if(age==2)m.Roof(.07f,.06f,h,.84f,.74f,.32f,Timber);
   else if(age==3)m.HipRoof(.07f,.06f,h,.84f,.74f,.22f,Red);
   else if(age==4){m.Roof(.07f,.06f,h,.84f,.74f,.4f,Slate);for(int i=0;i<4;i++)m.Box(.15f+i*.22f,.745f,.05f,.025f,.015f,h,Timber);}
   else if(age==5)m.HipRoof(.07f,.06f,h,.84f,.74f,.3f,Red);
   else if(age==6){m.Roof(.07f,.06f,h,.84f,.74f,.19f,Slate);m.Box(.68f,.16f,h,.09f,.09f,.3f,Brick);}
   else {m.Box(.09f,.08f,h,.8f,.7f,.07f,Slate);m.Box(.16f,.25f,h+.07f,.28f,.26f,.025f,Glass);}
   m.Box(.38f,.745f,.05f,.25f,.018f,.35f,Timber);for(int i=0;i<3;i++){m.Box(.12f+i*.22f,.82f,.03f,.17f,.15f,.14f,Timber);m.Box(.12f+i*.22f,.825f,.1f,.17f,.01f,.018f,Stone);}m.Material=0;
  }
  public static void LogisticsPorters(Mesh m,World world){
   foreach(Porter p in world.Data.Porters){if(PorterPilot){DrawPilotPorter(m,world,p);continue;}AmbientActor a=new AmbientActor(){Id=100+p.Slot,Kind=AmbientKind.Villager,X=(float)p.X,Y=(float)p.Y,Phase=world.Data.Seconds*7,ConstructionWalking=p.Phase!=0};Building target=world.At(p.Phase==2||p.Phase==4?p.DepotX:p.TargetX,p.Phase==2||p.Phase==4?p.DepotY:p.TargetY);if(target!=null){a.DirectionX=target.X+.5f-a.X;a.DirectionY=target.Y+.5f-a.Y;}Resident(m,a,world.Data.Age,false);if((p.Phase==2||p.Phase==3)&&p.Amount>0){m.Material=3;m.Box(-.07f,-.11f,.27f,.14f,.12f,.15f,p.Resource==1?Stone:p.Resource==2?Straw:Timber);m.Material=0;}}
  }
 }
}
