using System.Collections.Generic;
using UnityEngine;

public sealed class QuarryShelter : MonoBehaviour {
 readonly List<Material> materials=new List<Material>();
 readonly List<Mesh> meshes=new List<Mesh>();
 public static GameObject Create(Transform parent,GameObject prefab){
  var item=new GameObject("Carriere paleolithique");item.transform.SetParent(parent,false);
  item.AddComponent<QuarryShelter>().Build(prefab);return item;
 }
 Material Surface(Color color){
  var material=new Material(Shader.Find("Verdelia/TentSurface"));material.SetTexture("_BaseMap",Texture2D.whiteTexture);
  material.SetColor("_BaseColor",color);material.SetFloat("_BuildHeight",10000);materials.Add(material);return material;
 }
 void Build(GameObject prefab){
  var shelter=Instantiate(prefab,transform);shelter.transform.localScale=Vector3.one*.57f;shelter.transform.localPosition=new Vector3(-.20f,0,.14f);
  var rock=Surface(new Color(.31f,.30f,.26f));var fresh=Surface(new Color(.43f,.42f,.36f));var wood=Surface(new Color(.22f,.14f,.075f));
  Stone("Bloc a debiter",new Vector3(.23f,.14f,.14f),new Vector3(.30f,.28f,.34f),rock,1);
  Stone("Bloc extrait",new Vector3(.30f,.065f,-.33f),new Vector3(.20f,.13f,.17f),fresh,2);
  Stone("Bloc extrait",new Vector3(.06f,.055f,-.22f),new Vector3(.15f,.11f,.18f),fresh,3);
  for(int i=0;i<9;i++){
   float angle=i*2.4f,radius=.035f+i*.012f;
   Stone("Gravat",new Vector3(-.22f+Mathf.Cos(angle)*radius,.018f,-.29f+Mathf.Sin(angle)*radius),new Vector3(.05f,.036f,.044f),i%2==0?rock:fresh,i+10);
  }
  var handle=GameObject.CreatePrimitive(PrimitiveType.Cylinder);handle.name="Manche du percuteur";handle.transform.SetParent(transform,false);
  handle.transform.localPosition=new Vector3(.31f,.18f,-.28f);handle.transform.localRotation=Quaternion.Euler(0,0,-22);handle.transform.localScale=new Vector3(.018f,.12f,.018f);handle.GetComponent<MeshRenderer>().sharedMaterial=wood;Destroy(handle.GetComponent<Collider>());
  Stone("Percuteur de pierre",new Vector3(.35f,.28f,-.28f),new Vector3(.095f,.06f,.055f),rock,24);
  Stone("Percuteur manuel",new Vector3(.04f,.035f,-.36f),new Vector3(.065f,.07f,.055f),rock,29);
 }
 void Stone(string label,Vector3 position,Vector3 size,Material material,int seed){
  var random=new System.Random(seed);const int sides=7;var corners=new Vector3[sides*3];
  for(int row=0;row<3;row++)for(int i=0;i<sides;i++){
   float angle=i*Mathf.PI*2/sides,radius=(row==1?.5f:.34f)*(.8f+(float)random.NextDouble()*.2f);
   float height=row==0?-.5f:row==1?-.06f:.34f+(float)random.NextDouble()*.16f;
   corners[row*sides+i]=new Vector3(Mathf.Cos(angle)*radius,height,Mathf.Sin(angle)*radius);
  }
  var triangles=new List<int>();
  for(int row=0;row<2;row++)for(int i=0;i<sides;i++){
   int a=row*sides+i,b=row*sides+(i+1)%sides;
   triangles.AddRange(new[]{a,a+sides,b,b,a+sides,b+sides});
  }
  for(int i=1;i<sides-1;i++){triangles.AddRange(new[]{0,i,i+1});triangles.AddRange(new[]{14,14+i+1,14+i});}
  int[] faces=triangles.ToArray();
  var vertices=new Vector3[faces.Length];var indices=new int[faces.Length];for(int i=0;i<faces.Length;i++){vertices[i]=corners[faces[i]];indices[i]=i;}
  var mesh=new Mesh();mesh.vertices=vertices;mesh.triangles=indices;mesh.RecalculateNormals();mesh.RecalculateBounds();meshes.Add(mesh);
  var item=new GameObject(label);item.transform.SetParent(transform,false);item.transform.localPosition=position;item.transform.localScale=size;item.transform.localRotation=Quaternion.Euler(0,seed*31%45,0);
  item.AddComponent<MeshFilter>().sharedMesh=mesh;item.AddComponent<MeshRenderer>().sharedMaterial=material;
 }
 void OnDestroy(){foreach(var material in materials)Destroy(material);foreach(var mesh in meshes)Destroy(mesh);}
}
