![banner](docs/banner.png)

# Export Parts – Alibre Design add-on

[![Latest release](https://img.shields.io/github/v/release/KOCH-Engineering/alibre-export-parts?label=latest&color=f7931e)](https://github.com/KOCH-Engineering/alibre-export-parts/releases/latest) [![Downloads](https://img.shields.io/github/downloads/KOCH-Engineering/alibre-export-parts/total?label=downloads&color=185fa5)](https://github.com/KOCH-Engineering/alibre-export-parts/releases) ![License: MIT](https://img.shields.io/badge/license-MIT-555)

**Developed by [KOCH Engineering](https://www.linkedin.com/in/henrikjkoch/) (Henrik J. Koch, Denmark). Built with Claude (Anthropic).**

💬 **Questions, ideas or bugs?** Join the discussion in the [Alibre forum](https://www.alibre.com/forum/index.php?threads/three-free-add-ons-for-alibre-design-%E2%80%93-export-parts-send-to-prusaslicer-3dconnexion-keys.27260/) or open a GitHub issue.

A ribbon button for Alibre Design that exports **every part in the open assembly** to
**STL and/or STEP** in one click.

![Add-on tab](docs/ribbon.png)

## Features

- Exports all parts of the open assembly, including sub-assemblies (optional)
- STL and/or STEP (AP214, AP242 or AP203)
- Each unique part file is exported once, even if it is used many times
- File names come from the part files (`Bracket.AD_PRT` → `Bracket.stl` / `Bracket.stp`)
- Skips **suppressed** parts (and optionally **hidden** parts)
- Remembers the last output folder and options
- Works on a single part too
- **Updates itself:** most updates install while Alibre is open and the add-on reloads by itself

## Menu

| Add-on → Export Parts | |
|---|---|
| **Export parts…** | Choose folder and formats, then export |
| **About…** | Version, KOCH Engineering and links |

## Requirements

- Alibre Design (64-bit), tested with version 29. Since 2.0, Alibre Script is **not** needed.
- Windows 64-bit

## Install

1. Download `KOCH-Export-Parts-Setup-x.y.z.zip` from **[Releases](../../releases)** and unzip it.
2. Close Alibre Design and run `KOCH-Export-Parts-Setup-x.y.z.exe` (Yes / Next / Finish).
3. Open an assembly and click **Add-on → Export Parts → Export parts…**

The installer is not code-signed, so Windows SmartScreen may say *"Windows protected your PC"*:
click **More info → Run anyway**.

Uninstall from **Windows Settings → Apps → Export Parts (Alibre add-on)**.

## Files on your PC

| What | Where |
|---|---|
| Add-on | `C:\ProgramData\Alibre AddOns\KochExportParts` |
| Settings | `%APPDATA%\KOCH Engineering\KochExportParts\settings.ini` |
| Log | `%LOCALAPPDATA%\Alibre AddOns\KochExportParts\addon.log` |

## Updates and privacy

Once a day the add-on asks GitHub for the latest release of this repository (`api.github.com/repos/KOCH-Engineering/…/releases/latest`). If there is a newer version, a window shows what's new and offers **Update**, **Later** or **Skip this version**. **About → Check for updates** checks at once.

- **Nothing about you is sent.** The check is an ordinary anonymous HTTPS request to GitHub – no data about you, your PC, your files or Alibre. KOCH Engineering runs no server and receives nothing.
- **Nothing is installed without you.** You click **Update**, and Windows asks for permission when the installer runs. Usually it is installed **right away, while Alibre runs**, and the add-on reloads itself – no restart. Only when the part Alibre has open (the loader) changed, it is installed when you close Alibre Design.
- **The download is checked** against the SHA-256 checksum GitHub publishes for the release, and checked again just before it runs.
- **You can switch it off** at any time: **About → Check automatically once a day** (also in the update window).

## Something not working? Report a problem

**About → Report a problem…** – describe what happened in a few words, add your e-mail if you would like an answer (optional) and click **Send report**. The report – a zip file with the add-on's log and settings – goes over a secure connection to KOCH Engineering's own web server, which e-mails it on. You get a report number. A copy is kept in Documents\KOCH Engineering reports, so you can open it and see exactly what was sent.

- **Nothing is sent before you click Send report.** If sending fails (no internet), the add-on offers the e-mail way instead: your e-mail program opens and you attach the zip yourself.
- **Your names stay with you:** *Hide file names and my Windows user name* is ticked by default, so names of your parts, assemblies and exports become `<file 1>`, `<file 2>` …, your Windows user name `<user>` and the PC name `<pc>`. Your own files are not changed.
- The report is only used to find the problem, is not shared with anyone and is deleted from the server after 90 days. Please don't post logs in the forum or on GitHub – they are public.

**Why a log?** It lets us follow, step by step and with exact times, what happened on your PC, so we can see exactly where it went wrong – even on a setup we have never seen. That is all it is used for. It stays on your PC until you send a report.

There are many Alibre versions, printers, slicers and Windows setups out there – far more than can be tested here. A report is the quickest way to get a problem on your PC fixed.

## Build from source

Requirements: .NET SDK (5.0 or newer) and Alibre Design.

1. Close Alibre Design.
2. Double-click `install.cmd` and answer **Yes** to the administrator prompt. Later updates can be installed while Alibre is open; the add-on reloads itself.
   It builds against the newest Alibre installation, copies the add-on to
   `C:\ProgramData\Alibre AddOns\KochExportParts` and registers it. Output is logged to `install.log`.

To build the installer, install [NSIS](https://nsis.sourceforge.io/) and run
`makensis installer\setup.nsi` after building.

### How it works

```
Source/Loader   KochExportParts.dll      – the small DLL Alibre loads (references AlibreX / AlibreAddOn)
Source/Core     KochExportParts.Core.dll – export, dialogs (.NET Framework 4.8, VB.NET, Alibre used late-bound)
installer/      NSIS script
```

Alibre locks the add-on DLL while it runs, so the loader only reads the core into memory. When a new core is installed, the add-on notices it and swaps it in by itself. The export walks the assembly through the AlibreX API on Alibre's own UI thread and calls `ExportSTL2` / `ExportAP214` (AP242, AP203) on each unique part.

Version 1.x ran a Python script through Alibre Script / IronPython. 2.0 does the same work directly in .NET, uses the same settings file, and removes the old files when it is installed.

## Related

- [3Dconnexion Keys](https://github.com/KOCH-Engineering/alibre-3dconnexion-keys) puts Alibre commands, with names and icons, on the keys of a SpaceMouse Enterprise and a Keyboard Pro.
- [Send to Slicer](https://github.com/KOCH-Engineering/alibre-send-to-slicer) sends the open part or assembly straight to PrusaSlicer, Bambu Studio or OrcaSlicer.

## License

© 2026 KOCH Engineering – [MIT License](LICENSE).
Version 1.x used an add-on host adapted from Stephen S. Mitchell's MIT-licensed Alibre Script template; 2.0 no longer contains it.

Alibre and Alibre Design are trademarks of Alibre, LLC. This project is not affiliated with or endorsed by Alibre, LLC.

## Support

This project is free and open source. If it saves you time and you'd like to say thanks, you can [♥ sponsor KOCH Engineering](https://github.com/sponsors/KOCH-Engineering?frequency=one-time) on GitHub – thank you!
