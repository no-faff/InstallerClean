# InstallerClean in Bahasa Indonesia (Indonesian)

The text of InstallerClean's interface and command-line tool in English on the left, with the Indonesian translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Indonesian can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.id.resx`](../../src/InstallerClean.Core/Resources/Strings.id.resx), so do not edit it by hand. The Indonesian translation itself lives in [`gen-strings-id.mjs`](../../scripts/translations/gen-strings-id.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Bahasa Indonesia |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Tentang |
| Files left alone | File yang dibiarkan apa adanya |
| Unneeded files that are safe to delete | File tidak diperlukan yang aman dihapus |
| The anonymous report | Laporan anonim |
| InstallerClean couldn't read the report. | InstallerClean tidak bisa membaca laporan. |
| Third-party notices | Pemberitahuan pihak ketiga |

## Section headings

| English | Bahasa Indonesia |
| --- | --- |
| PATCHES | PATCH |
| PRODUCT DETAILS | DETAIL PRODUK |
| BACKUP FOLDER | FOLDER CADANGAN |
| SAY THANKS | UCAPKAN TERIMA KASIH |

## Buttons and actions

| English | Bahasa Indonesia |
| --- | --- |
| _About | _Tentang |
| Copy | Salin |
| Cut | Potong |
| Paste | Tempel |
| Select all | Pilih semua |
| _Browse... | Te_lusuri... |
| _Cancel | _Batal |
| Carry on _without it | Lanjutkan _tanpa menunggu |
| Check for _updates | Periksa pem_baruan |
| _Close | _Tutup |
| _Close without tipping | _Tutup tanpa memberi tip |
| _Delete permanently | _Hapus permanen |
| _Done | _Selesai |
| Details | Detail |
| _Leave a tip | _Beri tip |
| Leave a tip | Beri tip |
| _Leave a tip | Beri t_ip |
| Leave a _star on GitHub | Beri _bintang di GitHub |
| Apache 2.0 licence | Lisensi Apache 2.0 |
| _Move | _Pindahkan |
| Path to folder if you move rather than delete. | Jalur ke folder jika Anda memindahkan, bukan menghapus. |
| _Re-scan | Pindai _ulang |

## About window

| English | Bahasa Indonesia |
| --- | --- |
| Guide and FAQ | Panduan dan FAQ |
| What's new in this version | Yang baru di versi ini |
| Report a problem | Laporkan masalah |
| Third-party notices | Pemberitahuan pihak ketiga |
| Check for updates automatically | Periksa pembaruan secara otomatis |

## Field labels

| English | Bahasa Indonesia |
| --- | --- |
| Reason | Alasan |
| Author | Pembuat |
| Application | Aplikasi |
| Title | Judul |
| Subject | Subjek |
| Keywords | Kata kunci |
| Signing certificate | Sertifikat penandatanganan |
| File size | Ukuran file |
| Comment | Komentar |
| Product name | Nama produk |
| File | File |
| Size | Ukuran |
| Patches | Patch |
| (unknown) | (tidak diketahui) |
| (no program) | (tanpa program) |
| (patches only) | (patch saja) |
| missing | hilang |

## Status and progress

| English | Bahasa Indonesia |
| --- | --- |
| Scanning... | Memindai... |
| Cancelling... | Membatalkan... |
| Starting scan... | Memulai pemindaian... |
| Asking Windows about installed software... | Menanyai Windows tentang perangkat lunak yang terpasang... |
| Scanning installer cache folder... | Memindai folder cache penginstal... |
| Checking registry for additional packages... | Memeriksa registri untuk paket tambahan... |
| Matching files against installed programs... | Mencocokkan file dengan program yang terpasang... |
| {0} of {1} | {0} dari {1} |
| Checking remaining files... | Memeriksa file yang tersisa... |
| Waiting for drive {0} to respond... | Menunggu drive {0} merespons... |
| Waiting for {0} to respond... | Menunggu {0} merespons... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Menunggu InstallerClean selesai mengembalikan file dari proses Pindahkan atau Hapus sebelumnya... |
| Any file InstallerClean can't check without it will be left alone. | Setiap file yang tidak bisa diperiksa InstallerClean tanpa lokasi ini akan dibiarkan apa adanya. |
| Scan complete ({0}) | Pemindaian selesai ({0}) |
| Found {0} {1} you can safely delete. | Ditemukan {0} {1} yang aman Anda hapus. |
| Preparing destination folder... | Menyiapkan folder tujuan... |
| Moving unneeded files... | Memindahkan file yang tidak diperlukan... |
| Deleting unneeded files... | Menghapus file yang tidak diperlukan... |
| Waiting for Windows Installer to finish... | Menunggu Windows Installer selesai... |
| Waiting for Windows Installer to stop... | Menunggu Windows Installer berhenti... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer masih berjalan di PC ini. Biasanya ia berhenti sendiri dalam beberapa menit, lalu InstallerClean melanjutkan. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Kalau Windows Update sedang memasang pembaruan, biarkan sampai selesai. Kalau ada jendela pemasangan program yang terbuka, selesaikan pemasangannya atau tutup jendela itu. |
| Or cancel, and try again later. | Atau batalkan, lalu coba lagi nanti. |
| Waiting so far: {0} | Sudah menunggu: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Menunggu pemasangan yang belum selesai. Kalau tidak ada yang sedang dipasang, batalkan lalu mulai ulang Windows. |
| Checking the remaining files again... | Memeriksa ulang file yang tersisa... |
| Move cancelled. {0} of {1} {2} processed. | Pemindahan dibatalkan. {0} dari {1} {2} diproses. |
| Delete cancelled. {0} of {1} {2} processed. | Penghapusan dibatalkan. {0} dari {1} {2} diproses. |
| {0}. Details are in {1}. | {0}. Detail di {1}. |
| {0}. The crash log could not be written. | {0}. Log kerusakan tidak bisa ditulis. |
| {0}. Details are in {1}. | {0}. Detail di {1}. |
| {0}. The crash log could not be written. | {0}. Log kerusakan tidak bisa ditulis. |
| Access denied. Windows refused the scan. | Akses ditolak. Windows menolak pemindaian. |
| Scan stopped. | Pemindaian dihentikan. |
| Scan cancelled. | Pemindaian dibatalkan. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | InstallerClean tidak dapat membaca pengaturannya yang tersimpan kali ini, sehingga folder cadangan dan pilihan Anda yang lain tidak ditampilkan. Tutup InstallerClean lalu buka lagi untuk mengembalikannya. |
| Ready | Siap |
| Scan failed ({0}). Details in {1}. | Pemindaian gagal ({0}). Detail di {1}. |
| Scan failed ({0}). The crash log could not be written. | Pemindaian gagal ({0}). Log kerusakan tidak bisa ditulis. |

## Main screen text

