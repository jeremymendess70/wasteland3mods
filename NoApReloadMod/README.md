# No AP Reload (Wasteland 3, BepInEx IL2CPP)

Ce dossier contient un **starter mod** pour Wasteland 3 avec BepInEx (Unity IL2CPP).

## Objectif

Forcer le coût en PA (Action Points) du rechargement à `0`.

## Prérequis

- Wasteland 3 (version Steam/GOG)
- BepInEx pour Unity IL2CPP installé dans le dossier du jeu
- .NET SDK (pour compiler)

## Arborescence

- `src/NoApReloadPlugin.cs` : plugin BepInEx + patch Harmony

## Comment adapter le patch au vrai code du jeu

Sur IL2CPP, les noms de méthodes peuvent varier selon les builds. Le code fourni inclut **plusieurs cibles candidates** (`GetReloadAPCost`, `GetReloadActionPointCost`, `CanReload`, etc.).

1. Lance le jeu une première fois avec BepInEx pour générer les interop assemblies.
2. Ouvre les assemblies du jeu avec dnSpyEx/ILSpy.
3. Cherche les types liés aux armes et au rechargement (`Weapon`, `Attack`, `Reload`).
4. Remplace les `TargetMethod()` candidats par les noms exacts trouvés.
5. Recompile et copie le DLL du mod dans `BepInEx/plugins`.

## Build rapide

```bash
# depuis NoApReloadMod
# adapter les chemins NuGet/refs selon ton setup

dotnet build -c Release
```

Le DLL compilé sera sous `bin/Release/...` puis à copier dans `BepInEx/plugins`.

## Notes de debug

- Logs BepInEx: `BepInEx/LogOutput.log`
- Le plugin logge les patchs appliqués au démarrage.


## Alternative: mod via sharedassets

Si tu veux modifier directement les fichiers Unity (`sharedassets*.assets`), j'ai ajouté un guide dédié:

- `SHAREDASSETS_GUIDE_FR.md`

Utilise cette voie surtout pour le contenu statique (assets visuels/texte). Pour ton besoin *reload = 0 PA*, garde de préférence la voie BepInEx/Harmony.
