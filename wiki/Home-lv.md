# E-LAYER ANALYZER

*sagatavoja Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · **Latviešu** · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** ir bezmaksas programma radioamatieriem, kas analizē visus VHF izplatīšanās veidus, kuros piedalās jonosfēras **E slānis**: **sporādisko E** (ieskaitot starpkontinentālos vairāklēcienu sakarus), **F.A.I.** (ģeomagnētiskajam laukam paralēlas neregularitātes), **meteor scatter** (ar iebūvētu programmu YA-MS) un **radio auroru**. Tā darbojas **Windows (64 un 32 biti), Linux, Raspberry Pi un Mac** sistēmās **36 valodās** un neko neraksta ārpus savas mapes.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Cilnes

| Cilne | Ko tā dara |
|---|---|
| [SPORADIC-E](Sporadic-E-lv) | Es spoti kartē, abu staciju pirmais lēciens, Es mākoņi Maidenhead kvadrātos, MUF tavai stacijai |
| [BENCHMARK Es](Benchmark-Es-lv) | Pārbaudes stends veselam ADIF žurnālam (arī citas stacijas): QSO pa dienām un stundām, skip pa sektoriem, novērtētā foEs, vairāklēcienu pārbaude, mākoņu pārvietošanās |
| [BENCHMARK 50 MHz](Benchmark-50-lv) | Vairāklēcienu sporādiskais E 50 MHz no viena vai diviem ADIF žurnāliem: Merkatora karte, diena un laiks, neobligāta foEs, palielināta trase ar WWL, QSO 150 km rādiusā |
| [JONOZONDI](Ionosondes-lv) | GIRO jonozondu foEs, foF2 un MUF(D) reāllaikā, 24 stundu grafiks, sporādiskā E MUF ar joslām, kas atveras, salīdzinājums ar spotiem |
| [Es MĀKOŅI LAIKĀ](Es-Clouds-Over-Time-lv) | Es mākoņi solis pa solim pēc Chartier 2022 metodes: minimālā foEs un NmE šūnā no sesijas spotiem, ADIF žurnāla vai CSV spotiem |
| [F.A.I.](FAI-lv) | Scatter trail – scatter point līnija staciju pārim un izoatstarošanas līknes punkta pārbaudei |
| [METEOR SCATTER](Meteor-Scatter-lv) | Pilna programma YA-MS (plūsmu efektivitāte, radari, prognozes) |
| [AURORA](Aurora-lv) | Aurorālais ovāls, NOAA Kp un Saules vējš, auroras scatter trail un izoatstarošana, ieteicamais antenas virziens |
| [DATA COLLECTION](Data-Collection-lv) | Trīs telnet sesijas (DX cluster, RBN, DM4X ar PSKReporter), savāktie spoti, CALL3 arhīvs |
| [LOG ADIF](Log-ADIF-lv) | Strādātie un apstiprinātie kvadrāti katrā joslā no 28 MHz uz augšu, no tava ADIF vai no LoTW |
| [AVOTI, APRĒĶINU IZVĒĻU KOPSAVILKUMS, LIETOŠANAS ROKASGRĀMATA, TEHNISKAIS ZIŅOJUMS](Sources-and-Technical-Document-lv) | Avoti, formulas un aprēķinu izvēles, padziļināta lietošanas rokasgrāmata, tehniskais ziņojums: eksportējami uz Word |

## Darba sākšana

1. [Instalēšana](Installation-lv)
2. [Darba sākšana](Getting-Started-lv)
3. [Krāsu shēmas un valodas](Colours-and-Languages-lv)
4. [Datu mape](Data-Folder-lv)
5. [Biežāk uzdotie jautājumi](FAQ-lv)

## Galvenie avoti

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, sporādiskā E attālumu tabula ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (YA-MS avots).

Pilnais saraksts ir programmas cilnē AVOTI.

## Pateicības

Par sporādiskā E izstrādi 50 MHz joslā: **Johan IW2DNI** un **Fabio IZ7NLJ**.

## Licence

E-LAYER ANALYZER ir bez maksas jebkādai nekomerciālai lietošanai (personīgai, radioamatieru, mācību un pētniecības, arī skolās, biedrībās un valsts iestādēs) saskaņā ar PolyForm Noncommercial License 1.0.0 (fails [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); noteicošais ir teksts angļu valodā). Komerciāla lietošana bez autora atļaujas nav atļauta. Tas tiek izplatīts bez jebkādas garantijas. Versijas līdz 0.7.0 ieskaitot paliek GNU GPL-3.0 licencē. Ārējo avotu dati paliek attiecīgo iestāžu īpašumā, ar to nosacījumiem (piemēram, GIRO dati: CC BY-NC-SA 4.0, tikai nekomerciālai lietošanai).
