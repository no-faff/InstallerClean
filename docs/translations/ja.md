# InstallerClean in 日本語 (Japanese)

The text of InstallerClean's interface and command-line tool in English on the left, with the Japanese translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Japanese can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.ja.resx`](../../src/InstallerClean.Core/Resources/Strings.ja.resx), so do not edit it by hand. The Japanese translation itself lives in [`gen-strings-ja.mjs`](../../scripts/translations/gen-strings-ja.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | 日本語 |
| --- | --- |
| InstallerClean | InstallerClean |
| About | InstallerClean について |
| Files left alone | そのままにしたファイル |
| Unneeded files that are safe to delete | 削除しても安全な不要ファイル |
| The anonymous report | 匿名レポート |
| InstallerClean couldn't read the report. | InstallerClean はレポートを読み取れませんでした。 |
| Third-party notices | サードパーティ通知 |

## Section headings

| English | 日本語 |
| --- | --- |
| PATCHES | パッチ |
| PRODUCT DETAILS | 製品詳細 |
| BACKUP FOLDER | バックアップフォルダー |
| SAY THANKS | 謝意を伝える |

## Buttons and actions

| English | 日本語 |
| --- | --- |
| _About | InstallerClean について(_A) |
| Copy | コピー |
| Cut | 切り取り |
| Paste | 貼り付け |
| Select all | すべて選択 |
| _Browse... | 参照(_B)... |
| _Cancel | キャンセル(_C) |
| Carry on _without it | 待たずに続行(_W) |
| Check for _updates | 更新の確認(_U) |
| _Close | 閉じる(_C) |
| _Close without tipping | 投げ銭せずに閉じる(_C) |
| _Delete permanently | 完全に削除(_D) |
| _Done | 完了(_D) |
| Details | 詳細 |
| _Leave a tip | 投げ銭する(_L) |
| Leave a tip | 投げ銭する |
| _Leave a tip | 投げ銭する(_L) |
| Leave a _star on GitHub | GitHubでスターを付ける(_S) |
| Apache 2.0 licence | Apache 2.0 ライセンス |
| _Move | 移動(_M) |
| Path to folder if you move rather than delete. | 削除ではなく移動する場合のフォルダーのパス。 |
| _Re-scan | 再スキャン(_R) |

## About window

| English | 日本語 |
| --- | --- |
| Guide and FAQ | ガイドとよくある質問 |
| What's new in this version | このバージョンの更新内容 |
| Report a problem | 問題を報告 |
| Third-party notices | サードパーティ通知 |
| Check for updates automatically | 更新を自動的に確認する |

## Field labels

| English | 日本語 |
| --- | --- |
| Reason | 理由 |
| Author | 作成者 |
| Application | アプリケーション |
| Title | タイトル |
| Subject | 件名 |
| Keywords | キーワード |
| Signing certificate | 署名証明書 |
| File size | ファイルサイズ |
| Comment | コメント |
| Product name | 製品名 |
| File | ファイル |
| Size | サイズ |
| Patches | パッチ |
| (unknown) | (不明) |
| (no program) | (プログラムなし) |
| (patches only) | (パッチのみ) |
| missing | 見つかりません |

## Status and progress

| English | 日本語 |
| --- | --- |
| Scanning... | スキャン中... |
| Cancelling... | キャンセル中... |
| Starting scan... | スキャンを開始しています... |
| Asking Windows about installed software... | Windowsにインストール済みソフトウェアについて問い合わせ中... |
| Scanning installer cache folder... | インストーラーキャッシュフォルダーをスキャン中... |
| Checking registry for additional packages... | 追加パッケージがないかレジストリをチェック中... |
| Matching files against installed programs... | ファイルとインストール済みプログラムを照合中... |
| {0} of {1} | {1} 個中 {0} 個 |
| Checking remaining files... | 残りのファイルをチェック中... |
| Waiting for drive {0} to respond... | ドライブ {0} の応答を待機中... |
| Waiting for {0} to respond... | {0} の応答を待機中... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | 以前の移動または削除によるファイルを InstallerClean が戻し終えるのを待機中... |
| Any file InstallerClean can't check without it will be left alone. | InstallerClean がこれなしでは確認できないファイルは、すべてそのままにします。 |
| Scan complete ({0}) | スキャン完了 ({0}) |
| Found {0} {1} you can safely delete. | 安全に削除できる {0} 個の{1}が見つかりました。 |
| Preparing destination folder... | 移動先フォルダーを準備中... |
| Moving unneeded files... | 不要ファイルを移動しています... |
| Deleting unneeded files... | 不要ファイルを削除しています... |
| Waiting for Windows Installer to finish... | Windows Installer の完了を待機中... |
| Waiting for Windows Installer to stop... | Windows Installer の停止を待機中... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | この PC では Windows Installer がまだ実行中です。通常は数分以内に自然に停止し、その後 InstallerClean が続行します。 |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Windows Update が更新プログラムをインストールしている場合は、完了するまでお待ちください。プログラムのセットアップ画面が開いている場合は、セットアップを完了するか、画面を閉じてください。 |
| Or cancel, and try again later. | または、キャンセルして後でもう一度お試しください。 |
| Waiting so far: {0} | これまでの待ち時間: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | 完了していないインストールを待機中です。何もインストールしていない場合は、キャンセルして Windows を再起動してください。 |
| Checking the remaining files again... | 残りのファイルをもう一度チェック中... |
| Move cancelled. {0} of {1} {2} processed. | 移動がキャンセルされました。{1} 個中 {0} 個の{2}を処理しました。 |
| Delete cancelled. {0} of {1} {2} processed. | 削除がキャンセルされました。{1} 個中 {0} 個の{2}を処理しました。 |
| {0}. Details are in {1}. | {0}。詳細は{1}をご覧ください。 |
| {0}. The crash log could not be written. | {0}。クラッシュログを書き込めませんでした。 |
| {0}. Details are in {1}. | {0}。詳細は{1}をご覧ください。 |
| {0}. The crash log could not be written. | {0}。クラッシュログを書き込めませんでした。 |
| Access denied. Windows refused the scan. | アクセスが拒否されました。Windows がスキャンを拒否しました。 |
| Scan stopped. | スキャンを中止しました。 |
| Scan cancelled. | スキャンがキャンセルされました。 |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | 今回は保存済みの設定を InstallerClean が読み取れなかったため、バックアップフォルダーなどの選択内容が表示されていません。InstallerClean を閉じてもう一度開くと、元に戻ります。 |
| Ready | 準備完了 |
| Scan failed ({0}). Details in {1}. | スキャンに失敗しました ({0})。詳細は {1} をご覧ください。 |
| Scan failed ({0}). The crash log could not be written. | スキャンに失敗しました ({0})。クラッシュログを書き込めませんでした。 |

## Main screen text

