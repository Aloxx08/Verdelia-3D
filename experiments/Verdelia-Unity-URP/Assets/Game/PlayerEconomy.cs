using System;
using System.Collections.Generic;
using System.Drawing;

namespace Verdelia {
 public partial class World {
  // Applied by the new-world constructor only. Deserialization keeps saved stocks.
  internal void StartVillage(){Data.Money=600;Data.Resources=new double[]{100,80,100,20};}
  public string[] BudgetShortages(double gold,int[] materials,double knowledge=0){
   var result=new List<string>();
   if(Data.Money<gold)result.Add(Math.Ceiling(gold-Data.Money)+" or");
   if(materials!=null)for(int i=0;i<4;i++)if(Data.Resources[i]<materials[i])result.Add(Math.Ceiling(materials[i]-Data.Resources[i])+" "+Rules.ResourceNames[i].ToLowerInvariant());
   if(Data.Knowledge<knowledge)result.Add(Math.Ceiling(knowledge-Data.Knowledge)+" savoir");
   return result.ToArray();
  }
  public string BudgetError(double gold,int[] materials,double knowledge=0){var missing=BudgetShortages(gold,materials,knowledge);return missing.Length==0?null:"Il manque : "+string.Join(" · ",missing);}
  public string BuildBudgetError(int kind){return BudgetError(Price(kind),BuildCost(kind));}
  public string ValidateRoadPlan(IList<Point> cells,bool remove,out int count){
   count=0;if(AwaitingFoundation)return FoundationRequired;
   var seen=new HashSet<Point>();
   foreach(var p in cells){
    if(!seen.Add(p))continue;
    if(p.X<0||p.Y<0||p.X>=Rules.MapSize||p.Y>=Rules.MapSize)return "Le tracé sort de la carte.";
    if(remove){if(HasRoad(p.X,p.Y))count++;continue;}
    if(HasRoad(p.X,p.Y))continue;
    if(Water(p.X,p.Y))return "Le tracé traverse l’eau.";
    if(At(p.X,p.Y)!=null)return "Un bâtiment bloque le tracé.";
    count++;
   }
   if(count==0)return remove?"Aucun chemin à retirer.":"Aucune nouvelle parcelle dans le tracé.";
   if(!remove&&Data.Money<count)return "Il manque "+Math.Ceiling(count-Data.Money)+" or pour ce tracé.";
   return null;
  }
  public string CommitRoadPlan(IList<Point> cells,bool remove){
   int count;string error=ValidateRoadPlan(cells,remove,out count);if(error!=null)return error;
   // Validate the whole stroke before spending or changing any tile.
   foreach(var p in cells)Data.Roads[p.X*Rules.MapSize+p.Y]=!remove;
   if(!remove)Data.Money-=count;RoadRevision++;return null;
  }
 }
}
