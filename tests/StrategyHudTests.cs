using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static HudPane Pane(PrototypeWindow game,string name){return (HudPane)game.Controls[name];}
 static void PaintPane(HudPane pane){using(Bitmap bitmap=new Bitmap(pane.Width,pane.Height))using(Graphics graphics=Graphics.FromImage(bitmap)){graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;pane.Buttons.Clear();pane.Draw(graphics);}}
 static HudButton Command(HudPane pane,string prefix){foreach(HudButton button in pane.Buttons)if(button.Label!=null&&button.Label.StartsWith(prefix,StringComparison.Ordinal))return button;throw new Exception("Commande introuvable : "+prefix);}
 static void ClickCommand(HudPane pane,HudButton button){typeof(HudPane).GetMethod("OnMouseDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pane,new object[]{new MouseEventArgs(MouseButtons.Left,1,(int)(button.Rect.X+button.Rect.Width*.5f),(int)(button.Rect.Y+button.Rect.Height*.5f),0)});}

 static void StrategyHudChecks() { InterfaceArtChecks();
  using(PrototypeWindow game=new PrototypeWindow(Demo(4,12),true)) {
   game.CreateControl();game.InitializeRenderer();HudPane commands=Pane(game,"Commands"),header=Pane(game,"Resources"),map=Pane(game,"MiniMap");
   double money=game.World.Data.Money;int buildings=game.World.Data.Buildings.Count;
   foreach(Size size in new Size[]{new Size(1120,740),new Size(1500,940),new Size(1920,1080)}) {
    game.ClientSize=size;
    Check(game.Scene.Width==size.Width&&header.Bottom<=game.Scene.Top&&commands.Top>=game.Scene.Bottom&&map.Top>=game.Scene.Bottom&&map.Right<=size.Width,"Interface strategie : carte et bandeaux separes en "+size.Width+" x "+size.Height);
    for(int tab=0;tab<4;tab++){game.Tab=tab;PaintPane(commands);CheckHud(commands,"Commandes onglet "+tab+" en "+size.Width);}
   }
   Check(game.World.Data.Money==money&&game.World.Data.Buildings.Count==buildings,"Consulter les quatre onglets et redimensionner ne depense rien");
   game.ClientSize=new Size(1120,740);game.Tab=0;PaintPane(commands);
   ClickCommand(commands,Command(commands,Rules.Name(4,0)));PaintPane(commands);
   Check(game.Selected==0&&game.World.Data.Buildings.Count==buildings&&game.World.Data.Money==money,"Choisir un portrait lance le placement sans construire ni depenser");
   ClickCommand(commands,Command(commands,"Détails"));HudPane details=Pane(game,"BuildingDetails");PaintPane(details);
   Check(game.Selected==-1&&details.Buttons.Count>0&&game.World.Data.Money==money,"La fiche complete interrompt le placement sans achat");
   ClickCommand(details,Command(details,"Choisir un emplacement"));PaintPane(commands);
   Check(game.Selected==0,"La fiche permet de reprendre le placement");
   ClickCommand(commands,Command(commands,"Annuler"));
   Check(game.Selected==-1&&game.World.Data.Buildings.Count==buildings,"Annuler une construction preserve la ville");
   game.Tab=2;PaintPane(commands);double wood=game.World.Data.Resources[0];
   ClickCommand(commands,Command(commands,"Récolter +3"));
   Check(game.World.Data.Resources[0]==wood+3,"La grille de production conserve la recolte manuelle");
   PaintPane(commands);double before=game.World.Data.Money,gain=game.World.ClickValue;
   ClickCommand(commands,Command(commands,"Mobiliser"));
   Check(game.World.Data.Money==before+gain,"Le bouton de mobilisation conserve son gain exact");
   game.Tab=0;game.World.Data.Resources[3]=0;game.Inspected=game.World.Data.Buildings[0];PaintPane(commands);
   Check(Command(commands,"Améliorer au niveau").Action==null,"Les besoins manquants desactivent l'amelioration dans le bandeau");
   game.Inspected=null;game.Tab=0;game.ClientSize=new Size(1500,940);game.Camera.Distance=12;game.Camera.X=11.5f;game.Camera.Y=10.5f;
   FullPreview(game,"apercu-interface-strategie.png");
   game.Inspected=game.World.Data.Buildings[0];FullPreview(game,"apercu-interface-selection.png");
   game.Inspected=null;game.Tab=1;game.ClientSize=new Size(1120,740);FullPreview(game,"apercu-interface-recherche-compacte.png");
  }
  using(PrototypeWindow game=new PrototypeWindow(RiverWorld(4),true)) {
   game.CreateControl();game.InitializeRenderer();Advance(game.World,61);game.Tab=3;HudPane commands=Pane(game,"Commands");PaintPane(commands);
   double wood=game.World.Data.Resources[0],money=game.World.Data.Money;int stock=game.World.Data.Convoy.Stock[0],price=game.World.Data.Convoy.BuyPrice[0];
   ClickCommand(commands,Command(commands,"Acheter 5"));PaintPane(commands);
   Check(game.World.Data.Resources[0]==wood+5&&game.World.Data.Money==money-price*5&&game.World.Data.Convoy.Stock[0]==stock-5,"Le commerce depuis le bandeau applique le lot et son prix exacts");
   double food=game.World.Data.Resources[2];money=game.World.Data.Money;ClickCommand(commands,Command(commands,"×10"));
   Check(game.TradeQuantity==10&&game.World.Data.Money==money&&game.World.Data.Resources[2]==food,"Changer la taille du lot n'effectue aucune transaction");
   game.World.Data.Money=0;PaintPane(commands);HudButton disabled=Command(commands,"Acheter 10");wood=game.World.Data.Resources[0];
   ClickCommand(commands,disabled);
   Check(disabled.Action==null&&game.World.Data.Resources[0]==wood,"Un achat desactive reste sans effet au clic");
   ClickCommand(commands,Command(commands,"Voir le convoi"));
   Check(Math.Abs(game.Camera.X-game.World.ConvoyX)<.001f&&game.Camera.Distance==13,"Le suivi du convoi reste accessible depuis le bandeau");
   game.World.Data.Money=100000;game.ClientSize=new Size(1120,740);PaintPane(commands);CheckHud(commands,"Commerce horizontal en petite fenetre");FullPreview(game,"apercu-interface-commerce.png");
  }
 }
}
