# E-LAYER ANALYZER

*disusun oleh Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · **Bahasa Indonesia** · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** adalah program gratis untuk radio amatir yang menganalisis setiap mode propagasi VHF yang melibatkan **lapisan E** ionosfer: **sporadic-E** (termasuk multi-lompatan antarbenua), **F.A.I.** (iregularitas yang sejajar medan magnet), **meteor scatter** (dengan program YA-MS terpasang di dalamnya) dan **aurora radio**. Program berjalan di **Windows (64 dan 32 bit), Linux, Raspberry Pi dan Mac**, dalam **36 bahasa**, dan tidak menulis apa pun di luar foldernya sendiri.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Tab-tab

| Tab | Fungsinya |
|---|---|
| [SPORADIC-E](Sporadic-E-id) | Spot Es di peta, lompatan pertama kedua stasiun, awan Es pada kotak Maidenhead, MUF untuk stasiun Anda |
| [BENCHMARK Es](Benchmark-Es-id) | Bangku uji pada satu log ADIF utuh (bahkan dari stasiun lain): QSO per hari dan per jam, skip per sektor, perkiraan foEs, pemeriksaan multi-lompatan, pergeseran awan |
| [BENCHMARK 50 MHz](Benchmark-50-id) | Sporadic-E multi-lompatan di 50 MHz dari satu atau dua log ADIF: peta Mercator, hari dan jam, foEs opsional, lintasan diperbesar dengan WWL, QSO dalam radius 150 km |
| [IONOSONDE](Ionosondes-id) | foEs, foF2, dan MUF(D) langsung dari ionosonde GIRO, grafik 24 jam, MUF E-sporadis dengan band yang terbuka, perbandingan dengan spot |
| [AWAN Es DARI WAKTU KE WAKTU](Es-Clouds-Over-Time-id) | Awan Es langkah demi langkah dengan metode Chartier 2022: foEs minimum dan NmE per sel, dari spot sesi, log ADIF, atau spot CSV |
| [F.A.I.](FAI-id) | Scatter trail dari scatter point untuk sepasang stasiun, dan kurva iso-refleksi untuk memverifikasi sebuah titik |
| [METEOR SCATTER](Meteor-Scatter-id) | Program YA-MS lengkap (efisiensi hujan meteor, radar, prakiraan) |
| [AURORA](Aurora-id) | Oval aurora, Kp NOAA dan angin surya, scatter trail aurora dan iso-refleksi, arah antena yang disarankan |
| [DATA COLLECTION](Data-Collection-id) | Tiga sesi telnet (DX cluster, RBN, DM4X dengan PSKReporter), spot terkumpul, basis data CALL3 |
| [LOG ADIF](Log-ADIF-id) | Kotak yang dikerjakan dan terkonfirmasi band demi band mulai 28 MHz ke atas, dari ADIF Anda atau dari LoTW |
| [SUMBER, RINGKASAN PILIHAN PERHITUNGAN, PANDUAN PENGGUNAAN, LAPORAN TEKNIS](Sources-and-Technical-Document-id) | Sumber, rumus dan pilihan perhitungan, panduan penggunaan yang mendalam, laporan teknis: dapat diekspor ke Word |

## Memulai

1. [Instalasi](Installation-id)
2. [Memulai](Getting-Started-id)
3. [Warna dan bahasa](Colours-and-Languages-id)
4. [Folder data](Data-Folder-id)
5. [Pertanyaan yang sering diajukan](FAQ-id)

## Sumber utama

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabel jarak sporadic-E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (sumber YA-MS).

Daftar lengkapnya ada di tab SUMBER pada program.

## Ucapan terima kasih

Untuk pengembangan sporadic-E di 50 MHz: **Johan IW2DNI** dan **Fabio IZ7NLJ**.

## Lisensi

E-LAYER ANALYZER gratis untuk penggunaan nonkomersial apa pun (pribadi, radio amatir, studi dan penelitian, juga oleh sekolah, asosiasi, dan lembaga publik) berdasarkan PolyForm Noncommercial License 1.0.0 (berkas [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); teks bahasa Inggris yang berlaku). Penggunaan komersial tidak diizinkan tanpa izin penulis. Didistribusikan tanpa jaminan apa pun. Versi hingga 0.7.0 tetap di bawah GNU GPL-3.0. Data dari sumber eksternal tetap milik lembaga masing-masing, dengan ketentuannya sendiri (misalnya data GIRO: CC BY-NC-SA 4.0, hanya untuk penggunaan nonkomersial).
