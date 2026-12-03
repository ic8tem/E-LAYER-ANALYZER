#!/bin/sh
# E-LAYER ANALYZER nel Flatpak: il programma sta in /app (sola lettura); i dati vanno in ~/.var/app/io.github.ic8tem.E_LAYER_ANALYZER/data/E-LAYER-ANALYZER
exec /app/lib/e-layer-analyzer/E-LAYER-ANALYZER "$@"
