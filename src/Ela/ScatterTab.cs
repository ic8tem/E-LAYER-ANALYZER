// E-LAYER ANALYZER - linguette F.A.I. e AURORA: scatter da irregolarita' allineate al campo geomagnetico (IGRF-14).
// Due viste sulla stessa mappa (65 %):
//  - "Scia": luogo degli scatter point possibili per la coppia di stazioni A-B alla quota H (stile del programma
//    Aurora QTF mostrato dall'utente), con il riquadro dei QTF/elevazioni di A (rosso) e B (verde);
//  - "Iso-riflessione": clic sul punto di riflessione, curve di deviazione dalla condizione di riflessione per la stazione A
//    (stile AuroReflex / isoflection lines di SE-PROP K9SE).
// Condizione: c(A) + c(G) = 0, con c(X) = angolo (con segno) tra la linea di vista X -> SP e il piano perpendicolare a B in SP
// (contorni supplementari di K9SE/K4GFG; a1 + a2 = 180 gradi nell'articolo IC8FAX-IC8TEM).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YAMS;

namespace ELA
{
    public class ScatterTab
    {
        public readonly Control Root;
        readonly bool aurora;
        readonly string pfx;
        readonly MapView map = new MapView();
        readonly QtfChart qtf = new QtfChart();
        readonly ComboBox cmbMode, cmbPreset, cmbSp;
        readonly TextBox txtA, txtB;
        readonly NumericUpDown numH, numElev, numYear;
        readonly ComboBox cmbIso, cmbStep;
        readonly CheckBox chkLeg, chkQtf, chkAlfa;   // chkAlfa: etichette alfa come I3LDS (0.8.5, richiesta dell'autore)   // miglioria (0.8.4, richiesta dell'autore): legenda e puntamenti rosso-verde a scelta
        readonly CheckBox chkOval, chkRefr, chkAuSpots;
        // 0.9.2 (approvate dall'autore il 23/12/2026): eco della propria stazione (linea 0°, De Cesaris-Kraft [116]), altezza dell'antenna
        // per i lobi del suolo (Kerr [121]), esportazione CSV della campagna F.A.I. 2027-2028 ([116], sezione 10)
        readonly CheckBox chkEcho; readonly NumericUpDown numAnt; bool aIsStation;
        readonly CheckBox chkCov, chkEll;   // 0.9.0 (approvate dall'autore il 19/12/2026): copertura della stazione A (DF5AI [109]) ed ellisse limite aurorale (Pocock 1990 [111])
        readonly SelectableTextBlock txtRes;
        readonly TableView tSpots;
        readonly TextBlock lblSw;
        readonly SimpleChart kpChart;
        double aLat = double.NaN, aLon, bLat = double.NaN, bLon, spLat = double.NaN, spLon;
        string aName = "", bName = "";

        // stazioni di verifica (IC8FAX: pagina F.A.I. e articolo 2011; DL5MCG [6])
        static readonly string[][] FaiPresets =
        {
            new[] { "IC8FAX - F6DRO", "IC8FAX", "JN70CN", "F6DRO", "JN03TJ" },
            new[] { "IC8FAX - G4LOH", "IC8FAX", "JN70CN", "G4LOH", "IO70JC" },
            new[] { "IC8FAX - FA1MXE (1° QSO F.A.I., 1990)", "IC8FAX", "JN70CN", "FA1MXE", "JN05GQ", "1990" },
            // DL5MCG [6]: test DL4MEA-DL5MCG con SV1DH, 2 m, giugno-luglio 1987, 1571 km, scatter «sopra Budapest»
            new[] { "DL5MCG - SV1DH (1987, via Budapest)", "DL5MCG", "JN58KH", "SV1DH", "KM27AW", "1987" }
        };

        // casi di verifica con una data (richiesta dell'autore, 14/11/2026): campo IGRF dell'anno del collegamento, finche'
        // le due stazioni restano quelle del caso; NaN = campo di oggi
        double PresetYear()
        {
            if (aurora) return double.NaN;
            string a = (txtA.Text ?? "").Trim().ToUpperInvariant(), b = (txtB.Text ?? "").Trim().ToUpperInvariant();
            foreach (string[] p in FaiPresets)
                if (p.Length > 5 && a == (p[1] + " " + p[2]).ToUpperInvariant() && b == (p[3] + " " + p[4]).ToUpperInvariant())
                    return Igrf.YearOf(p[5]);
            return Ui.V(numYear) + 0.5;   // F.A.I.: anno del campo scelto, a meta' anno come l'atlante
        }
        // scatter point noti (pagina F.A.I. di IC8FAX, articolo IC8FAX-IC8TEM, DL5MCG)
        static readonly string[][] KnownSp =
        {
            new[] { "Ginevra (JN36)", "46.20", "6.15" },
            new[] { "Bruxelles (JO20)", "50.85", "4.35" },
            new[] { "Budapest (JN97)", "47.50", "19.04" },
            new[] { "JN92", "42.50", "19.00" },
            new[] { "JN41/JN42", "42.00", "9.00" }
        };

