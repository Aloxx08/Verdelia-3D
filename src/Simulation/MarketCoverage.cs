namespace Verdelia {
 public partial class World {
  public bool LocalMarkets {get{return Data.FoundingState!=0;}}
  public static bool InMarketRange(int x,int y,Building home){int dx=home.X-x,dy=home.Y-y;return dx*dx+dy*dy<=100;}
  public bool HasMarket(Building home){foreach(Building market in Data.Buildings)if(market.Kind==1&&!market.UnderConstruction&&(!LocalMarkets||InMarketRange(market.X,market.Y,home)))return true;return false;}
  public string MarketStatus(Building home){return HasMarket(home)?"Marché accessible":"Aucun marché à proximité";}
 }
}
