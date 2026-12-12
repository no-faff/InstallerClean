# Sets FirstRunRecorded under HKLM\SOFTWARE\NoFaff\InstallerClean, the mark the app reads to
# decide this PC has run InstallerClean before. With it set no report is offered or saved, so
# a window a workflow starts carries none.
#
# Run on Windows with administrator rights, as the workflow steps that call it are.
$ErrorActionPreference = 'Stop'

$key = 'HKLM:\SOFTWARE\NoFaff\InstallerClean'
New-Item -Path $key -Force | Out-Null
New-ItemProperty -Path $key -Name FirstRunRecorded -PropertyType DWord -Value 1 -Force | Out-Null
