"""Studio di fattibilita' della previsione dell'E-sporadico (solo per la CI del ramo studio-es, nessun dato di log).
Indici di convezione ERA5 dall'archivio pubblico ARCO (Google Cloud, accesso anonimo; dati Copernicus C3S/ECMWF),
riassunti per quadrato Maidenhead (1 x 2 gradi) e per ora, tra 28 e 64 N e tra 20 W e 46 E.
Uso: python era5_convezione.py sonda
     python era5_convezione.py AAAA-MM out.npz
"""
import sys, time, datetime as dt
import numpy as np, gcsfs, xarray as xr

SL = "gcp-public-data-arco-era5/ar/full_37-1h-0p25deg-chunk-1.zarr-v3"
VARS = ["convective_available_potential_energy", "convective_precipitation", "k_index", "total_totals_index",
        "convective_inhibition"]
fs = gcsfs.GCSFileSystem(token="anon")
ds = xr.open_zarr(fs.get_mapper(SL), chunks=None, consolidated=True)
if sys.argv[1] == "sonda":
    print({k: ds.attrs.get(k) for k in ("valid_time_start", "valid_time_stop", "valid_time_stop_era5t", "last_updated")})
    for v in ds.data_vars:
        if any(k in v for k in ("lightning", "convective", "k_index", "totals", "cape")):
            print(v, ds[v].dims, ds[v].attrs.get("units"))
    sys.exit()

month, outp = sys.argv[1], sys.argv[2]
vars_ = [v for v in VARS if v in ds.data_vars]
print("variabili:", vars_, flush=True)
lat = ds.latitude.values; lon = ds.longitude.values
ila = np.where((lat >= 28.0) & (lat <= 64.0))[0]
ilo = np.where((lon >= 340.0) | (lon <= 46.0))[0]
la = lat[ila]; lo = np.where(lon[ilo] > 180, lon[ilo] - 360, lon[ilo])
LA, LO = np.meshgrid(la, lo, indexing="ij")
# quadrato Maidenhead di ogni punto della griglia
fl = ((LO + 180) // 20).astype(int); fa = ((LA + 90) // 10).astype(int)
sl = (((LO + 180) % 20) // 2).astype(int); sa = (((LA + 90) % 10) // 1).astype(int)
names = np.array([chr(65 + a) + chr(65 + b) + str(c) + str(d) for a, b, c, d in zip(fl.ravel(), fa.ravel(), sl.ravel(), sa.ravel())])
sqs, inv = np.unique(names, return_inverse=True)
cnt = np.bincount(inv, minlength=len(sqs)).astype(np.float32)
d0 = dt.datetime.strptime(month + "-01", "%Y-%m-%d")
d1 = (d0.replace(day=28) + dt.timedelta(days=4)).replace(day=1)
times = []
t = d0
while t < d1: times.append(t); t += dt.timedelta(hours=1)
# per ogni variabile: media e massimo nel quadrato
out = np.full((len(times), len(sqs), len(vars_), 2), np.nan, dtype=np.float32)
for i, tt in enumerate(times):
    for k, v in enumerate(vars_):
        a = None
        for r in range(4):
            try:
                a = ds[v].sel(time=np.datetime64(tt)).isel(latitude=ila, longitude=ilo).values.astype(np.float32); break
            except Exception as e:
                print("ripeto", v, tt, str(e)[:100], flush=True); time.sleep(15 * (r + 1))
        if a is None: continue
        x = a.ravel(); ok = np.isfinite(x)
        s = np.bincount(inv[ok], weights=x[ok], minlength=len(sqs)); n = np.bincount(inv[ok], minlength=len(sqs))
        out[i, :, k, 0] = np.where(n > 0, s / np.maximum(n, 1), np.nan)
        mx = np.full(len(sqs), -np.inf, dtype=np.float32); np.maximum.at(mx, inv[ok], x[ok])
        out[i, :, k, 1] = np.where(np.isfinite(mx), mx, np.nan)
    if i % 24 == 0: print(tt, flush=True)
np.savez_compressed(outp, data=out.astype(np.float16), squares=sqs, vars=np.array(vars_),
                    times=np.array([t.strftime("%Y-%m-%dT%H") for t in times]), stats=np.array(["media", "massimo"]))
print("fatto", out.shape, flush=True)
