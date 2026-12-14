# InstallerClean in Deutsch (German)

The text of InstallerClean's interface and command-line tool in English on the left, with the German translation beside it, grouped by where each line appears in the app. It is here so someone who really knows German can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.de.resx`](../../src/InstallerClean.Core/Resources/Strings.de.resx), so do not edit it by hand. The German translation itself lives in [`gen-strings-de.mjs`](../../scripts/translations/gen-strings-de.mjs).

Where German needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Deutsch |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Über |
| Files left alone | Unangetastete Dateien |
| Unneeded files that are safe to delete | Nicht benötigte Dateien, die bedenkenlos gelöscht werden können |
| The anonymous report | Der anonyme Bericht |
| InstallerClean couldn't read the report. | InstallerClean konnte den Bericht nicht lesen. |
| Third-party notices | Hinweise zu Drittanbietern |

## Section headings

| English | Deutsch |
| --- | --- |
| PATCHES | PATCHES |
| PRODUCT DETAILS | PRODUKTDETAILS |
| BACKUP FOLDER | SICHERUNGSORDNER |
| SAY THANKS | DANKE SAGEN |

## Buttons and actions

| English | Deutsch |
| --- | --- |
| _About | _Über |
| Copy | Kopieren |
| Cut | Ausschneiden |
| Paste | Einfügen |
| Select all | Alles auswählen |
| _Browse... | _Durchsuchen... |
| _Cancel | _Abbrechen |
| Carry on _without it | Ohne _Warten fortfahren |
| Check for _updates | Nach _Updates suchen |
| _Close | _Schließen |
| _Close without tipping | _Ohne Trinkgeld schließen |
| _Delete permanently | Endgültig _löschen |
| _Done | _Fertig |
| Details | Details |
| _Leave a tip | _Trinkgeld geben |
| Leave a tip | Trinkgeld geben |
| _Leave a tip | _Trinkgeld geben |
| Leave a _star on GitHub | Einen Stern auf _GitHub hinterlassen |
| Apache 2.0 licence | Apache-2.0-Lizenz |
| _Move | _Verschieben |
| Path to folder if you move rather than delete. | Pfad zum Ordner, falls du verschiebst statt zu löschen. |
| _Re-scan | _Neu scannen |

## About window

| English | Deutsch |
| --- | --- |
| Guide and FAQ | Anleitung und FAQ |
| What's new in this version | Neuigkeiten in dieser Version |
| Report a problem | Ein Problem melden |
| Third-party notices | Hinweise zu Drittanbietern |
| Check for updates automatically | Automatisch nach Updates suchen |

## Field labels

| English | Deutsch |
| --- | --- |
| Reason | Grund |
| Author | Autor |
| Application | Anwendung |
| Title | Titel |
| Subject | Betreff |
| Keywords | Schlüsselwörter |
| Signing certificate | Signaturzertifikat |
| File size | Dateigröße |
| Comment | Kommentar |
| Product name | Produktname |
| File | Datei |
| Size | Größe |
| Patches | Patches |
| (unknown) | (unbekannt) |
| (no program) | (kein Programm) |
| (patches only) | (nur Patches) |
| missing | fehlt |

## Status and progress

| English | Deutsch |
| --- | --- |
| Scanning... | Scannen... |
| Cancelling... | Wird abgebrochen... |
| Starting scan... | Scan wird gestartet... |
| Asking Windows about installed software... | Windows wird nach installierter Software gefragt... |
| Scanning installer cache folder... | Installer-Cache-Ordner wird gescannt... |
| Checking registry for additional packages... | Registrierung wird nach weiteren Paketen durchsucht... |
| Matching files against installed programs... | Dateien werden mit den installierten Programmen abgeglichen... |
| {0} of {1} | {0} von {1} |
| Checking remaining files... | Übrige Dateien werden geprüft... |
| Waiting for drive {0} to respond... | Warten auf eine Antwort von Laufwerk {0}... |
| Waiting for {0} to respond... | Warten auf eine Antwort von {0}... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Warten, bis InstallerClean das Zurücklegen von Dateien aus einem früheren Verschieben oder Löschen abgeschlossen hat... |
| Any file InstallerClean can't check without it will be left alone. | Jede Datei, deren Prüfung davon abhängt, bleibt unangetastet. |
| Scan complete ({0}) | Scan abgeschlossen ({0}) |
| Found {0} {1} you can safely delete. | {0} {1} gefunden, die du bedenkenlos löschen kannst. |
| Preparing destination folder... | Zielordner wird vorbereitet... |
| Moving unneeded files... | Nicht benötigte Dateien werden verschoben... |
| Deleting unneeded files... | Nicht benötigte Dateien werden gelöscht... |
| Waiting for Windows Installer to finish... | Warten, bis Windows Installer fertig ist... |
| Waiting for Windows Installer to stop... | Warten, bis Windows Installer beendet ist... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer läuft auf diesem PC noch. Meist beendet er sich innerhalb weniger Minuten von selbst, und InstallerClean macht dann weiter. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Wenn Windows Update gerade Updates installiert, lass es fertig werden. Wenn ein Setup-Fenster eines Programms geöffnet ist, führe die Installation zu Ende oder schließe das Fenster. |
| Or cancel, and try again later. | Oder brich ab und versuche es später erneut. |
| Waiting so far: {0} | Bisherige Wartezeit: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Warten auf eine Installation, die nicht abgeschlossen wurde. Wenn gerade nichts installiert wird, brich ab und starte Windows neu. |
| Checking the remaining files again... | Die verbleibenden Dateien werden erneut geprüft... |
| Move cancelled. {0} of {1} {2} processed. | Verschieben abgebrochen. {0} von {1} {2} verarbeitet. |
| Delete cancelled. {0} of {1} {2} processed. | Löschen abgebrochen. {0} von {1} {2} verarbeitet. |
| {0}. Details are in {1}. | {0}. Details in {1}. |
| {0}. The crash log could not be written. | {0}. Das Absturzprotokoll konnte nicht geschrieben werden. |
| {0}. Details are in {1}. | {0}. Details in {1}. |
| {0}. The crash log could not be written. | {0}. Das Absturzprotokoll konnte nicht geschrieben werden. |
| Access denied. Windows refused the scan. | Zugriff verweigert. Windows hat den Scan abgelehnt. |
| Scan stopped. | Scan gestoppt. |
| Scan cancelled. | Scan abgebrochen. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean konnte seine gespeicherten Einstellungen diesmal nicht lesen, deshalb werden dein Sicherungsordner und deine anderen Auswahlen nicht angezeigt. Schließe InstallerClean und öffne es erneut, um sie zurückzubekommen. |
| Ready | Bereit |
| Scan failed ({0}). Details in {1}. | Scan fehlgeschlagen ({0}). Details in {1}. |
| Scan failed ({0}). The crash log could not be written. | Scan fehlgeschlagen ({0}). Das Absturzprotokoll konnte nicht geschrieben werden. |

## Main screen text

