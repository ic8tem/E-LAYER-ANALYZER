import numpy as np
a = np.fromfile('hwm14_griglia.bin', dtype='<f4').reshape(32, 32, 29, 48, 7, 2)
lat = 30.5 + np.arange(32); lon = -19.0 + 2 * np.arange(32)
np.savez_compressed('hwm14_europa.npz', v=a[..., 0].astype(np.float16), u=a[..., 1].astype(np.float16), lat=lat, lon=lon,
                    doy=np.arange(121, 262, 5), ut=0.5 * np.arange(48), alt=95.0 + 5 * np.arange(7))
print(a.shape, float(np.abs(a).max()), float(a[..., 1].mean()))
