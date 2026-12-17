\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================

\ --- 5. TABLE DE CORRESPONDANCE DES OPCODES [ VERB | NOUN | XT ] ---
create table-commandes
\  VERB   NOUN   ROUTINE (xt)
   16 ,   65 ,   ' cmd-heure-bg-on ,
   34 ,   00 ,   ' cmd-heure-bg-off ,
   06 ,   65 ,   ' cmd-heure ,
   06 ,   36 ,   ' cmd-date ,
   35 ,   00 ,   ' cmd-lamptest ,
   91 ,   00 ,   ' cmd-checksum ,
   37 ,   00 ,   ' cmd-programme ,
   90 ,   00 ,   ' cmd-surcharge ,
   05 ,   09 ,   ' cmd-lire-alarme ,
   99 ,   00 ,   ' cmd-rset ,
   21 ,   00 ,   ' cmd-mode-classique ,
   22 ,   00 ,   ' cmd-mode-compact ,  
   -1 ,   -1 ,   ' cmd-inconnue ,   \ Marqueur de fin de table (sentinelle)

\ Cablage 16/65,34/00 et zone de saisie !
   16 ,   65 ,   ' cmd-heure-bg-on ,
   06 ,   65 ,   ' cmd-heure ,
   34 ,   00 ,   ' cmd-heure-bg-off ,

   
\ Moteur de recherche dans la table (parcourt de 3 cellules en 3 cellules)
: executer-opcode ( verb noun -- )
  table-commandes               \ ( verb noun addr )
  begin
    dup @ -1 <>                 \ Tant que VERB <> -1
  while
    >R                          \ Sauvegarde addr sur R: -> Pile : ( v n )
    over R@ @ =                 \ Compare v avec VERB dans la table
    over R@ cell+ @ =           \ Compare n avec NOUN dans la table
    and if                      \ Si les deux correspondent :
      2drop                     \ Nettoie ( v n )
      R> 2 cells + @ execute    \ Recupere addr, lit le xt et l'execute !
      exit
    then
    R> 3 cells +                \ Sinon recupere addr et passe a la ligne suivante
  repeat
  nip nip                       \ Fin atteinte (-1) : nettoie ( v n )
  2 cells + @ execute           \ Execute cmd-inconnue !
;                               \ Execute cmd-inconnue !


\ --- 6. INTERFACE PRINCIPALE DSKY ---
: dsky ( -- )
  cr ." --- SIMULATEUR DSKY ---"
  cr s" VERB : " saisir-code  dup agc .verb !
  cr s" NOUN : " saisir-code  dup agc .noun !
  agc .verb @  agc .noun @  executer-opcode
  afficher-ecran 
;
  
: dsky-session ( -- )
 page
  ." === SESSION DSKY INTERACTIVE (Entrez VERB = 0 pour quitter) ==="
  begin
    horloge-active @ if 0 11 at-xy ."                                        " 0 11 at-xy else cr then
    0 curseur-x ! 11 curseur-y !
    s" VERB (0=quitter) : " saisir-code
    dup 0= if 0 horloge-active ! drop cr ." Fin de session DSKY." cr exit then
    dup agc .verb !
    horloge-active @ if 0 12 at-xy ."                                        " 0 12 at-xy else cr then
    0 curseur-x ! 12 curseur-y !
    s" NOUN : " saisir-code  dup agc .noun !
    agc .verb @  agc .noun @  executer-opcode
    horloge-active @ 0= if afficher-ecran then
  again  
;