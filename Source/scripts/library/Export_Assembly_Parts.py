# -*- coding: utf-8 -*-
# Export Parts - exports every part in the open assembly to STL and/or STEP
# Alibre Script (IronPython 2.7). (c) 2026 KOCH Engineering
#
# - Walks all sub-assemblies recursively (optional)
# - Each unique part file is exported once, even if it is used many times
# - File names come from the part file ("Bracket.AD_PRT" -> "Bracket.stl" / "Bracket.stp")
# - Can skip suppressed (and optionally hidden) parts
# - Remembers the last folder and options in %APPDATA%\Koch Engineering\AssemblyExport\settings.ini

import os
import re
import sys

ScriptName = 'Export Parts'
Win = Windows()

# ---------------------------------------------------------------------------
# Get the open assembly
# ---------------------------------------------------------------------------
try:
    _ui = RunOnUI
except NameError:
    _ui = lambda fn: fn()
try:
    Asm = _ui(CurrentAssembly)
except Exception:
    Asm = None

if Asm is None:
    Win.ErrorDialog('No assembly is open. Open an assembly and run this again.', ScriptName)
    sys.exit()

# ---------------------------------------------------------------------------
# Remember last choices  (%APPDATA%\Koch Engineering\AssemblyExport\settings.ini)
# ---------------------------------------------------------------------------
SettingsFile = os.path.join(os.environ.get('APPDATA', os.path.expanduser('~')),
                            'Koch Engineering', 'AssemblyExport', 'settings.ini')

def LoadSettings():
    S = {}
    try:
        if os.path.isfile(SettingsFile):
            with open(SettingsFile, 'r') as F:
                for Line in F:
                    if '=' in Line:
                        K, V = Line.rstrip('\r\n').split('=', 1)
                        S[K.strip()] = V
    except:
        pass
    return S

def SaveSettings(S):
    try:
        Folder = os.path.dirname(SettingsFile)
        if not os.path.isdir(Folder):
            os.makedirs(Folder)
        with open(SettingsFile, 'w') as F:
            for K in sorted(S.keys()):
                F.write('%s=%s\n' % (K, S[K]))
    except Exception as e:
        print 'Could not save settings: %s' % e

def GetBool(S, Key, Default):
    V = S.get(Key)
    if V is None:
        return Default
    return V == '1'

Settings = LoadSettings()

# Folder mode: last used folder, or <assembly folder>\Export
FolderModes = ['Last used folder', 'Assembly folder\\Export']

AsmExportFolder = None
try:
    if Asm.FileName:
        AsmExportFolder = os.path.join(os.path.dirname(Asm.FileName), 'Export')
except:
    pass

LastFolder = Settings.get('LastFolder', '')
FolderMode = Settings.get('FolderMode', FolderModes[0])
if FolderMode not in FolderModes:
    FolderMode = FolderModes[0]

if FolderMode == FolderModes[1] and AsmExportFolder:
    DefaultFolder = AsmExportFolder
elif LastFolder:
    DefaultFolder = LastFolder
elif AsmExportFolder:
    DefaultFolder = AsmExportFolder
else:
    DefaultFolder = os.path.expanduser('~')

# ---------------------------------------------------------------------------
# Dialog
# ---------------------------------------------------------------------------
StepVersions = ['STEP AP214', 'STEP AP203']
LastStep = Settings.get('StepVersion', StepVersions[0])
if LastStep not in StepVersions:
    LastStep = StepVersions[0]

Options = []
Options.append(['Output folder', WindowsInputTypes.Folder, DefaultFolder, 'Where the files are saved (created if missing)'])
Options.append(['Suggest next time', WindowsInputTypes.StringList, FolderModes, FolderMode])
Options.append(['Export STL', WindowsInputTypes.Boolean, GetBool(Settings, 'STL', True)])
Options.append(['Export STEP', WindowsInputTypes.Boolean, GetBool(Settings, 'STEP', True)])
Options.append(['STEP version', WindowsInputTypes.StringList, StepVersions, LastStep])
Options.append(['Include sub-assemblies', WindowsInputTypes.Boolean, GetBool(Settings, 'Recursive', True)])
Options.append(['Overwrite existing files', WindowsInputTypes.Boolean, GetBool(Settings, 'Overwrite', True)])
Options.append(['Skip suppressed parts', WindowsInputTypes.Boolean, GetBool(Settings, 'SkipSuppressed', True)])
Options.append(['Skip hidden parts', WindowsInputTypes.Boolean, GetBool(Settings, 'SkipHidden', False)])

Values = Win.OptionsDialog(ScriptName, Options, 340)
if Values is None:
    sys.exit()

OutputFolder  = Values[0]
FolderMode    = FolderModes[Values[1]]
DoSTL         = Values[2]
DoSTEP        = Values[3]
StepVersion   = StepVersions[Values[4]]
Recursive     = Values[5]
Overwrite     = Values[6]
SkipSuppressed = Values[7]
SkipHidden    = Values[8]

