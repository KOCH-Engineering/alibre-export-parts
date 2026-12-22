# Releasing Export Parts

1. Build the installer and the zip (`KOCH-Export-Parts-Setup-x.y.z.exe` / `.zip`) and test them.
2. Create the GitHub release `vx.y.z`, title `Export Parts x.y.z`, and attach the two files.
3. **Also attach the same two files as `ExportParts-Setup-x.y.z.exe` and `.zip`.** Export Parts 2.1.x and older only
   recognise installers whose name starts with `ExportParts-Setup-`; without these copies their *Update* says
   "The release has no installer to download." The copies are byte-identical, only the name differs.
4. Download the four files from the release and compare their SHA-256 with the tested files.
