using System;
using UnityEngine;
using Verdelia;

public sealed class ArchitectureAssets : ScriptableObject {
 [Serializable] public sealed class Entry {public int Era,Kind,Level;public GameObject Prefab;}
 public Entry[] entries;
 static ArchitectureAssets cache;static bool loaded;
 public static GameObject Find(Building b,int age){
  if(b==null)return null;
  if(!loaded){cache=Resources.Load<ArchitectureAssets>("Architecture/Collection");loaded=true;}
  if(cache==null||cache.entries==null)return null;
  int era=b.Era<0?age:b.Era;
  foreach(var entry in cache.entries)if(entry.Era==era&&entry.Kind==b.Kind&&entry.Level==b.Level)return entry.Prefab;
  return null;
 }
 public static bool Matches(Building b,int age)=>Find(b,age)!=null;
}
