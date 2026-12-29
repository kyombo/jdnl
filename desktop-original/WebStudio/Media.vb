Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

' Media library: every picture, video or frames folder used by a website is copied into
' Documents\WebStudioMedia and the website keeps using that copy. Web Studio never deletes anything
' from this folder, so a website keeps its images even if the original files are moved or deleted.
Public Module Media
    Public Function LibraryPath() As String
        Dim p As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "WebStudioMedia")
        Directory.CreateDirectory(p)
        Return p
    End Function

    Private Function Tag(full As String, size As Long) As String
        Using sha As SHA1 = SHA1.Create()
            Dim b() As Byte = sha.ComputeHash(Encoding.UTF8.GetBytes(full.ToLower() & "|" & size))
            Return BitConverter.ToString(b, 0, 4).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub CopyDir(src As String, dest As String)
        Directory.CreateDirectory(dest)
        For Each f As String In Directory.GetFiles(src)
            Dim t As String = Path.Combine(dest, Path.GetFileName(f))
            If Not File.Exists(t) OrElse New FileInfo(t).Length <> New FileInfo(f).Length Then File.Copy(f, t, True)
        Next
        For Each d As String In Directory.GetDirectories(src)
            CopyDir(d, Path.Combine(dest, Path.GetFileName(d)))
        Next
    End Sub

    ' Copies a picture, video or folder into the library and returns the library path (or the original text if it cannot be copied)
    Public Function Import(src As String) As String
        If src Is Nothing Then Return ""
        src = src.Trim()
        If src = "" OrElse src.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return src
        Try
            Dim libDir As String = LibraryPath()
            Dim full As String = Path.GetFullPath(src)
            If full.StartsWith(libDir & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) Then Return src
            If File.Exists(full) Then
                Dim fi As New FileInfo(full)
                Dim dest As String = Path.Combine(libDir, Path.GetFileNameWithoutExtension(full) & "_" & Tag(full, fi.Length) & Path.GetExtension(full))
                If Not File.Exists(dest) OrElse New FileInfo(dest).Length <> fi.Length Then File.Copy(full, dest, True)
                Return dest
            ElseIf Directory.Exists(full) Then
                Dim dest As String = Path.Combine(libDir, Path.GetFileName(full.TrimEnd(Path.DirectorySeparatorChar)) & "_" & Tag(full, 0))
                CopyDir(full, dest)
                Return dest
            End If
        Catch
        End Try
        Return src
    End Function

    Private Sub FixColumn(tbl As String, col As String)
        Try
            Dim t As DataTable = Db.GetTable("SELECT id, " & col & " AS v FROM " & tbl & " WHERE " & col & " IS NOT NULL AND " & col & " <> ''")
            For Each r As DataRow In t.Rows
                Dim v As String = r("v").ToString()
                Dim n As String = Import(v)
                If n <> v Then Db.Execute("UPDATE " & tbl & " SET " & col & "=@v WHERE id=@id", "@v", n, "@id", r("id"))
            Next
        Catch
        End Try
    End Sub

    ' Brings every picture already used by any website into the library (old and new entries)
    Public Sub ImportAll()
        FixColumn("websites", "hero_image")
        FixColumn("websites", "story_image")
        FixColumn("websites", "motion_media")
        FixColumn("products", "image")
        FixColumn("site_items", "image")
    End Sub

    Public Sub OpenLibrary()
        Try
            Process.Start(LibraryPath())
        Catch ex As Exception
            UI.ShowError("Could not open the media folder: " & ex.Message)
        End Try
    End Sub
End Module
