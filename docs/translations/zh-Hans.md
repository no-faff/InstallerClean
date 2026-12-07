# InstallerClean in 简体中文 (Simplified Chinese)

The text of InstallerClean's interface and command-line tool in English on the left, with the Simplified Chinese translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Simplified Chinese can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.zh-Hans.resx`](../../src/InstallerClean.Core/Resources/Strings.zh-Hans.resx), so do not edit it by hand. The Simplified Chinese translation itself lives in [`gen-strings-zh-Hans.mjs`](../../scripts/translations/gen-strings-zh-Hans.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | 简体中文 |
| --- | --- |
| InstallerClean | InstallerClean |
| About | 关于 |
| Files left alone | 原样保留的文件 |
| Unneeded files that are safe to delete | 不需要的文件，可安全删除 |
| The anonymous report | 匿名报告 |
| InstallerClean couldn't read the report. | InstallerClean 无法读取该报告。 |
| Third-party notices | 第三方声明 |

## Section headings

| English | 简体中文 |
| --- | --- |
| PATCHES | 补丁 |
| PRODUCT DETAILS | 产品详情 |
| BACKUP FOLDER | 备份文件夹 |
| SAY THANKS | 道声谢 |

## Buttons and actions

| English | 简体中文 |
| --- | --- |
| _About | 关于(_A) |
| Copy | 复制 |
| Cut | 剪切 |
| Paste | 粘贴 |
| Select all | 全选 |
| _Browse... | 浏览(_B)… |
| _Cancel | 取消(_C) |
| Carry on _without it | 不再等待并继续(_W) |
| Check for _updates | 检查更新(_U) |
| _Close | 关闭(_C) |
| _Close without tipping | 不打赏，直接关闭(_C) |
| _Delete permanently | 永久删除(_D) |
| _Done | 完成(_D) |
| Details | 详情 |
| _Leave a tip | 打赏(_L) |
| Leave a tip | 打赏 |
| _Leave a tip | 打赏(_L) |
| Leave a _star on GitHub | 在 GitHub 上点个星(_S) |
| Apache 2.0 licence | Apache 2.0 许可证 |
| _Move | 移动(_M) |
| Path to folder if you move rather than delete. | 若选择移动而非删除，此处填写文件夹路径。 |
| _Re-scan | 重新扫描(_R) |

## About window

| English | 简体中文 |
| --- | --- |
| Guide and FAQ | 指南和常见问题 |
| What's new in this version | 此版本的更新内容 |
| Report a problem | 报告问题 |
| Third-party notices | 第三方声明 |
| Check for updates automatically | 自动检查更新 |

## Field labels

| English | 简体中文 |
| --- | --- |
| Reason | 原因 |
| Author | 作者 |
| Application | 应用程序 |
| Title | 标题 |
| Subject | 主题 |
| Keywords | 关键字 |
| Signing certificate | 签名证书 |
| File size | 文件大小 |
| Comment | 备注 |
| Product name | 产品名称 |
| File | 文件 |
| Size | 大小 |
| Patches | 补丁 |
| (unknown) | （未知） |
| (no program) | （无程序） |
| (patches only) | （仅补丁） |
| missing | 缺失 |

## Status and progress

| English | 简体中文 |
| --- | --- |
| Scanning... | 正在扫描… |
| Cancelling... | 正在取消… |
| Starting scan... | 正在开始扫描… |
| Asking Windows about installed software... | 正在向 Windows 查询已安装的软件… |
| Scanning installer cache folder... | 正在扫描安装程序缓存文件夹… |
| Checking registry for additional packages... | 正在检查注册表中的其他程序包… |
| Matching files against installed programs... | 正在比对文件与已安装的程序… |
| {0} of {1} | {1} 个中的 {0} 个 |
| Checking remaining files... | 正在检查其余文件… |
| Waiting for drive {0} to respond... | 正在等待驱动器 {0} 响应… |
| Waiting for {0} to respond... | 正在等待 {0} 响应… |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | 正在等待 InstallerClean 完成放回先前一次移动或删除留下的文件… |
| Any file InstallerClean can't check without it will be left alone. | InstallerClean 没有它就无法核对的文件都将原样保留。 |
| Scan complete ({0}) | 扫描完成（{0}） |
| Found {0} {1} you can safely delete. | 找到 {0} 个{1}，可安全删除。 |
| Preparing destination folder... | 正在准备目标文件夹… |
| Moving unneeded files... | 正在移动不需要的文件… |
| Deleting unneeded files... | 正在删除不需要的文件… |
| Waiting for Windows Installer to finish... | 正在等待 Windows Installer 完成… |
| Waiting for Windows Installer to stop... | Waiting for Windows Installer to stop... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. |
| If a program's setup window is open, finish it or close it. | If a program's setup window is open, finish it or close it. |
| Or cancel, and try again later. | Or cancel, and try again later. |
| Waiting so far: {0} | Waiting so far: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | 正在等待一次尚未完成的安装。如果并没有在安装任何内容，请取消并重启 Windows。 |
| Checking the remaining files again... | 正在再次检查剩余的文件… |
| Move cancelled. {0} of {1} {2} processed. | 移动已取消。{1} 个{2}中已处理 {0} 个。 |
| Delete cancelled. {0} of {1} {2} processed. | 删除已取消。{1} 个{2}中已处理 {0} 个。 |
| {0}. Details are in {1}. | {0}。详情见 {1}。 |
| {0}. The crash log could not be written. | {0}。无法写入崩溃日志。 |
| {0}. Details are in {1}. | {0}。详情见 {1}。 |
| {0}. The crash log could not be written. | {0}。无法写入崩溃日志。 |
| Access denied. Windows refused the scan. | 访问被拒绝。Windows 拒绝了扫描。 |
| Scan stopped. | 扫描已停止。 |
| Scan cancelled. | 扫描已取消。 |
| Ready | 就绪 |
| Scan failed ({0}). Details in {1}. | 扫描失败（{0}）。详情见 {1}。 |
| Scan failed ({0}). The crash log could not be written. | 扫描失败（{0}）。无法写入崩溃日志。 |

