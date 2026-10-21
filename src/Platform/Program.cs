using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Verdelia;

namespace Verdelia3D {
 public static class Program {
  [STAThread]public static void Main(string[] args){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);bool created;using(System.Threading.Mutex mutex=new System.Threading.Mutex(true,"Verdelia3DPrototypeV1",out created)){if(!created){MessageBox.Show("Le prototype Verdélia 3D est déjà ouvert.");return;}try{string message;World world=SaveStore.Load(SaveStore.DefaultPath,out message);if(message!=null)MessageBox.Show(message,"Sauvegarde 3D");using(PrototypeWindow game=new PrototypeWindow(world,false))Application.Run(game);}catch(Exception ex){MessageBox.Show(ex.Message,"Verdélia 3D",MessageBoxButtons.OK,MessageBoxIcon.Error);}}}
 }
}

