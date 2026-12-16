<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <strong>Français</strong> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Un outil open source pour nettoyer en toute sécurité <code>C:\Windows\Installer</code>, le dossier caché de Windows qui grignote silencieusement votre espace disque.</strong></p>

<p align="center"><em>Servez-vous-en tous les trente-six du mois. Gagnez peut-être un peu d'espace. Repartez, tout propre.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licence : Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Version GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-163k-brightgreen" alt="Total des téléchargements"></a>
</p>

- **Quoi :** `C:\Windows\Installer` est un dossier caché où Windows garde les programmes d'installation et les mises à jour des logiciels installés à partir d'un paquet `.msi`, comme Adobe Acrobat Reader, LibreOffice et les runtimes Visual C++ que d'autres logiciels apportent avec eux. Avec le temps, il accumule des fichiers dont plus rien sur le PC n'a besoin. Le Nettoyage de disque et l'Assistant Stockage, fournis avec Windows, n'y touchent pas, et les nettoyeurs tiers comme CCleaner et BleachBit non plus. InstallerClean se charge de cette seule tâche : il trouve ces fichiers, puis les supprime ou les déplace vers une sauvegarde.

- **Ça vaut quelques minutes :** Lancez-le, surtout si un outil d'analyse de l'espace disque comme [WinDirStat](https://github.com/windirstat/windirstat), WizTree ou TreeSize vous a montré que `C:\Windows\Installer` est volumineux, ou si vous avez simplement besoin de plus de place sur votre disque C:. Il analyse tout seul à l'ouverture, généralement en quelques secondes, et indique combien il peut libérer. Supprimer les fichiers se fait en un clic, puis un de plus pour confirmer. Essayez et voyez : la plupart des PC ont de l'espace à libérer, et vous n'avez pas besoin de savoir ce que sont ces fichiers.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-1-light.svg"><img src="docs/quotes/fr-1-light.svg" width="400" alt="Legally_Alienated, YouTube (traduit de l&#x27;anglais): Waouh, je viens de libérer près de 200Go d&#x27;espace disque - j&#x27;ai passé des heures à chercher où partait l&#x27;espace sur ma machine de presque 10 ans - maintenant je sais et je peux y remédier, merci beaucoup"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-2-light.svg"><img src="docs/quotes/fr-2-light.svg" width="400" alt="Un généreux donateur (traduit de l&#x27;anglais): Facile à installer et à utiliser, et les instructions sont claires. Bravo !"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-3-light.svg"><img src="docs/quotes/fr-3-light.svg" width="400" alt="Un généreux donateur (traduit de l&#x27;anglais): M&#x27;a fait gagner 12 Go en 1 minute. Respect."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-4-light.svg"><img src="docs/quotes/fr-4-light.svg" width="400" alt="BSRider, r/sysadmin (traduit de l&#x27;anglais): Je conseillerais d&#x27;utiliser InstallerClean [...] car il a une option CLI seule (ou portable si tu veux une interface graphique) que tu peux simplement scripter via une tâche planifiée [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-5-light.svg"><img src="docs/quotes/fr-5-light.svg" width="400" alt="leehelck4606, YouTube (traduit de l&#x27;anglais): j&#x27;ai récupéré 4 go avec ça. pas grand-chose, mais c'est toujours ça de pris."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/fr-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/fr-6-light.svg"><img src="docs/quotes/fr-6-light.svg" width="400" alt="Un généreux donateur (traduit de l&#x27;anglais): Merci pour l&#x27;appli ! Je vais pouvoir continuer à utiliser mon portable !"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-fr-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-fr-light.svg" />
    <img alt="Diagramme en barres du nombre de rapports qui ont libéré de l'espace et de la quantité libérée" src="docs/reports-fr-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Combien d'espace :** Le graphique ci-dessus montre les résultats des rapports facultatifs envoyés depuis l'application (merci à tous). Sur les <!-- reports-freedpct-start -->63 %<!-- reports-freedpct-end --> qui ont libéré de l'espace, l'espace médian récupéré est de <!-- reports-median-start -->1,4 Go<!-- reports-median-end -->. Ce sont des fichiers dont vous ignoriez sans doute l'existence et qui prennent de la place pour rien. <!-- reports-over5gb-start -->20,0 %<!-- reports-over5gb-end --> de *toutes* les machines ont récupéré 5 Go ou plus, et certaines en ont libéré des centaines de Go. Plus vous installez de logiciels basés sur MSI, plus vous aurez de fichiers inutiles.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Cliquez pour voir</kbd> à quoi ressemblerait le graphique si les rapports étaient le reflet exact de la totalité des 163 407 téléchargements</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-fr-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-fr-scaled-light.svg" />
      <img alt="Diagramme en barres du nombre de téléchargements qui auraient libéré de l'espace et de la quantité libérée, extrapolé à partir des rapports" src="docs/reports-fr-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Est-ce sûr :** Oui. Il ne place un fichier dans la liste que si les enregistrements de Windows Installer, lus de deux façons, montrent que rien de ce qui est installé sur le PC n'en a besoin, et il revérifie chaque fichier juste avant de le déplacer ou de le supprimer. Tout ce qu'il ne peut pas trancher, il le laisse de côté. [Comment ça marche](#comment-ça-marche) donne le détail. InstallerClean a été téléchargé plus de 150 000 fois, et plus de 6 000 PC ont envoyé le rapport détaillé facultatif sur le déroulement de leur première exécution. Parmi les [tickets](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) ouverts par les utilisateurs, aucun ne signale qu'il ait cassé quoi que ce soit ; là où il s'est trompé sur les fichiers, il s'est trompé du côté de la prudence, et cela a été corrigé. Si vous gérez des PC via WSUS ou un point d'installation partagé, [lisez d'abord ceci](#sysadmins).
- **Rien sur vous :** Open source (Apache 2.0). Pas de compte, pas de publicité, pas de pistage, rien qui tourne en arrière-plan, sauf si un déplacement ou une suppression est interrompu : une tâche de démarrage remet alors les fichiers en place. Il vérifie sur GitHub s'il existe une version plus récente quand vous le lancez, ce que vous pouvez désactiver, et à la fin de sa première exécution sur un PC, il envoie un rapport anonyme sur le déroulement de l'exécution (et, dans de rares cas, un rapport de suivi), sauf si vous décochez la case sur l'écran de résultat.
- **Comment l'obtenir :** [Téléchargez la dernière version](../../releases/latest). Lancez-la ; passez [l'avertissement que Windows peut afficher](#unknown-publisher) et [l'invite d'administrateur](#admin). Déplacez ou supprimez ce qu'il trouve. C'est tout.

[![Soutenez-moi sur Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Sommaire

- [Le dossier dont personne ne vous parle](#le-dossier-dont-personne-ne-vous-parle)
- [La recherche d'aide](#la-recherche-daide)
- [Ce que fait InstallerClean](#ce-que-fait-installerclean)
- [Captures d'écran](#captures-décran)
- [Comment ça marche](#comment-ça-marche)
- [Téléchargement](#téléchargement)
  - [Vérifier le téléchargement lui-même](#vérifier-le-téléchargement-lui-même)
- [FAQ](#faq)
- [Ligne de commande](#ligne-de-commande)
  - [Si vous gérez des PC via WSUS ou un point d'installation partagé](#sysadmins)
- [Accessibilité](#accessibilité)
- [Politique de signature de code](#politique-de-signature-de-code)
- [Confidentialité](#confidentialité)
- [Ce qu'il ne fait pas](#ce-quil-ne-fait-pas)
- [Les autres outils](#les-autres-outils)
- [Si un fichier vient à manquer dans C:\Windows\Installer](#recovery)
- [Prérequis](#prérequis)
- [Compilation depuis les sources](#compilation-depuis-les-sources)
- [Contribuer](#contribuer)
- [Soutenir le projet](#soutenir-le-projet)
- [Historique des étoiles](#historique-des-étoiles)
- [Licence](#licence)

---

## Le dossier dont personne ne vous parle

Sur tout PC Windows se trouve un dossier caché nommé `C:\Windows\Installer`. Chaque fois que vous installez un logiciel qui utilise le système Windows Installer, ou que vous appliquez un correctif à Microsoft Office, Adobe Acrobat, Visual Studio ou toute autre application basée sur `.msi`, une copie de ce programme d'installation ou de ce fichier de correctif `.msp` atterrit dans ce dossier, et y reste.

Quand un correctif plus récent en remplace un ancien, les deux restent. Les programmes d'installation des logiciels que vous avez désinstallés il y a longtemps restent eux aussi. DISM concerne un tout autre dossier. Au fil du temps, le dossier grossit : 1 Go, 5 Go, 20 Go, 50 Go. Sur les machines qui font un usage intensif de logiciels MSI (Acrobat est un coupable récurrent), il peut [dépasser les 100 Go](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Ce ne sont pas des fichiers temporaires qui se reconstituent tout seuls. C'est du véritable poids mort : de vieux programmes d'installation de logiciels disparus, et des correctifs remplacés plusieurs fois. Une fois partis, ils ne reviennent pas.

InstallerClean repère les fichiers inutiles et les retire sans risque.

## La recherche d'aide

Si vous avez déjà cherché de l'aide pour ce dossier, vous savez sans doute comment ça se passe. Une personne ayant 180 Go dans `C:\Windows\Installer` demande comment le nettoyer. On lui [répond de lancer le Nettoyage de disque](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Elle essaie. Ça libère 600 Mo, dont rien ne vient de ce dossier (parce que le Nettoyage de disque ne touche pas à `C:\Windows\Installer`). Et le fil de discussion retombe dans le silence.

> *« Tous les fils que j'ai trouvés ont tendance à recommander les mêmes choses, qui ne résolvent pas le problème, avant de s'éteindre. »*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (traduit de l'anglais)

Ou bien on lui dit de ne surtout pas y toucher. Dans un fil, une personne dont le dossier Installer pesait 60 Go s'est vu répondre [« n'y touche pas »](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/). Quand elle a demandé ce qu'elle devait faire à la place, la réponse a été : *« Je viens de te le dire. »*

Le conseil habituel confond deux choses différentes. Supprimer des fichiers au hasard vous empêche de mettre à jour ou de désinstaller les programmes auxquels ces fichiers appartenaient. Ne retirer que les fichiers que rien sur la machine ne revendique, ou que Windows enregistre comme remplacés, n'a pas cet effet. InstallerClean, lui, fait la seconde.

## Ce que fait InstallerClean

1. **Analyse** `C:\Windows\Installer` à la recherche de fichiers `.msi` et `.msp`
2. **Interroge** Windows Installer sur ce qui est encore nécessaire, et lit en plus les mêmes enregistrements dans le registre
3. **Laisse de côté** tout fichier dont un programme a encore besoin, et tout ce que les deux lectures ne parviennent pas à trancher entre elles
4. **Vous dit combien vous pouvez libérer**, et combien il laisse de côté, avec des fenêtres de détail facultatives qui listent chaque fichier
5. **Retire les fichiers inutiles** : déplacez-les vers un dossier de sauvegarde de votre choix, ou supprimez-les définitivement

## Captures d'écran

<p>
  <img src="docs/screenshots/fr/01-initial-scan.webp" alt="Écran de démarrage avec le logo InstallerClean à la fin de l'analyse" width="900"><br>
  <em>Analyse initiale.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/02-main-window.webp" alt="Fenêtre principale affichant 109 fichiers inutiles à nettoyer (5,56 Go) et 34 fichiers laissés de côté (785,8 Mo), avec un champ Dossier de sauvegarde et les boutons Supprimer définitivement et Déplacer" width="900"><br>
  <em>Résultats : ce qui peut être retiré, ce qui a été laissé de côté.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/03-details-safe-to-delete.webp" alt="Fenêtre des fichiers inutiles listant les fichiers retirables triés par taille, avec le motif pour lequel chacun l'est et les détails du fichier sélectionné" width="900"><br>
  <em>Détails des fichiers qui peuvent partir : le motif pour lequel chacun n'est plus nécessaire, et ce que le fichier dit de lui-même.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/04-details-left-alone.webp" alt="Fenêtre des fichiers laissés de côté listant les programmes installés, avec les détails que le paquet sélectionné porte sur lui-même" width="900"><br>
  <em>Détails des fichiers laissés de côté : le programme auquel Windows dit que chacun appartient, et ce que le fichier dit de lui-même.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/05-move-dialog.webp" alt="Confirmation de déplacement demandant de déplacer 109 fichiers (5,56 Go) vers le dossier de sauvegarde choisi" width="900"><br>
  <em>Une confirmation avant l'une ou l'autre action. Déplacer sauvegarde les fichiers dans un dossier de votre choix. Ou supprimez-les définitivement.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/06-moving.webp" alt="Superposition de progression pendant le déplacement : 70 sur 109 fichiers (61 %), le fichier en cours de déplacement et un bouton Annuler" width="900"><br>
  <em>Le déplacement en cours. Vers le même disque, il est instantané. Vers un autre disque, plus il y a de Go, plus il est long.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/07-success-done.webp" alt="Superposition de réussite indiquant 5,56 Go libérés, avec 109 fichiers déplacés vers le dossier de sauvegarde et un rappel de supprimer ce dossier une fois que tout va bien" width="900"><br>
  <em>Terminé. Espace récupéré. Fichiers sauvegardés jusqu'à ce que vous soyez convaincu que tout va bien. Supprimez ensuite le dossier de sauvegarde.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/fr/08-scanned-again-all-clean.webp" alt="Superposition « tout est propre » après une nouvelle analyse : plus rien à nettoyer dans C:\Windows\Installer" width="900"><br>
  <em>Après une nouvelle analyse. Plus rien à nettoyer.</em>
  <br><br>
</p>

## Comment ça marche

Quand Windows Installer installe un programme, il garde une copie du programme d'installation (un fichier `.msi`) dans `C:\Windows\Installer` et, quand il applique une mise à jour (un correctif `.msp`), il en garde aussi une copie. Il s'appuie sur ces copies chaque fois que le programme est réparé, mis à jour ou désinstallé par la suite, et c'est pourquoi elles restent là longtemps après la fin de l'installation. Les copies dont plus rien n'a besoin restent elles aussi, par exemple celles de programmes désinstallés depuis et de vieilles mises à jour qu'une plus récente a remplacées.

InstallerClean place un fichier dans la liste de ceux que vous pouvez supprimer sans risque pour l'une des deux raisons suivantes :

- **Orphelin :** rien sur le PC ne le revendique. Aucun programme installé et aucune mise à jour enregistrée ne le nomme.
- **Remplacé :** Windows a enregistré qu'une mise à jour plus récente l'a remplacé, et aucun programme présent ne pourrait revenir à lui. Windows garde un tel fichier jusqu'à ce que tous les programmes auxquels il appartient aient été désinstallés, ou que la mise à jour ait été retirée de chacun d'eux : un PC qui a Adobe Acrobat depuis un moment peut donc en conserver plusieurs.

InstallerClean connaît les programmes dont Windows Installer a un enregistrement sur le PC au moment de l'analyse, et tout ce qui suit les concerne.

### Décider quels fichiers ne servent plus à rien

**Il interroge Windows Installer, et lit les mêmes enregistrements d'une seconde manière.** Il demande à Windows Installer, par son API dans `msi.dll`, la liste de tous les programmes installés sur le PC, dans tous les comptes, et de toutes les mises à jour enregistrées pour chacun, avec le fichier en cache que chacun nomme. Windows les transmet un par un jusqu'à annoncer qu'il n'y en a plus, et une liste qui s'arrête trop tôt ressemble exactement à une liste arrivée au bout. InstallerClean lit donc aussi les mêmes enregistrements directement dans le registre, pour tous les comptes, où une clé livre toute sa liste d'un coup, et interroge Windows sur tout programme que le registre nomme et que la première lecture a manqué. La seconde lecture ne peut qu'ajouter à ce qui reste nécessaire.

**Il rattache chaque enregistrement au fichier lui-même, pas à l'orthographe de son nom.** Un enregistrement nomme son fichier en cache par un chemin, et le même fichier peut être atteint par plusieurs chemins (un nom court, un lien, un autre accès au même dossier). InstallerClean demande à Windows de quel fichier du disque il s'agit réellement pour chaque chemin, et compare des fichiers, pas des noms. Si Windows refuse d'identifier le fichier d'un enregistrement, ou de dire où pointe un chemin enregistré, aucun fichier trouvé en listant le dossier n'est placé dans la liste cette fois-là, parce que n'importe lequel pourrait être celui que cet enregistrement désignait.

**Il pose aussi la question par l'autre bout.** Un fichier Orphelin se décide par une absence, et si InstallerClean ne parvenait pas à trouver un enregistrement, cela se présenterait exactement de la même façon. Avant de lister un programme d'installation non revendiqué, il ouvre donc le fichier, lit pour quel programme il est fait, et demande à Windows si ce programme est installé. S'il l'est, le fichier reste, sauf si l'on peut montrer que chaque installation de ce programme utilise un autre fichier. Il compare aussi le fichier aux emplacements d'où chaque programme a été installé, puisqu'un programme peut y retourner. Pour un fichier de mise à jour non revendiqué, il demande de quelle mise à jour il s'agit, et le fichier reste tant que Windows a encore cette mise à jour enregistrée, sauf si la copie en cache de la mise à jour enregistrée est un autre fichier, bien présent. Un fichier qu'il ne peut pas ouvrir, identifier ou comparer reste. Un lecteur réseau ou un partage qui ne répond pas à temps est abandonné pour cette analyse : tous les fichiers qui en dépendaient restent, et InstallerClean nomme le lecteur ou le partage pour que vous puissiez relancer l'analyse une fois qu'il répond.

**Une mise à jour remplacée n'est listée que si aucun programme ne pourrait y revenir.** Une mise à jour peut être enregistrée pour plusieurs programmes et n'être remplacée que sous l'un d'eux. Un fichier Remplacé n'est donc listé que si :

- Windows enregistre que la mise à jour ne peut pas être désinstallée ;
- chaque programme du PC a été interrogé pour savoir s'il détient la mise à jour, et aucun ne l'a encore appliquée ;
- les programmes que le fichier de mise à jour nomme lui-même ont aussi été interrogés ;
- aucun des programmes qui détiennent la mise à jour, ou qu'elle nomme, ne détient une mise à jour que Windows déclare désinstallable, parce qu'en annuler une peut aller rechercher l'ancien fichier ;
- aucun programme installé auquel la mise à jour pourrait encore s'appliquer n'en est dépourvu.

Si l'un de ces points ne peut pas être établi, le fichier reste et, si l'analyse n'a pu trancher du tout pour un programme ou un enregistrement, aucun fichier Remplacé n'est listé cette fois-là.

**S'il ne peut pas lire assez, il ne liste rien.** Une liste de programmes ou de mises à jour illisible, que Windows refuse ou qui n'en finit pas arrête l'analyse, après une nouvelle tentative. Il en va de même d'un dossier qui ne peut pas être listé en entier, et d'enregistrements qui ne pointent pas du tout vers les fichiers du dossier. InstallerClean en donne la raison, et ne liste rien.

**Il laisse de côté tout ce qui peut être en train de changer.** Il liste le dossier avant de lire les enregistrements : un fichier ajouté après cela n'est donc pas candidat. Si Windows Installer est occupé au début de l'analyse (avec Windows Update, ou un programme en cours d'installation ou de suppression), si une installation n'est pas terminée, ou si une modification du dossier attend un redémarrage, il laisse de côté tous les fichiers non revendiqués cette fois-là et vous invite à relancer l'analyse. Un fichier non revendiqué qui a changé après le début de l'analyse reste lui aussi, jugé d'après ses dates et d'après le journal des modifications NTFS, qui repère aussi un fichier copié avec d'anciennes dates. Si l'horloge du PC est revenue en arrière pendant l'analyse, seuls les fichiers non revendiqués que le journal des modifications montre inchangés sont listés.

**Il ne touche qu'aux fichiers `.msi` et `.msp` situés directement dans `C:\Windows\Installer`.** Il n'entre pas dans les sous-dossiers, et laisse de côté tout fichier qui est un lien, ou que Windows résout vers un endroit hors du dossier.

<details>
<summary>Les appels Windows Installer utilisés ici</summary>

- `MsiEnumProductsEx` pour lister chaque programme installé, et à nouveau avec un seul code produit pour demander si un programme donné est installé
- `MsiEnumPatchesEx` pour lister les mises à jour enregistrées, aussi bien par programme que pour le PC entier
- `MsiGetProductInfoEx` pour lire le nom d'un programme, le fichier en cache qu'il nomme, et s'il s'agit de l'une de plusieurs installations du même programme
- `MsiGetPatchInfoEx` pour lire l'état d'une mise à jour, si Windows peut la désinstaller, et le fichier en cache qu'elle nomme
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` et `MsiSourceListGetInfo` pour lire d'où chaque programme a été installé
- `MsiDeterminePatchSequence` pour demander si une mise à jour remplacée s'appliquerait encore à un programme qui ne l'a pas
- `MsiGetSummaryInformation` et `MsiSummaryInfoGetProperty` pour lire dans un fichier de mise à jour les programmes auxquels elle peut s'appliquer
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` et `MsiRecordGetString` pour lire dans un fichier d'installation le programme auquel il est destiné

</details>

### Quand vous cliquez sur Déplacer ou Supprimer définitivement

**Il revérifie d'abord.** Rien ne se passe avant que vous confirmiez. InstallerClean attend alors que Windows Installer ne soit plus occupé, puis reprend toute la décision pour chaque fichier listé, en relisant les enregistrements, tout en surveillant les enregistrements de Windows Installer dans le registre. S'ils changent pendant la vérification, il revérifie. Un fichier que la seconde vérification ne confirme pas est laissé de côté, et l'écran de fin dit combien. La fenêtre attend Windows Installer aussi longtemps qu'il le faut, avec Annuler à disposition ; la ligne de commande attend jusqu'à 30 minutes ([Avant de l'intégrer à un script](#avant-de-lintégrer-à-un-script)).

**Ensuite, il traite un fichier à la fois.** Pour chaque fichier, il :

1. ouvre le fichier de façon que rien d'autre ne puisse l'ouvrir, et vérifie que c'est toujours le fichier que la vérification a lu ;
2. le retire de son emplacement pour le placer dans le dossier temporaire d'InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, et regarde de nouveau les enregistrements et Windows Installer. Windows Installer note qu'il va utiliser un fichier avant de le chercher : un fichier sorti de son emplacement alors que les enregistrements restent les mêmes n'a donc pas été sollicité ;
3. le supprime, ou le déplace ensuite vers votre dossier de sauvegarde.

Si quoi que ce soit a changé ou tourne mal en chemin, le fichier retourne aussitôt là où il était, et InstallerClean revérifie avant de continuer. Un seul fichier est hors de son emplacement à la fois, et seulement entre les étapes 2 et 3. InstallerClean ne prend pas le verrou propre à Windows Installer pendant qu'il travaille : une installation qui démarre entre-temps n'est donc pas retardée. InstallerClean la voit à son contrôle suivant, remet en place tout fichier qu'il a sorti, et attend.

**Il maintient le PC éveillé pendant un déplacement ou une suppression.** Il demande à Windows de ne pas laisser le PC se mettre en veille de lui-même, et retire cette demande à la fin de l'opération. L'écran peut toujours s'éteindre, et fermer le capot ou choisir Mettre en veille met toujours le PC en veille.

**Déplacer est une sauvegarde que vous pouvez remettre en place.** Avant de commencer, InstallerClean vérifie le dossier de sauvegarde : un chemin complet, pas dans `C:\Windows\Installer` ni dans un dossier système de Windows, un endroit où il peut écrire un fichier et le relire, avec la place nécessaire pour les fichiers s'ils vont sur un autre disque. Sur le même disque, un déplacement n'est qu'un renommage : la place n'est donc rendue qu'une fois la sauvegarde supprimée. Vers un autre disque, il copie chaque fichier, vérifie que la copie est complète et sur le disque, et seulement alors retire l'original. Si le dossier de sauvegarde contient déjà un fichier du même nom, il ne remplace rien : il laisse les deux où ils sont et nomme ce fichier, de sorte que chaque fichier déplacé puisse retourner sous son propre nom. Si une installation, une mise à jour ou une réparation ultérieure venait à avoir besoin de l'un d'eux, vous remettriez les fichiers dans `C:\Windows\Installer`.

### Si un déplacement ou une suppression est interrompu

Si le courant est coupé, que l'application est fermée ou que Windows refuse de remettre un fichier en place, un fichier peut rester dans le dossier temporaire d'InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Windows Installer ne peut pas utiliser un fichier qui s'y trouve et peut encore en avoir besoin : ne le supprimez donc pas. InstallerClean le remet en place :

- à l'analyse suivante, avant de lister quoi que ce soit ;
- au prochain démarrage ou à la prochaine ouverture de session, par une tâche planifiée que chaque déplacement ou suppression crée quand c'est possible, que vous rouvriez InstallerClean ou non. La tâche disparaît dès qu'il n'y a plus rien à remettre en place, ou au bout de 30 jours ;
- quand InstallerClean est désinstallé.

Remettre un fichier en place ne remplace rien. Si l'un d'eux ne peut pas retourner, InstallerClean dit de quel fichier il s'agit, pourquoi il est là et comment le remettre vous-même.

## Téléchargement

Trois variantes, choisissez-en une :

- **Portable** (`InstallerClean-portable.exe`) : un seul fichier. Pas d'installation, pas de désinstallation : double-cliquez dessus et il se lance. Gardez le fichier quelque part pour la prochaine fois, ou supprimez-le quand vous avez terminé.
- **Setup** (`InstallerClean-3.9.0-setup.exe`) : un programme d'installation Windows classique. Ajoute une entrée au menu Démarrer et un programme de désinstallation. Bien rangé dans les Programmes, facile à retrouver dans six mois, ou à lancer plus souvent que cela si vous installez et désinstallez beaucoup de logiciels.
- **CLI** (`installerclean-cli.exe`) : la version en ligne de commande seule, un seul fichier. Pas d'installation, pas de désinstallation. Déposez-le sur un poste client, lancez une analyse ou un nettoyage, supprimez-le. Conçu pour le scripting, les tâches planifiées et le déploiement de masse, quand vous voulez les opérations sans application de bureau sur le poste client. Voir [Ligne de commande](#ligne-de-commande) pour les arguments et les codes de sortie.

Le nom de fichier du programme d'installation comporte son numéro de version, si bien qu'une copie téléchargée dit ce qu'elle est. L'outil en ligne de commande garde son nom simple `installerclean-cli.exe`, pour que les tâches planifiées et les scripts qui pointent vers lui continuent de fonctionner d'une mise à jour à l'autre.

Téléchargez depuis la [page des versions](../../releases/latest), puis lancez le fichier. Il n'est pas signé, donc Windows affiche un avertissement « Éditeur inconnu » ; la [FAQ](#unknown-publisher) explique ce que vous verrez et pourquoi c'est sans danger.

L'application analyse automatiquement au démarrage. Examinez les résultats, puis cliquez sur **Déplacer** ou **Supprimer définitivement**.

Ou installez via [winget](https://learn.microsoft.com/windows/package-manager/winget/) :

```
winget install NoFaff.InstallerClean
```

Ou installez via [Scoop](https://scoop.sh) :

```
scoop install installerclean
```

Ou installez via [Chocolatey](https://community.chocolatey.org/packages/installerclean) :

```
choco install installerclean
```

### Vérifier le téléchargement lui-même

InstallerClean n'est pas signé. Voici ce que vous pouvez vérifier avant de le lancer :

- L'empreinte SHA-256 de chaque téléchargement figure sur la page de sa version.
- VirusTotal : chaque build est analysé avant d'être publié, et la page de la version porte le résultat complet, moteur par moteur, pour chaque téléchargement.
- Le code source est ici, sur [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Les services d'analyse, de requête, de déplacement, de suppression, de réglages et de redémarrage en attente sont couverts par une suite de tests automatisés qui s'exécute sous Windows à chaque push sur `main` et à chaque pull request, et le badge CI en haut de cette page en donne le résultat.
- Les builds de publication sont déterministes : les mêmes sources, le même SDK et les mêmes options de publication produisent les mêmes octets, et une version ne peut être taguée que si chacune des entrées du build correspond aux sources à ce tag. Vous pouvez donc basculer sur le tag, compiler vous-même et comparer les empreintes à celles publiées. Les notes de chaque version portent ce qu'il faut pour cela : la version du SDK avec laquelle elle a été compilée, et les options de publication de tout téléchargement qui n'a pas été compilé avec les valeurs par défaut. Le setup est compilé par Inno Setup et non par le SDK, si bien que reproduire son empreinte demande en plus la même version d'Inno Setup et une compilation par `scripts/compile-setup.ps1`, qui donne à chaque fichier qu'il contient la date et l'heure du commit.
- <!-- downloads-start -->163 000+<!-- downloads-end --> téléchargements sur GitHub, MajorGeeks et Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) teste chaque soumission dans une machine virtuelle et ne la référence que si elle passe son contrôle.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Certifié 100 % propre par MajorGeeks" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) l'a testé et l'a certifié exempt de logiciels espions, de publiciels et de virus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Récompense Softpedia 100 % gratuit, certifié sans logiciel espion, sans publiciel et sans virus" width="190"></a>

## FAQ

<a id="admin"></a>

**Pourquoi demande-t-il les droits d'administrateur ?** Deux raisons. Tout le monde peut lire `C:\Windows\Installer`, mais seul un administrateur peut le modifier : y déplacer ou y supprimer des fichiers, et y créer le dossier temporaire d'InstallerClean, demandent des droits d'administrateur. Et un administrateur peut interroger Windows sur les programmes installés sous n'importe quel compte de la machine, là où un non-administrateur ne le peut pas : sans ces droits, Windows dirait qu'un programme n'est pas installé alors qu'il l'est, à l'intérieur même de la vérification qui décide si un fichier est encore nécessaire.

<a id="unknown-publisher"></a>

**Pourquoi Windows affiche-t-il « Éditeur inconnu » ?** InstallerClean n'est pas signé numériquement, et Windows marque les fichiers téléchargés depuis Internet ; au premier lancement, SmartScreen affiche donc généralement « Windows a protégé votre ordinateur », avec l'éditeur indiqué comme inconnu. Un certificat de signature payant coûte de l'argent chaque année et je préfère garder l'application gratuite plutôt que d'en payer un, alors j'ai déposé une demande auprès de la SignPath Foundation, qui signe gratuitement les logiciels open source, et InstallerClean a été accepté (voir [Politique de signature de code](#politique-de-signature-de-code)). Le certificat n'a pas encore été délivré : pour l'instant, cliquez donc sur **Informations complémentaires**, puis sur **Exécuter quand même**. C'est sans danger : le code source est public, et chaque version est accompagnée de liens VirusTotal et d'empreintes SHA-256 que vous pouvez vérifier au préalable.

**Fonctionne-t-il sous Windows 7 ou 8 ?** Non. Il lui faut Windows 10 version 1607 ou ultérieure, ou Windows 11. Le programme d'installation refuse de s'installer sur plus ancien, et la version portable et la ligne de commande le disent et s'arrêtent.

## Ligne de commande

`installerclean-cli.exe` est la version en ligne de commande : la même analyse, le même déplacement et la même suppression, sans fenêtre. Il attend d'avoir terminé avant de rendre la main, de sorte qu'un script ou une tâche planifiée peut l'attendre.

### Options

| Option | Ce qu'elle fait | Accepte aussi |
|---|---|---|
| `/s` | Analyse seule. Liste ce qu'il retirerait, avec le nom, la taille et le motif de chacun. Ne change rien. | |
| `/d` | Analyse, revérifie, puis supprime définitivement les fichiers inutiles. | |
| `/m` | Analyse, revérifie, puis les déplace vers le dossier enregistré dans l'interface graphique. | |
| `/m CHEMIN` | Analyse, revérifie, puis les déplace vers `CHEMIN`, un chemin complet situé hors de `C:\Windows\Installer` et des dossiers système de Windows. Mettez-le entre guillemets s'il contient une espace. | |
| `--help` | Affiche l'aide et se termine avec le code `0`. | `/?`, `-h` |
| `--version` | Affiche la version et se termine avec le code `0`. | `-v` |
| `--notices` | Affiche les avis et les licences des éléments de tiers inclus dans InstallerClean, et se termine avec le code `0`. | |

Les options ne tiennent pas compte de la casse : `/S` et `/D` fonctionnent aussi bien que `/s` et `/d`. Une seule de ces options par exécution : elles ne se combinent pas, et `/s` et `/d` ne prennent aucun chemin après elles. `/noupdate` peut être ajouté à n'importe laquelle, avant ou après elle ([Avant de l'intégrer à un script](#avant-de-lintégrer-à-un-script)).

Chaque exécution qui analyse, `/s` compris, remet d'abord en place tout fichier d'installation qu'un déplacement ou une suppression interrompu a laissé dans le dossier temporaire d'InstallerClean, là où Windows le permet, et le dit. `/d` et `/m` revérifient ensuite chaque fichier avant d'agir, comme le fait la fenêtre ([Comment ça marche](#comment-ça-marche)).

Lancé sans argument, il affiche l'aide et se termine avec le code `1` : une tâche planifiée qui perd son option échoue ainsi de façon visible, au lieu de ne rien faire en silence. Une option qu'il ne reconnaît pas affiche une ligne d'erreur, puis l'aide, et se termine elle aussi avec le code `1`. Un chemin de déplacement contenant une espace et laissé sans guillemets est refusé de la même façon, plutôt que tronqué en silence, et le message vous dit de le mettre entre guillemets.

### Codes de sortie

Ce sont les codes que l'outil documente lui-même dans `--help` :

| Code | Signification |
|---|---|
| `0` | Succès. L'exécution a fait ce qui lui était demandé, et rien n'a échoué. |
| `1` | Rien de traité. L'exécution a échoué, ou a été refusée. |
| `2` | Partiel. Une partie traitée, l'autre non, y compris après un Ctrl+C en cours de route, ou après que Windows Installer est resté occupé pendant 30 minutes une fois certains fichiers traités. |
| `75` | Transitoire. Quelque chose qui se règle tout seul a bloqué l'exécution avant que quoi que ce soit soit traité : la fenêtre ou une autre exécution d'InstallerClean qui détient le verrou, Windows Installer resté occupé pendant 30 minutes, ses enregistrements qui changent à chaque vérification, ou une modification du dossier qui attend un redémarrage. Le message affiché dit laquelle. |
| `130` | Annulé par Ctrl+C avant que quoi que ce soit ait été traité. |

Le code `1` couvre un refus autant qu'un échec, et un refus n'est pas un défaut : une destination simplement pleine, ou une valeur de registre que l'application n'a pas pu lire avant de toucher à quoi que ce soit, aboutissent toutes deux ici. Le code `0` veut dire que rien n'a échoué, pas qu'il ne reste rien : `--help`, `--version` et une analyse seule se terminent tous avec `0`, que l'analyse ait trouvé soixante-huit fichiers ou aucun, et un fichier que la vérification avant d'agir ne confirme plus est laissé de côté et signalé, sans compter comme un échec.

### Le journal des événements

Chaque analyse, suppression ou déplacement écrit une entrée de résultat dans le journal des applications, et peut y ajouter un ou plusieurs avis. L'ID d'événement est un contrat machine stable : un RMM peut donc filtrer sur le numéro sans analyser le moindre texte :

| ID | Signification |
|---|---|
| `1000` | Succès |
| `1002` | Partiel |
| `2000` | Ignoré, transitoire |
| `4000` | Échec franc |
| `3000` | Avis : l'analyse n'a pas pu rendre compte de chaque produit installé |
| `3001` | Avis : des fichiers que Windows attend manquent dans le dossier |
| `3002` | Avis : des fichiers dont InstallerClean n'a pas pu être certain ont été laissés de côté |
| `3003` | Avis : des fichiers remplacés dont InstallerClean n'a pas pu être certain ont été laissés de côté |
| `3004` | Avis : l'analyse, ou une vérification faite avant ou pendant un déplacement ou une suppression, a cessé d'attendre un lecteur ou un partage et a laissé de côté les fichiers qu'il lui restait à vérifier à travers lui |
| `3005` | Avis : l'outil en ligne de commande a trouvé une version plus récente et exécute la commande avec elle |
| `3006` | Avis : l'outil en ligne de commande n'a pas pu se mettre à jour vers une version plus récente, et pourquoi |
| `3007` | Avis : une version plus récente d'InstallerClean n'a pas été installée à la place de la copie en cours de mise à jour |
| `3008` | Avis : des fichiers qu'un déplacement ou une suppression antérieur avait laissés dans le dossier temporaire d'InstallerClean ont été remis dans le dossier Installer |
| `3009` | Avis : des fichiers qu'un déplacement ou une suppression antérieur avait laissés dans le dossier temporaire d'InstallerClean n'ont pas pu encore être remis en place |
| `3010` | Avis : InstallerClean n'a pas enregistré ses réglages, son rapport ni son journal de plantage, parce que son dossier, ou le dossier NoFaff qui le contient, est une jonction ou un lien symbolique |

La plage `3000` est un avis et non un résultat, et ne compte pas comme résultat d'exécution, à une exception près : une exécution annulée après l'échec de sa mise à jour écrit son `3006` comme seule entrée. La fenêtre de l'application et la tâche planifiée qui remet les fichiers en place écrivent aussi `3008` et `3009`, la fenêtre peut écrire `3010` comme le fait la ligne de commande, et quand une mise à jour lancée par l'une ou l'autre démarre la version plus récente, celle-ci écrit `3007`. Le type d'entrée est Information quand rien n'a mal tourné dans l'exécution, et Avertissement dans le cas contraire, `4000` compris : rien n'est écrit au niveau Erreur. **Le journal des événements est toujours en anglais**, quelle que soit la langue d'affichage de la machine, pour qu'une recherche sur une expression connue ait une cible stable. La partie traduite, c'est la console : elle suit la langue de la machine, et écrit les tailles et les dates selon sa région.

### Exemples

Auditer dans un fichier, sans rien changer :

```
installerclean-cli /s > audit.txt
```

Déplacement mensuel vers `D:\InstallerBackup`, avec la CLI déposée dans `C:\Tools` :

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

La tâche bloque jusqu'à la fin de l'exécution et enregistre le code de sortie comme Résultat de la dernière exécution : un RMM peut donc se fonder sur les codes ci-dessus.

Depuis PowerShell :

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Terminé, rien n''a échoué' }
    2       { 'Partiel, vérifiez la sortie' }
    75      { 'Bloqué, réessayez plus tard' }
    default { "Échec ($LASTEXITCODE)" }
}
```

### Avant de l'intégrer à un script

- **Anciennes mises à jour transmises à de nouvelles installations.** Si vos PC reçoivent leurs mises à jour par WSUS ou un point d'installation partagé, lisez d'abord [cette note](#sysadmins).
- **Il lui faut des droits élevés.** Pour tout, `/s` compris. Depuis une invite non élevée, Windows refuse de le démarrer et renvoie `740` à votre shell.
- **Le dossier enregistré dans l'interface graphique est propre à l'utilisateur.** Une tâche qui s'exécute sous SYSTEM ou sous un compte de service ne voit pas ce dossier : ces exécutions doivent donc passer `/m CHEMIN`.
- **SYSTEM accède au réseau sous le compte de la machine** : une destination `\\serveur\partage` demande donc des droits accordés à ce compte.
- **Il se met à jour tout seul.** Avant d'analyser, il vérifie sur GitHub s'il existe une version plus récente et, s'il y en a une, la télécharge et lance la commande avec elle. Quand personne n'est devant une console pour répondre (une tâche planifiée, ou une sortie redirigée), il se met à jour sans demander. Ajoutez `/noupdate` pour garder la version que vous avez, ou désactivez les vérifications de mise à jour automatiques dans À propos pour le compte sous lequel la tâche s'exécute.
- **`/d` et `/m` attendent Windows Installer.** S'il est occupé (une installation en cours ou non terminée, ou son service encore actif après l'une d'elles), ils attendent, avant le premier fichier et de nouveau chaque fois qu'il devient occupé pendant l'exécution. S'il reste occupé 30 minutes sans interruption, l'exécution s'arrête : `75` si aucun fichier n'a encore été tenté, `1` si un fichier a échoué et qu'aucun n'a été traité, `2` si certains fichiers l'ont été. Une modification du dossier qui attend un redémarrage n'est pas attendue : l'exécution se termine aussitôt avec `75`. Donnez à une tâche planifiée ou à un travail RMM une limite de temps bien supérieure à 30 minutes.
- **`/s` s'exécute à côté de l'application de bureau.** Il ne prend pas le verrou à l'échelle de la machine : vous pouvez donc analyser pendant que l'application est ouverte. Si une autre exécution d'InstallerClean est en train de remettre des fichiers en place à ce moment-là, `/s` l'attend jusqu'à une minute, puis analyse quand même. `/d` et `/m` prennent le verrou et se terminent aussitôt avec `75` si la fenêtre de l'application est ouverte, ou si une autre exécution d'InstallerClean ou le programme de désinstallation le détient.
- **Tout va sur stdout**, erreurs comprises, une fois qu'il a démarré. Fondez-vous sur le code de sortie plutôt que sur l'analyse du texte. Les refus sur un PC où il ne peut pas s'exécuter (Windows 10 antérieur à la version 1607, ou absence de .NET Framework 4.8), et celui d'un fichier de configuration déposé à côté de lui, vont sur stderr et se terminent avec `1`.
- **Le déplacement refuse plutôt que de renommer.** Si la destination contient déjà un fichier de ce nom, ce fichier est laissé dans le cache et nommé dans la sortie, et le reste du lot est tout de même déplacé. Une exécution où tous les fichiers entrent en collision ne traite rien et se termine avec `1`.
- **Rien ne vide le dossier de sauvegarde.** `/m` ne fait qu'ajouter. C'est à vous de le vider.
- **`taskkill /pid` n'est pas une annulation propre.** L'exécution suivante récupère le verrou d'instance unique. Une exécution tuée alors qu'un fichier est dans le dossier temporaire d'InstallerClean l'y laisse jusqu'à ce que l'analyse suivante ou le prochain démarrage le remette en place.
- **La première exécution enregistre une source de journal d'événements**, sous `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Laissez-la en place : l'Observateur d'événements lit la description d'une entrée à travers sa source, et la retirer transformerait chaque entrée déjà écrite par l'outil en erreur de source inconnue.

### Pourquoi `installerclean-cli` et pas `installerclean.exe`

`InstallerClean.exe` est l'interface graphique, et elle ignore les arguments de ligne de commande. `installerclean-cli.exe` est un véritable processus console : il bloque donc l'invite jusqu'à sa fin, et vous pouvez rediriger sa sortie ou la passer dans un tube, comme pour n'importe quel autre exécutable console. Le programme d'installation installe les deux. Le téléchargement portable ne contient que l'interface graphique ; téléchargez `installerclean-cli.exe` seul depuis la [page des versions](../../releases/latest) si vous voulez la ligne de commande sans la fenêtre.

<a id="sysadmins"></a>
### Si vous gérez des PC via WSUS ou un point d'installation partagé

*Si vos PC ne reçoivent leurs mises à jour que de Windows Update ou des outils de mise à jour propres aux programmes, cela ne vous concerne pas : ils donnent à un programme la mise à jour la plus récente, et la plus récente fonctionne.*

**Ce qui pourrait arriver.** InstallerClean vérifie les programmes présents sur le PC au moment de l'analyse. Un programme installé ou réinstallé après cela, s'il reçoit alors une ancienne mise à jour qu'une plus récente avait remplacée, pourrait ne pas s'installer, parce que la copie que Windows gardait de cette ancienne mise à jour a disparu. Seuls les fichiers listés comme Remplacé sont concernés. Cela n'a été reproduit qu'avec des programmes de test conçus pour cela, et personne ne l'a signalé.

**Si cela vous concerne.** C'est le cas si les nouvelles installations sur vos PC reçoivent leurs mises à jour d'un endroit qui conserve encore des mises à jour plus anciennes et remplacées :

- un point d'installation partagé avec un dossier Updates (Office 2007, 2010, 2013 et 2016 peuvent être configurés ainsi) ;
- WSUS ou Configuration Manager, avec des mises à jour remplacées toujours approuvées ;
- un script ou un paquet qui installe une liste fixe de mises à jour `.msp` ;
- un ancien fichier de mise à jour appliqué à la main à un programme installé après le nettoyage.

**Que faire.** L'une de ces solutions :

- retirez d'abord les anciennes mises à jour remplacées du dossier d'installation, des approbations WSUS ou de la liste des mises à jour, en ne gardant que les actuelles, puis lancez InstallerClean. WSUS permet de refuser les mises à jour remplacées, Configuration Manager les fait expirer au bout d'un délai défini, et pour Office 2013 et 2016, Microsoft publie la liste des dernières mises à jour ;
- ou utilisez Déplacer, et gardez la sauvegarde : si une installation échoue ensuite, remettez les fichiers dans `C:\Windows\Installer` et relancez l'installation ;
- ou n'utilisez pas InstallerClean sur ces PC.

## Accessibilité

InstallerClean est conçu pour être pleinement utilisable au clavier et avec un lecteur d'écran.

- **Entièrement utilisable au clavier.** Tout ce que fait l'application est accessible au clavier, et les colonnes des fenêtres de détail se trient au clavier elles aussi : rien ici n'exige la souris. Les boutons de la barre de titre se comportent comme ceux de Windows et s'atteignent avec Alt+Espace ou Alt+F4. Le focus clavier reste visible où qu'il se pose.
- **Narrateur et Accès vocal.** Chaque contrôle est étiqueté, et le mot affiché sur un bouton est exactement celui qui l'active à la voix. Quand un déplacement ou une suppression se termine, le résultat est annoncé à voix haute.
- **Pensé pour être lu.** Le texte respecte le contraste WCAG AA sur tout le thème sombre.

Si quelque chose ici vous gêne, [ouvrez un ticket](../../issues). Je traite tout problème d'accessibilité comme un bug.

## Politique de signature de code

InstallerClean a été accepté par la [SignPath Foundation](https://signpath.org) pour une signature de code gratuite, un programme qui signe les logiciels open source afin qu'ils cessent d'arriver sur votre machine avec un éditeur inconnu. Le certificat lui-même n'a pas encore été délivré : les téléchargements proposés ici ne sont donc pas signés aujourd'hui, et Windows vous mettra en garde à leur sujet.

Une fois délivré, chaque version portera la ligne que SignPath demande : « free code signing provided by SignPath.io, certificate by SignPath Foundation ». Le certificat appartient à la fondation et non à moi, parce qu'un certificat doit être délivré à une personne morale, et un projet d'une seule personne n'en est pas une. Cela ne veut pas dire qu'InstallerClean lui appartient, ni qu'elle y participe au-delà de la signature.

**Rôles.** InstallerClean a un seul mainteneur. Committers et relecteurs, c'est-à-dire ceux qui peuvent faire entrer du code dans le projet : moi. Approbateurs, c'est-à-dire ceux qui peuvent autoriser la signature d'une version : moi.

## Confidentialité

La première fois que vous lancez InstallerClean sur un PC, l'écran de résultat comporte une case « Envoyer un rapport anonyme », et le rapport part quand vous fermez cet écran, sauf si vous la décochez. Dans de rares cas, une exécution ultérieure propose un rapport de suivi, pour que je puisse voir si des fichiers que la première exécution a dû laisser de côté ont pu être nettoyés la seconde fois. Le rapport dit ce que l'analyse a trouvé, ce qu'elle a laissé de côté et pourquoi, si vous avez déplacé ou supprimé, combien cela a libéré, combien de temps cela a pris, et tout ce qui a échoué, avec la version de l'application, la langue dans laquelle vous la lisez, la langue dans laquelle Windows est configuré, votre version de Windows et un code aléatoire créé pour le rapport, afin qu'il ne soit compté qu'une fois s'il est envoyé plusieurs fois. Aucun nom de fichier, aucun nom de dossier, aucun nom de compte, rien qui identifie votre machine et rien qui permette de relier deux rapports entre eux. Le petit « i » à côté de la case liste ce que contient le rapport, et « Voir exactement ce qui est envoyé » vous montre le rapport lui-même. C'est à partir des rapports qu'est tracé le graphique en haut de cette page, pour que chacun puisse voir combien d'espace les gens récupèrent réellement. Ils me disent aussi si l'application fonctionne, et ce qu'elle laisse de côté, sur d'autres machines que la mienne.

Pas de publicité. Les seules autres connexions sont la vérification de version au démarrage de l'application (une requête vers GitHub, que vous pouvez désactiver dans la fenêtre À propos) et des boutons renvoyant vers GitHub et vers une page où vous pouvez faire un don si le cœur vous en dit. [Politique de confidentialité](PRIVACY.md) complète (en anglais).

## Ce qu'il ne fait pas

- WinSxS (`C:\Windows\WinSxS`) est un dossier différent, avec des règles différentes. Pour celui-là, exécutez `Dism /Online /Cleanup-Image /StartComponentCleanup` depuis une invite élevée.
- Aucun service en arrière-plan, aucun nettoyage automatique. L'application ne s'exécute que quand vous la lancez. Si un déplacement ou une suppression est interrompu, une tâche de démarrage remet les fichiers en place, puis disparaît.
- Il ne modifie ni vos programmes installés ni la base de données de Windows Installer, il ne fait que les lire. Il écrit deux choses dans le registre : l'enregistrement, fait une seule fois, de la source d'événements qui permet à ses entrées d'apparaître dans le journal des événements de Windows (c'est le premier à écrire une entrée, de l'outil en ligne de commande, de l'application ou de la tâche planifiée qui remet les fichiers en place, qui s'en charge), et une valeur indiquant que le PC a eu sa première exécution, pour que le premier rapport anonyme ne soit proposé qu'une fois.
- Il établit de lui-même deux types de connexion : une vérification rapide de la page des versions de GitHub quand vous le lancez, pour voir s'il en existe une plus récente (vous pouvez la désactiver dans À propos), et un rapport anonyme sur la première exécution sur un PC, et dans de rares cas un rapport de suivi (des chiffres sur l'exécution, rien qui vous nomme ni qui nomme vos fichiers), sauf si vous décochez sa case. Tout le reste n'arrive que lorsque vous le lui demandez : des liens vers la documentation GitHub et une page de dons, qui s'ouvrent dans votre navigateur si vous cliquez dessus.
- Pas de barres d'outils, pas de logiciels groupés, pas de publiciels.

## Les autres outils

Si vous avez déjà cherché des informations sur ce dossier, l'outil que vous aurez le plus probablement trouvé est [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Il a fait ce travail le premier, il l'a fait pendant une décennie avant qu'InstallerClean existe, il tient toujours bon, et InstallerClean n'existerait pas sans lui.

J'ai créé InstallerClean parce que PatchCleaner est à code fermé, n'a pas été mis à jour depuis mars 2016 et exclut les fichiers Adobe par défaut. Cette exclusion est là pour une bonne raison, et HomeDev l'a dit clairement dans les notes de version de l'époque :

> *« Un problème connu des versions précédentes fait que PatchCleaner identifie à tort les correctifs d'Adobe Acrobat Reader comme n'étant pas nécessaires. Adobe emploie un mécanisme propriétaire pour ses mises à jour automatiques, si bien que, si PatchCleaner retire les correctifs “orphelins” du répertoire Installer, les mises à jour automatiques d'Adobe Reader ne s'installent plus. »*
>
> [Notes de version de PatchCleaner, version 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (traduit de l'anglais)

Le filtre mis en place avec cette exclusion cherche le mot « Acrobat » dans les métadonnées d'un fichier et dans sa signature. Sur les machines où Acrobat est le pire coupable, cela peut représenter l'essentiel de l'espace :

> *« J'ai téléchargé PatchCleaner pour supprimer les fichiers `.msp` orphelins, mais apparemment ça ne libérerait que 250 Mo d'espace. 29 Go de fichiers sont “exclus par les filtres”, donc PatchCleaner ne semble pas d'une grande aide. »*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (traduit de l'anglais)

La différence entre les deux outils tient ici à ce que chacun demande à Windows, et non à un désaccord au sujet d'Adobe. La liste que Windows tient des correctifs *appliqués* d'un produit laisse de côté ceux qu'un correctif plus récent a remplacés : un outil qui lit cette liste rencontre donc le fichier d'un correctif remplacé comme un fichier que rien ne revendique, au même titre que n'importe quel autre. C'est le filtre d'exclusion qui attrape ceux d'Adobe par leur nom. InstallerClean interroge plutôt Windows sur l'état des correctifs : un correctif remplacé arrive donc étiqueté comme tel, et ce qu'il advient de lui se décide sur ce que Windows enregistre à son sujet plutôt que sur ce que son nom indique. Voici comment les deux se comparent :

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Dernière mise à jour | 2026 (actif) | 3 mars 2016 |
| Code source | Open source (Apache 2.0) | Code fermé |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API Windows Installer de `msi.dll` (intra-processus) | Windows Installer COM (hors processus, via VBScript) |
| Correctifs remplacés | Identifiés d'après les enregistrements de correctifs de Windows | Non distingués des fichiers non revendiqués |
| Fichiers Adobe | Correctifs remplacés détectés et étiquetés | Exclus par un filtre sur le nom, actif par défaut |

> **À propos de `Win32_Product` :** L'approche courante mais boguée pour lister les produits installés est `Win32_Product` (WMI), qui [déclenche des opérations de réparation MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) sur chaque produit pendant l'énumération. InstallerClean comme PatchCleaner l'évitent. InstallerClean appelle l'API Windows Installer de `msi.dll` ; PatchCleaner exécute un script auxiliaire qui utilise l'objet COM de Windows Installer. Ce script s'appelle `WMIProducts.vbs`, ce qui donne à penser le contraire, mais le fichier est le script d'exemple de Microsoft lui-même, à une modification près, et il interroge Windows Installer et non WMI. Son nom est la seule chose trompeuse à son sujet.

<a id="recovery"></a>
## Si un fichier vient à manquer dans `C:\Windows\Installer`

Si un fichier manque effectivement dans ce dossier, le programme auquel il appartenait continue de fonctionner normalement. Mais quand vous essaierez de mettre à jour ou de désinstaller ce programme, cela échouera probablement. Windows part chercher le fichier, ne le trouve pas, et l'étape s'arrête.

InstallerClean ne place dans la liste des fichiers que vous pouvez supprimer sans risque que des fichiers qui ne sont pas nécessaires, mais l'application sait reconnaître un fichier manquant : elle signale donc chacun de ceux qu'elle trouve par un triangle d'avertissement et un lien qui renvoie ici. Voici quoi faire pour essayer de réparer le programme :

- Relevez le numéro de version du programme installé (Paramètres, Applications, Applications installées)
- Téléchargez chez son éditeur le programme d'installation **de cette version-là**. Un plus récent ne marchera pas, et désinstaller d'abord non plus : l'un comme l'autre doivent retirer ce qui est installé avant de pouvoir continuer, et ce retrait est justement l'étape qui a besoin du fichier manquant.
- Lancez ce programme d'installation
- Cela devrait rétablir le fichier sans toucher à vos réglages. Cliquez sur **Réanalyser** dans InstallerClean : si cela a marché, l'avertissement aura disparu.

Microsoft ne garantit pas pour autant que cela marchera. Ce qui suit est son propre exposé, plus complet :

<details>
<summary>La position complète de Microsoft</summary>

*Les citations de Microsoft ci-dessous sont reproduites dans leur version anglaise d'origine.*

Guide complet : [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Le problème peut ne pas apparaître tout de suite :*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Les fichiers sont uniques à chaque machine, vous ne pouvez donc pas en copier un depuis un autre PC :*
> "Missing files cannot be copied between computers because the files are unique."

*Si vous disposez d'une sauvegarde faite avant la disparition du fichier, Microsoft indique quatre voies, dans cet ordre :*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Et la limite commune aux quatre. Il s'agit ici d'une sauvegarde de l'état du système, et non d'un dossier vers lequel vous avez vous-même déplacé des fichiers : ceux-là, vous pouvez les recopier directement, en confirmant l'invite d'administrateur que Windows affiche quand vous copiez dans le dossier.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*La récupération recommandée, et ses limites sans détour :*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Si InstallerClean est un jour la raison pour laquelle un fichier manque, je veux le savoir. [Ouvrez un ticket](../../issues) et je corrigerai.

## Prérequis

- Windows 10 (version 1607 / build 14393 ou ultérieure) ou Windows 11
- .NET Framework 4.8, que Windows 10 inclut depuis la version 1903 et que Windows 11 a toujours. Sur un Windows 10 plus ancien qui ne l'a pas, le programme d'installation et l'application le disent et renvoient vers le téléchargement de Microsoft.
- Windows 64 bits. Le programme d'installation ne s'installe pas en 32 bits et vous le dira.
- Des droits d'administrateur, pour le programme d'installation comme pour l'application (seul un administrateur peut modifier `C:\Windows\Installer`)

Voir [Téléchargement](#téléchargement) pour les variantes setup, portable et CLI.

## Compilation depuis les sources

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Lancer les tests :

```
dotnet test src/InstallerClean.Tests/
```

## Contribuer

Vous avez trouvé un bug ou vous avez une suggestion ? [Ouvrez un ticket](../../issues) ou démarrez une [discussion](../../discussions). Les pull requests sont les bienvenues. Lancez `dotnet test` avant de soumettre.

L'application, le programme d'installation, la ligne de commande et ce README existent en 17 langues, et il y a aussi un README en arabe. Dans l'application, le programme d'installation et la ligne de commande, le japonais et le néerlandais ont été fournis complets par coolvitto et RijckAlex, et l'italien est ma propre traduction automatique corrigée et approuvée par bovirus, tous trois locuteurs natifs ; le reste est constitué de mes propres traductions automatiques. Tous les README sont les miens, dans toutes les langues. J'y ai mis beaucoup de soin, mais ils ne seront pas parfaits, et j'ai choisi de les publier tels quels plutôt que de les retenir jusqu'à ce qu'un locuteur natif puisse les vérifier un par un. Si vous parlez l'anglais et l'une de ces langues et que vous repérez quoi que ce soit qui pourrait être amélioré, je serais ravi de le savoir, dans un [ticket](../../issues/new?template=translation_review.md), une pull request ou une [discussion](../../discussions).

## Soutenir le projet

Si InstallerClean vous libère de l'espace et que le cœur vous en dit, un [petit don](https://nofaff.netlify.app/support) me ferait vraiment plaisir. Il y a un bouton ❤️ dans l'application, qui mène au même endroit. Toute somme sera reçue avec gratitude. Un grand merci à toutes les personnes qui ont déjà donné. Cela a représenté énormément de travail et je suis heureux que cela en ait valu la peine.

## Historique des étoiles

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Graphique en courbes des étoiles GitHub d'InstallerClean au fil du temps" src="docs/star-history-light.svg" width="800" />
</picture>

## Licence

[Apache 2.0](LICENSE)

InstallerClean inclut des polices, des icônes et du code d'autres projets, chacun sous sa propre licence, tous listés dans [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Chaque téléchargement porte le texte de ce fichier : l'application l'affiche depuis sa fenêtre À propos, et `installerclean-cli --notices` l'écrit dans la console.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Régalez-vous !
