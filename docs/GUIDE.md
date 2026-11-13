# Verdélia 3D — prototype indépendant

## Jouer à Atlas

[Téléchargez l’archive Windows](https://github.com/Aloxx08/Verdelia-3D/releases/download/v0.8.0-alpha.1/Verdelia-Atlas-v0.8.0-alpha.1-Windows-x64.zip), extrayez-la et lancez **Verdelia-Unity.exe**. Choisissez **Nouvelle partie** puis placez le bâtiment principal. Dans **Bâtiments**, parcourez les portraits avec les flèches, cliquez sur **Construire**, puis sur une parcelle libre. **Échap** annule le placement. Cliquez sur la mini-carte pour déplacer la caméra.

## Guide du prototype d’origine

Les chemins ci-dessous sont relatifs à la racine du projet. Voir le [centre de documentation](README.md) pour le plan des dossiers. Les aperçus cités sont dans apercus, les nouvelles captures de test dans artifacts/test-results à la racine.

Créé le **20 octobre 2026**, à la demande du propriétaire : réaliser une version
séparée en vraie 3D, avec une caméra de jeu de gestion dans l'esprit d'Anno,
sans modifier la version 2,5D existante.

## Lancer le prototype

Double-cliquer sur **Jouer-3D.cmd**, dans ce dossier. Il compile les sources
locales puis ouvre **Verdelia3D.exe**. L'exécutable déjà compilé peut aussi être
lancé directement. Fermer uniquement le prototype 3D avant de le recompiler.
La version actuelle de Verdélia peut rester dans son dossier et utilise son
propre lanceur.

Windows 10/11 **64 bits**, .NET Framework 4.x et un pilote graphique matériel
OpenGL 3.0 ou supérieur avec contexte de compatibilité sont nécessaires.
La version testée utilise la RTX 4070 Ti SUPER et OpenGL 4.6. Aucun paquet,
compte, service réseau ou installation de moteur externe n'est nécessaire.
Les modèles sont procéduraux et originaux ; aucun fichier d'Anno n'est utilisé.
Les erreurs de compilation sont dans `artifacts/logs/compilation-3d.log`.

## Interface de stratégie (0.3.0)

La barre supérieure rassemble les stocks, le trésor, la population, l'époque
et les indicateurs de gestion. Les variations sont affichées sous les stocks ;
les besoins non couverts sont mis en évidence.

Le bandeau inférieur contient les onglets **Bâtiments**, **Évolution**,
**Produire** et **Fleuve**, ainsi que Mobiliser, Sauvegarder et Ombres.
Les portraits proviennent des modèles du jeu et sont conservés en cache.

- Choisir un portrait de construction active le placement sans dépenser.
- Cliquer sur un bâtiment de la carte affiche sa gestion dans le bandeau.
- **Détails** ou **i** ouvre la fiche complète, défilante à la molette.
- Ouvrir les détails d'un projet interrompt le placement ; **Choisir un
  emplacement** permet de le reprendre. **Annuler** ou Échap l'abandonne.
- La mini-carte est en bas à droite ; elle montre l'emprise de la vue et permet
  de déplacer la caméra. Le suivi d'un convoi est dans Fleuve > Commerce.
- Acheter ou vendre utilise le lot sélectionné (1, 5 ou 10), seulement à quai.
  Changer de lot ne réalise aucune transaction.

Disposition vérifiée en 1120 × 740, 1500 × 940 et 1920 × 1080.
Les règles, les prix, les commandes clavier et les sauvegardes sont conservés.

L'organisation prend pour repère la [présentation officielle de l'interface
et des ressources d'Age of Empires II DE](https://www.ageofempires.com/learn-to-play/control-resources-aoe2/),
avec un habillage et des portraits propres à Verdélia.

## Deux versions indépendantes

Tout le nouveau code, les exécutables, les captures et les rapports sont dans
`Verdelia-3D-Prototype`. Les sources, scripts et exécutables de la version
existante n'ont pas été édités pour créer cette version. Le prototype ne charge
pas la partie de la version 2,5D et n'en importe pas la progression.

- Partie du prototype : `%LOCALAPPDATA%\Verdelia3D\civilisation-3d.xml`.
- Copie précédente : `civilisation-3d.xml.bak`, dans ce même dossier utilisateur.
- Partie de l'autre version : `%LOCALAPPDATA%\Verdelia\civilisation.xml`, distincte.
- Mutex de lancement distinct : `Verdelia3DPrototypeV1`. Les deux applications
  peuvent être ouvertes indépendamment.

`src/Simulation/GameModel.cs` est une copie locale du modèle de gestion, désormais enrichie
avec des ressources, des besoins et des améliorations manuelles. `src/Simulation/AmbientLife.cs`
est également copié dans ce dossier. Les deux versions évoluent indépendamment.
Le `PROJECT.md` du dossier d'origine reste la référence pour la vision et les
règles de gestion ; il n'a pas été modifié pour cette expérimentation.

Les empreintes SHA-256 relevées avant le travail sont dans
`artifacts/historique/version-originale-empreintes.json`. `artifacts/historique/verification-version-originale.json`
contient le résultat de la comparaison finale des sources, scripts, documents,
icônes, manifeste et exécutables initiaux. Les journaux que l'autre jeu peut
écrire lorsqu'il tourne ne font pas partie de cette comparaison.

## Commandes

| Action | Commande |
| --- | --- |
| Déplacer la caméra | Maintenir le clic droit et glisser |
| Orienter et incliner la caméra | Maintenir le clic de la molette et glisser |
| Zoomer | Tourner la molette |
| Tourner sans clic de molette | Q / E |
| Déplacer au clavier | Flèches |
| Recentrer | Début |
| Voir toute la carte | M |
| Aller dans une autre zone | Cliquer sur la mini-carte en bas à gauche |
| Construire | Choisir une famille dans le bandeau inférieur, puis cliquer une parcelle libre |
| Annuler le placement ou l'inspection | Échap |
| Inspecter un bâtiment | Clic gauche sur son volume |
| Mobiliser | Bouton Mobiliser dans le bandeau inférieur ou Espace |
| Sauvegarder | Bouton Sauvegarder dans le bandeau inférieur ou Ctrl+S |
| Activer/désactiver les ombres | Bouton « Ombres » |

Le placement utilise un rayon de la caméra vers le terrain. Son aperçu est
un modèle en volume accompagné d'une emprise verte ou rouge selon les règles
de construction. L'inspection utilise un rayon contre les volumes englobants
des constructions, de sorte qu'un clic sur une toiture puisse sélectionner
le bâtiment.

## Production et améliorations manuelles

### Comprendre les bâtiments

Survoler un nom dans les listes affiche un résumé. Le bouton **i**, disponible
pour les douze familles même avant leur déblocage, ouvre une fiche détaillée.
Choisir une construction ou cliquer un bâtiment existant ouvre également cette
fiche. Elle indique le rôle, les productions et consommations par minute,
les emplois, les besoins d'énergie, les revenus bruts, le savoir, la pollution,
le bien-être et les coûts. Utiliser la **molette dans la fiche** pour lire la suite.

Les bâtiments existants affichent leurs effets avec le niveau, l'époque,
l'emplacement et les conditions actuelles de la ville. Les projets affichent
une estimation ; les rendements sont recalculés après leur construction.
Pour les filières, le potentiel à plein rendement est distingué de la production
actuelle. Un atelier privé d'intrants affiche un arrêt de fabrication.

La fiche précise aussi les bénéfices de l'amélioration suivante et les besoins
pour les logements. Le bouton **Choisir un emplacement** lance le placement ;
la lecture de la fiche ne dépense aucune ressource. **Échap** ferme la fiche et
annule le placement. **Fermer les détails** masque seulement les explications.

La barre supérieure indique les stocks de bois, pierre, nourriture et outils,
avec leur variation nette par minute. Les habitants consomment 1,5 nourriture
par minute chacun ; une pénurie diminue le bien-être et freine les arrivées.

1. Ouvrir **Produire** et construire un bûcheron, une carrière et une ferme.
   Les boutons de récolte manuelle permettent de démarrer ou de sortir d'une
   pénurie. La mobilisation fournit toujours des pièces.
2. Construire un **atelier** dans Bâtiments : il transforme une unité de bois
   et une de pierre en un outil. Sans intrants, la production s'arrête.
   La main-d'œuvre, l'énergie et les recherches influencent les rendements.
3. Construire un marché et assurer nourriture et 60 % de bien-être. Cliquer
   ensuite un logement sur la carte pour ouvrir sa fiche et **Améliorer**.
   Le coût exact et la première condition manquante sont affichés.
4. Chaque bâtiment possède trois niveaux. Les logements gagnent leur capacité
   de base à chaque niveau ; les autres bâtiments gagnent 50 % de rendement
   de base par niveau. Un lieu de savoir est requis pour les logements de
   niveau 3. Les niveaux sont signalés par un socle renforcé et un fanion.
5. L'onglet **Évolution** indique les conditions de la prochaine époque :
   recherches, population, pièces, logements améliorés, filières et outils.
   Le nombre de logements requis augmente, puis des logements de niveau 3
   deviennent nécessaires. Nourriture et bien-être restent indispensables.
6. Après un changement d'époque, les bâtiments restent dans leur époque
   d'origine. Leur fiche permet de les **moderniser** individuellement, en
   dépensant des ressources, pour actualiser leur apparence et leurs rendements.

Les bûcherons gagnent 50 % près d'arbres naturels libres ; les carrières gagnent
75 % sur un gisement de rochers ; les fermes gagnent 50 % sur les berges fertiles
à pente douce (les anciennes colonnes 16 à 18 conservent leur bonus).
Le rendement du site apparaît pendant le
placement. Ces sites produisent en continu ; les gisements ne s'épuisent pas.
Les stocks sont communs à la ville, sans simulation de transport ni d'entrepôts
dans cette première version.

Les anciennes sauvegardes 3D sont conservées : les bâtiments existants commencent
au niveau 1 dans leur époque actuelle et reçoivent des stocks de départ
(40 bois, 30 pierre, 40 nourriture, 10 outils). Les niveaux, stocks et époques
individuelles sont ensuite sauvegardés avec la ville.

## Ce qui est jouable

- Départ avec huit habitants, un abri, un foyer et 160 pièces.
- Douze familles de constructions ; prix en pièces et matériaux, logements,
  emplois, filières de ressources, énergie, pollution, savoir et bien-être.
- Deux recherches par époque et progression à travers les huit époques,
  de la Préhistoire à l'époque contemporaine.
- Conservation des bâtiments et modernisation manuelle de leur apparence
  après un changement d'époque.
- Habitants et faune en volumes 3D, avec déplacements issus du système de
  parcours existant. Les personnages et animaux restent décoratifs.
- Terrain, berges, rivière animée, arbres, bâtiments, accessoires et moulin
  animé. Les constructions sont réellement observables de plusieurs côtés.
- Sauvegarde toutes les quinze secondes, après les opérations importantes
  et à la fermeture ; récupération du backup selon le modèle de sauvegarde.

## Rendu et performances

`src/Rendering/Renderer.cs` crée un contexte OpenGL natif dans une surface Windows Forms.
Les positions, normales, couleurs et identifiants de matière sont stockés dans
des buffers GPU (11 nombres par sommet).
La ville et le terrain ne sont reconstruits qu'après une modification de la
carte ou de l'époque ; changer la caméra ne reconstruit pas les bâtiments.

L'éclairage utilise des shaders, une lumière solaire, une composante ambiante,
des reflets sur l'eau et une légère brume de distance. Une carte de profondeur
de **2048 × 2048** calcule les ombres des bâtiments, arbres et acteurs sur le
terrain et les autres volumes. Le filtrage utilise neuf échantillons par
fragment. Le soleil est fixe ; la carte d'ombres est actualisée au besoin et
à environ 30 Hz pour les acteurs animés.

`src/Platform/FramePump.cs` vise 60 images/s et ne conserve qu'un rappel d'affichage en
attente. L'interface est actualisée séparément cinq fois par seconde.
L'économie reste calculée par pas de 100 ms et les parcours par pas de 1/60 s.
Les tableaux de transfert sont réutilisés ; les rotations des modèles évitent
de recalculer leurs sinus et cosinus pour chaque sommet. Les petits acteurs
utilisent moins de polygones que les bâtiments et le décor. Leurs maillages
animés sont actualisés à environ 30 Hz, indépendamment du rendu de la caméra.
Les visages et articulations sont plus détaillés à proximité de la caméra.

Les relevés de validation sur la **RTX 4070 Ti SUPER** sont consignés dans
`artifacts/test-results/performances-3d.txt` à chaque vérification : 80 bâtiments, ombres, habitants
et caméra animée sur 120 images, puis trois secondes de boucle Windows avec
présentation sur une surface masquée. Le temps de soumission CPU est également
indiqué pour distinguer le coût de construction des acteurs du travail GPU.

Ces deux chiffres mesurent des conditions différentes. Ils ne constituent
pas une garantie du nombre d'images effectivement visibles en jeu ou sur
d'autres ordinateurs. Le rapport brut est `artifacts/test-results/performances-3d.txt`.
`artifacts/logs/performance-3d.log` indique le pilote, la cadence de la boucle, la géométrie
statique et la mémoire du processus pendant une partie.

## Vérifications et aperçus

`Compiler.cmd` compile le jeu uniquement. `Verifier-3D.cmd` compile et lance
`artifacts/tests/PrototypeTests.exe` sans ouvrir de partie utilisateur. Les sauvegardes de
test sont temporaires et créées dans ce dossier.

**129 contrôles ont réussi** : séparation des sauvegardes, géométrie et ombres
GPU, caméra sans reconstruction, projection au sol, construction, recherche,
progression, aperçu de placement, sélection sur une toiture, petite fenêtre,
rendu des huit époques, effet réel du bouton d'ombres, stabilité du cache sur
120 images, boucle Windows animée, sauvegarde/chargement et copie précédente.
Ils incluent les stocks, intrants, besoins, améliorations et migrations de
sauvegarde, ainsi que les 288 variantes de bâtiments (8 époques, 12 familles,
3 niveaux), les normales courbes et le détail progressif des habitants.
Les chiffres des fiches sont comparés aux revenus, à l'énergie, au savoir et
aux variations réelles des stocks. Les boutons et le défilement sont vérifiés
en petite fenêtre, sans achat lors de la consultation.
La carte étendue est également vérifiée : ancienne rivière conservée, reliefs,
lac, construction au-delà des limites initiales, refus des pentes excessives,
projection de la souris sur le terrain, appui des habitants et des chemins,
sauvegarde des nouveaux quartiers, navigation par mini-carte et sélection en altitude.

Captures de scènes préparées, sans utilisation de la partie du joueur :

- `apercu-3d-prehistoire.png` : début de partie.
- `apercu-3d-medieval.png` : village de démonstration.
- `apercu-3d-autre-angle.png` : même village vu avec une autre orientation.
- `apercu-3d-contemporain.png` : bâtiments d'une époque avancée.
- `apercu-3d-petite-fenetre.png` : recherche et commandes à 1120 × 740.
- `apercu-3d-architecture-detail.png` : architecture et habitants en vue proche.
- `apercu-3d-habitants-detail.png` : trois personnages en vue rapprochée.
- `apercu-3d-carte-etendue.png` : vue d'ensemble du territoire de 64 × 64.
- `apercu-3d-reliefs-lac.png` : reliefs et berges du lac.
- `apercu-3d-construction-relief.png` : bâtiment posé sur ses fondations en altitude.
- `apercu-3d-port-epoque-0.png`, `4.png`, `6.png`, `7.png` : ports et convois
  de la Préhistoire, du Moyen Âge, de l'ère industrielle et contemporaine
  (chaque nom complet reprend le préfixe `apercu-3d-port-epoque-`).
- `apercu-3d-commerce-compact.png` : commerce fluvial à 1120 × 740.

## Ports, convois et pêche

Ouvrir **Fleuve → Construire** pour choisir un port ou une pêcherie.
Le port doit être sur une parcelle de terre directement adjacente à la rivière
navigable ; la pêcherie accepte aussi les rives du lac. Les constructions sur
l'eau et les pentes trop fortes sont refusées. La pêche ajoute de la nourriture
au stock commun ; elle peut remplacer la ferme pour la condition de filière
alimentaire du passage d'époque. Ses niveaux et sa modernisation augmentent
sa production.

Le premier convoi apparaît après 35 secondes de jeu dans une nouvelle partie.
Les convois naviguent même en l'absence de port. À leur apparition, ils choisissent
le port de plus haut niveau disponible ; un port construit après ce choix attend
le passage suivant. Avec un port, l'approche dure 25 secondes, l'escale 55 secondes,
puis le départ 25 secondes. Après la sortie du convoi, le prochain apparaît
90 secondes plus tard. Sans port, le passage dure 60 secondes. Le temps mesuré
est celui de la simulation, sans progression hors ligne.

Cliquer sur le bandeau du convoi, sur un bateau ou sur **Fleuve → Commerce**
affiche ses offres. Le bouton **Voir le convoi** centre la caméra. Choisir des
lots de **1, 5 ou 10** ressources puis **Acheter** ou **Vendre**. Les boutons
indiquent le prix total en pièces pour le lot ; survoler un bouton désactivé
explique la condition manquante. Le commerce est possible uniquement pendant
l'escale : un simple passage ne permet pas de transaction.

Chaque convoi a ses propres prix, sa cargaison disponible et ses quantités
recherchées pour bois, pierre, nourriture et outils. Le prix de vente à un
marchand reste inférieur à son prix d'achat. Les transactions vérifient
l'argent, les stocks, la cargaison, la demande et la présence du convoi avant
de modifier les valeurs. Prix, quantités restantes, calendrier et escale sont
sauvegardés : recharger ne renouvelle pas les offres consommées.

Les convois progressent avec l'époque de la ville : pirogues, barques et bateaux
à voile, chalands à vapeur puis barges motorisées, avec un à trois bateaux.
Les nouveaux passages adoptent la nouvelle époque ; un convoi déjà présent
conserve ses offres et son apparence jusqu'à son départ. Ports et pêcheries
se modernisent manuellement comme les autres bâtiments. Chaque niveau du port
ajoute cinq unités disponibles et cinq unités recherchées par ressource dans
les prochains convois qui y font escale. Les noms, bâtiments et installations
évoluent de l'embarcadère au terminal fluvial.

`src/Simulation/RiverTrade.cs` porte les règles et l'état sauvegardé du commerce,
`src/Rendering/RiverModels.cs` les pontons, pêcheries et bateaux, `src/Interface/RiverHud.cs` leurs commandes.

## Carte étendue et terrain

Le territoire passe de 24 × 24 à **64 × 64 parcelles** (4 096 parcelles, soit
7,1 fois la surface initiale). Il comprend une plaine de départ, des collines
boisées, des hauteurs rocheuses, une rivière prolongée et sinueuse et un lac
aux berges irrégulières. Herbes, fleurs, galets, forêts et rochers enrichissent
le sol. Les anciennes parcelles de terre et d'eau restent compatibles avec
les sauvegardes existantes ; le village n'est ni déplacé ni réinitialisé.

`src/Simulation/Landscape.cs` définit un relief déterministe échantillonné tous les demi-mètres
de carte. Le rendu, le placement, les fondations et les déplacements lisent
le même champ de hauteur. Les chemins suivent les pentes, les bâtiments restent
verticaux sur un soubassement et les habitants marchent à la hauteur du sol.
La construction est refusée quand la dénivellation sur la parcelle dépasse
0,5 unité ; les bâtiments déjà sauvegardés sont conservés. Il n'y a pas encore
d'outil de terrassement.

La mini-carte affiche l'eau, l'altitude, les bâtiments et la position de la
caméra. Cliquer dessus déplace la vue ; **M** montre l'ensemble du territoire et
**Début** revient au village. Le zoom arrière atteint 120 unités. Les ombres
suivent la caméra pour couvrir aussi les nouveaux quartiers.

## Refonte des modèles

Les habitants utilisent un torse profilé, un bassin, des membres effilés et des
articulations arrondies. Têtes, oreilles, nez, cheveux, chaussures, ceintures et
tenues varient selon les personnages et l'époque. La marche conserve le mouvement
opposé des bras et des jambes et ajoute une légère oscillation du corps.

Les arbres combinent troncs effilés, racines, branches et couronnes irrégulières,
avec plusieurs silhouettes de feuillus et conifères. Les animaux disposent de
cou, museau, oreilles, sabots et, selon l'espèce, cornes ou bois.

Les bâtiments disposent de toitures à deux ou quatre pentes, faîtages, fenêtres
encadrées, volets, porches, cheminées, lucarnes et balcons selon leur époque.
Les abris anciens sont arrondis et renforcés de nervures, les tonneaux galbés,
et les bûches empilées horizontalement. Les empreintes de terre et les bords des
chemins remplacent les grandes dalles carrées du décor initial.

Les matières procédurales distinguent herbe, terre, bois, pierre, enduit,
tuiles, briques, feuillage, tissu, peau, verre et chaume. Les courbes disposent
de normales lissées. Le zoom minimal passe de 9 à 5,5 unités.

## Limites du prototype

Il s'agit d'une base jouable **3D procédurale encore stylisée**,
pas d'un équivalent graphique ou fonctionnel d'Anno. Plusieurs familles
partagent encore des volumes, en particulier aux premières époques.
Les personnages sont simplifiés et les matériaux n'utilisent pas de textures
photographiques. Le relief est fixe et la zone constructible suit une grille
64 × 64 ; les pentes excessives et l'eau ne sont pas constructibles.

Les ressources partagent un stock global ; les chemins restent décoratifs.
Il n'y a pas de trafic économique individuel, de campagne ou de multijoueur.
Les scènes de vie lues par `AmbientLife` ne donnent pas lieu au même bandeau
de notification que dans l'interface 2,5D. Il n'y a pas encore de bouton de
réinitialisation de partie dans ce prototype. Les tests hors écran et les
contrôles automatisés ne remplacent pas une session prolongée de jeu manuel.




