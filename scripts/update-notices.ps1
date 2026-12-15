# Brings THIRD-PARTY-NOTICES in step with the packages the lock files resolve, so that a
# dependency update that changes only a project file and its lock files (which is all
# Dependabot writes) does not leave scripts/check-notices.ps1 failing.
#
# What it rewrites, from the lock files of src/InstallerClean and src/InstallerClean.Cli
# (the two projects whose merged exes carry the file) and the package's own .nuspec in the
# NuGet cache:
#
#  - The Version column of the table of merged packages.
#  - The version a section's prose names for its packages.
#  - The source commit a section quotes, from the .nuspec's <repository commit="...">.
#
# What it does not guess. It exits 1, with a message naming the section, and leaves that
# section as it is, where a person has to update it:
#
#  - A lock file package that is neither a row of the table nor a build-time package listed
#    below: a new package needs a section of its own, with its licence.
#  - A table row whose package no lock file resolves any more.
#  - A section's packages that no longer share one version, or a lock file pair that
#    disagrees.
#  - A section with its own licence text (System.IO.Abstractions, Testably.Abstractions)
#    whose commit moves to one where the repository's LICENSE file is not the text the
#    section holds. The LICENSE is read from raw.githubusercontent.com at the new commit.
#  - A section that reproduces the package's notice files in full (the packages from
#    dotnet/dotnet that carry THIRD-PARTY-NOTICES.TXT, CommunityToolkit.Mvvm) whose
#    package's files at the new version are not in the section's text as they stand.
#  - A section whose text states a variant of the package's notice file (the packages
#    merged from dotnet/dotnet at the second commit, and System.ComponentModel.Annotations),
#    which no comparison can check: any change of version or commit there.
#  - A package whose .nuspec declares a copyright line other than the one the section
#    quotes.
#
# Run from the repository root, after the restore that fills the NuGet cache:
#   pwsh scripts/update-notices.ps1
# -Root names the repository root and -NuGetCache the package cache (NUGET_PACKAGES, or
# ~/.nuget/packages). It writes THIRD-PARTY-NOTICES only where something changed.
param(
  [string]$Root = '.',
  [string]$NuGetCache = $(if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path ([Environment]::GetFolderPath('UserProfile')) '.nuget/packages' })
)

$ErrorActionPreference = 'Stop'
$noticesPath = Join-Path $Root 'THIRD-PARTY-NOTICES'
$problems = [System.Collections.Generic.List[string]]::new()
function Problem([string]$message) { $problems.Add($message); Write-Host "::error::$message" }
function Squash([string]$s) { ([regex]::Replace($s, '\s+', ' ')).Trim() }

# Packages the locks resolve that are not merged into either exe, so have no row.
$buildOnly = @(
  'ILRepack', 'Microsoft.CodeAnalysis.BannedApiAnalyzers', 'Microsoft.NETFramework.ReferenceAssemblies',
  'Microsoft.NETFramework.ReferenceAssemblies.net48', 'System.ValueTuple')

# The packages' versions as the two merged projects' lock files resolve them.
$versions = @{}
foreach ($project in 'src/InstallerClean', 'src/InstallerClean.Cli') {
  $lock = Get-Content -Raw -LiteralPath (Join-Path $Root "$project/packages.lock.json") | ConvertFrom-Json
  foreach ($package in $lock.dependencies.'.NETFramework,Version=v4.8'.PSObject.Properties) {
    if (-not $package.Value.resolved) { continue }
    $seen = $versions[$package.Name]
    if ($seen -and $seen -ne $package.Value.resolved) { Problem "$project resolves $($package.Name) to $($package.Value.resolved), and the other merged project to $seen; the table has one version." }
    else { $versions[$package.Name] = $package.Value.resolved }
  }
}

$text = [System.IO.File]::ReadAllText($noticesPath, [System.Text.UTF8Encoding]::new($false, $true))
$original = $text

# The table of merged packages.
$lines = $text -split "`n"
$head = [Array]::FindIndex($lines, [Predicate[string]] { param($l) $l -match '^\s+Package\s+Version\s+In\s*$' })
if ($head -lt 0) { throw 'THIRD-PARTY-NOTICES has no table of merged packages headed "Package  Version  In".' }
$versionColumn = $lines[$head].IndexOf('Version')
$tableNames = @()
for ($i = $head + 1; $i -lt $lines.Length -and $lines[$i].Trim() -ne ''; $i++) {
  if ($lines[$i] -notmatch '^\s{2}(\S+)\s+(\S+)\s+(both|window)\s*$') { Problem "The table of merged packages has a line that is not a package, a version and both or window: '$($lines[$i])'"; continue }
  $name = $Matches[1]; $old = $Matches[2]; $in = $Matches[3]
  $tableNames += $name
  if (-not $versions.ContainsKey($name)) { Problem "The table lists $name, which no lock file resolves any more; a person has to remove its row and its section."; continue }
  if ($versions[$name] -ne $old) {
    $lines[$i] = ('  ' + $name).PadRight($versionColumn) + $versions[$name].PadRight($lines[$head].IndexOf('In') - $versionColumn) + $in
  }
}
$text = $lines -join "`n"
foreach ($name in $versions.Keys) {
  if ($tableNames -notcontains $name -and $buildOnly -notcontains $name) {
    Problem "The lock files resolve $name $($versions[$name]), which the table does not list; a person has to add its row and a section with its licence, or list it as build-only in this script."
  }
}

