# InstallerClean in Nederlands (Dutch)

The text of InstallerClean's interface and command-line tool in English on the left, with the Dutch translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Dutch can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.nl.resx`](../../src/InstallerClean.Core/Resources/Strings.nl.resx), so do not edit it by hand. The Dutch translation itself lives in [`gen-strings-nl.mjs`](../../scripts/translations/gen-strings-nl.mjs).

Where Dutch needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Nederlands |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Over |
| Files left alone | Ongemoeid gelaten bestanden |
| Unneeded files that are safe to delete | Overbodige bestanden die veilig kunnen worden verwijderd |
| The anonymous report | Het anonieme rapport |
| InstallerClean couldn't read the report. | InstallerClean kon het rapport niet lezen. |
| Third-party notices | Kennisgevingen van derden |

## Section headings

| English | Nederlands |
| --- | --- |
| PATCHES | PATCHES |
| PRODUCT DETAILS | PRODUCTGEGEVENS |
| BACKUP FOLDER | BACK-UPMAP |
| SAY THANKS | ZEG BEDANKT |

## Buttons and actions

| English | Nederlands |
| --- | --- |
| _About | _Over |
| Copy | Kopiëren |
| Cut | Knippen |
| Paste | Plakken |
| Select all | Alles selecteren |
| _Browse... | _Bladeren... |
| _Cancel | _Annuleren |
| Carry on _without it | Doorgaan _zonder te wachten |
| Check for _updates | Controleren op _updates |
| _Close | _Sluiten |
| _Close without tipping | _Sluiten zonder fooi |
| _Delete permanently | _Definitief verwijderen |
| _Done | _Klaar |
| Details | Details |
| _Leave a tip | _Fooi geven |
| Leave a tip | Fooi geven |
| _Leave a tip | _Fooi geven |
| Leave a _star on GitHub | Geef een s_ter op GitHub |
| Apache 2.0 licence | Apache 2.0-licentie |
| _Move | Ver_plaatsen |
| Path to folder if you move rather than delete. | Pad naar de map als je verplaatst in plaats van verwijdert. |
| _Re-scan | Opnieuw _scannen |

## About window

| English | Nederlands |
| --- | --- |
| Guide and FAQ | Handleiding en FAQ |
| What's new in this version | Wat is er nieuw in deze versie |
| Report a problem | Een probleem melden |
| Third-party notices | Kennisgevingen van derden |
| Check for updates automatically | Automatisch controleren op updates |

## Field labels

| English | Nederlands |
| --- | --- |
| Reason | Reden |
| Author | Auteur |
| Application | Toepassing |
| Title | Titel |
| Subject | Onderwerp |
| Keywords | Trefwoorden |
| Signing certificate | Ondertekeningscertificaat |
| File size | Bestandsgrootte |
| Comment | Opmerking |
| Product name | Productnaam |
| File | Bestand |
| Size | Grootte |
| Patches | Patches |
| (unknown) | (onbekend) |
| (no program) | (geen programma) |
| (patches only) | (alleen patches) |
| missing | ontbreekt |

## Status and progress

| English | Nederlands |
| --- | --- |
| Scanning... | Scannen... |
| Cancelling... | Annuleren... |
| Starting scan... | Scan starten... |
| Asking Windows about installed software... | Windows vragen naar geïnstalleerde software... |
| Scanning installer cache folder... | Installatiecache scannen... |
| Checking registry for additional packages... | Register controleren op extra pakketten... |
| Matching files against installed programs... | Bestanden vergelijken met de geïnstalleerde programma's... |
| {0} of {1} | {0} van {1} |
| Checking remaining files... | Overige bestanden controleren... |
| Waiting for drive {0} to respond... | Wachten tot schijf {0} reageert... |
| Waiting for {0} to respond... | Wachten tot {0} reageert... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Wachten tot InstallerClean klaar is met het terugzetten van bestanden van een eerder Verplaatsen of Verwijderen... |
| Any file InstallerClean can't check without it will be left alone. | Elk bestand dat InstallerClean zonder deze locatie niet kan controleren, wordt ongemoeid gelaten. |
| Scan complete ({0}) | Scan voltooid ({0}) |
| Found {0} {1} you can safely delete. | Je kunt {0} {1} veilig verwijderen. |
| Preparing destination folder... | Doelmap voorbereiden... |
| Moving unneeded files... | Overbodige bestanden verplaatsen... |
| Deleting unneeded files... | Overbodige bestanden verwijderen... |
| Waiting for Windows Installer to finish... | Wachten tot Windows Installer klaar is... |
| Waiting for Windows Installer to stop... | Wachten tot Windows Installer stopt... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer is nog actief op deze pc. Meestal stopt het binnen een paar minuten vanzelf, en dan gaat InstallerClean verder. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Als Windows Update updates installeert, laat het dan afronden. Als er een installatievenster van een programma openstaat, rond de installatie dan af of sluit het venster. |
| Or cancel, and try again later. | Of annuleer en probeer het later opnieuw. |
| Waiting so far: {0} | Tot nu toe gewacht: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Wachten op een installatie die niet is afgerond. Als er niets wordt geïnstalleerd, annuleer dan en herstart Windows. |
| Checking the remaining files again... | De resterende bestanden opnieuw controleren... |
| Move cancelled. {0} of {1} {2} processed. | Verplaatsen geannuleerd. {0} van {1} {2} verwerkt. |
| Delete cancelled. {0} of {1} {2} processed. | Verwijderen geannuleerd. {0} van {1} {2} verwerkt. |
| {0}. Details are in {1}. | {0}. Details in {1}. |
| {0}. The crash log could not be written. | {0}. Het crashlog kon niet worden weggeschreven. |
| {0}. Details are in {1}. | {0}. Details in {1}. |
| {0}. The crash log could not be written. | {0}. Het crashlog kon niet worden weggeschreven. |
| Access denied. Windows refused the scan. | Toegang geweigerd. Windows heeft de scan geweigerd. |
| Scan stopped. | Scan gestopt. |
| Scan cancelled. | Scan geannuleerd. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean kon zijn opgeslagen instellingen deze keer niet lezen, daarom worden je back-upmap en je andere keuzes niet getoond. Sluit InstallerClean en open het opnieuw om ze terug te krijgen. |
| Ready | Klaar |
| Scan failed ({0}). Details in {1}. | Scan mislukt ({0}). Details in {1}. |
| Scan failed ({0}). The crash log could not be written. | Scan mislukt ({0}). Het crashlog kon niet worden weggeschreven. |

## Main screen text

