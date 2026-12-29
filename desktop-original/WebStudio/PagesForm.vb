Public Class PagesForm
    Inherits Form

    Private siteId As Integer
    Private pageId As Integer = 0
    Private dgv As DataGridView
    Private txtName, txtFile, txtContent As Guna2TextBox
    Private nudOrder As Guna2NumericUpDown
    Private loading As Boolean = False
    Private suppress As Boolean = False
    Private lastAuto As String = ""

    Public Sub New(id As Integer, siteName As String)
        siteId = id
        Me.Text = "Pages of: " & siteName
        UI.StyleForm(Me, "Extra pages for this website (shown in its menu)")
        Me.ClientSize = New Size(760, 540)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        dgv = UI.NewGrid(Me, 10, 10, 740, 170)

        txtName = UI.AddField(Me, "Page name:", 195, False, 120, 300)
        txtFile = UI.AddField(Me, "File name:", 225, False, 120, 300)
        UI.AddLabel(Me, "(e.g. about - .html is added automatically)", 430, 228, 300)

        UI.AddLabel(Me, "Order:", 15, 258, 100)
        nudOrder = New Guna2NumericUpDown()
        nudOrder.BorderRadius = 6
        nudOrder.Height = 28
        nudOrder.Left = 120
        nudOrder.Top = 255
        nudOrder.Width = 80
        nudOrder.Minimum = 0
        nudOrder.Maximum = 9999
        Me.Controls.Add(nudOrder)

        UI.AddLabel(Me, "Page content ('# ' = heading, '? Label | type' = form field). Type e.g. 'student registration' as the file name and it fills itself:", 15, 288, 735)
        txtContent = UI.NewText()
        txtContent.Left = 15
        txtContent.Top = 310
        txtContent.Width = 735
        txtContent.Height = 170
        txtContent.Multiline = True
        Me.Controls.Add(txtContent)

        UI.AddButton(Me, "New Page", 15, 495, 100, AddressOf OnNew)
        UI.AddButton(Me, "Save Page", 120, 495, 100, AddressOf OnSave)
        UI.AddButton(Me, "Delete Page", 225, 495, 100, AddressOf OnDelete)
        Dim c As Guna2Button = UI.AddButton(Me, "Close", 650, 495, 100, AddressOf OnClose)
        Me.CancelButton = c

        AddHandler dgv.SelectionChanged, AddressOf OnRowSelected
        AddHandler txtFile.Leave, AddressOf OnTitleLeft
        AddHandler txtName.Leave, AddressOf OnTitleLeft
        LoadPages(0)
    End Sub

    Private Sub LoadPages(selectId As Integer)
        loading = True
        Try
            dgv.DataSource = Db.GetTable("SELECT id, page_name AS `Page`, file_name AS `File`, sort_order AS `Order`, content FROM pages WHERE website_id=@w ORDER BY sort_order, id", "@w", siteId)
            dgv.Columns("content").Visible = False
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
                    dgv.CurrentCell = r.Cells("Page")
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

    ' When the file name / page name says what the page is (e.g. "student registration details"), fill the content with the ready-made form
    Private Sub OnTitleLeft(sender As Object, e As EventArgs)
        If suppress OrElse loading Then Return
        Dim cur As String = txtContent.Text
        If cur.Trim() <> "" AndAlso cur <> lastAuto Then Return   ' never overwrite text the user wrote
        Dim t As String = PageTemplates.Detect(txtFile.Text & " " & txtName.Text)
        If t = "" Then Return
        txtContent.Text = t
        lastAuto = txtContent.Text
    End Sub

    Private Sub OnRowSelected(sender As Object, e As EventArgs)
        If loading Then Return
        If dgv.CurrentRow Is Nothing OrElse Not dgv.CurrentRow.Selected Then Return
        Dim idv As Integer = 0
        Integer.TryParse(Cv("id"), idv)
        If idv = 0 Then Return
        pageId = idv
        suppress = True
        lastAuto = ""
        txtName.Text = Cv("Page")
        txtFile.Text = Cv("File")
        txtContent.Text = Cv("content")
        Dim o As Integer = 0
        Integer.TryParse(Cv("Order"), o)
        nudOrder.Value = Math.Max(0, Math.Min(9999, o))
        suppress = False
    End Sub

    Private Sub OnNew(sender As Object, e As EventArgs)
        pageId = 0
        lastAuto = ""
        dgv.ClearSelection()
        txtName.Clear()
        txtFile.Clear()
        txtContent.Clear()
        nudOrder.Value = 0
        txtName.Focus()
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        If txtName.Text.Trim() = "" Then
            UI.ShowError("Page name is required.")
            Return
        End If
        If txtContent.Text.Trim() = "" Then
            Dim auto As String = PageTemplates.Detect(txtFile.Text & " " & txtName.Text)
            If auto <> "" Then txtContent.Text = auto
        End If
        Try
            Dim keep As Integer = pageId
            If pageId = 0 Then
                keep = CInt(Db.Execute("INSERT INTO pages (website_id, page_name, file_name, content, sort_order) VALUES (@w, @n, @f, @c, @o)",
                    "@w", siteId, "@n", txtName.Text.Trim(), "@f", txtFile.Text.Trim(), "@c", txtContent.Text, "@o", CInt(nudOrder.Value)))
            Else
                Db.Execute("UPDATE pages SET page_name=@n, file_name=@f, content=@c, sort_order=@o WHERE id=@id",
                    "@n", txtName.Text.Trim(), "@f", txtFile.Text.Trim(), "@c", txtContent.Text, "@o", CInt(nudOrder.Value), "@id", pageId)
            End If
            LoadPages(keep)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnDelete(sender As Object, e As EventArgs)
        If pageId = 0 Then
            UI.ShowInfo("Select a page first.")
            Return
        End If
        If Not UI.Confirm("Delete this page?") Then Return
        Try
            Db.Execute("DELETE FROM pages WHERE id=@id", "@id", pageId)
            pageId = 0
            LoadPages(0)
            If dgv.Rows.Count = 0 Then OnNew(Nothing, Nothing)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnClose(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class