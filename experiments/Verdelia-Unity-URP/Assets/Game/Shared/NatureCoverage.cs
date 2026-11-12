using System;
namespace Verdelia {
 public partial class World {
  public bool LocalNature {get{return Data.FoundingState!=0;}}
  public static bool InNatureRange(int x,int y,Building home){int dx=home.X-x,dy=home.Y-y;return dx*dx+dy*dy<=64;}
  public double NatureBonus(Building home){double best=0;foreach(Building b in Data.Buildings)if(b.Kind==3&&!b.UnderConstruction&&InNatureRange(b.X,b.Y,home))best=Math.Max(best,Rules.Types[3].Comfort*BuildingBoost(b));return best;}
  public double AverageNatureBonus(){double sum=0,capacity=0;foreach(Building b in Data.Buildings)if(!b.UnderConstruction&&(b.Kind==0||b.Kind==6)){double weight=Rules.Types[b.Kind].Capacity*b.Level;sum+=NatureBonus(b)*weight;capacity+=weight;}return capacity>0?sum/capacity:0;}
  public double HomeHappiness(Building home,Economy e){return LocalNature?Math.Max(10,Math.Min(100,e.BaseHappiness+NatureBonus(home))):e.Happiness;}
 }
}
