Imports System.Drawing.Drawing2D

' Login screen: a dark room with a desk lamp. Pull the cord to turn the light on and the sign-in card appears.
' Click a coloured dot to change the colour of the light (the card follows it), or the + dot to mix your own.
Public Class LoginForm
    Inherits Form

    Private txtUser As Guna2TextBox
    Private txtPass As Guna2TextBox
    Private chkShow As Guna2CheckBox
    Private chkRemember As Guna2CheckBox
    Private lblError As Label
    Private lblDb As Label
    Private lnkDb As Label
    Private lblBrand As Label
    Private btnLogin As Guna2Button
    Private card As Panel
    Private lockTimer As Timer
    Private fails As Integer = 0
    Private lockLeft As Integer = 0
    Private dragging As Boolean = False
    Private dragStart As Point
    Private formStart As Point

    ' ---- lamp scene ----
    Private Const HeadX As Integer = 235
    Private Const HeadY As Integer = 190
    Private Const CardTop As Integer = 52
    Private animTimer As Timer
    Private lightOn As Boolean = False
    Private level As Single = 0.0F
    Private target As Single = 0.0F
    Private pull As Single = 0.0F
    Private swingPhase As Single = 0.0F
    Private swingKick As Single = 0.0F
    Private Const BaseSwing As Single = 0.1F
    Private cordDrag As Boolean = False
    Private cordStartY As Integer
    Private cordMoved As Boolean = False
    Private flicker As Integer = 0
    Private cardOff As Integer = 26
    Private needFocus As Boolean = False
    Private rng As New Random()
    Private snd As System.Media.SoundPlayer
    Private lightColor As Color = Color.FromArgb(245, 165, 36)
    Private selDot As Integer = 0
    Private dots() As Color = New Color() {Color.FromArgb(245, 165, 36), Color.FromArgb(34, 211, 238), Color.FromArgb(34, 197, 94), Color.FromArgb(229, 231, 235), Color.FromArgb(236, 72, 153)}
    Private ReadOnly cardBack As Color = Color.FromArgb(22, 26, 28)

    Public Sub New()
        Me.Text = "Web Studio - Sign in"
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.ClientSize = New Size(880, 540)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(14, 17, 19)
        Me.Font = New Font("Segoe UI", 9.0F)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        AddHandler Me.Paint, AddressOf PaintScene
        Dim saved As Color = ThemeStore.SavedLight()
        If Not saved.IsEmpty Then
            lightColor = saved
            selDot = 5
            For i As Integer = 0 To 4
                If dots(i).ToArgb() = saved.ToArgb() Then selDot = i
            Next
        End If
        AddHandler Me.Shown, AddressOf OnShownForm
        AddHandler Me.MouseDown, AddressOf SceneDown
        AddHandler Me.MouseMove, AddressOf SceneMove
        AddHandler Me.MouseUp, AddressOf SceneUp
        AddHandler Me.KeyDown, AddressOf SceneKey

        ' ---------- close button ----------
        Dim x As New Label()
        x.Text = "X"
        x.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        x.ForeColor = Color.FromArgb(140, 148, 150)
        x.BackColor = Color.Transparent
        x.TextAlign = ContentAlignment.MiddleCenter
        x.SetBounds(842, 8, 30, 28)
        x.Cursor = Cursors.Hand
        AddHandler x.Click, AddressOf OnCancel
        AddHandler x.MouseEnter, Sub(s As Object, ev As EventArgs) x.ForeColor = Color.FromArgb(248, 113, 113)
        AddHandler x.MouseLeave, Sub(s As Object, ev As EventArgs) x.ForeColor = Color.FromArgb(140, 148, 150)
        Me.Controls.Add(x)

        ' ---------- sign in card (hidden until the light is on) ----------
        card = New Panel()
        card.BackColor = cardBack
        card.SetBounds(520, CardTop + cardOff, 320, 436)
        card.Visible = False
        UI.Round(card, 16)
        AddHandler card.Paint, AddressOf PaintCard
        Me.Controls.Add(card)

        lblBrand = New Label()
        lblBrand.Text = "WEB STUDIO"
        lblBrand.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        lblBrand.SetBounds(28, 26, 200, 18)
        card.Controls.Add(lblBrand)

        Dim h As New Label()
        h.Text = "Welcome"
        h.Font = New Font("Georgia", 24.0F)
        h.ForeColor = Color.FromArgb(244, 245, 246)
        h.SetBounds(24, 46, 272, 46)
        card.Controls.Add(h)

        Dim sub1 As New Label()
        sub1.Text = "Sign in to manage your websites."
        sub1.ForeColor = Color.FromArgb(140, 148, 150)
        sub1.SetBounds(28, 96, 264, 20)
        card.Controls.Add(sub1)

        SmallCaption("USERNAME", 28, 130)
        txtUser = DarkText("Enter username", 28, 150)
        AddHandler txtUser.TextChanged, AddressOf OnTyping

        SmallCaption("PASSWORD", 28, 194)
        txtPass = DarkText("Enter password", 28, 214)
        txtPass.UseSystemPasswordChar = True
        AddHandler txtPass.KeyUp, AddressOf OnPassKey
        AddHandler txtPass.TextChanged, AddressOf OnTyping

        chkRemember = New Guna2CheckBox()
        chkRemember.Text = "Remember me"
        chkRemember.ForeColor = Color.FromArgb(160, 168, 170)
        chkRemember.BackColor = cardBack
        chkRemember.SetBounds(28, 262, 130, 22)
        chkRemember.Checked = True
        chkRemember.UncheckedState.BorderColor = Color.FromArgb(90, 98, 100)
        chkRemember.UncheckedState.FillColor = cardBack
        card.Controls.Add(chkRemember)

        chkShow = New Guna2CheckBox()
        chkShow.Text = "Show password"
        chkShow.ForeColor = Color.FromArgb(160, 168, 170)
        chkShow.BackColor = cardBack
        chkShow.SetBounds(166, 262, 130, 22)
        chkShow.UncheckedState.BorderColor = Color.FromArgb(90, 98, 100)
        chkShow.UncheckedState.FillColor = cardBack
        AddHandler chkShow.CheckedChanged, AddressOf OnShowPass
        card.Controls.Add(chkShow)

        lblError = New Label()
        lblError.ForeColor = Color.FromArgb(248, 113, 113)
        lblError.SetBounds(28, 290, 264, 32)
        card.Controls.Add(lblError)

        btnLogin = New Guna2Button()
        btnLogin.Text = "Sign in"
        btnLogin.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnLogin.SetBounds(28, 330, 264, 44)
        btnLogin.BorderRadius = 8
        btnLogin.BackColor = cardBack
        btnLogin.Cursor = Cursors.Hand
        AddHandler btnLogin.Click, AddressOf OnLogin
        card.Controls.Add(btnLogin)

        lblDb = New Label()
        lblDb.Text = "Checking database..."
        lblDb.ForeColor = Color.FromArgb(140, 148, 150)
        lblDb.SetBounds(28, 396, 140, 20)
        card.Controls.Add(lblDb)

        lnkDb = New Label()
        lnkDb.Text = "Database settings"
        lnkDb.Cursor = Cursors.Hand
        lnkDb.TextAlign = ContentAlignment.MiddleRight
        lnkDb.SetBounds(160, 396, 132, 20)
        AddHandler lnkDb.Click, AddressOf OnSettings
        card.Controls.Add(lnkDb)

        lockTimer = New Timer()
        lockTimer.Interval = 1000
        AddHandler lockTimer.Tick, AddressOf OnLockTick

        animTimer = New Timer()
        animTimer.Interval = 25
        AddHandler animTimer.Tick, AddressOf OnAnimTick
        animTimer.Start()

        ApplyLight()

        If Db.LastUser <> "" Then txtUser.Text = Db.LastUser
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If animTimer IsNot Nothing Then animTimer.Dispose()
            If snd IsNot Nothing Then snd.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    ' ---------- building the card ----------
    Private Function DarkText(placeholder As String, left As Integer, top As Integer) As Guna2TextBox
        Dim t As New Guna2TextBox()
        t.Font = New Font("Segoe UI", 10.5F)
        t.BorderRadius = 8
        t.SetBounds(left, top, 264, 36)
        t.BackColor = cardBack
        t.FillColor = Color.FromArgb(14, 17, 19)
        t.ForeColor = Color.FromArgb(235, 237, 238)
        t.BorderColor = Color.FromArgb(52, 58, 60)
        t.PlaceholderText = placeholder
        t.PlaceholderForeColor = Color.FromArgb(105, 113, 115)
        card.Controls.Add(t)
        Return t
    End Function

    Private Sub SmallCaption(text As String, left As Integer, top As Integer)
        Dim l As New Label()
        l.Text = text
        l.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        l.ForeColor = Color.FromArgb(140, 148, 150)
        l.SetBounds(left, top, 200, 18)
        card.Controls.Add(l)
    End Sub

    ' The card, the button, the focus borders and the links all follow the colour of the light
    Private Sub ApplyLight()
        Dim c As Color = lightColor
        lblBrand.ForeColor = c
        lnkDb.ForeColor = c
        txtUser.FocusedState.BorderColor = c
        txtUser.HoverState.BorderColor = Blend(Color.FromArgb(52, 58, 60), c, 0.6F)
        txtPass.FocusedState.BorderColor = c
        txtPass.HoverState.BorderColor = Blend(Color.FromArgb(52, 58, 60), c, 0.6F)
        chkRemember.CheckedState.FillColor = c
        chkRemember.CheckedState.BorderColor = c
        chkShow.CheckedState.FillColor = c
        chkShow.CheckedState.BorderColor = c
        btnLogin.FillColor = c
        btnLogin.HoverState.FillColor = Blend(c, Color.White, 0.2F)
        If Lum(c) > 0.45 Then btnLogin.ForeColor = Color.FromArgb(20, 22, 24) Else btnLogin.ForeColor = Color.White
        card.Invalidate()
        Me.Invalidate()
    End Sub

    Private Function Blend(a As Color, b As Color, t As Single) As Color
        Dim ar As Integer = a.R, ag As Integer = a.G, ab As Integer = a.B
        Dim br As Integer = b.R, bg As Integer = b.G, bb As Integer = b.B
        Dim r As Integer = Math.Max(0, Math.Min(255, CInt(ar + (br - ar) * t)))
        Dim g As Integer = Math.Max(0, Math.Min(255, CInt(ag + (bg - ag) * t)))
        Dim bl As Integer = Math.Max(0, Math.Min(255, CInt(ab + (bb - ab) * t)))
        Return Color.FromArgb(r, g, bl)
    End Function

    Private Function Lum(c As Color) As Double
        Return SiteGenerator.RelLum("#" & c.R.ToString("x2") & c.G.ToString("x2") & c.B.ToString("x2"))
    End Function

    ' ---------- the lamp ----------
    ' Turns a point of the lamp head (tilted 35 degrees, opening faces down-right) into form coordinates
    Private Function ToWorld(lx As Double, ly As Double) As PointF
        Dim th As Double = -35.0 * Math.PI / 180.0
        Return New PointF(CSng(HeadX + lx * Math.Cos(th) - ly * Math.Sin(th)), CSng(HeadY + lx * Math.Sin(th) + ly * Math.Cos(th)))
    End Function

    ' The cord never stops swinging gently; letting go of it gives a bigger swing that settles back to the gentle one
    Private Function SwingAngle() As Double
        If cordDrag Then Return 0.0
        Return (BaseSwing + swingKick) * Math.Sin(swingPhase)
    End Function
    Private Function BeadPos() As PointF
        Dim a As PointF = ToWorld(-46, 2)
        Dim len As Double = 92.0 + pull
        Dim th As Double = SwingAngle()
        Return New PointF(CSng(a.X + len * Math.Sin(th)), CSng(a.Y + len * Math.Cos(th)))
    End Function

    Private Function HitBead(p As Point) As Boolean
        Dim b As PointF = BeadPos()
        Dim dx As Double = p.X - b.X, dy As Double = p.Y - b.Y
        Return dx * dx + dy * dy <= 18 * 18
    End Function

    Private Function DotRect(i As Integer) As Rectangle
        Return New Rectangle(150 + i * 30, 492, 18, 18)
    End Function

    Private Function DotAt(p As Point) As Integer
        For i As Integer = 0 To 5
            If DotRect(i).Contains(p) Then Return i
        Next
        Return -1
    End Function

    Private Function RenderLevel() As Single
        If flicker > 0 Then Return CSng(level * (0.35 + 0.65 * rng.NextDouble()))
        Return level
    End Function

    Private Sub PaintScene(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim lv As Single = RenderLevel()
        Dim lc As Color = lightColor
        Dim dirX As Single = CSng(Math.Sin(35.0 * Math.PI / 180.0))
        Dim dirY As Single = CSng(Math.Cos(35.0 * Math.PI / 180.0))

        ' room
        Using br As New LinearGradientBrush(Me.ClientRectangle, Color.FromArgb(13, 16, 18), Color.FromArgb(22, 28, 29), 90.0F)
            g.FillRectangle(br, Me.ClientRectangle)
        End Using

        ' warm light filling the room
        If lv > 0.01F Then
            Dim gx As Single = HeadX + dirX * 90.0F, gy As Single = HeadY + dirY * 90.0F
            Using gp As New GraphicsPath()
                gp.AddEllipse(gx - 620.0F, gy - 560.0F, 1240.0F, 1120.0F)
                Using pg As New PathGradientBrush(gp)
                    pg.CenterColor = Color.FromArgb(CInt(80 * lv), lc)
                    pg.SurroundColors = New Color() {Color.FromArgb(0, lc)}
                    g.FillPath(pg, gp)
                End Using
            End Using
        End If

        ' brand text
        Using f As New Font("Segoe UI", 12.0F, FontStyle.Bold), br As New SolidBrush(Color.FromArgb(215, 220, 222))
            g.DrawString("WEB STUDIO", f, br, 34, 28)
        End Using
        Using f As New Font("Segoe UI", 9.0F), br As New SolidBrush(Color.FromArgb(120, 128, 130))
            g.DrawString("Website Manager", f, br, 36, 52)
        End Using

        ' arms and base
        Dim pivot As PointF = ToWorld(-8, -52)
        Using br As New SolidBrush(Color.FromArgb(20, 22, 25))
            g.FillEllipse(br, 160, 452, 100, 20)
        End Using
        Using br As New SolidBrush(Color.FromArgb(34, 37, 41))
            g.FillEllipse(br, 172, 446, 76, 14)
        End Using
        Using pen As New Pen(Color.FromArgb(18, 20, 23), 8.0F)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            g.DrawLine(pen, 210, 452, 170, 330)
            g.DrawLine(pen, 170, 330, pivot.X, pivot.Y)
        End Using
        Using pen As New Pen(Color.FromArgb(70, 75, 82), 2.0F)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            g.DrawLine(pen, 208, 450, 168, 330)
            g.DrawLine(pen, 168, 328, pivot.X - 2, pivot.Y)
        End Using
        Using br As New SolidBrush(Color.FromArgb(201, 162, 39))
            g.FillEllipse(br, 163, 323, 14, 14)
            g.FillEllipse(br, 203, 445, 14, 14)
        End Using

        ' light cone and head
        Dim st As GraphicsState = g.Save()
        g.TranslateTransform(HeadX, HeadY)
        g.RotateTransform(-35.0F)
        If lv > 0.01F Then
            Using gp As New GraphicsPath()
                gp.AddPolygon(New PointF() {New PointF(-52, 2), New PointF(52, 2), New PointF(190, 520), New PointF(-190, 520)})
                Using br As New LinearGradientBrush(New PointF(0, 0), New PointF(0, 520), Color.FromArgb(CInt(105 * lv), lc), Color.FromArgb(0, lc))
                    g.FillPath(br, gp)
                End Using
            End Using
        End If
        ' dome
        Using gp As New GraphicsPath()
            gp.AddArc(-62, -58, 124, 116, 180, 180)
            gp.CloseFigure()
            Using br As New LinearGradientBrush(New Rectangle(-62, -58, 124, 58), Color.FromArgb(66, 70, 77), Color.FromArgb(14, 16, 18), 35.0F)
                g.FillPath(br, gp)
            End Using
        End Using
        ' inside of the shade glows
        Using br As New SolidBrush(Blend(Color.FromArgb(28, 30, 33), Blend(lc, Color.White, 0.55F), lv))
            g.FillEllipse(br, -62, -8, 124, 16)
        End Using
        Using pen As New Pen(Color.FromArgb(201, 162, 39), 1.6F)
            g.DrawEllipse(pen, -62, -8, 124, 16)
        End Using
        If lv > 0.01F Then
            Using gp As New GraphicsPath()
                gp.AddEllipse(-90, -60, 180, 150)
                Using pg As New PathGradientBrush(gp)
                    pg.CenterColor = Color.FromArgb(CInt(170 * lv), lc)
                    pg.SurroundColors = New Color() {Color.FromArgb(0, lc)}
                    g.FillPath(pg, gp)
                End Using
            End Using
        End If
        g.Restore(st)
        Using br As New SolidBrush(Color.FromArgb(201, 162, 39))
            g.FillEllipse(br, pivot.X - 6, pivot.Y - 6, 12, 12)
        End Using

        ' pull cord
        Dim a As PointF = ToWorld(-46, 2)
        Dim b As PointF = BeadPos()
        Using pen As New Pen(Color.FromArgb(150, 155, 160), 1.5F)
            g.DrawLine(pen, a.X, a.Y, b.X, b.Y)
        End Using
        Using br As New SolidBrush(Color.FromArgb(201, 162, 39))
            g.FillEllipse(br, b.X - 7, b.Y - 7, 14, 14)
        End Using
        Using br As New SolidBrush(Color.FromArgb(120, 95, 20))
            g.FillEllipse(br, b.X - 3, b.Y - 3, 6, 6)
        End Using
        Dim hint As String = "Pull to turn on"
        If lightOn Then hint = "Pull to turn off"
        Using f As New Font("Segoe UI", 8.0F)
            Dim sz As SizeF = g.MeasureString(hint, f)
            Dim rc As New RectangleF(a.X + 16, a.Y + 92.0F + pull - 11, sz.Width + 16, 22)
            Using br As New SolidBrush(Color.FromArgb(200, 12, 14, 16)), pen As New Pen(Color.FromArgb(70, 76, 80))
                g.FillRectangle(br, rc)
                g.DrawRectangle(pen, rc.X, rc.Y, rc.Width, rc.Height)
            End Using
            Using br As New SolidBrush(Color.FromArgb(200, 205, 207))
                g.DrawString(hint, f, br, rc.X + 8, rc.Y + 4)
            End Using
        End Using

        ' light colour dots
        Using f As New Font("Segoe UI", 8.0F), br As New SolidBrush(Color.FromArgb(120, 128, 130))
            g.DrawString("LIGHT COLOUR", f, br, 150, 474)
        End Using
        For i As Integer = 0 To 5
            Dim r As Rectangle = DotRect(i)
            If i < 5 Then
                Using br As New SolidBrush(dots(i))
                    g.FillEllipse(br, r)
                End Using
            Else
                Dim custom As Color = Color.FromArgb(30, 34, 36)
                If selDot = 5 Then custom = lightColor
                Using br As New SolidBrush(custom), pen As New Pen(Color.FromArgb(110, 118, 120))
                    g.FillEllipse(br, r)
                    g.DrawEllipse(pen, r)
                End Using
                Using f As New Font("Segoe UI", 9.0F, FontStyle.Bold), br As New SolidBrush(Color.FromArgb(200, 205, 207))
                    Dim sf As New StringFormat()
                    sf.Alignment = StringAlignment.Center
                    sf.LineAlignment = StringAlignment.Center
                    If selDot <> 5 Then g.DrawString("+", f, br, New RectangleF(r.X, r.Y, r.Width, r.Height), sf)
                End Using
            End If
            If i = selDot Then
                Using pen As New Pen(Color.White, 1.6F)
                    g.DrawEllipse(pen, r.X - 3, r.Y - 3, r.Width + 6, r.Height + 6)
                End Using
            End If
        Next

        Using pen As New Pen(Color.FromArgb(40, 46, 48))
            g.DrawRectangle(pen, 0, 0, Me.Width - 1, Me.Height - 1)
        End Using
    End Sub

    Private Sub PaintCard(sender As Object, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using gp As New GraphicsPath()
            Dim d As Integer = 32
            Dim w As Integer = card.Width - 2, h As Integer = card.Height - 2
            gp.AddArc(1, 1, d, d, 180, 90)
            gp.AddArc(w - d, 1, d, d, 270, 90)
            gp.AddArc(w - d, h - d, d, d, 0, 90)
            gp.AddArc(1, h - d, d, d, 90, 90)
            gp.CloseFigure()
            Using pen As New Pen(Color.FromArgb(110, lightColor), 1.5F)
                e.Graphics.DrawPath(pen, gp)
            End Using
        End Using
    End Sub

    ' ---------- lamp interaction ----------
    Private Sub SceneDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        If HitBead(e.Location) Then
            cordDrag = True
            cordMoved = False
            cordStartY = e.Y
            Return
        End If
        Dim d As Integer = DotAt(e.Location)
        If d >= 0 Then
            PickDot(d)
            Return
        End If
        dragging = True
        dragStart = Cursor.Position
        formStart = Me.Location
    End Sub

    Private Sub SceneMove(sender As Object, e As MouseEventArgs)
        If cordDrag Then
            If Math.Abs(e.Y - cordStartY) > 3 Then cordMoved = True
            pull = Math.Max(0.0F, Math.Min(30.0F, e.Y - cordStartY))
            Me.Invalidate()
        ElseIf dragging Then
            Me.Location = New Point(formStart.X + Cursor.Position.X - dragStart.X, formStart.Y + Cursor.Position.Y - dragStart.Y)
        Else
            If HitBead(e.Location) OrElse DotAt(e.Location) >= 0 Then
                Me.Cursor = Cursors.Hand
            Else
                Me.Cursor = Cursors.Default
            End If
        End If
    End Sub

    Private Sub SceneUp(sender As Object, e As MouseEventArgs)
        dragging = False
        If cordDrag Then
            cordDrag = False
            swingKick = 0.32F
            If pull >= 12.0F OrElse Not cordMoved Then
                If Not cordMoved Then pull = 18.0F
                ToggleLight()
            End If
        End If
    End Sub

    Private Sub SceneKey(sender As Object, e As KeyEventArgs)
        If Not lightOn AndAlso (e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space) Then
            ToggleLight()
            e.Handled = True
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub PickDot(i As Integer)
        If i < 5 Then
            lightColor = dots(i)
            selDot = i
        Else
            Using dlg As New ColorDialog()
                dlg.FullOpen = True
                dlg.Color = lightColor
                If dlg.ShowDialog(Me) <> Windows.Forms.DialogResult.OK Then Return
                lightColor = dlg.Color
                selDot = 5
            End Using
        End If
        ApplyLight()
    End Sub

    Private Sub ToggleLight()
        lightOn = Not lightOn
        If lightOn Then
            target = 1.0F
            flicker = 9
            needFocus = True
            Me.AcceptButton = btnLogin
        Else
            target = 0.0F
            flicker = 0
            Me.AcceptButton = Nothing
        End If
        PlayClick(lightOn)
        Me.Invalidate()
    End Sub

    Private Sub OnAnimTick(sender As Object, e As EventArgs)
        Dim changed As Boolean = False
        If level < target Then
            level = Math.Min(target, level + 0.09F)
            changed = True
        ElseIf level > target Then
            level = Math.Max(target, level - 0.07F)
            changed = True
        End If
        If pull > 0.0F AndAlso Not cordDrag Then
            pull = Math.Max(0.0F, pull - 2.5F)
            changed = True
        End If
        If flicker > 0 Then
            flicker -= 1
            changed = True
        End If
        swingPhase += 0.1F
        If swingPhase > 6283.0F Then swingPhase = 0.0F
        swingKick = swingKick * 0.985F
        If swingKick < 0.001F Then swingKick = 0.0F
        Dim showCard As Boolean = level > 0.5F AndAlso lightOn
        If showCard Then
            If Not card.Visible Then
                cardOff = 26
                card.Top = CardTop + cardOff
                card.Visible = True
            End If
            If cardOff > 0 Then
                cardOff = Math.Max(0, cardOff - 3)
                card.Top = CardTop + cardOff
            End If
            If needFocus AndAlso cardOff = 0 Then
                needFocus = False
                If txtUser.Text = "" Then txtUser.Focus() Else txtPass.Focus()
            End If
        ElseIf card.Visible AndAlso Not lightOn Then
            card.Visible = False
        End If
        If changed Then
            Me.Invalidate()
        Else
            Dim ca As PointF = ToWorld(-46, 2)
            Me.Invalidate(New Rectangle(CInt(ca.X) - 70, CInt(ca.Y) - 6, 300, 170))
        End If
    End Sub

    ' A short click and hum made in memory, so no sound file is needed
    Private Sub PlayClick(turningOn As Boolean)
        Try
            Dim rate As Integer = 22050
            Dim count As Integer = CInt(rate * 0.14)
            Dim dataLen As Integer = count * 2
            Dim ms As New System.IO.MemoryStream()
            Dim bw As New System.IO.BinaryWriter(ms)
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"))
            bw.Write(36 + dataLen)
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "))
            bw.Write(16)
            bw.Write(CShort(1))
            bw.Write(CShort(1))
            bw.Write(rate)
            bw.Write(rate * 2)
            bw.Write(CShort(2))
            bw.Write(CShort(16))
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"))
            bw.Write(dataLen)
            Dim freq As Double = 1150.0
            If turningOn Then freq = 1700.0
            Dim noise As New Random(7)
            For i As Integer = 0 To count - 1
                Dim t As Double = i / CDbl(rate)
                Dim env As Double = Math.Exp(-t * 42.0)
                Dim v As Double = Math.Sin(2.0 * Math.PI * freq * t) * 0.5 + (noise.NextDouble() * 2.0 - 1.0) * 0.5
                Dim hum As Double = 0.0
                If turningOn Then hum = Math.Sin(2.0 * Math.PI * 120.0 * t) * 0.25 * Math.Exp(-t * 14.0)
                Dim s As Double = Math.Max(-1.0, Math.Min(1.0, v * env * 0.8 + hum))
                bw.Write(CShort(s * 18000.0))
            Next
            bw.Flush()
            ms.Position = 0
            If snd IsNot Nothing Then snd.Dispose()
            snd = New System.Media.SoundPlayer(ms)
            snd.Play()
        Catch
        End Try
    End Sub

    ' ---------- behaviour ----------
    Private Sub OnShownForm(sender As Object, e As EventArgs)
        System.Threading.ThreadPool.QueueUserWorkItem(Sub(state As Object) CheckDb())
    End Sub

    Private Sub CheckDb()
        Dim msg As String = Db.TestConnection(Db.Server, Db.Port, Db.Database, Db.User, Db.Password)
        Try
            If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Return
            Me.BeginInvoke(New MethodInvoker(Sub() ShowDbStatus(msg)))
        Catch
        End Try
    End Sub

    Private Sub ShowDbStatus(msg As String)
        If msg = "" Then
            lblDb.Text = "Database connected"
            lblDb.ForeColor = Color.FromArgb(74, 222, 128)
        Else
            lblDb.Text = "Database offline"
            lblDb.ForeColor = Color.FromArgb(248, 113, 113)
        End If
    End Sub

    Private Sub OnShowPass(sender As Object, e As EventArgs)
        txtPass.UseSystemPasswordChar = Not chkShow.Checked
    End Sub

    Private Sub OnPassKey(sender As Object, e As KeyEventArgs)
        If Control.IsKeyLocked(Keys.CapsLock) Then
            lblError.ForeColor = Color.FromArgb(251, 191, 36)
            lblError.Text = "Caps Lock is on."
        ElseIf lblError.Text = "Caps Lock is on." Then
            lblError.Text = ""
        End If
    End Sub

    Private Sub OnTyping(sender As Object, e As EventArgs)
        If lockLeft = 0 AndAlso lblError.Text <> "" AndAlso lblError.Text <> "Caps Lock is on." Then lblError.Text = ""
    End Sub

    Private Sub ShowErr(msg As String)
        lblError.ForeColor = Color.FromArgb(248, 113, 113)
        lblError.Text = msg
    End Sub

    Private Sub OnLogin(sender As Object, e As EventArgs)
        If lockLeft > 0 Then Return
        Dim u As String = txtUser.Text.Trim()
        If u = "" OrElse txtPass.Text = "" Then
            ShowErr("Enter your username and password.")
            Return
        End If
        btnLogin.Text = "Signing in..."
        btnLogin.Enabled = False
        Me.Cursor = Cursors.WaitCursor
        Application.DoEvents()
        Try
            Dim n As Object = Db.Scalar("SELECT COUNT(*) FROM users WHERE username=@u AND password_hash=SHA1(@p)", "@u", u, "@p", txtPass.Text)
            If Convert.ToInt32(n) = 1 Then
                Db.CurrentUser = u
                Db.LightRgb = lightColor.R & "," & lightColor.G & "," & lightColor.B
                UI.SetTheme(lightColor)
                If chkRemember.Checked Then
                    Db.LastUser = u
                Else
                    Db.LastUser = ""
                End If
                Try
                    Db.SaveConfig()
                Catch
                End Try
                Me.DialogResult = Windows.Forms.DialogResult.OK
                Return
            End If
            fails += 1
            txtPass.Clear()
            txtPass.Focus()
            If fails >= 5 Then
                lockLeft = 30
                lockTimer.Start()
                ShowErr("Too many failed attempts. Please wait.")
            Else
                ShowErr("Wrong username or password. Attempts left: " & (5 - fails))
            End If
        Catch ex As Exception
            Dim m As String = ex.Message
            If m.Length > 120 Then m = m.Substring(0, 120) & "..."
            ShowErr("Cannot reach the database. Check Database settings. " & m)
        Finally
            Me.Cursor = Cursors.Default
            If lockLeft > 0 Then
                btnLogin.Text = "Try again in " & lockLeft & "s"
            Else
                btnLogin.Text = "Sign in"
                btnLogin.Enabled = True
            End If
        End Try
    End Sub

    Private Sub OnLockTick(sender As Object, e As EventArgs)
        lockLeft -= 1
        If lockLeft <= 0 Then
            lockTimer.Stop()
            fails = 0
            btnLogin.Enabled = True
            btnLogin.Text = "Sign in"
            lblError.Text = ""
        Else
            btnLogin.Text = "Try again in " & lockLeft & "s"
        End If
    End Sub

    Private Sub OnSettings(sender As Object, e As EventArgs)
        Using f As New SettingsForm()
            f.ShowDialog(Me)
        End Using
        lblDb.Text = "Checking database..."
        lblDb.ForeColor = Color.FromArgb(140, 148, 150)
        System.Threading.ThreadPool.QueueUserWorkItem(Sub(state As Object) CheckDb())
    End Sub

    Private Sub OnCancel(sender As Object, e As EventArgs)
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class
