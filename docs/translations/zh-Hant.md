# InstallerClean in 繁體中文 (Traditional Chinese)

The text of InstallerClean's interface and command-line tool in English on the left, with the Traditional Chinese translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Traditional Chinese can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.zh-Hant.resx`](../../src/InstallerClean.Core/Resources/Strings.zh-Hant.resx), so do not edit it by hand. The Traditional Chinese translation itself lives in [`gen-strings-zh-Hant.mjs`](../../scripts/translations/gen-strings-zh-Hant.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | 繁體中文 |
| --- | --- |
| InstallerClean | InstallerClean |
| About | 關於 |
| Files left alone | 原樣保留的檔案 |
| Unneeded files that are safe to delete | 不需要的檔案，可安全刪除 |
| The anonymous report | 匿名報告 |
| InstallerClean couldn't read the report. | InstallerClean 無法讀取這份報告。 |
| Third-party notices | 第三方聲明 |

## Section headings

| English | 繁體中文 |
| --- | --- |
| PATCHES | 修補程式 |
| PRODUCT DETAILS | 產品詳細資料 |
| BACKUP FOLDER | 備份資料夾 |
| SAY THANKS | 說聲謝謝 |

## Buttons and actions

| English | 繁體中文 |
| --- | --- |
| _About | 關於(_A) |
| Copy | 複製 |
| Cut | 剪下 |
| Paste | 貼上 |
| Select all | 全選 |
| _Browse... | 瀏覽(_B)... |
| _Cancel | 取消(_C) |
| Carry on _without it | 不再等候，繼續進行(_W) |
| Check for _updates | 檢查更新(_U) |
| _Close | 關閉(_C) |
| _Close without tipping | 不打賞，直接關閉(_C) |
| _Delete permanently | 永久刪除(_D) |
| _Done | 完成(_D) |
| Details | 詳細資料 |
| _Leave a tip | 打賞(_L) |
| Leave a tip | 打賞 |
| _Leave a tip | 打賞(_L) |
| Leave a _star on GitHub | 在 GitHub 上給個星星(_S) |
| Apache 2.0 licence | Apache 2.0 授權條款 |
| _Move | 移動(_M) |
| Path to folder if you move rather than delete. | 若選擇移動而非刪除，請在此填寫資料夾路徑。 |
| _Re-scan | 重新掃描(_R) |

## About window

| English | 繁體中文 |
| --- | --- |
| Guide and FAQ | 指南與常見問題 |
| What's new in this version | 此版本的更新內容 |
| Report a problem | 回報問題 |
| Third-party notices | 第三方聲明 |
| Check for updates automatically | 自動檢查更新 |

## Field labels

| English | 繁體中文 |
| --- | --- |
| Reason | 原因 |
| Author | 作者 |
| Application | 應用程式 |
| Title | 標題 |
| Subject | 主旨 |
| Keywords | 關鍵字 |
| Signing certificate | 簽章憑證 |
| File size | 檔案大小 |
| Comment | 註解 |
| Product name | 產品名稱 |
| File | 檔案 |
| Size | 大小 |
| Patches | 修補程式 |
| (unknown) | （不明） |
| (no program) | （無程式） |
| (patches only) | （僅修補程式） |
| missing | 遺失 |

## Status and progress

| English | 繁體中文 |
| --- | --- |
| Scanning... | 正在掃描... |
| Cancelling... | 正在取消... |
| Starting scan... | 正在開始掃描... |
| Asking Windows about installed software... | 正在向 Windows 查詢已安裝的軟體... |
| Scanning installer cache folder... | 正在掃描安裝程式快取資料夾... |
| Checking registry for additional packages... | 正在檢查登錄中的其他封裝... |
| Matching files against installed programs... | 正在比對檔案與已安裝的程式... |
| {0} of {1} | {0}/{1} |
| Checking remaining files... | 正在檢查其餘檔案... |
| Waiting for drive {0} to respond... | 正在等候磁碟機 {0} 回應... |
| Waiting for {0} to respond... | 正在等候 {0} 回應... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | 正在等候 InstallerClean 完成放回先前一次移動或刪除留下的檔案... |
| Any file InstallerClean can't check without it will be left alone. | InstallerClean 沒有它就無法核對的檔案都會原樣保留。 |
| Scan complete ({0}) | 掃描完成（{0}） |
| Found {0} {1} you can safely delete. | 找到 {0} 個可安全刪除的{1}。 |
| Preparing destination folder... | 正在準備目的地資料夾... |
| Moving unneeded files... | 正在移動不需要的檔案... |
| Deleting unneeded files... | 正在刪除不需要的檔案... |
| Waiting for Windows Installer to finish... | 正在等候 Windows Installer 完成... |
| Waiting for Windows Installer to stop... | Waiting for Windows Installer to stop... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. |
| If a program's setup window is open, finish it or close it. | If a program's setup window is open, finish it or close it. |
| Or cancel, and try again later. | Or cancel, and try again later. |
| Waiting so far: {0} | Waiting so far: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | 正在等候一次尚未完成的安裝。如果並沒有在安裝任何東西，請取消並重新啟動 Windows。 |
| Checking the remaining files again... | 正在再次檢查其餘的檔案... |
| Move cancelled. {0} of {1} {2} processed. | 移動已取消。已處理 {1} 個{2}中的 {0} 個。 |
| Delete cancelled. {0} of {1} {2} processed. | 刪除已取消。已處理 {1} 個{2}中的 {0} 個。 |
| {0}. Details are in {1}. | {0}。詳細資料請見 {1}。 |
| {0}. The crash log could not be written. | {0}。無法寫入當機記錄檔。 |
| {0}. Details are in {1}. | {0}。詳細資料請見 {1}。 |
| {0}. The crash log could not be written. | {0}。無法寫入當機記錄檔。 |
| Access denied. Windows refused the scan. | 存取被拒。Windows 拒絕了這次掃描。 |
| Scan stopped. | 掃描已停止。 |
| Scan cancelled. | 掃描已取消。 |
| Ready | 就緒 |
| Scan failed ({0}). Details in {1}. | 掃描失敗（{0}）。詳細資料請見 {1}。 |
| Scan failed ({0}). The crash log could not be written. | 掃描失敗（{0}）。無法寫入當機記錄檔。 |

## Main screen text

