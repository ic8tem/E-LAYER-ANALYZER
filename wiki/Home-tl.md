# E-LAYER ANALYZER

*inihanda ni Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · **Tagalog** · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

Ang **E-LAYER ANALYZER** ay isang libreng programa para sa mga radio amateur na sumusuri sa bawat mode ng propagasyon sa VHF na may kinalaman sa **E layer** ng ionosphere: **sporadic-E** (kasama ang intercontinental na multi-hop), **F.A.I.** (field-aligned irregularities), **meteor scatter** (kasama ang built-in na programang YA-MS) at **radio aurora**. Tumatakbo ito sa **Windows (64 at 32 bit), Linux, Raspberry Pi at Mac**, sa **36 wika**, at walang isinusulat sa labas ng sarili nitong folder.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Ang mga tab

| Tab | Ano ang ginagawa |
|---|---|
| [SPORADIC-E](Sporadic-E-tl) | Mga spot ng Es sa mapa, unang hop ng dalawang istasyon, mga ulap ng Es sa mga Maidenhead grid square, MUF para sa iyong istasyon |
| [BENCHMARK Es](Benchmark-Es-tl) | Test bench sa isang buong ADIF log (kahit mula sa ibang istasyon): mga QSO bawat araw at bawat oras, skip ayon sa sektor, tinatayang foEs, pagsusuri ng multi-hop, pag-usad ng mga ulap |
| [BENCHMARK 50 MHz](Benchmark-50-tl) | Multi-hop na sporadic-E sa 50 MHz mula sa isa o dalawang ADIF log: mapang Mercator, araw at oras, opsiyonal na foEs, pinalaking landas na may WWL, mga QSO sa loob ng 150 km |
| [MGA IONOSONDE](Ionosondes-tl) | foEs, foF2 at MUF(D) nang live mula sa mga GIRO ionosonde, graph ng 24 oras, MUF ng E-sporadic kasama ang mga bandang nagbubukas, paghahambing sa mga spot |
| [MGA ULAP NG Es SA PAGLIPAS NG ORAS](Es-Clouds-Over-Time-tl) | Mga ulap ng Es hakbang-hakbang gamit ang paraan ni Chartier 2022: pinakamababang foEs at NmE bawat cell, mula sa mga spot ng session, ADIF log o CSV spot |
| [F.A.I.](FAI-tl) | Scatter trail ng mga scatter point para sa isang pares ng istasyon, at mga iso-repleksiyong locus para suriin ang isang punto |
| [METEOR SCATTER](Meteor-Scatter-tl) | Ang buong programang YA-MS (episyensya ng mga shower, mga radar, mga pagtataya) |
| [AURORA](Aurora-tl) | Auroral oval, Kp ng NOAA at solar wind, auroral na scatter trail at iso-repleksiyon, inirerekomendang tutok ng beam |
| [DATA COLLECTION](Data-Collection-tl) | Tatlong telnet session (DX cluster, RBN, DM4X na may PSKReporter), mga nakolektang spot, database ng CALL3 |
| [LOG ADIF](Log-ADIF-tl) | Mga grid square na nakontak at kumpirmado bawat banda mula 28 MHz pataas, mula sa iyong ADIF o mula sa LoTW |
| [MGA SANGGUNIAN, BUOD NG MGA PAGPILI SA KALKULASYON, MANWAL NG PAGGAMIT, TEKNIKAL NA ULAT](Sources-and-Technical-Document-tl) | Mga sanggunian, pormula at pagpili sa kalkulasyon, malalim na manwal ng paggamit, teknikal na ulat: maaaring i-export sa Word |

## Pagsisimula

1. [Pag-install](Installation-tl)
2. [Pagsisimula](Getting-Started-tl)
3. [Mga kulay at wika](Colours-and-Languages-tl)
4. [Folder ng datos](Data-Folder-tl)
5. [Mga madalas itanong](FAQ-tl)

## Pangunahing sanggunian

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, talahanayan ng distansiya ng sporadic-E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (sanggunian ng YA-MS).

Nasa tab na MGA SANGGUNIAN ng programa ang buong listahan.

## Pasasalamat

Para sa pagbuo ng sporadic-E sa 50 MHz: **Johan IW2DNI** at **Fabio IZ7NLJ**.

## Lisensiya

Libre ang E-LAYER ANALYZER para sa anumang hindi pangkomersyal na paggamit (personal, amateur radio, pag-aaral at pananaliksik, pati ng mga paaralan, samahan at pampublikong institusyon) sa ilalim ng PolyForm Noncommercial License 1.0.0 (file na [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); ang tekstong Ingles ang may bisa). Hindi pinapayagan ang pangkomersyal na paggamit nang walang pahintulot ng may-akda. Ipinamamahagi ito nang walang anumang garantiya. Ang mga bersyon hanggang 0.7.0 ay nananatili sa ilalim ng GNU GPL-3.0. Ang datos ng mga panlabas na sanggunian ay nananatiling pag-aari ng kani-kaniyang institusyon, ayon sa sarili nilang mga kondisyon (halimbawa, ang datos ng GIRO: CC BY-NC-SA 4.0, para lamang sa hindi pangkomersiyal na gamit).
