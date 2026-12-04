#!/bin/bash
# Scarica un mese di LI-2-LFL giorno per giorno, lo riassume e cancella i file grezzi. Uso: mese.sh AAAA-MM
set -u
M=$1; C=EO:EUM:DAT:0691
mkdir -p uscita
eumdac auth > /dev/null 2>&1 || { echo "::error::autenticazione EUMDAC non riuscita"; exit 1; }
T=""; eumdac download --help 2>&1 | grep -q -- "--threads" && T="--threads 6"
d=$(date -u -d "$M-01" +%F); fine=$(date -u -d "$M-01 +1 month" +%F)
while [ "$d" != "$fine" ]; do
  n=$(date -u -d "$d +1 day" +%F)
  rm -rf grezzi && mkdir grezzi
  for tentativo in 1 2 3; do
    eumdac -y download -c $C --start ${d}T00:00 --end ${n}T00:00 -o grezzi $T > scarico.log 2>&1 && break
    eumdac auth > /dev/null 2>&1; sleep 30
  done
  python3 studio/mtg/riassumi.py grezzi $d uscita/mtg_li_$d.npz
  d=$n
done
rm -rf grezzi
