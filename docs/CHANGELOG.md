# Historique de Verdélia 3D

La numérotation est mise en place le 21 octobre 2026. Les étapes antérieures
sont reconstituées à partir des demandes et de la référence figée du projet.
Elles n'ont pas été publiées sur GitHub à leur réalisation. Aucun ancien code
source n'est recréé et aucun tag ne prétend donner accès à ces anciens états.

## 0.8.0-alpha.1 — Verdélia Unity · Atlas

Première livraison Windows sous Unity, avec le HUD Atlas, les portraits des 14 familles de bâtiments sur huit époques et les porteurs articulés. Le catalogue, la navigation sur la mini-carte et le placement des bâtiments ont été vérifiés en jeu. [Notes et installation](releases/0.8.0-alpha.1.md).

## 0.7.0 — Logistique, proximité et chemins

- Stocks locaux, entrepôts et transport individuel des marchandises.
- Marchés, savoir et nature avec couverture locale.
- Chemins à 1 pièce par parcelle, porteurs 50 % plus rapides.
- Compilation et 324 contrôles réussis.
- [Notes et téléchargement](releases/0.7.0.md).

## 0.6.1 — Tous les prérequis visibles

- Quantités actuelles / requises et indicateurs atteint / manquant dans Évolution.
- Conditions de jeu inchangées ; compilation et 220 contrôles réussis.
- [Notes et téléchargement](releases/0.6.1.md).

## 0.6.0 — Chantiers et villageois constructeurs

- Construction en 20 secondes, 30 pour le bâtiment principal.
- Villageois animés, échafaudages, progression et activation à la livraison.
- Avancement sauvegardé ; 220 contrôles réussis.
- [Notes et téléchargement](releases/0.6.0.md).

## 0.5.1 — Réduction du freeze à la construction

- Terrain et eau conservés ; décor et bâtiments actualisés par régions.
- Temps médian mesuré : 881,99 vers 18,46 ms sur cinq poses, hors sauvegarde.
- Graphismes, règles et sauvegardes conservés ; 190 contrôles réussis.
- [Notes et téléchargement](releases/0.5.1.md).

## 0.5.0 — Interface et icônes

- Commandes à gauche et contexte avant la mini-carte ; catalogue en boutons carrés.
- Treize portraits distincts, plus nets, fonds colorés et symboles de métier.
- Habillage pierre, bois et bronze ; sélection, verrouillage et ressources mieux signalés.
- Compilation et 180 contrôles réussis ; règles et sauvegardes conservées.
- [Notes et téléchargement](releases/0.5.0.md).

## 0.4.0 — Fondation obligatoire et bâtiment principal

- Placement gratuit et immédiat du bâtiment principal avant le début de la simulation.
- Bâtiment unique, huit apparences originales et évolution automatique à chaque âge.
- Sauvegarde de la fondation, avant et après le placement ; anciennes parties préservées.
- Habitat, foyer, ressources initiales et économie existante conservés.
- Compilation réussie et 174 contrôles validés ; aperçus vérifiés.
- [Notes et téléchargement](releases/0.4.0.md).

## 0.3.0 — Interface de stratégie

- Barre de ressources compacte et illustrée, indicateurs et besoins visibles en haut.
- Suppression de la colonne latérale au profit d'un bandeau de commandes inférieur.
- Mini-carte en bas à droite avec l'emprise de la caméra.
- Grille de construction illustrée par les modèles de Verdélia, avec portraits en cache.
- Gestion du bâtiment sélectionné dans le bandeau ; fiche complète accessible via Détails ou i.
- Recherche, récoltes, amélioration et commerce adaptés à la nouvelle disposition.
- Habillage original en pierre, bois et bronze, inspiré des repères des jeux de stratégie historiques.
- 129 contrôles réussis, dont des clics simulés et les quatre onglets vérifiés
  en 1120 × 740, 1500 × 940 et 1920 × 1080.
- Mécaniques, coûts, modèles 3D et sauvegardes inchangés.

## 0.2.2 — Modèles et matériaux plus détaillés

