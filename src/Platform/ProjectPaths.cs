using System;
using System.IO;

namespace Verdelia3D {
 internal static class ProjectPaths {
  public static readonly string Root = FindRoot();

  static string FindRoot() {
   DirectoryInfo folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
   while (folder != null) {
    if (File.Exists(Path.Combine(folder.FullName, "assets", "Verdelia.ico")))
     return folder.FullName;
    folder = folder.Parent;
   }
   return AppDomain.CurrentDomain.BaseDirectory;
  }

  public static string Asset(string name) {
   return Path.Combine(Root, "assets", name);
  }

  public static string Log(string name) {
   string folder = Path.Combine(Root, "artifacts", "logs");
   Directory.CreateDirectory(folder);
   return Path.Combine(folder, name);
  }
 }
}