| English | Deutsch |
| --- | --- |
| Any unneeded files below are safe to delete. | Alle nicht benötigten Dateien unten kannst du bedenkenlos löschen. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Sie liegen in {InstallerFolder}. InstallerClean fragt Windows nach jedem installierten Programm: Eine Datei wird als bedenkenlos löschbar aufgeführt, wenn kein Programm sie beansprucht ({0}) oder wenn ein neuerer Patch sie ersetzt hat und kein Programm auf sie zurückgehen könnte ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Verschiebe sie in einen Sicherungsordner deiner Wahl und lösche diesen Ordner, sobald du dich überzeugt hast, dass deine Programme sich weiterhin wie gewohnt aktualisieren und deinstallieren lassen. Wenn du sie zurück nach {InstallerFolder} legst, ist alles wieder da. Oder lösche sie jetzt endgültig. |
| Nothing scanned yet. | Noch nichts gescannt. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Klicke auf „Neu scannen“, um {InstallerFolder} nach Installer-Dateien zu durchsuchen, die kein Programm mehr braucht. |
| Nothing to show until the next scan. | Nichts anzuzeigen bis zum nächsten Scan. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | Der Scan, der nach „Verschieben“ oder „Löschen“ läuft, wurde nicht abgeschlossen, deshalb kann keine Liste angezeigt werden. Klicke auf „Neu scannen“, um {InstallerFolder} erneut zu scannen. |
| What stopped it is recorded in {0}. | Was ihn gestoppt hat, ist in {0} festgehalten. |
| These files can't be cleaned up right now. | Diese Dateien können gerade nicht aufgeräumt werden. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Etwas nutzt gerade Windows Installer, etwa Windows Update oder ein Programm, das installiert oder entfernt wird. Verschieben und Löschen pausieren, solange das läuft, damit InstallerClean {InstallerFolder} erst anfasst, wenn das fertig ist. Danach wähle Neu scannen, und sie sind wieder da. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows hat InstallerClean die Berechtigung verweigert zu prüfen, ob Windows Installer beschäftigt ist, deshalb pausieren Verschieben und Löschen, und InstallerClean fasst {InstallerFolder} nicht an. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. Verweigert Windows es dann immer noch, ist das kein Rechner, den InstallerClean aufräumen kann. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean konnte nicht prüfen, ob Windows Installer beschäftigt ist, deshalb pausieren Verschieben und Löschen, und InstallerClean fasst {InstallerFolder} nicht an. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. Kann es dann immer noch nicht prüfen, ist das kein Rechner, den InstallerClean aufräumen kann. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean konnte nicht prüfen, ob Windows Installer beschäftigt ist, weil Windows einen Fehler gemeldet hat: {0} (Fehler {1}). Verschieben und Löschen pausieren, und InstallerClean fasst {InstallerFolder} nicht an. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. Kann es dann immer noch nicht prüfen, ist das kein Rechner, den InstallerClean aufräumen kann. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer läuft noch. Das tut er einige Minuten lang, nachdem ein Programm installiert, aktualisiert oder entfernt wurde, und so lange, wie das Fenster eines Installationsprogramms geöffnet bleibt. Solange er läuft, verschiebt oder löscht InstallerClean nichts. Schließe alle Installationsprogramme, die du geöffnet hast, warte ein paar Minuten und klicke dann auf „Neu scannen“. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Eine frühere Installation über Windows Installer ist noch nicht abgeschlossen, deshalb pausieren Verschieben und Löschen, und InstallerClean fasst {InstallerFolder} nicht an. Starte Windows neu. Eine Installation, die auf einen Neustart wartet, wird nach dem Neustart fortgesetzt, und wenn du InstallerClean das nächste Mal startest, prüft es erneut. Falls diese Meldung wieder erscheint, führe das Setup des Programms, das installiert oder entfernt werden sollte, erneut aus, dann bietet Windows Installer an, die nicht abgeschlossene Installation rückgängig zu machen. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | In Windows wartet eine Änderung an {InstallerFolder} auf den nächsten Neustart, deshalb pausieren Verschieben und Löschen. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | In Windows wartet eine Dateiänderung auf den nächsten Neustart, und InstallerClean kann nicht erkennen, welche Dateien sie betrifft. Damit lässt sich nicht ausschließen, dass sie in {InstallerFolder} liegen. Verschieben und Löschen pausieren. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean konnte eine der Windows-Einstellungen nicht lesen, die es prüft, bevor es {InstallerFolder} anfasst, und kann deshalb nicht erkennen, ob Windows Installer beschäftigt ist oder noch Arbeit hat, die auf einen Neustart wartet. Verschieben und Löschen pausieren. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. Lässt sich die Einstellung dann immer noch nicht lesen, ist das kein Rechner, den InstallerClean aufräumen kann. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer hat noch etwas Unerledigtes, deshalb pausieren Verschieben und Löschen, und InstallerClean fasst {InstallerFolder} nicht an. Sobald das erledigt ist, wähle Neu scannen, und sie sind wieder da. |
| Select a file to view details. | Wähle eine Datei, um Details anzuzeigen. |
| Select a product to view details. | Wähle ein Produkt, um Details anzuzeigen. |
| No metadata available. | Keine Metadaten verfügbar. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Diese Installationsdatei fehlt. Das macht im Moment keine Probleme und wird auch keine machen, bis du eines Tages das zugehörige Programm aktualisieren oder deinstallieren willst. Dieser Schritt kann dann fehlschlagen, weil Windows nach dieser Datei sucht und sie nicht findet.<br><br>Um sie zurückzuholen, brauchst du das Installationsprogramm genau der Version, die du bereits hast. Hol es beim Hersteller des Programms und führe es über deiner vorhandenen Installation aus. Eine neuere Version reicht nicht: Sie müsste zuerst die vorhandene entfernen, und genau dieser Schritt braucht diese Datei. Vorher zu deinstallieren funktioniert aus demselben Grund ebenfalls nicht. Das sollte die Datei wiederherstellen und deine Einstellungen unangetastet lassen, garantiert wird es von Microsoft aber nicht. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | Das README [erklärt diesen Ordner], und wie sich eine Datei wiederherstellen lässt, mit Microsofts eigenen Worten. |
| (none) | (keine) |

## Reasons a file is unneeded

| English | Deutsch |
| --- | --- |
| Orphaned | Verwaist |
| Superseded | Ersetzt |
| Obsoleted | Veraltet |

## Completion screen

| English | Deutsch |
| --- | --- |
| All clean | Alles sauber |
| Nothing to clean up in {InstallerFolder} | Nichts aufzuräumen in {InstallerFolder} |
| Scanned {0} {1} in {2} | {0} {1} in {2} gescannt |
| No files can be deleted | Keine Datei kann gelöscht werden |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Eine Datei ({2}) wurde unangetastet gelassen, weil Windows anzeigt, dass sie sich nach dem Start des Scans geändert hat. Falls gerade etwas installiert oder aktualisiert wurde, scanne erneut, sobald das fertig ist. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) wurden unangetastet gelassen, weil Windows anzeigt, dass sie sich nach dem Start des Scans geändert haben. Falls gerade etwas installiert oder aktualisiert wurde, scanne erneut, sobald das fertig ist. |
| Delete that folder when you're satisfied all is well. | Lösche diesen Ordner, sobald du dich überzeugt hast, dass alles in Ordnung ist. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Lösche diesen Ordner, sobald du dich überzeugt hast, dass alles in Ordnung ist. Erst dann wird der Speicherplatz tatsächlich frei. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Du kannst die überzählige Kopie einer Installer-Datei löschen, die InstallerClean in deinem Sicherungsordner zurückgelassen hat: {0}<br>Die Datei selbst wurde nicht verschoben und liegt noch in {InstallerFolder}. Windows hat InstallerClean die Kopie nicht löschen lassen. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Du kannst die überzähligen Kopien von Installer-Dateien löschen, die InstallerClean in deinem Sicherungsordner zurückgelassen hat: {0}<br>Die Dateien selbst wurden nicht verschoben und liegen noch in {InstallerFolder}. Windows hat InstallerClean die Kopien nicht löschen lassen. |
| {0} freed | {0} freigegeben |
| {0} moved | {0} verschoben |
| Nothing was moved | Nichts verschoben |
| Nothing was deleted | Nichts gelöscht |
| {0} file could not be moved. | {0} Datei konnte nicht verschoben werden. |
| {0} files could not be moved. | {0} Dateien konnten nicht verschoben werden. |
| {0} file could not be deleted. | {0} Datei konnte nicht gelöscht werden. |
| {0} files could not be deleted. | {0} Dateien konnten nicht gelöscht werden. |
| {0} {1} moved to: {2} | {0} {1} verschoben nach: {2} |
| {0} {1} moved to: {2} | {0} {1} verschoben nach: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} Datei unangetastet. Der Scan hat sie als bedenkenlos löschbar aufgeführt, aber die abschließende Prüfung vor dem Verschieben oder Löschen konnte das nicht bestätigen. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} Dateien unangetastet. Der Scan hat sie als bedenkenlos löschbar aufgeführt, aber die abschließende Prüfung vor dem Verschieben oder Löschen konnte das nicht bestätigen. |
| Moved {0} of {1} {2} to {3} before you cancelled. | {0} von {1} {2} nach {3} verschoben, bevor du abgebrochen hast. |
| Permanently deleted {0} of {1} {2} before you cancelled. | {0} von {1} {2} endgültig gelöscht, bevor du abgebrochen hast. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Das lässt sich leicht rückgängig machen. Verschiebe sie zurück nach {InstallerFolder}, und alles ist wieder wie vorher. |
| {0} {1} permanently deleted | {0} {1} endgültig gelöscht |
| {0} {1} permanently deleted | {0} {1} endgültig gelöscht |
| Any tip is much appreciated | Über jedes Trinkgeld freue ich mich sehr |
| Send _anonymous report | _Anonymen Bericht senden |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Dies ist ein Folgebericht zum ersten Bericht dieses PCs. Beim ersten Durchlauf mussten einige Dateien unangetastet bleiben, weil Windows Installer möglicherweise beschäftigt war oder noch Arbeit auf einen Neustart wartete. Dieser Bericht zeigt, wie der heutige Durchlauf verlaufen ist, damit ich sehen kann, ob sich diese Dateien diesmal aufräumen ließen. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Der Bericht fügt dein Ergebnis zu [diesem Diagramm] auf GitHub hinzu, das zeigt, wie viel Speicherplatz Menschen mit InstallerClean freigeben. Außerdem enthält er diese technischen Angaben, die mir helfen, Fehler zu finden: |
| How much space was freed, and how many files were moved or deleted | Wie viel Speicherplatz freigegeben und wie viele Dateien verschoben oder gelöscht wurden |
| How long the scan took, and how long a Move or Delete took and whether it finished | Wie lange der Scan gedauert hat und wie lange das Verschieben oder Löschen gedauert hat und ob es abgeschlossen wurde |
| How many files were left alone, and why | Wie viele Dateien unangetastet blieben und warum |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Welches Windows du hast und auf welche Sprache es eingestellt ist, und welche Version von InstallerClean du ausgeführt hast |
| Anything that went wrong | Alles, was schiefgegangen ist |
| How many files your first run left alone, and why (only in a rare follow-up report) | Wie viele Dateien beim ersten Durchlauf unangetastet blieben und warum (nur in einem seltenen Folgebericht) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Ein zufälliger Code, der für diesen Bericht erzeugt wird, damit er nur einmal gezählt wird, wenn er mehr als einmal gesendet wird |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Abgesehen von diesem Code ist jede dieser Angaben eine Zahl oder eine Bezeichnung. Nichts im Bericht nennt dich, deinen PC, deine Dateien oder deine Programme, und ich sehe deine IP-Adresse nie. |
| See exactly what's sent | Genau sehen, was gesendet wird |

