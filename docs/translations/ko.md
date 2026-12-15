# InstallerClean in 한국어 (Korean)

The text of InstallerClean's interface and command-line tool in English on the left, with the Korean translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Korean can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.ko.resx`](../../src/InstallerClean.Core/Resources/Strings.ko.resx), so do not edit it by hand. The Korean translation itself lives in [`gen-strings-ko.mjs`](../../scripts/translations/gen-strings-ko.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | 한국어 |
| --- | --- |
| InstallerClean | InstallerClean |
| About | 정보 |
| Files left alone | 그대로 둔 파일 |
| Unneeded files that are safe to delete | 안전하게 삭제할 수 있는 불필요한 파일 |
| The anonymous report | 익명 보고서 |
| InstallerClean couldn't read the report. | InstallerClean이 보고서를 읽을 수 없었습니다. |
| Third-party notices | 타사 고지 사항 |

## Section headings

| English | 한국어 |
| --- | --- |
| PATCHES | 패치 |
| PRODUCT DETAILS | 제품 세부 정보 |
| BACKUP FOLDER | 백업 폴더 |
| SAY THANKS | 감사 인사 |

## Buttons and actions

| English | 한국어 |
| --- | --- |
| _About | 정보(_A) |
| Copy | 복사 |
| Cut | 잘라내기 |
| Paste | 붙여넣기 |
| Select all | 모두 선택 |
| _Browse... | 찾아보기(_B)... |
| _Cancel | 취소(_C) |
| Carry on _without it | 기다리지 않고 계속(_W) |
| Check for _updates | 업데이트 확인(_U) |
| _Close | 닫기(_C) |
| _Close without tipping | 후원하지 않고 닫기(_C) |
| _Delete permanently | 영구 삭제(_D) |
| _Done | 완료(_D) |
| Details | 세부 정보 |
| _Leave a tip | 후원하기(_L) |
| Leave a tip | 후원하기 |
| _Leave a tip | 후원하기(_L) |
| Leave a _star on GitHub | GitHub에 별 남기기(_S) |
| Apache 2.0 licence | Apache 2.0 라이선스 |
| _Move | 이동(_M) |
| Path to folder if you move rather than delete. | 삭제하지 않고 이동할 경우 사용할 폴더 경로입니다. |
| _Re-scan | 다시 검사(_R) |

## About window

| English | 한국어 |
| --- | --- |
| Guide and FAQ | 안내서 및 자주 묻는 질문 |
| What's new in this version | 이 버전의 변경 사항 |
| Report a problem | 문제 신고 |
| Third-party notices | 타사 고지 사항 |
| Check for updates automatically | 자동으로 업데이트 확인 |

## Field labels

| English | 한국어 |
| --- | --- |
| Reason | 이유 |
| Author | 작성자 |
| Application | 애플리케이션 |
| Title | 제목 |
| Subject | 주제 |
| Keywords | 키워드 |
| Signing certificate | 서명 인증서 |
| File size | 파일 크기 |
| Comment | 설명 |
| Product name | 제품 이름 |
| File | 파일 |
| Size | 크기 |
| Patches | 패치 |
| (unknown) | (알 수 없음) |
| (no program) | (프로그램 없음) |
| (patches only) | (패치 전용) |
| missing | 누락 |

## Status and progress

| English | 한국어 |
| --- | --- |
| Scanning... | 검사 중... |
| Cancelling... | 취소 중... |
| Starting scan... | 검사를 시작하는 중... |
| Asking Windows about installed software... | 설치된 소프트웨어 정보를 Windows에 조회하는 중... |
| Scanning installer cache folder... | 설치 관리자 캐시 폴더를 검사하는 중... |
| Checking registry for additional packages... | 레지스트리에서 추가 패키지를 확인하는 중... |
| Matching files against installed programs... | 파일을 설치된 프로그램과 대조하는 중... |
| {0} of {1} | {1}개 중 {0}개 |
| Checking remaining files... | 나머지 파일을 확인하는 중... |
| Waiting for drive {0} to respond... | 드라이브 {0}의 응답을 기다리는 중... |
| Waiting for {0} to respond... | {0}의 응답을 기다리는 중... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | InstallerClean이 이전의 이동 또는 삭제에서 남은 파일을 되돌려 놓기를 마칠 때까지 기다리는 중... |
| Any file InstallerClean can't check without it will be left alone. | InstallerClean이 이것 없이는 확인할 수 없는 파일은 모두 그대로 둡니다. |
| Scan complete ({0}) | 검사 완료 ({0}) |
| Found {0} {1} you can safely delete. | 안전하게 삭제할 수 있는 {1} {0}개를 찾았습니다. |
| Preparing destination folder... | 대상 폴더를 준비하는 중... |
| Moving unneeded files... | 불필요한 파일 이동 중... |
| Deleting unneeded files... | 불필요한 파일 삭제 중... |
| Waiting for Windows Installer to finish... | Windows Installer가 끝나기를 기다리는 중... |
| Waiting for Windows Installer to stop... | Windows Installer가 멈추기를 기다리는 중... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | 이 PC에서 Windows Installer가 아직 실행 중입니다. 보통 몇 분 안에 스스로 멈추며, 그러면 InstallerClean이 계속 진행합니다. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Windows 업데이트가 업데이트를 설치하는 중이라면 끝날 때까지 기다리세요. 프로그램의 설치 창이 열려 있다면 설치를 마치거나 창을 닫으세요. |
| Or cancel, and try again later. | 또는 취소하고 나중에 다시 시도하세요. |
| Waiting so far: {0} | 지금까지 기다린 시간: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | 끝나지 않은 설치를 기다리는 중입니다. 설치 중인 것이 없다면 취소하고 Windows를 다시 시작하세요. |
| Checking the remaining files again... | 남은 파일을 다시 확인하는 중... |
| Move cancelled. {0} of {1} {2} processed. | 이동이 취소되었습니다. {2} {1}개 중 {0}개를 처리했습니다. |
| Delete cancelled. {0} of {1} {2} processed. | 삭제가 취소되었습니다. {2} {1}개 중 {0}개를 처리했습니다. |
| {0}. Details are in {1}. | {0}. 자세한 내용은 {1}에 있습니다. |
| {0}. The crash log could not be written. | {0}. 크래시 로그를 기록할 수 없었습니다. |
| {0}. Details are in {1}. | {0}. 자세한 내용은 {1}에 있습니다. |
| {0}. The crash log could not be written. | {0}. 크래시 로그를 기록할 수 없었습니다. |
| Access denied. Windows refused the scan. | 액세스가 거부되었습니다. Windows가 검사를 거부했습니다. |
| Scan stopped. | 검사가 중지되었습니다. |
| Scan cancelled. | 검사가 취소되었습니다. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | 이번에는 InstallerClean이 저장된 설정을 읽지 못해 백업 폴더와 다른 선택 사항이 표시되지 않습니다. InstallerClean을 닫았다가 다시 열면 되돌아옵니다. |
| Ready | 준비됨 |
| Scan failed ({0}). Details in {1}. | 검사 실패 ({0}). 자세한 내용은 {1}에 있습니다. |
| Scan failed ({0}). The crash log could not be written. | 검사 실패 ({0}). 크래시 로그를 기록할 수 없었습니다. |

## Main screen text

