<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <strong>Deutsch</strong> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Ein quelloffenes Tool, das <code>C:\Windows\Installer</code> sicher aufräumt: den versteckten Windows-Ordner, der still und leise deinen Speicherplatz auffrisst.</strong></p>

<p align="center"><em>Alle Jubeljahre mal benutzen. Vielleicht etwas Platz schaffen. Aufgeräumt weiterziehen.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Lizenz: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="GitHub-Release"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-163k-brightgreen" alt="Downloads insgesamt"></a>
</p>

- **Was:** `C:\Windows\Installer` ist ein versteckter Ordner, in dem Windows die Installer und Updates von Programmen aufbewahrt, die aus einem `.msi`-Paket installiert wurden, etwa Adobe Acrobat Reader, LibreOffice und die Visual-C++-Laufzeitbibliotheken, die andere Software mitbringt. Mit der Zeit sammeln sich dort Dateien, die auf dem PC nichts mehr braucht. Die Datenträgerbereinigung und die Speicheroptimierung, die zu Windows gehören, lassen ihn in Ruhe, ebenso Bereinigungstools von Drittanbietern wie CCleaner und BleachBit. InstallerClean erledigt genau diese eine Aufgabe: Es findet diese Dateien und löscht sie oder verschiebt sie in eine Sicherung.

