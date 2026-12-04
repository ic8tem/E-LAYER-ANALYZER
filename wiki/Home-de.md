# E-LAYER ANALYZER

*von Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · **Deutsch** · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** ist ein kostenloses Programm für Funkamateure, das jede VHF-Ausbreitungsart analysiert, an der die **E-Schicht** der Ionosphäre beteiligt ist: **Sporadic-E** (einschließlich interkontinentaler Mehrfachsprünge), **F.A.I.** (feldparallele Irregularitäten), **Meteorscatter** (mit dem integrierten Programm YA-MS) und **Radio-Aurora**. Es läuft unter **Windows (64 und 32 Bit), Linux, Raspberry Pi und Mac**, in **36 Sprachen**, und schreibt nichts außerhalb seines eigenen Ordners.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Die Reiter

| Reiter | Funktion |
|---|---|
| [SPORADIC-E](Sporadic-E-de) | Es-Spots auf der Karte, erster Sprung beider Stationen, Es-Wolken auf Maidenhead-Feldern, MUF für Ihre Station |
| [BENCHMARK Es](Benchmark-Es-de) | Prüfstand an einem ganzen ADIF-Log (auch einer anderen Station): QSOs pro Tag und pro Stunde, Skip nach Sektoren, geschätzte foEs, Prüfung des Mehrfachsprungs, Drift der Wolken |
| [BENCHMARK 50 MHz](Benchmark-50-de) | Sporadic-E im Mehrfachsprung auf 50 MHz aus einem oder zwei ADIF-Logs: Mercator-Karte, Tag und Uhrzeit, optionale foEs, vergrößerte Strecke mit dem WWL, QSOs im Umkreis von 150 km |
| [IONOSONDEN](Ionosondes-de) | foEs, foF2 und MUF(D) live von den GIRO-Ionosonden, 24-Stunden-Diagramm, MUF des Sporadic-E mit den Bändern, die sich öffnen, Vergleich mit den Spots |
| [Es-WOLKEN IM ZEITVERLAUF](Es-Clouds-Over-Time-de) | Es-Wolken Schritt für Schritt mit der Methode von Chartier 2022: minimale foEs und NmE je Zelle, aus Spots der Sitzung, ADIF-Log oder CSV-Spots |
| [F.A.I.](FAI-de) | Scatter trail der Streupunkte für ein Stationspaar und Iso-Reflexionslinien zum Prüfen eines Punktes |
| [METEOR SCATTER](Meteor-Scatter-de) | Das vollständige Programm YA-MS (Effektivität der Meteorströme, Radare, Vorhersagen) |
| [AURORA](Aurora-de) | Auroraoval, NOAA-Kp und Sonnenwind, Scatter trail und Iso-Reflexion für Aurora, empfohlene Antennenrichtung |
| [DATA COLLECTION](Data-Collection-de) | Drei Telnet-Sitzungen (DX-Cluster, RBN, DM4X mit PSKReporter), gesammelte Spots, CALL3-Datenbank |
| [LOG ADIF](Log-ADIF-de) | Gearbeitete und bestätigte Felder Band für Band ab 28 MHz, aus Ihrem ADIF oder von LoTW |
| [QUELLEN, ZUSAMMENFASSUNG DER BERECHNUNGSENTSCHEIDUNGEN, BEDIENUNGSANLEITUNG, TECHNISCHER BERICHT](Sources-and-Technical-Document-de) | Quellen, Formeln und Berechnungsentscheidungen, ausführliche Bedienungsanleitung, technischer Bericht: nach Word exportierbar |

## Erste Schritte

1. [Installation](Installation-de)
2. [Erste Schritte](Getting-Started-de)
3. [Farben und Sprachen](Colours-and-Languages-de)
4. [Datenordner](Data-Folder-de)
5. [Häufige Fragen](FAQ-de)

## Wichtigste Quellen

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, Entfernungstabelle für Sporadic-E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (Quelle von YA-MS).

Die vollständige Liste steht im Reiter QUELLEN des Programms.

## Danksagung

Für die Entwicklung des Sporadic-E auf 50 MHz: **Johan IW2DNI** und **Fabio IZ7NLJ**.

## Lizenz

E-LAYER ANALYZER ist für jede nichtkommerzielle Nutzung kostenlos (privat, Amateurfunk, Studium und Forschung, auch durch Schulen, Vereine und öffentliche Einrichtungen) gemäß der PolyForm Noncommercial License 1.0.0 (Datei [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); maßgeblich ist der englische Text). Eine kommerzielle Nutzung ist ohne Erlaubnis des Autors nicht gestattet. Es wird ohne jede Gewährleistung verteilt. Versionen bis 0.7.0 bleiben unter der GNU GPL-3.0. Die Daten der externen Quellen bleiben Eigentum der jeweiligen Einrichtungen, mit deren Bedingungen (zum Beispiel die GIRO-Daten: CC BY-NC-SA 4.0, nur nichtkommerzielle Nutzung).
