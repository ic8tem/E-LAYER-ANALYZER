# E-LAYER ANALYZER

*de Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · **Română** · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** este un program gratuit pentru radioamatori care analizează toate modurile de propagare VHF care implică **stratul E** al ionosferei: **E-sporadic** (inclusiv multi-salt intercontinental), **F.A.I.** (neregularități aliniate cu câmpul magnetic), **meteor scatter** (cu programul YA-MS integrat) și **aurora radio**. Funcționează pe **Windows (64 și 32 de biți), Linux, Raspberry Pi și Mac**, în **36 de limbi**, și nu scrie nimic în afara propriului dosar.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Filele

| Filă | Ce face |
|---|---|
| [SPORADIC-E](Sporadic-E-ro) | Spoturi Es pe hartă, primul salt al ambelor stații, nori Es pe pătratele Maidenhead, MUF pentru stația ta |
| [BENCHMARK Es](Benchmark-Es-ro) | Banc de probă pe un log ADIF întreg (chiar și al altei stații): QSO-uri pe zi și pe oră, skip pe sectoare, foEs estimat, verificarea multi-saltului, deplasarea norilor |
| [BENCHMARK 50 MHz](Benchmark-50-ro) | E-sporadic multi-salt pe 50 MHz din unul sau două loguri ADIF: hartă Mercator, zi și oră, foEs opțional, traseu mărit cu WWL, QSO-uri în limita a 150 km |
| [IONOSONDE](Ionosondes-ro) | foEs, foF2 și MUF(D) în direct de la ionosondele GIRO, grafic pe 24 de ore, MUF-ul E-sporadic cu benzile care se deschid, comparație cu spoturile |
| [NORI Es ÎN TIMP](Es-Clouds-Over-Time-ro) | Nori Es pas cu pas cu metoda lui Chartier 2022: foEs minimă și NmE pe celulă, din spoturile sesiunii, log ADIF sau spoturi CSV |
| [F.A.I.](FAI-ro) | Scatter trail al scatter point-urilor pentru o pereche de stații și liniile de izo-reflexie pentru verificarea unui punct |
| [METEOR SCATTER](Meteor-Scatter-ro) | Programul YA-MS complet (eficiența roiurilor, radare, prognoze) |
| [AURORA](Aurora-ro) | Ovalul auroral, Kp de la NOAA și vântul solar, scatter trail auroral și izo-reflexie, orientarea recomandată a antenei |
| [DATA COLLECTION](Data-Collection-ro) | Trei sesiuni telnet (DX cluster, RBN, DM4X cu PSKReporter), spoturi colectate, arhiva CALL3 |
| [LOG ADIF](Log-ADIF-ro) | Pătrate lucrate și confirmate bandă cu bandă de la 28 MHz în sus, din ADIF-ul tău sau din LoTW |
| [SURSE, SINTEZA ALEGERILOR DE CALCUL, MANUAL DE UTILIZARE, RAPORT TEHNIC](Sources-and-Technical-Document-ro) | Surse, formule și alegeri de calcul, manual de utilizare detaliat, raport tehnic: exportabile în Word |

## Primii pași

1. [Instalare](Installation-ro)
2. [Primii pași](Getting-Started-ro)
3. [Culori și limbi](Colours-and-Languages-ro)
4. [Dosarul de date](Data-Folder-ro)
5. [Întrebări frecvente](FAQ-ro)

## Surse principale

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabelul distanțelor E-sporadic ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (sursa YA-MS).

Lista completă se află în fila SURSE a programului.

## Mulțumiri

Pentru dezvoltarea E-sporadic pe 50 MHz: **Johan IW2DNI** și **Fabio IZ7NLJ**.

## Licență

E-LAYER ANALYZER este gratuit pentru orice utilizare necomercială (personală, radioamatorism, studiu și cercetare, inclusiv de către școli, asociații și instituții publice) conform PolyForm Noncommercial License 1.0.0 (fișierul [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); textul în limba engleză este cel autentic). Utilizarea comercială nu este permisă fără permisiunea autorului. Este distribuit fără nicio garanție. Versiunile până la 0.7.0 inclusiv rămân sub GNU GPL-3.0. Datele surselor externe rămân ale instituțiilor respective, cu condițiile lor (de exemplu datele GIRO: CC BY-NC-SA 4.0, doar uz necomercial).
