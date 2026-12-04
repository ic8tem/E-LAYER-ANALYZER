# E-LAYER ANALYZER

*deur Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · **Afrikaans** · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** is 'n gratis program vir radioamateurs wat elke VHF-voortplantingsmodus ontleed waarby die **E-laag** van die ionosfeer betrokke is: **sporadiese E** (insluitend interkontinentale multi-sprong), **F.A.I.** (field-aligned irregularities, veldgerigte onreëlmatighede), **meteor scatter** (met die ingeboude YA-MS-program) en **radio-aurora**. Dit loop op **Windows (64 en 32 bis), Linux, Raspberry Pi en Mac**, in **36 tale**, en skryf niks buite sy eie gids nie.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Die oortjies

| Oortjie | Wat dit doen |
|---|---|
| [SPORADIC-E](Sporadic-E-af) | Es-spots op die kaart, eerste sprong van albei stasies, Es-wolke op Maidenhead-vierkante, MUF vir jou stasie |
| [BENCHMARK Es](Benchmark-Es-af) | Toetsbank op 'n hele ADIF-log (selfs van 'n ander stasie): QSO's per dag en per uur, skip per sektor, geskatte foEs, multi-sprongkontrole, wolkdrywing |
| [BENCHMARK 50 MHz](Benchmark-50-af) | Multi-sprong sporadiese E op 50 MHz uit een of twee ADIF-logs: Mercator-kaart, dag en tyd, opsionele foEs, vergrote pad met die WWL, QSO's binne 150 km |
| [IONOSONDES](Ionosondes-af) | Regstreekse foEs, foF2 en MUF(D) van die GIRO-ionosondes, grafiek van 24 uur, sporadiese-E-MUF met die bande wat oopgaan, vergelyking met die spots |
| [Es-WOLKE OOR TYD](Es-Clouds-Over-Time-af) | Es-wolke stap vir stap met die metode van Chartier 2022: minimum foEs en NmE per sel, uit spots van die sessie, ADIF-log of CSV-spots |
| [F.A.I.](FAI-af) | Scatter trail van die scatter points vir 'n paar stasies, en iso-refleksielokusse om 'n punt na te gaan |
| [METEOR SCATTER](Meteor-Scatter-af) | Die volledige YA-MS-program (swermdoeltreffendheid, radars, voorspellings) |
| [AURORA](Aurora-af) | Aurorale ovaal, NOAA Kp en sonwind, aurorale scatter trail en iso-refleksie, aanbevole antennarigting |
| [DATA COLLECTION](Data-Collection-af) | Drie telnet-sessies (DX cluster, RBN, DM4X met PSKReporter), versamelde spots, CALL3-databasis |
| [LOG ADIF](Log-ADIF-af) | Vierkante gewerk en bevestig, band vir band vanaf 28 MHz en hoër, uit jou ADIF of uit LoTW |
| [BRONNE, OPSOMMING VAN DIE BEREKENINGSKEUSES, GEBRUIKERSHANDLEIDING, TEGNIESE VERSLAG](Sources-and-Technical-Document-af) | Bronne, formules en berekeningskeuses, uitvoerige gebruikershandleiding, tegniese verslag: uitvoerbaar na Word |

## Aan die gang

1. [Installering](Installation-af)
2. [Eerste opstart](Getting-Started-af)
3. [Kleure en tale](Colours-and-Languages-af)
4. [Datagids](Data-Folder-af)
5. [Gereelde vrae](FAQ-af)

## Hoofbronne

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, afstandstabel vir sporadiese E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (bron van YA-MS).

Die volledige lys is in die program se oortjie BRONNE.

## Erkennings

Vir die ontwikkeling van sporadiese E op 50 MHz: **Johan IW2DNI** en **Fabio IZ7NLJ**.

## Lisensie

E-LAYER ANALYZER is gratis vir enige niekommersiële gebruik (persoonlik, amateurradio, studie en navorsing, ook deur skole, verenigings en openbare instellings) onder die PolyForm Noncommercial License 1.0.0 (lêer [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); die Engelse teks is gesaghebbend). Kommersiële gebruik word nie sonder die outeur se toestemming toegelaat nie. Dit word sonder enige waarborg versprei. Weergawes tot 0.7.0 bly onder die GNU GPL-3.0. Die data van die eksterne bronne bly aan die betrokke instansies behoort, met hul eie voorwaardes (byvoorbeeld die GIRO-data: CC BY-NC-SA 4.0, slegs nie-kommersiële gebruik).