- Tuiles et ardoises en relief, chaume en faisceaux et couvertures coniques par rangées.
- Fenêtres sur quatre façades, encadrements épais, appuis, volets en planches,
  portes à l'échelle des habitants, marches, chevrons et gouttières selon l'époque.
- Moulin avec corps effilé et détails de couverture.
- Habitants : silhouette et tête profilées, épaules moins sphériques, visage,
  doigts et détails vestimentaires réservés aux vues proches.
- Arbres : fourches ramifiées, couronnes irrégulières séparées et conifères en rameaux.
- Palette plus sobre, microrelief de pierre, enduit, bois et brique ; vitres
  historiques plus sombres et réaction douce de la végétation à contre-jour.
- Modèles répartis dans des fichiers dédiés à l'architecture, aux habitants,
  à la végétation et aux surfaces.
- Compilation réussie, 101 contrôles validés, dont 288 variantes de bâtiments.
- Les règles, sauvegardes, commandes et interfaces ne changent pas. Le rendu
  reste procédural et stylisé, sans textures photographiques ni assets externes.

## 0.2.1 — Organisation du projet et simplification du code

- Sources classées par responsabilité : simulation, rendu, interface et plateforme.
- Fenêtre principale séparée entre démarrage, rendu et interactions.
- Tests classés par thème ; captures et rapports générés isolés dans artifacts.
- Documentation regroupée dans docs avec un guide, un index et le plan du code.
- Icône et manifeste réunis dans assets.
- Options et découverte des sources centralisées dans build/Common.rsp.
- Suppression de quatre tableaux temporaires par bâtiment lors de la sélection.
- 98 contrôles réussis : les 92 existants et six cas de sélection supplémentaires.
- Règles du jeu, modèles, paramètres et sauvegardes inchangés. Référence verrouillée préservée.

## 0.2.0 — Gestion, territoire et commerce fluvial

État actuel archivable, regroupant les étapes suivantes dans leur ordre de réalisation :

1. **Économie et progression** : stocks de bois, pierre, nourriture et outils ;
   bûcherons, carrières, fermes et ateliers ; besoins des habitants ; conditions
   de passage d'époque ; améliorations et modernisations manuelles des bâtiments.
2. **Modèles 3D** : formes lissées, bâtiments plus détaillés selon les époques,
   habitants articulés et vêtus, végétation et animaux retravaillés, matériaux
   procéduraux. Le rendu reste stylisé.
3. **Informations des bâtiments** : fiches avec rôle, production, consommation,
   emplois, énergie, coûts, conditions et effets des améliorations.
4. **Territoire** : carte de 64 × 64 parcelles, collines, hauteurs rocheuses,
   rivière et lac, fondations, déplacements suivant le terrain, mini-carte
   cliquable et vue générale.
5. **Commerce fluvial** : ports, pêche, convois périodiques, offres d'achat et de
   vente limitées, lots de 1/5/10, bateaux et bâtiments évoluant avec les époques.
   Les escales, prix et cargaisons restantes sont sauvegardés.
6. **Protection du projet** : référence documentaire figée et consignes de
   lecture et d'autorisation préalable avant toute modification du jeu.

Validation antérieure à la mise en version : 92 contrôles automatisés réussis,
incluant les 288 variantes de bâtiments. Aucun nouveau test du jeu n'est
exécuté pour cette préparation documentaire et Git.

## 0.1.1 — Icônes des bâtiments (étape historique)

- Remplacement des cubes génériques du panneau de construction par des
  pictogrammes propres aux catégories de bâtiments.
- Ancien état non archivé : aucune distribution téléchargeable correspondante.

## 0.1.0 — Premier prototype 3D (étape historique)

- Application desktop Windows avec rendu OpenGL et caméra 3D.
- Construction, simulation de ville, recherches et progression historique.
- Sauvegarde locale indépendante de la version 2,5D.
- Ancien état non archivé : aucune distribution téléchargeable correspondante.

## Versions suivantes

Après chaque mise à jour autorisée : ajouter une entrée précise, conserver les
versions précédentes et créer un tag correspondant au code réellement livré.
Utiliser par exemple `0.2.1` pour une correction et `0.3.0` pour un nouvel
ensemble de fonctionnalités. Ces exemples ne sont pas une feuille de route.