| English | Nederlands |
| --- | --- |
| Any unneeded files below are safe to delete. | Overbodige bestanden hieronder zijn veilig te verwijderen. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Ze staan in {InstallerFolder}. InstallerClean vraagt Windows naar elk geïnstalleerd programma: een bestand wordt aangemerkt als veilig te verwijderen wanneer geen enkel programma het opeist ({0}), of wanneer een nieuwere patch het heeft vervangen en geen enkel programma erop kan terugvallen ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Verplaats ze naar een back-upmap die je zelf kiest en verwijder die map zodra je zeker weet dat je programma's nog gewoon bijwerken en verwijderen. Terugzetten in {InstallerFolder} herstelt alles. Of verwijder ze nu definitief. |
| Nothing scanned yet. | Nog niets gescand. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Klik op Opnieuw scannen om {InstallerFolder} te doorzoeken op installatiebestanden die geen enkel programma nog nodig heeft. |
| Nothing to show until the next scan. | Niets te tonen tot de volgende scan. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | De scan die na Verplaatsen of Verwijderen draait, is niet afgerond, dus er is geen lijst om te tonen. Klik op Opnieuw scannen om {InstallerFolder} opnieuw te scannen. |
| What stopped it is recorded in {0}. | Wat de scan heeft gestopt, is vastgelegd in {0}. |
| These files can't be cleaned up right now. | Deze bestanden kunnen op dit moment niet worden opgeruimd. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Er is op dit moment iets bezig met Windows Installer, zoals Windows Update of een programma dat wordt geïnstalleerd of verwijderd. Verplaatsen en Verwijderen staan stil zolang dat loopt, zodat InstallerClean {InstallerFolder} niet aanraakt totdat het klaar is. Klik daarna op Opnieuw scannen, dan komen ze terug. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig is, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als Windows het dan nog steeds weigert, is dit geen machine die InstallerClean kan opruimen. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean kon niet controleren of Windows Installer bezig is, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als het dan nog steeds niet kan controleren, is dit geen machine die InstallerClean kan opruimen. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean kon niet controleren of Windows Installer bezig is, omdat Windows een fout gaf: {0} (fout {1}). Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als het dan nog steeds niet kan controleren, is dit geen machine die InstallerClean kan opruimen. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer draait nog, zoals het een paar minuten doet nadat een programma is geïnstalleerd, bijgewerkt of verwijderd, en zolang het venster van een installatieprogramma open blijft staan. Totdat het stopt, verplaatst of verwijdert InstallerClean niets. Sluit elk installatieprogramma dat je open hebt, wacht een paar minuten en klik dan op Opnieuw scannen. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Een eerdere Windows Installer-installatie is nog niet afgerond, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. Een installatie die op een herstart wacht, gaat daarna verder, en de volgende keer dat je InstallerClean start, controleert het opnieuw. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows heeft een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart, dus Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows heeft een bestandswijziging klaarstaan voor de volgende herstart, en InstallerClean kan niet zien welke bestanden die raakt, dus kan het niet uitsluiten dat ze in {InstallerFolder} staan. Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean kon een van de Windows-instellingen die het controleert voordat het {InstallerFolder} aanraakt niet lezen, en kan dus niet zien of Windows Installer bezig is of werk heeft dat op een herstart wacht. Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als de instelling dan nog steeds niet te lezen is, is dit geen machine die InstallerClean kan opruimen. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer heeft iets onafgerond staan, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Zodra dat voorbij is, klik je op Opnieuw scannen en komen ze terug. |
| Select a file to view details. | Selecteer een bestand om de details te bekijken. |
| Select a product to view details. | Selecteer een product om de details te bekijken. |
| No metadata available. | Geen metadata beschikbaar. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Dit installatiebestand ontbreekt. Dat levert nu geen problemen op, en dat blijft zo tot de dag waarop je het bijbehorende programma wilt bijwerken of verwijderen. Die stap kan dan mislukken, omdat Windows dit bestand zoekt en het er niet is.<br><br>Om het terug te zetten heb je het installatieprogramma nodig van de versie die je al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft dit bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | Het README-bestand [legt uit wat deze map is], en hoe je een bestand terugzet, in Microsofts eigen woorden. |
| (none) | (geen) |

## Reasons a file is unneeded

| English | Nederlands |
| --- | --- |
| Orphaned | Verweesd |
| Superseded | Vervangen |
| Obsoleted | Verouderd |

## Completion screen

| English | Nederlands |
| --- | --- |
| All clean | Alles schoon |
| Nothing to clean up in {InstallerFolder} | Niets op te ruimen in {InstallerFolder} |
| Scanned {0} {1} in {2} | {0} {1} gescand in {2} |
| No files can be deleted | Er kunnen geen bestanden worden verwijderd |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Eén bestand ({2}) is ongemoeid gelaten omdat Windows aangeeft dat het is gewijzigd nadat de scan was begonnen. Als er iets aan het installeren of bijwerken was, scan dan opnieuw zodra het klaar is. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) zijn ongemoeid gelaten omdat Windows aangeeft dat ze zijn gewijzigd nadat de scan was begonnen. Als er iets aan het installeren of bijwerken was, scan dan opnieuw zodra het klaar is. |
| Delete that folder when you're satisfied all is well. | Verwijder die map zodra je zeker weet dat alles goed is. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Verwijder die map zodra je zeker weet dat alles goed is. Pas dan komt de ruimte echt vrij. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Je kunt de overtollige kopie van een installatiebestand verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}<br>Het bestand zelf is niet verplaatst en staat nog in {InstallerFolder}. Windows liet InstallerClean de kopie niet verwijderen. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Je kunt de overtollige kopieën van installatiebestanden verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}<br>De bestanden zelf zijn niet verplaatst en staan nog in {InstallerFolder}. Windows liet InstallerClean de kopieën niet verwijderen. |
| {0} freed | {0} vrijgemaakt |
| {0} moved | {0} verplaatst |
| Nothing was moved | Er is niets verplaatst |
| Nothing was deleted | Er is niets verwijderd |
| {0} file could not be moved. | {0} bestand kon niet worden verplaatst. |
| {0} files could not be moved. | {0} bestanden konden niet worden verplaatst. |
| {0} file could not be deleted. | {0} bestand kon niet worden verwijderd. |
| {0} files could not be deleted. | {0} bestanden konden niet worden verwijderd. |
| {0} {1} moved to: {2} | {0} {1} verplaatst naar: {2} |
| {0} {1} moved to: {2} | {0} {1} verplaatst naar: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} bestand ongemoeid gelaten. De scan merkte het aan als veilig te verwijderen, maar de eindcontrole vóór het verplaatsen of verwijderen kon dat niet bevestigen. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} bestanden ongemoeid gelaten. De scan merkte ze aan als veilig te verwijderen, maar de eindcontrole vóór het verplaatsen of verwijderen kon dat niet bevestigen. |
| Moved {0} of {1} {2} to {3} before you cancelled. | {0} van {1} {2} naar {3} verplaatst voordat je annuleerde. |
| Permanently deleted {0} of {1} {2} before you cancelled. | {0} van {1} {2} definitief verwijderd voordat je annuleerde. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Het is eenvoudig ongedaan te maken. Verplaats ze terug naar {InstallerFolder} en alles is weer zoals het was. |
| {0} {1} permanently deleted | {0} {1} definitief verwijderd |
| {0} {1} permanently deleted | {0} {1} definitief verwijderd |
| Any tip is much appreciated | Elke fooi wordt zeer gewaardeerd |
| Send _anonymous report | _Anoniem rapport versturen |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Dit is een vervolgrapport op het eerste rapport van deze pc. Bij die eerste uitvoering moesten sommige bestanden ongemoeid worden gelaten, omdat Windows Installer mogelijk bezig was of werk had dat op een herstart wachtte. Dit rapport laat zien hoe de uitvoering van vandaag is gegaan, zodat ik kan zien of die bestanden deze keer konden worden opgeruimd. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Het rapport voegt je resultaat toe aan [deze grafiek] op GitHub, die laat zien hoeveel ruimte mensen met InstallerClean vrijmaken. Het bevat ook deze technische gegevens, die me helpen eventuele bugs op te sporen: |
| How much space was freed, and how many files were moved or deleted | Hoeveel ruimte er is vrijgemaakt en hoeveel bestanden er zijn verplaatst of verwijderd |
| How long the scan took, and how long a Move or Delete took and whether it finished | Hoe lang de scan duurde, en hoe lang Verplaatsen of Verwijderen duurde en of het is voltooid |
| How many files were left alone, and why | Hoeveel bestanden ongemoeid zijn gelaten en waarom |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Welke Windows je hebt en op welke taal die is ingesteld, en welke versie van InstallerClean je hebt uitgevoerd |
| Anything that went wrong | Alles wat er misging |
| How many files your first run left alone, and why (only in a rare follow-up report) | Hoeveel bestanden je eerste uitvoering ongemoeid liet en waarom (alleen in een zeldzaam vervolgrapport) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Een willekeurige code die voor dit rapport wordt gemaakt, zodat het maar één keer wordt geteld als het vaker wordt verzonden |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Op die code na zijn dit allemaal getallen of labels. Niets in het rapport noemt jou, je pc, je bestanden of je programma's, en ik zie je IP-adres nooit. |
| See exactly what's sent | Precies zien wat er wordt verstuurd |

