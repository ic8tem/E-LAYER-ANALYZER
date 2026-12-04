# E-LAYER ANALYZER

*autor: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · **Polski** · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** to bezpłatny program dla krótkofalowców, który analizuje wszystkie rodzaje propagacji VHF związane z **warstwą E** jonosfery: **E-sporadyczne** (także międzykontynentalny wieloskok), **F.A.I.** (nieregularności zorientowane wzdłuż pola magnetycznego), **meteor scatter** (z wbudowanym programem YA-MS) i **zorzę radiową**. Działa w systemach **Windows (64 i 32 bity), Linux, Raspberry Pi i Mac**, w **36 językach**, i nie zapisuje niczego poza własnym folderem.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Zakładki

| Zakładka | Co robi |
|---|---|
| [SPORADIC-E](Sporadic-E-pl) | Spoty Es na mapie, pierwszy skok obu stacji, obłoki Es na kwadratach Maidenhead, MUF dla twojej stacji |
| [BENCHMARK Es](Benchmark-Es-pl) | Stanowisko testowe na całym logu ADIF (także innej stacji): QSO na dzień i na godzinę, skip według sektorów, szacowana foEs, weryfikacja wieloskoku, przemieszczanie się obłoków |
| [BENCHMARK 50 MHz](Benchmark-50-pl) | Wieloskokowe E-sporadyczne na 50 MHz z jednego lub dwóch logów ADIF: mapa Merkatora, dzień i godziny, opcjonalna foEs, powiększona trasa z WWL, QSO w promieniu 150 km |
| [JONOSONDY](Ionosondes-pl) | foEs, foF2 i MUF(D) na żywo z jonosond GIRO, wykres 24 godzin, MUF E-sporadycznego z pasmami, które się otwierają, porównanie ze spotami |
| [OBŁOKI Es W CZASIE](Es-Clouds-Over-Time-pl) | Obłoki Es krok po kroku metodą Chartiera 2022: minimalna foEs i NmE na komórkę, ze spotów z sesji, logu ADIF lub spotów CSV |
| [F.A.I.](FAI-pl) | Scatter trail scatter pointów dla pary stacji oraz izorefleksja do sprawdzenia punktu |
| [METEOR SCATTER](Meteor-Scatter-pl) | Pełny program YA-MS (efektywność rojów, radary, prognozy) |
| [AURORA](Aurora-pl) | Owal zorzowy, Kp i wiatr słoneczny z NOAA, zorzowy scatter trail i izorefleksja, zalecany kierunek anteny |
| [DATA COLLECTION](Data-Collection-pl) | Trzy sesje telnet (DX cluster, RBN, DM4X z PSKReporter), zebrane spoty, archiwum CALL3 |
| [LOG ADIF](Log-ADIF-pl) | Kwadraty zrobione i potwierdzone pasmo po paśmie od 28 MHz wzwyż, z twojego ADIF lub z LoTW |
| [ŹRÓDŁA, PODSUMOWANIE WYBORÓW OBLICZENIOWYCH, INSTRUKCJA OBSŁUGI, RAPORT TECHNICZNY](Sources-and-Technical-Document-pl) | Źródła, wzory i wybory obliczeniowe, szczegółowa instrukcja obsługi, raport techniczny: z możliwością eksportu do Worda |

## Pierwsze kroki

1. [Instalacja](Installation-pl)
2. [Pierwsze uruchomienie](Getting-Started-pl)
3. [Kolory i języki](Colours-and-Languages-pl)
4. [Folder danych](Data-Folder-pl)
5. [Najczęściej zadawane pytania](FAQ-pl)

## Główne źródła

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabela odległości E-sporadycznego ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (źródło YA-MS).

Pełna lista znajduje się w zakładce ŹRÓDŁA programu.

## Podziękowania

Za rozwój E-sporadycznego na 50 MHz: **Johan IW2DNI** i **Fabio IZ7NLJ**.

## Licencja

E-LAYER ANALYZER jest bezpłatny do każdego niekomercyjnego użytku (osobistego, krótkofalarskiego, naukowego i badawczego, także przez szkoły, stowarzyszenia i instytucje publiczne) na warunkach PolyForm Noncommercial License 1.0.0 (plik [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); wiążący jest tekst angielski). Użycie komercyjne nie jest dozwolone bez zgody autora. Jest rozpowszechniany bez żadnej gwarancji. Wersje do 0.7.0 włącznie pozostają na licencji GNU GPL-3.0. Dane ze źródeł zewnętrznych pozostają własnością odpowiednich instytucji, na ich warunkach (na przykład dane GIRO: CC BY-NC-SA 4.0, tylko do użytku niekomercyjnego).
