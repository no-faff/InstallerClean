<p align="center">
  <a href="README.md">English</a> · <strong>简体中文</strong> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>一款开源工具，用来安全清理 <code>C:\Windows\Installer</code>——这个悄悄蚕食您磁盘空间的 Windows 隐藏文件夹。</strong></p>

<p align="center"><em>难得用上一回。说不定能省点空间。清清爽爽，继续前行。</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="许可证：Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub 版本"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-173k-brightgreen" alt="总下载量"></a>
</p>

- **这是什么：** `C:\Windows\Installer` 是一个隐藏文件夹，Windows 在里面存放通过 `.msi` 安装包安装的程序的安装程序和更新，这类程序有 Adobe Acrobat Reader、LibreOffice，以及其他软件自带的 Visual C++ 运行库。时间一长，里面会积下电脑上已经没有任何东西需要的文件。Windows 自带的磁盘清理和存储感知不碰它，CCleaner、BleachBit 这类第三方清理工具也不碰。InstallerClean 只做这一件事：找出这些文件，把它们删除，或者移动到备份文件夹。

- **值得花几分钟：** 运行一下，尤其是当 [WinDirStat](https://github.com/windirstat/windirstat)、WizTree 或 TreeSize 这类磁盘空间工具让您看到 `C:\Windows\Installer` 很大，或者您只是需要 C: 盘有更多空间时。它打开时会自己扫描，通常几秒钟就好，并显示能释放多少。删除文件只需点一下，再点一下确认。试试看：大多数电脑都有空间可释放，而且您不需要知道这些文件是什么。

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-1-light.svg"><img src="docs/quotes/zh-CN-1-light.svg" width="400" alt="Legally_Alienated, YouTube（译自英文原帖）：哇，刚刚腾出了将近 200GB 的磁盘空间。我花了好几个小时想弄清楚这台快 10 年的老机器空间都去哪儿了，现在终于知道了，也能解决了，太感谢了"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-2-light.svg"><img src="docs/quotes/zh-CN-2-light.svg" width="400" alt="一位好心的捐赠者（译自英文原帖）：安装和使用都很简单，说明也很清楚。干得好！"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-3-light.svg"><img src="docs/quotes/zh-CN-3-light.svg" width="400" alt="一位好心的捐赠者（译自英文原帖）：1 分钟帮我省出 12 GB。牛。"></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-4-light.svg"><img src="docs/quotes/zh-CN-4-light.svg" width="400" alt="BSRider, r/sysadmin（译自英文原帖）：我建议用 InstallerClean [...]，它有纯命令行版本（想要界面的话有便携版），可以直接用计划任务写成脚本运行 [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-5-light.svg"><img src="docs/quotes/zh-CN-5-light.svg" width="400" alt="leehelck4606, YouTube（译自英文原帖）：用这个腾出了 4 gb。不多，但能省一点是一点。"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/zh-CN-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/zh-CN-6-light.svg"><img src="docs/quotes/zh-CN-6-light.svg" width="400" alt="一位好心的捐赠者（译自英文原帖）：谢谢这个应用！现在我的笔记本电脑还能继续用了！"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-zh-CN-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-zh-CN-light.svg" />
    <img alt="柱状图，显示有多少份报告清出了空间，以及各自清出了多少" src="docs/reports-zh-CN-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **能腾出多少空间：** 上面的图表来自通过应用发送的可选报告（谢谢大家）。在释放了空间的那 <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> 当中，释放空间的中位数是 <!-- reports-median-start -->1.4 GB<!-- reports-median-end -->。这些文件您很可能根本不知道它们的存在，它们只是白白占着空间。在*所有*机器中，有 <!-- reports-over5gb-start -->19.1%<!-- reports-over5gb-end --> 清出了 5 GB 或更多，还有一些人释放了数百 GB。安装的 MSI 软件越多，不需要的文件就越多。
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>点击查看</kbd> 如果报告能准确反映全部 173,638 次下载，图表会是什么样</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-zh-CN-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-zh-CN-scaled-light.svg" />
      <img alt="柱状图，按报告等比例放大，显示有多少次下载会清出空间，以及各自会清出多少" src="docs/reports-zh-CN-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**是否安全：** 是的。只有当 Windows Installer 的记录（用两种方式读取）表明这台电脑上没有任何东西需要某个文件时，它才会把该文件列出来，并且在移动或删除每个文件之前，会再检查它一遍。凡是它无法确定的，一律原样保留。详细说明见[工作原理](#工作原理)。InstallerClean 已被下载超过 150,000 次，有超过 6,000 台电脑发回了可选的、详细说明首次运行情况的报告。在大家提出的 [issue](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) 里，没有一条是说它弄坏了什么；它在文件上判断出过错的地方，错在谨慎的一侧，并且已经修复。如果您通过 WSUS 或共享安装点管理电脑，请[先读这一条](#sysadmins)。
- **不涉及您的任何信息：** 开源（Apache 2.0）。没有账号，没有广告，没有跟踪，也没有任何东西在后台运行。它会在您运行时到 GitHub 查一下有没有新版本，这可以关掉；您第一次在一台电脑上运行它时，它会发送一份关于这次运行情况的匿名报告（极少数情况下还有一份后续报告），除非您在结果界面上取消勾选复选框。
- **如何获取：** [下载最新版本](../../releases/latest)。运行它；点过 [Windows 显示的任何警告](#unknown-publisher)和[管理员提示](#admin)。把它找出来的文件移走或删掉。搞定。

[![在 Ko-fi 上支持我](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## 目录

- [没有人告诉您的文件夹](#没有人告诉您的文件夹)
- [寻求帮助](#寻求帮助)
- [InstallerClean 做什么](#installerclean-做什么)
- [截图](#截图)
- [工作原理](#工作原理)
- [下载](#下载)
  - [核对下载的文件](#核对下载的文件)
- [常见问题](#常见问题)
- [命令行](#命令行)
  - [如果您通过 WSUS 或共享安装点管理电脑](#sysadmins)
- [无障碍](#无障碍)
- [代码签名政策](#代码签名政策)
- [隐私](#隐私)
- [它不做什么](#它不做什么)
- [其他工具](#其他工具)
- [如果 C:\Windows\Installer 里少了文件](#recovery)
- [系统要求](#系统要求)
- [从源码构建](#从源码构建)
- [参与贡献](#参与贡献)
- [支持本项目](#支持本项目)
- [Star 历史](#star-历史)
- [许可证](#许可证)

---

## 没有人告诉您的文件夹

每台 Windows 电脑上都有一个名为 `C:\Windows\Installer` 的隐藏文件夹。每当您安装使用 Windows Installer 机制的软件，或给 Microsoft Office、Adobe Acrobat、Visual Studio 等任何基于 `.msi` 的应用打补丁时，那个安装程序或 `.msp` 补丁文件的副本就会进入这个文件夹，然后一直留在那里。

新补丁取代旧补丁时，两个都还在。很久以前卸载掉的软件，它们的安装程序也还在。DISM 针对的完全是另一个文件夹。时间一长，文件夹越来越大：1 GB、5 GB、20 GB、50 GB。在大量使用 MSI 软件的电脑上（Acrobat 是常见的元凶），这个文件夹能[突破 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/)。

这些不是那种会自行再填满的临时文件。它们是实打实的累赘：已经不在的软件留下的旧安装程序，以及被替换了好几次的补丁。一旦清掉，就不会再回来。

InstallerClean 找出不需要的文件，安全地清除它们。

## 寻求帮助

只要您为这个文件夹找过帮助，多半就知道是怎么个套路。有人的 `C:\Windows\Installer` 有 180 GB，问怎么清理，[得到的回答是运行磁盘清理](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb)。一试，清出了 600 MB，但没有一点来自那个文件夹（因为磁盘清理根本不碰 `C:\Windows\Installer`）。然后帖子就没了下文。

> *“我找到的帖子几乎都在翻来覆去地推荐同样那几招，根本解决不了问题，然后就没了动静。”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/)（译自英文原帖）

要么就是干脆叫人别碰它。在一个帖子里，有人的 Installer 文件夹有 60 GB，得到的回复是[“别去动它”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/)。问的人再追问那到底该怎么做，得到的回答是：*“我刚才不就说了吗。”*

主流的建议把两件不同的事混为一谈。随手乱删文件，会让那些文件所属的程序再也没法更新或卸载。而只清除这台机器上没有任何东西认领的文件，或者 Windows 记录为已被取代的文件，则不会。InstallerClean 做的是后者。

## InstallerClean 做什么

1. **扫描** `C:\Windows\Installer`，找出其中的 `.msi` 和 `.msp` 文件
2. **询问** Windows Installer 哪些还需要，同时还从注册表里把同一批记录再读一遍
3. **原样保留**每一个仍被程序需要的文件，以及两次读取之间无法定论的一切
4. **告诉您能腾出多少**，以及有多少是原样保留的，并提供可选的详情窗口，逐一列出每个文件
5. **清除不需要的文件**：把它们移动到您选择的备份文件夹，或者永久删除

## 截图

<p>
  <img src="docs/screenshots/zh-CN/01-initial-scan.webp" alt="启动画面，扫描结束时显示 InstallerClean 徽标" width="900"><br>
  <em>初始扫描。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/02-main-window.webp" alt="主窗口，显示“109 个不需要的文件可清理”（5.56 GB）和“34 个文件原样保留”（785.8 MB），还有一个备份文件夹输入框，以及“永久删除”和“移动”按钮" width="900"><br>
  <em>结果：有多少可以清除，有多少原样保留。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/03-details-safe-to-delete.webp" alt="“不需要的文件，可安全删除”窗口，按大小排序列出可清除的文件，给出每个文件可清除的原因，并显示所选文件的详情" width="900"><br>
  <em>可以清掉的那些文件的详情：每一个为什么不再需要，以及文件自己是怎么说的。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/04-details-left-alone.webp" alt="“原样保留的文件”窗口，列出已安装的程序，并显示所选程序包自己带着的详情" width="900"><br>
  <em>原样保留的那些文件的详情：Windows 说每一个属于哪个程序，以及文件自己是怎么说的。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/05-move-dialog.webp" alt="移动确认框，询问是否把 109 个文件（5.56 GB）移动到选定的备份文件夹" width="900"><br>
  <em>两种操作之前都会确认。移动会把文件备份到您选择的文件夹。或者直接永久删除。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/06-moving.webp" alt="移动进行中的进度界面：109 个文件中的 75 个（62%）、正在移动的那个文件，以及“取消”按钮" width="900"><br>
  <em>移动进行中。移到同一个驱动器上是瞬间完成的。移到另一个驱动器上，GB 越多花的时间越长。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/07-success-done.webp" alt="成功界面，显示已释放 5.56 GB，109 个文件已移动到备份文件夹，并提示等一切正常时再删除那个文件夹" width="900"><br>
  <em>完成。空间回来了。文件先备份着，等您确信一切正常为止。然后把备份文件夹删掉。</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/zh-CN/08-scanned-again-all-clean.webp" alt="再次扫描后的“干干净净”界面：C:\Windows\Installer 中没有需要清理的内容" width="900"><br>
  <em>再次扫描之后。已经没有什么可清理的了。</em>
  <br><br>
</p>

## 工作原理

Windows Installer 安装一个程序时，会把安装程序（一个 `.msi` 文件）的一份副本留在 `C:\Windows\Installer` 里；应用一个更新（一个 `.msp` 补丁）时，同样会留下那个更新的副本。日后修复、更新或卸载这个程序时，Windows Installer 靠的就是这些副本，这也是安装早已结束、它们却还留在那里的原因。已经没有任何东西需要的副本同样会留着，比如后来被卸载的程序的副本，以及已被较新更新取代的旧更新的副本。

InstallerClean 只会出于两个原因之一，把某个文件列为可安全删除：

- **孤立：** 这台电脑上没有任何东西认领它。没有任何已安装的程序、也没有任何已注册的更新指名这个文件。
- **被取代：** Windows 记录了较新的更新已经取代了它，并且这里没有任何程序还能退回到它。Windows 会一直留着这样的文件，直到它所属的每一个程序都被卸载，或者这个更新从所有这些程序上都被移除，所以一台装了 Adobe Acrobat 有些时日的电脑上，可能存着好几个。

InstallerClean 在扫描时知道的，是 Windows Installer 在这台电脑上有记录的那些程序，下面说的全都围绕它们。

### 决定哪些文件没有任何东西需要

**它去问 Windows Installer，并换一种方式再读一遍同样的记录。** 它通过 `msi.dll` 里的 API 向 Windows Installer 要这台电脑上每一个账户下已安装的每一个程序、注册在每个程序上的每一个更新，以及它们各自指名的缓存文件。Windows 是一条一条地交出这些，直到它说没有了为止，而一份中途停下的名单，看上去跟读到末尾的那一份一模一样。所以 InstallerClean 还会直接从注册表里，针对每一个账户，把同样的记录再读一遍：注册表项是一次性交出它那一整份名单的。凡是注册表指名、而第一遍读取漏掉的程序，它也会去问。第二遍读取只能增加仍然需要的文件。

**它把每条记录对上文件本身，而不是对上名字的写法。** 一条记录用路径来指名它的缓存文件，而同一个文件可以通过好几种路径到达（短名称、链接，或者通往同一文件夹的另一条路）。InstallerClean 问 Windows 每一条路径在磁盘上究竟指向哪个文件，比较的是文件，而不是名字。如果 Windows 不肯辨认某条记录的文件，或者不肯说某条记录里的路径指向哪里，那么这一次，凡是靠列出文件夹找到的文件，一个都不会被列出，因为其中任何一个都可能就是那条记录所指的。

**它还从另一头去问。** 孤立是由“没有”判定的，而 InstallerClean 没能找到记录，看上去也是一样。所以在把一个没人认领的安装程序列出来之前，它会打开这个文件，读出它是给哪个程序用的，再问 Windows 那个程序是否已安装。如果已安装，文件就留下，除非能证明那个程序的每一份安装用的都是另一个文件。它还会拿这个文件去跟每个程序的安装来源位置比对，因为程序可以退回到那些位置。对一个没人认领的更新文件，它会问这是哪个更新，只要 Windows 里还注册着这个更新，文件就留下，除非那个已注册更新自己的缓存副本是另一个确实在那里的文件。打不开、辨认不出或没法比对的文件，一律留下。网络驱动器或共享如果没有及时响应，这一次扫描就放弃它：依赖它的每个文件都留下，InstallerClean 会点出那个驱动器或共享的名字，好让您在它恢复响应后再扫描一次。

**被取代的更新，只有在没有任何程序会回头去找它时才会被列出。** 一个更新可以注册到好几个程序上，却只在其中一个下面被取代。所以只有在以下几点全部成立时，一个被取代的文件才会被列出：

- Windows 记录这个更新无法被卸载；
- 这台电脑上的每一个程序都被问过是否持有这个更新，没有一个还应用着它；
- 更新文件自己指名的那些程序也被问过；
- 持有这个更新的程序，或它指名的程序，没有一个持有任何 Windows 说可以被卸载的更新，因为撤销一个更新，可能会回过头去找那个较旧的文件；
- 这个更新还能应用到的已安装程序里，没有一个是缺少它的。

上述任何一点得不到答复，文件就留下；如果这次扫描连某个程序或某条记录都无法确定，这一次就不会列出任何被取代的文件。

**读到的不够，它就什么也不列。** 程序或更新的名单如果读不出来、被 Windows 拒绝，或者没完没了地读不到尽头，扫描会在重试之后停止。文件夹没法完整列出，以及记录根本不指向文件夹里的文件，也是一样。InstallerClean 会说明原因，并且什么也不列。

**凡是可能正在变化的，它一律不碰。** 它是先列文件夹、再读记录的，所以在那之后才加进来的文件不会成为候选。如果扫描开始时 Windows Installer 正忙（比如 Windows 更新，或者有程序正在安装或卸载），或者某次安装还没有结束，或者对文件夹的某项改动在等待重启，那么这一次它会把每一个没人认领的文件都留下，并告诉您再扫描一次。扫描开始之后发生了变化的、没人认领的文件也会留下，判断依据是它的时间，以及 NTFS 变更日志，后者还能发现带着旧时间被复制进来的文件。如果扫描期间电脑的时钟被往回拨过，就只列出变更日志显示没有变化的、没人认领的文件。

**它只碰直接放在 `C:\Windows\Installer` 里的 `.msi` 和 `.msp` 文件。** 它不会进入子文件夹，凡是链接的文件，或者 Windows 解析后落在文件夹之外的文件，它一律不碰。

<details>
<summary>这里用到的 Windows Installer 调用</summary>

- `MsiEnumProductsEx` 列出每一个已安装的程序；给它一个产品代码再调用一次，则是问某个特定程序是否已安装
- `MsiEnumPatchesEx` 列出已注册的更新，既按程序列，也在整台电脑的范围内列
- `MsiGetProductInfoEx` 读取一个程序的名称、它指名的缓存文件，以及它是不是同一程序的多份安装之一
- `MsiGetPatchInfoEx` 读取一个更新的状态、Windows 能否卸载它，以及它指名的缓存文件
- `MsiSourceListEnumSources`、`MsiSourceListEnumMediaDisks` 和 `MsiSourceListGetInfo` 读取每个程序是从哪里安装的
- `MsiDeterminePatchSequence` 问一个被取代的更新对于一个没有它的程序是否仍然适用
- `MsiGetSummaryInformation` 和 `MsiSummaryInfoGetProperty` 从更新文件里读出它可以应用到哪些程序上
- `MsiOpenDatabase`、`MsiDatabaseOpenView`、`MsiViewExecute`、`MsiViewFetch` 和 `MsiRecordGetString` 从安装程序文件里读出它是给哪个程序用的

</details>

### 当您按下移动或永久删除时

**它会先再检查一遍。** 在您确认之前什么都不会发生。确认之后，InstallerClean 会等到 Windows Installer 不忙了，再对列出的每一个文件把整套判定重新做一遍，重新读取记录，同时盯着注册表里 Windows Installer 的记录。如果这些记录在检查期间发生了变化，它就再检查一遍。第二次检查没有确认的文件会被留下，完成界面会告诉您有多少个。窗口会一直等 Windows Installer，等多久都行，界面上有“取消”；命令行最多等 30 分钟（见[写进脚本之前](#写进脚本之前)）。

**然后它一次处理一个文件。** 对每个文件，它会：

1. 打开这个文件，让别的东西没法再读取、写入或运行它；
2. 就在原位把它标记为待删除；
3. 再检查一次 Windows Installer 的记录没有变化，并且它没有在安装任何东西；
4. 让删除生效。如果是移动，到这时文件已经在您的备份文件夹里了。

如果有任何变化或出了问题，它会把文件留在原处。在 Windows 不允许的少见情况下，完成界面会说明文件在哪里、应该在哪里。

**移动或永久删除进行期间，它会让电脑保持唤醒状态。** 它会请求 Windows 不要让电脑自动进入睡眠，并在运行结束时撤回这个请求。屏幕仍然可以关闭，合上盖子或选择“睡眠”仍会让电脑进入睡眠。

**移动是一份您可以放回去的备份。** 开始之前，InstallerClean 会检查备份文件夹：必须是完整路径，不在 `C:\Windows\Installer` 或 Windows 系统文件夹里，是它可以写入一个文件并读回来的地方，如果文件要去另一个驱动器，还要有足够的空间。在同一个驱动器上，移动只是改名，所以要等您把备份删掉，空间才会回来。移到另一个驱动器时，它会逐个复制文件，确认副本完整并且已写入磁盘，然后才删除原件。如果备份文件夹里已经有同名的文件，它不会替换任何东西：两个都留在原处，并点出那个文件的名字，这样它移动的每一个文件都能以自己的名字放回去。如果日后某次安装、更新或修复真的需要其中一个，您把文件放回 `C:\Windows\Installer` 即可。

### 如果移动或永久删除被中途打断

**如果断了电，**不会丢失任何东西：每个文件要么在原位，要么已被删除，要么在您的备份文件夹里。移动做到一半被打断，可能让一个文件两处都有。

**如果 InstallerClean 在某个文件被标记的那一刻被关闭或被杀掉，**Windows 会把这个文件的名字从 `C:\Windows\Installer` 里去掉，但文件本身会完整地、以它自己的名字保存在 `C:\Windows\Installer\InstallerClean-temp` 里的一个文件夹中。不要删除它：Windows Installer 可能仍然需要它。InstallerClean 会在下一次扫描时、列出任何东西之前把它移回，卸载时也会移回。如果放不回去，它会指出这个文件以及它应该在哪里，让您自己把它移回去。

3.9.0 和 3.9.1 版曾创建一个计划任务来把这类文件移回。这个版本不创建任何计划任务。等这些任务没有东西需要移回时，它会把它们移除，卸载它时则会全部移除。

## 下载

三种构建，任选其一：

- **Portable**（`InstallerClean-portable.exe`）：单个文件。无需安装，没有卸载程序：双击就能运行。把文件留着下次再用，或者用完就删掉。
- **Setup**（`InstallerClean-3.9.2-setup.exe`）：标准的 Windows 安装程序。会添加开始菜单项和卸载程序。安安稳稳待在“程序”里，半年之后也好找；要是您装了又卸的软件很多，用得比这更勤也方便。
- **CLI**（`installerclean-cli.exe`）：单独的命令行版本，一个文件。无需安装，没有卸载程序。把它丢到一台客户端上，跑一次扫描或清理，再删掉。它是为脚本、计划任务和批量部署而做的，适合只想执行操作、又不想在客户端装桌面应用的场合。参数和退出代码见[命令行](#命令行)。

安装版的文件名带有版本号，下载下来的副本一看就知道是什么。命令行版保留朴素的 `installerclean-cli.exe` 文件名，这样指向它的计划任务和脚本在更新之后依然能用。

从[发布页面](../../releases/latest)下载，然后运行。它没有签名，所以 Windows 会显示一条“未知发布者”的警告；[常见问题](#unknown-publisher)解释了您会看到什么，以及为什么这么做是安全的。

应用启动时会自动扫描。查看结果，然后点击**移动**或**永久删除**。

或者通过 [winget](https://learn.microsoft.com/windows/package-manager/winget/) 安装：

```
winget install NoFaff.InstallerClean
```

或者通过 [Scoop](https://scoop.sh) 安装：

```
scoop install installerclean
```

或者通过 [Chocolatey](https://community.chocolatey.org/packages/installerclean) 安装：

```
choco install installerclean
```

### 核对下载的文件

InstallerClean 没有签名。在运行它之前，您可以核对这些：

- 每个下载文件的 SHA-256 都在它的发布页面上，您可以借此确认手上的文件就是发布的那个文件。
- 源代码就在 [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean)。扫描、查询、移动、删除、设置和待重启这几项服务都有一套自动化测试覆盖，每次推送到 `main` 以及每个 pull request 都会在 Windows 上运行，本页顶部的 CI 徽章报告运行结果。
- 发布版本的构建是确定性的：相同的源代码、相同的 SDK 和相同的发布参数会产出相同的字节，而且除非每一项构建输入都与该标签处的源代码一致，否则一个版本无法被打上标签。所以您可以检出标签、自己构建一遍，再把算出的哈希值和公布的哈希值对比。每个版本的发布说明里都有您需要的东西：构建时用的 SDK 版本，以及任何不是用默认参数构建的下载文件所用的发布参数。setup 由 Inno Setup 而不是 SDK 编译，所以要复现它的哈希值，还需要同一个 Inno Setup 版本，并通过 `scripts/compile-setup.ps1` 编译；这个脚本会给 setup 打包的每个文件都标上该提交的日期和时间。
- 在 GitHub、MajorGeeks 和 Softpedia 上累计 <!-- downloads-start -->173,000+<!-- downloads-end --> 次下载。
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) 会在虚拟机中测试每一个提交上来的版本，只有通过他们的审核才会收录。<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks 认证 100% 干净" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) 审核过它，并认证它不含间谍软件、广告软件和病毒。<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia 100% 免费奖，认证不含间谍软件、广告软件和病毒" width="190"></a>

## 常见问题

<a id="admin"></a>

**为什么它需要管理员权限？** 两个原因。任何人都可以读取 `C:\Windows\Installer`，但只有管理员能改动它：在那里移动或删除文件，以及在里面创建 InstallerClean 的临时文件夹，都需要管理员权限。另外，管理员可以就这台机器上任何账户下安装的程序去问 Windows，非管理员则不行：不带管理员权限运行，在那项判定文件是否仍然需要的检查里，Windows 会把一个其实装着的程序说成没有安装。

<a id="unknown-publisher"></a>

**为什么 Windows 说“未知发布者”？** InstallerClean 没有代码签名，而且 Windows 会给从网上下载的文件加上标记，所以首次运行时 SmartScreen 通常会显示“Windows 已保护你的电脑”，发布者一栏写着未知。付费的签名证书每年都要花钱，我宁愿让应用保持免费，也不想为这样一张证书掏钱，所以我向免费为开源软件签名的 SignPath Foundation 提出了申请，InstallerClean 已经获准（见[代码签名政策](#代码签名政策)）。证书还没有签发，所以目前请点击**更多信息**，再点**仍要运行**。这么做是安全的：源代码是公开的，怎样确认您手上的文件就是发布的那一个，见[核对下载的文件](#核对下载的文件)。

**支持 Windows 7 或 8 吗？** 不支持。它需要 Windows 10 版本 1607 或更高，或者 Windows 11。setup 在更旧的系统上会拒绝安装，portable 版和命令行版则会说明这一点，然后停止运行。

## 命令行

`installerclean-cli.exe` 是命令行版本：同样的扫描、移动和删除，只是没有窗口。它会等到运行结束才返回，因此脚本或计划任务可以等待它完成。

### 选项

| 选项 | 作用 | 也接受 |
|---|---|---|
| `/s` | 仅扫描。列出它会清除哪些文件，给出每个文件的名称、大小和原因。不清除任何东西。 | |
| `/d` | 先扫描，再检查一遍，然后把不需要的文件永久删除。 | |
| `/m` | 先扫描，再检查一遍，然后把它们移动到在图形界面里保存的那个文件夹。 | |
| `/m 路径` | 先扫描，再检查一遍，然后把它们移动到 `路径`，这必须是一个完整路径，且在 `C:\Windows\Installer` 和 Windows 系统文件夹之外。路径里有空格就加上引号。 | |
| `--help` | 打印用法说明并以 `0` 退出。 | `/?`、`-h` |
| `--version` | 打印版本号并以 `0` 退出。 | `-v` |
| `--notices` | 打印 InstallerClean 内含的第三方作品的声明和许可证，并以 `0` 退出。 | |

选项不区分大小写，所以 `/S` 和 `/D` 与 `/s` 和 `/d` 一样可用。每次运行只能用这些选项中的一个：它们不能组合，而且 `/s` 和 `/d` 后面不接路径。`/noupdate` 可以加在其中任何一个的前面或后面（见[写进脚本之前](#写进脚本之前)）。

每一次要扫描的运行（`/s` 也包括在内），都会先把某次被中途打断的移动或删除留在 InstallerClean 临时文件夹里的安装程序文件放回去（Windows 允许的话），并说明这件事。随后 `/d` 和 `/m` 会像窗口一样，在动手之前把每个文件再检查一遍（见[工作原理](#工作原理)）。

不带参数运行，它会打印用法说明并以 `1` 退出，这样一来，丢了选项的计划任务会明明白白地失败，而不是悄无声息地什么都不做。遇到不认识的选项，它会先打印一行错误，再打印用法说明，同样以 `1` 退出。含有空格却没加引号的移动路径也会被同样地拒绝，而不是被悄悄截断，并且消息会告诉您给它加上引号。

### 退出代码

以下是工具自己在 `--help` 里写明的代码：

| 代码 | 含义 |
|---|---|
| `0` | 成功。本次运行做了要求的事，并且没有任何失败。 |
| `1` | 没有处理任何内容。本次运行失败，或者被拒绝。 |
| `2` | 部分。有的处理了，有的没有，包括中途按下 Ctrl+C，或者在一些文件处理完之后 Windows Installer 持续忙了 30 分钟。 |
| `75` | 暂时性。在处理任何内容之前，有会自行消失的状况挡住了这次运行：窗口或另一次 InstallerClean 运行持有着锁，Windows Installer 持续忙了 30 分钟，它的记录每次检查都在变，或者对文件夹的某项改动在等待重启。打印出来的消息会说明是哪一种。 |
| `130` | 在处理任何内容之前按 Ctrl+C 取消。 |

`1` 既包括失败，也包括被拒绝，而被拒绝并不等于出了毛病：目标位置只是满了，或者应用在动手之前读不到某个注册表值，都落在这里。`0` 的意思是没有任何失败，而不是没有东西剩下：`--help`、`--version` 和仅扫描的运行都以 `0` 退出，不管这次扫描找到了六十八个文件还是一个也没有；而动手之前的检查不再确认的文件会被留下并报告出来，不算作失败。

### 事件日志

每次扫描、删除或移动都会向应用程序日志写入一条结果记录，可能还会在旁边加上一条或多条通知。事件 ID 是一份稳定的、给机器用的约定，所以 RMM 可以只按号码过滤，不必解析任何文本：

| ID | 含义 |
|---|---|
| `1000` | 成功 |
| `1002` | 部分 |
| `2000` | 已跳过，暂时性 |
| `4000` | 严重失败 |
| `3000` | 通知：扫描未能覆盖每一个已安装的产品 |
| `3001` | 通知：Windows 认为应当在的文件不在这个文件夹里 |
| `3002` | 通知：InstallerClean 无法确定的文件已原样保留 |
| `3003` | 通知：InstallerClean 无法确定的被取代的文件已原样保留 |
| `3004` | 通知：扫描，或移动、删除之前或期间所做的某次检查，放弃等待某个驱动器或共享，并把仍需对照它检查的文件原样保留 |
| `3005` | 通知：命令行工具发现了较新的版本，并正在用它运行这条命令 |
| `3006` | 通知：命令行工具无法把自己更新到较新的版本，以及原因 |
| `3007` | 通知：没能用较新版本的 InstallerClean 替换正在更新的那份副本 |
| `3008` | 通知：先前某次移动或删除留在 InstallerClean 临时文件夹里的文件，已被放回 Installer 文件夹 |
| `3009` | 通知：先前某次移动或删除留在 InstallerClean 临时文件夹里的文件，暂时还无法放回 |
| `3010` | 通知：InstallerClean 没有保存它的设置、报告或崩溃日志，因为它所在的文件夹，或容纳它的 NoFaff 文件夹，是一个联接点或符号链接 |

`3000` 这一段是通知，而不是结果，因此不计入一次运行的结果，只有一个例外：更新失败之后被取消的运行，会把它的 `3006` 作为唯一的一条记录写下。应用的窗口也会写 `3008` 和 `3009`；窗口也能像命令行一样写 `3010`；由其中任何一个启动的更新所带来的较新版本，会写 `3007`。运行中没有出岔子时，记录类型是“信息”，出了岔子则是“警告”，`4000` 也包括在内：不会有任何东西以“错误”级别写入。**事件日志始终是英文的**，无论机器的显示语言是什么，这样按已知短语搜索才有一个稳定的目标。翻译过的是控制台：它跟随机器自身的语言，大小和日期也按机器所在区域的写法。

### 用法示例

把审计结果写入文件，不清除任何东西：

```
installerclean-cli /s > audit.txt
```

每月把文件移动到 `D:\InstallerBackup`，CLI 放在 `C:\Tools`：

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

任务会一直等到这次运行结束，并把退出代码记录为它的“上次运行结果”，所以 RMM 可以依据上面那些代码来判断。

在 PowerShell 里：

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { '完成，没有失败' }
    2       { '部分完成，请查看输出' }
    75      { '被挡住了，请稍后重试' }
    default { "失败（$LASTEXITCODE）" }
}
```

### 写进脚本之前

- **交给新安装的旧更新。** 如果您的电脑通过 WSUS 或共享安装点获取更新，请先读[这一条](#sysadmins)。
- **它需要提权。** 全部都需要，`/s` 也一样。从没有提权的命令提示符运行，Windows 会拒绝启动它，并把 `740` 交给您的 shell。
- **图形界面里记下的那个文件夹是按用户保存的。** 以 SYSTEM 或服务账户身份运行的任务看不到它，所以这类运行必须传 `/m 路径`。
- **SYSTEM 是以计算机账户的身份访问网络的**，所以 `\\服务器\共享` 这样的目标位置，需要把权限给到那个账户。
- **它会自己更新。** 扫描之前，它会到 GitHub 查看有没有新版本，有的话就下载下来，并用新版本运行这条命令。如果没有人守在控制台前可以询问（计划任务，或者输出被重定向了），它会不经询问直接更新。加上 `/noupdate` 可以保持您现有的版本，也可以在“关于”里为运行该任务的账户关掉自动检查更新。
- **`/d` 和 `/m` 会等待 Windows Installer。** 如果它正忙（有安装在运行或没有结束，或者它的服务在某次安装之后仍在运行），它们会等，在第一个文件之前等，运行期间它再变忙时也会再等。如果它持续忙了 30 分钟没有间断，运行就会停止：还没有尝试任何文件时以 `75` 退出，有文件失败而没有任何文件处理完时以 `1` 退出，已经处理了一些文件时以 `2` 退出。对文件夹的某项改动在等待重启时，它不会等：运行会立刻以 `75` 退出。请给计划任务或 RMM 作业设一个远超 30 分钟的时间限制。
- **`/s` 与桌面应用并行运行。** 它不取机器范围的锁，所以应用开着的时候也能扫描。如果此刻另一次 InstallerClean 运行正在把文件放回去，`/s` 会等它最多一分钟，然后无论如何都会扫描。`/d` 和 `/m` 会取这把锁，如果应用的窗口开着，或者另一次 InstallerClean 运行或卸载程序持有它，就立刻以 `75` 退出。
- **所有输出都走 stdout**，错误也在内，只要它已经启动。请依据退出代码来判断，而不是去解析文本。在它没法运行的电脑上给出的拒绝（Windows 10 低于 1607 版，或没有 .NET Framework 4.8），以及发现旁边被人放了配置文件时给出的拒绝，走的是 stderr，并以 `1` 退出。
- **移动时宁可拒绝，也不改名。** 如果目标位置已经有同名的文件，那个文件就留在缓存里，并在输出里点出名字，这一批里其余的照样移动。如果每个文件都撞了名，这次运行就什么也没处理，以 `1` 退出。
- **没有任何东西会清空备份文件夹。** `/m` 只会往里加。那个文件夹得由您自己去清。
- **`taskkill /pid` 不是优雅的取消。** 单实例锁会由下一次运行收回。如果一次运行在某个文件被标记时被杀掉，那个文件会一直留在 InstallerClean 的临时文件夹里，直到下一次扫描把它移回。
- **第一次运行会注册一个事件日志源**，位置在 `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`。请把它留在那里：事件查看器是通过来源来读取一条记录的描述的，删掉它会让这个工具已经写下的每一条记录都变成来源未知的错误。

### 为什么是 `installerclean-cli` 而不是 `installerclean.exe`

`InstallerClean.exe` 是那个窗口，它不理会命令行参数。`installerclean-cli.exe` 是一个真正的控制台进程，所以它会占住命令提示符直到结束，重定向和管道也和别的程序一样。setup 会把两个都装上。portable 下载只有图形界面；如果您想要不带窗口的命令行，请从[发布页面](../../releases/latest)单独下载 `installerclean-cli.exe`。

<a id="sysadmins"></a>
### 如果您通过 WSUS 或共享安装点管理电脑

*如果您的电脑只从 Windows 更新或各程序自己的更新程序获取更新，这一条与您无关：它们给程序的是最新的更新，而最新的更新是能用的。*

**可能发生什么。** InstallerClean 在扫描时检查这台电脑上的程序。如果某个程序是在那之后安装或重新安装的，随后又给它装上一个已被较新更新取代的旧更新，安装就可能失败，因为 Windows 保留的那个旧更新的副本已经没有了。涉及的只有被列为“被取代”的文件。目前只有用专门构建的测试程序才让它发生过，还没有人报告过。

**是否与您有关。** 如果您电脑上的新安装，是从仍然保留着较旧的、已被取代的更新的地方获取更新的，那就与您有关：

- 带有 Updates 文件夹的共享安装点（Office 2007、2010、2013 和 2016 可以这样设置）；
- WSUS 或 Configuration Manager，其中已被取代的更新仍处于批准状态；
- 安装一份固定的 `.msp` 更新清单的脚本或软件包；
- 在清理之后安装的程序上，用手动方式应用的旧更新文件。

**该怎么办。** 下面任选其一：

- 先把旧的、已被取代的更新从安装文件夹、WSUS 批准列表或更新清单里拿掉，只留当前的更新，然后再运行 InstallerClean。WSUS 可以拒绝已被取代的更新，Configuration Manager 会在设定的时间后让它们过期，对于 Office 2013 和 2016，Microsoft 列出了最新的更新；
- 或者用“移动”，并保留备份：如果之后某次安装失败，就把文件放回 `C:\Windows\Installer`，再运行一遍安装；
- 或者不要在这些电脑上使用 InstallerClean。

## 无障碍

InstallerClean 专为完全可用键盘和屏幕阅读器操作而设计。

- **全程可用键盘操作。** 应用做的每一件事都能用键盘完成，详情窗口里的各列也能用键盘排序，所以这里没有任何地方非用鼠标不可。标题栏按钮的行为和 Windows 自己的一样，用 Alt+Space 或 Alt+F4 就能使用。键盘焦点无论落在哪里都保持可见。
- **讲述人与语音访问。** 每个控件都有标签，按钮上看得见的那个词，就是用语音激活它时要说的词。移动或删除完成后，结果会朗读出来。
- **为易读而设计。** 在整个深色主题中，文字都达到 WCAG AA 对比度标准。

如果这里有任何地方妨碍到您，请[提交 issue](../../issues)。我把无障碍问题当作 bug 来对待。

## 代码签名政策

InstallerClean 已获 [SignPath Foundation](https://signpath.org) 接受，可以免费获得代码签名。这是一项为开源软件签名的计划，签名之后，软件到您机器上时就不会再显示为来自未知发布者。证书本身还没有签发，所以这里的下载目前都没有签名，Windows 会对它们发出警告。

证书签发之后，每个发布版本都会带上 SignPath 要求的那行字：free code signing provided by SignPath.io, certificate by SignPath Foundation。证书属于基金会而不是我，因为证书必须签发给一个法律实体，而一个人的项目算不上。这并不表示 InstallerClean 是他们的，也不表示除了签名之外他们还参与了什么。

**角色。** InstallerClean 只有一位维护者。提交者与审核者，也就是谁能把代码放进项目：我。批准者，也就是谁能授权给一个发布版本签名：我。

## 隐私

您第一次在一台电脑上运行 InstallerClean 时，结果界面上会有一个“发送匿名报告”复选框，关闭这个界面时报告就会发出，除非您取消勾选。极少数情况下，之后的某次运行会再提供一份后续报告，好让我看到第一次运行不得不原样保留的文件，第二次能不能清理掉。报告写的是：扫描找到了什么、原样保留了什么以及为什么、您是移动还是删除、这次腾出了多少、用了多久、有什么失败了，再加上应用的版本、您阅读它所用的语言、Windows 设置的语言、您的 Windows 版本，以及为这份报告随机生成的一个代码，这样同一份报告即使发送了不止一次，也只会被计一次。没有文件名，没有文件夹名，没有账号名，没有任何能识别您机器的东西，也没有任何能把两份报告联系到一起的东西。复选框旁边的小“i”会列出报告包含哪些内容，“查看发送的确切内容”则会把报告本身展示给您。本页顶部的图表就是根据这些报告画出来的，这样任何人都能看到大家实际腾出了多少空间。这些报告也让我了解应用在别人的机器上是否正常工作，以及它原样保留了哪些东西。

没有广告。除了这份报告，其他联网只有两种：应用启动时的版本检查（向 GitHub 发一个请求，可以在“关于”窗口里关掉），以及指向 GitHub 和捐赠页面的按钮，捐赠全凭您的心意。完整的[隐私政策](PRIVACY.md)（英文）。

## 它不做什么

- WinSxS（`C:\Windows\WinSxS`）是另一个文件夹，规则也不同。要清理那个，请在已提权的命令提示符里运行 `Dism /Online /Cleanup-Image /StartComponentCleanup`。
- 没有后台服务，没有自动清理。应用只在您启动它时运行。
- 它不会改动您已安装的程序或 Windows Installer 数据库，只是读取它们。它会往注册表写入两样东西：一次性的事件源注册，好让它的记录能出现在 Windows 事件日志里，由命令行工具和应用两者中最先写入记录的那个来完成；以及一个记录这台电脑已完成首次运行的值，这样第一份匿名报告只会提供一次。
- 它自己主动发起的联网有两种：运行时快速查一下 GitHub 的发布页面有没有新版本（您可以在“关于”里把它关掉），以及关于一台电脑首次运行情况的匿名报告，极少数情况下还有一份后续报告（关于这次运行的一些数字，不含任何指向您或您文件的内容），除非您取消勾选它的复选框。其余的都只在您主动要求时才发生：指向 GitHub 文档和捐赠页面的链接，您点了才会在浏览器里打开。
- 没有工具栏，没有捆绑软件，没有广告软件。

## 其他工具

如果您以前搜过这个文件夹，最可能找到的工具就是 [PatchCleaner](https://www.homedev.com.au/free/patchcleaner)。是它先做了这件事，在 InstallerClean 出现之前它已经做了十年，如今依然好用，而且没有它就不会有 InstallerClean。

我做 InstallerClean，是因为 PatchCleaner 不开源、自 2016 年 3 月起就没再更新，而且默认排除 Adobe 的文件。那条排除规则的存在有充分的理由，HomeDev 当时在发布说明里也把话说得很清楚：

> *“早先的版本有一个已知问题：PatchCleaner 会把 Adobe Acrobat Reader 的补丁误判为不再需要。Adobe 在自动更新上有一套自己的专有做法，如果 PatchCleaner 把安装程序目录里那些‘孤立’的补丁删掉，Adobe Reader 的自动更新就再也装不上了。”*
>
> [PatchCleaner 发布说明，版本 1.4.0.0](https://www.homedev.com.au/free/patchcleaner)（译自英文原文）

随之加进去的那个过滤器，会在文件的元数据和签名里找“Acrobat”这个词。在 Acrobat 是最大占用源的机器上，那可能就是大部分空间：

> *“我下载了 PatchCleaner 来删除那些孤立的 .msp 文件，但据说这样只能释放 250 MB 的空间。有 29 GB 的文件被‘过滤器排除’了，所以 PatchCleaner 似乎帮不上忙。”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/)（译自英文原帖）

这里两个工具的差别，在于各自向 Windows 问了什么，而不是对 Adobe 有什么不同看法。Windows 为某个产品列出的*已应用*补丁名单，并不包含那些已被较新补丁取代的补丁，所以读这份名单的工具，遇到一个被取代的补丁的文件时，看到的就是一个没人认领的文件，和其他文件没有两样。是那个排除过滤器按名字把 Adobe 的那些挑了出来。InstallerClean 改为向 Windows 询问补丁的状态，所以一个被取代的补丁到 InstallerClean 手上时就已经标明是被取代的，而怎么处理它，取决于 Windows 对它的记录，而不是取决于它的名字怎么写。两者对比如下：

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| 最近更新 | 2026（活跃维护中） | 2016 年 3 月 3 日 |
| 源代码 | 开源（Apache 2.0） | 闭源 |
| 运行时 | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | `msi.dll` 里的 Windows Installer API（进程内） | Windows Installer COM（进程外，经 VBScript） |
| 被取代的补丁 | 从 Windows 的补丁记录中识别出来 | 与没人认领的文件不加区分 |
| Adobe 文件 | 被取代的补丁会被检测出来并标注 | 按名字过滤排除，默认开启 |

> **关于 `Win32_Product` 的说明：** 列出已安装产品有一种常见却有缺陷的做法，就是用 `Win32_Product`（WMI），它会在枚举过程中[对每一个产品触发 MSI 修复操作](https://gregramsey.net/2012/02/20/win32_product-is-evil/)。InstallerClean 和 PatchCleaner 都避开了它。InstallerClean 调用 `msi.dll` 里的 Windows Installer API；PatchCleaner 则运行一个使用 Windows Installer COM 对象的辅助脚本。那个脚本叫 `WMIProducts.vbs`，这名字让它看起来像是另一回事，但这个文件其实是 Microsoft 自己的示例脚本改了一处，它问的是 Windows Installer 而不是 WMI。关于它，唯一有误导性的就是这个名字。

<a id="recovery"></a>
## 如果 `C:\Windows\Installer` 里少了文件

Windows 只有在更新、修复或卸载某个程序时，才需要那个文件夹里属于它的文件。如果文件缺失，会发生什么取决于它的类型：

- **安装程序**（`.msi`）：如果仍能找到，Windows 会改用该程序的原始安装程序。如果找不到，这一步就会失败，程序保持原样。
- **更新**（`.msp`）：修复，或移除较新的更新，可能会悄悄撤销这次更新，程序也就失去了其中的修复。

InstallerClean 只会把不需要的文件列为可安全删除；不过它确实看得出有文件缺失，所以凡是它发现的，都会用一个警告三角标出来，并附上一个指向这里的链接。要把缺失的 `.msi` 文件放回去：

1. 查出您已安装的那个程序的版本号（设置 > 应用 > 已安装的应用）。
2. 从程序的制作方下载**那个版本**的安装程序。较新的版本不行，先卸载也不行：这两种做法都得先移除已经装好的那一份才能往下走，而移除正是需要那个缺失文件的步骤。
3. 如果安装程序的文件名以 `.msi` 结尾，请打开“开始”菜单，输入 `cmd`，右键单击“命令提示符”，选择“以管理员身份运行”。然后输入下面这行命令，路径换成您下载的文件的路径：

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   按平常方式打开安装程序不行：Windows 会转而询问原件在哪里。
4. 如果文件名以 `.exe` 结尾，请运行它，如果提供“修复”就选择“修复”。
5. 在 InstallerClean 里重新扫描。文件回到原位后，警告就会消失。

这应当会把文件恢复回来，并且不动您的设置，但 Microsoft 并不保证。下面是它自己更完整的说法：

<details>
<summary>Microsoft 更完整的说法</summary>

*以下 Microsoft 引文均为英文原文。*

完整指引：[Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache)，KB 2667628。

*可能不会立刻显现：*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*这些文件每台机器各不相同，所以没法从别的电脑拷一个过来：*
> "Missing files cannot be copied between computers because the files are unique."

*如果您有一份在文件丢失之前做好的备份，Microsoft 按下面的顺序列出了四条路：*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*这四条都卡在同一件事上。它们说的是系统备份，而不是您自己把文件移过去的那个文件夹：那里的文件可以直接复制回去，复制进该文件夹时确认一下 Windows 弹出的管理员提示就行。*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*推荐的恢复办法，以及它直白的局限：*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

如果哪天某个文件的缺失是 InstallerClean 造成的，我想知道。请[提交 issue](../../issues)，我会把它修好。

## 系统要求

- Windows 10（版本 1607 / 内部版本 14393 或更高）或 Windows 11
- .NET Framework 4.8：Windows 10 从版本 1903 起就自带，Windows 11 一直都有。在更早的、没有它的 Windows 10 上，setup 和应用都会说明这一点，并附上 Microsoft 下载页面的链接。
- 64 位 Windows。setup 不会装到 32 位系统上，并且会明确告诉您。
- 管理员权限，setup 和应用都需要（只有管理员能改动 `C:\Windows\Installer`）

setup、portable 和 CLI 各种构建的选项见[下载](#下载)。

## 从源码构建

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

运行测试：

```
dotnet test src/InstallerClean.Tests/
```

## 参与贡献

发现了 bug，或有什么建议？[提交 issue](../../issues) 或发起[讨论](../../discussions)。欢迎 pull request。提交前请先运行 `dotnet test`。

应用、安装程序、命令行和这份 README 提供 17 种语言，另外还有一份阿拉伯文 README。在应用、安装程序和命令行里，日文和荷兰文由 coolvitto 和 RijckAlex 完整贡献，意大利文是我的机器翻译经 bovirus 校正并认可的，三位都是母语者；其余都是我自己的机器翻译。每一份 README，在每一种语言里都出自我自己之手。我在这上面下了不少功夫，但它们不会完美，而我决定就这样发布，而不是压着不放、等到每一种语言都有母语者校对为止。如果您懂英文和其中一种语言，发现任何可以改进的地方，我会很乐意听到，可以通过 [issue](../../issues/new?template=translation_review.md)、pull request 或[讨论](../../discussions)告诉我。

## 支持本项目

如果 InstallerClean 给您腾出了一些空间，而您又乐意的话，我会非常感谢您的[一点捐赠](https://nofaff.netlify.app/support)。应用里有一个 ❤️ 按钮，指向同一个地方。多少都会心怀感激地收下。非常感谢到目前为止捐过的每一位。这花了我大量的工夫，我很高兴这一切是值得的。

## Star 历史

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="InstallerClean 在 GitHub 上 Star 数随时间变化的折线图" src="docs/star-history-light.svg" width="800" />
</picture>

## 许可证

[Apache 2.0](LICENSE)

InstallerClean 包含来自其他项目的字体、图标和代码，各自适用自己的许可证，全部列在 [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES) 中。每个下载都带有该文件的内容：应用在“关于”窗口里显示它，`installerclean-cli --notices` 会把它打印出来。

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). 好好欣赏吧！
