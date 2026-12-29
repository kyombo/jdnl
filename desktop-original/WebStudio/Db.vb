Imports MySql.Data.MySqlClient
Imports System.IO

Public Module Db
    Public Server As String = "localhost"
    Public Port As String = "3306"
    Public Database As String = "webstudio"
    Public User As String = "root"
    Public Password As String = ""
    Public CurrentUser As String = ""
    Public NetlifyToken As String = ""
    Public LastUser As String = ""
    Public LightRgb As String = ""

    Private Function CfgPath() As String
        Return Path.Combine(Application.StartupPath, "settings.ini")
    End Function

    Public Sub LoadConfig()
        If Not File.Exists(CfgPath()) Then Return
        For Each line As String In File.ReadAllLines(CfgPath())
            Dim i As Integer = line.IndexOf("="c)
            If i > 0 Then
                Dim k As String = line.Substring(0, i).Trim().ToLower()
                Dim v As String = line.Substring(i + 1)
                Select Case k
                    Case "server" : Server = v
                    Case "port" : Port = v
                    Case "database" : Database = v
                    Case "user" : User = v
                    Case "password" : Password = v
                    Case "netlifytoken" : NetlifyToken = v
                    Case "lastuser" : LastUser = v
                    Case "lightcolor" : LightRgb = v.Trim()
                End Select
            End If
        Next
    End Sub

    Public Sub SaveConfig()
        Dim lines() As String = {"server=" & Server, "port=" & Port, "database=" & Database, "user=" & User, "password=" & Password, "netlifytoken=" & NetlifyToken, "lastuser=" & LastUser, "lightcolor=" & LightRgb}
        File.WriteAllLines(CfgPath(), lines)
    End Sub

    Public Function BuildConnString(srv As String, prt As String, db As String, usr As String, pwd As String) As String
        Return "Server=" & srv & ";Port=" & prt & ";Database=" & db & ";Uid=" & usr & ";Pwd=" & pwd & ";CharSet=utf8;Connection Timeout=8;"
    End Function

    Public Function ConnString() As String
        Return BuildConnString(Server, Port, Database, User, Password)
    End Function

    ' Returns "" if OK, otherwise the error message
    Public Function TestConnection(srv As String, prt As String, db As String, usr As String, pwd As String) As String
        Try
            Using conn As New MySqlConnection(BuildConnString(srv, prt, db, usr, pwd))
                conn.Open()
            End Using
            Return ""
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ' args = name1, value1, name2, value2 ...
    Private Sub AddParams(cmd As MySqlCommand, args() As Object)
        If args Is Nothing Then Return
        For i As Integer = 0 To args.Length - 2 Step 2
            Dim v As Object = args(i + 1)
            If v Is Nothing Then v = DBNull.Value
            cmd.Parameters.AddWithValue(CStr(args(i)), v)
        Next
    End Sub

    Public Function GetTable(sql As String, ParamArray args() As Object) As DataTable
        Using conn As New MySqlConnection(ConnString())
            Using cmd As New MySqlCommand(sql, conn)
                AddParams(cmd, args)
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
                Return dt
            End Using
        End Using
    End Function

    ' Returns the last inserted id (for INSERT statements)
    Public Function Execute(sql As String, ParamArray args() As Object) As Long
        Using conn As New MySqlConnection(ConnString())
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                AddParams(cmd, args)
                cmd.ExecuteNonQuery()
                Return cmd.LastInsertedId
            End Using
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray args() As Object) As Object
        Using conn As New MySqlConnection(ConnString())
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                AddParams(cmd, args)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function
    Public Function Col(r As DataRow, name As String) As String
        If r Is Nothing OrElse Not r.Table.Columns.Contains(name) Then Return ""
        If r.IsNull(name) Then Return ""
        Return r(name).ToString()
    End Function

    ' Upgrades older databases automatically (adds shop columns and the products table)
    Public Sub EnsureSchema()
        Portal.EnsureTables()
        Dim n As Object = Scalar("SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'websites' AND column_name = 'tagline'")
        If Convert.ToInt32(n) = 0 Then
            Execute("ALTER TABLE websites ADD COLUMN tagline VARCHAR(200), ADD COLUMN phone VARCHAR(50), ADD COLUMN whatsapp VARCHAR(50), " &
                    "ADD COLUMN email VARCHAR(100), ADD COLUMN location VARCHAR(150), ADD COLUMN hours VARCHAR(100), " &
                    "ADD COLUMN currency VARCHAR(10) DEFAULT 'UGX', ADD COLUMN template VARCHAR(20) DEFAULT 'Simple'")
        End If
        Dim n2 As Object = Scalar("SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'websites' AND column_name = 'est_year'")
        If Convert.ToInt32(n2) = 0 Then
            Execute("ALTER TABLE websites ADD COLUMN est_year VARCHAR(10), ADD COLUMN brand_line VARCHAR(100), ADD COLUMN hero_image VARCHAR(500), " &
                    "ADD COLUMN story_image VARCHAR(500), ADD COLUMN story_heading VARCHAR(150), ADD COLUMN intro_heading VARCHAR(150), " &
                    "ADD COLUMN intro_text VARCHAR(500), ADD COLUMN newsletter TINYINT DEFAULT 1, ADD COLUMN price_guide TINYINT DEFAULT 1")
        End If
        Dim n3 As Object = Scalar("SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'websites' AND column_name = 'motion_hero'")
        If Convert.ToInt32(n3) = 0 Then
            Execute("ALTER TABLE websites ADD COLUMN motion_hero VARCHAR(20) DEFAULT 'None', ADD COLUMN motion_media VARCHAR(500), " &
                    "ADD COLUMN motion_tilt TINYINT DEFAULT 0, ADD COLUMN motion_reveal TINYINT DEFAULT 0, ADD COLUMN motion_shapes TINYINT DEFAULT 0")
        End If
        Dim n4 As Object = Scalar("SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'websites' AND column_name = 'shop_display'")
        If Convert.ToInt32(n4) = 0 Then
            Execute("ALTER TABLE websites ADD COLUMN shop_display VARCHAR(10) DEFAULT 'Grid'")
        End If
        ' Mixed colour themes are stored as text like mix:#f5f1e8,#111111,#d4541e, so the column must be wider
        Dim tl As Object = Scalar("SELECT CHARACTER_MAXIMUM_LENGTH FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'websites' AND column_name = 'theme'")
        If tl IsNot Nothing AndAlso Not IsDBNull(tl) AndAlso Convert.ToInt64(tl) < 40 Then
            Execute("ALTER TABLE websites MODIFY COLUMN theme VARCHAR(60) DEFAULT 'Blue'")
        End If
        Execute("CREATE TABLE IF NOT EXISTS products (id INT AUTO_INCREMENT PRIMARY KEY, website_id INT NOT NULL, " &
                "name VARCHAR(150) NOT NULL, category VARCHAR(80), price DECIMAL(14,0) DEFAULT 0, badge VARCHAR(20), " &
                "image VARCHAR(500), sort_order INT DEFAULT 0, " &
                "FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE) ENGINE=InnoDB")
        Execute("CREATE TABLE IF NOT EXISTS site_items (id INT AUTO_INCREMENT PRIMARY KEY, website_id INT NOT NULL, " &
                "kind VARCHAR(20) NOT NULL, title VARCHAR(150) NOT NULL, details VARCHAR(500), image VARCHAR(500), " &
                "link VARCHAR(300), sort_order INT DEFAULT 0, " &
                "FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE) ENGINE=InnoDB")
    End Sub
End Module

Public Module ThemeStore
    ' Saved light colour as a Color (Empty if none saved)
    Public Function SavedLight() As Color
        Try
            Dim p() As String = Db.LightRgb.Split(","c)
            If p.Length = 3 Then Return Color.FromArgb(CInt(p(0)), CInt(p(1)), CInt(p(2)))
        Catch
        End Try
        Return Color.Empty
    End Function
End Module
