Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Security.Cryptography

' Member logins for generated sites. Private text is encrypted per member (PBKDF2-SHA256 + AES + HMAC),
' so it cannot be read from the page source. Plain passwords are never stored.
Public Module Portal

    Public Sub EnsureTables()
        Db.Execute("CREATE TABLE IF NOT EXISTS site_members (id INT AUTO_INCREMENT PRIMARY KEY, website_id INT NOT NULL, username VARCHAR(60) NOT NULL, " &
                   "full_name VARCHAR(100), role VARCHAR(40), salt VARCHAR(32), pwkey VARCHAR(128), UNIQUE KEY (website_id, username), " &
                   "FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE) ENGINE=InnoDB")
        Db.Execute("CREATE TABLE IF NOT EXISTS site_posts (id INT AUTO_INCREMENT PRIMARY KEY, website_id INT NOT NULL, title VARCHAR(150) NOT NULL, " &
                   "audience VARCHAR(40), body TEXT, FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE) ENGINE=InnoDB")
    End Sub

    Private Function RandomBytes(n As Integer) As Byte()
        Dim b(n - 1) As Byte
        Using r As New RNGCryptoServiceProvider()
            r.GetBytes(b)
        End Using
        Return b
    End Function

    Public Function NewSalt() As String
        Return Convert.ToBase64String(RandomBytes(16))
    End Function

    ' PBKDF2-SHA256, 150000 rounds, 64 bytes (.NET 4.5 only has the SHA1 version built in)
    Public Function DeriveKey(password As String, salt As String) As String
        Dim result(63) As Byte
        Dim s() As Byte = Convert.FromBase64String(salt)
        Using mac As New HMACSHA256(Encoding.UTF8.GetBytes(password))
            For block As Integer = 1 To 2
                Dim first(s.Length + 3) As Byte
                Array.Copy(s, first, s.Length)
                first(s.Length + 3) = CByte(block)
                Dim u() As Byte = mac.ComputeHash(first)
                Dim t() As Byte = DirectCast(u.Clone(), Byte())
                For i As Integer = 2 To 150000
                    u = mac.ComputeHash(u)
                    For j As Integer = 0 To 31
                        t(j) = t(j) Xor u(j)
                    Next
                Next
                Array.Copy(t, 0, result, (block - 1) * 32, 32)
            Next
        End Using
        Return Convert.ToBase64String(result)
    End Function

    Private Function Enc(s As String) As String
        Return WebUtility.HtmlEncode(s)
    End Function

    Private Function UserId(name As String) As String
        Using sha As SHA256 = SHA256.Create()
            Return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(name.Trim().ToLowerInvariant())))
        End Using
    End Function

    Private Function Seal(m As DataRow, html As String) As String
        Dim key() As Byte = Convert.FromBase64String(Db.Col(m, "pwkey"))
        Dim encKey(31) As Byte, macKey(31) As Byte
        Array.Copy(key, 0, encKey, 0, 32)
        Array.Copy(key, 32, macKey, 0, 32)
        Dim iv() As Byte = RandomBytes(16)
        Dim data() As Byte = Encoding.UTF8.GetBytes(html)
        Dim cipher() As Byte
        Using aesAlg As Aes = Aes.Create()
            Using tr As ICryptoTransform = aesAlg.CreateEncryptor(encKey, iv)
                cipher = tr.TransformFinalBlock(data, 0, data.Length)
            End Using
        End Using
        Dim all(15 + cipher.Length) As Byte
        Array.Copy(iv, all, 16)
        Array.Copy(cipher, 0, all, 16, cipher.Length)
        Using mac As New HMACSHA256(macKey)
            Return """" & UserId(Db.Col(m, "username")) & """:{""s"":""" & Db.Col(m, "salt") & """,""d"":""" &
                Convert.ToBase64String(all) & """,""m"":""" & Convert.ToBase64String(mac.ComputeHash(all)) & """}"
        End Using
    End Function

    ' Runs after every Generate: nicer styling on all pages, plus the login page when the site has members
    Public Sub Apply(siteId As Integer, folder As String)
        EnsureTables()
        Dim site As DataRow = Db.GetTable("SELECT site_name, theme FROM websites WHERE id=@id", "@id", siteId).Rows(0)
        Dim accent As String = SiteGenerator.ThemeAccent(Db.Col(site, "theme"))
        If accent = "" Then accent = "#4f46e5"
        Dim members As DataTable = Db.GetTable("SELECT * FROM site_members WHERE website_id=@id", "@id", siteId)
        Dim posts As DataTable = Db.GetTable("SELECT title, audience, body FROM site_posts WHERE website_id=@id ORDER BY id DESC", "@id", siteId)
        Dim login As String = Path.Combine(folder, "members.html")
        If File.Exists(login) Then File.Delete(login)

        Dim css As String = "<style id='ws-polish'>body,h1,h2,h3{font-family:'Segoe UI',system-ui,Roboto,Arial,sans-serif}" &
            "h1,h2{font-weight:700;letter-spacing:-.5px}header{box-shadow:0 4px 24px rgba(0,0,0,.18)}" &
            ".btn,.cta{border-radius:30px;box-shadow:0 6px 18px rgba(0,0,0,.18)}.btn:hover,.cta:hover{filter:brightness(1.1)}" &
            ".card,.box,.coll,.look a{border-radius:18px;overflow:hidden;box-shadow:0 10px 30px rgba(0,0,0,.12)}" &
            "body>main{background:rgba(127,127,127,.07);padding:28px;border-radius:18px}</style>"
        For Each f As String In Directory.GetFiles(folder, "*.html")
            Dim page As String = File.ReadAllText(f)
            If page.Contains("ws-polish") Then Continue For
            page = page.Replace("</head>", css & "</head>")
            If members.Rows.Count > 0 Then
                If page.Contains("</nav>") Then
                    page = page.Replace("</nav>", "<a href='members.html'>Login</a></nav>")
                Else
                    page = page.Replace("</body>", "<a href='members.html' style='position:fixed;left:16px;bottom:16px;background:" & accent & ";color:#fff;padding:12px 22px;border-radius:30px;text-decoration:none'>Login</a></body>")
                End If
            End If
            File.WriteAllText(f, page, New UTF8Encoding(False))
        Next
        If members.Rows.Count = 0 Then Return

        Dim records As New List(Of String)
        For Each m As DataRow In members.Rows
            Dim who As String = Db.Col(m, "full_name")
            If who = "" Then who = Db.Col(m, "username")
            Dim html As New StringBuilder("<h2>Welcome, " & Enc(who) & "</h2><p class='role'>" & Enc(Db.Col(m, "role")) & "</p>")
            For Each p As DataRow In posts.Rows
                Dim aud As String = Db.Col(p, "audience")
                If aud = "Everyone" OrElse String.Equals(aud, Db.Col(m, "role"), StringComparison.OrdinalIgnoreCase) Then
                    html.Append("<article><h3>" & Enc(Db.Col(p, "title")) & "</h3><p>" & Enc(Db.Col(p, "body")).Replace(vbCrLf, "<br>") & "</p></article>")
                End If
            Next
            records.Add(Seal(m, html.ToString()))
        Next
        Dim tpl As String = LoginPage.Replace("{A}", accent).Replace("{SITE}", Enc(Db.Col(site, "site_name")))
        File.WriteAllText(login, tpl.Replace("{DATA}", "{" & String.Join(",", records.ToArray()) & "}"), New UTF8Encoding(False))
    End Sub

    Private ReadOnly LoginPage As String = String.Join(vbLf, New String() {
        "<!DOCTYPE html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>Login - {SITE}</title>",
        "<style>*{box-sizing:border-box}body{margin:0;min-height:100vh;display:flex;align-items:center;justify-content:center;padding:20px;font-family:'Segoe UI',system-ui,sans-serif;background:linear-gradient(135deg,#0f172a,{A})}",
        "main{background:#fff;color:#0f172a;width:100%;max-width:420px;padding:36px;border-radius:22px;box-shadow:0 30px 70px rgba(0,0,0,.35)}main.open{max-width:760px}",
        "input,button{width:100%;padding:13px;margin-top:12px;border-radius:12px;border:1px solid #cbd5e1;font:inherit}button{background:{A};color:#fff;border:0;cursor:pointer;font-weight:700}",
        "article{border-left:4px solid {A};background:#f8fafc;padding:4px 18px;border-radius:10px;margin:14px 0}a{color:{A}}.role{color:#64748b}[hidden]{display:none}</style></head><body><main id='box'>",
        "<div id='form'><h1>{SITE}</h1><p class='role'>Sign in to your account</p><input id='u' placeholder='Username' autocomplete='username'>",
        "<input id='p' type='password' placeholder='Password' autocomplete='current-password'><button id='go'>Sign in</button><p id='msg' role='alert'></p></div>",
        "<div id='area' hidden></div><button id='out' hidden>Log out</button><p><a href='index.html'>&larr; Back to website</a></p></main><script>",
        "var D={DATA},E=new TextEncoder();function $(i){return document.getElementById(i)}",
        "function b(s){return Uint8Array.from(atob(s),function(c){return c.charCodeAt(0)})}",
        "async function login(){try{$('msg').textContent='Checking...';",
        "var h=await crypto.subtle.digest('SHA-256',E.encode($('u').value.trim().toLowerCase()));var r=D[btoa(String.fromCharCode.apply(null,new Uint8Array(h)))];if(!r)throw 0;",
        "var k=await crypto.subtle.importKey('raw',E.encode($('p').value),'PBKDF2',false,['deriveBits']);",
        "var x=await crypto.subtle.deriveBits({name:'PBKDF2',hash:'SHA-256',salt:b(r.s),iterations:150000},k,512);",
        "var mk=await crypto.subtle.importKey('raw',x.slice(32),{name:'HMAC',hash:'SHA-256'},false,['verify']);var d=b(r.d);",
        "if(!await crypto.subtle.verify('HMAC',mk,b(r.m),d))throw 0;",
        "var ak=await crypto.subtle.importKey('raw',x.slice(0,32),'AES-CBC',false,['decrypt']);",
        "var t=await crypto.subtle.decrypt({name:'AES-CBC',iv:d.slice(0,16)},ak,d.slice(16));",
        "$('area').innerHTML=new TextDecoder().decode(t);$('form').hidden=true;$('area').hidden=false;$('out').hidden=false;$('box').className='open'",
        "}catch(e){$('msg').textContent='Wrong username or password.'}}",
        "$('go').onclick=login;$('p').onkeydown=function(e){if(e.key==='Enter')login()};$('out').onclick=function(){location.reload()};",
        "</script></body></html>"})
