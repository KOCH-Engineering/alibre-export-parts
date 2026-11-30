' KOCH Export Parts - settings (%APPDATA%\KOCH Engineering\KochExportParts\settings.ini; before 2.2: Koch Engineering\AssemblyExport)
Imports System.Collections.Generic
Imports System.IO

Namespace KochExportParts

    Public Class Settings
        Public Const ModeLast As String = "Last used folder"
        Public Const ModeAssembly As String = "Assembly folder\Export"
        Public Shared ReadOnly StepVersions As String() = {"STEP AP214", "STEP AP242", "STEP AP203"}

        Public Property LastFolder As String = ""
        Public Property FolderMode As String = ModeLast
        Public Property Stl As Boolean = True
        Public Property [Step] As Boolean = True
        Public Property StepVersion As String = "STEP AP214"
        Public Property Recursive As Boolean = True
        Public Property Overwrite As Boolean = True
        Public Property SkipSuppressed As Boolean = True
        Public Property SkipHidden As Boolean = False
        Public Property UseAlibreStlSettings As Boolean = True

        Private Shared ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KOCH Engineering", "KochExportParts", "settings.ini")
            End Get
        End Property

        Public Shared Function Load() As Settings
            Dim s As New Settings()
            Try
                If Not File.Exists(FilePath) Then Return s
                Dim d As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                For Each line In File.ReadAllLines(FilePath)
                    Dim i = line.IndexOf("="c)
                    If i > 0 Then d(line.Substring(0, i).Trim()) = line.Substring(i + 1).Trim()
                Next
                Dim v As String = Nothing
                If d.TryGetValue("LastFolder", v) Then s.LastFolder = v
                If d.TryGetValue("FolderMode", v) AndAlso (v = ModeLast OrElse v = ModeAssembly) Then s.FolderMode = v
                If d.TryGetValue("StepVersion", v) AndAlso Array.IndexOf(StepVersions, v) >= 0 Then s.StepVersion = v
                s.Stl = Bool(d, "STL", s.Stl)
                s.Step = Bool(d, "STEP", s.Step)
                s.Recursive = Bool(d, "Recursive", s.Recursive)
                s.Overwrite = Bool(d, "Overwrite", s.Overwrite)
                s.SkipSuppressed = Bool(d, "SkipSuppressed", s.SkipSuppressed)
                s.SkipHidden = Bool(d, "SkipHidden", s.SkipHidden)
                s.UseAlibreStlSettings = Bool(d, "UseAlibreStlSettings", s.UseAlibreStlSettings)
            Catch ex As Exception
                Plugin.Log("Reading settings failed: " & ex.Message)
            End Try
            Return s
        End Function

        Public Sub Save()
            Try
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath))
                File.WriteAllLines(FilePath, {
                    "FolderMode=" & FolderMode,
                    "LastFolder=" & LastFolder,
                    "Overwrite=" & B(Overwrite),
                    "Recursive=" & B(Recursive),
                    "STEP=" & B([Step]),
                    "STL=" & B(Stl),
                    "SkipHidden=" & B(SkipHidden),
                    "SkipSuppressed=" & B(SkipSuppressed),
                    "StepVersion=" & StepVersion,
                    "UseAlibreStlSettings=" & B(UseAlibreStlSettings)})
            Catch ex As Exception
                Plugin.Log("Saving settings failed: " & ex.Message)
            End Try
        End Sub

        Private Shared Function Bool(d As Dictionary(Of String, String), key As String, def As Boolean) As Boolean
            Dim v As String = Nothing
            If Not d.TryGetValue(key, v) Then Return def
            Return v = "1" OrElse v.Equals("true", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function B(v As Boolean) As String
            Return If(v, "1", "0")
        End Function
    End Class

End Namespace
