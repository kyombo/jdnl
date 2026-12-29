Imports System.Drawing.Drawing2D

Public Module UI
    ' ---------- Colour palette used across the whole application ----------
    Public Navy As Color = Color.FromArgb(28, 32, 34)
    Public Slate As Color = Color.FromArgb(45, 51, 54)
    Public Accent As Color = Color.FromArgb(4, 120, 87)
    Public AccentDark As Color = Color.FromArgb(6, 95, 70)
    Public AccentSoft As Color = Color.FromArgb(209, 250, 229)
    Public AccentText As Color = Color.White
    Public ReadOnly AppBack As Color = Color.FromArgb(249, 250, 251)
    Public ReadOnly TextDark As Color = Color.FromArgb(17, 24, 39)
    Public ReadOnly TextMuted As Color = Color.FromArgb(75, 85, 99)
    Public ReadOnly Danger As Color = Color.FromArgb(220, 38, 38)
    Public ReadOnly Good As Color = Color.FromArgb(22, 163, 74)
    Public ReadOnly Line As Color = Color.FromArgb(226, 232, 240)

    Private Function Mix(a As Color, b As Color, t As Double) As Color
        Dim ar As Integer = a.R, ag As Integer = a.G, ab As Integer = a.B
        Dim br As Integer = b.R, bg As Integer = b.G, bb As Integer = b.B
        Return Color.FromArgb(CInt(ar + (br - ar) * t), CInt(ag + (bg - ag) * t), CInt(ab + (bb - ab) * t))
    End Function

    ' Makes the whole app follow one colour (the light colour chosen on the login screen)
    Public Sub SetTheme(c As Color)
        Dim lum As Double = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0
        Accent = c
        AccentDark = Mix(c, Color.Black, 0.22)
        AccentSoft = Mix(c, Color.White, 0.82)
        AccentText = If(lum > 0.6, Color.FromArgb(17, 24, 39), Color.White)
        Navy = Mix(Color.FromArgb(18, 20, 22), c, 0.09)
        Slate = Mix(Color.FromArgb(18, 20, 22), c, 0.17)
    End Sub

    ' Gives a dialog the app colours, a clean font and a gradient title banner (added when the window loads)
    Public Sub StyleForm(f As Form, Optional subtitle As String = "")
        f.BackColor = AppBack
        f.Font = New Font("Segoe UI", 9.0F)
        f.ForeColor = TextDark
        AddHandler f.Load, Sub(s As Object, e As EventArgs)
                               Tint(f)
                               Dim shift As Integer = Tidy(f)
                               Dim low As Integer = 0
                               For Each c As Control In f.Controls
                                   low = Math.Max(low, c.Bottom)
                               Next
                               f.ClientSize = New Size(f.ClientSize.Width, Math.Max(f.ClientSize.Height + shift, low + 10))
                               AddHeader(f, subtitle)
                           End Sub
    End Sub

    ' Dark, readable text and one accent colour on every Guna control
    Public Sub Tint(parent As Control)
        For Each c As Control In parent.Controls
            If TypeOf c Is Guna2ComboBox Then
                Dim cb = DirectCast(c, Guna2ComboBox)
                cb.ForeColor = TextDark
                cb.FocusedState.BorderColor = Accent
                cb.HoverState.BorderColor = Accent
            ElseIf TypeOf c Is Guna2NumericUpDown Then
                Dim n = DirectCast(c, Guna2NumericUpDown)
                n.ForeColor = TextDark
                n.UpDownButtonFillColor = Accent
                n.UpDownButtonForeColor = AccentText
            ElseIf TypeOf c Is Guna2CheckBox Then
                Dim ck = DirectCast(c, Guna2CheckBox)
                ck.CheckedState.FillColor = Accent
                ck.CheckedState.BorderColor = Accent
            Else
                Tint(c)
            End If
        Next
    End Sub

    ' Pushes rows down wherever a control would cover the one above it. Returns how far it moved.
    Private Function Tidy(parent As Control) As Integer
        Dim items As New List(Of Control)
        For Each c As Control In parent.Controls
            If TypeOf c Is TabControl Then
                Dim tc = DirectCast(c, TabControl)
                Dim over As Integer = 0
                For Each page As TabPage In tc.TabPages
                    Tidy(page)
                    For Each child As Control In page.Controls
                        over = Math.Max(over, child.Bottom + 8 - tc.DisplayRectangle.Height)
                    Next
                Next
                tc.Height += over
            End If
            If c.Dock = DockStyle.None Then items.Add(c)
        Next
        items.Sort(Function(a, b) a.Top.CompareTo(b.Top))
        Dim placed As New List(Of Control)
        Dim shift As Integer = 0
        Dim i As Integer = 0
        While i < items.Count
            Dim j As Integer = i
            While j < items.Count AndAlso items(j).Top - items(i).Top <= 8
                j += 1
            End While
            For k As Integer = i To j - 1
                For Each p As Control In placed
                    If items(k).Left < p.Right AndAlso items(k).Right > p.Left Then shift = Math.Max(shift, p.Bottom + 4 - items(k).Top)
                Next
            Next
            For k As Integer = i To j - 1
                items(k).Top += shift
                placed.Add(items(k))
            Next
            i = j
        End While
        Return shift
    End Function

    Private Sub AddHeader(f As Form, subtitle As String)
        Dim h As Integer = 66
        f.ClientSize = New Size(f.ClientSize.Width, f.ClientSize.Height + h)
        For Each c As Control In f.Controls
            If c.Dock = DockStyle.None Then c.Top += h
        Next
        Dim p As New Panel()
        p.Dock = DockStyle.Top
        p.Height = h
        p.Tag = New String() {f.Text, subtitle}
        AddHandler p.Paint, AddressOf PaintHeader
        f.Controls.Add(p)
    End Sub

    Private Sub PaintHeader(sender As Object, e As PaintEventArgs)
        Dim p As Panel = DirectCast(sender, Panel)
        Dim t() As String = DirectCast(p.Tag, String())
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using br As New LinearGradientBrush(p.ClientRectangle, Navy, Navy, 0.0F)
            e.Graphics.FillRectangle(br, p.ClientRectangle)
        End Using
        Using soft As New SolidBrush(Color.FromArgb(26, 255, 255, 255))
            e.Graphics.FillEllipse(soft, p.Width - 150, -60, 200, 200)
        End Using
        Using badge As New SolidBrush(Color.White)
            e.Graphics.FillEllipse(badge, 18, 15, 36, 36)
        End Using
        Using fw As New Font("Segoe UI", 13.0F, FontStyle.Bold)
            Using ab As New SolidBrush(Accent)
                Dim sf As New StringFormat()
                sf.Alignment = StringAlignment.Center
                sf.LineAlignment = StringAlignment.Center
                e.Graphics.DrawString("W", fw, ab, New RectangleF(18, 15, 36, 36), sf)
            End Using
        End Using
        Using ft As New Font("Segoe UI", 13.0F, FontStyle.Bold)
            e.Graphics.DrawString(t(0), ft, Brushes.White, 66, 11)
        End Using
        If t(1) <> "" Then
            Using fs As New Font("Segoe UI", 8.5F)
                Using sb As New SolidBrush(Color.FromArgb(209, 213, 219))
                    e.Graphics.DrawString(t(1), fs, sb, 68, 38)
                End Using
            End Using
        End If
    End Sub

    ' Rounded corners for buttons and cards
    Public Sub Round(c As Control, radius As Integer)
        Dim apply As EventHandler = Sub(s As Object, e As EventArgs)
                                        Dim d As Integer = radius * 2
                                        Using gp As New GraphicsPath()
                                            gp.AddArc(0, 0, d, d, 180, 90)
                                            gp.AddArc(c.Width - d, 0, d, d, 270, 90)
                                            gp.AddArc(c.Width - d, c.Height - d, d, d, 0, 90)
                                            gp.AddArc(0, c.Height - d, d, d, 90, 90)
                                            gp.CloseFigure()
                                            c.Region = New Region(gp)
                                        End Using
                                    End Sub
        AddHandler c.Resize, apply
        apply(c, EventArgs.Empty)
    End Sub

    Public Sub StyleButton(b As Guna2Button, primary As Boolean)
        b.Cursor = Cursors.Hand
        b.BorderRadius = 6
        b.Font = New Font("Segoe UI", b.Font.Size, FontStyle.Bold)
        If primary Then
            b.FillColor = Accent
            b.ForeColor = AccentText
            b.HoverState.FillColor = AccentDark
        Else
            b.FillColor = Color.White
            b.ForeColor = TextDark
            b.BorderThickness = 1
            b.BorderColor = Color.FromArgb(209, 213, 219)
            b.HoverState.FillColor = Color.FromArgb(243, 244, 246)
        End If
    End Sub

    Public Function NewText() As Guna2TextBox
        Dim t As New Guna2TextBox()
        t.BorderRadius = 6
        t.Height = 28
        t.Font = New Font("Segoe UI", 9.0F)
        t.ForeColor = TextDark
        t.BorderColor = Color.FromArgb(209, 213, 219)
        t.FocusedState.BorderColor = Accent
        t.HoverState.BorderColor = Accent
        Return t
    End Function

    Public Sub StyleGrid(g As DataGridView)
        g.BorderStyle = BorderStyle.None
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.GridColor = Line
        g.BackgroundColor = Color.White
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 42
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        g.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted
        g.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        g.ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 0, 0)
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252)
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted
        g.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F)
        g.DefaultCellStyle.ForeColor = TextDark
        g.DefaultCellStyle.Padding = New Padding(8, 0, 0, 0)
        g.DefaultCellStyle.SelectionBackColor = AccentSoft
        g.DefaultCellStyle.SelectionForeColor = TextDark
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253)
        g.RowTemplate.Height = 40
    End Sub

    Public Function AddLabel(parent As Control, text As String, left As Integer, top As Integer, Optional width As Integer = 100) As Label
        Dim l As New Label()
        l.AutoSize = False
        l.Text = text
        l.Left = left
        l.Top = top
        l.Width = width
        parent.Controls.Add(l)
        Return l
    End Function

    Public Function AddField(parent As Control, caption As String, top As Integer, Optional isPassword As Boolean = False, Optional left As Integer = 120, Optional width As Integer = 300) As Guna2TextBox
        AddLabel(parent, caption, 15, top + 3, left - 20)
        Dim t As Guna2TextBox = UI.NewText()
        t.Left = left
        t.Top = top
        t.Width = width
        t.UseSystemPasswordChar = isPassword
        parent.Controls.Add(t)
        Return t
    End Function

    Public Function AddButton(parent As Control, caption As String, left As Integer, top As Integer, width As Integer, handler As EventHandler) As Guna2Button
        Dim b As New Guna2Button()
        b.Text = caption
        b.Left = left
        b.Top = top
        b.Width = width
        b.Height = 30
        Dim c As String = caption.Trim().ToLower()
        Dim prim As Boolean = (c.StartsWith("save") OrElse c.StartsWith("add") OrElse c = "ok" OrElse c.StartsWith("update") OrElse c = "login" OrElse c = "sign in")
        StyleButton(b, prim)
        AddHandler b.Click, handler
        parent.Controls.Add(b)
        Return b
    End Function

    Public Function NewGrid(parent As Control, left As Integer, top As Integer, width As Integer, height As Integer) As DataGridView
        Dim g As New Guna2DataGridView()
        g.Left = left
        g.Top = top
        g.Width = width
        g.Height = height
        g.ReadOnly = True
        g.AllowUserToAddRows = False
        g.AllowUserToDeleteRows = False
        g.RowHeadersVisible = False
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        g.MultiSelect = False
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        StyleGrid(g)
        parent.Controls.Add(g)
        Return g
    End Function

    Public Sub ShowInfo(msg As String)
        MessageBox.Show(msg, "Web Studio", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub ShowError(msg As String)
        MessageBox.Show(msg, "Web Studio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub ShowDbError(ex As Exception)
        Dim trace As String = ""
        If ex.StackTrace IsNot Nothing Then
            Dim lines() As String = ex.StackTrace.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            For i As Integer = 0 To Math.Min(2, lines.Length - 1)
                trace &= vbCrLf & lines(i).Trim()
            Next
        End If
        ShowError("Database error: " & ex.Message & vbCrLf & trace)
    End Sub

    Public Function Confirm(msg As String) As Boolean
        Return MessageBox.Show(msg, "Web Studio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function
End Module