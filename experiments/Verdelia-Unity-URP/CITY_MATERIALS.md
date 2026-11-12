# Matières de la ville

La version Unity conserve les couleurs des modèles et applique le grain des surfaces aux matériaux des bâtiments. Les matières minérales des époques industrielle et contemporaine utilisent une finition béton. L’abri du Paléolithique conserve son traitement dédié. Les vêtements, la peau et les cheveux des habitants, porteurs et ouvriers utilisent des coordonnées mémorisées sur une pose de référence, selon l’apparence, l’époque, le niveau de détail et le geste de travail.

Le fichier Resources/CitySurfaces/Grain.bytes contient douze couches de 512 × 512 pixels en niveaux de gris. Unity crée les niveaux de détail à distance et utilise un échantillonnage de la couche choisie. Les sources couleur et le script de préparation se trouvent dans Tools/CityTextureSources et Tools/BakeCitySurfaces.ps1. Le grain de peau et les fibres de cheveux sont des motifs originaux générés par le script.

Les sources de matériaux de Lennart Demes sont disponibles sous [licence CC0](https://docs.ambientcg.com/license/).

- [Bois](https://ambientcg.com/view?id=Wood049)
- [Brique](https://ambientcg.com/view?id=Bricks001)
- [Enduit](https://ambientcg.com/view?id=Plaster001)
- [Métal](https://ambientcg.com/view?id=Metal032)
- [Tissu](https://ambientcg.com/view?id=Fabric001)
- [Tuiles](https://ambientcg.com/view?id=RoofingTiles001)
- [Béton](https://ambientcg.com/view?id=Concrete030)
- [Chaume](https://ambientcg.com/view?id=ThatchedRoof001A)
- [Roche](https://ambientcg.com/view?id=Rock030)
- [Cuir](https://ambientcg.com/view?id=Leather001)

Le mode de validation accepte -originalCity pour reproduire le rendu de référence avec le terrain et l’abri déjà texturés. Les contrôles vérifient les données géométriques des 336 variantes et la stabilité des coordonnées des personnages animés. Les captures comparatives et mesures sont archivées dans artifacts/test-results/unity-city-materials.
