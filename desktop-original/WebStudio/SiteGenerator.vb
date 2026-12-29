Imports System.IO
Imports System.Globalization
Imports System.Net
Imports System.Text
Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Module SiteGenerator

    Public Function SafeName(s As String) As String
        Dim r As New StringBuilder()
        For Each c As Char In s.Trim()
            If Char.IsLetterOrDigit(c) OrElse c = "-"c OrElse c = "_"c Then
                r.Append(c)
            ElseIf c = " "c Then
                r.Append("-"c)
            End If
        Next
        If r.Length = 0 Then r.Append("site")
        Return r.ToString()
    End Function

    Public Function SiteFolder(siteName As String) As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WebStudioSites", SafeName(siteName))
    End Function

    Private Function PageFile(p As DataRow) As String
        Dim f As String = p("file_name").ToString().Trim()
        If f = "" Then f = p("page_name").ToString()
        f = SafeName(Path.GetFileNameWithoutExtension(f))
        If f.ToLower() = "index" OrElse f.ToLower() = "orders" OrElse f.ToLower() = "members" Then f = f & "-page"
        Return f & ".html"
    End Function

    Private Function BodyHtml(content As String) As String
        If PageTemplates.HasForm(content) Then Return PageTemplates.RenderForm(content)
        Dim sb As New StringBuilder()
        For Each raw As String In content.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            Dim line As String = raw.Trim()
            If line = "" Then Continue For
            If line.StartsWith("# ") Then
                sb.AppendLine("<h2>" & WebUtility.HtmlEncode(line.Substring(2)) & "</h2>")
            Else
                sb.AppendLine("<p>" & WebUtility.HtmlEncode(line) & "</p>")
            End If
        Next
        Return sb.ToString()
    End Function

    Private Function HomeBody(siteName As String, desc As String, domain As String, content As String) As String
        If content.Trim() <> "" Then Return BodyHtml(content)
        Dim t As New StringBuilder()
        t.AppendLine("# Welcome to " & siteName)
        If desc.Trim() <> "" Then t.AppendLine(desc)
        t.AppendLine("# About Us")
        t.AppendLine("Open this website in Web Studio and add your own story, products and services.")
        If domain.Trim() <> "" Then
            t.AppendLine("# Contact")
            t.AppendLine("Visit us at " & domain)
        End If
        Return BodyHtml(t.ToString())
    End Function

    Private Function BuildHtml(siteName As String, desc As String, theme As String, title As String, body As String, navNames As List(Of String), navFiles As List(Of String), current As String) As String
        Dim pa As String = "", phdr As String = "", pbg As String = "", ink As String = "", pcard As String = ""
        Palette(theme, pa, phdr, pbg, ink, pcard)
        Dim bg As String = pa                 ' header colour
        Dim light As String = pbg             ' page colour
        Dim text As String = ink
        Select Case theme
            Case "Dark", "Elegant", "Midnight", "Charcoal", "Gold", "Coffee"
                bg = phdr
        End Select
        If IsMixTheme(theme) Then bg = phdr

        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html lang=""en"">")
        sb.AppendLine("<head>")
        sb.AppendLine("<meta charset=""utf-8"">")
        sb.AppendLine("<meta name=""viewport"" content=""width=device-width, initial-scale=1"">")
        sb.AppendLine("<title>" & WebUtility.HtmlEncode(title) & "</title>")
        sb.AppendLine("<meta name=""description"" content=""" & WebUtility.HtmlEncode(desc) & """>")
        sb.AppendLine("<style>")
        sb.AppendLine("body{margin:0;font-family:Arial,sans-serif;background:" & light & ";color:" & text & ";}")
        sb.AppendLine("header{background:" & bg & ";color:#fff;padding:40px 20px;text-align:center;}")
        sb.AppendLine("nav{background:rgba(0,0,0,.25);padding:10px;text-align:center;}")
        sb.AppendLine("nav a{color:#fff;text-decoration:none;margin:0 12px;font-weight:bold;}")
        sb.AppendLine("nav a.active{text-decoration:underline;}")
        sb.AppendLine("main{max-width:800px;margin:30px auto;padding:0 20px;line-height:1.6;}")
        sb.AppendLine("footer{text-align:center;padding:20px;font-size:13px;opacity:.7;}")
        sb.AppendLine("</style>")
        sb.AppendLine("</head>")
        sb.AppendLine("<body>")
        sb.AppendLine("<header><h1>" & WebUtility.HtmlEncode(siteName) & "</h1><p>" & WebUtility.HtmlEncode(desc) & "</p></header>")
        If navNames.Count > 1 Then
            sb.Append("<nav>")
            For i As Integer = 0 To navNames.Count - 1
                Dim cls As String = ""
                If navFiles(i) = current Then cls = " class=""active"""
                sb.Append("<a href=""" & navFiles(i) & """" & cls & ">" & WebUtility.HtmlEncode(navNames(i)) & "</a>")
            Next
            sb.AppendLine("</nav>")
        End If
        sb.AppendLine("<main>")
        sb.Append(body)
        sb.AppendLine("</main>")
        sb.AppendLine("<footer>&copy; " & DateTime.Now.Year & " " & WebUtility.HtmlEncode(siteName) & "</footer>")
        sb.AppendLine("</body>")
        sb.AppendLine("</html>")
        Return sb.ToString()
    End Function

    Private Function H(s As String) As String
        Return WebUtility.HtmlEncode(s)
    End Function

    Private Function DigitsOnly(s As String) As String
        Dim r As New StringBuilder()
        For Each c As Char In s
            If Char.IsDigit(c) Then r.Append(c)
        Next
        Return r.ToString()
    End Function

    Private Function ImageSrc(img As String, folder As String) As String
        img = img.Trim()
        If img = "" Then Return ""
        If img.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return img
        If File.Exists(img) Then
            Dim dir As String = Path.Combine(folder, "images")
            Directory.CreateDirectory(dir)
            Dim fname As String = SafeName(Path.GetFileNameWithoutExtension(img)) & Path.GetExtension(img).ToLower()
            File.Copy(img, Path.Combine(dir, fname), True)
            Return "images/" & fname
        End If
        Return ""
    End Function

    Private Function OrderLink(waNum As String, email As String, item As String) As String
        If waNum <> "" Then Return "https://wa.me/" & waNum & "?text=" & Uri.EscapeDataString("Hello, I would like to order: " & item)
        If email <> "" Then Return "mailto:" & email & "?subject=" & Uri.EscapeDataString("Order: " & item)
        Return ""
    End Function

    Public Const CustomTheme As String = "Custom..."

    ' Extra colour themes: "Name|#accent". The header and page colours are worked out from the accent.
    Private Function ExtraThemeData() As String()
        Dim all As String = "Crimson|#dc143c" & vbLf &
            "Cherry|#c1121f" & vbLf &
            "Ruby|#b3123a" & vbLf &
            "Maroon|#800000" & vbLf &
            "Burgundy|#7b1e3a" & vbLf &
            "Wine|#722f37" & vbLf &
            "Pink|#e75480" & vbLf &
            "Hot Pink|#ff2d95" & vbLf &
            "Berry|#8e2a68" & vbLf &
            "Magenta|#c2189b" & vbLf &
            "Fuchsia|#d946ef" & vbLf &
            "Plum|#7e3b6e" & vbLf &
            "Orchid|#a855c7" & vbLf &
            "Lilac|#a78bfa" & vbLf &
            "Lavender|#8b7bd8" & vbLf &
            "Violet|#8a2be2" & vbLf &
            "Indigo|#4b3fc7" & vbLf &
            "Sapphire|#0f52ba" & vbLf &
            "Royal Blue|#2354d4" & vbLf &
            "Steel Blue|#4682b4" & vbLf &
            "Sky Blue|#1ca3e8" & vbLf &
            "Cyan|#0aa5c0" & vbLf &
            "Aqua|#00a8b5" & vbLf &
            "Turquoise|#1fb8a6" & vbLf &
            "Jade|#00a86b" & vbLf &
            "Emerald|#0f9d58" & vbLf &
            "Mint|#2fbf8f" & vbLf &
            "Sage|#7a9a7a" & vbLf &
            "Pine|#1f5f4a" & vbLf &
            "Olive|#6b7a1f" & vbLf &
            "Lime|#65a30d" & vbLf &
            "Chartreuse|#7cb518" & vbLf &
            "Yellow|#eab308" & vbLf &
            "Amber|#f59e0b" & vbLf &
            "Mustard|#b8860b" & vbLf &
            "Coral|#ff6f61" & vbLf &
            "Salmon|#f4796b" & vbLf &
            "Peach|#f4a261" & vbLf &
            "Terracotta|#c8553d" & vbLf &
            "Rust|#b7410e" & vbLf &
            "Copper|#b87333" & vbLf &
            "Bronze|#9c6b30" & vbLf &
            "Brown|#7b4a2a" & vbLf &
            "Chocolate|#5c3317" & vbLf &
            "Tan|#b08968" & vbLf &
            "Khaki|#a39a3d" & vbLf &
            "Sand|#c2b280" & vbLf &
            "Cream|#c2a878" & vbLf &
            "Silver|#8e9aaf" & vbLf &
            "Gray|#6b7280" & vbLf &
            "Slate|#475569"
        Return all.Split(New String() {vbLf}, StringSplitOptions.RemoveEmptyEntries)
    End Function

    ' Every theme name for the dropdown (original themes first, then the extra colours, then Custom...)
    Public Function ThemeList() As String()
        Dim l As New List(Of String)
        l.AddRange(New String() {"Blue", "Green", "Orange", "Dark", "Elegant", "Rose", "Purple", "Teal", "Red", "Navy", "Ocean", "Gold", "Forest", "Coffee", "Sunset", "Midnight", "Charcoal"})
        For Each d As String In ExtraThemeData()
            l.Add(d.Substring(0, d.IndexOf("|"c)))
        Next
        l.Add("Black")
        l.Add("White")
        l.Add(MixItem)
        l.Add(CustomTheme)
        Return l.ToArray()
    End Function

    ' Main (accent) colour of a theme as #rrggbb, for the colour swatches in the dropdown. Blank for Custom...
    Public Function ThemeAccent(theme As String) As String
        If theme = CustomTheme OrElse theme = MixItem Then Return ""
        Dim a As String = "", hdr As String = "", bg As String = "", ink As String = "", card As String = ""
        Palette(theme, a, hdr, bg, ink, card)
        Return a
    End Function

    Private Function HexPart(h As String, i As Integer) As Integer
        Try
            Return Convert.ToInt32(h.Substring(1 + i * 2, 2), 16)
        Catch
            Return 0
        End Try
    End Function

    ' Mixes two #rrggbb colours (t = 0 gives c1, t = 1 gives c2)
    Private Function MixColor(c1 As String, c2 As String, t As Double) As String
        Dim r As Integer = CInt(HexPart(c1, 0) * (1 - t) + HexPart(c2, 0) * t)
        Dim g As Integer = CInt(HexPart(c1, 1) * (1 - t) + HexPart(c2, 1) * t)
        Dim b As Integer = CInt(HexPart(c1, 2) * (1 - t) + HexPart(c2, 2) * t)
        Return "#" & r.ToString("x2") & g.ToString("x2") & b.ToString("x2")
    End Function

    Private Function IsHexColor(s As String) As Boolean
        Return System.Text.RegularExpressions.Regex.IsMatch(s, "^#[0-9a-fA-F]{6}$")
    End Function

    ' ---------- Colour mixing: a theme can be "mix:#background,#text,#accent" ----------
    Public Const MixItem As String = "Mix colours..."

    Public Function IsMixTheme(theme As String) As Boolean
        If theme Is Nothing Then Return False
        Return System.Text.RegularExpressions.Regex.IsMatch(theme, "^mix:#[0-9a-fA-F]{6},#[0-9a-fA-F]{6},#[0-9a-fA-F]{6}$")
    End Function

    Public Function MixTheme(baseHex As String, inkHex As String, accentHex As String) As String
        Return ("mix:" & baseHex & "," & inkHex & "," & accentHex).ToLower()
    End Function

    ' Splits "mix:#bg,#text,#accent" into its three colours
    Public Sub SplitMix(theme As String, ByRef baseHex As String, ByRef inkHex As String, ByRef accentHex As String)
        Dim parts() As String = theme.Substring(4).Split(","c)
        baseHex = parts(0) : inkHex = parts(1) : accentHex = parts(2)
    End Sub

    ' Brightness 0 (black) to 1 (white), as used for contrast checks
    Public Function RelLum(hex As String) As Double
        Dim v(2) As Double
        For i As Integer = 0 To 2
            Dim c As Double = HexPart(hex, i) / 255.0
            If c <= 0.03928 Then
                v(i) = c / 12.92
            Else
                v(i) = Math.Pow((c + 0.055) / 1.055, 2.4)
            End If
        Next
        Return 0.2126 * v(0) + 0.7152 * v(1) + 0.0722 * v(2)
    End Function

    ' Contrast ratio between two colours (1 = identical, 21 = black on white)
    Public Function Contrast(c1 As String, c2 As String) As Double
        Dim l1 As Double = RelLum(c1), l2 As Double = RelLum(c2)
        If l1 < l2 Then
            Dim t As Double = l1 : l1 = l2 : l2 = t
        End If
        Return (l1 + 0.05) / (l2 + 0.05)
    End Function

    ' Works out header, page, text and card colours from the three mixed colours
    Private Sub MixPalette(theme As String, ByRef a As String, ByRef hdr As String, ByRef bg As String, ByRef ink As String, ByRef card As String)
        Dim b As String = "", t As String = "", ac As String = ""
        SplitMix(theme, b, t, ac)
        a = ac
        bg = b
        ink = t
        Dim light As Boolean = RelLum(b) >= 0.4
        If Contrast(b, t) < 4 Then
            If light Then ink = "#111111" Else ink = "#f2f2f2"
        End If
        If light Then
            If RelLum(ink) < 0.2 Then hdr = ink Else hdr = MixColor(ac, "#000000", 0.55)
            card = MixColor(b, "#ffffff", 0.55)
        Else
            hdr = MixColor(b, "#000000", 0.45)
            card = MixColor(b, "#ffffff", 0.08)
        End If
    End Sub

    ' Colours of any theme, so the Mix dialog can start from the theme already chosen and draw a preview
    Public Sub ThemePalette(theme As String, ByRef a As String, ByRef hdr As String, ByRef bg As String, ByRef ink As String, ByRef card As String)
        If theme = CustomTheme OrElse theme = MixItem Then theme = "Blue"
        Palette(theme, a, hdr, bg, ink, card)
    End Sub

    ' Gives the dark full-screen pages (Real Estate and cinematic) the mixed colours: darker colour = page, lighter colour = text and cream sections
    Private Function ApplyMixVars(page As String, theme As String, estate As Boolean) As String
        If Not IsMixTheme(theme) Then Return page
        Dim b As String = "", t As String = "", ac As String = ""
        SplitMix(theme, b, t, ac)
        Dim dk As String = b, lt As String = t
        If RelLum(dk) > RelLum(lt) Then
            Dim sw As String = dk : dk = lt : lt = sw
        End If
        If RelLum(dk) > 0.12 Then dk = MixColor(dk, "#000000", 0.75)
        If RelLum(lt) < 0.5 Then lt = MixColor(lt, "#ffffff", 0.85)
        Dim mut As String = "rgba(" & HexPart(lt, 0) & "," & HexPart(lt, 1) & "," & HexPart(lt, 2) & ",.62)"
        If estate Then
            page = page.Replace("--bg:#0a0b0f;--ink:#f2ede4;--mut:rgba(242,237,228,.62);--cream:#efe8da;--dk:#16130e;",
                                "--bg:" & dk & ";--ink:" & lt & ";--mut:" & mut & ";--cream:" & lt & ";--dk:" & dk & ";")
            page = page.Replace("<meta name='theme-color' content='#0a0b0f'>", "<meta name='theme-color' content='" & dk & "'>")
        Else
            page = page.Replace("--bg:#07070a;--ink:#f3f0ea;--mut:rgba(243,240,234,.62)}", "--bg:" & dk & ";--ink:" & lt & ";--mut:" & mut & "}")
            page = page.Replace("<meta name='theme-color' content='#07070a'>", "<meta name='theme-color' content='" & dk & "'>")
        End If
        Return page
    End Function

    Private Sub Palette(theme As String, ByRef a As String, ByRef hdr As String, ByRef bg As String, ByRef ink As String, ByRef card As String)
        If IsMixTheme(theme) Then
            MixPalette(theme, a, hdr, bg, ink, card)
            Return
        End If
        a = "#1e6fd9" : hdr = "#14407a" : bg = "#f4f8ff" : ink = "#222222" : card = "#ffffff"
        Select Case theme
            Case "Green" : a = "#2e8b57" : hdr = "#1d5b39" : bg = "#f3fbf6"
            Case "Orange" : a = "#e67e22" : hdr = "#a85a10" : bg = "#fff8f0"
            Case "Dark" : a = "#e0b04a" : hdr = "#111111" : bg = "#1c1c1c" : ink = "#eeeeee" : card = "#2b2b2b"
            Case "Elegant" : a = "#b08d57" : hdr = "#1c1c1c" : bg = "#faf7f2"
            Case "Rose" : a = "#d6336c" : hdr = "#7a1f45" : bg = "#fff5f8"
            Case "Purple" : a = "#7c3aed" : hdr = "#3b1d7a" : bg = "#f7f3ff"
            Case "Teal" : a = "#0f9d9a" : hdr = "#0b5d5b" : bg = "#f0fbfa"
            Case "Red" : a = "#d62828" : hdr = "#7a1010" : bg = "#fff5f5"
            Case "Navy" : a = "#2f5fd0" : hdr = "#0b1f4d" : bg = "#f2f5fc"
            Case "Ocean" : a = "#0284c7" : hdr = "#064e6b" : bg = "#f0f9ff"
            Case "Gold" : a = "#c9a227" : hdr = "#2b2208" : bg = "#fffbea"
            Case "Forest" : a = "#3d7a3d" : hdr = "#1e3a1e" : bg = "#f4f8f1"
            Case "Coffee" : a = "#8b5a2b" : hdr = "#3e2616" : bg = "#fbf5ee"
            Case "Sunset" : a = "#e8505b" : hdr = "#4a1942" : bg = "#fff6f0"
            Case "Midnight" : a = "#6c8cff" : hdr = "#0b0f1f" : bg = "#121626" : ink = "#e8ebf5" : card = "#1c2238"
            Case "Charcoal" : a = "#ff6b35" : hdr = "#151515" : bg = "#1a1a1a" : ink = "#f0f0f0" : card = "#262626"
            Case "Black" : a = "#6b7280" : hdr = "#000000" : bg = "#0d0d0d" : ink = "#f2f2f2" : card = "#1a1a1a"
            Case "White" : a = "#111827" : hdr = "#111827" : bg = "#ffffff" : ink = "#222222" : card = "#f6f6f6"
            Case Else
                Dim acc As String = ""
                If IsHexColor(theme) Then
                    acc = theme.ToLower()
                Else
                    For Each d As String In ExtraThemeData()
                        If d.StartsWith(theme & "|", StringComparison.OrdinalIgnoreCase) Then acc = d.Substring(d.IndexOf("|"c) + 1)
                    Next
                End If
                If acc <> "" Then
                    a = acc
                    hdr = MixColor(acc, "#000000", 0.55)
                    bg = MixColor(acc, "#ffffff", 0.94)
                End If
        End Select
    End Sub

    Private Function Fmt(d As Decimal) As String
        Return d.ToString("N0", CultureInfo.InvariantCulture)
    End Function

    Private Function CssUrl(src As String) As String
        Return "url(" & H(src.Replace(" ", "%20").Replace("(", "%28").Replace(")", "%29").Replace("'", "%27")) & ")"
    End Function

    Private Function BgStyle(src As String) As String
        If src = "" Then Return ""
        Return " style='background-image:" & CssUrl(src) & "'"
    End Function

    Private Function KindRows(dt As DataTable, kind As String) As DataRow()
        Return dt.Select("kind = '" & kind & "'")
    End Function

    Private Function IsOn(v As String) As Boolean
        Return v = "" OrElse v = "1" OrElse v.ToLower() = "true"
    End Function

    Private Function FixUrl(u As String) As String
        u = u.Trim()
        If u = "" Then Return ""
        If u.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return u
        Return "https://" & u
    End Function

    ' Budget / Mid-Range / Premium table built automatically from the product prices
    Private Function PriceGuide(prods As DataTable, cur As String) As String
        Dim list As New List(Of KeyValuePair(Of Decimal, String))
        For Each p As DataRow In prods.Rows
            Dim pr As Decimal = 0
            Decimal.TryParse(Db.Col(p, "price"), pr)
            If pr > 0 Then list.Add(New KeyValuePair(Of Decimal, String)(pr, Db.Col(p, "name")))
        Next
        If list.Count < 3 Then Return ""
        list.Sort(Function(x, y) x.Key.CompareTo(y.Key))
        Dim names() As String = {"Budget", "Mid-Range", "Premium"}
        Dim n As Integer = list.Count
        Dim sb As New StringBuilder()
        sb.AppendLine("<div class='tw'><table><tr><th>Tier</th><th>Price Range</th><th>Examples</th></tr>")
        For t As Integer = 0 To 2
            Dim s As Integer = (n * t) \ 3
            Dim en As Integer = ((n * (t + 1)) \ 3) - 1
            Dim ex As New List(Of String)
            For i As Integer = s To en
                If ex.Count < 5 AndAlso Not ex.Contains(list(i).Value) Then ex.Add(list(i).Value)
            Next
            sb.AppendLine("<tr><td><b>" & names(t) & "</b></td><td>" & H(cur) & " " & Fmt(list(s).Key) & " - " & Fmt(list(en).Key) & "</td><td>" & H(String.Join(", ", ex.ToArray())) & "</td></tr>")
        Next
        sb.AppendLine("</table></div>")
        sb.AppendLine("<p class='sub' style='margin-top:18px'>Overall range: " & H(cur) & " " & Fmt(list(0).Key) & " &rarr; " & H(cur) & " " & Fmt(list(n - 1).Key) & "</p>")
        Return sb.ToString()
    End Function

    Private Function IsFlag(v As String) As Boolean
        Return v = "1" OrElse v.ToLower() = "true"
    End Function

    ' Sorts frame files so frame2 comes before frame10
    Private Function NaturalKey(path As String) As String
        Return System.Text.RegularExpressions.Regex.Replace(System.IO.Path.GetFileName(path).ToLower(), "\d+", Function(m As System.Text.RegularExpressions.Match) m.Value.PadLeft(10, "0"c))
    End Function

    Private Function CompareNatural(x As String, y As String) As Integer
        Return String.CompareOrdinal(NaturalKey(x), NaturalKey(y))
    End Function

    Private Function FindFfmpeg() As String
        Try
            Dim local As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe")
            If File.Exists(local) Then Return local
            Dim pv As String = Environment.GetEnvironmentVariable("PATH")
            If pv IsNot Nothing Then
                For Each d As String In pv.Split(";"c)
                    Dim dd As String = d.Trim().Trim(""""c)
                    If dd <> "" Then
                        Dim cand As String = Path.Combine(dd, "ffmpeg.exe")
                        If File.Exists(cand) Then Return cand
                    End If
                Next
            End If
        Catch
        End Try
        Return ""
    End Function

    ' Turns a video into numbered JPG pictures (smooth scroll scrubbing). Returns True when pictures were made.
    Private Function ExtractFrames(ffmpeg As String, video As String, outDir As String) As Boolean
        Try
            Directory.CreateDirectory(outDir)
            ' sharp 1920 px WebP frames first (small files, crisp on big screens); JPG if this ffmpeg has no WebP encoder
            If RunFfmpeg(ffmpeg, "-y -loglevel error -i """ & video & """ -vf ""fps=24,scale='min(1920,iw)':-2"" -c:v libwebp -quality 78 """ & Path.Combine(outDir, "x%05d.webp") & """") AndAlso Directory.GetFiles(outDir, "*.webp").Length > 0 Then Return True
            RunFfmpeg(ffmpeg, "-y -loglevel error -i """ & video & """ -vf ""fps=24,scale='min(1920,iw)':-2"" -q:v 3 """ & Path.Combine(outDir, "x%05d.jpg") & """")
            Return Directory.GetFiles(outDir, "*.jpg").Length > 0
        Catch
            Return False
        End Try
    End Function

    Private Function RunFfmpeg(ffmpeg As String, args As String) As Boolean
        Try
            Dim psi As New System.Diagnostics.ProcessStartInfo(ffmpeg, args)
            psi.UseShellExecute = False
            psi.CreateNoWindow = True
            Using pr As System.Diagnostics.Process = System.Diagnostics.Process.Start(psi)
                If Not pr.WaitForExit(300000) Then
                    Try
                        pr.Kill()
                    Catch
                    End Try
                    Return False
                End If
                Return pr.ExitCode = 0
            End Using
        Catch
            Return False
        End Try
    End Function

    ' Copies the scroll video, or a folder of picture frames, into the site folder.
    ' Returns the web path (blank if nothing usable). For frames, the path is the frames folder and frameCount / frameExt are filled.
    ' subDir keeps several scenes apart. useFfmpeg converts a video file into frames when ffmpeg.exe is available.
    Private Function CopyMotionMedia(media As String, folder As String, ByRef isFrames As Boolean, ByRef frameCount As Integer, ByRef frameExt As String,
                                     Optional subDir As String = "frames", Optional maxFrames As Integer = 400, Optional useFfmpeg As Boolean = False) As String
        isFrames = False
        frameCount = 0
        frameExt = ""
        media = media.Trim()
        If media = "" Then Return ""
        If media.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return media
        Dim dir As String = Path.Combine(folder, "motion")
        If File.Exists(media) AndAlso useFfmpeg Then
            Dim ve As String = Path.GetExtension(media).ToLower()
            If ve = ".mp4" OrElse ve = ".webm" OrElse ve = ".mov" OrElse ve = ".m4v" Then
                Dim ff As String = FindFfmpeg()
                If ff <> "" Then
                    Dim tmp As String = Path.Combine(Path.GetTempPath(), "ws_frames_" & Guid.NewGuid().ToString("N"))
                    If ExtractFrames(ff, media, tmp) Then
                        Dim res As String = CopyMotionMedia(tmp, folder, isFrames, frameCount, frameExt, subDir, maxFrames, False)
                        Try
                            Directory.Delete(tmp, True)
                        Catch
                        End Try
                        If res <> "" Then Return res
                    Else
                        Try
                            If Directory.Exists(tmp) Then Directory.Delete(tmp, True)
                        Catch
                        End Try
                    End If
                End If
            End If
        End If
        If Directory.Exists(media) Then
            Dim files As New List(Of String)
            Dim useExt As String = ""
            For Each f As String In Directory.GetFiles(media)
                Dim e As String = Path.GetExtension(f).ToLower()
                If e = ".jpg" OrElse e = ".jpeg" OrElse e = ".png" OrElse e = ".webp" Then files.Add(f)
            Next
            If files.Count = 0 Then Return ""
            files.Sort(AddressOf CompareNatural)
            useExt = Path.GetExtension(files(0)).ToLower()
            Dim keep As New List(Of String)
            For Each f As String In files
                If Path.GetExtension(f).ToLower() = useExt Then keep.Add(f)
            Next
            ' long sequences are thinned out so the page stays quick to load
            Dim stepBy As Integer = 1
            If keep.Count > maxFrames Then stepBy = CInt(Math.Ceiling(keep.Count / CDbl(maxFrames)))
            Dim fdir As String = Path.Combine(dir, subDir)
            If Directory.Exists(fdir) Then Directory.Delete(fdir, True)
            Directory.CreateDirectory(fdir)
            Dim n As Integer = 0
            For i As Integer = 0 To keep.Count - 1 Step stepBy
                n += 1
                File.Copy(keep(i), Path.Combine(fdir, "f" & n.ToString("00000") & useExt), True)
            Next
            isFrames = True
            frameCount = n
            frameExt = useExt
            Return "motion/" & subDir & "/"
        End If
        If File.Exists(media) Then
            Directory.CreateDirectory(dir)
            Dim fname As String = subDir & "_" & SafeName(Path.GetFileNameWithoutExtension(media)) & Path.GetExtension(media).ToLower()
            File.Copy(media, Path.Combine(dir, fname), True)
            Return "motion/" & fname
        End If
        Return ""
    End Function

    ' Builds the cinematic scroll hero: one layer per scene, a text layer per scene and the progress dots.
    Private Sub BuildCinema(titles As List(Of String), captions As List(Of String), medias As List(Of String), folder As String,
                            ByRef sceneHtml As String, ByRef textHtml As String, ByRef dotsHtml As String)
        Dim sh As New StringBuilder()
        Dim th As New StringBuilder()
        Dim dh As New StringBuilder()
        For k As Integer = 0 To titles.Count - 1
            Dim m As String = medias(k).Trim()
            Dim e0 As String = Path.GetExtension(m).ToLower()
            Dim isVideo As Boolean = (e0 = ".mp4" OrElse e0 = ".webm" OrElse e0 = ".mov" OrElse e0 = ".m4v")
            Dim isF As Boolean = False
            Dim cnt As Integer = 0
            Dim ext As String = ""
            Dim src As String = ""
            Dim still As String = ""
            If m <> "" AndAlso (Directory.Exists(m) OrElse isVideo) Then
                src = CopyMotionMedia(m, folder, isF, cnt, ext, "scene" & (k + 1), 240, True)
            ElseIf m <> "" Then
                still = ImageSrc(m, folder)
            End If
            sh.Append("<div class='scene s" & k & "'>")
            If src <> "" AndAlso isF Then
                sh.Append("<canvas class='seq' data-dir='" & H(src) & "' data-count='" & cnt & "' data-ext='" & H(ext) & "'></canvas>")
            ElseIf src <> "" Then
                sh.Append("<video class='seq' src='" & H(src) & "' muted playsinline preload='auto'></video>")
            Else
                sh.Append("<div class='seq still'" & BgStyle(still) & "></div>")
            End If
            sh.AppendLine("</div>")
            If titles(k).Trim() <> "" OrElse captions(k).Trim() <> "" Then
                th.Append("<div class='ct'><div class='ci'>")
                If titles(k).Trim() <> "" Then th.Append("<h2>" & H(titles(k).Trim()) & "</h2>")
                If captions(k).Trim() <> "" Then th.Append("<p>" & H(captions(k).Trim()) & "</p>")
                th.AppendLine("</div></div>")
            Else
                th.AppendLine("<div class='ct'></div>")
            End If
            dh.Append("<button type='button' aria-label='Scene " & (k + 1) & "'></button>")
        Next
        sceneHtml = sh.ToString()
        textHtml = th.ToString()
        dotsHtml = dh.ToString()
    End Sub

    Private Function CubeHtml(cls As String) As String
        Return "<div class='cube " & cls & "'><i></i><i></i><i></i><i></i><i></i><i></i></div>"
    End Function

    ' CSS for the 3D motion features (added only when a feature is switched on)
    Private Function MotionCss() As String
        Return ".hero.hero3d{padding:0;background:none;position:relative}" &
        ".hero3d .stage{position:relative;min-height:600px;padding:120px 20px;display:flex;align-items:center;justify-content:center;overflow:hidden;perspective:1100px;background:#000}" &
        ".hero3d .hbg{position:absolute;top:-6%;left:-6%;right:-6%;bottom:-6%;z-index:0;background:linear-gradient(135deg,{HDR},{A}) center/cover no-repeat;transform:scale(1.08);transition:transform .25s ease-out}" &
        ".hero3d .hin{position:relative;z-index:3;transform-style:preserve-3d;transition:transform .2s ease-out;text-shadow:0 2px 18px rgba(0,0,0,.45)}" &
        ".hero3d .hin h1{transform:translateZ(70px)}.hero3d .hin p{transform:translateZ(35px)}.hero3d .hin .btn,.hero3d .hin .eyebrow{transform:translateZ(50px)}" &
        ".hero3d.tall.rot{height:230vh}.hero3d.tall.seq{height:320vh}" &
        ".hero3d.tall{overflow:visible}.hero3d.tall .stage{position:sticky;top:0;height:100vh;min-height:0;padding:0}" &
        ".hero3d.tall .hin{transition:none}" &
        ".hero3d .obj{position:absolute;z-index:1;width:min(560px,78vw);height:min(420px,56vh);border-radius:18px;background:linear-gradient(135deg,{A},{HDR}) center/cover no-repeat;box-shadow:0 40px 90px rgba(0,0,0,.55);transform:rotateY(-40deg) rotateX(16deg) scale(.75);filter:brightness(.55);will-change:transform}" &
        ".hero3d .seq{position:absolute;top:0;left:0;width:100%;height:100%;object-fit:cover;z-index:1}" &
        ".hero3d .shade{position:absolute;top:0;left:0;right:0;bottom:0;z-index:2;background:rgba(0,0,0,.3);pointer-events:none}" &
        ".hero3d .hint{position:absolute;left:0;right:0;bottom:22px;z-index:4;text-align:center;font-family:Arial,sans-serif;font-size:12px;letter-spacing:3px;text-transform:uppercase;animation:bob 1.6s ease-in-out infinite}" &
        ".hero3d .hint:after{content:'';display:block;width:1px;height:26px;background:#fff;margin:8px auto 0}" &
        "@keyframes bob{50%{transform:translateY(8px)}}" &
        ".cube{position:absolute;z-index:2;width:90px;height:90px;transform-style:preserve-3d;animation:spin 16s linear infinite;pointer-events:none}" &
        ".cube i{position:absolute;top:0;left:0;width:100%;height:100%;border:2px solid rgba(255,255,255,.7);background:rgba(255,255,255,.08)}" &
        ".cube i:nth-child(1){transform:translateZ(45px)}.cube i:nth-child(2){transform:rotateY(90deg) translateZ(45px)}.cube i:nth-child(3){transform:rotateY(180deg) translateZ(45px)}" &
        ".cube i:nth-child(4){transform:rotateY(-90deg) translateZ(45px)}.cube i:nth-child(5){transform:rotateX(90deg) translateZ(45px)}.cube i:nth-child(6){transform:rotateX(-90deg) translateZ(45px)}" &
        ".cube.c1{right:9%;top:22%}.cube.c2{left:8%;bottom:18%;width:54px;height:54px;animation-duration:11s;animation-direction:reverse}" &
        ".cube.c2 i{border-color:{A};background:rgba(255,255,255,.12)}" &
        "@keyframes spin{from{transform:rotateX(-24deg) rotateY(0)}to{transform:rotateX(-24deg) rotateY(360deg)}}" &
        ".t3d{position:relative;transition:transform .18s ease-out,box-shadow .25s;will-change:transform}" &
        ".t3d:hover{box-shadow:0 22px 44px rgba(0,0,0,.3)}" &
        ".look a.t3d{overflow:hidden}" &
        ".t3d:after{content:'';position:absolute;top:0;left:0;right:0;bottom:0;background:radial-gradient(circle at var(--gx,50%) var(--gy,50%),rgba(255,255,255,.25),transparent 55%);opacity:0;transition:opacity .25s;pointer-events:none}" &
        ".t3d:hover:after{opacity:1}" &
        ".rv{opacity:0;transform:perspective(900px) translate3d(0,50px,-90px) rotateX(14deg);transition:opacity .8s ease,transform .9s cubic-bezier(.2,.7,.2,1)}" &
        ".rv.in{opacity:1;transform:none}" &
        "@media(max-width:760px){.cube{display:none}.hero3d .obj{height:40vh}}" &
        "@media(prefers-reduced-motion:reduce){.hero3d.tall,.hero3d.tall.rot,.hero3d.tall.seq{height:auto}.hero3d.tall .stage{position:relative;height:auto;min-height:480px;padding:100px 20px}.cube,.hint{animation:none}.rv{opacity:1;transform:none}}"
    End Function

    ' JavaScript for the 3D motion features
    Private Function MotionJs() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("(function(){")
        sb.AppendLine("var rm=window.matchMedia&&window.matchMedia('(prefers-reduced-motion: reduce)').matches;")
        sb.AppendLine("var fine=window.matchMedia&&window.matchMedia('(hover: hover)').matches;")
        sb.AppendLine("var raf=window.requestAnimationFrame||function(f){setTimeout(f,16)};")
        sb.AppendLine("function clamp(v){return v<0?0:(v>1?1:v)}")
        sb.AppendLine("var cls=document.body.className;")
        sb.AppendLine("var hero=document.querySelector('.hero3d');")
        sb.AppendLine("if(hero){")
        sb.AppendLine("var mode=hero.getAttribute('data-mode');")
        sb.AppendLine("var st=hero.querySelector('.stage'),hin=hero.querySelector('.hin'),bg=hero.querySelector('.hbg');")
        sb.AppendLine("if(mode==='tilt'&&!rm&&fine){")
        sb.AppendLine("st.addEventListener('mousemove',function(e){")
        sb.AppendLine("var r=st.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;")
        sb.AppendLine("hin.style.transform='rotateX('+(-y*14)+'deg) rotateY('+(x*18)+'deg)';")
        sb.AppendLine("bg.style.transform='translate3d('+(-x*40)+'px,'+(-y*30)+'px,0) scale(1.1)';")
        sb.AppendLine("});")
        sb.AppendLine("st.addEventListener('mouseleave',function(){hin.style.transform='';bg.style.transform=''});")
        sb.AppendLine("}")
        sb.AppendLine("if(mode==='rotate'||mode==='seq'){")
        sb.AppendLine("var obj=hero.querySelector('.obj'),seq=hero.querySelector('.seq'),hint=hero.querySelector('.hint');")
        sb.AppendLine("var cv=(seq&&seq.tagName==='CANVAS')?seq:null,vid=(seq&&seq.tagName==='VIDEO')?seq:null;")
        sb.AppendLine("var frames=[],n=0,ctx=null,last=-1;")
        sb.AppendLine("var draw=function(i){")
        sb.AppendLine("var im=frames[i];")
        sb.AppendLine("if(!cv||!im||!im.complete||!im.naturalWidth)return;")
        sb.AppendLine("var d=window.devicePixelRatio||1,w=cv.clientWidth*d,h=cv.clientHeight*d;")
        sb.AppendLine("if(cv.width!==w||cv.height!==h){cv.width=w;cv.height=h}")
        sb.AppendLine("var s=Math.max(w/im.naturalWidth,h/im.naturalHeight),dw=im.naturalWidth*s,dh=im.naturalHeight*s;")
        sb.AppendLine("ctx.drawImage(im,(w-dw)/2,(h-dh)/2,dw,dh);")
        sb.AppendLine("};")
        sb.AppendLine("if(cv){")
        sb.AppendLine("ctx=cv.getContext('2d');")
        sb.AppendLine("n=parseInt(cv.getAttribute('data-count'),10)||0;")
        sb.AppendLine("var dir=cv.getAttribute('data-dir'),ext=cv.getAttribute('data-ext');")
        sb.AppendLine("for(var i=1;i<=n;i++){")
        sb.AppendLine("var im=new Image();")
        sb.AppendLine("(function(j,img){img.onload=function(){if(j===Math.max(last,0))draw(j)}})(i-1,im);")
        sb.AppendLine("im.src=dir+'f'+('00000'+i).slice(-5)+ext;")
        sb.AppendLine("frames.push(im);")
        sb.AppendLine("}")
        sb.AppendLine("}")
        sb.AppendLine("var update=function(){")
        sb.AppendLine("var r=hero.getBoundingClientRect(),span=hero.offsetHeight-window.innerHeight;")
        sb.AppendLine("var p=span>0?clamp(-r.top/span):0;")
        sb.AppendLine("if(obj){")
        sb.AppendLine("obj.style.transform='rotateY('+(-40+80*p)+'deg) rotateX('+(16-32*p)+'deg) scale('+(.75+.45*p)+')';")
        sb.AppendLine("obj.style.filter='brightness('+(.55+.45*p)+')';")
        sb.AppendLine("}")
        sb.AppendLine("if(hin){hin.style.opacity=clamp(1-p*2.2);hin.style.transform='translate3d(0,'+(-p*80)+'px,0)';hin.style.pointerEvents=p>.4?'none':''}")
        sb.AppendLine("if(hint)hint.style.opacity=clamp(1-p*5);")
        sb.AppendLine("if(cv&&n){var k=Math.min(n-1,Math.floor(p*n));if(k!==last){last=k;draw(k)}}")
        sb.AppendLine("if(vid&&vid.duration){var t=p*vid.duration;if(Math.abs(vid.currentTime-t)>.03)vid.currentTime=t}")
        sb.AppendLine("};")
        sb.AppendLine("if(rm){")
        sb.AppendLine("if(cv&&n){last=0}")
        sb.AppendLine("}else{")
        sb.AppendLine("var busy=false;")
        sb.AppendLine("var onScroll=function(){if(!busy){busy=true;raf(function(){busy=false;update()})}};")
        sb.AppendLine("window.addEventListener('scroll',onScroll,false);")
        sb.AppendLine("window.addEventListener('resize',function(){last=-1;onScroll()},false);")
        sb.AppendLine("if(vid){vid.addEventListener('loadedmetadata',update,false);vid.pause()}")
        sb.AppendLine("update();")
        sb.AppendLine("}")
        sb.AppendLine("}")
        sb.AppendLine("}")
        sb.AppendLine("if(cls.indexOf('m-tilt')>-1&&!rm&&fine){")
        sb.AppendLine("document.querySelectorAll('.card,.coll,.look a').forEach(function(el){")
        sb.AppendLine("el.classList.add('t3d');")
        sb.AppendLine("el.addEventListener('mousemove',function(e){")
        sb.AppendLine("var r=el.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;")
        sb.AppendLine("el.style.transform='perspective(800px) rotateX('+(-y*12)+'deg) rotateY('+(x*14)+'deg) translateZ(14px)';")
        sb.AppendLine("el.style.setProperty('--gx',((x+.5)*100)+'%');")
        sb.AppendLine("el.style.setProperty('--gy',((y+.5)*100)+'%');")
        sb.AppendLine("});")
        sb.AppendLine("el.addEventListener('mouseleave',function(){el.style.transform=''});")
        sb.AppendLine("});")
        sb.AppendLine("}")
        sb.AppendLine("if(cls.indexOf('m-reveal')>-1&&!rm&&'IntersectionObserver' in window){")
        sb.AppendLine("var io=new IntersectionObserver(function(es){")
        sb.AppendLine("es.forEach(function(en){if(en.isIntersecting){en.target.classList.add('in');io.unobserve(en.target)}});")
        sb.AppendLine("},{threshold:.1});")
        sb.AppendLine("document.querySelectorAll('section,.news,.ticker').forEach(function(s){")
        sb.AppendLine("if(s.parentNode&&s.parentNode.className==='news')return;")
        sb.AppendLine("s.classList.add('rv');")
        sb.AppendLine("io.observe(s);")
        sb.AppendLine("});")
        sb.AppendLine("}")
        sb.AppendLine("})();")
        Return sb.ToString()
    End Function

    ' CSS for the cinematic scroll hero (scenes, big titles, progress dots)
    Private Function CinemaCss() As String
        Return ".hero3d.cinema .scene{position:absolute;top:0;left:0;width:100%;height:100%;opacity:0;z-index:1;will-change:opacity,transform;transform-origin:50% 50%;overflow:hidden}" &
        ".hero3d.cinema .scene.s0{opacity:1}" &
        ".hero3d.cinema .scene .seq{position:absolute;top:0;left:0;width:100%;height:100%;object-fit:cover;z-index:auto}" &
        ".hero3d.cinema .seq.still{background:linear-gradient(135deg,{HDR},{A}) center/cover no-repeat}" &
        ".hero3d.cinema .shade{background:radial-gradient(ellipse at center,rgba(0,0,0,.05) 30%,rgba(0,0,0,.55) 100%),linear-gradient(rgba(0,0,0,.25),rgba(0,0,0,.35))}" &
        ".hero3d.cinema .ct{position:absolute;top:0;left:0;width:100%;height:100%;z-index:4;display:flex;align-items:center;justify-content:center;text-align:center;padding:0 6vw;color:#fff;pointer-events:none;opacity:0;visibility:hidden;will-change:transform,opacity,filter;box-sizing:border-box}" &
        ".hero3d.cinema .ct h2{margin:0;font-size:clamp(40px,9vw,140px);line-height:1;font-weight:800;letter-spacing:.06em;text-transform:uppercase;text-shadow:0 8px 60px rgba(0,0,0,.5)}" &
        ".hero3d.cinema .ct p{margin:20px auto 0;max-width:640px;font-size:clamp(14px,1.6vw,20px);letter-spacing:.05em;opacity:.92;text-shadow:0 2px 20px rgba(0,0,0,.6)}" &
        ".cin-prog{position:absolute;right:20px;top:50%;transform:translateY(-50%);z-index:5;display:flex;flex-direction:column;gap:14px}" &
        ".cin-prog button{width:10px;height:10px;padding:0;border-radius:50%;border:1px solid #fff;background:transparent;cursor:pointer;opacity:.6;transition:transform .3s,background .3s,opacity .3s}" &
        ".cin-prog button.on{background:#fff;opacity:1;transform:scale(1.4)}" &
        "@media(max-width:760px){.cin-prog{right:10px;gap:11px}.hero3d.cinema .ct h2{letter-spacing:.03em}}" &
        "@media(prefers-reduced-motion:reduce){.hero3d.cinema{height:auto!important}.hero3d.cinema .scene{display:none}.hero3d.cinema .scene.s0{display:block;opacity:1}.hero3d.cinema .ct,.cin-prog{display:none}}"
    End Function

    ' JavaScript for the cinematic scroll hero: eased scrubbing, scene crossfades, scroll-driven titles
    Private Function CinemaJs() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("(function(){")
        sb.AppendLine("var hero=document.querySelector('.hero3d.cinema');if(!hero)return;")
        sb.AppendLine("var rm=window.matchMedia&&window.matchMedia('(prefers-reduced-motion: reduce)').matches;")
        sb.AppendLine("var fine=window.matchMedia&&window.matchMedia('(hover: hover)').matches;")
        sb.AppendLine("var raf=window.requestAnimationFrame||function(f){setTimeout(f,16)};")
        sb.AppendLine("function clamp(v){return v<0?0:(v>1?1:v)}")
        sb.AppendLine("function ease(v){return v*v*(3-2*v)}")
        sb.AppendLine("var sceneEls=hero.querySelectorAll('.scene'),textEls=hero.querySelectorAll('.ct'),dots=hero.querySelectorAll('.cin-prog button');")
        sb.AppendLine("var hin=hero.querySelector('.hin'),hint=hero.querySelector('.hint'),st=hero.querySelector('.stage');")
        sb.AppendLine("var N=sceneEls.length,S=[],i,running=false,mx=0,my=0,tx=0,ty=0,lastDot=-1;")
        sb.AppendLine("function mk(el){var m=el.querySelector('.seq'),o={el:el,cv:null,vid:null,fr:[],n:0,ctx:null,go:false,shown:-1,dirty:true};")
        sb.AppendLine("if(m.tagName==='CANVAS'){o.cv=m;o.ctx=m.getContext('2d');o.n=parseInt(m.getAttribute('data-count'),10)||0}")
        sb.AppendLine("else if(m.tagName==='VIDEO'){o.vid=m;m.pause()}")
        sb.AppendLine("return o}")
        sb.AppendLine("function load(o){if(o.go)return;o.go=true;")
        sb.AppendLine("if(o.cv){var dir=o.cv.getAttribute('data-dir'),ext=o.cv.getAttribute('data-ext');")
        sb.AppendLine("for(var k=1;k<=o.n;k++){var im=new Image();im.onload=function(){o.dirty=true;need()};im.src=dir+'f'+('00000'+k).slice(-5)+ext;o.fr.push(im)}}")
        sb.AppendLine("else if(o.vid){o.vid.load()}}")
        sb.AppendLine("function draw(o,f){if(!o.cv||!o.n)return;")
        sb.AppendLine("var k=Math.round(f*(o.n-1)),im=o.fr[k];")
        sb.AppendLine("while((!im||!im.complete||!im.naturalWidth)&&k>0){k--;im=o.fr[k]}")
        sb.AppendLine("if(!im||!im.complete||!im.naturalWidth)return;")
        sb.AppendLine("if(k===o.shown&&!o.dirty)return;")
        sb.AppendLine("var d=Math.min(window.devicePixelRatio||1,2),w=Math.round(o.cv.clientWidth*d),h=Math.round(o.cv.clientHeight*d);")
        sb.AppendLine("if(o.cv.width!==w||o.cv.height!==h){o.cv.width=w;o.cv.height=h}")
        sb.AppendLine("var s=Math.max(w/im.naturalWidth,h/im.naturalHeight),dw=im.naturalWidth*s,dh=im.naturalHeight*s;")
        sb.AppendLine("o.ctx.drawImage(im,(w-dw)/2,(h-dh)/2,dw,dh);o.shown=k;o.dirty=false}")
        sb.AppendLine("function seek(o,f){var v=o.vid;if(!v||!v.duration||v.seeking)return;var t=f*v.duration;if(Math.abs(v.currentTime-t)>.04)v.currentTime=Math.min(t,v.duration-.05)}")
        sb.AppendLine("for(i=0;i<N;i++)S.push(mk(sceneEls[i]));")
        sb.AppendLine("function target(){var r=hero.getBoundingClientRect(),span=hero.offsetHeight-window.innerHeight;return span>0?clamp(-r.top/span):0}")
        sb.AppendLine("var tp=target(),cp=tp;")
        sb.AppendLine("function render(P){var x=P*N,cur=Math.min(N-1,Math.max(0,Math.floor(x)));")
        sb.AppendLine("for(i=0;i<N;i++){var o=S[i],lp=x-i,a=i===0?1:clamp((lp+.1)/.2),covered=(i<N-1&&x-(i+1)>=.1);")
        sb.AppendLine("if(i<=cur+1)load(o);")
        sb.AppendLine("var vis=(a>.001&&!covered);")
        sb.AppendLine("o.el.style.opacity=a;o.el.style.visibility=vis?'visible':'hidden';")
        sb.AppendLine("if(vis){var f=clamp(lp);")
        sb.AppendLine("o.el.style.transform='perspective(1400px) rotateY('+(mx*2.4)+'deg) rotateX('+(-my*2.4)+'deg) scale('+(1.07+.08*f)+')';")
        sb.AppendLine("if(o.cv)draw(o,f);else if(o.vid)seek(o,f)}")
        sb.AppendLine("var t=textEls[i],out=(i===N-1)?1:ease(clamp((.92-lp)/.2)),ta=ease(clamp((lp-.1)/.2))*out;")
        sb.AppendLine("if(ta<.01){t.style.opacity=0;t.style.visibility='hidden'}")
        sb.AppendLine("else{t.style.visibility='visible';t.style.opacity=ta;")
        sb.AppendLine("t.style.transform='translate3d(0,'+((.5-clamp(lp))*70)+'px,0) scale('+(.86+.28*clamp(lp))+')';")
        sb.AppendLine("t.style.filter='blur('+((1-ta)*12)+'px)'}}")
        sb.AppendLine("if(hin){var ha=clamp(1-x/.3);hin.style.opacity=ha;hin.style.transform='translate3d(0,'+(-x*120)+'px,0)';hin.style.pointerEvents=ha<.3?'none':''}")
        sb.AppendLine("if(hint)hint.style.opacity=clamp(1-x*6);")
        sb.AppendLine("if(dots.length&&cur!==lastDot){lastDot=cur;for(var d=0;d<dots.length;d++)dots[d].className=(d===cur)?'on':''}}")
        sb.AppendLine("function tick(){running=false;tp=target();cp+=(tp-cp)*.14;if(Math.abs(tp-cp)<.00025)cp=tp;")
        sb.AppendLine("mx+=(tx-mx)*.08;my+=(ty-my)*.08;var moving=(Math.abs(tx-mx)>.002||Math.abs(ty-my)>.002);")
        sb.AppendLine("render(cp);if(cp!==tp||moving)need()}")
        sb.AppendLine("function need(){if(!running){running=true;raf(tick)}}")
        sb.AppendLine("if(rm){load(S[0]);need();return}")
        sb.AppendLine("window.addEventListener('scroll',need,false);")
        sb.AppendLine("window.addEventListener('resize',function(){for(var k=0;k<N;k++)S[k].dirty=true;need()},false);")
        sb.AppendLine("if(fine&&st){st.addEventListener('mousemove',function(e){var r=st.getBoundingClientRect();tx=(e.clientX-r.left)/r.width-.5;ty=(e.clientY-r.top)/r.height-.5;need()});")
        sb.AppendLine("st.addEventListener('mouseleave',function(){tx=0;ty=0;need()})}")
        sb.AppendLine("for(i=0;i<dots.length;i++)(function(j){dots[j].addEventListener('click',function(){var top=hero.getBoundingClientRect().top+window.pageYOffset,span=hero.offsetHeight-window.innerHeight;window.scrollTo(0,top+span*((j+.5)/N))})})(i);")
        sb.AppendLine("for(i=0;i<N;i++)if(S[i].vid)S[i].vid.addEventListener('loadedmetadata',need,false);")
        sb.AppendLine("need();")
        sb.AppendLine("})();")
        Return sb.ToString()
    End Function

    ' Templates that use products, sections and the one-page layout
    Public Function IsStoreTemplate(tpl As String) As Boolean
        Return tpl = "Real Estate" OrElse tpl = "Shop" OrElse tpl = "Restaurant" OrElse tpl = "Portfolio" OrElse tpl = "Business" OrElse tpl = "School" OrElse tpl = "Hospital" OrElse tpl = "Organisation"
    End Function

    ' Section titles and button words for each template (Shop wording is the default)
    Private Function Labels(tpl As String) As Dictionary(Of String, String)
        Dim d As New Dictionary(Of String, String)
        d("navColl") = "Collections"
        d("navShop") = "Shop"
        d("navLook") = "Lookbook"
        d("cta") = "Shop Now"
        d("heroBtn") = "Shop the Collection &rarr;"
        d("heroBtn2") = "Explore Collections"
        d("collEyebrow") = "Discover"
        d("collTitle") = "Our Collections"
        d("collSub") = "Explore our handpicked edit."
        d("shopEyebrow") = "Featured Pieces"
        d("shopTitle") = "The Collection"
        d("lookEyebrow") = "Lookbook " & DateTime.Now.Year
        d("lookTitle") = "Styled by Season"
        d("lookSub") = "Outfit ideas to inspire your next look."
        d("lookBtn") = "View Lookbook &rarr;"
        d("orderBtn") = "Order via WhatsApp"
        d("enquireBtn") = "Enquire"
        d("waTitle") = "Order via WhatsApp"
        d("waIntro") = "Ready to shop? Message us directly for:"
        d("perk1") = "Instant product inquiries"
        d("perk2") = "Price confirmations"
        d("perk3") = "Order placement &amp; delivery details"
        d("footWa") = "WhatsApp Orders"
        Select Case tpl
            Case "Restaurant"
                d("navColl") = "Specials"
                d("navShop") = "Menu"
                d("navLook") = "Gallery"
                d("cta") = "View Menu"
                d("heroBtn") = "See the Menu &rarr;"
                d("heroBtn2") = "Today's Specials"
                d("collEyebrow") = "Taste"
                d("collTitle") = "Menu Categories"
                d("collSub") = "Pick a category to see what is cooking."
                d("shopEyebrow") = "Fresh &amp; Made to Order"
                d("shopTitle") = "Our Menu"
                d("lookEyebrow") = "Gallery"
                d("lookTitle") = "From Our Kitchen"
                d("lookSub") = "A little taste of what to expect."
                d("lookBtn") = "Book a Table &rarr;"
                d("orderBtn") = "Order on WhatsApp"
                d("waTitle") = "Order or Reserve"
                d("waIntro") = "Hungry? Message us directly for:"
                d("perk1") = "Table reservations"
                d("perk2") = "Takeaway &amp; delivery orders"
                d("perk3") = "Catering and party enquiries"
                d("footWa") = "Orders &amp; Reservations"
            Case "Portfolio"
                d("navColl") = "Services"
                d("navShop") = "Packages"
                d("navLook") = "Work"
                d("cta") = "Hire Me"
                d("heroBtn") = "See Packages &rarr;"
                d("heroBtn2") = "My Services"
                d("collEyebrow") = "What I Do"
                d("collTitle") = "Services"
                d("collSub") = "Ways I can help you."
                d("shopEyebrow") = "Rates"
                d("shopTitle") = "Packages &amp; Rates"
                d("lookEyebrow") = "Portfolio"
                d("lookTitle") = "Selected Work"
                d("lookSub") = "A few projects I am proud of."
                d("lookBtn") = "Start a Project &rarr;"
                d("orderBtn") = "Book on WhatsApp"
                d("enquireBtn") = "Book Now"
                d("waTitle") = "Let's Work Together"
                d("waIntro") = "Tell me about your project:"
                d("perk1") = "Free consultation"
                d("perk2") = "Quick replies"
                d("perk3") = "Custom quotes"
                d("footWa") = "Start a Project"
            Case "Business"
                d("navColl") = "Services"
                d("navShop") = "Pricing"
                d("navLook") = "Projects"
                d("cta") = "Get a Quote"
                d("heroBtn") = "View Our Pricing &rarr;"
                d("heroBtn2") = "Our Services"
                d("collEyebrow") = "What We Do"
                d("collTitle") = "Our Services"
                d("collSub") = "Solutions built around your needs."
                d("shopEyebrow") = "Plans"
                d("shopTitle") = "Packages &amp; Pricing"
                d("lookEyebrow") = "Our Work"
                d("lookTitle") = "Recent Projects"
                d("lookSub") = "Results we have delivered for clients."
                d("lookBtn") = "Discuss Your Project &rarr;"
                d("orderBtn") = "Get a Quote on WhatsApp"
                d("enquireBtn") = "Get a Quote"
                d("waTitle") = "Request a Quote"
                d("waIntro") = "Message us directly for:"
                d("perk1") = "Free no-obligation quotes"
                d("perk2") = "Fast response"
                d("perk3") = "Project planning and support"
                d("footWa") = "Request a Quote"
            Case "School"
                d("navColl") = "Departments"
                d("navShop") = "Programmes"
                d("navLook") = "Campus Life"
                d("cta") = "Apply Now"
                d("heroBtn") = "View Programmes &rarr;"
                d("heroBtn2") = "Our Departments"
                d("collEyebrow") = "Learn"
                d("collTitle") = "Departments"
                d("collSub") = "Find your path."
                d("shopEyebrow") = "Admissions"
                d("shopTitle") = "Programmes &amp; Fees"
                d("lookEyebrow") = "Gallery"
                d("lookTitle") = "Life at School"
                d("lookSub") = "Moments from our campus."
                d("lookBtn") = "Visit Us &rarr;"
                d("orderBtn") = "Apply on WhatsApp"
                d("enquireBtn") = "Apply Now"
                d("waTitle") = "Admissions Desk"
                d("waIntro") = "Message us about:"
                d("perk1") = "Admissions"
                d("perk2") = "Fees and term dates"
                d("perk3") = "School visits"
                d("footWa") = "Admissions"
            Case "Hospital"
                d("navColl") = "Departments"
                d("navShop") = "Services"
                d("navLook") = "Facilities"
                d("cta") = "Book a Visit"
                d("heroBtn") = "Our Services &rarr;"
                d("heroBtn2") = "Departments"
                d("collEyebrow") = "Care"
                d("collTitle") = "Departments"
                d("collSub") = "Specialist care for your family."
                d("shopEyebrow") = "Treatment"
                d("shopTitle") = "Services &amp; Charges"
                d("lookEyebrow") = "Facilities"
                d("lookTitle") = "Our Facilities"
                d("lookSub") = "Where we care for you."
                d("lookBtn") = "Contact Us &rarr;"
                d("orderBtn") = "Book on WhatsApp"
                d("enquireBtn") = "Book Now"
                d("waTitle") = "Book an Appointment"
                d("waIntro") = "Message us about:"
                d("perk1") = "Appointments"
                d("perk2") = "Visiting hours"
                d("perk3") = "General enquiries"
                d("footWa") = "Appointments"
            Case "Organisation"
                d("navColl") = "Programmes"
                d("navShop") = "Get Involved"
                d("navLook") = "Gallery"
                d("cta") = "Join Us"
                d("heroBtn") = "Get Involved &rarr;"
                d("heroBtn2") = "Our Programmes"
                d("collEyebrow") = "What We Do"
                d("collTitle") = "Our Programmes"
                d("collSub") = "How we serve."
                d("shopEyebrow") = "Take Part"
                d("shopTitle") = "Events &amp; Giving"
                d("lookEyebrow") = "Gallery"
                d("lookTitle") = "Our Community"
                d("lookSub") = "Moments we share."
                d("lookBtn") = "Contact Us &rarr;"
                d("orderBtn") = "Join on WhatsApp"
                d("enquireBtn") = "Enquire"
                d("waTitle") = "Talk to Us"
                d("waIntro") = "Message us about:"
                d("perk1") = "Membership"
                d("perk2") = "Events"
                d("perk3") = "Support and donations"
                d("footWa") = "Contact Us"
        End Select
        Return d
    End Function

    ' Layout tweaks that make each template look different
    Private Function TemplateCss(tpl As String) As String
        Select Case tpl
            Case "Restaurant"
                Return ".t-restaurant .grid{grid-template-columns:repeat(auto-fill,minmax(360px,1fr));gap:16px}" &
                ".t-restaurant .card{flex-direction:row;align-items:stretch}" &
                ".t-restaurant .card .img{width:130px;min-height:130px;height:auto;flex:none;font-size:40px}" &
                ".t-restaurant .card .body{justify-content:center}" &
                ".t-restaurant .price{margin-bottom:8px}.t-restaurant .card .btn{align-self:flex-start;margin-top:6px;padding:7px 16px}" &
                ".t-restaurant .badge{left:auto;right:10px}.t-restaurant .coll{height:220px}" &
                "@media(max-width:760px){.t-restaurant .grid{grid-template-columns:1fr}}"
            Case "Portfolio"
                Return ".t-portfolio .look{grid-template-columns:repeat(auto-fit,minmax(260px,1fr))}.t-portfolio .look a{height:340px}" &
                ".t-portfolio .hero h1{letter-spacing:2px}.t-portfolio .card .img{height:190px}.t-portfolio .price{font-size:16px}" &
                ".t-portfolio .coll{height:200px}.t-portfolio h2{letter-spacing:1px}"
            Case "Business"
                Return ".t-business .card .img{height:170px}.t-business .coll{height:210px}.t-business .coll h3{font-size:20px}" &
                ".t-business .grid{grid-template-columns:repeat(auto-fill,minmax(260px,1fr))}" &
                ".t-business{font-family:Arial,Helvetica,sans-serif}.t-business h1,.t-business h2,.t-business h3{font-weight:bold}"
        End Select
        Return ""
    End Function

    ' Particle Portrait hero: the Hero image is sampled here (System.Drawing) into a few thousand coloured points, so the page needs no image at all
    Private Function BuildParticles(img As String) As String
        img = img.Trim()
        If img = "" Then Return ""
        Try
            Dim src As Bitmap
            If img.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then
                Using wc As New WebClient()
                    Using ms As New MemoryStream(wc.DownloadData(img))
                        Using tmp As New Bitmap(ms)
                            src = New Bitmap(tmp)
                        End Using
                    End Using
                End Using
            ElseIf File.Exists(img) Then
                Using tmp As New Bitmap(img)
                    src = New Bitmap(tmp)
                End Using
            Else
                Return ""
            End If
            Dim maxSide As Double = 240.0
            Dim cw As Integer = 0, ch As Integer = 0
            Dim pts As New List(Of Integer())
            Dim bright As New List(Of Integer())
            ' pass 1 samples at 240 points across; if the subject has too many points, pass 2 samples a coarser grid so the dots stay evenly spaced
            For pass As Integer = 1 To 2
                Dim k As Double = maxSide / Math.Max(src.Width, src.Height)
                cw = Math.Max(8, CInt(src.Width * k))
                ch = Math.Max(8, CInt(src.Height * k))
                Dim sm As New Bitmap(cw, ch)
                Using g As Graphics = Graphics.FromImage(sm)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.DrawImage(src, 0, 0, cw, ch)
                End Using
                ' background colour = average of the four corners
                Dim br As Integer = 0, bg As Integer = 0, bb As Integer = 0, bn As Integer = 0
                For Each cx As Integer In New Integer() {0, cw - 6}
                    For Each cy As Integer In New Integer() {0, ch - 6}
                        For yy As Integer = cy To cy + 5
                            For xx As Integer = cx To cx + 5
                                Dim q As Color = sm.GetPixel(xx, yy)
                                br += q.R : bg += q.G : bb += q.B : bn += 1
                            Next
                        Next
                    Next
                Next
                br \= bn : bg \= bn : bb \= bn
                pts = New List(Of Integer())
                bright = New List(Of Integer())
                For y As Integer = 0 To ch - 1
                    For x As Integer = 0 To cw - 1
                        Dim c As Color = sm.GetPixel(x, y)
                        Dim dr As Integer = c.R - br, dg As Integer = c.G - bg, db As Integer = c.B - bb
                        Dim dist As Double = Math.Sqrt(dr * dr + dg * dg + db * db)
                        Dim lum As Integer = CInt(0.3 * c.R + 0.59 * c.G + 0.11 * c.B)
                        Dim pt() As Integer = {x, y, c.R, c.G, c.B}
                        If dist > 55 Then pts.Add(pt)
                        If lum > 40 Then bright.Add(pt)
                    Next
                Next
                sm.Dispose()
                Dim total0 As Integer = cw * ch
                ' no clear subject against a plain background: use every lit pixel instead
                If pts.Count < total0 * 0.04 OrElse pts.Count > total0 * 0.9 Then pts = bright
                If pass = 1 AndAlso pts.Count > 7500 Then
                    maxSide = Math.Max(60.0, 240.0 * Math.Sqrt(7000.0 / pts.Count))
                Else
                    Exit For
                End If
            Next
            src.Dispose()
            If pts.Count < 100 Then Return ""
            Dim stepN As Integer = Math.Max(1, CInt(Math.Ceiling(pts.Count / 7000.0)))
            Dim sb As New StringBuilder()
            sb.Append(cw & "," & ch & "|")
            For i As Integer = 0 To pts.Count - 1
                Dim p() As Integer = pts(i)
                If stepN > 1 AndAlso ((p(0) * 31 + p(1) * 17) Mod stepN) <> 0 Then Continue For
                sb.Append(p(0).ToString("x2") & p(1).ToString("x2"))
                For j As Integer = 2 To 4
                    sb.Append(Math.Min(255, CInt(p(j) * 1.25 + 12)).ToString("x2"))
                Next
            Next
            Return sb.ToString()
        Catch
            Return ""
        End Try
    End Function

    Private Function ParticleCss() As String
        Return ".hero.pp{position:relative;overflow:hidden;min-height:92vh;display:flex;align-items:center;text-align:left;padding:90px 6vw;background:radial-gradient(circle at 72% 45%,{HDR},#060607 72%)}" &
        ".hero.pp canvas{position:absolute;left:0;top:0;width:100%;height:100%;z-index:1}" &
        ".hero.pp .ppin{position:relative;z-index:2;max-width:460px;pointer-events:none}.hero.pp .ppin a{pointer-events:auto}" &
        ".hero.pp .eyebrow{text-align:left}.hero.pp h1{font-size:54px;line-height:1.05}.hero.pp p{margin:14px 0 26px}" &
        "@media(max-width:760px){.hero.pp{align-items:flex-end;padding:60px 6vw 40px}.hero.pp h1{font-size:36px}}"
    End Function

    Private Function ParticleJs() As String
        Return "(function(){" &
        "var c=document.getElementById('pp');if(!c||typeof PP==='undefined')return;" &
        "var x=c.getContext('2d'),hd=PP.split('|'),dm=hd[0].split(','),cw=+dm[0],ch=+dm[1],s=hd[1],n=Math.floor(s.length/10),P=[],i;" &
        "for(i=0;i<n;i++){var o=i*10;P.push({gx:parseInt(s.substr(o,2),16),gy:parseInt(s.substr(o+2,2),16),c:'rgb('+parseInt(s.substr(o+4,2),16)+','+parseInt(s.substr(o+6,2),16)+','+parseInt(s.substr(o+8,2),16)+')',x:-1,y:-1,vx:0,vy:0,hx:0,hy:0})}" &
        "var W=0,H=0,D=1,sc=1,mx=-999,my=-999,on=true,calm=!!(window.matchMedia&&matchMedia('(prefers-reduced-motion: reduce)').matches);" &
        "function lay(){var r=c.parentNode.getBoundingClientRect();D=Math.min(window.devicePixelRatio||1,2);W=r.width;H=r.height;c.width=W*D;c.height=H*D;" &
        "var wide=W>760,pi=c.parentNode.querySelector('.ppin'),tp=wide?0:60,av=(wide?H:Math.max(H*0.35,H-(pi?pi.offsetHeight:0)-70))-tp;sc=Math.min(av*0.92/ch,(wide?W*0.56:W*0.95)/cw);var ox=wide?W-cw*sc-W*0.06:(W-cw*sc)/2,oy=tp+(av-ch*sc)/2;" &
        "for(i=0;i<n;i++){var p=P[i];p.hx=ox+p.gx*sc;p.hy=oy+p.gy*sc;if(p.x<0||calm){p.x=calm?p.hx:Math.random()*W;p.y=calm?p.hy:Math.random()*H}}}" &
        "function frame(){x.setTransform(D,0,0,D,0,0);x.clearRect(0,0,W,H);var rr=Math.max(70,sc*14),r2=rr*rr,sz=Math.max(1.4,sc*0.62);" &
        "for(i=0;i<n;i++){var p=P[i],dx=p.x-mx,dy=p.y-my,d2=dx*dx+dy*dy;" &
        "if(d2<r2&&d2>0.01){var d=Math.sqrt(d2),f=(1-d/rr)*6;p.vx+=dx/d*f;p.vy+=dy/d*f}" &
        "p.vx+=(p.hx-p.x)*0.045;p.vy+=(p.hy-p.y)*0.045;p.vx*=0.84;p.vy*=0.84;p.x+=p.vx;p.y+=p.vy;x.fillStyle=p.c;x.fillRect(p.x,p.y,sz,sz)}" &
        "if(!calm&&on)requestAnimationFrame(frame)}" &
        "lay();frame();" &
        "window.addEventListener('resize',function(){lay();if(calm)frame()});" &
        "var hero=c.parentNode;" &
        "hero.addEventListener('pointermove',function(e){var r=hero.getBoundingClientRect();mx=e.clientX-r.left;my=e.clientY-r.top});" &
        "hero.addEventListener('pointerleave',function(){mx=-999;my=-999});" &
        "if(window.IntersectionObserver){new IntersectionObserver(function(e){var was=on;on=e[0].isIntersecting;if(on&&!was&&!calm)requestAnimationFrame(frame)}).observe(hero)}" &
        "})();"
    End Function

    ' Rail and Shelf product displays (the Product display option on the 3D Motion tab)
    Private Function DisplayCss() As String
        Return ".railwrap{position:relative;display:flex;align-items:center;gap:8px}" &
        ".rail{position:relative;flex:1;min-width:0}" &
        ".rod{position:absolute;left:0;right:0;top:34px;height:8px;border-radius:6px;background:linear-gradient(#d4d4d4,#6d6d6d);box-shadow:0 3px 6px rgba(0,0,0,.25);z-index:2}" &
        ".track{display:flex;gap:26px;overflow-x:auto;padding:30px 14px 26px;cursor:grab;scrollbar-width:none;-webkit-overflow-scrolling:touch}" &
        ".track::-webkit-scrollbar{display:none}.track.drag{cursor:grabbing;user-select:none}" &
        ".rail .card{flex:0 0 220px;background:transparent;box-shadow:none;border-radius:0;overflow:visible;text-align:center;cursor:pointer;transform-origin:50% 0}" &
        ".hook{display:block;position:relative;z-index:3;width:16px;height:16px;margin:0 auto;border:3px solid #8a8a8a;border-radius:50%;border-bottom-color:transparent}" &
        ".hook::after{content:'';position:absolute;left:50%;top:10px;width:150px;height:5px;margin-left:-75px;border-radius:4px;background:#8a8a8a}" &
        ".rail .card .img{height:300px;margin-top:12px;border-radius:6px;box-shadow:0 8px 18px rgba(0,0,0,.22)}" &
        ".rail .card .body{padding:10px 4px}.rail .card h3{font-size:17px}.rail .price{margin-bottom:0}" &
        ".rail .badge{top:34px}" &
        "@keyframes swing{0%{transform:rotate(0)}25%{transform:rotate(3deg)}55%{transform:rotate(-2.2deg)}80%{transform:rotate(1deg)}100%{transform:rotate(0)}}" &
        ".rail .card:hover{animation:swing 1.1s ease-in-out}" &
        ".rbtn{flex:none;width:42px;height:42px;border-radius:50%;border:1px solid {A};background:{CARD};color:{INK};font-size:24px;line-height:1;cursor:pointer}.rbtn:hover{background:{A};color:#fff}" &
        ".shelf{display:grid;grid-template-columns:repeat(auto-fill,minmax(210px,1fr));gap:12px;padding:12px;background:{HDR};border-radius:6px;box-shadow:0 8px 24px rgba(0,0,0,.25)}" &
        ".shelf .card{background:{CARD};border-radius:2px;box-shadow:inset 0 10px 18px rgba(0,0,0,.28);padding:16px 12px 12px;text-align:center;cursor:pointer;overflow:visible}" &
        ".shelf .card .img{height:180px;background-color:transparent;background-size:contain;background-repeat:no-repeat;background-position:center;filter:drop-shadow(0 8px 8px rgba(0,0,0,.3));transition:transform .3s}" &
        ".shelf .card:hover .img{transform:translateY(-6px) scale(1.06)}" &
        ".shelf .card .body{padding:10px 0 0}.shelf .card h3{font-size:15px}.shelf .price{font-size:14px;margin:0}" &
        ".card.it:focus-visible{outline:2px solid {A};outline-offset:3px}" &
        ".pop{position:fixed;left:0;top:0;right:0;bottom:0;background:rgba(0,0,0,.6);display:none;align-items:center;justify-content:center;z-index:50;padding:16px}.pop.on{display:flex}" &
        ".pbox{position:relative;display:grid;grid-template-columns:1fr 1fr;width:min(720px,100%);max-height:90vh;overflow:auto;background:{BG};color:{INK};border-radius:12px}" &
        ".pimg{min-height:340px;background:{CARD} center/contain no-repeat}" &
        ".ptx{padding:28px 24px;display:flex;flex-direction:column;justify-content:center;gap:6px;align-items:flex-start}.ptx h3{margin:0;font-size:26px}" &
        ".ptx small{font-family:Arial,sans-serif;letter-spacing:1px;text-transform:uppercase;opacity:.6}.ptx .price{margin:0 0 8px}" &
        ".px{position:absolute;top:10px;right:10px;width:36px;height:36px;border-radius:50%;border:0;background:rgba(0,0,0,.55);color:#fff;font-size:22px;line-height:1;cursor:pointer;z-index:2}" &
        "@media(max-width:620px){.shelf{grid-template-columns:repeat(2,1fr);gap:8px;padding:8px}.shelf .card .img{height:150px}.pbox{grid-template-columns:1fr}.pimg{min-height:240px}.rail .card{flex-basis:180px}.rail .card .img{height:240px}.rbtn{display:none}}" &
        "@media(prefers-reduced-motion:reduce){.rail .card:hover{animation:none}.shelf .card .img{transition:none}}"
    End Function

    Private Function DisplayJs() As String
        Return "(function(){" &
        "var pop=document.getElementById('pop');if(!pop)return;" &
        "var moved=false,im=pop.querySelector('.pimg'),sm=pop.querySelector('small'),h=pop.querySelector('h3'),pr=pop.querySelector('.price'),bt=pop.querySelector('.btn');" &
        "function openP(c){var s=c.getAttribute('data-img')||'';im.style.backgroundImage=s?'url('+s.replace(/ /g,'%20').replace(/\(/g,'%28').replace(/\)/g,'%29').replace(/'/g,'%27')+')':'none';" &
        "sm.textContent=c.getAttribute('data-cat')||'';h.textContent=c.getAttribute('data-name')||'';pr.textContent=c.getAttribute('data-price')||'';" &
        "var l=c.getAttribute('data-link');if(l){bt.href=l;bt.textContent=c.getAttribute('data-btn')||'Order';bt.style.display=''}else{bt.style.display='none'}" &
        "pop.className='pop on'}" &
        "function closeP(){pop.className='pop'}" &
        "document.querySelectorAll('.card.it').forEach(function(c){c.addEventListener('click',function(){if(!moved)openP(c)});c.addEventListener('keydown',function(e){if(e.key==='Enter')openP(c)})});" &
        "pop.addEventListener('click',function(e){if(e.target===pop||e.target.className==='px')closeP()});" &
        "document.addEventListener('keydown',function(e){if(e.key==='Escape')closeP()});" &
        "var tr=document.querySelector('.track');" &
        "if(tr){var down=false,sx=0,sl=0;" &
        "tr.addEventListener('pointerdown',function(e){if(e.pointerType!=='mouse')return;down=true;moved=false;sx=e.clientX;sl=tr.scrollLeft});" &
        "window.addEventListener('pointermove',function(e){if(!down)return;var d=e.clientX-sx;if(Math.abs(d)>5){moved=true;tr.classList.add('drag')}tr.scrollLeft=sl-d});" &
        "window.addEventListener('pointerup',function(){if(!down)return;down=false;tr.classList.remove('drag');setTimeout(function(){moved=false},0)});" &
        "document.querySelectorAll('.rbtn').forEach(function(b){b.addEventListener('click',function(){tr.scrollBy({left:(b.classList.contains('l')?-1:1)*tr.clientWidth*0.8,behavior:'smooth'})})});" &
        "}" &
        "})();"
    End Function

    Private Function ShopCss() As String
        Return "*{box-sizing:border-box}html{scroll-behavior:smooth}" &
        "body{margin:0;font-family:Georgia,'Times New Roman',serif;background:{BG};color:{INK};line-height:1.65}" &
        "a{color:inherit}h1,h2,h3{font-weight:normal}" &
        "header{position:sticky;top:0;z-index:20;background:{HDR};color:#fff;display:flex;align-items:center;justify-content:space-between;padding:12px 28px;flex-wrap:wrap;gap:10px}" &
        ".logo{text-decoration:none;color:#fff;font-size:22px;letter-spacing:1px;line-height:1.15}.logo small{display:block;font-family:Arial,sans-serif;font-size:10px;letter-spacing:2px;text-transform:uppercase;opacity:.7}" &
        "nav{display:flex;flex-wrap:wrap;align-items:center}nav a{color:#fff;text-decoration:none;margin:0 12px;font-family:Arial,sans-serif;font-size:12px;letter-spacing:1.5px;text-transform:uppercase}" &
        ".cta{background:{A};color:#fff;padding:9px 20px;border-radius:30px;text-decoration:none;font-family:Arial,sans-serif;font-size:12px;letter-spacing:1px;text-transform:uppercase}" &
        ".hero{color:#fff;text-align:center;padding:120px 20px;background:linear-gradient(135deg,{HDR},{A}) center/cover no-repeat}" &
        ".eyebrow{font-family:Arial,sans-serif;font-size:12px;letter-spacing:3px;text-transform:uppercase;color:{A};text-align:center;margin-bottom:6px}.hero .eyebrow{color:#fff;opacity:.9}" &
        ".hero h1{font-size:48px;margin:10px 0 4px}.hero h1 em{display:block;font-size:30px}.hero p{max-width:640px;margin:14px auto 26px;font-size:18px}" &
        ".btn{display:inline-block;background:{A};color:#fff;padding:12px 26px;border-radius:30px;text-decoration:none;font-family:Arial,sans-serif;margin:4px;border:0;cursor:pointer;font-size:14px}.btn.alt{background:transparent;border:1px solid #fff}" &
        "section{max-width:1100px;margin:0 auto;padding:64px 20px}" &
        "h2{font-size:34px;text-align:center;margin:0 0 10px}.sub{text-align:center;opacity:.75;max-width:640px;margin:0 auto 30px}" &
        ".ticker{overflow:hidden;white-space:nowrap;background:{CARD};border-top:1px solid {A};border-bottom:1px solid {A};padding:14px 0}.ticker div{display:inline-block;padding-left:100%;animation:slide 30s linear infinite}.ticker span{margin:0 26px;font-family:Arial,sans-serif;font-size:13px;letter-spacing:2px;text-transform:uppercase}@keyframes slide{to{transform:translateX(-100%)}}" &
        ".cols{display:grid;grid-template-columns:repeat(auto-fit,minmax(230px,1fr));gap:20px}" &
        ".coll{display:flex;align-items:flex-end;height:280px;border-radius:10px;overflow:hidden;background:{A} center/cover no-repeat;text-decoration:none;color:#fff}.coll div{width:100%;padding:18px;background:linear-gradient(transparent,rgba(0,0,0,.75))}.coll h3{margin:0;font-size:22px}.coll small{font-family:Arial,sans-serif;letter-spacing:1px}" &
        ".filters{text-align:center;margin-bottom:24px}.filters button{background:{CARD};color:{INK};border:1px solid {A};padding:8px 18px;margin:3px;border-radius:20px;cursor:pointer;font-family:Arial,sans-serif}.filters button.on{background:{A};color:#fff}" &
        ".grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:22px}" &
        ".card{background:{CARD};border-radius:10px;overflow:hidden;box-shadow:0 2px 10px rgba(0,0,0,.12);position:relative;display:flex;flex-direction:column}" &
        ".card .img{height:260px;background:#ddd center/cover no-repeat;display:flex;align-items:center;justify-content:center;font-size:60px;color:#fff}" &
        ".card .body{padding:14px;flex:1;display:flex;flex-direction:column}.card small{opacity:.6;font-family:Arial,sans-serif;text-transform:uppercase;letter-spacing:1px;font-size:11px}" &
        ".card h3{margin:4px 0;font-size:19px}.price{color:{A};font-weight:bold;font-size:18px;margin-bottom:12px}" &
        ".badge{position:absolute;top:10px;left:10px;background:{A};color:#fff;padding:3px 10px;border-radius:12px;font-size:12px;font-family:Arial,sans-serif;z-index:1}" &
        ".card .btn{margin-top:auto;text-align:center;font-size:13px}" &
        ".story{display:grid;grid-template-columns:1fr 1fr;gap:40px;align-items:center}.story.one{grid-template-columns:1fr;max-width:760px;margin:0 auto}" &
        ".simg{height:440px;border-radius:10px;background:{A} center/cover no-repeat}.story h2,.story .eyebrow{text-align:left}.story h3{margin:18px 0 4px}" &
        ".feat{display:grid;grid-template-columns:1fr 1fr;gap:14px;margin-top:18px}.feat div{background:{CARD};padding:14px;border-radius:8px;font-size:14px}.feat b{display:block;color:{A};font-weight:normal}" &
        ".look{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:16px}.look a{height:240px;border-radius:10px;background:{A} center/cover no-repeat;display:flex;align-items:flex-end;text-decoration:none;color:#fff}.look div{width:100%;padding:14px;background:linear-gradient(transparent,rgba(0,0,0,.7))}.look h3{margin:0}.look small{font-family:Arial,sans-serif}" &
        ".news{background:{HDR};color:#fff;text-align:center}.news .eyebrow{color:#fff;opacity:.8}.news form{margin-top:18px}.news input{padding:12px 16px;border-radius:30px;border:0;width:min(320px,80%);font-size:15px}" &
        ".contact{display:grid;grid-template-columns:repeat(auto-fit,minmax(280px,1fr));gap:24px}.box{background:{CARD};padding:24px;border-radius:10px;box-shadow:0 2px 10px rgba(0,0,0,.08)}.box h3{margin:0 0 12px;font-size:22px}.box ul{list-style:none;padding:0;margin:0 0 14px}.box li{margin:10px 0}" &
        "table{width:100%;border-collapse:collapse;background:{CARD}}th,td{padding:12px 14px;text-align:left;border-bottom:1px solid rgba(128,128,128,.25);font-size:14px}th{background:{HDR};color:#fff;font-family:Arial,sans-serif;font-size:12px;letter-spacing:1px;text-transform:uppercase}.tw{overflow-x:auto;border-radius:10px}" &
        "footer{background:{HDR};color:#fff;padding:44px 20px 20px}.fcols{max-width:1100px;margin:0 auto;display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:24px}footer h4{margin:0 0 10px;font-family:Arial,sans-serif;font-size:12px;letter-spacing:2px;text-transform:uppercase}footer a{display:block;text-decoration:none;opacity:.85;margin:5px 0;font-size:14px}.copy{text-align:center;opacity:.6;font-size:13px;margin-top:28px}" &
        ".wa{position:fixed;right:18px;bottom:18px;background:#25d366;color:#fff;width:54px;height:54px;border-radius:50%;display:flex;align-items:center;justify-content:center;text-decoration:none;font-size:13px;font-family:Arial,sans-serif;font-weight:bold;box-shadow:0 3px 10px rgba(0,0,0,.3)}" &
        "@media(max-width:760px){.hero h1{font-size:34px}.story{grid-template-columns:1fr}.simg{height:300px}.feat{grid-template-columns:1fr}}"
    End Function

    Private Function GenerateShop(siteId As Integer, row As DataRow) As String
        Dim siteName As String = Db.Col(row, "site_name")
        Dim tagline As String = Db.Col(row, "tagline")
        Dim desc As String = Db.Col(row, "description")
        Dim title As String = Db.Col(row, "page_title")
        If title = "" Then title = siteName
        Dim phone As String = Db.Col(row, "phone")
        Dim wa As String = Db.Col(row, "whatsapp")
        Dim email As String = Db.Col(row, "email")
        Dim loc As String = Db.Col(row, "location")
        Dim hours As String = Db.Col(row, "hours")
        Dim cur As String = Db.Col(row, "currency")
        If cur = "" Then cur = "UGX"
        Dim est As String = Db.Col(row, "est_year")
        Dim brandLine As String = Db.Col(row, "brand_line")
        Dim storyHeading As String = Db.Col(row, "story_heading")
        Dim introHeading As String = Db.Col(row, "intro_heading")
        Dim introText As String = Db.Col(row, "intro_text")
        Dim content As String = Db.Col(row, "content")

        Dim waNum As String = DigitsOnly(wa)
        If waNum = "" Then waNum = DigitsOnly(phone)
        If waNum.StartsWith("0") Then waNum = "256" & waNum.Substring(1)

        Dim a As String = "", hdr As String = "", bg As String = "", ink As String = "", card As String = ""
        Palette(Db.Col(row, "theme"), a, hdr, bg, ink, card)
        ' ----- 3D motion settings -----
        Dim mHero As String = Db.Col(row, "motion_hero")
        Dim fTilt As Boolean = IsFlag(Db.Col(row, "motion_tilt"))
        Dim fReveal As Boolean = IsFlag(Db.Col(row, "motion_reveal"))
        Dim fShapes As Boolean = IsFlag(Db.Col(row, "motion_shapes"))
        Dim anyMotion As Boolean = (mHero = "Mouse Tilt" OrElse mHero = "Scroll Rotate" OrElse mHero = "Scroll Sequence" OrElse fTilt OrElse fReveal OrElse fShapes)
        Dim tplName As String = Db.Col(row, "template")
        If Not IsStoreTemplate(tplName) Then tplName = "Shop"
        Dim lb As Dictionary(Of String, String) = Labels(tplName)
        Dim disp As String = Db.Col(row, "shop_display")
        If disp <> "Rail" AndAlso disp <> "Shelf" Then disp = "Grid"
        Dim rawCss As String = ShopCss() & TemplateCss(tplName)
        If anyMotion Then rawCss &= MotionCss()
        If disp <> "Grid" Then rawCss &= DisplayCss()
        If mHero = "Scroll Sequence" Then rawCss &= CinemaCss()
        If mHero = "Particle Portrait" Then rawCss &= ParticleCss()
        Dim css As String = rawCss.Replace("{A}", a).Replace("{HDR}", hdr).Replace("{BG}", bg).Replace("{INK}", ink).Replace("{CARD}", card)

        Dim folder As String = SiteFolder(siteName)
        Directory.CreateDirectory(folder)

        Dim heroSrc As String = ImageSrc(Db.Col(row, "hero_image"), folder)
        Dim storySrc As String = ImageSrc(Db.Col(row, "story_image"), folder)

        Dim prods As DataTable = Db.GetTable("SELECT name, category, price, badge, image FROM products WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)
        Dim items As DataTable = Db.GetTable("SELECT kind, title, details, image, link FROM site_items WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)
        Dim colls() As DataRow = KindRows(items, "collection")
        Dim feats() As DataRow = KindRows(items, "feature")
        Dim looks() As DataRow = KindRows(items, "lookbook")
        Dim highs() As DataRow = KindRows(items, "highlight")
        Dim socials() As DataRow = KindRows(items, "social")
        Dim perks() As DataRow = KindRows(items, "perk")
        Dim hasShop As Boolean = prods.Rows.Count > 0

        Dim mode As String = ""
        Dim partData As String = ""
        Select Case mHero
            Case "Mouse Tilt" : mode = "tilt"
            Case "Scroll Rotate" : mode = "rotate"
            Case "Scroll Sequence" : mode = "seq"
            Case "Particle Portrait" : partData = BuildParticles(Db.Col(row, "hero_image"))
        End Select
        Dim cinScenes As Integer = 0
        Dim cinSceneHtml As String = ""
        Dim cinTextHtml As String = ""
        Dim cinDotsHtml As String = ""
        If mode = "seq" Then
            Dim ctl As New List(Of String)
            Dim ccl As New List(Of String)
            Dim cml As New List(Of String)
            For Each sr As DataRow In KindRows(items, "scene")
                ctl.Add(Db.Col(sr, "title"))
                ccl.Add(Db.Col(sr, "details"))
                cml.Add(Db.Col(sr, "image"))
            Next
            If ctl.Count = 0 AndAlso Db.Col(row, "motion_media").Trim() <> "" Then
                ctl.Add("")
                ccl.Add("")
                cml.Add(Db.Col(row, "motion_media"))
            End If
            If ctl.Count > 0 Then
                BuildCinema(ctl, ccl, cml, folder, cinSceneHtml, cinTextHtml, cinDotsHtml)
                cinScenes = ctl.Count
                mode = "cinema"
            Else
                mode = "tilt"
            End If
        End If
        If mode = "" AndAlso fShapes AndAlso partData = "" Then mode = "flat"
        Dim bodyCls As String = "t-" & tplName.ToLower() & " "
        If fTilt Then bodyCls &= "m-tilt "
        If fReveal Then bodyCls &= "m-reveal "


        ' ----- product cards -----
        Dim cats As New List(Of String)
        Dim minP As Decimal = Decimal.MaxValue
        Dim maxP As Decimal = 0
        Dim grid As New StringBuilder()
        For Each p As DataRow In prods.Rows
            Dim pname As String = Db.Col(p, "name")
            Dim pcat As String = Db.Col(p, "category")
            Dim pbadge As String = Db.Col(p, "badge")
            Dim pr As Decimal = 0
            Decimal.TryParse(Db.Col(p, "price"), pr)
            If pcat <> "" AndAlso Not cats.Contains(pcat) Then cats.Add(pcat)
            If pr > 0 Then
                If pr < minP Then minP = pr
                If pr > maxP Then maxP = pr
            End If
            Dim src As String = ImageSrc(Db.Col(p, "image"), folder)
            If disp <> "Grid" Then
                Dim dlink As String = OrderLink(waNum, email, pname)
                Dim dbtn As String = If(waNum <> "", lb("orderBtn"), lb("enquireBtn")).Replace("'", "&#39;")
                grid.Append("<div class='card it' tabindex='0' data-cat='" & H(pcat) & "' data-name='" & H(pname) & "' data-price='" & If(pr > 0, H(cur) & " " & Fmt(pr), "") & "' data-img='" & H(src) & "' data-link='" & H(dlink) & "' data-btn='" & dbtn & "'>")
                If disp = "Rail" Then grid.Append("<i class='hook'></i>")
                If pbadge <> "" Then grid.Append("<span class='badge'>" & H(pbadge) & "</span>")
                If src <> "" Then
                    grid.Append("<div class='img'" & BgStyle(src) & "></div>")
                Else
                    grid.Append("<div class='img' style='background:" & a & "'>" & H(pname.Substring(0, Math.Min(1, pname.Length))) & "</div>")
                End If
                grid.Append("<div class='body'><h3>" & H(pname) & "</h3>")
                If pr > 0 Then grid.Append("<div class='price'>" & H(cur) & " " & Fmt(pr) & "</div>")
                grid.AppendLine("</div></div>")
                Continue For
            End If
            grid.Append("<div class='card' data-cat='" & H(pcat) & "'>")
            If pbadge <> "" Then grid.Append("<span class='badge'>" & H(pbadge) & "</span>")
            If src <> "" Then
                grid.Append("<div class='img'" & BgStyle(src) & "></div>")
            Else
                grid.Append("<div class='img' style='background:" & a & "'>" & H(pname.Substring(0, Math.Min(1, pname.Length))) & "</div>")
            End If
            grid.Append("<div class='body'><small>" & H(pcat) & "</small><h3>" & H(pname) & "</h3>")
            If pr > 0 Then grid.Append("<div class='price'>" & H(cur) & " " & Fmt(pr) & "</div>")
            Dim link As String = OrderLink(waNum, email, pname)
            If link <> "" Then
                grid.Append("<a class='btn' target='_blank' href='" & H(link) & "'>" & If(waNum <> "", lb("orderBtn"), lb("enquireBtn")) & "</a>")
            End If
            grid.AppendLine("</div></div>")
        Next

        ' ----- header pieces -----
        Dim eb As New List(Of String)
        If est <> "" Then eb.Add("Est. " & H(est))
        If brandLine <> "" Then eb.Add(H(brandLine))

        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html lang='en'>")
        sb.AppendLine("<head>")
        sb.AppendLine("<meta charset='utf-8'>")
        sb.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1'>")
        sb.AppendLine("<title>" & H(title) & "</title>")
        sb.AppendLine("<meta name='description' content='" & H(desc) & "'>")
        sb.AppendLine("<style>" & css & "</style>")
        sb.AppendLine("</head>")
        sb.AppendLine("<body class='" & bodyCls.Trim() & "'>")

        sb.Append("<header><a class='logo' href='#home'>" & H(siteName))
        If eb.Count > 0 Then sb.Append("<small>" & String.Join(" &mdash; ", eb.ToArray()) & "</small>")
        sb.Append("</a><nav><a href='#home'>Home</a>")
        If colls.Length > 0 Then sb.Append("<a href='#collections'>" & lb("navColl") & "</a>")
        If hasShop Then sb.Append("<a href='#shop'>" & lb("navShop") & "</a>")
        sb.Append("<a href='#about'>About Us</a>")
        If looks.Length > 0 Then sb.Append("<a href='#lookbook'>" & lb("navLook") & "</a>")
        sb.Append("<a href='#contact'>Contact</a></nav>")
        If hasShop Then sb.Append("<a class='cta' href='#shop'>" & lb("cta") & "</a>")
        sb.AppendLine("</header>")

        ' ----- hero -----
        Dim heroStyle As String = ""
        If heroSrc <> "" Then heroStyle = " style='background-image:linear-gradient(rgba(0,0,0,.5),rgba(0,0,0,.5))," & CssUrl(heroSrc) & "'"
        If mode = "" Then
            If partData <> "" Then
                sb.AppendLine("<div class='hero pp' id='home'><canvas id='pp'></canvas><div class='ppin'>")
            Else
                sb.AppendLine("<div class='hero' id='home'" & heroStyle & ">")
            End If
        Else
            Dim tall As String = ""
            If mode = "rotate" Then tall = " tall rot"
            If mode = "cinema" Then tall = " tall cinema"
            Dim cinStyle As String = ""
            If mode = "cinema" Then cinStyle = " style='height:" & (cinScenes * 180 + 100) & "vh'"
            sb.AppendLine("<div class='hero hero3d" & tall & "' id='home' data-mode='" & mode & "'" & cinStyle & ">")
            sb.AppendLine("<div class='stage'>")
            Dim hbgStyle As String = ""
            If heroSrc <> "" Then hbgStyle = " style='background-image:linear-gradient(rgba(0,0,0,.5),rgba(0,0,0,.5))," & CssUrl(heroSrc) & "'"
            sb.AppendLine("<div class='hbg'" & hbgStyle & "></div>")
            If mode = "rotate" Then sb.AppendLine("<div class='obj'" & BgStyle(heroSrc) & "></div>")
            If mode = "cinema" Then
                sb.Append(cinSceneHtml)
                sb.AppendLine("<div class='shade'></div>")
                sb.Append(cinTextHtml)
                If cinScenes > 1 Then sb.AppendLine("<div class='cin-prog'>" & cinDotsHtml & "</div>")
            End If
            If fShapes Then sb.AppendLine(CubeHtml("c1") & CubeHtml("c2"))
            sb.AppendLine("<div class='hin'>")
        End If
        If eb.Count > 0 Then sb.AppendLine("<div class='eyebrow'>" & String.Join(" &bull; ", eb.ToArray()) & "</div>")
        sb.Append("<h1>" & H(siteName))
        If tagline <> "" Then sb.Append("<em>" & H(tagline) & "</em>")
        sb.AppendLine("</h1>")
        If desc <> "" Then sb.AppendLine("<p>" & H(desc) & "</p>")
        If hasShop Then sb.AppendLine("<a class='btn' href='#shop'>" & lb("heroBtn") & "</a>")
        If colls.Length > 0 Then
            sb.AppendLine("<a class='btn alt' href='#collections'>" & lb("heroBtn2") & "</a>")
        ElseIf waNum <> "" Then
            sb.AppendLine("<a class='btn alt' target='_blank' href='https://wa.me/" & waNum & "'>Chat on WhatsApp</a>")
        End If
        If mode = "" Then
            sb.AppendLine(If(partData <> "", "</div></div>", "</div>"))
        Else
            sb.AppendLine("</div>")
            If mode = "rotate" OrElse mode = "cinema" Then sb.AppendLine("<div class='hint'>Scroll</div>")
            sb.AppendLine("</div></div>")
        End If

        ' ----- intro + scrolling highlights -----
        If introHeading <> "" OrElse introText <> "" Then
            sb.AppendLine("<section style='padding-bottom:36px'><div class='eyebrow'>Welcome</div>")
            If introHeading <> "" Then sb.AppendLine("<h2>" & H(introHeading) & "</h2>")
            If introText <> "" Then sb.AppendLine("<p class='sub' style='margin-bottom:0'>" & H(introText) & "</p>")
            sb.AppendLine("</section>")
        End If
        If highs.Length > 0 Then
            sb.Append("<div class='ticker'><div>")
            For Each h1 As DataRow In highs
                sb.Append("<span>&#10022; " & H(Db.Col(h1, "title")) & "</span>")
            Next
            sb.AppendLine("</div></div>")
        End If

        ' ----- collections -----
        If colls.Length > 0 Then
            sb.AppendLine("<section id='collections'><div class='eyebrow'>" & lb("collEyebrow") & "</div><h2>" & lb("collTitle") & "</h2><p class='sub'>" & lb("collSub") & "</p><div class='cols'>")
            For Each c As DataRow In colls
                Dim ctitle As String = Db.Col(c, "title")
                Dim go As String = Db.Col(c, "link")
                If go = "" Then go = ctitle
                sb.Append("<a class='coll' href='#shop' data-go='" & H(go) & "'" & BgStyle(ImageSrc(Db.Col(c, "image"), folder)) & "><div><h3>" & H(ctitle) & "</h3><small>Explore &rarr;</small></div></a>")
            Next
            sb.AppendLine("</div></section>")
        End If

        ' ----- shop -----
        If hasShop Then
            sb.AppendLine("<section id='shop'><div class='eyebrow'>" & lb("shopEyebrow") & "</div><h2>" & lb("shopTitle") & "</h2>")
            If maxP > 0 Then
                sb.AppendLine("<p class='sub'>Prices from " & H(cur) & " " & Fmt(minP) & " to " & H(cur) & " " & Fmt(maxP) & ".</p>")
            End If
            If cats.Count > 1 Then
                sb.Append("<div class='filters'><button class='on' data-c='All'>All</button>")
                For Each c As String In cats
                    sb.Append("<button data-c='" & H(c) & "'>" & H(c) & "</button>")
                Next
                sb.AppendLine("</div>")
            End If
            If disp = "Rail" Then
                sb.AppendLine("<div class='railwrap'><button type='button' class='rbtn l' aria-label='Previous'>&lsaquo;</button><div class='rail'><div class='rod'></div><div class='track'>")
                sb.Append(grid.ToString())
                sb.AppendLine("</div></div><button type='button' class='rbtn r' aria-label='Next'>&rsaquo;</button></div>")
                sb.AppendLine("<p class='sub' style='margin:12px auto 0'>Drag the rail or use the arrows. Tap a piece for details.</p></section>")
            ElseIf disp = "Shelf" Then
                sb.AppendLine("<div class='shelf'>")
                sb.Append(grid.ToString())
                sb.AppendLine("</div></section>")
            Else
                sb.AppendLine("<div class='grid'>")
                sb.Append(grid.ToString())
                sb.AppendLine("</div></section>")
            End If
            If disp <> "Grid" Then
                sb.AppendLine("<div class='pop' id='pop'><div class='pbox'><button type='button' class='px' aria-label='Close'>&times;</button><div class='pimg'></div><div class='ptx'><small></small><h3></h3><div class='price'></div><a class='btn' target='_blank' rel='noopener'></a></div></div></div>")
            End If
        End If

        ' ----- story -----
        Dim storyClass As String = "story"
        If storySrc = "" Then storyClass = "story one"
        sb.AppendLine("<section id='about'><div class='" & storyClass & "'>")
        If storySrc <> "" Then sb.AppendLine("<div class='simg'" & BgStyle(storySrc) & "></div>")
        sb.AppendLine("<div><div class='eyebrow'>Our Story</div><h2>" & H(If(storyHeading <> "", storyHeading, "About Us")) & "</h2>")
        If content.Trim() <> "" Then
            sb.Append(BodyHtml(content).Replace("<h2>", "<h3>").Replace("</h2>", "</h3>"))
        ElseIf desc <> "" Then
            sb.AppendLine("<p>" & H(desc) & "</p>")
        End If
        If feats.Length > 0 Then
            sb.Append("<div class='feat'>")
            For Each f As DataRow In feats
                sb.Append("<div><b>&#10022; " & H(Db.Col(f, "title")) & "</b>" & H(Db.Col(f, "details")) & "</div>")
            Next
            sb.AppendLine("</div>")
        End If
        sb.AppendLine("</div></div></section>")

        ' ----- lookbook -----
        If looks.Length > 0 Then
            sb.AppendLine("<section id='lookbook'><div class='eyebrow'>" & lb("lookEyebrow") & "</div><h2>" & lb("lookTitle") & "</h2><p class='sub'>" & lb("lookSub") & "</p><div class='look'>")
            For Each lk As DataRow In looks
                sb.Append("<a href='#contact'" & BgStyle(ImageSrc(Db.Col(lk, "image"), folder)) & "><div><h3>" & H(Db.Col(lk, "title")) & "</h3>")
                If Db.Col(lk, "details") <> "" Then sb.Append("<small>" & H(Db.Col(lk, "details")) & "</small>")
                sb.Append("</div></a>")
            Next
            sb.AppendLine("</div><p style='text-align:center;margin-top:24px'><a class='btn' href='#contact'>" & lb("lookBtn") & "</a></p></section>")
        End If

        ' ----- newsletter -----
        If IsOn(Db.Col(row, "newsletter")) AndAlso email <> "" Then
            sb.AppendLine("<div class='news'><section><div class='eyebrow'>Join the Inner Circle</div><h2>Stay in the Know</h2>")
            sb.AppendLine("<p>Be first to know about our latest news, events and updates.</p>")
            sb.AppendLine("<form action='mailto:" & H(email) & "' method='post' enctype='text/plain'><input type='email' name='email' placeholder='Your email address' required> <button class='btn' type='submit'>Join the Circle</button></form></section></div>")
        End If

        ' ----- contact -----
        sb.AppendLine("<section id='contact'><div class='eyebrow'>Visit / Contact</div><h2>Get in Touch</h2><div class='contact'>")
        If loc <> "" OrElse phone <> "" OrElse email <> "" OrElse hours <> "" Then
            sb.AppendLine("<div class='box'><h3>Come Visit Us</h3><ul>")
            If loc <> "" Then sb.AppendLine("<li>&#128205; <b>Location</b><br>" & H(loc) & "</li>")
            If phone <> "" Then sb.AppendLine("<li>&#128222; <b>Call</b><br><a href='tel:" & DigitsOnly(phone) & "'>" & H(phone) & "</a></li>")
            If email <> "" Then sb.AppendLine("<li>&#128231; <b>Email</b><br><a href='mailto:" & H(email) & "'>" & H(email) & "</a></li>")
            If hours <> "" Then sb.AppendLine("<li>&#128336; <b>Hours</b><br>" & H(hours) & "</li>")
            sb.AppendLine("</ul></div>")
        End If
        If waNum <> "" Then
            sb.AppendLine("<div class='box'><h3>" & lb("waTitle") & "</h3><p>" & lb("waIntro") & "</p><ul>")
            If perks.Length = 0 Then
                sb.AppendLine("<li>&#10003; " & lb("perk1") & "</li><li>&#10003; " & lb("perk2") & "</li><li>&#10003; " & lb("perk3") & "</li>")
            Else
                For Each pk As DataRow In perks
                    sb.AppendLine("<li>&#10003; " & H(Db.Col(pk, "title")) & "</li>")
                Next
            End If
            sb.AppendLine("</ul><a class='btn' target='_blank' href='https://wa.me/" & waNum & "'>&#128172; Chat on WhatsApp: +" & waNum & "</a></div>")
        End If
        sb.AppendLine("</div></section>")

        ' ----- price guide -----
        Dim guide As String = ""
        If IsOn(Db.Col(row, "price_guide")) Then guide = PriceGuide(prods, cur)
        If guide <> "" Then
            sb.AppendLine("<section id='pricing'><div class='eyebrow'>Pricing</div><h2>Complete Price Guide</h2>")
            sb.Append(guide)
            sb.AppendLine("</section>")
        End If

        ' ----- footer -----
        sb.AppendLine("<footer><div class='fcols'>")
        sb.Append("<div><b style='font-size:20px'>" & H(siteName) & "</b>")
        If eb.Count > 0 Then sb.Append("<br><small>" & String.Join(" &mdash; ", eb.ToArray()) & "</small>")
        If tagline <> "" Then sb.Append("<p>" & H(tagline) & ".</p>")
        sb.AppendLine("</div>")
        sb.Append("<div><h4>Explore</h4><a href='#home'>Home</a>")
        If colls.Length > 0 Then sb.Append("<a href='#collections'>" & lb("navColl") & "</a>")
        If hasShop Then sb.Append("<a href='#shop'>" & lb("navShop") & "</a>")
        If looks.Length > 0 Then sb.Append("<a href='#lookbook'>" & lb("navLook") & "</a>")
        sb.AppendLine("</div>")
        sb.Append("<div><h4>Customer Care</h4><a href='#contact'>Contact Us</a>")
        If waNum <> "" Then sb.Append("<a href='#contact'>" & lb("footWa") & "</a>")
        If guide <> "" Then sb.Append("<a href='#pricing'>Price Guide</a>")
        sb.AppendLine("<a href='#about'>Our Story</a></div>")
        If socials.Length > 0 Then
            sb.Append("<div><h4>Follow Us</h4>")
            For Each s As DataRow In socials
                sb.Append("<a target='_blank' href='" & H(FixUrl(Db.Col(s, "link"))) & "'>" & H(Db.Col(s, "title")) & "</a>")
            Next
            sb.AppendLine("</div>")
        End If
        sb.AppendLine("</div><div class='copy'>&copy; " & DateTime.Now.Year & " " & H(siteName) & ". All rights reserved.</div></footer>")
        If waNum <> "" Then sb.AppendLine("<a class='wa' target='_blank' href='https://wa.me/" & waNum & "' title='Chat on WhatsApp'>Chat</a>")

        sb.AppendLine("<script>")
        sb.AppendLine("var btns=document.querySelectorAll('.filters button'),cards=document.querySelectorAll('.card');")
        sb.AppendLine("btns.forEach(function(b){b.onclick=function(){btns.forEach(function(x){x.className=''});b.className='on';var c=b.getAttribute('data-c');cards.forEach(function(k){k.style.display=(c==='All'||k.getAttribute('data-cat')===c)?'':'none'})}});")
        sb.AppendLine("document.querySelectorAll('[data-go]').forEach(function(a){a.addEventListener('click',function(){var t=a.getAttribute('data-go');btns.forEach(function(b){if(b.getAttribute('data-c')===t){b.click()}})})});")
        sb.AppendLine("</script>")
        If partData <> "" Then
            sb.AppendLine("<script>var PP='" & partData & "';")
            sb.Append(ParticleJs())
            sb.AppendLine("</script>")
        End If
        If disp <> "Grid" AndAlso hasShop Then
            sb.AppendLine("<script>")
            sb.Append(DisplayJs())
            sb.AppendLine("</script>")
        End If
        If anyMotion Then
            sb.AppendLine("<script>")
            sb.Append(MotionJs())
            If mode = "cinema" Then sb.Append(CinemaJs())
            sb.AppendLine("</script>")
        End If
        sb.AppendLine("</body>")
        sb.AppendLine("</html>")

        File.WriteAllText(Path.Combine(folder, "index.html"), sb.ToString(), New UTF8Encoding(False))
        Return folder
    End Function

    ' Writes index.html and every page. Returns the output folder.
    Public Function Generate(siteId As Integer) As String
        Media.ImportAll()
        ' make the pictures first (only empty slots), then write the site so it uses them
        Try
            ImageMaker.EnsureImages(siteId)
        Catch
        End Try
        Dim outDir As String = GenerateCinematic(siteId)
        Portal.Apply(siteId, outDir)
        Return outDir
    End Function

    Private Function GenerateCore(siteId As Integer) As String
        Dim site As DataTable = Db.GetTable("SELECT * FROM websites WHERE id=@id", "@id", siteId)
        If site.Rows.Count = 0 Then Throw New Exception("Website not found.")
        Dim row As DataRow = site.Rows(0)
        If IsStoreTemplate(Db.Col(row, "template")) Then Return GenerateShop(siteId, row)
        Dim siteName As String = row("site_name").ToString()
        Dim desc As String = row("description").ToString()
        Dim theme As String = row("theme").ToString()
        Dim title As String = row("page_title").ToString()
        If title = "" Then title = siteName

        Dim pages As DataTable = Db.GetTable("SELECT page_name, file_name, content FROM pages WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)

        Dim navNames As New List(Of String)
        Dim navFiles As New List(Of String)
        navNames.Add("Home")
        navFiles.Add("index.html")
        For Each p As DataRow In pages.Rows
            navNames.Add(p("page_name").ToString())
            navFiles.Add(PageFile(p))
        Next

        Dim folder As String = SiteFolder(siteName)
        Directory.CreateDirectory(folder)
        Dim utf8 As New UTF8Encoding(False)

        File.WriteAllText(Path.Combine(folder, "index.html"),
            BuildHtml(siteName, desc, theme, title, HomeBody(siteName, desc, row("domain").ToString(), row("content").ToString()), navNames, navFiles, "index.html"), utf8)

        For Each p As DataRow In pages.Rows
            Dim fileName As String = PageFile(p)
            Dim pageTitle As String = p("page_name").ToString() & " - " & siteName
            Dim body As String = "<h2>" & WebUtility.HtmlEncode(p("page_name").ToString()) & "</h2>" & vbCrLf & BodyHtml(p("content").ToString())
            File.WriteAllText(Path.Combine(folder, fileName),
                BuildHtml(siteName, desc, theme, pageTitle, body, navNames, navFiles, fileName), utf8)
        Next
        Return folder
    End Function
    ' ---- extra pages (Pages button): real separate pages that match the template, linked from the menu ----
    Private Function JsonStr(s As String) As String
        Dim sb As New StringBuilder("""")
        For Each ch As Char In s
            Select Case ch
                Case """"c : sb.Append("\""")
                Case "\"c : sb.Append("\\")
                Case ChrW(10) : sb.Append("\n")
                Case ChrW(13) : sb.Append("")
                Case "<"c : sb.Append("\u003c")
                Case Else : sb.Append(ch)
            End Select
        Next
        sb.Append("""")
        Return sb.ToString()
    End Function

    ' orders.html: choose products and quantities, see the total, send the order to WhatsApp or email (a static site cannot take card payments)
    Private Sub WriteOrdersPage(row As DataRow, siteName As String, folder As String, pages As DataTable, ordList As List(Of DataRow), accent As String)
        If ordList.Count = 0 Then Return
        Dim data As New StringBuilder("[")
        For i As Integer = 0 To ordList.Count - 1
            Dim p As DataRow = ordList(i)
            Dim pr As Decimal = 0
            Decimal.TryParse(Db.Col(p, "price"), pr)
            If i > 0 Then data.Append(",")
            data.Append("{""name"":" & JsonStr(Db.Col(p, "name")) & ",""cat"":" & JsonStr(Db.Col(p, "category")) & ",""price"":" & pr.ToString(System.Globalization.CultureInfo.InvariantCulture) & ",""img"":" & JsonStr(ImageSrc(Db.Col(p, "image"), folder)) & "}")
        Next
        data.Append("]")
        Dim nav As New StringBuilder()
        nav.Append("<a href='index.html'>Home</a>")
        For Each q As DataRow In pages.Rows
            nav.Append("<a href='" & H(PageFile(q)) & "'>" & H(Db.Col(q, "page_name")) & "</a>")
        Next
        nav.Append("<a class='on' href='orders.html'>Order</a>")
        Dim tpl As New StringBuilder()
        tpl.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><meta name='theme-color' content='#07070a'><title>Order - [[SITE]]</title><style>")
        tpl.AppendLine("[[STYLE]]")
        tpl.AppendLine("main.w{width:min(1100px,92vw)}")
        tpl.AppendLine("#ord{display:grid;grid-template-columns:1fr 360px;gap:36px;align-items:start}")
        tpl.AppendLine(".it{display:grid;grid-template-columns:76px 1fr auto;gap:16px;align-items:center;padding:14px 0;border-bottom:1px solid rgba(255,255,255,.1)}")
        tpl.AppendLine(".it.on{background:linear-gradient(90deg,rgba(255,255,255,.04),transparent)}")
        tpl.AppendLine(".th{width:76px;height:76px;background:#16161c center/cover no-repeat;display:flex;align-items:center;justify-content:center;font-size:28px;font-weight:800;color:var(--a)}")
        tpl.AppendLine(".it h4{font-size:19px;font-weight:700;line-height:1.3}.it em{display:block;font-style:normal;font-size:12.5px;font-weight:600;letter-spacing:.14em;text-transform:uppercase;opacity:.9;margin:2px 0}.it .pr{color:var(--a);font-weight:800;font-size:17px;margin-top:2px}")
        tpl.AppendLine(".qt{display:flex;align-items:center;gap:0;border:1px solid rgba(255,255,255,.25)}")
        tpl.AppendLine(".qt button{width:40px;height:40px;background:none;border:0;color:var(--ink);font-size:22px;cursor:pointer}.qt button:hover{background:var(--a);color:#07070a}")
        tpl.AppendLine(".qt span{min-width:38px;text-align:center;font-size:18px;font-weight:700;font-variant-numeric:tabular-nums}")
        tpl.AppendLine("aside{position:sticky;top:110px;border:1px solid rgba(255,255,255,.14);padding:24px;background:rgba(255,255,255,.03)}")
        tpl.AppendLine("aside h3{font-size:14px;font-weight:700;letter-spacing:.22em;text-transform:uppercase;margin-bottom:14px;color:var(--a)}")
        tpl.AppendLine("#lines{font-size:16px;line-height:1.5;opacity:1;min-height:24px}#lines div{display:flex;justify-content:space-between;gap:12px;padding:5px 0;border-bottom:1px dashed rgba(255,255,255,.12)}")
        tpl.AppendLine(".tot{display:flex;justify-content:space-between;align-items:baseline;margin:16px 0;font-size:18px;font-weight:600}.tot b{font-size:26px}")
        tpl.AppendLine("aside input,aside textarea{width:100%;margin-bottom:10px;padding:12px 14px;background:rgba(0,0,0,.35);border:1px solid rgba(255,255,255,.4);color:#fff;font:inherit;font-size:16px}aside ::placeholder{color:rgba(255,255,255,.8);opacity:1}")
        tpl.AppendLine("aside input:focus,aside textarea:focus{outline:0;border-color:var(--a)}aside textarea{height:70px;resize:vertical}")
        tpl.AppendLine(".go{width:100%;padding:14px;margin-top:4px;background:var(--a);color:#07070a;border:0;font:inherit;font-weight:800;letter-spacing:.12em;text-transform:uppercase;font-size:15px;cursor:pointer}")
        tpl.AppendLine(".go.alt{background:none;color:var(--a);border:1px solid var(--a)}.go:hover{filter:brightness(1.1)}")
        tpl.AppendLine(".lnk{background:none;border:0;color:var(--ink);margin-top:14px;cursor:pointer;font:inherit;font-size:15px;text-decoration:underline}")
        tpl.AppendLine("#msg{margin-top:12px;font-size:16px;font-weight:600;color:var(--a)}.empty{opacity:.85;padding:30px 0;font-size:17px}")
        tpl.AppendLine("@media(max-width:860px){#ord{grid-template-columns:1fr}aside{position:static}.it{grid-template-columns:60px 1fr}.th{width:60px;height:60px}.qt{grid-column:2}}")
        tpl.AppendLine("</style></head><body>")
        tpl.AppendLine("<header><a class='brand' href='index.html'>[[SITE]]</a><nav>[[NAV]]</nav></header>")
        tpl.AppendLine("<main class='w'><h1>Your order</h1><div class='bar'></div>")
        tpl.AppendLine("<div id='ord'><div id='list'></div>")
        tpl.AppendLine("<aside><h3>Order summary</h3><div id='lines'></div><div class='tot'><span>Total</span><b id='tot'>0</b></div>")
        tpl.AppendLine("<input id='cn' placeholder='Your name'><input id='cp' placeholder='Your phone number'><textarea id='cm' placeholder='Note or delivery address (optional)'></textarea>")
        tpl.AppendLine("<button class='go' id='wa'>Order on WhatsApp</button><button class='go alt' id='em'>Order by email</button><button class='go' id='cpy'>Copy order</button>")
        tpl.AppendLine("<button class='lnk' id='cl'>Clear order</button><p id='msg'></p></aside></div>")
        tpl.AppendLine("<a class='back' href='index.html'>&larr; Back to home</a></main>")
        tpl.AppendLine("<footer><span>&copy; [[YEAR]] [[SITE]]</span></footer>")
        tpl.AppendLine("<script>")
        tpl.AppendLine("var P=[[DATA]],CUR=[[CUR]],WA=[[WA]],MAIL=[[MAIL]],NAME=[[NAMEJS]],KEY=[[KEY]];")
        tpl.AppendLine("var cart={};try{cart=JSON.parse(localStorage.getItem(KEY)||'{}')}catch(e){}")
        tpl.AppendLine("function save(){try{localStorage.setItem(KEY,JSON.stringify(cart))}catch(e){}}")
        tpl.AppendLine("function fmt(n){return n.toLocaleString('en-US',{maximumFractionDigits:2})}")
        tpl.AppendLine("function $(i){return document.getElementById(i)}")
        tpl.AppendLine("function msg(t){$('msg').textContent=t}")
        tpl.AppendLine("function setQ(i,q){q=Math.max(0,Math.min(99,q));if(q)cart[i]=q;else delete cart[i];save();draw()}")
        tpl.AppendLine("var m=/[?&]add=(\d+)/.exec(location.search);")
        tpl.AppendLine("if(m){var k=+m[1];if(P[k]){cart[k]=(cart[k]||0)+1;save()}try{history.replaceState(null,'',location.pathname)}catch(e){}}")
        tpl.AppendLine("function totals(){var l=[],t=0;for(var i=0;i<P.length;i++){var q=cart[i];if(q){var s=P[i].price*q;t+=s;l.push({q:q,n:P[i].name,s:s})}}return{l:l,t:t}}")
        tpl.AppendLine("function draw(){")
        tpl.AppendLine(" var h='';")
        tpl.AppendLine(" for(var i=0;i<P.length;i++){var p=P[i],q=cart[i]||0;")
        tpl.AppendLine("  var th=p.img?'<div class=""th"" style=""background-image:url(\''+p.img+'\')""></div>':'<div class=""th"">'+p.name.charAt(0).toUpperCase()+'</div>';")
        tpl.AppendLine("  h+='<div class=""it'+(q?' on':'')+'"">'+th+'<div><h4>'+p.name+'</h4>'+(p.cat?'<em>'+p.cat+'</em>':'')+'<div class=""pr"">'+CUR+' '+fmt(p.price)+'</div></div><div class=""qt""><button data-i=""'+i+'"" data-d=""-1"">&minus;</button><span>'+q+'</span><button data-i=""'+i+'"" data-d=""1"">+</button></div></div>';}")
        tpl.AppendLine(" $('list').innerHTML=h||'<p class=""empty"">No products to order yet.</p>';")
        tpl.AppendLine(" var o=totals(),x='';")
        tpl.AppendLine(" for(var j=0;j<o.l.length;j++)x+='<div><span>'+o.l[j].q+' &times; '+o.l[j].n+'</span><span>'+fmt(o.l[j].s)+'</span></div>';")
        tpl.AppendLine(" $('lines').innerHTML=x||'<span style=""opacity:.9"">Nothing added yet. Use + to choose quantity.</span>';")
        tpl.AppendLine(" $('tot').textContent=CUR+' '+fmt(o.t);")
        tpl.AppendLine("}")
        tpl.AppendLine("function text(){")
        tpl.AppendLine(" var o=totals(),s='New order - '+NAME+'\n\n';")
        tpl.AppendLine(" for(var i=0;i<o.l.length;i++)s+=o.l[i].q+' x '+o.l[i].n+' = '+CUR+' '+fmt(o.l[i].s)+'\n';")
        tpl.AppendLine(" s+='\nTotal: '+CUR+' '+fmt(o.t)+'\n\nName: '+$('cn').value.trim()+'\nPhone: '+$('cp').value.trim();")
        tpl.AppendLine(" var n=$('cm').value.trim();if(n)s+='\nNote: '+n;")
        tpl.AppendLine(" return s;")
        tpl.AppendLine("}")
        tpl.AppendLine("function ready(){")
        tpl.AppendLine(" if(!totals().l.length){msg('Please add at least one item.');return false}")
        tpl.AppendLine(" if(!$('cn').value.trim()){msg('Please enter your name.');$('cn').focus();return false}")
        tpl.AppendLine(" if(!$('cp').value.trim()){msg('Please enter your phone number.');$('cp').focus();return false}")
        tpl.AppendLine(" return true;")
        tpl.AppendLine("}")
        tpl.AppendLine("$('list').addEventListener('click',function(e){var b=e.target.closest?e.target.closest('button'):null;if(!b)return;var i=+b.getAttribute('data-i');setQ(i,(cart[i]||0)+ +b.getAttribute('data-d'))});")
        tpl.AppendLine("$('wa').onclick=function(){if(!ready())return;window.open('https://wa.me/'+WA+'?text='+encodeURIComponent(text()),'_blank');msg('Your order is ready in WhatsApp. Press Send there to confirm it.')};")
        tpl.AppendLine("$('em').onclick=function(){if(!ready())return;location.href='mailto:'+MAIL+'?subject='+encodeURIComponent('New order - '+NAME)+'&body='+encodeURIComponent(text());msg('Your email program opened. Press Send to confirm the order.')};")
        tpl.AppendLine("$('cpy').onclick=function(){if(!ready())return;var t=text();if(navigator.clipboard&&navigator.clipboard.writeText){navigator.clipboard.writeText(t).then(function(){msg('Order copied. Send it to the shop.')},function(){msg(t)})}else{msg(t)}};")
        tpl.AppendLine("$('cl').onclick=function(){cart={};save();draw();msg('')};")
        tpl.AppendLine("if(!WA)$('wa').style.display='none';")
        tpl.AppendLine("if(!MAIL)$('em').style.display='none';")
        tpl.AppendLine("if(WA||MAIL)$('cpy').style.display='none';")
        tpl.AppendLine("draw();")
        tpl.AppendLine("</script></body></html>")
        Dim html As String = tpl.ToString().Replace("[[STYLE]]", SubPageStyle(accent)).Replace("[[SITE]]", H(siteName)).Replace("[[NAV]]", nav.ToString()).Replace("[[YEAR]]", DateTime.Now.Year.ToString()).
            Replace("[[DATA]]", data.ToString()).Replace("[[CUR]]", JsonStr(Db.Col(row, "currency"))).Replace("[[WA]]", JsonStr(DigitsOnly(Db.Col(row, "whatsapp")))).
            Replace("[[MAIL]]", JsonStr(Db.Col(row, "email"))).Replace("[[NAMEJS]]", JsonStr(siteName)).Replace("[[KEY]]", JsonStr("cart_" & SafeName(siteName)))
        html = ApplyMixVars(html, Db.Col(row, "theme"), False)
        File.WriteAllText(Path.Combine(folder, "orders.html"), html, New UTF8Encoding(False))
    End Sub

    Private Function ExtraNav(pages As DataTable) As String
        Dim sb As New StringBuilder()
        For Each p As DataRow In pages.Rows
            sb.Append("<a href='" & H(PageFile(p)) & "'>" & H(Db.Col(p, "page_name")) & "</a>")
        Next
        Return sb.ToString()
    End Function

    Private Function SubPageStyle(accent As String) As String
        Dim sb As New StringBuilder()
        sb.AppendLine(":root{--a:" & accent & ";--bg:#07070a;--ink:#f3f0ea;--mut:rgba(243,240,234,.62)}")
        sb.AppendLine("*{box-sizing:border-box;margin:0;padding:0}a{color:inherit}")
        sb.AppendLine("body{background:var(--bg);color:var(--ink);font-family:'Inter','Segoe UI',system-ui,-apple-system,sans-serif;line-height:1.75;-webkit-font-smoothing:antialiased;min-height:100vh;display:flex;flex-direction:column}")
        sb.AppendLine("header{position:fixed;top:0;left:0;right:0;z-index:50;display:flex;align-items:center;justify-content:space-between;gap:12px 28px;flex-wrap:wrap;padding:22px 5vw;background:var(--bg);border-bottom:1px solid rgba(255,255,255,.08)}")
        sb.AppendLine("header .brand{letter-spacing:.42em;text-transform:uppercase;font-size:14px;font-weight:700;text-decoration:none}")
        sb.AppendLine("header nav{display:flex;flex-wrap:wrap;gap:8px 28px}header nav a{text-decoration:none;font-size:13px;font-weight:600;letter-spacing:.2em;text-transform:uppercase;opacity:.95;transition:opacity .3s,color .3s}header nav a:hover,header nav a.on{opacity:1;color:var(--a)}")
        sb.AppendLine("main{flex:1;width:min(780px,90vw);margin:0 auto;padding:170px 0 80px}")
        sb.AppendLine("main h1{font-size:clamp(34px,7vw,84px);line-height:1;letter-spacing:-.03em;font-weight:800;text-transform:uppercase}")
        sb.AppendLine("main .bar{width:64px;height:3px;background:var(--a);margin:24px 0 38px}")
        sb.AppendLine("main h2{font-size:clamp(20px,2.6vw,30px);margin:38px 0 10px;color:var(--a)}main p{font-size:clamp(17px,1.5vw,19px);opacity:.95;margin-bottom:16px}")
        sb.AppendLine("main .back{display:inline-block;margin-top:30px;font-size:12px;letter-spacing:.28em;text-transform:uppercase;text-decoration:none;color:var(--a)}")
        sb.AppendLine("footer{display:flex;flex-wrap:wrap;gap:8px 28px;justify-content:space-between;padding:32px 5vw;border-top:1px solid rgba(255,255,255,.12);font-size:14px;color:var(--ink)}")
        sb.AppendLine("@media(max-width:640px){header{padding:16px 5vw}header nav a{letter-spacing:.16em}main{padding-top:200px}}")
        Return sb.ToString()
    End Function

    Private Sub WriteExtraPages(row As DataRow, siteName As String, folder As String, pages As DataTable, accent As String, hasOrders As Boolean)
        If pages.Rows.Count = 0 Then Return
        PageTemplates.FormWa = DigitsOnly(Db.Col(row, "whatsapp"))
        If PageTemplates.FormWa = "" Then PageTemplates.FormWa = DigitsOnly(Db.Col(row, "phone"))
        PageTemplates.FormMail = Db.Col(row, "email")
        PageTemplates.FormSite = siteName
        Dim theme As String = Db.Col(row, "theme")
        Dim foot As New StringBuilder()
        foot.Append("<span>&copy; " & DateTime.Now.Year & " " & H(siteName) & "</span>")
        For Each key As String In New String() {"phone", "email", "location"}
            If Db.Col(row, key) <> "" Then foot.Append("<span>" & H(Db.Col(row, key)) & "</span>")
        Next
        For Each p As DataRow In pages.Rows
            Dim fileName As String = PageFile(p)
            Dim pname As String = Db.Col(p, "page_name")
            Dim nav As New StringBuilder()
            nav.Append("<a href='index.html'>Home</a>")
            For Each q As DataRow In pages.Rows
                Dim qf As String = PageFile(q)
                nav.Append("<a href='" & H(qf) & "'" & If(qf = fileName, " class='on'", "") & ">" & H(Db.Col(q, "page_name")) & "</a>")
            Next
            If hasOrders Then nav.Append("<a href='orders.html'>Order</a>")
            Dim sb As New StringBuilder()
            sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><meta name='theme-color' content='#07070a'><title>" & H(pname & " - " & siteName) & "</title><style>")
            sb.AppendLine(SubPageStyle(accent))
            sb.AppendLine("</style></head><body>")
            sb.AppendLine("<header><a class='brand' href='index.html'>" & H(siteName) & "</a><nav>" & nav.ToString() & "</nav></header>")
            sb.AppendLine("<main><h1>" & H(pname) & "</h1><div class='bar'></div>" & BodyHtml(Db.Col(p, "content")) & "<a class='back' href='index.html'>&larr; Back to home</a></main>")
            sb.AppendLine("<footer>" & foot.ToString() & "</footer></body></html>")
            Dim html As String = ApplyMixVars(sb.ToString(), theme, False)
            File.WriteAllText(Path.Combine(folder, fileName), html, New UTF8Encoding(False))
        Next
    End Sub

    ' Every website is built this way: full-screen scenes that play as the visitor scrolls, then the details
    Private Function GenerateCinematic(siteId As Integer) As String
        Dim sites As DataTable = Db.GetTable("SELECT * FROM websites WHERE id=@id", "@id", siteId)
        If sites.Rows.Count = 0 Then Throw New Exception("Website not found.")
        Dim row As DataRow = sites.Rows(0)
        Dim siteName As String = Db.Col(row, "site_name")
        Dim folder As String = SiteFolder(siteName)
        Directory.CreateDirectory(folder)
        Dim items As DataTable = Db.GetTable("SELECT kind, title, details, image FROM site_items WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)
        Dim prods As DataTable = Db.GetTable("SELECT name, category, price, badge, image FROM products WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)
        Dim pages As DataTable = Db.GetTable("SELECT page_name, file_name, content FROM pages WHERE website_id=@id ORDER BY sort_order, id", "@id", siteId)

        ' scenes: the "Scroll scenes" items; without any, the name plus one scene per collection
        Dim scenes As New List(Of String())
        For Each r As DataRow In KindRows(items, "scene")
            scenes.Add(New String() {Db.Col(r, "title"), Db.Col(r, "details"), Db.Col(r, "image")})
        Next
        If scenes.Count = 0 Then
            Dim first As String = Db.Col(row, "motion_media")
            If first = "" Then first = Db.Col(row, "hero_image")
            scenes.Add(New String() {siteName, Db.Col(row, "tagline"), first})
            For Each r As DataRow In KindRows(items, "collection")
                scenes.Add(New String() {Db.Col(r, "title"), Db.Col(r, "details"), Db.Col(r, "image")})
            Next
        End If

        If Db.Col(row, "template") = "Real Estate" Then
            EstatePage(row, siteName, folder, items, prods, pages, scenes)
            Return folder
        End If
        If Db.Col(row, "template") = "Editorial" Then
            EditorialPage(row, siteName, folder, items, prods, pages)
            Return folder
        End If
        If IsShowTemplate(Db.Col(row, "template")) Then
            ShowcasePage(row, siteName, folder, items, prods, pages, Db.Col(row, "template"))
            Return folder
        End If

        Dim film As New StringBuilder()
        Dim marq As New StringBuilder()
        For k As Integer = 0 To scenes.Count - 1
            Dim m As String = scenes(k)(2).Trim()
            Dim ve As String = Path.GetExtension(m).ToLower()
            Dim layer As String = ""
            If m <> "" AndAlso (Directory.Exists(m) OrElse ve = ".mp4" OrElse ve = ".webm" OrElse ve = ".mov" OrElse ve = ".m4v") Then
                Dim isF As Boolean = False
                Dim count As Integer = 0
                Dim ext As String = ""
                Dim src As String = CopyMotionMedia(m, folder, isF, count, ext, "scene" & (k + 1), 240, True)
                If isF Then
                    layer = "<canvas class='m' data-dir='" & H(src) & "' data-count='" & count & "' data-ext='" & H(ext) & "'></canvas>"
                ElseIf src <> "" Then
                    layer = "<video class='m' src='" & H(src) & "' muted playsinline preload='auto'></video>"
                End If
            End If
            If layer = "" Then layer = "<div class='m still'" & BgStyle(ImageSrc(m, folder)) & "></div>"
            film.AppendLine("<div class='scene'>" & layer & "<div class='t" & If(k = 0, " first", "") & "'><span class='ix'>" & (k + 1).ToString("00") & " / " & scenes.Count.ToString("00") & "</span><h2>" & H(scenes(k)(0)) & "</h2><p>" & H(scenes(k)(1)) & "</p></div></div>")
            marq.Append("<span>" & H(scenes(k)(0)) & "</span>")
        Next

        Dim info As New StringBuilder()
        info.AppendLine("<section id='about'><h3>" & H(If(Db.Col(row, "story_heading") <> "", Db.Col(row, "story_heading"), "About")) & "</h3>")
        info.Append(BodyHtml(If(Db.Col(row, "content") <> "", Db.Col(row, "content"), Db.Col(row, "description"))))
        info.AppendLine("</section>")
        Dim feats() As DataRow = KindRows(items, "feature")
        If feats.Length > 0 Then
            info.Append("<section class='grid'>")
            For Each f As DataRow In feats
                info.Append("<div><h4>" & H(Db.Col(f, "title")) & "</h4><p>" & H(Db.Col(f, "details")) & "</p></div>")
            Next
            info.AppendLine("</section>")
        End If
        Dim ordList As New List(Of DataRow)
        For Each op As DataRow In prods.Rows
            Dim opr As Decimal = 0
            Decimal.TryParse(Db.Col(op, "price"), opr)
            If opr > 0 Then ordList.Add(op)
        Next
        If prods.Rows.Count > 0 Then
            info.Append("<section id='offer'><h3>What we offer</h3><div class='pg'>")
            For Each p As DataRow In prods.Rows
                Dim price As Decimal = 0
                Decimal.TryParse(Db.Col(p, "price"), price)
                Dim pname As String = Db.Col(p, "name")
                Dim psrc As String = ImageSrc(Db.Col(p, "image"), folder)
                Dim pim As String
                If psrc <> "" Then
                    pim = "<div class='im'" & BgStyle(psrc) & "></div>"
                Else
                    pim = "<div class='im ph'><span>" & H(If(pname.Length > 0, pname.Substring(0, 1).ToUpper(), "?")) & "</span></div>"
                End If
                Dim pbadge As String = ""
                If Db.Col(p, "badge") <> "" Then pbadge = "<span class='bd'>" & H(Db.Col(p, "badge")) & "</span>"
                info.Append("<div class='pc'><div class='pw'>" & pim & "</div>" & pbadge & "<div class='pi'><h5>" & H(pname) & "</h5><em>" & H(Db.Col(p, "category")) & "</em>" &
                            If(price > 0, "<b>" & H(Db.Col(row, "currency")) & " " & Fmt(price) & "</b><a class='buy' href='orders.html?add=" & ordList.IndexOf(p) & "'>Order now</a>", "") & "</div></div>")
            Next
            info.Append("</div>")
            info.AppendLine("</section>")
        End If
        info.Append("<section id='contact'><h3>Contact</h3>")
        For Each key As String In New String() {"phone", "email", "location", "hours"}
            If Db.Col(row, key) <> "" Then info.Append("<p>" & H(Db.Col(row, key)) & "</p>")
        Next
        Dim wa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        If wa <> "" Then info.Append("<p><a class='btn' href='https://wa.me/" & wa & "'>Chat on WhatsApp</a></p>")
        info.AppendLine("</section>")

        Dim accent As String = ThemeAccent(Db.Col(row, "theme"))
        If accent = "" Then accent = "#c9a227"
        Dim navHtml As String = "<a href='#about'>About</a>"
        If prods.Rows.Count > 0 Then navHtml &= "<a href='#offer'>Offer</a>"
        navHtml &= ExtraNav(pages)
        If ordList.Count > 0 Then navHtml &= "<a href='orders.html'>Order</a>"
        navHtml &= "<a href='#contact'>Contact</a>"
        Dim page As String = CinePageHtml().Replace("[[TITLE]]", H(If(Db.Col(row, "page_title") <> "", Db.Col(row, "page_title"), siteName))).
            Replace("[[NAME]]", H(siteName)).Replace("[[A]]", accent).Replace("[[N]]", scenes.Count.ToString()).
            Replace("[[NAV]]", navHtml).Replace("[[MARQ]]", marq.ToString()).
            Replace("[[FILM]]", film.ToString()).Replace("[[INFO]]", info.ToString())
        If ordList.Count > 0 Then
            Dim ci As Integer = page.IndexOf("</style>")
            If ci > 0 Then page = page.Insert(ci, ".buy{display:inline-block;margin-top:12px;padding:9px 18px;border:1px solid var(--a);color:var(--a);text-decoration:none;font-size:11px;letter-spacing:.24em;text-transform:uppercase;transition:all .3s}.buy:hover{background:var(--a);color:#07070a}.pi b{display:block}")
        End If
        page = ApplyMixVars(page, Db.Col(row, "theme"), False)
        File.WriteAllText(Path.Combine(folder, "index.html"), page, New UTF8Encoding(False))
        WriteExtraPages(row, siteName, folder, pages, accent, ordList.Count > 0)
        WriteOrdersPage(row, siteName, folder, pages, ordList, accent)
        Return folder
    End Function


    ' ===== REAL ESTATE TEMPLATE (luxury property page, scroll film, stats, residences with hover preview, gallery, private viewing form) =====
    ' Text between *stars* is shown in italic serif and the accent colour, for example:  THE CITY, *in silence.*
    Private Function EmWords(s As String) As String
        Dim t As String = H(s)
        Dim parts() As String = t.Split("*"c)
        If parts.Length < 3 OrElse parts.Length Mod 2 = 0 Then Return t.Replace("*", "")
        Dim sb As New StringBuilder()
        For i As Integer = 0 To parts.Length - 1
            If i Mod 2 = 1 Then
                sb.Append("<em>" & parts(i) & "</em>")
            Else
                sb.Append(parts(i))
            End If
        Next
        Return sb.ToString()
    End Function

    Private Sub EstatePage(row As DataRow, siteName As String, folder As String, items As DataTable, prods As DataTable, pages As DataTable, scenes As List(Of String()))
        Dim cur As String = Db.Col(row, "currency")

        ' --- hero film: one layer per scroll scene ---
        Dim film As New StringBuilder()
        For k As Integer = 0 To scenes.Count - 1
            Dim m As String = scenes(k)(2).Trim()
            Dim ve As String = Path.GetExtension(m).ToLower()
            Dim layer As String = ""
            If m <> "" AndAlso (Directory.Exists(m) OrElse ve = ".mp4" OrElse ve = ".webm" OrElse ve = ".mov" OrElse ve = ".m4v") Then
                Dim isF As Boolean = False
                Dim count As Integer = 0
                Dim ext As String = ""
                Dim src As String = CopyMotionMedia(m, folder, isF, count, ext, "scene" & (k + 1), 240, True)
                If isF Then
                    layer = "<canvas class='m' data-dir='" & H(src) & "' data-count='" & count & "' data-ext='" & H(ext) & "'></canvas>"
                ElseIf src <> "" Then
                    layer = "<video class='m' src='" & H(src) & "' muted playsinline preload='auto'></video>"
                End If
            End If
            If layer = "" Then layer = "<div class='m still'" & BgStyle(ImageSrc(m, folder)) & "></div>"
            film.AppendLine("<div class='scene'>" & layer & "<div class='t" & If(k = 0, " first", "") & "'><span class='ix'>" & (k + 1).ToString("00") & " / " & scenes.Count.ToString("00") & "</span><div class='hw'><h2>" & EmWords(scenes(k)(0)) & "</h2></div><p>" & H(scenes(k)(1)) & "</p></div></div>")
        Next

        ' --- scrolling title strip ---
        Dim marq As New StringBuilder()
        For Each r As DataRow In KindRows(items, "highlight")
            marq.Append("<span>" & H(Db.Col(r, "title")) & "</span>")
        Next
        If marq.Length = 0 Then
            For Each sc As String() In scenes
                marq.Append("<span>" & H(sc(0)).Replace("*", "") & "</span>")
            Next
        End If

        ' --- intro statement ---
        Dim intro As String = ""
        If Db.Col(row, "intro_heading") <> "" Then
            intro = "<section class='intro'><h2>" & EmWords(Db.Col(row, "intro_heading")) & "</h2>" & If(Db.Col(row, "intro_text") <> "", "<p>" & H(Db.Col(row, "intro_text")) & "</p>", "") & "</section>"
        End If

        ' --- key facts: Story features (Title = number, Details = label) ---
        Dim stats As New StringBuilder()
        For Each f As DataRow In KindRows(items, "feature")
            stats.Append("<div class='st'><b class='sv' data-v='" & H(Db.Col(f, "title")) & "'>" & H(Db.Col(f, "title")) & "</b><span>" & H(Db.Col(f, "details")) & "</span></div>")
        Next
        Dim statsHtml As String = ""
        If stats.Length > 0 Then statsHtml = "<div class='stats' id='stats'>" & stats.ToString() & "</div>"

        ' --- about (cream section) ---
        Dim aboutHead As String = Db.Col(row, "story_heading")
        If aboutHead = "" Then aboutHead = "About"
        Dim eyebrow As String = ""
        If Db.Col(row, "est_year") <> "" Then eyebrow = "Est. " & Db.Col(row, "est_year")
        If Db.Col(row, "brand_line") <> "" Then eyebrow &= If(eyebrow <> "", "  /  ", "") & Db.Col(row, "brand_line")
        Dim aboutText As String = Db.Col(row, "content")
        If aboutText = "" Then aboutText = Db.Col(row, "description")
        Dim about As New StringBuilder()
        about.Append("<section id='about' class='cream'><div class='ab'><div class='abt'>")
        If eyebrow <> "" Then about.Append("<span class='eyebrow'>" & H(eyebrow) & "</span>")
        about.Append("<h2>" & EmWords(aboutHead) & "</h2>")
        about.Append(BodyHtml(aboutText).Replace("<h2>", "<h2 class='x'>"))
        about.Append("</div><div class='abi'" & BgStyle(ImageSrc(Db.Col(row, "story_image"), folder)) & "></div></div></section>")

        ' --- gallery: Lookbook items scroll sideways ---
        Dim looks() As DataRow = KindRows(items, "lookbook")
        Dim gal As New StringBuilder()
        If looks.Length > 0 Then
            gal.Append("<section class='hz' id='gallery'><div class='hzs'><div class='hzh'><h2>The <em>gallery.</em></h2><span>" & looks.Length & " views</span></div><div class='trk'>")
            For i As Integer = 0 To looks.Length - 1
                Dim gs As String = ImageSrc(Db.Col(looks(i), "image"), folder)
                If gs <> "" Then
                    gal.Append("<figure class='gi'><div class='gp'" & BgStyle(gs) & "></div>")
                Else
                    gal.Append("<figure class='gi'><div class='gp ph' data-n='" & (i + 1).ToString("00") & "'></div>")
                End If
                gal.Append("<figcaption><b>" & H(Db.Col(looks(i), "title")) & "</b><span>" & H(Db.Col(looks(i), "details")) & "</span></figcaption></figure>")
            Next
            gal.Append("</div></div></section>")
        End If

        ' --- residences: Products. Name = residence, Category = beds/size line, Price, Badge, Image (shown on hover) ---
        Dim res As New StringBuilder()
        Dim opts As New StringBuilder("<option value=''>Any residence</option>")
        If prods.Rows.Count > 0 Then
            res.Append("<section class='rs' id='residences'><div class='hd'><h2>The <em>residences.</em></h2><span>" & prods.Rows.Count & " homes</span></div>")
            Dim n As Integer = 0
            For Each p As DataRow In prods.Rows
                n += 1
                Dim price As Decimal = 0
                Decimal.TryParse(Db.Col(p, "price"), price)
                Dim pname As String = Db.Col(p, "name")
                Dim psrc As String = ImageSrc(Db.Col(p, "image"), folder)
                Dim pbadge As String = ""
                If Db.Col(p, "badge") <> "" Then pbadge = "<em>" & H(Db.Col(p, "badge")) & "</em>"
                Dim pprice As String = ""
                If price > 0 Then pprice = H(cur) & " " & Fmt(price)
                res.Append("<a class='res' href='#visit' data-n='" & H(pname) & "' data-img='" & H(psrc) & "'><span class='no'>" & n.ToString("00") & "</span><span class='nm'>" & H(pname) & pbadge & "</span><span class='sp'>" & H(Db.Col(p, "category")) & "</span><span class='pr'>" & pprice & "</span><span class='ar'>&#8599;</span>")
                If psrc <> "" Then res.Append("<i class='th'" & BgStyle(psrc) & "></i>")
                res.Append("</a>")
                opts.Append("<option>" & H(pname) & "</option>")
            Next
            res.Append("</section>")
        End If

        ' --- life here: Collections (Title, Details, Image) ---
        Dim cols() As DataRow = KindRows(items, "collection")
        Dim life As New StringBuilder()
        If cols.Length > 0 Then
            life.Append("<div class='lf-h'><h2>Life <em>here.</em></h2></div><div class='lfw'>")
            For i As Integer = 0 To cols.Length - 1
                Dim ls As String = ImageSrc(Db.Col(cols(i), "image"), folder)
                life.Append("<article class='lf'><div class='li" & If(ls = "", " ph", "") & "'" & BgStyle(ls) & "></div><div class='lt'><span>" & (i + 1).ToString("00") & "</span><h3>" & H(Db.Col(cols(i), "title")) & "</h3><p>" & H(Db.Col(cols(i), "details")) & "</p></div></article>")
            Next
            life.Append("</div>")
        End If

        ' --- private viewing: contact details and links ---
        Dim info As New StringBuilder()
        Dim keys() As String = {"phone", "email", "location", "hours"}
        Dim labs() As String = {"Call", "Email", "Visit", "Hours"}
        For i As Integer = 0 To 3
            If Db.Col(row, keys(i)) <> "" Then info.Append("<li><small>" & labs(i) & "</small>" & H(Db.Col(row, keys(i))) & "</li>")
        Next
        Dim wa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        If wa <> "" Then info.Append("<li><small>WhatsApp</small><a href='https://wa.me/" & wa & "'>Message us</a></li>")
        Dim social As New StringBuilder()
        For Each r As DataRow In KindRows(items, "social")
            If FixUrl(Db.Col(r, "link")) <> "" Then social.Append("<a href='" & H(FixUrl(Db.Col(r, "link"))) & "' target='_blank' rel='noopener'>" & H(Db.Col(r, "title")) & "</a>")
        Next

        Dim nav As String = "<a href='#about'>About</a>"
        If looks.Length > 0 Then nav &= "<a href='#gallery'>Gallery</a>"
        If prods.Rows.Count > 0 Then nav &= "<a href='#residences'>Residences</a>"
        nav &= ExtraNav(pages)
        nav &= "<a class='cta' href='#visit'>Private viewing</a>"

        Dim accent As String = ThemeAccent(Db.Col(row, "theme"))
        If accent = "" Then accent = "#e3b873"
        Dim foot As String = Db.Col(row, "location")
        If foot = "" Then foot = Db.Col(row, "tagline")
        Dim pageTitle As String = Db.Col(row, "page_title")
        If pageTitle = "" Then pageTitle = siteName

        Dim page As String = EstatePageHtml().Replace("[[TITLE]]", H(pageTitle)).Replace("[[NAME]]", H(siteName)).Replace("[[A]]", accent).
            Replace("[[N]]", scenes.Count.ToString()).Replace("[[NAV]]", nav).Replace("[[FILM]]", film.ToString()).Replace("[[MARQ]]", marq.ToString()).
            Replace("[[INTRO]]", intro).Replace("[[STATS]]", statsHtml).Replace("[[ABOUT]]", about.ToString()).Replace("[[GAL]]", gal.ToString()).
            Replace("[[RES]]", res.ToString()).Replace("[[LIFE]]", life.ToString()).Replace("[[INFO]]", info.ToString()).Replace("[[SOCIAL]]", social.ToString()).
            Replace("[[OPTS]]", opts.ToString()).Replace("[[WA]]", wa).Replace("[[MAIL]]", H(Db.Col(row, "email"))).Replace("[[VEYE]]", "By appointment").
            Replace("[[FOOT]]", H(foot))
        page = ApplyMixVars(page, Db.Col(row, "theme"), True)
        File.WriteAllText(Path.Combine(folder, "index.html"), page, New UTF8Encoding(False))
        WriteExtraPages(row, siteName, folder, pages, accent, False)
    End Sub

    ' Page shell of the Real Estate template. Tokens [[...]] are replaced in EstatePage.
    Private Function EstatePageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='#0a0b0f'><title>[[TITLE]]</title>")
        sb.AppendLine("<link rel='preconnect' href='https://fonts.googleapis.com'><link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>")
        sb.AppendLine("<link href='https://fonts.googleapis.com/css2?family=Syne:wght@600;700;800&family=Cormorant+Garamond:ital,wght@0,500;1,500;1,600&family=Inter:wght@300;400;500;600&display=swap' rel='stylesheet'>")
        sb.AppendLine("<style>")
        sb.AppendLine(":root{--a:[[A]];--bg:#0a0b0f;--ink:#f2ede4;--mut:rgba(242,237,228,.62);--cream:#efe8da;--dk:#16130e;--sans:'Syne','Helvetica Neue',Arial,sans-serif;--serif:'Cormorant Garamond','Playfair Display',Georgia,'Times New Roman',serif;--body:'Inter','Segoe UI',system-ui,-apple-system,sans-serif}")
        sb.AppendLine("*{box-sizing:border-box;margin:0;padding:0}html{scroll-behavior:smooth;-webkit-text-size-adjust:100%}html.lock,html.lock body{overflow:hidden}")
        sb.AppendLine("body{background:var(--bg);color:var(--ink);font-family:var(--body);font-weight:300;line-height:1.7;-webkit-font-smoothing:antialiased;overflow-x:hidden}")
        sb.AppendLine("a{color:inherit;text-decoration:none}em{font-family:var(--serif);font-style:italic;font-weight:500;text-transform:none;letter-spacing:-.01em}")
        sb.AppendLine("#pre{position:fixed;inset:0;z-index:100;background:var(--bg);display:flex;flex-direction:column;align-items:center;justify-content:center;gap:24px;transition:opacity .9s ease,visibility .9s}#pre.done{opacity:0;visibility:hidden}")
        sb.AppendLine("#pre .pn{font-family:var(--sans);font-size:clamp(20px,3.6vw,38px);font-weight:700;letter-spacing:.5em;text-transform:uppercase;padding-left:.5em}")
        sb.AppendLine("#pre .pb{width:min(260px,60vw);height:1px;background:rgba(255,255,255,.18);overflow:hidden}#pre .pb i{display:block;height:100%;background:var(--a);transform-origin:0 50%;transform:scaleX(0);transition:transform .25s}")
        sb.AppendLine("#pre .pp{font-size:11px;letter-spacing:.4em;color:var(--mut)}")
        sb.AppendLine("#bar{position:fixed;top:0;left:0;right:0;height:2px;background:var(--a);transform-origin:0 50%;transform:scaleX(0);z-index:60}")
        sb.AppendLine("header{position:fixed;top:0;left:0;right:0;z-index:50;display:flex;align-items:center;justify-content:space-between;padding:calc(20px + env(safe-area-inset-top)) 4vw 20px;color:#fff;mix-blend-mode:difference}")
        sb.AppendLine("header b{font-family:var(--sans);font-weight:700;letter-spacing:.36em;text-transform:uppercase;font-size:14px}")
        sb.AppendLine("header nav{display:flex;align-items:center;gap:30px}header nav a{font-size:11px;letter-spacing:.28em;text-transform:uppercase;opacity:.85;transition:opacity .3s}header nav a:hover{opacity:1}")
        sb.AppendLine("header .cta{border:1px solid #fff;border-radius:40px;padding:9px 20px;opacity:1}")
        sb.AppendLine("#cnt{font-size:11px;letter-spacing:.3em;font-variant-numeric:tabular-nums;opacity:.8}")
        sb.AppendLine("#film{position:relative}#stage{position:sticky;top:0;height:100vh;height:100svh;overflow:hidden;perspective:1200px;background:#000}")
        sb.AppendLine(".scene{position:absolute;inset:0;opacity:0;visibility:hidden;overflow:hidden}.scene:first-child{opacity:1;visibility:visible}")
        sb.AppendLine(".m{position:absolute;inset:0;width:100%;height:100%;will-change:transform}video.m{object-fit:cover}")
        sb.AppendLine(".still{background:radial-gradient(circle at 72% 28%,var(--a),#14161c 62%,#07080b) center/cover no-repeat}")
        sb.AppendLine("#stage::after{content:'';position:absolute;inset:0;z-index:5;pointer-events:none;background:radial-gradient(ellipse at 50% 45%,rgba(0,0,0,0) 40%,rgba(0,0,0,.55) 100%),linear-gradient(180deg,rgba(0,0,0,.34),rgba(0,0,0,0) 24%,rgba(0,0,0,0) 52%,rgba(0,0,0,.66))}")
        sb.AppendLine(".t{position:absolute;left:4vw;right:4vw;bottom:10vh;z-index:6;will-change:transform,opacity;pointer-events:none;text-shadow:0 4px 40px rgba(0,0,0,.5)}")
        sb.AppendLine(".t .ix{display:block;font-size:11px;letter-spacing:.42em;color:var(--a);margin-bottom:16px;font-weight:500;opacity:0}")
        sb.AppendLine(".hw{overflow:hidden;padding:.05em 0 .12em}")
        sb.AppendLine(".t h2{font-family:var(--sans);font-weight:800;font-size:clamp(40px,9.4vw,170px);line-height:.92;letter-spacing:-.04em;text-transform:uppercase;will-change:transform}")
        sb.AppendLine(".t h2 em{font-size:1.02em;color:var(--a);letter-spacing:-.02em}")
        sb.AppendLine(".t p{max-width:520px;font-size:clamp(14px,1.3vw,18px);margin-top:20px;color:var(--ink);opacity:0}")
        sb.AppendLine("#dots{position:absolute;right:max(14px,2vw);top:50%;transform:translateY(-50%);display:grid;gap:14px;z-index:20}")
        sb.AppendLine("#dots button{width:14px;height:14px;background:none;border:0;cursor:pointer;position:relative}#dots button::before{content:'';position:absolute;left:50%;top:50%;width:3px;height:3px;background:rgba(255,255,255,.45);transform:translate(-50%,-50%);transition:all .4s}#dots button.on::before{height:26px;background:#fff}")
        sb.AppendLine(".hint{position:absolute;left:4vw;bottom:calc(24px + env(safe-area-inset-bottom));z-index:20;font-size:10px;letter-spacing:.42em;text-transform:uppercase;color:var(--mut);display:flex;align-items:center;gap:14px;transition:opacity .5s}")
        sb.AppendLine(".hint::before{content:'';width:46px;height:1px;background:var(--ink);transform-origin:0 50%;animation:hl 2s ease-in-out infinite}@keyframes hl{0%{transform:scaleX(0)}50%{transform:scaleX(1)}100%{transform:scaleX(0);transform-origin:100% 50%}}")
        sb.AppendLine(".mq{overflow:hidden;white-space:nowrap;padding:30px 0;border-top:1px solid rgba(255,255,255,.1);border-bottom:1px solid rgba(255,255,255,.1);background:#0b0c11}")
        sb.AppendLine(".mq div{display:inline-block;animation:mq 42s linear infinite;font-family:var(--sans);font-size:clamp(30px,5.4vw,78px);font-weight:800;letter-spacing:-.02em;text-transform:uppercase;color:transparent;-webkit-text-stroke:1px rgba(255,255,255,.32)}")
        sb.AppendLine(".mq span{margin:0 .5em}.mq span:nth-child(3n){color:var(--a);-webkit-text-stroke:0}@keyframes mq{to{transform:translateX(-50%)}}")
        sb.AppendLine(".intro{max-width:1180px;margin:auto;padding:150px 5vw 90px;text-align:left}")
        sb.AppendLine(".intro h2{font-family:var(--sans);font-weight:800;font-size:clamp(34px,6.2vw,96px);line-height:.98;letter-spacing:-.035em;text-transform:uppercase}.intro h2 em{color:var(--a)}")
        sb.AppendLine(".intro p{max-width:560px;margin-top:30px;font-size:17px;color:var(--mut)}")
        sb.AppendLine(".stats{max-width:1180px;margin:auto;display:grid;grid-template-columns:repeat(auto-fit,minmax(190px,1fr));border-top:1px solid rgba(255,255,255,.14);margin-bottom:40px}")
        sb.AppendLine(".st{padding:34px 22px 34px 0;border-right:1px solid rgba(255,255,255,.08)}.st:last-child{border-right:0}")
        sb.AppendLine(".st b{display:block;font-family:var(--sans);font-weight:700;font-size:clamp(38px,5vw,76px);letter-spacing:-.03em;line-height:1;font-variant-numeric:tabular-nums}")
        sb.AppendLine(".st span{display:block;margin-top:12px;font-size:11px;letter-spacing:.3em;text-transform:uppercase;color:var(--mut)}")
        sb.AppendLine(".cream{background:var(--cream);color:var(--dk)}")
        sb.AppendLine(".ab{max-width:1180px;margin:auto;padding:140px 5vw;display:grid;grid-template-columns:1.05fr .95fr;gap:7vw;align-items:center}")
        sb.AppendLine(".eyebrow{display:block;font-size:11px;letter-spacing:.4em;text-transform:uppercase;color:rgba(22,19,14,.55);margin-bottom:26px}")
        sb.AppendLine(".ab h2{font-family:var(--serif);font-weight:500;font-size:clamp(46px,7.4vw,118px);line-height:.92;letter-spacing:-.02em;margin-bottom:34px;text-transform:none}.ab h2 em{color:#8a6a2b}")
        sb.AppendLine(".ab h2.x{font-size:clamp(26px,3vw,40px);margin:34px 0 12px}")
        sb.AppendLine(".ab p{font-size:17px;color:rgba(22,19,14,.74);max-width:520px;margin-bottom:16px}")
        sb.AppendLine(".abi{aspect-ratio:4/5;background:#cfc6b4 center/cover no-repeat;box-shadow:0 50px 90px -40px rgba(22,19,14,.55)}")
        sb.AppendLine(".hz{position:relative;background:var(--bg)}.hzs{position:sticky;top:0;height:100vh;height:100svh;overflow:hidden;display:flex;flex-direction:column;justify-content:center}")
        sb.AppendLine(".hzh{padding:0 5vw 4vh;display:flex;justify-content:space-between;align-items:flex-end;gap:20px}")
        sb.AppendLine(".hzh h2{font-family:var(--sans);font-weight:800;font-size:clamp(32px,5.4vw,84px);line-height:.95;letter-spacing:-.035em;text-transform:uppercase}.hzh h2 em{color:var(--a)}")
        sb.AppendLine(".hzh span{font-size:11px;letter-spacing:.34em;text-transform:uppercase;color:var(--mut);white-space:nowrap}")
        sb.AppendLine(".trk{display:flex;gap:2.4vw;padding:0 5vw;will-change:transform;width:max-content}")
        sb.AppendLine(".gi{width:clamp(250px,34vw,520px);flex:none}.gp{aspect-ratio:4/5;background:#171a21 center/cover no-repeat;position:relative;overflow:hidden}")
        sb.AppendLine(".gp.ph{background:radial-gradient(circle at 30% 20%,var(--a),#12141a 72%)}.gp.ph::after{content:attr(data-n);position:absolute;left:18px;bottom:8px;font-family:var(--sans);font-weight:800;font-size:90px;color:rgba(255,255,255,.2)}")
        sb.AppendLine(".gi figcaption{display:flex;justify-content:space-between;gap:12px;margin-top:16px;font-size:12px;letter-spacing:.22em;text-transform:uppercase}.gi figcaption span{color:var(--mut);text-align:right}")
        sb.AppendLine(".rs{max-width:1180px;margin:auto;padding:140px 5vw 90px}")
        sb.AppendLine(".rs .hd{display:flex;justify-content:space-between;align-items:flex-end;gap:20px;margin-bottom:40px}")
        sb.AppendLine(".rs h2,.lf-h h2,.vs h2{font-family:var(--sans);font-weight:800;font-size:clamp(34px,6vw,96px);line-height:.95;letter-spacing:-.035em;text-transform:uppercase}.rs h2 em,.lf-h h2 em,.vs h2 em{color:var(--a)}")
        sb.AppendLine(".rs .hd span{font-size:11px;letter-spacing:.34em;text-transform:uppercase;color:var(--mut)}")
        sb.AppendLine(".res{position:relative;display:grid;grid-template-columns:60px 1.4fr 1.2fr auto 40px;gap:18px;align-items:center;padding:30px 0;border-top:1px solid rgba(255,255,255,.14);font-family:var(--sans);transition:padding .5s cubic-bezier(.2,.7,.2,1),color .4s}")
        sb.AppendLine(".res:last-child{border-bottom:1px solid rgba(255,255,255,.14)}.res:hover{padding-left:22px;color:var(--a)}")
        sb.AppendLine(".res .no{font-family:var(--body);font-size:12px;letter-spacing:.3em;color:var(--mut)}")
        sb.AppendLine(".res .nm{font-weight:800;font-size:clamp(24px,3.6vw,52px);line-height:1;letter-spacing:-.03em;text-transform:uppercase}.res .nm em{font-size:.42em;letter-spacing:.02em;margin-left:14px;color:var(--a);text-transform:none}")
        sb.AppendLine(".res .sp{font-family:var(--body);font-size:13px;letter-spacing:.14em;text-transform:uppercase;color:var(--mut)}")
        sb.AppendLine(".res .pr{font-family:var(--body);font-size:15px;font-weight:500;white-space:nowrap}.res .ar{font-size:26px;text-align:right;transition:transform .4s}.res:hover .ar{transform:translate(4px,-4px)}")
        sb.AppendLine(".res .th{display:none}")
        sb.AppendLine("#pv{position:fixed;left:0;top:0;width:min(340px,30vw);aspect-ratio:4/3;z-index:30;pointer-events:none;background:#171a21 center/cover no-repeat;opacity:0;transform:scale(.85);transition:opacity .35s,transform .35s;box-shadow:0 40px 80px -30px #000}#pv.on{opacity:1;transform:scale(1)}")
        sb.AppendLine(".lf-h{max-width:1180px;margin:auto;padding:100px 5vw 20px}")
        sb.AppendLine(".lf{max-width:1180px;margin:auto;padding:40px 5vw;display:grid;grid-template-columns:1.1fr .9fr;gap:5vw;align-items:center}.lf:nth-of-type(even){grid-template-columns:.9fr 1.1fr}.lf:nth-of-type(even) .li{order:2}")
        sb.AppendLine(".li{aspect-ratio:16/11;background:#171a21 center/cover no-repeat;overflow:hidden}.li.ph{background:radial-gradient(circle at 70% 30%,var(--a),#12141a 72%)}")
        sb.AppendLine(".lt span{font-size:11px;letter-spacing:.4em;color:var(--a)}.lt h3{font-family:var(--serif);font-weight:500;font-size:clamp(36px,4.8vw,72px);line-height:.98;margin:14px 0 18px;letter-spacing:-.02em}.lt p{color:var(--mut);max-width:440px}")
        sb.AppendLine(".vs{max-width:1180px;margin:auto;padding:150px 5vw 110px;display:grid;grid-template-columns:1fr 1fr;gap:6vw}")
        sb.AppendLine(".gl.go{animation:gl .9s steps(1) 1}")
        sb.AppendLine("@keyframes gl{0%{clip-path:inset(10% 0 70% 0);transform:translateX(-10px)}15%{clip-path:inset(60% 0 10% 0);transform:translateX(12px)}30%{clip-path:inset(30% 0 40% 0);transform:translateX(-6px)}45%{clip-path:inset(0 0 80% 0);transform:translateX(7px)}60%{clip-path:inset(75% 0 0 0);transform:translateX(-4px)}80%{clip-path:inset(0);transform:none}100%{clip-path:inset(0);transform:none}}")
        sb.AppendLine(".vs ul{list-style:none;margin-top:40px}.vs li{padding:16px 0;border-top:1px solid rgba(255,255,255,.12);font-size:16px}.vs li small{display:block;font-size:10px;letter-spacing:.34em;text-transform:uppercase;color:var(--mut);margin-bottom:2px}")
        sb.AppendLine(".so{display:flex;flex-wrap:wrap;gap:12px;margin-top:30px}.so a{border:1px solid rgba(255,255,255,.28);border-radius:40px;padding:8px 18px;font-size:11px;letter-spacing:.24em;text-transform:uppercase;transition:all .3s}.so a:hover{background:var(--a);border-color:var(--a);color:#111}")
        sb.AppendLine("form{display:grid;gap:14px;align-content:start}form label{display:block;font-size:10px;letter-spacing:.34em;text-transform:uppercase;color:var(--mut);margin-bottom:6px}")
        sb.AppendLine("form input,form select,form textarea{width:100%;background:transparent;border:0;border-bottom:1px solid rgba(255,255,255,.28);color:var(--ink);font:inherit;font-size:16px;padding:10px 0;border-radius:0;outline:0;transition:border-color .3s}")
        sb.AppendLine("form select option{color:#111}form input:focus,form select:focus,form textarea:focus{border-color:var(--a)}form textarea{min-height:90px;resize:vertical}")
        sb.AppendLine(".row2{display:grid;grid-template-columns:1fr 1fr;gap:20px}")
        sb.AppendLine(".btn{display:inline-flex;align-items:center;justify-content:center;gap:12px;background:var(--a);color:#14110a;border:0;cursor:pointer;padding:18px 40px;border-radius:60px;font-family:var(--body);font-weight:600;font-size:12px;letter-spacing:.26em;text-transform:uppercase;transition:transform .25s,box-shadow .4s;will-change:transform;justify-self:start}.btn:hover{box-shadow:0 20px 50px -14px var(--a)}")
        sb.AppendLine("#fm{font-size:13px;color:var(--a);min-height:20px}")
        sb.AppendLine("footer{display:flex;justify-content:space-between;gap:20px;flex-wrap:wrap;padding:34px 4vw calc(34px + env(safe-area-inset-bottom));border-top:1px solid rgba(255,255,255,.1);color:var(--mut);font-size:11px;letter-spacing:.3em;text-transform:uppercase}")
        sb.AppendLine(".rv{opacity:0;transform:translate3d(0,44px,0);transition:opacity 1s cubic-bezier(.2,.7,.2,1),transform 1s cubic-bezier(.2,.7,.2,1)}.rv.in{opacity:1;transform:none}")
        sb.AppendLine("@media(max-width:860px){header nav a:not(.cta){display:none}.ab,.lf,.vs{grid-template-columns:1fr}.lf:nth-of-type(even) .li{order:0}.lf:nth-of-type(even){grid-template-columns:1fr}.res{grid-template-columns:40px 1fr auto;gap:10px 14px;padding:24px 0}.res .sp{grid-column:2/4;grid-row:2}.res .ar{display:none}.res .th{display:block;grid-column:2/4;height:120px;background:#171a21 center/cover no-repeat;margin-top:10px}.row2{grid-template-columns:1fr}.t{bottom:12vh}#dots{right:8px}.hzh{flex-direction:column;align-items:flex-start}.st{border-right:0;border-bottom:1px solid rgba(255,255,255,.08)}.intro{padding-top:110px}.ab{padding:90px 6vw}.rs{padding-top:100px}#pv{display:none}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){.mq div,.hint::before{animation:none}.rv{opacity:1;transform:none;transition:none}.gl.go{animation:none}}")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<div id='pre'><div class='pn'>[[NAME]]</div><div class='pb'><i></i></div><div class='pp'>0%</div></div><div id='bar'></div><div id='pv'></div>")
        sb.AppendLine("<header><b>[[NAME]]</b><nav><span id='cnt'></span>[[NAV]]</nav></header>")
        sb.AppendLine("<div id='film' style='height:calc([[N]] * 230vh)'><div id='stage'>[[FILM]]<div id='dots'></div><div class='hint' id='hint'>Scroll to enter</div></div></div>")
        sb.AppendLine("<div class='mq'><div>[[MARQ]][[MARQ]]</div></div>")
        sb.AppendLine("[[INTRO]][[STATS]][[ABOUT]][[GAL]][[RES]][[LIFE]]")
        sb.AppendLine("<section class='vs' id='visit'><div><span class='eyebrow' style='color:var(--mut)'>[[VEYE]]</span><h2 class='gl' id='vh'>Private <em>viewing.</em></h2><ul>[[INFO]]</ul><div class='so'>[[SOCIAL]]</div></div>")
        sb.AppendLine("<form id='vf' data-wa='[[WA]]' data-mail='[[MAIL]]'><div class='row2'><div><label for='fn'>Name</label><input id='fn' name='n' required autocomplete='name'></div><div><label for='fp'>Phone</label><input id='fp' name='p' autocomplete='tel'></div></div>")
        sb.AppendLine("<div><label for='fe'>Email</label><input id='fe' name='e' type='email' autocomplete='email'></div>")
        sb.AppendLine("<div class='row2'><div><label for='fr'>Residence</label><select id='fr' name='r'>[[OPTS]]</select></div><div><label for='fd'>Preferred date</label><input id='fd' name='d' type='date'></div></div>")
        sb.AppendLine("<div><label for='fm2'>Message</label><textarea id='fm2' name='m'></textarea></div>")
        sb.AppendLine("<button class='btn' type='submit'>Request a viewing &#8599;</button><div id='fm'></div></form></section>")
        sb.AppendLine("<footer><span>&copy; [[NAME]]</span><span>[[FOOT]]</span></footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$=function(s,e){return (e||d).querySelector(s)},$$=function(s,e){return [].slice.call((e||d).querySelectorAll(s))};")
        sb.AppendLine("function clamp(v){return v<0?0:v>1?1:v}function ease(v){return 1-Math.pow(1-v,3)}function pad(n){return n<10?'0'+n:''+n}")
        sb.AppendLine("var film=$('#film'),stage=$('#stage'),bar=$('#bar'),cnt=$('#cnt'),dotsEl=$('#dots'),pre=$('#pre'),hint=$('#hint'),pv=$('#pv');")
        sb.AppendLine("var calm=matchMedia('(prefers-reduced-motion: reduce)').matches,fine=matchMedia('(pointer:fine)').matches;")
        sb.AppendLine("var dpr=Math.min(window.devicePixelRatio||1,2);")
        sb.AppendLine("d.documentElement.classList.add('lock');")
        sb.AppendLine("try{history.scrollRestoration='manual'}catch(e){}")
        sb.AppendLine("var S=$$('.scene').map(function(el,i){")
        sb.AppendLine(" var m=$('.m',el),o={el:el,i:i,m:m,t:$('.t',el),h:$('h2',el),ix:$('.ix',el),p:$('.t p',el),cv:null,vid:null,ctx:null,n:0,im:[],started:false,key:'',onp:null};")
        sb.AppendLine(" if(m.tagName==='CANVAS'){o.cv=m;o.ctx=m.getContext('2d');o.n=parseInt(m.getAttribute('data-count'),10)||0}else if(m.tagName==='VIDEO'){o.vid=m}")
        sb.AppendLine(" return o});")
        sb.AppendLine("var N=S.length,cur=0,goal=0,mx=0,my=0,sx=0,sy=0,intro=calm?1:0,busy=false,ready=false,lastIdx=-1;")
        sb.AppendLine("function need(){if(!busy){busy=true;requestAnimationFrame(tick)}}")
        sb.AppendLine("function startLoad(o,cb){")
        sb.AppendLine(" if(o.started)return;o.started=true;")
        sb.AppendLine(" if(!o.cv||!o.n){if(cb)cb();return}")
        sb.AppendLine(" var i=0,active=0,done=0,dir=o.cv.getAttribute('data-dir'),ext=o.cv.getAttribute('data-ext');")
        sb.AppendLine(" function next(){while(active<6&&i<o.n){(function(k){active++;var g=new Image();g.decoding='async';")
        sb.AppendLine("  g.onload=g.onerror=function(){active--;done++;if(o.onp)o.onp(done/o.n);if(done>=o.n){if(cb)cb()}else next();need()};")
        sb.AppendLine("  g.src=dir+'f'+('0000'+(k+1)).slice(-5)+ext;o.im[k]=g})(i++)}}")
        sb.AppendLine(" next()}")
        sb.AppendLine("function chain(k){if(k>=N)return;startLoad(S[k],function(){chain(k+1)})}")
        sb.AppendLine("function pick(o,k){for(var j=k;j>=0;j--){var g=o.im[j];if(g&&g.complete&&g.naturalWidth)return g}return null}")
        sb.AppendLine("function fit(o,g,al){var w=o.cv.width,h=o.cv.height,k=Math.max(w/g.naturalWidth,h/g.naturalHeight);o.ctx.globalAlpha=al;o.ctx.drawImage(g,(w-g.naturalWidth*k)/2,(h-g.naturalHeight*k)/2,g.naturalWidth*k,g.naturalHeight*k)}")
        sb.AppendLine("function draw(o,p){if(!o.cv||!o.n)return;var f=p*(o.n-1),a=Math.floor(f),fr=f-a,key=a+':'+Math.round(fr*8)+':'+o.cv.width;if(key===o.key)return;")
        sb.AppendLine(" var g=pick(o,a);if(!g)return;o.key=key;o.ctx.globalAlpha=1;fit(o,g,1);var b=Math.min(o.n-1,a+1);")
        sb.AppendLine(" if(b>a&&fr>.04){var g2=o.im[b];if(g2&&g2.complete&&g2.naturalWidth)fit(o,g2,fr)}o.ctx.globalAlpha=1}")
        sb.AppendLine("function size(){var w=Math.min(Math.round(stage.clientWidth*dpr),2560),h=Math.round(stage.clientHeight*w/Math.max(1,stage.clientWidth));")
        sb.AppendLine(" S.forEach(function(o){if(o.cv){o.cv.width=w;o.cv.height=h;o.key=''}});sizeHz();need()}")
        sb.AppendLine("function maxS(){return Math.max(1,film.offsetHeight-innerHeight)}")
        sb.AppendLine("var hz=$('.hz'),trk=$('.trk'),hzs=$('.hzs');")
        sb.AppendLine("function sizeHz(){if(!hz||!trk||calm)return;hz.style.height=Math.max(innerHeight*1.2,trk.scrollWidth-innerWidth+innerHeight)+'px'}")
        sb.AppendLine("function tick(){busy=false;")
        sb.AppendLine(" goal=clamp(-film.getBoundingClientRect().top/maxS())*N;")
        sb.AppendLine(" cur+=(goal-cur)*(calm?1:.085);if(Math.abs(goal-cur)<.0004)cur=goal;")
        sb.AppendLine(" sx+=(mx-sx)*.06;sy+=(my-sy)*.06;")
        sb.AppendLine(" if(ready&&intro<1)intro=Math.min(1,intro+.016);")
        sb.AppendLine(" S.forEach(function(o,i){")
        sb.AppendLine("  var t=cur-i,op=(i?clamp((t+.15)/.3):1)*(i<N-1?clamp((1.15-t)/.3):1),p=clamp(t);")
        sb.AppendLine("  o.el.style.opacity=op;o.el.style.visibility=op>.001?'visible':'hidden';")
        sb.AppendLine("  if(op<=.001)return;")
        sb.AppendLine("  if(o.cv){if(Math.abs(t)<1.6)startLoad(o);draw(o,p)}")
        sb.AppendLine("  else if(o.vid&&o.vid.duration&&!o.vid.seeking){var tt=p*(o.vid.duration-.05);if(Math.abs(o.vid.currentTime-tt)>.03)o.vid.currentTime=tt}")
        sb.AppendLine("  if(!calm)o.m.style.transform='translate3d('+(-sx*14).toFixed(2)+'px,'+(-sy*9).toFixed(2)+'px,0) scale('+(1.05+p*.12).toFixed(4)+')';")
        sb.AppendLine("  var q=i?clamp((t-.04)/.26):intro,out=i<N-1?clamp((t-.72)/.22):0;")
        sb.AppendLine("  if(o.h)o.h.style.transform='translate3d(0,'+((1-ease(q))*108).toFixed(2)+'%,0)';")
        sb.AppendLine("  var sub=clamp((q-.4)/.5)*(1-out);")
        sb.AppendLine("  if(o.ix){o.ix.style.opacity=sub}")
        sb.AppendLine("  if(o.p){o.p.style.opacity=sub;o.p.style.transform='translate3d(0,'+((1-sub)*20).toFixed(1)+'px,0)'}")
        sb.AppendLine("  if(!calm){o.t.style.opacity=1-out;o.t.style.filter=out>.02?'blur('+(out*9).toFixed(1)+'px)':'none';")
        sb.AppendLine("   o.t.style.transform='translate3d(0,'+(-out*54).toFixed(1)+'px,0)'}")
        sb.AppendLine(" });")
        sb.AppendLine(" var idx=Math.min(N-1,Math.floor(cur+.2));")
        sb.AppendLine(" if(idx!==lastIdx){lastIdx=idx;cnt.textContent=pad(idx+1)+' / '+pad(N);$$('button',dotsEl).forEach(function(b,j){b.className=j===idx?'on':''})}")
        sb.AppendLine(" bar.style.transform='scaleX('+clamp(scrollY/Math.max(1,d.documentElement.scrollHeight-innerHeight)).toFixed(4)+')';")
        sb.AppendLine(" hint.style.opacity=goal<.08?1:0;")
        sb.AppendLine(" if(hz&&trk&&!calm){var hp=clamp(-hz.getBoundingClientRect().top/Math.max(1,hz.offsetHeight-innerHeight));trk.style.transform='translate3d('+(-hp*Math.max(0,trk.scrollWidth-innerWidth)).toFixed(1)+'px,0,0)'}")
        sb.AppendLine(" if(Math.abs(goal-cur)>0||Math.abs(mx-sx)>.002||Math.abs(my-sy)>.002||(ready&&intro<1))need()}")
        sb.AppendLine("S.forEach(function(o,i){var b=d.createElement('button');b.type='button';b.setAttribute('aria-label','Scene '+(i+1));b.onclick=function(){")
        sb.AppendLine(" window.scrollTo({top:film.offsetTop+((i?i+.42:0)/N)*maxS(),behavior:calm?'auto':'smooth'})};dotsEl.appendChild(b)});")
        sb.AppendLine("addEventListener('scroll',need,{passive:true});addEventListener('resize',size);")
        sb.AppendLine("if(fine&&!calm){addEventListener('mousemove',function(e){mx=e.clientX/innerWidth*2-1;my=e.clientY/innerHeight*2-1;need()});")
        sb.AppendLine(" $$('.btn').forEach(function(b){b.addEventListener('mousemove',function(e){var r=b.getBoundingClientRect();b.style.transform='translate('+((e.clientX-r.left-r.width/2)*.2).toFixed(1)+'px,'+((e.clientY-r.top-r.height/2)*.28).toFixed(1)+'px)'});b.addEventListener('mouseleave',function(){b.style.transform=''})})}")
        sb.AppendLine("var px=0,py=0,tx=0,ty=0,pvOn=false;")
        sb.AppendLine("function pvLoop(){px+=(tx-px)*.16;py+=(ty-py)*.16;pv.style.left=px+'px';pv.style.top=py+'px';if(pvOn||Math.abs(tx-px)>.5)requestAnimationFrame(pvLoop)}")
        sb.AppendLine("$$('.res').forEach(function(a){")
        sb.AppendLine(" if(fine){a.addEventListener('mouseenter',function(e){var im=a.getAttribute('data-img');if(!im)return;pv.style.backgroundImage='url('+im+')';pvOn=true;tx=px=e.clientX+30;ty=py=e.clientY-90;pv.classList.add('on');requestAnimationFrame(pvLoop)});")
        sb.AppendLine("  a.addEventListener('mousemove',function(e){tx=e.clientX+30;ty=e.clientY-90});")
        sb.AppendLine("  a.addEventListener('mouseleave',function(){pvOn=false;pv.classList.remove('on')})}")
        sb.AppendLine(" a.addEventListener('click',function(){var s=$('#fr');if(s)s.value=a.getAttribute('data-n')||''})});")
        sb.AppendLine("function count(el){var raw=el.getAttribute('data-v'),m=/^(\D*)([\d][\d,\.]*)(.*)$/.exec(raw);if(!m||calm)return;")
        sb.AppendLine(" var num=parseFloat(m[2].replace(/,/g,'')),dec=(m[2].split('.')[1]||'').length,com=m[2].indexOf(',')>-1,t0=null;if(isNaN(num))return;")
        sb.AppendLine(" function fmt(v){var s=v.toFixed(dec);if(com){var p=s.split('.');p[0]=p[0].replace(/\B(?=(\d{3})+(?!\d))/g,',');s=p.join('.')}return m[1]+s+m[3]}")
        sb.AppendLine(" function step(t){if(!t0)t0=t;var k=clamp((t-t0)/1700);el.textContent=fmt(num*ease(k));if(k<1)requestAnimationFrame(step)}requestAnimationFrame(step)}")
        sb.AppendLine("if('IntersectionObserver' in window){")
        sb.AppendLine(" var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');if(e.target.id==='vh')e.target.classList.add('go');$$('.sv',e.target).forEach(count);if(e.target.classList.contains('sv'))count(e.target);io.unobserve(e.target)}})},{threshold:.15});")
        sb.AppendLine(" $$('.rv,.intro,.stats,.lf,.rs,#vh').forEach(function(e){if(!e.classList.contains('stats')&&e.id!=='vh')e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("else{$$('.sv').forEach(function(e){e.textContent=e.getAttribute('data-v')})}")
        sb.AppendLine("var f=$('#vf');")
        sb.AppendLine("f.addEventListener('submit',function(e){e.preventDefault();var v=function(n){return (f.elements[n]||{}).value||''};")
        sb.AppendLine(" var t=['Private viewing request','Name: '+v('n'),'Phone: '+v('p'),'Email: '+v('e'),'Residence: '+(v('r')||'Any'),'Preferred date: '+v('d'),'Message: '+v('m')].join('\n');")
        sb.AppendLine(" var wa=f.getAttribute('data-wa'),ml=f.getAttribute('data-mail'),fm=$('#fm');")
        sb.AppendLine(" if(wa){fm.textContent='Opening WhatsApp...';location.href='https://wa.me/'+wa+'?text='+encodeURIComponent(t)}")
        sb.AppendLine(" else if(ml){fm.textContent='Opening your email...';location.href='mailto:'+ml+'?subject='+encodeURIComponent('Private viewing request')+'&body='+encodeURIComponent(t)}")
        sb.AppendLine(" else{fm.textContent='Thank you. We will be in touch.'}});")
        sb.AppendLine("var pb=$('.pb i',pre),pp=$('.pp',pre);")
        sb.AppendLine("function reveal(){if(ready)return;ready=true;pb.style.transform='scaleX(1)';pp.textContent='100%';pre.classList.add('done');d.documentElement.classList.remove('lock');size();need();setTimeout(function(){pre.style.display='none'},1000)}")
        sb.AppendLine("S[0].onp=function(v){pb.style.transform='scaleX('+v.toFixed(3)+')';pp.textContent=Math.round(v*100)+'%'};")
        sb.AppendLine("size();setTimeout(reveal,12000);")
        sb.AppendLine("startLoad(S[0],function(){setTimeout(function(){reveal();chain(1)},350)});")
        sb.AppendLine("need();")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    ' Premium cinematic page (preloader, canvas frame scrubbing with blending, word-by-word titles, 3D tilt, grain, marquee).
    ' Tokens [[TITLE]] [[NAME]] [[A]] [[N]] [[FILM]] [[INFO]] [[NAV]] [[MARQ]] are replaced in GenerateCinematic.
    Private Function CinePageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='#07070a'><title>[[TITLE]]</title><style>")
        sb.AppendLine(":root{--a:[[A]];--bg:#07070a;--ink:#f3f0ea;--mut:rgba(243,240,234,.62)}")
        sb.AppendLine("*{box-sizing:border-box;margin:0;padding:0}html{scroll-behavior:smooth;-webkit-text-size-adjust:100%}html.lock,html.lock body{overflow:hidden}")
        sb.AppendLine("body{background:var(--bg);color:var(--ink);font-family:'Inter','Segoe UI',system-ui,-apple-system,sans-serif;line-height:1.7;-webkit-font-smoothing:antialiased;overflow-x:hidden}")
        sb.AppendLine("a{color:inherit}")
        sb.AppendLine("#pre{position:fixed;inset:0;z-index:100;background:var(--bg);display:flex;flex-direction:column;align-items:center;justify-content:center;gap:26px;transition:opacity .9s ease,visibility .9s}")
        sb.AppendLine("#pre.done{opacity:0;visibility:hidden}")
        sb.AppendLine("#pre .pn{font-size:clamp(22px,4vw,44px);font-weight:800;letter-spacing:.5em;text-transform:uppercase;padding-left:.5em}")
        sb.AppendLine("#pre .pb{width:min(280px,60vw);height:2px;background:rgba(255,255,255,.14);overflow:hidden}#pre .pb i{display:block;height:100%;width:100%;background:var(--a);transform-origin:0 50%;transform:scaleX(0);transition:transform .25s}")
        sb.AppendLine("#pre .pp{font-size:12px;letter-spacing:.35em;color:var(--mut)}")
        sb.AppendLine("#bar{position:fixed;top:0;left:0;right:0;height:3px;background:var(--a);transform-origin:0 50%;transform:scaleX(0);z-index:60}")
        sb.AppendLine("header{position:fixed;top:0;left:0;right:0;z-index:50;display:flex;align-items:center;justify-content:space-between;padding:calc(22px + env(safe-area-inset-top)) 5vw 22px;mix-blend-mode:difference;color:#fff}")
        sb.AppendLine("header b{letter-spacing:.42em;text-transform:uppercase;font-size:14px}header nav{display:flex;align-items:center;gap:30px}header a{text-decoration:none;font-size:12px;letter-spacing:.28em;text-transform:uppercase;opacity:.85;transition:opacity .3s}header a:hover{opacity:1}")
        sb.AppendLine("#cnt{font-size:12px;letter-spacing:.3em;font-variant-numeric:tabular-nums;opacity:.8}")
        sb.AppendLine("#film{position:relative}#stage{position:sticky;top:0;height:100vh;height:100svh;overflow:hidden;perspective:1200px;background:#000}")
        sb.AppendLine(".scene{position:absolute;inset:0;opacity:0;visibility:hidden;overflow:hidden}.scene:first-child{opacity:1;visibility:visible}")
        sb.AppendLine(".m{position:absolute;inset:0;width:100%;height:100%;will-change:transform}video.m{object-fit:cover}.still{background:radial-gradient(circle at 70% 30%,var(--a),#07070a 72%) center/cover no-repeat}")
        sb.AppendLine("#stage::after{content:'';position:absolute;inset:0;z-index:5;pointer-events:none;background:radial-gradient(ellipse at 50% 45%,rgba(0,0,0,0) 38%,rgba(0,0,0,.62) 100%),linear-gradient(180deg,rgba(0,0,0,.38),rgba(0,0,0,0) 22%,rgba(0,0,0,0) 55%,rgba(0,0,0,.62))}")
        sb.AppendLine(".t{position:absolute;left:6vw;right:6vw;bottom:11vh;z-index:6;will-change:transform,opacity;transform-style:preserve-3d;pointer-events:none;text-shadow:0 4px 40px rgba(0,0,0,.55)}")
        sb.AppendLine(".t h2{font-size:clamp(40px,8vw,128px);line-height:.98;letter-spacing:-.035em;font-weight:800;text-transform:uppercase}")
        sb.AppendLine(".w{display:inline-block;overflow:hidden;vertical-align:top;padding:.04em .02em .1em;margin:-.04em -.02em -.1em}.w i{display:inline-block;font-style:normal;transform:translate3d(0,110%,0);will-change:transform}")
        sb.AppendLine(".t p,.t .ix{will-change:transform,opacity;opacity:0}")
        sb.AppendLine(".t .ix{display:block;font-size:12px;letter-spacing:.4em;color:var(--a);margin-bottom:18px;font-weight:700;text-shadow:none}")
        sb.AppendLine(".t p{max-width:540px;font-size:clamp(15px,1.5vw,19px);margin-top:22px;color:var(--ink)}")
        sb.AppendLine(".t.first{bottom:auto;top:50%;margin-top:-.5em;transform:translateY(-50%);text-align:center}.t.first h2{font-size:clamp(46px,12vw,200px)}.t.first p{margin-left:auto;margin-right:auto}")
        sb.AppendLine("#dots{position:absolute;right:max(16px,2.2vw);top:50%;transform:translateY(-50%);display:grid;gap:14px;z-index:20}")
        sb.AppendLine("#dots button{width:14px;height:14px;background:none;border:0;cursor:pointer;position:relative}#dots button::before{content:'';position:absolute;left:50%;top:50%;width:3px;height:3px;background:rgba(255,255,255,.45);transform:translate(-50%,-50%);transition:all .4s}#dots button.on::before{height:26px;background:#fff}")
        sb.AppendLine(".hint{position:absolute;left:50%;bottom:calc(26px + env(safe-area-inset-bottom));transform:translateX(-50%);z-index:20;font-size:11px;letter-spacing:.4em;text-transform:uppercase;color:var(--mut);display:flex;flex-direction:column;align-items:center;gap:10px;transition:opacity .5s}")
        sb.AppendLine(".hint::after{content:'';width:1px;height:38px;background:linear-gradient(var(--ink),transparent);animation:dr 2s ease-in-out infinite;transform-origin:50% 0}@keyframes dr{0%{transform:scaleY(0)}50%{transform:scaleY(1)}100%{transform:scaleY(0);transform-origin:50% 100%}}")
        sb.AppendLine("#glow{position:fixed;left:0;top:0;width:460px;height:460px;margin:-230px 0 0 -230px;border-radius:50%;background:radial-gradient(circle,var(--a),transparent 66%);opacity:.14;pointer-events:none;z-index:40;mix-blend-mode:screen;will-change:transform}")
        sb.AppendLine("#grain{position:fixed;inset:-50%;width:200%;height:200%;z-index:45;pointer-events:none;opacity:.07;background-image:url(""data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='180' height='180'><filter id='n'><feTurbulence type='fractalNoise' baseFrequency='.9' numOctaves='2' stitchTiles='stitch'/></filter><rect width='100%' height='100%' filter='url(%23n)'/></svg>"");animation:gr .9s steps(6) infinite}")
        sb.AppendLine("@keyframes gr{0%{transform:translate(0,0)}20%{transform:translate(-3%,2%)}40%{transform:translate(2%,-3%)}60%{transform:translate(-2%,-1%)}80%{transform:translate(3%,3%)}100%{transform:translate(0,0)}}")
        sb.AppendLine(".mq{overflow:hidden;white-space:nowrap;padding:34px 0;border-top:1px solid rgba(255,255,255,.1);border-bottom:1px solid rgba(255,255,255,.1);background:#0a0a0e}")
        sb.AppendLine(".mq div{display:inline-block;animation:mq 38s linear infinite;font-size:clamp(34px,6vw,84px);font-weight:800;letter-spacing:-.02em;text-transform:uppercase;color:transparent;-webkit-text-stroke:1px rgba(255,255,255,.34)}.mq span{margin:0 .45em}.mq span:nth-child(3n){color:var(--a);-webkit-text-stroke:0}")
        sb.AppendLine("@keyframes mq{to{transform:translateX(-50%)}}")
        sb.AppendLine("section{max-width:1080px;margin:auto;padding:130px 6vw;border-bottom:1px solid rgba(255,255,255,.08)}")
        sb.AppendLine("h3{font-size:clamp(34px,5.4vw,72px);line-height:1;letter-spacing:-.03em;margin-bottom:34px;font-weight:800;text-transform:uppercase}h3::before{content:'';display:block;width:56px;height:3px;background:var(--a);margin-bottom:26px}")
        sb.AppendLine("section p{color:var(--mut);font-size:18px;max-width:720px;margin-bottom:16px}")
        sb.AppendLine(".grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(240px,1fr));gap:22px}")
        sb.AppendLine(".grid>div{padding:34px 30px;border:1px solid rgba(255,255,255,.1);background:linear-gradient(145deg,rgba(255,255,255,.055),rgba(255,255,255,.012));border-radius:6px;transition:border-color .4s,box-shadow .4s;transform-style:preserve-3d;will-change:transform}")
        sb.AppendLine(".grid>div:hover{border-color:var(--a);box-shadow:0 30px 70px -30px var(--a)}h4{color:var(--a);font-size:18px;letter-spacing:.06em;text-transform:uppercase;margin-bottom:12px}.grid p{font-size:15px;margin:0}")
        sb.AppendLine(".line{display:flex;justify-content:space-between;align-items:baseline;gap:16px;padding:22px 0;border-bottom:1px solid rgba(255,255,255,.1);font-size:clamp(18px,2.4vw,28px);font-weight:600;transition:padding .4s,color .4s}.line:hover{padding-left:18px;color:var(--a)}")
        sb.AppendLine("small{font-size:12px;letter-spacing:.2em;text-transform:uppercase;opacity:.5;margin-left:12px;font-weight:500}.line b{font-weight:700;white-space:nowrap}")
        sb.AppendLine(".pg{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:22px}")
        sb.AppendLine(".pc{position:relative;border:1px solid rgba(255,255,255,.1);border-radius:8px;overflow:hidden;background:#0d0d11;transition:border-color .4s,box-shadow .4s;will-change:transform;transform-style:preserve-3d}.pc:hover{border-color:var(--a);box-shadow:0 30px 70px -30px var(--a)}")
        sb.AppendLine(".pw{overflow:hidden}.pc .im{aspect-ratio:4/5;background:#15151a center/cover no-repeat;transition:transform .9s cubic-bezier(.2,.7,.2,1)}.pc:hover .im{transform:scale(1.08)}")
        sb.AppendLine(".pc .im.ph{display:flex;align-items:center;justify-content:center;background:radial-gradient(circle at 30% 20%,var(--a),#101014 75%)}.pc .im.ph span{font-size:84px;font-weight:800;color:rgba(255,255,255,.85)}")
        sb.AppendLine(".pc .bd{position:absolute;top:12px;left:12px;background:var(--a);color:#fff;font-size:10px;letter-spacing:.2em;text-transform:uppercase;padding:5px 11px;border-radius:30px;font-weight:700}")
        sb.AppendLine(".pi{padding:18px 20px 22px}.pi h5{font-size:19px;font-weight:700;line-height:1.25}.pi em{display:block;font-style:normal;font-size:11px;letter-spacing:.22em;text-transform:uppercase;opacity:.5;margin-top:4px}.pi b{display:block;margin-top:12px;color:var(--a);font-size:20px}")
        sb.AppendLine(".btn{display:inline-block;background:var(--a);color:#fff;padding:18px 42px;text-decoration:none;letter-spacing:.2em;text-transform:uppercase;font-size:13px;font-weight:700;border-radius:60px;transition:transform .25s,box-shadow .4s;will-change:transform}.btn:hover{box-shadow:0 20px 50px -14px var(--a)}")
        sb.AppendLine("footer{text-align:center;padding:50px 20px calc(50px + env(safe-area-inset-bottom));color:var(--mut);font-size:12px;letter-spacing:.3em;text-transform:uppercase}")
        sb.AppendLine(".rv{opacity:0;transform:translate3d(0,46px,0);transition:opacity 1s cubic-bezier(.2,.7,.2,1),transform 1s cubic-bezier(.2,.7,.2,1)}.rv.in{opacity:1;transform:none}")
        sb.AppendLine("@media(max-width:760px){header nav a{display:none}header nav a:last-child{display:inline}.t{bottom:13vh}.t h2{letter-spacing:-.02em}#dots{right:8px}section{padding:90px 7vw}#glow{display:none}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){#grain,#glow,.hint::after,.mq div{animation:none}.rv{opacity:1;transform:none;transition:none}}")
        sb.AppendLine("</style></head><body class='pend'>")
        sb.AppendLine("<div id='pre'><div class='pn'>[[NAME]]</div><div class='pb'><i></i></div><div class='pp'>0%</div></div><div id='bar'></div><div id='glow'></div><div id='grain'></div>")
        sb.AppendLine("<header><b>[[NAME]]</b><nav><span id='cnt'></span>[[NAV]]</nav></header>")
        sb.AppendLine("<div id='film' style='height:calc([[N]] * 240vh)'><div id='stage'>[[FILM]]<div id='dots'></div><div class='hint' id='hint'>Scroll</div></div></div>")
        sb.AppendLine("<div class='mq'><div>[[MARQ]][[MARQ]]</div></div>")
        sb.AppendLine("[[INFO]]<footer>&copy; [[NAME]]</footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$=function(s,e){return (e||d).querySelector(s)},$$=function(s,e){return [].slice.call((e||d).querySelectorAll(s))};")
        sb.AppendLine("function clamp(v){return v<0?0:v>1?1:v}function ease(v){return 1-Math.pow(1-v,3)}function pad(n){return n<10?'0'+n:''+n}")
        sb.AppendLine("var film=$('#film'),stage=$('#stage'),bar=$('#bar'),cnt=$('#cnt'),dotsEl=$('#dots'),pre=$('#pre'),glow=$('#glow'),hint=$('#hint');")
        sb.AppendLine("var calm=matchMedia('(prefers-reduced-motion: reduce)').matches,fine=matchMedia('(pointer:fine)').matches;")
        sb.AppendLine("var dpr=Math.min(window.devicePixelRatio||1,2);")
        sb.AppendLine("d.documentElement.classList.add('lock');")
        sb.AppendLine("try{history.scrollRestoration='manual'}catch(e){}")
        sb.AppendLine("var S=$$('.scene').map(function(el,i){")
        sb.AppendLine(" var m=$('.m',el),o={el:el,i:i,m:m,t:$('.t',el),h:$('h2',el),ix:$('.ix',el),p:$('.t p',el),cv:null,vid:null,ctx:null,n:0,im:[],loaded:0,started:false,key:'',words:[],onp:null};")
        sb.AppendLine(" if(m.tagName==='CANVAS'){o.cv=m;o.ctx=m.getContext('2d');o.n=parseInt(m.getAttribute('data-count'),10)||0}else if(m.tagName==='VIDEO'){o.vid=m}")
        sb.AppendLine(" if(o.h){var ws=o.h.textContent.split(/\s+/).filter(Boolean);o.h.innerHTML=ws.map(function(w){return '<span class=""w""><i>'+w.replace(/&/g,'&amp;').replace(/</g,'&lt;')+'</i></span>'}).join(' ');o.words=$$('.w i',o.h)}")
        sb.AppendLine(" return o});")
        sb.AppendLine("var N=S.length,cur=0,goal=0,mx=0,my=0,sx=0,sy=0,intro=calm?1:0,busy=false,ready=false,lastIdx=-1;")
        sb.AppendLine("function need(){if(!busy){busy=true;requestAnimationFrame(tick)}}")
        sb.AppendLine("function startLoad(o,cb){")
        sb.AppendLine(" if(o.started)return;o.started=true;")
        sb.AppendLine(" if(!o.cv||!o.n){if(cb)cb();return}")
        sb.AppendLine(" var i=0,active=0,done=0,dir=o.cv.getAttribute('data-dir'),ext=o.cv.getAttribute('data-ext');")
        sb.AppendLine(" function next(){while(active<6&&i<o.n){(function(k){active++;var g=new Image();g.decoding='async';")
        sb.AppendLine("  g.onload=g.onerror=function(){active--;done++;o.loaded=done;if(o.onp)o.onp(done/o.n);if(done>=o.n){if(cb)cb()}else next();need()};")
        sb.AppendLine("  g.src=dir+'f'+('0000'+(k+1)).slice(-5)+ext;o.im[k]=g})(i++)}}")
        sb.AppendLine(" next()}")
        sb.AppendLine("function chain(k){if(k>=N)return;startLoad(S[k],function(){chain(k+1)})}")
        sb.AppendLine("function pick(o,k){for(var j=k;j>=0;j--){var g=o.im[j];if(g&&g.complete&&g.naturalWidth)return g}return null}")
        sb.AppendLine("function fit(o,g,al){var w=o.cv.width,h=o.cv.height,k=Math.max(w/g.naturalWidth,h/g.naturalHeight);o.ctx.globalAlpha=al;o.ctx.drawImage(g,(w-g.naturalWidth*k)/2,(h-g.naturalHeight*k)/2,g.naturalWidth*k,g.naturalHeight*k)}")
        sb.AppendLine("function draw(o,p){if(!o.cv||!o.n)return;var f=p*(o.n-1),a=Math.floor(f),fr=f-a,key=a+':'+Math.round(fr*8)+':'+o.cv.width;if(key===o.key)return;")
        sb.AppendLine(" var g=pick(o,a);if(!g)return;o.key=key;o.ctx.globalAlpha=1;fit(o,g,1);var b=Math.min(o.n-1,a+1);")
        sb.AppendLine(" if(b>a&&fr>.04){var g2=o.im[b];if(g2&&g2.complete&&g2.naturalWidth)fit(o,g2,fr)}o.ctx.globalAlpha=1}")
        sb.AppendLine("function size(){var w=Math.min(Math.round(stage.clientWidth*dpr),2560),h=Math.round(stage.clientHeight*w/Math.max(1,stage.clientWidth));")
        sb.AppendLine(" S.forEach(function(o){if(o.cv){o.cv.width=w;o.cv.height=h;o.key=''}});need()}")
        sb.AppendLine("function maxS(){return Math.max(1,film.offsetHeight-innerHeight)}")
        sb.AppendLine("function tick(){busy=false;")
        sb.AppendLine(" goal=clamp(-film.getBoundingClientRect().top/maxS())*N;")
        sb.AppendLine(" cur+=(goal-cur)*(calm?1:.085);if(Math.abs(goal-cur)<.0004)cur=goal;")
        sb.AppendLine(" sx+=(mx-sx)*.06;sy+=(my-sy)*.06;")
        sb.AppendLine(" if(ready&&intro<1)intro=Math.min(1,intro+.014);")
        sb.AppendLine(" S.forEach(function(o,i){")
        sb.AppendLine("  var t=cur-i,op=(i?clamp((t+.15)/.3):1)*(i<N-1?clamp((1.15-t)/.3):1),p=clamp(t);")
        sb.AppendLine("  o.el.style.opacity=op;o.el.style.visibility=op>.001?'visible':'hidden';")
        sb.AppendLine("  if(op<=.001)return;")
        sb.AppendLine("  if(o.cv){if(Math.abs(t)<1.6)startLoad(o);draw(o,p)}")
        sb.AppendLine("  else if(o.vid&&o.vid.duration&&!o.vid.seeking){var tt=p*(o.vid.duration-.05);if(Math.abs(o.vid.currentTime-tt)>.03)o.vid.currentTime=tt}")
        sb.AppendLine("  if(!calm)o.m.style.transform='translate3d('+(-sx*14).toFixed(2)+'px,'+(-sy*9).toFixed(2)+'px,0) scale('+(1.06+p*.09).toFixed(4)+')';")
        sb.AppendLine("  var q=i?clamp((t-.04)/.24):intro,out=i<N-1?clamp((t-.74)/.2):0,W=o.words.length||1,st=.4/W;")
        sb.AppendLine("  o.words.forEach(function(w,wi){var k=clamp((q-wi*st)/.6);w.style.transform='translate3d(0,'+((1-ease(k))*112).toFixed(2)+'%,0)'});")
        sb.AppendLine("  var sub=clamp((q-.45)/.45)*(1-out);")
        sb.AppendLine("  if(o.ix){o.ix.style.opacity=sub;o.ix.style.transform='translate3d(0,'+((1-sub)*18).toFixed(1)+'px,0)'}")
        sb.AppendLine("  if(o.p){o.p.style.opacity=sub;o.p.style.transform='translate3d(0,'+((1-sub)*22).toFixed(1)+'px,0)'}")
        sb.AppendLine("  if(!calm){var first=o.t.classList.contains('first');")
        sb.AppendLine("   o.t.style.opacity=1-out;o.t.style.filter=out>.02?'blur('+(out*10).toFixed(1)+'px)':'none';")
        sb.AppendLine("   o.t.style.transform=(first?'translateY(-50%) ':'')+'rotateY('+(sx*3.2).toFixed(2)+'deg) rotateX('+(-sy*2.2).toFixed(2)+'deg) translate3d(0,'+(-out*48).toFixed(1)+'px,0)'}")
        sb.AppendLine(" });")
        sb.AppendLine(" var idx=Math.min(N-1,Math.floor(cur+.2));")
        sb.AppendLine(" if(idx!==lastIdx){lastIdx=idx;cnt.textContent=pad(idx+1)+' / '+pad(N);$$('button',dotsEl).forEach(function(b,j){b.className=j===idx?'on':''})}")
        sb.AppendLine(" bar.style.transform='scaleX('+(N?cur/N:0).toFixed(4)+')';")
        sb.AppendLine(" hint.style.opacity=goal<.08?1:0;")
        sb.AppendLine(" if(Math.abs(goal-cur)>0||Math.abs(mx-sx)>.002||Math.abs(my-sy)>.002||(ready&&intro<1))need()}")
        sb.AppendLine("S.forEach(function(o,i){var b=d.createElement('button');b.type='button';b.setAttribute('aria-label','Scene '+(i+1));b.onclick=function(){")
        sb.AppendLine(" window.scrollTo({top:film.offsetTop+((i?i+.42:0)/N)*maxS(),behavior:calm?'auto':'smooth'})};dotsEl.appendChild(b)});")
        sb.AppendLine("addEventListener('scroll',need,{passive:true});addEventListener('resize',size);")
        sb.AppendLine("if(fine&&!calm){addEventListener('mousemove',function(e){mx=e.clientX/innerWidth*2-1;my=e.clientY/innerHeight*2-1;")
        sb.AppendLine(" glow.style.transform='translate3d('+e.clientX+'px,'+e.clientY+'px,0)';need()});")
        sb.AppendLine(" $$('.grid>div,.pc').forEach(function(c){c.addEventListener('mousemove',function(e){var r=c.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;c.style.transform='perspective(800px) rotateY('+(x*10).toFixed(2)+'deg) rotateX('+(-y*10).toFixed(2)+'deg) translateZ(8px)'});")
        sb.AppendLine("  c.addEventListener('mouseleave',function(){c.style.transform=''})});")
        sb.AppendLine(" $$('.btn').forEach(function(b){b.addEventListener('mousemove',function(e){var r=b.getBoundingClientRect();b.style.transform='translate('+((e.clientX-r.left-r.width/2)*.22).toFixed(1)+'px,'+((e.clientY-r.top-r.height/2)*.3).toFixed(1)+'px)'});b.addEventListener('mouseleave',function(){b.style.transform=''})})}")
        sb.AppendLine("if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{threshold:.12});$$('section,.grid>div,.line,.pc').forEach(function(e){e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("var pb=$('.pb i',pre),pp=$('.pp',pre);")
        sb.AppendLine("function reveal(){if(ready)return;ready=true;pb.style.transform='scaleX(1)';pp.textContent='100%';pre.classList.add('done');d.documentElement.classList.remove('lock');size();need();setTimeout(function(){pre.style.display='none'},1000)}")
        sb.AppendLine("S[0].onp=function(v){pb.style.transform='scaleX('+v.toFixed(3)+')';pp.textContent=Math.round(v*100)+'%'};")
        sb.AppendLine("size();setTimeout(reveal,12000);")
        sb.AppendLine("startLoad(S[0],function(){setTimeout(function(){reveal();chain(1)},350)});")
        sb.AppendLine("need();")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    ' ===== EDITORIAL TEMPLATE (clean magazine-style page: serif headline with an italic accent word, floating card, word strip, sections) =====
    ' Text between *stars* in the tagline and headings becomes italic in the accent colour. Colours follow the theme or the mixed colours.

    Private Function EdIsPicture(p As String) As Boolean
        If p Is Nothing Then Return False
        Try
            Dim e As String = Path.GetExtension(p.Trim().Split("?"c)(0)).ToLower()
            Return e = ".jpg" OrElse e = ".jpeg" OrElse e = ".png" OrElse e = ".webp" OrElse e = ".gif" OrElse e = ".avif" OrElse e = ".svg"
        Catch
            Return False
        End Try
    End Function

    ' Like ImageSrc, but only for picture files (a video or a frames folder gives "")
    Private Function EdPic(img As String, folder As String) As String
        If img Is Nothing OrElse img.Trim() = "" OrElse Not EdIsPicture(img) Then Return ""
        Return ImageSrc(img, folder)
    End Function

    ' *word* becomes an italic accent word. With auto = True and no stars, the last two words are italic.
    Private Function EdEm(text As String, auto As Boolean) As String
        text = text.Trim()
        If text = "" Then Return ""
        If text.Contains("*") Then
            Dim sb As New StringBuilder()
            Dim isOpen As Boolean = False
            For Each part As String In text.Split("*"c)
                If isOpen Then
                    sb.Append("<em>" & H(part) & "</em>")
                Else
                    sb.Append(H(part))
                End If
                isOpen = Not isOpen
            Next
            Return sb.ToString()
        End If
        If Not auto Then Return H(text)
        Dim words() As String = text.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If words.Length < 3 Then Return H(text)
        Dim k As Integer = words.Length - 2
        Return H(String.Join(" ", words, 0, k)) & " <em>" & H(String.Join(" ", words, k, 2)) & "</em>"
    End Function

    Private Function EdHref(row As DataRow) As String
        Dim wa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        If wa <> "" Then Return "https://wa.me/" & wa
        If Db.Col(row, "email") <> "" Then Return "mailto:" & Db.Col(row, "email")
        Return "#contact"
    End Function

    Private Function EdLabel(row As DataRow) As String
        If DigitsOnly(Db.Col(row, "whatsapp")) <> "" Then Return "Chat on WhatsApp"
        If Db.Col(row, "email") <> "" Then Return "Send an email"
        Return "Contact us"
    End Function

    Private Function EdFonts() As String
        Return "<link rel='preconnect' href='https://fonts.googleapis.com'><link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>" &
               "<link rel='stylesheet' href='https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&family=Instrument+Serif:ital@0;1&display=swap'>"
    End Function

    ' Page shell of the Editorial template. Tokens [[...]] are replaced in EditorialPage.
    Private Function EditorialPageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='[[BG]]'><title>[[TITLE]]</title><meta name='description' content='[[DESC]]'>[[FONTS]]<style>")
        sb.AppendLine(":root{--a:[[A]];--a2:[[A2]];--bg:[[BG]];--bga:[[BGA]];--ink:[[INK]];--mut:[[MUT]];--ln:[[LN]];--cd:[[CARDBG]];--on:[[ON]];--serif:'Instrument Serif','Iowan Old Style','Palatino Linotype',Georgia,serif;--sans:'Inter','Segoe UI',system-ui,-apple-system,sans-serif}")
        sb.AppendLine("*{box-sizing:border-box;margin:0;padding:0}html{scroll-behavior:smooth;-webkit-text-size-adjust:100%}")
        sb.AppendLine("body{background:var(--bg);color:var(--ink);font-family:var(--sans);line-height:1.6;-webkit-font-smoothing:antialiased;overflow-x:hidden}")
        sb.AppendLine("a{color:inherit;text-decoration:none}img{max-width:100%}")
        sb.AppendLine(".wrap{max-width:1240px;margin:auto;padding:0 clamp(18px,4vw,48px)}")
        sb.AppendLine("header{position:sticky;top:12px;z-index:50;margin:12px auto 0;max-width:1240px;width:calc(100% - 28px);display:flex;align-items:center;justify-content:space-between;gap:16px;padding:9px 10px 9px 22px;border:1px solid var(--ln);border-radius:60px;background:var(--bga);-webkit-backdrop-filter:blur(14px);backdrop-filter:blur(14px);transition:box-shadow .4s}")
        sb.AppendLine("header.sc{box-shadow:0 18px 50px -24px rgba(0,0,0,.45)}")
        sb.AppendLine(".lg{display:flex;align-items:center;gap:10px;font-weight:700;letter-spacing:-.01em}.lg i{width:22px;height:22px;border-radius:7px;background:var(--a);display:block}")
        sb.AppendLine(".nl{display:flex;align-items:center;gap:26px;font-size:14px}.nl a{color:var(--mut);transition:color .25s}.nl a:hover{color:var(--ink)}")
        sb.AppendLine(".nl a.nb{background:var(--ink);color:var(--bg);padding:10px 20px;border-radius:40px;font-weight:600}.nl a.nb:hover{color:var(--bg);opacity:.85}")
        sb.AppendLine(".hero{display:grid;grid-template-columns:1.05fr .95fr;gap:clamp(28px,5vw,72px);align-items:center;padding:clamp(40px,7vw,90px) 0 64px}")
        sb.AppendLine(".pill{display:inline-flex;align-items:center;gap:9px;border:1px solid var(--ln);border-radius:40px;padding:6px 16px 6px 7px;font-size:13px;color:var(--mut)}.pill b{background:var(--a);color:var(--on);border-radius:20px;padding:2px 10px;font-size:11px;letter-spacing:.08em;text-transform:uppercase}")
        sb.AppendLine("h1{font-family:var(--serif);font-weight:400;font-size:clamp(46px,7.2vw,104px);line-height:.98;letter-spacing:-.035em;margin:24px 0 22px}")
        sb.AppendLine("h1 em,h2 em{font-style:italic;color:var(--a)}")
        sb.AppendLine(".lead{font-size:clamp(16px,1.5vw,19px);color:var(--mut);max-width:520px}")
        sb.AppendLine(".cta{display:flex;gap:12px;flex-wrap:wrap;margin:30px 0 26px}")
        sb.AppendLine(".b1,.b2{display:inline-flex;align-items:center;gap:8px;padding:15px 26px;border-radius:14px;font-size:15px;font-weight:600;transition:transform .25s,box-shadow .4s}")
        sb.AppendLine(".b1{background:var(--a);color:var(--on)}.b1:hover{transform:translateY(-2px);box-shadow:0 18px 40px -16px var(--a)}.b2{border:1px solid var(--ln)}.b2:hover{background:var(--cd)}")
        sb.AppendLine(".proof{display:flex;align-items:center;gap:12px;color:var(--mut);font-size:14px}.proof i{width:9px;height:9px;border-radius:50%;background:var(--a);display:block;box-shadow:0 0 0 5px var(--ln)}")
        sb.AppendLine(".hmw{position:relative}.hm{position:relative;border-radius:28px;aspect-ratio:4/4.7;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);box-shadow:0 50px 100px -50px rgba(0,0,0,.55);transition:transform .35s ease-out;will-change:transform}")
        sb.AppendLine(".hm.ph{background:radial-gradient(circle at 18% 14%,var(--a),transparent 58%),radial-gradient(circle at 88% 90%,var(--a2),transparent 55%),var(--cd)}")
        sb.AppendLine(".fc{position:absolute;left:5%;right:5%;bottom:5%;background:var(--bga);-webkit-backdrop-filter:blur(16px);backdrop-filter:blur(16px);border:1px solid var(--ln);border-radius:20px;padding:16px 20px;transition:transform .35s ease-out;will-change:transform}")
        sb.AppendLine(".fc h6{font-size:11px;letter-spacing:.16em;text-transform:uppercase;color:var(--mut);margin-bottom:6px;font-weight:600}")
        sb.AppendLine(".fr{display:flex;justify-content:space-between;align-items:center;gap:14px;padding:9px 0;border-bottom:1px solid var(--ln);font-size:14px}.fr:last-child{border:0}.fr b{font-weight:600}.fr b::before{content:'';display:inline-block;width:8px;height:8px;border-radius:50%;background:var(--a);margin-right:10px}.fr span{color:var(--mut);font-size:13px;text-align:right}")
        sb.AppendLine(".strip{border-top:1px solid var(--ln);border-bottom:1px solid var(--ln);padding:26px 0;overflow:hidden;white-space:nowrap}.strip div{display:inline-block;animation:mq 42s linear infinite}")
        sb.AppendLine(".strip span{font-family:var(--serif);font-size:clamp(24px,3vw,36px);color:var(--mut);margin:0 36px;opacity:.8}.strip span:nth-child(3n){font-family:var(--sans);font-weight:800;letter-spacing:.16em;font-size:clamp(14px,1.8vw,19px);text-transform:uppercase}.strip span:nth-child(4n){font-style:italic}")
        sb.AppendLine("@keyframes mq{to{transform:translateX(-50%)}}")
        sb.AppendLine("section{padding:clamp(70px,10vw,130px) 0}")
        sb.AppendLine(".eb{font-size:12px;letter-spacing:.22em;text-transform:uppercase;color:var(--a);font-weight:700;margin-bottom:16px}")
        sb.AppendLine("h2{font-family:var(--serif);font-weight:400;font-size:clamp(36px,5.2vw,74px);line-height:1;letter-spacing:-.03em;margin-bottom:28px}")
        sb.AppendLine(".two{display:grid;grid-template-columns:1fr 1fr;gap:clamp(28px,5vw,80px);align-items:start}")
        sb.AppendLine(".tx p{color:var(--mut);font-size:18px;margin-bottom:14px;max-width:640px}.tx h2{font-size:clamp(28px,3.4vw,46px);margin-top:30px}")
        sb.AppendLine(".ft{display:grid;gap:14px}.ft div{border:1px solid var(--ln);background:var(--cd);border-radius:20px;padding:22px 26px;transition:transform .35s,border-color .35s}.ft div:hover{transform:translateY(-3px);border-color:var(--a)}")
        sb.AppendLine(".ft h4{font-family:var(--serif);font-weight:400;font-size:28px;line-height:1.1}.ft p{font-size:15px;color:var(--mut);margin-top:6px}")
        sb.AppendLine(".cols{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:18px}")
        sb.AppendLine(".cc{position:relative;border-radius:24px;overflow:hidden;min-height:320px;display:flex;align-items:flex-end;padding:26px;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);transition:transform .5s cubic-bezier(.2,.7,.2,1)}.cc:hover{transform:translateY(-6px)}")
        sb.AppendLine(".cc::before{content:'';position:absolute;inset:0;background:linear-gradient(180deg,rgba(0,0,0,0) 38%,rgba(0,0,0,.66))}")
        sb.AppendLine(".cc.ph{background:radial-gradient(circle at 22% 14%,var(--a),transparent 62%),radial-gradient(circle at 92% 96%,var(--a2),transparent 58%),var(--cd)}")
        sb.AppendLine(".cc div{position:relative;color:#fff}.cc h4{font-family:var(--serif);font-weight:400;font-size:32px;line-height:1.05}.cc p{font-size:14px;opacity:.88;margin-top:4px}")
        sb.AppendLine(".pg{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:20px}")
        sb.AppendLine(".pc{position:relative;border:1px solid var(--ln);border-radius:22px;overflow:hidden;background:var(--cd);transition:transform .45s cubic-bezier(.2,.7,.2,1),border-color .35s,box-shadow .4s}.pc:hover{transform:translateY(-6px);border-color:var(--a);box-shadow:0 30px 60px -34px var(--a)}")
        sb.AppendLine(".pw{overflow:hidden}.pc .im{aspect-ratio:1/1.05;background:var(--cd) center/cover no-repeat;transition:transform .9s cubic-bezier(.2,.7,.2,1)}.pc:hover .im{transform:scale(1.07)}")
        sb.AppendLine(".pc .im.ph{display:flex;align-items:center;justify-content:center;background:radial-gradient(circle at 25% 18%,var(--a),transparent 62%),radial-gradient(circle at 92% 95%,var(--a2),transparent 58%),var(--cd)}.pc .im.ph span{font-family:var(--serif);font-size:88px;color:var(--on);opacity:.9}")
        sb.AppendLine(".pc .bd{position:absolute;top:14px;left:14px;background:var(--a);color:var(--on);font-size:10px;letter-spacing:.16em;text-transform:uppercase;padding:5px 12px;border-radius:30px;font-weight:700}")
        sb.AppendLine(".pi{padding:18px 22px 22px}.pi h5{font-size:18px;font-weight:600;line-height:1.25}.pi em{display:block;font-style:normal;font-size:11px;letter-spacing:.2em;text-transform:uppercase;color:var(--mut);margin-top:4px}.ob{display:inline-block;margin-top:12px;font-size:13px;font-weight:700;color:var(--a);border-bottom:1px solid var(--a)}.pi b{display:block;margin-top:12px;font-family:var(--serif);font-weight:400;font-size:26px;color:var(--a)}")
        sb.AppendLine(".gal{columns:3 230px;column-gap:16px}.gal div{break-inside:avoid;margin-bottom:16px;border-radius:20px;overflow:hidden;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);min-height:210px;display:flex;align-items:flex-end;padding:18px;font-size:14px;color:#fff;text-shadow:0 2px 14px rgba(0,0,0,.6)}")
        sb.AppendLine(".gal div.ph{background:radial-gradient(circle at 22% 14%,var(--a),transparent 62%),radial-gradient(circle at 92% 96%,var(--a2),transparent 58%),var(--cd)}.gal div:nth-child(3n+1){min-height:330px}.gal div:nth-child(3n+2){min-height:240px}")
        sb.AppendLine(".band{background:var(--ink);color:var(--bg);border-radius:34px;padding:clamp(44px,8vw,100px) clamp(22px,5vw,70px);text-align:center}.band h2{color:var(--bg);margin-bottom:20px}.band h2 em{color:inherit;opacity:.62}.band p{color:var(--bg);opacity:.72;max-width:560px;margin:0 auto 30px;font-size:18px}.band .b1{background:var(--bg);color:var(--ink)}")
        sb.AppendLine(".ct{display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));gap:20px}.ct div{border-top:1px solid var(--ln);padding-top:16px}.ct small{display:block;color:var(--mut);font-size:12px;letter-spacing:.16em;text-transform:uppercase;margin-bottom:4px}.ct a.b1{margin-top:6px}")
        sb.AppendLine("footer{border-top:1px solid var(--ln);padding:30px 0 calc(46px + env(safe-area-inset-bottom));color:var(--mut);font-size:14px}footer .wrap{display:flex;justify-content:space-between;flex-wrap:wrap;gap:10px}")
        sb.AppendLine(".rv{opacity:0;transform:translate3d(0,34px,0);transition:opacity 1s cubic-bezier(.2,.7,.2,1),transform 1s cubic-bezier(.2,.7,.2,1)}.rv.in{opacity:1;transform:none}")
        sb.AppendLine("@media(max-width:900px){.hero,.two{grid-template-columns:1fr}.nl a:not(.nb){display:none}.hm{aspect-ratio:4/4.2}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){.strip div{animation:none}.rv{opacity:1;transform:none;transition:none}html{scroll-behavior:auto}}")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<header><a class='lg' href='#top'><i></i>[[NAME]]</a><nav class='nl'>[[NAV]]</nav></header>")
        sb.AppendLine("<main id='top'>")
        sb.AppendLine("<div class='wrap'><div class='hero'><div>[[PILL]]<h1>[[H1]]</h1><p class='lead'>[[LEAD]]</p><div class='cta'><a class='b1' href='[[CTAHREF]]'>[[CTATEXT]]</a><a class='b2' href='[[SECHREF]]'>[[SECTEXT]]</a></div>[[PROOF]]</div><div class='hmw'><div class='hm[[HMCLS]]'[[HMSTYLE]]></div>[[CARD]]</div></div></div>")
        sb.AppendLine("[[STRIP]]")
        sb.AppendLine("[[SECTIONS]]")
        sb.AppendLine("</main>")
        sb.AppendLine("<footer><div class='wrap'><span>&copy; [[YEAR]] [[NAME]]</span><span>[[FOOT]]</span></div></footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$$=function(s){return [].slice.call(d.querySelectorAll(s))};")
        sb.AppendLine("var hd=d.querySelector('header');")
        sb.AppendLine("function sc(){hd.classList.toggle('sc',scrollY>10)}")
        sb.AppendLine("addEventListener('scroll',sc,{passive:true});sc();")
        sb.AppendLine("if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{threshold:.1});$$('section .wrap>*,.pc,.cc,.ft div,.gal div').forEach(function(e){e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("var hm=d.querySelector('.hm'),fc=d.querySelector('.fc'),box=d.querySelector('.hmw');")
        sb.AppendLine("if(hm&&box&&matchMedia('(pointer:fine)').matches&&!matchMedia('(prefers-reduced-motion: reduce)').matches){box.addEventListener('mousemove',function(e){var r=box.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;hm.style.transform='perspective(1000px) rotateY('+(x*6).toFixed(2)+'deg) rotateX('+(-y*6).toFixed(2)+'deg)';if(fc)fc.style.transform='translate3d('+(x*-16).toFixed(1)+'px,'+(y*-10).toFixed(1)+'px,30px)'});box.addEventListener('mouseleave',function(){hm.style.transform='';if(fc)fc.style.transform=''})}")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    Private Sub EditorialPage(row As DataRow, siteName As String, folder As String, items As DataTable, prods As DataTable, pages As DataTable)
        ' colours come from the chosen theme or from the mixed colours
        Dim eA As String = "", eHdr As String = "", eBg As String = "", eInk As String = "", eCard As String = ""
        ThemePalette(Db.Col(row, "theme"), eA, eHdr, eBg, eInk, eCard)
        Dim eA2 As String = MixColor(eA, eInk, 0.4)
        Dim eOn As String = "#ffffff"
        If RelLum(eA) > 0.38 Then eOn = "#111111"
        Dim eMut As String = "rgba(" & HexPart(eInk, 0) & "," & HexPart(eInk, 1) & "," & HexPart(eInk, 2) & ",.64)"
        Dim eLn As String = "rgba(" & HexPart(eInk, 0) & "," & HexPart(eInk, 1) & "," & HexPart(eInk, 2) & ",.13)"
        Dim eBga As String = "rgba(" & HexPart(eBg, 0) & "," & HexPart(eBg, 1) & "," & HexPart(eBg, 2) & ",.78)"
        Dim ordWa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        Dim ordMail As String = Db.Col(row, "email")

        Dim cur As String = Db.Col(row, "currency")
        Dim est As String = Db.Col(row, "est_year")
        Dim tagline As String = Db.Col(row, "tagline")
        If tagline = "" Then tagline = siteName
        Dim lead As String = Db.Col(row, "description")
        If lead = "" Then lead = Db.Col(row, "intro_text")
        Dim brandLine As String = Db.Col(row, "brand_line")

        ' hero picture: hero image, else the first scene picture, else the story image
        Dim heroSrc As String = EdPic(Db.Col(row, "hero_image"), folder)
        If heroSrc = "" Then
            For Each r As DataRow In KindRows(items, "scene")
                heroSrc = EdPic(Db.Col(r, "image"), folder)
                If heroSrc <> "" Then Exit For
            Next
        End If
        If heroSrc = "" Then heroSrc = EdPic(Db.Col(row, "story_image"), folder)

        Dim pill As String = ""
        If brandLine <> "" Then
            pill = "<span class='pill'>" & If(est <> "", "<b>" & H(est) & "</b>", "") & H(brandLine) & "</span>"
        ElseIf est <> "" Then
            pill = "<span class='pill'><b>Est.</b>" & H(est) & "</span>"
        End If

        Dim feats() As DataRow = KindRows(items, "feature")
        Dim colls() As DataRow = KindRows(items, "collection")
        Dim looks() As DataRow = KindRows(items, "lookbook")

        ' floating card: first three products (with prices), otherwise the first three features
        Dim card As String = ""
        Dim cb As New StringBuilder()
        If prods.Rows.Count > 0 Then
            For k As Integer = 0 To Math.Min(2, prods.Rows.Count - 1)
                Dim pr As Decimal = 0
                Decimal.TryParse(Db.Col(prods.Rows(k), "price"), pr)
                cb.Append("<div class='fr'><b>" & H(Db.Col(prods.Rows(k), "name")) & "</b><span>" & If(pr > 0, H(cur) & " " & Fmt(pr), H(Db.Col(prods.Rows(k), "category"))) & "</span></div>")
            Next
        ElseIf feats.Length > 0 Then
            For k As Integer = 0 To Math.Min(2, feats.Length - 1)
                cb.Append("<div class='fr'><b>" & H(Db.Col(feats(k), "title")) & "</b><span>" & H(Db.Col(feats(k), "details")) & "</span></div>")
            Next
        End If
        If cb.Length > 0 Then card = "<div class='fc'><h6>" & H(siteName) & "</h6>" & cb.ToString() & "</div>"

        ' scrolling word strip: highlights, else collections, else scene titles
        Dim words As New List(Of String)
        For Each r As DataRow In KindRows(items, "highlight")
            words.Add(Db.Col(r, "title"))
        Next
        If words.Count = 0 Then
            For Each r As DataRow In colls
                words.Add(Db.Col(r, "title"))
            Next
        End If
        If words.Count = 0 Then
            For Each r As DataRow In KindRows(items, "scene")
                words.Add(Db.Col(r, "title"))
            Next
        End If
        Dim strip As String = ""
        If words.Count >= 2 Then
            Dim half As New StringBuilder()
            Dim reps As Integer = Math.Max(1, CInt(Math.Ceiling(8.0 / words.Count)))
            For rp As Integer = 1 To reps
                For Each wd As String In words
                    half.Append("<span>" & H(wd.Replace("*", "")) & "</span>")
                Next
            Next
            strip = "<div class='strip'><div>" & half.ToString() & half.ToString() & "</div></div>"
        End If

        Dim hasOffer As Boolean = (prods.Rows.Count > 0)
        Dim hasGallery As Boolean = (looks.Length > 0)
        Dim cta As String = EdHref(row)
        Dim secs As New StringBuilder()

        ' about + features
        Dim aboutHead As String = Db.Col(row, "story_heading")
        If aboutHead = "" Then aboutHead = "About"
        Dim aboutText As String = Db.Col(row, "content")
        If aboutText = "" Then aboutText = Db.Col(row, "description")
        secs.Append("<section id='about'><div class='wrap'>" & If(feats.Length > 0, "<div class='two'>", "<div>") & "<div class='tx'><div class='eb'>" & H(If(est <> "", "Since " & est, "Our story")) & "</div><h2>" & EdEm(aboutHead, False) & "</h2>" & BodyHtml(aboutText))
        secs.Append("</div>")
        If feats.Length > 0 Then
            secs.Append("<div class='ft'>")
            For Each f As DataRow In feats
                secs.Append("<div><h4>" & H(Db.Col(f, "title")) & "</h4><p>" & H(Db.Col(f, "details")) & "</p></div>")
            Next
            secs.Append("</div>")
        End If
        secs.Append("</div></div></section>")

        ' collections
        If colls.Length > 0 Then
            secs.Append("<section id='collections'><div class='wrap'><div class='eb'>Explore</div><h2>Collections</h2><div class='cols'>")
            For Each c As DataRow In colls
                Dim csrc As String = EdPic(Db.Col(c, "image"), folder)
                secs.Append("<div class='cc" & If(csrc = "", " ph", "") & "'" & BgStyle(csrc) & "><div><h4>" & H(Db.Col(c, "title")) & "</h4><p>" & H(Db.Col(c, "details")) & "</p></div></div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' products
        If hasOffer Then
            secs.Append("<section id='offer'><div class='wrap'><div class='eb'>Shop</div><h2>What we offer</h2><div class='pg'>")
            For Each p As DataRow In prods.Rows
                Dim price As Decimal = 0
                Decimal.TryParse(Db.Col(p, "price"), price)
                Dim pname As String = Db.Col(p, "name")
                Dim psrc As String = EdPic(Db.Col(p, "image"), folder)
                Dim pim As String
                If psrc <> "" Then
                    pim = "<div class='im'" & BgStyle(psrc) & "></div>"
                Else
                    pim = "<div class='im ph'><span>" & H(If(pname.Length > 0, pname.Substring(0, 1).ToUpper(), "?")) & "</span></div>"
                End If
                Dim pbadge As String = ""
                If Db.Col(p, "badge") <> "" Then pbadge = "<span class='bd'>" & H(Db.Col(p, "badge")) & "</span>"
                Dim ol As String = OrderLink(ordWa, ordMail, pname)
                secs.Append("<div class='pc'><div class='pw'>" & pim & "</div>" & pbadge & "<div class='pi'><h5>" & H(pname) & "</h5><em>" & H(Db.Col(p, "category")) & "</em>" &
                            If(price > 0, "<b>" & H(cur) & " " & Fmt(price) & "</b>", "") &
                            If(price > 0 AndAlso ol <> "", "<a class='ob' target='_blank' rel='noopener' href='" & H(ol) & "'>Order now</a>", "") & "</div></div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' gallery
        If hasGallery Then
            secs.Append("<section id='gallery'><div class='wrap'><div class='eb'>Gallery</div><h2>Selected work</h2><div class='gal'>")
            For Each l As DataRow In looks
                Dim lsrc As String = EdPic(Db.Col(l, "image"), folder)
                secs.Append("<div" & If(lsrc = "", " class='ph'", "") & BgStyle(lsrc) & ">" & H(Db.Col(l, "title")) & "</div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' call to action band
        Dim bandHead As String = Db.Col(row, "intro_heading")
        If bandHead = "" Then bandHead = "Get in *touch*"
        secs.Append("<section><div class='wrap'><div class='band'><h2>" & EdEm(bandHead, False) & "</h2>")
        If Db.Col(row, "intro_text") <> "" Then secs.Append("<p>" & H(Db.Col(row, "intro_text")) & "</p>")
        secs.Append("<a class='b1' href='" & H(cta) & "'>" & H(EdLabel(row)) & "</a></div></div></section>")

        ' contact
        secs.Append("<section id='contact'><div class='wrap'><div class='eb'>Contact</div><h2>Find us</h2><div class='ct'>")
        Dim keys() As String = {"phone", "email", "location", "hours"}
        Dim caps() As String = {"Phone", "Email", "Location", "Hours"}
        For k As Integer = 0 To 3
            If Db.Col(row, keys(k)) <> "" Then secs.Append("<div><small>" & caps(k) & "</small>" & H(Db.Col(row, keys(k))) & "</div>")
        Next
        Dim wa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        If wa <> "" Then secs.Append("<div><small>WhatsApp</small><a class='b1' href='https://wa.me/" & wa & "'>Chat on WhatsApp</a></div>")
        For Each r As DataRow In KindRows(items, "social")
            If FixUrl(Db.Col(r, "link")) <> "" Then secs.Append("<div><small>Follow</small><a href='" & H(FixUrl(Db.Col(r, "link"))) & "' target='_blank' rel='noopener'>" & H(Db.Col(r, "title")) & "</a></div>")
        Next
        secs.Append("</div></div></section>")

        ' header links (extra pages from the Pages button are included)
        Dim nav As New StringBuilder("<a href='#about'>About</a>")
        If colls.Length > 0 Then nav.Append("<a href='#collections'>Collections</a>")
        If hasOffer Then nav.Append("<a href='#offer'>Offer</a>")
        If hasGallery Then nav.Append("<a href='#gallery'>Gallery</a>")
        nav.Append(ExtraNav(pages) & "<a href='#contact'>Contact</a><a class='nb' href='" & H(cta) & "'>" & H(EdLabel(row)) & "</a>")

        Dim proofParts As New List(Of String)
        If Db.Col(row, "location") <> "" Then proofParts.Add("Based in " & H(Db.Col(row, "location")))
        If Db.Col(row, "hours") <> "" Then proofParts.Add(H(Db.Col(row, "hours")))
        Dim proof As String = ""
        If proofParts.Count > 0 Then proof = "<div class='proof'><i></i><span>" & String.Join(" &middot; ", proofParts.ToArray()) & "</span></div>"

        Dim secHref As String = "#about"
        Dim secText As String = "Our story"
        If hasOffer Then
            secHref = "#offer" : secText = "See what we offer"
        ElseIf colls.Length > 0 Then
            secHref = "#collections" : secText = "Explore collections"
        End If

        Dim title As String = Db.Col(row, "page_title")
        If title = "" Then title = siteName
        Dim foot As String = Db.Col(row, "location")
        If foot = "" Then foot = Db.Col(row, "domain")

        Dim page As String = EditorialPageHtml()
        page = page.Replace("[[TITLE]]", H(title)).Replace("[[DESC]]", H(Db.Col(row, "description"))).Replace("[[FONTS]]", EdFonts()).
            Replace("[[A2]]", eA2).Replace("[[A]]", eA).Replace("[[BGA]]", eBga).Replace("[[BG]]", eBg).
            Replace("[[INK]]", eInk).Replace("[[MUT]]", eMut).Replace("[[LN]]", eLn).Replace("[[CARDBG]]", eCard).Replace("[[ON]]", eOn).
            Replace("[[NAME]]", H(siteName)).Replace("[[NAV]]", nav.ToString()).Replace("[[PILL]]", pill).Replace("[[H1]]", EdEm(tagline, True)).
            Replace("[[LEAD]]", H(lead)).Replace("[[CTAHREF]]", H(cta)).Replace("[[CTATEXT]]", H(EdLabel(row))).
            Replace("[[SECHREF]]", secHref).Replace("[[SECTEXT]]", secText).Replace("[[PROOF]]", proof).
            Replace("[[HMCLS]]", If(heroSrc = "", " ph", "")).Replace("[[HMSTYLE]]", BgStyle(heroSrc)).Replace("[[STRIP]]", strip).
            Replace("[[YEAR]]", DateTime.Now.Year.ToString()).Replace("[[FOOT]]", H(foot))
        ' these two hold other markup, so they go in last
        page = page.Replace("[[CARD]]", card).Replace("[[SECTIONS]]", secs.ToString())
        File.WriteAllText(Path.Combine(folder, "index.html"), page, New UTF8Encoding(False))
        WriteExtraPages(row, siteName, folder, pages, eA, False)
    End Sub

    ' ===== PREMIUM MOTION TEMPLATES: Orbit 3D, Kinetic, Glass (one generator, three page shells) =====
    ' Title / subtitle / picture triples for the ring, cube and sliding gallery. order: p = products, l = lookbook, c = collections, f = features
    Private Function ShowPool(items As DataTable, prods As DataTable, folder As String, order As String) As List(Of String())
        Dim pool As New List(Of String())
        For Each ch As Char In order
            If ch = "p"c Then
                For Each p As DataRow In prods.Rows
                    pool.Add(New String() {Db.Col(p, "name"), Db.Col(p, "category"), EdPic(Db.Col(p, "image"), folder)})
                Next
            ElseIf ch = "l"c Then
                For Each r As DataRow In KindRows(items, "lookbook")
                    pool.Add(New String() {Db.Col(r, "title"), Db.Col(r, "details"), EdPic(Db.Col(r, "image"), folder)})
                Next
            ElseIf ch = "c"c Then
                For Each r As DataRow In KindRows(items, "collection")
                    pool.Add(New String() {Db.Col(r, "title"), Db.Col(r, "details"), EdPic(Db.Col(r, "image"), folder)})
                Next
            ElseIf ch = "f"c Then
                For Each r As DataRow In KindRows(items, "feature")
                    pool.Add(New String() {Db.Col(r, "title"), Db.Col(r, "details"), ""})
                Next
            End If
        Next
        Return pool
    End Function

    Private Function ShowTemplate(kind As String) As String
        If kind = "Kinetic" Then Return KineticPageHtml()
        If kind = "Glass" Then Return GlassPageHtml()
        Return OrbitPageHtml()
    End Function

    Public Function IsShowTemplate(tpl As String) As Boolean
        Return tpl = "Orbit 3D" OrElse tpl = "Kinetic" OrElse tpl = "Glass"
    End Function

    ' Styles shared by the Orbit 3D, Kinetic and Glass templates (menu, buttons, cards, grids, contact, footer)
    Private Function ShowBaseCss() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("*{box-sizing:border-box;margin:0;padding:0}html{scroll-behavior:smooth;-webkit-text-size-adjust:100%}")
        sb.AppendLine("body{background:var(--bg);color:var(--ink);font-family:var(--sans);line-height:1.6;-webkit-font-smoothing:antialiased;overflow-x:hidden}")
        sb.AppendLine("a{color:inherit;text-decoration:none}img{max-width:100%}")
        sb.AppendLine(".wrap{max-width:1240px;margin:auto;padding:0 clamp(18px,4vw,48px)}")
        sb.AppendLine("header{position:sticky;top:12px;z-index:50;margin:12px auto 0;max-width:1240px;width:calc(100% - 28px);display:flex;align-items:center;justify-content:space-between;gap:16px;padding:9px 10px 9px 22px;border:1px solid var(--ln);border-radius:60px;background:var(--bga);-webkit-backdrop-filter:blur(14px);backdrop-filter:blur(14px);transition:box-shadow .4s}")
        sb.AppendLine("header.sc{box-shadow:0 18px 50px -24px rgba(0,0,0,.45)}")
        sb.AppendLine(".lg{display:flex;align-items:center;gap:10px;font-weight:700;letter-spacing:-.01em}.lg i{width:22px;height:22px;border-radius:7px;background:var(--a);display:block}")
        sb.AppendLine(".nl{display:flex;align-items:center;gap:26px;font-size:14px}.nl a{color:var(--mut);transition:color .25s}.nl a:hover{color:var(--ink)}")
        sb.AppendLine(".nl a.nb{background:var(--ink);color:var(--bg);padding:10px 20px;border-radius:40px;font-weight:600}.nl a.nb:hover{color:var(--bg);opacity:.85}")
        sb.AppendLine(".pill{display:inline-flex;align-items:center;gap:9px;border:1px solid var(--ln);border-radius:40px;padding:6px 16px 6px 7px;font-size:13px;color:var(--mut)}.pill b{background:var(--a);color:var(--on);border-radius:20px;padding:2px 10px;font-size:11px;letter-spacing:.08em;text-transform:uppercase}")
        sb.AppendLine(".cta{display:flex;gap:12px;flex-wrap:wrap;margin:30px 0 26px}")
        sb.AppendLine(".b1,.b2{display:inline-flex;align-items:center;gap:8px;padding:15px 26px;border-radius:14px;font-size:15px;font-weight:600;transition:transform .25s,box-shadow .4s}")
        sb.AppendLine(".b1{background:var(--a);color:var(--on)}.b1:hover{transform:translateY(-2px);box-shadow:0 18px 40px -16px var(--a)}.b2{border:1px solid var(--ln)}.b2:hover{background:var(--cd)}")
        sb.AppendLine(".proof{display:flex;align-items:center;gap:12px;color:var(--mut);font-size:14px}.proof i{width:9px;height:9px;border-radius:50%;background:var(--a);display:block;box-shadow:0 0 0 5px var(--ln)}")
        sb.AppendLine(".strip{border-top:1px solid var(--ln);border-bottom:1px solid var(--ln);padding:26px 0;overflow:hidden;white-space:nowrap}.strip div{display:inline-block;animation:mq 42s linear infinite}")
        sb.AppendLine(".strip span{font-family:var(--serif);font-size:clamp(24px,3vw,36px);color:var(--mut);margin:0 36px;opacity:.8}.strip span:nth-child(3n){font-family:var(--sans);font-weight:800;letter-spacing:.16em;font-size:clamp(14px,1.8vw,19px);text-transform:uppercase}.strip span:nth-child(4n){font-style:italic}")
        sb.AppendLine("@keyframes mq{to{transform:translateX(-50%)}}")
        sb.AppendLine("section{padding:clamp(70px,10vw,130px) 0}")
        sb.AppendLine(".eb{font-size:12px;letter-spacing:.22em;text-transform:uppercase;color:var(--a);font-weight:700;margin-bottom:16px}")
        sb.AppendLine("h2{font-family:var(--serif);font-weight:400;font-size:clamp(36px,5.2vw,74px);line-height:1;letter-spacing:-.03em;margin-bottom:28px}")
        sb.AppendLine(".two{display:grid;grid-template-columns:1fr 1fr;gap:clamp(28px,5vw,80px);align-items:start}")
        sb.AppendLine(".tx p{color:var(--mut);font-size:18px;margin-bottom:14px;max-width:640px}.tx h2{font-size:clamp(28px,3.4vw,46px);margin-top:30px}")
        sb.AppendLine(".ft{display:grid;gap:14px}.ft div{border:1px solid var(--ln);background:var(--cd);border-radius:20px;padding:22px 26px;transition:transform .35s,border-color .35s}.ft div:hover{transform:translateY(-3px);border-color:var(--a)}")
        sb.AppendLine(".ft h4{font-family:var(--serif);font-weight:400;font-size:28px;line-height:1.1}.ft p{font-size:15px;color:var(--mut);margin-top:6px}")
        sb.AppendLine(".cols{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:18px}")
        sb.AppendLine(".cc{position:relative;border-radius:24px;overflow:hidden;min-height:320px;display:flex;align-items:flex-end;padding:26px;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);transition:transform .5s cubic-bezier(.2,.7,.2,1)}.cc:hover{transform:translateY(-6px)}")
        sb.AppendLine(".cc::before{content:'';position:absolute;inset:0;background:linear-gradient(180deg,rgba(0,0,0,0) 38%,rgba(0,0,0,.66))}")
        sb.AppendLine(".cc.ph{background:radial-gradient(circle at 22% 14%,var(--a),transparent 62%),radial-gradient(circle at 92% 96%,var(--a2),transparent 58%),var(--cd)}")
        sb.AppendLine(".cc div{position:relative;color:#fff}.cc h4{font-family:var(--serif);font-weight:400;font-size:32px;line-height:1.05}.cc p{font-size:14px;opacity:.88;margin-top:4px}")
        sb.AppendLine(".pg{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:20px}")
        sb.AppendLine(".pc{position:relative;border:1px solid var(--ln);border-radius:22px;overflow:hidden;background:var(--cd);transition:transform .45s cubic-bezier(.2,.7,.2,1),border-color .35s,box-shadow .4s}.pc:hover{transform:translateY(-6px);border-color:var(--a);box-shadow:0 30px 60px -34px var(--a)}")
        sb.AppendLine(".pw{overflow:hidden}.pc .im{aspect-ratio:1/1.05;background:var(--cd) center/cover no-repeat;transition:transform .9s cubic-bezier(.2,.7,.2,1)}.pc:hover .im{transform:scale(1.07)}")
        sb.AppendLine(".pc .im.ph{display:flex;align-items:center;justify-content:center;background:radial-gradient(circle at 25% 18%,var(--a),transparent 62%),radial-gradient(circle at 92% 95%,var(--a2),transparent 58%),var(--cd)}.pc .im.ph span{font-family:var(--serif);font-size:88px;color:var(--on);opacity:.9}")
        sb.AppendLine(".pc .bd{position:absolute;top:14px;left:14px;background:var(--a);color:var(--on);font-size:10px;letter-spacing:.16em;text-transform:uppercase;padding:5px 12px;border-radius:30px;font-weight:700}")
        sb.AppendLine(".pi{padding:18px 22px 22px}.pi h5{font-size:18px;font-weight:600;line-height:1.25}.pi em{display:block;font-style:normal;font-size:11px;letter-spacing:.2em;text-transform:uppercase;color:var(--mut);margin-top:4px}.ob{display:inline-block;margin-top:12px;font-size:13px;font-weight:700;color:var(--a);border-bottom:1px solid var(--a)}.pi b{display:block;margin-top:12px;font-family:var(--serif);font-weight:400;font-size:26px;color:var(--a)}")
        sb.AppendLine(".gal{columns:3 230px;column-gap:16px}.gal div{break-inside:avoid;margin-bottom:16px;border-radius:20px;overflow:hidden;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);min-height:210px;display:flex;align-items:flex-end;padding:18px;font-size:14px;color:#fff;text-shadow:0 2px 14px rgba(0,0,0,.6)}")
        sb.AppendLine(".gal div.ph{background:radial-gradient(circle at 22% 14%,var(--a),transparent 62%),radial-gradient(circle at 92% 96%,var(--a2),transparent 58%),var(--cd)}.gal div:nth-child(3n+1){min-height:330px}.gal div:nth-child(3n+2){min-height:240px}")
        sb.AppendLine(".band{background:var(--ink);color:var(--bg);border-radius:34px;padding:clamp(44px,8vw,100px) clamp(22px,5vw,70px);text-align:center}.band h2{color:var(--bg);margin-bottom:20px}.band h2 em{color:inherit;opacity:.62}.band p{color:var(--bg);opacity:.72;max-width:560px;margin:0 auto 30px;font-size:18px}.band .b1{background:var(--bg);color:var(--ink)}")
        sb.AppendLine(".ct{display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));gap:20px}.ct div{border-top:1px solid var(--ln);padding-top:16px}.ct small{display:block;color:var(--mut);font-size:12px;letter-spacing:.16em;text-transform:uppercase;margin-bottom:4px}.ct a.b1{margin-top:6px}")
        sb.AppendLine("footer{border-top:1px solid var(--ln);padding:30px 0 calc(46px + env(safe-area-inset-bottom));color:var(--mut);font-size:14px}footer .wrap{display:flex;justify-content:space-between;flex-wrap:wrap;gap:10px}")
        sb.AppendLine(".rv{opacity:0;transform:translate3d(0,34px,0);transition:opacity 1s cubic-bezier(.2,.7,.2,1),transform 1s cubic-bezier(.2,.7,.2,1)}.rv.in{opacity:1;transform:none}")
        sb.AppendLine("h2 em{font-style:italic;color:var(--a)}")
        Return sb.ToString()
    End Function

    ' Page shell of the Orbit 3D template (rotating 3D ring, tilt cards). Tokens [[...]] are replaced in ShowcasePage.
    Private Function OrbitPageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='[[BG]]'><title>[[TITLE]]</title><meta name='description' content='[[DESC]]'>[[FONTS]]<style>")
        sb.AppendLine(":root{--a:[[A]];--a2:[[A2]];--bg:[[BG]];--bga:[[BGA]];--ink:[[INK]];--mut:[[MUT]];--ln:[[LN]];--cd:[[CARDBG]];--on:[[ON]];--gls:[[GLS]];--serif:'Instrument Serif','Iowan Old Style','Palatino Linotype',Georgia,serif;--sans:'Inter','Segoe UI',system-ui,-apple-system,sans-serif}")
        sb.AppendLine("[[BASECSS]]")
        sb.AppendLine("@keyframes spin{to{transform:rotate(360deg)}}")
        sb.AppendLine("body{overflow-x:hidden}")
        sb.AppendLine(".hero{display:grid;grid-template-columns:1fr 1.15fr;gap:clamp(20px,4vw,60px);align-items:center;min-height:calc(100vh - 90px);padding:20px 0 50px}")
        sb.AppendLine("h1{font-weight:800;font-size:clamp(40px,5.8vw,92px);line-height:1;letter-spacing:-.04em;margin:22px 0 20px}h1 em{font-family:var(--serif);font-weight:400;font-style:italic;color:var(--a);letter-spacing:-.02em}")
        sb.AppendLine(".lead{font-size:clamp(16px,1.5vw,19px);color:var(--mut);max-width:500px}")
        sb.AppendLine(".stage{position:relative;height:clamp(400px,52vw,580px);perspective:1500px;display:flex;align-items:center;justify-content:center;cursor:grab;touch-action:pan-y;user-select:none;-webkit-user-select:none}.stage:active{cursor:grabbing}")
        sb.AppendLine(".glow{position:absolute;left:50%;top:48%;width:72%;aspect-ratio:1;border-radius:50%;background:radial-gradient(circle,var(--a),transparent 65%);opacity:.32;filter:blur(34px);transform:translate(-50%,-50%);animation:pulse 6s ease-in-out infinite}")
        sb.AppendLine("@keyframes pulse{50%{opacity:.5;transform:translate(-50%,-50%) scale(1.1)}}")
        sb.AppendLine(".ring{position:relative;width:200px;height:260px;margin-top:-30px;transform-style:preserve-3d;will-change:transform}")
        sb.AppendLine(".face{position:absolute;inset:0;transform:rotateY(calc(var(--i) * 360deg / [[N]])) translateZ([[R]]px);border-radius:18px;overflow:hidden;background:var(--cd);border:1px solid var(--ln);box-shadow:0 30px 60px -20px rgba(0,0,0,.55);-webkit-box-reflect:below 10px linear-gradient(transparent 62%,rgba(255,255,255,.18));display:flex;flex-direction:column;justify-content:flex-end;padding:16px;color:#fff}")
        sb.AppendLine(".face .fi{position:absolute;inset:0;background:var(--cd) center/cover no-repeat}.face.ph .fi{background:radial-gradient(circle at 25% 18%,var(--a),transparent 62%),radial-gradient(circle at 90% 95%,var(--a2),transparent 58%),var(--cd)}")
        sb.AppendLine(".face::after{content:'';position:absolute;inset:0;background:linear-gradient(180deg,rgba(255,255,255,.12),transparent 30%,rgba(0,0,0,.6))}")
        sb.AppendLine(".face b,.face span{position:relative;z-index:1;text-shadow:0 2px 12px rgba(0,0,0,.6)}.face b{font-size:17px;line-height:1.2}.face span{font-size:12px;opacity:.85;margin-top:2px}")
        sb.AppendLine(".floor{position:absolute;bottom:5%;left:12%;right:12%;height:46px;background:radial-gradient(ellipse,rgba(0,0,0,.55),transparent 70%);filter:blur(10px)}")
        sb.AppendLine(".badge{position:absolute;right:1%;top:2%;width:112px;height:112px;color:var(--ink);animation:spin 18s linear infinite}")
        sb.AppendLine(".ft div,.pc,.cc{transform-style:preserve-3d;will-change:transform}")
        sb.AppendLine("@media(max-width:900px){.hero,.two{grid-template-columns:1fr}.nl a:not(.nb){display:none}.stage{height:420px}.badge{width:84px;height:84px}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){.strip div,.glow,.badge{animation:none}.rv{opacity:1;transform:none;transition:none}}")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<header><a class='lg' href='#top'><i></i>[[NAME]]</a><nav class='nl'>[[NAV]]</nav></header>")
        sb.AppendLine("<main id='top'>")
        sb.AppendLine("<div class='wrap'><div class='hero'><div>[[PILL]]<h1>[[H1]]</h1><p class='lead'>[[LEAD]]</p><div class='cta'><a class='b1' href='[[CTAHREF]]'>[[CTATEXT]]</a><a class='b2' href='[[SECHREF]]'>[[SECTEXT]]</a></div>[[PROOF]]</div>")
        sb.AppendLine("<div class='stage' id='stage'><div class='glow'></div><div class='ring' id='ring'>[[RING]]</div><div class='floor'></div><svg class='badge' viewBox='0 0 120 120'><defs><path id='cp' d='M60,60 m-44,0 a44,44 0 1,1 88,0 a44,44 0 1,1 -88,0'/></defs><text font-size='11' letter-spacing='3' fill='currentColor'><textPath href='#cp'>DRAG TO SPIN &#8226; DRAG TO SPIN &#8226; </textPath></text></svg></div></div></div>")
        sb.AppendLine("[[STRIP]]")
        sb.AppendLine("[[SECTIONS]]")
        sb.AppendLine("</main>")
        sb.AppendLine("<footer><div class='wrap'><span>&copy; [[YEAR]] [[NAME]]</span><span>[[FOOT]]</span></div></footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$=function(s,e){return (e||d).querySelector(s)},$$=function(s,e){return [].slice.call((e||d).querySelectorAll(s))};")
        sb.AppendLine("var calm=matchMedia('(prefers-reduced-motion: reduce)').matches,fine=matchMedia('(pointer:fine)').matches;")
        sb.AppendLine("var hd=$('header');function sc(){hd.classList.toggle('sc',scrollY>10)}addEventListener('scroll',sc,{passive:true});sc();")
        sb.AppendLine("if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{threshold:.1});$$('section .wrap>*,.pc,.cc,.ft div,.gal div,.ct div').forEach(function(e){e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("var ring=$('#ring'),stage=$('#stage'),ang=0,vel=.2,drag=false,lx=0,tilt=-9,tt=-9,lastY=scrollY;")
        sb.AppendLine("function frame(){if(!drag){ang+=vel;vel+=(.2-vel)*.03}tilt+=(tt-tilt)*.08;ring.style.transform='rotateX('+tilt.toFixed(2)+'deg) rotateY('+ang.toFixed(2)+'deg)';if(!calm)requestAnimationFrame(frame)}")
        sb.AppendLine("ring.style.transform='rotateX(-9deg)';")
        sb.AppendLine("stage.addEventListener('pointerdown',function(e){drag=true;lx=e.clientX});")
        sb.AppendLine("addEventListener('pointerup',function(){drag=false});")
        sb.AppendLine("addEventListener('pointermove',function(e){if(drag){var dx=e.clientX-lx;lx=e.clientX;ang+=dx*.45;vel=dx*.45}});")
        sb.AppendLine("stage.addEventListener('mousemove',function(e){var r=stage.getBoundingClientRect();tt=-9+((e.clientY-r.top)/r.height-.5)*-16});")
        sb.AppendLine("stage.addEventListener('mouseleave',function(){tt=-9});")
        sb.AppendLine("addEventListener('scroll',function(){var y=scrollY;ang+=(y-lastY)*.12;lastY=y},{passive:true});")
        sb.AppendLine("if(!calm)requestAnimationFrame(frame);")
        sb.AppendLine("if(fine&&!calm){$$('.ft div,.pc,.cc').forEach(function(c){c.addEventListener('mousemove',function(e){var r=c.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;c.style.transform='perspective(800px) rotateY('+(x*12).toFixed(2)+'deg) rotateX('+(-y*12).toFixed(2)+'deg) translateZ(8px)'});c.addEventListener('mouseleave',function(){c.style.transform=''})})}")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    ' Page shell of the Kinetic template (giant moving type, cursor follower, scroll-driven gallery).
    Private Function KineticPageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='[[BG]]'><title>[[TITLE]]</title><meta name='description' content='[[DESC]]'>[[FONTS]]<style>")
        sb.AppendLine(":root{--a:[[A]];--a2:[[A2]];--bg:[[BG]];--bga:[[BGA]];--ink:[[INK]];--mut:[[MUT]];--ln:[[LN]];--cd:[[CARDBG]];--on:[[ON]];--gls:[[GLS]];--serif:'Instrument Serif','Iowan Old Style','Palatino Linotype',Georgia,serif;--sans:'Inter','Segoe UI',system-ui,-apple-system,sans-serif}")
        sb.AppendLine("[[BASECSS]]")
        sb.AppendLine("@keyframes spin{to{transform:rotate(360deg)}}")
        sb.AppendLine(".cur{position:fixed;left:0;top:0;width:16px;height:16px;border-radius:50%;background:#fff;mix-blend-mode:difference;pointer-events:none;z-index:99;opacity:0;transition:opacity .3s}")
        sb.AppendLine(".hero{position:relative;min-height:calc(100vh - 60px);display:flex;flex-direction:column;justify-content:center;padding:70px 0 50px}")
        sb.AppendLine("h1{font-weight:800;font-size:clamp(52px,12.4vw,210px);line-height:.88;letter-spacing:-.05em;text-transform:uppercase;margin:26px 0 30px}")
        sb.AppendLine("h1 em{font-family:var(--serif);font-weight:400;font-style:italic;text-transform:none;letter-spacing:-.03em;color:var(--a)}")
        sb.AppendLine(".w{display:inline-block;overflow:hidden;vertical-align:top;padding:.04em .02em .14em;margin:-.04em -.02em -.14em}.w i{display:inline-block;font-style:inherit;transform:translate3d(0,112%,0);animation:up 1s cubic-bezier(.2,.8,.2,1) forwards;animation-delay:calc(var(--k) * 75ms + .15s)}")
        sb.AppendLine("@keyframes up{to{transform:none}}")
        sb.AppendLine(".lead{font-size:clamp(16px,1.5vw,20px);color:var(--mut);max-width:520px}")
        sb.AppendLine(".orb{position:absolute;right:2vw;top:12vh;width:clamp(110px,19vw,260px);aspect-ratio:1;border-radius:50%;background:var(--cd) center/cover no-repeat;box-shadow:0 0 0 clamp(6px,1vw,12px) var(--bg),0 0 0 clamp(8px,1.2vw,14px) var(--a);z-index:-1}")
        sb.AppendLine(".orb::before{content:'';position:absolute;inset:-26%;border-radius:50%;background:conic-gradient(from 0deg,var(--a),var(--a2),transparent 55%,var(--a));filter:blur(24px);opacity:.7;animation:spin 12s linear infinite;z-index:-1}")
        sb.AppendLine(".spinr{position:absolute;right:calc(2vw + clamp(30px,7vw,100px));bottom:6vh;width:120px;height:120px;color:var(--ink);animation:spin 16s linear infinite}")
        sb.AppendLine(".mq{overflow:hidden;white-space:nowrap;padding:18px 0;border-top:1px solid var(--ln);border-bottom:1px solid var(--ln);will-change:transform}.mq div{display:inline-block;animation:mq 34s linear infinite;font-weight:800;font-size:clamp(40px,8vw,120px);letter-spacing:-.04em;text-transform:uppercase;color:transparent;-webkit-text-stroke:1px var(--mut)}.mq.r div{animation-direction:reverse}.mq span{margin:0 .35em}.mq span:nth-child(2n){color:var(--ink);-webkit-text-stroke:0}.mq span:nth-child(3n){color:var(--a);-webkit-text-stroke:0}")
        sb.AppendLine(".figs{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:30px}.figs b{display:block;font-weight:800;font-size:clamp(50px,8vw,120px);line-height:1;letter-spacing:-.04em}.figs span{display:block;font-size:12px;letter-spacing:.24em;text-transform:uppercase;color:var(--mut);margin-top:8px}")
        sb.AppendLine("section.hz{padding:0;height:340vh;position:relative}.hzs{position:sticky;top:0;height:100vh;height:100svh;overflow:hidden;display:flex;flex-direction:column;justify-content:center;gap:24px}.hzs h2{padding:0 5vw;margin:0}")
        sb.AppendLine(".hzt{display:flex;gap:3vw;padding:0 5vw;width:max-content;will-change:transform}.hzc{flex:0 0 min(62vw,700px)}.hzc .im{aspect-ratio:16/11;border-radius:22px;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);box-shadow:0 40px 80px -40px rgba(0,0,0,.6)}")
        sb.AppendLine(".hzc .im.ph{background:radial-gradient(circle at 22% 18%,var(--a),transparent 60%),radial-gradient(circle at 92% 96%,var(--a2),transparent 58%),var(--cd)}.hzc b{display:block;font-weight:800;font-size:clamp(24px,3.4vw,46px);letter-spacing:-.03em;text-transform:uppercase;margin-top:14px}.hzc span{color:var(--mut);font-size:14px}")
        sb.AppendLine("@media(max-width:900px){.hero,.two{grid-template-columns:1fr}.nl a:not(.nb){display:none}.orb{opacity:.5}.spinr{display:none}section.hz{height:300vh}.hzc{flex-basis:80vw}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){.mq div,.orb::before,.spinr{animation:none}.w i{animation:none;transform:none}.rv{opacity:1;transform:none;transition:none}}")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<header><a class='lg' href='#top'><i></i>[[NAME]]</a><nav class='nl'>[[NAV]]</nav></header>")
        sb.AppendLine("<div class='cur' id='cur'></div>")
        sb.AppendLine("<main id='top'>")
        sb.AppendLine("<div class='wrap'><div class='hero'><div class='orb'[[ORBSTYLE]]></div><svg class='spinr' viewBox='0 0 120 120'><defs><path id='cp' d='M60,60 m-44,0 a44,44 0 1,1 88,0 a44,44 0 1,1 -88,0'/></defs><text font-size='11' letter-spacing='3' fill='currentColor'><textPath href='#cp'>SCROLL DOWN &#8226; SCROLL DOWN &#8226; </textPath></text></svg>")
        sb.AppendLine("<div>[[PILL]]<h1 id='h1'>[[H1]]</h1><p class='lead'>[[LEAD]]</p><div class='cta'><a class='b1' href='[[CTAHREF]]'>[[CTATEXT]]</a><a class='b2' href='[[SECHREF]]'>[[SECTEXT]]</a></div>[[PROOF]]</div></div></div>")
        sb.AppendLine("[[STRIP2]]")
        sb.AppendLine("[[STATS]]")
        sb.AppendLine("[[HZ]]")
        sb.AppendLine("[[SECTIONS]]")
        sb.AppendLine("</main>")
        sb.AppendLine("<footer><div class='wrap'><span>&copy; [[YEAR]] [[NAME]]</span><span>[[FOOT]]</span></div></footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$=function(s,e){return (e||d).querySelector(s)},$$=function(s,e){return [].slice.call((e||d).querySelectorAll(s))};")
        sb.AppendLine("var calm=matchMedia('(prefers-reduced-motion: reduce)').matches,fine=matchMedia('(pointer:fine)').matches;")
        sb.AppendLine("var hd=$('header');function sc(){hd.classList.toggle('sc',scrollY>10)}addEventListener('scroll',sc,{passive:true});sc();")
        sb.AppendLine("if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{threshold:.1});$$('section .wrap>*,.pc,.cc,.ft div,.gal div,.ct div').forEach(function(e){e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("var k=0;")
        sb.AppendLine("function split(el){[].slice.call(el.childNodes).forEach(function(n){if(n.nodeType===3){var f=d.createDocumentFragment();n.textContent.split(/(\s+)/).forEach(function(t){if(!t)return;if(/^\s+$/.test(t)){f.appendChild(d.createTextNode(' '))}else{var s=d.createElement('span'),i=d.createElement('i');s.className='w';i.textContent=t;i.style.setProperty('--k',k++);s.appendChild(i);f.appendChild(s)}});n.parentNode.replaceChild(f,n)}else if(n.nodeType===1){split(n)}})}")
        sb.AppendLine("split($('#h1'));")
        sb.AppendLine("var HZ=$('.hz'),HT=$('.hzt');function hzu(){if(!HZ||!HT)return;var r=HZ.getBoundingClientRect(),m=Math.max(1,HZ.offsetHeight-innerHeight),p=Math.max(0,Math.min(1,-r.top/m)),w=HT.scrollWidth-innerWidth;HT.style.transform='translate3d('+(-p*Math.max(0,w)).toFixed(1)+'px,0,0)'}")
        sb.AppendLine("var cur=$('#cur'),cx=0,cy=0,tx=0,ty=0,big=false,lastY=scrollY,sk=0,mqs=$$('.mq');")
        sb.AppendLine("if(fine&&!calm){addEventListener('mousemove',function(e){tx=e.clientX;ty=e.clientY;cur.style.opacity=1;big=!!e.target.closest('a,button,.pc,.cc,.hzc')});")
        sb.AppendLine("$$('.b1,.b2,.nb').forEach(function(b){b.addEventListener('mousemove',function(e){var r=b.getBoundingClientRect();b.style.transform='translate('+((e.clientX-r.left-r.width/2)*.25).toFixed(1)+'px,'+((e.clientY-r.top-r.height/2)*.35).toFixed(1)+'px)'});b.addEventListener('mouseleave',function(){b.style.transform=''})})}")
        sb.AppendLine("function tick(){var y=scrollY,v=y-lastY;lastY=y;sk+=(Math.max(-14,Math.min(14,v*.4))-sk)*.12;mqs.forEach(function(m,i){m.style.transform='skewX('+((i%2?1:-1)*sk).toFixed(2)+'deg)'});cx+=(tx-cx)*.2;cy+=(ty-cy)*.2;cur.style.transform='translate3d('+cx.toFixed(1)+'px,'+cy.toFixed(1)+'px,0) translate(-50%,-50%) scale('+(big?3.2:1)+')';hzu();requestAnimationFrame(tick)}")
        sb.AppendLine("if(!calm)requestAnimationFrame(tick);else{addEventListener('scroll',hzu,{passive:true});hzu()}")
        sb.AppendLine("var cn=$$('.figs b');function count(b){var m=b.textContent.match(/^([^\d]*)([\d,\.]+)(.*)$/);if(!m)return;var end=parseFloat(m[2].replace(/,/g,'')),dec=(m[2].split('.')[1]||'').length,t0=null;function st(t){if(!t0)t0=t;var p=Math.min(1,(t-t0)/1600),v=end*(1-Math.pow(1-p,3));b.textContent=m[1]+v.toLocaleString('en-US',{minimumFractionDigits:dec,maximumFractionDigits:dec})+m[3];if(p<1)requestAnimationFrame(st)}requestAnimationFrame(st)}")
        sb.AppendLine("if(cn.length&&!calm&&'IntersectionObserver' in window){var io2=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){count(e.target);io2.unobserve(e.target)}})},{threshold:.6});cn.forEach(function(b){io2.observe(b)})}")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    ' Page shell of the Glass template (moving colour glow, rotating cube, glass cards with glare).
    Private Function GlassPageHtml() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1,viewport-fit=cover'><meta name='theme-color' content='[[BG]]'><title>[[TITLE]]</title><meta name='description' content='[[DESC]]'>[[FONTS]]<style>")
        sb.AppendLine(":root{--a:[[A]];--a2:[[A2]];--bg:[[BG]];--bga:[[BGA]];--ink:[[INK]];--mut:[[MUT]];--ln:[[LN]];--cd:[[CARDBG]];--on:[[ON]];--gls:[[GLS]];--serif:'Instrument Serif','Iowan Old Style','Palatino Linotype',Georgia,serif;--sans:'Inter','Segoe UI',system-ui,-apple-system,sans-serif}")
        sb.AppendLine("[[BASECSS]]")
        sb.AppendLine("@keyframes spin{to{transform:rotate(360deg)}}")
        sb.AppendLine("body{position:relative}")
        sb.AppendLine(".bl{position:fixed;border-radius:50%;filter:blur(90px);opacity:.5;z-index:0;pointer-events:none;will-change:transform;animation:fl 18s ease-in-out infinite}")
        sb.AppendLine(".b1x{width:46vw;height:46vw;left:-8vw;top:-6vw;background:var(--a)}.b2x{width:40vw;height:40vw;right:-10vw;top:22vh;background:var(--a2);animation-delay:-6s}.b3x{width:34vw;height:34vw;left:30vw;bottom:-14vw;background:var(--a);opacity:.32;animation-delay:-11s}")
        sb.AppendLine("@keyframes fl{0%,100%{transform:translate3d(0,0,0) scale(1)}50%{transform:translate3d(6vw,4vh,0) scale(1.16)}}")
        sb.AppendLine(".grain{position:fixed;inset:0;z-index:1;pointer-events:none;opacity:.07;background-image:url(""data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='160'><filter id='n'><feTurbulence type='fractalNoise' baseFrequency='.9' numOctaves='2'/></filter><rect width='100%' height='100%' filter='url(%23n)'/></svg>"")}")
        sb.AppendLine("header,main,footer{position:relative;z-index:2}")
        sb.AppendLine("header{background:var(--gls);-webkit-backdrop-filter:blur(20px) saturate(1.4);backdrop-filter:blur(20px) saturate(1.4)}")
        sb.AppendLine(".hero{text-align:center;padding:clamp(40px,6vw,80px) 0 50px}")
        sb.AppendLine(".cubew{perspective:1100px;width:220px;height:220px;margin:0 auto 54px}.cube{position:relative;width:100%;height:100%;transform-style:preserve-3d;animation:cr 18s linear infinite}.cubew:hover .cube{animation-play-state:paused}")
        sb.AppendLine("@keyframes cr{from{transform:rotateX(-22deg) rotateY(0)}to{transform:rotateX(-22deg) rotateY(360deg)}}")
        sb.AppendLine(".cf{position:absolute;inset:0;display:flex;flex-direction:column;justify-content:center;align-items:center;text-align:center;padding:20px;border-radius:22px;background:var(--gls);-webkit-backdrop-filter:blur(10px);backdrop-filter:blur(10px);border:1px solid var(--ln);box-shadow:inset 0 0 50px rgba(255,255,255,.07),0 30px 60px -30px rgba(0,0,0,.5)}")
        sb.AppendLine(".cf b{font-family:var(--serif);font-weight:400;font-size:28px;line-height:1.05}.cf span{font-size:12px;color:var(--mut);margin-top:8px}")
        sb.AppendLine(".f1{transform:translateZ(110px)}.f2{transform:rotateY(180deg) translateZ(110px)}.f3{transform:rotateY(90deg) translateZ(110px)}.f4{transform:rotateY(-90deg) translateZ(110px)}.f5{transform:rotateX(90deg) translateZ(110px)}.f6{transform:rotateX(-90deg) translateZ(110px)}")
        sb.AppendLine(".cs{position:absolute;left:50%;bottom:-40px;width:200px;height:30px;margin-left:-100px;background:radial-gradient(ellipse,rgba(0,0,0,.5),transparent 70%);filter:blur(8px)}")
        sb.AppendLine("h1{font-family:var(--serif);font-weight:400;font-size:clamp(46px,8vw,120px);line-height:.96;letter-spacing:-.035em;margin:24px auto 22px;max-width:15ch}h1 em{font-style:italic;color:var(--a)}")
        sb.AppendLine(".lead{font-size:clamp(16px,1.5vw,19px);color:var(--mut);max-width:560px;margin:0 auto}.cta{justify-content:center}.proof{justify-content:center}")
        sb.AppendLine(".hshow{height:clamp(220px,40vw,460px);border-radius:30px;background:var(--cd) center/cover no-repeat;border:1px solid var(--ln);box-shadow:0 60px 120px -50px rgba(0,0,0,.6),inset 0 0 0 1px rgba(255,255,255,.06);margin-top:40px}")
        sb.AppendLine(".ft div,.pc,.cc,.ct div,.band{position:relative;background:var(--gls);-webkit-backdrop-filter:blur(18px);backdrop-filter:blur(18px)}.band{background:var(--gls);color:var(--ink)}.band h2{color:var(--ink)}.band h2 em{color:var(--a);opacity:1}.band p{color:var(--mut)}.band .b1{background:var(--a);color:var(--on)}")
        sb.AppendLine(".ct div{padding:18px 20px;border:1px solid var(--ln);border-radius:20px}")
        sb.AppendLine(".ft div::after,.pc::after,.cc::after,.ct div::after,.band::after{content:'';position:absolute;inset:0;border-radius:inherit;background:radial-gradient(260px circle at var(--mx,50%) var(--my,0%),rgba(255,255,255,.2),transparent 60%);opacity:0;transition:opacity .35s;pointer-events:none}")
        sb.AppendLine(".ft div:hover::after,.pc:hover::after,.cc:hover::after,.ct div:hover::after,.band:hover::after{opacity:1}")
        sb.AppendLine("@media(max-width:900px){.two{grid-template-columns:1fr}.nl a:not(.nb){display:none}.cubew{width:170px;height:170px}.f1{transform:translateZ(85px)}.f2{transform:rotateY(180deg) translateZ(85px)}.f3{transform:rotateY(90deg) translateZ(85px)}.f4{transform:rotateY(-90deg) translateZ(85px)}.f5{transform:rotateX(90deg) translateZ(85px)}.f6{transform:rotateX(-90deg) translateZ(85px)}}")
        sb.AppendLine("@media(prefers-reduced-motion:reduce){.bl,.cube,.strip div{animation:none}.rv{opacity:1;transform:none;transition:none}}")
        sb.AppendLine("</style></head><body>")
        sb.AppendLine("<div class='bl b1x' data-s='.06'></div><div class='bl b2x' data-s='-.05'></div><div class='bl b3x' data-s='.04'></div><div class='grain'></div>")
        sb.AppendLine("<header><a class='lg' href='#top'><i></i>[[NAME]]</a><nav class='nl'>[[NAV]]</nav></header>")
        sb.AppendLine("<main id='top'>")
        sb.AppendLine("<div class='wrap'><div class='hero'><div class='cubew'><div class='cube'>[[CUBE]]</div><div class='cs'></div></div>[[PILL]]<h1>[[H1]]</h1><p class='lead'>[[LEAD]]</p><div class='cta'><a class='b1' href='[[CTAHREF]]'>[[CTATEXT]]</a><a class='b2' href='[[SECHREF]]'>[[SECTEXT]]</a></div>[[PROOF]][[HSHOW]]</div></div>")
        sb.AppendLine("[[STRIP]]")
        sb.AppendLine("[[SECTIONS]]")
        sb.AppendLine("</main>")
        sb.AppendLine("<footer><div class='wrap'><span>&copy; [[YEAR]] [[NAME]]</span><span>[[FOOT]]</span></div></footer>")
        sb.AppendLine("<script>")
        sb.AppendLine("(function(){")
        sb.AppendLine("var d=document,$=function(s,e){return (e||d).querySelector(s)},$$=function(s,e){return [].slice.call((e||d).querySelectorAll(s))};")
        sb.AppendLine("var calm=matchMedia('(prefers-reduced-motion: reduce)').matches,fine=matchMedia('(pointer:fine)').matches;")
        sb.AppendLine("var hd=$('header');function sc(){hd.classList.toggle('sc',scrollY>10)}addEventListener('scroll',sc,{passive:true});sc();")
        sb.AppendLine("if('IntersectionObserver' in window){var io=new IntersectionObserver(function(es){es.forEach(function(e){if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target)}})},{threshold:.1});$$('section .wrap>*,.pc,.cc,.ft div,.gal div,.ct div').forEach(function(e){e.classList.add('rv');io.observe(e)})}")
        sb.AppendLine("var bl=$$('.bl');")
        sb.AppendLine("if(!calm){addEventListener('scroll',function(){var y=scrollY;bl.forEach(function(b){b.style.marginTop=(y*parseFloat(b.getAttribute('data-s'))*-1).toFixed(1)+'px'})},{passive:true})}")
        sb.AppendLine("if(fine&&!calm){$$('.ft div,.pc,.cc,.ct div,.band').forEach(function(c){c.addEventListener('mousemove',function(e){var r=c.getBoundingClientRect();c.style.setProperty('--mx',(e.clientX-r.left)+'px');c.style.setProperty('--my',(e.clientY-r.top)+'px');var x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;c.style.transform='perspective(900px) rotateY('+(x*7).toFixed(2)+'deg) rotateX('+(-y*7).toFixed(2)+'deg)'});c.addEventListener('mouseleave',function(){c.style.transform=''})})}")
        sb.AppendLine("})();")
        sb.AppendLine("</script></body></html>")
        Return sb.ToString()
    End Function

    Private Sub ShowcasePage(row As DataRow, siteName As String, folder As String, items As DataTable, prods As DataTable, pages As DataTable, kind As String)
        ' colours come from the chosen theme or from the mixed colours
        Dim eA As String = "", eHdr As String = "", eBg As String = "", eInk As String = "", eCard As String = ""
        ThemePalette(Db.Col(row, "theme"), eA, eHdr, eBg, eInk, eCard)
        Dim eA2 As String = MixColor(eA, eInk, 0.4)
        Dim eOn As String = "#ffffff"
        If RelLum(eA) > 0.38 Then eOn = "#111111"
        Dim eMut As String = "rgba(" & HexPart(eInk, 0) & "," & HexPart(eInk, 1) & "," & HexPart(eInk, 2) & ",.64)"
        Dim eLn As String = "rgba(" & HexPart(eInk, 0) & "," & HexPart(eInk, 1) & "," & HexPart(eInk, 2) & ",.13)"
        Dim eBga As String = "rgba(" & HexPart(eBg, 0) & "," & HexPart(eBg, 1) & "," & HexPart(eBg, 2) & ",.78)"
        Dim eGls As String = "rgba(" & HexPart(eInk, 0) & "," & HexPart(eInk, 1) & "," & HexPart(eInk, 2) & ",.07)"
        Dim ordWa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        Dim ordMail As String = Db.Col(row, "email")

        Dim cur As String = Db.Col(row, "currency")
        Dim est As String = Db.Col(row, "est_year")
        Dim tagline As String = Db.Col(row, "tagline")
        If tagline = "" Then tagline = siteName
        Dim lead As String = Db.Col(row, "description")
        If lead = "" Then lead = Db.Col(row, "intro_text")
        Dim brandLine As String = Db.Col(row, "brand_line")

        ' hero picture: hero image, else the first scene picture, else the story image
        Dim heroSrc As String = EdPic(Db.Col(row, "hero_image"), folder)
        If heroSrc = "" Then
            For Each r As DataRow In KindRows(items, "scene")
                heroSrc = EdPic(Db.Col(r, "image"), folder)
                If heroSrc <> "" Then Exit For
            Next
        End If
        If heroSrc = "" Then heroSrc = EdPic(Db.Col(row, "story_image"), folder)

        Dim pill As String = ""
        If brandLine <> "" Then
            pill = "<span class='pill'>" & If(est <> "", "<b>" & H(est) & "</b>", "") & H(brandLine) & "</span>"
        ElseIf est <> "" Then
            pill = "<span class='pill'><b>Est.</b>" & H(est) & "</span>"
        End If

        Dim feats() As DataRow = KindRows(items, "feature")
        Dim colls() As DataRow = KindRows(items, "collection")
        Dim looks() As DataRow = KindRows(items, "lookbook")

        ' floating card: first three products (with prices), otherwise the first three features
        Dim card As String = ""
        Dim cb As New StringBuilder()
        If prods.Rows.Count > 0 Then
            For k As Integer = 0 To Math.Min(2, prods.Rows.Count - 1)
                Dim pr As Decimal = 0
                Decimal.TryParse(Db.Col(prods.Rows(k), "price"), pr)
                cb.Append("<div class='fr'><b>" & H(Db.Col(prods.Rows(k), "name")) & "</b><span>" & If(pr > 0, H(cur) & " " & Fmt(pr), H(Db.Col(prods.Rows(k), "category"))) & "</span></div>")
            Next
        ElseIf feats.Length > 0 Then
            For k As Integer = 0 To Math.Min(2, feats.Length - 1)
                cb.Append("<div class='fr'><b>" & H(Db.Col(feats(k), "title")) & "</b><span>" & H(Db.Col(feats(k), "details")) & "</span></div>")
            Next
        End If
        If cb.Length > 0 Then card = "<div class='fc'><h6>" & H(siteName) & "</h6>" & cb.ToString() & "</div>"

        ' scrolling word strip: highlights, else collections, else scene titles
        Dim words As New List(Of String)
        For Each r As DataRow In KindRows(items, "highlight")
            words.Add(Db.Col(r, "title"))
        Next
        If words.Count = 0 Then
            For Each r As DataRow In colls
                words.Add(Db.Col(r, "title"))
            Next
        End If
        If words.Count = 0 Then
            For Each r As DataRow In KindRows(items, "scene")
                words.Add(Db.Col(r, "title"))
            Next
        End If
        Dim strip As String = ""
        If words.Count >= 2 Then
            Dim half As New StringBuilder()
            Dim reps As Integer = Math.Max(1, CInt(Math.Ceiling(8.0 / words.Count)))
            For rp As Integer = 1 To reps
                For Each wd As String In words
                    half.Append("<span>" & H(wd.Replace("*", "")) & "</span>")
                Next
            Next
            strip = "<div class='strip'><div>" & half.ToString() & half.ToString() & "</div></div>"
        End If

        Dim hasOffer As Boolean = (prods.Rows.Count > 0)
        Dim hasGallery As Boolean = (looks.Length > 0 AndAlso kind <> "Kinetic")
        Dim cta As String = EdHref(row)
        Dim secs As New StringBuilder()

        ' about + features
        Dim aboutHead As String = Db.Col(row, "story_heading")
        If aboutHead = "" Then aboutHead = "About"
        Dim aboutText As String = Db.Col(row, "content")
        If aboutText = "" Then aboutText = Db.Col(row, "description")
        secs.Append("<section id='about'><div class='wrap'>" & If(feats.Length > 0, "<div class='two'>", "<div>") & "<div class='tx'><div class='eb'>" & H(If(est <> "", "Since " & est, "Our story")) & "</div><h2>" & EdEm(aboutHead, False) & "</h2>" & BodyHtml(aboutText))
        secs.Append("</div>")
        If feats.Length > 0 Then
            secs.Append("<div class='ft'>")
            For Each f As DataRow In feats
                secs.Append("<div><h4>" & H(Db.Col(f, "title")) & "</h4><p>" & H(Db.Col(f, "details")) & "</p></div>")
            Next
            secs.Append("</div>")
        End If
        secs.Append("</div></div></section>")

        ' collections
        If colls.Length > 0 Then
            secs.Append("<section id='collections'><div class='wrap'><div class='eb'>Explore</div><h2>Collections</h2><div class='cols'>")
            For Each c As DataRow In colls
                Dim csrc As String = EdPic(Db.Col(c, "image"), folder)
                secs.Append("<div class='cc" & If(csrc = "", " ph", "") & "'" & BgStyle(csrc) & "><div><h4>" & H(Db.Col(c, "title")) & "</h4><p>" & H(Db.Col(c, "details")) & "</p></div></div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' products
        If hasOffer Then
            secs.Append("<section id='offer'><div class='wrap'><div class='eb'>Shop</div><h2>What we offer</h2><div class='pg'>")
            For Each p As DataRow In prods.Rows
                Dim price As Decimal = 0
                Decimal.TryParse(Db.Col(p, "price"), price)
                Dim pname As String = Db.Col(p, "name")
                Dim psrc As String = EdPic(Db.Col(p, "image"), folder)
                Dim pim As String
                If psrc <> "" Then
                    pim = "<div class='im'" & BgStyle(psrc) & "></div>"
                Else
                    pim = "<div class='im ph'><span>" & H(If(pname.Length > 0, pname.Substring(0, 1).ToUpper(), "?")) & "</span></div>"
                End If
                Dim pbadge As String = ""
                If Db.Col(p, "badge") <> "" Then pbadge = "<span class='bd'>" & H(Db.Col(p, "badge")) & "</span>"
                Dim ol As String = OrderLink(ordWa, ordMail, pname)
                secs.Append("<div class='pc'><div class='pw'>" & pim & "</div>" & pbadge & "<div class='pi'><h5>" & H(pname) & "</h5><em>" & H(Db.Col(p, "category")) & "</em>" &
                            If(price > 0, "<b>" & H(cur) & " " & Fmt(price) & "</b>", "") &
                            If(price > 0 AndAlso ol <> "", "<a class='ob' target='_blank' rel='noopener' href='" & H(ol) & "'>Order now</a>", "") & "</div></div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' gallery
        If hasGallery Then
            secs.Append("<section id='gallery'><div class='wrap'><div class='eb'>Gallery</div><h2>Selected work</h2><div class='gal'>")
            For Each l As DataRow In looks
                Dim lsrc As String = EdPic(Db.Col(l, "image"), folder)
                secs.Append("<div" & If(lsrc = "", " class='ph'", "") & BgStyle(lsrc) & ">" & H(Db.Col(l, "title")) & "</div>")
            Next
            secs.Append("</div></div></section>")
        End If

        ' call to action band
        Dim bandHead As String = Db.Col(row, "intro_heading")
        If bandHead = "" Then bandHead = "Get in *touch*"
        secs.Append("<section><div class='wrap'><div class='band'><h2>" & EdEm(bandHead, False) & "</h2>")
        If Db.Col(row, "intro_text") <> "" Then secs.Append("<p>" & H(Db.Col(row, "intro_text")) & "</p>")
        secs.Append("<a class='b1' href='" & H(cta) & "'>" & H(EdLabel(row)) & "</a></div></div></section>")

        ' contact
        secs.Append("<section id='contact'><div class='wrap'><div class='eb'>Contact</div><h2>Find us</h2><div class='ct'>")
        Dim keys() As String = {"phone", "email", "location", "hours"}
        Dim caps() As String = {"Phone", "Email", "Location", "Hours"}
        For k As Integer = 0 To 3
            If Db.Col(row, keys(k)) <> "" Then secs.Append("<div><small>" & caps(k) & "</small>" & H(Db.Col(row, keys(k))) & "</div>")
        Next
        Dim wa As String = DigitsOnly(Db.Col(row, "whatsapp"))
        If wa <> "" Then secs.Append("<div><small>WhatsApp</small><a class='b1' href='https://wa.me/" & wa & "'>Chat on WhatsApp</a></div>")
        For Each r As DataRow In KindRows(items, "social")
            If FixUrl(Db.Col(r, "link")) <> "" Then secs.Append("<div><small>Follow</small><a href='" & H(FixUrl(Db.Col(r, "link"))) & "' target='_blank' rel='noopener'>" & H(Db.Col(r, "title")) & "</a></div>")
        Next
        secs.Append("</div></div></section>")

        ' header links (extra pages from the Pages button are included)
        Dim nav As New StringBuilder("<a href='#about'>About</a>")
        If colls.Length > 0 Then nav.Append("<a href='#collections'>Collections</a>")
        If hasOffer Then nav.Append("<a href='#offer'>Offer</a>")
        If hasGallery Then nav.Append("<a href='#gallery'>Gallery</a>")
        nav.Append(ExtraNav(pages) & "<a href='#contact'>Contact</a><a class='nb' href='" & H(cta) & "'>" & H(EdLabel(row)) & "</a>")

        Dim proofParts As New List(Of String)
        If Db.Col(row, "location") <> "" Then proofParts.Add("Based in " & H(Db.Col(row, "location")))
        If Db.Col(row, "hours") <> "" Then proofParts.Add(H(Db.Col(row, "hours")))
        Dim proof As String = ""
        If proofParts.Count > 0 Then proof = "<div class='proof'><i></i><span>" & String.Join(" &middot; ", proofParts.ToArray()) & "</span></div>"

        Dim secHref As String = "#about"
        Dim secText As String = "Our story"
        If hasOffer Then
            secHref = "#offer" : secText = "See what we offer"
        ElseIf colls.Length > 0 Then
            secHref = "#collections" : secText = "Explore collections"
        End If

        Dim title As String = Db.Col(row, "page_title")
        If title = "" Then title = siteName
        Dim foot As String = Db.Col(row, "location")
        If foot = "" Then foot = Db.Col(row, "domain")

        ' ---- pieces that only the motion templates use ----
        Dim ring As New StringBuilder()
        Dim ringPool As List(Of String()) = ShowPool(items, prods, folder, "plcf")
        If ringPool.Count = 0 Then ringPool.Add(New String() {siteName, "", ""})
        Dim ringN As Integer = Math.Max(6, Math.Min(10, ringPool.Count))
        Dim ringR As Integer = CInt(Math.Round(100 / Math.Tan(Math.PI / ringN))) + 18
        For k As Integer = 0 To ringN - 1
            Dim it() As String = ringPool(k Mod ringPool.Count)
            ring.Append("<div class='face" & If(it(2) = "", " ph", "") & "' style='--i:" & k & "'><div class='fi'" & BgStyle(it(2)) & "></div><b>" & H(it(0).Replace("*", "")) & "</b><span>" & H(it(1)) & "</span></div>")
        Next
        Dim cube As New StringBuilder()
        Dim cubePool As List(Of String()) = ShowPool(items, prods, folder, "fcpl")
        If cubePool.Count = 0 Then cubePool.Add(New String() {siteName, "", ""})
        For k As Integer = 0 To 5
            Dim it() As String = cubePool(k Mod cubePool.Count)
            cube.Append("<div class='cf f" & (k + 1) & "'><b>" & H(it(0).Replace("*", "")) & "</b><span>" & H(it(1)) & "</span></div>")
        Next
        Dim hz As String = ""
        Dim hzPool As List(Of String()) = ShowPool(items, prods, folder, "lpc")
        If kind = "Kinetic" AndAlso hzPool.Count > 0 Then
            Dim hc As New StringBuilder()
            For Each it As String() In hzPool
                hc.Append("<div class='hzc'><div class='im" & If(it(2) = "", " ph", "") & "'" & BgStyle(it(2)) & "></div><b>" & H(it(0).Replace("*", "")) & "</b><span>" & H(it(1)) & "</span></div>")
            Next
            hz = "<section class='hz' id='gallery' style='height:" & Math.Min(420, 110 + hzPool.Count * 55) & "vh'><div class='hzs'><h2>Selected <em>work</em></h2><div class='hzt'>" & hc.ToString() & "</div></div></section>"
        End If
        Dim stats As String = ""
        If kind = "Kinetic" Then
            Dim sc As New StringBuilder()
            Dim nc As Integer = 0
            For Each f As DataRow In feats
                If System.Text.RegularExpressions.Regex.IsMatch(Db.Col(f, "title").Trim(), "^\d[\d,\.]*[%+kKmM]?$") Then
                    sc.Append("<div><b>" & H(Db.Col(f, "title").Trim()) & "</b><span>" & H(Db.Col(f, "details")) & "</span></div>")
                    nc += 1
                End If
            Next
            If nc >= 2 Then stats = "<section><div class='wrap'><div class='figs'>" & sc.ToString() & "</div></div></section>"
        End If
        Dim strip2 As String = ""
        If words.Count >= 1 Then
            Dim mh As New StringBuilder()
            Dim mreps As Integer = Math.Max(1, CInt(Math.Ceiling(6.0 / words.Count)))
            For rp As Integer = 1 To mreps
                For Each wd As String In words
                    mh.Append("<span>" & H(wd.Replace("*", "")) & "</span>")
                Next
            Next
            strip2 = "<div class='mq'><div>" & mh.ToString() & mh.ToString() & "</div></div><div class='mq r'><div>" & mh.ToString() & mh.ToString() & "</div></div>"
        End If
        Dim hshow As String = ""
        If heroSrc <> "" Then hshow = "<div class='hshow'" & BgStyle(heroSrc) & "></div>"

        Dim page As String = ShowTemplate(kind)
        page = page.Replace("[[TITLE]]", H(title)).Replace("[[DESC]]", H(Db.Col(row, "description"))).Replace("[[FONTS]]", EdFonts()).
            Replace("[[A2]]", eA2).Replace("[[A]]", eA).Replace("[[BGA]]", eBga).Replace("[[BG]]", eBg).
            Replace("[[INK]]", eInk).Replace("[[MUT]]", eMut).Replace("[[LN]]", eLn).Replace("[[CARDBG]]", eCard).Replace("[[ON]]", eOn).
            Replace("[[NAME]]", H(siteName)).Replace("[[NAV]]", nav.ToString()).Replace("[[PILL]]", pill).Replace("[[H1]]", EdEm(tagline, True)).
            Replace("[[LEAD]]", H(lead)).Replace("[[CTAHREF]]", H(cta)).Replace("[[CTATEXT]]", H(EdLabel(row))).
            Replace("[[SECHREF]]", secHref).Replace("[[SECTEXT]]", secText).Replace("[[PROOF]]", proof).
            Replace("[[HMCLS]]", If(heroSrc = "", " ph", "")).Replace("[[HMSTYLE]]", BgStyle(heroSrc)).Replace("[[STRIP]]", strip).
            Replace("[[YEAR]]", DateTime.Now.Year.ToString()).Replace("[[FOOT]]", H(foot))
        ' these two hold other markup, so they go in last
        page = page.Replace("[[BASECSS]]", ShowBaseCss()).Replace("[[GLS]]", eGls).Replace("[[N]]", ringN.ToString()).Replace("[[R]]", ringR.ToString()).
            Replace("[[RING]]", ring.ToString()).Replace("[[CUBE]]", cube.ToString()).Replace("[[HZ]]", hz).Replace("[[STATS]]", stats).
            Replace("[[STRIP2]]", strip2).Replace("[[HSHOW]]", hshow).Replace("[[ORBSTYLE]]", BgStyle(heroSrc))
        page = page.Replace("[[CARD]]", card).Replace("[[SECTIONS]]", secs.ToString())
        File.WriteAllText(Path.Combine(folder, "index.html"), page, New UTF8Encoding(False))
        WriteExtraPages(row, siteName, folder, pages, eA, False)
    End Sub

End Module
