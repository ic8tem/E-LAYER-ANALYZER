// E-LAYER ANALYZER - geometria F.A.I. dell'atlante "FAI 144 MHz in Europa" (IC8TEM per IZ0JNY, 18/12/2026).
// Richiesta dell'autore (18/12/2026): nella linguetta F.A.I. i calcoli devono essere uguali a quelli dell'atlante.
//  - Terra sferica di raggio 6371 km, senza rifrazione; elevazione geometrica > 0 (o > elevazione minima scelta).
//  - Campo IGRF-14 fino al grado 13 nel punto di diffusione (latitudine usata come geocentrica), anno del collegamento + 0,5.
//  - c(X) = 90 - angolo tra la direzione dal punto S verso la stazione X e il campo B in S (contorno di K9SE/K4GFG).
//    alfa(X) = 90 - c(X) = angolo tra raggio e campo. Condizione FAI: alfa1 + alfa2 = 180 gradi, cioe' c(A) + c(B) = 0.
//    Scarto = alfa1 + alfa2 - 180 = -(c(A) + c(B)).
//  - Luogo della coppia a 110 km (spesso), 100 km e 120 km; linee di scarto +-1 e +-3 gradi; fasce |scarto| < 0,5 / 1,5 / 3;
//    limite di visibilita' (elevazione minima delle due stazioni); tolleranza del luogo 1,5 gradi.
// Il resto di ELA usa l'ellissoide WGS84: sui 2.156 collegamenti dell'atlante i due modelli differiscono di 0,3 gradi in mediana.
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;

namespace ELA
{
    public static class FaiAtlas
    {
        public const double R = 6371.0;   // raggio della Terra sferica dell'atlante (km)
        // tolleranza in gradi: 1,5 come l'atlante (di partenza); 0,75 come K9SE o 3 dalle Impostazioni (richiesta dell'autore, 19/12/2026)
        public static double Tol = 0.75;   // tolleranza di partenza 0,75 gradi come K9SE (0.8.5, approvata dall'autore: striscia di 50 km di DL4MEA)

        public static Geo.V3 P(double lat, double lon, double hKm)
        {
            double la = lat * Geo.D2R, lo = lon * Geo.D2R, r = R + hKm;
            return new Geo.V3(r * Math.Cos(la) * Math.Cos(lo), r * Math.Cos(la) * Math.Sin(lo), r * Math.Sin(la));
        }

        // versore del campo nel punto (lat, lon, quota): IGRF-14 grado 13 con la latitudine come geocentrica, come l'atlante;
        // senza IGRF il dipolo di Geo
        public static Geo.V3 B(double lat, double lon, double hKm)
        {
            if (!Igrf.Loaded) return Geo.FieldDir(P(lat, lon, hKm));
            double bn, be, bd;
            Igrf.Field(lat, lon, R + hKm, out bn, out be, out bd);
            double f = lat * Geo.D2R, l = lon * Geo.D2R;
            Geo.V3 north = new Geo.V3(-Math.Sin(f) * Math.Cos(l), -Math.Sin(f) * Math.Sin(l), Math.Cos(f));
            Geo.V3 east = new Geo.V3(-Math.Sin(l), Math.Cos(l), 0);
            Geo.V3 up = new Geo.V3(Math.Cos(f) * Math.Cos(l), Math.Cos(f) * Math.Sin(l), Math.Sin(f));
            return (bn * north + be * east + (-bd) * up).Unit;
        }

        static double Clamp(double v) { return Math.Max(-1, Math.Min(1, v)); }

        // c(X) in gradi: 90 - angolo tra (X - S) e B
        public static double C(Geo.V3 s, Geo.V3 b, Geo.V3 x) { return Math.Asin(Clamp((x - s).Unit.Dot(b))) * Geo.R2D; }

        // elevazione (gradi) del punto S vista dalla stazione X al suolo (Terra sferica, senza rifrazione)
        public static double El(Geo.V3 x, Geo.V3 s) { return Math.Asin(Clamp((s - x).Unit.Dot(x.Unit))) * Geo.R2D; }

