# E-LAYER ANALYZER

*a cura di Costantino IC8TEM* — [English](Home) · **Italiano** · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** è un programma gratuito per radioamatori che analizza tutti i modi di propagazione VHF che coinvolgono lo **strato E** della ionosfera: **E-sporadico** (anche multi-salto extracontinentale), **F.A.I.** (irregolarità allineate al campo magnetico), **meteor scatter** (con il programma YA-MS integrato) e **aurora radio**. Funziona su **Windows (64 e 32 bit), Linux, Raspberry Pi e Mac**, in **36 lingue**, e non scrive nulla fuori dalla propria cartella.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Le linguette

| Linguetta | A cosa serve |
|---|---|
| [SPORADIC-E](Sporadic-E-it) | Spot Es sulla mappa, primo salto di entrambe le stazioni, nubi Es sui quadrati Maidenhead, MUF per la tua stazione |
| [BENCHMARK Es](Benchmark-Es-it) | Banco di prova su un log ADIF intero (anche di un'altra stazione): QSO per giornata e per ora, skip per settori, foEs stimata, verifica del multi-salto, spostamento delle nubi |
| [BENCHMARK 50 MHz](Benchmark-50-it) | E-sporadico multi-salto in 50 MHz su uno o due log ADIF: mappa di Mercatore, giorno e orario, foEs facoltativa, tratta ingrandita con il WWL, QSO nei dintorni di 150 km |
| [IONOSONDE](Ionosondes-it) | foEs, foF2 e MUF(D) in diretta dalle ionosonde GIRO, grafico di 24 ore, MUF dell'E-sporadico con le bande che si aprono, confronto con gli spot |
| [NUBI Es NEL TEMPO](Es-Clouds-Over-Time-it) | Nubi Es passo per passo con il metodo di Chartier 2022: foEs minima e NmE per cella, da spot della sessione, log ADIF o spot CSV |
| [F.A.I.](FAI-it) | Scatter trail degli scatter point per una coppia di stazioni e linee di iso-riflessione (isoflection loci) con verifica del punto |
| [METEOR SCATTER](Meteor-Scatter-it) | Il programma YA-MS completo (efficienza degli sciami, radar, previsioni) |
| [AURORA](Aurora-it) | Ovale aurorale, Kp e vento solare NOAA, scatter trail e iso-riflessione aurorale, puntamento consigliato |
| [DATA COLLECTION](Data-Collection-it) | Tre sessioni telnet (DX cluster, RBN, DM4X con PSKReporter), spot raccolti, archivio CALL3 |
| [LOG ADIF](Log-ADIF-it) | Quadrati lavorati e confermati banda per banda dai 28 MHz in su, dal tuo ADIF o da LoTW |
| [FONTI, SINTESI DELLE SCELTE DI CALCOLO, MANUALE D'USO, RELAZIONE TECNICA](Fonti-e-Documento-Tecnico-it) | Fonti, formule e scelte di calcolo, manuale d'uso approfondito, relazione tecnica: esportabili in Word |

## Per iniziare

1. [Installazione](Installazione-it)
2. [Primo avvio](Primo-Avvio-it)
3. [Colorazioni e lingue](Colorazioni-e-Lingue-it)
4. [Cartella dei dati](Cartella-dei-Dati-it)
5. [Domande frequenti](FAQ-it)

## Fonti principali

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabella delle distanze dell'E-sporadico ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (fonte di YA-MS).

L'elenco completo è nella linguetta FONTI del programma.

## Ringraziamenti

Per lo sviluppo dell'E-sporadico in 50 MHz: **Johan IW2DNI** e **Fabio IZ7NLJ**.

## Licenza

E-LAYER ANALYZER è gratuito per qualsiasi uso non commerciale (personale, radioamatoriale, di studio e di ricerca, anche da parte di scuole, associazioni ed enti pubblici) secondo la PolyForm Noncommercial License 1.0.0 (file [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); fa fede il testo inglese). L'uso commerciale non è consentito senza il permesso dell'autore. È distribuito senza alcuna garanzia. Le versioni fino alla 0.7.0 restano sotto GNU GPL-3.0. I dati delle fonti esterne restano dei rispettivi enti, con le loro condizioni (per esempio i dati GIRO: CC BY-NC-SA 4.0, solo uso non commerciale).