| English | 日本語 |
| --- | --- |
| Any unneeded files below are safe to delete. | 下にある不要ファイルはいずれも安全に削除できます。 |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | これらは {InstallerFolder} にあります。InstallerClean はインストール済みのすべてのプログラムについて Windows に問い合わせます。どのプログラムもそのファイルを自分のものだと示さない場合({0})、または新しいパッチが置き換えていてどのプログラムもそこへ戻れない場合({1})に、そのファイルが削除しても安全なファイルとして一覧に載ります。 |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | 選んだバックアップフォルダーへ移動し、プログラムがこれまでどおり更新およびアンインストールできると納得できたら、そのフォルダーを削除してください。{InstallerFolder} に戻せばすべて元どおりになります。または、今すぐ完全に削除することもできます。 |
| Nothing scanned yet. | まだ何もスキャンしていません。 |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | 「再スキャン」を押すと、{InstallerFolder} を調べて、どのプログラムも必要としなくなったインストーラーファイルを探します。 |
| Nothing to show until the next scan. | 次のスキャンまで表示するものはありません。 |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | 移動または削除の後に行うスキャンが完了しなかったため、表示できる一覧がありません。「再スキャン」を押して、{InstallerFolder} をもう一度スキャンしてください。 |
| What stopped it is recorded in {0}. | 中断した原因は {0} に記録されています。 |
| These files can't be cleaned up right now. | これらのファイルは今はクリーンアップできません。 |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | 現在、Windows Update やインストール中またはアンインストール中のプログラムなど、何かが Windows Installer を使用しています。その間は移動と削除が一時停止し、InstallerClean は処理が終わるまで {InstallerFolder} に触れません。その後、再スキャンすれば、どちらも使えるようになります。 |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えていないため、移動と削除は一時停止し、InstallerClean は {InstallerFolder} に触れません。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。それでも Windows が拒否する場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean は Windows Installer が処理中かどうかを確認できなかったため、移動と削除は一時停止し、InstallerClean は {InstallerFolder} に触れません。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。それでも確認できない場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | Windows がエラーを返したため、InstallerClean は Windows Installer が処理中かどうかを確認できませんでした: {0}(エラー {1})。移動と削除は一時停止し、InstallerClean は {InstallerFolder} に触れません。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。それでも確認できない場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer がまだ実行中です。プログラムのインストール、更新、アンインストールの後の数分間や、インストーラーのウィンドウが開いたままの間は、このように実行されます。停止するまで、InstallerClean は何も移動または削除しません。開いているインストーラーがあれば閉じ、数分待ってから「再スキャン」を押してください。 |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Windows Installer による以前のインストールが完了していないため、移動と削除は一時停止し、InstallerClean は {InstallerFolder} に触れません。Windows を再起動してください。再起動を待っているインストールは再起動後に続行され、InstallerClean は次回の起動時にもう一度確認します。このメッセージが再び表示される場合は、インストールまたはアンインストール中だったプログラムのセットアップをもう一度実行してください。Windows Installer から、完了しなかったインストールによる変更を取り消すかどうかの確認が表示されます。 |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows には、次回の再起動時に行われる {InstallerFolder} への変更が保留されているため、移動と削除は一時停止しています。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows には次回の再起動時に行われるファイルの変更が保留されており、InstallerClean にはそれがどのファイルに影響するのか分からないため、{InstallerFolder} 内のファイルでないとは言い切れません。移動と削除は一時停止しています。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean は {InstallerFolder} に触れる前に確認する Windows 設定の一つを読み取れなかったため、Windows Installer が処理中か、再起動を待っている処理があるかを判断できません。移動と削除は一時停止しています。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。それでも設定を読み取れない場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer に完了していない処理があるため、移動と削除は一時停止し、InstallerClean は {InstallerFolder} に触れません。それが解消したら再スキャンすれば、どちらも使えるようになります。 |
| Select a file to view details. | ファイルを選択して詳細を表示します。 |
| Select a product to view details. | 製品を選択して詳細を表示します。 |
| No metadata available. | メタデータはありません。 |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | このインストーラーファイルが見つかりません。今すぐ困ることはなく、そのファイルが属するプログラムを更新またはアンインストールしようとする日まで問題は起きません。その際、Windows がこのファイルを探しても見つからないため、処理が失敗することがあります。<br><br>元に戻すには、今お使いのバージョンのインストーラーが必要です。プログラムの提供元から入手し、既存のインストールに上書きして実行してください。新しいバージョンでは代用できません。新しいバージョンはまず今のものを削除する必要があり、その手順こそがこのファイルを必要とするからです。先にアンインストールする方法も、同じ理由でうまくいきません。これでファイルが復元され、設定はそのまま残るはずですが、Microsoft が保証しているわけではありません。 |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README には、[このフォルダー]について、Microsoft自身の言葉で説明されており、ファイルの回復方法も記載されています。 |
| (none) | (なし) |

## Reasons a file is unneeded

| English | 日本語 |
| --- | --- |
| Orphaned | 孤立 |
| Superseded | 置換済み |
| Obsoleted | 廃止 |

## Completion screen

| English | 日本語 |
| --- | --- |
| All clean | すべてクリーン |
| Nothing to clean up in {InstallerFolder} | {InstallerFolder} にクリーンアップするものはありません |
| Scanned {0} {1} in {2} | {0} 個の{1}を{2}でスキャンしました |
| No files can be deleted | 削除できるファイルはありません |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | 1 個のファイル({2})は、スキャン開始後に変更されたと Windows が示しているため、そのままにしました。何かのインストールや更新が行われていた場合は、それが終わってからもう一度スキャンしてください。 |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} 個の{1}({2})は、スキャン開始後に変更されたと Windows が示しているため、そのままにしました。何かのインストールや更新が行われていた場合は、それが終わってからもう一度スキャンしてください。 |
| Delete that folder when you're satisfied all is well. | 問題ないと納得できたら、そのフォルダーを削除してください。 |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | 問題ないと納得できたら、そのフォルダーを削除してください。削除するまで空き容量は実際には戻りません。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | InstallerClean がバックアップフォルダーに残した、インストーラーファイルの余分なコピーは削除してかまいません: {0}<br>ファイル本体は移動されておらず、{InstallerFolder} にそのまま残っています。Windows は InstallerClean がコピーを削除することを許可しませんでした。 |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | InstallerClean がバックアップフォルダーに残した、インストーラーファイルの余分なコピーは削除してかまいません: {0}<br>ファイル本体はいずれも移動されておらず、{InstallerFolder} にそのまま残っています。Windows は InstallerClean がこれらのコピーを削除することを許可しませんでした。 |
| {0} freed | {0} 解放 |
| {0} moved | {0} 移動 |
| Nothing was moved | 何も移動されませんでした |
| Nothing was deleted | 何も削除されませんでした |
| {0} file could not be moved. | {0} 個のファイルを移動できませんでした。 |
| {0} files could not be moved. | {0} 個のファイルを移動できませんでした。 |
| {0} file could not be deleted. | {0} 個のファイルを削除できませんでした。 |
| {0} files could not be deleted. | {0} 個のファイルを削除できませんでした。 |
| {0} {1} moved to: {2} | {0} 個の{1}を次の場所に移動しました：{2} |
| {0} {1} moved to: {2} | {0} 個の{1}を次の場所に移動しました：{2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} 件のファイルをそのままにしました。スキャンでは削除しても安全なファイルとして一覧に表示されましたが、移動または削除の直前の最終チェックではそれを確認できませんでした。 |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0} 件のファイルをそのままにしました。スキャンでは削除しても安全なファイルとして一覧に表示されましたが、移動または削除の直前の最終チェックではそれを確認できませんでした。 |
| Moved {0} of {1} {2} to {3} before you cancelled. | キャンセルするまでに、{1} 個中 {0} 個の{2}を {3} へ移動しました。 |
| Permanently deleted {0} of {1} {2} before you cancelled. | キャンセルするまでに、{1} 個中 {0} 個の{2}を完全に削除しました。 |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | 元に戻すのは簡単です。{InstallerFolder} に戻せば、すべて元どおりになります。 |
| {0} {1} permanently deleted | {0} 個の{1}を完全に削除しました |
| {0} {1} permanently deleted | {0} 個の{1}を完全に削除しました |
| Any tip is much appreciated | どんな額の投げ銭でもありがたく思います |
| Send _anonymous report | 匿名レポートを送信(_A) |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | これは、この PC の最初のレポートに続くフォローアップレポートです。最初の実行では、Windows Installer が処理中だったか、再起動待ちの作業があった可能性があるため、一部のファイルをそのままにせざるを得ませんでした。このレポートは今日の実行がどうなったかを示すもので、それらのファイルを今回は整理できたかどうかを私が確認できます。 |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | レポートは、あなたの結果を GitHub の[このグラフ]に追加します。このグラフには、InstallerClean でどれだけの容量が取り戻されているかが示されています。また、バグを見つけるのに役立つ、次の技術情報も含まれます： |
| How much space was freed, and how many files were moved or deleted | 解放された容量と、移動または削除されたファイルの数 |
| How long the scan took, and how long a Move or Delete took and whether it finished | スキャンにかかった時間、移動または削除にかかった時間と、それが完了したかどうか |
| How many files were left alone, and why | そのままにしたファイルの数とその理由 |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | お使いの Windows の種類と設定されている言語、そして実行した InstallerClean のバージョン |
| Anything that went wrong | うまくいかなかったこと |
| How many files your first run left alone, and why (only in a rare follow-up report) | 最初の実行でそのままにしたファイルの数とその理由 (まれにあるフォローアップレポートのみ) |
| A random code made for this report, so that it's only counted once if it's sent more than once | 複数回送信されても 1 回だけ数えられるよう、このレポート用に作られるランダムなコード |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | そのコードを除き、これらはいずれも数値かラベルです。レポートには、あなた自身、あなたの PC、ファイル、プログラムを特定するものは一切含まれず、私があなたの IP アドレスを見ることもありません。 |
| See exactly what's sent | 送信される内容をそのまま見る |

