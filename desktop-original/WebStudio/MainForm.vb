Imports System.IO

Public Class MainForm
    Inherits Form

    Private dgv As DataGridView
    Private dv As DataView
    Private txtSearch As Guna2TextBox
    Private lblCount As Label
    Private lblSites As Label
    Private lblProducts As Label
    Private lblPages As Label
    Private lblMotion As Label
    Private pnlSide As Panel
    Private pnlUser As Panel
    Private btnSettings As Guna2Button
    Private btnPassword As Guna2Button
    Private btnLogout As Guna2Button
    Private totalSites As Integer = 0
    Public LoggedOut As Boolean = False

    Public Sub New()
        Me.Text = "Web Studio - Website Manager"
        Me.ClientSize = New Size(1180, 690)
        Me.MinimumSize = New Size(1000, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = UI.AppBack
        Me.Font = New Font("Segoe UI", 9.0F)

        ' ----- main content area (fill) -----
        Dim pnlContent As New Panel()
        pnlContent.Dock = DockStyle.Fill
        pnlContent.BackColor = UI.AppBack
        Me.Controls.Add(pnlContent)

        Dim pnlGrid As New Panel()
        pnlGrid.Dock = DockStyle.Fill
        pnlGrid.Padding = New Padding(28, 0, 28, 18)
        pnlContent.Controls.Add(pnlGrid)

        Dim pnlTop As New Panel()
        pnlTop.Dock = DockStyle.Top
        pnlTop.Height = 252
        pnlContent.Controls.Add(pnlTop)

        Dim title As New Label()
        title.Text = "Websites"
        title.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        title.ForeColor = UI.TextDark
        title.SetBounds(26, 18, 400, 40)
        pnlTop.Controls.Add(title)

        Dim subt As New Label()
        subt.Text = "Create, edit, generate and host your websites."
        subt.ForeColor = UI.TextMuted
        subt.SetBounds(30, 60, 500, 20)
        pnlTop.Controls.Add(subt)

        lblSites = MakeCard(pnlTop, "WEBSITES", 28)
        lblProducts = MakeCard(pnlTop, "PRODUCTS AND ITEMS", 250)
        lblPages = MakeCard(pnlTop, "EXTRA PAGES", 472)
        lblMotion = MakeCard(pnlTop, "3D / CINEMATIC SITES", 694)

        Dim sl As New Label()
        sl.Text = "SEARCH"
        sl.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        sl.ForeColor = UI.TextMuted
        sl.SetBounds(30, 190, 80, 16)
        pnlTop.Controls.Add(sl)

        txtSearch = UI.NewText()
        txtSearch.Font = New Font("Segoe UI", 10.0F)
        txtSearch.SetBounds(30, 210, 300, 30)
        AddHandler txtSearch.TextChanged, AddressOf OnSearch
        pnlTop.Controls.Add(txtSearch)

        lblCount = New Label()
        lblCount.ForeColor = UI.TextMuted
        lblCount.TextAlign = ContentAlignment.MiddleLeft
        lblCount.SetBounds(346, 212, 300, 26)
        pnlTop.Controls.Add(lblCount)

        dgv = UI.NewGrid(pnlGrid, 0, 0, 100, 100)
        dgv.Dock = DockStyle.Fill
        AddHandler dgv.CellDoubleClick, AddressOf OnEdit
        AddHandler dgv.CellMouseDown, AddressOf OnCellMouseDown
        dgv.ContextMenuStrip = BuildMenu()

        ' ----- left sidebar -----
        pnlSide = New Panel()
        pnlSide.Dock = DockStyle.Left
        pnlSide.Width = 220
        pnlSide.BackColor = UI.Navy
        Me.Controls.Add(pnlSide)
        BuildSidebar()

        ' ----- status bar -----
        Dim pnlStatus As New Panel()
        pnlStatus.Dock = DockStyle.Bottom
        pnlStatus.Height = 26
        pnlStatus.BackColor = Color.White
        Me.Controls.Add(pnlStatus)

        Dim st As New Label()
        st.Text = "  Connected to " & Db.Server & ":" & Db.Port & " / " & Db.Database
        st.ForeColor = UI.Good
        st.Dock = DockStyle.Left
        st.AutoSize = False
        st.Width = 420
        st.TextAlign = ContentAlignment.MiddleLeft
        pnlStatus.Controls.Add(st)

        Dim su As New Label()
        su.Text = "Signed in as " & Db.CurrentUser & "  "
        su.ForeColor = UI.TextMuted
        su.Dock = DockStyle.Right
        su.AutoSize = False
        su.Width = 260
        su.TextAlign = ContentAlignment.MiddleRight
        pnlStatus.Controls.Add(su)

        RefreshGrid()
    End Sub

    ' ---------- layout helpers ----------
    Private Function MakeCard(parent As Control, caption As String, x As Integer) As Label
        Dim p As New Guna2Panel()
        p.FillColor = Color.White
        p.BorderRadius = 10
        p.BorderThickness = 1
        p.BorderColor = UI.Line
        p.SetBounds(x, 94, 210, 86)
        parent.Controls.Add(p)

        Dim t As New Label()
        t.Text = caption
        t.BackColor = Color.White
        t.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        t.ForeColor = UI.TextMuted
        t.SetBounds(18, 14, 176, 16)
        p.Controls.Add(t)

        Dim v As New Label()
        v.Text = "0"
        v.BackColor = Color.White
        v.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        v.ForeColor = UI.TextDark
        v.SetBounds(16, 34, 176, 40)
        p.Controls.Add(v)
        Return v
    End Function

    Private Function AddNav(parent As Control, caption As String, y As Integer, primary As Boolean, handler As EventHandler) As Guna2Button
        Dim b As New Guna2Button()
        b.Text = caption
        b.SetBounds(12, y, 196, 30)
        b.TextAlign = HorizontalAlignment.Left
        b.TextOffset = New Point(8, 0)
        b.BorderRadius = 6
        b.Font = New Font("Segoe UI", 9.0F)
        b.Cursor = Cursors.Hand
        b.FillColor = If(primary, UI.Accent, UI.Navy)
        b.ForeColor = If(primary, UI.AccentText, Color.FromArgb(209, 213, 219))
        b.HoverState.FillColor = If(primary, UI.AccentDark, UI.Slate)
        AddHandler b.Click, handler
        parent.Controls.Add(b)
        Return b
    End Function

    Private Sub AddCaption(parent As Control, caption As String, y As Integer)
        Dim l As New Label()
        l.Text = caption
        l.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        l.ForeColor = Color.FromArgb(100, 116, 139)
        l.SetBounds(24, y, 180, 16)
        parent.Controls.Add(l)
    End Sub

    Private Sub BuildSidebar()
        Dim logo As New Label()
        logo.Text = "W"
        logo.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        logo.ForeColor = Color.White
        logo.BackColor = UI.Accent
        logo.TextAlign = ContentAlignment.MiddleCenter
        logo.SetBounds(20, 20, 38, 38)
        pnlSide.Controls.Add(logo)

        Dim nm As New Label()
        nm.Text = "WEB STUDIO"
        nm.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        nm.ForeColor = Color.White
        nm.SetBounds(66, 20, 150, 22)
        pnlSide.Controls.Add(nm)

        Dim nm2 As New Label()
        nm2.Text = "Website Manager"
        nm2.ForeColor = Color.FromArgb(148, 163, 184)
        nm2.SetBounds(67, 42, 150, 18)
        pnlSide.Controls.Add(nm2)

        AddCaption(pnlSide, "SITE", 74)
        AddNav(pnlSide, "New Site", 92, True, AddressOf OnNew)
        AddNav(pnlSide, "Edit", 124, False, AddressOf OnEdit)
        AddNav(pnlSide, "Delete", 156, False, AddressOf OnDelete)

        AddCaption(pnlSide, "CONTENT", 192)
        AddNav(pnlSide, "Products", 210, False, AddressOf OnProducts)
        AddNav(pnlSide, "Sections", 242, False, AddressOf OnSections)
        AddNav(pnlSide, "Pages", 274, False, AddressOf OnPages)
        AddNav(pnlSide, "Members / Logins", 306, False, AddressOf OnMembers)

        AddCaption(pnlSide, "PUBLISH", 342)
        AddNav(pnlSide, "Generate", 360, False, AddressOf OnGenerate)
        AddNav(pnlSide, "Preview", 392, False, AddressOf OnPreview)
        AddNav(pnlSide, "Host Free", 424, False, AddressOf OnHost)
        AddNav(pnlSide, "Media Folder", 456, False, AddressOf OnMedia)

        pnlUser = New Panel()
        pnlUser.BackColor = UI.Slate
        pnlUser.Size = New Size(196, 44)
        pnlSide.Controls.Add(pnlUser)

        Dim av As New Label()
        av.Text = Db.CurrentUser.Substring(0, 1).ToUpper()
        av.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        av.ForeColor = Color.White
        av.BackColor = UI.Accent
        av.TextAlign = ContentAlignment.MiddleCenter
        av.SetBounds(8, 6, 32, 32)
        pnlUser.Controls.Add(av)

        Dim un As New Label()
        un.Text = Db.CurrentUser
        un.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        un.ForeColor = Color.White
        un.SetBounds(48, 5, 140, 18)
        pnlUser.Controls.Add(un)

        Dim ur As New Label()
        ur.Text = "Administrator"
        ur.ForeColor = Color.FromArgb(148, 163, 184)
        ur.SetBounds(48, 23, 140, 16)
        pnlUser.Controls.Add(ur)

        btnSettings = AddNav(pnlSide, "Settings", 0, False, AddressOf OnSettings)
        btnPassword = AddNav(pnlSide, "Change Password", 0, False, AddressOf OnPassword)
        btnLogout = AddNav(pnlSide, "Log Out", 0, False, AddressOf OnLogout)
        AddHandler pnlSide.Resize, AddressOf LayoutSide
        LayoutSide(Nothing, EventArgs.Empty)
    End Sub

    Private Sub LayoutSide(sender As Object, e As EventArgs)
        Dim h As Integer = pnlSide.Height
        pnlUser.Location = New Point(12, h - 56)
        btnLogout.Top = h - 98
        btnPassword.Top = h - 134
        btnSettings.Top = h - 170
    End Sub

    Private Function BuildMenu() As ContextMenuStrip
        Dim m As New ContextMenuStrip()
        m.Items.Add("Edit", Nothing, AddressOf OnEdit)
        m.Items.Add("Products", Nothing, AddressOf OnProducts)
        m.Items.Add("Sections", Nothing, AddressOf OnSections)
        m.Items.Add("-")
        m.Items.Add("Generate", Nothing, AddressOf OnGenerate)
        m.Items.Add("Preview", Nothing, AddressOf OnPreview)
        m.Items.Add("Host Free", Nothing, AddressOf OnHost)
        m.Items.Add("-")
        m.Items.Add("Delete", Nothing, AddressOf OnDelete)
        Return m
    End Function

    Private Sub OnCellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Right AndAlso e.RowIndex >= 0 Then
            dgv.ClearSelection()
            dgv.Rows(e.RowIndex).Selected = True
            dgv.CurrentCell = dgv.Rows(e.RowIndex).Cells("Site")
        End If
    End Sub

    ' ---------- data ----------
    Private Sub RefreshGrid()
        Media.ImportAll()
        Try
            Dim dt As DataTable = Db.GetTable("SELECT w.id, w.site_name AS `Site`, w.domain AS `Domain`, w.template AS `Template`, IF(w.theme LIKE 'mix:%', 'Mixed', w.theme) AS `Theme`, " &
                "IFNULL(w.motion_hero,'None') AS `Hero`, " &
                "(SELECT COUNT(*) FROM products p WHERE p.website_id = w.id) AS `Products`, " &
                "(SELECT COUNT(*) FROM pages g WHERE g.website_id = w.id) AS `Pages`, w.created_at AS `Created` " &
                "FROM websites w ORDER BY w.id DESC")
            totalSites = dt.Rows.Count
            dv = dt.DefaultView
            dgv.DataSource = dv
            dgv.Columns("id").Visible = False
            dgv.Columns("Created").DefaultCellStyle.Format = "dd MMM yyyy, HH:mm"
            dgv.Columns("Site").FillWeight = 22
            dgv.Columns("Domain").FillWeight = 22
            dgv.Columns("Template").FillWeight = 11
            dgv.Columns("Theme").FillWeight = 10
            dgv.Columns("Hero").FillWeight = 14
            dgv.Columns("Products").FillWeight = 9
            dgv.Columns("Pages").FillWeight = 8
            dgv.Columns("Created").FillWeight = 17
            lblSites.Text = totalSites.ToString()
            lblProducts.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM products"))
            lblPages.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM pages"))
            lblMotion.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM websites WHERE motion_hero IS NOT NULL AND motion_hero <> 'None'"))
            ApplyFilter()
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnSearch(sender As Object, e As EventArgs)
        ApplyFilter()
    End Sub

    Private Sub ApplyFilter()
        If dv Is Nothing Then Return
        Dim s As String = txtSearch.Text.Trim()
        s = s.Replace("'", "''").Replace("[", "").Replace("]", "").Replace("*", "").Replace("%", "")
        If s = "" Then
            dv.RowFilter = ""
        Else
            dv.RowFilter = "Site LIKE '%" & s & "%' OR Domain LIKE '%" & s & "%' OR Template LIKE '%" & s & "%' OR Theme LIKE '%" & s & "%'"
        End If
        lblCount.Text = "Showing " & dv.Count & " of " & totalSites
    End Sub

    Private Function SelectedId() As Integer
        If dgv.CurrentRow Is Nothing Then
            UI.ShowInfo("Select a website first.")
            Return 0
        End If
        Return Convert.ToInt32(dgv.CurrentRow.Cells("id").Value)
    End Function

    Private Function SelectedName() As String
        Return Convert.ToString(dgv.CurrentRow.Cells("Site").Value)
    End Function

    Private Function SelectedTemplate() As String
        Return Convert.ToString(dgv.CurrentRow.Cells("Template").Value)
    End Function

    ' ---------- actions ----------
    Private Sub OnNew(sender As Object, e As EventArgs)
        Using f As New SiteEditorForm(0)
            If f.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then RefreshGrid()
        End Using
    End Sub

    Private Sub OnEdit(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Using f As New SiteEditorForm(id)
            If f.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then RefreshGrid()
        End Using
    End Sub

    Private Sub OnDelete(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        If Not UI.Confirm("Delete '" & SelectedName() & "' and all its pages?") Then Return
        Try
            Db.Execute("DELETE FROM websites WHERE id=@id", "@id", id)
            RefreshGrid()
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnSections(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        If Not SiteGenerator.IsStoreTemplate(SelectedTemplate()) Then
            UI.ShowInfo("Sections are used by the Shop, Restaurant, Portfolio, Business, Real Estate and Editorial templates." & vbCrLf & "Click Edit and choose one of those templates first.")
            Return
        End If
        Using f As New ExtrasForm(id, SelectedName())
            f.ShowDialog(Me)
        End Using
        RefreshGrid()
    End Sub

    Private Sub OnProducts(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        If Not SiteGenerator.IsStoreTemplate(SelectedTemplate()) Then
            UI.ShowInfo("Products are used by the Shop, Restaurant, Portfolio, Business, Real Estate and Editorial templates." & vbCrLf & "Click Edit and choose one of those templates first.")
            Return
        End If
        Using f As New ProductsForm(id, SelectedName())
            f.ShowDialog(Me)
        End Using
        RefreshGrid()
    End Sub

    Private Sub OnPages(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Using f As New PagesForm(id, SelectedName())
            f.ShowDialog(Me)
        End Using
        RefreshGrid()
    End Sub

    Private Sub OnMedia(sender As Object, e As EventArgs)
        Media.OpenLibrary()
    End Sub

    Private Sub OnGenerate(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim folder As String = SiteGenerator.Generate(id)
            Me.Cursor = Cursors.Default
            If UI.Confirm("Website generated in:" & vbCrLf & folder & vbCrLf & vbCrLf & "Open the folder?") Then
                Process.Start(folder)
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            UI.ShowError("Could not generate: " & ex.Message)
        End Try
    End Sub

    Private Sub OnPreview(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim folder As String = SiteGenerator.Generate(id)
            Me.Cursor = Cursors.Default
            Dim pf As New PreviewForm(id, SelectedName(), Path.Combine(folder, "index.html"))
            pf.Show(Me)
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            UI.ShowError("Could not preview: " & ex.Message)
        End Try
    End Sub

    Private Sub OnHost(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Using f As New HostForm(id, SelectedName())
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub OnMembers(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId()
        If id = 0 Then Return
        Using f As New MembersForm(id, SelectedName())
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub OnSettings(sender As Object, e As EventArgs)
        Using f As New SettingsForm()
            If f.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then RefreshGrid()
        End Using
    End Sub

    Private Sub OnPassword(sender As Object, e As EventArgs)
        Using f As New ChangePasswordForm()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub OnLogout(sender As Object, e As EventArgs)
        If Not UI.Confirm("Log out of Web Studio?") Then Return
        LoggedOut = True
        Me.Close()
    End Sub
End Class
