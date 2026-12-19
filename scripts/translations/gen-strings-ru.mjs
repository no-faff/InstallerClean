#!/usr/bin/env node
// Russian (ru) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs; only OUT and the MAP values changed. Works FROM THE
// ENGLISH SOURCE Strings.resx: removes every Cli.* key by name, swaps each
// remaining <value> for its Russian translation, keeps schema/resheaders/
// <comment> children/&#10; entities/Windows-path backslashes/whitespace
// byte-identical to the neutral, writes LF/UTF-8, then self-checks. Run from the
// repo root: node scripts/translations/gen-strings-ru.mjs
//
// MAP escaping (template literals): \\ is one backslash (the paths), \n is a real
// newline (the multi-line values), {0}/{1} are .NET placeholders left verbatim,
// and &#10; is written literally where the neutral uses the XML entity.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = 'src/InstallerClean.Core/Resources/Strings.ru.resx';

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

// Per-language keeps: Russian has a native rendering for every translatable
// token (patch -> исправление, the term Microsoft's own Russian uses for an
// .msp), so nothing beyond KEEP_ENGLISH stays English.
const ALSO_KEEP = [
  // The list separator Russian uses is the one English uses. A punctuation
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

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `О программе`,
  'Window.Registered.Title': `Файлы, оставленные без изменений`,
  'Window.Orphaned.Title': `Ненужные файлы, которые можно безопасно удалить`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `ИСПРАВЛЕНИЯ`,
  'Section.Registered.Details': `СВЕДЕНИЯ О ПРОДУКТЕ`,
  'Section.Backup.Folder': `ПАПКА РЕЗЕРВНЫХ КОПИЙ`,
  'Section.SayThanks': `ПОБЛАГОДАРИТЬ`,

  // Field labels (used in detail panels)
  'Field.Reason': `Причина`,
  'Field.Author': `Автор`,
  'Field.Application': `Приложение`,
  'Field.Title': `Название`,
  'Field.Subject': `Тема`,
  'Field.Keywords': `Ключевые слова`,
  'Field.SigningCertificate': `Сертификат подписи`,
  'Field.FileSize': `Размер файла`,
  'Field.Comment': `Комментарий`,
  'Field.ProductName': `Название продукта`,
  'Field.File': `Файл`,
  'Field.Size': `Размер`,
  'Field.Patches': `Исправления`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(неизвестно)`,
  'Field.PatchesOnly': `(только исправления)`,
  'Field.Missing': `отсутствует`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  // About takes Alt+Р (not the natural Alt+О): О collides with Browse (Обзор) in the
  // results view and with Cancel (Отмена) in the operating view, both co-visible with
  // About, and Cancel must keep its conventional Alt+О, so About is the one that moves.
  'Action.About': `О п_рограмме`,
  'Action.Copy': `Копировать`,
  'Action.Cut': `Вырезать`,
  'Action.Paste': `Вставить`,
  'Action.SelectAll': `Выделить всё`,
  'Action.Browse': `_Обзор...`,
  'Action.Cancel': `_Отмена`,
  'Action.CheckForUpdates': `Проверить о_бновления`,
  'Action.Close': `_Закрыть`,
  'Action.DeletePermanently': `_Удалить безвозвратно`,
  'Action.Done': `_Готово`,
  'Action.Details': `Подробности`,
  'Action.LeaveATip': `_Оставить чаевые`,
  'Action.Donate': `_Оставить чаевые`,
  'Action.DonateSmall': `Оставить чаевые`,
  'Action.LeaveStarOnGitHub': `Поставить з_везду на GitHub`,
  'Action.Licence': `Лицензия Apache 2.0`,
  'Action.Move': `_Переместить`,
  'Action.BackupFolderPlaceholder': `Путь к папке, если вы перемещаете, а не удаляете.`,
  // Rescan takes Alt+в (not the natural Alt+П): П collides with Move (Переместить) in the
  // results view, where Move is the primary action and keeps П.
  'Action.Rescan': `По_вторить сканирование`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Оставить чаевые`,
  'Automation.Donate': `Оставить чаевые`,
  'Automation.DonateSmall': `Оставить чаевые`,
  // The three Cancel names are built on the noun Отмена rather than the verb
  // Отменить, which share only a root: WCAG 2.5.3 (Label in Name) asks that a
  // control's spoken name contain the word drawn on it, so speech input can
  // reach the control by what the user sees. Отмена is what Windows Installer's
  // own Russian puts on that button (msimsg.dll string 18, en-US "Cancel").
  // The alignment is about the WORD and nothing else. Casing is decided
  // separately, by ear, and Automation.CheckForUpdates.HelpText holds the
  // reasoning for the lower-case github that looks like a slip and is not.
  'Automation.CancelOperation': `Отмена операции`,
  'Automation.CancelScan': `Отмена сканирования`,
  'Automation.CancelStartupScan': `Отмена сканирования при запуске`,
  'Automation.Close': `Закрыть`,
  'Automation.CloseWindow': `Закрыть окно`,
  'Automation.CloseResult': `Закрыть результат и вернуться в главное окно`,
  'Automation.LeaveStarOnGitHub.About': `Поставить звезду на github`,
  'Automation.Minimise': `Свернуть`,
  'Automation.ConfirmDelete': `«Удалить безвозвратно» убирает ненужные файлы. «Отмена» закрывает окно, ничего не удаляя.`,
  'Automation.ConfirmMove': `«Переместить» помещает ненужные файлы в выбранную папку назначения. «Отмена» оставляет их на месте.`,
  'Automation.SayThanks': `Поблагодарить`,
  'Automation.CheckForUpdates': `Проверить обновления`,
  'Automation.CheckForUpdates.HelpText': `Проверяет на странице выпусков github, есть ли более новая версия.`,
  'Automation.Licence.HelpText': `Открывает файл лицензии на github.com в вашем браузере.`,
  'Automation.Section.BackupFolder': `Папка резервных копий`,
  'Automation.Section.Patches': `Исправления`,
  'Automation.Section.ProductDetails': `Сведения о продукте`,
  'Automation.BackupFolder': `Папка резервных копий`,
  'Automation.OperationProgress': `Ход операции`,
  'Automation.RescanInstaller': `Сканировать {InstallerFolder} заново`,
  'Automation.ScanningProgress': `Ход сканирования`,
  'Automation.StartupScanProgress': `Ход сканирования при запуске`,
  'Automation.ViewOrphanedFiles': `Подробности, ненужные файлы`,
  'Automation.ViewOrphanedFiles.HelpText': `Доступны для очистки.`,
  'Automation.ViewRegisteredFiles': `Подробности, файлы, оставленные без изменений`,
  'Automation.ViewRegisteredFiles.HelpText': `Список только для чтения.`,
  'Automation.SortStatus.Ascending': `Сортировка по столбцу «{0}», по возрастанию`,
  'Automation.SortStatus.Descending': `Сортировка по столбцу «{0}», по убыванию`,
  'Automation.Scroll.ScanResults': `Результаты сканирования`,
  'Automation.Scroll.ResultDetails': `Сведения о результате`,
  'Automation.Scroll.FileDetails': `Сведения о файле`,
  'Automation.Scroll.DialogBody': `Текст диалогового окна`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Файлы, которые не удалось обработать`,
  'Automation.RegisteredMissingSeeAlso': `Объясняет эту папку и то, как восстановить файл, в README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Любые чаевые очень ценны`,
  'Tooltip.CancellingPending': `Запрошена отмена. InstallerClean ждёт, когда текущий шаг дойдёт до точки остановки. Это может занять несколько секунд при интенсивном вводе-выводе или обращении к базе данных MSI.`,
  'Tooltip.Close': `Закрыть`,
  'Tooltip.LeaveStarOnGitHub.About': `Звезда помогает другим найти InstallerClean`,
  'Tooltip.Minimise': `Свернуть`,
  'Tooltip.Move': `Перемещает ненужные файлы в папку резервных копий`,
  'Tooltip.MoveNeedsDestination': `Перемещает ненужные файлы в папку резервных копий. Вы выберете её следующим шагом.`,
  'Tooltip.Delete': `Безвозвратно удаляет ненужные файлы. Воспользуйтесь «Переместить», если хотите сначала убедиться, что всё в порядке.`,
  'Tooltip.SigningCertificate': `Имя субъекта из встроенного сертификата Authenticode. Цепочка не проверялась.`,

  // Body copy
  'Body.MainExplanation.Lead': `Любые ненужные файлы ниже можно безопасно удалить.`,
  'Body.MainExplanation.Why': `Они лежат в {InstallerFolder}. InstallerClean спрашивает Windows о каждой установленной программе: файл попадает в список тех, которые можно безопасно удалить, когда его не заявляет ни одна программа ({0}) или когда его заменило более новое исправление и ни одна программа не смогла бы к нему откатиться ({1}).`,
  'Body.MainExplanation.Action': `Переместите их в выбранную вами папку резервных копий, а затем удалите эту папку, когда убедитесь, что ваши программы по-прежнему обновляются и удаляются как обычно. Возвращение их в {InstallerFolder} восстанавливает всё. Или удалите их безвозвратно прямо сейчас.`,
  'Body.PendingReboot.MsiExecuteMutex': `Сейчас что-то использует Windows Installer, например Центр обновления Windows или программа, которую устанавливают или удаляют. «Переместить» и «Удалить» приостановлены на это время, поэтому InstallerClean не будет трогать {InstallerFolder}, пока это не закончится. Затем повторите сканирование, и они вернутся.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows отказал InstallerClean в праве проверить, занят ли Windows Installer, поэтому «Переместить» и «Удалить» приостановлены, а InstallerClean не будет трогать {InstallerFolder}. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите. Если Windows по-прежнему отказывает, это не та машина, которую InstallerClean может очистить.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean не смог проверить, занят ли Windows Installer, поэтому «Переместить» и «Удалить» приостановлены, а InstallerClean не будет трогать {InstallerFolder}. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите. Если проверить по-прежнему не удаётся, это не та машина, которую InstallerClean может очистить.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean не смог проверить, занят ли Windows Installer, потому что Windows выдал ошибку: {0} (ошибка {1}). «Переместить» и «Удалить» приостановлены, а InstallerClean не будет трогать {InstallerFolder}. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите. Если проверить по-прежнему не удаётся, это не та машина, которую InstallerClean может очистить.`,
  'Body.PendingReboot.InstallerInProgress': `Windows Installer не завершил предыдущую установку, поэтому «Переместить» и «Удалить» приостановлены, а InstallerClean не будет трогать {InstallerFolder}. Перезагрузите Windows. Установка, ожидающая перезагрузки, продолжится после неё, а InstallerClean проверит снова, когда вы в следующий раз его запустите. Если это сообщение появится снова, ещё раз запустите установщик программы, которую устанавливали или удаляли, и Windows Installer предложит отменить изменения, сделанные установкой, которую он не завершил.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows ожидает следующей перезагрузки, чтобы внести изменение в {InstallerFolder}, поэтому «Переместить» и «Удалить» приостановлены. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Body.NoFileSelected': `Выберите файл, чтобы посмотреть сведения.`,
  'Body.NoProductSelected': `Выберите продукт, чтобы посмотреть сведения.`,
  'Body.NoMetadata': `Метаданные недоступны.`,
  'Body.RegisteredMissingFromDisk': `Этот установочный файл отсутствует. Сейчас это не доставляет хлопот и не будет доставлять до того дня, когда вы попробуете обновить или удалить программу, которой он принадлежит. Тогда этот шаг может не выполниться, потому что Windows ищет этот файл и не находит его.\n\nЧтобы вернуть его, вам нужен установщик той версии, которая у вас уже есть, от изготовителя программы. Более новая версия не подойдёт: ей пришлось бы сначала удалить ту, что у вас есть, а именно этому шагу и нужен этот файл. Удалить сначала тоже не получится, по той же причине. Открыть установщик обычным способом тоже не поможет. Нужные шаги описаны в README. Они должны вернуть файл и оставить ваши настройки нетронутыми, но Microsoft этого не гарантирует.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [объясняет эту папку] и то, как восстановить файл, словами самой Microsoft.`,
  'Body.NoPatches': `(нет)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Бесхозный`,
  'Reason.Superseded': `Замещённый`,
  'Reason.Obsoleted': `Устаревший`,

  // Status / progress text
  'Status.Scanning': `Сканирование...`,
  'Status.Cancelling': `Отмена...`,
  'Status.StartingScan': `Запуск сканирования...`,
  'Status.QueryingApi': `Запрос к Windows об установленном ПО...`,
  'Status.ScanningCache': `Сканирование папки кэша установки...`,
  'Status.CheckingRegistry': `Проверка реестра на дополнительные пакеты...`,
  'Status.RegisteredPackagesFound': `Сопоставление файлов с установленными программами...`,
  'Status.CheckingRemaining': `Проверка остальных файлов...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Сканирование завершено ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Найдено {0} {1} для безопасного удаления.`,
  'Status.PreparingDestination': `Подготовка папки назначения...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Перемещение ненужных файлов...`,
  'Status.Deleting': `Удаление ненужных файлов...`,
  'Status.MoveCancelled.Partial': `Перемещение отменено. Обработано {0}/{1} {2}.`,
  'Status.DeleteCancelled.Partial': `Удаление отменено. Обработано {0}/{1} {2}.`,
  'Status.MoveFailed': `{0}. Подробности в {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Не удалось записать журнал сбоев.`,
  'Status.DeleteFailed': `{0}. Подробности в {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Не удалось записать журнал сбоев.`,
  'Status.ScanAccessDenied': `Доступ запрещён. Windows отклонил сканирование.`,
  'Status.ScanStopped': `Сканирование остановлено.`,
  'Status.ScanCancelled': `Сканирование отменено.`,
  'Status.Ready': `Готово`,
  'Status.ScanFailedDetails': `Сбой сканирования ({0}). Подробности в {1}.`,
  'Status.ScanFailedDetails.NoLog': `Сбой сканирования ({0}). Не удалось записать журнал сбоев.`,

  // Completion screen
  'Completion.AllClean': `Всё чисто`,
  'Completion.NothingToCleanUp': `В {InstallerFolder} нечего очищать`,
  'Completion.NothingToCleanUpReceipt': `Просканировано {0} {1} за {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `Освобождено {0}`,
  'Completion.Moved': `Перемещено {0}`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Ничего не перемещено`,
  'Completion.NothingDeleted': `Ничего не удалено`,
  'Completion.FailedCount.Singular': `Не удалось переместить {0} файл.`,
  'Completion.FailedCount.Plural': `Не удалось переместить {0} файлов.`,
  'Completion.FailedCountDelete.Singular': `Не удалось удалить {0} файл.`,
  'Completion.FailedCountDelete.Plural': `Не удалось удалить {0} файлов.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `Перемещено {0} {1} в: {2}`,
  'Completion.MoveSummary.Plural': `Перемещено {0} {1} в: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `Безвозвратно удалён {0} {1}`,
  'Completion.PermanentDeleteSummary.Plural': `Безвозвратно удалено {0} {1}`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} файл оставлен без изменений`,
  'Summary.RegisteredStillUsed.Plural': `{0} файлов оставлено без изменений`,
  'Summary.OrphanedToCleanUp.Singular': `{0} ненужный файл для очистки`,
  'Summary.OrphanedToCleanUp.Plural': `{0} ненужных файлов для очистки`,
  'Summary.MissingFromDisk.Singular': `У Windows есть запись о {0} файле, которого нет в {InstallerFolder}: {1}. В повседневной работе это не мешает, но обновление или удаление этой программы может не выполниться. Откройте «Подробности», чтобы узнать, что делать.`,
  'Summary.MissingFromDisk.Plural': `У Windows есть записи о {0} файлах, которых нет в {InstallerFolder}: {1}. В повседневной работе это не мешает, но обновление или удаление этих программ может не выполниться. Откройте «Подробности», чтобы узнать, что делать.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `ещё {0} программа`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `ещё {0} программ`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} файл, для которого в записях не названа программа`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} файлов, для которых в записях не названа программа`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0}/{1} {2}`,

  // OrphanedWindow: by-cause tally. 0/1/2 = orphaned/superseded/obsoleted counts,
  // 3 = size. Reason.* stems in the genitive-plural elliptical form (invariant across
  // counts, so one flat form serves all). RegisteredWindow split into Singular/Plural
  // (0 = count, 1 = size); Russian adds .Few in OVERRIDES, and .Plural serves CLDR
  // Many (ru integers never resolve to Other), so no .Many key, matching the GUI's
  // Summary.RegisteredStillUsed shape.
  'Summary.OrphanedWindow': `{0} {1} для очистки ({2})`,
  'Summary.RegisteredWindow.Singular': `{0} файл оставлен без изменений ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} файлов оставлено без изменений ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Переместить {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Удалить {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Доступ запрещён`,
  'Error.AdminRequiredBody': `Windows отказал InstallerClean в доступе, поэтому работа была остановлена. Ничего не было удалено.\n\nInstallerClean уже был запущен от имени администратора, поэтому повторный запуск таким же образом не поможет. Windows не сообщает ничего больше о том, что именно отказало в доступе, поэтому пробовать что-то конкретное бессмысленно.`,
  'Error.StoppedTitle': `InstallerClean остановился`,
  'Error.ScanFailedTitle': `Сбой сканирования`,
  'Error.NothingRemoved': `Ничего не было удалено.`,
  'Error.NothingOfferedNothingRemoved': `Ни один файл не включён в список тех, которые можно безопасно удалить, и ничего не убрано.`,
  'Error.InstallerDbEmpty': `Некоторые записи Windows Installer на этом компьютере не удалось прочитать, поэтому InstallerClean не может определить, какие файлы в {InstallerFolder} всё ещё нужны, и остановился.`,
  'Error.MsiAccessDenied': `Windows Installer не позволил InstallerClean перечислить установленное. InstallerClean уже был запущен от имени администратора, поэтому повторный запуск от имени администратора ничего не изменит. Без этого списка невозможно безопасно определить, какие кэшированные файлы ещё нужны, поэтому InstallerClean остановился.`,
  'Error.MsiNonSuccess': `Windows Installer не смог предоставить InstallerClean читаемый список установленных программ: он прочитал {1} {2}, а затем одна запись вернулась нечитаемой (код ошибки {0}). Вместо того чтобы работать с прочитанным лишь частично списком, InstallerClean остановился.`,
  'Error.InvalidDestinationTitle': `Недопустимая папка назначения`,
  'Error.DestinationWriteFailedTitle': `Не удалось использовать эту папку резервных копий`,
  'Error.MoveFailedTitle': `Сбой перемещения`,
  'Error.DeleteFailedTitle': `Сбой удаления`,
  'Error.SettingNotSavedTitle': `Настройка не сохранена`,
  'Error.SettingNotSavedBody': `Не удалось сохранить изменение. При следующем запуске InstallerClean вернётся к прежней настройке.`,
  'Error.LanguageNotChangedBody': `Язык не был изменён, потому что InstallerClean не удалось сохранить настройку.`,
  'Error.DestinationInsideInstaller': `Папка назначения не может находиться внутри папки Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `Назначение {0} разрешается внутри системной папки Windows. Выберите путь вне %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% и %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Недостаточно места`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `В {0} не хватает места\n\nТребуется: {1}\nДоступно: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `У вас нет прав на запись в {0}.\nПопробуйте папку в своём профиле пользователя или на диске, которым владеете.`,
  'Error.PathTooLong': `Путь {0} слишком длинный для Windows. Выберите путь покороче.`,
  'Error.DestinationMissing': `Папка {0} не существует, и её не удалось создать. Проверьте букву диска или сетевой путь.`,
  'Error.IOWriteDestination': `Windows не может выполнить запись в {0}.\nПодробности в {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows не может выполнить запись в {0}. Не удалось записать журнал сбоев.`,
  'Error.WriteDestination': `Не удаётся выполнить запись в {0}.\nПодробности в {1}.`,
  'Error.WriteDestination.NoLog': `Не удаётся выполнить запись в {0}. Не удалось записать журнал сбоев.`,
  'Error.MissingSourceFile': `Файл больше не существует.`,
  'Error.SourceIsReparsePoint.Singular': `Этот файл хранится особым образом, и InstallerClean такие не трогает, поэтому он оставлен без изменений.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows отказал InstallerClean в доступе, поэтому этот файл оставлен на месте.`,
  'Error.AccessDenied.Plural': `Windows отказал InstallerClean в доступе, поэтому эти файлы оставлены на месте.`,
  'Error.FileInUse.Singular': `Этот файл использует другая программа, поэтому он оставлен на месте. Попробуйте позже.`,
  'Error.FileInUse.Plural': `Эти файлы использует другая программа, поэтому они оставлены на месте. Попробуйте позже.`,
  'Error.IOFailure.Singular': `Не удалось прочитать или записать этот файл, поэтому он оставлен на месте.`,
  'Error.IOFailure.Plural': `Не удалось прочитать или записать эти файлы, поэтому они оставлены на месте.`,
  'Error.UnknownError.Singular': `С этим файлом произошло что-то непредвиденное, поэтому он оставлен на месте.`,
  'Error.UnknownError.Plural': `С этими файлами произошло что-то непредвиденное, поэтому они оставлены на месте.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Перемещение файлов в папку Windows Installer отклонено (назначение: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Папка резервных копий должна быть полным путём к папке, начинающимся с буквы диска или сетевого ресурса (например, D:\\Backup или \\\\server\\backup). InstallerClean не может использовать этот: {0}`,
  'BrowserLaunch.FailedTitle': `Не удалось открыть браузер`,
  'UpdateCheck.Title': `Проверка обновлений`,
  'UpdateCheck.Status.Checking': `Проверка...`,
  'UpdateCheck.Status.UpToDate': `Установлена последняя версия.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Не удалось подключиться к GitHub. Проверьте подключение к интернету и повторите попытку.`,
  'UpdateCheck.Failed.ServerError': `Проверка обновлений получила ошибку вместо страницы выпусков GitHub. Повторите попытку позже или откройте [страницу выпусков] в браузере.`,
  'UpdateCheck.Failed.ResponseParseError': `Проверка обновлений не смогла определить по ответу GitHub, какая версия самая новая. Повторите попытку позже или откройте [страницу выпусков] в браузере.`,
  'UpdateCheck.Failed.Timeout': `Время ожидания проверки истекло. Возможно, соединение с GitHub медленное; повторите попытку.`,
  'UpdateCheck.Failed.Unknown': `Проверка не удалась по неизвестной причине. Подробности в {0}, если нужно сообщить об этом.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Ссылка в буфере обмена, так что вы можете вставить её сами:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean также не смог скопировать ссылку в буфер обмена, вот она:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean больше не смог подтвердить папку резервных копий и остановился. Проверьте {0}, затем «Повторить сканирование» и попробуйте снова.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Не удаётся выполнить запись в {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Файл с именем «{0}» уже есть в папке резервных копий.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Уже запущен.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Произошла непредвиденная ошибка, и InstallerClean необходимо закрыть.\n\n{0}\n\nПодробности записаны в:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Произошла непредвиденная ошибка, и InstallerClean необходимо закрыть.\n\n{0}\n\nНе удалось записать журнал сбоев.`,
  'Startup.ErrorTitle': `Ошибка запуска`,
  'Startup.FailedToStart': `Не удалось запустить ({0}). Подробности записаны в:\n{1}`,
  'Startup.FailedToStart.NoLog': `Не удалось запустить ({0}). Не удалось записать журнал сбоев.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Выберите папку назначения для перемещённых файлов`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Версия {0}`,
  'Plural.File.Singular': `файл`,
  'Plural.File.Plural': `файлов`,
  'Plural.Error.Singular': `ошибка`,
  'Plural.Error.Plural': `ошибок`,
  'Plural.Package.Singular': `пакет`,
  'Plural.Package.Plural': `пакетов`,
  'Plural.Product.Singular': `продукт`,
  'Plural.Product.Plural': `продуктов`,
  'Plural.Patch.Singular': `исправление`,
  'Plural.Patch.Plural': `исправлений`,
  'Display.Size.TB': `{0} ТБ`,
  'Display.Size.GB': `{0} ГБ`,
  'Display.Size.MB': `{0} МБ`,
  'Display.Size.KB': `{0} КБ`,
  'Display.Size.B': `{0} Б`,
  'Display.Elapsed.Ms': `{0:F0} мс`,
  'Display.Elapsed.S': `{0:F1} с`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` и `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `меньше секунды`,
  'Display.ElapsedLong.Seconds': `{0:F1} секунды`,
  'CrashLog.PrivacyHeader': `# crash.log собирает необработанные исключения InstallerClean.\n# При повышенных правах сообщения исключений платформы могут\n# содержать пути к файлам текущего сеанса (в том числе профили\n# других пользователей, перечисленные запросами Windows Installer).\n# Сообщения о сетевых сбоях при проверке обновлений или отправке\n# журнала результатов могут содержать URL назначения и разрешённый\n# IP-адрес или адрес прокси. Записи о нечитаемых записях Windows\n# Installer могут содержать SID учётной записи Windows\n# (S-1-5-21-...) и коды продуктов установленного ПО.\n# Удалите все три вида сведений, прежде чем прикладывать этот файл\n# к публичному сообщению об ошибке.\n`,
  'Tooltip.ChangeLanguage': `Изменить язык. Программа перезапустится.`,
  'Automation.ChangeLanguage': `Изменить язык`,
  'Automation.ChangeLanguage.HelpText': `Программа перезапустится.`,
  'Body.NotScanned.Lead': `Пока ничего не просканировано.`,
  'Body.NotScanned.Why': `Нажмите «Повторить сканирование», чтобы просмотреть {InstallerFolder} в поисках файлов установщика, которые больше не нужны ни одной программе.`,
  'Confirm.MoveSameDrive': `Эта папка на том же диске, поэтому место не вернётся, пока вы её не удалите. Выберите папку на другом диске, если хотите получить место сразу.`,
  'Error.ScanCorrelationFailed': `InstallerClean не смог сопоставить записи Windows Installer с содержимым {InstallerFolder}. Почти ничего из того, на что указывают записи, там нет, и почти ничто из того, что там есть, не названо ни одной записью, поэтому ни про один файл не удалось показать, что он не нужен.`,
  'Error.CandidateOutsideCache.Singular': `Этот файл не находится непосредственно в папке Windows Installer, поэтому он оставлен без изменений.`,
  'Completion.MoveCancelledSummary': `Перемещено {0}/{1} {2} в {3} до отмены.`,
  'Completion.PermanentDeleteCancelledSummary': `Удалено безвозвратно {0}/{1} {2} до отмены.`,
  'Body.PendingReboot.Lead': `Эти файлы сейчас нельзя очистить.`,
  'Error.ScanRecordsUnreadable': `InstallerClean не смог прочитать достаточно записей Windows Installer, чтобы точно знать, что ещё нужно: список установленных программ вернулся неполным, а чтение тех же записей напрямую из реестра тоже привело к ошибкам. Файл мог выглядеть бесхозным лишь потому, что запись, которая его называет, оказалась одной из нечитаемых, поэтому InstallerClean остановился.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer так и не сообщил о конце списка установленных программ: InstallerClean прочитал {2} {3}, а затем прекратил попытки после {0} записей (последний код ошибки {1}). Списку без конца доверять нельзя, поэтому InstallerClean остановился.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer так и не сообщил о конце списка исправлений одной программы: InstallerClean прочитал {2} {3}, а затем прекратил попытки после {0} записей (последний код ошибки {1}). Списку без конца доверять нельзя, поэтому InstallerClean остановился.`,
  'Completion.DonateAsk': `Любые чаевые очень ценны`,
  'About.Link.Guide': `Руководство и частые вопросы`,
  'About.Link.ReportProblem': `Сообщить о проблеме`,
  'About.AutoUpdateCheck': `Автоматически проверять обновления`,
  'Automation.About.Guide.HelpText': `Открывает readme на github в вашем браузере.`,
  'Automation.About.ReportProblem.HelpText': `Открывает список проблем (Issues) на github.com в вашем браузере.`,
  'Automation.AutoUpdateCheck.HelpText': `Если флажок установлен, InstallerClean при запуске проверяет на github наличие более новой версии.`,
  'Tooltip.MoveSameDrive': `Перемещает ненужные файлы в папку резервных копий. Она на том же диске, поэтому место освободится только после того, как вы удалите эту папку.`,
  'Confirm.DeletePermanently.Singular': `Этот файл будет удалён безвозвратно. Это безопасно, но если хотите резервную копию, воспользуйтесь «Переместить».`,
  'Confirm.DeletePermanently.Plural': `Эти файлы будут удалены безвозвратно. Это безопасно, но если хотите резервную копию, воспользуйтесь «Переместить».`,
  'Error.ScanCacheRootUnresolved': `InstallerClean не смог получить от Windows настоящий путь к {InstallerFolder}, поэтому ни про один файл не удалось показать, что он находится внутри, и ни один не был включён в список тех, которые можно безопасно удалить. Это сканирование ничего не нашло из-за неудачи этой проверки, а не потому, что папка чиста.`,
  'Automation.Scroll.ProductDetails': `Сведения о продукте`,
  'Body.PendingReboot.Other': `У Windows Installer есть что-то незавершённое, поэтому «Переместить» и «Удалить» приостановлены, а InstallerClean не будет трогать {InstallerFolder}. Когда это разрешится, повторите сканирование, и они вернутся.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean не смог сопоставить записи Windows Installer с содержимым {InstallerFolder}. В папке есть файлы, но ни одна запись не указывает ни на что внутри неё, поэтому ни про один файл не удалось показать, что он не нужен.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean не может просканировать {InstallerFolder} на этом ПК. Windows сообщает, что эта папка находится в {0}, а InstallerClean сканирует папку Installer, только если Windows указывает для неё её собственный путь.`,
  'Completion.NothingOffered': `Ни один файл нельзя удалить`,
  'Completion.HeldBack.Singular': `Оставлен без изменений {0} файл. Сканирование включило его в список файлов, которые можно безопасно удалить, но окончательная проверка перед перемещением или удалением не смогла это подтвердить.`,
  'Completion.HeldBack.Plural': `Оставлено без изменений {0} файлов. Сканирование включило их в список файлов, которые можно безопасно удалить, но окончательная проверка перед перемещением или удалением не смогла это подтвердить.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows ожидает следующей перезагрузки, чтобы изменить какие-то файлы, и InstallerClean не может определить, какие именно, поэтому не может исключить, что они в {InstallerFolder}. «Переместить» и «Удалить» приостановлены. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Completion.MoveRestoreHint': `Удалите эту папку, когда убедитесь, что всё в порядке.`,
  'Completion.MoveRestoreHintSameDrive': `Удалите эту папку, когда убедитесь, что всё в порядке. Только после этого место действительно освободится.`,
  'Confirm.MoveDestination.Singular': `Этот файл будет перемещён в:`,
  'Confirm.MoveDestination.Plural': `Эти файлы будут перемещены в:`,
  'Error.ScanStoppedDetails': `Это также записывается в {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean не смог прочитать один из параметров Windows, которые проверяет перед тем, как трогать {InstallerFolder}, поэтому не может определить, занят ли Windows Installer или есть ли у него работа, ожидающая перезагрузки. «Переместить» и «Удалить» приостановлены. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите. Если параметр по-прежнему не читается, это не та машина, которую InstallerClean может очистить.`,
  'Completion.MoveCancelledRestoreHint': `Это легко отменить. Переместите их обратно в {InstallerFolder}, и всё вернётся как было.`,
  'Error.MoveStoppedTitle': `Перемещение остановлено`,
  'Field.NoNamedProduct': `(нет программы)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} отсутствуют`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} отсутствует`,
  'UpdateCheck.Failed.Unknown.NoLog': `Проверка не удалась по неизвестной причине. Не удалось записать журнал сбоев.`,
  'Startup.AdminRightsNeededTitle': `Нужны права администратора`,
  'Startup.AdminRightsNeededBody': `InstallerClean нужны права администратора, чтобы видеть все программы, установленные на этом ПК, а он запущен не от имени администратора, поэтому сканировать не будет. Ничего не изменено.\n\nЗапустите InstallerClean снова от имени администратора.`,
  'Error.ScanInstallerFolderNotFound': `Windows сообщает, что {InstallerFolder} на этом ПК не существует, поэтому InstallerClean остановился.`,
  'Error.ScanInstallerFolderListFailed': `Windows сообщил об ошибке, когда InstallerClean попытался получить список файлов в {InstallerFolder}, поэтому InstallerClean не смог получить полный список и остановился.`,
  'Body.RescanNotFinished.Lead': `До следующего сканирования показывать нечего.`,
  'Body.RescanNotFinished.Why': `Сканирование, которое выполняется после «Переместить» или «Удалить», не завершилось, поэтому нет списка, который можно показать. Нажмите «Повторить сканирование», чтобы снова просканировать {InstallerFolder}.`,
  'Body.RescanNotFinished.Recorded': `Причина остановки записана в {0}.`,
  'Status.MatchingCount': `{0}/{1}`,
  'Status.WaitingForDrive': `Ожидание ответа от диска {0}...`,
  'Status.WaitingForPath': `Ожидание ответа от {0}...`,
  'Action.StopWaiting': `Продолжить _без ожидания`,
  'Automation.StopWaitingForDrive': `Продолжить без ожидания, диск {0}`,
  'Automation.StopWaitingForPath': `Продолжить без ожидания, {0}`,
  'Status.StopWaitingLeavesAlone': `Любой файл, который InstallerClean не может проверить без него, будет оставлен без изменений.`,
  'Automation.WaitingLineWithStopKey': `{0} Нажмите Alt+{1}, чтобы продолжить без ожидания. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean перестал ждать диск {0}, поэтому оставил без изменений все файлы, которые не мог проверить без этого диска. Когда он снова будет отвечать нормально, нажмите «Повторить сканирование».`,
  'Summary.SourceGivenUp.Path': `InstallerClean перестал ждать {0}, поэтому оставил без изменений все файлы, которые не мог проверить без этого расположения. Когда доступ снова станет нормальным, нажмите «Повторить сканирование».`,
  'Summary.SourcesGivenUp': `InstallerClean перестал ждать несколько дисков или сетевых ресурсов ({0}), поэтому оставил без изменений все файлы, которые не мог проверить без них. Когда они снова будут отвечать нормально, нажмите «Повторить сканирование».`,
  'Summary.ScanSignal.Busy': `Когда началось сканирование, Windows Installer был занят, например Центром обновления Windows или программой, которую устанавливали или удаляли, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Когда это закончится, нажмите «Повторить сканирование».`,
  'Summary.ScanSignal.Suspended': `Когда началось сканирование, Windows Installer ещё не завершил предыдущую установку, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока она не завершится. Перезагрузите Windows. Установка, ожидающая перезагрузки, продолжится после неё, а InstallerClean проверит снова, когда вы в следующий раз его запустите. Если это сообщение появится снова, ещё раз запустите установщик программы, которую устанавливали или удаляли, и Windows Installer предложит отменить изменения, сделанные установкой, которую он не завершил.`,
  'Summary.ScanSignal.RenameInCache': `Когда началось сканирование, Windows ожидал следующей перезагрузки, чтобы внести изменение в {InstallerFolder}, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока это изменение не будет внесено. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.RenameUnresolved': `Когда началось сканирование, Windows ожидал следующей перезагрузки, чтобы изменить какие-то файлы, и InstallerClean не смог определить, какие именно, поэтому оставил без изменений файлы, которые он не может проверить, пока это изменение не будет внесено. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.AccessRefused': `Windows отказал InstallerClean в праве проверить, был ли занят Windows Installer, когда началось сканирование, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean не смог прочитать параметр Windows, который он проверяет, поэтому не смог определить, был ли занят Windows Installer или была ли у него работа, ожидающая перезагрузки, когда началось сканирование. InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean не смог проверить, был ли занят Windows Installer, когда началось сканирование, поэтому оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean не смог проверить, был ли занят Windows Installer, когда началось сканирование. Windows выдал ошибку: {0} (ошибка {1}). InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows. InstallerClean проверит снова, когда вы в следующий раз его запустите.`,
  'Summary.ScanSignal.Other': `Когда началось сканирование, у Windows Installer было что-то незавершённое, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока это не завершится. Когда это закончится, нажмите «Повторить сканирование».`,
  'Summary.ScanSignal.ClockSetBack': `Во время сканирования часы этого компьютера ушли назад или отстали, поэтому InstallerClean не тронул файлы, о которых не смог определить, были ли они только что добавлены или изменены. Нажмите «Повторить сканирование».`,
  'Display.DriveName': `диск {0}`,
  'Action.CloseWithoutDonating': `_Закрыть без чаевых`,
  'Tooltip.Donate': `Вообще-то за InstallerClean стоило бы брать деньги: на него ушло огромное количество труда. Но я хочу, чтобы он оставался бесплатным и помогал как можно большему числу людей. Ваша поддержка придаёт всему этому смысл, и я очень за неё благодарен.`,
  'Completion.SendReport': `Отправить _анонимный отчёт`,
  'Completion.ReportPanel.Intro': `Отчёт добавляет ваш результат в [этот график] на GitHub, который показывает, сколько места люди освобождают с помощью InstallerClean. В нём есть и эти технические сведения, которые помогают мне находить ошибки:`,
  'Completion.ReportPanel.Freed': `Сколько места освобождено и сколько файлов перемещено или удалено`,
  'Completion.ReportPanel.Durations': `Сколько длилось сканирование, сколько длилась операция «Переместить» или «Удалить» и завершилась ли она`,
  'Completion.ReportPanel.LeftAlone': `Сколько файлов оставлено без изменений и почему`,
  'Completion.ReportPanel.Windows': `Какой у вас Windows и какой язык в нём установлен, а также какую версию InstallerClean вы запускали`,
  'Completion.ReportPanel.Errors': `Всё, что пошло не так`,
  'Completion.ReportPanel.ReportId': `Случайный код, созданный для этого отчёта, чтобы он учитывался только один раз, если будет отправлен несколько раз`,
  'Completion.ReportPanel.Closing': `Кроме этого кода, каждый из этих пунктов — число или метка. Ничто в отчёте не указывает на вас, ваш ПК, ваши файлы или программы, и я никогда не вижу ваш IP-адрес.`,
  'Automation.ReportInfo': `Что содержит отчёт`,
  'Automation.Scroll.ReportContents': `Что содержит отчёт`,
  'Completion.ReportPanel.SeeReport': `Посмотреть, что именно отправляется`,
  'Window.Report.Title': `Анонимный отчёт`,
  'Window.Report.Unreadable': `InstallerClean не смог прочитать отчёт.`,
  'Automation.Scroll.Waiting': `Ожидание диска или сетевого ресурса`,
  'Completion.RecentChange.Singular': `Один файл ({2}) оставлен без изменений, потому что, по данным Windows, он изменился после начала сканирования. Если что-то устанавливалось или обновлялось, повторите сканирование, когда это закончится.`,
  'Completion.RecentChange.Plural': `InstallerClean оставил без изменений {0} {1} ({2}), потому что, по данным Windows, они изменились после начала сканирования. Если что-то устанавливалось или обновлялось, повторите сканирование, когда это закончится.`,
  'UpdateNotice.Available': `Доступна версия InstallerClean {0}. У вас версия {1}.`,
  'UpdateNotice.Download': `Скачать с GitHub`,
  'Automation.UpdateNotice.Download': `Скачать с github`,
  'UpdateNotice.Recommended': `Настоятельно рекомендуется использовать последнюю версию.`,
  'UpdateNotice.UpdateNow': `Обновить сейчас`,
  'UpdateNotice.Downloading': `Скачивание InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Не удалось скачать обновление.`,
  'UpdateNotice.InstallFailed': `Не удалось установить обновление.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Продолжить без обновления`,
  'UpdateNotice.Scoop': `Эта копия установлена через Scoop. Чтобы обновить её, закройте InstallerClean и выполните:`,
  'UpdateNotice.ScoopGlobal': `Эта копия установлена через Scoop для всех пользователей. Чтобы обновить её, закройте InstallerClean, откройте терминал от имени администратора и выполните:`,
  'UpdateNotice.CommandCopied': `Скопировано`,
  'UpdateNotice.CopyFailed': `Не удалось скопировать. Выделите команду и скопируйте её вручную.`,
  'Automation.UpdateNotice.CopyCommand': `Копировать команду`,
  'Automation.UpdateNotice.ScoopCommand': `Команда обновления Scoop`,
  'Error.FolderWillNotGiveFilesBack': `Вы можете сохранять файлы в {0}, но не можете снова открыть их, поэтому InstallerClean не будет перемещать туда файлы.`,
  'UpdateNotice.NeedsNetFramework48': `Для этой версии нужен .NET Framework 4.8. Установите его с сайта Microsoft, перезагрузите компьютер, а затем откройте InstallerClean, чтобы выполнить обновление.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} не может быть установлен автоматически.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean не может определить, установлен ли он своим установщиком, поэтому не может обновиться.`,
  'UpdateNotice.DownloadNetFramework48': `Скачать .NET Framework 4.8 с сайта Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Скачать .NET Framework 4.8 с сайта Microsoft`,
  'UpdateNotice.CheckingDownload': `Проверка скачанного файла...`,
  'Startup.PlantedConfigRefusal': `InstallerClean не запустится, потому что рядом с ним находится файл с именем {0}, а InstallerClean не поставляется с таким файлом. Удалите этот файл, а затем снова запустите InstallerClean.\n\n{1}`,
  'Startup.NeedsNetFramework48': `Для InstallerClean нужен .NET Framework 4.8. Установите его с сайта Microsoft, перезагрузите компьютер, а затем снова откройте InstallerClean.`,
  'Window.Notices.Title': `Уведомления третьих сторон`,
  'About.Link.Notices': `Уведомления третьих сторон`,
  'Automation.About.Notices.HelpText': `Показывает лицензии шрифтов, значков и кода, входящих в InstallerClean.`,
  'Startup.NeedsWindows10Version1607': `Для InstallerClean нужна Windows 10 версии 1607 или новее либо Windows 11.`,
  'UpdateNotice.WhatsNew': `Что\u00a0нового`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Открывает выпуски InstallerClean на github в вашем браузере, начиная с самого нового.`,
  'About.Link.WhatsNew': `Что нового в этой версии`,
  'Automation.About.WhatsNew.HelpText': `Открывает страницу этой версии на github в вашем браузере.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer всё ещё работает: так бывает в течение нескольких минут после установки, обновления или удаления программы, а также всё время, пока окно установщика остаётся открытым. Пока он не остановится, InstallerClean ничего не будет ни перемещать, ни удалять. Закройте все открытые установщики, подождите несколько минут, а затем нажмите «Повторить сканирование».`,
  'Error.FileLeftInHand': `Один файл ({0}) оказался не в той папке. В последний момент InstallerClean увидел, что этот файл нужно оставить без изменений, но Windows не позволил вернуть файл на место.\n\nОн должен находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежит в {1}. InstallerClean попробует вернуть его при следующем сканировании, или Вы можете вернуть его сами.`,
  'Status.WaitingForInstaller': `Ожидание завершения работы Windows Installer...`,
  'Status.CheckingAgain': `Повторная проверка оставшихся файлов...`,
  'Error.DeleteStoppedTitle': `Удаление остановлено`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean остановился, потому что записи Windows Installer продолжали меняться, пока он проверял файлы; так бывает, когда программы устанавливаются или обновляются. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean остановился, потому что Windows не позволил ему отслеживать разделы реестра, в которых Windows Installer хранит свои записи, и поэтому он не может определить, меняются ли они во время его работы. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean не смог создать нужную ему папку в {InstallerFolder} (ошибка Windows {0}), поэтому ничего не переместил и не удалил. Попробуйте снова. Если это повторяется, пожалуйста, сообщите мне об этом через «Сообщить о проблеме» в окне «О программе», указав номер ошибки.`,
  'Status.WaitingForUnfinishedInstall': `Ожидание незавершённой установки. Если ничего не устанавливается, нажмите «Отмена» и перезагрузите Windows.`,
  'Summary.LeftInHand.Singular': `Один файл ({0}) находится не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила его там.\n\nОн должен находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежит в {1}. InstallerClean не смог вернуть его на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть его сами.`,
  'Summary.LeftInHand.Plural': `{2} файлов ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там.\n\nОни должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Status.WaitingForAPutBack': `Ожидание, пока InstallerClean закончит возвращать файлы после предыдущей операции «Переместить» или «Удалить»...`,
  'Error.FileKeptChanging.Singular': `Этот файл постоянно менялся, пока InstallerClean с ним работал, поэтому он оставлен на месте. Попробуйте позже.`,
  'Error.FileKeptChanging.Plural': `Эти файлы постоянно менялись, пока InstallerClean с ними работал, поэтому они оставлены на месте. Попробуйте позже.`,
  'Error.SourceIsReparsePoint.Plural': `Эти файлы хранятся особым образом, и InstallerClean такие не трогает, поэтому они оставлены без изменений.`,
  'Error.CandidateOutsideCache.Plural': `Эти файлы не находятся непосредственно в папке Windows Installer, поэтому они оставлены без изменений.`,
  'Completion.SpareCopy.Singular': `Вы можете удалить лишнюю копию файла установщика, которую InstallerClean оставил в вашей папке резервных копий: {0}\nСам файл не перемещён и по-прежнему находится в {InstallerFolder}. Windows не позволил InstallerClean удалить копию.`,
  'Completion.SpareCopy.Plural': `Вы можете удалить лишние копии файлов установщика, которые InstallerClean оставил в вашей папке резервных копий: {0}\nСами файлы не перемещены и по-прежнему находятся в {InstallerFolder}. Windows не позволил InstallerClean удалить копии.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean не смог переместить этот файл, потому что Windows не позволил ему убрать из папки резервных копий его собственную прежнюю копию.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean не смог переместить эти файлы, потому что Windows не позволил ему убрать из папки резервных копий его собственные прежние копии.`,
  'Completion.FollowUpNote': `Это дополнительный отчёт к первому отчёту этого компьютера. В тот первый запуск некоторые файлы пришлось оставить без изменений, потому что Windows Installer, возможно, был занят или у него были задачи, ожидающие перезагрузки. Этот отчёт показывает, как прошёл сегодняшний запуск, чтобы я мог увидеть, удалось ли на этот раз очистить эти файлы.`,
  'Completion.ReportPanel.FollowUp': `Сколько файлов ваш первый запуск оставил без изменений и почему (только в редком дополнительном отчёте)`,
  'Summary.PutBackStoppedPartWay': `InstallerClean не смог до конца просмотреть собственную папку {0} в поисках файлов, оставленных там предыдущей операцией «Переместить» или «Удалить», поэтому некоторые файлы могут по-прежнему находиться не в той папке. Все файлы .msi и .msp в ней должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений. InstallerClean повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Status.WaitingForInstallerService': `Ожидание остановки Windows Installer...`,
  'Status.InstallerService.StillRunning': `Windows Installer всё ещё работает на этом компьютере. Обычно он сам останавливается в течение нескольких минут, и тогда InstallerClean продолжает.`,
  'Status.InstallerService.SetupWindow': `Если Центр обновления Windows устанавливает обновления, дождитесь завершения. Если открыто окно установки какой-либо программы, завершите установку или закройте окно.`,
  'Status.InstallerService.OrCancel': `Или нажмите «Отмена» и попробуйте позже.`,
  'Status.WaitingSoFar': `Ожидание длится уже: {0}`,
  'UpdateNotice.UpdateNowNote': `InstallerClean закроется, обновится, снова откроется и повторит сканирование.`,
  'Error.DestinationLinkRefused': `{0} ведёт в {1} через ссылку, а Windows сейчас не разрешает InstallerClean использовать такие ссылки. Выберите {1} в качестве папки резервных копий.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} проходит через ссылку, а Windows сейчас не разрешает InstallerClean использовать такие ссылки. Закройте InstallerClean, откройте его снова и выберите папку ещё раз либо выберите папку, которая находится не за ссылкой.`,
  'Status.SettingsNotRead': `На этот раз InstallerClean не смог прочитать сохранённые настройки, поэтому папка резервных копий и другие ваши выборы не показаны. Закройте InstallerClean и откройте его снова, чтобы вернуть их.`,
};

// Russian CLDR-category overrides beyond the neutral one/other split. They do NOT
// exist in the neutral resx, so they are appended as satellite-only keys, read by
// name via the ResourceManager (DisplayHelpers.Pluralise's One/Few/Many branches).
// check-resx-parity.mjs allows each because its base (the <Prefix>.Plural sibling,
// or the flat key itself) is in the neutral. The five noun fragments take the
// genitive singular (the nominative-numeral 2-4 form, e.g. "2 файла"); the
// sentence keys carry the 2-4 plural agreement (participle/predicate/pronoun) the
// Plural slot (now 5+ only, impersonal) does not; two .One overrides restore the
// singular agreement a single-item count needs (n ending in 1 but 11); and a paucal
// .Few puts the count beside the noun in a template whose flat form detaches them.
// Each value's {N} set matches its base key's set.
const OVERRIDES = {
  'Summary.LeftInHand.Few': `{2} файла ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там.\n\nОни должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Cli.ScanLeftInHand.Few': `{2} файла ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там. Они должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Cli.PutBackLeftInHand.Few': `{2} файла ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там. Они должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  // The counted noun sits with {0}, which is what selects the form, so the
  // pair reaches 1 (файл) and 5+ (файлов) but not the paucal 2-4 (файла).
  'Completion.FailedCount.Few': `Не удалось переместить {0} файла.`,
  'Completion.FailedCountDelete.Few': `Не удалось удалить {0} файла.`,
  'Plural.File.Few': `файла`,
  'Plural.Package.Few': `пакета`,
  'Plural.Product.Few': `продукта`,
  'Plural.Error.Few': `ошибки`,
  'Plural.Patch.Few': `исправления`,
  'Summary.RegisteredStillUsed.Few': `{0} файла оставлено без изменений`,
  'Summary.OrphanedToCleanUp.Few': `{0} ненужных файла для очистки`,
  // Summary.MissingFromDisk carries no .Few override. After the
  // preposition the noun takes the prepositional plural at 2-4 and at 5+ alike
  // ("о 2 файлах", "о 5 файлах"), so the paucal form is the base form and an
  // override would say the same thing twice.
  // 2-4 takes the accusative-plural "установленные программы"; the base Plural
  // key carries the 5+ genitive "установленных программ".
  'Summary.RegisteredWindow.Few': `{0} файла оставлено без изменений ({1})`,
  // Completion.PermanentDeleteSummary carries no .Few override. The
  // participle is impersonal ("удалено") and does not move between the paucal and
  // the 5+ band, and the noun inflects through Plural.File, so a .Few form would
  // come out byte-identical to the base. An absent override falls back to the
  // base, which is the form wanted here.
  'Summary.MissingFromDisk.Unnamed.Few': `{0} файла, для которых в записях не названа программа`,
  'Summary.MissingFromDisk.OtherPrograms.Few': `ещё {0} программы`,
  'Cli.FoundOrphans.One': `Найден {0} ненужный {1} для очистки ({2}).`,
  'Cli.DeletingFiles.One': `Идёт удаление: {0} ненужный {1}...`,
  'Cli.DeletedFiles.One': `Безвозвратно удалён {0} ненужный {1}.`,
  'Cli.MovingFiles.One': `Идёт перемещение в {2}: {0} ненужный {1}...`,
  'Cli.MovedFiles.One': `Перемещён {0} ненужный {1}.`,
  'Completion.HeldBack.Few': `Оставлено без изменений {0} файла. Сканирование включило их в список файлов, которые можно безопасно удалить, но окончательная проверка перед перемещением или удалением не смогла это подтвердить.`,
};

// The human-facing CLI keys (progress, argument/path errors, the pending-reboot
// sentences, the --help screen, the count lines). The machine-read Cli.EventLog*
// keys (every EventLog* bar EventLogUnavailable) are deliberately OMITTED: they are
// forced English at the emit site so an RMM/monitoring grep matches a fixed phrase
// regardless of OS language, so they must not appear in a satellite. Appended as a
// block before </root>, like OVERRIDES, in this object's own order.
//
// The generator removes every Cli.* key the neutral carries and writes back only
// what this object holds, so a human-facing Cli.* key missing here is missing from
// the Russian resx, and the self-check reports it as a human Cli key missing from
// the CLI map. In every other language an unmapped key arrives as the
// neutral's English instead.
//
// Count lines (FoundOrphans/DeletedFiles/MovedFiles) use the impersonal verb-first
// frame (Найдено/Удалено/Перемещено), which is invariant across the CLDR One/Few/Many
// categories, so they need NO .One/.Few/.Many override: the {1} noun still inflects
// via Plural.File.* (файл/файла/файлов). This matches the GUI's own impersonal result
// summaries (Completion.DeleteSummary/Moved) and is the idiomatic Russian for a count
// report. Help screen: command tokens, flags, paths and units stay verbatim; only the
// descriptions are translated; columns are space-aligned for a monospace terminal
// (PATH -> ПУТЬ keeps the same width).
const CLI = {
  'Cli.UnknownArgument': `Ошибка: неизвестный аргумент «{0}»`,
  'Cli.Cancelling': `Отмена...`,
  'Cli.Cancelled': `Отменено.`,
  'Cli.GenericError': `Ошибка: непредвиденный сбой ({0}). Подробности записаны в {1}.`,
  'Cli.GenericError.NoLog': `Ошибка: непредвиденный сбой ({0}). Журнал сбоя записать не удалось.`,
  'Cli.ScanningInstaller': `Сканирование {InstallerFolder}...`,
  'Cli.FoundOrphans': `Найдено {0} ненужных {1} для очистки ({2}).`,
  'Cli.DeletingFiles': `Идёт удаление: {0} ненужных {1}...`,
  'Cli.DeletedFiles': `Безвозвратно удалено {0} ненужных {1}.`,
  'Cli.NoMoveDestination': `Ошибка: не указана папка назначения для перемещения. Используйте /m ПУТЬ. (Значение по умолчанию, заданное в графическом интерфейсе, действует только для текущего пользователя и не применяется при запуске по расписанию или от имени служебной учётной записи.)`,
  'Cli.MoveDestinationInsideInstaller': `Ошибка: папка назначения не может находиться внутри папки Windows Installer.`,
  'Cli.MoveDestinationRelative': `Ошибка: папка назначения должна быть полным путём. Получено: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Ошибка: назначение {0} разрешается внутри системной папки Windows. Выберите путь вне %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% и %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Ошибка: сейчас что-то использует Windows Installer, например Центр обновления Windows или программа, которую устанавливают или удаляют. /m и /d заблокированы на это время. Попробуйте снова, когда это закончится.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Ошибка: Windows Installer не завершил предыдущую установку. /m и /d заблокированы, поэтому InstallerClean не будет трогать {InstallerFolder}. Перезагрузите Windows, а затем запустите команду снова. Установка, ожидающая перезагрузки, продолжится после неё. Если это сообщение появится снова, ещё раз запустите установщик программы, которую устанавливали или удаляли, и Windows Installer предложит отменить изменения, сделанные установкой, которую он не завершил.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Ошибка: Windows ожидает следующей перезагрузки, чтобы внести изменение в {InstallerFolder} ({0}). /m и /d заблокированы. Перезагрузите Windows, а затем попробуйте снова.`,
  'Cli.MovingFiles': `Идёт перемещение в {2}: {0} ненужных {1}...`,
  'Cli.MovedFiles': `Перемещено {0} ненужных {1}.`,
  'Cli.MutexBlocked': `Другой процесс InstallerClean удерживает блокировку единственного экземпляра (окно приложения, другой запуск из командной строки или программа удаления InstallerClean). Код выхода 75 (временное состояние); можно безопасно повторить попытку позже.`,
  'Cli.EventLogUnavailable': `Примечание: не удалось выполнить запись в журнал событий. Проверьте разрешения журнала «Приложение» или групповую политику.`,
  // Help screen (column-aligned for a monospace terminal; tokens/flags/paths verbatim)
  'Cli.Help.Header': `InstallerClean - очистка {InstallerFolder}`,
  'Cli.Help.Usage': `Использование:`,
  'Cli.Help.Help': `  installerclean-cli --help       Показать эту справку (также /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version    Показать версию (также -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s           Только сканировать - список ненужных`,
  'Cli.Help.Delete': `  installerclean-cli /d           Безвозвратно удалить ненужные файлы`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m           Переместить в сохранённую папку`,
  'Cli.Help.MovePath': `  installerclean-cli /m ПУТЬ      Переместить в указанный путь`,
  'Cli.Help.NoteLine1': `installerclean-cli удерживает командную строку до конца работы, чтобы&#10;скрипт или запланированная задача могли его дождаться.`,
  'Cli.Help.ExitCodesHeader': `Коды выхода:`,
  'Cli.Help.ExitCodeOk': `  0   успех: запуск сделал то, о чём просили`,
  'Cli.Help.ExitCodeError': `  1   ничего не обработано: запуск завершился сбоем или был отклонён`,
  'Cli.Help.ExitCodePartial': `  2   частично: часть обработана, часть нет (сбой или Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  временно: запуск заблокирован временным состоянием (см. сообщение)`,
  'Cli.Help.ExitCodeCancelled': `  130 отменено (Ctrl+C)`,
  'Cli.TooManyArguments': `Ошибка: неожиданный лишний аргумент «{0}». Если в пути к папке назначения есть пробел, возьмите весь путь в кавычки: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Папка своя у каждого пользователя; запланированным и SYSTEM: /m ПУТЬ.`,
  'Cli.TooManyArgumentsNoPath': `Ошибка: непредвиденный лишний аргумент «{0}». /s и /d не принимают других аргументов, и за один запуск можно использовать только один ключ.`,
  'Cli.MissingFromDisk.Singular': `У Windows есть запись о {0} файле, которого нет в {InstallerFolder}: {1}. В повседневной работе это не мешает, но обновление или удаление этой программы может не выполниться. Чтобы вернуть файл, вам нужен установщик той версии, которая у вас уже есть, от изготовителя программы. Более новая версия не подойдёт: ей пришлось бы сначала удалить ту, что у вас есть, а именно этому шагу и нужен этот файл. Удалить сначала тоже не получится, по той же причине. Открыть установщик обычным способом не поможет. Для установщика .msi запустите от имени администратора msiexec /fv "&lt;путь к установщику&gt;"; для .exe запустите его и выберите «Восстановить», если такой пункт есть. Это должно вернуть файл и оставить ваши настройки нетронутыми, но Microsoft этого не гарантирует.`,
  'Cli.MissingFromDisk.Plural': `У Windows есть записи о {0} файлах, которых нет в {InstallerFolder}: {1}. В повседневной работе это не мешает, но обновление или удаление этих программ может не выполниться. Чтобы вернуть файл, вам нужен установщик той версии этой программы, которая у вас уже есть, от изготовителя программы. Более новая версия не подойдёт: ей пришлось бы сначала удалить ту, что у вас есть, а именно этому шагу и нужен этот файл. Удалить сначала тоже не получится, по той же причине. Открыть установщик обычным способом не поможет. Для установщика .msi запустите от имени администратора msiexec /fv "&lt;путь к установщику&gt;"; для .exe запустите его и выберите «Восстановить», если такой пункт есть. Это должно вернуть файл и оставить ваши настройки нетронутыми, но Microsoft этого не гарантирует.`,
  'Cli.MoveNotEnoughSpace': `Ошибка: недостаточно места в {0}. Для перемещения этих файлов нужно {1}, а свободно {2}. Ничего не перемещено.`,
  'Cli.PendingRebootBlocked.Other': `Ошибка: у Windows Installer есть что-то незавершённое, поэтому /m и /d заблокированы, а InstallerClean не будет трогать {InstallerFolder}. Попробуйте снова, когда это разрешится.`,
  'Cli.ScanSignal.Busy': `Когда началось сканирование, Windows Installer был занят, например Центром обновления Windows или программой, которую устанавливали или удаляли, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Когда это закончится, запустите команду снова.`,
  'Cli.ScanSignal.Suspended': `Когда началось сканирование, Windows Installer ещё не завершил предыдущую установку, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока она не завершится. Перезагрузите Windows, а затем запустите команду снова. Установка, ожидающая перезагрузки, продолжится после неё. Если это сообщение появится снова, ещё раз запустите установщик программы, которую устанавливали или удаляли, и Windows Installer предложит отменить изменения, сделанные установкой, которую он не завершил.`,
  'Cli.ScanSignal.RenameInCache': `Когда началось сканирование, Windows ожидал следующей перезагрузки, чтобы внести изменение в {InstallerFolder}, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока это изменение не будет внесено. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.RenameUnresolved': `Когда началось сканирование, Windows ожидал следующей перезагрузки, чтобы изменить какие-то файлы, и InstallerClean не смог определить, какие именно, поэтому оставил без изменений файлы, которые он не может проверить, пока это изменение не будет внесено. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.AccessRefused': `Windows отказал InstallerClean в праве проверить, был ли занят Windows Installer, когда началось сканирование, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean не смог прочитать параметр Windows, который он проверяет, поэтому не смог определить, был ли занят Windows Installer или была ли у него работа, ожидающая перезагрузки, когда началось сканирование. InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean не смог проверить, был ли занят Windows Installer, когда началось сканирование, поэтому оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean не смог проверить, был ли занят Windows Installer, когда началось сканирование. Windows выдал ошибку: {0} (ошибка {1}). InstallerClean оставил без изменений файлы, которые он не может проверить, пока Windows Installer занят. Перезагрузите Windows, а затем запустите команду снова.`,
  'Cli.ScanSignal.Other': `Когда началось сканирование, у Windows Installer было что-то незавершённое, поэтому InstallerClean оставил без изменений файлы, которые он не может проверить, пока это не завершится. Когда это закончится, запустите команду снова.`,
  'Cli.ScanSignal.ClockSetBack': `Во время сканирования часы этого компьютера ушли назад или отстали, поэтому InstallerClean не тронул файлы, о которых не смог определить, были ли они только что добавлены или изменены. Запустите команду снова.`,
  'Cli.FoundNoOrphans': `Ненужных файлов не выявлено.`,
  // The per-file forms of the pair above.
  'Cli.DestinationChangedMidBatch': `InstallerClean больше не смог подтвердить папку резервных копий и остановился. Проверьте {0}, затем запустите команду снова.`,
  'Cli.Help.Summary': `Убирает .msi и .msp из кэша, не нужные ни одной установленной программе.`,
  'Cli.Help.Elevation': `Нужна командная строка администратора; без неё сканирования не будет.`,
  // The per-file forms of the pair above.
  // The four per-file arms. Each names a different cause and the four have to stay
  // four and distinct once translated:
  // DeclaredProductUnestablished is itself a disjunction, either the file would not
  // say which program it belongs to or Windows would not give a clear answer about
  // that program, and a rendering that keeps one half states a cause the app did not
  // establish for the files the other half holds. Windows falls short of a clear
  // answer two ways: it gives none, or it gives one that disagrees with its own list
  // of installed programs. Keep the two leading spaces on all four.
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Ошибка: Windows ожидает следующей перезагрузки, чтобы изменить какие-то файлы, и InstallerClean не может определить, какие именно, поэтому не может исключить, что они в {InstallerFolder}. /m и /d заблокированы. Перезагрузите Windows, а затем попробуйте снова.`,
  'Cli.MoveRestoreHint': `Убедитесь, что ваши программы по-прежнему обновляются и удаляются как обычно, а затем удалите {0}.`,
  'Cli.InstallerLockAccessRefused': `Ошибка: Windows отказал InstallerClean в праве проверить, занят ли Windows Installer, поэтому он не смог исключить, что файл понадобится в процессе. Ничего не было удалено.`,
  'Cli.MoveCancelledRestoreHint': `Это легко отменить. Переместите их из {0} обратно в {InstallerFolder}, и всё вернётся как было.`,
  'Cli.MoveInstallerLockAccessRefused': `Ошибка: Windows отказал InstallerClean в праве проверить, занят ли Windows Installer, поэтому он не смог исключить, что файл понадобится в процессе. Ничего не было перемещено.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Ошибка: InstallerClean не смог прочитать одно из значений реестра, которые проверяет перед тем, как трогать {InstallerFolder}, поэтому не может определить, занят ли Windows Installer или есть ли у него работа, ожидающая перезагрузки. /m и /d заблокированы. Перезагрузите Windows и попробуйте снова. Если чтение по-прежнему не удаётся, это не та машина, которую InstallerClean может очистить.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Ошибка: InstallerClean не смог проверить, занят ли Windows Installer, поэтому не может исключить идущую установку. /m и /d заблокированы. Перезагрузите Windows и попробуйте снова. Если проверка по-прежнему не удаётся, это не та машина, которую InstallerClean может очистить.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Ошибка: InstallerClean не смог проверить, занят ли Windows Installer, потому что Windows выдал ошибку: {0} (ошибка {1}), поэтому не может исключить идущую установку. /m и /d заблокированы. Перезагрузите Windows и попробуйте снова. Если проверка по-прежнему не удаётся, это не та машина, которую InstallerClean может очистить.`,
  'Cli.AdminRightsNeeded': `InstallerClean нужны права администратора, чтобы видеть все программы, установленные на этом ПК, а он запущен не от имени администратора, поэтому сканировать не будет. Ничего не изменено. Запустите его снова из командной строки администратора.`,
  'Cli.SourceGivenUp.Drive': `InstallerClean перестал ждать диск {0}, поэтому оставил без изменений все файлы, которые не мог проверить без этого диска. Когда он начнёт отвечать нормально, запустите команду снова.`,
  'Cli.SourceGivenUp.Path': `InstallerClean перестал ждать {0}, поэтому оставил без изменений все файлы, которые не мог проверить без этого расположения. Когда доступ станет нормальным, запустите команду снова.`,
  'Cli.SourcesGivenUp': `InstallerClean перестал ждать несколько дисков или сетевых ресурсов ({0}), поэтому оставил без изменений все файлы, которые не мог проверить без них. Когда они начнут отвечать нормально, запустите команду снова.`,
  'Cli.DonateAsk': `InstallerClean бесплатен. Если он помог, чаевые будут очень кстати: {0}`,
  'Cli.UpdatePrompt': `Обновить сейчас? Настоятельно рекомендуется использовать последнюю версию. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `Д`,
  'Cli.UpdateAnswerNo': `Н`,
  'Cli.UpdateListsOnlyAfterDelete': `Новая версия просканирует и покажет список найденного, ничего не удаляя. Чтобы удалить, затем снова запустите /d.`,
  'Cli.UpdateListsOnlyAfterMove': `Новая версия просканирует и покажет список найденного, ничего не перемещая. Чтобы переместить, затем снова запустите /m.`,
  'Cli.UpdateRunningInstead': `Вместо этого команда {0} будет выполнена в InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Перед сканированием проверяет, есть ли более новая версия InstallerClean,&#10;если только параметр «Автоматически проверять обновления» не отключён для&#10;учётной записи, от имени которой запущена программа. Если её окно открыто&#10;на экране, а ввод и вывод не перенаправлены, спрашивает перед обновлением&#10;и обновляется, если в течение минуты никто не ответил. Во всех остальных&#10;случаях, например в запланированной задаче, настроенной на запуск&#10;независимо от того, вошёл ли кто-нибудь в систему, обновляется без&#10;вопросов. Добавьте /noupdate, чтобы пропустить проверку.`,
  'Cli.UpdateInUse': `InstallerClean используется, поэтому сейчас не может обновиться.`,
  'Cli.UpdateNeedsNetFramework48': `Для этой версии нужен .NET Framework 4.8. Установите его с сайта Microsoft, перезагрузите компьютер, а затем снова запустите InstallerClean, чтобы выполнить обновление.`,
  'Cli.ReportPrompt': `Отправить анонимный отчёт об этом запуске? Он сохранён в {0}. Введите ?, чтобы увидеть, что в нём. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `график по адресу {0}`,
  'Cli.ReportIntro': `Отчёт добавляет ваш результат в {0}, который показывает, сколько места люди освобождают с помощью InstallerClean. В нём есть и эти технические сведения, которые помогают мне находить ошибки:`,
  'Cli.ReportInFull': `Полный отчёт выведен ниже.`,
  'Cli.ReportSent': `Отчёт отправлен. Спасибо.`,
  'Cli.ReportNotSent': `Отчёт не отправлен.`,
  'Cli.ReportCouldNotBeSent': `Не удалось отправить отчёт. Он хранится в {0}.`,
  'Cli.ReportWaiting': `Отправляется отчёт, ожидающий отправки ещё с более раннего запуска.`,
  'Cli.UpdateRunningNewer': `Команда {0} будет выполнена в InstallerClean {1}. После завершения эта версия заменит текущую копию.`,
  'Cli.UpdateNotRun': `Не удалось запустить более новую версию.`,
  'Cli.MutexLostDelete': `Остановлено после удаления {0}/{1} {2}: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Запустите ту же команду ещё раз. Код выхода 2 (частично).`,
  'Cli.MutexLostMove': `Остановлено после перемещения {0}/{1} {2} в {3}: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Запустите ту же команду ещё раз. Код выхода 2 (частично).`,
  'Cli.CoverLostNoWorkDelete': `Остановлено до удаления каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Запустите ту же команду ещё раз. Код выхода 75 (временное состояние).`,
  'Cli.CoverLostNoWorkMove': `Остановлено до перемещения каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Запустите ту же команду ещё раз. Код выхода 75 (временное состояние).`,
  'Cli.UpdateNoAnswer': `Ответа нет уже минуту, поэтому InstallerClean обновляется без вопросов, как при запуске, когда отвечать некому.`,
  'Cli.ReportNoAnswer': `Ответа нет уже минуту.`,
  'Cli.NeedsNetFramework48': `Для InstallerClean нужен .NET Framework 4.8. Установите его с сайта Microsoft, перезагрузите компьютер, а затем снова запустите InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices    Показать уведомления третьих сторон`,
  'Cli.ReportCancelledWhileSending': `Отменено во время отправки отчёта. Он всё равно мог дойти.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Ошибка: Windows Installer всё ещё работает: так бывает в течение нескольких минут после установки, обновления или удаления программы, а также всё время, пока окно установщика остаётся открытым. /m и /d заблокированы, пока он не остановится. Попробуйте снова через несколько минут.`,
  'Cli.WaitingForInstaller': `Ожидание завершения работы Windows Installer. Когда он завершит работу, InstallerClean продолжит сам.`,
  'Cli.CheckingAgain': `Повторная проверка оставшихся файлов.`,
  'Cli.BatchEnded.WaitBoundReached': `Ошибка: Windows Installer был занят в течение 30 минут, поэтому InstallerClean остановился. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты. Чтобы продолжить, запустите команду снова позже.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Ошибка: записи Windows Installer продолжали меняться, пока InstallerClean проверял файлы, что бывает, когда программы устанавливаются или обновляются, поэтому он остановился. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты. Попробуйте снова, когда установки завершатся.`,
  'Cli.BatchEnded.WatchUnavailable': `Ошибка: Windows не позволил InstallerClean отслеживать разделы реестра, в которых Windows Installer хранит свои записи, поэтому InstallerClean не может определить, меняются ли они во время его работы, и он остановился. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Ошибка: InstallerClean не смог создать нужную ему папку в {InstallerFolder} (ошибка Windows {0}), поэтому ничего не переместил и не удалил.`,
  'Cli.BatchEnded.AccessRefused': `Ошибка: Windows отказал InstallerClean в праве проверить, занят ли Windows Installer, поэтому InstallerClean остановился. Файлы, которые он уже переместил или удалил, остаются перемещёнными или удалёнными. Остальные файлы не затронуты.`,
  'Cli.ScanPutBack.Singular': `Возвращён в {InstallerFolder}, где ему и место: {0}. Предыдущая операция «Переместить» или «Удалить» оставила его не в той папке.`,
  'Cli.ScanPutBack.Plural': `Возвращены в {InstallerFolder}, где им и место: {0}. Предыдущая операция «Переместить» или «Удалить» оставила их не в той папке.`,
  'Cli.PutBackPutBack.Singular': `Возвращён в {InstallerFolder}, где ему и место: {0}. Предыдущая операция «Переместить» или «Удалить» оставила его не в той папке.`,
  'Cli.PutBackPutBack.Plural': `Возвращены в {InstallerFolder}, где им и место: {0}. Предыдущая операция «Переместить» или «Удалить» оставила их не в той папке.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean нужны права администратора, чтобы вернуть файлы в {InstallerFolder}, а он запущен не от имени администратора, поэтому ничего не вернул. Ничего не изменено. Запустите его снова из командной строки администратора.`,
  'Cli.PutBackTooManyArguments': `Ошибка: непредвиденный лишний аргумент «{0}». /putback не принимает других аргументов.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean не смог до конца просмотреть собственную папку {0} в поисках файлов, оставленных там предыдущей операцией «Переместить» или «Удалить», поэтому некоторые файлы могут по-прежнему находиться не в той папке. Все файлы .msi и .msp в ней должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений. InstallerClean повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Cli.ScanLeftInHand.Singular': `Один файл ({0}) находится не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила его там. Он должен находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежит в {1}. InstallerClean не смог вернуть его на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть его сами.`,
  'Cli.ScanLeftInHand.Plural': `{2} файлов ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там. Они должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Cli.PutBackLeftInHand.Singular': `Один файл ({0}) находится не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила его там. Он должен находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежит в {1}. InstallerClean не смог вернуть его на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть его сами.`,
  'Cli.PutBackLeftInHand.Plural': `{2} файлов ({0}) находятся не в той папке. Предыдущая операция «Переместить» или «Удалить» оставила их там. Они должны находиться в {InstallerFolder}, вместе с остальными файлами, оставленными без изменений, но сейчас лежат в {1}. InstallerClean не смог вернуть их на этот раз и повторит попытку при следующем сканировании, или Вы можете вернуть их сами.`,
  'Cli.PutBackNoTurn': `Этот запуск ничего не вернул: другой запуск InstallerClean всё ещё возвращал файлы в {InstallerFolder}, когда этот перестал его ждать.`,
  'Cli.WaitingForAPutBack': `Ожидание, пока другой запуск InstallerClean закончит возвращать файлы в {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Другой запуск InstallerClean всё ещё возвращал файлы в {InstallerFolder}, поэтому это сканирование продолжилось, не дожидаясь его завершения.`,
  'Cli.SpareCopy.Singular': `Вы можете удалить лишнюю копию файла установщика, которую InstallerClean оставил в вашей папке резервных копий: {0}. Сам файл не перемещён и по-прежнему находится в {InstallerFolder}. Windows не позволил InstallerClean удалить копию.`,
  'Cli.SpareCopy.Plural': `Вы можете удалить лишние копии файлов установщика, которые InstallerClean оставил в вашей папке резервных копий: {0}. Сами файлы не перемещены и по-прежнему находятся в {InstallerFolder}. Windows не позволил InstallerClean удалить копии.`,
  'Cli.FollowUpReportPrompt': `Отправить анонимный дополнительный отчёт к первому отчёту этого компьютера? В тот первый запуск некоторые файлы пришлось оставить без изменений, потому что Windows Installer, возможно, был занят или у него были задачи, ожидающие перезагрузки. Этот отчёт показывает, как прошёл сегодняшний запуск. Он сохранён в {0}. Введите ?, чтобы увидеть, что в нём. [{1}/{2}/?]`,
  'Cli.WaitingForInstallerService': `Ожидание остановки Windows Installer. Обычно он сам останавливается в течение нескольких минут, и тогда InstallerClean продолжает. Если Центр обновления Windows устанавливает обновления, дождитесь завершения. Если открыто окно установки какой-либо программы, завершите установку или закройте окно. Или нажмите Ctrl+C для отмены и попробуйте позже.`,
  'Cli.WaitingForUnfinishedInstall': `Ожидание незавершённой установки. Если ничего не устанавливается, нажмите Ctrl+C и перезагрузите Windows.`,
  'Cli.DestinationLinkRefused': `Не удаётся использовать {0} как папку резервных копий: она ведёт в {1} через ссылку, которую Windows сейчас не разрешает использовать InstallerClean. Используйте {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Не удаётся использовать {0} как папку резервных копий: она проходит через ссылку, которую Windows сейчас не разрешает использовать InstallerClean. Запустите InstallerClean снова или используйте папку, которая находится не за ссылкой.`,
  'Cli.CoverLostFailedDelete.Singular': `Остановлено без удаления каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Файл, указанный выше, не удалось удалить. Запустите ту же команду ещё раз. Код выхода 1 (сбой).`,
  'Cli.CoverLostFailedDelete.Plural': `Остановлено без удаления каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Файлы, перечисленные выше (всего: {0}), не удалось удалить. Запустите ту же команду ещё раз. Код выхода 1 (сбой).`,
  'Cli.CoverLostFailedMove.Singular': `Остановлено без перемещения каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Файл, указанный выше, не удалось переместить. Запустите ту же команду ещё раз. Код выхода 1 (сбой).`,
  'Cli.CoverLostFailedMove.Plural': `Остановлено без перемещения каких-либо файлов: InstallerClean больше не мог быть уверен, что никакой другой InstallerClean не выполняет действий. Файлы, перечисленные выше (всего: {0}), не удалось переместить. Запустите ту же команду ещё раз. Код выхода 1 (сбой).`,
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

// Remove every Cli.* <data> element BY NAME: one per-element match, non-greedy
// to its own </data>, so it works regardless of how the Cli keys are grouped.
let cliRemoved = 0;
text = text.replace(/[^\S\n]*<data name="Cli\.[^"]*"[\s\S]*?<\/data>\n?/g, () => { cliRemoved++; return ''; });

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

// Append the satellite-only CLDR-override <data> elements before </root>. Their
// values carry no XML-special characters, so they are written verbatim like the MAP.
const overrideBlock = '\n  <!-- Russian CLDR-category overrides (.One/.Few); satellite-only, read by name via ResourceManager -->\n' +
  Object.entries(OVERRIDES).map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`).join('\n') + '\n';
text = text.replace('</root>', overrideBlock + '</root>');

// Append the human CLI keys before </root>, same verbatim emission as OVERRIDES
// (no CLI value carries an XML-special character: guillemets not <>, no &). The
// machine Cli.EventLog* keys are not in CLI, so they stay out of the satellite.
const cliBlock = '\n  <!-- Human-facing CLI keys; the machine Cli.EventLog* keys are forced English at the emit site and omitted -->\n' +
  Object.entries(CLI).map(([k, v]) => `  <data name="${k}" xml:space="preserve"><value>${v}</value></data>`).join('\n') + '\n';
text = text.replace('</root>', cliBlock + '</root>');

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
const written = readFileSync(OUT, 'utf8');
const output = parse(written, OUT);
const neutralNonCli = [...neutral.keys()].filter((k) => !k.startsWith('Cli.'));

const missingFromMap = neutralNonCli.filter((k) => !(k in MAP));
const strayMapKeys = Object.keys(MAP).filter((k) => !neutral.has(k));
const missingFromOutput = neutralNonCli.filter((k) => !output.has(k));
const arityMismatch = neutralNonCli.filter((k) => {
  if (!output.has(k)) return false; // already counted by missingFromOutput
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const crlf = (written.match(/\r/g) || []).length;

// Untranslated-phrase gate (KEY-based, HARD): a value still byte-identical to the
// English neutral is a miss, UNLESS its key is a universal keep or in ALSO_KEEP.
const alsoKeep = new Set(ALSO_KEEP);
const untranslated = neutralNonCli.filter((k) =>
  output.has(k) && output.get(k) === neutral.get(k) && !KEEP_ENGLISH.has(k) && !alsoKeep.has(k));

// The output carries the neutral non-Cli keys PLUS the satellite-only override keys
// (.One/.Few). Each must be present and share its base key's placeholder set, where
// the base is the <Prefix>.Plural sibling if it exists, else the flat key itself
// (mirroring check-resx-parity.mjs's base resolution).
const overrideKeys = Object.keys(OVERRIDES);
const overrideMissing = overrideKeys.filter((k) => !output.has(k));
const overrideArityMismatch = overrideKeys.filter((k) => {
  if (!output.has(k)) return true;
  const base = k.replace(/\.(?:One|Few|Many)$/, '');
  const ref = neutral.has(`${base}.Plural`) ? `${base}.Plural` : base;
  if (!neutral.has(ref)) return true; // base must exist in the neutral (the parity precondition)
  const a = placeholders(neutral.get(ref)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});

// CLI surface: the satellite ships the human Cli.* keys and OMITS the machine
// Cli.EventLog* keys (every EventLog* bar EventLogUnavailable), which stay English at
// the emit site for RMM greps. Mirror check-resx-parity.mjs's split. The CLI map must
// hold exactly the human keys (no machine key, no stray), every human key must reach
// the output, no machine key may leak in, each must match its neutral arity, and none
// may sit byte-identical to the English (an untranslated miss).
const isMachineCli = (k) => k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
const isHumanCli = (k) => k.startsWith('Cli.') && !isMachineCli(k);
const neutralHumanCli = [...neutral.keys()].filter(isHumanCli);
// Derived, never pinned: this file strips every Cli.* element and re-adds the
// human ones from CLI, so what it removes is however many the neutral holds.
// A literal here goes stale the moment the command line gains a string, and it
// asserts nothing about what was actually stripped.
const cliExpected = [...neutral.keys()].filter((k) => k.startsWith('Cli.')).length;
const cliKeys = Object.keys(CLI);
const cliStrayMap = cliKeys.filter((k) => !neutral.has(k) || isMachineCli(k));
const cliMissingFromMap = neutralHumanCli.filter((k) => !(k in CLI));
const cliMissingFromOutput = neutralHumanCli.filter((k) => !output.has(k));
const cliMachineLeaked = [...output.keys()].filter(isMachineCli);

// The one human-facing Cli.EventLog* key, asserted present rather than left to
// the counts: a predicate that stopped discriminating it takes it out of the
// output AND out of the required set, so every figure above still agrees. The
// MAP substitution notices today only through the order the two run in.
const humanCliStripped = !output.has('Cli.EventLogUnavailable');
const cliArityMismatch = cliKeys.filter((k) => {
  if (!output.has(k) || !neutral.has(k)) return false; // counted by the stray/missing checks
  const a = placeholders(neutral.get(k)), b = placeholders(output.get(k));
  return a.size !== b.size || [...a].some((i) => !b.has(i));
});
const cliUntranslated = neutralHumanCli.filter((k) =>
  output.has(k) && output.get(k) === neutral.get(k) && !alsoKeep.has(k));

console.log('<data> in output:', output.size, '(expect', (neutralNonCli.length + overrideKeys.length + cliKeys.length) + ')');
console.log('Cli <data> removed:', cliRemoved, `(expect ${cliExpected})`);
console.log('MAP entries:', Object.keys(MAP).length, '| override keys:', overrideKeys.length, '| human Cli keys:', cliKeys.length, `(expect ${neutralHumanCli.length}) | CRLF:`, crlf, '(expect 0)');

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
if (missingFromOutput.length) console.log('!! neutral key missing from output:', missingFromOutput);
if (arityMismatch.length) console.log('!! placeholder arity differs from neutral:', arityMismatch);
if (overrideMissing.length) console.log('!! override key missing from output:', overrideMissing);
if (overrideArityMismatch.length) console.log('!! override arity differs from its base key:', overrideArityMismatch);
if (cliStrayMap.length) console.log('!! CLI map key not a human neutral key:', cliStrayMap);
if (cliMissingFromMap.length) console.log('!! human Cli key missing from CLI map:', cliMissingFromMap);
if (cliMissingFromOutput.length) console.log('!! human Cli key missing from output:', cliMissingFromOutput);
if (cliMachineLeaked.length) console.log('!! machine Cli.EventLog* key leaked into output:', cliMachineLeaked);
if (humanCliStripped) console.log('!! Cli.EventLogUnavailable stripped: that key is human-facing and must stay');
if (cliArityMismatch.length) console.log('!! Cli placeholder arity differs from neutral:', cliArityMismatch);
if (cliUntranslated.length) console.log('!! Cli key still English (untranslated):', cliUntranslated);
if (untranslated.length) {
  const show = untranslated.slice(0, 40).join(', ');
  console.log('!! still English (untranslated), ' + untranslated.length + ': ' + show +
    (untranslated.length > 40 ? ', ...and ' + (untranslated.length - 40) + ' more' : ''));
  if (untranslated.length > 50)
    console.log('   (that is most of the file: this is the untranslated template. Translate the MAP values, then a real miss is listed on its own.)');
}

const structuralOk = !notApplied.length && !missingFromMap.length && !strayMapKeys.length &&
  !missingFromOutput.length && !arityMismatch.length &&
  !overrideMissing.length && !overrideArityMismatch.length &&
  !cliStrayMap.length && !cliMissingFromMap.length && !cliMissingFromOutput.length &&
  !cliMachineLeaked.length && !humanCliStripped &&
  !cliArityMismatch.length && !cliUntranslated.length &&
  output.size === neutralNonCli.length + overrideKeys.length + cliKeys.length &&
  cliRemoved === cliExpected && crlf === 0;
const ok = structuralOk && !untranslated.length;
console.log(ok ? '\nGENERATION OK' : '\nGENERATION HAS ISSUES (see above)');