| English | 한국어 |
| --- | --- |
| Any unneeded files below are safe to delete. | 아래에 있는 불필요한 파일은 모두 안전하게 삭제할 수 있습니다. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | 이 파일들은 {InstallerFolder}에 있습니다. InstallerClean은 설치된 모든 프로그램에 대해 Windows에 문의합니다. 어떤 프로그램도 자기 것이라고 하지 않거나({0}), 더 새로운 패치가 그 파일을 대체했고 어떤 프로그램도 그 파일로 되돌아갈 수 없을 때({1}) 안전하게 삭제할 수 있는 파일로 목록에 오릅니다. |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | 직접 고른 백업 폴더로 옮긴 다음, 프로그램이 여전히 정상적으로 업데이트되고 제거되는지 확인되면 그 폴더를 삭제하세요. {InstallerFolder}에 다시 넣으면 모두 원래대로 돌아갑니다. 아니면 지금 영구히 삭제하세요. |
| Nothing scanned yet. | 아직 검사하지 않았습니다. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | 다시 검사를 눌러 {InstallerFolder}에서 더 이상 어떤 프로그램도 필요로 하지 않는 설치 관리자 파일을 찾아보세요. |
| Nothing to show until the next scan. | 다음 검사 전까지 표시할 내용이 없습니다. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | 이동 또는 삭제 후에 실행되는 검사가 완료되지 않아 표시할 목록이 없습니다. 다시 검사를 눌러 {InstallerFolder}를 한 번 더 검사하세요. |
| What stopped it is recorded in {0}. | 중단된 원인은 {0}에 기록되어 있습니다. |
| These files can't be cleaned up right now. | 지금은 이 파일들을 정리할 수 없습니다. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | 지금 Windows 업데이트나 설치 또는 제거 중인 프로그램 등 무언가가 Windows Installer를 사용하고 있습니다. 그동안 이동과 삭제는 일시 중지되어, InstallerClean은 그 작업이 끝날 때까지 {InstallerFolder}를 건드리지 않습니다. 그 후 다시 검사하면 두 기능이 돌아옵니다. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않아, 이동과 삭제가 일시 중지되었고 InstallerClean은 {InstallerFolder}를 건드리지 않습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. 그래도 Windows가 거부한다면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없어서, 이동과 삭제가 일시 중지되었고 InstallerClean은 {InstallerFolder}를 건드리지 않습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. 그래도 확인할 수 없다면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | Windows가 오류를 반환해서 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었습니다: {0}(오류 {1}). 이동과 삭제가 일시 중지되었고 InstallerClean은 {InstallerFolder}를 건드리지 않습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. 그래도 확인할 수 없다면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer가 아직 실행 중입니다. 프로그램을 설치, 업데이트 또는 제거한 뒤 몇 분 동안, 그리고 설치 프로그램 창이 열려 있는 동안에는 이렇게 실행됩니다. Windows Installer가 멈출 때까지 InstallerClean은 아무것도 이동하거나 삭제하지 않습니다. 열려 있는 설치 프로그램을 모두 닫고 몇 분 기다린 다음 다시 검사를 누르세요. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Windows Installer를 통한 이전 설치가 아직 끝나지 않아 이동과 삭제가 일시 중지되었고, InstallerClean은 {InstallerFolder}를 건드리지 않습니다. Windows를 다시 시작하세요. 재시작을 기다리던 설치는 재시작 후에 이어서 진행되며, InstallerClean은 다음에 실행할 때 다시 확인합니다. 이 메시지가 다시 나타나면, 설치 또는 제거 중이던 프로그램의 설치 프로그램을 다시 실행하세요. 그러면 Windows Installer가 끝나지 않은 설치로 변경된 내용을 취소할지 묻습니다. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows에 다음 재시작 때 적용될 {InstallerFolder}에 대한 변경이 대기 중이라 이동과 삭제가 일시 중지되었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows에 다음 재시작 때 적용될 파일 변경이 대기 중인데, InstallerClean은 그 변경이 어떤 파일에 영향을 주는지 알 수 없으므로, 그 파일들이 {InstallerFolder}에 있지 않다고 단정할 수 없습니다. 이동과 삭제가 일시 중지되었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean이 {InstallerFolder}를 건드리기 전에 확인하는 Windows 설정 중 하나를 읽을 수 없어서, Windows Installer가 사용 중인지 또는 재시작을 기다리는 작업이 있는지 알 수 없습니다. 이동과 삭제가 일시 중지되었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. 그래도 설정을 읽을 수 없다면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer에 끝나지 않은 작업이 있어 이동과 삭제가 일시 중지되었고, InstallerClean은 {InstallerFolder}를 건드리지 않습니다. 그 작업이 정리되면 다시 검사하면 두 기능이 돌아옵니다. |
| Select a file to view details. | 세부 정보를 보려면 파일을 선택하세요. |
| Select a product to view details. | 세부 정보를 보려면 제품을 선택하세요. |
| No metadata available. | 사용할 수 있는 메타데이터가 없습니다. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | 이 설치 파일이 없습니다. 지금은 아무 문제도 일으키지 않으며, 이 파일이 속한 프로그램을 업데이트하거나 제거하려는 날이 오기 전까지는 문제가 없습니다. 그때 Windows가 이 파일을 찾지 못해 그 단계가 실패할 수 있습니다.<br><br>되돌리려면 지금 사용 중인 버전의 설치 프로그램이 필요합니다. 프로그램 제작사에서 구해 기존 설치본 위에 실행하세요. 더 새 버전으로는 되지 않습니다. 새 버전은 먼저 지금 있는 것을 제거해야 하는데, 바로 그 단계에 이 파일이 필요하기 때문입니다. 먼저 제거하는 방법도 같은 이유로 되지 않습니다. 이렇게 하면 파일이 복원되고 설정은 그대로 남아야 하지만, Microsoft가 보장하지는 않습니다. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README에는 Microsoft의 표현 그대로 [이 폴더에 대한 설명]과 파일을 복구하는 방법이 담겨 있습니다. |
| (none) | (없음) |

## Reasons a file is unneeded

| English | 한국어 |
| --- | --- |
| Orphaned | 고립됨 |
| Superseded | 대체됨 |
| Obsoleted | 폐기됨 |

## Completion screen

| English | 한국어 |
| --- | --- |
| All clean | 모두 깨끗합니다 |
| Nothing to clean up in {InstallerFolder} | {InstallerFolder}에 정리할 것이 없습니다 |
| Scanned {0} {1} in {2} | {1} {0}개 검사, {2} 소요 |
| No files can be deleted | 삭제할 수 있는 파일이 없습니다 |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | 파일 하나({2})는 Windows에서 검사가 시작된 뒤에 변경된 것으로 표시되어 그대로 두었습니다. 무언가가 설치나 업데이트 중이었다면, 끝난 뒤에 다시 검사하세요. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {1} {0}개({2})는 Windows에서 검사가 시작된 뒤에 변경된 것으로 표시되어 그대로 두었습니다. 무언가가 설치나 업데이트 중이었다면, 끝난 뒤에 다시 검사하세요. |
| Delete that folder when you're satisfied all is well. | 모든 것이 괜찮다고 확신하게 되면 그 폴더를 삭제하세요. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | 모든 것이 괜찮다고 확신하게 되면 그 폴더를 삭제하세요. 그때까지는 공간이 실제로 확보되지 않습니다. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | InstallerClean이 백업 폴더에 남겨 둔 설치 관리자 파일의 여분 복사본은 삭제해도 됩니다: {0}<br>파일 자체는 이동되지 않았고 {InstallerFolder}에 그대로 있습니다. Windows가 InstallerClean이 복사본을 삭제하도록 허용하지 않았습니다. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | InstallerClean이 백업 폴더에 남겨 둔 설치 관리자 파일의 여분 복사본들은 삭제해도 됩니다: {0}<br>파일 자체는 이동되지 않았고 {InstallerFolder}에 그대로 있습니다. Windows가 InstallerClean이 복사본을 삭제하도록 허용하지 않았습니다. |
| {0} freed | {0} 확보 |
| {0} moved | {0} 이동 |
| Nothing was moved | 이동된 파일 없음 |
| Nothing was deleted | 삭제된 파일 없음 |
| {0} file could not be moved. | 파일 {0}개를 이동하지 못했습니다. |
| {0} files could not be moved. | 파일 {0}개를 이동하지 못했습니다. |
| {0} file could not be deleted. | 파일 {0}개를 삭제하지 못했습니다. |
| {0} files could not be deleted. | 파일 {0}개를 삭제하지 못했습니다. |
| {0} {1} moved to: {2} | {1} {0}개를 다음 위치로 이동함: {2} |
| {0} {1} moved to: {2} | {1} {0}개를 다음 위치로 이동함: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0}개 파일을 그대로 두었습니다. 검사는 이 파일을 안전하게 삭제할 수 있다고 목록에 올렸지만, 이동하거나 삭제하기 직전의 최종 확인에서 그것을 확인할 수 없었습니다. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | {0}개 파일을 그대로 두었습니다. 검사는 이 파일들을 안전하게 삭제할 수 있다고 목록에 올렸지만, 이동하거나 삭제하기 직전의 최종 확인에서 그것을 확인할 수 없었습니다. |
| Moved {0} of {1} {2} to {3} before you cancelled. | 취소하기 전까지 {2} {1}개 중 {0}개를 {3}(으)로 이동했습니다. |
| Permanently deleted {0} of {1} {2} before you cancelled. | 취소하기 전까지 {2} {1}개 중 {0}개를 영구 삭제했습니다. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | 되돌리기는 간단합니다. {InstallerFolder}로 다시 옮기면 모든 것이 원래대로 돌아갑니다. |
| {0} {1} permanently deleted | {1} {0}개 영구 삭제됨 |
| {0} {1} permanently deleted | {1} {0}개 영구 삭제됨 |
| Any tip is much appreciated | 어떤 후원이든 정말 감사합니다 |
| Send _anonymous report | 익명 보고서 보내기(_A) |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | 이 보고서는 이 PC의 첫 보고서에 대한 후속 보고서입니다. 첫 실행에서는 Windows Installer가 사용 중이었거나 다시 시작을 기다리는 작업이 있었을 수 있어서 일부 파일을 그대로 두어야 했습니다. 이 보고서는 오늘 실행이 어떻게 되었는지 보여 주므로, 이번에는 그 파일들을 정리할 수 있었는지 제가 확인할 수 있습니다. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 보고서는 사용자의 결과를 GitHub의 [이 차트]에 추가하며, 이 차트는 사람들이 InstallerClean으로 얼마나 많은 공간을 확보하고 있는지 보여 줍니다. 또한 버그를 찾는 데 도움이 되는 다음 기술 정보도 포함됩니다: |
| How much space was freed, and how many files were moved or deleted | 확보된 공간의 양과 이동하거나 삭제한 파일 수 |
| How long the scan took, and how long a Move or Delete took and whether it finished | 검사에 걸린 시간, 이동 또는 삭제에 걸린 시간과 작업이 끝났는지 여부 |
| How many files were left alone, and why | 그대로 둔 파일 수와 그 이유 |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | 어떤 Windows를 쓰고 어떤 언어로 설정되어 있는지, 그리고 어떤 버전의 InstallerClean을 실행했는지 |
| Anything that went wrong | 문제가 생긴 모든 일 |
| How many files your first run left alone, and why (only in a rare follow-up report) | 첫 실행에서 그대로 둔 파일 수와 그 이유(드물게 보내는 후속 보고서에만 포함) |
| A random code made for this report, so that it's only counted once if it's sent more than once | 보고서가 여러 번 전송되어도 한 번만 집계되도록 이 보고서용으로 만든 임의의 코드 |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | 그 코드를 제외하면 이 항목은 모두 수치 또는 라벨입니다. 보고서에는 사용자나 사용자의 PC, 파일, 프로그램을 가리키는 정보가 없으며, 저에게는 사용자의 IP 주소가 전혀 보이지 않습니다. |
| See exactly what's sent | 보내는 내용 그대로 보기 |

