# get-procmon.ps1: the Process Monitor that native-libraries.ps1 and
# scan-comparison/probe-patch-records.ps1 run.
#
# It is version 4.13, taken from the Internet Archive's copy of Sysinternals' download,
# since Sysinternals serves only its newest. Version 4.2, the one after 4.13, ships its
# capture driver unsigned, which 64-bit Windows refuses to load: it records nothing and
# exits 0. A move to a later version sets $url to a copy that does not change and $sha256
# to its hash.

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
