using System;
using System.IO;
using System.Xml.Serialization;
using Verdelia;

public static class UnitySaveImport {
 public static World Copy(string source,string destination) {
  if(string.Equals(Path.GetFullPath(source),Path.GetFullPath(destination),StringComparison.OrdinalIgnoreCase))throw new IOException("L'import doit conserver le fichier original.");
  if(File.Exists(destination))throw new IOException("Une partie Unity existe déjà. Elle a été conservée.");
  World world;
  using(var file=File.OpenRead(source))world=new World((SaveData)new XmlSerializer(typeof(SaveData)).Deserialize(file));
  SaveStore.Save(world,destination);return world;
 }
}
