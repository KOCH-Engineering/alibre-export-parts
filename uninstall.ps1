# Removes the KOCH Export Parts add-on (KOCH Engineering).
# Your settings (%APPDATA%\Koch Engineering\AssemblyExport) are kept.
$ErrorActionPreference = 'Stop'
$AddOnId    = '{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\AssemblyExport'

if (Get-Process -Name 'Alibre Design' -ErrorAction SilentlyContinue) { throw 'Close Alibre Design first.' }

$key = 'HKLM:\SOFTWARE\Alibre Design Add-Ons'
if (Get-ItemProperty -Path $key -Name $AddOnId -ErrorAction SilentlyContinue) {
    Remove-ItemProperty -Path $key -Name $AddOnId
    Write-Host "Unregistered $AddOnId"
}
if (Test-Path $InstallDir) {
    Remove-Item -Recurse -Force $InstallDir
    Write-Host "Removed $InstallDir"
}

Write-Host 'Done. Settings in %APPDATA%\Koch Engineering\AssemblyExport were kept.'
