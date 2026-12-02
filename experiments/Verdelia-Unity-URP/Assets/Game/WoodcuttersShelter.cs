using UnityEngine;

// Existing Tent Pack shelter with a small, purely decorative timber yard.
public sealed class WoodcuttersShelter : MonoBehaviour {
 Material bark,cut,stone;
 public static GameObject Create(Transform parent,GameObject prefab){
  var root=new GameObject("Abri du bucheron");root.transform.SetParent(parent,false);
  var yard=root.AddComponent<WoodcuttersShelter>();yard.Build(prefab);return root;
 }
 Material Surface(Color tint){
  var material=new Material(Shader.Find("Verdelia/TentSurface"));
  material.SetTexture("_BaseMap",Texture2D.whiteTexture);material.SetColor("_BaseColor",tint);material.SetFloat("_BuildHeight",10000);return material;
 }
 void Build(GameObject prefab){
  // Reuse the imported hide roof and its timber structure, preserving proportions.
  var shelter=Instantiate(prefab,transform);shelter.transform.localScale=Vector3.one*.72f;
  shelter.transform.localPosition=new Vector3(-.15f,0,.08f);
  bark=Surface(new Color(.20f,.12f,.065f));cut=Surface(new Color(.43f,.31f,.17f));stone=Surface(new Color(.23f,.24f,.22f));
  for(int row=0;row<3;row++)for(int i=0;i<3-row;i++){
   float x=.17f+i*.083f+row*.0415f,y=.042f+row*.071f;
   Cylinder("Buche",new Vector3(x,y,.10f),.077f,.38f,Quaternion.Euler(90,0,0),bark);
   Cylinder("Bois coupe",new Vector3(x,y,-.093f),.064f,.006f,Quaternion.Euler(90,0,0),cut);
   Cylinder("Bois coupe",new Vector3(x,y,.293f),.064f,.006f,Quaternion.Euler(90,0,0),cut);
  }
  Cylinder("Billot",new Vector3(.23f,.065f,-.30f),.17f,.13f,Quaternion.identity,bark);
  Cylinder("Dessus du billot",new Vector3(.23f,.132f,-.30f),.15f,.006f,Quaternion.identity,cut);
  Cylinder("Manche de hache",new Vector3(.23f,.22f,-.30f),.016f,.18f,Quaternion.Euler(0,0,-18),bark);
  var head=GameObject.CreatePrimitive(PrimitiveType.Cube);head.name="Lame de pierre";head.transform.SetParent(transform,false);
  head.transform.localPosition=new Vector3(.25f,.29f,-.30f);head.transform.localScale=new Vector3(.075f,.037f,.026f);head.GetComponent<MeshRenderer>().sharedMaterial=stone;Destroy(head.GetComponent<Collider>());
  for(int i=0;i<4;i++)Cylinder("Eclat de bois",new Vector3(.10f+i*.055f,.008f,-.39f),.017f,.04f,Quaternion.Euler(90,20+i*37,0),cut);
 }
 void Cylinder(string label,Vector3 position,float diameter,float length,Quaternion rotation,Material material){
  var item=GameObject.CreatePrimitive(PrimitiveType.Cylinder);item.name=label;item.transform.SetParent(transform,false);
  item.transform.localPosition=position;item.transform.localRotation=rotation;item.transform.localScale=new Vector3(diameter,length*.5f,diameter);
  item.GetComponent<MeshRenderer>().sharedMaterial=material;Destroy(item.GetComponent<Collider>());
 }
 void OnDestroy(){if(bark!=null)Destroy(bark);if(cut!=null)Destroy(cut);if(stone!=null)Destroy(stone);}
}
