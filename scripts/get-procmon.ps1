# get-procmon.ps1: the Process Monitor that native-libraries.ps1 and
# scan-comparison/probe-patch-records.ps1 run.
#
# It is version 4.13, taken from the Internet Archive's copy of Sysinternals' download,
# since Sysinternals serves only its newest. Version 4.2, the one after 4.13, ships its
# capture driver unsigned, which 64-bit Windows refuses to load: it records nothing and
# exits 0. A move to a later version sets $url to a copy that does not change and $sha256
# to its hash, and removes Show-NewProcmon and the step in ci.yml that calls it.
#
# Version 4.2's Procmon64.exe is 2190664 bytes with SHA-256
# C4ADC09941FF7DC3ECAA3ADEB9AC989A0C88402517B091249F61C0A9E5C0A0A9, and Sysinternals dates
# it 9 December 2026, before midnight GMT. Show-NewProcmon warns once the live file is of
# another size or is dated later, so that it can be tried here. A signed driver changes
# the size.

# The copy of Process Monitor the scripts run, named by where it is taken from and by its
# SHA-256. ci.yml names the cache of it by $ProcmonSha256.
$ProcmonUrl = 'https://web.archive.org/web/20261218155025id_/https://live.sysinternals.com/Procmon64.exe'
$ProcmonSha256 = '29D4969DE9FE274C1B89147612ECF7CF1DF5E5EE3CB54DAAD6641FA9A64FF54F'

# Throws unless $file is the file named by $ProcmonSha256 and is validly signed by Microsoft.
function Assert-Procmon([string]$file) {
  $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $file).Hash
  if ($hash -ne $ProcmonSha256) { throw "Procmon64.exe has SHA-256 $hash, where $ProcmonSha256 is expected." }
  $sig = Get-AuthenticodeSignature -LiteralPath $file
  $signer = if ($sig.SignerCertificate) { $sig.SignerCertificate.Subject } else { 'nobody' }
  if ($sig.Status -ne 'Valid' -or $signer -notmatch 'O=Microsoft Corporation') {
    throw "Procmon64.exe is not validly signed by Microsoft: $($sig.Status), signed by $signer"
  }
}

# Answers the path of Process Monitor in $folder, which is the file named by $ProcmonSha256
# and validly signed by Microsoft. Where the folder $env:PROCMON_CACHE names holds a
# Procmon64.exe that passes both checks, that is the one used; otherwise it downloads one,
# trying five times, and puts it in that folder once it has passed. The file is at the path
# only once it has passed both checks: a script that finds a Procmon64.exe there runs it.
function Get-Procmon([string]$folder) {
  New-Item -ItemType Directory -Force -Path $folder | Out-Null
  $path = Join-Path $folder 'Procmon64.exe'
  $unchecked = Join-Path $folder 'unchecked-Procmon64.exe'
  $kept = if ($env:PROCMON_CACHE) { Join-Path $env:PROCMON_CACHE 'Procmon64.exe' }
  if ($kept -and (Test-Path -LiteralPath $kept -PathType Leaf)) {
    try {
      Copy-Item -LiteralPath $kept -Destination $unchecked -Force
      Assert-Procmon $unchecked
      Move-Item -LiteralPath $unchecked -Destination $path -Force
      return $path
    }
    catch {
      Remove-Item -LiteralPath $unchecked -Force -ErrorAction SilentlyContinue
      Write-Host "The kept Procmon64.exe is not used: $($_.Exception.Message)"
    }
  }
  # A loop of its own, since -MaximumRetryCount does not retry a refused connection.
  for ($try = 1; ; $try++) {
    try {
      Invoke-WebRequest $ProcmonUrl -OutFile $unchecked -ConnectionTimeoutSeconds 60 -OperationTimeoutSeconds 60
      $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $unchecked).Hash
      if ($hash -ne $ProcmonSha256) { throw "The downloaded Procmon64.exe has SHA-256 $hash, where $ProcmonSha256 is expected." }
      break
    }
    catch {
      Remove-Item -LiteralPath $unchecked -Force -ErrorAction SilentlyContinue
      if ($try -eq 5) { throw }
      Write-Host "Downloading Process Monitor, try $try of 5: $($_.Exception.Message)"
      Start-Sleep -Seconds 15
    }
  }
  try { Assert-Procmon $unchecked }
  catch {
    Remove-Item -LiteralPath $unchecked -Force
    throw
  }
  if ($kept) {
    New-Item -ItemType Directory -Force -Path (Split-Path $kept) | Out-Null
    Copy-Item -LiteralPath $unchecked -Destination $kept -Force
  }
  Move-Item -LiteralPath $unchecked -Destination $path -Force
  $path
}

# Asks Sysinternals for the size and date of the Procmon64.exe it serves, with a HEAD
# request that is given five seconds. It prints a GitHub warning where the size is not
# version 4.2's or the date is later than it, and a plain line where neither is so or
# where the date cannot be read. It judges by the date alone where the answer carries no
# size. It never throws.
function Show-NewProcmon {
  try {
    $r = Invoke-WebRequest https://live.sysinternals.com/Procmon64.exe -Method Head -ConnectionTimeoutSeconds 5 -OperationTimeoutSeconds 5 -ErrorAction Stop
    $header = @{}
    foreach ($name in 'Last-Modified', 'Content-Length') {
      $header[$name] = if ($r.Headers.ContainsKey($name)) { $r.Headers[$name] | Select-Object -First 1 }
    }
    if (-not $header['Last-Modified']) { throw 'The answer carries no Last-Modified.' }
    $dated = [DateTimeOffset]::Parse($header['Last-Modified'], [Globalization.CultureInfo]::InvariantCulture)
    $size = if ($header['Content-Length']) { [long]$header['Content-Length'] }
    $when = $dated.UtcDateTime.ToString('yyyy-MM-dd HH:mm', [Globalization.CultureInfo]::InvariantCulture)
    $served = "Sysinternals serves a Procmon64.exe of $(if ($null -eq $size) { 'unstated size' } else { "$size bytes" }) dated $when GMT"
    if (($null -ne $size -and $size -ne 2190664) -or $dated -gt [DateTimeOffset]::new(2026, 12, 10, 0, 0, 0, [TimeSpan]::Zero)) {
      Write-Host "::warning::$served, of another size than version 4.2's or dated later. get-procmon.ps1 can try it."
    }
    else { Write-Host "$served, neither of another size than version 4.2's nor dated later." }
  }
  catch {
    Write-Host "Whether Sysinternals serves a new Process Monitor is not known: $($_.Exception.Message)"
  }
}