        public ScatterTab(bool aurora)
        {
            this.aurora = aurora;
            map.Note = aurora ? (Func<List<string>>)PropData.NoteAurora : PropData.NoteFai;
            // continente scelto nella barra delle linguette e sintesi dei dati di propagazione in sovraimpressione
            PropData.Updated += () => Avalonia.Threading.Dispatcher.UIThread.Post(() => map.InvalidateVisual());
            Continents.Changed += () => Continents.Apply(map);
            pfx = aurora ? "au_" : "fai_";
            Config cf = Station.Cfg;
            cmbMode = Ui.Combo(new[] { Lang.T("Scia (coppia A-B)"), Lang.T("Iso-riflessione (punto)") }, (int)cf.GetD(pfx + "modo", 0), 170);
            List<string> pr = new List<string> { Lang.T("Verifiche...") };
            if (!aurora) foreach (string[] p in FaiPresets) pr.Add(p[0]);
            cmbPreset = Ui.Combo(pr, 0, 150);
            List<string> sps = new List<string> { Lang.T("Scatter noti...") };
            foreach (string[] k in KnownSp) sps.Add(k[0]);
            cmbSp = Ui.Combo(sps, 0, 140);
            txtA = Ui.T(cf.Get(pfx + "a", ""), 120, true);
            txtB = Ui.T(cf.Get(pfx + "b", aurora ? "" : "F6DRO"), 120, true);
            numH = Ui.N(80, 160, Ui.Dm(cf.GetD(pfx + "quota_km", 110)), 0, 1, 45);   // aurora: eco a circa 110 km (100-120 km, Lange-Hesse [12])
            numElev = Ui.N(0, 10, Ui.Dm(cf.GetD(pfx + "elev_min", 0)), 1, 0.5m, 45);
            chkOval = Ui.C(Lang.T("Ovale aurorale (NOAA OVATION)"), cf.GetB(pfx + "ovale", true));
            chkRefr = Ui.C(Lang.T("Rifrazione (raggio terrestre 4/3)"), cf.GetB(pfx + "rifrazione", true));
            // F.A.I. (richiesta dell'autore, 18/12/2026): calcoli uguali all'atlante FAI Europa -> Terra sferica senza rifrazione,
            // campo IGRF dell'anno scelto, linee a terra fino a +-20 gradi (isoflection loci di K9SE o scarto per la stazione A)
            numYear = Ui.N(1900, 2035, Ui.Dm(cf.GetD(pfx + "anno_igrf", DateTime.UtcNow.Year)), 0, 1, 62);
            cmbIso = Ui.Combo(new[] { Lang.T("Scarto per la stazione A (atlante, ±1…±20°)"), Lang.T("Isoflection loci K9SE (angolo dal punto, 0…±20°)") }, (int)cf.GetD(pfx + "linee_terra", 0), 170);
            // opzioni della vista (richiesta dell'autore, 19/12/2026): legenda, puntamenti rosso-verde, passo delle linee a terra
            chkLeg = Ui.C(Lang.T("Legenda"), cf.GetB(pfx + "legenda", true));
            chkQtf = Ui.C(Lang.T("Puntamenti rosso-verde (QTF A e B)"), cf.GetB(pfx + "puntamenti", true));
            chkAlfa = Ui.C(Lang.T("Etichette α (I3LDS)"), cf.GetB(pfx + "etichette_alfa", true));
            cmbStep = Ui.Combo(new[] { Lang.T("come l'atlante (1…5, 10, 15, 20°)"), "1°", "2°", "5°", "10°" }, (int)cf.GetD(pfx + "passo_linee", 0), 150);
            chkLeg.IsCheckedChanged += (s, e) => { map.ShowLegend = chkLeg.IsChecked == true; Save(); map.InvalidateVisual(); };
            chkQtf.IsCheckedChanged += (s, e) => { Save(); Recalc(); };
            chkAlfa.IsCheckedChanged += (s, e) => { Save(); Recalc(); };
            cmbStep.SelectionChanged += (s, e) => Recalc();
            map.ShowLegend = chkLeg.IsChecked == true;
            numYear.ValueChanged += (s, e) => Recalc();
            if (Station.Cfg != null) FaiAtlas.Tol = Math.Max(0.25, Math.Min(5, Station.Cfg.GetD("fai_tolleranza", 0.75)));
            cmbIso.SelectionChanged += (s, e) => Recalc();
            if (!aurora) chkRefr.IsVisible = false;
            chkCov = Ui.C(Lang.T("Copertura della stazione A (DF5AI)"), cf.GetB(pfx + "copertura", false));
            chkEll = Ui.C(Lang.T("Ellisse limite aurorale (Pocock)"), cf.GetB(pfx + "ellisse", true));
            chkCov.IsCheckedChanged += (s, e) => { Save(); Recalc(); };
            chkEll.IsCheckedChanged += (s, e) => { Save(); Recalc(); };
            chkEcho = Ui.C(Lang.T("Eco della propria stazione (linea 0°)"), cf.GetB(pfx + "eco", false));   // 0.9.2
            chkEcho.IsCheckedChanged += (s, e) => { Save(); Recalc(); };
            numAnt = Ui.N(1, 200, Ui.Dm(cf.GetD(pfx + "antenna_m", 10)), 0, 1, 60);
            numAnt.ValueChanged += (s, e) => { Save(); Recalc(); };
            Button bCsv = Ui.B(Lang.T("CSV campagna F.A.I. da un ADIF..."));
            bCsv.Click += async (s, e) => await ExportCampaign();
            chkAuSpots = Ui.C(Lang.T("Spot <AU>/<AUR> sulla mappa con il calcolo"), cf.GetB(pfx + "spot_mappa", true));
            chkAuSpots.IsCheckedChanged += (s, e) => Recalc();
            chkRefr.IsCheckedChanged += (s, e) => Recalc();
            Button bCalc = Ui.B(Lang.T("Calcola"), true);
            bCalc.Click += (s, e) => Recalc(true);
            Button bEu = Ui.B(Lang.T("Europa"));
            bEu.Click += (s, e) => DefaultView();
            txtA.LostFocus += (s, e) => Recalc();
            txtB.LostFocus += (s, e) => Recalc();
            numH.ValueChanged += (s, e) => Recalc();
            numElev.ValueChanged += (s, e) => Recalc();
            cmbMode.SelectionChanged += (s, e) => Recalc();
            chkOval.IsCheckedChanged += (s, e) => Recalc();
            cmbPreset.SelectionChanged += (s, e) =>
            {
                int i = cmbPreset.SelectedIndex - 1;
                if (i < 0 || i >= FaiPresets.Length) return;
                txtA.Text = FaiPresets[i][1] + " " + FaiPresets[i][2];
                txtB.Text = FaiPresets[i][3] + " " + FaiPresets[i][4];
                // correzione (0.8.3): un caso senza data rimette l'anno in corso, altrimenti restava l'anno del caso precedente (es. 1987)
                numYear.Value = FaiPresets[i].Length > 5 ? decimal.Parse(FaiPresets[i][5], CultureInfo.InvariantCulture) : DateTime.UtcNow.Year;
                cmbMode.SelectedIndex = 0;
                Recalc(true);
            };
            cmbSp.SelectionChanged += (s, e) =>
            {
                int i = cmbSp.SelectedIndex - 1;
                if (i < 0 || i >= KnownSp.Length) return;
                spLat = double.Parse(KnownSp[i][1], CultureInfo.InvariantCulture); spLon = double.Parse(KnownSp[i][2], CultureInfo.InvariantCulture);
                cmbMode.SelectedIndex = 1;
                Recalc(true);
            };

            txtRes = Ui.Text(12.5);
            tSpots = new TableView();
            tSpots.Columns.AddRange(new[] { "UTC", "MHz", "DX", "Spotter", "km", Lang.T("Commento") });
            tSpots.ColumnWidths.AddRange(new double[] { 46, 70, 80, 80, 50, 160 });
            tSpots.RowClicked += i =>
            {
                if (i < 0 || i >= tSpots.Rows.Count) return;
                Spot s = tSpots.Rows[i].Tag as Spot;
                if (s == null) return;
                txtA.Text = s.Spotter + " " + s.LocSpotter; txtB.Text = s.DxCall + " " + s.LocDx;
                cmbMode.SelectedIndex = 0;
                Recalc(true);
            };

            DockPanel right = new DockPanel { Background = Pal.B(Pal.Back) };
            Button bVerify = Ui.B(Lang.T("Verifica il punto consigliato"));
            bVerify.Click += (s, e) =>
            {
                // calcola la scia, prende lo scatter point consigliato e ne mostra le linee di iso-riflessione
                cmbMode.SelectedIndex = 0; Recalc(false);
                if (LastBest == null) { Recalc(true); return; }
                spLat = LastBest.Lat; spLon = LastBest.Lon;
                cmbMode.SelectedIndex = 1; Recalc(true);
            };
            if (!aurora)
            {
                // ALLERTA F.A.I. dopo l'E-sporadico (FaiAlert.cs): righe rosse in alto, clic su una riga = iso-riflessione su quella nube
                lblAlert = new TextBlock { Foreground = Pal.B(Pal.Red), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6, 3), IsVisible = false, Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand) };
                ToolTip.SetTip(lblAlert, Lang.T("Clic: linee di iso-riflessione dalla tua stazione sulla prima nube indicata"));
                lblAlert.PointerPressed += (s, e) =>
                {
                    if (FaiAlert.Candidates.Count == 0) return;
                    FaiCandidate c = FaiAlert.Candidates[0];
                    txtA.Text = ""; spLat = c.Lat; spLon = c.Lon; cmbMode.SelectedIndex = 1; Recalc();
                };
                Ui.Dock(right, lblAlert, Dock.Top);
            }
            Ui.Dock(right, Ui.Row(Ui.L(Lang.T("Vista")), cmbMode, bCalc, bEu, bVerify), Dock.Top);
            Ui.Dock(right, Ui.Row(Ui.L(Lang.T("Stazione A")), txtA, Ui.L(Lang.T("Stazione B")), txtB), Dock.Top);
            Ui.Dock(right, Ui.Row(Ui.L(Lang.T("Quota km")), numH, Ui.L(Lang.T("Elev. min °")), numElev, aurora ? (Control)chkOval : cmbPreset, cmbSp, chkRefr), Dock.Top);
            // dalla 0.8.5 resta solo il plot delle isoflection loci di K9SE: lo scarto per la stazione A non ha senso (decisione dell'autore, 19/12/2026)
            if (!aurora) Ui.Dock(right, Ui.Row(Ui.L(Lang.T("Anno del campo IGRF")), numYear), Dock.Top);
            if (!aurora) Ui.Dock(right, Ui.Row(chkLeg, chkQtf, chkAlfa, Ui.L(Lang.T("Passo delle linee a terra")), cmbStep), Dock.Top);
            else Ui.Dock(right, Ui.Row(chkLeg, chkQtf), Dock.Top);
            Ui.Dock(right, aurora ? Ui.Row(chkCov, chkEll) : Ui.Row(chkCov, chkEcho, Ui.L(Lang.T("Antenna sul suolo m")), numAnt, bCsv), Dock.Top);   // 0.9.0, 0.9.2
            TextBlock help = new TextBlock
            {
                Text = Lang.T("A e B: nominativo (cercato in CALL3) e/o locator; A vuoto = la mia stazione. Clic sinistro sulla mappa = punto di riflessione da verificare (iso-riflessione); clic destro = posizione di B. \"Verifica il punto consigliato\" mostra le linee di iso-riflessione sullo scatter point proposto dal programma."),
                Foreground = Pal.B(Pal.Muted), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6, 3), FontSize = 11.5
            };
            Ui.Dock(right, Ui.HideCompact(help), Dock.Top);   // modalita' compatta: la spiegazione sparisce
            if (aurora)
            {
                lblSw = new TextBlock { Foreground = Pal.B(Pal.Green), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6, 3) };
                kpChart = Ui.Fit(new SimpleChart { Title = "Kp" }, 120, 80);
                Button bFetch = Ui.B(Lang.T("Scarica NOAA adesso"));
                bFetch.Click += (s, e) => StartFetch();
                StackPanel sw = new StackPanel();
                sw.Children.Add(lblSw); sw.Children.Add(kpChart); sw.Children.Add(bFetch);
                Ui.Dock(right, Ui.Box(Lang.T("Meteorologia spaziale (NOAA SWPC)"), Pal.Green, sw), Dock.Top);
                Ui.Dock(right, Ui.Row(chkAuSpots), Dock.Top);
            }
            ScrollViewer svRes = new ScrollViewer { Content = txtRes, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
            Border spotBox = Ui.Box(aurora ? Lang.T("Spot aurora (AU)") : Lang.T("Spot F.A.I."), Pal.Orange, tSpots);
            Ui.Fit(spotBox, 190, 120);
            Ui.Dock(right, spotBox, Dock.Bottom);
            right.Children.Add(Ui.Box(Lang.T("Risultati"), Pal.Azure, svRes));

            // mappa con il riquadro dei QTF in alto a destra
            Grid mg = new Grid();
            mg.Children.Add(map);
            qtf.Width = 330; qtf.Height = 170; qtf.HorizontalAlignment = HorizontalAlignment.Right; qtf.VerticalAlignment = VerticalAlignment.Top; qtf.Margin = new Thickness(0, 34, 8, 0);
            mg.Children.Add(qtf);
            // clic sinistro = punto di riflessione da verificare (iso-riflessione); clic destro = posizione della stazione B
            map.Clicked += (la, lo, rb) =>
            {
                if (rb) txtB.Text = Geo.LatLonToLoc(la, lo, 6);
                else { spLat = la; spLon = lo; if (cmbMode.SelectedIndex != 1) cmbMode.SelectedIndex = 1; }
                Recalc(true);
            };
            Root = Ui.MapAndData(mg, right);
            DefaultView();

            // si ridisegna solo per gli spot che riguardano questa linguetta (aurora: <AU>/<AUR>; F.A.I.: FAI)
            SpotStore.Added += s => { if (aurora ? Filters.IsAuroraSpot(s) : Filters.IsFaiSpot(s)) spotsDirty = true; };
            Station.Changed += () => Recalc();
            DispatcherTimer t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            t.Tick += (s, e) =>
            {
                if (spotsDirty && Root.IsEffectivelyVisible) FillSpots();
                if (aurora && autoFetch && (DateTime.UtcNow - SpaceWeather.LastFetch).TotalMinutes >= 5 && !fetching) StartFetch();
            };
            t.Start();
        }

        bool spotsDirty = true;
        static bool fetching;   // condiviso: una sola richiesta NOAA anche con piu' finestre (cambio di lingua o di tema)
        public static bool autoFetch = true;

        // per le fotografie automatiche
        public void ShotPreset(int i) { cmbPreset.SelectedIndex = i; }
        public string ResultText { get { return txtRes.Text ?? ""; } }
        public void ShotIsoPair(string a, string b, double lat, double lon) { txtA.Text = a; txtB.Text = b; spLat = lat; spLon = lon; cmbMode.SelectedIndex = 1; Recalc(); }
        public PerpPoint LastBest;
        TextBlock lblAlert;
        public void SetAlert(string text)
        {
            if (lblAlert == null) return;
            lblAlert.Text = text ?? "";
            lblAlert.IsVisible = !string.IsNullOrEmpty(text);
        }

        public void ShotPair(string a, string b) { txtA.Text = a; txtB.Text = b; cmbMode.SelectedIndex = 0; Recalc(); }
        public void ShotIsoA(string a, double lat, double lon) { txtA.Text = a; spLat = lat; spLon = lon; cmbMode.SelectedIndex = 1; Recalc(); }
        public void View(double w, double e, double s, double n) { map.SetView(w, e, s, n); }
        public void ShotVerify() { if (LastBest == null) return; spLat = LastBest.Lat; spLon = LastBest.Lon; cmbMode.SelectedIndex = 1; Recalc(); }
        public void ShotIso(double lat, double lon) { txtA.Text = "IC8FAX JN70CN"; txtB.Text = "FA1MXE JN05GQ"; spLat = lat; spLon = lon; cmbMode.SelectedIndex = 1; Recalc(); }

        void DefaultView()
        {
            if (aurora) map.SetView(-35, 55, 38, 80);
            else map.SetView(-15, 35, 34, 60);
        }

        public void Save()
        {
            Config cf = Station.Cfg;
            cf.Set(pfx + "modo", Math.Max(0, cmbMode.SelectedIndex));
            cf.Set(pfx + "a", txtA.Text ?? ""); cf.Set(pfx + "b", txtB.Text ?? "");
            cf.Set(pfx + "quota_km", Ui.V(numH)); cf.Set(pfx + "elev_min", Ui.V(numElev));
            cf.Set(pfx + "ovale", chkOval.IsChecked == true);
            cf.Set(pfx + "rifrazione", chkRefr.IsChecked == true);
            if (!aurora) { cf.Set(pfx + "anno_igrf", Ui.V(numYear)); cf.Set(pfx + "linee_terra", Math.Max(0, cmbIso.SelectedIndex)); if (cmbStep != null) cf.Set(pfx + "passo_linee", Math.Max(0, cmbStep.SelectedIndex)); }
            if (chkLeg != null) { cf.Set(pfx + "legenda", chkLeg.IsChecked == true); cf.Set(pfx + "puntamenti", chkQtf.IsChecked == true); cf.Set(pfx + "etichette_alfa", chkAlfa.IsChecked == true); }
            cf.Set(pfx + "spot_mappa", chkAuSpots.IsChecked == true);
            if (chkCov != null) cf.Set(pfx + "copertura", chkCov.IsChecked == true);
            if (chkEll != null) cf.Set(pfx + "ellisse", chkEll.IsChecked == true);
            if (chkEcho != null) cf.Set(pfx + "eco", chkEcho.IsChecked == true);   // 0.9.2
            if (numAnt != null) cf.Set(pfx + "antenna_m", Ui.V(numAnt));
        }

        // "NOMINATIVO LOCATOR", "LOCATOR" o "NOMINATIVO" -> coordinate
        static bool Parse(string text, out double lat, out double lon, out string name)
        {
            lat = lon = double.NaN; name = "";
            string[] parts = (text ?? "").Trim().ToUpperInvariant().Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            string loc = null;
            foreach (string p in parts) { if (Geo.IsLocator(p) && loc == null) loc = p; else if (name.Length == 0) name = p; }
            if (loc == null && name.Length > 0) loc = CallDb.Lookup(name);
            if (loc == null) return false;
            if (name.Length == 0) name = loc;
            return Geo.LocToLatLon(loc, out lat, out lon);
        }

        double H { get { return Ui.V(numH); } }

        // Calcolo. user = chiesto dall'utente (pulsante, clic, scelta da elenco): se il modello non da' soluzione
        // compare il popup "Calcolo non possibile" e non si mostra nessun altro risultato.
        string impossible;
        string pairKey = "";

        public void Recalc() { Recalc(false); }

        public void Recalc(bool user)
        {
            Geo.K = aurora && chkRefr.IsChecked == true ? 4.0 / 3.0 : 1.0;   // F.A.I.: senza rifrazione, come l'atlante
            try { using (Igrf.At(PresetYear())) RecalcCore(user); }
            finally { Geo.K = 1.0; }
        }

        void RecalcCore(bool user)
        {
            impossible = null;
            string n;
            if (!Parse(txtA.Text, out aLat, out aLon, out n))
            {
                aLat = Station.Lat; aLon = Station.Lon; n = Station.Call.Length > 0 ? Station.Call : Station.Loc;
                aIsStation = true;
            }
            else aIsStation = Station.Valid && Math.Abs(aLat - Station.Lat) < 0.05 && Math.Abs(aLon - Station.Lon) < 0.05;   // 0.9.2
            aName = n;
            if (!Parse(txtB.Text, out bLat, out bLon, out n)) { bLat = double.NaN; n = ""; }
            bName = n;
            string pk = aLat + "|" + aLon + "|" + bLat + "|" + bLon + "|" + H;
            if (pk != pairKey) { pairKey = pk; LastBest = null; }   // lo scatter consigliato vale solo per la coppia con cui e' stato calcolato
            map.Cells.Clear(); map.Lines.Clear(); map.Markers.Clear(); map.Legend.Clear(); map.Info.Clear(); map.LegendTitle = ""; pair0 = pair1 = -1; map.BoxItems.Clear(); map.BoxTitle = map.BoxSub = "";
            qtf.Clear();
            double py = PresetYear();
            map.Caption = (aurora ? "AURORA" : "F.A.I.") + " - " + (double.IsNaN(py) || !Igrf.HasHistory ? Igrf.Info : Lang.F("IGRF-14 dell'anno {0:F0}", Math.Floor(py))) + " - " + Lang.F("quota {0:F0} km", H) + (aurora ? "" : " - " + Lang.T("Terra sferica (atlante FAI)"));
            if (aurora && chkOval.IsChecked == true) DrawOval();
            StringBuilder sb = new StringBuilder();
            if (double.IsNaN(aLat)) impossible = Lang.T("Manca la stazione A: imposta il locator della stazione in alto o scrivilo nella casella Stazione A.");
            else if (cmbMode.SelectedIndex == 1) { if (aurora) Iso(sb); else IsoAtlas(sb); }
            else { if (aurora) Scia(sb); else SciaAtlas(sb); }
            if (impossible == null && chkCov != null && chkCov.IsChecked == true) Coverage(sb);              // 0.9.0, DF5AI [109]
            if (aurora && impossible == null && chkEll != null && chkEll.IsChecked == true) AuroraEllipse(sb);   // 0.9.0, Pocock [111]
            if (!aurora && impossible == null && chkEcho != null && chkEcho.IsChecked == true) SelfEcho(sb);   // 0.9.2, [116]
            if (aurora && impossible == null) AuroraInfo(sb);
            if (aurora && impossible == null && chkAuSpots.IsChecked == true) AuroraSpots(sb);
            if (impossible != null)
            {
                // nessun altro risultato: mappa pulita, nessun testo
                map.Cells.Clear(); map.Lines.Clear(); map.Markers.Clear(); map.Legend.Clear(); map.Info.Clear(); map.LegendTitle = "";
                map.BoxItems.Clear(); map.BoxTitle = map.BoxSub = "";
                qtf.Clear();
                LastBest = null;
                txtRes.Text = "";
                if (user && Program.ScreenshotDir == null)
                {
                    string msg = impossible;
                    Dispatcher.UIThread.Post(async () => await Dialogs.Message(TopLevel.GetTopLevel(Root) as Window, Lang.T("Calcolo non possibile"), msg));
                }
            }
            else txtRes.Text = sb.ToString();
            qtf.IsVisible = (chkQtf == null || chkQtf.IsChecked == true) && cmbMode.SelectedIndex == 0 && qtf.HasData && impossible == null;
            qtf.InvalidateVisual();
            map.InvalidateVisual();
            if (aurora) UpdateSw();
        }

        static Color Dev(double d, bool green)
        {
            // classi di deviazione come Aurora QTF / AuroReflex
            byte a = d <= 1 ? (byte)230 : d <= 1.5 ? (byte)190 : d <= 2 ? (byte)140 : d <= 2.5 ? (byte)95 : d <= 4 ? (byte)70 : d <= 8 ? (byte)45 : (byte)25;
            return green ? Color.FromArgb(a, 40, 220, 60) : Color.FromArgb(a, 255, 30, 30);
        }

        void StationMarks()
        {
            double hr = Geo.HalfHopKm(0, H);
            map.Lines.Add(MapView.Circle(aLat, aLon, hr, Pal.Green, 1.5));
            map.Markers.Add(new MapMarker { Lat = aLat, Lon = aLon, Radius = 6, Fill = Color.FromRgb(30, 200, 60), Stroke = Colors.DarkRed, Label = aName });
            if (!double.IsNaN(bLat))
            {
                map.Lines.Add(MapView.Circle(bLat, bLon, hr, Pal.Green, 1.5));
                map.Markers.Add(new MapMarker { Lat = bLat, Lon = bLon, Radius = 6, Fill = Color.FromRgb(30, 200, 60), Label = bName });
            }
        }

        // ---------------------------------------------------------------- Scia: luogo degli scatter point per A-B
        void Scia(StringBuilder sb)
        {
            StationMarks();
            if (double.IsNaN(bLat)) { sb.AppendLine(Lang.T("Imposta la stazione B (nominativo, locator o clic sulla mappa).")); return; }
            double h = H, maxD = Geo.HalfHopKm(Ui.V(numElev), h);
            double step = 0.2;
            List<PerpPoint> loc = FieldAligned.PairLocus(aLat, aLon, bLat, bLon, h, Tol, Ui.V(numElev), maxD, step);
            Func<double, double, double> w = null;
            if (aurora && chkOval.IsChecked == true && SpaceWeather.Oval != null) w = (la, lo) => SpaceWeather.OvalAt(la, lo) / 30.0;
            PerpPoint best = null; double bestScore = double.MaxValue;
            LastBest = null;
            foreach (PerpPoint p in loc)
            {
                map.Cells.Add(new MapCell { Lat0 = p.Lat - step / 2, Lon0 = p.Lon - step / 2, DLat = step, DLon = step, Fill = Dev(p.Off, false) });
                double dB = Geo.DistanceKmFast(bLat, bLon, p.Lat, p.Lon);
                double eB = Geo.ElevationTo(bLat, bLon, 0, p.Lat, p.Lon, h);
                double azB = Geo.Bearing(bLat, bLon, p.Lat, p.Lon);
                qtf.Add(p.Az, p.Elev, azB, eB, p.Off);
                double score = (p.Off <= 1 ? 0 : 100 + p.Off * 10) + (p.DistKm * p.DistKm + dB * dB) / 1e6;
                if (w != null) score += 5 * (1 - Math.Max(0, Math.Min(1, w(p.Lat, p.Lon))));
                if (!InAuRange(p, bLat, bLon)) score += 3;   // aurora: preferenza per la finestra di Lange-Hesse di ciascuna stazione (mobile)
                if (score < bestScore) { bestScore = score; best = p; }
            }
            map.Legend.Add(new KeyValuePair<string, Color>("0° - 1°", Dev(0.5, false)));
            map.Legend.Add(new KeyValuePair<string, Color>("1° - 1,5°", Dev(1.2, false)));
            map.Legend.Add(new KeyValuePair<string, Color>("1,5° - 2°", Dev(1.8, false)));
            map.Legend.Add(new KeyValuePair<string, Color>("2° - 2,5°", Dev(2.2, false)));
            map.LegendTitle = Lang.T("Deviazione dalla condizione di riflessione");
            double dAB = Geo.DistanceKm(aLat, aLon, bLat, bLon);
            sb.AppendLine(Lang.F("Scia degli scatter point possibili {0} - {1} ({2:F0} km), quota {3:F0} km", aName, bName, dAB, h));
            sb.AppendLine(Lang.F("Celle del luogo entro 2,5°: {0} (passo {1}°); entrambe le stazioni vedono il punto sopra {2:F1}° di elevazione{3}.", loc.Count, step.ToString(CultureInfo.CurrentCulture), Ui.V(numElev), Geo.K > 1 ? Lang.T(", con la rifrazione (4/3)") : ""));
            if (best == null)
            {
                impossible = Lang.F("Per il modello nessun punto alla quota di {0:F0} km, visto da entrambe le stazioni ({1} e {2}), soddisfa la condizione di riflessione entro 2,5°.", h, aName, bName);
                return;
            }
            LastBest = best;
            double dBb = Geo.DistanceKm(bLat, bLon, best.Lat, best.Lon);
            best.DistKm = Geo.DistanceKm(aLat, aLon, best.Lat, best.Lon);   // nel luogo c'e' la distanza veloce: qui quella sulla geodetica
            sb.AppendLine();
            sb.AppendLine(Lang.T("Scatter point più probabile (deviazione minima e tratta più corta):"));
            sb.AppendLine(Lang.F("  {0}  ({1:F2}°, {2:F2}°)  deviazione {3:F2}°", Geo.LatLonToLoc(best.Lat, best.Lon, 6), best.Lat, best.Lon, best.Off));
            sb.AppendLine(Lang.F("  {0}: QTF {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", aName, best.Az, best.Elev, best.DistKm));
            sb.AppendLine(Lang.F("  {0}: QTF {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", bName, Geo.Bearing(bLat, bLon, best.Lat, best.Lon), Geo.ElevationTo(bLat, bLon, 0, best.Lat, best.Lon, h), dBb));
            sb.AppendLine(Lang.F("  Inclinazione magnetica nel punto: {0:F1}°", Geo.InclinationDeg(best.Lat, best.Lon)));
            map.Markers.Add(new MapMarker { Lat = best.Lat, Lon = best.Lon, Radius = 9, Fill = Pal.Yellow, Ring = true, Label = Geo.LatLonToLoc(best.Lat, best.Lon, 4), LabelColor = Pal.Yellow });
            map.Lines.Add(MapView.GreatCircle(aLat, aLon, best.Lat, best.Lon, Pal.Yellow, 1.2, true));
            map.Lines.Add(MapView.GreatCircle(bLat, bLon, best.Lat, best.Lon, Pal.Yellow, 1.2, true));
            map.Info.Add(Lang.F("{0}: QTF {1:F0}°  el {2:F0}°", aName, best.Az, best.Elev));
            map.Info.Add(Lang.F("{0}: QTF {1:F0}°  el {2:F0}°", bName, Geo.Bearing(bLat, bLon, best.Lat, best.Lon), Geo.ElevationTo(bLat, bLon, 0, best.Lat, best.Lon, h)));
            if (aurora) QtfRange(sb, loc, best);
            if (aurora) AuroraNotes(sb, best);
            // scatter noti vicini alla scia
            foreach (string[] k in KnownSp)
            {
                double la = double.Parse(k[1], CultureInfo.InvariantCulture), lo = double.Parse(k[2], CultureInfo.InvariantCulture);
                double bestD = double.MaxValue;
                foreach (PerpPoint p in loc) if (p.Off <= 1.5) bestD = Math.Min(bestD, Geo.DistanceKm(la, lo, p.Lat, p.Lon));
                if (bestD < 150) sb.AppendLine(Lang.F("  La scia passa a {0:F0} km dallo scatter noto {1}.", bestD, k[0]));
            }
            sb.AppendLine();
            sb.AppendLine(Lang.T("Riquadro in alto a destra: QTF ed elevazione verso ogni punto della scia, rosso = A, verde = B (più intenso = deviazione minore)."));
        }

        // ---------------------------------------------------------------- Iso-riflessione per un punto di riflessione
        // Linee di iso-riflessione (isoflection loci, K9SE / AuroReflex): per ogni punto al suolo G la somma
        // S = c(A) + c(G) dei contorni; S = 0 = condizione di riflessione esatta. Schemi scuri: fasce colorate;
        // schemi chiari: linee spesse (curve di livello 0, ±1, ±2, ±4, ±8, ±16 gradi).
        static readonly double[] IsoLevels = { 0, 1, 2, 4, 8, 16 };
        static Color IsoColor(int k, bool light)
        {
            Color[] dark = { Color.FromRgb(255, 40, 40), Color.FromRgb(255, 140, 30), Color.FromRgb(250, 225, 60), Color.FromRgb(90, 220, 90), Color.FromRgb(60, 200, 230), Color.FromRgb(110, 120, 255) };
            Color[] lite = { Color.FromRgb(190, 0, 0), Color.FromRgb(230, 90, 0), Color.FromRgb(170, 130, 0), Color.FromRgb(20, 140, 40), Color.FromRgb(0, 120, 160), Color.FromRgb(50, 60, 190) };
            return (light ? lite : dark)[Math.Max(0, Math.Min(5, k))];
        }
        static double IsoWidth(int k) { double[] w = { 5, 4, 3.2, 2.6, 2.1, 1.7 }; return w[Math.Max(0, Math.Min(5, k))]; }

        static double Contour(Geo.V3 sp, Geo.V3 b, Geo.V3 x) { return Math.Asin(Math.Max(-1, Math.Min(1, (sp - x).Unit.Dot(b)))) * Geo.R2D; }

        void Iso(StringBuilder sb)
        {
            StationMarks();
            double h = H;
            if (double.IsNaN(spLat))
            {
                sb.AppendLine(Lang.T("Clic sinistro sulla mappa per scegliere il punto di riflessione da verificare, oppure \"Verifica il punto consigliato\"."));
                return;
            }
            Geo.V3 sp = Geo.Ecef(spLat, spLon, h);
            Geo.V3 b = Geo.FieldDir(sp);
            double cA = Contour(sp, b, Geo.Ecef(aLat, aLon, Station.AltKm));   // contorno di A (K9SE)
            double dA = Geo.DistanceKm(aLat, aLon, spLat, spLon), eA = Geo.ElevationTo(aLat, aLon, Station.AltKm, spLat, spLon, h), azA = Geo.Bearing(aLat, aLon, spLat, spLon);
            if (eA < Ui.V(numElev)) { impossible = Lang.F("Il punto di riflessione {0} è sotto l'orizzonte di {1} alla quota di {2:F0} km (elevazione {3:F1}°).", Geo.LatLonToLoc(spLat, spLon, 6), aName, h, eA); return; }
            double dB = double.NaN, eB = double.NaN, azB = double.NaN, devB = double.NaN;
            if (!double.IsNaN(bLat))
            {
                dB = Geo.DistanceKm(bLat, bLon, spLat, spLon); eB = Geo.ElevationTo(bLat, bLon, 0, spLat, spLon, h); azB = Geo.Bearing(bLat, bLon, spLat, spLon);
                devB = Math.Abs(cA + Contour(sp, b, Geo.Ecef(bLat, bLon, 0)));
                if (eB < Ui.V(numElev)) { impossible = Lang.F("Il punto di riflessione {0} è sotto l'orizzonte di {1} alla quota di {2:F0} km (elevazione {3:F1}°).", Geo.LatLonToLoc(spLat, spLon, 6), bName, h, eB); return; }
            }
            double hr = Geo.HalfHopKm(0, h);
            map.Lines.Add(MapView.Circle(spLat, spLon, hr, Pal.Red, 1.5));

            // griglia al suolo entro l'orizzonte del punto: valore con segno S = c(A) + c(G)
            double dl = hr / 111.0, cl = Math.Max(0.15, Math.Cos(spLat * Geo.D2R)), dlo = dl / cl;
            double stLa = 0.15, stLo = 0.15 / Math.Max(0.3, cl);
            int nLa = (int)(2 * dl / stLa) + 2, nLo = (int)(2 * dlo / stLo) + 2;
            double la0 = spLat - dl, lo0 = spLon - dlo;
            double[,] S = new double[nLa, nLo];
            for (int i = 0; i < nLa; i++)
                for (int j = 0; j < nLo; j++)
                {
                    double la = la0 + i * stLa, lo = lo0 + j * stLo;
                    if (la > 89 || la < -89 || Geo.DistanceKm(spLat, spLon, la, lo) > hr) { S[i, j] = double.NaN; continue; }
                    S[i, j] = cA + Contour(sp, b, Geo.Ecef(la, lo, 0));
                }
            bool light = Themes.Light;
            if (!light)
            {
                // fasce colorate
                for (int i = 0; i < nLa; i++)
                    for (int j = 0; j < nLo; j++)
                    {
                        double v = Math.Abs(S[i, j]);
                        if (double.IsNaN(v) || v > 16) continue;
                        int k = v <= 0.5 ? 0 : v <= 1 ? 1 : v <= 2 ? 2 : v <= 4 ? 3 : v <= 8 ? 4 : 5;
                        Color c = IsoColor(k, false);
                        byte a = (byte)(k == 0 ? 230 : k == 1 ? 190 : k == 2 ? 150 : k == 3 ? 115 : k == 4 ? 85 : 60);
                        map.Cells.Add(new MapCell { Lat0 = la0 + i * stLa - stLa / 2, Lon0 = lo0 + j * stLo - stLo / 2, DLat = stLa, DLon = stLo, Fill = Color.FromArgb(a, c.R, c.G, c.B) });
                    }
            }
            else
            {
                // linee spesse: curve di livello con il metodo dei quadrati marcianti
                for (int k = 0; k < IsoLevels.Length; k++)
                    foreach (double lev in k == 0 ? new[] { 0.0 } : new[] { IsoLevels[k], -IsoLevels[k] })
                    {
                        Color c = IsoColor(k, true); double w = IsoWidth(k);
                        bool labelled = false;
                        for (int i = 0; i < nLa - 1; i++)
                            for (int j = 0; j < nLo - 1; j++)
                            {
                                double v00 = S[i, j] - lev, v01 = S[i, j + 1] - lev, v10 = S[i + 1, j] - lev, v11 = S[i + 1, j + 1] - lev;
                                if (double.IsNaN(v00) || double.IsNaN(v01) || double.IsNaN(v10) || double.IsNaN(v11)) continue;
                                List<Point> pts = new List<Point>(4);
                                double y0 = la0 + i * stLa, x0 = lo0 + j * stLo;
                                if ((v00 < 0) != (v01 < 0)) pts.Add(new Point(x0 + stLo * v00 / (v00 - v01), y0));
                                if ((v10 < 0) != (v11 < 0)) pts.Add(new Point(x0 + stLo * v10 / (v10 - v11), y0 + stLa));
                                if ((v00 < 0) != (v10 < 0)) pts.Add(new Point(x0, y0 + stLa * v00 / (v00 - v10)));
                                if ((v01 < 0) != (v11 < 0)) pts.Add(new Point(x0 + stLo, y0 + stLa * v01 / (v01 - v11)));
                                for (int q = 0; q + 1 < pts.Count; q += 2)
                                {
                                    MapLine l = new MapLine { Color = c, Width = w };
                                    l.Pts.Add(pts[q]); l.Pts.Add(pts[q + 1]);
                                    map.Lines.Add(l);
                                }
                                if (!labelled && pts.Count >= 2 && (i + j) % 7 == 0)
                                {
                                    labelled = true;
                                    map.Markers.Add(new MapMarker { Lat = pts[0].Y, Lon = pts[0].X, Radius = 0.1, Fill = c, Stroke = c, Label = lev.ToString("+0;-0;0", CultureInfo.InvariantCulture) + "°", LabelColor = c });
                                }
                            }
                    }
            }
            map.Markers.Add(new MapMarker { Lat = spLat, Lon = spLon, Radius = 10, Fill = Pal.Red, Ring = true, Label = Geo.LatLonToLoc(spLat, spLon, 6), LabelColor = Pal.Red });
            map.Lines.Add(MapView.GreatCircle(aLat, aLon, spLat, spLon, Pal.Yellow, 1.4, true));
            if (!double.IsNaN(bLat)) map.Lines.Add(MapView.GreatCircle(bLat, bLon, spLat, spLon, Pal.Yellow, 1.4, true));
            map.Info.Add(Lang.F("{0}: azimut {1:F0}°  elevazione {2:F0}°", aName, azA, eA));
            if (!double.IsNaN(bLat)) map.Info.Add(Lang.F("{0}: azimut {1:F0}°  elevazione {2:F0}°", bName, azB, eB));
            for (int k = 0; k < IsoLevels.Length; k++)
                map.Legend.Add(new KeyValuePair<string, Color>((k == 0 ? "0°" : "±" + IsoLevels[k].ToString(CultureInfo.InvariantCulture) + "°"), IsoColor(k, light)));
            map.LegendTitle = Lang.T("Iso-riflessione: deviazione dalla condizione di riflessione");

            // verdetto sul punto scelto
            sb.AppendLine(Lang.F("Punto di riflessione {0} ({1:F2}°, {2:F2}°) a {3:F0} km di quota", Geo.LatLonToLoc(spLat, spLon, 6), spLat, spLon, h));
            sb.AppendLine(Lang.F("{0}: azimut {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km, contorno K9SE {4:+0.0;-0.0}°", aName, azA, eA, dA, cA));
            if (!double.IsNaN(bLat))
            {
                sb.AppendLine(Lang.F("{0}: azimut {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", bName, azB, eB, dB));
                string verdict = devB <= 1 ? Lang.T("SODDISFACENTE (entro 1°)") : devB <= 2.5 ? Lang.T("ACCETTABILE (entro 2,5°, tolleranza di Lange-Hesse ±2-3°)") : Lang.T("NON SODDISFACENTE (oltre 2,5°)");
                sb.AppendLine(Lang.F("Deviazione della coppia {0} - {1}: {2:F2}°  ->  {3}", aName, bName, devB, verdict));
                if (LastBest != null) sb.AppendLine(Lang.F("Scatter point consigliato dal programma: {0} (deviazione {1:F2}°), a {2:F0} km da questo punto.", Geo.LatLonToLoc(LastBest.Lat, LastBest.Lon, 6), LastBest.Off, Geo.DistanceKm(LastBest.Lat, LastBest.Lon, spLat, spLon)));
            }
            else sb.AppendLine(Lang.T("Imposta la stazione B (o clic destro sulla mappa) per il verdetto sulla coppia."));
            sb.AppendLine(Lang.F("Inclinazione magnetica nel punto: {0:F1}°", Geo.InclinationDeg(spLat, spLon)));
            sb.AppendLine();
            sb.AppendLine(Lang.T("Ricevono la stazione A attraverso questo punto le stazioni sulla linea 0° (rossa); le linee ±1, ±2, ±4, ±8, ±16° dicono di quanto si scostano le altre. Clic sinistro su un altro punto per verificarlo."));
            sb.AppendLine(Lang.T("Cerchio verde: orizzonte delle stazioni alla quota dello strato; cerchio rosso: zona da cui il punto di riflessione è visibile."));
        }

        // ---------------------------------------------------------------- F.A.I. come l'atlante FAI Europa (18/12/2026)
        // Scia della coppia: luogo alfa1+alfa2 = 180 gradi a 110 km (spesso), 100 km e 120 km, linee di scarto +-1 e +-3 gradi,
        // fasce |scarto| < 0,5 / 1,5 / 3 gradi, limite di visibilita'; scatter point consigliato tra i punti entro 1,5 gradi.
        FaiAtlas.Grid g100, g110, g120;
        string gridKey = "";

        void PairGrids()
        {
            // quota selezionabile (richiesta dell'autore, 19/12/2026: "se troviamo qualche radar, poi ci facciamo guidare"):
            // luogo principale alla quota scelta (Quota km), tratteggi a 10 km sotto e sopra; di partenza 110 km come l'atlante
            double h = H;
            string k = aLat + "|" + aLon + "|" + bLat + "|" + bLon + "|" + Ui.V(numElev) + "|" + Igrf.Epoch + "|" + Igrf.Loaded + "|" + h + "|" + FaiAtlas.Tol;
            if (k == gridKey && g110 != null) return;
            double minEl = Ui.V(numElev);
            g100 = FaiAtlas.PairGrid(aLat, aLon, bLat, bLon, h - 10, 0.2, minEl);
            g110 = FaiAtlas.PairGrid(aLat, aLon, bLat, bLon, h, 0.2, minEl);
            g120 = FaiAtlas.PairGrid(aLat, aLon, bLat, bLon, h + 10, 0.2, minEl);
            gridKey = k;
        }

        // miglioria mia (0.8.4): legenda nel fumetto in rilievo come l'atlante (coppia, data, km, centro; campioni con lo stile delle linee)
        void BoxLine(string t, Color c, double w, bool dashed) { map.BoxItems.Add(new MapBoxItem { Text = t, Color = c, Kind = 1, Width = w, Dashed = dashed }); }
        void AtlasLegend()
        {
            Color r = FaiAtlas.Rosso;
            BoxLine(Lang.F("luogo α1+α2 = 180° a {0:F0} km", H), r, 3, false);
            BoxLine(Lang.F("stesso luogo a {0:F0} km (tratteggio)", H - 10), Color.FromRgb(37, 99, 235), 2, true);
            BoxLine(Lang.F("stesso luogo a {0:F0} km (tratteggio)", H + 10), Color.FromRgb(5, 150, 105), 2, true);
            BoxLine(Lang.T("scarto ±1° (tratteggio), linee sottili ±3°"), Color.FromArgb(204, r.R, r.G, r.B), 1.2, true);
            map.BoxItems.Add(new MapBoxItem { Text = Lang.T("fascia |scarto| < 0,5° · 1,5° · 3°"), Color = Color.FromArgb(89, r.R, r.G, r.B), Kind = 0 });
            BoxLine(Lang.T("limite di visibilità da una delle due stazioni"), Color.FromRgb(100, 116, 139), 1.5, true);
        }

        // titolo e sottotitolo del fumetto: coppia; data e ora (ultimo spot della coppia, anno del caso o ora del calcolo), km, centro, coppie
        void SetBox(double cLat, double cLon, int pairs)
        {
            map.BoxTitle = double.IsNaN(bLat) ? aName : aName + " – " + bName;
            DateTime last = DateTime.MinValue;
            if (!double.IsNaN(bLat))
                foreach (Spot x in SpotStore.Recent(60 * 24 * 30, q => q.HasBoth))
                {
                    bool ab = Geo.DistanceKmFast(x.LatS, x.LonS, aLat, aLon) < 20 && Geo.DistanceKmFast(x.LatD, x.LonD, bLat, bLon) < 20;
                    bool ba = Geo.DistanceKmFast(x.LatS, x.LonS, bLat, bLon) < 20 && Geo.DistanceKmFast(x.LatD, x.LonD, aLat, aLon) < 20;
                    if ((ab || ba) && x.Utc > last) last = x.Utc;
                }
            // correzione (0.8.4): senza spot della coppia si mostra l'anno solo se il campo e' di un altro anno (caso datato o anno scelto),
            // altrimenti la data e l'ora del calcolo
            double py = PresetYear();
            bool other = !double.IsNaN(py) && (int)Math.Floor(py) != DateTime.UtcNow.Year;
            string when = last > DateTime.MinValue ? last.ToString("d MMMM yyyy HH:mm", CultureInfo.CurrentCulture) + " UTC"
                : other ? Math.Floor(py).ToString(CultureInfo.InvariantCulture)
                : DateTime.UtcNow.ToString("d MMMM yyyy HH:mm", CultureInfo.CurrentCulture) + " UTC";
            string loc = double.IsNaN(cLat) ? "—" : Geo.LatLonToLoc(cLat, cLon, 4);
            string sub = double.IsNaN(bLat) ? Lang.F("{0} · centro {1}", when, loc) : Lang.F("{0} · {1:F0} km · centro {2}", when, Geo.DistanceKm(aLat, aLon, bLat, bLon), loc);
            if (pairs > 0) sub += " " + Lang.F("({0} coppie)", pairs);
            map.BoxSub = sub;
        }

        // angoli tra raggio e campo nel punto (lat, lon) a 110 km o alla quota scelta: alfa1, alfa2, somma, scarto
        void AngleLines(StringBuilder sb, double la, double lo, double h)
        {
            Geo.V3 s = FaiAtlas.P(la, lo, h), b = FaiAtlas.B(la, lo, h);
            double a1 = FaiAtlas.Alpha(FaiAtlas.C(s, b, FaiAtlas.P(aLat, aLon, 0)));
            sb.AppendLine(Lang.F("  α1 ({0}) = {1:F1}°", aName, a1));
            if (double.IsNaN(bLat)) return;
            double a2 = FaiAtlas.Alpha(FaiAtlas.C(s, b, FaiAtlas.P(bLat, bLon, 0))), sc = a1 + a2 - 180;
            string v = Math.Abs(sc) < FaiAtlas.Tol ? (Math.Abs(FaiAtlas.Tol - 1.5) < 1e-9 ? Lang.T("coerente (entro 1,5°, tolleranza dell'atlante)") : Lang.F("coerente (entro {0}°)", FaiAtlas.Tol.ToString("0.0#", CultureInfo.CurrentCulture))) : Math.Abs(sc) < 3 ? Lang.T("da verificare (entro 3°)") : Lang.T("non coerente (oltre 3°)");
            sb.AppendLine(Lang.F("  α2 ({0}) = {1:F1}°, somma {2:F1}°, scarto {3:+0.0;-0.0;0.0}°: {4}", bName, a2, a1 + a2, sc, v));
        }

        void SciaAtlas(StringBuilder sb)
        {
            StationMarks();
            if (double.IsNaN(bLat)) { sb.AppendLine(Lang.T("Imposta la stazione B (nominativo, locator o clic sulla mappa).")); return; }
            double h = H, minEl = Ui.V(numElev);
            PairGrids();
            FaiAtlas.Grid gh = g110;   // il luogo principale e' gia' alla quota scelta
            pair0 = map.Lines.Count;
            FaiAtlas.DrawPair(g100, g110, g120, minEl, map.Cells, map.Lines);
            pair1 = map.Lines.Count;
            LastBest = null;
            // "furbata" dell'autore (18/12/2026): il punto della scia piu' congruente e' anche quello per cui passano piu' spot F.A.I.
            // recenti delle altre coppie (scarto entro 1,5 gradi); su quel punto si proiettano le linee a terra
            List<Spot> oth = new List<Spot>();
            foreach (Spot x in SpotStore.Recent(Filters.FaiMinutes, q => q.HasBoth && Filters.IsFaiSpot(q)))
            {
                if (Geo.DistanceKmFast(x.LatS, x.LonS, aLat, aLon) < 20 && Geo.DistanceKmFast(x.LatD, x.LonD, bLat, bLon) < 20) continue;
                if (Geo.DistanceKmFast(x.LatS, x.LonS, bLat, bLon) < 20 && Geo.DistanceKmFast(x.LatD, x.LonD, aLat, aLon) < 20) continue;
                oth.Add(x);
                if (oth.Count >= 40) break;
            }
            int bestCount = 0;
            PerpPoint best = null; double bestScore = double.MaxValue; int n = 0;
            for (int y = 0; y < gh.Ny; y++)
                for (int x = 0; x < gh.Nx; x++)
                {
                    double f = gh.V(y, x);
                    if (double.IsNaN(f) || Math.Abs(f) > FaiAtlas.Tol) continue;
                    double la = gh.La0 + y * gh.St, lo = gh.Lo0 + x * gh.St;
                    double dA = Geo.DistanceKmFast(aLat, aLon, la, lo), dB = Geo.DistanceKmFast(bLat, bLon, la, lo);
                    PerpPoint p = new PerpPoint { Lat = la, Lon = Geo.Norm180(lo), DistKm = dA, Az = Geo.Bearing(aLat, aLon, la, lo), Elev = gh.Ea[y * gh.Nx + x], Off = Math.Abs(f) };
                    Geo.V3 s = FaiAtlas.P(la, lo, h);
                    qtf.Add(p.Az, p.Elev, Geo.Bearing(bLat, bLon, la, lo), FaiAtlas.El(FaiAtlas.P(bLat, bLon, 0), s), p.Off);
                    double score = (p.Off <= 0.5 ? 0 : 100 + p.Off * 10) + (dA * dA + dB * dB) / 1e6;
                    int cnt = 0;
                    if (oth.Count > 0)
                    {
                        Geo.V3 bv = FaiAtlas.B(la, lo, h);
                        foreach (Spot o in oth)
                        {
                            Geo.V3 p1 = FaiAtlas.P(o.LatS, o.LonS, 0), p2 = FaiAtlas.P(o.LatD, o.LonD, 0);
                            if (FaiAtlas.El(p1, s) <= minEl || FaiAtlas.El(p2, s) <= minEl) continue;
                            if (Math.Abs(FaiAtlas.C(s, bv, p1) + FaiAtlas.C(s, bv, p2)) < FaiAtlas.Tol) cnt++;
                        }
                        score -= 1000 * cnt;
                    }
                    if (score < bestScore) { bestScore = score; best = p; bestCount = cnt; }
                    n++;
                }
            AtlasLegend();
            double dAB = Geo.DistanceKm(aLat, aLon, bLat, bLon);
            sb.AppendLine(Lang.F("Scia degli scatter point possibili {0} - {1} ({2:F0} km), quota {3:F0} km", aName, bName, dAB, h));
            sb.AppendLine(TolT(Lang.F("Calcolo come l'atlante FAI Europa: Terra sferica di 6371 km, campo IGRF-14 (grado 13) dell'anno {0:F0} nel punto, condizione α1 + α2 = 180° (K9SE/K4GFG), tolleranza 1,5°.", Math.Floor(Igrf.Epoch))));
            sb.AppendLine(TolT(Lang.F("Punti del luogo entro 1,5° (passo 0,2°): {0}; entrambe le stazioni vedono il punto sopra {1:F1}° di elevazione.", n, minEl)));
            if (best == null)
            {
                SetBox(double.NaN, double.NaN, 0);
                impossible = TolT(Lang.F("Per il modello nessun punto alla quota di {0:F0} km, visto da entrambe le stazioni ({1} e {2}), soddisfa la condizione α1 + α2 = 180° entro 1,5°.", h, aName, bName));
                return;
            }
            LastBest = best;
            SetBox(best.Lat, best.Lon, bestCount);
            double dBb = Geo.DistanceKm(bLat, bLon, best.Lat, best.Lon);
            best.DistKm = Geo.DistanceKm(aLat, aLon, best.Lat, best.Lon);
            Geo.V3 sb0 = FaiAtlas.P(best.Lat, best.Lon, h);
            double elB = FaiAtlas.El(FaiAtlas.P(bLat, bLon, 0), sb0);
            sb.AppendLine();
            sb.AppendLine(Lang.T("Scatter point più probabile (deviazione minima e tratta più corta):"));
            sb.AppendLine(Lang.F("  {0}  ({1:F2}°, {2:F2}°)  deviazione {3:F2}°", Geo.LatLonToLoc(best.Lat, best.Lon, 6), best.Lat, best.Lon, best.Off));
            sb.AppendLine(Lang.F("  {0}: QTF {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", aName, best.Az, best.Elev, best.DistKm));
            sb.AppendLine(Lang.F("  {0}: QTF {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", bName, Geo.Bearing(bLat, bLon, best.Lat, best.Lon), elB, dBb));
            AngleLines(sb, best.Lat, best.Lon, h);
            sb.AppendLine(Lang.F("  Inclinazione magnetica nel punto: {0:F1}°", Geo.InclinationDeg(best.Lat, best.Lon)));
            FaiExtras(sb, best, h);   // 0.9.2
            if (oth.Count > 0) sb.AppendLine(TolT(Lang.F("  Per questo punto passano anche {0} spot F.A.I. recenti di altre coppie su {1} (scarto entro 1,5°).", bestCount, oth.Count)));
            // linee a terra dal punto piu' congruente (come la scheda QSO dell'atlante, ma con il punto scelto dal programma)
            bool k9 = true;   // solo isoflection loci di K9SE (0.8.5)
            Ground(best.Lat, best.Lon, h, minEl, k9, FaiAtlas.C(sb0, FaiAtlas.B(best.Lat, best.Lon, h), FaiAtlas.P(aLat, aLon, 0)));
            RaisePair();
            sb.AppendLine(k9 ? Lang.T("  Linee a terra (isoflection loci di K9SE) proiettate dal punto più congruente della scia.") : Lang.T("  Linee a terra (scarto per la stazione A) proiettate dal punto più congruente della scia: B sta sulla linea 0°."));
            map.Markers.Add(new MapMarker { Lat = best.Lat, Lon = best.Lon, Radius = 9, Fill = Pal.Yellow, Ring = true, Label = Geo.LatLonToLoc(best.Lat, best.Lon, 4), LabelColor = Pal.Yellow });
            map.Lines.Add(MapView.GreatCircle(aLat, aLon, best.Lat, best.Lon, Pal.Yellow, 1.2, true));
            map.Lines.Add(MapView.GreatCircle(bLat, bLon, best.Lat, best.Lon, Pal.Yellow, 1.2, true));
            map.Info.Add(Lang.F("{0}: QTF {1:F0}°  el {2:F0}°", aName, best.Az, best.Elev));
            map.Info.Add(Lang.F("{0}: QTF {1:F0}°  el {2:F0}°", bName, Geo.Bearing(bLat, bLon, best.Lat, best.Lon), elB));
            foreach (string[] k in KnownSp)
            {
                double la = double.Parse(k[1], CultureInfo.InvariantCulture), lo = double.Parse(k[2], CultureInfo.InvariantCulture);
                double bestD = double.MaxValue;
                for (int y = 0; y < gh.Ny; y++)
                    for (int x = 0; x < gh.Nx; x++)
                    {
                        double f = gh.V(y, x);
                        if (double.IsNaN(f) || Math.Abs(f) > FaiAtlas.Tol) continue;
                        bestD = Math.Min(bestD, Geo.DistanceKmFast(la, lo, gh.La0 + y * gh.St, gh.Lo0 + x * gh.St));
                    }
                if (bestD < 150) sb.AppendLine(Lang.F("  La scia passa a {0:F0} km dallo scatter noto {1}.", bestD, k[0]));
            }
            sb.AppendLine();
            sb.AppendLine(Lang.T("Riquadro in alto a destra: QTF ed elevazione verso ogni punto della scia, rosso = A, verde = B (più intenso = deviazione minore)."));
            sb.AppendLine(Lang.T("Clic sinistro su un punto della scia: linee a terra (isoflection loci) da quel punto."));
        }

        // Linee a terra da un punto di diffusione, fino a +-20 gradi.
        //  0: isoflection loci di K9SE (SE-PROP, FLD-ALGN; Kneisel, QST gennaio 1982, fig. 4): curve di uguale angolo c(G) dal punto;
        //     una stazione sulla linea +x collega una stazione sulla linea -x, dall'altra parte della linea nera 0°;
        //     l'evidenziatore giallo segna le zone dei corrispondenti della stazione A (|c(G) + c(A)| < 1,5).
        //  1: scarto per la stazione A come l'atlante: dove deve stare il corrispondente perche' alfa(A) + alfa(G) - 180 valga il livello.
        static readonly double[] IsoLv = { 1, 2, 3, 4, 5, 10, 15, 20 };
        // passo delle linee a terra (richiesta dell'autore, 19/12/2026): come l'atlante, oppure 1, 2, 5, 10 gradi fino a +-20
        double[] Levels()
        {
            int st = cmbStep == null ? 0 : cmbStep.SelectedIndex;
            double d = st == 1 ? 1 : st == 2 ? 2 : st == 3 ? 5 : st == 4 ? 10 : 0;
            if (d <= 0) return IsoLv;
            List<double> l = new List<double>();
            for (double v = d; v <= 20.001; v += d) l.Add(v);
            return l.ToArray();
        }
        // colore per un livello qualsiasi: quelli dell'atlante, interpolati tra i livelli vicini
        static Color Lerp(Color a, Color b, double t) { return Color.FromRgb((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t)); }
        static Color SignColorAny(double lev)
        {
            double m = Math.Abs(lev), sg = Math.Sign(lev);
            if (m <= 5 || Math.Abs(m - 10) < 1e-6 || Math.Abs(m - 15) < 1e-6 || m >= 20) return SignColor(Math.Round(lev));
            double lo = m < 10 ? 5 : m < 15 ? 10 : 15;
            return Lerp(SignColor(sg * lo), SignColor(sg * (lo + 5)), (m - lo) / 5);
        }
        static Color PairColorAny(double m)
        {
            int i = Array.IndexOf(IsoLv, m);
            if (i >= 0) return PairColor(i);
            int j = 0; while (j < IsoLv.Length - 1 && IsoLv[j + 1] < m) j++;
            return Lerp(PairColor(j), PairColor(j + 1), (m - IsoLv[j]) / (IsoLv[j + 1] - IsoLv[j]));
        }
        static Color PairColor(int i)
        {
            Color[] c = { Color.FromRgb(220, 38, 38), Color.FromRgb(249, 115, 22), Color.FromRgb(202, 138, 4), Color.FromRgb(22, 163, 74), Color.FromRgb(8, 145, 178), Color.FromRgb(37, 99, 235), Color.FromRgb(124, 58, 237), Color.FromRgb(219, 39, 119) };
            return c[Math.Max(0, Math.Min(c.Length - 1, i))];
        }
        // colori dell'atlante per -5..+5, prolungati fino a +-20
        static Color SignColor(double lev)
        {
            switch ((int)lev)
            {
                case -20: return Color.FromRgb(68, 64, 60);
                case -15: return Color.FromRgb(120, 53, 15);
                case -10: return Color.FromRgb(146, 64, 14);
                case -5: return Color.FromRgb(127, 29, 29);
                case -4: return Color.FromRgb(220, 38, 38);
                case -3: return Color.FromRgb(249, 115, 22);
                case -2: return Color.FromRgb(234, 179, 8);
                case -1: return Color.FromRgb(132, 204, 22);
                case 1: return Color.FromRgb(6, 182, 212);
                case 2: return Color.FromRgb(59, 130, 246);
                case 3: return Color.FromRgb(99, 102, 241);
                case 4: return Color.FromRgb(168, 85, 247);
                case 5: return Color.FromRgb(219, 39, 119);
                case 10: return Color.FromRgb(157, 23, 77);
                case 15: return Color.FromRgb(131, 24, 67);
                default: return Color.FromRgb(80, 7, 36);
            }
        }
        static Color Vis(Color c, bool light) { return light ? c : Color.FromRgb((byte)((c.R + 255) / 2), (byte)((c.G + 255) / 2), (byte)((c.B + 255) / 2)); }

        // linee a terra dal punto di diffusione (sLat, sLon, quota h): scarto per A (atlante) o isoflection loci (K9SE), fino a +-20 gradi
        // miglioria mia (0.8.3): il luogo della coppia (110 km rosso, 100 e 120 km, linee +-1 e +-3) va sopra le linee a terra, che altrimenti lo coprono
        int pair0 = -1, pair1 = -1;
        void RaisePair()
        {
            if (pair0 < 0 || pair1 <= pair0 || pair1 > map.Lines.Count) { pair0 = pair1 = -1; return; }
            List<MapLine> seg = map.Lines.GetRange(pair0, pair1 - pair0);
            map.Lines.RemoveRange(pair0, pair1 - pair0);
            map.Lines.AddRange(seg);
            pair0 = pair1 = -1;
        }
        // tolleranza scelta nelle Impostazioni (richiesta dell'autore, 19/12/2026): i testi tradotti dicono 1,5 gradi (atlante),
        // qui si mette il valore in uso con lo stesso separatore decimale
        // etichette alfa come I3LDS (DUBUS 3/86) e DL4MEA (DUBUS 1/87): alfa = 90 - c, i contorni vanno da 80 a 100
        // (miglioria approvata dall'autore, 19/12/2026); la linea 0 e' alfa 90
        bool AlfaOn => chkAlfa == null || chkAlfa.IsChecked == true;
        string Alfa(double c, string fmt) => AlfaOn ? " (α " + (90 - c).ToString(fmt, CultureInfo.CurrentCulture) + "°)" : "";

        static string TolT(string t)
        {
            if (Math.Abs(FaiAtlas.Tol - 1.5) < 1e-9) return t;
            string c = FaiAtlas.Tol.ToString("0.0#", CultureInfo.InvariantCulture);
            return System.Text.RegularExpressions.Regex.Replace(t, @"(?<![\d.,])1([.,])5(?=\s?°)", m => c.Replace(".", m.Groups[1].Value));
        }
        static Color Evid(bool light) { return light ? Color.FromArgb(120, 255, 230, 0) : Color.FromArgb(95, 255, 230, 0); }   // giallo evidenziatore
        void Ground(double sLat, double sLon, double h, double minEl, bool k9, double cA)
        {
            double spLat = sLat, spLon = sLon;
            Geo.V3 sp = FaiAtlas.P(sLat, sLon, h), b = FaiAtlas.B(sLat, sLon, h);
            double hr = Geo.HalfHopKm(minEl, h);
            // griglia al suolo dove il punto e' visibile: c(G) (K9SE) oppure scarto alfa(A) + alfa(G) - 180 (atlante)
            double dl = hr / 111.0, cl = Math.Max(0.15, Math.Cos(spLat * Geo.D2R)), dlo = dl / cl;
            double st = 0.12;
            int ny = (int)(2 * dl / st) + 2, nx = (int)(2 * dlo / st) + 2;
            double la0 = spLat - dl, lo0 = spLon - dlo;
            double[] F = new double[nx * ny];
            for (int y = 0; y < ny; y++)
                for (int x = 0; x < nx; x++)
                {
                    double la = la0 + y * st, lo = lo0 + x * st;
                    if (la > 89 || la < -89) { F[y * nx + x] = double.NaN; continue; }
                    Geo.V3 g = FaiAtlas.P(la, lo, 0);
                    if (FaiAtlas.El(g, sp) <= minEl) { F[y * nx + x] = double.NaN; continue; }
                    double cG = FaiAtlas.C(sp, b, g);
                    F[y * nx + x] = k9 ? cG : -(cA + cG);
                }
            bool light = Themes.Light;
            Color zero = light ? Colors.Black : Colors.White;
            // valore della linea su cui sta ogni stazione, accanto al nominativo (richiesta dell'autore, 19/12/2026):
            // K9SE: c(A) e c(B), di segno opposto e uguale ampiezza se il punto e' congruente; atlante: scarto della stazione B
            {
                CultureInfo cu = CultureInfo.CurrentCulture;
                Func<double, string> fv = v => (v >= 0 ? "+" : "−") + Math.Abs(v).ToString("0.0", cu) + "°";
                foreach (MapMarker mk in map.Markers)
                {
                    bool isA = Math.Abs(mk.Lat - aLat) < 1e-9 && Math.Abs(mk.Lon - aLon) < 1e-9 && mk.Label == aName;
                    bool isB = !double.IsNaN(bLat) && Math.Abs(mk.Lat - bLat) < 1e-9 && Math.Abs(mk.Lon - bLon) < 1e-9 && mk.Label == bName;
                    if (!isA && !isB) continue;
                    double cS = FaiAtlas.C(sp, b, FaiAtlas.P(mk.Lat, mk.Lon, 0));
                    if (k9) mk.Label += "  " + fv(cS) + Alfa(cS, "0.0");
                    else if (isB) mk.Label += "  " + fv(-(cA + cS));
                }
            }
            List<MapLine> ll = new List<MapLine>();
            FaiAtlas.Contour(la0, lo0, st, nx, ny, k => F[k], 0, zero, 3, false, ll);
            double[] lv = Levels();
            bool many = lv.Length > 10;   // con il passo di 1 grado le etichette e le righe della legenda solo sui livelli dell'atlante
            for (int i = 0; i < lv.Length; i++)
                foreach (double lev in new[] { lv[i], -lv[i] })
                {
                    Color c = Vis(k9 ? PairColorAny(lv[i]) : SignColorAny(-lev), light);   // atlante: stessa posizione, stesso colore
                    int before = ll.Count;
                    FaiAtlas.Contour(la0, lo0, st, nx, ny, k => F[k], lev, c, lv[i] >= 10 ? 1.3 : 1.7, lv[i] >= 10, ll);
                    if (ll.Count > before && (!many || Array.IndexOf(IsoLv, lv[i]) >= 0))
                    {
                        MapLine m = ll[before + (ll.Count - before) / 3];
                        map.Markers.Add(new MapMarker { Lat = m.Pts[0].Y, Lon = m.Pts[0].X, Radius = 0.1, Fill = c, Stroke = c, Label = lev.ToString("+0;-0;0", CultureInfo.InvariantCulture) + "°" + (k9 ? Alfa(lev, "0") : ""), LabelColor = c });
                    }
                }
            // K9SE: zone dei corrispondenti di A come un evidenziatore giallo (richiesta dell'autore, 19/12/2026):
            // dove il cono proietta il segnale, |c(G) + c(A)| entro la tolleranza attorno alla linea -x; niente piu' linea rossa
            if (k9)
                for (int y = 0; y < ny; y++)
                    for (int x = 0; x < nx; x++)
                    {
                        double v = F[y * nx + x];
                        // correzione (19/12/2026): evidenziatore sulle due linee dello stesso numero, -x (corrispondenti di A, dove A proietta)
                        // e +x (dove sta A, dove proiettano i corrispondenti): il cono e' reciproco
                        if (!double.IsNaN(v) && (Math.Abs(v + cA) < FaiAtlas.Tol || Math.Abs(v - cA) < FaiAtlas.Tol))
                            map.Cells.Add(new MapCell { Lat0 = la0 + y * st - st / 2, Lon0 = lo0 + x * st - st / 2, DLat = st, DLon = st, Fill = Evid(light) });
                    }
            map.Lines.AddRange(ll);
            // seconda colonna del fumetto: linee a terra (atlante: -x e +x sulla stessa riga)
            map.BoxItems.Add(new MapBoxItem { Kind = 9 });
            map.BoxItems.Add(new MapBoxItem { Kind = 3, Text = k9 ? Lang.T("Isoflection loci (K9SE): angolo dal punto di diffusione") : Lang.F("Scarto α1+α2−180° per {0} (atlante)", aName) });
            BoxLine("0°" + (k9 && AlfaOn ? "  (α 90°)" : ""), zero, 3, false);
            foreach (double m in lv)
            {
                if (many && Array.IndexOf(IsoLv, m) < 0) continue;
                string v = m.ToString(CultureInfo.InvariantCulture);
                if (k9) BoxLine("±" + v + "°" + (AlfaOn ? "  (α " + (90 - m).ToString(CultureInfo.InvariantCulture) + "° / " + (90 + m).ToString(CultureInfo.InvariantCulture) + "°)" : ""), Vis(PairColorAny(m), light), 2, m >= 10);
                else map.BoxItems.Add(new MapBoxItem { Text = "−" + v + "° / +" + v + "°", Color = Vis(SignColorAny(m), light), Color2 = Vis(SignColorAny(-m), light), Kind = 1, Width = 2, Dashed = m >= 10 });
            }
            if (k9) map.BoxItems.Add(new MapBoxItem { Text = Lang.F("corrispondenti di {0}", aName), Color = Evid(light), Kind = 0 });

        }

        void IsoAtlas(StringBuilder sb)
        {
            StationMarks();
            double h = H, minEl = Ui.V(numElev);
            if (double.IsNaN(spLat))
            {
                sb.AppendLine(Lang.T("Clic sinistro sulla mappa per scegliere il punto di riflessione da verificare, oppure \"Verifica il punto consigliato\"."));
                return;
            }
            Geo.V3 sp = FaiAtlas.P(spLat, spLon, h), b = FaiAtlas.B(spLat, spLon, h);
            Geo.V3 pa = FaiAtlas.P(aLat, aLon, 0);
            double cA = FaiAtlas.C(sp, b, pa), eA = FaiAtlas.El(pa, sp);
            double dA = Geo.DistanceKm(aLat, aLon, spLat, spLon), azA = Geo.Bearing(aLat, aLon, spLat, spLon);
            if (eA <= minEl) { impossible = Lang.F("Il punto di riflessione {0} è sotto l'orizzonte di {1} alla quota di {2:F0} km (elevazione {3:F1}°).", Geo.LatLonToLoc(spLat, spLon, 6), aName, h, eA); return; }
            double eB = double.NaN, azB = double.NaN, dB = double.NaN;
            if (!double.IsNaN(bLat))
            {
                Geo.V3 pb = FaiAtlas.P(bLat, bLon, 0);
                eB = FaiAtlas.El(pb, sp); azB = Geo.Bearing(bLat, bLon, spLat, spLon); dB = Geo.DistanceKm(bLat, bLon, spLat, spLon);
                if (eB <= minEl) { impossible = Lang.F("Il punto di riflessione {0} è sotto l'orizzonte di {1} alla quota di {2:F0} km (elevazione {3:F1}°).", Geo.LatLonToLoc(spLat, spLon, 6), bName, h, eB); return; }
                // come la vista del giorno dell'atlante: luogo e fasce della coppia A-B sotto le linee a terra
                PairGrids();
                pair0 = map.Lines.Count;
                FaiAtlas.DrawPair(g100, g110, g120, minEl, map.Cells, map.Lines);
                pair1 = map.Lines.Count;
            }
            double hr = Geo.HalfHopKm(minEl, h);
            map.Lines.Add(MapView.Circle(spLat, spLon, hr, Pal.Red, 1.2));

            bool k9 = true;   // solo isoflection loci di K9SE (0.8.5)
            Ground(spLat, spLon, h, minEl, k9, cA);
            RaisePair();
            map.Markers.Add(new MapMarker { Lat = spLat, Lon = spLon, Radius = 10, Fill = Pal.Red, Ring = true, Label = Geo.LatLonToLoc(spLat, spLon, 6), LabelColor = Pal.Red });
            map.Lines.Add(MapView.GreatCircle(aLat, aLon, spLat, spLon, Pal.Yellow, 1.4, true));
            if (!double.IsNaN(bLat)) map.Lines.Add(MapView.GreatCircle(bLat, bLon, spLat, spLon, Pal.Yellow, 1.4, true));
            map.Info.Add(Lang.F("{0}: azimut {1:F0}°  elevazione {2:F0}°", aName, azA, eA));
            if (!double.IsNaN(bLat)) map.Info.Add(Lang.F("{0}: azimut {1:F0}°  elevazione {2:F0}°", bName, azB, eB));
            sb.AppendLine(Lang.F("Punto di riflessione {0} ({1:F2}°, {2:F2}°) a {3:F0} km di quota", Geo.LatLonToLoc(spLat, spLon, 6), spLat, spLon, h));
            sb.AppendLine(TolT(Lang.F("Calcolo come l'atlante FAI Europa: Terra sferica di 6371 km, campo IGRF-14 (grado 13) dell'anno {0:F0} nel punto, condizione α1 + α2 = 180° (K9SE/K4GFG), tolleranza 1,5°.", Math.Floor(Igrf.Epoch))));
            sb.AppendLine(Lang.F("{0}: azimut {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", aName, azA, eA, dA));
            if (!double.IsNaN(bLat)) sb.AppendLine(Lang.F("{0}: azimut {1:F0}°, elevazione {2:F1}°, distanza {3:F0} km", bName, azB, eB, dB));
            sb.AppendLine(Lang.T("Angoli tra raggio e campo B nel punto:"));
            AngleLines(sb, spLat, spLon, h);
            List<Spot> fs = SpotStore.Recent(Filters.FaiMinutes, x => x.HasBoth && Filters.IsFaiSpot(x));
            int okPairs = 0;
            foreach (Spot x in fs)
            {
                Geo.V3 q1 = FaiAtlas.P(x.LatS, x.LonS, 0), q2 = FaiAtlas.P(x.LatD, x.LonD, 0);
                if (FaiAtlas.El(q1, sp) > minEl && FaiAtlas.El(q2, sp) > minEl && Math.Abs(FaiAtlas.C(sp, b, q1) + FaiAtlas.C(sp, b, q2)) < FaiAtlas.Tol) okPairs++;
            }
            SetBox(spLat, spLon, okPairs);
            if (fs.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine(Lang.F("Spot F.A.I. nel punto {0} (α = angolo tra raggio e campo B; scarto = α1 + α2 − 180°):", Geo.LatLonToLoc(spLat, spLon, 4)));
                sb.AppendLine("  UTC    QSO                     α1      α2      α1+α2    " + Lang.T("scarto"));
                int nr = 0;
                foreach (Spot x in fs)
                {
                    if (nr++ >= 25) break;
                    Geo.V3 p1 = FaiAtlas.P(x.LatS, x.LonS, 0), p2 = FaiAtlas.P(x.LatD, x.LonD, 0);
                    string qso = (x.Spotter + "–" + x.DxCall).PadRight(22);
                    if (FaiAtlas.El(p1, sp) <= minEl || FaiAtlas.El(p2, sp) <= minEl) { sb.AppendLine("  " + x.Utc.ToString("HH:mm", CultureInfo.InvariantCulture) + "  " + qso + "  " + Lang.T("punto sotto l'orizzonte di una delle due stazioni")); continue; }
                    double x1 = FaiAtlas.Alpha(FaiAtlas.C(sp, b, p1)), x2 = FaiAtlas.Alpha(FaiAtlas.C(sp, b, p2)), sc = x1 + x2 - 180;
                    string mark = Math.Abs(sc) < FaiAtlas.Tol ? "" : Math.Abs(sc) < 3 ? "  ?" : "  ✗";
                    sb.AppendLine(string.Format(CultureInfo.CurrentCulture, "  {0}  {1}  {2,5:F1}°  {3,5:F1}°  {4,6:F1}°  {5,6:+0.0;-0.0;0.0}°{6}", x.Utc.ToString("HH:mm", CultureInfo.InvariantCulture), qso, x1, x2, x1 + x2, sc, mark));
                }
                sb.AppendLine(Lang.T("  ? = da verificare (scarto tra 1,5° e 3°); ✗ = non coerente (oltre 3°)."));
            }
            if (!double.IsNaN(bLat) && LastBest != null) sb.AppendLine(Lang.F("Scatter point consigliato dal programma: {0} (deviazione {1:F2}°), a {2:F0} km da questo punto.", Geo.LatLonToLoc(LastBest.Lat, LastBest.Lon, 6), LastBest.Off, Geo.DistanceKm(LastBest.Lat, LastBest.Lon, spLat, spLon)));
            if (double.IsNaN(bLat)) sb.AppendLine(Lang.T("Imposta la stazione B (o clic destro sulla mappa) per il verdetto sulla coppia."));
            sb.AppendLine(Lang.F("Inclinazione magnetica nel punto: {0:F1}°", Geo.InclinationDeg(spLat, spLon)));
            sb.AppendLine();
            if (k9) sb.AppendLine(TolT(Lang.T("Isoflection loci (K9SE, SE-PROP e FLD-ALGN; Kneisel, QST gennaio 1982): linee di uguale angolo di riflessione dal punto, da 0 a ±20°. Una stazione sulla linea +x collega una stazione sulla linea −x, dall'altra parte della linea 0°; l'evidenziatore giallo segna le zone dei corrispondenti di A (entro 1,5° dalla linea −x).")));
            else
            {
                sb.AppendLine(Lang.T("Scarto per la stazione A (come l'atlante): dove deve stare il corrispondente perché lo scarto α1 + α2 − 180° valga il livello indicato, da −20° a +20°; se il punto è giusto i corrispondenti cadono sulla linea 0°."));
                sb.AppendLine(Lang.T("Colori come l'atlante FAI Europa nella stessa posizione; le etichette danno lo scarto con lo stesso segno della tabella degli angoli (nell'atlante l'etichetta della linea ha il segno opposto)."));
            }
            sb.AppendLine(Lang.T("Cerchio verde: orizzonte delle stazioni alla quota dello strato; cerchio rosso: zona da cui il punto di riflessione è visibile."));
        }

        // ---------------------------------------------------------------- aurora
        // ovale OVATION sfumato: interpolazione bilineare su celle di 0,5 gradi
        void DrawOval()
        {
            if (SpaceWeather.Oval == null) return;
            for (double lon = -180; lon < 180; lon += 0.5)
                for (double lat = 35; lat <= 89; lat += 0.5)
                {
                    double v = OvalSmooth(lat + 0.25, lon + 0.25);
                    if (v < 2) continue;
                    byte a = (byte)Math.Min(160, 20 + v * 3);
                    double t = Math.Min(1, v / 60.0);
                    // verde -> giallo -> rosso al crescere della probabilita'
                    byte r = (byte)(t < 0.5 ? 80 + 346 * t : 253);
                    byte g = (byte)(t < 0.5 ? 230 : 230 - 300 * (t - 0.5));
                    byte bl = (byte)(t < 0.5 ? 120 - 100 * t : 70);
                    map.Cells.Add(new MapCell { Lat0 = lat, Lon0 = lon, DLat = 0.5, DLon = 0.5, Fill = Color.FromArgb(a, r, g, bl) });
                }
        }

        static double OvalSmooth(double lat, double lon)
        {
            double la0 = Math.Floor(lat), lo0 = Math.Floor(lon), fa = lat - la0, fo = lon - lo0;
            double v00 = SpaceWeather.OvalAt(la0, lo0), v01 = SpaceWeather.OvalAt(la0, lo0 + 1), v10 = SpaceWeather.OvalAt(la0 + 1, lo0), v11 = SpaceWeather.OvalAt(la0 + 1, lo0 + 1);
            return v00 * (1 - fa) * (1 - fo) + v01 * (1 - fa) * fo + v10 * fa * (1 - fo) + v11 * fa * fo;
        }

        void AuroraInfo(StringBuilder sb)
        {
            if (double.IsNaN(aLat)) return;
            sb.AppendLine();
            AuroraStation(sb, aLat, aLon, Station.AltKm, aName, Pal.Azure);
            if (!double.IsNaN(bLat)) AuroraStation(sb, bLat, bLon, 0, bName, Pal.Violet);
            AuroraDoppler(sb);
        }

        // ------------------------------------------------------------ 0.9.0 (migliorie approvate dall'autore il 19/12/2026)

        // ---------------------------------------------------------------- 0.9.2 (approvate dall'autore il 23/12/2026)
        // Quota della stazione, allargamento Doppler bistatico e modo consigliato, quota dai radar, lobi del suolo (De Cesaris-Kraft [116], Kerr [121])
        void FaiExtras(StringBuilder sb, PerpPoint best, double h)
        {
            if (aIsStation && Station.AltM > 0)
                sb.AppendLine(Lang.F("  {0} con la quota della stazione ({1:F0} m s.l.m.): elevazione {2:F1}° (formula (4) di De Cesaris-Kraft)", aName, Station.AltM,
                    Geo.ElevationDeg(best.DistKm, h, Station.AltKm, 1.0)));
            Geo.V3 sp = Geo.Ecef(best.Lat, best.Lon, h), pa = Geo.Ecef(aLat, aLon, 0), pb = Geo.Ecef(bLat, bLon, 0);
            double th = Math.Acos(Math.Max(-1, Math.Min(1, (sp - pa).Unit.Dot((pb - sp).Unit))));   // angolo di diffusione (180° = retrodiffusione)
            double lam = 299.792458 / 144.3, si = Math.Max(1e-3, Math.Sin(th / 2));
            double f1 = 2 * si * 50 / lam, f2 = 2 * si * 120 / lam;   // larghezze spettrali 50-120 m/s (radar MU) in [116]
            sb.AppendLine(Lang.F("  Angolo di diffusione {0:F0}°, scala di Bragg {1:F2} m; allargamento Doppler atteso {2:F0}-{3:F0} Hz (50-120 m/s, radar MU)", th * Geo.R2D, lam / (2 * si), f1, f2));
            sb.AppendLine(Lang.F("  Modo consigliato: CW lento oppure {0} (spaziatura dei toni circa un quarto dell'allargamento, KA1GT); FT8 non adatto (toni a 6,25 Hz).", Q65Sub(f2 / 4)));
            DateTime now = DateTime.UtcNow;
            double lt = ((now.Hour + now.Minute / 60.0 + best.Lon / 15.0) % 24 + 24) % 24;
            sb.AppendLine(Lang.F("  Ora solare locale sul punto {0:00}:{1:00}: i radar danno echi a 100-120 km dopo il tramonto e a 90-100 km dopo l'alba; per il singolo evento la quota resta un'ipotesi.", Math.Floor(lt), Math.Floor((lt % 1) * 60)));
            if (aIsStation) GroundLobes(sb, aIsStation && Station.AltM > 0 ? Geo.ElevationDeg(best.DistKm, h, Station.AltKm, 1.0) : best.Elev);
        }

        // sottomodo Q65 (periodo 30 s) con spaziatura dei toni piu' vicina a q Hz (Q65 quick-start guide, KA1GT in [116])
        static string Q65Sub(double q)
        {
            double[] sp = { 3.33, 6.67, 13.33, 26.67 }; string[] nm = { "Q65-30A", "Q65-30B", "Q65-30C", "Q65-30D" };
            int k = 0; double bd = double.MaxValue;
            for (int i = 0; i < sp.Length; i++) { double d = Math.Abs(Math.Log(sp[i] / Math.Max(0.5, q))); if (d < bd) { bd = d; k = i; } }
            return nm[k];
        }

        // Lobi del suolo (Kerr [121]): antenna orizzontale ad altezza h sopra un suolo piano e liscio (mare), riflessione con coefficiente -1;
        // guadagno rispetto allo spazio libero 2|sin(2 pi h sin e / lambda)|: massimi a sin e = (2n-1) lambda / 4h, minimi a sin e = n lambda / 2h
        void GroundLobes(StringBuilder sb, double elev)
        {
            double hA = Ui.V(numAnt), lam = 299.792458 / 144.3;
            double e1 = Math.Asin(Math.Min(1, lam / (4 * hA))) * Geo.R2D, n1 = Math.Asin(Math.Min(1, lam / (2 * hA))) * Geo.R2D;
            double g = 2 * Math.Abs(Math.Sin(2 * Math.PI * hA * Math.Sin(Math.Max(0, elev) * Math.PI / 180) / lam));
            double gdb = 20 * Math.Log10(Math.Max(1e-3, g));
            sb.AppendLine(Lang.F("  Riflessione dal suolo (Kerr, suolo piano e liscio), antenna a {0:F0} m: primo lobo a {1:F1}°, primo minimo a {2:F1}°; verso il punto (elevazione {3:F1}°) {4} dB rispetto allo spazio libero.",
                hA, e1, n1, elev, gdb.ToString("+0.0;-0.0", CultureInfo.CurrentCulture)));
            if (gdb < -3) sb.AppendLine(Lang.T("  Attenzione: l'elevazione richiesta cade vicino a un minimo del diagramma; cambiare l'altezza dell'antenna o inclinarla può guadagnare diversi dB (I3LDS: IV3HWT 6-15 dB)."));
        }

        // Eco della propria stazione: punti dove il raggio da A e' perpendicolare al campo (linea 0° di K4GFG); con la condizione
        // |s1 + s2| <= tolleranza e s2 = s1 serve |s1| <= tolleranza / 2. Capri: Italia centrale, 200-470 km, 11-29° ([116], 3.3)
        void SelfEcho(StringBuilder sb)
        {
            double Hk = H, minEl = Math.Max(0, Ui.V(numElev)), tol = FaiAtlas.Tol / 2, hA = aIsStation ? Station.AltKm : 0;
            double maxD = Geo.HalfHopKm(minEl, Hk, Geo.K);
            Geo.V3 tx = Geo.Ecef(aLat, aLon, hA);
            int n = 0; double dMin = double.MaxValue, dMax = 0, eMin = 99, eMax = -99;
            List<int> azs = new List<int>();
            for (int az = 0; az < 360; az += 3)
                for (double d = 50; d <= maxD; d += 15)
                {
                    double la, lo; Geo.DestinationFast(aLat, aLon, az, d, out la, out lo);
                    Geo.V3 sp = Geo.Ecef(la, lo, Hk), b = Geo.FieldDir(sp);
                    double s1 = Math.Asin(Math.Max(-1, Math.Min(1, (sp - tx).Unit.Dot(b)))) * Geo.R2D;
                    if (Math.Abs(s1) > tol) continue;
                    double e = Geo.ElevationTo(aLat, aLon, hA, la, lo, Hk);
                    if (e < minEl) continue;
                    n++; dMin = Math.Min(dMin, d); dMax = Math.Max(dMax, d); eMin = Math.Min(eMin, e); eMax = Math.Max(eMax, e);
                    if (!azs.Contains(az)) azs.Add(az);
                    map.Markers.Add(new MapMarker { Lat = la, Lon = lo, Radius = 2, Fill = Pal.Orange, Stroke = Pal.Orange });
                }
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("arancio: punti da cui si sente la propria eco (linea 0°)"), Pal.Orange));
            if (n == 0) sb.AppendLine(Lang.F("Eco della stazione {0} (linea 0°): nessun punto a {1:F0} km di quota entro {2:F2}° dalla perpendicolarità.", aName, Hk, tol));
            else sb.AppendLine(Lang.F("Eco della stazione {0} (linea 0° di K4GFG): {1} punti a {2:F0} km di quota, a {3:F0}-{4:F0} km, elevazione {5:F1}-{6:F1}°, QTF {7}. Solo da questi punti si può sentire la propria eco.",
                aName, n, Hk, dMin, dMax, eMin, eMax, AzRanges(azs)));
        }

        static string AzRanges(List<int> azs)
        {
            azs.Sort();
            List<string> r = new List<string>();
            for (int i = 0; i < azs.Count;)
            {
                int j = i;
                while (j + 1 < azs.Count && azs[j + 1] - azs[j] <= 3) j++;
                r.Add(i == j ? azs[i] + "°" : azs[i] + "-" + azs[j] + "°");
                i = j + 1;
            }
            if (r.Count > 1 && azs[0] == 0 && azs[azs.Count - 1] >= 357)   // intervallo a cavallo del nord
            {
                string first = r[0], last = r[r.Count - 1];
                r[0] = last.Split('-')[0].TrimEnd('°') + "-" + (first.Contains("-") ? first.Split('-')[1] : first);
                r.RemoveAt(r.Count - 1);
            }
            return string.Join(", ", r);
        }

        // CSV della campagna di osservazione F.A.I. 2027-2028 (De Cesaris-Kraft [116], sezione 10) dai QSO F.A.I. in 144 MHz di un log ADIF
        async Task ExportCampaign()
        {
            TopLevel tl = TopLevel.GetTopLevel(Root);
            if (tl == null) return;
            IReadOnlyList<IStorageFile> files = await tl.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = Lang.T("Log ADIF con i QSO F.A.I."),
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("ADIF") { Patterns = new[] { "*.adi", "*.adif", "*.ADI", "*.ADIF" } } }
            });
            if (files == null || files.Count == 0) return;
            string p = files[0].TryGetLocalPath();
            if (p == null) return;
            string outp = "", err = null; int n = 0;
            await Task.Run(() => { try { n = FaiCampaign.Export(p, out outp); } catch (Exception ex) { err = ex.Message; } });
            await Dialogs.Message(tl as Window, Lang.T("CSV campagna F.A.I."), err != null ? Lang.F("Errore: {0}", err) : Lang.F("{0} QSO F.A.I. in 144 MHz scritti in {1}.", n, outp));
        }

        // Copertura della stazione A (V. Grassmann DF5AI, «FAI Radius» [109]; geometria del cono anche in Malaga 1986 [108]):
        // tutti gli scatter point alla quota scelta visibili da A (entro l'orizzonte, elevazione minima) il cui cono di Bragg tocca
        // la Terra, e l'unione delle loro curve di scatter = zona dove altre stazioni possono ricevere A. Gli azimut da A senza
        // nessuno scatter point utile sono il settore escluso: li' il cono si apre verso lo spazio.
        void Coverage(StringBuilder sb)
        {
            double Hk = H, minEl = Math.Max(0, Ui.V(numElev));
            double tol = aurora ? 3.0 : FaiAtlas.Tol;   // aurora: eco entro 2-3 gradi (Lange-Hesse [12]); F.A.I.: tolleranza delle Impostazioni
            double maxD = Geo.HalfHopKm(minEl, Hk, Geo.K);   // distanza al suolo dello scatter point all'elevazione minima (circa 1150 km a 105 km, DF5AI)
            Geo.V3 tx = Geo.Ecef(aLat, aLon, 0);
            HashSet<string> rx = new HashSet<string>();
            int[] azOk = new int[36], azAll = new int[36];
            int nSp = 0, nAll = 0; double far = 0;
            for (double az = 0; az < 360; az += 6)
                for (double d = 100; d <= maxD; d += 60)
                {
                    double la, lo; Geo.DestinationFast(aLat, aLon, az, d, out la, out lo);
                    Geo.V3 sp = Geo.Ecef(la, lo, Hk), b = Geo.FieldDir(sp);
                    double s1 = Math.Asin(Math.Max(-1, Math.Min(1, (sp - tx).Unit.Dot(b))));
                    int bin = (int)(az / 10) % 36;
                    azAll[bin]++; nAll++;
                    bool any = false;
                    for (double raz = 0; raz < 360; raz += 10)
                    {
                        double bestOff = 99, bLa = 0, bLo = 0;
                        for (double rd = 30; rd <= maxD; rd += 30)
                        {
                            double ga, go; Geo.DestinationFast(la, lo, raz, rd, out ga, out go);
                            // condizione di Bragg (k_out - k_in) . B = 0 come FieldAligned.BraggOffDeg; s2 usa il verso invertito (-k_out)
                            double s2 = Math.Asin(Math.Max(-1, Math.Min(1, (sp - Geo.Ecef(ga, go, 0)).Unit.Dot(b))));
                            double off = Math.Abs(s1 + s2) * Geo.R2D;
                            if (off < bestOff) { bestOff = off; bLa = ga; bLo = go; }
                        }
                        if (bestOff > tol) continue;
                        any = true;
                        rx.Add(Geo.LatLonToLoc(bLa, bLo, 4));
                        far = Math.Max(far, Geo.DistanceKmFast(aLat, aLon, bLa, bLo));
                    }
                    if (!any) continue;
                    azOk[bin]++; nSp++;
                    map.Markers.Add(new MapMarker { Lat = la, Lon = lo, Radius = 1.5, Fill = Pal.Green, Stroke = Pal.Green });
                }
            foreach (string q in rx)
            {
                double ca, co; if (!Geo.LocToLatLon(q, out ca, out co)) continue;
                map.Cells.Add(new MapCell { Lat0 = ca - 0.5, Lon0 = co - 1, DLat = 1, DLon = 2, Fill = Pal.A(70, Pal.Azure), Tip = Lang.F("{0}: può ricevere {1} via {2}", q, aName, aurora ? "aurora" : "F.A.I.") });
            }
            List<string> excl = new List<string>();
            for (int i = 0; i < 36; i++)
            {
                if (azAll[i] == 0 || azOk[i] > 0) continue;
                int j = i; while (j + 1 < 36 && azAll[j + 1] > 0 && azOk[j + 1] == 0) j++;
                excl.Add(Lang.F("{0}-{1}°", i * 10, (j + 1) * 10));
                i = j;
            }
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("puntini verdi: scatter point utili per A (DF5AI)"), Pal.Green));
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("azzurro: zona dove altre stazioni possono ricevere A"), Pal.Azure));
            sb.AppendLine(Lang.F("Copertura di {0} (DF5AI, «FAI Radius»): {1} scatter point utili su {2} visibili a {3:F0} km di quota (tolleranza {4:F2}°); {5} quadrati raggiungibili, fino a {6:F0} km.",
                aName, nSp, nAll, Hk, tol, rx.Count, far));
            sb.AppendLine(excl.Count == 0 ? Lang.T("Nessun settore di azimut escluso da A.")
                : Lang.F("Azimut da A senza scatter utile (il cono si apre verso lo spazio): {0}.", string.Join(", ", excl)));
            if (nSp == 0) sb.AppendLine(Lang.T("Da questa posizione il cono non tocca mai la Terra: niente F.A.I. né aurora per via terrestre (DF5AI; Malaga 1986: oltre circa 62° di latitudine geomagnetica)."));
        }

        // Ellisse limite aurorale (E. Pocock W3EP, «Practical Radio Aurora», QST marzo 1990 [111]): circa 2000 km lungo il meridiano
        // geomagnetico e 4000 km in direzione est-ovest geomagnetica, centrata sulla stazione A: limite delle distanze in aurora.
        void AuroraEllipse(StringBuilder sb)
        {
            double th = Geo.Bearing(aLat, aLon, Geo.PoleLat, Geo.PoleLon);   // direzione del meridiano geomagnetico
            const double a = 2000, bk = 1000;                                    // semiassi est-ovest e nord-sud (km)
            MapLine ln = new MapLine { Color = Pal.Orange, Width = 2, Dashed = true };
            for (int t = 0; t <= 360; t += 4)
            {
                double x = a * Math.Cos(t * Geo.D2R), y = bk * Math.Sin(t * Geo.D2R);   // x: est geomagnetico, y: nord geomagnetico
                double r = Math.Sqrt(x * x + y * y), brg = th + Math.Atan2(x, y) * Geo.R2D;
                double la, lo; Geo.Destination(aLat, aLon, Geo.Norm360(brg), r, out la, out lo);
                ln.Pts.Add(new Point(lo, la));
            }
            map.Lines.Add(ln);
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("tratteggio arancio: ellisse limite aurorale (Pocock 1990)"), Pal.Orange));
            sb.AppendLine(Lang.T("Ellisse limite aurorale (Pocock 1990): circa 2000 km nord-sud e 4000 km est-ovest (geomagnetici) attorno alla stazione A; entrambe le stazioni devono stare entro circa 1100 km dal fronte aurorale e i contatti più lunghi sono est-ovest. I due estremi dell'ellisse non si lavorano nella stessa aurora."));
        }

        // Doppler atteso in aurora (Pocock 1990 [111]): delta f = 2 v f / c, correnti di elettroni 500-3000 m/s, velocita' equivalente
        // per le stazioni circa la meta'; verso est di giorno, verso ovest la sera, inversione verso le 22 locali.
        void AuroraDoppler(StringBuilder sb)
        {
            double h = EsClimate.LocalHour(aLon, DateTime.UtcNow);
            Func<double, double, double> k = (f, v) => 2 * v * f * 1e6 / 3e8 / 1000.0;
            sb.AppendLine(Lang.F("Doppler atteso (Pocock 1990): 50 MHz {0:F1}-{1:F1} kHz, 144 MHz {2:F1}-{3:F1} kHz, 432 MHz {4:F1}-{5:F1} kHz (tipico-massimo); ora locale di A {6:00}:{7:00}, inversione delle correnti verso le 22 locali.",
                k(50, 1500), k(50, 3125), k(144, 1500), k(144, 3125), k(432, 1500), k(432, 3125), Math.Floor(h), Math.Floor((h % 1) * 60)));
        }

        // Puntamento consigliato di una stazione: lungo la sua linea di perpendicolarita' (eco con raggio perpendicolare a B)
        // il punto con la probabilita' d'ovale piu' alta; regola pratica di partenza (G3WPO): circa 45 gradi, tra nord ed est.
        void AuroraStation(StringBuilder sb, double lat, double lon, double hKm, string name, Color c)
        {
            sb.AppendLine(Lang.F("{0}: latitudine geomagnetica (dipolo) {1:F1}°", name, Geo.GeomagLat(lat, lon)));
            double bnd = SpaceWeather.EquatorBoundary(lon, 10);
            if (!double.IsNaN(bnd)) sb.AppendLine(Lang.F("  confine equatoriale dell'ovale (≥10 %) alla sua longitudine: {0:F0}° N", bnd));
            List<PerpPoint> line = FieldAligned.PerpLine(lat, lon, hKm, H, 1.5, Ui.V(numElev), 1800, 2);
            PerpPoint best = null; double bv = 0;
            foreach (PerpPoint p in line)
            {
                map.Markers.Add(new MapMarker { Lat = p.Lat, Lon = p.Lon, Radius = 2, Fill = c, Stroke = c });
                double v = OvalSmooth(p.Lat, p.Lon);
                if (v > bv) { bv = v; best = p; }
            }
            if (best != null && bv >= 5)
            {
                sb.AppendLine(Lang.F("  puntamento consigliato: azimut {0:F0}°, elevazione {1:F1}°, distanza {2:F0} km, probabilità ovale {3:F0} %", best.Az, best.Elev, best.DistKm, bv));
                map.Markers.Add(new MapMarker { Lat = best.Lat, Lon = best.Lon, Radius = 8, Fill = c, Ring = true, Label = Lang.F("{0} QTF {1:F0}°", name, best.Az), LabelColor = c });
            }
            else sb.AppendLine(Lang.F("  la linea di perpendicolarità (puntini) non entra nell'ovale: aurora radio improbabile adesso (regola pratica: partire da circa 45°, tra nord ed est)."));
        }

        void UpdateSw()
        {
            if (lblSw == null) return;
            double kp = SpaceWeather.LatestKp;
            lblSw.Text = Lang.F("Kp {0}   Bz {1} nT   vento {2} km/s   densità {3} p/cm³", Geo.Fmt(kp, 1), Geo.Fmt(SpaceWeather.Bz, 1), Geo.Fmt(SpaceWeather.Speed, 0), Geo.Fmt(SpaceWeather.Density, 1))
                + "\n" + Lang.F("Ovale: {0}   ultimo scaricamento: {1}", SpaceWeather.OvalTime, SpaceWeather.LastFetch == DateTime.MinValue ? "-" : SpaceWeather.LastFetch.ToString("HH:mm", CultureInfo.InvariantCulture) + " UTC")
                + (SpaceWeather.LastError.Length > 0 ? "\n" + SpaceWeather.LastError : "");
            List<KeyValuePair<DateTime, double>> kps;
            lock (SpaceWeather.Kp) kps = new List<KeyValuePair<DateTime, double>>(SpaceWeather.Kp);
            int n = Math.Min(24, kps.Count);
            double[] v = new double[n]; string[] x = new string[n];
            for (int i = 0; i < n; i++) { KeyValuePair<DateTime, double> k = kps[kps.Count - n + i]; v[i] = k.Value; x[i] = k.Key.ToString("dd HH", CultureInfo.InvariantCulture); }
            kpChart.Series.Clear();
            kpChart.Series.Add(new ChartSeries { Name = "Kp", Color = Pal.Green, Values = v, Bars = true });
            kpChart.XLabels = x; kpChart.XLabelEvery = 4; kpChart.YMaxFixed = 9;
            kpChart.Title = Lang.T("Kp planetario (ultimi 3 giorni, ogni 3 ore)");
            kpChart.InvalidateVisual();
        }

        public void StartFetch()
        {
            if (fetching) return;
            fetching = true;
            string dd = AppPaths.DataDir;
            System.Threading.Tasks.Task.Run(async () =>
            {
                try { await SpaceWeather.FetchAsync(dd); } catch { }
                Dispatcher.UIThread.Post(() => { fetching = false; if (SpaceWeather.LastFetch == DateTime.MinValue) SpaceWeather.LastFetch = DateTime.UtcNow; Recalc(); });
            });
        }

        void FillSpots()
        {
            spotsDirty = false;
            List<Spot> l = SpotStore.Recent(aurora ? Filters.AuMinutes : Filters.FaiMinutes, s => s.HasBoth && (aurora ? Filters.IsAuroraSpot(s) : Filters.IsFaiSpot(s)));
            tSpots.Rows.Clear();
            foreach (Spot s in l)
                tSpots.Rows.Add(new TableRow
                {
                    Cells = new[] { s.Utc.ToString("HH:mm", CultureInfo.InvariantCulture), s.FreqMHz.ToString("F3", CultureInfo.CurrentCulture), s.DxCall, s.Spotter, Geo.Fmt(s.DistanceKm, 0), s.Comment },
                    Fore = EsTab.BandColor(s.Band), Tag = s
                });
            tSpots.Refresh();
            if (aurora && chkAuSpots.IsChecked == true) Recalc();   // nuovi spot di aurora: si ridisegnano con il calcolo
        }

        // ---------------------------------------------------------------- spot di aurora sulla mappa, con il calcolo
        // Regola dell'autore: gli spot con <AU> o <AUR> nel testo sono di aurora. Per ogni spot (ultime 2 ore, al massimo 30)
        // si calcola la scia degli scatter point della coppia spotter-DX (stesso modello della vista Scatter trail, passo 0,5°)
        // e si disegna lo scatter point piu' probabile, con le direzioni di puntamento delle due stazioni.
        class AuSol { public PerpPoint Best; public double QtfB, ElB; }
        readonly Dictionary<string, AuSol> auCache = new Dictionary<string, AuSol>();

        void AuroraSpots(StringBuilder sb)
        {
            List<Spot> l = SpotStore.Recent(Filters.AuMinutes, s => s.HasBoth && Filters.IsAuroraSpot(s));
            if (l.Count > 30) l = l.GetRange(0, 30);
            if (l.Count == 0) return;
            double h = H, minEl = Ui.V(numElev), maxD = Geo.HalfHopKm(minEl, h);
            bool oval = chkOval.IsChecked == true && SpaceWeather.Oval != null;
            Func<double, double, double> w = null;
            if (oval) w = (la, lo) => SpaceWeather.OvalAt(la, lo) / 30.0;
            if (auCache.Count > 500) auCache.Clear();
            int ok = 0;
            sb.AppendLine();
            sb.AppendLine(Lang.F("Spot di aurora delle ultime {0} ore sulla mappa ({1}):", Math.Round(Filters.AuMinutes / 60.0, 1), l.Count));
            HashSet<string> seen = new HashSet<string>();
            foreach (Spot s in l)
            {
                if (!seen.Add(s.Spotter + "|" + s.DxCall)) continue;
                string key = s.Key + "|" + h + "|" + minEl + "|" + Geo.K + "|" + oval;
                AuSol sol;
                if (!auCache.TryGetValue(key, out sol))
                {
                    sol = new AuSol();
                    List<PerpPoint> loc = FieldAligned.PairLocus(s.LatS, s.LonS, s.LatD, s.LonD, h, Tol, minEl, maxD, 0.5);
                    double bestScore = double.MaxValue;
                    foreach (PerpPoint p in loc)
                    {
                        double dB = Geo.DistanceKmFast(s.LatD, s.LonD, p.Lat, p.Lon);
                        double score = (p.Off <= 1 ? 0 : 100 + p.Off * 10) + (p.DistKm * p.DistKm + dB * dB) / 1e6;
                        if (w != null) score += 5 * (1 - Math.Max(0, Math.Min(1, w(p.Lat, p.Lon))));
                        if (aurora && !InAuWindow(s.LatS, s.LonS, p.DistKm, s.LatD, s.LonD, dB)) score += 3;
                        if (score < bestScore) { bestScore = score; sol.Best = p; }
                    }
                    if (sol.Best != null)
                    {
                        double dB = Geo.DistanceKm(s.LatD, s.LonD, sol.Best.Lat, sol.Best.Lon);
                        sol.QtfB = Geo.Bearing(s.LatD, s.LonD, sol.Best.Lat, sol.Best.Lon); sol.ElB = Geo.ElevationTo(s.LatD, s.LonD, 0, sol.Best.Lat, sol.Best.Lon, h);
                    }
                    auCache[key] = sol;
                }
                Color bc = EsTab.BandColor(s.Band);
                map.Markers.Add(new MapMarker { Lat = s.LatS, Lon = s.LonS, Radius = 3.5, Fill = bc, Label = s.Spotter });
                map.Markers.Add(new MapMarker { Lat = s.LatD, Lon = s.LonD, Radius = 3.5, Fill = bc, Label = s.DxCall });
                if (sol.Best == null)
                {
                    map.Lines.Add(MapView.GreatCircle(s.LatS, s.LonS, s.LatD, s.LonD, Pal.A(110, Pal.Silver), 1, true));
                    sb.AppendLine(Lang.F("  {0} {1} - {2}: nessuno scatter point entro 2,5° per il modello", s.Utc.ToString("HH:mm", CultureInfo.InvariantCulture) + "Z", s.Spotter, s.DxCall));
                    continue;
                }
                ok++;
                PerpPoint b = sol.Best;
                map.Lines.Add(MapView.GreatCircle(s.LatS, s.LonS, b.Lat, b.Lon, Pal.A(200, bc), 1.4, true));
                map.Lines.Add(MapView.GreatCircle(s.LatD, s.LonD, b.Lat, b.Lon, Pal.A(200, bc), 1.4, true));
                map.Markers.Add(new MapMarker { Lat = b.Lat, Lon = b.Lon, Radius = 6, Fill = Pal.Orange, Ring = true, Label = Geo.LatLonToLoc(b.Lat, b.Lon, 4), LabelColor = Pal.Orange });
                sb.AppendLine(Lang.F("  {0} {1} - {2} {3} MHz: scatter {4} (dev. {5:F1}°), {1} QTF {6:F0}° el {7:F0}°, {2} QTF {8:F0}° el {9:F0}°",
                    s.Utc.ToString("HH:mm", CultureInfo.InvariantCulture) + "Z", s.Spotter, s.DxCall, s.FreqMHz.ToString("F3", CultureInfo.CurrentCulture),
                    Geo.LatLonToLoc(b.Lat, b.Lon, 6), b.Off, b.Az, b.Elev, sol.QtfB, sol.ElB)
                    + (s.DistanceKm > AuMaxKm ? "  " + Lang.F("dubbio: {0:F0} km, oltre i {1:F0} km tipici dell'aurora", s.DistanceKm, AuMaxKm) : ""));
            }
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("○ arancio: scatter point calcolato per uno spot <AU>/<AUR>"), Pal.Orange));
            AuroraESpots(sb);
        }

        // ---------------------------------------------------------------- parametri dell'aurora dalle fonti approvate
        // [12] Lange-Hesse (144 MHz): perpendicolarita' al campo entro +-2-3 gradi, eco a ~110 km, scatter point a 370-1100 km
        // da ciascuna stazione; nessun collegamento con Kp 0-2. [14] G3WPO e [33] G0ISW: QTF tipico N-NE (0-50 gradi),
        // distanze tipiche 250-1300 km, eccezionali 2000 km; Doppler fino a 2 kHz in 144 MHz; 50 MHz favorito.
        // [34] K7CW: in aurora FT8 spesso non decodifica, meglio CW/SSB o Q65 con sottomodi larghi; [61] PE1ITR: Q65-30D
        // decodificato in 144 MHz l'11 maggio 2024, segnali quasi invisibili sul waterfall di WSJT-X, serve RIT o split.
        double Tol { get { return aurora ? 3.0 : FaiAtlas.Tol; } }
        public const double AuMinRangeKm = 370, AuMaxRangeKm = 1100, AuMaxKm = 2000;
        bool InAuRange(PerpPoint p, double bLa, double bLo)
        {
            if (!aurora) return true;
            return InAuWindow(aLat, aLon, p.DistKm, bLa, bLo, Geo.DistanceKm(bLa, bLo, p.Lat, p.Lon));
        }

        // Finestra mobile (scelta dell'autore, proposta 6 del confronto delle fonti). Lange-Hesse [12] ricava la finestra
        // 370-1100 km (perpendicolarita' entro +-3 gradi a 110 km) su una sola linea: da 54 gradi di latitudine geomagnetica
        // verso nord, sul meridiano geomagnetico 93 gradi E (punto di riferimento 53,47 N 7,73 E, inclinazione IGRF-14 ~69 gradi,
        // zona B di Lange-Hesse). Per ogni stazione si calcola con IGRF-14 la distanza a cui il raggio verso il nord magnetico
        // (il sud magnetico nell'emisfero sud) diventa perpendicolare al campo entro 3 gradi a 110 km; la finestra si sposta
        // della differenza rispetto al punto di riferimento (inclinazione maggiore = finestra piu' lontana) e si ferma
        // all'orizzonte radio a 110 km. Senza IGRF, o dove la perpendicolarita' non si raggiunge (stazioni sotto l'ovale,
        // inclinazione oltre ~77 gradi), resta la finestra fissa 370-1100 km.
        public const double AuRefLat = 53.47, AuRefLon = 7.73, AuWinH = 110, AuWinTol = 3;
        // una tabella per epoca del campo: i banchi di prova usano l'anno del QSO (Igrf.At) mentre il resto usa il campo di oggi
        static readonly Dictionary<double, Dictionary<long, double[]>> auWinEp = new Dictionary<double, Dictionary<long, double[]>>();
        static readonly Dictionary<double, double> auRefEp = new Dictionary<double, double>();

        // [0] inizio, [1] fine della finestra (km), [2] inclinazione IGRF-14 della stazione (NaN senza IGRF), [3] 1 se mobile
        public static double[] AuWindow(double lat, double lon)
        {
            if (!Igrf.Loaded) return new[] { AuMinRangeKm, AuMaxRangeKm, double.NaN, 0 };
            long key = (long)Math.Round((lat + 90) * 10) * 100000 + (long)Math.Round((Geo.Norm180(lon) + 180) * 10);
            double ep = Igrf.Epoch;
            lock (auWinEp)
            {
                Dictionary<long, double[]> auWin;
                if (!auWinEp.TryGetValue(ep, out auWin))
                {
                    if (auWinEp.Count > 12) { auWinEp.Clear(); auRefEp.Clear(); }
                    auWin = new Dictionary<long, double[]>(); auWinEp[ep] = auWin;
                }
                double[] w;
                if (auWin.TryGetValue(key, out w)) return w;
                double auRefKm;
                if (!auRefEp.TryGetValue(ep, out auRefKm)) { auRefKm = PerpStartKm(AuRefLat, AuRefLon); auRefEp[ep] = auRefKm; }
                double inc, dec; Igrf.IncDec(lat, lon, out inc, out dec);
                double d = PerpStartKm(lat, lon), hor = Geo.HalfHopKm(0, AuWinH, 4.0 / 3.0);
                if (double.IsNaN(d) || double.IsNaN(auRefKm)) w = new[] { AuMinRangeKm, AuMaxRangeKm, inc, 0 };
                else
                {
                    double sh = d - auRefKm, mx = Math.Min(hor, AuMaxRangeKm + sh), mn = Math.Min(mx, Math.Max(100, AuMinRangeKm + sh));
                    w = new[] { mn, mx, inc, 1 };
                }
                auWin[key] = w;
                return w;
            }
        }

        // distanza (km) a cui il raggio dalla stazione verso il polo magnetico diventa perpendicolare al campo entro 3 gradi
        // alla quota di 110 km (elevazione >= 0 con la rifrazione 4/3); NaN se non succede prima dell'orizzonte
        static double PerpStartKm(double lat, double lon)
        {
            double inc, dec; Igrf.IncDec(lat, lon, out inc, out dec);
            double az = inc >= 0 ? dec : dec + 180;
            Geo.V3 st = Geo.Ecef(lat, lon, 0);
            for (double d = 50; d <= 2500; d += 10)
            {
                if (Geo.ElevationDeg(d, AuWinH, 0, 4.0 / 3.0) < 0) break;
                double la, lo; Geo.Destination(lat, lon, az, d, out la, out lo);
                if (Geo.AspectOffDeg(st, Geo.Ecef(la, lo, AuWinH)) <= AuWinTol) return d;
            }
            return double.NaN;
        }

        public static bool InAuWindow(double laA, double loA, double dA, double laB, double loB, double dB)
        {
            double[] a = AuWindow(laA, loA), b = AuWindow(laB, loB);
            return dA >= a[0] && dA <= a[1] && dB >= b[0] && dB <= b[1];
        }

        public static bool InAuFixed(double dA, double dB)
        {
            return dA >= AuMinRangeKm && dA <= AuMaxRangeKm && dB >= AuMinRangeKm && dB <= AuMaxRangeKm;
        }

        public static string AuWindowText(string name, double lat, double lon)
        {
            double[] w = AuWindow(lat, lon);
            return w[3] > 0 ? Lang.F("{0} {1:F0}-{2:F0} km (inclinazione {3:F1}°)", name, w[0], w[1], w[2])
                            : Lang.F("{0} {1:F0}-{2:F0} km (finestra fissa)", name, w[0], w[1]);
        }

        // probabilita' dell'aurora nello scatter point: Kp (Lange-Hesse) e ovale NOAA OVATION (al posto di una soglia di Kp per latitudine)
        public static string AuroraChance(double la, double lo, out double ov)
        {
            double kp = SpaceWeather.LatestKp;
            ov = SpaceWeather.Oval != null ? SpaceWeather.OvalAt(la, lo) : double.NaN;
            if (!double.IsNaN(kp) && kp <= 2 && !(PropData.Dst <= -50)) return Lang.T("improbabile (Kp ≤ 2)");
            // emisfero sud: allerta aurora del Bureau of Meteorology (Australia) [44]
            if (la < 0 && PropData.BomAlert.Length > 0) return Lang.T("probabile (allerta aurora BoM)");
            // tempesta geomagnetica (Dst di Kyoto [46]): l'ovale scende verso sud
            if (PropData.Dst <= -100 && !double.IsNaN(ov) && ov >= 1) return Lang.T("probabile (tempesta, Dst ≤ -100 nT)");
            if (PropData.Dst <= -50 && !double.IsNaN(ov) && ov >= 1) return Lang.T("possibile (tempesta, Dst ≤ -50 nT)");
            if (!double.IsNaN(ov) && ov >= 10) return Lang.T("probabile");
            if ((!double.IsNaN(ov) && ov >= 3) || (!double.IsNaN(kp) && kp >= 5)) return Lang.T("possibile");
            return Lang.T("improbabile");
        }

        // intervallo di QTF lungo tutta la scia (scelta dell'autore): oltre al punto piu' probabile,
        // i puntamenti di tutti i punti con deviazione <= 1,5 gradi, di preferenza dentro la finestra di Lange-Hesse di entrambe le stazioni
        void QtfRange(StringBuilder sb, List<PerpPoint> loc, PerpPoint best)
        {
            List<PerpPoint> good = loc.FindAll(p => p.Off <= 1.5 && InAuRange(p, bLat, bLon));
            bool inRange = good.Count > 0;
            if (!inRange) good = loc.FindAll(p => p.Off <= 1.5);
            if (good.Count < 2) return;
            double azB0 = Geo.Bearing(bLat, bLon, best.Lat, best.Lon);
            double aMin = 0, aMax = 0, bMin = 0, bMax = 0;
            foreach (PerpPoint p in good)
            {
                double da = Geo.Norm180(p.Az - best.Az), db = Geo.Norm180(Geo.Bearing(bLat, bLon, p.Lat, p.Lon) - azB0);
                aMin = Math.Min(aMin, da); aMax = Math.Max(aMax, da); bMin = Math.Min(bMin, db); bMax = Math.Max(bMax, db);
            }
            Func<double, string> f = v => Geo.Norm360(v).ToString("F0", CultureInfo.InvariantCulture) + "°";
            sb.AppendLine(inRange ? Lang.T("Intervallo di QTF lungo la scia (deviazione ≤ 1,5°, dentro la finestra di Lange-Hesse di entrambe le stazioni):")
                                  : Lang.T("Intervallo di QTF lungo la scia (deviazione ≤ 1,5°):"));
            sb.AppendLine(Lang.F("  {0}: da {1} a {2}   {3}: da {4} a {5}", aName, f(best.Az + aMin), f(best.Az + aMax), bName, f(azB0 + bMin), f(azB0 + bMax)));
            sb.AppendLine(Lang.T("  Il punto più probabile privilegia la tratta più corta; l'aurora può arrivare da tutto l'intervallo."));
            map.Info.Add(Lang.F("QTF {0} {1}-{2}", aName, f(best.Az + aMin), f(best.Az + aMax)));
        }

        void AuroraNotes(StringBuilder sb, PerpPoint best)
        {
            double ov;
            string ch = AuroraChance(best.Lat, best.Lon, out ov);
            sb.AppendLine();
            sb.AppendLine(Lang.F("Probabilità di aurora nello scatter point: {0} (ovale NOAA {1} %, Kp {2})", ch, Geo.Fmt(ov, 0), Geo.Fmt(SpaceWeather.LatestKp, 1)));
            map.Info.Add(Lang.F("Aurora: {0}", ch));
            double direct = Geo.Bearing(aLat, aLon, bLat, bLon);
            double dev = Math.Abs(((best.Az - direct) % 360 + 540) % 360 - 180);
            bool south = aLat < 0;
            sb.AppendLine(south ? Lang.F("QTF tipico verso S-SE (emisfero sud; in 50 MHz fino a circa 2000 km sulle tratte est-ovest, ANVDG [55]); scarto dal percorso diretto {0:F0}°", dev)
                                : Lang.F("QTF tipico tra N e NE (0-50°), che si sposta verso N durante l'evento (G3WPO, G0ISW); scarto dal percorso diretto {0:F0}°", dev));
            sb.AppendLine(Lang.T("Doppler fino a 2 kHz in 144 MHz, minore in 50 MHz (G3WPO); i 50 MHz sono favoriti rispetto ai 144 (G0ISW). FT8 spesso non decodifica: meglio CW/SSB o Q65 con sottomodi larghi (K7CW; Q65-30D in 144 MHz, PE1ITR [61]); il segnale è largo e spostato, serve il RIT o lo split."));
            sb.AppendLine(Lang.F("Finestra dello scatter point (Lange-Hesse: 370-1100 km a 54° geomagnetici, spostata con l'inclinazione IGRF-14 di ogni stazione): {0}; {1}. Quota circa 110 km, perpendicolarità entro ±3°.", AuWindowText(aName, aLat, aLon), AuWindowText(bName, bLat, bLon)));
            // peso orario (Reeve [52]): la maggior parte delle riflessioni aurorali cade entro circa 4 ore dalla mezzanotte solare locale
            double lst = ((DateTime.UtcNow.TimeOfDay.TotalHours + best.Lon / 15.0) % 24 + 24) % 24;
            double fromMidnight = Math.Min(lst, 24 - lst);
            string hh = TimeSpan.FromHours(lst).ToString(@"hh\:mm");
            sb.AppendLine(fromMidnight <= 4
                ? Lang.F("Ora solare nello scatter point {0}: dentro le 4 ore dalla mezzanotte locale, la fascia con la maggior parte delle riflessioni aurorali (Reeve [52]).", hh)
                : Lang.F("Ora solare nello scatter point {0}: fuori dalle 4 ore dalla mezzanotte locale (Reeve [52]); l'aurora resta possibile nel pomeriggio e in serata durante le tempeste (G3WPO).", hh));
            if (!InAuRange(best, bLat, bLon)) sb.AppendLine(Lang.T("Lo scatter point proposto è fuori dalla finestra di Lange-Hesse per almeno una stazione: è possibile, ma meno probabile."));
        }

        // aurora-E: sul percorso diretto (forward scatter), senza Doppler, segnali piu' deboli e stabili dopo l'aurora
        // (G0ISW [33], SM2CEW-SM0FOB [54]); si disegna la tratta diretta
        void AuroraESpots(StringBuilder sb)
        {
            List<Spot> l = SpotStore.Recent(Filters.AuMinutes, s => s.HasBoth && s.IsAuroraE);
            if (l.Count == 0) return;
            sb.AppendLine();
            sb.AppendLine(Lang.F("Spot di aurora-E (Au-E) sul percorso diretto, segnali più deboli e stabili dopo l'aurora (G0ISW [33], SM2CEW-SM0FOB [54]): {0}", l.Count));
            foreach (Spot s in l.GetRange(0, Math.Min(30, l.Count)))
            {
                map.Lines.Add(MapView.GreatCircle(s.LatS, s.LonS, s.LatD, s.LonD, Pal.A(220, Pal.Green), 1.6));
                sb.AppendLine(Lang.F("  {0} {1} - {2} {3} MHz, {4:F0} km", s.Utc.ToString("HH:mm", CultureInfo.InvariantCulture) + "Z", s.Spotter, s.DxCall, s.FreqMHz.ToString("F3", CultureInfo.CurrentCulture), s.DistanceKm));
            }
            map.Legend.Add(new KeyValuePair<string, Color>(Lang.T("verde: aurora-E (Au-E) sul percorso diretto"), Pal.Green));
        }
    }

    // Riquadro dei QTF (stile Aurora QTF): ascissa = azimut centrato sulla direzione media, ordinata = elevazione
    public class QtfChart : Control
    {
        readonly List<double[]> pts = new List<double[]>();   // azA, elA, azB, elB, dev
        public bool HasData { get { return pts.Count > 0; } }
        public void Clear() { pts.Clear(); }
        public void Add(double azA, double elA, double azB, double elB, double dev) { pts.Add(new[] { azA, elA, azB, elB, dev }); }

        static double Mean(List<double[]> p, int k)
        {
            double sx = 0, sy = 0;
            foreach (double[] v in p) { sx += Math.Sin(v[k] * Geo.D2R); sy += Math.Cos(v[k] * Geo.D2R); }
            return Geo.Norm360(Math.Atan2(sx, sy) * Geo.R2D);
        }

        public override void Render(DrawingContext ctx)
        {
            double W = Bounds.Width, H = Bounds.Height;
            ctx.FillRectangle(Pal.B(Color.FromArgb(225, 248, 248, 252)), new Rect(0, 0, W, H));
            ctx.DrawRectangle(null, Pal.P(Colors.Gray, 1), new Rect(0, 0, W, H));
            if (pts.Count == 0) return;
            double cA = Mean(pts, 0), cB = Mean(pts, 2);
            double c = Geo.Norm360(Math.Atan2(Math.Sin(cA * Geo.D2R) + Math.Sin(cB * Geo.D2R), Math.Cos(cA * Geo.D2R) + Math.Cos(cB * Geo.D2R)) * Geo.R2D);
            c = Math.Round(c / 30) * 30;
            double maxEl = 10;
            foreach (double[] v in pts) maxEl = Math.Max(maxEl, Math.Max(v[1], v[3]));
            maxEl = Math.Min(90, Math.Ceiling(maxEl / 5) * 5);
            double l = 28, r = W - 8, t = 22, b = H - 20;
            Func<double, double> X = az => { double d = az - c; while (d > 180) d -= 360; while (d < -180) d += 360; return l + (d + 90) / 180 * (r - l); };
            Func<double, double> Y = el => b - Math.Max(0, el) / maxEl * (b - t);
            IPen gp = Pal.P(Color.FromArgb(70, 0, 0, 0), 0.6, Pal.Dot);
            Typeface tf = new Typeface(FontFamily.Default);
            for (int k = -90; k <= 90; k += 30)
            {
                double x = l + (k + 90) / 180.0 * (r - l);
                ctx.DrawLine(gp, new Point(x, t), new Point(x, b));
                FormattedText ft = new FormattedText(Geo.Norm360(c + k).ToString("F0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 10, Brushes.Black);
                ctx.DrawText(ft, new Point(x - ft.Width / 2, b + 3));
            }
            for (double e = 0; e <= maxEl; e += 5)
            {
                ctx.DrawLine(gp, new Point(l, Y(e)), new Point(r, Y(e)));
                FormattedText ft = new FormattedText(e.ToString("F0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 10, Brushes.Black);
                ctx.DrawText(ft, new Point(l - ft.Width - 3, Y(e) - ft.Height / 2));
            }
            ctx.DrawRectangle(null, Pal.P(Colors.Black, 0.8), new Rect(l, t, r - l, b - t));
            List<double[]> sorted = new List<double[]>(pts);
            sorted.Sort((p, q) => q[4].CompareTo(p[4]));   // prima i peggiori, sopra i migliori
            foreach (double[] v in sorted)
            {
                ctx.DrawEllipse(Pal.B(Dev(v[4], true)), null, new Point(X(v[2]), Y(v[3])), 3.5, 3.5);
                ctx.DrawEllipse(Pal.B(Dev(v[4], false)), null, new Point(X(v[0]), Y(v[1])), 4.5, 4.5);
            }
            FormattedText ta = new FormattedText(Lang.T("QTF A: rosso"), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold), 11, Brushes.Red);
            ctx.DrawText(ta, new Point(l + 4, 4));
            FormattedText tb = new FormattedText(Lang.T("QTF B: verde"), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold), 11, new SolidColorBrush(Color.FromRgb(20, 160, 40)));
            ctx.DrawText(tb, new Point(r - tb.Width - 4, 4));
        }

        static Color Dev(double d, bool green)
        {
            byte a = d <= 1 ? (byte)235 : d <= 1.5 ? (byte)170 : d <= 2 ? (byte)110 : (byte)60;
            return green ? Color.FromArgb(a, 30, 200, 50) : Color.FromArgb(a, 240, 20, 20);
        }
    }
}