## Summaries and counts

| English | Nederlands |
| --- | --- |
| {0} file left alone | {0} bestand ongemoeid gelaten |
| {0} files left alone | {0} bestanden ongemoeid gelaten |
| {0} unneeded file to clean up | {0} overbodig bestand om op te ruimen |
| {0} unneeded files to clean up | {0} overbodige bestanden om op te ruimen |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows heeft een vermelding van {0} bestand dat niet in {InstallerFolder} staat: {1}. In het dagelijks gebruik levert dat geen problemen op, maar bijwerken of verwijderen van dat programma kan mislukken. Open Details voor wat je kunt doen. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows heeft vermeldingen van {0} bestanden die niet in {InstallerFolder} staan: {1}. In het dagelijks gebruik leveren die geen problemen op, maar bijwerken of verwijderen van die programma's kan mislukken. Open Details voor wat je kunt doen. |
| {0} other program | {0} ander programma |
| {0} other programs | {0} andere programma's |
| {0} file with no program named in the records | {0} bestand waarbij de records geen programma noemen |
| {0} files with no program named in the records | {0} bestanden waarbij de records geen programma noemen |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean is gestopt met wachten op schijf {0}, dus heeft het de bestanden die het zonder die schijf niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra de schijf weer normaal reageert. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean is gestopt met wachten op {0}, dus heeft het de bestanden die het zonder die locatie niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra de locatie weer normaal reageert. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean is gestopt met wachten op meer dan één schijf of share ({0}), dus heeft het de bestanden die het zonder die schijven of shares niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra ze weer normaal reageren. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Windows Installer was bezig toen de scan begon, bijvoorbeeld met Windows Update of een programma dat werd geïnstalleerd of verwijderd, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Klik op Opnieuw scannen zodra dat klaar is. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Een eerdere Windows Installer-installatie was nog niet afgerond toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die installatie is afgerond, ongemoeid gelaten. Herstart Windows. Een installatie die op een herstart wacht, gaat daarna verder, en de volgende keer dat je InstallerClean start, controleert het opnieuw. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows had een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Windows had een bestandswijziging klaarstaan voor de volgende herstart toen de scan begon, en InstallerClean kon niet zien welke bestanden die raakt, dus heeft het de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean kon een Windows-instelling die het controleert niet lezen, en kon dus niet zien of Windows Installer bezig was of werk had dat op een herstart wachtte toen de scan begon. InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon, dus heeft het de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon. Windows gaf een fout: {0} (fout {1}). InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Windows Installer had iets onafgerond staan toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat dat is afgerond, ongemoeid gelaten. Klik op Opnieuw scannen zodra dat is afgerond. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | De klok van deze pc is tijdens de scan teruggesprongen of achter gaan lopen, dus heeft InstallerClean de bestanden waarvan het niet kon zien of ze net waren toegevoegd of gewijzigd, ongemoeid gelaten. Klik op Opnieuw scannen. |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}<br>Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin. Een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.<br>Je kunt het zelf terugzetten in {InstallerFolder}. Als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan terug te zetten. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}<br>Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin. Een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.<br>Je kunt ze zelf terugzetten in {InstallerFolder}. Als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert ze ook bij elke scan terug te zetten. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean kon het terugzetten van installatiebestanden die een eerder Verplaatsen of Verwijderen in zijn tijdelijke map in {InstallerFolder} had opzijgezet, niet afronden. Het probeert het bij elke scan opnieuw. |
| {0} of {1} {2} | {0} van {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} om op te ruimen ({2}) |
| {0} file left alone ({1}) | {0} bestand ongemoeid gelaten ({1}) |
| {0} files left alone ({1}) | {0} bestanden ongemoeid gelaten ({1}) |
| {0} missing | {0} ontbreekt |
| {0} missing | {0} ontbreken |

## Confirmation dialogs

| English | Nederlands |
| --- | --- |
| Move {0} {1} ({2})? | {0} {1} verplaatsen ({2})? |
| This file will be moved to: | Dit bestand gaat naar: |
| These files will be moved to: | Deze bestanden gaan naar: |
| Delete {0} {1} ({2})? | {0} {1} verwijderen ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Dit bestand wordt definitief verwijderd. Dat kan veilig, maar wil je een back-up, gebruik dan Verplaatsen. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Deze bestanden worden definitief verwijderd. Dat kan veilig, maar wil je een back-up, gebruik dan Verplaatsen. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Die map staat op dezelfde schijf, dus de ruimte komt pas vrij als je hem verwijdert. Kies een map op een andere schijf als je de ruimte meteen wilt hebben. |

## Error messages