| English | Bahasa Indonesia |
| --- | --- |
| Any unneeded files below are safe to delete. | File apa pun yang tidak diperlukan di bawah ini aman dihapus. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | File-file itu ada di {InstallerFolder}. InstallerClean menanyakan setiap program yang terpasang kepada Windows: sebuah file dicantumkan sebagai aman dihapus jika tidak ada program yang mengakuinya ({0}), atau jika sebuah patch yang lebih baru telah menggantikannya dan tidak ada program yang bisa kembali kepadanya ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Pindahkan ke folder cadangan pilihan Anda, lalu hapus folder itu setelah Anda yakin program-program Anda masih bisa diperbarui dan dicopot seperti biasa. Mengembalikannya ke {InstallerFolder} memulihkan semuanya. Atau hapus permanen sekarang. |
| Nothing scanned yet. | Belum ada yang dipindai. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Tekan Pindai ulang untuk menelusuri {InstallerFolder} mencari file penginstal yang tidak lagi diperlukan program mana pun. |
| Nothing to show until the next scan. | Tidak ada yang ditampilkan sampai pemindaian berikutnya. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | Pemindaian yang berjalan setelah Pindahkan atau Hapus tidak selesai, jadi tidak ada daftar untuk ditampilkan. Tekan Pindai ulang untuk memindai {InstallerFolder} lagi. |
| What stopped it is recorded in {0}. | Apa yang menghentikannya dicatat di {0}. |
| These files can't be cleaned up right now. | File-file ini tidak bisa dibersihkan sekarang. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Ada yang sedang memakai Windows Installer saat ini, misalnya Windows Update atau program yang sedang dipasang atau dihapus. Pindahkan dan Hapus dijeda selama itu berjalan, jadi InstallerClean tidak akan menyentuh {InstallerFolder} sampai itu selesai. Setelah itu, tekan Pindai ulang dan keduanya kembali aktif. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau Windows tetap menolak, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau tetap tidak bisa memeriksa, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, karena Windows memberikan kesalahan: {0} (kesalahan {1}). Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau tetap tidak bisa memeriksa, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer masih berjalan, seperti biasanya selama beberapa menit setelah sebuah program dipasang, diperbarui, atau dihapus, dan selama jendela penginstal masih dibiarkan terbuka. Sampai Windows Installer berhenti, InstallerClean tidak akan memindahkan atau menghapus apa pun. Tutup penginstal apa pun yang sedang Anda buka, tunggu beberapa menit, lalu tekan Pindai ulang. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang, dan InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi tidak bisa memastikan file-file itu tidak ada di {InstallerFolder}. Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean tidak bisa membaca salah satu pengaturan Windows yang diperiksanya sebelum menyentuh {InstallerFolder}, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart. Pindahkan dan Hapus dijeda. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pengaturan itu tetap tidak terbaca, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer memiliki sesuatu yang belum selesai, jadi Pindahkan dan Hapus dijeda dan InstallerClean tidak akan menyentuh {InstallerFolder}. Setelah itu beres, tekan Pindai ulang dan keduanya kembali aktif. |
| Select a file to view details. | Pilih file untuk melihat detail. |
| Select a product to view details. | Pilih produk untuk melihat detail. |
| No metadata available. | Tidak ada metadata yang tersedia. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | File pemasang ini hilang. Sekarang tidak menimbulkan masalah, dan tidak akan menimbulkannya sampai suatu hari Anda mencoba memperbarui atau mencopot program pemiliknya. Langkah itu bisa gagal, karena Windows mencari file ini dan tidak menemukannya.<br><br>Untuk mengembalikannya, Anda butuh pemasang versi yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file ini. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa juga tidak akan berhasil. README memuat langkah-langkah yang berhasil. Langkah itu semestinya memulihkan file tersebut dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README [menjelaskan folder ini], dan cara memulihkan file, dengan kata-kata Microsoft sendiri. |
| (none) | (tidak ada) |

## Reasons a file is unneeded

| English | Bahasa Indonesia |
| --- | --- |
| Orphaned | Terisolasi |
| Superseded | Digantikan |
| Obsoleted | Usang |

## Completion screen

| English | Bahasa Indonesia |
| --- | --- |
| All clean | Semua bersih |
| Nothing to clean up in {InstallerFolder} | Tidak ada yang perlu dibersihkan di {InstallerFolder} |
| Scanned {0} {1} in {2} | {0} {1} dipindai dalam {2} |
| No files can be deleted | Tidak ada file yang bisa dihapus |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Satu file ({2}) dibiarkan apa adanya karena Windows menunjukkan bahwa file itu berubah setelah pemindaian dimulai. Kalau ada yang sedang dipasang atau diperbarui, pindai lagi setelah selesai. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) dibiarkan apa adanya karena Windows menunjukkan bahwa file-file itu berubah setelah pemindaian dimulai. Kalau ada yang sedang dipasang atau diperbarui, pindai lagi setelah selesai. |
| Delete that folder when you're satisfied all is well. | Hapus folder itu setelah Anda yakin semuanya baik-baik saja. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Hapus folder itu setelah Anda yakin semuanya baik-baik saja. Ruang kosongnya baru benar-benar kembali setelah itu. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}<br>File aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan itu. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}<br>File-file aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan-salinan itu. |
| {0} freed | {0} dikosongkan |
| {0} moved | {0} dipindahkan |
| Nothing was moved | Tidak ada yang dipindahkan |
| Nothing was deleted | Tidak ada yang dihapus |
| {0} file could not be moved. | {0} file tidak bisa dipindahkan. |
| {0} files could not be moved. | {0} file tidak bisa dipindahkan. |
| {0} file could not be deleted. | {0} file tidak bisa dihapus. |
| {0} files could not be deleted. | {0} file tidak bisa dihapus. |
| {0} {1} moved to: {2} | {0} {1} dipindahkan ke: {2} |
| {0} {1} moved to: {2} | {0} {1} dipindahkan ke: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} file dibiarkan apa adanya. Pemindaian mencantumkannya sebagai aman dihapus, tetapi pemeriksaan akhir sebelum memindahkan atau menghapus tidak bisa memastikannya. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} file dibiarkan apa adanya. Pemindaian mencantumkan file-file ini sebagai aman dihapus, tetapi pemeriksaan akhir sebelum memindahkan atau menghapus tidak bisa memastikannya. |
| Moved {0} of {1} {2} to {3} before you cancelled. | {0} dari {1} {2} dipindahkan ke {3} sebelum Anda membatalkan. |
| Permanently deleted {0} of {1} {2} before you cancelled. | {0} dari {1} {2} dihapus permanen sebelum Anda membatalkan. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Mudah untuk dibatalkan. Pindahkan kembali ke {InstallerFolder} dan semuanya akan kembali seperti semula. |
| {0} {1} permanently deleted | {0} {1} dihapus permanen |
| {0} {1} permanently deleted | {0} {1} dihapus permanen |
| Any tip is much appreciated | Tip berapa pun sangat dihargai |
| Send _anonymous report | Kirim laporan _anonim |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Ini laporan susulan atas laporan pertama PC ini. Pada proses pertama itu, beberapa file harus dibiarkan apa adanya karena Windows Installer mungkin sedang sibuk atau punya pekerjaan yang menunggu mulai ulang. Laporan ini menunjukkan bagaimana proses hari ini berjalan, supaya saya bisa melihat apakah kali ini file-file itu bisa dibersihkan. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Laporan ini menambahkan hasil Anda ke [grafik ini] di GitHub, yang menunjukkan berapa banyak ruang yang dikosongkan orang dengan InstallerClean. Laporan ini juga memuat detail teknis berikut untuk membantu saya menemukan bug: |
| How much space was freed, and how many files were moved or deleted | Berapa banyak ruang yang dikosongkan, dan berapa banyak file yang dipindahkan atau dihapus |
| How long the scan took, and how long a Move or Delete took and whether it finished | Berapa lama pemindaian berlangsung, serta berapa lama Pindahkan atau Hapus berlangsung dan apakah selesai |
| How many files were left alone, and why | Berapa banyak file yang dibiarkan apa adanya, dan alasannya |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Windows mana yang Anda pakai dan bahasa yang disetel di dalamnya, serta versi InstallerClean yang Anda jalankan |
| Anything that went wrong | Apa pun yang gagal |
| How many files your first run left alone, and why (only in a rare follow-up report) | Berapa banyak file yang dibiarkan apa adanya pada proses pertama Anda, dan alasannya (hanya dalam laporan susulan yang jarang ada) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Kode acak yang dibuat untuk laporan ini, agar laporan hanya dihitung sekali jika dikirim lebih dari sekali |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Selain kode itu, masing-masing berupa angka atau label. Tidak ada di dalam laporan yang menyebut Anda, PC Anda, file Anda, atau program Anda, dan saya tidak pernah melihat alamat IP Anda. |
| See exactly what's sent | Lihat persis apa yang dikirim |

