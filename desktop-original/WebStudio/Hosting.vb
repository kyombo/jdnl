Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions

' Free hosting through Netlify: the site folder is zipped and sent to Netlify,
' which gives it a free address such as  yourname.netlify.app
Public Module Hosting
    Private Const Api As String = "https://api.netlify.com/api/v1"

    ' Remembers which Netlify site belongs to a generated folder, so the next upload updates the same address
    Public Function InfoPath(folder As String) As String
        Return folder.TrimEnd("\"c) & ".netlify.txt"
    End Function

    Public Function SavedUrl(folder As String) As String
        Try
            If File.Exists(InfoPath(folder)) Then
                Dim parts() As String = File.ReadAllText(InfoPath(folder)).Trim().Split("|"c)
                If parts.Length >= 2 Then Return parts(1)
            End If
        Catch
        End Try
        Return ""
    End Function

    Public Sub ForgetSite(folder As String)
        Try
            If File.Exists(InfoPath(folder)) Then File.Delete(InfoPath(folder))
        Catch
        End Try
    End Sub

    ' Netlify addresses: lower-case letters, digits and hyphens only
    Public Function CleanSiteName(s As String) As String
        Dim sb As New StringBuilder()
        For Each c As Char In s.ToLower()
            If (c >= "a"c AndAlso c <= "z"c) OrElse (c >= "0"c AndAlso c <= "9"c) Then
                sb.Append(c)
            ElseIf c = "-"c OrElse c = " "c OrElse c = "_"c Then
                If sb.Length > 0 AndAlso sb(sb.Length - 1) <> "-"c Then sb.Append("-"c)
            End If
        Next
        Dim r As String = sb.ToString().Trim("-"c)
        If r.Length > 50 Then r = r.Substring(0, 50).Trim("-"c)
        Return r
    End Function

    Private Sub ZipFolder(folder As String, zipPath As String)
        If File.Exists(zipPath) Then File.Delete(zipPath)
        Dim root As String = Path.GetFullPath(folder).TrimEnd("\"c) & "\"
        Using fs As New FileStream(zipPath, FileMode.Create)
            Using za As New ZipArchive(fs, ZipArchiveMode.Create)
                For Each f As String In Directory.GetFiles(root, "*", SearchOption.AllDirectories)
                    Dim rel As String = f.Substring(root.Length).Replace("\"c, "/"c)
                    Dim entry As ZipArchiveEntry = za.CreateEntry(rel, CompressionLevel.Optimal)
                    Using es As Stream = entry.Open()
                        Using src As New FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read)
                            src.CopyTo(es)
                        End Using
                    End Using
                Next
            End Using
        End Using
    End Sub

    Private Function JsonStr(json As String, key As String) As String
        Dim m As Match = Regex.Match(json, """" & key & """\s*:\s*""([^""]*)""")
        If m.Success Then Return m.Groups(1).Value.Replace("\/", "/")
        Return ""
    End Function

    Private Function Send(method As String, url As String, token As String, contentType As String, bodyFile As String, bodyText As String) As String
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls
        Try
            Dim req As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            req.Method = method
            req.Headers.Add("Authorization", "Bearer " & token)
            req.UserAgent = "WebStudio"
            req.Timeout = 600000
            req.ReadWriteTimeout = 600000
            If bodyFile <> "" Then
                req.ContentType = contentType
                req.ContentLength = New FileInfo(bodyFile).Length
                req.AllowWriteStreamBuffering = False
                Using rs As Stream = req.GetRequestStream()
                    Using fs As New FileStream(bodyFile, FileMode.Open, FileAccess.Read)
                        fs.CopyTo(rs)
                    End Using
                End Using
            ElseIf bodyText <> "" Then
                Dim b() As Byte = Encoding.UTF8.GetBytes(bodyText)
                req.ContentType = contentType
                req.ContentLength = b.Length
                Using rs As Stream = req.GetRequestStream()
                    rs.Write(b, 0, b.Length)
                End Using
            Else
                req.ContentLength = 0
            End If
            Using resp As HttpWebResponse = CType(req.GetResponse(), HttpWebResponse)
                Using sr As New StreamReader(resp.GetResponseStream(), Encoding.UTF8)
                    Return sr.ReadToEnd()
                End Using
            End Using
        Catch ex As WebException
            Dim body As String = ""
            If ex.Response IsNot Nothing Then
                Try
                    Using sr2 As New StreamReader(ex.Response.GetResponseStream())
                        body = sr2.ReadToEnd()
                    End Using
                Catch
                End Try
            End If
            If body.Length > 300 Then body = body.Substring(0, 300)
            If body <> "" Then Throw New Exception(ex.Message & " - " & body)
            Throw New Exception(ex.Message)
        End Try
    End Function

    ' Uploads the generated site. Returns "" when it worked (siteUrl is the live address), otherwise the error text.
    Public Function Deploy(folder As String, token As String, wantedName As String, ByRef siteUrl As String) As String
        siteUrl = ""
        token = token.Trim()
        If token = "" Then Return "Paste your Netlify access token first."
        If Not Directory.Exists(folder) Then Return "The site folder was not found. Click Generate first."
        Dim siteId As String = ""
        Try
            If File.Exists(InfoPath(folder)) Then
                Dim parts() As String = File.ReadAllText(InfoPath(folder)).Trim().Split("|"c)
                If parts.Length >= 2 Then
                    siteId = parts(0)
                    siteUrl = parts(1)
                End If
            End If
        Catch
        End Try
        Dim zipPath As String = Path.Combine(Path.GetTempPath(), "webstudio_" & Guid.NewGuid().ToString("N") & ".zip")
        Try
            If siteId = "" Then
                Dim body As String = "{}"
                Dim nm As String = CleanSiteName(wantedName)
                If nm <> "" Then body = "{""name"":""" & nm & """}"
                Dim created As String = Send("POST", Api & "/sites", token, "application/json", "", body)
                siteId = JsonStr(created, "id")
                siteUrl = JsonStr(created, "ssl_url")
                If siteUrl = "" Then siteUrl = JsonStr(created, "url")
                If siteId = "" Then Return "Netlify did not return a site id: " & created
                File.WriteAllText(InfoPath(folder), siteId & "|" & siteUrl)
            End If
            ZipFolder(folder, zipPath)
            Send("POST", Api & "/sites/" & siteId & "/deploys", token, "application/zip", zipPath, "")
            Return ""
        Catch ex As Exception
            Dim msg As String = ex.Message
            If msg.Contains("422") Then msg &= vbCrLf & "(That address name may already be taken. Try a different name.)"
            If msg.Contains("401") Then msg &= vbCrLf & "(The access token was not accepted. Check that you pasted all of it.)"
            Return msg
        Finally
            Try
                If File.Exists(zipPath) Then File.Delete(zipPath)
            Catch
            End Try
        End Try
    End Function
End Module
