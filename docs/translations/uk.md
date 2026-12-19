# InstallerClean in Українська (Ukrainian)

The text of InstallerClean's interface and command-line tool in English on the left, with the Ukrainian translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Ukrainian can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.uk.resx`](../../src/InstallerClean.Core/Resources/Strings.uk.resx), so do not edit it by hand. The Ukrainian translation itself lives in [`gen-strings-uk.mjs`](../../scripts/translations/gen-strings-uk.mjs).

Where Ukrainian needs a different form of a line for some counts, the form is in a row of its own directly under the line, marked _(one form)_, _(few form)_ or _(many form)_. The app shows it in place of that line at the counts it is written for.

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Українська |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Про програму |
| Files left alone | Файли, залишені без змін |
| Unneeded files that are safe to delete | Непотрібні файли, які можна безпечно видалити |
| The anonymous report | Анонімний звіт |
| InstallerClean couldn't read the report. | InstallerClean не зміг прочитати звіт. |
| Third-party notices | Повідомлення третіх сторін |

## Section headings

| English | Українська |
| --- | --- |
| PATCHES | ВИПРАВЛЕННЯ |
| PRODUCT DETAILS | ДЕТАЛІ ПРОДУКТУ |
| BACKUP FOLDER | ПАПКА РЕЗЕРВНИХ КОПІЙ |
| SAY THANKS | ПОДЯКУВАТИ |

## Buttons and actions

| English | Українська |
| --- | --- |
| _About | _Про програму |
| Copy | Копіювати |
| Cut | Вирізати |
| Paste | Вставити |
| Select all | Виділити все |
| _Browse... | _Огляд... |
| _Cancel | _Скасувати |
| Carry on _without it | Продовжити _без очікування |
| Check for _updates | Перевірити о_новлення |
| _Close | _Закрити |
| _Close without tipping | _Закрити без чайових |
| _Delete permanently | _Видалити назавжди |
| _Done | _Готово |
| Details | Деталі |
| _Leave a tip | Залишити _чайові |
| Leave a tip | Залишити чайові |
| _Leave a tip | Залишити _чайові |
| Leave a _star on GitHub | Лишити зірку на _GitHub |
| Apache 2.0 licence | Ліцензія Apache 2.0 |
| _Move | Пере_містити |
| Path to folder if you move rather than delete. | Шлях до папки, якщо ви переміщуєте, а не видаляєте. |
| _Re-scan | Пов_торити сканування |

## About window

| English | Українська |
| --- | --- |
| Guide and FAQ | Посібник і поширені запитання |
| What's new in this version | Що нового в цій версії |
| Report a problem | Повідомити про проблему |
| Third-party notices | Повідомлення третіх сторін |
| Check for updates automatically | Автоматично перевіряти оновлення |

## Field labels

| English | Українська |
| --- | --- |
| Reason | Причина |
| Author | Автор |
| Application | Застосунок |
| Title | Назва |
| Subject | Тема |
| Keywords | Ключові слова |
| Signing certificate | Сертифікат підпису |
| File size | Розмір файлу |
| Comment | Коментар |
| Product name | Назва продукту |
| File | Файл |
| Size | Розмір |
| Patches | Виправлення |
| (unknown) | (невідомо) |
| (no program) | (немає програми) |
| (patches only) | (лише виправлення) |
| missing | відсутній |

## Status and progress

