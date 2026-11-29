@echo off
rem KOCH Engineering - Authenticode signing helper
rem Usage: sign.cmd <file>   (called by makensis /DSIGN, can also be run by hand)
rem
rem Configure ONE of these with environment variables (see SIGNING.md):
rem   A) Certificate on USB token / in the Windows certificate store:
rem        set SIGN_THUMBPRINT=<SHA1 thumbprint of the code signing certificate>
rem   B) Azure Trusted Signing (Artifact Signing):
rem        set SIGN_DLIB=C:\...\Azure.CodeSigning.Dlib.dll
rem        set SIGN_METADATA=C:\...\metadata.json
rem Optional:
rem   set SIGNTOOL=C:\Program Files (x86)\Windows Kits\10\bin\10.0.xxxxx.0\x64\signtool.exe

setlocal
set "FILE=%~1"
if "%FILE%"=="" (
  echo sign.cmd: no file given
  exit /b 1
)
if not defined SIGNTOOL set "SIGNTOOL=signtool.exe"

set "DESC=KOCH Engineering - Export Parts for Alibre Design"
set "URL=https://github.com/KOCH-Engineering/alibre-export-parts"

if defined SIGN_DLIB (
  "%SIGNTOOL%" sign /v /fd SHA256 /tr http://timestamp.acs.microsoft.com /td SHA256 /d "%DESC%" /du "%URL%" /dlib "%SIGN_DLIB%" /dmdf "%SIGN_METADATA%" "%FILE%"
  exit /b %ERRORLEVEL%
)

if defined SIGN_THUMBPRINT (
  "%SIGNTOOL%" sign /v /fd SHA256 /tr http://timestamp.sectigo.com /td SHA256 /d "%DESC%" /du "%URL%" /sha1 %SIGN_THUMBPRINT% "%FILE%"
  exit /b %ERRORLEVEL%
)

echo sign.cmd: set SIGN_THUMBPRINT or SIGN_DLIB + SIGN_METADATA first (see installer\SIGNING.md)
exit /b 1
