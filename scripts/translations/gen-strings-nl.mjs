#!/usr/bin/env node
// Dutch (nl) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs (the full-resx template) and filled with Dutch.
// It works FROM THE ENGLISH SOURCE (Strings.resx): it reads the neutral as the
// structural base, strips ONLY the machine-contract Cli.* keys, replaces the
// inner <value> of every other key from the MAP below, appends the satellite-only
// .One override(s), writes LF/UTF-8 and self-verifies against the neutral.
//
// Provenance: seeded from the complete Dutch translation RijckAlex contributed
// in PR #54, a hand-translated copy of the docs/translations review table, then
// reconciled to the neutral key by key before it shipped. The register is je
// throughout (modern Windows Dutch and the app's own voice); the installer
// overrides in InstallerClean_Languages.iss stay u-form to match the official
// Dutch.isl around them, the same split German ships with Sie.
//
// Dutch plural class: CategoryFor returns One only at n==1, else Other (the
// "default" branch, same selector as de/es/it). Dutch past participles do NOT
// inflect for number (gevonden / verwijderd / verplaatst are identical at 1 and
// many), and the progress lines are bare-noun infinitives ("Installatiecache
// scannen..."), which carry no number at all, so the progress overrides
// German needs for wird/werden have no Dutch counterpart. Dutch DOES
// inflect the attributive adjective ("1 geregistreerd pakket" vs "120
// geregistreerde pakketten": indefinite singular before a het-word drops the
// -e, and both counted nouns, pakket and product, are het-words), and the
// counted CLI lines interpolate the file noun after "overbodig", which inflects
// the same way. Hence the .One overrides below.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.nl.resx`;

// Universal keeps: keys whose value is the same in every language, the brand names
// and the pure-placeholder announcement string. Their still-English value is NOT a
// miss. Explicit by KEY on purpose: a future brand key then defaults to "flag until
// someone adds it here", never silently passes. Do NOT translate these values. Do
// NOT edit this list per language.
//
// The five size suffixes and the two elapsed suffixes do not belong in this list,
// because they are not universal: French writes To/Go/Mo/Ko/o, Russian and Ukrainian
// write ТБ/ГБ/МБ/КБ/Б and мс/с. Those three carry real
// values in their MAP; the languages that do abbreviate as English does keep them in
// ALSO_KEEP, which is the per-language list. Display.ListSeparator is the same shape,
// for the same reason.
const KEEP_ENGLISH = new Set([
  'Window.Main.Title',                 // InstallerClean
  'Startup.AlreadyRunningTitle',       // InstallerClean
  'Startup.UnhandledTitle',            // InstallerClean
  'Automation.ScanResultAnnouncement', // {0} ({1})
]);

// Keys whose Dutch value is deliberately identical to the English: patch is the
// Dutch word for a software patch (De Prullenbak naast de patch), product keeps
// its Latin form in the singular, and Details is the Dutch noun too.
const ALSO_KEEP = [
  'Section.Registered.Patches',
  'Field.Patches',
  'Action.Details',
  'Automation.Section.Patches',
  'Plural.Product.Singular',
  'Plural.Patch.Singular',
  'Plural.Patch.Plural',
  // The list separator Dutch uses is the one English uses. A punctuation
  // mark rather than a word, so there is nothing to translate and nothing to
  // get wrong; only Japanese and Chinese differ, taking the ideographic
  // comma.
  'Display.ListSeparator',       // ", "
  // The stop that ends a heading before the body is the one English uses. A
  // punctuation mark rather than a word, so there is nothing to translate and
  // nothing to get wrong; only Japanese and Chinese differ, taking the
  // ideographic full stop, which carries no space after it.
  'Display.SentenceSeparator',   // ". "
  // The colon between a link's words and its address on the command line is the
  // one English uses. A punctuation mark rather than a word, so there is nothing to
  // translate and nothing to get wrong; French puts a narrow no-break space before
  // it, and Japanese and Chinese take the full-width colon.
  'Cli.UpdateDownloadLink',      // "{0}: {1}"
  // The size and elapsed unit suffixes. Dutch abbreviates them exactly as
  // English does, so there is nothing to translate and nothing to get wrong.
  // A per-language keep rather than a universal one because fr, ru and uk do
  // NOT: French takes To/Go/Mo/Ko/o, Russian and Ukrainian take ТБ/ГБ/МБ/КБ/Б and
  // мс/с, and all three carry real values in their MAP.
  'Display.Size.TB',           // {0} TB
  'Display.Size.GB',           // {0} GB
  'Display.Size.MB',           // {0} MB
  'Display.Size.KB',           // {0} KB
  'Display.Size.B',            // {0} B
  'Display.Elapsed.Ms',        // {0:F0}ms
  'Display.Elapsed.S',         // {0:F1}s
  // The command line's answer letter for no is N, the first letter of this language's
  // word for no.
  'Cli.UpdateAnswerNo',
];

