' KOCH Export Parts - exports every part of the assembly (or the open part) to STL and/or STEP (AlibreX, late-bound)
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions

Namespace KochExportParts

    Public Module Exporter

        Public Class Result
            Public Exported As Integer      ' files written
            Public Parts As Integer         ' unique parts
            Public Existing As Integer      ' files left alone (overwrite off)
            Public ReadOnly Errors As New List(Of String)
            Public ReadOnly Skipped As New List(Of String)
            Public Message As String = ""
        End Class

        Private Class PartEntry
            Public Session As Object
            Public Name As String
            Public FilePath As String
            Public Count As Integer
        End Class

        Public Function Run(session As Object, kind As String, s As Settings, report As Action(Of String, Integer, Integer)) As Result
            Dim r As New Result()
            Dim modelName = SafeName(Str(Function() session.Name, "Model"))
            Dim modelPath = Str(Function() session.FilePath, "")

            Dim parts As New Dictionary(Of String, PartEntry)(StringComparer.OrdinalIgnoreCase)
            If kind = "Part" Then
                parts.Add("part", New PartEntry With {.Session = session, .Name = modelName, .FilePath = modelPath, .Count = 1})
            Else
                Walk(session.RootOccurrence, s, parts, r.Skipped)
                If parts.Count = 0 Then
                    r.Message = If(r.Skipped.Count > 0, "All parts are suppressed or hidden - nothing was exported.", "The assembly has no parts.")
                    Return r
                End If
            End If
            r.Parts = parts.Count

            Dim used As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim i = 0
            For Each p In parts.Values
                i += 1
                Dim base = If(p.FilePath <> "", SafeName(Path.GetFileNameWithoutExtension(p.FilePath)), SafeName(p.Name))
                Dim n = 0
                used.TryGetValue(base, n)
                used(base) = n + 1
                If n > 0 Then base &= "_" & (n + 1)
                report?.Invoke(base, i, parts.Count)
                Plugin.Log("  " & base & " (" & p.Count & "x)  " & If(p.FilePath = "", "(no file)", p.FilePath))
                Dim jobs As New List(Of String)
                If s.Stl Then jobs.Add(".stl")
                If s.Step Then jobs.Add(".stp")
                For Each ext In jobs
                    Dim target = Path.Combine(s.LastFolder, base & ext)
                    If File.Exists(target) AndAlso Not s.Overwrite Then
                        r.Existing += 1
                        Continue For
                    End If
                    Try
                        If ext = ".stl" Then
                            ExportStl(p.Session, target, s.UseAlibreStlSettings)
                        Else
                            ExportStep(p.Session, target, s.StepVersion)
                        End If
                        If Not File.Exists(target) Then Throw New IOException("no file was written")
                        r.Exported += 1
                    Catch ex As Exception
                        r.Errors.Add(base & ext & ": " & ex.Message)
                        Plugin.Log("Export of " & base & ext & " failed: " & ex.ToString())
                    End Try
                Next
            Next
            Plugin.Log(String.Format("{0} '{1}': {2} files from {3} parts to {4}, {5} existing, {6} skipped, {7} errors",
                                     kind, modelName, r.Exported, r.Parts, s.LastFolder, r.Existing, r.Skipped.Count, r.Errors.Count))
            Return r
        End Function

        Private Sub ExportStl(ds As Object, target As String, useAlibreSettings As Boolean)
            If useAlibreSettings Then
                Try
                    ds.ExportSTL2(target)
                    Return
                Catch
                End Try
            End If
            ds.ExportSTL(target)
        End Sub

        Private Sub ExportStep(ds As Object, target As String, version As String)
            Select Case version
                Case "STEP AP242" : ds.ExportAP242(target)
                Case "STEP AP203" : ds.ExportAP203(target)
                Case Else : ds.ExportAP214(target)
            End Select
        End Sub

        ''' <summary>"Part", "Assembly", "Drawing" or "".</summary>
        Public Function KindOf(session As Object) As String
            Try
                If session.RootOccurrence IsNot Nothing Then Return "Assembly"
            Catch
            End Try
            Try
                Dim sheets = session.Sheets
                If sheets IsNot Nothing Then Return "Drawing"
            Catch
            End Try
            Return "Part"
        End Function

        Private Sub Walk(occ As Object, s As Settings, parts As Dictionary(Of String, PartEntry), skipped As List(Of String))
            For Each child In Items(Function() occ.Occurrences)
                Dim name = Str(Function() child.Name, "?")
                Dim suppressed = Bool(Function() child.IsSuppressed)
                Dim hidden = Bool(Function() child.IsHidden)
                If (s.SkipSuppressed AndAlso suppressed) OrElse (s.SkipHidden AndAlso hidden) Then
                    skipped.Add(name)
                    Continue For
                End If
                Dim kids = Items(Function() child.Occurrences)
                If kids.Count > 0 Then
                    If s.Recursive Then Walk(child, s, parts, skipped)
                    Continue For
                End If
                Dim ds As Object = Nothing
                Try
                    ds = child.DesignSession
                Catch
                End Try
                If ds Is Nothing Then Continue For
                Dim fp = Str(Function() ds.FilePath, "")
                Dim key = If(fp <> "", fp, "virtual:" & Regex.Replace(name, "<\d+>$", ""))
                Dim e As PartEntry = Nothing
                If parts.TryGetValue(key, e) Then
                    e.Count += 1
                Else
                    parts.Add(key, New PartEntry With {.Session = ds, .Name = name, .FilePath = fp, .Count = 1})
                End If
            Next
        End Sub

        Public Function SafeName(n As String) As String
            n = Regex.Replace(If(n, ""), "<\d+>$", "")
            n = Regex.Replace(n, "[\\/:*?""<>|]", "_").Trim()
            Return If(n = "", "Part", n)
        End Function

        ' ---- late-binding helpers (COM collections can be 0- or 1-based)

        Private Function Items(getter As Func(Of Object)) As List(Of Object)
            Dim res As New List(Of Object)
            Dim col As Object = Nothing
            Try
                col = getter()
            Catch
                Return res
            End Try
            If col Is Nothing Then Return res
            Try
                For Each it In col
                    res.Add(it)
                Next
                Return res
            Catch
                res.Clear()
            End Try
            Dim cnt = 0
            Try
                cnt = CInt(col.Count)
            Catch
                Return res
            End Try
            For Each first In {0, 1}
                Try
                    For k = first To first + cnt - 1
                        res.Add(col.Item(k))
                    Next
                    Return res
                Catch
                    res.Clear()
                End Try
            Next
            Return res
        End Function

        Public Function Str(getter As Func(Of Object), def As String) As String
            Try
                Dim v = getter()
                Return If(v Is Nothing, def, CStr(v))
            Catch
                Return def
            End Try
        End Function

        Private Function Bool(getter As Func(Of Object)) As Boolean
            Try
                Return CBool(getter())
            Catch
                Return False
            End Try
        End Function

    End Module

End Namespace
