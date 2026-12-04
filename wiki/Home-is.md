# E-LAYER ANALYZER

*umsjón: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · **Íslenska** · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** er ókeypis forrit fyrir radíóamatöra sem greinir alla útbreiðsluhætti á VHF þar sem **E-lag** jónhvolfsins kemur við sögu: **sporadic-E** (þar á meðal fjölstökk milli heimsálfa), **F.A.I.** (óreglur sem raðast eftir segulsviðinu), **meteor scatter** (með innbyggða forritinu YA-MS) og **radíónorðurljós**. Það keyrir á **Windows (64 og 32 bita), Linux, Raspberry Pi og Mac**, á **36 tungumálum**, og skrifar ekkert utan eigin möppu.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Fliparnir

| Flipi | Hvað hann gerir |
|---|---|
| [SPORADIC-E](Sporadic-E-is) | Es-spot á kortinu, fyrsta stökk beggja stöðva, Es-ský á Maidenhead-reitum, MUF fyrir þína stöð |
| [BENCHMARK Es](Benchmark-Es-is) | Prófunarbekkur fyrir heila ADIF-dagbók (líka frá annarri stöð): QSO eftir dögum og klukkustundum, skip eftir geirum, áætlað foEs, prófun fjölstökka, rek skýjanna |
| [BENCHMARK 50 MHz](Benchmark-50-is) | Fjölstökks-sporadic-E á 50 MHz úr einni eða tveimur ADIF-dagbókum: Mercator-kort, dagur og tími, valfrjálst foEs, stækkuð leið með WWL, QSO innan 150 km |
| [JÓNÓSÖNDUR](Ionosondes-is) | foEs, foF2 og MUF(D) í rauntíma frá GIRO-jónósöndum, graf 24 klukkustunda, MUF sporadic-E með tíðnisviðunum sem opnast, samanburður við spotin |
| [Es-SKÝ Í TÍMANS RÁS](Es-Clouds-Over-Time-is) | Es-ský skref fyrir skref með aðferð Chartier 2022: lágmarks-foEs og NmE á hólf, úr spotum lotunnar, ADIF-dagbók eða CSV-spotum |
| [F.A.I.](FAI-is) | Scatter trail scatter point-anna fyrir par stöðva, og jafnendurvarpslínur til að prófa punkt |
| [METEOR SCATTER](Meteor-Scatter-is) | Allt forritið YA-MS (nýtni drífa, ratsjár, spár) |
| [AURORA](Aurora-is) | Norðurljósasporbaugur, Kp og sólvindur frá NOAA, scatter trail og jafnendurvarp fyrir norðurljós, ráðlögð loftnetsstefna |
| [DATA COLLECTION](Data-Collection-is) | Þrjár telnet-lotur (DX cluster, RBN, DM4X með PSKReporter), söfnuð spot, CALL3-gagnagrunnurinn |
| [LOG ADIF](Log-ADIF-is) | Unnir og staðfestir reitir tíðnisvið fyrir tíðnisvið frá 28 MHz og upp úr, úr þinni ADIF-skrá eða frá LoTW |
| [HEIMILDIR, YFIRLIT YFIR VAL ÚTREIKNINGA, NOTENDAHANDBÓK, TÆKNISKÝRSLA](Sources-and-Technical-Document-is) | Heimildir, formúlur og val útreikninga, ítarleg notendahandbók, tækniskýrsla: hægt að flytja út í Word |

## Fyrstu skrefin

1. [Uppsetning](Installation-is)
2. [Fyrstu skrefin](Getting-Started-is)
3. [Litaþemu og tungumál](Colours-and-Languages-is)
4. [Gagnamappa](Data-Folder-is)
5. [Algengar spurningar](FAQ-is)

## Helstu heimildir

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, fjarlægðartafla fyrir sporadic-E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (heimild YA-MS).

Heildarlistinn er á flipanum HEIMILDIR í forritinu.

## Þakkir

Fyrir þróun sporadic-E á 50 MHz: **Johan IW2DNI** og **Fabio IZ7NLJ**.

## Leyfi

E-LAYER ANALYZER er ókeypis til allrar notkunar sem ekki er í hagnaðarskyni (einkanota, radíóamatöra, náms og rannsókna, einnig af skólum, félögum og opinberum stofnunum) samkvæmt PolyForm Noncommercial License 1.0.0 (skráin [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); enski textinn gildir). Notkun í hagnaðarskyni er óheimil án leyfis höfundar. Því er dreift án nokkurrar ábyrgðar. Útgáfur til og með 0.7.0 eru áfram undir GNU GPL-3.0. Gögn ytri heimilda tilheyra áfram viðkomandi stofnunum, með þeirra skilmálum (til dæmis GIRO-gögn: CC BY-NC-SA 4.0, eingöngu til notkunar í óviðskiptalegum tilgangi).