End Module

Public Class MembersForm
    Inherits Form

    Private siteId As Integer
    Private gm, gp As DataGridView
    Private tUser, tFull, tPass, tTitle, tBody As Guna2TextBox
    Private cRole, cAud As ComboBox

    Public Sub New(id As Integer, siteName As String)
        siteId = id
        Me.Text = "Members of: " & siteName
        UI.StyleForm(Me, "Usernames, passwords, roles and private pages")
        Me.ClientSize = New Size(720, 500)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Dim tabs As New TabControl()
        tabs.SetBounds(10, 10, 700, 480)
        Dim a As New TabPage("Logins")
        Dim p As New TabPage("Private pages")
        tabs.TabPages.Add(a)
        tabs.TabPages.Add(p)
        Me.Controls.Add(tabs)

        gm = UI.NewGrid(a, 10, 10, 670, 210)
        tUser = UI.AddField(a, "Username:", 235, False, 130, 250)
        tFull = UI.AddField(a, "Full name:", 270, False, 130, 250)
        cRole = RoleBox(a, "Role:", 305)
        tPass = UI.AddField(a, "Password:", 340, True, 130, 250)
        UI.AddLabel(a, "8+ characters. Leave empty to keep the old one.", 395, 343, 290)
        UI.AddButton(a, "Save login", 130, 385, 120, AddressOf SaveMember)
        UI.AddButton(a, "Delete", 260, 385, 100, AddressOf DeleteMember)

        gp = UI.NewGrid(p, 10, 10, 670, 160)
        tTitle = UI.AddField(p, "Title:", 185, False, 130, 450)
        cAud = RoleBox(p, "Who can see it:", 220)
        cAud.Items.Insert(0, "Everyone")
        cAud.Text = "Everyone"
        tBody = UI.AddField(p, "Text:", 255, False, 130, 550)
        tBody.Multiline = True
        tBody.Height = 120
        UI.AddButton(p, "Save page", 130, 385, 120, AddressOf SavePost)
        UI.AddButton(p, "Delete", 260, 385, 100, AddressOf DeletePost)

        AddHandler gm.CellClick, Sub(s As Object, e As DataGridViewCellEventArgs)
                                     If e.RowIndex < 0 Then Return
                                     Dim r = gm.Rows(e.RowIndex)
                                     tUser.Text = Convert.ToString(r.Cells("username").Value)
                                     tFull.Text = Convert.ToString(r.Cells("full_name").Value)
                                     cRole.Text = Convert.ToString(r.Cells("role").Value)
                                     tPass.Clear()
                                 End Sub
        AddHandler gp.CellClick, Sub(s As Object, e As DataGridViewCellEventArgs)
                                     If e.RowIndex < 0 Then Return
                                     Dim r = gp.Rows(e.RowIndex)
                                     tTitle.Text = Convert.ToString(r.Cells("title").Value)
                                     cAud.Text = Convert.ToString(r.Cells("audience").Value)
                                     tBody.Text = Convert.ToString(r.Cells("body").Value)
                                 End Sub
        AddHandler Me.Load, Sub(s As Object, e As EventArgs) Reload()
    End Sub

    Private Function RoleBox(parent As Control, caption As String, top As Integer) As ComboBox
        UI.AddLabel(parent, caption, 15, top + 3, 110)
        Dim c As New ComboBox()
        c.SetBounds(130, top, 250, 24)
        c.Items.AddRange(New Object() {"Student", "Teacher", "Parent", "Patient", "Doctor", "Nurse", "Staff", "Member", "Client"})
        parent.Controls.Add(c)
        Return c
    End Function

    Private Sub Reload()
        Try
            Portal.EnsureTables()
            gm.DataSource = Db.GetTable("SELECT id, username, full_name, role FROM site_members WHERE website_id=@w ORDER BY username", "@w", siteId)
            gp.DataSource = Db.GetTable("SELECT id, title, audience, body FROM site_posts WHERE website_id=@w ORDER BY id DESC", "@w", siteId)
            gm.Columns("id").Visible = False
            gp.Columns("id").Visible = False
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub SaveMember(sender As Object, e As EventArgs)
        Try
            Dim user As String = tUser.Text.Trim()
            Dim found As Integer = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM site_members WHERE website_id=@w AND username=@u", "@w", siteId, "@u", user))
            If user = "" OrElse ((found = 0 OrElse tPass.Text <> "") AndAlso tPass.Text.Length < 8) Then
                UI.ShowError("Enter a username and a password of at least 8 characters.")
                Return
            End If
            If found = 0 Then Db.Execute("INSERT INTO site_members (website_id, username) VALUES (@w, @u)", "@w", siteId, "@u", user)
            Db.Execute("UPDATE site_members SET full_name=@f, role=@r WHERE website_id=@w AND username=@u", "@f", tFull.Text.Trim(), "@r", cRole.Text.Trim(), "@w", siteId, "@u", user)
            If tPass.Text <> "" Then
                Dim salt As String = Portal.NewSalt()
                Db.Execute("UPDATE site_members SET salt=@s, pwkey=@k WHERE website_id=@w AND username=@u", "@s", salt, "@k", Portal.DeriveKey(tPass.Text, salt), "@w", siteId, "@u", user)
            End If
            tPass.Clear()
            Reload()
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub SavePost(sender As Object, e As EventArgs)
        If tTitle.Text.Trim() = "" Then Return
        Try
            Db.Execute("DELETE FROM site_posts WHERE website_id=@w AND title=@t AND audience=@a", "@w", siteId, "@t", tTitle.Text.Trim(), "@a", cAud.Text.Trim())
            Db.Execute("INSERT INTO site_posts (website_id, title, audience, body) VALUES (@w, @t, @a, @b)", "@w", siteId, "@t", tTitle.Text.Trim(), "@a", cAud.Text.Trim(), "@b", tBody.Text)
            Reload()
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub DeleteMember(sender As Object, e As EventArgs)
        DeleteRow(gm, "DELETE FROM site_members WHERE id=@id")
    End Sub

    Private Sub DeletePost(sender As Object, e As EventArgs)
        DeleteRow(gp, "DELETE FROM site_posts WHERE id=@id")
    End Sub

    Private Sub DeleteRow(g As DataGridView, sql As String)
        If g.CurrentRow Is Nothing OrElse Not UI.Confirm("Delete the selected row?") Then Return
        Try
            Db.Execute(sql, "@id", g.CurrentRow.Cells("id").Value)
            Reload()
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub
End Class