## Summaries and counts

| English | 日本語 |
| --- | --- |
| {0} file left alone | {0} 個のファイルをそのままにしました |
| {0} files left alone | {0} 個のファイルをそのままにしました |
| {0} unneeded file to clean up | クリーンアップ対象の不要ファイルが {0} 個 |
| {0} unneeded files to clean up | クリーンアップ対象の不要ファイルが {0} 個 |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows には、{InstallerFolder} にない {0} 件のファイルの記録があります: {1}。普段の使用では問題ありませんが、そのプログラムの更新やアンインストールが失敗することがあります。対処方法は「詳細」を開いてください。 |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows には、{InstallerFolder} にない {0} 件のファイルの記録があります: {1}。普段の使用では問題ありませんが、それらのプログラムの更新やアンインストールが失敗することがあります。対処方法は「詳細」を開いてください。 |
| {0} other program | 他に {0} 個のプログラム |
| {0} other programs | 他に {0} 個のプログラム |
| {0} file with no program named in the records | 登録情報にプログラム名がない {0} 個のファイル |
| {0} files with no program named in the records | 登録情報にプログラム名がない {0} 個のファイル |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean はドライブ {0} の待機をやめたため、そのドライブなしでは確認できないファイルをそのままにしました。正常に応答するようになったら、「再スキャン」を押してください。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean は {0} の待機をやめたため、その場所なしでは確認できないファイルをそのままにしました。正常に応答するようになったら、「再スキャン」を押してください。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean は複数のドライブまたは共有 ({0}) の待機をやめたため、それらなしでは確認できないファイルをそのままにしました。正常に応答するようになったら、「再スキャン」を押してください。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | スキャン開始時に、Windows Installer は Windows Update やインストール中またはアンインストール中のプログラムなどの処理中だったため、InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。それが終わったら「再スキャン」を押してください。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | スキャン開始時に、Windows Installer による以前のインストールが完了していなかったため、InstallerClean はそのインストールが完了するまで確認できないファイルをそのままにしました。Windows を再起動してください。再起動を待っているインストールは再起動後に続行され、InstallerClean は次回の起動時にもう一度確認します。このメッセージが再び表示される場合は、インストールまたはアンインストール中だったプログラムのセットアップをもう一度実行してください。Windows Installer から、完了しなかったインストールによる変更を取り消すかどうかの確認が表示されます。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、Windows には次回の再起動時に行われる {InstallerFolder} への変更が保留されていたため、InstallerClean はその変更が行われるまで確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、Windows には次回の再起動時に行われるファイルの変更が保留されており、InstallerClean にはそれがどのファイルに影響するのか分からなかったため、その変更が行われるまで確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えなかったため、InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、InstallerClean は確認対象の Windows 設定を読み取れなかったため、Windows Installer が処理中か、再起動を待っている処理があるかを判断できませんでした。InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、InstallerClean は Windows Installer が処理中かどうかを確認できなかったため、Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | スキャン開始時に、InstallerClean は Windows Installer が処理中かどうかを確認できませんでした。Windows がエラーを返しました: {0}(エラー {1})。InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してください。InstallerClean は次回の起動時にもう一度確認します。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | スキャン開始時に、Windows Installer に完了していない処理があったため、InstallerClean はその処理が終わるまで確認できないファイルをそのままにしました。それが終わったら「再スキャン」を押してください。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | スキャン中にこの PC の時計が戻ったか遅れたため、InstallerClean は追加または変更されたばかりかどうか判断できなかったファイルをそのままにしました。「再スキャン」を押してください。 |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean はこのインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}<br>InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこのファイルを必要とする可能性があります。<br>このファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびにこのファイルを戻そうとします。 |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean はこれらのインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}<br>InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこれらのファイルがそこに残されました。Windows Installer がプログラムの修復、変更、アンインストールのために、まだこれらのファイルを必要とする可能性があります。<br>これらのファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびにこれらのファイルを戻そうとします。 |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean は、以前の移動または削除で {InstallerFolder} 内の一時フォルダーに移しておかれたインストーラーファイルを戻す作業を完了できませんでした。スキャンのたびに再試行します。 |
| {0} of {1} {2} | {2} {1} 個中 {0} 個 |
| {0} unneeded {1} ({2}) | {0} 個の不要な{1} ({2}) |
| {0} file left alone ({1}) | {0} 個のファイルをそのままにしました ({1}) |
| {0} files left alone ({1}) | {0} 個のファイルをそのままにしました ({1}) |
| {0} missing | {0} 件が見つかりません |
| {0} missing | {0} 件が見つかりません |

## Confirmation dialogs

| English | 日本語 |
| --- | --- |
| Move {0} {1} ({2})? | {0} 個の{1} ({2})を移動しますか？ |
| This file will be moved to: | このファイルの移動先: |
| These files will be moved to: | これらのファイルの移動先: |
| Delete {0} {1} ({2})? | {0} 個の{1} ({2})を削除しますか？ |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | このファイルは完全に削除されます。安全な操作ですが、バックアップが欲しい場合は代わりに「移動」を使ってください。 |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | これらのファイルは完全に削除されます。安全な操作ですが、バックアップが欲しい場合は代わりに「移動」を使ってください。 |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | そのフォルダーは同じドライブにあるため、削除するまで容量は戻りません。すぐに容量が必要な場合は、別のドライブのフォルダーを選んでください。 |

## Error messages

