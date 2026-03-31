# Guide pratique — modifier les `sharedassets*.assets` (Wasteland 3)

> ⚠️ Toujours faire un backup complet avant modification (`.../Wasteland 3_Data/`).

## 1) Quand utiliser `sharedassets` vs BepInEx

- **BepInEx/Harmony**: idéal pour la logique (PA, dégâts, règles de gameplay) car c'est plus maintenable après patch du jeu.
- **sharedassets**: idéal pour du contenu statique (textures, certains TextAsset, audio/images), mais plus fragile aux mises à jour.

## 2) Outils recommandés

- **UABEA** (éditeur d'assets Unity): ouvrir/éditer/importer puis sauvegarder les `.assets`/bundles.
- **AssetStudio**: explorer rapidement les assets, retrouver les noms/types avant modification.

## 3) Workflow sûr (pas à pas)

1. Ferme le jeu.
2. Sauvegarde les fichiers:
   - `Wasteland 3_Data/sharedassets*.assets`
   - éventuellement `resources.assets`, `globalgamemanagers`, bundles liés.
3. Ouvre un fichier `sharedassetsX.assets` dans UABEA.
4. Filtre par type (`Texture2D`, `TextAsset`, `AudioClip`, etc.).
5. Exporte l'asset ciblé (dump/raw selon type).
6. Modifie le fichier exporté (éditeur image/texte adapté).
7. Réimporte dans UABEA (**Plugins / Edit / Import** selon type).
8. Sauvegarde un nouveau fichier puis remplace l'original.
9. Lance le jeu et vérifie en jeu.

## 4) Méthode de travail recommandée

- Modifier **un seul asset à la fois**.
- Noter dans un changelog perso:
  - fichier (`sharedassets12.assets`)
  - path ID / nom asset
  - type
  - ancienne valeur / nouvelle valeur.
- Tester entre chaque changement.

## 5) Limites fréquentes

- Certains contenus sont dans des bundles compressés/chiffrés.
- Certaines versions Unity/jeux demandent des type trees spécifiques.
- Une update du jeu peut casser un mod `sharedassets` (offsets/chunks modifiés).

## 6) Plan hybride conseillé pour ton besoin (reload à 0 PA)

Pour le **0 PA reload**, préfère BepInEx (logique gameplay).

Tu peux réserver `sharedassets` pour:
- UI/icônes du reload,
- textes descriptifs,
- feedback visuel/sonore.

## 7) Restauration rapide en cas de crash

- Remets les backups originaux.
- Vérifie l'intégrité des fichiers via Steam/GOG.
- Recommence avec une seule modif minimale.

