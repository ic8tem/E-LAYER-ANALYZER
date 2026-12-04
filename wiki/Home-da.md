# E-LAYER ANALYZER

*af Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · **Dansk** · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** er et gratis program til radioamatører, der analyserer alle VHF-udbredelsesformer, som involverer ionosfærens **E-lag**: **sporadisk E** (også interkontinental multi-hop), **F.A.I.** (field-aligned irregularities, uregelmæssigheder langs magnetfeltet), **meteor scatter** (med det indbyggede program YA-MS) og **radionordlys**. Det kører på **Windows (64 og 32 bit), Linux, Raspberry Pi og Mac** på **36 sprog** og skriver intet uden for sin egen mappe.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Fanerne

| Fane | Hvad den gør |
|---|---|
| [SPORADIC-E](Sporadic-E-da) | Es-spots på kortet, første hop for begge stationer, Es-skyer på Maidenhead-felter, MUF for din station |
| [BENCHMARK Es](Benchmark-Es-da) | Testbænk på en hel ADIF-log (også fra en anden station): QSO'er pr. dag og pr. time, skip pr. sektor, anslået foEs, kontrol af multi-hop, skyernes vandring |
| [BENCHMARK 50 MHz](Benchmark-50-da) | Multi-hop sporadisk E på 50 MHz fra én eller to ADIF-logs: Mercator-kort, dag og tidsrum, valgfri foEs, forstørret strækning med WWL, QSO'er inden for 150 km |
| [IONOSONDER](Ionosondes-da) | foEs, foF2 og MUF(D) i realtid fra GIRO-ionosonderne, graf over 24 timer, MUF for sporadisk E med de bånd, der åbner, sammenligning med spottene |
| [Es-SKYER OVER TID](Es-Clouds-Over-Time-da) | Es-skyer trin for trin med Chartiers metode 2022: mindste foEs og NmE pr. celle, fra sessionens spots, en ADIF-log eller CSV-spots |
| [F.A.I.](FAI-da) | Scatter trail af scatterpunkterne for et par stationer og iso-refleksionskurver til at kontrollere et punkt |
| [METEOR SCATTER](Meteor-Scatter-da) | Hele programmet YA-MS (sværmeffektivitet, radarer, prognoser) |
| [AURORA](Aurora-da) | Nordlysoval, NOAA's Kp og solvind, scatter trail og iso-refleksion for nordlys, anbefalet antenneretning |
| [DATA COLLECTION](Data-Collection-da) | Tre telnet-sessioner (DX-cluster, RBN, DM4X med PSKReporter), indsamlede spots, CALL3-database |
| [LOG ADIF](Log-ADIF-da) | Kørte og bekræftede felter bånd for bånd fra 28 MHz og op, fra din ADIF eller fra LoTW |
| [KILDER, RESUMÉ AF BEREGNINGSVALGENE, BRUGERVEJLEDNING, TEKNISK RAPPORT](Sources-and-Technical-Document-da) | Kilder, formler og beregningsvalg, udførlig brugervejledning, teknisk rapport: kan eksporteres til Word |

## Kom godt i gang

1. [Installation](Installation-da)
2. [Kom godt i gang](Getting-Started-da)
3. [Farveskemaer og sprog](Colours-and-Languages-da)
4. [Datamappe](Data-Folder-da)
5. [Ofte stillede spørgsmål](FAQ-da)

## Hovedkilder

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, afstandstabel for sporadisk E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (kilde til YA-MS).

Den fulde liste findes i programmets fane KILDER.

## Tak

For udviklingen af sporadisk E på 50 MHz: **Johan IW2DNI** og **Fabio IZ7NLJ**.

## Licens

E-LAYER ANALYZER er gratis til enhver ikke-kommerciel brug (personlig, amatørradio, studier og forskning, også af skoler, foreninger og offentlige institutioner) under PolyForm Noncommercial License 1.0.0 (filen [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); den engelske tekst er gældende). Kommerciel brug er ikke tilladt uden forfatterens tilladelse. Det distribueres uden nogen form for garanti. Versioner til og med 0.7.0 forbliver under GNU GPL-3.0. Data fra eksterne kilder tilhører fortsat de respektive institutioner med deres vilkår (for eksempel GIRO-data: CC BY-NC-SA 4.0, kun ikke-kommerciel brug).
