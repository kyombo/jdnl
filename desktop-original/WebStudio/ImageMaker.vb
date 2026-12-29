Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net
Imports System.Security.Cryptography
Imports System.Text

' Creates the pictures a website needs BEFORE the pages are written, so every site comes out looking finished.
'  1. When the computer is online, a picture is made from a description (business type + the item's title)
'     and saved into the media library.
'  2. When it is offline (or the picture service is slow), a clean designed picture in the site's own
'     colours is drawn instead, so there is always an image.
' Only EMPTY picture slots are filled: pictures you added yourself are never replaced.
Public Module ImageMaker

    Private Class Job
        Public Target As String      ' "hero", "story", "item"
        Public Id As Integer
        Public Title As String
        Public Kind As String
    End Class

    Private offline As Boolean = False
    Private Const MaxPerRun As Integer = 12

    ' ---------- what to picture ----------

    Private Function Subject(tpl As String) As String
        Select Case tpl
            Case "School" : Return "students learning in a bright modern classroom, school campus"
            Case "Hospital" : Return "modern clean hospital, friendly doctors and nurses"
            Case "Restaurant" : Return "beautifully plated delicious food in a warm restaurant"
            Case "Shop" : Return "stylish shop interior with products neatly displayed"
            Case "Portfolio" : Return "creative studio workspace, designer desk, professional creative work"
            Case "Business" : Return "professional team working in a modern office"
            Case "Organisation" : Return "community people together, warm and hopeful, helping each other"
            Case "Real Estate" : Return "luxury modern apartment building, architecture, golden hour, skyline"
            Case "Orbit 3D", "Kinetic", "Glass" : Return "premium product photography, soft studio lighting, realistic materials, shallow depth of field, ultra detailed"
            Case "Editorial" : Return "bright modern studio workspace, clean editorial photography, soft natural light"
        End Select
        Return "elegant modern abstract background"
    End Function

    Private Function CleanTitle(s As String) As String
        Dim t As String = s.Replace("*", "").Replace("[", "").Replace("]", "").Trim()
        If t.ToLower().StartsWith("product ") Then t = ""
        Return t
    End Function

    Private Function BuildPrompt(tpl As String, siteName As String, title As String, isHero As Boolean) As String
        Dim sb As New StringBuilder()
        If title <> "" Then sb.Append(title & ", ")
        If isHero AndAlso siteName <> "" Then sb.Append(siteName & ", ")
        sb.Append(Subject(tpl))
        sb.Append(", professional photograph, cinematic lighting, high quality, wide shot, no text, no watermark, no logo")
        Return sb.ToString()
    End Function

    ' ---------- main entry ----------

    ' Fills every empty picture slot of the website (up to 12 per run). Returns how many pictures were made.
    Public Function EnsureImages(siteId As Integer) As Integer
        offline = False
        Dim made As Integer = 0
        Dim sites As DataTable = Db.GetTable("SELECT * FROM websites WHERE id=@id", "@id", siteId)
        If sites.Rows.Count = 0 Then Return 0
        Dim row As DataRow = sites.Rows(0)
        Dim tpl As String = Db.Col(row, "template")
        Dim siteName As String = Db.Col(row, "site_name")
        Dim accent As String = SiteGenerator.ThemeAccent(Db.Col(row, "theme"))
        If accent = "" Then accent = "#c9a227"

        Dim jobs As New List(Of Job)
        If Db.Col(row, "hero_image") = "" AndAlso Db.Col(row, "motion_media") = "" Then
            jobs.Add(New Job With {.Target = "hero", .Id = siteId, .Title = "", .Kind = "hero"})
        End If
        Dim items As DataTable = Db.GetTable("SELECT id, kind, title FROM site_items WHERE website_id=@w AND (image IS NULL OR image='') ORDER BY sort_order, id", "@w", siteId)
        For Each k As String In New String() {"scene", "collection", "highlight", "lookbook", "feature"}
            For Each r As DataRow In items.Select("kind = '" & k & "'")
                jobs.Add(New Job With {.Target = "item", .Id = Convert.ToInt32(r("id")), .Title = CleanTitle(Db.Col(r, "title")), .Kind = k})
            Next
        Next
        If Db.Col(row, "story_image") = "" Then
            jobs.Add(New Job With {.Target = "story", .Id = siteId, .Title = Db.Col(row, "story_heading"), .Kind = "story"})
        End If
        If jobs.Count = 0 Then Return 0
        If jobs.Count > MaxPerRun Then jobs = jobs.GetRange(0, MaxPerRun)

        Dim prog As New ProgressWindow(jobs.Count)
        prog.Show()
        Application.DoEvents()
        Dim cache As New Dictionary(Of String, String)
        Try
            For i As Integer = 0 To jobs.Count - 1
                Dim j As Job = jobs(i)
                prog.SetStep(i + 1, If(j.Title <> "", j.Title, If(j.Kind = "hero", "Main picture", "Picture")))
                Dim key As String = (j.Kind & "|" & j.Title).ToLower()
                If j.Kind = "highlight" Then key = ("collection|" & j.Title).ToLower()   ' same title = same picture
                Dim path As String = ""
                If j.Title <> "" AndAlso cache.ContainsKey(key) Then
                    path = cache(key)
                Else
                    path = MakeOne(siteId, tpl, siteName, accent, j, key)
                    If path <> "" AndAlso j.Title <> "" Then cache(key) = path
                End If
                If path = "" Then Continue For
                Select Case j.Target
                    Case "hero" : Db.Execute("UPDATE websites SET hero_image=@v WHERE id=@id", "@v", path, "@id", j.Id)
                    Case "story" : Db.Execute("UPDATE websites SET story_image=@v WHERE id=@id", "@v", path, "@id", j.Id)
                    Case Else : Db.Execute("UPDATE site_items SET image=@v WHERE id=@id", "@v", path, "@id", j.Id)
                End Select
                made += 1
            Next
        Finally
            prog.Close()
        End Try
        Return made
    End Function

    Private Function MakeOne(siteId As Integer, tpl As String, siteName As String, accent As String, j As Job, key As String) As String
        Dim baseName As String = "gen_" & siteId & "_" & Hash(key & "|" & j.Id)
        Dim libDir As String = Media.LibraryPath()
        For Each ext As String In New String() {".jpg", ".png", ".webp"}
            If File.Exists(Path.Combine(libDir, baseName & ext)) Then Return Path.Combine(libDir, baseName & ext)
        Next
        Dim dest As String = ""
        If Not offline Then
            Dim url As String = "https://image.pollinations.ai/prompt/" & Uri.EscapeDataString(BuildPrompt(tpl, siteName, j.Title, j.Kind = "hero")) &
                "?width=1600&height=1000&nologo=true&seed=" & (Seed(key) Mod 100000).ToString()
            dest = Download(url, Path.Combine(libDir, baseName))
            If dest = "" Then offline = True      ' one failure and the rest are drawn locally (no long waiting)
        End If
        If dest = "" Then
            dest = Path.Combine(libDir, baseName & ".jpg")
            Try
                DrawArt(dest, accent, Seed(key), If(j.Title <> "", j.Title, siteName))
            Catch
                Return ""
            End Try
        End If
        Return dest
    End Function

    ' ---------- 1. picture from the internet (made from the description) ----------

    Private Function Download(url As String, destNoExt As String) As String
        Try
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or CType(3072, SecurityProtocolType)
            Dim req As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            req.Timeout = 45000
            req.ReadWriteTimeout = 45000
            req.UserAgent = "Mozilla/5.0 WebStudio"
            Dim bytes() As Byte
            Using resp As WebResponse = req.GetResponse()
                Using s As Stream = resp.GetResponseStream()
                    Using ms As New MemoryStream()
                        s.CopyTo(ms)
                        bytes = ms.ToArray()
                    End Using
                End Using
            End Using
            If bytes.Length < 8000 Then Return ""
            Dim ext As String = ""
            If bytes(0) = &HFF AndAlso bytes(1) = &HD8 Then
                ext = ".jpg"
            ElseIf bytes(0) = &H89 AndAlso bytes(1) = &H50 Then
                ext = ".png"
            ElseIf bytes(0) = &H52 AndAlso bytes(1) = &H49 Then
                ext = ".webp"
            End If
            If ext = "" Then Return ""
            File.WriteAllBytes(destNoExt & ext, bytes)
            Return destNoExt & ext
        Catch
            Return ""
        End Try
    End Function

    ' ---------- 2. designed picture drawn on the computer (always works, even offline) ----------

    Private Function Scale(c As Color, f As Double) As Color
        Return Color.FromArgb(Math.Min(255, CInt(c.R * f)), Math.Min(255, CInt(c.G * f)), Math.Min(255, CInt(c.B * f)))
    End Function

    Private Sub DrawArt(path As String, accentHex As String, seed As Integer, label As String)
        Dim w As Integer = 1600
        Dim h As Integer = 1000
        Dim acc As Color
        Try
            acc = ColorTranslator.FromHtml(accentHex)
        Catch
            acc = Color.FromArgb(201, 162, 39)
        End Try
        Dim rnd As New Random(seed)
        Using bmp As New Bitmap(w, h)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                Dim ang As Single = CSng(rnd.Next(20, 70))
                Using bg As New LinearGradientBrush(New Rectangle(0, 0, w, h), Scale(acc, 0.12), Scale(acc, 0.5), ang)
                    g.FillRectangle(bg, 0, 0, w, h)
                End Using
                ' soft glowing light blobs
                For i As Integer = 0 To 4
                    Dim d As Integer = rnd.Next(500, 1100)
                    Dim x As Integer = rnd.Next(-200, w - 200)
                    Dim y As Integer = rnd.Next(-250, h - 250)
                    Using gp As New GraphicsPath()
                        gp.AddEllipse(x, y, d, d)
                        Using pb As New PathGradientBrush(gp)
                            pb.CenterColor = Color.FromArgb(rnd.Next(70, 140), acc)
                            pb.SurroundColors = New Color() {Color.FromArgb(0, acc)}
                            g.FillPath(pb, gp)
                        End Using
                    End Using
                Next
                ' fine bokeh dots
                For i As Integer = 0 To 45
                    Dim d As Integer = rnd.Next(10, 90)
                    Using br As New SolidBrush(Color.FromArgb(rnd.Next(14, 40), 255, 255, 255))
                        g.FillEllipse(br, rnd.Next(0, w), rnd.Next(0, h), d, d)
                    End Using
                Next
                ' large faint monogram of the title
                Dim letter As String = "W"
                For Each ch As Char In label
                    If Char.IsLetterOrDigit(ch) Then
                        letter = Char.ToUpper(ch).ToString()
                        Exit For
                    End If
                Next
                Using f As New Font("Georgia", 560, FontStyle.Italic, GraphicsUnit.Pixel)
                    Using br As New SolidBrush(Color.FromArgb(26, 255, 255, 255))
                        Dim sz As SizeF = g.MeasureString(letter, f)
                        g.DrawString(letter, f, br, (w - sz.Width) / 2.0F, (h - sz.Height) / 2.0F)
                    End Using
                End Using
                ' gentle dark vignette so text on top stays readable
                Using gp As New GraphicsPath()
                    gp.AddRectangle(New Rectangle(-w \ 4, -h \ 4, w + w \ 2, h + h \ 2))
                    Using pb As New PathGradientBrush(gp)
                        pb.CenterColor = Color.FromArgb(0, 0, 0, 0)
                        pb.SurroundColors = New Color() {Color.FromArgb(120, 0, 0, 0)}
                        pb.CenterPoint = New PointF(w / 2.0F, h / 2.0F)
                        g.FillRectangle(pb, 0, 0, w, h)
                    End Using
                End Using
            End Using
            bmp.Save(path, Imaging.ImageFormat.Jpeg)
        End Using
    End Sub

    ' ---------- helpers ----------

    Private Function Hash(s As String) As String
        Using sha As SHA1 = SHA1.Create()
            Dim b() As Byte = sha.ComputeHash(Encoding.UTF8.GetBytes(s))
            Return BitConverter.ToString(b, 0, 5).Replace("-", "").ToLower()
        End Using
    End Function

    Private Function Seed(s As String) As Integer
        Using sha As SHA1 = SHA1.Create()
            Dim b() As Byte = sha.ComputeHash(Encoding.UTF8.GetBytes(s))
            Return Math.Abs(BitConverter.ToInt32(b, 0) Mod 1000000)
        End Using
    End Function

    ' small window that shows the pictures being made
    Private Class ProgressWindow
        Inherits Form
        Private lbl As Label
        Private bar As ProgressBar
        Private total As Integer

        Public Sub New(count As Integer)
            total = count
            Me.Text = "Creating pictures"
            Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.ClientSize = New Size(420, 78)
            Me.TopMost = True
            lbl = New Label()
            lbl.AutoSize = False
            lbl.Left = 12
            lbl.Top = 10
            lbl.Width = 396
            lbl.Height = 22
            Me.Controls.Add(lbl)
            bar = New ProgressBar()
            bar.Left = 12
            bar.Top = 40
            bar.Width = 396
            bar.Height = 20
            bar.Minimum = 0
            bar.Maximum = Math.Max(1, count)
            Me.Controls.Add(bar)
        End Sub

        Public Sub SetStep(n As Integer, what As String)
            lbl.Text = "Picture " & n & " of " & total & ": " & what
            bar.Value = Math.Min(bar.Maximum, Math.Max(0, n - 1))
            Application.DoEvents()
        End Sub
    End Class

End Module
