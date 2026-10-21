# Architecture et maintenance

Le jeu conserve son application Windows Forms, son rendu OpenGL et son modèle
économique. La réorganisation sépare les responsabilités et les sorties.

## Sources

- `src/Simulation` : `GameModel.cs` porte les règles et la sauvegarde XML,
  `Landscape.cs` le terrain, `RiverTrade.cs` les convois et échanges,
  `AmbientLife.cs` les déplacements décoratifs.
- `src/Rendering` : géométrie et caméra dans `Geometry.cs`, modèles dans
  `Models.cs` et `RiverModels.cs`, OpenGL dans `Renderer.cs`. La construction
  et l'actualisation des maillages de la fenêtre sont dans `SceneRendering.cs`.
  `RayBounds.cs` calcule les intersections de sélection sans tableaux temporaires.
  `ArchitectureModels.cs`, `ResidentModels.cs` et `FoliageModels.cs` portent les
  détails de chaque famille ; `SurfaceGeometry.cs` les couvertures et couronnes
  végétales. Les matériaux et leur microrelief sont définis dans `Renderer.cs`.
- `src/Interface` : `GameWindow.cs` crée la fenêtre et gère le temps,
  les sauvegardes et diagnostics ; `SceneInteraction.cs` gère souris et
  sélection ; `Hud.cs` et `RiverHud.cs` dessinent les panneaux.
- `src/Platform` : `Program.cs` démarre l'application, `FramePump.cs` cadence
  le rendu et `ProjectPaths.cs` centralise l'accès aux ressources et diagnostics.

Les fichiers de fenêtre partagent la classe partielle `PrototypeWindow`.
Les tests partagent `PrototypeTests`, avec des fichiers consacrés à l'économie,
au terrain, aux modèles, aux fiches, au fleuve et à la sélection.

## Compilation

Depuis n'importe quel dossier, les scripts reviennent à leur racine.
`Compiler.cmd` et `Verifier-3D.cmd` utilisent `build/Common.rsp` : références
.NET, options et découverte récursive des sources de `src`. Ajouter un fichier
C# dans `src` ne demande plus de maintenir deux listes de compilation.
Les fichiers de test restent exclus de la compilation du jeu.

Le compilateur .NET Framework 4.x est déjà fourni par Windows. Aucun paquet
ou moteur n'est téléchargé. L'exécutable jouable reste à la racine pour
conserver le lancement habituel ; celui des tests est dans `artifacts/tests`.

## Fichiers générés

- `artifacts/logs/compilation-3d.log` : compilation du jeu.
- `artifacts/logs/performance-3d.log` : diagnostics d'une partie normale.
- `artifacts/test-results` : captures et mesures produites par les contrôles.
- `artifacts/tests` : exécutable des tests et sauvegardes temporaires de test.
- `artifacts/historique` : anciens rapports locaux conservés lors du rangement.
- `dist` : livraisons conservées séparément.

`ProjectPaths` retrouve la racine depuis le jeu ou depuis l'exécutable de test
en recherchant `assets/Verdelia.ico` dans les dossiers parents. Les sauvegardes
du joueur gardent leur emplacement utilisateur et leur format XML.

## Documentation protégée

`AGENTS.md`, `REFERENCE_VERROUILLEE_2026-10-21.txt` et
`EVOLUTIONS_APPROUVEES.md` restent à la racine. Les deux premiers conservent
leurs octets et leur attribut de lecture seule. Leurs chemins historiques ne
sont pas réécrits. Pour retrouver un ancien fichier, consulter ce plan actuel.

## Vérification

Exécuter `Verifier-3D.cmd` : contrôles d'économie, sauvegardes, terrain,
interface, modèles et rendu matériel. Les 101 contrôles incluent les 92 contrôles
initiaux, six cas géométriques de sélection et trois contrôles supplémentaires
de variantes humaines et de géométrie végétale. Les tests utilisent des parties
de démonstration et ne lancent pas la partie personnelle du joueur.