- **Ein paar Minuten wert:** Führe es aus, vor allem wenn dir ein Tool zur Speicherplatzanalyse wie [WinDirStat](https://github.com/windirstat/windirstat), WizTree oder TreeSize gezeigt hat, dass `C:\Windows\Installer` groß ist, oder du einfach mehr Platz auf deinem Laufwerk C: brauchst. Es scannt von selbst, sobald du es öffnest, meist in Sekunden, und zeigt, wie viel es freigeben kann. Zum Löschen der Dateien genügt ein Klick und ein zweiter zur Bestätigung. Probier es aus: Auf den meisten PCs lässt sich Platz freigeben, und du musst nicht wissen, was die einzelnen Dateien sind.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-1-light.svg"><img src="docs/quotes/de-1-light.svg" width="400" alt="Legally_Alienated, YouTube (aus dem Englischen übersetzt): Wow, hab gerade fast 200GB Speicherplatz freigemacht - ich hab stundenlang versucht herauszufinden, wo der ganze Speicherplatz auf meinem fast 10 Jahre alten Rechner bleibt - jetzt weiß ich es und kann was dagegen tun, vielen Dank"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-2-light.svg"><img src="docs/quotes/de-2-light.svg" width="400" alt="Ein freundlicher Spender (aus dem Englischen übersetzt): Leicht zu installieren und zu bedienen, und die Anleitung ist klar. Gut gemacht!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-3-light.svg"><img src="docs/quotes/de-3-light.svg" width="400" alt="Ein freundlicher Spender (aus dem Englischen übersetzt): Hat mir in 1 Minute 12 GB freigeschaufelt. Respekt."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-4-light.svg"><img src="docs/quotes/de-4-light.svg" width="400" alt="BSRider, r/sysadmin (aus dem Englischen übersetzt): Ich würde InstallerClean empfehlen [...], weil es eine reine CLI-Option hat (oder portabel, wenn du eine GUI willst), die du einfach per geplanter Aufgabe skripten kannst [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-5-light.svg"><img src="docs/quotes/de-5-light.svg" width="400" alt="leehelck4606, YouTube (aus dem Englischen übersetzt): hab damit 4 gb zurückgeholt. nicht viel, aber jedes bisschen hilft."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/de-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/de-6-light.svg"><img src="docs/quotes/de-6-light.svg" width="400" alt="Ein freundlicher Spender (aus dem Englischen übersetzt): Danke für die App! Jetzt kann ich meinen Laptop weiter benutzen!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-de-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-de-light.svg" />
    <img alt="Balkendiagramm, wie viele Berichte Speicherplatz freigegeben haben und wie viel jeweils frei wurde" src="docs/reports-de-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Wie viel Platz:** Das Diagramm oben zeigt die Ergebnisse der optionalen Berichte, die über die App gesendet wurden (danke an alle). Bei den <!-- reports-freedpct-start -->63 %<!-- reports-freedpct-end -->, die Speicherplatz freigegeben haben, liegt der Median des freigegebenen Speichers bei <!-- reports-median-start -->1,4 GB<!-- reports-median-end -->. Das sind Dateien, von denen du wahrscheinlich nichts wusstest und die einfach nur herumliegen und Platz belegen. <!-- reports-over5gb-start -->20,0 %<!-- reports-over5gb-end --> *aller* Rechner haben 5 GB oder mehr zurückgewonnen, und manche haben Hunderte GB freigegeben. Je mehr MSI-basierte Software du installierst, desto mehr nicht benötigte Dateien fallen an.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Klick hier</kbd>, um zu sehen, wie das Diagramm aussähe, wenn die Berichte ein genaues Abbild aller 163.407 Downloads wären</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-de-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-de-scaled-light.svg" />
      <img alt="Balkendiagramm, wie viele Downloads Speicher freigegeben hätten und wie viel, hochgerechnet aus den Berichten" src="docs/reports-de-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Ist es sicher:** Ja. Es führt eine Datei nur dann auf, wenn die Einträge von Windows Installer, auf zwei Arten gelesen, zeigen, dass nichts, was auf dem PC installiert ist, sie braucht, und es prüft jede Datei noch einmal, kurz bevor es sie verschiebt oder löscht. Alles, was es nicht klären kann, lässt es unangetastet. Die Einzelheiten stehen unter [Wie es funktioniert](#wie-es-funktioniert). InstallerClean wurde mehr als 150.000-mal heruntergeladen, und von mehr als 6.000 PCs ist der optionale, ausführliche Bericht darüber eingegangen, wie ihr erster Lauf verlief. Unter den [Issues](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue), die Leute erstellt haben, geht keines darum, dass es etwas kaputt gemacht hätte; wo es sich bei den Dateien geirrt hat, war es zu vorsichtig, und das ist behoben. Wenn du PCs über WSUS oder einen gemeinsamen Installationspunkt verwaltest, [lies zuerst dies](#sysadmins).
- **Nichts über dich:** Quelloffen (Apache 2.0). Kein Konto, keine Werbung, kein Tracking, und nichts läuft im Hintergrund, außer wenn ein Verschieben oder Löschen abgebrochen wird: Dann legt eine Startaufgabe die Dateien zurück. Es sucht bei jedem Start auf GitHub nach einer neueren Version, was du abschalten kannst, und wenn es auf einem PC seinen ersten Lauf abschließt, sendet es einen anonymen Bericht darüber, wie es gelaufen ist (und in seltenen Fällen einen Folgebericht), es sei denn, du entfernst auf dem Ergebnisbildschirm das Häkchen.
- **Herunterladen:** [Lade die neueste Version herunter](../../releases/latest). Führe sie aus; klick dich durch [eine etwaige Warnung von Windows](#unknown-publisher) und [die Administrator-Abfrage](#admin). Verschiebe oder lösche, was es findet. Fertig.

[![Unterstütze mich auf Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Inhalt

- [Der Ordner, von dem niemand spricht](#der-ordner-von-dem-niemand-spricht)
- [Die Suche nach Hilfe](#die-suche-nach-hilfe)
- [Was InstallerClean tut](#was-installerclean-tut)
- [Screenshots](#screenshots)
- [Wie es funktioniert](#wie-es-funktioniert)
- [Download](#download)
  - [Den Download selbst prüfen](#den-download-selbst-prüfen)
- [FAQ](#faq)
- [Befehlszeile](#befehlszeile)
  - [Wenn du PCs über WSUS oder einen gemeinsamen Installationspunkt verwaltest](#sysadmins)
- [Barrierefreiheit](#barrierefreiheit)
- [Richtlinie zur Codesignierung](#richtlinie-zur-codesignierung)
- [Datenschutz](#datenschutz)
- [Was es nicht tut](#was-es-nicht-tut)
- [Alternativen](#alternativen)
- [Wenn dir doch eine Datei aus C:\Windows\Installer fehlt](#recovery)
- [Voraussetzungen](#voraussetzungen)
- [Aus dem Quellcode kompilieren](#aus-dem-quellcode-kompilieren)
- [Mitwirken](#mitwirken)
- [Das Projekt unterstützen](#das-projekt-unterstützen)
- [Sternverlauf](#sternverlauf)
- [Lizenz](#lizenz)

---

## Der Ordner, von dem niemand spricht

Auf jedem Windows-PC gibt es einen versteckten Ordner namens `C:\Windows\Installer`. Jedes Mal, wenn du Software installierst, die das Windows-Installer-System nutzt, oder einen Patch für Microsoft Office, Adobe Acrobat, Visual Studio oder eine andere `.msi`-basierte Anwendung einspielst, landet eine Kopie dieses Installers oder dieser `.msp`-Patchdatei in diesem Ordner und bleibt dort.

Wenn ein neuerer Patch einen älteren ersetzt, bleiben beide. Ebenso die Installer von Software, die du längst deinstalliert hast. DISM ist für einen ganz anderen Ordner zuständig. Mit der Zeit wächst der Ordner: 1 GB, 5 GB, 20 GB, 50 GB. Auf Rechnern mit viel MSI-basierter Software (Acrobat ist ein häufiger Übeltäter) kann er [über 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/) erreichen.

Das sind keine temporären Dateien, die sich von selbst wieder auffüllen. Sie sind echter Ballast: alte Installer von Software, die es nicht mehr gibt, und Patches, die mehrfach ersetzt wurden. Einmal weg, kommen sie nicht wieder.

InstallerClean findet die nicht benötigten Dateien und entfernt sie sicher.

## Die Suche nach Hilfe

Wenn du jemals nach Hilfe zu diesem Ordner gesucht hast, kennst du das wahrscheinlich. Jemand mit 180 GB in `C:\Windows\Installer` fragt, wie man ihn aufräumt. Der Rat lautet, [die Datenträgerbereinigung auszuführen](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Sie wird ausprobiert und gibt 600 MB frei, nichts davon aus diesem Ordner (denn die Datenträgerbereinigung rührt `C:\Windows\Installer` nicht an). Der Thread verstummt.

> *„Alle Threads, die ich gefunden habe, empfehlen meist die gleichen Dinge, die das Problem nicht lösen, und versanden dann.“*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (aus dem Englischen übersetzt)

Oder es wird geraten, den Ordner gar nicht erst anzufassen. In einem Thread bekam jemand mit einem 60 GB großen Installer-Ordner zu hören: [„Finger weg davon.“](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Auf die Rückfrage, was denn stattdessen zu tun sei, lautete die Antwort: *„Das habe ich dir gerade gesagt.“*

Der übliche Rat wirft zwei verschiedene Dinge durcheinander. Wahllos Dateien zu löschen nimmt dir die Möglichkeit, die Programme zu aktualisieren oder zu deinstallieren, zu denen diese Dateien gehörten. Nur die Dateien zu entfernen, die nichts auf dem Rechner beansprucht oder die Windows als ersetzt vermerkt hat, tut das nicht. InstallerClean tut das Zweite.

## Was InstallerClean tut

1. **Scannt** `C:\Windows\Installer` nach `.msi`- und `.msp`-Dateien
2. **Fragt** Windows Installer, was noch gebraucht wird, und liest dieselben Einträge zusätzlich aus der Registrierung
3. **Lässt** jede Datei, die ein Programm noch braucht, **unangetastet**, ebenso alles, was die beiden Abfragen zusammen nicht klären können
4. **Sagt dir, wie viel du freigeben kannst** und wie viel es unangetastet lässt, mit optionalen Detailfenstern, die jede Datei auflisten
5. **Entfernt die nicht benötigten Dateien**: entweder in einen Sicherungsordner deiner Wahl verschieben oder endgültig löschen

## Screenshots

<p>
  <img src="docs/screenshots/de/01-initial-scan.webp" alt="Startbildschirm mit dem InstallerClean-Logo, wenn der Scan abgeschlossen wird" width="900"><br>
  <em>Erster Scan.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/02-main-window.webp" alt="Hauptfenster: 109 nicht benötigte Dateien zum Aufräumen (5,56 GB) und 34 Dateien unangetastet (785,8 MB), dazu ein Feld für den Sicherungsordner und die Schaltflächen „Endgültig löschen“ und „Verschieben“" width="900"><br>
  <em>Ergebnisse: wie viel entfernt werden kann und wie viel unangetastet bleibt.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/03-details-safe-to-delete.webp" alt="Das Fenster „Nicht benötigte Dateien, die bedenkenlos gelöscht werden können“ mit den entfernbaren Dateien nach Größe sortiert, dem Grund für jede einzelne und den Details zur ausgewählten Datei" width="900"><br>
  <em>Details zu den Dateien, die weg können: der Grund, warum jede nicht mehr gebraucht wird, und was die Datei über sich selbst sagt.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/04-details-left-alone.webp" alt="Das Fenster „Unangetastete Dateien“ mit den installierten Programmen und den Angaben, die das ausgewählte Paket über sich selbst enthält" width="900"><br>
  <em>Details zu den unangetasteten Dateien: das Programm, zu dem jede laut Windows gehört, und was die Datei über sich selbst sagt.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/05-move-dialog.webp" alt="Bestätigung des Verschiebens mit der Frage „109 Dateien verschieben (5,56 GB)?“ und dem gewählten Sicherungsordner" width="900"><br>
  <em>Bestätigung vor beiden Aktionen. Verschieben sichert die Dateien in einem Ordner deiner Wahl. Oder lösche sie endgültig.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/06-moving.webp" alt="Fortschrittsanzeige, während das Verschieben läuft: 74 von 109 Dateien (62 %), die gerade verschobene Datei und eine Schaltfläche Abbrechen" width="900"><br>
  <em>Das Verschieben läuft. Innerhalb desselben Laufwerks geht es sofort. Auf ein anderes Laufwerk dauert es umso länger, je mehr GB es sind.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/07-success-done.webp" alt="Erfolgsanzeige mit 5,56 GB freigegeben, 109 in den Sicherungsordner verschobenen Dateien und dem Hinweis, diesen Ordner zu löschen, sobald alles in Ordnung ist" width="900"><br>
  <em>Fertig. Der Platz ist zurück. Die Dateien liegen gesichert, bis du dich überzeugt hast, dass alles in Ordnung ist. Dann lösche den Sicherungsordner.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/de/08-scanned-again-all-clean.webp" alt="Anzeige „Alles sauber“ nach erneutem Scan: nichts aufzuräumen in C:\Windows\Installer" width="900"><br>
  <em>Nach erneutem Scan. Nichts mehr aufzuräumen.</em>
  <br><br>
</p>

## Wie es funktioniert

Wenn Windows Installer ein Programm installiert, legt er eine Kopie des Installers (eine `.msi`-Datei) in `C:\Windows\Installer` ab und, wenn er ein Update (einen `.msp`-Patch) anwendet, auch davon eine Kopie. Mit diesen Kopien arbeitet er, wann immer das Programm später repariert, aktualisiert oder deinstalliert wird, und deshalb bleiben sie noch lange nach der Installation dort liegen. Kopien, die nichts mehr braucht, bleiben ebenfalls liegen, zum Beispiel die von Programmen, die inzwischen deinstalliert wurden, und alte Updates, die ein neueres ersetzt hat.

InstallerClean führt eine Datei aus einem von zwei Gründen als bedenkenlos löschbar auf:

- **Verwaist:** Nichts auf dem PC beansprucht sie. Kein installiertes Programm und kein registriertes Update nennt sie.
- **Ersetzt:** Windows vermerkt, dass ein neueres Update sie ersetzt hat, und kein Programm hier könnte auf sie zurückgehen. Windows behält eine solche Datei, bis jedes Programm, zu dem sie gehört, deinstalliert oder das Update aus allen entfernt wurde; ein PC, auf dem Adobe Acrobat schon eine Weile installiert ist, kann also mehrere davon vorhalten.

InstallerClean kennt die Programme, über die Windows Installer zum Zeitpunkt des Scans auf dem PC einen Eintrag führt, und alles Folgende bezieht sich auf sie.

### Entscheiden, welche Dateien nicht gebraucht werden

**Es fragt Windows Installer und liest dieselben Einträge ein zweites Mal auf anderem Weg.** Es fragt Windows Installer über dessen API in `msi.dll` nach jedem auf dem PC installierten Programm, in jedem Konto, und nach jedem Update, das für jedes davon registriert ist, mit der zwischengespeicherten Datei, die jedes nennt. Windows gibt diese einzeln heraus, bis es meldet, dass keine mehr kommen, und eine Liste, die zu früh abbricht, sieht genauso aus wie eine, die bis zum Ende gekommen ist. Deshalb liest InstallerClean dieselben Einträge für jedes Konto auch direkt aus der Registrierung, wo ein Schlüssel seine ganze Liste auf einmal herausgibt, und fragt nach jedem Programm, das die Registrierung nennt und das die erste Abfrage verpasst hat. Die zweite Abfrage kann die Liste dessen, was noch gebraucht wird, nur erweitern.

**Es ordnet jeden Eintrag der Datei selbst zu, nicht der Schreibweise ihres Namens.** Ein Eintrag nennt seine zwischengespeicherte Datei als Pfad, und dieselbe Datei kann über mehrere Pfade erreichbar sein (einen Kurznamen, einen Link, einen anderen Weg zum selben Ordner). InstallerClean fragt Windows, welche Datei auf dem Datenträger jeder Pfad wirklich ist, und vergleicht Dateien, nicht Namen. Will Windows die Datei eines Eintrags nicht identifizieren oder nicht sagen, wohin ein eingetragener Pfad zeigt, wird in diesem Durchlauf keine Datei aufgeführt, die durch das Auflisten des Ordners gefunden wurde, denn jede davon könnte die sein, die dieser Eintrag meinte.

**Es fragt auch vom anderen Ende her.** Über eine verwaiste Datei entscheidet etwas, das fehlt, und dass InstallerClean einen Eintrag nicht findet, sähe genauso aus. Bevor es einen unbeanspruchten Installer aufführt, öffnet es deshalb die Datei, liest, für welches Programm sie bestimmt ist, und fragt Windows, ob dieses Programm installiert ist. Wenn ja, bleibt die Datei, es sei denn, es lässt sich zeigen, dass jede Installation dieses Programms eine andere Datei nutzt. Außerdem vergleicht es die Datei mit den Orten, von denen aus jedes Programm installiert wurde, denn ein Programm kann auf diese zurückgehen. Bei einer unbeanspruchten Update-Datei wird gefragt, welches Update sie ist, und sie bleibt, solange Windows dieses Update noch registriert hat, es sei denn, die eigene zwischengespeicherte Kopie des registrierten Updates ist eine andere Datei, die vorhanden ist. Eine Datei, die es nicht öffnen, identifizieren oder vergleichen kann, bleibt. Ein Netzlaufwerk oder eine Freigabe, die nicht rechtzeitig antwortet, wird für diesen Scan aufgegeben: Jede Datei, die davon abhing, bleibt, und InstallerClean nennt das Laufwerk oder die Freigabe, damit du erneut scannen kannst, sobald es antwortet.

**Ein ersetztes Update wird nur aufgeführt, wenn kein Programm darauf zurückgreifen könnte.** Ein Update kann für mehrere Programme registriert und nur bei einem davon ersetzt sein. Eine Datei mit dem Grund „Ersetzt“ wird deshalb nur aufgeführt, wenn:

- Windows vermerkt, dass sich das Update nicht deinstallieren lässt;
- jedes Programm auf dem PC gefragt wurde, ob es das Update führt, und es bei keinem mehr angewendet ist;
- die Programme, die die Update-Datei selbst nennt, ebenfalls gefragt wurden;
- keines der Programme, die das Update führen oder die es nennt, ein Update führt, das sich laut Windows deinstallieren lässt, denn wird ein solches zurückgenommen, kann das auf die ältere Datei zurückgreifen;
- jedes installierte Programm, auf das sich das Update noch anwenden ließe, es bereits hat.

Lässt sich irgendetwas davon nicht beantworten, bleibt die Datei, und wenn der Scan ein Programm oder einen Eintrag gar nicht klären konnte, wird in diesem Durchlauf keine Datei mit dem Grund „Ersetzt“ aufgeführt.

**Kann es nicht genug lesen, führt es nichts auf.** Eine Liste von Programmen oder Updates, die unlesbar zurückkommt, die Windows verweigert oder die nicht zu Ende kommt, stoppt den Scan, nachdem er es erneut versucht hat. Ebenso ein Ordner, der sich nicht vollständig auflisten lässt, und Einträge, die gar nicht auf die Dateien des Ordners zeigen. InstallerClean sagt, warum, und führt nichts auf.

**Es lässt alles in Ruhe, was sich gerade ändern könnte.** Es listet den Ordner, bevor es die Einträge liest, eine danach hinzugekommene Datei kommt also nicht in Frage. Ist Windows Installer beim Start des Scans beschäftigt (mit Windows Update oder mit einem Programm, das gerade installiert oder entfernt wird), ist eine Installation nicht abgeschlossen oder wartet eine Änderung am Ordner auf einen Neustart, lässt es in diesem Durchlauf jede unbeanspruchte Datei unangetastet und bittet dich, erneut zu scannen. Eine unbeanspruchte Datei, die sich nach dem Start des Scans geändert hat, bleibt ebenfalls, beurteilt nach ihren Zeitstempeln und nach dem NTFS-Änderungsjournal, das auch eine Datei erkennt, die mit alten Zeitstempeln hineinkopiert wurde. Ging die Uhr des PCs während des Scans zurück, werden nur unbeanspruchte Dateien aufgeführt, die das Änderungsjournal als unverändert zeigt.

**Es berührt nur `.msi`- und `.msp`-Dateien, die direkt in `C:\Windows\Installer` liegen.** In Unterordner geht es nicht hinein, und es lässt jede Datei in Ruhe, die ein Link ist oder die Windows an eine Stelle außerhalb des Ordners auflöst.

<details>
<summary>Die Windows-Installer-Aufrufe, die dabei verwendet werden</summary>

- `MsiEnumProductsEx`, um jedes installierte Programm aufzuzählen, und noch einmal mit einem einzelnen Produktcode, um zu fragen, ob ein bestimmtes Programm installiert ist
- `MsiEnumPatchesEx`, um registrierte Updates aufzuzählen, sowohl je Programm als auch über den ganzen PC hinweg
- `MsiGetProductInfoEx`, um den Namen eines Programms zu lesen, die zwischengespeicherte Datei, die es nennt, und ob es eine von mehreren Installationen desselben Programms ist
- `MsiGetPatchInfoEx`, um den Zustand eines Updates zu lesen, ob Windows es deinstallieren kann und welche zwischengespeicherte Datei es nennt
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` und `MsiSourceListGetInfo`, um zu lesen, von wo aus jedes Programm installiert wurde
- `MsiDeterminePatchSequence`, um zu fragen, ob ein ersetztes Update bei einem Programm, das es nicht hat, noch anwendbar wäre
- `MsiGetSummaryInformation` und `MsiSummaryInfoGetProperty`, um aus einer Update-Datei zu lesen, auf welche Programme sie angewendet werden kann
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` und `MsiRecordGetString`, um aus einer Installer-Datei das Programm zu lesen, für das sie bestimmt ist

</details>

### Wenn du auf Verschieben oder Endgültig löschen klickst

**Es prüft vorher noch einmal.** Nichts passiert, bevor du bestätigst. Danach wartet InstallerClean, bis Windows Installer nicht mehr beschäftigt ist, und trifft die ganze Entscheidung für jede aufgeführte Datei noch einmal, liest dabei die Einträge neu und beobachtet die Einträge von Windows Installer in der Registrierung. Ändern sie sich während der Prüfung, prüft es erneut. Eine Datei, die die zweite Prüfung nicht bestätigt, bleibt unangetastet, und der Abschlussbildschirm sagt, wie viele das sind. Das Fenster wartet so lange auf Windows Installer, wie es dauert, mit Abbrechen daneben; die Befehlszeile wartet bis zu 30 Minuten ([Bevor du es in ein Skript einbaust](#bevor-du-es-in-ein-skript-einbaust)).

**Dann bearbeitet es jede Datei einzeln.** Für jede Datei:

1. öffnet es die Datei so, dass nichts anderes sie öffnen kann, und prüft, dass es noch die Datei ist, die die Prüfung gelesen hat;
2. verschiebt es sie von ihrem Platz in den temporären Ordner von InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, und schaut noch einmal in die Einträge und in Windows Installer. Windows Installer vermerkt, dass er eine Datei verwenden wird, bevor er nach ihr sucht. Liegt eine Datei nicht an ihrem Platz, während die Einträge gleich bleiben, wurde sie also nicht in Gebrauch genommen;
3. löscht es sie oder verschiebt sie weiter in deinen Sicherungsordner.

Hat sich unterwegs etwas geändert oder geht etwas schief, kommt die Datei sofort dorthin zurück, wo sie war, und InstallerClean prüft erneut, bevor es weitermacht. Es liegt immer nur eine Datei nicht an ihrem Platz, und nur zwischen Schritt 2 und 3. InstallerClean setzt während seiner Arbeit nicht die Sperre, die Windows Installer selbst verwendet; eine Installation, die in der Zwischenzeit startet, wird also nicht aufgehalten: InstallerClean bemerkt sie beim nächsten Nachsehen, legt jede Datei zurück, die es gerade herausgenommen hat, und wartet.

**Es hält den PC wach, solange ein Verschieben oder Löschen läuft.** Es bittet Windows, den PC nicht von selbst in den Energiesparmodus wechseln zu lassen, und zieht diese Bitte zurück, wenn der Lauf endet. Der Bildschirm kann sich weiterhin ausschalten, und das Zuklappen des Deckels oder „Energie sparen“ versetzt den PC trotzdem in den Energiesparmodus.

**Verschieben ist eine Sicherung, die du zurücklegen kannst.** Bevor es anfängt, prüft InstallerClean den Sicherungsordner: ein vollständiger Pfad, nicht in `C:\Windows\Installer` oder einem Windows-Systemordner, ein Ort, an den es eine Datei schreiben und sie zurücklesen kann, mit Platz für die Dateien, wenn sie auf ein anderes Laufwerk gehen. Auf demselben Laufwerk ist ein Verschieben ein Umbenennen, der Platz kommt also erst zurück, wenn du die Sicherung löschst. Auf ein anderes Laufwerk kopiert es jede Datei, prüft, dass die Kopie vollständig ist und auf dem Datenträger liegt, und entfernt erst dann das Original. Enthält der Sicherungsordner schon eine Datei desselben Namens, ersetzt es nichts: Es lässt beide, wo sie sind, und nennt diese Datei, damit jede Datei, die es verschiebt, unter ihrem eigenen Namen zurückgelegt werden kann. Sollte eine spätere Installation, ein Update oder eine Reparatur je eine davon brauchen, legst du die Dateien wieder nach `C:\Windows\Installer` zurück.

### Wenn ein Verschieben oder Löschen abgebrochen wird

Fällt der Strom aus, wird die App geschlossen oder lässt Windows eine Datei nicht zurück, kann eine Datei im temporären Ordner von InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, zurückbleiben. Windows Installer kann eine Datei dort nicht verwenden und braucht sie womöglich noch, lösche sie also nicht. InstallerClean legt sie zurück:

- beim nächsten Scan, bevor es etwas aufführt;
- beim nächsten Start oder bei der nächsten Anmeldung, über eine geplante Aufgabe, die jedes Verschieben oder Löschen nach Möglichkeit anlegt, ob du InstallerClean noch einmal öffnest oder nicht. Die Aufgabe wird entfernt, sobald nichts mehr zurückzulegen ist, oder nach 30 Tagen;
- wenn InstallerClean deinstalliert wird.

Das Zurücklegen ersetzt nichts. Kann eine Datei nicht zurück, sagt InstallerClean, welche Datei es ist, warum sie dort liegt und wie du sie selbst zurückverschiebst.

## Download

Drei Varianten, wähle eine:

- **Portable** (`InstallerClean-portable.exe`): eine einzige Datei. Keine Installation, kein Deinstallationsprogramm: Doppelklick, und sie läuft. Heb die Datei für das nächste Mal irgendwo auf oder lösche sie, wenn du fertig bist.
- **Setup** (`InstallerClean-3.9.0-setup.exe`): ein normaler Windows-Installer. Legt einen Eintrag im Startmenü und ein Deinstallationsprogramm an. Unter den Programmen einsortiert, damit du es in sechs Monaten leicht wiederfindest oder auch öfter ausführen kannst, wenn du viel Software installierst und wieder deinstallierst.
- **CLI** (`installerclean-cli.exe`): die Befehlszeilenversion allein, eine einzige Datei. Keine Installation, kein Deinstallationsprogramm. Leg sie auf einem Client ab, führe einen Scan oder ein Aufräumen aus, lösche sie. Gedacht für Skripte, geplante Aufgaben und Massenbereitstellung, wenn du die Vorgänge ohne Desktop-App auf dem Client willst. Argumente und Exit-Codes stehen unter [Befehlszeile](#befehlszeile).

Der Dateiname des Setups trägt seine Versionsnummer, sodass eine heruntergeladene Kopie sagt, was sie ist. Das Befehlszeilenprogramm behält seinen schlichten Namen `installerclean-cli.exe`, damit geplante Aufgaben und Skripte, die darauf zeigen, über Updates hinweg weiter funktionieren.

Lade es von der [Releases-Seite](../../releases/latest) herunter und führe es aus. Es ist unsigniert, daher zeigt Windows eine Warnung „Unbekannter Herausgeber“; die [FAQ](#unknown-publisher) erklären, was du siehst und warum es unbedenklich ist.

Die App scannt beim Start automatisch. Sieh dir die Ergebnisse an und klicke dann auf **Verschieben** oder **Endgültig löschen**.

Oder installiere über [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Oder installiere über [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Oder installiere über [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Den Download selbst prüfen

InstallerClean ist unsigniert. Das kannst du prüfen, bevor du es ausführst:

- Der SHA-256-Hash jedes Downloads steht auf seiner Release-Seite.
- VirusTotal: Jeder Build wird vor der Veröffentlichung gescannt, und die Release-Seite enthält für jeden Download das vollständige Ergebnis jeder einzelnen Engine.
- Der Quellcode liegt hier auf [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Die Dienste für Scan, Abfrage, Verschieben, Löschen, Einstellungen und ausstehenden Neustart sind durch eine automatisierte Testsuite abgedeckt, die bei jedem Push auf `main` und bei jedem Pull Request unter Windows läuft, und das CI-Badge oben auf dieser Seite zeigt das Ergebnis.
- Release-Builds sind deterministisch: Derselbe Quellcode, dasselbe SDK und dieselben Publish-Optionen ergeben dieselben Bytes, und eine Version lässt sich nur taggen, wenn jede Build-Eingabe zum Quellcode an diesem Tag passt. Du kannst also den Tag auschecken, selbst bauen und die Hashes mit den veröffentlichten vergleichen. Die Release-Notes jeder Version enthalten, was du dafür brauchst: die SDK-Version, mit der gebaut wurde, und die Publish-Optionen für jeden Download, der nicht mit den Standardwerten gebaut wurde. Das Setup wird von Inno Setup kompiliert statt vom SDK, um seinen Hash nachzubilden, braucht es also zusätzlich dieselbe Inno-Setup-Version und einen Build über `scripts/compile-setup.ps1`, das jeder Datei, die das Setup packt, Datum und Uhrzeit des Commits gibt.
- <!-- downloads-start -->163.000+<!-- downloads-end --> Downloads über GitHub, MajorGeeks und Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) testet jede Einreichung in einer virtuellen Maschine und listet sie nur, wenn sie die Prüfung besteht.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Von MajorGeeks als 100 % sauber zertifiziert" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) hat es geprüft und als frei von Spyware, Adware und Viren zertifiziert.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia-Auszeichnung „100 % kostenlos“, zertifiziert ohne Spyware, ohne Adware und ohne Viren" width="190"></a>

## FAQ

<a id="admin"></a>

**Warum verlangt es Administratorrechte?** Aus zwei Gründen. `C:\Windows\Installer` kann jeder lesen, ändern kann es aber nur ein Administrator: Dateien dort zu verschieben oder zu löschen und den temporären Ordner von InstallerClean darin anzulegen, braucht Administratorrechte. Und ein Administrator darf Windows nach Programmen fragen, die unter jedem beliebigen Konto auf dem Rechner installiert sind, ein Nicht-Administrator nicht: Führst du es ohne diese Rechte aus, sagt Windows ausgerechnet in der Prüfung, die darüber entscheidet, ob eine Datei noch gebraucht wird, ein Programm sei nicht installiert, obwohl es das ist.

<a id="unknown-publisher"></a>

**Warum sagt Windows „Unbekannter Herausgeber“?** InstallerClean ist nicht codesigniert, und Windows markiert aus dem Internet heruntergeladene Dateien; deshalb zeigt SmartScreen beim ersten Start meist „Der Computer wurde durch Windows geschützt“ und gibt den Herausgeber als unbekannt an. Ein kostenpflichtiges Signaturzertifikat kostet jedes Jahr Geld, und ich halte die App lieber kostenlos, als für eines zu zahlen; deshalb habe ich mich bei der SignPath Foundation beworben, die Open-Source-Software umsonst signiert, und InstallerClean ist angenommen worden (siehe [Richtlinie zur Codesignierung](#richtlinie-zur-codesignierung)). Das Zertifikat ist noch nicht ausgestellt, klicke also vorerst auf **Weitere Informationen** und dann auf **Trotzdem ausführen**. Das ist unbedenklich: Der Quellcode ist öffentlich, und jede Version hat VirusTotal-Links und SHA-256-Hashes, die du vorher prüfen kannst.

**Funktioniert es unter Windows 7 oder 8?** Nein. Es braucht Windows 10 Version 1607 oder neuer oder Windows 11. Das Setup verweigert die Installation auf allem Älteren, und die portable Variante und die Befehlszeile sagen das und beenden sich.

## Befehlszeile

`installerclean-cli.exe` ist die Befehlszeilenversion: derselbe Scan, dasselbe Verschieben und Löschen, kein Fenster. Sie wartet, bis sie fertig ist, bevor sie zurückkehrt, ein Skript oder eine geplante Aufgabe kann also auf sie warten.

### Optionen

| Option | Was sie tut | Akzeptiert auch |
|---|---|---|
| `/s` | Nur scannen. Listet auf, was entfernt würde, mit Name, Größe und Grund für jede Datei. Entfernt nichts. | |
| `/d` | Scannen, noch einmal prüfen und die nicht benötigten Dateien anschließend endgültig löschen. | |
| `/m` | Scannen, noch einmal prüfen und sie anschließend in den in der GUI gespeicherten Ordner verschieben. | |
| `/m PFAD` | Scannen, noch einmal prüfen und sie anschließend nach `PFAD` verschieben, ein vollständiger Pfad außerhalb von `C:\Windows\Installer` und der Windows-Systemordner. Setz ihn in Anführungszeichen, wenn ein Leerzeichen darin vorkommt. | |
| `--help` | Die Verwendung ausgeben und mit `0` beenden. | `/?`, `-h` |
| `--version` | Die Version ausgeben und mit `0` beenden. | `-v` |
| `--notices` | Die Hinweise und Lizenzen der in InstallerClean enthaltenen Werke Dritter ausgeben und mit `0` beenden. | |

Bei den Optionen ist die Groß- und Kleinschreibung egal, `/S` und `/D` funktionieren also genauso wie `/s` und `/d`. Nur eine dieser Optionen pro Lauf: Sie lassen sich nicht kombinieren, und nach `/s` und `/d` folgt kein Pfad. `/noupdate` lässt sich zu jeder davon hinzufügen, davor oder danach ([Bevor du es in ein Skript einbaust](#bevor-du-es-in-ein-skript-einbaust)).

Jeder Lauf, der scannt, `/s` eingeschlossen, legt zuerst jede Installer-Datei zurück, die ein abgebrochenes Verschieben oder Löschen im temporären Ordner von InstallerClean zurückgelassen hat, wo Windows es zulässt, und sagt das. `/d` und `/m` prüfen dann jede Datei noch einmal, bevor sie handeln, wie es das Fenster tut ([Wie es funktioniert](#wie-es-funktioniert)).

Ohne Argument ausgeführt gibt das Programm die Verwendung aus und beendet sich mit `1`, sodass eine geplante Aufgabe, die ihre Option verliert, sichtbar fehlschlägt, statt stillschweigend nichts zu tun. Kennt es eine Option nicht, gibt es eine Fehlerzeile aus, dann die Verwendung, und beendet sich ebenfalls mit `1`. Ein Verschiebepfad, der ein Leerzeichen enthält und nicht in Anführungszeichen steht, wird genauso zurückgewiesen, statt stillschweigend abgeschnitten zu werden, und die Meldung sagt dir, dass du ihn in Anführungszeichen setzen sollst.

### Exit-Codes

Das sind die Codes, die das Programm selbst in `--help` dokumentiert:

| Code | Bedeutung |
|---|---|
| `0` | Erfolg. Der Lauf hat erledigt, was verlangt war, und nichts ist fehlgeschlagen. |
| `1` | Nichts verarbeitet. Der Lauf ist fehlgeschlagen oder wurde verweigert. |
| `2` | Teilweise. Einiges verarbeitet, anderes nicht, ein Strg+C mittendrin eingeschlossen, oder Windows Installer, der nach einigen erledigten Dateien 30 Minuten lang beschäftigt blieb. |
| `75` | Vorübergehend. Etwas, das sich von selbst erledigt, hat den Lauf blockiert, bevor etwas verarbeitet wurde: das Fenster oder ein anderer InstallerClean-Lauf, der die Sperre hält, Windows Installer, der 30 Minuten lang beschäftigt blieb, seine Einträge, die sich bei jeder Prüfung ändern, oder eine Änderung am Ordner, die auf einen Neustart wartet. Die ausgegebene Meldung nennt den Grund. |
| `130` | Mit Strg+C abgebrochen, bevor etwas verarbeitet wurde. |

`1` deckt eine Verweigerung ebenso ab wie einen Fehlschlag, und eine Verweigerung ist kein Fehler: ein Ziel, das schlicht voll ist, oder ein Registrierungswert, den die App nicht lesen konnte, bevor sie irgendetwas angefasst hat, landen beide hier. `0` heißt, dass nichts fehlgeschlagen ist, nicht, dass nichts übrig ist: `--help`, `--version` und ein reiner Scan beenden sich alle mit `0`, ob der Scan nun achtundsechzig Dateien gefunden hat oder keine, und eine Datei, die die Prüfung vor dem Handeln nicht mehr bestätigt, wird unangetastet gelassen und gemeldet und nicht als Fehlschlag gezählt.

### Das Ereignisprotokoll

Jeder Scan, jedes Löschen und jedes Verschieben schreibt einen Ergebniseintrag ins Anwendungsprotokoll und kann einen oder mehrere Hinweise danebensetzen. Die Ereignis-ID ist stabil und für die maschinelle Auswertung gedacht, ein RMM kann also nach der Nummer filtern, ohne Text auszuwerten:

| ID | Bedeutung |
|---|---|
| `1000` | Erfolg |
| `1002` | Teilweise |
| `2000` | Übersprungen, vorübergehend |
| `4000` | Schwerer Fehler |
| `3000` | Hinweis: Der Scan konnte nicht jedes installierte Produkt erfassen |
| `3001` | Hinweis: Dateien, die Windows erwartet, fehlen im Ordner |
| `3002` | Hinweis: Dateien, bei denen sich InstallerClean nicht sicher sein konnte, wurden unangetastet gelassen |
| `3003` | Hinweis: Ersetzte Dateien, bei denen sich InstallerClean nicht sicher sein konnte, wurden unangetastet gelassen |
| `3004` | Hinweis: Der Scan oder eine Prüfung vor oder während eines Verschiebens oder Löschens hat aufgehört, auf ein Laufwerk oder eine Freigabe zu warten, und die Dateien unangetastet gelassen, die er noch dagegen prüfen musste |
| `3005` | Hinweis: Das Befehlszeilenprogramm hat eine neuere Version gefunden und führt den Befehl damit aus |
| `3006` | Hinweis: Das Befehlszeilenprogramm konnte sich nicht auf eine neuere Version aktualisieren, und warum |
| `3007` | Hinweis: Eine neuere Version von InstallerClean wurde nicht anstelle der Kopie installiert, die aktualisiert wird |
| `3008` | Hinweis: Dateien, die ein früheres Verschieben oder Löschen im temporären Ordner von InstallerClean zurückgelassen hatte, wurden in den Installer-Ordner zurückgelegt |
| `3009` | Hinweis: Dateien, die ein früheres Verschieben oder Löschen im temporären Ordner von InstallerClean zurückgelassen hatte, konnten noch nicht zurückgelegt werden |
| `3010` | Hinweis: InstallerClean hat seine Einstellungen, seinen Bericht oder sein Absturzprotokoll nicht gespeichert, weil sein Ordner oder der NoFaff-Ordner, der ihn enthält, eine Junction oder ein symbolischer Link ist |

Der 3000er-Bereich ist ein Hinweis und kein Ergebnis eines Laufs, und er zählt auch nicht als eines, mit einer Ausnahme: Ein Lauf, der abgebrochen wird, nachdem sein Update fehlgeschlagen ist, schreibt sein `3006` als einzigen Eintrag. Das Fenster der App und die geplante Aufgabe, die Dateien zurücklegt, schreiben ebenfalls `3008` und `3009`, das Fenster kann `3010` schreiben wie die Befehlszeile, und die neuere Version, die ein Update von einem der beiden startet, schreibt `3007`. Der Eintragstyp ist Informationen, wenn beim Lauf nichts schiefgegangen ist, und Warnung, wenn doch, `4000` eingeschlossen: Auf der Stufe Fehler wird nichts geschrieben. **Das Ereignisprotokoll ist immer auf Englisch**, ganz gleich, welche Anzeigesprache der Rechner hat, ein grep auf eine bekannte Formulierung hat also ein festes Ziel. Übersetzt ist die Konsole: Sie richtet sich nach der Sprache des Rechners und schreibt Größen und Datumsangaben in den Formaten seiner Region.

### Beispiele

Eine Bestandsaufnahme in eine Datei schreiben, ohne etwas zu ändern:

```
installerclean-cli /s > audit.txt
```

Monatliches Verschieben nach `D:\InstallerBackup`, mit der CLI abgelegt in `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

Die Aufgabe blockiert, bis der Lauf fertig ist, und hält den Exit-Code als „Letztes Ausführungsergebnis“ fest, ein RMM kann sich also an den Codes oben orientieren.

Aus PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Erledigt, nichts fehlgeschlagen' }
    2       { 'Teilweise, Ausgabe prüfen' }
    75      { 'Blockiert, später erneut versuchen' }
    default { "Fehlgeschlagen ($LASTEXITCODE)" }
}
```

### Bevor du es in ein Skript einbaust

- **Alte Updates für neue Installationen.** Beziehen deine PCs Updates über WSUS oder einen gemeinsamen Installationspunkt, lies zuerst [diesen Hinweis](#sysadmins).
- **Es braucht erhöhte Rechte.** Alles daran, `/s` eingeschlossen. Startest du es aus einer Eingabeaufforderung ohne erhöhte Rechte, verweigert Windows den Start und gibt deiner Shell `740` zurück.
- **Der in der GUI gespeicherte Ordner gilt pro Benutzer.** Eine Aufgabe, die als SYSTEM oder unter einem Dienstkonto läuft, sieht ihn nicht, solche Läufe müssen also `/m PFAD` übergeben.
- **SYSTEM erreicht das Netzwerk als Computerkonto**, ein Ziel wie `\\server\freigabe` braucht also Rechte für dieses Konto.
- **Es aktualisiert sich selbst.** Bevor es scannt, fragt es bei GitHub nach einer neueren Version und lädt sie, wo es eine gibt, herunter und führt den Befehl damit aus. Ist niemand an einer Konsole, den man fragen könnte (eine geplante Aufgabe oder umgeleitete Ausgabe), aktualisiert es ohne Nachfrage. Füge `/noupdate` hinzu, um die vorhandene Version zu behalten, oder schalte die automatische Update-Prüfung im Fenster „Über“ für das Konto aus, unter dem die Aufgabe läuft.
- **`/d` und `/m` warten auf Windows Installer.** Ist er beschäftigt (eine Installation läuft oder ist nicht abgeschlossen, oder sein Dienst läuft danach noch), warten sie, vor der ersten Datei und noch einmal, wann immer er während des Laufs beschäftigt wird. Bleibt er 30 Minuten ohne Pause beschäftigt, bricht der Lauf ab: mit `75`, wenn noch keine Datei versucht worden war, mit `1`, wenn eine Datei fehlgeschlagen und keine erledigt worden war, mit `2`, wenn schon einige Dateien erledigt waren. Auf eine Änderung am Ordner, die auf einen Neustart wartet, wird nicht gewartet: Der Lauf beendet sich sofort mit `75`. Gib einer geplanten Aufgabe oder einem RMM-Job ein Zeitlimit von deutlich mehr als 30 Minuten.
- **`/s` läuft neben der Desktop-App.** Es setzt nicht die rechnerweite Sperre, du kannst also scannen, während die App offen ist. Legt gerade ein anderer InstallerClean-Lauf Dateien zurück, wartet `/s` bis zu eine Minute darauf und scannt dann so oder so. `/d` und `/m` setzen die Sperre und beenden sich sofort mit `75`, wenn das Fenster der App offen ist oder ein anderer InstallerClean-Lauf oder das Deinstallationsprogramm sie hält.
- **Alles geht an stdout**, Fehler eingeschlossen, sobald es gestartet ist. Orientiere dich am Exit-Code, statt den Text auszuwerten. Die Verweigerungen auf einem PC, auf dem es nicht laufen kann (Windows 10 älter als Version 1607 oder kein .NET Framework 4.8), und die für eine daneben abgelegte Konfigurationsdatei gehen an stderr und beenden sich mit `1`.
- **Verschieben verweigert, statt umzubenennen.** Liegt am Ziel schon eine Datei dieses Namens, bleibt diese Datei im Cache und wird in der Ausgabe genannt, und der Rest des Stapels wird trotzdem verschoben. Ein Lauf, bei dem jede Datei kollidiert, verarbeitet nichts und beendet sich mit `1`.
- **Den Sicherungsordner leert nichts.** `/m` legt immer nur dazu. Ausräumen musst du ihn selbst.
- **`taskkill /pid` ist kein sauberer Abbruch.** Der nächste Lauf holt sich die Einzelinstanz-Sperre zurück. Ein Lauf, der beendet wird, während eine Datei im temporären Ordner von InstallerClean liegt, lässt sie dort, bis der nächste Scan oder der nächste Start sie zurücklegt.
- **Der erste Lauf registriert eine Ereignisquelle**, unter `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Lass sie dort: Die Ereignisanzeige liest die Beschreibung eines Eintrags über seine Quelle, sie zu entfernen macht also aus jedem Eintrag, den das Programm schon geschrieben hat, einen Fehler wegen unbekannter Quelle.

### Warum `installerclean-cli` und nicht `installerclean.exe`

`InstallerClean.exe` ist das Fenster und ignoriert Befehlszeilenargumente. `installerclean-cli.exe` ist ein echter Konsolenprozess, blockiert also die Eingabeaufforderung, bis er fertig ist, und lässt sich umleiten und durch eine Pipe schicken wie alles andere. Das Setup installiert beide. Der Portable-Download enthält nur die GUI; lade `installerclean-cli.exe` einzeln von der [Releases-Seite](../../releases/latest) herunter, wenn du die Befehlszeile ohne das Fenster willst.

<a id="sysadmins"></a>
### Wenn du PCs über WSUS oder einen gemeinsamen Installationspunkt verwaltest

*Beziehen deine PCs ihre Updates nur von Windows Update oder von den Updatern der Programme selbst, bist du nicht gemeint: Die geben einem Programm das neueste Update, und das neueste funktioniert.*

**Was passieren könnte.** InstallerClean prüft beim Scan die Programme auf dem PC. Ein Programm, das danach installiert oder neu installiert wird, könnte, wenn es dann ein altes Update bekommt, das ein neueres ersetzt hatte, bei der Installation scheitern, weil die Kopie dieses alten Updates, die Windows aufbewahrt hatte, weg ist. Beteiligt sind nur Dateien, die als „Ersetzt“ aufgeführt sind. Herbeigeführt wurde es bisher nur mit Testprogrammen, die eigens dafür gebaut waren, und niemand hat es gemeldet.

**Ob du gemeint bist.** Ja, wenn neue Installationen auf deinen PCs ihre Updates von einem Ort beziehen, der noch ältere, ersetzte vorhält:

- ein gemeinsamer Installationspunkt mit einem Updates-Ordner (Office 2007, 2010, 2013 und 2016 lassen sich so einrichten);
- WSUS oder Configuration Manager, mit weiterhin genehmigten ersetzten Updates;
- ein Skript oder Paket, das eine feste Liste von `.msp`-Updates installiert;
- eine alte Update-Datei, die von Hand auf ein Programm angewendet wird, das nach dem Aufräumen installiert wurde.

**Was zu tun ist.** Eines davon:

- Nimm zuerst die alten, ersetzten Updates aus dem Installationsordner, den WSUS-Genehmigungen oder der Update-Liste, behalte nur die aktuellen, und führe dann InstallerClean aus. WSUS lässt dich ersetzte Updates ablehnen, Configuration Manager lässt sie nach einer festgelegten Zeit ablaufen, und für Office 2013 und 2016 führt Microsoft die neuesten Updates auf;
- oder nutze Verschieben und behalte die Sicherung: Scheitert dann eine Installation, lege die Dateien wieder nach `C:\Windows\Installer` zurück und führe die Installation erneut aus;
- oder nutze InstallerClean auf diesen PCs nicht.

## Barrierefreiheit

InstallerClean ist so gebaut, dass es vollständig mit der Tastatur und mit einem Screenreader bedienbar ist.

- **Durchgehend per Tastatur bedienbar.** Alles, was die App tut, ist über die Tastatur erreichbar, und die Spalten der Detailfenster lassen sich ebenfalls per Tastatur sortieren, nichts davon erfordert eine Maus. Die Schaltflächen in der Titelleiste verhalten sich wie die von Windows und sind über Alt+Leertaste oder Alt+F4 erreichbar. Der Tastaturfokus bleibt sichtbar, wo immer er landet.
- **Sprachausgabe und Sprachzugriff.** Jedes Element ist beschriftet, und das sichtbare Wort auf einer Schaltfläche ist das Wort, das sie per Sprache auslöst. Wenn ein Verschieben oder Löschen abgeschlossen ist, wird das Ergebnis vorgelesen.
- **Zum Lesen gemacht.** Der Text erfüllt im gesamten dunklen Design die Kontrastanforderungen nach WCAG AA.

Wenn dir dabei etwas im Weg steht, [erstelle ein Issue](../../issues). Ein Barrierefreiheitsproblem behandle ich als Bug.

## Richtlinie zur Codesignierung

InstallerClean ist von der [SignPath Foundation](https://signpath.org) für die kostenlose Codesignierung angenommen worden, einem Programm, das Open-Source-Software signiert, damit sie nicht mehr von einem unbekannten Herausgeber auf deinem Rechner landet. Das Zertifikat selbst ist noch nicht ausgestellt, die Downloads hier sind heute also unsigniert und Windows warnt vor ihnen.

Sobald es ausgestellt ist, enthält jede Version die Zeile, um die SignPath bittet: „free code signing provided by SignPath.io, certificate by SignPath Foundation“. Das Zertifikat gehört der Stiftung und nicht mir, denn ein Zertifikat muss auf eine juristische Person ausgestellt werden, und ein Ein-Personen-Projekt ist keine. Das heißt nicht, dass InstallerClean ihnen gehört oder dass sie über die Signierung hinaus etwas damit zu tun hätten.

**Rollen.** InstallerClean wird von einer einzigen Person gepflegt. Wer committet und wer reviewt, also wer Code ins Projekt bringen darf: ich. Wer genehmigt, also wer die Signierung einer Version autorisieren darf: ich.

## Datenschutz

Wenn InstallerClean auf einem PC seinen ersten Lauf abschließt, zeigt der Ergebnisbildschirm ein Kästchen „Anonymen Bericht senden“, und der Bericht wird gesendet, sobald du diesen Bildschirm schließt, es sei denn, du entfernst das Häkchen. In seltenen Fällen bietet ein späterer Lauf einen einzigen Folgebericht an, damit ich sehen kann, ob sich Dateien, die der erste Lauf unangetastet lassen musste, beim zweiten Mal aufräumen ließen. Der Bericht sagt, was der Scan gefunden hat, was er unangetastet gelassen hat und warum, ob du verschoben oder gelöscht hast, wie viel das freigegeben hat, wie lange es gedauert hat und was fehlgeschlagen ist, dazu die Version der App, die Sprache, in der du sie liest, die Sprache, auf die Windows eingestellt ist, deine Windows-Version und einen für den Bericht erzeugten Zufallscode, damit er nur einmal gezählt wird, wenn er mehrmals gesendet wird. Keine Dateinamen, keine Ordnernamen, kein Kontoname, nichts, was deinen Rechner identifiziert, und nichts, womit sich zwei Berichte einander zuordnen ließen. Das kleine „i“ neben dem Kästchen listet auf, was der Bericht enthält, und „Genau sehen, was gesendet wird“ zeigt dir den Bericht selbst. Aus den Berichten entsteht das Diagramm oben auf dieser Seite, sodass jeder sehen kann, wie viel Platz die Leute tatsächlich zurückgewinnen. Außerdem erfahre ich daraus, ob die App auch auf anderen Rechnern als meinem eigenen funktioniert und was sie dort unangetastet lässt.

Keine Werbung. Die einzigen weiteren Verbindungen sind eine Versionsprüfung beim Start der App (eine Anfrage an GitHub, die du im Fenster „Über“ abschalten kannst) und Schaltflächen, die zu GitHub und zu einer Seite führen, auf der du spenden kannst, wenn dir danach ist. Die vollständige [Datenschutzerklärung](PRIVACY.md) (auf Englisch).

## Was es nicht tut

- WinSxS (`C:\Windows\WinSxS`) ist ein anderer Ordner mit anderen Regeln. Dafür führe `Dism /Online /Cleanup-Image /StartComponentCleanup` in einer Eingabeaufforderung mit erhöhten Rechten aus.
- Kein Hintergrunddienst und kein automatisches Aufräumen. Die App läuft nur, wenn du sie startest. Wird ein Verschieben oder Löschen abgebrochen, legt eine Startaufgabe die Dateien zurück und verschwindet dann.
- Sie verändert weder deine installierten Programme noch die Windows-Installer-Datenbank, sondern liest sie nur. Sie schreibt zwei Dinge in die Registrierung: die einmalige Registrierung der Ereignisquelle, durch die ihre Einträge im Windows-Ereignisprotokoll erscheinen können, angelegt von dem Teil, der als Erstes einen Eintrag schreibt (dem Befehlszeilenprogramm, der App oder der geplanten Aufgabe, die Dateien zurücklegt), und einen Wert, der festhält, dass der PC seinen ersten Lauf hatte, damit der erste anonyme Bericht nur einmal angeboten wird.
- Von sich aus stellt sie zwei Arten von Verbindungen her: beim Start eine kurze Abfrage der Releases-Seite von GitHub, um zu sehen, ob es eine neuere Version gibt, was du im Fenster „Über“ abschalten kannst, und einen anonymen Bericht vom ersten abgeschlossenen Lauf eines PCs, in seltenen Fällen dazu einen Folgebericht (Zahlen zum Lauf, nichts, was dich oder deine Dateien benennt), es sei denn, du entfernst das Häkchen in seinem Kästchen. Alles andere passiert nur, wenn du es ihr sagst: Links zur GitHub-Dokumentation und zu einer Spendenseite, die sich in deinem Browser öffnen, wenn du sie anklickst.
- Keine Symbolleisten, keine gebündelte Software, keine Adware.

## Alternativen

Wenn du schon einmal nach diesem Ordner gesucht hast, ist das Tool, auf das du am ehesten gestoßen bist, [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Es hat diese Aufgabe als Erstes übernommen und sie ein Jahrzehnt lang erledigt, bevor es InstallerClean gab, es läuft immer noch gut, und ohne PatchCleaner gäbe es InstallerClean nicht.

Ich habe InstallerClean entwickelt, weil PatchCleaner Closed Source ist, seit März 2016 kein Update mehr bekommen hat und Adobe-Dateien standardmäßig ausschließt. Dieser Ausschluss hat einen guten Grund, und HomeDev hat ihn damals in den Release-Notes klar benannt:

> *„In früheren Versionen gibt es ein bekanntes Problem, bei dem PatchCleaner Patches von Adobe Acrobat Reader fälschlich als nicht benötigt einstuft. Adobe macht beim automatischen Aktualisieren etwas Proprietäres, sodass sich die automatischen Updates von Adobe Reader nicht mehr erfolgreich installieren lassen, wenn PatchCleaner die ‚verwaisten‘ Patches aus dem Installer-Verzeichnis entfernt.“*
>
> [Release-Notes von PatchCleaner, Version 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (aus dem Englischen übersetzt)

Der Filter, der damit eingeführt wurde, sucht das Wort „Acrobat“ in den Metadaten einer Datei und in ihrer Signatur. Auf den Rechnern, auf denen Acrobat der größte Übeltäter ist, kann darin der meiste Platz stecken:

> *„Ich habe PatchCleaner heruntergeladen, um die verwaisten `.msp`-Dateien zu löschen, aber das würde anscheinend nur 250 MB Platz freigeben. 29 GB der Dateien sind ‚durch Filter ausgeschlossen‘, PatchCleaner scheint also nicht zu helfen.“*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (aus dem Englischen übersetzt)

Der Unterschied zwischen den beiden Tools liegt hier darin, was jedes von Windows erfragt, und nicht in einer unterschiedlichen Meinung über Adobe. Die Liste, die Windows über die *angewendeten* Patches eines Produkts führt, lässt die aus, die ein neuerer Patch ersetzt hat; ein Tool, das diese Liste liest, begegnet der Datei eines ersetzten Patches deshalb als einer Datei, die von nichts beansprucht wird, genau wie jeder anderen. Erst der Ausschlussfilter fängt die Adobe-Dateien anhand ihres Namens ab. InstallerClean fragt Windows stattdessen nach dem Zustand eines Patches, ein ersetzter Patch kommt also schon als solcher gekennzeichnet an, und was mit ihm geschieht, entscheidet sich daran, was Windows über ihn vermerkt hat, und nicht daran, was sein Name sagt. Die beiden im Vergleich:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Zuletzt aktualisiert | 2026 (aktiv) | 3. März 2016 |
| Quellcode | Open Source (Apache 2.0) | Closed Source |
| Laufzeit | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | Windows-Installer-API in `msi.dll` (im Prozess) | Windows Installer COM (außerhalb des Prozesses, über VBScript) |
| Ersetzte Patches | Aus den Patch-Einträgen von Windows Installer erkannt | Nicht von unbeanspruchten Dateien unterschieden |
| Adobe-Dateien | Ersetzte Patches werden erkannt und gekennzeichnet | Durch einen Namensfilter ausgeschlossen, standardmäßig an |

> **Eine Anmerkung zu `Win32_Product`:** Der verbreitete, aber fehlerhafte Ansatz zum Auflisten installierter Produkte ist `Win32_Product` (WMI), der bei der Aufzählung [bei jedem Produkt MSI-Reparaturvorgänge auslöst](https://gregramsey.net/2012/02/20/win32_product-is-evil/). Sowohl InstallerClean als auch PatchCleaner vermeiden ihn. InstallerClean ruft die Windows-Installer-API in `msi.dll` auf; PatchCleaner führt ein Hilfsskript aus, das das COM-Objekt von Windows Installer nutzt. Dieses Skript heißt `WMIProducts.vbs`, was etwas anderes vermuten lässt, aber die Datei ist Microsofts eigenes Beispielskript mit einer Änderung, und sie fragt Windows Installer statt WMI. Irreführend ist allein der Name.

<a id="recovery"></a>
## Wenn dir doch eine Datei aus `C:\Windows\Installer` fehlt

Fehlt dir tatsächlich eine Datei aus diesem Ordner, läuft das Programm, zu dem sie gehörte, weiterhin normal. Aber wenn du versuchst, dieses Programm zu aktualisieren oder zu deinstallieren, wird das wahrscheinlich fehlschlagen. Windows sucht die Datei, findet sie nicht, und der Schritt bricht ab.

InstallerClean führt eine Datei nur dann als bedenkenlos löschbar auf, wenn sie nicht gebraucht wird, aber es erkennt durchaus, wenn eine Datei fehlt, und kennzeichnet jede fehlende, die es findet, mit einem Warndreieck und einem Link hierher. So versuchst du, das Programm zu reparieren:

- Finde die Versionsnummer deines installierten Programms heraus (Einstellungen, Apps, Installierte Apps)
- Lade den Installer **für genau diese Version** beim Hersteller herunter. Ein neuerer funktioniert nicht, und vorher zu deinstallieren auch nicht: Beide müssen das Installierte entfernen, bevor sie weitermachen können, und genau dieses Entfernen ist der Schritt, der die fehlende Datei braucht.
- Führe diesen Installer aus
- Das sollte die Datei wiederherstellen und deine Einstellungen unangetastet lassen. Klicke in InstallerClean auf **Neu scannen**, und die Warnung ist weg, wenn es geklappt hat.

Microsoft garantiert allerdings nicht, dass das funktioniert. Was folgt, ist Microsofts eigene, ausführlichere Darstellung:

<details>
<summary>Microsofts ausführlichere Darstellung</summary>

*Die folgenden Microsoft-Zitate stehen im englischen Original.*

Vollständige Anleitung: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Es zeigt sich möglicherweise nicht sofort:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Die Dateien sind pro Rechner einzigartig, du kannst also keine von einem anderen PC kopieren:*
> "Missing files cannot be copied between computers because the files are unique."

*Wenn du eine Sicherung hast, die vor dem Verschwinden der Datei angelegt wurde, nennt Microsoft vier Wege, in dieser Reihenfolge:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Und der Haken an allen vieren. Es geht um eine Systemsicherung und nicht um einen Ordner, in den du selbst Dateien verschoben hast: Die kannst du einfach zurückkopieren und bestätigst dabei die Administrator-Abfrage, die Windows beim Kopieren in den Ordner zeigt.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Die empfohlene Wiederherstellung und ihre nüchternen Grenzen:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Falls InstallerClean je der Grund dafür ist, dass eine Datei fehlt, will ich das wissen. [Erstelle ein Issue](../../issues), und ich behebe es.

## Voraussetzungen

- Windows 10 (Version 1607 / Build 14393 oder neuer) oder Windows 11
- .NET Framework 4.8, das Windows 10 seit Version 1903 enthält und Windows 11 schon immer. Fehlt es unter einem früheren Windows 10, sagen das Setup und die App es und verlinken auf den Download von Microsoft.
- 64-Bit-Windows. Das Setup lässt sich auf 32-Bit-Windows nicht installieren und sagt dir das.
- Administratorrechte, für das Setup und für die App (nur ein Administrator kann `C:\Windows\Installer` ändern)

Die Varianten Setup, Portable und CLI findest du unter [Download](#download).

## Aus dem Quellcode kompilieren

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Führe die Tests aus:

```
dotnet test src/InstallerClean.Tests/
```

## Mitwirken

Einen Bug gefunden oder einen Vorschlag? [Erstelle ein Issue](../../issues) oder starte eine [Diskussion](../../discussions). Pull Requests sind willkommen. Bitte führe `dotnet test` aus, bevor du etwas einreichst.

Die App, der Installer, die Befehlszeile und dieses README gibt es in 17 Sprachen, und es gibt zusätzlich ein arabisches README. Für die App, den Installer und die Befehlszeile haben coolvitto und RijckAlex das Japanische und das Niederländische vollständig beigesteuert, und das Italienische ist meine eigene Maschinenübersetzung, von bovirus korrigiert und freigegeben, alle drei Muttersprachler; der Rest sind meine eigenen Maschinenübersetzungen. Alle READMEs stammen von mir, in jeder Sprache. Ich habe viel Mühe hineingesteckt, aber perfekt werden sie nicht sein, und ich habe mich entschieden, sie so zu veröffentlichen, wie sie sind, statt sie zurückzuhalten, bis ein Muttersprachler jedes einzelne prüfen konnte. Wenn du Englisch und eine dieser Sprachen sprichst und dir etwas auffällt, das sich verbessern lässt, freue ich mich über einen Hinweis, in einem [Issue](../../issues/new?template=translation_review.md), einem Pull Request oder einer [Diskussion](../../discussions).

## Das Projekt unterstützen

Wenn InstallerClean bei dir Platz schafft und du gerade großzügig gestimmt bist, freue ich mich sehr über eine [kleine Spende](https://nofaff.netlify.app/support). In der App gibt es eine ❤️-Schaltfläche, die auf dieselbe Seite führt. Jeder Betrag wird dankbar angenommen. Vielen Dank an alle, die bisher gespendet haben. Es war eine Menge Arbeit, und ich freue mich, dass sie sich gelohnt hat.

## Sternverlauf

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Liniendiagramm der GitHub-Sterne von InstallerClean im Zeitverlauf" src="docs/star-history-light.svg" width="800" />
</picture>

## Lizenz

[Apache 2.0](LICENSE)

InstallerClean enthält Schriften, Symbole und Code aus anderen Projekten, jeweils unter eigener Lizenz, alle aufgeführt in [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Jeder Download enthält den Text dieser Datei: Die App zeigt ihn im Fenster „Über“ an, und `installerclean-cli --notices` gibt ihn aus.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Viel Spaß!
