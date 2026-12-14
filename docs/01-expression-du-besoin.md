# 1. Expression du besoin

Version 1 (2026-12-14).

## Contexte
- Le Stream Deck pilote déjà **KSP2 Redux** grâce au mod `ksp2_streamdeck` et au plugin **Flight Program**.
- On veut la même chose sur **Kerbal Space Program 1** (version Steam 1.12.5).

## Besoin
Voir les informations de vol et agir sur le jeu depuis le Stream Deck (+ et 15 touches), **avec le même plugin** et les mêmes touches que sur KSP2, dans la mesure où KSP1 le permet.

## Objectifs
| # | Objectif | Priorité |
|---|---|---|
| O1 | Reprendre un maximum de ce qui existe pour KSP2 (protocole, visuels, touches, molettes) | Haute |
| O2 | Nouveau mod KSP1 parlant le même protocole | Haute |
| O3 | Adapter le plugin seulement là où les deux jeux diffèrent | Haute |
| O4 | Publier le mod (dépôt public) et mettre à jour le plugin | Moyenne |

## Fonctions

« Présent » : les éléments nécessaires ont été trouvés dans le code de KSP 1.12.5. **Rien n'est encore testé en jeu.**

| Fonction (comme sur KSP2) | Sur KSP1 | Remarque |
|---|---|---|
| Altitude (sol / mer), vitesses, cap | Présent | Règle de bascule automatique à vérifier |
| Changement du mode de vitesse (orbite, surface, cible) | Présent | |
| Apoapsis, périapsis et temps restants | Présent | |
| Delta-v, carburant | Présent | Le pourcentage de carburant est à calculer |
| Électricité (EC), monopropergol (MP) | Présent | |
| Étage suivant, décollage | Présent | |
| RCS, trains, lumières | Présent | |
| Groupes d'action 1 à 10 | Présent | |
| Poussée | Présent | |
| SAS et ses modes | Présent | Pas de Up / Down / North / South en vue surface |
| Accélération du temps, pause | Présent | KSP1 n'a pas le même nombre de niveaux de warp |
| Vue vol / carte | Présent | |
| Nœud de manœuvre : temps, delta-v, warp, suppression | Présent | |
| Fenêtre des ressources | Présent, différente | Liste des ressources de KSP1 |
| Suivi de mission | Différent | L'équivalent est la fenêtre des contrats (mode carrière) |
| Inventaire de recherche | Remplacé par **lancer la science** | La touche lance les expériences des modules scientifiques du vaisseau |

En mode carrière, KSP1 verrouille au début certaines fonctions (modes SAS selon le pilote ou la sonde, nœuds de manœuvre selon les bâtiments) : les touches doivent alors apparaître indisponibles.

## Contraintes
- Tout reste en local (`127.0.0.1`).
- Le mod s'ajoute dans `GameData/` et se retire en supprimant son dossier.
- Le mod ne dépend d'aucun autre mod.
- Le fonctionnement avec KSP2 ne doit pas changer.

## Hors périmètre
- Versions de KSP1 antérieures à 1.12.
- Construction de vaisseau (VAB, SPH), pilotage des axes, caméra.

## Décisions
- 2026-12-14 : sur KSP1, la touche « Research Inventory » lance la science du vaisseau, sans groupe d'action à régler.

## Critères de réussite
- Les touches fonctionnelles sur KSP2 le sont sur KSP1, hors écarts listés ci-dessus.
- Le plugin reconnaît seul le jeu lancé, sans réglage.
