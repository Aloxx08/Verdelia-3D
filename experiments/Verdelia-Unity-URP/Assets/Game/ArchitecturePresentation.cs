using System.Collections.Generic;
using UnityEngine;
using Verdelia;
namespace Verdelia3D {
 public sealed partial class Renderer {
  sealed class ArchitectureView {internal GameObject Root,Prefab;internal MeshRenderer[] Renderers;internal float Bottom,Top;}
  readonly Dictionary<Building,ArchitectureView> architecture=new Dictionary<Building,ArchitectureView>();
  readonly List<Building> oldArchitecture=new List<Building>();
  readonly MaterialPropertyBlock architectureProperties=new MaterialPropertyBlock();
  int architectureSites;
  internal int NativeArchitectureCount=>architecture.Count;
  void SyncArchitecture(World world,float remainder){
   oldArchitecture.Clear();foreach(var pair in architecture)if(!world.Data.Buildings.Contains(pair.Key)||ArchitectureAssets.Find(pair.Key,world.Data.Age)!=pair.Value.Prefab)oldArchitecture.Add(pair.Key);
   foreach(var b in oldArchitecture){Object.Destroy(architecture[b].Root);architecture.Remove(b);}
   architectureSites=0;
   foreach(var b in world.Data.Buildings){
    var prefab=ArchitectureAssets.Find(b,world.Data.Age);if(prefab==null)continue;
    if(!architecture.TryGetValue(b,out var view)){
     var item=Object.Instantiate(prefab,root);item.transform.position=new Vector3(b.X+.5f,Landscape.BuildingBase(b.X,b.Y)+.025f,b.Y+.5f);item.transform.rotation=Quaternion.Euler(0,180,0);
     var renderers=item.GetComponentsInChildren<MeshRenderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
     view=new ArchitectureView{Root=item,Prefab=prefab,Renderers=renderers,Bottom=bounds.min.y,Top=bounds.max.y};architecture.Add(b,view);
    }
    float progress=b.UnderConstruction?Mathf.Clamp01((float)(1-(b.ConstructionRemaining-remainder)/b.ConstructionTotal)):1;
    if(b.UnderConstruction)architectureSites++;
    architectureProperties.SetFloat("_BuildHeight",Mathf.Lerp(view.Bottom-.01f,view.Top+.01f,progress));foreach(var r in view.Renderers)r.SetPropertyBlock(architectureProperties);
   }
  }
  void ClearArchitecture(){foreach(var v in architecture.Values)Object.Destroy(v.Root);architecture.Clear();architectureSites=0;}
 }
}
