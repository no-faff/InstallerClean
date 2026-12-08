#!/usr/bin/env node
// Simplified Chinese (zh-Hans) satellite generator for InstallerClean. Copied
// from gen-strings-template.mjs (ko new pattern); only OUT and the MAP values
// differ. Works FROM THE ENGLISH SOURCE (Strings.resx): replaces each key's
// inner <value>, strips the machine-contract Cli.EventLog* keys, keeps the
// human Cli keys, and self-verifies against the neutral. Output is LF, UTF-8.
//
// Chinese plural rule (DisplayHelpers.CategoryFor, case "zh"): PluralCategory
// .Other at every count. Chinese nouns do not inflect for number, so there are
// NO .One/.Few/.Many override keys, and the Plural.* pairs are identical (both
// 文件 etc). The hardcoded .Singular/.Plural sentence pairs are translated on
// both members and come out identical.
//
// Register: 您 (formal-polite) throughout, dropped on imperatives, matching
// README.zh-CN.md and the Windows Chinese UI convention; warmth from word
// choice, never 你. Platform terms from Windows: About = 关于, Run as
// administrator = 以管理员身份运行, registry = 注册表, Event Log / Application
// log / Group Policy = 事件日志 / 应用程序日志 / 组策略.
//
// MAP values are the committed Strings.zh-Hans.resx <value> bytes verbatim: \\
// is one backslash (the paths), \n is a real newline (the multi-line values),
// &#10; is the literal entity where the neutral uses it, {0}/{1} are .NET
// placeholders left verbatim.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.zh-Hans.resx`;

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

// Per-language keeps. Simplified Chinese translates every word, so the only
// values left as the English are the unit suffixes below.
const ALSO_KEEP = [
  // The size and elapsed unit suffixes. Simplified Chinese abbreviates them exactly as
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
  // The command line's answer letters stay Y and N, as a console in this language
  // conventionally takes them.
  'Cli.UpdateAnswerYes',
  'Cli.UpdateAnswerNo',
];