| English | 日本語 |
| --- | --- |
| This is also recorded in {0}. | これは {0} にも記録されます。 |
| Access denied | アクセスが拒否されました |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows が InstallerClean のアクセスを拒否したため、処理を中止しました。何も削除していません。<br><br>InstallerClean はすでに管理者として実行されていたため、同じように起動し直しても解決しません。Windows は何がアクセスを拒否したのかそれ以上説明しないため、具体的に試せることはありません。 |
| InstallerClean stopped | InstallerClean は中止しました |
| Scan failed | スキャンに失敗しました |
| Nothing has been removed. | 何も削除していません。 |
| No file has been listed as safe to delete and nothing has been removed. | 削除しても安全なファイルとして一覧に表示されたものはなく、何も取り除かれていません。 |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | この PC の Windows Installer の登録情報の一部を読み取れなかったため、InstallerClean は {InstallerFolder} 内のどのファイルがまだ必要かを判断できず、中止しました。 |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer が InstallerClean にインストール済みの一覧表示を許可しませんでした。InstallerClean はすでに管理者として実行されていたため、管理者として実行し直しても何も変わりません。この一覧がなければ、キャッシュされたどのファイルがまだ必要なのかを安全に判断する方法はないため、InstallerClean は中止しました。 |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer は InstallerClean に、読み取り可能なインストール済みプログラムの一覧を渡せませんでした。{1} 個の{2}を読み取ったのち、項目が 1 件読み取り不能で返されました (エラーコード{0})。一部しか読めていない一覧を使うのではなく、InstallerClean は中止しました。 |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer がインストール済みプログラムの一覧の終わりを最後まで知らせませんでした。InstallerClean は {2} 個の{3}を読み取ったのち、{0} 件で打ち切りました (最後のエラーコード{1})。終わりのない一覧は信頼できないため、InstallerClean は中止しました。 |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer がひとつのプログラムのパッチ一覧の終わりを最後まで知らせませんでした。InstallerClean は {2} 個の{3}を読み取ったのち、{0} 件で打ち切りました (最後のエラーコード{1})。終わりのない一覧は信頼できないため、InstallerClean は中止しました。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean は Windows Installer の登録情報を {InstallerFolder} の内容と突き合わせられませんでした。登録情報が指しているもののほとんどがそこになく、そこにあるもののほとんどがどの登録情報にも名指しされていないため、どのファイルについても不要であることを示せませんでした。 |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean は Windows Installer の登録情報を {InstallerFolder} の内容と突き合わせられませんでした。フォルダーにはファイルがありますが、その中のどれかを指す登録情報が一つもないため、どのファイルについても不要であることを示せませんでした。 |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean はこの PC の {InstallerFolder} をスキャンできません。Windows はこのフォルダーの場所を {0} と報告しており、InstallerClean がスキャンするのは、Windows がそのフォルダー自身のパスで報告する Installer フォルダーだけです。 |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows は {InstallerFolder} がこの PC に存在しないと報告しているため、InstallerClean は処理を中止しました。 |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | InstallerClean が {InstallerFolder} 内のファイルを一覧にしようとしたときに Windows がエラーを報告したため、完全な一覧を得られず、処理を中止しました。 |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean は、何がまだ必要かを確かめられるだけの Windows Installer の登録情報を読み取れませんでした。インストール済みプログラムの一覧が不足した状態で返され、同じ登録情報をレジストリから直接読み取る方法でもエラーが発生しました。あるファイルを指し示す登録情報が読み取れなかったものの一つだったというだけで、そのファイルが孤立しているように見えてしまうことがあるため、InstallerClean は中止しました。 |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean は {InstallerFolder} の実際のパスを Windows に解決させられなかったため、どのファイルについてもその中にあることを示せず、削除しても安全なファイルとして一覧に表示されたものもありません。今回のスキャンで何も見つからなかったのは、フォルダーがきれいだからではなく、その確認が失敗したためです。 |
| Invalid destination | 無効な移動先 |
| Move stopped | 移動を停止しました |
| Delete stopped | 削除を停止しました |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | ファイルを確認している間に Windows Installer の登録情報が変わり続けたため、InstallerClean は停止しました。これはプログラムのインストール中や更新中に起こります。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。 |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | Windows Installer が登録情報を保存しているレジストリキーの監視を Windows が許可しなかったため、InstallerClean は停止しました。そのため、作業中に登録情報が変わったかどうかを判断できません。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。 |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean は {InstallerFolder} 内に必要なフォルダーを作成できなかったため (Windows エラー {0})、何も移動または削除しませんでした。もう一度お試しください。何度も起こる場合は、お手数ですが「InstallerClean について」の「問題を報告」から、エラー番号を添えてお知らせください。 |
| Couldn't use that backup folder | そのバックアップフォルダーは使えませんでした |
| Move failed | 移動に失敗しました |
| Delete failed | 削除に失敗しました |
| Setting not saved | 設定の保存に失敗しました |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | 変更を保存できませんでした。次回の起動時に、InstallerClean は以前の設定に戻ります。 |
| The language wasn't changed, because InstallerClean couldn't save the setting. | InstallerClean が設定を保存できなかったため、言語は変更されませんでした。 |
| The destination cannot be inside the Windows Installer folder. | 移動先を Windows Installer フォルダー内にすることはできません。 |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 移動先 {0} は Windows のシステムフォルダー配下に解決されます。%SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)%、%ProgramData% の外にあるパスを選んでください。 |
| Not enough space | 空き容量が不足しています |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | {0} に十分な空きがありません<br><br>必要：{1}<br>利用可能：{2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | {0} に書き込む権限がありません。<br>ユーザープロファイル内または自分が所有するドライブ上のフォルダーを試してください。 |
| The path {0} is too long for Windows. Pick a shorter path. | パス{0} は Windows にとって長すぎます。より短いパスを選択してください。 |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | フォルダー {0} が存在せず、作成できませんでした。ドライブ文字またはネットワークパスを確認してください。 |
| Windows cannot write to {0}.<br>Details in {1}. | Windows は {0} に書き込めません。<br>詳細は{1}をご覧ください。 |
| Windows cannot write to {0}. The crash log could not be written. | Windows は {0} に書き込めません。クラッシュログを書き込めませんでした。 |
| Cannot write to {0}.<br>Details in {1}. | {0} に書き込めません。<br>詳細は{1}をご覧ください。 |
| Cannot write to {0}. The crash log could not be written. | {0} に書き込めません。クラッシュログを書き込めませんでした。 |
| File no longer exists. | ファイルはもう存在しません。 |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | 以前に作成したコピーをバックアップフォルダーから削除することを Windows が許可しなかったため、InstallerClean はこのファイルを移動できませんでした。 |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | 以前に作成したコピーをバックアップフォルダーから削除することを Windows が許可しなかったため、InstallerClean はこれらのファイルを移動できませんでした。 |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | このファイルは InstallerClean が手を付けない特殊な方法で保存されているため、そのままにしてあります。 |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | これらのファイルは InstallerClean が手を付けない特殊な方法で保存されているため、そのままにしてあります。 |
| This file is not directly inside the Windows Installer folder, so it was left alone. | このファイルは Windows Installer フォルダーの直下にないため、そのままにしてあります。 |
| These files are not directly inside the Windows Installer folder, so they were left alone. | これらのファイルは Windows Installer フォルダーの直下にないため、そのままにしてあります。 |
| Windows refused InstallerClean access, so this file was left in place. | Windows が InstallerClean のアクセスを拒否したため、このファイルはそのままにしてあります。 |
| Windows refused InstallerClean access, so these files were left in place. | Windows が InstallerClean のアクセスを拒否したため、これらのファイルはそのままにしてあります。 |
| Another program is using this file, so it was left in place. Try again later. | 別のプログラムがこのファイルを使用しているため、そのままにしてあります。後でもう一度お試しください。 |
| Another program is using these files, so they were left in place. Try again later. | 別のプログラムがこれらのファイルを使用しているため、そのままにしてあります。後でもう一度お試しください。 |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | InstallerClean の処理中にこのファイルが何度も変化したため、そのままにしてあります。後でもう一度お試しください。 |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | InstallerClean の処理中にこれらのファイルが何度も変化したため、そのままにしてあります。後でもう一度お試しください。 |
| Reading or writing this file failed, so it was left in place. | このファイルの読み取りまたは書き込みに失敗したため、そのままにしてあります。 |
| Reading or writing these files failed, so they were left in place. | これらのファイルの読み取りまたは書き込みに失敗したため、そのままにしてあります。 |
| Something unexpected went wrong with this file, so it was left in place. | このファイルで予期しない問題が発生したため、そのままにしてあります。 |
| Something unexpected went wrong with these files, so they were left in place. | これらのファイルで予期しない問題が発生したため、そのままにしてあります。 |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean は最終確認のためにこのファイルを移しておきましたが、Windows がファイルを元の場所に戻すことを許可しませんでした。ファイルは {0} にあります。次回のスキャンで再試行します。 |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Windows Installerフォルダー内へのファイル移動を拒否します (移動先：{0})。 |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | バックアップフォルダーは、ドライブ文字またはネットワーク共有で始まる、フォルダーへの完全なパスである必要があります(例：D:\Backup、または \\server\backup)。InstallerClean はこれを使えません：{0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean はバックアップフォルダーを確認できなくなったため、停止しました。{0} を確認してから、再スキャンしてもう一度お試しください。 |
| Cannot write to {0}. | {0} に書き込めません。 |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | {0} にはファイルを保存できますが、もう一度開くことはできないため、InstallerClean はそこへファイルを移動しません。 |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} はリンクを経由して {1} に至りますが、現時点では Windows が InstallerClean によるこのようなリンクの使用を許可していません。代わりに {1} をバックアップフォルダーとして選んでください。 |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} はリンクを経由していますが、現時点では Windows が InstallerClean によるこのようなリンクの使用を許可していません。InstallerClean を閉じてもう一度開き、フォルダーを選び直すか、リンクの先にないフォルダーを選んでください。 |
| A file called '{0}' is already in the backup folder. | '{0}' という名前のファイルはすでにバックアップフォルダーにあります。 |

