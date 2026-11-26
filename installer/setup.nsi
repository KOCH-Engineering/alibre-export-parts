Unicode true
; Build: first build the add-on (install.cmd or dotnet build -c Release), then
;        makensis installer\setup.nsi
!ifndef PAYLOAD
  !define PAYLOAD "..\Source\bin\Release\net48"
!endif
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"

!define APPNAME   "Export Parts (Alibre add-on)"
!define VERSION   "1.2.0"
!define PUBLISHER "KOCH Engineering"
!define ADDONID   "{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}"
!define UNINSTKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\KochAssemblyExport"

Name "${APPNAME}"
OutFile "ExportParts-Setup-${VERSION}.exe"
RequestExecutionLevel admin
SetCompressor /SOLID lzma
BrandingText "${PUBLISHER} - Henrik J. Koch, Denmark"

VIProductVersion "${VERSION}.0"
VIAddVersionKey "ProductName" "${APPNAME}"
VIAddVersionKey "CompanyName" "${PUBLISHER}"
VIAddVersionKey "FileDescription" "Installer for ${APPNAME}"
VIAddVersionKey "FileVersion" "${VERSION}"
VIAddVersionKey "LegalCopyright" "(c) 2026 ${PUBLISHER}"
VIAddVersionKey "Comments" "Developed by ${PUBLISHER}"

!define MUI_ICON   "${PAYLOAD}\AssemblyExport.ico"
!define MUI_UNICON "${PAYLOAD}\AssemblyExport.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Export Parts for Alibre Design"
!define MUI_WELCOMEPAGE_TEXT "KOCH Engineering - Henrik J. Koch - Denmark - © 2026$\r$\nWith a lot of help from Claude (Anthropic).$\r$\n$\r$\nThis installs the $\"Export Parts$\" button in Alibre Design. It exports every part in the open assembly to STL and/or STEP in one click.$\r$\n$\r$\nRequires Alibre Design Professional or Expert (with Alibre Script).$\r$\n$\r$\nPlease close Alibre Design before you continue."
!define MUI_FINISHPAGE_TEXT "Export Parts is installed. Thank you for using a tool from KOCH Engineering.$\r$\n$\r$\nStart Alibre Design, open an assembly and click Add-on > Export Parts."
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\README.txt"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "Show README"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!define MUI_FINISHPAGE_LINK "KOCH Engineering on LinkedIn"
!define MUI_FINISHPAGE_LINK_LOCATION "https://www.linkedin.com/in/henrikjkoch/"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

!macro CheckAlibre
  check_again:
  nsExec::ExecToStack 'cmd /c tasklist /FI "IMAGENAME eq Alibre Design.exe" /NH | find /I "Alibre Design.exe"'
  Pop $0
  Pop $1
  ${If} $0 == 0
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Alibre Design is running. Close Alibre Design and click Retry." IDRETRY check_again
    Abort
  ${EndIf}
!macroend

Function .onInit
  SetShellVarContext all
  StrCpy $INSTDIR "$APPDATA\Alibre AddOns\AssemblyExport"
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Alibre Design requires 64-bit Windows."
    Abort
  ${EndIf}
  SetRegView 64
  ; Look for an Alibre installation with Alibre Script
  StrCpy $R0 0
  FindFirst $R1 $R2 "$PROGRAMFILES64\Alibre Design*"
  loop:
    StrCmp $R2 "" done
    IfFileExists "$PROGRAMFILES64\$R2\Program\Addons\AlibreScript\AlibreScriptAddOn.dll" 0 +2
      StrCpy $R0 1
    FindNext $R1 $R2
    Goto loop
  done:
  FindClose $R1
  ${If} $R0 == 0
    MessageBox MB_YESNO|MB_ICONQUESTION "No Alibre Design installation with Alibre Script was found on this computer.$\r$\n$\r$\nExport Parts requires Alibre Design Professional or Expert. Install anyway?" IDYES +2
    Abort
  ${EndIf}
FunctionEnd

Section "Install"
  !insertmacro CheckAlibre
  SetRegView 64
  SetOutPath "$INSTDIR"
  SetOverwrite on
  File "${PAYLOAD}\AssemblyExport.dll"
  File "${PAYLOAD}\AssemblyExport.adc"
  File "${PAYLOAD}\AssemblyExport.ico"
  File "${PAYLOAD}\linkedin.png"
  File "${PAYLOAD}\IronPython.dll"
  File "${PAYLOAD}\IronPython.Modules.dll"
  File "${PAYLOAD}\IronPython.SQLite.dll"
  File "${PAYLOAD}\IronPython.Wpf.dll"
  File "${PAYLOAD}\Microsoft.Dynamic.dll"
  File "${PAYLOAD}\Microsoft.Scripting.dll"
  File "${PAYLOAD}\Microsoft.Scripting.Metadata.dll"
  File "README.txt"
  File "/oname=LICENSE-host-template.txt" "..\LICENSE-host-template"
  File "/oname=LICENSE.txt" "..\LICENSE"
  SetOutPath "$INSTDIR\scripts"
  File "${PAYLOAD}\scripts\bootstrap.py"
  SetOutPath "$INSTDIR\scripts\library"
  File "${PAYLOAD}\scripts\library\Export_Assembly_Parts.py"
  Delete "$INSTDIR\scripts\library\Eksporter_Assembly_Parter.py"

  ; Clean up files from the earlier Danish version
  Delete "$INSTDIR\LAES_MIG.txt"
  Delete "$INSTDIR\Afinstaller.exe"

  ; Register the add-on with Alibre
  WriteRegStr HKLM "SOFTWARE\Alibre Design Add-Ons" "${ADDONID}" "$INSTDIR"

  ; Uninstall entry in Windows Settings
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayName" "${APPNAME}"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKLM "${UNINSTKEY}" "Publisher" "${PUBLISHER}"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayIcon" "$INSTDIR\AssemblyExport.ico"
  WriteRegStr HKLM "${UNINSTKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${UNINSTKEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegDWORD HKLM "${UNINSTKEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINSTKEY}" "NoRepair" 1
  WriteRegDWORD HKLM "${UNINSTKEY}" "EstimatedSize" 4400
SectionEnd

Section "Uninstall"
  !insertmacro CheckAlibre
  SetRegView 64
  DeleteRegValue HKLM "SOFTWARE\Alibre Design Add-Ons" "${ADDONID}"
  DeleteRegKey HKLM "${UNINSTKEY}"
  Delete "$INSTDIR\scripts\library\Export_Assembly_Parts.py"
  Delete "$INSTDIR\scripts\library\Eksporter_Assembly_Parter.py"
  RMDir  "$INSTDIR\scripts\library"
  Delete "$INSTDIR\scripts\bootstrap.py"
  RMDir  "$INSTDIR\scripts"
  Delete "$INSTDIR\*.dll"
  Delete "$INSTDIR\AssemblyExport.adc"
  Delete "$INSTDIR\AssemblyExport.ico"
  Delete "$INSTDIR\linkedin.png"
  Delete "$INSTDIR\README.txt"
  Delete "$INSTDIR\LICENSE-host-template.txt"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir  "$INSTDIR"
SectionEnd

Function un.onInit
  SetShellVarContext all
  SetRegView 64
FunctionEnd
