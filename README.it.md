<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <strong>Italiano</strong> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Uno strumento open source per pulire in sicurezza <code>C:\Windows\Installer</code>, la cartella nascosta di Windows che si mangia in silenzio il tuo spazio su disco.</strong></p>

<p align="center"><em>Usalo ogni morte di papa. Magari liberi un po' di spazio. Poi passa ad altro, con una bella sensazione di pulito.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licenza: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Versione di GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-158k-brightgreen" alt="Download totali"></a>
</p>

- **Cosa:** `C:\Windows\Installer` è una cartella nascosta in cui Windows conserva gli installer e gli aggiornamenti dei programmi installati da un pacchetto `.msi`, come Adobe Acrobat Reader, LibreOffice e i runtime di Visual C++ che altri software si portano dietro. Col tempo accumula file di cui il PC non ha più bisogno. Pulizia disco e Sensore memoria, che fanno parte di Windows, la lasciano stare, e lo stesso fanno i programmi di pulizia di terze parti come CCleaner e BleachBit. InstallerClean fa una cosa sola: trova quei file e li elimina o li sposta in un backup.

- **Un paio di minuti ben spesi:** Eseguilo, soprattutto se uno strumento di analisi dello spazio su disco come [WinDirStat](https://github.com/windirstat/windirstat), WizTree o TreeSize ti ha mostrato che `C:\Windows\Installer` è grande, oppure se ti serve semplicemente più spazio sull'unità C:. Esegue la scansione da solo all'apertura, di solito in pochi secondi, e mostra quanto può liberare. Per eliminare i file basta un clic, più uno per confermare. Provalo e vedrai: la maggior parte dei PC ha un po' di spazio da liberare, e non serve sapere cosa siano quei file.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-1-light.svg"><img src="docs/quotes/it-1-light.svg" width="400" alt="Legally_Alienated, YouTube (tradotto dall&#x27;inglese): Wow, ho appena liberato quasi 200GB di spazio su disco - ho passato ore a cercare di capire dove finisse lo spazio sul mio PC di quasi 10 anni - ora lo so e posso rimediare, grazie mille"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-2-light.svg"><img src="docs/quotes/it-2-light.svg" width="400" alt="Un generoso donatore (tradotto dall&#x27;inglese): Facile da installare e da usare, e le istruzioni sono chiare. Ben fatto!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-3-light.svg"><img src="docs/quotes/it-3-light.svg" width="400" alt="Un generoso donatore (tradotto dall&#x27;inglese): Mi ha fatto recuperare 12 GB in 1 minuto. Top."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-4-light.svg"><img src="docs/quotes/it-4-light.svg" width="400" alt="BSRider, r/sysadmin (tradotto dall&#x27;inglese): Suggerirei di usare InstallerClean [...] perché ha un&#x27;opzione solo CLI (o portable se vuoi una GUI) che puoi semplicemente automatizzare con un&#x27;attività pianificata [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-5-light.svg"><img src="docs/quotes/it-5-light.svg" width="400" alt="leehelck4606, YouTube (tradotto dall&#x27;inglese): ho recuperato 4 gb con questo. non è molto, ma tutto fa brodo."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/it-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/it-6-light.svg"><img src="docs/quotes/it-6-light.svg" width="400" alt="Un generoso donatore (tradotto dall&#x27;inglese): Grazie per l&#x27;app! Ora posso continuare a usare il mio portatile!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-it-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-it-light.svg" />
    <img alt="Grafico a barre di quanti rapporti hanno liberato spazio e di quanto ne hanno liberato" src="docs/reports-it-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Quanto spazio:** Il grafico qui sopra mostra i risultati dei rapporti facoltativi inviati dall'app (grazie a tutti). Tra il <!-- reports-freedpct-start -->64%<!-- reports-freedpct-end --> che ha liberato spazio, la quantità mediana recuperata è di <!-- reports-median-start -->1,5 GB<!-- reports-median-end -->. Sono file di cui probabilmente non conoscevi l'esistenza e che stanno lì a occupare spazio. Il <!-- reports-over5gb-start -->20,6%<!-- reports-over5gb-end --> di *tutti* i computer ha recuperato 5 GB o più, e alcuni hanno liberato centinaia di GB. Più software basato su MSI installi, più file non necessari avrai.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Clicca per vedere</kbd> come sarebbe il grafico se i rapporti fossero un'immagine esatta di tutti i 158.144 download</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-it-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-it-scaled-light.svg" />
      <img alt="Grafico a barre di quanti download avrebbero liberato spazio e di quanto avrebbero liberato, ingrandito a partire dai rapporti" src="docs/reports-it-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**È sicuro:** Sì. Indica un file come eliminabile solo quando i record di Windows Installer, letti in due modi, mostrano che niente di installato sul PC ne ha bisogno, e controlla di nuovo ogni file subito prima di spostarlo o eliminarlo. Tutto ciò che non riesce a stabilire, lo lascia stare. [Come funziona](#come-funziona) entra nei dettagli. InstallerClean è stato scaricato più di 150.000 volte, e più di 6.000 PC hanno inviato il rapporto facoltativo e dettagliato su com'è andata la loro prima esecuzione. Fra i [problemi segnalati](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) dagli utenti, nessuno riguarda un danno causato dall'app; dove l'app ha sbagliato sui file, l'errore è stato dalla parte della prudenza, ed è stato corretto. Se gestisci i PC tramite WSUS o un punto di installazione condiviso, [leggi prima questo](#sysadmins).
- **Niente su di te:** Open source (Apache 2.0). Nessun account, nessuna pubblicità, nessun tracciamento, e niente che giri in background, a meno che un'operazione Sposta o Elimina non venga interrotta: in quel caso un'attività all'avvio rimette a posto i file. Quando lo avvii controlla su GitHub se c'è una versione più recente, cosa che puoi disattivare, e la prima volta che lo usi su un PC invia un rapporto anonimo su com'è andata l'esecuzione (e, in rari casi, un rapporto successivo), a meno che tu non tolga la spunta alla casella nella schermata dei risultati.
- **Come ottenerlo:** [Scarica l'ultima versione](../../releases/latest). Avvialo; supera [l'eventuale avviso di Windows](#unknown-publisher) e [la richiesta di amministratore](#admin). Sposta o elimina quello che trova. Fatto.

[![Sostienimi su Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Indice

- [La cartella di cui nessuno ti parla](#la-cartella-di-cui-nessuno-ti-parla)
- [La ricerca di aiuto](#la-ricerca-di-aiuto)
- [Cosa fa InstallerClean](#cosa-fa-installerclean)
- [Schermate](#schermate)
- [Come funziona](#come-funziona)
- [Download](#download)
  - [Controllare il file scaricato](#controllare-il-file-scaricato)
- [Domande frequenti](#domande-frequenti)
- [Riga di comando](#riga-di-comando)
  - [Se gestisci i PC tramite WSUS o un punto di installazione condiviso](#sysadmins)
- [Accessibilità](#accessibilità)
- [Politica di firma del codice](#politica-di-firma-del-codice)
- [Privacy](#privacy)
- [Cosa non fa](#cosa-non-fa)
- [Le alternative](#le-alternative)
- [Se dovesse mancare un file in C:\Windows\Installer](#recovery)
- [Requisiti](#requisiti)
- [Compilare dal codice sorgente](#compilare-dal-codice-sorgente)
- [Contribuire](#contribuire)
- [Sostieni il progetto](#sostieni-il-progetto)
- [Cronologia delle stelle](#cronologia-delle-stelle)
- [Licenza](#licenza)

---

## La cartella di cui nessuno ti parla

Su ogni PC Windows c'è una cartella nascosta chiamata `C:\Windows\Installer`. Ogni volta che installi un software che usa il sistema Windows Installer, o applichi una patch a Microsoft Office, Adobe Acrobat, Visual Studio o a qualunque altra applicazione basata su `.msi`, una copia di quell'installer o di quel file di patch `.msp` finisce in questa cartella, e lì resta.

Quando una patch più recente ne sostituisce una vecchia, restano entrambe. E restano anche gli installer del software che hai disinstallato tempo fa. DISM si occupa di tutt'altra cartella. Col tempo la cartella cresce: 1 GB, 5 GB, 20 GB, 50 GB. Sui computer con molto software basato su MSI (Acrobat è spesso il colpevole), può [superare i 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Non sono file temporanei che si ricreano da soli. Sono peso morto a tutti gli effetti: vecchi installer di software che non c'è più e patch sostituite più volte. Una volta spariti, non tornano più.

InstallerClean trova i file non necessari e li rimuove in sicurezza.

## La ricerca di aiuto

Se hai mai cercato aiuto per questa cartella, probabilmente sai come va a finire. Qualcuno con 180 GB in `C:\Windows\Installer` chiede come pulirla. Gli [dicono di eseguire Pulizia disco](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Ci prova. Libera 600 MB, nessuno dei quali da quella cartella (perché Pulizia disco non tocca `C:\Windows\Installer`). La discussione si spegne.

> *«Tutte le discussioni che ho trovato tendono a consigliare le stesse cose, che non risolvono il problema, e poi muoiono.»*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (tradotto dall'inglese)

Oppure gli dicono di non toccarla affatto. In una discussione, a qualcuno con una cartella Installer da 60 GB è stato detto di [«non metterci mano».](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Quando ha chiesto cosa avrebbe dovuto fare invece, la risposta è stata: *«Te l'ho appena detto.»*

Il consiglio abituale confonde due cose diverse. Eliminare file a caso ti impedisce di aggiornare o disinstallare i programmi a cui quei file appartenevano. Rimuovere soltanto i file che niente sul computer rivendica, o che Windows registra come sostituiti, no. InstallerClean fa la seconda cosa.

## Cosa fa InstallerClean

1. **Scansiona** `C:\Windows\Installer` alla ricerca di file `.msi` e `.msp`
2. **Chiede** a Windows Installer cosa serve ancora, e legge gli stessi record anche dal registro di sistema
3. **Non tocca** nessun file di cui un programma ha ancora bisogno, e tutto quello che le due letture non riescono a chiarire fra loro
4. **Ti dice quanto puoi liberare**, e quanto spazio occupano i file che non tocca, con finestre di dettaglio opzionali che elencano ogni file
5. **Rimuove i file non necessari**: li sposta in una cartella di backup che scegli tu, oppure li elimina definitivamente

## Schermate

<p>
  <img src="docs/screenshots/it/01-initial-scan.webp" alt="Schermata iniziale con il logo di InstallerClean al termine della scansione" width="900"><br>
  <em>Scansione iniziale.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/02-main-window.webp" alt="Finestra principale con 109 file non necessari da eliminare (5,56 GB) e 34 file non toccati (785,8 MB), il campo della cartella di backup e i pulsanti Elimina definitivamente e Sposta" width="900"><br>
  <em>Risultati: quanto è rimovibile, quanto non è stato toccato.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/03-details-safe-to-delete.webp" alt="Finestra «File non necessari, sicuri da eliminare» con l'elenco dei file rimovibili ordinati per dimensione, il motivo per cui ciascuno è rimovibile e i dettagli del file selezionato" width="900"><br>
  <em>Dettagli dei file che si possono eliminare: il motivo per cui ciascuno non serve, e quello che il file dice di sé.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/04-details-left-alone.webp" alt="Finestra «File non toccati» con l'elenco dei programmi installati e le informazioni che il pacchetto selezionato riporta su se stesso" width="900"><br>
  <em>Dettagli dei file non toccati: il programma a cui Windows dice che ciascuno appartiene, e quello che il file dice di sé.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/05-move-dialog.webp" alt="Conferma di spostamento che chiede di spostare 109 file (5,56 GB) nella cartella di backup scelta" width="900"><br>
  <em>Conferma prima di entrambe le azioni. Sposta mette i file al sicuro in una cartella che scegli tu. Oppure eliminali definitivamente.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/06-moving.webp" alt="Schermata di avanzamento durante lo spostamento: 71 di 109 file (61%), il file che si sta spostando e un pulsante Annulla" width="900"><br>
  <em>Lo spostamento in corso. Sulla stessa unità è immediato. Su un'altra unità, più GB ci sono più tempo ci vuole.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/07-success-done.webp" alt="Schermata di esito positivo con 5,56 GB liberati, 109 file spostati nella cartella di backup e l'invito a eliminare quella cartella quando è tutto a posto" width="900"><br>
  <em>Fatto. Spazio recuperato. File al sicuro nel backup finché non sei convinto che vada tutto bene. Poi elimina la cartella di backup.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/it/08-scanned-again-all-clean.webp" alt="Schermata «Tutto pulito» dopo una nuova scansione: niente da eliminare in C:\Windows\Installer" width="900"><br>
  <em>Dopo una nuova scansione. Non resta niente da pulire.</em>
  <br><br>
</p>

## Come funziona

Quando Windows Installer installa un programma, tiene una copia dell'installer (un file `.msi`) in `C:\Windows\Installer` e, quando applica un aggiornamento (una patch `.msp`), tiene una copia anche di quello. Usa quelle copie ogni volta che il programma viene riparato, aggiornato o disinstallato in seguito, ed è per questo che restano lì molto tempo dopo la fine dell'installazione. Restano anche le copie che non servono più a nulla, per esempio quelle dei programmi disinstallati nel frattempo e dei vecchi aggiornamenti sostituiti da uno più recente.

InstallerClean indica un file come sicuro da eliminare per uno di due motivi:

- **Orfano:** niente sul PC lo rivendica. Nessun programma installato e nessun aggiornamento registrato lo nomina.
- **Sostituito:** Windows registra che un aggiornamento più recente lo ha sostituito, e nessun programma su questo PC potrebbe tornare a quello vecchio. Windows tiene un file simile finché ogni programma a cui appartiene non è stato disinstallato, o l'aggiornamento non è stato rimosso da tutti, quindi un PC che ha Adobe Acrobat da un po' può averne parecchi.

InstallerClean conosce i programmi di cui Windows Installer ha un record sul PC al momento della scansione, e tutto quello che segue riguarda loro.

### Come decide quali file non servono a niente

**Chiede a Windows Installer, e legge gli stessi record anche in un secondo modo.** Chiede a Windows Installer, tramite la sua API in `msi.dll`, l'elenco di ogni programma installato sul PC, in ogni account, e ogni aggiornamento registrato su ciascuno, con il file in cache che ciascuno nomina. Windows li consegna uno alla volta finché non dichiara che non ce ne sono altri, e un elenco che si ferma in anticipo è identico a uno arrivato in fondo. Perciò InstallerClean legge gli stessi record anche direttamente dal registro di sistema, per ogni account, dove una chiave consegna tutto il suo elenco in una volta, e chiede di ogni programma che il registro nomina e che la prima lettura non aveva trovato. La seconda lettura può solo ampliare l'elenco di ciò che serve ancora.

**Abbina ogni record al file vero e proprio, non al modo in cui ne è scritto il nome.** Un record nomina il proprio file in cache con un percorso, e lo stesso file può essere raggiunto da più percorsi (un nome breve, un collegamento, un altro modo di arrivare alla stessa cartella). InstallerClean chiede a Windows quale file sul disco sia davvero ciascun percorso, e confronta i file, non i nomi. Se Windows non identifica il file di un record, o non dice dove punta un percorso registrato, in quella scansione non viene indicato nessuno dei file trovati elencando la cartella, perché uno qualunque potrebbe essere quello che il record intendeva.

**Verifica anche nella direzione opposta.** Un file orfano si riconosce da un'assenza, e il fatto che InstallerClean non trovi un record sembrerebbe la stessa cosa. Perciò, prima di indicare un installer non rivendicato, apre il file, legge a quale programma è destinato e chiede a Windows se quel programma è installato. Se lo è, il file resta, a meno che non si possa dimostrare che ogni installazione di quel programma usa un file diverso. Confronta inoltre il file con le posizioni da cui ogni programma è stato installato, perché un programma può tornare a usarle. Per un file di aggiornamento non rivendicato verifica di quale aggiornamento si tratti, e il file resta finché Windows ha ancora quell'aggiornamento registrato, a meno che la copia in cache dell'aggiornamento registrato non sia un file diverso e presente. Un file che non riesce ad aprire, identificare o confrontare resta. Un'unità di rete o una condivisione che non risponde in tempo viene abbandonata per quella scansione: ogni file che ne dipendeva resta, e InstallerClean indica l'unità o la condivisione, così puoi ripetere la scansione quando torna a rispondere.

**Un aggiornamento sostituito viene indicato solo quando nessun programma potrebbe tornare a cercarlo.** Un aggiornamento può essere registrato su più programmi e sostituito solo su uno. Perciò un file Sostituito viene indicato solo quando:

- Windows registra che l'aggiornamento non si può disinstallare;
- a ogni programma sul PC è stato chiesto se ha l'aggiornamento, e in nessuno risulta ancora applicato;
- è stato chiesto anche ai programmi che il file di aggiornamento stesso nomina;
- nessuno dei programmi che hanno l'aggiornamento, o che esso nomina, ha un aggiornamento che Windows indica come disinstallabile, perché annullarne uno può andare a ripescare il file più vecchio;
- nessun programma installato a cui l'aggiornamento potrebbe ancora essere applicato ne è privo.

Se a una qualsiasi di queste domande non si può rispondere, il file resta e, se la scansione non è riuscita affatto a chiarire la situazione di un programma o di un record, in quella scansione non viene indicato nessun file Sostituito.

**Se non riesce a leggere abbastanza, non indica niente.** Un elenco di programmi o aggiornamenti che torna illeggibile, che Windows rifiuta o che non arriva mai in fondo interrompe la scansione, dopo un nuovo tentativo. Lo stesso vale per una cartella che non si riesce a elencare per intero, e per record che non puntano affatto ai file della cartella. InstallerClean spiega il motivo e non indica niente.

**Lascia stare tutto ciò che potrebbe essere in corso di modifica.** Elenca la cartella prima di leggere i record, quindi un file aggiunto dopo non è un candidato. Se Windows Installer è occupato quando parte la scansione (con Windows Update, o con un programma in installazione o in rimozione), se un'installazione non è terminata o se una modifica alla cartella aspetta un riavvio, in quella scansione lascia stare ogni file non rivendicato e ti dice di rifare la scansione. Resta anche un file non rivendicato che è cambiato dopo l'inizio della scansione, valutandone data e ora e il journal delle modifiche NTFS, che rileva anche un file copiato con date vecchie. Se l'orologio del PC è tornato indietro durante la scansione, vengono indicati solo i file non rivendicati che il journal delle modifiche mostra invariati.

**Tocca solo i file `.msi` e `.msp` che stanno direttamente in `C:\Windows\Installer`.** Non entra nelle sottocartelle, e lascia stare qualunque file che sia un collegamento o che Windows risolva in un punto fuori dalla cartella.

<details>
<summary>Le chiamate a Windows Installer che usa</summary>

- `MsiEnumProductsEx` per elencare ogni programma installato, e di nuovo con un singolo codice prodotto per chiedere se un determinato programma è installato
- `MsiEnumPatchesEx` per elencare gli aggiornamenti registrati, sia per singolo programma sia su tutto il PC
- `MsiGetProductInfoEx` per leggere il nome di un programma, il file in cache che nomina e se è una fra più installazioni dello stesso programma
- `MsiGetPatchInfoEx` per leggere lo stato di un aggiornamento, se Windows può disinstallarlo e il file in cache che nomina
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` e `MsiSourceListGetInfo` per leggere da dove ogni programma è stato installato
- `MsiDeterminePatchSequence` per chiedere se un aggiornamento sostituito si applicherebbe ancora a un programma che non lo ha
- `MsiGetSummaryInformation` e `MsiSummaryInfoGetProperty` per leggere da un file di aggiornamento a quali programmi può essere applicato
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` e `MsiRecordGetString` per leggere da un file di installazione il programma a cui è destinato

</details>

### Quando premi Sposta o Elimina

**Prima controlla di nuovo.** Non succede niente finché non confermi. Poi InstallerClean aspetta che Windows Installer non sia occupato e ripete l'intera valutazione su ogni file indicato, rileggendo i record da zero, mentre tiene d'occhio i record di Windows Installer nel registro di sistema. Se cambiano durante il controllo, ricontrolla. Un file che il secondo controllo non conferma viene lasciato stare, e la schermata finale dice quanti sono. La finestra aspetta Windows Installer quanto serve, con Annulla a disposizione; la riga di comando aspetta fino a 30 minuti ([Prima di metterlo in uno script](#prima-di-metterlo-in-uno-script)).

**Poi gestisce un file alla volta.** Per ogni file:

1. apre il file in modo che nient'altro possa aprirlo, e controlla che sia ancora il file che il controllo ha letto;
2. lo toglie dalla sua posizione spostandolo nella cartella temporanea di InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, e guarda di nuovo i record e Windows Installer. Windows Installer registra che userà un file prima di cercarlo, quindi un file che è fuori posto mentre i record restano uguali non è stato preso in uso;
3. lo elimina, oppure lo sposta nella tua cartella di backup.

Se qualcosa cambia o va storto strada facendo, il file torna subito dov'era, e InstallerClean controlla di nuovo prima di proseguire. C'è un solo file alla volta fuori dal suo posto, e solo fra il passaggio 2 e il 3. InstallerClean non acquisisce il lock di Windows Installer mentre lavora, quindi un'installazione che parte nel frattempo non viene messa in attesa: InstallerClean se ne accorge al controllo successivo, rimette a posto il file che ha fuori e aspetta.

**Mantiene il PC attivo mentre è in corso un'operazione Sposta o Elimina.** Chiede a Windows di non lasciare che il PC vada in sospensione da solo, e ritira la richiesta quando l'operazione finisce. Lo schermo può comunque spegnersi, e chiudere il coperchio o scegliere Sospendi manda comunque il PC in sospensione.

**Sposta crea un backup che puoi ripristinare.** Prima di cominciare, InstallerClean controlla la cartella di backup: un percorso completo, non dentro `C:\Windows\Installer` né in una cartella di sistema di Windows, un posto in cui può scrivere un file e rileggerlo, con spazio per i file se vanno su un'altra unità. Sulla stessa unità uno spostamento è una rinomina, quindi lo spazio non torna finché non elimini il backup. Su un'altra unità copia ogni file, controlla che la copia sia completa e su disco, e solo dopo rimuove l'originale. Se la cartella di backup contiene già un file con lo stesso nome, non sostituisce niente: lascia entrambi dove sono e indica quel file, così ogni file che sposta può tornare con il suo nome. Se una futura installazione, un aggiornamento o una riparazione dovessero aver bisogno di uno di essi, rimetteresti i file in `C:\Windows\Installer`.

### Se un'operazione Sposta o Elimina viene interrotta

Se manca la corrente, l'app viene chiusa o Windows non permette di rimettere a posto un file, un file può restare nella cartella temporanea di InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Windows Installer non può usare un file lì dentro e potrebbe averne ancora bisogno, quindi non eliminarlo. InstallerClean lo rimette a posto:

- alla scansione successiva, prima di indicare qualunque cosa;
- al successivo avvio o accesso, tramite un'attività pianificata che ogni operazione Sposta o Elimina crea quando possibile, che tu riapra o no InstallerClean. L'attività sparisce quando non resta più niente da rimettere a posto, o dopo 30 giorni;
- quando InstallerClean viene disinstallato.

Rimettere un file a posto non sostituisce niente. Se uno non può tornare, InstallerClean dice qual è, perché si trova lì e come rimetterlo a posto manualmente.

## Download

Tre varianti, scegline una:

- **Portable** (`InstallerClean-portable.exe`): un solo file. Nessuna installazione, nessun programma di disinstallazione: doppio clic e parte. Tieni il file da qualche parte per la prossima volta, oppure eliminalo quando hai finito.
- **Setup** (`InstallerClean-3.9.0-setup.exe`): un normale programma di installazione di Windows. Aggiunge una voce nel menu Start e un programma di disinstallazione. Sistemato fra i programmi, così è facile da ritrovare fra sei mesi, o da usare più spesso se installi e disinstalli molto software.
- **CLI** (`installerclean-cli.exe`): la versione a riga di comando da sola, un solo file. Nessuna installazione, nessun programma di disinstallazione. Mettilo su un client, esegui una scansione o una pulizia, eliminalo. Pensato per lo scripting, le attività pianificate e la distribuzione di massa, quando vuoi le operazioni senza un'app desktop sul client. Vedi [Riga di comando](#riga-di-comando) per gli argomenti e i codici di uscita.

Il nome del file del setup contiene il numero di versione, così una copia scaricata dice cos'è. La CLI mantiene il suo nome semplice `installerclean-cli.exe`, perché le attività pianificate e gli script che la richiamano continuino a funzionare da un aggiornamento all'altro.

Scaricalo dalla [pagina delle release](../../releases/latest), poi eseguilo. Non è firmato, quindi Windows mostra un avviso di «autore sconosciuto»; le [Domande frequenti](#unknown-publisher) spiegano cosa vedrai e perché è sicuro.

L'app esegue la scansione automaticamente all'avvio. Esamina i risultati, poi clicca su **Sposta** o **Elimina definitivamente**.

Oppure installalo tramite [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Oppure installalo tramite [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Oppure installalo tramite [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Controllare il file scaricato

InstallerClean non è firmato. Ecco cosa puoi controllare prima di eseguirlo:

- L'hash SHA-256 di ogni file scaricabile è sulla pagina della sua versione.
- VirusTotal: ogni build viene analizzata prima di uscire, e la pagina della versione riporta il risultato completo motore per motore di ogni file scaricabile.
- Il codice sorgente è qui, su [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). I servizi di scansione, interrogazione, spostamento, eliminazione, impostazioni e riavvio in sospeso sono coperti da una suite di test automatici che gira su Windows a ogni push su `main` e a ogni pull request, e il badge CI in cima a questa pagina ne riporta l'esito.
- Le build di rilascio sono deterministiche: lo stesso codice sorgente, lo stesso SDK e gli stessi parametri di pubblicazione producono gli stessi byte, e non si può assegnare il tag a una versione a meno che ogni elemento in ingresso della build non corrisponda al codice sorgente di quel tag. Puoi quindi fare il checkout del tag, compilare tu stesso e confrontare gli hash con quelli pubblicati. Le note di ogni versione riportano quello che ti serve per farlo: la versione dell'SDK con cui è stata compilata, e i parametri di pubblicazione di ogni file scaricabile che non sia stato compilato con quelli predefiniti. Il setup lo compila Inno Setup e non l'SDK, quindi per riprodurne l'hash servono anche la stessa versione di Inno Setup e una compilazione con `scripts/compile-setup.ps1`, che dà a ogni file contenuto nel setup la data e l'ora del commit.
- <!-- downloads-start -->158.000+<!-- downloads-end --> download tra GitHub, MajorGeeks e Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) prova ogni invio in una macchina virtuale e pubblica solo quelli che superano la loro revisione.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Certificato 100% pulito da MajorGeeks" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) lo ha esaminato e lo ha certificato privo di spyware, adware e virus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Premio «100% gratuito» di Softpedia, certificato senza spyware, senza adware e senza virus" width="190"></a>

## Domande frequenti

<a id="admin"></a>

**Perché richiede i diritti di amministratore?** Per due motivi. Chiunque può leggere `C:\Windows\Installer`, ma solo un amministratore può modificarla: spostare o eliminare file lì dentro, e crearvi la cartella temporanea di InstallerClean, richiedono i diritti di amministratore. E un amministratore può chiedere a Windows dei programmi installati sotto qualunque account del computer, mentre chi non lo è non può: senza quei diritti Windows direbbe che un programma non è installato quando invece lo è, proprio dentro il controllo che decide se un file serve ancora.

<a id="unknown-publisher"></a>

**Perché Windows dice «Autore sconosciuto»?** InstallerClean non è firmato digitalmente e Windows contrassegna i file scaricati da internet, quindi al primo avvio SmartScreen di solito mostra «Windows ha protetto il PC» con l'autore indicato come sconosciuto. Un certificato di firma a pagamento si paga ogni anno e preferisco tenere l'app gratuita piuttosto che pagarne uno, così ho fatto domanda alla SignPath Foundation, che firma gratuitamente il software open source, e InstallerClean è stato accettato (vedi [Politica di firma del codice](#politica-di-firma-del-codice)). Il certificato non è ancora stato emesso, quindi per ora clicca su **Ulteriori informazioni**, poi su **Esegui comunque**. Farlo è sicuro: il codice sorgente è pubblico, e ogni versione ha link a VirusTotal e hash SHA-256 che puoi controllare prima.

**Funziona su Windows 7 o 8?** No. Serve Windows 10 versione 1607 o successiva, oppure Windows 11. Il setup non si installa sulle versioni precedenti, e la versione portable e la riga di comando lo segnalano e si chiudono.

## Riga di comando

`installerclean-cli.exe` è la versione a riga di comando: la stessa scansione, lo stesso Sposta e lo stesso Elimina, senza finestra. Aspetta di aver finito prima di restituire il controllo, così uno script o un'attività pianificata possono aspettarlo.

### Opzioni

| Opzione | Cosa fa | Accetta anche |
|---|---|---|
| `/s` | Solo scansione. Elenca quello che rimuoverebbe, con nome, dimensione e motivo di ciascun file. Non cambia niente. | |
| `/d` | Scansiona, controlla di nuovo, poi elimina definitivamente i file non necessari. | |
| `/m` | Scansiona, controlla di nuovo, poi li sposta nella cartella salvata nella GUI. | |
| `/m PERCORSO` | Scansiona, controlla di nuovo, poi li sposta in `PERCORSO`, un percorso completo fuori da `C:\Windows\Installer` e dalle cartelle di sistema di Windows. Mettilo fra virgolette se contiene uno spazio. | |
| `--help` | Stampa le istruzioni d'uso ed esce con `0`. | `/?`, `-h` |
| `--version` | Stampa la versione ed esce con `0`. | `-v` |
| `--notices` | Stampa gli avvisi e le licenze delle opere di terze parti incluse in InstallerClean, ed esce con `0`. | |

Le opzioni non fanno distinzione fra maiuscole e minuscole, quindi `/S` e `/D` funzionano come `/s` e `/d`. Una sola di queste opzioni per esecuzione: non si possono combinare, e `/s` e `/d` non accettano un percorso dopo di sé. `/noupdate` si può aggiungere a ognuna, prima o dopo ([Prima di metterlo in uno script](#prima-di-metterlo-in-uno-script)).

Ogni esecuzione che fa una scansione, `/s` compresa, prima rimette a posto, dove Windows lo permette, ogni file di installazione che un'operazione Sposta o Elimina interrotta ha lasciato nella cartella temporanea di InstallerClean, e lo dice. `/d` e `/m` poi controllano di nuovo ogni file prima di agire, come fa la finestra ([Come funziona](#come-funziona)).

Eseguito senza argomenti stampa le istruzioni d'uso ed esce con `1`, così un'attività pianificata che perde la sua opzione fallisce in modo visibile invece di non fare niente in silenzio. Un'opzione che non riconosce stampa una riga di errore, poi le istruzioni d'uso, ed esce anch'essa con `1`. Un percorso di spostamento con uno spazio dentro e senza virgolette viene rifiutato allo stesso modo, invece di essere troncato in silenzio, e il messaggio ti dice di metterlo fra virgolette.

### Codici di uscita

Sono i codici che lo strumento stesso documenta in `--help`:

| Codice | Significato |
|---|---|
| `0` | Successo. L'esecuzione ha fatto quello che le è stato chiesto e niente è fallito. |
| `1` | Niente elaborato. L'esecuzione è fallita, oppure è stata rifiutata. |
| `2` | Parziale. Alcuni file elaborati, altri no, compreso un Ctrl+C a metà esecuzione, o Windows Installer rimasto occupato per 30 minuti dopo che alcuni file erano già stati elaborati. |
| `75` | Transitorio. Qualcosa che si risolve da solo ha bloccato l'esecuzione prima che venisse elaborato qualcosa: la finestra o un'altra esecuzione di InstallerClean che tiene il lock, Windows Installer rimasto occupato per 30 minuti, i suoi record che cambiano a ogni controllo, o una modifica alla cartella che aspetta un riavvio. Il messaggio stampato dice quale. |
| `130` | Annullato con Ctrl+C prima che venisse elaborato qualcosa. |

`1` copre tanto un rifiuto quanto un fallimento, e un rifiuto non è un difetto: una destinazione semplicemente piena, o un valore del registro che l'app non è riuscita a leggere prima di toccare qualsiasi cosa, finiscono entrambi qui. `0` significa che niente è fallito, non che non è rimasto niente: `--help`, `--version` e un'esecuzione di sola scansione escono tutte con `0`, che la scansione abbia trovato sessantotto file o nessuno, e un file che il controllo prima di agire non conferma più viene lasciato stare e segnalato, non contato come fallimento.

### Il registro eventi

Ogni scansione, eliminazione o spostamento scrive una voce di esito nel registro applicazioni, e può aggiungerci accanto uno o più avvisi. L'ID evento è un contratto stabile leggibile dalla macchina, così un RMM può filtrare sul numero senza analizzare nessun testo:

| ID | Significato |
|---|---|
| `1000` | Successo |
| `1002` | Parziale |
| `2000` | Ignorato, transitorio |
| `4000` | Errore grave |
| `3000` | Avviso: la scansione non è riuscita a tenere conto di ogni prodotto installato |
| `3001` | Avviso: nella cartella mancano file che Windows si aspetta |
| `3002` | Avviso: alcuni file di cui InstallerClean non poteva essere certo non sono stati toccati |
| `3003` | Avviso: alcuni file sostituiti di cui InstallerClean non poteva essere certo non sono stati toccati |
| `3004` | Avviso: la scansione, o un controllo fatto prima o durante un'operazione Sposta o Elimina, ha smesso di aspettare un'unità o una condivisione e ha lasciato stare i file che doveva ancora controllare su di essa |
| `3005` | Avviso: lo strumento da riga di comando ha trovato una versione più recente e sta eseguendo il comando con quella |
| `3006` | Avviso: lo strumento da riga di comando non è riuscito ad aggiornarsi a una versione più recente, e perché |
| `3007` | Avviso: una versione più recente di InstallerClean non è stata installata al posto della copia in aggiornamento |
| `3008` | Avviso: i file che un'operazione Sposta o Elimina precedente aveva lasciato nella cartella temporanea di InstallerClean sono stati rimessi nella cartella Installer |
| `3009` | Avviso: non è stato ancora possibile rimettere a posto i file che un'operazione Sposta o Elimina precedente aveva lasciato nella cartella temporanea di InstallerClean |
| `3010` | Avviso: InstallerClean non ha salvato le impostazioni, il rapporto o il registro di arresto anomalo, perché la sua cartella, o la cartella NoFaff che la contiene, è una giunzione o un collegamento simbolico |

La serie `3000` è un avviso e non un esito, e non conta come risultato dell'esecuzione, con un'eccezione: un'esecuzione annullata dopo che il suo aggiornamento è fallito scrive il suo `3006` come unica voce. Anche la finestra dell'app e l'attività pianificata che rimette a posto i file scrivono `3008` e `3009`, la finestra può scrivere `3010` come la riga di comando, e la versione più recente avviata da un aggiornamento dell'una o dell'altra scrive `3007`. Il tipo di voce è Informazioni quando nell'esecuzione non è andato storto niente e Avviso quando invece sì, `4000` compreso: non viene scritto niente a livello Errore. **Il registro eventi è sempre in inglese**, qualunque sia la lingua di visualizzazione del computer, così una ricerca su una frase nota ha un bersaglio stabile. È la console a essere tradotta: segue la lingua del computer, e formatta dimensioni e date secondo la sua area geografica.

### Esempi

Verifica salvata su file, senza rimuovere niente:

```
installerclean-cli /s > audit.txt
```

Spostamento mensile in `D:\InstallerBackup`, con la CLI copiata in `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

L'attività resta in attesa finché l'esecuzione non termina, e ne registra il codice di uscita come proprio Risultato ultima esecuzione, così un RMM può basarsi sui codici qui sopra.

Da PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Fatto, niente è fallito' }
    2       { "Parziale, controlla l'output" }
    75      { 'Bloccato, riprova più tardi' }
    default { "Non riuscito ($LASTEXITCODE)" }
}
```

### Prima di metterlo in uno script

- **Vecchi aggiornamenti dati in pasto a nuove installazioni.** Se i tuoi PC ricevono gli aggiornamenti tramite WSUS o un punto di installazione condiviso, leggi prima [questa nota](#sysadmins).
- **Richiede privilegi elevati.** In ogni modalità, `/s` compresa. Da un prompt senza privilegi elevati Windows si rifiuta di avviarlo e restituisce `740` alla shell.
- **La cartella salvata dalla GUI vale per il singolo utente.** Un'attività che gira come SYSTEM o con un account di servizio non la vede, quindi quelle esecuzioni devono passare `/m PERCORSO`.
- **SYSTEM raggiunge la rete come account del computer**, quindi una destinazione `\\server\condivisione` richiede diritti concessi a quell'account.
- **Si aggiorna da solo.** Prima di fare la scansione controlla su GitHub se c'è una versione più recente e, se c'è, la scarica ed esegue il comando con quella. Se non c'è nessuno alla console a cui chiedere (un'attività pianificata, o l'output rediretto), si aggiorna senza chiedere. Aggiungi `/noupdate` per tenere la versione che hai, oppure disattiva i controlli automatici degli aggiornamenti in Info programma per l'account con cui gira l'attività.
- **`/d` e `/m` aspettano Windows Installer.** Se è occupato (un'installazione in corso o non terminata, o il suo servizio ancora attivo dopo una), aspettano, prima del primo file e di nuovo ogni volta che torna occupato durante l'esecuzione. Se resta occupato per 30 minuti senza interruzioni, l'esecuzione si ferma: `75` se non era ancora stato provato nessun file, `1` se un file è fallito e nessuno era stato elaborato, `2` se qualche file era già stato elaborato. Una modifica alla cartella che aspetta un riavvio non viene aspettata: l'esecuzione esce subito con `75`. Dai a un'attività pianificata o a un lavoro RMM un limite di tempo ben superiore a 30 minuti.
- **`/s` gira accanto all'app desktop.** Non acquisisce il lock a livello di sistema, quindi puoi fare una scansione mentre l'app è aperta. Se in quel momento un'altra esecuzione di InstallerClean sta rimettendo a posto dei file, `/s` la aspetta fino a un minuto, poi fa la scansione comunque. `/d` e `/m` prendono il lock ed escono subito con `75` se la finestra dell'app è aperta, o se lo tiene un'altra esecuzione di InstallerClean o il programma di disinstallazione.
- **Tutto va su stdout**, errori compresi, una volta avviato. Basati sul codice di uscita invece di analizzare il testo. I rifiuti su un PC su cui non può girare (Windows 10 precedente alla versione 1607, o niente .NET Framework 4.8), e quello per un file di configurazione piazzato accanto, vanno su stderr ed escono con `1`.
- **Lo spostamento rifiuta invece di rinominare.** Se la destinazione contiene già un file con quel nome, quel file resta nella cache e viene nominato nell'output, e il resto del lotto si sposta lo stesso. Un'esecuzione in cui ogni file va in conflitto non elabora niente ed esce con `1`.
- **Niente svuota la cartella di backup.** `/m` non fa che aggiungere. Sei tu a doverla ripulire.
- **`taskkill /pid` non è un annullamento pulito.** L'esecuzione successiva recupera il lock di istanza singola. Un'esecuzione interrotta mentre un file si trova nella cartella temporanea di InstallerClean lo lascia lì finché la scansione successiva o il successivo avvio non lo rimette a posto.
- **La prima esecuzione registra un'origine per il registro eventi**, in `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Lasciala dov'è: il Visualizzatore eventi legge la descrizione di una voce attraverso la sua origine, quindi rimuoverla trasforma ogni voce già scritta dallo strumento in un errore di origine sconosciuta.

### Perché `installerclean-cli` e non `installerclean.exe`

`InstallerClean.exe` è la finestra e ignora gli argomenti da riga di comando. `installerclean-cli.exe` è un vero processo da console, quindi blocca il prompt finché non termina, e puoi redirigerne l'output o mandarlo in pipe come faresti con qualunque altro eseguibile da console. Il setup li installa entrambi. Il download portable è solo la GUI; se vuoi la riga di comando senza la finestra, scarica `installerclean-cli.exe` da solo dalla [pagina delle release](../../releases/latest).

<a id="sysadmins"></a>
### Se gestisci i PC tramite WSUS o un punto di installazione condiviso

*Se i tuoi PC ricevono gli aggiornamenti solo da Windows Update o dagli strumenti di aggiornamento dei programmi stessi, non è il tuo caso: a un programma danno l'aggiornamento più recente, e quello più recente funziona.*

**Cosa potrebbe succedere.** InstallerClean controlla i programmi presenti sul PC quando fa la scansione. Un programma installato o reinstallato dopo, se poi riceve un vecchio aggiornamento che uno più recente aveva sostituito, potrebbe non riuscire a installarsi, perché la copia che Windows teneva di quel vecchio aggiornamento non c'è più. Sono coinvolti solo i file indicati come Sostituito. Si è riusciti a provocarlo solo con programmi di prova creati apposta, e nessuno lo ha segnalato.

**Se ti riguarda.** Ti riguarda se le nuove installazioni sui tuoi PC ricevono gli aggiornamenti da un posto che conserva ancora quelli più vecchi, sostituiti:

- un punto di installazione condiviso con una cartella Updates (Office 2007, 2010, 2013 e 2016 si possono configurare così);
- WSUS o Configuration Manager, con aggiornamenti sostituiti ancora approvati;
- uno script o un pacchetto che installa un elenco fisso di aggiornamenti `.msp`;
- un vecchio file di aggiornamento applicato a mano a un programma installato dopo la pulizia.

**Cosa fare.** Una di queste soluzioni:

- prima togli i vecchi aggiornamenti sostituiti dalla cartella di installazione, dalle approvazioni WSUS o dall'elenco degli aggiornamenti, tenendo solo quelli attuali, poi esegui InstallerClean. WSUS permette di rifiutare gli aggiornamenti sostituiti, Configuration Manager li fa scadere dopo un tempo stabilito, e per Office 2013 e 2016 Microsoft elenca gli aggiornamenti più recenti;
- oppure usa Sposta e tieni il backup: se poi un'installazione fallisce, rimetti i file in `C:\Windows\Installer` e ripeti l'installazione;
- oppure non usare InstallerClean su quei PC.

## Accessibilità

InstallerClean è realizzato per essere pienamente utilizzabile da tastiera e con uno screen reader.

- **Utilizzabile interamente da tastiera.** Tutto quello che l'app fa si raggiunge da tastiera, e anche le colonne delle finestre di dettaglio si ordinano da tastiera: qui niente richiede il mouse. I pulsanti della barra del titolo si comportano come quelli di Windows e si raggiungono con Alt+Barra spaziatrice o Alt+F4. Il focus della tastiera resta visibile ovunque si trovi.
- **Assistente vocale e Accesso vocale.** Ogni controllo è etichettato, e la parola visibile su un pulsante è quella che lo attiva con la voce. Quando uno spostamento o un'eliminazione si conclude, l'esito viene letto ad alta voce.
- **Fatto per essere letto.** Il testo rispetta il contrasto WCAG AA in tutto il tema scuro.

Se qualcosa qui ti ostacola, [apri una issue](../../issues). Tratto ogni problema di accessibilità come un bug.

## Politica di firma del codice

InstallerClean è stato accettato dalla [SignPath Foundation](https://signpath.org) per la firma del codice gratuita, un programma che firma il software open source perché smetta di arrivare sul tuo computer da un autore sconosciuto. Il certificato non è ancora stato emesso, quindi oggi i file scaricabili qui non sono firmati e Windows ti avviserà a riguardo.

Una volta emesso, ogni versione porterà la riga che SignPath chiede di riportare: «free code signing provided by SignPath.io, certificate by SignPath Foundation». Il certificato appartiene alla fondazione e non a me, perché un certificato deve essere intestato a un soggetto giuridico e un progetto di una persona sola non lo è. Questo non significa che InstallerClean sia loro, né che partecipino al progetto oltre alla firma.

**Ruoli.** InstallerClean ha un solo manutentore. Chi scrive il codice e chi lo revisiona, cioè chi può inserire codice nel progetto: io. Chi approva, cioè chi può autorizzare la firma di una versione: io.

## Privacy

La prima volta che usi InstallerClean su un PC, la schermata dei risultati ha una casella «Invia rapporto anonimo», e il rapporto parte quando chiudi quella schermata, a meno che tu non tolga la spunta. In rari casi un'esecuzione successiva propone un secondo rapporto, così posso vedere se i file che la prima esecuzione ha dovuto lasciare stare si possono eliminare la seconda volta. Il rapporto dice cosa ha trovato la scansione, cosa non ha toccato e perché, se hai spostato o eliminato, quanto spazio ha liberato quell'operazione, quanto tempo ci ha messo e tutto quello che è fallito, insieme alla versione dell'app, alla lingua in cui la leggi, alla lingua impostata in Windows, alla tua versione di Windows e a un codice casuale creato per il rapporto, così viene contato una sola volta se viene inviato più di una volta. Nessun nome di file, nessun nome di cartella, nessun nome di account, niente che identifichi il tuo computer e niente che permetta di collegare fra loro due rapporti. La piccola «i» accanto alla casella elenca cosa contiene il rapporto, e «Vedi esattamente cosa viene inviato» ti mostra il rapporto stesso. Il grafico in cima a questa pagina è ricavato dai rapporti, così chiunque può vedere quanto spazio le persone recuperano davvero. Mi dicono anche se l'app funziona, e cosa non sta toccando, su computer diversi dal mio.

Nessuna pubblicità. Le uniche altre connessioni sono il controllo della versione all'avvio dell'app (una sola richiesta a GitHub, che puoi disattivare nella finestra Info programma) e i pulsanti che rimandano a GitHub e a una pagina dove puoi fare una donazione, se ti va. L'[informativa sulla privacy](PRIVACY.md) completa (in inglese).

## Cosa non fa

- WinSxS (`C:\Windows\WinSxS`) è una cartella diversa con regole diverse. Per quella, esegui `Dism /Online /Cleanup-Image /StartComponentCleanup` da un prompt con privilegi elevati.
- Nessun servizio in background e nessuna pulizia automatica. L'app gira solo quando la avvii tu. Se un'operazione Sposta o Elimina viene interrotta, un'attività all'avvio rimette a posto i file, poi sparisce.
- Non modifica i tuoi programmi installati né il database di Windows Installer, li legge soltanto. Scrive due cose nel registro di sistema: la registrazione una tantum dell'origine eventi, che permette alle sue voci di comparire nel registro eventi di Windows, effettuata da chi scrive per primo una voce fra lo strumento da riga di comando, l'app e l'attività pianificata che rimette a posto i file, e un valore che annota che il PC ha avuto la sua prima esecuzione, così il primo rapporto anonimo viene proposto una volta sola.
- Di sua iniziativa fa due tipi di connessione: un rapido controllo sulla pagina delle release di GitHub quando lo avvii, per vedere se c'è una versione più recente (puoi disattivarlo in Info programma), e un rapporto anonimo sulla prima esecuzione su un PC, più, in rari casi, un rapporto successivo (numeri sull'esecuzione, niente che nomini te o i tuoi file), a meno che tu non tolga la spunta alla sua casella. Tutto il resto succede solo quando glielo dici tu: i link alla documentazione su GitHub e a una pagina per le donazioni, che si aprono nel tuo browser se li clicchi.
- Niente barre degli strumenti, niente software incluso, niente adware.

## Le alternative

Se hai già cercato informazioni su questa cartella, lo strumento che con ogni probabilità avrai trovato è [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Ha fatto questo lavoro per primo, lo ha fatto per un decennio prima che InstallerClean esistesse, va ancora forte, e InstallerClean non esisterebbe senza di lui.

Ho creato InstallerClean perché PatchCleaner è a codice chiuso, non riceve aggiornamenti da marzo 2016 ed esclude i file Adobe per impostazione predefinita. Quell'esclusione c'è per un buon motivo, e HomeDev lo disse chiaramente nelle note di versione dell'epoca:

> *«Nelle versioni precedenti c'è un problema noto per cui PatchCleaner identifica erroneamente le patch di Adobe Acrobat Reader come non necessarie. Adobe fa qualcosa di proprietario nel suo aggiornamento automatico, tanto che se PatchCleaner rimuove le patch "orfane" dalla cartella Installer, gli aggiornamenti automatici di Adobe Reader non si installano più correttamente.»*
>
> [Note di versione di PatchCleaner, versione 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (tradotto dall'inglese)

Il filtro introdotto insieme all'esclusione cerca la parola "Acrobat" nei metadati di un file e nella sua firma. Sui computer in cui Acrobat è il principale colpevole, quei file possono rappresentare la maggior parte dello spazio:

> *«Ho scaricato PatchCleaner per eliminare i file `.msp` orfani, ma a quanto pare questo libererebbe solo 250 MB di spazio. 29 GB dei file sono "esclusi dai filtri", quindi PatchCleaner non sembra essere d'aiuto.»*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (tradotto dall'inglese)

La differenza fra i due strumenti sta in cosa ciascuno chiede a Windows, non in un parere diverso su Adobe. L'elenco che Windows tiene delle patch *applicate* di un prodotto lascia fuori quelle che una patch più recente ha sostituito, così uno strumento che legge quell'elenco incontra il file di una patch sostituita come un file che niente rivendica, esattamente come qualunque altro. È il filtro di esclusione a intercettare per nome quelli di Adobe. InstallerClean chiede invece a Windows lo stato delle patch, così una patch sostituita arriva etichettata come tale, e quello che ne viene fatto si decide in base a ciò che Windows registra al riguardo, non in base al nome. Ecco un confronto fra i due:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Ultimo aggiornamento | 2026 (attivo) | 3 marzo 2016 |
| Codice sorgente | Open source (Apache 2.0) | Codice chiuso |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API di Windows Installer in `msi.dll` (nello stesso processo) | Windows Installer COM (in un processo separato, tramite VBScript) |
| Patch sostituite | Individuate dai record delle patch di Windows Installer | Non distinte dai file non rivendicati |
| File Adobe | Patch sostituite rilevate ed etichettate | Esclusi da un filtro sul nome, attivo per impostazione predefinita |

> **Una nota su `Win32_Product`:** L'approccio comune ma difettoso per elencare i prodotti installati è `Win32_Product` (WMI), che [scatena operazioni di riparazione MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) su ogni prodotto durante l'enumerazione. Sia InstallerClean sia PatchCleaner lo evitano. InstallerClean chiama l'API di Windows Installer in `msi.dll`; PatchCleaner esegue uno script ausiliario che usa l'oggetto COM di Windows Installer. Quello script si chiama `WMIProducts.vbs`, il che fa pensare il contrario, ma il file è lo script di esempio di Microsoft stessa con una modifica, e interroga Windows Installer e non WMI. Il nome è l'unica cosa fuorviante che lo riguarda.

<a id="recovery"></a>
## Se dovesse mancare un file in `C:\Windows\Installer`

Se ti manca davvero un file da quella cartella, il programma a cui apparteneva continua a funzionare normalmente. Ma quando proverai ad aggiornare o disinstallare quel programma, con ogni probabilità fallirà. Windows va a cercare il file, non lo trova, e il passaggio si ferma.

InstallerClean indica come sicuri da eliminare solo file che non servono, ma l'app sa riconoscere un file mancante, quindi segnala ognuno di quelli che trova con un triangolo di avviso e un link che porta qui. Ecco cosa fare per provare a riparare il programma:

- Scopri il numero di versione del programma che hai installato (Impostazioni, App, App installate)
- Scarica dal produttore il programma di installazione **di quella versione**. Uno più recente non funzionerà, e nemmeno disinstallare prima: entrambe le strade devono rimuovere quello che è installato prima di poter proseguire, e rimuoverlo è proprio il passaggio che ha bisogno del file mancante.
- Esegui quel programma di installazione
- Questo dovrebbe rimettere a posto il file e lasciare intatte le tue impostazioni. Clicca su **Ripeti scansione** in InstallerClean e, se ha funzionato, l'avviso sarà sparito.

Microsoft però non garantisce che funzioni. Quello che segue è il suo resoconto, più completo:

<details>
<summary>La posizione più completa di Microsoft</summary>

*Le citazioni di Microsoft qui sotto sono riportate nella loro versione originale in inglese.*

Guida completa: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Potrebbe non manifestarsi subito:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*I file sono unici per ogni computer, quindi non puoi copiarne uno da un altro PC:*
> "Missing files cannot be copied between computers because the files are unique."

*Se hai un backup fatto prima che il file sparisse, Microsoft elenca quattro strade, in quest'ordine:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*E il vincolo che vale per tutte e quattro. Qui si parla di un backup dello stato del sistema, non di una cartella in cui hai spostato tu stesso dei file: quelli puoi ricopiarli direttamente, confermando la richiesta di amministratore che Windows mostra quando copi dentro la cartella.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Il ripristino consigliato, e i suoi limiti, detti senza giri di parole:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Se InstallerClean fosse mai il motivo per cui manca un file, voglio saperlo. [Apri una issue](../../issues) e lo sistemo.

## Requisiti

- Windows 10 (versione 1607 / build 14393 o successiva) o Windows 11
- .NET Framework 4.8, che Windows 10 include dalla versione 1903 e che Windows 11 ha sempre. Su un Windows 10 precedente che non lo ha, il setup e l'app lo dicono e rimandano al download di Microsoft.
- Windows a 64 bit. Il setup non si installa su un sistema a 32 bit e te lo dirà.
- Diritti di amministratore, per il setup e per l'app (solo un amministratore può modificare `C:\Windows\Installer`)

Vedi [Download](#download) per le varianti setup, portable e CLI.

## Compilare dal codice sorgente

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Esegui i test:

```
dotnet test src/InstallerClean.Tests/
```

## Contribuire

Hai trovato un bug o hai un suggerimento? [Apri una issue](../../issues) o avvia una [discussione](../../discussions). Le pull request sono benvenute. Esegui `dotnet test` prima di inviarne una.

L'app, il programma di installazione, la riga di comando e questo README sono disponibili in 17 lingue, e c'è anche un README in arabo. Nell'app, nel programma di installazione e nella riga di comando, il giapponese e l'olandese sono stati forniti completi da coolvitto e RijckAlex, e l'italiano è una mia traduzione automatica corretta e approvata da bovirus, tutti e tre madrelingua; le altre sono traduzioni automatiche mie. Ogni README è opera mia, in ogni lingua. Ci ho messo molto impegno, ma non saranno perfetti, e ho deciso di pubblicarli così come sono piuttosto che tenerli fermi finché un madrelingua non potesse controllarli uno per uno. Se parli inglese e una di queste lingue e noti qualcosa che si può migliorare, sarò felice di saperlo, in una [issue](../../issues/new?template=translation_review.md), una pull request o una [discussione](../../discussions).

## Sostieni il progetto

Se InstallerClean ti libera un po' di spazio e ti va di essere generoso, un [piccolo contributo](https://nofaff.netlify.app/support) mi farebbe davvero piacere. Nell'app c'è un pulsante ❤️ che porta allo stesso posto. Qualunque cifra sarà accolta con gratitudine. Grazie mille a tutti quelli che hanno già donato. È stato un lavoro enorme e sono contento che ne sia valsa la pena.

## Cronologia delle stelle

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Grafico a linee delle stelle di InstallerClean su GitHub nel tempo" src="docs/star-history-light.svg" width="800" />
</picture>

## Licenza

[Apache 2.0](LICENSE)

InstallerClean include font, icone e codice di altri progetti, ognuno con la propria licenza, tutti elencati in [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Ogni download porta il testo di quel file: l'app lo mostra dalla finestra Info programma, e `installerclean-cli --notices` lo stampa.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Buon ascolto!