function Nuspec([string]$id, [string]$version) {
  $path = Join-Path $NuGetCache "$($id.ToLowerInvariant())/$version/$($id.ToLowerInvariant()).nuspec"
  if (-not (Test-Path -LiteralPath $path)) { throw "$path is not there; restore the solution before running this." }
  [xml](Get-Content -Raw -LiteralPath $path)
}
function PackageFile([string]$id, [string]$version, [string]$name) {
  $path = Join-Path $NuGetCache "$($id.ToLowerInvariant())/$version/$name"
  if (-not (Test-Path -LiteralPath $path)) { return $null }
  [System.IO.File]::ReadAllText($path)
}

# The one match of $pattern (group "v" is the value) in the current text.
function Find-One([string]$name, [string]$pattern) {
  $found = [regex]::Matches($script:text, $pattern)
  if ($found.Count -ne 1) { throw "Section '$name': expected one match of $pattern in THIRD-PARTY-NOTICES, found $($found.Count). This script's patterns need updating with the text." }
  $found[0].Groups['v']
}
function Set-Group($group, [string]$value) {
  $script:text = $script:text.Substring(0, $group.Index) + $value + $script:text.Substring($group.Index + $group.Length)
}

# One entry per section that names a version, a commit or both.
#  Mode Licence: the section holds the licence text of the repository at its commit; a new
#    commit is taken only where Repo's LICENSE there reads the same as the section's text.
#  Mode Contains: the section holds the package's notice files in full; a new version or
#    commit is taken only where each file in Files is in the text as it stands.
#  Mode Fixed: no comparison is possible, so a new version or commit is left to a person.
$sections = @(
  @{ Name = 'System.IO.Abstractions'; Packages = 'System.IO.Abstractions', 'TestableIO.System.IO.Abstractions', 'TestableIO.System.IO.Abstractions.Wrappers'
     VersionRx = '(?<=TestableIO\.System\.IO\.Abstractions\.Wrappers, )(?<v>[^\s,]+?)(?=\.\r?\n)'
     CommitRx = '(?s)TestableIO\.System\.IO\.Abstractions\.Wrappers, [^\n]*\n.*?\((?<v>[0-9a-f]{40})\)'
     CopyrightRx = '(?s)TestableIO\.System\.IO\.Abstractions\.Wrappers, [^\n]*\n.*?declares\s+"(?<v>[^"]+)"'
     Mode = 'Licence'; Repo = 'TestableIO/System.IO.Abstractions' },
  @{ Name = 'Testably.Abstractions.FileSystem.Interface'; Packages = , 'Testably.Abstractions.FileSystem.Interface'
     VersionRx = '(?<=\nTestably\.Abstractions\.FileSystem\.Interface, )(?<v>[^\s,]+?)(?=\.\r?\n)'
     CommitRx = '(?s)\nTestably\.Abstractions\.FileSystem\.Interface, [^\n]*\n.*?\((?<v>[0-9a-f]{40})\)'
     CopyrightRx = '(?s)\nTestably\.Abstractions\.FileSystem\.Interface, [^\n]*\n.*?declares\s+"(?<v>[^"]+)"'
     Mode = 'Licence'; Repo = 'Testably/Testably.Abstractions' },
  @{ Name = 'CommunityToolkit.Mvvm'; Packages = , 'CommunityToolkit.Mvvm'
     VersionRx = '(?<=\nCommunityToolkit\.Mvvm, )(?<v>[^\s,]+)(?=, merged)'
     CopyrightRx = '(?s)\nCommunityToolkit\.Mvvm, [^\n]*\n.*?declares\s+"(?<v>[^"]+)"'
     Mode = 'Contains'; Files = 'License.md', 'ThirdPartyNotices.txt' },
  @{ Name = 'The packages from dotnet/dotnet at the first commit'; Packages = 'Microsoft.Bcl.AsyncInterfaces', 'System.IO.Pipelines', 'System.Text.Encodings.Web', 'System.Text.Json'
     VersionRx = 'System\.Text\.Json\s+(?<v>[^\s,]+)\s+each\s+carry\s+it'
     CommitRx = 'at\s+commit\s+(?<v>[0-9a-f]{40}):\s+Microsoft\.Bcl\.AsyncInterfaces,'
     Mode = 'Contains'; Files = , 'THIRD-PARTY-NOTICES.TXT' },
  @{ Name = 'The packages from dotnet/dotnet at the second commit'; Packages = 'Microsoft.Bcl.TimeProvider', 'Microsoft.Extensions.DependencyInjection', 'Microsoft.Extensions.DependencyInjection.Abstractions'
     VersionRx = 'Microsoft\.Extensions\.DependencyInjection\.Abstractions\s+(?<v>[^\s,]+)\s+carry\s+the\s+same'
     CommitRx = 'at\s+commit\s+(?<v>[0-9a-f]{40}):\s+Microsoft\.Bcl\.TimeProvider,'
     Mode = 'Fixed' },
  @{ Name = 'System.ComponentModel.Annotations'; Packages = , 'System.ComponentModel.Annotations'
     VersionRx = 'System\.ComponentModel\.Annotations\s+(?<v>[^\s,]+)\s+carries\s+THIRD-PARTY-NOTICES\.TXT'
     CommitRx = 'at\s+commit\s+(?<v>[0-9a-f]{40}):\s+System\.ComponentModel\.Annotations'
     Mode = 'Fixed' }
)

