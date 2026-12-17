\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================

decimal
require tasker.fs

64 64 newtask constant tache-horloge
variable horloge-active   0 horloge-active !


defer afficher-ecran

: ecran-classique ( -- )
  cr ." +-------------------+"
  agc .alarme @ 1 = if
    cr ." | " couleur-rouge ." [!] PROG ALARM [!]" couleur-reset ." |"
  else
    cr ." |   STATUS : " couleur-vert ." NOMINAL" couleur-reset ." |"
  then
  cr ." | PROG : " couleur-vert agc .prog @ 2 .r couleur-reset ."         |"
  cr ." | VERB : " couleur-vert agc .verb @ 2 .r couleur-reset
     ."  NOUN: " couleur-vert agc .noun @ 2 .r couleur-reset ." |"
  cr ." +-------------------+"
  cr ." | R1 : " couleur-vert ." +" agc .r1 @ .registre couleur-reset ."       |"
  cr ." | R2 : " couleur-vert ." +" agc .r2 @ .registre couleur-reset ."       |"
  cr ." | R3 : " couleur-vert ." +" agc .r3 @ .registre couleur-reset ."       |"
  cr ." +-------------------+" cr 
;


: ecran-compact ( -- )
  cr ." [P:" couleur-vert agc .prog @ 2 .r couleur-reset
  ."  V:" couleur-vert agc .verb @ 2 .r couleur-reset
  ."  N:" couleur-vert agc .noun @ 2 .r couleur-reset ." ] "
  ." R1:" couleur-vert ." +" agc .r1 @ .registre couleur-reset
  ."  R2:" couleur-vert ." +" agc .r2 @ .registre couleur-reset
  ."  R3:" couleur-vert ." +" agc .r3 @ .registre couleur-reset
  agc .alarme @ 1 = if couleur-rouge ."  [!] ALARM [!]" couleur-reset then cr 
;


\ Branchement par defaut sur l'ecran classique 
' ecran-classique is afficher-ecran

\ Commandes DSKY pour changer d'ecran a chaud :
: cmd-mode-classique ( -- )
  ['] ecran-classique is afficher-ecran
  cr ." >>> AFFICHAGE : MODE CLASSIQUE ACTIVE <<<" 
;

: cmd-mode-compact ( -- )
  ['] ecran-compact is afficher-ecran
  cr ." >>> AFFICHAGE : MODE COMPACT TELEMETRIE ACTIVE <<<" 
;

\ --- 3. COMMANDES DSKY CLASSIQUES ---
: cmd-inconnue ( -- )
  cr ." OPR ERR (Commande inconnue)" cr ;

: cmd-heure ( -- )
  time&date 2drop drop
  agc .r1 !  agc .r2 !  agc .r3 ! ;
  
/ : cmd-heure-live ( -- )
/  page
 / begin
/    0 0 at-xy
/	cr ." [MONITORING TEMPS REEL - Appuyez sur une touche pour stopper]"
/    cmd-heure
/    afficher-ecran
/    1000 ms
/    key?
/  until
/  key drop 
/ ;


: job-horloge ( -- )
  horloge-active @ if
    cmd-heure
    0 0 at-xy
    ." [MONITORING V16 N65 EN ARRIERE-PLAN - Tapez VERB 34 pour stopper]"
    afficher-ecran
    curseur-x @ curseur-y @ at-xy
  then 
;

' job-horloge is tache-fond

: cmd-heure-bg-on ( -- )
  page
  1 horloge-active !
  0 11 at-xy 
;

: cmd-heure-bg-off ( -- )
  0 horloge-active !
  0 11 at-xy ." >>> MONITORING ARRIERE-PLAN ARRETE (V34) <<<     
;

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