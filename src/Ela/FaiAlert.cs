// E-LAYER ANALYZER - ALLERTA F.A.I. dopo l'E-sporadico (dal 22/11/2026, richiesta dell'autore: «produci le allerte del caso,
// magari facendo lampeggiare la linguetta corrispondente»). Regole dell'articolo IC8FAX-IC8TEM [1] (2011): il F.A.I. e' piu'
// frequente da maggio a settembre fra le 18 e le 24 ora locale, e va in coppia con l'E-sporadico in 50 MHz (F.A.I. in 144 MHz
// dopo le nubi Es in 50 MHz); fonte [77] (radar MU): le irregolarita' allineate al campo si formano anche sulle scie meteoriche.
//  - F.A.I. IN CORSO: spot F.A.I. (<FAI>, modo FAI) negli ultimi 30 minuti;
//  - F.A.I. POSSIBILE: nube Es (spot in singolo salto in 50, 70 o 144 MHz dell'ultima ora) in un'ora locale fra le 18 e le 24,
//    nei mesi da maggio a settembre (da novembre a marzo nell'emisfero sud), a 300-1300 km dalla propria stazione, vista con
//    l'elevazione minima, e con la linea di massima ricezione (scarto di Bragg entro 1°) che passa dove ci sono stazioni.
// 0.9.0: spot Es degli ultimi 90 minuti e consiglio operativo di K4GFG [10] (QST gennaio 1982, letto in originale).
// Luoghi noti dall'articolo: Ginevra (JN26-JN36), Budapest (JN97), Bruxelles (JO20), Albania (JN92), Corsica (JN41-JN42).
// 0.9.1 (approvate dall'autore il 22/12/2026, analisi del dataset F.A.I. Europa di IZ0JNY [114] e dei 111 QSO di IC8FAX [115]):
//  - quota e tolleranza come la scheda F.A.I. (Quota km della scheda, tolleranza delle Impostazioni) invece di 105 km e 1 grado;
//  - luoghi noti riconosciuti per distanza (entro 300 km dal centro della zona) ed elenco allargato alle zone ricorrenti dei dati;
//    Albania tenuta come riferimento storico (quasi assente nei dati);
//  - finestra oraria 16-24: fra le 16 e le 18 locali «bassa probabilita'» (18-24 copre il 77% delle tratte, 16-24 l'86%);
//  - peso stagionale nel testo: giugno-luglio favorevoli, maggio possibile, agosto-settembre rari (mesi dell'emisfero nord).
// 0.9.2 (approvate dall'autore il 23/12/2026; De Cesaris-Kraft [116], F6DRO [117]-[119]):
//  - orario dal tramonto al suolo sul punto della nube invece dell'ora fissa: dopo il tramonto (e prima della mezzanotte locale)
//    l'allerta e' piena, nelle due ore prima del tramonto e' «bassa probabilita'»; prima e' giorno pieno e non si avvisa;
//  - MUF dell'Es: una nube con spot in 70 o 144 MHz vicino (entro 300 km) ha MUF di almeno 70 MHz, la soglia utile di F6DRO, e va in testa;
//  - ionosonde GIRO: con foEs di almeno 5 MHz e nessuno spot vicino la nube conta lo stesso (echi piu' forti con foEs di circa 6 MHz,
//    quando i 50 MHz possono essere chiusi: Helmboldt in [116]);
//  - fuori stagione l'allerta resta possibile se c'e' Es in 144 MHz (5/10/2010 e 6/9/2014 in [116]);
//  - Albania di nuovo zona attiva come «Adriatico meridionale e Balcani» (una delle cinque zone di Capri, tabella III di [116]).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ELA
{
    public class FaiCandidate
    {
        public double Lat, Lon, Km, Az, LocalHour;
        public string Zone = "", Known = "", Partners = "";
        public bool Historic, Low;   // 0.9.1: luogo solo storico; 0.9.2: nelle due ore prima del tramonto (bassa probabilita')
        public double SunsetMin = double.NaN;   // 0.9.2: minuti dal tramonto al suolo sulla nube (negativi = prima)
        public bool Muf70, OutSeason;           // 0.9.2: Es in 70/144 MHz vicino; allerta fuori stagione per Es in 144 MHz
        public string Giro = ""; public double GiroFoEs = double.NaN;   // 0.9.2: nube vista solo da una ionosonda
        public Spot Spot;
    }

    public static class FaiAlert
    {
        public const double MinKm = 300, MaxKm = 1300;
        public const double KnownKm = 300, LowHour = 16, MainHour = 18;   // 0.9.1 (dalla 0.9.2 solo senza tramonto: giorno o notte polare)
        public const double LowBeforeSunsetMin = 120;                     // 0.9.2: bassa probabilita' nelle due ore prima del tramonto

        static double MidKm(Spot q, double la, double lo)
        {
            double a, b; Geo.Intermediate(q.LatS, q.LonS, q.LatD, q.LonD, 0.5, out a, out b);
            return Geo.DistanceKmFast(a, b, la, lo);
        }
        // 0.9.1: stessa quota e tolleranza della scheda F.A.I. (prima 105 km e 1 grado fissi)
        public static double Hkm { get { return Station.Cfg != null ? Math.Max(80, Math.Min(160, Station.Cfg.GetD("fai_quota_km", 110))) : 110; } }
        public static double TolDeg { get { return Station.Cfg != null ? Math.Max(0.25, Math.Min(5, Station.Cfg.GetD("fai_tolleranza", FaiAtlas.Tol))) : FaiAtlas.Tol; } }
        public const double AfterEsMin = 90;   // 0.9.0: finestra degli spot Es per il F.A.I. POSSIBILE (K4GFG [10], Pocock [35])
        public static int Level;                                  // 0 nulla, 1 possibile, 2 in corso
        public static string Text = "";
        public static List<FaiCandidate> Candidates = new List<FaiCandidate>();
        public static List<Spot> FaiSpots = new List<Spot>();

        // 0.9.1: luoghi noti con centro e riconoscimento per distanza (entro KnownKm); Historic = solo riferimento storico, non in testa.
        // Centri dai quadrati: Ginevra JN25-27/JN35-37, Budapest JN97, Bruxelles JO20 (articolo [1]); dai dati [114] [115]: Liguria e
        // Alpi occidentali JN44-45, Germania del sud JN47-49/JN57-58, Germania centrale JO40/JO50-51, Alpi orientali JN67,
        // Ucraina occidentale e Romania KN06/KN16/KN26-27, Corsica e Golfo del Leone JN33/JN43 (prima JN41-42); Albania JN92 storica.
        // Nomi tradotti con Lang.T: Lang.T("Ginevra") Lang.T("Budapest") Lang.T("Bruxelles") Lang.T("Liguria e Alpi occidentali")
        // Lang.T("Germania del sud") Lang.T("Germania centrale") Lang.T("Alpi orientali") Lang.T("Ucraina occidentale e Romania")
        // Lang.T("Corsica e Golfo del Leone") Lang.T("Adriatico meridionale e Balcani")
        static readonly (string Name, double Lat, double Lon, bool Historic)[] Known =
        {
            ("Ginevra", 46.5, 7.0, false), ("Budapest", 47.5, 19.0, false), ("Bruxelles", 50.5, 5.0, false),
            ("Liguria e Alpi occidentali", 45.0, 9.0, false), ("Germania del sud", 48.5, 10.0, false), ("Germania centrale", 50.8, 10.3, false),
            ("Alpi orientali", 47.5, 13.0, false), ("Ucraina occidentale e Romania", 46.8, 24.3, false),
            ("Corsica e Golfo del Leone", 43.5, 7.0, false), ("Adriatico meridionale e Balcani", 41.5, 19.5, false),   // 0.9.2 (prima «Albania (storico)»)
        };

        // 0.9.1: luogo noto piu' vicino entro KnownKm, altrimenti -1
        static int KnownAt(double la, double lo)
        {
            int best = -1; double bd = KnownKm;
            for (int i = 0; i < Known.Length; i++)
            {
                double d = Geo.DistanceKmFast(la, lo, Known[i].Lat, Known[i].Lon);
                if (d <= bd) { bd = d; best = i; }
            }
            return best;
        }

        // 0.9.1: fase della stagione (mesi dell'emisfero nord; nel sud spostati di sei mesi): 2 picco giugno-luglio, 1 maggio, 0 agosto-settembre
        public static int SeasonPhase(DateTime utc, double lat)
        {
            int m = utc.Month; if (lat < 0) m = (m + 5) % 12 + 1;
            return m == 6 || m == 7 ? 2 : m == 5 ? 1 : 0;
        }

        public static bool Season(DateTime utc, double lat)
        {
            int m = utc.Month;
            return lat >= 0 ? m >= 5 && m <= 9 : m >= 11 || m <= 3;
        }

        public static void Compute(DateTime now)
        {
            List<FaiCandidate> res = new List<FaiCandidate>();
            FaiSpots = SpotStore.Recent(30, s => Filters.IsFaiSpot(s)).ToList();
            bool inSeason = Station.Valid && Season(now, Station.Lat);
            if (Station.Valid)
            {
                double minEl = Math.Max(0, EsModel.DefaultElevMin);
                // 0.9.2: punti delle nubi da spot (fuori stagione solo con Es in 144 MHz) e da ionosonde con foEs >= 5 MHz
                List<Spot> esSpots = SpotStore.Recent(AfterEsMin, x => x.HasBoth && x.EsCandidate && !x.IsTep && (x.Band == "6m" || x.Band == "4m" || x.Band == "2m")).ToList();
                List<(double La, double Lo, Spot S, string G, double Fo)> pts = new List<(double, double, Spot, string, double)>();
                foreach (Spot s in esSpots)
                {
                    if (!inSeason && s.Band != "2m") continue;
                    double d0 = s.DistanceKm;
                    if (d0 < 400 || d0 > Precursors.MaxHopKm) continue;
                    double la0, lo0; Geo.Intermediate(s.LatS, s.LonS, s.LatD, s.LonD, 0.5, out la0, out lo0);
                    pts.Add((la0, lo0, s, "", double.NaN));
                }
                if (inSeason)
                    foreach (GiroStation st in Giro.Stations)
                    {
                        DateTime when; double fo = st.LastValue(r => r.FoEs, Giro.FreshMin, out when);
                        if (double.IsNaN(fo) || fo < 5) continue;
                        if (pts.Any(q => Geo.DistanceKmFast(q.La, q.Lo, st.Lat, st.Lon) <= 300)) continue;
                        pts.Add((st.Lat, st.Lon, null, st.Name, fo));
                    }
                // 0.9.0: spot Es degli ultimi 90 minuti (prima 60): il F.A.I. dura da 30 a 60 minuti piu' dell'Es in 50 MHz e si continua
                // almeno un'ora dopo la chiusura dei 6 m (K4GFG 1982 [10]); persiste un'ora o piu' dopo l'Es (Pocock 1988 [35])
                foreach (var pt in pts)
                {
                    Spot s = pt.S; double la = pt.La, lo = pt.Lo;
                    double lt = ((now.Hour + now.Minute / 60.0 + lo / 15.0) % 24 + 24) % 24;      // ora solare locale sulla nube
                    // 0.9.2: dal tramonto al suolo sulla nube; si avvisa fino alla mezzanotte solare locale
                    double sm = SunCalc.MinutesFromSunset(la, lo, now);
                    bool low;
                    if (!double.IsNaN(sm)) { if (lt < 12 || sm < -LowBeforeSunsetMin) continue; low = sm < 0; }
                    else { if (lt < LowHour) continue; low = lt < MainHour; }   // giorno o notte polare: regola 0.9.1
                    double km = Geo.DistanceKm(Station.Lat, Station.Lon, la, lo);
                    if (km < MinKm || km > MaxKm) continue;
                    if (Geo.ElevationTo(Station.Lat, Station.Lon, Station.AltKm, la, lo, Hkm) < minEl) continue;
                    if (res.Any(c => Geo.DistanceKm(c.Lat, c.Lon, la, lo) <= 250)) continue;            // una per zona
                    List<PerpPoint> line = FieldAligned.ConeLine(Station.Lat, Station.Lon, Station.AltKm, la, lo, Hkm, TolDeg, minEl, 1500, 6);
                    List<string> who = new List<string>();
                    foreach (PerpPoint p in line)
                    {
                        if (Geo.DistanceKm(Station.Lat, Station.Lon, p.Lat, p.Lon) < 200) continue;
                        if (!Chains.HasOperators(p.Lat, p.Lon, 150)) continue;
                        string z = Geo.LatLonToLoc(p.Lat, p.Lon, 4);
                        if (!who.Contains(z)) who.Add(z);
                    }
                    if (who.Count == 0) continue;
                    FaiCandidate c = new FaiCandidate { Lat = la, Lon = lo, Km = km, Az = Geo.Bearing(Station.Lat, Station.Lon, la, lo), LocalHour = lt, Spot = s, Zone = Chains.ZoneName(la, lo), SunsetMin = sm, Giro = pt.G, GiroFoEs = pt.Fo, OutSeason = !inSeason };
                    c.Muf70 = esSpots.Any(q => (q.Band == "4m" || q.Band == "2m") && MidKm(q, la, lo) <= 300);   // 0.9.2: MUF >= 70 MHz (F6DRO)
                    int ki = KnownAt(la, lo);   // 0.9.1: per distanza
                    if (ki >= 0) { c.Known = Known[ki].Name; c.Historic = Known[ki].Historic; }
                    c.Low = low;
                    c.Partners = string.Join(", ", who.Take(6));
                    res.Add(c);
                }
            }
            // 0.9.1: prima le ore principali, poi i luoghi noti (non storici), poi la distanza
            // 0.9.2: a parita' di ora prima le nubi con MUF di almeno 70 MHz
            Candidates = res.OrderBy(c => c.Low ? 1 : 0).ThenBy(c => c.Muf70 ? 0 : 1).ThenBy(c => c.Known.Length > 0 && !c.Historic ? 0 : 1).ThenBy(c => c.Km).Take(8).ToList();
            Level = FaiSpots.Count > 0 ? 2 : Candidates.Count > 0 ? 1 : 0;
            Text = BuildText();
        }

        // 0.9.2: dettagli della nube (tramonto, MUF, ionosonda, fuori stagione)
        static string Extra(FaiCandidate c)
        {
            List<string> e = new List<string>();
            if (!double.IsNaN(c.SunsetMin))
                e.Add(c.SunsetMin >= 0 ? YAMS.Lang.F("{0:F0} minuti dopo il tramonto sulla nube", c.SunsetMin)
                                       : YAMS.Lang.F("bassa probabilità: {0:F0} minuti al tramonto sulla nube", -c.SunsetMin));
            else if (c.Low) e.Add(YAMS.Lang.T("(bassa probabilità: prima delle 18 locali)"));
            if (c.Muf70) e.Add(YAMS.Lang.T("Es anche in 70 o 144 MHz: MUF di almeno 70 MHz (F6DRO)"));
            if (c.Giro.Length > 0) e.Add(YAMS.Lang.F("nube vista dalla ionosonda {0} (foEs {1:F1} MHz), senza spot vicini", c.Giro, c.GiroFoEs));
            if (c.OutSeason) e.Add(YAMS.Lang.T("fuori stagione: Es in 144 MHz"));
            return e.Count == 0 ? "" : " [" + string.Join("; ", e) + "]";
        }

        static string BuildText()
        {
            if (Level == 0) return "";
            List<string> l = new List<string>();
            if (Level == 2)
            {
                Spot s = FaiSpots[FaiSpots.Count - 1];
                l.Add(YAMS.Lang.F("F.A.I. IN CORSO: {0} spot F.A.I. negli ultimi 30 minuti (ultimo {1} - {2}, {3} MHz).", FaiSpots.Count, s.Spotter, s.DxCall, s.FreqMHz.ToString("F3", CultureInfo.CurrentCulture)));
            }
            foreach (FaiCandidate c in Candidates.Take(3))
                l.Add(YAMS.Lang.F("F.A.I. POSSIBILE: nube Es su {0} ({1}), {2:F0} km, QTF {3:F0}°, ore {4:00}:{5:00} locali; linea di massima ricezione su {6}.",
                    c.Known.Length > 0 ? YAMS.Lang.T(c.Known) : c.Zone, Geo.LatLonToLoc(c.Lat, c.Lon, 4), c.Km, c.Az, Math.Floor(c.LocalHour), Math.Floor((c.LocalHour % 1) * 60), c.Partners)
                    + Extra(c));   // 0.9.1-0.9.2
            if (Level >= 1 && Candidates.Count > 0 && Station.Valid)   // 0.9.1: peso stagionale [114] [115]
            {
                int ph = SeasonPhase(DateTime.UtcNow, Station.Lat);
                l.Add(ph == 2 ? YAMS.Lang.T("Periodo più favorevole della stagione F.A.I. (nei dati, giugno e luglio).")
                    : ph == 1 ? YAMS.Lang.T("Inizio della stagione F.A.I.: possibile, ma meno frequente che nel periodo di picco.")
                    : YAMS.Lang.T("Fine della stagione F.A.I.: aperture rare."));
            }
            // 0.9.0: come lavorarlo (K4GFG, QST gennaio 1982 [10]); il 53% vale con la nube Es nella zona giusta per il percorso
            l.Add(YAMS.Lang.T("Come lavorarlo (K4GFG 1982): 4-5 minuti di trasmissione all'inizio di ogni mezz'ora, a sera inoltrata, e continuare almeno un'ora dopo la chiusura dei 50 MHz. Con l'Es a 50 MHz nella zona giusta per il percorso il F.A.I. a 144 MHz è comparso nel 53% delle serate (Florida-Texas, 1980)."));
            return string.Join("\n", l);
        }
    }
}
