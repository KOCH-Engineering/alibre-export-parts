# Changelog



## 2.3.1 – 2026-12-23
- Report a problem: a report that cannot be sent right away is kept and sent by itself the next time Alibre Design starts – no e-mail program needed. The add-on's log notes each step of sending. The "Thank you – sent" message comes on top of Alibre and names the folder of the copy, and the report tells a little more about the computer (virtual machine or not, screen scaling, whether the 3Dconnexion driver runs).
- When an update can only be finished with Alibre closed, the add-on says so clearly, and the installer no longer waits unseen while Alibre is running.

## 2.3.0 – 2026-12-21
- **Send a problem report with one click.** *About → Report a problem…* now has **Send report**: the zip with the log and settings goes over a secure connection straight to KOCH Engineering's own web server, which passes it on by e-mail – no e-mail program, no attaching. Nothing is sent before you click it. You can add your e-mail address if you would like an answer. Reports are deleted from the server after 90 days. If sending fails (no internet), the e-mail way is offered as before.
- **Simpler menu:** *Reload add-on* is gone – the add-on now notices a newly installed version and reloads itself.
- The report window grows with Windows' text size (125 %, 150 %).
- **Updating:** this version changes the part Alibre loads at start, so it is installed **when you close Alibre Design** – click **Update**, finish your work and close Alibre; Windows asks for permission once.

## 2.2.0 – 2026-11-30
- **Updates without closing Alibre Design**: after you click **Update**, the add-on installs the new version at once and reloads itself. Only when the part Alibre keeps open (the loader) has changed – as in this version – the update waits until you close Alibre.
- **One name everywhere** (KOCH Engineering add-ons now follow one rule): the add-on is installed in `C:\ProgramData\Alibre AddOns\KochExportParts` (was `AssemblyExport`), with `KochExportParts.dll`; settings in `%APPDATA%\KOCH Engineering\KochExportParts`, log in `%LOCALAPPDATA%\Alibre AddOns\KochExportParts`; installer `KOCH-Export-Parts-Setup-x.y.z.exe`. The old folders are cleaned up: the installer removes the old add-on folder and its entry in Windows' app list, and the add-on moves your settings and log the first time it starts.
- Downloaded update installers are deleted after a day.
- In Windows' app list the add-on is called **KOCH Export Parts (Alibre add-on)**, like the other KOCH add-ons.

## 2.1.3 – 2026-11-30
- Report a problem: the zip is saved in *Documents\KOCH Engineering reports* (was the Desktop), so **Show in folder** opens a folder window with it – on the Desktop it only selected the icon behind all windows.
- Report a problem: the report window closes when the report is made, so only the result is left on the screen; it always shows the e-mail address (with **Copy address**), as it can't be known whether an e-mail program really opened (a browser may take the mailto link and do nothing).
- Report a problem: when the report is made, a window on top of everything shows where the zip file is (full path), with **Show in folder** and **Copy path** – the e-mail window could hide the Desktop. Alibre's start window *Home* is no longer renamed in the report.

## 2.1.2 – 2026-11-30
- **Report a problem…** (About window): write what happened; the add-on saves a zip with its log and settings on your Desktop and opens an e-mail to KOCH Engineering - you attach the zip and send it. Nothing is sent automatically. File names and your Windows user name are hidden in the report by default.
- README: *Something not working? Report a problem*.
- Update: the installer is checked once more just before it runs. **About → Check automatically once a day** switches the daily check off and on. README: *Updates and privacy*.

## 2.1.1 – 2026-11-29
- Update window: shows the add-on icon and "KOCH Engineering · add-on for Alibre Design"; a green "✓ Ready" when the download is done; the release notes are no longer shown selected.

## 2.1.0 – 2026-11-29
- **Automatic updates**: once a day the add-on checks GitHub for a newer release. A window shows what's new; **Update** downloads the installer, checks its SHA-256 and installs it silently when you close Alibre Design (Windows asks for permission once). **Later**, **Skip this version**, and *Check for updates automatically* can be switched off. **About → Check for updates** checks at once.
- The installer can run silently (`/S`), used by the update.
- About: title without "KOCH", "Built with Claude (Anthropic)" and a Buy me a coffee link (from 2.0.5/2.0.6).
- "Next to the assembly" is disabled for files from the PDM vault, with a tooltip; Open folder reuses an Explorer window.

## 2.0.4 – 2026-11-27
- Rebuilt like the other KOCH Engineering add-ons: a small loader and a core that **Reload add-on** can swap without restarting Alibre.
- No more IronPython / Alibre Script; the export runs directly through the AlibreX API. The installer is about 0.2 MB instead of 1.5 MB.
- New export window in the common style, with the KOCH Engineering credits; the same options and settings file as 1.x.
- Menu: **Export parts…**, **About…**, **Reload add-on**, the same as in the other KOCH add-ons.
- STEP AP242 added; a single open part can be exported too.
- New icon with the common orange arrow.
- Files from the PDM vault: the "Export folder next to the assembly" option explains why it's unavailable.
- "Open the folder?" reuses an Explorer window that already shows the folder.

## 1.1.0 – 2026-11-22
- New options: **Skip suppressed parts** (on by default) and **Skip hidden parts**.
- Parts are read and exported through the AlibreX API on Alibre's UI thread.
- Fixed: "A COM object that has been separated from its underlying RCW cannot be used"
  when closing Alibre Design after an export.

## 1.0.0 – 2026-11-22
- First release: one-click STL/STEP export of every part in the open assembly,
  recursive sub-assemblies, de-duplication of part files, remembered settings.
