Imports System.Net
Imports System.Text

' Automatic page content. When the page name or file name contains words like "student registration",
' Web Studio fills the page with a ready-made form (name, registration number, course unit, year, semester ...).
' Content lines starting with "? " are form fields:   ? Label* | type | option1/option2/option3
' (* after the label = required; types: text, email, tel, date, number, select, textarea)
Public Module PageTemplates

    ' Set by the site generator before pages are written (used by the form's Send buttons)
    Public FormWa As String = ""
    Public FormMail As String = ""
    Public FormSite As String = ""

    ' ---------- 1. recognising what the page is about ----------

    Private Function Has(s As String, ParamArray words() As String) As Boolean
        For Each w As String In words
            If s.Contains(w) Then Return True
        Next
        Return False
    End Function

    ' Returns the ready-made content for a page title / file name, or "" when nothing matches
    Public Function Detect(titleText As String) As String
        Dim s As String = " " & titleText.ToLower().Replace("-", " ").Replace("_", " ").Trim() & " "
        If s.Trim() = "" Then Return ""

        If Has(s, "student") AndAlso Has(s, "regist", "enrol", "detail", "form", "record", "bio") Then Return StudentRegistration()
        If Has(s, "admission", "apply", "application") Then Return Admission()
        If Has(s, "teacher", "staff", "employee", "lecturer", "tutor") AndAlso Has(s, "regist", "detail", "form", "record") Then Return StaffRegistration()
        If Has(s, "booking", "appointment", "reservation", "reserve") Then Return Booking()
        If Has(s, "feedback", "complain", "suggestion", "review") Then Return Feedback()
        If Has(s, "contact", "enquiry", "inquiry", "message us", "get in touch") Then Return Contact()
        If Has(s, "member") AndAlso Has(s, "regist", "join", "form", "detail") Then Return Membership()
        If Has(s, "student") Then Return StudentRegistration()
        If Has(s, "regist", "sign up", "signup") Then Return Membership()
        Return ""
    End Function

    ' ---------- 2. the ready-made forms ----------

    Private Function Lines(ParamArray l() As String) As String
        Return String.Join(vbCrLf, l)
    End Function

    Private Function StudentRegistration() As String
        Return Lines(
            "# Student Registration",
            "Please fill in all the details below. Fields marked * are required.",
            "# Personal Details",
            "? Full name* | text",
            "? Gender* | select | Male/Female",
            "? Date of birth* | date",
            "? Nationality | text",
            "? National ID / Birth certificate number | text",
            "? Phone number* | tel",
            "? Email address | email",
            "? Home address | text",
            "# Academic Details",
            "? Registration number* | text",
            "? Student number | text",
            "? Faculty / School | text",
            "? Programme / Course* | text",
            "? Course unit(s)* | text",
            "? Year of study* | select | Year 1/Year 2/Year 3/Year 4/Year 5",
            "? Semester* | select | Semester 1/Semester 2/Semester 3",
            "? Academic year* | text",
            "? Mode of study | select | Day/Evening/Weekend/Distance learning",
            "? Previous school attended | text",
            "? Highest qualification | text",
            "# Guardian / Next of Kin",
            "? Guardian full name* | text",
            "? Relationship to student | text",
            "? Guardian phone number* | tel",
            "? Guardian address | text",
            "# Fees",
            "? Amount paid | number",
            "? Receipt / payment reference | text",
            "? Additional notes | textarea")
    End Function

    Private Function Admission() As String
        Return Lines(
            "# Admission Application",
            "Apply online. Fields marked * are required.",
            "# Applicant Details",
            "? Full name* | text",
            "? Gender* | select | Male/Female",
            "? Date of birth* | date",
            "? Nationality | text",
            "? Phone number* | tel",
            "? Email address | email",
            "? Home address | text",
            "# Programme Applied For",
            "? Programme / Course* | text",
            "? Level | select | Certificate/Diploma/Degree/Masters/Short course",
            "? Intake | select | January/May/September",
            "? Mode of study | select | Day/Evening/Weekend/Distance learning",
            "# Previous Education",
            "? Last school attended* | text",
            "? Highest qualification* | text",
            "? Year completed | number",
            "? Grades / results | text",
            "# Parent / Guardian",
            "? Guardian full name* | text",
            "? Guardian phone number* | tel",
            "? Additional notes | textarea")
    End Function

    Private Function StaffRegistration() As String
        Return Lines(
            "# Staff Registration",
            "Fields marked * are required.",
            "# Personal Details",
            "? Full name* | text",
            "? Gender* | select | Male/Female",
            "? Date of birth | date",
            "? National ID number | text",
            "? Phone number* | tel",
            "? Email address | email",
            "? Home address | text",
            "# Work Details",
            "? Staff number | text",
            "? Department | text",
            "? Position / Title* | text",
            "? Subjects / Duties | text",
            "? Qualification | text",
            "? Date of employment | date",
            "# Next of Kin",
            "? Next of kin name* | text",
            "? Next of kin phone* | tel",
            "? Additional notes | textarea")
    End Function

    Private Function Booking() As String
        Return Lines(
            "# Book an Appointment",
            "Choose a date and time and we will confirm with you.",
            "? Full name* | text",
            "? Phone number* | tel",
            "? Email address | email",
            "? Service | text",
            "? Preferred date* | date",
            "? Preferred time* | text",
            "? Number of people | number",
            "? Message | textarea")
    End Function

    Private Function Feedback() As String
        Return Lines(
            "# Feedback",
            "Tell us how we are doing.",
            "? Your name | text",
            "? Phone number | tel",
            "? Email address | email",
            "? Type | select | Compliment/Suggestion/Complaint/Question",
            "? Rating | select | Excellent/Good/Fair/Poor",
            "? Your message* | textarea")
    End Function

    Private Function Contact() As String
        Return Lines(
            "# Contact Us",
            "Send us a message and we will reply as soon as possible.",
            "? Full name* | text",
            "? Phone number* | tel",
            "? Email address | email",
            "? Subject | text",
            "? Message* | textarea")
    End Function

    Private Function Membership() As String
        Return Lines(
            "# Registration",
            "Fields marked * are required.",
            "? Full name* | text",
            "? Gender | select | Male/Female",
            "? Date of birth | date",
            "? Phone number* | tel",
            "? Email address | email",
            "? Address | text",
            "? Next of kin name | text",
            "? Next of kin phone | tel",
            "? Additional notes | textarea")
    End Function

    ' ---------- 3. turning "? ..." lines into a working form (used by the site generator) ----------

    Public Function HasForm(content As String) As Boolean
        For Each raw As String In content.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            If raw.Trim().StartsWith("? ") Then Return True
        Next
        Return False
    End Function

    Private Function E(s As String) As String
        Return WebUtility.HtmlEncode(s)
    End Function

    Private Function Js(s As String) As String
        Return "'" & s.Replace("\", "\\").Replace("'", "\'").Replace(vbCr, "").Replace(vbLf, "\n").Replace("<", "\u003c") & "'"
    End Function

    Public Function RenderForm(content As String) As String
        Dim sb As New StringBuilder()
        sb.AppendLine("<style>")
        sb.AppendLine(".sf .g{display:grid;grid-template-columns:repeat(auto-fit,minmax(250px,1fr));gap:16px 20px;margin-bottom:10px}")
        sb.AppendLine(".sf .w{grid-column:1/-1}.sf label{display:block;font-size:14px;font-weight:600;letter-spacing:.03em}.sf label i{color:#e5484d;font-style:normal;margin-left:2px}")
        sb.AppendLine(".sf input,.sf select,.sf textarea{width:100%;margin-top:6px;padding:12px 13px;font:inherit;font-size:16px;color:inherit;background:rgba(128,128,128,.14);border:1px solid rgba(128,128,128,.6);border-radius:4px}")
        sb.AppendLine(".sf input:focus,.sf select:focus,.sf textarea:focus{outline:0;border-color:var(--a,#c9a227)}.sf select option{color:#111;background:#fff}.sf textarea{min-height:96px;resize:vertical}")
        sb.AppendLine(".sf .acts{display:flex;flex-wrap:wrap;gap:12px;margin-top:26px}")
        sb.AppendLine(".sf button{padding:14px 24px;font:inherit;font-weight:700;cursor:pointer;border:1px solid var(--a,#c9a227);background:var(--a,#c9a227);color:#111;border-radius:4px}.sf button.alt{background:none;color:inherit}.sf button:hover{filter:brightness(1.1)}")
        sb.AppendLine(".sf .msg{margin-top:14px;font-weight:600;color:var(--a,#c9a227);min-height:22px}")
        sb.AppendLine("@media print{header,footer,.acts,.back{display:none!important}main{padding-top:20px!important}}")
        sb.AppendLine("</style>")
        sb.AppendLine("<form class='sf' id='sf1' onsubmit='return false'>")

        Dim inGrid As Boolean = False
        For Each raw As String In content.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            Dim line As String = raw.Trim()
            If line = "" Then Continue For
            If line.StartsWith("? ") Then
                If Not inGrid Then
                    sb.AppendLine("<div class='g'>")
                    inGrid = True
                End If
                sb.AppendLine(FieldHtml(line.Substring(2)))
            Else
                If inGrid Then
                    sb.AppendLine("</div>")
                    inGrid = False
                End If
                If line.StartsWith("# ") Then
                    sb.AppendLine("<h2 data-h='" & E(line.Substring(2)) & "'>" & E(line.Substring(2)) & "</h2>")
                Else
                    sb.AppendLine("<p>" & E(line) & "</p>")
                End If
            End If
        Next
        If inGrid Then sb.AppendLine("</div>")

        sb.AppendLine("<div class='acts'>")
        sb.AppendLine("<button type='button' id='sfwa'>Send on WhatsApp</button>")
        sb.AppendLine("<button type='button' id='sfem' class='alt'>Send by email</button>")
        sb.AppendLine("<button type='button' id='sfpr' class='alt'>Print / Save as PDF</button>")
        sb.AppendLine("<button type='button' id='sfcp' class='alt'>Copy details</button>")
        sb.AppendLine("</div><p class='msg' id='sfmsg'></p></form>")

        sb.AppendLine("<script>(function(){")
        sb.AppendLine("var WA=" & Js(FormWa) & ",MAIL=" & Js(FormMail) & ",SITE=" & Js(FormSite) & ",f=document.getElementById('sf1');")
        sb.AppendLine("function $(i){return document.getElementById(i)}function msg(t){$('sfmsg').textContent=t}")
        sb.AppendLine("function build(){var els=f.querySelectorAll('[data-l],[data-h]'),s=SITE+' - '+document.title+'\n',bad=null,i,e,v;")
        sb.AppendLine(" for(i=0;i<els.length;i++){e=els[i];")
        sb.AppendLine("  if(e.getAttribute('data-h')){s+='\n== '+e.getAttribute('data-h')+' ==\n';continue}")
        sb.AppendLine("  v=e.value.trim();if(e.required&&!v&&!bad)bad=e;if(v)s+=e.getAttribute('data-l')+': '+v+'\n'}")
        sb.AppendLine(" if(bad){msg('Please fill in: '+bad.getAttribute('data-l'));bad.focus();return null}")
        sb.AppendLine(" return s}")
        sb.AppendLine("$('sfwa').onclick=function(){var t=build();if(t===null)return;window.open('https://wa.me/'+WA+'?text='+encodeURIComponent(t),'_blank');msg('Your details are ready in WhatsApp. Press Send there to submit.')};")
        sb.AppendLine("$('sfem').onclick=function(){var t=build();if(t===null)return;location.href='mailto:'+MAIL+'?subject='+encodeURIComponent(document.title)+'&body='+encodeURIComponent(t);msg('Your email program opened. Press Send to submit.')};")
        sb.AppendLine("$('sfpr').onclick=function(){if(build()===null)return;window.print()};")
        sb.AppendLine("$('sfcp').onclick=function(){var t=build();if(t===null)return;if(navigator.clipboard&&navigator.clipboard.writeText){navigator.clipboard.writeText(t).then(function(){msg('Details copied. Send them to the school.')},function(){msg(t)})}else{msg(t)}};")
        sb.AppendLine("if(!WA)$('sfwa').style.display='none';if(!MAIL)$('sfem').style.display='none';")
        sb.AppendLine("})();</script>")
        Return sb.ToString()
    End Function

    Private Function FieldHtml(spec As String) As String
        Dim parts() As String = spec.Split("|"c)
        Dim label As String = parts(0).Trim()
        Dim required As Boolean = label.EndsWith("*")
        If required Then label = label.Substring(0, label.Length - 1).Trim()
        Dim kind As String = "text"
        If parts.Length > 1 AndAlso parts(1).Trim() <> "" Then kind = parts(1).Trim().ToLower()
        Dim req As String = If(required, " required", "")
        Dim star As String = If(required, "<i>*</i>", "")
        Dim lab As String = " data-l='" & E(label) & "'"
        Dim sb As New StringBuilder()
        Select Case kind
            Case "textarea"
                sb.Append("<div class='w'><label>" & E(label) & star & "<textarea" & lab & req & "></textarea></label></div>")
            Case "select"
                sb.Append("<div><label>" & E(label) & star & "<select" & lab & req & "><option value=''>Select...</option>")
                If parts.Length > 2 Then
                    For Each o As String In parts(2).Split("/"c)
                        If o.Trim() <> "" Then sb.Append("<option>" & E(o.Trim()) & "</option>")
                    Next
                End If
                sb.Append("</select></label></div>")
            Case Else
                If kind <> "email" AndAlso kind <> "tel" AndAlso kind <> "date" AndAlso kind <> "number" Then kind = "text"
                sb.Append("<div><label>" & E(label) & star & "<input type='" & kind & "'" & lab & req & "></label></div>")
        End Select
        Return sb.ToString()
    End Function

End Module