Settings['LastFolder']  = OutputFolder or ''
Settings['FolderMode']  = FolderMode
Settings['STL']         = '1' if DoSTL else '0'
Settings['STEP']        = '1' if DoSTEP else '0'
Settings['StepVersion'] = StepVersion
Settings['Recursive']   = '1' if Recursive else '0'
Settings['Overwrite']   = '1' if Overwrite else '0'
Settings['SkipSuppressed'] = '1' if SkipSuppressed else '0'
Settings['SkipHidden']  = '1' if SkipHidden else '0'
SaveSettings(Settings)

if not OutputFolder:
    Win.ErrorDialog('No output folder selected.', ScriptName)
    sys.exit()
if not (DoSTL or DoSTEP):
    Win.ErrorDialog('Select at least one of STL or STEP.', ScriptName)
    sys.exit()
if not os.path.isdir(OutputFolder):
    try:
        os.makedirs(OutputFolder)
    except Exception as e:
        Win.ErrorDialog('Could not create the folder:\n%s\n\n%s' % (OutputFolder, e), ScriptName)
        sys.exit()

# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------
def SafeName(Name):
    # Remove characters Windows does not allow in file names, and instance suffixes like "<1>"
    Name = re.sub(r'<\d+>$', '', Name)
    return re.sub(r'[\\/:*?"<>|]', '_', Name).strip()

def PartKey(Path, Name):
    if Path:
        return os.path.normcase(Path)
    return 'virtual:' + Name   # part without a file (e.g. not saved yet)

def CollectParts(Assem, Found):
    # Found: dict  key (part file or name) -> AssembledPart
    for P in Assem.Parts:
        Path = None
        try:
            Path = P.FileName
        except:
            pass
        Key = PartKey(Path, P.Name)
        if Allowed is not None and Key not in Allowed:
            continue    # only suppressed/hidden occurrences of this part
        if Key not in Found:
            Found[Key] = ('script', P, P.Name, Path)
    if Recursive:
        for SA in Assem.SubAssemblies:
            CollectParts(SA, Found)

# --- Occurrence tree (AlibreX) ----------------------------------------------
# The parts are read and exported through the AlibreX API directly. This lets us
# see suppressed/hidden state, and avoids Alibre Script's part wrappers, which
# may release COM objects Alibre still uses (error when Alibre is closed later).

def Items(Collection):
    Result = []
    if Collection is None:
        return Result
    try:
        for Item in Collection:
            Result.append(Item)
        return Result
    except:
        pass
    try:
        Count = Collection.Count
    except:
        return Result
    for First in (0, 1):
        try:
            Result = [Collection.Item(i) for i in range(First, First + Count)]
            return Result
        except:
            Result = []
    return Result

def FindAssemblySession():
    Wanted = None
    try:
        Wanted = os.path.normcase(Asm.FileName or '')
    except:
        pass
    Candidates = []
    try:
        Candidates.append(CurrentSession)          # set when run from the ribbon button
    except NameError:
        pass
    try:
        Candidates.append(getattr(Asm, '_Assembly'))
    except:
        pass
    try:
        Candidates.append(Global.Root.TopmostSession)
    except:
        pass
    try:
        Candidates.extend(Items(Global.Root.Sessions))
    except:
        pass
    for S in Candidates:
        try:
            if S is None or S.RootOccurrence is None:
                continue
            if Wanted and os.path.normcase(S.FilePath or '') != Wanted:
                continue
            return S
        except:
            continue
    return None

def WalkOccurrences(Occ, Found, Excluded, Depth):
    try:
        Kids = Items(Occ.Occurrences)
    except:
        Kids = []
    for Child in Kids:
        try:
            Suppressed = bool(Child.IsSuppressed)
        except:
            Suppressed = False
        try:
            Hidden = bool(Child.IsHidden)
        except:
            Hidden = False
        try:
            Children = Items(Child.Occurrences)
        except:
            Children = []
        if Children:
            # sub-assembly
            if (SkipSuppressed and Suppressed) or (SkipHidden and Hidden):
                Excluded.append(Child.Name)
                continue
            if Recursive:
                WalkOccurrences(Child, Found, Excluded, Depth + 1)
            continue
        if (SkipSuppressed and Suppressed) or (SkipHidden and Hidden):
            Excluded.append(Child.Name)
            continue
        try:
            DS = Child.DesignSession
        except:
            DS = None
        if DS is None:
            continue
        Path = ''
        try:
            Path = DS.FilePath
        except:
            pass
        Key = PartKey(Path, Child.Name)
        if Key not in Found:
            Found[Key] = ('alibrex', DS, Child.Name, Path)

Allowed = None          # used by the Alibre Script fallback only
ExcludedNames = []
FilterNote = ''

def BaseNameFor(Entry):
    Mode, Obj, Name, Path = Entry
    if Path:
        return SafeName(os.path.splitext(os.path.basename(Path))[0])
    return SafeName(Name)