## Summaries and counts

| English | 한국어 |
| --- | --- |
| {0} file left alone | 파일 {0}개 그대로 둠 |
| {0} files left alone | 파일 {0}개 그대로 둠 |
| {0} unneeded file to clean up | 정리할 불필요한 파일 {0}개 |
| {0} unneeded files to clean up | 정리할 불필요한 파일 {0}개 |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows에 {InstallerFolder}에 없는 파일 {0}개의 기록이 있습니다: {1}. 평소에는 문제가 없지만 그 프로그램의 업데이트나 제거가 실패할 수 있습니다. 어떻게 할지는 세부 정보를 여세요. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows에 {InstallerFolder}에 없는 파일 {0}개의 기록이 있습니다: {1}. 평소에는 문제가 없지만 그 프로그램들의 업데이트나 제거가 실패할 수 있습니다. 어떻게 할지는 세부 정보를 여세요. |
| {0} other program | 다른 프로그램 {0}개 |
| {0} other programs | 다른 프로그램 {0}개 |
| {0} file with no program named in the records | 기록에 프로그램 이름이 없는 파일 {0}개 |
| {0} files with no program named in the records | 기록에 프로그램 이름이 없는 파일 {0}개 |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean이 드라이브 {0}에 대한 대기를 중단했기 때문에, 그 드라이브 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 다시 검사를 누르세요. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean이 {0}에 대한 대기를 중단했기 때문에, 그 위치 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 다시 검사를 누르세요. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean이 여러 드라이브 또는 공유 ({0})에 대한 대기를 중단했기 때문에, 그것들 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 다시 검사를 누르세요. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | 검사가 시작될 때 Windows Installer가 Windows 업데이트나 설치 또는 제거 중인 프로그램 등으로 사용 중이었기 때문에, InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. 그 작업이 끝나면 다시 검사를 누르세요. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 검사가 시작될 때 Windows Installer를 통한 이전 설치가 끝나지 않은 상태였기 때문에, InstallerClean은 그 설치가 끝날 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. 재시작을 기다리던 설치는 재시작 후에 이어서 진행되며, InstallerClean은 다음에 실행할 때 다시 확인합니다. 이 메시지가 다시 나타나면, 설치 또는 제거 중이던 프로그램의 설치 프로그램을 다시 실행하세요. 그러면 Windows Installer가 끝나지 않은 설치로 변경된 내용을 취소할지 묻습니다. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 Windows에 다음 재시작 때 적용될 {InstallerFolder}에 대한 변경이 대기 중이었기 때문에, InstallerClean은 그 변경이 적용될 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 Windows에 다음 재시작 때 적용될 파일 변경이 대기 중이었는데, InstallerClean은 그 변경이 어떤 파일에 영향을 주는지 알 수 없었기 때문에, 그 변경이 적용될 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않았기 때문에, InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 InstallerClean이 확인하는 Windows 설정을 읽을 수 없어서, Windows Installer가 사용 중인지 또는 재시작을 기다리는 작업이 있는지 알 수 없었습니다. InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었기 때문에, Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | 검사가 시작될 때 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었습니다. Windows가 오류를 반환했습니다: {0}(오류 {1}). InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작하세요. InstallerClean은 다음에 실행할 때 다시 확인합니다. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | 검사가 시작될 때 Windows Installer에 끝나지 않은 작업이 있었기 때문에, InstallerClean은 그 작업이 끝날 때까지 확인할 수 없는 파일을 그대로 두었습니다. 그 작업이 끝나면 다시 검사를 누르세요. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | 검사하는 동안 이 PC의 시계가 뒤로 돌아가거나 느려져서, InstallerClean은 방금 추가되거나 변경되었는지 알 수 없었던 파일을 그대로 두었습니다. 다시 검사를 누르세요. |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left this one there, and Windows Installer may still need it to repair, change or remove a program.<br>You can move it back into {InstallerFolder} yourself. If Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries to put it back each time it scans. | InstallerClean이 이 설치 관리자 파일을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}<br>InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일이 필요할 수 있습니다.<br>이 파일을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 이 파일을 되돌려 놓으려고 시도합니다. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}<br>Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check. An earlier Move or Delete left them there, and Windows Installer may still need them to repair, change or remove a program.<br>You can move them back into {InstallerFolder} yourself. If Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries to put them back each time it scans. | InstallerClean이 이 설치 관리자 파일들을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}<br>InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 프로그램을 복구, 변경 또는 제거하는 데 아직 이 파일들이 필요할 수 있습니다.<br>이 파일들을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 이 파일들을 되돌려 놓으려고 시도합니다. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean이 이전의 이동 또는 삭제가 {InstallerFolder} 안의 임시 폴더에 따로 옮겨 둔 설치 관리자 파일을 되돌려 놓는 작업을 끝내지 못했습니다. 검사할 때마다 다시 시도합니다. |
| {0} of {1} {2} | {2} {1}개 중 {0}개 |
| {0} unneeded {1} ({2}) | 불필요한 {1} {0}개 ({2}) |
| {0} file left alone ({1}) | 파일 {0}개 그대로 둠 ({1}) |
| {0} files left alone ({1}) | 파일 {0}개 그대로 둠 ({1}) |
| {0} missing | {0}개 누락 |
| {0} missing | {0}개 누락 |

## Confirmation dialogs

| English | 한국어 |
| --- | --- |
| Move {0} {1} ({2})? | {1} {0}개를 이동하시겠습니까? ({2}) |
| This file will be moved to: | 이 파일을 다음 위치로 옮깁니다: |
| These files will be moved to: | 이 파일들을 다음 위치로 옮깁니다: |
| Delete {0} {1} ({2})? | {1} {0}개를 삭제하시겠습니까? ({2}) |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 이 파일은 영구히 삭제됩니다. 안전한 작업이지만 백업을 원하시면 대신 이동을 사용하세요. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | 이 파일들은 영구히 삭제됩니다. 안전한 작업이지만 백업을 원하시면 대신 이동을 사용하세요. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | 그 폴더는 같은 드라이브에 있어서, 폴더를 삭제하기 전까지는 공간이 돌아오지 않습니다. 공간을 바로 확보하려면 다른 드라이브의 폴더를 선택하세요. |

## Error messages

