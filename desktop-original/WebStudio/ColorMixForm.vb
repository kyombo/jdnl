Imports System.Drawing.Drawing2D

Public Class ColorMixForm
    Inherits Form

    Private txtHex(2) As Guna2TextBox
    Private swatch(2) As Panel
    Private pnlPreview As Panel
    Private lblWarn As Label
    Public ResultTheme As String = ""

    ' startTheme = the theme chosen before, so mixing starts from its colours
    Public Sub New(startTheme As String)
        Me.Text = "Mix Colours"
        Me.ClientSize = New Size(470, 520)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        UI.StyleForm(Me, "Choose a background, a text colour and an accent. The whole site is mixed from them.")

        Dim a As String = "", hdr As String = "", bg As String = "", ink As String = "", card As String = ""
        If SiteGenerator.IsMixTheme(startTheme) Then
            SiteGenerator.SplitMix(startTheme, bg, ink, a)
        Else
            SiteGenerator.ThemePalette(startTheme, a, hdr, bg, ink, card)
        End If
        Dim start() As String = {bg, ink, a}
        Dim names() As String = {"Background:", "Text:", "Accent:"}
        For i As Integer = 0 To 2
            Dim k As Integer = i
            Dim top As Integer = 20 + i * 40
            txtHex(i) = UI.AddField(Me, names(i), top, False, 110, 110)
            txtHex(i).Text = start(i)
            AddHandler txtHex(i).TextChanged, AddressOf OnHexChanged
            swatch(i) = New Panel()
            swatch(i).BorderStyle = BorderStyle.FixedSingle
            swatch(i).SetBounds(235, top, 36, 28)
            Me.Controls.Add(swatch(i))
            UI.AddButton(Me, "Pick...", 282, top - 1, 80, New EventHandler(Sub(s As Object, e As EventArgs) PickColor(k)))
        Next

        UI.AddLabel(Me, "Presets:", 15, 150, 80)
        UI.AddButton(Me, "Cream + Orange", 110, 146, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#f5f1e8", "#111111", "#d4541e")))
        UI.AddButton(Me, "Navy + Pink", 228, 146, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#0b1b3f", "#ffffff", "#ff2d8a")))
        UI.AddButton(Me, "Charcoal + Blue", 346, 146, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#1a1a1a", "#e8dfcb", "#2f6bff")))
        UI.AddButton(Me, "Black + Gold", 110, 184, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#0a0a0a", "#f2ede4", "#c9a227")))
        UI.AddButton(Me, "White + Teal", 228, 184, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#ffffff", "#17212b", "#0f9d9a")))
        UI.AddButton(Me, "Sand + Forest", 346, 184, 110, New EventHandler(Sub(s As Object, e As EventArgs) SetPreset("#efe6d2", "#1e2a1e", "#3d7a3d")))

        pnlPreview = New Panel()
        pnlPreview.SetBounds(20, 232, 430, 170)
        pnlPreview.BorderStyle = BorderStyle.FixedSingle
        AddHandler pnlPreview.Paint, AddressOf OnPaintPreview
        Me.Controls.Add(pnlPreview)

        lblWarn = New Label()
        lblWarn.ForeColor = UI.Danger
        lblWarn.SetBounds(20, 410, 430, 36)
        Me.Controls.Add(lblWarn)

        Dim ok As Guna2Button = UI.AddButton(Me, "OK", 240, 466, 100, AddressOf OnOk)
        Dim c As Guna2Button = UI.AddButton(Me, "Cancel", 350, 466, 100, AddressOf OnCancel)
        Me.AcceptButton = ok
        Me.CancelButton = c
        RefreshAll()
    End Sub

    ' Accepts #rrggbb or rrggbb, returns "" when it is not a colour
    Private Function NormHex(s As String) As String
        s = s.Trim()
        If Not s.StartsWith("#") Then s = "#" & s
        If System.Text.RegularExpressions.Regex.IsMatch(s, "^#[0-9a-fA-F]{6}$") Then Return s.ToLower()
        Return ""
    End Function

    Private Sub SetPreset(b As String, t As String, a As String)
        txtHex(0).Text = b
        txtHex(1).Text = t
        txtHex(2).Text = a
    End Sub

    Private Sub PickColor(i As Integer)
        Using dlg As New ColorDialog()
            dlg.FullOpen = True
            Dim h As String = NormHex(txtHex(i).Text)
            If h <> "" Then dlg.Color = ColorTranslator.FromHtml(h)
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                txtHex(i).Text = "#" & dlg.Color.R.ToString("x2") & dlg.Color.G.ToString("x2") & dlg.Color.B.ToString("x2")
            End If
        End Using
    End Sub

    Private Sub OnHexChanged(sender As Object, e As EventArgs)
        RefreshAll()
    End Sub

    Private Sub RefreshAll()
        Dim h(2) As String
        Dim allOk As Boolean = True
        For i As Integer = 0 To 2
            h(i) = NormHex(txtHex(i).Text)
            If h(i) = "" Then
                allOk = False
                swatch(i).BackColor = Color.White
            Else
                swatch(i).BackColor = ColorTranslator.FromHtml(h(i))
            End If
        Next
        lblWarn.Text = ""
        If allOk Then
            If SiteGenerator.Contrast(h(0), h(1)) < 4 Then
                lblWarn.Text = "Text and background are too close, so the text will be changed to black or white to stay readable."
            ElseIf SiteGenerator.Contrast(h(0), h(2)) < 1.5 Then
                lblWarn.Text = "The accent is very close to the background and may be hard to see."
            End If
        Else
            lblWarn.Text = "Type each colour like #d4541e, or use Pick."
        End If
        pnlPreview.Invalidate()
    End Sub

    Private Sub OnPaintPreview(sender As Object, e As PaintEventArgs)
        Dim h(2) As String
        For i As Integer = 0 To 2
            h(i) = NormHex(txtHex(i).Text)
            If h(i) = "" Then Return
        Next
        Dim a As String = "", hdr As String = "", bg As String = "", ink As String = "", card As String = ""
        SiteGenerator.ThemePalette(SiteGenerator.MixTheme(h(0), h(1), h(2)), a, hdr, bg, ink, card)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim w As Integer = pnlPreview.ClientSize.Width
        Using br As New SolidBrush(ColorTranslator.FromHtml(bg))
            g.FillRectangle(br, 0, 0, w, pnlPreview.ClientSize.Height)
        End Using
        Using br As New SolidBrush(ColorTranslator.FromHtml(hdr))
            g.FillRectangle(br, 0, 0, w, 34)
        End Using
        Using f As New Font("Segoe UI", 10.0F, FontStyle.Bold), br As New SolidBrush(Color.White)
            g.DrawString("Your Site Name", f, br, 12, 8)
        End Using
        Using f As New Font("Segoe UI", 15.0F, FontStyle.Bold), br As New SolidBrush(ColorTranslator.FromHtml(ink))
            g.DrawString("A headline in your colours", f, br, 12, 46)
        End Using
        Using f As New Font("Segoe UI", 9.0F), br As New SolidBrush(ColorTranslator.FromHtml(ink))
            g.DrawString("This is how normal text will look on the page.", f, br, 14, 80)
        End Using
        Using br As New SolidBrush(ColorTranslator.FromHtml(a))
            g.FillRectangle(br, 14, 108, 110, 30)
        End Using
        Dim btnText As Brush = Brushes.White
        If SiteGenerator.RelLum(a) > 0.5 Then btnText = Brushes.Black
        Using f As New Font("Segoe UI", 9.0F, FontStyle.Bold)
            g.DrawString("Order now", f, btnText, 32, 114)
        End Using
        Using br As New SolidBrush(ColorTranslator.FromHtml(card)), pn As New Pen(ColorTranslator.FromHtml(a))
            g.FillRectangle(br, 250, 52, 160, 94)
            g.DrawRectangle(pn, 250, 52, 160, 94)
        End Using
        Using f As New Font("Segoe UI", 9.0F, FontStyle.Bold), br As New SolidBrush(ColorTranslator.FromHtml(ink)), ab As New SolidBrush(ColorTranslator.FromHtml(a))
            g.DrawString("Card title", f, br, 262, 62)
            g.DrawString("UGX 150,000", f, ab, 262, 112)
        End Using
    End Sub

    Private Sub OnOk(sender As Object, e As EventArgs)
        Dim h(2) As String
        For i As Integer = 0 To 2
            h(i) = NormHex(txtHex(i).Text)
            If h(i) = "" Then
                lblWarn.Text = "Type each colour like #d4541e, or use Pick."
                Return
            End If
        Next
        ResultTheme = SiteGenerator.MixTheme(h(0), h(1), h(2))
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub OnCancel(sender As Object, e As EventArgs)
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class