## Update check

| English | 日本語 |
| --- | --- |
| Check for updates | 更新の確認 |
| Checking... | 確認中... |
| Up to date. | 最新です。 |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} が利用可能です。お使いのバージョンは {1} です。 |
| It's strongly recommended to use the latest version. | 最新バージョンの使用を強くおすすめします。 |
| Download it from GitHub | GitHub からダウンロード |
| Download .NET Framework 4.8 from Microsoft | Microsoft から .NET Framework 4.8 をダウンロード |
| Update now | 今すぐ更新 |
| InstallerClean will close, update, then open and scan again. | InstallerClean を閉じて更新し、再び開いて再スキャンします。 |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | このコピーは Scoop でインストールされています。更新するには、InstallerClean を閉じてから次を実行してください： |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | このコピーは Scoop ですべてのユーザー向けにインストールされています。更新するには、InstallerClean を閉じ、管理者としてターミナルを開いて、次を実行してください： |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | このバージョンには .NET Framework 4.8 が必要です。Microsoft からインストールして PC を再起動し、InstallerClean を開いて更新してください。 |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0} は自動ではインストールできません。 |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean は自身のセットアップでインストールされたかどうかを判断できないため、自身を更新できません。 |
| Copied | コピー済み |
| Couldn't copy it. Select the command and copy it yourself. | コピーできませんでした。コマンドを選択して手動でコピーしてください。 |
| _Continue without updating | 更新せずに続行(_C) |
| Downloading InstallerClean {0}... | InstallerClean {0} をダウンロード中... |
| Checking the download... | ダウンロードしたファイルを確認中... |
| The update couldn't be downloaded. | 更新をダウンロードできませんでした。 |
| The update couldn't be installed. | 更新をインストールできませんでした。 |
| What's new | 更新内容 |
| Couldn't reach GitHub. Check your internet connection and try again. | GitHub に到達できませんでした。インターネット接続を確認して再試行してください。 |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | 更新の確認で、GitHub のリリースページではなくエラーを受け取りました。後でもう一度試すか、ブラウザーで[リリースページ]を開いてください。 |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | 更新の確認で、GitHub の応答からどのバージョンが最新かを判断できませんでした。後でもう一度試すか、ブラウザーで[リリースページ]を開いてください。 |
| The check timed out. Your connection to GitHub may be slow; try again. | 確認がタイムアウトしました。GitHub への接続が遅い可能性があります。再試行してください。 |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | 不明な理由で確認に失敗しました。報告が必要な場合は詳細が {0} にあります。 |
| The check failed for an unknown reason. The crash log could not be written. | 確認が不明な理由で失敗しました。クラッシュログを書き込めませんでした。 |

## Opening links in your browser

| English | 日本語 |
| --- | --- |
| Couldn't open your browser | ブラウザを開けませんでした |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | リンクはクリップボードにあります。ご自身で貼り付けてください：<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean はリンクをクリップボードにコピーすることもできませんでした。こちらです：<br><br>{0} |

## Startup and crashes

| English | 日本語 |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | 既に実行中です。 |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | 予期しないエラーが発生し、InstallerClean を終了する必要があります。<br><br>{0}<br><br>詳細は以下に書き込まれました：<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | 予期しないエラーが発生し、InstallerClean を終了する必要があります。<br><br>{0}<br><br>クラッシュログを書き込めませんでした。 |
| Startup error | 起動エラー |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean の隣に {0} というファイルがあり、InstallerClean にはそのようなファイルが付属していないため、起動できません。そのファイルを削除してから、InstallerClean をもう一度起動してください。<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean には Windows 10 バージョン 1607 以降、または Windows 11 が必要です。 |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean には .NET Framework 4.8 が必要です。Microsoft からインストールして PC を再起動し、InstallerClean をもう一度開いてください。 |
| Failed to start ({0}). Details written to:<br>{1} | 起動に失敗しました ({0})。詳細は以下に書き込まれました：<br>{1} |
| Failed to start ({0}). The crash log could not be written. | 起動に失敗しました ({0})。クラッシュログを書き込めませんでした。 |
| Administrator rights needed | 管理者権限が必要です |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean がこの PC にインストールされているすべてのプログラムを確認するには管理者権限が必要ですが、管理者として実行されていないため、スキャンしません。何も変更していません。<br><br>InstallerClean を管理者としてもう一度実行してください。 |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log には InstallerClean の未処理例外が記録されます。<br># 昇格した状態では、フレームワークの例外メッセージに実行中セッションの<br># ファイルパスが含まれることがあります(Windows Installer のクエリが<br># 列挙した他のユーザーのプロファイルを含む)。更新確認や結果ログの送信で<br># のネットワーク障害メッセージには、宛先 URL や解決された IP アドレス・<br># プロキシアドレスが含まれることがあります。読み取れない Windows<br># Installer の登録情報に関する項目には、Windows アカウントの SID<br># (S-1-5-21-...) やインストール済みソフトウェアの製品コードが含まれる<br># ことがあります。<br># このファイルを公開のバグ報告に添付する前に、三種類すべてを削除して<br># ください。<br> |

## Tooltips (hover text)

| English | 日本語 |
| --- | --- |
| Any tip is much appreciated | どんな額の投げ銭でもありがたく思います |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | キャンセルが要求されました。InstallerClean は現在のステップが停止可能なポイントに達するのを待っています。大量の I/O または MSI データベース呼び出し中は数秒かかることがあります。 |
| Close | 閉じる |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | 膨大な手間がかかっているので、本当は InstallerClean を有料にすべきなのですが、できるだけ多くの人の役に立つよう無料のままにしたいと思っています。ご寄付をいただけると報われますし、とてもありがたく思います。 |
| A star helps other people find it | スターを付けると、InstallerClean を見つけてもらいやすくなります |
| Minimise | 最小化 |
| Move the unneeded files to the backup folder | 不要ファイルをバックアップフォルダーへ移します |
| Move the unneeded files to a backup folder. You'll choose it next. | 不要ファイルをバックアップフォルダーへ移します。フォルダーはこの後で選びます。 |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | 不要ファイルをバックアップフォルダーへ移します。同じドライブ上にあるため、そのフォルダーを削除するまで空き容量は戻りません。 |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | 不要ファイルを完全に削除します。問題ないか自分で確かめたい場合は、代わりに「移動」を使ってください。 |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | 埋め込まれた Authenticode 証明書のサブジェクト名です。チェーン検証はされていません。 |
| Change language. The program will restart. | 言語を変更します。プログラムが再起動します。 |

## Screen reader labels

