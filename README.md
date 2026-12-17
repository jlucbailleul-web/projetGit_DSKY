
<p align="center">
   <img src="Docs/apollo11-logo.png" alt="Écusson Mission Apollo 11" width="180">
</p>


# Simulateur DSKY Apollo (AGC) en Gforth

Simulation interactive de l'interface **DSKY** (*Display and Keyboard*) de l'ordinateur de bord du programme Apollo (**Apollo Guidance Computer**), développée en **Gforth**.

## Structure du dépôt

* **`Source-fs/GForth_DSKY_V01.fs`** : Code source complet du simulateur en Gforth.
* **`Docs/Doc_LienURL_AGS_DSKY.txt`** : Liens et documentation technique autour du simulateur DSKY / AGS.
* **`EmulateurDSKY/Agc_Apollo.rar`** : Archive de référence du simulateur AGC Apollo.

## Fonctionnalités implémentées

* **Architecture orientée données (`CREATE ... DOES>`)** : Modélisation complète des registres matériels (`PROG`, `VERB`, `NOUN`, `R1`, `R2`, `R3`, voyant d'alarme) en mémoire.
* **Décodeur d'opcodes (`jump-table`)** : Table de vecteurs d'exécution (`xt`) permettant un routage rapide des commandes.
* **Gestion native de la base Octale (`BASE`)** : Calcul de somme de contrôle (*Checksum* 15 bits) sur une mémoire simulée (*Core Rope*) avec *Bugger Word*.
* **Séquences de vol automatisées** :
  * **Alunissage (`PROG 60` -> `PROG 64`)** : Descente propulsée du module lunaire jusqu'au *Contact Light*.
  * **Retour sur Terre (`PROG 61` -> `PROG 67`)** : Rentrée atmosphérique, pic thermique et amerrissage (*Splashdown*).
* **Gestion des alarmes Apollo 11 (`1202` / `1201`)** : Simulation de surcharge de l'Executive, lecture octale (`VERB 05 NOUN 09`) et acquittement (`RSET`).

## Utilisation

Ouvrir Gforth à la racine du projet et exécuter :

```forth
include Source-fs/GForth_DSKY_V01.fs
dsky-session
```

| VERB | NOUN | Action |
| :--- | :--- | :--- |
| **`16`** | **`65`** | Affiche l'heure système (Heures, Minutes, Secondes) |
| **`06`** | **`36`** | Affiche la date système (Jour, Mois, Année) |
| **`35`** | **`00`** | Test des voyants et afficheurs (`+88888`) |
| **`91`** | **`00`** | Contrôle d'intégrité mémoire en octal (*Core Rope Checksum*) |
| **`37`** | **`00`** | Sélection de programme (`60` = Alunissage, `61` = Retour sur Terre) |
| **`90`** | **`00`** | Simule une surcharge radar (Alarmes `1202` / `1201`) |
| **`05`** | **`09`** | Affiche les codes d'alarme en octal |
| **`99`** | **`00`** | Acquitte l'alarme active (`RSET`) |
| **`00`** | — | Quitte la session interactive |


## Structure du dépôt (Architecture Modulaire V02)

* **`Source-fs/dsky_main.fs`** : Point d'entrée principal chargeant les modules.
* **`Source-fs/01-dsky_hardwares.fs`** : Structure `agc`, mémoire *Core Rope* octale et outils d'affichage.
* **`Source-fs/02-dsky_commandes.fs`** : Routines système (horloge, date, checksum `V91`, alarmes `1201`/`1202`, `RSET`).
* **`Source-fs/03-dsky_vols.fs`** : Séquences spatiales automatisées (`P01->P11` Décollage, `P60->P64` Alunissage, `P61->P67` Retour).
* **`Source-fs/04-dsky_interfaces.fs`** : Décodeur d'opcodes (`jump-table`) et session interactive (`dsky-session`).


#Contenu complet du README.md mis à jour (V03)

Nouveautés V03 intégrées : 
Décodeur 100 % piloté par table table-commandes, Horloge temps réel fixe 0 0 at-xy et Pilotage Manuel d'alunissage PROG 66) :


# Simulateur DSKY Apollo (AGC) en Gforth (V05)

Simulateur interactif de l'ordinateur de bord **AGC / DSKY** des missions Apollo développé en **Gforth**.

## Architecture Modulaire (`Source-fs/`)

* **`dsky_main.fs`** : Point d'entrée principal chargeant les 4 modules.
* **`01-dsky_hardwares.fs`** : Structure `agc`, mémoire octale, ordonnanceur coopératif (`pause`) et saisie non bloquante.
* **`02-dsky_commandes.fs`** : Affichage polymorphe (`DEFER` / `IS`), horloge temps réel en arrière-plan, checksum `V91`, alarmes `1201`/`1202` et `RSET`.
* **`03-dsky_vols.fs`** : Séquences spatiales (`P01->P11` Décollage Saturn V, `P60->P64` Alunissage auto, `P66` Pilotage manuel, `P61->P67` Retour Terre).
* **`04-dsky_interfaces.fs`** : Décodeur d'opcodes 100 % piloté par table (`table-commandes`) et boucle interactive (`dsky-session`).

## Commandes DSKY principales

### Aperçu du simulateur en action (Mode Phosphore)

<p align="center">
  <img src="Docs/DSKY_Ecran_1665_3400.png" alt="Écran horloge VERB 16 NOUN 65 puis VERB 34 NOUN 00" width="600">
</p>

* **`VERB 16 NOUN 65`** : Lancer l'horloge temps réel en arrière-plan (multitâche coopératif).
* **`VERB 34 NOUN 00`** : Arrêter le monitoring en arrière-plan.
* **`VERB 21` / `VERB 22` (`NOUN 00`)** : Basculer entre l'affichage Classique et l'affichage Compact.
* **`VERB 37 NOUN 00`** : Sélectionner un programme de vol (`01` Décollage, `60` Lune auto, `66` Lune manuel, `61` Retour Terre).
* **`VERB 90` / `05 09` / `99` (`NOUN 00`)** : Simuler, lire et acquitter (`RSET`) les alarmes `1202` / `1201`.

## Genèse & Crédits

Projet conçu, structuré et testé par **Jean-Luc Bailleul (`jlucbailleul-web`)** en binôme de programmation assistée avec l'IA **Gemini (Google)**, dans une démarche d'exploration pédagogique du langage Forth et de l'informatique spatiale Apollo


