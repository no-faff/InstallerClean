<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <strong>한국어</strong> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>디스크 공간을 소리 없이 갉아먹는 숨겨진 Windows 폴더 <code>C:\Windows\Installer</code>를 안전하게 정리하는 오픈 소스 도구입니다.</strong></p>

<p align="center"><em>쓸 일은 가뭄에 콩 나듯. 어쩌면 공간이 좀 생길지도. 개운하게 떠나세요.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="라이선스: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub 릴리스"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-169k-brightgreen" alt="총 다운로드 수"></a>
</p>

- **무엇인가요:** `C:\Windows\Installer`는 `.msi` 패키지로 설치한 프로그램(예: Adobe Acrobat Reader, LibreOffice, 다른 소프트웨어가 함께 들여오는 Visual C++ 런타임)의 설치 관리자와 업데이트를 Windows가 보관해 두는 숨겨진 폴더입니다. 시간이 지나면 PC에서 더 이상 아무것도 필요로 하지 않는 파일이 쌓입니다. Windows에 들어 있는 디스크 정리와 저장 공간 센스는 이 폴더를 건드리지 않고, CCleaner나 BleachBit 같은 타사 정리 도구도 마찬가지입니다. InstallerClean은 그 한 가지 일만 합니다. 그런 파일을 찾아서 삭제하거나 백업으로 이동합니다.

