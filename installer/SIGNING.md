# Code signing the installer

Without a signature, Windows shows **"Publisher: Unknown"** in the UAC prompt.
The `PUBLISHER` define and the version info in `setup.nsi` only show up in
*Settings > Apps* and in the file properties. The UAC prompt reads the publisher
from the Authenticode certificate only.

With a code signing certificate issued to **KOCH Engineering**, the prompt shows
*Publisher: KOCH Engineering*. The program name in the prompt comes from `/d` in
`sign.cmd` ("KOCH Engineering - Export Parts for Alibre Design").

## Build a signed installer

1. Build both projects (Release) as usual.
2. Set up signing (A or B below) in the same command prompt.
3. Run:

   ```
   makensis /DSIGN installer\setup.nsi
   ```

   NSIS 3.08 or newer is needed (`!uninstfinalize`). Both `ExportParts-Setup-x.y.z.exe`
   and the `Uninstall.exe` it contains are signed. The build fails if signing fails.

Without `/DSIGN`, the installer is built unsigned exactly as before.

## A) Certificate on a USB token or in the certificate store

OV code signing certificates (Sectigo, Certum, SSL.com, ...) are delivered on a
hardware token or in a cloud HSM. Install the vendor's token driver, then:

```
set SIGN_THUMBPRINT=0123456789ABCDEF0123456789ABCDEF01234567
makensis /DSIGN installer\setup.nsi
```

Find the thumbprint in `certmgr.msc` > Personal > Certificates > the certificate > Details.
The token may ask for its PIN during the build.

## B) Azure Trusted Signing (Artifact Signing)

Requires an Azure account, a Trusted Signing account and a validated identity for
KOCH Engineering. Install the *Trusted Signing Client Tools* (contains the dlib),
create `metadata.json`:

```json
{
  "Endpoint": "https://weu.codesigning.azure.net",
  "CodeSigningAccountName": "<account name>",
  "CertificateProfileName": "<certificate profile>"
}
```

Sign in with `az login`, then:

```
set SIGN_DLIB=C:\...\Microsoft.Trusted.Signing.Client\bin\x64\Azure.CodeSigning.Dlib.dll
set SIGN_METADATA=C:\...\metadata.json
makensis /DSIGN installer\setup.nsi
```

## signtool.exe

`signtool.exe` comes with the Windows SDK. If it is not on PATH:

```
set SIGNTOOL=C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\signtool.exe
```

## Check the signature

```
signtool verify /pa /v ExportParts-Setup-x.y.z.exe
```

or right-click the file > Properties > Digital Signatures.

## SmartScreen

A new certificate has no reputation yet, so Microsoft Defender SmartScreen may still
warn on the first downloads. The warning goes away as the signed installer is
downloaded and run by more users.
