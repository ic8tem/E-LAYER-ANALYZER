# E-LAYER ANALYZER

*av Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · **Svenska** · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** är ett gratisprogram för radioamatörer som analyserar alla VHF-utbredningsformer där jonosfärens **E-skikt** är inblandat: **sporadiskt E** (inklusive interkontinentalt multihopp), **F.A.I.** (fältorienterade irreguljariteter), **meteorscatter** (med det inbyggda programmet YA-MS) och **radioaurora**. Det körs på **Windows (64 och 32 bitar), Linux, Raspberry Pi och Mac**, på **36 språk**, och skriver ingenting utanför sin egen mapp.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Flikarna

| Flik | Vad den gör |
|---|---|
| [SPORADIC-E](Sporadic-E-sv) | Es-spots på kartan, båda stationernas första hopp, Es-moln på Maidenhead-rutor, MUF för din station |
| [BENCHMARK Es](Benchmark-Es-sv) | Testbänk för en hel ADIF-logg (även från en annan station): QSO per dag och per timme, skip per sektor, uppskattad foEs, kontroll av multihopp, molnens drift |
| [BENCHMARK 50 MHz](Benchmark-50-sv) | Sporadiskt E med multihopp på 50 MHz från en eller två ADIF-loggar: Mercatorkarta, dag och tid, valfri foEs, förstorad sträcka med WWL, QSO inom 150 km |
| [JONOSONDER](Ionosondes-sv) | foEs, foF2 och MUF(D) i realtid från GIRO-jonosonderna, diagram över 24 timmar, MUF för sporadiskt E med de band som öppnar, jämförelse med spotsen |
| [Es-MOLN ÖVER TID](Es-Clouds-Over-Time-sv) | Es-moln steg för steg med Chartiers metod 2022: minsta foEs och NmE per cell, från sessionens spots, en ADIF-logg eller CSV-spots |
| [F.A.I.](FAI-sv) | Scatter trail för scatterpunkterna för ett par stationer, och isoreflexionslinjer för att kontrollera en punkt |
| [METEOR SCATTER](Meteor-Scatter-sv) | Hela programmet YA-MS (svärmarnas effektivitet, radarer, prognoser) |
| [AURORA](Aurora-sv) | Norrskensoval, Kp och solvind från NOAA, scatter trail och isoreflexion för aurora, rekommenderad antennriktning |
| [DATA COLLECTION](Data-Collection-sv) | Tre telnetsessioner (DX cluster, RBN, DM4X med PSKReporter), insamlade spots, databasen CALL3 |
| [LOG ADIF](Log-ADIF-sv) | Körda och bekräftade rutor band för band från 28 MHz och uppåt, från din ADIF eller från LoTW |
| [KÄLLOR, SAMMANFATTNING AV BERÄKNINGSVALEN, ANVÄNDARHANDBOK, TEKNISK RAPPORT](Sources-and-Technical-Document-sv) | Källor, formler och beräkningsval, fördjupad användarhandbok, teknisk rapport: kan exporteras till Word |

## Kom igång

1. [Installation](Installation-sv)
2. [Kom igång](Getting-Started-sv)
3. [Färgscheman och språk](Colours-and-Languages-sv)
4. [Datamapp](Data-Folder-sv)
5. [Vanliga frågor](FAQ-sv)

## Huvudkällor

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, avståndstabell för sporadiskt E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (källa till YA-MS).

Den fullständiga listan finns i programmets flik KÄLLOR.

## Tack

För utvecklingen av sporadiskt E på 50 MHz: **Johan IW2DNI** och **Fabio IZ7NLJ**.

## Licens

E-LAYER ANALYZER är gratis för all icke-kommersiell användning (personlig, amatörradio, studier och forskning, även av skolor, föreningar och offentliga organ) enligt PolyForm Noncommercial License 1.0.0 (filen [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); den engelska texten gäller). Kommersiell användning är inte tillåten utan upphovsmannens tillstånd. Det distribueras utan någon garanti. Versioner till och med 0.7.0 förblir under GNU GPL-3.0. Data från externa källor tillhör fortfarande respektive organisation, med deras villkor (till exempel GIRO-data: CC BY-NC-SA 4.0, endast icke-kommersiell användning).
