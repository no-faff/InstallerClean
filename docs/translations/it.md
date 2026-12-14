# InstallerClean in Italiano (Italian)

The text of InstallerClean's interface and command-line tool in English on the left, with the Italian translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Italian can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.it.resx`](../../src/InstallerClean.Core/Resources/Strings.it.resx), so do not edit it by hand. The Italian translation itself lives in [`gen-strings-it.mjs`](../../scripts/translations/gen-strings-it.mjs).

Where Italian needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Italiano |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Info programma |
| Files left alone | File non toccati |
| Unneeded files that are safe to delete | File non necessari, sicuri da eliminare |
| The anonymous report | Il rapporto anonimo |
| InstallerClean couldn't read the report. | InstallerClean non è riuscito a leggere il rapporto. |
| Third-party notices | Avvisi di terze parti |

## Section headings

| English | Italiano |
| --- | --- |
| PATCHES | PATCH |
| PRODUCT DETAILS | DETTAGLI PRODOTTO |
| BACKUP FOLDER | CARTELLA BACKUP |
| SAY THANKS | PER RINGRAZIARMI |

## Buttons and actions

| English | Italiano |
| --- | --- |
| _About | _Info programma |
| Copy | Copia |
| Cut | Taglia |
| Paste | Incolla |
| Select all | Seleziona tutto |
| _Browse... | S_foglia... |
| _Cancel | _Annulla |
| Carry on _without it | Continua _senza attendere |
| Check for _updates | Controlla _aggiornamenti |
| _Close | _Chiudi |
| _Close without tipping | _Chiudi senza fare una donazione |
| _Delete permanently | _Elimina definitivamente |
| _Done | _OK |
| Details | Dettagli |
| _Leave a tip | _Fai una donazione |
| Leave a tip | Fai una donazione |
| _Leave a tip | _Fai una donazione |
| Leave a _star on GitHub | Lascia una _stella su GitHub |
| Apache 2.0 licence | Licenza Apache 2.0 |
| _Move | _Sposta |
| Path to folder if you move rather than delete. | Percorso cartella salvataggio file se usi 'Sposta' anziché 'Elimina'. |
| _Re-scan | _Ripeti scansione |

## About window

| English | Italiano |
| --- | --- |
| Guide and FAQ | Guida e domande frequenti (FAQ) |
| What's new in this version | Novità di questa versione |
| Report a problem | Segnala un problema |
| Third-party notices | Avvisi di terze parti |
| Check for updates automatically | Controlla automaticamente gli aggiornamenti |

## Field labels

| English | Italiano |
| --- | --- |
| Reason | Motivo |
| Author | Autore |
| Application | Applicazione |
| Title | Titolo |
| Subject | Oggetto |
| Keywords | Parole chiave |
| Signing certificate | Certificato firma |
| File size | Dimensione file |
| Comment | Commento |
| Product name | Nome prodotto |
| File | File |
| Size | Dimensione |
| Patches | Patch |
| (unknown) | (sconosciuto) |
| (no program) | (nessun programma) |
| (patches only) | (solo patch) |
| missing | mancante |

## Status and progress

