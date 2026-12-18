// E-LAYER ANALYZER - avvio (Windows, Linux, Mac)
using System;
using System.IO;
using Avalonia;

namespace ELA
{
    internal static class Program
    {
        public static string ScreenshotDir, ScreenshotLoc, ThemeArg, AuroraA, AuroraB;
        public static int ShotW, ShotH;
        public static bool Perf;          // --prestazioni: con --screenshot, solo la misura delle prestazioni (prestazioni.txt)   // --dimensione LxA: finestra di prova (fotografie della modalita' compatta)

        [STAThread]
        public static void Main(string[] args)
        {
            if (Array.IndexOf(args, "--prestazioni") >= 0) Perf = true;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--screenshot") { ScreenshotDir = args[i + 1]; YAMS.Program.ScreenshotDir = args[i + 1]; }
                if (args[i] == "--loc") ScreenshotLoc = args[i + 1];
                if (args[i] == "--aurora" && i + 2 < args.Length) { AuroraA = args[i + 1]; AuroraB = args[i + 2]; }
                if (args[i] == "--colori") ThemeArg = args[i + 1];
                if (args[i] == "--lingua") YAMS.Program.ScreenshotLang = args[i + 1];
                if (args[i] == "--dimensione")
                {
                    string[] p = args[i + 1].ToLowerInvariant().Split('x');
                    int w, h;
                    if (p.Length == 2 && int.TryParse(p[0], out w) && int.TryParse(p[1], out h)) { ShotW = w; ShotH = h; }
                }
            }
            // prova del modello di previsione dell'Es (solo CI): vettori di ingressi sintetici -> probabilita'
            int pm = Array.IndexOf(args, "--prova-modello");
            if (pm >= 0 && pm + 2 < args.Length) { ELA.EsNowcast.TestVectors(args[pm + 1], args[pm + 2]); return; }
            // prova della geometria F.A.I. dell'atlante (solo CI): scarto alfa1 + alfa2 - 180 contro i valori attesi
            int pf = Array.IndexOf(args, "--prova-fai");
            if (pf >= 0 && pf + 2 < args.Length) { ELA.Igrf.Load(YAMS.AppPaths.DataDir, DateTime.UtcNow); ELA.FaiAtlas.Test(args[pf + 1], args[pf + 2]); return; }
            try
            {
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(YAMS.AppPaths.DataDir, "errore_avvio.txt"), ex.ToString()); } catch { }
                throw;
            }
        }

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
        }
    }
}

namespace YAMS
{
    // opzioni di YA-MS (fotografie automatiche) usate dal pannello METEOR SCATTER
    public static class Program
    {
        public static string ScreenshotDir, ScreenshotDx, ScreenshotLang, ScreenshotTheme;
        public static double ScreenshotHours;
        public static double ScreenshotFontPct;
    }
}
