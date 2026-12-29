Imports System.IO
Imports System.Reflection

' Shows a generated site inside the app, so no web browser is needed.
' Uses Microsoft Edge (WebView2) when it is installed (run get_webview2.bat once), which shows every effect exactly.
' Otherwise it falls back to the Internet Explorer engine that is part of Windows (basic preview).
Public Class PreviewForm
    Inherits Form

    Private siteId As Integer
    Private indexPath As String
    Private host As Panel
    Private view As Control
    Private wb As WebBrowser
    Private viewType As Type
    Private lblInfo As Label
    Private btnMode(2) As Guna2Button
    Private mode As Integer = 0
    Private loaded As Boolean = False

    Public Sub New(id As Integer, siteName As String, index As String)
        siteId = id
        indexPath = index
        Me.Text = "Preview - " & siteName
        Me.ClientSize = New Size(1180, 740)
        Me.MinimumSize = New Size(720, 520)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(14, 17, 19)
        Me.Font = New Font("Segoe UI", 9.0F)

        host = New Panel()
        host.Dock = DockStyle.Fill
        host.BackColor = Color.FromArgb(14, 17, 19)
        AddHandler host.Resize, AddressOf OnHostResize
        Me.Controls.Add(host)

        lblInfo = New Label()
        lblInfo.Dock = DockStyle.Top
        lblInfo.Height = 26
        lblInfo.TextAlign = ContentAlignment.MiddleLeft
        lblInfo.BackColor = Color.FromArgb(254, 243, 199)
        lblInfo.ForeColor = Color.FromArgb(120, 53, 15)
        lblInfo.Text = "  Basic preview (Internet Explorer engine). 3D and scroll effects may look different. Run get_webview2.bat for the exact preview."
        lblInfo.Visible = False
        Me.Controls.Add(lblInfo)

        Dim bar As New Panel()
        bar.Dock = DockStyle.Top
        bar.Height = 46
        bar.BackColor = Color.FromArgb(28, 32, 34)
        Me.Controls.Add(bar)

        Dim names() As String = {"Desktop", "Tablet", "Phone"}
        For i As Integer = 0 To 2
            Dim k As Integer = i
            btnMode(i) = UI.AddButton(bar, names(i), 12 + i * 92, 8, 84, New EventHandler(Sub(s As Object, e As EventArgs) SetMode(k)))
        Next
        UI.AddButton(bar, "Refresh", 300, 8, 90, AddressOf OnRefresh)
        UI.AddButton(bar, "Open in browser", 398, 8, 130, AddressOf OnOpenBrowser)
        SetMode(0)

        AddHandler Me.Shown, AddressOf OnShownForm
    End Sub

    Private Sub OnShownForm(sender As Object, e As EventArgs)
        If loaded Then Return
        loaded = True
        InitView()
        GoToPage(False)
    End Sub

    Private Shared declined As Boolean = False

    ' Picks the best engine: Edge (WebView2, same as a real browser). Downloads it once if it is missing.
    Private Sub InitView()
        view = CreateWebView2()
        If view Is Nothing AndAlso Not declined Then
            Try
                If WebView2Dir() = "" Then
                    If UI.Confirm("To show your website exactly like a real browser, Web Studio needs the Microsoft Edge engine (WebView2, about 15 MB, one-time download)." & vbCrLf & vbCrLf & "Download it now?") Then
                        DownloadWebView2()
                    Else
                        declined = True
                    End If
                End If
                If WebView2Dir() <> "" AndAlso Not RuntimeInstalled() Then
                    If UI.Confirm("The Microsoft Edge WebView2 Runtime is not installed on this PC. Install it now (about 2 minutes, needs internet)?") Then
                        InstallRuntime()
                    Else
                        declined = True
                    End If
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Default
                UI.ShowError("Could not set up the Edge engine: " & ex.Message & vbCrLf & "The basic preview will be used. Use 'Open in browser' for the exact look.")
            End Try
            view = CreateWebView2()
        End If
        If view Is Nothing AndAlso loaderProblem <> "" Then
            Try
                DownloadWebView2()
                view = CreateWebView2()
            Catch
            End Try
            If view Is Nothing AndAlso loaderProblem <> "" Then
                UI.ShowError("The Edge engine files do not fit this PC: " & loaderProblem & vbCrLf & vbCrLf & "The basic preview will be used. Use 'Open in browser' for the exact look.")
            End If
        End If
        If view Is Nothing Then
            ShowIe()
        Else
            lblInfo.Visible = False
            host.Controls.Add(view)
            LayoutBrowser()
            HookWebView2()
        End If
    End Sub

    Private wv2Ready As Boolean = False

    ' Old Internet Explorer engine: only used when the Edge engine is not available or fails to start
    Private Sub ShowIe()
        If view IsNot Nothing AndAlso viewType IsNot Nothing Then
            host.Controls.Remove(view)
            Try
                view.Dispose()
            Catch
            End Try
        End If
        viewType = Nothing
        wv2Ready = False
        SetIeEmulation()
        wb = New WebBrowser()
        wb.ScriptErrorsSuppressed = True
        AddHandler wb.Navigating, AddressOf OnWbNavigating
        view = wb
        lblInfo.Text = "  Basic preview (old engine): effects look different. Click 'Open in browser' for the exact page."
        lblInfo.Visible = True
        host.Controls.Add(view)
        LayoutBrowser()
    End Sub

    ' Starts the Edge engine and shows the page as soon as it is ready (or says why it could not start)
    Private Sub HookWebView2()
        Try
            Dim ev As EventInfo = viewType.GetEvent("CoreWebView2InitializationCompleted")
            Dim mi As MethodInfo = Me.GetType().GetMethod("OnWv2Init", BindingFlags.Instance Or BindingFlags.NonPublic)
            ev.AddEventHandler(view, [Delegate].CreateDelegate(ev.EventHandlerType, Me, mi))
            Dim ens As MethodInfo = Nothing
            For Each m As MethodInfo In viewType.GetMethods()
                If m.Name = "EnsureCoreWebView2Async" AndAlso (ens Is Nothing OrElse m.GetParameters().Length < ens.GetParameters().Length) Then ens = m
            Next
            Dim args(ens.GetParameters().Length - 1) As Object
            ens.Invoke(view, args)
        Catch ex As Exception
            Dim msg As String = ex.Message
            If ex.InnerException IsNot Nothing Then msg = ex.InnerException.Message
            UI.ShowError("The Edge engine could not start: " & msg & vbCrLf & vbCrLf & "The basic preview will be used. Use 'Open in browser' for the exact look.")
            ShowIe()
            GoToPage(False)
        End Try
    End Sub

    Private Sub OnWv2Init(sender As Object, e As EventArgs)
        Dim ok As Boolean = False
        Dim why As String = ""
        Try
            ok = CBool(e.GetType().GetProperty("IsSuccess").GetValue(e, Nothing))
            If Not ok Then
                Dim ex As Exception = TryCast(e.GetType().GetProperty("InitializationException").GetValue(e, Nothing), Exception)
                If ex IsNot Nothing Then why = ex.Message
            End If
        Catch ex As Exception
            why = ex.Message
        End Try
        If ok Then
            wv2Ready = True
            GoToPage(False)
        Else
            UI.ShowError("The Edge engine could not start: " & why & " (program is " & (IntPtr.Size * 8) & "-bit)" & vbCrLf & vbCrLf & "The basic preview will be used. Use 'Open in browser' for the exact look.")
            ShowIe()
            GoToPage(False)
        End If
    End Sub

    ' ---------- Edge engine files ----------
    Private Function HasWv2(dir As String) As Boolean
        Return File.Exists(Path.Combine(dir, "Microsoft.Web.WebView2.WinForms.dll")) AndAlso File.Exists(Path.Combine(dir, "Microsoft.Web.WebView2.Core.dll"))
    End Function

    Private Function LocalWv2Folder() As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebStudio\engine")
    End Function

    ' Folder that holds the WebView2 files, or "" if they are not there yet
    Private Function WebView2Dir() As String
        If HasWv2(Application.StartupPath) Then Return Application.StartupPath
        If HasWv2(LocalWv2Folder()) Then Return LocalWv2Folder()
        Return ""
    End Function

    Private Function CanWrite(dir As String) As Boolean
        Try
            Directory.CreateDirectory(dir)
            Dim t As String = Path.Combine(dir, "w" & Guid.NewGuid().ToString("N") & ".tmp")
            File.WriteAllText(t, "x")
            File.Delete(t)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Sub SaveEntry(en As System.IO.Compression.ZipArchiveEntry, target As String)
        Directory.CreateDirectory(Path.GetDirectoryName(target))
        Using src As Stream = en.Open()
            Using dst As FileStream = File.Create(target)
                src.CopyTo(dst)
            End Using
        End Using
    End Sub

    Private Sub ShowWait(msg As String)
        lblInfo.Text = "  " & msg
        lblInfo.Visible = True
        Me.Cursor = Cursors.WaitCursor
        Application.DoEvents()
    End Sub

    Private Sub DownloadWebView2()
        Dim dest As String = Application.StartupPath
        If Not CanWrite(dest) Then dest = LocalWv2Folder()
        Dim tmp As String = Path.Combine(Path.GetTempPath(), "wv2_" & Guid.NewGuid().ToString("N") & ".nupkg")
        Try
            ShowWait("Downloading the Edge engine, please wait...")
            System.Net.ServicePointManager.SecurityProtocol = CType(3072, System.Net.SecurityProtocolType)
            Using wc As New System.Net.WebClient()
                wc.DownloadFile("https://www.nuget.org/api/v2/package/Microsoft.Web.WebView2", tmp)
            End Using
            ShowWait("Installing the Edge engine...")
            Dim libFolder As String = ""
            Using fs As FileStream = File.OpenRead(tmp)
                Using zip As New System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Read)
                    For Each en As System.IO.Compression.ZipArchiveEntry In zip.Entries
                        Dim n As String = en.FullName.Replace("\", "/")
                        If n.StartsWith("lib/net4") AndAlso n.EndsWith("/Microsoft.Web.WebView2.Core.dll") Then
                            If libFolder = "" OrElse String.Compare(n, libFolder, StringComparison.Ordinal) < 0 Then libFolder = n.Substring(0, n.LastIndexOf("/"c) + 1)
                        End If
                    Next
                    If libFolder = "" Then Throw New Exception("The download did not contain a .NET Framework build.")
                    For Each en As System.IO.Compression.ZipArchiveEntry In zip.Entries
                        Dim n As String = en.FullName.Replace("\", "/")
                        If n = libFolder & "Microsoft.Web.WebView2.Core.dll" OrElse n = libFolder & "Microsoft.Web.WebView2.WinForms.dll" Then
                            SaveEntry(en, Path.Combine(dest, Path.GetFileName(n)))
                        ElseIf n = "runtimes/win-x86/native/WebView2Loader.dll" Then
                            SaveEntry(en, Path.Combine(dest, "x86\WebView2Loader.dll"))
                        ElseIf n = "runtimes/win-x64/native/WebView2Loader.dll" Then
                            SaveEntry(en, Path.Combine(dest, "x64\WebView2Loader.dll"))
                        ElseIf n = "runtimes/win-arm64/native/WebView2Loader.dll" Then
                            SaveEntry(en, Path.Combine(dest, "arm64\WebView2Loader.dll"))
                        End If
                    Next
                End Using
            End Using
        Finally
            Me.Cursor = Cursors.Default
            lblInfo.Visible = False
            Try
                File.Delete(tmp)
            Catch
            End Try
        End Try
    End Sub

    Private Sub InstallRuntime()
        Dim exe As String = Path.Combine(Path.GetTempPath(), "MicrosoftEdgeWebview2Setup.exe")
        Try
            ShowWait("Installing the Edge WebView2 Runtime, please wait...")
            System.Net.ServicePointManager.SecurityProtocol = CType(3072, System.Net.SecurityProtocolType)
            Using wc As New System.Net.WebClient()
                wc.DownloadFile("https://go.microsoft.com/fwlink/p/?LinkId=2124703", exe)
            End Using
            Dim pr As Process = Process.Start(exe, "/silent /install")
            If pr IsNot Nothing Then
                Do While Not pr.HasExited
                    Application.DoEvents()
                    Threading.Thread.Sleep(150)
                Loop
            End If
        Finally
            Me.Cursor = Cursors.Default
            lblInfo.Visible = False
        End Try
    End Sub

    ' ---------- engines ----------
    Private Function RuntimeInstalled() As Boolean
        Dim id As String = "{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}"
        Dim paths() As String = {"SOFTWARE\WOW6432Node\Microsoft\EdgeUpdate\Clients\" & id, "SOFTWARE\Microsoft\EdgeUpdate\Clients\" & id}
        Dim roots() As Microsoft.Win32.RegistryKey = {Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser}
        Try
            For Each root As Microsoft.Win32.RegistryKey In roots
                For Each p As String In paths
                    Using k As Microsoft.Win32.RegistryKey = root.OpenSubKey(p)
                        If k IsNot Nothing Then
                            Dim pv As Object = k.GetValue("pv")
                            If pv IsNot Nothing AndAlso pv.ToString() <> "" AndAlso pv.ToString() <> "0.0.0.0" Then Return True
                        End If
                    End Using
                Next
            Next
        Catch
        End Try
        Return False
    End Function

    Private Declare Unicode Function LoadLibrary Lib "kernel32.dll" Alias "LoadLibraryW" (fileName As String) As IntPtr
    Private loaderProblem As String = ""

    ' Which kind of program file (x86 / x64 / arm64) a dll is
    Private Function MachineOf(file As String) As String
        Try
            Using fs As New FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)
                Dim br As New BinaryReader(fs)
                fs.Seek(&H3C, SeekOrigin.Begin)
                Dim pe As Integer = br.ReadInt32()
                fs.Seek(pe + 4, SeekOrigin.Begin)
                Dim m As Integer = br.ReadUInt16()
                Select Case m
                    Case &H14C : Return "x86"
                    Case &H8664 : Return "x64"
                    Case &HAA64 : Return "arm64"
                End Select
                Return "type " & m.ToString("X")
            End Using
        Catch
            Return "unreadable"
        End Try
    End Function

    ' Finds the WebView2Loader.dll that Windows accepts for this PC and program, loads it, and copies it to every place the engine may look for it.
    ' Returns "" when all is well, otherwise the reason.
    Private Function PrepareLoader(wdir As String) As String
        Dim cands() As String
        If IntPtr.Size = 8 Then cands = New String() {"x64", "arm64"} Else cands = New String() {"x86"}
        Dim good As String = ""
        Dim notes As String = ""
        For Each a As String In cands
            Dim f As String = Path.Combine(wdir, a & "\WebView2Loader.dll")
            If File.Exists(f) Then
                If LoadLibrary(f) <> IntPtr.Zero Then
                    good = f
                    Exit For
                End If
                notes &= a & " file is " & MachineOf(f) & " (Windows error " & System.Runtime.InteropServices.Marshal.GetLastWin32Error() & "); "
            Else
                notes &= a & " file missing; "
            End If
        Next
        If good = "" Then Return "no WebView2Loader.dll fits this PC (program is " & (IntPtr.Size * 8) & "-bit; " & notes & ")"
        For Each a As String In cands
            For Each d As String In New String() {wdir, Path.Combine(wdir, a), Path.Combine(wdir, "runtimes\win-" & a & "\native")}
                Try
                    Directory.CreateDirectory(d)
                    Dim t As String = Path.Combine(d, "WebView2Loader.dll")
                    If Not String.Equals(Path.GetFullPath(t), Path.GetFullPath(good), StringComparison.OrdinalIgnoreCase) Then File.Copy(good, t, True)
                Catch
                End Try
            Next
        Next
        Return ""
    End Function

    ' Builds the Edge WebView2 control without a compile-time reference, so the app still builds and runs without it
    Private Function CreateWebView2() As Control
        Try
            Dim wdir As String = WebView2Dir()
            If wdir = "" Then Return Nothing
            Dim dll As String = Path.Combine(wdir, "Microsoft.Web.WebView2.WinForms.dll")
            If Not RuntimeInstalled() Then Return Nothing
            loaderProblem = PrepareLoader(wdir)
            If loaderProblem <> "" Then Return Nothing
            Dim asm As Assembly = Assembly.LoadFrom(dll)
            viewType = asm.GetType("Microsoft.Web.WebView2.WinForms.WebView2")
            If viewType Is Nothing Then Return Nothing
            Dim ctl As Control = DirectCast(Activator.CreateInstance(viewType), Control)
            Dim cpType As Type = asm.GetType("Microsoft.Web.WebView2.WinForms.CoreWebView2CreationProperties")
            If cpType IsNot Nothing Then
                Dim data As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebStudio\WebView2")
                Directory.CreateDirectory(data)
                Dim cp As Object = Activator.CreateInstance(cpType)
                cpType.GetProperty("UserDataFolder").SetValue(cp, data, Nothing)
                viewType.GetProperty("CreationProperties").SetValue(ctl, cp, Nothing)
            End If
            Return ctl
        Catch
            viewType = Nothing
            Return Nothing
        End Try
    End Function

    ' The Internet Explorer engine acts like IE7 unless the program asks for IE11 mode
    Private Sub SetIeEmulation()
        Try
            Using k As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION")
                k.SetValue(Path.GetFileName(Application.ExecutablePath), 11001, Microsoft.Win32.RegistryValueKind.DWord)
                k.SetValue("WebStudio.exe", 11001, Microsoft.Win32.RegistryValueKind.DWord)
                k.SetValue("WebStudio.vshost.exe", 11001, Microsoft.Win32.RegistryValueKind.DWord)
            End Using
        Catch
        End Try
    End Sub

    ' Links to the internet open in the normal browser, the preview stays on the local site
    Private Sub OnWbNavigating(sender As Object, e As WebBrowserNavigatingEventArgs)
        If e.Url Is Nothing Then Return
        Dim sch As String = e.Url.Scheme
        If sch = "http" OrElse sch = "https" OrElse sch = "mailto" Then
            e.Cancel = True
            Try
                Process.Start(e.Url.ToString())
            Catch
            End Try
        End If
    End Sub

    ' ---------- showing the page ----------
    Private Sub GoToPage(refreshOnly As Boolean)
        Dim url As String = New Uri(indexPath).AbsoluteUri
        If wb IsNot Nothing Then
            If refreshOnly Then wb.Refresh(WebBrowserRefreshOption.Completely) Else wb.Navigate(url)
            Return
        End If
        If viewType Is Nothing OrElse Not wv2Ready Then Return
        If refreshOnly Then url &= "?t=" & DateTime.Now.Ticks
        Try
            Dim core As Object = viewType.GetProperty("CoreWebView2").GetValue(view, Nothing)
            If core Is Nothing Then Return
            core.GetType().GetMethod("Navigate").Invoke(core, New Object() {url})
        Catch ex As Exception
            UI.ShowError("Could not show the preview: " & ex.Message)
        End Try
    End Sub

    Private Sub SetMode(m As Integer)
        mode = m
        For i As Integer = 0 To 2
            If btnMode(i) IsNot Nothing Then UI.StyleButton(btnMode(i), i = m)
        Next
        LayoutBrowser()
    End Sub

    Private Sub OnHostResize(sender As Object, e As EventArgs)
        LayoutBrowser()
    End Sub

    ' Desktop fills the window; Tablet and Phone show the site at that width, centred
    Private Sub LayoutBrowser()
        If view Is Nothing OrElse host Is Nothing Then Return
        Dim w As Integer = host.ClientSize.Width
        Dim h As Integer = host.ClientSize.Height
        Dim bw As Integer = w
        If mode = 1 Then bw = Math.Min(w, 820)
        If mode = 2 Then bw = Math.Min(w, 390)
        view.SetBounds((w - bw) \ 2, 0, bw, h)
    End Sub

    Private Sub OnRefresh(sender As Object, e As EventArgs)
        Try
            Me.Cursor = Cursors.WaitCursor
            SiteGenerator.Generate(siteId)
            Me.Cursor = Cursors.Default
            GoToPage(True)
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            UI.ShowError("Could not refresh: " & ex.Message)
        End Try
    End Sub

    Private Sub OnOpenBrowser(sender As Object, e As EventArgs)
        Try
            Process.Start(indexPath)
        Catch ex As Exception
            UI.ShowError("Could not open the browser: " & ex.Message)
        End Try
    End Sub
End Class