| English | Italiano |
| --- | --- |
| Scanning... | Scansione... |
| Cancelling... | Annullamento... |
| Starting scan... | Avvio scansione... |
| Asking Windows about installed software... | Richiesta a Windows elenco software installati... |
| Scanning installer cache folder... | Scansione cartella cache di installazione... |
| Checking registry for additional packages... | Controllo registro per altri pacchetti... |
| Matching files against installed programs... | Confronto file con programmi installati... |
| {0} of {1} | {0} di {1} |
| Checking remaining files... | Controllo file rimanenti... |
| Waiting for drive {0} to respond... | In attesa che l'unità {0} risponda... |
| Waiting for {0} to respond... | In attesa che {0} risponda... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | In attesa che InstallerClean finisca di rimettere al loro posto i file di un precedente Sposta o Elimina... |
| Any file InstallerClean can't check without it will be left alone. | Ogni file che InstallerClean non può controllare senza questa posizione non verrà toccato. |
| Scan complete ({0}) | Scansione completata ({0}) |
| Found {0} {1} you can safely delete. | {0} {1} che puoi eliminare in sicurezza. |
| Preparing destination folder... | Preparazione cartella destinazione... |
| Moving unneeded files... | Spostamento dei file non necessari... |
| Deleting unneeded files... | Eliminazione dei file non necessari... |
| Waiting for Windows Installer to finish... | In attesa che Windows Installer finisca... |
| Waiting for Windows Installer to stop... | In attesa che Windows Installer si arresti... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer è ancora in esecuzione su questo PC. Di solito si arresta da solo entro pochi minuti, e allora InstallerClean prosegue. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Se Windows Update sta installando aggiornamenti, lascia che finisca. Se è aperta la finestra di installazione di un programma, completa l'installazione o chiudila. |
| Or cancel, and try again later. | Oppure annulla e riprova più tardi. |
| Waiting so far: {0} | Attesa finora: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | In attesa di un'installazione non ancora terminata. Se non si sta installando nulla, annulla e riavvia Windows. |
| Checking the remaining files again... | Nuovo controllo dei file rimanenti... |
| Move cancelled. {0} of {1} {2} processed. | Spostamento annullato dopo {0} di {1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Eliminazione annullata dopo {0} di {1} {2}. |
| {0}. Details are in {1}. | {0}. Dettagli in {1}. |
| {0}. The crash log could not be written. | {0}. Non è stato possibile scrivere il file crash.log. |
| {0}. Details are in {1}. | {0}. Dettagli in {1}. |
| {0}. The crash log could not be written. | {0}. Non è stato possibile scrivere il file crash.log. |
| Access denied. Windows refused the scan. | Accesso negato. Windows ha rifiutato la scansione. |
| Scan stopped. | Scansione interrotta. |
| Scan cancelled. | Scansione annullata. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | Questa volta InstallerClean non è riuscito a leggere le impostazioni salvate, quindi la tua cartella di backup e le altre scelte non vengono mostrate. Chiudi InstallerClean e riaprilo per ritrovarle. |
| Ready | Pronto |
| Scan failed ({0}). Details in {1}. | Scansione non riuscita ({0}). Dettagli in {1}. |
| Scan failed ({0}). The crash log could not be written. | Scansione non riuscita ({0}). Non è stato possibile scrivere il file crash.log. |

## Main screen text

| English | Italiano |
| --- | --- |
| Any unneeded files below are safe to delete. | I file non necessari qui sotto possono essere eliminati in sicurezza. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Si trovano in {InstallerFolder}. InstallerClean interroga Windows per ogni programma installato: un file viene indicato come sicuro da eliminare quando nessun programma lo rivendica ({0}), oppure quando una patch più recente lo ha sostituito e nessun programma potrebbe tornare a esso ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Spostali in una cartella di backup a tua scelta, poi elimina quella cartella quando sei convinto che i programmi si aggiornino e si disinstallino ancora normalmente. Se ricopi i file in {InstallerFolder} ripristini tutto. Oppure eliminali definitivamente adesso. |
| Nothing scanned yet. | Ancora nessuna scansione. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Premi Ripeti scansione per cercare in {InstallerFolder} i file di installazione che nessun programma usa più. |
| Nothing to show until the next scan. | Niente da mostrare fino alla prossima scansione. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | La scansione eseguita dopo Sposta o Elimina non è terminata, quindi non c'è nessun elenco da mostrare. Premi Ripeti scansione per eseguire di nuovo la scansione di {InstallerFolder}. |
| What stopped it is recorded in {0}. | Il motivo dell'interruzione è registrato in {0}. |
| These files can't be cleaned up right now. | Al momento questi file non si possono ripulire. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Qualcosa sta usando Windows Installer in questo momento, ad esempio Windows Update o un programma in fase di installazione o di rimozione. Sposta ed Elimina sono in pausa mentre accade, così InstallerClean non tocca {InstallerFolder} finché non ha finito. Poi premi Ripeti scansione e tornano disponibili. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows ha negato a InstallerClean il permesso di controllare se Windows Installer è occupato, quindi Sposta ed Elimina sono in pausa e InstallerClean non tocca {InstallerFolder}. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se Windows continua a negarlo, questo non è un computer che InstallerClean possa pulire. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean non è riuscito a controllare se Windows Installer è occupato, quindi Sposta ed Elimina sono in pausa e InstallerClean non tocca {InstallerFolder}. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se continua a non riuscire a controllarlo, questo non è un computer che InstallerClean possa pulire. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean non è riuscito a controllare se Windows Installer è occupato, perché Windows ha restituito un errore: {0} (errore {1}). Sposta ed Elimina sono in pausa e InstallerClean non tocca {InstallerFolder}. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se continua a non riuscire a controllarlo, questo non è un computer che InstallerClean possa pulire. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer è ancora in esecuzione, come succede per qualche minuto dopo l'installazione, l'aggiornamento o la rimozione di un programma, e finché resta aperta la finestra di un programma di installazione. Finché non si ferma, InstallerClean non sposterà né eliminerà nulla. Chiudi qualsiasi programma di installazione aperto, attendi qualche minuto, poi premi Ripeti scansione. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Un'installazione precedente eseguita da Windows Installer non è terminata, quindi Sposta ed Elimina sono in pausa e InstallerClean non tocca {InstallerFolder}. Riavvia Windows. Un'installazione in attesa di un riavvio prosegue dopo il riavvio, e InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se questo messaggio ricompare, esegui di nuovo il programma di installazione dell'applicazione che si stava installando o rimuovendo, e Windows Installer proporrà di annullare le modifiche apportate dall'installazione non terminata. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows ha una modifica a {InstallerFolder} in attesa del prossimo riavvio, quindi Sposta ed Elimina sono in pausa. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows ha una modifica ai file in attesa del prossimo riavvio, e InstallerClean non riesce a capire quali file riguarda, quindi non può escludere che siano in {InstallerFolder}. Sposta ed Elimina sono in pausa. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean non è riuscito a leggere una delle impostazioni di Windows che controlla prima di toccare {InstallerFolder}, quindi non può sapere se Windows Installer è occupato o ha lavoro in attesa di un riavvio. Sposta ed Elimina sono in pausa. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se l'impostazione continua a non essere leggibile, questo non è un computer che InstallerClean possa pulire. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer ha qualcosa di non terminato, quindi Sposta ed Elimina sono in pausa e InstallerClean non tocca {InstallerFolder}. Quando si è risolto, premi Ripeti scansione e tornano disponibili. |
| Select a file to view details. | Seleziona un file per vederne i dettagli. |
| Select a product to view details. | Seleziona un prodotto per vederne i dettagli. |
| No metadata available. | Nessun metadato disponibile. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Questo file di installazione manca. Ora non causa alcun problema, e non ne causerà fino al giorno in cui proverai ad aggiornare o disinstallare il programma a cui appartiene. Quel passaggio può allora fallire, perché Windows cerca questo file e non lo trova.<br><br>Per rimetterlo, ti serve il programma di installazione della versione che hai già. Procuratelo dal produttore del programma ed eseguilo sopra la copia esistente. Una versione più recente non va bene: dovrebbe prima rimuovere quella che hai, ed è proprio il passaggio che ha bisogno di questo file. Nemmeno disinstallare prima funziona, per lo stesso motivo. Questo dovrebbe ripristinare il file e lasciare intatte le tue impostazioni, ma Microsoft non lo garantisce. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | Il file README [spiega questa cartella], e come recuperare un file, con i termini di Microsoft. |
| (none) | (nessuna) |

## Reasons a file is unneeded

| English | Italiano |
| --- | --- |
| Orphaned | Orfano |
| Superseded | Sostituito |
| Obsoleted | Obsoleto |

## Completion screen

| English | Italiano |
| --- | --- |
| All clean | Tutto pulito |
| Nothing to clean up in {InstallerFolder} | Niente da eliminare in {InstallerFolder} |
| Scanned {0} {1} in {2} | Analizzati {0} {1} in {2} |
| No files can be deleted | Nessun file può essere eliminato |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Un file ({2}) non è stato toccato perché Windows indica che è cambiato dopo l'avvio della scansione. Se qualcosa si stava installando o aggiornando, ripeti la scansione quando ha finito. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) non sono stati toccati perché Windows indica che sono cambiati dopo l'avvio della scansione. Se qualcosa si stava installando o aggiornando, ripeti la scansione quando ha finito. |
| Delete that folder when you're satisfied all is well. | Elimina quella cartella quando sei convinto che vada tutto bene. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Elimina quella cartella quando sei convinto che vada tutto bene. Solo allora recuperi davvero lo spazio. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Puoi eliminare la copia in più di un file di installazione che InstallerClean ha lasciato nella tua cartella di backup: {0}<br>Il file in sé non è stato spostato ed è ancora in {InstallerFolder}. Windows non ha permesso a InstallerClean di eliminare la copia. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Puoi eliminare le copie in più di file di installazione che InstallerClean ha lasciato nella tua cartella di backup: {0}<br>I file in sé non sono stati spostati e sono ancora in {InstallerFolder}. Windows non ha permesso a InstallerClean di eliminare le copie. |
| {0} freed | Liberati {0} |
| {0} moved | Spostati {0} |
| Nothing was moved | Nessun file spostato |
| Nothing was deleted | Nessun file eliminato |
| {0} file could not be moved. | {0} file non è stato spostato. |
| {0} files could not be moved. | {0} file non sono stati spostati. |
| {0} file could not be deleted. | {0} file non è stato eliminato. |
| {0} files could not be deleted. | {0} file non sono stati eliminati. |
| {0} {1} moved to: {2} | Spostato {0} {1} in: {2} |
| {0} {1} moved to: {2} | Spostati {0} {1} in: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} file non toccato. La scansione lo indicava come sicuro da eliminare, ma il controllo finale prima dello spostamento o dell'eliminazione non ha potuto confermarlo. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} file non toccati. La scansione li indicava come sicuri da eliminare, ma il controllo finale prima dello spostamento o dell'eliminazione non ha potuto confermarlo. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Spostati {0} di {1} {2} in {3} prima dell'annullamento. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Eliminati definitivamente {0} di {1} {2} prima dell'annullamento. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Annullarlo è semplice. Rispostali in {InstallerFolder} e tornerà tutto com'era. |
| {0} {1} permanently deleted | {0} {1} eliminato definitivamente |
| {0} {1} permanently deleted | {0} {1} eliminati definitivamente |
| Any tip is much appreciated | Ogni donazione è molto apprezzata |
| Send _anonymous report | Invia rapporto _anonimo |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Questo è un rapporto complementare al primo rapporto di questo PC. In quella prima esecuzione è stato necessario non toccare alcuni file perché forse Windows Installer era occupato o aveva operazioni in attesa di un riavvio. Questo rapporto mostra come è andata l'esecuzione di oggi, così posso vedere se stavolta è stato possibile ripulire quei file. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Il rapporto aggiunge il tuo risultato a [questo grafico] su GitHub, che mostra quanto spazio le persone stanno recuperando con InstallerClean. Contiene anche questi dettagli tecnici, che mi aiutano a individuare eventuali bug: |
| How much space was freed, and how many files were moved or deleted | Quanto spazio è stato liberato e quanti file sono stati spostati o eliminati |
| How long the scan took, and how long a Move or Delete took and whether it finished | Quanto è durata la scansione, quanto è durato Sposta o Elimina e se è arrivato alla fine |
| How many files were left alone, and why | Quanti file non sono stati toccati e perché |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Quale Windows hai e in quale lingua è impostato, e quale versione di InstallerClean hai eseguito |
| Anything that went wrong | Qualsiasi cosa sia andata storta |
| How many files your first run left alone, and why (only in a rare follow-up report) | Quanti file la tua prima esecuzione non ha toccato e perché (solo in un raro rapporto complementare) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Un codice casuale creato per questo rapporto, in modo che venga contato una sola volta se viene inviato più di una volta |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | A parte quel codice, ognuno di questi è un numero o un'etichetta. Niente nel rapporto indica te, il tuo PC, i tuoi file o i tuoi programmi, e non vedo mai il tuo indirizzo IP. |
| See exactly what's sent | Vedi esattamente cosa viene inviato |

