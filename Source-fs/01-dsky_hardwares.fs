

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
 
variable curseur-x
variable curseur-y


defer tache-fond   ' noop is tache-fond

variable curseur-x
variable curseur-y
variable dernier-tick   0 dernier-tick !

: pause ( -- )
  time&date 2drop 2drop drop    \ Ne garde que les secondes (0..59) !
  dup dernier-tick @ <> if      \ Une nouvelle seconde s'est-elle ecoulee ?
    dernier-tick !
    tache-fond                  \ Execute la tache d'arriere-plan !
  else
    drop
  then 
;
 

\ --- 2. OUTILS D'AFFICHAGE & SAISIE ---
\ : saisir-code ( c-addr u -- n )   \ Remplacé par saisir code compatible multitâche
\  type
\  tampon 16 accept
\  tampon swap s>number? if d>s else 2drop -1 then ;

: saisir-code ( c-addr u -- n )
  dup curseur-x !  
  type
  0 0                              \ ( acc nb-chiffres )
  begin
    pause                          \ Passe le relais a la tache d'arriere-plan !
    key? if
      key
      dup 13 = over 10 = or if     \ Touche Entree ?
        drop
        0= if drop -1 then         \ Si aucun chiffre tape, renvoie -1
        exit
      then
      dup 8 = over 127 = or if     \ Touche Backspace (effacer) ?
        drop dup 0 > if
          8 emit 32 emit 8 emit
          1- swap 10 / swap
        then
      else
        dup [char] 0 >= over [char] 9 <= and if
          dup emit
		  1 curseur-x +!
          [char] 0 - >R swap 10 * R> + swap 1+
        else
          drop
        then
      then
    then
    20 ms
  again 
;
  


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