| English | 繁體中文 |
| --- | --- |
| Any unneeded files below are safe to delete. | 下列不需要的檔案都可以安全刪除。 |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | 它們位於 {InstallerFolder}。InstallerClean 會就每個已安裝的程式詢問 Windows：沒有任何程式認領的檔案會被列為可安全刪除（{0}），已被較新的修補程式取代、且沒有任何程式能復原到它的檔案也會被列為可安全刪除（{1}）。 |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | 將它們移到您選擇的備份資料夾，等您確定程式仍能照常更新和解除安裝後，再刪除那個資料夾。把它們放回 {InstallerFolder} 就能恢復原狀。或者現在就永久刪除。 |
| Nothing scanned yet. | 尚未掃描。 |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | 按下「重新掃描」，在 {InstallerFolder} 中尋找已沒有任何程式需要的安裝程式檔案。 |
| Nothing to show until the next scan. | 下次掃描前沒有可顯示的內容。 |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | 移動或刪除後執行的掃描沒有完成，因此沒有清單可顯示。按下「重新掃描」即可再次掃描 {InstallerFolder}。 |
| What stopped it is recorded in {0}. | 停止的原因已記錄在 {0}。 |
| These files can't be cleaned up right now. | 這些檔案目前無法清理。 |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | 目前有程式正在使用 Windows Installer，例如 Windows Update 或某個正在安裝或解除安裝的程式。在這期間移動和刪除會暫停，InstallerClean 在它結束之前不會碰 {InstallerFolder}。之後重新掃描，移動和刪除就會恢復。 |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows 拒絕讓 InstallerClean 檢查 Windows Installer 是否忙碌，因此移動和刪除已暫停，InstallerClean 不會碰 {InstallerFolder}。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。如果 Windows 仍然拒絕，這台電腦就不是 InstallerClean 能清理的。 |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean 無法檢查 Windows Installer 是否忙碌，因此移動和刪除已暫停，InstallerClean 不會碰 {InstallerFolder}。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。如果仍然無法檢查，這台電腦就不是 InstallerClean 能清理的。 |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean 無法檢查 Windows Installer 是否忙碌，因為 Windows 傳回了錯誤：{0}（錯誤 {1}）。移動和刪除已暫停，InstallerClean 不會碰 {InstallerFolder}。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。如果仍然無法檢查，這台電腦就不是 InstallerClean 能清理的。 |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer 仍在執行。在程式安裝、更新或解除安裝後的幾分鐘內，以及只要還有安裝程式的視窗開著，它都會這樣。在它停止之前，InstallerClean 不會移動或刪除任何內容。請關閉您開啟的任何安裝程式，等候幾分鐘，然後按下「重新掃描」。 |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Windows Installer 先前的一次安裝尚未完成，因此移動和刪除已暫停，InstallerClean 不會碰 {InstallerFolder}。請重新啟動 Windows。等候重新啟動的安裝會在重新啟動後繼續進行。下次啟動 InstallerClean 時，它會再次進行檢查。如果這則訊息再次出現，請再執行一次當時正在安裝或解除安裝的那個程式的安裝程式，Windows Installer 會詢問您是否要復原它未完成的那次安裝所做的變更。 |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows 有一項對 {InstallerFolder} 的變更正在等候下次重新啟動，因此移動和刪除已暫停。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows 有一項檔案變更正在等候下次重新啟動，而 InstallerClean 無法得知它會影響哪些檔案，因此無法排除這些檔案位於 {InstallerFolder} 的可能。移動和刪除已暫停。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean 無法讀取它在碰 {InstallerFolder} 之前會檢查的一項 Windows 設定，因此無法判斷 Windows Installer 是否忙碌，或是否有等候重新啟動的工作。移動和刪除已暫停。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。如果該設定仍然無法讀取，這台電腦就不是 InstallerClean 能清理的。 |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer 有未完成的作業，因此移動和刪除已暫停，InstallerClean 不會碰 {InstallerFolder}。等它解決後重新掃描，移動和刪除就會恢復。 |
| Select a file to view details. | 選取一個檔案以檢視詳細資料。 |
| Select a product to view details. | 選取一個產品以檢視詳細資料。 |
| No metadata available. | 沒有可用的中繼資料。 |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | 這個安裝程式檔案不見了。它現在不會造成任何問題，要等到有一天您嘗試更新或解除安裝它所屬的程式時才會。到時這個步驟可能會失敗，因為 Windows 會尋找這個檔案，而它不在那裡。<br><br>要把它放回去，您需要目前所用版本的安裝程式。請向該程式的開發者取得，然後直接執行它，覆蓋安裝現有的程式。較新的版本不行：新版本必須先移除您現有的版本，而需要這個檔案的正是這個步驟。先解除安裝也行不通，原因相同。這應該會復原這個檔案並保留您的設定，但 Microsoft 並不保證。 |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README 以 Microsoft 自己的原話[說明了這個資料夾]，以及如何復原檔案。 |
| (none) | （無） |

## Reasons a file is unneeded

| English | 繁體中文 |
| --- | --- |
| Orphaned | 孤立 |
| Superseded | 已被取代 |
| Obsoleted | 已廢棄 |

## Completion screen

