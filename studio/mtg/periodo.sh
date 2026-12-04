#!/bin/bash
# Scarica LI-2-LFL dal giorno DA al giorno A (escluso), ogni giorno in 4 parti da 6 ore in parallelo, lo riassume e
# cancella i file grezzi. Uso: periodo.sh AAAA-MM-GG AAAA-MM-GG
set -u
C=EO:EUM:DAT:0691; d=$1; fine=$2
mkdir -p uscita
eumdac auth > /dev/null 2>&1 || { echo "::error::autenticazione EUMDAC non riuscita"; exit 1; }
while [ "$d" != "$fine" ]; do
  rm -rf grezzi && mkdir grezzi
  for h in 00 06 12 18; do
    (
      s="${d}T$h:00"; e=$(date -u -d "$d $h:00 +6 hours" +%Y-%m-%dT%H:%M)
      for tentativo in 1 2 3; do
        eumdac -y download -c $C --start $s --end $e -o grezzi > scarico_$h.log 2>&1 && break
        sleep 30
      done
    ) &
  done
  wait
  python3 studio/mtg/riassumi.py grezzi $d uscita/mtg_li_$d.npz
  d=$(date -u -d "$d +1 day" +%F)
done
rm -rf grezzi