:sections foreach ($section in $sections) {
  $name = $section.Name
  $distinct = @($section.Packages | ForEach-Object { $versions[$_] } | Select-Object -Unique)
  if ($distinct.Count -ne 1 -or -not $distinct[0]) {
    Problem "Section '$name': its packages ($($section.Packages -join ', ')) no longer resolve to one version, and the section names one; a person has to update it."
    continue
  }
  $newVersion = $distinct[0]
  $versionGroup = Find-One $name $section.VersionRx
  $versionMoves = $versionGroup.Value -ne $newVersion

  # The commit every package of the section was built from.
  $newCommit = $null; $commitMoves = $false
  if ($section.CommitRx) {
    $commits = @($section.Packages | ForEach-Object { (Nuspec $_ $versions[$_]).package.metadata.repository.commit } | Select-Object -Unique)
    if ($commits.Count -ne 1 -or -not $commits[0]) {
      Problem "Section '$name': the .nuspec files of its packages do not name one source commit ($($commits -join ', ')); a person has to update it."
      continue
    }
    $newCommit = $commits[0]
    $commitMoves = (Find-One $name $section.CommitRx).Value -ne $newCommit
  }

  # The copyright line the package metadata declares, which the section quotes.
  if ($section.CopyrightRx) {
    $declared = Squash (Nuspec $section.Packages[0] $newVersion).package.metadata.copyright
    $quoted = Squash (Find-One $name $section.CopyrightRx).Value
    if ($declared -ne $quoted) {
      Problem "Section '$name': the package metadata declares '$declared' and the section quotes '$quoted'; a person has to update it."
      continue
    }
  }

  if (-not $versionMoves -and -not $commitMoves) { continue }

  switch ($section.Mode) {
    'Fixed' {
      Problem "Section '$name' moves to $newVersion$(if ($commitMoves) { " at commit $newCommit" }); its text states a variant of the package's notice file that no comparison can check, so a person has to update it."
      continue sections
    }
    'Contains' {
      $squashed = Squash $script:text
      $missing = foreach ($package in $section.Packages) { foreach ($file in $section.Files) {
        $content = PackageFile $package $versions[$package] $file
        if ($null -eq $content -or -not $squashed.Contains((Squash $content))) { "$package $($versions[$package]) $file" }
      } }
      if ($missing) {
        Problem "Section '$name' moves to $newVersion, and the section's text does not hold these files as the new packages have them: $($missing -join ', '). A person has to update the section."
        continue sections
      }
    }
    'Licence' {
      if ($commitMoves) {
        $uri = "https://raw.githubusercontent.com/$($section.Repo)/$newCommit/LICENSE"
        try { $licence = (Invoke-WebRequest -Uri $uri -UseBasicParsing).Content } catch { $licence = $null }
        if ($licence -is [byte[]]) { $licence = [System.Text.Encoding]::UTF8.GetString($licence) }
        $commitGroup = Find-One $name $section.CommitRx
        # The section's licence text: the indented lines after the commit line.
        $after = $script:text.Substring($commitGroup.Index).Split("`n")
        $block = [System.Collections.Generic.List[string]]::new()
        foreach ($line in ($after | Select-Object -Skip 1)) {
          if ($line.Trim() -ne '' -and $line -notmatch '^\s') { break }
          $block.Add($line)
        }
        if ($null -eq $licence) {
          Problem "Section '$name' moves to commit $newCommit, and $uri could not be read to compare its licence; a person has to check it."
          continue sections
        }
        if ((Squash ($block -join "`n")) -ne (Squash $licence)) {
          Problem "Section '$name' moves to commit $newCommit, where LICENSE differs from the text the section holds; a person has to update the section."
          continue sections
        }
      }
    }
  }

  # Each edit finds its group afresh, since the one before moved what follows it.
  if ($commitMoves) { Set-Group (Find-One $name $section.CommitRx) $newCommit }
  if ($versionMoves) { Set-Group (Find-One $name $section.VersionRx) $newVersion }
}

if ($text -cne $original) {
  [System.IO.File]::WriteAllText($noticesPath, $text, [System.Text.UTF8Encoding]::new($false))
  Write-Host 'THIRD-PARTY-NOTICES updated.'
} else { Write-Host 'THIRD-PARTY-NOTICES already agrees with the lock files.' }

if ($problems.Count) {
  Write-Host "$($problems.Count) section(s) need a person."
  exit 1
}
