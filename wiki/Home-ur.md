# E-LAYER ANALYZER

*از Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · **اردو** · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** ریڈیو شوقیہ آپریٹروں کے لیے ایک مفت پروگرام ہے جو آئنوسفیئر کی **E تہہ** سے متعلق VHF پھیلاؤ کے تمام طریقوں کا تجزیہ کرتا ہے: **sporadic-E** (بین البراعظمی کثیر ہاپ سمیت)، **F.A.I.** (ارضی مقناطیسی میدان کے ساتھ صف بند بے قاعدگیاں)، **meteor scatter** (شامل شدہ YA-MS پروگرام کے ساتھ) اور **ریڈیو aurora**۔ یہ **Windows (64 اور 32 بٹ)، Linux، Raspberry Pi اور Mac** پر، **36 زبانوں** میں چلتا ہے، اور اپنے فولڈر سے باہر کچھ نہیں لکھتا۔

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## ٹیب

| ٹیب | کیا کرتا ہے |
|---|---|
| [SPORADIC-E](Sporadic-E-ur) | نقشے پر Es اسپاٹ، دونوں اسٹیشنوں کا پہلا ہاپ، Maidenhead مربعوں پر Es بادل، آپ کے اسٹیشن کی MUF |
| [BENCHMARK Es](Benchmark-Es-ur) | پوری ADIF لاگ پر آزمائشی بینچ (کسی دوسرے اسٹیشن کی بھی): دن اور گھنٹے کے لحاظ سے QSO، سیکٹر وار اسکپ، تخمینی foEs، کثیر ہاپ کی جانچ، بادلوں کی حرکت |
| [BENCHMARK 50 MHz](Benchmark-50-ur) | ایک یا دو ADIF لاگوں سے 50 MHz پر کثیر ہاپ sporadic-E: Mercator نقشہ، دن اور وقت، اختیاری foEs، WWL کے ساتھ بڑا کیا گیا راستہ، 150 km کے اندر QSO |
| [آئنوسونڈ](Ionosondes-ur) | GIRO آئنوسونڈز سے براہِ راست foEs، foF2 اور MUF(D)، 24 گھنٹے کا گراف، کھلنے والے بینڈوں کے ساتھ sporadic-E کی MUF، اسپاٹس سے موازنہ |
| [وقت کے ساتھ Es بادل](Es-Clouds-Over-Time-ur) | Chartier 2022 کے طریقے سے قدم بہ قدم Es بادل: ہر خانے کی کم از کم foEs اور NmE، سیشن کے اسپاٹس، ADIF لاگ یا CSV اسپاٹس سے |
| [F.A.I.](FAI-ur) | اسٹیشنوں کے ایک جوڑے کے لیے scatter points کی Scatter trail، اور کسی نقطے کی جانچ کے لیے یکساں انعکاس کی لکیریں |
| [METEOR SCATTER](Meteor-Scatter-ur) | مکمل YA-MS پروگرام (شہابی بارشوں کی کارکردگی، ریڈار، پیش گوئیاں) |
| [AURORA](Aurora-ur) | شفقی بیضوی حلقہ، NOAA Kp اور شمسی ہوا، aurora کی Scatter trail اور یکساں انعکاس، تجویز کردہ بیم کا رخ |
| [DATA COLLECTION](Data-Collection-ur) | تین Telnet سیشن (DX cluster، RBN، PSKReporter کے ساتھ DM4X)، جمع شدہ اسپاٹ، CALL3 ڈیٹا بیس |
| [LOG ADIF](Log-ADIF-ur) | 28 MHz اور اوپر بینڈ بہ بینڈ رابطہ شدہ اور تصدیق شدہ مربعے، آپ کی ADIF یا LoTW سے |
| [ذرائع، حسابی انتخاب کا خلاصہ، استعمال کی ہدایات، تکنیکی رپورٹ](Sources-and-Technical-Document-ur) | ذرائع، فارمولے اور حسابی انتخاب، تفصیلی استعمال کی ہدایات، تکنیکی رپورٹ: Word میں برآمد کے قابل |

## آغاز

1. [انسٹالیشن](Installation-ur)
2. [پہلی بار چلانا](Getting-Started-ur)
3. [رنگ اور زبانیں](Colours-and-Languages-ur)
4. [ڈیٹا فولڈر](Data-Folder-ur)
5. [اکثر پوچھے جانے والے سوالات](FAQ-ur)

## مرکزی ذرائع

- G. Cerrotta IC8FAX، C. Cerrotta IC8TEM، *IL F.A.I., quello strano fenomeno del dopo E-sporadico*، Capri، 2011۔
- G. Cerrotta IC8FAX، [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html)۔
- F. Egano IK3XTV، sporadic-E فاصلوں کا جدول ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/))۔
- C. Cerrotta IC8TEM، G. Sartori IV3GTH، *METEOR-SCATTER* (YA-MS کا ماخذ)۔

مکمل فہرست پروگرام کے ذرائع ٹیب میں ہے۔

## اعترافات

50 MHz میں Sporadic-E کی تیاری کے لیے: **Johan IW2DNI** اور **Fabio IZ7NLJ**۔

## لائسنس

E-LAYER ANALYZER کسی بھی غیر تجارتی استعمال (ذاتی، شوقیہ ریڈیو، تعلیم اور تحقیق، بشمول اسکولوں، انجمنوں اور سرکاری اداروں کے) کے لیے PolyForm Noncommercial License 1.0.0 کے تحت مفت ہے (فائل [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md)؛ انگریزی متن ہی مستند ہے)۔ مصنف کی اجازت کے بغیر تجارتی استعمال کی اجازت نہیں۔ یہ بغیر کسی ضمانت کے تقسیم کیا جاتا ہے۔ 0.7.0 تک کے ورژن GNU GPL-3.0 کے تحت ہی رہیں گے۔ بیرونی ذرائع کا ڈیٹا متعلقہ اداروں کا ہی رہتا ہے، ان کی اپنی شرائط کے ساتھ (مثلاً GIRO کا ڈیٹا: CC BY-NC-SA 4.0، صرف غیر تجارتی استعمال)۔
