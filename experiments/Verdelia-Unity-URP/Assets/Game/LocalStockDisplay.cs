using System.Collections.Generic;
using UnityEngine;
using Verdelia;

// Read-only, coarse representation of the existing 30-unit local capacity.
public sealed class LocalStockDisplay : MonoBehaviour {
 readonly List<GameObject[]> groups=new List<GameObject[]>();
 Building building;int resource,last=-1;
 public int VisibleGroups {get;private set;}
 public void Initialize(Building value){
  building=value;resource=value.Kind-7;
  for(int i=0;i<transform.childCount;i++){
   var child=transform.GetChild(i);
   if(value.Kind==7&&child.name=="Buche"){
    groups.Add(new[]{child.gameObject,transform.GetChild(i+1).gameObject,transform.GetChild(i+2).gameObject});i+=2;
   }else if(value.Kind==8&&child.name=="Bloc extrait"||value.Kind==9&&child.name=="Fruits recoltes")groups.Add(new[]{child.gameObject});
  }
  Refresh();
 }
 public void Refresh(){
  if(building==null)return;
  double amount=System.Math.Max(0,System.Math.Min(30,building.LocalStock[resource]));
  int count=building.UnderConstruction||amount<=0?0:System.Math.Max(1,(int)System.Math.Floor(amount/30*groups.Count+1e-8));
  count=System.Math.Min(count,groups.Count);VisibleGroups=count;
  if(count==last)return;last=count;
  for(int i=0;i<groups.Count;i++)foreach(var item in groups[i])item.SetActive(i<count);
 }
}
