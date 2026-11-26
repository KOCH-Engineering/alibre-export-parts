# Export Parts – Alibre Design add-on

**Developed by [KOCH Engineering](https://www.linkedin.com/in/henrikjkoch/) (Henrik J. Koch, Denmark), with a lot of help from Claude (Anthropic).**

A ribbon button for Alibre Design that exports **every part in the open assembly** to
**STL and/or STEP** in one click.

![Add-on tab](docs/ribbon.png)

## Features

- Exports all parts of the open assembly, including sub-assemblies (optional)
- STL and/or STEP (AP214 or AP203)
- Each unique part file is exported once, even if it is used many times
- File names come from the part files (`Bracket.AD_PRT` → `Bracket.stl` / `Bracket.stp`)
- Skips **suppressed** parts (and optionally **hidden** parts)
- Remembers the last output folder and options

![Export summary](docs/summary.png)

## Requirements

- Alibre Design **Professional or Expert** (Alibre Script is required), version 29.x
- Windows 64-bit

## Install

1. Download `ExportParts-Setup-x.y.z.zip` from **[Releases](../../releases)** and unzip it.
2. Close Alibre Design and run `ExportParts-Setup-x.y.z.exe` (Yes / Next / Finish).
3. Open an assembly and click **Add-on → Export Parts**.

The installer is not code-signed, so Windows SmartScreen may say *"Windows protected your PC"*:
click **More info → Run anyway**.

Uninstall from **Windows Settings → Apps → Export Parts (Alibre add-on)**.

## Files on your PC

| What | Where |
|---|---|
| Add-on | `C:\ProgramData\Alibre AddOns\AssemblyExport` |
| Export script (editable) | `…\AssemblyExport\scripts\library\Export_Assembly_Parts.py` |
| Settings | `%APPDATA%\Koch Engineering\AssemblyExport\settings.ini` |
| Log | `%LOCALAPPDATA%\Alibre AddOns\AssemblyExport\addon.log` |

The export script can be edited without rebuilding – changes apply the next time you click the button.

## Build from source

Requirements: .NET SDK (5.0 or newer) and Alibre Design with Alibre Script installed.

1. Close Alibre Design.
2. Double-click `install.cmd` and answer **Yes** to the administrator prompt.
   It builds against the newest Alibre installation, copies the add-on to
   `C:\ProgramData\Alibre AddOns\AssemblyExport` and registers it. Output is logged to `install.log`.

To build the installer, install [NSIS](https://nsis.sourceforge.io/) and run
`makensis installer\setup.nsi` after building.

### How it works

- `Source/AlibreAddOn.vb` – the add-on: adds the ribbon button and runs the Python script with IronPython.
- `Source/scripts/bootstrap.py` – makes the Alibre Script API available to the script.
- `Source/scripts/library/Export_Assembly_Parts.py` – the export itself.

The script runs on a worker thread (Alibre Script dialogs need that), but everything that touches
Alibre's geometry is sent to Alibre's UI thread (`RunOnUI`). COM objects Alibre creates during an
export would otherwise belong to the worker thread and be released when it ends, which made
Alibre fail when it was closed.

## Related

- [3Dconnexion Keys](https://github.com/KOCH-Engineering/alibre-3dconnexion-keys) puts Alibre commands, with names and icons, on the keys of a SpaceMouse Enterprise and a Keyboard Pro.

## License

© 2026 KOCH Engineering – [MIT License](LICENSE).
The add-on host is adapted from Stephen S. Mitchell's MIT-licensed template. See
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
