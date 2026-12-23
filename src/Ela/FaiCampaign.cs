// E-LAYER ANALYZER - CSV per la campagna di osservazione F.A.I. 2027-2028 (0.9.2, approvata dall'autore il 23/12/2026).
// Campi della sezione 10 di De Cesaris-Kraft [116]: inizio e fine UTC al secondo, nominativi e locatori a sei caratteri, frequenza,
// modo e sottomodo, azimut ed elevazione d'antenna, rapporti, allargamento Doppler se misurato, note. Il modello CSV della pagina
// di raccolta di IZ0JNY puo' avere nomi di colonna diversi: questo file e' un punto di partenza da adattare.
// Si prendono i QSO in 144 MHz con PROP_MODE=FAI oppure con rapporto chiuso da "S" (segnale distorto da diffusione, IARU R1) o "F";
// esclusi PROP_MODE AUR/AUE/ES. Quando manca la direzione d'antenna si aggiunge quella calcolata verso lo scatter point
// piu' probabile (IGRF-14, 110 km, tolleranza delle Impostazioni), in colonne separate.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ELA
{
    public static class FaiCampaign
    {
        public const string Header = "start_utc,end_utc,call_a,locator_a,call_b,locator_b,freq_mhz,mode,submode,azimuth_deg,elevation_deg,azimuth_calc_deg,elevation_calc_deg,report_sent,report_rcvd,doppler_spread_hz,notes";

        public static int Export(string path, out string outPath)
        {
            List<Dictionary<string, string>> recs = Adif.Parse(File.ReadAllBytes(path));
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Header);
            int n = 0;
            foreach (Dictionary<string, string> r in recs)
            {
                string band = G(r, "BAND").ToLowerInvariant();
                double f = D(G(r, "FREQ"));
                if (!(band == "2m" || (f >= 144 && f <= 146))) continue;
                string prop = G(r, "PROP_MODE").ToUpperInvariant();
                if (prop == "AUR" || prop == "AUE" || prop == "ES") continue;
                string rs = G(r, "RST_SENT"), rr = G(r, "RST_RCVD");
                if (!(prop == "FAI" || ScatterReport(rs) || ScatterReport(rr))) continue;
                string myCall = First(G(r, "STATION_CALLSIGN"), G(r, "OPERATOR"), Station.Call).ToUpperInvariant();
                string myLoc = First(G(r, "MY_GRIDSQUARE"), Station.Loc).ToUpperInvariant();
                string call = G(r, "CALL").ToUpperInvariant(), loc = G(r, "GRIDSQUARE").ToUpperInvariant();
                string date = G(r, "QSO_DATE"), t0 = G(r, "TIME_ON"), dateOff = First(G(r, "QSO_DATE_OFF"), date), t1 = G(r, "TIME_OFF");
                string az = G(r, "ANT_AZ"), el = G(r, "ANT_EL"), azc = "", elc = "";
                double la, lo, lb, lob;
                if (Geo.LocToLatLon(myLoc, out la, out lo) && Geo.LocToLatLon(loc, out lb, out lob))
                {
                    List<PerpPoint> line = FieldAligned.PairLocus(la, lo, lb, lob, 110, FaiAlert.TolDeg, 0, 1300, 0.25);
                    PerpPoint best = line.OrderBy(p => p.Off).ThenBy(p => p.DistKm + Geo.DistanceKmFast(lb, lob, p.Lat, p.Lon)).FirstOrDefault();
                    if (best != null)
                    {
                        azc = best.Az.ToString("F0", CultureInfo.InvariantCulture);
                        elc = best.Elev.ToString("F1", CultureInfo.InvariantCulture);
                    }
                }
                string notes = G(r, "COMMENT") + (prop.Length > 0 ? (G(r, "COMMENT").Length > 0 ? " " : "") + "PROP_MODE=" + prop : "");
                sb.AppendLine(string.Join(",", new[] {
                    Utc(date, t0), Utc(dateOff, t1), myCall, myLoc, call, loc,
                    f > 0 ? f.ToString("F4", CultureInfo.InvariantCulture) : "", G(r, "MODE"), G(r, "SUBMODE"),
                    az, el, azc, elc, rs, rr, "", notes }.Select(Q)));
                n++;
            }
            outPath = Path.Combine(Path.GetDirectoryName(path) ?? "", Path.GetFileNameWithoutExtension(path) + "_FAI_campagna.csv");
            File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
            return n;
        }

        static bool ScatterReport(string rst)
        {
            rst = (rst ?? "").Trim().ToUpperInvariant();
            return rst.Length >= 3 && char.IsDigit(rst[0]) && (rst.EndsWith("S") || rst.EndsWith("F"));
        }

        static string Utc(string d, string t)
        {
            if (d.Length != 8) return "";
            t = (t ?? "").PadRight(6, '0');
            return d.Substring(0, 4) + "-" + d.Substring(4, 2) + "-" + d.Substring(6, 2) + "T" + t.Substring(0, 2) + ":" + t.Substring(2, 2) + ":" + t.Substring(4, 2) + "Z";
        }

        static string G(Dictionary<string, string> r, string k) { string v; return r.TryGetValue(k, out v) && v != null ? v.Trim() : ""; }
        static string First(params string[] v) { foreach (string s in v) if (!string.IsNullOrWhiteSpace(s)) return s.Trim(); return ""; }
        static double D(string s) { double v; return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }
        static string Q(string s) { s = s ?? ""; return s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s; }
    }
}
