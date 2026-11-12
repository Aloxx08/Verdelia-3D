using System;
using System.Collections.Generic;
using System.Drawing;

namespace Verdelia {
 public enum AmbientKind { Villager, Deer, Goat, Dog, Rabbit, Duck }
 public class AmbientActor {
  public bool Working,ConstructionWalking;public int Id; public AmbientKind Kind; public float X,Y,DirectionX=1,DirectionY; public double Pause,Phase;
  internal float Speed;internal List<Point> Route=new List<Point>();internal int RouteIndex;
 }
 public class VillageMoment {
  public string Title,Description;public int Kind;public double Started,Duration=13;public Point Anchor;
 }
 // Presentation-only simulation. It reads the world, but never changes SaveData.
 public class AmbientLife {
  readonly World world;readonly Random random=new Random(16427);
  readonly bool[] land=new bool[Rules.MapSize*Rules.MapSize],roads=new bool[Rules.MapSize*Rules.MapSize];
  readonly List<Point> streets=new List<Point>(),clearings=new List<Point>();
  readonly bool[] occupied=new bool[Rules.MapSize*Rules.MapSize];readonly int[] routePrevious=new int[Rules.MapSize*Rules.MapSize],routeQueue=new int[Rules.MapSize*Rules.MapSize];
  readonly List<Point> nearbyTargets=new List<Point>();static readonly int[] PathDx={1,0,-1,0},PathDy={0,1,0,-1};
  readonly List<AmbientActor> actors=new List<AmbientActor>();
  readonly IList<AmbientActor> actorView;
  int knownBuildings=-1,knownAge=-1,nextId,momentCycle;double accumulator,nextMoment=3;
  public double Time {get;private set;}
  public VillageMoment Moment {get;private set;}
  public IList<AmbientActor> Actors {get {return actorView;}}
  public AmbientLife(World world) {this.world=world;actorView=actors.AsReadOnly();Sync();}
  public bool IsWalkable(int x,int y) {return x>=0&&x<Rules.MapSize&&y>=0&&y<Rules.MapSize&&land[x*Rules.MapSize+y];}
  public bool IsRoad(int x,int y) {return x>=0&&x<Rules.MapSize&&y>=0&&y<Rules.MapSize&&roads[x*Rules.MapSize+y];}
  static bool NaturalTree(int x,int y) {return Landscape.Forest(x,y);}
  public void Sync() {
   if(knownBuildings!=world.Data.Buildings.Count||knownAge!=world.Data.Age) {
    bool changedAge=knownAge!=world.Data.Age;
    knownBuildings=world.Data.Buildings.Count;knownAge=world.Data.Age;
    Array.Clear(roads,0,roads.Length);Array.Clear(occupied,0,occupied.Length);foreach(Building b in world.Data.Buildings)occupied[b.X*Rules.MapSize+b.Y]=true;streets.Clear();clearings.Clear();
    foreach(Building b in world.Data.Buildings)for(int d=-1;d<=1;d++) {
     int x=b.X+d,y=b.Y+1;if(x>=0&&x<Rules.MapSize&&y<Rules.MapSize&&!World.Water(x,y)&&!occupied[x*Rules.MapSize+y])roads[x*Rules.MapSize+y]=true;
    }
    for(int x=0;x<Rules.MapSize;x++)for(int y=0;y<Rules.MapSize;y++) {
     bool free=!World.Water(x,y)&&Landscape.Slope(x,y)<.65f&&!occupied[x*Rules.MapSize+y]&&(roads[x*Rules.MapSize+y]||!NaturalTree(x,y));land[x*Rules.MapSize+y]=free;
     if(free){if(roads[x*Rules.MapSize+y])streets.Add(new Point(x,y));else clearings.Add(new Point(x,y));}
    }
    if(changedAge){actors.RemoveAll(delegate(AmbientActor actor){return actor.Kind!=AmbientKind.Villager;});Moment=null;nextMoment=Time+3;}
    for(int i=actors.Count-1;i>=0;i--) {
     AmbientActor actor=actors[i];if(actor.Kind==AmbientKind.Duck)continue;
     if(!IsWalkable((int)actor.X,(int)actor.Y)) {
      List<Point> pool=actor.Kind==AmbientKind.Villager&&streets.Count>0?streets:clearings.Count>0?clearings:streets;
      if(pool.Count==0){actors.RemoveAt(i);continue;}
      Point nearest=pool[0];float best=float.MaxValue;foreach(Point p in pool){float dx=p.X+.5f-actor.X,dy=p.Y+.5f-actor.Y,score=dx*dx+dy*dy;if(score<best){best=score;nearest=p;}}
      actor.X=nearest.X+.5f;actor.Y=nearest.Y+.5f;
     }
     actor.Route.Clear();actor.RouteIndex=0;actor.Pause=.2+actor.Id%3*.2;
    }
   }
   int inhabitants=(int)Math.Min(32,Math.Min(Math.Floor(world.Data.Population),Math.Ceiling(Math.Sqrt(world.Data.Population)*2)));
   int current=0;foreach(AmbientActor actor in actors)if(actor.Kind==AmbientKind.Villager)current++;
   for(int i=current;i<inhabitants;i++)Spawn(AmbientKind.Villager,i);
   if(actors.Count==0&&streets.Count+clearings.Count==0)return;
   int animals=0;foreach(AmbientActor actor in actors)if(actor.Kind!=AmbientKind.Villager)animals++;
   if(animals==0&&clearings.Count>0) {
    for(int i=0;i<4;i++) {
     AmbientKind kind=knownAge==0?(i%2==0?AmbientKind.Deer:AmbientKind.Rabbit):knownAge<6?(i%2==0?AmbientKind.Goat:i==1?AmbientKind.Dog:AmbientKind.Rabbit):(i<2?AmbientKind.Dog:AmbientKind.Rabbit);
     Spawn(kind,i);
    }
    for(int i=0;i<2;i++){AmbientActor duck=NewActor(AmbientKind.Duck);duck.X=20.25f+i*.48f;duck.Y=9.5f+i*1.7f;actors.Add(duck);}
   }
  }
  AmbientActor NewActor(AmbientKind kind) {AmbientActor a=new AmbientActor();a.Id=nextId++;a.Kind=kind;a.Phase=random.NextDouble()*6.28;a.Speed=kind==AmbientKind.Villager?.32f+(.11f*(a.Id%3)):kind==AmbientKind.Rabbit?.8f:kind==AmbientKind.Dog?.6f:.24f;a.Pause=random.NextDouble()*2;return a;}
  void Spawn(AmbientKind kind,int index) {
   List<Point> pool=kind==AmbientKind.Villager&&streets.Count>0?streets:clearings.Count>0?clearings:streets;if(pool.Count==0)return;
   Point target;
   if(kind==AmbientKind.Villager)target=pool[index%pool.Count];
   else {target=pool[random.Next(pool.Count)];double best=double.MaxValue;for(int i=0;i<pool.Count;i++){Point p=pool[i];double distance=(p.X-11)*(p.X-11)+(p.Y-11)*(p.Y-11);double desired=kind==AmbientKind.Deer?20:kind==AmbientKind.Goat?8:13;double score=Math.Abs(distance-desired)+(i+index*7)%11*.2;if(score<best&&!roads[p.X*Rules.MapSize+p.Y]){best=score;target=p;}}}
   AmbientActor a=NewActor(kind);a.X=target.X+.36f+(float)random.NextDouble()*.28f;a.Y=target.Y+.36f+(float)random.NextDouble()*.28f;actors.Add(a);
  }
  public void Tick(double seconds) {
   if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<=0)return;
   Sync();accumulator+=Math.Min(2,seconds);
   const double step=1.0/60;while(accumulator>=step-1e-9){Step(step);accumulator-=step;}
  }
  void Step(double dt) {
   Time+=dt;if(Moment!=null&&Time-Moment.Started>Moment.Duration)Moment=null;
   if(Time>=nextMoment){BeginMoment();nextMoment=Time+32+random.Next(14);}
   foreach(AmbientActor actor in actors) {
    actor.Phase+=dt*7;
    if(actor.Kind==AmbientKind.Duck){actor.DirectionY=(float)Math.Cos(Time*.15+actor.Id);actor.DirectionX=.1f*(float)Math.Cos(Time*.19+actor.Id);actor.X=20.1f+actor.Id%2*.6f+.13f*(float)Math.Sin(Time*.19+actor.Id);actor.Y=10+actor.Id%2*2+1.7f*(float)Math.Sin(Time*.15+actor.Id);continue;}
    if(actor.Pause>0){actor.Pause-=dt;continue;}
    if(actor.RouteIndex>=actor.Route.Count){ChooseRoute(actor);continue;}
    Point waypoint=actor.Route[actor.RouteIndex];
    if(!IsWalkable(waypoint.X,waypoint.Y)){actor.Route.Clear();actor.Pause=.5;continue;}
    float dx=waypoint.X+.5f-actor.X,dy=waypoint.Y+.5f-actor.Y,distance=(float)Math.Sqrt(dx*dx+dy*dy),step=actor.Speed*(float)dt;
    if(distance<=step){actor.X=waypoint.X+.5f;actor.Y=waypoint.Y+.5f;actor.RouteIndex++;if(actor.RouteIndex>=actor.Route.Count)actor.Pause=actor.Kind==AmbientKind.Villager?1+random.NextDouble()*3:2+random.NextDouble()*4;}
    else {actor.DirectionX=dx/distance;actor.DirectionY=dy/distance;actor.X+=actor.DirectionX*step;actor.Y+=actor.DirectionY*step;}
   }
  }
  void ChooseRoute(AmbientActor actor) {
   List<Point> pool=actor.Kind==AmbientKind.Villager&&streets.Count>1?streets:clearings;if(pool.Count==0){actor.Pause=2;return;}
   nearbyTargets.Clear();if(actor.Kind==AmbientKind.Villager&&Moment!=null&&Moment.Kind<2&&actor.Id%3!=2)foreach(Point p in pool){int dx=p.X-Moment.Anchor.X,dy=p.Y-Moment.Anchor.Y;if(dx*dx+dy*dy<=9)nearbyTargets.Add(p);}
   for(int attempt=0;attempt<6;attempt++) {
    Point target=pool[random.Next(pool.Count)];
    if(actor.Kind==AmbientKind.Villager&&Moment!=null&&Moment.Kind<2&&actor.Id%3!=2) {
     if(nearbyTargets.Count>0)target=nearbyTargets[(actor.Id+attempt+random.Next(nearbyTargets.Count))%nearbyTargets.Count];
    }
    if(actor.Kind!=AmbientKind.Villager){float dx=target.X-actor.X,dy=target.Y-actor.Y;if(dx*dx+dy*dy>36)continue;}
    List<Point> path=FindPath(new Point((int)actor.X,(int)actor.Y),target);
    if(path.Count>0){actor.Route=path;actor.RouteIndex=0;return;}
   }
   actor.Route.Clear();actor.RouteIndex=0;actor.Pause=1+random.NextDouble()*2;
  }
  public List<Point> FindPath(Point start,Point end) {
   List<Point> result=new List<Point>();if(!IsWalkable(start.X,start.Y)||!IsWalkable(end.X,end.Y))return result;
   int from=start.X*Rules.MapSize+start.Y,to=end.X*Rules.MapSize+end.Y;if(from==to)return result;
   int[] previous=routePrevious,queue=routeQueue;for(int i=0;i<Rules.MapSize*Rules.MapSize;i++)previous[i]=-2;
   int head=0,tail=0;queue[tail++]=from;previous[from]=-1;int[] dx=PathDx,dy=PathDy;
   while(head<tail&&previous[to]==-2) {
    int cell=queue[head++],x=cell/Rules.MapSize,y=cell%Rules.MapSize;
    for(int preference=0;preference<2;preference++)for(int d=0;d<4;d++){int xx=x+dx[d],yy=y+dy[d];if(!IsWalkable(xx,yy))continue;int next=xx*Rules.MapSize+yy;if(previous[next]!=-2||(roads[next]?0:1)!=preference)continue;previous[next]=cell;queue[tail++]=next;}
   }
   if(previous[to]==-2)return result;for(int cell=to;cell!=from;cell=previous[cell])result.Add(new Point(cell/Rules.MapSize,cell%Rules.MapSize));result.Reverse();return result;
  }
  void BeginMoment() {
   Building anchor=world.Data.Buildings.Find(delegate(Building b){return b.Kind==(momentCycle%3==1?1:momentCycle%3==2?3:5);});
   int kind=momentCycle++%3;
   if(anchor==null&&kind<2)anchor=world.Data.Buildings.Find(delegate(Building b){return b.Kind==0;});
   VillageMoment moment=new VillageMoment();moment.Kind=kind;moment.Started=Time;moment.Anchor=anchor==null?new Point(11,11):new Point(anchor.X,anchor.Y);
   if(kind==0){moment.Title=knownAge==0?"Autour du foyer":"Une pause au village";moment.Description=knownAge==0?"Les habitants se retrouvent près du feu.":"Quelques voisins prennent le temps d'échanger.";}
   else if(kind==1&&anchor!=null&&anchor.Kind==1){moment.Title="Le marché s'anime";moment.Description="Des habitants viennent discuter et faire leurs échanges.";}
   else if(kind==1){moment.Title="Visite entre voisins";moment.Description="Un petit rassemblement se forme dans le quartier.";}
   else {moment.Title="Un vol au-dessus de la vallée";moment.Description="Des oiseaux traversent le ciel du village.";}
   Moment=moment;
   foreach(AmbientActor a in actors)if(a.Kind==AmbientKind.Villager&&kind<2){a.Route.Clear();a.RouteIndex=0;a.Pause=.1+a.Id%3*.3;}
  }
 }
}
