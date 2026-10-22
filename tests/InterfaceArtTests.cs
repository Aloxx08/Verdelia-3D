using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using Verdelia;
using Verdelia3D;

public static partial class PrototypeTests {
 static void InterfaceArtChecks() {
  MethodInfo portrait=typeof(PrototypeWindow).GetMethod("CreatePortrait",BindingFlags.Static|BindingFlags.NonPublic);
  HashSet<long> hashes=new HashSet<long>();
  using(Bitmap sheet=new Bitmap(1040,400))using(Graphics g=Graphics.FromImage(sheet))using(Font font=new Font("Segoe UI",12)) {
   g.Clear(Color.FromArgb(25,29,31));
   for(int kind=0;kind<13;kind++)using(Bitmap icon=(Bitmap)portrait.Invoke(null,new object[]{kind,4,1})) {
    hashes.Add(ImageHash(icon));int x=kind%7*148+12,y=kind/7*195+12;
    g.DrawImage(icon,new Rectangle(x,y,124,124));g.DrawString(Rules.Types[kind].Name,font,Brushes.Wheat,new RectangleF(x,y+132,138,45));
   }
   sheet.Save("interface-icones-13-categories.png",System.Drawing.Imaging.ImageFormat.Png);
  }
  Check(hashes.Count==13,"Interface : treize portraits distincts avec sceaux de métier");
  using(PrototypeWindow game=new PrototypeWindow(Demo(0,2),true)) {
   game.CreateControl();game.ClientSize=new Size(1120,740);HudPane commands=Pane(game,"Commands");
   PaintPane(commands);HudButton locked=Command(commands,Rules.Name(0,6));string before=StateXml(game.World);ClickCommand(commands,locked);
   Check(locked.Action==null&&StateXml(game.World)==before&&locked.Hint.Contains("Débloqué"),"Interface : icône verrouillée et époque de déblocage sans achat");
   game.World.Data.Resources=new double[4];game.World.Data.Money=0;PaintPane(commands);HudButton home=Command(commands,Rules.Name(0,0));
   Check(home.Action!=null&&home.Hint.Contains("Ressources insuffisantes"),"Interface : manque de ressources signalé, consultation conservée");
   ClickCommand(commands,home);PaintPane(commands);HudButton detail=Command(commands,"Détails");
   Check(detail.Rect.Left>home.Rect.Right,"Interface : commandes à gauche et détails au centre");
   CheckHud(commands,"Interface : placement et icônes compactes");
   ClickCommand(commands,detail);Check(game.Selected==-1,"Interface : zone cliquable des détails suit le panneau déplacé");
  }
 }
}