const MAP = {
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `关于`,
  'Window.Registered.Title': `原样保留的文件`,
  'Window.Orphaned.Title': `不需要的文件，可安全删除`,
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `补丁`,
  'Section.Registered.Details': `产品详情`,
  'Section.Backup.Folder': `备份文件夹`,
  'Section.SayThanks': `道声谢`,
  'Field.Reason': `原因`,
  'Field.Author': `作者`,
  'Field.Application': `应用程序`,
  'Field.Title': `标题`,
  'Field.Subject': `主题`,
  'Field.Keywords': `关键字`,
  'Field.SigningCertificate': `签名证书`,
  'Field.FileSize': `文件大小`,
  'Field.Comment': `备注`,
  'Field.ProductName': `产品名称`,
  'Field.File': `文件`,
  'Field.Size': `大小`,
  'Field.Patches': `补丁`,
  'Field.UnknownProductName': `（未知）`,
  'Field.PatchesOnly': `（仅补丁）`,
  'Field.Missing': `缺失`,
  'Action.About': `关于(_A)`,
  'Action.Copy': `复制`,
  'Action.Cut': `剪切`,
  'Action.Paste': `粘贴`,
  'Action.SelectAll': `全选`,
  'Action.Browse': `浏览(_B)…`,
  'Action.Cancel': `取消(_C)`,
  'Action.CheckForUpdates': `检查更新(_U)`,
  'Action.Close': `关闭(_C)`,
  'Action.DeletePermanently': `永久删除(_D)`,
  'Action.Done': `完成(_D)`,
  'Action.Details': `详情`,
  'Action.LeaveATip': `打赏(_L)`,
  'Action.Donate': `打赏(_L)`,
  'Action.DonateSmall': `打赏`,
  'Action.LeaveStarOnGitHub': `在 GitHub 上点个星(_S)`,
  'Action.Licence': `Apache 2.0 许可证`,
  'Action.Move': `移动(_M)`,
  'Action.BackupFolderPlaceholder': `若选择移动而非删除，此处填写文件夹路径。`,
  'Action.Rescan': `重新扫描(_R)`,
  'Automation.LeaveATip.About': `打赏`,
  'Automation.Donate': `打赏`,
  'Automation.DonateSmall': `打赏`,
  'Automation.CancelOperation': `取消操作`,
  'Automation.CancelScan': `取消扫描`,
  'Automation.CancelStartupScan': `取消启动扫描`,
  'Automation.Close': `关闭`,
  'Automation.CloseWindow': `关闭窗口`,
  'Automation.CloseResult': `关闭结果并返回主窗口`,
  'Automation.LeaveStarOnGitHub.About': `在 github 上点个星`,
  'Automation.Minimise': `最小化`,
  'Automation.Maximise': `最大化`,
  'Automation.Restore': `向下还原`,
  'Automation.ConfirmDelete': `永久删除会移除这些不需要的文件。取消则不删除任何内容并关闭。`,
  'Automation.ConfirmMove': `移动会将不需要的文件放入所选的目标文件夹。取消则让它们留在原处。`,
  'Automation.SayThanks': `道声谢`,
  'Automation.CheckForUpdates': `检查更新`,
  'Automation.CheckForUpdates.HelpText': `在 github 的发布页面上检查是否有较新版本。`,
  'Automation.Licence.HelpText': `在浏览器中打开 github.com 上的许可证文件。`,
  'Automation.Section.BackupFolder': `备份文件夹`,
  'Automation.Section.Patches': `补丁`,
  'Automation.Section.ProductDetails': `产品详情`,
  'Automation.BackupFolder': `备份文件夹`,
  'Automation.OperationProgress': `操作进度`,
  'Automation.RescanInstaller': `重新扫描 {InstallerFolder}`,
  'Automation.ScanningProgress': `扫描进度`,
  'Automation.StartupScanProgress': `启动扫描进度`,
  'Automation.ViewOrphanedFiles': `详情，不需要的文件`,
  'Automation.ViewOrphanedFiles.HelpText': `可供清理。`,
  'Automation.ViewRegisteredFiles': `详情，原样保留的文件`,
  'Automation.ViewRegisteredFiles.HelpText': `只读清单。`,
  'Automation.SortStatus.Ascending': `已按{0}升序排序`,
  'Automation.SortStatus.Descending': `已按{0}降序排序`,
  'Automation.Scroll.ScanResults': `扫描结果`,
  'Automation.Scroll.ResultDetails': `结果详情`,
  'Automation.Scroll.FileDetails': `文件详情`,
  'Automation.Scroll.DialogBody': `对话框文本`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `无法处理的文件`,
  'Automation.RegisteredMissingSeeAlso': `在 README 中解释了这个文件夹，以及如何恢复文件`,
  'Tooltip.LeaveATip.About': `任何打赏都非常感谢`,
  'Tooltip.CancellingPending': `已请求取消。InstallerClean 正在等待当前步骤到达一个可以停下来的位置。在大量 I/O 操作或 MSI 数据库调用期间，这可能需要几秒钟。`,
  'Tooltip.Close': `关闭`,
  'Tooltip.LeaveStarOnGitHub.About': `点个星有助于更多人发现 InstallerClean`,
  'Tooltip.Minimise': `最小化`,
  'Tooltip.Maximise': `最大化`,
  'Tooltip.Restore': `向下还原`,
  'Tooltip.Move': `把不需要的文件移动到备份文件夹`,
  'Tooltip.MoveNeedsDestination': `把不需要的文件移动到一个备份文件夹。您接下来会选择它。`,
  'Tooltip.Delete': `永久删除不需要的文件。如果您想有机会自己确认一切正常，请改用移动。`,
  'Tooltip.SigningCertificate': `来自内嵌 Authenticode 证书的使用者名称。未验证证书链。`,
  'Body.MainExplanation.Lead': `下面这些不需要的文件都可以安全删除。`,
  'Body.MainExplanation.Why': `它们位于 {InstallerFolder} 中。InstallerClean 会就每个已安装的程序询问 Windows：当没有任何程序认领某个文件时（{0}），或者当更新的补丁已经取代了它、并且没有任何程序能够回退到它时（{1}），该文件才会被列为可安全删除。`,
  'Body.MainExplanation.Action': `把它们移动到您选择的备份文件夹，等您确信自己的程序仍能照常更新和卸载时，再删除那个文件夹。把它们放回 {InstallerFolder} 就能恢复原状。或者现在就永久删除。`,
  'Body.PendingReboot.MsiExecuteMutex': `此刻有程序正在使用 Windows Installer，比如 Windows 更新，或者某个正在安装或卸载的程序。在此期间，移动和删除会暂停，InstallerClean 在它结束之前不会去碰 {InstallerFolder}。之后重新扫描，两者就会恢复。`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果 Windows 仍然拒绝，这台机器就不是 InstallerClean 能清理的。`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean 无法检查 Windows Installer 是否正忙，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果仍然无法检查，这台机器就不是 InstallerClean 能清理的。`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean 无法检查 Windows Installer 是否正忙，因为 Windows 报告了一个错误：{0}（错误 {1}）。移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果仍然无法检查，这台机器就不是 InstallerClean 能清理的。`,
  'Body.PendingReboot.InstallerInProgress': `Windows Installer 先前的一次安装尚未完成，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows。等待重启的安装会在重启后继续进行。下次启动 InstallerClean 时，它会再次进行检查。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。`,
  'Body.PendingReboot.PendingRenameInCache': `Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Body.NoFileSelected': `选择一个文件以查看详情。`,
  'Body.NoProductSelected': `选择一个产品以查看详情。`,
  'Body.NoMetadata': `没有可用的元数据。`,
  'Body.RegisteredMissingFromDisk': `这个安装文件不见了。现在不会造成任何麻烦，直到有一天您尝试更新或卸载它所属的程序为止。到那时这一步可能会失败，因为 Windows 会寻找这个文件而找不到它。\n\n要把它放回去，您需要您当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要这个文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README 用 Microsoft 自己的原话[解释了这个文件夹]，以及如何恢复文件。`,
  'Body.NoPatches': `（无）`,
  'Reason.Orphaned': `孤立`,
  'Reason.Superseded': `被取代`,
  'Reason.Obsoleted': `已废弃`,
  'Status.Scanning': `正在扫描…`,
  'Status.Cancelling': `正在取消…`,
  'Status.StartingScan': `正在开始扫描…`,
  'Status.QueryingApi': `正在向 Windows 查询已安装的软件…`,
  'Status.ScanningCache': `正在扫描安装程序缓存文件夹…`,
  'Status.CheckingRegistry': `正在检查注册表中的其他程序包…`,
  'Status.RegisteredPackagesFound': `正在比对文件与已安装的程序…`,
  'Status.CheckingRemaining': `正在检查其余文件…`,
  'Status.ScanComplete': `扫描完成（{0}）`,
  'Status.FoundUnused': `找到 {0} 个{1}，可安全删除。`,
  'Status.PreparingDestination': `正在准备目标文件夹…`,
  'Status.Moving': `正在移动不需要的文件…`,
  'Status.Deleting': `正在删除不需要的文件…`,
  'Status.MoveCancelled.Partial': `移动已取消。{1} 个{2}中已处理 {0} 个。`,
  'Status.DeleteCancelled.Partial': `删除已取消。{1} 个{2}中已处理 {0} 个。`,
  'Status.MoveFailed': `{0}。详情见 {1}。`,
  'Status.MoveFailed.NoLog': `{0}。无法写入崩溃日志。`,
  'Status.DeleteFailed': `{0}。详情见 {1}。`,
  'Status.DeleteFailed.NoLog': `{0}。无法写入崩溃日志。`,
  'Status.ScanAccessDenied': `访问被拒绝。Windows 拒绝了扫描。`,
  'Status.ScanStopped': `扫描已停止。`,
  'Status.ScanCancelled': `扫描已取消。`,
  'Status.Ready': `就绪`,
  'Status.ScanFailedDetails': `扫描失败（{0}）。详情见 {1}。`,
  'Status.ScanFailedDetails.NoLog': `扫描失败（{0}）。无法写入崩溃日志。`,
  'Completion.AllClean': `干干净净`,
  'Completion.NothingToCleanUp': `{InstallerFolder} 中没有需要清理的内容`,
  'Completion.NothingToCleanUpReceipt': `扫描了 {0} 个{1}，用时：{2}`,
  'Completion.Freed': `已释放 {0}`,
  'Completion.Moved': `已移动 {0}`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `没有移动任何文件`,
  'Completion.NothingDeleted': `没有删除任何文件`,
  'Completion.FailedCount.Singular': `{0} 个文件无法移动。`,
  'Completion.FailedCount.Plural': `{0} 个文件无法移动。`,
  'Completion.FailedCountDelete.Singular': `{0} 个文件无法删除。`,
  'Completion.FailedCountDelete.Plural': `{0} 个文件无法删除。`,
  'Completion.MoveSummary.Singular': `已将 {0} 个{1}移动到：{2}`,
  'Completion.MoveSummary.Plural': `已将 {0} 个{1}移动到：{2}`,
  'Completion.PermanentDeleteSummary.Singular': `已永久删除 {0} 个{1}`,
  'Completion.PermanentDeleteSummary.Plural': `已永久删除 {0} 个{1}`,
  'Summary.RegisteredStillUsed.Singular': `{0} 个文件原样保留`,
  'Summary.RegisteredStillUsed.Plural': `{0} 个文件原样保留`,
  'Summary.OrphanedToCleanUp.Singular': `{0} 个不需要的文件可清理`,
  'Summary.OrphanedToCleanUp.Plural': `{0} 个不需要的文件可清理`,
  'Summary.MissingFromDisk.Singular': `Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但该程序的更新或卸载可能会失败。请打开详情了解该怎么做。`,
  'Summary.MissingFromDisk.Plural': `Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但这些程序的更新或卸载可能会失败。请打开详情了解该怎么做。`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `另外 {0} 个程序`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `另外 {0} 个程序`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} 个在记录中没有标明程序的文件`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} 个在记录中没有标明程序的文件`,
  'Summary.OperationFiles': `{1} 个{2}中的 {0} 个`,
  'Summary.OrphanedWindow': `{0} 个不需要的{1}（{2}）`,
  'Summary.RegisteredWindow.Singular': `{0} 个文件原样保留（{1}）`,
  'Summary.RegisteredWindow.Plural': `{0} 个文件原样保留（{1}）`,
  'Confirm.MoveTitle': `移动 {0} 个{1}（{2}）？`,
  'Confirm.DeleteTitle': `删除 {0} 个{1}（{2}）？`,
  'Error.AdminRequiredTitle': `访问被拒绝`,
  'Error.AdminRequiredBody': `Windows 拒绝了 InstallerClean 的访问，因此已停止。没有删除任何内容。\n\nInstallerClean 本来就以管理员身份运行，所以再那样启动一次也无济于事。Windows 没有进一步说明是什么拒绝了访问，因此没有具体可以尝试的办法。`,
  'Error.StoppedTitle': `InstallerClean 已停止`,
  'Error.ScanFailedTitle': `扫描失败`,
  'Error.NothingRemoved': `没有删除任何内容。`,
  'Error.NothingOfferedNothingRemoved': `没有任何文件被列为可安全删除，也没有移除任何内容。`,
  'Error.InstallerDbEmpty': `Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped.`,
  'Error.MsiAccessDenied': `Windows Installer 不允许 InstallerClean 列出已安装的内容。InstallerClean 本来就以管理员身份运行，所以再以管理员身份运行一次也不会有任何改变。没有这份清单，就无法安全地判断哪些缓存文件仍然需要，因此 InstallerClean 停了下来。`,
  'Error.MsiNonSuccess': `Windows Installer 无法向 InstallerClean 提供一份可读的已安装程序清单：它读取了 {1} 个{2}，随后有一个条目返回时无法读取（错误代码为 {0}）。InstallerClean 没有基于只读到一半的清单继续，而是停了下来。`,
  'Error.InvalidDestinationTitle': `目标无效`,
  'Error.DestinationWriteFailedTitle': `无法使用该备份文件夹`,
  'Error.MoveFailedTitle': `移动失败`,
  'Error.DeleteFailedTitle': `删除失败`,
  'Error.SettingNotSavedTitle': `设置未保存`,
  'Error.SettingNotSavedBody': `无法保存此更改。下次启动时，InstallerClean 将恢复为之前的设置。`,
  'Error.DestinationInsideInstaller': `目标不能位于 Windows Installer 文件夹内。`,
  'Error.DestinationInSystemFolder': `目标 {0} 解析到了 Windows 系统文件夹之下。请选择 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 之外的路径。`,
  'Error.NotEnoughSpaceTitle': `空间不足`,
  'Error.NotEnoughSpaceBody': `{0} 上放不下\n\n所需：{1}\n可用：{2}`,
  'Error.AccessDeniedDestination': `您没有写入 {0} 的权限。\n请尝试您的用户配置文件中的文件夹，或您拥有的驱动器。`,
  'Error.PathTooLong': `路径 {0} 对 Windows 来说太长了。请选择更短的路径。`,
  'Error.DestinationMissing': `文件夹 {0} 不存在，且无法创建。请检查驱动器盘符或网络路径。`,
  'Error.IOWriteDestination': `Windows 无法写入 {0}。\n详情见 {1}。`,
  'Error.IOWriteDestination.NoLog': `Windows 无法写入 {0}。无法写入崩溃日志。`,
  'Error.WriteDestination': `无法写入 {0}。\n详情见 {1}。`,
  'Error.WriteDestination.NoLog': `无法写入 {0}。无法写入崩溃日志。`,
  'Error.MissingSourceFile': `文件已不存在。`,
  'Error.SourceIsReparsePoint.Singular': `This file is stored in a special way that InstallerClean does not touch, so it was left alone.`,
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
  'Error.MoveIntoInstaller': `拒绝将文件移动到 Windows Installer 文件夹（目标：{0}）。`,
  'Error.DestinationNotFullyQualified': `备份文件夹必须是指向某个文件夹的完整路径，以驱动器盘符或网络共享开头（例如 D:\\Backup，或 \\\\server\\backup）。InstallerClean 无法使用这个：{0}`,
  'BrowserLaunch.FailedTitle': `无法打开您的浏览器`,
  'UpdateCheck.Title': `检查更新`,
  'UpdateCheck.Status.Checking': `正在检查…`,
  'UpdateCheck.Status.UpToDate': `已是最新版本。`,
  'UpdateCheck.Failed.NetworkUnavailable': `无法连接到 GitHub。请检查您的网络连接后重试。`,
  'UpdateCheck.Failed.ServerError': `更新检查收到的是一个错误，而不是 GitHub 的发布页面。请稍后重试，或在浏览器中打开[发布页面]。`,
  'UpdateCheck.Failed.ResponseParseError': `更新检查无法从 GitHub 的响应中判断哪个版本是最新的。请稍后重试，或在浏览器中打开[发布页面]。`,
  'UpdateCheck.Failed.Timeout': `检查超时。您与 GitHub 的连接可能较慢；请重试。`,
  'UpdateCheck.Failed.Unknown': `检查因未知原因失败。如果您需要报告此问题，详情在 {0} 中。`,
  'BrowserLaunch.ClipboardOk': `链接已复制到剪贴板，您可以自己粘贴：&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean 也无法把链接复制到剪贴板，链接在这里：&#10;&#10;{0}`,
  'Error.DestinationChangedMidBatch': `InstallerClean 已无法确认备份文件夹，因此停了下来。请检查 {0}，然后重新扫描并再试一次。`,
  'Error.CannotWriteFolder': `无法写入 {0}。`,
  'Error.DestinationCollision': `备份文件夹中已经有一个名为“{0}”的文件。`,
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `已在运行。`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `发生了意外错误，InstallerClean 需要关闭。\n\n{0}\n\n详情已写入：\n{1}`,
  'Startup.UnhandledBody.NoLog': `发生了意外错误，InstallerClean 需要关闭。\n\n{0}\n\n无法写入崩溃日志。`,
  'Startup.ErrorTitle': `启动错误`,
  'Startup.FailedToStart': `启动失败（{0}）。详情已写入：\n{1}`,
  'Startup.FailedToStart.NoLog': `启动失败（{0}）。无法写入崩溃日志。`,
  'FilePicker.ChooseDestinationTitle': `为移动的文件选择目标文件夹`,
  'Version.Display': `版本 {0}`,
  'Plural.File.Singular': `文件`,
  'Plural.File.Plural': `文件`,
  'Plural.Error.Singular': `错误`,
  'Plural.Error.Plural': `错误`,
  'Plural.Package.Singular': `程序包`,
  'Plural.Package.Plural': `程序包`,
  'Plural.Product.Singular': `产品`,
  'Plural.Product.Plural': `产品`,
  'Plural.Patch.Singular': `补丁`,
  'Plural.Patch.Plural': `补丁`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `、`,
  'Display.SentenceSeparator': `。`,
  'Display.ElapsedLong.LessThanASecond': `不到一秒`,
  'Display.ElapsedLong.Seconds': `{0:F1} 秒`,
  'Cli.UnknownArgument': `错误：未知参数“{0}”`,
  'Cli.Cancelling': `正在取消…`,
  'Cli.Cancelled': `已取消。`,
  'Cli.GenericError': `错误：意外故障（{0}）。详情已写入 {1}。`,
  'Cli.GenericError.NoLog': `错误：意外故障（{0}）。崩溃日志无法写入。`,
  'Cli.ScanningInstaller': `正在扫描 {InstallerFolder}…`,
  'Cli.FoundOrphans': `找到 {0} 个可清理的、不需要的{1}（{2}）。`,
  'Cli.DeletingFiles': `正在删除 {0} 个不需要的{1}…`,
  'Cli.DeletedFiles': `已永久删除 {0} 个不需要的{1}。`,
  'Cli.NoMoveDestination': `错误：未指定移动目标位置。请使用 /m 路径。（在 GUI 中设置的默认位置是按用户保存的，不适用于计划任务或服务账户下的运行。）`,
  'Cli.MoveDestinationInsideInstaller': `错误：目标位置不能位于 Windows Installer 文件夹内。`,
  'Cli.MoveDestinationRelative': `错误：目标位置必须是完整路径。收到：{0}`,
  'Cli.MoveDestinationInSystemFolder': `错误：目标 {0} 解析到了 Windows 系统文件夹之下。请选择 %SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)% 和 %ProgramData% 之外的路径。`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `错误：此刻有程序正在使用 Windows Installer，比如 Windows 更新，或者某个正在安装或卸载的程序。在此期间 /m 和 /d 会被阻止。等它结束后再试。`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `错误：Windows Installer 先前的一次安装尚未完成。/m 和 /d 会被阻止，因此 InstallerClean 不会去碰 {InstallerFolder}。请重启 Windows，然后重新运行该命令。等待重启的安装会在重启后继续进行。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `错误：Windows 有一项对 {InstallerFolder} 的更改在等待下次重启（{0}）。/m 和 /d 会被阻止。请重启 Windows，然后再试。`,
  'Cli.MovingFiles': `正在把 {0} 个不需要的{1}移动到 {2}…`,
  'Cli.MovedFiles': `已移动 {0} 个不需要的{1}。`,
  'Cli.MutexBlocked': `另一个 InstallerClean 进程正持有单实例锁（应用程序窗口、另一次命令行运行，或它的卸载程序）。退出代码 75（暂时性）；稍后可安全重试。`,
  'Cli.EventLogUnavailable': `注意：事件日志写入失败。请检查应用程序日志的权限或组策略。`,
  'CrashLog.PrivacyHeader': `# crash.log 记录 InstallerClean 未处理的异常。\n# 在提升权限的情况下，框架的异常消息可能包含当前会话中的文件路径\n# （包括 Windows Installer 查询所枚举的其他用户的配置文件）。\n# 更新检查或结果日志上传的网络故障消息，可能包含目标 URL 以及\n# 解析出的 IP 或代理地址。关于无法读取的 Windows Installer 记录的\n# 条目，可能包含 Windows 账户 SID（S-1-5-21-...）以及已安装软件的\n# 产品代码。\n# 把此文件附到公开的错误报告之前，请先删除这三类信息。\n`,
  'Cli.Help.Header': `InstallerClean - 清理 {InstallerFolder}`,
  'Cli.Help.Usage': `用法：`,
  'Cli.Help.Help': `  installerclean-cli --help     显示此帮助（也接受 /?、-h）`,
  'Cli.Help.Version': `  installerclean-cli --version  显示版本号（也接受 -v）`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         仅扫描 - 列出不需要的文件`,
  'Cli.Help.Delete': `  installerclean-cli /d         永久删除不需要的文件`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         移动到已保存的备份文件夹`,
  'Cli.Help.MovePath': `  installerclean-cli /m 路径    移动到指定路径`,
  'Cli.Help.NoteLine1': `installerclean-cli 会占住命令提示符直到结束，&#10;因此脚本或计划任务可以等待它完成。`,
  'Cli.Help.ExitCodesHeader': `退出代码：`,
  'Cli.Help.ExitCodeOk': `  0   成功：本次运行做了要求的事`,
  'Cli.Help.ExitCodeError': `  1   没有处理任何内容：本次运行失败或被拒绝`,
  'Cli.Help.ExitCodePartial': `  2   部分：部分已处理，部分未处理（失败或中途按了 Ctrl+C）`,
  'Cli.Help.ExitCodeTransient': `  75  暂时性：临时状况阻止了本次运行（见相关消息）`,
  'Cli.Help.ExitCodeCancelled': `  130 已取消（Ctrl+C）`,
  'Tooltip.ChangeLanguage': `更改语言。程序会重启。`,
  'Automation.ChangeLanguage': `更改语言`,
  'Automation.ChangeLanguage.HelpText': `程序会重启。`,
  'Body.NotScanned.Lead': `尚未扫描。`,
  'Body.NotScanned.Why': `点击“重新扫描”，在 {InstallerFolder} 中查找没有任何程序仍然需要的安装程序文件。`,
  'Confirm.MoveSameDrive': `那个文件夹在同一个驱动器上，所以在您删除它之前空间不会回来。如果想立刻拿回空间，请改选另一个驱动器上的文件夹。`,
  'Error.ScanCorrelationFailed': `InstallerClean 未能把 Windows Installer 记录与 {InstallerFolder} 中的内容对应起来。记录所指向的内容几乎都不在那里，而那里的内容几乎都没有被任何记录标明，因此无法证明任何文件是不需要的。`,
  'Error.CandidateOutsideCache.Singular': `This file is not directly inside the Windows Installer folder, so it was left alone.`,
  'Completion.MoveCancelledSummary': `在您取消前，已将 {1} 个{2}中的 {0} 个移动到 {3}。`,
  'Completion.PermanentDeleteCancelledSummary': `在您取消前，已永久删除 {1} 个{2}中的 {0} 个。`,
  'Body.PendingReboot.Lead': `这些文件现在无法清理。`,
  'Cli.TooManyArguments': `错误：出现意外的多余参数“{0}”。如果目标文件夹的路径中含有空格，请给整个路径加上引号：/m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `该文件夹按用户保存；计划任务或 SYSTEM 运行需要 /m 路径。`,
  'Error.ScanRecordsUnreadable': `InstallerClean 未能读取到足够的 Windows Installer 记录，无法确定哪些内容仍然需要：已安装程序的清单返回时并不完整，而直接从注册表读取同样的记录也遇到了错误。一个文件可能仅仅因为指明它的那条记录属于读不到的记录之一，就显得像是孤立的，因此 InstallerClean 停了下来。`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer 始终没有发出已安装程序清单结束的信号：InstallerClean 读取了 {2} 个{3}，随后在 {0} 个条目后放弃（最后的错误代码为 {1}）。没有尽头的清单无法信任，因此 InstallerClean 停了下来。`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer 始终没有发出某个程序补丁清单结束的信号：InstallerClean 读取了 {2} 个{3}，随后在 {0} 个条目后放弃（最后的错误代码为 {1}）。没有尽头的清单无法信任，因此 InstallerClean 停了下来。`,
  'Completion.DonateAsk': `任何打赏都非常感谢`,
  'About.Link.Guide': `指南和常见问题`,
  'About.Link.ReportProblem': `报告问题`,
  'About.AutoUpdateCheck': `自动检查更新`,
  'Automation.About.Guide.HelpText': `在浏览器中打开 github 上的 readme。`,
  'Automation.About.ReportProblem.HelpText': `在浏览器中打开 github.com 上的问题追踪页面（Issues）。`,
  'Automation.AutoUpdateCheck.HelpText': `勾选后，InstallerClean 运行时会在 github 上检查是否有较新版本。`,
  'Tooltip.MoveSameDrive': `把不需要的文件移动到备份文件夹。它在同一个驱动器上，所以要等您删除那个文件夹后才会释放空间。`,
  'Confirm.DeletePermanently.Singular': `此文件将被永久删除。这么做是安全的，但如果您想要备份，请改用移动。`,
  'Confirm.DeletePermanently.Plural': `这些文件将被永久删除。这么做是安全的，但如果您想要备份，请改用移动。`,
  'Error.ScanCacheRootUnresolved': `InstallerClean 未能让 Windows 解析出 {InstallerFolder} 的真实路径，因此无法证明任何文件位于其中，也没有任何文件被列为可安全删除。这次扫描一无所获是因为那项检查失败，而不是因为文件夹是干净的。`,
  'Automation.Scroll.ProductDetails': `产品详情`,
  'Body.PendingReboot.Other': `Windows Installer 有未完成的操作，因此移动和删除已暂停，InstallerClean 不会去碰 {InstallerFolder}。等它解决后重新扫描，两者就会恢复。`,
  'Cli.TooManyArgumentsNoPath': `错误：出现意外的多余参数“{0}”。/s 和 /d 不接受其他参数，每次运行也只能使用一个开关。`,
  'Cli.MissingFromDisk.Singular': `Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但该程序的更新或卸载可能会失败。要把该文件放回去，您需要您当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要这个文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。`,
  'Cli.MissingFromDisk.Plural': `Windows 有 {0} 个不在 {InstallerFolder} 中的文件的记录：{1}。日常使用不会有问题，但这些程序的更新或卸载可能会失败。要把某个文件放回去，您需要该程序当前所用版本的安装程序。请向该程序的开发者获取，然后直接运行它，覆盖安装现有的程序。更新的版本不行：新版本必须先移除您现有的版本，而正是这一步需要该文件。先卸载同样行不通，原因相同。这应当会恢复该文件并保持您的设置不变，但 Microsoft 并不保证。`,
  'Cli.MoveNotEnoughSpace': `错误：{0} 上的空间不足。移动这些文件需要 {1}，而可用空间为 {2}。没有移动任何内容。`,
  'Cli.PendingRebootBlocked.Other': `错误：Windows Installer 有未完成的操作，因此 /m 和 /d 会被阻止，InstallerClean 不会去碰 {InstallerFolder}。等它解决后再试。`,
  'Cli.ScanSignal.Busy': `扫描开始时，Windows Installer 正忙，比如正在处理 Windows 更新，或者某个正在安装或卸载的程序。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。等 Windows Installer 忙完后，请重新运行该命令。`,
  'Cli.ScanSignal.Suspended': `扫描开始时，Windows Installer 先前的一次安装尚未完成，因此 InstallerClean 把在那次安装完成之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。等待重启的安装会在重启后继续进行。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。`,
  'Cli.ScanSignal.RenameInCache': `扫描开始时，Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此 InstallerClean 把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.RenameUnresolved': `扫描开始时，Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件。因此它把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.AccessRefused': `Windows 拒绝了 InstallerClean 检查扫描开始时 Windows Installer 是否正忙的权限。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean 无法读取它会检查的一项 Windows 设置，因此无法判断扫描开始时 Windows Installer 是否正忙，或是否有等待重启的工作。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙，因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙。Windows 报告了一个错误：{0}（错误 {1}）。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows，然后重新运行该命令。`,
  'Cli.ScanSignal.Other': `扫描开始时，Windows Installer 有未完成的操作，因此 InstallerClean 把在该操作完成之前无法核对的文件原样保留了下来。等它完成后，请重新运行该命令。`,
  'Cli.ScanSignal.ClockSetBack': `扫描期间这台计算机的时钟倒退或变慢了，因此 InstallerClean 把无法判断是否刚被添加或更改的文件原样保留了下来。请重新运行该命令。`,
  'Cli.FoundNoOrphans': `未识别出不需要的文件。`,
  'Cli.DestinationChangedMidBatch': `InstallerClean 已无法确认备份文件夹，因此停了下来。请检查 {0}，然后重新运行该命令。`,
  'Cli.Help.Summary': `移除没有任何已安装程序仍然需要的 .msi 和 .msp 缓存文件。`,
  'Cli.Help.Elevation': `需要管理员命令提示符，否则不会扫描。`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean 未能把 Windows Installer 记录与 {InstallerFolder} 中的内容对应起来。文件夹里有文件，但没有任何一条记录指向其中的任何内容，因此无法证明任何文件是不需要的。`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean 无法在这台电脑上扫描 {InstallerFolder}。Windows 报告该文件夹位于 {0}，而 InstallerClean 只扫描 Windows 在其自身路径上报告的 Installer 文件夹。`,
  'Completion.NothingOffered': `没有可以删除的文件`,
  'Completion.HeldBack.Singular': `已原样保留 {0} 个文件。扫描已将它列为可安全删除，但移动或删除前的最终检查无法确认这一点。`,
  'Completion.HeldBack.Plural': `已原样保留 {0} 个文件。扫描已将它们列为可安全删除，但移动或删除前的最终检查无法确认这一点。`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件，因此无法排除这些文件位于 {InstallerFolder} 的可能。移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Completion.MoveRestoreHint': `等您确信一切正常时，再删除那个文件夹。`,
  'Completion.MoveRestoreHintSameDrive': `等您确信一切正常时，再删除那个文件夹。在那之前空间不会真正释放。`,
  'Confirm.MoveDestination.Singular': `此文件将移动到：`,
  'Confirm.MoveDestination.Plural': `这些文件将移动到：`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `错误：Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件，因此无法排除这些文件位于 {InstallerFolder} 的可能。/m 和 /d 会被阻止。请重启 Windows，然后再试。`,
  'Cli.MoveRestoreHint': `请确认您的程序仍能照常更新和卸载，然后删除 {0}。`,
  'Error.ScanStoppedDetails': `这也会记录在 {0} 中。`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean 无法读取它在碰 {InstallerFolder} 之前会检查的一项 Windows 设置，因此无法判断 Windows Installer 是否正忙，或是否有等待重启的工作。移动和删除已暂停。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。如果该设置仍然无法读取，这台机器就不是 InstallerClean 能清理的。`,
  'Cli.InstallerLockAccessRefused': `错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它无法排除某个文件在中途变得需要。没有删除任何文件。`,
  'Cli.MoveCancelledRestoreHint': `撤销很简单。把它们从 {0} 移回 {InstallerFolder}，一切就会恢复原样。`,
  'Cli.MoveInstallerLockAccessRefused': `错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它无法排除某个文件在中途变得需要。没有移动任何文件。`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `错误：InstallerClean 无法读取它在碰 {InstallerFolder} 之前会检查的一项注册表值，因此无法判断 Windows Installer 是否正忙，或是否有等待重启的工作。/m 和 /d 会被阻止。请重启 Windows 后再试。如果仍然读不到，这台机器就不是 InstallerClean 能清理的。`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `错误：InstallerClean 无法检查 Windows Installer 是否正忙，因此无法排除有安装正在进行。/m 和 /d 会被阻止。请重启 Windows 后再试。如果检查仍然失败，这台机器就不是 InstallerClean 能清理的。`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `错误：InstallerClean 无法检查 Windows Installer 是否正忙，因为 Windows 报告了一个错误：{0}（错误 {1}），因此无法排除有安装正在进行。/m 和 /d 会被阻止。请重启 Windows 后再试。如果检查仍然失败，这台机器就不是 InstallerClean 能清理的。`,
  'Completion.MoveCancelledRestoreHint': `撤销很简单。把它们移回 {InstallerFolder}，一切就会恢复原样。`,
  'Error.MoveStoppedTitle': `移动已停止`,
  'Field.NoNamedProduct': `（无程序）`,
  'Summary.RegisteredWindow.Missing.Plural': `缺失 {0} 个`,
  'Summary.RegisteredWindow.Missing.Singular': `缺失 {0} 个`,
  'UpdateCheck.Failed.Unknown.NoLog': `检查因未知原因失败。无法写入崩溃日志。`,
  'Startup.AdminRightsNeededTitle': `需要管理员权限`,
  'Startup.AdminRightsNeededBody': `InstallerClean 需要管理员权限才能看到这台电脑上安装的每个程序，但它当前没有以管理员身份运行，所以不会扫描。没有做任何更改。\n\n请以管理员身份重新运行 InstallerClean。`,
  'Cli.AdminRightsNeeded': `InstallerClean 需要管理员权限才能看到这台电脑上安装的每个程序，但它当前没有以管理员身份运行，所以不会扫描。没有做任何更改。请从管理员命令提示符重新运行。`,
  'Error.ScanInstallerFolderNotFound': `Windows 报告这台电脑上不存在 {InstallerFolder}，因此 InstallerClean 已停止。`,
  'Error.ScanInstallerFolderListFailed': `InstallerClean 尝试列出 {InstallerFolder} 中的文件时，Windows 报告了错误，因此 InstallerClean 无法获得完整的文件列表，已停止。`,
  'Body.RescanNotFinished.Lead': `在下次扫描之前没有可显示的内容。`,
  'Body.RescanNotFinished.Why': `移动或删除之后运行的扫描没有完成，因此没有可显示的列表。点击“重新扫描”，再次扫描 {InstallerFolder}。`,
  'Body.RescanNotFinished.Recorded': `停止的原因已记录在 {0} 中。`,
  'Status.MatchingCount': `{1} 个中的 {0} 个`,
  'Status.WaitingForDrive': `正在等待驱动器 {0} 响应…`,
  'Status.WaitingForPath': `正在等待 {0} 响应…`,
  'Action.StopWaiting': `不再等待并继续(_W)`,
  'Automation.StopWaitingForDrive': `不再等待并继续，驱动器 {0}`,
  'Automation.StopWaitingForPath': `不再等待并继续，{0}`,
  'Status.StopWaitingLeavesAlone': `InstallerClean 没有它就无法核对的文件都将原样保留。`,
  'Automation.WaitingLineWithStopKey': `{0}按 Alt+{1} 可不再等待并继续。{2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean 已停止等待驱动器 {0}，因此把没有该驱动器就无法核对的文件原样保留了下来。待它恢复正常响应后，请点击“重新扫描”。`,
  'Summary.SourceGivenUp.Path': `InstallerClean 已停止等待 {0}，因此把没有该位置就无法核对的文件原样保留了下来。待它恢复正常响应后，请点击“重新扫描”。`,
  'Summary.SourcesGivenUp': `InstallerClean 已停止等待多个驱动器或共享（{0}），因此把没有它们就无法核对的文件原样保留了下来。待它们恢复正常响应后，请点击“重新扫描”。`,
  'Summary.ScanSignal.Busy': `扫描开始时，Windows Installer 正忙，比如正在处理 Windows 更新，或者某个正在安装或卸载的程序。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。等 Windows Installer 忙完后，请点击“重新扫描”。`,
  'Summary.ScanSignal.Suspended': `扫描开始时，Windows Installer 先前的一次安装尚未完成，因此 InstallerClean 把在那次安装完成之前无法核对的文件原样保留了下来。请重启 Windows。等待重启的安装会在重启后继续进行。下次启动 InstallerClean 时，它会再次进行检查。如果这条消息再次出现，请重新运行当时正在安装或卸载的那个程序的安装程序，Windows Installer 会询问您是否撤消它未完成的那次安装所作的更改。`,
  'Summary.ScanSignal.RenameInCache': `扫描开始时，Windows 有一项对 {InstallerFolder} 的更改在等待下次重启，因此 InstallerClean 把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.RenameUnresolved': `扫描开始时，Windows 有一项文件更改在等待下次重启，而 InstallerClean 无法得知它会影响哪些文件。因此它把在这项更改生效之前无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.AccessRefused': `Windows 拒绝了 InstallerClean 检查扫描开始时 Windows Installer 是否正忙的权限。因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean 无法读取它会检查的一项 Windows 设置，因此无法判断扫描开始时 Windows Installer 是否正忙，或是否有等待重启的工作。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙，因此 InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean 无法检查扫描开始时 Windows Installer 是否正忙。Windows 报告了一个错误：{0}（错误 {1}）。InstallerClean 把在 Windows Installer 忙碌期间无法核对的文件原样保留了下来。请重启 Windows。下次启动 InstallerClean 时，它会再次进行检查。`,
  'Summary.ScanSignal.Other': `扫描开始时，Windows Installer 有未完成的操作，因此 InstallerClean 把在该操作完成之前无法核对的文件原样保留了下来。等它完成后，请点击“重新扫描”。`,
  'Summary.ScanSignal.ClockSetBack': `扫描期间这台计算机的时钟倒退或变慢了，因此 InstallerClean 把无法判断是否刚被添加或更改的文件原样保留了下来。请点击“重新扫描”。`,
  'Display.DriveName': `驱动器 {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean 已停止等待驱动器 {0}，因此把没有该驱动器就无法核对的文件原样保留了下来。待它恢复正常响应后，请重新运行该命令。`,
  'Cli.SourceGivenUp.Path': `InstallerClean 已停止等待 {0}，因此把没有该位置就无法核对的文件原样保留了下来。待它恢复正常响应后，请重新运行该命令。`,
  'Cli.SourcesGivenUp': `InstallerClean 已停止等待多个驱动器或共享（{0}），因此把没有它们就无法核对的文件原样保留了下来。待它们恢复正常响应后，请重新运行该命令。`,
  'Action.CloseWithoutDonating': `不打赏，直接关闭(_C)`,
  'Tooltip.Donate': `我本该为 InstallerClean 收费，因为它花费了大量心血，但我希望它保持免费，好帮助尽可能多的人。您的捐赠让这一切变得值得，我非常感激。`,
  'Cli.DonateAsk': `InstallerClean 是免费的。如果它帮到了您，欢迎打赏，非常感谢：{0}`,
  'Completion.SendReport': `发送匿名报告(_A)`,
  'Completion.ReportPanel.Intro': `报告会把您的结果添加到 GitHub 上的[这张图表]中，图表显示人们用 InstallerClean 释放了多少空间。报告还包含以下技术细节，帮助我发现程序错误：`,
  'Completion.ReportPanel.Freed': `释放了多少空间，以及移动或删除了多少个文件`,
  'Completion.ReportPanel.Durations': `How long the scan took, and how long a Move or Delete took and whether it finished`,
  'Completion.ReportPanel.LeftAlone': `有多少个文件原样保留，以及原因`,
  'Completion.ReportPanel.Windows': `Which Windows you have and the language it's set to, and which version of InstallerClean you ran`,
  'Completion.ReportPanel.Errors': `所有出错情况的计数`,
  'Completion.ReportPanel.ReportId': `为这份报告生成的随机代码，这样即使报告发送多次也只计一次`,
  'Completion.ReportPanel.Closing': `除了这个代码，这些内容都是数字或标签。报告中没有任何内容会指明您、您的电脑、文件或程序，我也永远看不到您的 IP 地址。`,
  'Automation.ReportInfo': `报告包含哪些内容`,
  'Automation.Scroll.ReportContents': `报告包含哪些内容`,
  'Completion.ReportPanel.SeeReport': `查看发送的确切内容`,
  'Window.Report.Title': `匿名报告`,
  'Window.Report.Unreadable': `InstallerClean 无法读取该报告。`,
  'Automation.Scroll.Waiting': `正在等待驱动器或共享`,
  'Completion.RecentChange.Singular': `已原样保留 1 个文件（{2}），因为 Windows 显示它在扫描开始后发生了更改。如果当时有安装或更新正在进行，请等它完成后重新扫描。`,
  'Completion.RecentChange.Plural': `已原样保留 {0} 个{1}（{2}），因为 Windows 显示它们在扫描开始后发生了更改。如果当时有安装或更新正在进行，请等它完成后重新扫描。`,
  'UpdateNotice.Available': `InstallerClean {0} 版现已推出。当前版本为 {1}。`,
  'UpdateNotice.Download': `从 GitHub 下载`,
  'Automation.UpdateNotice.Download': `从 github 下载`,
  'UpdateNotice.Recommended': `强烈建议使用最新版本。`,
  'UpdateNotice.UpdateNow': `立即更新`,
  'UpdateNotice.Downloading': `正在下载 InstallerClean {0}…`,
  'UpdateNotice.DownloadFailed': `无法下载更新。`,
  'UpdateNotice.InstallFailed': `无法安装更新。`,
  'UpdateNotice.ContinueWithoutUpdating': `不更新，直接继续(_C)`,
  'Cli.UpdatePrompt': `立即更新？强烈建议使用最新版本。[{0}/{1}]`,
  'Cli.UpdateAnswerYes': `Y`,
  'Cli.UpdateAnswerNo': `N`,
  'Cli.UpdateListsOnlyAfterDelete': `新版本将扫描并列出找到的内容，不会删除任何文件。如需删除，请在之后再次运行 /d。`,
  'Cli.UpdateListsOnlyAfterMove': `新版本将扫描并列出找到的内容，不会移动任何文件。如需移动，请在之后再次运行 /m。`,
  'Cli.UpdateRunningInstead': `改为使用 InstallerClean {1} 运行 {0}。`,
  'Cli.UpdateDownloadLink': `{0}：{1}`,
  'Cli.Help.UpdateNote': `扫描前，它会检查是否有较新版本的 InstallerClean，除非运行它的&#10;账户已关闭“自动检查更新”。如果它的窗口显示在屏幕上，且输入和&#10;输出都没有被重定向，它会在更新前询问，一分钟内无人回答则直接&#10;更新。在其他情况下，例如设置为无论是否有人登录都运行的计划&#10;任务，它会直接更新而不询问。&#10;添加 /noupdate 可跳过检查。`,
  'UpdateNotice.Scoop': `此副本由 Scoop 安装。要更新，请关闭 InstallerClean 并运行：`,
  'UpdateNotice.ScoopGlobal': `此副本由 Scoop 为所有用户安装。要更新，请关闭 InstallerClean，以管理员身份打开终端并运行：`,
  'UpdateNotice.CommandCopied': `已复制`,
  'UpdateNotice.CopyFailed': `无法复制。请选中该命令并手动复制。`,
  'Automation.UpdateNotice.CopyCommand': `复制命令`,
  'Automation.UpdateNotice.ScoopCommand': `Scoop 更新命令`,
  'Cli.UpdateInUse': `InstallerClean 正在使用中，因此现在无法自行更新。`,
  'Error.FolderWillNotGiveFilesBack': `您可以在 {0} 中保存文件，但无法再次打开它们，因此 InstallerClean 不会将文件移动到那里。`,
  'UpdateNotice.NeedsNetFramework48': `此版本需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后打开 InstallerClean 进行更新。`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} 无法自动安装。`,
  'UpdateNotice.CopyCannotTell': `InstallerClean 无法判断自己是否由其安装程序安装，因此无法自行更新。`,
  'UpdateNotice.DownloadNetFramework48': `从 Microsoft 下载 .NET Framework 4.8`,
  'Automation.UpdateNotice.DownloadNetFramework48': `从 Microsoft 下载 .NET Framework 4.8`,
  'Cli.UpdateNeedsNetFramework48': `此版本需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次运行 InstallerClean 进行更新。`,
  'Cli.ReportPrompt': `发送本次运行的匿名报告？报告已保存在 {0}。输入 ? 可查看其内容。[{1}/{2}/?]`,
  'Cli.ReportChartAt': `地址为 {0} 的图表`,
  'Cli.ReportIntro': `报告会把您的结果添加到{0}中，图表显示人们用 InstallerClean 释放了多少空间。报告还包含以下技术细节，帮助我发现程序错误：`,
  'Cli.ReportInFull': `完整报告打印在下方。`,
  'Cli.ReportSent': `报告已发送。谢谢。`,
  'Cli.ReportNotSent': `报告未发送。`,
  'Cli.ReportCouldNotBeSent': `无法发送报告。报告保存在 {0}。`,
  'Cli.ReportWaiting': `正在发送较早一次运行留下的待发送报告。`,
  'Cli.UpdateRunningNewer': `使用 InstallerClean {1} 运行 {0}。运行结束后，它将取代此副本。`,
  'Cli.UpdateNotRun': `无法运行较新的版本。`,
  'UpdateNotice.CheckingDownload': `正在检查下载的文件…`,
  'Cli.MutexLostDelete': `在 {1} 个{2}中删除 {0} 个后已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 2（部分完成）。`,
  'Cli.MutexLostMove': `将 {1} 个{2}中的 {0} 个移动到 {3} 后已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 2（部分完成）。`,
  'Cli.CoverLostNoWorkDelete': `在删除任何文件之前已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 75（暂时性）。`,
  'Cli.CoverLostNoWorkMove': `在移动任何文件之前已停止：InstallerClean 已无法确定没有其他 InstallerClean 正在操作。请再次运行同一命令。退出代码 75（暂时性）。`,
  'Cli.UpdateNoAnswer': `一分钟内没有回答，因此 InstallerClean 会像无人可回答时一样，不询问直接更新。`,
  'Cli.ReportNoAnswer': `一分钟内没有回答。`,
  'Startup.PlantedConfigRefusal': `InstallerClean 无法启动，因为它旁边有一个名为 {0} 的文件，而 InstallerClean 本身并不附带这样的文件。请删除该文件，然后再次运行 InstallerClean。\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean 需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次打开 InstallerClean。`,
  'Cli.NeedsNetFramework48': `InstallerClean 需要 .NET Framework 4.8。请从 Microsoft 安装它，重启电脑，然后再次运行 InstallerClean。`,
  'Window.Notices.Title': `第三方声明`,
  'About.Link.Notices': `第三方声明`,
  'Automation.About.Notices.HelpText': `显示 InstallerClean 所含字体、图标和代码的许可证。`,
  'Cli.Help.Notices': `  installerclean-cli --notices  显示第三方声明`,
  'Startup.NeedsWindows10Version1607': `InstallerClean 需要 Windows 10 版本 1607 或更高版本，或 Windows 11。`,
  'Cli.ReportCancelledWhileSending': `发送报告时已取消。报告仍可能已送达。`,
  'UpdateNotice.Updated': `InstallerClean 已更新到 {0} 版。`,
  'UpdateNotice.WhatsNew': `更新内容`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `在浏览器中打开 github 上 InstallerClean 的所有发布版本，最新的在前。`,
  'About.Link.WhatsNew': `此版本的更新内容`,
  'Automation.About.WhatsNew.HelpText': `在浏览器中打开 github 上此版本的发布页面。`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer 仍在运行。在程序安装、更新或卸载后的几分钟内，以及只要还有安装程序的窗口开着，它都会如此。在它停止之前，InstallerClean 不会移动或删除任何内容。请关闭您打开的任何安装程序，等待几分钟，然后点击“重新扫描”。`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `错误：Windows Installer 仍在运行。在程序安装、更新或卸载后的几分钟内，以及只要还有安装程序的窗口开着，它都会如此。在它停止之前，/m 和 /d 会被阻止。请几分钟后再试。`,
  'Error.FileLeftInHand': `InstallerClean 为做最后一次检查而把这个文件移到一旁，但 Windows 不允许它把文件放回去。该文件位于 {0}。下次扫描时会再试一次。`,
  'Status.WaitingForInstaller': `正在等待 Windows Installer 完成…`,
  'Status.CheckingAgain': `正在再次检查剩余的文件…`,
  'Error.DeleteStoppedTitle': `删除已停止`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean 已停止，因为在它检查文件期间，Windows Installer 的记录一直在变化；在安装或更新程序时就会出现这种情况。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean 已停止，因为 Windows 不允许它监视 Windows Installer 存放记录的注册表项，所以它无法判断这些记录在它工作期间是否发生变化。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number.`,
  'Cli.WaitingForInstaller': `正在等待 Windows Installer 完成。完成后 InstallerClean 会自行继续。`,
  'Cli.CheckingAgain': `正在再次检查剩余的文件。`,
  'Cli.BatchEnded.WaitBoundReached': `错误：Windows Installer 持续忙碌了 30 分钟，因此 InstallerClean 已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。请稍后再次运行该命令以继续。`,
  'Cli.BatchEnded.RecordsKeptChanging': `错误：在 InstallerClean 检查文件期间，Windows Installer 的记录一直在变化，在安装或更新程序时就会出现这种情况，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。请在安装结束后再试。`,
  'Cli.BatchEnded.WatchUnavailable': `错误：Windows 不允许 InstallerClean 监视 Windows Installer 存放记录的注册表项，所以它无法判断这些记录在它工作期间是否发生变化，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything.`,
  'Cli.BatchEnded.AccessRefused': `错误：Windows 拒绝了 InstallerClean 检查 Windows Installer 是否正忙的权限，因此它已停止。它已经移动或删除的文件仍保持已移动或已删除的状态。其余文件未被触动。`,
  'Status.WaitingForUnfinishedInstall': `正在等待一次尚未完成的安装。如果并没有在安装任何内容，请取消并重启 Windows。`,
  'Cli.ScanPutBack': `This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0}`,
  'Cli.PutBackPutBack': `InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0}`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean 需要管理员权限才能把文件放回 {InstallerFolder}，但它当前没有以管理员身份运行，所以没有放回任何文件。没有做任何更改。请从管理员命令提示符重新运行。`,
  'Cli.PutBackTooManyArguments': `错误：意外的多余参数“{0}”。/putback 不接受其他参数。`,
  'Cli.PutBackStoppedPartWay': `InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans.`,
  'Summary.LeftInHand.Singular': `InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}\nBefore it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.\nYou can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans.`,
  'Summary.LeftInHand.Plural': `InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}\nBefore it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.\nYou can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans.`,
  'Cli.ScanLeftInHand.Singular': `This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans.`,
  'Cli.ScanLeftInHand.Plural': `This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans.`,
  'Cli.PutBackLeftInHand.Singular': `InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans.`,
  'Cli.PutBackLeftInHand.Plural': `InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans.`,
  'Cli.PutBackNoTurn': `本次运行没有放回任何文件：在本次运行停止等待时，另一次 InstallerClean 运行仍在把文件放回 {InstallerFolder}。`,
  'Status.WaitingForAPutBack': `正在等待 InstallerClean 完成放回先前一次移动或删除留下的文件…`,
  'Cli.WaitingForAPutBack': `正在等待另一次 InstallerClean 运行把文件放回 {InstallerFolder} 完毕…`,
  'Cli.ScanPutBackNoTurn': `另一次 InstallerClean 运行仍在把文件放回 {InstallerFolder}，因此本次扫描没有等它完成就继续进行了。`,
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
  'Summary.PutBackStoppedPartWay': `InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans.`,
  'Status.WaitingForInstallerService': `Waiting for Windows Installer to stop...`,
  'Status.InstallerService.StillRunning': `Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on.`,
  'Status.InstallerService.SetupWindow': `If a program's setup window is open, finish it or close it.`,
  'Status.InstallerService.OrCancel': `Or cancel, and try again later.`,
  'Status.WaitingSoFar': `Waiting so far: {0}`,
  'Cli.WaitingForInstallerService': `Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later.`,
  'Cli.WaitingForUnfinishedInstall': `Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows.`,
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
// Cli.EventLog* set bar Cli.EventLogUnavailable).
const isMachineCliKey = (k) =>
  k.startsWith('Cli.') && k.includes('EventLog') && k !== 'Cli.EventLogUnavailable';
