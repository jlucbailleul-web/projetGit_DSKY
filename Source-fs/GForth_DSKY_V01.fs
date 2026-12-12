forth
\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================
decimal

\ --- 1. STRUCTURES & MEMOIRE ---
: field ( offset taille -- nouvel-offset )
  create over , +
  does> ( addr-base -- addr-champ ) @ + ;

0
1 cells field .prog
1 cells field .verb
1 cells field .noun
1 cells field .r1
1 cells field .r2
1 cells field .r3
1 cells field .alarme     \ Nouveau champ : 0 = OK, 1 = Alarme active !
constant TailleDSKY

create agc TailleDSKY allot
agc TailleDSKY erase

create tampon 16 chars allot
 
8 base !

create core-rope
 
    00003 ,  12345 ,  00001 ,  01472 ,
    00000 ,  00000 ,  00000 ,  63734 ,
  decimal

\ --- 2. OUTILS D'AFFICHAGE & SAISIE ---
: saisir-code ( c-addr u -- n )
  type
  tampon 16 accept
  tampon swap s>number? if d>s else 2drop -1 then ;

: .dsky ( n -- )
  s>d <# # # # # # #> type ;

: .octal-dsky ( n -- )
  base @ >R 8 base ! .dsky R> base ! ;

: .registre ( n -- )
  agc .verb @ 05 = if .octal-dsky else .dsky then ;

: afficher-ecran ( -- )
  cr ." +-------------------+"
    agc .alarme @ 1 = if
      cr ." | [!] PROG ALARM [!]|"
    else
      cr ." |   STATUS : NOMINAL|"
  then	  
  cr ." | PROG : " agc .prog @ 2 .r ."         |"
  cr ." | VERB : " agc .verb @ 2 .r ."  NOUN: " agc .noun @ 2 .r ." |"
  cr ." +-------------------+"
  cr ." | R1 : +" agc .r1 @ .registre ."       |"
  cr ." | R2 : +" agc .r2 @ .registre ."       |"
  cr ." | R3 : +" agc .r3 @ .registre ."       |"
  cr ." +-------------------+" cr ;

\ --- 3. COMMANDES DSKY CLASSIQUES ---
: cmd-inconnue ( -- )
  cr ." OPR ERR (Commande inconnue)" cr ;

: cmd-heure ( -- )
  time&date 2drop drop
  agc .r1 !  agc .r2 !  agc .r3 ! ;

: cmd-date ( -- )
  time&date
  agc .r3 !  agc .r2 !  agc .r1 !
  2drop drop ;

: cmd-lamptest ( -- )
  88 agc .prog !  88 agc .verb !  88 agc .noun !
  88888 agc .r1 !  88888 agc .r2 !  88888 agc .r3 ! ;

: cmd-checksum ( -- )
  0
  8 0 ?DO core-rope I cells + @ + LOOP
  $7FFF and
  agc .r1 !  
  0 agc .r2 !
  core-rope 7 Cells + agc .r3 ! 
  5 agc .Verb !
  1 agc .Noun ! 
  ;
  
: cmd-surcharge ( -- )
  1 agc .alarme !
  cr ." *** [ALERTE EXECUTIVE] SURCHARGE RADAR : ALARMES 1202 / 1201 ***" ;

: cmd-lire-alarme ( -- )
  5 agc .verb !  11 agc .noun !
  [ 8 base ! ] 01202 [ decimal ] agc .r1 !
  [ 8 base ! ] 01201 [ decimal ] agc .r2 !
  00000 agc .r3 !
 ;

: cmd-rset ( -- )
  0 agc .alarme !
  0 agc .r1 !  0 agc .r2 !  0 agc .r3 !
  cr ." >>> RSET : ALARME ACQUITTEE - REDEMARRAGE EXECUTIVE OK <<<" 
;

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
&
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



: cmd-programme ( -- )
  cr s" PROG NUM : " saisir-code
  dup agc .prog !
  dup 60 = if drop sequence-alunissage exit then 
       61 = if     sequence-retour then ;
  
  
\ --- 5. DECODEUR D'OPCODES (JUMP-TABLE) ---
: jump-table ( n -- )
  create 0 ?DO ['] cmd-inconnue , LOOP
  does> ( index pfa -- ) swap cells + @ execute ;

9 jump-table actions-dsky

: enreg-actions ( xt index -- )
  cells ['] actions-dsky >body + ! ;

\ >>> CES 8 LIGNES SONT ICI (EN DEHORS DE TOUTE DEFINITION : ... ;) <<<

' cmd-heure     1 enreg-actions
' cmd-date      2 enreg-actions
' cmd-lamptest  3 enreg-actions
' cmd-checksum  4 enreg-actions
' cmd-programme 5 enreg-actions
' cmd-surcharge   6 enreg-actions
' cmd-lire-alarme 7 enreg-actions
' cmd-rset        8 enreg-actions

\ --- 6. INTERFACE PRINCIPALE DSKY ---
: dsky ( -- )
  cr ." --- SIMULATEUR DSKY ---"
  cr s" VERB : " saisir-code  dup agc .verb !
  cr s" NOUN : " saisir-code  dup agc .noun !
  2dup 65 = swap 16 = and if 2drop 1 else
  2dup 36 = swap 06 = and if 2drop 2 else
  2dup 00 = swap 35 = and if 2drop 3 else
  2dup 00 = swap 91 = and if 2drop 4 else
  2dup 00 = swap 37 = and if 2drop 5 else
  2dup 00 = swap 90 = and if 2drop 6 else
  2dup 09 = swap 05 = and if 2drop 7 else
  2dup 00 = swap 99 = and if 2drop 8 else

  2drop 0 then then then then then then then then 
  actions-dsky
  afficher-ecran ;
  
: dsky-session ( -- )
  cr ." === SESSION DSKY INTERACTIVE (Entrez VERB = 0 pour quitter) ==="
  begin
    cr s" VERB (0=quitter) : " saisir-code
    dup 0= if drop cr ." Fin de session DSKY." cr exit then
    dup agc .verb !
    cr s" NOUN : " saisir-code  dup agc .noun !
    2dup 65 = swap 16 = and if 2drop 1 else
    2dup 36 = swap 06 = and if 2drop 2 else
    2dup 00 = swap 35 = and if 2drop 3 else
    2dup 00 = swap 91 = and if 2drop 4 else
    2dup 00 = swap 37 = and if 2drop 5 else
	2dup 00 = swap 90 = and if 2drop 6 else
    2dup 09 = swap 05 = and if 2drop 7 else
    2dup 00 = swap 99 = and if 2drop 8 else
    2drop 0 then then then then then then then then 
    actions-dsky
    afficher-ecran
  again ;