## Summaries and counts

| English | Bahasa Indonesia |
| --- | --- |
| {0} file left alone | {0} file dibiarkan apa adanya |
| {0} files left alone | {0} file dibiarkan apa adanya |
| {0} unneeded file to clean up | {0} file tidak diperlukan untuk dibersihkan |
| {0} unneeded files to clean up | {0} file tidak diperlukan untuk dibersihkan |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program itu bisa gagal. Buka Detail untuk tahu apa yang harus dilakukan. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program-program itu bisa gagal. Buka Detail untuk tahu apa yang harus dilakukan. |
| {0} other program | {0} program lain |
| {0} other programs | {0} program lain |
| {0} file with no program named in the records | {0} file tanpa nama program dalam catatan |
| {0} files with no program named in the records | {0} file tanpa nama program dalam catatan |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean berhenti menunggu drive {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa drive itu dibiarkan apa adanya. Tekan Pindai ulang setelah drive itu kembali merespons dengan normal. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean berhenti menunggu {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa lokasi itu dibiarkan apa adanya. Tekan Pindai ulang setelah lokasi itu kembali merespons dengan normal. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean berhenti menunggu lebih dari satu drive atau berbagi jaringan ({0}), jadi file apa pun yang tidak bisa diperiksanya tanpa drive atau berbagi jaringan itu dibiarkan apa adanya. Tekan Pindai ulang setelah semuanya kembali merespons dengan normal. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Windows Installer sedang sibuk saat pemindaian dimulai, misalnya dengan Windows Update atau program yang sedang dipasang atau dihapus, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Tekan Pindai ulang setelah itu selesai. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Saat pemindaian dimulai, sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai pemasangan itu selesai. Mulai ulang Windows. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang, dan InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Saat pemindaian dimulai, Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Saat pemindaian dimulai, Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean tidak bisa membaca pengaturan Windows yang diperiksanya, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart saat pemindaian dimulai. InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai. Windows memberikan kesalahan: {0} (kesalahan {1}). InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows. InstallerClean akan memeriksa lagi lain kali Anda menjalankan aplikasi ini. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Windows Installer memiliki sesuatu yang belum selesai saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai hal itu selesai. Tekan Pindai ulang setelah hal itu selesai. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | Jam PC ini mundur atau tertinggal selama pemindaian berjalan, jadi InstallerClean membiarkan apa adanya file yang tidak bisa dipastikan apakah baru saja ditambahkan atau diubah. Tekan Pindai ulang. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana.<br><br>File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana.<br><br>File-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean tidak bisa selesai memeriksa folder miliknya sendiri, {0}, untuk mencari file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya, jadi mungkin masih ada yang berada di folder yang salah. File .msi atau .msp apa pun di sana seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya. InstallerClean akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| {0} of {1} {2} | {0} dari {1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} tidak diperlukan ({2}) |
| {0} file left alone ({1}) | {0} file dibiarkan apa adanya ({1}) |
| {0} files left alone ({1}) | {0} file dibiarkan apa adanya ({1}) |
| {0} missing | {0} hilang |
| {0} missing | {0} hilang |

## Confirmation dialogs

| English | Bahasa Indonesia |
| --- | --- |
| Move {0} {1} ({2})? | Pindahkan {0} {1} ({2})? |
| This file will be moved to: | File ini akan dipindahkan ke: |
| These files will be moved to: | File-file ini akan dipindahkan ke: |
| Delete {0} {1} ({2})? | Hapus {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | File ini akan dihapus permanen. Ini aman dilakukan, tapi kalau Anda ingin cadangan, gunakan Pindahkan saja. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | File-file ini akan dihapus permanen. Ini aman dilakukan, tapi kalau Anda ingin cadangan, gunakan Pindahkan saja. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Folder itu ada di drive yang sama, jadi ruangnya belum kembali sampai Anda menghapusnya. Pilih folder di drive lain kalau Anda ingin ruangnya langsung kembali. |

## Error messages

| English | Bahasa Indonesia |
| --- | --- |
| This is also recorded in {0}. | Ini juga dicatat di {0}. |
| Access denied | Akses ditolak |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows menolak akses untuk InstallerClean, jadi prosesnya dihentikan. Tidak ada yang dihapus.<br><br>InstallerClean sudah berjalan sebagai administrator, jadi menjalankannya lagi dengan cara itu tidak akan membantu. Windows tidak menjelaskan lebih jauh apa yang menolak akses, jadi tidak ada hal khusus yang bisa dicoba. |
| InstallerClean stopped | InstallerClean berhenti |
| Scan failed | Pemindaian gagal |
| Nothing has been removed. | Tidak ada yang dihapus. |
| No file has been listed as safe to delete and nothing has been removed. | Tidak ada file yang dicantumkan sebagai aman dihapus dan tidak ada yang disingkirkan. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Beberapa catatan Windows Installer di PC ini tidak bisa dibaca, jadi InstallerClean tidak bisa mengetahui file mana di {InstallerFolder} yang masih diperlukan, dan sudah berhenti. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer tidak mengizinkan InstallerClean menampilkan daftar apa saja yang terpasang. InstallerClean sudah berjalan sebagai administrator, jadi menjalankannya lagi sebagai administrator tidak akan mengubah apa pun. Tanpa daftar itu tidak ada cara yang aman untuk mengetahui file cache mana yang masih diperlukan, jadi InstallerClean berhenti. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer tidak bisa memberi InstallerClean daftar program terpasang yang terbaca: InstallerClean membaca {1} {2}, lalu satu entri kembali tidak terbaca (kode kesalahan {0}). Alih-alih bekerja dengan daftar yang hanya terbaca sebagian, InstallerClean berhenti. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer tidak pernah menandai akhir daftar program terpasang: InstallerClean membaca {2} {3}, lalu menyerah setelah {0} entri (kode kesalahan terakhir {1}). Daftar yang tidak berujung tidak bisa dipercaya, jadi InstallerClean berhenti. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer tidak pernah menandai akhir daftar patch sebuah program: InstallerClean membaca {2} {3}, lalu menyerah setelah {0} entri (kode kesalahan terakhir {1}). Daftar yang tidak berujung tidak bisa dipercaya, jadi InstallerClean berhenti. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean tidak bisa mencocokkan catatan Windows Installer dengan isi {InstallerFolder}. Hampir tidak ada yang ditunjuk catatan itu benar-benar ada di sana, dan hampir tidak ada yang ada di sana disebut oleh catatan mana pun, jadi tidak ada file yang bisa ditunjukkan tidak diperlukan. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean tidak bisa mencocokkan catatan Windows Installer dengan isi {InstallerFolder}. Folder itu berisi file, tapi tidak satu pun catatan menunjuk apa pun di dalamnya, jadi tidak ada file yang bisa ditunjukkan tidak diperlukan. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean tidak bisa memindai {InstallerFolder} di PC ini. Windows melaporkan folder itu sebagai {0}, dan InstallerClean hanya memindai folder Installer yang dilaporkan Windows di jalurnya sendiri. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows melaporkan bahwa {InstallerFolder} tidak ada di PC ini, jadi InstallerClean berhenti. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows melaporkan kesalahan saat InstallerClean mencoba membuat daftar file di {InstallerFolder}, jadi InstallerClean tidak bisa mendapatkan daftar lengkapnya dan berhenti. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean tidak bisa membaca cukup banyak catatan Windows Installer untuk memastikan apa yang masih diperlukan: daftar program terpasang kembali tidak lengkap, dan membaca catatan yang sama langsung dari registri juga menemui kesalahan. Sebuah file bisa tampak terisolasi hanya karena catatan yang menyebutkannya termasuk yang tidak terbaca, jadi InstallerClean berhenti. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean tidak berhasil membuat Windows menguraikan jalur sebenarnya dari {InstallerFolder}, jadi tidak ada file yang bisa ditunjukkan berada di dalamnya dan tidak ada yang dicantumkan sebagai aman dihapus. Pemindaian ini tidak menemukan apa pun karena pemeriksaan itu gagal, bukan karena foldernya bersih. |
| Invalid destination | Tujuan tidak valid |
| Move stopped | Pemindahan dihentikan |
| Delete stopped | Penghapusan dihentikan |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean berhenti karena catatan Windows Installer terus berubah selama InstallerClean memeriksa file, yang terjadi saat program sedang dipasang atau diperbarui. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean berhenti karena Windows tidak mengizinkannya memantau kunci registri tempat Windows Installer menyimpan catatannya, sehingga InstallerClean tidak bisa tahu apakah catatan itu berubah selama InstallerClean bekerja. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean tidak bisa membuat folder yang diperlukannya di dalam {InstallerFolder} (kesalahan Windows {0}), jadi tidak ada yang dipindahkan atau dihapus. Coba lagi. Kalau ini terus terjadi, mohon beri tahu saya lewat Laporkan masalah di Tentang, dengan menyertakan nomor kesalahannya. |
| Couldn't use that backup folder | Tidak bisa memakai folder cadangan itu |
| Move failed | Pemindahan gagal |
| Delete failed | Penghapusan gagal |
| Setting not saved | Pengaturan tidak tersimpan |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Perubahan tidak dapat disimpan. Saat berikutnya dijalankan, InstallerClean akan kembali ke pengaturan sebelumnya. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | Bahasa tidak diubah karena InstallerClean tidak dapat menyimpan pengaturan. |
| The destination cannot be inside the Windows Installer folder. | Tujuan tidak boleh berada di dalam folder Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Tujuan {0} mengarah ke dalam folder sistem Windows. Pilih jalur di luar %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% dan %ProgramData%. |
| Not enough space | Ruang tidak cukup |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Tidak cukup tempat di {0}<br><br>Diperlukan: {1}<br>Tersedia: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Anda tidak punya izin untuk menulis ke {0}.<br>Coba folder di profil pengguna Anda atau di drive milik Anda sendiri. |
| The path {0} is too long for Windows. Pick a shorter path. | Jalur {0} terlalu panjang untuk Windows. Pilih jalur yang lebih pendek. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Folder {0} tidak ada dan tidak bisa dibuat. Periksa huruf drive atau jalur jaringan. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows tidak bisa menulis ke {0}.<br>Detail di {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows tidak bisa menulis ke {0}. Log kerusakan tidak bisa ditulis. |
| Cannot write to {0}.<br>Details in {1}. | Tidak bisa menulis ke {0}.<br>Detail di {1}. |
| Cannot write to {0}. The crash log could not be written. | Tidak bisa menulis ke {0}. Log kerusakan tidak bisa ditulis. |
| File no longer exists. | File sudah tidak ada lagi. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean tidak bisa memindahkan file ini, karena Windows tidak mengizinkannya menghapus salinan lamanya sendiri dari folder cadangan. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean tidak bisa memindahkan file-file ini, karena Windows tidak mengizinkannya menghapus salinan-salinan lamanya sendiri dari folder cadangan. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | File ini disimpan dengan cara khusus yang tidak disentuh InstallerClean, jadi dibiarkan apa adanya. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | File-file ini disimpan dengan cara khusus yang tidak disentuh InstallerClean, jadi dibiarkan apa adanya. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | File ini tidak berada langsung di dalam folder Windows Installer, jadi dibiarkan apa adanya. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | File-file ini tidak berada langsung di dalam folder Windows Installer, jadi dibiarkan apa adanya. |
| Windows refused InstallerClean access, so this file was left in place. | Windows menolak akses InstallerClean, jadi file ini dibiarkan di tempatnya. |
| Windows refused InstallerClean access, so these files were left in place. | Windows menolak akses InstallerClean, jadi file-file ini dibiarkan di tempatnya. |
| Another program is using this file, so it was left in place. Try again later. | Program lain sedang memakai file ini, jadi file ini dibiarkan di tempatnya. Coba lagi nanti. |
| Another program is using these files, so they were left in place. Try again later. | Program lain sedang memakai file-file ini, jadi semuanya dibiarkan di tempatnya. Coba lagi nanti. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | File ini terus berubah selagi InstallerClean mengerjakannya, jadi dibiarkan di tempatnya. Coba lagi nanti. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | File-file ini terus berubah selagi InstallerClean mengerjakannya, jadi dibiarkan di tempatnya. Coba lagi nanti. |
| Reading or writing this file failed, so it was left in place. | Membaca atau menulis file ini gagal, jadi file ini dibiarkan di tempatnya. |
| Reading or writing these files failed, so they were left in place. | Membaca atau menulis file-file ini gagal, jadi semuanya dibiarkan di tempatnya. |
| Something unexpected went wrong with this file, so it was left in place. | Terjadi masalah tak terduga pada file ini, jadi file ini dibiarkan di tempatnya. |
| Something unexpected went wrong with these files, so they were left in place. | Terjadi masalah tak terduga pada file-file ini, jadi semuanya dibiarkan di tempatnya. |
| One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself. | Satu file ({0}) berakhir di folder yang salah. Pada saat terakhir InstallerClean melihat bahwa file itu harus dibiarkan apa adanya, tetapi Windows tidak mengizinkannya mengembalikan file tersebut.<br><br>File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean akan mencoba memindahkannya kembali pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Menolak memindahkan file ke dalam folder Windows Installer (tujuan: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Folder cadangan harus berupa jalur lengkap ke sebuah folder, diawali huruf drive atau berbagi jaringan (misalnya D:\Backup, atau \\server\backup). InstallerClean tidak bisa memakai yang ini: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean tidak bisa lagi memastikan folder cadangan, jadi berhenti. Periksa {0}, lalu Pindai ulang dan coba lagi. |
| Cannot write to {0}. | Tidak bisa menulis ke {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Anda bisa menyimpan file di {0}, tetapi tidak bisa membukanya lagi, jadi InstallerClean tidak akan memindahkan file ke sana. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} mengarah ke {1} melalui tautan, dan Windows saat ini tidak mengizinkan InstallerClean memakai tautan seperti ini. Pilih {1} sebagai folder cadangan. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} melewati sebuah tautan, dan Windows saat ini tidak mengizinkan InstallerClean memakai tautan seperti ini. Tutup InstallerClean, buka lagi lalu pilih foldernya lagi, atau pilih folder yang tidak berada di balik tautan. |
| A file called '{0}' is already in the backup folder. | File bernama '{0}' sudah ada di folder cadangan. |

## Update check

| English | Bahasa Indonesia |
| --- | --- |
| Check for updates | Periksa pembaruan |
| Checking... | Memeriksa... |
| Up to date. | Sudah versi terbaru. |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} tersedia. Anda memakai versi {1}. |
| It's strongly recommended to use the latest version. | Sangat disarankan untuk memakai versi terbaru. |
| Download it from GitHub | Unduh dari GitHub |
| Download .NET Framework 4.8 from Microsoft | Unduh .NET Framework 4.8 dari Microsoft |
| Update now | Perbarui sekarang |
| InstallerClean will close, update, then open and scan again. | InstallerClean akan ditutup, diperbarui, lalu dibuka kembali dan memindai ulang. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Salinan ini dipasang oleh Scoop. Untuk memperbaruinya, tutup InstallerClean lalu jalankan: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Salinan ini dipasang oleh Scoop untuk semua pengguna. Untuk memperbaruinya, tutup InstallerClean, buka terminal sebagai administrator, lalu jalankan: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Versi ini memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu buka InstallerClean untuk memperbarui. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} tidak dapat dipasang secara otomatis. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean tidak dapat memastikan apakah dirinya dipasang oleh program penyiapannya, jadi tidak dapat memperbarui dirinya sendiri. |
| Copied | Tersalin |
| Couldn't copy it. Select the command and copy it yourself. | Tidak dapat menyalinnya. Pilih perintahnya lalu salin sendiri. |
| _Continue without updating | _Lanjutkan tanpa memperbarui |
| Downloading InstallerClean {0}... | Mengunduh InstallerClean {0}... |
| Checking the download... | Memeriksa unduhan... |
| The update couldn't be downloaded. | Pembaruan tidak dapat diunduh. |
| The update couldn't be installed. | Pembaruan tidak dapat dipasang. |
| What's new | Yang baru |
| Couldn't reach GitHub. Check your internet connection and try again. | Tidak bisa menjangkau GitHub. Periksa koneksi internet Anda dan coba lagi. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Pemeriksaan pembaruan menerima kesalahan alih-alih halaman rilis GitHub. Coba lagi nanti, atau buka [halaman rilis] di browser Anda. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Pemeriksaan pembaruan tidak bisa mengetahui versi mana yang terbaru dari jawaban GitHub. Coba lagi nanti, atau buka [halaman rilis] di browser Anda. |
| The check timed out. Your connection to GitHub may be slow; try again. | Pemeriksaan kehabisan waktu. Koneksi Anda ke GitHub mungkin lambat; coba lagi. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Pemeriksaan gagal karena alasan yang tidak diketahui. Detailnya ada di {0} jika Anda perlu melaporkannya. |
| The check failed for an unknown reason. The crash log could not be written. | Pemeriksaan gagal karena alasan yang tidak diketahui. Log kerusakan tidak bisa ditulis. |

## Opening links in your browser

| English | Bahasa Indonesia |
| --- | --- |
| Couldn't open your browser | Tidak bisa membuka browser Anda |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Tautannya ada di papan klip, jadi Anda bisa menempelkannya sendiri:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean juga tidak bisa menyalin tautannya ke papan klip, jadi ini dia:<br><br>{0} |

## Startup and crashes

| English | Bahasa Indonesia |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Sudah berjalan. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Terjadi kesalahan tak terduga dan InstallerClean perlu ditutup.<br><br>{0}<br><br>Detail ditulis ke:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Terjadi kesalahan tak terduga dan InstallerClean perlu ditutup.<br><br>{0}<br><br>Log kerusakan tidak bisa ditulis. |
| Startup error | Kesalahan saat memulai |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean tidak akan dimulai karena ada file bernama {0} di sebelahnya, dan InstallerClean tidak menyertakan file seperti itu. Hapus file itu, lalu buka InstallerClean lagi.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean memerlukan Windows 10 versi 1607 atau yang lebih baru, atau Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu buka InstallerClean lagi. |
| Failed to start ({0}). Details written to:<br>{1} | Gagal memulai ({0}). Detail ditulis ke:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Gagal memulai ({0}). Log kerusakan tidak bisa ditulis. |
| Administrator rights needed | Perlu hak administrator |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean perlu hak administrator untuk melihat setiap program yang terpasang di PC ini, dan saat ini tidak berjalan sebagai administrator, jadi tidak akan memindai. Tidak ada yang diubah.<br><br>Jalankan InstallerClean lagi sebagai administrator. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log merekam eksepsi tak tertangani dari InstallerClean.<br># Dengan hak tinggi, pesan eksepsi framework bisa memuat jalur file<br># dari sesi yang berjalan (termasuk profil pengguna lain yang didata<br># oleh kueri Windows Installer). Pesan kegagalan jaringan dari<br># pemeriksaan pembaruan atau pengiriman log hasil bisa memuat URL<br># tujuan serta alamat IP atau proksi yang teruraikan. Entri tentang<br># catatan Windows Installer yang tak terbaca bisa memuat SID akun<br># Windows (S-1-5-21-...) dan kode produk perangkat lunak terpasang.<br># Hapus ketiga jenis rincian itu sebelum melampirkan berkas ini ke<br># laporan bug publik.<br> |

## Tooltips (hover text)

| English | Bahasa Indonesia |
| --- | --- |
| Any tip is much appreciated | Tip berapa pun sangat dihargai |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Pembatalan diminta. InstallerClean sedang menunggu langkah yang berjalan mencapai titik berhenti. Ini bisa memakan waktu beberapa detik saat I/O berat atau panggilan basis data MSI. |
| Close | Tutup |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Sebenarnya saya seharusnya memungut biaya untuk InstallerClean, karena pembuatannya memakan banyak sekali tenaga, tetapi saya ingin tetap menggratiskannya agar bisa membantu sebanyak mungkin orang. Donasi Anda membuat semua itu sepadan dan sangat saya hargai. |
| A star helps other people find it | Bintang membantu orang lain menemukan InstallerClean |
| Minimise | Kecilkan |
| Move the unneeded files to the backup folder | Memindahkan file yang tidak diperlukan ke folder cadangan |
| Move the unneeded files to a backup folder. You'll choose it next. | Memindahkan file yang tidak diperlukan ke sebuah folder cadangan. Anda akan memilihnya sebentar lagi. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Memindahkan file yang tidak diperlukan ke folder cadangan. Folder itu ada di drive yang sama, jadi ruang kosongnya baru kembali setelah Anda menghapus folder itu. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Menghapus permanen file yang tidak diperlukan. Gunakan Pindahkan saja kalau Anda ingin kesempatan meyakinkan diri bahwa semuanya baik-baik saja. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Nama subjek dari sertifikat Authenticode yang disematkan. Rantai sertifikat tidak diverifikasi. |
| Change language. The program will restart. | Ganti bahasa. Program akan dimulai ulang. |

## Screen reader labels

| English | Bahasa Indonesia |
| --- | --- |
| Leave a tip | Beri tip |
| Leave a tip | Beri tip |
| Leave a tip | Beri tip |
| Cancel operation | Batal, operasi |
| Cancel scan | Batal, pemindaian |
| Cancel startup scan | Batal, pemindaian awal |
| Carry on without it, drive {0} | Lanjutkan tanpa menunggu, drive {0} |
| Carry on without it, {0} | Lanjutkan tanpa menunggu, {0} |
| Close | Tutup |
| Close window | Tutup jendela |
| Close result and return to main window | Tutup hasil dan kembali ke jendela utama |
| Leave a star on github | Beri bintang di github |
| Minimise | Kecilkan |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Hapus permanen menyingkirkan file yang tidak diperlukan. Batal menutup jendela tanpa menghapus apa pun. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Pindahkan menaruh file yang tidak diperlukan di folder tujuan yang dipilih. Batal membiarkannya di tempatnya. |
| Say thanks | Ucapkan terima kasih |
| Check for updates | Periksa pembaruan |
| Checks github's releases page for a newer version. | Memeriksa halaman rilis github untuk mencari versi yang lebih baru. |
| Opens the readme on github in your browser. | Membuka readme di github melalui browser Anda. |
| Opens this version's release page on github in your browser. | Membuka halaman rilis versi ini di github melalui browser Anda. |
| Opens the issue tracker on github.com in your browser. | Membuka pelacak masalah (Issues) di github.com melalui browser Anda. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Menampilkan lisensi font, ikon, dan kode yang disertakan dalam InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Jika dicentang, InstallerClean memeriksa apakah ada versi yang lebih baru di github saat Anda menjalankannya. |
| Download it from github | Unduh dari github |
| Opens InstallerClean's releases on github in your browser, newest first. | Membuka rilis InstallerClean di github melalui browser Anda, mulai dari yang terbaru. |
| Download .NET Framework 4.8 from Microsoft | Unduh .NET Framework 4.8 dari Microsoft |
| Copy the command | Salin perintah |
| Scoop's update command | Perintah pembaruan Scoop |
| Opens the licence file on github.com in your browser. | Membuka file lisensi di github.com melalui browser Anda. |
| Backup folder | Folder cadangan |
| Patches | Patch |
| Product details | Detail produk |
| Backup folder | Folder cadangan |
| Operation progress | Kemajuan operasi |
| Scan {InstallerFolder} again | Pindai ulang {InstallerFolder} |
| Scanning progress | Kemajuan pemindaian |
| Startup scan progress | Kemajuan pemindaian awal |
| Details, unneeded files | Detail, file yang tidak diperlukan |
| Available for cleanup. | Tersedia untuk dibersihkan. |
| Details, files left alone | Detail, file yang dibiarkan apa adanya |
| Read-only inventory. | Daftar baca-saja. |
| Sorted by {0}, ascending | Diurutkan berdasarkan {0}, menaik |
| Sorted by {0}, descending | Diurutkan berdasarkan {0}, menurun |
| Scan results | Hasil pemindaian |
| Result details | Detail hasil |
| File details | Detail file |
| Product details | Detail produk |
| Dialog text | Teks dialog |
| Waiting for a drive or share | Menunggu drive atau berbagi jaringan |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | File yang tidak dapat diproses |
| Explains this folder, and how to recover a file, in the README | Menjelaskan folder ini, dan cara memulihkan file, di README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Tekan Alt+{1} untuk melanjutkan tanpa menunggu. {2} |
| What the report holds | Isi laporan |
| What the report holds | Isi laporan |
| Change language | Ganti bahasa |
| The program will restart. | Program akan dimulai ulang. |

## File picker

| English | Bahasa Indonesia |
| --- | --- |
| Choose destination folder for moved files | Pilih folder tujuan untuk file yang dipindahkan |

## Version

| English | Bahasa Indonesia |
| --- | --- |
| Version {0} | Versi {0} |

## Word forms (singular and plural)

| English | Bahasa Indonesia |
| --- | --- |
| file | file |
| files | file |
| error | kesalahan |
| errors | kesalahan |
| package | paket |
| packages | paket |
| product | produk |
| products | produk |
| patch | patch |
| patches | patch |

## Sizes and times

| English | Bahasa Indonesia |
| --- | --- |
| ,  | ,  |
|  and  |  dan  |
| drive {0} | drive {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | kurang dari satu detik |
| {0:F1} seconds | {0:F1} detik |

## Command-line tool (installerclean-cli)

| English | Bahasa Indonesia |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Tidak bisa memakai {0} sebagai folder cadangan: folder itu mengarah ke {1} melalui tautan yang saat ini tidak diizinkan Windows untuk dipakai InstallerClean. Pakai {1} saja. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Tidak bisa memakai {0} sebagai folder cadangan: folder itu melewati tautan yang saat ini tidak diizinkan Windows untuk dipakai InstallerClean. Jalankan InstallerClean lagi, atau pakai folder yang tidak berada di balik tautan. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu jalankan InstallerClean lagi. |
| Error: unknown argument '{0}' | Kesalahan: argumen tidak dikenal '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Kesalahan: argumen tambahan yang tidak terduga '{0}'. Jika folder tujuan Anda mengandung spasi, apit seluruh jalur dengan tanda kutip: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Kesalahan: argumen tambahan tak terduga '{0}'. /s dan /d tidak menerima argumen lain, dan hanya satu flag yang bisa dipakai per proses. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Kesalahan: argumen tambahan yang tidak terduga '{0}'. /putback tidak menerima argumen lain. |
| Cancelling... | Membatalkan... |
| Cancelled. | Dibatalkan. |
| Error: unexpected failure ({0}). Details written to {1}. | Kesalahan: kegagalan tak terduga ({0}). Rincian ditulis ke {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Kesalahan: kegagalan tak terduga ({0}). Log kerusakan tidak bisa ditulis. |
| Scanning {InstallerFolder}... | Memindai {InstallerFolder}... |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Dikembalikan ke {InstallerFolder}, tempat file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Dikembalikan ke {InstallerFolder}, tempat file-file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Dikembalikan ke {InstallerFolder}, tempat file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Dikembalikan ke {InstallerFolder}, tempat file-file itu seharusnya berada: {0}. Proses Pindahkan atau Hapus sebelumnya meninggalkannya di folder yang salah. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Satu file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} file ({0}) berada di folder yang salah. Proses Pindahkan atau Hapus sebelumnya membiarkannya di sana. File-file itu seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya, tetapi sekarang ada di dalam {1}. InstallerClean tidak bisa memindahkannya kembali kali ini dan akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean tidak bisa selesai memeriksa folder miliknya sendiri, {0}, untuk mencari file yang ditinggalkan proses Pindahkan atau Hapus sebelumnya, jadi mungkin masih ada yang berada di folder yang salah. File .msi atau .msp apa pun di sana seharusnya berada di {InstallerFolder}, bersama file lain yang dibiarkan apa adanya. InstallerClean akan mencoba lagi pada pemindaian berikutnya, atau Anda bisa memindahkannya kembali sendiri. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Menunggu proses InstallerClean lain selesai mengembalikan file ke {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Proses InstallerClean lain masih mengembalikan file ke {InstallerFolder}, jadi pemindaian ini dilanjutkan tanpa menunggunya selesai. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Proses ini tidak mengembalikan apa pun: proses InstallerClean lain masih mengembalikan file ke {InstallerFolder} saat proses ini berhenti menunggunya. |
| Found {0} unneeded {1} to clean up ({2}). | Ditemukan {0} {1} tidak diperlukan untuk dibersihkan ({2}). |
| No unneeded files identified. | Tidak teridentifikasi file yang tidak diperlukan. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program itu bisa gagal. Untuk mengembalikan file itu, Anda butuh pemasang versi yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file ini. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa tidak akan berhasil. Untuk pemasang .msi, jalankan msiexec /fv "&lt;jalur ke pemasang&gt;" sebagai administrator; untuk .exe, jalankan lalu pilih Perbaiki jika tersedia. Ini semestinya mengembalikan file itu dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows punya catatan untuk {0} file yang tidak ada di {InstallerFolder}: {1}. Sehari-hari ini tidak menimbulkan masalah, tetapi pembaruan atau pencopotan program-program itu bisa gagal. Untuk mengembalikan sebuah file, Anda butuh pemasang versi program itu yang sudah Anda miliki, dari pembuat programnya. Versi yang lebih baru tidak bisa: versi baru harus lebih dulu menghapus versi yang Anda miliki, dan justru langkah itulah yang membutuhkan file itu. Mencopot lebih dulu juga tidak berhasil, karena alasan yang sama. Membuka pemasang dengan cara biasa tidak akan berhasil. Untuk pemasang .msi, jalankan msiexec /fv "&lt;jalur ke pemasang&gt;" sebagai administrator; untuk .exe, jalankan lalu pilih Perbaiki jika tersedia. Ini semestinya mengembalikan file itu dan membiarkan pengaturan Anda apa adanya, tetapi Microsoft tidak menjaminnya. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean berhenti menunggu drive {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa drive itu dibiarkan apa adanya. Setelah drive itu kembali merespons dengan normal, jalankan perintahnya lagi. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean berhenti menunggu {0}, jadi file apa pun yang tidak bisa diperiksanya tanpa lokasi itu dibiarkan apa adanya. Setelah lokasi itu kembali merespons dengan normal, jalankan perintahnya lagi. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean berhenti menunggu lebih dari satu drive atau berbagi jaringan ({0}), jadi file apa pun yang tidak bisa diperiksanya tanpa drive atau berbagi jaringan itu dibiarkan apa adanya. Setelah semuanya kembali merespons dengan normal, jalankan perintahnya lagi. |
| Deleting {0} unneeded {1}... | Menghapus {0} {1} yang tidak diperlukan... |
| Permanently deleted {0} unneeded {1}. | {0} {1} yang tidak diperlukan telah dihapus permanen. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Kesalahan: tujuan pemindahan tidak ditentukan. Gunakan /m JALUR. (Default yang diatur di GUI bersifat per-pengguna dan tidak berlaku untuk tugas terjadwal atau proses akun layanan.) |
| Error: destination cannot be inside the Windows Installer folder. | Kesalahan: tujuan tidak boleh berada di dalam folder Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Kesalahan: tujuan harus berupa jalur absolut lengkap. Diterima: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Kesalahan: tujuan {0} mengarah ke dalam folder sistem Windows. Pilih jalur di luar %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% dan %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Kesalahan: ruang tidak cukup di {0}. Memindahkan file-file ini perlu {1} sedangkan yang tersedia {2}. Tidak ada yang dipindahkan. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Kesalahan: ada yang sedang memakai Windows Installer saat ini, misalnya Windows Update atau program yang sedang dipasang atau dihapus. /m dan /d diblokir selama itu berjalan. Coba lagi setelah itu selesai. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Kesalahan: sebuah pemasangan sebelumnya oleh Windows Installer belum selesai. /m dan /d diblokir, jadi InstallerClean tidak akan menyentuh {InstallerFolder}. Mulai ulang Windows, lalu jalankan perintahnya lagi. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Kesalahan: Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya ({0}). /m dan /d diblokir. Mulai ulang Windows, lalu coba lagi. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Kesalahan: Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi tidak bisa memastikan file-file itu tidak ada di {InstallerFolder}. /m dan /d diblokir. Mulai ulang Windows, lalu coba lagi. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Kesalahan: InstallerClean tidak bisa membaca salah satu nilai registri yang diperiksanya sebelum menyentuh {InstallerFolder}, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pembacaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Kesalahan: InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan pemasangan yang sedang berjalan. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pemeriksaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Kesalahan: InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk, karena Windows memberikan kesalahan: {0} (kesalahan {1}), jadi tidak bisa mengesampingkan pemasangan yang sedang berjalan. /m dan /d diblokir. Restart Windows lalu coba lagi. Kalau pemeriksaannya tetap gagal, ini bukan komputer yang bisa dibersihkan InstallerClean. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Kesalahan: Windows Installer masih berjalan, seperti biasanya selama beberapa menit setelah sebuah program dipasang, diperbarui, atau dihapus, dan selama jendela penginstal masih dibiarkan terbuka. /m dan /d diblokir sampai Windows Installer berhenti. Coba lagi dalam beberapa menit. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Kesalahan: Windows Installer memiliki sesuatu yang belum selesai, jadi /m dan /d diblokir dan InstallerClean tidak akan menyentuh {InstallerFolder}. Coba lagi setelah itu beres. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Menunggu Windows Installer selesai. InstallerClean akan melanjutkan sendiri setelah Windows Installer selesai. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Menunggu Windows Installer berhenti. Biasanya ia berhenti sendiri dalam beberapa menit, lalu InstallerClean melanjutkan. Kalau Windows Update sedang memasang pembaruan, biarkan sampai selesai. Kalau ada jendela pemasangan program yang terbuka, selesaikan pemasangannya atau tutup jendela itu. Atau tekan Ctrl+C untuk membatalkan, lalu coba lagi nanti. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Menunggu pemasangan yang belum selesai. Kalau tidak ada yang sedang dipasang, tekan Ctrl+C lalu mulai ulang Windows. |
| Checking the remaining files again. | Memeriksa ulang file yang tersisa. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Kesalahan: Windows Installer tetap sibuk selama 30 menit, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. Jalankan perintahnya lagi nanti untuk melanjutkan. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Kesalahan: catatan Windows Installer terus berubah selama InstallerClean memeriksa file, yang terjadi saat program sedang dipasang atau diperbarui, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. Coba lagi setelah pemasangan selesai. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Kesalahan: Windows tidak mengizinkan InstallerClean memantau kunci registri tempat Windows Installer menyimpan catatannya, sehingga InstallerClean tidak bisa tahu apakah catatan itu berubah selama InstallerClean bekerja, dan InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Kesalahan: InstallerClean tidak bisa membuat folder yang diperlukannya di dalam {InstallerFolder} (kesalahan Windows {0}), jadi tidak ada yang dipindahkan atau dihapus. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi InstallerClean berhenti. File yang sudah dipindahkan atau dihapus tetap seperti itu. File lainnya tidak disentuh. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Windows Installer sedang sibuk saat pemindaian dimulai, misalnya dengan Windows Update atau program yang sedang dipasang atau dihapus, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Jalankan perintahnya lagi setelah itu selesai. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Saat pemindaian dimulai, sebuah pemasangan sebelumnya oleh Windows Installer belum selesai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai pemasangan itu selesai. Mulai ulang Windows, lalu jalankan perintahnya lagi. Pemasangan yang menunggu mulai ulang akan berlanjut setelah Windows dimulai ulang. Kalau pesan ini muncul lagi, jalankan lagi penginstal program yang tadinya sedang dipasang atau dihapus, dan Windows Installer akan menawarkan untuk membatalkan perubahan yang dibuat oleh pemasangan yang tidak diselesaikannya. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Saat pemindaian dimulai, Windows memiliki perubahan pada {InstallerFolder} yang menunggu mulai ulang berikutnya, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Saat pemindaian dimulai, Windows memiliki perubahan file yang menunggu mulai ulang berikutnya, dan InstallerClean tidak bisa mengetahui file mana saja yang terpengaruh, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai perubahan itu diterapkan. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean tidak bisa membaca pengaturan Windows yang diperiksanya, jadi tidak bisa tahu apakah Windows Installer sedang sibuk atau punya pekerjaan yang menunggu restart saat pemindaian dimulai. InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | InstallerClean tidak bisa memeriksa apakah Windows Installer sedang sibuk saat pemindaian dimulai. Windows memberikan kesalahan: {0} (kesalahan {1}). InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya selama Windows Installer sedang sibuk. Mulai ulang Windows, lalu jalankan perintahnya lagi. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Windows Installer memiliki sesuatu yang belum selesai saat pemindaian dimulai, jadi InstallerClean membiarkan apa adanya file yang tidak bisa diperiksanya sampai hal itu selesai. Jalankan perintahnya lagi setelah hal itu selesai. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | Jam PC ini mundur atau tertinggal selama pemindaian berjalan, jadi InstallerClean membiarkan apa adanya file yang tidak bisa dipastikan apakah baru saja ditambahkan atau diubah. Jalankan perintahnya lagi. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan bahwa sebuah file menjadi diperlukan di tengah jalan. Tidak ada yang dihapus. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Kesalahan: Windows menolak izin InstallerClean untuk memeriksa apakah Windows Installer sedang sibuk, jadi tidak bisa mengesampingkan bahwa sebuah file menjadi diperlukan di tengah jalan. Tidak ada yang dipindahkan. |
| Moving {0} unneeded {1} to {2}... | Memindahkan {0} {1} yang tidak diperlukan ke {2}... |
| Moved {0} unneeded {1}. | {0} {1} yang tidak diperlukan telah dipindahkan. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Pastikan program Anda masih bisa diperbarui dan dicopot seperti biasa, lalu hapus {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}. File aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan itu. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Anda boleh menghapus salinan berlebih dari file penginstal yang ditinggalkan InstallerClean di folder cadangan Anda: {0}. File-file aslinya tidak dipindahkan dan masih ada di {InstallerFolder}. Windows tidak mengizinkan InstallerClean menghapus salinan-salinan itu. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean gratis. Jika bermanfaat, tip sangat dihargai: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Perbarui sekarang? Sangat disarankan untuk memakai versi terbaru. [{0}/{1}] |
| Y | Y |
| N | T |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Tidak ada jawaban setelah satu menit, jadi InstallerClean memperbarui tanpa bertanya, seperti saat tidak ada orang yang dapat menjawab. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Kirim laporan anonim dari proses ini? Disimpan di {0}. Ketik ? untuk melihat isinya. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Kirim laporan susulan anonim atas laporan pertama PC ini? Pada proses pertama itu, beberapa file harus dibiarkan apa adanya karena Windows Installer mungkin sedang sibuk atau punya pekerjaan yang menunggu mulai ulang. Laporan ini menunjukkan bagaimana proses hari ini berjalan. Disimpan di {0}. Ketik ? untuk melihat isinya. [{1}/{2}/?] |
| the chart at {0} | grafik di {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Laporan ini menambahkan hasil Anda ke {0}, yang menunjukkan berapa banyak ruang yang dikosongkan orang dengan InstallerClean. Laporan ini juga memuat detail teknis berikut untuk membantu saya menemukan bug: |
| The full report is printed below. | Laporan lengkap dicetak di bawah ini. |
| Report sent. Thank you. | Laporan terkirim. Terima kasih. |
| Report not sent. | Laporan tidak dikirim. |
| No answer after a minute. | Tidak ada jawaban setelah satu menit. |
| Cancelled while sending the report. It may have arrived anyway. | Dibatalkan saat laporan dikirim. Laporan mungkin tetap sampai. |
| The report could not be sent. It is kept in {0}. | Laporan tidak dapat dikirim. Laporan disimpan di {0}. |
| Sending a report left waiting by an earlier run. | Mengirim laporan yang tertunda sejak proses sebelumnya. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | Versi baru akan memindai dan menampilkan daftar temuannya, tanpa menghapus apa pun. Untuk menghapus, jalankan /d lagi setelahnya. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | Versi baru akan memindai dan menampilkan daftar temuannya, tanpa memindahkan apa pun. Untuk memindahkan, jalankan /m lagi setelahnya. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean sedang digunakan, jadi tidak dapat memperbarui dirinya sekarang. |
| Running {0} with InstallerClean {1} instead. | Menjalankan {0} dengan InstallerClean {1} sebagai gantinya. |
| The newer version couldn't be run. | Versi yang lebih baru tidak dapat dijalankan. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Menjalankan {0} dengan InstallerClean {1}. Versi ini akan menggantikan salinan ini setelah proses selesai. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Versi ini memerlukan .NET Framework 4.8. Pasang dari Microsoft, mulai ulang PC, lalu jalankan InstallerClean lagi untuk memperbarui. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Mudah untuk dibatalkan. Pindahkan kembali dari {0} ke {InstallerFolder} dan semuanya akan kembali seperti semula. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean tidak bisa lagi memastikan folder cadangan, jadi berhenti. Periksa {0}, lalu jalankan perintahnya lagi. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Proses InstallerClean lain memegang kunci instans-tunggal (jendela aplikasi, proses baris perintah lain, atau program penghapus instalasinya). Kode keluar 75 (sementara); aman untuk dicoba lagi nanti. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Dihentikan setelah menghapus {0} dari {1} {2}: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 2 (sebagian). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Dihentikan setelah memindahkan {0} dari {1} {2} ke {3}: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 2 (sebagian). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Dihentikan sebelum menghapus file apa pun: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 75 (sementara). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Dihentikan sebelum memindahkan file apa pun: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. Jalankan perintah yang sama lagi. Kode keluar 75 (sementara). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Dihentikan tanpa ada file yang dihapus: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. File yang tercantum di atas tidak bisa dihapus. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Dihentikan tanpa ada file yang dihapus: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. {0} file yang tercantum di atas tidak bisa dihapus. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Dihentikan tanpa ada file yang dipindahkan: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. File yang tercantum di atas tidak bisa dipindahkan. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Dihentikan tanpa ada file yang dipindahkan: InstallerClean tidak bisa lagi memastikan bahwa tidak ada InstallerClean lain yang sedang bekerja. {0} file yang tercantum di atas tidak bisa dipindahkan. Jalankan perintah yang sama lagi. Kode keluar 1 (kesalahan). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean perlu hak administrator untuk melihat setiap program yang terpasang di PC ini, dan saat ini tidak berjalan sebagai administrator, jadi tidak akan memindai. Tidak ada yang diubah. Jalankan lagi dari prompt administrator. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean perlu hak administrator untuk mengembalikan file ke {InstallerFolder}, dan saat ini tidak berjalan sebagai administrator, jadi tidak ada yang dikembalikan. Tidak ada yang diubah. Jalankan lagi dari prompt administrator. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Catatan: penulisan ke Log Peristiwa gagal. Periksa izin log Aplikasi atau Kebijakan Grup. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - pembersihan {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Menghapus file .msi/.msp cache yang tak lagi dibutuhkan program terpasang. |
| Needs an elevated (administrator) prompt and won't scan without one. | Perlu prompt administrator; tanpanya tidak akan memindai. |
| Usage: | Penggunaan: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     Tampilkan bantuan ini (juga /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  Cetak versi (juga -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  Cetak pemberitahuan pihak ketiga |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         Pindai saja - daftar yang tak dipakai |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         Hapus permanen yang tidak diperlukan |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         Pindahkan ke folder cadangan tersimpan |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m JALUR   Pindahkan ke jalur yang ditentukan |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli menahan prompt sampai selesai, sehingga skrip atau<br>tugas terjadwal bisa menunggunya. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Folder disimpan per pengguna; tugas terjadwal atau SYSTEM: /m JALUR. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Sebelum memindai, alat ini memeriksa versi InstallerClean yang lebih baru,<br>kecuali “Periksa pembaruan secara otomatis” dimatikan untuk akun yang<br>menjalankannya. Jika jendelanya tampil di layar dan input maupun outputnya<br>tidak dialihkan, alat ini bertanya sebelum memperbarui, dan memperbarui<br>jika tidak ada yang menjawab dalam satu menit. Di tempat lain, misalnya<br>tugas terjadwal yang diatur berjalan baik ada maupun tidak ada yang masuk,<br>alat ini memperbarui tanpa bertanya. Tambahkan /noupdate untuk melewati<br>pemeriksaan. |
| Exit codes: | Kode keluar: |
|   0   success: the run did what it was asked |   0   berhasil: menjalankan yang diminta |
|   1   nothing processed: the run failed or was refused |   1   tidak ada yang diproses: proses gagal atau ditolak |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   sebagian: sebagian diproses, sebagian tidak (gagal atau Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  sementara: kondisi sementara memblokir proses (lihat pesannya) |
|   130 cancelled (Ctrl+C) |   130 dibatalkan (Ctrl+C) |
