// E-LAYER ANALYZER - probabilita' di E-sporadico in 50 MHz da 30 minuti a 2 ore (livello sperimentale della linguetta PREVISIONE,
// approvato dall'autore il 2-3/12/2026; studio di fattibilita' nei documenti). Separato dal motore fisico: non lo modifica.
// Modello: gradient boosting addestrato fuori dal programma su cinque estati (2022-2026) di decodifiche FT8 di tre stazioni
// italiane; il file data/es_previsione_50mhz.json contiene solo soglie e valori degli alberi (nessun dato dei log).
// Ingressi, calcolati qui con le stesse regole dell'addestramento:
//  - decodifiche della propria stazione (WSJT-X/JTDX/MSHV via UDP) in 50 MHz e 144 MHz: tratte Es confermate per quadrato
//    Maidenhead del punto medio e quarto d'ora; quadrati candidati = punti medi del salto singolo (225-1200 km dal QTH);
//  - ionosonde GIRO (foEs della piu' vicina, variazione in un'ora, massimo entro 1500 km), Kp, vento a 250 hPa (Open-Meteo).
// Fonti dello studio: Davis e Johnson 2005, Yu et al. 2019, Ellis et al. 2024, Tian et al. 2023.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using YAMS;

namespace ELA
{
    public class NowcastCell { public string Sq; public double Lat, Lon, P; public bool Es; }

    public static class EsNowcast
    {
        sealed class Tree { public int[] F, M, L, R, Leaf; public double[] S, V; }
        sealed class Model { public int LeadMin; public double Base, Threshold; public Tree[] Trees; public string Test = ""; }

        public static readonly int[] LeadsMin = { 30, 60, 120 };
        public const double DMin = 225, DMax = 1200;   // punti medi del salto singolo in 50 MHz (tratte di 450-2400 km)
        static readonly Dictionary<int, Model> models = new Dictionary<int, Model>();
        static string[] feat = new string[0];
        public static string LoadError = "";
        public static bool Loaded { get { return models.Count > 0; } }
        public static double Threshold(int lead) { Model m; return models.TryGetValue(lead, out m) ? m.Threshold : 0.3; }
        public static string TestText(int lead) { Model m; return models.TryGetValue(lead, out m) ? m.Test : ""; }

        public static void Load()
        {
            if (Loaded) return;
            try
            {
                string f = Path.Combine(AppContext.BaseDirectory, "data", "es_previsione_50mhz.json");
                using (JsonDocument d = JsonDocument.Parse(File.ReadAllText(f)))
                {
                    feat = d.RootElement.GetProperty("ingressi").EnumerateArray().Select(x => x.GetString()).ToArray();
                    foreach (JsonProperty p in d.RootElement.GetProperty("modelli").EnumerateObject())
                    {
                        JsonElement e = p.Value;
                        Model m = new Model { LeadMin = e.GetProperty("anticipo_min").GetInt32(), Base = e.GetProperty("base").GetDouble(), Threshold = e.GetProperty("soglia").GetDouble() };
                        JsonElement pr;
                        if (e.TryGetProperty("prova_a_estate_esclusa", out pr))
                            m.Test = string.Format(CultureInfo.InvariantCulture, "CSI {0:F2} / {1:F2} / {2:F2}",
                                pr.GetProperty("CSI_modello").GetDouble(), pr.GetProperty("CSI_persistenza").GetDouble(), pr.GetProperty("CSI_clima").GetDouble());
                        List<Tree> ts = new List<Tree>();
                        foreach (JsonElement t in e.GetProperty("alberi").EnumerateArray())
                            ts.Add(new Tree
                            {
                                F = Ints(t, "f"), M = Ints(t, "m"), L = Ints(t, "l"), R = Ints(t, "r"), Leaf = Ints(t, "foglia"),
                                S = Dbls(t, "s"), V = Dbls(t, "v")
                            });
                        m.Trees = ts.ToArray();
                        models[m.LeadMin] = m;
                    }
                }
                LoadError = "";
            }
            catch (Exception ex) { LoadError = ex.Message; models.Clear(); }
        }
        static int[] Ints(JsonElement t, string k) { return t.GetProperty(k).EnumerateArray().Select(x => x.GetInt32()).ToArray(); }
        static double[] Dbls(JsonElement t, string k) { return t.GetProperty(k).EnumerateArray().Select(x => x.GetDouble()).ToArray(); }

