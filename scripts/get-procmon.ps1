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

# Downloads Process Monitor into $folder and answers its path, trying five times. It
# stops where what it downloads is not the file named by $sha256, or is not validly signed
# by Microsoft. The file is at that path only once it has passed both: a script that finds
# a Procmon64.exe there runs it.
function Get-Procmon([string]$folder) {
  $url = 'https://web.archive.org/web/20261208020520id_/https://live.sysinternals.com/Procmon64.exe'
  $sha256 = 'AA0B10E936FEEA464348695F8A85A2DCAFD2CB3DABD1D47D8A57E7594783B27B'
  New-Item -ItemType Directory -Force -Path $folder | Out-Null
  $path = Join-Path $folder 'Procmon64.exe'
  $unchecked = Join-Path $folder 'unchecked-Procmon64.exe'
  # A loop of its own, since -MaximumRetryCount does not retry a refused connection.
  for ($try = 1; ; $try++) {
    try {
      Invoke-WebRequest $url -OutFile $unchecked -ConnectionTimeoutSeconds 60 -OperationTimeoutSeconds 60
      $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $unchecked).Hash
      if ($hash -ne $sha256) { throw "The downloaded Procmon64.exe has SHA-256 $hash, where $sha256 is expected." }
      break
    }
    catch {
      Remove-Item -LiteralPath $unchecked -Force -ErrorAction SilentlyContinue
      if ($try -eq 5) { throw }
      Write-Host "Downloading Process Monitor, try $try of 5: $($_.Exception.Message)"
      Start-Sleep -Seconds 15
    }
  }
  $sig = Get-AuthenticodeSignature -LiteralPath $unchecked
  $signer = if ($sig.SignerCertificate) { $sig.SignerCertificate.Subject } else { 'nobody' }
  if ($sig.Status -ne 'Valid' -or $signer -notmatch 'O=Microsoft Corporation') {
    Remove-Item -LiteralPath $unchecked -Force
    throw "Procmon64.exe is not validly signed by Microsoft: $($sig.Status), signed by $signer"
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
