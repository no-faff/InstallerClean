<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <strong>Bahasa Indonesia</strong> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Alat sumber terbuka untuk membersihkan dengan aman <code>C:\Windows\Installer</code>, folder Windows tersembunyi yang diam-diam menggerogoti ruang disk Anda.</strong></p>

<p align="center"><em>Cukup dipakai sesekali. Siapa tahu ada ruang yang bisa dihemat. Lalu lanjutkan kegiatan Anda, dengan perasaan bersih.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Lisensi: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.0-blue" alt="Rilis GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-158k-brightgreen" alt="Total unduhan"></a>
</p>

- **Apa ini:** `C:\Windows\Installer` adalah folder tersembunyi tempat Windows menyimpan penginstal dan pembaruan program yang dipasang dari paket `.msi`, seperti Adobe Acrobat Reader, LibreOffice dan runtime Visual C++ yang dibawa serta oleh perangkat lunak lain. Lama-kelamaan, di folder itu menumpuk file yang tidak lagi diperlukan oleh apa pun di PC. Pembersihan Disk dan Sensor Penyimpanan, bawaan Windows, tidak menyentuhnya, begitu pula pembersih pihak ketiga seperti CCleaner dan BleachBit. InstallerClean mengerjakan satu tugas itu saja: menemukan file-file tersebut, lalu menghapusnya atau memindahkannya ke cadangan.

