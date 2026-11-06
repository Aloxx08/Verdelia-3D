# Verdélia 3D

Prototype desktop Windows de construction et de gestion à travers huit époques.

**[Version 0.7.0 — Logistique, proximité et chemins](docs/releases/0.7.0.md)** : stocks locaux, porteurs, entrepôts, services de proximité et chemins accélérant les livraisons. 324 contrôles réussis.

**[Version 0.6.1 — Tous les prérequis visibles](docs/releases/0.6.1.md)** : quantités actuelles et conditions manquantes dans l'onglet Évolution. 220 contrôles réussis.

**[Version 0.6.0 — Chantiers et villageois](docs/releases/0.6.0.md)** : construction progressive en 20 secondes, 30 pour le bâtiment principal, avec ouvriers visibles et avancement sauvegardé. 220 contrôles réussis.

**[Version 0.5.1 — Construction plus fluide](docs/releases/0.5.1.md)** : recalcul limité aux zones touchées lors de la pose d'un bâtiment. 190 contrôles réussis.

**[Version 0.5.0 — Interface et icônes](docs/releases/0.5.0.md)** : commandes illustrées à gauche, treize portraits distincts et habillage pierre, bois et bronze.

**[Version 0.4.0 — Fondation obligatoire](docs/releases/0.4.0.md)** : une
nouvelle partie attend le placement gratuit du bâtiment principal, qui évolue
automatiquement aux huit âges. Les anciennes parties restent inchangées.

L'interface de stratégie regroupe les ressources en haut, les commandes et
la gestion des bâtiments dans un bandeau inférieur et la mini-carte en bas
à droite. Les portraits sont issus des modèles de Verdélia.

## Jouer

Double-cliquer sur **Jouer-3D.cmd** : il compile puis ouvre le jeu.
L'exécutable **Verdelia3D.exe** reste disponible à la racine après compilation.
Windows 10/11 64 bits, .NET Framework 4.x et un pilote matériel OpenGL 3 ou
supérieur sont nécessaires. Aucun téléchargement de dépendances n'est requis.

## Documentation

- **[Centre de documentation](docs/README.md)** : guide, architecture, historique et aperçus.
- [Guide du jeu et commandes](docs/GUIDE.md).
- [Historique des mises à jour](docs/CHANGELOG.md).
- [Modifications approuvées](EVOLUTIONS_APPROUVEES.md).

## Organisation

| Dossier | Contenu |
| --- | --- |
| `src/Simulation` | Économie, sauvegardes, terrain, vie du village et commerce fluvial |
| `src/Rendering` | Géométrie, modèles, scène et rendu OpenGL |
| `src/Interface` | Fenêtre, panneaux, commandes et sélection |
| `src/Platform` | Démarrage, cadence et chemins des fichiers |
| `tests` | Contrôles regroupés par thème |
| `assets` | Icône et manifeste Windows |
| `build` | Paramètres de compilation communs au jeu et aux tests |
| `docs` | Documentation et aperçus de référence |
| `artifacts` | Résultats de tests, captures générées et diagnostics locaux |
| `dist` | Archives de distribution |

**Compiler.cmd** compile le jeu ; **Verifier-3D.cmd** compile et exécute les
contrôles. Les captures et mesures produites par les contrôles se trouvent dans
`artifacts/test-results`, sans réécrire les aperçus documentaires.

La sauvegarde personnelle reste dans `%LOCALAPPDATA%\Verdelia3D`.
`AGENTS.md`, la référence verrouillée et le journal d'accords restent à la
racine pour leur lecture obligatoire ; la référence n'a pas été modifiée.

Pour préparer une archive après compilation : `powershell -NoProfile -File build\Package.ps1`.
Chaque archive est conservée dans `dist` avec son empreinte SHA-256.

![Interface de stratégie — version 0.5.0](docs/apercus/0.5.0/interface.png)
