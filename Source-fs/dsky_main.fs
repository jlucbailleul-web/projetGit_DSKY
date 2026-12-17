

decimal

include 01-dsky_hardwares.fs
include 02-dsky_commandes.fs
include 03-dsky_vols.fs
include 04-dsky_interfaces.fs

\ cr ." [OK] Tous les modules AGC Apollo V02 sont charges."
\ cr ." Tapez 'dsky-session' pour demarrer l'ordinateur de bord." cr

\ --- VERIFICATION DWORD REGEDIT VIA OPEN-PIPE ---
create tampon-reg 512 chars allot

: verifier-regedit ( -- )
  tampon-reg 512 erase
\  s" reg query HKCU\\Console /v VirtualTerminalLevel" r/o open-pipe
  s" reg query 'HKCU\Console\E:_Forth_gForth_gforth_gforth.exe' /v VirtualTerminalLevel" r/o open-pipe
  if
    drop
    cr ." [NIET] IMPOSSIBLE D'INTERROGER REGEDIT !" cr
    abort
  then
  >R
  tampon-reg 512 R@ read-file throw       \ Empile le nombre exact d'octets lus (u)
  R> close-pipe throw drop               \ Ferme le tube proprement
  tampon-reg swap                        \ Pile : ( addr u )
  s" 0x1" search nip nip if              \ Verifie si la valeur DWORD est 0x0
    cr ." [OK] Autotest Regedit (DWORD = 0) : Tous les modules AGC Apollo V05 sont charges."
    cr ." Tapez 'dsky-session' pour demarrer l'ordinateur de bord." cr
  else
    cr ." [NIET] ERREUR REGEDIT (DWORD <> 0 ou absent) - ARRET DU SYSTEME !" cr
    abort
  then ;

\ verifier-regedit