## Summaries and counts

| English | Italiano |
| --- | --- |
| {0} file left alone | {0} file non toccato |
| {0} files left alone | {0} file non toccati |
| {0} unneeded file to clean up | {0} file non necessario che è possibile eliminare |
| {0} unneeded files to clean up | {0} file non necessari che è possibile eliminare |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows ha un record per {0} file che non è in {InstallerFolder}: {1}. Nell'uso quotidiano non crea problemi, ma un aggiornamento o una disinstallazione di quel programma può fallire. Apri Dettagli per sapere cosa fare. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows ha record per {0} file che non sono in {InstallerFolder}: {1}. Nell'uso quotidiano non creano problemi, ma un aggiornamento o una disinstallazione di quei programmi può fallire. Apri Dettagli per sapere cosa fare. |
| {0} other program | {0} altro programma |
| {0} other programs | {0} altri programmi |
| {0} file with no program named in the records | {0} file senza alcun programma nominato nei record |
| {0} files with no program named in the records | {0} file senza alcun programma nominato nei record |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean ha smesso di attendere l'unità {0}, perciò non ha toccato i file che senza quell'unità non poteva controllare. Premi Ripeti scansione quando torna a rispondere normalmente. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean ha smesso di attendere {0}, perciò non ha toccato i file che senza quella posizione non poteva controllare. Premi Ripeti scansione quando torna a rispondere normalmente. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean ha smesso di attendere più di un'unità o condivisione ({0}), perciò non ha toccato i file che senza di esse non poteva controllare. Premi Ripeti scansione quando tornano a rispondere normalmente. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | All'avvio della scansione, Windows Installer era occupato, ad esempio con Windows Update o con un programma in fase di installazione o di rimozione, perciò InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Premi Ripeti scansione quando Windows Installer ha finito. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | All'avvio della scansione, un'installazione precedente eseguita da Windows Installer non era terminata, perciò InstallerClean non ha toccato i file che non può controllare finché non sarà terminata. Riavvia Windows. Un'installazione in attesa di un riavvio prosegue dopo il riavvio, e InstallerClean controllerà di nuovo la prossima volta che lo avvii. Se questo messaggio ricompare, esegui di nuovo il programma di installazione dell'applicazione che si stava installando o rimuovendo, e Windows Installer proporrà di annullare le modifiche apportate dall'installazione non terminata. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, Windows aveva una modifica a {InstallerFolder} in attesa del prossimo riavvio, perciò InstallerClean non ha toccato i file che non può controllare finché quella modifica non viene applicata. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, Windows aveva una modifica ai file in attesa del prossimo riavvio, e InstallerClean non è riuscito a capire quali file riguarda, perciò non ha toccato i file che non può controllare finché quella modifica non viene applicata. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, Windows ha negato a InstallerClean il permesso di controllare se Windows Installer era occupato, perciò InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, InstallerClean non è riuscito a leggere un'impostazione di Windows che controlla, quindi non ha potuto sapere se Windows Installer era occupato o aveva lavoro in attesa di un riavvio. Non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, InstallerClean non è riuscito a controllare se Windows Installer era occupato, perciò non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | All'avvio della scansione, InstallerClean non è riuscito a controllare se Windows Installer era occupato. Windows ha restituito un errore: {0} (errore {1}). InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows. InstallerClean controllerà di nuovo la prossima volta che lo avvii. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | All'avvio della scansione, Windows Installer aveva qualcosa di non terminato, perciò InstallerClean non ha toccato i file che non può controllare finché Windows Installer non ha finito. Premi Ripeti scansione quando Windows Installer ha finito. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | L'orologio di questo PC è tornato indietro o ha perso tempo durante la scansione, perciò InstallerClean non ha toccato i file di cui non poteva sapere se fossero appena stati aggiunti o modificati. Premi Ripeti scansione. |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean non è riuscito a rimettere questo file di installazione in {InstallerFolder}: {0}<br>Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo. Un precedente Sposta o Elimina ve l'ha lasciato, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.<br>Puoi rimetterlo tu stesso in {InstallerFolder}. Se Windows segnala che esiste già un file con lo stesso nome, scegli “Ignora questo file”. InstallerClean prova anche a rimetterlo al suo posto ogni volta che esegue una scansione. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean non è riuscito a rimettere questi file di installazione in {InstallerFolder}: {0}<br>Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo. Un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno per riparare, modificare o rimuovere un programma.<br>Puoi rimetterli tu stesso in {InstallerFolder}. Se Windows segnala che esistono già file con gli stessi nomi, scegli “Ignora questi file”. InstallerClean prova anche a rimetterli al loro posto ogni volta che esegue una scansione. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean non è riuscito a finire di rimettere al loro posto i file di installazione che un precedente Sposta o Elimina aveva messo da parte nella sua cartella temporanea in {InstallerFolder}. InstallerClean riprova ogni volta che esegue una scansione. |
| {0} of {1} {2} | {0} di {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} da eliminare ({2}) |
| {0} file left alone ({1}) | {0} file non toccato ({1}) |
| {0} files left alone ({1}) | {0} file non toccati ({1}) |
| {0} missing | {0} mancante |
| {0} missing | {0} mancanti |

## Confirmation dialogs

