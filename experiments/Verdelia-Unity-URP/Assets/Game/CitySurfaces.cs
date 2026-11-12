using System;
using System.Collections.Generic;
using UnityEngine;
using Verdelia;

namespace Verdelia3D {
 public static class CitySurfaces {
  public static bool Enabled=true;
  const int Size=512, Layers=12;
  static Texture2DArray grain;
  public static void Apply(Material target) {
   if(!grain) {
    var packed=Resources.Load<TextAsset>("CitySurfaces/Grain");
    if(!packed)throw new InvalidOperationException("Textures des bâtiments et personnages absentes.");
    byte[] data=packed.bytes;
    if(data.Length!=Size*Size*Layers)throw new InvalidOperationException("Dimensions des textures incorrectes.");
    grain=new Texture2DArray(Size,Size,Layers,TextureFormat.R8,true,true);
    grain.name="Matières de la ville";grain.wrapMode=TextureWrapMode.Repeat;grain.filterMode=FilterMode.Trilinear;grain.anisoLevel=4;
    for(int layer=0;layer<Layers;layer++)grain.SetPixelData(data,0,layer,layer*Size*Size);
    grain.Apply(true,true);Resources.UnloadAsset(packed);
   }
   target.SetTexture("_CityGrain",grain);
   target.SetFloat("_CityTextures",Enabled?1:0);
  }
 }
 public static partial class Models {
  public static void Building(Mesh mesh,Building building,int age) {
   int first=mesh.Count;
   BuildingContents(mesh,building,age);
   int era=building.Era<0?age:building.Era;
   if(CitySurfaces.Enabled&&(building.Kind!=0||era!=0))mesh.MarkBuilding(first,era);
  }
  // A rest pose supplies stable coordinates even for arms and legs during work.
  static readonly Dictionary<int,Vector3[]> characterMaps=new Dictionary<int,Vector3[]>();
  static int mapBytes;
  internal static void MapResident(Mesh target,int first,AmbientActor actor,int age,bool detailed) {
   if(!CitySurfaces.Enabled)return;
   int key=(((age*60+actor.Id%60)*2+(detailed?1:0))*2)+(actor.Working?1:0);
   Vector3[] uv;
   if(!characterMaps.TryGetValue(key,out uv)) {
    var rest=new Mesh();
    ResidentUncached(rest,new AmbientActor{Id=actor.Id,DirectionX=0,DirectionY=1,Working=actor.Working},age,detailed);
    uv=rest.CharacterMap(actor.Id,age);
    if(mapBytes+uv.Length*12>32*1024*1024){characterMaps.Clear();mapBytes=0;}
    characterMaps.Add(key,uv);mapBytes+=uv.Length*12;
   }
   target.AppendCharacterMap(first,uv);
  }
 }
 public sealed partial class Mesh {
  Vector3[] characterUV;int characterEnd;
  internal void MarkBuilding(int first,int era) {
   for(int i=first*11+10;i<vertexLength;i+=11) {
    int m=(int)vertices[i];
    if(m==2||m==3||m==4||m==5||m==7||m==9||m==11||m==12)
     vertices[i]=m+((era>=6&&(m==2||m==4))?40:20);
   }
  }
  internal Vector3[] CharacterMap(int id,int age) {
   var result=new Vector3[Count];
   float ground=Landscape.Height(0,0);
   for(int j=0,i=0;i<Count;i++,j+=11) {
    float x=vertices[j],y=vertices[j+1],z=vertices[j+2]-ground;
    int material=(int)vertices[j+10],r=(int)Math.Round(vertices[j+6]*255),g=(int)Math.Round(vertices[j+7]*255);
    // z encodes layer + 1. Zero denotes a non-character vertex.
    int layer=material==8?10:material==3?0:material==2?3:4;
    if(material==7&&((r==63&&g==46)||(r==88&&g==69)||(r==44&&g==40)))layer=11;
    if(material==7&&r==66&&g==55)layer=9;
    float u=Math.Abs(vertices[j+3])>Math.Abs(vertices[j+4])?y:x;
    result[i]=new Vector3(u*7,z*7,layer+1);
   }
   return result;
  }
  internal void AppendCharacterMap(int first,Vector3[] coordinates) {
   if(first+coordinates.Length!=Count)throw new InvalidOperationException("Topologie du personnage incompatible.");
   Vector3[] destination=GetCharacterUV(Count);
   Array.Copy(coordinates,0,destination,first,coordinates.Length);characterEnd=Count;
  }
  internal Vector3[] GetCharacterUV(int count) {
   if(characterUV==null||characterUV.Length<count)Array.Resize(ref characterUV,count+count/2);
   return characterUV;
  }
  internal void ClearCharacterUV() {
   if(characterEnd>0)Array.Clear(characterUV,0,characterEnd);
   characterEnd=0;
  }
 }
}

