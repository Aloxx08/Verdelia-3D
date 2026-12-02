# Verdelia 3D

Jeu de construction et de gestion de civilisation sous Unity : du Paleolithique a l'epoque contemporaine. Prototype alpha pour Windows 64 bits.

## Telecharger et jouer

Ouvrir les [versions telechargeables](https://github.com/Aloxx08/Verdelia-3D/releases), puis choisir l'archive **Verdelia-Unity-2026-12-02-Windows-x64.zip** de l'instantane du 2 decembre lorsqu'elle est disponible. L'ancienne [version Atlas](https://github.com/Aloxx08/Verdelia-3D/releases/tag/v0.8.0-alpha.1) reste accessible.

1. Telecharger l'archive Windows dans les fichiers de la version.
2. Extraire tout le ZIP dans un dossier.
3. Lancer **Verdelia-Unity.exe**.

Unity n'est pas necessaire pour jouer. Les liens **Source code (zip)** et **Code > Download ZIP** contiennent le projet pour les developpeurs, pas le jeu pret a lancer.

## Etat du jeu

Huit epoques, quatorze familles de batiments, gestion des ressources, population, recherches, logistique et commerce fluvial. Le premier lot de nouveaux modeles couvre 48 associations age/type/niveau ; toutes les epoques ne sont pas encore entierement refaites. Derniere validation du lecteur : 586 controles reussis.

[Notes et limites de l'instantane](docs/releases/2026-12-02.md) · [Guide du jeu](docs/GUIDE.md)

![Batiments medievaux en jeu](docs/apercus/2026-12-02/medieval.png)

## Developper

- [Projet Unity](experiments/Verdelia-Unity-URP/) : Unity 6000.3.7f1.
- [Dependances graphiques et reconstruction](docs/RECONSTRUIRE_UNITY.md) : les packs Asset Store doivent etre obtenus separement.
- [Documentation](docs/README.md), [historique](docs/CHANGELOG.md) et [notes des versions](docs/releases/).
- `src/` et `tests/` conservent le prototype 3D historique et ses controles ; `build/` contient les scripts de compilation.

Les sauvegardes personnelles, caches Unity, instructions internes et fichiers bruts des packs Asset Store ne font pas partie des sources distribuees courantes.