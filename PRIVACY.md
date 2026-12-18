# InstallerClean privacy policy

Last updated 18 December 2026.

InstallerClean never collects anything that could identify you, your PC or your files. No ads, no tracking. It can send me one anonymous report of how its first run on your PC went (and, in rare cases, one follow-up report from a later run), which you can stop by unticking a box or answering no in the command-line tool. It also checks GitHub for updates, which you can turn off. That's all it sends.

## The anonymous report

When InstallerClean's first run on a PC ends, its result screen has a box, "Send anonymous report", which starts ticked. If it's ticked, the report goes when you close that screen, and in rare cases you'll be offered one follow-up report on a later run. If you untick it, nothing is sent and you won't be asked again. If InstallerClean crashes or is ended from outside, in Task Manager for example, before you close it, nothing is sent. The small "i" beside the box shows what the report holds.

A follow-up report is offered only when your first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. It comes on your next run that doesn't have to leave files alone for that reason, and shows how that run went, so I can see whether those files could be cleaned up the second time. It holds the same details as the first report, plus how many files your first run left alone, and why. If a report can't be sent, because there's no network for example, InstallerClean keeps it and tries again each time you open it until it goes. A kept report is sent only where InstallerClean can save its settings, which is how it records that the report has gone.

**What it holds.** Numbers and fixed labels, and one random code:

- InstallerClean's version, the language it was showing, how it was got (setup, portable, Scoop, the command-line tool on its own, built from source, or not known), whether the run was in InstallerClean or the command-line tool, and the version of the report's format.
- Windows 10 or 11, whether it's x64, Arm or 32-bit Windows, which build and update of Windows it is, and the language and Country or region Windows is set to.
- Whether the run was a scan, a Move or a Delete, whether it finished, stopped part-way (and why) or was cancelled, how long the scan and the Move or Delete took, how many files it moved or deleted, how many it couldn't, and how much space it freed. For a Move, whether the files went to the same drive, another drive, a removable drive or a network share.
- For a Move or Delete, how often it had to check the remaining files again, and why, how long it waited for Windows Installer to finish, how many files something else had open, and how many files it put back where they were because a check it made along the way didn't come out clean.
- How many installer files Windows has a record of, how many are missing, how many were no longer needed, and how much space they take.
- How many files InstallerClean left alone, and why.
- How many files a scan put back into the Installer folder after an earlier Move or Delete had set them aside and not put them back, and how many it couldn't put back because a file with the same name was already there or Windows refused.
- How many programs and patches Windows has a record of, and how each of InstallerClean's checks of those records and of the installer files came out, including any it couldn't read.
- How often it had to wait for a slow drive or network share, and how many it gave up on.
- Whether Windows still makes old-style short file names, and how many file names are too long to be one.
- Counts of anything that went wrong, by kind.
- For a Move or Delete, whether the start-up task that puts files back was made. Where Windows permissions kept it from being made, what kind of file or folder was at fault and what kind of account had the permission, but not the file's name or the account's.
- On a follow-up report only: how many files your first run left alone, and why.
- A random code made for this report, so that it's only counted once if it's sent more than once. It's made from nothing on your PC, and nothing else InstallerClean saves or sends carries it.

Nothing in it names you, your PC, a file, a folder, a drive or a program.

**Where it goes.** To nofaff.netlify.app, a site of mine hosted by Netlify. Netlify receives your IP address with the report, as any web host does with any request. My code that receives the report never reads your IP address or stores it, so I never see it. What my code keeps is the report, the time it arrived and the version of InstallerClean that sent it. The reports are what this chart is built from:

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-en-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-en-light.svg" />
    <img alt="Bar chart of how many reports freed space and how much they freed" src="docs/reports-en-light.svg" width="800" />
  </picture>
</p>

