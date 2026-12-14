# 2. Spécifications fonctionnelles

Version 1 (2026-12-14), validée. F2 modifiée après essai en jeu.

## Principe
Sur KSP1, les touches et les molettes se comportent **comme sur KSP2** (plugin Flight Program, version 0.3) : mêmes visuels, mêmes gestes, mêmes libellés anglais, Stream Deck + et 15 touches. Seuls les écarts ci-dessous diffèrent.

## F1. Détection du jeu
- Le plugin se connecte seul au jeu lancé, KSP1 ou KSP2, sans réglage.
- Les profils existants servent pour les deux jeux.
- Sans jeu ou sans vaisseau actif : touches estompées, comme aujourd'hui.

## F2. Touche « Research Inventory » : lancer la science
La touche s'allume quand des résultats scientifiques sont à bord du vaisseau.

| Situation | Comportement |
|---|---|
| Module scientifique, aucun résultat à bord | Touche éteinte ; un appui lance **toutes** les expériences disponibles |
| Résultats à bord | Touche **allumée** ; un appui lance les expériences encore disponibles, sinon rien |
| Aucun module scientifique ni résultat | Touche estompée ; un appui ne fait rien |

- Appui court : lance la science (au relâchement). **Maintien de 3 secondes**, pendant lesquelles toute la case se remplit de vert de gauche à droite (liseré bleu conservé) (quand des résultats sont à bord) : remet à zéro les expériences, comme le bouton « Reset » des modules ; leurs résultats sont **jetés**. Les modules hors service (il faut un scientifique) restent tels quels.
- Sont concernés les modules du vaisseau qui portent une expérience, y compris le rapport d'équipage d'une capsule.
- Le jeu affiche ses fenêtres de résultats ; garder, transmettre ou jeter les données se fait dans le jeu.
- Une expérience à usage unique déjà utilisée n'est pas relancée.
- Les sorties extravéhiculaires (rapport, échantillons) sont hors périmètre.

## F3. Touche « Mission Tracker » : contrats
Ouvre ou ferme la fenêtre des contrats. Estompée quand le jeu n'en propose pas (hors mode carrière).

## F4. Touche « Resource Manager »
Ouvre ou ferme la fenêtre des ressources de KSP1. Estompée si le jeu refuse.

## F4b. Affichage « Fuel » (KSP1 et KSP2)
Nouveau choix des affichages, en touche et en molette : titre `FUEL`, jauge verte (rouge sous 20 %), quantité restante / capacité en tonnes, pour les ergols des moteurs de tout le vaisseau.

## F5. SAS et orientations
Mêmes touches. Un mode refusé par le jeu (pilote, sonde, pas de cible, pas de nœud) est estompé. Les directions Up, Down, North et South n'existent pas dans KSP1 : les touches Normal, Anti-normal et Radial gardent leur libellé et leur mode, quel que soit le mode de vitesse.

## F6. Accélération du temps
KSP1 a moins de niveaux que KSP2 : la molette affiche le nombre de niveaux du jeu en cours.

## F7. Mode carrière
Une fonction pas encore débloquée (mode SAS, nœud de manœuvre, groupes d'action) donne une touche estompée, jamais une erreur.

## À vérifier en jeu avant de figer
- Bascule automatique de l'altitude et de la vitesse.
- Enchaînement des fenêtres de résultats quand plusieurs expériences sont lancées.
- Lancement de la science en bac à sable.