// Satellite-only CLDR plural overrides. All six are the same point of Dutch
// grammar: an attributive adjective before an indefinite singular het-word
// drops its -e, so "1 overbodig bestand" against "3 overbodige bestanden", and
// no gate can see a missing one (flag-retranslation only ever resets an
// override, never creates one). The CLI's five counted lines each interpolate
// the file noun after "overbodig", so each needs its own singular.
const OVERRIDES = {
  'Cli.FoundOrphans.One': `{0} overbodig {1} gevonden om op te ruimen ({2}).`,
  'Cli.DeletingFiles.One': `{0} overbodig {1} verwijderen...`,
  'Cli.DeletedFiles.One': `{0} overbodig {1} definitief verwijderd.`,
  'Cli.MovingFiles.One': `{0} overbodig {1} verplaatsen naar {2}...`,
  'Cli.MovedFiles.One': `{0} overbodig {1} verplaatst.`,
};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Over`,
  'Window.Registered.Title': `Ongemoeid gelaten bestanden`,
  'Window.Orphaned.Title': `Overbodige bestanden die veilig kunnen worden verwijderd`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `PATCHES`,
  'Section.Registered.Details': `PRODUCTGEGEVENS`,
  'Section.Backup.Folder': `BACK-UPMAP`,
  'Section.SayThanks': `ZEG BEDANKT`,

  // Field labels
  'Field.Reason': `Reden`,
  'Field.Author': `Auteur`,
  'Field.Application': `Toepassing`,
  'Field.Title': `Titel`,
  'Field.Subject': `Onderwerp`,
  'Field.Keywords': `Trefwoorden`,
  'Field.SigningCertificate': `Ondertekeningscertificaat`,
  'Field.FileSize': `Bestandsgrootte`,
  'Field.Comment': `Opmerking`,
  'Field.ProductName': `Productnaam`,
  'Field.File': `Bestand`,
  'Field.Size': `Grootte`,
  'Field.Patches': `Patches`,
  'Field.UnknownProductName': `(onbekend)`,
  'Field.PatchesOnly': `(alleen patches)`,
  'Field.Missing': `ontbreekt`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_Over`,
  'Action.Copy': `Kopiëren`,
  'Action.Cut': `Knippen`,
  'Action.Paste': `Plakken`,
  'Action.SelectAll': `Alles selecteren`,
  'Action.Browse': `_Bladeren...`,
  'Action.Cancel': `_Annuleren`,
  'Action.CheckForUpdates': `Controleren op _updates`,
  'Action.Close': `_Sluiten`,
  'Action.DeletePermanently': `_Definitief verwijderen`,
  'Action.Done': `_Klaar`,
  'Action.Details': `Details`,
  'Action.LeaveATip': `_Fooi geven`,
  'Action.Donate': `_Fooi geven`,
  'Action.DonateSmall': `Fooi geven`,
  'Action.LeaveStarOnGitHub': `Geef een s_ter op GitHub`,
  'Action.Licence': `Apache 2.0-licentie`,
  'Action.Move': `Ver_plaatsen`,
  'Action.BackupFolderPlaceholder': `Pad naar de map als je verplaatst in plaats van verwijdert.`,
  'Action.Rescan': `Opnieuw _scannen`,
  'About.Link.Guide': `Handleiding en FAQ`,
  'About.Link.ReportProblem': `Een probleem melden`,
  'About.AutoUpdateCheck': `Automatisch controleren op updates`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Fooi geven`,
  'Automation.Donate': `Fooi geven`,
  'Automation.DonateSmall': `Fooi geven`,
  'Automation.CancelOperation': `Bewerking annuleren`,
  'Automation.CancelScan': `Scan annuleren`,
  'Automation.CancelStartupScan': `Opstartscan annuleren`,
  'Automation.Close': `Sluiten`,
  'Automation.CloseWindow': `Venster sluiten`,
  'Automation.CloseResult': `Resultaat sluiten en terug naar het hoofdvenster`,
  'Automation.LeaveStarOnGitHub.About': `Geef een ster op github`,
  'Automation.Minimise': `Minimaliseren`,
  'Automation.ConfirmDelete': `Definitief verwijderen haalt de overbodige bestanden weg. Annuleren sluit het venster zonder iets te verwijderen.`,
  'Automation.ConfirmMove': `Verplaatsen zet de overbodige bestanden in de gekozen doelmap. Annuleren laat ze waar ze zijn.`,
  'Automation.SayThanks': `Zeg bedankt`,
  'Automation.CheckForUpdates': `Controleren op updates`,
  'Automation.CheckForUpdates.HelpText': `Kijkt op de releasepagina van github of er een nieuwere versie is.`,
  'Automation.About.Guide.HelpText': `Opent het readme-bestand op github in je browser.`,
  'Automation.About.ReportProblem.HelpText': `Opent de issue-tracker op github.com in je browser.`,
  'Automation.AutoUpdateCheck.HelpText': `Als dit is aangevinkt, kijkt InstallerClean bij het starten op github of er een nieuwere versie is.`,
  'Automation.Licence.HelpText': `Opent het licentiebestand op github.com in je browser.`,
  'Automation.Section.BackupFolder': `Back-upmap`,
  'Automation.Section.Patches': `Patches`,
  'Automation.Section.ProductDetails': `Productgegevens`,
  'Automation.BackupFolder': `Back-upmap`,
  'Automation.OperationProgress': `Voortgang van de bewerking`,
  'Automation.RescanInstaller': `{InstallerFolder} opnieuw scannen`,
  'Automation.ScanningProgress': `Voortgang van de scan`,
  'Automation.StartupScanProgress': `Voortgang van de opstartscan`,
  'Automation.ViewOrphanedFiles': `Details, overbodige bestanden`,
  'Automation.ViewOrphanedFiles.HelpText': `Beschikbaar om op te ruimen.`,
  'Automation.ViewRegisteredFiles': `Details, ongemoeid gelaten bestanden`,
  'Automation.ViewRegisteredFiles.HelpText': `Alleen-lezen overzicht.`,
  'Automation.SortStatus.Ascending': `Gesorteerd op {0}, oplopend`,
  'Automation.SortStatus.Descending': `Gesorteerd op {0}, aflopend`,
  'Automation.Scroll.ScanResults': `Scanresultaten`,
  'Automation.Scroll.ResultDetails': `Resultaatdetails`,
  'Automation.Scroll.FileDetails': `Bestandsdetails`,
  'Automation.Scroll.DialogBody': `Dialoogtekst`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Bestanden die niet konden worden verwerkt`,
  'Automation.RegisteredMissingSeeAlso': `Legt uit wat deze map is en hoe je een bestand terugzet, in het README-bestand`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Elke fooi wordt zeer gewaardeerd`,
  'Tooltip.CancellingPending': `Annulering aangevraagd. InstallerClean wacht tot de huidige stap een stoppunt bereikt. Dit kan enkele seconden duren bij zware I/O of een aanroep naar de MSI-database.`,
  'Tooltip.Close': `Sluiten`,
  'Tooltip.LeaveStarOnGitHub.About': `Een ster helpt anderen het te vinden`,
  'Tooltip.Minimise': `Minimaliseren`,
  'Tooltip.Move': `De overbodige bestanden naar de back-upmap verplaatsen`,
  'Tooltip.MoveNeedsDestination': `De overbodige bestanden naar een back-upmap verplaatsen. Die kies je hierna.`,
  'Tooltip.Delete': `De overbodige bestanden definitief verwijderen. Gebruik Verplaatsen als je jezelf eerst wilt overtuigen dat alles goed is.`,
  'Tooltip.SigningCertificate': `Naam van het onderwerp uit het ingebedde Authenticode-certificaat. Niet via de certificaatketen geverifieerd.`,

  // Body copy
  'Body.MainExplanation.Lead': `Overbodige bestanden hieronder zijn veilig te verwijderen.`,
  'Body.MainExplanation.Why': `Ze staan in {InstallerFolder}. InstallerClean vraagt Windows naar elk geïnstalleerd programma: een bestand wordt aangemerkt als veilig te verwijderen wanneer geen enkel programma het opeist ({0}), of wanneer een nieuwere patch het heeft vervangen en geen enkel programma erop kan terugvallen ({1}).`,
  'Body.MainExplanation.Action': `Verplaats ze naar een back-upmap die je zelf kiest en verwijder die map zodra je zeker weet dat je programma's nog gewoon bijwerken en verwijderen. Terugzetten in {InstallerFolder} herstelt alles. Of verwijder ze nu definitief.`,
  'Body.NotScanned.Lead': `Nog niets gescand.`,
  'Body.NotScanned.Why': `Klik op Opnieuw scannen om {InstallerFolder} te doorzoeken op installatiebestanden die geen enkel programma nog nodig heeft.`,
  'Body.PendingReboot.Lead': `Deze bestanden kunnen op dit moment niet worden opgeruimd.`,
  'Body.PendingReboot.MsiExecuteMutex': `Er is op dit moment iets bezig met Windows Installer, zoals Windows Update of een programma dat wordt geïnstalleerd of verwijderd. Verplaatsen en Verwijderen staan stil zolang dat loopt, zodat InstallerClean {InstallerFolder} niet aanraakt totdat het klaar is. Klik daarna op Opnieuw scannen, dan komen ze terug.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig is, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als Windows het dan nog steeds weigert, is dit geen machine die InstallerClean kan opruimen.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean kon niet controleren of Windows Installer bezig is, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als het dan nog steeds niet kan controleren, is dit geen machine die InstallerClean kan opruimen.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean kon niet controleren of Windows Installer bezig is, omdat Windows een fout gaf: {0} (fout {1}). Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als het dan nog steeds niet kan controleren, is dit geen machine die InstallerClean kan opruimen.`,
  'Body.PendingReboot.InstallerInProgress': `Een eerdere Windows Installer-installatie is nog niet afgerond, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows. Een installatie die op een herstart wacht, gaat daarna verder, en de volgende keer dat je InstallerClean start, controleert het opnieuw. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows heeft een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart, dus Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Body.NoFileSelected': `Selecteer een bestand om de details te bekijken.`,
  'Body.NoProductSelected': `Selecteer een product om de details te bekijken.`,
  'Body.NoMetadata': `Geen metadata beschikbaar.`,
  'Body.RegisteredMissingFromDisk': `Dit installatiebestand ontbreekt. Dat levert nu geen problemen op, en dat blijft zo tot de dag waarop je het bijbehorende programma wilt bijwerken of verwijderen. Die stap kan dan mislukken, omdat Windows dit bestand zoekt en het er niet is.\n\nOm het terug te zetten heb je het installatieprogramma nodig van de versie die je al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft dit bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `Het README-bestand [legt uit wat deze map is], en hoe je een bestand terugzet, in Microsofts eigen woorden.`,
  'Body.NoPatches': `(geen)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Verweesd`,
  'Reason.Superseded': `Vervangen`,
  'Reason.Obsoleted': `Verouderd`,

  // Status / progress text
  'Status.Scanning': `Scannen...`,
  'Status.Cancelling': `Annuleren...`,
  'Status.StartingScan': `Scan starten...`,
  'Status.QueryingApi': `Windows vragen naar geïnstalleerde software...`,
  'Status.ScanningCache': `Installatiecache scannen...`,
  'Status.CheckingRegistry': `Register controleren op extra pakketten...`,
  'Status.RegisteredPackagesFound': `Bestanden vergelijken met de geïnstalleerde programma's...`,
  'Status.CheckingRemaining': `Overige bestanden controleren...`,
  'Status.ScanComplete': `Scan voltooid ({0})`,
  'Status.FoundUnused': `Je kunt {0} {1} veilig verwijderen.`,
  'Status.PreparingDestination': `Doelmap voorbereiden...`,
  'Status.Moving': `Overbodige bestanden verplaatsen...`,
  'Status.Deleting': `Overbodige bestanden verwijderen...`,
  'Status.MoveCancelled.Partial': `Verplaatsen geannuleerd. {0} van {1} {2} verwerkt.`,
  'Status.DeleteCancelled.Partial': `Verwijderen geannuleerd. {0} van {1} {2} verwerkt.`,
  'Status.MoveFailed': `{0}. Details in {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Het crashlog kon niet worden weggeschreven.`,
  'Status.DeleteFailed': `{0}. Details in {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Het crashlog kon niet worden weggeschreven.`,
  'Status.ScanAccessDenied': `Toegang geweigerd. Windows heeft de scan geweigerd.`,
  'Status.ScanStopped': `Scan gestopt.`,
  'Status.ScanCancelled': `Scan geannuleerd.`,
  'Status.Ready': `Klaar`,
  'Status.ScanFailedDetails': `Scan mislukt ({0}). Details in {1}.`,
  'Status.ScanFailedDetails.NoLog': `Scan mislukt ({0}). Het crashlog kon niet worden weggeschreven.`,

  // Completion screen
  'Completion.AllClean': `Alles schoon`,
  'Completion.NothingToCleanUp': `Niets op te ruimen in {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `{0} {1} gescand in {2}`,
  'Completion.Freed': `{0} vrijgemaakt`,
  'Completion.Moved': `{0} verplaatst`,
  'Completion.NothingMoved': `Er is niets verplaatst`,
  'Completion.NothingDeleted': `Er is niets verwijderd`,
  'Completion.FailedCount.Singular': `{0} bestand kon niet worden verplaatst.`,
  'Completion.FailedCount.Plural': `{0} bestanden konden niet worden verplaatst.`,
  'Completion.FailedCountDelete.Singular': `{0} bestand kon niet worden verwijderd.`,
  'Completion.FailedCountDelete.Plural': `{0} bestanden konden niet worden verwijderd.`,
  'Completion.MoveSummary.Singular': `{0} {1} verplaatst naar: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} verplaatst naar: {2}`,
  'Completion.MoveCancelledSummary': `{0} van {1} {2} naar {3} verplaatst voordat je annuleerde.`,
  'Completion.PermanentDeleteCancelledSummary': `{0} van {1} {2} definitief verwijderd voordat je annuleerde.`,
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} definitief verwijderd`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} definitief verwijderd`,
  'Completion.DonateAsk': `Elke fooi wordt zeer gewaardeerd`,
  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} bestand ongemoeid gelaten`,
  'Summary.RegisteredStillUsed.Plural': `{0} bestanden ongemoeid gelaten`,
  'Summary.OrphanedToCleanUp.Singular': `{0} overbodig bestand om op te ruimen`,
  'Summary.OrphanedToCleanUp.Plural': `{0} overbodige bestanden om op te ruimen`,
  'Summary.MissingFromDisk.Singular': `Windows heeft een vermelding van {0} bestand dat niet in {InstallerFolder} staat: {1}. In het dagelijks gebruik levert dat geen problemen op, maar bijwerken of verwijderen van dat programma kan mislukken. Open Details voor wat je kunt doen.`,
  'Summary.MissingFromDisk.Plural': `Windows heeft vermeldingen van {0} bestanden die niet in {InstallerFolder} staan: {1}. In het dagelijks gebruik leveren die geen problemen op, maar bijwerken of verwijderen van die programma's kan mislukken. Open Details voor wat je kunt doen.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} ander programma`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} andere programma's`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} bestand waarbij de records geen programma noemen`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} bestanden waarbij de records geen programma noemen`,
  'Summary.OperationFiles': `{0} van {1} {2}`,
  'Summary.OrphanedWindow': `{0} {1} om op te ruimen ({2})`,
  'Summary.RegisteredWindow.Singular': `{0} bestand ongemoeid gelaten ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} bestanden ongemoeid gelaten ({1})`,

  // Confirmation dialogs
  'Confirm.MoveTitle': `{0} {1} verplaatsen ({2})?`,
  'Confirm.DeleteTitle': `{0} {1} verwijderen ({2})?`,
  'Confirm.MoveSameDrive': `Die map staat op dezelfde schijf, dus de ruimte komt pas vrij als je hem verwijdert. Kies een map op een andere schijf als je de ruimte meteen wilt hebben.`,

  // Error messages
  'Error.AdminRequiredTitle': `Toegang geweigerd`,
  'Error.AdminRequiredBody': `Windows heeft InstallerClean de toegang geweigerd, dus het is gestopt. Er is niets verwijderd.\n\nInstallerClean draaide al als administrator, dus opnieuw starten op die manier helpt niet. Windows zegt er niet bij wat er precies weigerde, dus er valt niets gerichts te proberen.`,
  'Error.StoppedTitle': `InstallerClean is gestopt`,
  'Error.ScanFailedTitle': `Scan mislukt`,
  'Error.NothingRemoved': `Er is niets verwijderd.`,
  'Error.NothingOfferedNothingRemoved': `Er is geen enkel bestand aangemerkt als veilig te verwijderen en er is niets verwijderd.`,
  'Error.InstallerDbEmpty': `Sommige records van Windows Installer op deze pc konden niet worden gelezen, dus InstallerClean kan niet vaststellen welke bestanden in {InstallerFolder} nog nodig zijn, en is gestopt.`,
  'Error.MsiAccessDenied': `Windows Installer weigerde InstallerClean te laten zien wat er geïnstalleerd is. InstallerClean draaide al als administrator, dus het nogmaals als administrator uitvoeren verandert niets. Zonder die lijst is er geen veilige manier om te bepalen welke bestanden in de cache nog nodig zijn, dus InstallerClean is gestopt.`,
  'Error.MsiNonSuccess': `Windows Installer kon InstallerClean geen leesbare lijst van de geïnstalleerde programma's geven: het las {1} {2} en daarna kwam een vermelding onleesbaar terug (foutcode {0}). In plaats van met een half gelezen lijst te werken is InstallerClean gestopt.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer heeft het einde van de lijst met geïnstalleerde programma's nooit gemeld: InstallerClean las {2} {3} en heeft het daarna na {0} vermeldingen opgegeven (laatste foutcode {1}). Een lijst zonder einde is niet te vertrouwen, dus InstallerClean is gestopt.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer heeft het einde van de patchlijst van een programma nooit gemeld: InstallerClean las {2} {3} en heeft het daarna na {0} vermeldingen opgegeven (laatste foutcode {1}). Een lijst zonder einde is niet te vertrouwen, dus InstallerClean is gestopt.`,
  'Error.ScanCorrelationFailed': `InstallerClean kon de Windows Installer-records niet koppelen aan de inhoud van {InstallerFolder}. Bijna niets waarnaar de records verwijzen staat daar werkelijk, en bijna niets van wat daar staat wordt door een record genoemd, waardoor er niets als overbodig kon worden aangemerkt.`,
  'Error.ScanRecordsUnreadable': `InstallerClean kon niet genoeg van de Windows Installer-records lezen om zeker te weten wat er nog nodig is: de lijst met geïnstalleerde programma's kwam onvolledig terug, en dezelfde records rechtstreeks uit het register lezen leverde ook fouten op. Een bestand kon er verweesd uitzien enkel doordat het record dat het benoemt een van de onleesbare was, dus InstallerClean is gestopt.`,
  'Error.InvalidDestinationTitle': `Ongeldige bestemming`,
  'Error.DestinationWriteFailedTitle': `Kon die back-upmap niet gebruiken`,
  'Error.MoveFailedTitle': `Verplaatsen mislukt`,
  'Error.DeleteFailedTitle': `Verwijderen mislukt`,
  'Error.SettingNotSavedTitle': `Instelling niet opgeslagen`,
  'Error.SettingNotSavedBody': `De wijziging kon niet worden opgeslagen. InstallerClean gaat bij de volgende start terug naar de vorige instelling.`,
  'Error.LanguageNotChangedBody': `De taal is niet gewijzigd, omdat InstallerClean de instelling niet kon opslaan.`,
  'Error.DestinationInsideInstaller': `De bestemming mag niet in de Windows Installer-map liggen.`,
  'Error.DestinationInSystemFolder': `De bestemming {0} verwijst naar een locatie onder een Windows-systeemmap. Kies een pad buiten %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% en %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Onvoldoende ruimte`,
  'Error.NotEnoughSpaceBody': `Er is te weinig plek op {0}\n\nVereist: {1}\nBeschikbaar: {2}`,
  'Error.AccessDeniedDestination': `Je hebt geen schrijfrechten voor {0}.\nProbeer een map in je gebruikersprofiel of op een schijf die van jou is.`,
  'Error.PathTooLong': `Het pad {0} is te lang voor Windows. Kies een korter pad.`,
  'Error.DestinationMissing': `De map {0} bestaat niet en kon niet worden aangemaakt. Controleer de stationsletter of het netwerkpad.`,
  'Error.IOWriteDestination': `Windows kan niet schrijven naar {0}.\nDetails in {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows kan niet schrijven naar {0}. Het crashlog kon niet worden weggeschreven.`,
  'Error.WriteDestination': `Kan niet schrijven naar {0}.\nDetails in {1}.`,
  'Error.WriteDestination.NoLog': `Kan niet schrijven naar {0}. Het crashlog kon niet worden weggeschreven.`,
  'Error.MissingSourceFile': `Bestand bestaat niet meer.`,
  'Error.SourceIsReparsePoint.Singular': `Dit bestand is op een bijzondere manier opgeslagen waar InstallerClean niet aan komt, dus het is ongemoeid gelaten.`,
  'Error.CandidateOutsideCache.Singular': `Dit bestand staat niet rechtstreeks in de Windows Installer-map, dus het is ongemoeid gelaten.`,
  'Error.AccessDenied.Singular': `Windows heeft InstallerClean de toegang geweigerd, dus dit bestand is blijven staan.`,
  'Error.AccessDenied.Plural': `Windows heeft InstallerClean de toegang geweigerd, dus deze bestanden zijn blijven staan.`,
  'Error.FileInUse.Singular': `Een ander programma gebruikt dit bestand, dus het is blijven staan. Probeer het later opnieuw.`,
  'Error.FileInUse.Plural': `Een ander programma gebruikt deze bestanden, dus ze zijn blijven staan. Probeer het later opnieuw.`,
  'Error.IOFailure.Singular': `Het lezen of schrijven van dit bestand is mislukt, dus het is blijven staan.`,
  'Error.IOFailure.Plural': `Het lezen of schrijven van deze bestanden is mislukt, dus ze zijn blijven staan.`,
  'Error.UnknownError.Singular': `Er is iets onverwachts misgegaan met dit bestand, dus het is blijven staan.`,
  'Error.UnknownError.Plural': `Er is iets onverwachts misgegaan met deze bestanden, dus ze zijn blijven staan.`,
  'Error.MoveIntoInstaller': `Weigert bestanden naar de Windows Installer-map te verplaatsen (bestemming: {0}).`,
  'Error.DestinationNotFullyQualified': `De back-upmap moet een volledig pad naar een map zijn, beginnend met een stationsletter of een netwerkshare (bijvoorbeeld D:\\Backup of \\\\server\\backup). InstallerClean kan deze niet gebruiken: {0}`,
  'BrowserLaunch.FailedTitle': `Kon je browser niet openen`,
  'UpdateCheck.Title': `Controleren op updates`,
  'UpdateCheck.Status.Checking': `Controleren...`,
  'UpdateCheck.Status.UpToDate': `Je bent bij.`,
  'UpdateCheck.Failed.NetworkUnavailable': `Kon GitHub niet bereiken. Controleer je internetverbinding en probeer het opnieuw.`,
  'UpdateCheck.Failed.ServerError': `De updatecontrole ontving een fout in plaats van de releasepagina van GitHub. Probeer het later opnieuw, of open [de releasepagina] in je browser.`,
  'UpdateCheck.Failed.ResponseParseError': `De updatecontrole kon uit het antwoord van GitHub niet opmaken welke versie de nieuwste is. Probeer het later opnieuw, of open [de releasepagina] in je browser.`,
  'UpdateCheck.Failed.Timeout': `De controle duurde te lang. Je verbinding met GitHub is mogelijk traag; probeer het opnieuw.`,
  'UpdateCheck.Failed.Unknown': `De controle is om een onbekende reden mislukt. De details staan in {0}, mocht je het willen melden.`,
  'BrowserLaunch.ClipboardOk': `De link staat op je klembord, dus je kunt hem zelf plakken:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean kon de link ook niet naar je klembord kopiëren, dus hier is hij:&#10;&#10;{0}`,
  'Error.DestinationChangedMidBatch': `InstallerClean kon de back-upmap niet meer bevestigen en is gestopt. Controleer {0}, klik daarna op Opnieuw scannen en probeer het opnieuw.`,
  'Error.CannotWriteFolder': `Kan niet schrijven naar {0}.`,
  'Error.DestinationCollision': `Er staat al een bestand met de naam '{0}' in de back-upmap.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Het is al actief.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Er is een onverwachte fout opgetreden en InstallerClean moet worden afgesloten.\n\n{0}\n\nDetails weggeschreven naar:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Er is een onverwachte fout opgetreden en InstallerClean moet worden afgesloten.\n\n{0}\n\nHet crashlog kon niet worden weggeschreven.`,
  'Startup.ErrorTitle': `Opstartfout`,
  'Startup.FailedToStart': `Starten mislukt ({0}). Details weggeschreven naar:\n{1}`,
  'Startup.FailedToStart.NoLog': `Starten mislukt ({0}). Het crashlog kon niet worden weggeschreven.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Kies de doelmap voor de verplaatste bestanden`,

  // Version display
  'Version.Display': `Versie {0}`,
  'Plural.File.Singular': `bestand`,
  'Plural.File.Plural': `bestanden`,
  'Plural.Error.Singular': `fout`,
  'Plural.Error.Plural': `fouten`,
  'Plural.Package.Singular': `pakket`,
  'Plural.Package.Plural': `pakketten`,
  'Plural.Product.Singular': `product`,
  'Plural.Product.Plural': `producten`,
  'Plural.Patch.Singular': `patch`,
  'Plural.Patch.Plural': `patches`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `minder dan een seconde`,
  'Display.ElapsedLong.Seconds': `{0:F1} seconden`,
  'CrashLog.PrivacyHeader': `# crash.log legt onafgevangen fouten van InstallerClean vast.\n# Met verhoogde rechten kunnen de foutmeldingen van het framework\n# bestandspaden uit de lopende sessie bevatten (waaronder profielen\n# van andere gebruikers die door Windows Installer-query's zijn\n# opgesomd). Meldingen over netwerkfouten bij de updatecontrole of\n# de POST van het rapport kunnen de bestemmings-URL en het\n# opgeloste IP- of proxyadres bevatten. Regels over onleesbare\n# Windows Installer-records kunnen een Windows-account-SID\n# (S-1-5-21-...) en de productcodes van geïnstalleerde software\n# bevatten.\n# Verwijder alle drie de soorten gegevens voordat je dit bestand\n# aan een openbaar bugrapport toevoegt.\n`,
  'Tooltip.ChangeLanguage': `Taal wijzigen. Het programma start opnieuw.`,
  'Automation.ChangeLanguage': `Taal wijzigen`,
  'Automation.ChangeLanguage.HelpText': `Het programma start opnieuw.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys. The
  // machine-contract Cli.EventLog* keys (bar Cli.EventLogUnavailable) are NOT
  // here and are stripped from the output; they stay English at runtime. In the
  // help lines translate the DESCRIPTION only: keep the command tokens, flags,
  // the {InstallerFolder} token and the exit-code numbers verbatim, keep the
  // leading spaces and column alignment (the screen is column-aligned for a
  // monospace terminal; PAD is one character shorter than PATH, so its line
  // carries one more space), and translate the PATH metavariable to PAD (it
  // names the argument, as es/pt-BR/it did).
  'Cli.UnknownArgument': `Fout: onbekend argument '{0}'`,
  'Cli.TooManyArguments': `Fout: onverwacht extra argument '{0}'. Als de verplaatsingsmap een spatie bevat, zet dan het volledige pad tussen aanhalingstekens: /m "D:\\My Backup"`,
  'Cli.Cancelling': `Annuleren...`,
  'Cli.Cancelled': `Geannuleerd.`,
  'Cli.GenericError': `Fout: onverwachte crash ({0}). Details weggeschreven naar {1}.`,
  'Cli.GenericError.NoLog': `Fout: onverwachte crash ({0}). Het crashlog kon niet worden weggeschreven.`,
  'Cli.ScanningInstaller': `{InstallerFolder} scannen...`,
  'Cli.FoundOrphans': `{0} overbodige {1} gevonden om op te ruimen ({2}).`,
  'Cli.DeletingFiles': `{0} overbodige {1} verwijderen...`,
  'Cli.DeletedFiles': `{0} overbodige {1} definitief verwijderd.`,
  'Cli.NoMoveDestination': `Fout: er is geen bestemming voor het verplaatsen opgegeven. Gebruik /m PAD. (Een standaard die in de GUI is ingesteld, geldt per gebruiker en niet voor geplande taken of serviceaccounts.)`,
  'Cli.MoveDestinationInsideInstaller': `Fout: de bestemming mag niet in de Windows Installer-map liggen.`,
  'Cli.MoveDestinationRelative': `Fout: de bestemming moet een volledig gekwalificeerd pad zijn. Ontvangen: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Fout: de bestemming {0} komt uit onder een Windows-systeemmap. Kies een pad buiten %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% en %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Fout: er is op dit moment iets bezig met Windows Installer, zoals Windows Update of een programma dat wordt geïnstalleerd of verwijderd. /m en /d zijn geblokkeerd zolang dat loopt. Probeer het opnieuw zodra het klaar is.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Fout: een eerdere Windows Installer-installatie is nog niet afgerond. /m en /d zijn geblokkeerd, dus InstallerClean raakt {InstallerFolder} niet aan. Herstart Windows en voer de opdracht dan opnieuw uit. Een installatie die op een herstart wacht, gaat daarna verder. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Fout: Windows heeft een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart ({0}). /m en /d zijn geblokkeerd. Herstart Windows en probeer het dan opnieuw.`,
  'Cli.MovingFiles': `{0} overbodige {1} verplaatsen naar {2}...`,
  'Cli.MovedFiles': `{0} overbodige {1} verplaatst.`,
  'Cli.MutexBlocked': `Een ander InstallerClean-proces houdt de single-instance-vergrendeling vast (het venster van de app, een andere uitvoering via de opdrachtregel of het verwijderprogramma van InstallerClean). Exit 75 (tijdelijk); je kunt het later veilig opnieuw proberen.`,
  'Cli.EventLogUnavailable': `Opmerking: het schrijven naar het gebeurtenislogboek is mislukt. Controleer de machtigingen voor het logboek Toepassing of het groepsbeleid.`,
  'Cli.Help.Header': `InstallerClean - {InstallerFolder} opschonen`,
  'Cli.Help.Usage': `Gebruik:`,
  'Cli.Help.Help': `  installerclean-cli --help     Deze helptekst weergeven (ook /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  De versie weergeven (ook -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Alleen scannen: overbodige bestanden tonen`,
  'Cli.Help.Delete': `  installerclean-cli /d         Definitief verwijderen wat overbodig is`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Verplaatsen naar de opgeslagen back-upmap`,
  'Cli.Help.MovePath': `  installerclean-cli /m PAD     Verplaatsen naar het opgegeven pad`,
  'Cli.Help.NoteLine1': `installerclean-cli blokkeert de prompt tot het klaar is, zodat een script&#10;of geplande taak erop kan wachten.`,
  'Cli.Help.MoveScheduledNote': `Die map geldt per gebruiker; geplande of SYSTEM-taken vereisen /m PAD.`,
  'Cli.Help.ExitCodesHeader': `Afsluitcodes:`,
  'Cli.Help.ExitCodeOk': `  0   geslaagd: de uitvoering deed wat gevraagd was`,
  'Cli.Help.ExitCodeError': `  1   niets verwerkt: de uitvoering is mislukt of is geweigerd`,
  'Cli.Help.ExitCodePartial': `  2   gedeeltelijk: een deel verwerkt, een deel niet (een fout of Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  tijdelijk: iets tijdelijks blokkeerde de uitvoering (zie de melding)`,
  'Cli.Help.ExitCodeCancelled': `  130 geannuleerd (Ctrl+C)`,
  'Tooltip.MoveSameDrive': `De overbodige bestanden naar de back-upmap verplaatsen. Die staat op dezelfde schijf, dus de ruimte komt pas vrij als je die map verwijdert.`,
  'Confirm.DeletePermanently.Singular': `Dit bestand wordt definitief verwijderd. Dat kan veilig, maar wil je een back-up, gebruik dan Verplaatsen.`,
  'Confirm.DeletePermanently.Plural': `Deze bestanden worden definitief verwijderd. Dat kan veilig, maar wil je een back-up, gebruik dan Verplaatsen.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean kreeg Windows niet zover het echte pad van {InstallerFolder} te bepalen, dus van geen enkel bestand kon worden aangetoond dat het erin staat en er is dus niets aangemerkt als veilig te verwijderen. Deze scan vond niets omdat die controle mislukte, niet omdat de map schoon is.`,
  'Automation.Scroll.ProductDetails': `Productgegevens`,
  'Body.PendingReboot.Other': `Windows Installer heeft iets onafgerond staan, dus Verplaatsen en Verwijderen staan stil en InstallerClean raakt {InstallerFolder} niet aan. Zodra dat voorbij is, klik je op Opnieuw scannen en komen ze terug.`,
  'Cli.TooManyArgumentsNoPath': `Fout: onverwacht extra argument '{0}'. /s en /d nemen geen verdere argumenten, en er kan maar één vlag per uitvoering worden gebruikt.`,
  'Cli.MissingFromDisk.Singular': `Windows heeft een vermelding van {0} bestand dat niet in {InstallerFolder} staat: {1}. In het dagelijks gebruik levert dat geen problemen op, maar bijwerken of verwijderen van dat programma kan mislukken. Om het bestand terug te zetten heb je het installatieprogramma nodig van de versie die je al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft dit bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op.`,
  'Cli.MissingFromDisk.Plural': `Windows heeft vermeldingen van {0} bestanden die niet in {InstallerFolder} staan: {1}. In het dagelijks gebruik leveren die geen problemen op, maar bijwerken of verwijderen van die programma's kan mislukken. Om een bestand terug te zetten heb je het installatieprogramma nodig van de versie die je van dat programma al hebt. Haal het bij de maker van het programma en voer het uit over je bestaande installatie heen. Een nieuwere versie volstaat niet: die moet eerst verwijderen wat je hebt, en juist die stap heeft het bestand nodig. Eerst verwijderen werkt om dezelfde reden ook niet. Dit zou het bestand moeten herstellen en je instellingen ongemoeid moeten laten, maar Microsoft geeft daar geen garantie op.`,
  'Cli.MoveNotEnoughSpace': `Fout: onvoldoende ruimte op {0}. Deze bestanden verplaatsen vraagt {1} en er is {2} vrij. Er is niets verplaatst.`,
  'Cli.PendingRebootBlocked.Other': `Fout: Windows Installer heeft iets onafgerond staan, dus /m en /d zijn geblokkeerd en InstallerClean raakt {InstallerFolder} niet aan. Probeer het opnieuw zodra dat voorbij is.`,
  'Cli.ScanSignal.Busy': `Windows Installer was bezig toen de scan begon, bijvoorbeeld met Windows Update of een programma dat werd geïnstalleerd of verwijderd, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra dat klaar is.`,
  'Cli.ScanSignal.Suspended': `Een eerdere Windows Installer-installatie was nog niet afgerond toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die installatie is afgerond, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit. Een installatie die op een herstart wacht, gaat daarna verder. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken.`,
  'Cli.ScanSignal.RenameInCache': `Windows had een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.RenameUnresolved': `Windows had een bestandswijziging klaarstaan voor de volgende herstart toen de scan begon, en InstallerClean kon niet zien welke bestanden die raakt, dus heeft het de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.AccessRefused': `Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean kon een Windows-instelling die het controleert niet lezen, en kon dus niet zien of Windows Installer bezig was of werk had dat op een herstart wachtte toen de scan begon. InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon, dus heeft het de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon. Windows gaf een fout: {0} (fout {1}). InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows en voer de opdracht dan opnieuw uit.`,
  'Cli.ScanSignal.Other': `Windows Installer had iets onafgerond staan toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat dat is afgerond, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra dat is afgerond.`,
  'Cli.ScanSignal.ClockSetBack': `De klok van deze pc is tijdens de scan teruggesprongen of achter gaan lopen, dus heeft InstallerClean de bestanden waarvan het niet kon zien of ze net waren toegevoegd of gewijzigd, ongemoeid gelaten. Voer de opdracht opnieuw uit.`,
  'Cli.FoundNoOrphans': `Geen overbodige bestanden geïdentificeerd.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean kon de back-upmap niet meer bevestigen en is gestopt. Controleer {0} en voer de opdracht opnieuw uit.`,
  'Cli.Help.Summary': `Verwijdert .msi/.msp die geen geïnstalleerd programma meer nodig heeft.`,
  'Cli.Help.Elevation': `Vereist een prompt als administrator; anders scant het niet.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean kon de Windows Installer-records niet koppelen aan de inhoud van {InstallerFolder}. De map bevat wel bestanden, maar geen enkel record verwijst naar iets daarin, waardoor er niets als overbodig kon worden aangemerkt.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean kan {InstallerFolder} op deze pc niet scannen. Windows meldt die map als {0}, en InstallerClean scant alleen een Installer-map die Windows op zijn eigen pad meldt.`,
  'Completion.NothingOffered': `Er kunnen geen bestanden worden verwijderd`,
  'Completion.HeldBack.Singular': `{0} bestand ongemoeid gelaten. De scan merkte het aan als veilig te verwijderen, maar de eindcontrole vóór het verplaatsen of verwijderen kon dat niet bevestigen.`,
  'Completion.HeldBack.Plural': `{0} bestanden ongemoeid gelaten. De scan merkte ze aan als veilig te verwijderen, maar de eindcontrole vóór het verplaatsen of verwijderen kon dat niet bevestigen.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows heeft een bestandswijziging klaarstaan voor de volgende herstart, en InstallerClean kan niet zien welke bestanden die raakt, dus kan het niet uitsluiten dat ze in {InstallerFolder} staan. Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Completion.MoveRestoreHint': `Verwijder die map zodra je zeker weet dat alles goed is.`,
  'Completion.MoveRestoreHintSameDrive': `Verwijder die map zodra je zeker weet dat alles goed is. Pas dan komt de ruimte echt vrij.`,
  'Confirm.MoveDestination.Singular': `Dit bestand gaat naar:`,
  'Confirm.MoveDestination.Plural': `Deze bestanden gaan naar:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Fout: Windows heeft een bestandswijziging klaarstaan voor de volgende herstart, en InstallerClean kan niet zien welke bestanden die raakt, dus kan het niet uitsluiten dat ze in {InstallerFolder} staan. /m en /d zijn geblokkeerd. Herstart Windows en probeer het dan opnieuw.`,
  'Cli.MoveRestoreHint': `Controleer of je programma's nog gewoon bijwerken en verwijderen, en verwijder daarna {0}.`,
  'Error.ScanStoppedDetails': `Dit wordt ook vastgelegd in {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean kon een van de Windows-instellingen die het controleert voordat het {InstallerFolder} aanraakt niet lezen, en kan dus niet zien of Windows Installer bezig is of werk heeft dat op een herstart wacht. Verplaatsen en Verwijderen staan stil. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw. Als de instelling dan nog steeds niet te lezen is, is dit geen machine die InstallerClean kan opruimen.`,
  'Cli.InstallerLockAccessRefused': `Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus kon het niet uitsluiten dat een bestand halverwege alsnog nodig zou zijn. Er is niets verwijderd.`,
  'Cli.MoveCancelledRestoreHint': `Het is eenvoudig ongedaan te maken. Verplaats ze vanuit {0} terug naar {InstallerFolder} en alles is weer zoals het was.`,
  'Cli.MoveInstallerLockAccessRefused': `Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus kon het niet uitsluiten dat een bestand halverwege alsnog nodig zou zijn. Er is niets verplaatst.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Fout: InstallerClean kon een van de registerwaarden die het controleert voordat het {InstallerFolder} aanraakt niet lezen, en kan dus niet zien of Windows Installer bezig is of werk heeft dat op een herstart wacht. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als het lezen dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Fout: InstallerClean kon niet controleren of Windows Installer bezig is, en kan dus een lopende installatie niet uitsluiten. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als de controle dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Fout: InstallerClean kon niet controleren of Windows Installer bezig is, omdat Windows een fout gaf: {0} (fout {1}), en kan dus een lopende installatie niet uitsluiten. /m en /d zijn geblokkeerd. Herstart Windows en probeer het opnieuw. Als de controle dan nog steeds mislukt, is dit geen machine die InstallerClean kan opruimen.`,
  'Completion.MoveCancelledRestoreHint': `Het is eenvoudig ongedaan te maken. Verplaats ze terug naar {InstallerFolder} en alles is weer zoals het was.`,
  'Error.MoveStoppedTitle': `Verplaatsen gestopt`,
  'Field.NoNamedProduct': `(geen programma)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} ontbreken`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} ontbreekt`,
  'UpdateCheck.Failed.Unknown.NoLog': `De controle is om een onbekende reden mislukt. Het crashlog kon niet worden weggeschreven.`,
  'Startup.AdminRightsNeededTitle': `Administratorrechten nodig`,
  'Startup.AdminRightsNeededBody': `InstallerClean heeft administratorrechten nodig om elk programma te zien dat op deze pc is geïnstalleerd, en draait niet als administrator, dus het scant niet. Er is niets gewijzigd.\n\nVoer InstallerClean opnieuw uit als administrator.`,
  'Cli.AdminRightsNeeded': `InstallerClean heeft administratorrechten nodig om elk programma te zien dat op deze pc is geïnstalleerd, en draait niet als administrator, dus het scant niet. Er is niets gewijzigd. Voer het opnieuw uit vanuit een prompt als administrator.`,
  'Error.ScanInstallerFolderNotFound': `Windows meldt dat {InstallerFolder} niet bestaat op deze pc, dus InstallerClean is gestopt.`,
  'Error.ScanInstallerFolderListFailed': `Windows meldde een fout toen InstallerClean de bestanden in {InstallerFolder} probeerde op te sommen, dus het kon geen volledige lijst krijgen en is gestopt.`,
  'Body.RescanNotFinished.Lead': `Niets te tonen tot de volgende scan.`,
  'Body.RescanNotFinished.Why': `De scan die na Verplaatsen of Verwijderen draait, is niet afgerond, dus er is geen lijst om te tonen. Klik op Opnieuw scannen om {InstallerFolder} opnieuw te scannen.`,
  'Body.RescanNotFinished.Recorded': `Wat de scan heeft gestopt, is vastgelegd in {0}.`,
  'Status.MatchingCount': `{0} van {1}`,
  'Status.WaitingForDrive': `Wachten tot schijf {0} reageert...`,
  'Status.WaitingForPath': `Wachten tot {0} reageert...`,
  'Action.StopWaiting': `Doorgaan _zonder te wachten`,
  'Automation.StopWaitingForDrive': `Doorgaan zonder te wachten, schijf {0}`,
  'Automation.StopWaitingForPath': `Doorgaan zonder te wachten, {0}`,
  'Status.StopWaitingLeavesAlone': `Elk bestand dat InstallerClean zonder deze locatie niet kan controleren, wordt ongemoeid gelaten.`,
  'Automation.WaitingLineWithStopKey': `{0} Druk op Alt+{1} om door te gaan zonder te wachten. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean is gestopt met wachten op schijf {0}, dus heeft het de bestanden die het zonder die schijf niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra de schijf weer normaal reageert.`,
  'Summary.SourceGivenUp.Path': `InstallerClean is gestopt met wachten op {0}, dus heeft het de bestanden die het zonder die locatie niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra de locatie weer normaal reageert.`,
  'Summary.SourcesGivenUp': `InstallerClean is gestopt met wachten op meer dan één schijf of share ({0}), dus heeft het de bestanden die het zonder die schijven of shares niet kon controleren, ongemoeid gelaten. Klik op Opnieuw scannen zodra ze weer normaal reageren.`,
  'Summary.ScanSignal.Busy': `Windows Installer was bezig toen de scan begon, bijvoorbeeld met Windows Update of een programma dat werd geïnstalleerd of verwijderd, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Klik op Opnieuw scannen zodra dat klaar is.`,
  'Summary.ScanSignal.Suspended': `Een eerdere Windows Installer-installatie was nog niet afgerond toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die installatie is afgerond, ongemoeid gelaten. Herstart Windows. Een installatie die op een herstart wacht, gaat daarna verder, en de volgende keer dat je InstallerClean start, controleert het opnieuw. Als deze melding terugkomt, voer dan de setup van het programma dat werd geïnstalleerd of verwijderd opnieuw uit, en Windows Installer biedt aan om de wijzigingen van de onafgeronde installatie ongedaan te maken.`,
  'Summary.ScanSignal.RenameInCache': `Windows had een wijziging in {InstallerFolder} klaarstaan voor de volgende herstart toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.RenameUnresolved': `Windows had een bestandswijziging klaarstaan voor de volgende herstart toen de scan begon, en InstallerClean kon niet zien welke bestanden die raakt, dus heeft het de bestanden die het niet kan controleren totdat die wijziging is doorgevoerd, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.AccessRefused': `Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean kon een Windows-instelling die het controleert niet lezen, en kon dus niet zien of Windows Installer bezig was of werk had dat op een herstart wachtte toen de scan begon. InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon, dus heeft het de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean kon niet controleren of Windows Installer bezig was toen de scan begon. Windows gaf een fout: {0} (fout {1}). InstallerClean heeft de bestanden die het niet kan controleren zolang Windows Installer bezig is, ongemoeid gelaten. Herstart Windows. De volgende keer dat je InstallerClean start, controleert het opnieuw.`,
  'Summary.ScanSignal.Other': `Windows Installer had iets onafgerond staan toen de scan begon, dus heeft InstallerClean de bestanden die het niet kan controleren totdat dat is afgerond, ongemoeid gelaten. Klik op Opnieuw scannen zodra dat is afgerond.`,
  'Summary.ScanSignal.ClockSetBack': `De klok van deze pc is tijdens de scan teruggesprongen of achter gaan lopen, dus heeft InstallerClean de bestanden waarvan het niet kon zien of ze net waren toegevoegd of gewijzigd, ongemoeid gelaten. Klik op Opnieuw scannen.`,
  'Display.DriveName': `schijf {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean is gestopt met wachten op schijf {0}, dus heeft het de bestanden die het zonder die schijf niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra de schijf weer normaal reageert.`,
  'Cli.SourceGivenUp.Path': `InstallerClean is gestopt met wachten op {0}, dus heeft het de bestanden die het zonder die locatie niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra de locatie weer normaal reageert.`,
  'Cli.SourcesGivenUp': `InstallerClean is gestopt met wachten op meer dan één schijf of share ({0}), dus heeft het de bestanden die het zonder die schijven of shares niet kon controleren, ongemoeid gelaten. Voer de opdracht opnieuw uit zodra ze weer normaal reageren.`,
  'Action.CloseWithoutDonating': `_Sluiten zonder fooi`,
  'Tooltip.Donate': `Eigenlijk zou ik geld moeten vragen voor InstallerClean, want het is ontzettend veel werk geweest, maar ik wil het gratis houden zodat het zoveel mogelijk mensen helpt. Jouw donatie maakt het de moeite waard en wordt zeer gewaardeerd.`,
  'Cli.DonateAsk': `InstallerClean is gratis. Heb je er iets aan gehad, dan wordt een fooi zeer gewaardeerd: {0}`,
  'Completion.SendReport': `_Anoniem rapport versturen`,
  'Completion.ReportPanel.Intro': `Het rapport voegt je resultaat toe aan [deze grafiek] op GitHub, die laat zien hoeveel ruimte mensen met InstallerClean vrijmaken. Het bevat ook deze technische gegevens, die me helpen eventuele bugs op te sporen:`,
  'Completion.ReportPanel.Freed': `Hoeveel ruimte er is vrijgemaakt en hoeveel bestanden er zijn verplaatst of verwijderd`,
  'Completion.ReportPanel.Durations': `Hoe lang de scan duurde, en hoe lang Verplaatsen of Verwijderen duurde en of het is voltooid`,
  'Completion.ReportPanel.LeftAlone': `Hoeveel bestanden ongemoeid zijn gelaten en waarom`,
  'Completion.ReportPanel.Windows': `Welke Windows je hebt en op welke taal die is ingesteld, en welke versie van InstallerClean je hebt uitgevoerd`,
  'Completion.ReportPanel.Errors': `Alles wat er misging`,
  'Completion.ReportPanel.ReportId': `Een willekeurige code die voor dit rapport wordt gemaakt, zodat het maar één keer wordt geteld als het vaker wordt verzonden`,
  'Completion.ReportPanel.Closing': `Op die code na zijn dit allemaal getallen of labels. Niets in het rapport noemt jou, je pc, je bestanden of je programma's, en ik zie je IP-adres nooit.`,
  'Automation.ReportInfo': `Wat het rapport bevat`,
  'Automation.Scroll.ReportContents': `Wat het rapport bevat`,
  'Completion.ReportPanel.SeeReport': `Precies zien wat er wordt verstuurd`,
  'Window.Report.Title': `Het anonieme rapport`,
  'Window.Report.Unreadable': `InstallerClean kon het rapport niet lezen.`,
  'Automation.Scroll.Waiting': `Wachten op een schijf of share`,
  'Completion.RecentChange.Singular': `Eén bestand ({2}) is ongemoeid gelaten omdat Windows aangeeft dat het is gewijzigd nadat de scan was begonnen. Als er iets aan het installeren of bijwerken was, scan dan opnieuw zodra het klaar is.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) zijn ongemoeid gelaten omdat Windows aangeeft dat ze zijn gewijzigd nadat de scan was begonnen. Als er iets aan het installeren of bijwerken was, scan dan opnieuw zodra het klaar is.`,
  'UpdateNotice.Available': `InstallerClean {0} is beschikbaar. Je hebt {1}.`,
  'UpdateNotice.Download': `Download het van GitHub`,
  'Automation.UpdateNotice.Download': `Download het van github`,
  'UpdateNotice.Recommended': `Het wordt sterk aangeraden om de nieuwste versie te gebruiken.`,
  'UpdateNotice.UpdateNow': `Nu bijwerken`,
  'UpdateNotice.Downloading': `InstallerClean {0} downloaden...`,
  'UpdateNotice.DownloadFailed': `De update kon niet worden gedownload.`,
  'UpdateNotice.InstallFailed': `De update kon niet worden geïnstalleerd.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Doorgaan zonder bij te werken`,
  'Cli.UpdatePrompt': `Nu bijwerken? Het wordt sterk aangeraden om de nieuwste versie te gebruiken. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `J`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `De nieuwe versie scant en toont wat hij vindt, zonder iets te verwijderen. Voer daarna /d opnieuw uit om te verwijderen.`,
  'Cli.UpdateListsOnlyAfterMove': `De nieuwe versie scant en toont wat hij vindt, zonder iets te verplaatsen. Voer daarna /m opnieuw uit om te verplaatsen.`,
  'Cli.UpdateRunningInstead': `In plaats daarvan wordt {0} uitgevoerd met InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Voor het scannen controleert het of er een nieuwere versie van&#10;InstallerClean is, tenzij “Automatisch controleren op updates” is&#10;uitgeschakeld voor het account waaronder het draait. Als het&#10;consolevenster op het scherm staat en de invoer en uitvoer niet zijn&#10;omgeleid, vraagt het eerst toestemming, en werkt het bij als niemand&#10;binnen een minuut antwoordt. In alle andere gevallen, bijvoorbeeld een&#10;geplande taak die wordt uitgevoerd of er nu iemand is aangemeld of niet,&#10;werkt het bij zonder te vragen. Voeg /noupdate toe om de controle over te&#10;slaan.`,
  'UpdateNotice.Scoop': `Deze kopie is met Scoop geïnstalleerd. Bijwerken doe je door InstallerClean te sluiten en dit uit te voeren:`,
  'UpdateNotice.ScoopGlobal': `Deze kopie is met Scoop voor alle gebruikers geïnstalleerd. Bijwerken doe je door InstallerClean te sluiten, een terminal als administrator te openen en dit uit te voeren:`,
  'UpdateNotice.CommandCopied': `Gekopieerd`,
  'UpdateNotice.CopyFailed': `Kopiëren is niet gelukt. Selecteer de opdracht en kopieer hem zelf.`,
  'Automation.UpdateNotice.CopyCommand': `De opdracht kopiëren`,
  'Automation.UpdateNotice.ScoopCommand': `Bijwerkopdracht van Scoop`,
  'Cli.UpdateInUse': `InstallerClean is in gebruik en kan zichzelf nu dus niet bijwerken.`,
  'Error.FolderWillNotGiveFilesBack': `Je kunt bestanden opslaan in {0}, maar ze niet opnieuw openen, dus InstallerClean verplaatst er geen bestanden naartoe.`,
  'UpdateNotice.NeedsNetFramework48': `Deze versie heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en open daarna InstallerClean om bij te werken.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} kan niet automatisch worden geïnstalleerd.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean kan niet vaststellen of het met zijn eigen setup is geïnstalleerd en kan zichzelf dus niet bijwerken.`,
  'UpdateNotice.DownloadNetFramework48': `Download .NET Framework 4.8 van Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Download .NET Framework 4.8 van Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Deze versie heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en voer daarna InstallerClean opnieuw uit om bij te werken.`,
  'Cli.ReportPrompt': `Een anoniem rapport van deze uitvoering versturen? Het is opgeslagen in {0}. Typ ? om te zien wat erin staat. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `de grafiek op {0}`,
  'Cli.ReportIntro': `Het rapport voegt je resultaat toe aan {0}, die laat zien hoeveel ruimte mensen met InstallerClean vrijmaken. Het bevat ook deze technische gegevens, die me helpen eventuele bugs op te sporen:`,
  'Cli.ReportInFull': `Het volledige rapport staat hieronder.`,
  'Cli.ReportSent': `Rapport verstuurd. Bedankt.`,
  'Cli.ReportNotSent': `Rapport niet verstuurd.`,
  'Cli.ReportCouldNotBeSent': `Het rapport kon niet worden verstuurd. Het wordt bewaard in {0}.`,
  'Cli.ReportWaiting': `Een rapport dat sinds een eerdere uitvoering wacht, wordt nu verstuurd.`,
  'Cli.UpdateRunningNewer': `{0} wordt uitgevoerd met InstallerClean {1}. Na afloop neemt deze versie de plaats van deze kopie in.`,
  'Cli.UpdateNotRun': `De nieuwere versie kon niet worden uitgevoerd.`,
  'UpdateNotice.CheckingDownload': `Download controleren...`,
  'Cli.MutexLostDelete': `Gestopt na het verwijderen van {0} van {1} {2}: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 2 (gedeeltelijk).`,
  'Cli.MutexLostMove': `Gestopt na het verplaatsen van {0} van {1} {2} naar {3}: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 2 (gedeeltelijk).`,
  'Cli.CoverLostNoWorkDelete': `Gestopt voordat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 75 (tijdelijk).`,
  'Cli.CoverLostNoWorkMove': `Gestopt voordat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Voer dezelfde opdracht opnieuw uit. Exit 75 (tijdelijk).`,
  'Cli.UpdateNoAnswer': `Na een minuut geen antwoord, dus InstallerClean werkt bij zonder te vragen, zoals wanneer er niemand is om te antwoorden.`,
  'Cli.ReportNoAnswer': `Na een minuut geen antwoord.`,
  'Startup.PlantedConfigRefusal': `InstallerClean start niet omdat er naast het programma een bestand met de naam {0} staat, en InstallerClean wordt niet met zo'n bestand geleverd. Verwijder dat bestand en open InstallerClean daarna opnieuw.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en open InstallerClean daarna opnieuw.`,
  'Cli.NeedsNetFramework48': `InstallerClean heeft .NET Framework 4.8 nodig. Installeer het van Microsoft, herstart de pc en voer InstallerClean daarna opnieuw uit.`,
  'Window.Notices.Title': `Kennisgevingen van derden`,
  'About.Link.Notices': `Kennisgevingen van derden`,
  'Automation.About.Notices.HelpText': `Toont de licenties van de lettertypen, pictogrammen en code die InstallerClean bevat.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  De kennisgevingen van derden weergeven`,
  'Startup.NeedsWindows10Version1607': `InstallerClean heeft Windows 10 versie 1607 of nieuwer, of Windows 11 nodig.`,
  'Cli.ReportCancelledWhileSending': `Geannuleerd tijdens het versturen van het rapport. Het kan toch zijn aangekomen.`,
  'UpdateNotice.WhatsNew': `Wat\u00a0is\u00a0er\u00a0nieuw`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Opent de releases van InstallerClean op github in je browser, de nieuwste eerst.`,
  'About.Link.WhatsNew': `Wat is er nieuw in deze versie`,
  'Automation.About.WhatsNew.HelpText': `Opent de pagina van deze versie op github in je browser.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer draait nog, zoals het een paar minuten doet nadat een programma is geïnstalleerd, bijgewerkt of verwijderd, en zolang het venster van een installatieprogramma open blijft staan. Totdat het stopt, verplaatst of verwijdert InstallerClean niets. Sluit elk installatieprogramma dat je open hebt, wacht een paar minuten en klik dan op Opnieuw scannen.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Fout: Windows Installer draait nog, zoals het een paar minuten doet nadat een programma is geïnstalleerd, bijgewerkt of verwijderd, en zolang het venster van een installatieprogramma open blijft staan. /m en /d zijn geblokkeerd totdat het is gestopt. Probeer het over een paar minuten opnieuw.`,
  'Error.FileLeftInHand': `InstallerClean heeft dit bestand opzijgezet voor een laatste controle en Windows stond niet toe dat het werd teruggezet. Het staat in {0}. De volgende scan probeert het opnieuw.`,
  'Status.WaitingForInstaller': `Wachten tot Windows Installer klaar is...`,
  'Status.CheckingAgain': `De resterende bestanden opnieuw controleren...`,
  'Error.DeleteStoppedTitle': `Verwijderen gestopt`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean is gestopt omdat de Windows Installer-records bleven veranderen terwijl het de bestanden controleerde, wat gebeurt terwijl er programma's worden geïnstalleerd of bijgewerkt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean is gestopt omdat Windows niet toestond dat het de registersleutels bewaakt waarin Windows Installer zijn records bijhoudt, dus kan het niet zien of die veranderen terwijl het bezig is. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean kon een map die het in {InstallerFolder} nodig heeft niet aanmaken (Windows-fout {0}), dus het heeft niets verplaatst of verwijderd. Probeer het opnieuw. Als het blijft gebeuren, laat het me dan alsjeblieft weten via Een probleem melden in Over, met het foutnummer erbij.`,
  'Cli.WaitingForInstaller': `Wachten tot Windows Installer klaar is. InstallerClean gaat vanzelf verder zodra dat zo is.`,
  'Cli.CheckingAgain': `De resterende bestanden opnieuw controleren.`,
  'Cli.BatchEnded.WaitBoundReached': `Fout: Windows Installer bleef 30 minuten bezig, dus InstallerClean is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. Voer de opdracht later opnieuw uit om verder te gaan.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Fout: de Windows Installer-records bleven veranderen terwijl InstallerClean de bestanden controleerde, wat gebeurt terwijl er programma's worden geïnstalleerd of bijgewerkt, dus het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt. Probeer het opnieuw zodra de installaties klaar zijn.`,
  'Cli.BatchEnded.WatchUnavailable': `Fout: Windows stond InstallerClean niet toe de registersleutels te bewaken waarin Windows Installer zijn records bijhoudt, dus kan het niet zien of die veranderen terwijl het bezig is, en het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Fout: InstallerClean kon een map die het in {InstallerFolder} nodig heeft niet aanmaken (Windows-fout {0}), dus het heeft niets verplaatst of verwijderd.`,
  'Cli.BatchEnded.AccessRefused': `Fout: Windows weigerde InstallerClean toestemming om te controleren of Windows Installer bezig was, dus het is gestopt. Bestanden die het al had verplaatst of verwijderd, blijven verplaatst of verwijderd. De rest is niet aangeraakt.`,
  'Status.WaitingForUnfinishedInstall': `Wachten op een installatie die niet is afgerond. Als er niets wordt geïnstalleerd, annuleer dan en herstart Windows.`,
  'Cli.ScanPutBack': `Deze scan heeft installatiebestanden teruggezet in {InstallerFolder} die een eerder Verplaatsen of Verwijderen had opzijgezet en niet had teruggezet: {0}`,
  'Cli.PutBackPutBack': `InstallerClean heeft installatiebestanden teruggezet in {InstallerFolder} die een eerder Verplaatsen of Verwijderen had opzijgezet en niet had teruggezet: {0}`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean heeft administratorrechten nodig om bestanden terug te zetten in {InstallerFolder}, en draait niet als administrator, dus het heeft niets teruggezet. Er is niets gewijzigd. Voer het opnieuw uit vanuit een prompt als administrator.`,
  'Cli.PutBackTooManyArguments': `Fout: onverwacht extra argument '{0}'. /putback accepteert geen verdere argumenten.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean kon het terugzetten van installatiebestanden die een eerder Verplaatsen of Verwijderen in zijn tijdelijke map in {InstallerFolder} had opzijgezet, niet afronden. Het probeert het bij elke scan opnieuw.`,
  'Summary.LeftInHand.Singular': `InstallerClean kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}\nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin. Een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.\nJe kunt het zelf terugzetten in {InstallerFolder}. Als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan terug te zetten.`,
  'Summary.LeftInHand.Plural': `InstallerClean kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}\nVoordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin. Een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig om een programma te herstellen, wijzigen of verwijderen.\nJe kunt ze zelf terugzetten in {InstallerFolder}. Als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert ze ook bij elke scan terug te zetten.`,
  'Cli.ScanLeftInHand.Singular': `Deze scan kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig. Je kunt het zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan opnieuw.`,
  'Cli.ScanLeftInHand.Plural': `Deze scan kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig. Je kunt ze zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert het ook bij elke scan opnieuw.`,
  'Cli.PutBackLeftInHand.Singular': `InstallerClean kon dit installatiebestand niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft dit bestand daar laten staan, en Windows Installer heeft het mogelijk nog nodig. Je kunt het zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al een bestand met dezelfde naam staat, kies dan “Dit bestand overslaan”. InstallerClean probeert het ook bij elke scan opnieuw.`,
  'Cli.PutBackLeftInHand.Plural': `InstallerClean kon deze installatiebestanden niet terugzetten in {InstallerFolder}: {0}. Voordat InstallerClean een bestand verplaatst of verwijdert, zet het dat bestand voor een laatste controle opzij in zijn tijdelijke map daarin; een eerder Verplaatsen of Verwijderen heeft ze daar laten staan, en Windows Installer heeft ze mogelijk nog nodig. Je kunt ze zelf terugzetten in {InstallerFolder}; als Windows meldt dat daar al bestanden met dezelfde namen staan, kies dan “Deze bestanden overslaan”. InstallerClean probeert het ook bij elke scan opnieuw.`,
  'Cli.PutBackNoTurn': `Deze uitvoering heeft niets teruggezet: een andere uitvoering van InstallerClean was nog bestanden aan het terugzetten in {InstallerFolder} toen deze uitvoering stopte met erop te wachten.`,
  'Status.WaitingForAPutBack': `Wachten tot InstallerClean klaar is met het terugzetten van bestanden van een eerder Verplaatsen of Verwijderen...`,
  'Cli.WaitingForAPutBack': `Wachten tot een andere uitvoering van InstallerClean klaar is met het terugzetten van bestanden in {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Een andere uitvoering van InstallerClean was nog bestanden aan het terugzetten in {InstallerFolder}, dus deze scan is doorgegaan zonder te wachten tot die klaar was.`,
  'Error.FileKeptChanging.Singular': `Dit bestand bleef veranderen terwijl InstallerClean ermee bezig was, dus het is blijven staan. Probeer het later opnieuw.`,
  'Error.FileKeptChanging.Plural': `Deze bestanden bleven veranderen terwijl InstallerClean ermee bezig was, dus ze zijn blijven staan. Probeer het later opnieuw.`,
  'Error.SourceIsReparsePoint.Plural': `Deze bestanden zijn op een bijzondere manier opgeslagen waar InstallerClean niet aan komt, dus ze zijn ongemoeid gelaten.`,
  'Error.CandidateOutsideCache.Plural': `Deze bestanden staan niet rechtstreeks in de Windows Installer-map, dus ze zijn ongemoeid gelaten.`,
  'Completion.SpareCopy.Singular': `Je kunt de overtollige kopie van een installatiebestand verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}\nHet bestand zelf is niet verplaatst en staat nog in {InstallerFolder}. Windows liet InstallerClean de kopie niet verwijderen.`,
  'Completion.SpareCopy.Plural': `Je kunt de overtollige kopieën van installatiebestanden verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}\nDe bestanden zelf zijn niet verplaatst en staan nog in {InstallerFolder}. Windows liet InstallerClean de kopieën niet verwijderen.`,
  'Cli.SpareCopy.Singular': `Je kunt de overtollige kopie van een installatiebestand verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}. Het bestand zelf is niet verplaatst en staat nog in {InstallerFolder}. Windows liet InstallerClean de kopie niet verwijderen.`,
  'Cli.SpareCopy.Plural': `Je kunt de overtollige kopieën van installatiebestanden verwijderen die InstallerClean in je back-upmap heeft achtergelaten: {0}. De bestanden zelf zijn niet verplaatst en staan nog in {InstallerFolder}. Windows liet InstallerClean de kopieën niet verwijderen.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean kon dit bestand niet verplaatsen, omdat Windows niet toeliet dat het zijn eigen eerdere kopie uit de back-upmap verwijderde.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean kon deze bestanden niet verplaatsen, omdat Windows niet toeliet dat het zijn eigen eerdere kopieën uit de back-upmap verwijderde.`,
  'Completion.FollowUpNote': `Dit is een vervolgrapport op het eerste rapport van deze pc. Bij die eerste uitvoering moesten sommige bestanden ongemoeid worden gelaten, omdat Windows Installer mogelijk bezig was of werk had dat op een herstart wachtte. Dit rapport laat zien hoe de uitvoering van vandaag is gegaan, zodat ik kan zien of die bestanden deze keer konden worden opgeruimd.`,
  'Completion.ReportPanel.FollowUp': `Hoeveel bestanden je eerste uitvoering ongemoeid liet en waarom (alleen in een zeldzaam vervolgrapport)`,
  'Cli.FollowUpReportPrompt': `Een anoniem vervolgrapport op het eerste rapport van deze pc versturen? Bij die eerste uitvoering moesten sommige bestanden ongemoeid worden gelaten, omdat Windows Installer mogelijk bezig was of werk had dat op een herstart wachtte. Dit rapport laat zien hoe de uitvoering van vandaag is gegaan. Het is opgeslagen in {0}. Typ ? om te zien wat erin staat. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean kon het terugzetten van installatiebestanden die een eerder Verplaatsen of Verwijderen in zijn tijdelijke map in {InstallerFolder} had opzijgezet, niet afronden. Het probeert het bij elke scan opnieuw.`,
  'Status.WaitingForInstallerService': `Wachten tot Windows Installer stopt...`,
  'Status.InstallerService.StillRunning': `Windows Installer is nog actief op deze pc. Meestal stopt het binnen een paar minuten vanzelf, en dan gaat InstallerClean verder.`,
  'Status.InstallerService.SetupWindow': `Als Windows Update updates installeert, laat het dan afronden. Als er een installatievenster van een programma openstaat, rond de installatie dan af of sluit het venster.`,
  'Status.InstallerService.OrCancel': `Of annuleer en probeer het later opnieuw.`,
  'Status.WaitingSoFar': `Tot nu toe gewacht: {0}`,
  'Cli.WaitingForInstallerService': `Wachten tot Windows Installer stopt. Meestal stopt het binnen een paar minuten vanzelf, en dan gaat InstallerClean verder. Als Windows Update updates installeert, laat het dan afronden. Als er een installatievenster van een programma openstaat, rond de installatie dan af of sluit het venster. Of druk op Ctrl+C om te annuleren en probeer het later opnieuw.`,
  'Cli.WaitingForUnfinishedInstall': `Wachten op een installatie die niet is afgerond. Als er niets wordt geïnstalleerd, druk dan op Ctrl+C en herstart Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean sluit, werkt zichzelf bij, opent weer en scant opnieuw.`,
  'Error.DestinationLinkRefused': `{0} leidt via een koppeling naar {1}, en Windows laat InstallerClean dit soort koppelingen op dit moment niet gebruiken. Kies in plaats daarvan {1} als back-upmap.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} loopt via een koppeling, en Windows laat InstallerClean dit soort koppelingen op dit moment niet gebruiken. Sluit InstallerClean, open het opnieuw en kies de map nog een keer, of kies een map die niet achter een koppeling ligt.`,
  'Cli.DestinationLinkRefused': `Kan {0} niet als back-upmap gebruiken: de map leidt via een koppeling naar {1}, en Windows laat InstallerClean die koppeling op dit moment niet gebruiken. Gebruik in plaats daarvan {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Kan {0} niet als back-upmap gebruiken: de map loopt via een koppeling die Windows InstallerClean op dit moment niet laat gebruiken. Start InstallerClean opnieuw of gebruik een map die niet achter een koppeling ligt.`,
  'Status.SettingsNotRead': `InstallerClean kon zijn opgeslagen instellingen deze keer niet lezen, daarom worden je back-upmap en je andere keuzes niet getoond. Sluit InstallerClean en open het opnieuw om ze terug te krijgen.`,
  'Cli.CoverLostFailedDelete.Singular': `Gestopt zonder dat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Het hierboven vermelde bestand kon niet worden verwijderd. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout).`,
  'Cli.CoverLostFailedDelete.Plural': `Gestopt zonder dat er een bestand is verwijderd: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. De {0} hierboven vermelde bestanden konden niet worden verwijderd. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout).`,
  'Cli.CoverLostFailedMove.Singular': `Gestopt zonder dat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. Het hierboven vermelde bestand kon niet worden verplaatst. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout).`,
  'Cli.CoverLostFailedMove.Plural': `Gestopt zonder dat er een bestand is verplaatst: InstallerClean kon niet langer zeker zijn dat geen andere InstallerClean bezig was. De {0} hierboven vermelde bestanden konden niet worden verplaatst. Voer dezelfde opdracht opnieuw uit. Exit 1 (fout).`,
};

// PARSE CONTROL. About the READING and not about the content, and it exits 2,
// which is a code no ordinary run of this generator can produce: a generator is
// red by intent for the whole gap between a string landing in English and its
// translation round, so its verdict lines and its exit 0 are load-bearing in
// ci.yml and are deliberately untouched here. This says something different from
// "the translation is not done". It says the file could not be read.
//
// BOTH LEGS. raw === 0 catches a file that declares no entry at all, which the
// equality cannot see on its own because 0 === 0 holds. parsed !== raw catches
// entries the reader dropped, which one <comment> moved above its <value> does to
// any regex wanting <value> on the same whitespace run, and the Visual Studio resx
// editor writes that shape. Counted with <data\b so a tab after the tag name is
// not read as an empty file, and neither figure is written down, so a string added
// to the resx cannot make this go stale.
//
// WHY IT IS HERE WHEN THE SELF-CHECK BELOW ALREADY REDDENS. The self-check reaches
// the right verdict through what it happens to compare, not through knowing it
// read anything: with the neutral's attribute order changed, this generator wrote a
// 389-entry file and its own self-check parsed THREE entries out of it, said
// GENERATION HAS ISSUES, and was right for a reason with nothing to do with the
// truth. A tool reasoning over three entries of a 389-entry artefact should say so.
const parseControl = (where, xml, parsed) => {
  const raw = (xml.match(/<data\b/g) || []).length;
  if (raw !== 0 && parsed === raw) return;
  console.error(`PARSE CONTROL FAILED for ${where}: ${raw} '<data' occurrence(s), ${parsed} parsed.`);
  console.error('Refusing to report on a file this generator cannot show it read.');
  process.exit(2);
};

let text = readFileSync(BASE, 'utf8');
// The transform below reaches every entry through '<data name="', one space and no
// \s+, which is NOT the spelling the self-check's parse() uses further down. A
// control that exercises a pattern the reader does not use proves the file has
// structure and proves nothing about whether this reader can reach it, so the
// source is controlled in its own spelling before a single value is replaced.
parseControl(BASE, text,
  [...text.matchAll(/<data name="([^"]+)"[^>]*>\s*<value>/g)].length);

// Remove ONLY the machine-contract Cli.* <data> elements BY NAME (the
// Cli.EventLog* set bar Cli.EventLogUnavailable): each is matched non-greedy to
// its own </data>. The human-facing Cli keys are KEPT, and their value is
// replaced from the MAP like any other key. Same predicate as
// scripts/check-resx-parity.mjs. The section comments left orphaned by a removed
// machine key are left in place deliberately: removing them needs fragile
// anchors that name specific keys, the exact step that broke before. They are
// harmless XML comments. Do NOT reintroduce comment surgery to "tidy" them.
const isMachineCliKey = (k) =>
  k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
let cliMachineRemoved = 0;
text = text.replace(/[^\S\n]*<data name="(Cli\.[^"]*)"[\s\S]*?<\/data>\n?/g,
  (m, name) => { if (isMachineCliKey(name)) { cliMachineRemoved++; return ''; } return m; });

// Replace each key's inner <value> from MAP. The capture keeps the <data> tag,
// its attributes and the whitespace before <value>; any <comment> child and the
// </data> close sit outside the match. The closing quote anchors the name, so
// Status.MoveFailed never matches Status.MoveFailed.NoLog. A function replacement
// keeps $-sequences in a value from being read as backreferences.
const escRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const notApplied = [];
for (const [key, val] of Object.entries(MAP)) {
  const re = new RegExp('(<data name="' + escRe(key) + '"[^>]*>\\s*<value>)([\\s\\S]*?)(</value>)');
  let applied = false;
  text = text.replace(re, (m, p1, p2, p3) => { applied = true; return p1 + val + p3; });
  if (!applied) notApplied.push(key);
}

// Append the satellite-only override <data> elements before </root>. Values carry
// no XML-special characters (same as the MAP). Empty OVERRIDES means no block, so
// the output is byte-identical to a no-override language (e.g. Korean).
const overrideBlock = Object.entries(OVERRIDES)
  .map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`)
  .join('\n');