        // alfa = angolo tra raggio e campo, dal contorno c
        public static double Alpha(double c) { return 90 - c; }

        public class Grid
        {
            public double La0, Lo0, St; public int Nx, Ny;
            public double[] F;    // somma c(A) + c(B) (NaN dove una stazione non vede il punto)
            public double[] Em;   // elevazione minima delle due stazioni
            public double[] Ea;   // elevazione da A
            public double V(int y, int x) { return F[y * Nx + x]; }
        }

        // griglia della coppia A-B alla quota h: area lat min-8..max+8, lon min-10..max+10 come l'atlante (passo st)
        public static Grid PairGrid(double latA, double lonA, double latB, double lonB, double h, double st, double minEl)
        {
            Grid g = new Grid { St = st };
            g.La0 = Math.Max(-85, Math.Min(latA, latB) - 8);
            double la1 = Math.Min(85, Math.Max(latA, latB) + 8);
            g.Lo0 = Math.Min(lonA, lonB) - 10;
            double lo1 = Math.Max(lonA, lonB) + 10;
            g.Ny = (int)Math.Round((la1 - g.La0) / st) + 1; g.Nx = (int)Math.Round((lo1 - g.Lo0) / st) + 1;
            g.F = new double[g.Nx * g.Ny]; g.Em = new double[g.Nx * g.Ny]; g.Ea = new double[g.Nx * g.Ny];
            Geo.V3 a = P(latA, lonA, 0), b = P(latB, lonB, 0);
            for (int y = 0; y < g.Ny; y++)
                for (int x = 0; x < g.Nx; x++)
                {
                    double la = g.La0 + y * st, lo = g.Lo0 + x * st;
                    Geo.V3 s = P(la, lo, h), bv = B(la, lo, h);
                    double eA = El(a, s), eB = El(b, s);
                    int k = y * g.Nx + x;
                    g.Ea[k] = eA; g.Em[k] = Math.Min(eA, eB);
                    g.F[k] = g.Em[k] > minEl ? C(s, bv, a) + C(s, bv, b) : double.NaN;
                }
            return g;
        }

        // curva di livello (quadrati marcianti, come l'atlante): segmenti in coordinate (lon, lat)
        public static void Contour(double la0, double lo0, double st, int nx, int ny, Func<int, double> f, double level, Color col, double width, bool dashed, List<MapLine> outLines)
        {
            for (int y = 0; y < ny - 1; y++)
                for (int x = 0; x < nx - 1; x++)
                {
                    double v0 = f(y * nx + x), v1 = f(y * nx + x + 1), v2 = f((y + 1) * nx + x + 1), v3 = f((y + 1) * nx + x);
                    if (double.IsNaN(v0) || double.IsNaN(v1) || double.IsNaN(v2) || double.IsNaN(v3)) continue;
                    double[] v = { v0 - level, v1 - level, v2 - level, v3 - level };
                    int[][] c = { new[] { x, y }, new[] { x + 1, y }, new[] { x + 1, y + 1 }, new[] { x, y + 1 } };
                    List<Point> pts = new List<Point>(4);
                    for (int q = 0; q < 4; q++)
                    {
                        double a = v[q], b = v[(q + 1) % 4];
                        if ((a > 0) != (b > 0))
                        {
                            double t = a / (a - b);
                            int[] p0 = c[q], p1 = c[(q + 1) % 4];
                            double px = p0[0] + (p1[0] - p0[0]) * t, py = p0[1] + (p1[1] - p0[1]) * t;
                            pts.Add(new Point(lo0 + px * st, la0 + py * st));
                        }
                    }
                    for (int q = 0; q + 1 < pts.Count; q += 2)
                    {
                        MapLine l = new MapLine { Color = col, Width = width, Dashed = dashed };
                        l.Pts.Add(pts[q]); l.Pts.Add(pts[q + 1]);
                        outLines.Add(l);
                    }
                }
        }