| English | Nederlands |
| --- | --- |
| This is also recorded in {0}. | Dit wordt ook vastgelegd in {0}. |
| Access denied | Toegang geweigerd |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows heeft InstallerClean de toegang geweigerd, dus het is gestopt. Er is niets verwijderd.<br><br>InstallerClean draaide al als administrator, dus opnieuw starten op die manier helpt niet. Windows zegt er niet bij wat er precies weigerde, dus er valt niets gerichts te proberen. |
| InstallerClean stopped | InstallerClean is gestopt |
| Scan failed | Scan mislukt |
| Nothing has been removed. | Er is niets verwijderd. |
| No file has been listed as safe to delete and nothing has been removed. | Er is geen enkel bestand aangemerkt als veilig te verwijderen en er is niets verwijderd. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Sommige records van Windows Installer op deze pc konden niet worden gelezen, dus InstallerClean kan niet vaststellen welke bestanden in {InstallerFolder} nog nodig zijn, en is gestopt. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer weigerde InstallerClean te laten zien wat er geïnstalleerd is. InstallerClean draaide al als administrator, dus het nogmaals als administrator uitvoeren verandert niets. Zonder die lijst is er geen veilige manier om te bepalen welke bestanden in de cache nog nodig zijn, dus InstallerClean is gestopt. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer kon InstallerClean geen leesbare lijst van de geïnstalleerde programma's geven: het las {1} {2} en daarna kwam een vermelding onleesbaar terug (foutcode {0}). In plaats van met een half gelezen lijst te werken is InstallerClean gestopt. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer heeft het einde van de lijst met geïnstalleerde programma's nooit gemeld: InstallerClean las {2} {3} en heeft het daarna na {0} vermeldingen opgegeven (laatste foutcode {1}). Een lijst zonder einde is niet te vertrouwen, dus InstallerClean is gestopt. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer heeft het einde van de patchlijst van een programma nooit gemeld: InstallerClean las {2} {3} en heeft het daarna na {0} vermeldingen opgegeven (laatste foutcode {1}). Een lijst zonder einde is niet te vertrouwen, dus InstallerClean is gestopt. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean kon de Windows Installer-records niet koppelen aan de inhoud van {InstallerFolder}. Bijna niets waarnaar de records verwijzen staat daar werkelijk, en bijna niets van wat daar staat wordt door een record genoemd, waardoor er niets als overbodig kon worden aangemerkt. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean kon de Windows Installer-records niet koppelen aan de inhoud van {InstallerFolder}. De map bevat wel bestanden, maar geen enkel record verwijst naar iets daarin, waardoor er niets als overbodig kon worden aangemerkt. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean kan {InstallerFolder} op deze pc niet scannen. Windows meldt die map als {0}, en InstallerClean scant alleen een Installer-map die Windows op zijn eigen pad meldt. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows meldt dat {InstallerFolder} niet bestaat op deze pc, dus InstallerClean is gestopt. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows meldde een fout toen InstallerClean de bestanden in {InstallerFolder} probeerde op te sommen, dus het kon geen volledige lijst krijgen en is gestopt. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean kon niet genoeg van de Windows Installer-records lezen om zeker te weten wat er nog nodig is: de lijst met geïnstalleerde programma's kwam onvolledig terug, en dezelfde records rechtstreeks uit het register lezen leverde ook fouten op. Een bestand kon er verweesd uitzien enkel doordat het record dat het benoemt een van de onleesbare was, dus InstallerClean is gestopt. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean kreeg Windows niet zover het echte pad van {InstallerFolder} te bepalen, dus van geen enkel bestand kon worden aangetoond dat het erin staat en er is dus niets aangemerkt als veilig te verwijderen. Deze scan vond niets omdat die controle mislukte, niet omdat de map schoon is. |
| Invalid destination | Ongeldige bestemming |
| Move stopped | Verplaatsen gestopt |
| Delete stopped | Verwijderen gestopt |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean is gestopt omdat de Windows Installer-records bleven veranderen terwijl het de bestanden controleerde, wat gebeurt terwijl er programma's worden geïnstalleerd of bijgewerkt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean is gestopt omdat Windows niet toestond dat het de registersleutels bewaakt waarin Windows Installer zijn records bijhoudt, dus kan het niet zien of die veranderen terwijl het bezig is. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean kon een map die het in {InstallerFolder} nodig heeft niet aanmaken (Windows-fout {0}), dus het heeft niets verplaatst of verwijderd. Probeer het opnieuw. Als het blijft gebeuren, laat het me dan alsjeblieft weten via Een probleem melden in Over, met het foutnummer erbij. |
| Couldn't use that backup folder | Kon die back-upmap niet gebruiken |
| Move failed | Verplaatsen mislukt |
| Delete failed | Verwijderen mislukt |
| Setting not saved | Instelling niet opgeslagen |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | De wijziging kon niet worden opgeslagen. InstallerClean gaat bij de volgende start terug naar de vorige instelling. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | De taal is niet gewijzigd, omdat InstallerClean de instelling niet kon opslaan. |
| The destination cannot be inside the Windows Installer folder. | De bestemming mag niet in de Windows Installer-map liggen. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | De bestemming {0} verwijst naar een locatie onder een Windows-systeemmap. Kies een pad buiten %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% en %ProgramData%. |
| Not enough space | Onvoldoende ruimte |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Er is te weinig plek op {0}<br><br>Vereist: {1}<br>Beschikbaar: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Je hebt geen schrijfrechten voor {0}.<br>Probeer een map in je gebruikersprofiel of op een schijf die van jou is. |
| The path {0} is too long for Windows. Pick a shorter path. | Het pad {0} is te lang voor Windows. Kies een korter pad. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | De map {0} bestaat niet en kon niet worden aangemaakt. Controleer de stationsletter of het netwerkpad. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows kan niet schrijven naar {0}.<br>Details in {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows kan niet schrijven naar {0}. Het crashlog kon niet worden weggeschreven. |
| Cannot write to {0}.<br>Details in {1}. | Kan niet schrijven naar {0}.<br>Details in {1}. |
| Cannot write to {0}. The crash log could not be written. | Kan niet schrijven naar {0}. Het crashlog kon niet worden weggeschreven. |
| File no longer exists. | Bestand bestaat niet meer. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean kon dit bestand niet verplaatsen, omdat Windows niet toeliet dat het zijn eigen eerdere kopie uit de back-upmap verwijderde. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean kon deze bestanden niet verplaatsen, omdat Windows niet toeliet dat het zijn eigen eerdere kopieën uit de back-upmap verwijderde. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Dit bestand is op een bijzondere manier opgeslagen waar InstallerClean niet aan komt, dus het is ongemoeid gelaten. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Deze bestanden zijn op een bijzondere manier opgeslagen waar InstallerClean niet aan komt, dus ze zijn ongemoeid gelaten. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Dit bestand staat niet rechtstreeks in de Windows Installer-map, dus het is ongemoeid gelaten. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Deze bestanden staan niet rechtstreeks in de Windows Installer-map, dus ze zijn ongemoeid gelaten. |
| Windows refused InstallerClean access, so this file was left in place. | Windows heeft InstallerClean de toegang geweigerd, dus dit bestand is blijven staan. |
| Windows refused InstallerClean access, so these files were left in place. | Windows heeft InstallerClean de toegang geweigerd, dus deze bestanden zijn blijven staan. |
| Another program is using this file, so it was left in place. Try again later. | Een ander programma gebruikt dit bestand, dus het is blijven staan. Probeer het later opnieuw. |
| Another program is using these files, so they were left in place. Try again later. | Een ander programma gebruikt deze bestanden, dus ze zijn blijven staan. Probeer het later opnieuw. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Dit bestand bleef veranderen terwijl InstallerClean ermee bezig was, dus het is blijven staan. Probeer het later opnieuw. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Deze bestanden bleven veranderen terwijl InstallerClean ermee bezig was, dus ze zijn blijven staan. Probeer het later opnieuw. |
| Reading or writing this file failed, so it was left in place. | Het lezen of schrijven van dit bestand is mislukt, dus het is blijven staan. |
| Reading or writing these files failed, so they were left in place. | Het lezen of schrijven van deze bestanden is mislukt, dus ze zijn blijven staan. |
| Something unexpected went wrong with this file, so it was left in place. | Er is iets onverwachts misgegaan met dit bestand, dus het is blijven staan. |
| Something unexpected went wrong with these files, so they were left in place. | Er is iets onverwachts misgegaan met deze bestanden, dus ze zijn blijven staan. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean heeft dit bestand opzijgezet voor een laatste controle en Windows stond niet toe dat het werd teruggezet. Het staat in {0}. De volgende scan probeert het opnieuw. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Weigert bestanden naar de Windows Installer-map te verplaatsen (bestemming: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | De back-upmap moet een volledig pad naar een map zijn, beginnend met een stationsletter of een netwerkshare (bijvoorbeeld D:\Backup of \\server\backup). InstallerClean kan deze niet gebruiken: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean kon de back-upmap niet meer bevestigen en is gestopt. Controleer {0}, klik daarna op Opnieuw scannen en probeer het opnieuw. |
| Cannot write to {0}. | Kan niet schrijven naar {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Je kunt bestanden opslaan in {0}, maar ze niet opnieuw openen, dus InstallerClean verplaatst er geen bestanden naartoe. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} leidt via een koppeling naar {1}, en Windows laat InstallerClean dit soort koppelingen op dit moment niet gebruiken. Kies in plaats daarvan {1} als back-upmap. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} loopt via een koppeling, en Windows laat InstallerClean dit soort koppelingen op dit moment niet gebruiken. Sluit InstallerClean, open het opnieuw en kies de map nog een keer, of kies een map die niet achter een koppeling ligt. |
| A file called '{0}' is already in the backup folder. | Er staat al een bestand met de naam '{0}' in de back-upmap. |

## Update check

| English | Nederlands |
| --- | --- |
| Check for updates | Controleren op updates |
| Checking... | Controleren... |
| Up to date. | Je bent bij. |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} is beschikbaar. Je hebt {1}. |
| It's strongly recommended to use the latest version. | Het wordt sterk aangeraden om de nieuwste versie te gebruiken. |
| Download it from GitHub | Download het van GitHub |
| Download .NET Framework 4.8 from Microsoft | Download .NET Framework 4.8 van Microsoft |
| Update now | Nu bijwerken |
| InstallerClean will close, update, then open and scan again. | InstallerClean sluit, werkt zichzelf bij, opent weer en scant opnieuw. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Deze kopie is met Scoop geïnstalleerd. Bijwerken doe je door InstallerClean te sluiten en dit uit te voeren: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Deze kopie is met Scoop voor alle gebruikers geïnstalleerd. Bijwerken doe je door InstallerClean te sluiten, een terminal als administrator te openen en dit uit te voeren: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Deze versie heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en open daarna InstallerClean om bij te werken. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} kan niet automatisch worden geïnstalleerd. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean kan niet vaststellen of het met zijn eigen setup is geïnstalleerd en kan zichzelf dus niet bijwerken. |
| Copied | Gekopieerd |
| Couldn't copy it. Select the command and copy it yourself. | Kopiëren is niet gelukt. Selecteer de opdracht en kopieer hem zelf. |
| _Continue without updating | _Doorgaan zonder bij te werken |
| Downloading InstallerClean {0}... | InstallerClean {0} downloaden... |
| Checking the download... | Download controleren... |
| The update couldn't be downloaded. | De update kon niet worden gedownload. |
| The update couldn't be installed. | De update kon niet worden geïnstalleerd. |
| What's new | Wat is er nieuw |
| Couldn't reach GitHub. Check your internet connection and try again. | Kon GitHub niet bereiken. Controleer je internetverbinding en probeer het opnieuw. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | De updatecontrole ontving een fout in plaats van de releasepagina van GitHub. Probeer het later opnieuw, of open [de releasepagina] in je browser. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | De updatecontrole kon uit het antwoord van GitHub niet opmaken welke versie de nieuwste is. Probeer het later opnieuw, of open [de releasepagina] in je browser. |
| The check timed out. Your connection to GitHub may be slow; try again. | De controle duurde te lang. Je verbinding met GitHub is mogelijk traag; probeer het opnieuw. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | De controle is om een onbekende reden mislukt. De details staan in {0}, mocht je het willen melden. |
| The check failed for an unknown reason. The crash log could not be written. | De controle is om een onbekende reden mislukt. Het crashlog kon niet worden weggeschreven. |

