# E-LAYER ANALYZER

*작성: Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · **한국어** · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER**는 전리층 **E층**이 관여하는 모든 VHF 전파 모드를 분석하는 아마추어 무선사용 무료 프로그램입니다: **스포라딕 E**(대륙 간 멀티홉 포함), **F.A.I.**(자기력선 정렬 불규칙 구조), **유성 산란**(YA-MS 프로그램 내장), **전파 오로라**. **Windows(64비트와 32비트), Linux, Raspberry Pi, Mac**에서 **36개 언어**로 동작하며, 자기 폴더 밖에는 아무것도 기록하지 않습니다.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## 탭 구성

| 탭 | 기능 |
|---|---|
| [SPORADIC-E](Sporadic-E-ko) | 지도 위의 Es 스폿, 두 국의 첫 홉, Maidenhead 그리드의 Es 구름, 내 국의 MUF |
| [BENCHMARK Es](Benchmark-Es-ko) | ADIF 로그 전체(다른 국의 로그도 가능)에 대한 시험대: 날짜별·시간별 QSO, 섹터별 스킵, 추정 foEs, 멀티홉 검증, 구름 이동 |
| [BENCHMARK 50 MHz](Benchmark-50-ko) | 하나 또는 두 개의 ADIF 로그로 보는 50 MHz 멀티홉 스포라딕 E: 메르카토르 지도, 날짜와 시간대, 선택적 foEs, WWL이 표시된 확대 경로, 150 km 이내의 QSO |
| [이오노존데](Ionosondes-ko) | GIRO 이오노존데의 실시간 foEs, foF2, MUF(D), 24시간 그래프, 열리는 밴드와 함께 스포라딕 E의 MUF, 스폿과의 비교 |
| [시간에 따른 Es 구름](Es-Clouds-Over-Time-ko) | Chartier 2022의 방법에 따른 스텝별 Es 구름: 셀마다 최소 foEs와 NmE, 세션의 스폿, ADIF 로그 또는 CSV 스폿에서 |
| [F.A.I.](FAI-ko) | 국 쌍에 대한 스캐터 포인트의 Scatter trail, 그리고 한 점을 검증하는 등반사 궤적 |
| [METEOR SCATTER](Meteor-Scatter-ko) | YA-MS 프로그램 전체(유성우 효율, 레이더, 예보) |
| [AURORA](Aurora-ko) | 오로라 오벌, NOAA Kp와 태양풍, 오로라 Scatter trail과 등반사, 추천 빔 지향 |
| [DATA COLLECTION](Data-Collection-ko) | 세 개의 텔넷 세션(DX cluster, RBN, PSKReporter를 전달하는 DM4X), 수집된 스폿, CALL3 데이터베이스 |
| [LOG ADIF](Log-ADIF-ko) | 내 ADIF 또는 LoTW에서 읽은 28 MHz 이상 밴드별 교신·확인 그리드 |
| [출처, 계산 선택 요약, 사용 설명서, 기술 보고서](Sources-and-Technical-Document-ko) | 출처, 공식과 계산 선택, 상세 사용 설명서, 기술 보고서: Word로 내보내기 가능 |

## 시작하기

1. [설치](Installation-ko)
2. [시작하기](Getting-Started-ko)
3. [색 구성과 언어](Colours-and-Languages-ko)
4. [데이터 폴더](Data-Folder-ko)
5. [자주 묻는 질문](FAQ-ko)

## 주요 출처

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, 스포라딕 E 거리 표([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026(YA-MS의 출처).

전체 목록은 프로그램의 출처 탭에 있습니다.

## 감사의 말

50 MHz 스포라딕 E 개발: **Johan IW2DNI**와 **Fabio IZ7NLJ**.

## 라이선스

E-LAYER ANALYZER는 PolyForm Noncommercial License 1.0.0에 따라 모든 비상업적 용도(개인, 아마추어 무선, 학습 및 연구, 학교·단체·공공기관의 사용 포함)로 무료입니다(파일 [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md), 영어 원문이 기준입니다). 저작자의 허락 없이 상업적으로 사용할 수 없습니다. 어떠한 보증도 없이 배포됩니다. 0.7.0까지의 버전은 계속 GNU GPL-3.0을 따릅니다. 외부 출처의 데이터는 각 기관의 것으로, 그 조건을 따릅니다(예: GIRO 데이터: CC BY-NC-SA 4.0, 비상업적 용도만).
