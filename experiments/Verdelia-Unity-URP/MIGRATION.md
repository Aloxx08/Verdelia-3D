# Verdélia — conversion du jeu vers Unity

Autorisation : « tu peux commencer la conversion totale du jeu en Unity »,
puis demandes de reprise. Projet de travail : `F:\Verdelia-Unity-URP`.
Le projet historique reste indépendant.

## Lancement et parties

Lancer `Jouer-Unity.cmd` pour ouvrir le jeu converti. `Jouer-Prototype.cmd`
conserve l'accès à la première démonstration visuelle.

Le menu propose une nouvelle partie, la reprise d'une partie Unity ou l'import
d'une copie de la partie 3D historique. L'import est disponible en l'absence
de partie Unity et lit l'original sans le modifier. La création d'une nouvelle
partie demande une confirmation lorsqu'une partie Unity existe déjà.

Les parties Unity utilisent `%LOCALAPPDATA%\VerdeliaUnity\civilisation-3d.xml`.
Le format XML et les règles de validation sont repris du jeu historique.
Sauvegarde automatique toutes les 15 secondes, aux opérations concernées et
à la fermeture ; sauvegarde précédente `.bak`, récupération et message d'erreur.
L'original `%LOCALAPPDATA%\Verdelia3D\civilisation-3d.xml` n'est pas utilisé pour
les écritures de cette version.

## Contenu transféré

- Simulation économique, huit époques, recherches, améliorations et modernisation.
- Fondation, chantiers et animations des ouvriers.
- Stocks locaux, entrepôts, porteurs, trajets et chemins manuels.
- Services de marché, savoir et nature, rayons et besoins des logements.
- Ports, pêche, navigation, convois, escales et échanges par lots.
- Relief, eau animée, végétation, animaux, habitants, matériaux procéduraux,
  bâtiments de toutes les époques et pales des moulins.
- Interface de stratégie, portraits, fiches défilantes, mini-carte, infobulles,
  sélection, prévisualisation du placement, clavier et souris.

## Architecture

`Assets/Game/Shared` reprend les sources de simulation, de géométrie et de
dessin d'interface. `SOURCE_IMPORT.sha256` identifie leurs sources d'origine.
`Tools/ImportGame.ps1` reproduit l'import : seuls les imports WinForms et la
classe de panneau WinForms sont retirés. Les règles et nombres sont conservés.

`UnityRenderer` remplace le moteur OpenGL : les maillages, la caméra et les
ombres sont confiés à Unity URP. `GameSurface.shader` adapte les calculs des
matériaux à HLSL ; l'éclairage et les ombres Unity peuvent différer visuellement.
`UnityWindow` reçoit les commandes et fait avancer la simulation au pas de 0,1 s.
`VerdeliaGame` gère le lancement et les sauvegardes isolées.

Les dessins des panneaux sont encore calculés avec System.Drawing, puis
transférés vers des textures Unity. Il n'existe plus de fenêtre WinForms ni de
contexte OpenGL historique. Cette solution conserve l'interface existante,
mais elle reste spécifique à Windows : ce n'est pas une réécriture de chaque
widget avec UI Toolkit. Une refonte artistique ou multiplateforme est un
travail distinct de ce transfert fonctionnel.

## Reproduire les vérifications

`Tools/ImportChecks.ps1` reprend les contrôles de simulation et de modèles
existants, sans les anciens aperçus WinForms. Les contrôles Unity supplémentaires
vérifient les cinq onglets à trois résolutions, les fiches, les boutons,
la construction par clic, les chemins et les commandes clavier.

`Tools/Build.ps1` exécute ces contrôles et produit `Builds/Game/Verdelia-Unity.exe`.
Le mode de validation `-verdeliaGameTest` utilise uniquement des villes
synthétiques, désactive les sauvegardes et les entrées utilisateur, puis écrit
captures et mesures dans `Builds/Game/ValidationGame`. Les vues des huit âges
et la ville de 80 bâtiments sont des scénarios historiques à stocks globaux ;
la petite ville teste la logistique locale avec deux porteurs.

206 contrôles passent dans Unity, dont trois sur l'import sans modification de
l'original ni écrasement d'une partie Unity existante. Les essais courts et les captures ne
remplacent pas une partie prolongée ni une mesure sur toutes les configurations.
Le détail des mesures finales est dans le journal des évolutions du dépôt.

## Optimisation des personnages — 10 novembre 2026

ResidentGeometryCache conserve les profils fixes du torse, de la tête,
de la ceinture et de la jupe. Les membres et les animations gardent leurs
calculs et leur cadence. Cache borné à 128 profils, réservé au fil principal.
ImportGame.ps1 renomme les méthodes Body et Resident importées pour permettre
ces enveloppes Unity ; les originaux dans src ne sont pas modifiés.
Le manifeste SOURCE_IMPORT.sha256 identifie toujours les sources originales,
avant les transformations documentées par le script.

La comparaison vérifie exactement les 11 valeurs par sommet pour 2 880 cas
(huit âges, 60 apparences, deux détails, trois poses). 241 contrôles passent.
Le mode -verdeliaGameTest -uncachedResidents permet la référence sans cache ;
-uncapped lève uniquement le plafond des essais. Les buffers expérimentaux
restent désactivés par défaut. Résultats détaillés dans le journal des accords.
