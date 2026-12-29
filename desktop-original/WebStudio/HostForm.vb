Imports System.ComponentModel
Imports System.IO

Public Class HostForm
    Inherits Form

    Private siteId As Integer
    Private siteName As String
    Private folder As String = ""
    Private txtName, txtToken As Guna2TextBox
    Private lblStatus As Label
    Private btnHost, btnOpen As Guna2Button
    Private worker As BackgroundWorker
    Private liveUrl As String = ""

    Public Sub New(id As Integer, name As String)
        siteId = id
        siteName = name
        Me.Text = "Host free online: " & name
        UI.StyleForm(Me, "Publish your website online for free")
        Me.ClientSize = New Size(640, 470)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        Dim intro As Label = UI.AddLabel(Me, "Put this website online for free. You get a free address like  yourname.netlify.app  (no payment, no card)." & vbCrLf &
            "A personal .com / .ug name is not free anywhere; if you buy one later you can connect it to the same site in Netlify.", 15, 12, 610)
        intro.Height = 52

        UI.AddLabel(Me, "Address name:", 15, 78, 100)
        txtName = UI.NewText()
        txtName.Left = 120
        txtName.Top = 75
        txtName.Width = 250
        Me.Controls.Add(txtName)
        UI.AddLabel(Me, ".netlify.app", 375, 78, 120)

        UI.AddLabel(Me, "Access token:", 15, 113, 100)
        txtToken = UI.NewText()
        txtToken.Left = 120
        txtToken.Top = 110
        txtToken.Width = 380
        txtToken.UseSystemPasswordChar = True
        Me.Controls.Add(txtToken)
        UI.AddButton(Me, "Get token (free)", 510, 107, 115, AddressOf OnGetToken)

        Dim steps As Label = UI.AddLabel(Me, "First time only: click Get token, make a free Netlify account, then New access token, and paste it above. It is saved on this computer.", 120, 145, 505)
        steps.Height = 34

        btnHost = UI.AddButton(Me, "Host my site now", 120, 190, 180, AddressOf OnHost)
        btnHost.Height = 36
        btnOpen = UI.AddButton(Me, "Open live site", 310, 190, 130, AddressOf OnOpenLive)
        btnOpen.Height = 36
        btnOpen.Enabled = False
        UI.AddButton(Me, "New address", 450, 190, 110, AddressOf OnNewAddress).Height = 36

        lblStatus = UI.AddLabel(Me, "", 120, 235, 505)
        lblStatus.Height = 60

        Dim gb As New GroupBox()
        gb.Text = "No token? Other free ways"
        gb.Left = 15
        gb.Top = 305
        gb.Width = 610
        gb.Height = 115
        Me.Controls.Add(gb)
        Dim hint As Label = UI.AddLabel(gb, "Open the site folder, then drag it onto Netlify Drop. GitHub Pages (username.github.io) and Cloudflare Pages (name.pages.dev) are free too.", 12, 22, 585)
        hint.Height = 34
        UI.AddButton(gb, "Open site folder", 12, 66, 140, AddressOf OnOpenFolder)
        UI.AddButton(gb, "Netlify Drop", 160, 66, 130, AddressOf OnDrop)
        UI.AddButton(gb, "GitHub Pages", 298, 66, 140, AddressOf OnGithub)
        UI.AddButton(gb, "Cloudflare Pages", 446, 66, 150, AddressOf OnCloudflare)

        Dim c As Guna2Button = UI.AddButton(Me, "Close", 525, 430, 100, AddressOf OnClose)
        Me.CancelButton = c

        worker = New BackgroundWorker()
        AddHandler worker.DoWork, AddressOf OnWork
        AddHandler worker.RunWorkerCompleted, AddressOf OnDone

        txtName.Text = Hosting.CleanSiteName(name)
        txtToken.Text = Db.NetlifyToken
        Try
            folder = SiteGenerator.SiteFolder(name)
            liveUrl = Hosting.SavedUrl(folder)
        Catch
        End Try
        If liveUrl <> "" Then
            lblStatus.Text = "Already online at: " & liveUrl & vbCrLf & "Click Host my site now to update it."
            btnOpen.Enabled = True
        End If
    End Sub

    Private Sub OnGetToken(sender As Object, e As EventArgs)
        Process.Start("https://app.netlify.com/user/applications#personal-access-tokens")
    End Sub

    Private Sub OnHost(sender As Object, e As EventArgs)
        If txtToken.Text.Trim() = "" Then
            UI.ShowError("Paste your Netlify access token first (click Get token).")
            Return
        End If
        Try
            Db.NetlifyToken = txtToken.Text.Trim()
            Db.SaveConfig()
            folder = SiteGenerator.Generate(siteId)
        Catch ex As Exception
            UI.ShowError("Could not generate the site: " & ex.Message)
            Return
        End Try
        btnHost.Enabled = False
        lblStatus.Text = "Uploading... this can take a minute for sites with videos or many pictures."
        worker.RunWorkerAsync(New String() {folder, txtToken.Text.Trim(), txtName.Text.Trim()})
    End Sub

    Private Sub OnWork(sender As Object, e As DoWorkEventArgs)
        Dim a() As String = CType(e.Argument, String())
        Dim url As String = ""
        Dim err As String = Hosting.Deploy(a(0), a(1), a(2), url)
        e.Result = New String() {err, url}
    End Sub

    Private Sub OnDone(sender As Object, e As RunWorkerCompletedEventArgs)
        btnHost.Enabled = True
        If e.Error IsNot Nothing Then
            lblStatus.Text = "Failed: " & e.Error.Message
            Return
        End If
        Dim r() As String = CType(e.Result, String())
        If r(0) <> "" Then
            lblStatus.Text = "Failed: " & r(0)
            Return
        End If
        liveUrl = r(1)
        btnOpen.Enabled = (liveUrl <> "")
        lblStatus.Text = "Your site is online:" & vbCrLf & liveUrl & vbCrLf & "(it can take a few seconds to appear)"
    End Sub

    Private Sub OnOpenLive(sender As Object, e As EventArgs)
        If liveUrl <> "" Then Process.Start(liveUrl)
    End Sub

    Private Sub OnNewAddress(sender As Object, e As EventArgs)
        If folder = "" Then Return
        If Not UI.Confirm("Forget the current online address and create a new one on the next upload?") Then Return
        Hosting.ForgetSite(folder)
        liveUrl = ""
        btnOpen.Enabled = False
        lblStatus.Text = "Type a new address name above, then click Host my site now."
    End Sub

    Private Sub OnOpenFolder(sender As Object, e As EventArgs)
        Try
            folder = SiteGenerator.Generate(siteId)
            Process.Start(folder)
        Catch ex As Exception
            UI.ShowError("Could not generate: " & ex.Message)
        End Try
    End Sub

    Private Sub OnDrop(sender As Object, e As EventArgs)
        Process.Start("https://app.netlify.com/drop")
    End Sub

    Private Sub OnGithub(sender As Object, e As EventArgs)
        Process.Start("https://pages.github.com")
    End Sub

    Private Sub OnCloudflare(sender As Object, e As EventArgs)
        Process.Start("https://pages.cloudflare.com")
    End Sub

    Private Sub OnClose(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class
