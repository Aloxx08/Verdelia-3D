using System.Collections.Generic;
using UnityEngine;

// Decorative supplies only: progress consumes no simulation resources here.
public sealed class HouseConstructionMaterials : MonoBehaviour {
 readonly List<GameObject> supplies=new List<GameObject>();
 readonly List<float> until=new List<float>();
 Material wood,stone,hide;
 public int VisibleSupplies {get;private set;}
 public void Initialize(int kind=0){
  wood=Surface(new Color(.29f,.18f,.09f));stone=Surface(new Color(.34f,.34f,.29f));hide=Surface(new Color(.40f,.27f,.15f));
  if(kind>=7&&kind<=9){
   int poles=kind==7?6:kind==8?3:4;
   for(int i=0;i<poles;i++)Add("Perche du chantier",PrimitiveType.Cylinder,new Vector3(-.40f+i*.052f,.03f,-.27f),new Vector3(.04f,.14f,.04f),Quaternion.Euler(90,0,0),wood,.22f+i*.08f);
   int stones=kind==8?5:2;
   for(int i=0;i<stones;i++)Add("Pierre du chantier",PrimitiveType.Sphere,new Vector3(-.38f+i*.072f,.03f,.37f),new Vector3(.065f,.06f,.075f),Quaternion.Euler(0,i*31,0),stone,.20f+i*.09f);
   for(int i=0;i<3;i++)Add("Peau de couverture roulee",PrimitiveType.Cylinder,new Vector3(.28f+i*.065f,.03f,-.42f),new Vector3(.05f,.075f,.05f),Quaternion.Euler(90,0,0),hide,.66f+i*.11f);
   return;
  }
  for(int i=0;i<5;i++)Add("Perche en reserve",PrimitiveType.Cylinder,new Vector3(-.35f+i*.055f,.035f,.36f),new Vector3(.045f,.19f,.045f),Quaternion.Euler(90,8,0),wood,.20f+i*.12f);
  for(int i=0;i<4;i++)Add("Pierre de chantier",PrimitiveType.Sphere,new Vector3(.27f+(i%2)*.10f,.035f,.29f+(i/2)*.10f),new Vector3(.095f,.07f,.08f),Quaternion.Euler(0,i*37,0),stone,.18f+i*.14f);
  for(int i=0;i<3;i++)Add("Peau roulee",PrimitiveType.Cylinder,new Vector3(.28f+i*.065f,.035f,-.30f),new Vector3(.06f,.105f,.06f),Quaternion.Euler(90,0,0),hide,.66f+i*.11f);
 }
 Material Surface(Color tint){var m=new Material(Shader.Find("Verdelia/TentSurface"));m.SetTexture("_BaseMap",Texture2D.whiteTexture);m.SetColor("_BaseColor",tint);m.SetFloat("_BuildHeight",10000);return m;}
 void Add(string label,PrimitiveType type,Vector3 position,Vector3 scale,Quaternion rotation,Material material,float threshold){
  var item=GameObject.CreatePrimitive(type);item.name=label;item.transform.SetParent(transform,false);item.transform.localPosition=position;item.transform.localScale=scale;item.transform.localRotation=rotation;
  item.GetComponent<MeshRenderer>().sharedMaterial=material;Destroy(item.GetComponent<Collider>());supplies.Add(item);until.Add(threshold);
 }
 public void Refresh(float progress,bool constructing){
  VisibleSupplies=0;
  for(int i=0;i<supplies.Count;i++){bool visible=constructing&&progress<until[i];if(supplies[i].activeSelf!=visible)supplies[i].SetActive(visible);if(visible)VisibleSupplies++;}
 }
 void OnDestroy(){if(wood!=null)Destroy(wood);if(stone!=null)Destroy(stone);if(hide!=null)Destroy(hide);}
}
