# E-LAYER ANALYZER

*par Costantino IC8TEM* — [English](Home) · [Italiano](Home-it) · [Deutsch](Home-de) · [Nederlands](Home-nl) · **Français** · [Español](Home-es) · [Português](Home-pt) · [Português (Brasil)](Home-pt-br) · [Dansk](Home-da) · [Norsk](Home-nb) · [Svenska](Home-sv) · [Íslenska](Home-is) · [Eesti](Home-et) · [Lietuvių](Home-lt) · [Latviešu](Home-lv) · [Polski](Home-pl) · [Čeština](Home-cs) · [Magyar](Home-hu) · [Română](Home-ro) · [Ελληνικά](Home-el) · [Русский](Home-ru) · [Українська](Home-uk) · [Türkçe](Home-tr) · [Afrikaans](Home-af) · [العربية](Home-ar) · [עברית](Home-he) · [اردو](Home-ur) · [हिन्दी](Home-hi) · [বাংলা](Home-bn) · [Bahasa Indonesia](Home-id) · [Tagalog](Home-tl) · [ไทย](Home-th) · [日本語](Home-ja) · [한국어](Home-ko) · [中文](Home-zh) · [中文 (繁體)](Home-zh-tw)

**E-LAYER ANALYZER** est un programme gratuit pour radioamateurs qui analyse tous les modes de propagation VHF faisant intervenir la **couche E** de l'ionosphère : l'**E sporadique** (y compris en multi-bond intercontinental), le **F.A.I.** (irrégularités alignées sur le champ), le **meteor scatter** (avec le programme YA-MS intégré) et l'**aurore radio**. Il fonctionne sous **Windows (64 et 32 bits), Linux, Raspberry Pi et Mac**, en **36 langues**, et n'écrit rien en dehors de son propre dossier.

![SPORADIC-E](https://raw.githubusercontent.com/ic8tem/E-LAYER-ANALYZER/ci-screenshots/1_sporadic_e.png)

## Les onglets

| Onglet | Rôle |
|---|---|
| [SPORADIC-E](Sporadic-E-fr) | Spots Es sur la carte, premier bond des deux stations, nuages Es sur les carrés Maidenhead, MUF pour votre station |
| [BENCHMARK Es](Benchmark-Es-fr) | Banc d'essai sur un log ADIF complet (même d'une autre station) : QSO par jour et par heure, skip par secteur, foEs estimée, vérification du multi-bond, dérive des nuages |
| [BENCHMARK 50 MHz](Benchmark-50-fr) | E sporadique multi-bond sur 50 MHz à partir d'un ou deux logs ADIF : carte Mercator, jour et heure, foEs en option, trajet agrandi avec le WWL, QSO dans un rayon de 150 km |
| [IONOSONDES](Ionosondes-fr) | foEs, foF2 et MUF(D) en direct depuis les ionosondes GIRO, graphique sur 24 heures, MUF de l'E sporadique avec les bandes qui s'ouvrent, comparaison avec les spots |
| [NUAGES Es DANS LE TEMPS](Es-Clouds-Over-Time-fr) | Nuages Es pas à pas avec la méthode de Chartier 2022 : foEs minimale et NmE par cellule, à partir des spots de la session, d'un log ADIF ou de spots CSV |
| [F.A.I.](FAI-fr) | Scatter trail des scatter points pour une paire de stations, et lieux d'iso-réflexion pour vérifier un point |
| [METEOR SCATTER](Meteor-Scatter-fr) | Le programme YA-MS complet (efficacité des essaims, radars, prévisions) |
| [AURORA](Aurora-fr) | Ovale auroral, Kp et vent solaire de la NOAA, scatter trail auroral et iso-réflexion, pointage d'antenne conseillé |
| [DATA COLLECTION](Data-Collection-fr) | Trois sessions telnet (DX cluster, RBN, DM4X avec PSKReporter), spots collectés, base CALL3 |
| [LOG ADIF](Log-ADIF-fr) | Carrés contactés et confirmés bande par bande à partir de 28 MHz, depuis votre ADIF ou depuis LoTW |
| [SOURCES, SYNTHÈSE DES CHOIX DE CALCUL, MANUEL D'UTILISATION, RAPPORT TECHNIQUE](Sources-and-Technical-Document-fr) | Sources, formules et choix de calcul, manuel d'utilisation détaillé, rapport technique : exportables vers Word |

## Pour commencer

1. [Installation](Installation-fr)
2. [Premier démarrage](Getting-Started-fr)
3. [Couleurs et langues](Colours-and-Languages-fr)
4. [Dossier des données](Data-Folder-fr)
5. [Questions fréquentes](FAQ-fr)

## Sources principales

- G. Cerrotta IC8FAX, C. Cerrotta IC8TEM, *IL F.A.I., quello strano fenomeno del dopo E-sporadico*, Capri, 2011.
- G. Cerrotta IC8FAX, [Field Aligned Irregularities](https://qsl.net/ic8fax/page4.html).
- F. Egano IK3XTV, tableau des distances de l'E sporadique ([qsl.net/ik3xtv](https://www.qsl.net/ik3xtv/)).
- C. Cerrotta IC8TEM, G. Sartori IV3GTH, *METEOR-SCATTER*, Radio Rivista 12/2026 (source de YA-MS).

La liste complète se trouve dans l'onglet SOURCES du programme.

## Remerciements

Pour le développement de l'E sporadique en 50 MHz : **Johan IW2DNI** et **Fabio IZ7NLJ**.

## Licence

E-LAYER ANALYZER est gratuit pour toute utilisation non commerciale (personnelle, radioamateur, études et recherche, y compris par des écoles, des associations et des organismes publics) selon la PolyForm Noncommercial License 1.0.0 (fichier [LICENSE.md](https://github.com/ic8tem/E-LAYER-ANALYZER/blob/main/LICENSE.md) ; seul le texte anglais fait foi). Toute utilisation commerciale est interdite sans l'autorisation de l'auteur. Il est distribué sans aucune garantie. Les versions jusqu'à la 0.7.0 restent sous GNU GPL-3.0. Les données des sources externes restent la propriété des organismes concernés, avec leurs propres conditions (par exemple les données GIRO : CC BY-NC-SA 4.0, usage non commercial uniquement).