| English | 日本語 |
| --- | --- |
| Leave a tip | 投げ銭する |
| Leave a tip | 投げ銭する |
| Leave a tip | 投げ銭する |
| Cancel operation | 操作をキャンセル |
| Cancel scan | スキャンをキャンセル |
| Cancel startup scan | 起動時スキャンをキャンセル |
| Carry on without it, drive {0} | 待たずに続行、ドライブ {0} |
| Carry on without it, {0} | 待たずに続行、{0} |
| Close | 閉じる |
| Close window | ウィンドウを閉じる |
| Close result and return to main window | 結果を閉じてメインウィンドウに戻る |
| Leave a star on github | github でスターを付ける |
| Minimise | 最小化 |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | 完全に削除すると不要ファイルが取り除かれます。キャンセルすると何も削除せずに閉じます。 |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | 移動を実行すると不要ファイルが選択した移動先フォルダーに移動されます。キャンセルはそのままの場所に残します。 |
| Say thanks | 謝意を伝える |
| Check for updates | 更新の確認 |
| Checks github's releases page for a newer version. | github のリリースページで新しいバージョンがあるかどうかを確認します。 |
| Opens the readme on github in your browser. | ブラウザで github の readme を開きます。 |
| Opens this version's release page on github in your browser. | ブラウザで github のこのバージョンのリリースページを開きます。 |
| Opens the issue tracker on github.com in your browser. | ブラウザで github.com の Issue トラッカーを開きます。 |
| Shows the licences of the fonts, icons and code InstallerClean includes. | InstallerClean に含まれるフォント、アイコン、コードのライセンスを表示します。 |
| If ticked, InstallerClean checks github for a newer version when you run it. | チェックを入れると、InstallerClean は起動時に github で新しいバージョンを確認します。 |
| Download it from github | github からダウンロード |
| Opens InstallerClean's releases on github in your browser, newest first. | ブラウザで github の InstallerClean のリリース一覧を新しい順に開きます。 |
| Download .NET Framework 4.8 from Microsoft | Microsoft から .NET Framework 4.8 をダウンロード |
| Copy the command | コマンドをコピー |
| Scoop's update command | Scoop の更新コマンド |
| Opens the licence file on github.com in your browser. | ブラウザで github.com のライセンスファイルを開きます。 |
| Backup folder | バックアップフォルダー |
| Patches | パッチ |
| Product details | 製品詳細 |
| Backup folder | バックアップフォルダー |
| Operation progress | 操作の進捗 |
| Scan {InstallerFolder} again | {InstallerFolder} を再スキャン |
| Scanning progress | スキャンの進捗 |
| Startup scan progress | 起動時スキャンの進捗 |
| Details, unneeded files | 詳細、不要ファイル |
| Available for cleanup. | クリーンアップ可能です。 |
| Details, files left alone | 詳細、そのままにしたファイル |
| Read-only inventory. | 読み取り専用のインベントリです。 |
| Sorted by {0}, ascending | {0}で昇順にソート |
| Sorted by {0}, descending | {0}で降順にソート |
| Scan results | スキャン結果 |
| Result details | 結果の詳細 |
| File details | ファイルの詳細 |
| Product details | 製品の詳細 |
| Dialog text | ダイアログテキスト |
| Waiting for a drive or share | ドライブまたは共有を待機中 |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | 処理できなかったファイル |
| Explains this folder, and how to recover a file, in the README | このフォルダーとファイルの回復方法を README で説明しています |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Alt+{1} キーを押すと、待たずに続行します。{2} |
| What the report holds | レポートの内容 |
| What the report holds | レポートの内容 |
| Change language | 言語を変更 |
| The program will restart. | プログラムが再起動します。 |

## File picker

| English | 日本語 |
| --- | --- |
| Choose destination folder for moved files | 移動ファイルの移動先フォルダーを選択 |

## Version

| English | 日本語 |
| --- | --- |
| Version {0} | バージョン {0} |

## Word forms (singular and plural)

| English | 日本語 |
| --- | --- |
| file | ファイル |
| files | ファイル |
| error | エラー |
| errors | エラー |
| package | パッケージ |
| packages | パッケージ |
| product | 製品 |
| products | 製品 |
| patch | パッチ |
| patches | パッチ |

## Sizes and times

| English | 日本語 |
| --- | --- |
| ,  | 、 |
| drive {0} | ドライブ {0} |
| .  | 。 |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | 1秒未満 |
| {0:F1} seconds | {0:F1}秒 |

## Command-line tool (installerclean-cli)

