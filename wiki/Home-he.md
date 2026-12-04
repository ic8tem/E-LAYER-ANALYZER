# E-LAYER ANALYZER

*מאת Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · **עברית** · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** היא תוכנה חינמית לחובבי רדיו המנתחת כל אופן התפשטות ב-VHF שבו מעורבת **שכבת E** של היונוספרה: **E ספורדי (sporadic-E)** (כולל רב-קפיצה בין-יבשתית), **F.A.I.** (אי-סדירויות המיושרות לאורך קווי השדה המגנטי), **פיזור מטאורי (meteor scatter)** (עם תוכנת YA-MS המובנית) ו**אורורה ברדיו**. היא פועלת ב-**Windows (‏64 ו-32 ביט), Linux, ‏Raspberry Pi ו-Mac**, ב-**36 שפות**, ואינה כותבת דבר מחוץ לתיקייה שלה.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## הלשוניות

| לשונית | מה היא עושה |
|---|---|
| [SPORADIC-E](Sporadic-E-he) | ספוטי Es על המפה, הקפיצה הראשונה של שתי התחנות, ענני Es על ריבועי Maidenhead, ה-MUF עבור התחנה שלך |
| [BENCHMARK Es](Benchmark-Es-he) | ספסל בדיקה על לוג ADIF שלם (גם של תחנה אחרת): QSO לפי יום ולפי שעה, דילוג (skip) לפי סקטורים, foEs משוער, בדיקת רב-קפיצה, היסחפות העננים |
| [BENCHMARK 50 MHz](Benchmark-50-he) | E ספורדי רב-קפיצה ב-50 MHz מלוג ADIF אחד או שניים: מפת מרקטור, יום ושעה, foEs אופציונלי, נתיב מוגדל עם ה-WWL, ‏QSO בטווח 150 km |
| [יונוסונדות](Ionosondes-he) | foEs, foF2 ו-MUF(D) בזמן אמת מיונוסונדות GIRO, גרף של 24 שעות, MUF של ה-E הספורדי עם הפסים שנפתחים, השוואה עם הספוטים |
| [ענני Es לאורך זמן](Es-Clouds-Over-Time-he) | ענני Es צעד אחר צעד בשיטת Chartier 2022: foEs מינימלית ו-NmE לכל תא, מספוטי ההפעלה, יומן ADIF או ספוטים CSV |
| [F.A.I.](FAI-he) | Scatter trail של נקודות הפיזור לזוג תחנות, ועקומות איזו-החזרה לבדיקת נקודה |
| [METEOR SCATTER](Meteor-Scatter-he) | תוכנת YA-MS המלאה (יעילות מטרים, מכ״מים, תחזיות) |
| [AURORA](Aurora-he) | האליפסה האורורלית, Kp של NOAA ורוח השמש, Scatter trail אורורלי ואיזו-החזרה, כיוון אלומה מומלץ |
| [DATA COLLECTION](Data-Collection-he) | שלושה חיבורי telnet ‏(DX cluster, ‏RBN, ‏DM4X עם PSKReporter), ספוטים שנאספו, מסד הנתונים CALL3 |
| [LOG ADIF](Log-ADIF-he) | ריבועים שבוצע בהם קשר ושאושרו, פס אחר פס מ-28 MHz ומעלה, מה-ADIF שלך או מ-LoTW |
| [מקורות, סיכום בחירות החישוב, מדריך למשתמש, דוח טכני](Sources-and-Technical-Document-he) | מקורות, נוסחאות ובחירות חישוב, מדריך משתמש מפורט, דוח טכני: ניתנים לייצוא ל-Word |

## צעדים ראשונים

1. [התקנה](Installation-he)
2. [צעדים ראשונים](Getting-Started-he)
3. [צבעים ושפות](Colours-and-Languages-he)
4. [תיקיית הנתונים](Data-Folder-he)
5. [שאלות נפוצות](FAQ-he)

## מקורות עיקריים

- G. Cerrotta IC8FAX, ‏C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, קאפרי, 2011.
- G. Cerrotta IC8FAX, ‏[Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, טבלת מרחקים של E ספורדי ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, ‏G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (המקור של YA-MS).

הרשימה המלאה נמצאת בלשונית «מקורות» של התוכנה.

## תודות

על פיתוח ה-E הספורדי ב-50 MHz: **Johan IW2DNI** ו-**Fabio IZ7NLJ**.

## רישיון

E-LAYER ANALYZER ניתן ללא תשלום לכל שימוש לא מסחרי (אישי, חובבות רדיו, לימוד ומחקר, גם על ידי בתי ספר, עמותות וגופים ציבוריים) לפי רישיון PolyForm Noncommercial License 1.0.0 (הקובץ [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); הנוסח האנגלי הוא המחייב). שימוש מסחרי אינו מותר ללא אישור המחבר. הוא מופץ ללא כל אחריות. הגרסאות עד 0.7.0 נשארות תחת GNU GPL-3.0. נתוני המקורות החיצוניים שייכים לגופים המתאימים, עם התנאים שלהם (למשל נתוני GIRO: ‏CC BY-NC-SA 4.0, לשימוש לא מסחרי בלבד).