- **잠깐 써 볼 만합니다:** [WinDirStat](https://github.com/windirstat/windirstat), WizTree, TreeSize 같은 디스크 공간 도구에서 `C:\Windows\Installer`가 크다는 것을 보셨거나 그냥 C: 드라이브에 공간이 더 필요하다면, 특히 한번 실행해 보세요. 열리면서 스스로 검사하며 보통 몇 초면 끝나고, 얼마나 비울 수 있는지 보여 줍니다. 파일 삭제는 클릭 한 번에 확인 한 번입니다. 직접 해 보세요. 대부분의 PC에는 비울 공간이 있고, 파일이 무엇인지 하나도 몰라도 됩니다.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-1-light.svg"><img src="docs/quotes/ko-1-light.svg" width="400" alt="Legally_Alienated, YouTube (영어 원문에서 번역): 와, 방금 디스크 공간을 200GB 가까이 확보했어요 - 10년 가까이 된 제 컴퓨터에서 디스크 공간이 어디로 가는지 몇 시간이나 찾아 헤맸는데 - 이제 알았으니 고칠 수 있네요, 정말 고마워요"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-2-light.svg"><img src="docs/quotes/ko-2-light.svg" width="400" alt="마음 따뜻한 후원자 (영어 원문에서 번역): 설치도 사용도 쉽고 설명도 명확해요. 잘 만들었네요!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-3-light.svg"><img src="docs/quotes/ko-3-light.svg" width="400" alt="마음 따뜻한 후원자 (영어 원문에서 번역): 1분 만에 12GB 아꼈음. 인정."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-4-light.svg"><img src="docs/quotes/ko-4-light.svg" width="400" alt="BSRider, r/sysadmin (영어 원문에서 번역): InstallerClean [...]을 쓰는 걸 추천합니다. CLI 전용 옵션(GUI를 원하면 포터블)이 있어서 예약된 작업으로 간단히 스크립트화할 수 있거든요 [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-5-light.svg"><img src="docs/quotes/ko-5-light.svg" width="400" alt="leehelck4606, YouTube (영어 원문에서 번역): 이걸로 4gb 확보함. 많진 않지만 조금이라도 도움 됨."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/ko-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/ko-6-light.svg"><img src="docs/quotes/ko-6-light.svg" width="400" alt="마음 따뜻한 후원자 (영어 원문에서 번역): 앱 고마워요! 이제 노트북을 계속 쓸 수 있어요!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-ko-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-ko-light.svg" />
    <img alt="공간을 확보한 보고서가 몇 건인지와 각각 얼마나 확보했는지를 보여 주는 막대그래프" src="docs/reports-ko-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **얼마나 비워지나:** 위 그래프는 앱에서 보낸 선택적 보고서의 결과입니다(모두 감사합니다). 공간을 확보한 <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> 가운데, 확보된 공간의 중앙값은 <!-- reports-median-start -->1.4GB<!-- reports-median-end -->입니다. 아마 있는 줄도 몰랐을 파일들이 그냥 자리만 차지하고 있던 것입니다. *전체* 컴퓨터의 <!-- reports-over5gb-start -->19.4%<!-- reports-over5gb-end -->가 5GB 이상을 되찾았고, 수백 GB를 비운 분도 있습니다. MSI 기반 소프트웨어를 많이 설치할수록 불필요한 파일도 많아집니다.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>클릭해서 보기</kbd> 보고서가 전체 다운로드 169,546건을 정확히 반영한다면 그래프가 어떻게 보일지</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-ko-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-ko-scaled-light.svg" />
      <img alt="보고서를 바탕으로 늘려 계산한, 공간을 확보했을 다운로드 수와 확보했을 용량을 보여 주는 막대그래프" src="docs/reports-ko-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**안전한가요:** 네. Windows Installer의 기록을 두 가지 방식으로 읽어 보았을 때 PC에 설치된 어떤 것도 그 파일을 필요로 하지 않는 것으로 나타날 때에만 목록에 올리며, 이동하거나 삭제하기 직전에 파일마다 한 번 더 확인합니다. 확정할 수 없는 것은 그대로 둡니다. [작동 방식](#작동-방식)에 자세한 내용이 있습니다. InstallerClean의 다운로드 횟수는 150,000회가 넘고, 6,000대가 넘는 PC가 첫 실행이 어땠는지를 담은 선택적이고 자세한 보고서를 보내 왔습니다. 사람들이 제기한 [이슈](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) 가운데 InstallerClean이 무언가를 망가뜨렸다는 것은 하나도 없습니다. 파일에 관해 틀린 적이 있다면 신중한 쪽으로 틀렸고, 그것은 고쳐졌습니다. WSUS나 공유 설치 지점으로 PC를 관리하신다면 [먼저 이것을 읽으세요](#sysadmins).
- **사용자에 대해서는 아무것도 모릅니다:** 오픈 소스(Apache 2.0)입니다. 계정도, 광고도, 추적도 없고, 백그라운드에서 도는 것도 없습니다. 실행할 때 GitHub에 새 버전이 있는지 확인하는데, 이는 끌 수 있습니다. 그리고 어떤 PC에서 처음 실행하면 그 실행이 어땠는지를 담은 익명 보고서를 한 건(드물게는 후속 보고서도 한 건) 보냅니다. 단, 결과 화면에서 체크 상자의 선택을 해제하면 보내지 않습니다.
- **받기:** [최신 릴리스를 다운로드하세요](../../releases/latest). 실행하고, [Windows가 표시하는 경고](#unknown-publisher)와 [관리자 권한 요청](#admin)을 클릭해 넘어가세요. 찾아낸 파일을 이동하거나 삭제하세요. 끝입니다.

[![Ko-fi에서 후원하기](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## 목차

- [아무도 알려주지 않는 폴더](#아무도-알려주지-않는-폴더)
- [도움을 찾아서](#도움을-찾아서)
- [InstallerClean이 하는 일](#installerclean이-하는-일)
- [스크린샷](#스크린샷)
- [작동 방식](#작동-방식)
- [다운로드](#다운로드)
  - [내려받은 파일을 직접 확인하기](#내려받은-파일을-직접-확인하기)
- [자주 묻는 질문](#자주-묻는-질문)
- [명령줄](#명령줄)
  - [WSUS나 공유 설치 지점으로 PC를 관리하는 경우](#sysadmins)
- [접근성](#접근성)
- [코드 서명 정책](#코드-서명-정책)
- [개인정보](#개인정보)
- [하지 않는 일](#하지-않는-일)
- [다른 선택지](#다른-선택지)
- [C:\Windows\Installer에서 파일이 사라졌다면](#recovery)
- [요구 사항](#요구-사항)
- [소스에서 빌드](#소스에서-빌드)
- [기여](#기여)
- [프로젝트 후원](#프로젝트-후원)
- [스타 히스토리](#스타-히스토리)
- [라이선스](#라이선스)

---

## 아무도 알려주지 않는 폴더

모든 Windows PC에는 `C:\Windows\Installer`라는 숨겨진 폴더가 있습니다. Windows Installer 방식을 사용하는 소프트웨어를 설치하거나, Microsoft Office, Adobe Acrobat, Visual Studio를 비롯한 `.msi` 기반 애플리케이션에 패치를 적용할 때마다, 그 설치 관리자나 `.msp` 패치 파일의 사본이 이 폴더에 들어가 그대로 남습니다.

새 패치가 옛 패치를 대체해도 둘 다 남습니다. 오래전에 제거한 소프트웨어의 설치 관리자도 마찬가지입니다. DISM은 전혀 다른 폴더를 위한 도구입니다. 시간이 지나면서 폴더는 1 GB, 5 GB, 20 GB, 50 GB로 점점 커집니다. MSI를 많이 쓰는 소프트웨어가 깔린 컴퓨터(Acrobat이 흔한 원인입니다)에서는 [100 GB를 넘기기도](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/) 합니다.

이들은 저절로 다시 차오르는 임시 파일이 아닙니다. 이미 없어진 소프트웨어의 오래된 설치 관리자, 여러 번에 걸쳐 대체된 패치 같은, 말 그대로 군더더기입니다. 한 번 사라지면 다시 돌아오지 않습니다.

InstallerClean은 불필요한 파일을 찾아 안전하게 제거합니다.

## 도움을 찾아서

이 폴더에 관해 한 번이라도 도움을 찾아본 적이 있다면, 그 과정이 어떻게 흘러가는지 아실 겁니다. `C:\Windows\Installer`에 180 GB를 떠안은 누군가가 정리 방법을 묻습니다. [디스크 정리를 돌려 보라는 답을 듣습니다](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). 해 봅니다. 600 MB가 비워지지만 그 폴더에서 나온 건 하나도 없습니다(디스크 정리는 `C:\Windows\Installer`를 건드리지 않으니까요). 그러고는 글타래가 조용해집니다.

> *“제가 찾은 글타래는 하나같이 문제를 해결하지 못하는 똑같은 방법만 권하다가, 그대로 대화가 끊겨 버립니다.”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (영어 원문에서 번역)

아니면 아예 건드리지 말라는 말을 듣기도 합니다. 어떤 글타래에서는 60 GB짜리 Installer 폴더를 가진 사람이 [“건드리지 마세요.”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/)라는 말을 들었습니다. 그럼 대신 어떻게 해야 하느냐고 묻자, 돌아온 답은 *“방금 말했잖아요.”*였습니다.

흔한 조언은 서로 다른 두 가지를 혼동합니다. 파일을 마구잡이로 지우면 그 파일이 속한 프로그램을 업데이트하거나 제거할 수 없게 됩니다. 컴퓨터에 설치된 어느 것에도 속하지 않는 파일, 또는 Windows가 대체되었다고 기록해 둔 파일만 제거하는 것은 그렇지 않습니다. InstallerClean이 하는 것은 후자입니다.

## InstallerClean이 하는 일

1. `C:\Windows\Installer`에서 `.msi`와 `.msp` 파일을 **검사**합니다
2. 무엇이 아직 필요한지 Windows Installer에 **물어보고**, 같은 기록을 레지스트리에서도 읽습니다
3. 프로그램이 아직 필요로 하는 모든 파일과, 두 읽기가 서로 결론을 내지 못한 것을 **그대로 둡니다**
4. **얼마를 확보할 수 있는지**와 얼마를 그대로 두는지 알려 줍니다. 모든 파일을 나열하는 세부 정보 창도 선택적으로 열 수 있습니다
5. 불필요한 파일을 **제거합니다**. 직접 고른 백업 폴더로 이동하거나, 영구 삭제합니다

## 스크린샷

<p>
  <img src="docs/screenshots/ko/01-initial-scan.webp" alt="검사가 끝날 때 InstallerClean 로고가 표시된 스플래시 화면" width="900"><br>
  <em>첫 검사.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/02-main-window.webp" alt="정리할 불필요한 파일 109개(5.56 GB)와 파일 34개 그대로 둠(785.8 MB)을 보여 주는 메인 창. 백업 폴더 입력란과 영구 삭제, 이동 버튼이 함께 있음" width="900"><br>
  <em>결과: 얼마를 제거할 수 있고, 얼마를 그대로 두었는지.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/03-details-safe-to-delete.webp" alt="안전하게 삭제할 수 있는 불필요한 파일 창에 제거 가능한 파일이 크기순으로 나열되어 있고, 각 파일을 제거할 수 있는 이유와 선택한 파일의 세부 정보가 함께 보임" width="900"><br>
  <em>제거할 수 있는 파일의 세부 정보. 각 파일이 필요 없는 이유와, 그 파일이 스스로 밝히는 내용.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/04-details-left-alone.webp" alt="그대로 둔 파일 창에 설치된 프로그램이 나열되어 있고, 선택한 패키지가 스스로 밝히는 세부 정보가 함께 보임" width="900"><br>
  <em>그대로 둔 파일의 세부 정보. Windows가 각 파일의 주인이라고 말하는 프로그램과, 그 파일이 스스로 밝히는 내용.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/05-move-dialog.webp" alt="파일 109개(5.56 GB)를 직접 고른 백업 폴더로 이동할지 묻는 이동 확인 창" width="900"><br>
  <em>어느 작업이든 실행 전에 확인을 거칩니다. 이동은 직접 고른 폴더에 파일을 백업해 둡니다. 아니면 영구 삭제하세요.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/06-moving.webp" alt="이동이 진행 중인 화면. 파일 109개 중 71개(61%), 지금 이동 중인 파일과 취소 버튼이 보임" width="900"><br>
  <em>이동이 진행 중일 때. 같은 드라이브 안이라면 즉시 끝납니다. 다른 드라이브로 옮기면 GB가 클수록 오래 걸립니다.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/07-success-done.webp" alt="5.56 GB를 확보했음을 보여 주는 성공 화면. 파일 109개를 백업 폴더로 이동했고, 모든 것이 괜찮다고 확신하게 되면 그 폴더를 삭제하라는 안내가 함께 보임" width="900"><br>
  <em>끝. 공간을 되찾았습니다. 모든 것이 괜찮다고 확신하실 때까지 파일은 백업되어 있습니다. 그런 다음 백업 폴더를 삭제하세요.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/ko/08-scanned-again-all-clean.webp" alt="다시 검사한 뒤 나타난 모두 깨끗합니다 화면: C:\Windows\Installer에 정리할 것이 없음" width="900"><br>
  <em>다시 검사한 뒤. 정리할 것이 남아 있지 않습니다.</em>
  <br><br>
</p>

## 작동 방식

Windows Installer는 프로그램을 설치할 때 설치 관리자(`.msi` 파일)의 사본을 `C:\Windows\Installer`에 보관하고, 업데이트(`.msp` 패치)를 적용할 때는 그 사본도 함께 보관합니다. 나중에 프로그램을 복구하거나 업데이트하거나 제거할 때마다 이 사본으로 작업하며, 그래서 설치가 끝난 뒤로도 한참 동안 남아 있습니다. 더 이상 아무것도 필요로 하지 않는 사본도 남습니다. 예를 들어 그 뒤에 제거한 프로그램의 사본이나, 더 새로운 업데이트가 대체한 옛 업데이트의 사본입니다.

InstallerClean이 파일을 안전하게 삭제할 수 있다고 목록에 올리는 이유는 둘 중 하나입니다:

- **고립됨:** PC의 어떤 것도 그 파일을 자기 것이라고 하지 않습니다. 설치된 어떤 프로그램도, 등록된 어떤 업데이트도 그 파일을 가리키지 않습니다.
- **대체됨:** 더 새로운 업데이트가 그 파일을 대체했다고 Windows가 기록해 두었고, 여기 있는 어떤 프로그램도 그 옛 파일로 되돌아갈 수 없습니다. Windows는 그런 파일을 그것이 속한 모든 프로그램이 제거되거나, 그 모든 프로그램에서 업데이트가 제거될 때까지 보관하므로, Adobe Acrobat을 한동안 써 온 PC에는 여러 개가 쌓여 있을 수 있습니다.

InstallerClean은 검사할 때 PC에서 Windows Installer가 기록을 가지고 있는 프로그램들을 알고 있으며, 아래 내용은 모두 그 프로그램들에 관한 것입니다.

### 어떤 파일을 아무도 필요로 하지 않는지 정하기

**Windows Installer에 물어보고, 같은 기록을 두 번째 방식으로 읽습니다.** `msi.dll`의 API를 통해 Windows Installer에, PC에 설치된 모든 프로그램(모든 계정의 것)과 각 프로그램에 등록된 모든 업데이트, 그리고 각각이 가리키는 캐시 파일을 물어봅니다. Windows는 더 없다고 할 때까지 이것들을 하나씩 건네주는데, 중간에 멈춘 목록은 끝까지 간 목록과 똑같아 보입니다. 그래서 InstallerClean은 같은 기록을 모든 계정의 레지스트리에서도 곧바로 읽습니다. 레지스트리 키는 목록 전체를 한 번에 건네주기 때문입니다. 그리고 레지스트리에는 이름이 있는데 첫 번째 읽기가 놓친 프로그램이 있으면 그것도 Windows에 물어봅니다. 두 번째 읽기는 파일을 ‘아직 필요함’ 쪽으로 더할 수만 있습니다.

**기록을 이름의 표기가 아니라 파일 자체와 맞춥니다.** 기록은 캐시 파일을 경로로 가리키는데, 같은 파일에 닿는 경로는 여러 가지일 수 있습니다(짧은 이름, 링크, 같은 폴더로 가는 다른 길). InstallerClean은 각 경로가 디스크에서 실제로 어느 파일인지 Windows에 물어보고, 이름이 아니라 파일끼리 비교합니다. Windows가 어떤 기록의 파일을 식별해 주지 않거나 기록된 경로가 어디를 가리키는지 말해 주지 않으면, 폴더를 나열해 찾은 파일 가운데 어느 것이든 그 기록이 뜻한 파일일 수 있으므로, 그 검사에서는 그 파일들을 하나도 목록에 올리지 않습니다.

**반대편에서도 물어봅니다.** 고립됨은 무언가가 없다는 사실로 판정되는데, InstallerClean이 기록을 찾지 못한 경우도 똑같아 보입니다. 그래서 주인 없는 설치 관리자를 목록에 올리기 전에, 파일을 열어 어느 프로그램용인지 읽고 그 프로그램이 설치되어 있는지 Windows에 묻습니다. 설치되어 있다면 파일은 남습니다. 단, 그 프로그램의 모든 설치본이 다른 파일을 쓴다는 것을 보일 수 있으면 예외입니다. 또 각 프로그램을 설치한 위치와도 그 파일을 비교하는데, 프로그램이 그곳으로 되돌아갈 수 있기 때문입니다. 주인 없는 업데이트 파일은 어느 업데이트인지 물어서, Windows에 그 업데이트가 아직 등록되어 있는 동안은 남깁니다. 단, 등록된 그 업데이트 자체의 캐시 사본이 다른 파일이고 그 파일이 있으면 예외입니다. 열거나 식별하거나 비교할 수 없는 파일은 남습니다. 제때 응답하지 않는 네트워크 드라이브나 공유 폴더는 그 검사에서는 포기합니다. 거기에 달려 있던 파일은 모두 남고, InstallerClean이 그 드라이브나 공유 폴더의 이름을 알려 주므로 응답하게 된 뒤 다시 검사하시면 됩니다.

**대체된 업데이트는 어떤 프로그램도 그것을 찾으러 되돌아갈 수 없을 때만 목록에 오릅니다.** 업데이트 하나가 여러 프로그램에 등록되어 있으면서 그중 한 프로그램에서만 대체되었을 수 있습니다. 그래서 대체됨 파일은 다음이 모두 갖추어졌을 때만 목록에 오릅니다:

- Windows가 그 업데이트를 제거할 수 없다고 기록해 두었습니다.
- PC의 모든 프로그램에 그 업데이트를 가지고 있는지 물어보았고, 어느 것에도 아직 적용되어 있지 않습니다.
- 업데이트 파일 자체가 이름을 밝힌 프로그램에도 물어보았습니다.
- 그 업데이트를 가지고 있거나 그 파일이 이름을 밝힌 프로그램 가운데 어느 것도, Windows가 제거할 수 있다고 말하는 업데이트를 가지고 있지 않습니다. 하나를 되돌리는 과정이 옛 파일을 다시 찾을 수 있기 때문입니다.
- 그 업데이트를 아직 적용할 수 있는 설치된 프로그램 가운데 그것이 없는 프로그램이 없습니다.

이 가운데 어느 하나라도 답할 수 없으면 파일은 남고, 검사가 어떤 프로그램이나 기록을 아예 확정하지 못했다면 그 검사에서는 대체됨 파일을 하나도 목록에 올리지 않습니다.

**충분히 읽지 못하면 아무것도 목록에 올리지 않습니다.** 프로그램이나 업데이트 목록이 읽을 수 없게 돌아오거나, Windows가 거부하거나, 끝나지 않으면, 다시 시도한 뒤에 검사를 멈춥니다. 폴더를 전부 나열할 수 없는 경우나, 기록이 폴더의 파일을 전혀 가리키지 않는 경우도 마찬가지입니다. InstallerClean은 이유를 알려 주고 아무것도 목록에 올리지 않습니다.

**바뀌고 있을 수 있는 것은 그대로 둡니다.** 기록을 읽기 전에 폴더를 나열하므로, 그 뒤에 추가된 파일은 후보가 되지 않습니다. 검사를 시작할 때 Windows Installer가 바쁘거나(Windows 업데이트나, 설치 또는 제거 중인 프로그램 때문에), 설치가 끝나지 않았거나, 폴더에 대한 변경이 재시작을 기다리고 있으면, 그 검사에서는 주인 없는 파일을 전부 그대로 두고 다시 검사하라고 알려 줍니다. 검사를 시작한 뒤에 바뀐 주인 없는 파일도 남는데, 파일의 시각과 NTFS 변경 저널로 판단하며, 변경 저널은 예전 시각을 단 채 복사되어 들어온 파일도 잡아냅니다. 검사 중에 PC의 시계가 뒤로 갔다면, 변경 저널에서 바뀌지 않은 것으로 나오는 주인 없는 파일만 목록에 오릅니다.

**`C:\Windows\Installer` 바로 아래의 `.msi`와 `.msp` 파일만 건드립니다.** 하위 폴더로는 들어가지 않으며, 링크이거나 Windows가 폴더 밖 어딘가로 풀이하는 파일은 그대로 둡니다.

<details>
<summary>이 앱이 사용하는 Windows Installer 호출</summary>

- `MsiEnumProductsEx`로 설치된 모든 프로그램을 나열하고, 제품 코드 하나를 주어 특정 프로그램이 설치되어 있는지 묻기도 합니다
- `MsiEnumPatchesEx`로 등록된 업데이트를 나열합니다. 프로그램별로도, PC 전체로도 나열합니다
- `MsiGetProductInfoEx`로 프로그램의 이름, 그 프로그램이 가리키는 캐시 파일, 그리고 같은 프로그램이 여러 번 설치된 것 중 하나인지를 읽습니다
- `MsiGetPatchInfoEx`로 업데이트의 상태, Windows가 그 업데이트를 제거할 수 있는지, 그리고 그 업데이트가 가리키는 캐시 파일을 읽습니다
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks`, `MsiSourceListGetInfo`로 각 프로그램을 어디에서 설치했는지를 읽습니다
- `MsiDeterminePatchSequence`로 대체된 업데이트가 그것을 가지고 있지 않은 프로그램에 여전히 적용될지를 묻습니다
- `MsiGetSummaryInformation`과 `MsiSummaryInfoGetProperty`로 업데이트 파일에서 어떤 프로그램에 적용할 수 있는지를 읽습니다
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch`, `MsiRecordGetString`으로 설치 관리자 파일에서 그 파일이 어느 프로그램용인지를 읽습니다

</details>

### 이동이나 삭제를 누르면

**먼저 다시 확인합니다.** 확인하실 때까지는 아무 일도 일어나지 않습니다. 확인하시면 InstallerClean은 Windows Installer가 바쁘지 않을 때까지 기다린 다음, 목록에 오른 모든 파일에 대해 판정 전체를 기록을 새로 읽어 다시 실행하며, 그동안 레지스트리에 있는 Windows Installer의 기록을 지켜봅니다. 확인하는 동안 기록이 바뀌면 다시 확인합니다. 두 번째 확인이 확정해 주지 않는 파일은 그대로 두며, 완료 화면에 그 수가 표시됩니다. 창은 Windows Installer를 시간이 얼마나 걸리든 기다리며, 그동안 취소 버튼이 있습니다. 명령줄은 최대 30분까지 기다립니다([스크립트로 만들기 전에](#스크립트로-만들기-전에)).

**그런 다음 파일을 한 번에 하나씩 처리합니다.** 파일마다 다음을 합니다:

1. 다른 어느 것도 읽거나 쓰거나 실행할 수 없도록 파일을 엽니다.
2. 파일을 제자리에서 삭제 대상으로 표시합니다.
3. Windows Installer의 기록이 바뀌지 않았는지, 아무것도 설치하고 있지 않은지 한 번 더 확인합니다.
4. 삭제가 진행되도록 합니다. 이동의 경우 그때는 파일이 이미 백업 폴더에 있습니다.

무언가 바뀌거나 잘못되면 파일을 제자리에 그대로 둡니다. Windows가 허용하지 않는 드문 경우에는 완료 화면에 파일이 어디에 있고 어디에 있어야 하는지 표시됩니다.

**이동이나 삭제가 진행되는 동안에는 PC가 절전 모드로 전환되지 않게 합니다.** Windows에 PC가 저절로 절전 모드로 전환되지 않도록 요청하고, 실행이 끝나면 그 요청을 거둡니다. 화면은 여전히 꺼질 수 있으며, 덮개를 닫거나 절전을 선택하면 PC는 여전히 절전 모드로 전환됩니다.

**이동은 직접 되돌려 놓을 수 있는 백업입니다.** 시작하기 전에 InstallerClean은 백업 폴더를 점검합니다. 전체 경로여야 하고, `C:\Windows\Installer`나 Windows 시스템 폴더 안이 아니어야 하며, 파일을 쓰고 다시 읽을 수 있는 곳이어야 하고, 다른 드라이브로 가는 경우에는 파일을 담을 여유 공간이 있어야 합니다. 같은 드라이브에서는 이동이 이름 바꾸기이므로, 백업을 삭제하기 전에는 공간이 돌아오지 않습니다. 다른 드라이브로는 파일마다 복사하고, 복사본이 온전하며 디스크에 기록되었는지 확인한 다음에야 원본을 지웁니다. 백업 폴더에 같은 이름의 파일이 이미 있으면 아무것도 덮어쓰지 않습니다. 둘 다 제자리에 두고 그 파일의 이름을 알려 주므로, 옮기는 모든 파일은 자기 이름 그대로 돌아갈 수 있습니다. 나중에 설치나 업데이트나 복구가 그중 하나를 필요로 하게 되면, 그 파일들을 `C:\Windows\Installer`에 되돌려 놓으시면 됩니다.

### 이동이나 삭제가 도중에 끊기면

**전원이 나가도** 아무것도 잃지 않습니다. 모든 파일은 제자리에 있거나, 삭제되었거나, 백업 폴더에 있습니다. 도중에 끊긴 이동은 파일을 두 곳에 남길 수 있습니다.

**파일에 표시를 하는 바로 그 순간 InstallerClean이 닫히거나 강제 종료되면,** Windows가 `C:\Windows\Installer`에서 그 파일의 이름을 지우지만, 파일 자체는 온전한 상태로 원래 이름 그대로 `C:\Windows\Installer\InstallerClean-temp` 안의 폴더에 보관됩니다. 지우지 마세요. Windows Installer가 아직 필요로 할 수 있습니다. InstallerClean은 다음 검사 때, 아무것도 목록에 올리기 전에, 그리고 제거될 때 그 파일을 되돌려 놓습니다. 그러지 못하면 그 파일의 이름과 있어야 할 곳을 알려 주므로, 직접 되돌려 놓으시면 됩니다.

3.9.0과 3.9.1 버전은 그런 파일을 되돌려 놓는 예약 작업을 만들었습니다. 이 버전은 만들지 않습니다. 되돌려 놓을 것이 남지 않은 그 작업은 지우고, 제거할 때는 전부 지웁니다.

## 다운로드

세 가지 빌드 중 하나를 고르세요:

- **Portable**(`InstallerClean-portable.exe`): 파일 하나입니다. 설치도, 제거 프로그램도 없습니다. 두 번 클릭하면 실행됩니다. 다음을 위해 어딘가에 두셔도 되고, 다 쓰셨으면 지우셔도 됩니다.
- **Setup**(`InstallerClean-3.9.2-setup.exe`): 일반 Windows 설치 관리자입니다. 시작 메뉴 항목과 제거 프로그램을 추가합니다. 프로그램 목록에 자리 잡고 있으니 여섯 달 뒤에도 찾기 쉽고, 소프트웨어를 자주 설치하고 제거하신다면 그보다 자주 실행하기에도 좋습니다.
- **CLI**(`installerclean-cli.exe`): 명령줄 버전만 따로 떼어 낸 파일 하나입니다. 설치도, 제거 프로그램도 없습니다. 클라이언트에 올려 검사나 정리를 실행하고 지우세요. 클라이언트에 데스크톱 앱을 두지 않고 작업만 하고 싶을 때를 위한, 스크립트와 예약 작업과 대규모 배포용입니다. 인수와 종료 코드는 [명령줄](#명령줄)을 참고하세요.

Setup의 파일 이름에는 버전 번호가 들어가므로, 내려받은 파일이 무엇인지 이름만 봐도 알 수 있습니다. CLI는 `installerclean-cli.exe`라는 평범한 이름을 그대로 유지하므로, 그 경로를 가리키는 예약 작업과 스크립트는 업데이트를 거쳐도 계속 동작합니다.

[릴리스 페이지](../../releases/latest)에서 내려받아 실행하세요. 서명되어 있지 않아 Windows가 “알 수 없는 게시자” 경고를 표시합니다. 무엇이 보이고 왜 안전한지는 [자주 묻는 질문](#unknown-publisher)에서 설명합니다.

앱은 시작할 때 자동으로 검사합니다. 결과를 살펴본 다음 **이동**이나 **영구 삭제**를 클릭하세요.

또는 [winget](https://learn.microsoft.com/windows/package-manager/winget/)으로 설치하세요:

```
winget install NoFaff.InstallerClean
```

또는 [Scoop](https://scoop.sh)으로 설치하세요:

```
scoop install installerclean
```

또는 [Chocolatey](https://community.chocolatey.org/packages/installerclean)로 설치하세요:

```
choco install installerclean
```

### 내려받은 파일을 직접 확인하기

InstallerClean은 서명되어 있지 않습니다. 실행하기 전에 확인해 보실 수 있는 것은 다음과 같습니다:

- 내려받는 파일마다 SHA-256이 해당 릴리스 페이지에 있어서, 내려받은 파일이 공개된 바로 그 파일인지 확인할 수 있습니다.
- 소스는 [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean)에 있습니다. 검사, 질의, 이동, 삭제, 설정, 재부팅 대기 확인 서비스는 `main`에 푸시할 때마다, 그리고 풀 리퀘스트마다 Windows에서 실행되는 자동화된 테스트 모음이 검증하며, 이 페이지 위쪽의 CI 배지가 그 결과를 알려 줍니다.
- 릴리스 빌드는 결정적입니다. 같은 소스, 같은 SDK, 같은 게시 플래그는 같은 바이트를 냅니다. 그리고 모든 빌드 입력이 해당 태그의 소스와 일치하지 않으면 릴리스에 태그를 달 수 없습니다. 그래서 태그를 체크아웃해 직접 빌드한 뒤 공개된 해시와 비교해 보실 수 있습니다. 그러는 데 필요한 것은 각 릴리스의 노트에 있습니다. 빌드에 쓴 SDK 버전, 그리고 기본값이 아닌 플래그로 빌드한 파일이 있다면 그 게시 플래그입니다. Setup은 SDK가 아니라 Inno Setup이 컴파일하므로, 해시를 재현하려면 같은 Inno Setup 버전과 함께 `scripts/compile-setup.ps1`을 통한 컴파일도 필요합니다. 이 스크립트는 Setup에 담기는 모든 파일에 커밋의 날짜와 시각을 붙입니다.
- GitHub, MajorGeeks, Softpedia를 통틀어 <!-- downloads-start -->169,000+<!-- downloads-end --> 회 내려받았습니다.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html)는 제출된 각 파일을 가상 머신에서 테스트하고, 자체 검토를 통과한 경우에만 목록에 올립니다.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks 인증 100% 클린" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml)는 검토한 뒤 스파이웨어와 애드웨어, 바이러스가 없음을 인증했습니다.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia 100% 무료 수상, 스파이웨어와 애드웨어와 바이러스가 없음을 인증" width="190"></a>

## 자주 묻는 질문

<a id="admin"></a>

**왜 관리자 권한이 필요한가요?** 두 가지 이유가 있습니다. `C:\Windows\Installer`는 누구나 읽을 수 있지만 바꿀 수 있는 것은 관리자뿐이라서, 그곳의 파일을 이동하거나 삭제하는 일과 그 안에 InstallerClean의 임시 폴더를 만드는 일에는 관리자 권한이 필요합니다. 그리고 관리자는 컴퓨터의 어느 계정으로 설치된 프로그램이든 Windows에 물어볼 수 있지만, 관리자가 아니면 그럴 수 없습니다. 관리자 권한 없이 실행하면, 파일이 아직 필요한지 판정하는 확인 안에서 Windows가 설치되어 있는 프로그램을 설치되어 있지 않다고 답하게 됩니다.

<a id="unknown-publisher"></a>

**왜 Windows가 “알 수 없는 게시자”라고 하나요?** InstallerClean이 코드 서명되어 있지 않은 데다, Windows는 인터넷에서 내려받은 파일에 표시를 남기기 때문입니다. 그래서 처음 실행할 때 SmartScreen이 “Windows의 PC 보호” 창을 띄우고 게시자를 알 수 없는 게시자로 표시하는 것이 보통입니다. 유료 서명 인증서는 해마다 비용이 들고, 저는 그 돈을 내느니 앱을 무료로 유지하고 싶습니다. 그래서 오픈 소스 소프트웨어에 무료로 서명해 주는 SignPath Foundation에 신청했고, InstallerClean은 승인되었습니다([코드 서명 정책](#코드-서명-정책) 참고). 인증서는 아직 발급되지 않았으니, 당분간은 **추가 정보**를 클릭한 다음 **실행**을 클릭하세요. 그렇게 해도 안전합니다. 소스 코드가 공개되어 있고, 내려받은 파일이 공개된 바로 그 파일인지 확인하는 방법은 [내려받은 파일을 직접 확인하기](#내려받은-파일을-직접-확인하기)에 있습니다.

**Windows 7이나 8에서 동작하나요?** 아니요. Windows 10 버전 1607 이상 또는 Windows 11이 필요합니다. 그보다 오래된 버전에는 Setup이 설치를 거부하고, Portable과 명령줄은 그렇다고 알려 주고 멈춥니다.

## 명령줄

`installerclean-cli.exe`는 명령줄 버전입니다. 같은 검사, 같은 이동, 같은 삭제를 창 없이 합니다. 작업을 다 마친 뒤에야 반환되므로, 스크립트나 예약 작업이 실행이 끝나기를 기다릴 수 있습니다.

### 플래그

| 플래그 | 하는 일 | 함께 받는 형태 |
|---|---|---|
| `/s` | 검사만 합니다. 제거할 파일을 이름, 크기, 이유와 함께 나열합니다. 아무것도 제거하지 않습니다. | |
| `/d` | 검사하고, 다시 확인한 다음, 불필요한 파일을 영구 삭제합니다. | |
| `/m` | 검사하고, 다시 확인한 다음, GUI에 저장된 폴더로 이동합니다. | |
| `/m 경로` | 검사하고, 다시 확인한 다음, `경로`로 이동합니다. `경로`는 `C:\Windows\Installer`와 Windows 시스템 폴더 바깥의 전체 경로여야 합니다. 공백이 들어 있으면 따옴표로 묶으세요. | |
| `--help` | 사용법을 출력하고 `0`으로 종료합니다. | `/?`, `-h` |
| `--version` | 버전을 출력하고 `0`으로 종료합니다. | `-v` |
| `--notices` | InstallerClean에 들어 있는 타사 저작물의 고지 사항과 라이선스를 출력하고 `0`으로 종료합니다. | |

플래그는 대소문자를 가리지 않으므로 `/s`와 `/d`뿐 아니라 `/S`와 `/D`도 됩니다. 이 플래그들은 한 번 실행에 하나뿐입니다. 여러 개를 함께 쓸 수 없고, `/s`와 `/d` 뒤에는 경로가 오지 않습니다. `/noupdate`는 그중 어느 것에든, 그 앞이나 뒤에 덧붙일 수 있습니다([스크립트로 만들기 전에](#스크립트로-만들기-전에)).

검사하는 모든 실행은 `/s`도 포함해, 먼저 중간에 끊긴 이동이나 삭제가 InstallerClean의 임시 폴더에 남겨 둔 설치 관리자 파일을 Windows가 허락하는 한 되돌려 놓고, 그 사실을 알려 줍니다. 그런 다음 `/d`와 `/m`은 창이 하는 것처럼 행동하기 전에 모든 파일을 다시 확인합니다([작동 방식](#작동-방식)).

인수 없이 실행하면 사용법을 출력하고 `1`로 종료하므로, 플래그를 잃어버린 예약 작업은 아무 일도 안 하면서 조용히 넘어가는 대신 눈에 띄게 실패합니다. 인식하지 못하는 플래그는 오류 한 줄과 사용법을 출력하고 역시 `1`로 종료합니다. 따옴표로 묶지 않아 공백이 들어간 이동 경로도 조용히 잘려 나가는 대신 같은 방식으로 거부되며, 따옴표로 묶으라고 메시지가 알려 줍니다.

### 종료 코드

도구가 `--help`에서 직접 설명하는 코드입니다:

| 코드 | 뜻 |
|---|---|
| `0` | 성공. 실행이 시킨 일을 했고 실패한 것이 없습니다. |
| `1` | 처리된 것 없음. 실행이 실패했거나 거부되었습니다. |
| `2` | 부분 처리. 일부는 처리되고 일부는 처리되지 않았습니다. 도중에 들어온 Ctrl+C나, 일부 파일을 처리한 뒤 Windows Installer가 30분 동안 계속 바빴던 경우도 여기에 들어갑니다. |
| `75` | 일시적 상태. 저절로 풀리는 무언가가 아무것도 처리되기 전에 실행을 막았습니다. 창이나 다른 InstallerClean 실행이 잠금을 쥐고 있거나, Windows Installer가 30분 동안 계속 바쁘거나, 기록이 확인할 때마다 바뀌거나, 폴더에 대한 변경이 재시작을 기다리는 경우입니다. 출력된 메시지가 어느 경우인지 알려 줍니다. |
| `130` | 아무것도 처리하기 전에 Ctrl+C로 취소되었습니다. |

`1`은 실패뿐 아니라 거부도 포함하며, 거부는 잘못이 아닙니다. 그저 가득 차 있는 대상 폴더나, 아무것도 건드리기 전에 앱이 읽지 못한 레지스트리 값이 모두 여기에 들어옵니다. `0`은 실패한 것이 없다는 뜻이지 남은 것이 없다는 뜻이 아닙니다. `--help`와 `--version`, 그리고 검사만 하는 실행은 검사가 파일 예순여덟 개를 찾았든 하나도 찾지 못했든 모두 `0`으로 종료하며, 행동하기 전의 확인이 더 이상 확정해 주지 않는 파일은 그대로 두고 알리기만 할 뿐 실패로 세지 않습니다.

### 이벤트 로그

검사, 삭제, 이동을 할 때마다 결과 항목 하나를 응용 프로그램 로그에 기록하고, 그 옆에 알림을 하나 이상 덧붙이기도 합니다. 이벤트 ID는 기계가 믿고 쓸 수 있는 고정된 약속이므로, RMM은 텍스트를 분석하지 않고 번호만으로 거를 수 있습니다:

| ID | 뜻 |
|---|---|
| `1000` | 성공 |
| `1002` | 부분 처리 |
| `2000` | 건너뜀, 일시적 상태 |
| `4000` | 심각한 실패 |
| `3000` | 알림: 검사가 설치된 모든 제품을 다루지는 못했습니다 |
| `3001` | 알림: Windows가 있다고 보는 파일이 폴더에 없습니다 |
| `3002` | 알림: InstallerClean이 확신할 수 없어 그대로 둔 파일이 있습니다 |
| `3003` | 알림: InstallerClean이 확신할 수 없어 그대로 둔 대체된 파일이 있습니다 |
| `3004` | 알림: 검사, 또는 이동이나 삭제 전이나 도중의 확인이 드라이브나 공유 폴더를 기다리기를 멈추고, 그것을 대조해야 했던 파일을 그대로 두었습니다 |
| `3005` | 알림: 명령줄 도구가 새 버전을 찾아 그 버전으로 명령을 실행하고 있습니다 |
| `3006` | 알림: 명령줄 도구가 새 버전으로 스스로 업데이트하지 못했습니다(이유 포함) |
| `3007` | 알림: 업데이트 중인 사본 대신 InstallerClean의 새 버전이 설치되지 않았습니다 |
| `3008` | 알림: 이전의 이동이나 삭제가 InstallerClean의 임시 폴더에 남겨 둔 파일을 Installer 폴더로 되돌려 놓았습니다 |
| `3009` | 알림: 이전의 이동이나 삭제가 InstallerClean의 임시 폴더에 남겨 둔 파일을 아직 되돌려 놓지 못했습니다 |
| `3010` | 알림: InstallerClean의 폴더, 또는 그것을 담은 NoFaff 폴더가 정션이나 심볼릭 링크라서 설정, 보고서, 충돌 로그를 저장하지 않았습니다 |

`3000`번대는 결과가 아니라 알림이며, 실행 결과로 치지 않습니다. 예외가 하나 있는데, 업데이트에 실패한 뒤 취소된 실행은 `3006`을 유일한 항목으로 기록합니다. 앱의 창도 `3008`과 `3009`를 기록하고, 창도 명령줄처럼 `3010`을 기록할 수 있으며, 둘 중 어느 쪽의 업데이트가 시작한 새 버전은 `3007`을 기록합니다. 항목 종류는 실행에 아무 문제가 없었으면 정보, 문제가 있었으면 경고이며, `4000`도 마찬가지입니다. 오류 수준으로는 아무것도 기록되지 않습니다. **이벤트 로그는 컴퓨터의 표시 언어가 무엇이든 언제나 영어입니다.** 그래서 알고 있는 문구로 거르면 대상이 일정합니다. 번역되는 쪽은 콘솔입니다. 콘솔은 컴퓨터 자체의 언어를 따르고, 크기와 날짜는 그 지역의 방식으로 적습니다.

### 사용 예

아무것도 제거하지 않고 검사 결과를 파일로 남기기:

```
installerclean-cli /s > audit.txt
```

CLI를 `C:\Tools`에 두고 매월 `D:\InstallerBackup`으로 이동하기:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

작업은 실행이 끝날 때까지 기다렸다가 종료 코드를 마지막 실행 결과로 기록하므로, RMM은 위의 코드를 기준으로 삼을 수 있습니다.

PowerShell에서는:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { '완료, 실패한 것 없음' }
    2       { '부분 처리, 출력을 확인하세요' }
    75      { '차단됨, 나중에 다시 시도하세요' }
    default { "실패 ($LASTEXITCODE)" }
}
```

### 스크립트로 만들기 전에

- **새로 설치하는 프로그램에 건네지는 옛 업데이트.** PC가 WSUS나 공유 설치 지점을 통해 업데이트를 받는다면, 먼저 [이 글](#sysadmins)을 읽으세요.
- **권한 상승이 필요합니다.** `/s`를 포함해 전부 그렇습니다. 권한이 상승되지 않은 프롬프트에서는 Windows가 시작을 거부하고 셸에 `740`을 돌려줍니다.
- **GUI에 저장된 폴더는 사용자별입니다.** SYSTEM이나 서비스 계정으로 도는 작업에는 보이지 않으므로, 그런 실행에서는 `/m 경로`를 넘겨야 합니다.
- **SYSTEM은 컴퓨터 계정으로 네트워크에 접근하므로**, `\\server\share` 같은 대상에는 그 계정에 권한을 주어야 합니다.
- **스스로 업데이트합니다.** 검사하기 전에 GitHub에서 새 버전이 있는지 확인하고, 있으면 내려받아 그 버전으로 명령을 실행합니다. 콘솔에서 물어볼 사람이 없으면(예약 작업이거나 출력이 리디렉션된 경우) 묻지 않고 업데이트합니다. 지금 버전을 유지하려면 `/noupdate`를 덧붙이거나, 작업이 실행되는 계정의 정보 창에서 자동 업데이트 확인을 끄세요.
- **`/d`와 `/m`은 Windows Installer를 기다립니다.** Windows Installer가 바쁘면(설치가 실행 중이거나 끝나지 않았거나, 설치 뒤에도 그 서비스가 계속 실행 중이면) 첫 파일 전에, 그리고 실행 중에 바빠질 때마다 다시 기다립니다. 쉬지 않고 30분 동안 바쁘면 실행이 멈춥니다. 아직 시도한 파일이 없으면 `75`, 파일이 실패했고 처리된 파일이 없으면 `1`, 일부 파일을 처리했으면 `2`입니다. 폴더에 대한 변경이 재시작을 기다리는 경우는 기다리지 않고 곧바로 `75`로 종료합니다. 예약 작업이나 RMM 작업에는 30분을 한참 넘는 제한 시간을 주세요.
- **`/s`는 데스크톱 앱과 나란히 실행됩니다.** 컴퓨터 전체에 걸리는 잠금을 잡지 않으므로, 앱이 열려 있는 동안에도 검사할 수 있습니다. 그 순간 다른 InstallerClean 실행이 파일을 되돌려 놓고 있다면, `/s`는 최대 1분까지 기다린 다음 어느 쪽이든 검사합니다. `/d`와 `/m`은 잠금을 잡으며, 앱의 창이 열려 있거나 다른 InstallerClean 실행이나 제거 프로그램이 잠금을 쥐고 있으면 곧바로 `75`로 종료합니다.
- **모든 출력이 stdout으로 나가며**, 일단 시작한 뒤에는 오류도 마찬가지입니다. 텍스트를 분석하지 말고 종료 코드를 기준으로 삼으세요. 실행할 수 없는 PC에서의 거부(1607보다 오래된 Windows 10, 또는 .NET Framework 4.8이 없는 경우)와 옆에 심어 둔 구성 파일에 대한 거부는 stderr로 나가고 `1`로 종료합니다.
- **이동은 이름을 바꾸는 대신 거부합니다.** 대상 폴더에 같은 이름의 파일이 이미 있으면 그 파일은 캐시에 남고 출력에 이름이 나오며, 나머지는 그대로 이동합니다. 모든 파일의 이름이 겹치는 실행은 아무것도 처리하지 못하고 `1`로 종료합니다.
- **백업 폴더를 비워 주는 것은 아무것도 없습니다.** `/m`은 더하기만 합니다. 그 폴더는 직접 따로 치워 주셔야 합니다.
- **`taskkill /pid`는 정상적인 취소가 아닙니다.** 단일 인스턴스 잠금은 다음 실행 때 복구됩니다. 파일에 표시가 되어 있는 동안 종료된 실행은, 다음 검사가 그 파일을 되돌려 놓을 때까지 InstallerClean의 임시 폴더에 그대로 남겨 둡니다.
- **첫 실행은 이벤트 로그 원본을 등록합니다.** 위치는 `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`입니다. 그대로 두세요. 이벤트 뷰어는 항목의 설명을 그 원본을 통해 읽으므로, 원본을 지우면 도구가 이미 기록해 둔 모든 항목이 원본을 알 수 없다는 오류로 바뀝니다.

### 왜 `installerclean.exe`가 아니라 `installerclean-cli`인가요

`InstallerClean.exe`는 창이며 명령줄 인수를 무시합니다. `installerclean-cli.exe`는 진짜 콘솔 프로세스라서, 끝날 때까지 프롬프트를 붙잡고 다른 프로그램과 똑같이 출력을 리디렉션하거나 파이프로 넘길 수 있습니다. Setup은 둘 다 설치합니다. Portable 다운로드에는 GUI만 들어 있습니다. 창 없이 명령줄만 원하신다면 [릴리스 페이지](../../releases/latest)에서 `installerclean-cli.exe`만 따로 내려받으세요.

<a id="sysadmins"></a>
### WSUS나 공유 설치 지점으로 PC를 관리하는 경우

*PC가 업데이트를 Windows Update나 프로그램 자체의 업데이트 도구로만 받는다면 해당되지 않습니다. 그런 곳은 프로그램에 가장 새 업데이트를 건네고, 가장 새 것은 동작합니다.*

**어떤 일이 생길 수 있나.** InstallerClean은 검사할 때 PC에 있는 프로그램을 확인합니다. 그 뒤에 프로그램을 설치하거나 다시 설치했는데, 더 새로운 업데이트가 대체한 옛 업데이트가 건네지면, Windows가 보관해 둔 그 옛 업데이트의 사본이 사라졌기 때문에 설치가 실패할 수 있습니다. 관련되는 것은 대체됨으로 목록에 오른 파일뿐입니다. 이 일은 그렇게 되도록 만든 테스트용 프로그램으로만 일어나게 해 보았고, 보고된 적은 없습니다.

**해당되는지.** PC에 새로 설치하는 프로그램이 이미 대체된 옛 업데이트가 아직 남아 있는 곳에서 업데이트를 받는다면 해당됩니다:

- Updates 폴더가 있는 공유 설치 지점(Office 2007, 2010, 2013, 2016은 이렇게 설정할 수 있습니다)
- 대체된 업데이트가 아직 승인되어 있는 WSUS나 Configuration Manager
- 정해진 `.msp` 업데이트 목록을 설치하는 스크립트나 패키지
- 정리한 뒤에 설치한 프로그램에 직접 적용하는 옛 업데이트 파일

**어떻게 하나.** 다음 중 하나입니다:

- 먼저 옛 업데이트, 곧 대체된 업데이트를 설치 폴더, WSUS 승인, 업데이트 목록에서 빼고 현재 것만 남긴 다음 InstallerClean을 실행하세요. WSUS에서는 대체된 업데이트를 거부할 수 있고, Configuration Manager는 정해진 시간이 지나면 그것들을 만료시키며, Office 2013과 2016은 Microsoft가 최신 업데이트 목록을 제공합니다.
- 또는 이동을 쓰고 백업을 보관하세요. 그 뒤 설치가 실패하면 파일을 `C:\Windows\Installer`에 되돌려 놓고 설치를 다시 실행하세요.
- 또는 그 PC에서는 InstallerClean을 쓰지 마세요.

## 접근성

InstallerClean은 키보드만으로도, 스크린 리더와 함께도 완전히 사용할 수 있도록 만들어졌습니다.

- **전체를 키보드로 조작할 수 있습니다.** 앱이 하는 모든 일을 키보드로 할 수 있고, 세부 정보 창의 열도 키보드로 정렬할 수 있어서 마우스가 필요한 곳이 없습니다. 제목 표시줄 버튼은 Windows의 것과 똑같이 동작하며 Alt+Space나 Alt+F4로 쓸 수 있습니다. 키보드 포커스는 어디로 가든 항상 보입니다.
- **내레이터와 음성 액세스.** 모든 컨트롤에 레이블이 붙어 있고, 버튼에 보이는 단어가 곧 음성으로 그 버튼을 실행하는 단어입니다. 이동이나 삭제가 끝나면 그 결과를 소리 내어 읽어 줍니다.
- **읽기 좋게 만들어졌습니다.** 텍스트는 어두운 테마 전반에서 WCAG AA 명암 대비 기준을 충족합니다.

여기서 무언가 불편을 준다면 [이슈를 열어 주세요](../../issues). 저는 접근성 문제를 버그로 다룹니다.

## 코드 서명 정책

InstallerClean은 [SignPath Foundation](https://signpath.org)의 무료 코드 서명 대상으로 승인되었습니다. 오픈 소스 소프트웨어에 서명을 해 주어, 그 소프트웨어가 알 수 없는 게시자로부터 여러분의 컴퓨터에 도착하는 일이 없도록 해 주는 프로그램입니다. 인증서 자체는 아직 발급되지 않아서, 지금 여기 있는 파일들은 서명되어 있지 않고 Windows가 경고를 냅니다.

발급되면 각 릴리스에는 SignPath가 요청하는 문구가 붙습니다. free code signing provided by SignPath.io, certificate by SignPath Foundation입니다. 인증서는 제 것이 아니라 재단의 것입니다. 인증서는 법인에 발급되어야 하는데, 한 사람이 만드는 프로젝트는 법인이 아니기 때문입니다. 그렇다고 InstallerClean이 재단의 것이 되는 것도 아니고, 서명 말고 다른 부분에 재단이 관여하는 것도 아닙니다.

**역할.** InstallerClean의 관리자는 한 사람입니다. 커밋하는 사람과 검토하는 사람, 곧 프로젝트에 코드를 넣을 수 있는 사람은 접니다. 승인하는 사람, 곧 릴리스에 서명하도록 허가할 수 있는 사람도 접니다.

## 개인정보

InstallerClean을 어떤 PC에서 처음 실행하면 결과 화면에 “익명 보고서 보내기” 체크 상자가 나타나고, 선택을 해제하지 않으면 그 화면을 닫을 때 보고서가 전송됩니다. 드물게는 이후의 실행에서 후속 보고서를 한 건 더 보낼지 묻기도 합니다. 첫 실행에서 그대로 둘 수밖에 없었던 파일을 두 번째에는 정리할 수 있었는지 알기 위해서입니다. 보고서에는 검사가 무엇을 찾았는지, 무엇을 왜 그대로 두었는지, 이동하셨는지 삭제하셨는지, 그래서 얼마나 확보되었는지, 얼마나 걸렸는지, 무엇이 실패했는지, 그리고 앱의 버전과 읽으신 언어, Windows에 설정된 언어, Windows 버전, 보고서마다 만들어지는 무작위 코드가 담깁니다. 이 코드는 같은 보고서가 여러 번 전송되어도 한 번만 집계되게 하기 위한 것입니다. 파일 이름도, 폴더 이름도, 계정 이름도, 컴퓨터를 식별할 수 있는 것도, 보고서 두 건을 서로 엮을 수 있는 것도 들어가지 않습니다. 체크 상자 옆의 작은 “i”에는 보고서에 담긴 항목이 나열되고, “보내는 내용 그대로 보기”를 누르면 보고서 자체를 볼 수 있습니다. 이 페이지 맨 위의 그래프는 이 보고서들로 그린 것이라, 사람들이 실제로 얼마나 많은 공간을 되찾고 있는지 누구나 볼 수 있습니다. 또 이 보고서들 덕분에 제 것이 아닌 컴퓨터에서 앱이 제대로 돌아가는지, 그리고 무엇을 그대로 두고 있는지 알 수 있습니다.

광고는 없습니다. 그 밖의 연결은 앱을 시작할 때의 버전 확인(GitHub에 보내는 요청 한 번으로, 정보 창에서 끌 수 있습니다), 그리고 GitHub과 마음이 내키면 후원하실 수 있는 페이지로 이어지는 버튼뿐입니다. 전체 [개인정보 처리방침](PRIVACY.md)은 여기 있습니다(영어).

## 하지 않는 일

- WinSxS(`C:\Windows\WinSxS`)는 규칙이 다른 별개의 폴더입니다. 그 폴더는 권한이 상승된 프롬프트에서 `Dism /Online /Cleanup-Image /StartComponentCleanup`을 실행하세요.
- 백그라운드 서비스도, 자동 정리도 없습니다. 앱은 직접 실행하실 때만 동작합니다.
- 설치된 프로그램이나 Windows Installer 데이터베이스를 바꾸지 않고 읽기만 합니다. 레지스트리에는 두 가지를 씁니다. 하나는 InstallerClean의 항목이 Windows 이벤트 로그에 나타나게 하는 일회성 이벤트 원본 등록으로, 명령줄 도구와 앱 가운데 가장 먼저 항목을 기록하는 쪽이 등록합니다. 다른 하나는 그 PC가 첫 실행을 마쳤음을 기록하는 값으로, 이 값 덕분에 첫 익명 보고서는 한 번만 제시됩니다.
- 앱이 스스로 맺는 연결은 두 가지입니다. 실행할 때 GitHub 릴리스 페이지에 새 버전이 있는지 잠깐 확인하는 것(정보 창에서 끌 수 있습니다), 그리고 어떤 PC의 첫 실행에 관한 익명 보고서와 드물게 보내는 후속 보고서 한 건(실행에 관한 숫자이며, 사용자나 파일의 이름은 들어가지 않습니다)으로, 체크 상자의 선택을 해제하면 보내지 않습니다. 나머지는 모두 사용자가 요청하실 때만 일어납니다. GitHub 문서와 후원 페이지로 가는 링크(클릭하면 브라우저에서 열립니다)입니다.
- 툴바도, 끼워 파는 소프트웨어도, 애드웨어도 없습니다.

## 다른 선택지

이 폴더를 전에 검색해 본 적이 있다면, 십중팔구 찾으셨을 도구는 [PatchCleaner](https://www.homedev.com.au/free/patchcleaner)일 겁니다. 이 일을 먼저 했고, InstallerClean이 있기 전 십 년 동안 해 왔고, 지금도 잘 돌아가고 있으며, PatchCleaner가 없었다면 InstallerClean도 없었을 겁니다.

제가 InstallerClean을 만든 것은 PatchCleaner가 비공개 소스이고, 2016년 3월 이후로 업데이트가 없으며, 기본적으로 Adobe 파일을 제외하기 때문입니다. 그 제외에는 그럴 만한 이유가 있고, HomeDev는 당시 릴리스 노트에 그 이유를 분명하게 밝혔습니다:

> *“PatchCleaner의 이전 버전에는 Adobe Acrobat Reader 패치를 필요 없는 것으로 잘못 판정하는 알려진 문제가 있습니다. Adobe는 자동 업데이트에 자체적인 방식을 쓰기 때문에, PatchCleaner가 설치 관리자 디렉터리에서 ‘고아’ 패치를 제거하면 Adobe Reader 자동 업데이트가 더 이상 제대로 설치되지 않습니다.”*
>
> [PatchCleaner 릴리스 노트, 버전 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (영어 원문에서 번역)

그와 함께 들어간 필터는 파일의 메타데이터와 서명에서 “Acrobat”이라는 단어를 찾습니다. Acrobat이 가장 큰 골칫거리인 컴퓨터에서는, 바로 그것이 공간의 대부분일 수 있습니다:

> *“고아가 된 `.msp` 파일을 지우려고 PatchCleaner를 받았는데, 이걸로는 250 MB밖에 못 비운다네요. 파일 중 29 GB가 ‘필터로 제외’되어서, PatchCleaner는 별 도움이 안 되는 것 같습니다.”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (영어 원문에서 번역)

여기서 두 도구의 차이는 각자 Windows에 무엇을 물어보는가이지, Adobe를 두고 의견이 다른 것이 아닙니다. 제품에 *적용된* 패치를 담은 Windows의 목록에는 더 새로운 패치가 교체한 패치가 빠져 있습니다. 그래서 그 목록을 읽는 도구에게는 대체된 패치의 파일이 다른 파일과 똑같이, 어느 것에도 속하지 않는 파일로 보입니다. Adobe 것을 이름으로 붙잡는 것이 바로 그 제외 필터입니다. InstallerClean은 대신 Windows에 패치의 상태를 물어보므로, 대체된 패치는 대체됨이라는 이름표를 달고 나오며, 그 파일을 어떻게 할지는 이름이 무엇이냐가 아니라 Windows가 그 패치에 관해 기록해 둔 내용으로 정해집니다. 둘을 비교하면 다음과 같습니다:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| 최종 업데이트 | 2026년(활발히 개발 중) | 2016년 3월 3일 |
| 소스 코드 | 오픈 소스(Apache 2.0) | 비공개 소스 |
| 런타임 | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | `msi.dll`의 Windows Installer API(프로세스 내) | Windows Installer COM(VBScript를 통한 프로세스 외부) |
| 대체된 패치 | Windows Installer의 패치 기록으로 식별 | 주인 없는 파일과 구분하지 않음 |
| Adobe 파일 | 대체된 패치를 감지하고 이름표를 붙임 | 이름 필터로 제외, 기본으로 켜져 있음 |

> **`Win32_Product`에 관한 참고:** 설치된 제품을 나열하는 흔하지만 결함 있는 방법이 `Win32_Product`(WMI)이며, 이는 열거 도중 [모든 제품에 대해 MSI 복구 작업을 일으킵니다](https://gregramsey.net/2012/02/20/win32_product-is-evil/). InstallerClean과 PatchCleaner 둘 다 이를 피합니다. InstallerClean은 `msi.dll`에 있는 Windows Installer API를 호출하고, PatchCleaner는 Windows Installer COM 개체를 쓰는 도우미 스크립트를 실행합니다. 그 스크립트의 이름이 `WMIProducts.vbs`라서 달리 보이지만, 그 파일은 Microsoft가 내놓은 예제 스크립트를 고친 것이고, WMI가 아니라 Windows Installer에 물어봅니다. 오해를 부르는 것은 그 이름뿐입니다.

<a id="recovery"></a>
## `C:\Windows\Installer`에서 파일이 사라졌다면

Windows는 그 폴더의 파일을 해당 프로그램을 업데이트하거나 복구하거나 제거할 때만 필요로 합니다. 파일이 없을 때 어떻게 되는지는 파일 종류에 따라 다릅니다:

- **설치 파일** (`.msi`): Windows는 접근할 수 있다면 대신 프로그램의 원래 설치 파일을 사용합니다. 접근할 수 없다면 그 단계는 실패하고 프로그램은 원래 상태 그대로 남습니다.
- **업데이트** (`.msp`): 복구나 나중 업데이트의 제거로 그 업데이트가 조용히 취소될 수 있고, 프로그램은 수정 사항을 잃습니다.

InstallerClean은 필요 없는 파일만 안전하게 삭제할 수 있다고 목록에 올리지만, 파일이 사라진 것을 알아볼 수는 있습니다. 그래서 그런 파일을 찾으면 경고 삼각형과 이곳으로 오는 링크를 함께 표시합니다. 없는 `.msi` 파일을 되돌리려면 다음과 같이 하세요:

1. 설치된 프로그램의 버전 번호를 확인하세요(설정, 앱, 설치된 앱).
2. 제작사에서 **그 버전의** 설치 관리자를 내려받으세요. 더 새로운 것으로는 되지 않고, 먼저 제거해 보는 것도 마찬가지입니다. 둘 다 계속 진행하려면 설치되어 있는 것을 먼저 없애야 하는데, 없애는 그 단계가 바로 사라진 파일을 필요로 하는 단계이기 때문입니다.
3. 설치 관리자의 이름이 `.msi`로 끝나면 시작 메뉴를 열고 `cmd`를 입력한 다음, 명령 프롬프트를 마우스 오른쪽 단추로 클릭해 관리자 권한으로 실행을 선택하세요. 그런 다음 내려받은 파일의 경로를 넣어 다음과 같이 입력하세요:

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   설치 관리자를 평소처럼 여는 것으로는 되지 않습니다. 대신 Windows가 원본이 어디 있는지 묻습니다.
4. 이름이 `.exe`로 끝나면 실행한 뒤 복구 옵션이 있으면 복구를 선택하세요.
5. InstallerClean에서 다시 검사하세요. 파일이 돌아오면 경고가 사라집니다.

이렇게 하면 파일이 되돌아오고 설정은 그대로 남아야 하지만, Microsoft가 보장하지는 않습니다. 아래는 Microsoft가 직접 내놓은 더 자세한 설명입니다:

<details>
<summary>Microsoft의 더 자세한 입장</summary>

*아래 Microsoft 인용문은 영어 원문 그대로 싣습니다.*

전체 안내: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*바로 드러나지 않을 수 있습니다:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*파일은 컴퓨터마다 고유하므로 다른 PC에서 복사해 올 수 없습니다:*
> "Missing files cannot be copied between computers because the files are unique."

*파일이 사라지기 전에 만들어 둔 백업이 있다면, Microsoft는 네 가지 경로를 이 순서로 제시합니다:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*그리고 네 가지 모두에 걸리는 조건입니다. 이것은 시스템 백업에 관한 이야기이지, 직접 파일을 옮겨 두신 폴더에 관한 이야기가 아닙니다. 그쪽은 그대로 다시 복사해 넣으시면 되고, 폴더에 복사할 때 Windows가 표시하는 관리자 권한 요청을 확인해 주시면 됩니다.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*권장되는 복구 방법과, 그 가차 없는 한계:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

InstallerClean 때문에 파일이 사라진 것이라면, 저는 그 사실을 알고 싶습니다. [이슈를 열어 주시면](../../issues) 고치겠습니다.

## 요구 사항

- Windows 10(버전 1607 / 빌드 14393 이상) 또는 Windows 11
- .NET Framework 4.8. Windows 10에는 버전 1903부터 포함되어 있고 Windows 11에는 항상 들어 있습니다. 이보다 이전의 Windows 10에 없다면, Setup과 앱이 그렇다고 알려 주고 Microsoft 다운로드 페이지로 연결합니다.
- 64비트 Windows. Setup은 32비트에 설치되지 않으며, 그렇다고 알려 줍니다.
- 관리자 권한. Setup에도 앱에도 필요합니다(`C:\Windows\Installer`를 바꿀 수 있는 것은 관리자뿐입니다)

Setup, Portable, CLI 빌드 선택지는 [다운로드](#다운로드)를 참고하세요.

## 소스에서 빌드

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

테스트를 실행하려면:

```
dotnet test src/InstallerClean.Tests/
```

## 기여

버그를 찾았거나 제안할 것이 있나요? [이슈를 열](../../issues)거나 [토론](../../discussions)을 시작하세요. 풀 리퀘스트는 환영합니다. 제출하기 전에 `dotnet test`를 실행해 주세요.

앱, 설치 관리자, 명령줄, 그리고 이 README는 17개 언어로 나오며, 아랍어 README도 따로 있습니다. 앱과 설치 관리자와 명령줄에서, 일본어와 네덜란드어는 coolvitto와 RijckAlex가 완성본을 기여해 주셨고, 이탈리아어는 제 기계 번역을 bovirus가 고치고 승인해 주신 것입니다. 세 분 모두 원어민입니다. 나머지는 제 기계 번역입니다. README는 모든 언어에서 제가 직접 썼습니다. 공을 많이 들였지만 완벽하지는 않을 것이고, 원어민이 하나하나 확인해 줄 때까지 붙들어 두기보다 있는 그대로 내보내기로 했습니다. 영어와 이 언어들 가운데 하나를 하실 줄 알고 더 나아질 만한 부분을 발견하셨다면, [이슈](../../issues/new?template=translation_review.md)나 풀 리퀘스트, 또는 [토론](../../discussions)으로 알려 주시면 정말 감사하겠습니다.

## 프로젝트 후원

InstallerClean이 공간을 좀 비워 주었고 마음이 내키신다면, [작은 후원](https://nofaff.netlify.app/support)은 정말 큰 힘이 됩니다. 앱 안에 같은 곳으로 이어지는 ❤️ 버튼이 있습니다. 금액이 얼마든 감사히 받겠습니다. 지금까지 후원해 주신 모든 분께 정말 감사드립니다. 아주 많은 품이 든 일이었고, 그만한 값어치가 있었다니 기쁩니다.

## 스타 히스토리

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="시간에 따른 InstallerClean의 GitHub 스타 수 꺾은선 그래프" src="docs/star-history-light.svg" width="800" />
</picture>

## 라이선스

[Apache 2.0](LICENSE)

InstallerClean에는 다른 프로젝트의 글꼴, 아이콘, 코드가 들어 있으며, 각각 자체 라이선스를 따르고 모두 [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES)에 나열되어 있습니다. 모든 다운로드에 그 파일의 내용이 들어 있습니다. 앱은 정보 창에서 이를 보여 주고, `installerclean-cli --notices`가 출력합니다.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). 즐겨 보세요!