| English | 日本語 |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | {0} をバックアップフォルダーとして使用できません。このフォルダーはリンクを経由して {1} に至りますが、現時点では Windows が InstallerClean によるそのリンクの使用を許可していません。代わりに {1} を使用してください。 |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | {0} をバックアップフォルダーとして使用できません。このフォルダーはリンクを経由していますが、現時点では Windows が InstallerClean によるそのリンクの使用を許可していません。InstallerClean をもう一度実行するか、リンクの先にないフォルダーを使用してください。 |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean には .NET Framework 4.8 が必要です。Microsoft からインストールして PC を再起動し、InstallerClean をもう一度実行してください。 |
| Error: unknown argument '{0}' | エラー：不明な引数 '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | エラー：予期しない余分な引数 '{0}' があります。移動先フォルダーにスペースが含まれる場合は、パス全体を引用符で囲んでください：/m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | エラー：予期しない余分な引数 '{0}'。/s と /d は他の引数を取らず、1 回の実行で使えるフラグは 1 つだけです。 |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | エラー：予期しない追加の引数 '{0}' があります。/putback はこれ以上の引数を受け付けません。 |
| Cancelling... | キャンセル中... |
| Cancelled. | キャンセルされました。 |
| Error: unexpected failure ({0}). Details written to {1}. | エラー：予期しない障害 ({0})。詳細を {1} に書き込みました。 |
| Error: unexpected failure ({0}). The crash log could not be written. | エラー：予期しない障害 ({0})。クラッシュログを書き込めませんでした。 |
| Scanning {InstallerFolder}... | {InstallerFolder} をスキャン中... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | 今回のスキャンで、次のインストーラーファイルを {InstallerFolder} に戻しました。以前の移動または削除で移しておかれたまま、戻されていなかったファイルです: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | このスキャンでは、このインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}。InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこのファイルがそこに残されており、Windows Installer がまだこのファイルを必要とする可能性があります。このファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびに再試行します。 |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | このスキャンでは、これらのインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}。InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこれらのファイルがそこに残されており、Windows Installer がまだこれらのファイルを必要とする可能性があります。これらのファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびに再試行します。 |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean は、次のインストーラーファイルを {InstallerFolder} に戻しました。以前の移動または削除で移しておかれたまま、戻されていなかったファイルです: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean はこのインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}。InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこのファイルがそこに残されており、Windows Installer がまだこのファイルを必要とする可能性があります。このファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびに再試行します。 |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean はこれらのインストーラーファイルを {InstallerFolder} に戻せませんでした: {0}。InstallerClean は、ファイルを移動または削除する前に、最終確認のためそのファイルをその中にある一時フォルダーに移しておきます。以前の移動または削除でこれらのファイルがそこに残されており、Windows Installer がまだこれらのファイルを必要とする可能性があります。これらのファイルは自分で {InstallerFolder} に戻すことができます。同じ名前のファイルがすでにあると Windows に表示された場合は、「ファイルは置き換えずスキップする」を選択してください。InstallerClean もスキャンのたびに再試行します。 |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean は、以前の移動または削除で {InstallerFolder} 内の一時フォルダーに移しておかれたインストーラーファイルを戻す作業を完了できませんでした。スキャンのたびに再試行します。 |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | 別の InstallerClean の実行が {InstallerFolder} にファイルを戻し終えるのを待っています... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | 別の InstallerClean の実行がまだ {InstallerFolder} にファイルを戻している最中だったため、このスキャンはその完了を待たずに続行しました。 |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | この実行では何も戻しませんでした: この実行が待機をやめた時点で、別の InstallerClean の実行がまだ {InstallerFolder} にファイルを戻している最中でした。 |
| Found {0} unneeded {1} to clean up ({2}). | クリーンアップ対象の不要な{1}が {0} 個見つかりました ({2})。 |
| No unneeded files identified. | 不要なファイルは特定されませんでした。 |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows には、{InstallerFolder} にない {0} 件のファイルの記録があります: {1}。普段の使用では問題ありませんが、そのプログラムの更新やアンインストールが失敗することがあります。ファイルを元に戻すには、今お使いのバージョンのインストーラーが必要です。プログラムの提供元から入手し、既存のインストールに上書きして実行してください。新しいバージョンでは代用できません。新しいバージョンはまず今のものを削除する必要があり、その手順こそがこのファイルを必要とするからです。先にアンインストールする方法も、同じ理由でうまくいきません。これでファイルが復元され、設定はそのまま残るはずですが、Microsoft が保証しているわけではありません。 |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows には、{InstallerFolder} にない {0} 件のファイルの記録があります: {1}。普段の使用では問題ありませんが、それらのプログラムの更新やアンインストールが失敗することがあります。ファイルを元に戻すには、そのプログラムの今お使いのバージョンのインストーラーが必要です。プログラムの提供元から入手し、既存のインストールに上書きして実行してください。新しいバージョンでは代用できません。新しいバージョンはまず今のものを削除する必要があり、その手順こそがこのファイルを必要とするからです。先にアンインストールする方法も、同じ理由でうまくいきません。これでファイルが復元され、設定はそのまま残るはずですが、Microsoft が保証しているわけではありません。 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean はドライブ {0} の待機をやめたため、そのドライブなしでは確認できないファイルをそのままにしました。正常に応答するようになったら、コマンドをもう一度実行してください。 |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean は {0} の待機をやめたため、その場所なしでは確認できないファイルをそのままにしました。正常に応答するようになったら、コマンドをもう一度実行してください。 |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean は複数のドライブまたは共有 ({0}) の待機をやめたため、それらなしでは確認できないファイルをそのままにしました。正常に応答するようになったら、コマンドをもう一度実行してください。 |
| Deleting {0} unneeded {1}... | {0} 個の不要な{1}を削除しています... |
| Permanently deleted {0} unneeded {1}. | {0} 個の不要な{1}を完全に削除しました。 |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | エラー：移動先が指定されていません。/m PATH を使用してください (GUI で設定したデフォルトはユーザーごとのもので、スケジュール実行やサービスアカウントでの実行には適用されません)。 |
| Error: destination cannot be inside the Windows Installer folder. | エラー：移動先を Windows Installer フォルダー内にすることはできません。 |
| Error: destination must be a fully qualified path. Got: {0} | エラー：移動先は完全修飾パスである必要があります。指定されたもの：{0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | エラー：移動先 {0} は Windows のシステムフォルダー配下に解決されます。%SystemRoot%、%ProgramFiles%、%ProgramFiles(x86)%、%ProgramData% の外にあるパスを選んでください。 |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | エラー：{0} の空き容量が不足しています。これらのファイルの移動には {1} が必要ですが、空きは {2} です。何も移動されていません。 |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | エラー：現在、Windows Update やインストール中またはアンインストール中のプログラムなど、何かが Windows Installer を使用しています。その間 /m と /d はブロックされます。終わってからもう一度お試しください。 |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | エラー：Windows Installer による以前のインストールが完了していません。/m と /d はブロックされ、InstallerClean は {InstallerFolder} に触れません。Windows を再起動してから、コマンドをもう一度実行してください。再起動を待っているインストールは再起動後に続行されます。このメッセージが再び表示される場合は、インストールまたはアンインストール中だったプログラムのセットアップをもう一度実行してください。Windows Installer から、完了しなかったインストールによる変更を取り消すかどうかの確認が表示されます。 |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | エラー：Windows には、次回の再起動時に行われる {InstallerFolder} への変更が保留されています ({0})。/m と /d はブロックされます。Windows を再起動してから、もう一度お試しください。 |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | エラー: Windows には次回の再起動時に行われるファイルの変更が保留されており、InstallerClean にはそれがどのファイルに影響するのか分からないため、{InstallerFolder} 内のファイルでないとは言い切れません。/m と /d はブロックされます。Windows を再起動してから、もう一度お試しください。 |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | エラー: InstallerClean は {InstallerFolder} に触れる前に確認するレジストリ値の一つを読み取れなかったため、Windows Installer が処理中か、再起動を待っている処理があるかを判断できません。/m と /d はブロックされています。Windows を再起動してから再試行してください。それでも読み取りに失敗する場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | エラー: InstallerClean は Windows Installer が処理中かどうかを確認できなかったため、インストールが進行中である可能性を除外できません。/m と /d はブロックされています。Windows を再起動してから再試行してください。それでも確認に失敗する場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | エラー: Windows がエラーを返したため、InstallerClean は Windows Installer が処理中かどうかを確認できませんでした: {0}(エラー {1})。そのため、インストールが進行中である可能性を除外できません。/m と /d はブロックされています。Windows を再起動してから再試行してください。それでも確認に失敗する場合、この PC は InstallerClean がクリーンアップできる PC ではありません。 |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | エラー：Windows Installer がまだ実行中です。プログラムのインストール、更新、アンインストールの後の数分間や、インストーラーのウィンドウが開いたままの間は、このように実行されます。停止するまで /m と /d はブロックされます。数分後にもう一度お試しください。 |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | エラー：Windows Installer に完了していない処理があるため、/m と /d はブロックされ、InstallerClean は {InstallerFolder} に触れません。それが解消してから、もう一度お試しください。 |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Windows Installer の完了を待っています。完了すると、InstallerClean は自動的に処理を続行します。 |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Windows Installer の停止を待っています。通常は数分以内に自然に停止し、その後 InstallerClean が続行します。Windows Update が更新プログラムをインストールしている場合は、完了するまでお待ちください。プログラムのセットアップ画面が開いている場合は、セットアップを完了するか、画面を閉じてください。または、Ctrl+C を押してキャンセルし、後でもう一度お試しください。 |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | 完了していないインストールを待っています。何もインストールしていない場合は、Ctrl+C を押して Windows を再起動してください。 |
| Checking the remaining files again. | 残りのファイルをもう一度チェックしています。 |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | エラー：Windows Installer が 30 分間処理中のままだったため、InstallerClean は停止しました。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。続行するには、後でコマンドをもう一度実行してください。 |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | エラー：InstallerClean がファイルを確認している間に Windows Installer の登録情報が変わり続けたため、停止しました。これはプログラムのインストール中や更新中に起こります。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。インストールが終わってから、もう一度お試しください。 |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | エラー：Windows Installer が登録情報を保存しているレジストリキーの監視を Windows が InstallerClean に許可しなかったため、作業中に登録情報が変わったかどうかを判断できず、InstallerClean は停止しました。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。 |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | エラー：InstallerClean は {InstallerFolder} 内に必要なフォルダーを作成できなかったため (Windows エラー {0})、何も移動または削除しませんでした。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | エラー：Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えなかったため、InstallerClean は停止しました。すでに移動または削除したファイルはそのままです。残りのファイルには手を付けていません。 |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | スキャン開始時に、Windows Installer は Windows Update やインストール中またはアンインストール中のプログラムなどの処理中だったため、InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。それが終わったら、コマンドをもう一度実行してください。 |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | スキャン開始時に、Windows Installer による以前のインストールが完了していなかったため、InstallerClean はそのインストールが完了するまで確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。再起動を待っているインストールは再起動後に続行されます。このメッセージが再び表示される場合は、インストールまたはアンインストール中だったプログラムのセットアップをもう一度実行してください。Windows Installer から、完了しなかったインストールによる変更を取り消すかどうかの確認が表示されます。 |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | スキャン開始時に、Windows には次回の再起動時に行われる {InstallerFolder} への変更が保留されていたため、InstallerClean はその変更が行われるまで確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | スキャン開始時に、Windows には次回の再起動時に行われるファイルの変更が保留されており、InstallerClean にはそれがどのファイルに影響するのか分からなかったため、その変更が行われるまで確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | スキャン開始時に、Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えなかったため、InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | スキャン開始時に、InstallerClean は確認対象の Windows 設定を読み取れなかったため、Windows Installer が処理中か、再起動を待っている処理があるかを判断できませんでした。InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | スキャン開始時に、InstallerClean は Windows Installer が処理中かどうかを確認できなかったため、Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | スキャン開始時に、InstallerClean は Windows Installer が処理中かどうかを確認できませんでした。Windows がエラーを返しました: {0}(エラー {1})。InstallerClean は Windows Installer の処理中は確認できないファイルをそのままにしました。Windows を再起動してから、コマンドをもう一度実行してください。 |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | スキャン開始時に、Windows Installer に完了していない処理があったため、InstallerClean はその処理が終わるまで確認できないファイルをそのままにしました。それが終わったら、コマンドをもう一度実行してください。 |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | スキャン中にこの PC の時計が戻ったか遅れたため、InstallerClean は追加または変更されたばかりかどうか判断できなかったファイルをそのままにしました。コマンドをもう一度実行してください。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | エラー: Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えなかったため、途中でファイルが必要になる可能性を排除できませんでした。何も削除されていません。 |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | エラー: Windows は InstallerClean に Windows Installer が処理中かどうかを確認する権限を与えなかったため、途中でファイルが必要になる可能性を排除できませんでした。何も移動されていません。 |
| Moving {0} unneeded {1} to {2}... | {0} 個の不要な{1}を {2} へ移動しています... |
| Moved {0} unneeded {1}. | {0} 個の不要な{1}を移動しました。 |
| Check that your programs still update and uninstall as normal, then delete {0}. | プログラムがこれまでどおり更新およびアンインストールできることを確認してから、{0} を削除してください。 |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | InstallerClean がバックアップフォルダーに残した、インストーラーファイルの余分なコピーは削除してかまいません: {0}。ファイル本体は移動されておらず、{InstallerFolder} にそのまま残っています。Windows は InstallerClean がコピーを削除することを許可しませんでした。 |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | InstallerClean がバックアップフォルダーに残した、インストーラーファイルの余分なコピーは削除してかまいません: {0}。ファイル本体はいずれも移動されておらず、{InstallerFolder} にそのまま残っています。Windows は InstallerClean がこれらのコピーを削除することを許可しませんでした。 |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean は無料です。お役に立てたなら、投げ銭をいただけるとありがたいです：{0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | 今すぐ更新しますか？最新バージョンの使用を強くおすすめします。 [{0}/{1}] |
| Y | Y |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | 1 分たっても応答がないため、応答できる人がいない場合と同じく、確認なしで InstallerClean を更新します。 |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | この実行の匿名レポートを送信しますか？ 保存先は {0} です。? と入力すると内容を確認できます。[{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | この PC の最初のレポートに続く匿名のフォローアップレポートを送信しますか？ 最初の実行では、Windows Installer が処理中だったか、再起動待ちの作業があった可能性があるため、一部のファイルをそのままにせざるを得ませんでした。このレポートは、今日の実行がどうなったかを示します。保存先は {0} です。? と入力すると内容を確認できます。[{1}/{2}/?] |
| the chart at {0} | アドレス {0} のグラフ |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | レポートは、あなたの結果を{0}に追加します。このグラフには、InstallerClean でどれだけの容量が取り戻されているかが示されています。また、バグを見つけるのに役立つ、次の技術情報も含まれます： |
| The full report is printed below. | レポートの全文を以下に表示します。 |
| Report sent. Thank you. | レポートを送信しました。ありがとうございます。 |
| Report not sent. | レポートは送信されませんでした。 |
| No answer after a minute. | 1 分たっても応答がありませんでした。 |
| Cancelled while sending the report. It may have arrived anyway. | レポートの送信中にキャンセルされました。レポートはそれでも届いている可能性があります。 |
| The report could not be sent. It is kept in {0}. | レポートを送信できませんでした。{0} に保存されています。 |
| Sending a report left waiting by an earlier run. | 以前の実行から送信待ちになっているレポートを送信しています。 |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | 新しいバージョンはスキャンして見つかったものを一覧表示するだけで、何も削除しません。削除するには、その後もう一度 /d を実行してください。 |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | 新しいバージョンはスキャンして見つかったものを一覧表示するだけで、何も移動しません。移動するには、その後もう一度 /m を実行してください。 |
| InstallerClean is in use, so it can't update itself now. | InstallerClean は使用中のため、今は自身を更新できません。 |
| Running {0} with InstallerClean {1} instead. | 代わりに InstallerClean {1} で {0} を実行します。 |
| The newer version couldn't be run. | 新しいバージョンを実行できませんでした。 |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | InstallerClean {1} で {0} を実行します。実行が終わると、このコピーと置き換わります。 |
| {0}: {1} | {0}：{1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | このバージョンには .NET Framework 4.8 が必要です。Microsoft からインストールして PC を再起動し、InstallerClean をもう一度実行して更新してください。 |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | 元に戻すのは簡単です。{0} から {InstallerFolder} に戻せば、すべて元どおりになります。 |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean はバックアップフォルダーを確認できなくなったため、停止しました。{0} を確認してから、コマンドをもう一度実行してください。 |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | 別の InstallerClean プロセスが単一インスタンスロックを保持しています (アプリのウィンドウ、別のコマンドライン実行、または InstallerClean のアンインストーラー)。終了コード75 (一時的)。後で再試行しても安全です。 |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | {1} 個中 {0} 個の{2}を削除した時点で停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。同じコマンドをもう一度実行してください。終了コード2 (一部完了)。 |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | {1} 個中 {0} 個の{2}を {3} に移動した時点で停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。同じコマンドをもう一度実行してください。終了コード2 (一部完了)。 |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | ファイルを削除する前に停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。同じコマンドをもう一度実行してください。終了コード75 (一時的)。 |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | ファイルを移動する前に停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。同じコマンドをもう一度実行してください。終了コード75 (一時的)。 |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | ファイルを削除せずに停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。上に一覧表示されたファイルを削除することができませんでした。同じコマンドをもう一度実行してください。終了コード1 (エラー)。 |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | ファイルを削除せずに停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。上に一覧表示された {0} 個のファイルを削除することができませんでした。同じコマンドをもう一度実行してください。終了コード1 (エラー)。 |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | ファイルを移動せずに停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。上に一覧表示されたファイルを移動することができませんでした。同じコマンドをもう一度実行してください。終了コード1 (エラー)。 |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | ファイルを移動せずに停止しました: InstallerClean は、ほかの InstallerClean が動作していないことを確認できなくなりました。上に一覧表示された {0} 個のファイルを移動することができませんでした。同じコマンドをもう一度実行してください。終了コード1 (エラー)。 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean がこの PC にインストールされているすべてのプログラムを確認するには管理者権限が必要ですが、管理者として実行されていないため、スキャンしません。何も変更していません。管理者権限のプロンプトからもう一度実行してください。 |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean が {InstallerFolder} にファイルを戻すには管理者権限が必要ですが、管理者として実行されていないため、何も戻していません。何も変更していません。管理者権限のプロンプトからもう一度実行してください。 |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | 注意：イベントログの書き込みに失敗しました。Application ログのアクセス許可またはグループポリシーを確認してください。 |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - {InstallerFolder} をクリーンアップ |
| Removes cached .msi and .msp files that no installed program still needs. | どのインストール済みプログラムも必要としない .msi/.msp を削除します。 |
| Needs an elevated (administrator) prompt and won't scan without one. | 管理者権限のプロンプトが必要です。それ以外ではスキャンしません。 |
| Usage: | 使用方法： |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     このヘルプを表示 (/?、-hも受け付けます) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  バージョンを表示 (-vも受け付けます) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  サードパーティ通知を表示 |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         スキャンのみ - 不要ファイルを一覧 |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         不要ファイルを完全に削除 |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         保存済みのバックアップフォルダーへ移動 |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m PATH    指定されたパスに移動 |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli は終了までプロンプトを占有するため、<br>スクリプトやスケジュールされたタスクが完了を待てます。 |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | フォルダーはユーザーごと。予約実行や SYSTEM には /m PATH が必要。 |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | スキャンの前に、InstallerClean の新しいバージョンがあるか確認します。<br>ただし、実行しているアカウントで「更新を自動的に確認する」が<br>オフの場合は確認しません。コンソールのウィンドウが画面上にあり、<br>入力も出力もリダイレクトされていない場合は、更新する前に確認を<br>求め、1 分以内に応答がなければ更新します。それ以外の場合は、<br>たとえばログオンの有無にかかわらず実行するよう設定した<br>スケジュールされたタスクでは、確認なしで更新します。<br>更新の確認を省くには /noupdate を付けてください。 |
| Exit codes: | 終了コード： |
|   0   success: the run did what it was asked |   0   成功：求められた処理を行った |
|   1   nothing processed: the run failed or was refused |   1   何も処理されなかった：実行が失敗したか拒否された |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   一部：一部は処理され、一部は処理されず (失敗または Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  一時的：一時的な状態が実行をブロックしました (メッセージを参照) |
|   130 cancelled (Ctrl+C) |   130 キャンセル (Ctrl+C) |
