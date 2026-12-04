# E-LAYER ANALYZER

*por Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · **Português** · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

O **E-LAYER ANALYZER** é um programa gratuito para radioamadores que analisa todos os modos de propagação VHF que envolvem a **camada E** da ionosfera: **esporádica E** (incluindo o multi-salto intercontinental), **F.A.I.** (irregularidades alinhadas com o campo), **meteor scatter** (com o programa YA-MS integrado) e **aurora rádio**. Funciona em **Windows (64 e 32 bits), Linux, Raspberry Pi e Mac**, em **36 idiomas**, e não escreve nada fora da sua própria pasta.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Os separadores

| Separador | O que faz |
|---|---|
| [SPORADIC-E](Sporadic-E-pt) | Spots Es no mapa, primeiro salto de ambas as estações, nuvens Es nos quadrados Maidenhead, MUF para a sua estação |
| [BENCHMARK Es](Benchmark-Es-pt) | Banco de ensaio sobre um log ADIF completo (mesmo de outra estação): QSO por dia e por hora, skip por setores, foEs estimada, verificação do multi-salto, deslocação das nuvens |
| [BENCHMARK 50 MHz](Benchmark-50-pt) | Esporádica E multi-salto nos 50 MHz a partir de um ou dois logs ADIF: mapa Mercator, dia e horário, foEs opcional, percurso ampliado com o WWL, QSO num raio de 150 km |
| [IONOSSONDAS](Ionosondes-pt) | foEs, foF2 e MUF(D) em direto das ionossondas GIRO, gráfico de 24 horas, MUF da esporádica E com as bandas que se abrem, comparação com os spots |
| [NUVENS Es NO TEMPO](Es-Clouds-Over-Time-pt) | Nuvens Es passo a passo com o método de Chartier 2022: foEs mínima e NmE por célula, a partir dos spots da sessão, de um log ADIF ou de spots CSV |
| [F.A.I.](FAI-pt) | Scatter trail dos scatter points para um par de estações, e lugares de iso-reflexão para verificar um ponto |
| [METEOR SCATTER](Meteor-Scatter-pt) | O programa YA-MS completo (eficiência das chuvas, radares, previsões) |
| [AURORA](Aurora-pt) | Oval auroral, Kp da NOAA e vento solar, scatter trail auroral e iso-reflexão, apontamento recomendado |
| [DATA COLLECTION](Data-Collection-pt) | Três sessões telnet (DX cluster, RBN, DM4X com PSKReporter), spots recolhidos, base de dados CALL3 |
| [LOG ADIF](Log-ADIF-pt) | Quadrados trabalhados e confirmados banda a banda a partir dos 28 MHz, do seu ADIF ou do LoTW |
| [FONTES, SÍNTESE DAS ESCOLHAS DE CÁLCULO, MANUAL DE UTILIZAÇÃO, RELATÓRIO TÉCNICO](Sources-and-Technical-Document-pt) | Fontes, fórmulas e escolhas de cálculo, manual de utilização aprofundado, relatório técnico: exportáveis para Word |

## Primeiros passos

1. [Instalação](Installation-pt)
2. [Primeiros passos](Getting-Started-pt)
3. [Cores e idiomas](Colours-and-Languages-pt)
4. [Pasta de dados](Data-Folder-pt)
5. [Perguntas frequentes](FAQ-pt)

## Fontes principais

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabela de distâncias da esporádica E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (fonte do YA-MS).

A lista completa está no separador FONTES do programa.

## Agradecimentos

Pelo desenvolvimento da esporádica E em 50 MHz: **Johan IW2DNI** e **Fabio IZ7NLJ**.

## Licença

O E-LAYER ANALYZER é gratuito para qualquer utilização não comercial (pessoal, radioamadorismo, estudo e investigação, também por escolas, associações e entidades públicas) nos termos da PolyForm Noncommercial License 1.0.0 (ficheiro [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); prevalece o texto em inglês). Não é permitida a utilização comercial sem autorização do autor. É distribuído sem qualquer garantia. As versões até à 0.7.0 continuam sob a GNU GPL-3.0. Os dados das fontes externas continuam a pertencer às respetivas entidades, com as suas condições (por exemplo, os dados GIRO: CC BY-NC-SA 4.0, apenas uso não comercial).
