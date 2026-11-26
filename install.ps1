# Builds and installs the "Export Parts" add-on for Alibre Design (KOCH Engineering).
# Easiest: double-click install.cmd. Requires the .NET SDK. Close Alibre Design first.

$ErrorActionPreference = 'Stop'

$AddOnId    = '{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}'
$InstallDir = Join-Path $env:ProgramData 'Alibre AddOns\AssemblyExport'
$Source     = Join-Path $PSScriptRoot 'Source'
$Output     = Join-Path $Source 'bin\Release\net48'

$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) { throw 'Run as administrator (the add-on is registered under HKLM).' }

if (Get-Process -Name 'Alibre Design' -ErrorAction SilentlyContinue) {
    throw 'Close Alibre Design and run this again.'
}

# Find the newest Alibre installation that has Alibre Script
$alibre = Get-ChildItem (Join-Path $env:ProgramFiles 'Alibre Design*') -Directory |
    Where-Object { Test-Path (Join-Path $_.FullName 'Program\Addons\AlibreScript\AlibreScriptAddOn.dll') } |
    Sort-Object { [version](($_.Name -replace '^Alibre Design\s*','') -replace '[^0-9.]','') } -ErrorAction SilentlyContinue |
    Select-Object -Last 1
if (-not $alibre) { throw 'No Alibre Design installation with Alibre Script was found under Program Files.' }
$progPath = (Join-Path $alibre.FullName 'Program') + '\'
Write-Host "Building against $progPath" -ForegroundColor Cyan

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK is missing. Install it from https://dotnet.microsoft.com/download and run this again.'
}

Write-Host 'Building add-on...' -ForegroundColor Cyan
dotnet build (Join-Path $Source 'AssemblyExport.vbproj') -c Release ("-p:AlibreProgramPath=" + $progPath + '\')   # extra \ so the trailing \ does not escape the quote
if ($LASTEXITCODE -ne 0) { throw 'Build failed - see the output above.' }

Write-Host "Copying to $InstallDir" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $InstallDir | Out-Null
$files = @('AssemblyExport.dll', 'AssemblyExport.adc', 'AssemblyExport.ico', 'linkedin.png')
foreach ($f in $files) { Copy-Item (Join-Path $Output $f) $InstallDir -Force }
Get-ChildItem $Output -Filter '*.dll' | Copy-Item -Destination $InstallDir -Force
Copy-Item (Join-Path $Output 'scripts') $InstallDir -Recurse -Force
Remove-Item (Join-Path $InstallDir 'scripts\library\Eksporter_Assembly_Parter.py') -ErrorAction SilentlyContinue   # old Danish version

Write-Host 'Registering the add-on with Alibre...' -ForegroundColor Cyan
$key = 'HKLM:\SOFTWARE\Alibre Design Add-Ons'
if (-not (Test-Path $key)) { New-Item -Path $key -Force | Out-Null }
New-ItemProperty -Path $key -Name $AddOnId -Value $InstallDir -PropertyType String -Force | Out-Null

Write-Host ''
Write-Host 'Done. Start Alibre Design, open an assembly and find the button on the Add-on tab > Export Parts.' -ForegroundColor Green
Write-Host "The script is in $InstallDir\scripts\library and can be edited without rebuilding."
