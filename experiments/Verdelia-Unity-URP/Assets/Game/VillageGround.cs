using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Verdelia;
using Verdelia3D;

// Cosmetic soil skirts. No placement, collision or simulation changes.
public sealed class VillageGround : MonoBehaviour {
 World world;
 Material material; Texture2D texture;
 readonly Dictionary<Building,GameObject> patches=new Dictionary<Building,GameObject>();
 readonly List<Building> removed=new List<Building>();
 public void Initialize(World value,NaturePilotAssets assets){
  world=value;
  var shader=Shader.Find("Universal Render Pipeline/Lit");
  if(shader==null||assets.groundColors.Length<2){enabled=false;return;}
  var target=RenderTexture.GetTemporary(128,128,0,RenderTextureFormat.ARGB32);
  var previous=RenderTexture.active;
  try{
   Graphics.Blit(assets.groundColors[1],target);RenderTexture.active=target;
   texture=new Texture2D(128,128,TextureFormat.RGBA32,true);
   texture.ReadPixels(new Rect(0,0,128,128),0,0);
   var pixels=texture.GetPixels();
   for(int y=0;y<128;y++)for(int x=0;x<128;x++){
    float dx=(x-63.5f)/63.5f,dy=(y-63.5f)/63.5f;
    float edge=Mathf.Sqrt(dx*dx+dy*dy)+.13f*(Mathf.PerlinNoise(x*.08f,y*.08f)-.5f);
    var c=pixels[y*128+x];c.a=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,1,edge));pixels[y*128+x]=c;
   }
   texture.SetPixels(pixels);texture.wrapMode=TextureWrapMode.Clamp;texture.Apply();
  }finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);}
  material=new Material(shader);material.SetTexture("_BaseMap",texture);
  material.SetColor("_BaseColor",new Color(.8f,.77f,.67f,1));
  material.SetFloat("_Surface",1);material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
  material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.SetFloat("_ZWrite",0);
  material.SetFloat("_Smoothness",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;
  Refresh();
 }
 void Update(){if(material!=null)Refresh();}
 void Refresh(){
  removed.Clear();foreach(var pair in patches)if(!world.Data.Buildings.Contains(pair.Key))removed.Add(pair.Key);
  foreach(var b in removed){Destroy(patches[b].GetComponent<MeshFilter>().sharedMesh);Destroy(patches[b]);patches.Remove(b);}
  foreach(var b in world.Data.Buildings){
   if(!SoftRealism.Study(b.X,b.Y)||patches.ContainsKey(b))continue;
   const int n=8;var vertices=new Vector3[(n+1)*(n+1)];var uv=new Vector2[vertices.Length];var triangles=new int[n*n*6];
   for(int y=0;y<=n;y++)for(int x=0;x<=n;x++){
    float px=b.X+.5f+(x/(float)n-.5f)*1.48f,pz=b.Y+.5f+(y/(float)n-.5f)*1.48f;
    int i=y*(n+1)+x;vertices[i]=new Vector3(px,Landscape.Height(px,pz)+.012f,pz);uv[i]=new Vector2(x/(float)n,y/(float)n);
   }
   int k=0;for(int y=0;y<n;y++)for(int x=0;x<n;x++){int i=y*(n+1)+x;triangles[k++]=i;triangles[k++]=i+n+1;triangles[k++]=i+1;triangles[k++]=i+1;triangles[k++]=i+n+1;triangles[k++]=i+n+2;}
   var mesh=new UnityEngine.Mesh();mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
   var patch=new GameObject("Terre autour du batiment");patch.transform.SetParent(transform,false);patch.AddComponent<MeshFilter>().sharedMesh=mesh;
   var renderer=patch.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;
   patches.Add(b,patch);
  }
 }
 void OnDestroy(){foreach(var patch in patches.Values)if(patch!=null)Destroy(patch.GetComponent<MeshFilter>().sharedMesh);if(material!=null)Destroy(material);if(texture!=null)Destroy(texture);}
}
