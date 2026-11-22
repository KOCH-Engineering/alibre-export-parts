# Removes the "Export Parts" add-on. Run as administrator with Alibre Design closed.
$ErrorActionPreference = 'Stop'
$AddOnId    = '{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\AssemblyExport'

Remove-ItemProperty -Path 'HKLM:\SOFTWARE\Alibre Design Add-Ons' -Name $AddOnId -ErrorAction SilentlyContinue
if (Test-Path $InstallDir) { Remove-Item $InstallDir -Recurse -Force }
Write-Host 'Add-on removed. Your saved settings remain in %APPDATA%\Koch Engineering\AssemblyExport.'