        // probabilita' da un vettore di ingressi (ordine di 'ingressi' nel file); gli ingressi passano per float come nell'addestramento
        static double Predict(Model m, double[] x)
        {
            double raw = m.Base;
            foreach (Tree t in m.Trees)
            {
                int n = 0;
                while (t.Leaf[n] == 0)
                {
                    double v = x[t.F[n]];
                    bool left = double.IsNaN(v) ? t.M[n] == 1 : (double)(float)v <= t.S[n];
                    n = left ? t.L[n] : t.R[n];
                }
                raw += t.V[n];
            }
            return 1.0 / (1.0 + Math.Exp(-raw));
        }

        // prova (solo CI): righe "anticipo;x1;x2;..." (vuoto = mancante) -> righe "anticipo;probabilita'"
        public static void TestVectors(string fin, string fout)
        {
            Load();
            List<string> o = new List<string>();
            foreach (string l in File.ReadAllLines(fin))
            {
                string[] p = l.Split(';');
                if (p.Length < 2) continue;
                int lead = int.Parse(p[0], CultureInfo.InvariantCulture);
                double[] x = p.Skip(1).Select(v => v.Length == 0 ? double.NaN : double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
                Model m;
                o.Add(lead.ToString(CultureInfo.InvariantCulture) + ";" + (models.TryGetValue(lead, out m) ? Predict(m, x).ToString("R", CultureInfo.InvariantCulture) : "NaN"));
            }
            File.WriteAllLines(fout, o);
        }

        // ---------------- geometria come nello studio (sfera di 6371 km)
        static double Rad(double d) { return d * Math.PI / 180; }
        static double Hav(double la1, double lo1, double la2, double lo2)
        {
            double a = Math.Sin(Rad(la2 - la1) / 2), b = Math.Sin(Rad(lo2 - lo1) / 2);
            double h = a * a + Math.Cos(Rad(la1)) * Math.Cos(Rad(la2)) * b * b;
            return 2 * 6371.0 * Math.Asin(Math.Min(1, Math.Sqrt(h)));
        }
        static void Mid(double la1, double lo1, double la2, double lo2, out double la, out double lo)
        {
            double p1 = Rad(la1), p2 = Rad(la2), l1 = Rad(lo1), dl = Rad(lo2 - lo1);
            double bx = Math.Cos(p2) * Math.Cos(dl), by = Math.Cos(p2) * Math.Sin(dl);
            la = Math.Atan2(Math.Sin(p1) + Math.Sin(p2), Math.Sqrt((Math.Cos(p1) + bx) * (Math.Cos(p1) + bx) + by * by)) * 180 / Math.PI;
            lo = ((l1 + Math.Atan2(by, Math.Cos(p1) + bx)) * 180 / Math.PI + 540) % 360 - 180;
        }
        static double Azi(double la1, double lo1, double la2, double lo2)
        {
            double p1 = Rad(la1), p2 = Rad(la2), dl = Rad(lo2 - lo1);
            return Math.Atan2(Math.Sin(dl) * Math.Cos(p2), Math.Cos(p1) * Math.Sin(p2) - Math.Sin(p1) * Math.Cos(p2) * Math.Cos(dl));
        }
        public static string Square(double lat, double lon)
        {
            double x = lon + 180, y = lat + 90;
            int a = (int)Math.Floor(x / 20), b = (int)Math.Floor(y / 10);
            return new string(new[] { (char)('A' + a), (char)('A' + b), (char)('0' + (int)Math.Floor(x % 20 / 2)), (char)('0' + (int)Math.Floor(y % 10)) });
        }
        public static void SquareCenter(string s, out double lat, out double lon)
        {
            lat = (s[1] - 'A') * 10 - 90 + (s[3] - '0') + 0.5;
            lon = (s[0] - 'A') * 20 - 180 + (s[2] - '0') * 2 + 1;
        }
        // inclinazione magnetica col dipolo, come nello studio (solo per scartare il TEP oltre 3000 km verso sud)
        static double Dip(double lat, double lon)
        {
            double pla = Rad(80.8), plo = Rad(-72.8), la = Rad(lat), lo = Rad(lon);
            double ml = Math.Asin(Math.Sin(la) * Math.Sin(pla) + Math.Cos(la) * Math.Cos(pla) * Math.Cos(lo - plo));
            return Math.Atan(2 * Math.Tan(ml)) * 180 / Math.PI;
        }

        // ---------------- vento a 250 hPa (Open-Meteo, CC BY 4.0) sulla stessa griglia di 4 gradi dello studio
        static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        static readonly Dictionary<string, double> jet = new Dictionary<string, double>();
        static DateTime jetHour = DateTime.MinValue, jetAsked = DateTime.MinValue;
        static string GridKey(double lat, double lon, out double glat, out double glon)
        {
            glat = Math.Round((lat - 30) / 4, MidpointRounding.ToEven) * 4 + 30;
            glon = Math.Round((lon + 15) / 4, MidpointRounding.ToEven) * 4 - 15;
            return glat.ToString("0", CultureInfo.InvariantCulture) + "_" + glon.ToString("0", CultureInfo.InvariantCulture);
        }
        public static bool UseWind = true;
        static async Task FetchJetAsync(List<string> keys, DateTime hour)
        {
            try
            {
                List<double[]> pts = keys.Select(k => k.Split('_').Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray()).ToList();
                string url = "https://api.open-meteo.com/v1/forecast?latitude=" + string.Join(",", pts.Select(p => p[0].ToString("0.0", CultureInfo.InvariantCulture)))
                    + "&longitude=" + string.Join(",", pts.Select(p => p[1].ToString("0.0", CultureInfo.InvariantCulture)))
                    + "&hourly=wind_speed_250hPa&past_days=1&forecast_days=1&timezone=GMT";
                string txt = await http.GetStringAsync(url).ConfigureAwait(false);
                using (JsonDocument d = JsonDocument.Parse(txt))
                {
                    List<JsonElement> arr = d.RootElement.ValueKind == JsonValueKind.Array ? d.RootElement.EnumerateArray().ToList() : new List<JsonElement> { d.RootElement };
                    string want = hour.ToString("yyyy-MM-dd'T'HH:00", CultureInfo.InvariantCulture);
                    lock (jet)
                        for (int i = 0; i < arr.Count && i < keys.Count; i++)
                        {
                            JsonElement h = arr[i].GetProperty("hourly");
                            List<string> times = h.GetProperty("time").EnumerateArray().Select(x => x.GetString()).ToList();
                            int k = times.IndexOf(want);
                            JsonElement w = h.GetProperty("wind_speed_250hPa");
                            if (k >= 0 && w[k].ValueKind == JsonValueKind.Number) jet[keys[i]] = w[k].GetDouble();
                        }
                    jetHour = hour;
                }
            }
            catch { }
        }

        // ---------------- GIRO: valore della foEs al tempo t (ionogramma entro 30 minuti; traccia assente = 0, come nello studio)
        static double FoEsAt(GiroStation st, DateTime t)
        {
            lock (st.Recs)
                for (int i = st.Recs.Count - 1; i >= 0; i--)
                {
                    GiroRec r = st.Recs[i];
                    if (r.Utc > t.AddMinutes(14.99)) continue;
                    if (r.Utc < t.AddMinutes(-30)) break;
                    return double.IsNaN(r.FoEs) ? 0 : r.FoEs;
                }
            return double.NaN;
        }

        // ---------------- calcolo
        public static string Status = "";
        public static DateTime IssueUtc = DateTime.MinValue;

        // ingressi del quarto d'ora t0 per tutti i quadrati candidati; le colonne hs/hc (ora del bersaglio) si mettono per anticipo
        sealed class Snapshot { public DateTime T0; public List<NowcastCell> Cells = new List<NowcastCell>(); public List<double[]> X = new List<double[]>(); }

        // celle candidate con la probabilita' all'anticipo richiesto (vuoto se il modello o la stazione mancano)
        public static List<NowcastCell> Compute(int leadMin, DateTime nowUtc)
        {
            List<NowcastCell> res = new List<NowcastCell>();
            Load();
            Model m;
            if (!models.TryGetValue(leadMin, out m)) { Status = Lang.T("Modello di previsione non disponibile") + (LoadError.Length > 0 ? ": " + LoadError : "."); return res; }
            string err;
            Snapshot sn = Build(nowUtc, out err);
            if (sn == null) { Status = err; return res; }
            IssueUtc = sn.T0;
            DateTime tgt = sn.T0.AddMinutes(leadMin);
            for (int j = 0; j < sn.Cells.Count; j++)
            {
                NowcastCell c = sn.Cells[j];
                res.Add(new NowcastCell { Sq = c.Sq, Lat = c.Lat, Lon = c.Lon, Es = c.Es, P = Predict(m, WithHour(sn.X[j], tgt)) });
            }
            Status = Lang.F("Probabilità di Es in 50 MHz per le {0:HH:mm} UTC (dati fino alle {1:HH:mm}): {2} quadrati sopra la soglia di {3:F0}%.",
                tgt, sn.T0.AddMinutes(15), res.Count(c => c.P >= m.Threshold), 100 * m.Threshold);
            return res;
        }

        static double[] WithHour(double[] x0, DateTime tgt)
        {
            double[] x = (double[])x0.Clone();
            double hT = tgt.Hour + tgt.Minute / 60.0;
            int a = Array.IndexOf(feat, "hs"), b = Array.IndexOf(feat, "hc");
            if (a >= 0) x[a] = Math.Sin(hT / 24 * 2 * Math.PI);
            if (b >= 0) x[b] = Math.Cos(hT / 24 * 2 * Math.PI);
            return x;
        }

        static Snapshot Build(DateTime nowUtc, out string err)
        {
            err = "";
            if (!Station.Valid) { err = Lang.T("Imposta il locator della stazione per la probabilità di Es."); return null; }
            Snapshot sn = new Snapshot();
            double RLa = Station.Lat, RLo = Station.Lon;
            DateTime t0 = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour, nowUtc.Minute / 15 * 15, 0, DateTimeKind.Utc).AddMinutes(-15);   // ultimo quarto d'ora completo
            sn.T0 = t0;
            string me = (WsjtxUdp.DeCall ?? "").Trim().ToUpperInvariant(), call = (Station.Call ?? "").Trim().ToUpperInvariant();
            List<Spot> own = SpotStore.Recent((nowUtc - t0).TotalMinutes + 75, s => s.Source == 3 && (s.Spotter == me || s.Spotter == call) && s.Utc < t0.AddMinutes(15));
            int act = own.Count(s => s.FreqKHz >= 50000 && s.FreqKHz < 50500 && s.Utc >= t0);
            if (act < 5)
            {
                err = Lang.F("Probabilità di Es: servono almeno 5 decodifiche in 50 MHz della tua stazione nell'ultimo quarto d'ora (via UDP da WSJT-X, JTDX o MSHV); ora {0}.", act);
                return null;
            }
            // tratte con le regole dello studio
            var paths = new List<(DateTime U, string Tx, string Sq, int Kind)>();   // Kind 0 = salto singolo 50, 1 = multi-salto 50, 2 = 144 MHz, 3 = 50 MHz lunga (2400-3100 km)
            foreach (Spot s in own)
            {
                if (double.IsNaN(s.LatD)) continue;
                bool six = s.FreqKHz >= 50000 && s.FreqKHz < 50500, two = s.FreqKHz >= 144000 && s.FreqKHz < 144500;
                if (!six && !two) continue;
                double km = Hav(RLa, RLo, s.LatD, s.LonD);
                if (six && km < 450) continue;
                if (two && (km < 900 || km > 2400)) continue;
                double ml, mo; Mid(RLa, RLo, s.LatD, s.LonD, out ml, out mo);
                if (six && km >= 3000 && Math.Abs(Dip(ml, mo)) <= 20 && ml < RLa - 10) continue;   // TEP
                paths.Add((s.Utc, s.DxCall, Square(ml, mo), two ? 2 : km > 3100 ? 1 : km > 2400 ? 3 : 0));
            }
            // conferma: almeno 2 (stazione, 5 minuti) nello stesso quadrato fra i 5 minuti prima e quelli dopo (per banda)
            Func<DateTime, long> b5 = u => (u.Ticks / TimeSpan.TicksPerMinute) / 5;
            var cnt = new Dictionary<(bool, string, long), HashSet<string>>();
            foreach (var p in paths)
            {
                var k = (p.Kind == 2, p.Sq, b5(p.U));
                HashSet<string> h; if (!cnt.TryGetValue(k, out h)) cnt[k] = h = new HashSet<string>();
                h.Add(p.Tx);
            }
            Func<bool, string, long, int> nb = (b, sq, x) => { HashSet<string> h; int n = 0; for (long d = -1; d <= 1; d++) if (cnt.TryGetValue((b, sq, x + d), out h)) n += h.Count; return n; };
            var conf = paths.Where(p => nb(p.Kind == 2, p.Sq, b5(p.U)) >= 2).ToList();
            // quadrati candidati
            List<string> sqs = new List<string>(); List<double[]> geo = new List<double[]>();
            for (double la = Math.Floor(RLa) - 12 + 0.5; la <= RLa + 12; la += 1)
                for (double lo = Math.Floor(RLo / 2) * 2 - 20 + 1; lo <= RLo + 20; lo += 2)
                {
                    if (la < -89.5 || la > 89.5) continue;
                    double lo2 = (lo + 540) % 360 - 180;
                    string q = Square(la, lo2); double cla, clo; SquareCenter(q, out cla, out clo);
                    double d = Hav(RLa, RLo, cla, clo);
                    if (d < DMin || d > DMax || sqs.Contains(q)) continue;
                    sqs.Add(q); geo.Add(new[] { cla, clo, d, Azi(RLa, RLo, cla, clo) });
                }
            if (sqs.Count == 0) return sn;
            Dictionary<string, int> ix = new Dictionary<string, int>(); for (int i = 0; i < sqs.Count; i++) ix[sqs[i]] = i;
            // Y[k][j]: Es nel quadrato j nel quarto d'ora t0 - 15k; N = stazioni distinte (al massimo 5)
            int[][] Y = new int[5][]; int[][] N = new int[5][];
            for (int k = 0; k < 5; k++)
            {
                Y[k] = new int[sqs.Count]; N[k] = new int[sqs.Count];
                DateTime a = t0.AddMinutes(-15 * k), z = a.AddMinutes(15);
                foreach (var g in conf.Where(p => p.Kind == 0 && p.U >= a && p.U < z && ix.ContainsKey(p.Sq)).GroupBy(p => p.Sq))
                { int j = ix[g.Key]; Y[k][j] = 1; N[k][j] = Math.Min(5, g.Select(p => p.Tx).Distinct().Count()); }
            }
            Func<int, int, int> nbs = (k, j) =>
            {
                int n = 0;
                for (int i = 0; i < sqs.Count; i++)
                    if (i != j && Y[k][i] == 1 && Math.Abs(geo[i][0] - geo[j][0]) <= 1.01 && Math.Abs(geo[i][1] - geo[j][1]) <= 2.01) n++;
                return n;
            };
            double fr0 = Y[0].Sum() / (double)sqs.Count, fr4 = Y[4].Sum() / (double)sqs.Count;
            int multi = Math.Min(3, conf.Count(p => p.Kind == 1 && p.U >= t0));
            int two0 = conf.Any(p => p.Kind == 2 && p.U >= t0) ? 1 : 0;
            // ionosonde
            List<GiroStation> gs = Giro.Stations.ToList();
            double fmax = double.NaN;
            foreach (GiroStation st in gs)
                if (Hav(RLa, RLo, st.Lat, st.Lon) <= 1500) { double v = FoEsAt(st, t0); if (!double.IsNaN(v) && (double.IsNaN(fmax) || v > fmax)) fmax = v; }
            double kp = double.NaN;
            lock (SpaceWeather.Kp) foreach (var kv in SpaceWeather.Kp) if (kv.Key <= t0.AddMinutes(15)) kp = kv.Value;
            // vento: una richiesta all'ora al massimo
            DateTime hour = new DateTime(t0.Year, t0.Month, t0.Day, t0.Hour, 0, 0, DateTimeKind.Utc);
            List<string> keys = new List<string>();
            foreach (double[] g in geo) { double a, b; string k = GridKey(g[0], g[1], out a, out b); if (!keys.Contains(k)) keys.Add(k); }
            if (UseWind && jetHour != hour && (DateTime.UtcNow - jetAsked).TotalMinutes > 10) { jetAsked = DateTime.UtcNow; _ = FetchJetAsync(keys, hour); }
            int fi(string n) { return Array.IndexOf(feat, n); }
            for (int j = 0; j < sqs.Count; j++)
            {
                double[] x = new double[feat.Length];
                for (int i = 0; i < x.Length; i++) x[i] = double.NaN;
                Action<string, double> set = (n, v) => { int i = fi(n); if (i >= 0) x[i] = v; };
                set("p0", Y[0][j]); set("p1", Y[1][j]); set("p2", Y[2][j]); set("p3", Y[3][j]); set("n0", N[0][j]);
                set("nb0", nbs(0, j)); set("nb1", nbs(1, j)); set("fr0", fr0); set("fr4", fr4); set("multi0", multi); set("two0", two0);
                set("doy", t0.DayOfYear);
                set("lat", geo[j][0]); set("dist", geo[j][2]); set("azs", Math.Sin(geo[j][3])); set("azc", Math.Cos(geo[j][3]));
                GiroStation near = null; double nk = double.MaxValue;
                foreach (GiroStation st in gs) { double d = Hav(geo[j][0], geo[j][1], st.Lat, st.Lon); if (d < nk) { nk = d; near = st; } }
                if (near != null)
                {
                    double f0 = FoEsAt(near, t0), f1 = FoEsAt(near, t0.AddMinutes(-60));
                    set("foes", f0); set("foes_d1h", f0 - f1); set("iono_km", nk);
                }
                set("foes_max", fmax); set("kp", kp);
                double ga, gb; string gk = GridKey(geo[j][0], geo[j][1], out ga, out gb); double wv;
                lock (jet) if (jetHour == hour && jet.TryGetValue(gk, out wv)) set("jet", wv);
                sn.Cells.Add(new NowcastCell { Sq = sqs[j], Lat = geo[j][0], Lon = geo[j][1], Es = Y[0][j] == 1 });
                sn.X.Add(x);
            }
            return sn;
        }
            // ---------------- registro locale delle previsioni e degli esiti (richiesta dell'autore, 3/12/2026)
        // Un file al mese in data/previsione_registro (registro_AAAA-MM.csv), solo sul computer dell'utente: nessun invio in rete.
        // Riga di quarto d'ora: t0;*;quadrati;;;decodifiche 50 MHz. Riga di quadrato: t0;quadrato;p30;p60;p120;es
        // (es = Es confermato nel quarto d'ora t0 dalle proprie decodifiche, con le regole dell'addestramento). I quadrati con
        // probabilita' sotto il 2% in tutti gli anticipi e senza Es non si scrivono: nella verifica valgono 1% e "niente Es".
        // L'esito di una previsione fatta in t0 per l'anticipo L e' la colonna es della riga del quarto d'ora t0 + L, se quel
        // quarto d'ora e' stato registrato (programma aperto e stazione attiva in 50 MHz).
        public static bool LogEnabled = true;
        static DateTime lastLogged = DateTime.MinValue;
        public static string LogDir { get { return Path.Combine(AppPaths.DataDir, "previsione_registro"); } }