| English | Italiano |
| --- | --- |
| Move {0} {1} ({2})? | Vuoi spostare {0} {1} ({2})? |
| This file will be moved to: | Questo file verrà spostato in: |
| These files will be moved to: | Questi file verranno spostati in: |
| Delete {0} {1} ({2})? | Vuoi eliminare {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Questo file verrà eliminato definitivamente. È un'operazione sicura, ma se vuoi una copia di riserva usa invece Sposta. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Questi file verranno eliminati definitivamente. È un'operazione sicura, ma se vuoi una copia di riserva usa invece Sposta. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Quella cartella è sulla stessa unità, quindi lo spazio non torna finché non la elimini. Scegli invece una cartella su un'altra unità se vuoi lo spazio subito. |

## Error messages

| English | Italiano |
| --- | --- |
| This is also recorded in {0}. | Questo viene registrato anche in {0}. |
| Access denied | Accesso negato |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows ha negato l'accesso a InstallerClean, che si è quindi fermato. Non è stato rimosso nulla.<br><br>InstallerClean era già in esecuzione come amministratore, quindi riavviarlo in quel modo non serve. Windows non dice altro su che cosa abbia negato l'accesso, quindi non c'è nulla di specifico da provare. |
| InstallerClean stopped | InstallerClean si è fermato |
| Scan failed | Scansione non riuscita |
| Nothing has been removed. | Non è stato rimosso nulla. |
| No file has been listed as safe to delete and nothing has been removed. | Nessun file è stato indicato come sicuro da eliminare e non è stato rimosso nulla. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Non è stato possibile leggere alcuni dei record di Windows Installer su questo PC, quindi InstallerClean non può stabilire quali file in {InstallerFolder} servono ancora, e si è fermato. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer ha impedito a InstallerClean di elencare ciò che è installato. InstallerClean era già in esecuzione come amministratore, quindi eseguirlo di nuovo come amministratore non cambia nulla. Senza quell'elenco non c'è modo sicuro di sapere quali file nella cache servono ancora, quindi InstallerClean si è fermato. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer non è riuscito a fornire a InstallerClean un elenco leggibile dei programmi installati: ha letto {1} {2}, poi una voce è tornata illeggibile (codice di errore {0}). Invece di lavorare su un elenco letto solo in parte, InstallerClean si è fermato. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer non ha mai segnalato la fine dell'elenco dei programmi installati: InstallerClean ha letto {2} {3}, poi ha rinunciato dopo {0} voci (ultimo codice di errore {1}). Di un elenco senza fine non ci si può fidare, quindi InstallerClean si è fermato. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer non ha mai segnalato la fine dell'elenco delle patch di un programma: InstallerClean ha letto {2} {3}, poi ha rinunciato dopo {0} voci (ultimo codice di errore {1}). Di un elenco senza fine non ci si può fidare, quindi InstallerClean si è fermato. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean non è riuscito a far corrispondere i record di Windows Installer con il contenuto di {InstallerFolder}. Quasi nulla di ciò che i record indicano si trova davvero lì, e quasi nulla di ciò che è lì è nominato da un record, quindi non si è potuto dimostrare che qualche file fosse non necessario. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean non è riuscito a far corrispondere i record di Windows Installer con il contenuto di {InstallerFolder}. La cartella contiene file, ma nemmeno un record indica qualcosa al suo interno, quindi non si è potuto dimostrare che qualche file fosse non necessario. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean non può eseguire la scansione di {InstallerFolder} su questo PC. Windows indica questa cartella come {0}, e InstallerClean esegue la scansione solo di una cartella Installer che Windows indica nel suo stesso percorso. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows segnala che {InstallerFolder} non esiste su questo PC, quindi InstallerClean si è fermato. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows ha segnalato un errore quando InstallerClean ha provato a elencare i file in {InstallerFolder}, quindi non è riuscito a ottenerne l'elenco completo e si è fermato. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean non è riuscito a leggere abbastanza dei record di Windows Installer per essere sicuro di che cosa serva ancora: l'elenco dei programmi installati è tornato incompleto, e leggere gli stessi record direttamente dal registro di sistema ha dato errori a sua volta. Un file potrebbe sembrare orfano solo perché il record che lo nomina era fra quelli illeggibili, quindi InstallerClean si è fermato. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean non è riuscito a far risolvere a Windows il vero percorso di {InstallerFolder}, quindi non si è potuto dimostrare che qualche file fosse al suo interno e nessuno è stato indicato come sicuro da eliminare. Questa scansione non ha trovato nulla perché quel controllo non è riuscito, non perché la cartella sia pulita. |
| Invalid destination | Destinazione non valida |
| Move stopped | Spostamento interrotto |
| Delete stopped | Eliminazione interrotta |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean si è fermato perché i record di Windows Installer hanno continuato a cambiare mentre controllava i file, cosa che succede quando si installano o aggiornano programmi. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean si è fermato perché Windows non gli ha permesso di monitorare le chiavi di registro in cui Windows Installer conserva i propri record, quindi non può sapere se cambiano mentre lavora. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean non è riuscito a creare in {InstallerFolder} una cartella che gli serve (errore di Windows {0}), quindi non ha spostato né eliminato nulla. Riprova. Se continua a succedere, per favore fammelo sapere con Segnala un problema in Info programma, indicando il numero di errore. |
| Couldn't use that backup folder | Impossibile usare quella cartella di backup |
| Move failed | Spostamento non riuscito |
| Delete failed | Eliminazione non riuscita |
| Setting not saved | Impostazione non salvata |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Impossibile salvare la modifica. Al prossimo avvio InstallerClean tornerà all'impostazione precedente. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | La lingua non è stata cambiata perché InstallerClean non ha potuto salvare l'impostazione. |
| The destination cannot be inside the Windows Installer folder. | La destinazione non può trovarsi all'interno della cartella di Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | La destinazione {0} si risolve dentro una cartella di sistema di Windows. Scegli un percorso fuori da %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% e %ProgramData%. |
| Not enough space | Spazio insufficiente |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Non c'è abbastanza posto in {0}<br><br>Necessario: {1}<br>Disponibile: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Non hai i permessi per scrivere in {0}.<br>Prova una cartella nel profilo utente o in un'unità di tua proprietà. |
| The path {0} is too long for Windows. Pick a shorter path. | Il percorso {0} è troppo lungo per Windows. Scegli un percorso più corto. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | La cartella {0} non esiste e non è stato possibile crearla. Controlla la lettera dell'unità o il percorso di rete. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows non può scrivere in {0}.<br>Dettagli in {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows non può scrivere in {0}. Non è stato possibile scrivere il file crash.log. |
| Cannot write to {0}.<br>Details in {1}. | Impossibile scrivere in {0}.<br>Dettagli in {1}. |
| Cannot write to {0}. The crash log could not be written. | Impossibile scrivere in {0}. Non è stato possibile scrivere il file crash.log. |
| File no longer exists. | Il file non esiste più. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean non è riuscito a spostare questo file, perché Windows non gli ha permesso di rimuovere la propria copia precedente dalla cartella di backup. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean non è riuscito a spostare questi file, perché Windows non gli ha permesso di rimuovere le proprie copie precedenti dalla cartella di backup. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Questo file è archiviato in un modo particolare su cui InstallerClean non interviene, quindi non è stato toccato. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Questi file sono archiviati in un modo particolare su cui InstallerClean non interviene, quindi non sono stati toccati. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Questo file non si trova direttamente nella cartella di Windows Installer, quindi non è stato toccato. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Questi file non si trovano direttamente nella cartella di Windows Installer, quindi non sono stati toccati. |
| Windows refused InstallerClean access, so this file was left in place. | Windows ha negato l'accesso a InstallerClean, quindi questo file è stato lasciato al suo posto. |
| Windows refused InstallerClean access, so these files were left in place. | Windows ha negato l'accesso a InstallerClean, quindi questi file sono stati lasciati al loro posto. |
| Another program is using this file, so it was left in place. Try again later. | Un altro programma sta usando questo file, quindi è stato lasciato al suo posto. Riprova più tardi. |
| Another program is using these files, so they were left in place. Try again later. | Un altro programma sta usando questi file, quindi sono stati lasciati al loro posto. Riprova più tardi. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Questo file continuava a cambiare mentre InstallerClean ci stava lavorando, quindi è stato lasciato al suo posto. Riprova più tardi. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Questi file continuavano a cambiare mentre InstallerClean ci stava lavorando, quindi sono stati lasciati al loro posto. Riprova più tardi. |
| Reading or writing this file failed, so it was left in place. | La lettura o la scrittura di questo file non è riuscita, quindi è stato lasciato al suo posto. |
| Reading or writing these files failed, so they were left in place. | La lettura o la scrittura di questi file non è riuscita, quindi sono stati lasciati al loro posto. |
| Something unexpected went wrong with this file, so it was left in place. | Qualcosa di inatteso è andato storto con questo file, quindi è stato lasciato al suo posto. |
| Something unexpected went wrong with these files, so they were left in place. | Qualcosa di inatteso è andato storto con questi file, quindi sono stati lasciati al loro posto. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean ha messo da parte questo file per un ultimo controllo e Windows non gli ha permesso di rimetterlo al suo posto. Si trova in {0}. La prossima scansione riproverà. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Spostamento dei file nella cartella di Windows Installer rifiutato (destinazione: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | La cartella di backup deve essere un percorso completo a una cartella, che inizia con una lettera di unità o una condivisione di rete (ad esempio D:\Backup, oppure \\server\backup). InstallerClean non può usare questo: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean non è più riuscito a confermare la cartella di backup, quindi si è fermato. Controlla {0}, poi Ripeti scansione e riprova. |
| Cannot write to {0}. | Impossibile scrivere in {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Puoi salvare file in {0} ma non riaprirli, quindi InstallerClean non sposterà file lì. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} porta a {1} tramite un collegamento, e Windows al momento non consente a InstallerClean di usare collegamenti come questo. Scegli invece {1} come cartella di backup. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} passa attraverso un collegamento, e Windows al momento non consente a InstallerClean di usare collegamenti come questo. Chiudi InstallerClean, riaprilo e scegli di nuovo la cartella, oppure scegli una cartella che non sia dietro un collegamento. |
| A file called '{0}' is already in the backup folder. | Un file di nome '{0}' è già nella cartella di backup. |

## Update check

| English | Italiano |
| --- | --- |
| Check for updates | Controlla aggiornamenti |
| Checking... | Controllo aggiornamenti... |
| Up to date. | Versione aggiornata. |
| InstallerClean {0} is available. You have {1}. | È disponibile InstallerClean {0}. Hai la versione {1}. |
| It's strongly recommended to use the latest version. | Si consiglia vivamente di usare la versione più recente. |
| Download it from GitHub | Scaricalo da GitHub |
| Download .NET Framework 4.8 from Microsoft | Scarica .NET Framework 4.8 da Microsoft |
| Update now | Aggiorna ora |
| InstallerClean will close, update, then open and scan again. | InstallerClean verrà chiuso, aggiornato, quindi riaperto e ripeterà la scansione. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Questa copia è stata installata da Scoop. Per aggiornarla, chiudi InstallerClean ed esegui: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Questa copia è stata installata da Scoop per tutti gli utenti. Per aggiornarla, chiudi InstallerClean, apri un terminale come amministratore ed esegui: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Questa versione richiede .NET Framework 4.8. Installalo dal sito di Microsoft, riavvia il PC, poi apri InstallerClean per aggiornare. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} non può essere installato automaticamente. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean non riesce a stabilire se è stato installato dal suo programma di installazione, quindi non può aggiornarsi. |
| Copied | Copiato |
| Couldn't copy it. Select the command and copy it yourself. | Impossibile copiarlo. Seleziona il comando e copialo a mano. |
| _Continue without updating | _Continua senza aggiornare |
| Downloading InstallerClean {0}... | Download di InstallerClean {0}... |
| Checking the download... | Verifica del download... |
| The update couldn't be downloaded. | Non è stato possibile scaricare l'aggiornamento. |
| The update couldn't be installed. | Non è stato possibile installare l'aggiornamento. |
| What's new | Novità |
| Couldn't reach GitHub. Check your internet connection and try again. | Impossibile raggiungere GitHub. Controlla la connessione internet e riprova. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Il controllo degli aggiornamenti ha ricevuto un errore invece della pagina delle release di GitHub. Riprova più tardi, o apri [la pagina delle release] nel browser. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Il controllo degli aggiornamenti non è riuscito a capire dalla risposta di GitHub quale sia la versione più recente. Riprova più tardi, o apri [la pagina delle release] nel browser. |
| The check timed out. Your connection to GitHub may be slow; try again. | Il controllo è scaduto. La connessione a GitHub potrebbe essere lenta; riprova. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Il controllo non è riuscito per un motivo sconosciuto. I dettagli sono in {0}, se devi segnalarlo. |
| The check failed for an unknown reason. The crash log could not be written. | Il controllo non è riuscito per un motivo sconosciuto. Non è stato possibile scrivere il file crash.log. |