| English | 한국어 |
| --- | --- |
| This is also recorded in {0}. | 이 내용은 {0}에도 기록됩니다. |
| Access denied | 액세스 거부됨 |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows가 InstallerClean의 접근을 거부해서 작업을 멈췄습니다. 아무것도 제거되지 않았습니다.<br><br>InstallerClean은 이미 관리자 권한으로 실행 중이었으므로 그런 식으로 다시 시작해도 도움이 되지 않습니다. Windows는 무엇이 접근을 거부했는지 더 이상 알려주지 않으므로 구체적으로 시도해 볼 것이 없습니다. |
| InstallerClean stopped | InstallerClean이 멈췄습니다 |
| Scan failed | 검사 실패 |
| Nothing has been removed. | 아무것도 제거되지 않았습니다. |
| No file has been listed as safe to delete and nothing has been removed. | 안전하게 삭제할 수 있다고 목록에 올린 파일이 없고, 아무것도 제거하지 않았습니다. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | 이 PC의 Windows Installer 기록 일부를 읽을 수 없어서, InstallerClean은 {InstallerFolder}의 어떤 파일이 아직 필요한지 알 수 없으며 중지했습니다. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer가 InstallerClean에게 설치된 항목의 목록 표시를 허용하지 않았습니다. InstallerClean은 이미 관리자 권한으로 실행 중이었으므로 관리자 권한으로 다시 실행해도 달라지는 것이 없습니다. 그 목록이 없으면 캐시된 파일 중 어느 것이 아직 필요한지 안전하게 알아낼 방법이 없으므로 InstallerClean은 멈췄습니다. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer가 InstallerClean에게 읽을 수 있는 설치된 프로그램 목록을 주지 못했습니다. {2} {1}개를 읽은 다음 항목 하나가 읽을 수 없는 상태로 돌아왔습니다(오류 코드 {0}). 일부만 읽은 목록으로 작업하는 대신 InstallerClean은 멈췄습니다. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer가 설치된 프로그램 목록의 끝을 끝내 알리지 않았습니다. InstallerClean은 {3} {2}개를 읽은 다음 {0}개 항목에서 포기했습니다(마지막 오류 코드 {1}). 끝이 없는 목록은 믿을 수 없으므로 InstallerClean은 멈췄습니다. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer가 한 프로그램의 패치 목록의 끝을 끝내 알리지 않았습니다. InstallerClean은 {3} {2}개를 읽은 다음 {0}개 항목에서 포기했습니다(마지막 오류 코드 {1}). 끝이 없는 목록은 믿을 수 없으므로 InstallerClean은 멈췄습니다. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean이 Windows Installer 기록을 {InstallerFolder}의 내용과 대조하지 못했습니다. 기록이 가리키는 것 중 실제로 그곳에 있는 것이 거의 없고, 그곳에 있는 것 중 어떤 기록에도 이름이 없는 것이 거의 전부여서, 어떤 파일도 불필요하다고 밝힐 수 없었습니다. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean이 Windows Installer 기록을 {InstallerFolder}의 내용과 대조하지 못했습니다. 폴더에 파일은 있지만 그 안의 어떤 것도 가리키는 기록이 하나도 없어서, 어떤 파일도 불필요하다고 밝힐 수 없었습니다. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean은 이 PC에서 {InstallerFolder}를 검사할 수 없습니다. Windows는 이 폴더를 {0}(으)로 보고하며, InstallerClean은 Windows가 그 폴더 자체의 경로로 보고하는 Installer 폴더만 검사합니다. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows가 이 PC에 {InstallerFolder}가 없다고 보고해서 InstallerClean이 작업을 멈췄습니다. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | InstallerClean이 {InstallerFolder}의 파일 목록을 가져오려 할 때 Windows가 오류를 보고해서, 전체 목록을 얻지 못하고 작업을 멈췄습니다. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean이 무엇이 아직 필요한지 확신할 만큼 Windows Installer 기록을 읽지 못했습니다. 설치된 프로그램 목록이 일부 빠진 채로 돌아왔고, 같은 기록을 레지스트리에서 직접 읽는 것도 오류를 만났습니다. 어떤 파일을 가리키는 기록이 읽을 수 없는 것 중 하나였다는 이유만으로 그 파일이 고립된 것처럼 보일 수 있으므로 InstallerClean은 멈췄습니다. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean이 Windows로부터 {InstallerFolder}의 실제 경로를 확인받지 못해서, 어떤 파일도 그 안에 있다고 밝힐 수 없었고 안전하게 삭제할 수 있다고 목록에 올린 파일도 없습니다. 이번 검사가 아무것도 찾지 못한 것은 폴더가 깨끗해서가 아니라 그 확인이 실패했기 때문입니다. |
| Invalid destination | 잘못된 대상 |
| Move stopped | 이동 중지됨 |
| Delete stopped | 삭제 중지됨 |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean이 파일을 확인하는 동안 Windows Installer 기록이 계속 바뀌어서 멈췄습니다. 이런 일은 프로그램을 설치하거나 업데이트하는 동안 일어납니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | Windows가 Windows Installer 기록이 보관된 레지스트리 키를 InstallerClean이 감시하도록 허용하지 않아서 InstallerClean이 멈췄습니다. 그래서 작업하는 동안 기록이 바뀌는지 알 수 없습니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean이 {InstallerFolder} 안에 필요한 폴더를 만들 수 없어서(Windows 오류 {0}) 아무것도 이동하거나 삭제하지 않았습니다. 다시 시도하세요. 계속 이런 일이 생기면 정보 창의 문제 신고를 통해 오류 번호와 함께 알려 주세요. |
| Couldn't use that backup folder | 해당 백업 폴더를 사용할 수 없음 |
| Move failed | 이동 실패 |
| Delete failed | 삭제 실패 |
| Setting not saved | 설정 저장 실패 |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | 변경 내용을 저장하지 못했습니다. 다음에 실행할 때 InstallerClean은 이전 설정으로 돌아갑니다. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | InstallerClean이 설정을 저장하지 못해 언어가 변경되지 않았습니다. |
| The destination cannot be inside the Windows Installer folder. | 대상은 Windows Installer 폴더 안에 있을 수 없습니다. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 대상 {0}이(가) Windows 시스템 폴더 아래를 가리킵니다. %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)%, %ProgramData% 바깥의 경로를 선택하세요. |
| Not enough space | 공간 부족 |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | {0}에 자리가 부족합니다<br><br>필요: {1}<br>사용 가능: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | {0}에 쓸 권한이 없습니다.<br>사용자 프로필 안의 폴더나 본인 소유의 드라이브를 사용해 보세요. |
| The path {0} is too long for Windows. Pick a shorter path. | Windows가 처리하기에는 경로가 너무 깁니다 ({0}). 더 짧은 경로를 선택하세요. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | 폴더가 존재하지 않으며 만들 수도 없습니다 ({0}). 드라이브 문자나 네트워크 경로를 확인하세요. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows가 {0}에 쓸 수 없습니다.<br>자세한 내용은 {1}에 있습니다. |
| Windows cannot write to {0}. The crash log could not be written. | Windows가 {0}에 쓸 수 없습니다. 크래시 로그를 기록할 수 없었습니다. |
| Cannot write to {0}.<br>Details in {1}. | {0}에 쓸 수 없습니다.<br>자세한 내용은 {1}에 있습니다. |
| Cannot write to {0}. The crash log could not be written. | {0}에 쓸 수 없습니다. 크래시 로그를 기록할 수 없었습니다. |
| File no longer exists. | 파일이 더 이상 존재하지 않습니다. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | Windows가 백업 폴더에서 InstallerClean이 이전에 만든 복사본을 제거하도록 허용하지 않아, 이 파일을 이동하지 못했습니다. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | Windows가 백업 폴더에서 InstallerClean이 이전에 만든 복사본들을 제거하도록 허용하지 않아, 이 파일들을 이동하지 못했습니다. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | 이 파일은 InstallerClean이 건드리지 않는 특별한 방식으로 저장되어 있어서 그대로 두었습니다. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | 이 파일들은 InstallerClean이 건드리지 않는 특별한 방식으로 저장되어 있어서 그대로 두었습니다. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | 이 파일은 Windows Installer 폴더 바로 안에 있지 않아서 그대로 두었습니다. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | 이 파일들은 Windows Installer 폴더 바로 안에 있지 않아서 그대로 두었습니다. |
| Windows refused InstallerClean access, so this file was left in place. | Windows가 InstallerClean의 접근을 거부해서 이 파일은 그대로 두었습니다. |
| Windows refused InstallerClean access, so these files were left in place. | Windows가 InstallerClean의 접근을 거부해서 이 파일들은 그대로 두었습니다. |
| Another program is using this file, so it was left in place. Try again later. | 다른 프로그램이 이 파일을 사용 중이어서 그대로 두었습니다. 나중에 다시 시도하세요. |
| Another program is using these files, so they were left in place. Try again later. | 다른 프로그램이 이 파일들을 사용 중이어서 그대로 두었습니다. 나중에 다시 시도하세요. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | InstallerClean이 작업하는 동안 이 파일이 계속 바뀌어서 그대로 두었습니다. 나중에 다시 시도하세요. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | InstallerClean이 작업하는 동안 이 파일들이 계속 바뀌어서 그대로 두었습니다. 나중에 다시 시도하세요. |
| Reading or writing this file failed, so it was left in place. | 이 파일을 읽거나 쓰는 데 실패해서 그대로 두었습니다. |
| Reading or writing these files failed, so they were left in place. | 이 파일들을 읽거나 쓰는 데 실패해서 그대로 두었습니다. |
| Something unexpected went wrong with this file, so it was left in place. | 이 파일에서 예상치 못한 문제가 발생해서 그대로 두었습니다. |
| Something unexpected went wrong with these files, so they were left in place. | 이 파일들에서 예상치 못한 문제가 발생해서 그대로 두었습니다. |
| InstallerClean set this file aside for one last check and Windows would not let it put the file back. It is in {0}. The next scan tries again. | InstallerClean이 마지막 확인을 위해 이 파일을 따로 옮겨 두었는데, Windows가 파일을 되돌려 놓도록 허용하지 않았습니다. 파일은 {0}에 있습니다. 다음 검사에서 다시 시도합니다. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | 파일을 Windows Installer 폴더로 이동하는 것을 거부합니다(대상: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | 백업 폴더는 드라이브 문자나 네트워크 공유로 시작하는 폴더의 전체 경로여야 합니다(예: D:\Backup 또는 \\server\backup). InstallerClean은 이 경로를 사용할 수 없습니다: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean이 백업 폴더를 더 이상 확인할 수 없어서, 중단했습니다. {0}을(를) 확인한 다음 다시 검사하고 다시 시도하세요. |
| Cannot write to {0}. | {0}에 쓸 수 없습니다. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | {0}에 파일을 저장할 수는 있지만 다시 열 수는 없으므로 InstallerClean은 그곳으로 파일을 이동하지 않습니다. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0}은(는) 링크를 통해 {1}(으)로 연결되며, 현재 Windows가 InstallerClean의 이런 링크 사용을 허용하지 않습니다. 대신 {1}을(를) 백업 폴더로 선택하세요. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0}은(는) 링크를 거치며, 현재 Windows가 InstallerClean의 이런 링크 사용을 허용하지 않습니다. InstallerClean을 닫았다가 다시 열어 폴더를 다시 선택하거나, 링크 뒤에 있지 않은 폴더를 선택하세요. |
| A file called '{0}' is already in the backup folder. | '{0}'(이)라는 이름의 파일이 이미 백업 폴더에 있습니다. |

## Update check

