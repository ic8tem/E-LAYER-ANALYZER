# Uppsetning

[← Home](Home-is)

Sæktu réttu skrána af síðunni **[Releases](https://github.com/ic8tem/E-LAYER-ANALYZER/releases)**. Forritið og mappan `data` eru alltaf saman í eigin möppu: **engin skrá er nokkurn tíma skrifuð í C:\Users\...\AppData**.

| Kerfi | Skrá | Hvernig á að setja upp |
|---|---|---|
| Windows 64 bita | `E-LAYER-ANALYZER-x.y.z-win-x64-setup.exe` | Tvísmelltu. Sett upp í `C:\E-LAYER-ANALYZER`, engin stjórnandaréttindi nauðsynleg. Engin flýtileið í Start-valmyndinni (hún yrði í AppData), aðeins valfrjálst tákn á skjáborðinu. |
| Windows 32 bita | `...-win-x86-setup.exe` | Eins og hér að ofan, fyrir 32 bita Windows. |
| Windows á ARM (Snapdragon-tölvur) | `...-win-arm64-setup.exe` | Eins og hér að ofan, fyrir Windows á ARM-örgjörvum. |
| Windows færanleg útgáfa | `...-win-x64-portatile.zip` / `...-win-x86-portatile.zip` / `...-win-arm64-portatile.zip` | Afþjappaðu hvar sem er og keyrðu `E-LAYER-ANALYZER.exe`. |
| Windows 7 SP1, 8 og 8.1 | `...-win7-x64-setup.exe` / `...-win7-x86-setup.exe` eða `...-win7-x64-portatile.zip` / `...-win7-x86-portatile.zip` | Þýddir með .NET 6 (frá útgáfu 0.5.1). Hinir Windows-pakkarnir krefjast Windows 10 eða 11: á Windows 7 myndu þeir stöðvast með villunni «GetSystemTimePreciseAsFileTime», og uppsetningarforrit þeirra ræsist ekki. |
| Debian, Ubuntu, Mint | `e-layer-analyzer_x.y.z_amd64.deb` | `sudo apt install ./e-layer-analyzer_x.y.z_amd64.deb`, ræstu það síðan úr valmyndinni: við fyrstu ræsingu afritar forritið sig í `~/E-LAYER-ANALYZER`, með möppuna `data` við hliðina. |
| Fedora, openSUSE | `e-layer-analyzer-x.y.z.x86_64.rpm` (einnig `.aarch64.rpm`, `.armv7hl.rpm`) | `sudo dnf install ./e-layer-analyzer-x.y.z.x86_64.rpm` (eða `zypper install`), síðan eins og .deb. |
| Arch, Manjaro, EndeavourOS, Arch Linux ARM | `e-layer-analyzer-x.y.z-1-x86_64.pkg.tar.zst` (eða `-aarch64`) | `sudo pacman -U ./e-layer-analyzer-x.y.z-1-x86_64.pkg.tar.zst`, síðan eins og .deb. |
| Slackware (x86_64 og ARM64) | `e-layer-analyzer-x.y.z-x86_64-1_ic8tem.txz` (eða `-aarch64-`) | Sem root: `installpkg e-layer-analyzer-x.y.z-x86_64-1_ic8tem.txz`, ræstu síðan `e-layer-analyzer` úr valmyndinni eða skipanalínunni: við fyrstu ræsingu afritar forritið sig í `~/E-LAYER-ANALYZER`. |
| Hvaða Linux sem er (AppImage) | `E-LAYER-ANALYZER-x.y.z-x86_64.AppImage` (eða `-aarch64.AppImage`) | Gerðu hana keyranlega og ræstu hana: við fyrstu ræsingu afritar hún forritið í `~/E-LAYER-ANALYZER` og ræsir það þaðan. |
| Linux færanleg útgáfa | `...-linux-x64-portatile.tar.gz` | Afþjappaðu og keyrðu `./E-LAYER-ANALYZER`, eða keyrðu `./installa.sh`: sett upp í `~/E-LAYER-ANALYZER` með tákni í valmyndinni. |
| Alpine Linux (musl) | `...-alpine-x64-portatile.tar.gz` / `...-alpine-arm64-portatile.tar.gz` | `apk add icu-libs fontconfig`, síðan eins og færanlega útgáfan fyrir Linux. |
| Raspberry Pi (64 bita) | `e-layer-analyzer_x.y.z_arm64.deb` eða `...-linux-arm64-portatile.tar.gz` | Pi 3, 4 eða 5 með **64 bita Raspberry Pi OS** og skjáborði (mælt með 4 GB vinnsluminni). .deb eins og hér að ofan; færanlega útgáfan eins og fyrir Linux. |
| Raspberry Pi (32 bita) | `e-layer-analyzer_x.y.z_armhf.deb` eða `...-linux-arm-portatile.tar.gz` | Pi 2, 3 eða 4 með **32 bita Raspberry Pi OS**. .deb eins og hér að ofan; færanlega útgáfan: afþjappaðu og keyrðu `./E-LAYER-ANALYZER` eða `./installa.sh`. |
| Raspberry Pi með Slackware ARM64 | `e-layer-analyzer-x.y.z-aarch64-1_ic8tem.txz` eða `...-linux-arm64-portatile.tar.gz` | Eins og Slackware hér að ofan. Færanlega útgáfan eins og fyrir Linux. |
| Linux armv7l (önnur 32 bita ARM-borð) | `...-linux-armv7l-portatile.tar.gz` | Eins og færanlega útgáfan fyrir Linux. |
| FreeBSD amd64 | `...-freebsd-amd64-sperimentale.tar.gz` | **Tilraunaútgáfa, óprófuð.** Þarf .NET 10 frá samfélaginu (`pkg install dotnet`) og innbyggðu söfnin SkiaSharp og HarfBuzzSharp þýdd fyrir FreeBSD, sem Avalonia lætur ekki í té: án þeirra ræsist forritið ekki. Sjá `LEGGIMI-FREEBSD.txt` í pakkanum. |
| Mac | `...-osx-arm64.dmg` (Apple Silicon M1-M4) eða `...-osx-x64.dmg` (Intel) | Opnaðu .dmg-skrána, hægrismelltu á **Installa E-LAYER-ANALYZER.command** > Opna. Sett upp í `~/E-LAYER-ANALYZER`. |
| Mac, aðeins forritið | `...-osx-arm64-app.zip` / `...-osx-x64-app.zip` | Afþjappaðu **E-LAYER-ANALYZER.app** í eigin möppu (til dæmis `~/E-LAYER-ANALYZER`, ekki Applications): mappan `data` er búin til við hliðina á forritinu. Við fyrstu ræsingu hægrismelltu > Opna. |

## Uppfærsla

Settu nýju útgáfuna upp yfir þá gömlu: stillingar, söfnuð spot, dagbækur og `call3.txt` haldast.

**Kerfispakkar (.deb, .rpm, Arch, Slackware) uppfærast ekki sjálfkrafa.** Með þeim lætur forritið aðeins vita af nýju útgáfunni: sæktu nýja pakkann af síðunni Releases og settu hann upp eins og í fyrsta sinn (`sudo apt install ./...deb`, `sudo dnf install ./...rpm`, `sudo pacman -U ./...pkg.tar.zst`, `upgradepkg ...txz`). Sjálfvirkar uppfærslur virka með uppsetningarforriti og zip-skrám Windows, forritinu á Mac, færanlegu tar.gz-pökkunum og AppImage.

**Sjálfvirk uppfærsla (frá útgáfu 0.4.5).** Við ræsingu og síðan á 30 mínútna fresti athugar forritið GitHub Releases. Þegar ný útgáfa er komin út opnar það glugga og sýnir appelsínugult **▲ x.y.z** við hlið NTP-vísisins í efri stikunni:

**Frá útgáfu 0.4.12 eru uppfærslur sjálfvirkar og hljóðlausar**: þegar ný útgáfa er á GitHub sækir forritið hana, setur hana upp og endurræsir sig sjálft án þess að spyrja. Skrár sem vantar eru líka sóttar aftur án þess að spyrja. Uppfærsluglugginn birtist aðeins með smelli á útgáfuna efst, eða ef þú slekkur á sjálfvirkum uppfærslum í STILLINGAR (Almennt).

- **Uppfæra núna** sækir færanlega pakkann fyrir tölvuna þína (Windows 64/32 bita, Linux, Raspberry Pi, Mac), lokar forritinu, skiptir út skránum og endurræsir það. Stillingar, söfnuð spot, dagbækur og `call3.txt` haldast.
- **Seinna** spyr aftur við næstu athugun; **Sleppa þessari útgáfu** hættir að bjóða þá útgáfu.
- Smellur á útgáfuna sem sýnd er í efri stikunni (til dæmis `v0.4.5`) leitar strax að uppfærslum. Slökkva má á sjálfvirku athuguninni með gátreitnum í sama glugga.
- Ef ekki er hægt að skrifa í möppu forritsins (til dæmis kerfismöppu) skaltu frekar nota uppsetningarpakkann af síðunni Releases.

**Skrár vantar.** Við ræsingu athugar forritið hvort allar skrárnar sem því var dreift með séu til staðar (þýðingar, skjöl, töflur, taldar upp í `data/manifest.txt`). Ef einhverja vantar birtir gluggi lista yfir þær og **Sækja af GitHub** sækir þær aftur úr sömu útgáfu á GitHub.

## Kröfur

- Ekkert .NET þarf að setja upp: forritið inniheldur allt sem það þarf.
- Nettenging fyrir kortið (Natural Earth, við fyrstu ræsingu), norðurljósagögn NOAA, ratsjár YA-MS og telnet-loturnar.
- Raspberry Pi Zero og Pi 1 eru ekki studd (.NET styður ekki örgjörva þeirra).
- Engar útgáfur eru til fyrir Linux i686 (32 bita PC-tölvur) og OpenBSD, því .NET er ekki til fyrir þau kerfi. Fyrir FreeBSD er aðeins tilraunapakkinn.

## Nettengingar og öryggi

- **Uppfærslur:** forritið les útgáfur á GitHub við ræsingu og á 30 mínútna fresti. Frá 0.6.7 setur það aðeins upp pakka undirritaða af höfundi (`SHA256SUMS.txt.sig`, ECDSA-undirskrift) með réttu fingrafari.
- **Gögn sem aðeins eru lesin (HTTPS):** NOAA, GIRO-jónsjár, N0NBH, BOM, IGRF-líkan, kort, loftsteinaratsjár, CALL3; fyrir vantandi reitakóða eru kallmerkin sem leita á send til G7VRD.
- **Telnet-klasar og APRS-IS:** aðeins kallmerki þitt og síuskipanir, ódulkóðað eins og þessar þjónustur gera ráð fyrir.
- **PSKReporter:** lestur blettanna; auk þess sendir forritið MS-stöðvarnar sem þú afkóðar, með kallmerki þínu, ef stafræna forritið þitt gerir það ekki (virkt sjálfgefið, gátreitur í STILLINGUM).
- **YA-MS-skipti:** MS-skilaboð til annarra notenda fara dulkóðuð um þrjá opinbera MQTT-þjóna (virkt sjálfgefið, gátreitur í STILLINGUM). Hver sem er gæti birt falska lykla eða skilaboð: þetta eru hvort sem er útvarpsskilaboð.
- **LoTW:** notandanafn og lykilorð aðeins um HTTPS; lykilorðið er ekki vistað.
- **WSJT-X, JTDX, MSHV:** UDP-móttaka sjálfgefið aðeins frá þinni tölvu (127.0.0.1). Forritið opnar engar gáttir að internetinu og sendir engin gögn til höfundar.