def DoExport(Entry, Kind, Target):
    Mode, Obj, Name, Path = Entry
    if Mode == 'alibrex':
        if Kind == 'STL':
            Obj.ExportSTL2(Target)
        elif StepVersion == 'STEP AP203':
            Obj.ExportAP203(Target)
        else:
            Obj.ExportAP214(Target)
        return
    if Kind == 'STL':
        Obj.ExportSTL(Target)
    elif StepVersion == 'STEP AP203':
        Obj.ExportSTEP203(Target)
    else:
        Obj.ExportSTEP214(Target)

def ExportOne(Entry, Kind, Target):
    # Export the part as it is in the assembly. Only in the Alibre Script
    # fallback: if that fails, open the part file on its own and export it.
    try:
        DoExport(Entry, Kind, Target)
        return
    except Exception as FirstError:
        Mode, Obj, Name, Path = Entry
        if Mode != 'script' or not Path or not os.path.isfile(Path):
            raise FirstError
        Opened = Part(os.path.dirname(Path), os.path.basename(Path))
        try:
            DoExport(('script', Opened, Name, Path), Kind, Target)
        finally:
            try:
                Opened.Close()
            except:
                pass

# ---------------------------------------------------------------------------
# Export
# ---------------------------------------------------------------------------
# Everything that touches Alibre's geometry runs on Alibre's UI thread (RunOnUI),
# so the COM objects Alibre creates are not released when this script ends.
try:
    RunOnUI
except NameError:
    def RunOnUI(fn):     # run from the Alibre Script window: already fine
        return fn()

def CollectAll():
    global Found, ExcludedNames, FilterNote, Session
    Found = {}
    Session = FindAssemblySession()
    if Session is not None:
        print 'Reading parts through AlibreX (%s)' % Session.Name
        try:
            WalkOccurrences(Session.RootOccurrence, Found, ExcludedNames, 0)
        except Exception as e:
            print 'Reading the occurrence tree failed: %s' % e
            Found = {}
            ExcludedNames = []

    if len(Found) == 0 and not ExcludedNames:
        # Fallback: Alibre Script API (cannot see suppressed/hidden state)
        print 'Using the Alibre Script fallback - no suppressed/hidden filtering.'
        if SkipSuppressed or SkipHidden:
            FilterNote = '\n(Could not read suppressed/hidden state - all parts were exported.)'
        CollectParts(Asm, Found)
    elif ExcludedNames:
        print 'Skipped (suppressed/hidden): %s' % ', '.join(ExcludedNames)

RunOnUI(CollectAll)

if len(Found) == 0:
    if ExcludedNames:
        Win.ErrorDialog('All parts are suppressed or hidden - nothing to export.', ScriptName)
    else:
        Win.ErrorDialog('No parts found in the assembly.', ScriptName)
    sys.exit()

def ExportAll():
    global UsedNames, Exported, Skipped, Errors
    print 'Found %d unique parts. Exporting to %s' % (len(Found), OutputFolder)

    UsedNames = {}
    Exported = 0
    Skipped = 0
    Errors = []

    for Key in sorted(Found.keys()):
        P = Found[Key]
        Base = BaseNameFor(P)

        # Avoid name clashes when two different files share a name
        N = UsedNames.get(Base.lower(), 0)
        UsedNames[Base.lower()] = N + 1
        if N > 0:
            Base = '%s_%d' % (Base, N + 1)

        Jobs = []
        if DoSTL:
            Jobs.append(('STL', os.path.join(OutputFolder, Base + '.stl')))
        if DoSTEP:
            Jobs.append(('STEP', os.path.join(OutputFolder, Base + '.stp')))

        for Kind, Target in Jobs:
            if os.path.exists(Target) and not Overwrite:
                print '  Skipped (exists): %s' % Target
                Skipped += 1
                continue
            try:
                ExportOne(P, Kind, Target)
                print '  OK  %-4s %s' % (Kind, Target)
                Exported += 1
            except Exception as e:
                Msg = '%s (%s): %s' % (Base, Kind, e)
                print '  ERROR ' + Msg
                Errors.append(Msg)

RunOnUI(ExportAll)

# ---------------------------------------------------------------------------
# Summary
# ---------------------------------------------------------------------------
Summary = '%d files exported from %d parts.\nFolder: %s' % (Exported, len(Found), OutputFolder)
if Skipped:
    Summary += '\n%d skipped (already existed).' % Skipped
if ExcludedNames:
    Summary += '\n%d suppressed/hidden skipped: %s' % (len(ExcludedNames), ', '.join(ExcludedNames[:10]))
    if len(ExcludedNames) > 10:
        Summary += ', ...'
Summary += FilterNote
if Errors:
    Summary += '\n\n%d errors:\n%s' % (len(Errors), '\n'.join(Errors[:15]))
    if len(Errors) > 15:
        Summary += '\n... (see the log for the rest)'
    Win.ErrorDialog(Summary, ScriptName)
else:
    Win.InfoDialog(Summary, ScriptName)
