\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================






\ --- 4. SEQUENCE D'ALUNISSAGE AUTOMATISEE (P60 -> P61 -> P62 -> P63 -> P64) ---
\ R1 = Altitude (metres) | R2 = Vitesse descente (m/s) | R3 = Carburant (%)

: maj-telemetrie ( alt vit carb prog -- )
  agc .prog !  agc .r3 !  agc .r2 !  agc .r1 !
  afficher-ecran
  1200 ms ;

: sequence-alunissage ( -- )
  16 agc .verb !  68 agc .noun !  \ Mode Monitoring Descente (V16 N68)
  cr ." >>> P60 : INITIALISATION DESCENTE PROPULSEE <<<"
  15000 150 100 60 maj-telemetrie

  cr ." >>> P61 : ALLUMAGE MOTEUR & FREINAGE ORBITAL <<<"
  10000 110  82 61 maj-telemetrie

  cr ." >>> P62 : CONTROLE D'ATTITUDE & TRAJECTOIRE <<<"
   5000  65  60 62 maj-telemetrie

  cr ." >>> P63 : PHASE DE FREINAGE FINAL (BRAKING) <<<"
   1200  25  35 63 maj-telemetrie
    300   8  18 63 maj-telemetrie

  cr ." >>> P64 : APPROCHE FINALE & BASCULEMENT VERTICAL <<<"
     50   3  10 64 maj-telemetrie
     10   1   7 64 maj-telemetrie
      0   0   5 64 maj-telemetrie
  cr ." *** CONTACT LIGHT ! ENGINE STOP ! THE EAGLE HAS LANDED ! ***" cr ;

\ --- SEQUENCE DE RETOUR SUR TERRE (P61 -> P67 SPLASHDOWN) ---
\ R1 = Altitude (km) | R2 = Vitesse (m/s) | R3 = Bouclier thermique (degres C)

: sequence-retour ( -- )
  16 agc .verb !  62 agc .noun !  \ Mode Monitoring Rentree (V16 N62)
  cr ." >>> P61 : SEPARATION MODULE DE SERVICE & ORIENTATION BOUCLIER <<<"
  120 11000  20 61 maj-telemetrie

  cr ." >>> P62 : INTERFACE ATMOSPHERIQUE (ENTRY INTERFACE) <<<"
   80  9500 850 62 maj-telemetrie

  cr ." >>> P63 : PIC DE CHALEUR & FREINAGE ATMOSPHERIQUE <<<"
   45  4200 2750 63 maj-telemetrie

  cr ." >>> P64 : DESCENTE SUBSONIQUE & STABILISATION <<<"
   10   320 600 64 maj-telemetrie

  cr ." >>> P67 : OUVERTURE PARACHUTES & AMERRISSAGE (SPLASHDOWN) <<<"
    3    85 120 67 maj-telemetrie
    0     0  35 67 maj-telemetrie
  cr ." *** SPLASHDOWN ! WELCOME BACK TO EARTH, APOLLO ! ***" cr ;

\ --- SEQUENCE DE DECOLLAGE SATURN V (P01 -> P02 -> P11 ORBITE) ---
\ R1 = Vitesse inertielle (m/s) | R2 = Vitesse verticale (m/s) | R3 = Altitude (km)

: sequence-decollage ( -- )
  06 agc .verb !  62 agc .noun !
  cr ." >>> P01 : INITIALISATION & ALIGNEMENT IMU SUR PAS DE TIR <<<"
  0 0 0 01 maj-telemetrie

  cr ." >>> P02 : GYROCOMPASSING - ATTENTE SIGNAL PHYSIQUE DECOLLAGE <<<"
  0 0 0 02 maj-telemetrie
  cr ." [!] Appuyez sur une touche pour mettre a feu Saturn V (Liftoff)..."
  key drop

  16 agc .verb !  62 agc .noun !
  cr ." >>> LIFTOFF DETECTE ! BASCULEMENT AUTOMATIQUE P02 -> P11 <<<"
  1200  450  35 11 maj-telemetrie
  4500  820 110 11 maj-telemetrie
  7800    0 185 11 maj-telemetrie
  cr ." *** ORBITE TERRESTRE ATTEINTE (185 KM - 7800 M/S) ! ***" cr ;

\ --- SEQUENCE D'ALUNISSAGE MANUEL INTERACTIF (PROG 66) ---
\ R1 = Altitude (m) | R2 = Vitesse de chute (m/s) | R3 = Carburant

variable alt-lm   variable vit-lm   variable carb-lm

: lire-poussee ( -- p )
  carb-lm @ 0 <= if
    cr ." [!] RESERVOIRS VIDES ! CHUTE LIBRE..." 800 ms 0 exit
  then
  cr s" Poussee moteur (0=coupe, 2=stationnaire, 9=max) : "
  saisir-code
  0 max 9 min                     \ Borne entre 0 et 9
  carb-lm @ min 
  carb-lm @ 30 <= if
  cr ." [!] ALERTE CARBURANT : LOW LEVEL (Moins de 30 unites) !"
  then
;                 \ Limite au carburant restant

: pilotage-manuel ( -- )
  16 agc .verb !  68 agc .noun !  66 agc .prog !
  500 alt-lm !  40 vit-lm !  150 carb-lm !
  page
  begin
    0 0 at-xy
    ." === PROG 66 : PILOTAGE MANUEL MODULE LUNAIRE (Cible: Vitesse <= 5 m/s) ==="
    alt-lm @ agc .r1 !
    vit-lm @ 0 max agc .r2 !
    carb-lm @ agc .r3 !
    afficher-ecran
    alt-lm @ 0 >
  while
    lire-poussee                  \ Lit la poussee (p)
    dup negate carb-lm +!         \ Consomme le carburant (-p)
    2 swap - vit-lm +!            \ Nouvelle vitesse = vitesse + 2 (gravite) - poussee
    vit-lm @ negate alt-lm +!     \ Nouvelle altitude = altitude - vitesse
    alt-lm @ 0 < if 0 alt-lm ! then
  repeat
  \ Affichage final au contact du sol
  0 0 at-xy
  ." === PROG 66 : CONTACT LUNAIRE !                                         ==="
  0 agc .r1 !  vit-lm @ 0 max agc .r2 !  carb-lm @ agc .r3 !
  afficher-ecran
  vit-lm @ 5 <= if
    cr ." *** CONTACT LIGHT ! ALUNISSAGE REUSSI EN DOUCEUR (" vit-lm @ . ." m/s) ! ***"
  else
    cr ." *** CRASH LUNAIRE ! VITESSE TROP ELEVEE (" vit-lm @ . ." m/s) ! ***"
  then cr 
;



: cmd-programme ( -- )
  0 horloge-active !
  cr s" PROG NUM : " saisir-code
  dup agc .prog !
  dup 01 = if drop sequence-decollage  exit then
  dup 60 = if drop sequence-alunissage exit then
  dup 61 = if drop sequence-retour     exit then 
      66 = if      pilotage-manuel          then  
;



  