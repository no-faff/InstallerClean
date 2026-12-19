; InstallerClean Inno Setup script.
;
; AppId stays constant across versions ("InstallerClean") so Windows
; treats every shipped version as the same product; the uninstall
; entry lives at HKLM\Software\Microsoft\Windows\CurrentVersion\
; Uninstall\InstallerClean_is1. Changing AppId breaks Add/Remove
; Programs continuity across versions.
;
; AppVersion is passed in by scripts/compile-setup.ps1, which CI and the release
; build both run, reading it from Directory.Build.props:
; "ISCC.exe /DAppVersion=X.Y.Z ...". A compile
; without it fails here rather than falling back, and there is deliberately no
; fallback to add: any hand-maintained default tracks the shipping version only
; until the version bump that forgets it, and a stale one produces a setup whose
; Add/Remove Programs entry states a version the binaries inside it are not,
; silently, on the one build nobody checks. There is no correct value to fall
; back TO.
[Setup]
#ifndef AppVersion
  #error AppVersion is not defined. Pass it on the command line, reading the value from Directory.Build.props: ISCC.exe /DAppVersion=X.Y.Z installer\InstallerClean.iss
#endif
; CommitTime is the UTC time of the commit being built, as yyyy-mm-ddThh:mm:ss,
; passed in by scripts/compile-setup.ps1, which reads it from git. It is the date
; and time of every packed file (TouchDate and TouchTime below) and the copyright
; year, so the setup holds nothing taken from the clock or from when a file was
; written, and two compiles of one commit give the same bytes. A compile without
; it fails here, as one without AppVersion does.
#ifndef CommitTime
  #error CommitTime is not defined. Compile through scripts/compile-setup.ps1, or pass the commit's UTC time: ISCC.exe /DCommitTime=yyyy-mm-ddThh:mm:ss ...
#endif
#if Len(CommitTime) != 19 || Copy(CommitTime, 11, 1) != "T"
  #error CommitTime must be the commit's UTC time as yyyy-mm-ddThh:mm:ss.
#endif
#define CommitDate Copy(CommitTime, 1, 10)
#define CommitClock Copy(CommitTime, 12, 8)
#define CommitYear Copy(CommitTime, 1, 4)
; The publisher name and repo URL each appear in several directives below;
; defined once here so they cannot drift apart.
#define MyCompany "No Faff"
#define MyRepoUrl "https://github.com/no-faff/InstallerClean"
; The published binaries and the setup output all sit under ..\publish;
; defined once here so the [Files] sources and OutputDir cannot drift apart.
#define PublishDir "..\publish"
; The registry key and the Release value .NET Framework 4.8 writes. They repeat
; UpdateManifest's, which the app's own check reads, and the two change together.
#define NetFrameworkKey "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"
#define NetFramework48Release "528040"
; The single-instance mutex, named by AppMutex and by the wait in [Code]. It matches
; InstanceLock.Name in src/InstallerClean.Core/Services/InstanceLock.cs, and
; scripts/check-instance-lock-name.mjs holds the two together.
#define AppMutexName "Global\InstallerClean_SingleInstance"
; The mutex Setup holds while it runs, named by SetupMutex, so a second setup does
; not start while one is renaming and writing the files in {app}.
#define SetupMutexName "Global\InstallerClean_Setup"