## Summaries and counts

| English | Deutsch |
| --- | --- |
| {0} file left alone | {0} Datei unangetastet |
| {0} files left alone | {0} Dateien unangetastet |
| {0} unneeded file to clean up | {0} nicht benötigte Datei zum Aufräumen |
| {0} unneeded files to clean up | {0} nicht benötigte Dateien zum Aufräumen |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows hat einen Eintrag für {0} Datei, die nicht in {InstallerFolder} liegt: {1}. Im Alltag macht das keine Probleme, aber ein Update oder eine Deinstallation dieses Programms kann fehlschlagen. Unter Details steht, was zu tun ist. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows hat Einträge für {0} Dateien, die nicht in {InstallerFolder} liegen: {1}. Im Alltag macht das keine Probleme, aber ein Update oder eine Deinstallation dieser Programme kann fehlschlagen. Unter Details steht, was zu tun ist. |
| {0} other program | {0} weiteres Programm |
| {0} other programs | {0} weitere Programme |
| {0} file with no program named in the records | {0} Datei, zu der die Einträge kein Programm nennen |
| {0} files with no program named in the records | {0} Dateien, zu denen die Einträge kein Programm nennen |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean hat aufgehört, auf Laufwerk {0} zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne dieses Laufwerk nicht prüfen konnte. Klicke auf „Neu scannen“, sobald es wieder normal reagiert. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean hat aufgehört, auf {0} zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne diesen Ort nicht prüfen konnte. Klicke auf „Neu scannen“, sobald der Zugriff darauf wieder normal funktioniert. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean hat aufgehört, auf mehrere Laufwerke oder Freigaben ({0}) zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne sie nicht prüfen konnte. Klicke auf „Neu scannen“, sobald sie wieder normal reagieren. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Windows Installer war beschäftigt, als der Scan begann, zum Beispiel mit Windows Update oder einem Programm, das installiert oder entfernt wurde, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Klicke auf „Neu scannen“, sobald Windows Installer fertig ist. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Als der Scan begann, war eine frühere Installation über Windows Installer noch nicht abgeschlossen, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Installation abgeschlossen ist. Starte Windows neu. Eine Installation, die auf einen Neustart wartet, wird nach dem Neustart fortgesetzt, und wenn du InstallerClean das nächste Mal startest, prüft es erneut. Falls diese Meldung wieder erscheint, führe das Setup des Programms, das installiert oder entfernt werden sollte, erneut aus, dann bietet Windows Installer an, die nicht abgeschlossene Installation rückgängig zu machen. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, wartete in Windows eine Änderung an {InstallerFolder} auf den nächsten Neustart, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Änderung vorgenommen wurde. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, wartete in Windows eine Dateiänderung auf den nächsten Neustart, und InstallerClean konnte nicht erkennen, welche Dateien sie betrifft, deshalb hat es die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Änderung vorgenommen wurde. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, verweigerte Windows InstallerClean die Berechtigung zu prüfen, ob Windows Installer beschäftigt war, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, konnte InstallerClean eine Windows-Einstellung, die es prüft, nicht lesen und deshalb nicht erkennen, ob Windows Installer beschäftigt war oder noch Arbeit hatte, die auf einen Neustart wartete. Es hat die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, konnte InstallerClean nicht prüfen, ob Windows Installer beschäftigt war, deshalb hat es die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Als der Scan begann, konnte InstallerClean nicht prüfen, ob Windows Installer beschäftigt war. Windows hat einen Fehler gemeldet: {0} (Fehler {1}). InstallerClean hat die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu. Wenn du InstallerClean das nächste Mal startest, prüft es erneut. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Als der Scan begann, hatte Windows Installer noch etwas Unerledigtes, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn das erledigt ist. Klicke auf „Neu scannen“, sobald das erledigt ist. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | Die Uhr dieses PCs ist während des Scans zurückgesprungen oder nachgegangen. Deshalb hat InstallerClean die Dateien unangetastet gelassen, bei denen es nicht erkennen konnte, ob sie gerade erst hinzugefügt oder geändert worden waren. Klicke auf „Neu scannen“. |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean konnte diese Installer-Datei nicht in {InstallerFolder} zurücklegen: {0}<br>Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite. Ein früheres Verschieben oder Löschen hat diese Datei dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.<br>Du kannst sie selbst wieder in {InstallerFolder} verschieben. Wenn Windows meldet, dass dort bereits eine Datei mit demselben Namen vorhanden ist, wähle „Diese Datei überspringen“. InstallerClean versucht außerdem bei jedem Scan, sie zurückzulegen. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean konnte diese Installer-Dateien nicht in {InstallerFolder} zurücklegen: {0}<br>Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite. Ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch, um ein Programm zu reparieren, zu ändern oder zu entfernen.<br>Du kannst sie selbst wieder in {InstallerFolder} verschieben. Wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wähle „Diese Dateien überspringen“. InstallerClean versucht außerdem bei jedem Scan, sie zurückzulegen. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean konnte das Zurücklegen der Installer-Dateien nicht abschließen, die ein früheres Verschieben oder Löschen in seinem temporären Ordner in {InstallerFolder} beiseitegelegt hatte. Es versucht es bei jedem Scan erneut. |
| {0} of {1} {2} | {0} von {1} {2} |
| {0} unneeded {1} ({2}) | {0} nicht benötigte {1} ({2}) |
| {0} file left alone ({1}) | {0} Datei unangetastet ({1}) |
| {0} files left alone ({1}) | {0} Dateien unangetastet ({1}) |
| {0} missing | {0} fehlt |
| {0} missing | {0} fehlen |

## Confirmation dialogs

| English | Deutsch |
| --- | --- |
| Move {0} {1} ({2})? | {0} {1} verschieben ({2})? |
| This file will be moved to: | Diese Datei wird verschoben nach: |
| These files will be moved to: | Diese Dateien werden verschoben nach: |
| Delete {0} {1} ({2})? | {0} {1} löschen ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Diese Datei wird endgültig gelöscht. Das ist unbedenklich, aber wenn du eine Sicherung möchtest, nimm stattdessen Verschieben. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Diese Dateien werden endgültig gelöscht. Das ist unbedenklich, aber wenn du eine Sicherung möchtest, nimm stattdessen Verschieben. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Dieser Ordner liegt auf demselben Laufwerk, der Platz kommt also erst zurück, wenn du ihn löschst. Wähle stattdessen einen Ordner auf einem anderen Laufwerk, wenn du den Platz sofort haben willst. |

## Error messages

