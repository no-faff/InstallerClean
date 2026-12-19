#!/usr/bin/env node
// Turkish (tr) satellite generator for InstallerClean. Copied from
// gen-strings-template.mjs; only OUT and the MAP values differ. Works FROM THE
// ENGLISH SOURCE (Strings.resx): replaces each key's inner <value>, strips the
// machine-contract Cli.EventLog* keys, keeps the human Cli keys, and
// self-verifies against the neutral. Output is LF, UTF-8. See the template for
// the whole of how the body works.
//
// Turkish plural rule (DisplayHelpers.CategoryFor, case "tr"): PluralCategory
// .Other at every count, because a noun stays singular after a numeral ("5
// dosya", never "5 dosyalar"). So there are NO .One/.Few/.Many override keys,
// and each Plural.* pair carries the same bare noun on both members.
//
// MAP escaping (template literals): \\ is one backslash (the paths), \n is a real
// newline (the multi-line values), {0}/{1} are .NET placeholders left verbatim,
// and &#10; is written literally where the neutral uses the XML entity.
import { readFileSync, writeFileSync } from 'node:fs';

const dir = 'src/InstallerClean.Core/Resources';
const BASE = `${dir}/Strings.resx`;            // English source (the "neutral")
const OUT = `${dir}/Strings.tr.resx`;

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

