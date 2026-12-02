using System;
using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  HudPane villageGuide;
  bool guideHidden;
  string guideState;
  Building guideBuilding;
  float guideRefreshAt;
  readonly Renderer.Batch logisticsPaths=new Renderer.Batch();
  readonly Mesh logisticsPathMesh=new Mesh();
  string logisticsPathState;
  bool IsLogisticsInspection => Inspected!=null&&World.LogisticsEnabled&&(World.IsDepot(Inspected)||World.ResourceIndex(Inspected.Kind)>=0||Inspected.Kind==2);

  void UpdateLogisticsPaths() {
   if(Scene.Renderer==null)return;
   string state=Inspected==null?"none":Inspected.X+"/"+Inspected.Y+"/"+World.RoadRevision+"/"+(int)(World.Data.Seconds*4);
   if(state==logisticsPathState)return;
   logisticsPathState=state;
   logisticsPathMesh.Clear();
   logisticsPathMesh.FollowTerrain=true;
   if(IsLogisticsInspection) {
    Building depot=World.IsDepot(Inspected)?Inspected:World.AssignedDepot(Inspected);
    if(depot!=null) {
     logisticsPathMesh.Box(depot.X+.06f,depot.Y+.06f,.13f,.88f,.88f,.015f,Color.Goldenrod);
     if(depot!=Inspected) {
      int[] dx={1,0,-1,0},dy={0,1,0,-1};
      for(int i=0;i<4;i++) {
       var route=World.LogisticsRoute(depot.X+dx[i],depot.Y+dy[i],Inspected);
       if(route==null)continue;
       DrawLogisticsRoute(route,Color.Goldenrod);
       break;
      }
     }
     foreach(Porter porter in World.Data.Porters) {
      bool relevant=depot==Inspected?porter.DepotX==depot.X&&porter.DepotY==depot.Y:porter.TargetX==Inspected.X&&porter.TargetY==Inspected.Y;
      if(!relevant||porter.Phase==0)continue;
      bool returning=porter.Phase==2||porter.Phase==4;
      Building destination=World.At(returning?porter.DepotX:porter.TargetX,returning?porter.DepotY:porter.TargetY);
      var route=World.LogisticsRoute((int)porter.X,(int)porter.Y,destination);
      if(route!=null)DrawLogisticsRoute(route,porter.Amount>0&&(porter.Phase==2||porter.Phase==3)?Color.LightGreen:Color.LightSkyBlue);
     }
    }
   }
   Scene.Renderer.Upload(logisticsPaths,logisticsPathMesh,true);
  }

  void DrawLogisticsRoute(System.Collections.Generic.List<Point> route,Color color) {
   foreach(Point cell in route)logisticsPathMesh.Box(cell.X+.40f,cell.Y+.40f,.16f,.20f,.20f,.025f,color);
  }

  void UpdateVillageGuidance() {
   if(villageGuide==null) {
    villageGuide=new HudPane {Name="VillageGuidance",Owner=Controls,Draw=DrawVillageGuidance};
    Controls.Add(villageGuide);
   }
   villageGuide.Bounds=new Rectangle(18,108,262,214);
   villageGuide.Visible=!guideHidden&&!atlasStats&&World.LogisticsEnabled&&(Inspected==null||IsLogisticsInspection);
   if(!villageGuide.Visible)return;
   float now=UnityEngine.Time.realtimeSinceStartup;
   if(now<guideRefreshAt&&guideBuilding==Inspected)return;
   guideBuilding=Inspected;
   guideRefreshAt=now+.25f;
   string state=GuidanceText();
   if(state!=guideState){guideState=state;villageGuide.Invalidate();}
  }

  int NextGuideKind() {
   if(World.CompletedCount(9)+World.CompletedCount(11)==0)return 9;
   foreach(int kind in new[]{7,8,2,1})if(World.CompletedCount(kind)==0)return kind;
   return -1;
  }

  string GuidanceText() {
   if(IsLogisticsInspection) {
    Building building=Inspected;
    string details=World.LogisticsStatus(building);
    Building depot=World.IsDepot(building)?building:World.AssignedDepot(building);
    if(depot!=null)details+="\nDépôt en "+depot.X+", "+depot.Y;
    if(details.Contains("Aucun dépôt"))details+="\nGarde un accès libre jusqu'à un dépôt situé à moins de 12 parcelles.";
    else if(details.Contains("plein"))details+="\nUtilise les stocks ou ajoute un entrepôt accessible.";
    else if(details.Contains("Manque"))details+="\nLes porteurs doivent approvisionner l'atelier en bois et pierre.";
    return details+"\nOr : liaison au dépôt. Vert : chargé. Bleu : trajet à vide.";
   }
   int next=NextGuideKind();
   foreach(Building site in World.Data.Buildings)
    if(site.ConstructionRemaining>0&&(site.Kind==next||(next==9&&site.Kind==11)))
     return "Construction en cours\nLaisse les ouvriers terminer ce chantier. Garde un passage libre entre le bâtiment et le dépôt.";
   if(World.CompletedCount(9)+World.CompletedCount(11)==0)return "Assurer la nourriture\nConstruis une ferme près du dépôt. Les porteurs apporteront ses récoltes.";
   if(World.CompletedCount(7)==0)return "Produire du bois\nPlace un bûcheron près des arbres et garde son accès au dépôt libre.";
   if(World.CompletedCount(8)==0)return "Produire de la pierre\nConstruis une carrière accessible depuis le dépôt.";
   if(World.CompletedCount(2)==0)return "Fabriquer des outils\nConstruis un atelier. Il consomme du bois et de la pierre livrés par les porteurs.";
   if(World.CompletedCount(1)==0)return "Financer le village\nConstruis un commerce pour développer tes revenus.";
   return "Ton village produit ses ressources.\nDéveloppe les logements et les recherches pour préparer la prochaine époque.";
  }

  void DrawVillageGuidance(Graphics graphics) {
   Round(graphics,villageGuide,AtlasInk,Muted);
   DrawText(graphics,Inspected==null?"PROCHAINE ÉTAPE":"LOGISTIQUE",14,12,12,Paper,true);
   Wrap(graphics,guideState??"",new RectangleF(14,39,234,132),14,Paper);
   Button(graphics,villageGuide,"Masquer (G)",new RectangleF(14,181,104,25),()=>{guideHidden=true;villageGuide.Visible=false;},false);
   if(Inspected==null&&NextGuideKind()>=0)Button(graphics,villageGuide,"Construire",new RectangleF(130,181,118,25),()=>{atlasDrawer=false;SelectConstruction(NextGuideKind());},true);
  }
 }
}
