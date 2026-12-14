# 4. Plan d'exécution

Légende : [x] fait, [ ] à faire.

## Phase 0 - Cadrage
- [x] Dossier relié au dépôt
- [x] Besoin et spécifications fonctionnelles validés
- [x] Spécifications techniques et plan validés

## Phase 1 - Socle du mod
- [x] Projet C#, compilation contre les DLL du jeu, `deploy.ps1`
- [x] Serveur WebSocket, fichier de port, télémétrie vide
- **Sortie** : le mod se charge dans KSP1 et le plugin s'y connecte

## Phase 2 - Lecture
- [x] Toutes les valeurs de la télémétrie
- **Sortie** : les touches et molettes affichent un vol réel

## Phase 3 - Commandes
- [x] Étage, décollage, poussée, RCS, SAS et modes, trains, lumières, groupes d'action
- [x] Warp, pause, vue, mode de vitesse, nœuds de manœuvre
- [x] Science et ressources
- [ ] Contrats (à essayer en carrière)
- **Sortie** : test en vol réussi

## Phase 4 - Plugin
- [x] Deux fichiers de port, `appsAvailable`, molette Warp
- [x] Faux jeu en mode KSP1
- **Sortie** : KSP1 et KSP2 fonctionnent avec les mêmes profils

## Phase 5 - Validation
- [ ] Bac à sable et carrière, Stream Deck + et 15 touches
- [ ] Non-régression KSP2

## Phase 6 - Publication
- [ ] README, `PROTOCOL.md`, zip du mod, release
- [ ] Mise à jour du plugin sur le Marketplace (description et visuels mentionnant KSP1)
