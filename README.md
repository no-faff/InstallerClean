<p align="center">
  <strong>English</strong> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>An open-source tool to safely clean up <code>C:\Windows\Installer</code>, the hidden Windows folder that quietly eats your disk space.</strong></p>

<p align="center"><em>Use it once in a blue moon. Maybe save some space. Move on, feeling clean.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Licence: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.9.2-blue" alt="GitHub Release"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-169k-brightgreen" alt="Total downloads"></a>
</p>

- **What:** `C:\Windows\Installer` is a hidden folder where Windows keeps the installers and updates of programs installed from an `.msi` package, such as Adobe Acrobat Reader, LibreOffice and the Visual C++ runtimes that other software brings with it. Over time it collects files that nothing on the PC needs any more. Disk Cleanup and Storage Sense, which come with Windows, leave it alone, and so do third-party cleaners such as CCleaner and BleachBit. InstallerClean does that one job: it finds those files, and deletes them or moves them to a backup.

- **Worth a couple of minutes:** Run it, above all if a disk-space tool such as [WinDirStat](https://github.com/windirstat/windirstat), WizTree or TreeSize has shown you that `C:\Windows\Installer` is big, or you just need more space on your C: drive. It scans by itself as it opens, usually in seconds, and shows how much it can free. Deleting the files is one click and one more to confirm. Try it and see: most PCs have some space to free, and you don't need to know what any of the files are.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-1-light.svg"><img src="docs/quotes/en-1-light.svg" width="400" alt="Legally_Alienated, YouTube: Wow, just freed up nearly 200GB of disk space - I spent hours trying to work out where my disk space was going on my near 10 year old rig - now I know and can correct it, thanks loads"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-2-light.svg"><img src="docs/quotes/en-2-light.svg" width="400" alt="A kind donor: Easy to install and use and the instructions are clear. Well done!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-3-light.svg"><img src="docs/quotes/en-3-light.svg" width="400" alt="A kind donor: Saved me 12 GB in 1 minute. Based."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-4-light.svg"><img src="docs/quotes/en-4-light.svg" width="400" alt="BSRider, r/sysadmin: I&#x27;d suggest using InstallerClean [...] as it has a CLI option only (or portable if you want a gui) that you can just script via a scheduled task [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-5-light.svg"><img src="docs/quotes/en-5-light.svg" width="400" alt="leehelck4606, YouTube: i recovered 4 gb using this. not much, but every bit helps."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/en-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/en-6-light.svg"><img src="docs/quotes/en-6-light.svg" width="400" alt="A kind donor: Thanks for the app! Now I can keep using my laptop!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-en-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-en-light.svg" />
    <img alt="Bar chart of how many reports freed space and how much they freed" src="docs/reports-en-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **How much space:** The chart above shows the results of the optional reports sent in via the app (thanks, everyone). Of the <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> that freed space, the median reclaimed is <!-- reports-median-start -->1.4 GB<!-- reports-median-end -->. That's files you probably didn't know existed just sitting there taking up space. <!-- reports-over5gb-start -->19.4%<!-- reports-over5gb-end --> of *all* machines reclaimed 5 GB or more, and some freed hundreds of GB. The more MSI-based software you install, the more unneeded files you'll have.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Click to see</kbd> how the chart would look if the reports were an exact picture of all 169,546 downloads</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-en-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-en-scaled-light.svg" />
      <img alt="Bar chart of how many downloads would have freed space and how much they would have freed, scaled up from the reports" src="docs/reports-en-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Is it safe:** Yes. It lists a file only when Windows Installer's records, read two ways, show that nothing installed on the PC needs it, and it checks each file again just before it moves or deletes it. Anything it can't settle, it leaves alone. [How it works](#how-it-works) has the detail. InstallerClean has been downloaded more than <!-- downloads-round-start -->160,000<!-- downloads-round-end --> times, and more than <!-- reports-count-round-start -->8,000<!-- reports-count-round-end --> PCs have sent in the optional, detailed report of how their first run went. Of the [issues](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) people have raised, none is about it breaking anything; where it has been wrong about the files, it has been wrong on the careful side, and that has been fixed. If you manage PCs through WSUS or a shared install point, [read this first](#sysadmins).
- **Nothing about you:** Open source (Apache 2.0). No account, no ads, no tracking, and nothing running in the background. It checks GitHub for a newer version when you run it, which you can turn off, and the first time you run it on a PC it sends one anonymous report of how the run went (and, in rare cases, one follow-up report), unless you untick the box on the result screen.
- **Get it:** [Download the latest release](../../releases/latest). Run it; click through [any warning Windows shows](#unknown-publisher) and [the admin prompt](#admin). Move or delete what it finds. Done.

[![Support me on Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Contents

- [The folder nobody tells you about](#the-folder-nobody-tells-you-about)
- [The search for help](#the-search-for-help)
- [What InstallerClean does](#what-installerclean-does)
- [Screenshots](#screenshots)
- [How it works](#how-it-works)
- [Download](#download)
  - [Checking the download itself](#checking-the-download-itself)
- [FAQ](#faq)
- [Command line](#command-line)
  - [If you manage PCs through WSUS or a shared install point](#sysadmins)
- [Accessibility](#accessibility)
- [Code signing policy](#code-signing-policy)
- [Privacy](#privacy)
- [What it doesn't do](#what-it-doesnt-do)
- [Alternatives](#alternatives)
- [If a file is ever missing from C:\Windows\Installer](#recovery)
- [Requirements](#requirements)
- [Building from source](#building-from-source)
- [Contributing](#contributing)
- [Support the project](#support-the-project)
- [Star history](#star-history)
- [Licence](#licence)

---

## The folder nobody tells you about

There's a hidden folder on every Windows PC called `C:\Windows\Installer`. Every time you install software that uses the Windows Installer system, or apply a patch to Microsoft Office, Adobe Acrobat, Visual Studio or any other `.msi`-based application, a copy of that installer or `.msp` patch file goes into this folder, and stays there.

When a newer patch replaces an older one, both stay. So do the installers of software you uninstalled long ago. DISM is for a different folder entirely. Over time, the folder grows: 1 GB, 5 GB, 20 GB, 50 GB. On machines with heavy MSI-using software (Acrobat is a frequent culprit), it can [pass 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

These aren't temp files that refill by themselves. They're genuine dead weight: old installers of software that's gone and patches that have been replaced several times over. Once they're gone, they don't come back.

InstallerClean finds the unneeded files and removes them safely.

## The search for help

If you've ever searched for help with this folder, you probably know how it goes. Someone with 180 GB in `C:\Windows\Installer` asks how to clean it. They're [told to run Disk Cleanup](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). They try it. It clears 600 MB, none of it from that folder (because Disk Cleanup doesn't touch `C:\Windows\Installer`). The thread goes quiet.

> *"All of the threads I've found tend to recommend the same things which don't solve the problem, and then go dead."*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/)

Or they're told not to touch it at all. In one thread, someone with a 60 GB Installer folder was told ["don't mess with it."](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) When they asked what they should do instead, the reply was: *"I just told you."*

The standard advice confuses two different things. Deleting files at random stops you being able to update or uninstall any programs those files belonged to. Removing only the files that nothing on the machine claims, or that Windows records as replaced, doesn't. InstallerClean does the second.

## What InstallerClean does

1. **Scans** `C:\Windows\Installer` for `.msi` and `.msp` files
2. **Asks** Windows Installer what's still needed, and reads the same records out of the registry as well
3. **Leaves alone** every file a program still needs, and anything the two readings can't settle between them
4. **Tells you how much you can free**, and how much it's leaving alone, with optional detail windows listing every file
5. **Removes the unneeded files**: move them to a backup folder you choose, or delete them permanently

## Screenshots

<p>
  <img src="docs/screenshots/en/01-initial-scan.webp" alt="Splash screen with the InstallerClean logo as the scan finishes" width="900"><br>
  <em>Initial scan.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/02-main-window.webp" alt="Main window showing 109 unneeded files to clean up (5.56 GB) and 34 files left alone (785.8 MB), with a backup folder box and Delete permanently and Move buttons" width="900"><br>
  <em>Results: how much is removable, how much has been left alone.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/03-details-safe-to-delete.webp" alt="Unneeded files window listing the removable files sorted by size, with the reason each is removable and details for the selected file" width="900"><br>
  <em>Details of the files that can go: the reason each one isn't needed, and what the file says about itself.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/04-details-left-alone.webp" alt="Files left alone window listing the installed programs, with the details the selected package carries about itself" width="900"><br>
  <em>Details of the files left alone: the program Windows says each one belongs to, and what the file says about itself.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/05-move-dialog.webp" alt="Move confirmation asking to move 109 files (5.56 GB) to the chosen backup folder" width="900"><br>
  <em>Confirmation before either action. Move backs the files up to a folder of your choice. Or delete them permanently.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/06-moving.webp" alt="Progress overlay while the move runs: 74 of 109 files (62%), the file currently being moved, and a Cancel button" width="900"><br>
  <em>The move running. To the same drive it's instant. To another drive, the more GB the longer it takes.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/07-success-done.webp" alt="Success overlay showing 5.56 GB freed, with 109 files moved to the backup folder and a note to delete that folder when all is well" width="900"><br>
  <em>Done. Space reclaimed. Files backed up until you're satisfied all's well. Then delete the backup folder.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/en/08-scanned-again-all-clean.webp" alt="All clean overlay after scanning again: nothing to clean up in C:\Windows\Installer" width="900"><br>
  <em>After scanning again. Nothing left to clean.</em>
  <br><br>
</p>

## How it works

When Windows Installer installs a program, it keeps a copy of the installer (an `.msi` file) in `C:\Windows\Installer` and, when it applies an update (a `.msp` patch), it keeps a copy of that too. It works from those copies whenever the program is repaired, updated or uninstalled later, which is why they stay long after the installation has finished. Copies nothing needs any more stay as well, for example those of programs uninstalled since and old updates a newer one has replaced.

InstallerClean lists a file as safe to delete for one of two reasons:

- **Orphaned:** nothing on the PC claims it. No installed program and no registered update names it.
- **Superseded:** Windows records that a newer update replaced it, and no program here could go back to it. Windows keeps such a file until every program it belongs to has been uninstalled, or the update removed from all of them, so a PC that has had Adobe Acrobat for a while can be holding several.

InstallerClean knows about the programs Windows Installer has a record of on the PC when it scans, and everything below is about them.

### Deciding which files nothing needs

**It asks Windows Installer, and reads the same records a second way.** It asks Windows Installer, through its API in `msi.dll`, for every program installed on the PC, in every account, and every update registered against each one, with the cached file each names. Windows hands these over one at a time until it says there are no more, and a list that stops early looks the same as one that reached the end. So InstallerClean also reads the same records straight out of the registry, for every account, where a key hands over its whole list at once, and asks about any program the registry names and the first reading missed. The second reading can only add to what is still needed.

**It matches each record to the file itself, not to how its name is spelt.** A record names its cached file by a path, and the same file can be reached by several (a short name, a link, another route to the same folder). InstallerClean asks Windows which file on disk each path really is, and compares files, not names. If Windows won't identify a record's file, or won't say where a recorded path points, no file found by listing the folder is listed that time, because any of them could be the one that record meant.

**It asks from the other end too.** An Orphaned file is decided by something missing, and InstallerClean failing to find a record would look the same. So before listing an unclaimed installer, it opens the file, reads which program it is for, and asks Windows whether that program is installed. If it is, the file stays, unless every installation of that program can be shown to use a different file. It also compares the file with the places each program was installed from, since a program can go back to those. An unclaimed update file is asked which update it is, and stays while Windows still has that update registered, unless the registered update's own cached copy is a different file that is there. A file it can't open, identify or compare stays. A network drive or share that doesn't answer in time is given up on for that scan: every file that depended on it stays, and InstallerClean names the drive or share so you can scan again once it responds.

**A replaced update is listed only when no program could reach back for it.** An update can be registered against several programs and replaced under only one of them. So a Superseded file is listed only when:

- Windows records that the update can't be uninstalled;
- every program on the PC has been asked whether it holds the update, and none still has it applied;
- the programs the update file itself names have been asked too;
- none of the programs that hold the update, or that it names, holds any update that Windows says can be uninstalled, because undoing one can reach back for the older file;
- no installed program that the update could still be applied to is without it.

If any of that can't be answered, the file stays and, if the scan couldn't settle a program or a record at all, no Superseded file is listed that time.

**If it can't read enough, it lists nothing.** A list of programs or updates that comes back unreadable, that Windows refuses or that doesn't come to an end stops the scan, after it has tried again. So does a folder that can't be listed in full, and records that don't point at the folder's files at all. InstallerClean says why, and lists nothing.

**It leaves alone anything that may be changing.** It lists the folder before it reads the records, so a file added after that isn't a candidate. If Windows Installer is busy when the scan starts (with Windows Update, or a program being installed or removed), an installation hasn't finished, or a change to the folder is waiting for a restart, it leaves every unclaimed file alone that time and tells you to scan again. An unclaimed file that changed after the scan started stays too, judged by its times and by the NTFS change journal, which also catches a file copied in with old times. If the PC's clock went back during the scan, only unclaimed files the change journal shows unchanged are listed.

**It only touches `.msi` and `.msp` files directly in `C:\Windows\Installer`.** It doesn't go into subfolders, and leaves alone any file that is a link, or that Windows resolves to somewhere outside the folder.

<details>
<summary>The Windows Installer calls this uses</summary>

- `MsiEnumProductsEx` to list every installed program, and again with a single product code to ask whether one particular program is installed
- `MsiEnumPatchesEx` to list registered updates, both per program and across the whole PC
- `MsiGetProductInfoEx` to read a program's name, the cached file it names, and whether it is one of several installations of the same program
- `MsiGetPatchInfoEx` to read an update's state, whether Windows can uninstall it, and the cached file it names
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` and `MsiSourceListGetInfo` to read where each program was installed from
- `MsiDeterminePatchSequence` to ask whether a replaced update would still apply to a program that doesn't have it
- `MsiGetSummaryInformation` and `MsiSummaryInfoGetProperty` to read out of an update file which programs it can be applied to
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` and `MsiRecordGetString` to read out of an installer file the program it is for

</details>

### When you press Move or Delete

**It checks again first.** Nothing happens until you confirm. Then InstallerClean waits until Windows Installer isn't busy, and runs the whole decision again on every listed file, reading the records afresh, while it watches Windows Installer's records in the registry. If they change during the check, it checks again. A file the second check doesn't confirm is left alone, and the finished screen says how many. The window waits for Windows Installer as long as it takes, with Cancel there; the command line waits up to 30 minutes ([Before you script it](#before-you-script-it)).

**Then it handles one file at a time.** For each file, it:

1. opens the file so that nothing else can read, write or run it;
2. marks it for deletion where it stands;
3. checks once more that Windows Installer's records haven't changed and that it isn't installing anything;
4. lets the delete go through. For a Move, the file is already in your backup folder by then.

If anything has changed or goes wrong, it leaves the file in its place. In the rare case Windows won't let it, the finished screen says where the file is and where it belongs.

**It keeps the PC awake while a Move or Delete runs.** It asks Windows not to let the PC sleep by itself, and withdraws the request when the run ends. The screen can still turn off, and closing the lid or choosing Sleep still puts the PC to sleep.

**Move is a backup you can put back.** Before it starts, InstallerClean checks the backup folder: a full path, not inside `C:\Windows\Installer` or a Windows system folder, somewhere it can write a file and read it back, with room for the files if they're going to another drive. On the same drive a Move is a rename, so the space doesn't come back until you delete the backup. To another drive it copies each file, checks the copy is complete and on disk, and only then removes the original. If the backup folder already holds a file of the same name, it replaces nothing: it leaves both where they are and names that file, so every file it moves can go back under its own name. If a later install, update or repair were ever to need one of them, you would put the files back into `C:\Windows\Installer`.

### If a Move or Delete is cut short

**If the power goes,** nothing is lost: each file is in its place, deleted, or in your backup folder. A Move cut part way can leave a file in both places.

**If InstallerClean is closed or killed at the moment a file is marked,** Windows removes the file's name from `C:\Windows\Installer`, but the file itself is kept, whole and under its own name, in a folder inside `C:\Windows\Installer\InstallerClean-temp`. Don't delete it: Windows Installer may still need it. InstallerClean puts it back at the next scan, before it lists anything, and when it is uninstalled. If it can't, it names the file and says where it belongs, so you can move it back yourself.

Versions 3.9.0 and 3.9.1 made a scheduled task to put such files back. This version makes none. It removes those tasks once they have nothing left to put back, and uninstalling it removes them all.

## Download

Three builds, choose one:

- **Portable** (`InstallerClean-portable.exe`): one file. No install, no uninstaller: double-click it and it runs. Keep the file somewhere for next time, or delete it when you're done.
- **Setup** (`InstallerClean-3.9.2-setup.exe`): a regular Windows installer. Adds a Start Menu entry and an uninstaller. Tucked into Programs so it's easy to find six months from now, or to run more often than that if you install and uninstall a lot of software.
- **CLI** (`installerclean-cli.exe`): the command-line version on its own, one file. No install, no uninstaller. Drop it on a client, run a scan or a clean, delete it. Built for scripting, scheduled tasks and mass deployment, where you want the operations without a desktop app on the client. See [Command line](#command-line) for the arguments and exit codes.

The setup's file name carries its version number, so a downloaded copy says what it is. The CLI keeps its plain `installerclean-cli.exe` name, so scheduled tasks and scripts that point at it keep working across updates.

Download from the [releases page](../../releases/latest), then run. It's unsigned, so Windows shows an "unknown publisher" warning; the [FAQ](#unknown-publisher) explains what you'll see and why it's safe.

The app scans automatically on startup. Review the results, then click **Move** or **Delete permanently**.

Or install via [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Or install via [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Or install via [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Checking the download itself

InstallerClean is unsigned. Here's what you can check before you run it:

- Every download's SHA-256 is on its release page, so you can confirm your copy is the file that was published.
- Source is here at [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). The scan, query, move, delete, settings and pending-reboot services are covered by an automated test suite that runs on Windows on every push to `main` and on every pull request, and the CI badge at the top of this page reports the result.
- Release builds are deterministic: the same source, the same SDK and the same publish flags produce the same bytes, and a release can't be tagged unless every build input matches the source at that tag. So you can check out the tag, build it yourself and compare hashes with the published ones. Each release's notes carry what you need for that: the SDK version it was built with, and the publish flags for any download that wasn't built with the defaults. The setup is compiled by Inno Setup rather than by the SDK, so reproducing its hash also needs the same Inno Setup version and a compile through `scripts/compile-setup.ps1`, which gives every file the setup packs the commit's date and time.
- <!-- downloads-start -->169,000+<!-- downloads-end --> downloads across GitHub, MajorGeeks and Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) test each submission in a virtual machine and list it only if it passes their review.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="MajorGeeks certified 100% clean" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) reviewed it and certified it free of spyware, adware and viruses.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Softpedia 100% free award, certified no spyware, no adware and no viruses" width="190"></a>

## FAQ

<a id="admin"></a>

**Why does it want Administrator?** Two reasons. Anyone can read `C:\Windows\Installer`, but only an administrator can change it: moving or deleting files there, and making InstallerClean's temporary folder in it, need administrator rights. And an administrator may ask Windows about programs installed under any account on the machine, where a non-administrator may not: run it without, and Windows would say a program isn't installed when it is, inside the check that decides whether a file is still needed.

<a id="unknown-publisher"></a>

**Why does Windows say "Unknown publisher"?** InstallerClean isn't code-signed, and Windows marks files downloaded from the internet, so on first run SmartScreen usually shows "Windows protected your PC" with the publisher listed as unknown. A paid signing certificate costs money every year and I'd rather keep the app free than pay for one, so I applied to SignPath Foundation, who sign open source software for nothing, and InstallerClean has been accepted (see [Code signing policy](#code-signing-policy)). The certificate hasn't been issued yet so, for now, click **More info**, then **Run anyway**. It's safe to do: the source code is public, and [Checking the download itself](#checking-the-download-itself) shows how to make sure your copy is the one that was published.

**Does it work on Windows 7 or 8?** No. It needs Windows 10 version 1607 or later, or Windows 11. The setup refuses to install on anything older, and the portable and the command line say so and stop.

## Command line

`installerclean-cli.exe` is the command-line version: the same scan, Move and Delete, with no window. It waits until it has finished before it returns, so a script or a scheduled task can wait on it.

### Flags

| Flag | What it does | Also accepts |
|---|---|---|
| `/s` | Scan only. Lists what it would remove, with the name, size and reason for each. Removes nothing. | |
| `/d` | Scan, check again, then delete the unneeded files permanently. | |
| `/m` | Scan, check again, then move them to the folder saved in the GUI. | |
| `/m PATH` | Scan, check again, then move them to `PATH`, a full path outside `C:\Windows\Installer` and the Windows system folders. Quote it if it has a space in it. | |
| `--help` | Print the usage and exit `0`. | `/?`, `-h` |
| `--version` | Print the version and exit `0`. | `-v` |
| `--notices` | Print the notices and licences of the third-party work inside InstallerClean, and exit `0`. | |

Flags are case-insensitive, so `/S` and `/D` work as well as `/s` and `/d`. Only one of these flags per run: they can't be combined, and `/s` and `/d` take no path after them. `/noupdate` can be added to any of them, before or after it ([Before you script it](#before-you-script-it)).

Every run that scans, `/s` included, first puts back any installer file a cut-short Move or Delete left in InstallerClean's temporary folder, where Windows lets it, and says so. `/d` and `/m` then check every file again before acting, as the window does ([How it works](#how-it-works)).

Run with no argument and it prints the usage and exits `1`, so a scheduled task that loses its flag fails visibly instead of quietly doing nothing. A flag it doesn't recognise prints an error line, then the usage, and also exits `1`. An unquoted move path with a space in it is refused the same way rather than silently truncated, and the message tells you to quote it.

### Exit codes

These are the codes the tool itself documents in `--help`:

| Code | Means |
|---|---|
| `0` | Success. The run did what it was asked and nothing failed. |
| `1` | Nothing processed. The run failed, or was refused. |
| `2` | Partial. Some processed, some not, including a Ctrl+C part way through, or Windows Installer staying busy for 30 minutes after some files were done. |
| `75` | Transient. Something that clears by itself blocked the run before anything was processed: the window or another InstallerClean run holding the lock, Windows Installer staying busy for 30 minutes, its records changing on every check, or a change to the folder waiting for a restart. The printed message says which. |
| `130` | Cancelled with Ctrl+C before anything was processed. |

`1` covers a refusal as well as a failure, and a refusal is not a fault: a destination that's simply full, or a registry value the app couldn't read before touching anything, both land here. `0` means nothing failed, not that nothing is left: `--help`, `--version` and a scan-only run all exit `0` whether the scan found sixty-eight files or none, and a file the check before acting no longer confirms is left alone and reported, not counted as a failure.

### The event log

Every scan, Delete or Move writes an outcome entry to the Application log, and may add one or more notices beside it. The Event ID is a stable machine contract, so an RMM can filter on the number without parsing any text:

| ID | Means |
|---|---|
| `1000` | Success |
| `1002` | Partial |
| `2000` | Skipped, transient |
| `4000` | Hard failure |
| `3000` | Notice: the scan couldn't account for every installed product |
| `3001` | Notice: files Windows expects are missing from the folder |
| `3002` | Notice: files InstallerClean couldn't be certain about were left alone |
| `3003` | Notice: superseded files InstallerClean couldn't be certain about were left alone |
| `3004` | Notice: the scan, or a check made before or during a Move or Delete, stopped waiting for a drive or share and left alone the files it still had to check against it |
| `3005` | Notice: the command-line tool found a newer version and is running the command with it |
| `3006` | Notice: the command-line tool couldn't update itself to a newer version, and why |
| `3007` | Notice: a newer version of InstallerClean wasn't installed in place of the copy being updated |
| `3008` | Notice: files an earlier Move or Delete had left in InstallerClean's temporary folder were put back into the Installer folder |
| `3009` | Notice: files an earlier Move or Delete had left in InstallerClean's temporary folder couldn't be put back yet |
| `3010` | Notice: InstallerClean didn't save its settings, report or crash log, because its folder, or the NoFaff folder holding it, is a junction or symbolic link |

The `3000` band is a notice rather than an outcome, and doesn't count as a run result, with one exception: a run cancelled after its update failed writes its `3006` as its only entry. The app's window writes `3008` and `3009` too, the window can write `3010` as the command line can, and the newer version an update from either one starts writes `3007`. Entry type is Information where nothing went wrong with the run and Warning where it did, `4000` included: nothing is written at Error level. **The event log is always in English**, whatever the machine's display language, so a grep on a known phrase has a stable target. The console is the translated surface: it follows the machine's own language, and sizes and dates its region.

### Recipes

Audit to a file, removing nothing:

```
installerclean-cli /s > audit.txt
```

Monthly move to `D:\InstallerBackup`, with the CLI dropped at `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

The task blocks until the run finishes and records the exit code as its Last Run Result, so an RMM can key off the codes above.

From PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Done, nothing failed' }
    2       { 'Partial, check the output' }
    75      { 'Blocked, try again later' }
    default { "Failed ($LASTEXITCODE)" }
}
```

### Before you script it

- **Old updates handed to new installs.** If your PCs get updates through WSUS or a shared install point, read [this note](#sysadmins) first.
- **It needs elevation.** All of it does, `/s` included. From a prompt that isn't elevated, Windows refuses to start it and hands your shell `740`.
- **The GUI's saved folder is per-user.** A task running as SYSTEM or a service account won't see it, so those runs have to pass `/m PATH`.
- **SYSTEM reaches the network as the machine account**, so a `\\server\share` destination needs rights given to that account.
- **It updates itself.** Before it scans, it checks GitHub for a newer version and, where there is one, downloads it and runs the command with that. With no one at a console to ask (a scheduled task, or output redirected), it updates without asking. Add `/noupdate` to keep the version you have, or turn off automatic update checks in About for the account the task runs as.
- **`/d` and `/m` wait for Windows Installer.** If it is busy (an installation running or not finished, or its service still running after one), they wait, before the first file and again whenever it gets busy during the run. If it stays busy for 30 minutes without a break, the run stops: `75` if no file was tried yet, `1` if a file failed and none was done, `2` if some files were done. A change to the folder waiting for a restart isn't waited for: the run exits `75` straight away. Give a scheduled task or RMM job a time limit well over 30 minutes.
- **`/s` runs beside the desktop app.** It doesn't take the machine-wide lock, so you can scan while the app is open. If another InstallerClean run is putting files back at that moment, `/s` waits up to a minute for it, then scans either way. `/d` and `/m` take the lock and exit `75` straight away if the app's window is open, or another InstallerClean run or the uninstaller holds it.
- **Everything goes to stdout**, errors included, once it has started. Key off the exit code rather than parsing the text. The refusals on a PC it can't run on (Windows 10 older than version 1607, or no .NET Framework 4.8), and the one for a configuration file planted beside it, go to stderr, and exit `1`.
- **Move refuses rather than renames.** If the destination already holds a file of that name, that file is left in the cache and named in the output, and the rest of the batch still moves. A run where every file collides processes nothing and exits `1`.
- **Nothing empties the backup folder.** `/m` only ever adds. It wants its own clear-out.
- **`taskkill /pid` is not a graceful cancel.** The next run recovers the single-instance lock. A run killed while a file is marked leaves it in InstallerClean's temporary folder until the next scan puts it back.
- **The first run registers an event-log source**, at `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Leave it there: Event Viewer reads an entry's description through its source, so removing it turns every entry the tool has already written into an unknown-source error.

### Why `installerclean-cli` and not `installerclean.exe`

`InstallerClean.exe` is the window and ignores command-line arguments. `installerclean-cli.exe` is a real console process, so it blocks the prompt until it finishes and redirects and pipes like anything else. The setup installs both. The portable download is the GUI only; download `installerclean-cli.exe` on its own from the [releases page](../../releases/latest) if you want the command line without the window.

<a id="sysadmins"></a>
### If you manage PCs through WSUS or a shared install point

*If your PCs get their updates only from Windows Update or the programs' own updaters, this isn't you: they give a program the newest update, and the newest one works.*

**What could happen.** InstallerClean checks the programs on the PC when it scans. A program installed or reinstalled after that, if it is then given an old update that a newer one had replaced, could fail to install, because the copy Windows kept of that old update has gone. Only files listed as Superseded are involved. It has only been made to happen with test programs built for it, and nobody has reported it.

**Whether it's you.** It is, if new installs on your PCs get their updates from somewhere that still holds older, replaced ones:

- a shared install point with an Updates folder (Office 2007, 2010, 2013 and 2016 can be set up this way);
- WSUS or Configuration Manager, with replaced updates still approved;
- a script or package that installs a fixed list of `.msp` updates;
- an old update file applied by hand to a program installed after the clean-up.

**What to do.** One of these:

- first take the old, replaced updates out of the install folder, WSUS approvals or update list, keeping only the current ones, then run InstallerClean. WSUS lets you decline superseded updates, Configuration Manager expires them after a set time, and for Office 2013 and 2016 Microsoft lists the latest updates;
- or use Move, and keep the backup: if an install then fails, put the files back into `C:\Windows\Installer` and run the install again;
- or don't use InstallerClean on those PCs.

## Accessibility

InstallerClean is built to be fully usable from the keyboard and with a screen reader.

- **Keyboard-operable throughout.** Everything the app does is reachable from the keyboard, and the detail-window columns sort from the keyboard too, so nothing here needs a mouse. The title-bar buttons behave like the Windows ones and are reached with Alt+Space or Alt+F4. Keyboard focus stays visible wherever it lands.
- **Narrator and Voice Access.** Every control is labelled, and the visible word on a button is the word that activates it by voice. When a Move or Delete finishes, the outcome is read aloud.
- **Built to be read.** Text meets WCAG AA contrast throughout the dark theme.

If anything here gets in your way, [open an issue](../../issues). I treat an accessibility problem as a bug.

## Code signing policy

InstallerClean has been accepted by [SignPath Foundation](https://signpath.org) for free code signing, a programme that signs open source software so it stops arriving on your machine from an unknown publisher. The certificate itself hasn't been issued yet, so the downloads here are unsigned today and Windows will warn about them.

Once it's issued, releases will carry the line SignPath ask for: free code signing provided by SignPath.io, certificate by SignPath Foundation. The certificate belongs to the foundation rather than to me, because a certificate has to be issued to a legal entity and a one-person project isn't one. It doesn't mean InstallerClean is theirs, or that they're involved in it beyond the signing.

**Roles.** InstallerClean has one maintainer. Committers and reviewers, meaning who can put code into the project: me. Approvers, meaning who can authorise a release to be signed: me.

## Privacy

The first time you run InstallerClean on a PC, the result screen has a "Send anonymous report" box, and the report goes when you close that screen unless you untick it. In rare cases a later run offers one follow-up report, so I can see whether files the first run had to leave alone could be cleaned up the second time. The report says what the scan found, what it left alone and why, whether you moved or deleted, how much that freed, how long it took, and anything that failed, along with the app's version, the language you read it in, the language Windows is set to, your Windows version and a random code made for the report, so that it's only counted once if it's sent more than once. No file names, no folder names, no account name, nothing that identifies your machine and nothing that could tie two reports together. The small "i" beside the box lists what it holds, and "See exactly what's sent" shows you the report itself. The reports are what the chart at the top of this page is drawn from, so anyone can see how much space people are actually reclaiming. They also tell me whether the app is working, and what it's leaving alone, on machines other than my own.

No ads. The only other connections are a version check when the app starts (one request to GitHub which you can turn off in the About window) and buttons linking to GitHub and a page where you can donate if you're feeling generous. Full [privacy policy](PRIVACY.md).

## What it doesn't do

- WinSxS (`C:\Windows\WinSxS`) is a different folder with different rules. For that one, run `Dism /Online /Cleanup-Image /StartComponentCleanup` from an elevated prompt.
- No background service and no auto-clean. The app runs only when you launch it.
- It doesn't change your installed programs or the Windows Installer database, only reads them. It writes two things to the registry: the one-time event-source registration that lets its entries appear in the Windows Event Log, made by whichever of the command-line tool or the app writes an entry first, and a value recording that the PC has had its first run, so the first anonymous report is offered once.
- It makes two kinds of connection off its own bat: a quick check of GitHub's releases page for a newer version when you run it, which you can switch off in About, and an anonymous report of a PC's first run, and in rare cases one follow-up (numbers about the run, nothing that names you or your files), unless you untick its box. Everything else only happens when you tell it to: links to the GitHub docs and a donate page, which open in your browser if you click them.
- No toolbars, no bundled software, no adware.

## Alternatives

If you've searched for this folder before, the tool you'll most likely have found is [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). It did this job first, it did it for a decade before InstallerClean existed, it's still going strong, and InstallerClean would not exist without it.

I made InstallerClean because PatchCleaner is closed source, hasn't had an update since March 2016, and excludes Adobe files by default. That exclusion is there for a good reason, and HomeDev said so plainly in the release notes at the time:

> *"There is a known issue in previous versions where PatchCleaner falsely identifies Adobe Acrobat Reader patches as not being required. Adobe do something proprietary when it comes to their automatic updating such that if PatchCleaner removes the 'orphaned' patches from the installer directory, Adobe Reader automatic updates will no longer successfully install."*
>
> [PatchCleaner release notes, version 1.4.0.0](https://www.homedev.com.au/free/patchcleaner)

The filter that went in with it looks for the word "Acrobat" in a file's metadata and in its signature. On the machines where Acrobat is the worst offender, that can be most of the space:

> *"I've downloaded Patchcleaner to delete the orphaned .msp files, but apparently this would only free up 250 MB of space. 29 GB of the files are 'excluded by filters', so Patchcleaner doesn't seem to help."*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/)

The difference between the two tools here is what each asks Windows for, not a difference of opinion about Adobe. Windows Installer's list of a product's *applied* patches leaves out the ones a newer patch has replaced, so a tool reading that list meets a superseded patch's file as a file nothing claims, the same as any other. The exclusion filter is what catches the Adobe ones by name. InstallerClean asks Windows about patch state instead, so a superseded patch arrives labelled as one, and what happens to it is decided on what Windows records about it rather than on what its name says. Here's how the two compare:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Last updated | 2026 (active) | 3 March 2016 |
| Source code | Open source (Apache 2.0) | Closed source |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | Windows Installer API in `msi.dll` (in-process) | Windows Installer COM (out-of-process via VBScript) |
| Superseded patches | Identified from Windows Installer's patch records | Not told apart from unclaimed files |
| Adobe files | Superseded patches detected and labelled | Excluded by a name filter, on by default |

> **A note on `Win32_Product`:** The common-but-broken approach for listing installed products is `Win32_Product` (WMI), which [triggers MSI repair operations](https://gregramsey.net/2012/02/20/win32_product-is-evil/) on every product during enumeration. Both InstallerClean and PatchCleaner avoid it. InstallerClean calls the Windows Installer API in `msi.dll`; PatchCleaner runs a helper script that uses the Windows Installer COM object. That script is called `WMIProducts.vbs`, which makes it look otherwise, but the file is Microsoft's own sample script with an edit, and it asks Windows Installer rather than WMI. The name is the only misleading thing about it.

<a id="recovery"></a>
## If a file is ever missing from `C:\Windows\Installer`

Windows needs a file in that folder only when it updates, repairs or uninstalls the program it belongs to. If the file is missing, what happens then depends on its kind:

- **An installer** (`.msi`): Windows uses the program's original installer instead, if it can still reach it. If it can't, the step fails and the program stays as it was.
- **An update** (`.msp`): a repair, or removing a later update, can quietly undo that update, and the program loses its fixes.

InstallerClean lists a file as safe to delete only when it is not needed, but it does know when a file is missing, so it flags any it finds with a warning triangle and a link pointing here. To put a missing `.msi` file back:

1. Find out your installed program's version number (Settings, Apps, Installed apps).
2. Download the installer **for that version** from its maker. A newer one won't work, and neither will uninstalling first: both have to remove what's installed before they can go on, and removing it is the step that needs the missing file.
3. If the installer's name ends in `.msi`, open the Start menu, type `cmd`, right-click Command Prompt and choose Run as administrator. Then type this, with the path to the file you downloaded:

   ```
   msiexec /fv "C:\Users\you\Downloads\the-installer.msi"
   ```

   Opening the installer the usual way won't do it: Windows asks where the original is instead.
4. If its name ends in `.exe`, run it and choose Repair if it offers that.
5. Scan again in InstallerClean. The warning goes once the file is back.

This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. What follows is its own, fuller account:

<details>
<summary>Microsoft's fuller position</summary>

Full guidance: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*It may not show up straight away:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*The files are unique per machine, so you can't copy one from another PC:*
> "Missing files cannot be copied between computers because the files are unique."

*If you have a backup made before the file went missing, Microsoft lists four routes, in this order:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*And the catch on all four. This is about a system backup, not about a folder you moved files to yourself: those you can copy straight back, confirming the administrator prompt Windows shows when you copy into the folder.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*The recommended recovery, and its blunt limits:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

If InstallerClean is ever the reason a file is missing, I want to know. [Open an issue](../../issues) and I'll fix it.

## Requirements

- Windows 10 (version 1607 / build 14393 or later) or Windows 11
- .NET Framework 4.8, which Windows 10 has included since version 1903 and Windows 11 always has. On an earlier Windows 10 without it, the setup and the app say so and link to Microsoft's download.
- 64-bit Windows. The setup won't install on 32-bit and will tell you so.
- Administrator rights, for the setup and for the app (only an administrator can change `C:\Windows\Installer`)

See [Download](#download) for setup, portable and CLI build options.

## Building from source

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Run the tests:

```
dotnet test src/InstallerClean.Tests/
```

## Contributing

Found a bug or have a suggestion? [Open an issue](../../issues) or start a [discussion](../../discussions). Pull requests welcome. Please run `dotnet test` before submitting.

The app, the installer, the command line and this README come in 17 languages, and there's an Arabic README as well. In the app, the installer and the command line, the Japanese and the Dutch were contributed complete by coolvitto and RijckAlex, and the Italian is my own machine translation corrected and approved by bovirus, all three native speakers; the rest are my own machine translations. Every README is my own, in every language. I put a lot of effort into them, but they won't be perfect, and I decided to ship them as they are rather than hold them back until a native speaker could check each one. If you speak English and one of these languages and spot anything that could be improved, I'd be glad to hear it, in an [issue](../../issues/new?template=translation_review.md), a pull request or a [discussion](../../discussions).

## Support the project

If InstallerClean frees some space and you're feeling generous, I'd really appreciate a [small donation](https://nofaff.netlify.app/support). There's a ❤️ button in the app which links to the same place. Any amount will be gratefully accepted. Thanks very much to everyone who's donated so far. It's been a huge amount of work and I'm happy it's been worth it.

## Star history

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Line chart of InstallerClean's GitHub stars over time" src="docs/star-history-light.svg" width="800" />
</picture>

## Licence

[Apache 2.0](LICENSE)

InstallerClean includes fonts, icons and code from other projects, each under its own licence, all listed in [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Every download carries that file's text: the app shows it from its About window, and `installerclean-cli --notices` prints it.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Enjoy!
