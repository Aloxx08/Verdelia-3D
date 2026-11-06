using System;
using System.Xml.Serialization;

namespace Verdelia {
 public partial class Building {
  // Missing XML fields mean an already completed building (older saves).
  public double ConstructionTotal,ConstructionRemaining;
  [XmlIgnore] public bool UnderConstruction {get{return ConstructionRemaining>0;}}
  [XmlIgnore] public double ConstructionProgress {get{return UnderConstruction?1-ConstructionRemaining/ConstructionTotal:1;}}
  [XmlIgnore] public int ConstructionStage {get{return UnderConstruction?1+Math.Min(3,(int)(ConstructionProgress*4)):0;}}
 }
 public partial class World {
  public bool NeedsFoundationPlacement {get{return Data.FoundingState==1;}}
  public Building FoundationSite {get{return Data.Buildings.Find(delegate(Building b){return b.Kind==Rules.MainBuilding&&b.UnderConstruction;});}}
  public static double ConstructionDuration(int kind){return kind==Rules.MainBuilding?30:20;}
  public int CompletedCount(int kind){int count=0;foreach(Building b in Data.Buildings)if(b.Kind==kind&&!b.UnderConstruction)count++;return count;}
  public void Tick(double dt){
   if(!Finite(dt)||dt<=0)return;dt=Math.Min(dt,2);
   while(dt>1e-9){
    double step=dt;foreach(Building b in Data.Buildings)if(b.UnderConstruction)step=Math.Min(step,b.ConstructionRemaining);
    bool waiting=AwaitingFoundation;
    if(!waiting)TickEconomy(step);
    AdvanceConstruction(step);EnsureLogistics();
    if(!waiting)UpdateRiverTraffic();
    dt-=step;
   }
  }
  void AdvanceConstruction(double dt){
   foreach(Building b in Data.Buildings)if(b.UnderConstruction){b.ConstructionRemaining=Math.Max(0,b.ConstructionRemaining-dt);if(b.ConstructionRemaining<1e-8)b.ConstructionRemaining=0;if(!b.UnderConstruction&&b.Kind==Rules.MainBuilding&&Data.FoundingState==3)Data.FoundingState=2;}
  }
 }
}
