using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Verdelia;

namespace Verdelia3D {
 public static partial class Models {
  internal static bool MeasuringWalk;
  internal static long PoseTicks,BodyTicks,GearTicks,UploadTicks;
  internal static int PoseSamples,UploadSamples;
  internal static long WalkClock()=>System.Diagnostics.Stopwatch.GetTimestamp();
  internal static bool ReuseIdlePorters = true;
  internal static bool PorterPilot = true;
  static readonly ConditionalWeakTable<Porter, PorterPose> porterPoses = new ConditionalWeakTable<Porter, PorterPose>();

  static PorterPose NewPorterPose(Porter p){return new PorterPose();}
  internal sealed class PorterPose {
   internal double X, Y, Clock, Cycle;
   internal float Load, Motion;
   internal readonly AmbientActor Actor = new AmbientActor();
   internal bool Ready;
   internal Mesh Idle;
   internal int IdleAge, IdleId;
   internal float IdleX, IdleY, IdleDx, IdleDy;
   internal bool IdleTextures;
   internal bool MatchesIdle(int age){
    return Idle!=null && IdleAge==age && IdleId==Actor.Id && IdleX==Actor.X && IdleY==Actor.Y
     && IdleDx==Actor.DirectionX && IdleDy==Actor.DirectionY && IdleTextures==CitySurfaces.Enabled;
   }
   internal void Track(Porter p, double now) {
    double dx=p.X-X, dy=p.Y-Y;
    double travel=Math.Sqrt(dx*dx+dy*dy);
    float blend=(float)Math.Min(1,Math.Max(0,now-Clock)*8);
    bool loaded=(p.Phase==2||p.Phase==3)&&p.Amount>0;
    Load=Ready?Load+((loaded?1:0)-Load)*blend:(loaded?1:0);
    if(Ready&&travel>.00001){
     Actor.DirectionX=(float)(dx/travel);Actor.DirectionY=(float)(dy/travel);
     Cycle+=travel*(17+5*Load);
    }
    Motion+=((Ready&&travel>.00001?1:0)-Motion)*blend;
    Actor.X=(float)p.X;Actor.Y=(float)p.Y;Actor.Id=100+p.Slot;
    Actor.ConstructionWalking=Motion>.002f;Actor.Phase=Cycle;
    X=p.X;Y=p.Y;Clock=now;Ready=true;
   }
   internal void Arms(float side,ref V3 elbow,ref V3 wrist){
    V3 heldElbow=new V3(side*.091f,.017f,.342f);
    V3 heldHand=new V3(side*.073f,.091f,.34f);
    elbow=elbow+(heldElbow-elbow)*Load;
    wrist=wrist+(heldHand-wrist)*Load;
   }
  }
  internal static void DrawPilotPorter(Mesh mesh,World world,Porter p){
   long start=MeasuringWalk?WalkClock():0;
   PorterPose pose=porterPoses.GetValue(p,NewPorterPose);
   pose.Track(p,world.Data.Seconds);
   if(MeasuringWalk){PoseTicks+=WalkClock()-start;PoseSamples++;}
   if(ReuseIdlePorters && p.Phase==0 && pose.Motion==0 && pose.Load==0){
    if(!pose.MatchesIdle(world.Data.Age)||pose.Idle.UnityOrder!=mesh.UnityOrder){
     if(pose.Idle==null)pose.Idle=new Mesh();
     pose.Idle.UnityOrder=mesh.UnityOrder;pose.Idle.Clear();
     BuildPorter(pose.Idle,world,p,pose);
     pose.IdleAge=world.Data.Age;pose.IdleId=pose.Actor.Id;
     pose.IdleX=pose.Actor.X;pose.IdleY=pose.Actor.Y;
     pose.IdleDx=pose.Actor.DirectionX;pose.IdleDy=pose.Actor.DirectionY;
     pose.IdleTextures=CitySurfaces.Enabled;
    }
    mesh.AppendIdlePorter(pose.Idle);
    return;
   }
   BuildPorter(mesh,world,p,pose);
  }
  static void BuildPorter(Mesh mesh,World world,Porter p,PorterPose pose){
   long start=MeasuringWalk?WalkClock():0;
   int first=mesh.Count;
   bool cache=mesh.CacheResidentParts;
   mesh.CacheResidentParts=UseResidentCache;
   try{ResidentUncached(mesh,pose.Actor,world.Data.Age,false,pose);MapResident(mesh,first,pose.Actor,world.Data.Age,false);}
   finally{mesh.CacheResidentParts=cache;}
   if(MeasuringWalk){long now=WalkClock();BodyTicks+=now-start;start=now;}
   mesh.Ox=(float)p.X;mesh.Oy=(float)p.Y;mesh.Angle=(float)Math.Atan2(pose.Actor.DirectionY,pose.Actor.DirectionX)-1.57f;
   mesh.Oz=Landscape.Height(mesh.Ox,mesh.Oy)+(float)Math.Abs(Math.Sin(pose.Cycle))*.004f*pose.Motion;
   mesh.Material=7;
   Color leather=Color.FromArgb(108,75,48);
   mesh.Beam(new V3(-.052f,.018f,.414f),new V3(.043f,.039f,.302f),.008f,leather);
   mesh.Box(.026f,.018f,.267f,.042f,.028f,.043f,leather);
   if((p.Phase==2||p.Phase==3)&&p.Amount>0){
    mesh.Material=3;
    mesh.Box(-.071f,.048f,.315f,.142f,.102f,.092f,p.Resource==1?Stone:p.Resource==2?Straw:Timber);
    for(int i=-1;i<=1;i+=2)mesh.Box(i*.044f-.005f,.047f,.314f,.01f,.104f,.095f,leather);
   }
   mesh.LeanPorter(first,mesh.Oz,pose.Actor.DirectionX,pose.Actor.DirectionY,pose.Load*.14f);
   mesh.Material=0;mesh.Oz=0;
   if(MeasuringWalk)GearTicks+=WalkClock()-start;
  }
 }

 public sealed partial class Mesh {
  internal void AppendIdlePorter(Mesh source){
   int first=Count;
   ReserveVertices(source.vertexLength);
   Array.Copy(source.vertices,0,vertices,vertexLength,source.vertexLength);
   vertexLength+=source.vertexLength;
   if(source.characterEnd>0){
    Array.Copy(source.characterUV,0,GetCharacterUV(Count),first,source.characterEnd);
    characterEnd=first+source.characterEnd;
   }
   Ox=source.Ox;Oy=source.Oy;Oz=source.Oz;Angle=source.Angle;Material=source.Material;
  }
  internal void LeanPorter(int first,float ground,float dx,float dy,float lean){
   if(lean<=0)return;
   int y=UnityOrder?2:1,z=3-y;
   for(int i=first*11;i<vertexLength;i+=11){
    float height=vertices[i+z]-ground-.265f;
    if(height<=0)continue;
    vertices[i]+=dx*height*lean;
    vertices[i+y]+=dy*height*lean;
   }
  }
 }
}