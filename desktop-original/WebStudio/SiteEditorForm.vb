Public Class SiteEditorForm
    Inherits Form

    Private siteId As Integer
    Private txtName, txtDomain, txtTitle, txtTagline, txtDesc, txtContent As Guna2TextBox
    Private txtPhone, txtWhatsApp, txtEmail, txtLocation, txtHours, txtCurrency As Guna2TextBox
    Private txtEst, txtBrandLine, txtHero, txtStoryImg, txtStoryHeading, txtIntroHeading, txtIntroText As Guna2TextBox
    Private chkNews, chkPrice As CheckBox
    Private chkTilt, chkReveal, chkShapes As CheckBox
    Private cboMotion As ComboBox
    Private cboDisplay As ComboBox
    Private txtMotionMedia As Guna2TextBox
    Private cboTheme, cboTemplate As ComboBox
    Private prevTheme As Integer = 0
    Private picked As String = ""   ' template the user chose in this window
    Private lblAuto As Label
    Private manualTemplate As Boolean = False   ' the user picked the template / theme themselves, so auto-pick leaves it alone
    Private manualTheme As Boolean = False

    Public Sub New(id As Integer)
        siteId = id
        Me.Text = If(id = 0, "New Website", "Edit Website")
        UI.StyleForm(Me, "Name, look, contact details and 3D motion")
        Me.ClientSize = New Size(640, 520)
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        Dim tabs As New TabControl()
        tabs.Left = 10
        tabs.Top = 10
        tabs.Width = 620
        tabs.Height = 455
        Dim tabGeneral As New TabPage("General")
        Dim tabContact As New TabPage("Contact and Shop")
        Dim tabLook As New TabPage("Look and Sections")
        Dim tabMotion As New TabPage("3D Motion")
        tabs.TabPages.Add(tabGeneral)
        tabs.TabPages.Add(tabContact)
        tabs.TabPages.Add(tabLook)
        tabs.TabPages.Add(tabMotion)
        Me.Controls.Add(tabs)

        ' ---- General ----
        txtName = UI.AddField(tabGeneral, "Site name:", 15, False, 120, 470)
        txtDomain = UI.AddField(tabGeneral, "Domain:", 45, False, 120, 470)
        txtTitle = UI.AddField(tabGeneral, "Page title:", 75, False, 120, 470)
        txtTagline = UI.AddField(tabGeneral, "Tagline:", 105, False, 120, 470)
        txtDesc = UI.AddField(tabGeneral, "Description:", 135, False, 120, 470)

        UI.AddLabel(tabGeneral, "Theme:", 15, 168, 100)
        cboTheme = New Guna2ComboBox()
        cboTheme.Left = 120
        cboTheme.Top = 165
        cboTheme.Width = 150
        cboTheme.DropDownStyle = ComboBoxStyle.DropDownList
        cboTheme.Items.AddRange(SiteGenerator.ThemeList())
        cboTheme.DrawMode = DrawMode.OwnerDrawFixed
        cboTheme.ItemHeight = 22
        cboTheme.MaxDropDownItems = 20
        cboTheme.SelectedIndex = 0
        AddHandler cboTheme.DrawItem, AddressOf OnDrawTheme
        AddHandler cboTheme.SelectedIndexChanged, AddressOf OnThemeChanged
        tabGeneral.Controls.Add(cboTheme)

        UI.AddLabel(tabGeneral, "Template:", 280, 168, 70)
        cboTemplate = New Guna2ComboBox()
        cboTemplate.ItemHeight = 22
        DirectCast(cboTemplate, Guna2ComboBox).BorderRadius = 6
        cboTemplate.Left = 355
        cboTemplate.Top = 165
        cboTemplate.Width = 130
        cboTemplate.DropDownStyle = ComboBoxStyle.DropDownList
        cboTemplate.Items.AddRange(New Object() {"Simple", "Shop", "Restaurant", "Portfolio", "Business", "School", "Hospital", "Organisation", "Real Estate", "Editorial", "Orbit 3D", "Kinetic", "Glass"})
        cboTemplate.SelectedIndex = 0
        tabGeneral.Controls.Add(cboTemplate)
        AddHandler cboTemplate.SelectionChangeCommitted, AddressOf OnTemplateCommitted
        AddHandler cboTheme.SelectionChangeCommitted, AddressOf OnThemeCommitted

        ' Auto-pick: works out the best template and colours from the business name
        UI.AddButton(tabGeneral, "Auto-pick", 492, 163, 100, AddressOf OnAutoPick)
        lblAuto = UI.AddLabel(tabGeneral, "Type the site name and the best template and colours are picked for you.", 15, 196, 580)
        lblAuto.ForeColor = Color.FromArgb(150, 110, 20)
        AddHandler txtName.Leave, AddressOf OnAutoLeave
        AddHandler txtDomain.Leave, AddressOf OnAutoLeave
        AddHandler txtTitle.Leave, AddressOf OnAutoLeave
        AddHandler txtDesc.Leave, AddressOf OnAutoLeave

        UI.AddLabel(tabGeneral, "Home / Story text (start a line with '# ' for a heading):", 15, 222, 580)
        txtContent = UI.NewText()
        txtContent.Left = 15
        txtContent.Top = 244
        txtContent.Width = 580
        txtContent.Height = 158
        txtContent.Multiline = True
        tabGeneral.Controls.Add(txtContent)

        ' ---- Contact and Shop ----
        txtPhone = UI.AddField(tabContact, "Phone:", 15, False, 120, 470)
        txtWhatsApp = UI.AddField(tabContact, "WhatsApp:", 45, False, 120, 470)
        UI.AddLabel(tabContact, "WhatsApp number with country code, no + sign. Example: 256757848588", 120, 70, 470)
        txtEmail = UI.AddField(tabContact, "Email:", 95, False, 120, 470)
        txtLocation = UI.AddField(tabContact, "Location:", 125, False, 120, 470)
        txtHours = UI.AddField(tabContact, "Hours:", 155, False, 120, 470)
        txtCurrency = UI.AddField(tabContact, "Currency:", 185, False, 120, 100)
        txtCurrency.Text = "UGX"
        Dim note As Label = UI.AddLabel(tabContact, "Templates: Simple = text pages. Shop = online store. Restaurant = menu with order button. Portfolio = services, rates and your work. Business = services, pricing and projects. Real Estate = luxury property page with scroll film, key facts, residences list, gallery and private viewing form. Orbit 3D = rotating 3D ring of your products with tilt cards. Kinetic = giant moving type, cursor follower and a gallery that slides sideways as you scroll. Glass = moving colour glow, rotating cube and glass cards with a light glare. Editorial = clean modern page with a big serif headline (put *stars* round words to make them italic), a floating info card, word strip, offer cards and a call-to-action band. The last eight are one-page sites: add items with the Products button, and services/categories, gallery, social links etc. with the Sections button on the main screen.", 15, 230, 580)
        note.Height = 85

        ' ---- Look and Sections ----
        txtEst = UI.AddField(tabLook, "Est. year:", 15, False, 120, 100)
        txtBrandLine = UI.AddField(tabLook, "Brand line:", 45, False, 120, 470)
        txtHero = UI.AddField(tabLook, "Hero image:", 75, False, 120, 360)
        UI.AddButton(tabLook, "Browse...", 490, 72, 100, AddressOf OnBrowseHero)
        txtStoryImg = UI.AddField(tabLook, "Story image:", 105, False, 120, 360)
        UI.AddButton(tabLook, "Browse...", 490, 102, 100, AddressOf OnBrowseStory)
        txtStoryHeading = UI.AddField(tabLook, "Story title:", 135, False, 120, 470)
        txtIntroHeading = UI.AddField(tabLook, "Intro title:", 165, False, 120, 470)
        txtIntroText = UI.AddField(tabLook, "Intro text:", 195, False, 120, 470)
        txtIntroText.Multiline = True
        txtIntroText.Height = 60
        chkNews = New Guna2CheckBox()
        chkNews.Text = "Show newsletter box (needs an email address)"
        chkNews.Left = 120
        chkNews.Top = 270
        chkNews.Width = 450
        chkNews.Checked = True
        tabLook.Controls.Add(chkNews)
        chkPrice = New Guna2CheckBox()
        chkPrice.Text = "Show price guide table (built from product prices)"
        chkPrice.Left = 120
        chkPrice.Top = 296
        chkPrice.Width = 450
        chkPrice.Checked = True
        tabLook.Controls.Add(chkPrice)
        Dim note2 As Label = UI.AddLabel(tabLook, "Hero and story images: pick a picture file or paste a web address. Brand line example: Curated Elegance.", 15, 335, 580)
        note2.Height = 36

        ' ---- 3D Motion ----
        UI.AddLabel(tabMotion, "Hero effect:", 15, 18, 100)
        cboMotion = New Guna2ComboBox()
        cboMotion.ItemHeight = 22
        DirectCast(cboMotion, Guna2ComboBox).BorderRadius = 6
        cboMotion.Left = 120
        cboMotion.Top = 15
        cboMotion.Width = 180
        cboMotion.DropDownStyle = ComboBoxStyle.DropDownList
        cboMotion.Items.AddRange(New Object() {"None", "Mouse Tilt", "Scroll Rotate", "Scroll Sequence", "Particle Portrait"})
        cboMotion.SelectedIndex = 0
        tabMotion.Controls.Add(cboMotion)
        Dim mnote As Label = UI.AddLabel(tabMotion, "Mouse Tilt: the hero text and picture move in 3D as the mouse moves." & vbCrLf &
            "Scroll Rotate: the hero picture turns and zooms in 3D as the visitor scrolls (uses the Hero image)." & vbCrLf &
            "Scroll Sequence: cinematic scroll scenes. Add scenes in Sections > Scroll scenes (video, frames or picture + big title each), or use the media below as one scene.", 15, 50, 580)
        mnote.Height = 62

        txtMotionMedia = UI.AddField(tabMotion, "Scroll media:", 125, False, 120, 350)
        UI.AddButton(tabMotion, "Video...", 480, 122, 110, AddressOf OnBrowseMotionVideo)
        UI.AddButton(tabMotion, "Frames folder...", 480, 155, 110, AddressOf OnBrowseMotionFrames)
        Dim mnote2 As Label = UI.AddLabel(tabMotion, "Only for Scroll Sequence: pick an MP4/WebM video or a folder of numbered pictures. Particle Portrait needs no media: it turns the Hero image (a person on a plain background works best) into a cloud of glowing dots that part around the mouse.", 120, 190, 470)
        mnote2.Height = 54

        chkTilt = New Guna2CheckBox()
        chkTilt.Text = "3D tilt on product, collection and lookbook cards (follows the mouse)"
        chkTilt.Left = 120
        chkTilt.Top = 245
        chkTilt.Width = 470
        tabMotion.Controls.Add(chkTilt)
        chkReveal = New Guna2CheckBox()
        chkReveal.Text = "3D reveal: sections swing into view as the visitor scrolls"
        chkReveal.Left = 120
        chkReveal.Top = 275
        chkReveal.Width = 470
        tabMotion.Controls.Add(chkReveal)
        chkShapes = New Guna2CheckBox()
        chkShapes.Text = "Floating spinning 3D shapes in the hero"
        chkShapes.Left = 120
        chkShapes.Top = 305
        chkShapes.Width = 470
        tabMotion.Controls.Add(chkShapes)
        UI.AddLabel(tabMotion, "Product display:", 15, 345, 105)
        cboDisplay = New Guna2ComboBox()
        cboDisplay.ItemHeight = 22
        DirectCast(cboDisplay, Guna2ComboBox).BorderRadius = 6
        cboDisplay.Left = 120
        cboDisplay.Top = 342
        cboDisplay.Width = 180
        cboDisplay.DropDownStyle = ComboBoxStyle.DropDownList
        cboDisplay.Items.AddRange(New Object() {"Grid", "Rail", "Shelf"})
        cboDisplay.SelectedIndex = 0
        tabMotion.Controls.Add(cboDisplay)
        Dim dnote As Label = UI.AddLabel(tabMotion, "Grid = normal cards. Rail = clothes hanging on a rail you drag sideways. Shelf = products in cubby holes. Rail and Shelf open a detail card with an order button when tapped.", 305, 336, 290)
        dnote.Height = 52
        Dim mnote3 As Label = UI.AddLabel(tabMotion, "3D motion works with Shop, Restaurant, Portfolio and Business. Visitors who have 'reduce motion' turned on in their system see a calm, static version.", 15, 400, 580)
        mnote3.Height = 36

        UI.AddButton(Me, "Sample Content", 15, 478, 120, AddressOf OnSample)
        UI.AddButton(Me, "Save", 300, 478, 100, AddressOf OnSave)
        UI.AddButton(Me, "Save and Generate", 405, 478, 120, AddressOf OnSaveGenerate)
        Dim c As Guna2Button = UI.AddButton(Me, "Cancel", 530, 478, 90, AddressOf OnCancel)
        Me.CancelButton = c

        If siteId <> 0 Then LoadSite()
    End Sub

    Private Sub LoadSite()
        Try
            Dim dt As DataTable = Db.GetTable("SELECT * FROM websites WHERE id=@id", "@id", siteId)
            If dt.Rows.Count = 0 Then Return
            Dim r As DataRow = dt.Rows(0)
            txtName.Text = Db.Col(r, "site_name")
            txtDomain.Text = Db.Col(r, "domain")
            txtTitle.Text = Db.Col(r, "page_title")
            txtTagline.Text = Db.Col(r, "tagline")
            txtDesc.Text = Db.Col(r, "description")
            txtContent.Text = Db.Col(r, "content")
            txtPhone.Text = Db.Col(r, "phone")
            txtWhatsApp.Text = Db.Col(r, "whatsapp")
            txtEmail.Text = Db.Col(r, "email")
            txtLocation.Text = Db.Col(r, "location")
            txtHours.Text = Db.Col(r, "hours")
            If Db.Col(r, "currency") <> "" Then txtCurrency.Text = Db.Col(r, "currency")
            txtEst.Text = Db.Col(r, "est_year")
            txtBrandLine.Text = Db.Col(r, "brand_line")
            txtHero.Text = Db.Col(r, "hero_image")
            txtStoryImg.Text = Db.Col(r, "story_image")
            txtStoryHeading.Text = Db.Col(r, "story_heading")
            txtIntroHeading.Text = Db.Col(r, "intro_heading")
            txtIntroText.Text = Db.Col(r, "intro_text")
            Dim nv As String = Db.Col(r, "newsletter").ToLower()
            chkNews.Checked = (nv = "" OrElse nv = "1" OrElse nv = "true")
            Dim pv As String = Db.Col(r, "price_guide").ToLower()
            chkPrice.Checked = (pv = "" OrElse pv = "1" OrElse pv = "true")
            Dim idx As Integer = cboTheme.Items.IndexOf(Db.Col(r, "theme"))
            If idx < 0 AndAlso (Db.Col(r, "theme").StartsWith("#") OrElse SiteGenerator.IsMixTheme(Db.Col(r, "theme"))) Then
                idx = AddThemeItem(Db.Col(r, "theme"))
            End If
            If idx >= 0 Then cboTheme.SelectedIndex = idx
            idx = cboTemplate.Items.IndexOf(Db.Col(r, "template"))
            If idx >= 0 Then cboTemplate.SelectedIndex = idx
            idx = cboMotion.Items.IndexOf(Db.Col(r, "motion_hero"))
            If idx >= 0 Then cboMotion.SelectedIndex = idx
            txtMotionMedia.Text = Db.Col(r, "motion_media")
            chkTilt.Checked = IsFlagOn(Db.Col(r, "motion_tilt"))
            chkReveal.Checked = IsFlagOn(Db.Col(r, "motion_reveal"))
            chkShapes.Checked = IsFlagOn(Db.Col(r, "motion_shapes"))
            idx = cboDisplay.Items.IndexOf(Db.Col(r, "shop_display"))
            If idx >= 0 Then cboDisplay.SelectedIndex = idx
        Catch ex As Exception
            UI.ShowDbError(ex)
        End Try
    End Sub

    Private Function SaveSite() As Boolean
        If txtName.Text.Trim() = "" Then
            UI.ShowError("Site name is required.")
            txtName.Focus()
            Return False
        End If
        Try
            Dim args As New List(Of Object)
            args.AddRange(New Object() {"@n", txtName.Text.Trim(), "@d", txtDomain.Text.Trim(), "@t", txtTitle.Text.Trim(),
                "@tag", txtTagline.Text.Trim(), "@desc", txtDesc.Text.Trim(), "@th", cboTheme.SelectedItem.ToString(),
                "@tpl", cboTemplate.SelectedItem.ToString(), "@c", txtContent.Text, "@ph", txtPhone.Text.Trim(),
                "@wa", txtWhatsApp.Text.Trim(), "@em", txtEmail.Text.Trim(), "@loc", txtLocation.Text.Trim(),
                "@hrs", txtHours.Text.Trim(), "@cur", txtCurrency.Text.Trim(),
                "@est", txtEst.Text.Trim(), "@bl", txtBrandLine.Text.Trim(), "@hero", txtHero.Text.Trim(),
                "@simg", txtStoryImg.Text.Trim(), "@sh", txtStoryHeading.Text.Trim(), "@ih", txtIntroHeading.Text.Trim(),
                "@it", txtIntroText.Text.Trim(), "@news", If(chkNews.Checked, 1, 0), "@pg", If(chkPrice.Checked, 1, 0),
                "@mh", cboMotion.SelectedItem.ToString(), "@mm", txtMotionMedia.Text.Trim(), "@mt", If(chkTilt.Checked, 1, 0),
                "@mr", If(chkReveal.Checked, 1, 0), "@ms", If(chkShapes.Checked, 1, 0), "@sd", cboDisplay.SelectedItem.ToString()})
            If siteId = 0 Then
                Dim newId As Long = Db.Execute("INSERT INTO websites (site_name, domain, page_title, tagline, description, theme, template, content, phone, whatsapp, email, location, hours, currency, " &
                    "est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide, " &
                    "motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes, shop_display) " &
                    "VALUES (@n, @d, @t, @tag, @desc, @th, @tpl, @c, @ph, @wa, @em, @loc, @hrs, @cur, @est, @bl, @hero, @simg, @sh, @ih, @it, @news, @pg, " &
                    "@mh, @mm, @mt, @mr, @ms, @sd)", args.ToArray())
                siteId = CInt(newId)
            Else
                args.AddRange(New Object() {"@id", siteId})
                Db.Execute("UPDATE websites SET site_name=@n, domain=@d, page_title=@t, tagline=@tag, description=@desc, theme=@th, template=@tpl, content=@c, " &
                    "phone=@ph, whatsapp=@wa, email=@em, location=@loc, hours=@hrs, currency=@cur, est_year=@est, brand_line=@bl, hero_image=@hero, " &
                    "story_image=@simg, story_heading=@sh, intro_heading=@ih, intro_text=@it, newsletter=@news, price_guide=@pg, " &
                    "motion_hero=@mh, motion_media=@mm, motion_tilt=@mt, motion_reveal=@mr, motion_shapes=@ms, shop_display=@sd WHERE id=@id", args.ToArray())
            End If
            If picked <> "" AndAlso picked = cboTemplate.SelectedItem.ToString() Then Starters.AddItems(siteId, picked)
            Return True
        Catch ex As Exception
            UI.ShowDbError(ex)
            Return False
        End Try
    End Function

    Private Sub OnTemplateCommitted(sender As Object, e As EventArgs)
        manualTemplate = True
        lblAuto.Text = ""
        OnTemplatePicked(sender, e)
    End Sub

    Private Sub OnThemeCommitted(sender As Object, e As EventArgs)
        manualTheme = True
    End Sub

    ' Looks at the name (and domain, title, and any description you typed) to find the kind of business
    Private Function AdviceText() As String
        Dim s As String = txtName.Text & " " & txtDomain.Text & " " & txtTitle.Text
        If txtDesc.Text.Trim() <> "" AndAlso txtDesc.Text <> Convert.ToString(txtDesc.Tag) Then s &= " " & txtDesc.Text
        Return s
    End Function

    ' New sites are picked automatically while you type; existing sites only when you press Auto-pick
    Private Sub OnAutoLeave(sender As Object, e As EventArgs)
        If siteId <> 0 OrElse manualTemplate Then Return
        ApplyAdvice(False)
    End Sub

    Private Sub OnAutoPick(sender As Object, e As EventArgs)
        manualTemplate = False
        manualTheme = False
        ApplyAdvice(True)
    End Sub

    Private Sub ApplyAdvice(force As Boolean)
        Dim adv As SiteAdvice = SiteAdvisor.Recommend(AdviceText())
        If adv Is Nothing Then
            If force Then lblAuto.Text = "Could not tell the kind of business from the name. Add a word like school, clinic, restaurant or shop to the name or description, or choose the template yourself."
            Return
        End If
        Dim ti As Integer = cboTemplate.Items.IndexOf(adv.Template)
        If ti >= 0 Then
            cboTemplate.SelectedIndex = ti
            OnTemplatePicked(Nothing, Nothing)
        End If
        If force OrElse Not manualTheme Then
            Dim hi As Integer = cboTheme.Items.IndexOf(adv.Theme)
            If hi >= 0 Then cboTheme.SelectedIndex = hi
        End If
        lblAuto.Text = "Auto-picked from '" & adv.Matched & "': " & adv.Template & " template, " & adv.Theme & " colours. You can change either one."
    End Sub

    ' Fills the important details for the chosen template. Text you typed yourself is never replaced.
    Private Sub OnTemplatePicked(sender As Object, e As EventArgs)
        picked = cboTemplate.SelectedItem.ToString()
        Dim d() As String = Starters.Details(picked)
        If d Is Nothing Then Return
        Dim boxes() As Guna2TextBox = {txtTagline, txtDesc, txtIntroHeading, txtIntroText, txtStoryHeading, txtContent, txtHours}
        For i As Integer = 0 To boxes.Length - 1
            If boxes(i).Text.Trim() = "" OrElse boxes(i).Text = Convert.ToString(boxes(i).Tag) Then
                boxes(i).Text = d(i).Replace("~", vbCrLf)
                boxes(i).Tag = boxes(i).Text
            End If
        Next
        chkPrice.Checked = Not (picked = "School" OrElse picked = "Hospital" OrElse picked = "Organisation")
        If cboTheme.SelectedIndex = 0 Then
            If picked = "Orbit 3D" Then cboTheme.SelectedIndex = AddThemeItem("mix:#0f1b30,#ffffff,#ff3590")
            If picked = "Kinetic" Then cboTheme.SelectedIndex = AddThemeItem("mix:#111111,#f3eee3,#d85416")
            If picked = "Glass" Then cboTheme.SelectedIndex = AddThemeItem("mix:#0b0f1f,#eef2ff,#6c8cff")
        End If
        If picked = "Editorial" AndAlso cboTheme.SelectedIndex = 0 Then
            cboTheme.SelectedIndex = AddThemeItem("mix:#f3eee3,#111111,#d85416")
        End If
        If picked = "Real Estate" AndAlso cboTheme.SelectedIndex = 0 Then
            Dim gi As Integer = cboTheme.Items.IndexOf("Gold")
            If gi >= 0 Then cboTheme.SelectedIndex = gi
        End If
    End Sub

    Private Sub Browse(target As Guna2TextBox)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Pictures|*.jpg;*.jpeg;*.png;*.gif;*.webp|All files|*.*"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then target.Text = Media.Import(dlg.FileName)
        End Using
    End Sub

    Private Function IsFlagOn(v As String) As Boolean
        Return v = "1" OrElse v.ToLower() = "true"
    End Function

    Private Sub OnBrowseMotionVideo(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Video|*.mp4;*.webm;*.ogv|All files|*.*"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then txtMotionMedia.Text = Media.Import(dlg.FileName)
        End Using
    End Sub

    Private Sub OnBrowseMotionFrames(sender As Object, e As EventArgs)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Pick the folder that holds the numbered picture frames (frame001.jpg, frame002.jpg ...)"
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then txtMotionMedia.Text = Media.Import(dlg.SelectedPath)
        End Using
    End Sub

    Private Sub OnBrowseHero(sender As Object, e As EventArgs)
        Browse(txtHero)
    End Sub

    Private Sub OnBrowseStory(sender As Object, e As EventArgs)
        Browse(txtStoryImg)
    End Sub

    Private Sub OnSave(sender As Object, e As EventArgs)
        If SaveSite() Then Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub OnSaveGenerate(sender As Object, e As EventArgs)
        If Not SaveSite() Then Return
        Try
            Dim folder As String = SiteGenerator.Generate(siteId)
            UI.ShowInfo("Website generated in:" & vbCrLf & folder)
        Catch ex As Exception
            UI.ShowError("Could not generate: " & ex.Message)
        End Try
        Me.DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub OnSample(sender As Object, e As EventArgs)
        If txtName.Text.Trim() = "" Then
            UI.ShowError("Enter the site name first.")
            Return
        End If
        If txtContent.Text.Trim() <> "" AndAlso Not UI.Confirm("Replace the current content with sample content?") Then Return
        Dim s As String = txtName.Text.Trim() & " was founded to bring quality to our customers. Tell your visitors your story here." & vbCrLf
        s &= "We believe in great service, honest prices and products that last." & vbCrLf
        txtContent.Text = s
    End Sub

    Private Sub OnCancel(sender As Object, e As EventArgs)
        Me.DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub OnDrawTheme(sender As Object, e As DrawItemEventArgs)
        e.DrawBackground()
        If e.Index >= 0 Then
            Dim nm As String = cboTheme.Items(e.Index).ToString()
            Dim acc As String = SiteGenerator.ThemeAccent(nm)
            Dim textLeft As Integer = e.Bounds.Left + 4
            If SiteGenerator.IsMixTheme(nm) Then
                Dim mb As String = "", mt As String = "", ma As String = ""
                SiteGenerator.SplitMix(nm, mb, mt, ma)
                Dim chips() As String = {mb, mt, ma}
                For ci As Integer = 0 To 2
                    Using br As New SolidBrush(ColorTranslator.FromHtml(chips(ci)))
                        e.Graphics.FillRectangle(br, e.Bounds.Left + 3 + ci * 11, e.Bounds.Top + 2, 11, e.Bounds.Height - 4)
                    End Using
                Next
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds.Left + 3, e.Bounds.Top + 2, 33, e.Bounds.Height - 5)
                textLeft = e.Bounds.Left + 42
                nm = "Mixed colours"
            ElseIf acc <> "" Then
                Using br As New SolidBrush(ColorTranslator.FromHtml(acc))
                    e.Graphics.FillRectangle(br, e.Bounds.Left + 3, e.Bounds.Top + 2, 16, e.Bounds.Height - 4)
                End Using
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds.Left + 3, e.Bounds.Top + 2, 16, e.Bounds.Height - 5)
                textLeft = e.Bounds.Left + 24
            End If
            Using tb As New SolidBrush(e.ForeColor)
                e.Graphics.DrawString(nm, e.Font, tb, textLeft, e.Bounds.Top + 1)
            End Using
        End If
        e.DrawFocusRectangle()
    End Sub

    ' Adds a custom or mixed colour to the list (above "Mix colours..." and "Custom...") and returns its position
    Private Function AddThemeItem(value As String) As Integer
        Dim idx As Integer = cboTheme.Items.IndexOf(value)
        If idx < 0 Then
            idx = cboTheme.Items.IndexOf(SiteGenerator.MixItem)
            cboTheme.Items.Insert(idx, value)
        End If
        Return idx
    End Function

    ' "Mix colours..." opens the colour mixer (background + text + accent); "Custom..." opens the Windows colour picker for one colour
    Private Sub OnThemeChanged(sender As Object, e As EventArgs)
        If cboTheme.SelectedItem Is Nothing Then Return
        Dim picked As String = cboTheme.SelectedItem.ToString()
        If picked <> SiteGenerator.CustomTheme AndAlso picked <> SiteGenerator.MixItem Then
            prevTheme = cboTheme.SelectedIndex
            Return
        End If
        If picked = SiteGenerator.MixItem Then
            Dim startTheme As String = cboTheme.Items(prevTheme).ToString()
            Using f As New ColorMixForm(startTheme)
                If f.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                    cboTheme.SelectedIndex = AddThemeItem(f.ResultTheme)
                Else
                    cboTheme.SelectedIndex = prevTheme
                End If
            End Using
            Return
        End If
        Using dlg As New ColorDialog()
            dlg.FullOpen = True
            If dlg.ShowDialog(Me) = Windows.Forms.DialogResult.OK Then
                Dim hex As String = "#" & dlg.Color.R.ToString("x2") & dlg.Color.G.ToString("x2") & dlg.Color.B.ToString("x2")
                cboTheme.SelectedIndex = AddThemeItem(hex)
            Else
                cboTheme.SelectedIndex = prevTheme
            End If
        End Using
    End Sub
