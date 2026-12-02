using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  sealed class TentView {internal GameObject Root;internal MeshRenderer[] Renderers;internal float Bottom,Top;internal LocalStockDisplay Stock;internal HouseConstructionMaterials Supplies;}
  readonly Dictionary<Building,TentView> tents=new Dictionary<Building,TentView>();
  readonly List<Building> removedTents=new List<Building>();
  readonly MaterialPropertyBlock tentProperties=new MaterialPropertyBlock();
  int tentSites;
  void SyncTents(World world,float remainder){
   removedTents.Clear();foreach(var pair in tents)if(!world.Data.Buildings.Contains(pair.Key)||!TentPilotAssets.Matches(pair.Key,world.Data.Age))removedTents.Add(pair.Key);
   foreach(var b in removedTents){Object.Destroy(tents[b].Root);tents.Remove(b);}
   tentSites=0;
   foreach(var b in world.Data.Buildings){
    if(!TentPilotAssets.Matches(b,world.Data.Age))continue;
    if(!tents.TryGetValue(b,out var view)){
     var item=b.Kind==9?ForagersShelter.Create(root,TentPilotAssets.Current.prefabs[0]):b.Kind==8?QuarryShelter.Create(root,TentPilotAssets.Current.prefabs[0]):b.Kind==7?WoodcuttersShelter.Create(root,TentPilotAssets.Current.prefabs[0]):Object.Instantiate(TentPilotAssets.Current.prefabs[b.Kind==Rules.MainBuilding?0:1],root);
     item.transform.position=new Vector3(b.X+.5f,Landscape.BuildingBase(b.X,b.Y)+.025f,b.Y+.5f);
     item.transform.rotation=Quaternion.Euler(0,180,0);
     var renderers=item.GetComponentsInChildren<MeshRenderer>();var bounds=renderers[0].bounds;
     foreach(var r in renderers)bounds.Encapsulate(r.bounds);
     view=new TentView{Root=item,Renderers=renderers,Bottom=bounds.min.y,Top=bounds.max.y};tents.Add(b,view);
     if(b.Kind>=7&&b.Kind<=9){view.Stock=item.AddComponent<LocalStockDisplay>();view.Stock.Initialize(b);}
    }
    float progress=b.UnderConstruction?Mathf.Clamp01((float)(1-(b.ConstructionRemaining-remainder)/b.ConstructionTotal)):1;
    if(b.UnderConstruction)tentSites++;
    if((b.Kind==0||(b.Kind>=7&&b.Kind<=9))&&b.UnderConstruction&&view.Supplies==null){
     var supplies=new GameObject("Materiaux du chantier");supplies.transform.SetParent(view.Root.transform,false);
     view.Supplies=supplies.AddComponent<HouseConstructionMaterials>();view.Supplies.Initialize(b.Kind);
    }
    if(view.Supplies!=null)view.Supplies.Refresh(progress,b.UnderConstruction);
    tentProperties.SetFloat("_BuildHeight",Mathf.Lerp(view.Bottom-.01f,view.Top+.01f,progress));
    foreach(var r in view.Renderers)r.SetPropertyBlock(tentProperties);
    if(view.Stock!=null)view.Stock.Refresh();
   }
  }
  void ClearTents(){ClearArchitecture();ClearForagers();ClearQuarryWorkers();ClearWoodworkers();foreach(var view in tents.Values)Object.Destroy(view.Root);tents.Clear();}
 }
}
