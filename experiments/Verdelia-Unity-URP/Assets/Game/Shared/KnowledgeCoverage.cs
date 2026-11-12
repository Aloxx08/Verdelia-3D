namespace Verdelia {
 public partial class World {
  public bool LocalKnowledge {get{return Data.FoundingState!=0;}}
  public static bool InKnowledgeRange(int x,int y,Building home){int dx=home.X-x,dy=home.Y-y;return dx*dx+dy*dy<=144;}
  public bool HasKnowledgeService(Building home){foreach(Building b in Data.Buildings)if(b.Kind==4&&!b.UnderConstruction&&(!LocalKnowledge||InKnowledgeRange(b.X,b.Y,home)))return true;return false;}
  public bool NeedsKnowledgeService(Building home){return LocalKnowledge?home.Level==3||home.Level==2&&BuildingEra(home)==Data.Age:home.Level>=2;}
  public string KnowledgeStatus(Building home){return HasKnowledgeService(home)?"Lieu de savoir accessible":"Aucun lieu de savoir à proximité";}
 }
}
