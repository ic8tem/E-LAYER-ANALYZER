# E-LAYER ANALYZER - banco di prova delle regole fisse dell'allerta F.A.I. POSSIBILE (0.9.1, approvato dall'autore il 22/12/2026).
# Ingresso: un CSV di tratte F.A.I. con le colonne ora_utc (AAAA-MM-GGTHH:MM), loc_de, loc_dx, lat, lon (centro dello scatter point),
# come FAI_path_europa.csv del dataset F.A.I. Europa di IZ0JNY [114] (il dataset non e' nel repository: si passa il percorso).
# Misura quante tratte passano le regole di FaiAlert: stagione (maggio-settembre), ora solare locale sul centro (18-24 e 16-24),
# distanza stazione-centro (300-1300 km, per entrambe le stazioni) e luogo noto (vecchi quadrati esatti contro nuovi centri entro 300 km).
# Non verifica la nube Es (servono gli spot Es di quei giorni): e' il limite dichiarato del banco.
# Uso: python3 tools/banco_fai.py FAI_path_europa.csv [solo_nominativo]
import csv, math, sys

OLD = {"JN26", "JN36", "JN97", "JO20", "JN92", "JN41", "JN42"}
NEW = [("Ginevra", 46.5, 7.0), ("Budapest", 47.5, 19.0), ("Bruxelles", 50.5, 5.0), ("Liguria e Alpi occidentali", 45.0, 9.0),
       ("Germania del sud", 48.5, 10.0), ("Germania centrale", 50.8, 10.3), ("Alpi orientali", 47.5, 13.0),
       ("Ucraina occidentale e Romania", 46.8, 24.3), ("Corsica e Golfo del Leone", 43.5, 7.0), ("Albania (storico)", 42.5, 19.0)]


def loc2ll(l):
    l = l.strip().upper()
    lon = (ord(l[0]) - 65) * 20 - 180 + int(l[2]) * 2
    lat = (ord(l[1]) - 65) * 10 - 90 + int(l[3])
    if len(l) >= 6:
        lon += (ord(l[4]) - 65) / 12 + 1 / 24
        lat += (ord(l[5]) - 65) / 24 + 1 / 48
    else:
        lon += 1; lat += 0.5
    return lat, lon


def ll2loc4(lat, lon):
    lon += 180; lat += 90
    return chr(65 + int(lon // 20)) + chr(65 + int(lat // 10)) + str(int(lon % 20 // 2)) + str(int(lat % 10))


def km(a, b, c, d):
    p1, p2, dl = math.radians(a), math.radians(c), math.radians(d - b)
    return 6371 * math.acos(max(-1, min(1, math.sin(p1) * math.sin(p2) + math.cos(p1) * math.cos(p2) * math.cos(dl))))


def main():
    txt = open(sys.argv[1], encoding="utf-8-sig").read()
    rows = list(csv.DictReader(txt.splitlines(), delimiter=";" if txt.split("\n", 1)[0].count(";") > txt.split("\n", 1)[0].count(",") else ","))
    who = sys.argv[2].upper() if len(sys.argv) > 2 else None
    n = s = h18 = h16 = dist = old = new = all18 = all16 = 0
    for r in rows:
        if who and who not in (r["de"].upper(), r["dx"].upper()):
            continue
        try:
            la, lo = float(r["lat"]), float(r["lon"])
            t = r["ora_utc"]; mon = int(t[5:7]); hh = int(t[11:13]) + int(t[14:16]) / 60
            a, b = loc2ll(r["loc_de"]), loc2ll(r["loc_dx"])
        except (ValueError, KeyError, IndexError):
            continue
        n += 1
        se = 5 <= mon <= 9
        lt = (hh + lo / 15) % 24
        d_ok = all(300 <= km(x[0], x[1], la, lo) <= 1300 for x in (a, b))
        s += se; h18 += lt >= 18; h16 += lt >= 16; dist += d_ok
        old += ll2loc4(la, lo) in OLD
        new += any(km(la, lo, c[1], c[2]) <= 300 for c in NEW)
        all18 += se and lt >= 18 and d_ok
        all16 += se and lt >= 16 and d_ok
    if n == 0:
        print("nessuna tratta"); return
    pc = lambda x: f"{x} ({100 * x / n:.1f}%)"
    print(f"tratte {n}{' di ' + who if who else ''}")
    print("stagione maggio-settembre:", pc(s))
    print("ora locale 18-24:", pc(h18), "| 16-24:", pc(h16))
    print("entrambe le stazioni a 300-1300 km dal centro:", pc(dist))
    print("tutte le regole fisse, 18-24:", pc(all18), "| 16-24:", pc(all16))
    print("luogo noto, quadrati esatti fino alla 0.9.0:", pc(old), "| centri entro 300 km dalla 0.9.1:", pc(new))


if __name__ == "__main__":
    main()