## Opening links in your browser

| English | Nederlands |
| --- | --- |
| Couldn't open your browser | Kon je browser niet openen |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | De link staat op je klembord, dus je kunt hem zelf plakken:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean kon de link ook niet naar je klembord kopiëren, dus hier is hij:<br><br>{0} |

## Startup and crashes

| English | Nederlands |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Het is al actief. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Er is een onverwachte fout opgetreden en InstallerClean moet worden afgesloten.<br><br>{0}<br><br>Details weggeschreven naar:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Er is een onverwachte fout opgetreden en InstallerClean moet worden afgesloten.<br><br>{0}<br><br>Het crashlog kon niet worden weggeschreven. |
| Startup error | Opstartfout |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean start niet omdat er naast het programma een bestand met de naam {0} staat, en InstallerClean wordt niet met zo'n bestand geleverd. Verwijder dat bestand en open InstallerClean daarna opnieuw.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean heeft Windows 10 versie 1607 of nieuwer, of Windows 11 nodig. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en open InstallerClean daarna opnieuw. |
| Failed to start ({0}). Details written to:<br>{1} | Starten mislukt ({0}). Details weggeschreven naar:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Starten mislukt ({0}). Het crashlog kon niet worden weggeschreven. |
| Administrator rights needed | Administratorrechten nodig |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean heeft administratorrechten nodig om elk programma te zien dat op deze pc is geïnstalleerd, en draait niet als administrator, dus het scant niet. Er is niets gewijzigd.<br><br>Voer InstallerClean opnieuw uit als administrator. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log legt onafgevangen fouten van InstallerClean vast.<br># Met verhoogde rechten kunnen de foutmeldingen van het framework<br># bestandspaden uit de lopende sessie bevatten (waaronder profielen<br># van andere gebruikers die door Windows Installer-query's zijn<br># opgesomd). Meldingen over netwerkfouten bij de updatecontrole of<br># de POST van het rapport kunnen de bestemmings-URL en het<br># opgeloste IP- of proxyadres bevatten. Regels over onleesbare<br># Windows Installer-records kunnen een Windows-account-SID<br># (S-1-5-21-...) en de productcodes van geïnstalleerde software<br># bevatten.<br># Verwijder alle drie de soorten gegevens voordat je dit bestand<br># aan een openbaar bugrapport toevoegt.<br> |

## Tooltips (hover text)

| English | Nederlands |
| --- | --- |
| Any tip is much appreciated | Elke fooi wordt zeer gewaardeerd |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Annulering aangevraagd. InstallerClean wacht tot de huidige stap een stoppunt bereikt. Dit kan enkele seconden duren bij zware I/O of een aanroep naar de MSI-database. |
| Close | Sluiten |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Eigenlijk zou ik geld moeten vragen voor InstallerClean, want het is ontzettend veel werk geweest, maar ik wil het gratis houden zodat het zoveel mogelijk mensen helpt. Jouw donatie maakt het de moeite waard en wordt zeer gewaardeerd. |
| A star helps other people find it | Een ster helpt anderen het te vinden |
| Minimise | Minimaliseren |
| Move the unneeded files to the backup folder | De overbodige bestanden naar de back-upmap verplaatsen |
| Move the unneeded files to a backup folder. You'll choose it next. | De overbodige bestanden naar een back-upmap verplaatsen. Die kies je hierna. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | De overbodige bestanden naar de back-upmap verplaatsen. Die staat op dezelfde schijf, dus de ruimte komt pas vrij als je die map verwijdert. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | De overbodige bestanden definitief verwijderen. Gebruik Verplaatsen als je jezelf eerst wilt overtuigen dat alles goed is. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Naam van het onderwerp uit het ingebedde Authenticode-certificaat. Niet via de certificaatketen geverifieerd. |
| Change language. The program will restart. | Taal wijzigen. Het programma start opnieuw. |