| English | 繁體中文 |
| --- | --- |
| All clean | 乾乾淨淨 |
| Nothing to clean up in {InstallerFolder} | {InstallerFolder} 中沒有需要清理的內容 |
| Scanned {0} {1} in {2} | 掃描了 {0} 個{1}，費時：{2} |
| No files can be deleted | 沒有可以刪除的檔案 |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | 已原樣保留 1 個檔案（{2}），因為 Windows 顯示它在掃描開始後被變更過。如果當時有安裝或更新正在進行，請等它完成後再掃描一次。 |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | 已原樣保留 {0} 個{1}（{2}），因為 Windows 顯示它們在掃描開始後被變更過。如果當時有安裝或更新正在進行，請等它完成後再掃描一次。 |
| Delete that folder when you're satisfied all is well. | 等您確定一切正常後，再刪除那個資料夾。 |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | 等您確定一切正常後，再刪除那個資料夾。在那之前，空間不會真正釋放。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. |
| {0} freed | 已釋放 {0} |
| {0} moved | 已移動 {0} |
| Nothing was moved | 沒有移動任何檔案 |
| Nothing was deleted | 沒有刪除任何檔案 |
| {0} file could not be moved. | {0} 個檔案無法移動。 |
| {0} files could not be moved. | {0} 個檔案無法移動。 |
| {0} file could not be deleted. | {0} 個檔案無法刪除。 |
| {0} files could not be deleted. | {0} 個檔案無法刪除。 |
| {0} {1} moved to: {2} | 已將 {0} 個{1}移到：{2} |
| {0} {1} moved to: {2} | 已將 {0} 個{1}移到：{2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | 已原樣保留 {0} 個檔案。掃描已將它列為可安全刪除，但移動或刪除前的最終檢查無法確認這一點。 |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | 已原樣保留 {0} 個檔案。掃描已將它們列為可安全刪除，但移動或刪除前的最終檢查無法確認這一點。 |
| Moved {0} of {1} {2} to {3} before you cancelled. | 在您取消前，已將 {1} 個{2}中的 {0} 個移到 {3}。 |
| Permanently deleted {0} of {1} {2} before you cancelled. | 在您取消前，已永久刪除 {1} 個{2}中的 {0} 個。 |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | 要復原很簡單。把它們移回 {InstallerFolder}，一切就會恢復原狀。 |
| {0} {1} permanently deleted | 已永久刪除 {0} 個{1} |
| {0} {1} permanently deleted | 已永久刪除 {0} 個{1} |
| Any tip is much appreciated | 任何打賞都非常感謝 |
| Send _anonymous report | 傳送匿名報告(_A) |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 報告會把您的結果加到 GitHub 上的[這張圖表]，圖表顯示人們用 InstallerClean 釋放了多少空間。報告也包含以下技術細節，幫助我發現程式錯誤： |
| How much space was freed, and how many files were moved or deleted | 釋放了多少空間，以及移動或刪除了多少個檔案 |
| How long the scan took, and how long a Move or Delete took and whether it finished | How long the scan took, and how long a Move or Delete took and whether it finished |
| How many files were left alone, and why | 有多少個檔案原樣保留，以及原因 |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Which Windows you have and the language it's set to, and which version of InstallerClean you ran |
| Anything that went wrong | 所有出錯情況的次數 |
| How many files your first run left alone, and why (only in a rare follow-up report) | How many files your first run left alone, and why (only in a rare follow-up report) |
| A random code made for this report, so that it's only counted once if it's sent more than once | 為這份報告產生的隨機代碼，這樣即使報告傳送多次也只計算一次 |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | 除了這個代碼，這些內容都是數字或標籤。報告中沒有任何內容能指出您、您的電腦、您的檔案或程式，我也從來看不到您的 IP 位址。 |
| See exactly what's sent | 查看傳送的確切內容 |

## Summaries and counts

| English | 繁體中文 |
| --- | --- |
| {0} file left alone | {0} 個檔案原樣保留 |
| {0} files left alone | {0} 個檔案原樣保留 |
| {0} unneeded file to clean up | {0} 個不需要的檔案可清理 |
| {0} unneeded files to clean up | {0} 個不需要的檔案可清理 |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows 記錄了 {0} 個不在 {InstallerFolder} 中的檔案：{1}。平常使用不會有問題，但該程式的更新或解除安裝可能會失敗。請開啟「詳細資料」了解該怎麼做。 |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows 記錄了 {0} 個不在 {InstallerFolder} 中的檔案：{1}。平常使用不會有問題，但這些程式的更新或解除安裝可能會失敗。請開啟「詳細資料」了解該怎麼做。 |
| {0} other program | 另外 {0} 個程式 |
| {0} other programs | 另外 {0} 個程式 |
| {0} file with no program named in the records | {0} 個在記錄中沒有標明程式的檔案 |
| {0} files with no program named in the records | {0} 個在記錄中沒有標明程式的檔案 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean 已不再等候磁碟機 {0}，因此把沒有該磁碟機就無法核對的檔案原樣保留了下來。等它恢復正常回應後，請按「重新掃描」。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean 已不再等候 {0}，因此把沒有該位置就無法核對的檔案原樣保留了下來。等它恢復正常回應後，請按「重新掃描」。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean 已不再等候多個磁碟機或共用資料夾（{0}），因此把沒有它們就無法核對的檔案原樣保留了下來。等它們恢復正常回應後，請按「重新掃描」。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | 掃描開始時，Windows Installer 正在忙碌，例如正在處理 Windows Update 或某個正在安裝或解除安裝的程式。因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。等 Windows Installer 忙完後，請按「重新掃描」。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 掃描開始時，Windows Installer 先前的一次安裝尚未完成，因此 InstallerClean 把在那次安裝完成之前無法核對的檔案原樣保留了下來。請重新啟動 Windows。等候重新啟動的安裝會在重新啟動後繼續進行。下次啟動 InstallerClean 時，它會再次進行檢查。如果這則訊息再次出現，請再執行一次當時正在安裝或解除安裝的那個程式的安裝程式，Windows Installer 會詢問您是否要復原它未完成的那次安裝所做的變更。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 掃描開始時，Windows 有一項對 {InstallerFolder} 的變更正在等候下次重新啟動，因此 InstallerClean 把在這項變更生效之前無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 掃描開始時，Windows 有一項檔案變更正在等候下次重新啟動，而 InstallerClean 無法得知它會影響哪些檔案。因此它把在這項變更生效之前無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows 拒絕讓 InstallerClean 檢查掃描開始時 Windows Installer 是否忙碌。因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 無法讀取它會檢查的一項 Windows 設定，因此無法判斷掃描開始時 Windows Installer 是否忙碌，或是否有等候重新啟動的工作。InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 無法檢查掃描開始時 Windows Installer 是否忙碌，因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 無法檢查掃描開始時 Windows Installer 是否忙碌。Windows 傳回了錯誤：{0}（錯誤 {1}）。InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows。下次啟動 InstallerClean 時，它會再次進行檢查。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | 掃描開始時，Windows Installer 有未完成的作業，因此 InstallerClean 把在該作業完成之前無法核對的檔案原樣保留了下來。等它結束後，請按「重新掃描」。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | 掃描期間，這台電腦的時鐘倒退或變慢了，因此 InstallerClean 把無法判斷是否剛被新增或變更的檔案原樣保留了下來。請按「重新掃描」。 |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. |
| {0} of {1} {2} | {1} 個{2}中的 {0} 個 |
| {0} unneeded {1} ({2}) | {0} 個不需要的{1}（{2}） |
| {0} file left alone ({1}) | {0} 個檔案原樣保留（{1}） |
| {0} files left alone ({1}) | {0} 個檔案原樣保留（{1}） |
| {0} missing | 遺失 {0} 個 |
| {0} missing | 遺失 {0} 個 |

## Confirmation dialogs

| English | 繁體中文 |
| --- | --- |
| Move {0} {1} ({2})? | 要移動 {0} 個{1}（{2}）嗎？ |
| This file will be moved to: | 這個檔案將移到： |
| These files will be moved to: | 這些檔案將移到： |
| Delete {0} {1} ({2})? | 要刪除 {0} 個{1}（{2}）嗎？ |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 這個檔案將被永久刪除。這麼做是安全的，但如果您想留個備份，請改用移動。 |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 這些檔案將被永久刪除。這麼做是安全的，但如果您想留個備份，請改用移動。 |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | 那個資料夾在同一個磁碟機上，所以要等您刪除它，空間才會回來。如果想立刻拿回空間，請改選另一個磁碟機上的資料夾。 |

## Error messages

| English | 繁體中文 |
| --- | --- |
| This is also recorded in {0}. | 這也會記錄在 {0}。 |
| Access denied | 存取被拒 |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows 拒絕讓 InstallerClean 存取，因此它已停止。沒有移除任何內容。<br><br>InstallerClean 本來就是以系統管理員身分執行，所以再用這種方式啟動一次也沒有幫助。Windows 沒有進一步說明是什麼拒絕了存取，因此沒有具體可以嘗試的辦法。 |
| InstallerClean stopped | InstallerClean 已停止 |
| Scan failed | 掃描失敗 |
| Nothing has been removed. | 沒有移除任何內容。 |
| No file has been listed as safe to delete and nothing has been removed. | 沒有任何檔案被列為可安全刪除，也沒有移除任何內容。 |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer 不讓 InstallerClean 列出已安裝的內容。InstallerClean 本來就是以系統管理員身分執行，所以再以系統管理員身分執行一次也不會有任何改變。沒有這份清單，就無法安全地判斷哪些快取檔案仍然需要，因此 InstallerClean 停了下來。 |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer 無法提供 InstallerClean 一份可讀取的已安裝程式清單：它讀取了 {1} 個{2}，接著有一個項目傳回時無法讀取（錯誤碼 {0}）。InstallerClean 沒有依據只讀到一部分的清單繼續，而是停了下來。 |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer 始終沒有發出已安裝程式清單結束的訊號：InstallerClean 讀取了 {2} 個{3}，然後在 {0} 個項目後放棄（最後的錯誤碼為 {1}）。沒有結尾的清單無法信任，因此 InstallerClean 停了下來。 |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer 始終沒有發出某個程式的修補程式清單結束的訊號：InstallerClean 讀取了 {2} 個{3}，然後在 {0} 個項目後放棄（最後的錯誤碼為 {1}）。沒有結尾的清單無法信任，因此 InstallerClean 停了下來。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean 無法將 Windows Installer 的記錄與 {InstallerFolder} 中的內容對應起來。記錄所指向的內容幾乎都不在那裡，而那裡的內容也幾乎都沒有任何記錄提到，因此無法證明任何檔案是不需要的。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean 無法將 Windows Installer 的記錄與 {InstallerFolder} 中的內容對應起來。資料夾裡有檔案，但沒有任何一筆記錄指向其中的任何內容，因此無法證明任何檔案是不需要的。 |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean 無法掃描這台電腦上的 {InstallerFolder}。Windows 回報該資料夾位於 {0}，而 InstallerClean 只會掃描 Windows 回報位於其原本路徑上的 Installer 資料夾。 |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows 回報這台電腦上沒有 {InstallerFolder}，因此 InstallerClean 已停止。 |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | InstallerClean 嘗試列出 {InstallerFolder} 中的檔案時，Windows 回報了錯誤，因此 InstallerClean 無法取得完整的清單，已停止。 |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean 能讀取的 Windows Installer 記錄不夠多，無法確定哪些內容仍然需要：已安裝程式的清單傳回時並不完整，而直接從登錄讀取同樣的記錄也發生了錯誤。一個檔案可能只因為提到它的那筆記錄剛好讀取不到，看起來就像是孤立的，因此 InstallerClean 停了下來。 |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean 無法讓 Windows 解析出 {InstallerFolder} 的真實路徑，因此無法證明任何檔案位於其中，也沒有任何檔案被列為可安全刪除。這次掃描什麼都沒找到，是因為那項檢查失敗，而不是因為資料夾很乾淨。 |
| Invalid destination | 目的地無效 |
| Move stopped | 移動已停止 |
| Delete stopped | 刪除已停止 |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean 已停止，因為在它檢查檔案期間，Windows Installer 的記錄一直在變動；在安裝或更新程式時就會發生這種情況。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。 |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean 已停止，因為 Windows 不讓它監看 Windows Installer 存放記錄的登錄機碼，所以它無法判斷這些記錄在它運作期間是否有變動。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。 |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. |
| Couldn't use that backup folder | 無法使用這個備份資料夾 |
| Move failed | 移動失敗 |
| Delete failed | 刪除失敗 |
| Setting not saved | 設定未儲存 |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | 無法儲存這項變更。InstallerClean 下次啟動時會回到先前的設定。 |
| The destination cannot be inside the Windows Installer folder. | 目的地不能位於 Windows Installer 資料夾內。 |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 目的地 {0} 解析後位於 Windows 系統資料夾之下。請選擇 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 以外的路徑。 |
| Not enough space | 空間不足 |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | {0} 的空間不夠<br><br>需要：{1}<br>可用：{2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | 您沒有寫入 {0} 的權限。<br>請改用您的使用者設定檔中的資料夾，或您擁有的磁碟機。 |
| The path {0} is too long for Windows. Pick a shorter path. | 路徑 {0} 對 Windows 來說太長了。請選擇較短的路徑。 |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | 資料夾 {0} 不存在，也無法建立。請檢查磁碟機代號或網路路徑。 |
| Windows cannot write to {0}.<br>Details in {1}. | Windows 無法寫入 {0}。<br>詳細資料請見 {1}。 |
| Windows cannot write to {0}. The crash log could not be written. | Windows 無法寫入 {0}。無法寫入當機記錄檔。 |
| Cannot write to {0}.<br>Details in {1}. | 無法寫入 {0}。<br>詳細資料請見 {1}。 |
| Cannot write to {0}. The crash log could not be written. | 無法寫入 {0}。無法寫入當機記錄檔。 |
| File no longer exists. | 檔案已不存在。 |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | This file is stored in a special way that InstallerClean does not touch, so it was left alone. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | These files are stored in a special way that InstallerClean does not touch, so they were left alone. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | This file is not directly inside the Windows Installer folder, so it was left alone. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | These files are not directly inside the Windows Installer folder, so they were left alone. |
| Windows refused InstallerClean access, so this file was left in place. | Windows refused InstallerClean access, so this file was left in place. |
| Windows refused InstallerClean access, so these files were left in place. | Windows refused InstallerClean access, so these files were left in place. |
| Another program is using this file, so it was left in place. Try again later. | Another program is using this file, so it was left in place. Try again later. |
| Another program is using these files, so they were left in place. Try again later. | Another program is using these files, so they were left in place. Try again later. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. |
| Reading or writing this file failed, so it was left in place. | Reading or writing this file failed, so it was left in place. |
| Reading or writing these files failed, so they were left in place. | Reading or writing these files failed, so they were left in place. |
| Something unexpected went wrong with this file, so it was left in place. | Something unexpected went wrong with this file, so it was left in place. |
| Something unexpected went wrong with these files, so they were left in place. | Something unexpected went wrong with these files, so they were left in place. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean 為了做最後一次檢查而把這個檔案移到一旁，但 Windows 不讓它把檔案放回去。這個檔案位於 {0}。下次掃描時會再試一次。 |
| Refusing to move files into the Windows Installer folder (destination: {0}). | 拒絕將檔案移到 Windows Installer 資料夾（目的地：{0}）。 |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | 備份資料夾必須是指向某個資料夾的完整路徑，以磁碟機代號或網路共用資料夾開頭（例如 D:\Backup 或 \\server\backup）。InstallerClean 無法使用這個路徑：{0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean 已無法確認備份資料夾，因此沒有再繼續。請檢查 {0}，然後重新掃描並再試一次。 |
| Cannot write to {0}. | 無法寫入 {0}。 |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | 您可以在 {0} 中儲存檔案，但無法再次開啟，因此 InstallerClean 不會將檔案移到那裡。 |
| A file called '{0}' is already in the backup folder. | 備份資料夾中已經有一個名為「{0}」的檔案。 |

## Update check

| English | 繁體中文 |
| --- | --- |
| Check for updates | 檢查更新 |
| Checking... | 正在檢查... |
| Up to date. | 已是最新版本。 |
| InstallerClean {0} is available. You have {1}. | 已推出 InstallerClean {0} 版。目前版本為 {1}。 |
| It's strongly recommended to use the latest version. | 強烈建議使用最新版本。 |
| Download it from GitHub | 從 GitHub 下載 |
| Download .NET Framework 4.8 from Microsoft | 從 Microsoft 下載 .NET Framework 4.8 |
| Update now | 立即更新 |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | 此副本由 Scoop 安裝。若要更新，請關閉 InstallerClean 並執行： |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | 此副本由 Scoop 為所有使用者安裝。若要更新，請關閉 InstallerClean，以系統管理員身分開啟終端機並執行： |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | 此版本需要 .NET Framework 4.8。請從 Microsoft 安裝，重新啟動電腦，然後開啟 InstallerClean 進行更新。 |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} 無法自動安裝。 |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean 無法判斷自己是否由其安裝程式安裝，因此無法自行更新。 |
| Copied | 已複製 |
| Couldn't copy it. Select the command and copy it yourself. | 無法複製。請選取該命令並手動複製。 |
| _Continue without updating | 不更新，直接繼續(_C) |
| Downloading InstallerClean {0}... | 正在下載 InstallerClean {0}... |
| Checking the download... | 正在檢查下載的檔案... |
| The update couldn't be downloaded. | 無法下載更新。 |
| The update couldn't be installed. | 無法安裝更新。 |
| InstallerClean has been updated to {0}. | InstallerClean 已更新至 {0} 版。 |
| What's new | 更新內容 |
| Couldn't reach GitHub. Check your internet connection and try again. | 無法連線到 GitHub。請檢查您的網際網路連線，然後再試一次。 |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | 更新檢查收到的是一個錯誤，而不是 GitHub 的發行頁面。請稍後再試，或在瀏覽器中開啟[發行頁面]。 |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | 更新檢查無法從 GitHub 的回應中判斷哪個版本是最新的。請稍後再試，或在瀏覽器中開啟[發行頁面]。 |
| The check timed out. Your connection to GitHub may be slow; try again. | 檢查逾時。您與 GitHub 的連線可能較慢；請再試一次。 |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | 檢查因不明原因失敗。如果您需要回報這個問題，詳細資料在 {0}。 |
| The check failed for an unknown reason. The crash log could not be written. | 檢查因不明原因失敗。無法寫入當機記錄檔。 |

## Opening links in your browser

| English | 繁體中文 |
| --- | --- |
| Couldn't open your browser | 無法開啟您的瀏覽器 |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | 連結已在您的剪貼簿中，您可以自己貼上：<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean 也無法把連結複製到剪貼簿，連結在這裡：<br><br>{0} |

## Startup and crashes

| English | 繁體中文 |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | 它已經在執行了。 |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | 發生未預期的錯誤，InstallerClean 必須關閉。<br><br>{0}<br><br>詳細資料已寫入：<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | 發生未預期的錯誤，InstallerClean 必須關閉。<br><br>{0}<br><br>無法寫入當機記錄檔。 |
| Startup error | 啟動錯誤 |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean 無法啟動，因為它旁邊有一個名為 {0} 的檔案，而 InstallerClean 本身並不附帶這樣的檔案。請刪除該檔案，然後再次執行 InstallerClean。<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean 需要 Windows 10 版本 1607 或更新版本，或 Windows 11。 |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean 需要 .NET Framework 4.8。請從 Microsoft 安裝，重新啟動電腦，然後再次開啟 InstallerClean。 |
| Failed to start ({0}). Details written to:<br>{1} | 無法啟動（{0}）。詳細資料已寫入：<br>{1} |
| Failed to start ({0}). The crash log could not be written. | 無法啟動（{0}）。無法寫入當機記錄檔。 |
| Administrator rights needed | 需要系統管理員權限 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean 需要系統管理員權限才能看到這台電腦上安裝的每個程式，但它目前不是以系統管理員身分執行，所以不會掃描。沒有做任何變更。<br><br>請以系統管理員身分重新執行 InstallerClean。 |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log 記錄 InstallerClean 未處理的例外狀況。<br># 在提高權限執行時，架構的例外狀況訊息可能包含目前工作階段中的<br># 檔案路徑（包括 Windows Installer 查詢所列舉的其他使用者的設定檔）。<br># 更新檢查或結果記錄上傳的網路失敗訊息，可能包含目的地 URL 以及<br># 解析出的 IP 或 Proxy 位址。關於無法讀取的 Windows Installer 記錄<br># 的項目，可能包含 Windows 帳戶 SID（S-1-5-21-...）以及已安裝軟體的<br># 產品代碼。<br># 將這個檔案附加到公開的錯誤報告之前，請先刪除這三類資訊。<br> |

## Tooltips (hover text)

| English | 繁體中文 |
| --- | --- |
| Any tip is much appreciated | 任何打賞都非常感謝 |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | 已要求取消。InstallerClean 正在等候目前的步驟到達可以停下來的地方。在大量 I/O 或 MSI 資料庫呼叫期間，這可能需要幾秒鐘。 |
| Close | 關閉 |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | InstallerClean 花了我大量心血，我其實應該收費，但我希望它保持免費，好幫助越多人越好。您的贊助讓這一切值得，我非常感激。 |
| A star helps other people find it | 給個星星，能幫助更多人找到它 |
| Minimise | 最小化 |
| Maximise | 最大化 |
| Restore Down | 往下還原 |
| Move the unneeded files to the backup folder | 將不需要的檔案移到備份資料夾 |
| Move the unneeded files to a backup folder. You'll choose it next. | 將不需要的檔案移到備份資料夾。接下來您會選擇資料夾。 |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | 將不需要的檔案移到備份資料夾。它與這些檔案在同一個磁碟機上，所以要等您刪除那個資料夾後才會釋放空間。 |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | 永久刪除不需要的檔案。如果您想先確認一切正常，請改用移動。 |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | 來自內嵌 Authenticode 憑證的主體名稱。未驗證憑證鏈。 |
| Change language. The program will restart. | 變更語言。程式會重新啟動。 |

## Screen reader labels

| English | 繁體中文 |
| --- | --- |
| Leave a tip | 打賞 |
| Leave a tip | 打賞 |
| Leave a tip | 打賞 |
| Cancel operation | 取消作業 |
| Cancel scan | 取消掃描 |
| Cancel startup scan | 取消啟動時的掃描 |
| Carry on without it, drive {0} | 不再等候，繼續進行，磁碟機 {0} |
| Carry on without it, {0} | 不再等候，繼續進行，{0} |
| Close | 關閉 |
| Close window | 關閉視窗 |
| Close result and return to main window | 關閉結果並返回主視窗 |
| Leave a star on github | 在 github 上給個星星 |
| Minimise | 最小化 |
| Maximise | 最大化 |
| Restore Down | 往下還原 |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | 永久刪除會移除這些不需要的檔案。取消則會關閉，不刪除任何檔案。 |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | 移動會將這些不需要的檔案放到所選的目的地資料夾。取消則讓它們留在原處。 |
| Say thanks | 說聲謝謝 |
| Check for updates | 檢查更新 |
| Checks github's releases page for a newer version. | 在 github 的發行頁面上檢查是否有較新的版本。 |
| Opens the readme on github in your browser. | 在瀏覽器中開啟 github 上的 readme。 |
| Opens this version's release page on github in your browser. | 在瀏覽器中開啟 github 上此版本的發行頁面。 |
| Opens the issue tracker on github.com in your browser. | 在瀏覽器中開啟 github.com 上的問題追蹤頁面（Issues）。 |
| Shows the licences of the fonts, icons and code InstallerClean includes. | 顯示 InstallerClean 所含字型、圖示和程式碼的授權條款。 |
| If ticked, InstallerClean checks github for a newer version when you run it. | 勾選後，InstallerClean 每次執行時都會在 github 上檢查是否有較新的版本。 |
| Download it from github | 從 github 下載 |
| Opens InstallerClean's releases on github in your browser, newest first. | 在瀏覽器中開啟 github 上 InstallerClean 的所有發行版本，最新的在前。 |
| Download .NET Framework 4.8 from Microsoft | 從 Microsoft 下載 .NET Framework 4.8 |
| Copy the command | 複製命令 |
| Scoop's update command | Scoop 更新命令 |
| Opens the licence file on github.com in your browser. | 在瀏覽器中開啟 github.com 上的授權條款檔案。 |
| Backup folder | 備份資料夾 |
| Patches | 修補程式 |
| Product details | 產品詳細資料 |
| Backup folder | 備份資料夾 |
| Operation progress | 作業進度 |
| Scan {InstallerFolder} again | 重新掃描 {InstallerFolder} |
| Scanning progress | 掃描進度 |
| Startup scan progress | 啟動時的掃描進度 |
| Details, unneeded files | 詳細資料，不需要的檔案 |
| Available for cleanup. | 可供清理。 |
| Details, files left alone | 詳細資料，原樣保留的檔案 |
| Read-only inventory. | 唯讀清單。 |
| Sorted by {0}, ascending | 已依{0}遞增排序 |
| Sorted by {0}, descending | 已依{0}遞減排序 |
| Scan results | 掃描結果 |
| Result details | 結果詳細資料 |
| File details | 檔案詳細資料 |
| Product details | 產品詳細資料 |
| Dialog text | 對話方塊文字 |
| Waiting for a drive or share | 正在等候磁碟機或共用資料夾 |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | 無法處理的檔案 |
| Explains this folder, and how to recover a file, in the README | README 中說明了這個資料夾，以及如何復原檔案 |
| {0} Press Alt+{1} to carry on without it. {2} | {0}按 Alt+{1} 即可不再等候，繼續進行。{2} |
| What the report holds | 報告包含哪些內容 |
| What the report holds | 報告包含哪些內容 |
| Change language | 變更語言 |
| The program will restart. | 程式會重新啟動。 |

## File picker

| English | 繁體中文 |
| --- | --- |
| Choose destination folder for moved files | 為要移動的檔案選擇目的地資料夾 |

## Version

| English | 繁體中文 |
| --- | --- |
| Version {0} | 版本 {0} |

## Word forms (singular and plural)

| English | 繁體中文 |
| --- | --- |
| file | 檔案 |
| files | 檔案 |
| error | 錯誤 |
| errors | 錯誤 |
| package | 封裝 |
| packages | 封裝 |
| product | 產品 |
| products | 產品 |
| patch | 修補程式 |
| patches | 修補程式 |

## Sizes and times

| English | 繁體中文 |
| --- | --- |
| ,  | 、 |
| drive {0} | 磁碟機 {0} |
| .  | 。 |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | 不到一秒 |
| {0:F1} seconds | {0:F1} 秒 |

## Command-line tool (installerclean-cli)

| English | 繁體中文 |
| --- | --- |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean 需要 .NET Framework 4.8。請從 Microsoft 安裝，重新啟動電腦，然後再次執行 InstallerClean。 |
| Error: unknown argument '{0}' | 錯誤：未知的參數「{0}」 |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | 錯誤：出現未預期的多餘參數「{0}」。如果移動目的地資料夾的路徑中有空格，請用引號括住整個路徑：/m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | 錯誤：出現未預期的多餘參數「{0}」。/s 和 /d 不接受其他參數，而且每次執行只能使用一個選項。 |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | 錯誤：非預期的多餘引數「{0}」。/putback 不接受其他引數。 |
| Cancelling... | 正在取消... |
| Cancelled. | 已取消。 |
| Error: unexpected failure ({0}). Details written to {1}. | 錯誤：未預期的失敗（{0}）。詳細資料已寫入 {1}。 |
| Error: unexpected failure ({0}). The crash log could not be written. | 錯誤：未預期的失敗（{0}）。無法寫入當機記錄檔。 |
| Scanning {InstallerFolder}... | 正在掃描 {InstallerFolder}... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | 正在等候另一次 InstallerClean 執行把檔案放回 {InstallerFolder} 完畢... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | 另一次 InstallerClean 執行仍在把檔案放回 {InstallerFolder}，因此這次掃描沒有等它完成就繼續進行了。 |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | 這次執行沒有放回任何檔案：在這次執行停止等候時，另一次 InstallerClean 執行仍在把檔案放回 {InstallerFolder}。 |
| Found {0} unneeded {1} to clean up ({2}). | 找到 {0} 個可清理的不需要的{1}（{2}）。 |
| No unneeded files identified. | 沒有識別出不需要的檔案。 |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows 記錄了 {0} 個不在 {InstallerFolder} 中的檔案：{1}。平常使用不會有問題，但該程式的更新或解除安裝可能會失敗。要把這個檔案放回去，您需要目前所用版本的安裝程式。請向該程式的開發者取得，然後直接執行它，覆蓋安裝現有的程式。較新的版本不行：新版本必須先移除您現有的版本，而需要這個檔案的正是這個步驟。先解除安裝也行不通，原因相同。這應該會復原這個檔案並保留您的設定，但 Microsoft 並不保證。 |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows 記錄了 {0} 個不在 {InstallerFolder} 中的檔案：{1}。平常使用不會有問題，但這些程式的更新或解除安裝可能會失敗。要把某個檔案放回去，您需要該程式目前所用版本的安裝程式。請向該程式的開發者取得，然後直接執行它，覆蓋安裝現有的程式。較新的版本不行：新版本必須先移除您現有的版本，而需要該檔案的正是這個步驟。先解除安裝也行不通，原因相同。這應該會復原該檔案並保留您的設定，但 Microsoft 並不保證。 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean 已不再等候磁碟機 {0}，因此把沒有該磁碟機就無法核對的檔案原樣保留了下來。等它恢復正常回應後，請再執行一次命令。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean 已不再等候 {0}，因此把沒有該位置就無法核對的檔案原樣保留了下來。等它恢復正常回應後，請再執行一次命令。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean 已不再等候多個磁碟機或共用資料夾（{0}），因此把沒有它們就無法核對的檔案原樣保留了下來。等它們恢復正常回應後，請再執行一次命令。 |
| Deleting {0} unneeded {1}... | 正在刪除 {0} 個不需要的{1}... |
| Permanently deleted {0} unneeded {1}. | 已永久刪除 {0} 個不需要的{1}。 |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | 錯誤：未指定移動目的地。請使用 /m 路徑。（在圖形介面中設定的預設位置是依使用者儲存的，不適用於排定的工作或服務帳戶下的執行。） |
| Error: destination cannot be inside the Windows Installer folder. | 錯誤：目的地不能位於 Windows Installer 資料夾內。 |
| Error: destination must be a fully qualified path. Got: {0} | 錯誤：目的地必須是完整路徑。收到的是：{0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 錯誤：目的地 {0} 解析後位於 Windows 系統資料夾之下。請選擇 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 以外的路徑。 |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | 錯誤：{0} 的空間不足。移動這些檔案需要 {1}，而可用空間為 {2}。沒有移動任何檔案。 |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | 錯誤：目前有程式正在使用 Windows Installer，例如 Windows Update 或某個正在安裝或解除安裝的程式。在這期間 /m 和 /d 會被封鎖。請等它結束後再試一次。 |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 錯誤：Windows Installer 先前的一次安裝尚未完成。/m 和 /d 已被封鎖，因此 InstallerClean 不會碰 {InstallerFolder}。請重新啟動 Windows，然後再執行一次命令。等候重新啟動的安裝會在重新啟動後繼續進行。如果這則訊息再次出現，請再執行一次當時正在安裝或解除安裝的那個程式的安裝程式，Windows Installer 會詢問您是否要復原它未完成的那次安裝所做的變更。 |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | 錯誤：Windows 有一項對 {InstallerFolder} 的變更正在等候下次重新啟動（{0}）。/m 和 /d 已被封鎖。請重新啟動 Windows，然後再試一次。 |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | 錯誤：Windows 有一項檔案變更正在等候下次重新啟動，而 InstallerClean 無法得知它會影響哪些檔案，因此無法排除這些檔案位於 {InstallerFolder} 的可能。/m 和 /d 已被封鎖。請重新啟動 Windows，然後再試一次。 |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | 錯誤：InstallerClean 無法讀取它在碰 {InstallerFolder} 之前會檢查的一項登錄值，因此無法判斷 Windows Installer 是否忙碌，或是否有等候重新啟動的工作。/m 和 /d 已被封鎖。請重新啟動 Windows 後再試一次。如果仍然無法讀取，這台電腦就不是 InstallerClean 能清理的。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 錯誤：InstallerClean 無法檢查 Windows Installer 是否忙碌，因此無法排除有安裝正在進行。/m 和 /d 已被封鎖。請重新啟動 Windows 後再試一次。如果檢查仍然失敗，這台電腦就不是 InstallerClean 能清理的。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 錯誤：InstallerClean 無法檢查 Windows Installer 是否忙碌，因為 Windows 傳回了錯誤：{0}（錯誤 {1}），因此無法排除有安裝正在進行。/m 和 /d 已被封鎖。請重新啟動 Windows 後再試一次。如果檢查仍然失敗，這台電腦就不是 InstallerClean 能清理的。 |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | 錯誤：Windows Installer 仍在執行。在程式安裝、更新或解除安裝後的幾分鐘內，以及只要還有安裝程式的視窗開著，它都會這樣。在它停止之前，/m 和 /d 會被封鎖。請幾分鐘後再試一次。 |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | 錯誤：Windows Installer 有未完成的作業，因此 /m 和 /d 已被封鎖，InstallerClean 不會碰 {InstallerFolder}。請等它解決後再試一次。 |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | 正在等候 Windows Installer 完成。完成後 InstallerClean 會自行繼續。 |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. |
| Checking the remaining files again. | 正在再次檢查其餘的檔案。 |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | 錯誤：Windows Installer 持續忙碌了 30 分鐘，因此 InstallerClean 已停止。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。請稍後再執行一次命令以繼續。 |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | 錯誤：在 InstallerClean 檢查檔案期間，Windows Installer 的記錄一直在變動，在安裝或更新程式時就會發生這種情況，因此它已停止。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。請等安裝結束後再試一次。 |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 錯誤：Windows 不讓 InstallerClean 監看 Windows Installer 存放記錄的登錄機碼，所以它無法判斷這些記錄在它運作期間是否有變動，因此它已停止。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。 |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 錯誤：Windows 拒絕讓 InstallerClean 檢查 Windows Installer 是否忙碌，因此它已停止。它已經移動或刪除的檔案仍維持已移動或已刪除的狀態。其餘檔案都沒有被動到。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | 掃描開始時，Windows Installer 正在忙碌，例如正在處理 Windows Update 或某個正在安裝或解除安裝的程式。因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。等 Windows Installer 忙完後，請再執行一次命令。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 掃描開始時，Windows Installer 先前的一次安裝尚未完成，因此 InstallerClean 把在那次安裝完成之前無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。等候重新啟動的安裝會在重新啟動後繼續進行。如果這則訊息再次出現，請再執行一次當時正在安裝或解除安裝的那個程式的安裝程式，Windows Installer 會詢問您是否要復原它未完成的那次安裝所做的變更。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 掃描開始時，Windows 有一項對 {InstallerFolder} 的變更正在等候下次重新啟動，因此 InstallerClean 把在這項變更生效之前無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 掃描開始時，Windows 有一項檔案變更正在等候下次重新啟動，而 InstallerClean 無法得知它會影響哪些檔案。因此它把在這項變更生效之前無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows 拒絕讓 InstallerClean 檢查掃描開始時 Windows Installer 是否忙碌。因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 無法讀取它會檢查的一項 Windows 設定，因此無法判斷掃描開始時 Windows Installer 是否忙碌，或是否有等候重新啟動的工作。InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 無法檢查掃描開始時 Windows Installer 是否忙碌，因此 InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 無法檢查掃描開始時 Windows Installer 是否忙碌。Windows 傳回了錯誤：{0}（錯誤 {1}）。InstallerClean 把在 Windows Installer 忙碌期間無法核對的檔案原樣保留了下來。請重新啟動 Windows，然後再執行一次命令。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | 掃描開始時，Windows Installer 有未完成的作業，因此 InstallerClean 把在該作業完成之前無法核對的檔案原樣保留了下來。等它結束後，請再執行一次命令。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | 掃描期間，這台電腦的時鐘倒退或變慢了，因此 InstallerClean 把無法判斷是否剛被新增或變更的檔案原樣保留了下來。請再執行一次命令。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | 錯誤：Windows 拒絕讓 InstallerClean 檢查 Windows Installer 是否忙碌，因此它無法排除某個檔案在過程中變成需要的可能。沒有刪除任何檔案。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | 錯誤：Windows 拒絕讓 InstallerClean 檢查 Windows Installer 是否忙碌，因此它無法排除某個檔案在過程中變成需要的可能。沒有移動任何檔案。 |
| Moving {0} unneeded {1} to {2}... | 正在將 {0} 個不需要的{1}移到 {2}... |
| Moved {0} unneeded {1}. | 已移動 {0} 個不需要的{1}。 |
| Check that your programs still update and uninstall as normal, then delete {0}. | 請確認您的程式仍能照常更新和解除安裝，然後刪除 {0}。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean 是免費的。如果它幫上了忙，歡迎打賞，非常感謝：{0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | 立即更新？強烈建議使用最新版本。[{0}/{1}] |
| Y | Y |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | 一分鐘內沒有回答，因此 InstallerClean 會像無人可回答時一樣，不詢問直接更新。 |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | 傳送本次執行的匿名報告？報告已儲存在 {0}。輸入 ? 可查看其內容。[{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] |
| the chart at {0} | 地址為 {0} 的圖表 |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 報告會把您的結果加到{0}，圖表顯示人們用 InstallerClean 釋放了多少空間。報告也包含以下技術細節，幫助我發現程式錯誤： |
| The full report is printed below. | 完整報告列印在下方。 |
| Report sent. Thank you. | 報告已傳送。謝謝。 |
| Report not sent. | 報告未傳送。 |
| No answer after a minute. | 一分鐘內沒有回答。 |
| Cancelled while sending the report. It may have arrived anyway. | 傳送報告時已取消。報告仍可能已送達。 |
| The report could not be sent. It is kept in {0}. | 無法傳送報告。報告保存在 {0}。 |
| Sending a report left waiting by an earlier run. | 正在傳送較早一次執行留下的待傳送報告。 |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | 新版本會掃描並列出找到的內容，不會刪除任何檔案。如需刪除，請在之後再次執行 /d。 |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | 新版本會掃描並列出找到的內容，不會移動任何檔案。如需移動，請在之後再次執行 /m。 |
| InstallerClean is in use, so it can't update itself now. | InstallerClean 正在使用中，因此現在無法自行更新。 |
| Running {0} with InstallerClean {1} instead. | 改用 InstallerClean {1} 執行 {0}。 |
| The newer version couldn't be run. | 無法執行較新的版本。 |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | 使用 InstallerClean {1} 執行 {0}。執行結束後，它將取代此副本。 |
| {0}: {1} | {0}：{1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | 此版本需要 .NET Framework 4.8。請從 Microsoft 安裝，重新啟動電腦，然後再次執行 InstallerClean 進行更新。 |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | 要復原很簡單。把它們從 {0} 移回 {InstallerFolder}，一切就會恢復原狀。 |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean 已無法確認備份資料夾，因此沒有再繼續。請檢查 {0}，然後再執行一次命令。 |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | 另一個 InstallerClean 處理程序正持有單一執行個體鎖定（應用程式視窗、另一次命令列執行，或它的解除安裝程式）。結束代碼 75（暫時性）；稍後可安全地重試。 |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | 已刪除 {1} 個{2}中的 {0} 個後停止：InstallerClean 已無法確定沒有其他 InstallerClean 正在執行操作。請再次執行同一命令。結束代碼 2（部分完成）。 |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | 已將 {1} 個{2}中的 {0} 個移動到 {3} 後停止：InstallerClean 已無法確定沒有其他 InstallerClean 正在執行操作。請再次執行同一命令。結束代碼 2（部分完成）。 |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 在刪除任何檔案之前已停止：InstallerClean 已無法確定沒有其他 InstallerClean 正在執行操作。請再次執行同一命令。結束代碼 75（暫時性）。 |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 在移動任何檔案之前已停止：InstallerClean 已無法確定沒有其他 InstallerClean 正在執行操作。請再次執行同一命令。結束代碼 75（暫時性）。 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean 需要系統管理員權限才能看到這台電腦上安裝的每個程式，但它目前不是以系統管理員身分執行，所以不會掃描。沒有做任何變更。請從系統管理員命令提示字元重新執行。 |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean 需要系統管理員權限才能把檔案放回 {InstallerFolder}，但它目前不是以系統管理員身分執行，所以沒有放回任何檔案。沒有做任何變更。請從系統管理員命令提示字元重新執行。 |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | 注意：無法寫入事件記錄檔。請檢查應用程式記錄檔的權限或群組原則。 |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - 清理 {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | 移除已沒有任何已安裝程式需要的 .msi 和 .msp 快取檔案。 |
| Needs an elevated (administrator) prompt and won't scan without one. | 需要系統管理員命令提示字元，否則不會掃描。 |
| Usage: | 用法： |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     顯示這份說明（也接受 /?、-h） |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  顯示版本（也接受 -v） |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  顯示第三方聲明 |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         僅掃描 - 列出不需要的檔案 |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         永久刪除不需要的檔案 |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         移到已儲存的備份資料夾 |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m 路徑    移到指定的路徑 |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli 會佔住命令提示字元直到結束，<br>因此指令碼或排定的工作可以等候它完成。 |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | 該資料夾依使用者儲存；排定的工作或 SYSTEM 執行需要 /m 路徑。 |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | 掃描前，它會檢查是否有較新版本的 InstallerClean，除非執行它的<br>帳戶已關閉「自動檢查更新」。如果它的視窗顯示在螢幕上，且輸入和<br>輸出都沒有被重新導向，它會在更新前詢問，一分鐘內無人回答則直接<br>更新。在其他情況下，例如設定為無論是否有人登入都執行的排定<br>工作，它會直接更新而不詢問。<br>加上 /noupdate 可略過檢查。 |
| Exit codes: | 結束代碼： |
|   0   success: the run did what it was asked |   0   成功：這次執行完成了要求的事 |
|   1   nothing processed: the run failed or was refused |   1   沒有處理任何內容：這次執行失敗或被拒絕 |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   部分：部分已處理，部分未處理（失敗或中途按了 Ctrl+C） |
|   75  transient: a temporary condition blocked the run (see the message) |   75  暫時性：暫時的狀況阻止了這次執行（請見訊息） |
|   130 cancelled (Ctrl+C) |   130 已取消（Ctrl+C） |
