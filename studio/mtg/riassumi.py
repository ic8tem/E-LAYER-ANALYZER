# Riassume un giorno di MTG LI Lightning Flashes (LI-2-LFL) in conteggi di fulmini per quarto d'ora e per
# quadrato Maidenhead di 1 x 2 gradi (lat 30..62, lon -20..44, stessa griglia di HWM14). Uso: riassumi.py cartella giorno uscita.npz
import sys, glob, re, zipfile, io, datetime as dt, numpy as np, netCDF4
cart, giorno, uscita = sys.argv[1], sys.argv[2], sys.argv[3]
d0 = dt.datetime.fromisoformat(giorno).replace(tzinfo=dt.timezone.utc)
N = np.zeros((96, 32, 32), np.uint32)
visti = {}
for z in glob.glob(cart + '/*.zip'):
    m = re.search(r'_C_EUMT_(\d{14})_L2PF_OPE_(\d{14})_(\d{14})_', z)
    if not m: continue
    if m.group(2) in visti and visti[m.group(2)][0] >= m.group(1): continue   # stessa finestra: tiene l'elaborazione piu' recente
    visti[m.group(2)] = (m.group(1), z)
coperti = np.zeros(144, bool)
for start, (_, z) in sorted(visti.items()):
    try:
        with zipfile.ZipFile(z) as zz:
            nome = [n for n in zz.namelist() if 'CHK-BODY' in n and n.endswith('.nc')]
            if not nome: continue
            d = netCDF4.Dataset('mem', memory=zz.read(nome[0]))
    except Exception as e:
        print('file illeggibile', z.split('/')[-1][:80], e); continue
    v = d.variables
    u = v['flash_time'].units                      # "seconds since 2000-01-01 00:00:00.0"
    ep = dt.datetime.fromisoformat(u.split('since')[1].strip().split('.')[0]).replace(tzinfo=dt.timezone.utc)
    t = np.ma.filled(v['flash_time'][:], np.nan).astype(float)
    la = np.ma.filled(v['latitude'][:], np.nan).astype(float); lo = np.ma.filled(v['longitude'][:], np.nan).astype(float)
    s = (t + (ep - d0).total_seconds()) / 900.0
    k = np.isfinite(s) & (s >= 0) & (s < 96) & (la >= 30) & (la < 62) & (lo >= -20) & (lo < 44)
    np.add.at(N, (s[k].astype(int), (la[k] - 30).astype(int), ((lo[k] + 20) / 2).astype(int)), 1)
    sw = dt.datetime.strptime(start, '%Y%m%d%H%M%S').replace(tzinfo=dt.timezone.utc)
    i = int((sw - d0).total_seconds() // 600)
    if 0 <= i < 144: coperti[i] = True
    d.close()
np.savez_compressed(uscita, n=np.minimum(N, 65535).astype(np.uint16), coperti=coperti)
print(giorno, 'file', len(visti), 'finestre da 10 min coperte', int(coperti.sum()), 'fulmini in Europa', int(N.sum()))