let cliMachineRemoved = 0;
text = text.replace(/[^\S\n]*<data name="(Cli\.[^"]*)"[\s\S]*?<\/data>\n?/g,
  (m, name) => { if (isMachineCliKey(name)) { cliMachineRemoved++; return ''; } return m; });

// Replace each key's inner <value> from MAP.
const escRe = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const notApplied = [];
for (const [key, val] of Object.entries(MAP)) {
  const re = new RegExp('(<data name="' + escRe(key) + '"[^>]*>\\s*<value>)([\\s\\S]*?)(</value>)');
  let applied = false;
  text = text.replace(re, (m, p1, p2, p3) => { applied = true; return p1 + val + p3; });
  if (!applied) notApplied.push(key);
}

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
  '(expect', neutralRequired.length,
  '=', nonCliRequired, 'non-Cli +', neutralRequired.length - nonCliRequired, 'Cli)');
console.log('machine Cli <data> removed:', cliMachineRemoved, `(expect ${cliMachineExpected})`);
console.log('MAP entries:', Object.keys(MAP).length, '| CRLF:', crlf, '(expect 0)');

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
  output.size === neutralRequired.length && cliMachineRemoved === cliMachineExpected && crlf === 0;
const ok = structuralOk && !untranslated.length;
console.log(ok ? '\nGENERATION OK' : '\nGENERATION HAS ISSUES (see above)');