        public static readonly Color Rosso = Color.FromRgb(224, 17, 95);   // #e0115f dell'atlante

        // disegno della coppia come la scheda QSO dell'atlante: fasce, limite di visibilita', +-3, +-1, 100, 120, 110 km
        public static void DrawPair(Grid g100, Grid g110, Grid g120, double minEl, List<MapCell> cells, List<MapLine> lines)
        {
            int nx = g110.Nx, ny = g110.Ny; double st = g110.St;
            for (int y = 0; y < ny - 1; y++)
                for (int x = 0; x < nx - 1; x++)
                {
                    double a = g110.V(y, x), b = g110.V(y, x + 1), c = g110.V(y + 1, x + 1), d = g110.V(y + 1, x);
                    if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c) || double.IsNaN(d)) continue;
                    double v = (Math.Abs(a) + Math.Abs(b) + Math.Abs(c) + Math.Abs(d)) / 4;
                    if (!(v < 3)) continue;
                    byte al = v < 0.5 ? (byte)89 : v < 1.5 ? (byte)46 : (byte)20;   // opacita' 0,35 / 0,18 / 0,08
                    cells.Add(new MapCell { Lat0 = g110.La0 + y * st, Lon0 = g110.Lo0 + x * st, DLat = st, DLon = st, Fill = Color.FromArgb(al, Rosso.R, Rosso.G, Rosso.B) });
                }
            Contour(g110.La0, g110.Lo0, st, nx, ny, k => g110.Em[k], minEl, Color.FromRgb(100, 116, 139), 1.5, true, lines);
            foreach (double lev in new[] { 3.0, -3.0 }) Contour(g110.La0, g110.Lo0, st, nx, ny, k => g110.F[k], lev, Color.FromArgb(128, Rosso.R, Rosso.G, Rosso.B), 0.8, false, lines);
            foreach (double lev in new[] { 1.0, -1.0 }) Contour(g110.La0, g110.Lo0, st, nx, ny, k => g110.F[k], lev, Color.FromArgb(204, Rosso.R, Rosso.G, Rosso.B), 1.2, true, lines);
            Contour(g100.La0, g100.Lo0, g100.St, g100.Nx, g100.Ny, k => g100.F[k], 0, Color.FromRgb(37, 99, 235), 2, true, lines);
            Contour(g120.La0, g120.Lo0, g120.St, g120.Nx, g120.Ny, k => g120.F[k], 0, Color.FromRgb(5, 150, 105), 2, true, lines);
            Contour(g110.La0, g110.Lo0, st, nx, ny, k => g110.F[k], 0, Rosso, 3, false, lines);
        }

        // prova numerica per la CI: righe "latA;lonA;latB;lonB;latS;lonS;anno;scarto_atteso" -> scarto calcolato e differenza
        public static void Test(string fin, string fout)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            double maxd = 0; int n = 0;
            foreach (string line in System.IO.File.ReadAllLines(fin))
            {
                string[] p = line.Split(';');
                if (p.Length < 8 || line.StartsWith("#")) continue;
                double[] v = new double[8];
                bool ok = true;
                for (int i = 0; i < 8; i++) ok &= double.TryParse(p[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v[i]);
                if (!ok) continue;
                double sc;
                using (Igrf.At(v[6]))
                {
                    Geo.V3 s = P(v[4], v[5], 110), b = B(v[4], v[5], 110);
                    sc = -(C(s, b, P(v[0], v[1], 0)) + C(s, b, P(v[2], v[3], 0)));
                }
                double d = Math.Abs(sc - v[7]); maxd = Math.Max(maxd, d); n++;
                sb.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:F4};{1:F4};{2:F4}", v[7], sc, d));
            }
            sb.Insert(0, string.Format(System.Globalization.CultureInfo.InvariantCulture, "casi {0}; differenza massima {1:F4} gradi (IGRF caricato: {2})\n", n, maxd, Igrf.Loaded));
            System.IO.File.WriteAllText(fout, sb.ToString());
        }
    }
}
