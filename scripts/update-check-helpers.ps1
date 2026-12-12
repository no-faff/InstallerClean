# Checks shared by the self-update.yml steps that judge what an update left behind. A step
# dot-sources scripts/native-libraries.ps1 first, which defines Fail and Get-StagingPrefix.
# The step then sets its own $failures list and dot-sources this file.
#
# Same compares two version strings by major, minor and build, with a missing build read as 0.
# Test-CrashLogs reads both crash logs the app can keep and fails for each line about an
# assembly that could not be loaded or an update that failed.
# Test-DownloadFolders fails where a download folder is left under ProgramData; $when says
# at what point in the run it was looked for.

function Same($a, $b) {
  $a = $a -as [version]; $b = $b -as [version]
  $null -ne $a -and $null -ne $b -and
    $a.Major -eq $b.Major -and $a.Minor -eq $b.Minor -and [Math]::Max($a.Build, 0) -eq [Math]::Max($b.Build, 0)
}

function Test-CrashLogs {
  "The crash log:"
  foreach ($log in (Join-Path $env:LOCALAPPDATA 'InstallerClean\crash.log'), (Join-Path $env:LOCALAPPDATA 'NoFaff\InstallerClean\crash.log')) {
    if (-not (Test-Path $log)) { "  no $log"; continue }
    "  $log holds:"
    Get-Content $log | ForEach-Object { "    $_" }
    foreach ($pattern in 'Could not load file or assembly', 'UpdateFailedException') {
      foreach ($h in @(Select-String -Path $log -SimpleMatch $pattern)) { Fail "$log line $($h.LineNumber): $($h.Line.Trim())" }
    }
  }
}

function Test-DownloadFolders([string]$when) {
  "The download folders:"
  $staging = @(Get-ChildItem $env:ProgramData -Directory -Filter "$(Split-Path (Get-StagingPrefix) -Leaf)*" -ErrorAction SilentlyContinue)
  if ($staging) { Fail "Download folders are left under ${env:ProgramData} after ${when}: $($staging.Name -join ', ')" } else { "  no download folder under $env:ProgramData" }
}
