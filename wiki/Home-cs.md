# E-LAYER ANALYZER

*autor Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · **Čeština** · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** je bezplatný program pro radioamatéry, který analyzuje všechny druhy šíření na VKV, na nichž se podílí **vrstva E** ionosféry: **sporadickou vrstvu E** (včetně mezikontinentálního vícenásobného skoku), **F.A.I.** (field-aligned irregularities, nehomogenity orientované podél magnetického pole), **meteor scatter** (se začleněným programem YA-MS) a **rádiovou auroru**. Běží na **Windows (64 a 32 bitů), Linuxu, Raspberry Pi a Macu**, ve **36 jazycích** a nic nezapisuje mimo vlastní složku.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Karty

| Karta | Co dělá |
|---|---|
| [SPORADIC-E](Sporadic-E-cs) | Spoty Es na mapě, první skok obou stanic, oblaka Es na čtvercích Maidenhead, MUF pro vaši stanici |
| [BENCHMARK Es](Benchmark-Es-cs) | Testovací lavice na celém deníku ADIF (i jiné stanice): QSO za den a za hodinu, skip po sektorech, odhadnutá foEs, ověření vícenásobného skoku, posun oblaků |
| [BENCHMARK 50 MHz](Benchmark-50-cs) | Sporadická vrstva E s vícenásobným skokem na 50 MHz z jednoho nebo dvou deníků ADIF: Mercatorova mapa, den a čas, volitelná foEs, zvětšená trasa s WWL, QSO do 150 km |
| [IONOSONDY](Ionosondes-cs) | foEs, foF2 a MUF(D) živě z ionosond GIRO, graf za 24 hodin, MUF sporadické vrstvy E s pásmy, která se otevírají, srovnání se spoty |
| [OBLAKA Es V ČASE](Es-Clouds-Over-Time-cs) | Oblaka Es krok za krokem metodou Chartiera 2022: minimální foEs a NmE na buňku, ze spotů relace, deníku ADIF nebo spotů CSV |
| [F.A.I.](FAI-cs) | Scatter trail bodů rozptylu pro dvojici stanic a izoflexe k ověření bodu |
| [METEOR SCATTER](Meteor-Scatter-cs) | Kompletní program YA-MS (účinnost rojů, radary, předpovědi) |
| [AURORA](Aurora-cs) | Polární ovál, Kp a sluneční vítr od NOAA, aurorální scatter trail a izoflexe, doporučené směrování antény |
| [DATA COLLECTION](Data-Collection-cs) | Tři relace telnet (DX cluster, RBN, DM4X s PSKReporter), shromážděné spoty, databáze CALL3 |
| [LOG ADIF](Log-ADIF-cs) | Pracované a potvrzené čtverce pásmo po pásmu od 28 MHz výše, z vašeho ADIF nebo z LoTW |
| [ZDROJE, SHRNUTÍ VOLEB VÝPOČTU, UŽIVATELSKÁ PŘÍRUČKA, TECHNICKÁ ZPRÁVA](Sources-and-Technical-Document-cs) | Zdroje, vzorce a volby výpočtu, podrobná uživatelská příručka, technická zpráva: exportovatelné do Wordu |

## Začínáme

1. [Instalace](Installation-cs)
2. [První kroky](Getting-Started-cs)
3. [Barvy a jazyky](Colours-and-Languages-cs)
4. [Složka dat](Data-Folder-cs)
5. [Časté dotazy](FAQ-cs)

## Hlavní zdroje

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabulka vzdáleností sporadické vrstvy E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (zdroj YA-MS).

Úplný seznam je v kartě ZDROJE programu.

## Poděkování

Za vývoj sporadické vrstvy E na 50 MHz: **Johan IW2DNI** a **Fabio IZ7NLJ**.

## Licence

E-LAYER ANALYZER je zdarma pro jakékoli nekomerční použití (osobní, radioamatérské, studijní a výzkumné, i ve školách, spolcích a veřejných institucích) podle licence PolyForm Noncommercial License 1.0.0 (soubor [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); závazný je anglický text). Komerční použití není bez svolení autora dovoleno. Je šířen bez jakékoli záruky. Verze do 0.7.0 včetně zůstávají pod GNU GPL-3.0. Data z externích zdrojů zůstávají majetkem příslušných institucí a platí pro ně jejich podmínky (například data GIRO: CC BY-NC-SA 4.0, jen pro nekomerční použití).
