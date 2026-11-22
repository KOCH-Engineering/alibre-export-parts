# Bootstrap: makes the Alibre Script API available to scripts run from the ribbon button.
# Based on Stephen S. Mitchell's MIT-licensed add-on host.
import sys
import os

import clr

def _add_reference(name, folder):
    try:
        clr.AddReference(name)
        return
    except Exception:
        pass
    clr.AddReferenceToFileAndPath(os.path.join(folder, name + '.dll'))

_add_reference('AlibreX', AS_AlibreProgramFolder)
_add_reference('AlibreScriptAddOn', AS_AlibreScriptFolder)

import AlibreX
from AlibreScript.API import *
from AlibreScript.API import Windows as _WindowsAPI
from AlibreScript.API import Global as _Global

if AS_Root is not None:
    _Global.Root = AS_Root

ScriptFileName = AS_ScriptPath
ScriptFolder = AS_ScriptFolder
SessionIdentifier = AS_SessionIdentifier
CurrentSession = AS_Session
AlibreRoot = AS_Root
ParentForm = AS_ParentForm

for _folder in (AS_ScriptFolder, AS_RuntimeFolder):
    if _folder and _folder not in sys.path:
        sys.path.insert(0, _folder)

# There is no console when run from a button - send print output to the log
class _LogWriter(object):
    def write(self, text):
        text = text.rstrip()
        if text:
            AS_Log(text)
    def flush(self):
        pass

sys.stdout = _LogWriter()

_deferred = []

# Run a function on Alibre's UI thread and return its result.
# Export and other calls that make Alibre create COM objects must run there:
# objects created on the script's worker thread are released when that thread
# ends, and Alibre then fails when it is closed.
def RunOnUI(fn):
    form = AS_ParentForm
    try:
        needs = form is not None and form.IsHandleCreated and form.InvokeRequired
    except Exception:
        needs = False
    if not needs:
        return fn()
    from System import Action
    box = {}
    def call():
        try:
            box['result'] = fn()
        except BaseException, ex:
            box['error'] = ex
    form.Invoke(Action(call))
    if 'error' in box:
        raise box['error']
    return box.get('result')

def Windows():
    return _WindowsAPI(AS_SessionIdentifier, AS_ScriptPath, AS_ParentForm)

def Tell(message, title, error=False):
    AS_Log('%s: %s' % (title, message.replace('\n', ' ')))
    _deferred.append((title, message, bool(error)))

def AS_TakeDeferred():
    queued = list(_deferred)
    del _deferred[:]
    return queued

def CurrentPart():
    if not isinstance(AS_Session, AlibreX.IADPartSession):
        Tell('Open a part and try again.', 'No part is open', True)
        sys.exit()
    return Part(AS_Session)

def CurrentAssembly():
    if not isinstance(AS_Session, AlibreX.IADAssemblySession):
        Tell('Open an assembly (and click in its window), then press the button again.',
             'No assembly is open', True)
        sys.exit()
    return Assembly(AS_Session)
