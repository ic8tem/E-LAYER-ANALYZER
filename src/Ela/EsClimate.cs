// E-LAYER ANALYZER - climatologia e regole classiche dell'E-sporadico (dalla 0.9.0, migliorie approvate dall'autore il 18/12/2026).
// Fonti: Bailey, Bateman, Kirby, Proc. IRE 1955 [103] (criterio dei 12 minuti, regime artico serale, bande alte dentro le basse);
// Davis, Smith, Ellyett, Proc. IRE 1959 [104] (massimi verso le 10 e le 18 locali, nessun legame col ciclo solare, meno Es con
// attivita' geomagnetica alta); E. K. Smith, NBS Circular 582, 1957 [106] (zone temperata, aurorale ed equatoriale);
// E. Pocock W3EP, QST aprile 1988 [35] (08-12 e 19-23 locali, picco da meta' maggio a meta' agosto, minore a dicembre-gennaio;
// zone aurorali con Es per oltre meta' del tempo fra le 18 e le 24; orari riferiti alla nube sopra la testa).
// Gli orari si contano nell'ora locale del punto medio (della nube), non in UTC ne' nell'ora della stazione.
using System;
using YAMS;

namespace ELA
{
    public static class EsClimate
    {
        public const double PersistMin = 12;           // [103]: un evento Es dura almeno 12 minuti sopra soglia (le scie meteoriche no)
        public const double AuroralGeomagLat = 60;     // [106]: oltre circa 60 gradi di latitudine geomagnetica, zona aurorale
        public const double EquatorialGeomagLat = 15;  // [106]: entro circa 15 gradi, zona equatoriale (Es diurno tutto l'anno)

        // ora locale (solare media) del punto dato, 0..24
        public static double LocalHour(double lon, DateTime utc)
        {
            double h = utc.TimeOfDay.TotalHours + lon / 15.0;
            h %= 24; if (h < 0) h += 24;
            return h;
        }

        static double Gauss(double h, double h0, double s)
        {
            double d = Math.Abs(h - h0); if (d > 12) d = 24 - d;
            return Math.Exp(-0.5 * (d / s) * (d / s));
        }

        // peso stagionale per le medie latitudini dell'emisfero nord (mese 1..12): massimo maggio-agosto, minore dicembre-gennaio,
        // quasi niente agli equinozi ([103], [35])
        static readonly double[] SeasonNorth = { 0.25, 0.10, 0.05, 0.15, 0.60, 1.00, 1.00, 0.60, 0.15, 0.05, 0.05, 0.25 };

        public enum Regime { Temperate, Auroral, Equatorial }

        public static Regime RegimeAt(double lat, double lon)
        {
            double gm = Math.Abs(Geo.GeomagLat(lat, lon));
            return gm >= AuroralGeomagLat ? Regime.Auroral : gm <= EquatorialGeomagLat ? Regime.Equatorial : Regime.Temperate;
        }

        public static string RegimeName(Regime r)
        {
            return r == Regime.Auroral ? Lang.T("zona aurorale") : r == Regime.Equatorial ? Lang.T("zona equatoriale") : Lang.T("medie latitudini");
        }

        // probabilita' climatologica relativa (0..1) di E-sporadico sopra il punto, all'ora UTC data
        public static double Prior(double lat, double lon, DateTime utc, out Regime reg)
        {
            reg = RegimeAt(lat, lon);
            double h = LocalHour(lon, utc);
            if (reg == Regime.Auroral)    // tutto l'anno, di sera e nella prima notte, minimo a mezzogiorno ([103], [35])
                return 0.1 + 0.8 * Gauss(h, 22, 3);
            if (reg == Regime.Equatorial) // circa 8 ore attorno a mezzogiorno, senza stagione ([106], [35])
                return 0.1 + 0.8 * Gauss(h, 12, 2.5);
            int m = utc.Month - 1;
            if (lat < 0) m = (m + 6) % 12;   // emisfero sud: stagioni spostate di sei mesi
            double day = Math.Max(Gauss(h, 10, 2.0), 0.85 * Gauss(h, 19.5, 2.0));   // [104] e [35]
            return SeasonNorth[m] * (0.15 + 0.85 * day);
        }

        // Cautela nella zona aurorale ([103]: il legame Es-aurora e' debole, ma di sera nella zona aurorale un segnale forte puo'
        // essere aurora): punto medio oltre 60 gradi geomagnetici, fra le 16 e le 04 locali, con Kp >= 4 o dentro l'ovale OVATION.
        public static bool AuroralCaution(double lat, double lon, DateTime utc)
        {
            if (RegimeAt(lat, lon) != Regime.Auroral) return false;
            double h = LocalHour(lon, utc);
            if (!(h >= 16 || h < 4)) return false;
            double kp = SpaceWeather.LatestKp;
            return (!double.IsNaN(kp) && kp >= 4) || SpaceWeather.OvalAt(lat, lon) >= 10;
        }
    }
}
