# E-LAYER ANALYZER

*door Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · **Nederlands** · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** is een gratis programma voor radioamateurs dat elke VHF-propagatiemode analyseert waarbij de **E-laag** van de ionosfeer betrokken is: **sporadische E** (inclusief intercontinentale meervoudige sprongen), **F.A.I.** (veldgerichte onregelmatigheden), **meteorscatter** (met het ingebouwde programma YA-MS) en **radio-aurora**. Het draait op **Windows (64 en 32 bit), Linux, Raspberry Pi en Mac**, in **36 talen**, en schrijft niets buiten zijn eigen map.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## De tabbladen

| Tabblad | Wat het doet |
|---|---|
| [SPORADIC-E](Sporadic-E-nl) | Es-spots op de kaart, eerste sprong van beide stations, Es-wolken op Maidenhead-vakken, MUF voor jouw station |
| [BENCHMARK Es](Benchmark-Es-nl) | Testbank op een volledig ADIF-log (ook van een ander station): QSO's per dag en per uur, skip per sector, geschatte foEs, controle van meervoudige sprongen, drift van de wolken |
| [BENCHMARK 50 MHz](Benchmark-50-nl) | Sporadische E met meervoudige sprongen op 50 MHz uit een of twee ADIF-logs: Mercator-kaart, dag en tijd, optionele foEs, vergroot traject met de WWL, QSO's binnen 150 km |
| [IONOSONDES](Ionosondes-nl) | foEs, foF2 en MUF(D) live van de GIRO-ionosondes, grafiek van 24 uur, MUF van de sporadische E met de banden die opengaan, vergelijking met de spots |
| [Es-WOLKEN IN DE TIJD](Es-Clouds-Over-Time-nl) | Es-wolken stap voor stap met de methode van Chartier 2022: minimale foEs en NmE per cel, uit spots van de sessie, ADIF-log of CSV-spots |
| [F.A.I.](FAI-nl) | Scatter trail van de scatterpunten voor een paar stations, en iso-reflectielijnen om een punt te controleren |
| [METEOR SCATTER](Meteor-Scatter-nl) | Het volledige programma YA-MS (efficiëntie van de zwermen, radars, voorspellingen) |
| [AURORA](Aurora-nl) | Aurora-ovaal, Kp van NOAA en zonnewind, scatter trail en iso-reflectie voor aurora, aanbevolen antennerichting |
| [DATA COLLECTION](Data-Collection-nl) | Drie telnet-sessies (DX-cluster, RBN, DM4X met PSKReporter), verzamelde spots, CALL3-database |
| [LOG ADIF](Log-ADIF-nl) | Gewerkte en bevestigde vakken band voor band vanaf 28 MHz, uit je ADIF of van LoTW |
| [BRONNEN, SAMENVATTING VAN DE REKENKEUZES, HANDLEIDING, TECHNISCH VERSLAG](Sources-and-Technical-Document-nl) | Bronnen, formules en rekenkeuzes, uitgebreide handleiding, technisch verslag: te exporteren naar Word |

## Aan de slag

1. [Installatie](Installation-nl)
2. [Aan de slag](Getting-Started-nl)
3. [Kleuren en talen](Colours-and-Languages-nl)
4. [Gegevensmap](Data-Folder-nl)
5. [Veelgestelde vragen](FAQ-nl)

## Belangrijkste bronnen

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, afstandstabel voor sporadische E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (bron van YA-MS).

De volledige lijst staat in het tabblad BRONNEN van het programma.

## Dankwoord

Voor de ontwikkeling van de sporadische E op 50 MHz: **Johan IW2DNI** en **Fabio IZ7NLJ**.

## Licentie

E-LAYER ANALYZER is gratis voor elk niet-commercieel gebruik (persoonlijk, radioamateurisme, studie en onderzoek, ook door scholen, verenigingen en overheidsinstellingen) onder de PolyForm Noncommercial License 1.0.0 (bestand [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); de Engelse tekst is bindend). Commercieel gebruik is niet toegestaan zonder toestemming van de auteur. Het wordt verspreid zonder enige garantie. Versies tot en met 0.7.0 blijven onder de GNU GPL-3.0. De gegevens van de externe bronnen blijven van de betreffende instellingen, met hun eigen voorwaarden (bijvoorbeeld de GIRO-gegevens: CC BY-NC-SA 4.0, alleen niet-commercieel gebruik).