End Class

Public Module Starters
    ' Words in [brackets] are reminders: replace them before publishing.
    Public Function Details(tpl As String) As String()
        Select Case tpl
            Case "Shop" : Return New String() {"Quality you can trust", "Shop our products and order easily on WhatsApp.", "Welcome to our shop", "Browse our products and send us your order.", "Our Story", "We started this shop to offer good products at fair prices.~# Delivery and payment~[Say where you deliver and how customers pay.]", "Mon-Sat 9:00am-6:00pm"}
            Case "Restaurant" : Return New String() {"Fresh food, warm welcome", "See our menu, order or reserve a table.", "Welcome", "Freshly prepared meals to eat in or take away.", "Our Kitchen", "We cook with care and serve with a smile.~# Reservations~Message or call us to book a table.", "Daily 8:00am-10:00pm"}
            Case "Portfolio" : Return New String() {"Work that speaks for itself", "My services, rates and recent work.", "Hello", "Here is what I do and how to hire me.", "About Me", "[Your name, skills and experience.]~# How I work~We agree the job, the price and the date before I start.", "Mon-Fri 9:00am-5:00pm"}
            Case "Business" : Return New String() {"Solutions that work for you", "Our services, pricing and projects.", "Welcome", "Find out how we can help your business.", "About Us", "[When the company started and what it does.]~# Our mission~[Your mission]~# Our vision~[Your vision]", "Mon-Fri 8:00am-5:00pm"}
            Case "School" : Return New String() {"Learning today, leading tomorrow", "Admissions, programmes, fees and school life.", "Welcome to our school", "Admissions are open. Contact the admissions office for details.", "About Our School", "[When the school was founded and who it serves.]~# Mission~[School mission]~# Vision~[School vision]~# Admission requirements~[Forms, documents and entry level]~# Term dates~[Opening and closing dates]", "Mon-Fri 8:00am-5:00pm"}
            Case "Hospital" : Return New String() {"Care you can trust", "Our departments, services and appointment details.", "Welcome", "For emergencies call [emergency number].", "About Our Hospital", "[When the hospital opened and who it serves.]~# Appointments~[How to book and what to bring]~# Visiting hours~[Visiting times]~# Insurance and payment~[Accepted insurers and payment methods]", "[Opening and emergency hours]"}
            Case "Real Estate" : Return New String() {"Above the city, within it.", "Private residences with skyline views. Book a private viewing.", "Above the city, *within it.*", "[One or two lines about the building, the architect and the neighbourhood.]", "The *threshold.*", "[Tell the story of the development, the architect and the finishes.]~# Details~[Completion date, parking, security and amenities.]", "By appointment, daily 9:00am-6:00pm"}
            Case "Orbit 3D" : Return New String() {"Products that *turn heads.*", "A rotating 3D showcase of what we make. Drag it, spin it, order it.", "Ready when *you are.*", "Tell us which one you want and we will reply the same day.", "Made to be *seen.*", "[Tell the story of your products: who makes them, what they are made of and why they are different.]~# Delivery~[Where you deliver and how long it takes.]", "Mon-Sat 9:00am-6:00pm"}
            Case "Kinetic" : Return New String() {"We make brands *move.*", "A studio for bold design, motion and websites that people remember.", "Let's make something *loud.*", "Tell us about your project, your timeline and your budget.", "Our *work.*", "[Tell your studio story: when you started, what you believe in and who you have worked with.]~# How we work~[Describe your process in a few simple lines.]", "Mon-Fri 9:00am-6:00pm"}
            Case "Glass" : Return New String() {"Clear, calm and *beautifully simple.*", "Modern services presented with depth, light and glass.", "Start in *minutes.*", "Message us and we will set everything up with you.", "Built on *trust.*", "[Explain what you do and why customers choose you.]~# Our promise~[Your guarantee in one or two lines.]", "Mon-Fri 8:00am-5:00pm"}
            Case "Editorial" : Return New String() {"Work that moves your business *forward.*", "A short line about what you do and who you do it for.", "Ready when *you are.*", "Tell us what you need and we will reply the same day.", "Why *choose us.*", "[Tell your story: when you started, what you believe in and what makes you different.]~# How we work~[Explain your process in a few simple lines.]", "Mon-Fri 8:00am-6:00pm"}
            Case "Organisation" : Return New String() {"Together we make a difference", "Our programmes, events and how to join.", "Welcome", "Join us and support our community.", "Who We Are", "[How and when the organisation started.]~# Mission~[Mission]~# Vision~[Vision]~# How to support~[Membership, volunteering and donations]", "Mon-Fri 9:00am-5:00pm"}
        End Select
        Return Nothing
    End Function

    Private Function Lists(tpl As String) As String()
        Select Case tpl
            Case "Shop" : Return New String() {"New Arrivals,Best Sellers,Offers", "Product one:New Arrivals;Product two:Best Sellers;Product three:Offers", "Quality:Carefully chosen products;Delivery:[Areas and charges];Payment:[Cash, mobile money, card];Returns:[Your return policy]"}
            Case "Restaurant" : Return New String() {"Breakfast,Main Meals,Drinks", "Breakfast platter:Breakfast;House special:Main Meals;Fresh juice:Drinks", "Dine in:Comfortable seating;Takeaway:Order ahead;Delivery:[Areas covered];Events:Catering on request"}
            Case "Portfolio" : Return New String() {"Design,Consulting,Training", "Starter package:Design;Standard package:Consulting;Full package:Training", "Experience:[Years and fields];Skills:[Main skills];Clients:[Who you have worked with]"}
            Case "Business" : Return New String() {"Consulting,Supply,Support", "Basic plan:Consulting;Standard plan:Supply;Premium plan:Support", "Experience:[Years in business];Team:[Your people];Support:[How you help after the sale]"}
            Case "School" : Return New String() {"Nursery,Primary,Secondary", "Application form:Primary;Day scholar fees:Primary;Boarding fees:Secondary", "Head Teacher:[Name and welcome message];Academics:[Subjects offered];Co-curricular:Sports, clubs and arts;Safety:[Boarding and child protection]"}
            Case "Hospital" : Return New String() {"Outpatient,Maternity,Laboratory", "General consultation:Outpatient;Antenatal visit:Maternity;Laboratory tests:Laboratory", "Emergency:[Emergency number];Doctors:[Names and specialities];Pharmacy:[Opening hours];Patient rights:Privacy and respectful care"}
            Case "Real Estate" : Return New String() {"The Terrace,The Residences,The City", "Loggia Residence:2 bed, 120 sqm;Corner Residence:3 bed, 180 sqm;Penthouse:4 bed, 320 sqm", "48:Floors;88:Residences;3,008:Sq ft largest;615:Feet high"}
            Case "Orbit 3D" : Return New String() {"Best Sellers,New Arrivals,Limited", "Halo:Best Sellers;Pulse:New Arrivals;Nova:Limited;Echo:Best Sellers;Drift:New Arrivals;Wave:Limited", "Genuine:Quality you can feel;Delivery:Fast and tracked;Warranty:Covered for a year"}
            Case "Kinetic" : Return New String() {"Branding,Websites,Motion,Campaigns", "Brand sprint:Branding;Website build:Websites;Motion pack:Motion", "120:Projects shipped;14:Awards won;9:Years making noise;98%:Clients who come back"}
            Case "Glass" : Return New String() {"Plan,Build,Grow", "Starter:Plan;Pro:Build;Premium:Grow", "Secure:Your data stays protected;Simple:One clear monthly price;Human:Real people on every reply"}
            Case "Editorial" : Return New String() {"Strategy,Design,Support", "Starter:Strategy;Growth:Design;Scale:Support", "Fast:Same-day replies;Clear:Simple pricing;Reliable:Always there when you need us"}
            Case "Organisation" : Return New String() {"Community,Youth,Events", "Membership:Community;Youth programme:Youth;Annual event:Events", "Leadership:[Names and roles];Volunteering:[How to help];Impact:[What you have achieved]"}
        End Select
        Return Nothing
    End Function

    Private Function IsEmpty(table As String, id As Integer) As Boolean
        Return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM " & table & " WHERE website_id=@w", "@w", id)) = 0
    End Function

    Private Sub Item(id As Integer, kind As String, title As String, details As String, link As String, order As Integer)
        Db.Execute("INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES (@w, @k, @t, @d, '', @l, @o)",
                   "@w", id, "@k", kind, "@t", title, "@d", details, "@l", link, "@o", order)
    End Sub

    ' Adds starter content only where the site has none, so existing work is safe
    Public Sub AddItems(id As Integer, tpl As String)
        If tpl = "Simple" Then
            If Not IsEmpty("pages", id) Then Return
            Dim names() As String = {"About", "Services", "Contact"}
            For i As Integer = 0 To 2
                Db.Execute("INSERT INTO pages (website_id, page_name, file_name, content, sort_order) VALUES (@w, @n, @f, @c, @o)",
                           "@w", id, "@n", names(i), "@f", names(i).ToLower(), "@c", "[Write your " & names(i).ToLower() & " details here]", "@o", i)
            Next
            Return
        End If
        Dim v() As String = Lists(tpl)
        If v Is Nothing Then Return
        If IsEmpty("site_items", id) Then
            Dim cats() As String = v(0).Split(","c)
            For i As Integer = 0 To cats.Length - 1
                Item(id, "collection", cats(i), "", cats(i), i)
                Item(id, "highlight", cats(i), "", "", i)
            Next
            If tpl = "Real Estate" Then
                Item(id, "scene", "Above the *city.*", "Private residences with skyline views.", "", 0)
                Item(id, "scene", "The city, *in silence.*", "Quiet, sheltered homes high above the street.", "", 1)
                Item(id, "scene", "See it, *in person.*", "Private viewings by appointment.", "", 2)
                Item(id, "lookbook", "The Terrace", "Level 12", "", 0)
                Item(id, "lookbook", "The Kitchen", "Residence 04", "", 1)
                Item(id, "lookbook", "The Lobby", "Ground floor", "", 2)
            End If
            Dim feats() As String = v(2).Split(";"c)
            For i As Integer = 0 To feats.Length - 1
                Dim f() As String = feats(i).Split(":"c)
                Item(id, "feature", f(0), f(1), "", i)
            Next
        End If
        If IsEmpty("products", id) Then
            Dim prods() As String = v(1).Split(";"c)
            For i As Integer = 0 To prods.Length - 1
                Dim p() As String = prods(i).Split(":"c)
                Db.Execute("INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES (@w, @n, @c, 0, '', '', @o)",
                           "@w", id, "@n", p(0), "@c", p(1), "@o", i)
            Next
        End If
    End Sub
End Module