| English | Deutsch |
| --- | --- |
| This is also recorded in {0}. | Das wird auch in {0} festgehalten. |
| Access denied | Zugriff verweigert |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows hat InstallerClean den Zugriff verweigert, deshalb hat es abgebrochen. Es wurde nichts entfernt.<br><br>InstallerClean lief bereits als Administrator, es noch einmal so zu starten hilft also nicht. Windows sagt nicht genauer, was den Zugriff verweigert hat, es gibt also nichts Bestimmtes, das du versuchen könntest. |
| InstallerClean stopped | InstallerClean gestoppt |
| Scan failed | Scan fehlgeschlagen |
| Nothing has been removed. | Es wurde nichts entfernt. |
| No file has been listed as safe to delete and nothing has been removed. | Es wurde keine Datei als bedenkenlos löschbar aufgeführt und nichts entfernt. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Einige Einträge von Windows Installer auf diesem PC konnten nicht gelesen werden, deshalb kann InstallerClean nicht feststellen, welche Dateien in {InstallerFolder} noch benötigt werden, und hat abgebrochen. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer hat es InstallerClean verweigert, die installierte Software aufzulisten. InstallerClean lief bereits als Administrator, es erneut als Administrator auszuführen ändert also nichts. Ohne diese Liste lässt sich nicht sicher sagen, welche zwischengespeicherten Dateien noch gebraucht werden, deshalb hat InstallerClean abgebrochen. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer konnte InstallerClean keine lesbare Liste der installierten Programme geben: Es hat {1} {2} gelesen, dann kam ein Eintrag unlesbar zurück (Fehlercode {0}). Statt mit einer nur teilweise gelesenen Liste zu arbeiten, hat InstallerClean abgebrochen. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer hat das Ende der Liste der installierten Programme nie signalisiert: InstallerClean hat {2} {3} gelesen und dann nach {0} Einträgen aufgegeben (letzter Fehlercode {1}). Einer Liste ohne Ende ist nicht zu trauen, deshalb hat InstallerClean abgebrochen. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer hat das Ende der Patch-Liste eines Programms nie signalisiert: InstallerClean hat {2} {3} gelesen und dann nach {0} Einträgen aufgegeben (letzter Fehlercode {1}). Einer Liste ohne Ende ist nicht zu trauen, deshalb hat InstallerClean abgebrochen. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean konnte die Windows-Installer-Einträge nicht mit dem Inhalt von {InstallerFolder} abgleichen. Fast nichts, worauf die Einträge zeigen, ist tatsächlich da, und fast nichts, was da ist, wird von einem Eintrag benannt, deshalb ließ sich für keine Datei zeigen, dass sie nicht benötigt wird. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean konnte die Windows-Installer-Einträge nicht mit dem Inhalt von {InstallerFolder} abgleichen. Der Ordner enthält Dateien, aber kein einziger Eintrag zeigt auf irgendetwas darin, deshalb ließ sich für keine Datei zeigen, dass sie nicht benötigt wird. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean kann {InstallerFolder} auf diesem PC nicht scannen. Windows meldet diesen Ordner als {0}, und InstallerClean scannt nur einen Installer-Ordner, den Windows unter seinem eigenen Pfad meldet. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows meldet, dass {InstallerFolder} auf diesem PC nicht existiert, deshalb hat InstallerClean abgebrochen. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows hat einen Fehler gemeldet, als InstallerClean versuchte, die Dateien in {InstallerFolder} aufzulisten, deshalb konnte es keine vollständige Liste erhalten und hat abgebrochen. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean konnte nicht genug von den Einträgen von Windows Installer lesen, um sicher zu sein, was noch gebraucht wird: Die Liste der installierten Programme kam unvollständig zurück, und dieselben Einträge direkt aus der Registrierung zu lesen führte ebenfalls zu Fehlern. Eine Datei könnte allein deshalb verwaist wirken, weil der Eintrag, der sie nennt, zu den unlesbaren gehörte, deshalb hat InstallerClean abgebrochen. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean konnte Windows nicht dazu bringen, den echten Pfad von {InstallerFolder} aufzulösen, deshalb ließ sich für keine Datei zeigen, dass sie darin liegt, und keine wurde als bedenkenlos löschbar aufgeführt. Dieser Scan hat nichts gefunden, weil diese Prüfung fehlschlug, nicht weil der Ordner sauber ist. |
| Invalid destination | Ungültiges Ziel |
| Move stopped | Verschieben gestoppt |
| Delete stopped | Löschen gestoppt |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean hat angehalten, weil sich die Einträge von Windows Installer ständig geändert haben, während es die Dateien prüfte. Das passiert, während Programme installiert oder aktualisiert werden. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean hat angehalten, weil Windows ihm nicht erlaubt hat, die Registrierungsschlüssel zu überwachen, in denen Windows Installer seine Einträge speichert. Daher kann es nicht erkennen, ob sie sich ändern, während es arbeitet. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean konnte einen Ordner, den es in {InstallerFolder} braucht, nicht anlegen (Windows-Fehler {0}), deshalb hat es nichts verschoben oder gelöscht. Versuche es erneut. Falls das immer wieder passiert, sag mir bitte über „Ein Problem melden“ unter „Über“ Bescheid und nenne dabei die Fehlernummer. |
| Couldn't use that backup folder | Sicherungsordner nicht verwendbar |
| Move failed | Verschieben fehlgeschlagen |
| Delete failed | Löschen fehlgeschlagen |
| Setting not saved | Einstellung nicht gespeichert |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Die Änderung konnte nicht gespeichert werden. Beim nächsten Start verwendet InstallerClean wieder die vorherige Einstellung. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | Die Sprache wurde nicht geändert, weil InstallerClean die Einstellung nicht speichern konnte. |
| The destination cannot be inside the Windows Installer folder. | Das Ziel darf nicht im Windows-Installer-Ordner liegen. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Das Ziel {0} liegt unterhalb eines Windows-Systemordners. Wähle einen Pfad außerhalb von %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% und %ProgramData%. |
| Not enough space | Nicht genügend Speicherplatz |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Unter {0} ist zu wenig Platz<br><br>Benötigt: {1}<br>Verfügbar: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Du hast keine Berechtigung, in {0} zu schreiben.<br>Versuch einen Ordner in deinem Benutzerprofil oder auf einem Laufwerk, das dir gehört. |
| The path {0} is too long for Windows. Pick a shorter path. | Der Pfad {0} ist zu lang für Windows. Wähle einen kürzeren Pfad. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Der Ordner {0} existiert nicht und konnte nicht erstellt werden. Prüfe den Laufwerkbuchstaben oder den Netzwerkpfad. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows kann nicht in {0} schreiben.<br>Details in {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows kann nicht in {0} schreiben. Das Absturzprotokoll konnte nicht geschrieben werden. |
| Cannot write to {0}.<br>Details in {1}. | Schreiben in {0} nicht möglich.<br>Details in {1}. |
| Cannot write to {0}. The crash log could not be written. | Schreiben in {0} nicht möglich. Das Absturzprotokoll konnte nicht geschrieben werden. |
| File no longer exists. | Die Datei existiert nicht mehr. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean konnte diese Datei nicht verschieben, weil Windows es seine eigene frühere Kopie nicht aus dem Sicherungsordner entfernen ließ. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean konnte diese Dateien nicht verschieben, weil Windows es seine eigenen früheren Kopien nicht aus dem Sicherungsordner entfernen ließ. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Diese Datei ist auf eine besondere Weise gespeichert, die InstallerClean nicht anrührt, deshalb wurde sie unangetastet gelassen. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Diese Dateien sind auf eine besondere Weise gespeichert, die InstallerClean nicht anrührt, deshalb wurden sie unangetastet gelassen. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Diese Datei liegt nicht direkt im Windows-Installer-Ordner und wurde deshalb unangetastet gelassen. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Diese Dateien liegen nicht direkt im Windows-Installer-Ordner und wurden deshalb unangetastet gelassen. |
| Windows refused InstallerClean access, so this file was left in place. | Windows hat InstallerClean den Zugriff verweigert, deshalb wurde diese Datei an ihrem Platz belassen. |
| Windows refused InstallerClean access, so these files were left in place. | Windows hat InstallerClean den Zugriff verweigert, deshalb wurden diese Dateien an ihrem Platz belassen. |
| Another program is using this file, so it was left in place. Try again later. | Ein anderes Programm verwendet diese Datei, deshalb wurde sie an ihrem Platz belassen. Versuche es später erneut. |
| Another program is using these files, so they were left in place. Try again later. | Ein anderes Programm verwendet diese Dateien, deshalb wurden sie an ihrem Platz belassen. Versuche es später erneut. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Diese Datei hat sich immer wieder geändert, während InstallerClean mit ihr gearbeitet hat, deshalb wurde sie an ihrem Platz belassen. Versuche es später erneut. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Diese Dateien haben sich immer wieder geändert, während InstallerClean mit ihnen gearbeitet hat, deshalb wurden sie an ihrem Platz belassen. Versuche es später erneut. |
| Reading or writing this file failed, so it was left in place. | Das Lesen oder Schreiben dieser Datei ist fehlgeschlagen, deshalb wurde sie an ihrem Platz belassen. |
| Reading or writing these files failed, so they were left in place. | Das Lesen oder Schreiben dieser Dateien ist fehlgeschlagen, deshalb wurden sie an ihrem Platz belassen. |
| Something unexpected went wrong with this file, so it was left in place. | Bei dieser Datei ist etwas Unerwartetes schiefgelaufen, deshalb wurde sie an ihrem Platz belassen. |
| Something unexpected went wrong with these files, so they were left in place. | Bei diesen Dateien ist etwas Unerwartetes schiefgelaufen, deshalb wurden sie an ihrem Platz belassen. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean hat diese Datei für eine letzte Prüfung beiseitegelegt, und Windows hat nicht zugelassen, dass es sie zurücklegt. Sie liegt in {0}. Der nächste Scan versucht es erneut. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Das Verschieben von Dateien in den Windows-Installer-Ordner wird abgelehnt (Ziel: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Der Sicherungsordner muss ein vollständiger Pfad zu einem Ordner sein, beginnend mit einem Laufwerksbuchstaben oder einer Netzwerkfreigabe (zum Beispiel D:\Backup oder \\server\backup). InstallerClean kann diesen hier nicht verwenden: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean konnte den Sicherungsordner nicht mehr bestätigen und hat deshalb angehalten. Prüfe {0}, dann Neu scannen und noch einmal versuchen. |
| Cannot write to {0}. | Schreiben in {0} nicht möglich. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Du kannst Dateien in {0} speichern, aber nicht wieder öffnen, deshalb verschiebt InstallerClean keine Dateien dorthin. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} führt über einen Link zu {1}, und Windows lässt InstallerClean solche Links im Moment nicht verwenden. Wähle stattdessen {1} als Sicherungsordner. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} verläuft über einen Link, und Windows lässt InstallerClean solche Links im Moment nicht verwenden. Schließe InstallerClean, öffne es erneut und wähle den Ordner noch einmal, oder wähle einen Ordner, der nicht hinter einem Link liegt. |
| A file called '{0}' is already in the backup folder. | Eine Datei namens '{0}' liegt bereits im Sicherungsordner. |

## Update check