## Screen reader labels

| English | Nederlands |
| --- | --- |
| Leave a tip | Fooi geven |
| Leave a tip | Fooi geven |
| Leave a tip | Fooi geven |
| Cancel operation | Bewerking annuleren |
| Cancel scan | Scan annuleren |
| Cancel startup scan | Opstartscan annuleren |
| Carry on without it, drive {0} | Doorgaan zonder te wachten, schijf {0} |
| Carry on without it, {0} | Doorgaan zonder te wachten, {0} |
| Close | Sluiten |
| Close window | Venster sluiten |
| Close result and return to main window | Resultaat sluiten en terug naar het hoofdvenster |
| Leave a star on github | Geef een ster op github |
| Minimise | Minimaliseren |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Definitief verwijderen haalt de overbodige bestanden weg. Annuleren sluit het venster zonder iets te verwijderen. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Verplaatsen zet de overbodige bestanden in de gekozen doelmap. Annuleren laat ze waar ze zijn. |
| Say thanks | Zeg bedankt |
| Check for updates | Controleren op updates |
| Checks github's releases page for a newer version. | Kijkt op de releasepagina van github of er een nieuwere versie is. |
| Opens the readme on github in your browser. | Opent het readme-bestand op github in je browser. |
| Opens this version's release page on github in your browser. | Opent de pagina van deze versie op github in je browser. |
| Opens the issue tracker on github.com in your browser. | Opent de issue-tracker op github.com in je browser. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Toont de licenties van de lettertypen, pictogrammen en code die InstallerClean bevat. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Als dit is aangevinkt, kijkt InstallerClean bij het starten op github of er een nieuwere versie is. |
| Download it from github | Download het van github |
| Opens InstallerClean's releases on github in your browser, newest first. | Opent de releases van InstallerClean op github in je browser, de nieuwste eerst. |
| Download .NET Framework 4.8 from Microsoft | Download .NET Framework 4.8 van Microsoft |
| Copy the command | De opdracht kopiëren |
| Scoop's update command | Bijwerkopdracht van Scoop |
| Opens the licence file on github.com in your browser. | Opent het licentiebestand op github.com in je browser. |
| Backup folder | Back-upmap |
| Patches | Patches |
| Product details | Productgegevens |
| Backup folder | Back-upmap |
| Operation progress | Voortgang van de bewerking |
| Scan {InstallerFolder} again | {InstallerFolder} opnieuw scannen |
| Scanning progress | Voortgang van de scan |
| Startup scan progress | Voortgang van de opstartscan |
| Details, unneeded files | Details, overbodige bestanden |
| Available for cleanup. | Beschikbaar om op te ruimen. |
| Details, files left alone | Details, ongemoeid gelaten bestanden |
| Read-only inventory. | Alleen-lezen overzicht. |
| Sorted by {0}, ascending | Gesorteerd op {0}, oplopend |
| Sorted by {0}, descending | Gesorteerd op {0}, aflopend |
| Scan results | Scanresultaten |
| Result details | Resultaatdetails |
| File details | Bestandsdetails |
| Product details | Productgegevens |
| Dialog text | Dialoogtekst |
| Waiting for a drive or share | Wachten op een schijf of share |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Bestanden die niet konden worden verwerkt |
| Explains this folder, and how to recover a file, in the README | Legt uit wat deze map is en hoe je een bestand terugzet, in het README-bestand |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Druk op Alt+{1} om door te gaan zonder te wachten. {2} |
| What the report holds | Wat het rapport bevat |
| What the report holds | Wat het rapport bevat |
| Change language | Taal wijzigen |
| The program will restart. | Het programma start opnieuw. |

## File picker

| English | Nederlands |
| --- | --- |
| Choose destination folder for moved files | Kies de doelmap voor de verplaatste bestanden |

## Version

| English | Nederlands |
| --- | --- |
| Version {0} | Versie {0} |

## Word forms (singular and plural)

| English | Nederlands |
| --- | --- |
| file | bestand |
| files | bestanden |
| error | fout |
| errors | fouten |
| package | pakket |
| packages | pakketten |
| product | product |
| products | producten |
| patch | patch |
| patches | patches |

## Sizes and times

