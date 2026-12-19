#!/usr/bin/env node
// English-source TEMPLATE for the InstallerClean translation satellites.
// One template, copied per language. It works FROM THE ENGLISH SOURCE so every
// language is translated from the source, never from another translation, and so
// a phrase a translator forgets is caught by the script instead of slipping
// through.
//
// HOW IT WORKS
//   - Structural base: the English neutral `Strings.resx`. Of the `Cli.*`
//     <data> elements only the MACHINE-contract keys are removed BY NAME (the
//     `Cli.EventLog*` set bar `Cli.EventLogUnavailable`): those are Application-
//     channel event-log lines an RMM tool greps for fixed English phrases, forced
//     English at runtime, so a satellite must not carry them. The HUMAN-facing
//     `Cli.*` keys stay and ARE translated, alongside the non-`Cli.` keys. How
//     many that is, this file does not say: the set grows whenever the command
//     line gains an event-log line, and the self-check below derives the figure
//     from the neutral for exactly that reason. A number written here goes stale
//     silently while the checked one beside it stays right.
//   - The `MAP` is seeded with the ENGLISH values, every translatable key (the
//     non-`Cli.` set plus the human `Cli.` set). You replace each English value with its
//     translation. A value you leave
//     unchanged therefore stays ENGLISH, the obvious "not done yet" state, and
//     the self-check FAILS on it (see the untranslated gate below) unless its key
//     is a universal keep (KEEP_ENGLISH) or one your language deliberately keeps
//     (ALSO_KEEP). Nothing half-translated reaches GENERATION OK.
//   - Everything else is preserved byte-for-byte from the neutral: schema,
//     resheaders, the per-key <comment> children (English context, kept), `&#10;`
//     entities, literal newlines, and any leading/trailing spaces in a value.
//     Output is LF, UTF-8.
//
// FOR A NEW LANGUAGE
//   1. Copy this file to scripts/translations/gen-strings-<code>.mjs.
//   2. Set OUT (below) to src/InstallerClean.Core/Resources/Strings.<code>.resx.
//   3. Translate every MAP value into your language. Leave the first four
//      KEEP_ENGLISH values as they are and empty the rest of that list: the seven
//      unit suffixes it carries are a starting point, not a keep, and each one
//      belongs in MAP if your language abbreviates a size or a duration its own way
//      and in ALSO_KEEP if it abbreviates as English does. If your language
//      deliberately keeps any other English word identical (e.g. some languages keep
//      "Patch"), add that KEY to ALSO_KEEP too.
//   4. Run from the repo root: node scripts/translations/gen-strings-<code>.mjs
//      Chase it to GENERATION OK.
//
// MAP escaping (template literals): \\ is one backslash, \n is a real newline (the
// multi-line values), {0}/{1} are .NET placeholders left verbatim, and &#10; is
// written literally where the neutral uses the XML entity. The backslashes are the
// EXAMPLE paths a couple of values show the user (`D:\\Backup`, `\\\\server\\backup`),
// which a language may localise; the app's own installer folder is never spelled out
// in a value. {InstallerFolder} carries it, a token the app substitutes at runtime and
// never a word: it may move within a sentence, but a language that renders it ships a
// wrong path, which is what scripts/check-cross-key-rules.mjs fails on.
//
// TEMPLATE MODE (this file, OUT left at its default): the MAP is the English source
// rather than a translation, so the untranslated gate would fire on every line and
// mean nothing. The self-check inverts instead: every value must still BE the
// neutral's, and one that is not is a neutral edit this file never took, which the
// next language would then be translated from. A copy that points OUT at a satellite
// is a normal generator again, gate and all. CI runs every generator on every push
// and reads this file's verdict line, so a neutral edit that never reached the MAP is
// caught there as well as by whoever regenerates the satellites.
import { readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
// A new language MUST point OUT at its own file, e.g. `${dir}/Strings.de.resx`.
// The temp-directory default means running this template UNCHANGED can never
// overwrite a shipped resx (it writes a throwaway), and it is also what selects
// template mode in the self-check, so a copy that forgets step 2 fails on its first
// real translation instead of quietly writing somewhere harmless.
// tmpdir() rather than a literal /tmp, because this is run on Windows as well as on
// Linux: Git Bash resolves a bare /tmp against the drive it is started from, giving a
// D:\tmp that exists on no CI runner, and the write then threw before the verdict
// line, taking down the gate that reads it and everything that gate stands in front of.
const TEMPLATE_OUT = join(tmpdir(), 'Strings.template-output.resx');
const OUT = TEMPLATE_OUT;
const IS_TEMPLATE = OUT === TEMPLATE_OUT;

// The English starting point for the two keeps, and it is NOT what a finished
// language looks like: THIS LIST IS THE ONE PLACE THE TEMPLATE DIFFERS FROM THE
// LANGUAGES' GENERATORS, and it differs on purpose. Only the first four are universal,
// the brand names and the pure-placeholder announcement string, whose value is the
// same in every language and whose still-English value is NOT a miss. Explicit by
// KEY on purpose: a future brand key then defaults to "flag until someone adds it
// here", never silently passes.
//
// The seven unit suffixes below are HERE and nowhere else, because this file cannot
// hold per-language state: ALSO_KEEP has to stay empty in template mode or the
// self-check fails, and the untranslated gate does not run here, so the list is
// documentation rather than a gate. In a real language they are not universal and
// they are not in KEEP_ENGLISH at all. Decide, do not copy: French writes To/Go/Mo/Ko/o
// and Russian and Ukrainian write ТБ/ГБ/МБ/КБ/Б and мс/с, so all three translate them in
// MAP, while the twelve that abbreviate as English does list them in ALSO_KEEP.
// Windows Installer's own localised message tables are the authority worth reading
// before deciding, and CLDR is the second. Display.ListSeparator is the same shape.
const KEEP_ENGLISH = new Set([
  'Window.Main.Title',                 // InstallerClean
  'Startup.AlreadyRunningTitle',       // InstallerClean
  'Startup.UnhandledTitle',            // InstallerClean
  'Automation.ScanResultAnnouncement', // {0} ({1})
  // Below this line: decide per language, and move each key to MAP or ALSO_KEEP.
  'Display.Size.TB',                   // {0} TB
  'Display.Size.GB',                   // {0} GB
  'Display.Size.MB',                   // {0} MB
  'Display.Size.KB',                   // {0} KB
  'Display.Size.B',                    // {0} B
  'Display.Elapsed.Ms',                // {0:F0}ms
  'Display.Elapsed.S',                 // {0:F1}s
]);

// Per-language keeps: keys whose value YOUR language deliberately keeps identical
// to English (e.g. ['Plural.Patch.Singular'] if your language keeps "patch").
// Empty in the template. Keep it minimal: legitimate keeps are single short
// tokens, never a phrase. The self-check prints this roster so it stays honest.
const ALSO_KEEP = [];

// Satellite-only CLDR plural overrides: keys that do NOT exist in the neutral,
// appended verbatim before </root> and read by name at runtime
// (DisplayHelpers.Pluralise's One/Few/Many branches; an absent one falls back to
// the base). EMPTY in the template. A language whose grammar needs a count form
// the neutral's one/other pair cannot express adds them here BY NAME, value in
// YOUR language (there is no English baseline to translate from). Each value's
// {N} set MUST match its base key's set (base = the <Prefix>.Plural sibling if the
// neutral has one, else the flat key itself), the precondition check-resx-parity.mjs
// also enforces. Example (Spanish):
//   'Cli.DeletedFiles.One': `Se eliminó definitivamente {0} {1} innecesario.`,
const OVERRIDES = {};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `About`,
  'Window.Registered.Title': `Files left alone`,
  'Window.Orphaned.Title': `Unneeded files that are safe to delete`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `PATCHES`,
  'Section.Registered.Details': `PRODUCT DETAILS`,
  'Section.Backup.Folder': `BACKUP FOLDER`,
  'Section.SayThanks': `SAY THANKS`,

  // Field labels (used in detail panels)
  'Field.Reason': `Reason`,
  'Field.Author': `Author`,
  'Field.Application': `Application`,
  'Field.Title': `Title`,
  'Field.Subject': `Subject`,
  'Field.Keywords': `Keywords`,
  'Field.SigningCertificate': `Signing certificate`,
  'Field.FileSize': `File size`,
  'Field.Comment': `Comment`,
  'Field.ProductName': `Product name`,
  'Field.File': `File`,
  'Field.Size': `Size`,
  'Field.Patches': `Patches`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(unknown)`,
  'Field.PatchesOnly': `(patches only)`,
  'Field.NoNamedProduct': `(no program)`,
  'Field.Missing': `missing`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_About`,
  'Action.Copy': `Copy`,
  'Action.Cut': `Cut`,
  'Action.Paste': `Paste`,
  'Action.SelectAll': `Select all`,
  'Action.Browse': `_Browse...`,
  'Action.Cancel': `_Cancel`,
  'Action.CheckForUpdates': `Check for _updates`,
  'Action.Close': `_Close`,
  'Action.DeletePermanently': `_Delete permanently`,
  'Action.Done': `_Done`,
  'Action.Details': `Details`,
  'Action.LeaveATip': `_Leave a tip`,
  'Action.Donate': `_Leave a tip`,
  'Action.LeaveStarOnGitHub': `Leave a _star on GitHub`,
  'Action.Licence': `Apache 2.0 licence`,
  'Action.Move': `_Move`,
  'Action.BackupFolderPlaceholder': `Path to folder if you move rather than delete.`,
  'Action.Rescan': `_Re-scan`,
  'About.Link.Guide': `Guide and FAQ`,
  'About.Link.ReportProblem': `Report a problem`,
  'About.AutoUpdateCheck': `Check for updates automatically`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Leave a tip`,
  'Automation.Donate': `Leave a tip`,
  'Automation.CancelOperation': `Cancel operation`,
  'Automation.CancelScan': `Cancel scan`,
  'Automation.CancelStartupScan': `Cancel startup scan`,
  'Automation.Close': `Close`,
  'Automation.CloseWindow': `Close window`,
  'Automation.CloseResult': `Close result and return to main window`,
  'Automation.LeaveStarOnGitHub.About': `Leave a star on github`,
  'Automation.Minimise': `Minimise`,
  'Automation.ConfirmDelete': `Delete permanently removes the unneeded files. Cancel closes without deleting.`,
  'Automation.ConfirmMove': `Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are.`,
  'Automation.SayThanks': `Say thanks`,
  'Automation.CheckForUpdates': `Check for updates`,
  'Automation.CheckForUpdates.HelpText': `Checks github's releases page for a newer version.`,
  'Automation.About.Guide.HelpText': `Opens the readme on github in your browser.`,
  'Automation.About.ReportProblem.HelpText': `Opens the issue tracker on github.com in your browser.`,
  'Automation.AutoUpdateCheck.HelpText': `If ticked, InstallerClean checks github for a newer version when you run it.`,
  'Automation.Licence.HelpText': `Opens the licence file on github.com in your browser.`,
  'Automation.Section.BackupFolder': `Backup folder`,
  'Automation.Section.Patches': `Patches`,
  'Automation.Section.ProductDetails': `Product details`,
  'Automation.BackupFolder': `Backup folder`,
  'Automation.OperationProgress': `Operation progress`,
  'Automation.RescanInstaller': `Scan {InstallerFolder} again`,
  'Automation.ScanningProgress': `Scanning progress`,
  'Automation.StartupScanProgress': `Startup scan progress`,
  'Automation.ViewOrphanedFiles': `Details, unneeded files`,
  'Automation.ViewOrphanedFiles.HelpText': `Available for cleanup.`,
  'Automation.ViewRegisteredFiles': `Details, files left alone`,
  'Automation.ViewRegisteredFiles.HelpText': `Read-only inventory.`,
  'Automation.SortStatus.Ascending': `Sorted by {0}, ascending`,
  'Automation.SortStatus.Descending': `Sorted by {0}, descending`,
  'Automation.Scroll.ScanResults': `Scan results`,
  'Automation.Scroll.ResultDetails': `Result details`,
  'Automation.Scroll.FileDetails': `File details`,
  'Automation.Scroll.ProductDetails': `Product details`,
  'Automation.Scroll.DialogBody': `Dialog text`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Files that could not be processed`,
  'Automation.RegisteredMissingSeeAlso': `Explains this folder, and how to recover a file, in the README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Any tip is much appreciated`,
  'Tooltip.CancellingPending': `Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call.`,
  'Tooltip.Close': `Close`,
  'Tooltip.LeaveStarOnGitHub.About': `A star helps other people find it`,
  'Tooltip.Minimise': `Minimise`,
  'Tooltip.Move': `Move the unneeded files to the backup folder`,
  'Tooltip.MoveNeedsDestination': `Move the unneeded files to a backup folder. You'll choose it next.`,
  'Tooltip.Delete': `Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well.`,
  'Tooltip.SigningCertificate': `Subject name from the embedded Authenticode certificate. Not chain-verified.`,

  // Body copy
  'Body.MainExplanation.Lead': `Any unneeded files below are safe to delete.`,
  'Body.MainExplanation.Why': `They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}).`,
  'Body.MainExplanation.Action': `Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now.`,
  'Body.NotScanned.Lead': `Nothing scanned yet.`,
  'Body.NotScanned.Why': `Press Re-scan to look through {InstallerFolder} for installer files that no program still needs.`,
  'Body.PendingReboot.Lead': `These files can't be cleaned up right now.`,
  'Body.PendingReboot.MsiExecuteMutex': `Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean.`,
  'Body.PendingReboot.InstallerInProgress': `An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Body.PendingReboot.Other': `Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back.`,
  'Body.NoFileSelected': `Select a file to view details.`,
  'Body.NoProductSelected': `Select a product to view details.`,
  'Body.NoMetadata': `No metadata available.`,
  'Body.RegisteredMissingFromDisk': `This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.\n\nTo put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `The README [explains this folder], and how to recover a file, in Microsoft's own words.`,
  'Body.NoPatches': `(none)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Orphaned`,
  'Reason.Superseded': `Superseded`,
  'Reason.Obsoleted': `Obsoleted`,

  // Status / progress text
  'Status.Scanning': `Scanning...`,
  'Status.Cancelling': `Cancelling...`,
  'Status.StartingScan': `Starting scan...`,
  'Status.QueryingApi': `Asking Windows about installed software...`,
  'Status.ScanningCache': `Scanning installer cache folder...`,
  'Status.CheckingRegistry': `Checking registry for additional packages...`,

  // 0 = registered package count, 1 = pluralised "package"/"packages"
  'Status.RegisteredPackagesFound': `Matching files against installed programs...`,
  'Status.CheckingRemaining': `Checking remaining files...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Scan complete ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Found {0} {1} you can safely delete.`,
  'Status.PreparingDestination': `Preparing destination folder...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Moving unneeded files...`,
  'Status.Deleting': `Deleting unneeded files...`,
  'Status.MoveCancelled.Partial': `Move cancelled. {0} of {1} {2} processed.`,
  'Status.DeleteCancelled.Partial': `Delete cancelled. {0} of {1} {2} processed.`,
  'Status.MoveFailed': `{0}. Details are in {1}.`,
  'Status.MoveFailed.NoLog': `{0}. The crash log could not be written.`,
  'Status.DeleteFailed': `{0}. Details are in {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. The crash log could not be written.`,
  'Status.ScanAccessDenied': `Access denied. Windows refused the scan.`,
  'Status.ScanStopped': `Scan stopped.`,
  'Status.ScanCancelled': `Scan cancelled.`,
  'Status.Ready': `Ready`,
  'Status.ScanFailedDetails': `Scan failed ({0}). Details in {1}.`,
  'Status.ScanFailedDetails.NoLog': `Scan failed ({0}). The crash log could not be written.`,

  // Completion screen
  'Completion.AllClean': `All clean`,
  'Completion.NothingToCleanUp': `Nothing to clean up in {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Scanned {0} {1} in {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `{0} freed`,
  'Completion.Moved': `{0} moved`,

  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Nothing was moved`,
  'Completion.NothingDeleted': `Nothing was deleted`,
  'Completion.FailedCount.Singular': `{0} file could not be moved.`,
  'Completion.FailedCount.Plural': `{0} files could not be moved.`,
  'Completion.FailedCountDelete.Singular': `{0} file could not be deleted.`,
  'Completion.FailedCountDelete.Plural': `{0} files could not be deleted.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `{0} {1} moved to: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} moved to: {2}`,
  'Completion.HeldBack.Singular': `{0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it.`,
  'Completion.HeldBack.Plural': `{0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it.`,

  // 0 = deleted count, 1 = pluralised noun
  'Completion.MoveCancelledSummary': `Moved {0} of {1} {2} to {3} before you cancelled.`,
  'Completion.PermanentDeleteCancelledSummary': `Permanently deleted {0} of {1} {2} before you cancelled.`,

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} permanently deleted`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} permanently deleted`,
  'Completion.DonateAsk': `Any tip is much appreciated`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} file left alone`,
  'Summary.RegisteredStillUsed.Plural': `{0} files left alone`,
  'Summary.OrphanedToCleanUp.Singular': `{0} unneeded file to clean up`,
  'Summary.OrphanedToCleanUp.Plural': `{0} unneeded files to clean up`,
  'Summary.MissingFromDisk.Singular': `Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do.`,
  'Summary.MissingFromDisk.Plural': `Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do.`,
  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0} of {1} {2}`,

  // Orphaned-window footer: unneeded files split into the three removable causes
  // (true orphans, superseded patches, obsoleted patches). 0 = orphaned count,
  // 1 = superseded count, 2 = obsoleted count, 3 = size display. No trailing
  // noun, so it agrees at any count.
  'Summary.OrphanedWindow': `{0} unneeded {1} ({2})`,

  // Registered-window footer, split singular/plural so the noun and verb agree at
  // one file ("file ... is" vs "files ... are"). 0 = count, 1 = size display.
  'Summary.RegisteredWindow.Singular': `{0} file left alone ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} files left alone ({1})`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} missing`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} missing`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Move {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Delete {0} {1} ({2})?`,
  'Confirm.MoveSameDrive': `That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away.`,

  // Error messages
  'Error.AdminRequiredTitle': `Access denied`,
  'Error.AdminRequiredBody': `Windows refused InstallerClean access, so it stopped. Nothing has been removed.\n\nInstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try.`,
  'Error.StoppedTitle': `InstallerClean stopped`,
  'Error.ScanFailedTitle': `Scan failed`,
  'Error.InstallerDbEmpty': `Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped.`,
  'Error.MsiAccessDenied': `Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped.`,
  'Error.MsiNonSuccess': `Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped.`,
  'Error.ScanCorrelationFailed': `InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean.`,
  'Error.ScanRecordsUnreadable': `InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped.`,
  'Error.InvalidDestinationTitle': `Invalid destination`,
  'Error.MoveStoppedTitle': `Move stopped`,
  'Error.DestinationWriteFailedTitle': `Couldn't use that backup folder`,
  'Error.MoveFailedTitle': `Move failed`,
  'Error.DeleteFailedTitle': `Delete failed`,
  'Error.SettingNotSavedTitle': `Setting not saved`,
  'Error.SettingNotSavedBody': `The change could not be saved. InstallerClean will go back to the previous setting next time it starts.`,
  'Error.LanguageNotChangedBody': `The language wasn't changed, because InstallerClean couldn't save the setting.`,
  'Error.DestinationInsideInstaller': `The destination cannot be inside the Windows Installer folder.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Not enough space`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `There isn't room at {0}\n\nRequired: {1}\nAvailable: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `You don't have permission to write to {0}.\nTry a folder in your user profile or on a drive you own.`,
  'Error.PathTooLong': `The path {0} is too long for Windows. Pick a shorter path.`,
  'Error.DestinationMissing': `The folder {0} does not exist and could not be created. Check the drive letter or network path.`,
  'Error.IOWriteDestination': `Windows cannot write to {0}.\nDetails in {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows cannot write to {0}. The crash log could not be written.`,
  'Error.WriteDestination': `Cannot write to {0}.\nDetails in {1}.`,
  'Error.WriteDestination.NoLog': `Cannot write to {0}. The crash log could not be written.`,
  'Error.MissingSourceFile': `File no longer exists.`,
  'Error.SourceIsReparsePoint.Singular': `This file is stored in a special way that InstallerClean does not touch, so it was left alone.`,
  'Error.CandidateOutsideCache.Singular': `This file is not directly inside the Windows Installer folder, so it was left alone.`,

  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows refused InstallerClean access, so this file was left in place.`,
  'Error.AccessDenied.Plural': `Windows refused InstallerClean access, so these files were left in place.`,
  'Error.FileInUse.Singular': `Another program is using this file, so it was left in place. Try again later.`,
  'Error.FileInUse.Plural': `Another program is using these files, so they were left in place. Try again later.`,
  'Error.IOFailure.Singular': `Reading or writing this file failed, so it was left in place.`,
  'Error.IOFailure.Plural': `Reading or writing these files failed, so they were left in place.`,
  'Error.UnknownError.Singular': `Something unexpected went wrong with this file, so it was left in place.`,
  'Error.UnknownError.Plural': `Something unexpected went wrong with these files, so they were left in place.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Refusing to move files into the Windows Installer folder (destination: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\\Backup, or \\\\server\\backup). InstallerClean can't use this one: {0}`,
  'BrowserLaunch.FailedTitle': `Couldn't open your browser`,
  'UpdateCheck.Title': `Check for updates`,
  'UpdateCheck.Status.Checking': `Checking...`,
  'UpdateCheck.Status.UpToDate': `Up to date.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Couldn't reach GitHub. Check your internet connection and try again.`,
  'UpdateCheck.Failed.ServerError': `The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser.`,
  'UpdateCheck.Failed.ResponseParseError': `The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser.`,
  'UpdateCheck.Failed.Timeout': `The check timed out. Your connection to GitHub may be slow; try again.`,
  'UpdateCheck.Failed.Unknown': `The check failed for an unknown reason. Details are in {0} if you need to report it.`,
  'UpdateCheck.Failed.Unknown.NoLog': `The check failed for an unknown reason. The crash log could not be written.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `The link is on your clipboard, so you can paste it in yourself:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean couldn't copy the link to your clipboard either, so here it is:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again.`,

  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Cannot write to {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `A file called '{0}' is already in the backup folder.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `It's already running.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `An unexpected error occurred and InstallerClean needs to close.\n\n{0}\n\nDetails written to:\n{1}`,
  'Startup.UnhandledBody.NoLog': `An unexpected error occurred and InstallerClean needs to close.\n\n{0}\n\nThe crash log could not be written.`,
  'Startup.ErrorTitle': `Startup error`,
  'Startup.PlantedConfigRefusal': `InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.\n\n{1}`,
  'Startup.FailedToStart': `Failed to start ({0}). Details written to:\n{1}`,
  'Startup.FailedToStart.NoLog': `Failed to start ({0}). The crash log could not be written.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Choose destination folder for moved files`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Version {0}`,
  'Plural.File.Singular': `file`,
  'Plural.File.Plural': `files`,
  'Plural.Error.Singular': `error`,
  'Plural.Error.Plural': `errors`,
  'Plural.Package.Singular': `package`,
  'Plural.Package.Plural': `packages`,
  'Plural.Product.Singular': `product`,
  'Plural.Product.Plural': `products`,
  'Plural.Patch.Singular': `patch`,
  'Plural.Patch.Plural': `patches`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ElapsedLong.LessThanASecond': `less than a second`,
  'Display.ElapsedLong.Seconds': `{0:F1} seconds`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys. The
  // machine-contract Cli.EventLog* keys (bar Cli.EventLogUnavailable) are NOT
  // here and are stripped from the output; they stay English at runtime. In the
  // help lines translate the DESCRIPTION only: keep the command tokens, flags,
  // the {InstallerFolder} token and the exit-code numbers verbatim, keep the
  // leading spaces (the screen is column-aligned for a monospace terminal), and
  // translate the PATH metavariable (it names the argument, as es/pt-BR/it did).
  'Cli.UnknownArgument': `Error: unknown argument '{0}'`,
  'Cli.TooManyArguments': `Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\\My Backup"`,
  'Cli.Cancelling': `Cancelling...`,
  'Cli.Cancelled': `Cancelled.`,
  'Cli.GenericError': `Error: unexpected failure ({0}). Details written to {1}.`,
  'Cli.GenericError.NoLog': `Error: unexpected failure ({0}). The crash log could not be written.`,
  'Cli.ScanningInstaller': `Scanning {InstallerFolder}...`,
  'Cli.FoundOrphans': `Found {0} unneeded {1} to clean up ({2}).`,
  'Cli.FoundNoOrphans': `No unneeded files identified.`,
  'Cli.DeletingFiles': `Deleting {0} unneeded {1}...`,
  'Cli.DeletedFiles': `Permanently deleted {0} unneeded {1}.`,
  'Cli.NoMoveDestination': `Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.)`,
  'Cli.MoveDestinationInsideInstaller': `Error: destination cannot be inside the Windows Installer folder.`,
  'Cli.MoveDestinationRelative': `Error: destination must be a fully qualified path. Got: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again.`,
  'Cli.MovingFiles': `Moving {0} unneeded {1} to {2}...`,
  'Cli.MovedFiles': `Moved {0} unneeded {1}.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again.`,
  'Cli.MutexBlocked': `Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later.`,
  'Cli.EventLogUnavailable': `Note: Event Log writing failed. Check Application log permissions or Group Policy.`,
  'CrashLog.PrivacyHeader': `# crash.log captures unhandled exceptions from InstallerClean.\n# Under elevation the framework's exception messages can include\n# file paths from the running session (including other users'\n# profiles enumerated by Windows Installer queries). Network-\n# failure messages from the update check or result-log POST can\n# include the destination URL and the resolved IP / proxy address.\n# Entries about unreadable Windows Installer records can include a\n# Windows account SID (S-1-5-21-...) and the product codes of\n# installed software.\n# Redact all three classes of detail before attaching this file to\n# a public bug report.\n`,
  'Cli.Help.Header': `InstallerClean - clean up {InstallerFolder}`,
  'Cli.Help.Summary': `Removes cached .msi and .msp files that no installed program still needs.`,
  'Cli.Help.Elevation': `Needs an elevated (administrator) prompt and won't scan without one.`,
  'Cli.Help.Usage': `Usage:`,
  'Cli.Help.Help': `  installerclean-cli --help     Show this help (also accepts /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  Print the version (also accepts -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Scan only - list unneeded files`,
  'Cli.Help.Delete': `  installerclean-cli /d         Delete unneeded files permanently`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Move to the saved backup folder`,
  'Cli.Help.MovePath': `  installerclean-cli /m PATH    Move to specified path`,
  'Cli.Help.NoteLine1': `installerclean-cli blocks the prompt until it finishes, so a script or&#10;scheduled task can wait on it.`,
  'Cli.Help.MoveScheduledNote': `That folder is saved per-user; scheduled or SYSTEM runs need /m PATH.`,
  'Cli.Help.ExitCodesHeader': `Exit codes:`,
  'Cli.Help.ExitCodeOk': `  0   success: the run did what it was asked`,
  'Cli.Help.ExitCodeError': `  1   nothing processed: the run failed or was refused`,
  'Cli.Help.ExitCodePartial': `  2   partial: some processed, some not (a failure or a Ctrl+C part way)`,
  'Cli.Help.ExitCodeTransient': `  75  transient: a temporary condition blocked the run (see the message)`,
  'Cli.Help.ExitCodeCancelled': `  130 cancelled (Ctrl+C)`,
  'Tooltip.ChangeLanguage': `Change language. The program will restart.`,
  'Automation.ChangeLanguage': `Change language`,
  'Automation.ChangeLanguage.HelpText': `The program will restart.`,
  'Tooltip.MoveSameDrive': `Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder.`,
  'Confirm.DeletePermanently.Singular': `This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead.`,
  'Confirm.DeletePermanently.Plural': `These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead.`,
  'Cli.TooManyArgumentsNoPath': `Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run.`,
  'Cli.MissingFromDisk.Singular': `Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it.`,
  'Cli.MissingFromDisk.Plural': `Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it.`,
  'Cli.MoveNotEnoughSpace': `Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved.`,
  'Cli.PendingRebootBlocked.Other': `Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared.`,
  'Cli.ScanSignal.Busy': `Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished.`,
  'Cli.ScanSignal.Suspended': `An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish.`,
  'Cli.ScanSignal.RenameInCache': `Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.RenameUnresolved': `Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.AccessRefused': `Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again.`,
  'Cli.ScanSignal.Other': `Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished.`,
  'Cli.ScanSignal.ClockSetBack': `This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again.`,
  'Cli.InstallerLockAccessRefused': `Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted.`,
  'Cli.MoveInstallerLockAccessRefused': `Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved.`,
  // The values are the neutral's own, as every value here must be.
  'Display.ListSeparator': `, `,
  'Display.SentenceSeparator': `. `,
  'Completion.NothingOffered': `No files can be deleted`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} other program`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} other programs`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} file with no program named in the records`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} files with no program named in the records`,

  'Body.PendingReboot.PendingRenameUnresolved': `Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Error.ScanStoppedDetails': `This is also recorded in {0}.`,
  'Completion.MoveCancelledRestoreHint': `It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was.`,
  'Completion.MoveRestoreHint': `Delete that folder when you're satisfied all is well.`,
  'Completion.MoveRestoreHintSameDrive': `Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do.`,
  'Confirm.MoveDestination.Singular': `This file will be moved to:`,
  'Confirm.MoveDestination.Plural': `These files will be moved to:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again.`,
  'Cli.MoveRestoreHint': `Check that your programs still update and uninstall as normal, then delete {0}.`,
  'Cli.MoveCancelledRestoreHint': `It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean.`,
  'Startup.AdminRightsNeededTitle': `Administrator rights needed`,
  'Startup.AdminRightsNeededBody': `InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.\n\nRun InstallerClean again as administrator.`,
  'Cli.AdminRightsNeeded': `InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt.`,
  'Error.ScanInstallerFolderNotFound': `Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped.`,
  'Error.ScanInstallerFolderListFailed': `Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped.`,
  'Body.RescanNotFinished.Lead': `Nothing to show until the next scan.`,
  'Body.RescanNotFinished.Why': `The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again.`,
  'Body.RescanNotFinished.Recorded': `What stopped it is recorded in {0}.`,
  'Status.MatchingCount': `{0} of {1}`,
  'Status.WaitingForDrive': `Waiting for drive {0} to respond...`,
  'Status.WaitingForPath': `Waiting for {0} to respond...`,
  'Action.StopWaiting': `Carry on _without it`,
  'Automation.StopWaitingForDrive': `Carry on without it, drive {0}`,
  'Automation.StopWaitingForPath': `Carry on without it, {0}`,
  'Status.StopWaitingLeavesAlone': `Any file InstallerClean can't check without it will be left alone.`,
  'Automation.WaitingLineWithStopKey': `{0} Press Alt+{1} to carry on without it. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally.`,
  'Summary.SourceGivenUp.Path': `InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally.`,
  'Summary.SourcesGivenUp': `InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally.`,
  'Summary.ScanSignal.Busy': `Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished.`,
  'Summary.ScanSignal.Suspended': `An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish.`,
  'Summary.ScanSignal.RenameInCache': `Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.RenameUnresolved': `Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.AccessRefused': `Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it.`,
  'Summary.ScanSignal.Other': `Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished.`,
  'Summary.ScanSignal.ClockSetBack': `This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan.`,
  'Display.DriveName': `drive {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again.`,
  'Cli.SourceGivenUp.Path': `InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again.`,
  'Cli.SourcesGivenUp': `InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again.`,
  'Action.CloseWithoutDonating': `_Close without tipping`,
  'Tooltip.Donate': `I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated.`,
  'Action.DonateSmall': `Leave a tip`,
  'Automation.DonateSmall': `Leave a tip`,
  'Cli.DonateAsk': `InstallerClean is free. If it helped, a tip is much appreciated: {0}`,
  'Completion.SendReport': `Send _anonymous report`,
  'Completion.ReportPanel.Intro': `The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs:`,
  'Completion.ReportPanel.Freed': `How much space was freed, and how many files were moved or deleted`,
  'Completion.ReportPanel.Durations': `How long the scan took, and how long a Move or Delete took and whether it finished`,
  'Completion.ReportPanel.LeftAlone': `How many files were left alone, and why`,
  'Completion.ReportPanel.Windows': `Which Windows you have and the language it's set to, and which version of InstallerClean you ran`,
  'Completion.ReportPanel.Errors': `Anything that went wrong`,
  'Completion.ReportPanel.ReportId': `A random code made for this report, so that it's only counted once if it's sent more than once`,
  'Completion.ReportPanel.Closing': `Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address.`,
  'Automation.ReportInfo': `What the report holds`,
  'Automation.Scroll.ReportContents': `What the report holds`,
  'Completion.ReportPanel.SeeReport': `See exactly what's sent`,
  'Window.Report.Title': `The anonymous report`,
  'Window.Report.Unreadable': `InstallerClean couldn't read the report.`,
  'Automation.Scroll.Waiting': `Waiting for a drive or share`,
  'Completion.RecentChange.Singular': `One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished.`,
  'UpdateNotice.Available': `InstallerClean {0} is available. You have {1}.`,
  'UpdateNotice.Download': `Download it from GitHub`,
  'Automation.UpdateNotice.Download': `Download it from github`,
  'UpdateNotice.Recommended': `It's strongly recommended to use the latest version.`,
  'UpdateNotice.UpdateNow': `Update now`,
  'UpdateNotice.Downloading': `Downloading InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `The update couldn't be downloaded.`,
  'UpdateNotice.InstallFailed': `The update couldn't be installed.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Continue without updating`,
  'Cli.UpdatePrompt': `Update now? It's strongly recommended to use the latest version. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `Y`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards.`,
  'Cli.UpdateListsOnlyAfterMove': `The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards.`,
  'Cli.UpdateRunningInstead': `Running {0} with InstallerClean {1} instead.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Before it scans, it checks for a newer version of InstallerClean, unless&#10;"Check for updates automatically" is turned off for the account it runs&#10;as. Where its window is on screen and nothing is piped into or out of it,&#10;it asks before updating, and updates if nobody answers within a minute.&#10;Anywhere else, such as a scheduled task set to run whether or not anyone&#10;is logged on, it updates without asking.&#10;Add /noupdate to skip the check.`,
  'UpdateNotice.Scoop': `This copy was installed by Scoop. To update it, close InstallerClean and run:`,
  'UpdateNotice.ScoopGlobal': `This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run:`,
  'UpdateNotice.CommandCopied': `Copied`,
  'UpdateNotice.CopyFailed': `Couldn't copy it. Select the command and copy it yourself.`,
  'Automation.UpdateNotice.CopyCommand': `Copy the command`,
  'Automation.UpdateNotice.ScoopCommand': `Scoop's update command`,
  'Cli.UpdateInUse': `InstallerClean is in use, so it can't update itself now.`,
  'Error.FolderWillNotGiveFilesBack': `You can save files in {0} but not open them again, so InstallerClean won't move files there.`,
  'UpdateNotice.NeedsNetFramework48': `It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} can't be installed automatically.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean can't tell whether its setup installed it, so it can't update itself.`,
  'UpdateNotice.DownloadNetFramework48': `Download .NET Framework 4.8 from Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Download .NET Framework 4.8 from Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update.`,
  'Cli.ReportPrompt': `Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `the chart at {0}`,
  'Cli.ReportIntro': `The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs:`,
  'Cli.ReportInFull': `The full report is printed below.`,
  'Cli.ReportSent': `Report sent. Thank you.`,
  'Cli.ReportNotSent': `Report not sent.`,
  'Cli.ReportCouldNotBeSent': `The report could not be sent. It is kept in {0}.`,
  'Cli.ReportWaiting': `Sending a report left waiting by an earlier run.`,
  'Cli.UpdateRunningNewer': `Running {0} with InstallerClean {1}. It takes this copy's place once the run ends.`,
  'Cli.UpdateNotRun': `The newer version couldn't be run.`,
  'UpdateNotice.CheckingDownload': `Checking the download...`,
  'Cli.MutexLostDelete': `Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial).`,
  'Cli.MutexLostMove': `Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial).`,
  'Cli.CoverLostNoWorkDelete': `Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient).`,
  'Cli.CoverLostNoWorkMove': `Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient).`,
  'Cli.UpdateNoAnswer': `No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer.`,
  'Cli.ReportNoAnswer': `No answer after a minute.`,
  'Startup.NeedsNetFramework48': `InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again.`,
  'Cli.NeedsNetFramework48': `InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again.`,
  'Window.Notices.Title': `Third-party notices`,
  'About.Link.Notices': `Third-party notices`,
  'Automation.About.Notices.HelpText': `Shows the licences of the fonts, icons and code InstallerClean includes.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Print the third-party notices`,
  'Startup.NeedsWindows10Version1607': `InstallerClean needs Windows 10 version 1607 or later, or Windows 11.`,
  'Error.NothingRemoved': `Nothing has been removed.`,
  'Error.NothingOfferedNothingRemoved': `No file has been listed as safe to delete and nothing has been removed.`,
  'Cli.ReportCancelledWhileSending': `Cancelled while sending the report. It may have arrived anyway.`,
  'UpdateNotice.WhatsNew': `What's\u00a0new`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Opens InstallerClean's releases on github in your browser, newest first.`,
  'About.Link.WhatsNew': `What's new in this version`,
  'Automation.About.WhatsNew.HelpText': `Opens this version's release page on github in your browser.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes.`,
  'Error.FileLeftInHand': `One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.\n\nIt belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself.`,
  'Status.WaitingForInstaller': `Waiting for Windows Installer to finish...`,
  'Status.CheckingAgain': `Checking the remaining files again...`,
  'Error.DeleteStoppedTitle': `Delete stopped`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number.`,
  'Cli.WaitingForInstaller': `Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has.`,
  'Cli.CheckingAgain': `Checking the remaining files again.`,
  'Cli.BatchEnded.WaitBoundReached': `Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished.`,
  'Cli.BatchEnded.WatchUnavailable': `Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything.`,
  'Cli.BatchEnded.AccessRefused': `Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched.`,
  'Status.WaitingForUnfinishedInstall': `Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt.`,
  'Cli.PutBackTooManyArguments': `Error: unexpected extra argument '{0}'. /putback takes no further arguments.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself.`,
  'Summary.LeftInHand.Singular': `One file - {0} - is in the wrong folder. An earlier Move or Delete was cut short while it was working on that file.\n\nIt belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself.`,
  'Summary.LeftInHand.Plural': `{2} files - {0} - are in the wrong folder. An earlier Move or Delete was cut short while it was working on those files.\n\nThey belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.`,
  'Cli.ScanLeftInHand.Singular': `One file - {0} - is in the wrong folder. An earlier Move or Delete was cut short while it was working on that file. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself.`,
  'Cli.ScanLeftInHand.Plural': `{2} files - {0} - are in the wrong folder. An earlier Move or Delete was cut short while it was working on those files. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.`,
  'Cli.PutBackLeftInHand.Singular': `One file - {0} - is in the wrong folder. An earlier Move or Delete was cut short while it was working on that file. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself.`,
  'Cli.PutBackLeftInHand.Plural': `{2} files - {0} - are in the wrong folder. An earlier Move or Delete was cut short while it was working on those files. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.`,
  'Cli.PutBackNoTurn': `This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it.`,
  'Status.WaitingForAPutBack': `Waiting for InstallerClean to finish putting back files from an earlier Move or Delete...`,
  'Cli.WaitingForAPutBack': `Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish.`,
  'Error.FileKeptChanging.Singular': `This file kept changing while InstallerClean was working on it, so it was left in place. Try again later.`,
  'Error.FileKeptChanging.Plural': `These files kept changing while InstallerClean was working on them, so they were left in place. Try again later.`,
  'Error.SourceIsReparsePoint.Plural': `These files are stored in a special way that InstallerClean does not touch, so they were left alone.`,
  'Error.CandidateOutsideCache.Plural': `These files are not directly inside the Windows Installer folder, so they were left alone.`,
  'Completion.SpareCopy.Singular': `You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}\nThe file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy.`,
  'Completion.SpareCopy.Plural': `You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}\nThe files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies.`,
  'Cli.SpareCopy.Singular': `You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy.`,
  'Cli.SpareCopy.Plural': `You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder.`,
  'Completion.FollowUpNote': `This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time.`,
  'Completion.ReportPanel.FollowUp': `How many files your first run left alone, and why (only in a rare follow-up report)`,
  'Cli.FollowUpReportPrompt': `Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself.`,
  'Status.WaitingForInstallerService': `Waiting for Windows Installer to stop...`,
  'Status.InstallerService.StillRunning': `Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on.`,
  'Status.InstallerService.SetupWindow': `If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it.`,
  'Status.InstallerService.OrCancel': `Or cancel, and try again later.`,
  'Status.WaitingSoFar': `Waiting so far: {0}`,
  'Cli.WaitingForInstallerService': `Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later.`,
  'Cli.WaitingForUnfinishedInstall': `Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean will close, update, then open and scan again.`,
  'Error.DestinationLinkRefused': `{0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link.`,
  'Cli.DestinationLinkRefused': `Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead.`,
  'Cli.DestinationLinkRefusedNoFolder': `Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link.`,
  'Status.SettingsNotRead': `InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back.`,
  'Cli.CoverLostFailedDelete.Singular': `Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error).`,
  'Cli.CoverLostFailedDelete.Plural': `Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error).`,
  'Cli.CoverLostFailedMove.Singular': `Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error).`,
  'Cli.CoverLostFailedMove.Plural': `Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error).`,
  'Display.ListLastSeparator': ` and `,
  'Cli.ScanPutBack.Singular': `Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete was cut short and had left it in the wrong folder.`,
  'Cli.ScanPutBack.Plural': `Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete was cut short and had left them in the wrong folder.`,
  'Cli.PutBackPutBack.Singular': `Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete was cut short and had left it in the wrong folder.`,
  'Cli.PutBackPutBack.Plural': `Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete was cut short and had left them in the wrong folder.`,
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
// machine key (<!-- CLI output -->, the per-machine-key placeholder notes) are
// left in place deliberately: removing them needs fragile anchors that name
// specific keys, the exact step that broke before. They are harmless XML
// comments. Do NOT reintroduce comment surgery to "tidy" them.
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

// The same gate turned around for the template, where English is the deliverable:
// a value that is NOT the neutral's is a neutral edit this file never took, and the
// next language would be seeded with the superseded wording. The key-set checks
// above catch an added or removed key; this catches a reworded one. Also empty here
// are the two per-language slots, which a copy would carry into a language that
// never chose them.
const templateDrift = IS_TEMPLATE
  ? neutralRequired.filter((k) => output.has(k) && output.get(k) !== neutral.get(k))
  : [];
const templateLanguageState = IS_TEMPLATE ? [...ALSO_KEEP, ...overrideKeys] : [];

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
if (!IS_TEMPLATE && untranslated.length) {
  const show = untranslated.slice(0, 40).join(', ');
  console.log('!! still English (untranslated), ' + untranslated.length + ': ' + show +
    (untranslated.length > 40 ? ', ...and ' + (untranslated.length - 40) + ' more' : ''));
  if (untranslated.length > 50)
    console.log('   (that is most of the file: OUT still points at the template default, or the MAP is not translated yet.)');
}
if (IS_TEMPLATE) {
  console.log('template mode: MAP values holding the current English:',
    neutralRequired.length - templateDrift.length, 'of', neutralRequired.length);
  if (templateDrift.length) {
    console.log('!! MAP value superseded by a neutral edit, ' + templateDrift.length + ':', templateDrift);
    for (const k of templateDrift)
      console.log('   ' + k + '\n     template: ' + JSON.stringify(output.get(k)) +
        '\n     neutral : ' + JSON.stringify(neutral.get(k)));
  }
  if (templateLanguageState.length)
    console.log('!! per-language state in the template (ALSO_KEEP / OVERRIDES):', templateLanguageState);
}

const structuralOk = !notApplied.length && !missingFromMap.length && !strayMapKeys.length &&
  !missingFromOutput.length && !arityMismatch.length && !machineLeaked.length &&
  !humanCliStripped &&
  !overrideMissing.length && !overrideArityMismatch.length &&
  output.size === neutralRequired.length + overrideKeys.length && cliMachineRemoved === cliMachineExpected && crlf === 0;
const ok = structuralOk && (IS_TEMPLATE
  ? !templateDrift.length && !templateLanguageState.length
  : !untranslated.length);
const label = IS_TEMPLATE ? 'TEMPLATE' : 'GENERATION';
console.log(ok ? '\n' + label + ' OK' : '\n' + label + ' HAS ISSUES (see above)');