| English | Deutsch |
| --- | --- |
| Check for updates | Nach Updates suchen |
| Checking... | Wird geprüft... |
| Up to date. | Auf dem neuesten Stand. |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} ist verfügbar. Du hast {1}. |
| It's strongly recommended to use the latest version. | Es wird dringend empfohlen, die neueste Version zu verwenden. |
| Download it from GitHub | Von GitHub herunterladen |
| Download .NET Framework 4.8 from Microsoft | .NET Framework 4.8 von Microsoft herunterladen |
| Update now | Jetzt aktualisieren |
| InstallerClean will close, update, then open and scan again. | InstallerClean wird geschlossen, aktualisiert, wieder geöffnet und scannt dann erneut. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Diese Kopie wurde mit Scoop installiert. Um sie zu aktualisieren, schließe InstallerClean und führe Folgendes aus: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Diese Kopie wurde mit Scoop für alle Benutzer installiert. Um sie zu aktualisieren, schließe InstallerClean, öffne ein Terminal als Administrator und führe Folgendes aus: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Diese Version benötigt .NET Framework 4.8. Installiere es von Microsoft, starte den PC neu und öffne dann InstallerClean, um zu aktualisieren. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} kann nicht automatisch installiert werden. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean kann nicht feststellen, ob es mit seinem Setup installiert wurde, und kann sich deshalb nicht selbst aktualisieren. |
| Copied | Kopiert |
| Couldn't copy it. Select the command and copy it yourself. | Kopieren nicht möglich. Markiere den Befehl und kopiere ihn selbst. |
| _Continue without updating | _Ohne Aktualisierung fortfahren |
| Downloading InstallerClean {0}... | InstallerClean {0} wird heruntergeladen... |
| Checking the download... | Download wird geprüft... |
| The update couldn't be downloaded. | Das Update konnte nicht heruntergeladen werden. |
| The update couldn't be installed. | Das Update konnte nicht installiert werden. |
| What's new | Neuigkeiten |
| Couldn't reach GitHub. Check your internet connection and try again. | GitHub war nicht erreichbar. Prüfe deine Internetverbindung und versuch es erneut. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Die Update-Prüfung hat statt der Releases-Seite von GitHub einen Fehler erhalten. Versuch es später erneut oder öffne [die Releases-Seite] in deinem Browser. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Die Update-Prüfung konnte der Antwort von GitHub nicht entnehmen, welche Version die neueste ist. Versuch es später erneut oder öffne [die Releases-Seite] in deinem Browser. |
| The check timed out. Your connection to GitHub may be slow; try again. | Bei der Prüfung wurde das Zeitlimit überschritten. Deine Verbindung zu GitHub ist vielleicht langsam; versuch es erneut. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Die Prüfung ist aus unbekanntem Grund fehlgeschlagen. Details stehen in {0}, falls du es melden möchtest. |
| The check failed for an unknown reason. The crash log could not be written. | Die Prüfung ist aus unbekanntem Grund fehlgeschlagen. Das Absturzprotokoll konnte nicht geschrieben werden. |

## Opening links in your browser

| English | Deutsch |
| --- | --- |
| Couldn't open your browser | Browser konnte nicht geöffnet werden |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Der Link ist in der Zwischenablage, du kannst ihn also selbst einfügen:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean konnte den Link auch nicht in die Zwischenablage kopieren, hier ist er:<br><br>{0} |

## Startup and crashes

| English | Deutsch |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Es läuft bereits. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Ein unerwarteter Fehler ist aufgetreten und InstallerClean muss geschlossen werden.<br><br>{0}<br><br>Details gespeichert unter:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Ein unerwarteter Fehler ist aufgetreten und InstallerClean muss geschlossen werden.<br><br>{0}<br><br>Das Absturzprotokoll konnte nicht geschrieben werden. |
| Startup error | Startfehler |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean startet nicht, weil neben dem Programm eine Datei namens {0} liegt und InstallerClean keine solche Datei mitliefert. Lösche diese Datei und öffne InstallerClean dann erneut.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean benötigt Windows 10 ab Version 1607 oder Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean benötigt .NET Framework 4.8. Installiere es von Microsoft, starte den PC neu und öffne InstallerClean dann erneut. |
| Failed to start ({0}). Details written to:<br>{1} | Start fehlgeschlagen ({0}). Details gespeichert unter:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Start fehlgeschlagen ({0}). Das Absturzprotokoll konnte nicht geschrieben werden. |
| Administrator rights needed | Administratorrechte erforderlich |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean braucht Administratorrechte, um alle auf diesem PC installierten Programme zu sehen, läuft aber nicht als Administrator und scannt deshalb nicht. Es wurde nichts verändert.<br><br>Führe InstallerClean erneut als Administrator aus. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log erfasst unbehandelte Ausnahmen von InstallerClean.<br># Mit erhöhten Rechten können die Ausnahmemeldungen des Frameworks<br># Dateipfade aus der laufenden Sitzung enthalten (auch Profile<br># anderer Benutzer, die Windows-Installer-Abfragen aufzählen).<br># Meldungen über Netzwerkfehler bei der Updateprüfung oder beim<br># Senden des Ergebnisprotokolls können die Ziel-URL und die<br># aufgelöste IP- oder Proxyadresse enthalten. Einträge über<br># unlesbare Windows-Installer-Einträge können eine Windows-Konto-SID<br># (S-1-5-21-...) und die Produktcodes installierter Software<br># enthalten.<br># Entferne alle drei Arten von Angaben, bevor du diese Datei an<br># einen öffentlichen Fehlerbericht anhängst.<br> |

## Tooltips (hover text)

| English | Deutsch |
| --- | --- |
| Any tip is much appreciated | Über jedes Trinkgeld freue ich mich sehr |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Abbruch angefordert. InstallerClean wartet, bis der aktuelle Schritt einen Haltepunkt erreicht. Bei starker Datenträgeraktivität oder einem MSI-Datenbankaufruf kann das ein paar Sekunden dauern. |
| Close | Schließen |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Eigentlich sollte ich für InstallerClean Geld verlangen, denn es hat enorm viel Arbeit gekostet, aber ich möchte es kostenlos halten, damit es so vielen Menschen wie möglich hilft. Deine Spende macht die Mühe lohnenswert und wird sehr geschätzt. |
| A star helps other people find it | Ein Stern hilft anderen, InstallerClean zu finden |
| Minimise | Minimieren |
| Move the unneeded files to the backup folder | Verschiebt die nicht benötigten Dateien in den Sicherungsordner |
| Move the unneeded files to a backup folder. You'll choose it next. | Verschiebt die nicht benötigten Dateien in einen Sicherungsordner. Den wählst du gleich aus. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Verschiebt die nicht benötigten Dateien in den Sicherungsordner. Er liegt auf demselben Laufwerk, der Speicherplatz wird also erst frei, wenn du diesen Ordner löschst. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Löscht die nicht benötigten Dateien endgültig. Nimm stattdessen Verschieben, wenn du dich erst überzeugen möchtest, dass alles in Ordnung ist. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Antragstellername aus dem eingebetteten Authenticode-Zertifikat. Die Zertifikatskette wurde nicht geprüft. |
| Change language. The program will restart. | Sprache ändern. Das Programm wird neu gestartet. |

## Screen reader labels

| English | Deutsch |
| --- | --- |
| Leave a tip | Trinkgeld geben |
| Leave a tip | Trinkgeld geben |
| Leave a tip | Trinkgeld geben |
| Cancel operation | Vorgang abbrechen |
| Cancel scan | Scan abbrechen |
| Cancel startup scan | Start-Scan abbrechen |
| Carry on without it, drive {0} | Ohne Warten fortfahren, Laufwerk {0} |
| Carry on without it, {0} | Ohne Warten fortfahren, {0} |
| Close | Schließen |
| Close window | Fenster schließen |
| Close result and return to main window | Ergebnis schließen und zum Hauptfenster zurückkehren |
| Leave a star on github | Einen Stern auf github hinterlassen |
| Minimise | Minimieren |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Endgültig löschen entfernt die nicht benötigten Dateien. Abbrechen schließt das Fenster, ohne zu löschen. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Verschieben legt die nicht benötigten Dateien in den gewählten Zielordner. Abbrechen lässt sie, wo sie sind. |
| Say thanks | Danke sagen |
| Check for updates | Nach Updates suchen |
| Checks github's releases page for a newer version. | Sucht auf der Release-Seite von github nach einer neueren Version. |
| Opens the readme on github in your browser. | Öffnet das readme auf github in deinem Browser. |
| Opens this version's release page on github in your browser. | Öffnet die Seite dieser Version auf github in deinem Browser. |
| Opens the issue tracker on github.com in your browser. | Öffnet den Issue-Tracker auf github.com in deinem Browser. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Zeigt die Lizenzen der Schriften, Symbole und des Codes, die InstallerClean enthält. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Wenn aktiviert, sucht InstallerClean beim Start auf github nach einer neueren Version. |
| Download it from github | Von github herunterladen |
| Opens InstallerClean's releases on github in your browser, newest first. | Öffnet die Releases von InstallerClean auf github in deinem Browser, das neueste zuerst. |
| Download .NET Framework 4.8 from Microsoft | .NET Framework 4.8 von Microsoft herunterladen |
| Copy the command | Befehl kopieren |
| Scoop's update command | Aktualisierungsbefehl für Scoop |
| Opens the licence file on github.com in your browser. | Öffnet die Lizenzdatei auf github.com in deinem Browser. |
| Backup folder | Sicherungsordner |
| Patches | Patches |
| Product details | Produktdetails |
| Backup folder | Sicherungsordner |
| Operation progress | Vorgangsfortschritt |
| Scan {InstallerFolder} again | {InstallerFolder} erneut scannen |
| Scanning progress | Scan-Fortschritt |
| Startup scan progress | Fortschritt des Start-Scans |
| Details, unneeded files | Details, nicht benötigte Dateien |
| Available for cleanup. | Zum Aufräumen verfügbar. |
| Details, files left alone | Details, unangetastete Dateien |
| Read-only inventory. | Schreibgeschützte Übersicht. |
| Sorted by {0}, ascending | Sortiert nach {0}, aufsteigend |
| Sorted by {0}, descending | Sortiert nach {0}, absteigend |
| Scan results | Scan-Ergebnisse |
| Result details | Ergebnisdetails |
| File details | Dateidetails |
| Product details | Produktdetails |
| Dialog text | Dialogtext |
| Waiting for a drive or share | Warten auf ein Laufwerk oder eine Freigabe |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Dateien, die nicht verarbeitet werden konnten |
| Explains this folder, and how to recover a file, in the README | Erklärt diesen Ordner, und wie sich eine Datei wiederherstellen lässt, im README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Drücke Alt+{1}, um ohne Warten fortzufahren. {2} |
| What the report holds | Was der Bericht enthält |
| What the report holds | Was der Bericht enthält |
| Change language | Sprache ändern |
| The program will restart. | Das Programm wird neu gestartet. |