if (overrideBlock) text = text.replace('</root>', overrideBlock + '\n</root>');

// Normalise to LF with exactly one trailing newline.
text = text.replace(/\r\n/g, '\n');
if (!text.endsWith('\n')) text += '\n';

writeFileSync(OUT, text, 'utf8');

// ---------------- self-check the written file against the neutral ----------------
const placeholders = (s) => new Set([...s.matchAll(/\{(\d+)(?::[^}]*)?\}/g)].map((p) => p[1]));
const parse = (xml, where) => {
  const map = new Map();
  const re = /<data\s+name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g;
  let m;
  while ((m = re.exec(xml)) !== null) map.set(m[1], m[2]);
  parseControl(where, xml, map.size);
  return map;
};
const neutral = parse(readFileSync(BASE, 'utf8'), BASE);
// Derived, never pinned: the machine set grows whenever the command line
// gains an event-log string, and a literal here would fail every generator
// at once while asserting nothing about what was actually stripped.
const cliMachineExpected = [...neutral.keys()].filter(isMachineCliKey).length;
const written = readFileSync(OUT, 'utf8');
const output = parse(written, OUT);
// Required = everything a satellite must carry: the non-Cli keys plus the
// human-facing Cli keys. The machine Cli keys are the complement; they must be
// absent from the output (isMachineCliKey is defined up in the strip section).
const neutralRequired = [...neutral.keys()].filter((k) => !isMachineCliKey(k));

