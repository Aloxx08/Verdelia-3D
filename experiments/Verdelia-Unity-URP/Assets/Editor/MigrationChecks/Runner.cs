using System;
using System.IO;
using Verdelia;
using Verdelia3D;
public static partial class PrototypeTests {
 static int checks;
 static string TestRoot=Path.GetFullPath("Validation/Simulation");
 static StreamWriter report;
 static void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;report.WriteLine("OK : "+label);report.Flush();}
 static World LegacyWorld(){var w=new World();w.Data.FoundingState=0;return w;}
 static void Advance(World w,double seconds){while(seconds>.00001){double step=Math.Min(2,seconds);w.Tick(step);seconds-=step;}}
 static World Demo(int age,int buildings){World w=LegacyWorld();w.Data.Age=age;w.Data.Money=50000;w.Data.Knowledge=2000;for(int i=0;i<age*2;i++)w.Data.Research[i]=true;w.Data.Buildings.Clear();int[] xs={7,10,13,16},ys={7,10,13,16};for(int i=0;i<buildings;i++){int x=buildings<=16?xs[i%4]:3+i%15,y=buildings<=16?ys[i/4]:3+i/15;if(x>=19||y>=23)continue;w.Data.Buildings.Add(new Building(age<2?i%6:i%7,x,y));}w.Data.Population=Math.Min(100,w.Calculate().Capacity);return w;}
 public static void Run(){checks=0;Directory.CreateDirectory(TestRoot);using(report=new StreamWriter(Path.Combine(TestRoot,"checks.txt"))){MeshBufferChecks();RoadChecks();NatureChecks();KnowledgeChecks();MarketChecks();LogisticsChecks();ConstructionChecks();FoundationChecks();RayPickingChecks();RiverChecks();LandscapeChecks();BuildingDetailsChecks();ModelChecks();EconomyChecks();UnityInterfaceChecks();ActorBufferChecks();ResidentCacheChecks();TerrainTextureChecks();ShelterChecks();CitySurfaceChecks();PlayerExperienceChecks();report.WriteLine("TOTAL="+checks);}}
}