## File picker

| English | Deutsch |
| --- | --- |
| Choose destination folder for moved files | Zielordner für verschobene Dateien wählen |

## Version

| English | Deutsch |
| --- | --- |
| Version {0} | Version {0} |

## Word forms (singular and plural)

| English | Deutsch |
| --- | --- |
| file | Datei |
| files | Dateien |
| error | Fehler |
| errors | Fehler |
| package | Paket |
| packages | Pakete |
| product | Produkt |
| products | Produkte |
| patch | Patch |
| patches | Patches |

## Sizes and times

| English | Deutsch |
| --- | --- |
| ,  | ,  |
| drive {0} | Laufwerk {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | weniger als eine Sekunde |
| {0:F1} seconds | {0:F1} Sekunden |

## Command-line tool (installerclean-cli)

| English | Deutsch |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | {0} kann nicht als Sicherungsordner verwendet werden: Er führt über einen Link zu {1}, den Windows InstallerClean im Moment nicht verwenden lässt. Verwende stattdessen {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | {0} kann nicht als Sicherungsordner verwendet werden: Er verläuft über einen Link, den Windows InstallerClean im Moment nicht verwenden lässt. Starte InstallerClean erneut oder verwende einen Ordner, der nicht hinter einem Link liegt. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean benötigt .NET Framework 4.8. Installiere es von Microsoft, starte den PC neu und führe InstallerClean dann erneut aus. |
| Error: unknown argument '{0}' | Fehler: unbekanntes Argument '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Fehler: Unerwartetes zusätzliches Argument '{0}'. Wenn dein Zielordner ein Leerzeichen enthält, setze den ganzen Pfad in Anführungszeichen: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Fehler: unerwartetes zusätzliches Argument '{0}'. /s und /d nehmen keine weiteren Argumente, und pro Lauf ist nur ein Schalter möglich. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Fehler: Unerwartetes zusätzliches Argument '{0}'. /putback nimmt keine weiteren Argumente an. |
| Cancelling... | Wird abgebrochen... |
| Cancelled. | Abgebrochen. |
| Error: unexpected failure ({0}). Details written to {1}. | Fehler: unerwarteter Absturz ({0}). Details in {1} geschrieben. |
| Error: unexpected failure ({0}). The crash log could not be written. | Fehler: unerwarteter Absturz ({0}). Das Absturzprotokoll konnte nicht geschrieben werden. |
| Scanning {InstallerFolder}... | {InstallerFolder} wird gescannt... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | Dieser Scan hat Installer-Dateien in {InstallerFolder} zurückgelegt, die ein früheres Verschieben oder Löschen beiseitegelegt und nicht zurückgelegt hatte: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | Dieser Scan konnte diese Installer-Datei nicht in {InstallerFolder} zurücklegen: {0}. Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite; ein früheres Verschieben oder Löschen hat diese Datei dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch. Du kannst sie selbst wieder in {InstallerFolder} verschieben; wenn Windows meldet, dass dort bereits eine Datei mit demselben Namen vorhanden ist, wähle „Diese Datei überspringen“. InstallerClean versucht es außerdem bei jedem Scan erneut. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | Dieser Scan konnte diese Installer-Dateien nicht in {InstallerFolder} zurücklegen: {0}. Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite; ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch. Du kannst sie selbst wieder in {InstallerFolder} verschieben; wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wähle „Diese Dateien überspringen“. InstallerClean versucht es außerdem bei jedem Scan erneut. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean hat Installer-Dateien in {InstallerFolder} zurückgelegt, die ein früheres Verschieben oder Löschen beiseitegelegt und nicht zurückgelegt hatte: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean konnte diese Installer-Datei nicht in {InstallerFolder} zurücklegen: {0}. Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite; ein früheres Verschieben oder Löschen hat diese Datei dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch. Du kannst sie selbst wieder in {InstallerFolder} verschieben; wenn Windows meldet, dass dort bereits eine Datei mit demselben Namen vorhanden ist, wähle „Diese Datei überspringen“. InstallerClean versucht es außerdem bei jedem Scan erneut. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean konnte diese Installer-Dateien nicht in {InstallerFolder} zurücklegen: {0}. Bevor InstallerClean eine Datei verschiebt oder löscht, legt es sie für eine letzte Prüfung in seinem temporären Ordner dort beiseite; ein früheres Verschieben oder Löschen hat sie dort zurückgelassen, und Windows Installer braucht sie möglicherweise noch. Du kannst sie selbst wieder in {InstallerFolder} verschieben; wenn Windows meldet, dass dort bereits Dateien mit denselben Namen vorhanden sind, wähle „Diese Dateien überspringen“. InstallerClean versucht es außerdem bei jedem Scan erneut. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean konnte das Zurücklegen der Installer-Dateien nicht abschließen, die ein früheres Verschieben oder Löschen in seinem temporären Ordner in {InstallerFolder} beiseitegelegt hatte. Es versucht es bei jedem Scan erneut. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Warten, bis ein anderer InstallerClean-Lauf fertig ist, Dateien in {InstallerFolder} zurückzulegen... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Ein anderer InstallerClean-Lauf hat noch Dateien in {InstallerFolder} zurückgelegt, deshalb hat dieser Scan weitergemacht, ohne darauf zu warten, dass er fertig ist. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Dieser Lauf hat nichts zurückgelegt: Ein anderer InstallerClean-Lauf hat noch Dateien in {InstallerFolder} zurückgelegt, als dieser aufgehört hat, darauf zu warten. |
| Found {0} unneeded {1} to clean up ({2}). | {0} nicht benötigte {1} zum Aufräumen gefunden ({2}). |
| No unneeded files identified. | Keine nicht benötigten Dateien erkannt. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows hat einen Eintrag für {0} Datei, die nicht in {InstallerFolder} liegt: {1}. Im Alltag macht das keine Probleme, aber ein Update oder eine Deinstallation dieses Programms kann fehlschlagen. Um die Datei zurückzuholen, brauchst du das Installationsprogramm genau der Version, die du bereits hast. Hol es beim Hersteller des Programms und führe es über deiner vorhandenen Installation aus. Eine neuere Version reicht nicht: Sie müsste zuerst die vorhandene entfernen, und genau dieser Schritt braucht diese Datei. Vorher zu deinstallieren funktioniert aus demselben Grund ebenfalls nicht. Das sollte die Datei wiederherstellen und deine Einstellungen unangetastet lassen, garantiert wird es von Microsoft aber nicht. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows hat Einträge für {0} Dateien, die nicht in {InstallerFolder} liegen: {1}. Im Alltag macht das keine Probleme, aber ein Update oder eine Deinstallation dieser Programme kann fehlschlagen. Um eine Datei zurückzuholen, brauchst du das Installationsprogramm genau der Version, die du von diesem Programm bereits hast. Hol es beim Hersteller des Programms und führe es über deiner vorhandenen Installation aus. Eine neuere Version reicht nicht: Sie müsste zuerst die vorhandene entfernen, und genau dieser Schritt braucht die Datei. Vorher zu deinstallieren funktioniert aus demselben Grund ebenfalls nicht. Das sollte die Datei wiederherstellen und deine Einstellungen unangetastet lassen, garantiert wird es von Microsoft aber nicht. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean hat aufgehört, auf Laufwerk {0} zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne dieses Laufwerk nicht prüfen konnte. Sobald es wieder normal reagiert, führe den Befehl erneut aus. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean hat aufgehört, auf {0} zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne diesen Ort nicht prüfen konnte. Sobald der Zugriff darauf wieder normal funktioniert, führe den Befehl erneut aus. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean hat aufgehört, auf mehrere Laufwerke oder Freigaben ({0}) zu warten, und deshalb jede Datei unangetastet gelassen, die es ohne sie nicht prüfen konnte. Sobald sie wieder normal reagieren, führe den Befehl erneut aus. |
| Deleting {0} unneeded {1}... | {0} nicht benötigte {1} werden gelöscht... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | {0} nicht benötigte {1} wird gelöscht... |
| Permanently deleted {0} unneeded {1}. | {0} nicht benötigte {1} endgültig gelöscht. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Fehler: Kein Zielordner zum Verschieben angegeben. Nutze /m PFAD. (Ein in der GUI gesetztes Standardziel gilt pro Benutzer und greift nicht bei geplanten oder Dienstkonto-Läufen.) |
| Error: destination cannot be inside the Windows Installer folder. | Fehler: Das Ziel darf nicht im Windows-Installer-Ordner liegen. |
| Error: destination must be a fully qualified path. Got: {0} | Fehler: Das Ziel muss ein vollständig qualifizierter Pfad sein. Erhalten: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Fehler: das Ziel {0} liegt unterhalb eines Windows-Systemordners. Wähle einen Pfad außerhalb von %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% und %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Fehler: nicht genügend Speicherplatz unter {0}. Das Verschieben dieser Dateien braucht {1}, frei sind {2}. Es wurde nichts verschoben. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Fehler: etwas nutzt gerade Windows Installer, etwa Windows Update oder ein Programm, das installiert oder entfernt wird. /m und /d sind blockiert, solange das läuft. Versuche es erneut, sobald es fertig ist. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Fehler: eine frühere Installation über Windows Installer ist noch nicht abgeschlossen. /m und /d sind blockiert, deshalb fasst InstallerClean {InstallerFolder} nicht an. Starte Windows neu und führe den Befehl dann erneut aus. Eine Installation, die auf einen Neustart wartet, wird nach dem Neustart fortgesetzt. Falls diese Meldung wieder erscheint, führe das Setup des Programms, das installiert oder entfernt werden sollte, erneut aus, dann bietet Windows Installer an, die nicht abgeschlossene Installation rückgängig zu machen. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Fehler: in Windows wartet eine Änderung an {InstallerFolder} auf den nächsten Neustart ({0}). /m und /d sind blockiert. Starte Windows neu und versuch es dann erneut. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Fehler: in Windows wartet eine Dateiänderung auf den nächsten Neustart, und InstallerClean kann nicht erkennen, welche Dateien sie betrifft. Damit lässt sich nicht ausschließen, dass sie in {InstallerFolder} liegen. /m und /d sind blockiert. Starte Windows neu und versuch es dann erneut. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Fehler: InstallerClean konnte einen der Registrierungswerte nicht lesen, die es prüft, bevor es {InstallerFolder} anfasst, und kann deshalb nicht erkennen, ob Windows Installer beschäftigt ist oder noch Arbeit hat, die auf einen Neustart wartet. /m und /d sind blockiert. Starte Windows neu und versuch es erneut. Schlägt das Lesen weiterhin fehl, ist das kein Rechner, den InstallerClean aufräumen kann. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Fehler: InstallerClean konnte nicht prüfen, ob Windows Installer beschäftigt ist, und kann deshalb eine laufende Installation nicht ausschließen. /m und /d sind blockiert. Starte Windows neu und versuch es erneut. Schlägt die Prüfung weiterhin fehl, ist das kein Rechner, den InstallerClean aufräumen kann. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Fehler: InstallerClean konnte nicht prüfen, ob Windows Installer beschäftigt ist, weil Windows einen Fehler gemeldet hat: {0} (Fehler {1}). Deshalb kann es eine laufende Installation nicht ausschließen. /m und /d sind blockiert. Starte Windows neu und versuch es erneut. Schlägt die Prüfung weiterhin fehl, ist das kein Rechner, den InstallerClean aufräumen kann. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Fehler: Windows Installer läuft noch. Das tut er einige Minuten lang, nachdem ein Programm installiert, aktualisiert oder entfernt wurde, und so lange, wie das Fenster eines Installationsprogramms geöffnet bleibt. /m und /d sind blockiert, bis er beendet ist. Versuche es in ein paar Minuten erneut. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Fehler: Windows Installer hat noch etwas Unerledigtes, deshalb sind /m und /d blockiert, und InstallerClean fasst {InstallerFolder} nicht an. Versuche es erneut, sobald das erledigt ist. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Warten, bis Windows Installer fertig ist. Sobald er fertig ist, macht InstallerClean von selbst weiter. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Warten, bis Windows Installer beendet ist. Meist beendet er sich innerhalb weniger Minuten von selbst, und InstallerClean macht dann weiter. Wenn Windows Update gerade Updates installiert, lass es fertig werden. Wenn ein Setup-Fenster eines Programms geöffnet ist, führe die Installation zu Ende oder schließe das Fenster. Oder drücke Strg+C, um abzubrechen, und versuche es später erneut. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Warten auf eine Installation, die nicht abgeschlossen wurde. Wenn gerade nichts installiert wird, drücke Strg+C und starte Windows neu. |
| Checking the remaining files again. | Die verbleibenden Dateien werden erneut geprüft. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Fehler: Windows Installer war 30 Minuten lang beschäftigt, deshalb hat InstallerClean angehalten. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. Führe den Befehl später erneut aus, um weiterzumachen. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Fehler: Die Einträge von Windows Installer haben sich ständig geändert, während InstallerClean die Dateien prüfte. Das passiert, während Programme installiert oder aktualisiert werden. Deshalb hat InstallerClean angehalten. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. Versuche es erneut, sobald die Installationen abgeschlossen sind. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Fehler: Windows hat InstallerClean nicht erlaubt, die Registrierungsschlüssel zu überwachen, in denen Windows Installer seine Einträge speichert. Daher kann es nicht erkennen, ob sie sich ändern, während es arbeitet, und hat angehalten. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Fehler: InstallerClean konnte einen Ordner, den es in {InstallerFolder} braucht, nicht anlegen (Windows-Fehler {0}), deshalb hat es nichts verschoben oder gelöscht. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Fehler: Windows hat InstallerClean die Berechtigung verweigert zu prüfen, ob Windows Installer beschäftigt war, deshalb hat es angehalten. Dateien, die es bereits verschoben oder gelöscht hatte, bleiben verschoben bzw. gelöscht. Die übrigen wurden nicht angerührt. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Windows Installer war beschäftigt, als der Scan begann, zum Beispiel mit Windows Update oder einem Programm, das installiert oder entfernt wurde, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Führe den Befehl erneut aus, sobald Windows Installer fertig ist. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Als der Scan begann, war eine frühere Installation über Windows Installer noch nicht abgeschlossen, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Installation abgeschlossen ist. Starte Windows neu und führe den Befehl dann erneut aus. Eine Installation, die auf einen Neustart wartet, wird nach dem Neustart fortgesetzt. Falls diese Meldung wieder erscheint, führe das Setup des Programms, das installiert oder entfernt werden sollte, erneut aus, dann bietet Windows Installer an, die nicht abgeschlossene Installation rückgängig zu machen. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Als der Scan begann, wartete in Windows eine Änderung an {InstallerFolder} auf den nächsten Neustart, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Änderung vorgenommen wurde. Starte Windows neu und führe den Befehl dann erneut aus. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Als der Scan begann, wartete in Windows eine Dateiänderung auf den nächsten Neustart, und InstallerClean konnte nicht erkennen, welche Dateien sie betrifft, deshalb hat es die Dateien unangetastet gelassen, die es erst prüfen kann, wenn diese Änderung vorgenommen wurde. Starte Windows neu und führe den Befehl dann erneut aus. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Als der Scan begann, verweigerte Windows InstallerClean die Berechtigung zu prüfen, ob Windows Installer beschäftigt war, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu und führe den Befehl dann erneut aus. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Als der Scan begann, konnte InstallerClean eine Windows-Einstellung, die es prüft, nicht lesen und deshalb nicht erkennen, ob Windows Installer beschäftigt war oder noch Arbeit hatte, die auf einen Neustart wartete. Es hat die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu und führe den Befehl dann erneut aus. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Als der Scan begann, konnte InstallerClean nicht prüfen, ob Windows Installer beschäftigt war, deshalb hat es die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu und führe den Befehl dann erneut aus. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Als der Scan begann, konnte InstallerClean nicht prüfen, ob Windows Installer beschäftigt war. Windows hat einen Fehler gemeldet: {0} (Fehler {1}). InstallerClean hat die Dateien unangetastet gelassen, die es nicht prüfen kann, solange Windows Installer beschäftigt ist. Starte Windows neu und führe den Befehl dann erneut aus. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Als der Scan begann, hatte Windows Installer noch etwas Unerledigtes, deshalb hat InstallerClean die Dateien unangetastet gelassen, die es erst prüfen kann, wenn das erledigt ist. Führe den Befehl erneut aus, sobald das erledigt ist. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | Die Uhr dieses PCs ist während des Scans zurückgesprungen oder nachgegangen. Deshalb hat InstallerClean die Dateien unangetastet gelassen, bei denen es nicht erkennen konnte, ob sie gerade erst hinzugefügt oder geändert worden waren. Führe den Befehl erneut aus. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Fehler: Windows hat InstallerClean die Berechtigung verweigert zu prüfen, ob Windows Installer beschäftigt ist, und damit ließ sich nicht ausschließen, dass eine Datei mittendrin doch gebraucht wird. Es wurde nichts gelöscht. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Fehler: Windows hat InstallerClean die Berechtigung verweigert zu prüfen, ob Windows Installer beschäftigt ist, und damit ließ sich nicht ausschließen, dass eine Datei mittendrin doch gebraucht wird. Es wurde nichts verschoben. |
| Moving {0} unneeded {1} to {2}... | {0} nicht benötigte {1} werden nach {2} verschoben... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | {0} nicht benötigte {1} wird nach {2} verschoben... |
| Moved {0} unneeded {1}. | {0} nicht benötigte {1} verschoben. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Prüfe, ob deine Programme sich weiterhin wie gewohnt aktualisieren und deinstallieren lassen, und lösche dann {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Du kannst die überzählige Kopie einer Installer-Datei löschen, die InstallerClean in deinem Sicherungsordner zurückgelassen hat: {0}. Die Datei selbst wurde nicht verschoben und liegt noch in {InstallerFolder}. Windows hat InstallerClean die Kopie nicht löschen lassen. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Du kannst die überzähligen Kopien von Installer-Dateien löschen, die InstallerClean in deinem Sicherungsordner zurückgelassen hat: {0}. Die Dateien selbst wurden nicht verschoben und liegen noch in {InstallerFolder}. Windows hat InstallerClean die Kopien nicht löschen lassen. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean ist kostenlos. Wenn es dir geholfen hat, freue ich mich sehr über ein Trinkgeld: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Jetzt aktualisieren? Es wird dringend empfohlen, die neueste Version zu verwenden. [{0}/{1}] |
| Y | J |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Keine Antwort nach einer Minute, also aktualisiert sich InstallerClean ohne zu fragen, wie wenn niemand da ist, der antworten kann. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Anonymen Bericht über diesen Durchlauf senden? Er ist gespeichert unter {0}. Gib ? ein, um zu sehen, was er enthält. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Anonymen Folgebericht zum ersten Bericht dieses PCs senden? Beim ersten Durchlauf mussten einige Dateien unangetastet bleiben, weil Windows Installer möglicherweise beschäftigt war oder noch Arbeit auf einen Neustart wartete. Dieser Bericht zeigt, wie der heutige Durchlauf verlaufen ist. Er ist gespeichert unter {0}. Gib ? ein, um zu sehen, was er enthält. [{1}/{2}/?] |
| the chart at {0} | dem Diagramm unter {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Der Bericht fügt dein Ergebnis zu {0} hinzu, das zeigt, wie viel Speicherplatz Menschen mit InstallerClean freigeben. Außerdem enthält er diese technischen Angaben, die mir helfen, Fehler zu finden: |
| The full report is printed below. | Der vollständige Bericht steht unten. |
| Report sent. Thank you. | Bericht gesendet. Danke. |
| Report not sent. | Bericht nicht gesendet. |
| No answer after a minute. | Keine Antwort nach einer Minute. |
| Cancelled while sending the report. It may have arrived anyway. | Beim Senden des Berichts abgebrochen. Er kann trotzdem angekommen sein. |
| The report could not be sent. It is kept in {0}. | Der Bericht konnte nicht gesendet werden. Er wird in {0} aufbewahrt. |
| Sending a report left waiting by an earlier run. | Ein Bericht, der seit einem früheren Durchlauf auf das Senden wartet, wird gesendet. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | Die neue Version scannt und listet auf, was sie findet, ohne etwas zu löschen. Zum Löschen führe danach /d erneut aus. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | Die neue Version scannt und listet auf, was sie findet, ohne etwas zu verschieben. Zum Verschieben führe danach /m erneut aus. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean wird gerade verwendet und kann sich deshalb jetzt nicht aktualisieren. |
| Running {0} with InstallerClean {1} instead. | Stattdessen wird {0} mit InstallerClean {1} ausgeführt. |
| The newer version couldn't be run. | Die neuere Version konnte nicht ausgeführt werden. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | {0} wird mit InstallerClean {1} ausgeführt. Sobald der Lauf beendet ist, ersetzt diese Version diese Kopie. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Diese Version benötigt .NET Framework 4.8. Installiere es von Microsoft, starte den PC neu und führe InstallerClean dann erneut aus, um zu aktualisieren. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Das lässt sich leicht rückgängig machen. Verschiebe sie aus {0} zurück nach {InstallerFolder}, und alles ist wieder wie vorher. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean konnte den Sicherungsordner nicht mehr bestätigen und hat deshalb angehalten. Prüfe {0} und führe den Befehl dann erneut aus. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Ein anderer InstallerClean-Prozess hält die Einzelinstanz-Sperre (das Fenster der App, ein anderer Lauf über die Befehlszeile oder das Deinstallationsprogramm von InstallerClean). Exit-Code 75 (vorübergehend); ein späterer Wiederholungsversuch ist sicher. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Angehalten nach dem Löschen von {0} von {1} {2}: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Führe denselben Befehl erneut aus. Exit-Code 2 (teilweise). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Angehalten nach dem Verschieben von {0} von {1} {2} nach {3}: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Führe denselben Befehl erneut aus. Exit-Code 2 (teilweise). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Angehalten, bevor eine Datei gelöscht wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Führe denselben Befehl erneut aus. Exit-Code 75 (vorübergehend). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Angehalten, bevor eine Datei verschoben wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Führe denselben Befehl erneut aus. Exit-Code 75 (vorübergehend). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Angehalten, ohne dass eine Datei gelöscht wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Die oben aufgeführte Datei konnte nicht gelöscht werden. Führe denselben Befehl erneut aus. Exit-Code 1 (Fehler). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Angehalten, ohne dass eine Datei gelöscht wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Die {0} oben aufgeführten Dateien konnten nicht gelöscht werden. Führe denselben Befehl erneut aus. Exit-Code 1 (Fehler). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Angehalten, ohne dass eine Datei verschoben wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Die oben aufgeführte Datei konnte nicht verschoben werden. Führe denselben Befehl erneut aus. Exit-Code 1 (Fehler). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Angehalten, ohne dass eine Datei verschoben wurde: InstallerClean konnte nicht mehr sicher sein, dass keine andere InstallerClean-Instanz tätig war. Die {0} oben aufgeführten Dateien konnten nicht verschoben werden. Führe denselben Befehl erneut aus. Exit-Code 1 (Fehler). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean braucht Administratorrechte, um alle auf diesem PC installierten Programme zu sehen, läuft aber nicht als Administrator und scannt deshalb nicht. Es wurde nichts verändert. Führe es erneut in einer Eingabeaufforderung als Administrator aus. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean braucht Administratorrechte, um Dateien in {InstallerFolder} zurückzulegen, läuft aber nicht als Administrator und hat deshalb nichts zurückgelegt. Es wurde nichts verändert. Führe es erneut in einer Eingabeaufforderung als Administrator aus. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Hinweis: Das Schreiben in das Ereignisprotokoll ist fehlgeschlagen. Prüfe die Berechtigungen des Anwendungsprotokolls oder die Gruppenrichtlinie. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - {InstallerFolder} aufräumen |
| Removes cached .msi and .msp files that no installed program still needs. | Entfernt .msi-/.msp-Dateien, die kein installiertes Programm mehr braucht. |
| Needs an elevated (administrator) prompt and won't scan without one. | Nur mit Administratorrechten; ohne sie scannt es nicht. |
| Usage: | Verwendung: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Diese Hilfe anzeigen (auch /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  Die Version ausgeben (auch -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  Die Hinweise zu Drittanbietern ausgeben |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Nur scannen - nicht benötigte Dateien |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Nicht benötigte Dateien endgültig löschen |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         In den gespeicherten Sicherungsordner |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m PFAD    An den angegebenen Pfad |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli blockiert die Eingabeaufforderung bis zum Ende,<br>damit ein Skript oder eine geplante Aufgabe darauf warten kann. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Der Ordner gilt pro Benutzer; geplante Läufe und SYSTEM brauchen /m PFAD. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Vor dem Scannen prüft es, ob es eine neuere Version von InstallerClean<br>gibt, es sei denn, „Automatisch nach Updates suchen“ ist für das Konto<br>ausgeschaltet, unter dem es läuft. Wenn sein Fenster auf dem Bildschirm zu<br>sehen ist und weder Eingabe noch Ausgabe umgeleitet wird, fragt es vor dem<br>Aktualisieren und aktualisiert, wenn innerhalb einer Minute niemand<br>antwortet. Überall sonst, etwa in einer geplanten Aufgabe, die ausgeführt<br>wird, ob jemand angemeldet ist oder nicht, aktualisiert es ohne zu fragen.<br>Mit /noupdate wird die Prüfung übersprungen. |
| Exit codes: | Exit-Codes: |
|   0   success: the run did what it was asked |   0   Erfolg: Der Lauf hat getan, worum gebeten wurde |
|   1   nothing processed: the run failed or was refused |   1   nichts verarbeitet: der Lauf schlug fehl oder wurde abgelehnt |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   teilweise: einiges verarbeitet, anderes nicht (Fehler oder Strg+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  vorübergehend: etwas hat den Lauf blockiert (siehe Meldung) |
|   130 cancelled (Ctrl+C) |   130 abgebrochen (Strg+C) |
