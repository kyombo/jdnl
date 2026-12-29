Public Class ChangePasswordForm
    Inherits Form

    Private txtOld As Guna2TextBox
    Private txtNew As Guna2TextBox
    Private txtNew2 As Guna2TextBox
    Private lblMsg As Label

    Public Sub New()
        Me.Text = "Change Password"
        Me.ClientSize = New Size(420, 240)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        UI.StyleForm(Me, "Signed in as " & Db.CurrentUser)

        txtOld = UI.AddField(Me, "Current:", 20, True, 150, 240)
        txtNew = UI.AddField(Me, "New password:", 58, True, 150, 240)
        txtNew2 = UI.AddField(Me, "Repeat new:", 96, True, 150, 240)

        lblMsg = New Label()
        lblMsg.ForeColor = UI.Danger
        lblMsg.SetBounds(20, 134, 380, 36)
        Me.Controls.Add(lblMsg)

        Dim s As Guna2Button = UI.AddButton(Me, "Save", 150, 190, 110, AddressOf OnSave)
        Dim c As Guna2Button = UI.AddButton(Me, "Cancel", 270, 190, 110, AddressOf OnCancel)
        Me.AcceptButton = s
        Me.CancelButton = c
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        If txtNew.Text.Length < 6 Then
            lblMsg.Text = "The new password must be at least 6 characters."
            Return
        End If
        If txtNew.Text <> txtNew2.Text Then
            lblMsg.Text = "The two new passwords do not match."
            Return
        End If
        Try
            Dim n As Object = Db.Scalar("SELECT COUNT(*) FROM users WHERE username=@u AND password_hash=SHA1(@p)", "@u", Db.CurrentUser, "@p", txtOld.Text)
            If Convert.ToInt32(n) <> 1 Then
                lblMsg.Text = "The current password is wrong."
                Return
            End If
            Db.Execute("UPDATE users SET password_hash=SHA1(@n) WHERE username=@u", "@n", txtNew.Text, "@u", Db.CurrentUser)
            UI.ShowInfo("Password changed.")
            Me.DialogResult = Windows.Forms.DialogResult.OK
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Sub OnCancel(sender As Object, e As EventArgs)
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class