## Opening links in your browser

| English | Italiano |
| --- | --- |
| Couldn't open your browser | Impossibile aprire il browser |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Il link è negli appunti, così puoi incollarlo tu:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean non è riuscito nemmeno a copiare il link negli appunti, eccolo:<br><br>{0} |

## Startup and crashes

| English | Italiano |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | È già in esecuzione. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Si è verificato un errore imprevisto e InstallerClean verrà chiuso.<br><br>{0}<br><br>Dettagli salvati in:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Si è verificato un errore imprevisto e InstallerClean verrà chiuso.<br><br>{0}<br><br>Non è stato possibile scrivere il file crash.log. |
| Startup error | Errore in avvio |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean non si avvia perché accanto ad esso c'è un file chiamato {0}, e InstallerClean non ne include nessuno. Elimina quel file, poi apri di nuovo InstallerClean.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean richiede Windows 10 versione 1607 o successiva, oppure Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean richiede .NET Framework 4.8. Installalo dal sito di Microsoft, riavvia il PC, poi apri di nuovo InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | Avvio non riuscito ({0}). Dettagli salvati in:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Avvio non riuscito ({0}). Non è stato possibile scrivere il file crash.log. |
| Administrator rights needed | Servono i diritti di amministratore |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean ha bisogno dei diritti di amministratore per vedere tutti i programmi installati su questo PC e non è in esecuzione come amministratore, quindi non eseguirà la scansione. Non è stato modificato nulla.<br><br>Esegui di nuovo InstallerClean come amministratore. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log raccoglie le eccezioni non gestite di InstallerClean.<br># Con privilegi elevati, i messaggi di eccezione del framework possono<br># includere percorsi di file della sessione in corso (compresi i<br># profili di altri utenti enumerati dalle query di Windows Installer).<br># I messaggi di errore di rete del controllo aggiornamenti o dell'invio<br># del registro dei risultati possono includere l'URL di destinazione e<br># l'indirizzo IP o proxy risolto. Le voci sui record di Windows<br># Installer illeggibili possono includere un SID di account Windows<br># (S-1-5-21-...) e i codici prodotto del software installato.<br># Rimuovi tutte e tre le categorie di dati prima di allegare questo<br># file a una segnalazione di bug pubblica.<br> |

## Tooltips (hover text)

| English | Italiano |
| --- | --- |
| Any tip is much appreciated | Ogni donazione è molto apprezzata |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Annullamento richiesto. InstallerClean sta aspettando che il passaggio in corso arrivi a un punto in cui fermarsi. Può richiedere qualche secondo durante operazioni di I/O intense o una chiamata al database MSI. |
| Close | Chiudi |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Dovrei proprio far pagare InstallerClean, perché mi è costato un'enorme quantità di lavoro, ma voglio mantenerlo gratuito perché aiuti quante più persone possibile. La tua donazione ripaga lo sforzo ed è molto apprezzata. |
| A star helps other people find it | Una stella aiuta altre persone a trovare InstallerClean |
| Minimise | Riduci a icona |
| Move the unneeded files to the backup folder | Sposta i file non necessari nella cartella di backup |
| Move the unneeded files to a backup folder. You'll choose it next. | Sposta i file non necessari in una cartella di backup. La scegli subito dopo. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Sposta i file non necessari nella cartella di backup. È sullo stesso disco, quindi non recuperi lo spazio finché non elimini quella cartella. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Elimina definitivamente i file non necessari. Usa invece Sposta se vuoi la possibilità di convincerti che vada tutto bene. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Nome soggetto dal certificato Authenticode incorporato. Catena non verificata. |
| Change language. The program will restart. | Cambia lingua. Il programma verrà riavviato. |

## Screen reader labels

| English | Italiano |
| --- | --- |
| Leave a tip | Fai una donazione |
| Leave a tip | Fai una donazione |
| Leave a tip | Fai una donazione |
| Cancel operation | Annulla operazione |
| Cancel scan | Annulla scansione |
| Cancel startup scan | Annulla scansione all'avvio |
| Carry on without it, drive {0} | Continua senza attendere, unità {0} |
| Carry on without it, {0} | Continua senza attendere, {0} |
| Close | Chiudi |
| Close window | Chiudi finestra |
| Close result and return to main window | Chiudi finestra risultato e torna alla finestra principale |
| Leave a star on github | Lascia una stella su github |
| Minimise | Riduci a icona |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Elimina definitivamente rimuove i file non necessari. Annulla chiude senza eliminare nulla. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | 'Sposta' colloca i file non necessari nella cartella destinazione scelta. 'Annulla' li lascia dove sono. |
| Say thanks | Per ringraziarmi |
| Check for updates | Controlla aggiornamenti |
| Checks github's releases page for a newer version. | Verifica sulla pagina release di github se esiste una versione più recente. |
| Opens the readme on github in your browser. | Apre readme su github nel browser. |
| Opens this version's release page on github in your browser. | Apre la pagina di questa versione su github nel browser. |
| Opens the issue tracker on github.com in your browser. | Apre elenco problemi (issue) in github.com nel browser. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Mostra le licenze di caratteri, icone e codice inclusi in InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Se selezionata, all'avvio InstallerClean verifica su github se è disponibile una versione più recente. |
| Download it from github | Scaricalo da github |
| Opens InstallerClean's releases on github in your browser, newest first. | Apre le release di InstallerClean su github nel browser, dalla più recente. |
| Download .NET Framework 4.8 from Microsoft | Scarica .NET Framework 4.8 da Microsoft |
| Copy the command | Copia il comando |
| Scoop's update command | Comando di aggiornamento di Scoop |
| Opens the licence file on github.com in your browser. | Apre file licenza in github.com nel browser. |
| Backup folder | Cartella backup |
| Patches | Patch |
| Product details | Dettagli prodotto |
| Backup folder | Cartella backup |
| Operation progress | Avanzamento operazione |
| Scan {InstallerFolder} again | Nuova scansione di {InstallerFolder} |
| Scanning progress | Avanzamento scansione |
| Startup scan progress | Avanzamento scansione all'avvio |
| Details, unneeded files | Dettagli, file non necessari |
| Available for cleanup. | Disponibili per la pulizia. |
| Details, files left alone | Dettagli, file non toccati |
| Read-only inventory. | Elenco sola lettura. |
| Sorted by {0}, ascending | Ordinati per {0}, crescente |
| Sorted by {0}, descending | Ordinati per {0}, decrescente |
| Scan results | Risultati scansione |
| Result details | Dettagli risultato |
| File details | Dettagli file |
| Product details | Dettagli del prodotto |
| Dialog text | Testo finestra di dialogo |
| Waiting for a drive or share | In attesa di un'unità o condivisione |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | File che non è stato possibile elaborare |
| Explains this folder, and how to recover a file, in the README | Spiega questa cartella, e come recuperare un file, nel README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Premi Alt+{1} per continuare senza attendere. {2} |
| What the report holds | Cosa contiene il rapporto |
| What the report holds | Cosa contiene il rapporto |
| Change language | Cambia lingua |
| The program will restart. | Il programma verrà riavviato. |

