# 3. Spécifications techniques

Version 1 (2026-12-14). Les appels au jeu cités existent dans KSP 1.12.5 ou restent à confirmer ; aucun n'est encore testé en jeu.

## Architecture
```
KSP1 + mod ksp_streamdeck  <-- JSON / WebSocket, 127.0.0.1 -->  plugin Flight Program
```
Le protocole est celui du mod KSP2 (`PROTOCOL.md`), avec deux ajouts en télémétrie.

## Protocole : ajouts
| Champ | Contenu | Absent (KSP2) |
|---|---|---|
| `game` | `"ksp1"` | le jeu est KSP2 |
| `fuel`, `fuelMax` | carburant restant et capacité, en tonnes (envoyés aussi par le mod KSP2) | pourcentage seul si absents |
| `appsAvailable` | fenêtres ou actions utilisables, ex. `"research,resources"` | tout est utilisable |

Sur KSP1, `research` figure dans `apps` (touche allumée) quand des résultats sont à bord, et dans `appsAvailable` quand le vaisseau a un module scientifique ou des résultats. `{"cmd":"app","name":"research"}` lance alors les expériences ; `{"cmd":"scienceReset"}` les remet à zéro (`ResetExperiment`).

## Mod
- C#, cible .NET Framework 4.7.2, références aux DLL du jeu (mscorlib compris : aucun paquet à télécharger). Aucune dépendance à un autre mod.
- Point d'entrée : `KSPAddon` démarré au lancement du jeu et conservé entre les scènes (le serveur reste ouvert ; hors vol, `data` vaut `null`).
- Commandes mises en file, exécutées sur le thread principal d'Unity, liste blanche.
- KSP1 ne fournit pas Newtonsoft.Json : petit lecteur / écrivain JSON dans le mod.

| Fichier | Origine |
|---|---|
| `src/WebSocketServer.cs` | repris du mod KSP2 |
| `src/StreamDeckMod.cs` | repris et adapté (cycle de vie KSP1) |
| `src/GameBridge.cs` | réécrit (lecture) |
| `src/GameCommands.cs` | réécrit (commandes) |
| `src/Json.cs` | nouveau |
| `deploy.ps1` | repris et adapté (`GameData/ksp_streamdeck/`) |

## Port
Plage 8765-8774 puis port libre, comme KSP2. Le port ouvert est écrit dans `%LOCALAPPDATA%\ksp_streamdeck\port.txt`.

## Appels au jeu
| Fonction | Appel prévu |
|---|---|
| Vaisseau actif | `FlightGlobals.ActiveVessel` |
| Altitude, vitesses, cap | `Vessel.altitude`, `radarAltitude`, `srfSpeed`, `obt_speed`, `FlightGlobals.ship_heading` |
| Mode de vitesse | `FlightGlobals.speedDisplayMode`, `SetSpeedMode` |
| Orbite | `Vessel.orbit` : `ApA`, `PeA`, `timeToAp`, `timeToPe` |
| Delta-v | `Vessel.VesselDeltaV.TotalDeltaVActual` |
| Carburant | à calculer sur les ressources consommées par les moteurs |
| EC, MP | `Vessel.GetConnectedResourceTotals` |
| Étage | `StageManager.ActivateNextStage` |
| RCS, SAS, trains, lumières, groupes | `Vessel.ActionGroups` |
| Modes SAS | `Vessel.Autopilot` : `CanSetMode`, `SetMode` |
| Poussée | `FlightInputHandler.state` |
| Warp, pause | `TimeWarp`, `FlightDriver.SetPause` |
| Vue | `MapView.EnterMapView`, `ExitMapView` |
| Nœuds | `patchedConicSolver.maneuverNodes`, `ManeuverNode.RemoveSelf`, `TimeWarp.WarpTo` |
| Science | `ModuleScienceExperiment` non déployée et opérante : `DeployExperiment` |
| Contrats, ressources | `ContractsApp`, `ResourceDisplay` |

## Plugin
- Lit les deux fichiers de port, puis la plage habituelle.
- Touche App Bar : estompée, sans effet à l'appui, si son nom manque dans `appsAvailable`.
- Orientations SAS : avec `game = ksp1`, pas de bascule Up / Down / North / South en vue surface.
- Molette Warp : vérifier l'affichage avec le nombre de niveaux de KSP1.
- UUID inchangé : mise à jour du plugin existant.

## Tests
- Faux jeu en mode KSP1 pour le plugin.
- Script de test en vol adapté (celui utilisé pour KSP2), plus essais à la main : étage, décollage, science.
- En bac à sable puis en carrière.
- Non-régression sur KSP2.
