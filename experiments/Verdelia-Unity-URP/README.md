# Verdélia — prototype Unity URP indépendant

## Version Windows disponible

[Verdélia Unity · Atlas v0.8.0-alpha.1](https://github.com/Aloxx08/Verdelia-3D/releases/latest) inclut le jeu compilé. Pour travailler sur les sources, ouvrez ce dossier dans Unity Hub avec l’éditeur 6000.3.7f1. [Notes et installation](../../docs/releases/0.8.0-alpha.1.md).

## Historique de la migration

**9 novembre 2026 : le jeu converti se lance avec `Jouer-Unity.cmd`.**
Voir [MIGRATION.md](MIGRATION.md) pour les systèmes transférés, les sauvegardes
séparées, les vérifications et les limites. Le texte ci-dessous décrit la
première démonstration, toujours disponible avec `Jouer-Prototype.cmd`.

Essai visuel approuvé le 8 novembre 2026. Dossier de travail :
`F:\Verdelia-Unity-URP`. Unity 6.3 LTS, éditeur 6000.3.7f1, URP 17.3.0.
Les sources préparées sont également conservées dans le dossier `experiments`
du projet original ; les caches Unity restent sur F:.

## Ouvrir

1. Ouvrir Unity Hub, se connecter et activer une licence adaptée à sa situation.
2. Ajouter le projet depuis `F:\Verdelia-Unity-URP` et utiliser Unity 6000.3.7f1.
3. Après import des dépendances, choisir **Verdelia > Préparer la scène URP**.
4. Appuyer sur Play. Le menu **Verdelia > Construire la démo Windows** produit
   `Builds/Verdelia-Unity.exe` dans ce projet uniquement.

Le premier import peut prendre plusieurs minutes. Une connexion est nécessaire
pour récupérer URP ; les ressources de Verdélia sont fournies localement.

## Périmètre

- Relief et surface d'eau exportés depuis les générateurs existants.
- Douze bâtiments préhistoriques, végétation, douze porteurs visuels animés.
- Éclairage directionnel URP, ombres, ambiance et brume ; couleurs de sommet
  conservées, ancien shader procédural non reproduit.
- Caméra déplaçable, orientable, zoom ; pause des porteurs et compteur FPS.
- Pas de lecture ou d'écriture de sauvegarde, pas d'économie transférée.
- Eau statique ; trajets de démonstration, sans simulation des marchandises.

Les formes sont exportées une fois. Les 16 poses de marche sont partagées par
les personnages et ne sont pas recalculées à chaque image. Les modèles restent
ceux du jeu actuel : l'essai n'est pas une refonte artistique aboutie.

## Export reproductible

`Tools/ExportScene.ps1 -SourceRoot <dossier du jeu original>` compile un outil
isolé avec les générateurs actuels puis écrit les fichiers `.bytes` de
`Assets/Resources/Verdelia`. Cet outil ne lance pas le jeu et n'ouvre aucune
sauvegarde. Coordonnées converties de Z vertical vers Y vertical ; la lecture
Unity inverse l'ordre des triangles pour conserver les normales.

## Validation et comparaison

L'export contient 31 maillages et une grille de hauteurs. Compilation Windows
réussie et capture vérifiée le 8 novembre 2026. En fenêtre visible à 1600 × 900,
RTX 4070 Ti SUPER : 1 650 images en 10,00064 secondes, soit environ 165 FPS,
après trois secondes de préchauffage, limite logicielle et VSync désactivées.
Le premier essai masqué ne rendait pas l'image : sa mesure a été écartée.
Les rapports et la capture sont dans `Builds/Validation` sur F:.
Ne pas déduire
un gain sur le jeu complet du compteur de cette scène : il manque notamment
la simulation et l'interface du jeu. Une comparaison devra utiliser même
résolution, caméra, contenu, réglages et durée, après préchauffage.

Les réglages et la scène générés sont confinés à `Assets/Generated`.
Unity génère aussi son profil de volume et ses paramètres globaux dans Assets.
La création de scène remplace uniquement cette scène de démonstration.

La démo est directement jouable avec `Jouer-Prototype.cmd`, sans ouvrir
l'éditeur. `Tools/Build.ps1` reproduit la compilation avec le cache de paquets
sur F:. Les commandes de caméra ont été implémentées ; leur manipulation
interactive complète n'a pas fait l'objet d'un test automatisé.
