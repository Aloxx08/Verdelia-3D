# Reconstruire l'instantane Unity du 2 decembre 2026

Projet : experiments/Verdelia-Unity-URP. Editeur utilise : Unity 6000.3.7f1, URP fourni par Packages/manifest.json. La distribution Windows compilee ne demande pas ces dependances au joueur.

Chaque developpeur doit obtenir les packs via son compte Unity et respecter leur licence. Aucun identifiant Unity ou GitHub n'est inclus dans le depot.

| Pack | Emplacement importe |
| --- | --- |
| Terrain Asset Pack Terrain Sample - Unity Technologies (Asset Store 145808) | Assets/TerrainSampleAssets |
| Procedural Tree - Pedro Verpha | Assets/Procedural Tree |
| Tent Pack - ZugZug Art | Assets/TentPack |
| Free Medieval Village Pack Vol.1 - MyDreamGameStudio (374316) | Assets/MyDreamGameStudio/Medieval Village Pack Vol.1 |
| Industrial Buildings & Props - JayAnAm (13173) | Assets/LowPolyBuildings |

Conserver les GUID des .meta. Importer les modeles, textures, materiaux et prefabs utiles, sans importer les anciens Standard Assets du pack industriel, ses scripts ou ses scenes. Le pack medieval utilise ses prefabs URP. Procedural Tree necessite son shader URP fourni avec le pack. Le code Editor/TreePilotSetup depend de ProceduralTree : importer ce pack avant d'attendre une compilation complete du projet.

Depuis Unity, les menus Verdelia ou les scripts build/Compiler-Zone-Nature.cmd, Compiler-Arbres.cmd et Compiler-Batiments.cmd regenerent les collections NaturePilot, TreePilot et TentPilot. Compiler-Nouveaux-Batiments.cmd prepare Architecture et compile le lecteur puis execute les controles. Les scripts .cmd indiquent le chemin local de l'editeur ; l'adapter si Unity est installe ailleurs.

Les collections generees Resources/Architecture, NaturePilot, TentPilot, TreePilot ainsi que les galeries de demonstration ne sont pas versionnees, car certaines incorporent des ressources derivees des packs. Une copie du depot seule n'est donc pas une reconstruction autonome de cette version graphique.

La compilation finale sort dans artifacts/player-architecture. Jouer-Unity.cmd lance ce dossier dans l'espace de travail. Dans l'archive distribuable, lancer directement Verdelia-Unity.exe.

Reference licence : https://unity.com/legal/as-terms et https://assetstore.unity.com/browse/eula-faq