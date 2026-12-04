#!/bin/bash
# Ricognizione MTG Lightning Imager (solo studio). Non stampa mai le credenziali: l'uscita di "eumdac auth" va scartata.
set -u
pip install -q "eumdac>=4,<5" 2>&1 | tail -1
python3 -c "import eumdac; print('eumdac', eumdac.__version__ if hasattr(eumdac,'__version__') else '?')"
if eumdac auth > /dev/null 2>&1; then echo "AUTENTICAZIONE: riuscita"; else echo "AUTENTICAZIONE: NON riuscita (codice $?)"; fi
echo "--- comandi disponibili"; eumdac --help 2>&1 | sed -n '1,60p'
echo "--- collezioni con Lightning / LI"
eumdac describe 2>/dev/null | grep -i -E "lightning|LI-2|LI L2| LI " | head -40
echo "--- API Python (nomi)"
python3 - <<'PY'
import eumdac, inspect, eumdac.token as t
print([n for n in dir(t) if not n.startswith('_')])
print([n for n in dir(eumdac) if not n.startswith('_')])
PY
