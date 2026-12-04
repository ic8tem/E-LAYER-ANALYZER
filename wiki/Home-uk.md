# E-LAYER ANALYZER

*автор: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · **Українська** · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** — безкоштовна програма для радіоаматорів, яка аналізує всі види поширення УКХ за участю **шару E** іоносфери: **спорадичне E** (зокрема міжконтинентальне багатострибкове), **F.A.I.** (неоднорідності, витягнуті вздовж геомагнітного поля), **meteor scatter** (із вбудованою програмою YA-MS) і **радіоаврору**. Працює у **Windows (64 і 32 біт), Linux, Raspberry Pi і Mac**, **36 мовами**, і нічого не записує за межами власної теки.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Вкладки

| Вкладка | Що робить |
|---|---|
| [SPORADIC-E](Sporadic-E-uk) | Споти Es на мапі, перший стрибок обох станцій, хмари Es на квадратах Maidenhead, MUF для вашої станції |
| [BENCHMARK Es](Benchmark-Es-uk) | Випробувальний стенд для цілого журналу ADIF (навіть іншої станції): QSO за днями й годинами, skip за секторами, оцінена foEs, перевірка багатострибкових трас, зміщення хмар |
| [BENCHMARK 50 MHz](Benchmark-50-uk) | Багатострибкове спорадичне E на 50 MHz з одного або двох журналів ADIF: мапа Меркатора, день і час, необов'язкова foEs, збільшена траса з WWL, QSO в межах 150 km |
| [ІОНОСОНДИ](Ionosondes-uk) | foEs, foF2 і MUF(D) наживо з іоносонд GIRO, графік за 24 години, MUF спорадичного E з діапазонами, що відкриваються, порівняння зі спотами |
| [ХМАРИ Es У ЧАСІ](Es-Clouds-Over-Time-uk) | Хмари Es крок за кроком за методом Chartier 2022: мінімальна foEs і NmE для клітинки, зі спотів сесії, журналу ADIF або спотів CSV |
| [F.A.I.](FAI-uk) | Scatter trail — лінія точок розсіювання для пари станцій, і лінії ізовідбиття для перевірки точки |
| [METEOR SCATTER](Meteor-Scatter-uk) | Повна програма YA-MS (ефективність потоків, радари, прогнози) |
| [AURORA](Aurora-uk) | Авроральний овал, Kp від NOAA і сонячний вітер, авроральний scatter trail та ізовідбиття, рекомендований напрямок антени |
| [DATA COLLECTION](Data-Collection-uk) | Три сесії telnet (DX cluster, RBN, DM4X з PSKReporter), зібрані споти, база CALL3 |
| [LOG ADIF](Log-ADIF-uk) | Зроблені й підтверджені квадрати по діапазонах від 28 MHz і вище, з вашого ADIF або з LoTW |
| [ДЖЕРЕЛА, ЗВЕДЕННЯ РОЗРАХУНКОВИХ РІШЕНЬ, ПОСІБНИК КОРИСТУВАЧА, ТЕХНІЧНИЙ ЗВІТ](Sources-and-Technical-Document-uk) | Джерела, формули й розрахункові рішення, докладний посібник користувача, технічний звіт: з експортом у Word |

## Початок роботи

1. [Встановлення](Installation-uk)
2. [Початок роботи](Getting-Started-uk)
3. [Колірні схеми і мови](Colours-and-Languages-uk)
4. [Тека даних](Data-Folder-uk)
5. [Часті запитання](FAQ-uk)

## Основні джерела

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, таблиця відстаней для спорадичного E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (джерело YA-MS).

Повний перелік — у вкладці ДЖЕРЕЛА програми.

## Подяки

За розвиток спорадичного E на 50 MHz: **Johan IW2DNI** і **Fabio IZ7NLJ**.

## Ліцензія

E-LAYER ANALYZER безкоштовний для будь-якого некомерційного використання (особистого, радіоаматорського, навчального та дослідницького, зокрема школами, асоціаціями й державними установами) за ліцензією PolyForm Noncommercial License 1.0.0 (файл [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); чинним є англійський текст). Комерційне використання без дозволу автора заборонене. Поширюється без жодних гарантій. Версії до 0.7.0 включно залишаються під ліцензією GNU GPL-3.0. Дані зовнішніх джерел належать відповідним установам і мають свої умови (наприклад, дані GIRO: CC BY-NC-SA 4.0, лише некомерційне використання).
