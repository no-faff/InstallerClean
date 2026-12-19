#!/usr/bin/env node
// Indonesian (id) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs / gen-strings-ko.mjs; only OUT, ALSO_KEEP and the MAP
// values differ. Works FROM THE ENGLISH SOURCE (Strings.resx): replaces each
// key's inner <value>, strips the machine-contract Cli.EventLog* keys, keeps
// the human Cli keys, and self-verifies against the neutral. Output is LF,
// UTF-8.
//
// Indonesian plural rule (DisplayHelpers.CategoryFor, case "id"): PluralCategory
// .Other at every count. Indonesian has no count inflection, so there are NO
// .One/.Few/.Many override keys (OVERRIDES empty), and the Plural.* pairs are
// identical (both "file" etc). The hardcoded .Singular/.Plural sentence pairs
// are translated on both members and come out identical; each placeholder set
// is preserved exactly.
//
// "file" and "patch" are byte-identical to the English .Singular, so they go in
// ALSO_KEEP (deliberate single-token keeps); their .Plural values differ from the
// English "files"/"patches" and pass the gate.
//
// Register: Anda (neutral-polite) throughout, the settled Indonesian software-UI
// convention (Windows id uses it too; there is no natural informal UI "you"),
// matching README.id.md. Platform terms sourced from Windows / Microsoft
// Terminology: About = Tentang, Start menu = menu Mulai, Event Log /
// Application log / Group Policy = Log Peristiwa / log Aplikasi / Kebijakan
// Grup, display language = bahasa tampilan.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.id.resx`;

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

// Per-language keeps: "file"/"patch" (and the Field.File label) are identical to
// the English, a deliberate keep (Indonesian uses the same loanword "file", and
// Windows id keeps "File"), not a missed value.
const ALSO_KEEP = [
  'Plural.File.Singular',
  'Plural.Patch.Singular',
  'Field.File',
  // The list separator Indonesian uses is the one English uses. A punctuation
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
  // The size and elapsed unit suffixes. Indonesian abbreviates them exactly as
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
  // A drive standing on its own in a list, "drive {0}". Indonesian names a drive
  // with the same word as English, as Status.WaitingForDrive and
  // Automation.StopWaitingForDrive do.
  'Display.DriveName',         // drive {0}
  // The command line's answer letter for yes is Y, the first letter of "ya".
  'Cli.UpdateAnswerYes',
];

