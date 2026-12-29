Public Class ProductsForm
    Inherits Form

    Private siteId As Integer
    Private productId As Integer = 0
    Private loading As Boolean = False
    Private dgv As DataGridView
    Private txtName, txtImage As Guna2TextBox
    Private cboCategory, cboBadge As ComboBox
    Private nudPrice, nudOrder As Guna2NumericUpDown

    Public Sub New(id As Integer, siteName As String)
        siteId = id
        Me.Text = "Products of: " & siteName
        UI.StyleForm(Me, "Menu items, products, packages and prices")
        Me.ClientSize = New Size(780, 500)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        dgv = UI.NewGrid(Me, 10, 10, 760, 200)

        txtName = UI.AddField(Me, "Name:", 225, False, 120, 400)

        UI.AddLabel(Me, "Category:", 15, 258, 100)
        cboCategory = New ComboBox()
        cboCategory.Left = 120
        cboCategory.Top = 255
        cboCategory.Width = 250
        cboCategory.DropDownStyle = ComboBoxStyle.DropDown   ' typable - type any category you want
        Me.Controls.Add(cboCategory)

        UI.AddLabel(Me, "Price:", 15, 288, 100)
        nudPrice = New Guna2NumericUpDown()
        nudPrice.BorderRadius = 6
        nudPrice.Height = 28
        nudPrice.Left = 120
        nudPrice.Top = 285
        nudPrice.Width = 150
        nudPrice.Minimum = 0
        nudPrice.Maximum = 999999999
        nudPrice.DecimalPlaces = 0
        Me.Controls.Add(nudPrice)

        UI.AddLabel(Me, "Badge:", 15, 318, 100)
        cboBadge = New Guna2ComboBox()
        cboBadge.ItemHeight = 22
        DirectCast(cboBadge, Guna2ComboBox).BorderRadius = 6
        cboBadge.Left = 120
        cboBadge.Top = 315
        cboBadge.Width = 150
        cboBadge.DropDownStyle = ComboBoxStyle.DropDownList
        cboBadge.Items.AddRange(New Object() {"", "New", "Bestseller", "Limited"})
        cboBadge.SelectedIndex = 0
        Me.Controls.Add(cboBadge)

        txtImage = UI.AddField(Me, "Image:", 345, False, 120, 520)
        UI.AddButton(Me, "Browse...", 650, 342, 100, AddressOf OnBrowse)
        UI.AddLabel(Me, "Pick a picture file, or paste an image web address (https://...).", 120, 372, 520)

        UI.AddLabel(Me, "Order:", 15, 398, 100)
        nudOrder = New Guna2NumericUpDown()
        nudOrder.BorderRadius = 6
        nudOrder.Height = 28
        nudOrder.Left = 120
        nudOrder.Top = 395
        nudOrder.Width = 80
        nudOrder.Minimum = 0
        nudOrder.Maximum = 9999
        Me.Controls.Add(nudOrder)

        UI.AddButton(Me, "New Product", 15, 450, 110, AddressOf OnNew)
        UI.AddButton(Me, "Save Product", 130, 450, 110, AddressOf OnSave)
        UI.AddButton(Me, "Delete Product", 245, 450, 110, AddressOf OnDelete)
        Dim c As Guna2Button = UI.AddButton(Me, "Close", 660, 450, 100, AddressOf OnClose)
        Me.CancelButton = c

        AddHandler dgv.SelectionChanged, AddressOf OnRowSelected
        LoadProducts(0)
    End Sub

    Private Sub LoadProducts(selectId As Integer)
        loading = True
        Try
            dgv.DataSource = Db.GetTable("SELECT id, name AS `Name`, category AS `Category`, price AS `Price`, badge AS `Badge`, sort_order AS `Order`, image FROM products WHERE website_id=@w ORDER BY sort_order, id", "@w", siteId)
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
                    dgv.CurrentCell = r.Cells("Name")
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
        productId = idv
        txtName.Text = Cv("Name")
        cboCategory.Text = Cv("Category")
        Dim pr As Decimal = 0
        Decimal.TryParse(Cv("Price"), pr)
        nudPrice.Value = Math.Max(nudPrice.Minimum, Math.Min(nudPrice.Maximum, pr))
        Dim bi As Integer = cboBadge.Items.IndexOf(Cv("Badge"))
        If bi < 0 Then bi = 0
        cboBadge.SelectedIndex = bi
        txtImage.Text = Cv("image")
        Dim o As Integer = 0
        Integer.TryParse(Cv("Order"), o)
        nudOrder.Value = Math.Max(0, Math.Min(9999, o))
    End Sub

    Private Sub OnBrowse(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Pictures|*.jpg;*.jpeg;*.png;*.gif;*.webp|All files|*.*"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then txtImage.Text = Media.Import(dlg.FileName)
        End Using
    End Sub

    Private Sub OnNew(sender As Object, e As EventArgs)
        productId = 0
        dgv.ClearSelection()
        txtName.Clear()
        cboCategory.Text = ""
        nudPrice.Value = 0
        cboBadge.SelectedIndex = 0
        txtImage.Clear()
        nudOrder.Value = 0
        txtName.Focus()
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        If txtName.Text.Trim() = "" Then
            UI.ShowError("Product name is required.")
            Return
        End If
        Try
            Dim keep As Integer = productId
            If productId = 0 Then
                keep = CInt(Db.Execute("INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES (@w, @n, @c, @p, @b, @i, @o)",
                    "@w", siteId, "@n", txtName.Text.Trim(), "@c", cboCategory.Text.Trim(), "@p", nudPrice.Value,
                    "@b", cboBadge.Text, "@i", txtImage.Text.Trim(), "@o", CInt(nudOrder.Value)))
            Else
                Db.Execute("UPDATE products SET name=@n, category=@c, price=@p, badge=@b, image=@i, sort_order=@o WHERE id=@id",
                    "@n", txtName.Text.Trim(), "@c", cboCategory.Text.Trim(), "@p", nudPrice.Value,
                    "@b", cboBadge.Text, "@i", txtImage.Text.Trim(), "@o", CInt(nudOrder.Value), "@id", productId)
            End If
            LoadProducts(keep)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnDelete(sender As Object, e As EventArgs)
        If productId = 0 Then
            UI.ShowInfo("Select a product first.")
            Return
        End If
        If Not UI.Confirm("Delete this product?") Then Return
        Try
            Db.Execute("DELETE FROM products WHERE id=@id", "@id", productId)
            productId = 0
            LoadProducts(0)
            If dgv.Rows.Count = 0 Then OnNew(Nothing, Nothing)
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnClose(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class