| English | 한국어 |
| --- | --- |
| Check for updates | 업데이트 확인 |
| Checking... | 확인 중... |
| Up to date. | 최신 버전입니다. |
| InstallerClean {0} is available. You have {1}. | InstallerClean {0} 버전을 사용할 수 있습니다. 현재 버전은 {1}입니다. |
| It's strongly recommended to use the latest version. | 최신 버전을 사용할 것을 강력히 권장합니다. |
| Download it from GitHub | GitHub에서 내려받기 |
| Download .NET Framework 4.8 from Microsoft | Microsoft에서 .NET Framework 4.8 내려받기 |
| Update now | 지금 업데이트 |
| InstallerClean will close, update, then open and scan again. | InstallerClean이 닫히고 업데이트된 다음, 다시 열려 다시 검사합니다. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | 이 사본은 Scoop으로 설치되었습니다. 업데이트하려면 InstallerClean을 닫고 다음을 실행하세요: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | 이 사본은 Scoop으로 모든 사용자용으로 설치되었습니다. 업데이트하려면 InstallerClean을 닫고, 관리자 권한으로 터미널을 열어 다음을 실행하세요: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | 이 버전에는 .NET Framework 4.8이 필요합니다. Microsoft에서 설치하고 PC를 다시 시작한 다음 InstallerClean을 열어 업데이트하세요. |
| InstallerClean {0} can't be installed automatically. | InstallerClean {0}은(는) 자동으로 설치할 수 없습니다. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean이 자체 설치 프로그램으로 설치되었는지 확인할 수 없어 스스로 업데이트할 수 없습니다. |
| Copied | 복사됨 |
| Couldn't copy it. Select the command and copy it yourself. | 복사하지 못했습니다. 명령을 선택해 직접 복사하세요. |
| _Continue without updating | 업데이트하지 않고 계속(_C) |
| Downloading InstallerClean {0}... | InstallerClean {0} 내려받는 중... |
| Checking the download... | 내려받은 파일을 확인하는 중... |
| The update couldn't be downloaded. | 업데이트를 내려받지 못했습니다. |
| The update couldn't be installed. | 업데이트를 설치하지 못했습니다. |
| What's new | 변경 사항 |
| Couldn't reach GitHub. Check your internet connection and try again. | GitHub에 연결할 수 없습니다. 인터넷 연결을 확인하고 다시 시도하세요. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | 업데이트 확인에서 GitHub의 릴리스 페이지 대신 오류를 받았습니다. 나중에 다시 시도하거나 브라우저에서 [릴리스 페이지]를 여세요. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | 업데이트 확인에서 GitHub의 응답으로는 어느 버전이 최신인지 알 수 없었습니다. 나중에 다시 시도하거나 브라우저에서 [릴리스 페이지]를 여세요. |
| The check timed out. Your connection to GitHub may be slow; try again. | 확인 시간이 초과되었습니다. GitHub와의 연결이 느릴 수 있으니 다시 시도하세요. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | 알 수 없는 이유로 확인에 실패했습니다. 신고가 필요하면 자세한 내용이 {0}에 있습니다. |
| The check failed for an unknown reason. The crash log could not be written. | 알 수 없는 이유로 확인에 실패했습니다. 크래시 로그를 기록할 수 없었습니다. |

## Opening links in your browser

| English | 한국어 |
| --- | --- |
| Couldn't open your browser | 브라우저를 열 수 없음 |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | 링크가 클립보드에 있으니 직접 붙여 넣으면 됩니다:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean이 링크를 클립보드에 복사하지도 못했습니다. 링크는 다음과 같습니다:<br><br>{0} |

## Startup and crashes

| English | 한국어 |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | 이미 실행 중입니다. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | 예기치 않은 오류가 발생하여 InstallerClean을 닫아야 합니다.<br><br>{0}<br><br>자세한 내용을 기록한 위치:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | 예기치 않은 오류가 발생하여 InstallerClean을 닫아야 합니다.<br><br>{0}<br><br>크래시 로그를 기록할 수 없었습니다. |
| Startup error | 시작 오류 |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean 옆에 {0} 파일이 있는데 InstallerClean에는 그런 파일이 포함되어 있지 않아서 시작할 수 없습니다. 그 파일을 삭제한 다음 InstallerClean을 다시 실행하세요.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean에는 Windows 10 버전 1607 이상 또는 Windows 11이 필요합니다. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean에는 .NET Framework 4.8이 필요합니다. Microsoft에서 설치하고 PC를 다시 시작한 다음 InstallerClean을 다시 여세요. |
| Failed to start ({0}). Details written to:<br>{1} | 시작하지 못했습니다 ({0}). 자세한 내용을 기록한 위치:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | 시작하지 못했습니다 ({0}). 크래시 로그를 기록할 수 없었습니다. |
| Administrator rights needed | 관리자 권한 필요 |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean이 이 PC에 설치된 모든 프로그램을 보려면 관리자 권한이 필요한데, 관리자 권한으로 실행 중이 아니므로 검사하지 않습니다. 아무것도 변경하지 않았습니다.<br><br>InstallerClean을 관리자 권한으로 다시 실행하세요. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log에는 InstallerClean의 처리되지 않은 예외가 기록됩니다.<br># 권한이 상승된 상태에서는 프레임워크의 예외 메시지에 실행 중인<br># 세션의 파일 경로가 포함될 수 있습니다(Windows Installer 쿼리가<br># 열거한 다른 사용자의 프로필 포함). 업데이트 확인이나 결과 로그<br># 전송의 네트워크 실패 메시지에는 대상 URL과 확인된 IP 또는 프록시<br># 주소가 포함될 수 있습니다. 읽을 수 없는 Windows Installer 기록에<br># 대한 항목에는 Windows 계정 SID(S-1-5-21-...)와 설치된 소프트웨어의<br># 제품 코드가 포함될 수 있습니다.<br># 이 파일을 공개 버그 신고에 첨부하기 전에 세 가지 정보를 모두<br># 지우세요.<br> |

## Tooltips (hover text)

| English | 한국어 |
| --- | --- |
| Any tip is much appreciated | 어떤 후원이든 정말 감사합니다 |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | 취소가 요청되었습니다. InstallerClean이 현재 단계가 멈출 수 있는 지점에 이를 때까지 기다리고 있습니다. I/O가 많거나 MSI 데이터베이스를 호출하는 동안에는 몇 초 걸릴 수 있습니다. |
| Close | 닫기 |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | 정말 많은 노력이 들어갔기 때문에 InstallerClean을 유료로 해야 마땅하지만, 최대한 많은 사람에게 도움이 되도록 무료로 유지하고 싶습니다. 후원해 주시면 큰 보람이 되고 정말 감사하겠습니다. |
| A star helps other people find it | 별 하나가 다른 사람들이 InstallerClean을 찾는 데 도움이 됩니다 |
| Minimise | 최소화 |
| Move the unneeded files to the backup folder | 불필요한 파일을 백업 폴더로 옮깁니다 |
| Move the unneeded files to a backup folder. You'll choose it next. | 불필요한 파일을 백업 폴더로 옮깁니다. 폴더는 곧이어 선택하게 됩니다. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | 불필요한 파일을 백업 폴더로 옮깁니다. 같은 드라이브에 있으므로 그 폴더를 삭제하기 전에는 공간이 확보되지 않습니다. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | 불필요한 파일을 영구히 삭제합니다. 모든 것이 괜찮은지 직접 확인해 보고 싶으면 대신 이동을 사용하세요. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | 내장된 Authenticode 인증서의 주체 이름입니다. 인증서 체인은 검증하지 않았습니다. |
| Change language. The program will restart. | 언어를 변경합니다. 프로그램이 다시 시작됩니다. |

## Screen reader labels

