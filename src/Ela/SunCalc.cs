// E-LAYER ANALYZER - posizione del Sole (formule semplificate NOAA/Meeus, errore di qualche minuto d'arco).
// 0.9.2 (approvata dall'autore il 23/12/2026): l'allerta F.A.I. guarda il tramonto al suolo sul punto della nube,
// come De Cesaris-Kraft [116]: nove aperture su dieci iniziano fra 22 e 116 minuti dopo il tramonto; 93 dei 110 QSO serali di IC8FAX
// arrivano dopo il tramonto a Ginevra (ritardo mediano 72 minuti), 17 fino a circa due ore prima.
using System;

namespace ELA
{
    public static class SunCalc
    {
        public const double SunsetElev = -0.833;   // centro del disco all'orizzonte con la rifrazione standard

        // elevazione del centro del Sole (gradi) vista dal punto (lat, lon) all'istante utc
        public static double ElevationDeg(double lat, double lon, DateTime utc)
        {
            double jd = utc.ToOADate() + 2415018.5;
            double n = jd - 2451545.0;
            double L = Norm(280.460 + 0.9856474 * n), g = Norm(357.528 + 0.9856003 * n) * Math.PI / 180;
            double lam = (L + 1.915 * Math.Sin(g) + 0.020 * Math.Sin(2 * g)) * Math.PI / 180;
            double eps = (23.439 - 0.0000004 * n) * Math.PI / 180;
            double ra = Math.Atan2(Math.Cos(eps) * Math.Sin(lam), Math.Cos(lam));
            double dec = Math.Asin(Math.Sin(eps) * Math.Sin(lam));
            double gmst = Norm(280.46061837 + 360.98564736629 * n);
            double ha = (gmst + lon) * Math.PI / 180 - ra;
            double la = lat * Math.PI / 180;
            double s = Math.Sin(la) * Math.Sin(dec) + Math.Cos(la) * Math.Cos(dec) * Math.Cos(ha);
            return Math.Asin(Math.Max(-1, Math.Min(1, s))) * 180 / Math.PI;
        }

        // minuti dall'ultimo tramonto (positivi dopo il tramonto, negativi = minuti che mancano al prossimo tramonto se il Sole e' alto);
        // NaN se nelle 14 ore attorno all'istante il Sole non attraversa l'orizzonte (giorno o notte polare)
        public static double MinutesFromSunset(double lat, double lon, DateTime utc)
        {
            bool up = ElevationDeg(lat, lon, utc) > SunsetElev;
            if (!up)
            {
                for (int m = 2; m <= 14 * 60; m += 2)
                    if (ElevationDeg(lat, lon, utc.AddMinutes(-m)) > SunsetElev) return m - 1;
                return double.NaN;
            }
            for (int m = 2; m <= 14 * 60; m += 2)
                if (ElevationDeg(lat, lon, utc.AddMinutes(m)) <= SunsetElev) return -(m - 1);
            return double.NaN;
        }

        static double Norm(double x) { x %= 360; return x < 0 ? x + 360 : x; }
    }
}