- **Layak diluangkan beberapa menit:** Jalankan, terutama kalau alat ruang disk seperti [WinDirStat](https://github.com/windirstat/windirstat), WizTree atau TreeSize menunjukkan bahwa `C:\Windows\Installer` berukuran besar, atau Anda sekadar perlu lebih banyak ruang di drive C: Anda. Aplikasi langsung memindai begitu dibuka, biasanya dalam hitungan detik, dan menampilkan berapa banyak yang bisa dikosongkan. Menghapus file cukup satu klik dan satu klik lagi untuk konfirmasi. Coba saja: kebanyakan PC punya ruang yang bisa dikosongkan, dan Anda tidak perlu tahu apa saja file-file itu.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-1-light.svg"><img src="docs/quotes/id-1-light.svg" width="400" alt="Legally_Alienated, YouTube (diterjemahkan dari teks asli bahasa Inggris): Wah, barusan berhasil mengosongkan hampir 200GB ruang disk - aku menghabiskan berjam-jam mencari tahu ke mana perginya ruang disk di PC-ku yang umurnya hampir 10 tahun - sekarang aku tahu dan bisa membereskannya, makasih banyak"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-2-light.svg"><img src="docs/quotes/id-2-light.svg" width="400" alt="Seorang donatur yang baik hati (diterjemahkan dari teks asli bahasa Inggris): Mudah dipasang dan dipakai, dan petunjuknya jelas. Kerja bagus!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-3-light.svg"><img src="docs/quotes/id-3-light.svg" width="400" alt="Seorang donatur yang baik hati (diterjemahkan dari teks asli bahasa Inggris): Menghemat 12 GB dalam 1 menit. Mantap."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-4-light.svg"><img src="docs/quotes/id-4-light.svg" width="400" alt="BSRider, r/sysadmin (diterjemahkan dari teks asli bahasa Inggris): Saya sarankan pakai InstallerClean [...] karena ada opsi khusus CLI (atau portable kalau mau GUI) yang bisa langsung di-script lewat tugas terjadwal [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-5-light.svg"><img src="docs/quotes/id-5-light.svg" width="400" alt="leehelck4606, YouTube (diterjemahkan dari teks asli bahasa Inggris): aku dapet balik 4 gb pakai ini. nggak banyak, tapi lumayan."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/id-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/id-6-light.svg"><img src="docs/quotes/id-6-light.svg" width="400" alt="Seorang donatur yang baik hati (diterjemahkan dari teks asli bahasa Inggris): Terima kasih untuk aplikasinya! Sekarang laptopku bisa terus dipakai!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-id-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-id-light.svg" />
    <img alt="Diagram batang berapa banyak laporan yang mengosongkan ruang dan berapa banyak yang mereka kosongkan" src="docs/reports-id-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Berapa banyak ruang:** Diagram di atas menunjukkan hasil laporan opsional yang dikirim lewat aplikasi (terima kasih, semuanya). Dari <!-- reports-freedpct-start -->64%<!-- reports-freedpct-end --> yang mengosongkan ruang, median yang dikosongkan adalah <!-- reports-median-start -->1,5 GB<!-- reports-median-end -->. Itu file-file yang mungkin tak pernah Anda tahu ada, yang hanya diam memakan ruang. <!-- reports-over5gb-start -->20,6%<!-- reports-over5gb-end --> dari *semua* mesin mengosongkan 5 GB atau lebih, dan sebagian mengosongkan ratusan GB. Makin banyak perangkat lunak berbasis MSI yang Anda pasang, makin banyak pula file tak diperlukan yang menumpuk.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Klik untuk melihat</kbd> seperti apa diagramnya jika laporan itu gambaran persis dari semua 158.144 unduhan</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-id-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-id-scaled-light.svg" />
      <img alt="Diagram batang tentang berapa banyak unduhan yang akan mengosongkan ruang dan seberapa banyak, diperbesar dari laporan" src="docs/reports-id-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Apakah aman:** Ya. InstallerClean mencantumkan sebuah file hanya kalau catatan Windows Installer, yang dibaca dengan dua cara, menunjukkan bahwa tidak ada yang terpasang di PC yang memerlukannya, dan ia memeriksa setiap file sekali lagi tepat sebelum memindahkan atau menghapusnya. Apa pun yang tidak bisa dipastikannya, dibiarkannya apa adanya. Rinciannya ada di [Cara kerjanya](#cara-kerjanya). InstallerClean sudah diunduh lebih dari 150.000 kali, dan lebih dari 6.000 PC telah mengirim laporan opsional yang terperinci tentang bagaimana proses pertamanya berjalan. Dari [issue](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) yang diajukan orang, tidak satu pun yang melaporkan aplikasi ini merusak sesuatu; setiap kali aplikasi keliru soal file, kekeliruannya ada di sisi yang berhati-hati, dan itu sudah diperbaiki. Kalau Anda mengelola PC lewat WSUS atau titik instalasi bersama, [baca ini dulu](#sysadmins).
- **Tak ada apa pun tentang Anda:** Sumber terbuka (Apache 2.0). Tanpa akun, tanpa iklan, tanpa pelacakan, dan tidak ada yang berjalan di latar belakang, kecuali jika Pindahkan atau Hapus permanen terhenti di tengah jalan: saat itu sebuah tugas yang berjalan saat Windows dimulai mengembalikan file-nya. Aplikasi memeriksa apakah ada versi yang lebih baru di GitHub saat Anda menjalankannya, dan itu bisa Anda matikan, lalu saat pertama kali Anda menjalankannya di sebuah PC, aplikasi mengirim satu laporan anonim tentang bagaimana prosesnya berjalan (dan, dalam kasus langka, satu laporan susulan), kecuali Anda menghapus centang kotak di layar hasil.
- **Dapatkan:** [Unduh rilis terbaru](../../releases/latest). Jalankan; lewati [peringatan apa pun yang ditampilkan Windows](#unknown-publisher) dan [permintaan administrator](#admin). Pindahkan atau hapus apa yang ditemukannya. Selesai.

[![Dukung saya di Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Daftar isi

- [Folder yang tak pernah diberitahukan kepada Anda](#folder-yang-tak-pernah-diberitahukan-kepada-anda)
- [Mencari bantuan](#mencari-bantuan)
- [Apa yang dilakukan InstallerClean](#apa-yang-dilakukan-installerclean)
- [Tangkapan layar](#tangkapan-layar)
- [Cara kerjanya](#cara-kerjanya)
- [Unduh](#unduh)
  - [Memeriksa unduhannya sendiri](#memeriksa-unduhannya-sendiri)
- [FAQ](#faq)
- [Baris perintah](#baris-perintah)
  - [Jika Anda mengelola PC lewat WSUS atau titik instalasi bersama](#sysadmins)
- [Aksesibilitas](#aksesibilitas)
- [Kebijakan penandatanganan kode](#kebijakan-penandatanganan-kode)
- [Privasi](#privasi)
- [Apa yang tidak dilakukannya](#apa-yang-tidak-dilakukannya)
- [Alternatif](#alternatif)
- [Jika ada file yang hilang dari C:\Windows\Installer](#recovery)
- [Persyaratan](#persyaratan)
- [Membangun dari kode sumber](#membangun-dari-kode-sumber)
- [Berkontribusi](#berkontribusi)
- [Dukung proyek ini](#dukung-proyek-ini)
- [Riwayat bintang](#riwayat-bintang)
- [Lisensi](#lisensi)

---

## Folder yang tak pernah diberitahukan kepada Anda

Di setiap PC Windows ada folder tersembunyi bernama `C:\Windows\Installer`. Setiap kali Anda memasang perangkat lunak yang menggunakan sistem Windows Installer, atau menerapkan patch untuk Microsoft Office, Adobe Acrobat, Visual Studio atau aplikasi berbasis `.msi` lainnya, salinan penginstal atau file patch `.msp` tersebut masuk ke folder ini, dan menetap di sana.

Saat patch yang lebih baru menggantikan yang lama, keduanya tetap ada. Begitu pula penginstal perangkat lunak yang sudah lama Anda copot. DISM ditujukan untuk folder yang sama sekali berbeda. Seiring waktu, folder ini membesar: 1 GB, 5 GB, 20 GB, 50 GB. Pada mesin dengan perangkat lunak yang banyak memakai MSI (Acrobat sering jadi biang keladinya), ukurannya bisa [melampaui 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Ini bukan file sementara yang terisi kembali dengan sendirinya. Ini benar-benar beban mati: penginstal lama dari perangkat lunak yang sudah tidak ada dan patch yang sudah diganti berkali-kali. Sekali dibuang, file-file ini tidak akan muncul lagi.

InstallerClean menemukan file yang tidak diperlukan dan menyingkirkannya dengan aman.

## Mencari bantuan

Jika Anda pernah mencari bantuan soal folder ini, Anda mungkin tahu bagaimana ceritanya. Seseorang dengan 180 GB di `C:\Windows\Installer` bertanya cara membersihkannya. Dia [disuruh menjalankan Pembersihan Disk](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Dia mencobanya. Pembersihan Disk mengosongkan 600 MB, tak sedikit pun dari folder tersebut (karena Pembersihan Disk tidak menyentuh `C:\Windows\Installer`). Utasnya pun sepi.

> *"Semua utas yang saya temukan cenderung menyarankan hal-hal yang sama yang tidak menyelesaikan masalah, lalu mati begitu saja."*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (diterjemahkan dari teks asli bahasa Inggris)

Atau mereka disuruh untuk tidak menyentuhnya sama sekali. Di satu utas, seseorang dengan folder Installer 60 GB disuruh: ["jangan diutak-atik."](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Ketika dia bertanya lalu dia harus bagaimana, jawabannya: *"Barusan sudah saya bilang."*

Saran yang biasa diberikan mencampuradukkan dua hal yang berbeda. Menghapus file secara sembarangan membuat Anda tidak lagi bisa memperbarui atau mencopot program pemilik file-file itu. Hanya menghapus file yang tidak diakui oleh apa pun di mesin ini, atau yang menurut catatan Windows sudah digantikan, tidak berakibat begitu. InstallerClean melakukan yang kedua.

## Apa yang dilakukan InstallerClean

1. **Memindai** `C:\Windows\Installer` untuk mencari file `.msi` dan `.msp`
2. **Menanyakan** kepada Windows Installer apa yang masih diperlukan, dan membaca catatan yang sama dari registri juga
3. **Membiarkan apa adanya** setiap file yang masih diperlukan sebuah program, dan apa pun yang tidak bisa dipastikan oleh kedua pembacaan itu
4. **Memberi tahu berapa banyak yang bisa Anda kosongkan**, dan berapa banyak yang dibiarkannya apa adanya, dengan jendela detail opsional yang mencantumkan setiap file
5. **Menghapus file yang tidak diperlukan**: pindahkan ke folder cadangan pilihan Anda, atau hapus permanen

## Tangkapan layar

<p>
  <img src="docs/screenshots/id/01-initial-scan.webp" alt="Layar splash dengan logo InstallerClean saat pemindaian selesai" width="900"><br>
  <em>Pemindaian awal.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/02-main-window.webp" alt="Jendela utama yang menampilkan 109 file tidak diperlukan untuk dibersihkan (5,56 GB) dan 34 file dibiarkan apa adanya (785,8 MB), dengan kotak folder cadangan serta tombol Hapus permanen dan Pindahkan" width="900"><br>
  <em>Hasil: berapa banyak yang bisa dihapus, berapa banyak yang dibiarkan apa adanya.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/03-details-safe-to-delete.webp" alt="Jendela file tidak diperlukan yang mencantumkan file yang bisa dihapus, diurutkan menurut ukuran, beserta alasan tiap file bisa dihapus dan detail untuk file yang dipilih" width="900"><br>
  <em>Detail file yang bisa dihapus: alasan tiap file tidak lagi diperlukan, dan apa yang dikatakan file itu tentang dirinya sendiri.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/04-details-left-alone.webp" alt="Jendela file yang dibiarkan apa adanya, mencantumkan program yang terpasang, dengan detail yang dibawa paket terpilih tentang dirinya sendiri" width="900"><br>
  <em>Detail file yang dibiarkan apa adanya: program yang menurut Windows memiliki tiap file, dan apa yang dikatakan file itu tentang dirinya sendiri.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/05-move-dialog.webp" alt="Konfirmasi pemindahan yang menanyakan apakah akan memindahkan 109 file (5,56 GB) ke folder cadangan yang dipilih" width="900"><br>
  <em>Konfirmasi sebelum menjalankan salah satu tindakan. Pindahkan mencadangkan file ke folder pilihan Anda. Atau hapus permanen.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/06-moving.webp" alt="Overlay kemajuan saat pemindahan berjalan: 74 dari 109 file (62%), file yang sedang dipindahkan, dan tombol Batal" width="900"><br>
  <em>Pemindahan sedang berjalan. Ke drive yang sama prosesnya seketika. Ke drive lain, makin besar GB-nya makin lama.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/07-success-done.webp" alt="Overlay keberhasilan yang menampilkan 5,56 GB dikosongkan, dengan 109 file dipindahkan ke folder cadangan dan catatan untuk menghapus folder itu setelah semuanya baik-baik saja" width="900"><br>
  <em>Selesai. Ruangnya kembali. File tercadangkan sampai Anda yakin semuanya baik-baik saja. Setelah itu hapus folder cadangannya.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/id/08-scanned-again-all-clean.webp" alt="Overlay semua bersih setelah pemindaian ulang: tidak ada yang perlu dibersihkan di C:\Windows\Installer" width="900"><br>
  <em>Setelah pemindaian ulang. Tidak ada lagi yang perlu dibersihkan.</em>
  <br><br>
</p>

## Cara kerjanya

Ketika Windows Installer memasang sebuah program, ia menyimpan salinan penginstal (sebuah file `.msi`) di `C:\Windows\Installer` dan, ketika menerapkan sebuah pembaruan (patch `.msp`), ia menyimpan salinan itu juga. Windows Installer memakai salinan-salinan itu setiap kali program tersebut kelak diperbaiki, diperbarui atau dicopot, dan karena itulah semuanya tetap ada lama setelah pemasangan selesai. Salinan yang tidak lagi diperlukan apa pun juga tetap ada, misalnya milik program yang sudah dicopot dan pembaruan lama yang sudah digantikan oleh yang lebih baru.

InstallerClean mencantumkan sebuah file sebagai aman dihapus karena salah satu dari dua alasan:

- **Terisolasi:** tidak ada yang mengakuinya di PC. Tidak ada program terpasang dan tidak ada pembaruan terdaftar yang menyebutnya.
- **Digantikan:** Windows mencatat bahwa pembaruan yang lebih baru menggantikannya, dan tidak ada program di sini yang bisa kembali ke file itu. Windows menyimpan file seperti itu sampai setiap program pemiliknya dicopot, atau pembaruannya dicopot dari semuanya, sehingga PC yang sudah lama memakai Adobe Acrobat bisa menyimpan beberapa file seperti itu.

InstallerClean mengetahui program yang dicatat Windows Installer di PC saat pemindaian berlangsung, dan semua yang di bawah ini menyangkut program-program itu.

### Menentukan file mana yang tidak diperlukan oleh apa pun

**Aplikasi bertanya kepada Windows Installer, dan membaca catatan yang sama dengan cara kedua.** Aplikasi menanyakan kepada Windows Installer, lewat API-nya di `msi.dll`, setiap program yang terpasang di PC, di setiap akun, dan setiap pembaruan yang terdaftar untuk masing-masing, beserta file cache yang disebut masing-masing. Windows menyerahkan catatan ini satu per satu sampai ia mengatakan tidak ada lagi, dan daftar yang berhenti di tengah tampak persis seperti daftar yang sampai ke ujung. Jadi InstallerClean juga membaca catatan yang sama langsung dari registri, untuk setiap akun, tempat sebuah kunci menyerahkan seluruh daftarnya sekaligus, dan menanyakan setiap program yang disebut registri dan terlewat oleh pembacaan pertama. Pembacaan kedua hanya bisa menambah apa yang masih diperlukan.

**Aplikasi mencocokkan setiap catatan dengan file-nya sendiri, bukan dengan ejaan namanya.** Sebuah catatan menyebut file cache-nya dengan sebuah jalur, dan file yang sama bisa dijangkau lewat beberapa jalur (nama pendek, sebuah tautan, rute lain ke folder yang sama). InstallerClean menanyakan kepada Windows file mana di disk yang sebenarnya dimaksud tiap jalur, dan membandingkan file, bukan nama. Kalau Windows tidak mau mengidentifikasi file sebuah catatan, atau tidak mau mengatakan ke mana sebuah jalur yang tercatat menunjuk, tidak ada satu pun file yang ditemukan di isi folder yang dicantumkan kali itu, karena salah satunya bisa jadi file yang dimaksud catatan tersebut.

**Aplikasi bertanya dari ujung yang lain juga.** File Terisolasi ditentukan oleh sesuatu yang tidak ada, dan kegagalan InstallerClean menemukan sebuah catatan akan tampak sama saja. Jadi sebelum mencantumkan sebuah penginstal yang tak diakui, aplikasi membuka file-nya, membaca untuk program apa file itu, dan menanyakan kepada Windows apakah program itu terpasang. Kalau terpasang, file-nya dibiarkan, kecuali setiap pemasangan program itu terbukti memakai file yang berbeda. Aplikasi juga membandingkan file itu dengan tempat-tempat asal tiap program dipasang, karena sebuah program bisa kembali ke sana. File pembaruan yang tak diakui ditanyai pembaruan yang mana, dan dibiarkan selama Windows masih mendaftarkan pembaruan itu, kecuali salinan cache milik pembaruan terdaftar itu adalah file lain yang memang ada. File yang tidak bisa dibuka, diidentifikasi atau dibandingkan tetap dibiarkan. Drive jaringan atau folder bersama yang tidak menjawab tepat waktu tidak ditunggu lagi pada pemindaian itu: setiap file yang bergantung padanya dibiarkan, dan InstallerClean menyebut nama drive atau folder bersama itu supaya Anda bisa memindai lagi setelah drive atau folder itu merespons.

**Pembaruan yang digantikan dicantumkan hanya kalau tidak ada program yang bisa kembali memerlukannya.** Sebuah pembaruan bisa terdaftar untuk beberapa program dan digantikan hanya pada satu di antaranya. Jadi file Digantikan dicantumkan hanya kalau:

- Windows mencatat bahwa pembaruan itu tidak bisa dicopot;
- setiap program di PC sudah ditanya apakah memiliki pembaruan itu, dan tidak satu pun masih menerapkannya;
- program yang disebut oleh file pembaruan itu sendiri juga sudah ditanya;
- tidak satu pun program yang memiliki pembaruan itu, atau yang disebutnya, memiliki pembaruan apa pun yang menurut Windows bisa dicopot, karena membatalkan salah satunya bisa kembali memerlukan file yang lama;
- tidak ada program terpasang yang belum memiliki pembaruan itu padahal masih bisa menerimanya.

Kalau salah satu dari itu tidak bisa dijawab, file-nya dibiarkan dan, kalau pemindaian sama sekali tidak bisa memastikan sebuah program atau sebuah catatan, tidak ada file Digantikan yang dicantumkan kali itu.

**Kalau yang terbaca tidak cukup, aplikasi tidak mencantumkan apa pun.** Daftar program atau pembaruan yang hasilnya tidak terbaca, yang ditolak Windows atau yang tidak pernah berakhir menghentikan pemindaian, setelah aplikasi mencoba lagi. Begitu pula folder yang isinya tidak bisa dibaca seluruhnya, dan catatan yang sama sekali tidak menunjuk ke file di folder itu. InstallerClean mengatakan sebabnya, dan tidak mencantumkan apa pun.

**Aplikasi membiarkan apa pun yang mungkin sedang berubah.** Aplikasi membaca isi folder sebelum membaca catatan, jadi file yang ditambahkan sesudahnya bukan kandidat. Kalau Windows Installer sedang sibuk saat pemindaian dimulai (dengan Windows Update, atau sebuah program yang sedang dipasang atau dicopot), sebuah pemasangan belum selesai, atau perubahan pada folder menunggu mulai ulang, aplikasi membiarkan setiap file tak diakui kali itu dan meminta Anda memindai lagi. File tak diakui yang berubah setelah pemindaian dimulai juga tetap, dinilai dari cap waktunya dan dari jurnal perubahan NTFS, yang juga menangkap file yang disalin ke folder itu dengan cap waktu lama. Kalau jam PC mundur selama pemindaian, hanya file tak diakui yang menurut jurnal perubahan tidak berubah yang dicantumkan.

**Aplikasi hanya menyentuh file `.msi` dan `.msp` yang berada langsung di `C:\Windows\Installer`.** Aplikasi tidak masuk ke subfolder, dan membiarkan file apa pun yang berupa tautan, atau yang menurut Windows sebenarnya berada di luar folder.

<details>
<summary>Panggilan Windows Installer yang dipakainya</summary>

- `MsiEnumProductsEx` untuk mendapatkan daftar setiap program yang terpasang, dan sekali lagi dengan satu kode produk untuk menanyakan apakah satu program tertentu terpasang
- `MsiEnumPatchesEx` untuk mendapatkan daftar pembaruan yang terdaftar, baik per program maupun untuk seluruh PC
- `MsiGetProductInfoEx` untuk membaca nama sebuah program, file cache yang disebutnya, dan apakah ia salah satu dari beberapa pemasangan program yang sama
- `MsiGetPatchInfoEx` untuk membaca keadaan sebuah pembaruan, apakah Windows bisa mencopotnya, dan file cache yang disebutnya
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` dan `MsiSourceListGetInfo` untuk membaca dari mana tiap program dipasang
- `MsiDeterminePatchSequence` untuk menanyakan apakah sebuah pembaruan yang digantikan masih akan berlaku pada program yang tidak memilikinya
- `MsiGetSummaryInformation` dan `MsiSummaryInfoGetProperty` untuk membaca dari sebuah file pembaruan program mana saja yang bisa menerimanya
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` dan `MsiRecordGetString` untuk membaca dari sebuah file penginstal program yang dituju

</details>

### Saat Anda menekan Pindahkan atau Hapus permanen

**Aplikasi memeriksa lagi lebih dulu.** Tidak ada yang terjadi sampai Anda mengonfirmasi. Setelah itu InstallerClean menunggu sampai Windows Installer tidak sibuk, lalu mengulang seluruh proses penentuan itu pada setiap file yang dicantumkan, dengan membaca ulang catatannya, sambil mengawasi catatan Windows Installer di registri. Kalau catatan itu berubah selama pemeriksaan, aplikasi memeriksa lagi. File yang tidak dikonfirmasi oleh pemeriksaan kedua dibiarkan apa adanya, dan layar akhir menyebutkan berapa banyak. Jendela menunggu Windows Installer selama yang diperlukan, dengan tombol Batal tersedia; baris perintah menunggu sampai 30 menit ([Sebelum Anda memasukkannya ke dalam skrip](#sebelum-anda-memasukkannya-ke-dalam-skrip)).

**Lalu aplikasi menangani satu file pada satu waktu.** Untuk setiap file, aplikasi:

1. membuka file itu sehingga tidak ada program lain yang bisa membukanya, dan memeriksa bahwa itu masih file yang dibaca pemeriksaan tadi;
2. memindahkannya dari tempatnya ke folder sementara InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, dan melihat catatan serta Windows Installer sekali lagi. Windows Installer mencatat bahwa ia akan memakai sebuah file sebelum mencarinya, jadi selama catatannya tidak berubah, file yang sedang berada di luar tempatnya belum dipakai;
3. menghapusnya, atau memindahkannya lebih lanjut ke folder cadangan Anda.

Kalau ada yang berubah atau salah di tengah jalan, file langsung dikembalikan ke tempat semula, dan InstallerClean memeriksa lagi sebelum melanjutkan. Hanya satu file yang berada di luar tempatnya pada satu waktu, dan hanya di antara langkah 2 dan 3. InstallerClean tidak mengambil kunci milik Windows Installer sendiri selama bekerja, jadi pemasangan yang dimulai pada saat itu tidak tertahan: InstallerClean melihatnya saat memeriksa berikutnya, mengembalikan file apa pun yang sedang dikeluarkannya, dan menunggu.

**Aplikasi menjaga PC tetap terjaga selama Pindahkan atau Hapus permanen berjalan.** Aplikasi meminta Windows agar tidak membiarkan PC tidur dengan sendirinya, dan menarik kembali permintaan itu saat prosesnya selesai. Layar tetap bisa mati, dan menutup penutup laptop atau memilih Tidur tetap membuat PC tidur.

**Pindahkan adalah cadangan yang bisa Anda kembalikan.** Sebelum mulai, InstallerClean memeriksa folder cadangan: jalur lengkap, bukan di dalam `C:\Windows\Installer` atau folder sistem Windows, tempat yang bisa ditulisi file dan dibaca kembali, dengan ruang cukup untuk file-nya kalau akan dipindahkan ke drive lain. Di drive yang sama, Pindahkan hanyalah mengganti nama, jadi ruangnya tidak kembali sampai Anda menghapus cadangannya. Ke drive lain, aplikasi menyalin setiap file, memeriksa bahwa salinannya lengkap dan sudah di disk, dan baru kemudian menghapus aslinya. Kalau folder cadangan sudah berisi file dengan nama yang sama, aplikasi tidak mengganti apa pun: ia membiarkan keduanya di tempatnya dan menyebut file itu, sehingga setiap file yang dipindahkannya bisa kembali dengan namanya sendiri. Kalau pemasangan, pembaruan atau perbaikan di kemudian hari ternyata memerlukan salah satunya, Anda perlu mengembalikan file-nya ke `C:\Windows\Installer`.

### Jika Pindahkan atau Hapus permanen terhenti di tengah jalan

Kalau listrik mati, aplikasi ditutup atau Windows tidak mengizinkan file dikembalikan, sebuah file bisa tertinggal di folder sementara InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Windows Installer tidak bisa memakai file di sana dan mungkin masih memerlukannya, jadi jangan dihapus. InstallerClean mengembalikannya:

- pada pemindaian berikutnya, sebelum mencantumkan apa pun;
- saat Windows dimulai atau saat Anda masuk berikutnya, lewat tugas terjadwal yang, bila memungkinkan, dibuat oleh setiap Pindahkan atau Hapus permanen, entah Anda membuka InstallerClean lagi atau tidak. Tugas itu dihapus begitu tidak ada lagi yang perlu dikembalikan, atau setelah 30 hari;
- ketika InstallerClean dicopot.

Mengembalikan file tidak mengganti apa pun. Kalau sebuah file tidak bisa dikembalikan, InstallerClean menyebut file yang mana, mengapa file itu ada di sana dan bagaimana Anda bisa mengembalikannya sendiri.

## Unduh

Tiga varian, pilih salah satu:

- **Portable** (`InstallerClean-portable.exe`): satu file. Tanpa pemasangan, tanpa program pencopot: klik dua kali dan aplikasi berjalan. Simpan file-nya di suatu tempat untuk lain kali, atau hapus setelah Anda selesai.
- **Setup** (`InstallerClean-3.9.0-setup.exe`): penginstal Windows biasa. Menambahkan entri di menu Mulai dan program pencopot. Tertata rapi di daftar Program agar mudah ditemukan enam bulan dari sekarang, atau dijalankan lebih sering dari itu kalau Anda banyak memasang dan mencopot perangkat lunak.
- **CLI** (`installerclean-cli.exe`): versi baris perintah tersendiri, satu file. Tanpa pemasangan, tanpa program pencopot. Taruh di sebuah komputer klien, jalankan pemindaian atau pembersihan, lalu hapus. Dibuat untuk skrip, tugas terjadwal dan penyebaran massal, ketika yang Anda inginkan adalah operasinya tanpa aplikasi desktop di klien. Lihat [Baris perintah](#baris-perintah) untuk argumen dan kode keluar.

Nama file setup memuat nomor versinya, sehingga nama salinan yang diunduh sudah menunjukkan versinya. CLI tetap memakai nama polos `installerclean-cli.exe`, agar tugas terjadwal dan skrip yang menunjuk ke sana tetap berjalan dari satu pembaruan ke pembaruan berikutnya.

Unduh dari [halaman rilis](../../releases/latest), lalu jalankan. Aplikasi ini tidak ditandatangani, jadi Windows menampilkan peringatan "penerbit tidak dikenal"; [FAQ](#unknown-publisher) menjelaskan apa yang akan Anda lihat dan mengapa itu aman.

Aplikasi memindai secara otomatis saat dimulai. Tinjau hasilnya, lalu klik **Pindahkan** atau **Hapus permanen**.

Atau pasang melalui [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Atau pasang melalui [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Atau pasang melalui [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Memeriksa unduhannya sendiri

InstallerClean tidak ditandatangani. Berikut yang bisa Anda periksa sebelum menjalankannya:

- SHA-256 setiap unduhan ada di halaman rilisnya.
- VirusTotal: setiap build dipindai sebelum dirilis, dan halaman rilis memuat hasil lengkap per mesin pemindai untuk tiap unduhan.
- Kode sumbernya ada di sini, di [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Layanan pemindaian, kueri, pemindahan, penghapusan, pengaturan dan mulai ulang tertunda dicakup oleh rangkaian pengujian otomatis yang berjalan di Windows pada setiap push ke `main` dan pada setiap pull request, dan lencana CI di bagian atas halaman ini melaporkan hasilnya.
- Build rilis bersifat deterministik: kode sumber yang sama, SDK yang sama dan flag publish yang sama menghasilkan byte yang sama, dan sebuah rilis tidak bisa diberi tag kecuali setiap masukan build cocok dengan kode sumber pada tag tersebut. Jadi Anda bisa melakukan checkout tag itu, membangunnya sendiri, lalu membandingkan hash-nya dengan yang dipublikasikan. Catatan tiap rilis memuat apa yang Anda perlukan untuk itu: versi SDK yang dipakai membangunnya, dan flag publish untuk unduhan mana pun yang tidak dibangun dengan flag bawaan. Setup dikompilasi oleh Inno Setup dan bukan oleh SDK, jadi mereproduksi hash-nya juga memerlukan versi Inno Setup yang sama dan kompilasi melalui `scripts/compile-setup.ps1`, yang memberi setiap file yang dikemas setup tanggal dan waktu commit.
- <!-- downloads-start -->158.000+<!-- downloads-end --> unduhan di GitHub, MajorGeeks dan Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) menguji tiap kiriman di mesin virtual dan hanya mendaftarkannya kalau lolos tinjauan mereka.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Disertifikasi MajorGeeks 100% bersih" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) meninjaunya dan menyatakannya bebas spyware, adware dan virus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Penghargaan Softpedia 100% gratis, disertifikasi tanpa spyware, tanpa adware dan tanpa virus" width="190"></a>

## FAQ

<a id="admin"></a>

**Mengapa aplikasi meminta hak Administrator?** Dua alasan. Siapa pun bisa membaca `C:\Windows\Installer`, tetapi hanya administrator yang bisa mengubahnya: memindahkan atau menghapus file di sana, dan membuat folder sementara InstallerClean di dalamnya, memerlukan hak administrator. Dan seorang administrator boleh menanyakan kepada Windows tentang program yang terpasang di bawah akun mana pun di mesin ini, sementara yang bukan administrator tidak boleh: jalankan tanpa hak itu dan Windows akan mengatakan sebuah program tidak terpasang padahal terpasang, tepat di dalam pemeriksaan yang menentukan apakah sebuah file masih diperlukan.

<a id="unknown-publisher"></a>

**Mengapa Windows mengatakan "Penerbit tidak dikenal"?** InstallerClean tidak ditandatangani secara digital, dan Windows menandai file yang diunduh dari internet, sehingga pada kali pertama dijalankan SmartScreen biasanya menampilkan "Windows melindungi PC Anda" dengan penerbit tertera sebagai tidak dikenal. Sertifikat penandatanganan berbayar memakan biaya setiap tahun dan saya lebih memilih aplikasinya tetap gratis daripada membayarnya, jadi saya mengajukan permohonan ke SignPath Foundation, yang menandatangani perangkat lunak sumber terbuka secara cuma-cuma, dan InstallerClean sudah diterima (lihat [Kebijakan penandatanganan kode](#kebijakan-penandatanganan-kode)). Sertifikatnya belum diterbitkan, jadi untuk sementara klik **Info selengkapnya**, lalu **Tetap jalankan**. Aman untuk dilakukan: kode sumbernya publik, dan tiap rilis punya tautan VirusTotal serta hash SHA-256 yang bisa Anda periksa lebih dulu.

**Apakah berfungsi di Windows 7 atau 8?** Tidak. Aplikasi memerlukan Windows 10 versi 1607 atau yang lebih baru, atau Windows 11. Setup menolak memasang di versi yang lebih lama, dan versi portabel serta baris perintah memberi tahu hal itu lalu berhenti.

## Baris perintah

`installerclean-cli.exe` adalah versi baris perintah: pemindaian, Pindahkan dan Hapus permanen yang sama, tanpa jendela. Ia baru mengembalikan kendali setelah selesai, jadi sebuah skrip atau tugas terjadwal bisa menunggunya.

### Flag

| Flag | Fungsinya | Juga menerima |
|---|---|---|
| `/s` | Pindai saja. Mencantumkan apa yang akan dihapusnya, dengan nama, ukuran dan alasan untuk tiap file. Tidak menghapus apa pun. | |
| `/d` | Pindai, periksa lagi, lalu hapus file yang tidak diperlukan secara permanen. | |
| `/m` | Pindai, periksa lagi, lalu pindahkan ke folder yang tersimpan di GUI. | |
| `/m JALUR` | Pindai, periksa lagi, lalu pindahkan ke `JALUR`, sebuah jalur lengkap di luar `C:\Windows\Installer` dan folder sistem Windows. Apit dengan tanda kutip kalau ada spasi di dalamnya. | |
| `--help` | Cetak cara pakai lalu keluar dengan `0`. | `/?`, `-h` |
| `--version` | Cetak versi lalu keluar dengan `0`. | `-v` |
| `--notices` | Cetak pemberitahuan dan lisensi karya pihak ketiga di dalam InstallerClean, lalu keluar dengan `0`. | |

Flag tidak membedakan huruf besar dan kecil, jadi `/S` dan `/D` berfungsi sama seperti `/s` dan `/d`. Hanya satu dari flag ini per proses: flag tidak bisa digabungkan, dan `/s` serta `/d` tidak menerima jalur sesudahnya. `/noupdate` bisa ditambahkan ke salah satunya, sebelum atau sesudahnya ([Sebelum Anda memasukkannya ke dalam skrip](#sebelum-anda-memasukkannya-ke-dalam-skrip)).

Setiap proses yang memindai, termasuk `/s`, lebih dulu mengembalikan file penginstal apa pun yang ditinggalkan Pindahkan atau Hapus permanen yang terhenti di folder sementara InstallerClean, selama Windows mengizinkan, dan menyebutkannya. `/d` dan `/m` kemudian memeriksa setiap file sekali lagi sebelum bertindak, seperti halnya jendela aplikasi ([Cara kerjanya](#cara-kerjanya)).

Jalankan tanpa argumen dan ia mencetak cara pakai lalu keluar dengan `1`, sehingga tugas terjadwal yang kehilangan flag-nya gagal secara kasatmata alih-alih diam-diam tidak melakukan apa-apa. Flag yang tidak dikenalinya mencetak satu baris kesalahan, lalu cara pakai, dan juga keluar dengan `1`. Jalur pemindahan yang mengandung spasi tanpa tanda kutip ditolak dengan cara yang sama alih-alih dipotong diam-diam, dan pesannya memberi tahu Anda untuk mengapitnya dengan tanda kutip.

### Kode keluar

Ini kode-kode yang didokumentasikan alat itu sendiri di `--help`:

| Kode | Artinya |
|---|---|
| `0` | Berhasil. Proses melakukan apa yang diminta dan tidak ada yang gagal. |
| `1` | Tidak ada yang diproses. Proses gagal, atau ditolak. |
| `2` | Sebagian. Sebagian diproses, sebagian tidak, termasuk Ctrl+C di tengah jalan, atau Windows Installer yang tetap sibuk selama 30 menit setelah sebagian file selesai. |
| `75` | Sementara. Sesuatu yang hilang dengan sendirinya memblokir proses sebelum ada yang diproses: jendela atau proses InstallerClean lain memegang kunci, Windows Installer tetap sibuk selama 30 menit, catatannya berubah pada setiap pemeriksaan, atau perubahan pada folder menunggu mulai ulang. Pesan yang dicetak menyebutkan yang mana. |
| `130` | Dibatalkan dengan Ctrl+C sebelum ada apa pun yang diproses. |

`1` mencakup penolakan sekaligus kegagalan, dan penolakan bukanlah kesalahan: tujuan yang memang penuh, atau nilai registri yang tidak bisa dibaca aplikasi sebelum menyentuh apa pun, keduanya berakhir di sini. `0` berarti tidak ada yang gagal, bukan berarti tidak ada yang tersisa: `--help`, `--version` dan proses pindai-saja semuanya keluar dengan `0` entah pemindaiannya menemukan enam puluh delapan file atau tidak sama sekali, dan file yang tidak lagi dikonfirmasi oleh pemeriksaan sebelum bertindak dibiarkan apa adanya dan dilaporkan, bukan dihitung sebagai kegagalan.

### Log peristiwa

Setiap pemindaian, Hapus permanen atau Pindahkan menulis satu entri hasil ke log peristiwa Application, dan bisa menambahkan satu atau beberapa pemberitahuan di sampingnya. Event ID adalah kontrak mesin yang stabil, jadi sebuah RMM bisa menyaring berdasarkan angkanya tanpa mengurai teks apa pun:

| ID | Artinya |
|---|---|
| `1000` | Berhasil |
| `1002` | Sebagian |
| `2000` | Dilewati, sementara |
| `4000` | Kegagalan total |
| `3000` | Pemberitahuan: pemindaian tidak bisa mendata setiap produk yang terpasang |
| `3001` | Pemberitahuan: file yang diharapkan Windows tidak ada di folder |
| `3002` | Pemberitahuan: ada file yang tidak bisa dipastikan InstallerClean sehingga dibiarkan apa adanya |
| `3003` | Pemberitahuan: ada file yang digantikan dan tidak bisa dipastikan InstallerClean sehingga dibiarkan apa adanya |
| `3004` | Pemberitahuan: pemindaian, atau pemeriksaan sebelum atau selama Pindahkan atau Hapus permanen, berhenti menunggu sebuah drive atau folder bersama dan membiarkan apa adanya file yang masih harus diperiksa terhadapnya |
| `3005` | Pemberitahuan: alat baris perintah menemukan versi yang lebih baru dan menjalankan perintah itu dengan versi tersebut |
| `3006` | Pemberitahuan: alat baris perintah tidak bisa memperbarui dirinya ke versi yang lebih baru, beserta sebabnya |
| `3007` | Pemberitahuan: versi InstallerClean yang lebih baru tidak dipasang menggantikan salinan yang sedang diperbarui |
| `3008` | Pemberitahuan: file yang ditinggalkan Pindahkan atau Hapus permanen sebelumnya di folder sementara InstallerClean sudah dikembalikan ke folder Installer |
| `3009` | Pemberitahuan: file yang ditinggalkan Pindahkan atau Hapus permanen sebelumnya di folder sementara InstallerClean belum bisa dikembalikan |
| `3010` | Pemberitahuan: InstallerClean tidak menyimpan pengaturan, laporan atau log crash-nya, karena foldernya, atau folder NoFaff yang memuatnya, adalah junction atau tautan simbolis |

Rentang `3000` adalah pemberitahuan dan bukan hasil, dan tidak dihitung sebagai hasil proses, dengan satu pengecualian: proses yang dibatalkan setelah pembaruannya gagal menulis `3006`-nya sebagai satu-satunya entri. Jendela aplikasi dan tugas terjadwal yang mengembalikan file juga menulis `3008` dan `3009`, jendela bisa menulis `3010` seperti halnya baris perintah, dan versi yang lebih baru yang dimulai oleh pembaruan dari salah satunya menulis `3007`. Jenis entrinya adalah Information kalau tidak ada yang salah dengan prosesnya dan Warning kalau ada, termasuk `4000`: tidak ada yang ditulis pada level Error. **Log peristiwa selalu dalam bahasa Inggris**, apa pun bahasa tampilan mesinnya, sehingga grep pada frasa yang sudah diketahui punya sasaran yang stabil. Yang diterjemahkan adalah konsolnya: ia mengikuti bahasa mesin itu sendiri, dan menulis ukuran serta tanggal menurut wilayahnya.

### Contoh penggunaan

Mengaudit ke sebuah file, tanpa menghapus apa pun:

```
installerclean-cli /s > audit.txt
```

Pemindahan bulanan ke `D:\InstallerBackup`, dengan CLI ditaruh di `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

Tugas itu menunggu sampai prosesnya selesai dan mencatat kode keluar sebagai Last Run Result miliknya, jadi sebuah RMM bisa berpatokan pada kode-kode di atas.

Dari PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Selesai, tidak ada yang gagal' }
    2       { 'Sebagian, periksa keluarannya' }
    75      { 'Terblokir, coba lagi nanti' }
    default { "Gagal ($LASTEXITCODE)" }
}
```

### Sebelum Anda memasukkannya ke dalam skrip

- **Pembaruan lama yang diberikan ke pemasangan baru.** Kalau PC Anda mendapat pembaruan lewat WSUS atau titik instalasi bersama, baca [catatan ini](#sysadmins) lebih dulu.
- **Ia memerlukan elevasi.** Semuanya, termasuk `/s`. Dari prompt yang tidak dijalankan sebagai administrator, Windows menolak menjalankannya dan menyerahkan `740` ke shell Anda.
- **Folder yang tersimpan di GUI bersifat per-pengguna.** Tugas yang berjalan sebagai SYSTEM atau akun layanan tidak akan melihatnya, jadi proses seperti itu harus menyertakan `/m JALUR`.
- **SYSTEM menjangkau jaringan sebagai akun mesin**, jadi tujuan `\\server\share` memerlukan hak yang diberikan kepada akun itu.
- **Ia memperbarui dirinya sendiri.** Sebelum memindai, ia memeriksa apakah ada versi yang lebih baru di GitHub dan, kalau ada, mengunduhnya lalu menjalankan perintah itu dengan versi tersebut. Kalau tidak ada orang di konsol untuk ditanyai (tugas terjadwal, atau keluaran yang dialihkan), ia memperbarui tanpa bertanya. Tambahkan `/noupdate` untuk mempertahankan versi yang Anda punya, atau matikan pemeriksaan pembaruan otomatis di Tentang untuk akun yang menjalankan tugas itu.
- **`/d` dan `/m` menunggu Windows Installer.** Kalau ia sibuk (sebuah pemasangan sedang berjalan atau belum selesai, atau layanannya masih berjalan setelah pemasangan), keduanya menunggu, sebelum file pertama dan lagi setiap kali ia menjadi sibuk selama proses. Kalau ia tetap sibuk selama 30 menit tanpa jeda, proses berhenti: `75` kalau belum ada file yang dicoba, `1` kalau sebuah file gagal dan belum ada yang selesai, `2` kalau sebagian file sudah. Perubahan pada folder yang menunggu mulai ulang tidak ditunggu: proses langsung keluar dengan `75`. Beri tugas terjadwal atau pekerjaan RMM batas waktu yang jauh di atas 30 menit.
- **`/s` berjalan berdampingan dengan aplikasi desktop.** Ia tidak mengambil kunci untuk seluruh mesin, jadi Anda bisa memindai selagi aplikasi terbuka. Kalau proses InstallerClean lain sedang mengembalikan file pada saat itu, `/s` menunggunya sampai satu menit, lalu tetap memindai. `/d` dan `/m` mengambil kunci dan langsung keluar dengan `75` kalau jendela aplikasi terbuka, atau proses InstallerClean lain atau program pencopot memegangnya.
- **Semuanya masuk ke stdout**, termasuk kesalahan, setelah ia mulai berjalan. Berpatokanlah pada kode keluar alih-alih mengurai teksnya. Penolakan pada PC yang tidak bisa menjalankannya (Windows 10 yang lebih lama dari versi 1607, atau tanpa .NET Framework 4.8), dan penolakan untuk file konfigurasi yang diletakkan di sebelahnya, masuk ke stderr dan keluar dengan `1`.
- **Pemindahan menolak alih-alih mengganti nama.** Kalau tujuan sudah berisi file dengan nama itu, file tersebut dibiarkan di cache dan disebut dalam keluarannya, dan sisa batch tetap dipindahkan. Proses yang setiap file-nya bertabrakan tidak memproses apa pun dan keluar dengan `1`.
- **Tidak ada yang mengosongkan folder cadangan.** `/m` hanya menambah. Folder itu perlu Anda bersihkan sendiri.
- **`taskkill /pid` bukan pembatalan yang mulus.** Proses berikutnya memulihkan kunci instans-tunggal. Proses yang dimatikan saat sebuah file berada di folder sementara InstallerClean meninggalkannya di sana sampai pemindaian berikutnya atau saat Windows dimulai berikutnya mengembalikannya.
- **Proses pertama mendaftarkan sebuah sumber log peristiwa**, di `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Biarkan di sana: Pemantau Peristiwa membaca deskripsi sebuah entri melalui sumbernya, jadi menghapusnya mengubah setiap entri yang sudah ditulis alat ini menjadi kesalahan sumber-tidak-dikenal.

### Mengapa `installerclean-cli` dan bukan `installerclean.exe`

`InstallerClean.exe` adalah jendelanya, dan ia mengabaikan argumen baris perintah. `installerclean-cli.exe` adalah proses konsol sungguhan, jadi ia menahan prompt sampai selesai dan bisa dialihkan serta disalurkan seperti program konsol lainnya. Setup memasang keduanya. Unduhan portabel hanya berisi GUI; unduh `installerclean-cli.exe` tersendiri dari [halaman rilis](../../releases/latest) kalau Anda ingin baris perintah tanpa jendela.

<a id="sysadmins"></a>
### Jika Anda mengelola PC lewat WSUS atau titik instalasi bersama

*Jika PC Anda mendapat pembaruan hanya dari Windows Update atau pembaru bawaan programnya, ini tidak berlaku bagi Anda: keduanya memberi sebuah program pembaruan terbaru, dan yang terbaru berfungsi.*

**Apa yang bisa terjadi.** InstallerClean memeriksa program di PC saat memindai. Sebuah program yang dipasang atau dipasang ulang sesudah itu, kalau lalu diberi pembaruan lama yang sudah digantikan oleh yang lebih baru, bisa gagal terpasang, karena salinan pembaruan lama itu yang disimpan Windows sudah hilang. Hanya file yang dicantumkan sebagai Digantikan yang terlibat. Sejauh ini hal itu hanya bisa dimunculkan dengan program uji yang dibuat khusus untuk itu, dan belum ada yang melaporkannya.

**Apakah ini berlaku bagi Anda.** Ya, kalau pemasangan baru di PC Anda mengambil pembaruannya dari tempat yang masih menyimpan pembaruan yang lebih lama dan sudah digantikan:

- titik instalasi bersama dengan folder Updates (Office 2007, 2010, 2013 dan 2016 bisa disiapkan seperti ini);
- WSUS atau Configuration Manager, dengan pembaruan yang sudah digantikan masih disetujui;
- skrip atau paket yang memasang daftar tetap pembaruan `.msp`;
- file pembaruan lama yang diterapkan secara manual pada program yang dipasang sesudah pembersihan.

**Apa yang harus dilakukan.** Salah satu dari ini:

- lebih dulu keluarkan pembaruan lama yang sudah digantikan dari folder instalasi, persetujuan WSUS atau daftar pembaruan, sisakan hanya yang terkini, lalu jalankan InstallerClean. WSUS memungkinkan Anda menolak pembaruan yang sudah digantikan, Configuration Manager membuatnya kedaluwarsa setelah jangka waktu tertentu, dan untuk Office 2013 dan 2016 Microsoft mencantumkan pembaruan terbaru;
- atau gunakan Pindahkan, dan simpan cadangannya: kalau sebuah pemasangan lalu gagal, kembalikan file-nya ke `C:\Windows\Installer` dan jalankan pemasangannya lagi;
- atau jangan pakai InstallerClean di PC itu.

## Aksesibilitas

InstallerClean dibuat agar sepenuhnya bisa digunakan dari keyboard dan dengan pembaca layar.

- **Bisa dioperasikan sepenuhnya dengan keyboard.** Semua yang dilakukan aplikasi bisa dijangkau dari keyboard, dan kolom jendela detail juga bisa diurutkan dari keyboard, jadi tidak ada di sini yang memerlukan mouse. Tombol-tombol di bilah judul berperilaku seperti milik Windows dan dijangkau dengan Alt+Space atau Alt+F4. Fokus keyboard tetap terlihat di mana pun ia berada.
- **Narator dan Akses Suara.** Setiap kontrol diberi label, dan kata yang terlihat pada sebuah tombol adalah kata yang mengaktifkannya lewat suara. Saat Pindahkan atau Hapus permanen selesai, hasilnya dibacakan.
- **Dirancang untuk dibaca.** Teks memenuhi kontras WCAG AA di seluruh tema gelap.

Jika ada sesuatu di sini yang menghalangi Anda, [buka sebuah issue](../../issues). Saya memperlakukan masalah aksesibilitas sebagai bug.

## Kebijakan penandatanganan kode

InstallerClean sudah diterima oleh [SignPath Foundation](https://signpath.org) untuk penandatanganan kode gratis, sebuah program yang menandatangani perangkat lunak sumber terbuka supaya perangkat lunak itu tidak lagi sampai ke mesin Anda dari penerbit yang tidak dikenal. Sertifikatnya sendiri belum diterbitkan, jadi unduhan di sini saat ini belum ditandatangani dan Windows akan memperingatkan Anda soal itu.

Setelah diterbitkan, tiap rilis akan mencantumkan baris yang diminta SignPath: free code signing provided by SignPath.io, certificate by SignPath Foundation. Sertifikatnya milik yayasan dan bukan milik saya, karena sertifikat harus diterbitkan atas nama sebuah badan hukum, dan proyek satu orang bukan badan hukum. Ini bukan berarti InstallerClean milik mereka, atau bahwa mereka terlibat di dalamnya lebih jauh dari sekadar penandatanganan.

**Peran.** InstallerClean punya satu pengelola. Committer dan peninjau, yaitu siapa yang bisa memasukkan kode ke dalam proyek ini: saya. Pemberi persetujuan, yaitu siapa yang bisa mengizinkan sebuah rilis ditandatangani: saya.

## Privasi

Saat pertama kali Anda menjalankan InstallerClean di sebuah PC, layar hasilnya memiliki kotak "Kirim laporan anonim", dan laporan itu terkirim ketika Anda menutup layar tersebut, kecuali Anda menghapus centangnya. Dalam kasus langka, proses berikutnya menawarkan satu laporan susulan, supaya saya bisa melihat apakah file yang terpaksa dibiarkan oleh proses pertama bisa dibersihkan pada kali kedua. Laporan itu berisi: apa yang ditemukan pemindaian, apa yang dibiarkannya apa adanya dan mengapa, apakah Anda memindahkan atau menghapus, berapa banyak yang dikosongkan, berapa lama waktunya, dan apa pun yang gagal, berikut versi aplikasi, bahasa yang Anda pakai untuk membacanya, bahasa yang diatur di Windows, versi Windows Anda, dan kode acak yang dibuat untuk laporan itu, supaya hanya dihitung sekali kalau terkirim lebih dari sekali. Tanpa nama file, tanpa nama folder, tanpa nama akun, tidak ada yang mengidentifikasi mesin Anda dan tidak ada yang bisa mengaitkan dua laporan satu sama lain. Huruf "i" kecil di samping kotak itu mencantumkan isi laporan, dan "Lihat persis apa yang dikirim" menampilkan laporan itu sendiri. Dari laporan-laporan inilah diagram di bagian atas halaman ini digambar, sehingga siapa pun bisa melihat berapa banyak ruang yang benar-benar didapat kembali oleh orang-orang. Laporan-laporan itu juga memberi tahu saya apakah aplikasinya berfungsi, dan apa yang dibiarkannya apa adanya, di mesin selain milik saya sendiri.

Tanpa iklan. Satu-satunya koneksi lain adalah pemeriksaan versi saat aplikasi dimulai (satu permintaan ke GitHub yang bisa Anda matikan di jendela Tentang) dan tombol-tombol yang menautkan ke GitHub dan ke halaman tempat Anda bisa berdonasi kalau sedang berbaik hati. [Kebijakan privasi](PRIVACY.md) selengkapnya (dalam bahasa Inggris).

## Apa yang tidak dilakukannya

- WinSxS (`C:\Windows\WinSxS`) adalah folder berbeda dengan aturan berbeda. Untuk folder itu, jalankan `Dism /Online /Cleanup-Image /StartComponentCleanup` dari prompt yang dijalankan sebagai administrator.
- Tanpa layanan latar belakang, tanpa pembersihan otomatis. Aplikasi hanya berjalan ketika Anda menjalankannya. Kalau Pindahkan atau Hapus permanen terhenti di tengah jalan, tugas yang berjalan saat Windows dimulai mengembalikan file-nya, lalu dihapus.
- Aplikasi tidak mengubah program yang terpasang atau basis data Windows Installer, hanya membacanya. Aplikasi menulis dua hal ke registri: pendaftaran sumber peristiwa sekali saja yang membuat entrinya bisa muncul di Log Peristiwa Windows, dilakukan oleh mana pun yang lebih dulu menulis entri di antara alat baris perintah, aplikasi, atau tugas terjadwal yang mengembalikan file, dan sebuah nilai yang mencatat bahwa PC itu sudah menjalani proses pertamanya, sehingga laporan anonim pertama hanya ditawarkan sekali.
- Ada dua jenis koneksi yang dibuatnya atas inisiatifnya sendiri: pemeriksaan cepat ke halaman rilis GitHub untuk versi yang lebih baru saat Anda menjalankannya, yang bisa Anda matikan di jendela Tentang, dan laporan anonim tentang proses pertama di sebuah PC, serta dalam kasus langka satu laporan susulan (angka-angka tentang prosesnya, tidak ada yang menyebut nama Anda atau file Anda), kecuali Anda menghapus centang kotaknya. Selebihnya hanya terjadi ketika Anda memerintahkannya: tautan ke dokumentasi GitHub dan halaman donasi, yang terbuka di peramban Anda kalau Anda mengekliknya.
- Tanpa bilah alat, tanpa perangkat lunak yang dibundel, tanpa adware.

## Alternatif

Kalau Anda pernah mencari-cari soal folder ini sebelumnya, alat yang paling mungkin Anda temukan adalah [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Alat itu mengerjakan pekerjaan ini lebih dulu, mengerjakannya selama satu dekade sebelum InstallerClean ada, sampai sekarang masih bertahan kuat, dan InstallerClean tidak akan ada tanpanya.

Saya membuat InstallerClean karena PatchCleaner bersumber tertutup, tidak mendapat pembaruan sejak Maret 2016, dan mengecualikan file Adobe secara bawaan. Pengecualian itu ada karena alasan yang baik, dan HomeDev mengatakannya dengan gamblang di catatan rilis saat itu:

> *"Ada masalah yang diketahui pada versi-versi sebelumnya, yaitu PatchCleaner keliru mengidentifikasi patch Adobe Acrobat Reader sebagai tidak diperlukan. Adobe melakukan sesuatu yang sifatnya proprietary dalam pembaruan otomatis mereka, sehingga kalau PatchCleaner menghapus patch 'yatim' dari direktori Installer, pembaruan otomatis Adobe Reader tidak akan berhasil dipasang lagi."*
>
> [Catatan rilis PatchCleaner, versi 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (diterjemahkan dari teks asli bahasa Inggris)

Filter yang dipasang bersama pengecualian itu mencari kata "Acrobat" di metadata sebuah file dan di tanda tangannya. Pada mesin yang biang keladi terbesarnya Acrobat, itu bisa berarti sebagian besar ruangnya:

> *"Saya sudah mengunduh Patchcleaner untuk menghapus file .msp yang yatim, tetapi tampaknya ini hanya akan mengosongkan 250 MB ruang. 29 GB file-nya 'dikecualikan oleh filter', jadi Patchcleaner sepertinya tidak membantu."*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (diterjemahkan dari teks asli bahasa Inggris)

Perbedaan antara kedua alat di sini adalah apa yang masing-masing tanyakan kepada Windows, bukan perbedaan pendapat tentang Adobe. Daftar yang dipegang Windows tentang patch mana saja yang *diterapkan* pada sebuah produk tidak memuat patch yang sudah digantikan oleh yang lebih baru, jadi alat yang membaca daftar itu menganggap file patch yang digantikan sebagai file yang tidak diakui apa pun, sama seperti file mana pun lainnya. Filter pengecualian itulah yang menangkap patch Adobe berdasarkan namanya. InstallerClean justru menanyakan keadaan patch kepada Windows, jadi sebuah patch yang digantikan datang dengan label sebagai patch yang digantikan, dan apa yang terjadi padanya ditentukan oleh apa yang dicatat Windows tentangnya alih-alih oleh apa yang dikatakan namanya. Berikut perbandingan keduanya:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Terakhir diperbarui | 2026 (aktif) | 3 Maret 2016 |
| Kode sumber | Sumber terbuka (Apache 2.0) | Sumber tertutup |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | Windows Installer API di `msi.dll` (dalam proses) | Windows Installer COM (di luar proses, via VBScript) |
| Patch yang digantikan | Dikenali dari catatan patch Windows Installer | Tidak dibedakan dari file yang tidak diakui |
| File Adobe | Patch yang digantikan dideteksi dan dilabeli | Dikecualikan oleh filter nama, aktif secara bawaan |

> **Catatan tentang `Win32_Product`:** Pendekatan yang umum tetapi cacat untuk mendapatkan daftar produk yang terpasang adalah `Win32_Product` (WMI), yang [memicu operasi perbaikan MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) pada setiap produk selama enumerasi. Baik InstallerClean maupun PatchCleaner menghindarinya. InstallerClean memanggil Windows Installer API di `msi.dll`; PatchCleaner menjalankan skrip bantu yang memakai objek COM Windows Installer. Skrip itu bernama `WMIProducts.vbs`, yang membuatnya tampak sebaliknya, tetapi file itu adalah skrip contoh Microsoft sendiri dengan satu perubahan, dan ia menanyai Windows Installer alih-alih WMI. Namanya adalah satu-satunya hal yang menyesatkan tentangnya.

<a id="recovery"></a>
## Jika ada file yang hilang dari `C:\Windows\Installer`

Kalau memang ada file yang hilang dari folder itu, program pemiliknya tetap berjalan normal. Tetapi ketika Anda mencoba memperbarui atau mencopot program tersebut, kemungkinan besar prosesnya gagal. Windows mencari file itu, tidak menemukannya, dan langkahnya berhenti.

InstallerClean mencantumkan sebuah file sebagai aman dihapus hanya kalau file itu tidak diperlukan, tetapi aplikasi memang tahu kapan sebuah file hilang, jadi ia menandai setiap file yang ditemukannya dengan segitiga peringatan dan tautan yang menunjuk ke sini. Inilah yang harus dilakukan untuk mencoba memperbaiki programnya:

- Cari tahu nomor versi program yang terpasang itu (Pengaturan, Aplikasi, Aplikasi terinstal)
- Unduh penginstal **untuk versi itu** dari pembuatnya. Yang lebih baru tidak akan berhasil, begitu pula mencopot lebih dulu: keduanya harus menghapus apa yang terpasang sebelum bisa melanjutkan, dan penghapusan itulah langkah yang membutuhkan file yang hilang tadi.
- Jalankan penginstal itu
- Langkah ini semestinya memulihkan file tersebut dan membiarkan pengaturan Anda apa adanya. Pindai ulang di InstallerClean dan peringatannya akan hilang kalau berhasil.

Namun Microsoft tidak menjamin cara itu akan berhasil. Berikut penjelasan Microsoft sendiri yang lebih lengkap:

<details>
<summary>Penjelasan Microsoft yang lebih lengkap</summary>

*Kutipan Microsoft berikut tetap dalam teks asli bahasa Inggris.*

Panduan lengkap: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Mungkin tidak langsung muncul:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*File bersifat unik per mesin, jadi Anda tidak bisa menyalinnya dari PC lain:*
> "Missing files cannot be copied between computers because the files are unique."

*Kalau Anda punya cadangan yang dibuat sebelum file itu hilang, Microsoft menyebutkan empat jalan, dengan urutan ini:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Dan jebakan pada keempatnya. Ini soal cadangan sistem, bukan soal folder tempat Anda sendiri memindahkan file: yang itu bisa Anda salin kembali langsung, dengan menyetujui permintaan administrator yang ditampilkan Windows saat Anda menyalin ke dalam folder tersebut.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Pemulihan yang disarankan, dan batas-batasnya yang lugas:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Kalau InstallerClean suatu hari menjadi penyebab hilangnya sebuah file, saya ingin tahu. [Buka sebuah issue](../../issues) dan akan saya perbaiki.

## Persyaratan

- Windows 10 (versi 1607 / build 14393 atau lebih baru) atau Windows 11
- .NET Framework 4.8, yang sudah disertakan Windows 10 sejak versi 1903 dan selalu ada di Windows 11. Di Windows 10 yang lebih lama tanpa .NET Framework 4.8, setup dan aplikasi mengatakannya lalu menautkan ke unduhan dari Microsoft.
- Windows 64-bit. Setup tidak akan mau memasang di Windows 32-bit dan akan memberi tahu Anda.
- Hak administrator, untuk setup dan untuk aplikasinya (hanya administrator yang bisa mengubah `C:\Windows\Installer`)

Lihat [Unduh](#unduh) untuk opsi build setup, portable dan CLI.

## Membangun dari kode sumber

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Jalankan pengujian:

```
dotnet test src/InstallerClean.Tests/
```

## Berkontribusi

Menemukan bug atau punya saran? [Buka sebuah issue](../../issues) atau mulai [diskusi](../../discussions). Pull request dipersilakan. Mohon jalankan `dotnet test` sebelum mengirim.

Aplikasi, setup, baris perintah dan README ini tersedia dalam 17 bahasa, dan ada juga README bahasa Arab. Di aplikasi, setup dan baris perintah, bahasa Jepang dan Belanda disumbangkan lengkap oleh coolvitto dan RijckAlex, dan bahasa Italia adalah terjemahan mesin saya sendiri yang dikoreksi dan disetujui oleh bovirus, ketiganya penutur asli; sisanya adalah terjemahan mesin saya sendiri. Setiap README adalah buatan saya, dalam semua bahasa. Saya mencurahkan banyak usaha ke dalamnya, tetapi hasilnya tidak akan sempurna, dan saya memutuskan merilisnya apa adanya daripada menahannya sampai seorang penutur asli sempat memeriksa satu per satu. Kalau Anda berbahasa Inggris dan salah satu bahasa ini, lalu menemukan apa pun yang bisa diperbaiki, saya akan dengan senang hati mendengarnya, lewat [issue](../../issues/new?template=translation_review.md), pull request atau [diskusi](../../discussions).

## Dukung proyek ini

Kalau InstallerClean mengosongkan sedikit ruang dan Anda sedang berbaik hati, saya akan sangat menghargai [donasi kecil](https://nofaff.netlify.app/support). Ada tombol ❤️ di dalam aplikasi yang menuju ke tempat yang sama. Berapa pun jumlahnya akan diterima dengan penuh syukur. Terima kasih banyak kepada semua yang sudah berdonasi sejauh ini. Ini pekerjaan yang sangat besar dan saya senang ternyata sepadan.

## Riwayat bintang

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Grafik garis jumlah bintang GitHub InstallerClean dari waktu ke waktu" src="docs/star-history-light.svg" width="800" />
</picture>

## Lisensi

[Apache 2.0](LICENSE)

InstallerClean menyertakan font, ikon, dan kode dari proyek lain, masing-masing dengan lisensinya sendiri, semuanya tercantum di [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Setiap unduhan menyertakan teks file itu: aplikasi menampilkannya dari jendela Tentang, dan `installerclean-cli --notices` mencetaknya.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Selamat menikmati!
