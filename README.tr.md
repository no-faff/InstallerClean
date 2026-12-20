<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <strong>Türkçe</strong> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong><code>C:\Windows\Installer</code> klasörünü, yani disk alanınızı sessizce yiyip bitiren gizli Windows klasörünü güvenle temizlemek için açık kaynaklı bir araç.</strong></p>

<p align="center"><em>Kırk yılda bir çalıştırın. Belki biraz yer açarsınız. Tertemiz, yolunuza devam edin.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Lisans: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub sürümü"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-169k-brightgreen" alt="Toplam indirme"></a>
</p>

- **Ne:** `C:\Windows\Installer`, bir `.msi` paketinden kurulan programların (Adobe Acrobat Reader, LibreOffice ve başka yazılımların beraberinde getirdiği Visual C++ çalışma zamanları gibi) yükleyicilerinin ve güncellemelerinin Windows tarafından tutulduğu gizli bir klasördür. Zamanla içinde, bilgisayardaki hiçbir şeyin artık ihtiyaç duymadığı dosyalar birikir. Windows'la gelen Disk Temizleme ve Akıllı Depolama ona dokunmaz, CCleaner ve BleachBit gibi üçüncü taraf temizleyiciler de dokunmaz. InstallerClean yalnızca bu işi yapar: o dosyaları bulur ve siler ya da bir yedeğe taşır.

