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

: cmd-programme ( -- )
  cr s" PROG NUM : " saisir-code
  dup agc .prog !
  dup 01 = if drop sequence-decollage   exit then
  dup 60 = if drop sequence-alunissage exit then
      61 = if      sequence-retour          then 
;



  