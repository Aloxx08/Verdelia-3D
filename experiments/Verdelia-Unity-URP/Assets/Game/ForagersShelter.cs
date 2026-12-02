using System.Collections.Generic;
using UnityEngine;

public sealed class ForagersShelter : MonoBehaviour {
 readonly List<Material> materials=new List<Material>();
 public static GameObject Create(Transform parent,GameObject prefab){
  var item=new GameObject("Camp de cueillette");item.transform.SetParent(parent,false);
  item.AddComponent<ForagersShelter>().Build(prefab);return item;
 }
 Material Surface(Color color){
  var material=new Material(Shader.Find("Verdelia/TentSurface"));material.SetTexture("_BaseMap",Texture2D.whiteTexture);
  material.SetColor("_BaseColor",color);material.SetFloat("_BuildHeight",10000);materials.Add(material);return material;
 }
 void Build(GameObject prefab){
  var shelter=Instantiate(prefab,transform);shelter.transform.localScale=Vector3.one*.64f;shelter.transform.localPosition=new Vector3(-.18f,0,.12f);
  var wood=Surface(new Color(.22f,.14f,.075f));var wicker=Surface(new Color(.39f,.27f,.13f));
  var red=Surface(new Color(.40f,.075f,.035f));var green=Surface(new Color(.20f,.29f,.07f));var dried=Surface(new Color(.32f,.19f,.08f));
  for(int i=0;i<2;i++){
   float x=.12f+i*.24f;
   Beam(new Vector3(x,0,.10f),new Vector3(x,.39f,.10f),.021f,wood);
   Beam(new Vector3(x,0,-.02f),new Vector3(x,.39f,.10f),.016f,wood);
  }
  Beam(new Vector3(.10f,.36f,.10f),new Vector3(.39f,.36f,.10f),.022f,wood);
  for(int i=0;i<5;i++){
   float x=.14f+i*.047f;
   Beam(new Vector3(x,.35f,.10f),new Vector3(x,.26f,.10f),.005f,wicker);
   Part("Reserve suspendue",PrimitiveType.Sphere,new Vector3(x,.23f,.10f),new Vector3(.032f,.085f,.024f),dried);
  }
  for(int b=0;b<3;b++){
   float x=-.27f+b*.23f,z=-.27f+(b==1?-.06f:0);
   Part("Panier",PrimitiveType.Cylinder,new Vector3(x,.045f,z),new Vector3(.145f,.045f,.145f),wicker);
   for(int j=0;j<4;j++){
    float a=j*Mathf.PI*.5f;
    Part("Fruits recoltes",PrimitiveType.Sphere,new Vector3(x+Mathf.Cos(a)*.036f,.098f,z+Mathf.Sin(a)*.036f),Vector3.one*.048f,j%2==0?red:green);
   }
   for(int side=-1;side<=1;side+=2)Beam(new Vector3(x+side*.067f,.07f,z),new Vector3(x+side*.046f,.15f,z),.009f,wood);
   Beam(new Vector3(x-.046f,.15f,z),new Vector3(x+.046f,.15f,z),.009f,wood);
  }
 }
 GameObject Part(string label,PrimitiveType type,Vector3 position,Vector3 scale,Material material){
  var item=GameObject.CreatePrimitive(type);item.name=label;item.transform.SetParent(transform,false);item.transform.localPosition=position;item.transform.localScale=scale;
  item.GetComponent<MeshRenderer>().sharedMaterial=material;Destroy(item.GetComponent<Collider>());return item;
 }
 void Beam(Vector3 a,Vector3 b,float width,Material material){
  var item=Part("Bois et liens",PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(width,Vector3.Distance(a,b)*.5f,width),material);
  item.transform.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
 }
 void OnDestroy(){foreach(var material in materials)Destroy(material);}
}
