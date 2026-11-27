Export Parts - Alibre Design add-on
===================================
Developed by KOCH Engineering (Henrik J. Koch, Denmark)
with a lot of help from Claude (Anthropic).
https://www.linkedin.com/in/henrikjkoch/
https://github.com/KOCH-Engineering/alibre-export-parts

Exports every part in the open assembly to STL and/or STEP in one click.
- Walks sub-assemblies (optional)
- Each unique part file is exported once, even if it is used many times
- File names come from the part files (Bracket.AD_PRT -> Bracket.stl / Bracket.stp)
- STEP AP214, AP242 or AP203
- Can skip suppressed (and optionally hidden) parts
- Remembers the last output folder and options

HOW TO USE
Open an assembly (or a part) in Alibre Design -> Add-on tab -> Export Parts -> Export parts...

MENU
  Export parts...   choose folder and formats, then export
  About...          version, KOCH Engineering, links
  Reload add-on     load a newly installed version without restarting Alibre

REQUIRES
Alibre Design (64-bit), tested with version 29. Alibre Script is no longer needed.

FILES
  Settings:  %APPDATA%\Koch Engineering\AssemblyExport\settings.ini
  Log:       %LOCALAPPDATA%\Alibre AddOns\AssemblyExport\addon.log

UNINSTALL
Windows Settings -> Apps -> "Export Parts (Alibre add-on)".

VERSION HISTORY
  2.0.0  Rebuilt like the other KOCH Engineering add-ons: no IronPython /
         Alibre Script, own export window, About..., Reload add-on,
         STEP AP242, common icon style.
  1.1.0  Skip suppressed/hidden parts; export via AlibreX; fixed an error
         when closing Alibre after an export.
  1.0.0  First release.

MIT License - (c) 2026 KOCH Engineering.
Alibre and Alibre Design are trademarks of Alibre, LLC. Not affiliated with
or endorsed by Alibre, LLC.