| English | Українська |
| --- | --- |
| Scanning... | Сканування... |
| Cancelling... | Скасування... |
| Starting scan... | Початок сканування... |
| Asking Windows about installed software... | Запит до Windows про встановлені програми... |
| Scanning installer cache folder... | Сканування папки кешу інсталятора... |
| Checking registry for additional packages... | Перевірка реєстру на додаткові пакети... |
| Matching files against installed programs... | Зіставлення файлів зі встановленими програмами... |
| {0} of {1} | {0} з {1} |
| Checking remaining files... | Перевірка решти файлів... |
| Waiting for drive {0} to respond... | Очікування відповіді від диска {0}... |
| Waiting for {0} to respond... | Очікування відповіді від {0}... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Очікування, доки InstallerClean завершить повертати файли після попередньої операції «Перемістити» або «Видалити»... |
| Any file InstallerClean can't check without it will be left alone. | Будь-який файл, який InstallerClean не може перевірити без нього, буде залишено без змін. |
| Scan complete ({0}) | Сканування завершено ({0}) |
| Found {0} {1} you can safely delete. | Знайдено {0} {1} для безпечного видалення. |
| Preparing destination folder... | Підготовка папки призначення... |
| Moving unneeded files... | Переміщення непотрібних файлів... |
| Deleting unneeded files... | Видалення непотрібних файлів... |
| Waiting for Windows Installer to finish... | Очікування, доки Windows Installer завершить роботу... |
| Waiting for Windows Installer to stop... | Очікування, доки Windows Installer зупиниться... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer досі працює на цьому комп'ютері. Зазвичай він сам зупиняється за кілька хвилин, і тоді InstallerClean продовжує. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Якщо служба Windows Update встановлює оновлення, дочекайтеся завершення. Якщо відкрито вікно встановлення якоїсь програми, завершіть встановлення або закрийте вікно. |
| Or cancel, and try again later. | Або скасуйте й спробуйте пізніше. |
| Waiting so far: {0} | Очікування триває вже: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Очікування встановлення, яке не завершилося. Якщо нічого не встановлюється, скасуйте й перезавантажте Windows. |
| Checking the remaining files again... | Повторна перевірка решти файлів... |
| Move cancelled. {0} of {1} {2} processed. | Переміщення скасовано. Опрацьовано {0} з {1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Видалення скасовано. Опрацьовано {0} з {1} {2}. |
| {0}. Details are in {1}. | {0}. Деталі у {1}. |
| {0}. The crash log could not be written. | {0}. Не вдалося записати журнал збоїв. |
| {0}. Details are in {1}. | {0}. Деталі у {1}. |
| {0}. The crash log could not be written. | {0}. Не вдалося записати журнал збоїв. |
| Access denied. Windows refused the scan. | Відмовлено в доступі. Windows відхилив сканування. |
| Scan stopped. | Сканування зупинено. |
| Scan cancelled. | Сканування скасовано. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | Цього разу InstallerClean не зміг прочитати збережені налаштування, тому папка резервних копій та інші ваші вибори не показано. Закрийте InstallerClean і відкрийте його знову, щоб повернути їх. |
| Ready | Готово |
| Scan failed ({0}). Details in {1}. | Збій сканування ({0}). Деталі у {1}. |
| Scan failed ({0}). The crash log could not be written. | Збій сканування ({0}). Не вдалося записати журнал збоїв. |

## Main screen text

| English | Українська |
| --- | --- |
| Any unneeded files below are safe to delete. | Будь-які непотрібні файли нижче можна безпечно видалити. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Вони лежать у {InstallerFolder}. InstallerClean запитує Windows про кожну встановлену програму: файл потрапляє до списку тих, які можна безпечно видалити, коли на нього не претендує жодна програма ({0}) або коли його замінило новіше виправлення і жодна програма не змогла б до нього повернутися ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Перемістіть їх до обраної вами папки резервних копій, а потім видаліть цю папку, коли переконаєтеся, що ваші програми досі оновлюються та видаляються як звичайно. Повернення їх до {InstallerFolder} відновлює все. Або видаліть їх назавжди просто зараз. |
| Nothing scanned yet. | Ще нічого не проскановано. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Натисніть «Повторити сканування», щоб переглянути {InstallerFolder} і знайти файли інсталятора, яких уже не потребує жодна програма. |
| Nothing to show until the next scan. | До наступного сканування показувати нічого. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | Сканування, яке виконується після «Перемістити» або «Видалити», не завершилося, тож немає списку, який можна показати. Натисніть «Повторити сканування», щоб знову просканувати {InstallerFolder}. |
| What stopped it is recorded in {0}. | Причину зупинки записано до {0}. |
| These files can't be cleaned up right now. | Ці файли зараз не можна прибрати. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Зараз щось використовує Windows Installer, наприклад служба Windows Update або програма, яку встановлюють чи видаляють. «Перемістити» і «Видалити» призупинено на цей час, тож InstallerClean не чіпатиме {InstallerFolder}, доки це не завершиться. Потім повторіть сканування, і вони повернуться. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо Windows і далі відмовляє, це не та машина, яку InstallerClean може очистити. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean не зміг перевірити, чи зайнятий Windows Installer, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо перевірити й далі не вдається, це не та машина, яку InstallerClean може очистити. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean не зміг перевірити, чи зайнятий Windows Installer, бо Windows повідомив про помилку: {0} (помилка {1}). «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо перевірити й далі не вдається, це не та машина, яку InstallerClean може очистити. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer все ще працює: так буває протягом кількох хвилин після встановлення, оновлення або видалення програми, а також увесь час, поки вікно інсталятора залишається відкритим. Доки він не зупиниться, InstallerClean нічого не переміщуватиме й не видалятиме. Закрийте всі відкриті інсталятори, зачекайте кілька хвилин, а потім натисніть «Повторити сканування». |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Windows Installer не завершив попереднє встановлення, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows. Встановлення, яке чекає на перезавантаження, продовжиться після нього, а InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows чекає на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows чекає на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не може визначити, які саме, тож не може виключити, що вони в {InstallerFolder}. «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean не зміг прочитати один із параметрів Windows, які перевіряє перед тим, як торкатися {InstallerFolder}, тож не може визначити, чи зайнятий Windows Installer, чи має він роботу, що чекає на перезавантаження. «Перемістити» і «Видалити» призупинено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо параметр і далі не читається, це не та машина, яку InstallerClean може очистити. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | У Windows Installer є щось незавершене, тож «Перемістити» і «Видалити» призупинено, а InstallerClean не чіпатиме {InstallerFolder}. Коли це владнається, повторіть сканування, і вони повернуться. |
| Select a file to view details. | Виберіть файл, щоб переглянути деталі. |
| Select a product to view details. | Виберіть продукт, щоб переглянути деталі. |
| No metadata available. | Метадані недоступні. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Цього інсталяційного файлу немає. Зараз це не завдає клопоту і не завдаватиме аж до того дня, коли ви спробуєте оновити або видалити програму, якій він належить. Тоді цей крок може не виконатися, бо Windows шукає цей файл і не знаходить його.<br><br>Щоб повернути його, вам потрібен інсталятор тієї версії, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора теж не допоможе. У README є кроки, які допоможуть. Вони мають повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README [пояснює цю папку] і як відновити файл, словами самої Microsoft. |
| (none) | (немає) |

## Reasons a file is unneeded

| English | Українська |
| --- | --- |
| Orphaned | Осиротілий |
| Superseded | Заміщений |
| Obsoleted | Застарілий |

## Completion screen

| English | Українська |
| --- | --- |
| All clean | Усе чисто |
| Nothing to clean up in {InstallerFolder} | У {InstallerFolder} немає чого прибирати |
| Scanned {0} {1} in {2} | Проскановано {0} {1} за {2} |
| No files can be deleted | Жодного файлу не можна видалити |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Залишено без змін один файл ({2}), бо, за даними Windows, він змінився після початку сканування. Якщо щось встановлювалося чи оновлювалося, повторіть сканування, коли це завершиться. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | InstallerClean залишив без змін {0} {1} ({2}), бо, за даними Windows, вони змінилися після початку сканування. Якщо щось встановлювалося чи оновлювалося, повторіть сканування, коли це завершиться. |
| Delete that folder when you're satisfied all is well. | Видаліть цю папку, коли переконаєтеся, що все гаразд. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Видаліть цю папку, коли переконаєтеся, що все гаразд. Лише після цього місце справді звільниться. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Ви можете видалити зайву копію файлу інсталятора, яку InstallerClean залишив у вашій папці резервних копій: {0}<br>Сам файл не переміщено, і він досі міститься в {InstallerFolder}. Windows не дозволив InstallerClean видалити копію. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Ви можете видалити зайві копії файлів інсталятора, які InstallerClean залишив у вашій папці резервних копій: {0}<br>Самі файли не переміщено, і вони досі містяться в {InstallerFolder}. Windows не дозволив InstallerClean видалити копії. |
| {0} freed | Звільнено {0} |
| {0} moved | Переміщено {0} |
| Nothing was moved | Нічого не переміщено |
| Nothing was deleted | Нічого не видалено |
| {0} file could not be moved. | Не вдалося перемістити {0} файл. |
| {0} files could not be moved. | Не вдалося перемістити {0} файлів. |
| {0} files could not be moved.<br>_(few form)_ | Не вдалося перемістити {0} файли. |
| {0} file could not be deleted. | Не вдалося видалити {0} файл. |
| {0} files could not be deleted. | Не вдалося видалити {0} файлів. |
| {0} files could not be deleted.<br>_(few form)_ | Не вдалося видалити {0} файли. |
| {0} {1} moved to: {2} | {0} {1} переміщено до: {2} |
| {0} {1} moved to: {2} | {0} {1} переміщено до: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | Залишено без змін {0} файл. Сканування включило його до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | Залишено без змін {0} файлів. Сканування включило їх до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it.<br>_(few form)_ | Залишено без змін {0} файли. Сканування включило їх до списку файлів, які можна безпечно видалити, але остаточна перевірка перед переміщенням або видаленням не змогла це підтвердити. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Переміщено {0} з {1} {2} до {3}, перш ніж ви скасували. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Безповоротно видалено {0} з {1} {2}, перш ніж ви скасували. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Це легко скасувати. Перемістіть їх назад до {InstallerFolder}, і все повернеться як було. |
| {0} {1} permanently deleted | Остаточно видалено {0} {1} |
| {0} {1} permanently deleted | Остаточно видалено {0} {1} |
| Any tip is much appreciated | Будь-які чайові дуже цінні |
| Send _anonymous report | Надіслати _анонімний звіт |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Це додатковий звіт до першого звіту цього комп'ютера. Під час того першого запуску деякі файли довелося залишити без змін, бо Windows Installer, можливо, був зайнятий або мав завдання, що чекали на перезавантаження. Цей звіт показує, як пройшов сьогоднішній запуск, щоб я міг побачити, чи вдалося цього разу очистити ці файли. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Звіт додає ваш результат до [цього графіка] на GitHub, який показує, скільки місця люди звільняють за допомогою InstallerClean. У ньому також є ці технічні відомості, які допомагають мені знаходити помилки: |
| How much space was freed, and how many files were moved or deleted | Скільки місця звільнено і скільки файлів переміщено або видалено |
| How long the scan took, and how long a Move or Delete took and whether it finished | Скільки тривало сканування, скільки тривала операція «Перемістити» або «Видалити» і чи вона завершилася |
| How many files were left alone, and why | Скільки файлів залишено без змін і чому |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Який у вас Windows і яку мову в ньому налаштовано, а також яку версію InstallerClean ви запускали |
| Anything that went wrong | Усе, що пішло не так |
| How many files your first run left alone, and why (only in a rare follow-up report) | Скільки файлів ваш перший запуск залишив без змін і чому (лише в рідкісному додатковому звіті) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Випадковий код, створений для цього звіту, щоб його враховували лише один раз, якщо його надіслано кілька разів |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Окрім цього коду, кожен із цих пунктів — це число або мітка. Ніщо у звіті не вказує на вас, ваш ПК, ваші файли чи програми, і я ніколи не бачу вашу IP-адресу. |
| See exactly what's sent | Переглянути, що саме надсилається |

## Summaries and counts

| English | Українська |
| --- | --- |
| {0} file left alone | {0} файл залишено без змін |
| {0} files left alone | {0} файлів залишено без змін |
| {0} files left alone<br>_(few form)_ | {0} файли залишено без змін |
| {0} unneeded file to clean up | {0} непотрібний файл для очищення |
| {0} unneeded files to clean up | {0} непотрібних файлів для очищення |
| {0} unneeded files to clean up<br>_(few form)_ | {0} непотрібні файли для очищення |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows має запис про {0} файл, якого немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цієї програми може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows має записи про {0} файлів, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do.<br>_(few form)_ | Windows має записи про {0} файли, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Відкрийте «Деталі», щоб дізнатися, що робити. |
| {0} other program | ще {0} програма |
| {0} other programs | ще {0} програм |
| {0} other programs<br>_(few form)_ | ще {0} програми |
| {0} file with no program named in the records | {0} файл, для якого в записах не названо програми |
| {0} files with no program named in the records | {0} файлів, для яких у записах не названо програми |
| {0} files with no program named in the records<br>_(few form)_ | {0} файли, для яких у записах не названо програми |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean перестав чекати на диск {0}, тож залишив без змін усі файли, які не міг перевірити без цього диска. Коли він знову відповідатиме нормально, натисніть «Повторити сканування». |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean перестав чекати на {0}, тож залишив без змін усі файли, які не міг перевірити без цього розташування. Коли доступ знову стане нормальним, натисніть «Повторити сканування». |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean перестав чекати на кілька дисків або мережевих ресурсів ({0}), тож залишив без змін усі файли, які не міг перевірити без них. Коли вони знову відповідатимуть нормально, натисніть «Повторити сканування». |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Коли почалося сканування, Windows Installer був зайнятий, наприклад службою Windows Update або програмою, яку встановлювали чи видаляли, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Коли це завершиться, натисніть «Повторити сканування». |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Коли почалося сканування, Windows Installer ще не завершив попереднє встановлення, тож InstallerClean залишив без змін файли, які він не може перевірити, доки воно не завершиться. Перезавантажте Windows. Встановлення, яке чекає на перезавантаження, продовжиться після нього, а InstallerClean перевірить знову, коли ви наступного разу його запустите. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож InstallerClean залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не зміг визначити, які саме, тож залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows відмовив InstallerClean у праві перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean не зміг прочитати параметр Windows, який він перевіряє, тож не зміг визначити, чи був зайнятий Windows Installer або чи мав він роботу, що чекала на перезавантаження, коли почалося сканування. InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування. Windows повідомив про помилку: {0} (помилка {1}). InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows. InstallerClean перевірить знову, коли ви наступного разу його запустите. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Коли почалося сканування, у Windows Installer було щось незавершене, тож InstallerClean залишив без змін файли, які він не може перевірити, доки це не завершиться. Коли це завершиться, натисніть «Повторити сканування». |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | Під час сканування годинник цього комп'ютера пішов назад або відстав, тож InstallerClean не чіпав файлів, щодо яких не зміг визначити, чи їх щойно додано або змінено. Натисніть «Повторити сканування». |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там.<br><br>Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там.<br><br>Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там.<br><br>Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean не зміг до кінця переглянути власну папку {0} у пошуках файлів, залишених там попередньою операцією «Перемістити» або «Видалити», тож деякі файли можуть і досі перебувати не в тій папці. Усі файли .msi та .msp у ній мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін. InstallerClean повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| {0} of {1} {2} | {0} з {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} для очищення ({2}) |
| {0} file left alone ({1}) | {0} файл залишено без змін ({1}) |
| {0} files left alone ({1}) | {0} файлів залишено без змін ({1}) |
| {0} files left alone ({1})<br>_(few form)_ | {0} файли залишено без змін ({1}) |
| {0} missing | {0} відсутній |
| {0} missing | {0} відсутніх |
| {0} missing<br>_(few form)_ | {0} відсутні |

## Confirmation dialogs

| English | Українська |
| --- | --- |
| Move {0} {1} ({2})? | Перемістити {0} {1} ({2})? |
| This file will be moved to: | Цей файл буде переміщено до: |
| These files will be moved to: | Ці файли буде переміщено до: |
| Delete {0} {1} ({2})? | Видалити {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Цей файл буде видалено назавжди. Це безпечно, але якщо хочете резервну копію, скористайтеся «Перемістити». |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Ці файли буде видалено назавжди. Це безпечно, але якщо хочете резервну копію, скористайтеся «Перемістити». |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Ця папка на тому самому диску, тож місце не повернеться, доки ви її не видалите. Виберіть натомість папку на іншому диску, якщо хочете отримати місце одразу. |

## Error messages

| English | Українська |
| --- | --- |
| This is also recorded in {0}. | Це також записується до {0}. |
| Access denied | Відмовлено в доступі |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows відмовив InstallerClean у доступі, тому роботу було зупинено. Нічого не було видалено.<br><br>InstallerClean уже працював від імені адміністратора, тож запускати його так ще раз не допоможе. Windows не повідомляє нічого більше про те, що саме відмовило в доступі, тож немає нічого конкретного, що варто спробувати. |
| InstallerClean stopped | InstallerClean зупинився |
| Scan failed | Збій сканування |
| Nothing has been removed. | Нічого не було видалено. |
| No file has been listed as safe to delete and nothing has been removed. | Жоден файл не включено до списку тих, які можна безпечно видалити, і нічого не прибрано. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Деякі записи Windows Installer на цьому комп'ютері не вдалося прочитати, тож InstallerClean не може визначити, які файли в {InstallerFolder} досі потрібні, і зупинився. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer не дозволив InstallerClean перелічити встановлене. InstallerClean уже працював від імені адміністратора, тож запуск від імені адміністратора ще раз нічого не змінить. Без цього списку немає безпечного способу визначити, які кешовані файли ще потрібні, тож InstallerClean зупинився. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer не зміг надати InstallerClean читабельний список встановлених програм: він прочитав {1} {2}, а потім один запис повернувся нечитабельним (код помилки {0}). Замість того щоб працювати зі списком, прочитаним лише частково, InstallerClean зупинився. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer так і не повідомив про кінець списку встановлених програм: InstallerClean прочитав {2} {3}, а потім припинив спроби після {0} записів (останній код помилки {1}). Списку без кінця довіряти не можна, тож InstallerClean зупинився. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer так і не повідомив про кінець списку виправлень однієї програми: InstallerClean прочитав {2} {3}, а потім припинив спроби після {0} записів (останній код помилки {1}). Списку без кінця довіряти не можна, тож InstallerClean зупинився. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean не зміг зіставити записи Windows Installer із вмістом {InstallerFolder}. Майже нічого з того, на що вказують записи, там немає, і майже нічого з того, що там є, не названо жодним записом, тож про жоден файл не вдалося показати, що він непотрібний. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean не зміг зіставити записи Windows Installer із вмістом {InstallerFolder}. У папці є файли, але жоден запис не вказує ні на що всередині неї, тож про жоден файл не вдалося показати, що він непотрібний. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean не може просканувати {InstallerFolder} на цьому ПК. Windows повідомляє, що ця папка розташована в {0}, а InstallerClean сканує папку Installer, лише якщо Windows вказує для неї її власний шлях. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows повідомляє, що {InstallerFolder} на цьому ПК не існує, тому InstallerClean зупинився. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows повідомив про помилку, коли InstallerClean намагався отримати список файлів у {InstallerFolder}, тому InstallerClean не зміг отримати повний список і зупинився. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean не зміг прочитати достатньо записів Windows Installer, щоб напевно знати, що ще потрібно: список встановлених програм повернувся неповним, а читання тих самих записів прямо з реєстру теж призвело до помилок. Файл міг видаватися осиротілим лише тому, що запис, який його називає, виявився одним із нечитабельних, тож InstallerClean зупинився. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean не зміг отримати від Windows справжній шлях до {InstallerFolder}, тож про жоден файл не вдалося показати, що він усередині, і жоден не було включено до списку тих, які можна безпечно видалити. Це сканування нічого не знайшло через невдачу тієї перевірки, а не тому, що папка чиста. |
| Invalid destination | Недійсне призначення |
| Move stopped | Переміщення зупинено |
| Delete stopped | Видалення зупинено |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean зупинився, бо записи Windows Installer постійно змінювалися, поки він перевіряв файли; так буває, коли програми встановлюються або оновлюються. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean зупинився, бо Windows не дозволив йому стежити за розділами реєстру, у яких Windows Installer зберігає свої записи, тож він не може визначити, чи змінюються вони під час його роботи. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean не зміг створити потрібну йому папку в {InstallerFolder} (помилка Windows {0}), тож нічого не перемістив і не видалив. Спробуйте ще раз. Якщо це повторюється, будь ласка, повідомте мені про це через «Повідомити про проблему» у вікні «Про програму», вказавши номер помилки. |
| Couldn't use that backup folder | Не вдалося використати цю папку резервних копій |
| Move failed | Не вдалося перемістити |
| Delete failed | Не вдалося видалити |
| Setting not saved | Налаштування не збережено |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Не вдалося зберегти зміну. Під час наступного запуску InstallerClean повернеться до попереднього налаштування. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | Мову не змінено, бо InstallerClean не вдалося зберегти налаштування. |
| The destination cannot be inside the Windows Installer folder. | Призначення не може бути всередині папки Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Призначення {0} вказує всередину системної папки Windows. Виберіть шлях поза %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% і %ProgramData%. |
| Not enough space | Недостатньо місця |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | У {0} не вистачає місця<br><br>Потрібно: {1}<br>Доступно: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | У вас немає дозволу на запис у {0}.<br>Спробуйте папку у вашому профілі користувача або на диску, який вам належить. |
| The path {0} is too long for Windows. Pick a shorter path. | Шлях {0} задовгий для Windows. Виберіть коротший шлях. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Папки {0} не існує, і її не вдалося створити. Перевірте літеру диска або мережевий шлях. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows не може записати в {0}.<br>Деталі у {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows не може записати в {0}. Не вдалося записати журнал збоїв. |
| Cannot write to {0}.<br>Details in {1}. | Не вдається записати в {0}.<br>Деталі у {1}. |
| Cannot write to {0}. The crash log could not be written. | Не вдається записати в {0}. Не вдалося записати журнал збоїв. |
| File no longer exists. | Файл більше не існує. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean не зміг перемістити цей файл, бо Windows не дозволив йому прибрати з папки резервних копій його власну попередню копію. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean не зміг перемістити ці файли, бо Windows не дозволив йому прибрати з папки резервних копій його власні попередні копії. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Цей файл зберігається особливим чином, а такі InstallerClean не чіпає, тож його залишено без змін. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Ці файли зберігаються особливим чином, а такі InstallerClean не чіпає, тож їх залишено без змін. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Цей файл міститься не безпосередньо в папці Windows Installer, тож його залишено без змін. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Ці файли містяться не безпосередньо в папці Windows Installer, тож їх залишено без змін. |
| Windows refused InstallerClean access, so this file was left in place. | Windows відмовив InstallerClean у доступі, тож цей файл залишено на місці. |
| Windows refused InstallerClean access, so these files were left in place. | Windows відмовив InstallerClean у доступі, тож ці файли залишено на місці. |
| Another program is using this file, so it was left in place. Try again later. | Цей файл використовує інша програма, тож його залишено на місці. Спробуйте пізніше. |
| Another program is using these files, so they were left in place. Try again later. | Ці файли використовує інша програма, тож їх залишено на місці. Спробуйте пізніше. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Цей файл постійно змінювався, поки InstallerClean з ним працював, тож його залишено на місці. Спробуйте пізніше. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Ці файли постійно змінювалися, поки InstallerClean з ними працював, тож їх залишено на місці. Спробуйте пізніше. |
| Reading or writing this file failed, so it was left in place. | Не вдалося прочитати або записати цей файл, тож його залишено на місці. |
| Reading or writing these files failed, so they were left in place. | Не вдалося прочитати або записати ці файли, тож їх залишено на місці. |
| Something unexpected went wrong with this file, so it was left in place. | З цим файлом сталося щось непередбачене, тож його залишено на місці. |
| Something unexpected went wrong with these files, so they were left in place. | З цими файлами сталося щось непередбачене, тож їх залишено на місці. |
| One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself. | Один файл ({0}) опинився не в тій папці. В останню мить InstallerClean побачив, що цей файл треба залишити без змін, але Windows не дозволив повернути файл на місце.<br><br>Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean спробує повернути його під час наступного сканування, або Ви можете повернути його самі. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Відмова перемістити файли до папки Windows Installer (призначення: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Папка резервних копій має бути повним шляхом до папки, що починається з літери диска або мережевого ресурсу (наприклад, D:\Backup або \\server\backup). InstallerClean не може використати цей: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean більше не зміг підтвердити папку резервних копій і зупинився. Перевірте {0}, потім «Повторити сканування» і спробуйте ще раз. |
| Cannot write to {0}. | Не вдається записати в {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Ви можете зберігати файли в {0}, але не можете знову їх відкрити, тому InstallerClean не переміщуватиме туди файли. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} веде до {1} через посилання, а Windows наразі не дозволяє InstallerClean використовувати такі посилання. Натомість виберіть {1} як папку резервних копій. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} проходить через посилання, а Windows наразі не дозволяє InstallerClean використовувати такі посилання. Закрийте InstallerClean, відкрийте його знову й виберіть папку ще раз або виберіть папку, яка не розташована за посиланням. |
| A file called '{0}' is already in the backup folder. | Файл з іменем «{0}» уже є в папці резервних копій. |

## Update check

| English | Українська |
| --- | --- |
| Check for updates | Перевірити оновлення |
| Checking... | Перевірка... |
| Up to date. | Актуальна версія. |
| InstallerClean {0} is available. You have {1}. | Доступна версія InstallerClean {0}. У вас версія {1}. |
| It's strongly recommended to use the latest version. | Настійно рекомендуємо використовувати найновішу версію. |
| Download it from GitHub | Завантажити з GitHub |
| Download .NET Framework 4.8 from Microsoft | Завантажити .NET Framework 4.8 з сайту Microsoft |
| Update now | Оновити зараз |
| InstallerClean will close, update, then open and scan again. | InstallerClean закриється, оновиться, знову відкриється і повторить сканування. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Цю копію встановлено через Scoop. Щоб оновити її, закрийте InstallerClean і виконайте: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Цю копію встановлено через Scoop для всіх користувачів. Щоб оновити її, закрийте InstallerClean, відкрийте термінал від імені адміністратора і виконайте: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Для цієї версії потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім відкрийте InstallerClean, щоб виконати оновлення. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} не можна встановити автоматично. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean не може визначити, чи встановила його власна програма встановлення, тому не може оновитися. |
| Copied | Скопійовано |
| Couldn't copy it. Select the command and copy it yourself. | Не вдалося скопіювати. Виділіть команду й скопіюйте її вручну. |
| _Continue without updating | _Продовжити без оновлення |
| Downloading InstallerClean {0}... | Завантаження InstallerClean {0}... |
| Checking the download... | Перевірка завантаженого файлу... |
| The update couldn't be downloaded. | Не вдалося завантажити оновлення. |
| The update couldn't be installed. | Не вдалося встановити оновлення. |
| What's new | Що нового |
| Couldn't reach GitHub. Check your internet connection and try again. | Не вдалося зв'язатися з GitHub. Перевірте інтернет-з'єднання та спробуйте ще раз. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Перевірка оновлень отримала помилку замість сторінки випусків GitHub. Спробуйте пізніше або відкрийте [сторінку випусків] у браузері. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Перевірка оновлень не змогла визначити з відповіді GitHub, яка версія найновіша. Спробуйте пізніше або відкрийте [сторінку випусків] у браузері. |
| The check timed out. Your connection to GitHub may be slow; try again. | Час перевірки вичерпано. Можливо, ваше з'єднання з GitHub повільне; спробуйте ще раз. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Перевірка не вдалася з невідомої причини. Деталі у {0}, якщо вам потрібно про це повідомити. |
| The check failed for an unknown reason. The crash log could not be written. | Перевірка не вдалася з невідомої причини. Не вдалося записати журнал збоїв. |

## Opening links in your browser

| English | Українська |
| --- | --- |
| Couldn't open your browser | Не вдалося відкрити ваш браузер |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Посилання в буфері обміну, тож ви можете вставити його самі:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean також не зміг скопіювати посилання в буфер обміну, ось воно:<br><br>{0} |

## Startup and crashes

| English | Українська |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Уже працює. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Сталася неочікувана помилка, і InstallerClean потрібно закрити.<br><br>{0}<br><br>Деталі записано до:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Сталася неочікувана помилка, і InstallerClean потрібно закрити.<br><br>{0}<br><br>Не вдалося записати журнал збоїв. |
| Startup error | Помилка запуску |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean не запуститься, тому що поруч із ним є файл з назвою {0}, а InstallerClean не постачається з таким файлом. Видаліть цей файл, а потім знову запустіть InstallerClean.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | Для InstallerClean потрібна Windows 10 версії 1607 або новішої чи Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | Для InstallerClean потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову відкрийте InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | Не вдалося запустити ({0}). Деталі записано до:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Не вдалося запустити ({0}). Не вдалося записати журнал збоїв. |
| Administrator rights needed | Потрібні права адміністратора |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean потрібні права адміністратора, щоб бачити всі програми, встановлені на цьому ПК, а його запущено не від імені адміністратора, тож сканування не буде. Нічого не змінено.<br><br>Запустіть InstallerClean знову від імені адміністратора. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log збирає необроблені винятки InstallerClean.<br># За підвищених прав повідомлення про винятки платформи можуть<br># містити шляхи до файлів поточного сеансу (зокрема профілі інших<br># користувачів, перелічені запитами Windows Installer). Повідомлення<br># про мережеві збої під час перевірки оновлень або надсилання журналу<br># результатів можуть містити URL призначення та розв'язану IP-адресу<br># чи адресу проксі. Записи про нечитані записи Windows Installer<br># можуть містити SID облікового запису Windows (S-1-5-21-...) і коди<br># продуктів встановленого ПЗ.<br># Приберіть усі три види відомостей, перш ніж додавати цей файл до<br># публічного звіту про помилку.<br> |

## Tooltips (hover text)

| English | Українська |
| --- | --- |
| Any tip is much appreciated | Будь-які чайові дуже цінні |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Скасування запитано. InstallerClean чекає, доки поточний крок дійде до точки зупинки. Це може тривати кілька секунд під час інтенсивного вводу-виводу чи звернення до бази даних MSI. |
| Close | Закрити |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Насправді за InstallerClean варто було б брати гроші: на нього пішло дуже багато праці. Але я хочу, щоб він залишався безкоштовним і допомагав якомога більшій кількості людей. Ваша підтримка надає всьому цьому сенсу, і я дуже за неї вдячний. |
| A star helps other people find it | Зірка допомагає іншим знайти InstallerClean |
| Minimise | Згорнути |
| Move the unneeded files to the backup folder | Переміщує непотрібні файли до папки резервних копій |
| Move the unneeded files to a backup folder. You'll choose it next. | Переміщує непотрібні файли до папки резервних копій. Ви оберете її наступним кроком. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Переміщує непотрібні файли до папки резервних копій. Вона на тому самому диску, тож місце звільниться лише після того, як ви видалите цю папку. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Назавжди видаляє непотрібні файли. Скористайтеся «Перемістити», якщо хочете спершу переконатися, що все гаразд. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Назва суб'єкта з вбудованого сертифіката Authenticode. Ланцюжок не перевірено. |
| Change language. The program will restart. | Змінити мову. Програму буде перезапущено. |

## Screen reader labels

| English | Українська |
| --- | --- |
| Leave a tip | Залишити чайові |
| Leave a tip | Залишити чайові |
| Leave a tip | Залишити чайові |
| Cancel operation | Скасувати операцію |
| Cancel scan | Скасувати сканування |
| Cancel startup scan | Скасувати сканування під час запуску |
| Carry on without it, drive {0} | Продовжити без очікування, диск {0} |
| Carry on without it, {0} | Продовжити без очікування, {0} |
| Close | Закрити |
| Close window | Закрити вікно |
| Close result and return to main window | Закрити результат і повернутися до головного вікна |
| Leave a star on github | Лишити зірку на github |
| Minimise | Згорнути |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | «Видалити назавжди» прибирає непотрібні файли. «Скасувати» закриває вікно, нічого не видаляючи. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | «Перемістити» кладе непотрібні файли до обраної папки призначення. «Скасувати» лишає їх там, де вони є. |
| Say thanks | Подякувати |
| Check for updates | Перевірити оновлення |
| Checks github's releases page for a newer version. | Перевіряє на сторінці випусків github, чи є новіша версія. |
| Opens the readme on github in your browser. | Відкриває readme на github у вашому браузері. |
| Opens this version's release page on github in your browser. | Відкриває сторінку цієї версії на github у вашому браузері. |
| Opens the issue tracker on github.com in your browser. | Відкриває список проблем (Issues) на github.com у вашому браузері. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Показує ліцензії шрифтів, значків і коду, що входять до InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Якщо позначено, InstallerClean під час запуску перевіряє на github наявність новішої версії. |
| Download it from github | Завантажити з github |
| Opens InstallerClean's releases on github in your browser, newest first. | Відкриває випуски InstallerClean на github у вашому браузері, починаючи з найновішого. |
| Download .NET Framework 4.8 from Microsoft | Завантажити .NET Framework 4.8 з сайту Microsoft |
| Copy the command | Копіювати команду |
| Scoop's update command | Команда оновлення Scoop |
| Opens the licence file on github.com in your browser. | Відкриває файл ліцензії на github.com у вашому браузері. |
| Backup folder | Папка резервних копій |
| Patches | Виправлення |
| Product details | Деталі продукту |
| Backup folder | Папка резервних копій |
| Operation progress | Перебіг операції |
| Scan {InstallerFolder} again | Просканувати {InstallerFolder} ще раз |
| Scanning progress | Перебіг сканування |
| Startup scan progress | Перебіг сканування під час запуску |
| Details, unneeded files | Деталі, непотрібні файли |
| Available for cleanup. | Доступні для очищення. |
| Details, files left alone | Деталі, файли, залишені без змін |
| Read-only inventory. | Лише для перегляду. |
| Sorted by {0}, ascending | Відсортовано за {0}, за зростанням |
| Sorted by {0}, descending | Відсортовано за {0}, за спаданням |
| Scan results | Результати сканування |
| Result details | Деталі результату |
| File details | Деталі файлу |
| Product details | Відомості про продукт |
| Dialog text | Текст діалогу |
| Waiting for a drive or share | Очікування диска або мережевого ресурсу |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Файли, які не вдалося обробити |
| Explains this folder, and how to recover a file, in the README | Пояснює цю папку і як відновити файл, у README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Натисніть Alt+{1}, щоб продовжити без очікування. {2} |
| What the report holds | Що містить звіт |
| What the report holds | Що містить звіт |
| Change language | Змінити мову |
| The program will restart. | Програму буде перезапущено. |

## File picker

| English | Українська |
| --- | --- |
| Choose destination folder for moved files | Виберіть папку призначення для переміщених файлів |

## Version

| English | Українська |
| --- | --- |
| Version {0} | Версія {0} |

## Word forms (singular and plural)

| English | Українська |
| --- | --- |
| file | файл |
| files | файлів |
| files<br>_(few form)_ | файли |
| error | помилка |
| errors | помилок |
| errors<br>_(few form)_ | помилки |
| package | пакет |
| packages | пакетів |
| packages<br>_(few form)_ | пакети |
| product | продукт |
| products | продуктів |
| products<br>_(few form)_ | продукти |
| patch | виправлення |
| patches | виправлень |
| patches<br>_(few form)_ | виправлення |

## Sizes and times

| English | Українська |
| --- | --- |
| ,  | ,  |
|  and  |  і  |
| drive {0} | диск {0} |
| .  | .  |
| {0} TB | {0} ТБ |
| {0} GB | {0} ГБ |
| {0} MB | {0} МБ |
| {0} KB | {0} КБ |
| {0} B | {0} Б |
| {0:F0}ms | {0:F0} мс |
| {0:F1}s | {0:F1} с |
| less than a second | менш ніж секунду |
| {0:F1} seconds | {0:F1} секунди |

## Command-line tool (installerclean-cli)

| English | Українська |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Не вдається використати {0} як папку резервних копій: вона веде до {1} через посилання, яке Windows наразі не дозволяє InstallerClean використовувати. Натомість використайте {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Не вдається використати {0} як папку резервних копій: вона проходить через посилання, яке Windows наразі не дозволяє InstallerClean використовувати. Запустіть InstallerClean знову або використайте папку, яка не розташована за посиланням. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | Для InstallerClean потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову запустіть InstallerClean. |
| Error: unknown argument '{0}' | Помилка: невідомий аргумент «{0}» |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Помилка: неочікуваний зайвий аргумент «{0}». Якщо в шляху до папки призначення є пробіл, візьміть увесь шлях у лапки: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Помилка: неочікуваний зайвий аргумент «{0}». /s і /d не приймають інших аргументів, і за один запуск можна використати лише один ключ. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Помилка: неочікуваний зайвий аргумент «{0}». /putback не приймає інших аргументів. |
| Cancelling... | Скасування... |
| Cancelled. | Скасовано. |
| Error: unexpected failure ({0}). Details written to {1}. | Помилка: неочікуваний збій ({0}). Подробиці записано до {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Помилка: неочікуваний збій ({0}). Журнал збою записати не вдалося. |
| Scanning {InstallerFolder}... | Сканування {InstallerFolder}... |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Повернено до {InstallerFolder}, де йому й місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила його не в тій папці. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Повернено до {InstallerFolder}, де їм і місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила їх не в тій папці. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там. Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Повернено до {InstallerFolder}, де йому й місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила його не в тій папці. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Повернено до {InstallerFolder}, де їм і місце: {0}. Попередня операція «Перемістити» або «Видалити» залишила їх не в тій папці. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Один файл ({0}) перебуває не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила його там. Він має бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежить у {1}. InstallerClean не зміг повернути його цього разу й повторить спробу під час наступного сканування, або Ви можете повернути його самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} файлів ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself.<br>_(few form)_ | {2} файли ({0}) перебувають не в тій папці. Попередня операція «Перемістити» або «Видалити» залишила їх там. Вони мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін, але зараз лежать у {1}. InstallerClean не зміг повернути їх цього разу й повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean не зміг до кінця переглянути власну папку {0} у пошуках файлів, залишених там попередньою операцією «Перемістити» або «Видалити», тож деякі файли можуть і досі перебувати не в тій папці. Усі файли .msi та .msp у ній мають бути в {InstallerFolder}, разом з іншими файлами, залишеними без змін. InstallerClean повторить спробу під час наступного сканування, або Ви можете повернути їх самі. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Очікування, доки інший запуск InstallerClean завершить повертати файли до {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Інший запуск InstallerClean ще повертав файли до {InstallerFolder}, тож це сканування продовжилося, не чекаючи, доки він завершиться. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Цей запуск нічого не повернув: інший запуск InstallerClean ще повертав файли до {InstallerFolder}, коли цей перестав на нього чекати. |
| Found {0} unneeded {1} to clean up ({2}). | Знайдено {0} непотрібних {1} для очищення ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(one form)_ | Знайдено {0} непотрібний {1} для очищення ({2}). |
| Found {0} unneeded {1} to clean up ({2}).<br>_(few form)_ | Знайдено {0} непотрібні {1} для очищення ({2}). |
| No unneeded files identified. | Непотрібних файлів не виявлено. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows має запис про {0} файл, якого немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цієї програми може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows має записи про {0} файлів, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії цієї програми, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it.<br>_(few form)_ | Windows має записи про {0} файли, яких немає в {InstallerFolder}: {1}. У щоденній роботі це не заважає, але оновлення чи видалення цих програм може не виконатися. Щоб повернути файл, вам потрібен інсталятор тієї версії цієї програми, яку ви вже маєте, від виробника програми. Новіша версія не підійде: їй довелося б спершу видалити ту, що у вас є, а саме цьому крокові й потрібен цей файл. Видалити спершу теж не вийде, з тієї самої причини. Звичайне відкриття інсталятора не допоможе. Для інсталятора .msi запустіть від імені адміністратора msiexec /fv "&lt;шлях до інсталятора&gt;"; для .exe запустіть його й оберіть «Відновити» (Repair), якщо така пропозиція є. Це має повернути файл і залишити ваші налаштування недоторканими, але Microsoft цього не гарантує. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean перестав чекати на диск {0}, тож залишив без змін усі файли, які не міг перевірити без цього диска. Коли він почне відповідати нормально, запустіть команду ще раз. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean перестав чекати на {0}, тож залишив без змін усі файли, які не міг перевірити без цього розташування. Коли доступ стане нормальним, запустіть команду ще раз. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean перестав чекати на кілька дисків або мережевих ресурсів ({0}), тож залишив без змін усі файли, які не міг перевірити без них. Коли вони почнуть відповідати нормально, запустіть команду ще раз. |
| Deleting {0} unneeded {1}... | Триває видалення: {0} непотрібних {1}... |
| Deleting {0} unneeded {1}...<br>_(one form)_ | Триває видалення: {0} непотрібний {1}... |
| Deleting {0} unneeded {1}...<br>_(few form)_ | Триває видалення: {0} непотрібні {1}... |
| Permanently deleted {0} unneeded {1}. | Остаточно видалено {0} непотрібних {1}. |
| Permanently deleted {0} unneeded {1}.<br>_(one form)_ | Остаточно видалено {0} непотрібний {1}. |
| Permanently deleted {0} unneeded {1}.<br>_(few form)_ | Остаточно видалено {0} непотрібні {1}. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Помилка: не вказано розташування для переміщення. Скористайтеся /m ШЛЯХ. (Типове значення, задане в графічному інтерфейсі, діє лише для поточного користувача і не застосовується до запусків за розкладом чи від імені службового облікового запису.) |
| Error: destination cannot be inside the Windows Installer folder. | Помилка: призначення не може бути всередині папки Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Помилка: призначення має бути повним шляхом. Отримано: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Помилка: призначення {0} вказує всередину системної папки Windows. Виберіть шлях поза %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% і %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Помилка: недостатньо місця в {0}. Для переміщення цих файлів потрібно {1}, а вільно {2}. Нічого не переміщено. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Помилка: зараз щось використовує Windows Installer, наприклад служба Windows Update або програма, яку встановлюють чи видаляють. /m і /d заблоковано на цей час. Спробуйте ще раз, коли це завершиться. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Помилка: Windows Installer не завершив попереднє встановлення. /m і /d заблоковано, тож InstallerClean не чіпатиме {InstallerFolder}. Перезавантажте Windows, а потім запустіть команду ще раз. Встановлення, яке чекає на перезавантаження, продовжиться після нього. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Помилка: Windows чекає на наступне перезавантаження, щоб внести зміну в {InstallerFolder} ({0}). /m і /d заблоковано. Перезавантажте Windows, а потім спробуйте ще раз. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Помилка: Windows чекає на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не може визначити, які саме, тож не може виключити, що вони в {InstallerFolder}. /m і /d заблоковано. Перезавантажте Windows, а потім спробуйте ще раз. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Помилка: InstallerClean не зміг прочитати одне зі значень реєстру, які перевіряє перед тим, як торкатися {InstallerFolder}, тож не може визначити, чи зайнятий Windows Installer, чи має він роботу, що чекає на перезавантаження. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо читання й далі не вдається, це не та машина, яку InstallerClean може очистити. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Помилка: InstallerClean не зміг перевірити, чи зайнятий Windows Installer, тож не може виключити встановлення, що триває. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо перевірка й далі не вдається, це не та машина, яку InstallerClean може очистити. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Помилка: InstallerClean не зміг перевірити, чи зайнятий Windows Installer, бо Windows повідомив про помилку: {0} (помилка {1}), тож не може виключити встановлення, що триває. /m і /d заблоковано. Перезавантажте Windows і спробуйте ще раз. Якщо перевірка й далі не вдається, це не та машина, яку InstallerClean може очистити. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Помилка: Windows Installer все ще працює: так буває протягом кількох хвилин після встановлення, оновлення або видалення програми, а також увесь час, поки вікно інсталятора залишається відкритим. /m і /d заблоковано, доки він не зупиниться. Спробуйте ще раз за кілька хвилин. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Помилка: у Windows Installer є щось незавершене, тож /m і /d заблоковано, а InstallerClean не чіпатиме {InstallerFolder}. Спробуйте ще раз, коли це владнається. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Очікування, доки Windows Installer завершить роботу. Коли це станеться, InstallerClean продовжить сам. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Очікування, доки Windows Installer зупиниться. Зазвичай він сам зупиняється за кілька хвилин, і тоді InstallerClean продовжує. Якщо служба Windows Update встановлює оновлення, дочекайтеся завершення. Якщо відкрито вікно встановлення якоїсь програми, завершіть встановлення або закрийте вікно. Або натисніть Ctrl+C, щоб скасувати, і спробуйте пізніше. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Очікування встановлення, яке не завершилося. Якщо нічого не встановлюється, натисніть Ctrl+C і перезавантажте Windows. |
| Checking the remaining files again. | Повторна перевірка решти файлів. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Помилка: Windows Installer був зайнятий протягом 30 хвилин, тож InstallerClean зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. Щоб продовжити, запустіть команду ще раз пізніше. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Помилка: записи Windows Installer постійно змінювалися, поки InstallerClean перевіряв файли, що буває, коли програми встановлюються або оновлюються, тож він зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. Спробуйте ще раз, коли встановлення завершаться. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Помилка: Windows не дозволив InstallerClean стежити за розділами реєстру, у яких Windows Installer зберігає свої записи, тож InstallerClean не може визначити, чи змінюються вони під час його роботи, і він зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Помилка: InstallerClean не зміг створити потрібну йому папку в {InstallerFolder} (помилка Windows {0}), тож нічого не перемістив і не видалив. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож InstallerClean зупинився. Файли, які він уже перемістив або видалив, залишаються переміщеними або видаленими. Решту файлів не зачеплено. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Коли почалося сканування, Windows Installer був зайнятий, наприклад службою Windows Update або програмою, яку встановлювали чи видаляли, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Коли це завершиться, запустіть команду ще раз. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Коли почалося сканування, Windows Installer ще не завершив попереднє встановлення, тож InstallerClean залишив без змін файли, які він не може перевірити, доки воно не завершиться. Перезавантажте Windows, а потім запустіть команду ще раз. Встановлення, яке чекає на перезавантаження, продовжиться після нього. Якщо це повідомлення з'явиться знову, ще раз запустіть інсталятор програми, яку встановлювали чи видаляли, і Windows Installer запропонує скасувати зміни, внесені встановленням, яке він не завершив. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб внести зміну в {InstallerFolder}, тож InstallerClean залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows, а потім запустіть команду ще раз. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Коли почалося сканування, Windows чекав на наступне перезавантаження, щоб змінити якісь файли, і InstallerClean не зміг визначити, які саме, тож залишив без змін файли, які він не може перевірити, доки цю зміну не буде внесено. Перезавантажте Windows, а потім запустіть команду ще раз. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows відмовив InstallerClean у праві перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean не зміг прочитати параметр Windows, який він перевіряє, тож не зміг визначити, чи був зайнятий Windows Installer або чи мав він роботу, що чекала на перезавантаження, коли почалося сканування. InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування, тож залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean не зміг перевірити, чи був зайнятий Windows Installer, коли почалося сканування. Windows повідомив про помилку: {0} (помилка {1}). InstallerClean залишив без змін файли, які він не може перевірити, доки Windows Installer зайнятий. Перезавантажте Windows, а потім запустіть команду ще раз. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Коли почалося сканування, у Windows Installer було щось незавершене, тож InstallerClean залишив без змін файли, які він не може перевірити, доки це не завершиться. Коли це завершиться, запустіть команду ще раз. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | Під час сканування годинник цього комп'ютера пішов назад або відстав, тож InstallerClean не чіпав файлів, щодо яких не зміг визначити, чи їх щойно додано або змінено. Запустіть команду ще раз. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож він не зміг виключити, що файл знадобиться в процесі. Нічого не було видалено. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Помилка: Windows відмовив InstallerClean у праві перевірити, чи зайнятий Windows Installer, тож він не зміг виключити, що файл знадобиться в процесі. Нічого не було переміщено. |
| Moving {0} unneeded {1} to {2}... | Триває переміщення до {2}: {0} непотрібних {1}... |
| Moving {0} unneeded {1} to {2}...<br>_(one form)_ | Триває переміщення до {2}: {0} непотрібний {1}... |
| Moving {0} unneeded {1} to {2}...<br>_(few form)_ | Триває переміщення до {2}: {0} непотрібні {1}... |
| Moved {0} unneeded {1}. | Переміщено {0} непотрібних {1}. |
| Moved {0} unneeded {1}.<br>_(one form)_ | Переміщено {0} непотрібний {1}. |
| Moved {0} unneeded {1}.<br>_(few form)_ | Переміщено {0} непотрібні {1}. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Переконайтеся, що ваші програми досі оновлюються та видаляються як звичайно, а потім видаліть {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Ви можете видалити зайву копію файлу інсталятора, яку InstallerClean залишив у вашій папці резервних копій: {0}. Сам файл не переміщено, і він досі міститься в {InstallerFolder}. Windows не дозволив InstallerClean видалити копію. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Ви можете видалити зайві копії файлів інсталятора, які InstallerClean залишив у вашій папці резервних копій: {0}. Самі файли не переміщено, і вони досі містяться в {InstallerFolder}. Windows не дозволив InstallerClean видалити копії. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean безкоштовний. Якщо він допоміг, чайові будуть дуже доречні: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Оновити зараз? Настійно рекомендуємо використовувати найновішу версію. [{0}/{1}] |
| Y | Т |
| N | Н |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Відповіді немає вже хвилину, тому InstallerClean оновлюється без запитань, як під час запуску, коли відповідати нікому. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Надіслати анонімний звіт про цей запуск? Його збережено в {0}. Введіть ?, щоб побачити, що в ньому. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Надіслати анонімний додатковий звіт до першого звіту цього комп'ютера? Під час того першого запуску деякі файли довелося залишити без змін, бо Windows Installer, можливо, був зайнятий або мав завдання, що чекали на перезавантаження. Цей звіт показує, як пройшов сьогоднішній запуск. Його збережено в {0}. Введіть ?, щоб побачити, що в ньому. [{1}/{2}/?] |
| the chart at {0} | графіка за адресою {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Звіт додає ваш результат до {0}, який показує, скільки місця люди звільняють за допомогою InstallerClean. У ньому також є ці технічні відомості, які допомагають мені знаходити помилки: |
| The full report is printed below. | Повний звіт виведено нижче. |
| Report sent. Thank you. | Звіт надіслано. Дякую. |
| Report not sent. | Звіт не надіслано. |
| No answer after a minute. | Відповіді немає вже хвилину. |
| Cancelled while sending the report. It may have arrived anyway. | Скасовано під час надсилання звіту. Він усе одно міг дійти. |
| The report could not be sent. It is kept in {0}. | Не вдалося надіслати звіт. Його збережено в {0}. |
| Sending a report left waiting by an earlier run. | Надсилається звіт, що чекає на надсилання ще з раннішого запуску. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | Нова версія просканує й покаже список знайденого, нічого не видаляючи. Щоб видалити, потім знову запустіть /d. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | Нова версія просканує й покаже список знайденого, нічого не переміщуючи. Щоб перемістити, потім знову запустіть /m. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean використовується, тому зараз не може оновитися. |
| Running {0} with InstallerClean {1} instead. | Натомість команду {0} буде виконано в InstallerClean {1}. |
| The newer version couldn't be run. | Не вдалося запустити новішу версію. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Команду {0} буде виконано в InstallerClean {1}. Після завершення ця версія замінить поточну копію. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Для цієї версії потрібен .NET Framework 4.8. Встановіть його з сайту Microsoft, перезавантажте комп'ютер, а потім знову запустіть InstallerClean, щоб виконати оновлення. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Це легко скасувати. Перемістіть їх з {0} назад до {InstallerFolder}, і все повернеться як було. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean більше не зміг підтвердити папку резервних копій і зупинився. Перевірте {0}, потім запустіть команду ще раз. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Інший процес InstallerClean утримує блокування єдиного екземпляра (вікно програми, інший запуск із командного рядка або програма видалення InstallerClean). Вихід 75 (тимчасовий); можна безпечно повторити пізніше. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Зупинено після видалення {0} з {1} {2}: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 2 (частково). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Зупинено після переміщення {0} з {1} {2} до {3}: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 2 (частково). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Зупинено до видалення будь-якого файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 75 (тимчасовий). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Зупинено до переміщення будь-якого файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Запустіть ту саму команду ще раз. Вихід 75 (тимчасовий). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Зупинено без видалення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файл, наведений вище, не вдалося видалити. Запустіть ту саму команду ще раз. Вихід 1 (помилка). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Зупинено без видалення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файли, наведені вище (разом {0}), не вдалося видалити. Запустіть ту саму команду ще раз. Вихід 1 (помилка). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Зупинено без переміщення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файл, наведений вище, не вдалося перемістити. Запустіть ту саму команду ще раз. Вихід 1 (помилка). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Зупинено без переміщення жодного файлу: InstallerClean більше не міг бути певним, що жоден інший InstallerClean не виконує дій. Файли, наведені вище (разом {0}), не вдалося перемістити. Запустіть ту саму команду ще раз. Вихід 1 (помилка). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean потрібні права адміністратора, щоб бачити всі програми, встановлені на цьому ПК, а його запущено не від імені адміністратора, тож сканування не буде. Нічого не змінено. Запустіть його знову з командного рядка адміністратора. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean потрібні права адміністратора, щоб повернути файли до {InstallerFolder}, а його запущено не від імені адміністратора, тож він нічого не повернув. Нічого не змінено. Запустіть його знову з командного рядка адміністратора. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Примітка: не вдалося записати до журналу подій. Перевірте дозволи журналу «Програма» чи групову політику. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - очищення {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Прибирає .msi і .msp з кешу, не потрібні жодній встановленій програмі. |
| Needs an elevated (administrator) prompt and won't scan without one. | Потрібен командний рядок адміністратора; інакше сканування не буде. |
| Usage: | Використання: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Показати цю довідку (також приймає /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  Вивести версію (також приймає -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  Вивести повідомлення третіх сторін |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Лише сканувати - список непотрібних |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Видалити непотрібні файли назавжди |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         Перемістити до збереженої папки |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m ШЛЯХ    Перемістити за вказаним шляхом |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli утримує командний рядок до кінця роботи, щоб<br>скрипт або запланована задача могли на нього зачекати. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Папка своя в кожного користувача; запланованим і SYSTEM: /m ШЛЯХ. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Перед скануванням перевіряє, чи є новіша версія InstallerClean, якщо<br>тільки параметр «Автоматично перевіряти оновлення» не вимкнено для<br>облікового запису, від імені якого запущено програму. Якщо її вікно<br>відкрито на екрані, а введення й виведення не перенаправлено, запитує<br>перед оновленням і оновлюється, якщо протягом хвилини ніхто не відповів. В<br>усіх інших випадках, наприклад у запланованій задачі, налаштованій на<br>запуск незалежно від того, чи хтось увійшов у систему, оновлюється без<br>запитань. Додайте /noupdate, щоб пропустити перевірку. |
| Exit codes: | Коди виходу: |
|   0   success: the run did what it was asked |   0   успіх: запуск зробив те, про що просили |
|   1   nothing processed: the run failed or was refused |   1   нічого не оброблено: запуск завершився збоєм або був відхилений |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   частково: щось оброблено, щось ні (збій або Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  тимчасова: запуск заблокувала тимчасова умова (див. повідомлення) |
|   130 cancelled (Ctrl+C) |   130 скасовано (Ctrl+C) |