| English | Nederlands |
| --- | --- |
| ,  | ,  |
| drive {0} | schijf {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | minder dan een seconde |
| {0:F1} seconds | {0:F1} seconden |

## Command-line tool (installerclean-cli)

| English | Nederlands |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Kan {0} niet als back-upmap gebruiken: de map leidt via een koppeling naar {1}, en Windows laat InstallerClean die koppeling op dit moment niet gebruiken. Gebruik in plaats daarvan {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Kan {0} niet als back-upmap gebruiken: de map loopt via een koppeling die Windows InstallerClean op dit moment niet laat gebruiken. Start InstallerClean opnieuw of gebruik een map die niet achter een koppeling ligt. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en voer InstallerClean daarna opnieuw uit. |
| Error: unknown argument '{0}' | Fout: onbekend argument '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Fout: onverwacht extra argument '{0}'. Als de verplaatsingsmap een spatie bevat, zet dan het volledige pad tussen aanhalingstekens: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Fout: onverwacht extra argument '{0}'. /s en /d nemen geen verdere argumenten, en er kan maar één vlag per uitvoering worden gebruikt. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Fout: onverwacht extra argument '{0}'. /putback accepteert geen verdere argumenten. |
| Cancelling... | Annuleren... |
| Cancelled. | Geannuleerd. |
| Error: unexpected failure ({0}). Details written to {1}. | Fout: onverwachte crash ({0}). Details weggeschreven naar {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Fout: onverwachte crash ({0}). Het crashlog kon niet worden weggeschreven. |
| Scanning {InstallerFolder}... | {InstallerFolder} scannen... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | Deze scan heeft installatiebestanden teruggezet in {InstallerFolder} die een eerder Verplaatsen of Verwijderen had opzijgezet en niet had teruggezet: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | Deze scan kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig. Je kunt het zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan opnieuw. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | Deze scan kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig. Je kunt ze zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert het ook bij elke scan opnieuw. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean heeft installatiebestanden teruggezet in {InstallerFolder} die een eerder Verplaatsen of Verwijderen had opzijgezet en niet had teruggezet: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig. Je kunt het zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan opnieuw. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig. Je kunt ze zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert het ook bij elke scan opnieuw. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean kon het terugzetten van installatiebestanden die een eerder Verplaatsen of Verwijderen in zijn tijdelijke map in {InstallerFolder} had opzijgezet, niet afronden. Het probeert het bij elke scan opnieuw. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Wachten tot een andere uitvoering van InstallerClean klaar is met het terugzetten van bestanden in {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Een andere uitvoering van InstallerClean was nog bestanden aan het terugzetten in {InstallerFolder}, dus deze scan is doorgegaan zonder te wachten tot die klaar was. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Deze uitvoering heeft niets teruggezet: een andere uitvoering van InstallerClean was nog bestanden aan het terugzetten in {InstallerFolder} toen deze uitvoering stopte met erop te wachten. |
| Found {0} unneeded {1} to clean up ({2}). | {0} overbodige {1} gevonden om op te ruimen ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | {0} overbodig {1} gevonden om op te ruimen ({2}). |
| No unneeded files identified. | Geen overbodige bestanden geïdentificeerd. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows heeft een vermelding van {0} bestand dat niet in {InstallerFolder} staat: {1}. In het dagelijks gebruik levert dat geen problemen op, maar bijwerken of verwijderen van dat programma kan mislukken. Om het bestand terug te zetten heb je het installatieprogramma nodig van de versie die je al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft dit bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows heeft vermeldingen van {0} bestanden die niet in {InstallerFolder} staan: {1}. In het dagelijks gebruik leveren die geen problemen op, maar bijwerken of verwijderen van die programma's kan mislukken. Om een bestand terug te zetten heb je het installatieprogramma nodig van de versie die je van dat programma al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft het bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean is gestopt met wachten op schijf {0}, dus heeft het de bestanden die het zonder die schijf niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra de schijf weer normaal reageert. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean is gestopt met wachten op {0}, dus heeft het de bestanden die het zonder die locatie niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra de locatie weer normaal reageert. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean is gestopt met wachten op meer dan één schijf of share ({0}), dus heeft het de bestanden die het zonder die schijven of shares niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra ze weer normaal reageren. |
| Deleting {0} unneeded {1}... | {0} overbodige {1} verwijderen... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | {0} overbodig {1} verwijderen... |
| Permanently deleted {0} unneeded {1}. | {0} overbodige {1} definitief verwijderd. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | {0} overbodig {1} definitief verwijderd. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Fout: er is geen bestemming voor het verplaatsen opgegeven. Gebruik /m PAD. (Een standaard die in de GUI is ingesteld, geldt per gebruiker en niet voor geplande taken of serviceaccounts.) |
| Error: destination cannot be inside the Windows Installer folder. | Fout: de bestemming mag niet in de Windows Installer-map liggen. |
| Error: destination must be a fully qualified path. Got: {0} | Fout: de bestemming moet een volledig gekwalificeerd pad zijn. Ontvangen: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Fout: de bestemming {0} komt uit onder een Windows-systeemmap. Kies een pad buiten %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% en %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Fout: onvoldoende ruimte op {0}. Deze bestanden verplaatsen vraagt {1} en er is {2} vrij. Er is niets verplaatst. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Fout: er is op dit moment iets bezig met Windows Installer, zoals Windows Update of een programma dat wordt geïnstalleerd of verwijderd. /m en /d zijn geblokkeerd zolang dat loopt. Probeer het opnieuw zodra het klaar is. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Fout: een eerdere Windows Installer-installatie is nog niet afgerond. /m en /d zijn geblokkeerd, dus InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows en voer de opdracht dan opnieuw uit. Een installatie die op een herstart wacht, gaat daarna verder. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Fout: Windows heeft een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart ({0}). /m en /d zijn geblokkeerd. Herstart Windows en probeer het dan opnieuw. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Fout: Windows heeft een bestandswijziging klaarstaan voor de volgende herstart, en InstallerClean kan niet zien welke bestanden die raakt, dus kan het niet uitsluiten dat ze in {InstallerFolder} staan. /m en /d zijn geblokkeerd. Herstart Windows en probeer het dan opnieuw. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Fout: InstallerClean kon een van de registerwaarden die het controleert voordat het {InstallerFolder} aanraakt niet lezen, en kan dus niet zien of Windows Installer bezig is of werk heeft dat op een herstart wacht. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als het lezen dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Fout: InstallerClean kon niet controleren of Windows Installer bezig is, en kan dus een lopende installatie niet uitsluiten. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als de controle dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Fout: InstallerClean kon niet controleren of Windows Installer bezig is, omdat Windows een fout gaf: {0} (fout {1}), en kan dus een lopende installatie niet uitsluiten. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als de controle dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Fout: Windows Installer draait nog, zoals het een paar minuten doet nadat een programma is geïnstalleerd, bijgewerkt of verwijderd, en zolang het venster van een installatieprogramma open blijft staan. /m en /d zijn geblokkeerd totdat het is gestopt. Probeer het over een paar minuten opnieuw. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Fout: Windows Installer heeft iets onafgerond staan, dus /m en /d zijn geblokkeerd en InstallerClean raakt {InstallerFolder} niet aan. Probeer het opnieuw zodra dat voorbij is. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Wachten tot Windows Installer klaar is. InstallerClean gaat vanzelf verder zodra dat zo is. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Wachten tot Windows Installer stopt. Meestal stopt het binnen een paar minuten vanzelf, en dan gaat InstallerClean verder. Als Windows Update updates installeert, laat het dan afronden. Als er een installatievenster van een programma openstaat, rond de installatie dan af of sluit het venster. Of druk op Ctrl+C om te annuleren en probeer het later opnieuw. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Wachten op een installatie die niet is afgerond. Als er niets wordt geïnstalleerd, druk dan op Ctrl+C en herstart Windows. |
| Checking the remaining files again. | De resterende bestanden opnieuw controleren. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Fout: Windows Installer bleef 30 minuten bezig, dus InstallerClean is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. Voer de opdracht later opnieuw uit om verder te gaan. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Fout: de Windows Installer-records bleven veranderen terwijl InstallerClean de bestanden controleerde, wat gebeurt terwijl er programma's worden geïnstalleerd of bijgewerkt, dus het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. Probeer het opnieuw zodra de installaties klaar zijn. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Fout: Windows stond InstallerClean niet toe de registersleutels te bewaken waarin Windows Installer zijn records bijhoudt, dus kan het niet zien of die veranderen terwijl het bezig is, en het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Fout: InstallerClean kon een map die het in {InstallerFolder} nodig heeft niet aanmaken (Windows-fout {0}), dus het heeft niets verplaatst of verwijderd. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Windows Installer was bezig toen de scan begon, bijvoorbeeld met Windows Update of een programma dat werd geïnstalleerd of verwijderd, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra dat klaar is. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Een eerdere Windows Installer-installatie was nog niet afgerond toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die installatie is afgerond, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. Een installatie die op een herstart wacht, gaat daarna verder. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows had een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Windows had een bestandswijziging klaarstaan voor de volgende herstart toen de scan begon, en InstallerClean kon niet zien welke bestanden die raakt, dus heeft het de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean kon een Windows-instelling die het controleert niet lezen, en kon dus niet zien of Windows Installer bezig was of werk had dat op een herstart wachtte toen de scan begon. InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon, dus heeft het de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon. Windows gaf een fout: {0} (fout {1}). InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Windows Installer had iets onafgerond staan toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat dat is afgerond, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra dat is afgerond. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | De klok van deze pc is tijdens de scan teruggesprongen of achter gaan lopen, dus heeft InstallerClean de bestanden waarvan het niet kon zien of ze net waren toegevoegd of gewijzigd, ongemoeid gelaten. Voer de opdracht opnieuw uit. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus kon het niet uitsluiten dat een bestand halverwege alsnog nodig zou zijn. Er is niets verwijderd. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus kon het niet uitsluiten dat een bestand halverwege alsnog nodig zou zijn. Er is niets verplaatst. |
| Moving {0} unneeded {1} to {2}... | {0} overbodige {1} verplaatsen naar {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | {0} overbodig {1} verplaatsen naar {2}... |
| Moved {0} unneeded {1}. | {0} overbodige {1} verplaatst. |
| Moved {0} unneeded {1}.<br>_(one form)_ | {0} overbodig {1} verplaatst. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Controleer of je programma's nog gewoon bijwerken en verwijderen, en verwijder daarna {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Je kunt de overtollige kopie van een installatiebestand verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}. Het bestand zelf is niet verplaatst en staat nog in {InstallerFolder}. Windows liet InstallerClean de kopie niet verwijderen. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Je kunt de overtollige kopieën van installatiebestanden verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}. De bestanden zelf zijn niet verplaatst en staan nog in {InstallerFolder}. Windows liet InstallerClean de kopieën niet verwijderen. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean is gratis. Heb je er iets aan gehad, dan wordt een fooi zeer gewaardeerd: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Nu bijwerken? Het wordt sterk aangeraden om de nieuwste versie te gebruiken. [{0}/{1}] |
| Y | J |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Na een minuut geen antwoord, dus InstallerClean werkt bij zonder te vragen, zoals wanneer er niemand is om te antwoorden. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Een anoniem rapport van deze uitvoering versturen? Het is opgeslagen in {0}. Typ ? om te zien wat erin staat. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Een anoniem vervolgrapport op het eerste rapport van deze pc versturen? Bij die eerste uitvoering moesten sommige bestanden ongemoeid worden gelaten, omdat Windows Installer mogelijk bezig was of werk had dat op een herstart wachtte. Dit rapport laat zien hoe de uitvoering van vandaag is gegaan. Het is opgeslagen in {0}. Typ ? om te zien wat erin staat. [{1}/{2}/?] |
| the chart at {0} | de grafiek op {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Het rapport voegt je resultaat toe aan {0}, die laat zien hoeveel ruimte mensen met InstallerClean vrijmaken. Het bevat ook deze technische gegevens, die me helpen eventuele bugs op te sporen: |
| The full report is printed below. | Het volledige rapport staat hieronder. |
| Report sent. Thank you. | Rapport verstuurd. Bedankt. |
| Report not sent. | Rapport niet verstuurd. |
| No answer after a minute. | Na een minuut geen antwoord. |
| Cancelled while sending the report. It may have arrived anyway. | Geannuleerd tijdens het versturen van het rapport. Het kan toch zijn aangekomen. |
| The report could not be sent. It is kept in {0}. | Het rapport kon niet worden verstuurd. Het wordt bewaard in {0}. |
| Sending a report left waiting by an earlier run. | Een rapport dat sinds een eerdere uitvoering wacht, wordt nu verstuurd. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | De nieuwe versie scant en toont wat hij vindt, zonder iets te verwijderen. Voer daarna /d opnieuw uit om te verwijderen. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | De nieuwe versie scant en toont wat hij vindt, zonder iets te verplaatsen. Voer daarna /m opnieuw uit om te verplaatsen. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean is in gebruik en kan zichzelf nu dus niet bijwerken. |
| Running {0} with InstallerClean {1} instead. | In plaats daarvan wordt {0} uitgevoerd met InstallerClean {1}. |
| The newer version couldn't be run. | De nieuwere versie kon niet worden uitgevoerd. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | {0} wordt uitgevoerd met InstallerClean {1}. Na afloop neemt deze versie de plaats van deze kopie in. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Deze versie heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en voer daarna InstallerClean opnieuw uit om bij te werken. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Het is eenvoudig ongedaan te maken. Verplaats ze vanuit {0} terug naar {InstallerFolder} en alles is weer zoals het was. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean kon de back-upmap niet meer bevestigen en is gestopt. Controleer {0} en voer de opdracht opnieuw uit. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Een ander InstallerClean-proces houdt de single-instance-vergrendeling vast (het venster van de app, een andere uitvoering via de opdrachtregel of het verwijderprogramma van InstallerClean). Exit 75 (tijdelijk); je kunt het later veilig opnieuw proberen. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Gestopt na het verwijderen van {0} van {1} {2}: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 2 (gedeeltelijk). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Gestopt na het verplaatsen van {0} van {1} {2} naar {3}: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 2 (gedeeltelijk). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Gestopt voordat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 75 (tijdelijk). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Gestopt voordat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 75 (tijdelijk). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Gestopt zonder dat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Het hierboven vermelde bestand kon niet worden verwijderd. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Gestopt zonder dat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. De {0} hierboven vermelde bestanden konden niet worden verwijderd. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Gestopt zonder dat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Het hierboven vermelde bestand kon niet worden verplaatst. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Gestopt zonder dat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. De {0} hierboven vermelde bestanden konden niet worden verplaatst. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean heeft administratorrechten nodig om elk programma te zien dat op deze pc is geïnstalleerd, en draait niet als administrator, dus het scant niet. Er is niets gewijzigd. Voer het opnieuw uit vanuit een prompt als administrator. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean heeft administratorrechten nodig om bestanden terug te zetten in {InstallerFolder}, en draait niet als administrator, dus het heeft niets teruggezet. Er is niets gewijzigd. Voer het opnieuw uit vanuit een prompt als administrator. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Opmerking: het schrijven naar het gebeurtenislogboek is mislukt. Controleer de machtigingen voor het logboek Toepassing of het groepsbeleid. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - {InstallerFolder} opschonen |
| Removes cached .msi and .msp files that no installed program still needs. | Verwijdert .msi/.msp die geen geïnstalleerd programma meer nodig heeft. |
| Needs an elevated (administrator) prompt and won't scan without one. | Vereist een prompt als administrator; anders scant het niet. |
| Usage: | Gebruik: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Deze helptekst weergeven (ook /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  De versie weergeven (ook -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  De kennisgevingen van derden weergeven |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Alleen scannen: overbodige bestanden tonen |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Definitief verwijderen wat overbodig is |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         Verplaatsen naar de opgeslagen back-upmap |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m PAD     Verplaatsen naar het opgegeven pad |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli blokkeert de prompt tot het klaar is, zodat een script<br>of geplande taak erop kan wachten. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Die map geldt per gebruiker; geplande of SYSTEM-taken vereisen /m PAD. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Voor het scannen controleert het of er een nieuwere versie van<br>InstallerClean is, tenzij “Automatisch controleren op updates” is<br>uitgeschakeld voor het account waaronder het draait. Als het<br>consolevenster op het scherm staat en de invoer en uitvoer niet zijn<br>omgeleid, vraagt het eerst toestemming, en werkt het bij als niemand<br>binnen een minuut antwoordt. In alle andere gevallen, bijvoorbeeld een<br>geplande taak die wordt uitgevoerd of er nu iemand is aangemeld of niet,<br>werkt het bij zonder te vragen. Voeg /noupdate toe om de controle over te<br>slaan. |
| Exit codes: | Afsluitcodes: |
|   0   success: the run did what it was asked |   0   geslaagd: de uitvoering deed wat gevraagd was |
|   1   nothing processed: the run failed or was refused |   1   niets verwerkt: de uitvoering is mislukt of is geweigerd |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   gedeeltelijk: een deel verwerkt, een deel niet (een fout of Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  tijdelijk: iets tijdelijks blokkeerde de uitvoering (zie de melding) |
|   130 cancelled (Ctrl+C) |   130 geannuleerd (Ctrl+C) |
