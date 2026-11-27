' KOCH Export Parts - export dialog and progress window
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Namespace KochExportParts

    Friend Class ProgressForm
        Inherits Form

        Private ReadOnly _label As New Label With {.Location = New Point(16, 14), .Size = New Size(348, 20), .AutoEllipsis = True}
        Private ReadOnly _bar As New ProgressBar With {.Location = New Point(16, 40), .Size = New Size(348, 16)}

        Public Sub New()
            Text = Plugin.Title
            FormBorderStyle = FormBorderStyle.FixedDialog
            ControlBox = False : ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Font = New Font("Segoe UI", 9.0F)
            ClientSize = New Size(380, 72)
            _label.Text = "Preparing…"
            Controls.Add(_label)
            Controls.Add(_bar)
        End Sub

        Protected Overrides Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If Owner Is Nothing Then CenterToScreen()
        End Sub

        Public Sub Report(name As String, index As Integer, total As Integer)
            _label.Text = String.Format("Exporting {0} of {1}: {2}", index, total, name)
            _bar.Maximum = Math.Max(1, total)
            _bar.Value = Math.Min(index, _bar.Maximum)
            Application.DoEvents()
        End Sub
    End Class

    Friend Class ExportForm
        Inherits Form

        Private ReadOnly _s As Settings
        Private ReadOnly _modelPath As String
        Private ReadOnly _folder As New TextBox
        Private ReadOnly _modeLast As New RadioButton With {.Text = "The last used folder", .AutoSize = True}
        Private ReadOnly _modeAsm As New RadioButton With {.Text = "An ""Export"" folder next to the assembly", .AutoSize = True}
        Private ReadOnly _stl As New CheckBox With {.Text = "STL", .AutoSize = True}
        Private ReadOnly _stlQuality As New CheckBox With {.Text = "Use my STL export settings from Alibre (mesh quality)", .AutoSize = True}
        Private ReadOnly _step As New CheckBox With {.Text = "STEP", .AutoSize = True}
        Private ReadOnly _stepVer As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 120}
        Private ReadOnly _sub As New CheckBox With {.Text = "Include parts in sub-assemblies", .AutoSize = True}
        Private ReadOnly _supp As New CheckBox With {.Text = "Skip suppressed parts", .AutoSize = True}
        Private ReadOnly _hidden As New CheckBox With {.Text = "Skip hidden parts", .AutoSize = True}
        Private ReadOnly _over As New CheckBox With {.Text = "Overwrite existing files", .AutoSize = True}

        Private Shared ReadOnly Accent As Color = Color.FromArgb(&H18, &H5F, &HA5)

        Public Sub New(s As Settings, modelName As String, modelPath As String, kind As String)
            _s = s
            _modelPath = modelPath
            Text = "Export Parts"
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False : MinimizeBox = False : ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.0F)
            ClientSize = New Size(560, 560)

            Controls.Add(New Label With {.Text = "Export Parts", .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
                                         .Location = New Point(18, 16), .AutoSize = True})
            Controls.Add(New Label With {.Text = If(kind = "Part", "Part: ", "Assembly: ") & modelName, .ForeColor = Color.DimGray,
                                         .Location = New Point(20, 46), .Size = New Size(300, 18), .AutoEllipsis = True})
            Credits()

            Dim y = 84
            Section("Folder", y) : y += 26
            _folder.Location = New Point(20, y) : _folder.Size = New Size(430, 24) : _folder.Text = SuggestedFolder()
            Controls.Add(_folder)
            Dim browse = Btn("Browse…", 458, y - 1, 82)
            AddHandler browse.Click, Sub()
                                         Using dlg As New FolderBrowserDialog With {.Description = "Where should the files be saved?", .ShowNewFolderButton = True}
                                             If Directory.Exists(_folder.Text) Then dlg.SelectedPath = _folder.Text
                                             If dlg.ShowDialog(Me) = DialogResult.OK Then _folder.Text = dlg.SelectedPath
                                         End Using
                                     End Sub
            y += 32
            Controls.Add(New Label With {.Text = "Suggest next time:", .Location = New Point(22, y + 2), .AutoSize = True})
            _modeLast.Location = New Point(150, y) : Controls.Add(_modeLast)
            _modeAsm.Location = New Point(150, y + 22) : Controls.Add(_modeAsm)
            AddHandler _modeAsm.CheckedChanged, Sub()
                                                    If _modeAsm.Checked AndAlso _modelPath <> "" Then _folder.Text = AsmFolder()
                                                End Sub
            y += 56

            Section("Formats", y) : y += 26
            _stl.Location = New Point(22, y) : Controls.Add(_stl)
            _stlQuality.Location = New Point(100, y) : Controls.Add(_stlQuality)
            y += 28
            _step.Location = New Point(22, y) : Controls.Add(_step)
            _stepVer.Items.AddRange(Settings.StepVersions)
            _stepVer.Location = New Point(100, y - 2) : Controls.Add(_stepVer)
            AddHandler _stl.CheckedChanged, Sub() _stlQuality.Enabled = _stl.Checked
            AddHandler _step.CheckedChanged, Sub() _stepVer.Enabled = _step.Checked
            y += 40

            Section("Parts", y) : y += 26
            For Each cb In {_sub, _supp, _hidden, _over}
                cb.Location = New Point(22, y) : Controls.Add(cb) : y += 26
            Next
            If kind = "Part" Then _sub.Enabled = False : _supp.Enabled = False : _hidden.Enabled = False

            _modeLast.Checked = (s.FolderMode <> Settings.ModeAssembly)
            _modeAsm.Checked = (s.FolderMode = Settings.ModeAssembly)
            _modeAsm.Enabled = (modelPath <> "")
            If modelPath = "" Then
                _modeAsm.Text &= "  (not for vault files)"
                Dim t As New ToolTip()
                t.SetToolTip(_modeAsm, "Alibre has no Windows folder for this assembly - e.g. it was opened from the PDM vault.")
            End If
            _stl.Checked = s.Stl
            _stlQuality.Checked = s.UseAlibreStlSettings
            _stlQuality.Enabled = s.Stl
            _step.Checked = s.Step
            _stepVer.SelectedItem = s.StepVersion
            _stepVer.Enabled = s.Step
            _sub.Checked = s.Recursive
            _supp.Checked = s.SkipSuppressed
            _hidden.Checked = s.SkipHidden
            _over.Checked = s.Overwrite

            ClientSize = New Size(ClientSize.Width, y + 60)
            Dim ok = Btn("Export", 372, ClientSize.Height - 44, 80)
            Dim cancel = Btn("Cancel", 460, ClientSize.Height - 44, 80)
            cancel.DialogResult = DialogResult.Cancel
            AddHandler ok.Click, AddressOf OnOk
            AcceptButton = ok : CancelButton = cancel
        End Sub

        Private Function AsmFolder() As String
            Return Path.Combine(Path.GetDirectoryName(_modelPath), "Export")
        End Function

        Private Function SuggestedFolder() As String
            If _s.FolderMode = Settings.ModeAssembly AndAlso _modelPath <> "" Then Return AsmFolder()
            If _s.LastFolder <> "" Then Return _s.LastFolder
            If _modelPath <> "" Then Return AsmFolder()
            Return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        End Function

        Private Sub OnOk(sender As Object, e As EventArgs)
            Dim f = _folder.Text.Trim()
            If f = "" Then
                MessageBox.Show(Me, "Choose a folder.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not _stl.Checked AndAlso Not _step.Checked Then
                MessageBox.Show(Me, "Select at least one of STL or STEP.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            _s.LastFolder = f
            _s.FolderMode = If(_modeAsm.Checked, Settings.ModeAssembly, Settings.ModeLast)
            _s.Stl = _stl.Checked
            _s.UseAlibreStlSettings = _stlQuality.Checked
            _s.Step = _step.Checked
            _s.StepVersion = CStr(_stepVer.SelectedItem)
            _s.Recursive = _sub.Checked
            _s.SkipSuppressed = _supp.Checked
            _s.SkipHidden = _hidden.Checked
            _s.Overwrite = _over.Checked
            DialogResult = DialogResult.OK
        End Sub

        Private Sub Section(text As String, y As Integer)
            Controls.Add(New Label With {.Text = text, .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold), .ForeColor = Accent,
                                         .Location = New Point(18, y), .AutoSize = True})
        End Sub

        Private Function Btn(text As String, x As Integer, y As Integer, w As Integer) As Button
            Dim b As New Button With {.Text = text, .Location = New Point(x, y), .Size = New Size(w, 28), .FlatStyle = FlatStyle.System}
            Controls.Add(b)
            Return b
        End Function

        ''' <summary>KOCH Engineering / Henrik J. Koch (LinkedIn) / Denmark © 2026 - top right, centred.</summary>
        Private Sub Credits()
            Const bw = 200
            Dim bx = ClientSize.Width - 16 - bw
            Dim by = 10
            Dim tip As New ToolTip()
            Dim openLinkedIn As Action = Sub()
                                             Try
                                                 Diagnostics.Process.Start("https://www.linkedin.com/in/henrikjkoch/")
                                             Catch
                                             End Try
                                         End Sub
            For Each ln In {"KOCH Engineering", "Henrik J. Koch", "Denmark © 2026"}
                Dim bold = (ln = "KOCH Engineering")
                Dim f = If(bold, New Font("Segoe UI", 9.0F, FontStyle.Bold), New Font("Segoe UI", 8.25F))
                Dim h = TextRenderer.MeasureText(ln, f).Height
                Dim lk As New LinkLabel With {.Text = ln, .Font = f, .AutoSize = False, .TextAlign = ContentAlignment.MiddleCenter,
                                              .Location = New Point(bx, by), .Size = New Size(bw, h), .LinkBehavior = LinkBehavior.HoverUnderline,
                                              .LinkColor = If(bold, Color.FromArgb(&H33, &H33, &H33), Accent), .ActiveLinkColor = Accent,
                                              .ForeColor = Color.Gray}
                If ln = "Denmark © 2026" Then
                    lk.LinkArea = New LinkArea(0, 0)
                Else
                    AddHandler lk.LinkClicked, Sub() openLinkedIn()
                    tip.SetToolTip(lk, "KOCH Engineering · Henrik J. Koch · Denmark – version " & Plugin.Version)
                End If
                If ln = "Henrik J. Koch" Then
                    Dim tw = TextRenderer.MeasureText(ln, f).Width
                    Dim pic As New PictureBox With {.Size = New Size(17, 14), .Cursor = Cursors.Hand, .SizeMode = PictureBoxSizeMode.Zoom,
                                                    .Location = New Point(bx + (bw + tw) \ 2 + 2, by + (h - 14) \ 2 - 2)}
                    Try
                        Dim li = Path.Combine(Plugin.AddOnFolder, "linkedin.png")
                        If File.Exists(li) Then
                            Using src = Image.FromFile(li)
                                pic.Image = New Bitmap(src)
                            End Using
                        End If
                    Catch
                    End Try
                    AddHandler pic.Click, Sub() openLinkedIn()
                    tip.SetToolTip(pic, "Open LinkedIn")
                    If pic.Image IsNot Nothing Then Controls.Add(pic)
                End If
                Controls.Add(lk)
                by += h + 4
            Next
        End Sub
    End Class

End Namespace