        public static void LogSlot(DateTime nowUtc)
        {
            try
            {
                if (!LogEnabled) return;
                Load();
                if (LeadsMin.Any(l => !models.ContainsKey(l))) return;
                DateTime t0 = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour, nowUtc.Minute / 15 * 15, 0, DateTimeKind.Utc).AddMinutes(-15);
                string file = Path.Combine(LogDir, "registro_" + t0.ToString("yyyy-MM", CultureInfo.InvariantCulture) + ".csv");
                if (lastLogged == DateTime.MinValue && File.Exists(file))
                {
                    string last = File.ReadLines(file).LastOrDefault(l => l.Contains(";*;"));
                    DateTime d;
                    if (last != null && DateTime.TryParseExact(last.Split(';')[0], "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out d)) lastLogged = d;
                }
                if (t0 <= lastLogged) return;
                string err;
                Snapshot sn = Build(nowUtc, out err);
                if (sn == null || sn.Cells.Count == 0) return;
                lastLogged = t0;
                Directory.CreateDirectory(LogDir);
                var sb = new System.Text.StringBuilder();
                bool fresh = !File.Exists(file);
                if (fresh) sb.Append("t0_utc;quadrato;p30;p60;p120;es\n");
                string ts = t0.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
                sb.Append(ts).Append(";*;").Append(sn.Cells.Count).Append(";;;\n");
                for (int j = 0; j < sn.Cells.Count; j++)
                {
                    double[] p = LeadsMin.Select(l => Predict(models[l], WithHour(sn.X[j], t0.AddMinutes(l)))).ToArray();
                    if (!sn.Cells[j].Es && p.All(v => v < 0.02)) continue;
                    sb.Append(ts).Append(';').Append(sn.Cells[j].Sq);
                    foreach (double v in p) sb.Append(';').Append(v.ToString("F3", CultureInfo.InvariantCulture));
                    sb.Append(';').Append(sn.Cells[j].Es ? 1 : 0).Append('\n');
                }
                File.AppendAllText(file, sb.ToString());
            }
            catch (Exception) { }
        }

        // verifica dal registro (tutti i mesi registrati): per ogni anticipo coppie previsione-esito, CSI alla soglia del modello,
        // CSI della persistenza (Es adesso = Es fra L minuti) e AUC
        public static string VerifyText = "";
        static DateTime verifiedAt = DateTime.MinValue;
        static bool verifying;

        public static void VerifyAsync()
        {
            if (verifying || (DateTime.UtcNow - verifiedAt).TotalMinutes < 15) return;
            verifying = true; verifiedAt = DateTime.UtcNow;
            Task.Run(() => { try { VerifyText = Verify(); } catch (Exception) { } finally { verifying = false; } });
        }

        public static string Verify()
        {
            if (!Directory.Exists(LogDir)) return Lang.T("Registro delle previsioni: ancora vuoto.");
            var slots = new Dictionary<DateTime, int>();   // quarto d'ora -> quadrati candidati
            var rows = new Dictionary<(DateTime, string), double[]>();   // p30, p60, p120, es
            foreach (string f in Directory.GetFiles(LogDir, "registro_*.csv").OrderBy(x => x))
                foreach (string l in File.ReadLines(f))
                {
                    string[] a = l.Split(';');
                    DateTime t;
                    if (a.Length < 6 || !DateTime.TryParseExact(a[0], "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out t)) continue;
                    if (a[1] == "*") { int n; slots[t] = int.TryParse(a[2], out n) ? n : 0; continue; }
                    double[] v = new double[4];
                    bool ok = true;
                    for (int i = 0; i < 4; i++) ok &= double.TryParse(a[2 + i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]);
                    if (ok) rows[(t, a[1])] = v;
                }
            if (slots.Count == 0) return Lang.T("Registro delle previsioni: ancora vuoto.");
            var bySlot = rows.Keys.GroupBy(k => k.Item1).ToDictionary(g => g.Key, g => g.Select(k => k.Item2).ToList());
            var parts = new List<string>();
            for (int li = 0; li < LeadsMin.Length; li++)
            {
                int L = LeadsMin[li];
                double thr = Threshold(L);
                var pairs = new List<(double P, int Y, int Pers)>();
                foreach (DateTime t in slots.Keys)
                {
                    DateTime u = t.AddMinutes(L);
                    if (!slots.ContainsKey(u)) continue;
                    var sqs = new HashSet<string>();
                    List<string> a, b;
                    if (bySlot.TryGetValue(t, out a)) sqs.UnionWith(a);
                    if (bySlot.TryGetValue(u, out b)) sqs.UnionWith(b);
                    foreach (string q in sqs)
                    {
                        double[] r0, r1;
                        double p = rows.TryGetValue((t, q), out r0) ? r0[li] : 0.01;
                        int now = r0 != null && r0[3] > 0.5 ? 1 : 0;
                        int y = rows.TryGetValue((u, q), out r1) && r1[3] > 0.5 ? 1 : 0;
                        pairs.Add((p, y, now));
                    }
                    // quadrati non scritti in nessuno dei due quarti d'ora: probabilita' sotto il 2% e niente Es
                    for (int i = sqs.Count; i < slots[t]; i++) pairs.Add((0.01, 0, 0));
                }
                int pos = pairs.Count(x => x.Y == 1);
                string lab = L == 30 ? Lang.T("fra 30 minuti") : L == 60 ? Lang.T("fra 1 ora") : Lang.T("fra 2 ore");
                if (pos < 20) { parts.Add(Lang.F("{0}: ancora pochi casi ({1} con Es)", lab, pos)); continue; }
                Func<Func<(double P, int Y, int Pers), bool>, double> csi = pred =>
                {
                    int h = pairs.Count(x => pred(x) && x.Y == 1), fa = pairs.Count(x => pred(x) && x.Y == 0), mi = pos - h;
                    return h + fa + mi == 0 ? 0 : (double)h / (h + fa + mi);
                };
                double cm = csi(x => x.P >= thr), cp = csi(x => x.Pers == 1);
                // AUC con i ranghi (pari merito alla media)
                var sorted = pairs.Select((x, i) => (x.P, x.Y)).OrderBy(x => x.P).ToList();
                double rankSum = 0; int k = 0;
                while (k < sorted.Count)
                {
                    int e = k; while (e + 1 < sorted.Count && sorted[e + 1].P == sorted[k].P) e++;
                    double avg = (k + e) / 2.0 + 1;
                    for (int i = k; i <= e; i++) if (sorted[i].Y == 1) rankSum += avg;
                    k = e + 1;
                }
                long neg = sorted.Count - pos;
                double auc = neg == 0 ? double.NaN : (rankSum - pos * (pos + 1) / 2.0) / ((double)pos * neg);
                parts.Add(Lang.F("{0}: CSI {1:F2} (persistenza {2:F2}), AUC {3:F2}, {4} casi con Es", lab, cm, cp, auc, pos));
            }
            return Lang.F("Verifica dal registro ({0} quarti d'ora): {1}.", slots.Count, string.Join("; ", parts));
        }
    }
}