| English | 한국어 |
| --- | --- |
| Leave a tip | 후원하기 |
| Leave a tip | 후원하기 |
| Leave a tip | 후원하기 |
| Cancel operation | 작업 취소 |
| Cancel scan | 검사 취소 |
| Cancel startup scan | 시작 검사 취소 |
| Carry on without it, drive {0} | 기다리지 않고 계속, 드라이브 {0} |
| Carry on without it, {0} | 기다리지 않고 계속, {0} |
| Close | 닫기 |
| Close window | 창 닫기 |
| Close result and return to main window | 결과를 닫고 메인 창으로 돌아가기 |
| Leave a star on github | github에 별 남기기 |
| Minimise | 최소화 |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | 영구 삭제하면 불필요한 파일이 제거됩니다. 취소하면 아무것도 삭제하지 않고 닫습니다. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | 이동하면 불필요한 파일이 선택한 대상 폴더에 들어갑니다. 취소하면 파일은 있던 자리에 그대로 남습니다. |
| Say thanks | 감사 인사 |
| Check for updates | 업데이트 확인 |
| Checks github's releases page for a newer version. | github의 릴리스 페이지에서 새 버전이 있는지 확인합니다. |
| Opens the readme on github in your browser. | 브라우저에서 github의 readme를 엽니다. |
| Opens this version's release page on github in your browser. | 브라우저에서 github의 이 버전 릴리스 페이지를 엽니다. |
| Opens the issue tracker on github.com in your browser. | 브라우저에서 github.com의 이슈 트래커를 엽니다. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | InstallerClean에 포함된 글꼴, 아이콘, 코드의 라이선스를 표시합니다. |
| If ticked, InstallerClean checks github for a newer version when you run it. | 선택하면 InstallerClean이 실행할 때 github에서 새 버전이 있는지 확인합니다. |
| Download it from github | github에서 내려받기 |
| Opens InstallerClean's releases on github in your browser, newest first. | 브라우저에서 github의 InstallerClean 릴리스 목록을 최신순으로 엽니다. |
| Download .NET Framework 4.8 from Microsoft | Microsoft에서 .NET Framework 4.8 내려받기 |
| Copy the command | 명령 복사 |
| Scoop's update command | Scoop 업데이트 명령 |
| Opens the licence file on github.com in your browser. | 브라우저에서 github.com의 라이선스 파일을 엽니다. |
| Backup folder | 백업 폴더 |
| Patches | 패치 |
| Product details | 제품 세부 정보 |
| Backup folder | 백업 폴더 |
| Operation progress | 작업 진행 상황 |
| Scan {InstallerFolder} again | {InstallerFolder} 다시 검사 |
| Scanning progress | 검사 진행 상황 |
| Startup scan progress | 시작 검사 진행 상황 |
| Details, unneeded files | 세부 정보, 불필요한 파일 |
| Available for cleanup. | 정리할 수 있습니다. |
| Details, files left alone | 세부 정보, 그대로 둔 파일 |
| Read-only inventory. | 읽기 전용 목록입니다. |
| Sorted by {0}, ascending | {0} 기준 오름차순 정렬됨 |
| Sorted by {0}, descending | {0} 기준 내림차순 정렬됨 |
| Scan results | 검사 결과 |
| Result details | 결과 세부 정보 |
| File details | 파일 세부 정보 |
| Product details | 제품 세부 정보 |
| Dialog text | 대화 상자 텍스트 |
| Waiting for a drive or share | 드라이브 또는 공유를 기다리는 중 |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | 처리할 수 없는 파일 |
| Explains this folder, and how to recover a file, in the README | 이 폴더에 대한 설명과 파일 복구 방법을 README에서 안내 |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Alt+{1} 키를 누르면 기다리지 않고 계속합니다. {2} |
| What the report holds | 보고서에 담긴 내용 |
| What the report holds | 보고서에 담긴 내용 |
| Change language | 언어 변경 |
| The program will restart. | 프로그램이 다시 시작됩니다. |

## File picker

| English | 한국어 |
| --- | --- |
| Choose destination folder for moved files | 이동할 파일의 대상 폴더 선택 |

## Version

| English | 한국어 |
| --- | --- |
| Version {0} | 버전 {0} |

## Word forms (singular and plural)

| English | 한국어 |
| --- | --- |
| file | 파일 |
| files | 파일 |
| error | 오류 |
| errors | 오류 |
| package | 패키지 |
| packages | 패키지 |
| product | 제품 |
| products | 제품 |
| patch | 패치 |
| patches | 패치 |

## Sizes and times

