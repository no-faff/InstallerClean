<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <strong>繁體中文</strong> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>一款開源工具，安全清理 <code>C:\Windows\Installer</code>，這個悄悄吃掉您磁碟空間的隱藏 Windows 資料夾。</strong></p>

<p align="center"><em>久久用上一次。說不定能省下一點空間。一身清爽，繼續上路。</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="授權條款：Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub 版本"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-176k-brightgreen" alt="總下載次數"></a>
</p>

- **這是什麼：** `C:\Windows\Installer` 是一個隱藏資料夾，Windows 把以 `.msi` 套件安裝之程式的安裝程式和更新放在這裡，例如 Adobe Acrobat Reader、LibreOffice，以及其他軟體順帶裝上的 Visual C++ 執行階段。時間一久，裡面會積下這台電腦已經用不到的檔案。Windows 內建的磁碟清理和儲存空間感知器不碰它，CCleaner 和 BleachBit 這類第三方清理工具也不碰。InstallerClean 只做這一件事：找出這些檔案，把它們刪除，或移到備份。

- **值得花幾分鐘：** 尤其是當 [WinDirStat](https://github.com/windirstat/windirstat)、WizTree 或 TreeSize 這類磁碟空間工具讓您看到 `C:\Windows\Installer` 很大，或者您只是需要為 C 磁碟機多騰出一些空間時，不妨執行一下。它在開啟時會自動掃描，通常幾秒鐘就好，並顯示能釋放多少。刪除檔案只要按一下，再按一下確認。試試看：大多數電腦都有空間可以釋放，而且您不需要知道那些檔案是什麼。

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-1-light.svg"><img src="docs/quotes/zh-TW-1-light.svg" width="400" alt="Legally_Alienated, YouTube（譯自英文原帖）：哇，剛剛清出了將近 200GB 的磁碟空間。我花了好幾個小時想搞清楚這台快 10 年的老電腦空間都跑去哪了，現在終於知道了，也能解決了，非常感謝"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-2-light.svg"><img src="docs/quotes/zh-TW-2-light.svg" width="400" alt="一位好心的捐款者（譯自英文原帖）：安裝和使用都很簡單，說明也很清楚。做得好！"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-3-light.svg"><img src="docs/quotes/zh-TW-3-light.svg" width="400" alt="一位好心的捐款者（譯自英文原帖）：1 分鐘幫我省下 12 GB。讚。"></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-4-light.svg"><img src="docs/quotes/zh-TW-4-light.svg" width="400" alt="BSRider, r/sysadmin（譯自英文原帖）：我會建議用 InstallerClean [...]，它有純命令列版本（想要圖形介面的話有免安裝版），可以直接用排定的工作寫成指令碼執行 [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-5-light.svg"><img src="docs/quotes/zh-TW-5-light.svg" width="400" alt="leehelck4606, YouTube（譯自英文原帖）：用這個找回了 4 gb。不多，但積少成多。"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-TW-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-TW-6-light.svg"><img src="docs/quotes/zh-TW-6-light.svg" width="400" alt="一位好心的捐款者（譯自英文原帖）：謝謝這個應用程式！現在我的筆電可以繼續用了！"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-zh-TW-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-zh-TW-light.svg" />
    <img alt="長條圖，顯示有多少份報告釋放了空間，以及各自釋放了多少" src="docs/reports-zh-TW-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **能騰出多少空間：** 上面的圖表來自透過應用程式傳送的選擇性報告（謝謝大家）。在釋放了空間的那 <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> 當中，釋放空間的中位數是 <!-- reports-median-start -->1.4 GB<!-- reports-median-end -->。這些檔案您很可能根本不知道它們的存在，它們只是白白占著空間。在*所有*電腦中，有 <!-- reports-over5gb-start -->18.9%<!-- reports-over5gb-end --> 釋放了 5 GB 或以上，還有一些人釋放了數百 GB。安裝的 MSI 軟體越多，不需要的檔案就越多。
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>點擊查看</kbd> 如果報告能準確反映全部 176,686 次下載，圖表會是什麼樣</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-zh-TW-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-zh-TW-scaled-light.svg" />
      <img alt="長條圖，依報告等比例放大，顯示有多少次下載會釋放空間，以及各自會釋放多少" src="docs/reports-zh-TW-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**安全嗎：** 安全。只有當 Windows Installer 的記錄（用兩種方式讀取）顯示這台電腦上沒有任何已安裝的東西需要某個檔案時，它才會把這個檔案列出來，而且在移動或刪除每個檔案之前，都會再檢查一次。凡是它無法確定的，一律原樣保留。[運作原理](#運作原理)有詳細說明。InstallerClean 已被下載超過 150,000 次，並有超過 6,000 台電腦傳回了選擇性的詳細報告，說明它們第一次執行的情況。在大家提出的 [issue](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) 中，沒有一則是說它弄壞了什麼；它在檔案判斷上出過的錯，都是錯在謹慎的那一邊，而且已經修正。如果您透過 WSUS 或共用安裝點管理電腦，請[先讀這個](#sysadmins)。
- **不涉及任何關於您的資訊：** 開源（Apache 2.0）。不用帳戶，沒有廣告，沒有追蹤，也沒有任何東西在背景執行。它會在您執行時到 GitHub 查一下有沒有新版本，這可以關掉；您第一次在一台電腦上執行它時，它會傳送一份關於這次執行情況的匿名報告（極少數情況下還有一份後續報告），除非您在結果畫面上取消勾選那個方塊。
- **取得方式：** [下載最新版本](../../releases/latest)。執行它；按過 [Windows 顯示的任何警告](#unknown-publisher)和[系統管理員提示](#admin)。把它找到的檔案移走或刪掉。完成。

[![在 Ko-fi 上支持我](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## 目錄

- [沒有人告訴您的資料夾](#沒有人告訴您的資料夾)
- [尋求協助](#尋求協助)
- [InstallerClean 做什麼](#installerclean-做什麼)
- [螢幕擷取畫面](#螢幕擷取畫面)
- [運作原理](#運作原理)
- [下載](#下載)
  - [檢查下載的檔案本身](#檢查下載的檔案本身)
- [常見問題](#常見問題)
- [命令列](#命令列)
  - [如果您透過 WSUS 或共用安裝點管理電腦](#sysadmins)
- [協助工具](#協助工具)
- [程式碼簽署原則](#程式碼簽署原則)
- [隱私權](#隱私權)
- [它不做什麼](#它不做什麼)
- [其他工具](#其他工具)
- [如果 C:\Windows\Installer 裡少了檔案](#recovery)
- [系統需求](#系統需求)
- [從原始碼建置](#從原始碼建置)
- [參與貢獻](#參與貢獻)
- [支持本專案](#支持本專案)
- [Star 歷史](#star-歷史)
- [授權條款](#授權條款)

---

## 沒有人告訴您的資料夾

每台 Windows 電腦上都有一個名為 `C:\Windows\Installer` 的隱藏資料夾。每當您安裝使用 Windows Installer 機制的軟體，或替 Microsoft Office、Adobe Acrobat、Visual Studio 等任何以 `.msi` 為基礎的應用程式套用修補程式時，那個安裝程式或 `.msp` 修補程式檔案的副本就會放進這個資料夾，然後一直留在那裡。

較新的修補程式取代較舊的時，兩個都還在。很久以前就解除安裝的軟體，它們的安裝程式也還在。DISM 管的則是另一個資料夾。時間一久，資料夾越來越大：1 GB、5 GB、20 GB、50 GB。在大量使用 MSI 軟體的電腦上（Acrobat 是常見的元兇），它可以[超過 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/)。

這些不是那種會自己重新填滿的暫存檔。它們是貨真價實的累贅：已經不在了的軟體留下的舊安裝程式，以及被取代了好幾次的修補程式。一旦清掉，就不會再回來。

InstallerClean 會找出不需要的檔案，並安全地清除它們。

## 尋求協助

如果您曾經為了這個資料夾上網求助，大概就知道結局會是什麼樣子。有人的 `C:\Windows\Installer` 有 180 GB，問要怎麼清理。[得到的回答是執行磁碟清理](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb)。一試，清出了 600 MB，卻沒有一點來自那個資料夾（因為磁碟清理根本不碰 `C:\Windows\Installer`）。然後討論串就沒了下文。

> *「我找到的討論串都在推薦同樣那幾招，根本解決不了問題，然後就沒人回了。」*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/)（譯自英文原帖）

要不然就是叫人乾脆別碰它。在某個討論串裡，有人的 Installer 資料夾有 60 GB，得到的回覆是[「別去動它」](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/)。提問的人追問那該怎麼辦，回覆是：*「我剛剛不是說了嗎。」*

一般的建議把兩件不同的事混為一談。隨便亂刪檔案，會讓那些檔案所屬的程式再也無法更新或解除安裝。只清除這台電腦上沒有任何東西認領的檔案，或 Windows 記錄為已被取代的檔案，則不會。InstallerClean 做的是後者。

## InstallerClean 做什麼

1. **掃描** `C:\Windows\Installer`，找出其中的 `.msi` 和 `.msp` 檔案
2. **詢問** Windows Installer 哪些還需要，同時也從登錄把同一批記錄再讀一遍
3. **原樣保留**每一個仍被程式需要的檔案，以及兩次讀取之間無法定論的一切
4. **告訴您能釋放多少**，以及有多少原樣保留，還可以另外開啟詳細資料視窗，逐一列出每個檔案
5. **清除不需要的檔案**：把它們移到您選擇的備份資料夾，或永久刪除

## 螢幕擷取畫面

<p>
  <img src="docs/screenshots/zh-TW/01-initial-scan.webp" alt="啟動畫面，掃描結束時顯示 InstallerClean 標誌" width="900"><br>
  <em>初始掃描。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/02-main-window.webp" alt="主視窗，顯示「109 個不需要的檔案可清理」（5.56 GB）和「34 個檔案原樣保留」（785.8 MB），還有一個備份資料夾方塊，以及「永久刪除」和「移動」按鈕" width="900"><br>
  <em>結果：有多少可以清除，有多少原樣保留。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/03-details-safe-to-delete.webp" alt="「不需要的檔案，可安全刪除」視窗，依大小排序列出可清除的檔案，附上每個檔案可清除的原因，並顯示所選檔案的詳細資料" width="900"><br>
  <em>可以清掉的那些檔案的詳細資料：每一個為什麼不再需要，以及檔案本身是怎麼描述自己的。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/04-details-left-alone.webp" alt="「原樣保留的檔案」視窗，列出已安裝的程式，並顯示所選封裝本身附帶的詳細資料" width="900"><br>
  <em>原樣保留的那些檔案的詳細資料：Windows 說每一個屬於哪個程式，以及檔案本身是怎麼描述自己的。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/05-move-dialog.webp" alt="移動確認方塊，詢問是否要把 109 個檔案（5.56 GB）移到所選的備份資料夾" width="900"><br>
  <em>兩種動作之前都會先確認。「移動」會把檔案備份到您選擇的資料夾。或者直接永久刪除。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/06-moving.webp" alt="移動進行中的進度畫面：109 個檔案中的 72 個（61%）、目前正在移動的檔案，以及「取消」按鈕" width="900"><br>
  <em>移動進行中。移到同一個磁碟機上是一瞬間的事。移到另一個磁碟機上，GB 越多，花的時間越久。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/07-success-done.webp" alt="完成畫面，顯示已釋放 5.56 GB，109 個檔案已移到備份資料夾，並提醒等一切正常後再刪除那個資料夾，下方是「贊助」按鈕和「傳送匿名報告」方塊" width="900"><br>
  <em>完成。空間拿回來了。檔案先備份著，等您確定一切正常為止。然後把備份資料夾刪掉。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-TW/08-scanned-again-all-clean.webp" alt="再次掃描後的「乾乾淨淨」畫面：C:\Windows\Installer 中沒有需要清理的內容" width="900"><br>
  <em>再次掃描之後。已經沒有什麼可清的了。</em>
  <br><br>
</p>

## 運作原理

Windows Installer 安裝一個程式時，會把安裝程式（一個 `.msi` 檔案）的一份副本留在 `C:\Windows\Installer` 裡；套用更新（一個 `.msp` 修補程式）時，也會把它的副本留下。日後修復、更新或解除安裝這個程式時，靠的就是這些副本，這也是為什麼安裝早就結束了，它們卻還留在那裡。已經沒有任何東西需要的副本也會留著，例如後來已解除安裝的程式的副本，以及已被較新更新取代的舊更新的副本。

InstallerClean 只會出於兩個原因之一，把某個檔案列為可安全刪除：

- **孤立：** 這台電腦上沒有任何東西認領它。沒有任何已安裝的程式、也沒有任何已登錄的更新指名這個檔案。
- **已被取代：** Windows 記錄了一個較新的更新已經取代了它，而且這裡沒有任何程式還能退回到它。Windows 會把這種檔案一直留著，直到它所屬的每一個程式都已解除安裝，或者這個更新已從所有這些程式上移除，所以一台裝了 Adobe Acrobat 一段時間的電腦，可能存著好幾個。

InstallerClean 掃描時知道的，是 Windows Installer 在這台電腦上有記錄的那些程式，下面說的一切都是針對它們。

### 判定哪些檔案已不被需要

**它問 Windows Installer，並把同一批記錄換一種方式再讀一遍。** 它透過 `msi.dll` 裡的 API 向 Windows Installer 要這台電腦上每一個帳戶下已安裝的每一個程式，以及登錄到每個程式上的每一個更新，連同它們各自指名的快取檔案。Windows 是一筆一筆地交出這些，直到它說沒有了為止，而中途就停下的清單，看起來跟讀到最後的那份一模一樣。所以 InstallerClean 也直接從登錄把同樣的記錄讀一遍，涵蓋每一個帳戶，登錄機碼是一次就交出它整份清單的；凡是登錄指名、而第一次讀取漏掉的程式，也都會再去問。第二次讀取只能增加仍然需要的檔案。

**它把每一筆記錄對到檔案本身，而不是對到名稱怎麼拼。** 一筆記錄是用路徑來指名它的快取檔案的，而同一個檔案可以經由好幾種路徑到達（短檔名、連結、通往同一個資料夾的另一條路）。InstallerClean 問 Windows 每個路徑實際上對應磁碟上的哪個檔案，比對的是檔案，不是名稱。如果 Windows 不肯辨識某筆記錄的檔案，或不肯說某個記錄的路徑指向哪裡，這一次就不會把任何靠列出資料夾找到的檔案列出來，因為其中任何一個都可能就是那筆記錄說的那個。

**它也從另一頭問起。** 孤立是靠「沒有」來判定的，而 InstallerClean 沒找到記錄，看起來也是一樣。所以在列出一個沒人認領的安裝程式之前，它會開啟這個檔案，讀出它是給哪個程式用的，再問 Windows 那個程式是否已安裝。如果已安裝，這個檔案就留下，除非能證明那個程式的每一份安裝都用的是另一個檔案。它還會把這個檔案和每個程式當初安裝時的來源位置做比對，因為程式可以回到那些地方去。一個沒人認領的更新檔案，則會被問它是哪一個更新，只要 Windows 仍登錄著那個更新，它就留下，除非已登錄之更新自己的快取副本是另一個存在的檔案。凡是它無法開啟、辨識或比對的檔案，一律留下。網路磁碟機或共用資料夾如果沒有及時回應，這次掃描就不再等它：所有依賴它的檔案都會留下，InstallerClean 會點出那個磁碟機或共用資料夾的名稱，這樣您可以等它有回應之後再掃描一次。

**只有在沒有任何程式可能回頭去找一個被取代的更新時，才會把它列出來。** 一個更新可以登錄到好幾個程式上，卻只在其中一個之下被取代。所以只有在以下幾點全部成立時，一個「已被取代」的檔案才會被列出來：

- Windows 記錄這個更新無法解除安裝；
- 這台電腦上的每一個程式都已被問過是否持有這個更新，而且沒有一個還套用著它；
- 更新檔案本身指名的那些程式也已被問過；
- 持有這個更新、或被它指名的程式，沒有一個還持有 Windows 說可以解除安裝的更新，因為復原其中一個，可能會回頭去找那個較舊的檔案；
- 在這個更新仍可套用的已安裝程式中，沒有一個缺少它。

上述任何一點得不到答案，檔案就留下；如果這次掃描連某個程式或某筆記錄都無法判定，這一次就不會列出任何「已被取代」的檔案。

**如果讀不到足夠的資料，它就什麼也不列。** 程式或更新的清單如果讀不出來、被 Windows 拒絕，或是沒有結束，它在重試之後就會停止掃描。資料夾無法完整列出，或記錄完全沒有指向資料夾裡的檔案，也一樣。InstallerClean 會說明原因，並且什麼也不列。

**凡是可能正在變動的，它都不碰。** 它是先列出資料夾，再讀取記錄，所以在那之後才加進來的檔案不會成為候選。如果掃描開始時 Windows Installer 正忙（因為 Windows Update，或有程式正在安裝或移除）、有一個安裝還沒完成，或者對資料夾的某項變更正在等待重新啟動，那一次它會把每一個沒人認領的檔案都留著，並請您再掃描一次。掃描開始之後有變動的沒人認領的檔案同樣留下，判斷依據是它的時間戳記和 NTFS 變更日誌，後者連以舊時間戳記複製進來的檔案也抓得到。如果這台電腦的時鐘在掃描期間往回撥了，就只會列出變更日誌顯示沒有變動的、沒人認領的檔案。

**它只碰直接放在 `C:\Windows\Installer` 裡的 `.msi` 和 `.msp` 檔案。** 它不會進入子資料夾，凡是連結，或 Windows 解析後指向資料夾之外某處的檔案，一律不碰。

<details>
<summary>這裡用到的 Windows Installer 呼叫</summary>

- `MsiEnumProductsEx` 列出每一個已安裝的程式；用單一產品代碼再呼叫一次，則是問某個特定程式是否已安裝
- `MsiEnumPatchesEx` 列出已登錄的更新，既按程式列，也在整台電腦的範圍內列
- `MsiGetProductInfoEx` 讀取一個程式的名稱、它指名的快取檔案，以及它是不是同一程式的多份安裝之一
- `MsiGetPatchInfoEx` 讀取一個更新的狀態、Windows 能否解除安裝它，以及它指名的快取檔案
- `MsiSourceListEnumSources`、`MsiSourceListEnumMediaDisks` 和 `MsiSourceListGetInfo` 讀取每個程式當初是從哪裡安裝的
- `MsiDeterminePatchSequence` 問一個已被取代的更新，對一個沒有它的程式是否仍然適用
- `MsiGetSummaryInformation` 和 `MsiSummaryInfoGetProperty` 從更新檔案裡讀出它可以套用到哪些程式上
- `MsiOpenDatabase`、`MsiDatabaseOpenView`、`MsiViewExecute`、`MsiViewFetch` 和 `MsiRecordGetString` 從安裝程式檔案裡讀出它是給哪個程式用的

</details>

### 按下「移動」或「永久刪除」時

**它會先再檢查一遍。** 您確認之前什麼都不會發生。確認之後，InstallerClean 會等到 Windows Installer 不忙，然後對列出的每一個檔案把整套判定重做一遍，重新讀取記錄，同時監看登錄裡 Windows Installer 的記錄。如果它們在檢查期間有變動，它會再檢查一遍。第二次檢查沒有確認的檔案會被留下，完成畫面會告訴您有多少個。視窗會一直等 Windows Installer，要等多久都行，並有「取消」可按；命令列最多等 30 分鐘（見[寫進指令碼之前](#寫進指令碼之前)）。

**然後它一次處理一個檔案。** 對每個檔案，它會：

1. 開啟這個檔案，讓其他任何東西都無法讀取、寫入或執行它；
2. 就在原位把它標記為待刪除；
3. 再檢查一次 Windows Installer 的記錄沒有變動，而且它沒有在安裝任何東西；
4. 讓刪除生效。如果是移動，到這時檔案已經在您的備份資料夾裡了。

只要有任何變動或出了差錯，它就會把檔案留在原處。在 Windows 不允許的少見情況下，完成畫面會說明檔案在哪裡、應該在哪裡。

**「移動」或「永久刪除」進行期間，它會讓電腦保持喚醒狀態。** 它會要求 Windows 不要讓電腦自動進入睡眠，並在執行結束時撤回這項要求。螢幕仍然可以關閉，闔上筆電螢幕或選擇「睡眠」仍會讓電腦進入睡眠。

**「移動」是您可以放回去的備份。** 開始之前，InstallerClean 會檢查備份資料夾：必須是完整路徑，不在 `C:\Windows\Installer` 或 Windows 系統資料夾之內，是它能寫入一個檔案再讀回來的地方，而且如果檔案要移到另一個磁碟機，還要有足夠的空間。在同一個磁碟機上，「移動」只是重新命名，所以要等您刪除備份之後，空間才會回來。移到另一個磁碟機時，它會逐一複製每個檔案，確認複製完整且已寫入磁碟，才移除原檔。如果備份資料夾裡已經有同名的檔案，它什麼也不會取代：兩邊都留在原處，並點出那個檔案，這樣它移動的每個檔案都能以自己的名稱放回去。如果之後的安裝、更新或修復真的需要其中某個檔案，您就把檔案放回 `C:\Windows\Installer`。

### 如果移動或刪除被中途打斷

**如果斷電，**不會遺失任何東西：每個檔案要嘛在原位，要嘛已被刪除，要嘛在您的備份資料夾裡。移動做到一半被打斷，可能讓一個檔案兩處都有。

**如果 InstallerClean 在某個檔案被標記的那一刻被關閉或被終止，**Windows 會把這個檔案的名稱從 `C:\Windows\Installer` 中移除，但檔案本身會完整地、以它自己的名稱保存在 `C:\Windows\Installer\InstallerClean-temp` 裡的一個資料夾中。請不要刪掉它：Windows Installer 可能仍然需要它。InstallerClean 會在下一次掃描時、列出任何東西之前把它移回，解除安裝時也會移回。如果放不回去，它會指出這個檔案以及它應該在哪裡，讓您自己把它移回去。

3.9.0 和 3.9.1 版曾建立一個排程工作來把這類檔案移回。這個版本不建立任何排程工作。等這些工作沒有東西需要移回時，它會把它們移除，解除安裝時則會全部移除。

## 下載

三種版本，任選其一：

- **Portable**（`InstallerClean-portable.exe`）：單一檔案。不用安裝，也沒有解除安裝程式：按兩下就能執行。把檔案留著下次再用，或用完就刪掉。
- **Setup**（`InstallerClean-3.9.2-setup.exe`）：一般的 Windows 安裝程式。會在「開始」功能表加入一個項目，並加入解除安裝程式。收在「程式集」裡，半年後也好找；如果您經常裝了又解除安裝軟體，要更常用它也方便。
- **CLI**（`installerclean-cli.exe`）：單獨的命令列版本，一個檔案。不用安裝，也沒有解除安裝程式。把它放到用戶端上，跑一次掃描或清理，再刪掉。它是為指令碼、排程工作和大量部署而做的，適合只想執行這些操作、又不想在用戶端裝桌面應用程式的情況。參數和結束代碼請見[命令列](#命令列)。

安裝版的檔名帶有版本號，下載下來的副本說得清自己是哪一版。命令列版則保留單純的 `installerclean-cli.exe` 檔名，這樣指向它的排程工作和指令碼在更新後依然能用。

從[發行頁面](../../releases/latest)下載，然後執行。它沒有簽章，所以 Windows 會顯示「發行者不明」警告；[常見問題](#unknown-publisher)說明了您會看到什麼，以及為什麼這麼做是安全的。

應用程式啟動時會自動掃描。檢查結果，然後按「**移動**」或「**永久刪除**」。

或者透過 [winget](https://learn.microsoft.com/windows/package-manager/winget/) 安裝：

```
winget install NoFaff.InstallerClean
```

或者透過 [Scoop](https://scoop.sh) 安裝：

```
scoop install installerclean
```

或者透過 [Chocolatey](https://community.chocolatey.org/packages/installerclean) 安裝：

```
choco install installerclean
```

### 檢查下載的檔案本身

InstallerClean 沒有簽章。在執行它之前，您可以檢查這些：

- 每個下載檔案的 SHA-256 都列在它的發行頁面上，您可以藉此確認手上的檔案就是發布的那個檔案。
- 原始碼就在 [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean)。掃描、查詢、移動、刪除、設定和待重新啟動這幾項服務都由一套自動化測試涵蓋，每次推送到 `main` 以及每個 pull request 都會在 Windows 上執行，本頁頂端的 CI 徽章會顯示結果。
- 發行版本的建置是確定性的：相同的原始碼、相同的 SDK 和相同的發行參數會產生相同的位元組，而且除非每一項建置輸入都和該標籤的原始碼一致，否則一個版本無法加上標籤。所以您可以簽出標籤、自己建置一次，再把雜湊值和公布的比對。每個版本的發行說明都附有您需要的資訊：建置時用的 SDK 版本，以及任何不是用預設值建置的下載檔案所用的發行參數。安裝程式是由 Inno Setup 而不是 SDK 編譯的，所以要重現它的雜湊值，還需要相同的 Inno Setup 版本，並透過 `scripts/compile-setup.ps1` 編譯；這個指令碼會為安裝程式封裝的每個檔案標上該次提交的日期和時間。
- 在 GitHub、MajorGeeks 和 Softpedia 上累計 <!-- downloads-start -->176,000+<!-- downloads-end --> 次下載。
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) 會在虛擬機器中測試每一個送審的版本，只有通過他們的審查才會收錄。<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks 認證 100% 乾淨" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) 審查過它，並認證它不含間諜軟體、廣告軟體和病毒。<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia 100% 免費獎，認證不含間諜軟體、廣告軟體和病毒" width="190"></a>

## 常見問題

<a id="admin"></a>

**為什麼它需要系統管理員權限？** 有兩個原因。任何人都能讀取 `C:\Windows\Installer`，但只有系統管理員能更動它：在那裡移動或刪除檔案，以及在其中建立 InstallerClean 的暫存資料夾，都需要系統管理員權限。另外，系統管理員可以向 Windows 詢問這台電腦上任何帳戶所安裝的程式，非系統管理員則不行：不以系統管理員身分執行的話，在那項判定檔案是否仍然需要的檢查裡，Windows 會把一個其實已安裝的程式說成沒有安裝。

<a id="unknown-publisher"></a>

**為什麼 Windows 說「發行者不明」？** InstallerClean 沒有程式碼簽章，而 Windows 會替從網路下載的檔案加上標記，所以第一次執行時，SmartScreen 通常會顯示「Windows 已保護您的電腦」，發行者則列為不明。付費的簽章憑證每年都要花錢，我寧可讓應用程式保持免費，也不想花這筆錢，所以我向免費替開源軟體簽章的 SignPath Foundation 提出申請，InstallerClean 也已獲准（請見[程式碼簽署原則](#程式碼簽署原則)）。憑證還沒有核發，所以目前請按「**其他資訊**」，再按「**仍要執行**」。這麼做是安全的：原始碼是公開的，如何確認您手上的檔案就是發布的那一個，請見[檢查下載的檔案本身](#檢查下載的檔案本身)。

**能在 Windows 7 或 8 上使用嗎？** 不能。它需要 Windows 10 版本 1607 或更新版本，或是 Windows 11。安裝程式在更舊的系統上會拒絕安裝，可攜版和命令列版則會說明這一點，然後停止執行。

## 命令列

`installerclean-cli.exe` 是命令列版本：一樣的掃描、移動和刪除，只是沒有視窗。它會等到執行完畢才返回，所以指令碼或排程工作可以等它完成。

### 參數

| 參數 | 作用 | 也接受 |
|---|---|---|
| `/s` | 只掃描。列出它會清除哪些檔案，附上每個檔案的名稱、大小和原因。不移除任何東西。 | |
| `/d` | 先掃描，再檢查一遍，然後永久刪除不需要的檔案。 | |
| `/m` | 先掃描，再檢查一遍，然後把它們移到圖形介面中儲存的那個資料夾。 | |
| `/m 路徑` | 先掃描，再檢查一遍，然後把它們移到 `路徑`，這必須是完整路徑，且不在 `C:\Windows\Installer` 和 Windows 系統資料夾之內。路徑裡有空格的話請加上引號。 | |
| `--help` | 印出用法說明，並以 `0` 結束。 | `/?`、`-h` |
| `--version` | 印出版本，並以 `0` 結束。 | `-v` |
| `--notices` | 印出 InstallerClean 內含之第三方作品的聲明與授權條款，並以 `0` 結束。 | |

參數不區分大小寫，所以 `/S` 和 `/D` 跟 `/s` 和 `/d` 一樣可用。每次執行只能用這些參數中的一個：它們不能合併使用，而且 `/s` 和 `/d` 後面不接路徑。`/noupdate` 可以加在其中任何一個前面或後面（見[寫進指令碼之前](#寫進指令碼之前)）。

每一次要掃描的執行（`/s` 也不例外），都會先把「移動」或「永久刪除」中途被打斷而留在 InstallerClean 暫存資料夾裡的安裝程式檔案放回去（Windows 允許的話），並且說明這件事。`/d` 和 `/m` 隨後會像視窗那樣，在動手之前把每個檔案再檢查一遍（見[運作原理](#運作原理)）。

不帶參數執行時，它會印出用法說明並以 `1` 結束，這樣弄丟了參數的排程工作會明明白白地失敗，而不是悄悄地什麼也不做。遇到不認得的參數，它會先印出一行錯誤，再印出用法說明，同樣以 `1` 結束。含有空格卻沒加引號的移動路徑也會同樣被拒絕，而不是被悄悄截斷，訊息也會告訴您要加上引號。

### 結束代碼

以下是工具本身在 `--help` 中載明的代碼：

| 代碼 | 意義 |
|---|---|
| `0` | 成功。這次執行完成了要求的事，而且沒有任何失敗。 |
| `1` | 沒有處理任何項目。這次執行失敗，或被拒絕。 |
| `2` | 部分完成。有些處理了，有些沒有，包括中途按了 Ctrl+C，或是在處理了一些檔案之後 Windows Installer 持續忙了 30 分鐘。 |
| `75` | 暫時性。有會自己消失的狀況，在處理任何項目之前擋住了這次執行：視窗或另一次 InstallerClean 執行持有鎖定、Windows Installer 持續忙了 30 分鐘、它的記錄在每次檢查時都在變，或是對資料夾的某項變更正在等待重新啟動。印出的訊息會說明是哪一種。 |
| `130` | 在處理任何項目之前就按 Ctrl+C 取消了。 |

`1` 既包括失敗，也包括拒絕，而拒絕並不代表出了問題：目的地只是滿了，或者應用程式在動手之前讀不到某個登錄值，都會落在這裡。`0` 的意思是沒有任何失敗，而不是什麼都沒剩：`--help`、`--version` 和只掃描的執行都以 `0` 結束，不管這次掃描找到了六十八個檔案還是一個也沒有；而動手前的檢查不再確認的檔案會被留下並回報，不算作失敗。

### 事件記錄檔

每次掃描、刪除或移動都會在應用程式記錄檔中寫入一筆結果項目，還可能在旁邊加上一筆或多筆通知。事件識別碼是一份穩定的、給機器讀的約定，所以 RMM 可以只靠號碼篩選，不必剖析任何文字：

| 識別碼 | 意義 |
|---|---|
| `1000` | 成功 |
| `1002` | 部分完成 |
| `2000` | 已略過，暫時性 |
| `4000` | 嚴重失敗 |
| `3000` | 通知：掃描無法交代每一個已安裝的產品 |
| `3001` | 通知：Windows 預期應該存在的檔案不在資料夾中 |
| `3002` | 通知：InstallerClean 無法確定的檔案已原樣保留 |
| `3003` | 通知：InstallerClean 無法確定的已被取代檔案已原樣保留 |
| `3004` | 通知：掃描，或移動、刪除之前或期間所做的某次檢查，不再等待某個磁碟機或共用資料夾，並把仍需對照它檢查的檔案原樣保留 |
| `3005` | 通知：命令列工具發現了較新的版本，並正在用它執行這個命令 |
| `3006` | 通知：命令列工具無法把自己更新到較新的版本，以及原因 |
| `3007` | 通知：較新版本的 InstallerClean 未能安裝並取代正在更新的那份副本 |
| `3008` | 通知：先前某次移動或刪除留在 InstallerClean 暫存資料夾裡的檔案，已被放回 Installer 資料夾 |
| `3009` | 通知：先前某次移動或刪除留在 InstallerClean 暫存資料夾裡的檔案，暫時還無法放回 |
| `3010` | 通知：InstallerClean 沒有儲存它的設定、報告或當機記錄，因為它所在的資料夾，或容納它的 NoFaff 資料夾，是一個連接點或符號連結 |

`3000` 這一段是通知而不是結果，不算作一次執行的結果，只有一個例外：更新失敗之後被取消的執行，會把它的 `3006` 當作唯一的一筆項目寫下。應用程式的視窗也會寫 `3008` 和 `3009`；視窗也能像命令列一樣寫 `3010`；由其中任何一個啟動的更新所帶來的較新版本，會寫 `3007`。執行沒有出錯時，項目類型是「資訊」，出了錯則是「警告」，`4000` 也不例外：不會有任何項目以「錯誤」層級寫入。**事件記錄檔一律是英文**，不管電腦的顯示語言是什麼，這樣用已知的字句搜尋才有穩定的目標。經過翻譯的是主控台：它跟隨電腦本身的語言，大小和日期也採用所在地區的寫法。

### 使用範例

把稽核結果寫入檔案，不移除任何東西：

```
installerclean-cli /s > audit.txt
```

每月移動到 `D:\InstallerBackup`，CLI 放在 `C:\Tools`：

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

工作會一直等到這次執行結束，並把結束代碼記錄為它的「上次執行結果」，所以 RMM 可以根據上面那些代碼來判斷。

在 PowerShell 中：

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { '完成，沒有失敗' }
    2       { '部分完成，請檢查輸出' }
    75      { '被擋住了，請稍後再試' }
    default { "失敗（$LASTEXITCODE）" }
}
```

### 寫進指令碼之前

- **交給新安裝的舊更新。** 如果您的電腦是透過 WSUS 或共用安裝點取得更新，請先讀[這則說明](#sysadmins)。
- **它需要提高權限。** 全部都需要，`/s` 也不例外。從沒有提高權限的命令提示字元執行，Windows 會拒絕啟動它，並把 `740` 交給您的 shell。
- **圖形介面中儲存的資料夾是依使用者儲存的。** 以 SYSTEM 或服務帳戶身分執行的工作看不到它，所以這類執行必須傳入 `/m 路徑`。
- **SYSTEM 是以電腦帳戶的身分存取網路的**，所以 `\\伺服器\共用資料夾` 這樣的目的地，需要把權限給那個帳戶。
- **它會自己更新。** 掃描之前，它會到 GitHub 檢查有沒有新版本，有的話就下載下來，並用新版本執行這個命令。如果沒有人在主控台前可以詢問（排程工作，或輸出被重新導向），它會不詢問就更新。加上 `/noupdate` 可以保留您現有的版本，或者在「關於」中，為這個工作所用的帳戶關閉自動檢查更新。
- **`/d` 和 `/m` 會等 Windows Installer。** 如果它很忙（有安裝正在執行或尚未完成，或是安裝之後它的服務還在執行），它們就會等，在第一個檔案之前等，執行期間每次它又變忙時也等。如果它連續忙了 30 分鐘沒有間斷，這次執行就會停止：還沒嘗試任何檔案時是 `75`，有檔案失敗而且沒有任何檔案處理完時是 `1`，已經處理了一些檔案時是 `2`。對資料夾的某項變更正在等待重新啟動時不會等：這次執行會直接以 `75` 結束。請給排程工作或 RMM 工作一個遠超過 30 分鐘的時間上限。
- **`/s` 和桌面應用程式可以同時執行。** 它不取用全電腦範圍的鎖定，所以應用程式開著的時候也能掃描。如果另一次 InstallerClean 執行此刻正在放回檔案，`/s` 會等它最多一分鐘，然後不管怎樣都照常掃描。`/d` 和 `/m` 會取用鎖定，如果應用程式的視窗開著，或另一次 InstallerClean 執行或解除安裝程式持有鎖定，就會直接以 `75` 結束。
- **所有輸出都送到 stdout**，錯誤也一樣，只要它已經開始執行。請根據結束代碼判斷，而不是去剖析文字。在它無法執行的電腦上（比版本 1607 更舊的 Windows 10，或沒有 .NET Framework 4.8）的拒絕訊息，以及針對放在它旁邊的設定檔的那一則，會送到 stderr，並以 `1` 結束。
- **移動會拒絕，而不是重新命名。** 如果目的地已經有同名的檔案，那個檔案就留在快取中，並在輸出中點名，這一批的其他檔案照樣移動。如果每個檔案都撞名，這次執行就什麼也沒處理，以 `1` 結束。
- **沒有任何東西會清空備份資料夾。** `/m` 只會往裡面加。那個資料夾需要您自己清理。
- **`taskkill /pid` 不是正常的取消方式。** 單一執行個體的鎖定會由下一次執行收回。如果一次執行在檔案被標記時被終止，那個檔案會留在 InstallerClean 的暫存資料夾裡，直到下一次掃描把它移回。
- **第一次執行會登錄一個事件記錄檔來源**，位置在 `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`。請把它留著：事件檢視器是透過來源來讀取項目的描述，刪掉它會讓這個工具已經寫下的每一筆項目都變成來源不明的錯誤。

### 為什麼是 `installerclean-cli` 而不是 `installerclean.exe`

`InstallerClean.exe` 是那個視窗，它不理會命令列引數。`installerclean-cli.exe` 是一個真正的主控台處理程序，所以它會占住命令提示字元直到執行完畢，重新導向和管線也跟其他程式一樣。安裝程式會把兩個都裝上。可攜版下載只有圖形介面；如果您想要不帶視窗的命令列，請從[發行頁面](../../releases/latest)單獨下載 `installerclean-cli.exe`。

<a id="sysadmins"></a>
### 如果您透過 WSUS 或共用安裝點管理電腦

*如果您的電腦只從 Windows Update 或各程式自己的更新程式取得更新，這就與您無關：它們給程式的是最新的更新，而最新的更新是行得通的。*

**可能發生什麼。** InstallerClean 掃描時會檢查這台電腦上的程式。如果在那之後安裝或重新安裝了某個程式，而它隨後被套上一個已被較新更新取代的舊更新，就可能安裝失敗，因為 Windows 為那個舊更新保留的副本已經沒有了。只有列為「已被取代」的檔案會牽涉其中。這只在專門為此做出來的測試程式上重現過，也沒有人回報過。

**您是否屬於這種情況。** 如果您電腦上的新安裝，是從一個仍保有較舊、已被取代之更新的地方取得更新，就屬於這種情況：

- 帶有 Updates 資料夾的共用安裝點（Office 2007、2010、2013 和 2016 可以這樣設定）；
- WSUS 或 Configuration Manager，且已被取代的更新仍處於核准狀態；
- 安裝一份固定的 `.msp` 更新清單的指令碼或套件；
- 對清理之後才安裝的程式，手動套用舊的更新檔案。

**該怎麼做。** 擇一：

- 先把舊的、已被取代的更新從安裝資料夾、WSUS 核准項目或更新清單中拿掉，只留下目前的，然後再執行 InstallerClean。WSUS 可以讓您拒絕已被取代的更新，Configuration Manager 會在設定的時間之後讓它們到期，而對 Office 2013 和 2016，Microsoft 列有最新的更新；
- 或者使用「移動」，並保留備份：如果之後有安裝失敗，就把檔案放回 `C:\Windows\Installer`，再執行一次安裝；
- 或者在那些電腦上不要使用 InstallerClean。

## 協助工具

InstallerClean 的設計目標，是完全可以只用鍵盤和螢幕閱讀程式來操作。

- **全程都能用鍵盤操作。** 應用程式做的每一件事都能用鍵盤到達，詳細資料視窗裡的各欄也能用鍵盤排序，所以這裡沒有任何地方非用滑鼠不可。標題列按鈕的行為和 Windows 本身的一樣，可以用 Alt+Space 或 Alt+F4 操作。鍵盤焦點不管落在哪裡都看得見。
- **朗讀程式與語音存取。** 每個控制項都有標籤，按鈕上看得到的字，就是用語音啟動它時要說的字。移動或刪除完成時，結果會朗讀出來。
- **為閱讀而設計。** 整個深色主題的文字都符合 WCAG AA 對比標準。

如果這裡有任何地方妨礙到您，請[提出 issue](../../issues)。我把協助工具的問題當作 bug 來處理。

## 程式碼簽署原則

InstallerClean 已獲 [SignPath Foundation](https://signpath.org) 接受，可以免費取得程式碼簽章。這是一項替開源軟體簽章的計畫，簽章之後，軟體到您電腦上時就不會再顯示發行者不明。憑證本身還沒有核發，所以這裡的下載目前都沒有簽章，Windows 會對它們發出警告。

憑證核發之後，每個發行版本都會附上 SignPath 要求的那行字：free code signing provided by SignPath.io, certificate by SignPath Foundation。憑證屬於基金會而不是我，因為憑證必須核發給一個法律實體，而一個人的專案不是。這並不表示 InstallerClean 是他們的，也不表示除了簽章之外他們還參與了什麼。

**角色。** InstallerClean 只有一位維護者。提交者與審查者，也就是誰能把程式碼放進專案：我。核准者，也就是誰能授權替一個發行版本簽章：我。

## 隱私權

您第一次在一台電腦上執行 InstallerClean 時，結果畫面上會有一個「傳送匿名報告」方塊，關閉這個畫面時報告就會送出，除非您取消勾選。極少數情況下，之後的某次執行會再提供一份後續報告，好讓我看到第一次執行不得不原樣保留的檔案，第二次能不能清理掉。報告的內容是：掃描找到了什麼、原樣保留了什麼以及原因、您是移動還是刪除、這次釋放了多少、花了多久、有什麼失敗了，再加上應用程式的版本、您閱讀它時用的語言、Windows 設定的語言、您的 Windows 版本，以及為這份報告隨機產生的一個代碼，這樣同一份報告即使傳送了不只一次，也只會被計算一次。沒有檔名，沒有資料夾名稱，沒有帳戶名稱，沒有任何能辨識您電腦的東西，也沒有任何能把兩份報告連在一起的東西。方塊旁邊的小「i」會列出報告包含哪些內容，「查看傳送的確切內容」則會把報告本身顯示給您看。本頁頂端的圖表就是根據這些報告畫出來的，所以任何人都能看到大家實際拿回了多少空間。這些報告也讓我知道，這個應用程式在我自己以外的電腦上是否正常運作，以及它原樣保留了些什麼。

沒有廣告。其他的連線只有應用程式啟動時的版本檢查（向 GitHub 發出一個要求，可以在「關於」視窗中關掉），以及連到 GitHub 和贊助頁面的按鈕，贊助全憑您的心意。完整的[隱私權政策](PRIVACY.md)（英文）。

## 它不做什麼

- WinSxS（`C:\Windows\WinSxS`）是另一個資料夾，規則也不同。要清理那個，請在提高權限的命令提示字元中執行 `Dism /Online /Cleanup-Image /StartComponentCleanup`。
- 沒有背景服務，沒有自動清理。應用程式只在您啟動它時執行。
- 它不會更動您已安裝的程式或 Windows Installer 資料庫，只會讀取它們。它會在登錄中寫入兩樣東西：一次性的事件來源登錄，讓它的項目能出現在 Windows 事件記錄檔中，由命令列工具和應用程式兩者中最先寫入項目的那個來完成；以及一個記錄這台電腦已完成第一次執行的值，這樣第一份匿名報告只會提供一次。
- 它自己主動發起的連線有兩種：執行時快速檢查 GitHub 的發行頁面有沒有新版本（您可以在「關於」中關掉），以及一份關於一台電腦第一次執行情況的匿名報告，極少數情況下還有一份後續報告（關於這次執行的一些數字，沒有任何指出您或您檔案的內容），除非您取消勾選它的方塊。其他的都只在您要求時才發生：連到 GitHub 文件和贊助頁面的連結，您按了才會在瀏覽器中開啟。
- 沒有工具列，沒有附帶軟體，沒有廣告軟體。

## 其他工具

如果您以前搜尋過這個資料夾，最可能找到的工具就是 [PatchCleaner](https://www.homedev.com.au/free/patchcleaner)。是它先做了這件事，在 InstallerClean 出現之前已經做了十年，到現在依然好用，而且沒有它就不會有 InstallerClean。

我做 InstallerClean，是因為 PatchCleaner 不開源、自 2016 年 3 月以來就沒有更新過，而且預設排除 Adobe 的檔案。那條排除規則有它充分的理由，HomeDev 當時在發行說明裡也講得很清楚：

> *「舊版有一個已知問題：PatchCleaner 會誤把 Adobe Acrobat Reader 的修補程式判定為不再需要。Adobe 在自動更新上有自己一套專屬的做法，如果 PatchCleaner 把安裝程式目錄裡那些『孤立』的修補程式刪掉，Adobe Reader 的自動更新就再也無法順利安裝了。」*
>
> [PatchCleaner 發行說明，版本 1.4.0.0](https://www.homedev.com.au/free/patchcleaner)（譯自英文原文）

隨之加入的那個篩選器，會在檔案的中繼資料和簽章裡找「Acrobat」這個字。在 Acrobat 是最大元兇的電腦上，那可能就是大部分的空間：

> *「我下載了 PatchCleaner 來刪除那些孤立的 .msp 檔案，但看起來這樣只能釋放 250 MB 的空間。有 29 GB 的檔案被『篩選器排除』了，所以 PatchCleaner 好像幫不上忙。」*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/)（譯自英文原帖）

這兩個工具在這裡的差別，在於各自向 Windows 問了什麼，而不是對 Adobe 有不同的看法。Windows Installer 為某個產品列出的*已套用*修補程式清單，並不包含那些已被較新修補程式取代的，所以讀這份清單的工具，遇到一個已被取代的修補程式的檔案時，看到的就是一個沒人認領的檔案，和其他檔案沒有兩樣。是那個排除篩選器依名稱把 Adobe 的那些挑了出來。InstallerClean 改為向 Windows 詢問修補程式的狀態，所以一個已被取代的修補程式送到它手上時就已經標明是被取代的，而怎麼處理它，取決於 Windows 對它的記錄，而不是它的名稱怎麼寫。兩者的比較如下：

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| 最近更新 | 2026（持續維護中） | 2016 年 3 月 3 日 |
| 原始碼 | 開源（Apache 2.0） | 不開源 |
| 執行階段 | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | `msi.dll` 中的 Windows Installer API（同一處理程序內） | Windows Installer COM（另一處理程序，透過 VBScript） |
| 已被取代的修補程式 | 從 Windows Installer 的修補程式記錄中辨識出來 | 和沒人認領的檔案不加區分 |
| Adobe 檔案 | 偵測出已被取代的修補程式並加上標示 | 依名稱篩選排除，預設開啟 |

> **關於 `Win32_Product` 的說明：** 列出已安裝產品有一種常見卻有缺陷的做法，就是使用 `Win32_Product`（WMI），它會在列舉過程中[對每一個產品觸發 MSI 修復作業](https://gregramsey.net/2012/02/20/win32_product-is-evil/)。InstallerClean 和 PatchCleaner 都避開了它。InstallerClean 呼叫 `msi.dll` 中的 Windows Installer API；PatchCleaner 則執行一個使用 Windows Installer COM 物件的輔助指令碼。那個指令碼叫做 `WMIProducts.vbs`，這個名稱讓它看起來像是另一回事，但這個檔案其實是 Microsoft 自己的範例指令碼改了一處，它問的是 Windows Installer 而不是 WMI。它唯一會誤導人的，就是這個名稱。

<a id="recovery"></a>
## 如果 `C:\Windows\Installer` 裡少了檔案

Windows 只有在更新、修復或解除安裝某個程式時，才需要那個資料夾裡屬於它的檔案。如果檔案不見了，接下來會怎樣取決於它的類型：

- **安裝程式**（`.msi`）：如果仍能找到，Windows 會改用該程式的原始安裝程式。如果找不到，這個步驟就會失敗，程式保持原樣。
- **更新**（`.msp`）：修復，或移除較新的更新，可能會悄悄撤銷這次更新，程式也就失去其中的修正。

InstallerClean 只會把不需要的檔案列為可安全刪除；不過它確實知道哪些檔案不見了，所以只要找到，就會用一個警告三角形標示出來，並附上一個指向這裡的連結。要把缺少的 `.msi` 檔案放回去：

1. 查出您已安裝的那個程式的版本號碼（設定 > 應用程式 > 已安裝的應用程式）。
2. 從程式的開發者下載**那個版本**的安裝程式。較新的版本不行，先解除安裝也不行：兩者都得先移除已經裝好的那一份才能繼續，而移除正是需要那個遺失檔案的步驟。
3. 如果安裝程式的檔名以 `.msi` 結尾，請開啟「開始」功能表，輸入 `cmd`，在「命令提示字元」上按一下滑鼠右鍵，選擇「以系統管理員身分執行」。然後輸入下面這行指令，路徑換成您下載的檔案的路徑：

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   用平常的方式開啟安裝程式不行：Windows 會改問原始檔案在哪裡。
4. 如果檔名以 `.exe` 結尾，請執行它，若有提供「修復」就選擇「修復」。
5. 在 InstallerClean 中重新掃描。檔案回到原位後，警告就會消失。

這應該會把檔案補回來，而且不會動到您的設定，但 Microsoft 並不保證。以下是它自己更完整的說法：

<details>
<summary>Microsoft 更完整的說法</summary>

*以下 Microsoft 引文均為英文原文。*

完整指引：[Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache)，KB 2667628。

*問題不一定會馬上出現：*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*這些檔案每台電腦都不一樣，所以沒辦法從別的電腦複製一個過來：*
> "Missing files cannot be copied between computers because the files are unique."

*如果您有一份在檔案遺失之前做好的備份，Microsoft 依下列順序列出了四條路：*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*而這四條都卡在同一件事上。這說的是系統備份，而不是您自己把檔案移過去的那個資料夾：那裡的檔案可以直接複製回去，複製進該資料夾時，確認 Windows 跳出的系統管理員提示就行了。*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*建議的復原方法，以及它直截了當的限制：*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

如果哪天有檔案是因為 InstallerClean 而不見的，我想知道。請[提出 issue](../../issues)，我會把它修好。

## 系統需求

- Windows 10（版本 1607 / 組建 14393 或更新版本）或 Windows 11
- .NET Framework 4.8：Windows 10 從版本 1903 起就內建，Windows 11 一直都有。在更早、沒有它的 Windows 10 上，安裝程式和應用程式都會說明這一點，並附上 Microsoft 下載頁面的連結。
- 64 位元 Windows。安裝程式不會安裝到 32 位元系統上，並且會明確告訴您。
- 系統管理員權限，安裝程式和應用程式都需要（只有系統管理員能更動 `C:\Windows\Installer`）

安裝版、可攜版和 CLI 各版本的說明請見[下載](#下載)。

## 從原始碼建置

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

執行測試：

```
dotnet test src/InstallerClean.Tests/
```

## 參與貢獻

發現了 bug，或有什麼建議嗎？請[提出 issue](../../issues)，或發起[討論](../../discussions)。歡迎提交 pull request。提交之前請先執行 `dotnet test`。

應用程式、安裝程式、命令列和這份 README 提供 17 種語言，另外還有一份阿拉伯文 README。在應用程式、安裝程式和命令列中，日文和荷蘭文是由 coolvitto 和 RijckAlex 完整貢獻的，義大利文則是我自己的機器翻譯，經 bovirus 修正並認可，三位都是母語人士；其餘都是我自己的機器翻譯。每一份 README，不管哪種語言，都出自我自己之手。我在這上面下了很多功夫，但它們不會完美，而我決定照現在的樣子發布，而不是一直壓著，等到每一種語言都有母語人士檢查過為止。如果您懂英文和其中一種語言，發現任何可以改進的地方，我很樂意聽到，可以透過 [issue](../../issues/new?template=translation_review.md)、pull request 或[討論](../../discussions)告訴我。

## 支持本專案

如果 InstallerClean 替您騰出了一些空間，而您也願意的話，我會非常感謝您的[一點小額贊助](https://nofaff.netlify.app/support)。應用程式裡有一個 ❤️ 按鈕，連到同一個地方。金額不拘，我都會心懷感激。非常感謝到目前為止贊助過的每一位。這花了非常多的心力，我很高興這一切是值得的。

## Star 歷史

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="InstallerClean 在 GitHub 上的 Star 數隨時間變化的折線圖" src="docs/star-history-light.svg" width="800" />
</picture>

## 授權條款

[Apache 2.0](LICENSE)

InstallerClean 包含來自其他專案的字型、圖示和程式碼，各自適用自己的授權條款，全部列在 [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES) 中。每個下載都附有該檔案的內容：應用程式在「關於」視窗裡顯示它，`installerclean-cli --notices` 會把它印出來。

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). 好好欣賞吧！