; The folder inside each batch's folder where a Move or Delete gives a file its second
; name. It matches InHandFolders.SecondNamesFolderName in
; src/InstallerClean.Core/Services/IInHandFolder.cs, and
; scripts/check-setup-held-copies.mjs holds the two together.
#define SecondNamesFolder "marked"
; What [Code] adds to the name of each file it holds aside while Setup writes. The
; window and the command line never delete a file under this name, which can be the
; only copy of an earlier version; Setup moves it back, or deletes it once an install
; has completed, and the uninstaller deletes it.
#define HeldSuffix ".setup-old"
; What [Code] renames a file to where it is still running and cannot be deleted, and
; is not needed: an earlier version once an install has completed, or a newer one a
; failed install left. It matches ExeReplacement.SetupDoneSuffix in
; src/InstallerClean.Core/Services/ExeReplacement.cs: the window and the command line
; delete a file under this name beside their own exe as they start, Setup deletes
; every one once an install has completed, and scripts/check-setup-held-copies.mjs
; holds the two names together.
#define DoneSuffix ".setup-done"
AppId=InstallerClean
AppName=InstallerClean
AppVersion={#AppVersion}
; AppVerName sets the name+version string Inno shows in the wizard title bar; set
; explicitly so it reads "InstallerClean <version>" with no localised
; "version"/"versione" word. Inno Setup 6's default includes that word in every
; language and offers no [Messages] override for it (an "<lang>.NameAndVersion"
; entry is unrecognised and silently ignored). Inno Setup 7 drops the word from
; the default, so on 7.x this directive is redundant but harmless; keeping it
; means the title stays correct on either compiler. The Add/Remove Programs entry
; is named by UninstallDisplayName further down and does not follow this
; directive.
AppVerName=InstallerClean {#AppVersion}
; Setup pauses with a "close the running app" prompt while the mutex's name can
; be opened, which it can while the window or a command-line Delete or Move has it
; open, held or not. A command-line scan never opens it, so Setup can meet one
; running from {app}; [Code] holds each file aside before it is written for that
; reason (HoldAllAside below). Started by an update, from the window or the
; command line, Setup first waits for the app to close (InitializeSetup below).
; The uninstaller checks it the same way, then holds the mutex itself while it
; removes the app (TakeAppMutex below).
AppMutex={#AppMutexName}
SetupMutex={#SetupMutexName}
; Setup does not close programs holding the files it replaces: a running
; command-line scan would be ended part way through, and [Code] renames each file
; aside instead, which Windows allows while it runs.
CloseApplications=no
; %LOCALAPPDATA%\InstallerClean\ user data (settings.json,
; last-run.json, settings.json.bad on a corrupt-and-recovered run,
; crash.log, crash.log.old once the log has rotated, and
; newest-version-run.txt, which 3.8.0 writes and later versions delete as they
; start) survives uninstall by
; design: the saved move destination, and settings.json's record of whether
; this account's report has gone or is still waiting to go, carry across
; upgrades.
; The CLI's Application event-log source, registered on its first run at
; HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean,
; survives too, and no [Registry] or [UninstallDelete] entry should be added
; to remove it: Event Viewer resolves an entry's description through its
; source, so deleting the source turns every audit entry the CLI has already
; written into "the description for Event ID ... cannot be found".
; The first-run mark, the value FirstRunRecorded under
; HKLM\SOFTWARE\NoFaff\InstallerClean, survives too, and no [Registry] or
; [UninstallDelete] entry should be added for it: removed, it would make a
; reinstall read as the PC's first run.
AppPublisher={#MyCompany}
AppPublisherURL={#MyRepoUrl}
AppSupportURL={#MyRepoUrl}/discussions
AppCopyright=(c) {#CommitYear} {#MyCompany}
; Win32 VS_FIXEDFILEINFO is a four-part version; AppVersion is three,
; so VersionInfoVersion / VersionInfoProductVersion pad with .0.
VersionInfoVersion={#AppVersion}.0
VersionInfoProductVersion={#AppVersion}.0
VersionInfoProductName=InstallerClean
VersionInfoCompany={#MyCompany}
VersionInfoCopyright=(c) {#CommitYear} {#MyCompany}
VersionInfoDescription=InstallerClean Setup
DefaultDirName={autopf}\InstallerClean
DefaultGroupName=InstallerClean
; The name Windows shows in Apps and Features. Inno's default here is AppVerName,
; which would carry the version into a list that already prints it in a column of
; its own, so the entry would read it twice. Setting the name explicitly leaves
; the wizard title bar alone. It does not change what winget matches on either:
; the published manifest correlates on the product code and carries no display
; name at all.
UninstallDisplayName=InstallerClean
UninstallDisplayIcon={app}\InstallerClean.exe
OutputDir={#PublishDir}
; Setup stores a date and time for each packed file and gives it to the installed
; copy. Inno takes it from the source file's last-write time; every [Files] entry
; carries the touch flag, which replaces it with TouchDate and TouchTime at compile
; time, so it is the commit's. The value is stored as UTC, which is what CommitTime
; is, so the installed file carries the commit's moment in every time zone. An entry
; added without touch packs its file's own last-write time, and CI's setup
; comparison, which compiles again after setting those times back, fails on it.
TimeStampsInUTC=yes
TouchDate={#CommitDate}
TouchTime={#CommitClock}
; The version is part of the download's name, so a setup exe sitting in a
; Downloads folder months later says which release it is before anybody opens
; its properties. The release pipeline builds the same name from the same
; version to find this file afterwards, so the two have to agree.
OutputBaseFilename=InstallerClean-{#AppVersion}-setup
; Compression=bzip; SolidCompression=no. Static antivirus models score a setup's
; hash differently under each compression setting, and lzma2 and zip draw false
; positives on this one more often than bzip does. Changing either line means
; scanning the setup again.
Compression=bzip
SolidCompression=no
; InstallerClean supports Windows 10 version 1607 (build 14393) and later,
; so an older build is blocked here with a clear message instead of failing
; at first launch. Inno Setup reads the true build via RtlGetVersion, which
; is not subject to the GetVersionEx compatibility cap, so the build-level
; floor is enforced on Windows 10 and 11.
MinVersion=10.0.14393
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
; The setup does not turn on RedirectionGuard, the Windows policy under which a process
; refuses every path through a junction or symbolic link made without administrator
; rights. Inno Setup 6.7 turns it on by default, and it then holds for every program the
; setup starts, the copy of InstallerClean it opens among them, and stops the setup
; making its own temporary folder where TEMP is behind such a link (error 448).
RedirectionGuard=no
; The uninstall keeps a log, which says whether its put-back left any file in
; InstallerClean's temporary folder inside the Installer folder (CurUninstallStepChanged).
UninstallLogging=yes
SetupIconFile=..\src\InstallerClean\Assets\app.ico
WizardStyle=modern dynamic
DisableProgramGroupPage=yes
WizardImageFile=wizard-image.bmp
WizardImageFileDynamicDark=wizard-image-dark.bmp
WizardSmallImageFile=wizard-small.png
WizardSmallImageFileDynamicDark=wizard-small.png
WizardImageAlphaFormat=defined
ShowLanguageDialog=yes
; Re-detect the wizard language each run rather than reusing the previous
; install's pick, so a language added in a later version becomes the default
; for an upgrading user whose OS matches it; the dialog still lists them all.
UsePreviousLanguage=no
; The uninstaller is signed only by the release workflow, which defines
; UninstallerSignatureDir. With SignedUninstaller=yes and no SignTool, the
; compiler writes the uninstaller it is about to embed into that folder as
; uninst-<Inno Setup version>-<hash>.e32 and stops, unless a signed copy of that
; exact file is already there. The workflow compiles once to get the file, has it
; signed with the executables, puts the signed copy back and compiles again. The
; hash is of the file's contents, so the second compile stops the same way if
; anything that goes into the uninstaller changed in between. An installed
; unins000.exe then carries the setup's publisher, and that is the name Windows
; shows when uninstalling asks for administrator rights. Setup also writes the
; uninstaller's messages to unins000.msg beside it, because they cannot be added
; to a signed file. Every other build leaves the name undefined and embeds an
; unsigned uninstaller.
#ifdef UninstallerSignatureDir
SignedUninstaller=yes
SignedUninstallerDir={#UninstallerSignatureDir}
#endif

; Language, message and custom-message definitions live in their own file so the
; main script stays on install logic; each added language touches only that file.
; It is UTF-8 (it carries text in many languages); see its header.
#include "InstallerClean_Languages.iss"

[Files]
Source: "{#PublishDir}\window\InstallerClean.exe"; DestDir: "{app}"; Flags: ignoreversion touch
; The merged exe's .exe.config carries the supportedRuntime line that names .NET
; Framework 4.8. The setup's copy in Program Files ships it; the portable and
; command-line downloads are the exe alone. A drive-by download cannot write this
; folder.
Source: "{#PublishDir}\window\InstallerClean.exe.config"; DestDir: "{app}"; Flags: ignoreversion touch
; CLI is a .NET console exe published from src/InstallerClean.Cli;
; ships alongside the GUI so PowerShell and cmd block on the process
; subsystem naturally.
Source: "{#PublishDir}\cli\installerclean-cli.exe"; DestDir: "{app}"; Flags: ignoreversion touch
Source: "{#PublishDir}\cli\installerclean-cli.exe.config"; DestDir: "{app}"; Flags: ignoreversion touch
; pad.xml's Distribution_Permissions requires the Apache 2.0 licence text to
; travel alongside any redistributed binary, so Setup installs it too.
; DestName gives the installed copy a .txt extension so a double-click opens it
; in Notepad; a bare "LICENSE" with no extension makes Windows show the "how do
; you want to open this file?" picker instead.
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion touch
; Same argument, for what is redistributed rather than what is licensed: the GUI
; embeds the fonts and icons THIRD-PARTY-NOTICES names, each under its own
; licence, InstallerClean.Core carries the code it names from the .NET runtime,
; and this setup compiles in the wizard translations carried under
; installer\Languages. The DestName trick is the LICENSE one and is needed for
; the same reason.
Source: "..\THIRD-PARTY-NOTICES"; DestDir: "{app}"; DestName: "THIRD-PARTY-NOTICES.txt"; Flags: ignoreversion touch

[UninstallDelete]
; A file [Code] renamed aside and left: an earlier one still running when the
; install completed or a failed install could not move back, or a newer one
; still running after a failed install.
Type: files; Name: "{app}\*{#HeldSuffix}"
Type: files; Name: "{app}\*{#HeldSuffix}-*"
Type: files; Name: "{app}\*{#DoneSuffix}"
Type: files; Name: "{app}\*{#DoneSuffix}-*"
; The command line the uninstall renamed to run its put-back from, and the config
; copied beside it (UninstallName); any still running is queued for deletion at the
; next restart instead.
Type: files; Name: "{app}\installerclean-cli.uninstall*.exe"
Type: files; Name: "{app}\installerclean-cli.uninstall*.exe.config"

[Icons]
Name: "{group}\InstallerClean"; Filename: "{app}\InstallerClean.exe"; IconFilename: "{app}\InstallerClean.exe"
Name: "{group}\{cm:UninstallApp}"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\InstallerClean.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent shellexec
; The app's Update now starts this setup with /SILENT and /UPDATEFROMAPP and then
; closes, and the app opens again once the files are in place. skipifsilent
; skips the entry above on every silent install, winget's and Chocolatey's
; included, so this one does the opening, and only where UpdatingFromApp finds the
; app's own switch on the command line.
Filename: "{app}\InstallerClean.exe"; Flags: nowait shellexec; Check: UpdatingFromApp

[Code]
// Whether Setup's command line carries Switch. Setup takes no meaning from a switch
// it does not know and hands it to this code through ParamStr.
function HasSwitch(const Switch: String): Boolean;
var
  I: Integer;
begin
  Result := False;
  for I := 1 to ParamCount do
    if CompareText(ParamStr(I), Switch) = 0 then
    begin
      Result := True;
      Exit;
    end;
end;

// Whether the setup was started by the app's Update now, which passes
// /UPDATEFROMAPP. Every version of the app passes it to every later
// setup, so it keeps this meaning.
function UpdatingFromApp: Boolean;
begin
  Result := HasSwitch('/UPDATEFROMAPP');
end;

// Whether the setup was started by an update of the command line, which passes
// /UPDATEFROMCLI. The command line passes it to the setup of the version it updates
// to, so it keeps this meaning. It opens nothing: nobody may be watching, and the
// [Run] entry that opens the app checks UpdatingFromApp alone.
function UpdatingFromCommandLine: Boolean;
begin
  Result := HasSwitch('/UPDATEFROMCLI');
end;

// Whether this PC has .NET Framework 4.8: no where the Release value it writes is
// missing or a number below {#NetFramework48Release}, yes where it is at least that, and
// yes where a value is there but is not a REG_DWORD, which says nothing about the PC. RegQueryDWordValue answers False
// both where the value is missing and where it is not a REG_DWORD, and RegValueExists tells
// the two apart.
function HasNetFramework48: Boolean;
var
  Release: Cardinal;
begin
  if RegQueryDWordValue(HKLM, '{#NetFrameworkKey}', 'Release', Release) then
    Result := Release >= {#NetFramework48Release}
  else
    Result := RegValueExists(HKLM, '{#NetFrameworkKey}', 'Release');
end;

// Started by an update, Setup waits for every copy of the app to close before it
// checks AppMutex, for up to 30 seconds: the copy that starts Setup, or the one it
// stands for, may still be closing, and its handle to the mutex stays open until it
// closes it as it exits. Setup calls InitializeSetup before its own AppMutex check,
// which then asks for InstallerClean to be closed where the mutex is still open, and
// fails the setup with nothing written where /SUPPRESSMSGBOXES answers that box.
//
// Before that, on a PC without .NET Framework 4.8, Setup says what to install and
// stops with nothing written: the copies it installs run on 4.8, which their configs
// name. With /SUPPRESSMSGBOXES no box is shown, and with /LOG the log says why it stopped.
function InitializeSetup: Boolean;
var
  Waited: Integer;
begin
  Result := HasNetFramework48;
  if not Result then
  begin
    Log('.NET Framework 4.8 is not installed: the Release value under HKLM\{#NetFrameworkKey} is missing or below {#NetFramework48Release}.');
    SuppressibleMsgBox(CustomMessage('NeedsNetFramework48'), mbCriticalError, MB_OK, IDOK);
    Exit;
  end;
  if not (UpdatingFromApp or UpdatingFromCommandLine) then Exit;
  Waited := 0;
  while CheckForMutexes('{#AppMutexName}') and (Waited < 30000) do
  begin
    Sleep(250);
    Waited := Waited + 250;
  end;
  if Waited > 0 then
    Log(Format('Waited %d ms for InstallerClean to close.', [Waited]));
end;

// Before any file is written, HoldAllAside renames each file [Files] writes to {app}
// aside, and Setup writes every one as new. Inno Setup replaces a file in place by
// deleting it and moving its own copy in, and Windows refuses to delete a running
// program, such as a command-line scan, which holds no mutex; it allows renaming one.
// A failed setup undoes only what it added, so a file it had replaced in place would
// stay the newer version beside the older ones; a file renamed aside is moved back
// instead. Where one file cannot be renamed, the others are moved back and Setup stops
// before writing anything. Where the install fails, Setup deletes what it wrote and
// DeinitializeSetup moves each file back; where it completes, each file held aside is
// deleted, or moved back where Setup wrote nothing in its place, and one still running
// is renamed to a done name, which the copy at the path deletes at its next start, as
// do the next completed install and the uninstaller. scripts/check-setup-held-copies.mjs
// fails where AppFile leaves out a file [Files] writes to {app}.
var
  HeldFrom: array of String;
  HeldAt: array of String;
  HeldSkipped: array of Boolean;
  HeldFailed: String;
  CancelClicked: Boolean;
  Installed: Boolean;

// The Ith file [Files] writes to {app}, by its name there, counting from 0, and ''
// past the last. AppFileCount counts them.
function AppFile(I: Integer): String;
begin
  case I of
    0: Result := 'InstallerClean.exe';
    1: Result := 'installerclean-cli.exe';
    2: Result := 'LICENSE.txt';
    3: Result := 'THIRD-PARTY-NOTICES.txt';
    4: Result := 'InstallerClean.exe.config';
    5: Result := 'installerclean-cli.exe.config';
  else
    Result := '';
  end;
end;

function AppFileCount: Integer;
begin
  Result := 0;
  while AppFile(Result) <> '' do Result := Result + 1;
end;

// MoveFileW and DeleteFileW from kernel32.dll, so DLLGetLastError answers the error
// each one set.
function MoveFileW(ExistingName, NewName: String): Boolean;
  external 'MoveFileW@kernel32.dll stdcall';
function DeleteFileW(Name: String): Boolean;
  external 'DeleteFileW@kernel32.dll stdcall';

const
  ERROR_ACCESS_DENIED = 5;
  ERROR_SHARING_VIOLATION = 32;
  ERROR_ALREADY_EXISTS = 183;

// The Nth name with Suffix a file at Path can be renamed to.
function AsideName(const Path, Suffix: String; N: Integer): String;
begin
  if N = 0 then
    Result := Path + Suffix
  else
    Result := Path + Suffix + '-' + IntToStr(N);
end;

// The first name with Suffix for Path with nothing at it, or '' where all are taken. A
// held name already in use can be the only copy of an earlier file, left by a setup
// that could not move it back, so a name is never reused.
function FreeAsideName(const Path, Suffix: String): String;
var
  N: Integer;
begin
  Result := '';
  for N := 0 to 99 do
    if not FileOrDirExists(AsideName(Path, Suffix, N)) then
    begin
      Result := AsideName(Path, Suffix, N);
      Exit;
    end;
end;

// Renames Path to a free name made of Base and Suffix and answers it, or '' with the
// reason in the setup log. A rename refused while another program has the file open
// without sharing its delete, as an antivirus can, is tried again for up to 5 seconds;
// a name taken meanwhile is passed over for the next free one.
function RenameAside(const Path, Base, Suffix: String): String;
var
  Held: String;
  Tried, Error: Integer;
begin
  Result := '';
  Tried := 0;
  while True do
  begin
    Held := FreeAsideName(Base, Suffix);
    if Held = '' then
    begin
      Log(Format('No free name ending %s for %s.', [Suffix, Path]));
      Exit;
    end;
    if MoveFileW(Path, Held) then
    begin
      Result := Held;
      Exit;
    end;
    Error := DLLGetLastError;
    if ((Error <> ERROR_SHARING_VIOLATION) and (Error <> ERROR_ACCESS_DENIED) and (Error <> ERROR_ALREADY_EXISTS))
      or (Tried >= 20) then
    begin
      Log(Format('Could not rename %s to %s: %s', [Path, Held, SysErrorMessage(Error)]));
      Exit;
    end;
    if Error <> ERROR_ALREADY_EXISTS then Sleep(250);
    Tried := Tried + 1;
  end;
end;

// Renames the file Name in {app} aside, where there is one. Answers False where it is
// there and could not be renamed.
function HoldAside(const Name: String): Boolean;
var
  Path, Held: String;
  I: Integer;
begin
  Result := True;
  Path := ExpandConstant('{app}\') + Name;
  if not FileExists(Path) then Exit;
  Held := RenameAside(Path, Path, '{#HeldSuffix}');
  if Held = '' then
  begin
    HeldFailed := Path;
    Result := False;
    Exit;
  end;
  Log(Format('Held %s aside as %s.', [Path, Held]));
  I := GetArrayLength(HeldFrom);
  SetArrayLength(HeldFrom, I + 1);
  SetArrayLength(HeldAt, I + 1);
  SetArrayLength(HeldSkipped, I + 1);
  HeldFrom[I] := Path;
  HeldAt[I] := Held;
  HeldSkipped[I] := False;
end;

// Holds aside every file [Files] writes to {app}, stopping at the first that cannot be.
// Each name stays empty from its rename until Setup writes the file: a command-line run
// started then finds no exe there, and the earlier file waits under its held name,
// which stays until a later setup writes the file and deletes it, or the uninstaller
// does, where this one is cut off.
function HoldAllAside: Boolean;
var
  I: Integer;
begin
  Result := True;
  for I := 0 to AppFileCount - 1 do
  begin
    Result := HoldAside(AppFile(I));
    if not Result then Exit;
  end;
end;

// Moves each file held aside back to its name. Whatever Setup left at the name is
// deleted or, where it is running, renamed aside itself, since the name is free only
// once it moves. Every failure is written to the setup log with the error Windows gave.
procedure PutHeldBack;
var
  I, Error: Integer;
  Left: String;
begin
  for I := GetArrayLength(HeldAt) - 1 downto 0 do
  begin
    if FileExists(HeldFrom[I]) and not DeleteFileW(HeldFrom[I]) then
    begin
      Error := DLLGetLastError;
      Left := RenameAside(HeldFrom[I], HeldFrom[I], '{#DoneSuffix}');
      if Left = '' then
      begin
        Log(Format('Could not delete %s: %s. The earlier file is left as %s.', [
          HeldFrom[I], SysErrorMessage(Error), HeldAt[I]]));
        Continue;
      end;
      Log(Format('Could not delete %s: %s. It was renamed to %s.', [HeldFrom[I], SysErrorMessage(Error), Left]));
    end;
    if MoveFileW(HeldAt[I], HeldFrom[I]) then
      Log(Format('Put %s back as %s.', [HeldAt[I], HeldFrom[I]]))
    else
      Log(Format('Could not rename %s back to %s: %s. The earlier file is left as %s.', [
        HeldAt[I], HeldFrom[I], SysErrorMessage(DLLGetLastError), HeldAt[I]]));
  end;
  SetArrayLength(HeldFrom, 0);
  SetArrayLength(HeldAt, 0);
  SetArrayLength(HeldSkipped, 0);
end;

// Deletes every file under a held or a done name for the file Name in {app}, other than
// those this setup renamed aside and could not delete, where this install wrote a file
// at that name. Where it wrote none there, a held file may be the only copy, so all stay.
procedure DeleteLeftAside(const Name: String);
var
  Path, Aside: String;
  I, N, S: Integer;
  Ours: Boolean;
begin
  Path := ExpandConstant('{app}\') + Name;
  if not FileExists(Path) then Exit;
  for I := 0 to GetArrayLength(HeldFrom) - 1 do
    if HeldSkipped[I] and (CompareText(HeldFrom[I], Path) = 0) then Exit;
  for S := 0 to 1 do
    for N := 0 to 99 do
    begin
      if S = 0 then
        Aside := AsideName(Path, '{#HeldSuffix}', N)
      else
        Aside := AsideName(Path, '{#DoneSuffix}', N);
      if not FileExists(Aside) then Continue;
      Ours := False;
      for I := 0 to GetArrayLength(HeldAt) - 1 do
        if CompareText(HeldAt[I], Aside) = 0 then Ours := True;
      if not Ours and DeleteFileW(Aside) then Log(Format('Deleted %s, left by an earlier setup.', [Aside]));
    end;
end;

// Setup's progress window has a Cancel button on the silent routes too. The question
// whether to stop is asked here rather than by Setup, so that only a setup the person
// stopped by answering yes is kept from being reported to the window as a failed
// update. Setup calls this without asking only for a cancel after it has failed to
// prepare the install, which is reported as the failed update it is.
procedure CancelButtonClick(CurPageID: Integer; var Cancel, Confirm: Boolean);
begin
  if Confirm then
  begin
    Cancel := ExitSetupMsgBox;
    Confirm := False;
    if Cancel then CancelClicked := True;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  I: Integer;
  Done: String;
begin
  if CurStep = ssInstall then
  begin
    if not HoldAllAside then
    begin
      // Nothing has been written yet, so putting back what moved leaves {app} as it was.
      PutHeldBack;
      // The message Setup shows where it cannot replace a file, in the wizard's language.
      SuppressibleMsgBox(SetupMessage(msgErrorReplacingExistingFile) + #13#10 + HeldFailed, mbError, MB_OK, IDOK);
      Abort;
    end;
  end
  else if CurStep = ssPostInstall then
  begin
    Installed := True;
    for I := 0 to GetArrayLength(HeldAt) - 1 do
      // A file whose write was skipped, by Ignore in Setup's error box, has nothing
      // newer at its name, so the earlier one goes back there.
      if not FileExists(HeldFrom[I]) then
      begin
        HeldSkipped[I] := True;
        if MoveFileW(HeldAt[I], HeldFrom[I]) then
          Log(Format('Put %s back as %s: nothing was written in its place.', [HeldAt[I], HeldFrom[I]]))
        else
          Log(Format('Could not rename %s back to %s: %s.', [HeldAt[I], HeldFrom[I], SysErrorMessage(DLLGetLastError)]));
      end
      else if not DeleteFileW(HeldAt[I]) then
      begin
        Log(Format('Could not delete %s: %s.', [HeldAt[I], SysErrorMessage(DLLGetLastError)]));
        Done := RenameAside(HeldAt[I], HeldFrom[I], '{#DoneSuffix}');
        if Done <> '' then
        begin
          Log(Format('Renamed %s to %s, for the next start.', [HeldAt[I], Done]));
          HeldAt[I] := Done;
        end;
      end;
    // Where this install wrote a file at a name, every file an earlier setup left under
    // that name's held or done names is from before it and not needed. One still
    // running stays, and DeleteLeftAside keeps all of them where it wrote none.
    for I := 0 to AppFileCount - 1 do
      DeleteLeftAside(AppFile(I));
  end;
end;

// Called however Setup ends, after a failed install has been rolled back.
procedure DeinitializeSetup;
var
  ErrorCode: Integer;
  App, Args: String;
begin
  if Installed then Exit;
  PutHeldBack;
  // Update now closes the window before this setup starts, and the [Run] entry that
  // opens it again runs only after a completed install, so where the install did not
  // complete the window is opened here, as whatever is now at its path, with the
  // switch that has it say the update failed (HandOverContract.UpdateFailedSwitch),
  // unless the person cancelled the setup. A version that does not read the switch
  // opens as it always does.
  if UpdatingFromApp then
  begin
    // {app} is set only once Setup has read the earlier install's folder, so a setup
    // that stopped before then, at its AppMutex check, opens nothing and says so.
    try
      App := ExpandConstant('{app}\InstallerClean.exe');
    except
      App := '';
    end;
    if CancelClicked then Args := '' else Args := '/updatefailed';
    if App = '' then
      Log('The install folder was not known yet, so the app was not opened.')
    else if not FileExists(App) then
      Log(Format('%s is not there, so the app was not opened.', [App]))
    else if not ShellExec('', App, Args, '', SW_SHOWNORMAL, ewNoWait, ErrorCode) then
      Log(Format('Could not open %s: %s', [App, SysErrorMessage(ErrorCode)]));
  end;
end;

// Whether Name is the app's own empty file a batch makes: InstallerClean-, 32 hex
// digits, .tmp, in any case, as InHandFolders.IsProbeName reads it.
function IsProbeName(const Name: String): Boolean;
var
  I: Integer;
  C: Char;
begin
  Result := (Length(Name) = 51) and WildcardMatch(Lowercase(Name), 'installerclean-*.tmp');
  if not Result then Exit;
  for I := 16 to 47 do
  begin
    C := Lowercase(Name[I])[1];
    if not (((C >= '0') and (C <= '9')) or ((C >= 'a') and (C <= 'f'))) then
    begin
      Result := False;
      Exit;
    end;
  end;
end;

// Adds to Names the name of each file in Folder, a folder of InstallerClean's temporary
// folder, but the app's own empty file a batch makes, named InstallerClean-<32 hex>.tmp: each
// name once, whatever its case, since one name can be left in two batches' folders and only
// one file can have it in the Installer folder. The files in a folder of the name
// SecondNames inside it are added too where WithSecondNames is set, Folder then being a
// batch's folder. False where a folder will not list.
function AddFilesLeftIn(const Folder: String; WithSecondNames: Boolean; Names: TStringList): Boolean;
var
  Files: TFindRec;
begin
  Result := FindFirst(Folder + '\*', Files);
  if not Result then Exit;
  try
    repeat
      if Files.Attributes and FILE_ATTRIBUTE_DIRECTORY <> 0 then
      begin
        if WithSecondNames and (CompareText(Files.Name, '{#SecondNamesFolder}') = 0)
          and not AddFilesLeftIn(Folder + '\' + Files.Name, False, Names) then
        begin
          Result := False;
          Exit;
        end;
      end
      else if not ((Files.SizeLow = 0) and (Files.SizeHigh = 0) and IsProbeName(Files.Name))
        and (Names.IndexOf(Files.Name) < 0) then
        Names.Add(Files.Name);
    until not FindNext(Files);
  finally
    FindClose(Files);
  end;
end;

// The installer files a cut-short Move or Delete left in InstallerClean's temporary folder
// inside the Installer folder, one folder for each batch: the names of the files in each
// batch's folder and in its folder of second names (AddFilesLeftIn), added to Names, and
// how many there are. -1 where the folder is there and will not list, or a folder inside it
// will not, so that no count is ever given short.
function FilesLeftInTheTemporaryFolder(Names: TStringList): Integer;
var
  Root: String;
  Batches: TFindRec;
begin
  Result := 0;
  Root := ExpandConstant('{win}\Installer\InstallerClean-temp');
  if not DirExists(Root) then Exit;
  if not FindFirst(Root + '\*', Batches) then
  begin
    Result := -1;
    Exit;
  end;
  try
    repeat
      if (Batches.Attributes and FILE_ATTRIBUTE_DIRECTORY <> 0)
        and (Batches.Name <> '.') and (Batches.Name <> '..')
        and not AddFilesLeftIn(Root + '\' + Batches.Name, True, Names) then
      begin
        Result := -1;
        Exit;
      end;
    until not FindNext(Batches);
  finally
    FindClose(Batches);
  end;
  Result := Names.Count;
end;

// Names as a list a sentence can carry, in the uninstall's language: each name joined to
// those before it through UninstallListSeparator, and the last through
// UninstallListLastSeparator, each of which places its two parts itself (%1 and %2), so
// "a, b and c" in English.
function JoinedNames(Names: TStringList): String;
var
  I: Integer;
begin
  Result := '';
  for I := 0 to Names.Count - 1 do
    if I = 0 then
      Result := Names.Strings[I]
    else if I = Names.Count - 1 then
      Result := FmtMessage(CustomMessage('UninstallListLastSeparator'), [Result, Names.Strings[I]])
    else
      Result := FmtMessage(CustomMessage('UninstallListSeparator'), [Result, Names.Strings[I]]);
end;

// Path, a full path on a drive letter, spelt as each folder and file in it is named on
// disk: Windows gives its own folder as the registry spells it, which can differ in case
// from the folder itself. A part that will not read keeps the spelling given.
function OnDiskSpelling(const Path: String): String;
var
  Rest, Part: String;
  At: Integer;
  Found: TFindRec;
begin
  Result := Uppercase(Copy(Path, 1, 2));
  Rest := Copy(Path, 4, Length(Path));
  while Rest <> '' do
  begin
    At := Pos('\', Rest);
    if At = 0 then
    begin
      Part := Rest;
      Rest := '';
    end
    else
    begin
      Part := Copy(Rest, 1, At - 1);
      Rest := Copy(Rest, At + 1, Length(Rest));
    end;
    if FindFirst(Result + '\' + Part, Found) then
    begin
      Part := Found.Name;
      FindClose(Found);
    end;
    Result := Result + '\' + Part;
  end;
end;

// The calls the uninstaller makes for the single-instance mutex it holds while it removes
// the app. A pointer is a UINT_PTR, which Inno Setup sizes for its own process.
type
  TSecurityAttributes = record
    Length: Cardinal;
    SecurityDescriptor: UINT_PTR;
    InheritHandle: Cardinal;
  end;

function ConvertStringSecurityDescriptorToSecurityDescriptorW(Text: String; Revision: Cardinal;
  var Descriptor: UINT_PTR; Size: UINT_PTR): Boolean;
  external 'ConvertStringSecurityDescriptorToSecurityDescriptorW@advapi32.dll stdcall';
function CreateMutexExW(var Attributes: TSecurityAttributes; Name: String; Flags, Access: Cardinal): THandle;
  external 'CreateMutexExW@kernel32.dll stdcall';
function WaitForSingleObject(Handle: THandle; Milliseconds: Cardinal): Cardinal;
  external 'WaitForSingleObject@kernel32.dll stdcall';
function ReleaseMutex(Handle: THandle): Boolean;
  external 'ReleaseMutex@kernel32.dll stdcall';
function CloseHandle(Handle: THandle): Boolean;
  external 'CloseHandle@kernel32.dll stdcall';
function LocalFree(Memory: UINT_PTR): UINT_PTR;
  external 'LocalFree@kernel32.dll stdcall';

const
  WAIT_OBJECT_0 = 0;
  WAIT_ABANDONED = $80;
  WAIT_TIMEOUT = $102;
  // SYNCHRONIZE and MUTEX_MODIFY_STATE: what waiting on the mutex and letting it go need.
  MUTEX_WAIT_AND_RELEASE = $00100001;
  // Every administrator and SYSTEM given full control, as the app makes the same mutex
  // (SharedMutex, from InstanceLock); the two change together.
  APP_MUTEX_PERMISSIONS = 'D:(A;;GA;;;BA)(A;;GA;;;SY)';

var
  // The single-instance mutex while the uninstaller owns it, and 0 otherwise.
  AppMutexHeld: THandle;

// The uninstaller owns the single-instance mutex from just before the command line's
// put-back until every file is removed, so that no window, Move or Delete starts meanwhile
// and takes a file after the put-back has read InstallerClean's temporary folder in the
// Installer folder, where the count of files left and their tasks would not speak for
// it. Inno Setup has just found no copy of the app
// holding the mutex open (usAppMutexCheck), so anything holding it now started since, and
// it is waited for, up to 60 seconds. The mutex is made with every administrator and SYSTEM
// given full control, whichever account the uninstaller runs as, and opened asking only to
// wait on it and let it go. Answers whether the uninstaller holds it: a task kept for a file
// left is counted on only where it does.
function TakeAppMutex: Boolean;
var
  Attributes: TSecurityAttributes;
  Descriptor: UINT_PTR;
  Handle: THandle;
  Waited: Cardinal;
begin
  Result := False;
  Descriptor := 0;
  if not ConvertStringSecurityDescriptorToSecurityDescriptorW(APP_MUTEX_PERMISSIONS, 1, Descriptor, 0) then
  begin
    Log(Format('The single-instance mutex''s permissions were not made: %s', [SysErrorMessage(DLLGetLastError)]));
    Exit;
  end;
  Attributes.Length := SizeOf(Attributes);
  Attributes.SecurityDescriptor := Descriptor;
  Attributes.InheritHandle := 0;
  Handle := CreateMutexExW(Attributes, '{#AppMutexName}', 0, MUTEX_WAIT_AND_RELEASE);
  if Handle = 0 then
    Log(Format('The single-instance mutex was not made or opened: %s', [SysErrorMessage(DLLGetLastError)]));
  LocalFree(Descriptor);
  if Handle = 0 then Exit;
  Waited := WaitForSingleObject(Handle, 60000);
  if (Waited = WAIT_OBJECT_0) or (Waited = WAIT_ABANDONED) then
  begin
    AppMutexHeld := Handle;
    Log('The uninstaller holds the single-instance mutex.');
    Result := True;
    Exit;
  end;
  if Waited = WAIT_TIMEOUT then
    Log('The single-instance mutex was still held by another InstallerClean process after 60 seconds, so the uninstaller does not hold it.')
  else
    Log(Format('The wait for the single-instance mutex failed: %s', [SysErrorMessage(DLLGetLastError)]));
  CloseHandle(Handle);
end;

// Lets the single-instance mutex go, where the uninstaller owns it, so that a copy started
// as the uninstall ends finds it free rather than left by an owner that ended.
procedure ReleaseAppMutex;
begin
  if AppMutexHeld = 0 then Exit;
  ReleaseMutex(AppMutexHeld);
  CloseHandle(AppMutexHeld);
  AppMutexHeld := 0;
end;

var
  // The name the uninstall renamed the command line to, and '' where it did not rename it.
  UninstallCommandLine: String;
  // Whether the uninstall reached the step after every file is removed.
  RemovedAll: Boolean;

// MoveFileExW from kernel32.dll, for a deletion queued for the next restart, which a
// NewName of 0 asks for.
function MoveFileExW(ExistingName: String; NewName: UINT_PTR; Flags: Cardinal): Boolean;
  external 'MoveFileExW@kernel32.dll stdcall';

const
  MOVEFILE_DELAY_UNTIL_REBOOT = 4;

// The Nth name the uninstall renames the exe at Path to: Path with '.uninstall' before
// its '.exe', then '.uninstall-1' and so on. The name still ends '.exe', so a renamed
// command line still reads the '<name>.config' copied beside it.
function UninstallName(const Path: String; N: Integer): String;
begin
  Result := ChangeFileExt(Path, '') + '.uninstall';
  if N > 0 then Result := Result + '-' + IntToStr(N);
  Result := Result + ExtractFileExt(Path);
end;

// The first uninstall name for Path with nothing at it, or '' where all are taken. A name
// in use is never reused: it can be a copy left by an earlier uninstall that is still
// running.
function FreeUninstallName(const Path: String): String;
var
  N: Integer;
begin
  Result := '';
  for N := 0 to 99 do
    if not FileOrDirExists(UninstallName(Path, N)) then
    begin
      Result := UninstallName(Path, N);
      Exit;
    end;
end;

// Renames the exe at Path, a running one included, to a free uninstall name and answers
// it, or '' with the reason in the uninstall log. A rename refused while another program
// has the file open without sharing its delete, as an antivirus can, is tried again for up
// to 5 seconds; a name taken meanwhile is passed over for the next free one.
function RenameForUninstall(const Path: String): String;
var
  Renamed: String;
  Tried, Error: Integer;
begin
  Result := '';
  Tried := 0;
  while True do
  begin
    Renamed := FreeUninstallName(Path);
    if Renamed = '' then
    begin
      Log(Format('No free name to rename %s to.', [Path]));
      Exit;
    end;
    if MoveFileW(Path, Renamed) then
    begin
      Log(Format('Renamed %s to %s.', [Path, Renamed]));
      Result := Renamed;
      Exit;
    end;
    Error := DLLGetLastError;
    if ((Error <> ERROR_SHARING_VIOLATION) and (Error <> ERROR_ACCESS_DENIED) and (Error <> ERROR_ALREADY_EXISTS))
      or (Tried >= 20) then
    begin
      Log(Format('Could not rename %s to %s: %s', [Path, Renamed, SysErrorMessage(Error)]));
      Exit;
    end;
    if Error <> ERROR_ALREADY_EXISTS then Sleep(250);
    Tried := Tried + 1;
  end;
end;

// Queues Path for deletion at the next restart. Windows deletes a folder queued this way
// only if it is empty by then. Nothing restarts the PC and nobody is asked to.
procedure QueueDeletion(const Path: String);
begin
  if MoveFileExW(Path, 0, MOVEFILE_DELAY_UNTIL_REBOOT) then
    Log(Format('%s is deleted at the next restart.', [Path]))
  else
    Log(Format('%s could not be queued for deletion at the next restart: %s', [Path, SysErrorMessage(DLLGetLastError)]));
end;

// Before any file is removed, the command line puts back into the Installer folder
// what a cut-short Move or Delete left in InstallerClean's temporary folder there. It
// deletes every put-back task an older copy of InstallerClean registered, whether or not its
// put-back ran, and the tasks' folder in Task Scheduler where none is left, but only where
// the uninstaller holds the single-instance mutex, which it says by passing /lock-held. It
// makes no task. Its exit code 75 says its put-back did not run, another put-back holding
// the turn. The uninstall goes on whatever it finds. Where a file is still in that
// folder afterwards the person is told, and the uninstall log (UninstallLogging) says so
// either way and holds what the command line printed. The switch, and the command line's
// name in [Files], stay as AppCopy.CommandLineFileName and the command line's
// switches name them: check-setup-held-copies holds this call, and the uninstall name it
// renames the command line to, to them.
//
// The command line is first renamed to an uninstall name (UninstallName), and the
// put-back runs from the renamed copy, with the command line's config copied beside it.
// From then on nothing can start {app}\installerclean-cli.exe, so a Move or Delete
// scheduled to run it starts no batch during the uninstall. A renamed copy still running
// when the uninstall ends is queued for deletion at the next restart under the renamed
// name (QueueLeftoversForRestart), and a command line a reinstall writes before then is
// left alone. Where the uninstall stops before it has removed every file, the command
// line gets its own name back (DeinitializeUninstall). Where the rename fails, the
// put-back runs the command line under its own name and, where the config is not copied,
// the renamed copy still runs: the config names only the runtime this setup already
// requires.
//
// While the command line runs, which can include a wait of up to a minute for another
// put-back's turn, the uninstall window's status line says it is putting back any files
// InstallerClean set aside, where InstallerClean's temporary folder is there. The line it
// replaced comes back once the command line ends.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  CommandLine, Exe, Folder, Installer, Key, Message, Status, LockHeldArgument: String;
  Names: TStringList;
  ResultCode, Left: Integer;
  Ran, Held, Said: Boolean;
begin
  if CurUninstallStep <> usUninstall then Exit;

  Held := TakeAppMutex;

  Installer := OnDiskSpelling(ExpandConstant('{win}\Installer'));
  Folder := Installer + '\InstallerClean-temp';
  CommandLine := ExpandConstant('{app}\installerclean-cli.exe');
  Ran := False;
  Said := False;
  if not FileExists(CommandLine) then
    Log(Format('%s is not there, so nothing was put back.', [CommandLine]))
  else
  begin
    Exe := CommandLine;
    UninstallCommandLine := RenameForUninstall(CommandLine);
    if UninstallCommandLine = '' then
      Log(Format('The put-back runs %s under its own name.', [CommandLine]))
    else
    begin
      Exe := UninstallCommandLine;
      if not CopyFile(CommandLine + '.config', UninstallCommandLine + '.config', False) then
        Log(Format('%s.config was not copied to %s.config.', [CommandLine, UninstallCommandLine]));
    end;
    if (UninstallProgressForm <> nil) and DirExists(Folder) then
    begin
      Status := UninstallProgressForm.StatusLabel.Caption;
      UninstallProgressForm.StatusLabel.Caption := CustomMessage('UninstallPuttingBack');
      Said := True;
    end;
    LockHeldArgument := '';
    if Held then LockHeldArgument := ' /lock-held'
    else Log('The tasks'' folder in Task Scheduler is left where it is: the uninstaller does not hold the single-instance mutex.');
    if ExecAndLogOutput(Exe, '/uninstall-putback' + LockHeldArgument, '', SW_HIDE, ewWaitUntilTerminated, ResultCode, nil) then
    begin
      Ran := True;
      Log(Format('%s /uninstall-putback ended with exit code %d.', [Exe, ResultCode]));
      if ResultCode = 75 then
        Log('Its put-back did not run: another InstallerClean put-back had its turn.');
    end
    else
      Log(Format('%s /uninstall-putback did not start: %s', [Exe, SysErrorMessage(ResultCode)]));
    if Said then UninstallProgressForm.StatusLabel.Caption := Status;
  end;

  Names := TStringList.Create;
  try
    Left := FilesLeftInTheTemporaryFolder(Names);
    if Left = 0 then
    begin
      if Ran and (ResultCode <> 0) then
        Log(Format('%s lists no file, and the command line ended with exit code %d.', [Folder, ResultCode]));
      Exit;
    end;

    if Left < 0 then
      Log(Format('%s would not list, so the files still there are not counted.', [Folder]))
    else
      Log(Format('Files still in %s: %d.', [Folder, Left]));

    // The command line reads the folder itself once its put-back is over, and leaves out of
    // what it finds there the second name of a file that is in its place in the Installer
    // folder, which a power cut can leave beside it. Exit code 0 says it found nothing out of
    // its place, so a name still counted here is such a second name, and no box is shown.
    if Ran and (ResultCode = 0) and (Left > 0) then
    begin
      Log('The command line found no file out of its place, so each name still there is a second name of a file in its place.');
      Exit;
    end;
    if UninstallSilent then Exit;

    // The box names the files left and the temporary folder they are inside, and, where
    // a folder would not list, the folder alone.
    if Left < 0 then
      Key := 'UninstallFilesUncountedNoTask'
    else if Left = 1 then
      Key := 'UninstallFileLeftNoTask'
    else
      Key := 'UninstallFilesLeftNoTask';
    Message := FmtMessage(CustomMessage(Key), [IntToStr(Left), Folder, Installer, JoinedNames(Names)]);
    SuppressibleMsgBox(Message, mbInformation, MB_OK, IDOK);
  finally
    Names.Free;
  end;
end;

// Once every file Inno Setup could remove is removed, what a running program still holds
// in {app} is queued for deletion at the next restart: the renamed command line, where it
// is still there, and the command line where the uninstall did not rename it and the
// window, each renamed first to an uninstall name. Each is queued under
// its renamed name only, so that a reinstall before the restart, which writes the
// original names again, keeps its files. {app} is queued after them, and goes at the
// restart only if it is empty by then.
procedure QueueLeftoversForRestart;
var
  CommandLine, Window, Renamed: String;
  Queued: Boolean;
begin
  Queued := False;
  CommandLine := ExpandConstant('{app}\installerclean-cli.exe');
  if UninstallCommandLine <> '' then
  begin
    if FileExists(UninstallCommandLine) then
    begin
      QueueDeletion(UninstallCommandLine);
      Queued := True;
    end;
  end
  else if FileExists(CommandLine) then
  begin
    Renamed := RenameForUninstall(CommandLine);
    if Renamed <> '' then
    begin
      QueueDeletion(Renamed);
      Queued := True;
    end;
  end;
  Window := ExpandConstant('{app}\InstallerClean.exe');
  if FileExists(Window) then
  begin
    Renamed := RenameForUninstall(Window);
    if Renamed <> '' then
    begin
      QueueDeletion(Renamed);
      Queued := True;
    end;
  end;
  if Queued and DirExists(ExpandConstant('{app}')) then QueueDeletion(ExpandConstant('{app}'));
end;

// Every file is removed: what is left is queued for the restart, and then the
// single-instance mutex goes before the closing box, which can wait for a click while a
// new setup runs. The mutex is held while the window is renamed, so no copy of the app
// starts and writes a new window that the rename would take.
<event('CurUninstallStepChanged')>
procedure ReleaseAppMutexOnceRemoved(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usPostUninstall then Exit;
  RemovedAll := True;
  QueueLeftoversForRestart;
  ReleaseAppMutex;
end;

// The uninstaller ends, an uninstall stopped part way included: the single-instance mutex
// goes, where it still owns it. Where the uninstall renamed the command line and stopped
// before it removed every file, the command line gets its own name back, so the app left
// installed still has it, and the config copied beside the renamed copy goes. A rename
// refused while another program has the file open without sharing its delete, as an
// antivirus can, is tried again for up to 5 seconds.
procedure DeinitializeUninstall;
var
  CommandLine: String;
  Tried, Error: Integer;
begin
  CommandLine := ExpandConstant('{app}\installerclean-cli.exe');
  if (UninstallCommandLine <> '') and not RemovedAll and FileExists(UninstallCommandLine)
    and not FileOrDirExists(CommandLine) then
  begin
    Tried := 0;
    while not MoveFileW(UninstallCommandLine, CommandLine) do
    begin
      Error := DLLGetLastError;
      if ((Error <> ERROR_SHARING_VIOLATION) and (Error <> ERROR_ACCESS_DENIED)) or (Tried >= 20) then
      begin
        Log(Format('Could not rename %s back to %s: %s', [UninstallCommandLine, CommandLine, SysErrorMessage(Error)]));
        Break;
      end;
      Sleep(250);
      Tried := Tried + 1;
    end;
    if FileExists(CommandLine) then
    begin
      Log(Format('Renamed %s back to %s.', [UninstallCommandLine, CommandLine]));
      DeleteFile(UninstallCommandLine + '.config');
    end;
  end;
  ReleaseAppMutex;
end;
