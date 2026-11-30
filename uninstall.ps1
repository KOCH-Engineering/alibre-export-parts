# Removes the KOCH Export Parts add-on (KOCH Engineering).
# Your settings (%APPDATA%\KOCH Engineering\KochExportParts) are kept.
$ErrorActionPreference = 'Stop'
$AddOnId    = '{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\KochExportParts'

if (Get-Process -Name 'Alibre Design' -ErrorAction SilentlyContinue) { throw 'Close Alibre Design first.' }

$key = 'HKLM:\SOFTWARE\Alibre Design Add-Ons'
if (Get-ItemProperty -Path $key -Name $AddOnId -ErrorAction SilentlyContinue) {
    Remove-ItemProperty -Path $key -Name $AddOnId
    Write-Host "Unregistered $AddOnId"
}
foreach ($d in @($InstallDir, (Join-Path $env:ProgramData 'Alibre AddOns\AssemblyExport'))) {   # also the name before 2.2
    if (Test-Path $d) { Remove-Item -Recurse -Force $d; Write-Host "Removed $d" }
}

Write-Host 'Done. Settings in %APPDATA%\KOCH Engineering\KochExportParts were kept.'
