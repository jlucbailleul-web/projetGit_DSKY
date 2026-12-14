\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================


defer afficher-ecran

: ecran-classique ( -- )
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
  cr ." +-------------------+" cr 
;


: ecran-compact ( -- )
  cr ." [P:" agc .prog @ 2 .r
  ."  V:" agc .verb @ 2 .r
  ."  N:" agc .noun @ 2 .r ." ] "
  ." R1:+" agc .r1 @ .registre
  ."  R2:+" agc .r2 @ .registre
  ."  R3:+" agc .r3 @ .registre
  agc .alarme @ 1 = if ."  [!] ALARM [!]" then cr 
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
  
: cmd-heure-live ( -- )
  page
  begin
    0 0 at-xy
	cr ." [MONITORING TEMPS REEL - Appuyez sur une touche pour stopper]"
    cmd-heure
    afficher-ecran
    1000 ms
    key?
  until
  key drop 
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