#!/usr/bin/env node
// Ukrainian (uk) satellite generator. Copied from gen-strings-template.mjs.
// Translates from the English neutral Strings.resx. Run from the repo root:
//   node scripts/translations/gen-strings-uk.mjs
// See the template for how it works. Register: formal "ви" (lowercase),
// Ukrainian software-UI convention. Plurals: East Slavic one/few/many; the
// "few" (2-4) form is NOMINATIVE PLURAL ("2 файли"), never the Russian
// genitive singular ("2 файла"). Overrides live in OVERRIDES, not the resx.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.uk.resx`;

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

const ALSO_KEEP = [
  // The list separator Ukrainian uses is the one English uses. A punctuation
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
];

// Satellite-only CLDR plural overrides (uk). base Singular = "one" (1, 21, 31),
// base Plural = "many" (5+, 11-14, 0); .Few = the 2-4 NOMINATIVE-PLURAL form.
const OVERRIDES = {
  'Summary.LeftInHand.Few': `{2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там.\n\nВони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Cli.ScanLeftInHand.Few': `{2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Cli.PutBackLeftInHand.Few': `{2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  // As ru: the counted noun sits with {0}, so the pair reaches 1 (файл) and
  // 5+ (файлів) but not the paucal 2-4 (файли).
  'Completion.FailedCount.Few': `Не вдалося перемістити {0} файли.`,
  'Completion.FailedCountDelete.Few': `Не вдалося видалити {0} файли.`,
  // Noun-only pairs: few = nominative plural.
  'Plural.File.Few': `файли`,
  'Plural.Error.Few': `помилки`,
  'Plural.Package.Few': `пакети`,
  'Plural.Product.Few': `продукти`,
  'Plural.Patch.Few': `виправлення`,

  // Sentence-level count keys: the 2-4 form (nominative plural noun/adjective).
  'Summary.RegisteredStillUsed.Few': `{0} файли залишено без змін`,
  'Summary.OrphanedToCleanUp.Few': `{0} непотрібні файли для очищення`,
  'Summary.MissingFromDisk.Few': `Windows має записи про {0} файли, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити.`,
  // 2-4 takes "встановлені програми"; the base Plural key carries the 5+
  // genitive "встановлених програм".
  'Summary.RegisteredWindow.Few': `{0} файли залишено без змін ({1})`,
  // The counted noun is not in this fragment: it sits in the clause this one is
  // joined to, so the adjective is the only word the numeral governs and it takes
  // its own form at 2-4.
  'Summary.RegisteredWindow.Missing.Few': `{0} відсутні`,

  // Flat key with an inflecting adjective: one / few / (base = many).
  'Summary.MissingFromDisk.Unnamed.Few': `{0} файли, для яких у записах не названо програми`,
  'Summary.MissingFromDisk.OtherPrograms.Few': `ще {0} програми`,
  'Cli.FoundOrphans.One': `Знайдено {0} непотрібний {1} для очищення ({2}).`,
  'Cli.FoundOrphans.Few': `Знайдено {0} непотрібні {1} для очищення ({2}).`,
  'Cli.DeletingFiles.One': `Триває видалення: {0} непотрібний {1}...`,
  'Cli.DeletingFiles.Few': `Триває видалення: {0} непотрібні {1}...`,
  'Cli.DeletedFiles.One': `Остаточно видалено {0} непотрібний {1}.`,
  'Cli.DeletedFiles.Few': `Остаточно видалено {0} непотрібні {1}.`,
  'Cli.MovingFiles.One': `Триває переміщення до {2}: {0} непотрібний {1}...`,
  'Cli.MovingFiles.Few': `Триває переміщення до {2}: {0} непотрібні {1}...`,
  'Cli.MovedFiles.One': `Переміщено {0} непотрібний {1}.`,
  'Cli.MovedFiles.Few': `Переміщено {0} непотрібні {1}.`,
  'Completion.HeldBack.Few': `Залишено без змін {0} файли. Сканування включило їх до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити.`,
  'Cli.MissingFromDisk.Few': `Windows має записи про {0} файли, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії цієї програми, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує.`,
};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Про програму`,
  'Window.Registered.Title': `Файли, залишені без змін`,
  'Window.Orphaned.Title': `Непотрібні файли, які можна безпечно видалити`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `ВИПРАВЛЕННЯ`,
  'Section.Registered.Details': `ДЕТАЛІ ПРОДУКТУ`,
  'Section.Backup.Folder': `ПАПКА РЕЗЕРВНИХ КОПІЙ`,
  'Section.SayThanks': `ПОДЯКУВАТИ`,

  // Field labels (used in detail panels)
  'Field.Reason': `Причина`,
  'Field.Author': `Автор`,
  'Field.Application': `Застосунок`,
  'Field.Title': `Назва`,
  'Field.Subject': `Тема`,
  'Field.Keywords': `Ключові слова`,
  'Field.SigningCertificate': `Сертифікат підпису`,
  'Field.FileSize': `Розмір файлу`,
  'Field.Comment': `Коментар`,
  'Field.ProductName': `Назва продукту`,
  'Field.File': `Файл`,
  'Field.Size': `Розмір`,
  'Field.Patches': `Виправлення`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(невідомо)`,
  'Field.PatchesOnly': `(лише виправлення)`,
  'Field.Missing': `відсутній`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_Про програму`,
  'Action.Copy': `Копіювати`,
  'Action.Cut': `Вирізати`,
  'Action.Paste': `Вставити`,
  'Action.SelectAll': `Виділити все`,
  'Action.Browse': `_Огляд...`,
  'Action.Cancel': `_Скасувати`,
  'Action.CheckForUpdates': `Перевірити о_новлення`,
  'Action.Close': `_Закрити`,
  // Delete permanently marks В, the label's own initial, as en-GB marks D. The
  // natural Н is spoken for by Check for updates (Перевірити о_новлення) on the
  // same results view; the rest of that view holds О (Огляд), М (Перемістити),
  // Т (Повторити) and П (Про програму), and this button's other window, the
  // delete confirmation, carries only Cancel on С.
  'Action.DeletePermanently': `_Видалити назавжди`,
  'Action.Done': `_Готово`,
  'Action.Details': `Деталі`,
  'Action.LeaveATip': `Залишити _чайові`,
  'Action.Donate': `Залишити _чайові`,
  'Action.DonateSmall': `Залишити чайові`,
  'Action.LeaveStarOnGitHub': `Лишити зірку на _GitHub`,
  'Action.Licence': `Ліцензія Apache 2.0`,
  'Action.Move': `Пере_містити`,
  'Action.BackupFolderPlaceholder': `Шлях до папки, якщо ви переміщуєте, а не видаляєте.`,
  'Action.Rescan': `Пов_торити сканування`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Залишити чайові`,
  'Automation.Donate': `Залишити чайові`,
  'Automation.DonateSmall': `Залишити чайові`,
  'Automation.CancelOperation': `Скасувати операцію`,
  'Automation.CancelScan': `Скасувати сканування`,
  'Automation.CancelStartupScan': `Скасувати сканування під час запуску`,
  'Automation.Close': `Закрити`,
  'Automation.CloseWindow': `Закрити вікно`,
  'Automation.CloseResult': `Закрити результат і повернутися до головного вікна`,
  'Automation.LeaveStarOnGitHub.About': `Лишити зірку на github`,
  'Automation.Minimise': `Згорнути`,
  'Automation.ConfirmDelete': `«Видалити назавжди» прибирає непотрібні файли. «Скасувати» закриває вікно, нічого не видаляючи.`,
  'Automation.ConfirmMove': `«Перемістити» кладе непотрібні файли до обраної папки призначення. «Скасувати» лишає їх там, де вони є.`,
  'Automation.SayThanks': `Подякувати`,
  'Automation.CheckForUpdates': `Перевірити оновлення`,
  'Automation.CheckForUpdates.HelpText': `Перевіряє на сторінці випусків github, чи є новіша версія.`,
  'Automation.Licence.HelpText': `Відкриває файл ліцензії на github.com у вашому браузері.`,
  'Automation.Section.BackupFolder': `Папка резервних копій`,
  'Automation.Section.Patches': `Виправлення`,
  'Automation.Section.ProductDetails': `Деталі продукту`,
  'Automation.BackupFolder': `Папка резервних копій`,
  'Automation.OperationProgress': `Перебіг операції`,
  'Automation.RescanInstaller': `Просканувати {InstallerFolder} ще раз`,
  'Automation.ScanningProgress': `Перебіг сканування`,
  'Automation.StartupScanProgress': `Перебіг сканування під час запуску`,
  'Automation.ViewOrphanedFiles': `Деталі, непотрібні файли`,
  'Automation.ViewOrphanedFiles.HelpText': `Доступні для очищення.`,
  'Automation.ViewRegisteredFiles': `Деталі, файли, залишені без змін`,
  'Automation.ViewRegisteredFiles.HelpText': `Лише для перегляду.`,
  'Automation.SortStatus.Ascending': `Відсортовано за {0}, за зростанням`,
  'Automation.SortStatus.Descending': `Відсортовано за {0}, за спаданням`,
  'Automation.Scroll.ScanResults': `Результати сканування`,
  'Automation.Scroll.ResultDetails': `Деталі результату`,
  'Automation.Scroll.FileDetails': `Деталі файлу`,
  'Automation.Scroll.DialogBody': `Текст діалогу`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Файли, які не вдалося обробити`,
  'Automation.RegisteredMissingSeeAlso': `Пояснює цю папку і як відновити файл, у README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Будь-які чайові дуже цінні`,
  'Tooltip.CancellingPending': `Скасування запитано. InstallerClean чекає, доки поточний крок дійде до точки зупинки. Це може тривати кілька секунд під час інтенсивного вводу-виводу чи звернення до бази даних MSI.`,
  'Tooltip.Close': `Закрити`,
  'Tooltip.LeaveStarOnGitHub.About': `Зірка допомагає іншим знайти InstallerClean`,
  'Tooltip.Minimise': `Згорнути`,
  'Tooltip.Move': `Переміщує непотрібні файли до папки резервних копій`,
  'Tooltip.MoveNeedsDestination': `Переміщує непотрібні файли до папки резервних копій. Ви оберете її наступним кроком.`,
  'Tooltip.Delete': `Назавжди видаляє непотрібні файли. Скористайтеся «Перемістити», якщо хочете спершу переконатися, що все гаразд.`,
  'Tooltip.SigningCertificate': `Назва суб'єкта з вбудованого сертифіката Authenticode. Ланцюжок не перевірено.`,

  // Body copy
  'Body.MainExplanation.Lead': `Будь-які непотрібні файли нижче можна безпечно видалити.`,
  'Body.MainExplanation.Why': `Вони лежать у {InstallerFolder}. InstallerClean запитує Windows про кожну встановлену програму: файл потрапляє до списку тих, які можна безпечно видалити, коли на нього не претендує жодна програма ({0}) або коли його замінило новіше виправлення і жодна програма не змогла б до нього повернутися ({1}).`,
  'Body.MainExplanation.Action': `Перемістіть їх до обраної вами папки резервних копій, а потім видаліть цю папку, коли переконаєтеся, що ваші програми досі оновлюються та видаляються як звичайно. Повернення їх до {InstallerFolder} відновлює все. Або видаліть їх назавжди просто зараз.`,
  'Body.PendingReboot.MsiExecuteMutex': `Зараз щось використовує Windows Installer, наприклад служба Windows Update або програма, яку встановлюють чи видаляють. «Перемістити» і «Видалити» призупинено на цей час, тож InstallerClean не чіпатиме {InstallerFolder}, доки це не завершиться. Потім повторіть сканування, і вони повернуться.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо Windows і далі відмовляє, це не та машина, яку InstallerClean може очистити.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean не зміг перевірити, чи зайнятий Windows Installer, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо перевірити й далі не вдається, це не та машина, яку InstallerClean може очистити.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean не зміг перевірити, чи зайнятий Windows Installer, бо Windows повідомив про помилку: {0} (помилка {1}). «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо перевірити й далі не вдається, це не та машина, яку InstallerClean може очистити.`,
  'Body.PendingReboot.InstallerInProgress': `Windows Installer не завершив попереднє встановлення, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. Встановлення, яке чекає на перезавантаження, продовжиться після нього, а InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows чекає на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Body.NoFileSelected': `Виберіть файл, щоб переглянути деталі.`,
  'Body.NoProductSelected': `Виберіть продукт, щоб переглянути деталі.`,
  'Body.NoMetadata': `Метадані недоступні.`,
  'Body.RegisteredMissingFromDisk': `Цього інсталяційного файлу немає. Зараз це не завдає клопоту і не завдаватиме аж до того дня, коли ви спробуєте оновити або видалити програму, якій він належить. Тоді цей крок може не виконатися, бо Windows шукає цей файл і не знаходить його.\n\nЩоб повернути його, вам потрібен інсталятор тієї версії, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора теж не допоможе. У README є кроки, які допоможуть. Вони мають повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [пояснює цю папку] і як відновити файл, словами самої Microsoft.`,
  'Body.NoPatches': `(немає)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Осиротілий`,
  'Reason.Superseded': `Заміщений`,
  'Reason.Obsoleted': `Застарілий`,

  // Status / progress text
  'Status.Scanning': `Сканування...`,
  'Status.Cancelling': `Скасування...`,
  'Status.StartingScan': `Початок сканування...`,
  'Status.QueryingApi': `Запит до Windows про встановлені програми...`,
  'Status.ScanningCache': `Сканування папки кешу інсталятора...`,
  'Status.CheckingRegistry': `Перевірка реєстру на додаткові пакети...`,
  'Status.RegisteredPackagesFound': `Зіставлення файлів зі встановленими програмами...`,
  'Status.CheckingRemaining': `Перевірка решти файлів...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Сканування завершено ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Знайдено {0} {1} для безпечного видалення.`,
  'Status.PreparingDestination': `Підготовка папки призначення...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Переміщення непотрібних файлів...`,
  'Status.Deleting': `Видалення непотрібних файлів...`,
  'Status.MoveCancelled.Partial': `Переміщення скасовано. Опрацьовано {0} з {1} {2}.`,
  'Status.DeleteCancelled.Partial': `Видалення скасовано. Опрацьовано {0} з {1} {2}.`,
  'Status.MoveFailed': `{0}. Деталі у {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Не вдалося записати журнал збоїв.`,
  'Status.DeleteFailed': `{0}. Деталі у {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Не вдалося записати журнал збоїв.`,
  'Status.ScanAccessDenied': `Відмовлено в доступі. Windows відхилив сканування.`,
  'Status.ScanStopped': `Сканування зупинено.`,
  'Status.ScanCancelled': `Сканування скасовано.`,
  'Status.Ready': `Готово`,
  'Status.ScanFailedDetails': `Збій сканування ({0}). Деталі у {1}.`,
  'Status.ScanFailedDetails.NoLog': `Збій сканування ({0}). Не вдалося записати журнал збоїв.`,

  // Completion screen
  'Completion.AllClean': `Усе чисто`,
  'Completion.NothingToCleanUp': `У {InstallerFolder} немає чого прибирати`,
  'Completion.NothingToCleanUpReceipt': `Проскановано {0} {1} за {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `Звільнено {0}`,
  'Completion.Moved': `Переміщено {0}`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Нічого не переміщено`,
  'Completion.NothingDeleted': `Нічого не видалено`,
  'Completion.FailedCount.Singular': `Не вдалося перемістити {0} файл.`,
  'Completion.FailedCount.Plural': `Не вдалося перемістити {0} файлів.`,
  'Completion.FailedCountDelete.Singular': `Не вдалося видалити {0} файл.`,
  'Completion.FailedCountDelete.Plural': `Не вдалося видалити {0} файлів.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `{0} {1} переміщено до: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} переміщено до: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `Остаточно видалено {0} {1}`,
  'Completion.PermanentDeleteSummary.Plural': `Остаточно видалено {0} {1}`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} файл залишено без змін`,
  'Summary.RegisteredStillUsed.Plural': `{0} файлів залишено без змін`,
  'Summary.OrphanedToCleanUp.Singular': `{0} непотрібний файл для очищення`,
  'Summary.OrphanedToCleanUp.Plural': `{0} непотрібних файлів для очищення`,
  'Summary.MissingFromDisk.Singular': `Windows має запис про {0} файл, якого немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цієї програми може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити.`,
  'Summary.MissingFromDisk.Plural': `Windows має записи про {0} файлів, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `ще {0} програма`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `ще {0} програм`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} файл, для якого в записах не названо програми`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} файлів, для яких у записах не названо програми`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0} з {1} {2}`,

  // Orphaned-window footer: unneeded files split into the three removable causes
  // (genitive plural adjectives read at any count; no trailing noun).
  'Summary.OrphanedWindow': `{0} {1} для очищення ({2})`,

  // Registered-window footer, split singular/plural. 0 = count, 1 = size display.
  'Summary.RegisteredWindow.Singular': `{0} файл залишено без змін ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} файлів залишено без змін ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Перемістити {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Видалити {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Відмовлено в доступі`,
  'Error.AdminRequiredBody': `Windows відмовив InstallerClean у доступі, тому роботу було зупинено. Нічого не було видалено.\n\nInstallerClean уже працював від імені адміністратора, тож запускати його так ще раз не допоможе. Windows не повідомляє нічого більше про те, що саме відмовило в доступі, тож немає нічого конкретного, що варто спробувати.`,
  'Error.StoppedTitle': `InstallerClean зупинився`,
  'Error.ScanFailedTitle': `Збій сканування`,
  'Error.NothingRemoved': `Нічого не було видалено.`,
  'Error.NothingOfferedNothingRemoved': `Жоден файл не включено до списку тих, які можна безпечно видалити, і нічого не прибрано.`,
  'Error.InstallerDbEmpty': `Деякі записи Windows Installer на цьому комп'ютері не вдалося прочитати, тож InstallerClean не може визначити, які файли в {InstallerFolder} досі потрібні, і зупинився.`,
  'Error.MsiAccessDenied': `Windows Installer не дозволив InstallerClean перелічити встановлене. InstallerClean уже працював від імені адміністратора, тож запуск від імені адміністратора ще раз нічого не змінить. Без цього списку немає безпечного способу визначити, які кешовані файли ще потрібні, тож InstallerClean зупинився.`,
  'Error.MsiNonSuccess': `Windows Installer не зміг надати InstallerClean читабельний список встановлених програм: він прочитав {1} {2}, а потім один запис повернувся нечитабельним (код помилки {0}). Замість того щоб працювати зі списком, прочитаним лише частково, InstallerClean зупинився.`,
  'Error.InvalidDestinationTitle': `Недійсне призначення`,
  'Error.DestinationWriteFailedTitle': `Не вдалося використати цю папку резервних копій`,
  'Error.MoveFailedTitle': `Не вдалося перемістити`,
  'Error.DeleteFailedTitle': `Не вдалося видалити`,
  'Error.SettingNotSavedTitle': `Налаштування не збережено`,
  'Error.SettingNotSavedBody': `Не вдалося зберегти зміну. Під час наступного запуску InstallerClean повернеться до попереднього налаштування.`,
  'Error.LanguageNotChangedBody': `Мову не змінено, бо InstallerClean не вдалося зберегти налаштування.`,
  'Error.DestinationInsideInstaller': `Призначення не може бути всередині папки Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `Призначення {0} вказує всередину системної папки Windows. Виберіть шлях поза %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% і %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Недостатньо місця`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `У {0} не вистачає місця\n\nПотрібно: {1}\nДоступно: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `У вас немає дозволу на запис у {0}.\nСпробуйте папку у вашому профілі користувача або на диску, який вам належить.`,
  'Error.PathTooLong': `Шлях {0} задовгий для Windows. Виберіть коротший шлях.`,
  'Error.DestinationMissing': `Папки {0} не існує, і її не вдалося створити. Перевірте літеру диска або мережевий шлях.`,
  'Error.IOWriteDestination': `Windows не може записати в {0}.\nДеталі у {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows не може записати в {0}. Не вдалося записати журнал збоїв.`,
  'Error.WriteDestination': `Не вдається записати в {0}.\nДеталі у {1}.`,
  'Error.WriteDestination.NoLog': `Не вдається записати в {0}. Не вдалося записати журнал збоїв.`,
  'Error.MissingSourceFile': `Файл більше не існує.`,
  'Error.SourceIsReparsePoint.Singular': `Цей файл зберігається особливим чином, а такі InstallerClean не чіпає, тож його залишено без змін.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows відмовив InstallerClean у доступі, тож цей файл залишено на місці.`,
  'Error.AccessDenied.Plural': `Windows відмовив InstallerClean у доступі, тож ці файли залишено на місці.`,
  'Error.FileInUse.Singular': `Цей файл використовує інша програма, тож його залишено на місці. Спробуйте пізніше.`,
  'Error.FileInUse.Plural': `Ці файли використовує інша програма, тож їх залишено на місці. Спробуйте пізніше.`,
  'Error.IOFailure.Singular': `Не вдалося прочитати або записати цей файл, тож його залишено на місці.`,
  'Error.IOFailure.Plural': `Не вдалося прочитати або записати ці файли, тож їх залишено на місці.`,
  'Error.UnknownError.Singular': `З цим файлом сталося щось непередбачене, тож його залишено на місці.`,
  'Error.UnknownError.Plural': `З цими файлами сталося щось непередбачене, тож їх залишено на місці.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Відмова перемістити файли до папки Windows Installer (призначення: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Папка резервних копій має бути повним шляхом до папки, що починається з літери диска або мережевого ресурсу (наприклад, D:\\Backup або \\\\server\\backup). InstallerClean не може використати цей: {0}`,
  'BrowserLaunch.FailedTitle': `Не вдалося відкрити ваш браузер`,
  'UpdateCheck.Title': `Перевірити оновлення`,
  'UpdateCheck.Status.Checking': `Перевірка...`,
  'UpdateCheck.Status.UpToDate': `Актуальна версія.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Не вдалося зв'язатися з GitHub. Перевірте інтернет-з'єднання та спробуйте ще раз.`,
  'UpdateCheck.Failed.ServerError': `Перевірка оновлень отримала помилку замість сторінки випусків GitHub. Спробуйте пізніше або відкрийте [сторінку випусків] у браузері.`,
  'UpdateCheck.Failed.ResponseParseError': `Перевірка оновлень не змогла визначити з відповіді GitHub, яка версія найновіша. Спробуйте пізніше або відкрийте [сторінку випусків] у браузері.`,
  'UpdateCheck.Failed.Timeout': `Час перевірки вичерпано. Можливо, ваше з'єднання з GitHub повільне; спробуйте ще раз.`,
  'UpdateCheck.Failed.Unknown': `Перевірка не вдалася з невідомої причини. Деталі у {0}, якщо вам потрібно про це повідомити.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Посилання в буфері обміну, тож ви можете вставити його самі:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean також не зміг скопіювати посилання в буфер обміну, ось воно:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean більше не зміг підтвердити папку резервних копій і зупинився. Перевірте {0}, потім «Повторити сканування» і спробуйте ще раз.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Не вдається записати в {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Файл з іменем «{0}» уже є в папці резервних копій.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Уже працює.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Сталася неочікувана помилка, і InstallerClean потрібно закрити.\n\n{0}\n\nДеталі записано до:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Сталася неочікувана помилка, і InstallerClean потрібно закрити.\n\n{0}\n\nНе вдалося записати журнал збоїв.`,
  'Startup.ErrorTitle': `Помилка запуску`,
  'Startup.FailedToStart': `Не вдалося запустити ({0}). Деталі записано до:\n{1}`,
  'Startup.FailedToStart.NoLog': `Не вдалося запустити ({0}). Не вдалося записати журнал збоїв.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Виберіть папку призначення для переміщених файлів`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Версія {0}`,
  'Plural.File.Singular': `файл`,
  'Plural.File.Plural': `файлів`,
  'Plural.Error.Singular': `помилка`,
  'Plural.Error.Plural': `помилок`,
  'Plural.Package.Singular': `пакет`,
  'Plural.Package.Plural': `пакетів`,
  'Plural.Product.Singular': `продукт`,
  'Plural.Product.Plural': `продуктів`,
  'Plural.Patch.Singular': `виправлення`,
  'Plural.Patch.Plural': `виправлень`,
  'Display.Size.TB': `{0} ТБ`,
  'Display.Size.GB': `{0} ГБ`,
  'Display.Size.MB': `{0} МБ`,
  'Display.Size.KB': `{0} КБ`,
  'Display.Size.B': `{0} Б`,
  'Display.Elapsed.Ms': `{0:F0} мс`,
  'Display.Elapsed.S': `{0:F1} с`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` і `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `менш ніж секунду`,
  'Display.ElapsedLong.Seconds': `{0:F1} секунди`,
  'CrashLog.PrivacyHeader': `# crash.log збирає необроблені винятки InstallerClean.\n# За підвищених прав повідомлення про винятки платформи можуть\n# містити шляхи до файлів поточного сеансу (зокрема профілі інших\n# користувачів, перелічені запитами Windows Installer). Повідомлення\n# про мережеві збої під час перевірки оновлень або надсилання журналу\n# результатів можуть містити URL призначення та розв'язану IP-адресу\n# чи адресу проксі. Записи про нечитані записи Windows Installer\n# можуть містити SID облікового запису Windows (S-1-5-21-...) і коди\n# продуктів встановленого ПЗ.\n# Приберіть усі три види відомостей, перш ніж додавати цей файл до\n# публічного звіту про помилку.\n`,
  'Tooltip.ChangeLanguage': `Змінити мову. Програму буде перезапущено.`,
  'Automation.ChangeLanguage': `Змінити мову`,
  'Automation.ChangeLanguage.HelpText': `Програму буде перезапущено.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys.
  'Cli.UnknownArgument': `Помилка: невідомий аргумент «{0}»`,
  'Cli.Cancelling': `Скасування...`,
  'Cli.Cancelled': `Скасовано.`,
  'Cli.GenericError': `Помилка: неочікуваний збій ({0}). Подробиці записано до {1}.`,
  'Cli.GenericError.NoLog': `Помилка: неочікуваний збій ({0}). Журнал збою записати не вдалося.`,
  'Cli.ScanningInstaller': `Сканування {InstallerFolder}...`,
  'Cli.FoundOrphans': `Знайдено {0} непотрібних {1} для очищення ({2}).`,
  'Cli.DeletingFiles': `Триває видалення: {0} непотрібних {1}...`,
  'Cli.DeletedFiles': `Остаточно видалено {0} непотрібних {1}.`,
  'Cli.NoMoveDestination': `Помилка: не вказано розташування для переміщення. Скористайтеся /m ШЛЯХ. (Типове значення, задане в графічному інтерфейсі, діє лише для поточного користувача і не застосовується до запусків за розкладом чи від імені службового облікового запису.)`,
  'Cli.MoveDestinationInsideInstaller': `Помилка: призначення не може бути всередині папки Windows Installer.`,
  'Cli.MoveDestinationRelative': `Помилка: призначення має бути повним шляхом. Отримано: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Помилка: призначення {0} вказує всередину системної папки Windows. Виберіть шлях поза %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% і %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Помилка: зараз щось використовує Windows Installer, наприклад служба Windows Update або програма, яку встановлюють чи видаляють. /m і /d заблоковано на цей час. Спробуйте ще раз, коли це завершиться.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Помилка: Windows Installer не завершив попереднє встановлення. /m і /d заблоковано, тож InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows, а потім запустіть команду ще раз. Встановлення, яке чекає на перезавантаження, продовжиться після нього. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Помилка: Windows чекає на наступне перезавантаження, щоб внести зміну в {InstallerFolder} ({0}). /m і /d заблоковано. Перезавантажте Windows, а потім спробуйте ще раз.`,
  'Cli.MovingFiles': `Триває переміщення до {2}: {0} непотрібних {1}...`,
  'Cli.MovedFiles': `Переміщено {0} непотрібних {1}.`,
  'Cli.MutexBlocked': `Інший процес InstallerClean утримує блокування єдиного екземпляра (вікно програми, інший запуск із командного рядка або програма видалення InstallerClean). Вихід 75 (тимчасовий); можна безпечно повторити пізніше.`,
  'Cli.EventLogUnavailable': `Примітка: не вдалося записати до журналу подій. Перевірте дозволи журналу «Програма» чи групову політику.`,
  'Cli.Help.Header': `InstallerClean - очищення {InstallerFolder}`,
  'Cli.Help.Usage': `Використання:`,
  'Cli.Help.Help': `  installerclean-cli --help     Показати цю довідку (також приймає /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  Вивести версію (також приймає -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Лише сканувати - список непотрібних`,
  'Cli.Help.Delete': `  installerclean-cli /d         Видалити непотрібні файли назавжди`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Перемістити до збереженої папки`,
  'Cli.Help.MovePath': `  installerclean-cli /m ШЛЯХ    Перемістити за вказаним шляхом`,
  'Cli.Help.NoteLine1': `installerclean-cli утримує командний рядок до кінця роботи, щоб&#10;скрипт або запланована задача могли на нього зачекати.`,
  'Cli.Help.ExitCodesHeader': `Коди виходу:`,
  'Cli.Help.ExitCodeOk': `  0   успіх: запуск зробив те, про що просили`,
  'Cli.Help.ExitCodeError': `  1   нічого не оброблено: запуск завершився збоєм або був відхилений`,
  'Cli.Help.ExitCodePartial': `  2   частково: щось оброблено, щось ні (збій або Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  тимчасова: запуск заблокувала тимчасова умова (див. повідомлення)`,
  'Cli.Help.ExitCodeCancelled': `  130 скасовано (Ctrl+C)`,
  'Body.NotScanned.Lead': `Ще нічого не проскановано.`,
  'Body.NotScanned.Why': `Натисніть «Повторити сканування», щоб переглянути {InstallerFolder} і знайти файли інсталятора, яких уже не потребує жодна програма.`,
  'Confirm.MoveSameDrive': `Ця папка на тому самому диску, тож місце не повернеться, доки ви її не видалите. Виберіть натомість папку на іншому диску, якщо хочете отримати місце одразу.`,
  'Error.ScanCorrelationFailed': `InstallerClean не зміг зіставити записи Windows Installer із вмістом {InstallerFolder}. Майже нічого з того, на що вказують записи, там немає, і майже нічого з того, що там є, не названо жодним записом, тож про жоден файл не вдалося показати, що він непотрібний.`,
  'Error.CandidateOutsideCache.Singular': `Цей файл міститься не безпосередньо в папці Windows Installer, тож його залишено без змін.`,
  'Completion.MoveCancelledSummary': `Переміщено {0} з {1} {2} до {3}, перш ніж ви скасували.`,
  'Completion.PermanentDeleteCancelledSummary': `Безповоротно видалено {0} з {1} {2}, перш ніж ви скасували.`,
  'Body.PendingReboot.Lead': `Ці файли зараз не можна прибрати.`,
  'Cli.TooManyArguments': `Помилка: неочікуваний зайвий аргумент «{0}». Якщо в шляху до папки призначення є пробіл, візьміть увесь шлях у лапки: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Папка своя в кожного користувача; запланованим і SYSTEM: /m ШЛЯХ.`,
  'Error.ScanRecordsUnreadable': `InstallerClean не зміг прочитати достатньо записів Windows Installer, щоб напевно знати, що ще потрібно: список встановлених програм повернувся неповним, а читання тих самих записів прямо з реєстру теж призвело до помилок. Файл міг видаватися осиротілим лише тому, що запис, який його називає, виявився одним із нечитабельних, тож InstallerClean зупинився.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer так і не повідомив про кінець списку встановлених програм: InstallerClean прочитав {2} {3}, а потім припинив спроби після {0} записів (останній код помилки {1}). Списку без кінця довіряти не можна, тож InstallerClean зупинився.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer так і не повідомив про кінець списку виправлень однієї програми: InstallerClean прочитав {2} {3}, а потім припинив спроби після {0} записів (останній код помилки {1}). Списку без кінця довіряти не можна, тож InstallerClean зупинився.`,
  'Completion.DonateAsk': `Будь-які чайові дуже цінні`,
  'About.Link.Guide': `Посібник і поширені запитання`,
  'About.Link.ReportProblem': `Повідомити про проблему`,
  'About.AutoUpdateCheck': `Автоматично перевіряти оновлення`,
  'Automation.About.Guide.HelpText': `Відкриває readme на github у вашому браузері.`,
  'Automation.About.ReportProblem.HelpText': `Відкриває список проблем (Issues) на github.com у вашому браузері.`,
  'Automation.AutoUpdateCheck.HelpText': `Якщо позначено, InstallerClean під час запуску перевіряє на github наявність новішої версії.`,
  'Tooltip.MoveSameDrive': `Переміщує непотрібні файли до папки резервних копій. Вона на тому самому диску, тож місце звільниться лише після того, як ви видалите цю папку.`,
  'Confirm.DeletePermanently.Singular': `Цей файл буде видалено назавжди. Це безпечно, але якщо хочете резервну копію, скористайтеся «Перемістити».`,
  'Confirm.DeletePermanently.Plural': `Ці файли буде видалено назавжди. Це безпечно, але якщо хочете резервну копію, скористайтеся «Перемістити».`,
  'Error.ScanCacheRootUnresolved': `InstallerClean не зміг отримати від Windows справжній шлях до {InstallerFolder}, тож про жоден файл не вдалося показати, що він усередині, і жоден не було включено до списку тих, які можна безпечно видалити. Це сканування нічого не знайшло через невдачу тієї перевірки, а не тому, що папка чиста.`,
  'Automation.Scroll.ProductDetails': `Відомості про продукт`,
  'Body.PendingReboot.Other': `У Windows Installer є щось незавершене, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Коли це владнається, повторіть сканування, і вони повернуться.`,
  'Cli.TooManyArgumentsNoPath': `Помилка: неочікуваний зайвий аргумент «{0}». /s і /d не приймають інших аргументів, і за один запуск можна використати лише один ключ.`,
  'Cli.MissingFromDisk.Singular': `Windows має запис про {0} файл, якого немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цієї програми може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує.`,
  'Cli.MissingFromDisk.Plural': `Windows має записи про {0} файлів, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії цієї програми, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує.`,
  'Cli.MoveNotEnoughSpace': `Помилка: недостатньо місця в {0}. Для переміщення цих файлів потрібно {1}, а вільно {2}. Нічого не переміщено.`,
  'Cli.PendingRebootBlocked.Other': `Помилка: у Windows Installer є щось незавершене, тож /m і /d заблоковано, а InstallerClean не чіпатиме {InstallerFolder}. Спробуйте ще раз, коли це владнається.`,
  'Cli.ScanSignal.Busy': `Коли почалося сканування, Windows Installer був зайнятий, наприклад службою Windows Update або програмою, яку встановлювали чи видаляли, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Коли це завершиться, запустіть команду ще раз.`,
  'Cli.ScanSignal.Suspended': `Коли почалося сканування, Windows Installer ще не завершив попереднє встановлення, тож InstallerClean залишив без змін файли, які він не може перевірити, доки воно не завершиться. Перезавантажте Windows, а потім запустіть команду ще раз. Встановлення, яке чекає на перезавантаження, продовжиться після нього. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив.`,
  'Cli.ScanSignal.RenameInCache': `Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож InstallerClean залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.RenameUnresolved': `Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не зміг визначити, які саме, тож залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.AccessRefused': `Windows відмовив InstallerClean у праві перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean не зміг прочитати параметр Windows, який він перевіряє, тож не зміг визначити, чи був зайнятий Windows Installer або чи мав він роботу, що чекала на перезавантаження, коли почалося сканування. InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування. Windows повідомив про помилку: {0} (помилка {1}). InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз.`,
  'Cli.ScanSignal.Other': `Коли почалося сканування, у Windows Installer було щось незавершене, тож InstallerClean залишив без змін файли, які він не може перевірити, доки це не завершиться. Коли це завершиться, запустіть команду ще раз.`,
  'Cli.ScanSignal.ClockSetBack': `Під час сканування годинник цього комп'ютера пішов назад або відстав, тож InstallerClean не чіпав файлів, щодо яких не зміг визначити, чи їх щойно додано або змінено. Запустіть команду ще раз.`,
  'Cli.FoundNoOrphans': `Непотрібних файлів не виявлено.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean більше не зміг підтвердити папку резервних копій і зупинився. Перевірте {0}, потім запустіть команду ще раз.`,
  'Cli.Help.Summary': `Прибирає .msi і .msp з кешу, не потрібні жодній встановленій програмі.`,
  'Cli.Help.Elevation': `Потрібен командний рядок адміністратора; інакше сканування не буде.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean не зміг зіставити записи Windows Installer із вмістом {InstallerFolder}. У папці є файли, але жоден запис не вказує ні на що всередині неї, тож про жоден файл не вдалося показати, що він непотрібний.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean не може просканувати {InstallerFolder} на цьому ПК. Windows повідомляє, що ця папка розташована в {0}, а InstallerClean сканує папку Installer, лише якщо Windows вказує для неї її власний шлях.`,
  'Completion.NothingOffered': `Жодного файлу не можна видалити`,
  'Completion.HeldBack.Singular': `Залишено без змін {0} файл. Сканування включило його до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити.`,
  'Completion.HeldBack.Plural': `Залишено без змін {0} файлів. Сканування включило їх до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows чекає на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не може визначити, які саме, тож не може виключити, що вони в {InstallerFolder}. «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Completion.MoveRestoreHint': `Видаліть цю папку, коли переконаєтеся, що все гаразд.`,
  'Completion.MoveRestoreHintSameDrive': `Видаліть цю папку, коли переконаєтеся, що все гаразд. Лише після цього місце справді звільниться.`,
  'Confirm.MoveDestination.Singular': `Цей файл буде переміщено до:`,
  'Confirm.MoveDestination.Plural': `Ці файли буде переміщено до:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Помилка: Windows чекає на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не може визначити, які саме, тож не може виключити, що вони в {InstallerFolder}. /m і /d заблоковано. Перезавантажте Windows, а потім спробуйте ще раз.`,
  'Cli.MoveRestoreHint': `Переконайтеся, що ваші програми досі оновлюються та видаляються як звичайно, а потім видаліть {0}.`,
  'Error.ScanStoppedDetails': `Це також записується до {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean не зміг прочитати один із параметрів Windows, які перевіряє перед тим, як торкатися {InstallerFolder}, тож не може визначити, чи зайнятий Windows Installer, чи має він роботу, що чекає на перезавантаження. «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо параметр і далі не читається, це не та машина, яку InstallerClean може очистити.`,
  'Cli.InstallerLockAccessRefused': `Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож він не зміг виключити, що файл знадобиться в процесі. Нічого не було видалено.`,
  'Cli.MoveCancelledRestoreHint': `Це легко скасувати. Перемістіть їх з {0} назад до {InstallerFolder}, і все повернеться як було.`,
  'Cli.MoveInstallerLockAccessRefused': `Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож він не зміг виключити, що файл знадобиться в процесі. Нічого не було переміщено.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Помилка: InstallerClean не зміг прочитати одне зі значень реєстру, які перевіряє перед тим, як торкатися {InstallerFolder}, тож не може визначити, чи зайнятий Windows Installer, чи має він роботу, що чекає на перезавантаження. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо читання й далі не вдається, це не та машина, яку InstallerClean може очистити.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Помилка: InstallerClean не зміг перевірити, чи зайнятий Windows Installer, тож не може виключити встановлення, що триває. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо перевірка й далі не вдається, це не та машина, яку InstallerClean може очистити.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Помилка: InstallerClean не зміг перевірити, чи зайнятий Windows Installer, бо Windows повідомив про помилку: {0} (помилка {1}), тож не може виключити встановлення, що триває. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо перевірка й далі не вдається, це не та машина, яку InstallerClean може очистити.`,
  'Completion.MoveCancelledRestoreHint': `Це легко скасувати. Перемістіть їх назад до {InstallerFolder}, і все повернеться як було.`,
  'Error.MoveStoppedTitle': `Переміщення зупинено`,
  'Field.NoNamedProduct': `(немає програми)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} відсутніх`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} відсутній`,
  'UpdateCheck.Failed.Unknown.NoLog': `Перевірка не вдалася з невідомої причини. Не вдалося записати журнал збоїв.`,
  'Startup.AdminRightsNeededTitle': `Потрібні права адміністратора`,
  'Startup.AdminRightsNeededBody': `InstallerClean потрібні права адміністратора, щоб бачити всі програми, встановлені на цьому ПК, а його запущено не від імені адміністратора, тож сканування не буде. Нічого не змінено.\n\nЗапустіть InstallerClean знову від імені адміністратора.`,
  'Cli.AdminRightsNeeded': `InstallerClean потрібні права адміністратора, щоб бачити всі програми, встановлені на цьому ПК, а його запущено не від імені адміністратора, тож сканування не буде. Нічого не змінено. Запустіть його знову з командного рядка адміністратора.`,
  'Error.ScanInstallerFolderNotFound': `Windows повідомляє, що {InstallerFolder} на цьому ПК не існує, тому InstallerClean зупинився.`,
  'Error.ScanInstallerFolderListFailed': `Windows повідомив про помилку, коли InstallerClean намагався отримати список файлів у {InstallerFolder}, тому InstallerClean не зміг отримати повний список і зупинився.`,
  'Body.RescanNotFinished.Lead': `До наступного сканування показувати нічого.`,
  'Body.RescanNotFinished.Why': `Сканування, яке виконується після «Перемістити» або «Видалити», не завершилося, тож немає списку, який можна показати. Натисніть «Повторити сканування», щоб знову просканувати {InstallerFolder}.`,
  'Body.RescanNotFinished.Recorded': `Причину зупинки записано до {0}.`,
  'Status.MatchingCount': `{0} з {1}`,
  'Status.WaitingForDrive': `Очікування відповіді від диска {0}...`,
  'Status.WaitingForPath': `Очікування відповіді від {0}...`,
  'Action.StopWaiting': `Продовжити _без очікування`,
  'Automation.StopWaitingForDrive': `Продовжити без очікування, диск {0}`,
  'Automation.StopWaitingForPath': `Продовжити без очікування, {0}`,
  'Status.StopWaitingLeavesAlone': `Будь-який файл, який InstallerClean не може перевірити без нього, буде залишено без змін.`,
  'Automation.WaitingLineWithStopKey': `{0} Натисніть Alt+{1}, щоб продовжити без очікування. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean перестав чекати на диск {0}, тож залишив без змін усі файли, які не міг перевірити без цього диска. Коли він знову відповідатиме нормально, натисніть «Повторити сканування».`,
  'Summary.SourceGivenUp.Path': `InstallerClean перестав чекати на {0}, тож залишив без змін усі файли, які не міг перевірити без цього розташування. Коли доступ знову стане нормальним, натисніть «Повторити сканування».`,
  'Summary.SourcesGivenUp': `InstallerClean перестав чекати на кілька дисків або мережевих ресурсів ({0}), тож залишив без змін усі файли, які не міг перевірити без них. Коли вони знову відповідатимуть нормально, натисніть «Повторити сканування».`,
  'Summary.ScanSignal.Busy': `Коли почалося сканування, Windows Installer був зайнятий, наприклад службою Windows Update або програмою, яку встановлювали чи видаляли, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Коли це завершиться, натисніть «Повторити сканування».`,
  'Summary.ScanSignal.Suspended': `Коли почалося сканування, Windows Installer ще не завершив попереднє встановлення, тож InstallerClean залишив без змін файли, які він не може перевірити, доки воно не завершиться. Перезавантажте Windows. Встановлення, яке чекає на перезавантаження, продовжиться після нього, а InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив.`,
  'Summary.ScanSignal.RenameInCache': `Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож InstallerClean залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.RenameUnresolved': `Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не зміг визначити, які саме, тож залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.AccessRefused': `Windows відмовив InstallerClean у праві перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean не зміг прочитати параметр Windows, який він перевіряє, тож не зміг визначити, чи був зайнятий Windows Installer або чи мав він роботу, що чекала на перезавантаження, коли почалося сканування. InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування. Windows повідомив про помилку: {0} (помилка {1}). InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите.`,
  'Summary.ScanSignal.Other': `Коли почалося сканування, у Windows Installer було щось незавершене, тож InstallerClean залишив без змін файли, які він не може перевірити, доки це не завершиться. Коли це завершиться, натисніть «Повторити сканування».`,
  'Summary.ScanSignal.ClockSetBack': `Під час сканування годинник цього комп'ютера пішов назад або відстав, тож InstallerClean не чіпав файлів, щодо яких не зміг визначити, чи їх щойно додано або змінено. Натисніть «Повторити сканування».`,
  'Display.DriveName': `диск {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean перестав чекати на диск {0}, тож залишив без змін усі файли, які не міг перевірити без цього диска. Коли він почне відповідати нормально, запустіть команду ще раз.`,
  'Cli.SourceGivenUp.Path': `InstallerClean перестав чекати на {0}, тож залишив без змін усі файли, які не міг перевірити без цього розташування. Коли доступ стане нормальним, запустіть команду ще раз.`,
  'Cli.SourcesGivenUp': `InstallerClean перестав чекати на кілька дисків або мережевих ресурсів ({0}), тож залишив без змін усі файли, які не міг перевірити без них. Коли вони почнуть відповідати нормально, запустіть команду ще раз.`,
  'Action.CloseWithoutDonating': `_Закрити без чайових`,
  'Tooltip.Donate': `Насправді за InstallerClean варто було б брати гроші: на нього пішло дуже багато праці. Але я хочу, щоб він залишався безкоштовним і допомагав якомога більшій кількості людей. Ваша підтримка надає всьому цьому сенсу, і я дуже за неї вдячний.`,
  'Cli.DonateAsk': `InstallerClean безкоштовний. Якщо він допоміг, чайові будуть дуже доречні: {0}`,
  'Completion.SendReport': `Надіслати _анонімний звіт`,
  'Completion.ReportPanel.Intro': `Звіт додає ваш результат до [цього графіка] на GitHub, який показує, скільки місця люди звільняють за допомогою InstallerClean. У ньому також є ці технічні відомості, які допомагають мені знаходити помилки:`,
  'Completion.ReportPanel.Freed': `Скільки місця звільнено і скільки файлів переміщено або видалено`,
  'Completion.ReportPanel.Durations': `Скільки тривало сканування, скільки тривала операція «Перемістити» або «Видалити» і чи вона завершилася`,
  'Completion.ReportPanel.LeftAlone': `Скільки файлів залишено без змін і чому`,
  'Completion.ReportPanel.Windows': `Який у вас Windows і яку мову в ньому налаштовано, а також яку версію InstallerClean ви запускали`,
  'Completion.ReportPanel.Errors': `Усе, що пішло не так`,
  'Completion.ReportPanel.ReportId': `Випадковий код, створений для цього звіту, щоб його враховували лише один раз, якщо його надіслано кілька разів`,
  'Completion.ReportPanel.Closing': `Окрім цього коду, кожен із цих пунктів — це число або мітка. Ніщо у звіті не вказує на вас, ваш ПК, ваші файли чи програми, і я ніколи не бачу вашу IP-адресу.`,
  'Automation.ReportInfo': `Що містить звіт`,
  'Automation.Scroll.ReportContents': `Що містить звіт`,
  'Completion.ReportPanel.SeeReport': `Переглянути, що саме надсилається`,
  'Window.Report.Title': `Анонімний звіт`,
  'Window.Report.Unreadable': `InstallerClean не зміг прочитати звіт.`,
  'Automation.Scroll.Waiting': `Очікування диска або мережевого ресурсу`,
  'Completion.RecentChange.Singular': `Залишено без змін один файл ({2}), бо, за даними Windows, він змінився після початку сканування. Якщо щось встановлювалося чи оновлювалося, повторіть сканування, коли це завершиться.`,
  'Completion.RecentChange.Plural': `InstallerClean залишив без змін {0} {1} ({2}), бо, за даними Windows, вони змінилися після початку сканування. Якщо щось встановлювалося чи оновлювалося, повторіть сканування, коли це завершиться.`,
  'UpdateNotice.Available': `Доступна версія InstallerClean {0}. У вас версія {1}.`,
  'UpdateNotice.Download': `Завантажити з GitHub`,
  'Automation.UpdateNotice.Download': `Завантажити з github`,
  'UpdateNotice.Recommended': `Настійно рекомендуємо використовувати найновішу версію.`,
  'UpdateNotice.UpdateNow': `Оновити зараз`,
  'UpdateNotice.Downloading': `Завантаження InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Не вдалося завантажити оновлення.`,
  'UpdateNotice.InstallFailed': `Не вдалося встановити оновлення.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Продовжити без оновлення`,
  'Cli.UpdatePrompt': `Оновити зараз? Настійно рекомендуємо використовувати найновішу версію. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `Т`,
  'Cli.UpdateAnswerNo': `Н`,
  'Cli.UpdateListsOnlyAfterDelete': `Нова версія просканує й покаже список знайденого, нічого не видаляючи. Щоб видалити, потім знову запустіть /d.`,
  'Cli.UpdateListsOnlyAfterMove': `Нова версія просканує й покаже список знайденого, нічого не переміщуючи. Щоб перемістити, потім знову запустіть /m.`,
  'Cli.UpdateRunningInstead': `Натомість команду {0} буде виконано в InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Перед скануванням перевіряє, чи є новіша версія InstallerClean, якщо&#10;тільки параметр «Автоматично перевіряти оновлення» не вимкнено для&#10;облікового запису, від імені якого запущено програму. Якщо її вікно&#10;відкрито на екрані, а введення й виведення не перенаправлено, запитує&#10;перед оновленням і оновлюється, якщо протягом хвилини ніхто не відповів. В&#10;усіх інших випадках, наприклад у запланованій задачі, налаштованій на&#10;запуск незалежно від того, чи хтось увійшов у систему, оновлюється без&#10;запитань. Додайте /noupdate, щоб пропустити перевірку.`,
  'UpdateNotice.Scoop': `Цю копію встановлено через Scoop. Щоб оновити її, закрийте InstallerClean і виконайте:`,
  'UpdateNotice.ScoopGlobal': `Цю копію встановлено через Scoop для всіх користувачів. Щоб оновити її, закрийте InstallerClean, відкрийте термінал від імені адміністратора і виконайте:`,
  'UpdateNotice.CommandCopied': `Скопійовано`,
  'UpdateNotice.CopyFailed': `Не вдалося скопіювати. Виділіть команду й скопіюйте її вручну.`,
  'Automation.UpdateNotice.CopyCommand': `Копіювати команду`,
  'Automation.UpdateNotice.ScoopCommand': `Команда оновлення Scoop`,
  'Cli.UpdateInUse': `InstallerClean використовується, тому зараз не може оновитися.`,
  'Error.FolderWillNotGiveFilesBack': `Ви можете зберігати файли в {0}, але не можете знову їх відкрити, тому InstallerClean не переміщуватиме туди файли.`,
  'UpdateNotice.NeedsNetFramework48': `Для цієї версії потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім відкрийте InstallerClean, щоб виконати оновлення.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} не можна встановити автоматично.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean не може визначити, чи встановила його власна програма встановлення, тому не може оновитися.`,
  'UpdateNotice.DownloadNetFramework48': `Завантажити .NET Framework 4.8 з сайту Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Завантажити .NET Framework 4.8 з сайту Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Для цієї версії потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову запустіть InstallerClean, щоб виконати оновлення.`,
  'Cli.ReportPrompt': `Надіслати анонімний звіт про цей запуск? Його збережено в {0}. Введіть ?, щоб побачити, що в ньому. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `графіка за адресою {0}`,
  'Cli.ReportIntro': `Звіт додає ваш результат до {0}, який показує, скільки місця люди звільняють за допомогою InstallerClean. У ньому також є ці технічні відомості, які допомагають мені знаходити помилки:`,
  'Cli.ReportInFull': `Повний звіт виведено нижче.`,
  'Cli.ReportSent': `Звіт надіслано. Дякую.`,
  'Cli.ReportNotSent': `Звіт не надіслано.`,
  'Cli.ReportCouldNotBeSent': `Не вдалося надіслати звіт. Його збережено в {0}.`,
  'Cli.ReportWaiting': `Надсилається звіт, що чекає на надсилання ще з раннішого запуску.`,
  'Cli.UpdateRunningNewer': `Команду {0} буде виконано в InstallerClean {1}. Після завершення ця версія замінить поточну копію.`,
  'Cli.UpdateNotRun': `Не вдалося запустити новішу версію.`,
  'UpdateNotice.CheckingDownload': `Перевірка завантаженого файлу...`,
  'Cli.MutexLostDelete': `Зупинено після видалення {0} з {1} {2}: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 2 (частково).`,
  'Cli.MutexLostMove': `Зупинено після переміщення {0} з {1} {2} до {3}: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 2 (частково).`,
  'Cli.CoverLostNoWorkDelete': `Зупинено до видалення будь-якого файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 75 (тимчасовий).`,
  'Cli.CoverLostNoWorkMove': `Зупинено до переміщення будь-якого файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 75 (тимчасовий).`,
  'Cli.UpdateNoAnswer': `Відповіді немає вже хвилину, тому InstallerClean оновлюється без запитань, як під час запуску, коли відповідати нікому.`,
  'Cli.ReportNoAnswer': `Відповіді немає вже хвилину.`,
  'Startup.PlantedConfigRefusal': `InstallerClean не запуститься, тому що поруч із ним є файл з назвою {0}, а InstallerClean не постачається з таким файлом. Видаліть цей файл, а потім знову запустіть InstallerClean.\n\n{1}`,
  'Startup.NeedsNetFramework48': `Для InstallerClean потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову відкрийте InstallerClean.`,
  'Cli.NeedsNetFramework48': `Для InstallerClean потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову запустіть InstallerClean.`,
  'Window.Notices.Title': `Повідомлення третіх сторін`,
  'About.Link.Notices': `Повідомлення третіх сторін`,
  'Automation.About.Notices.HelpText': `Показує ліцензії шрифтів, значків і коду, що входять до InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Вивести повідомлення третіх сторін`,
  'Startup.NeedsWindows10Version1607': `Для InstallerClean потрібна Windows 10 версії 1607 або новішої чи Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Скасовано під час надсилання звіту. Він усе одно міг дійти.`,
  'UpdateNotice.WhatsNew': `Що\u00a0нового`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Відкриває випуски InstallerClean на github у вашому браузері, починаючи з найновішого.`,
  'About.Link.WhatsNew': `Що нового в цій версії`,
  'Automation.About.WhatsNew.HelpText': `Відкриває сторінку цієї версії на github у вашому браузері.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer все ще працює: так буває протягом кількох хвилин після встановлення, оновлення або видалення програми, а також увесь час, поки вікно інсталятора залишається відкритим. Доки він не зупиниться, InstallerClean нічого не переміщуватиме й не видалятиме. Закрийте всі відкриті інсталятори, зачекайте кілька хвилин, а потім натисніть «Повторити сканування».`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Помилка: Windows Installer все ще працює: так буває протягом кількох хвилин після встановлення, оновлення або видалення програми, а також увесь час, поки вікно інсталятора залишається відкритим. /m і /d заблоковано, доки він не зупиниться. Спробуйте ще раз за кілька хвилин.`,
  'Error.FileLeftInHand': `Один файл ({0}) опинився не в тій папці. В останню мить InstallerClean побачив, що цей файл треба залишити без змін, але Windows не дозволив повернути файл на місце.\n\nВін має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean спробує повернути його під час наступного сканування, або Ви можете повернути його самі.`,
  'Status.WaitingForInstaller': `Очікування, доки Windows Installer завершить роботу...`,
  'Status.CheckingAgain': `Повторна перевірка решти файлів...`,
  'Error.DeleteStoppedTitle': `Видалення зупинено`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean зупинився, бо записи Windows Installer постійно змінювалися, поки він перевіряв файли; так буває, коли програми встановлюються або оновлюються. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean зупинився, бо Windows не дозволив йому стежити за розділами реєстру, у яких Windows Installer зберігає свої записи, тож він не може визначити, чи змінюються вони під час його роботи. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean не зміг створити потрібну йому папку в {InstallerFolder} (помилка Windows {0}), тож нічого не перемістив і не видалив. Спробуйте ще раз. Якщо це повторюється, будь ласка, повідомте мені про це через «Повідомити про проблему» у вікні «Про програму», вказавши номер помилки.`,
  'Cli.WaitingForInstaller': `Очікування, доки Windows Installer завершить роботу. Коли це станеться, InstallerClean продовжить сам.`,
  'Cli.CheckingAgain': `Повторна перевірка решти файлів.`,
  'Cli.BatchEnded.WaitBoundReached': `Помилка: Windows Installer був зайнятий протягом 30 хвилин, тож InstallerClean зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. Щоб продовжити, запустіть команду ще раз пізніше.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Помилка: записи Windows Installer постійно змінювалися, поки InstallerClean перевіряв файли, що буває, коли програми встановлюються або оновлюються, тож він зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. Спробуйте ще раз, коли встановлення завершаться.`,
  'Cli.BatchEnded.WatchUnavailable': `Помилка: Windows не дозволив InstallerClean стежити за розділами реєстру, у яких Windows Installer зберігає свої записи, тож InstallerClean не може визначити, чи змінюються вони під час його роботи, і він зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Помилка: InstallerClean не зміг створити потрібну йому папку в {InstallerFolder} (помилка Windows {0}), тож нічого не перемістив і не видалив.`,
  'Cli.BatchEnded.AccessRefused': `Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож InstallerClean зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено.`,
  'Status.WaitingForUnfinishedInstall': `Очікування встановлення, яке не завершилося. Якщо нічого не встановлюється, скасуйте й перезавантажте Windows.`,
  'Cli.ScanPutBack.Singular': `Повернено до {InstallerFolder}, де йому й місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила його не в тій папці.`,
  'Cli.ScanPutBack.Plural': `Повернено до {InstallerFolder}, де їм і місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила їх не в тій папці.`,
  'Cli.PutBackPutBack.Singular': `Повернено до {InstallerFolder}, де йому й місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила його не в тій папці.`,
  'Cli.PutBackPutBack.Plural': `Повернено до {InstallerFolder}, де їм і місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила їх не в тій папці.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean потрібні права адміністратора, щоб повернути файли до {InstallerFolder}, а його запущено не від імені адміністратора, тож він нічого не повернув. Нічого не змінено. Запустіть його знову з командного рядка адміністратора.`,
  'Cli.PutBackTooManyArguments': `Помилка: неочікуваний зайвий аргумент «{0}». /putback не приймає інших аргументів.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean не зміг до кінця переглянути власну папку {0} у пошуках файлів, залишених там попередньою операцією «Перемістити» або «Видалити», тож деякі файли можуть і досі перебувати не в тій папці. Усі файли .msi та .msp у ній мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін. InstallerClean повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Summary.LeftInHand.Singular': `Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там.\n\nВін має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі.`,
  'Summary.LeftInHand.Plural': `{2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там.\n\nВони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Cli.ScanLeftInHand.Singular': `Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там. Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі.`,
  'Cli.ScanLeftInHand.Plural': `{2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Cli.PutBackLeftInHand.Singular': `Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там. Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі.`,
  'Cli.PutBackLeftInHand.Plural': `{2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Cli.PutBackNoTurn': `Цей запуск нічого не повернув: інший запуск InstallerClean ще повертав файли до {InstallerFolder}, коли цей перестав на нього чекати.`,
  'Status.WaitingForAPutBack': `Очікування, доки InstallerClean завершить повертати файли після попередньої операції «Перемістити» або «Видалити»...`,
  'Cli.WaitingForAPutBack': `Очікування, доки інший запуск InstallerClean завершить повертати файли до {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Інший запуск InstallerClean ще повертав файли до {InstallerFolder}, тож це сканування продовжилося, не чекаючи, доки він завершиться.`,
  'Error.FileKeptChanging.Singular': `Цей файл постійно змінювався, поки InstallerClean з ним працював, тож його залишено на місці. Спробуйте пізніше.`,
  'Error.FileKeptChanging.Plural': `Ці файли постійно змінювалися, поки InstallerClean з ними працював, тож їх залишено на місці. Спробуйте пізніше.`,
  'Error.SourceIsReparsePoint.Plural': `Ці файли зберігаються особливим чином, а такі InstallerClean не чіпає, тож їх залишено без змін.`,
  'Error.CandidateOutsideCache.Plural': `Ці файли містяться не безпосередньо в папці Windows Installer, тож їх залишено без змін.`,
  'Completion.SpareCopy.Singular': `Ви можете видалити зайву копію файлу інсталятора, яку InstallerClean залишив у вашій папці резервних копій: {0}\nСам файл не переміщено, і він досі міститься в {InstallerFolder}. Windows не дозволив InstallerClean видалити копію.`,
  'Completion.SpareCopy.Plural': `Ви можете видалити зайві копії файлів інсталятора, які InstallerClean залишив у вашій папці резервних копій: {0}\nСамі файли не переміщено, і вони досі містяться в {InstallerFolder}. Windows не дозволив InstallerClean видалити копії.`,
  'Cli.SpareCopy.Singular': `Ви можете видалити зайву копію файлу інсталятора, яку InstallerClean залишив у вашій папці резервних копій: {0}. Сам файл не переміщено, і він досі міститься в {InstallerFolder}. Windows не дозволив InstallerClean видалити копію.`,
  'Cli.SpareCopy.Plural': `Ви можете видалити зайві копії файлів інсталятора, які InstallerClean залишив у вашій папці резервних копій: {0}. Самі файли не переміщено, і вони досі містяться в {InstallerFolder}. Windows не дозволив InstallerClean видалити копії.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean не зміг перемістити цей файл, бо Windows не дозволив йому прибрати з папки резервних копій його власну попередню копію.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean не зміг перемістити ці файли, бо Windows не дозволив йому прибрати з папки резервних копій його власні попередні копії.`,
  'Completion.FollowUpNote': `Це додатковий звіт до першого звіту цього комп'ютера. Під час того першого запуску деякі файли довелося залишити без змін, бо Windows Installer, можливо, був зайнятий або мав завдання, що чекали на перезавантаження. Цей звіт показує, як пройшов сьогоднішній запуск, щоб я міг побачити, чи вдалося цього разу очистити ці файли.`,
  'Completion.ReportPanel.FollowUp': `Скільки файлів ваш перший запуск залишив без змін і чому (лише в рідкісному додатковому звіті)`,
  'Cli.FollowUpReportPrompt': `Надіслати анонімний додатковий звіт до першого звіту цього комп'ютера? Під час того першого запуску деякі файли довелося залишити без змін, бо Windows Installer, можливо, був зайнятий або мав завдання, що чекали на перезавантаження. Цей звіт показує, як пройшов сьогоднішній запуск. Його збережено в {0}. Введіть ?, щоб побачити, що в ньому. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean не зміг до кінця переглянути власну папку {0} у пошуках файлів, залишених там попередньою операцією «Перемістити» або «Видалити», тож деякі файли можуть і досі перебувати не в тій папці. Усі файли .msi та .msp у ній мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін. InstallerClean повторить спробу під час наступного сканування, або Ви можете повернути їх самі.`,
  'Status.WaitingForInstallerService': `Очікування, доки Windows Installer зупиниться...`,
  'Status.InstallerService.StillRunning': `Windows Installer досі працює на цьому комп'ютері. Зазвичай він сам зупиняється за кілька хвилин, і тоді InstallerClean продовжує.`,
  'Status.InstallerService.SetupWindow': `Якщо служба Windows Update встановлює оновлення, дочекайтеся завершення. Якщо відкрито вікно встановлення якоїсь програми, завершіть встановлення або закрийте вікно.`,
  'Status.InstallerService.OrCancel': `Або скасуйте й спробуйте пізніше.`,
  'Status.WaitingSoFar': `Очікування триває вже: {0}`,
  'Cli.WaitingForInstallerService': `Очікування, доки Windows Installer зупиниться. Зазвичай він сам зупиняється за кілька хвилин, і тоді InstallerClean продовжує. Якщо служба Windows Update встановлює оновлення, дочекайтеся завершення. Якщо відкрито вікно встановлення якоїсь програми, завершіть встановлення або закрийте вікно. Або натисніть Ctrl+C, щоб скасувати, і спробуйте пізніше.`,
  'Cli.WaitingForUnfinishedInstall': `Очікування встановлення, яке не завершилося. Якщо нічого не встановлюється, натисніть Ctrl+C і перезавантажте Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean закриється, оновиться, знову відкриється і повторить сканування.`,
  'Error.DestinationLinkRefused': `{0} веде до {1} через посилання, а Windows наразі не дозволяє InstallerClean використовувати такі посилання. Натомість виберіть {1} як папку резервних копій.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} проходить через посилання, а Windows наразі не дозволяє InstallerClean використовувати такі посилання. Закрийте InstallerClean, відкрийте його знову й виберіть папку ще раз або виберіть папку, яка не розташована за посиланням.`,
  'Cli.DestinationLinkRefused': `Не вдається використати {0} як папку резервних копій: вона веде до {1} через посилання, яке Windows наразі не дозволяє InstallerClean використовувати. Натомість використайте {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Не вдається використати {0} як папку резервних копій: вона проходить через посилання, яке Windows наразі не дозволяє InstallerClean використовувати. Запустіть InstallerClean знову або використайте папку, яка не розташована за посиланням.`,
  'Status.SettingsNotRead': `Цього разу InstallerClean не зміг прочитати збережені налаштування, тому папка резервних копій та інші ваші вибори не показано. Закрийте InstallerClean і відкрийте його знову, щоб повернути їх.`,
  'Cli.CoverLostFailedDelete.Singular': `Зупинено без видалення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файл, наведений вище, не вдалося видалити. Запустіть ту саму команду ще раз. Вихід 1 (помилка).`,
  'Cli.CoverLostFailedDelete.Plural': `Зупинено без видалення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файли, наведені вище (разом {0}), не вдалося видалити. Запустіть ту саму команду ще раз. Вихід 1 (помилка).`,
  'Cli.CoverLostFailedMove.Singular': `Зупинено без переміщення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файл, наведений вище, не вдалося перемістити. Запустіть ту саму команду ще раз. Вихід 1 (помилка).`,
  'Cli.CoverLostFailedMove.Plural': `Зупинено без переміщення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файли, наведені вище (разом {0}), не вдалося перемістити. Запустіть ту саму команду ще раз. Вихід 1 (помилка).`,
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

const isMachineCliKey = (k) =>
  k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
let cliMachineRemoved = 0;
text = text.replace(/[^\S\n]*<data name="(Cli\.[^"]*)"[\s\S]*?<\/data>\n?/g,
  (m, name) => { if (isMachineCliKey(name)) { cliMachineRemoved++; return ''; } return m; });

const escRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const notApplied = [];
for (const [key, val] of Object.entries(MAP)) {
  const re = new RegExp('(<data name="' + escRe(key) + '"[^>]*>\\s*<value>)([\\s\\S]*?)(</value>)');
  let applied = false;
  text = text.replace(re, (m, p1, p2, p3) => { applied = true; return p1 + val + p3; });
  if (!applied) notApplied.push(key);
}

const overrideBlock = Object.entries(OVERRIDES)
  .map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`)
  .join('\n');
if (overrideBlock) text = text.replace('</root>', overrideBlock + '\n</root>');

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
