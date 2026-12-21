<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <strong>日本語</strong> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong><code>C:\Windows\Installer</code>、つまり気づかないうちにディスク容量を食いつぶしていく Windows の隠しフォルダーを、安全にクリーンアップするためのオープンソースツールです。</strong></p>

<p align="center"><em>思い出した頃に使う。少し容量が空くかも。すっきりして、また日常へ。</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="ライセンス: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub リリース"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-173k-brightgreen" alt="総ダウンロード数"></a>
</p>

- **何をするか：** `C:\Windows\Installer` は隠しフォルダーで、`.msi` パッケージからインストールしたプログラムのインストーラーや更新が Windows によって保管されています。Adobe Acrobat Reader や LibreOffice のほか、ほかのソフトウェアが一緒に持ち込む Visual C++ ランタイムなどが該当します。時間がたつと、PC がもう必要としないファイルが溜まっていきます。Windows に付属するディスク クリーンアップとストレージ センサーはこのフォルダーに手をつけませんし、CCleaner や BleachBit などのサードパーティ製クリーナーも同じです。InstallerClean はその一つの仕事だけを行います。そうしたファイルを見つけ、削除するか、バックアップへ移動します。

- **数分試す価値があります：** とくに、[WinDirStat](https://github.com/windirstat/windirstat)、WizTree、TreeSize などのディスク容量ツールで `C:\Windows\Installer` が大きいとわかった方や、C ドライブの空き容量を増やしたい方は、ぜひ実行してみてください。開くと自動でスキャンが始まり、たいていは数秒で終わって、どれだけ解放できるかが表示されます。ファイルの削除は、クリック 1 回と確認の 1 回だけです。試してみてください。ほとんどの PC には解放できる容量があり、ファイルが何なのかを知っている必要はありません。

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-1-light.svg"><img src="docs/quotes/ja-1-light.svg" width="400" alt="Legally_Alienated, YouTube（英語原文からの翻訳）：すごい、ディスク容量が200GB近く空いた。10年近く使っているマシンの容量がどこに消えているのか何時間も調べていたけど、やっと原因がわかって直せる。本当にありがとう"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-2-light.svg"><img src="docs/quotes/ja-2-light.svg" width="400" alt="心優しい寄付者（英語原文からの翻訳）：インストールも使い方も簡単で、説明もわかりやすい。お見事！"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-3-light.svg"><img src="docs/quotes/ja-3-light.svg" width="400" alt="心優しい寄付者（英語原文からの翻訳）：1分で12GB節約できた。最高。"></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-4-light.svg"><img src="docs/quotes/ja-4-light.svg" width="400" alt="BSRider, r/sysadmin（英語原文からの翻訳）：InstallerClean [...] をおすすめする。CLI だけの版（GUI が欲しければポータブル版）があって、タスク スケジューラで簡単にスクリプト化できるから [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-5-light.svg"><img src="docs/quotes/ja-5-light.svg" width="400" alt="leehelck4606, YouTube（英語原文からの翻訳）：これで4GB取り戻せた。大した量じゃないけど、少しでも助かる。"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ja-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ja-6-light.svg"><img src="docs/quotes/ja-6-light.svg" width="400" alt="心優しい寄付者（英語原文からの翻訳）：アプリをありがとう！これでノートパソコンを使い続けられる！"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-ja-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-ja-light.svg" />
    <img alt="容量を解放したレポートの件数と、解放できた容量を示す棒グラフ" src="docs/reports-ja-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **どれくらい空くか：** 上のグラフは、アプリから送られた任意のレポートの結果です（みなさん、ありがとうございます）。レポートのうち容量を解放できたのは <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> で、解放できた容量の中央値は <!-- reports-median-start -->1.4 GB<!-- reports-median-end --> です。おそらく存在すら知らなかったファイルが、ただ場所を取っているのです。*すべて*のマシンのうち <!-- reports-over5gb-start -->19.1%<!-- reports-over5gb-end --> が 5 GB 以上を取り戻し、数百 GB を解放した人もいます。MSI ベースのソフトを入れるほど、不要なファイルは増えます。
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>クリックして表示</kbd> レポートが全 173,638 回のダウンロードを正確に映していたら、グラフはどう見えるか</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-ja-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-ja-scaled-light.svg" />
      <img alt="レポートから拡大して、容量を解放できたはずのダウンロードの件数と、解放できたはずの容量を示す棒グラフ" src="docs/reports-ja-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**安全ですか：** はい。ファイルを一覧に載せるのは、Windows Installer の登録情報を二通りで読んで、この PC にインストールされているものがそのファイルを必要としないとわかったときだけで、移動や削除の直前にも、ファイルごとにもう一度確認します。確実と言えないものは、そのままにします。詳しくは[仕組み](#仕組み)をご覧ください。InstallerClean は 15 万回以上ダウンロードされており、最初の実行がどうだったかを伝える任意の詳細レポートは 6,000 台を超える PC から届いています。これまでに寄せられた [Issue](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) のうち、何かが壊れたというものは一つもありません。ファイルの判定を誤ったことはありますが、それは慎重すぎる側への誤りで、すでに修正済みです。WSUS や共有のインストール ポイントで PC を管理している方は、[先にこちらをお読みください](#sysadmins)。
- **あなたの情報は何も：** オープンソース（Apache 2.0）です。アカウントも、広告も、追跡もなく、バックグラウンドで動くものもありません。実行したときに GitHub で新しいバージョンがないか確認し（これはオフにできます）、ある PC で初めて実行したときには、その実行がどうだったかを伝える匿名レポートを 1 件（まれに、追加のフォローアップ レポートを 1 件）送ります。ただし、結果画面でチェックを外せば送られません。
- **入手方法：** [最新リリースをダウンロード](../../releases/latest)してください。実行し、[Windows が出す警告](#unknown-publisher)と[管理者権限の確認](#admin)をクリックして進みます。見つかったものを移動するか削除します。これで完了です。

[![Ko-fi で支援する](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## 目次

- [誰も教えてくれないフォルダー](#誰も教えてくれないフォルダー)
- [助けを求めて](#助けを求めて)
- [InstallerClean がすること](#installerclean-がすること)
- [スクリーンショット](#スクリーンショット)
- [仕組み](#仕組み)
- [ダウンロード](#ダウンロード)
  - [ダウンロードしたファイルを自分で確かめる](#ダウンロードしたファイルを自分で確かめる)
- [よくある質問](#よくある質問)
- [コマンドライン](#コマンドライン)
  - [WSUS や共有のインストール ポイントで PC を管理している場合](#sysadmins)
- [アクセシビリティ](#アクセシビリティ)
- [コード署名のポリシー](#コード署名のポリシー)
- [プライバシー](#プライバシー)
- [このアプリがしないこと](#このアプリがしないこと)
- [ほかの選択肢](#ほかの選択肢)
- [万一 C:\Windows\Installer のファイルが失われてしまったら](#recovery)
- [動作要件](#動作要件)
- [ソースからのビルド](#ソースからのビルド)
- [貢献](#貢献)
- [プロジェクトを応援する](#プロジェクトを応援する)
- [スター履歴](#スター履歴)
- [ライセンス](#ライセンス)

---

## 誰も教えてくれないフォルダー

どの Windows PC にも `C:\Windows\Installer` という隠しフォルダーがあります。Windows Installer の仕組みを使うソフトウェアをインストールしたり、Microsoft Office、Adobe Acrobat、Visual Studio などの `.msi` ベースのアプリケーションにパッチを適用したりするたびに、そのインストーラーや `.msp` パッチファイルのコピーがこのフォルダーに入り、そのまま残り続けます。

新しいパッチが古いパッチを置き換えても、両方とも残ります。ずっと前にアンインストールしたソフトウェアのインストーラーも残ります。DISM はまったく別のフォルダー用のツールです。時間とともに、フォルダーは膨らんでいきます。1 GB、5 GB、20 GB、50 GB と。MSI を多用するソフトウェアが入ったマシン（Acrobat が代表的な原因です）では、[100 GB を超える](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/)こともあります。

これらは、ひとりでに溜まり直すような一時ファイルではありません。正真正銘のお荷物です。もうなくなったソフトの古いインストーラーや、すでに何度も置き換えられたパッチです。一度消してしまえば、戻ってくることはありません。

InstallerClean は不要なファイルを見つけ出し、安全に取り除きます。

## 助けを求めて

このフォルダーについて一度でも調べたことがあるなら、お決まりの流れをご存じでしょう。`C:\Windows\Installer` に 180 GB を抱えた誰かが、掃除の仕方を尋ねる。[ディスク クリーンアップを使うよう言われる](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb)。試してみる。600 MB は片づきますが、そのフォルダーからは何も減りません（ディスク クリーンアップは `C:\Windows\Installer` に手を触れないからです）。そしてスレッドはそのまま途絶えます。

> *「見つかるスレッドはどれも、問題を解決しない同じ対処法ばかりを勧めてきて、そのまま書き込みが途絶えてしまうんです。」*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/)（英語原文からの翻訳）

あるいは、まったく触るなと言われることもあります。あるスレッドでは、60 GB の Installer フォルダーを抱えた人が[「いじるな」](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/)と言われました。では代わりにどうすればいいのかと尋ねると、返ってきた答えは*「さっき言っただろう」*でした。

世間で言われる定番のアドバイスは、二つの違うものを混同しています。ファイルを手当たり次第に削除すると、それらのファイルが属していたプログラムを更新することもアンインストールすることもできなくなります。マシンにあるどのプログラムからも名指しされていないファイル、または Windows が置き換え済みと記録しているファイルだけを取り除くのであれば、そうはなりません。InstallerClean が行うのは後者です。

## InstallerClean がすること

1. `C:\Windows\Installer` 内の `.msi` と `.msp` ファイルを**スキャン**します。
2. 何がまだ必要かを Windows Installer に**問い合わせ**、同じ登録情報をレジストリからも読み取ります。
3. プログラムがまだ必要としているファイルと、二つの読み取りのあいだで決着がつかないものを、すべて**そのままに**します。
4. どれだけ解放できるか、どれだけをそのままにしたかを**表示**します。すべてのファイルを一覧する詳細ウィンドウも、必要に応じて開けます。
5. 不要なファイルを**取り除き**ます。選んだバックアップフォルダーへ移動するか、完全に削除します。

## スクリーンショット

<p>
  <img src="docs/screenshots/ja/01-initial-scan.webp" alt="スキャンの完了時に InstallerClean のロゴが表示されたスプラッシュ画面" width="900"><br>
  <em>最初のスキャン。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/02-main-window.webp" alt="「クリーンアップ対象の不要ファイルが 109 個」（5.56 GB）と「34 個のファイルをそのままにしました」（785.8 MB）を表示したメイン画面。バックアップフォルダーの入力欄と、「完全に削除」「移動」のボタンがある" width="900"><br>
  <em>結果の画面。どれだけ取り除けるか、どれだけをそのままにしたかがわかります。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/03-details-safe-to-delete.webp" alt="「削除しても安全な不要ファイル」ウィンドウ。取り除けるファイルをサイズ順に並べ、それぞれが取り除ける理由と、選択したファイルの詳細を示している" width="900"><br>
  <em>取り除けるファイルの詳細。それぞれがなぜ不要なのかと、そのファイル自身が名乗っている内容です。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/04-details-left-alone.webp" alt="「そのままにしたファイル」ウィンドウ。インストール済みのプログラムを一覧し、選択したパッケージが自身について持っている詳細を示している" width="900"><br>
  <em>そのままにしたファイルの詳細。それぞれが Windows のいうどのプログラムのものなのかと、そのファイル自身が名乗っている内容です。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/05-move-dialog.webp" alt="選んだバックアップフォルダーへ 109 個のファイル（5.56 GB）を移動するかどうかを尋ねる移動の確認ダイアログ" width="900"><br>
  <em>どちらの操作の前にも確認があります。「移動」はお好みのフォルダーへファイルをバックアップします。あるいは完全に削除することもできます。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/06-moving.webp" alt="移動の実行中を示す進捗画面。ファイル 109 個中 70 個（61%）、いま移動しているファイルと「キャンセル」ボタンが表示されている" width="900"><br>
  <em>移動の実行中。同じドライブへならすぐに終わります。別のドライブへなら、GB が多いほど時間がかかります。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/07-success-done.webp" alt="5.56 GB を解放したと表示する成功画面。109 個のファイルをバックアップフォルダーへ移動したことと、問題ないと納得できたらそのフォルダーを削除するようにという案内が出ている" width="900"><br>
  <em>完了です。容量が戻りました。問題ないと納得できるまで、ファイルはバックアップされたままです。納得できたら、バックアップフォルダーを削除してください。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ja/08-scanned-again-all-clean.webp" alt="再スキャン後の「すべてクリーン」の画面。C:\Windows\Installer にクリーンアップするものはありません" width="900"><br>
  <em>再スキャン後。もうクリーンアップするものはありません。</em>
  <br><br>
</p>

## 仕組み

Windows Installer はプログラムをインストールするとき、そのインストーラー（`.msi` ファイル）のコピーを `C:\Windows\Installer` に保存し、更新（`.msp` パッチ）を適用するときには、そのコピーも保存します。あとでプログラムを修復・更新・アンインストールするたびに、Windows Installer はこのコピーを使います。だからこそインストールが終わったあともずっと残り続けます。もう何も必要としないコピーも残ります。たとえば、その後にアンインストールされたプログラムのものや、新しい更新に置き換えられた古い更新のものです。

InstallerClean がファイルを削除しても安全なものとして一覧に載せる理由は、二つのうちのどちらかです。

- **孤立：** この PC でそのファイルを自分のものだと示すものが何もありません。インストール済みのどのプログラムも、登録されたどの更新も、そのファイルを名指ししていません。
- **置換済み：** 新しい更新がこれを置き換えたと Windows が記録していて、しかもこの PC のどのプログラムも、それに戻ることはありえません。Windows は、その更新が属するすべてのプログラムがアンインストールされるか、そのすべてから更新が取り除かれるまで、このようなファイルを残します。そのため、Adobe Acrobat をしばらく使っている PC は、いくつも抱えていることがあります。

InstallerClean がスキャンの時点で把握しているのは、その PC で Windows Installer が登録情報を持っているプログラムです。以下はすべて、それらについての話です。

### どのファイルが不要かを決める

**Windows Installer に尋ね、同じ登録情報をもう一通りの方法で読みます。** `msi.dll` にある API を通じて、この PC にインストールされているすべてのプログラム（どのアカウントのものも）と、それぞれに登録されたすべての更新、そしてそれぞれが名指しするキャッシュ内のファイルを、Windows Installer に尋ねます。Windows は登録情報を一件ずつ渡し、もうないと言うまでそれを続けます。途中で止まった一覧は、最後まで届いた一覧とまったく同じに見えます。そこで InstallerClean は、同じ登録情報をレジストリから直接、すべてのアカウント分について読み取ります。レジストリのキーは一覧をまるごと一度に渡します。そしてレジストリが名指ししていて最初の読み取りが取りこぼしたプログラムについては、改めて尋ねます。二通り目の読み取りは、まだ必要とされるものを増やすことしかできません。

**登録情報を、名前のつづりではなくファイルそのものに突き合わせます。** 登録情報はキャッシュ内のファイルをパスで名指ししますが、同じファイルに複数のパスで届くことがあります（短い名前、リンク、同じフォルダーへの別の経路）。InstallerClean は、それぞれのパスが実際にディスク上のどのファイルなのかを Windows に尋ね、名前ではなくファイルを比べます。ある登録情報のファイルを Windows が識別しない場合や、記録されたパスがどこを指すのかを Windows が答えない場合は、フォルダーを一覧して見つけたどのファイルも、そのときは一覧に載せません。そのどれもが、その登録情報の指していたファイルでありえるからです。

**反対の端からも尋ねます。** 孤立は何かがないことで決まりますが、InstallerClean が登録情報を見つけられなかった場合も、同じように見えます。そこで、どこからも要求されていないインストーラーを一覧に載せる前に、そのファイルを開いて、どのプログラムのものかを読み取り、そのプログラムがインストールされているかを Windows に尋ねます。インストールされていれば、そのプログラムのすべてのインストールが別のファイルを使っていると示せる場合を除いて、ファイルは残ります。各プログラムのインストール元の場所とも、そのファイルを比べます。プログラムは、そこへ戻ることがあるからです。どこからも要求されていない更新ファイルは、どの更新なのかを尋ねられ、Windows がその更新をまだ登録している間は残ります。ただし、登録されている更新自身のキャッシュ内のコピーが別のファイルで、それがそこにある場合は除きます。開けない、識別できない、比べられないファイルは残ります。時間内に応答しないネットワーク ドライブや共有は、そのスキャンでは見切りをつけます。それに頼っていたファイルはすべて残り、InstallerClean はそのドライブや共有の名前を表示するので、応答するようになってからもう一度スキャンできます。

**置き換えられた更新は、どのプログラムも遡って必要としないときにだけ一覧に載せます。** 更新は複数のプログラムに登録されていて、そのうちの一つでだけ置き換えられている、ということがあります。そこで置換済みのファイルを一覧に載せるのは、次の条件がすべて満たされるときだけです。

- その更新はアンインストールできないと Windows が記録している。
- この PC のすべてのプログラムに、その更新を持っているかどうかを尋ねて、どれも適用したままではない。
- 更新ファイル自身が名指しするプログラムにも尋ねてある。
- その更新を持つプログラム、またはそれが名指しするプログラムのどれもが、アンインストールできると Windows が言う更新を持っていない。更新を取り消すと、古いほうのファイルが必要になることがあるからです。
- その更新をまだ適用できるインストール済みのプログラムで、それを持っていないものがない。

これのどれか一つでも答えが得られなければ、そのファイルは残ります。そして、スキャンがあるプログラムや登録情報をまったく決められなかったときは、そのときは置換済みのファイルを一つも一覧に載せません。

**十分に読み取れなければ、何も一覧に載せません。** プログラムや更新の一覧が読み取れない形で返ってきた場合、Windows が拒否した場合、終わりまで届かない場合は、再試行のあとでスキャンを止めます。フォルダーを最後まで一覧できない場合や、登録情報がフォルダーのファイルをまったく指していない場合も同じです。InstallerClean は理由を伝え、何も一覧に載せません。

**変化している可能性のあるものは、そのままにします。** 登録情報を読む前にフォルダーを一覧するので、そのあとに加わったファイルは候補になりません。スキャンの開始時に Windows Installer が処理中のとき（Windows Update や、プログラムのインストールまたは削除の最中など）、インストールが終わっていないとき、フォルダーへの変更が再起動待ちのときは、そのときはどこからも要求されていないファイルをすべてそのままにして、もう一度スキャンするよう伝えます。スキャンの開始後に変化した、どこからも要求されていないファイルも残します。それは日時と NTFS の変更ジャーナルで判断され、変更ジャーナルは、古い日時のままコピーされたファイルも捉えます。スキャンの間に PC の時計が戻った場合は、変更ジャーナルで変化がなかったと示される、どこからも要求されていないファイルだけを一覧に載せます。

**触れるのは、`C:\Windows\Installer` の直下にある `.msi` と `.msp` のファイルだけです。** サブフォルダーの中へは入らず、リンクであるファイルや、Windows がフォルダーの外へ解決するファイルはそのままにします。

<details>
<summary>ここで使っている Windows Installer の呼び出し</summary>

- `MsiEnumProductsEx`：インストール済みのすべてのプログラムを一覧します。製品コードを一つ指定して、あるプログラムがインストールされているかどうかを尋ねるのにも使います
- `MsiEnumPatchesEx`：登録された更新を、プログラムごとにも、PC 全体にわたっても一覧します
- `MsiGetProductInfoEx`：プログラムの名前、そのプログラムが名指しするキャッシュ内のファイル、そして同じプログラムの複数のインストールのうちの一つかどうかを読み取ります
- `MsiGetPatchInfoEx`：更新の状態、Windows がそれをアンインストールできるかどうか、そしてそれが名指しするキャッシュ内のファイルを読み取ります
- `MsiSourceListEnumSources`、`MsiSourceListEnumMediaDisks`、`MsiSourceListGetInfo`：各プログラムのインストール元を読み取ります
- `MsiDeterminePatchSequence`：置き換えられた更新が、それを持っていないプログラムに今も適用できるかどうかを尋ねます
- `MsiGetSummaryInformation` と `MsiSummaryInfoGetProperty`：更新ファイルから、どのプログラムに適用できるのかを読み取ります
- `MsiOpenDatabase`、`MsiDatabaseOpenView`、`MsiViewExecute`、`MsiViewFetch`、`MsiRecordGetString`：インストーラーファイルから、それがどのプログラム用なのかを読み取ります

</details>

### 「移動」または「完全に削除」を押したとき

**先にもう一度確認します。** 確認するまでは何も起こりません。確認すると、InstallerClean は Windows Installer の処理が終わるのを待ち、一覧にあるすべてのファイルについて、登録情報を読み直しながら判断をそっくりやり直します。その間、レジストリにある Windows Installer の登録情報を見張ります。確認のあいだにそれが変われば、もう一度確認します。二度目の確認で裏づけられなかったファイルはそのままにし、完了画面にその数が表示されます。ウィンドウは、Windows Installer を必要なだけ待ちます（「キャンセル」が使えます）。コマンドラインは最長 30 分待ちます（[スクリプトにする前に](#スクリプトにする前に)）。

**そのあとは、1 ファイルずつ処理します。** それぞれのファイルについて、次の順に進みます。

1. 他のものがファイルを読み取ったり、書き込んだり、実行したりできないようにして開く。
2. 元の場所のまま、削除対象として印を付ける。
3. Windows Installer の登録情報が変わっていないこと、何もインストールしていないことを、もう一度確認する。
4. 削除を実行させる。移動の場合、この時点でファイルはすでにバックアップフォルダーにある。

途中で何かが変わったり、うまくいかなかったりすれば、ファイルはそのままにします。Windows が許さないまれな場合は、完了画面に、ファイルがどこにあり、どこにあるべきかが表示されます。

**「移動」や「完全に削除」の実行中は、PC がスリープしないようにします。** PC が自動的にスリープしないよう Windows に求め、実行が終わるとその要求を取り下げます。それでも画面はオフになることがあり、ふたを閉じたり「スリープ」を選んだりすれば、PC はこれまでどおりスリープします。

**移動は、元に戻せるバックアップです。** 始める前に、InstallerClean はバックアップフォルダーを確認します。完全なパスであること、`C:\Windows\Installer` や Windows のシステムフォルダーの中ではないこと、ファイルを書き込んで読み戻せること、別のドライブへ移すなら、ファイルが収まる空きがあることです。同じドライブでの移動は名前の付け替えなので、バックアップを削除するまで空き容量は戻りません。別のドライブへは、ファイルを一つずつコピーし、コピーが完全でディスクに書き込まれていることを確かめてから、元のファイルを取り除きます。バックアップフォルダーに同じ名前のファイルがすでにあれば、何も置き換えません。両方をそのままにしてそのファイルの名前を伝えるので、移動したすべてのファイルが、元の名前のまま戻せます。あとのインストール、更新、修復でそれらのファイルが必要になったときは、ファイルを `C:\Windows\Installer` に戻してください。

### 移動や削除が途中で中断されたとき

**停電したときは、**何も失われません。各ファイルは元の場所にあるか、削除されているか、バックアップフォルダーにあります。途中で止まった移動では、ファイルが両方の場所に残ることがあります。

**ファイルに印を付けた瞬間に InstallerClean が閉じられたり強制終了されたりしたときは、**Windows は `C:\Windows\Installer` からそのファイルの名前を取り除きますが、ファイル自体は、元の名前のまま完全な形で、`C:\Windows\Installer\InstallerClean-temp` の中のフォルダーに保管されます。削除しないでください。Windows Installer がまだ必要とすることがあります。InstallerClean は、次のスキャンのとき、何かを一覧に載せる前に、またアンインストールするときに、それを元に戻します。戻せないときは、そのファイルの名前と、それがあるべき場所を伝えるので、自分で戻せます。

バージョン 3.9.0 と 3.9.1 は、そうしたファイルを元に戻すスケジュールされたタスクを作っていました。このバージョンは作りません。戻すものがなくなったタスクは削除し、アンインストールするとすべて削除します。

## ダウンロード

3 つのビルドがあります。お好みのものを選んでください。

- **Portable**（`InstallerClean-portable.exe`）：ファイル 1 つだけのビルドです。インストールもアンインストーラーもありません。ダブルクリックすれば動きます。次に使うときのためにどこかへ置いておくのも、使い終わったら削除するのも自由です。
- **Setup**（`InstallerClean-3.9.2-setup.exe`）：ごく普通の Windows のインストーラーです。スタート メニューに項目を追加し、アンインストーラーも追加します。プログラムの一覧に収まるので、半年後でも見つけやすく、ソフトウェアのインストールとアンインストールを頻繁にするなら、もっと短い間隔で実行するのにも向いています。
- **CLI**（`installerclean-cli.exe`）：コマンドライン版だけを単体にしたもので、ファイル 1 つです。インストールもアンインストーラーもありません。クライアント機に置いて、スキャンやクリーンアップを実行し、削除するだけ。スクリプト、スケジュールされたタスク、大規模展開のために作られており、クライアントにデスクトップアプリを置かずに操作だけを行いたい場合に向いています。引数と終了コードについては[コマンドライン](#コマンドライン)をご覧ください。

セットアップ版のファイル名にはバージョン番号が入るので、ダウンロードしたファイルが何なのかは名前を見ればわかります。CLI は `installerclean-cli.exe` という素のままの名前を保つので、それを指しているスケジュールされたタスクやスクリプトは更新をまたいでも動き続けます。

[リリースページ](../../releases/latest)からダウンロードして、実行してください。署名がないため、Windows は「不明な発行元」という警告を表示します。何が表示され、なぜ安全なのかは[よくある質問](#unknown-publisher)で説明しています。

アプリは起動時に自動でスキャンします。結果を確認したら、**移動**または**完全に削除**をクリックしてください。

または [winget](https://learn.microsoft.com/windows/package-manager/winget/) でインストールできます。

```
winget install NoFaff.InstallerClean
```

または [Scoop](https://scoop.sh) でインストールできます。

```
scoop install installerclean
```

または [Chocolatey](https://community.chocolatey.org/packages/installerclean) でインストールできます。

```
choco install installerclean
```

### ダウンロードしたファイルを自分で確かめる

InstallerClean には署名がありません。実行する前に確かめられることは、次のとおりです。

- ダウンロードごとの SHA-256 は、そのリリースページに載っています。手元のファイルが公開されたファイルそのものかどうか、これで確かめられます。
- ソースコードは [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean) にあります。スキャン、クエリ、移動、削除、設定、再起動保留の各サービスは自動テストで覆われており、そのテストは `main` へのプッシュごと、プルリクエストごとに Windows 上で実行されます。結果はこのページ上部の CI バッジが伝えています。
- リリースビルドは決定論的です。同じソース、同じ SDK、同じ publish のフラグからは同じバイト列が生成されますし、ビルドの入力がすべてそのタグ時点のソースと一致していなければ、リリースにタグを打つことはできません。ですからタグをチェックアウトしてご自身でビルドし、公開されているハッシュと突き合わせられます。そのために必要なものを、各リリースのノートに載せています。どの SDK バージョンでビルドしたか、そして既定のままでビルドしていないダウンロードについては、その publish のフラグです。セットアップ版は SDK ではなく Inno Setup がコンパイルするため、ハッシュを再現するには Inno Setup のバージョンを揃えたうえで `scripts/compile-setup.ps1` を通してコンパイルする必要があります。このスクリプトは、セットアップ版に収めるすべてのファイルにコミットの日時を付けます。
- GitHub、MajorGeeks、Softpedia を合わせて <!-- downloads-start -->173,000+<!-- downloads-end --> 回ダウンロードされています。
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) は提出物を一つずつ仮想マシンでテストし、審査を通過したものだけを掲載します。<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks 認証済み 100% クリーン" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) は InstallerClean をレビューし、スパイウェア・アドウェア・ウイルスがないことを認定しました。<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia 100% FREE アワード。スパイウェアもアドウェアもウイルスもないことの認定" width="190"></a>

## よくある質問

<a id="admin"></a>

**なぜ管理者権限が必要なのですか？** 理由は二つあります。`C:\Windows\Installer` は誰でも読み取れますが、変更できるのは管理者だけです。そこでファイルを移動したり削除したりすることも、そこに InstallerClean の一時フォルダーを作ることも、管理者権限が要ります。もう一つは、マシン上のどのアカウントでインストールされたプログラムについても Windows に尋ねられるのは管理者だけで、管理者でなければ尋ねられないからです。管理者権限なしで実行すると、ファイルがまだ必要かどうかを決める確認の中で、インストールされているプログラムを Windows がインストールされていないと答えてしまいます。

<a id="unknown-publisher"></a>

**なぜ Windows は「不明な発行元」と表示するのですか？** InstallerClean がコード署名されておらず、Windows はインターネットからダウンロードしたファイルに印を付けるためです。そのため初回実行時には、SmartScreen が「WindowsによってPCが保護されました」と表示し、発行元は不明と示されるのが普通です。有料の署名証明書は毎年費用がかかり、お金を払うよりアプリを無料のままにしておきたいので、オープンソースソフトウェアに無償で署名してくれる SignPath Foundation に申請し、InstallerClean は受理されました（[コード署名のポリシー](#コード署名のポリシー)を参照）。証明書はまだ発行されていないので、今のところは**詳細情報**、続いて**実行**をクリックしてください。これは安全です。ソースコードは公開されていますし、手元のファイルが公開されたものと同じか確かめる方法は[ダウンロードしたファイルを自分で確かめる](#ダウンロードしたファイルを自分で確かめる)にあります。

**Windows 7 や 8 で動きますか？** いいえ。Windows 10 バージョン 1607 以降、または Windows 11 が必要です。それより古いものには、セットアップ版がインストールを拒否し、ポータブル版とコマンドラインはそう伝えて止まります。

## コマンドライン

`installerclean-cli.exe` はコマンドライン版です。スキャンも「移動」も「完全に削除」も同じで、ウィンドウがありません。終わるまで制御を返さないので、スクリプトやスケジュールされたタスクが完了を待てます。

### フラグ

| フラグ | 動作 | 別の書き方 |
|---|---|---|
| `/s` | スキャンのみ。取り除くはずのものを、それぞれの名前・サイズ・理由とともに一覧します。何も取り除きません。 | |
| `/d` | スキャンし、もう一度確認してから、不要なファイルを完全に削除します。 | |
| `/m` | スキャンし、もう一度確認してから、GUI に保存されたフォルダーへ移動します。 | |
| `/m PATH` | スキャンし、もう一度確認してから、`PATH` へ移動します。`PATH` は、`C:\Windows\Installer` と Windows のシステムフォルダーの外にある完全なパスです。空白が含まれる場合は引用符で囲んでください。 | |
| `--help` | 使い方を表示して `0` で終了します。 | `/?`、`-h` |
| `--version` | バージョンを表示して `0` で終了します。 | `-v` |
| `--notices` | InstallerClean に含まれるサードパーティ製の作品の通知とライセンスを表示して、`0` で終了します。 | |

フラグは大文字と小文字を区別しないので、`/s` や `/d` と同じように `/S` や `/D` も使えます。1 回の実行につきこれらのフラグは 1 つだけです。組み合わせることはできず、`/s` と `/d` はうしろにパスを取りません。`/noupdate` は、どのフラグにも前後どちらにでも付け足せます（[スクリプトにする前に](#スクリプトにする前に)）。

スキャンを行う実行は、`/s` も含めて、まず、途中で中断された「移動」や「完全に削除」が InstallerClean の一時フォルダーに残したインストーラーファイルを、Windows が許すかぎり元に戻し、そのことを伝えます。そのあと `/d` と `/m` は、ウィンドウと同じように、処理の前にすべてのファイルをもう一度確認します（[仕組み](#仕組み)）。

引数なしで実行すると使い方を表示して `1` で終了するので、フラグを取りこぼしたスケジュールされたタスクは、黙って何もしないのではなく、はっきりと失敗します。認識できないフラグを付けた場合はエラー行を表示し、続いて使い方を表示して、やはり `1` で終了します。引用符で囲んでいない、空白を含む移動先のパスも、黙って途中で切られるのではなく同じように拒否され、引用符で囲むようメッセージが伝えます。

### 終了コード

ツール自身が `--help` に記載しているコードです。

| コード | 意味 |
|---|---|
| `0` | 成功。実行は指示されたとおりに動き、何も失敗しませんでした。 |
| `1` | 何も処理されませんでした。実行が失敗したか、拒否されました。 |
| `2` | 一部のみ。処理されたものとされなかったものがあります。途中での Ctrl+C や、一部のファイルが終わったあとで Windows Installer が 30 分間処理中のままだった場合も、ここに入ります。 |
| `75` | 一時的な状態。ひとりでに解消する何かが、何も処理されないうちに実行を妨げました。ウィンドウや別の InstallerClean の実行がロックを持っている、Windows Installer が 30 分間処理中のままだった、登録情報が確認のたびに変わる、フォルダーへの変更が再起動待ちである、のいずれかです。どれかは、表示されるメッセージが伝えます。 |
| `130` | 何も処理されないうちに Ctrl+C でキャンセルされました。 |

`1` は失敗だけでなく拒否も含みますし、拒否は不具合ではありません。移動先がただ満杯だった場合も、何かに触れる前にアプリがレジストリの値を読み取れなかった場合も、どちらもここに来ます。`0` は何も失敗しなかったという意味であって、何も残っていないという意味ではありません。`--help`、`--version`、スキャンのみの実行はいずれも `0` で終了します。スキャンが 68 個のファイルを見つけても、一つも見つけなくても同じです。また、処理の前の確認がもう裏づけなくなったファイルはそのままにして報告し、失敗としては数えません。

### イベント ログ

スキャン、「完全に削除」、「移動」のたびに、結果の項目をアプリケーション ログに書き込みます。その隣に一つ以上の注意を書き添えることもあります。イベント ID は機械向けの安定した取り決めなので、RMM はテキストをいっさい解析せずに番号で絞り込めます。

| ID | 意味 |
|---|---|
| `1000` | 成功 |
| `1002` | 一部のみ |
| `2000` | スキップ、一時的な状態 |
| `4000` | 重大な失敗 |
| `3000` | 注意：スキャンがインストール済みのすべての製品を把握しきれませんでした |
| `3001` | 注意：Windows が想定しているファイルがフォルダーにありません |
| `3002` | 注意：InstallerClean が確実とは言えなかったファイルをそのままにしました |
| `3003` | 注意：InstallerClean が確実とは言えなかった置換済みのファイルをそのままにしました |
| `3004` | 注意：スキャン、または「移動」や「完全に削除」の前後や途中の確認が、ドライブまたは共有を待つのをやめ、それに照らして確認する必要が残っていたファイルをそのままにしました |
| `3005` | 注意：コマンドライン ツールが新しいバージョンを見つけ、そのバージョンでコマンドを実行しています |
| `3006` | 注意：コマンドライン ツールが新しいバージョンへ自分自身を更新できませんでした（理由つき） |
| `3007` | 注意：更新中のコピーの代わりに、InstallerClean の新しいバージョンがインストールされませんでした |
| `3008` | 注意：以前の「移動」や「完全に削除」が InstallerClean の一時フォルダーに残したファイルを、Installer フォルダーへ戻しました |
| `3009` | 注意：以前の「移動」や「完全に削除」が InstallerClean の一時フォルダーに残したファイルを、まだ戻せませんでした |
| `3010` | 注意：InstallerClean のフォルダー、またはそれを含む NoFaff フォルダーがジャンクションまたはシンボリック リンクなので、設定、レポート、クラッシュ ログを保存しませんでした |

`3000` 番台は結果ではなく注意で、実行の結果としては数えられません。例外は一つだけで、更新に失敗したあとでキャンセルされた実行は、`3006` を唯一の項目として書き込みます。アプリのウィンドウも `3008` と `3009` を書き込み、ウィンドウもコマンドラインと同じように `3010` を書き込めます。どちらかの更新が起動した新しいバージョンは `3007` を書き込みます。項目の種類は、実行に問題がなければ「情報」、問題があれば「警告」で、`4000` も同じです。エラー レベルでは何も書き込まれません。**イベント ログは、マシンの表示言語が何であっても常に英語です。**ですから、決まった語句を grep するときの対象は動きません。翻訳されているのはコンソールのほうで、マシン自身の言語に従い、サイズと日付はその地域の書き方になります。

### レシピ

何も取り除かずに、監査の結果をファイルへ書き出す場合：

```
installerclean-cli /s > audit.txt
```

CLI を `C:\Tools` に置いて、毎月 `D:\InstallerBackup` へ移動する場合：

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

タスクは実行が終わるまで待機し、終了コードを「前回の実行結果」として記録するので、RMM は上のコードを手がかりにできます。

PowerShell からの場合：

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { '完了。失敗なし' }
    2       { '一部のみ。出力を確認してください' }
    75      { 'ブロックされました。あとでやり直してください' }
    default { "失敗 ($LASTEXITCODE)" }
}
```

### スクリプトにする前に

- **新しいインストールに古い更新が渡される場合。** PC が WSUS や共有のインストール ポイントから更新を受け取っているなら、先に[こちらの注意](#sysadmins)をお読みください。
- **昇格が必要です。** `/s` も含めて、すべてそうです。昇格していないプロンプトからは Windows が起動を拒否し、シェルに `740` を返します。
- **GUI に保存されたフォルダーはユーザーごとです。** SYSTEM やサービスアカウントで動くタスクからは見えないので、そうした実行では `/m PATH` を渡す必要があります。
- **SYSTEM はマシンアカウントとしてネットワークに出る**ので、`\\server\share` を移動先にするなら、そのアカウントに権限を与える必要があります。
- **自分自身を更新します。** スキャンの前に GitHub で新しいバージョンがないか確認し、あればダウンロードして、そちらでコマンドを実行します。尋ねる相手がコンソールにいないとき（スケジュールされたタスクや、出力のリダイレクト）は、尋ねずに更新します。今のバージョンのままにするには `/noupdate` を付けるか、タスクを実行するアカウントで「InstallerClean について」の自動更新確認をオフにしてください。
- **`/d` と `/m` は Windows Installer を待ちます。** Windows Installer が処理中のとき（インストールの実行中や未完了、またはその後もサービスが動いているとき）は、最初のファイルの前と、実行中に処理中になるたびに待ちます。30 分間途切れずに処理中のままなら、実行は止まります。まだどのファイルも試していなければ `75`、ファイルが失敗して終わったファイルがなければ `1`、一部のファイルが終わっていれば `2` です。フォルダーへの変更が再起動待ちのときは待たず、実行はすぐに `75` で終了します。スケジュールされたタスクや RMM のジョブには、30 分を大きく上回る制限時間を設定してください。
- **`/s` はデスクトップアプリと並べて動きます。** マシン全体のロックを取らないので、アプリを開いたままスキャンできます。別の InstallerClean の実行がそのときファイルを元に戻していれば、`/s` は最長 1 分それを待ち、そのあとはどちらにせよスキャンします。`/d` と `/m` はロックを取り、アプリのウィンドウが開いているとき、または別の InstallerClean の実行やアンインストーラーがそれを持っているときは、すぐに `75` で終了します。
- **出力はすべて標準出力（stdout）へ行きます。** 開始したあとは、エラーも含めてです。テキストを解析するのではなく、終了コードを手がかりにしてください。動かせない PC（バージョン 1607 より前の Windows 10、または .NET Framework 4.8 がない PC）での拒否と、横に置かれた構成ファイルについての拒否は、標準エラー出力（stderr）へ行き、`1` で終了します。
- **移動は、名前を付け替えるのではなく拒否します。** 移動先に同じ名前のファイルがすでにあれば、そのファイルはキャッシュに残され、出力に名前が出ます。バッチの残りはそのまま移動します。すべてのファイルがぶつかった実行は、何も処理せずに `1` で終了します。
- **バックアップフォルダーを空にするものはありません。** `/m` は足すだけです。中身は自分で片づける必要があります。
- **`taskkill /pid` は行儀のよいキャンセルではありません。** 単一インスタンスのロックは、次回の実行で回復されます。ファイルに印が付いている間に強制終了された実行は、次のスキャンがそれを元に戻すまで、ファイルを InstallerClean の一時フォルダーに残します。
- **最初の実行でイベント ログのソースが登録されます。** 場所は `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean` です。そのままにしておいてください。イベント ビューアーは項目の説明をそのソースを通じて読むので、取り除くと、このツールがすでに書き込んだ項目がすべて、ソース不明のエラーになります。

### なぜ `installerclean.exe` ではなく `installerclean-cli` なのか

`InstallerClean.exe` はウィンドウのほうで、コマンドラインの引数を無視します。`installerclean-cli.exe` は本物のコンソールプロセスなので、終わるまでプロンプトをブロックし、ほかのものと同じようにリダイレクトもパイプも効きます。セットアップ版は両方をインストールします。ポータブル版のダウンロードに含まれるのは GUI だけです。ウィンドウなしでコマンドラインだけがほしい場合は、[リリースページ](../../releases/latest)から `installerclean-cli.exe` を単体でダウンロードしてください。

<a id="sysadmins"></a>
### WSUS や共有のインストール ポイントで PC を管理している場合

*PC が更新を Windows Update やプログラム自身の更新機能からしか受け取らないなら、これはあなたのことではありません。それらはプログラムに最新の更新を渡し、最新の更新なら問題なく適用できます。*

**何が起こりうるか。** InstallerClean はスキャンのときに、その PC のプログラムを調べます。そのあとにインストールまたは再インストールされたプログラムが、新しい更新に置き換えられた古い更新を渡されると、Windows が保管していたその古い更新のコピーがなくなっているために、インストールに失敗することがあります。関係するのは、置換済みとして一覧に載ったファイルだけです。これは、そのために作ったテスト用のプログラムでしか再現されておらず、報告した人もいません。

**あなたに関係があるか。** 次のような場所から新規インストールが更新を受け取っているなら、関係があります。置き換えられた古い更新を今も持っている場所です。

- Updates フォルダーのある共有のインストール ポイント（Office 2007、2010、2013、2016 は、このように設定できます）
- 置き換えられた更新が今も承認されたままの、WSUS または Configuration Manager
- 決まった `.msp` 更新の一覧をインストールするスクリプトやパッケージ
- クリーンアップのあとにインストールしたプログラムに、手作業で当てる古い更新ファイル

**どうするか。** 次のうち一つです。

- 先に、置き換えられた古い更新を、インストール フォルダー、WSUS の承認、更新の一覧から取り除いて、現行のものだけを残し、そのあとで InstallerClean を実行する。WSUS では置き換えられた更新を拒否でき、Configuration Manager は一定の期間のあとにそれらを期限切れにし、Office 2013 と 2016 については Microsoft が最新の更新の一覧を公開しています。
- または「移動」を使い、バックアップを残しておく。そのあとインストールに失敗したら、ファイルを `C:\Windows\Installer` に戻して、インストールをやり直す。
- またはそれらの PC では InstallerClean を使わない。

## アクセシビリティ

InstallerClean は、キーボードだけでも、スクリーンリーダーと併用しても、完全に使えるように作られています。

- **すべてキーボードで操作できます。** アプリのすべての機能をキーボードから使えますし、詳細ウィンドウの列もキーボードで並べ替えられるので、ここにマウスを必要とする操作はありません。タイトルバーのボタンは Windows のものと同じようにふるまい、Alt+Space か Alt+F4 で操作できます。キーボードフォーカスは、どこに移っても見えたままです。
- **ナレーターと音声アクセス。** すべてのコントロールにラベルが付いており、ボタンに見えている言葉が、そのまま音声で操作するときの言葉です。「移動」や「完全に削除」が終わると、その結果が読み上げられます。
- **読めるように作ってあります。** ダークテーマ全体を通じて、テキストは WCAG AA のコントラスト基準を満たしています。

もし使いづらい点があれば、[Issue を立ててください](../../issues)。アクセシビリティの問題は、バグとして扱います。

## コード署名のポリシー

InstallerClean は、[SignPath Foundation](https://signpath.org) の無償のコード署名に受理されました。オープンソースソフトウェアに署名して、それが発行元不明のままあなたのマシンに届くことをなくす取り組みです。証明書そのものはまだ発行されていないので、ここにあるダウンロードは今のところ署名されておらず、Windows はそれについて警告します。

発行されたあとは、SignPath が求めている一文が各リリースに入ります。free code signing provided by SignPath.io, certificate by SignPath Foundation。証明書は私ではなく財団のものです。証明書は法人に対して発行しなければならず、一人だけのプロジェクトは法人ではないからです。だからといって InstallerClean が財団のものになるわけではありませんし、署名以外の部分で財団が関わっているわけでもありません。

**役割。** InstallerClean の保守担当は一人です。コミットする人とレビューする人、つまりプロジェクトにコードを入れられるのは誰か：私です。承認する人、つまりリリースへの署名を許可できるのは誰か：私です。

## プライバシー

ある PC で InstallerClean を初めて実行すると、結果画面に「匿名レポートを送信」のチェックボックスが表示され、チェックを外さない限り、その画面を閉じたときにレポートが送られます。まれに、その後の実行でもう 1 件、フォローアップ レポートの送信を提示することがあります。最初の実行でそのままにするしかなかったファイルを、2 回目にクリーンアップできたかどうかを私が確かめるためです。レポートの中身は、スキャンが何を見つけたか、何をなぜそのままにしたか、移動と削除のどちらをしたか、それでどれだけ解放できたか、どれだけ時間がかかったか、失敗したものがあればそれ、そしてアプリのバージョン、あなたが読んでいる言語、Windows に設定されている言語、お使いの Windows のバージョン、そしてレポートごとに作られるランダムなコードです。このコードは、同じレポートが複数回送られても一度しか数えられないようにするためのものです。ファイル名もフォルダー名もアカウント名も含まれません。あなたのマシンを特定できるものも、二つのレポートを結びつけられるものも含まれません。チェックボックスの横にある小さな「i」でレポートに含まれる項目の一覧が見られ、「送信される内容をそのまま見る」でレポートそのものを確認できます。このページの一番上のグラフは、これらのレポートから描かれています。みなさんが実際にどれだけの空き容量を確保しているかを、誰でも見られるようにするためです。自分のマシン以外でアプリがきちんと動いているか、何をそのままにしているかも、私はレポートを通じて知ることができます。

広告はありません。ほかに通信するのは、アプリ起動時のバージョン確認（GitHub への 1 回のリクエストで、「InstallerClean について」の画面からオフにできます）と、GitHub や、気が向いたら寄付できるページへのリンクになっているボタンだけです。[プライバシーポリシー](PRIVACY.md)の全文はこちらです（英語）。

## このアプリがしないこと

- WinSxS（`C:\Windows\WinSxS`）は、別のルールが適用される別のフォルダーです。そちらには、昇格したプロンプトから `Dism /Online /Cleanup-Image /StartComponentCleanup` を実行してください。
- バックグラウンドサービスも、自動クリーンアップもありません。アプリは、あなたが起動したときにだけ動きます。
- インストール済みのプログラムや Windows Installer のデータベースを変更することはなく、読み取るだけです。レジストリに書き込むのは二つです。一つは、項目を Windows イベント ログに表示するための一度だけのイベントソースの登録で、コマンドライン ツールとアプリのうち、最初に項目を書き込んだものが行います。もう一つは、その PC で初回の実行が済んだことを記録する値で、これによって最初の匿名レポートの送信は一度だけ提示されます。
- アプリが自分から行う通信は二種類です。起動したときに GitHub のリリースページを見て新しいバージョンがないか手早く確認するもの（「InstallerClean について」の画面からオフにできます）と、ある PC での最初の実行についての匿名レポートと、まれにもう 1 件のフォローアップ レポート（実行についての数値で、あなたやあなたのファイルを名指しするものは含まれません）です。レポートは、そのチェックボックスのチェックを外せば送られません。それ以外は、あなたが指示したときにだけ起こります。GitHub のドキュメントや寄付ページへのリンクで、クリックするとブラウザーで開きます。
- ツールバーも、バンドルされたソフトウェアも、アドウェアもありません。

## ほかの選択肢

このフォルダーについて以前に調べたことがあるなら、たどり着いた可能性が最も高いツールは [PatchCleaner](https://www.homedev.com.au/free/patchcleaner) でしょう。この仕事を最初にやったのは PatchCleaner で、InstallerClean が現れるまでの 10 年間、ずっとそれをやっていました。今も健在ですし、PatchCleaner がなければ InstallerClean は存在しません。

私が InstallerClean を作ったのは、PatchCleaner がクローズドソースで、2016 年 3 月以降は更新されておらず、既定で Adobe のファイルを除外するからです。この除外にはもっともな理由があり、HomeDev は当時のリリースノートでそれをはっきり書いています。

> *「以前のバージョンには、PatchCleaner が Adobe Acrobat Reader のパッチを不要だと誤って判定してしまう既知の問題があります。Adobe は自動更新に関して独自のことをしており、PatchCleaner が installer ディレクトリから「孤立した」パッチを取り除くと、Adobe Reader の自動更新が正常にインストールされなくなります。」*
>
> [PatchCleaner のリリースノート、バージョン 1.4.0.0](https://www.homedev.com.au/free/patchcleaner)（英語原文からの翻訳）

この修正と一緒に入ったフィルターは、ファイルのメタデータと署名の中から「Acrobat」という語を探します。Acrobat が最大の容量の食い手になっているマシンでは、そうしたファイルが容量の大半を占めることがあります。

> *「孤立した .msp ファイルを削除しようと PatchCleaner をダウンロードしたのですが、どうやらこれでは 250 MB しか空かないようです。ファイルのうち 29 GB が『フィルターで除外』されているので、PatchCleaner は役に立たないようです。」*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/)（英語原文からの翻訳）

ここでの二つのツールの違いは、それぞれが Windows に何を尋ねるかであって、Adobe についての意見の違いではありません。ある製品に*適用済み*のパッチを Windows が挙げる一覧には、新しいパッチが置き換えたものが載りません。ですからその一覧を読むツールは、置換済みのパッチのファイルを、ほかと変わらない、どこからも要求されていないファイルとして目にすることになります。Adobe のものを名前で捕まえているのが、あの除外フィルターです。InstallerClean は代わりにパッチの状態を Windows に尋ねるので、置換済みのパッチはそういうものとして印が付いた状態で届き、それをどうするかは、名前が何と言っているかではなく、Windows がそれについて記録している内容で決まります。両者を比べると、次のようになります。

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| 最終更新 | 2026 年（活動中） | 2016 年 3 月 3 日 |
| ソースコード | オープンソース（Apache 2.0） | クローズドソース |
| ランタイム | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | `msi.dll` にある Windows Installer の API（プロセス内） | Windows Installer の COM（VBScript 経由でプロセス外） |
| 置換済みのパッチ | Windows のパッチの登録情報から見分けます | どこからも要求されていないファイルと区別しません |
| Adobe のファイル | 置換済みのパッチを検出し、印を付けます | 名前のフィルターで除外。既定で有効 |

> **`Win32_Product` についての補足：** インストール済みの製品を一覧する方法として広く使われていながら壊れているのが `Win32_Product`（WMI）で、これは列挙のあいだ[製品ごとに MSI の修復処理を引き起こします](https://gregramsey.net/2012/02/20/win32_product-is-evil/)。InstallerClean も PatchCleaner も、これを避けています。InstallerClean は `msi.dll` にある Windows Installer の API を呼び出し、PatchCleaner は Windows Installer の COM オブジェクトを使う補助スクリプトを実行します。そのスクリプトの名前は `WMIProducts.vbs` なので WMI を使っているように見えますが、ファイルの中身は Microsoft 自身のサンプルスクリプトに手を入れたもので、WMI ではなく Windows Installer に尋ねています。紛らわしいのは名前だけです。

<a id="recovery"></a>
## 万一 `C:\Windows\Installer` のファイルが失われてしまったら

Windows がそのフォルダーのファイルを必要とするのは、そのファイルが属するプログラムを更新、修復、アンインストールするときだけです。ファイルが失われている場合、何が起きるかはファイルの種類によって異なります。

- **インストーラー** (`.msi`): Windows は、まだアクセスできるなら、代わりにそのプログラムの元のインストーラーを使います。アクセスできない場合、処理は失敗し、プログラムは元の状態のままです。
- **更新** (`.msp`): 修復や、後の更新の削除によって、その更新が気づかないうちに取り消され、プログラムは修正を失うことがあります。

InstallerClean は、必要でないファイルだけを削除しても安全なものとして一覧に載せますが、ファイルが失われていることは分かるので、見つけたものには警告の三角印とここへのリンクを付けます。失われた `.msi` ファイルを元に戻すには、次のようにします。

1. インストールされているプログラムのバージョン番号を調べます（設定、アプリ、インストール済みアプリ）。
2. **そのバージョンの**インストーラーを、提供元からダウンロードします。新しいものでは動きませんし、先にアンインストールしても同じです。どちらも先へ進む前にインストール済みのものを取り除く必要があり、その取り除く手順こそが、失われたファイルを必要とする手順だからです。
3. インストーラーの名前が `.msi` で終わる場合は、スタート メニューを開いて `cmd` と入力し、コマンド プロンプトを右クリックして［管理者として実行］を選びます。続いて、ダウンロードしたファイルのパスを指定して、次のように入力します。

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   インストーラーを通常の方法で開いても戻りません。Windows は元のインストーラーの場所を尋ねてきます。
4. 名前が `.exe` で終わる場合は、実行して、修復が選べるときは修復を選びます。
5. InstallerClean で再スキャンします。ファイルが戻ると警告は消えます。

これでファイルが元に戻り、設定はそのまま残るはずですが、Microsoft が保証しているわけではありません。以下は Microsoft 自身による、より詳しい説明です。

<details>
<summary>Microsoft のより詳しい見解</summary>

*以下の Microsoft の引用は、英語の原文のまま掲載しています。*

詳しい案内の全文：[Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache)、KB 2667628。

*すぐには表面化しないことがあります：*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*ファイルはマシンごとに固有なので、別の PC からコピーすることはできません：*
> "Missing files cannot be copied between computers because the files are unique."

*ファイルが失われる前に作ったバックアップがある場合、Microsoft は次の順で四つの方法を挙げています：*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*そして四つすべてに共通する落とし穴です。これはシステムのバックアップについての話で、自分でファイルを移動した先のフォルダーについての話ではありません。そちらはそのままコピーして戻せます。フォルダーへコピーするときに Windows が出す管理者の確認に応じてください。*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*推奨される復旧方法と、その率直な限界：*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

ファイルが失われた原因が InstallerClean であったなら、私はそれを知りたいと思っています。[Issue を立てて](../../issues)ください。直します。

## 動作要件

- Windows 10（バージョン 1607 / ビルド 14393 以降）または Windows 11
- .NET Framework 4.8。Windows 10 ではバージョン 1903 から含まれており、Windows 11 には最初から入っています。これより前の Windows 10 で入っていない場合は、セットアップ版とアプリがその旨を伝え、Microsoft のダウンロードページへのリンクを示します。
- 64 ビットの Windows。セットアップ版は 32 ビットにはインストールされず、その旨を伝えます。
- 管理者権限。セットアップ版にもアプリにも必要です（`C:\Windows\Installer` を変更できるのは管理者だけです）

Setup、Portable、CLI の各ビルドの選択肢については[ダウンロード](#ダウンロード)をご覧ください。

## ソースからのビルド

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

テストを実行する場合：

```
dotnet test src/InstallerClean.Tests/
```

## 貢献

バグを見つけた、あるいは提案があるという場合は、[Issue を立てる](../../issues)か、[ディスカッション](../../discussions)を始めてください。プルリクエストも歓迎します。送る前に `dotnet test` を実行してください。

アプリ、インストーラー、コマンドライン、そしてこの README は 17 の言語で提供しており、アラビア語の README もあります。アプリとインストーラーとコマンドラインについては、日本語とオランダ語を coolvitto さんと RijckAlex さんが完成した形で寄贈してくださいました。イタリア語は私の機械翻訳を bovirus さんが直して承認したものです。三名ともネイティブスピーカーです。残りは私自身の機械翻訳です。README はどの言語も私自身のものです。かなりの手間をかけましたが完璧ではないでしょうし、ネイティブスピーカーが一つずつ確認できるまで出さずにおくより、このまま出すことにしました。英語とこれらの言語のどれかが分かる方で、改善できそうな点に気づかれたら、[Issue](../../issues/new?template=translation_review.md)、プルリクエスト、[ディスカッション](../../discussions)のいずれでもかまいませんので、ぜひお聞かせください。

## プロジェクトを応援する

InstallerClean で容量が空いて、気前のよい気分でしたら、[少額の寄付](https://nofaff.netlify.app/support)をいただけるととてもありがたいです。アプリの中にも、同じ場所へのリンクになっている ❤️ ボタンがあります。金額はいくらでもありがたく頂戴します。これまでに寄付してくださったみなさん、どうもありがとうございます。とても大きな手間のかかった仕事でしたが、その甲斐があったと思えてうれしいです。

## スター履歴

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="InstallerClean の GitHub のスター数の推移を示す折れ線グラフ" src="docs/star-history-light.svg" width="800" />
</picture>

## ライセンス

[Apache 2.0](LICENSE)

InstallerClean には、ほかのプロジェクトのフォント、アイコン、コードが含まれており、それぞれ独自のライセンスのもとにあります。すべて [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES) に載っています。どのダウンロードにもそのファイルの内容が含まれており、アプリは「InstallerClean について」の画面から表示し、`installerclean-cli --notices` で出力できます。

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). ぜひどうぞ
