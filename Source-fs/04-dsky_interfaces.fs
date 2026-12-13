\ ==============================================================================
\ SIMULATEUR DSKY APOLLO (AGC) EN GFORTH - AVEC SEQUENCE D'ALUNISSAGE P60 -> P64
\ ==============================================================================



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