// Satellite-only overrides: present, and each sharing its base key's {N} set
// (base = the <Prefix>.Plural sibling if the neutral has one, else the flat key).
const overrideKeys = Object.keys(OVERRIDES);
const overrideMissing = overrideKeys.filter((k) => !output.has(k));
const overrideArityMismatch = overrideKeys.filter((k) => {
  if (!output.has(k)) return true;
  const base = k.replace(/\.(?:One|Few|Many)$/, '');
  const ref = neutral.has(`${base}.Plural`) ? `${base}.Plural` : base;
  if (!neutral.has(ref)) return true; // base must exist in the neutral
  const a = placeholders(neutral.get(ref)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});

const missingFromMap = neutralRequired.filter((k) => !(k in MAP));
const strayMapKeys = Object.keys(MAP).filter((k) => !neutral.has(k));
const machineLeaked = [...output.keys()].filter(isMachineCliKey);

// The one human-facing Cli.EventLog* key, asserted present rather than left to
// the counts: a predicate that stopped discriminating it takes it out of the
// output AND out of the required set, so every figure above still agrees. The
// MAP substitution notices today only through the order the two run in.
const humanCliStripped = !output.has('Cli.EventLogUnavailable');
const missingFromOutput = neutralRequired.filter((k) => !output.has(k));
const arityMismatch = neutralRequired.filter((k) => {
  if (!output.has(k)) return false; // already counted by missingFromOutput
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const crlf = (written.match(/\r/g) || []).length;

// Untranslated-phrase gate (KEY-based, HARD): a value still byte-identical to the
// English neutral is a miss, UNLESS its key is a universal keep or in ALSO_KEEP.
const alsoKeep = new Set(ALSO_KEEP);
const untranslated = neutralRequired.filter((k) =>
  output.has(k) && output.get(k) === neutral.get(k) && !KEEP_ENGLISH.has(k) && !alsoKeep.has(k));

// Breakdown computed, never pinned: the non-Cli and human-Cli totals both grow with
// every string the app gains, and a hardcoded pair goes stale silently while the
// checked figure beside it stays right.
const nonCliRequired = neutralRequired.filter((k) => !k.startsWith('Cli.')).length;
console.log('translatable <data> in output:', output.size,
  '(expect', neutralRequired.length + overrideKeys.length,
  '=', nonCliRequired, 'non-Cli +', neutralRequired.length - nonCliRequired, 'Cli +',
  overrideKeys.length, 'override)');
console.log('machine Cli <data> removed:', cliMachineRemoved, `(expect ${cliMachineExpected})`);
console.log('MAP entries:', Object.keys(MAP).length, '| override keys:', overrideKeys.length, '| CRLF:', crlf, '(expect 0)');

// ALSO_KEEP audit roster, so a lazy "force it green" dump is visible at a glance.
if (alsoKeep.size) {
  console.log('ALSO_KEEP (' + alsoKeep.size + '), kept identical to English:');
  for (const k of alsoKeep) {
    const v = output.get(k);
    const words = v == null ? 0 : v.replace(/\{\d+(?::[^}]*)?\}/g, ' ').trim().split(/\s+/).filter(Boolean).length;
    const suspicious = v != null && (words > 2 || v.length > 24);
    console.log('   ' + (suspicious ? '!! suspicious (longer than a word or two) ' : '') + k + ' = ' + JSON.stringify(v));
  }
}

if (notApplied.length) console.log('!! value not applied (regex miss):', notApplied);
if (missingFromMap.length) console.log('!! in neutral but missing from MAP:', missingFromMap);
if (strayMapKeys.length) console.log('!! in MAP but not in neutral:', strayMapKeys);
if (missingFromOutput.length) console.log('!! required key missing from output:', missingFromOutput);
if (arityMismatch.length) console.log('!! placeholder arity differs from neutral:', arityMismatch);
if (machineLeaked.length) console.log('!! machine Cli keys leaked into output:', machineLeaked);
if (humanCliStripped) console.log('!! Cli.EventLogUnavailable stripped: that key is human-facing and must stay');
if (overrideMissing.length) console.log('!! override key missing from output:', overrideMissing);
if (overrideArityMismatch.length) console.log('!! override arity differs from its base key:', overrideArityMismatch);
if (untranslated.length) {
  const show = untranslated.slice(0, 40).join(', ');
  console.log('!! still English (untranslated), ' + untranslated.length + ': ' + show +
    (untranslated.length > 40 ? ', ...and ' + (untranslated.length - 40) + ' more' : ''));
  if (untranslated.length > 50)
    console.log('   (that is most of the file: this is the untranslated template. Translate the MAP values, then a real miss is listed on its own.)');
}

const structuralOk = !notApplied.length && !missingFromMap.length && !strayMapKeys.length &&
  !missingFromOutput.length && !arityMismatch.length && !machineLeaked.length &&
  !humanCliStripped &&
  !overrideMissing.length && !overrideArityMismatch.length &&
  output.size === neutralRequired.length + overrideKeys.length && cliMachineRemoved === cliMachineExpected && crlf === 0;
const ok = structuralOk && !untranslated.length;
console.log(ok ? '\nGENERATION OK' : '\nGENERATION HAS ISSUES (see above)');