## Main screen text

| English | 简体中文 |
| --- | --- |
| Any unneeded files below are safe to delete. | 下面这些不需要的文件都可以安全删除。 |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | 它们位于 {InstallerFolder} 中。InstallerClean 会就每个已安装的程序询问 Windows：当没有任何程序认领某个文件时（{0}），或者当更新的补丁已经取代了它、并且没有任何程序能够回退到它时（{1}），该文件才会被列为可安全删除。 |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | 把它们移动到您选择的备份文件夹，等您确信自己的程序仍能照常更新和卸载时，再删除那个文件夹。把它们放回 {InstallerFolder} 就能恢复原状。或者现在就永久删除。 |
| Nothing scanned yet. | 尚未扫描。 |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | 点击“重新扫描”，在 {InstallerFolder} 中查找没有任何程序仍然需要的安装程序文件。 |
| Nothing to show until the next scan. | 在下次扫描之前没有可显示的内容。 |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | 移动或删除之后运行的扫描没有完成，因此没有可显示的列表。点击“重新扫描”，再次扫描 {InstallerFolder}。 |
| What stopped it is recorded in {0}. | 停止的原因已记录在 {0} 中。 |
| These files can't be cleaned up right now. | 这些文件现在无法清理。 |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | 此刻有程序正在使用 Windows Installer，比如 Windows 更新，或者某个正在安装或卸载的程序。在此期间，移动和删除会暂停，InstallerClean 在它结束之前不会去碰 {InstallerFolder}。之后重新扫描，两者就会恢复。 |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果 Windows 仍然拒绝，这台机器就不是 InstallerClean 能清理的。 |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean 无法检查 Windows Installer 是否正忙，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果仍然无法检查，这台机器就不是 InstallerClean 能清理的。 |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean 无法检查 Windows Installer 是否正忙，因为 Windows 报告了一个错误：{0}（错误 {1}）。移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果仍然无法检查，这台机器就不是 InstallerClean 能清理的。 |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer 仍在运行。在程序安装、更新或卸载后的几分钟内，以及只要还有安装程序的窗口开着，它都会如此。在它停止之前，InstallerClean 不会移动或删除任何内容。请关闭您打开的任何安装程序，等待几分钟，然后点击“重新扫描”。 |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Windows Installer 先前的一次安装尚未完成，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。等待重启的安装会在重启后继续进行。下次启动 InstallerClean 时，它会再次进行检查。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。 |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件，因此无法排除这些文件位于 {InstallerFolder} 的可能。移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean 无法读取它在碰 {InstallerFolder} 之前会检查的一项 Windows 设置，因此无法判断 Windows Installer 是否正忙，或是否有等待重启的工作。移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果该设置仍然无法读取，这台机器就不是 InstallerClean 能清理的。 |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer 有未完成的操作，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。等它解决后重新扫描，两者就会恢复。 |
| Select a file to view details. | 选择一个文件以查看详情。 |
| Select a product to view details. | 选择一个产品以查看详情。 |
| No metadata available. | 没有可用的元数据。 |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | 这个安装文件不见了。现在不会造成任何麻烦，直到有一天您尝试更新或卸载它所属的程序为止。到那时这一步可能会失败，因为 Windows 会寻找这个文件而找不到它。<br><br>要把它放回去，您需要您当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要这个文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。 |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README 用 Microsoft 自己的原话[解释了这个文件夹]，以及如何恢复文件。 |
| (none) | （无） |

## Reasons a file is unneeded

| English | 简体中文 |
| --- | --- |
| Orphaned | 孤立 |
| Superseded | 被取代 |
| Obsoleted | 已废弃 |

## Completion screen

