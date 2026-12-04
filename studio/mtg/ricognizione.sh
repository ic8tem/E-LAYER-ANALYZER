#!/bin/bash
# Ricognizione MTG Lightning Imager (solo studio). Non stampa mai le credenziali: l'uscita di "eumdac auth" va scartata.
set -u
pip install -q "eumdac>=4,<5" netCDF4 numpy 2>&1 | tail -1
if eumdac auth > /dev/null 2>&1; then echo "AUTENTICAZIONE: riuscita"; else echo "AUTENTICAZIONE: NON riuscita"; exit 1; fi
for C in EO:EUM:DAT:0691 EO:EUM:DAT:0686; do
  echo "=== $C: un'ora (1/7/2025 12-13 UTC)"
  eumdac search -c $C --start 2025-07-01T12:00 --end 2025-07-01T13:00 > lista_$C.txt 2>&1
  wc -l < lista_$C.txt; head -3 lista_$C.txt; tail -2 lista_$C.txt
  echo "--- un giorno intero (conteggio)"; eumdac search -c $C --start 2025-07-01T00:00 --end 2025-07-02T00:00 2>/dev/null | wc -l
  echo "--- primo prodotto in archivio"; eumdac search -c $C --start 2024-01-01T00:00 --end 2024-12-31T00:00 --sort start --asc --limit 1 2>&1 | head -2
  P=$(head -1 lista_$C.txt)
  echo "--- descrizione di $P"; eumdac describe -c $C -p "$P" 2>&1 | head -25
  mkdir -p scarico_$C && eumdac -y download -c $C -p "$P" -o scarico_$C > /dev/null 2>&1; ls -la scarico_$C
  for z in scarico_$C/*.zip; do [ -f "$z" ] && (cd scarico_$C && unzip -o -q "$(basename $z)" && ls -la); done
  python3 - "$C" <<'PY'
import glob, sys, netCDF4
for f in sorted(glob.glob(f'scarico_{sys.argv[1]}/**/*.nc', recursive=True))[:2]:
    d = netCDF4.Dataset(f)
    print('FILE', f.split('/')[-1])
    for k, v in d.variables.items():
        print('  ', k, v.dimensions, v.shape, getattr(v, 'units', ''), getattr(v, 'long_name', '')[:60])
PY
done
