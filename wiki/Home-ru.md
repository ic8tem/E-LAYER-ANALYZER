# E-LAYER ANALYZER

*автор: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · **Русский** · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** — бесплатная программа для радиолюбителей, которая анализирует все виды распространения УКВ с участием **слоя E** ионосферы: **спорадический E** (в том числе многоскачковый межконтинентальный), **F.A.I.** (неоднородности, вытянутые вдоль магнитного поля), **meteor scatter** (со встроенной программой YA-MS) и **радиоаврора**. Работает в **Windows (64 и 32 бит), Linux, Raspberry Pi и Mac**, на **36 языках**, и ничего не записывает за пределами своей папки.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Вкладки

| Вкладка | Назначение |
|---|---|
| [SPORADIC-E](Sporadic-E-ru) | Споты Es на карте, первый скачок обеих станций, облака Es по квадратам Maidenhead, MUF для вашей станции |
| [BENCHMARK Es](Benchmark-Es-ru) | Испытательный стенд на целом логе ADIF (в том числе другой станции): QSO по дням и по часам, мёртвая зона по секторам, оценка foEs, проверка многоскачкового прохождения, смещение облаков |
| [BENCHMARK 50 MHz](Benchmark-50-ru) | Многоскачковый спорадический E на 50 MHz по одному или двум логам ADIF: карта Меркатора, день и время, необязательная foEs, увеличенная трасса с WWL, QSO в окрестности 150 km |
| [ИОНОЗОНДЫ](Ionosondes-ru) | foEs, foF2 и MUF(D) в реальном времени с ионозондов GIRO, график за 24 часа, MUF спорадического E с открывающимися диапазонами, сравнение со спотами |
| [ОБЛАКА Es ВО ВРЕМЕНИ](Es-Clouds-Over-Time-ru) | Облака Es шаг за шагом по методу Chartier 2022: минимальная foEs и NmE по ячейкам, из спотов сессии, журнала ADIF или спотов CSV |
| [F.A.I.](FAI-ru) | Scatter trail точек рассеяния для пары станций и линии изоотражения (isoflection loci) с проверкой точки |
| [METEOR SCATTER](Meteor-Scatter-ru) | Полная программа YA-MS (эффективность метеорных потоков, радары, прогнозы) |
| [AURORA](Aurora-ru) | Авроральный овал, Kp и солнечный ветер NOAA, Scatter trail и авроральное изоотражение, рекомендуемое направление антенны |
| [DATA COLLECTION](Data-Collection-ru) | Три сессии telnet (DX-кластер, RBN, DM4X с PSKReporter), собранные споты, база CALL3 |
| [LOG ADIF](Log-ADIF-ru) | Сработанные и подтверждённые квадраты по каждому диапазону от 28 MHz и выше, из вашего ADIF или из LoTW |
| [ИСТОЧНИКИ, СВОДКА РАСЧЁТНЫХ РЕШЕНИЙ, РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ, ТЕХНИЧЕСКИЙ ОТЧЁТ](Sources-and-Technical-Document-ru) | Источники, формулы и расчётные решения, подробное руководство пользователя, технический отчёт: с экспортом в Word |

## С чего начать

1. [Установка](Installation-ru)
2. [Первый запуск](Getting-Started-ru)
3. [Цветовые схемы и языки](Colours-and-Languages-ru)
4. [Папка данных](Data-Folder-ru)
5. [Часто задаваемые вопросы](FAQ-ru)

## Основные источники

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, таблица расстояний спорадического E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (источник YA-MS).

Полный список — на вкладке ИСТОЧНИКИ в программе.

## Благодарности

За развитие спорадического слоя E на 50 MHz: **Johan IW2DNI** и **Fabio IZ7NLJ**.

## Лицензия

E-LAYER ANALYZER бесплатен для любого некоммерческого использования (личного, радиолюбительского, учебного и исследовательского, в том числе школами, ассоциациями и государственными учреждениями) по лицензии PolyForm Noncommercial License 1.0.0 (файл [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); юридическую силу имеет английский текст). Коммерческое использование без разрешения автора не допускается. Распространяется без каких-либо гарантий. Версии до 0.7.0 включительно остаются под лицензией GNU GPL-3.0. Данные внешних источников остаются собственностью соответствующих организаций, на их условиях (например, данные GIRO: CC BY-NC-SA 4.0, только для некоммерческого использования).
