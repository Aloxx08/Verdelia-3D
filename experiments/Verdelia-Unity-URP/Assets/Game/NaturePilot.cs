using System.Collections.Generic;
using UnityEngine;
using Verdelia;
using Verdelia3D;

public sealed class NaturePilot : MonoBehaviour {
 readonly List<GameObject> plants=new List<GameObject>();
 readonly List<Vector2Int> cells=new List<Vector2Int>();
 World world;
 readonly Dictionary<Material,Material> treeMaterials=new Dictionary<Material,Material>();
 readonly Dictionary<UnityEngine.Mesh,UnityEngine.Mesh> crowns=new Dictionary<UnityEngine.Mesh,UnityEngine.Mesh>();
 void OnDestroy(){foreach(var material in treeMaterials.Values)Destroy(material);foreach(var mesh in crowns.Values)Destroy(mesh);}
 void TuneTree(GameObject tree){
  // The supplier marks leaf cards with alpha=1, bark with alpha=0.
  // Grow each four-vertex card around its centre; keep branch geometry intact.
  foreach(var filter in tree.GetComponentsInChildren<MeshFilter>(true)){
   var source=filter.sharedMesh;
   if(source==null||!source.isReadable)continue;
   if(!crowns.TryGetValue(source,out var fuller)){
    fuller=Instantiate(source);var vertices=fuller.vertices;var colors=fuller.colors;
    for(int i=0;i+3<vertices.Length&&i+3<colors.Length;i++){
     if(colors[i].a<.99f||colors[i+1].a<.99f||colors[i+2].a<.99f||colors[i+3].a<.99f)continue;
     var centre=(vertices[i]+vertices[i+1]+vertices[i+2]+vertices[i+3])*.25f;
     for(int j=0;j<4;j++)vertices[i+j]=centre+(vertices[i+j]-centre)*2.15f;
     i+=3;
    }
    fuller.vertices=vertices;fuller.RecalculateBounds();crowns.Add(source,fuller);
   }
   filter.sharedMesh=fuller;
  }
  foreach(var renderer in tree.GetComponentsInChildren<MeshRenderer>(true)){
   var source=renderer.sharedMaterial;
   if(source==null)continue;
   if(!treeMaterials.TryGetValue(source,out var material)){
    material=new Material(source);
    material.SetColor("_LeafColor",new Color(.65f,.78f,.43f,1));
    material.SetFloat("_Cutoff",.28f);
    material.SetColor("_BarkColor",new Color(.65f,.52f,.39f,1));
    material.SetFloat("_LeafTranslucency",.12f);material.SetFloat("_LeafSmoothness",0);
    treeMaterials.Add(source,material);
   }
   renderer.sharedMaterial=material;
  }
  foreach(var group in tree.GetComponentsInChildren<LODGroup>()){
   var levels=group.GetLODs();
   for(int i=0;i<levels.Length;i++)levels[i].screenRelativeTransitionHeight=i==0?.05f:i==1?.018f:.003f;
   group.SetLODs(levels);
  }
 }
 public void Populate(World value){
  world=value;
  if(!SoftRealism.Enabled)return;
  var assets=Resources.Load<NaturePilotAssets>("NaturePilot/Collection");
  if(assets==null)return;
  var random=new System.Random(7319);
  for(int x=4;x<18;x++)for(int y=4;y<20;y++){
   if(World.Water(x,y)||Landscape.Slope(x,y)>.5f)continue;
   int kind=Landscape.Forest(x,y)?(random.NextDouble()<.3?2:1):0;
   float patch=Mathf.PerlinNoise(x*.36f+17,y*.36f+9);
   if(kind==0&&patch<.46f)continue;
   int count=kind==0?3+(int)(patch*6):2;
   float cx=x+.2f+(float)random.NextDouble()*.6f,cz=y+.2f+(float)random.NextDouble()*.6f;
   for(int clump=0;clump<count;clump++){
   var mesh=assets.meshes[kind];
   float px=Mathf.Clamp(cx+((float)random.NextDouble()-.5f)*.55f,x+.06f,x+.94f),pz=Mathf.Clamp(cz+((float)random.NextDouble()-.5f)*.55f,y+.06f,y+.94f);
   float height=kind==0?.12f+(float)random.NextDouble()*.12f:kind==1?.25f+(float)random.NextDouble()*.2f:.4f+(float)random.NextDouble()*.2f;
   float scale=height/Mathf.Max(.01f,mesh.bounds.size.y);
   var plant=new GameObject(kind==0?"Herbe Unity":kind==1?"Fougere Unity":"Buisson Unity");
   plant.transform.SetParent(transform,false);
   plant.transform.localScale=Vector3.one*scale;
   plant.transform.position=new Vector3(px,Landscape.Height(px,pz)-mesh.bounds.min.y*scale,pz);
   plant.transform.rotation=Quaternion.Euler(0,(float)random.NextDouble()*360,0);
   plant.AddComponent<MeshFilter>().sharedMesh=mesh;
   plant.AddComponent<MeshRenderer>().sharedMaterial=assets.materials[kind];
   plants.Add(plant);cells.Add(new Vector2Int(x,y));
   }
  }
  for(int x=4;x<18;x++)for(int y=4;y<20;y++){
   if(!TreePilotAssets.Replaces(x,y)||!world.IsForest(x,y)||world.IsDeposit(x,y)||World.Water(x,y))continue;
   var prefab=TreePilotAssets.Current.prefabs[(x+y)%2];
   var tree=Instantiate(prefab,transform);
   TuneTree(tree);
   float px=x+.22f+Landscape.Seed(x+21,y)*.56f,py=y+.22f+Landscape.Seed(x,y+17)*.56f;
   float scale=1.25f+(x+y)%3*.3f;
   tree.transform.localScale=Vector3.one*scale;
   tree.transform.position=new Vector3(px,Landscape.Height(px,py),py);
   tree.transform.rotation=Quaternion.Euler(0,Landscape.Seed(x+73,y)*360,0);
   plants.Add(tree);cells.Add(new Vector2Int(x,y));
  }
  Refresh();
  gameObject.AddComponent<VillageGround>().Initialize(world,assets);
 }
 void Update(){Refresh();}
 void Refresh(){
  if(world==null)return;
  for(int i=0;i<plants.Count;i++){
   var c=cells[i];bool visible=world.At(c.x,c.y)==null&&!world.HasRoad(c.x,c.y);
   if(visible)foreach(var building in world.Data.Buildings){
    if(c.y==building.Y+1&&System.Math.Abs(c.x-building.X)<=1){visible=false;break;}
   }
   if(plants[i].activeSelf!=visible)plants[i].SetActive(visible);
  }
 }
}