// Per-language keeps: empty for Turkish, which translates every translatable
// token (patch -> yama), so nothing beyond KEEP_ENGLISH stays English.
const ALSO_KEEP = [
  // The list separator Turkish uses is the one English uses. A punctuation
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
  // The size and elapsed unit suffixes. Turkish abbreviates them exactly as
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

// Satellite-only plural overrides: empty. Turkish takes PluralCategory.Other at
// every count, so the neutral's one/other pair covers every form the UI needs.
const OVERRIDES = {};

const MAP = {
  'Window.Main.Title': `InstallerClean`,
  'Window.About.Title': `Hakkında`,
  'Window.Registered.Title': `Olduğu gibi bırakılan dosyalar`,
  'Window.Orphaned.Title': `Silinmesi güvenli, gereksiz dosyalar`,
  // Section.Registered.Products and Automation.Section.Products are deliberately
  // not here. They left the neutral resx when the registered-files window stopped
  // having a products group of its own, so a value for either would be
  // regenerated into a key the app cannot use.
  'Section.Registered.Patches': `YAMALAR`,
  'Section.Registered.Details': `ÜRÜN AYRINTILARI`,
  'Section.Backup.Folder': `YEDEK KLASÖRÜ`,
  'Section.SayThanks': `TEŞEKKÜR ETMEK İÇİN`,
  'Field.Reason': `Neden`,
  'Field.Author': `Yazar`,
  'Field.Application': `Uygulama`,
  'Field.Title': `Başlık`,
  'Field.Subject': `Konu`,
  'Field.Keywords': `Anahtar sözcükler`,
  'Field.SigningCertificate': `İmzalama sertifikası`,
  'Field.FileSize': `Dosya boyutu`,
  'Field.Comment': `Açıklama`,
  'Field.ProductName': `Ürün adı`,
  'Field.File': `Dosya`,
  'Field.Size': `Boyut`,
  'Field.Patches': `Yamalar`,
  'Field.UnknownProductName': `(bilinmiyor)`,
  'Field.PatchesOnly': `(yalnızca yama)`,
  'Field.Missing': `eksik`,
  'Action.About': `_Hakkında`,
  'Action.Copy': `Kopyala`,
  'Action.Cut': `Kes`,
  'Action.Paste': `Yapıştır`,
  'Action.SelectAll': `Tümünü seç`,
  'Action.Browse': `_Göz at...`,
  'Action.Cancel': `_İptal`,
  'Action.CheckForUpdates': `Güncelleştirmeleri _denetle`,
  'Action.Close': `_Kapat`,
  'Action.DeletePermanently': `_Kalıcı olarak sil`,
  'Action.Done': `_Tamam`,
  'Action.Details': `Ayrıntılar`,
  'Action.LeaveATip': `_Bahşiş bırak`,
  'Action.Donate': `_Bahşiş bırak`,
  'Action.DonateSmall': `Bahşiş bırak`,
  'Action.LeaveStarOnGitHub': `GitHub'da _yıldız bırak`,
  'Action.Licence': `Apache 2.0 lisansı`,
  'Action.Move': `_Taşı`,
  'Action.BackupFolderPlaceholder': `Silmek yerine taşıyacaksanız klasörün yolu.`,
  'Action.Rescan': `_Yeniden tara`,
  'Automation.LeaveATip.About': `Bahşiş bırak`,
  'Automation.Donate': `Bahşiş bırak`,
  'Automation.DonateSmall': `Bahşiş bırak`,
  'Automation.CancelOperation': `İşlemi iptal et`,
  'Automation.CancelScan': `Taramayı iptal et`,
  'Automation.CancelStartupScan': `Başlangıç taramasını iptal et`,
  'Automation.Close': `Kapat`,
  'Automation.CloseWindow': `Pencereyi kapat`,
  'Automation.CloseResult': `Sonucu kapat ve ana pencereye dön`,
  'Automation.LeaveStarOnGitHub.About': `github'da yıldız bırak`,
  'Automation.Minimise': `Simge durumuna küçült`,
  'Automation.ConfirmDelete': `Kalıcı olarak sil, gereksiz dosyaları kaldırır. İptal, hiçbir şey silmeden kapatır.`,
  'Automation.ConfirmMove': `Taşı, gereksiz dosyaları seçilen hedef klasöre koyar. İptal, onları olduğu yerde bırakır.`,
  'Automation.SayThanks': `Teşekkür etmek için`,
  'Automation.CheckForUpdates': `Güncelleştirmeleri denetle`,
  'Automation.CheckForUpdates.HelpText': `github üzerindeki sürümler sayfasında daha yeni bir sürüm olup olmadığını denetler.`,
  'Automation.Licence.HelpText': `github.com üzerindeki lisans dosyasını tarayıcınızda açar.`,
  'Automation.Section.BackupFolder': `Yedek klasörü`,
  'Automation.Section.Patches': `Yamalar`,
  'Automation.Section.ProductDetails': `Ürün ayrıntıları`,
  'Automation.BackupFolder': `Yedek klasörü`,
  'Automation.OperationProgress': `İşlem ilerlemesi`,
  'Automation.RescanInstaller': `{InstallerFolder}'ı yeniden tara`,
  'Automation.ScanningProgress': `Tarama ilerlemesi`,
  'Automation.StartupScanProgress': `Başlangıç taraması ilerlemesi`,
  'Automation.ViewOrphanedFiles': `Ayrıntılar, gereksiz dosyalar`,
  'Automation.ViewOrphanedFiles.HelpText': `Temizlik için uygun.`,
  'Automation.ViewRegisteredFiles': `Ayrıntılar, olduğu gibi bırakılan dosyalar`,
  'Automation.ViewRegisteredFiles.HelpText': `Salt okunur envanter.`,
  'Automation.SortStatus.Ascending': `{0} ölçütüne göre artan sırada sıralandı`,
  'Automation.SortStatus.Descending': `{0} ölçütüne göre azalan sırada sıralandı`,
  'Automation.Scroll.ScanResults': `Tarama sonuçları`,
  'Automation.Scroll.ResultDetails': `Sonuç ayrıntıları`,
  'Automation.Scroll.FileDetails': `Dosya ayrıntıları`,
  'Automation.Scroll.DialogBody': `İletişim kutusu metni`,
  'Automation.ScanResultAnnouncement': `{0} ({1})`,
  'Automation.CompletionErrors': `İşlenemeyen dosyalar`,
  'Automation.RegisteredMissingSeeAlso': `Bu klasörü açıklar ve bir dosyanın nasıl kurtarılacağını README'de anlatır`,
  'Tooltip.LeaveATip.About': `Her bahşiş çok makbule geçer`,
  'Tooltip.CancellingPending': `İptal istendi. InstallerClean, geçerli adımın durabileceği bir noktaya gelmesini bekliyor. Yoğun G/Ç sırasında ya da bir MSI veritabanı çağrısında bu birkaç saniye sürebilir.`,
  'Tooltip.Close': `Kapat`,
  'Tooltip.LeaveStarOnGitHub.About': `Bir yıldız, başkalarının InstallerClean'i bulmasına yardımcı olur`,
  'Tooltip.Minimise': `Simge durumuna küçült`,
  'Tooltip.Move': `Gereksiz dosyaları yedek klasörüne taşır`,
  'Tooltip.MoveNeedsDestination': `Gereksiz dosyaları bir yedek klasörüne taşır. Klasörü hemen ardından seçeceksiniz.`,
  'Tooltip.Delete': `Gereksiz dosyaları kalıcı olarak siler. Her şeyin yolunda olduğuna kendiniz kanaat getirmek isterseniz onun yerine Taşı'yı kullanın.`,
  'Tooltip.SigningCertificate': `Gömülü Authenticode sertifikasındaki konu adı. Zincir doğrulaması yapılmadı.`,
  'Body.MainExplanation.Lead': `Aşağıdaki gereksiz dosyaların hepsi güvenle silinebilir.`,
  'Body.MainExplanation.Why': `Bunlar {InstallerFolder} içinde duruyor. InstallerClean, yüklü her programı Windows'a sorar: bir dosya, hiçbir program onu sahiplenmediğinde ({0}) ya da daha yeni bir yama onun yerine geçtiğinde ve hiçbir program ona geri dönemeyecek durumdayken ({1}) silinmesi güvenli dosyalar arasında listelenir.`,
  'Body.MainExplanation.Action': `Onları seçeceğiniz bir yedek klasörüne taşıyın, sonra programlarınızın hâlâ normal şekilde güncellendiğine ve kaldırıldığına kanaat getirdiğinizde o klasörü silin. Onları {InstallerFolder} içine geri koymak her şeyi eski haline getirir. Ya da şimdi kalıcı olarak silin.`,
  'Body.PendingReboot.MsiExecuteMutex': `Şu anda bir şey Windows Installer'ı kullanıyor, örneğin Windows Update ya da kurulmakta veya kaldırılmakta olan bir program. O sürerken Taşı ve Sil duraklatılır, böylece InstallerClean o bitene kadar {InstallerFolder} klasörüne dokunmaz. Sonra yeniden tarayın, ikisi de geri gelir.`,
  'Body.PendingReboot.MsiExecuteMutexAccessRefused': `Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden Taşı ve Sil duraklatıldı ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Windows yine reddederse, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadable': `InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, bu yüzden Taşı ve Sil duraklatıldı ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Yine denetleyemezse, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Body.PendingReboot.MsiExecuteMutexUnreadableWindowsError': `InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, çünkü Windows bir hata verdi: {0} (hata {1}). Taşı ve Sil duraklatıldı ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Yine denetleyemezse, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Body.PendingReboot.InstallerInProgress': `Windows Installer önceki bir kurulumu tamamlamadı, bu yüzden Taşı ve Sil duraklatıldı ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. Windows'u yeniden başlatın. Yeniden başlatmayı bekleyen bir kurulum, yeniden başlatmadan sonra devam eder ve InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Bu ileti yeniden görünürse, kurulmakta ya da kaldırılmakta olan programın kurulum programını tekrar çalıştırın, Windows Installer da tamamlamadığı kurulumun yaptığı değişiklikleri geri almayı önerecektir.`,
  'Body.PendingReboot.PendingRenameInCache': `Windows'un bir sonraki yeniden başlatmada {InstallerFolder} klasörüne uygulamak üzere beklettiği bir değişiklik var, bu yüzden Taşı ve Sil duraklatıldı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Body.NoFileSelected': `Ayrıntıları görmek için bir dosya seçin.`,
  'Body.NoProductSelected': `Ayrıntıları görmek için bir ürün seçin.`,
  'Body.NoMetadata': `Kullanılabilir meta veri yok.`,
  'Body.RegisteredMissingFromDisk': `Bu kurulum dosyası eksik. Şu anda bir sorun çıkarmıyor ve ait olduğu programı güncellemeye ya da kaldırmaya çalıştığınız güne kadar da çıkarmayacak. O adım o zaman başarısız olabilir, çünkü Windows bu dosyayı arar ve bulamaz.\n\nGeri koymak için, halihazırda sahip olduğunuz sürümün kurulum programına ihtiyacınız var; onu programın üreticisinden edinin. Daha yeni bir sürüm işe yaramaz: önce sizdekini kaldırması gerekir ve bu dosyaya ihtiyaç duyan tam da o adımdır. Önce kaldırmak da aynı nedenle işe yaramaz. Kurulum programını her zamanki gibi açmak da işe yaramaz. README'de işe yarayacak adımlar var. Bunların dosyayı geri getirmesi ve ayarlarınıza dokunmaması beklenir, ancak Microsoft bunu garanti etmez.`,
  'Body.RegisteredMissingFromDisk.SeeAlso': `README [bu klasörü açıklar] ve bir dosyanın nasıl kurtarılacağını Microsoft'un kendi sözleriyle anlatır.`,
  'Body.NoPatches': `(yok)`,
  'Reason.Orphaned': `Sahipsiz`,
  'Reason.Superseded': `Yerine geçilmiş`,
  'Reason.Obsoleted': `Geçersiz kılınmış`,
  'Status.Scanning': `Taranıyor...`,
  'Status.Cancelling': `İptal ediliyor...`,
  'Status.StartingScan': `Tarama başlatılıyor...`,
  'Status.QueryingApi': `Yüklü yazılımlar için Windows sorgulanıyor...`,
  'Status.ScanningCache': `Yükleyici önbellek klasörü taranıyor...`,
  'Status.CheckingRegistry': `Ek paketler için kayıt defteri denetleniyor...`,
  'Status.RegisteredPackagesFound': `Dosyalar yüklü programlarla eşleştiriliyor...`,
  'Status.CheckingRemaining': `Kalan dosyalar denetleniyor...`,
  'Status.ScanComplete': `Tarama tamamlandı ({0})`,
  'Status.FoundUnused': `Güvenle silebileceğiniz {0} {1} bulundu.`,
  'Status.PreparingDestination': `Hedef klasör hazırlanıyor...`,
  'Status.Moving': `Gereksiz dosyalar taşınıyor...`,
  'Status.Deleting': `Gereksiz dosyalar siliniyor...`,
  'Status.MoveCancelled.Partial': `Taşıma iptal edildi. {1} {2} içinden {0} tanesi işlendi.`,
  'Status.DeleteCancelled.Partial': `Silme iptal edildi. {1} {2} içinden {0} tanesi işlendi.`,
  'Status.MoveFailed': `{0}. Ayrıntılar {1} içinde.`,
  'Status.MoveFailed.NoLog': `{0}. Çökme günlüğü yazılamadı.`,
  'Status.DeleteFailed': `{0}. Ayrıntılar {1} içinde.`,
  'Status.DeleteFailed.NoLog': `{0}. Çökme günlüğü yazılamadı.`,
  'Status.ScanAccessDenied': `Erişim reddedildi. Windows taramayı reddetti.`,
  'Status.ScanStopped': `Tarama durduruldu.`,
  'Status.ScanCancelled': `Tarama iptal edildi.`,
  'Status.Ready': `Hazır`,
  'Status.ScanFailedDetails': `Tarama başarısız oldu ({0}). Ayrıntılar {1} içinde.`,
  'Status.ScanFailedDetails.NoLog': `Tarama başarısız oldu ({0}). Çökme günlüğü yazılamadı.`,
  'Completion.AllClean': `Her şey temiz`,
  'Completion.NothingToCleanUp': `{InstallerFolder} içinde temizlenecek bir şey yok`,
  'Completion.NothingToCleanUpReceipt': `{2} içinde {0} {1} tarandı`,
  'Completion.Freed': `{0} yer açıldı`,
  'Completion.Moved': `{0} taşındı`,
  // Heading for the outcome where the operation acted on no file at all, then
  // the failure count line beneath it: 0 = files that failed, 1 = files tried
  // (succeeded + failed). The count selecting the form is {0}; the noun belongs
  // to {1}, so treat the two independently.
  'Completion.NothingMoved': `Hiçbir dosya taşınmadı`,
  'Completion.NothingDeleted': `Hiçbir dosya silinmedi`,
  'Completion.FailedCount.Singular': `{0} dosya taşınamadı.`,
  'Completion.FailedCount.Plural': `{0} dosya taşınamadı.`,
  'Completion.FailedCountDelete.Singular': `{0} dosya silinemedi.`,
  'Completion.FailedCountDelete.Plural': `{0} dosya silinemedi.`,
  'Completion.MoveSummary.Singular': `{0} {1} şu konuma taşındı: {2}`,
  'Completion.MoveSummary.Plural': `{0} {1} şu konuma taşındı: {2}`,
  'Completion.PermanentDeleteSummary.Singular': `{0} {1} kalıcı olarak silindi`,
  'Completion.PermanentDeleteSummary.Plural': `{0} {1} kalıcı olarak silindi`,
  'Summary.RegisteredStillUsed.Singular': `{0} dosya olduğu gibi bırakıldı`,
  'Summary.RegisteredStillUsed.Plural': `{0} dosya olduğu gibi bırakıldı`,
  'Summary.OrphanedToCleanUp.Singular': `temizlenecek {0} gereksiz dosya`,
  'Summary.OrphanedToCleanUp.Plural': `temizlenecek {0} gereksiz dosya`,
  'Summary.MissingFromDisk.Singular': `Windows'ta {InstallerFolder} içinde bulunmayan {0} dosyaya ait bir kayıt var: {1}. Günlük kullanımda sorun çıkarmaz, ama o programın güncellenmesi ya da kaldırılması başarısız olabilir. Ne yapılacağını öğrenmek için Ayrıntılar'ı açın.`,
  'Summary.MissingFromDisk.Plural': `Windows'ta {InstallerFolder} içinde bulunmayan {0} dosyaya ait kayıtlar var: {1}. Günlük kullanımda sorun çıkarmaz, ama o programların güncellenmesi ya da kaldırılması başarısız olabilir. Ne yapılacağını öğrenmek için Ayrıntılar'ı açın.`,
  'Summary.MissingFromDisk.OtherPrograms.Singular': `{0} program daha`,
  'Summary.MissingFromDisk.OtherPrograms.Plural': `{0} program daha`,
  'Summary.MissingFromDisk.Unnamed.Singular': `kayıtlarda hiçbir program adı geçmeyen {0} dosya`,
  'Summary.MissingFromDisk.Unnamed.Plural': `kayıtlarda hiçbir program adı geçmeyen {0} dosya`,
  'Summary.OperationFiles': `{1} {2} içinden {0}`,
  'Summary.OrphanedWindow': `{0} gereksiz {1} ({2})`,
  'Summary.RegisteredWindow.Singular': `{0} dosya olduğu gibi bırakıldı ({1})`,
  'Summary.RegisteredWindow.Plural': `{0} dosya olduğu gibi bırakıldı ({1})`,
  'Confirm.MoveTitle': `{0} {1} ({2}) taşınsın mı?`,
  'Confirm.DeleteTitle': `{0} {1} ({2}) silinsin mi?`,
  'Error.AdminRequiredTitle': `Erişim reddedildi`,
  'Error.AdminRequiredBody': `Windows, InstallerClean'in erişimini reddetti, bu yüzden işlem durduruldu. Hiçbir şey kaldırılmadı.\n\nInstallerClean zaten yönetici olarak çalışıyordu, dolayısıyla onu yeniden öyle başlatmak işe yaramaz. Windows erişimi neyin reddettiği konusunda başka bir şey söylemiyor, bu yüzden denenecek belirli bir şey yok.`,
  'Error.StoppedTitle': `InstallerClean durdu`,
  'Error.ScanFailedTitle': `Tarama başarısız`,
  'Error.NothingRemoved': `Hiçbir şey kaldırılmadı.`,
  'Error.NothingOfferedNothingRemoved': `Hiçbir dosya silinmesi güvenli dosyalar arasında listelenmedi ve hiçbir şey kaldırılmadı.`,
  'Error.InstallerDbEmpty': `Bu bilgisayardaki Windows Installer kayıtlarının bazıları okunamadı, bu yüzden InstallerClean {InstallerFolder} içindeki hangi dosyaların hâlâ gerekli olduğunu bilemiyor ve durdu.`,
  'Error.MsiAccessDenied': `Windows Installer, InstallerClean'in yüklü olanları listelemesine izin vermedi. InstallerClean zaten yönetici olarak çalışıyordu, dolayısıyla onu yeniden yönetici olarak çalıştırmak bir şey değiştirmez. Bu liste olmadan önbellekteki hangi dosyaların hâlâ gerekli olduğunu güvenle söylemenin yolu yok, bu yüzden InstallerClean durdu.`,
  'Error.MsiNonSuccess': `Windows Installer, InstallerClean'e yüklü programların okunabilir bir listesini veremedi: {1} {2} okudu, sonra bir kayıt okunamaz döndü (hata kodu {0}). InstallerClean, yalnızca kısmen okunmuş bir listeyle çalışmak yerine durdu.`,
  'Error.InvalidDestinationTitle': `Geçersiz hedef`,
  'Error.DestinationWriteFailedTitle': `Bu yedek klasörü kullanılamadı`,
  'Error.MoveFailedTitle': `Taşıma başarısız`,
  'Error.DeleteFailedTitle': `Silme başarısız`,
  'Error.SettingNotSavedTitle': `Ayar kaydedilmedi`,
  'Error.SettingNotSavedBody': `Değişiklik kaydedilemedi. Bir sonraki açılışta InstallerClean önceki ayara dönecek.`,
  'Error.LanguageNotChangedBody': `InstallerClean ayarı kaydedemediği için dil değiştirilmedi.`,
  'Error.DestinationInsideInstaller': `Hedef, Windows Installer klasörünün içinde olamaz.`,
  'Error.DestinationInSystemFolder': `{0} hedefi bir Windows sistem klasörünün altına çözümleniyor. %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% ve %ProgramData% dışında bir yol seçin.`,
  'Error.NotEnoughSpaceTitle': `Yetersiz alan`,
  'Error.NotEnoughSpaceBody': `{0} konumunda yeterince yer yok\n\nGerekli: {1}\nKullanılabilir: {2}`,
  'Error.AccessDeniedDestination': `{0} konumuna yazma izniniz yok.
Kullanıcı profilinizdeki ya da sahibi olduğunuz bir sürücüdeki bir klasörü deneyin.`,
  'Error.PathTooLong': `{0} yolu Windows için çok uzun. Daha kısa bir yol seçin.`,
  'Error.DestinationMissing': `{0} klasörü yok ve oluşturulamadı. Sürücü harfini ya da ağ yolunu kontrol edin.`,
  'Error.IOWriteDestination': `Windows {0} konumuna yazamıyor.
Ayrıntılar {1} içinde.`,
  'Error.IOWriteDestination.NoLog': `Windows {0} konumuna yazamıyor. Çökme günlüğü yazılamadı.`,
  'Error.WriteDestination': `{0} konumuna yazılamıyor.
Ayrıntılar {1} içinde.`,
  'Error.WriteDestination.NoLog': `{0} konumuna yazılamıyor. Çökme günlüğü yazılamadı.`,
  'Error.MissingSourceFile': `Dosya artık yok.`,
  'Error.SourceIsReparsePoint.Singular': `Bu dosya, InstallerClean'in dokunmadığı özel bir biçimde saklanıyor, bu yüzden olduğu gibi bırakıldı.`,
  // Singular = the sentence for ONE file, which the CLI prints after "filename: ";
  // plural = the heading the completion overlay puts over a list of filenames.
  'Error.AccessDenied.Singular': `Windows, InstallerClean'e erişim izni vermedi, bu yüzden bu dosya yerinde bırakıldı.`,
  'Error.AccessDenied.Plural': `Windows, InstallerClean'e erişim izni vermedi, bu yüzden bu dosyalar yerinde bırakıldı.`,
  'Error.FileInUse.Singular': `Başka bir program bu dosyayı kullanıyor, bu yüzden yerinde bırakıldı. Daha sonra tekrar deneyin.`,
  'Error.FileInUse.Plural': `Başka bir program bu dosyaları kullanıyor, bu yüzden yerlerinde bırakıldılar. Daha sonra tekrar deneyin.`,
  'Error.IOFailure.Singular': `Bu dosyanın okunması ya da yazılması başarısız oldu, bu yüzden yerinde bırakıldı.`,
  'Error.IOFailure.Plural': `Bu dosyaların okunması ya da yazılması başarısız oldu, bu yüzden yerlerinde bırakıldılar.`,
  'Error.UnknownError.Singular': `Bu dosyada beklenmedik bir şeyler ters gitti, bu yüzden yerinde bırakıldı.`,
  'Error.UnknownError.Plural': `Bu dosyalarda beklenmedik bir şeyler ters gitti, bu yüzden yerlerinde bırakıldılar.`,
  'Error.MoveIntoInstaller': `Dosyaların Windows Installer klasörüne taşınması reddediliyor (hedef: {0}).`,
  'Error.DestinationNotFullyQualified': `Yedek klasörü, bir sürücü harfi ya da ağ paylaşımıyla başlayan, bir klasöre giden tam bir yol olmalıdır (örneğin D:\\Backup ya da \\\\sunucu\\backup). InstallerClean bunu kullanamaz: {0}`,
  'BrowserLaunch.FailedTitle': `Tarayıcınız açılamadı`,
  'UpdateCheck.Title': `Güncelleştirmeleri denetle`,
  'UpdateCheck.Status.Checking': `Denetleniyor...`,
  'UpdateCheck.Status.UpToDate': `Güncel.`,
  'UpdateCheck.Failed.NetworkUnavailable': `GitHub'a ulaşılamadı. İnternet bağlantınızı kontrol edip yeniden deneyin.`,
  'UpdateCheck.Failed.ServerError': `Güncelleştirme denetimi, GitHub'ın sürümler sayfası yerine bir hata aldı. Daha sonra yeniden deneyin ya da [sürümler sayfasını] tarayıcınızda açın.`,
  'UpdateCheck.Failed.ResponseParseError': `Güncelleştirme denetimi, GitHub'ın yanıtından hangi sürümün en yeni olduğunu anlayamadı. Daha sonra yeniden deneyin ya da [sürümler sayfasını] tarayıcınızda açın.`,
  'UpdateCheck.Failed.Timeout': `Denetim zaman aşımına uğradı. GitHub bağlantınız yavaş olabilir; yeniden deneyin.`,
  'UpdateCheck.Failed.Unknown': `Denetim bilinmeyen bir nedenle başarısız oldu. Bildirmeniz gerekirse ayrıntılar {0} içindedir.`,
  'BrowserLaunch.ClipboardOk': `Bağlantı panoda, yani kendiniz yapıştırabilirsiniz:&#10;&#10;{0}`,
  'BrowserLaunch.ClipboardFailed': `InstallerClean bağlantıyı panoya da kopyalayamadı, işte burada:&#10;&#10;{0}`,
  'Error.DestinationChangedMidBatch': `InstallerClean yedek klasörünü artık doğrulayamadı, bu yüzden durdu. {0} konumunu denetleyin, sonra Yeniden tara deyip tekrar deneyin.`,
  'Error.CannotWriteFolder': `{0} konumuna yazılamıyor.`,
  'Error.DestinationCollision': `'{0}' adlı bir dosya yedek klasöründe zaten var.`,
  'Startup.AlreadyRunningTitle': `InstallerClean`,
  'Startup.AlreadyRunningBody': `Zaten çalışıyor.`,
  'Startup.UnhandledTitle': `InstallerClean`,
  'Startup.UnhandledBody': `Beklenmeyen bir hata oluştu ve InstallerClean kapanmak zorunda.

{0}

Ayrıntılar şuraya yazıldı:
{1}`,
  'Startup.UnhandledBody.NoLog': `Beklenmeyen bir hata oluştu ve InstallerClean kapanmak zorunda.

{0}

Çökme günlüğü yazılamadı.`,
  'Startup.ErrorTitle': `Başlangıç hatası`,
  'Startup.FailedToStart': `Başlatılamadı ({0}). Ayrıntılar şuraya yazıldı:
{1}`,
  'Startup.FailedToStart.NoLog': `Başlatılamadı ({0}). Çökme günlüğü yazılamadı.`,
  'FilePicker.ChooseDestinationTitle': `Taşınan dosyalar için hedef klasörü seçin`,
  'Version.Display': `Sürüm {0}`,
  'Plural.File.Singular': `dosya`,
  'Plural.File.Plural': `dosya`,
  'Plural.Error.Singular': `hata`,
  'Plural.Error.Plural': `hata`,
  'Plural.Package.Singular': `paket`,
  'Plural.Package.Plural': `paket`,
  'Plural.Product.Singular': `ürün`,
  'Plural.Product.Plural': `ürün`,
  'Plural.Patch.Singular': `yama`,
  'Plural.Patch.Plural': `yama`,
  'Display.Size.TB': `{0} TB`,
  'Display.Size.GB': `{0} GB`,
  'Display.Size.MB': `{0} MB`,
  'Display.Size.KB': `{0} KB`,
  'Display.Size.B': `{0} B`,
  'Display.Elapsed.Ms': `{0:F0}ms`,
  'Display.Elapsed.S': `{0:F1}s`,
  'Display.ListSeparator': `, `,
  'Display.ListLastSeparator': ` ve `,
  'Display.SentenceSeparator': `. `,
  'Display.ElapsedLong.LessThanASecond': `bir saniyeden az`,
  'Display.ElapsedLong.Seconds': `{0:F1} saniye`,
  'CrashLog.PrivacyHeader': `# crash.log, InstallerClean'in yakalanmamış özel durumlarını tutar.\n# Yükseltilmiş yetkiyle, çerçevenin özel durum iletileri çalışan\n# oturumdaki dosya yollarını içerebilir (Windows Installer\n# sorgularının numaralandırdığı diğer kullanıcı profilleri dahil).\n# Güncelleme denetiminden ya da sonuç günlüğünün gönderiminden gelen\n# ağ hatası iletileri hedef URL'yi ve çözümlenen IP ya da proxy\n# adresini içerebilir. Okunamayan Windows Installer kayıtlarına dair\n# girdiler bir Windows hesabı SID'si (S-1-5-21-...) ve yüklü\n# yazılımın ürün kodlarını içerebilir.\n# Bu dosyayı herkese açık bir hata bildirimine eklemeden önce üç tür\n# bilgiyi de çıkarın.\n`,
  'Tooltip.ChangeLanguage': `Dili değiştir. Program yeniden başlatılacak.`,
  'Automation.ChangeLanguage': `Dili değiştir`,
  'Automation.ChangeLanguage.HelpText': `Program yeniden başlatılacak.`,
  'Cli.UnknownArgument': `Hata: bilinmeyen argüman '{0}'`,
  'Cli.Cancelling': `İptal ediliyor...`,
  'Cli.Cancelled': `İptal edildi.`,
  'Cli.GenericError': `Hata: beklenmeyen arıza ({0}). Ayrıntılar {1} konumuna yazıldı.`,
  'Cli.GenericError.NoLog': `Hata: beklenmeyen arıza ({0}). Çökme günlüğü yazılamadı.`,
  'Cli.ScanningInstaller': `{InstallerFolder} taranıyor...`,
  'Cli.FoundOrphans': `Temizlenecek {0} gereksiz {1} bulundu ({2}).`,
  'Cli.DeletingFiles': `{0} gereksiz {1} siliniyor...`,
  'Cli.DeletedFiles': `{0} gereksiz {1} kalıcı olarak silindi.`,
  'Cli.NoMoveDestination': `Hata: taşıma hedefi belirtilmedi. /m YOL kullanın. (GUI'de ayarlanan bir varsayılan, kullanıcıya özeldir ve zamanlanmış ya da hizmet hesabı çalıştırmaları için geçerli değildir.)`,
  'Cli.MoveDestinationInsideInstaller': `Hata: hedef, Windows Installer klasörünün içinde olamaz.`,
  'Cli.MoveDestinationRelative': `Hata: hedef, tam nitelenmiş bir yol olmalıdır. Alınan: {0}`,
  'Cli.MoveDestinationInSystemFolder': `Hata: {0} hedefi bir Windows sistem klasörünün altına çözümleniyor. %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% ve %ProgramData% dışında bir yol seçin.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutex': `Hata: şu anda bir şey Windows Installer'ı kullanıyor, örneğin Windows Update ya da kurulmakta veya kaldırılmakta olan bir program. O sürerken /m ve /d engellenir. O bittiğinde yeniden deneyin.`,
  'Cli.PendingRebootBlocked.InstallerInProgress': `Hata: Windows Installer önceki bir kurulumu tamamlamadı. /m ve /d engellendi, bu yüzden InstallerClean {InstallerFolder} klasörüne dokunmayacak. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın. Yeniden başlatmayı bekleyen bir kurulum, yeniden başlatmadan sonra devam eder. Bu ileti yeniden görünürse, kurulmakta ya da kaldırılmakta olan programın kurulum programını tekrar çalıştırın, Windows Installer da tamamlamadığı kurulumun yaptığı değişiklikleri geri almayı önerecektir.`,
  'Cli.PendingRebootBlocked.PendingRenameInCache': `Hata: Windows'un bir sonraki yeniden başlatmada {InstallerFolder} klasörüne uygulamak üzere beklettiği bir değişiklik var ({0}). /m ve /d engellendi. Windows'u yeniden başlatın, ardından yeniden deneyin.`,
  'Cli.MovingFiles': `{0} gereksiz {1} şuraya taşınıyor: {2}...`,
  'Cli.MovedFiles': `{0} gereksiz {1} taşındı.`,
  'Cli.MutexBlocked': `Başka bir InstallerClean işlemi tek örnek kilidini tutuyor (uygulama penceresi, başka bir komut satırı çalıştırması ya da InstallerClean'in kaldırma programı). Çıkış 75 (geçici); daha sonra yeniden denemek güvenli.`,
  'Cli.EventLogUnavailable': `Not: Olay Günlüğü'ne yazma başarısız oldu. Uygulama günlüğü izinlerini ya da Grup İlkesi'ni kontrol edin.`,
  'Cli.Help.Header': `InstallerClean - {InstallerFolder} temizliği`,
  'Cli.Help.Usage': `Kullanım:`,
  'Cli.Help.Help': `  installerclean-cli --help     Bu yardımı göster (/?, -h de kabul edilir)`,
  'Cli.Help.Version': `  installerclean-cli --version  Sürümü yazdır (-v de kabul edilir)`,
  'Cli.Help.ScanOnly': `  installerclean-cli /s         Yalnızca tara - gereksizleri listele`,
  'Cli.Help.Delete': `  installerclean-cli /d         Gereksiz dosyaları kalıcı olarak sil`,
  'Cli.Help.MoveDefault': `  installerclean-cli /m         Kayıtlı yedek klasörüne taşı`,
  'Cli.Help.MovePath': `  installerclean-cli /m YOL     Belirtilen yola taşı`,
  'Cli.Help.NoteLine1': `installerclean-cli bitene kadar komut istemini tutar, böylece bir betik&#10;ya da zamanlanmış görev onu bekleyebilir.`,
  'Cli.Help.ExitCodesHeader': `Çıkış kodları:`,
  'Cli.Help.ExitCodeOk': `  0   başarılı: isteneni yaptı`,
  'Cli.Help.ExitCodeError': `  1   hiçbir şey işlenmedi: çalıştırma başarısız oldu ya da reddedildi`,
  'Cli.Help.ExitCodePartial': `  2   kısmi: bir kısmı işlendi, bir kısmı işlenmedi (hata ya da Ctrl+C)`,
  'Cli.Help.ExitCodeTransient': `  75  geçici: geçici bir durum çalıştırmayı engelledi (iletiye bakın)`,
  'Cli.Help.ExitCodeCancelled': `  130 iptal edildi (Ctrl+C)`,
  'Body.NotScanned.Lead': `Henüz tarama yapılmadı.`,
  'Body.NotScanned.Why': `Hiçbir programın hâlâ ihtiyaç duymadığı yükleyici dosyaları için {InstallerFolder} klasörüne bakmak üzere Yeniden tara'ya basın.`,
  'Confirm.MoveSameDrive': `O klasör aynı sürücüde, bu yüzden siz onu silene kadar yer geri gelmez. Yeri hemen istiyorsanız başka bir sürücüde bir klasör seçin.`,
  'Error.ScanCorrelationFailed': `InstallerClean, Windows Installer kayıtlarını {InstallerFolder} içeriğiyle eşleştiremedi. Kayıtların işaret ettiklerinin neredeyse hiçbiri orada değil ve orada olanların neredeyse hiçbirinin adı hiçbir kayıtta geçmiyor, bu yüzden hiçbir dosyanın gereksiz olduğu gösterilemedi.`,
  'Error.CandidateOutsideCache.Singular': `Bu dosya doğrudan Windows Installer klasörünün içinde değil, bu yüzden olduğu gibi bırakıldı.`,
  'Completion.MoveCancelledSummary': `İptal etmeden önce {1} {2} içinden {0} tanesi {3} konumuna taşındı.`,
  'Completion.PermanentDeleteCancelledSummary': `İptal etmeden önce {1} {2} içinden {0} tanesi kalıcı olarak silindi.`,
  'Body.PendingReboot.Lead': `Bu dosyalar şu anda temizlenemez.`,
  'Cli.TooManyArguments': `Hata: beklenmeyen fazladan argüman '{0}'. Hedef klasörünüzün adında boşluk varsa tüm yolu tırnak içine alın: /m "D:\\My Backup"`,
  'Cli.Help.MoveScheduledNote': `Klasör kullanıcıya özeldir; zamanlanmış veya SYSTEM: /m YOL.`,
  'Error.ScanRecordsUnreadable': `InstallerClean, neyin hâlâ gerekli olduğundan emin olmaya yetecek kadar Windows Installer kaydını okuyamadı: yüklü programların listesi eksik döndü, aynı kayıtları doğrudan kayıt defterinden okumak da hatalarla karşılaştı. Bir dosya, yalnızca onu adlandıran kayıt okunamayanlardan biri olduğu için sahipsiz görünebilirdi, bu yüzden InstallerClean durdu.`,
  'Error.MsiEnumerationNeverEnded': `Windows Installer, yüklü programlar listesinin sonunu hiç bildirmedi: InstallerClean {2} {3} okudu, sonra {0} kayıttan sonra vazgeçti (son hata kodu {1}). Sonu gelmeyen bir listeye güvenilemez, bu yüzden InstallerClean durdu.`,
  'Error.MsiPatchEnumerationNeverEnded': `Windows Installer, bir programın yama listesinin sonunu hiç bildirmedi: InstallerClean {2} {3} okudu, sonra {0} kayıttan sonra vazgeçti (son hata kodu {1}). Sonu gelmeyen bir listeye güvenilemez, bu yüzden InstallerClean durdu.`,
  'Completion.DonateAsk': `Her bahşiş çok makbule geçer`,
  'About.Link.Guide': `Kılavuz ve SSS`,
  'About.Link.ReportProblem': `Sorun bildir`,
  'About.AutoUpdateCheck': `Güncelleştirmeleri otomatik olarak denetle`,
  'Automation.About.Guide.HelpText': `github üzerindeki readme'yi tarayıcınızda açar.`,
  'Automation.About.ReportProblem.HelpText': `github.com üzerindeki sorun izleyiciyi (Issues) tarayıcınızda açar.`,
  'Automation.AutoUpdateCheck.HelpText': `İşaretliyse InstallerClean, çalıştırdığınızda github üzerinde daha yeni bir sürüm olup olmadığını denetler.`,
  'Tooltip.MoveSameDrive': `Gereksiz dosyaları yedek klasörüne taşır. Klasör aynı sürücüde olduğu için, o klasörü silene kadar yeri geri kazanamazsınız.`,
  'Confirm.DeletePermanently.Singular': `Bu dosya kalıcı olarak silinecek. Bunu yapmak güvenlidir, ama bir yedek isterseniz onun yerine Taşı'yı kullanın.`,
  'Confirm.DeletePermanently.Plural': `Bu dosyalar kalıcı olarak silinecek. Bunu yapmak güvenlidir, ama bir yedek isterseniz onun yerine Taşı'yı kullanın.`,
  'Error.ScanCacheRootUnresolved': `InstallerClean, {InstallerFolder} klasörünün gerçek yolunu Windows'a çözdüremedi, bu yüzden hiçbir dosyanın onun içinde olduğu gösterilemedi ve hiçbiri silinmesi güvenli dosyalar arasında listelenmedi. Bu tarama, klasör temiz olduğu için değil, o denetim başarısız olduğu için hiçbir şey bulamadı.`,
  'Automation.Scroll.ProductDetails': `Ürün ayrıntıları`,
  'Body.PendingReboot.Other': `Windows Installer'ın bitmemiş bir işi var, bu yüzden Taşı ve Sil duraklatıldı ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. O sonuçlandığında yeniden tarayın, ikisi de geri gelir.`,
  'Cli.TooManyArgumentsNoPath': `Hata: beklenmeyen fazladan argüman '{0}'. /s ve /d başka argüman almaz ve her çalıştırmada yalnızca bir bayrak kullanılabilir.`,
  'Cli.MissingFromDisk.Singular': `Windows'ta {InstallerFolder} içinde bulunmayan {0} dosyaya ait bir kayıt var: {1}. Günlük kullanımda sorun çıkarmaz, ama o programın güncellenmesi ya da kaldırılması başarısız olabilir. Dosyayı geri koymak için, halihazırda sahip olduğunuz sürümün kurulum programına ihtiyacınız var; onu programın üreticisinden edinin. Daha yeni bir sürüm işe yaramaz: önce sizdekini kaldırması gerekir ve bu dosyaya ihtiyaç duyan tam da o adımdır. Önce kaldırmak da aynı nedenle işe yaramaz. Kurulum programını her zamanki gibi açmak işe yaramaz. .msi kurulum programı için yönetici olarak msiexec /fv "&lt;kurulum programının yolu&gt;" komutunu çalıştırın; .exe için programı çalıştırın ve sunuyorsa Onar'ı seçin. Bunun dosyayı geri getirmesi ve ayarlarınıza dokunmaması beklenir, ancak Microsoft bunu garanti etmez.`,
  'Cli.MissingFromDisk.Plural': `Windows'ta {InstallerFolder} içinde bulunmayan {0} dosyaya ait kayıtlar var: {1}. Günlük kullanımda sorun çıkarmaz, ama o programların güncellenmesi ya da kaldırılması başarısız olabilir. Bir dosyayı geri koymak için, o programın halihazırda sahip olduğunuz sürümünün kurulum programına ihtiyacınız var; onu programın üreticisinden edinin. Daha yeni bir sürüm işe yaramaz: önce sizdekini kaldırması gerekir ve o dosyaya ihtiyaç duyan tam da o adımdır. Önce kaldırmak da aynı nedenle işe yaramaz. Kurulum programını her zamanki gibi açmak işe yaramaz. .msi kurulum programı için yönetici olarak msiexec /fv "&lt;kurulum programının yolu&gt;" komutunu çalıştırın; .exe için programı çalıştırın ve sunuyorsa Onar'ı seçin. Bunun dosyayı geri getirmesi ve ayarlarınıza dokunmaması beklenir, ancak Microsoft bunu garanti etmez.`,
  'Cli.MoveNotEnoughSpace': `Hata: {0} konumunda yeterli alan yok. Bu dosyaların taşınması {1} gerektiriyor, kullanılabilir alan {2}. Hiçbir şey taşınmadı.`,
  'Cli.PendingRebootBlocked.Other': `Hata: Windows Installer'ın bitmemiş bir işi var, bu yüzden /m ve /d engellendi ve InstallerClean {InstallerFolder} klasörüne dokunmayacak. O sonuçlandığında yeniden deneyin.`,
  'Cli.ScanSignal.Busy': `Tarama başladığında Windows Installer meşguldü, örneğin Windows Update ya da kurulmakta veya kaldırılmakta olan bir programla, bu yüzden InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. O bittiğinde komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.Suspended': `Tarama başladığında Windows Installer önceki bir kurulumu henüz tamamlamamıştı, bu yüzden InstallerClean, o kurulum tamamlanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın. Yeniden başlatmayı bekleyen bir kurulum, yeniden başlatmadan sonra devam eder. Bu ileti yeniden görünürse, kurulmakta ya da kaldırılmakta olan programın kurulum programını tekrar çalıştırın, Windows Installer da tamamlamadığı kurulumun yaptığı değişiklikleri geri almayı önerecektir.`,
  'Cli.ScanSignal.RenameInCache': `Tarama başladığında Windows'un bir sonraki yeniden başlatmada {InstallerFolder} klasörüne uygulamak üzere beklettiği bir değişiklik vardı, bu yüzden InstallerClean, bu değişiklik uygulanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.RenameUnresolved': `Tarama başladığında Windows'un bir sonraki yeniden başlatmayı bekleyen bir dosya değişikliği vardı ve InstallerClean bunun hangi dosyaları etkilediğini bilemedi, bu yüzden bu değişiklik uygulanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.AccessRefused': `Tarama başladığında Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.RegistryUnreadable': `Tarama başladığında InstallerClean denetlediği bir Windows ayarını okuyamadı, bu yüzden Windows Installer'ın meşgul olup olmadığını ya da yeniden başlatma bekleyen bir işi olup olmadığını anlayamadı. InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.LockUnreadable': `Tarama başladığında InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, bu yüzden Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.LockUnreadableWindowsError': `Tarama başladığında InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi. Windows bir hata verdi: {0} (hata {1}). InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın, ardından komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.Other': `Tarama başladığında Windows Installer'ın bitmemiş bir işi vardı, bu yüzden InstallerClean, o iş bitene kadar denetleyemediği dosyaları olduğu gibi bıraktı. O bittiğinde komutu yeniden çalıştırın.`,
  'Cli.ScanSignal.ClockSetBack': `Tarama sürerken bu bilgisayarın saati geri gitti ya da geri kaldı, bu yüzden InstallerClean, az önce eklenmiş ya da değiştirilmiş olup olmadığını anlayamadığı dosyaları olduğu gibi bıraktı. Komutu yeniden çalıştırın.`,
  'Cli.FoundNoOrphans': `Gereksiz dosya tespit edilmedi.`,
  'Cli.DestinationChangedMidBatch': `InstallerClean yedek klasörünü artık doğrulayamadı, bu yüzden durdu. {0} konumunu denetleyin, sonra komutu yeniden çalıştırın.`,
  'Cli.Help.Summary': `Yüklü hiçbir programın artık gerek duymadığı .msi/.msp dosyalarını siler.`,
  'Cli.Help.Elevation': `Yönetici komut istemi gerektirir; aksi halde tarama yapmaz.`,
  'Error.ScanNoRegisteredFileInFolder': `InstallerClean, Windows Installer kayıtlarını {InstallerFolder} içeriğiyle eşleştiremedi. Klasörde dosyalar var, ama tek bir kayıt bile içindeki hiçbir şeye işaret etmiyor, bu yüzden hiçbir dosyanın gereksiz olduğu gösterilemedi.`,
  'Error.ScanInstallerFolderElsewhere': `InstallerClean bu bilgisayarda {InstallerFolder} klasörünü tarayamıyor. Windows bu klasörü {0} olarak bildiriyor ve InstallerClean yalnızca, Windows'un klasörün kendi yolunda bildirdiği bir Installer klasörünü tarar.`,
  'Completion.NothingOffered': `Hiçbir dosya silinemez`,
  'Completion.HeldBack.Singular': `{0} dosya olduğu gibi bırakıldı. Tarama onu silinmesi güvenli dosyalar arasında listeledi, ancak taşıma ya da silme öncesindeki nihai denetim bunu doğrulayamadı.`,
  'Completion.HeldBack.Plural': `{0} dosya olduğu gibi bırakıldı. Tarama bunları silinmesi güvenli dosyalar arasında listeledi, ancak taşıma ya da silme öncesindeki nihai denetim bunu doğrulayamadı.`,
  'Body.PendingReboot.PendingRenameUnresolved': `Windows'un bir sonraki yeniden başlatmayı bekleyen bir dosya değişikliği var ve InstallerClean bunun hangi dosyaları etkilediğini bilemiyor, bu yüzden bunların {InstallerFolder} içinde olmadığını dışlayamıyor. Taşı ve Sil duraklatıldı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Completion.MoveRestoreHint': `Her şeyin yolunda olduğuna kanaat getirdiğinizde o klasörü silin.`,
  'Completion.MoveRestoreHintSameDrive': `Her şeyin yolunda olduğuna kanaat getirdiğinizde o klasörü silin. Yeri ancak o zaman gerçekten geri kazanırsınız.`,
  'Confirm.MoveDestination.Singular': `Bu dosya şuraya taşınacak:`,
  'Confirm.MoveDestination.Plural': `Bu dosyalar şuraya taşınacak:`,
  'Cli.PendingRebootBlocked.PendingRenameUnresolved': `Hata: Windows'un bir sonraki yeniden başlatmayı bekleyen bir dosya değişikliği var ve InstallerClean bunun hangi dosyaları etkilediğini bilemiyor, bu yüzden bunların {InstallerFolder} içinde olmadığını dışlayamıyor. /m ve /d engellendi. Windows'u yeniden başlatın, ardından yeniden deneyin.`,
  'Cli.MoveRestoreHint': `Programlarınızın hâlâ normal şekilde güncellendiğini ve kaldırıldığını doğrulayın, sonra {0} klasörünü silin.`,
  'Error.ScanStoppedDetails': `Bu ayrıca {0} içine kaydedilir.`,
  'Body.PendingReboot.RegistryCheckUnreadable': `InstallerClean, {InstallerFolder} klasörüne dokunmadan önce denetlediği Windows ayarlarından birini okuyamadı, bu yüzden Windows Installer'ın meşgul olup olmadığını ya da yeniden başlatma bekleyen bir işi olup olmadığını bilemiyor. Taşı ve Sil duraklatıldı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Ayar yine okunamıyorsa, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Cli.InstallerLockAccessRefused': `Hata: Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden işlem sürerken bir dosyanın gerekli hale gelmesini dışlayamadı. Hiçbir şey silinmedi.`,
  'Cli.MoveCancelledRestoreHint': `Geri almak kolay. Onları {0} konumundan {InstallerFolder} klasörüne geri taşıyın, her şey eskisi gibi olur.`,
  'Cli.MoveInstallerLockAccessRefused': `Hata: Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden işlem sürerken bir dosyanın gerekli hale gelmesini dışlayamadı. Hiçbir şey taşınmadı.`,
  'Cli.PendingRebootBlocked.RegistryCheckUnreadable': `Hata: InstallerClean, {InstallerFolder} klasörüne dokunmadan önce denetlediği kayıt defteri değerlerinden birini okuyamadı, bu yüzden Windows Installer'ın meşgul olup olmadığını ya da yeniden başlatma bekleyen bir işi olup olmadığını bilemiyor. /m ve /d engellendi. Windows'u yeniden başlatın ve tekrar deneyin. Okuma yine başarısız olursa, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadable': `Hata: InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, bu yüzden süren bir kurulumu dışlayamıyor. /m ve /d engellendi. Windows'u yeniden başlatın ve tekrar deneyin. Denetim yine başarısız olursa, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Cli.PendingRebootBlocked.MsiExecuteMutexUnreadableWindowsError': `Hata: InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, çünkü Windows bir hata verdi: {0} (hata {1}); bu yüzden süren bir kurulumu dışlayamıyor. /m ve /d engellendi. Windows'u yeniden başlatın ve tekrar deneyin. Denetim yine başarısız olursa, burası InstallerClean'in temizleyebileceği bir makine değil.`,
  'Completion.MoveCancelledRestoreHint': `Geri almak kolay. Onları {InstallerFolder} klasörüne geri taşıyın, her şey eskisi gibi olur.`,
  'Error.MoveStoppedTitle': `Taşıma durduruldu`,
  'Field.NoNamedProduct': `(program yok)`,
  'Summary.RegisteredWindow.Missing.Plural': `{0} eksik`,
  'Summary.RegisteredWindow.Missing.Singular': `{0} eksik`,
  'UpdateCheck.Failed.Unknown.NoLog': `Denetim bilinmeyen bir nedenle başarısız oldu. Çökme günlüğü yazılamadı.`,
  'Startup.AdminRightsNeededTitle': `Yönetici hakları gerekli`,
  'Startup.AdminRightsNeededBody': `InstallerClean'in bu bilgisayarda yüklü her programı görebilmesi için yönetici hakları gerekir; şu anda yönetici olarak çalışmıyor, bu yüzden tarama yapmayacak. Hiçbir şey değiştirilmedi.\n\nInstallerClean'i yönetici olarak yeniden çalıştırın.`,
  'Cli.AdminRightsNeeded': `InstallerClean'in bu bilgisayarda yüklü her programı görebilmesi için yönetici hakları gerekir; şu anda yönetici olarak çalışmıyor, bu yüzden tarama yapmayacak. Hiçbir şey değiştirilmedi. Bir yönetici komut isteminden yeniden çalıştırın.`,
  'Error.ScanInstallerFolderNotFound': `Windows, {InstallerFolder} klasörünün bu bilgisayarda bulunmadığını bildiriyor, bu yüzden InstallerClean durdu.`,
  'Error.ScanInstallerFolderListFailed': `InstallerClean, {InstallerFolder} klasöründeki dosyaları listelemeye çalışırken Windows bir hata bildirdi, bu yüzden InstallerClean tam bir liste alamadı ve durdu.`,
  'Body.RescanNotFinished.Lead': `Bir sonraki taramaya kadar gösterilecek bir şey yok.`,
  'Body.RescanNotFinished.Why': `Taşı veya Sil'den sonra çalışan tarama tamamlanmadı, bu yüzden gösterilecek bir liste yok. {InstallerFolder} klasörünü yeniden taramak için Yeniden tara'ya basın.`,
  'Body.RescanNotFinished.Recorded': `Taramayı durduran neden {0} içine kaydedildi.`,
  'Status.MatchingCount': `{1} içinden {0}`,
  'Status.WaitingForDrive': `{0} sürücüsünden yanıt bekleniyor...`,
  'Status.WaitingForPath': `{0} konumundan yanıt bekleniyor...`,
  'Action.StopWaiting': `_Beklemeden devam et`,
  'Automation.StopWaitingForDrive': `Beklemeden devam et, {0} sürücüsü`,
  'Automation.StopWaitingForPath': `Beklemeden devam et, {0}`,
  'Status.StopWaitingLeavesAlone': `InstallerClean'in o olmadan denetleyemediği her dosya olduğu gibi bırakılacak.`,
  'Automation.WaitingLineWithStopKey': `{0} Beklemeden devam etmek için Alt+{1} tuşlarına basın. {2}`,
  'Summary.SourceGivenUp.Drive': `InstallerClean {0} sürücüsünü beklemeyi kesti, bu yüzden o sürücü olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Yeniden normal yanıt vermeye başladığında Yeniden tara'ya basın.`,
  'Summary.SourceGivenUp.Path': `InstallerClean {0} konumunu beklemeyi kesti, bu yüzden o konum olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Yeniden normal yanıt vermeye başladığında Yeniden tara'ya basın.`,
  'Summary.SourcesGivenUp': `InstallerClean birden fazla sürücüyü veya paylaşımı ({0}) beklemeyi kesti, bu yüzden bunlar olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Yeniden normal yanıt vermeye başladıklarında Yeniden tara'ya basın.`,
  'Summary.ScanSignal.Busy': `Tarama başladığında Windows Installer meşguldü, örneğin Windows Update ya da kurulmakta veya kaldırılmakta olan bir programla, bu yüzden InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. O bittiğinde Yeniden tara'ya basın.`,
  'Summary.ScanSignal.Suspended': `Tarama başladığında Windows Installer önceki bir kurulumu henüz tamamlamamıştı, bu yüzden InstallerClean, o kurulum tamamlanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. Yeniden başlatmayı bekleyen bir kurulum, yeniden başlatmadan sonra devam eder ve InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek. Bu ileti yeniden görünürse, kurulmakta ya da kaldırılmakta olan programın kurulum programını tekrar çalıştırın, Windows Installer da tamamlamadığı kurulumun yaptığı değişiklikleri geri almayı önerecektir.`,
  'Summary.ScanSignal.RenameInCache': `Tarama başladığında Windows'un bir sonraki yeniden başlatmada {InstallerFolder} klasörüne uygulamak üzere beklettiği bir değişiklik vardı, bu yüzden InstallerClean, bu değişiklik uygulanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.RenameUnresolved': `Tarama başladığında Windows'un bir sonraki yeniden başlatmayı bekleyen bir dosya değişikliği vardı ve InstallerClean bunun hangi dosyaları etkilediğini bilemedi, bu yüzden bu değişiklik uygulanana kadar denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.AccessRefused': `Tarama başladığında Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.RegistryUnreadable': `Tarama başladığında InstallerClean denetlediği bir Windows ayarını okuyamadı, bu yüzden Windows Installer'ın meşgul olup olmadığını ya da yeniden başlatma bekleyen bir işi olup olmadığını anlayamadı. InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.LockUnreadable': `Tarama başladığında InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi, bu yüzden Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.LockUnreadableWindowsError': `Tarama başladığında InstallerClean, Windows Installer'ın meşgul olup olmadığını denetleyemedi. Windows bir hata verdi: {0} (hata {1}). InstallerClean, Windows Installer meşgulken denetleyemediği dosyaları olduğu gibi bıraktı. Windows'u yeniden başlatın. InstallerClean, bir dahaki sefere açtığınızda yeniden denetleyecek.`,
  'Summary.ScanSignal.Other': `Tarama başladığında Windows Installer'ın bitmemiş bir işi vardı, bu yüzden InstallerClean, o iş bitene kadar denetleyemediği dosyaları olduğu gibi bıraktı. O bittiğinde Yeniden tara'ya basın.`,
  'Summary.ScanSignal.ClockSetBack': `Tarama sürerken bu bilgisayarın saati geri gitti ya da geri kaldı, bu yüzden InstallerClean, az önce eklenmiş ya da değiştirilmiş olup olmadığını anlayamadığı dosyaları olduğu gibi bıraktı. Yeniden tara'ya basın.`,
  'Display.DriveName': `{0} sürücüsü`,
  'Cli.SourceGivenUp.Drive': `InstallerClean {0} sürücüsünü beklemeyi kesti, bu yüzden o sürücü olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Tekrar normal yanıt vermeye başladığında komutu yeniden çalıştırın.`,
  'Cli.SourceGivenUp.Path': `InstallerClean {0} konumunu beklemeyi kesti, bu yüzden o konum olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Tekrar normal yanıt vermeye başladığında komutu yeniden çalıştırın.`,
  'Cli.SourcesGivenUp': `InstallerClean birden fazla sürücüyü veya paylaşımı ({0}) beklemeyi kesti, bu yüzden bunlar olmadan denetleyemediği her dosyayı olduğu gibi bıraktı. Tekrar normal yanıt vermeye başladıklarında komutu yeniden çalıştırın.`,
  'Action.CloseWithoutDonating': `Bahşiş bırakmadan _kapat`,
  'Tooltip.Donate': `Aslında InstallerClean için ücret almam gerekirdi, çünkü çok büyük bir emek harcandı; ama olabildiğince çok kişiye yardımcı olsun diye ücretsiz kalmasını istiyorum. Bağışınız tüm bu emeğe değmesini sağlıyor ve çok makbule geçiyor.`,
  'Cli.DonateAsk': `InstallerClean ücretsizdir. İşinize yaradıysa bir bahşiş çok makbule geçer: {0}`,
  'Completion.SendReport': `_Anonim rapor gönder`,
  'Completion.ReportPanel.Intro': `Rapor, sonucunuzu GitHub'daki [bu grafiğe] ekler; bu grafik, insanların InstallerClean ile ne kadar yer açtığını gösterir. Ayrıca hataları fark etmeme yardımcı olacak şu teknik ayrıntıları da içerir:`,
  'Completion.ReportPanel.Freed': `Ne kadar yer açıldığı ve kaç dosyanın taşındığı ya da silindiği`,
  'Completion.ReportPanel.Durations': `Taramanın ne kadar sürdüğü, Taşı ya da Sil işleminin ne kadar sürdüğü ve tamamlanıp tamamlanmadığı`,
  'Completion.ReportPanel.LeftAlone': `Kaç dosyanın olduğu gibi bırakıldığı ve neden`,
  'Completion.ReportPanel.Windows': `Hangi Windows'u kullandığınız ve hangi dile ayarlandığı, ayrıca InstallerClean'in hangi sürümünü çalıştırdığınız`,
  'Completion.ReportPanel.Errors': `Ters giden her şey`,
  'Completion.ReportPanel.ReportId': `Rapor birden fazla kez gönderilirse yalnızca bir kez sayılması için bu rapora özel oluşturulan rastgele bir kod`,
  'Completion.ReportPanel.Closing': `Bu kod dışında, bunların her biri bir sayı ya da etikettir. Raporda hiçbir şey sizi, bilgisayarınızı, dosyalarınızı veya programlarınızı tanımlamaz ve IP adresinizi asla görmem.`,
  'Automation.ReportInfo': `Raporun içeriği`,
  'Automation.Scroll.ReportContents': `Raporun içeriği`,
  'Completion.ReportPanel.SeeReport': `Tam olarak neyin gönderildiğini gör`,
  'Window.Report.Title': `Anonim rapor`,
  'Window.Report.Unreadable': `InstallerClean raporu okuyamadı.`,
  'Automation.Scroll.Waiting': `Bir sürücü veya paylaşım bekleniyor`,
  'Completion.RecentChange.Singular': `Bir dosya ({2}), Windows'a göre tarama başladıktan sonra değiştiği için olduğu gibi bırakıldı. Bir şey kuruluyor ya da güncelleniyorduysa, bittiğinde yeniden tarayın.`,
  'Completion.RecentChange.Plural': `{0} {1} ({2}), Windows'a göre tarama başladıktan sonra değiştikleri için olduğu gibi bırakıldı. Bir şey kuruluyor ya da güncelleniyorduysa, bittiğinde yeniden tarayın.`,
  'UpdateNotice.Available': `InstallerClean {0} sürümü mevcut. Sizdeki sürüm {1}.`,
  'UpdateNotice.Download': `GitHub'dan indirin`,
  'Automation.UpdateNotice.Download': `github'dan indirin`,
  'UpdateNotice.Recommended': `En son sürümü kullanmanız önemle tavsiye edilir.`,
  'UpdateNotice.UpdateNow': `Şimdi güncelle`,
  'UpdateNotice.Downloading': `InstallerClean {0} indiriliyor...`,
  'UpdateNotice.DownloadFailed': `Güncelleştirme indirilemedi.`,
  'UpdateNotice.InstallFailed': `Güncelleştirme yüklenemedi.`,
  'UpdateNotice.ContinueWithoutUpdating': `Güncellemeden _devam et`,
  'Cli.UpdatePrompt': `Şimdi güncellensin mi? En son sürümü kullanmanız önemle tavsiye edilir. [{0}/{1}]`,
  'Cli.UpdateAnswerYes': `E`,
  'Cli.UpdateAnswerNo': `H`,
  'Cli.UpdateListsOnlyAfterDelete': `Yeni sürüm tarayıp bulduklarını listeleyecek, hiçbir şeyi silmeyecek. Silmek için ardından /d komutunu yeniden çalıştırın.`,
  'Cli.UpdateListsOnlyAfterMove': `Yeni sürüm tarayıp bulduklarını listeleyecek, hiçbir şeyi taşımayacak. Taşımak için ardından /m komutunu yeniden çalıştırın.`,
  'Cli.UpdateRunningInstead': `Bunun yerine {0} komutu InstallerClean {1} ile çalıştırılıyor.`,
  'Cli.UpdateDownloadLink': `{0}: {1}`,
  'Cli.Help.UpdateNote': `Taramadan önce InstallerClean'in daha yeni bir sürümü olup olmadığını&#10;denetler; ancak çalıştığı hesapta “Güncelleştirmeleri otomatik olarak&#10;denetle” seçeneği kapalıysa denetlemez. Penceresi ekrandaysa ve girdisi&#10;ile çıktısı yönlendirilmemişse, güncellemeden önce sorar ve bir dakika&#10;içinde kimse yanıtlamazsa güncellenir. Başka her durumda, örneğin biri&#10;oturum açmış olsa da olmasa da çalışacak şekilde ayarlanmış zamanlanmış&#10;bir görevde, sormadan güncellenir. Denetimi atlamak için /noupdate&#10;ekleyin.`,
  'UpdateNotice.Scoop': `Bu kopya Scoop ile yüklendi. Güncellemek için InstallerClean'i kapatıp şunu çalıştırın:`,
  'UpdateNotice.ScoopGlobal': `Bu kopya Scoop ile tüm kullanıcılar için yüklendi. Güncellemek için InstallerClean'i kapatın, yönetici olarak bir terminal açın ve şunu çalıştırın:`,
  'UpdateNotice.CommandCopied': `Kopyalandı`,
  'UpdateNotice.CopyFailed': `Kopyalanamadı. Komutu seçip kendiniz kopyalayın.`,
  'Automation.UpdateNotice.CopyCommand': `Komutu kopyala`,
  'Automation.UpdateNotice.ScoopCommand': `Scoop güncelleme komutu`,
  'Cli.UpdateInUse': `InstallerClean kullanımda olduğu için şu anda kendini güncelleyemiyor.`,
  'Error.FolderWillNotGiveFilesBack': `{0} konumuna dosya kaydedebilirsiniz ama onları yeniden açamazsınız, bu yüzden InstallerClean oraya dosya taşımaz.`,
  'UpdateNotice.NeedsNetFramework48': `Bu sürüm .NET Framework 4.8 gerektiriyor. Microsoft'tan yükleyin, bilgisayarı yeniden başlatın, ardından güncellemek için InstallerClean'i açın.`,
  'UpdateNotice.CannotInstallAutomatically': `InstallerClean {0} otomatik olarak yüklenemiyor.`,
  'UpdateNotice.CopyCannotTell': `InstallerClean kendi kurulum programıyla yüklenip yüklenmediğini anlayamadığı için kendini güncelleyemiyor.`,
  'UpdateNotice.DownloadNetFramework48': `.NET Framework 4.8'i Microsoft'tan indirin`,
  'Automation.UpdateNotice.DownloadNetFramework48': `.NET Framework 4.8'i Microsoft'tan indirin`,
  'Cli.UpdateNeedsNetFramework48': `Bu sürüm .NET Framework 4.8 gerektiriyor. Microsoft'tan yükleyin, bilgisayarı yeniden başlatın, ardından güncellemek için InstallerClean'i yeniden çalıştırın.`,
  'Cli.ReportPrompt': `Bu çalıştırmanın anonim raporu gönderilsin mi? {0} konumuna kaydedildi. İçeriğini görmek için ? yazın. [{1}/{2}/?]`,
  'Cli.ReportChartAt': `{0} adresindeki grafiğe`,
  'Cli.ReportIntro': `Rapor, sonucunuzu {0} ekler; bu grafik, insanların InstallerClean ile ne kadar yer açtığını gösterir. Ayrıca hataları fark etmeme yardımcı olacak şu teknik ayrıntıları da içerir:`,
  'Cli.ReportInFull': `Raporun tamamı aşağıda yazdırılmıştır.`,
  'Cli.ReportSent': `Rapor gönderildi. Teşekkürler.`,
  'Cli.ReportNotSent': `Rapor gönderilmedi.`,
  'Cli.ReportCouldNotBeSent': `Rapor gönderilemedi. {0} konumunda saklanıyor.`,
  'Cli.ReportWaiting': `Daha önceki bir çalıştırmadan beri bekleyen bir rapor gönderiliyor.`,
  'Cli.UpdateRunningNewer': `{0} komutu InstallerClean {1} ile çalıştırılıyor. Çalışma bitince bu kopyanın yerini alacak.`,
  'Cli.UpdateNotRun': `Daha yeni sürüm çalıştırılamadı.`,
  'UpdateNotice.CheckingDownload': `İndirilen dosya denetleniyor...`,
  'Cli.MutexLostDelete': `{1} {2} içinden {0} tanesi silindikten sonra durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Aynı komutu yeniden çalıştırın. Çıkış 2 (kısmi).`,
  'Cli.MutexLostMove': `{1} {2} içinden {0} tanesi {3} konumuna taşındıktan sonra durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Aynı komutu yeniden çalıştırın. Çıkış 2 (kısmi).`,
  'Cli.CoverLostNoWorkDelete': `Herhangi bir dosya silinmeden önce durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Aynı komutu yeniden çalıştırın. Çıkış 75 (geçici).`,
  'Cli.CoverLostNoWorkMove': `Herhangi bir dosya taşınmadan önce durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Aynı komutu yeniden çalıştırın. Çıkış 75 (geçici).`,
  'Cli.UpdateNoAnswer': `Bir dakika içinde yanıt gelmedi, bu yüzden InstallerClean, yanıtlayacak kimse olmadığında yaptığı gibi sormadan güncelleniyor.`,
  'Cli.ReportNoAnswer': `Bir dakika içinde yanıt gelmedi.`,
  'Startup.PlantedConfigRefusal': `InstallerClean başlamıyor çünkü yanında {0} adlı bir dosya var ve InstallerClean böyle bir dosyayla gelmez. Bu dosyayı silin, ardından InstallerClean'i yeniden çalıştırın.\n\n{1}`,
  'Startup.NeedsNetFramework48': `InstallerClean için .NET Framework 4.8 gerekiyor. Microsoft'tan yükleyin, bilgisayarı yeniden başlatın, ardından InstallerClean'i yeniden açın.`,
  'Cli.NeedsNetFramework48': `InstallerClean için .NET Framework 4.8 gerekiyor. Microsoft'tan yükleyin, bilgisayarı yeniden başlatın, ardından InstallerClean'i yeniden çalıştırın.`,
  'Window.Notices.Title': `Üçüncü taraf bildirimleri`,
  'About.Link.Notices': `Üçüncü taraf bildirimleri`,
  'Automation.About.Notices.HelpText': `InstallerClean'in içerdiği yazı tiplerinin, simgelerin ve kodun lisanslarını gösterir.`,
  'Cli.Help.Notices': `  installerclean-cli --notices  Üçüncü taraf bildirimlerini yazdır`,
  'Startup.NeedsWindows10Version1607': `InstallerClean için Windows 10 sürüm 1607 veya üzeri ya da Windows 11 gerekiyor.`,
  'Cli.ReportCancelledWhileSending': `Rapor gönderilirken iptal edildi. Yine de ulaşmış olabilir.`,
  'UpdateNotice.WhatsNew': `Yenilikler`,
  'Automation.UpdateNotice.WhatsNew.HelpText': `github üzerindeki InstallerClean sürümlerini en yenisi başta olmak üzere tarayıcınızda açar.`,
  'About.Link.WhatsNew': `Bu sürümdeki yenilikler`,
  'Automation.About.WhatsNew.HelpText': `github üzerindeki bu sürümün sayfasını tarayıcınızda açar.`,
  'Body.PendingReboot.InstallerServiceRunning': `Windows Installer hâlâ çalışıyor; bu, bir program yüklendikten, güncellendikten ya da kaldırıldıktan sonra birkaç dakika boyunca ve bir yükleyicinin penceresi açık bırakıldığı sürece olur. Durana kadar InstallerClean hiçbir şeyi taşımayacak ya da silmeyecek. Açık olan yükleyicileri kapatın, birkaç dakika bekleyin, ardından Yeniden tara'ya basın.`,
  'Cli.PendingRebootBlocked.InstallerServiceRunning': `Hata: Windows Installer hâlâ çalışıyor; bu, bir program yüklendikten, güncellendikten ya da kaldırıldıktan sonra birkaç dakika boyunca ve bir yükleyicinin penceresi açık bırakıldığı sürece olur. Windows Installer durana kadar /m ve /d engellendi. Birkaç dakika sonra yeniden deneyin.`,
  'Error.FileLeftInHand': `Bir dosya ({0}) yanlış klasöre düştü. InstallerClean son anda bu dosyayı olduğu gibi bırakması gerektiğini gördü, ancak Windows dosyayı geri koymasına izin vermedi.\n\nBu dosya, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bir sonraki taramada dosyayı geri koymayı deneyecek ya da dosyayı kendiniz geri koyabilirsiniz.`,
  'Status.WaitingForInstaller': `Windows Installer'ın bitirmesi bekleniyor...`,
  'Status.CheckingAgain': `Kalan dosyalar yeniden denetleniyor...`,
  'Error.DeleteStoppedTitle': `Silme durduruldu`,
  'Error.BatchEnded.RecordsKeptChanging': `InstallerClean durdu, çünkü dosyaları denetlerken Windows Installer'ın kayıtları değişip durdu; bu, programlar yüklenirken ya da güncellenirken olur. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı.`,
  'Error.BatchEnded.WatchUnavailable': `InstallerClean durdu, çünkü Windows, Windows Installer'ın kayıtlarını tuttuğu kayıt defteri anahtarlarını izlemesine izin vermedi; bu yüzden InstallerClean, çalışırken bu kayıtların değişip değişmediğini anlayamıyor. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı.`,
  'Error.BatchEnded.InHandFolderUnavailable': `InstallerClean, {InstallerFolder} içinde ihtiyaç duyduğu bir klasörü oluşturamadı (Windows hatası {0}), bu yüzden hiçbir şeyi taşımadı ya da silmedi. Yeniden deneyin. Bu durum tekrarlanırsa lütfen “Hakkında” penceresindeki “Sorun bildir” bağlantısıyla bana bildirin ve hata numarasını belirtin.`,
  'Cli.WaitingForInstaller': `Windows Installer'ın bitirmesi bekleniyor. Bitirdiğinde InstallerClean kendiliğinden devam eder.`,
  'Cli.CheckingAgain': `Kalan dosyalar yeniden denetleniyor.`,
  'Cli.BatchEnded.WaitBoundReached': `Hata: Windows Installer 30 dakika boyunca meşgul kaldı, bu yüzden InstallerClean durdu. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı. Devam etmek için komutu daha sonra yeniden çalıştırın.`,
  'Cli.BatchEnded.RecordsKeptChanging': `Hata: InstallerClean dosyaları denetlerken Windows Installer'ın kayıtları değişip durdu (bu, programlar yüklenirken ya da güncellenirken olur), bu yüzden InstallerClean durdu. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı. Kurulumlar bittiğinde yeniden deneyin.`,
  'Cli.BatchEnded.WatchUnavailable': `Hata: Windows, InstallerClean'in, Windows Installer'ın kayıtlarını tuttuğu kayıt defteri anahtarlarını izlemesine izin vermedi; bu yüzden InstallerClean çalışırken bu kayıtların değişip değişmediğini anlayamıyor ve durdu. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı.`,
  'Cli.BatchEnded.InHandFolderUnavailable': `Hata: InstallerClean, {InstallerFolder} içinde ihtiyaç duyduğu bir klasörü oluşturamadı (Windows hatası {0}), bu yüzden hiçbir şeyi taşımadı ya da silmedi.`,
  'Cli.BatchEnded.AccessRefused': `Hata: Windows, InstallerClean'e Windows Installer'ın meşgul olup olmadığını denetleme izni vermedi, bu yüzden InstallerClean durdu. Daha önce taşıdığı ya da sildiği dosyalar taşınmış ya da silinmiş olarak kalır. Geri kalan dosyalara dokunulmadı.`,
  'Status.WaitingForUnfinishedInstall': `Tamamlanmamış bir kurulum bekleniyor. Hiçbir şey yüklenmiyorsa iptal edin ve Windows'u yeniden başlatın.`,
  'Cli.ScanPutBack.Singular': `Olması gereken {InstallerFolder} klasörüne geri konuldu: {0}. Önceki bir Taşı veya Sil işlemi dosyayı yanlış klasörde bırakmıştı.`,
  'Cli.ScanPutBack.Plural': `Olmaları gereken {InstallerFolder} klasörüne geri konuldu: {0}. Önceki bir Taşı veya Sil işlemi dosyaları yanlış klasörde bırakmıştı.`,
  'Cli.PutBackPutBack.Singular': `Olması gereken {InstallerFolder} klasörüne geri konuldu: {0}. Önceki bir Taşı veya Sil işlemi dosyayı yanlış klasörde bırakmıştı.`,
  'Cli.PutBackPutBack.Plural': `Olmaları gereken {InstallerFolder} klasörüne geri konuldu: {0}. Önceki bir Taşı veya Sil işlemi dosyaları yanlış klasörde bırakmıştı.`,
  'Cli.PutBackAdminRightsNeeded': `InstallerClean'in dosyaları {InstallerFolder} klasörüne geri koyabilmesi için yönetici hakları gerekir; şu anda yönetici olarak çalışmıyor, bu yüzden hiçbir şeyi geri koymadı. Hiçbir şey değiştirilmedi. Bir yönetici komut isteminden yeniden çalıştırın.`,
  'Cli.PutBackTooManyArguments': `Hata: beklenmeyen fazladan argüman '{0}'. /putback başka argüman almaz.`,
  'Cli.PutBackStoppedPartWay': `InstallerClean, kendi klasörü olan {0} içinde önceki bir Taşı veya Sil işleminin bıraktığı dosyaları aramayı tamamlayamadı, bu yüzden bazı dosyalar hâlâ yanlış klasörde olabilir. Orada bulunan .msi veya .msp dosyaları, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalıdır. InstallerClean bir sonraki taramada yeniden deneyecek ya da dosyaları kendiniz geri koyabilirsiniz.`,
  'Summary.LeftInHand.Singular': `Bir dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyayı orada bıraktı.\n\nBu dosya, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyayı geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyayı kendiniz geri koyabilirsiniz.`,
  'Summary.LeftInHand.Plural': `{2} dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyaları orada bıraktı.\n\nBu dosyalar, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyaları geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyaları kendiniz geri koyabilirsiniz.`,
  'Cli.ScanLeftInHand.Singular': `Bir dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyayı orada bıraktı. Bu dosya, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyayı geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyayı kendiniz geri koyabilirsiniz.`,
  'Cli.ScanLeftInHand.Plural': `{2} dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyaları orada bıraktı. Bu dosyalar, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyaları geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyaları kendiniz geri koyabilirsiniz.`,
  'Cli.PutBackLeftInHand.Singular': `Bir dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyayı orada bıraktı. Bu dosya, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyayı geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyayı kendiniz geri koyabilirsiniz.`,
  'Cli.PutBackLeftInHand.Plural': `{2} dosya ({0}) yanlış klasörde. Önceki bir Taşı veya Sil işlemi dosyaları orada bıraktı. Bu dosyalar, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalı, ancak şu anda {1} içinde. InstallerClean bu kez dosyaları geri koyamadı ve bir sonraki taramada yeniden deneyecek ya da dosyaları kendiniz geri koyabilirsiniz.`,
  'Cli.PutBackNoTurn': `Bu çalıştırma hiçbir şeyi geri koymadı: bu çalıştırma beklemeyi bıraktığında başka bir InstallerClean çalıştırması hâlâ dosyaları {InstallerFolder} klasörüne geri koyuyordu.`,
  'Status.WaitingForAPutBack': `InstallerClean'in önceki bir Taşı veya Sil işleminden kalan dosyaları geri koymayı bitirmesi bekleniyor...`,
  'Cli.WaitingForAPutBack': `Başka bir InstallerClean çalıştırmasının dosyaları {InstallerFolder} klasörüne geri koymayı bitirmesi bekleniyor...`,
  'Cli.ScanPutBackNoTurn': `Başka bir InstallerClean çalıştırması hâlâ dosyaları {InstallerFolder} klasörüne geri koyuyordu, bu yüzden bu tarama onun bitirmesini beklemeden devam etti.`,
  'Error.FileKeptChanging.Singular': `Bu dosya, InstallerClean üzerinde çalışırken sürekli değişti, bu yüzden yerinde bırakıldı. Daha sonra tekrar deneyin.`,
  'Error.FileKeptChanging.Plural': `Bu dosyalar, InstallerClean üzerlerinde çalışırken sürekli değişti, bu yüzden yerlerinde bırakıldılar. Daha sonra tekrar deneyin.`,
  'Error.SourceIsReparsePoint.Plural': `Bu dosyalar, InstallerClean'in dokunmadığı özel bir biçimde saklanıyor, bu yüzden olduğu gibi bırakıldı.`,
  'Error.CandidateOutsideCache.Plural': `Bu dosyalar doğrudan Windows Installer klasörünün içinde değil, bu yüzden olduğu gibi bırakıldı.`,
  'Completion.SpareCopy.Singular': `InstallerClean'in yedek klasörünüzde bıraktığı bir yükleyici dosyasının fazladan kopyasını silebilirsiniz: {0}\nDosyanın kendisi taşınmadı ve hâlâ {InstallerFolder} içinde. Windows, InstallerClean'in kopyayı silmesine izin vermedi.`,
  'Completion.SpareCopy.Plural': `InstallerClean'in yedek klasörünüzde bıraktığı yükleyici dosyalarının fazladan kopyalarını silebilirsiniz: {0}\nDosyaların kendileri taşınmadı ve hâlâ {InstallerFolder} içinde. Windows, InstallerClean'in kopyaları silmesine izin vermedi.`,
  'Cli.SpareCopy.Singular': `InstallerClean'in yedek klasörünüzde bıraktığı bir yükleyici dosyasının fazladan kopyasını silebilirsiniz: {0}. Dosyanın kendisi taşınmadı ve hâlâ {InstallerFolder} içinde. Windows, InstallerClean'in kopyayı silmesine izin vermedi.`,
  'Cli.SpareCopy.Plural': `InstallerClean'in yedek klasörünüzde bıraktığı yükleyici dosyalarının fazladan kopyalarını silebilirsiniz: {0}. Dosyaların kendileri taşınmadı ve hâlâ {InstallerFolder} içinde. Windows, InstallerClean'in kopyaları silmesine izin vermedi.`,
  'Error.SpareCopyStayed.Singular': `InstallerClean bu dosyayı taşıyamadı, çünkü Windows yedek klasöründeki kendi önceki kopyasını kaldırmasına izin vermedi.`,
  'Error.SpareCopyStayed.Plural': `InstallerClean bu dosyaları taşıyamadı, çünkü Windows yedek klasöründeki kendi önceki kopyalarını kaldırmasına izin vermedi.`,
  'Completion.FollowUpNote': `Bu, bu bilgisayarın ilk raporunu tamamlayan bir rapordur. O ilk çalıştırmada, Windows Installer meşgul olmuş ya da yeniden başlatma bekleyen işleri olmuş olabileceği için bazı dosyaların olduğu gibi bırakılması gerekti. Bu rapor bugünkü çalıştırmanın nasıl geçtiğini gösterir; böylece o dosyaların bu kez temizlenip temizlenemediğini görebilirim.`,
  'Completion.ReportPanel.FollowUp': `İlk çalıştırmanızın kaç dosyayı olduğu gibi bıraktığı ve neden (yalnızca nadiren gönderilen bir tamamlayıcı raporda)`,
  'Cli.FollowUpReportPrompt': `Bu bilgisayarın ilk raporunu tamamlayan anonim bir rapor gönderilsin mi? O ilk çalıştırmada, Windows Installer meşgul olmuş ya da yeniden başlatma bekleyen işleri olmuş olabileceği için bazı dosyaların olduğu gibi bırakılması gerekti. Bu rapor bugünkü çalıştırmanın nasıl geçtiğini gösterir. {0} konumuna kaydedildi. İçeriğini görmek için ? yazın. [{1}/{2}/?]`,
  'Summary.PutBackStoppedPartWay': `InstallerClean, kendi klasörü olan {0} içinde önceki bir Taşı veya Sil işleminin bıraktığı dosyaları aramayı tamamlayamadı, bu yüzden bazı dosyalar hâlâ yanlış klasörde olabilir. Orada bulunan .msi veya .msp dosyaları, olduğu gibi bırakılan diğer dosyalarla birlikte {InstallerFolder} klasöründe olmalıdır. InstallerClean bir sonraki taramada yeniden deneyecek ya da dosyaları kendiniz geri koyabilirsiniz.`,
  'Status.WaitingForInstallerService': `Windows Installer'ın durması bekleniyor...`,
  'Status.InstallerService.StillRunning': `Windows Installer bu bilgisayarda hâlâ çalışıyor. Genellikle birkaç dakika içinde kendiliğinden durur ve InstallerClean ardından devam eder.`,
  'Status.InstallerService.SetupWindow': `Windows Update güncelleme yüklüyorsa bitmesini bekleyin. Bir programın kurulum penceresi açıksa kurulumu tamamlayın ya da pencereyi kapatın.`,
  'Status.InstallerService.OrCancel': `Ya da iptal edip daha sonra tekrar deneyin.`,
  'Status.WaitingSoFar': `Şu ana kadarki bekleme: {0}`,
  'Cli.WaitingForInstallerService': `Windows Installer'ın durması bekleniyor. Genellikle birkaç dakika içinde kendiliğinden durur ve InstallerClean ardından devam eder. Windows Update güncelleme yüklüyorsa bitmesini bekleyin. Bir programın kurulum penceresi açıksa kurulumu tamamlayın ya da pencereyi kapatın. Ya da iptal etmek için Ctrl+C'ye basın ve daha sonra tekrar deneyin.`,
  'Cli.WaitingForUnfinishedInstall': `Tamamlanmamış bir kurulum bekleniyor. Hiçbir şey yüklenmiyorsa Ctrl+C'ye basın ve Windows'u yeniden başlatın.`,
  'UpdateNotice.UpdateNowNote': `InstallerClean kapanacak, güncellenecek, yeniden açılacak ve yeniden tarayacak.`,
  'Error.DestinationLinkRefused': `{0}, bir bağlantı üzerinden {1} konumuna gidiyor ve Windows şu anda InstallerClean'in bu tür bağlantıları kullanmasına izin vermiyor. Bunun yerine yedek klasörü olarak {1} konumunu seçin.`,
  'Error.DestinationLinkRefusedNoFolder': `{0}, bir bağlantıdan geçiyor ve Windows şu anda InstallerClean'in bu tür bağlantıları kullanmasına izin vermiyor. InstallerClean'i kapatıp yeniden açın ve klasörü yeniden seçin ya da bir bağlantının arkasında olmayan bir klasör seçin.`,
  'Cli.DestinationLinkRefused': `{0} yedek klasörü olarak kullanılamıyor: bir bağlantı üzerinden {1} konumuna gidiyor ve Windows şu anda InstallerClean'in bu bağlantıyı kullanmasına izin vermiyor. Bunun yerine {1} konumunu kullanın.`,
  'Cli.DestinationLinkRefusedNoFolder': `{0} yedek klasörü olarak kullanılamıyor: Windows'un şu anda InstallerClean'in kullanmasına izin vermediği bir bağlantıdan geçiyor. InstallerClean'i yeniden çalıştırın ya da bir bağlantının arkasında olmayan bir klasör kullanın.`,
  'Status.SettingsNotRead': `InstallerClean bu kez kayıtlı ayarlarını okuyamadı, bu yüzden yedek klasörünüz ve diğer seçimleriniz gösterilmiyor. Geri getirmek için InstallerClean'i kapatıp yeniden açın.`,
  'Cli.CoverLostFailedDelete.Singular': `Hiçbir dosya silinmeden durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Yukarıda listelenen dosya silinemedi. Aynı komutu yeniden çalıştırın. Çıkış 1 (hata).`,
  'Cli.CoverLostFailedDelete.Plural': `Hiçbir dosya silinmeden durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Yukarıda listelenen {0} dosya silinemedi. Aynı komutu yeniden çalıştırın. Çıkış 1 (hata).`,
  'Cli.CoverLostFailedMove.Singular': `Hiçbir dosya taşınmadan durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Yukarıda listelenen dosya taşınamadı. Aynı komutu yeniden çalıştırın. Çıkış 1 (hata).`,
  'Cli.CoverLostFailedMove.Plural': `Hiçbir dosya taşınmadan durduruldu: InstallerClean, başka hiçbir InstallerClean'in işlem yapmadığından artık emin olamadı. Yukarıda listelenen {0} dosya taşınamadı. Aynı komutu yeniden çalıştırın. Çıkış 1 (hata).`,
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
