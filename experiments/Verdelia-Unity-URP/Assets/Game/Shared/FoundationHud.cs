using System.Drawing;
using Verdelia;

namespace Verdelia3D {
 public partial class PrototypeWindow {
  void DrawFoundationCommands(Graphics g) {
   Title(g,"FONDER VOTRE COMMUNAUTÉ",new RectangleF(18,12,sidebar.Width-175,27),19,Gold);
   Button(g,sidebar,"Sauvegarder",new RectangleF(sidebar.Width-130,12,112,28),delegate{Save();InvalidateHud();},false);
   using(var paper=new SolidBrush(Paper))g.FillRectangle(paper,18,58,112,112);
   DrawPortrait(g,Rules.MainBuilding,0,1,new RectangleF(18,58,112,112));
   float x=150,width=sidebar.Width-170;
   if(World.FoundationSite!=null){DrawConstructionProgress(g,World.FoundationSite,new RectangleF(x,55,width,140));return;}
   Title(g,"Place le bâtiment principal",new RectangleF(x,55,width,27),19,Ink);
   Wrap(g,"Choisis une parcelle libre sur un terrain peu pentu, puis clique pour construire. La partie commencera à la fin du chantier.",new RectangleF(x,91,width,43),13,Ink);
   FitText(g,"Gratuit · Chantier de 30 secondes · Ressources initiales conservées",new RectangleF(x,140,width,20),12,Gold,true);
   string error=HoverX>=0?World.CanBuild(Rules.MainBuilding,HoverX,HoverY):null;
   FitText(g,error??(HoverX>=0?"Emplacement valide — clique pour fonder la communauté":"Déplace la souris sur la carte pour choisir l'emplacement"),new RectangleF(x,172,width,20),12,error==null?Green:Gold,false);
   FitText(g,"Simulation en attente · Le bâtiment suivra automatiquement les huit âges",new RectangleF(18,199,sidebar.Width-36,16),10.5f,Muted,false);
  }

  void DrawMainBuildingCommands(Graphics g) {
   RectangleF area=CommandArea;
   Title(g,"Bâtiment principal",new RectangleF(area.X,area.Y,area.Width,25),18,Gold);
   Wrap(g,"Le cœur de votre communauté évolue automatiquement à chaque passage d'âge.",new RectangleF(area.X,area.Y+36,area.Width,42),13,Ink);
   Wrap(g,"Construction unique et gratuite. Aucun entretien, aucune production et aucun bonus économique supplémentaire.",new RectangleF(area.X,area.Y+88,area.Width,48),12,Muted);
  }

  void DrawMainBuildingCard(Graphics g) {
   Title(g,"Bâtiment principal",new RectangleF(20,16,buildingCard.Width-40,28),19,Gold);
   int era=World.Data.Age;
   DrawPortrait(g,Rules.MainBuilding,era,1,new RectangleF(20,59,90,90));
   Wrap(g,Rules.Ages[era].Name,new RectangleF(124,76,buildingCard.Width-144,60),16,Ink);
   Wrap(g,BuildingRoles[Rules.MainBuilding]+"\n\nIl se place une seule fois, avant le début d'une nouvelle partie. Aucun niveau manuel ni entretien.",new RectangleF(20,166,buildingCard.Width-40,buildingCard.Height-220),13,Ink);
   Button(g,buildingCard,"Fermer les détails",new RectangleF(18,buildingCard.Height-38,buildingCard.Width-36,27),delegate{CloseBuildingDetails();Scene.Focus();},false);
  }
 }
}