| English | 한국어 |
| --- | --- |
| ,  | ,  |
| drive {0} | 드라이브 {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | 1초 미만 |
| {0:F1} seconds | {0:F1}초 |

## Command-line tool (installerclean-cli)

| English | 한국어 |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | {0}을(를) 백업 폴더로 사용할 수 없습니다. 이 폴더는 링크를 통해 {1}(으)로 연결되며, 현재 Windows가 InstallerClean의 해당 링크 사용을 허용하지 않습니다. 대신 {1}을(를) 사용하세요. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | {0}을(를) 백업 폴더로 사용할 수 없습니다. 이 폴더는 링크를 거치며, 현재 Windows가 InstallerClean의 해당 링크 사용을 허용하지 않습니다. InstallerClean을 다시 실행하거나, 링크 뒤에 있지 않은 폴더를 사용하세요. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean에는 .NET Framework 4.8이 필요합니다. Microsoft에서 설치하고 PC를 다시 시작한 다음 InstallerClean을 다시 실행하세요. |
| Error: unknown argument '{0}' | 오류: 알 수 없는 인수 '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | 오류: 예상치 못한 추가 인수 '{0}'. 대상 폴더 경로에 공백이 있으면 전체 경로를 큰따옴표로 묶으세요: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | 오류: 예상치 못한 추가 인수 '{0}'. /s와 /d는 다른 인수를 받지 않으며, 한 번 실행에 플래그는 하나만 쓸 수 있습니다. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | 오류: 예기치 않은 추가 인수 '{0}'. /putback은 다른 인수를 받지 않습니다. |
| Cancelling... | 취소 중... |
| Cancelled. | 취소되었습니다. |
| Error: unexpected failure ({0}). Details written to {1}. | 오류: 예상치 못한 실패({0}). 자세한 내용을 {1}에 기록했습니다. |
| Error: unexpected failure ({0}). The crash log could not be written. | 오류: 예상치 못한 실패({0}). 크래시 로그를 기록하지 못했습니다. |
| Scanning {InstallerFolder}... | {InstallerFolder} 검사 중... |
| This scan put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | 이번 검사에서 다음 설치 관리자 파일을 {InstallerFolder}에 되돌려 놓았습니다. 이전의 이동 또는 삭제가 따로 옮겨 두고 되돌려 놓지 않은 파일입니다: {0} |
| This scan couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | 이번 검사에서 이 설치 관리자 파일을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}. InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일을 그곳에 남겨 두었으며, Windows Installer가 아직 이 파일을 필요로 할 수 있습니다. 이 파일을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 다시 시도합니다. |
| This scan couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | 이번 검사에서 이 설치 관리자 파일들을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}. InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 아직 이 파일들을 필요로 할 수 있습니다. 이 파일들을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 다시 시도합니다. |
| InstallerClean put back into {InstallerFolder} installer files an earlier Move or Delete had set aside and not put back: {0} | InstallerClean이 다음 설치 관리자 파일을 {InstallerFolder}에 되돌려 놓았습니다. 이전의 이동 또는 삭제가 따로 옮겨 두고 되돌려 놓지 않은 파일입니다: {0} |
| InstallerClean couldn't put this installer file back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left this one there, and Windows Installer may still need it. You can move it back into {InstallerFolder} yourself; if Windows says a file with the same name is already there, choose Skip this file. InstallerClean also tries again each time it scans. | InstallerClean이 이 설치 관리자 파일을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}. InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일을 그곳에 남겨 두었으며, Windows Installer가 아직 이 파일을 필요로 할 수 있습니다. 이 파일을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 다시 시도합니다. |
| InstallerClean couldn't put these installer files back into {InstallerFolder}: {0}. Before it moves or deletes a file, InstallerClean sets it aside in its temporary folder there for one last check; an earlier Move or Delete left them there, and Windows Installer may still need them. You can move them back into {InstallerFolder} yourself; if Windows says files with the same names are already there, choose Skip these files. InstallerClean also tries again each time it scans. | InstallerClean이 이 설치 관리자 파일들을 {InstallerFolder}에 되돌려 놓지 못했습니다: {0}. InstallerClean은 파일을 이동하거나 삭제하기 전에 마지막 확인을 위해 그 파일을 그 안의 임시 폴더에 따로 옮겨 둡니다. 이전의 이동 또는 삭제가 이 파일들을 그곳에 남겨 두었으며, Windows Installer가 아직 이 파일들을 필요로 할 수 있습니다. 이 파일들을 직접 {InstallerFolder}에 되돌려 놓을 수 있습니다. 같은 이름의 파일들이 이미 있다고 Windows에 표시되면 '이 파일 건너뛰기'를 선택하세요. InstallerClean도 검사할 때마다 다시 시도합니다. |
| InstallerClean couldn't finish putting back installer files that an earlier Move or Delete set aside in its temporary folder in {InstallerFolder}. It tries again each time it scans. | InstallerClean이 이전의 이동 또는 삭제가 {InstallerFolder} 안의 임시 폴더에 따로 옮겨 둔 설치 관리자 파일을 되돌려 놓는 작업을 끝내지 못했습니다. 검사할 때마다 다시 시도합니다. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | 다른 InstallerClean 실행이 {InstallerFolder}에 파일을 되돌려 놓기를 마칠 때까지 기다리는 중... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | 다른 InstallerClean 실행이 아직 {InstallerFolder}에 파일을 되돌려 놓는 중이어서, 이번 검사는 그 작업이 끝나기를 기다리지 않고 진행했습니다. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | 이번 실행에서는 아무것도 되돌려 놓지 않았습니다: 이번 실행이 기다리기를 멈췄을 때 다른 InstallerClean 실행이 아직 {InstallerFolder}에 파일을 되돌려 놓는 중이었습니다. |
| Found {0} unneeded {1} to clean up ({2}). | 정리할 불필요한 {1} {0}개를 찾았습니다 ({2}). |
| No unneeded files identified. | 식별된 불필요한 파일이 없습니다. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows에 {InstallerFolder}에 없는 파일 {0}개의 기록이 있습니다: {1}. 평소에는 문제가 없지만 그 프로그램의 업데이트나 제거가 실패할 수 있습니다. 파일을 되돌리려면 지금 사용 중인 버전의 설치 프로그램이 필요합니다. 프로그램 제작사에서 구해 기존 설치본 위에 실행하세요. 더 새 버전으로는 되지 않습니다. 새 버전은 먼저 지금 있는 것을 제거해야 하는데, 바로 그 단계에 이 파일이 필요하기 때문입니다. 먼저 제거하는 방법도 같은 이유로 되지 않습니다. 이렇게 하면 파일이 복원되고 설정은 그대로 남아야 하지만, Microsoft가 보장하지는 않습니다. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program. Get it from the program's maker and run it over your existing copy. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. This should restore the file and leave your settings alone, but Microsoft doesn't guarantee it. | Windows에 {InstallerFolder}에 없는 파일 {0}개의 기록이 있습니다: {1}. 평소에는 문제가 없지만 그 프로그램들의 업데이트나 제거가 실패할 수 있습니다. 파일을 되돌리려면 그 프로그램의 지금 사용 중인 버전의 설치 프로그램이 필요합니다. 프로그램 제작사에서 구해 기존 설치본 위에 실행하세요. 더 새 버전으로는 되지 않습니다. 새 버전은 먼저 지금 있는 것을 제거해야 하는데, 바로 그 단계에 그 파일이 필요하기 때문입니다. 먼저 제거하는 방법도 같은 이유로 되지 않습니다. 이렇게 하면 파일이 복원되고 설정은 그대로 남아야 하지만, Microsoft가 보장하지는 않습니다. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean이 드라이브 {0}에 대한 대기를 중단했기 때문에, 그 드라이브 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 명령을 다시 실행하세요. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean이 {0}에 대한 대기를 중단했기 때문에, 그 위치 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 명령을 다시 실행하세요. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean이 여러 드라이브 또는 공유 ({0})에 대한 대기를 중단했기 때문에, 그것들 없이는 확인할 수 없는 파일을 그대로 두었습니다. 정상적으로 응답하게 되면 명령을 다시 실행하세요. |
| Deleting {0} unneeded {1}... | 불필요한 {1} {0}개 삭제 중... |
| Permanently deleted {0} unneeded {1}. | 불필요한 {1} {0}개를 영구 삭제했습니다. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | 오류: 이동 대상이 지정되지 않았습니다. /m 경로를 사용하세요. (GUI에서 설정한 기본값은 사용자별로 저장되므로, 예약된 작업이나 서비스 계정 실행에는 적용되지 않습니다.) |
| Error: destination cannot be inside the Windows Installer folder. | 오류: 대상은 Windows Installer 폴더 안에 있을 수 없습니다. |
| Error: destination must be a fully qualified path. Got: {0} | 오류: 대상은 정규화된 전체 경로여야 합니다. 입력값: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | 오류: 대상 {0}이(가) Windows 시스템 폴더 아래를 가리킵니다. %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)%, %ProgramData% 바깥의 경로를 선택하세요. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | 오류: {0}에 공간이 부족합니다. 이 파일들을 옮기려면 {1}이(가) 필요한데 {2}만 남아 있습니다. 아무것도 이동하지 않았습니다. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | 오류: 지금 Windows 업데이트나 설치 또는 제거 중인 프로그램 등 무언가가 Windows Installer를 사용하고 있습니다. 그동안 /m과 /d는 차단됩니다. 끝나면 다시 시도하세요. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 오류: Windows Installer를 통한 이전 설치가 아직 끝나지 않았습니다. /m과 /d가 차단되었고 InstallerClean은 {InstallerFolder}를 건드리지 않습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. 재시작을 기다리던 설치는 재시작 후에 이어서 진행됩니다. 이 메시지가 다시 나타나면, 설치 또는 제거 중이던 프로그램의 설치 프로그램을 다시 실행하세요. 그러면 Windows Installer가 끝나지 않은 설치로 변경된 내용을 취소할지 묻습니다. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | 오류: Windows에 다음 재시작 때 적용될 {InstallerFolder}에 대한 변경이 대기 중입니다({0}). /m과 /d가 차단되었습니다. Windows를 다시 시작한 다음 다시 시도하세요. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | 오류: Windows에 다음 재시작 때 적용될 파일 변경이 대기 중인데, InstallerClean은 그 변경이 어떤 파일에 영향을 주는지 알 수 없으므로, 그 파일들이 {InstallerFolder}에 있지 않다고 단정할 수 없습니다. /m과 /d가 차단되었습니다. Windows를 다시 시작한 다음 다시 시도하세요. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | 오류: InstallerClean이 {InstallerFolder}를 건드리기 전에 확인하는 레지스트리 값 중 하나를 읽을 수 없어서, Windows Installer가 사용 중인지 또는 재시작을 기다리는 작업이 있는지 알 수 없습니다. /m과 /d가 차단되었습니다. Windows를 다시 시작한 뒤 다시 시도하세요. 그래도 읽기에 실패하면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 오류: InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없어서, 진행 중인 설치를 배제할 수 없습니다. /m과 /d가 차단되었습니다. Windows를 다시 시작한 뒤 다시 시도하세요. 그래도 확인에 실패하면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | 오류: Windows가 오류를 반환해서 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었습니다: {0}(오류 {1}). 그래서 진행 중인 설치를 배제할 수 없습니다. /m과 /d가 차단되었습니다. Windows를 다시 시작한 뒤 다시 시도하세요. 그래도 확인에 실패하면, 이 PC는 InstallerClean이 정리할 수 있는 PC가 아닙니다. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | 오류: Windows Installer가 아직 실행 중입니다. 프로그램을 설치, 업데이트 또는 제거한 뒤 몇 분 동안, 그리고 설치 프로그램 창이 열려 있는 동안에는 이렇게 실행됩니다. 멈출 때까지 /m과 /d가 차단됩니다. 몇 분 뒤에 다시 시도하세요. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | 오류: Windows Installer에 끝나지 않은 작업이 있어 /m과 /d가 차단되었고 InstallerClean은 {InstallerFolder}를 건드리지 않습니다. 그 작업이 정리되면 다시 시도하세요. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Windows Installer가 끝나기를 기다리는 중입니다. 끝나면 InstallerClean이 알아서 계속 진행합니다. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Windows Installer가 멈추기를 기다리는 중입니다. 보통 몇 분 안에 스스로 멈추며, 그러면 InstallerClean이 계속 진행합니다. Windows 업데이트가 업데이트를 설치하는 중이라면 끝날 때까지 기다리세요. 프로그램의 설치 창이 열려 있다면 설치를 마치거나 창을 닫으세요. 또는 Ctrl+C를 눌러 취소하고 나중에 다시 시도하세요. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | 끝나지 않은 설치를 기다리는 중입니다. 설치 중인 것이 없다면 Ctrl+C를 누르고 Windows를 다시 시작하세요. |
| Checking the remaining files again. | 남은 파일을 다시 확인하는 중입니다. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | 오류: Windows Installer가 30분 동안 계속 사용 중이어서 InstallerClean이 멈췄습니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. 이어서 진행하려면 나중에 명령을 다시 실행하세요. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | 오류: InstallerClean이 파일을 확인하는 동안 Windows Installer 기록이 계속 바뀌어서 멈췄습니다. 이런 일은 프로그램을 설치하거나 업데이트하는 동안 일어납니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. 설치가 끝난 뒤 다시 시도하세요. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 오류: Windows가 Windows Installer 기록이 보관된 레지스트리 키를 InstallerClean이 감시하도록 허용하지 않아서, 작업하는 동안 기록이 바뀌는지 알 수 없으므로 InstallerClean이 멈췄습니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | 오류: InstallerClean이 {InstallerFolder} 안에 필요한 폴더를 만들 수 없어서(Windows 오류 {0}) 아무것도 이동하거나 삭제하지 않았습니다. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | 오류: Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않아서 InstallerClean이 멈췄습니다. 이미 이동하거나 삭제한 파일은 그대로입니다. 나머지 파일은 건드리지 않았습니다. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | 검사가 시작될 때 Windows Installer가 Windows 업데이트나 설치 또는 제거 중인 프로그램 등으로 사용 중이었기 때문에, InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. 그 작업이 끝나면 명령을 다시 실행하세요. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | 검사가 시작될 때 Windows Installer를 통한 이전 설치가 끝나지 않은 상태였기 때문에, InstallerClean은 그 설치가 끝날 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. 재시작을 기다리던 설치는 재시작 후에 이어서 진행됩니다. 이 메시지가 다시 나타나면, 설치 또는 제거 중이던 프로그램의 설치 프로그램을 다시 실행하세요. 그러면 Windows Installer가 끝나지 않은 설치로 변경된 내용을 취소할지 묻습니다. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 검사가 시작될 때 Windows에 다음 재시작 때 적용될 {InstallerFolder}에 대한 변경이 대기 중이었기 때문에, InstallerClean은 그 변경이 적용될 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | 검사가 시작될 때 Windows에 다음 재시작 때 적용될 파일 변경이 대기 중이었는데, InstallerClean은 그 변경이 어떤 파일에 영향을 주는지 알 수 없었기 때문에, 그 변경이 적용될 때까지 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | 검사가 시작될 때 Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않았기 때문에, InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | 검사가 시작될 때 InstallerClean이 확인하는 Windows 설정을 읽을 수 없어서, Windows Installer가 사용 중인지 또는 재시작을 기다리는 작업이 있는지 알 수 없었습니다. InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | 검사가 시작될 때 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었기 때문에, Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | 검사가 시작될 때 InstallerClean이 Windows Installer가 사용 중인지 확인할 수 없었습니다. Windows가 오류를 반환했습니다: {0}(오류 {1}). InstallerClean은 Windows Installer가 사용 중인 동안 확인할 수 없는 파일을 그대로 두었습니다. Windows를 다시 시작한 다음 명령을 다시 실행하세요. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | 검사가 시작될 때 Windows Installer에 끝나지 않은 작업이 있었기 때문에, InstallerClean은 그 작업이 끝날 때까지 확인할 수 없는 파일을 그대로 두었습니다. 그 작업이 끝나면 명령을 다시 실행하세요. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | 검사하는 동안 이 PC의 시계가 뒤로 돌아가거나 느려져서, InstallerClean은 방금 추가되거나 변경되었는지 알 수 없었던 파일을 그대로 두었습니다. 명령을 다시 실행하세요. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | 오류: Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않아, 도중에 파일이 필요해질 가능성을 배제할 수 없었습니다. 아무것도 삭제되지 않았습니다. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | 오류: Windows가 InstallerClean에 Windows Installer가 사용 중인지 확인할 권한을 주지 않아, 도중에 파일이 필요해질 가능성을 배제할 수 없었습니다. 아무것도 이동되지 않았습니다. |
| Moving {0} unneeded {1} to {2}... | 불필요한 {1} {0}개를 {2}(으)로 이동 중... |
| Moved {0} unneeded {1}. | 불필요한 {1} {0}개를 이동했습니다. |
| Check that your programs still update and uninstall as normal, then delete {0}. | 프로그램이 여전히 정상적으로 업데이트되고 제거되는지 확인한 다음 {0}을(를) 삭제하세요. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | InstallerClean이 백업 폴더에 남겨 둔 설치 관리자 파일의 여분 복사본은 삭제해도 됩니다: {0}. 파일 자체는 이동되지 않았고 {InstallerFolder}에 그대로 있습니다. Windows가 InstallerClean이 복사본을 삭제하도록 허용하지 않았습니다. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | InstallerClean이 백업 폴더에 남겨 둔 설치 관리자 파일의 여분 복사본들은 삭제해도 됩니다: {0}. 파일 자체는 이동되지 않았고 {InstallerFolder}에 그대로 있습니다. Windows가 InstallerClean이 복사본을 삭제하도록 허용하지 않았습니다. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean은 무료입니다. 도움이 되었다면 후원해 주시면 정말 감사하겠습니다: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | 지금 업데이트할까요? 최신 버전을 사용할 것을 강력히 권장합니다. [{0}/{1}] |
| Y | Y |
| N | N |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | 1분 동안 응답이 없어, 응답할 사람이 없을 때처럼 InstallerClean이 묻지 않고 업데이트합니다. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | 이번 실행의 익명 보고서를 보낼까요? {0}에 저장되어 있습니다. ?를 입력하면 담긴 내용을 볼 수 있습니다. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | 이 PC의 첫 보고서에 대한 익명 후속 보고서를 보낼까요? 첫 실행에서는 Windows Installer가 사용 중이었거나 다시 시작을 기다리는 작업이 있었을 수 있어서 일부 파일을 그대로 두어야 했습니다. 이 보고서는 오늘 실행이 어떻게 되었는지 보여 줍니다. {0}에 저장되어 있습니다. ?를 입력하면 담긴 내용을 볼 수 있습니다. [{1}/{2}/?] |
| the chart at {0} | {0} 주소의 차트 |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | 보고서는 사용자의 결과를 {0}에 추가하며, 이 차트는 사람들이 InstallerClean으로 얼마나 많은 공간을 확보하고 있는지 보여 줍니다. 또한 버그를 찾는 데 도움이 되는 다음 기술 정보도 포함됩니다: |
| The full report is printed below. | 전체 보고서는 아래에 출력됩니다. |
| Report sent. Thank you. | 보고서를 보냈습니다. 감사합니다. |
| Report not sent. | 보고서를 보내지 않았습니다. |
| No answer after a minute. | 1분 동안 응답이 없었습니다. |
| Cancelled while sending the report. It may have arrived anyway. | 보고서를 보내는 중에 취소되었습니다. 보고서가 이미 도착했을 수도 있습니다. |
| The report could not be sent. It is kept in {0}. | 보고서를 보내지 못했습니다. {0}에 보관되어 있습니다. |
| Sending a report left waiting by an earlier run. | 이전 실행 때부터 대기 중이던 보고서를 보내는 중입니다. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | 새 버전은 검사하여 찾은 항목을 나열하기만 하고 아무것도 삭제하지 않습니다. 삭제하려면 그 후에 /d를 다시 실행하세요. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | 새 버전은 검사하여 찾은 항목을 나열하기만 하고 아무것도 이동하지 않습니다. 이동하려면 그 후에 /m을 다시 실행하세요. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean이 사용 중이어서 지금은 스스로 업데이트할 수 없습니다. |
| Running {0} with InstallerClean {1} instead. | 대신 InstallerClean {1} 버전으로 {0} 명령을 실행합니다. |
| The newer version couldn't be run. | 새 버전을 실행하지 못했습니다. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | InstallerClean {1} 버전으로 {0} 명령을 실행합니다. 실행이 끝나면 이 사본을 대체합니다. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | 이 버전에는 .NET Framework 4.8이 필요합니다. Microsoft에서 설치하고 PC를 다시 시작한 다음 InstallerClean을 다시 실행하여 업데이트하세요. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | 되돌리기는 간단합니다. {0}에서 {InstallerFolder}로 다시 옮기면 모든 것이 원래대로 돌아갑니다. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean이 백업 폴더를 더 이상 확인할 수 없어서, 중단했습니다. {0}을(를) 확인한 다음 명령을 다시 실행하세요. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | 다른 InstallerClean 프로세스가 단일 인스턴스 잠금을 보유하고 있습니다(앱 창, 다른 명령줄 실행 또는 InstallerClean 제거 프로그램). 종료 코드 75(일시적); 나중에 다시 시도해도 안전합니다. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | {2} {1}개 중 {0}개를 삭제한 뒤 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 2(일부 완료). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | {2} {1}개 중 {0}개를 {3}(으)로 이동한 뒤 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 2(일부 완료). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 파일을 삭제하기 전에 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 75(일시적). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | 파일을 이동하기 전에 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 75(일시적). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | 파일을 삭제하지 못하고 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 위에 나열된 파일을 삭제할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 1(오류). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | 파일을 삭제하지 못하고 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 위에 나열된 파일 {0}개를 삭제할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 1(오류). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | 파일을 이동하지 못하고 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 위에 나열된 파일을 이동할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 1(오류). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | 파일을 이동하지 못하고 중지됨: InstallerClean이 다른 InstallerClean이 작업 중이지 않다는 것을 더 이상 확신할 수 없었습니다. 위에 나열된 파일 {0}개를 이동할 수 없었습니다. 같은 명령을 다시 실행하세요. 종료 코드 1(오류). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean이 이 PC에 설치된 모든 프로그램을 보려면 관리자 권한이 필요한데, 관리자 권한으로 실행 중이 아니므로 검사하지 않습니다. 아무것도 변경하지 않았습니다. 관리자 명령 프롬프트에서 다시 실행하세요. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean이 {InstallerFolder}에 파일을 되돌려 놓으려면 관리자 권한이 필요한데, 관리자 권한으로 실행 중이 아니므로 아무것도 되돌려 놓지 않았습니다. 아무것도 변경하지 않았습니다. 관리자 명령 프롬프트에서 다시 실행하세요. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | 참고: 이벤트 로그 쓰기에 실패했습니다. 응용 프로그램 로그 권한 또는 그룹 정책을 확인하세요. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - {InstallerFolder} 정리 |
| Removes cached .msi and .msp files that no installed program still needs. | 설치된 어떤 프로그램도 더는 필요로 하지 않는 .msi/.msp 파일을 제거합니다. |
| Needs an elevated (administrator) prompt and won't scan without one. | 관리자 명령 프롬프트가 필요하며, 아니면 검사하지 않습니다. |
| Usage: | 사용법: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help     이 도움말 표시 (/?, -h도 사용 가능) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version  버전 출력 (-v도 사용 가능) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices  타사 고지 사항 출력 |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s         검사만 - 불필요한 파일 나열 |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d         불필요한 파일 영구 삭제 |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m         저장된 백업 폴더로 이동 |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m 경로    지정한 경로로 이동 |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli는 끝날 때까지 프롬프트를 붙잡고 있으므로<br>스크립트나 예약 작업이 이를 기다릴 수 있습니다. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | 폴더는 사용자별 저장. 예약 또는 SYSTEM 실행에는 /m 경로 필요. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | 검사하기 전에 InstallerClean의 새 버전이 있는지 확인합니다. 단, 실행하는<br>계정에서 “자동으로 업데이트 확인”이 꺼져 있으면 확인하지 않습니다. 명령줄<br>도구의 창이 화면에 있고 입력과 출력이 모두 리디렉션되지 않았다면,<br>업데이트하기 전에 묻고 1분 안에 아무도 응답하지 않으면 업데이트합니다. 그<br>밖의 경우, 예를 들어 로그온 여부와 관계없이 실행되도록 설정한 예약<br>작업에서는 묻지 않고 업데이트합니다. 업데이트 확인을 건너뛰려면<br>/noupdate를 추가하세요. |
| Exit codes: | 종료 코드: |
|   0   success: the run did what it was asked |   0   성공: 요청한 일을 했음 |
|   1   nothing processed: the run failed or was refused |   1   아무것도 처리되지 않음: 실행이 실패했거나 거부됨 |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   부분: 일부는 처리되고 일부는 안 됨 (실패 또는 Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  일시적: 일시적인 상황으로 실행이 차단됨 (메시지 참고) |
|   130 cancelled (Ctrl+C) |   130 취소됨 (Ctrl+C) |