## File picker

| English | Italiano |
| --- | --- |
| Choose destination folder for moved files | Scegli la cartella destinazione per i file spostati |

## Version

| English | Italiano |
| --- | --- |
| Version {0} | Versione {0} |

## Word forms (singular and plural)

| English | Italiano |
| --- | --- |
| file | file |
| files | file |
| error | errore |
| errors | errori |
| package | pacchetto |
| packages | pacchetti |
| product | prodotto |
| products | prodotti |
| patch | patch |
| patches | patch |

## Sizes and times

| English | Italiano |
| --- | --- |
| ,  | ,  |
| drive {0} | unità {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | meno di un secondo |
| {0:F1} seconds | {0:F1} secondi |

## Command-line tool (installerclean-cli)

| English | Italiano |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Impossibile usare {0} come cartella di backup: porta a {1} tramite un collegamento che Windows al momento non consente a InstallerClean di usare. Usa invece {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Impossibile usare {0} come cartella di backup: passa attraverso un collegamento che Windows al momento non consente a InstallerClean di usare. Esegui di nuovo InstallerClean, oppure usa una cartella che non sia dietro un collegamento. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean richiede .NET Framework 4.8. Installalo dal sito di Microsoft, riavvia il PC, poi esegui di nuovo InstallerClean. |
| Error: unknown argument '{0}' | Errore: argomento sconosciuto '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Errore: argomento aggiuntivo imprevisto '{0}'. Se la cartella di destinazione contiene uno spazio, racchiudi l'intero percorso tra virgolette: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Errore: argomento aggiuntivo inatteso '{0}'. /s e /d non accettano altri argomenti, e si può usare una sola opzione per esecuzione. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Errore: argomento aggiuntivo imprevisto '{0}'. /putback non accetta altri argomenti. |
| Cancelling... | Annullamento... |
| Cancelled. | Operazione annullata. |
| Error: unexpected failure ({0}). Details written to {1}. | Errore: crash inatteso ({0}). Dettagli scritti in {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Errore: crash inatteso ({0}). Non è stato possibile scrivere il registro dei crash. |
| Scanning {InstallerFolder}... | Scansione di {InstallerFolder}... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | Questa scansione ha rimesso in {InstallerFolder} i file di installazione che un precedente Sposta o Elimina aveva messo da parte e non aveva rimesso al loro posto: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | Questa scansione non è riuscita a rimettere questo file di installazione in {InstallerFolder}: {0}. Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo; un precedente Sposta o Elimina ve l'ha lasciato, e Windows Installer potrebbe averne ancora bisogno. Puoi rimetterlo tu stesso in {InstallerFolder}; se Windows segnala che esiste già un file con lo stesso nome, scegli “Ignora questo file”. InstallerClean riprova anche ogni volta che esegue una scansione. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | Questa scansione non è riuscita a rimettere questi file di installazione in {InstallerFolder}: {0}. Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo; un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno. Puoi rimetterli tu stesso in {InstallerFolder}; se Windows segnala che esistono già file con gli stessi nomi, scegli “Ignora questi file”. InstallerClean riprova anche ogni volta che esegue una scansione. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean ha rimesso in {InstallerFolder} i file di installazione che un precedente Sposta o Elimina aveva messo da parte e non aveva rimesso al loro posto: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean non è riuscito a rimettere questo file di installazione in {InstallerFolder}: {0}. Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo; un precedente Sposta o Elimina ve l'ha lasciato, e Windows Installer potrebbe averne ancora bisogno. Puoi rimetterlo tu stesso in {InstallerFolder}; se Windows segnala che esiste già un file con lo stesso nome, scegli “Ignora questo file”. InstallerClean riprova anche ogni volta che esegue una scansione. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean non è riuscito a rimettere questi file di installazione in {InstallerFolder}: {0}. Prima di spostare o eliminare un file, InstallerClean lo mette da parte nella propria cartella temporanea lì presente per un ultimo controllo; un precedente Sposta o Elimina ve li ha lasciati, e Windows Installer potrebbe averne ancora bisogno. Puoi rimetterli tu stesso in {InstallerFolder}; se Windows segnala che esistono già file con gli stessi nomi, scegli “Ignora questi file”. InstallerClean riprova anche ogni volta che esegue una scansione. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean non è riuscito a finire di rimettere al loro posto i file di installazione che un precedente Sposta o Elimina aveva messo da parte nella sua cartella temporanea in {InstallerFolder}. InstallerClean riprova ogni volta che esegue una scansione. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | In attesa che un'altra esecuzione di InstallerClean finisca di rimettere i file in {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Un'altra esecuzione di InstallerClean stava ancora rimettendo i file in {InstallerFolder}, quindi questa scansione è proseguita senza attendere che finisse. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Questa esecuzione non ha rimesso nulla: un'altra esecuzione di InstallerClean stava ancora rimettendo i file in {InstallerFolder} quando questa ha smesso di attenderla. |
| Found {0} unneeded {1} to clean up ({2}). | Trovati {0} {1} non necessari da eliminare ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | Trovato {0} {1} non necessario da eliminare ({2}). |
| No unneeded files identified. | Nessun file non necessario identificato. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows ha un record per {0} file che non è in {InstallerFolder}: {1}. Nell'uso quotidiano non crea problemi, ma un aggiornamento o una disinstallazione di quel programma può fallire. Per rimettere il file, ti serve il programma di installazione della versione che hai già. Procuratelo dal produttore del programma ed eseguilo sopra la copia esistente. Una versione più recente non va bene: dovrebbe prima rimuovere quella che hai, ed è proprio il passaggio che ha bisogno di questo file. Nemmeno disinstallare prima funziona, per lo stesso motivo. Questo dovrebbe ripristinare il file e lasciare intatte le tue impostazioni, ma Microsoft non lo garantisce. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows ha record per {0} file che non sono in {InstallerFolder}: {1}. Nell'uso quotidiano non creano problemi, ma un aggiornamento o una disinstallazione di quei programmi può fallire. Per rimettere un file, ti serve il programma di installazione della versione di quel programma che hai già. Procuratelo dal produttore del programma ed eseguilo sopra la copia esistente. Una versione più recente non va bene: dovrebbe prima rimuovere quella che hai, ed è proprio il passaggio che ha bisogno del file. Nemmeno disinstallare prima funziona, per lo stesso motivo. Questo dovrebbe ripristinare il file e lasciare intatte le tue impostazioni, ma Microsoft non lo garantisce. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean ha smesso di attendere l'unità {0}, perciò non ha toccato i file che senza quell'unità non poteva controllare. Quando torna a rispondere normalmente, esegui di nuovo il comando. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean ha smesso di attendere {0}, perciò non ha toccato i file che senza quella posizione non poteva controllare. Quando torna a rispondere normalmente, esegui di nuovo il comando. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean ha smesso di attendere più di un'unità o condivisione ({0}), perciò non ha toccato i file che senza di esse non poteva controllare. Quando tornano a rispondere normalmente, esegui di nuovo il comando. |
| Deleting {0} unneeded {1}... | Eliminazione di {0} {1} non necessari... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | Eliminazione di {0} {1} non necessario... |
| Permanently deleted {0} unneeded {1}. | Eliminati definitivamente {0} {1} non necessari. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | Eliminato definitivamente {0} {1} non necessario. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Errore: nessuna destinazione di spostamento specificata. Usa /m PERCORSO. (Una destinazione predefinita impostata nella GUI è specifica per utente e non si applica alle esecuzioni pianificate o con account di servizio.) |
| Error: destination cannot be inside the Windows Installer folder. | Errore: la destinazione non può trovarsi all'interno della cartella di Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Errore: la destinazione deve essere un percorso completo. Ricevuto: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Errore: la destinazione {0} si risolve dentro una cartella di sistema di Windows. Scegli un percorso fuori da %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% e %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Errore: spazio insufficiente in {0}. Spostare questi file richiede {1} e ne sono liberi {2}. Non è stato spostato nulla. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Errore: qualcosa sta usando Windows Installer in questo momento, ad esempio Windows Update o un programma in fase di installazione o di rimozione. /m e /d sono bloccati mentre accade. Riprova quando ha finito. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Errore: un'installazione precedente eseguita da Windows Installer non è terminata. /m e /d sono bloccati, quindi InstallerClean non tocca {InstallerFolder}. Riavvia Windows, poi esegui di nuovo il comando. Un'installazione in attesa di un riavvio prosegue dopo il riavvio. Se questo messaggio ricompare, esegui di nuovo il programma di installazione dell'applicazione che si stava installando o rimuovendo, e Windows Installer proporrà di annullare le modifiche apportate dall'installazione non terminata. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Errore: Windows ha una modifica a {InstallerFolder} in attesa del prossimo riavvio ({0}). /m e /d sono bloccati. Riavvia Windows, poi riprova. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Errore: Windows ha una modifica ai file in attesa del prossimo riavvio, e InstallerClean non riesce a capire quali file riguarda, quindi non può escludere che siano in {InstallerFolder}. /m e /d sono bloccati. Riavvia Windows, poi riprova. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Errore: InstallerClean non è riuscito a leggere uno dei valori di registro che controlla prima di toccare {InstallerFolder}, quindi non può sapere se Windows Installer è occupato o ha lavoro in attesa di un riavvio. /m e /d sono bloccati. Riavvia Windows e riprova. Se la lettura continua a non riuscire, questo non è un computer che InstallerClean possa pulire. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Errore: InstallerClean non è riuscito a controllare se Windows Installer è occupato, quindi non può escludere un'installazione in corso. /m e /d sono bloccati. Riavvia Windows e riprova. Se il controllo continua a non riuscire, questo non è un computer che InstallerClean possa pulire. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Errore: InstallerClean non è riuscito a controllare se Windows Installer è occupato, perché Windows ha restituito un errore: {0} (errore {1}), quindi non può escludere un'installazione in corso. /m e /d sono bloccati. Riavvia Windows e riprova. Se il controllo continua a non riuscire, questo non è un computer che InstallerClean possa pulire. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Errore: Windows Installer è ancora in esecuzione, come succede per qualche minuto dopo l'installazione, l'aggiornamento o la rimozione di un programma, e finché resta aperta la finestra di un programma di installazione. /m e /d sono bloccati finché non si è fermato. Riprova tra qualche minuto. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Errore: Windows Installer ha qualcosa di non terminato, quindi /m e /d sono bloccati e InstallerClean non tocca {InstallerFolder}. Riprova quando si è risolto. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | In attesa che Windows Installer finisca. InstallerClean proseguirà da solo quando avrà finito. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | In attesa che Windows Installer si arresti. Di solito si arresta da solo entro pochi minuti, e allora InstallerClean prosegue. Se Windows Update sta installando aggiornamenti, lascia che finisca. Se è aperta la finestra di installazione di un programma, completa l'installazione o chiudila. Oppure premi Ctrl+C per annullare e riprova più tardi. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | In attesa di un'installazione non ancora terminata. Se non si sta installando nulla, premi Ctrl+C e riavvia Windows. |
| Checking the remaining files again. | Nuovo controllo dei file rimanenti. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Errore: Windows Installer è rimasto occupato per 30 minuti, quindi InstallerClean si è fermato. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. Esegui di nuovo il comando più tardi per proseguire. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Errore: i record di Windows Installer hanno continuato a cambiare mentre InstallerClean controllava i file, cosa che succede quando si installano o aggiornano programmi, quindi si è fermato. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. Riprova quando le installazioni saranno terminate. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Errore: Windows non ha permesso a InstallerClean di monitorare le chiavi di registro in cui Windows Installer conserva i propri record, quindi non può sapere se cambiano mentre lavora, e si è fermato. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Errore: InstallerClean non è riuscito a creare in {InstallerFolder} una cartella che gli serve (errore di Windows {0}), quindi non ha spostato né eliminato nulla. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Errore: Windows ha negato a InstallerClean il permesso di controllare se Windows Installer era occupato, quindi si è fermato. I file che aveva già spostato o eliminato restano tali. Gli altri non sono stati toccati. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | All'avvio della scansione, Windows Installer era occupato, ad esempio con Windows Update o con un programma in fase di installazione o di rimozione, perciò InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Esegui di nuovo il comando quando Windows Installer ha finito. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | All'avvio della scansione, un'installazione precedente eseguita da Windows Installer non era terminata, perciò InstallerClean non ha toccato i file che non può controllare finché non sarà terminata. Riavvia Windows, poi esegui di nuovo il comando. Un'installazione in attesa di un riavvio prosegue dopo il riavvio. Se questo messaggio ricompare, esegui di nuovo il programma di installazione dell'applicazione che si stava installando o rimuovendo, e Windows Installer proporrà di annullare le modifiche apportate dall'installazione non terminata. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | All'avvio della scansione, Windows aveva una modifica a {InstallerFolder} in attesa del prossimo riavvio, perciò InstallerClean non ha toccato i file che non può controllare finché quella modifica non viene applicata. Riavvia Windows, poi esegui di nuovo il comando. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | All'avvio della scansione, Windows aveva una modifica ai file in attesa del prossimo riavvio, e InstallerClean non è riuscito a capire quali file riguarda, perciò non ha toccato i file che non può controllare finché quella modifica non viene applicata. Riavvia Windows, poi esegui di nuovo il comando. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | All'avvio della scansione, Windows ha negato a InstallerClean il permesso di controllare se Windows Installer era occupato, perciò InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows, poi esegui di nuovo il comando. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | All'avvio della scansione, InstallerClean non è riuscito a leggere un'impostazione di Windows che controlla, quindi non ha potuto sapere se Windows Installer era occupato o aveva lavoro in attesa di un riavvio. Non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows, poi esegui di nuovo il comando. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | All'avvio della scansione, InstallerClean non è riuscito a controllare se Windows Installer era occupato, perciò non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows, poi esegui di nuovo il comando. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | All'avvio della scansione, InstallerClean non è riuscito a controllare se Windows Installer era occupato. Windows ha restituito un errore: {0} (errore {1}). InstallerClean non ha toccato i file che non può controllare mentre Windows Installer è occupato. Riavvia Windows, poi esegui di nuovo il comando. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | All'avvio della scansione, Windows Installer aveva qualcosa di non terminato, perciò InstallerClean non ha toccato i file che non può controllare finché Windows Installer non ha finito. Esegui di nuovo il comando quando Windows Installer ha finito. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | L'orologio di questo PC è tornato indietro o ha perso tempo durante la scansione, perciò InstallerClean non ha toccato i file di cui non poteva sapere se fossero appena stati aggiunti o modificati. Esegui di nuovo il comando. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Errore: Windows ha negato a InstallerClean il permesso di controllare se Windows Installer fosse occupato, quindi non ha potuto escludere che un file servisse a metà strada. Non è stato eliminato nulla. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Errore: Windows ha negato a InstallerClean il permesso di controllare se Windows Installer fosse occupato, quindi non ha potuto escludere che un file servisse a metà strada. Non è stato spostato nulla. |
| Moving {0} unneeded {1} to {2}... | Spostamento di {0} {1} non necessari in {2}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | Spostamento di {0} {1} non necessario in {2}... |
| Moved {0} unneeded {1}. | Spostati {0} {1} non necessari. |
| Moved {0} unneeded {1}.<br>_(one form)_ | Spostato {0} {1} non necessario. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Verifica che i tuoi programmi si aggiornino e si disinstallino ancora normalmente, poi elimina {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Puoi eliminare la copia in più di un file di installazione che InstallerClean ha lasciato nella tua cartella di backup: {0}. Il file in sé non è stato spostato ed è ancora in {InstallerFolder}. Windows non ha permesso a InstallerClean di eliminare la copia. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Puoi eliminare le copie in più di file di installazione che InstallerClean ha lasciato nella tua cartella di backup: {0}. I file in sé non sono stati spostati e sono ancora in {InstallerFolder}. Windows non ha permesso a InstallerClean di eliminare le copie. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean è gratuito. Se ti è stato utile, una donazione sarà molto apprezzata: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Aggiornare ora? Si consiglia vivamente di usare la versione più recente. [{0}/{1}] |
| Y | S |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Nessuna risposta dopo un minuto, quindi InstallerClean si aggiorna senza chiedere, come quando non c'è nessuno a rispondere. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Inviare un rapporto anonimo di questa esecuzione? È salvato in {0}. Digita ? per vedere cosa contiene. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Inviare un rapporto anonimo complementare al primo rapporto di questo PC? In quella prima esecuzione è stato necessario non toccare alcuni file perché forse Windows Installer era occupato o aveva operazioni in attesa di un riavvio. Questo rapporto mostra come è andata l'esecuzione di oggi. È salvato in {0}. Digita ? per vedere cosa contiene. [{1}/{2}/?] |
| the chart at {0} | questo grafico all'indirizzo {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Il rapporto aggiunge il tuo risultato a {0}, che mostra quanto spazio le persone stanno recuperando con InstallerClean. Contiene anche questi dettagli tecnici, che mi aiutano a individuare eventuali bug: |
| The full report is printed below. | Il rapporto completo è riportato qui sotto. |
| Report sent. Thank you. | Rapporto inviato. Grazie. |
| Report not sent. | Rapporto non inviato. |
| No answer after a minute. | Nessuna risposta dopo un minuto. |
| Cancelled while sending the report. It may have arrived anyway. | Annullato durante l’invio del rapporto. Potrebbe essere arrivato comunque. |
| The report could not be sent. It is kept in {0}. | Non è stato possibile inviare il rapporto. È conservato in {0}. |
| Sending a report left waiting by an earlier run. | Invio di un rapporto in attesa da un'esecuzione precedente. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | La nuova versione eseguirà la scansione ed elencherà ciò che trova, senza eliminare nulla. Per eliminare, esegui di nuovo /d al termine. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | La nuova versione eseguirà la scansione ed elencherà ciò che trova, senza spostare nulla. Per spostare, esegui di nuovo /m al termine. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean è in uso, quindi ora non può aggiornarsi. |
| Running {0} with InstallerClean {1} instead. | Si esegue invece {0} con InstallerClean {1}. |
| The newer version couldn't be run. | Non è stato possibile eseguire la versione più recente. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Si esegue {0} con InstallerClean {1}. Prenderà il posto di questa copia al termine dell'esecuzione. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Questa versione richiede .NET Framework 4.8. Installalo dal sito di Microsoft, riavvia il PC, poi esegui di nuovo InstallerClean per aggiornare. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Annullarlo è semplice. Rispostali da {0} in {InstallerFolder} e tornerà tutto com'era. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean non è più riuscito a confermare la cartella di backup, quindi si è fermato. Controlla {0}, poi esegui di nuovo il comando. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Un altro processo InstallerClean mantiene il blocco a istanza singola (la finestra dell'app, un'altra esecuzione dalla riga di comando o il programma di disinstallazione di InstallerClean). Codice di uscita 75 (transitorio); è sicuro riprovare più tardi. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Interrotto dopo aver eliminato {0} di {1} {2}: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Esegui di nuovo lo stesso comando. Codice di uscita 2 (parziale). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Interrotto dopo aver spostato {0} di {1} {2} in {3}: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Esegui di nuovo lo stesso comando. Codice di uscita 2 (parziale). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Interrotto prima di eliminare qualsiasi file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Esegui di nuovo lo stesso comando. Codice di uscita 75 (transitorio). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Interrotto prima di spostare qualsiasi file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Esegui di nuovo lo stesso comando. Codice di uscita 75 (transitorio). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Interrotto senza aver eliminato alcun file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Il file elencato sopra non ha potuto essere eliminato. Esegui di nuovo lo stesso comando. Codice di uscita 1 (errore). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Interrotto senza aver eliminato alcun file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. I {0} file elencati sopra non hanno potuto essere eliminati. Esegui di nuovo lo stesso comando. Codice di uscita 1 (errore). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Interrotto senza aver spostato alcun file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. Il file elencato sopra non ha potuto essere spostato. Esegui di nuovo lo stesso comando. Codice di uscita 1 (errore). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Interrotto senza aver spostato alcun file: InstallerClean non poteva più essere certo che nessun altro InstallerClean stesse agendo. I {0} file elencati sopra non hanno potuto essere spostati. Esegui di nuovo lo stesso comando. Codice di uscita 1 (errore). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean ha bisogno dei diritti di amministratore per vedere tutti i programmi installati su questo PC e non è in esecuzione come amministratore, quindi non eseguirà la scansione. Non è stato modificato nulla. Eseguilo di nuovo da un prompt come amministratore. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean ha bisogno dei diritti di amministratore per rimettere i file in {InstallerFolder} e non è in esecuzione come amministratore, quindi non ha rimesso nulla. Non è stato modificato nulla. Eseguilo di nuovo da un prompt come amministratore. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Nota: scrittura nel registro eventi non riuscita. Controlla i permessi del registro Applicazione o i Criteri di gruppo. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - pulizia di {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Rimuove i file .msi/.msp in cache che nessun programma installato usa più. |
| Needs an elevated (administrator) prompt and won't scan without one. | Richiede un prompt come amministratore; senza, non esegue la scansione. |
| Usage: | Utilizzo: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help       Mostra questa guida (anche /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version    Mostra la versione (anche -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices    Mostra gli avvisi di terze parti |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s           Solo scansione - elenca i superflui |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d           Elimina definitivamente i superflui |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m           Sposta nella cartella salvata |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m PERCORSO  Sposta nel percorso specificato |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli blocca il prompt finché non termina, così uno script<br>o un'operazione pianificata può attenderlo. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Cartella per utente; esecuzioni pianificate o SYSTEM: /m PERCORSO. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Prima della scansione controlla se esiste una versione più recente di<br>InstallerClean, a meno che l'opzione “Controlla automaticamente gli<br>aggiornamenti” sia disattivata per l'account con cui viene eseguito. Se la<br>sua finestra è visibile sullo schermo e nulla è reindirizzato in ingresso<br>o in uscita, chiede prima di aggiornare, e si aggiorna se nessuno risponde<br>entro un minuto. In qualsiasi altro caso, per esempio un'operazione<br>pianificata impostata per essere eseguita con o senza utente connesso, si<br>aggiorna senza chiedere.<br>Per saltare il controllo aggiungi '/noupdate'. |
| Exit codes: | Codici di uscita: |
|   0   success: the run did what it was asked |   0   riuscito: ha fatto quanto richiesto |
|   1   nothing processed: the run failed or was refused |   1   nulla elaborato: l'esecuzione è fallita o è stata rifiutata |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   parziale: alcuni elaborati, altri no (un errore o un Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  transitorio: qualcosa ha bloccato l'esecuzione (vedi il messaggio) |
|   130 cancelled (Ctrl+C) |   130 annullato (Ctrl+C) |
