# Installs the Inno Setup compiler from Chocolatey, at the version the setups are built with.
#
# The version is pinned for the same reason the CI runner image is: an Inno release must not
# fail an unrelated push. 6.7.1 is the compiler the setups are built with, and it is the one
# the bundled "Inno Setup 6.5.0+" community .isl files are known to compile against. Bump it
# deliberately. Every workflow that compiles a setup calls this script, so this is the one
# place the version is written.
$ErrorActionPreference = 'Stop'

choco install innosetup --version=6.7.1 --no-progress -y
if ($LASTEXITCODE -ne 0) { throw "Inno Setup did not install." }
