# E-LAYER ANALYZER

*hazırlayan: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · **Türkçe** · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER**, iyonosferin **E katmanını** ilgilendiren tüm VHF yayılım modlarını çözümleyen, radyo amatörleri için ücretsiz bir programdır: **sporadik E** (kıtalar arası çok atlamalı bağlantılar dahil), **F.A.I.** (alan hizalı düzensizlikler), **meteor scatter** (yerleşik YA-MS programıyla) ve **radyo aurorası**. **Windows (64 ve 32 bit), Linux, Raspberry Pi ve Mac** üzerinde, **36 dilde** çalışır ve kendi klasörü dışına hiçbir şey yazmaz.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Sekmeler

| Sekme | Ne yapar |
|---|---|
| [SPORADIC-E](Sporadic-E-tr) | Haritada Es spot'ları, iki istasyonun ilk atlaması, Maidenhead kareleri üzerinde Es bulutları, istasyonunuz için MUF |
| [BENCHMARK Es](Benchmark-Es-tr) | Bütün bir ADIF logu üzerinde (başka bir istasyonun logu da olabilir) deney tezgâhı: günlere ve saatlere göre QSO'lar, sektörlere göre skip, tahmini foEs, çok atlama denetimi, bulut kayması |
| [BENCHMARK 50 MHz](Benchmark-50-tr) | Bir ya da iki ADIF logundan 50 MHz'de çok atlamalı sporadik E: Mercator haritası, gün ve saat, isteğe bağlı foEs, WWL ile büyütülmüş yol, 150 km içindeki QSO'lar |
| [İYONOSONDLAR](Ionosondes-tr) | GIRO iyonosondlarından canlı foEs, foF2 ve MUF(D), 24 saatlik grafik, açılan bantlarla sporadik E MUF'u, spot'larla karşılaştırma |
| [ZAMAN İÇİNDE Es BULUTLARI](Es-Clouds-Over-Time-tr) | Chartier 2022 yöntemiyle adım adım Es bulutları: hücre başına en küçük foEs ve NmE, oturumun spot'larından, ADIF logundan ya da CSV spot'larından |
| [F.A.I.](FAI-tr) | Bir istasyon çifti için scatter point'lerin scatter trail'i ve bir noktayı doğrulamak için izo-yansıma eğrileri |
| [METEOR SCATTER](Meteor-Scatter-tr) | YA-MS programının tamamı (yağmur verimi, radarlar, tahminler) |
| [AURORA](Aurora-tr) | Aurora ovali, NOAA Kp ve güneş rüzgârı, aurora scatter trail'i ve izo-yansıma, önerilen anten yönü |
| [DATA COLLECTION](Data-Collection-tr) | Üç telnet oturumu (DX cluster, RBN, PSKReporter'lı DM4X), toplanan spot'lar, CALL3 veritabanı |
| [LOG ADIF](Log-ADIF-tr) | 28 MHz'den yukarı bant bant çalışılmış ve onaylanmış kareler, ADIF'inizden ya da LoTW'den |
| [KAYNAKLAR, HESAPLAMA SEÇİMLERİNİN ÖZETİ, KULLANIM KILAVUZU, TEKNİK RAPOR](Sources-and-Technical-Document-tr) | Kaynaklar, formüller ve hesaplama seçimleri, ayrıntılı kullanım kılavuzu, teknik rapor: Word'e aktarılabilir |

## Başlarken

1. [Kurulum](Installation-tr)
2. [İlk adımlar](Getting-Started-tr)
3. [Renkler ve diller](Colours-and-Languages-tr)
4. [Veri klasörü](Data-Folder-tr)
5. [Sıkça sorulan sorular](FAQ-tr)

## Ana kaynaklar

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, sporadik E mesafe tablosu ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (YA-MS'in kaynağı).

Tam liste programın KAYNAKLAR sekmesindedir.

## Teşekkürler

50 MHz'de sporadik E'nin geliştirilmesi için: **Johan IW2DNI** ve **Fabio IZ7NLJ**.

## Lisans

E-LAYER ANALYZER, PolyForm Noncommercial License 1.0.0 kapsamında her türlü ticari olmayan kullanım için (kişisel, amatör telsiz, öğrenim ve araştırma; okullar, dernekler ve kamu kurumları dahil) ücretsizdir ([LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md) dosyası; İngilizce metin esastır). Yazarın izni olmadan ticari kullanıma izin verilmez. Hiçbir garanti olmaksızın dağıtılır. 0.7.0 ve önceki sürümler GNU GPL-3.0 altında kalır. Dış kaynakların verileri ilgili kuruluşlara aittir ve kendi koşullarına tabidir (örneğin GIRO verileri: CC BY-NC-SA 4.0, yalnızca ticari olmayan kullanım).
