#!/usr/bin/env node
// Vietnamese (vi) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs; only OUT and the MAP values differ. Works FROM THE
// ENGLISH SOURCE (Strings.resx): replaces each key's inner <value>, strips the
// machine-contract Cli.EventLog* keys, keeps the human Cli keys, and
// self-verifies against the neutral. Output is LF, UTF-8. See the template for
// the whole of how the body works.
//
// Vietnamese plural rule (DisplayHelpers.CategoryFor, case "vi"): PluralCategory
// .Other at every count, Vietnamese nouns carrying no number inflection. So
// there are NO .One/.Few/.Many override keys, and each Plural.* pair carries the
// same noun on both members.
//
// MAP escaping (template literals): \\ is one backslash (the paths), \n is a real
// newline (the multi-line values), {0}/{1} are .NET placeholders left verbatim,
// and &#10; is written literally where the neutral uses the XML entity.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.vi.resx`;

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

// Per-language keeps: empty for Vietnamese, which translates every translatable
// token (patch -> bản vá), so nothing beyond KEEP_ENGLISH stays English.
const ALSO_KEEP = [
  // The list separator Vietnamese uses is the one English uses. A punctuation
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
  // The size and elapsed unit suffixes. Vietnamese abbreviates them exactly as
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
];

// Satellite-only plural overrides: empty. Vietnamese takes PluralCategory.Other
// at every count, so the neutral's one/other pair covers every form the UI needs.
const OVERRIDES = {};

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Giới thiệu`,
  'Window.Registered.Title': `Tệp được để nguyên`,
  'Window.Orphaned.Title': `Tệp không cần thiết, có thể xóa an toàn`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `BẢN VÁ`,
  'Section.Registered.Details': `CHI TIẾT SẢN PHẨM`,
  'Section.Backup.Folder': `THƯ MỤC SAO LƯU`,
  'Section.SayThanks': `LỜI CẢM ƠN`,

  // Field labels (used in detail panels)
  'Field.Reason': `Lý do`,
  'Field.Author': `Tác giả`,
  'Field.Application': `Ứng dụng`,
  'Field.Title': `Tiêu đề`,
  'Field.Subject': `Chủ đề`,
  'Field.Keywords': `Từ khóa`,
  'Field.SigningCertificate': `Chứng chỉ ký`,
  'Field.FileSize': `Kích thước tệp`,
  'Field.Comment': `Chú thích`,
  'Field.ProductName': `Tên sản phẩm`,
  'Field.File': `Tệp`,
  'Field.Size': `Kích thước`,
  'Field.Patches': `Bản vá`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(không rõ)`,
  'Field.PatchesOnly': `(chỉ bản vá)`,
  'Field.Missing': `thiếu`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_Giới thiệu`,
  'Action.Copy': `Sao chép`,
  'Action.Cut': `Cắt`,
  'Action.Paste': `Dán`,
  'Action.SelectAll': `Chọn tất cả`,
  'Action.Browse': `_Duyệt...`,
  'Action.Cancel': `_Hủy`,
  'Action.CheckForUpdates': `_Kiểm tra cập nhật`,
  'Action.Close': `Đón_g`,
  'Action.DeletePermanently': `_Xóa vĩnh viễn`,
  'Action.Done': `_Xong`,
  'Action.Details': `Chi tiết`,
  'Action.LeaveATip': `Gửi tiền _tip`,
  'Action.Donate': `Gửi tiền _tip`,
  'Action.DonateSmall': `Gửi tiền tip`,
  'Action.LeaveStarOnGitHub': `Gắn _sao trên GitHub`,
  'Action.Licence': `Giấy phép Apache 2.0`,
  'Action.Move': `_Chuyển`,
  'Action.BackupFolderPlaceholder': `Đường dẫn thư mục nếu bạn chuyển thay vì xóa.`,
  'Action.Rescan': `_Quét lại`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Gửi tiền tip`,
  'Automation.Donate': `Gửi tiền tip`,
  'Automation.DonateSmall': `Gửi tiền tip`,
  'Automation.CancelOperation': `Hủy thao tác`,
  'Automation.CancelScan': `Hủy quét`,
  'Automation.CancelStartupScan': `Hủy quét khi khởi động`,
  'Automation.Close': `Đóng`,
  'Automation.CloseWindow': `Đóng cửa sổ`,
  'Automation.CloseResult': `Đóng kết quả và quay lại cửa sổ chính`,
  'Automation.LeaveStarOnGitHub.About': `Gắn sao trên github`,
  'Automation.Minimise': `Thu nhỏ`,
  'Automation.ConfirmDelete': `Xóa vĩnh viễn sẽ bỏ đi các tệp không cần thiết. Hủy sẽ đóng lại mà không xóa gì.`,
  'Automation.ConfirmMove': `Chuyển sẽ đặt các tệp không cần thiết vào thư mục đích đã chọn. Hủy sẽ để chúng nguyên chỗ cũ.`,
  'Automation.SayThanks': `Lời cảm ơn`,
  'Automation.CheckForUpdates': `Kiểm tra cập nhật`,
  'Automation.CheckForUpdates.HelpText': `Kiểm tra trang phát hành của github xem có phiên bản mới hơn không.`,
  'Automation.Licence.HelpText': `Mở tệp giấy phép trên github.com trong trình duyệt của bạn.`,
  'Automation.Section.BackupFolder': `Thư mục sao lưu`,
  'Automation.Section.Patches': `Bản vá`,
  'Automation.Section.ProductDetails': `Chi tiết sản phẩm`,
  'Automation.BackupFolder': `Thư mục sao lưu`,
  'Automation.OperationProgress': `Tiến trình thao tác`,
  'Automation.RescanInstaller': `Quét lại {InstallerFolder}`,
  'Automation.ScanningProgress': `Tiến trình quét`,
  'Automation.StartupScanProgress': `Tiến trình quét khi khởi động`,
  'Automation.ViewOrphanedFiles': `Chi tiết, tệp không cần thiết`,
  'Automation.ViewOrphanedFiles.HelpText': `Có thể dọn dẹp.`,
  'Automation.ViewRegisteredFiles': `Chi tiết, tệp được để nguyên`,
  'Automation.ViewRegisteredFiles.HelpText': `Danh sách chỉ đọc.`,
  'Automation.SortStatus.Ascending': `Đã sắp xếp theo {0}, tăng dần`,
  'Automation.SortStatus.Descending': `Đã sắp xếp theo {0}, giảm dần`,
  'Automation.Scroll.ScanResults': `Kết quả quét`,
  'Automation.Scroll.ResultDetails': `Chi tiết kết quả`,
  'Automation.Scroll.FileDetails': `Chi tiết tệp`,
  'Automation.Scroll.DialogBody': `Nội dung hộp thoại`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `Các tệp không thể xử lý`,
  'Automation.RegisteredMissingSeeAlso': `Giải thích thư mục này, và cách khôi phục một tệp, trong README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Mọi khoản tip đều rất được trân trọng`,
  'Tooltip.CancellingPending': `Đã yêu cầu hủy. InstallerClean đang chờ bước hiện tại tới điểm dừng. Việc này có thể mất vài giây khi I/O nặng hoặc khi đang gọi cơ sở dữ liệu MSI.`,
  'Tooltip.Close': `Đóng`,
  'Tooltip.LeaveStarOnGitHub.About': `Một ngôi sao giúp người khác tìm thấy InstallerClean`,
  'Tooltip.Minimise': `Thu nhỏ`,
  'Tooltip.Move': `Chuyển các tệp không cần thiết vào thư mục sao lưu`,
  'Tooltip.MoveNeedsDestination': `Chuyển các tệp không cần thiết vào một thư mục sao lưu. Bạn sẽ chọn thư mục ngay sau đây.`,
  'Tooltip.Delete': `Xóa vĩnh viễn các tệp không cần thiết. Hãy dùng Chuyển nếu bạn muốn có cơ hội tự mình yên tâm rằng mọi thứ đều ổn.`,
  'Tooltip.SigningCertificate': `Tên chủ thể từ chứng chỉ Authenticode được nhúng. Chưa xác minh chuỗi.`,

  // Body copy
  'Body.MainExplanation.Lead': `Mọi tệp không cần thiết bên dưới đều có thể xóa an toàn.`,
  'Body.MainExplanation.Why': `Chúng nằm trong {InstallerFolder}. InstallerClean hỏi Windows về từng chương trình đã cài: một tệp được liệt kê là có thể xóa an toàn khi không chương trình nào nhận nó ({0}), hoặc khi một bản vá mới hơn đã thay thế nó và không chương trình nào có thể quay lại dùng nó ({1}).`,
  'Body.MainExplanation.Action': `Hãy chuyển chúng vào một thư mục sao lưu do bạn chọn, rồi xóa thư mục đó khi bạn đã yên tâm rằng các chương trình của mình vẫn cập nhật và gỡ cài đặt bình thường. Đưa chúng trở lại {InstallerFolder} sẽ khôi phục mọi thứ. Hoặc xóa vĩnh viễn ngay bây giờ.`,
  'Body.PendingReboot.MsiExecuteMutex': `Có thứ gì đó đang dùng Windows Installer ngay lúc này, chẳng hạn Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ. Chuyển và Xóa tạm dừng trong lúc đó, nên InstallerClean sẽ không đụng vào {InstallerFolder} cho đến khi việc đó xong. Sau đó, hãy nhấn Quét lại và hai nút sẽ trở lại.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu Windows vẫn từ chối thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean không kiểm tra được Windows Installer có đang bận không, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean không kiểm tra được Windows Installer có đang bận không, vì Windows báo lỗi: {0} (lỗi {1}). Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Body.PendingReboot.InstallerInProgress': `Một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại, và InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Body.NoFileSelected': `Chọn một tệp để xem chi tiết.`,
  'Body.NoProductSelected': `Chọn một sản phẩm để xem chi tiết.`,
  'Body.NoMetadata': `Không có siêu dữ liệu.`,
  'Body.RegisteredMissingFromDisk': `Thiếu tệp cài đặt này. Hiện tại nó không gây rắc rối gì, và sẽ không gây rắc rối cho tới ngày bạn thử cập nhật hoặc gỡ cài đặt chương trình mà nó thuộc về. Khi đó bước này có thể thất bại, vì Windows tìm tệp này mà không thấy.\n\nĐể đưa nó trở lại, bạn cần bộ cài của đúng phiên bản bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp này. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. README có các bước sẽ làm được. Các bước đó sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [giải thích thư mục này], và cách khôi phục một tệp, bằng chính lời của Microsoft.`,
  'Body.NoPatches': `(không có)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Bị bỏ lại`,
  'Reason.Superseded': `Bị thay thế`,
  'Reason.Obsoleted': `Đã lỗi thời`,

  // Status / progress text
  'Status.Scanning': `Đang quét...`,
  'Status.Cancelling': `Đang hủy...`,
  'Status.StartingScan': `Đang bắt đầu quét...`,
  'Status.QueryingApi': `Đang hỏi Windows về phần mềm đã cài...`,
  'Status.ScanningCache': `Đang quét thư mục bộ nhớ đệm trình cài đặt...`,
  'Status.CheckingRegistry': `Đang kiểm tra sổ đăng ký để tìm các gói bổ sung...`,
  'Status.RegisteredPackagesFound': `Đang đối chiếu các tệp với các chương trình đã cài...`,
  'Status.CheckingRemaining': `Đang kiểm tra các tệp còn lại...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Quét xong ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Đã tìm thấy {0} {1} bạn có thể xóa an toàn.`,
  'Status.PreparingDestination': `Đang chuẩn bị thư mục đích...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Đang chuyển các tệp không cần thiết...`,
  'Status.Deleting': `Đang xóa các tệp không cần thiết...`,
  'Status.MoveCancelled.Partial': `Đã hủy chuyển. Đã xử lý {0}/{1} {2}.`,
  'Status.DeleteCancelled.Partial': `Đã hủy xóa. Đã xử lý {0}/{1} {2}.`,
  'Status.MoveFailed': `{0}. Chi tiết trong {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Không thể ghi nhật ký sự cố.`,
  'Status.DeleteFailed': `{0}. Chi tiết trong {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Không thể ghi nhật ký sự cố.`,
  'Status.ScanAccessDenied': `Truy cập bị từ chối. Windows đã từ chối lần quét.`,
  'Status.ScanStopped': `Đã dừng quét.`,
  'Status.ScanCancelled': `Đã hủy quét.`,
  'Status.Ready': `Sẵn sàng`,
  'Status.ScanFailedDetails': `Quét thất bại ({0}). Chi tiết trong {1}.`,
  'Status.ScanFailedDetails.NoLog': `Quét thất bại ({0}). Không thể ghi nhật ký sự cố.`,

  // Completion screen
  'Completion.AllClean': `Đã sạch`,
  'Completion.NothingToCleanUp': `Không còn gì để dọn trong {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `Đã quét {0} {1} trong {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `Đã giải phóng {0}`,
  'Completion.Moved': `Đã chuyển {0}`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Không có tệp nào được chuyển`,
  'Completion.NothingDeleted': `Không có tệp nào bị xóa`,
  'Completion.FailedCount.Singular': `Không thể chuyển {0} tệp.`,
  'Completion.FailedCount.Plural': `Không thể chuyển {0} tệp.`,
  'Completion.FailedCountDelete.Singular': `Không thể xóa {0} tệp.`,
  'Completion.FailedCountDelete.Plural': `Không thể xóa {0} tệp.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `Đã chuyển {0} {1} tới: {2}`,
  'Completion.MoveSummary.Plural': `Đã chuyển {0} {1} tới: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `Đã xóa vĩnh viễn {0} {1}`,
  'Completion.PermanentDeleteSummary.Plural': `Đã xóa vĩnh viễn {0} {1}`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} tệp được để nguyên`,
  'Summary.RegisteredStillUsed.Plural': `{0} tệp được để nguyên`,
  'Summary.OrphanedToCleanUp.Singular': `{0} tệp không cần thiết để dọn`,
  'Summary.OrphanedToCleanUp.Plural': `{0} tệp không cần thiết để dọn`,
  'Summary.MissingFromDisk.Singular': `Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt chương trình đó có thể thất bại. Hãy mở Chi tiết để biết cần làm gì.`,
  'Summary.MissingFromDisk.Plural': `Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt các chương trình đó có thể thất bại. Hãy mở Chi tiết để biết cần làm gì.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} chương trình khác`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} chương trình khác`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} tệp không có chương trình nào được nêu tên trong bản ghi`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} tệp không có chương trình nào được nêu tên trong bản ghi`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0}/{1} {2}`,

  // Orphaned-window footer: unneeded files split into the three removable causes
  // (true orphans, superseded patches, obsoleted patches). 0 = orphaned count,
  // 1 = superseded count, 2 = obsoleted count, 3 = size display. No trailing
  // noun, so it agrees at any count.
  'Summary.OrphanedWindow': `{0} {1} không cần thiết ({2})`,

  // Registered-window footer, split singular/plural so the noun and verb agree at
  // one file ("file ... is" vs "files ... are"). 0 = count, 1 = size display.
  'Summary.RegisteredWindow.Singular': `{0} tệp được để nguyên ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} tệp được để nguyên ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Chuyển {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Xóa {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Truy cập bị từ chối`,
  'Error.AdminRequiredBody': `Windows đã từ chối quyền truy cập của InstallerClean, nên nó đã dừng lại. Không có gì bị xóa.\n\nInstallerClean vốn đã chạy với quyền quản trị viên, nên khởi động lại theo cách đó cũng không giúp được gì. Windows không nói gì thêm về thứ đã từ chối quyền truy cập, nên không có gì cụ thể để thử.`,
  'Error.StoppedTitle': `InstallerClean đã dừng`,
  'Error.ScanFailedTitle': `Quét thất bại`,
  'Error.NothingRemoved': `Không có gì bị xóa.`,
  'Error.NothingOfferedNothingRemoved': `Không có tệp nào được liệt kê là có thể xóa an toàn và không có gì bị bỏ đi.`,
  'Error.InstallerDbEmpty': `Không đọc được một số bản ghi của Windows Installer trên máy tính này, nên InstallerClean không thể biết tệp nào trong {InstallerFolder} vẫn còn cần, và đã dừng.`,
  'Error.MsiAccessDenied': `Windows Installer không cho phép InstallerClean liệt kê những gì đã được cài. InstallerClean vốn đã chạy với quyền quản trị viên, nên chạy lại với quyền quản trị viên cũng không thay đổi được gì. Không có danh sách đó thì không có cách nào an toàn để biết tệp nào trong bộ nhớ đệm vẫn còn cần, nên InstallerClean đã dừng.`,
  'Error.MsiNonSuccess': `Windows Installer không thể đưa cho InstallerClean một danh sách chương trình đã cài đọc được: nó đã đọc {1} {2}, rồi một mục trả về không đọc được (mã lỗi {0}). Thay vì làm việc với một danh sách chỉ đọc được một phần, InstallerClean đã dừng.`,
  'Error.InvalidDestinationTitle': `Đích không hợp lệ`,
  'Error.DestinationWriteFailedTitle': `Không thể dùng thư mục sao lưu đó`,
  'Error.MoveFailedTitle': `Chuyển thất bại`,
  'Error.DeleteFailedTitle': `Xóa thất bại`,
  'Error.SettingNotSavedTitle': `Không lưu được cài đặt`,
  'Error.SettingNotSavedBody': `Không thể lưu thay đổi. Lần chạy tiếp theo, InstallerClean sẽ quay lại cài đặt trước đó.`,
  'Error.LanguageNotChangedBody': `Ngôn ngữ chưa được thay đổi vì InstallerClean không lưu được cài đặt.`,
  'Error.DestinationInsideInstaller': `Đích không thể nằm bên trong thư mục Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `Đích {0} phân giải vào bên trong một thư mục hệ thống của Windows. Hãy chọn một đường dẫn ngoài %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% và %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Không đủ dung lượng`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `Không còn đủ chỗ tại {0}\n\nCần: {1}\nCòn trống: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `Bạn không có quyền ghi vào {0}.\nHãy thử một thư mục trong hồ sơ người dùng của bạn hoặc trên một ổ đĩa bạn sở hữu.`,
  'Error.PathTooLong': `Đường dẫn {0} quá dài đối với Windows. Hãy chọn một đường dẫn ngắn hơn.`,
  'Error.DestinationMissing': `Thư mục {0} không tồn tại và không thể tạo được. Hãy kiểm tra ký tự ổ đĩa hoặc đường dẫn mạng.`,
  'Error.IOWriteDestination': `Windows không thể ghi vào {0}.\nChi tiết trong {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows không thể ghi vào {0}. Không thể ghi nhật ký sự cố.`,
  'Error.WriteDestination': `Không thể ghi vào {0}.\nChi tiết trong {1}.`,
  'Error.WriteDestination.NoLog': `Không thể ghi vào {0}. Không thể ghi nhật ký sự cố.`,
  'Error.MissingSourceFile': `Tệp không còn tồn tại.`,
  'Error.SourceIsReparsePoint.Singular': `Tệp này được lưu theo một cách đặc biệt mà InstallerClean không đụng tới, nên được để nguyên.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows từ chối cho InstallerClean truy cập, nên tệp này được giữ nguyên tại chỗ.`,
  'Error.AccessDenied.Plural': `Windows từ chối cho InstallerClean truy cập, nên các tệp này được giữ nguyên tại chỗ.`,
  'Error.FileInUse.Singular': `Một chương trình khác đang dùng tệp này, nên nó được giữ nguyên tại chỗ. Hãy thử lại sau.`,
  'Error.FileInUse.Plural': `Một chương trình khác đang dùng các tệp này, nên chúng được giữ nguyên tại chỗ. Hãy thử lại sau.`,
  'Error.IOFailure.Singular': `Đọc hoặc ghi tệp này không thành công, nên nó được giữ nguyên tại chỗ.`,
  'Error.IOFailure.Plural': `Đọc hoặc ghi các tệp này không thành công, nên chúng được giữ nguyên tại chỗ.`,
  'Error.UnknownError.Singular': `Đã có trục trặc bất ngờ với tệp này, nên nó được giữ nguyên tại chỗ.`,
  'Error.UnknownError.Plural': `Đã có trục trặc bất ngờ với các tệp này, nên chúng được giữ nguyên tại chỗ.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Từ chối chuyển tệp vào thư mục Windows Installer (đích: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Thư mục sao lưu phải là một đường dẫn đầy đủ tới một thư mục, bắt đầu bằng ký tự ổ đĩa hoặc một chia sẻ mạng (ví dụ D:\\Backup, hoặc \\\\server\\backup). InstallerClean không dùng được cái này: {0}`,
  'BrowserLaunch.FailedTitle': `Không thể mở trình duyệt của bạn`,
  'UpdateCheck.Title': `Kiểm tra cập nhật`,
  'UpdateCheck.Status.Checking': `Đang kiểm tra...`,
  'UpdateCheck.Status.UpToDate': `Đã cập nhật.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Không thể kết nối tới GitHub. Hãy kiểm tra kết nối internet và thử lại.`,
  'UpdateCheck.Failed.ServerError': `Lần kiểm tra cập nhật đã nhận về một lỗi thay vì trang phát hành của GitHub. Hãy thử lại sau, hoặc mở [trang phát hành] trong trình duyệt của bạn.`,
  'UpdateCheck.Failed.ResponseParseError': `Lần kiểm tra cập nhật không xác định được phiên bản nào là mới nhất từ phản hồi của GitHub. Hãy thử lại sau, hoặc mở [trang phát hành] trong trình duyệt của bạn.`,
  'UpdateCheck.Failed.Timeout': `Quá thời gian kiểm tra. Kết nối của bạn tới GitHub có thể chậm; hãy thử lại.`,
  'UpdateCheck.Failed.Unknown': `Việc kiểm tra thất bại vì một lý do không xác định. Chi tiết nằm trong {0} nếu bạn cần báo cáo.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Liên kết đã nằm trong bảng nhớ tạm, nên bạn có thể tự dán:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean cũng không sao chép được liên kết vào bảng nhớ tạm, đây là liên kết:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean không còn xác nhận được thư mục sao lưu, nên đã dừng lại. Hãy kiểm tra {0}, rồi Quét lại và thử lần nữa.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Không thể ghi vào {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `Đã có một tệp tên '{0}' trong thư mục sao lưu.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Đang chạy rồi.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Đã xảy ra lỗi không mong muốn và InstallerClean cần đóng lại.\n\n{0}\n\nChi tiết đã được ghi vào:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Đã xảy ra lỗi không mong muốn và InstallerClean cần đóng lại.\n\n{0}\n\nKhông thể ghi nhật ký sự cố.`,
  'Startup.ErrorTitle': `Lỗi khởi động`,
  'Startup.FailedToStart': `Khởi động thất bại ({0}). Chi tiết đã được ghi vào:\n{1}`,
  'Startup.FailedToStart.NoLog': `Khởi động thất bại ({0}). Không thể ghi nhật ký sự cố.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Chọn thư mục đích cho các tệp đã chuyển`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Phiên bản {0}`,
  'Plural.File.Singular': `tệp`,
  'Plural.File.Plural': `tệp`,
  'Plural.Error.Singular': `lỗi`,
  'Plural.Error.Plural': `lỗi`,
  'Plural.Package.Singular': `gói`,
  'Plural.Package.Plural': `gói`,
  'Plural.Product.Singular': `sản phẩm`,
  'Plural.Product.Plural': `sản phẩm`,
  'Plural.Patch.Singular': `bản vá`,
  'Plural.Patch.Plural': `bản vá`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` và `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `chưa đến một giây`,
  'Display.ElapsedLong.Seconds': `{0:F1} giây`,
  'CrashLog.PrivacyHeader': `# crash.log ghi lại các ngoại lệ chưa xử lý của InstallerClean.\n# Khi chạy với quyền nâng cao, thông báo ngoại lệ của framework có thể\n# chứa đường dẫn tệp trong phiên đang chạy (kể cả hồ sơ của người dùng\n# khác do các truy vấn Windows Installer liệt kê). Thông báo lỗi mạng\n# từ việc kiểm tra cập nhật hoặc gửi nhật ký kết quả có thể chứa URL\n# đích và địa chỉ IP hoặc proxy đã phân giải. Các mục về bản ghi\n# Windows Installer không đọc được có thể chứa SID tài khoản Windows\n# (S-1-5-21-...) và mã sản phẩm của phần mềm đã cài.\n# Hãy xóa cả ba loại thông tin này trước khi đính kèm tệp này vào một\n# báo cáo lỗi công khai.\n`,
  'Tooltip.ChangeLanguage': `Thay đổi ngôn ngữ. Chương trình sẽ khởi động lại.`,
  'Automation.ChangeLanguage': `Thay đổi ngôn ngữ`,
  'Automation.ChangeLanguage.HelpText': `Chương trình sẽ khởi động lại.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys.
  'Cli.UnknownArgument': `Lỗi: đối số không rõ '{0}'`,
  'Cli.Cancelling': `Đang hủy...`,
  'Cli.Cancelled': `Đã hủy.`,
  'Cli.GenericError': `Lỗi: sự cố không mong đợi ({0}). Chi tiết đã ghi vào {1}.`,
  'Cli.GenericError.NoLog': `Lỗi: sự cố không mong đợi ({0}). Không ghi được nhật ký sự cố.`,
  'Cli.ScanningInstaller': `Đang quét {InstallerFolder}...`,
  'Cli.FoundOrphans': `Đã tìm thấy {0} {1} không cần thiết để dọn ({2}).`,
  'Cli.DeletingFiles': `Đang xóa {0} {1} không cần thiết...`,
  'Cli.DeletedFiles': `Đã xóa vĩnh viễn {0} {1} không cần thiết.`,
  'Cli.NoMoveDestination': `Lỗi: chưa chỉ định đích để chuyển. Dùng /m ĐƯỜNG_DẪN. (Mặc định đặt trong GUI là theo từng người dùng và không áp dụng cho các lần chạy theo lịch hoặc bằng tài khoản dịch vụ.)`,
  'Cli.MoveDestinationInsideInstaller': `Lỗi: đích không thể nằm bên trong thư mục Windows Installer.`,
  'Cli.MoveDestinationRelative': `Lỗi: đích phải là một đường dẫn đầy đủ. Nhận được: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Lỗi: đích {0} phân giải vào bên trong một thư mục hệ thống của Windows. Hãy chọn một đường dẫn ngoài %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% và %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Lỗi: có thứ gì đó đang dùng Windows Installer ngay lúc này, chẳng hạn Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ. /m và /d bị chặn trong lúc đó. Hãy thử lại khi việc đó xong.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Lỗi: một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất. /m và /d bị chặn, nên InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows rồi chạy lại lệnh. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Lỗi: Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới ({0}). /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại.`,
  'Cli.MovingFiles': `Đang chuyển {0} {1} không cần thiết tới {2}...`,
  'Cli.MovedFiles': `Đã chuyển {0} {1} không cần thiết.`,
  'Cli.MutexBlocked': `Một tiến trình InstallerClean khác đang giữ khóa một-thực-thể (cửa sổ ứng dụng, một lần chạy dòng lệnh khác, hoặc trình gỡ cài đặt của nó). Mã thoát 75 (tạm thời); có thể thử lại sau một cách an toàn.`,
  'Cli.EventLogUnavailable': `Lưu ý: ghi vào Nhật ký sự kiện thất bại. Hãy kiểm tra quyền của nhật ký Ứng dụng hoặc Chính sách nhóm.`,
  'Cli.Help.Header': `InstallerClean - dọn dẹp {InstallerFolder}`,
  'Cli.Help.Usage': `Cách dùng:`,
  'Cli.Help.Help': `  installerclean-cli --help        Hiển thị trợ giúp (cũng nhận /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version     In ra phiên bản (cũng nhận -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s            Chỉ quét - liệt kê tệp không cần`,
  'Cli.Help.Delete': `  installerclean-cli /d            Xóa vĩnh viễn tệp không cần thiết`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m            Chuyển tới thư mục sao lưu`,
  'Cli.Help.MovePath': `  installerclean-cli /m ĐƯỜNG_DẪN  Chuyển tới đường dẫn được chỉ định`,
  'Cli.Help.NoteLine1': `installerclean-cli giữ dấu nhắc cho tới khi xong, để một tập lệnh hoặc&#10;một tác vụ theo lịch có thể chờ nó.`,
  'Cli.Help.ExitCodesHeader': `Mã thoát:`,
  'Cli.Help.ExitCodeOk': `  0   thành công: đã làm đúng việc được yêu cầu`,
  'Cli.Help.ExitCodeError': `  1   không xử lý gì: lần chạy đã thất bại hoặc bị từ chối`,
  'Cli.Help.ExitCodePartial': `  2   một phần: xử lý được một phần (một lỗi hoặc một Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  tạm thời: một điều kiện tạm thời đã chặn lần chạy (xem thông báo)`,
  'Cli.Help.ExitCodeCancelled': `  130 đã hủy (Ctrl+C)`,
  'Body.NotScanned.Lead': `Chưa quét gì cả.`,
  'Body.NotScanned.Why': `Nhấn Quét lại để tìm trong {InstallerFolder} những tệp cài đặt mà không chương trình nào còn cần.`,
  'Confirm.MoveSameDrive': `Thư mục đó nằm trên cùng một ổ đĩa, nên dung lượng chưa trở lại cho tới khi bạn xóa nó. Hãy chọn một thư mục trên ổ đĩa khác nếu bạn muốn có dung lượng ngay.`,
  'Error.ScanCorrelationFailed': `InstallerClean không khớp được các bản ghi Windows Installer với nội dung trong {InstallerFolder}. Gần như không có thứ gì các bản ghi trỏ tới thực sự nằm ở đó, và gần như không có thứ gì ở đó được bản ghi nào nêu tên, nên không tệp nào có thể được chứng tỏ là không cần thiết.`,
  'Error.CandidateOutsideCache.Singular': `Tệp này không nằm trực tiếp trong thư mục Windows Installer, nên được để nguyên.`,
  'Completion.MoveCancelledSummary': `Đã chuyển {0}/{1} {2} tới {3} trước khi bạn hủy.`,
  'Completion.PermanentDeleteCancelledSummary': `Đã xóa vĩnh viễn {0}/{1} {2} trước khi bạn hủy.`,
  'Body.PendingReboot.Lead': `Hiện chưa thể dọn những tệp này.`,
  'Cli.TooManyArguments': `Lỗi: có thêm đối số không mong đợi '{0}'. Nếu thư mục đích của bạn có dấu cách, hãy đặt cả đường dẫn trong dấu ngoặc kép: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Thư mục theo người dùng; tác vụ theo lịch hoặc SYSTEM: /m ĐƯỜNG_DẪN.`,
  'Error.ScanRecordsUnreadable': `InstallerClean không đọc được đủ các bản ghi Windows Installer để chắc chắn thứ gì vẫn còn cần: danh sách chương trình đã cài trả về thiếu, và việc đọc chính các bản ghi đó trực tiếp từ sổ đăng ký cũng gặp lỗi. Một tệp có thể trông như bị bỏ lại chỉ vì bản ghi nêu tên nó nằm trong số những bản ghi không đọc được, nên InstallerClean đã dừng.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer chưa bao giờ báo hiệu kết thúc danh sách chương trình đã cài: InstallerClean đã đọc {2} {3}, rồi bỏ cuộc sau {0} mục (mã lỗi cuối {1}). Không thể tin một danh sách không có điểm dừng, nên InstallerClean đã dừng.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer chưa bao giờ báo hiệu kết thúc danh sách bản vá của một chương trình: InstallerClean đã đọc {2} {3}, rồi bỏ cuộc sau {0} mục (mã lỗi cuối {1}). Không thể tin một danh sách không có điểm dừng, nên InstallerClean đã dừng.`,
  'Completion.DonateAsk': `Mọi khoản tip đều rất được trân trọng`,
  'About.Link.Guide': `Hướng dẫn và câu hỏi thường gặp`,
  'About.Link.ReportProblem': `Báo cáo vấn đề`,
  'About.AutoUpdateCheck': `Tự động kiểm tra cập nhật`,
  'Automation.About.Guide.HelpText': `Mở readme trên github trong trình duyệt của bạn.`,
  'Automation.About.ReportProblem.HelpText': `Mở trình theo dõi vấn đề (Issues) trên github.com trong trình duyệt của bạn.`,
  'Automation.AutoUpdateCheck.HelpText': `Nếu được đánh dấu, InstallerClean sẽ kiểm tra github xem có phiên bản mới hơn không khi bạn chạy nó.`,
  'Tooltip.MoveSameDrive': `Chuyển các tệp không cần thiết vào thư mục sao lưu. Thư mục đó nằm trên cùng ổ đĩa, nên dung lượng chỉ được giải phóng sau khi bạn xóa thư mục đó.`,
  'Confirm.DeletePermanently.Singular': `Tệp này sẽ bị xóa vĩnh viễn. Việc này an toàn, nhưng nếu bạn muốn có bản sao lưu thì hãy dùng Chuyển.`,
  'Confirm.DeletePermanently.Plural': `Các tệp này sẽ bị xóa vĩnh viễn. Việc này an toàn, nhưng nếu bạn muốn có bản sao lưu thì hãy dùng Chuyển.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean không khiến được Windows phân giải đường dẫn thật của {InstallerFolder}, nên không tệp nào có thể được chứng tỏ là nằm bên trong và không tệp nào được liệt kê là có thể xóa an toàn. Lần quét này không tìm thấy gì vì phép kiểm tra ấy thất bại, chứ không phải vì thư mục đã sạch.`,
  'Automation.Scroll.ProductDetails': `Chi tiết sản phẩm`,
  'Body.PendingReboot.Other': `Windows Installer có việc chưa xong, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Khi việc đó đã xong xuôi, hãy nhấn Quét lại và hai nút sẽ trở lại.`,
  'Cli.TooManyArgumentsNoPath': `Lỗi: đối số thừa không mong đợi '{0}'. /s và /d không nhận thêm đối số nào, và mỗi lần chạy chỉ dùng được một cờ.`,
  'Cli.MissingFromDisk.Singular': `Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt chương trình đó có thể thất bại. Để đưa tệp trở lại, bạn cần bộ cài của đúng phiên bản bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp này. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. Với bộ cài .msi, hãy chạy msiexec /fv "&lt;đường dẫn tới bộ cài&gt;" với quyền quản trị; với tệp .exe, hãy chạy nó và chọn Repair (Sửa chữa) nếu có. Việc này sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó.`,
  'Cli.MissingFromDisk.Plural': `Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt các chương trình đó có thể thất bại. Để đưa một tệp trở lại, bạn cần bộ cài của đúng phiên bản chương trình đó mà bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp đó. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. Với bộ cài .msi, hãy chạy msiexec /fv "&lt;đường dẫn tới bộ cài&gt;" với quyền quản trị; với tệp .exe, hãy chạy nó và chọn Repair (Sửa chữa) nếu có. Việc này sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó.`,
  'Cli.MoveNotEnoughSpace': `Lỗi: không đủ dung lượng tại {0}. Chuyển các tệp này cần {1} mà chỉ còn trống {2}. Không có gì được chuyển.`,
  'Cli.PendingRebootBlocked.Other': `Lỗi: Windows Installer có việc chưa xong, nên /m và /d bị chặn và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy thử lại khi việc đó đã xong xuôi.`,
  'Cli.ScanSignal.Busy': `Khi bắt đầu quét, Windows Installer đang bận, chẳng hạn đang xử lý Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy chạy lại lệnh khi việc đó xong.`,
  'Cli.ScanSignal.Suspended': `Khi bắt đầu quét, một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi lần cài đặt đó hoàn tất. Hãy khởi động lại Windows rồi chạy lại lệnh. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra.`,
  'Cli.ScanSignal.RenameInCache': `Khi bắt đầu quét, Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.RenameUnresolved': `Khi bắt đầu quét, Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.AccessRefused': `Khi bắt đầu quét, Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.RegistryUnreadable': `Khi bắt đầu quét, InstallerClean không đọc được một thiết lập Windows mà nó kiểm tra, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.LockUnreadable': `Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không, nên đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không. Windows báo lỗi: {0} (lỗi {1}). InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh.`,
  'Cli.ScanSignal.Other': `Windows Installer có việc chưa xong khi bắt đầu quét, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi việc đó xong. Hãy chạy lại lệnh khi việc đó xong.`,
  'Cli.ScanSignal.ClockSetBack': `Đồng hồ của PC này đã lùi lại hoặc chạy chậm đi trong lúc quét, nên InstallerClean đã để nguyên các tệp mà nó không biết được là vừa được thêm vào hay vừa được thay đổi. Hãy chạy lại lệnh.`,
  'Cli.FoundNoOrphans': `Không phát hiện tệp không cần thiết nào.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean không còn xác nhận được thư mục sao lưu, nên đã dừng lại. Hãy kiểm tra {0}, rồi chạy lại lệnh.`,
  'Cli.Help.Summary': `Bỏ các tệp .msi và .msp trong bộ đệm mà không chương trình đã cài nào cần.`,
  'Cli.Help.Elevation': `Cần dấu nhắc quản trị viên; nếu không sẽ không quét.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean không khớp được các bản ghi Windows Installer với nội dung trong {InstallerFolder}. Thư mục có tệp bên trong, nhưng không một bản ghi nào trỏ tới bất cứ thứ gì trong đó, nên không tệp nào có thể được chứng tỏ là không cần thiết.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean không thể quét {InstallerFolder} trên máy này. Windows báo thư mục đó là {0}, và InstallerClean chỉ quét một thư mục Installer mà Windows báo đúng ở đường dẫn của chính nó.`,
  'Completion.NothingOffered': `Không có tệp nào có thể xóa`,
  'Completion.HeldBack.Singular': `Đã để nguyên {0} tệp. Lần quét đã liệt kê nó là có thể xóa an toàn, nhưng lần kiểm tra cuối cùng trước khi di chuyển hoặc xóa không xác nhận được điều đó.`,
  'Completion.HeldBack.Plural': `Đã để nguyên {0} tệp. Lần quét đã liệt kê chúng là có thể xóa an toàn, nhưng lần kiểm tra cuối cùng trước khi di chuyển hoặc xóa không xác nhận được điều đó.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên không thể loại trừ khả năng chúng nằm trong {InstallerFolder}. Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Completion.MoveRestoreHint': `Hãy xóa thư mục đó khi bạn đã yên tâm rằng mọi thứ đều ổn.`,
  'Completion.MoveRestoreHintSameDrive': `Hãy xóa thư mục đó khi bạn đã yên tâm rằng mọi thứ đều ổn. Chỉ khi đó dung lượng mới thực sự được giải phóng.`,
  'Confirm.MoveDestination.Singular': `Tệp này sẽ được chuyển tới:`,
  'Confirm.MoveDestination.Plural': `Các tệp này sẽ được chuyển tới:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Lỗi: Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên không thể loại trừ khả năng chúng nằm trong {InstallerFolder}. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại.`,
  'Cli.MoveRestoreHint': `Hãy kiểm tra xem các chương trình của bạn vẫn cập nhật và gỡ cài đặt bình thường, rồi xóa {0}.`,
  'Error.ScanStoppedDetails': `Điều này cũng được ghi lại trong {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean không đọc được một trong các thiết lập Windows mà nó kiểm tra trước khi đụng vào {InstallerFolder}, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thiết lập đó vẫn không đọc được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Cli.InstallerLockAccessRefused': `Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó không thể loại trừ khả năng một tệp trở nên cần thiết giữa chừng. Không có gì bị xóa.`,
  'Cli.MoveCancelledRestoreHint': `Hoàn tác rất đơn giản. Hãy chuyển chúng từ {0} trở lại {InstallerFolder} và mọi thứ sẽ như cũ.`,
  'Cli.MoveInstallerLockAccessRefused': `Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó không thể loại trừ khả năng một tệp trở nên cần thiết giữa chừng. Không có gì được chuyển.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Lỗi: InstallerClean không đọc được một trong các giá trị registry mà nó kiểm tra trước khi đụng vào {InstallerFolder}, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không đọc được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Lỗi: InstallerClean không kiểm tra được Windows Installer có đang bận không, nên không thể loại trừ một lượt cài đặt đang diễn ra. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Lỗi: InstallerClean không kiểm tra được Windows Installer có đang bận không, vì Windows báo lỗi: {0} (lỗi {1}), nên không thể loại trừ một lượt cài đặt đang diễn ra. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn.`,
  'Completion.MoveCancelledRestoreHint': `Hoàn tác rất đơn giản. Hãy chuyển chúng trở lại {InstallerFolder} và mọi thứ sẽ như cũ.`,
  'Error.MoveStoppedTitle': `Đã dừng chuyển`,
  'Field.NoNamedProduct': `(không có chương trình)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} thiếu`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} thiếu`,
  'UpdateCheck.Failed.Unknown.NoLog': `Việc kiểm tra thất bại vì một lý do không xác định. Không thể ghi nhật ký sự cố.`,
  'Startup.AdminRightsNeededTitle': `Cần quyền quản trị viên`,
  'Startup.AdminRightsNeededBody': `InstallerClean cần quyền quản trị viên để thấy mọi chương trình được cài trên máy này, nhưng hiện không chạy với tư cách quản trị viên, nên sẽ không quét. Không có gì bị thay đổi.\n\nHãy chạy lại InstallerClean với tư cách quản trị viên.`,
  'Cli.AdminRightsNeeded': `InstallerClean cần quyền quản trị viên để thấy mọi chương trình được cài trên máy này, nhưng hiện không chạy với tư cách quản trị viên, nên sẽ không quét. Không có gì bị thay đổi. Hãy chạy lại từ dấu nhắc quản trị viên.`,
  'Error.ScanInstallerFolderNotFound': `Windows báo rằng {InstallerFolder} không tồn tại trên máy này, nên InstallerClean đã dừng lại.`,
  'Error.ScanInstallerFolderListFailed': `Windows đã báo lỗi khi InstallerClean cố liệt kê các tệp trong {InstallerFolder}, nên InstallerClean không lấy được danh sách đầy đủ và đã dừng lại.`,
  'Body.RescanNotFinished.Lead': `Không có gì để hiển thị cho đến lần quét tiếp theo.`,
  'Body.RescanNotFinished.Why': `Lần quét chạy sau Chuyển hoặc Xóa đã không hoàn tất, nên không có danh sách nào để hiển thị. Nhấn Quét lại để quét {InstallerFolder} một lần nữa.`,
  'Body.RescanNotFinished.Recorded': `Nguyên nhân dừng quét được ghi lại trong {0}.`,
  'Status.MatchingCount': `{0}/{1}`,
  'Status.WaitingForDrive': `Đang chờ ổ đĩa {0} phản hồi...`,
  'Status.WaitingForPath': `Đang chờ {0} phản hồi...`,
  'Action.StopWaiting': `Tiếp tục mà _không chờ`,
  'Automation.StopWaitingForDrive': `Tiếp tục mà không chờ, ổ đĩa {0}`,
  'Automation.StopWaitingForPath': `Tiếp tục mà không chờ, {0}`,
  'Status.StopWaitingLeavesAlone': `Mọi tệp mà InstallerClean không thể kiểm tra khi thiếu vị trí này sẽ được để nguyên.`,
  'Automation.WaitingLineWithStopKey': `{0} Nhấn Alt+{1} để tiếp tục mà không chờ. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean đã ngừng chờ ổ đĩa {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu ổ đĩa đó. Hãy nhấn Quét lại khi ổ đĩa phản hồi bình thường trở lại.`,
  'Summary.SourceGivenUp.Path': `InstallerClean đã ngừng chờ {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu vị trí đó. Hãy nhấn Quét lại khi nó phản hồi bình thường trở lại.`,
  'Summary.SourcesGivenUp': `InstallerClean đã ngừng chờ nhiều ổ đĩa hoặc chia sẻ mạng ({0}), nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu chúng. Hãy nhấn Quét lại khi chúng phản hồi bình thường trở lại.`,
  'Summary.ScanSignal.Busy': `Khi bắt đầu quét, Windows Installer đang bận, chẳng hạn đang xử lý Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy nhấn Quét lại khi việc đó xong.`,
  'Summary.ScanSignal.Suspended': `Khi bắt đầu quét, một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi lần cài đặt đó hoàn tất. Hãy khởi động lại Windows. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại, và InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra.`,
  'Summary.ScanSignal.RenameInCache': `Khi bắt đầu quét, Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.RenameUnresolved': `Khi bắt đầu quét, Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.AccessRefused': `Khi bắt đầu quét, Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.RegistryUnreadable': `Khi bắt đầu quét, InstallerClean không đọc được một thiết lập Windows mà nó kiểm tra, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.LockUnreadable': `Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không, nên đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không. Windows báo lỗi: {0} (lỗi {1}). InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng.`,
  'Summary.ScanSignal.Other': `Windows Installer có việc chưa xong khi bắt đầu quét, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi việc đó xong. Hãy nhấn Quét lại khi việc đó xong.`,
  'Summary.ScanSignal.ClockSetBack': `Đồng hồ của PC này đã lùi lại hoặc chạy chậm đi trong lúc quét, nên InstallerClean đã để nguyên các tệp mà nó không biết được là vừa được thêm vào hay vừa được thay đổi. Hãy nhấn Quét lại.`,
  'Display.DriveName': `ổ đĩa {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean đã ngừng chờ ổ đĩa {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu ổ đĩa đó. Khi ổ đĩa phản hồi bình thường trở lại, hãy chạy lại lệnh.`,
  'Cli.SourceGivenUp.Path': `InstallerClean đã ngừng chờ {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu vị trí đó. Khi nó phản hồi bình thường trở lại, hãy chạy lại lệnh.`,
  'Cli.SourcesGivenUp': `InstallerClean đã ngừng chờ nhiều ổ đĩa hoặc chia sẻ mạng ({0}), nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu chúng. Khi chúng phản hồi bình thường trở lại, hãy chạy lại lệnh.`,
  'Action.CloseWithoutDonating': `Đóng mà _không gửi tip`,
  'Tooltip.Donate': `Lẽ ra tôi nên thu phí InstallerClean, vì nó đã tốn rất nhiều công sức, nhưng tôi muốn giữ nó miễn phí để giúp được càng nhiều người càng tốt. Sự ủng hộ của bạn khiến mọi công sức trở nên xứng đáng và tôi rất trân trọng điều đó.`,
  'Cli.DonateAsk': `InstallerClean miễn phí. Nếu nó có ích, một chút tiền tip sẽ rất được trân trọng: {0}`,
  'Completion.SendReport': `_Gửi báo cáo ẩn danh`,
  'Completion.ReportPanel.Intro': `Báo cáo sẽ thêm kết quả của bạn vào [biểu đồ này] trên GitHub, cho thấy mọi người đang giải phóng được bao nhiêu dung lượng với InstallerClean. Báo cáo cũng chứa các chi tiết kỹ thuật sau để giúp tôi phát hiện lỗi:`,
  'Completion.ReportPanel.Freed': `Đã giải phóng bao nhiêu dung lượng, và đã chuyển hoặc xóa bao nhiêu tệp`,
  'Completion.ReportPanel.Durations': `Lần quét mất bao lâu, và thao tác Chuyển hoặc Xóa mất bao lâu và có hoàn tất không`,
  'Completion.ReportPanel.LeftAlone': `Có bao nhiêu tệp được để nguyên, và vì sao`,
  'Completion.ReportPanel.Windows': `Bạn đang dùng Windows nào và Windows được đặt ngôn ngữ gì, cùng phiên bản InstallerClean nào bạn đã chạy`,
  'Completion.ReportPanel.Errors': `Bất kỳ sự cố nào đã xảy ra`,
  'Completion.ReportPanel.ReportId': `Một mã ngẫu nhiên được tạo cho báo cáo này, để báo cáo chỉ được tính một lần nếu được gửi nhiều lần`,
  'Completion.ReportPanel.Closing': `Ngoài mã đó, mỗi mục này là một con số hoặc một nhãn. Không có gì trong báo cáo nêu tên bạn, máy tính, tệp hay chương trình của bạn, và tôi không bao giờ thấy địa chỉ IP của bạn.`,
  'Automation.ReportInfo': `Báo cáo chứa những gì`,
  'Automation.Scroll.ReportContents': `Báo cáo chứa những gì`,
  'Completion.ReportPanel.SeeReport': `Xem chính xác những gì được gửi`,
  'Window.Report.Title': `Báo cáo ẩn danh`,
  'Window.Report.Unreadable': `InstallerClean không đọc được báo cáo.`,
  'Automation.Scroll.Waiting': `Đang chờ ổ đĩa hoặc chia sẻ mạng`,
  'Completion.RecentChange.Singular': `Một tệp ({2}) đã được để nguyên vì Windows cho thấy nó đã thay đổi sau khi bắt đầu quét. Nếu khi đó có gì đang cài đặt hoặc cập nhật, hãy quét lại khi việc đó xong.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) đã được để nguyên vì Windows cho thấy chúng đã thay đổi sau khi bắt đầu quét. Nếu khi đó có gì đang cài đặt hoặc cập nhật, hãy quét lại khi việc đó xong.`,
  'UpdateNotice.Available': `Đã có InstallerClean {0}. Bạn đang dùng {1}.`,
  'UpdateNotice.Download': `Tải về từ GitHub`,
  'Automation.UpdateNotice.Download': `Tải về từ github`,
  'UpdateNotice.Recommended': `Chúng tôi đặc biệt khuyên bạn dùng phiên bản mới nhất.`,
  'UpdateNotice.UpdateNow': `Cập nhật ngay`,
  'UpdateNotice.Downloading': `Đang tải về InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Không thể tải về bản cập nhật.`,
  'UpdateNotice.InstallFailed': `Không thể cài đặt bản cập nhật.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Tiếp tục mà không cập nhật`,
  'Cli.UpdatePrompt': `Cập nhật ngay bây giờ? Chúng tôi đặc biệt khuyên bạn dùng phiên bản mới nhất. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `C`,
  'Cli.UpdateAnswerNo': `K`,
  'Cli.UpdateListsOnlyAfterDelete': `Phiên bản mới sẽ quét và liệt kê những gì tìm thấy, không xóa gì cả. Để xóa, hãy chạy lại /d sau đó.`,
  'Cli.UpdateListsOnlyAfterMove': `Phiên bản mới sẽ quét và liệt kê những gì tìm thấy, không di chuyển gì cả. Để di chuyển, hãy chạy lại /m sau đó.`,
  'Cli.UpdateRunningInstead': `Thay vào đó, chạy {0} bằng InstallerClean {1}.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Trước khi quét, công cụ kiểm tra xem có phiên bản InstallerClean mới hơn&#10;không, trừ khi “Tự động kiểm tra cập nhật” bị tắt cho tài khoản đang chạy&#10;nó. Khi cửa sổ của nó đang hiện trên màn hình và không có gì được chuyển&#10;hướng vào hoặc ra khỏi nó, nó hỏi trước khi cập nhật, và cập nhật nếu&#10;không ai trả lời trong một phút. Ở mọi trường hợp khác, chẳng hạn một tác&#10;vụ theo lịch được đặt chạy dù có ai đăng nhập hay không, nó cập nhật mà&#10;không hỏi. Thêm /noupdate để bỏ qua bước kiểm tra.`,
  'UpdateNotice.Scoop': `Bản này được cài bằng Scoop. Để cập nhật, hãy đóng InstallerClean rồi chạy:`,
  'UpdateNotice.ScoopGlobal': `Bản này được cài bằng Scoop cho tất cả người dùng. Để cập nhật, hãy đóng InstallerClean, mở terminal với quyền quản trị viên rồi chạy:`,
  'UpdateNotice.CommandCopied': `Đã sao chép`,
  'UpdateNotice.CopyFailed': `Không thể sao chép. Hãy chọn lệnh rồi tự sao chép.`,
  'Automation.UpdateNotice.CopyCommand': `Sao chép lệnh`,
  'Automation.UpdateNotice.ScoopCommand': `Lệnh cập nhật của Scoop`,
  'Cli.UpdateInUse': `InstallerClean đang được sử dụng nên không thể tự cập nhật lúc này.`,
  'Error.FolderWillNotGiveFilesBack': `Bạn có thể lưu tệp vào {0} nhưng không thể mở lại chúng, nên InstallerClean sẽ không chuyển tệp vào đó.`,
  'UpdateNotice.NeedsNetFramework48': `Phiên bản này cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi mở InstallerClean để cập nhật.`,
  'UpdateNotice.CannotInstallAutomatically': `Không thể tự động cài đặt InstallerClean {0}.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean không thể xác định liệu nó có được cài bằng trình cài đặt của chính nó hay không, nên không thể tự cập nhật.`,
  'UpdateNotice.DownloadNetFramework48': `Tải .NET Framework 4.8 về từ Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Tải .NET Framework 4.8 về từ Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Phiên bản này cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi chạy lại InstallerClean để cập nhật.`,
  'Cli.ReportPrompt': `Gửi báo cáo ẩn danh về lần chạy này? Báo cáo được lưu tại {0}. Nhập ? để xem nội dung. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `biểu đồ tại {0}`,
  'Cli.ReportIntro': `Báo cáo sẽ thêm kết quả của bạn vào {0}, cho thấy mọi người đang giải phóng được bao nhiêu dung lượng với InstallerClean. Báo cáo cũng chứa các chi tiết kỹ thuật sau để giúp tôi phát hiện lỗi:`,
  'Cli.ReportInFull': `Toàn bộ báo cáo được in bên dưới.`,
  'Cli.ReportSent': `Đã gửi báo cáo. Cảm ơn bạn.`,
  'Cli.ReportNotSent': `Chưa gửi báo cáo.`,
  'Cli.ReportCouldNotBeSent': `Không thể gửi báo cáo. Báo cáo được lưu giữ tại {0}.`,
  'Cli.ReportWaiting': `Đang gửi một báo cáo còn chờ từ một lần chạy trước đó.`,
  'Cli.UpdateRunningNewer': `Chạy {0} bằng InstallerClean {1}. Khi chạy xong, phiên bản này sẽ thay thế bản hiện tại.`,
  'Cli.UpdateNotRun': `Không thể chạy phiên bản mới hơn.`,
  'UpdateNotice.CheckingDownload': `Đang kiểm tra bản tải về...`,
  'Cli.MutexLostDelete': `Đã dừng sau khi xóa {0}/{1} {2}: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 2 (một phần).`,
  'Cli.MutexLostMove': `Đã dừng sau khi chuyển {0}/{1} {2} đến {3}: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 2 (một phần).`,
  'Cli.CoverLostNoWorkDelete': `Đã dừng trước khi xóa bất kỳ tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 75 (tạm thời).`,
  'Cli.CoverLostNoWorkMove': `Đã dừng trước khi di chuyển bất kỳ tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 75 (tạm thời).`,
  'Cli.UpdateNoAnswer': `Không có câu trả lời sau một phút, nên InstallerClean cập nhật mà không hỏi, như khi không có ai ở đó để trả lời.`,
  'Cli.ReportNoAnswer': `Không có câu trả lời sau một phút.`,
  'Startup.PlantedConfigRefusal': `InstallerClean không khởi động được vì có một tệp tên {0} nằm cạnh nó, mà InstallerClean không đi kèm tệp nào như vậy. Hãy xóa tệp đó, rồi chạy lại InstallerClean.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi mở lại InstallerClean.`,
  'Cli.NeedsNetFramework48': `InstallerClean cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi chạy lại InstallerClean.`,
  'Window.Notices.Title': `Thông báo của bên thứ ba`,
  'About.Link.Notices': `Thông báo của bên thứ ba`,
  'Automation.About.Notices.HelpText': `Hiển thị giấy phép của phông chữ, biểu tượng và mã có trong InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices     In ra thông báo của bên thứ ba`,
  'Startup.NeedsWindows10Version1607': `InstallerClean cần Windows 10 phiên bản 1607 trở lên hoặc Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Đã hủy trong lúc gửi báo cáo. Báo cáo vẫn có thể đã đến nơi.`,
  'UpdateNotice.WhatsNew': `Có\u00a0gì\u00a0mới`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Mở các bản phát hành của InstallerClean trên github trong trình duyệt của bạn, bản mới nhất trước.`,
  'About.Link.WhatsNew': `Có gì mới trong phiên bản này`,
  'Automation.About.WhatsNew.HelpText': `Mở trang của phiên bản này trên github trong trình duyệt của bạn.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer vẫn đang chạy, như thường lệ trong vài phút sau khi một chương trình được cài đặt, cập nhật hoặc gỡ bỏ, và trong suốt thời gian cửa sổ của một trình cài đặt còn để mở. Cho đến khi Windows Installer dừng, InstallerClean sẽ không chuyển hay xóa thứ gì. Hãy đóng mọi trình cài đặt bạn đang mở, đợi vài phút, rồi nhấn Quét lại.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Lỗi: Windows Installer vẫn đang chạy, như thường lệ trong vài phút sau khi một chương trình được cài đặt, cập nhật hoặc gỡ bỏ, và trong suốt thời gian cửa sổ của một trình cài đặt còn để mở. /m và /d bị chặn cho đến khi Windows Installer dừng. Hãy thử lại sau vài phút.`,
  'Error.FileLeftInHand': `Một tệp ({0}) đã nằm sai thư mục. Vào phút chót, InstallerClean thấy rằng phải để nguyên tệp này, nhưng Windows không cho phép nó đưa tệp trở lại.\n\nTệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. InstallerClean sẽ thử chuyển nó trở lại vào lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại.`,
  'Status.WaitingForInstaller': `Đang chờ Windows Installer hoàn tất...`,
  'Status.CheckingAgain': `Đang kiểm tra lại các tệp còn lại...`,
  'Error.DeleteStoppedTitle': `Đã dừng xóa`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean đã dừng vì các bản ghi của Windows Installer liên tục thay đổi trong lúc nó kiểm tra các tệp, điều này xảy ra khi có chương trình đang được cài đặt hoặc cập nhật. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean đã dừng vì Windows không cho phép nó theo dõi các khóa sổ đăng ký nơi Windows Installer lưu bản ghi, nên nó không thể biết các bản ghi đó có thay đổi trong lúc nó làm việc hay không. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean không tạo được một thư mục nó cần bên trong {InstallerFolder} (lỗi Windows {0}), nên nó đã không chuyển hay xóa gì cả. Hãy thử lại. Nếu việc này cứ tiếp diễn, xin hãy báo cho tôi biết qua Báo cáo vấn đề trong Giới thiệu, kèm theo mã lỗi.`,
  'Cli.WaitingForInstaller': `Đang chờ Windows Installer hoàn tất. InstallerClean sẽ tự tiếp tục khi việc đó xong.`,
  'Cli.CheckingAgain': `Đang kiểm tra lại các tệp còn lại.`,
  'Cli.BatchEnded.WaitBoundReached': `Lỗi: Windows Installer vẫn bận suốt 30 phút, nên InstallerClean đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. Hãy chạy lại lệnh sau để tiếp tục.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Lỗi: các bản ghi của Windows Installer liên tục thay đổi trong lúc InstallerClean kiểm tra các tệp, điều này xảy ra khi có chương trình đang được cài đặt hoặc cập nhật, nên nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. Hãy thử lại khi các lượt cài đặt đã xong.`,
  'Cli.BatchEnded.WatchUnavailable': `Lỗi: Windows không cho phép InstallerClean theo dõi các khóa sổ đăng ký nơi Windows Installer lưu bản ghi, nên nó không thể biết các bản ghi đó có thay đổi trong lúc nó làm việc hay không, và nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Lỗi: InstallerClean không tạo được một thư mục nó cần bên trong {InstallerFolder} (lỗi Windows {0}), nên nó đã không chuyển hay xóa gì cả.`,
  'Cli.BatchEnded.AccessRefused': `Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới.`,
  'Status.WaitingForUnfinishedInstall': `Đang chờ một lần cài đặt chưa hoàn tất. Nếu không có gì đang được cài đặt, hãy hủy rồi khởi động lại Windows.`,
  'Cli.ScanPutBack.Singular': `Đã chuyển trở lại {InstallerFolder}, nơi tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để tệp ở sai thư mục.`,
  'Cli.ScanPutBack.Plural': `Đã chuyển trở lại {InstallerFolder}, nơi các tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để các tệp ở sai thư mục.`,
  'Cli.PutBackPutBack.Singular': `Đã chuyển trở lại {InstallerFolder}, nơi tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để tệp ở sai thư mục.`,
  'Cli.PutBackPutBack.Plural': `Đã chuyển trở lại {InstallerFolder}, nơi các tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để các tệp ở sai thư mục.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean cần quyền quản trị viên để đưa tệp trở lại {InstallerFolder}, nhưng hiện không chạy với tư cách quản trị viên, nên chưa đưa gì trở lại. Không có gì bị thay đổi. Hãy chạy lại từ dấu nhắc quản trị viên.`,
  'Cli.PutBackTooManyArguments': `Lỗi: có đối số thừa không mong đợi '{0}'. /putback không nhận thêm đối số nào.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean không thể xem hết thư mục riêng của nó, {0}, để tìm các tệp mà một lần Chuyển hoặc Xóa trước đó đã để lại ở đó, nên có thể một số tệp vẫn đang nằm sai thư mục. Mọi tệp .msi hoặc .msp ở đó đều thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên. InstallerClean sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại.`,
  'Summary.LeftInHand.Singular': `Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó.\n\nTệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại.`,
  'Summary.LeftInHand.Plural': `{2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó.\n\nCác tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại.`,
  'Cli.ScanLeftInHand.Singular': `Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó. Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại.`,
  'Cli.ScanLeftInHand.Plural': `{2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó. Các tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại.`,
  'Cli.PutBackLeftInHand.Singular': `Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó. Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại.`,
  'Cli.PutBackLeftInHand.Plural': `{2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó. Các tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại.`,
  'Cli.PutBackNoTurn': `Lần chạy này không đưa gì trở lại: một lần chạy InstallerClean khác vẫn đang đưa tệp trở lại {InstallerFolder} khi lần chạy này thôi chờ nó.`,
  'Status.WaitingForAPutBack': `Đang chờ InstallerClean hoàn tất việc đưa trở lại các tệp từ một lần Chuyển hoặc Xóa trước đó...`,
  'Cli.WaitingForAPutBack': `Đang chờ một lần chạy InstallerClean khác hoàn tất việc đưa tệp trở lại {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Một lần chạy InstallerClean khác vẫn đang đưa tệp trở lại {InstallerFolder}, nên lần quét này đã tiếp tục mà không chờ nó xong.`,
  'Error.FileKeptChanging.Singular': `Tệp này cứ thay đổi trong lúc InstallerClean đang xử lý, nên nó được giữ nguyên tại chỗ. Hãy thử lại sau.`,
  'Error.FileKeptChanging.Plural': `Các tệp này cứ thay đổi trong lúc InstallerClean đang xử lý, nên chúng được giữ nguyên tại chỗ. Hãy thử lại sau.`,
  'Error.SourceIsReparsePoint.Plural': `Các tệp này được lưu theo một cách đặc biệt mà InstallerClean không đụng tới, nên được để nguyên.`,
  'Error.CandidateOutsideCache.Plural': `Các tệp này không nằm trực tiếp trong thư mục Windows Installer, nên được để nguyên.`,
  'Completion.SpareCopy.Singular': `Bạn có thể xóa bản sao thừa của một tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}\nBản thân tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa bản sao.`,
  'Completion.SpareCopy.Plural': `Bạn có thể xóa các bản sao thừa của những tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}\nBản thân các tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa các bản sao.`,
  'Cli.SpareCopy.Singular': `Bạn có thể xóa bản sao thừa của một tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}. Bản thân tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa bản sao.`,
  'Cli.SpareCopy.Plural': `Bạn có thể xóa các bản sao thừa của những tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}. Bản thân các tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa các bản sao.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean không chuyển được tệp này, vì Windows không cho nó gỡ bản sao cũ của chính nó khỏi thư mục sao lưu.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean không chuyển được các tệp này, vì Windows không cho nó gỡ các bản sao cũ của chính nó khỏi thư mục sao lưu.`,
  'Completion.FollowUpNote': `Đây là báo cáo bổ sung cho báo cáo đầu tiên của máy tính này. Ở lần chạy đầu tiên đó, một số tệp đã phải được để nguyên vì Windows Installer có thể đang bận hoặc còn việc chờ khởi động lại. Báo cáo này cho biết lần chạy hôm nay diễn ra thế nào, để tôi xem lần này các tệp đó có dọn được không.`,
  'Completion.ReportPanel.FollowUp': `Lần chạy đầu tiên của bạn đã để nguyên bao nhiêu tệp, và vì sao (chỉ có trong báo cáo bổ sung hiếm gặp)`,
  'Cli.FollowUpReportPrompt': `Gửi một báo cáo bổ sung ẩn danh cho báo cáo đầu tiên của máy tính này? Ở lần chạy đầu tiên đó, một số tệp đã phải được để nguyên vì Windows Installer có thể đang bận hoặc còn việc chờ khởi động lại. Báo cáo này cho biết lần chạy hôm nay diễn ra thế nào. Báo cáo được lưu tại {0}. Nhập ? để xem nội dung. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean không thể xem hết thư mục riêng của nó, {0}, để tìm các tệp mà một lần Chuyển hoặc Xóa trước đó đã để lại ở đó, nên có thể một số tệp vẫn đang nằm sai thư mục. Mọi tệp .msi hoặc .msp ở đó đều thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên. InstallerClean sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại.`,
  'Status.WaitingForInstallerService': `Đang chờ Windows Installer dừng...`,
  'Status.InstallerService.StillRunning': `Windows Installer vẫn đang chạy trên máy tính này. Thường thì nó tự dừng trong vài phút, rồi InstallerClean tiếp tục.`,
  'Status.InstallerService.SetupWindow': `Nếu Windows Update đang cài đặt bản cập nhật, hãy đợi nó hoàn tất. Nếu đang mở cửa sổ cài đặt của một chương trình, hãy hoàn tất việc cài đặt hoặc đóng cửa sổ đó.`,
  'Status.InstallerService.OrCancel': `Hoặc hủy, rồi thử lại sau.`,
  'Status.WaitingSoFar': `Đã chờ: {0}`,
  'Cli.WaitingForInstallerService': `Đang chờ Windows Installer dừng. Thường thì nó tự dừng trong vài phút, rồi InstallerClean tiếp tục. Nếu Windows Update đang cài đặt bản cập nhật, hãy đợi nó hoàn tất. Nếu đang mở cửa sổ cài đặt của một chương trình, hãy hoàn tất việc cài đặt hoặc đóng cửa sổ đó. Hoặc nhấn Ctrl+C để hủy, rồi thử lại sau.`,
  'Cli.WaitingForUnfinishedInstall': `Đang chờ một lần cài đặt chưa hoàn tất. Nếu không có gì đang được cài đặt, hãy nhấn Ctrl+C rồi khởi động lại Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean sẽ đóng, cập nhật, rồi mở lại và quét lại.`,
  'Error.DestinationLinkRefused': `{0} dẫn đến {1} qua một liên kết, và hiện tại Windows không cho InstallerClean dùng các liên kết như thế này. Hãy chọn {1} làm thư mục sao lưu.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} đi qua một liên kết, và hiện tại Windows không cho InstallerClean dùng các liên kết như thế này. Hãy đóng InstallerClean, mở lại rồi chọn lại thư mục, hoặc chọn một thư mục không nằm sau liên kết.`,
  'Cli.DestinationLinkRefused': `Không thể dùng {0} làm thư mục sao lưu: thư mục này dẫn đến {1} qua một liên kết mà hiện tại Windows không cho InstallerClean dùng. Hãy dùng {1}.`,
  'Cli.DestinationLinkRefusedNoFolder': `Không thể dùng {0} làm thư mục sao lưu: thư mục này đi qua một liên kết mà hiện tại Windows không cho InstallerClean dùng. Hãy chạy lại InstallerClean, hoặc dùng một thư mục không nằm sau liên kết.`,
  'Status.SettingsNotRead': `Lần này InstallerClean không đọc được các cài đặt đã lưu, nên thư mục sao lưu và các lựa chọn khác của bạn không được hiển thị. Hãy đóng InstallerClean rồi mở lại để lấy chúng trở lại.`,
  'Cli.CoverLostFailedDelete.Singular': `Đã dừng mà không xóa tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể xóa tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi).`,
  'Cli.CoverLostFailedDelete.Plural': `Đã dừng mà không xóa tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể xóa {0} tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi).`,
  'Cli.CoverLostFailedMove.Singular': `Đã dừng mà không di chuyển tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể di chuyển tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi).`,
  'Cli.CoverLostFailedMove.Plural': `Đã dừng mà không di chuyển tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể di chuyển {0} tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi).`,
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
