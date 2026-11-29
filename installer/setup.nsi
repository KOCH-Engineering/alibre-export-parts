Unicode true
; KOCH Export Parts - installer (KOCH Engineering)
; Build: build both projects (Release), then  makensis installer\setup.nsi
; Signed build (shows "Publisher: KOCH Engineering" in the UAC prompt):
;   makensis /DSIGN installer\setup.nsi      - see installer\SIGNING.md
!ifndef LOADER
  !define LOADER "..\Source\Loader\bin\Release\net48"
!endif
!ifndef CORE
  !define CORE "..\Source\Core\bin\Release\net48"
!endif
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"

!define APPNAME   "Export Parts (Alibre add-on)"
!define VERSION   "2.1.1"
!define PUBLISHER "KOCH Engineering"
!define ADDONID   "{1D4F7F94-0D33-4FB4-A519-BB15083EB6E6}"
!define UNINSTKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\AssemblyExport"

Name "${APPNAME}"
OutFile "ExportParts-Setup-${VERSION}.exe"
RequestExecutionLevel admin
SetCompressor /SOLID lzma
BrandingText "${PUBLISHER} - Henrik J. Koch, Denmark"

; Authenticode signing of the installer and the uninstaller (needs NSIS 3.08+)
!ifdef SIGN
  !finalize '"${__FILEDIR__}\sign.cmd" "%1"' = 0
  !uninstfinalize '"${__FILEDIR__}\sign.cmd" "%1"' = 0
!endif

VIProductVersion "${VERSION}.0"
VIAddVersionKey "ProductName" "${APPNAME}"
VIAddVersionKey "CompanyName" "${PUBLISHER}"
VIAddVersionKey "FileDescription" "Installer for ${APPNAME}"
VIAddVersionKey "FileVersion" "${VERSION}"
VIAddVersionKey "LegalCopyright" "(c) 2026 ${PUBLISHER}"
VIAddVersionKey "Comments" "Developed by ${PUBLISHER} (Henrik J. Koch, Denmark)"

!define MUI_ICON   "${LOADER}\AssemblyExport.ico"
!define MUI_UNICON "${LOADER}\AssemblyExport.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "KOCH Export Parts for Alibre Design"
!define MUI_WELCOMEPAGE_TEXT "KOCH Engineering - Henrik J. Koch - Denmark - © 2026$\r$\nBuilt with Claude (Anthropic).$\r$\n$\r$\nExports every part of the open assembly to STL and/or STEP in one click.$\r$\n$\r$\nRequires Alibre Design (64-bit).$\r$\n$\r$\nPlease close Alibre Design before you continue."
!define MUI_FINISHPAGE_TEXT "Export Parts is installed. Thank you for using a tool from KOCH Engineering.$\r$\n$\r$\nStart Alibre Design and click Add-on > Export Parts > Export parts..."
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\README.txt"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "Show README"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!define MUI_FINISHPAGE_LINK "KOCH Engineering on LinkedIn"
!define MUI_FINISHPAGE_LINK_LOCATION "https://www.linkedin.com/in/henrikjkoch/"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "..\LICENSE"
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
    ${If} ${Silent}
      ; silent update: wait up to a minute for Alibre to finish closing
      IntOp $R9 $R9 + 1
      ${If} $R9 < 30
        Sleep 2000
        Goto check_again
      ${EndIf}
      Abort
    ${EndIf}
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Alibre Design is running. Close Alibre Design and click Retry." IDRETRY check_again
    Abort
  ${EndIf}
!macroend

Function .onInit
  SetShellVarContext all
  StrCpy $INSTDIR "$APPDATA\Alibre AddOns\AssemblyExport"
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Alibre Design requires 64-bit Windows." /SD IDOK
    Abort
  ${EndIf}
  SetRegView 64
  ; Alibre Design installed?
  StrCpy $R0 0
  FindFirst $R1 $R2 "$PROGRAMFILES64\Alibre Design*"
  loop:
    StrCmp $R2 "" done
    IfFileExists "$PROGRAMFILES64\$R2\Program\AlibreAddOn.dll" 0 +2
      StrCpy $R0 1
    FindNext $R1 $R2
    Goto loop
  done:
  FindClose $R1
  ${If} $R0 == 0
    MessageBox MB_YESNO|MB_ICONQUESTION "No Alibre Design installation was found on this computer. Install anyway?" /SD IDYES IDYES +2
    Abort
  ${EndIf}
FunctionEnd

Section "Install"
  !insertmacro CheckAlibre
  SetRegView 64
  SetOutPath "$INSTDIR"
  SetOverwrite on
  File "${LOADER}\AssemblyExport.dll"
  File "${LOADER}\AssemblyExport.adc"
  File "${LOADER}\AssemblyExport.ico"
  File "${CORE}\AssemblyExport.Core.dll"
  File "${CORE}\linkedin.png"
  File "README.txt"
  File "/oname=LICENSE.txt" "..\LICENSE"

  ; Remove version 1.x (Alibre Script / IronPython) and the old Danish version
  Delete "$INSTDIR\IronPython.dll"
  Delete "$INSTDIR\IronPython.Modules.dll"
  Delete "$INSTDIR\IronPython.SQLite.dll"
  Delete "$INSTDIR\IronPython.Wpf.dll"
  Delete "$INSTDIR\Microsoft.Dynamic.dll"
  Delete "$INSTDIR\Microsoft.Scripting.dll"
  Delete "$INSTDIR\Microsoft.Scripting.Metadata.dll"
  Delete "$INSTDIR\LICENSE-host-template.txt"
  RMDir /r "$INSTDIR\scripts"
  Delete "$INSTDIR\LAES_MIG.txt"
  Delete "$INSTDIR\Afinstaller.exe"

  ; Register the add-on with Alibre
  WriteRegStr HKLM "SOFTWARE\Alibre Design Add-Ons" "${ADDONID}" "$INSTDIR"

  ; Uninstall entry in Windows Settings
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayName" "${APPNAME}"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKLM "${UNINSTKEY}" "Publisher" "${PUBLISHER}"
  WriteRegStr HKLM "${UNINSTKEY}" "URLInfoAbout" "https://github.com/KOCH-Engineering/alibre-export-parts"
  WriteRegStr HKLM "${UNINSTKEY}" "DisplayIcon" "$INSTDIR\AssemblyExport.ico"
  WriteRegStr HKLM "${UNINSTKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${UNINSTKEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegDWORD HKLM "${UNINSTKEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINSTKEY}" "NoRepair" 1
  WriteRegDWORD HKLM "${UNINSTKEY}" "EstimatedSize" 300
SectionEnd

Section "Uninstall"
  !insertmacro CheckAlibre
  SetRegView 64
  DeleteRegValue HKLM "SOFTWARE\Alibre Design Add-Ons" "${ADDONID}"
  DeleteRegKey HKLM "${UNINSTKEY}"
  Delete "$INSTDIR\AssemblyExport.dll"
  Delete "$INSTDIR\AssemblyExport.Core.dll"
  Delete "$INSTDIR\AssemblyExport.adc"
  Delete "$INSTDIR\AssemblyExport.ico"
  Delete "$INSTDIR\linkedin.png"
  Delete "$INSTDIR\README.txt"
  Delete "$INSTDIR\LICENSE.txt"
  RMDir /r "$INSTDIR\scripts"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir  "$INSTDIR"
SectionEnd

Function un.onInit
  SetShellVarContext all
  SetRegView 64
FunctionEnd
