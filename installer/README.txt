Export Parts - Alibre Design add-on
===================================
Developed by KOCH Engineering - with a lot of help from Claude (Anthropic)

Exports every part in the open assembly to STL and/or STEP in one click.
- Walks sub-assemblies recursively (optional)
- Each unique part file is exported once, even if it is used many times
- File names come from the part files (Bracket.AD_PRT -> Bracket.stl / Bracket.stp)
- Can skip suppressed (and optionally hidden) parts
- Remembers the last output folder and options

How to use:   Open an assembly in Alibre Design -> Add-on tab -> Export Parts.

Requires:     Alibre Design Professional or Expert (with Alibre Script), version 29.x.

Settings (last folder etc.):  %APPDATA%\Koch Engineering\AssemblyExport\settings.ini
Error log:                    %LOCALAPPDATA%\Alibre AddOns\AssemblyExport\addon.log

The export script itself is in the install folder under scripts\library and can be
edited without reinstalling.

Uninstall: Windows Settings -> Apps -> "Export Parts (Alibre add-on)".

The add-on host is based on Stephen S. Mitchell's MIT-licensed template,
see LICENSE-host-template.txt.

Third-party components: IronPython 2.7.10 (IronPython.*.dll, Microsoft.Scripting*.dll,
Microsoft.Dynamic.dll) (c) .NET Foundation, Apache License 2.0 -
https://github.com/IronLanguages/ironpython2

Version history
  1.1.0  Skip suppressed/hidden parts; export via AlibreX; fixed an error
         when closing Alibre after an export.
  1.0.0  First release.

(c) 2026 KOCH Engineering