| English | 简体中文 |
| --- | --- |
| All clean | 干干净净 |
| Nothing to clean up in {InstallerFolder} | {InstallerFolder} 中没有需要清理的内容 |
| Scanned {0} {1} in {2} | 扫描了 {0} 个{1}，用时：{2} |
| No files can be deleted | 没有可以删除的文件 |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | 已原样保留 1 个文件（{2}），因为 Windows 显示它在扫描开始后发生了更改。如果当时有安装或更新正在进行，请等它完成后重新扫描。 |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | 已原样保留 {0} 个{1}（{2}），因为 Windows 显示它们在扫描开始后发生了更改。如果当时有安装或更新正在进行，请等它完成后重新扫描。 |
| Delete that folder when you're satisfied all is well. | 等您确信一切正常时，再删除那个文件夹。 |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | 等您确信一切正常时，再删除那个文件夹。在那之前空间不会真正释放。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. |
| {0} freed | 已释放 {0} |
| {0} moved | 已移动 {0} |
| Nothing was moved | 没有移动任何文件 |
| Nothing was deleted | 没有删除任何文件 |
| {0} file could not be moved. | {0} 个文件无法移动。 |
| {0} files could not be moved. | {0} 个文件无法移动。 |
| {0} file could not be deleted. | {0} 个文件无法删除。 |
| {0} files could not be deleted. | {0} 个文件无法删除。 |
| {0} {1} moved to: {2} | 已将 {0} 个{1}移动到：{2} |
| {0} {1} moved to: {2} | 已将 {0} 个{1}移动到：{2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | 已原样保留 {0} 个文件。扫描已将它列为可安全删除，但移动或删除前的最终检查无法确认这一点。 |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | 已原样保留 {0} 个文件。扫描已将它们列为可安全删除，但移动或删除前的最终检查无法确认这一点。 |
| Moved {0} of {1} {2} to {3} before you cancelled. | 在您取消前，已将 {1} 个{2}中的 {0} 个移动到 {3}。 |
| Permanently deleted {0} of {1} {2} before you cancelled. | 在您取消前，已永久删除 {1} 个{2}中的 {0} 个。 |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | 撤销很简单。把它们移回 {InstallerFolder}，一切就会恢复原样。 |
| {0} {1} permanently deleted | 已永久删除 {0} 个{1} |
| {0} {1} permanently deleted | 已永久删除 {0} 个{1} |
| Any tip is much appreciated | 任何打赏都非常感谢 |
| Send _anonymous report | 发送匿名报告(_A) |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 报告会把您的结果添加到 GitHub 上的[这张图表]中，图表显示人们用 InstallerClean 释放了多少空间。报告还包含以下技术细节，帮助我发现程序错误： |
| How much space was freed, and how many files were moved or deleted | 释放了多少空间，以及移动或删除了多少个文件 |
| How long the scan took, and how long a Move or Delete took and whether it finished | How long the scan took, and how long a Move or Delete took and whether it finished |
| How many files were left alone, and why | 有多少个文件原样保留，以及原因 |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Which Windows you have and the language it's set to, and which version of InstallerClean you ran |
| Anything that went wrong | 所有出错情况的计数 |
| How many files your first run left alone, and why (only in a rare follow-up report) | How many files your first run left alone, and why (only in a rare follow-up report) |
| A random code made for this report, so that it's only counted once if it's sent more than once | 为这份报告生成的随机代码，这样即使报告发送多次也只计一次 |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | 除了这个代码，这些内容都是数字或标签。报告中没有任何内容会指明您、您的电脑、文件或程序，我也永远看不到您的 IP 地址。 |
| See exactly what's sent | 查看发送的确切内容 |

## Summaries and counts

| English | 简体中文 |
| --- | --- |
| {0} file left alone | {0} 个文件原样保留 |
| {0} files left alone | {0} 个文件原样保留 |
| {0} unneeded file to clean up | {0} 个不需要的文件可清理 |
| {0} unneeded files to clean up | {0} 个不需要的文件可清理 |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但该程序的更新或卸载可能会失败。请打开详情了解该怎么做。 |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但这些程序的更新或卸载可能会失败。请打开详情了解该怎么做。 |
| {0} other program | 另外 {0} 个程序 |
| {0} other programs | 另外 {0} 个程序 |
| {0} file with no program named in the records | {0} 个在记录中没有标明程序的文件 |
| {0} files with no program named in the records | {0} 个在记录中没有标明程序的文件 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean 已停止等待驱动器 {0}，因此把没有该驱动器就无法核对的文件原样保留了下来。待它恢复正常响应后，请点击“重新扫描”。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean 已停止等待 {0}，因此把没有该位置就无法核对的文件原样保留了下来。待它恢复正常响应后，请点击“重新扫描”。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean 已停止等待多个驱动器或共享（{0}），因此把没有它们就无法核对的文件原样保留了下来。待它们恢复正常响应后，请点击“重新扫描”。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | 扫描开始时，Windows Installer 正忙，比如正在处理 Windows 更新，或者某个正在安装或卸载的程序。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。等 Windows Installer 忙完后，请点击“重新扫描”。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 扫描开始时，Windows Installer 先前的一次安装尚未完成，因此 InstallerClean 把在那次安装完成之前无法核对的文件原样保留了下来。请重启 Windows。等待重启的安装会在重启后继续进行。下次启动 InstallerClean 时，它会再次进行检查。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 扫描开始时，Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此 InstallerClean 把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 扫描开始时，Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件。因此它把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows 拒绝了 InstallerClean 检查扫描开始时 Windows Installer 是否正忙的权限。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 无法读取它会检查的一项 Windows 设置，因此无法判断扫描开始时 Windows Installer 是否正忙，或是否有等待重启的工作。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙，因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙。Windows 报告了一个错误：{0}（错误 {1}）。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | 扫描开始时，Windows Installer 有未完成的操作，因此 InstallerClean 把在该操作完成之前无法核对的文件原样保留了下来。等它完成后，请点击“重新扫描”。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | 扫描期间这台计算机的时钟倒退或变慢了，因此 InstallerClean 把无法判断是否刚被添加或更改的文件原样保留了下来。请点击“重新扫描”。 |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. |
| {0} of {1} {2} | {1} 个{2}中的 {0} 个 |
| {0} unneeded {1} ({2}) | {0} 个不需要的{1}（{2}） |
| {0} file left alone ({1}) | {0} 个文件原样保留（{1}） |
| {0} files left alone ({1}) | {0} 个文件原样保留（{1}） |
| {0} missing | 缺失 {0} 个 |
| {0} missing | 缺失 {0} 个 |

## Confirmation dialogs

| English | 简体中文 |
| --- | --- |
| Move {0} {1} ({2})? | 移动 {0} 个{1}（{2}）？ |
| This file will be moved to: | 此文件将移动到： |
| These files will be moved to: | 这些文件将移动到： |
| Delete {0} {1} ({2})? | 删除 {0} 个{1}（{2}）？ |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 此文件将被永久删除。这么做是安全的，但如果您想要备份，请改用移动。 |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 这些文件将被永久删除。这么做是安全的，但如果您想要备份，请改用移动。 |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | 那个文件夹在同一个驱动器上，所以在您删除它之前空间不会回来。如果想立刻拿回空间，请改选另一个驱动器上的文件夹。 |

## Error messages

| English | 简体中文 |
| --- | --- |
| This is also recorded in {0}. | 这也会记录在 {0} 中。 |
| Access denied | 访问被拒绝 |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows 拒绝了 InstallerClean 的访问，因此已停止。没有删除任何内容。<br><br>InstallerClean 本来就以管理员身份运行，所以再那样启动一次也无济于事。Windows 没有进一步说明是什么拒绝了访问，因此没有具体可以尝试的办法。 |
| InstallerClean stopped | InstallerClean 已停止 |
| Scan failed | 扫描失败 |
| Nothing has been removed. | 没有删除任何内容。 |
| No file has been listed as safe to delete and nothing has been removed. | 没有任何文件被列为可安全删除，也没有移除任何内容。 |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer 不允许 InstallerClean 列出已安装的内容。InstallerClean 本来就以管理员身份运行，所以再以管理员身份运行一次也不会有任何改变。没有这份清单，就无法安全地判断哪些缓存文件仍然需要，因此 InstallerClean 停了下来。 |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer 无法向 InstallerClean 提供一份可读的已安装程序清单：它读取了 {1} 个{2}，随后有一个条目返回时无法读取（错误代码为 {0}）。InstallerClean 没有基于只读到一半的清单继续，而是停了下来。 |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer 始终没有发出已安装程序清单结束的信号：InstallerClean 读取了 {2} 个{3}，随后在 {0} 个条目后放弃（最后的错误代码为 {1}）。没有尽头的清单无法信任，因此 InstallerClean 停了下来。 |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer 始终没有发出某个程序补丁清单结束的信号：InstallerClean 读取了 {2} 个{3}，随后在 {0} 个条目后放弃（最后的错误代码为 {1}）。没有尽头的清单无法信任，因此 InstallerClean 停了下来。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean 未能把 Windows Installer 记录与 {InstallerFolder} 中的内容对应起来。记录所指向的内容几乎都不在那里，而那里的内容几乎都没有被任何记录标明，因此无法证明任何文件是不需要的。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean 未能把 Windows Installer 记录与 {InstallerFolder} 中的内容对应起来。文件夹里有文件，但没有任何一条记录指向其中的任何内容，因此无法证明任何文件是不需要的。 |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean 无法在这台电脑上扫描 {InstallerFolder}。Windows 报告该文件夹位于 {0}，而 InstallerClean 只扫描 Windows 在其自身路径上报告的 Installer 文件夹。 |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows 报告这台电脑上不存在 {InstallerFolder}，因此 InstallerClean 已停止。 |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | InstallerClean 尝试列出 {InstallerFolder} 中的文件时，Windows 报告了错误，因此 InstallerClean 无法获得完整的文件列表，已停止。 |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean 未能读取到足够的 Windows Installer 记录，无法确定哪些内容仍然需要：已安装程序的清单返回时并不完整，而直接从注册表读取同样的记录也遇到了错误。一个文件可能仅仅因为指明它的那条记录属于读不到的记录之一，就显得像是孤立的，因此 InstallerClean 停了下来。 |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean 未能让 Windows 解析出 {InstallerFolder} 的真实路径，因此无法证明任何文件位于其中，也没有任何文件被列为可安全删除。这次扫描一无所获是因为那项检查失败，而不是因为文件夹是干净的。 |
| Invalid destination | 目标无效 |
| Move stopped | 移动已停止 |
| Delete stopped | 删除已停止 |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean 已停止，因为在它检查文件期间，Windows Installer 的记录一直在变化；在安装或更新程序时就会出现这种情况。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。 |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean 已停止，因为 Windows 不允许它监视 Windows Installer 存放记录的注册表项，所以它无法判断这些记录在它工作期间是否发生变化。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。 |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. |
| Couldn't use that backup folder | 无法使用该备份文件夹 |
| Move failed | 移动失败 |
| Delete failed | 删除失败 |
| Setting not saved | 设置未保存 |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | 无法保存此更改。下次启动时，InstallerClean 将恢复为之前的设置。 |
| The destination cannot be inside the Windows Installer folder. | 目标不能位于 Windows Installer 文件夹内。 |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 目标 {0} 解析到了 Windows 系统文件夹之下。请选择 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 之外的路径。 |
| Not enough space | 空间不足 |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | {0} 上放不下<br><br>所需：{1}<br>可用：{2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | 您没有写入 {0} 的权限。<br>请尝试您的用户配置文件中的文件夹，或您拥有的驱动器。 |
| The path {0} is too long for Windows. Pick a shorter path. | 路径 {0} 对 Windows 来说太长了。请选择更短的路径。 |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | 文件夹 {0} 不存在，且无法创建。请检查驱动器盘符或网络路径。 |
| Windows cannot write to {0}.<br>Details in {1}. | Windows 无法写入 {0}。<br>详情见 {1}。 |
| Windows cannot write to {0}. The crash log could not be written. | Windows 无法写入 {0}。无法写入崩溃日志。 |
| Cannot write to {0}.<br>Details in {1}. | 无法写入 {0}。<br>详情见 {1}。 |
| Cannot write to {0}. The crash log could not be written. | 无法写入 {0}。无法写入崩溃日志。 |
| File no longer exists. | 文件已不存在。 |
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
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean 为做最后一次检查而把这个文件移到一旁，但 Windows 不允许它把文件放回去。该文件位于 {0}。下次扫描时会再试一次。 |
| Refusing to move files into the Windows Installer folder (destination: {0}). | 拒绝将文件移动到 Windows Installer 文件夹（目标：{0}）。 |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | 备份文件夹必须是指向某个文件夹的完整路径，以驱动器盘符或网络共享开头（例如 D:\Backup，或 \\server\backup）。InstallerClean 无法使用这个：{0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean 已无法确认备份文件夹，因此停了下来。请检查 {0}，然后重新扫描并再试一次。 |
| Cannot write to {0}. | 无法写入 {0}。 |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | 您可以在 {0} 中保存文件，但无法再次打开它们，因此 InstallerClean 不会将文件移动到那里。 |
| A file called '{0}' is already in the backup folder. | 备份文件夹中已经有一个名为“{0}”的文件。 |

## Update check

| English | 简体中文 |
| --- | --- |
| Check for updates | 检查更新 |
| Checking... | 正在检查… |
| Up to date. | 已是最新版本。 |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} 版现已推出。当前版本为 {1}。 |
| It's strongly recommended to use the latest version. | 强烈建议使用最新版本。 |
| Download it from GitHub | 从 GitHub 下载 |
| Download .NET Framework 4.8 from Microsoft | 从 Microsoft 下载 .NET Framework 4.8 |
| Update now | 立即更新 |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | 此副本由 Scoop 安装。要更新，请关闭 InstallerClean 并运行： |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | 此副本由 Scoop 为所有用户安装。要更新，请关闭 InstallerClean，以管理员身份打开终端并运行： |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | 此版本需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后打开 InstallerClean 进行更新。 |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} 无法自动安装。 |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean 无法判断自己是否由其安装程序安装，因此无法自行更新。 |
| Copied | 已复制 |
| Couldn't copy it. Select the command and copy it yourself. | 无法复制。请选中该命令并手动复制。 |
| _Continue without updating | 不更新，直接继续(_C) |
| Downloading InstallerClean {0}... | 正在下载 InstallerClean {0}… |
| Checking the download... | 正在检查下载的文件… |
| The update couldn't be downloaded. | 无法下载更新。 |
| The update couldn't be installed. | 无法安装更新。 |
| InstallerClean has been updated to {0}. | InstallerClean 已更新到 {0} 版。 |
| What's new | 更新内容 |
| Couldn't reach GitHub. Check your internet connection and try again. | 无法连接到 GitHub。请检查您的网络连接后重试。 |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | 更新检查收到的是一个错误，而不是 GitHub 的发布页面。请稍后重试，或在浏览器中打开[发布页面]。 |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | 更新检查无法从 GitHub 的响应中判断哪个版本是最新的。请稍后重试，或在浏览器中打开[发布页面]。 |
| The check timed out. Your connection to GitHub may be slow; try again. | 检查超时。您与 GitHub 的连接可能较慢；请重试。 |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | 检查因未知原因失败。如果您需要报告此问题，详情在 {0} 中。 |
| The check failed for an unknown reason. The crash log could not be written. | 检查因未知原因失败。无法写入崩溃日志。 |

## Opening links in your browser

| English | 简体中文 |
| --- | --- |
| Couldn't open your browser | 无法打开您的浏览器 |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | 链接已复制到剪贴板，您可以自己粘贴：<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean 也无法把链接复制到剪贴板，链接在这里：<br><br>{0} |

## Startup and crashes

| English | 简体中文 |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | 已在运行。 |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | 发生了意外错误，InstallerClean 需要关闭。<br><br>{0}<br><br>详情已写入：<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | 发生了意外错误，InstallerClean 需要关闭。<br><br>{0}<br><br>无法写入崩溃日志。 |
| Startup error | 启动错误 |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean 无法启动，因为它旁边有一个名为 {0} 的文件，而 InstallerClean 本身并不附带这样的文件。请删除该文件，然后再次运行 InstallerClean。<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean 需要 Windows 10 版本 1607 或更高版本，或 Windows 11。 |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean 需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次打开 InstallerClean。 |
| Failed to start ({0}). Details written to:<br>{1} | 启动失败（{0}）。详情已写入：<br>{1} |
| Failed to start ({0}). The crash log could not be written. | 启动失败（{0}）。无法写入崩溃日志。 |
| Administrator rights needed | 需要管理员权限 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean 需要管理员权限才能看到这台电脑上安装的每个程序，但它当前没有以管理员身份运行，所以不会扫描。没有做任何更改。<br><br>请以管理员身份重新运行 InstallerClean。 |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log 记录 InstallerClean 未处理的异常。<br># 在提升权限的情况下，框架的异常消息可能包含当前会话中的文件路径<br># （包括 Windows Installer 查询所枚举的其他用户的配置文件）。<br># 更新检查或结果日志上传的网络故障消息，可能包含目标 URL 以及<br># 解析出的 IP 或代理地址。关于无法读取的 Windows Installer 记录的<br># 条目，可能包含 Windows 账户 SID（S-1-5-21-...）以及已安装软件的<br># 产品代码。<br># 把此文件附到公开的错误报告之前，请先删除这三类信息。<br> |

## Tooltips (hover text)

| English | 简体中文 |
| --- | --- |
| Any tip is much appreciated | 任何打赏都非常感谢 |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | 已请求取消。InstallerClean 正在等待当前步骤到达一个可以停下来的位置。在大量 I/O 操作或 MSI 数据库调用期间，这可能需要几秒钟。 |
| Close | 关闭 |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | 我本该为 InstallerClean 收费，因为它花费了大量心血，但我希望它保持免费，好帮助尽可能多的人。您的捐赠让这一切变得值得，我非常感激。 |
| A star helps other people find it | 点个星有助于更多人发现 InstallerClean |
| Minimise | 最小化 |
| Maximise | 最大化 |
| Restore Down | 向下还原 |
| Move the unneeded files to the backup folder | 把不需要的文件移动到备份文件夹 |
| Move the unneeded files to a backup folder. You'll choose it next. | 把不需要的文件移动到一个备份文件夹。您接下来会选择它。 |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | 把不需要的文件移动到备份文件夹。它在同一个驱动器上，所以要等您删除那个文件夹后才会释放空间。 |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | 永久删除不需要的文件。如果您想有机会自己确认一切正常，请改用移动。 |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | 来自内嵌 Authenticode 证书的使用者名称。未验证证书链。 |
| Change language. The program will restart. | 更改语言。程序会重启。 |

## Screen reader labels

| English | 简体中文 |
| --- | --- |
| Leave a tip | 打赏 |
| Leave a tip | 打赏 |
| Leave a tip | 打赏 |
| Cancel operation | 取消操作 |
| Cancel scan | 取消扫描 |
| Cancel startup scan | 取消启动扫描 |
| Carry on without it, drive {0} | 不再等待并继续，驱动器 {0} |
| Carry on without it, {0} | 不再等待并继续，{0} |
| Close | 关闭 |
| Close window | 关闭窗口 |
| Close result and return to main window | 关闭结果并返回主窗口 |
| Leave a star on github | 在 github 上点个星 |
| Minimise | 最小化 |
| Maximise | 最大化 |
| Restore Down | 向下还原 |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | 永久删除会移除这些不需要的文件。取消则不删除任何内容并关闭。 |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | 移动会将不需要的文件放入所选的目标文件夹。取消则让它们留在原处。 |
| Say thanks | 道声谢 |
| Check for updates | 检查更新 |
| Checks github's releases page for a newer version. | 在 github 的发布页面上检查是否有较新版本。 |
| Opens the readme on github in your browser. | 在浏览器中打开 github 上的 readme。 |
| Opens this version's release page on github in your browser. | 在浏览器中打开 github 上此版本的发布页面。 |
| Opens the issue tracker on github.com in your browser. | 在浏览器中打开 github.com 上的问题追踪页面（Issues）。 |
| Shows the licences of the fonts, icons and code InstallerClean includes. | 显示 InstallerClean 所含字体、图标和代码的许可证。 |
| If ticked, InstallerClean checks github for a newer version when you run it. | 勾选后，InstallerClean 运行时会在 github 上检查是否有较新版本。 |
| Download it from github | 从 github 下载 |
| Opens InstallerClean's releases on github in your browser, newest first. | 在浏览器中打开 github 上 InstallerClean 的所有发布版本，最新的在前。 |
| Download .NET Framework 4.8 from Microsoft | 从 Microsoft 下载 .NET Framework 4.8 |
| Copy the command | 复制命令 |
| Scoop's update command | Scoop 更新命令 |
| Opens the licence file on github.com in your browser. | 在浏览器中打开 github.com 上的许可证文件。 |
| Backup folder | 备份文件夹 |
| Patches | 补丁 |
| Product details | 产品详情 |
| Backup folder | 备份文件夹 |
| Operation progress | 操作进度 |
| Scan {InstallerFolder} again | 重新扫描 {InstallerFolder} |
| Scanning progress | 扫描进度 |
| Startup scan progress | 启动扫描进度 |
| Details, unneeded files | 详情，不需要的文件 |
| Available for cleanup. | 可供清理。 |
| Details, files left alone | 详情，原样保留的文件 |
| Read-only inventory. | 只读清单。 |
| Sorted by {0}, ascending | 已按{0}升序排序 |
| Sorted by {0}, descending | 已按{0}降序排序 |
| Scan results | 扫描结果 |
| Result details | 结果详情 |
| File details | 文件详情 |
| Product details | 产品详情 |
| Dialog text | 对话框文本 |
| Waiting for a drive or share | 正在等待驱动器或共享 |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | 无法处理的文件 |
| Explains this folder, and how to recover a file, in the README | 在 README 中解释了这个文件夹，以及如何恢复文件 |
| {0} Press Alt+{1} to carry on without it. {2} | {0}按 Alt+{1} 可不再等待并继续。{2} |
| What the report holds | 报告包含哪些内容 |
| What the report holds | 报告包含哪些内容 |
| Change language | 更改语言 |
| The program will restart. | 程序会重启。 |

## File picker

| English | 简体中文 |
| --- | --- |
| Choose destination folder for moved files | 为移动的文件选择目标文件夹 |

## Version

| English | 简体中文 |
| --- | --- |
| Version {0} | 版本 {0} |

## Word forms (singular and plural)

| English | 简体中文 |
| --- | --- |
| file | 文件 |
| files | 文件 |
| error | 错误 |
| errors | 错误 |
| package | 程序包 |
| packages | 程序包 |
| product | 产品 |
| products | 产品 |
| patch | 补丁 |
| patches | 补丁 |

## Sizes and times

| English | 简体中文 |
| --- | --- |
| ,  | 、 |
| drive {0} | 驱动器 {0} |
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

| English | 简体中文 |
| --- | --- |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean 需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次运行 InstallerClean。 |
| Error: unknown argument '{0}' | 错误：未知参数“{0}” |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | 错误：出现意外的多余参数“{0}”。如果目标文件夹的路径中含有空格，请给整个路径加上引号：/m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | 错误：出现意外的多余参数“{0}”。/s 和 /d 不接受其他参数，每次运行也只能使用一个开关。 |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | 错误：意外的多余参数“{0}”。/putback 不接受其他参数。 |
| Cancelling... | 正在取消… |
| Cancelled. | 已取消。 |
| Error: unexpected failure ({0}). Details written to {1}. | 错误：意外故障（{0}）。详情已写入 {1}。 |
| Error: unexpected failure ({0}). The crash log could not be written. | 错误：意外故障（{0}）。崩溃日志无法写入。 |
| Scanning {InstallerFolder}... | 正在扫描 {InstallerFolder}… |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | 正在等待另一次 InstallerClean 运行把文件放回 {InstallerFolder} 完毕… |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | 另一次 InstallerClean 运行仍在把文件放回 {InstallerFolder}，因此本次扫描没有等它完成就继续进行了。 |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | 本次运行没有放回任何文件：在本次运行停止等待时，另一次 InstallerClean 运行仍在把文件放回 {InstallerFolder}。 |
| Found {0} unneeded {1} to clean up ({2}). | 找到 {0} 个可清理的、不需要的{1}（{2}）。 |
| No unneeded files identified. | 未识别出不需要的文件。 |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但该程序的更新或卸载可能会失败。要把该文件放回去，您需要您当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要这个文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。 |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但这些程序的更新或卸载可能会失败。要把某个文件放回去，您需要该程序当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要该文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean 已停止等待驱动器 {0}，因此把没有该驱动器就无法核对的文件原样保留了下来。待它恢复正常响应后，请重新运行该命令。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean 已停止等待 {0}，因此把没有该位置就无法核对的文件原样保留了下来。待它恢复正常响应后，请重新运行该命令。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean 已停止等待多个驱动器或共享（{0}），因此把没有它们就无法核对的文件原样保留了下来。待它们恢复正常响应后，请重新运行该命令。 |
| Deleting {0} unneeded {1}... | 正在删除 {0} 个不需要的{1}… |
| Permanently deleted {0} unneeded {1}. | 已永久删除 {0} 个不需要的{1}。 |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | 错误：未指定移动目标位置。请使用 /m 路径。（在 GUI 中设置的默认位置是按用户保存的，不适用于计划任务或服务账户下的运行。） |
| Error: destination cannot be inside the Windows Installer folder. | 错误：目标位置不能位于 Windows Installer 文件夹内。 |
| Error: destination must be a fully qualified path. Got: {0} | 错误：目标位置必须是完整路径。收到：{0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 错误：目标 {0} 解析到了 Windows 系统文件夹之下。请选择 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 之外的路径。 |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | 错误：{0} 上的空间不足。移动这些文件需要 {1}，而可用空间为 {2}。没有移动任何内容。 |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | 错误：此刻有程序正在使用 Windows Installer，比如 Windows 更新，或者某个正在安装或卸载的程序。在此期间 /m 和 /d 会被阻止。等它结束后再试。 |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 错误：Windows Installer 先前的一次安装尚未完成。/m 和 /d 会被阻止，因此 InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows，然后重新运行该命令。等待重启的安装会在重启后继续进行。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。 |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | 错误：Windows 有一项对 {InstallerFolder} 的更改在等待下次重启（{0}）。/m 和 /d 会被阻止。请重启 Windows，然后再试。 |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | 错误：Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件，因此无法排除这些文件位于 {InstallerFolder} 的可能。/m 和 /d 会被阻止。请重启 Windows，然后再试。 |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | 错误：InstallerClean 无法读取它在碰 {InstallerFolder} 之前会检查的一项注册表值，因此无法判断 Windows Installer 是否正忙，或是否有等待重启的工作。/m 和 /d 会被阻止。请重启 Windows 后再试。如果仍然读不到，这台机器就不是 InstallerClean 能清理的。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 错误：InstallerClean 无法检查 Windows Installer 是否正忙，因此无法排除有安装正在进行。/m 和 /d 会被阻止。请重启 Windows 后再试。如果检查仍然失败，这台机器就不是 InstallerClean 能清理的。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 错误：InstallerClean 无法检查 Windows Installer 是否正忙，因为 Windows 报告了一个错误：{0}（错误 {1}），因此无法排除有安装正在进行。/m 和 /d 会被阻止。请重启 Windows 后再试。如果检查仍然失败，这台机器就不是 InstallerClean 能清理的。 |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | 错误：Windows Installer 仍在运行。在程序安装、更新或卸载后的几分钟内，以及只要还有安装程序的窗口开着，它都会如此。在它停止之前，/m 和 /d 会被阻止。请几分钟后再试。 |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | 错误：Windows Installer 有未完成的操作，因此 /m 和 /d 会被阻止，InstallerClean 不会去碰 {InstallerFolder}。等它解决后再试。 |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | 正在等待 Windows Installer 完成。完成后 InstallerClean 会自行继续。 |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. |
| Checking the remaining files again. | 正在再次检查剩余的文件。 |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | 错误：Windows Installer 持续忙碌了 30 分钟，因此 InstallerClean 已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。请稍后再次运行该命令以继续。 |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | 错误：在 InstallerClean 检查文件期间，Windows Installer 的记录一直在变化，在安装或更新程序时就会出现这种情况，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。请在安装结束后再试。 |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 错误：Windows 不允许 InstallerClean 监视 Windows Installer 存放记录的注册表项，所以它无法判断这些记录在它工作期间是否发生变化，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。 |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {1}), so it didn't move or delete anything. | Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {1}), so it didn't move or delete anything. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | 扫描开始时，Windows Installer 正忙，比如正在处理 Windows 更新，或者某个正在安装或卸载的程序。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。等 Windows Installer 忙完后，请重新运行该命令。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 扫描开始时，Windows Installer 先前的一次安装尚未完成，因此 InstallerClean 把在那次安装完成之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。等待重启的安装会在重启后继续进行。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 扫描开始时，Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此 InstallerClean 把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 扫描开始时，Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件。因此它把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows 拒绝了 InstallerClean 检查扫描开始时 Windows Installer 是否正忙的权限。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 无法读取它会检查的一项 Windows 设置，因此无法判断扫描开始时 Windows Installer 是否正忙，或是否有等待重启的工作。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙，因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙。Windows 报告了一个错误：{0}（错误 {1}）。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | 扫描开始时，Windows Installer 有未完成的操作，因此 InstallerClean 把在该操作完成之前无法核对的文件原样保留了下来。等它完成后，请重新运行该命令。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | 扫描期间这台计算机的时钟倒退或变慢了，因此 InstallerClean 把无法判断是否刚被添加或更改的文件原样保留了下来。请重新运行该命令。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | 错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它无法排除某个文件在中途变得需要。没有删除任何文件。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | 错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它无法排除某个文件在中途变得需要。没有移动任何文件。 |
| Moving {0} unneeded {1} to {2}... | 正在把 {0} 个不需要的{1}移动到 {2}… |
| Moved {0} unneeded {1}. | 已移动 {0} 个不需要的{1}。 |
| Check that your programs still update and uninstall as normal, then delete {0}. | 请确认您的程序仍能照常更新和卸载，然后删除 {0}。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean 是免费的。如果它帮到了您，欢迎打赏，非常感谢：{0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | 立即更新？强烈建议使用最新版本。[{0}/{1}] |
| Y | Y |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | 一分钟内没有回答，因此 InstallerClean 会像无人可回答时一样，不询问直接更新。 |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | 发送本次运行的匿名报告？报告已保存在 {0}。输入 ? 可查看其内容。[{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] |
| the chart at {0} | 地址为 {0} 的图表 |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 报告会把您的结果添加到{0}中，图表显示人们用 InstallerClean 释放了多少空间。报告还包含以下技术细节，帮助我发现程序错误： |
| The full report is printed below. | 完整报告打印在下方。 |
| Report sent. Thank you. | 报告已发送。谢谢。 |
| Report not sent. | 报告未发送。 |
| No answer after a minute. | 一分钟内没有回答。 |
| Cancelled while sending the report. It may have arrived anyway. | 发送报告时已取消。报告仍可能已送达。 |
| The report could not be sent. It is kept in {0}. | 无法发送报告。报告保存在 {0}。 |
| Sending a report left waiting by an earlier run. | 正在发送较早一次运行留下的待发送报告。 |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | 新版本将扫描并列出找到的内容，不会删除任何文件。如需删除，请在之后再次运行 /d。 |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | 新版本将扫描并列出找到的内容，不会移动任何文件。如需移动，请在之后再次运行 /m。 |
| InstallerClean is in use, so it can't update itself now. | InstallerClean 正在使用中，因此现在无法自行更新。 |
| Running {0} with InstallerClean {1} instead. | 改为使用 InstallerClean {1} 运行 {0}。 |
| The newer version couldn't be run. | 无法运行较新的版本。 |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | 使用 InstallerClean {1} 运行 {0}。运行结束后，它将取代此副本。 |
| {0}: {1} | {0}：{1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | 此版本需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次运行 InstallerClean 进行更新。 |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | 撤销很简单。把它们从 {0} 移回 {InstallerFolder}，一切就会恢复原样。 |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean 已无法确认备份文件夹，因此停了下来。请检查 {0}，然后重新运行该命令。 |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | 另一个 InstallerClean 进程正持有单实例锁（应用程序窗口、另一次命令行运行，或它的卸载程序）。退出代码 75（暂时性）；稍后可安全重试。 |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | 在 {1} 个{2}中删除 {0} 个后已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 2（部分完成）。 |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | 将 {1} 个{2}中的 {0} 个移动到 {3} 后已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 2（部分完成）。 |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 在删除任何文件之前已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 75（暂时性）。 |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 在移动任何文件之前已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 75（暂时性）。 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean 需要管理员权限才能看到这台电脑上安装的每个程序，但它当前没有以管理员身份运行，所以不会扫描。没有做任何更改。请从管理员命令提示符重新运行。 |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean 需要管理员权限才能把文件放回 {InstallerFolder}，但它当前没有以管理员身份运行，所以没有放回任何文件。没有做任何更改。请从管理员命令提示符重新运行。 |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | 注意：事件日志写入失败。请检查应用程序日志的权限或组策略。 |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - 清理 {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | 移除没有任何已安装程序仍然需要的 .msi 和 .msp 缓存文件。 |
| Needs an elevated (administrator) prompt and won't scan without one. | 需要管理员命令提示符，否则不会扫描。 |
| Usage: | 用法： |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     显示此帮助（也接受 /?、-h） |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  显示版本号（也接受 -v） |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  显示第三方声明 |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         仅扫描 - 列出不需要的文件 |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         永久删除不需要的文件 |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         移动到已保存的备份文件夹 |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m 路径    移动到指定路径 |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli 会占住命令提示符直到结束，<br>因此脚本或计划任务可以等待它完成。 |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | 该文件夹按用户保存；计划任务或 SYSTEM 运行需要 /m 路径。 |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | 扫描前，它会检查是否有较新版本的 InstallerClean，除非运行它的<br>账户已关闭“自动检查更新”。如果它的窗口显示在屏幕上，且输入和<br>输出都没有被重定向，它会在更新前询问，一分钟内无人回答则直接<br>更新。在其他情况下，例如设置为无论是否有人登录都运行的计划<br>任务，它会直接更新而不询问。<br>添加 /noupdate 可跳过检查。 |
| Exit codes: | 退出代码： |
|   0   success: the run did what it was asked |   0   成功：本次运行做了要求的事 |
|   1   nothing processed: the run failed or was refused |   1   没有处理任何内容：本次运行失败或被拒绝 |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   部分：部分已处理，部分未处理（失败或中途按了 Ctrl+C） |
|   75  transient: a temporary condition blocked the run (see the message) |   75  暂时性：临时状况阻止了本次运行（见相关消息） |
|   130 cancelled (Ctrl+C) |   130 已取消（Ctrl+C） |
