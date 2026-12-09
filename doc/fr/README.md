> [English version](../en/README.md)

# Kazo Droid : documentation

Kazo Droid (`ca.kazo.droid`) fait tourner Android dans Kazo OS. Le plan complet, ses décisions A1 à
A8 et les ADR 0001 à 0004 sont dans le dépôt Os-x86 :
[plan Android](https://github.com/Kazo-ca/Os-x86/blob/android/base/docs/fr/plan-android.md).
Ce dépôt ne fait que la partie « app ». Le moteur unkernel, l'import d'image, le réseau et la
session d'écran sont dans Os-x86 (chantiers 2 à 5).

## Décisions qui touchent ce dépôt (2026-12-08)

| Décision | Contenu |
| --- | --- |
| A1 | unkernel est un second moteur d'Os-x86 ; Kazo Droid est une app à part qui passe par `Ix86`. |
| A3 | Kazo n'héberge rien. L'app donne le lien de téléchargement, l'usager choisit le fichier au premier démarrage. |
| A4 | Le noyau wasm et le rendu GL sont dans la Feature Os-x86. Le paquet Android ne contient que `android.erofs` et son manifeste. |
| A5 | Un instantané est gardé après le premier démarrage. |
| A7 | Nom « Kazo Droid », identifiant `ca.kazo.droid`, dépôt `Kazo-ca/Os-App-Droid`. |
| A8 | La CI de ce dépôt construit le paquet Android et le publie dans ses releases GitHub, avec les sources. |

## Chantiers de ce dépôt (série `droid/base`)

| # | Chantier | Branche | Contenu | Fini quand |
| --- | --- | --- | --- | --- |
| 6 | Mise en place | `droid/1-setup` | Solution `Kazo.Droid`, manifeste `ca.kazo.droid`, fenêtre provisoire, fiche du Store, Kazo OS 3.6.1 | CI verte |
| 7 | Paquet Android | à venir | CI qui construit `android.erofs` depuis le projet wasmdroid épinglé (Linux, root, montages en boucle), publie le paquet `.x86pack` et les sources GPL | Paquet publié et vérifiable |
| 8 | App Kazo Droid | à venir | Assistant du premier démarrage, écran, toucher, boutons, son, `.apk` par double-clic, message dans les navigateurs non pris en charge | Android jusqu'à l'écran d'accueil ; un APK installé |
| 9 | Instantané | à venir | Avec Os-x86 : reprise de l'instantané au démarrage | Second démarrage en quelques secondes |
| 10 | Store | à venir | Fiche finale, captures, publication | App dans le Store |

Les chantiers 7 à 10 attendent les chantiers 2, 3 et 5 d'Os-x86.

## À savoir

- La fenêtre provisoire ne déclare pas encore sa dépendance à Os-x86. Os-x86 n'est pas dans le Store :
  une dépendance obligatoire ferait refuser l'app par l'hôte de développement et par le test court de
  la CI sur Kazo OS allégé (ADR 0248 de Kazo). Le chantier 8, qui appelle `Ix86`, ajoute la dépendance
  obligatoire à `ca.kazo.x86`, le sous-module `external/Os-x86` (sur `android/base`, même Kazo OS) et un
  hôte de développement avec la Feature, comme BoxedWine.
