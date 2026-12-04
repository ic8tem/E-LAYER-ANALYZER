# E-LAYER ANALYZER

*koostanud Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · **Eesti** · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** on tasuta programm raadioamatööridele, mis analüüsib kõiki VHF-leviviise, milles osaleb ionosfääri **E-kiht**: **sporaadiline E** (sh mandritevaheline mitmehüppeline levi), **F.A.I.** (geomagnetvälja suunalised ebahomogeensused), **meteor scatter** (sisseehitatud programmiga YA-MS) ja **raadioaurora**. See töötab **Windowsis (64 ja 32 bitti), Linuxis, Raspberry Pi-l ja Macis**, **36 keeles** ning ei kirjuta midagi väljapoole oma kausta.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Sakid

| Sakk | Mida see teeb |
|---|---|
| [SPORADIC-E](Sporadic-E-et) | Es-spotid kaardil, mõlema jaama esimene hüpe, Es-pilved Maidenheadi ruutudel, MUF sinu jaama jaoks |
| [BENCHMARK Es](Benchmark-Es-et) | Katsestend terve ADIF-logi peal (ka teise jaama oma): QSO-d päevade ja tundide kaupa, skip sektorite kaupa, hinnanguline foEs, mitmehüppelise levi kontroll, pilvede nihkumine |
| [BENCHMARK 50 MHz](Benchmark-50-et) | Mitmehüppeline sporaadiline E 50 MHz-l ühe või kahe ADIF-logi põhjal: Mercatori kaart, päev ja kellaaeg, valikuline foEs, suurendatud trass koos WWL-iga, QSO-d 150 km raadiuses |
| [IONOSONDID](Ionosondes-et) | GIRO ionosondide foEs, foF2 ja MUF(D) reaalajas, 24 tunni graafik, sporaadilise E MUF koos avanevate sagedusaladega, võrdlus spotidega |
| [Es-PILVED AJAS](Es-Clouds-Over-Time-et) | Es-pilved samm-sammult Chartieri 2022 meetodiga: minimaalne foEs ja NmE lahtri kohta seansi spotidest, ADIF-logist või CSV-spotidest |
| [F.A.I.](FAI-et) | Jaamapaari hajumispunktide Scatter trail ja isopeegelduse jooned punkti kontrollimiseks |
| [METEOR SCATTER](Meteor-Scatter-et) | Täielik programm YA-MS (meteoorivoolude efektiivsus, radarid, prognoosid) |
| [AURORA](Aurora-et) | Aurora ovaal, NOAA Kp ja päikesetuul, aurora Scatter trail ja isopeegeldus, soovitatud antenni suund |
| [DATA COLLECTION](Data-Collection-et) | Kolm telneti seanssi (DX-klaster, RBN, DM4X koos PSKReporteriga), kogutud spotid, CALL3 andmebaas |
| [LOG ADIF](Log-ADIF-et) | Töötatud ja kinnitatud ruudud sagedusalade kaupa alates 28 MHz-st, sinu ADIF-failist või LoTW-st |
| [ALLIKAD, ARVUTUSVALIKUTE KOKKUVÕTE, KASUTUSJUHEND, TEHNILINE ARUANNE](Sources-and-Technical-Document-et) | Allikad, valemid ja arvutusvalikud, põhjalik kasutusjuhend, tehniline aruanne: eksporditavad Wordi |

## Alustamine

1. [Paigaldamine](Installation-et)
2. [Esimene käivitus](Getting-Started-et)
3. [Värvid ja keeled](Colours-and-Languages-et)
4. [Andmekaust](Data-Folder-et)
5. [Korduma kippuvad küsimused](FAQ-et)

## Peamised allikad

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, sporaadilise E kauguste tabel ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (YA-MS-i allikas).

Täielik loetelu on programmi sakil ALLIKAD.

## Tänusõnad

50 MHz sporaadilise E arendamise eest: **Johan IW2DNI** ja **Fabio IZ7NLJ**.

## Litsents

E-LAYER ANALYZER on tasuta igasuguseks mitteäriliseks kasutuseks (isiklik, raadioamatööri-, õppe- ja teadustöö, ka koolides, ühingutes ja avalikes asutustes) PolyForm Noncommercial License 1.0.0 alusel (fail [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); kehtib ingliskeelne tekst). Äriline kasutamine pole ilma autori loata lubatud. Seda levitatakse ilma igasuguse garantiita. Versioonid kuni 0.7.0 (kaasa arvatud) jäävad GNU GPL-3.0 alla. Väliste allikate andmed kuuluvad jätkuvalt vastavatele asutustele ja neile kehtivad nende tingimused (näiteks GIRO andmed: CC BY-NC-SA 4.0, ainult mitteäriliseks kasutamiseks).
