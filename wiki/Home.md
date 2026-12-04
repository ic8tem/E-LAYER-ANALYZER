# E-LAYER ANALYZER

*by Costantino IC8TEM* — **English** · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** is a free program for radio amateurs that analyses every VHF propagation mode involving the ionosphere's **E layer**: **sporadic-E** (including intercontinental multi-hop), **F.A.I.** (field-aligned irregularities), **meteor scatter** (with the built-in YA-MS program) and **radio aurora**. It runs on **Windows (64 and 32 bit), Linux, Raspberry Pi and Mac**, in **36 languages**, and writes nothing outside its own folder.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## The tabs

| Tab | What it does |
|---|---|
| [SPORADIC-E](Sporadic-E) | Es spots on the map, first hop of both stations, Es clouds on Maidenhead squares, MUF for your station |
| [BENCHMARK Es](Benchmark-Es) | Test bench on a whole ADIF log (even from another station): QSOs per day and per hour, skip by sector, estimated foEs, multi-hop check, cloud drift |
| [BENCHMARK 50 MHz](Benchmark-50) | Multi-hop sporadic-E on 50 MHz from one or two ADIF logs: Mercator map, day and time, optional foEs, enlarged path with the WWL, QSOs within 150 km |
| [IONOSONDES](Ionosondes) | foEs, foF2 and MUF(D) live from the GIRO ionosondes, 24-hour chart, sporadic-E MUF with the bands that open, comparison with the spots |
| [Es CLOUDS OVER TIME](Es-Clouds-Over-Time) | Es clouds step by step with the Chartier 2022 method: minimum foEs and NmE per cell, from session spots, ADIF log or CSV spots |
| [F.A.I.](FAI) | Scatter trail of the scatter points for a pair of stations, and isoflection loci to check a point |
| [METEOR SCATTER](Meteor-Scatter) | The complete YA-MS program (shower efficiency, radars, forecasts) |
| [AURORA](Aurora) | Auroral oval, NOAA Kp and solar wind, auroral scatter trail and isoflection, recommended beam heading |
| [DATA COLLECTION](Data-Collection) | Three telnet sessions (DX cluster, RBN, DM4X with PSKReporter), collected spots, CALL3 database |
| [LOG ADIF](Log-ADIF) | Squares worked and confirmed band by band from 28 MHz up, from your ADIF or from LoTW |
| [SOURCES, SUMMARY OF THE CALCULATION CHOICES, USER MANUAL, TECHNICAL REPORT](Sources-and-Technical-Document) | Sources, formulas and calculation choices, in-depth user manual, technical report: exportable to Word |

## Getting started

1. [Installation](Installation)
2. [Getting started](Getting-Started)
3. [Colours and languages](Colours-and-Languages)
4. [Data folder](Data-Folder)
5. [Frequently asked questions](FAQ)

## Main sources

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, sporadic-E distance table ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (source of YA-MS).

The complete list is in the program's SOURCES tab.

## Acknowledgements

For the development of sporadic-E on 50 MHz: **Johan IW2DNI** and **Fabio IZ7NLJ**.

## Licence

E-LAYER ANALYZER is free of charge for any noncommercial use (personal, amateur radio, study and research, also by schools, associations and public bodies) under the PolyForm Noncommercial License 1.0.0 (file [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); the English text is authoritative). Commercial use is not allowed without the author's permission. It is distributed without any warranty. Versions up to 0.7.0 remain under the GNU GPL-3.0. The data of the external sources remain the property of the respective bodies, with their own conditions (for example the GIRO data: CC BY-NC-SA 4.0, non-commercial use only).
