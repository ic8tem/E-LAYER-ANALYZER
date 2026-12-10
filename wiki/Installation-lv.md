# Instalēšana

[← Home](Home-lv)

Lejupielādē piemēroto failu no lapas **[Releases](https://github.com/ic8tem/E-LAYER-ANALYZER/releases)**. Programma un mape `data` vienmēr paliek kopā tavā mapē: **mapē C:\Users\...\AppData netiek ierakstīts neviens fails**.

| Sistēma | Fails | Kā instalēt |
|---|---|---|
| Windows 64 biti | `E-LAYER-ANALYZER-x.y.z-win-x64-setup.exe` | Dubultklikšķis. Instalē mapē `C:\E-LAYER-ANALYZER`, administratora tiesības nav vajadzīgas. Nav saīsnes izvēlnē Sākt (tā atrastos AppData), tikai neobligāta ikona uz darbvirsmas. |
| Windows 32 biti | `...-win-x86-setup.exe` | Tāpat kā iepriekš, 32 bitu Windows. |
| Windows uz ARM (Snapdragon datori) | `...-win-arm64-setup.exe` | Tāpat kā iepriekš, Windows ar ARM procesoriem. |
| Windows portatīvā | `...-win-x64-portatile.zip` / `...-win-x86-portatile.zip` / `...-win-arm64-portatile.zip` | Atarhivē jebkur un palaid `E-LAYER-ANALYZER.exe`. |
| Windows 7 SP1, 8 un 8.1 | `...-win7-x64-setup.exe` / `...-win7-x86-setup.exe` vai `...-win7-x64-portatile.zip` / `...-win7-x86-portatile.zip` | Kompilētas ar .NET 6 (kopš versijas 0.5.1). Pārējās Windows pakotnes prasa Windows 10 vai 11: Windows 7 sistēmā tās apstātos ar kļūdu «GetSystemTimePreciseAsFileTime», un to instalētājs nestartē. |
| Debian, Ubuntu, Mint | `e-layer-analyzer_x.y.z_amd64.deb` | `sudo apt install ./e-layer-analyzer_x.y.z_amd64.deb`, pēc tam palaid no izvēlnes: pirmajā palaišanā programma nokopē sevi mapē `~/E-LAYER-ANALYZER`, ar mapi `data` blakus. |
| Fedora, openSUSE | `e-layer-analyzer-x.y.z.x86_64.rpm` (arī `.aarch64.rpm`, `.armv7hl.rpm`) | `sudo dnf install ./e-layer-analyzer-x.y.z.x86_64.rpm` (vai `zypper install`), tālāk kā .deb. |
| Arch, Manjaro, EndeavourOS, Arch Linux ARM | `e-layer-analyzer-x.y.z-1-x86_64.pkg.tar.zst` (vai `-aarch64`) | `sudo pacman -U ./e-layer-analyzer-x.y.z-1-x86_64.pkg.tar.zst`, tālāk kā .deb. |
| Slackware (x86_64 un ARM64) | `e-layer-analyzer-x.y.z-x86_64-1_ic8tem.txz` (vai `-aarch64-`) | Kā root: `installpkg e-layer-analyzer-x.y.z-x86_64-1_ic8tem.txz`, pēc tam palaid `e-layer-analyzer` no izvēlnes vai termināļa: pirmajā startēšanā programma nokopējas uz `~/E-LAYER-ANALYZER`. |
| Jebkura Linux (AppImage) | `E-LAYER-ANALYZER-x.y.z-x86_64.AppImage` (vai `-aarch64.AppImage`) | Padari to izpildāmu un palaid: pirmajā startēšanā tas nokopē programmu uz `~/E-LAYER-ANALYZER` un palaiž to no turienes. |
| Linux portatīvā | `...-linux-x64-portatile.tar.gz` | Atarhivē un palaid `./E-LAYER-ANALYZER` vai palaid `./installa.sh`: instalē mapē `~/E-LAYER-ANALYZER` ar ikonu izvēlnē. |
| Alpine Linux (musl) | `...-alpine-x64-portatile.tar.gz` / `...-alpine-arm64-portatile.tar.gz` | `apk add icu-libs fontconfig`, tālāk kā Linux portatīvā versija. |
| Raspberry Pi (64 biti) | `e-layer-analyzer_x.y.z_arm64.deb` vai `...-linux-arm64-portatile.tar.gz` | Pi 3, 4 vai 5 ar **64 bitu Raspberry Pi OS** un darbvirsmu (ieteicami 4 GB RAM). .deb kā iepriekš; portatīvā versija kā Linux. |
| Raspberry Pi (32 biti) | `e-layer-analyzer_x.y.z_armhf.deb` vai `...-linux-arm-portatile.tar.gz` | Pi 2, 3 vai 4 ar **32 bitu Raspberry Pi OS**. .deb kā iepriekš; portatīvā versija: atarhivē un palaid `./E-LAYER-ANALYZER` vai `./installa.sh`. |
| Raspberry Pi ar Slackware ARM64 | `e-layer-analyzer-x.y.z-aarch64-1_ic8tem.txz` vai `...-linux-arm64-portatile.tar.gz` | Kā Slackware iepriekš. Portatīvā versija kā Linux. |
| Linux armv7l (citas 32 bitu ARM plates) | `...-linux-armv7l-portatile.tar.gz` | Kā Linux portatīvā versija. |
| FreeBSD amd64 | `...-freebsd-amd64-sperimentale.tar.gz` | **Eksperimentāla, nepārbaudīta.** Vajadzīgs kopienas .NET 10 (`pkg install dotnet`) un FreeBSD kompilētas vietējās bibliotēkas SkiaSharp un HarfBuzzSharp, ko Avalonia nenodrošina: bez tām programma nestartē. Sk. `LEGGIMI-FREEBSD.txt` pakotnē. |
| Mac | `...-osx-arm64.dmg` (Apple Silicon M1-M4) vai `...-osx-x64.dmg` (Intel) | Atver .dmg, labais klikšķis uz **Installa E-LAYER-ANALYZER.command** > Open. Instalē mapē `~/E-LAYER-ANALYZER`. |
| Mac, tikai lietotne | `...-osx-arm64-app.zip` / `...-osx-x64-app.zip` | Atarhivē **E-LAYER-ANALYZER.app** savā mapē (piemēram, `~/E-LAYER-ANALYZER`, nevis Applications): mape `data` tiek izveidota blakus lietotnei. Pirmajā palaišanā labais klikšķis > Open. |

## Atjaunināšana

Instalē jauno versiju virs vecās: iestatījumi, savāktie spoti, žurnāli un `call3.txt` saglabājas.

**Sistēmas pakotnes (.deb, .rpm, Arch, Slackware) neatjauninās automātiski.** Ar tām programma tikai paziņo par jauno versiju: lejupielādē jauno pakotni no Releases lapas un instalē to tāpat kā pirmo reizi (`sudo apt install ./...deb`, `sudo dnf install ./...rpm`, `sudo pacman -U ./...pkg.tar.zst`, `upgradepkg ...txz`). Automātiskie atjauninājumi darbojas ar Windows instalētāju un zip failiem, Mac lietotni, portatīvajām tar.gz pakotnēm un AppImage.

**Automātiskā atjaunināšana (kopš versijas 0.4.5).** Startējot un pēc tam ik pēc 30 minūtēm programma pārbauda GitHub Releases. Kad iznāk jauna versija, tā atver logu un augšējā joslā blakus NTP indikatoram parāda oranžu **▲ x.y.z**:

**Sākot ar versiju 0.4.12, atjauninājumi ir automātiski un klusi**: kad GitHub ir jauna versija, programma to lejupielādē, instalē un pati restartējas, neko nejautājot. Arī trūkstošie faili tiek lejupielādēti atkārtoti bez jautāšanas. Atjaunināšanas logs parādās tikai, noklikšķinot uz versijas augšā, vai ja izslēdz automātiskos atjauninājumus cilnē IESTATĪJUMI (Vispārīgi).

- **Atjaunināt tagad** lejupielādē tavam datoram paredzēto pārnēsājamo pakotni (Windows 64/32 biti, Linux, Raspberry Pi, Mac), aizver programmu, aizstāj failus un to restartē. Iestatījumi, savāktie spoti, žurnāli un `call3.txt` saglabājas.
- **Vēlāk** jautā vēlreiz nākamajā pārbaudē; **Izlaist šo versiju** pārtrauc šīs versijas piedāvāšanu.
- Klikšķis uz augšējā joslā redzamās versijas (piemēram, `v0.4.5`) uzreiz pārbauda atjauninājumus. Automātisko pārbaudi var izslēgt ar izvēles rūtiņu tajā pašā logā.
- Ja programmas mapē nevar rakstīt (piemēram, sistēmas mapē), tā vietā izmanto instalēšanas pakotni no laidiena lapas.

**Trūkstošie faili.** Startējot programma pārbauda, vai ir visi faili, ar kuriem tā tika izplatīta (tulkojumi, dokumenti, tabulas, kas uzskaitīti `data/manifest.txt`). Ja kāds trūkst, logs tos uzskaita, un **Lejupielādēt no GitHub** tos atkal iegūst no tās pašas versijas GitHub.

## Prasības

- .NET nav jāinstalē: programmā ir viss nepieciešamais.
- Interneta savienojums kartei (Natural Earth, pirmajā palaišanā), NOAA auroras datiem, YA-MS radariem un telnet sesijām.
- Raspberry Pi Zero un Pi 1 netiek atbalstīti (.NET neatbalsta to procesorus).
- Versiju Linux i686 (32 bitu datoriem) un OpenBSD nav, jo .NET šīm sistēmām neeksistē. FreeBSD ir tikai eksperimentālā pakotne.

## Tīkla savienojumi un drošība

- **Atjauninājumi:** programma lasa GitHub laidienus palaišanas brīdī un ik pēc 30 minūtēm. Kopš 0.6.7 tā instalē tikai autora parakstītas pakotnes (`SHA256SUMS.txt.sig`, ECDSA paraksts) ar pareizo pirkstu nospiedumu.
- **Tikai lasāmi dati (HTTPS):** NOAA, GIRO jonozondes, N0NBH, BOM, IGRF modelis, kartes, meteoru radari, CALL3; trūkstošajiem lokatoriem meklējamie izsaukuma signāli tiek sūtīti uz G7VRD.
- **Telnet klasteri un APRS-IS:** tikai jūsu izsaukuma signāls un filtra komandas, nešifrēti, kā to paredz šie pakalpojumi.
- **PSKReporter:** punktu lasīšana; turklāt programma sūta jūsu dekodētās MS stacijas ar jūsu izsaukuma signālu, ja jūsu digitālā programma to nedara (ieslēgts pēc noklusējuma, izvēles rūtiņa IESTATĪJUMOS).
- **YA-MS apmaiņa:** citiem lietotājiem adresētie MS ziņojumi ceļo šifrēti caur trim publiskiem MQTT serveriem (ieslēgts pēc noklusējuma, izvēles rūtiņa IESTATĪJUMOS). Jebkurš varētu publicēt viltotas atslēgas vai ziņojumus: tie tomēr ir radio ziņojumi.
- **LoTW:** lietotājvārds un parole tikai caur HTTPS; parole netiek saglabāta.
- **WSJT-X, JTDX, MSHV:** UDP uztveršana pēc noklusējuma tikai no jūsu datora (127.0.0.1). Programma neatver portus uz internetu un nesūta datus autoram.
