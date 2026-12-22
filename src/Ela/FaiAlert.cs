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
        public bool Historic, Low;   // 0.9.1: luogo solo storico; ora fra le 16 e le 18 locali (bassa probabilita')
        public Spot Spot;
    }

    public static class FaiAlert
    {
        public const double MinKm = 300, MaxKm = 1300;
        public const double KnownKm = 300, LowHour = 16, MainHour = 18;   // 0.9.1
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
        // Lang.T("Corsica e Golfo del Leone") Lang.T("Albania (storico)")
        static readonly (string Name, double Lat, double Lon, bool Historic)[] Known =
        {
            ("Ginevra", 46.5, 7.0, false), ("Budapest", 47.5, 19.0, false), ("Bruxelles", 50.5, 5.0, false),
            ("Liguria e Alpi occidentali", 45.0, 9.0, false), ("Germania del sud", 48.5, 10.0, false), ("Germania centrale", 50.8, 10.3, false),
            ("Alpi orientali", 47.5, 13.0, false), ("Ucraina occidentale e Romania", 46.8, 24.3, false),
            ("Corsica e Golfo del Leone", 43.5, 7.0, false), ("Albania (storico)", 42.5, 19.0, true),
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
            if (Station.Valid && Season(now, Station.Lat))
            {
                double minEl = Math.Max(0, EsModel.DefaultElevMin);
                // 0.9.0: spot Es degli ultimi 90 minuti (prima 60): il F.A.I. dura da 30 a 60 minuti piu' dell'Es in 50 MHz e si continua
                // almeno un'ora dopo la chiusura dei 6 m (K4GFG 1982 [10]); persiste un'ora o piu' dopo l'Es (Pocock 1988 [35])
                foreach (Spot s in SpotStore.Recent(AfterEsMin, x => x.HasBoth && x.EsCandidate && !x.IsTep && (x.Band == "6m" || x.Band == "4m" || x.Band == "2m")))
                {
                    double d = s.DistanceKm;
                    if (d < 400 || d > Precursors.MaxHopKm) continue;
                    double la, lo; Geo.Intermediate(s.LatS, s.LonS, s.LatD, s.LonD, 0.5, out la, out lo);
                    double lt = ((now.Hour + now.Minute / 60.0 + lo / 15.0) % 24 + 24) % 24;      // ora solare locale sulla nube
                    if (lt < LowHour) continue;   // 0.9.1: 16-18 bassa probabilita', 18-24 come prima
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
                    FaiCandidate c = new FaiCandidate { Lat = la, Lon = lo, Km = km, Az = Geo.Bearing(Station.Lat, Station.Lon, la, lo), LocalHour = lt, Spot = s, Zone = Chains.ZoneName(la, lo) };
                    int ki = KnownAt(la, lo);   // 0.9.1: per distanza
                    if (ki >= 0) { c.Known = Known[ki].Name; c.Historic = Known[ki].Historic; }
                    c.Low = lt < MainHour;
                    c.Partners = string.Join(", ", who.Take(6));
                    res.Add(c);
                }
            }
            // 0.9.1: prima le ore principali, poi i luoghi noti (non storici), poi la distanza
            Candidates = res.OrderBy(c => c.Low ? 1 : 0).ThenBy(c => c.Known.Length > 0 && !c.Historic ? 0 : 1).ThenBy(c => c.Km).Take(8).ToList();
            Level = FaiSpots.Count > 0 ? 2 : Candidates.Count > 0 ? 1 : 0;
            Text = BuildText();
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
                    + (c.Low ? " " + YAMS.Lang.T("(bassa probabilità: prima delle 18 locali)") : ""));   // 0.9.1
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
