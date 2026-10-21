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
 static void BuildingDetailsChecks(){
  World world=Demo(4,12);world.Data.Buildings.Add(new Building(7,8,9){Era=4});world.Data.Buildings.Add(new Building(8,11,9){Era=4});world.Data.Buildings.Add(new Building(9,14,9){Era=4});
  double revenue=0,power=0,science=0;double[] output=new double[4];Economy economy=world.Calculate();double money=world.Data.Money,food=world.Data.Resources[2];int count=world.Data.Buildings.Count;
  foreach(Building b in world.Data.Buildings){BuildingEffects f=world.Describe(b);revenue+=f.Revenue;power+=f.Power;science+=f.Science;for(int i=0;i<4;i++)output[i]+=f.Output[i];}
  Check(Math.Abs(revenue/60-economy.Revenue)<.00001&&Math.Abs(power-economy.Power)<.00001,"Chiffres des fiches coherents avec les revenus et l'energie de la ville");
  bool matches=true;for(int i=0;i<4;i++)if(Math.Abs(output[i]/60-economy.Production[i]-(i==2?economy.FoodNeed:0))>.00001)matches=false;Check(matches,"Productions et intrants des fiches correspondent aux variations reelles des stocks");
  double passive=(.06+world.Data.Population*.003)*(.3+.7*economy.Coverage)*(1+world.Data.Age*.15);Check(Math.Abs(science/60+passive-economy.Science)<.00001,"Savoir des batiments distingue de la recherche passive");
  Check(world.Data.Money==money&&world.Data.Resources[2]==food&&world.Data.Buildings.Count==count,"Lire les details ne depense rien et ne construit rien");
  world.Data.Resources[0]=0;BuildingEffects stopped=world.Describe(new Building(2,7,7){Era=4});Check(stopped.Output[3]==0&&stopped.Potential>0,"Fiche atelier distingue fabrication arretee et potentiel");
 }
 static void BuildingCardPreviews(){
  using(PrototypeWindow game=new PrototypeWindow(Demo(4,12),true)){game.CreateControl();game.InitializeRenderer();game.ClientSize=new Size(1120,740);game.Tab=2;game.ShowBuildingDetails(2,null);FullPreview(game,"apercu-3d-fiche-atelier.png");HudPane card=null,side=null;foreach(Control c in game.Controls){if(c is HudPane&&c.Name=="BuildingDetails")card=(HudPane)c;if(c is HudPane&&c.Name=="Commands")side=(HudPane)c;}CheckHud(card,"Fiche detaillee en petite fenetre");CheckHud(side,"Boutons information du catalogue");
   typeof(HudPane).GetMethod("OnMouseWheel",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(card,new object[]{new MouseEventArgs(MouseButtons.None,0,100,100,-1440)});FullPreview(game,"apercu-3d-fiche-atelier-suite.png");CheckHud(card,"Fiche detaillee apres defilement");
   game.ShowBuildingDetails(0,game.World.Data.Buildings[0]);FullPreview(game,"apercu-3d-fiche-logement.png");CheckHud(card,"Fiche du logement existant");
   game.ShowBuildingDetails(7,null);FullPreview(game,"apercu-3d-fiche-bucheron.png");
  }
 }
}