**On your PC.** The report is saved as `last-run.json` in `%LOCALAPPDATA%\InstallerClean` when that result screen appears, or when the command-line tool asks, whether or not you leave the box ticked or answer yes, and that file is exactly what's sent. The "See exactly what's sent" link in the panel the small "i" opens shows it to you. A follow-up report is saved in the same file, in place of the first.

## Update check

When you open InstallerClean, it asks GitHub whether there's a newer version. That's one request to github.com. If there is one, InstallerClean says so, and also reads update.json, a small file in that version's release on GitHub that says what each download needs, to tell whether this copy can install it. A copy installed by Scoop doesn't read update.json, because Scoop does its updating. With each request, GitHub sees your IP address, as any website does, and a line naming InstallerClean and its version. Nothing else is downloaded unless you click Update now, which downloads the newer version from its release on GitHub and installs it. Check for updates makes the same check, only when you click it.

The command-line tool makes the same check before a scan, Move or Delete. Where its window is on screen and nothing is piped into or out of it, it asks before it updates, and updates if nobody answers within a minute. Anywhere else, such as a scheduled task set to run whether or not anyone is logged on, it updates without asking. Either way it downloads the newer version from GitHub, runs the command with it, and then puts the newer version in its own place.

You can turn the check off in the About screen, which turns it off for InstallerClean and the command-line tool, for the Windows account that runs them. Adding `/noupdate` to a command skips it for that run.

## The first-run record

To know a PC has had its first run, InstallerClean sets a value named `FirstRunRecorded` in the registry at `HKEY_LOCAL_MACHINE\SOFTWARE\NoFaff\InstallerClean`. It covers every Windows account on the PC, and it stays there if you uninstall InstallerClean. To tell whether the PC was cleaned before that value existed, InstallerClean also looks, on your PC, for an earlier report from your account and for the command-line tool's entries in the Windows event log.

## The command-line tool

Where its window is on screen and nothing is piped into or out of it, it asks whether to send the same anonymous report as InstallerClean, once, after the PC's first run (not one you stop with Ctrl+C), and sends it only if the answer is yes. Where a follow-up report is due, it asks once more after a later run. The question names the file the report is saved in, and typing `?` shows what the report holds and the report itself. If the report can't be sent, it is kept, and the next such run sends it without asking again. A kept report is sent only where InstallerClean can save its settings, which is how it records that the report has gone. Anywhere else, such as a scheduled task set to run whether or not anyone is logged on, it sends no report, and checks for updates as set out above. It writes one summary line per run to the Windows Application event log, with further lines for conditions it found on the PC and for each newer version it runs or can't run, and where one could not be put in its place. After a Move or Delete that moves or deletes files, or ends where how far it got isn't known, or when it asks to send the report, it sets the `FirstRunRecorded` value described above. The summary lines, the notices and the value stay on your PC.

## The tip buttons

The Leave a tip buttons open the tip page, nofaff.netlify.app/support, in your browser, and only when you click one. The address they open carries two short codes: the language InstallerClean is showing, and the Country or region Windows is set to, for example `?lang=de&region=AT`. The page uses them to show itself in that language and, where the page has one for that country, to list the way of paying used there straight after Ko-fi. Where Windows gives no two-letter code for your Country or region, the address carries the language alone. The page, and any page it sends you on to for the payment, sees that address and, as any website does, your IP address. The command-line tool prints the tip page's address with neither code.

## Everything else stays on your PC

In `%LOCALAPPDATA%\InstallerClean`, for your Windows account:

- `settings.json`: the folder you chose for Move, the language you picked, whether the update check is on, and whether your report has been sent or is waiting to be, and, if a follow-up report is due, what it will say about your first run.
- `crash.log`: details of any error, with the one before kept as `crash.log.old`.

On a PC where an earlier version kept these files in `%LOCALAPPDATA%\NoFaff\InstallerClean`, InstallerClean moves them here the first time it starts.

None of these files is sent anywhere.

The buttons for the documentation and the project page open them in your browser, and only when you click them. The source is public at [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean), so you can check every word of this for yourself.