- **Birkaç dakikaya değer:** Çalıştırın; özellikle [WinDirStat](https://github.com/windirstat/windirstat), WizTree ya da TreeSize gibi bir disk alanı aracı `C:\Windows\Installer` klasörünün büyük olduğunu size göstermişse ya da C: sürücünüzde yalnızca daha fazla yere ihtiyacınız varsa. Açılırken kendiliğinden tarar (genellikle birkaç saniyede) ve ne kadar yer açabileceğini gösterir. Dosyaları silmek tek tıklama, onaylamak için bir tıklama daha. Deneyin, görün: çoğu bilgisayarda açılacak biraz yer vardır ve dosyaların ne olduğunu bilmeniz gerekmez.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-1-light.svg"><img src="docs/quotes/tr-1-light.svg" width="400" alt="Legally_Alienated, YouTube (İngilizce orijinalinden çevrilmiştir): Vay, az önce yaklaşık 200GB disk alanı açtım - neredeyse 10 yıllık makinemde disk alanının nereye gittiğini anlamak için saatler harcamıştım - artık biliyorum ve düzeltebilirim, çok teşekkürler"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-2-light.svg"><img src="docs/quotes/tr-2-light.svg" width="400" alt="Nazik bir bağışçı (İngilizce orijinalinden çevrilmiştir): Kurması ve kullanması kolay, talimatlar da açık. Eline sağlık!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-3-light.svg"><img src="docs/quotes/tr-3-light.svg" width="400" alt="Nazik bir bağışçı (İngilizce orijinalinden çevrilmiştir): 1 dakikada 12 GB kazandırdı. Helal."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-4-light.svg"><img src="docs/quotes/tr-4-light.svg" width="400" alt="BSRider, r/sysadmin (İngilizce orijinalinden çevrilmiştir): InstallerClean&#x27;i [...] kullanmanızı öneririm, çünkü yalnızca CLI seçeneği var (GUI isterseniz taşınabilir sürümü), bunu zamanlanmış bir görevle kolayca betikleyebilirsiniz [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-5-light.svg"><img src="docs/quotes/tr-5-light.svg" width="400" alt="leehelck4606, YouTube (İngilizce orijinalinden çevrilmiştir): bununla 4 gb geri kazandım. çok değil ama damlaya damlaya göl olur."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/tr-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/tr-6-light.svg"><img src="docs/quotes/tr-6-light.svg" width="400" alt="Nazik bir bağışçı (İngilizce orijinalinden çevrilmiştir): Uygulama için teşekkürler! Artık dizüstü bilgisayarımı kullanmaya devam edebilirim!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-tr-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-tr-light.svg" />
    <img alt="Kaç raporun yer açtığını ve ne kadar yer açtıklarını gösteren çubuk grafik" src="docs/reports-tr-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Ne kadar yer:** Yukarıdaki grafik, uygulamadan gönderilen isteğe bağlı raporların sonuçlarını gösteriyor (herkese teşekkürler). Yer açan raporların oranı <!-- reports-freedpct-start -->%63<!-- reports-freedpct-end -->; bunlarda geri kazanılan alanın ortancası <!-- reports-median-start -->1,4 GB<!-- reports-median-end -->. Bunlar, muhtemelen varlığından haberiniz bile olmayan, öylece yer kaplayan dosyalar. *Tüm* makinelerin <!-- reports-over5gb-start -->%19,4<!-- reports-over5gb-end --> kadarı 5 GB ya da daha fazla yer kazandı; bazıları yüzlerce GB açtı. Ne kadar çok MSI tabanlı yazılım kurarsanız o kadar çok gereksiz dosyanız olur.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Görmek için tıklayın</kbd>: raporlar 169.546 indirmenin tamamının birebir bir yansıması olsaydı grafik nasıl görünürdü</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-tr-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-tr-scaled-light.svg" />
      <img alt="Raporlardan büyütülerek hesaplanmış, kaç indirmenin yer açacağını ve ne kadar açacağını gösteren çubuk grafik" src="docs/reports-tr-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Güvenli mi:** Evet. Bir dosyayı yalnızca Windows Installer'ın kayıtları, iki yoldan okunduğunda, bilgisayarda kurulu hiçbir şeyin ona ihtiyaç duymadığını gösteriyorsa listeler ve her dosyayı taşımadan ya da silmeden hemen önce yeniden denetler. Karara bağlayamadığı her şeyi olduğu gibi bırakır. Ayrıntı için [Nasıl çalışır](#nasıl-çalışır) bölümüne bakın. InstallerClean 150.000'den fazla kez indirildi ve 6.000'den fazla bilgisayar, ilk çalıştırmasının nasıl geçtiğine dair isteğe bağlı, ayrıntılı raporu gönderdi. İnsanların açtığı [konuların](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) hiçbiri onun bir şeyi bozmasıyla ilgili değil; dosyalar konusunda yanıldığı yerde de temkinli yönde yanıldı ve bu düzeltildi. Bilgisayarları WSUS ya da paylaşımlı bir kurulum noktası üzerinden yönetiyorsanız, [önce bunu okuyun](#sysadmins).
- **Sizinle ilgili hiçbir şey yok:** Açık kaynak (Apache 2.0). Hesap yok, reklam yok, takip yok, arka planda çalışan hiçbir şey yok. Siz çalıştırdığınızda GitHub'da daha yeni bir sürüm olup olmadığına bakar, bunu kapatabilirsiniz; bir bilgisayarda ilk kez çalıştırdığınızda da çalıştırmanın nasıl geçtiğine dair tek bir anonim rapor (ve nadir durumlarda bir takip raporu) gönderir, sonuç ekranındaki kutunun işaretini kaldırırsanız göndermez.
- **Edinme:** [En son sürümü indirin](../../releases/latest). Çalıştırın; [Windows'un göstereceği uyarıya](#unknown-publisher) ve [yönetici istemine](#admin) tıklayıp geçin. Bulduklarını taşıyın ya da silin. Bu kadar.

[![Ko-fi'de beni destekleyin](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## İçindekiler

- [Kimsenin size bahsetmediği klasör](#kimsenin-size-bahsetmediği-klasör)
- [Yardım arayışı](#yardım-arayışı)
- [InstallerClean ne yapar](#installerclean-ne-yapar)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Nasıl çalışır](#nasıl-çalışır)
- [İndirme](#indirme)
  - [Dosyanın kendisini denetleme](#dosyanın-kendisini-denetleme)
- [SSS](#sss)
- [Komut satırı](#komut-satırı)
  - [Bilgisayarları WSUS ya da paylaşımlı bir kurulum noktası üzerinden yönetiyorsanız](#sysadmins)
- [Erişilebilirlik](#erişilebilirlik)
- [Kod imzalama politikası](#kod-imzalama-politikası)
- [Gizlilik](#gizlilik)
- [Neleri yapmaz](#neleri-yapmaz)
- [Alternatifler](#alternatifler)
- [C:\Windows\Installer içinde bir dosya eksik kalırsa](#recovery)
- [Gereksinimler](#gereksinimler)
- [Kaynaktan derleme](#kaynaktan-derleme)
- [Katkıda bulunma](#katkıda-bulunma)
- [Projeyi destekleyin](#projeyi-destekleyin)
- [Yıldız geçmişi](#yıldız-geçmişi)
- [Lisans](#lisans)

---

## Kimsenin size bahsetmediği klasör

Her Windows bilgisayarında `C:\Windows\Installer` adlı gizli bir klasör vardır. Windows Installer sistemini kullanan bir yazılımı her kurduğunuzda ya da Microsoft Office, Adobe Acrobat, Visual Studio veya `.msi` tabanlı başka bir uygulamaya bir yama uyguladığınızda, o yükleyicinin veya `.msp` yama dosyasının bir kopyası bu klasöre düşer ve orada kalır.

Daha yeni bir yama eskisinin yerine geçtiğinde ikisi de kalır. Uzun zaman önce kaldırdığınız yazılımların yükleyicileri de öyle. DISM ise bambaşka bir klasör içindir. Zamanla klasör büyür: 1 GB, 5 GB, 20 GB, 50 GB. MSI'ı yoğun kullanan yazılımların bulunduğu makinelerde (Acrobat sık rastlanan bir suçludur) [100 GB'ı geçebilir](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Bunlar kendiliğinden yeniden dolan geçici dosyalar değildir. Gerçek bir ölü yüktürler: artık bilgisayarda olmayan yazılımlardan kalma eski yükleyiciler ve defalarca yerine yenisi gelmiş yamalar. Bir kez gittiklerinde geri gelmezler.

InstallerClean gereksiz dosyaları bulup güvenle kaldırır.

## Yardım arayışı

Bu klasörle ilgili daha önce hiç yardım aradıysanız, gidişatı muhtemelen bilirsiniz. `C:\Windows\Installer` klasöründe 180 GB olan biri nasıl temizleneceğini sorar. Ona [Disk Temizleme'yi çalıştırması söylenir](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Dener. 600 MB açar, hiçbiri o klasörden değil (çünkü Disk Temizleme `C:\Windows\Installer` klasörüne dokunmaz). Başlık sessizliğe gömülür.

> *“Bulduğum bütün başlıklar genelde sorunu çözmeyen aynı şeyleri öneriyor, sonra da ölüp gidiyor.”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (İngilizce orijinalinden çevrilmiştir)

Ya da hiç dokunmamaları söylenir. Bir başlıkta, 60 GB'lık bir Installer klasörü olan birine [“ona dokunma.”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) denmiş. Bunun yerine ne yapması gerektiğini sorduğunda ise yanıt şu olmuş: *“Az önce söyledim ya.”*

Sıradan tavsiyeler iki ayrı şeyi birbirine karıştırır. Dosyaları gelişigüzel silmek, o dosyaların ait olduğu programları güncellemenizi ya da kaldırmanızı engeller. Yalnızca makinedeki hiçbir şeyin sahiplenmediği ya da Windows'un yerine geçilmiş olarak kaydettiği dosyaları kaldırmak engellemez. InstallerClean ikincisini yapar.

## InstallerClean ne yapar

1. `C:\Windows\Installer` klasörünü `.msi` ve `.msp` dosyaları için **tarar**
2. Hâlâ nelerin gerekli olduğunu Windows Installer'a **sorar**, aynı kayıtları bir de kayıt defterinden okur
3. Bir programın hâlâ gerek duyduğu her dosyayı ve iki okumanın kendi aralarında karara bağlayamadığı her şeyi **olduğu gibi bırakır**
4. Ne kadar yer açabileceğinizi ve ne kadarını olduğu gibi bıraktığını, her dosyayı listeleyen isteğe bağlı ayrıntı pencereleriyle **gösterir**
5. Gereksiz dosyaları **kaldırır**: seçtiğiniz bir yedek klasörüne taşıyın ya da kalıcı olarak silin

## Ekran görüntüleri

<p>
  <img src="docs/screenshots/tr/01-initial-scan.webp" alt="Tarama biterken InstallerClean logosunun yer aldığı açılış ekranı" width="900"><br>
  <em>İlk tarama.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/02-main-window.webp" alt="Ana pencere: temizlenecek 109 gereksiz dosya (5,56 GB) ve 34 dosya olduğu gibi bırakıldı (785,8 MB), yanlarında yedek klasörü kutusu ile Kalıcı olarak sil ve Taşı düğmeleri" width="900"><br>
  <em>Sonuçlar: ne kadarı kaldırılabilir, ne kadarı olduğu gibi bırakıldı.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/03-details-safe-to-delete.webp" alt="Kaldırılabilir dosyaları boyuta göre sıralı listeleyen, her birinin neden kaldırılabilir olduğunu ve seçili dosyanın ayrıntılarını gösteren “Silinmesi güvenli, gereksiz dosyalar” penceresi" width="900"><br>
  <em>Gidebilecek dosyaların ayrıntıları: her birinin neden gerekli olmadığı ve dosyanın kendisi hakkında söyledikleri.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/04-details-left-alone.webp" alt="Kurulu programları listeleyen, seçili paketin kendisi hakkında taşıdığı ayrıntıları gösteren “Olduğu gibi bırakılan dosyalar” penceresi" width="900"><br>
  <em>Olduğu gibi bırakılan dosyaların ayrıntıları: Windows'un her birinin hangi programa ait olduğunu söylediği bilgi ve dosyanın kendisi hakkında söyledikleri.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/05-move-dialog.webp" alt="109 dosyanın (5,56 GB) seçilen yedek klasörüne taşınmasını soran taşıma onayı" width="900"><br>
  <em>Her iki işlemden önce onay. Taşı, dosyaları seçtiğiniz bir klasöre yedekler. Ya da onları kalıcı olarak silin.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/06-moving.webp" alt="Taşıma sürerken görünen ilerleme katmanı: 109 dosya içinden 76 (%62), o anda taşınan dosya ve bir İptal düğmesi" width="900"><br>
  <em>Taşıma işlemi sürerken. Aynı sürücüye anında olur. Başka bir sürücüye ise GB arttıkça daha uzun sürer.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/07-success-done.webp" alt="5,56 GB yer açıldığını, 109 dosyanın yedek klasörüne taşındığını ve her şeyin yolunda olduğuna kanaat getirildiğinde o klasörün silinmesi gerektiğini gösteren başarı katmanı" width="900"><br>
  <em>Bitti. Yer geri kazanıldı. Her şeyin yolunda olduğuna kanaat getirene kadar dosyalar yedekte. Sonra yedek klasörünü silin.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/tr/08-scanned-again-all-clean.webp" alt="Yeniden tarandıktan sonra her şey temiz katmanı: C:\Windows\Installer içinde temizlenecek bir şey yok" width="900"><br>
  <em>Yeniden tarandıktan sonra. Temizlenecek bir şey kalmadı.</em>
  <br><br>
</p>

## Nasıl çalışır

Windows Installer bir programı kurduğunda yükleyicinin bir kopyasını (bir `.msi` dosyası) `C:\Windows\Installer` içinde tutar; bir güncelleme (bir `.msp` yaması) uyguladığında da onun bir kopyasını tutar. Program sonradan onarılırken, güncellenirken ya da kaldırılırken bu kopyalarla çalışır; kurulum bittikten çok sonra bile orada durmalarının nedeni budur. Artık hiçbir şeyin ihtiyaç duymadığı kopyalar da kalır, örneğin sonradan kaldırılmış programlarınkiler ve yerine daha yenisi geçmiş eski güncellemelerinkiler.

InstallerClean bir dosyayı iki nedenden biriyle silinmesi güvenli dosyalar arasında listeler:

- **Sahipsiz:** bilgisayardaki hiçbir şey onu sahiplenmiyor. Hiçbir kurulu program ve hiçbir kayıtlı güncelleme onun adını vermiyor.
- **Yerine geçilmiş:** Windows, yerine daha yeni bir güncellemenin geçtiğini kaydetmiş ve buradaki hiçbir program ona geri dönemiyor. Windows böyle bir dosyayı, ait olduğu her program kaldırılana ya da güncelleme hepsinden kaldırılana kadar tutar; bu yüzden Adobe Acrobat'ın bir süredir kurulu olduğu bir bilgisayarda bunlardan birkaç tane olabilir.

InstallerClean, tarama sırasında bilgisayarda Windows Installer'ın kaydını tuttuğu programları bilir ve aşağıda anlatılanların hepsi onlarla ilgilidir.

### Hangi dosyalara hiçbir şeyin ihtiyaç duymadığına karar verme

**Windows Installer'a sorar ve aynı kayıtları ikinci bir yoldan okur.** Windows Installer'a, `msi.dll` içindeki API'si üzerinden, bilgisayardaki her hesaptaki kurulu her programı ve her birine kayıtlı her güncellemeyi, adını verdikleri önbellek dosyasıyla birlikte sorar. Windows bunları artık kalmadığını söyleyene kadar birer birer verir ve erken duran bir liste, sona ulaşmış olandan ayırt edilemez. Bu yüzden InstallerClean aynı kayıtları her hesap için doğrudan kayıt defterinden de okur; orada bir anahtar listenin tamamını tek seferde verir. Kayıt defterinin adını verdiği ve ilk okumanın atladığı her programı da ayrıca sorar. İkinci okuma, hâlâ gerekli olanlara yalnızca ekleme yapabilir.

**Her kaydı dosyanın kendisiyle eşleştirir, adının yazılışıyla değil.** Bir kayıt önbellekteki dosyasının adını bir yol olarak verir ve aynı dosyaya birkaç yoldan ulaşılabilir (kısa bir ad, bir bağlantı, aynı klasöre giden başka bir yol). InstallerClean her yolun diskte gerçekte hangi dosya olduğunu Windows'a sorar ve adları değil dosyaları karşılaştırır. Windows bir kaydın dosyasını tanımlamazsa ya da kayıtlı bir yolun nereyi gösterdiğini söylemezse, klasörü listeleyerek bulunan hiçbir dosya o seferlik listelenmez, çünkü hangisinin o kaydın kastettiği dosya olduğu bilinemez.

**Öbür uçtan da sorar.** Bir dosyanın Sahipsiz sayılması bir şeyin yokluğuna dayanır ve InstallerClean'in bir kaydı bulamaması da aynı görünürdü. Bu yüzden sahiplenilmemiş bir yükleyiciyi listelemeden önce dosyayı açar, hangi program için olduğunu okur ve o programın kurulu olup olmadığını Windows'a sorar. Kuruluysa dosya kalır; ancak o programın her kurulumunun başka bir dosya kullandığı gösterilebiliyorsa kalmaz. Dosyayı her programın kurulduğu kaynak konumlarla da karşılaştırır, çünkü bir program oralara geri dönebilir. Sahiplenilmemiş bir güncelleme dosyasına hangi güncelleme olduğu sorulur ve Windows o güncellemeyi hâlâ kayıtlı tutuyorsa dosya kalır; ancak kayıtlı güncellemenin kendi önbellek kopyası, orada bulunan farklı bir dosyaysa kalmaz. Açamadığı, tanımlayamadığı ya da karşılaştıramadığı dosya kalır. Zamanında yanıt vermeyen bir ağ sürücüsünden ya da paylaşımından o tarama için vazgeçilir: ona bağlı her dosya kalır ve InstallerClean sürücünün ya da paylaşımın adını söyler, böylece yanıt verdiğinde yeniden tarayabilirsiniz.

**Yerine geçilmiş bir güncelleme ancak hiçbir program ona geri dönemiyorsa listelenir.** Bir güncelleme birkaç programa kayıtlı olabilir ve yalnızca birinde yerine başkası geçmiş olabilir. Bu yüzden yerine geçilmiş bir dosya ancak şu durumda listelenir:

- Windows güncellemenin kaldırılamayacağını kaydetmişse;
- bilgisayardaki her programa güncellemeyi barındırıp barındırmadığı sorulmuş ve hiçbirinde hâlâ uygulanmış değilse;
- güncelleme dosyasının kendisinin adını verdiği programlara da sorulmuşsa;
- güncellemeyi barındıran ya da dosyanın adını verdiği programların hiçbiri, Windows'un kaldırılabilir dediği bir güncelleme barındırmıyorsa, çünkü birini geri almak eski dosyaya kadar uzanabilir;
- güncellemenin hâlâ uygulanabileceği kurulu hiçbir program onsuz değilse.

Bunların herhangi biri yanıtlanamazsa dosya kalır ve tarama bir programı ya da kaydı hiç karara bağlayamadıysa o seferlik yerine geçilmiş hiçbir dosya listelenmez.

**Yeterince okuyamazsa hiçbir şey listelemez.** Okunamayan, Windows'un reddettiği ya da sonu gelmeyen bir program ya da güncelleme listesi, yeniden denedikten sonra taramayı durdurur. Tam listelenemeyen bir klasör ve klasördeki dosyaları hiç göstermeyen kayıtlar da öyle. InstallerClean nedenini söyler ve hiçbir şey listelemez.

**Değişiyor olabilecek her şeyi olduğu gibi bırakır.** Klasörü kayıtları okumadan önce listeler, dolayısıyla ondan sonra eklenen bir dosya aday olmaz. Tarama başlarken Windows Installer meşgulse (Windows Update ya da kurulan ya da kaldırılan bir programla), bir kurulum bitmemişse ya da klasörde bir değişiklik yeniden başlatma bekliyorsa, o seferlik sahiplenilmemiş her dosyayı olduğu gibi bırakır ve yeniden taramanızı söyler. Tarama başladıktan sonra değişen sahiplenilmemiş bir dosya da kalır; bu, dosyanın zamanlarına ve eski zamanlarla kopyalanmış bir dosyayı da yakalayan NTFS değişiklik günlüğüne bakılarak belirlenir. Bilgisayarın saati tarama sırasında geri giderse yalnızca değişiklik günlüğünün değişmediğini gösterdiği sahiplenilmemiş dosyalar listelenir.

**Yalnızca doğrudan `C:\Windows\Installer` içindeki `.msi` ve `.msp` dosyalarına dokunur.** Alt klasörlere girmez; bağlantı olan ya da Windows'un klasörün dışında bir yere çözdüğü dosyaları olduğu gibi bırakır.

<details>
<summary>Bunun için kullanılan Windows Installer çağrıları</summary>

- Kurulu her programı listelemek için `MsiEnumProductsEx`; belirli bir programın kurulu olup olmadığını sormak için de tek bir ürün koduyla bir kez daha
- Kayıtlı güncellemeleri hem program başına hem de bilgisayarın tamamında listelemek için `MsiEnumPatchesEx`
- Bir programın adını, adını verdiği önbellek dosyasını ve aynı programın birkaç kurulumundan biri olup olmadığını okumak için `MsiGetProductInfoEx`
- Bir güncellemenin durumunu, Windows'un onu kaldırıp kaldıramayacağını ve o güncellemenin adını verdiği önbellek dosyasını okumak için `MsiGetPatchInfoEx`
- Her programın nereden kurulduğunu okumak için `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` ve `MsiSourceListGetInfo`
- Yerine geçilmiş bir güncellemenin, onu barındırmayan bir programa yine de uygulanıp uygulanmayacağını sormak için `MsiDeterminePatchSequence`
- Bir güncelleme dosyasının içinden hangi programlara uygulanabileceğini okumak için `MsiGetSummaryInformation` ve `MsiSummaryInfoGetProperty`
- Bir yükleyici dosyasının içinden, hangi program için olduğunu okumak için `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` ve `MsiRecordGetString`

</details>

### Taşı ya da Sil'e bastığınızda

**Önce yeniden denetler.** Siz onaylayana kadar hiçbir şey olmaz. Sonra InstallerClean, Windows Installer meşgul olmayana kadar bekler ve listelenen her dosya için kararın tamamını, kayıtları baştan okuyarak yeniden verir; bu sırada Windows Installer'ın kayıt defterindeki kayıtlarını izler. Denetim sırasında değişirlerse yeniden denetler. İkinci denetimin onaylamadığı dosya olduğu gibi bırakılır ve bitiş ekranı kaç tane olduğunu söyler. Pencere Windows Installer'ı gerektiği kadar bekler, bu sırada İptal düğmesi de oradadır; komut satırı 30 dakikaya kadar bekler ([Betik yazmadan önce](#betik-yazmadan-önce)).

**Sonra dosyaları birer birer işler.** Her dosya için:

1. dosyayı başka hiçbir şey okuyamayacak, yazamayacak ya da çalıştıramayacak şekilde açar;
2. dosyayı olduğu yerde silinmek üzere işaretler;
3. Windows Installer'ın kayıtlarının değişmediğini ve hiçbir şey kurmadığını bir kez daha denetler;
4. silmenin gerçekleşmesine izin verir. Taşı için dosya bu noktada zaten yedek klasörünüzdedir.

Bir şey değişirse ya da ters giderse dosyayı yerinde bırakır. Windows'un buna izin vermediği nadir durumda bitiş ekranı dosyanın nerede olduğunu ve nerede olması gerektiğini söyler.

**Bir Taşı ya da Sil çalışırken bilgisayarı uyanık tutar.** Windows'tan bilgisayarın kendiliğinden uyku moduna geçmesine izin vermemesini ister ve çalışma bitince bu isteği geri çeker. Ekran yine de kapanabilir ve kapağı kapatmak ya da Uyku'yu seçmek bilgisayarı yine uyku moduna geçirir.

**Taşı, geri koyabileceğiniz bir yedektir.** Başlamadan önce InstallerClean yedek klasörünü denetler: tam bir yol olmalı, `C:\Windows\Installer` ya da bir Windows sistem klasörünün içinde olmamalı, bir dosya yazıp geri okuyabileceği bir yer olmalı ve dosyalar başka bir sürücüye gidiyorsa onlara yetecek yer bulunmalı. Aynı sürücüde Taşı bir yeniden adlandırmadır, dolayısıyla yedeği silene kadar yer geri gelmez. Başka bir sürücüye her dosyayı kopyalar, kopyanın eksiksiz ve diskte olduğunu denetler ve ancak sonra aslını kaldırır. Yedek klasöründe aynı adda bir dosya zaten varsa hiçbir şeyin üzerine yazmaz: ikisini de olduğu yerde bırakır ve o dosyanın adını söyler; böylece taşıdığı her dosya kendi adıyla geri dönebilir. Sonradan bir kurulum, güncelleme ya da onarım bunlardan birine ihtiyaç duyarsa dosyaları `C:\Windows\Installer` içine geri koyarsınız.

### Bir Taşı ya da Sil yarıda kalırsa

**Elektrik giderse** hiçbir şey kaybolmaz: her dosya yerindedir, silinmiştir ya da yedek klasörünüzdedir. Yarıda kalan bir Taşı, bir dosyayı iki yerde de bırakabilir.

**InstallerClean, bir dosya işaretlendiği anda kapatılırsa ya da öldürülürse,** Windows dosyanın adını `C:\Windows\Installer` içinden kaldırır, ama dosyanın kendisi bütün halde ve kendi adıyla `C:\Windows\Installer\InstallerClean-temp` içindeki bir klasörde saklanır. Silmeyin: Windows Installer ona hâlâ ihtiyaç duyabilir. InstallerClean onu bir sonraki taramada, herhangi bir şey listelemeden önce ve kaldırıldığında geri koyar. Koyamazsa dosyayı ve olması gereken yeri söyler; böylece onu kendiniz geri koyabilirsiniz.

3.9.0 ve 3.9.1 sürümleri bu tür dosyaları geri koymak için zamanlanmış bir görev oluşturuyordu. Bu sürüm hiçbirini oluşturmaz. Geri konacak bir şey kalmayan bu görevleri kaldırır; InstallerClean kaldırıldığında hepsini siler.

<a id="indirme"></a>
## İndirme

Üç yapı, birini seçin:

- **Taşınabilir** (`InstallerClean-portable.exe`): tek bir dosya. Kurulum yok, kaldırıcı yok: çift tıklayın, çalışır. Dosyayı bir sonraki sefer için bir yerde tutun ya da işiniz bitince silin.
- **Kurulum** (`InstallerClean-3.9.2-setup.exe`): sıradan bir Windows yükleyicisi. Başlat menüsüne bir giriş ve bir kaldırıcı ekler. Programların arasına yerleşir, böylece altı ay sonra bulması kolay olur; bol bol yazılım kurup kaldırıyorsanız daha sık çalıştırmak da kolay olur.
- **CLI** (`installerclean-cli.exe`): komut satırı sürümü tek başına, tek bir dosya. Kurulum yok, kaldırıcı yok. Bir istemciye bırakın, bir tarama ya da temizlik çalıştırın, silin. Betik yazma, zamanlanmış görevler ve istemcide bir masaüstü uygulaması istemediğiniz toplu dağıtım için yapıldı. Argümanlar ve çıkış kodları için [Komut satırı](#komut-satırı) bölümüne bakın.

Kurulumun dosya adı sürüm numarasını taşır, böylece indirilen bir kopya ne olduğunu söyler. Komut satırı aracı sade `installerclean-cli.exe` adını korur, ki ona işaret eden zamanlanmış görevler ve betikler güncellemeler boyunca çalışmayı sürdürsün.

[Sürümler sayfasından](../../releases/latest) indirin, sonra çalıştırın. İmzasızdır, dolayısıyla Windows “bilinmeyen yayımcı” uyarısı gösterir; [SSS](#unknown-publisher) ne göreceğinizi ve neden güvenli olduğunu açıklar.

Uygulama başlangıçta otomatik tarar. Sonuçları gözden geçirin, sonra **Taşı** ya da **Kalıcı olarak sil**'e tıklayın.

Ya da [winget](https://learn.microsoft.com/windows/package-manager/winget/) ile kurun:

```
winget install NoFaff.InstallerClean
```

Ya da [Scoop](https://scoop.sh) ile kurun:

```
scoop install installerclean
```

Ya da [Chocolatey](https://community.chocolatey.org/packages/installerclean) ile kurun:

```
choco install installerclean
```

### Dosyanın kendisini denetleme

InstallerClean imzasızdır. Çalıştırmadan önce neleri denetleyebileceğiniz şöyle:

- Her indirmenin SHA-256 karması sürüm sayfasındadır; böylece elinizdeki kopyanın yayımlanan dosya olduğunu doğrulayabilirsiniz.
- Kaynak kod burada, [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean) adresinde. Tarama, sorgulama, taşıma, silme, ayarlar ve bekleyen yeniden başlatma hizmetleri, `main` dalına her gönderimde ve her çekme isteğinde Windows üzerinde çalışan otomatik bir test paketiyle kapsanır; bu sayfanın başındaki CI rozeti de sonucu bildirir.
- Sürüm yapıları deterministiktir: aynı kaynak, aynı SDK ve aynı yayımlama bayrakları aynı baytları üretir; ayrıca her yapı girdisi o etiketteki kaynakla eşleşmedikçe bir sürüme etiket konulamaz. Yani etikete geçip kendiniz derleyebilir, karmaları yayımlananlarla karşılaştırabilirsiniz. Bunun için gerekenler her sürümün notlarındadır: hangi SDK sürümüyle derlendiği ve varsayılanlarla derlenmemiş indirmeler için yayımlama bayrakları. Kurulum SDK ile değil Inno Setup ile derlenir, dolayısıyla karmasını yeniden üretmek aynı Inno Setup sürümünü ve `scripts/compile-setup.ps1` üzerinden bir derlemeyi de gerektirir; bu betik, kurulumun paketlediği her dosyaya commit'in tarihini ve saatini verir.
- GitHub, MajorGeeks ve Softpedia üzerinden <!-- downloads-start -->169.000+<!-- downloads-end --> indirme.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) her gönderimi bir sanal makinede test eder ve yalnızca incelemelerinden geçerse listeler.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks tarafından %100 temiz olarak onaylandı" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) inceledi ve casus yazılım, reklam yazılımı ile virüs içermediğini onayladı.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia %100 ücretsiz ödülü; casus yazılım, reklam yazılımı ve virüs içermediği onaylı" width="190"></a>

## SSS

<a id="admin"></a>

**Neden Yönetici istiyor?** İki nedenle. `C:\Windows\Installer` klasörünü herkes okuyabilir, ama onu yalnızca bir yönetici değiştirebilir: orada dosya taşımak ya da silmek ve içinde InstallerClean'in geçici klasörünü oluşturmak yönetici hakları gerektirir. Bir de yönetici, makinedeki herhangi bir hesap altında kurulu programları Windows'a sorabilirken yönetici olmayan soramaz: yönetici olmadan çalıştırın, bir dosyanın hâlâ gerekli olup olmadığına karar veren denetimin içinde Windows, kurulu olan bir programa kurulu değil diyecektir.

<a id="unknown-publisher"></a>

**Windows neden “Bilinmeyen yayımcı” diyor?** InstallerClean kod imzalı değil ve Windows internetten indirilen dosyaları işaretliyor; bu yüzden ilk çalıştırmada SmartScreen genellikle “Windows kişisel bilgisayarınızı korudu” gösterir ve yayımcıyı bilinmeyen olarak listeler. Ücretli bir imzalama sertifikası her yıl para tutar ve ben bunun için ödeme yapmaktansa uygulamayı ücretsiz tutmayı yeğliyorum; bu yüzden açık kaynak yazılımları karşılıksız imzalayan SignPath Foundation'a başvurdum ve InstallerClean kabul edildi (bkz. [Kod imzalama politikası](#kod-imzalama-politikası)). Sertifika henüz düzenlenmedi, dolayısıyla şimdilik **Daha fazla bilgi**'ye, ardından **Yine de çalıştır**'a tıklayın. Bunu yapmak güvenlidir: kaynak kod herkese açık ve [Dosyanın kendisini denetleme](#dosyanın-kendisini-denetleme) bölümü, elinizdeki kopyanın yayımlanan dosyanın ta kendisi olduğundan nasıl emin olacağınızı anlatıyor.

**Windows 7 veya 8'de çalışır mı?** Hayır. Windows 10 sürüm 1607 ya da üzerini veya Windows 11'i gerektirir. Kurulum daha eskisine kurulmayı reddeder, taşınabilir yapı ile komut satırı da bunu söyleyip durur.

## Komut satırı

`installerclean-cli.exe` komut satırı sürümüdür: aynı tarama, Taşı ve Sil, penceresiz. Bitirene kadar geri dönmez, böylece bir betik ya da zamanlanmış görev onu bekleyebilir.

### Bayraklar

| Bayrak | Ne yapar | Ayrıca kabul ettiği |
|---|---|---|
| `/s` | Yalnızca tarar. Kaldıracaklarını, her birinin adı, boyutu ve nedeniyle listeler. Hiçbir şeyi kaldırmaz. | |
| `/d` | Tarar, yeniden denetler, sonra gereksiz dosyaları kalıcı olarak siler. | |
| `/m` | Tarar, yeniden denetler, sonra onları GUI'de kaydedilmiş klasöre taşır. | |
| `/m YOL` | Tarar, yeniden denetler, sonra onları `YOL` konumuna taşır; `YOL`, `C:\Windows\Installer` ve Windows sistem klasörlerinin dışında tam bir yol olmalıdır. İçinde boşluk varsa tırnak içine alın. | |
| `--help` | Kullanımı yazdırır ve `0` ile çıkar. | `/?`, `-h` |
| `--version` | Sürümü yazdırır ve `0` ile çıkar. | `-v` |
| `--notices` | InstallerClean'in içindeki üçüncü taraf çalışmalarının bildirimlerini ve lisanslarını yazdırır ve `0` ile çıkar. | |

Bayraklar büyük/küçük harfe duyarsızdır, dolayısıyla `/S` ve `/D` de `/s` ve `/d` kadar iyi çalışır. Çalıştırma başına bu bayraklardan yalnızca biri: birleştirilemezler ve `/s` ile `/d` ardından bir yol kabul etmez. `/noupdate`, bunlardan herhangi birine, öncesine ya da sonrasına eklenebilir ([Betik yazmadan önce](#betik-yazmadan-önce)).

Tarayan her çalıştırma, `/s` dahil, önce yarıda kalmış bir Taşı ya da Sil'in InstallerClean'in geçici klasöründe bıraktığı yükleyici dosyalarını, Windows izin veriyorsa, yerine koyar ve bunu söyler. `/d` ve `/m` sonra, pencerenin yaptığı gibi, işlem yapmadan önce her dosyayı yeniden denetler ([Nasıl çalışır](#nasıl-çalışır)).

Argümansız çalıştırın, kullanımı yazdırır ve `1` ile çıkar; böylece bayrağını düşüren zamanlanmış bir görev, sessizce hiçbir şey yapmak yerine görünür biçimde başarısız olur. Tanımadığı bir bayrak için bir hata satırı, ardından kullanımı yazdırır ve yine `1` ile çıkar. İçinde boşluk olan, tırnağa alınmamış bir taşıma yolu da sessizce kırpılmak yerine aynı şekilde geri çevrilir ve ileti size tırnak içine almanızı söyler.

### Çıkış kodları

Aracın `--help` içinde kendi belgelediği kodlar şunlar:

| Kod | Anlamı |
|---|---|
| `0` | Başarılı. Çalıştırma isteneni yaptı ve hiçbir şey başarısız olmadı. |
| `1` | Hiçbir şey işlenmedi. Çalıştırma başarısız oldu ya da geri çevrildi. |
| `2` | Kısmi. Bir kısmı işlendi, bir kısmı işlenmedi; yarıda basılan bir Ctrl+C de, bazı dosyalar bittikten sonra Windows Installer'ın 30 dakika boyunca meşgul kalması da buraya girer. |
| `75` | Geçici. Kendiliğinden geçen bir şey, hiçbir şey işlenmeden önce çalıştırmayı engelledi: kilidi tutan pencere ya da başka bir InstallerClean çalıştırması, 30 dakika boyunca meşgul kalan Windows Installer, her denetimde değişen kayıtları ya da yeniden başlatma bekleyen bir klasör değişikliği. Yazdırılan ileti hangisi olduğunu söyler. |
| `130` | Hiçbir şey işlenmeden önce Ctrl+C ile iptal edildi. |

`1`, başarısızlığın yanı sıra geri çevrilmeyi de kapsar ve geri çevrilme bir kusur değildir: yalnızca dolu olan bir hedef de, uygulamanın hiçbir şeye dokunmadan önce okuyamadığı bir kayıt defteri değeri de buraya düşer. `0`, hiçbir şeyin başarısız olmadığı anlamına gelir, geriye bir şey kalmadığı değil: `--help`, `--version` ve yalnızca tarama çalıştırması, tarama altmış sekiz dosya bulmuş da olsa hiç bulmamış da olsa `0` ile çıkar; işlem yapmadan önceki denetimin artık onaylamadığı bir dosya da olduğu gibi bırakılır ve bildirilir, başarısızlık olarak sayılmaz.

### Olay günlüğü

Her tarama, Silme ya da Taşıma, uygulama günlüğüne bir sonuç girişi yazar ve yanına bir ya da daha fazla bildirim ekleyebilir. Olay kimliği makineler için kararlı bir sözleşmedir, dolayısıyla bir RMM hiçbir metni ayrıştırmadan numaraya göre filtreleyebilir:

| Kimlik | Anlamı |
|---|---|
| `1000` | Başarılı |
| `1002` | Kısmi |
| `2000` | Atlandı, geçici |
| `4000` | Ağır başarısızlık |
| `3000` | Bildirim: tarama kurulu her ürünü kapsayamadı |
| `3001` | Bildirim: Windows'un beklediği dosyalar klasörde yok |
| `3002` | Bildirim: InstallerClean'in emin olamadığı dosyalar olduğu gibi bırakıldı |
| `3003` | Bildirim: InstallerClean'in emin olamadığı yerine geçilmiş dosyalar olduğu gibi bırakıldı |
| `3004` | Bildirim: tarama ya da bir Taşı ya da Sil öncesinde veya sırasında yapılan bir denetim, bir sürücü ya da paylaşımı beklemeyi bıraktı ve ona karşı hâlâ denetlemesi gereken dosyaları olduğu gibi bıraktı |
| `3005` | Bildirim: komut satırı aracı daha yeni bir sürüm buldu ve komutu onunla çalıştırıyor |
| `3006` | Bildirim: komut satırı aracı daha yeni bir sürüme kendini güncelleyemedi ve nedeni |
| `3007` | Bildirim: güncellenen kopyanın yerine InstallerClean'in daha yeni bir sürümü kurulmadı |
| `3008` | Bildirim: önceki bir Taşı ya da Sil'in InstallerClean'in geçici klasöründe bıraktığı dosyalar Installer klasörüne geri konuldu |
| `3009` | Bildirim: önceki bir Taşı ya da Sil'in InstallerClean'in geçici klasöründe bıraktığı dosyalar henüz geri konulamadı |
| `3010` | Bildirim: InstallerClean ayarlarını, raporunu ya da çökme günlüğünü kaydetmedi, çünkü klasörü ya da onu barındıran NoFaff klasörü bir bağlantı noktası (junction) ya da sembolik bağlantı |

`3000` bandı bir sonuç değil bir bildirimdir ve çalıştırma sonucu sayılmaz, bir istisnayla: güncellemesi başarısız olduktan sonra iptal edilen bir çalıştırma tek girişi olarak `3006`'sını yazar. Uygulamanın penceresi de `3008` ile `3009`'u yazar, pencere komut satırı gibi `3010`'u yazabilir ve ikisinden birinin güncellemesinin başlattığı daha yeni sürüm `3007`'yi yazar. Giriş türü, çalıştırmada ters giden bir şey olmadığında Bilgi, olduğunda Uyarı'dır; `4000` dahil: hiçbir şey Hata düzeyinde yazılmaz. **Olay günlüğü her zaman İngilizcedir**, makinenin görüntü dili ne olursa olsun; böylece bilinen bir ifadeye yapılan bir grep'in kararlı bir hedefi olur. Çevrilen kısım konsoldur: makinenin kendi dilini izler, boyutları ve tarihleri de kendi bölgesine göre biçimlendirir.

### Örnekler

Hiçbir şeyi kaldırmadan bir dosyaya denetim çıkarmak:

```
installerclean-cli /s > audit.txt
```

CLI'nin bir kopyası `C:\Tools` içindeyken `D:\InstallerBackup` klasörüne aylık taşıma:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

Görev, çalıştırma bitene kadar bloke olur ve çıkış kodunu Son Çalıştırma Sonucu olarak kaydeder; böylece bir RMM yukarıdaki kodlara dayanabilir.

PowerShell'den:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Bitti, hiçbir şey başarısız olmadı' }
    2       { 'Kısmi, çıktıyı denetleyin' }
    75      { 'Engellendi, sonra yeniden deneyin' }
    default { "Başarısız ($LASTEXITCODE)" }
}
```

### Betik yazmadan önce

- **Yeni kurulumlara verilen eski güncellemeler.** Bilgisayarlarınız güncellemeleri WSUS ya da paylaşımlı bir kurulum noktası üzerinden alıyorsa, önce [bu nota](#sysadmins) bakın.
- **Yükseltilmiş yetki gerektirir.** Hepsi gerektirir, `/s` dahil. Yükseltilmemiş bir komut isteminden Windows onu başlatmayı reddeder ve kabuğunuza `740` verir.
- **GUI'nin kaydettiği klasör kullanıcı başınadır.** SYSTEM ya da bir hizmet hesabı olarak çalışan bir görev onu göremez, dolayısıyla o çalıştırmaların `/m YOL` vermesi gerekir.
- **SYSTEM ağa makine hesabı olarak erişir**, dolayısıyla bir `\\sunucu\paylaşım` hedefi için o hesaba hak verilmesi gerekir.
- **Kendini günceller.** Taramadan önce GitHub'da daha yeni bir sürüm olup olmadığına bakar ve varsa onu indirir, komutu o sürümle çalıştırır. Soracak kimsenin olmadığı bir konsolda (zamanlanmış görev ya da yönlendirilmiş çıktı) sormadan günceller. Elinizdeki sürümü korumak için `/noupdate` ekleyin ya da görevin çalıştığı hesap için Hakkında'dan otomatik güncelleme denetimlerini kapatın.
- **`/d` ve `/m` Windows Installer'ı bekler.** Meşgulse (bir kurulum çalışıyor ya da bitmemiş, ya da bir kurulumdan sonra hizmeti hâlâ çalışıyor), ilk dosyadan önce ve çalıştırma sırasında yeniden meşgul olduğunda her seferinde beklerler. Ara vermeden 30 dakika meşgul kalırsa çalıştırma durur: henüz hiçbir dosya denenmediyse `75`, bir dosya başarısız olduysa ve hiçbiri yapılmadıysa `1`, bazı dosyalar yapıldıysa `2`. Yeniden başlatma bekleyen bir klasör değişikliği beklenmez: çalıştırma hemen `75` ile çıkar. Zamanlanmış bir göreve ya da RMM işine 30 dakikanın epey üzerinde bir zaman sınırı verin.
- **`/s` masaüstü uygulamasının yanında çalışır.** Makine genelindeki kilidi almaz, dolayısıyla uygulama açıkken tarama yapabilirsiniz. O sırada başka bir InstallerClean çalıştırması dosyaları yerine koyuyorsa `/s` onu bir dakikaya kadar bekler, sonra her durumda tarar. `/d` ve `/m` kilidi alır ve uygulamanın penceresi açıksa ya da kilidi başka bir InstallerClean çalıştırması veya kaldırıcı tutuyorsa hemen `75` ile çıkar.
- **Her şey stdout'a gider**, başladıktan sonra hatalar dahil. Metni ayrıştırmak yerine çıkış koduna dayanın. Çalışamayacağı bir bilgisayardaki geri çevirmeler (1607 sürümünden eski Windows 10 ya da .NET Framework 4.8'in olmaması) ve yanına yerleştirilmiş bir yapılandırma dosyası için olan geri çevirme stderr'e gider ve `1` ile çıkar.
- **Taşıma, yeniden adlandırmak yerine geri çevirir.** Hedefte o adda bir dosya zaten varsa, o dosya önbellekte bırakılır ve çıktıda adı verilir; toplu işin geri kalanı yine taşınır. Her dosyanın çakıştığı bir çalıştırma hiçbir şey işlemez ve `1` ile çıkar.
- **Yedek klasörünü boşaltan hiçbir şey yok.** `/m` yalnızca ekler. Onu ayrıca sizin temizlemeniz gerekir.
- **`taskkill /pid` düzgün bir iptal değildir.** Tek örnek kilidini bir sonraki çalıştırma kurtarır. Bir dosya işaretliyken öldürülen bir çalıştırma, onu bir sonraki tarama geri koyana kadar InstallerClean'in geçici klasöründe bırakır.
- **İlk çalıştırma bir olay günlüğü kaynağı kaydeder**, şurada: `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Onu yerinde bırakın: Olay Görüntüleyicisi bir girişin açıklamasını kaynağı üzerinden okur, dolayısıyla kaynağı kaldırmak, aracın daha önce yazdığı her girişi bilinmeyen kaynak hatasına çevirir.

### Neden `installerclean-cli`, `installerclean.exe` değil

`InstallerClean.exe` penceredir ve komut satırı argümanlarını yok sayar. `installerclean-cli.exe` gerçek bir konsol sürecidir, dolayısıyla bitene kadar komut istemini bloke eder, diğer her şey gibi yönlendirilir ve boruyla aktarılır. Kurulum ikisini de kurar. Taşınabilir indirme yalnızca GUI'dir; komut satırını penceresiz istiyorsanız `installerclean-cli.exe` dosyasını [sürümler sayfasından](../../releases/latest) tek başına indirin.

<a id="sysadmins"></a>
### Bilgisayarları WSUS ya da paylaşımlı bir kurulum noktası üzerinden yönetiyorsanız

*Bilgisayarlarınız güncellemelerini yalnızca Windows Update'ten ya da programların kendi güncelleyicilerinden alıyorsa bu sizin durumunuz değil: onlar bir programa en yeni güncellemeyi verir ve en yenisi çalışır.*

**Ne olabilir.** InstallerClean, taradığı sırada bilgisayardaki programlara bakar. Sonradan kurulan ya da yeniden kurulan bir programa, yerine daha yenisi geçmiş eski bir güncelleme verilirse, Windows'un o eski güncellemeden tuttuğu kopya gitmiş olacağından kurulum başarısız olabilir. Yalnızca Yerine geçilmiş olarak listelenen dosyalar söz konusudur. Bu durum yalnızca bu amaçla hazırlanmış test programlarıyla oluşturulabildi ve bildiren olmadı.

**Sizin durumunuz mu.** Bilgisayarlarınızdaki yeni kurulumlar güncellemelerini, hâlâ eski ve yerine geçilmiş olanları barındıran bir yerden alıyorsa evet:

- bir Updates klasörü olan paylaşımlı bir kurulum noktası (Office 2007, 2010, 2013 ve 2016 bu şekilde kurulabilir);
- yerine geçilmiş güncellemelerin hâlâ onaylı olduğu WSUS ya da Configuration Manager;
- sabit bir `.msp` güncelleme listesi kuran bir betik ya da paket;
- temizlikten sonra kurulan bir programa elle uygulanan eski bir güncelleme dosyası.

**Ne yapmalı.** Şunlardan biri:

- önce eski, yerine geçilmiş güncellemeleri kurulum klasöründen, WSUS onaylarından ya da güncelleme listesinden çıkarın, yalnızca güncel olanları bırakın, sonra InstallerClean'i çalıştırın. WSUS yerine geçilmiş güncellemeleri reddetmenize izin verir, Configuration Manager onları belirli bir süre sonra süresi dolmuş sayar ve Office 2013 ile 2016 için Microsoft en son güncellemeleri listeler;
- ya da Taşı'yı kullanın ve yedeği saklayın: bir kurulum bundan sonra başarısız olursa dosyaları `C:\Windows\Installer` içine geri koyun ve kurulumu yeniden çalıştırın;
- ya da o bilgisayarlarda InstallerClean kullanmayın.

## Erişilebilirlik

InstallerClean, tümüyle klavyeden ve bir ekran okuyucusuyla kullanılabilecek şekilde yapılmıştır.

- **Baştan sona klavyeyle kullanılabilir.** Uygulamanın yaptığı her şeye klavyeden ulaşılır ve ayrıntı pencerelerinin sütunları da klavyeden sıralanır, dolayısıyla burada hiçbir şey fare gerektirmez. Başlık çubuğu düğmeleri Windows'unkiler gibi davranır ve onlara Alt+Boşluk ya da Alt+F4 ile ulaşılır. Klavye odağı, nereye giderse gitsin görünür kalır.
- **Ekran Okuyucusu ve Sesli erişim.** Her denetim etiketlidir ve bir düğmenin üzerinde görünen sözcük, onu sesle çalıştıran sözcüktür. Bir Taşı veya Sil işlemi bittiğinde sonuç sesli okunur.
- **Okunmak için yapıldı.** Metin, koyu temanın her yerinde WCAG AA kontrastını karşılar.

Burada bir şey size engel oluyorsa, [bir konu açın](../../issues). Erişilebilirlik sorunlarını birer hata olarak ele alıyorum.

## Kod imzalama politikası

InstallerClean, ücretsiz kod imzalama için [SignPath Foundation](https://signpath.org) tarafından kabul edildi; bu, açık kaynak yazılımları imzalayarak onların makinenize bilinmeyen bir yayımcıdan gelmesine son veren bir program. Sertifikanın kendisi henüz düzenlenmedi, dolayısıyla buradaki indirmeler bugün imzasız ve Windows onlar için uyarı verecek.

Düzenlendiğinde her sürüm, SignPath'in istediği şu satırı taşıyacak: “free code signing provided by SignPath.io, certificate by SignPath Foundation”. Sertifika bana değil vakfa ait, çünkü bir sertifikanın tüzel bir kişiliğe düzenlenmesi gerekir ve tek kişilik bir proje tüzel kişilik değildir. Bu, InstallerClean'in onlara ait olduğu ya da imzalamanın ötesinde projeye karıştıkları anlamına gelmez.

**Roller.** InstallerClean'in bakımını tek bir kişi üstleniyor. Commit edenler ve gözden geçirenler, yani projeye kimin kod ekleyebileceği: ben. Onaylayanlar, yani bir sürümün imzalanmasına kimin izin verebileceği: ben.

## Gizlilik

InstallerClean'i bir bilgisayarda ilk kez çalıştırdığınızda, sonuç ekranında “Anonim rapor gönder” kutusu bulunur ve işaretini kaldırmazsanız rapor, o ekranı kapattığınızda gider. Nadir durumlarda sonraki bir çalıştırma bir takip raporu daha sunar, böylece ilk çalıştırmanın olduğu gibi bırakmak zorunda kaldığı dosyaların ikinci seferde temizlenip temizlenemeyeceğini görebilirim. Raporun içinde şunlar var: taramanın ne bulduğu, neyi neden olduğu gibi bıraktığı, taşıma mı silme mi yaptığınız, bunun ne kadar yer açtığı, ne kadar sürdüğü ve başarısız olan her şey; yanında uygulamanın sürümü, onu hangi dilde okuduğunuz, Windows'un hangi dile ayarlı olduğu, Windows sürümünüz ve rapor için üretilmiş rastgele bir kod, böylece rapor birden fazla kez gönderilirse yalnızca bir kez sayılır. Dosya adı yok, klasör adı yok, hesap adı yok, makinenizi tanımlayan hiçbir şey yok ve iki raporu birbirine bağlayabilecek hiçbir şey yok. Kutunun yanındaki küçük “i” raporun içinde neler olduğunu listeler, “Tam olarak neyin gönderildiğini gör” ise raporun kendisini gösterir. Bu sayfanın en üstündeki grafik bu raporlardan çizilir; böylece herkes, insanların gerçekte ne kadar yer kazandığını görebilir. Raporlar ayrıca uygulamanın kendi makinem dışındaki makinelerde çalışıp çalışmadığını ve neyi olduğu gibi bıraktığını bana söyler.

Reklam yok. Diğer bağlantılar yalnızca şunlardır: uygulama açılırken yapılan sürüm denetimi (GitHub'a tek bir istek; Hakkında penceresinden kapatabilirsiniz) ve GitHub'a ve gönlünüzden koparsa bağış yapabileceğiniz bir sayfaya götüren düğmeler. [Gizlilik politikasının](PRIVACY.md) tamamı (İngilizce).

## Neleri yapmaz

- WinSxS (`C:\Windows\WinSxS`) farklı kurallara sahip farklı bir klasördür. Onun için, yükseltilmiş bir komut isteminden `Dism /Online /Cleanup-Image /StartComponentCleanup` komutunu çalıştırın.
- Arka plan hizmeti yok, otomatik temizlik yok. Uygulama yalnızca siz başlattığınızda çalışır.
- Yüklü programlarınızı ya da Windows Installer veritabanını değiştirmez, yalnızca okur. Kayıt defterine iki şey yazar: girdilerinin Windows Olay Günlüğü'nde görünebilmesini sağlayan tek seferlik olay kaynağı kaydı (bir girdiyi ilk yazan hangisiyse onun yaptığı: komut satırı aracı ya da uygulama) ve ilk anonim raporun yalnızca bir kez sunulması için bu bilgisayarda ilk çalıştırmanın yapıldığını kaydeden bir değer.
- Kendiliğinden kurduğu iki bağlantı türü var: siz çalıştırdığınızda GitHub'ın sürümler sayfasında daha yeni bir sürüm olup olmadığına hızlıca bakması (bunu Hakkında penceresinden kapatabilirsiniz) ve bir bilgisayardaki ilk çalıştırmaya dair anonim bir rapor, nadir durumlarda da bir takip raporu (çalıştırmaya dair sayılar; adınızı ya da dosya adlarınızı içeren hiçbir şey yok); kutusunun işaretini kaldırırsanız bu rapor gönderilmez. Geri kalan her şey yalnızca siz söylediğinizde olur: GitHub belgelerine ve bir bağış sayfasına giden, tıklarsanız tarayıcınızda açılan bağlantılar.
- Araç çubuğu yok, paketlenmiş yazılım yok, reklam yazılımı yok.

## Alternatifler

Bu klasörü daha önce arattıysanız, büyük olasılıkla karşınıza çıkmış olan araç [PatchCleaner](https://www.homedev.com.au/free/patchcleaner) olacaktır. Bu işi ilk o yaptı, InstallerClean var olmadan önce on yıl boyunca yaptı, hâlâ gayet iyi gidiyor ve InstallerClean onsuz var olmazdı.

InstallerClean'i yaptım, çünkü PatchCleaner kapalı kaynaklı, Mart 2016'dan beri güncelleme almadı ve Adobe dosyalarını varsayılan olarak hariç tutuyor. Bu hariç tutmanın iyi bir nedeni var ve HomeDev bunu o zamanki sürüm notlarında açıkça söyledi:

> *“Önceki sürümlerde, PatchCleaner'ın Adobe Acrobat Reader yamalarını yanlışlıkla gerekli değilmiş gibi tanımladığı bilinen bir sorun var. Adobe, otomatik güncelleme konusunda kendine özgü bir şey yapıyor; öyle ki PatchCleaner ‘yetim’ yamaları yükleyici dizininden kaldırırsa, Adobe Reader'ın otomatik güncelleştirmeleri artık başarıyla kurulamıyor.”*
>
> [PatchCleaner sürüm notları, sürüm 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (İngilizce orijinalinden çevrilmiştir)

Onunla birlikte gelen filtre, bir dosyanın meta verisinde ve imzasında “Acrobat” sözcüğünü arar. Acrobat'ın en büyük suçlu olduğu makinelerde bu, alanın çoğu olabilir:

> *“Yetim `.msp` dosyalarını silmek için Patchcleaner'ı indirdim, ama görünüşe göre bu yalnızca 250 MB yer açacakmış. Dosyaların 29 GB'ı ‘filtreler tarafından hariç tutulmuş’, yani Patchcleaner pek işe yaramıyor gibi.”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (İngilizce orijinalinden çevrilmiştir)

İki araç arasındaki fark burada, her birinin Windows'tan ne istediğidir; Adobe hakkında bir görüş ayrılığı değil. Windows Installer'ın, bir ürüne *uygulanmış* yamaları veren listesi, yerine daha yeni bir yama geçmiş olanları dışarıda bırakır; dolayısıyla bu listeyi okuyan bir araç, yerine geçilmiş bir yamanın dosyasıyla, diğerleri gibi hiçbir şeyin sahiplenmediği bir dosya olarak karşılaşır. Adobe'ninkileri adından yakalayan şey, hariç tutma filtresidir. InstallerClean ise Windows'a yama durumunu sorar, dolayısıyla yerine geçilmiş bir yama öyle etiketlenmiş olarak gelir ve ona ne olacağına, adının ne dediğine değil Windows'un onun hakkında kaydettiğine bakılarak karar verilir. İkisi şöyle karşılaştırılır:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Son güncelleme | 2026 (etkin) | 3 Mart 2016 |
| Kaynak kod | Açık kaynak (Apache 2.0) | Kapalı kaynak |
| Çalışma zamanı | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | `msi.dll` içindeki Windows Installer API'si (süreç içi) | Windows Installer COM (VBScript ile süreç dışı) |
| Yerine geçilmiş yamalar | Windows Installer'ın yama kayıtlarından saptanır | Sahiplenilmemiş dosyalardan ayırt edilmez |
| Adobe dosyaları | Yerine geçilmiş yamalar saptanır ve etiketlenir | Varsayılan olarak açık bir ad filtresiyle hariç tutulur |

> **`Win32_Product` hakkında bir not:** Kurulu ürünleri listelemek için yaygın ama bozuk olan yaklaşım, sayım sırasında [her üründe MSI onarım işlemlerini tetikleyen](https://gregramsey.net/2012/02/20/win32_product-is-evil/) `Win32_Product` (WMI) yaklaşımıdır. Hem InstallerClean hem de PatchCleaner ondan kaçınır. InstallerClean `msi.dll` içindeki Windows Installer API'sini çağırır; PatchCleaner ise Windows Installer COM nesnesini kullanan bir yardımcı betik çalıştırır. O betiğin adı `WMIProducts.vbs`, bu da onu başka türlü gösteriyor; ama dosya, Microsoft'un kendi örnek betiğinin düzenlenmiş hâli ve WMI'ya değil Windows Installer'a soruyor. Onunla ilgili yanıltıcı olan tek şey adı.

<a id="recovery"></a>
## `C:\Windows\Installer` içinde bir dosya eksik kalırsa

Windows, o klasördeki bir dosyaya yalnızca ait olduğu programı güncellerken, onarırken ya da kaldırırken ihtiyaç duyar. Dosya eksikse ne olacağı türüne bağlıdır:

- **Bir kurulum programı** (`.msi`): Windows, hâlâ ulaşabiliyorsa bunun yerine programın özgün kurulum programını kullanır. Ulaşamıyorsa adım başarısız olur ve program olduğu gibi kalır.
- **Bir güncelleme** (`.msp`): bir onarım ya da sonraki bir güncellemenin kaldırılması o güncellemeyi fark ettirmeden geri alabilir ve program düzeltmelerini kaybeder.

InstallerClean bir dosyayı silinmesi güvenli dosyalar arasında yalnızca gerekli olmadığında listeler; ama bir dosyanın eksik olduğunu da anlar, dolayısıyla bulduklarını bir uyarı üçgeni ve buraya götüren bir bağlantıyla işaretler. Eksik bir `.msi` dosyasını geri koymak için:

1. Kurulu programınızın sürüm numarasını öğrenin (Ayarlar, Uygulamalar, Yüklü uygulamalar).
2. **O sürümün** yükleyicisini üreticisinden indirin. Daha yenisi işe yaramaz, önce kaldırmak da yaramaz: ikisi de devam edebilmek için kurulu olanı kaldırmak zorundadır ve eksik dosyaya ihtiyaç duyan adım tam da o kaldırma adımıdır.
3. Yükleyicinin adı `.msi` ile bitiyorsa Başlat menüsünü açın, `cmd` yazın, Komut İstemi'ne sağ tıklayın ve Yönetici olarak çalıştır'ı seçin. Sonra indirdiğiniz dosyanın yoluyla şunu yazın:

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   Yükleyiciyi her zamanki gibi açmak işe yaramaz: Windows bunun yerine aslının nerede olduğunu sorar.
4. Adı `.exe` ile bitiyorsa çalıştırın ve sunuyorsa Onar'ı seçin.
5. InstallerClean'de yeniden tarayın. Dosya yerine geldiğinde uyarı kaybolur.

Bunun dosyayı geri getirmesi ve ayarlarınıza dokunmaması beklenir, ancak Microsoft bunu garanti etmez. Aşağıdaki, onun kendi daha ayrıntılı açıklaması:

<details>
<summary>Microsoft'un daha ayrıntılı görüşü</summary>

*Aşağıdaki Microsoft alıntıları İngilizce orijinalindedir.*

Tam kılavuz: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Sorun hemen ortaya çıkmayabilir:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Dosyalar her makineye özgüdür, bu yüzden başka bir bilgisayardan kopyalayamazsınız:*
> "Missing files cannot be copied between computers because the files are unique."

*Dosya eksilmeden önce alınmış bir yedeğiniz varsa, Microsoft şu sırayla dört yol sayıyor:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Ve dördünün de püf noktası. Bu, bir sistem yedeği için geçerli; dosyaları kendinizin taşıdığı bir klasör için değil: onları doğrudan geri kopyalayabilirsiniz, klasöre kopyalarken Windows'un gösterdiği yönetici istemini onaylamanız yeter.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Önerilen kurtarma yöntemi ve onun açık sınırları:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Bir dosyanın eksik olmasının nedeni InstallerClean ise bunu bilmek isterim. [Bir konu açın](../../issues), düzelteyim.

## Gereksinimler

- Windows 10 (sürüm 1607 / derleme 14393 veya üzeri) ya da Windows 11
- .NET Framework 4.8; Windows 10'a 1903 sürümünden beri dahildir, Windows 11'de her zaman vardır. Bu olmayan daha eski bir Windows 10'da kurulum ve uygulama bunu söyler ve Microsoft'un indirme sayfasına bağlantı verir.
- 64 bit Windows. Kurulum 32 bit sistemlere kurulmaz ve bunu size söyler.
- Kurulum için ve uygulama için yönetici hakları (`C:\Windows\Installer` klasörünü yalnızca bir yönetici değiştirebilir)

Kurulum, taşınabilir ve CLI yapı seçenekleri için [İndirme](#indirme) bölümüne bakın.

## Kaynaktan derleme

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Testleri çalıştırın:

```
dotnet test src/InstallerClean.Tests/
```

## Katkıda bulunma

Bir hata mı buldunuz ya da bir öneriniz mi var? [Bir konu açın](../../issues) ya da bir [tartışma](../../discussions) başlatın. Çekme istekleri memnuniyetle karşılanır. Lütfen göndermeden önce `dotnet test` çalıştırın.

Uygulama, kurulum, komut satırı ve bu README 17 dilde geliyor, ayrıca bir de Arapça README var. Uygulamada, kurulumda ve komut satırında Japoncanın ve Felemenkçenin tamamı coolvitto ile RijckAlex'ten geldi, İtalyanca ise kendi makine çevirimin bovirus tarafından düzeltilip onaylanmış hâli; üçü de bu dilleri ana dili olarak konuşuyor. Geri kalanı kendi makine çevirilerim. Her dildeki her README benim. Onlara epey emek verdim, ama kusursuz olmayacaklar; her birini ana dili o olan biri denetleyene kadar bekletmektense oldukları gibi yayımlamaya karar verdim. İngilizceyi ve bu dillerden birini biliyorsanız ve geliştirilebilecek bir şey fark ederseniz, bunu bir [konu](../../issues/new?template=translation_review.md), bir çekme isteği ya da bir [tartışma](../../discussions) yoluyla duymaktan memnuniyet duyarım.

## Projeyi destekleyin

InstallerClean biraz yer açarsa ve cömert hissediyorsanız, [küçük bir bağış](https://nofaff.netlify.app/support) beni gerçekten mutlu eder. Uygulamada aynı yere götüren bir ❤️ düğmesi var. Her miktar minnetle kabul edilir. Şimdiye dek bağış yapan herkese çok teşekkürler. Çok büyük bir emek oldu ve buna değdiğine sevindim.

## Yıldız geçmişi

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="InstallerClean'in GitHub yıldızlarının zaman içindeki değişimini gösteren çizgi grafik" src="docs/star-history-light.svg" width="800" />
</picture>

## Lisans

[Apache 2.0](LICENSE)

InstallerClean, başka projelerden yazı tipleri, simgeler ve kod içerir; her biri kendi lisansı altındadır ve hepsi [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES) dosyasında listelenmiştir. Her indirme bu dosyanın metnini taşır: uygulama onu Hakkında penceresinden gösterir, `installerclean-cli --notices` ise yazdırır.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Keyfini çıkarın!
