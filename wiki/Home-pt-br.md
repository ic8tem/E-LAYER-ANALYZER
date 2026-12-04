# E-LAYER ANALYZER

*por Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · [Français](Home-fr) · [Español](Home-es) · [Português](Home-pt) · **Português (Brasil)** · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

O **E-LAYER ANALYZER** é um programa gratuito para radioamadores que analisa todos os modos de propagação VHF que envolvem a **camada E** da ionosfera: **esporádica E** (incluindo o multi-salto intercontinental), **F.A.I.** (irregularidades alinhadas com o campo), **meteor scatter** (com o programa YA-MS integrado) e **aurora rádio**. Funciona em **Windows (64 e 32 bits), Linux, Raspberry Pi e Mac**, em **36 idiomas**, e não grava nada fora da sua própria pasta.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## As abas

| Aba | O que faz |
|---|---|
| [SPORADIC-E](Sporadic-E-pt-br) | Spots Es no mapa, primeiro salto de ambas as estações, nuvens Es nos quadrados Maidenhead, MUF para a sua estação |
| [BENCHMARK Es](Benchmark-Es-pt-br) | Banco de testes sobre um log ADIF completo (mesmo de outra estação): QSO por dia e por hora, skip por setores, foEs estimada, verificação do multi-salto, deslocamento das nuvens |
| [BENCHMARK 50 MHz](Benchmark-50-pt-br) | Esporádica E multi-salto em 50 MHz a partir de um ou dois logs ADIF: mapa de Mercator, dia e horário, foEs opcional, percurso ampliado com o WWL, QSO em um raio de 150 km |
| [IONOSSONDAS](Ionosondes-pt-br) | foEs, foF2 e MUF(D) ao vivo das ionossondas GIRO, gráfico de 24 horas, MUF da esporádica E com as bandas que se abrem, comparação com os spots |
| [NUVENS Es NO TEMPO](Es-Clouds-Over-Time-pt-br) | Nuvens Es passo a passo com o método de Chartier 2022: foEs mínima e NmE por célula, a partir dos spots da sessão, de um log ADIF ou de spots CSV |
| [F.A.I.](FAI-pt-br) | Scatter trail dos scatter points para um par de estações, e lugares de iso-reflexão para verificar um ponto |
| [METEOR SCATTER](Meteor-Scatter-pt-br) | O programa YA-MS completo (eficiência das chuvas, radares, previsões) |
| [AURORA](Aurora-pt-br) | Oval auroral, Kp da NOAA e vento solar, scatter trail auroral e iso-reflexão, apontamento recomendado |
| [DATA COLLECTION](Data-Collection-pt-br) | Três sessões telnet (DX cluster, RBN, DM4X com PSKReporter), spots coletados, base de dados CALL3 |
| [LOG ADIF](Log-ADIF-pt-br) | Quadrados trabalhados e confirmados banda a banda a partir de 28 MHz, do seu ADIF ou do LoTW |
| [FONTES, SÍNTESE DAS ESCOLHAS DE CÁLCULO, MANUAL DO USUÁRIO, RELATÓRIO TÉCNICO](Sources-and-Technical-Document-pt-br) | Fontes, fórmulas e escolhas de cálculo, manual do usuário detalhado, relatório técnico: exportáveis para Word |

## Primeiros passos

1. [Instalação](Installation-pt-br)
2. [Primeiros passos](Getting-Started-pt-br)
3. [Cores e idiomas](Colours-and-Languages-pt-br)
4. [Pasta de dados](Data-Folder-pt-br)
5. [Perguntas frequentes](FAQ-pt-br)

## Fontes principais

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tabela de distâncias da esporádica E ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (fonte do YA-MS).

A lista completa está na aba FONTES do programa.

## Agradecimentos

Pelo desenvolvimento da esporádica E em 50 MHz: **Johan IW2DNI** e **Fabio IZ7NLJ**.

## Licença

O E-LAYER ANALYZER é gratuito para qualquer uso não comercial (pessoal, radioamador, estudo e pesquisa, inclusive por escolas, associações e órgãos públicos) nos termos da PolyForm Noncommercial License 1.0.0 (arquivo [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md); prevalece o texto em inglês). O uso comercial não é permitido sem a autorização do autor. É distribuído sem nenhuma garantia. As versões até a 0.7.0 continuam sob a GNU GPL-3.0. Os dados das fontes externas continuam pertencendo às respectivas entidades, com as suas condições (por exemplo, os dados GIRO: CC BY-NC-SA 4.0, apenas uso não comercial).
