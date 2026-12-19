#!/usr/bin/env node
// Polish (pl) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs; only OUT, OVERRIDES and the MAP values changed. Works
// FROM THE ENGLISH SOURCE Strings.resx: strips the machine-contract Cli.* keys
// by name, swaps each remaining <value> for its Polish translation, keeps schema/
// resheaders/<comment> children/&#10; entities/Windows-path backslashes/
// whitespace byte-identical to the neutral, writes LF/UTF-8, then self-checks. Run
// from the repo root: node scripts/translations/gen-strings-pl.mjs
//
// MAP escaping (template literals): \\ is one backslash (the paths), \n is a real
// newline (the multi-line values), {0}/{1} are .NET placeholders left verbatim,
// and &#10; is written literally where the neutral uses the XML entity.
//
// PLURALS: Polish is CLDR one/few/many (One = n==1; Few = n%10 in 2-4 and n%100
// not 12-14; Many = the rest). Slot mapping like Russian: base .Singular = One,
// base .Plural = Many (genitive plural), a .Few override = the 2-4 form. Many
// falls back to .Plural so there are NO .Many overrides. The OVERRIDES block holds
// the 15 satellite-only keys.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = 'src/InstallerClean.Core/Resources/Strings.pl.resx';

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

// Per-language keeps: Polish translates every translatable token (incl. patch ->
// poprawka), so nothing beyond KEEP_ENGLISH stays English.
const ALSO_KEEP = [
  // The list separator Polish uses is the one English uses. A punctuation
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
  // The size and elapsed unit suffixes. Polish abbreviates them exactly as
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

// Polish CLDR-category overrides (satellite-only, read by name via ResourceManager
// in DisplayHelpers.Pluralise's One/Few/Many branches). Base .Plural carries Many
// (genitive plural), so only .Few is needed for the count split.
// MissingFromDisk needs no .Few ("Brakuje" governs genitive so 2-4 and
// 5+ collapse); Reassurance/RestoreHint need none (only the pronoun go/je varies).
// Each value's {N} set matches its base key's set.
const OVERRIDES = {
  'Summary.LeftInHand.Few': `{2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam.\n\nPowinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Cli.ScanLeftInHand.Few': `{2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Cli.PutBackLeftInHand.Few': `{2} pliki ({0}) znajdują się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Plural.File.Few': `pliki`,
  'Plural.Error.Few': `błędy`,
  'Plural.Package.Few': `pakiety`,
  'Plural.Product.Few': `produkty`,
  'Plural.Patch.Few': `poprawki`,
  'Summary.RegisteredStillUsed.Few': `{0} pliki pozostawione bez zmian`,
  'Summary.OrphanedToCleanUp.Few': `{0} niepotrzebne pliki do wyczyszczenia`,
  'Summary.RegisteredWindow.Few': `{0} pliki pozostawione bez zmian ({1})`,
  // The counted noun is not in this fragment: it sits in the clause this one is
  // joined to, so the adjective is the only word the numeral governs and it takes
  // its own form at 2-4.
  'Summary.RegisteredWindow.Missing.Few': `{0} brakujące`,
  // Completion.PermanentDeleteSummary carries no .Few override, for the reason
  // above: "Trwale usunięto" is impersonal and the counted noun comes from
  // Plural.File, so the paucal band needs no sentence of its own.
  'Summary.MissingFromDisk.Unnamed.Few': `{0} pliki, dla których rekordy nie wskazują programu`,
  'Summary.MissingFromDisk.OtherPrograms.Few': `jeszcze {0} programy`,
  'Cli.FoundOrphans.One': `Znaleziono {0} niepotrzebny {1} do wyczyszczenia ({2}).`,
  'Cli.FoundOrphans.Few': `Znaleziono {0} niepotrzebne {1} do wyczyszczenia ({2}).`,
  'Cli.DeletingFiles.One': `Trwa usuwanie: {0} niepotrzebny {1}...`,
  'Cli.DeletingFiles.Few': `Trwa usuwanie: {0} niepotrzebne {1}...`,
  'Cli.DeletedFiles.One': `Trwale usunięto {0} niepotrzebny {1}.`,
  'Cli.DeletedFiles.Few': `Trwale usunięto {0} niepotrzebne {1}.`,
  'Cli.MovingFiles.One': `Trwa przenoszenie: {0} niepotrzebny {1} do {2}...`,
  'Cli.MovingFiles.Few': `Trwa przenoszenie: {0} niepotrzebne {1} do {2}...`,
  'Cli.MovedFiles.One': `Przeniesiono {0} niepotrzebny {1}.`,
  'Cli.MovedFiles.Few': `Przeniesiono {0} niepotrzebne {1}.`,
  'Completion.HeldBack.Few': `Pozostawiono bez zmian {0} pliki. Skanowanie umieściło je na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić.`,
};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `O programie`,
  'Window.Registered.Title': `Pliki pozostawione bez zmian`,
  'Window.Orphaned.Title': `Niepotrzebne pliki, które można bezpiecznie usunąć`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `POPRAWKI`,
  'Section.Registered.Details': `SZCZEGÓŁY PRODUKTU`,
  'Section.Backup.Folder': `FOLDER KOPII ZAPASOWEJ`,
  'Section.SayThanks': `PODZIĘKUJ`,

  // Field labels (used in detail panels)
  'Field.Reason': `Powód`,
  'Field.Author': `Autor`,
  'Field.Application': `Aplikacja`,
  'Field.Title': `Tytuł`,
  'Field.Subject': `Temat`,
  'Field.Keywords': `Słowa kluczowe`,
  'Field.SigningCertificate': `Certyfikat podpisujący`,
  'Field.FileSize': `Rozmiar pliku`,
  'Field.Comment': `Komentarz`,
  'Field.ProductName': `Nazwa produktu`,
  'Field.File': `Plik`,
  'Field.Size': `Rozmiar`,
  'Field.Patches': `Poprawki`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(nieznana)`,
  'Field.PatchesOnly': `(tylko poprawki)`,
  'Field.Missing': `brak`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_O programie`,
  'Action.Copy': `Kopiuj`,
  'Action.Cut': `Wytnij`,
  'Action.Paste': `Wklej`,
  'Action.SelectAll': `Zaznacz wszystko`,
  'Action.Browse': `Prze_glądaj...`,
  'Action.Cancel': `_Anuluj`,
  'Action.CheckForUpdates': `Sprawdź _aktualizacje`,
  'Action.Close': `_Zamknij`,
  'Action.DeletePermanently': `Usuń _trwale`,
  'Action.Done': `_Gotowe`,
  'Action.Details': `Szczegóły`,
  'Action.LeaveATip': `Zostaw _napiwek`,
  'Action.Donate': `Zostaw _napiwek`,
  'Action.DonateSmall': `Zostaw napiwek`,
  'Action.LeaveStarOnGitHub': `Zostaw _gwiazdkę na GitHubie`,
  'Action.Licence': `Licencja Apache 2.0`,
  'Action.Move': `_Przenieś`,
  'Action.BackupFolderPlaceholder': `Ścieżka do folderu, jeśli przenosisz zamiast usuwać.`,
  'Action.Rescan': `_Skanuj ponownie`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Zostaw napiwek`,
  'Automation.Donate': `Zostaw napiwek`,
  'Automation.DonateSmall': `Zostaw napiwek`,
  'Automation.CancelOperation': `Anuluj operację`,
  'Automation.CancelScan': `Anuluj skanowanie`,
  'Automation.CancelStartupScan': `Anuluj skanowanie startowe`,
  'Automation.Close': `Zamknij`,
  'Automation.CloseWindow': `Zamknij okno`,
  'Automation.CloseResult': `Zamknij wynik i wróć do okna głównego`,
  'Automation.LeaveStarOnGitHub.About': `Zostaw gwiazdkę na githubie`,
  'Automation.Minimise': `Minimalizuj`,
  'Automation.ConfirmDelete': `Usuń trwale usuwa niepotrzebne pliki. Anuluj zamyka okno bez usuwania.`,
  'Automation.ConfirmMove': `Przenieś umieszcza niepotrzebne pliki w wybranym folderze docelowym. Anuluj zostawia je na miejscu.`,
  'Automation.SayThanks': `Podziękuj`,
  'Automation.CheckForUpdates': `Sprawdź aktualizacje`,
  'Automation.CheckForUpdates.HelpText': `Sprawdza na stronie wydań githuba, czy jest nowsza wersja.`,
  'Automation.Licence.HelpText': `Otwiera plik licencji na github.com w twojej przeglądarce.`,
  'Automation.Section.BackupFolder': `Folder kopii zapasowej`,
  'Automation.Section.Patches': `Poprawki`,
  'Automation.Section.ProductDetails': `Szczegóły produktu`,
  'Automation.BackupFolder': `Folder kopii zapasowej`,
  'Automation.OperationProgress': `Postęp operacji`,
  'Automation.RescanInstaller': `Skanuj ponownie {InstallerFolder}`,
  'Automation.ScanningProgress': `Postęp skanowania`,
  'Automation.StartupScanProgress': `Postęp skanowania startowego`,
  'Automation.ViewOrphanedFiles': `Szczegóły, niepotrzebne pliki`,
  'Automation.ViewOrphanedFiles.HelpText': `Dostępne do wyczyszczenia.`,
  'Automation.ViewRegisteredFiles': `Szczegóły, pliki pozostawione bez zmian`,
  'Automation.ViewRegisteredFiles.HelpText': `Lista tylko do odczytu.`,
  'Automation.SortStatus.Ascending': `Posortowano według {0}, rosnąco`,
  'Automation.SortStatus.Descending': `Posortowano według {0}, malejąco`,
  'Automation.Scroll.ScanResults': `Wyniki skanowania`,
  'Automation.Scroll.ResultDetails': `Szczegóły wyniku`,
  'Automation.Scroll.FileDetails': `Szczegóły pliku`,
  'Automation.Scroll.DialogBody': `Tekst okna dialogowego`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Pliki, których nie udało się przetworzyć`,
  'Automation.RegisteredMissingSeeAlso': `Wyjaśnia ten folder i sposób odzyskania pliku w README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Każdy napiwek jest bardzo mile widziany`,
  'Tooltip.CancellingPending': `Zażądano anulowania. InstallerClean czeka, aż bieżący krok dojdzie do punktu, w którym może się zatrzymać. Przy intensywnych operacjach wejścia/wyjścia lub zapytaniu do bazy danych MSI może to potrwać kilka sekund.`,
  'Tooltip.Close': `Zamknij`,
  'Tooltip.LeaveStarOnGitHub.About': `Gwiazdka pomaga innym znaleźć InstallerClean`,
  'Tooltip.Minimise': `Minimalizuj`,
  'Tooltip.Move': `Przenosi niepotrzebne pliki do folderu kopii zapasowej`,
  'Tooltip.MoveNeedsDestination': `Przenosi niepotrzebne pliki do folderu kopii zapasowej. Wybierzesz go za chwilę.`,
  'Tooltip.Delete': `Trwale usuwa niepotrzebne pliki. Użyj zamiast tego Przenieś, jeśli chcesz mieć okazję upewnić się, że wszystko jest w porządku.`,
  'Tooltip.SigningCertificate': `Nazwa podmiotu z osadzonego certyfikatu Authenticode. Łańcuch nie został zweryfikowany.`,

  // Body copy
  'Body.MainExplanation.Lead': `Wszystkie niepotrzebne pliki poniżej można bezpiecznie usunąć.`,
  'Body.MainExplanation.Why': `Leżą w {InstallerFolder}. InstallerClean pyta system Windows o każdy zainstalowany program: plik trafia na listę plików, które można bezpiecznie usunąć, gdy żaden program się do niego nie przyznaje ({0}) albo gdy nowsza poprawka go zastąpiła i żaden program nie mógłby do niego wrócić ({1}).`,
  'Body.MainExplanation.Action': `Przenieś je do wybranego przez siebie folderu kopii zapasowej, a potem skasuj ten folder, gdy nabierzesz pewności, że twoje programy nadal normalnie się aktualizują i odinstalowują. Przełożenie ich z powrotem do {InstallerFolder} przywraca wszystko. Albo usuń je trwale już teraz.`,
  'Body.PendingReboot.MsiExecuteMutex': `Coś właśnie korzysta z Instalatora Windows, na przykład Windows Update lub program, który jest instalowany albo usuwany. Przenieś i Usuń są wstrzymane, dopóki to trwa, więc InstallerClean nie ruszy {InstallerFolder} do czasu zakończenia. Potem skanuj ponownie, a wrócą.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli Windows nadal odmawia, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli nadal nie może tego sprawdzić, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, ponieważ Windows zgłosił błąd: {0} (błąd {1}). Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli nadal nie może tego sprawdzić, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Body.PendingReboot.InstallerInProgress': `Instalator Windows nie dokończył wcześniejszej instalacji, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana, a InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows ma zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Body.NoFileSelected': `Wybierz plik, aby zobaczyć szczegóły.`,
  'Body.NoProductSelected': `Wybierz produkt, aby zobaczyć szczegóły.`,
  'Body.NoMetadata': `Brak dostępnych metadanych.`,
  'Body.RegisteredMissingFromDisk': `Brakuje tego pliku instalacyjnego. Teraz nie sprawia to kłopotu i nie będzie go sprawiać aż do dnia, w którym spróbujesz zaktualizować lub odinstalować program, do którego należy. Ten krok może się wtedy nie udać, bo Windows szuka tego pliku, a jego nie ma.\n\nAby go przywrócić, potrzebujesz instalatora tej wersji, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób też tego nie załatwi. Kroki, które to zrobią, są w README. Powinny przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [wyjaśnia ten folder] i sposób odzyskania pliku, słowami samego Microsoftu.`,
  'Body.NoPatches': `(brak)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Osierocony`,
  'Reason.Superseded': `Zastąpiony`,
  'Reason.Obsoleted': `Przestarzały`,

  // Status / progress text
  'Status.Scanning': `Skanowanie...`,
  'Status.Cancelling': `Anulowanie...`,
  'Status.StartingScan': `Rozpoczynanie skanowania...`,
  'Status.QueryingApi': `Pytanie Windows o zainstalowane oprogramowanie...`,
  'Status.ScanningCache': `Skanowanie folderu pamięci podręcznej instalatora...`,
  'Status.CheckingRegistry': `Sprawdzanie rejestru w poszukiwaniu dodatkowych pakietów...`,
  'Status.RegisteredPackagesFound': `Porównywanie plików z zainstalowanymi programami...`,
  'Status.CheckingRemaining': `Sprawdzanie pozostałych plików...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Skanowanie zakończone ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Znaleziono {0} {1} do bezpiecznego usunięcia.`,
  'Status.PreparingDestination': `Przygotowywanie folderu docelowego...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Przenoszenie niepotrzebnych plików...`,
  'Status.Deleting': `Usuwanie niepotrzebnych plików...`,
  'Status.MoveCancelled.Partial': `Przenoszenie anulowane. Przetworzono {0}/{1} {2}.`,
  'Status.DeleteCancelled.Partial': `Usuwanie anulowane. Przetworzono {0}/{1} {2}.`,
  'Status.MoveFailed': `{0}. Szczegóły w {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Nie udało się zapisać dziennika awarii.`,
  'Status.DeleteFailed': `{0}. Szczegóły w {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Nie udało się zapisać dziennika awarii.`,
  'Status.ScanAccessDenied': `Odmowa dostępu. Windows odmówił skanowania.`,
  'Status.ScanStopped': `Skanowanie zatrzymane.`,
  'Status.ScanCancelled': `Skanowanie anulowane.`,
  'Status.Ready': `Gotowe`,
  'Status.ScanFailedDetails': `Skanowanie nie powiodło się ({0}). Szczegóły w {1}.`,
  'Status.ScanFailedDetails.NoLog': `Skanowanie nie powiodło się ({0}). Nie udało się zapisać dziennika awarii.`,

  // Completion screen
  'Completion.AllClean': `Wszystko czyste`,
  'Completion.NothingToCleanUp': `Nie ma czego czyścić w {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Przeskanowano {0} {1} w {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `Zwolniono {0}`,
  'Completion.Moved': `Przeniesiono {0}`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Niczego nie przeniesiono`,
  'Completion.NothingDeleted': `Niczego nie usunięto`,
  'Completion.FailedCount.Singular': `Nie udało się przenieść {0} pliku.`,
  'Completion.FailedCount.Plural': `Nie udało się przenieść {0} plików.`,
  'Completion.FailedCountDelete.Singular': `Nie udało się usunąć {0} pliku.`,
  'Completion.FailedCountDelete.Plural': `Nie udało się usunąć {0} plików.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `Przeniesiono {0} {1} do: {2}`,
  'Completion.MoveSummary.Plural': `Przeniesiono {0} {1} do: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `Trwale usunięto {0} {1}`,
  'Completion.PermanentDeleteSummary.Plural': `Trwale usunięto {0} {1}`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} plik pozostawiony bez zmian`,
  'Summary.RegisteredStillUsed.Plural': `{0} plików pozostawionych bez zmian`,
  'Summary.OrphanedToCleanUp.Singular': `{0} niepotrzebny plik do wyczyszczenia`,
  'Summary.OrphanedToCleanUp.Plural': `{0} niepotrzebnych plików do wyczyszczenia`,
  'Summary.MissingFromDisk.Singular': `Windows ma rekord dla {0} pliku, którego nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tego programu może się nie udać. Otwórz Szczegóły, aby dowiedzieć się, co zrobić.`,
  'Summary.MissingFromDisk.Plural': `Windows ma rekordy dla {0} plików, których nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tych programów może się nie udać. Otwórz Szczegóły, aby dowiedzieć się, co zrobić.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `jeszcze {0} program`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `jeszcze {0} programów`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} plik, dla którego rekordy nie wskazują programu`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} plików, dla których rekordy nie wskazują programu`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0}/{1} {2}`,

  // Orphaned-window footer: removable causes. Reason stems in the genitive-plural
  // elliptical form (invariant across counts). 0/1/2 = counts, 3 = size.
  'Summary.OrphanedWindow': `{0} {1} do wyczyszczenia ({2})`,

  // Registered-window footer; split singular/plural, .Few in OVERRIDES. 0 = count, 1 = size.
  'Summary.RegisteredWindow.Singular': `{0} plik pozostawiony bez zmian ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} plików pozostawionych bez zmian ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Przenieść {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Usunąć {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Odmowa dostępu`,
  'Error.AdminRequiredBody': `Windows odmówił InstallerClean dostępu, więc program się zatrzymał. Nic nie zostało usunięte.\n\nInstallerClean działał już jako administrator, więc ponowne uruchomienie go w ten sposób nic nie da. Windows nie mówi nic więcej o tym, co odmówiło dostępu, więc nie ma nic konkretnego do spróbowania.`,
  'Error.StoppedTitle': `InstallerClean się zatrzymał`,
  'Error.ScanFailedTitle': `Skanowanie nie powiodło się`,
  'Error.NothingRemoved': `Nic nie zostało usunięte.`,
  'Error.NothingOfferedNothingRemoved': `Żadnego pliku nie umieszczono na liście plików, które można bezpiecznie usunąć, i niczego nie usunięto.`,
  'Error.InstallerDbEmpty': `Niektórych rekordów Instalatora Windows na tym komputerze nie udało się odczytać, więc InstallerClean nie może stwierdzić, które pliki w {InstallerFolder} są nadal potrzebne, i się zatrzymał.`,
  'Error.MsiAccessDenied': `Instalator Windows nie pozwolił InstallerClean wypisać tego, co jest zainstalowane. InstallerClean działał już jako administrator, więc uruchomienie go ponownie jako administrator niczego nie zmieni. Bez tej listy nie da się bezpiecznie stwierdzić, które pliki w pamięci podręcznej są nadal potrzebne, więc InstallerClean się zatrzymał.`,
  'Error.MsiNonSuccess': `Instalator Windows nie zdołał przekazać InstallerClean czytelnej listy zainstalowanych programów: odczytał {1} {2}, a potem jeden wpis wrócił nieczytelny (kod błędu {0}). Zamiast pracować na liście odczytanej tylko częściowo, InstallerClean się zatrzymał.`,
  'Error.InvalidDestinationTitle': `Nieprawidłowy folder docelowy`,
  'Error.DestinationWriteFailedTitle': `Nie udało się użyć tego folderu kopii zapasowej`,
  'Error.MoveFailedTitle': `Przenoszenie nie powiodło się`,
  'Error.DeleteFailedTitle': `Usuwanie nie powiodło się`,
  'Error.SettingNotSavedTitle': `Ustawienie nie zostało zapisane`,
  'Error.SettingNotSavedBody': `Nie udało się zapisać zmiany. Przy następnym uruchomieniu InstallerClean wróci do poprzedniego ustawienia.`,
  'Error.LanguageNotChangedBody': `Język nie został zmieniony, ponieważ InstallerClean nie mógł zapisać ustawienia.`,
  'Error.DestinationInsideInstaller': `Folder docelowy nie może znajdować się wewnątrz folderu Instalatora Windows.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `Miejsce docelowe {0} rozwija się wewnątrz folderu systemowego Windows. Wybierz ścieżkę poza %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% i %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Za mało miejsca`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `W {0} brakuje miejsca\n\nWymagane: {1}\nDostępne: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `Nie masz uprawnień do zapisu w {0}.\nWypróbuj folder w swoim profilu użytkownika lub na własnym dysku.`,
  'Error.PathTooLong': `Ścieżka {0} jest za długa dla Windows. Wybierz krótszą ścieżkę.`,
  'Error.DestinationMissing': `Folder {0} nie istnieje i nie udało się go utworzyć. Sprawdź literę dysku lub ścieżkę sieciową.`,
  'Error.IOWriteDestination': `Windows nie może zapisać w {0}.\nSzczegóły w {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows nie może zapisać w {0}. Nie udało się zapisać dziennika awarii.`,
  'Error.WriteDestination': `Nie można zapisać w {0}.\nSzczegóły w {1}.`,
  'Error.WriteDestination.NoLog': `Nie można zapisać w {0}. Nie udało się zapisać dziennika awarii.`,
  'Error.MissingSourceFile': `Plik już nie istnieje.`,
  'Error.SourceIsReparsePoint.Singular': `Ten plik jest przechowywany w szczególny sposób, a takich InstallerClean nie rusza, więc pozostawiono go bez zmian.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows odmówił InstallerClean dostępu, więc ten plik został pozostawiony na miejscu.`,
  'Error.AccessDenied.Plural': `Windows odmówił InstallerClean dostępu, więc te pliki zostały pozostawione na miejscu.`,
  'Error.FileInUse.Singular': `Inny program używa tego pliku, więc został pozostawiony na miejscu. Spróbuj później.`,
  'Error.FileInUse.Plural': `Inny program używa tych plików, więc zostały pozostawione na miejscu. Spróbuj później.`,
  'Error.IOFailure.Singular': `Odczyt lub zapis tego pliku się nie powiódł, więc został pozostawiony na miejscu.`,
  'Error.IOFailure.Plural': `Odczyt lub zapis tych plików się nie powiódł, więc zostały pozostawione na miejscu.`,
  'Error.UnknownError.Singular': `Z tym plikiem stało się coś nieoczekiwanego, więc został pozostawiony na miejscu.`,
  'Error.UnknownError.Plural': `Z tymi plikami stało się coś nieoczekiwanego, więc zostały pozostawione na miejscu.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Odmowa przeniesienia plików do folderu Instalatora Windows (cel: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Folder kopii zapasowej musi być pełną ścieżką do folderu, zaczynającą się od litery dysku albo udziału sieciowego (na przykład D:\\Backup albo \\\\serwer\\backup). InstallerClean nie może użyć tej: {0}`,
  'BrowserLaunch.FailedTitle': `Nie udało się otworzyć przeglądarki`,
  'UpdateCheck.Title': `Sprawdź aktualizacje`,
  'UpdateCheck.Status.Checking': `Sprawdzanie...`,
  'UpdateCheck.Status.UpToDate': `Wszystko aktualne.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Nie udało się połączyć z GitHub. Sprawdź połączenie internetowe i spróbuj ponownie.`,
  'UpdateCheck.Failed.ServerError': `Sprawdzanie aktualizacji otrzymało błąd zamiast strony wydań GitHub. Spróbuj ponownie później lub otwórz [stronę wydań] w przeglądarce.`,
  'UpdateCheck.Failed.ResponseParseError': `Sprawdzanie aktualizacji nie mogło ustalić na podstawie odpowiedzi GitHub, która wersja jest najnowsza. Spróbuj ponownie później lub otwórz [stronę wydań] w przeglądarce.`,
  'UpdateCheck.Failed.Timeout': `Upłynął limit czasu sprawdzania. Połączenie z GitHub może być wolne; spróbuj ponownie.`,
  'UpdateCheck.Failed.Unknown': `Sprawdzanie nie powiodło się z nieznanej przyczyny. Szczegóły są w {0}, jeśli chcesz to zgłosić.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Link jest w schowku, więc możesz go wkleić samodzielnie:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean nie zdołał też skopiować linku do schowka, więc oto on:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean nie mógł już potwierdzić folderu kopii zapasowej, więc zatrzymał się. Sprawdź {0}, potem Skanuj ponownie i spróbuj jeszcze raz.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Nie można zapisać w {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Plik o nazwie „{0}” już jest w folderze kopii zapasowej.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Jest już uruchomiony.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Wystąpił nieoczekiwany błąd i InstallerClean musi się zamknąć.\n\n{0}\n\nSzczegóły zapisano w:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Wystąpił nieoczekiwany błąd i InstallerClean musi się zamknąć.\n\n{0}\n\nNie udało się zapisać dziennika awarii.`,
  'Startup.ErrorTitle': `Błąd uruchamiania`,
  'Startup.FailedToStart': `Nie udało się uruchomić ({0}). Szczegóły zapisano w:\n{1}`,
  'Startup.FailedToStart.NoLog': `Nie udało się uruchomić ({0}). Nie udało się zapisać dziennika awarii.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Wybierz folder docelowy dla przeniesionych plików`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Wersja {0}`,
  'Plural.File.Singular': `plik`,
  'Plural.File.Plural': `plików`,
  'Plural.Error.Singular': `błąd`,
  'Plural.Error.Plural': `błędów`,
  'Plural.Package.Singular': `pakiet`,
  'Plural.Package.Plural': `pakietów`,
  'Plural.Product.Singular': `produkt`,
  'Plural.Product.Plural': `produktów`,
  'Plural.Patch.Singular': `poprawka`,
  'Plural.Patch.Plural': `poprawek`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` i `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `mniej niż sekunda`,
  'Display.ElapsedLong.Seconds': `{0:F1} sekundy`,
  'CrashLog.PrivacyHeader': `# crash.log zbiera nieobsłużone wyjątki InstallerClean.\n# Przy podwyższonych uprawnieniach komunikaty wyjątków platformy mogą\n# zawierać ścieżki plików z bieżącej sesji (w tym profile innych\n# użytkowników wyliczone przez zapytania Instalatora Windows).\n# Komunikaty o błędach sieci przy sprawdzaniu aktualizacji lub wysyłce\n# dziennika wyników mogą zawierać docelowy adres URL oraz rozwiązany\n# adres IP albo adres serwera proxy. Wpisy o nieczytelnych rekordach\n# Instalatora Windows mogą zawierać identyfikator SID konta Windows\n# (S-1-5-21-...) i kody produktów zainstalowanego oprogramowania.\n# Usuń wszystkie trzy rodzaje danych, zanim dołączysz ten plik do\n# publicznego zgłoszenia błędu.\n`,
  'Tooltip.ChangeLanguage': `Zmień język. Program zostanie ponownie uruchomiony.`,
  'Automation.ChangeLanguage': `Zmień język`,
  'Automation.ChangeLanguage.HelpText': `Program zostanie ponownie uruchomiony.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys. The
  // machine-contract Cli.EventLog* keys (bar Cli.EventLogUnavailable) are NOT
  // here and are stripped from the output; they stay English at runtime. In the
  // help lines translate the DESCRIPTION only: keep the command tokens, flags,
  // the {InstallerFolder} token and the exit-code numbers verbatim, keep the
  // leading spaces (the screen is column-aligned for a monospace terminal), and
  // translate the PATH metavariable (ŚCIEŻKA).
  'Cli.UnknownArgument': `Błąd: nieznany argument „{0}”`,
  'Cli.Cancelling': `Anulowanie...`,
  'Cli.Cancelled': `Anulowano.`,
  'Cli.GenericError': `Błąd: nieoczekiwana awaria ({0}). Szczegóły zapisano w {1}.`,
  'Cli.GenericError.NoLog': `Błąd: nieoczekiwana awaria ({0}). Nie udało się zapisać dziennika awarii.`,
  'Cli.ScanningInstaller': `Skanowanie {InstallerFolder}...`,
  'Cli.FoundOrphans': `Znaleziono {0} niepotrzebnych {1} do wyczyszczenia ({2}).`,
  'Cli.DeletingFiles': `Trwa usuwanie: {0} niepotrzebnych {1}...`,
  'Cli.DeletedFiles': `Trwale usunięto {0} niepotrzebnych {1}.`,
  'Cli.NoMoveDestination': `Błąd: nie podano folderu docelowego przenoszenia. Użyj /m ŚCIEŻKA. (Lokalizacja domyślna ustawiona w GUI jest przypisana do użytkownika i nie dotyczy uruchomień zaplanowanych ani na koncie usługi.)`,
  'Cli.MoveDestinationInsideInstaller': `Błąd: folder docelowy nie może znajdować się wewnątrz folderu Instalatora Windows.`,
  'Cli.MoveDestinationRelative': `Błąd: folder docelowy musi być pełną ścieżką. Otrzymano: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Błąd: miejsce docelowe {0} rozwija się wewnątrz folderu systemowego Windows. Wybierz ścieżkę poza %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% i %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Błąd: coś właśnie korzysta z Instalatora Windows, na przykład Windows Update lub program, który jest instalowany albo usuwany. /m i /d są zablokowane, dopóki to trwa. Spróbuj ponownie, gdy to się skończy.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Błąd: Instalator Windows nie dokończył wcześniejszej instalacji. /m i /d są zablokowane, więc InstallerClean nie ruszy {InstallerFolder}. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Błąd: Windows ma zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder} ({0}). /m i /d są zablokowane. Uruchom Windows ponownie, a potem spróbuj ponownie.`,
  'Cli.MovingFiles': `Trwa przenoszenie: {0} niepotrzebnych {1} do {2}...`,
  'Cli.MovedFiles': `Przeniesiono {0} niepotrzebnych {1}.`,
  'Cli.MutexBlocked': `Inny proces InstallerClean trzyma blokadę pojedynczej instancji (okno aplikacji, inne uruchomienie z wiersza polecenia lub program odinstalowujący InstallerClean). Kod zakończenia 75 (stan przejściowy); można bezpiecznie spróbować ponownie później.`,
  'Cli.EventLogUnavailable': `Uwaga: zapis do dziennika zdarzeń nie powiódł się. Sprawdź uprawnienia dziennika „Aplikacja” lub zasady grupy.`,
  'Cli.Help.Header': `InstallerClean - oczyszczanie {InstallerFolder}`,
  'Cli.Help.Usage': `Sposób użycia:`,
  'Cli.Help.Help': `  installerclean-cli --help      Pokaż tę pomoc (akceptuje też /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version   Wypisz wersję (akceptuje też -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s          Tylko skanuj - lista niepotrzebnych`,
  'Cli.Help.Delete': `  installerclean-cli /d          Trwale usuń niepotrzebne pliki`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m          Przenieś do zapisanego folderu`,
  'Cli.Help.MovePath': `  installerclean-cli /m ŚCIEŻKA  Przenieś do wskazanej ścieżki`,
  'Cli.Help.NoteLine1': `installerclean-cli blokuje wiersz polecenia aż do końca, więc skrypt&#10;albo zadanie zaplanowane może na niego zaczekać.`,
  'Cli.Help.ExitCodesHeader': `Kody zakończenia:`,
  'Cli.Help.ExitCodeOk': `  0   sukces: zrobił to, o co poproszono`,
  'Cli.Help.ExitCodeError': `  1   nic nie przetworzono: uruchomienie zawiodło albo zostało odrzucone`,
  'Cli.Help.ExitCodePartial': `  2   częściowo: część przetworzona, część nie (błąd albo Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  stan przejściowy: coś zablokowało uruchomienie (zob. komunikat)`,
  'Cli.Help.ExitCodeCancelled': `  130 anulowano (Ctrl+C)`,
  'Body.NotScanned.Lead': `Jeszcze nic nie przeskanowano.`,
  'Body.NotScanned.Why': `Naciśnij przycisk Skanuj ponownie, aby przejrzeć {InstallerFolder} w poszukiwaniu plików instalatora, których żaden program już nie potrzebuje.`,
  'Confirm.MoveSameDrive': `Ten folder jest na tym samym dysku, więc miejsce nie wróci, dopóki go nie skasujesz. Wybierz folder na innym dysku, jeśli chcesz mieć miejsce od razu.`,
  'Error.ScanCorrelationFailed': `InstallerClean nie zdołał dopasować rekordów Instalatora Windows do zawartości {InstallerFolder}. Prawie nic z tego, na co wskazują rekordy, tam nie ma, i prawie nic z tego, co tam jest, nie jest wskazane przez żaden rekord, więc o żadnym pliku nie dało się wykazać, że jest niepotrzebny.`,
  'Error.CandidateOutsideCache.Singular': `Ten plik nie znajduje się bezpośrednio w folderze Instalatora Windows, więc pozostawiono go bez zmian.`,
  'Completion.MoveCancelledSummary': `Przed anulowaniem przeniesiono {0}/{1} {2} do {3}.`,
  'Completion.PermanentDeleteCancelledSummary': `Przed anulowaniem usunięto trwale {0}/{1} {2}.`,
  'Body.PendingReboot.Lead': `Tych plików nie można teraz wyczyścić.`,
  'Cli.TooManyArguments': `Błąd: nieoczekiwany dodatkowy argument „{0}”. Jeśli ścieżka folderu docelowego zawiera spację, ujmij całą ścieżkę w cudzysłów: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Folder dla każdego użytkownika; zaplanowane lub SYSTEM: /m ŚCIEŻKA.`,
  'Error.ScanRecordsUnreadable': `InstallerClean nie zdołał odczytać dość rekordów Instalatora Windows, by mieć pewność, co jest jeszcze potrzebne: lista zainstalowanych programów wróciła niepełna, a odczyt tych samych rekordów prosto z rejestru również napotkał błędy. Plik mógłby wyglądać na osierocony tylko dlatego, że rekord, który go wymienia, był jednym z nieczytelnych, więc InstallerClean się zatrzymał.`,
  'Error.MsiEnumerationNeverEnded': `Instalator Windows nigdy nie zasygnalizował końca listy zainstalowanych programów: InstallerClean odczytał {2} {3}, a potem poddał się po {0} wpisach (ostatni kod błędu {1}). Liście bez końca nie można ufać, więc InstallerClean się zatrzymał.`,
  'Error.MsiPatchEnumerationNeverEnded': `Instalator Windows nigdy nie zasygnalizował końca listy poprawek jednego programu: InstallerClean odczytał {2} {3}, a potem poddał się po {0} wpisach (ostatni kod błędu {1}). Liście bez końca nie można ufać, więc InstallerClean się zatrzymał.`,
  'Completion.DonateAsk': `Każdy napiwek jest bardzo mile widziany`,
  'About.Link.Guide': `Przewodnik i FAQ`,
  'About.Link.ReportProblem': `Zgłoś problem`,
  'About.AutoUpdateCheck': `Automatycznie sprawdzaj aktualizacje`,
  'Automation.About.Guide.HelpText': `Otwiera readme na githubie w twojej przeglądarce.`,
  'Automation.About.ReportProblem.HelpText': `Otwiera listę zgłoszeń (Issues) na github.com w twojej przeglądarce.`,
  'Automation.AutoUpdateCheck.HelpText': `Jeśli zaznaczone, InstallerClean przy uruchomieniu sprawdza na githubie, czy jest nowsza wersja.`,
  'Tooltip.MoveSameDrive': `Przenosi niepotrzebne pliki do folderu kopii zapasowej. Jest on na tym samym dysku, więc miejsce odzyskasz dopiero po skasowaniu tego folderu.`,
  'Confirm.DeletePermanently.Singular': `Ten plik zostanie trwale usunięty. Można to zrobić bezpiecznie, ale jeśli chcesz kopię zapasową, użyj zamiast tego Przenieś.`,
  'Confirm.DeletePermanently.Plural': `Te pliki zostaną trwale usunięte. Można to zrobić bezpiecznie, ale jeśli chcesz kopię zapasową, użyj zamiast tego Przenieś.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean nie zdołał skłonić systemu Windows do rozwinięcia prawdziwej ścieżki {InstallerFolder}, więc o żadnym pliku nie dało się wykazać, że jest w środku, i żadnego nie umieszczono na liście plików, które można bezpiecznie usunąć. To skanowanie niczego nie znalazło dlatego, że ta kontrola się nie powiodła, a nie dlatego, że folder jest czysty.`,
  'Automation.Scroll.ProductDetails': `Szczegóły produktu`,
  'Body.PendingReboot.Other': `Instalator Windows ma coś niedokończonego, więc Przenieś i Usuń są wstrzymane, a InstallerClean nie ruszy {InstallerFolder}. Gdy to się wyjaśni, skanuj ponownie, a wrócą.`,
  'Cli.TooManyArgumentsNoPath': `Błąd: nieoczekiwany dodatkowy argument „{0}”. /s i /d nie przyjmują dalszych argumentów, a w jednym uruchomieniu można użyć tylko jednego przełącznika.`,
  'Cli.MissingFromDisk.Singular': `Windows ma rekord dla {0} pliku, którego nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tego programu może się nie udać. Aby przywrócić plik, potrzebujesz instalatora tej wersji, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób tego nie załatwi. W przypadku instalatora .msi uruchom jako administrator msiexec /fv "&lt;ścieżka do instalatora&gt;"; w przypadku .exe uruchom go i wybierz Napraw, jeśli to oferuje. To powinno przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje.`,
  'Cli.MissingFromDisk.Plural': `Windows ma rekordy dla {0} plików, których nie ma w {InstallerFolder}: {1}. Na co dzień nie sprawia to kłopotu, ale aktualizacja lub odinstalowanie tych programów może się nie udać. Aby przywrócić plik, potrzebujesz instalatora tej wersji tego programu, którą już masz, od producenta programu. Nowsza wersja nie wystarczy: musiałaby najpierw usunąć tę, którą masz, a to właśnie ten krok potrzebuje tego pliku. Odinstalowanie najpierw też nie zadziała, z tego samego powodu. Otwarcie instalatora w zwykły sposób tego nie załatwi. W przypadku instalatora .msi uruchom jako administrator msiexec /fv "&lt;ścieżka do instalatora&gt;"; w przypadku .exe uruchom go i wybierz Napraw, jeśli to oferuje. To powinno przywrócić plik i zostawić twoje ustawienia nietknięte, ale Microsoft tego nie gwarantuje.`,
  'Cli.MoveNotEnoughSpace': `Błąd: za mało miejsca w {0}. Przeniesienie tych plików wymaga {1}, a wolne jest {2}. Niczego nie przeniesiono.`,
  'Cli.PendingRebootBlocked.Other': `Błąd: Instalator Windows ma coś niedokończonego, więc /m i /d są zablokowane, a InstallerClean nie ruszy {InstallerFolder}. Spróbuj ponownie, gdy to się wyjaśni.`,
  'Cli.ScanSignal.Busy': `Gdy rozpoczęło się skanowanie, Instalator Windows był zajęty, na przykład przez Windows Update lub program, który był instalowany albo usuwany, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Gdy to się skończy, uruchom polecenie ponownie.`,
  'Cli.ScanSignal.Suspended': `Gdy rozpoczęło się skanowanie, Instalator Windows nie dokończył jeszcze wcześniejszej instalacji, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta instalacja się nie zakończy. Uruchom Windows ponownie, a potem uruchom polecenie ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył.`,
  'Cli.ScanSignal.RenameInCache': `Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.RenameUnresolved': `Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafił ustalić, których plików ona dotyczy, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.AccessRefused': `Gdy rozpoczęło się skanowanie, Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.RegistryUnreadable': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał odczytać ustawienia Windows, które sprawdza, więc nie mógł ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.LockUnreadable': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty. Windows zgłosił błąd: {0} (błąd {1}). InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie, a potem uruchom polecenie ponownie.`,
  'Cli.ScanSignal.Other': `Gdy rozpoczęło się skanowanie, Instalator Windows miał coś niedokończonego, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki to się nie zakończy. Gdy to się skończy, uruchom polecenie ponownie.`,
  'Cli.ScanSignal.ClockSetBack': `Zegar tego komputera cofnął się lub spóźnił się w trakcie skanowania, więc InstallerClean pozostawił bez zmian pliki, w przypadku których nie potrafił ustalić, czy zostały właśnie dodane lub zmodyfikowane. Uruchom polecenie ponownie.`,
  'Cli.FoundNoOrphans': `Nie zidentyfikowano niepotrzebnych plików.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean nie mógł już potwierdzić folderu kopii zapasowej, więc zatrzymał się. Sprawdź {0}, a potem uruchom polecenie ponownie.`,
  'Cli.Help.Summary': `Usuwa .msi i .msp z cache, zbędne każdemu zainstalowanemu programowi.`,
  'Cli.Help.Elevation': `Wymaga wiersza polecenia administratora; inaczej nie skanuje.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean nie zdołał dopasować rekordów Instalatora Windows do zawartości {InstallerFolder}. W folderze są pliki, ale ani jeden rekord nie wskazuje niczego w środku, więc o żadnym pliku nie dało się wykazać, że jest niepotrzebny.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean nie może przeskanować {InstallerFolder} na tym komputerze. Windows podaje ten folder jako {0}, a InstallerClean skanuje tylko folder Installer, który Windows podaje pod jego własną ścieżką.`,
  'Completion.NothingOffered': `Nie można usunąć żadnych plików`,
  'Completion.HeldBack.Singular': `Pozostawiono bez zmian {0} plik. Skanowanie umieściło go na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić.`,
  'Completion.HeldBack.Plural': `Pozostawiono bez zmian {0} plików. Skanowanie umieściło je na liście plików, które można bezpiecznie usunąć, ale końcowa kontrola przed przeniesieniem lub usunięciem nie mogła tego potwierdzić.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows ma zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafi ustalić, których plików ona dotyczy, więc nie może wykluczyć, że są w {InstallerFolder}. Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Completion.MoveRestoreHint': `Skasuj ten folder, gdy nabierzesz pewności, że wszystko jest w porządku.`,
  'Completion.MoveRestoreHintSameDrive': `Skasuj ten folder, gdy nabierzesz pewności, że wszystko jest w porządku. Dopiero wtedy naprawdę odzyskasz miejsce.`,
  'Confirm.MoveDestination.Singular': `Ten plik zostanie przeniesiony do:`,
  'Confirm.MoveDestination.Plural': `Te pliki zostaną przeniesione do:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Błąd: Windows ma zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafi ustalić, których plików ona dotyczy, więc nie może wykluczyć, że są w {InstallerFolder}. /m i /d są zablokowane. Uruchom Windows ponownie, a potem spróbuj ponownie.`,
  'Cli.MoveRestoreHint': `Sprawdź, czy twoje programy nadal normalnie się aktualizują i odinstalowują, a potem skasuj {0}.`,
  'Error.ScanStoppedDetails': `Jest to zapisywane także w {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean nie zdołał odczytać jednego z ustawień Windows, które sprawdza przed dotknięciem {InstallerFolder}, więc nie potrafi ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. Przenieś i Usuń są wstrzymane. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ustawienie nadal się nie odczytuje, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Cli.InstallerLockAccessRefused': `Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc nie mógł wykluczyć, że plik stanie się potrzebny w trakcie. Nic nie zostało usunięte.`,
  'Cli.MoveCancelledRestoreHint': `Łatwo to cofnąć. Przenieś je z {0} z powrotem do {InstallerFolder}, a wszystko wróci do stanu sprzed.`,
  'Cli.MoveInstallerLockAccessRefused': `Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc nie mógł wykluczyć, że plik stanie się potrzebny w trakcie. Nic nie zostało przeniesione.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Błąd: InstallerClean nie zdołał odczytać jednej z wartości rejestru, które sprawdza przed dotknięciem {InstallerFolder}, więc nie potrafi ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli odczyt nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Błąd: InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc nie może wykluczyć trwającej instalacji. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli sprawdzenie nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Błąd: InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, ponieważ Windows zgłosił błąd: {0} (błąd {1}), więc nie może wykluczyć trwającej instalacji. /m i /d są zablokowane. Uruchom Windows ponownie i spróbuj jeszcze raz. Jeśli sprawdzenie nadal się nie udaje, to nie jest maszyna, którą InstallerClean może wyczyścić.`,
  'Completion.MoveCancelledRestoreHint': `Łatwo to cofnąć. Przenieś je z powrotem do {InstallerFolder}, a wszystko wróci do stanu sprzed.`,
  'Error.MoveStoppedTitle': `Przenoszenie zatrzymane`,
  'Field.NoNamedProduct': `(brak programu)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} brakujących`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} brakujący`,
  'UpdateCheck.Failed.Unknown.NoLog': `Sprawdzanie nie powiodło się z nieznanej przyczyny. Nie udało się zapisać dziennika awarii.`,
  'Startup.AdminRightsNeededTitle': `Wymagane uprawnienia administratora`,
  'Startup.AdminRightsNeededBody': `InstallerClean potrzebuje uprawnień administratora, żeby widzieć każdy program zainstalowany na tym komputerze, a nie działa jako administrator, więc nie przeprowadzi skanowania. Nic nie zostało zmienione.\n\nUruchom InstallerClean ponownie jako administrator.`,
  'Cli.AdminRightsNeeded': `InstallerClean potrzebuje uprawnień administratora, żeby widzieć każdy program zainstalowany na tym komputerze, a nie działa jako administrator, więc nie przeprowadzi skanowania. Nic nie zostało zmienione. Uruchom go ponownie z wiersza polecenia administratora.`,
  'Error.ScanInstallerFolderNotFound': `Windows zgłasza, że {InstallerFolder} nie istnieje na tym komputerze, więc InstallerClean się zatrzymał.`,
  'Error.ScanInstallerFolderListFailed': `Windows zgłosił błąd, gdy InstallerClean próbował pobrać listę plików w {InstallerFolder}, więc nie udało mu się uzyskać pełnej listy i się zatrzymał.`,
  'Body.RescanNotFinished.Lead': `Nic do pokazania do następnego skanowania.`,
  'Body.RescanNotFinished.Why': `Skanowanie uruchamiane po operacji Przenieś lub Usuń nie zakończyło się, więc nie ma listy do pokazania. Naciśnij przycisk Skanuj ponownie, aby jeszcze raz przeskanować {InstallerFolder}.`,
  'Body.RescanNotFinished.Recorded': `Przyczyna zatrzymania jest zapisana w {0}.`,
  'Status.MatchingCount': `{0}/{1}`,
  'Status.WaitingForDrive': `Oczekiwanie na odpowiedź dysku {0}...`,
  'Status.WaitingForPath': `Oczekiwanie na odpowiedź od {0}...`,
  'Action.StopWaiting': `Kontynuuj _bez czekania`,
  'Automation.StopWaitingForDrive': `Kontynuuj bez czekania, dysk {0}`,
  'Automation.StopWaitingForPath': `Kontynuuj bez czekania, {0}`,
  'Status.StopWaitingLeavesAlone': `Każdy plik, którego InstallerClean nie może sprawdzić bez tej lokalizacji, zostanie pozostawiony bez zmian.`,
  'Automation.WaitingLineWithStopKey': `{0} Naciśnij Alt+{1}, aby kontynuować bez czekania. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean przestał czekać na dysk {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tego dysku. Gdy dysk znów zacznie normalnie odpowiadać, naciśnij przycisk Skanuj ponownie.`,
  'Summary.SourceGivenUp.Path': `InstallerClean przestał czekać na {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tej lokalizacji. Gdy dostęp znów zacznie działać normalnie, naciśnij przycisk Skanuj ponownie.`,
  'Summary.SourcesGivenUp': `InstallerClean przestał czekać na kilka dysków lub udziałów ({0}), więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez nich. Gdy znów zaczną normalnie odpowiadać, naciśnij przycisk Skanuj ponownie.`,
  'Summary.ScanSignal.Busy': `Gdy rozpoczęło się skanowanie, Instalator Windows był zajęty, na przykład przez Windows Update lub program, który był instalowany albo usuwany, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Gdy to się skończy, naciśnij przycisk Skanuj ponownie.`,
  'Summary.ScanSignal.Suspended': `Gdy rozpoczęło się skanowanie, Instalator Windows nie dokończył jeszcze wcześniejszej instalacji, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta instalacja się nie zakończy. Uruchom Windows ponownie. Instalacja czekająca na ponowne uruchomienie będzie po nim kontynuowana, a InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz. Jeśli ten komunikat się powtórzy, uruchom jeszcze raz instalator programu, który był instalowany albo usuwany, a Instalator Windows zaproponuje cofnięcie zmian wprowadzonych przez instalację, której nie dokończył.`,
  'Summary.ScanSignal.RenameInCache': `Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę w {InstallerFolder}, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.RenameUnresolved': `Gdy rozpoczęło się skanowanie, Windows miał zaplanowaną na następne ponowne uruchomienie zmianę plików, a InstallerClean nie potrafił ustalić, których plików ona dotyczy, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki ta zmiana nie zostanie wprowadzona. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.AccessRefused': `Gdy rozpoczęło się skanowanie, Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.RegistryUnreadable': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał odczytać ustawienia Windows, które sprawdza, więc nie mógł ustalić, czy Instalator Windows jest zajęty, czy ma pracę czekającą na ponowne uruchomienie. InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.LockUnreadable': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty, więc pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `Gdy rozpoczęło się skanowanie, InstallerClean nie zdołał sprawdzić, czy Instalator Windows jest zajęty. Windows zgłosił błąd: {0} (błąd {1}). InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki Instalator Windows jest zajęty. Uruchom Windows ponownie. InstallerClean sprawdzi to ponownie, gdy następnym razem go uruchomisz.`,
  'Summary.ScanSignal.Other': `Gdy rozpoczęło się skanowanie, Instalator Windows miał coś niedokończonego, więc InstallerClean pozostawił bez zmian pliki, których nie może sprawdzić, dopóki to się nie zakończy. Gdy to się skończy, naciśnij przycisk Skanuj ponownie.`,
  'Summary.ScanSignal.ClockSetBack': `Zegar tego komputera cofnął się lub spóźnił się w trakcie skanowania, więc InstallerClean pozostawił bez zmian pliki, w przypadku których nie potrafił ustalić, czy zostały właśnie dodane lub zmodyfikowane. Naciśnij przycisk Skanuj ponownie.`,
  'Display.DriveName': `dysk {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean przestał czekać na dysk {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tego dysku. Gdy dysk znów zacznie normalnie odpowiadać, uruchom polecenie ponownie.`,
  'Cli.SourceGivenUp.Path': `InstallerClean przestał czekać na {0}, więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez tej lokalizacji. Gdy dostęp znów zacznie działać normalnie, uruchom polecenie ponownie.`,
  'Cli.SourcesGivenUp': `InstallerClean przestał czekać na kilka dysków lub udziałów ({0}), więc pozostawił bez zmian każdy plik, którego nie mógł sprawdzić bez nich. Gdy znów zaczną normalnie odpowiadać, uruchom polecenie ponownie.`,
  'Action.CloseWithoutDonating': `_Zamknij bez napiwku`,
  'Tooltip.Donate': `Naprawdę powinienem pobierać opłatę za InstallerClean, bo kosztował mnie ogrom pracy, ale chcę, żeby pozostał darmowy i pomagał jak największej liczbie osób. Twoje wsparcie sprawia, że było warto, i jest bardzo doceniane.`,
  'Cli.DonateAsk': `InstallerClean jest darmowy. Jeśli ci pomógł, napiwek będzie bardzo mile widziany: {0}`,
  'Completion.SendReport': `Wyślij _anonimowy raport`,
  'Completion.ReportPanel.Intro': `Raport dodaje twój wynik do [tego wykresu] na GitHubie, który pokazuje, ile miejsca ludzie odzyskują dzięki InstallerClean. Zawiera też te dane techniczne, które pomagają mi wyłapywać błędy:`,
  'Completion.ReportPanel.Freed': `Ile miejsca zwolniono i ile plików przeniesiono lub usunięto`,
  'Completion.ReportPanel.Durations': `Jak długo trwało skanowanie oraz jak długo trwała operacja Przenieś lub Usuń i czy się zakończyła`,
  'Completion.ReportPanel.LeftAlone': `Ile plików pozostawiono bez zmian i dlaczego`,
  'Completion.ReportPanel.Windows': `Jaki masz system Windows i jaki ma ustawiony język oraz którą wersję InstallerClean uruchomiono`,
  'Completion.ReportPanel.Errors': `Wszystko, co poszło nie tak`,
  'Completion.ReportPanel.ReportId': `Losowy kod utworzony dla tego raportu, żeby był liczony tylko raz, jeśli zostanie wysłany więcej niż raz`,
  'Completion.ReportPanel.Closing': `Poza tym kodem każda z tych rzeczy jest liczbą albo etykietą. Nic w raporcie nie wskazuje ciebie, twojego komputera, twoich plików ani programów, a twojego adresu IP nigdy nie widzę.`,
  'Automation.ReportInfo': `Co zawiera raport`,
  'Automation.Scroll.ReportContents': `Co zawiera raport`,
  'Completion.ReportPanel.SeeReport': `Zobacz dokładnie, co jest wysyłane`,
  'Window.Report.Title': `Anonimowy raport`,
  'Window.Report.Unreadable': `InstallerClean nie zdołał odczytać raportu.`,
  'Automation.Scroll.Waiting': `Oczekiwanie na dysk lub udział`,
  'Completion.RecentChange.Singular': `Pozostawiono bez zmian jeden plik ({2}), ponieważ Windows pokazuje, że zmienił się po rozpoczęciu skanowania. Jeśli coś się instalowało lub aktualizowało, przeskanuj ponownie, gdy to się skończy.`,
  'Completion.RecentChange.Plural': `Pozostawiono bez zmian {0} {1} ({2}), ponieważ Windows pokazuje, że zmieniły się po rozpoczęciu skanowania. Jeśli coś się instalowało lub aktualizowało, przeskanuj ponownie, gdy to się skończy.`,
  'UpdateNotice.Available': `Dostępna jest wersja InstallerClean {0}. Masz wersję {1}.`,
  'UpdateNotice.Download': `Pobierz z GitHuba`,
  'Automation.UpdateNotice.Download': `Pobierz z githuba`,
  'UpdateNotice.Recommended': `Zdecydowanie zaleca się korzystanie z najnowszej wersji.`,
  'UpdateNotice.UpdateNow': `Aktualizuj teraz`,
  'UpdateNotice.Downloading': `Pobieranie InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Nie udało się pobrać aktualizacji.`,
  'UpdateNotice.InstallFailed': `Nie udało się zainstalować aktualizacji.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Kontynuuj bez aktualizacji`,
  'Cli.UpdatePrompt': `Zaktualizować teraz? Zdecydowanie zaleca się korzystanie z najnowszej wersji. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `T`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `Nowa wersja przeskanuje i wyświetli listę tego, co znajdzie, niczego nie usuwając. Aby usunąć, uruchom potem ponownie /d.`,
  'Cli.UpdateListsOnlyAfterMove': `Nowa wersja przeskanuje i wyświetli listę tego, co znajdzie, niczego nie przenosząc. Aby przenieść, uruchom potem ponownie /m.`,
  'Cli.UpdateRunningInstead': `Zamiast tego polecenie {0} zostanie uruchomione w wersji InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Przed skanowaniem sprawdza, czy jest nowsza wersja InstallerClean, chyba&#10;że opcja „Automatycznie sprawdzaj aktualizacje” jest wyłączona dla konta,&#10;na którym działa. Gdy jego okno jest widoczne na ekranie, a jego wejście i&#10;wyjście nie są przekierowane, pyta przed aktualizacją i aktualizuje się,&#10;jeśli nikt nie odpowie w ciągu minuty. W każdym innym przypadku, na&#10;przykład w zadaniu zaplanowanym uruchamianym niezależnie od tego, czy ktoś&#10;jest zalogowany, aktualizuje się bez pytania. Dodaj /noupdate, aby pominąć&#10;sprawdzanie.`,
  'UpdateNotice.Scoop': `Ta kopia została zainstalowana przez Scoop. Aby ją zaktualizować, zamknij InstallerClean i uruchom:`,
  'UpdateNotice.ScoopGlobal': `Ta kopia została zainstalowana przez Scoop dla wszystkich użytkowników. Aby ją zaktualizować, zamknij InstallerClean, otwórz terminal jako administrator i uruchom:`,
  'UpdateNotice.CommandCopied': `Skopiowano`,
  'UpdateNotice.CopyFailed': `Nie udało się skopiować. Zaznacz polecenie i skopiuj je samodzielnie.`,
  'Automation.UpdateNotice.CopyCommand': `Kopiuj polecenie`,
  'Automation.UpdateNotice.ScoopCommand': `Polecenie aktualizacji Scoop`,
  'Cli.UpdateInUse': `InstallerClean jest w użyciu, więc nie może się teraz zaktualizować.`,
  'Error.FolderWillNotGiveFilesBack': `Możesz zapisywać pliki w {0}, ale nie możesz ich ponownie otworzyć, więc InstallerClean nie przeniesie tam plików.`,
  'UpdateNotice.NeedsNetFramework48': `Ta wersja wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem otwórz InstallerClean, aby zaktualizować.`,
  'UpdateNotice.CannotInstallAutomatically': `Nie można automatycznie zainstalować InstallerClean {0}.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean nie może ustalić, czy został zainstalowany przez swój instalator, więc nie może się zaktualizować.`,
  'UpdateNotice.DownloadNetFramework48': `Pobierz .NET Framework 4.8 ze strony Microsoftu`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Pobierz .NET Framework 4.8 ze strony Microsoftu`,
  'Cli.UpdateNeedsNetFramework48': `Ta wersja wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów uruchom InstallerClean, aby zaktualizować.`,
  'Cli.ReportPrompt': `Wysłać anonimowy raport z tego uruchomienia? Jest zapisany w {0}. Wpisz ?, aby zobaczyć, co zawiera. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `wykresu pod adresem {0}`,
  'Cli.ReportIntro': `Raport dodaje twój wynik do {0}, który pokazuje, ile miejsca ludzie odzyskują dzięki InstallerClean. Zawiera też te dane techniczne, które pomagają mi wyłapywać błędy:`,
  'Cli.ReportInFull': `Pełny raport wyświetlono poniżej.`,
  'Cli.ReportSent': `Raport wysłany. Dziękuję.`,
  'Cli.ReportNotSent': `Raport nie został wysłany.`,
  'Cli.ReportCouldNotBeSent': `Nie udało się wysłać raportu. Jest przechowywany w {0}.`,
  'Cli.ReportWaiting': `Wysyłanie raportu oczekującego od wcześniejszego uruchomienia.`,
  'Cli.UpdateRunningNewer': `Polecenie {0} zostanie uruchomione w wersji InstallerClean {1}. Po zakończeniu ta wersja zastąpi tę kopię.`,
  'Cli.UpdateNotRun': `Nie udało się uruchomić nowszej wersji.`,
  'UpdateNotice.CheckingDownload': `Sprawdzanie pobranego pliku...`,
  'Cli.MutexLostDelete': `Zatrzymano po usunięciu {0}/{1} {2}: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 2 (częściowo).`,
  'Cli.MutexLostMove': `Zatrzymano po przeniesieniu {0}/{1} {2} do {3}: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 2 (częściowo).`,
  'Cli.CoverLostNoWorkDelete': `Zatrzymano przed usunięciem jakiegokolwiek pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 75 (stan przejściowy).`,
  'Cli.CoverLostNoWorkMove': `Zatrzymano przed przeniesieniem jakiegokolwiek pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Uruchom to samo polecenie ponownie. Kod zakończenia 75 (stan przejściowy).`,
  'Cli.UpdateNoAnswer': `Brak odpowiedzi po minucie, więc InstallerClean aktualizuje się bez pytania, tak jak wtedy, gdy nie ma kto odpowiedzieć.`,
  'Cli.ReportNoAnswer': `Brak odpowiedzi po minucie.`,
  'Startup.PlantedConfigRefusal': `InstallerClean nie uruchomi się, ponieważ obok niego znajduje się plik o nazwie {0}, a InstallerClean nie jest dostarczany z takim plikiem. Usuń ten plik, a następnie uruchom InstallerClean ponownie.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów otwórz InstallerClean.`,
  'Cli.NeedsNetFramework48': `InstallerClean wymaga .NET Framework 4.8. Zainstaluj go ze strony Microsoftu, uruchom ponownie komputer, a potem znów uruchom InstallerClean.`,
  'Window.Notices.Title': `Uwagi dotyczące innych firm`,
  'About.Link.Notices': `Uwagi dotyczące innych firm`,
  'Automation.About.Notices.HelpText': `Pokazuje licencje czcionek, ikon i kodu, które zawiera InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices   Wypisz uwagi dotyczące innych firm`,
  'Startup.NeedsWindows10Version1607': `InstallerClean wymaga systemu Windows 10 w wersji 1607 lub nowszej albo systemu Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Anulowano podczas wysyłania raportu. Mógł mimo to dotrzeć.`,
  'UpdateNotice.WhatsNew': `Co\u00a0nowego`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Otwiera wydania InstallerClean na githubie w twojej przeglądarce, od najnowszego.`,
  'About.Link.WhatsNew': `Co nowego w tej wersji`,
  'Automation.About.WhatsNew.HelpText': `Otwiera stronę tej wersji na githubie w twojej przeglądarce.`,
  'Body.PendingReboot.InstallerServiceRunning': `Instalator Windows nadal działa, co dzieje się przez kilka minut po zainstalowaniu, zaktualizowaniu lub usunięciu programu, a także przez cały czas, gdy okno instalatora pozostaje otwarte. Dopóki się nie zatrzyma, InstallerClean niczego nie przeniesie ani nie usunie. Zamknij wszystkie otwarte instalatory, odczekaj kilka minut, a potem naciśnij przycisk Skanuj ponownie.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Błąd: Instalator Windows nadal działa, co dzieje się przez kilka minut po zainstalowaniu, zaktualizowaniu lub usunięciu programu, a także przez cały czas, gdy okno instalatora pozostaje otwarte. /m i /d są zablokowane, dopóki się nie zatrzyma. Spróbuj ponownie za kilka minut.`,
  'Error.FileLeftInHand': `Jeden plik ({0}) trafił do niewłaściwego folderu. W ostatniej chwili InstallerClean zauważył, że musi go pozostawić bez zmian, ale Windows nie pozwolił umieścić pliku z powrotem.\n\nPowinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean spróbuje przenieść go z powrotem przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie.`,
  'Status.WaitingForInstaller': `Oczekiwanie na zakończenie pracy Instalatora Windows...`,
  'Status.CheckingAgain': `Ponowne sprawdzanie pozostałych plików...`,
  'Error.DeleteStoppedTitle': `Usuwanie zatrzymane`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean zatrzymał się, ponieważ rekordy Instalatora Windows wciąż się zmieniały, gdy sprawdzał pliki, co się zdarza, gdy programy są instalowane lub aktualizowane. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean zatrzymał się, ponieważ Windows nie pozwolił mu obserwować kluczy rejestru, w których Instalator Windows przechowuje swoje rekordy, więc nie może stwierdzić, czy zmieniają się one podczas jego pracy. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean nie zdołał utworzyć w {InstallerFolder} folderu, którego potrzebuje (błąd Windows {0}), więc niczego nie przeniósł ani nie usunął. Spróbuj ponownie. Jeśli to się powtarza, proszę, daj mi znać przez odnośnik „Zgłoś problem” w oknie „O programie” i podaj numer błędu.`,
  'Cli.WaitingForInstaller': `Oczekiwanie na zakończenie pracy Instalatora Windows. InstallerClean będzie kontynuował samodzielnie, gdy to nastąpi.`,
  'Cli.CheckingAgain': `Ponowne sprawdzanie pozostałych plików.`,
  'Cli.BatchEnded.WaitBoundReached': `Błąd: Instalator Windows był zajęty przez 30 minut, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. Uruchom polecenie ponownie później, aby kontynuować.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Błąd: rekordy Instalatora Windows wciąż się zmieniały, gdy InstallerClean sprawdzał pliki, co się zdarza, gdy programy są instalowane lub aktualizowane, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono. Spróbuj ponownie, gdy instalacje się zakończą.`,
  'Cli.BatchEnded.WatchUnavailable': `Błąd: Windows nie pozwolił InstallerClean obserwować kluczy rejestru, w których Instalator Windows przechowuje swoje rekordy, więc InstallerClean nie może stwierdzić, czy zmieniają się one podczas jego pracy, i się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Błąd: InstallerClean nie zdołał utworzyć w {InstallerFolder} folderu, którego potrzebuje (błąd Windows {0}), więc niczego nie przeniósł ani nie usunął.`,
  'Cli.BatchEnded.AccessRefused': `Błąd: Windows odmówił InstallerClean uprawnień do sprawdzenia, czy Instalator Windows jest zajęty, więc InstallerClean się zatrzymał. Pliki, które już przeniósł lub usunął, pozostają przeniesione lub usunięte. Pozostałych plików nie ruszono.`,
  'Status.WaitingForUnfinishedInstall': `Oczekiwanie na instalację, która nie została dokończona. Jeśli nic nie jest instalowane, anuluj i uruchom Windows ponownie.`,
  'Cli.ScanPutBack.Singular': `Przeniesiono z powrotem do {InstallerFolder}, gdzie powinien być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła go w niewłaściwym folderze.`,
  'Cli.ScanPutBack.Plural': `Przeniesiono z powrotem do {InstallerFolder}, gdzie powinny być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła je w niewłaściwym folderze.`,
  'Cli.PutBackPutBack.Singular': `Przeniesiono z powrotem do {InstallerFolder}, gdzie powinien być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła go w niewłaściwym folderze.`,
  'Cli.PutBackPutBack.Plural': `Przeniesiono z powrotem do {InstallerFolder}, gdzie powinny być: {0}. Wcześniejsza operacja Przenieś lub Usuń zostawiła je w niewłaściwym folderze.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean potrzebuje uprawnień administratora, aby umieścić pliki z powrotem w {InstallerFolder}, a nie działa jako administrator, więc niczego nie umieścił z powrotem. Nic nie zostało zmienione. Uruchom go ponownie z wiersza polecenia administratora.`,
  'Cli.PutBackTooManyArguments': `Błąd: nieoczekiwany dodatkowy argument „{0}”. /putback nie przyjmuje dalszych argumentów.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean nie zdołał dokończyć przeszukiwania własnego folderu {0} pod kątem plików, które wcześniejsza operacja Przenieś lub Usuń tam zostawiła, więc niektóre mogą nadal być w niewłaściwym folderze. Wszystkie pliki .msi lub .msp w tym folderze powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian. InstallerClean spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Summary.LeftInHand.Singular': `Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam.\n\nPowinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie.`,
  'Summary.LeftInHand.Plural': `{2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam.\n\nPowinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Cli.ScanLeftInHand.Singular': `Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam. Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie.`,
  'Cli.ScanLeftInHand.Plural': `{2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Cli.PutBackLeftInHand.Singular': `Jeden plik ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła go tam. Powinien być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz jest w {1}. InstallerClean nie zdołał go tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść go z powrotem samodzielnie.`,
  'Cli.PutBackLeftInHand.Plural': `{2} plików ({0}) znajduje się w niewłaściwym folderze. Wcześniejsza operacja Przenieś lub Usuń zostawiła je tam. Powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian, ale teraz są w {1}. InstallerClean nie zdołał ich tym razem przenieść z powrotem i spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Cli.PutBackNoTurn': `To uruchomienie niczego nie umieściło z powrotem: inne uruchomienie InstallerClean wciąż umieszczało pliki z powrotem w {InstallerFolder}, gdy to przestało na nie czekać.`,
  'Status.WaitingForAPutBack': `Oczekiwanie, aż InstallerClean skończy umieszczać z powrotem pliki z wcześniejszej operacji Przenieś lub Usuń...`,
  'Cli.WaitingForAPutBack': `Oczekiwanie, aż inne uruchomienie InstallerClean skończy umieszczać pliki z powrotem w {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Inne uruchomienie InstallerClean wciąż umieszczało pliki z powrotem w {InstallerFolder}, więc to skanowanie zostało przeprowadzone bez czekania, aż ono skończy.`,
  'Error.FileKeptChanging.Singular': `Ten plik ciągle się zmieniał, gdy InstallerClean na nim pracował, więc został pozostawiony na miejscu. Spróbuj później.`,
  'Error.FileKeptChanging.Plural': `Te pliki ciągle się zmieniały, gdy InstallerClean na nich pracował, więc zostały pozostawione na miejscu. Spróbuj później.`,
  'Error.SourceIsReparsePoint.Plural': `Te pliki są przechowywane w szczególny sposób, a takich InstallerClean nie rusza, więc pozostawiono je bez zmian.`,
  'Error.CandidateOutsideCache.Plural': `Te pliki nie znajdują się bezpośrednio w folderze Instalatora Windows, więc pozostawiono je bez zmian.`,
  'Completion.SpareCopy.Singular': `Możesz usunąć zbędną kopię pliku instalatora, którą InstallerClean zostawił w twoim folderze kopii zapasowej: {0}\nSam plik nie został przeniesiony i nadal jest w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii.`,
  'Completion.SpareCopy.Plural': `Możesz usunąć zbędne kopie plików instalatora, które InstallerClean zostawił w twoim folderze kopii zapasowej: {0}\nSame pliki nie zostały przeniesione i nadal są w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii.`,
  'Cli.SpareCopy.Singular': `Możesz usunąć zbędną kopię pliku instalatora, którą InstallerClean zostawił w twoim folderze kopii zapasowej: {0}. Sam plik nie został przeniesiony i nadal jest w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii.`,
  'Cli.SpareCopy.Plural': `Możesz usunąć zbędne kopie plików instalatora, które InstallerClean zostawił w twoim folderze kopii zapasowej: {0}. Same pliki nie zostały przeniesione i nadal są w {InstallerFolder}. Windows nie pozwolił InstallerClean usunąć kopii.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean nie mógł przenieść tego pliku, ponieważ Windows nie pozwolił mu usunąć jego własnej wcześniejszej kopii z folderu kopii zapasowej.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean nie mógł przenieść tych plików, ponieważ Windows nie pozwolił mu usunąć jego własnych wcześniejszych kopii z folderu kopii zapasowej.`,
  'Completion.FollowUpNote': `To raport uzupełniający do pierwszego raportu z tego komputera. Podczas tamtego pierwszego uruchomienia część plików trzeba było pozostawić bez zmian, ponieważ Instalator Windows mógł być zajęty albo mieć zadania czekające na ponowne uruchomienie komputera. Ten raport pokazuje, jak poszło dzisiejsze uruchomienie, żebym mógł zobaczyć, czy tym razem udało się te pliki posprzątać.`,
  'Completion.ReportPanel.FollowUp': `Ile plików twoje pierwsze uruchomienie pozostawiło bez zmian i dlaczego (tylko w rzadkim raporcie uzupełniającym)`,
  'Cli.FollowUpReportPrompt': `Wysłać anonimowy raport uzupełniający do pierwszego raportu z tego komputera? Podczas tamtego pierwszego uruchomienia część plików trzeba było pozostawić bez zmian, ponieważ Instalator Windows mógł być zajęty albo mieć zadania czekające na ponowne uruchomienie komputera. Ten raport pokazuje, jak poszło dzisiejsze uruchomienie. Jest zapisany w {0}. Wpisz ?, aby zobaczyć, co zawiera. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean nie zdołał dokończyć przeszukiwania własnego folderu {0} pod kątem plików, które wcześniejsza operacja Przenieś lub Usuń tam zostawiła, więc niektóre mogą nadal być w niewłaściwym folderze. Wszystkie pliki .msi lub .msp w tym folderze powinny być w {InstallerFolder}, razem z pozostałymi plikami pozostawionymi bez zmian. InstallerClean spróbuje ponownie przy następnym skanowaniu, albo możesz przenieść je z powrotem samodzielnie.`,
  'Status.WaitingForInstallerService': `Oczekiwanie na zatrzymanie Instalatora Windows...`,
  'Status.InstallerService.StillRunning': `Instalator Windows nadal działa na tym komputerze. Zwykle sam zatrzymuje się w ciągu kilku minut i wtedy InstallerClean kontynuuje.`,
  'Status.InstallerService.SetupWindow': `Jeśli Windows Update instaluje aktualizacje, poczekaj, aż skończy. Jeśli otwarte jest okno instalacji jakiegoś programu, dokończ instalację albo zamknij okno.`,
  'Status.InstallerService.OrCancel': `Albo anuluj i spróbuj później.`,
  'Status.WaitingSoFar': `Czas oczekiwania do tej pory: {0}`,
  'Cli.WaitingForInstallerService': `Oczekiwanie na zatrzymanie Instalatora Windows. Zwykle sam zatrzymuje się w ciągu kilku minut i wtedy InstallerClean kontynuuje. Jeśli Windows Update instaluje aktualizacje, poczekaj, aż skończy. Jeśli otwarte jest okno instalacji jakiegoś programu, dokończ instalację albo zamknij okno. Albo naciśnij Ctrl+C, aby anulować, i spróbuj później.`,
  'Cli.WaitingForUnfinishedInstall': `Oczekiwanie na instalację, która nie została dokończona. Jeśli nic nie jest instalowane, naciśnij Ctrl+C i uruchom Windows ponownie.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean zamknie się, zaktualizuje się, otworzy ponownie i znowu zeskanuje.`,
  'Error.DestinationLinkRefused': `{0} prowadzi do {1} przez łącze, a Windows na razie nie pozwala programowi InstallerClean używać takich łączy. Wybierz zamiast tego {1} jako folder kopii zapasowej.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} przechodzi przez łącze, a Windows na razie nie pozwala programowi InstallerClean używać takich łączy. Zamknij InstallerClean, otwórz go ponownie i wybierz folder jeszcze raz albo wybierz folder, który nie jest za łączem.`,
  'Cli.DestinationLinkRefused': `Nie można użyć {0} jako folderu kopii zapasowej: prowadzi on do {1} przez łącze, którego Windows na razie nie pozwala programowi InstallerClean używać. Użyj zamiast tego {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Nie można użyć {0} jako folderu kopii zapasowej: przechodzi on przez łącze, którego Windows na razie nie pozwala programowi InstallerClean używać. Uruchom InstallerClean ponownie albo użyj folderu, który nie jest za łączem.`,
  'Status.SettingsNotRead': `InstallerClean nie mógł tym razem odczytać zapisanych ustawień, więc Twój folder kopii zapasowej i inne wybory nie są pokazane. Zamknij InstallerClean i otwórz go ponownie, aby je odzyskać.`,
  'Cli.CoverLostFailedDelete.Singular': `Zatrzymano bez usunięcia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionego powyżej pliku nie udało się usunąć. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd).`,
  'Cli.CoverLostFailedDelete.Plural': `Zatrzymano bez usunięcia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionych powyżej plików (łącznie {0}) nie udało się usunąć. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd).`,
  'Cli.CoverLostFailedMove.Singular': `Zatrzymano bez przeniesienia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionego powyżej pliku nie udało się przenieść. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd).`,
  'Cli.CoverLostFailedMove.Plural': `Zatrzymano bez przeniesienia żadnego pliku: InstallerClean nie mógł już mieć pewności, że żaden inny InstallerClean nie działa. Wymienionych powyżej plików (łącznie {0}) nie udało się przenieść. Uruchom to samo polecenie ponownie. Kod zakończenia 1 (błąd).`,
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
// scripts/check-resx-parity.mjs.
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
// no XML-special characters (same as the MAP).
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
const neutralRequired = [...neutral.keys()].filter((k) => !isMachineCliKey(k));

const overrideKeys = Object.keys(OVERRIDES);
const overrideMissing = overrideKeys.filter((k) => !output.has(k));
const overrideArityMismatch = overrideKeys.filter((k) => {
  if (!output.has(k)) return true;
  const base = k.replace(/\.(?:One|Few|Many)$/, '');
  const ref = neutral.has(`${base}.Plural`) ? `${base}.Plural` : base;
  if (!neutral.has(ref)) return true;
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
  if (!output.has(k)) return false;
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const crlf = (written.match(/\r/g) || []).length;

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
