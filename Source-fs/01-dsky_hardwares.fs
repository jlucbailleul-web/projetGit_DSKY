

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
  agc .verb @ 05 = if .octal-dsky else .dsky then 
;


\ --- OUTILS COULEUR ANSI VIA SYSTEM (CONTOURNE LE FILTRE CYGWIN DE GFORTH) ---
\ : couleur-vert  ( -- )  s" printf '\033[92m'" system ;
\ : couleur-jaune ( -- )  s" printf '\033[93m'" system ;
\ : couleur-rouge ( -- )  s" printf '\033[91m'" system ;
\ : couleur-reset ( -- )  s" printf '\033[0m'"  system ;

\ --- OUTILS COULEUR (DESACTIVES POUR COMPATIBILITE GFORTH 0.7.0 WINDOWS) ---
: couleur-vert  ( -- ) ;
: couleur-jaune ( -- ) ;
: couleur-rouge ( -- ) ;
: couleur-reset ( -- ) ;