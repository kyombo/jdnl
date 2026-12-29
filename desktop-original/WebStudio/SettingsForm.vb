Public Class SettingsForm
    Inherits Form

    Private txtServer, txtPort, txtDb, txtUser, txtPass As Guna2TextBox

    Public Sub New()
        Me.Text = "MySQL Connection Settings"
        UI.StyleForm(Me, "MySQL server connection used by Web Studio")
        Me.ClientSize = New Size(400, 280)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        txtServer = UI.AddField(Me, "Server:", 20, False, 120, 250)
        txtPort = UI.AddField(Me, "Port:", 55, False, 120, 80)
        txtDb = UI.AddField(Me, "Database:", 90, False, 120, 250)
        txtUser = UI.AddField(Me, "User:", 125, False, 120, 250)
        txtPass = UI.AddField(Me, "Password:", 160, True, 120, 250)

        txtServer.Text = Db.Server
        txtPort.Text = Db.Port
        txtDb.Text = Db.Database
        txtUser.Text = Db.User
        txtPass.Text = Db.Password

        UI.AddButton(Me, "Test", 120, 215, 80, AddressOf OnTest)
        UI.AddButton(Me, "Save", 205, 215, 80, AddressOf OnSave)
        Dim c As Guna2Button = UI.AddButton(Me, "Cancel", 290, 215, 80, AddressOf OnCancel)
        Me.CancelButton = c
    End Sub

    Private Sub OnTest(sender As Object, e As EventArgs)
        Dim msg As String = Db.TestConnection(txtServer.Text.Trim(), txtPort.Text.Trim(), txtDb.Text.Trim(), txtUser.Text.Trim(), txtPass.Text)
        If msg = "" Then
            UI.ShowInfo("Connection successful.")
        Else
            UI.ShowError("Connection failed:" & vbCrLf & msg)
        End If
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        Db.Server = txtServer.Text.Trim()
        Db.Port = txtPort.Text.Trim()
        Db.Database = txtDb.Text.Trim()
        Db.User = txtUser.Text.Trim()
        Db.Password = txtPass.Text
        Try
            Db.SaveConfig()
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Catch ex As Exception
            UI.ShowError("Could not save settings: " & ex.Message)
        End Try
    End Sub

    Private Sub OnCancel(sender As Object, e As EventArgs)
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class
