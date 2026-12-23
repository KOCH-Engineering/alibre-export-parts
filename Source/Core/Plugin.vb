' KOCH Export Parts - core
' (c) 2026 KOCH Engineering (Henrik J. Koch, Denmark) - MIT License
'
' Created by the loader (KochExportParts.dll) with the add-on folder, a log callback and a reload callback.
' Alibre objects are used late-bound (Option Strict Off), so the core needs no Alibre references.

Imports System.Diagnostics
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Namespace KochExportParts

    Public Class Plugin
        Implements IDisposable

        Public Const Title As String = "Export Parts"
        Public Shared Property AddOnFolder As String = ""
        Private Shared _log As Action(Of String)

        Public Shared Sub Log(message As String)
            Try
                _log?.Invoke(message)
            Catch
            End Try
        End Sub

        Public Shared ReadOnly Property Version As String
            Get
                Return GetType(Plugin).Assembly.GetName().Version.ToString(3)
            End Get
        End Property

        Private _watch As CoreWatch

        Public Sub New(installFolder As String, logIt As Action(Of String))
            Me.New(installFolder, logIt, Nothing)
        End Sub

        ''' <summary>reloadIt (loader 3.0 and newer): lets an update installed while Alibre runs take effect at once.</summary>
        Public Sub New(installFolder As String, logIt As Action(Of String), reloadIt As Action)
            AddOnFolder = installFolder
            _log = logIt
            Log("Core " & Version & " loaded")
            Migration.Run("AssemblyExport", "AssemblyExport", "KochExportParts", Nothing, AddressOf Log)
            Try
                Updater.Start("Export Parts", "alibre-export-parts", "KOCH-Export-Parts-Setup-", Version, logIt, 20000,
                              IO.Path.Combine(installFolder, "KochExportParts.ico"), reloadIt)
            Catch
            End Try
            Try
                ReportUpload.SendKeptLater("Export Parts", logIt, 90000)   ' reports that could not be sent before
            Catch
            End Try
            _watch = New CoreWatch(installFolder, "KochExportParts.Core.dll", reloadIt, AddressOf Log)
        End Sub

        Public Sub ShowAbout(owner As IWin32Window)
            Using f As New AboutForm()
                f.ShowDialog(owner)
            End Using
        End Sub

        ''' <summary>The main command: ask for folder and formats, then export every part.</summary>
        Public Sub Export(owner As IWin32Window, session As Object)
            If session Is Nothing Then
                MessageBox.Show(owner, "Open an assembly (or a part) first.", Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim kind = Exporter.KindOf(session)
            If kind = "Drawing" Then
                MessageBox.Show(owner, "This is a drawing. Open an assembly (or a part) and try again.", Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim s = Settings.Load()
            Dim modelName = Exporter.SafeName(Exporter.Str(Function() session.Name, "Model"))
            Dim modelPath = Exporter.Str(Function() session.FilePath, "")
            Dim diag As String
            Try
                Dim fp As Object = session.FilePath
                diag = If(fp Is Nothing, "Nothing", "'" & CStr(fp) & "'")
            Catch ex As Exception
                diag = ex.GetType().Name & ": " & ex.Message
            End Try
            Log("Export: " & kind & " '" & modelName & "', FilePath = " & diag)
            Using f As New ExportForm(s, modelName, modelPath, kind)
                If f.ShowDialog(owner) <> DialogResult.OK Then Return
            End Using
            s.Save()

            Try
                Directory.CreateDirectory(s.LastFolder)
            Catch ex As Exception
                MessageBox.Show(owner, "Could not create the folder:" & vbCrLf & s.LastFolder & vbCrLf & vbCrLf & ex.Message, Title,
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End Try

            Dim r As Exporter.Result
            Using prog As New ProgressForm()
                prog.Show(owner)
                Application.DoEvents()
                r = Exporter.Run(session, kind, s, AddressOf prog.Report)
            End Using

            ' summary
            Dim msg = String.Format("{0} files exported from {1} parts.{2}Folder: {3}", r.Exported, r.Parts, vbCrLf, s.LastFolder)
            If r.Message <> "" Then msg = r.Message
            If r.Existing > 0 Then msg &= vbCrLf & r.Existing & " skipped (already existed)."
            If r.Skipped.Count > 0 Then
                msg &= vbCrLf & r.Skipped.Count & " suppressed/hidden skipped: " & String.Join(", ", r.Skipped.Take(10)) & If(r.Skipped.Count > 10, ", …", "")
            End If
            If r.Errors.Count > 0 Then
                msg &= vbCrLf & vbCrLf & r.Errors.Count & " errors:" & vbCrLf & String.Join(vbCrLf, r.Errors.Take(15))
            End If
            If r.Exported > 0 Then
                msg &= vbCrLf & vbCrLf & "Open the folder?"
                If MessageBox.Show(owner, msg, Title, MessageBoxButtons.YesNo,
                                   If(r.Errors.Count > 0, MessageBoxIcon.Warning, MessageBoxIcon.Information)) = DialogResult.Yes Then
                    OpenFolder(s.LastFolder)
                End If
            Else
                MessageBox.Show(owner, msg, Title, MessageBoxButtons.OK, If(r.Errors.Count > 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))
            End If
        End Sub

        <Runtime.InteropServices.DllImport("user32.dll")>
        Private Shared Function SetForegroundWindow(h As IntPtr) As Boolean
        End Function
        <Runtime.InteropServices.DllImport("user32.dll")>
        Private Shared Function ShowWindow(h As IntPtr, cmd As Integer) As Boolean
        End Function

        ''' <summary>Brings an Explorer window that already shows the folder to the front; opens a new one only if there is none.</summary>
        Private Shared Sub OpenFolder(folder As String)
            Dim target = Path.GetFullPath(folder).TrimEnd("\"c)
            Try
                Dim shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"))
                For Each w In shell.Windows()
                    Try
                        Dim p As String = CStr(w.Document.Folder.Self.Path)
                        If String.Equals(p.TrimEnd("\"c), target, StringComparison.OrdinalIgnoreCase) Then
                            w.Refresh()
                            Dim h = New IntPtr(CLng(w.HWND))
                            ShowWindow(h, 9)
                            SetForegroundWindow(h)
                            Return
                        End If
                    Catch
                    End Try
                Next
            Catch ex As Exception
                Log("Looking for an open Explorer window failed: " & ex.Message)
            End Try
            Try
                Process.Start("explorer.exe", """" & target & """")
            Catch
            End Try
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            If _watch IsNot Nothing Then _watch.Dispose()
        End Sub
    End Class

End Namespace
