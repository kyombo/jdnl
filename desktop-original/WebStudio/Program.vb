Public Module Program
    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Db.LoadConfig()
        Dim again As Boolean = True
        Do While again
            again = False
            Using lf As New LoginForm()
                If lf.ShowDialog() <> DialogResult.OK Then Return
            End Using
            Try
                Db.EnsureSchema()
                Media.ImportAll()
            Catch ex As Exception
                UI.ShowDbError(ex)
            End Try
            Dim mf As New MainForm()
            Application.Run(mf)
            again = mf.LoggedOut
        Loop
    End Sub
End Module
