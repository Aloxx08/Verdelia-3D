using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static void EconomyChecks(){
  World w=LegacyWorld();w.Data.Money=10000;double wood=w.Data.Resources[0],money=w.Data.Money;
  Check(w.Build(7,10,10)==null&&w.Data.Resources[0]==wood-5&&w.Data.Money<money,"Construction debite pieces et materiaux");
  w.Data.Resources[0]=0;money=w.Data.Money;int count=w.Data.Buildings.Count;Check(w.Build(8,9,10)!=null&&w.Data.Money==money&&w.Data.Buildings.Count==count,"Penurie refuse la construction sans debit partiel");w.Harvest(0);Check(w.Data.Resources[0]==3,"Recolte manuelle de secours");
  w.Data.Resources=new double[]{1000,1000,1000,1000};w.Build(8,9,10);w.Build(9,8,10);w.Build(2,7,10);w.Build(1,6,10);
  FinishSites(w);Economy before=w.Calculate();double tools=w.Data.Resources[3];w.Tick(1);Check(w.Data.Resources[3]>tools&&w.Calculate().Production[2]>0,"Filieres automatiques et fabrication d'outils");
  w.Data.Resources[0]=w.Data.Resources[1]=0;Check(w.Calculate().Production[3]==0,"Atelier arrete sans bois et pierre");
  w.Data.Resources=new double[]{1000,1000,1000,1000};Building home=w.Data.Buildings[0];int capacity=w.Calculate().Capacity;wood=w.Data.Resources[0];Check(w.Upgrade(home)==null&&home.Level==2&&w.Calculate().Capacity==capacity+12&&w.Data.Resources[0]<wood,"Amelioration manuelle consomme les ressources et augmente la capacite");
  Check(w.CanUpgrade(home)!=null,"Niveau 3 exige un lieu de savoir");w.Build(4,5,10);FinishSites(w);Check(w.Upgrade(home)==null&&home.Level==3,"Niveau 3 accessible apres satisfaction des besoins");money=w.Data.Money;Check(w.Upgrade(home)!=null&&money==w.Data.Money,"Niveau maximal sans debit");
  w.Data.Age=1;w.Data.Research[0]=w.Data.Research[1]=true;Check(home.Era==0&&w.Upgrade(home)==null&&home.Era==1&&home.Level==3,"Nouvelle epoque conserve l'ancien habitat jusqu'a modernisation manuelle");
  World hungry=LegacyWorld();hungry.Data.Resources[2]=0;Check(hungry.Calculate().FoodSupply==0&&hungry.Calculate().Growth==0&&hungry.Calculate().Happiness<LegacyWorld().Calculate().Happiness,"Penurie alimentaire freine croissance et bien-etre");
  World crowded=LegacyWorld();crowded.Data.Money=10000;crowded.Data.Resources=new double[]{1000,1000,1000,1000};for(int x=3;x<14;x++)crowded.Data.Buildings.Add(new Building(2,x,6){Level=3});double available=crowded.Data.Resources[0]=.01;crowded.Data.Resources[1]=.01;tools=crowded.Data.Resources[3];crowded.Tick(2);Check(crowded.Data.Resources[3]>tools&&crowded.Data.Resources[3]-tools<=available+.00001&&crowded.Data.Resources[0]>=0&&crowded.Data.Resources[1]>=0,"Transformation limitee aux intrants disponibles sans stocks negatifs");
  using(StringReader input=new StringReader("<SaveData><Buildings><Building><Kind>0</Kind><X>11</X><Y>11</Y></Building></Buildings></SaveData>")){SaveData legacy=(SaveData)new System.Xml.Serialization.XmlSerializer(typeof(SaveData)).Deserialize(input);World loaded=new World(legacy);Check(loaded.Data.Resources.Length==4&&loaded.Data.Buildings[0].Level==1&&loaded.Data.Buildings[0].Era==0,"Ancienne sauvegarde sans stocks ni niveaux chargee avec valeurs initiales");}
  string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"economie-test-"+Guid.NewGuid().ToString("N")+".xml");try{SaveStore.Save(w,path);string info;World restored=SaveStore.Load(path,out info);Check(restored.Data.Buildings[0].Level==3&&restored.Data.Buildings[0].Era==1&&restored.Data.Resources[0]==w.Data.Resources[0],"Stocks niveaux et epoques persistent dans la sauvegarde");}finally{if(File.Exists(path))File.Delete(path);}
  w.Data.Resources[0]=double.NaN;bool rejected=false;try{World.Validate(w.Data);}catch(InvalidDataException){rejected=true;}Check(rejected,"Sauvegarde refuse les stocks invalides");
 }
}

