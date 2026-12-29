Public Class ExtrasForm
    Inherits Form

    Private siteId As Integer
    Private itemId As Integer = 0
    Private loading As Boolean = False
    Private dgv As DataGridView
    Private cboKind As ComboBox
    Private lblHint As Label
    Private txtTitle, txtDetails, txtImage, txtLink As Guna2TextBox
    Private nudOrder As Guna2NumericUpDown

    Private ReadOnly KindNames() As String = {"Collections / Services", "Story features", "Lookbook / Gallery / Work", "Scrolling highlights", "Social links", "WhatsApp perks", "Scroll scenes (cinematic hero)"}
    Private ReadOnly KindKeys() As String = {"collection", "feature", "lookbook", "highlight", "social", "perk", "scene"}
    Private ReadOnly Hints() As String = {
        "Collection cards. Title = card name. Image = picture. Link = product category to open when clicked (for example Fashion).",
        "Story features, shown next to your story. Title = short heading. Details = one line of text.",
        "Lookbook tiles. Title = look name (for example Garden Party). Details and Image are optional.",
        "Words that scroll across the page (for example Handcrafted Leather). Only Title is used.",
        "Social links in the footer. Title = name (for example Instagram). Link = full web address.",
        "Bullet points in the WhatsApp box (for example Price confirmations). Only Title is used.",
        "Cinematic scroll scenes (hero effect Scroll Sequence). Title = big words over the scene, Details = small line. Image = video, folder of frames or picture. Order = sequence. Put ffmpeg.exe beside the app for smooth auto frames."}

    Public Sub New(id As Integer, siteName As String)
        siteId = id
        Me.Text = "Sections of: " & siteName
        UI.StyleForm(Me, "Collections, scroll scenes, highlights, social links and more")
        Me.ClientSize = New Size(780, 490)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        UI.AddLabel(Me, "Section:", 15, 15, 100)
        cboKind = New Guna2ComboBox()
        cboKind.ItemHeight = 22
        DirectCast(cboKind, Guna2ComboBox).BorderRadius = 6
        cboKind.Left = 120
        cboKind.Top = 12
        cboKind.Width = 250
        cboKind.DropDownStyle = ComboBoxStyle.DropDownList
        cboKind.Items.AddRange(KindNames)
        Me.Controls.Add(cboKind)

        lblHint = UI.AddLabel(Me, "", 15, 42, 750)
        lblHint.Height = 34

        dgv = UI.NewGrid(Me, 10, 80, 760, 160)

        txtTitle = UI.AddField(Me, "Title:", 255, False, 120, 400)
        txtDetails = UI.AddField(Me, "Details:", 285, False, 120, 630)
        txtImage = UI.AddField(Me, "Image:", 315, False, 120, 410)
        UI.AddButton(Me, "Browse...", 540, 312, 100, AddressOf OnBrowse)
        UI.AddButton(Me, "Folder...", 650, 312, 100, AddressOf OnBrowseFolder)
        txtLink = UI.AddField(Me, "Link:", 345, False, 120, 630)
        UI.AddLabel(Me, "Order:", 15, 378, 100)
        nudOrder = New Guna2NumericUpDown()
        nudOrder.BorderRadius = 6
        nudOrder.Height = 28
        nudOrder.Left = 120
        nudOrder.Top = 375
        nudOrder.Width = 80
        nudOrder.Minimum = 0
        nudOrder.Maximum = 9999
        Me.Controls.Add(nudOrder)

        UI.AddButton(Me, "New Item", 15, 440, 110, AddressOf OnNew)
        UI.AddButton(Me, "Save Item", 130, 440, 110, AddressOf OnSave)
        UI.AddButton(Me, "Delete Item", 245, 440, 110, AddressOf OnDelete)
        Dim c As Guna2Button = UI.AddButton(Me, "Close", 660, 440, 100, AddressOf OnClose)
        Me.CancelButton = c

        AddHandler dgv.SelectionChanged, AddressOf OnRowSelected
        cboKind.SelectedIndex = 0
        AddHandler cboKind.SelectedIndexChanged, AddressOf OnKindChanged
        ShowKind()
    End Sub

    Private Function CurrentKind() As String
        Return KindKeys(cboKind.SelectedIndex)
    End Function

    Private Sub ShowKind()
        lblHint.Text = Hints(cboKind.SelectedIndex)
        OnNew(Nothing, Nothing)
        LoadItems(0)
    End Sub

    Private Sub OnKindChanged(sender As Object, e As EventArgs)
        ShowKind()
    End Sub

    Private Sub LoadItems(selectId As Integer)
        loading = True
        Try
            dgv.DataSource = Db.GetTable("SELECT id, title AS `Title`, details AS `Details`, link AS `Link`, sort_order AS `Order`, image FROM site_items WHERE website_id=@w AND kind=@k ORDER BY sort_order, id", "@w", siteId, "@k", CurrentKind())
            dgv.Columns("image").Visible = False
            dgv.Columns("id").Visible = False
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
        loading = False

        If selectId <> 0 Then
            For Each r As DataGridViewRow In dgv.Rows
                Dim rid As Integer = 0
                Integer.TryParse(Convert.ToString(r.Cells("id").Value), rid)
                If rid = selectId Then
                    dgv.ClearSelection()
                    r.Selected = True
                    dgv.CurrentCell = r.Cells("Title")
                    Exit For
                End If
            Next
        End If
        OnRowSelected(Nothing, Nothing)
    End Sub

    Private Function Cv(columnName As String) As String
        Dim v As Object = dgv.CurrentRow.Cells(columnName).Value
        If v Is Nothing OrElse IsDBNull(v) Then Return ""
        Return v.ToString()
    End Function

    Private Sub OnRowSelected(sender As Object, e As EventArgs)
        If loading Then Return
        If dgv.CurrentRow Is Nothing OrElse Not dgv.CurrentRow.Selected Then Return
        Dim idv As Integer = 0
        Integer.TryParse(Cv("id"), idv)
        If idv = 0 Then Return
        itemId = idv
        txtTitle.Text = Cv("Title")
        txtDetails.Text = Cv("Details")
        txtImage.Text = Cv("image")
        txtLink.Text = Cv("Link")
        Dim o As Integer = 0
        Integer.TryParse(Cv("Order"), o)
        nudOrder.Value = Math.Max(0, Math.Min(9999, o))
    End Sub

    Private Sub OnBrowse(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Pictures and videos|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.mp4;*.webm;*.mov;*.m4v|All files|*.*"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then txtImage.Text = Media.Import(dlg.FileName)
        End Using
    End Sub

    Private Sub OnBrowseFolder(sender As Object, e As EventArgs)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Pick a folder of numbered pictures (frame001.jpg, frame002.jpg ...)"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then txtImage.Text = Media.Import(dlg.SelectedPath)
        End Using
    End Sub

    Private Sub OnNew(sender As Object, e As EventArgs)
        itemId = 0
        If dgv IsNot Nothing Then dgv.ClearSelection()
        txtTitle.Clear()
        txtDetails.Clear()
        txtImage.Clear()
        txtLink.Clear()
        nudOrder.Value = 0
        txtTitle.Focus()
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        If txtTitle.Text.Trim() = "" Then
            UI.ShowError("Title is required.")
            Return
        End If
        Try
            Dim keep As Integer = itemId
            If itemId = 0 Then
                keep = CInt(Db.Execute("INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES (@w, @k, @t, @d, @i, @l, @o)",
                    "@w", siteId, "@k", CurrentKind(), "@t", txtTitle.Text.Trim(), "@d", txtDetails.Text.Trim(),
                    "@i", txtImage.Text.Trim(), "@l", txtLink.Text.Trim(), "@o", CInt(nudOrder.Value)))
            Else
                Db.Execute("UPDATE site_items SET title=@t, details=@d, image=@i, link=@l, sort_order=@o WHERE id=@id",
                    "@t", txtTitle.Text.Trim(), "@d", txtDetails.Text.Trim(), "@i", txtImage.Text.Trim(),
                    "@l", txtLink.Text.Trim(), "@o", CInt(nudOrder.Value), "@id", itemId)
            End If
            LoadItems(keep)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnDelete(sender As Object, e As EventArgs)
        If itemId = 0 Then
            UI.ShowInfo("Select an item first.")
            Return
        End If
        If Not UI.Confirm("Delete this item?") Then Return
        Try
            Db.Execute("DELETE FROM site_items WHERE id=@id", "@id", itemId)
            itemId = 0
            LoadItems(0)
            If dgv.Rows.Count = 0 Then OnNew(Nothing, Nothing)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnClose(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class