const MAP = {
  // Window titles
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Tentang`,
  'Window.Registered.Title': `File yang dibiarkan apa adanya`,
  'Window.Orphaned.Title': `File tidak diperlukan yang aman dihapus`,

  // Section headings
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `PATCH`,
  'Section.Registered.Details': `DETAIL PRODUK`,
  'Section.Backup.Folder': `FOLDER CADANGAN`,
  'Section.SayThanks': `UCAPKAN TERIMA KASIH`,

  // Field labels (used in detail panels)
  'Field.Reason': `Alasan`,
  'Field.Author': `Pembuat`,
  'Field.Application': `Aplikasi`,
  'Field.Title': `Judul`,
  'Field.Subject': `Subjek`,
  'Field.Keywords': `Kata kunci`,
  'Field.SigningCertificate': `Sertifikat penandatanganan`,
  'Field.FileSize': `Ukuran file`,
  'Field.Comment': `Komentar`,
  'Field.ProductName': `Nama produk`,
  'Field.File': `File`,
  'Field.Size': `Ukuran`,
  'Field.Patches': `Patch`,

  // Placeholder shown for a registered package whose API ProductName is empty.
  'Field.UnknownProductName': `(tidak diketahui)`,
  'Field.PatchesOnly': `(patch saja)`,
  'Field.Missing': `hilang`,

  // Actions (button labels; underscore prefixes are WPF mnemonics)
  'Action.About': `_Tentang`,
  'Action.Copy': `Salin`,
  'Action.Cut': `Potong`,
  'Action.Paste': `Tempel`,
  'Action.SelectAll': `Pilih semua`,
  'Action.Browse': `Te_lusuri...`,
  'Action.Cancel': `_Batal`,
  'Action.CheckForUpdates': `Periksa pem_baruan`,
  'Action.Close': `_Tutup`,
  'Action.DeletePermanently': `_Hapus permanen`,
  'Action.Done': `_Selesai`,
  'Action.Details': `Detail`,
  'Action.LeaveATip': `Beri t_ip`,
  'Action.Donate': `_Beri tip`,
  'Action.DonateSmall': `Beri tip`,
  'Action.LeaveStarOnGitHub': `Beri _bintang di GitHub`,
  'Action.Licence': `Lisensi Apache 2.0`,
  'Action.Move': `_Pindahkan`,
  'Action.BackupFolderPlaceholder': `Jalur ke folder jika Anda memindahkan, bukan menghapus.`,
  'Action.Rescan': `Pindai _ulang`,

  // Automation names (screen reader / accessibility)
  'Automation.LeaveATip.About': `Beri tip`,
  'Automation.Donate': `Beri tip`,
  'Automation.DonateSmall': `Beri tip`,
  // The three Cancel names name the button and then say which one, the shape
  // Automation.ViewOrphanedFiles and its sibling already take, rather than the
  // verb batalkan: WCAG 2.5.3 (Label in Name) asks that a control's spoken name
  // contain the word drawn on it, and batal is not a word inside batalkan, only
  // its first five letters. Batal is what Microsoft's own Indonesian puts on
  // that button (comdlg32.dll string 372, en-US "Cancel"), and batalkan is what
  // it uses for Undo (windows.ui.xaml.dll string 5037). The alignment is about
  // the WORD alone. Casing is decided separately, by ear, and
  // Automation.CheckForUpdates.HelpText holds the reasoning for the one that
  // looks like a slip and is not.
  'Automation.CancelOperation': `Batal, operasi`,
  'Automation.CancelScan': `Batal, pemindaian`,
  'Automation.CancelStartupScan': `Batal, pemindaian awal`,
  'Automation.Close': `Tutup`,
  'Automation.CloseWindow': `Tutup jendela`,
  'Automation.CloseResult': `Tutup hasil dan kembali ke jendela utama`,
  'Automation.LeaveStarOnGitHub.About': `Beri bintang di github`,
  'Automation.Minimise': `Kecilkan`,
  'Automation.ConfirmDelete': `Hapus permanen menyingkirkan file yang tidak diperlukan. Batal menutup jendela tanpa menghapus apa pun.`,
  'Automation.ConfirmMove': `Pindahkan menaruh file yang tidak diperlukan di folder tujuan yang dipilih. Batal membiarkannya di tempatnya.`,
  'Automation.SayThanks': `Ucapkan terima kasih`,
  'Automation.CheckForUpdates': `Periksa pembaruan`,
  'Automation.CheckForUpdates.HelpText': `Memeriksa halaman rilis github untuk mencari versi yang lebih baru.`,
  'Automation.Licence.HelpText': `Membuka file lisensi di github.com melalui browser Anda.`,
  'Automation.Section.BackupFolder': `Folder cadangan`,
  'Automation.Section.Patches': `Patch`,
  'Automation.Section.ProductDetails': `Detail produk`,
  'Automation.BackupFolder': `Folder cadangan`,
  'Automation.OperationProgress': `Kemajuan operasi`,
  'Automation.RescanInstaller': `Pindai ulang {InstallerFolder}`,
  'Automation.ScanningProgress': `Kemajuan pemindaian`,
  'Automation.StartupScanProgress': `Kemajuan pemindaian awal`,
  'Automation.ViewOrphanedFiles': `Detail, file yang tidak diperlukan`,
  'Automation.ViewOrphanedFiles.HelpText': `Tersedia untuk dibersihkan.`,
  'Automation.ViewRegisteredFiles': `Detail, file yang dibiarkan apa adanya`,
  'Automation.ViewRegisteredFiles.HelpText': `Daftar baca-saja.`,
  'Automation.SortStatus.Ascending': `Diurutkan berdasarkan {0}, menaik`,
  'Automation.SortStatus.Descending': `Diurutkan berdasarkan {0}, menurun`,
  'Automation.Scroll.ScanResults': `Hasil pemindaian`,
  'Automation.Scroll.ResultDetails': `Detail hasil`,
  'Automation.Scroll.FileDetails': `Detail file`,
  'Automation.Scroll.DialogBody': `Teks dialog`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `File yang tidak dapat diproses`,
  'Automation.RegisteredMissingSeeAlso': `Menjelaskan folder ini, dan cara memulihkan file, di README`,

  // Tooltips
  'Tooltip.LeaveATip.About': `Tip berapa pun sangat dihargai`,
  'Tooltip.CancellingPending': `Pembatalan diminta. InstallerClean sedang menunggu langkah yang berjalan mencapai titik berhenti. Ini bisa memakan waktu beberapa detik saat I/O berat atau panggilan basis data MSI.`,
  'Tooltip.Close': `Tutup`,
  'Tooltip.LeaveStarOnGitHub.About': `Bintang membantu orang lain menemukan InstallerClean`,
  'Tooltip.Minimise': `Kecilkan`,
  'Tooltip.Move': `Memindahkan file yang tidak diperlukan ke folder cadangan`,
  'Tooltip.MoveNeedsDestination': `Memindahkan file yang tidak diperlukan ke sebuah folder cadangan. Anda akan memilihnya sebentar lagi.`,
  'Tooltip.Delete': `Menghapus permanen file yang tidak diperlukan. Gunakan Pindahkan saja kalau Anda ingin kesempatan meyakinkan diri bahwa semuanya baik-baik saja.`,
  'Tooltip.SigningCertificate': `Nama subjek dari sertifikat Authenticode yang disematkan. Rantai sertifikat tidak diverifikasi.`,

  // Body copy
  'Body.MainExplanation.Lead': `File apa pun yang tidak diperlukan di bawah ini aman dihapus.`,
  'Body.MainExplanation.Why': `File-file itu ada di {InstallerFolder}. InstallerClean menanyakan setiap program yang terpasang kepada Windows: sebuah file dicantumkan sebagai aman dihapus jika tidak ada program yang mengakuinya ({0}), atau jika sebuah patch yang lebih baru telah menggantikannya dan tidak ada program yang bisa kembali kepadanya ({1}).`,
  'Body.MainExplanation.Action': `Pindahkan ke folder cadangan pilihan Anda, lalu hapus folder itu setelah Anda yakin program-program Anda masih bisa diperbarui dan dicopot seperti biasa. Mengembalikannya ke {InstallerFolder} memulihkan semuanya. Atau hapus permanen sekarang.`,
  'Body.PendingReboot.MsiExecuteMutex': `Ada yang sedang memakai Windows Installer saat ini, misalnya Windows Update atau program yang sedang dipasang atau dihapus. Pindahkan dan Hapus dijeda selama itu berjalan, jadi InstallerClean tidak akan menyentuh {InstallerFolder} sampai itu selesai. Setelah itu, tekan Pindai ulang dan keduanya kembali aktif.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau Windows tetap menolak, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau tetap tidak bisa memeriksa, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, karena Windows memberikan kesalahan: {0} (kesalahan {1}). Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau tetap tidak bisa memeriksa, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Body.PendingReboot.InstallerInProgress': `Sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang, dan InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Body.NoFileSelected': `Pilih file untuk melihat detail.`,
  'Body.NoProductSelected': `Pilih produk untuk melihat detail.`,
  'Body.NoMetadata': `Tidak ada metadata yang tersedia.`,
  'Body.RegisteredMissingFromDisk': `File pemasang ini hilang. Sekarang tidak menimbulkan masalah, dan tidak akan menimbulkannya sampai suatu hari Anda mencoba memperbarui atau mencopot program pemiliknya. Langkah itu bisa gagal, karena Windows mencari file ini dan tidak menemukannya.\n\nUntuk mengembalikannya, Anda butuh pemasang versi yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file ini. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa juga tidak akan berhasil. README memuat langkah-langkah yang berhasil. Langkah itu semestinya memulihkan file tersebut dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [menjelaskan folder ini], dan cara memulihkan file, dengan kata-kata Microsoft sendiri.`,
  'Body.NoPatches': `(tidak ada)`,

  // Reasons (Reason column in the orphaned-files list)
  'Reason.Orphaned': `Terisolasi`,
  'Reason.Superseded': `Digantikan`,
  'Reason.Obsoleted': `Usang`,

  // Status / progress text
  'Status.Scanning': `Memindai...`,
  'Status.Cancelling': `Membatalkan...`,
  'Status.StartingScan': `Memulai pemindaian...`,
  'Status.QueryingApi': `Menanyai Windows tentang perangkat lunak yang terpasang...`,
  'Status.ScanningCache': `Memindai folder cache penginstal...`,
  'Status.CheckingRegistry': `Memeriksa registri untuk paket tambahan...`,
  'Status.RegisteredPackagesFound': `Mencocokkan file dengan program yang terpasang...`,
  'Status.CheckingRemaining': `Memeriksa file yang tersisa...`,

  // 0 = elapsed time text (e.g. "1.2s")
  'Status.ScanComplete': `Pemindaian selesai ({0})`,

  // 0 = file count, 1 = pluralised noun ("file"/"files")
  'Status.FoundUnused': `Ditemukan {0} {1} yang aman Anda hapus.`,
  'Status.PreparingDestination': `Menyiapkan folder tujuan...`,

  // 0 = file count, 1 = pluralised noun
  'Status.Moving': `Memindahkan file yang tidak diperlukan...`,
  'Status.Deleting': `Menghapus file yang tidak diperlukan...`,
  'Status.MoveCancelled.Partial': `Pemindahan dibatalkan. {0} dari {1} {2} diproses.`,
  'Status.DeleteCancelled.Partial': `Penghapusan dibatalkan. {0} dari {1} {2} diproses.`,
  'Status.MoveFailed': `{0}. Detail di {1}.`,
  'Status.MoveFailed.NoLog': `{0}. Log kerusakan tidak bisa ditulis.`,
  'Status.DeleteFailed': `{0}. Detail di {1}.`,
  'Status.DeleteFailed.NoLog': `{0}. Log kerusakan tidak bisa ditulis.`,
  'Status.ScanAccessDenied': `Akses ditolak. Windows menolak pemindaian.`,
  'Status.ScanStopped': `Pemindaian dihentikan.`,
  'Status.ScanCancelled': `Pemindaian dibatalkan.`,
  'Status.Ready': `Siap`,
  'Status.ScanFailedDetails': `Pemindaian gagal ({0}). Detail di {1}.`,
  'Status.ScanFailedDetails.NoLog': `Pemindaian gagal ({0}). Log kerusakan tidak bisa ditulis.`,

  // Completion screen
  'Completion.AllClean': `Semua bersih`,
  'Completion.NothingToCleanUp': `Tidak ada yang perlu dibersihkan di {InstallerFolder}`,
  'Completion.NothingToCleanUpReceipt': `{0} {1} dipindai dalam {2}`,

  // 0 = size freed (e.g. "120.5 MB")
  'Completion.Freed': `{0} dikosongkan`,
  'Completion.Moved': `{0} dipindahkan`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Tidak ada yang dipindahkan`,
  'Completion.NothingDeleted': `Tidak ada yang dihapus`,
  'Completion.FailedCount.Singular': `{0} file tidak bisa dipindahkan.`,
  'Completion.FailedCount.Plural': `{0} file tidak bisa dipindahkan.`,
  'Completion.FailedCountDelete.Singular': `{0} file tidak bisa dihapus.`,
  'Completion.FailedCountDelete.Plural': `{0} file tidak bisa dihapus.`,

  // 0 = moved count, 1 = pluralised noun, 2 = destination path
  'Completion.MoveSummary.Singular': `{0} {1} dipindahkan ke: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} dipindahkan ke: {2}`,

  // 0 = deleted count, 1 = pluralised noun

  // 0 = deleted count, 1 = pluralised noun
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} dihapus permanen`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} dihapus permanen`,

  // Summaries
  'Summary.RegisteredStillUsed.Singular': `{0} file dibiarkan apa adanya`,
  'Summary.RegisteredStillUsed.Plural': `{0} file dibiarkan apa adanya`,
  'Summary.OrphanedToCleanUp.Singular': `{0} file tidak diperlukan untuk dibersihkan`,
  'Summary.OrphanedToCleanUp.Plural': `{0} file tidak diperlukan untuk dibersihkan`,
  'Summary.MissingFromDisk.Singular': `Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program itu bisa gagal. Buka Detail untuk tahu apa yang harus dilakukan.`,
  'Summary.MissingFromDisk.Plural': `Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program-program itu bisa gagal. Buka Detail untuk tahu apa yang harus dilakukan.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} program lain`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} program lain`,
  'Summary.MissingFromDisk.Unnamed.Singular': `{0} file tanpa nama program dalam catatan`,
  'Summary.MissingFromDisk.Unnamed.Plural': `{0} file tanpa nama program dalam catatan`,

  // 0 = current file count, 1 = total count, 2 = pluralised noun.
  'Summary.OperationFiles': `{0} dari {1} {2}`,

  // Orphaned-window footer. 0 = orphaned count, 1 = superseded count,
  // 2 = obsoleted count, 3 = size display.
  'Summary.OrphanedWindow': `{0} {1} tidak diperlukan ({2})`,

  // Registered-window footer. 0 = count, 1 = size display.
  'Summary.RegisteredWindow.Singular': `{0} file dibiarkan apa adanya ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} file dibiarkan apa adanya ({1})`,

  // Confirmation dialogs

  // 0 = file count, 1 = pluralised "file"/"files", 2 = size display
  'Confirm.MoveTitle': `Pindahkan {0} {1} ({2})?`,

  'Confirm.DeleteTitle': `Hapus {0} {1} ({2})?`,

  // Error messages
  'Error.AdminRequiredTitle': `Akses ditolak`,
  'Error.AdminRequiredBody': `Windows menolak akses untuk InstallerClean, jadi prosesnya dihentikan. Tidak ada yang dihapus.\n\nInstallerClean sudah berjalan sebagai administrator, jadi menjalankannya lagi dengan cara itu tidak akan membantu. Windows tidak menjelaskan lebih jauh apa yang menolak akses, jadi tidak ada hal khusus yang bisa dicoba.`,
  'Error.StoppedTitle': `InstallerClean berhenti`,
  'Error.ScanFailedTitle': `Pemindaian gagal`,
  'Error.NothingRemoved': `Tidak ada yang dihapus.`,
  'Error.NothingOfferedNothingRemoved': `Tidak ada file yang dicantumkan sebagai aman dihapus dan tidak ada yang disingkirkan.`,
  'Error.InstallerDbEmpty': `Beberapa catatan Windows Installer di PC ini tidak bisa dibaca, jadi InstallerClean tidak bisa mengetahui file mana di {InstallerFolder} yang masih diperlukan, dan sudah berhenti.`,
  'Error.MsiAccessDenied': `Windows Installer tidak mengizinkan InstallerClean menampilkan daftar apa saja yang terpasang. InstallerClean sudah berjalan sebagai administrator, jadi menjalankannya lagi sebagai administrator tidak akan mengubah apa pun. Tanpa daftar itu tidak ada cara yang aman untuk mengetahui file cache mana yang masih diperlukan, jadi InstallerClean berhenti.`,
  'Error.MsiNonSuccess': `Windows Installer tidak bisa memberi InstallerClean daftar program terpasang yang terbaca: InstallerClean membaca {1} {2}, lalu satu entri kembali tidak terbaca (kode kesalahan {0}). Alih-alih bekerja dengan daftar yang hanya terbaca sebagian, InstallerClean berhenti.`,
  'Error.InvalidDestinationTitle': `Tujuan tidak valid`,
  'Error.DestinationWriteFailedTitle': `Tidak bisa memakai folder cadangan itu`,
  'Error.MoveFailedTitle': `Pemindahan gagal`,
  'Error.DeleteFailedTitle': `Penghapusan gagal`,
  'Error.SettingNotSavedTitle': `Pengaturan tidak tersimpan`,
  'Error.SettingNotSavedBody': `Perubahan tidak dapat disimpan. Saat berikutnya dijalankan, InstallerClean akan kembali ke pengaturan sebelumnya.`,
  'Error.LanguageNotChangedBody': `Bahasa tidak diubah karena InstallerClean tidak dapat menyimpan pengaturan.`,
  'Error.DestinationInsideInstaller': `Tujuan tidak boleh berada di dalam folder Windows Installer.`,

  // 0 = the destination path the user typed
  'Error.DestinationInSystemFolder': `Tujuan {0} mengarah ke dalam folder sistem Windows. Pilih jalur di luar %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% dan %ProgramData%.`,
  'Error.NotEnoughSpaceTitle': `Ruang tidak cukup`,

  // 0 = destination, 1 = required size, 2 = available size
  'Error.NotEnoughSpaceBody': `Tidak cukup tempat di {0}\n\nDiperlukan: {1}\nTersedia: {2}`,

  // 0 = destination
  'Error.AccessDeniedDestination': `Anda tidak punya izin untuk menulis ke {0}.\nCoba folder di profil pengguna Anda atau di drive milik Anda sendiri.`,
  'Error.PathTooLong': `Jalur {0} terlalu panjang untuk Windows. Pilih jalur yang lebih pendek.`,
  'Error.DestinationMissing': `Folder {0} tidak ada dan tidak bisa dibuat. Periksa huruf drive atau jalur jaringan.`,
  'Error.IOWriteDestination': `Windows tidak bisa menulis ke {0}.\nDetail di {1}.`,
  'Error.IOWriteDestination.NoLog': `Windows tidak bisa menulis ke {0}. Log kerusakan tidak bisa ditulis.`,
  'Error.WriteDestination': `Tidak bisa menulis ke {0}.\nDetail di {1}.`,
  'Error.WriteDestination.NoLog': `Tidak bisa menulis ke {0}. Log kerusakan tidak bisa ditulis.`,
  'Error.MissingSourceFile': `File sudah tidak ada lagi.`,
  'Error.SourceIsReparsePoint.Singular': `File ini disimpan dengan cara khusus yang tidak disentuh InstallerClean, jadi dibiarkan apa adanya.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows menolak akses InstallerClean, jadi file ini dibiarkan di tempatnya.`,
  'Error.AccessDenied.Plural': `Windows menolak akses InstallerClean, jadi file-file ini dibiarkan di tempatnya.`,
  'Error.FileInUse.Singular': `Program lain sedang memakai file ini, jadi file ini dibiarkan di tempatnya. Coba lagi nanti.`,
  'Error.FileInUse.Plural': `Program lain sedang memakai file-file ini, jadi semuanya dibiarkan di tempatnya. Coba lagi nanti.`,
  'Error.IOFailure.Singular': `Membaca atau menulis file ini gagal, jadi file ini dibiarkan di tempatnya.`,
  'Error.IOFailure.Plural': `Membaca atau menulis file-file ini gagal, jadi semuanya dibiarkan di tempatnya.`,
  'Error.UnknownError.Singular': `Terjadi masalah tak terduga pada file ini, jadi file ini dibiarkan di tempatnya.`,
  'Error.UnknownError.Plural': `Terjadi masalah tak terduga pada file-file ini, jadi semuanya dibiarkan di tempatnya.`,

  // 0 = shell error code

  // 0 = destination
  'Error.MoveIntoInstaller': `Menolak memindahkan file ke dalam folder Windows Installer (tujuan: {0}).`,

  // 0 = the relative path the caller passed
  'Error.DestinationNotFullyQualified': `Folder cadangan harus berupa jalur lengkap ke sebuah folder, diawali huruf drive atau berbagi jaringan (misalnya D:\\Backup, atau \\\\server\\backup). InstallerClean tidak bisa memakai yang ini: {0}`,
  'BrowserLaunch.FailedTitle': `Tidak bisa membuka browser Anda`,
  'UpdateCheck.Title': `Periksa pembaruan`,
  'UpdateCheck.Status.Checking': `Memeriksa...`,
  'UpdateCheck.Status.UpToDate': `Sudah versi terbaru.`,

  // 0 = installed version, 1 = latest version on GitHub
  'UpdateCheck.Failed.NetworkUnavailable': `Tidak bisa menjangkau GitHub. Periksa koneksi internet Anda dan coba lagi.`,
  'UpdateCheck.Failed.ServerError': `Pemeriksaan pembaruan menerima kesalahan alih-alih halaman rilis GitHub. Coba lagi nanti, atau buka [halaman rilis] di browser Anda.`,
  'UpdateCheck.Failed.ResponseParseError': `Pemeriksaan pembaruan tidak bisa mengetahui versi mana yang terbaru dari jawaban GitHub. Coba lagi nanti, atau buka [halaman rilis] di browser Anda.`,
  'UpdateCheck.Failed.Timeout': `Pemeriksaan kehabisan waktu. Koneksi Anda ke GitHub mungkin lambat; coba lagi.`,
  'UpdateCheck.Failed.Unknown': `Pemeriksaan gagal karena alasan yang tidak diketahui. Detailnya ada di {0} jika Anda perlu melaporkannya.`,

  // 0 = the URL the user was trying to reach
  'BrowserLaunch.ClipboardOk': `Tautannya ada di papan klip, jadi Anda bisa menempelkannya sendiri:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean juga tidak bisa menyalin tautannya ke papan klip, jadi ini dia:&#10;&#10;{0}`,

  // 0 = the destination folder whose canonical path changed mid-batch
  'Error.DestinationChangedMidBatch': `InstallerClean tidak bisa lagi memastikan folder cadangan, jadi berhenti. Periksa {0}, lalu Pindai ulang dan coba lagi.`,
  // 0 = folder, 1 = inner exception message
  'Error.CannotWriteFolder': `Tidak bisa menulis ke {0}.`,

  // 0 = file name
  'Error.DestinationCollision': `File bernama '{0}' sudah ada di folder cadangan.`,

  // Result log (post-cleanup diagnostic send)

  // Single instance / startup / crash
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Sudah berjalan.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Terjadi kesalahan tak terduga dan InstallerClean perlu ditutup.\n\n{0}\n\nDetail ditulis ke:\n{1}`,
  'Startup.UnhandledBody.NoLog': `Terjadi kesalahan tak terduga dan InstallerClean perlu ditutup.\n\n{0}\n\nLog kerusakan tidak bisa ditulis.`,
  'Startup.ErrorTitle': `Kesalahan saat memulai`,
  'Startup.FailedToStart': `Gagal memulai ({0}). Detail ditulis ke:\n{1}`,
  'Startup.FailedToStart.NoLog': `Gagal memulai ({0}). Log kerusakan tidak bisa ditulis.`,

  // File picker
  'FilePicker.ChooseDestinationTitle': `Pilih folder tujuan untuk file yang dipindahkan`,

  // Version display

  // 0 = major.minor.patch (e.g. "1.5.4")
  'Version.Display': `Versi {0}`,
  'Plural.File.Singular': `file`,
  'Plural.File.Plural': `file`,
  'Plural.Error.Singular': `kesalahan`,
  'Plural.Error.Plural': `kesalahan`,
  'Plural.Package.Singular': `paket`,
  'Plural.Package.Plural': `paket`,
  'Plural.Product.Singular': `produk`,
  'Plural.Product.Plural': `produk`,
  'Plural.Patch.Singular': `patch`,
  'Plural.Patch.Plural': `patch`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` dan `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `kurang dari satu detik`,
  'Display.ElapsedLong.Seconds': `{0:F1} detik`,
  'CrashLog.PrivacyHeader': `# crash.log merekam eksepsi tak tertangani dari InstallerClean.\n# Dengan hak tinggi, pesan eksepsi framework bisa memuat jalur file\n# dari sesi yang berjalan (termasuk profil pengguna lain yang didata\n# oleh kueri Windows Installer). Pesan kegagalan jaringan dari\n# pemeriksaan pembaruan atau pengiriman log hasil bisa memuat URL\n# tujuan serta alamat IP atau proksi yang teruraikan. Entri tentang\n# catatan Windows Installer yang tak terbaca bisa memuat SID akun\n# Windows (S-1-5-21-...) dan kode produk perangkat lunak terpasang.\n# Hapus ketiga jenis rincian itu sebelum melampirkan berkas ini ke\n# laporan bug publik.\n`,
  'Tooltip.ChangeLanguage': `Ganti bahasa. Program akan dimulai ulang.`,
  'Automation.ChangeLanguage': `Ganti bahasa`,
  'Automation.ChangeLanguage.HelpText': `Program akan dimulai ulang.`,

  // Command-line tool (installerclean-cli): the HUMAN-facing Cli.* keys.
  // Descriptions translated; command tokens, flags, the {InstallerFolder} token
  // and the exit-code numbers verbatim; leading spaces kept (the screen is
  // column-aligned for a monospace terminal); PATH metavariable -> JALUR.
  'Cli.UnknownArgument': `Kesalahan: argumen tidak dikenal '{0}'`,
  'Cli.Cancelling': `Membatalkan...`,
  'Cli.Cancelled': `Dibatalkan.`,
  'Cli.GenericError': `Kesalahan: kegagalan tak terduga ({0}). Rincian ditulis ke {1}.`,
  'Cli.GenericError.NoLog': `Kesalahan: kegagalan tak terduga ({0}). Log kerusakan tidak bisa ditulis.`,
  'Cli.ScanningInstaller': `Memindai {InstallerFolder}...`,
  'Cli.FoundOrphans': `Ditemukan {0} {1} tidak diperlukan untuk dibersihkan ({2}).`,
  'Cli.DeletingFiles': `Menghapus {0} {1} yang tidak diperlukan...`,
  'Cli.DeletedFiles': `{0} {1} yang tidak diperlukan telah dihapus permanen.`,
  'Cli.NoMoveDestination': `Kesalahan: tujuan pemindahan tidak ditentukan. Gunakan /m JALUR. (Default yang diatur di GUI bersifat per-pengguna dan tidak berlaku untuk tugas terjadwal atau proses akun layanan.)`,
  'Cli.MoveDestinationInsideInstaller': `Kesalahan: tujuan tidak boleh berada di dalam folder Windows Installer.`,
  'Cli.MoveDestinationRelative': `Kesalahan: tujuan harus berupa jalur absolut lengkap. Diterima: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Kesalahan: tujuan {0} mengarah ke dalam folder sistem Windows. Pilih jalur di luar %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% dan %ProgramData%.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Kesalahan: ada yang sedang memakai Windows Installer saat ini, misalnya Windows Update atau program yang sedang dipasang atau dihapus. /m dan /d diblokir selama itu berjalan. Coba lagi setelah itu selesai.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Kesalahan: sebuah pemasangan sebelumnya oleh Windows Installer belum selesai. /m dan /d diblokir, jadi InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows, lalu jalankan perintahnya lagi. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Kesalahan: Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya ({0}). /m dan /d diblokir. Mulai ulang Windows, lalu coba lagi.`,
  'Cli.MovingFiles': `Memindahkan {0} {1} yang tidak diperlukan ke {2}...`,
  'Cli.MovedFiles': `{0} {1} yang tidak diperlukan telah dipindahkan.`,
  'Cli.MutexBlocked': `Proses InstallerClean lain memegang kunci instans-tunggal (jendela aplikasi, proses baris perintah lain, atau program penghapus instalasinya). Kode keluar 75 (sementara); aman untuk dicoba lagi nanti.`,
  'Cli.EventLogUnavailable': `Catatan: penulisan ke Log Peristiwa gagal. Periksa izin log Aplikasi atau Kebijakan Grup.`,
  'Cli.Help.Header': `InstallerClean - pembersihan {InstallerFolder}`,
  'Cli.Help.Usage': `Penggunaan:`,
  'Cli.Help.Help': `  installerclean-cli --help     Tampilkan bantuan ini (juga /?, -h)`,
  'Cli.Help.Version': `  installerclean-cli --version  Cetak versi (juga -v)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Pindai saja - daftar yang tak dipakai`,
  'Cli.Help.Delete': `  installerclean-cli /d         Hapus permanen yang tidak diperlukan`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Pindahkan ke folder cadangan tersimpan`,
  'Cli.Help.MovePath': `  installerclean-cli /m JALUR   Pindahkan ke jalur yang ditentukan`,
  'Cli.Help.NoteLine1': `installerclean-cli menahan prompt sampai selesai, sehingga skrip atau&#10;tugas terjadwal bisa menunggunya.`,
  'Cli.Help.ExitCodesHeader': `Kode keluar:`,
  'Cli.Help.ExitCodeOk': `  0   berhasil: menjalankan yang diminta`,
  'Cli.Help.ExitCodeError': `  1   tidak ada yang diproses: proses gagal atau ditolak`,
  'Cli.Help.ExitCodePartial': `  2   sebagian: sebagian diproses, sebagian tidak (gagal atau Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  sementara: kondisi sementara memblokir proses (lihat pesannya)`,
  'Cli.Help.ExitCodeCancelled': `  130 dibatalkan (Ctrl+C)`,
  'Body.NotScanned.Lead': `Belum ada yang dipindai.`,
  'Body.NotScanned.Why': `Tekan Pindai ulang untuk menelusuri {InstallerFolder} mencari file penginstal yang tidak lagi diperlukan program mana pun.`,
  'Confirm.MoveSameDrive': `Folder itu ada di drive yang sama, jadi ruangnya belum kembali sampai Anda menghapusnya. Pilih folder di drive lain kalau Anda ingin ruangnya langsung kembali.`,
  'Error.ScanCorrelationFailed': `InstallerClean tidak bisa mencocokkan catatan Windows Installer dengan isi {InstallerFolder}. Hampir tidak ada yang ditunjuk catatan itu benar-benar ada di sana, dan hampir tidak ada yang ada di sana disebut oleh catatan mana pun, jadi tidak ada file yang bisa ditunjukkan tidak diperlukan.`,
  'Error.CandidateOutsideCache.Singular': `File ini tidak berada langsung di dalam folder Windows Installer, jadi dibiarkan apa adanya.`,
  'Completion.MoveCancelledSummary': `{0} dari {1} {2} dipindahkan ke {3} sebelum Anda membatalkan.`,
  'Completion.PermanentDeleteCancelledSummary': `{0} dari {1} {2} dihapus permanen sebelum Anda membatalkan.`,
  'Body.PendingReboot.Lead': `File-file ini tidak bisa dibersihkan sekarang.`,
  'Cli.TooManyArguments': `Kesalahan: argumen tambahan yang tidak terduga '{0}'. Jika folder tujuan Anda mengandung spasi, apit seluruh jalur dengan tanda kutip: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Folder disimpan per pengguna; tugas terjadwal atau SYSTEM: /m JALUR.`,
  'Error.ScanRecordsUnreadable': `InstallerClean tidak bisa membaca cukup banyak catatan Windows Installer untuk memastikan apa yang masih diperlukan: daftar program terpasang kembali tidak lengkap, dan membaca catatan yang sama langsung dari registri juga menemui kesalahan. Sebuah file bisa tampak terisolasi hanya karena catatan yang menyebutkannya termasuk yang tidak terbaca, jadi InstallerClean berhenti.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer tidak pernah menandai akhir daftar program terpasang: InstallerClean membaca {2} {3}, lalu menyerah setelah {0} entri (kode kesalahan terakhir {1}). Daftar yang tidak berujung tidak bisa dipercaya, jadi InstallerClean berhenti.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer tidak pernah menandai akhir daftar patch sebuah program: InstallerClean membaca {2} {3}, lalu menyerah setelah {0} entri (kode kesalahan terakhir {1}). Daftar yang tidak berujung tidak bisa dipercaya, jadi InstallerClean berhenti.`,
  'Completion.DonateAsk': `Tip berapa pun sangat dihargai`,
  'About.Link.Guide': `Panduan dan FAQ`,
  'About.Link.ReportProblem': `Laporkan masalah`,
  'About.AutoUpdateCheck': `Periksa pembaruan secara otomatis`,
  'Automation.About.Guide.HelpText': `Membuka readme di github melalui browser Anda.`,
  'Automation.About.ReportProblem.HelpText': `Membuka pelacak masalah (Issues) di github.com melalui browser Anda.`,
  'Automation.AutoUpdateCheck.HelpText': `Jika dicentang, InstallerClean memeriksa apakah ada versi yang lebih baru di github saat Anda menjalankannya.`,
  'Tooltip.MoveSameDrive': `Memindahkan file yang tidak diperlukan ke folder cadangan. Folder itu ada di drive yang sama, jadi ruang kosongnya baru kembali setelah Anda menghapus folder itu.`,
  'Confirm.DeletePermanently.Singular': `File ini akan dihapus permanen. Ini aman dilakukan, tapi kalau Anda ingin cadangan, gunakan Pindahkan saja.`,
  'Confirm.DeletePermanently.Plural': `File-file ini akan dihapus permanen. Ini aman dilakukan, tapi kalau Anda ingin cadangan, gunakan Pindahkan saja.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean tidak berhasil membuat Windows menguraikan jalur sebenarnya dari {InstallerFolder}, jadi tidak ada file yang bisa ditunjukkan berada di dalamnya dan tidak ada yang dicantumkan sebagai aman dihapus. Pemindaian ini tidak menemukan apa pun karena pemeriksaan itu gagal, bukan karena foldernya bersih.`,
  'Automation.Scroll.ProductDetails': `Detail produk`,
  'Body.PendingReboot.Other': `Windows Installer memiliki sesuatu yang belum selesai, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Setelah itu beres, tekan Pindai ulang dan keduanya kembali aktif.`,
  'Cli.TooManyArgumentsNoPath': `Kesalahan: argumen tambahan tak terduga '{0}'. /s dan /d tidak menerima argumen lain, dan hanya satu flag yang bisa dipakai per proses.`,
  'Cli.MissingFromDisk.Singular': `Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program itu bisa gagal. Untuk mengembalikan file itu, Anda butuh pemasang versi yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file ini. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa tidak akan berhasil. Untuk pemasang .msi, jalankan msiexec /fv "&lt;jalur ke pemasang&gt;" sebagai administrator; untuk .exe, jalankan lalu pilih Perbaiki jika tersedia. Ini semestinya mengembalikan file itu dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya.`,
  'Cli.MissingFromDisk.Plural': `Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program-program itu bisa gagal. Untuk mengembalikan sebuah file, Anda butuh pemasang versi program itu yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file itu. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa tidak akan berhasil. Untuk pemasang .msi, jalankan msiexec /fv "&lt;jalur ke pemasang&gt;" sebagai administrator; untuk .exe, jalankan lalu pilih Perbaiki jika tersedia. Ini semestinya mengembalikan file itu dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya.`,
  'Cli.MoveNotEnoughSpace': `Kesalahan: ruang tidak cukup di {0}. Memindahkan file-file ini perlu {1} sedangkan yang tersedia {2}. Tidak ada yang dipindahkan.`,
  'Cli.PendingRebootBlocked.Other': `Kesalahan: Windows Installer memiliki sesuatu yang belum selesai, jadi /m dan /d diblokir dan InstallerClean tidak akan menyentuh {InstallerFolder}. Coba lagi setelah itu beres.`,
  'Cli.ScanSignal.Busy': `Windows Installer sedang sibuk saat pemindaian dimulai, misalnya dengan Windows Update atau program yang sedang dipasang atau dihapus, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Jalankan perintahnya lagi setelah itu selesai.`,
  'Cli.ScanSignal.Suspended': `Saat pemindaian dimulai, sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai pemasangan itu selesai. Mulai ulang Windows, lalu jalankan perintahnya lagi. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya.`,
  'Cli.ScanSignal.RenameInCache': `Saat pemindaian dimulai, Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.RenameUnresolved': `Saat pemindaian dimulai, Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.AccessRefused': `Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.RegistryUnreadable': `InstallerClean tidak bisa membaca pengaturan Windows yang diperiksanya, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart saat pemindaian dimulai. InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.LockUnreadable': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai. Windows memberikan kesalahan: {0} (kesalahan {1}). InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi.`,
  'Cli.ScanSignal.Other': `Windows Installer memiliki sesuatu yang belum selesai saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai hal itu selesai. Jalankan perintahnya lagi setelah hal itu selesai.`,
  'Cli.ScanSignal.ClockSetBack': `Jam PC ini mundur atau tertinggal selama pemindaian berjalan, jadi InstallerClean membiarkan apa adanya file yang tidak bisa dipastikan apakah baru saja ditambahkan atau diubah. Jalankan perintahnya lagi.`,
  'Cli.FoundNoOrphans': `Tidak teridentifikasi file yang tidak diperlukan.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean tidak bisa lagi memastikan folder cadangan, jadi berhenti. Periksa {0}, lalu jalankan perintahnya lagi.`,
  'Cli.Help.Summary': `Menghapus file .msi/.msp cache yang tak lagi dibutuhkan program terpasang.`,
  'Cli.Help.Elevation': `Perlu prompt administrator; tanpanya tidak akan memindai.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean tidak bisa mencocokkan catatan Windows Installer dengan isi {InstallerFolder}. Folder itu berisi file, tapi tidak satu pun catatan menunjuk apa pun di dalamnya, jadi tidak ada file yang bisa ditunjukkan tidak diperlukan.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean tidak bisa memindai {InstallerFolder} di PC ini. Windows melaporkan folder itu sebagai {0}, dan InstallerClean hanya memindai folder Installer yang dilaporkan Windows di jalurnya sendiri.`,
  'Completion.NothingOffered': `Tidak ada file yang bisa dihapus`,
  'Completion.HeldBack.Singular': `{0} file dibiarkan apa adanya. Pemindaian mencantumkannya sebagai aman dihapus, tetapi pemeriksaan akhir sebelum memindahkan atau menghapus tidak bisa memastikannya.`,
  'Completion.HeldBack.Plural': `{0} file dibiarkan apa adanya. Pemindaian mencantumkan file-file ini sebagai aman dihapus, tetapi pemeriksaan akhir sebelum memindahkan atau menghapus tidak bisa memastikannya.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi tidak bisa memastikan file-file itu tidak ada di {InstallerFolder}. Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Completion.MoveRestoreHint': `Hapus folder itu setelah Anda yakin semuanya baik-baik saja.`,
  'Completion.MoveRestoreHintSameDrive': `Hapus folder itu setelah Anda yakin semuanya baik-baik saja. Ruang kosongnya baru benar-benar kembali setelah itu.`,
  'Confirm.MoveDestination.Singular': `File ini akan dipindahkan ke:`,
  'Confirm.MoveDestination.Plural': `File-file ini akan dipindahkan ke:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Kesalahan: Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi tidak bisa memastikan file-file itu tidak ada di {InstallerFolder}. /m dan /d diblokir. Mulai ulang Windows, lalu coba lagi.`,
  'Cli.MoveRestoreHint': `Pastikan program Anda masih bisa diperbarui dan dicopot seperti biasa, lalu hapus {0}.`,
  'Error.ScanStoppedDetails': `Ini juga dicatat di {0}.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean tidak bisa membaca salah satu pengaturan Windows yang diperiksanya sebelum menyentuh {InstallerFolder}, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart. Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pengaturan itu tetap tidak terbaca, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Cli.InstallerLockAccessRefused': `Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan bahwa sebuah file menjadi diperlukan di tengah jalan. Tidak ada yang dihapus.`,
  'Cli.MoveCancelledRestoreHint': `Mudah untuk dibatalkan. Pindahkan kembali dari {0} ke {InstallerFolder} dan semuanya akan kembali seperti semula.`,
  'Cli.MoveInstallerLockAccessRefused': `Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan bahwa sebuah file menjadi diperlukan di tengah jalan. Tidak ada yang dipindahkan.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Kesalahan: InstallerClean tidak bisa membaca salah satu nilai registri yang diperiksanya sebelum menyentuh {InstallerFolder}, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pembacaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Kesalahan: InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan pemasangan yang sedang berjalan. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pemeriksaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Kesalahan: InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, karena Windows memberikan kesalahan: {0} (kesalahan {1}), jadi tidak bisa mengesampingkan pemasangan yang sedang berjalan. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pemeriksaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean.`,
  'Completion.MoveCancelledRestoreHint': `Mudah untuk dibatalkan. Pindahkan kembali ke {InstallerFolder} dan semuanya akan kembali seperti semula.`,
  'Error.MoveStoppedTitle': `Pemindahan dihentikan`,
  'Field.NoNamedProduct': `(tanpa program)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} hilang`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} hilang`,
  'UpdateCheck.Failed.Unknown.NoLog': `Pemeriksaan gagal karena alasan yang tidak diketahui. Log kerusakan tidak bisa ditulis.`,
  'Startup.AdminRightsNeededTitle': `Perlu hak administrator`,
  'Startup.AdminRightsNeededBody': `InstallerClean perlu hak administrator untuk melihat setiap program yang terpasang di PC ini, dan saat ini tidak berjalan sebagai administrator, jadi tidak akan memindai. Tidak ada yang diubah.\n\nJalankan InstallerClean lagi sebagai administrator.`,
  'Cli.AdminRightsNeeded': `InstallerClean perlu hak administrator untuk melihat setiap program yang terpasang di PC ini, dan saat ini tidak berjalan sebagai administrator, jadi tidak akan memindai. Tidak ada yang diubah. Jalankan lagi dari prompt administrator.`,
  'Error.ScanInstallerFolderNotFound': `Windows melaporkan bahwa {InstallerFolder} tidak ada di PC ini, jadi InstallerClean berhenti.`,
  'Error.ScanInstallerFolderListFailed': `Windows melaporkan kesalahan saat InstallerClean mencoba membuat daftar file di {InstallerFolder}, jadi InstallerClean tidak bisa mendapatkan daftar lengkapnya dan berhenti.`,
  'Body.RescanNotFinished.Lead': `Tidak ada yang ditampilkan sampai pemindaian berikutnya.`,
  'Body.RescanNotFinished.Why': `Pemindaian yang berjalan setelah Pindahkan atau Hapus tidak selesai, jadi tidak ada daftar untuk ditampilkan. Tekan Pindai ulang untuk memindai {InstallerFolder} lagi.`,
  'Body.RescanNotFinished.Recorded': `Apa yang menghentikannya dicatat di {0}.`,
  'Status.MatchingCount': `{0} dari {1}`,
  'Status.WaitingForDrive': `Menunggu drive {0} merespons...`,
  'Status.WaitingForPath': `Menunggu {0} merespons...`,
  'Action.StopWaiting': `Lanjutkan _tanpa menunggu`,
  'Automation.StopWaitingForDrive': `Lanjutkan tanpa menunggu, drive {0}`,
  'Automation.StopWaitingForPath': `Lanjutkan tanpa menunggu, {0}`,
  'Status.StopWaitingLeavesAlone': `Setiap file yang tidak bisa diperiksa InstallerClean tanpa lokasi ini akan dibiarkan apa adanya.`,
  'Automation.WaitingLineWithStopKey': `{0} Tekan Alt+{1} untuk melanjutkan tanpa menunggu. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean berhenti menunggu drive {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa drive itu dibiarkan apa adanya. Tekan Pindai ulang setelah drive itu kembali merespons dengan normal.`,
  'Summary.SourceGivenUp.Path': `InstallerClean berhenti menunggu {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa lokasi itu dibiarkan apa adanya. Tekan Pindai ulang setelah lokasi itu kembali merespons dengan normal.`,
  'Summary.SourcesGivenUp': `InstallerClean berhenti menunggu lebih dari satu drive atau berbagi jaringan ({0}), jadi file apa pun yang tidak bisa diperiksanya tanpa drive atau berbagi jaringan itu dibiarkan apa adanya. Tekan Pindai ulang setelah semuanya kembali merespons dengan normal.`,
  'Summary.ScanSignal.Busy': `Windows Installer sedang sibuk saat pemindaian dimulai, misalnya dengan Windows Update atau program yang sedang dipasang atau dihapus, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Tekan Pindai ulang setelah itu selesai.`,
  'Summary.ScanSignal.Suspended': `Saat pemindaian dimulai, sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai pemasangan itu selesai. Mulai ulang Windows. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang, dan InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya.`,
  'Summary.ScanSignal.RenameInCache': `Saat pemindaian dimulai, Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.RenameUnresolved': `Saat pemindaian dimulai, Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.AccessRefused': `Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.RegistryUnreadable': `InstallerClean tidak bisa membaca pengaturan Windows yang diperiksanya, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart saat pemindaian dimulai. InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.LockUnreadable': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai. Windows memberikan kesalahan: {0} (kesalahan {1}). InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini.`,
  'Summary.ScanSignal.Other': `Windows Installer memiliki sesuatu yang belum selesai saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai hal itu selesai. Tekan Pindai ulang setelah hal itu selesai.`,
  'Summary.ScanSignal.ClockSetBack': `Jam PC ini mundur atau tertinggal selama pemindaian berjalan, jadi InstallerClean membiarkan apa adanya file yang tidak bisa dipastikan apakah baru saja ditambahkan atau diubah. Tekan Pindai ulang.`,
  'Display.DriveName': `drive {0}`,
  'Cli.SourceGivenUp.Drive': `InstallerClean berhenti menunggu drive {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa drive itu dibiarkan apa adanya. Setelah drive itu kembali merespons dengan normal, jalankan perintahnya lagi.`,
  'Cli.SourceGivenUp.Path': `InstallerClean berhenti menunggu {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa lokasi itu dibiarkan apa adanya. Setelah lokasi itu kembali merespons dengan normal, jalankan perintahnya lagi.`,
  'Cli.SourcesGivenUp': `InstallerClean berhenti menunggu lebih dari satu drive atau berbagi jaringan ({0}), jadi file apa pun yang tidak bisa diperiksanya tanpa drive atau berbagi jaringan itu dibiarkan apa adanya. Setelah semuanya kembali merespons dengan normal, jalankan perintahnya lagi.`,
  'Action.CloseWithoutDonating': `_Tutup tanpa memberi tip`,
  'Tooltip.Donate': `Sebenarnya saya seharusnya memungut biaya untuk InstallerClean, karena pembuatannya memakan banyak sekali tenaga, tetapi saya ingin tetap menggratiskannya agar bisa membantu sebanyak mungkin orang. Donasi Anda membuat semua itu sepadan dan sangat saya hargai.`,
  'Cli.DonateAsk': `InstallerClean gratis. Jika bermanfaat, tip sangat dihargai: {0}`,
  'Completion.SendReport': `Kirim laporan _anonim`,
  'Completion.ReportPanel.Intro': `Laporan ini menambahkan hasil Anda ke [grafik ini] di GitHub, yang menunjukkan berapa banyak ruang yang dikosongkan orang dengan InstallerClean. Laporan ini juga memuat detail teknis berikut untuk membantu saya menemukan bug:`,
  'Completion.ReportPanel.Freed': `Berapa banyak ruang yang dikosongkan, dan berapa banyak file yang dipindahkan atau dihapus`,
  'Completion.ReportPanel.Durations': `Berapa lama pemindaian berlangsung, serta berapa lama Pindahkan atau Hapus berlangsung dan apakah selesai`,
  'Completion.ReportPanel.LeftAlone': `Berapa banyak file yang dibiarkan apa adanya, dan alasannya`,
  'Completion.ReportPanel.Windows': `Windows mana yang Anda pakai dan bahasa yang disetel di dalamnya, serta versi InstallerClean yang Anda jalankan`,
  'Completion.ReportPanel.Errors': `Apa pun yang gagal`,
  'Completion.ReportPanel.ReportId': `Kode acak yang dibuat untuk laporan ini, agar laporan hanya dihitung sekali jika dikirim lebih dari sekali`,
  'Completion.ReportPanel.Closing': `Selain kode itu, masing-masing berupa angka atau label. Tidak ada di dalam laporan yang menyebut Anda, PC Anda, file Anda, atau program Anda, dan saya tidak pernah melihat alamat IP Anda.`,
  'Automation.ReportInfo': `Isi laporan`,
  'Automation.Scroll.ReportContents': `Isi laporan`,
  'Completion.ReportPanel.SeeReport': `Lihat persis apa yang dikirim`,
  'Window.Report.Title': `Laporan anonim`,
  'Window.Report.Unreadable': `InstallerClean tidak bisa membaca laporan.`,
  'Automation.Scroll.Waiting': `Menunggu drive atau berbagi jaringan`,
  'Completion.RecentChange.Singular': `Satu file ({2}) dibiarkan apa adanya karena Windows menunjukkan bahwa file itu berubah setelah pemindaian dimulai. Kalau ada yang sedang dipasang atau diperbarui, pindai lagi setelah selesai.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}) dibiarkan apa adanya karena Windows menunjukkan bahwa file-file itu berubah setelah pemindaian dimulai. Kalau ada yang sedang dipasang atau diperbarui, pindai lagi setelah selesai.`,
  'UpdateNotice.Available': `InstallerClean {0} tersedia. Anda memakai versi {1}.`,
  'UpdateNotice.Download': `Unduh dari GitHub`,
  'Automation.UpdateNotice.Download': `Unduh dari github`,
  'UpdateNotice.Recommended': `Sangat disarankan untuk memakai versi terbaru.`,
  'UpdateNotice.UpdateNow': `Perbarui sekarang`,
  'UpdateNotice.Downloading': `Mengunduh InstallerClean {0}...`,
  'UpdateNotice.DownloadFailed': `Pembaruan tidak dapat diunduh.`,
  'UpdateNotice.InstallFailed': `Pembaruan tidak dapat dipasang.`,
  'UpdateNotice.ContinueWithoutUpdating': `_Lanjutkan tanpa memperbarui`,
  'Cli.UpdatePrompt': `Perbarui sekarang? Sangat disarankan untuk memakai versi terbaru. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `Y`,
  'Cli.UpdateAnswerNo': `T`,
  'Cli.UpdateListsOnlyAfterDelete': `Versi baru akan memindai dan menampilkan daftar temuannya, tanpa menghapus apa pun. Untuk menghapus, jalankan /d lagi setelahnya.`,
  'Cli.UpdateListsOnlyAfterMove': `Versi baru akan memindai dan menampilkan daftar temuannya, tanpa memindahkan apa pun. Untuk memindahkan, jalankan /m lagi setelahnya.`,
  'Cli.UpdateRunningInstead': `Menjalankan {0} dengan InstallerClean {1} sebagai gantinya.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Sebelum memindai, alat ini memeriksa versi InstallerClean yang lebih baru,&#10;kecuali “Periksa pembaruan secara otomatis” dimatikan untuk akun yang&#10;menjalankannya. Jika jendelanya tampil di layar dan input maupun outputnya&#10;tidak dialihkan, alat ini bertanya sebelum memperbarui, dan memperbarui&#10;jika tidak ada yang menjawab dalam satu menit. Di tempat lain, misalnya&#10;tugas terjadwal yang diatur berjalan baik ada maupun tidak ada yang masuk,&#10;alat ini memperbarui tanpa bertanya. Tambahkan /noupdate untuk melewati&#10;pemeriksaan.`,
  'UpdateNotice.Scoop': `Salinan ini dipasang oleh Scoop. Untuk memperbaruinya, tutup InstallerClean lalu jalankan:`,
  'UpdateNotice.ScoopGlobal': `Salinan ini dipasang oleh Scoop untuk semua pengguna. Untuk memperbaruinya, tutup InstallerClean, buka terminal sebagai administrator, lalu jalankan:`,
  'UpdateNotice.CommandCopied': `Tersalin`,
  'UpdateNotice.CopyFailed': `Tidak dapat menyalinnya. Pilih perintahnya lalu salin sendiri.`,
  'Automation.UpdateNotice.CopyCommand': `Salin perintah`,
  'Automation.UpdateNotice.ScoopCommand': `Perintah pembaruan Scoop`,
  'Cli.UpdateInUse': `InstallerClean sedang digunakan, jadi tidak dapat memperbarui dirinya sekarang.`,
  'Error.FolderWillNotGiveFilesBack': `Anda bisa menyimpan file di {0}, tetapi tidak bisa membukanya lagi, jadi InstallerClean tidak akan memindahkan file ke sana.`,
  'UpdateNotice.NeedsNetFramework48': `Versi ini memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu buka InstallerClean untuk memperbarui.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} tidak dapat dipasang secara otomatis.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean tidak dapat memastikan apakah dirinya dipasang oleh program penyiapannya, jadi tidak dapat memperbarui dirinya sendiri.`,
  'UpdateNotice.DownloadNetFramework48': `Unduh .NET Framework 4.8 dari Microsoft`,
  'Automation.UpdateNotice.DownloadNetFramework48': `Unduh .NET Framework 4.8 dari Microsoft`,
  'Cli.UpdateNeedsNetFramework48': `Versi ini memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu jalankan InstallerClean lagi untuk memperbarui.`,
  'Cli.ReportPrompt': `Kirim laporan anonim dari proses ini? Disimpan di {0}. Ketik ? untuk melihat isinya. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `grafik di {0}`,
  'Cli.ReportIntro': `Laporan ini menambahkan hasil Anda ke {0}, yang menunjukkan berapa banyak ruang yang dikosongkan orang dengan InstallerClean. Laporan ini juga memuat detail teknis berikut untuk membantu saya menemukan bug:`,
  'Cli.ReportInFull': `Laporan lengkap dicetak di bawah ini.`,
  'Cli.ReportSent': `Laporan terkirim. Terima kasih.`,
  'Cli.ReportNotSent': `Laporan tidak dikirim.`,
  'Cli.ReportCouldNotBeSent': `Laporan tidak dapat dikirim. Laporan disimpan di {0}.`,
  'Cli.ReportWaiting': `Mengirim laporan yang tertunda sejak proses sebelumnya.`,
  'Cli.UpdateRunningNewer': `Menjalankan {0} dengan InstallerClean {1}. Versi ini akan menggantikan salinan ini setelah proses selesai.`,
  'Cli.UpdateNotRun': `Versi yang lebih baru tidak dapat dijalankan.`,
  'UpdateNotice.CheckingDownload': `Memeriksa unduhan...`,
  'Cli.MutexLostDelete': `Dihentikan setelah menghapus {0} dari {1} {2}: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 2 (sebagian).`,
  'Cli.MutexLostMove': `Dihentikan setelah memindahkan {0} dari {1} {2} ke {3}: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 2 (sebagian).`,
  'Cli.CoverLostNoWorkDelete': `Dihentikan sebelum menghapus file apa pun: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 75 (sementara).`,
  'Cli.CoverLostNoWorkMove': `Dihentikan sebelum memindahkan file apa pun: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 75 (sementara).`,
  'Cli.UpdateNoAnswer': `Tidak ada jawaban setelah satu menit, jadi InstallerClean memperbarui tanpa bertanya, seperti saat tidak ada orang yang dapat menjawab.`,
  'Cli.ReportNoAnswer': `Tidak ada jawaban setelah satu menit.`,
  'Startup.PlantedConfigRefusal': `InstallerClean tidak akan dimulai karena ada file bernama {0} di sebelahnya, dan InstallerClean tidak menyertakan file seperti itu. Hapus file itu, lalu buka InstallerClean lagi.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu buka InstallerClean lagi.`,
  'Cli.NeedsNetFramework48': `InstallerClean memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu jalankan InstallerClean lagi.`,
  'Window.Notices.Title': `Pemberitahuan pihak ketiga`,
  'About.Link.Notices': `Pemberitahuan pihak ketiga`,
  'Automation.About.Notices.HelpText': `Menampilkan lisensi font, ikon, dan kode yang disertakan dalam InstallerClean.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Cetak pemberitahuan pihak ketiga`,
  'Startup.NeedsWindows10Version1607': `InstallerClean memerlukan Windows 10 versi 1607 atau yang lebih baru, atau Windows 11.`,
  'Cli.ReportCancelledWhileSending': `Dibatalkan saat laporan dikirim. Laporan mungkin tetap sampai.`,
  'UpdateNotice.WhatsNew': `Yang\u00a0baru`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `Membuka rilis InstallerClean di github melalui browser Anda, mulai dari yang terbaru.`,
  'About.Link.WhatsNew': `Yang baru di versi ini`,
  'Automation.About.WhatsNew.HelpText': `Membuka halaman rilis versi ini di github melalui browser Anda.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer masih berjalan, seperti biasanya selama beberapa menit setelah sebuah program dipasang, diperbarui, atau dihapus, dan selama jendela penginstal masih dibiarkan terbuka. Sampai Windows Installer berhenti, InstallerClean tidak akan memindahkan atau menghapus apa pun. Tutup penginstal apa pun yang sedang Anda buka, tunggu beberapa menit, lalu tekan Pindai ulang.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Kesalahan: Windows Installer masih berjalan, seperti biasanya selama beberapa menit setelah sebuah program dipasang, diperbarui, atau dihapus, dan selama jendela penginstal masih dibiarkan terbuka. /m dan /d diblokir sampai Windows Installer berhenti. Coba lagi dalam beberapa menit.`,
  'Error.FileLeftInHand': `Satu file ({0}) berakhir di folder yang salah. Pada saat terakhir InstallerClean melihat bahwa file itu harus dibiarkan apa adanya, tetapi Windows tidak mengizinkannya mengembalikan file tersebut.\n\nFile itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean akan mencoba memindahkannya kembali pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Status.WaitingForInstaller': `Menunggu Windows Installer selesai...`,
  'Status.CheckingAgain': `Memeriksa ulang file yang tersisa...`,
  'Error.DeleteStoppedTitle': `Penghapusan dihentikan`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean berhenti karena catatan Windows Installer terus berubah selama InstallerClean memeriksa file, yang terjadi saat program sedang dipasang atau diperbarui. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean berhenti karena Windows tidak mengizinkannya memantau kunci registri tempat Windows Installer menyimpan catatannya, sehingga InstallerClean tidak bisa tahu apakah catatan itu berubah selama InstallerClean bekerja. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean tidak bisa membuat folder yang diperlukannya di dalam {InstallerFolder} (kesalahan Windows {0}), jadi tidak ada yang dipindahkan atau dihapus. Coba lagi. Kalau ini terus terjadi, mohon beri tahu saya lewat Laporkan masalah di Tentang, dengan menyertakan nomor kesalahannya.`,
  'Cli.WaitingForInstaller': `Menunggu Windows Installer selesai. InstallerClean akan melanjutkan sendiri setelah Windows Installer selesai.`,
  'Cli.CheckingAgain': `Memeriksa ulang file yang tersisa.`,
  'Cli.BatchEnded.WaitBoundReached': `Kesalahan: Windows Installer tetap sibuk selama 30 menit, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. Jalankan perintahnya lagi nanti untuk melanjutkan.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Kesalahan: catatan Windows Installer terus berubah selama InstallerClean memeriksa file, yang terjadi saat program sedang dipasang atau diperbarui, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. Coba lagi setelah pemasangan selesai.`,
  'Cli.BatchEnded.WatchUnavailable': `Kesalahan: Windows tidak mengizinkan InstallerClean memantau kunci registri tempat Windows Installer menyimpan catatannya, sehingga InstallerClean tidak bisa tahu apakah catatan itu berubah selama InstallerClean bekerja, dan InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Kesalahan: InstallerClean tidak bisa membuat folder yang diperlukannya di dalam {InstallerFolder} (kesalahan Windows {0}), jadi tidak ada yang dipindahkan atau dihapus.`,
  'Cli.BatchEnded.AccessRefused': `Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh.`,
  'Status.WaitingForUnfinishedInstall': `Menunggu pemasangan yang belum selesai. Kalau tidak ada yang sedang dipasang, batalkan lalu mulai ulang Windows.`,
  'Cli.ScanPutBack.Singular': `Dikembalikan ke {InstallerFolder}, tempat file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah.`,
  'Cli.ScanPutBack.Plural': `Dikembalikan ke {InstallerFolder}, tempat file-file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah.`,
  'Cli.PutBackPutBack.Singular': `Dikembalikan ke {InstallerFolder}, tempat file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah.`,
  'Cli.PutBackPutBack.Plural': `Dikembalikan ke {InstallerFolder}, tempat file-file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean perlu hak administrator untuk mengembalikan file ke {InstallerFolder}, dan saat ini tidak berjalan sebagai administrator, jadi tidak ada yang dikembalikan. Tidak ada yang diubah. Jalankan lagi dari prompt administrator.`,
  'Cli.PutBackTooManyArguments': `Kesalahan: argumen tambahan yang tidak terduga '{0}'. /putback tidak menerima argumen lain.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean tidak bisa selesai memeriksa folder miliknya sendiri, {0}, untuk mencari file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya, jadi mungkin masih ada yang berada di folder yang salah. File .msi atau .msp apa pun di sana seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya. InstallerClean akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Summary.LeftInHand.Singular': `Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana.\n\nFile itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Summary.LeftInHand.Plural': `{2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana.\n\nFile-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Cli.ScanLeftInHand.Singular': `Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Cli.ScanLeftInHand.Plural': `{2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Cli.PutBackLeftInHand.Singular': `Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Cli.PutBackLeftInHand.Plural': `{2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Cli.PutBackNoTurn': `Proses ini tidak mengembalikan apa pun: proses InstallerClean lain masih mengembalikan file ke {InstallerFolder} saat proses ini berhenti menunggunya.`,
  'Status.WaitingForAPutBack': `Menunggu InstallerClean selesai mengembalikan file dari proses Pindahkan atau Hapus sebelumnya...`,
  'Cli.WaitingForAPutBack': `Menunggu proses InstallerClean lain selesai mengembalikan file ke {InstallerFolder}...`,
  'Cli.ScanPutBackNoTurn': `Proses InstallerClean lain masih mengembalikan file ke {InstallerFolder}, jadi pemindaian ini dilanjutkan tanpa menunggunya selesai.`,
  'Error.FileKeptChanging.Singular': `File ini terus berubah selagi InstallerClean mengerjakannya, jadi dibiarkan di tempatnya. Coba lagi nanti.`,
  'Error.FileKeptChanging.Plural': `File-file ini terus berubah selagi InstallerClean mengerjakannya, jadi dibiarkan di tempatnya. Coba lagi nanti.`,
  'Error.SourceIsReparsePoint.Plural': `File-file ini disimpan dengan cara khusus yang tidak disentuh InstallerClean, jadi dibiarkan apa adanya.`,
  'Error.CandidateOutsideCache.Plural': `File-file ini tidak berada langsung di dalam folder Windows Installer, jadi dibiarkan apa adanya.`,
  'Completion.SpareCopy.Singular': `Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}\nFile aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan itu.`,
  'Completion.SpareCopy.Plural': `Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}\nFile-file aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan-salinan itu.`,
  'Cli.SpareCopy.Singular': `Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}. File aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan itu.`,
  'Cli.SpareCopy.Plural': `Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}. File-file aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan-salinan itu.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean tidak bisa memindahkan file ini, karena Windows tidak mengizinkannya menghapus salinan lamanya sendiri dari folder cadangan.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean tidak bisa memindahkan file-file ini, karena Windows tidak mengizinkannya menghapus salinan-salinan lamanya sendiri dari folder cadangan.`,
  'Completion.FollowUpNote': `Ini laporan susulan atas laporan pertama PC ini. Pada proses pertama itu, beberapa file harus dibiarkan apa adanya karena Windows Installer mungkin sedang sibuk atau punya pekerjaan yang menunggu mulai ulang. Laporan ini menunjukkan bagaimana proses hari ini berjalan, supaya saya bisa melihat apakah kali ini file-file itu bisa dibersihkan.`,
  'Completion.ReportPanel.FollowUp': `Berapa banyak file yang dibiarkan apa adanya pada proses pertama Anda, dan alasannya (hanya dalam laporan susulan yang jarang ada)`,
  'Cli.FollowUpReportPrompt': `Kirim laporan susulan anonim atas laporan pertama PC ini? Pada proses pertama itu, beberapa file harus dibiarkan apa adanya karena Windows Installer mungkin sedang sibuk atau punya pekerjaan yang menunggu mulai ulang. Laporan ini menunjukkan bagaimana proses hari ini berjalan. Disimpan di {0}. Ketik ? untuk melihat isinya. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean tidak bisa selesai memeriksa folder miliknya sendiri, {0}, untuk mencari file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya, jadi mungkin masih ada yang berada di folder yang salah. File .msi atau .msp apa pun di sana seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya. InstallerClean akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri.`,
  'Status.WaitingForInstallerService': `Menunggu Windows Installer berhenti...`,
  'Status.InstallerService.StillRunning': `Windows Installer masih berjalan di PC ini. Biasanya ia berhenti sendiri dalam beberapa menit, lalu InstallerClean melanjutkan.`,
  'Status.InstallerService.SetupWindow': `Kalau Windows Update sedang memasang pembaruan, biarkan sampai selesai. Kalau ada jendela pemasangan program yang terbuka, selesaikan pemasangannya atau tutup jendela itu.`,
  'Status.InstallerService.OrCancel': `Atau batalkan, lalu coba lagi nanti.`,
  'Status.WaitingSoFar': `Sudah menunggu: {0}`,
  'Cli.WaitingForInstallerService': `Menunggu Windows Installer berhenti. Biasanya ia berhenti sendiri dalam beberapa menit, lalu InstallerClean melanjutkan. Kalau Windows Update sedang memasang pembaruan, biarkan sampai selesai. Kalau ada jendela pemasangan program yang terbuka, selesaikan pemasangannya atau tutup jendela itu. Atau tekan Ctrl+C untuk membatalkan, lalu coba lagi nanti.`,
  'Cli.WaitingForUnfinishedInstall': `Menunggu pemasangan yang belum selesai. Kalau tidak ada yang sedang dipasang, tekan Ctrl+C lalu mulai ulang Windows.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean akan ditutup, diperbarui, lalu dibuka kembali dan memindai ulang.`,
  'Error.DestinationLinkRefused': `{0} mengarah ke {1} melalui tautan, dan Windows saat ini tidak mengizinkan InstallerClean memakai tautan seperti ini. Pilih {1} sebagai folder cadangan.`,
  'Error.DestinationLinkRefusedNoFolder': `{0} melewati sebuah tautan, dan Windows saat ini tidak mengizinkan InstallerClean memakai tautan seperti ini. Tutup InstallerClean, buka lagi lalu pilih foldernya lagi, atau pilih folder yang tidak berada di balik tautan.`,
  'Cli.DestinationLinkRefused': `Tidak bisa memakai {0} sebagai folder cadangan: folder itu mengarah ke {1} melalui tautan yang saat ini tidak diizinkan Windows untuk dipakai InstallerClean. Pakai {1} saja.`,
  'Cli.DestinationLinkRefusedNoFolder': `Tidak bisa memakai {0} sebagai folder cadangan: folder itu melewati tautan yang saat ini tidak diizinkan Windows untuk dipakai InstallerClean. Jalankan InstallerClean lagi, atau pakai folder yang tidak berada di balik tautan.`,
  'Status.SettingsNotRead': `InstallerClean tidak dapat membaca pengaturannya yang tersimpan kali ini, sehingga folder cadangan dan pilihan Anda yang lain tidak ditampilkan. Tutup InstallerClean lalu buka lagi untuk mengembalikannya.`,
  'Cli.CoverLostFailedDelete.Singular': `Dihentikan tanpa ada file yang dihapus: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. File yang tercantum di atas tidak bisa dihapus. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan).`,
  'Cli.CoverLostFailedDelete.Plural': `Dihentikan tanpa ada file yang dihapus: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. {0} file yang tercantum di atas tidak bisa dihapus. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan).`,
  'Cli.CoverLostFailedMove.Singular': `Dihentikan tanpa ada file yang dipindahkan: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. File yang tercantum di atas tidak bisa dipindahkan. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan).`,
  'Cli.CoverLostFailedMove.Plural': `Dihentikan tanpa ada file yang dipindahkan: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. {0} file yang tercantum di atas tidak bisa dipindahkan. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan).`,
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
