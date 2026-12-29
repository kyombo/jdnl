Imports System.Text.RegularExpressions

' Looks at the site name / description and works out what kind of business it is,
' then suggests the best template and colour theme for it.
Public Class SiteAdvice
    Public Template As String
    Public Theme As String
    Public Matched As String
End Class

Public Module SiteAdvisor

    Private Class Rule
        Public Template As String
        Public Theme As String
        Public Words() As String
    End Class

    Private rules As List(Of Rule) = Nothing

    Private Sub AddRule(tpl As String, theme As String, csv As String)
        Dim r As New Rule()
        r.Template = tpl
        r.Theme = theme
        r.Words = csv.Split(","c)
        rules.Add(r)
    End Sub

    ' Most specific kinds of business first; the first rule that matches wins
    Private Sub Build()
        If rules IsNot Nothing Then Return
        rules = New List(Of Rule)
        AddRule("Real Estate", "Gold", "real estate,realty,property,properties,apartment,apartments,residence,residences,estate,estates,housing,condominium,condominiums,rentals,landlord,homes")
        AddRule("School", "Navy", "school,schools,college,academy,university,nursery,kindergarten,institute,seminary,polytechnic,campus,tutorial,tuition,vocational,montessori")
        AddRule("Hospital", "Teal", "hospital,clinic,clinics,medical,dental,dentist,health,healthcare,laboratory,diagnostic,diagnostics,maternity,physiotherapy,optical,surgery,medicare,nursing")
        AddRule("Shop", "Teal", "pharmacy,chemist,drugstore")
        AddRule("Restaurant", "Coffee", "cafe,cafeteria,coffee,bakery,bakeries,patisserie,tea,juice,bistro,cakes,pastries")
        AddRule("Restaurant", "Orange", "restaurant,restaurants,eatery,kitchen,grill,pizza,pizzeria,burger,burgers,catering,canteen,diner,takeaway,bbq,food,foods,bar,pub,lounge,chicken")
        AddRule("Organisation", "Purple", "church,ministry,ministries,cathedral,parish,chapel,fellowship,pentecostal,gospel")
        AddRule("Organisation", "Green", "mosque,islamic,masjid,muslim")
        AddRule("Organisation", "Forest", "ngo,foundation,charity,sacco,saccos,association,society,club,community,youth,cooperative,orphanage,welfare,initiative,rotary,volunteers")
        AddRule("Business", "Rose", "salon,spa,nails,massage,hairdresser,beautician,braids")
        AddRule("Business", "Charcoal", "barber,barbershop,barbers,barbering")
        AddRule("Business", "Red", "gym,fitness,crossfit,sports,athletics,aerobics")
        AddRule("Business", "Charcoal", "garage,motors,auto,automotive,cars,mechanic,tyres,spares,car hire,car rental")
        AddRule("Business", "Gold", "hotel,hotels,lodge,resort,inn,guesthouse,hostel,motel,suites")
        AddRule("Portfolio", "Elegant", "photographer,photography,photos,portfolio,artist,artists,designer,graphics,illustrator,musician,singer,band,dj,filmmaker,videographer,wedding,weddings,decor,decorators,tailor,tailoring")
        AddRule("Portfolio", "Dark", "studio,studios,films,video,videos,media,productions,recording,developer,developers,freelancer,writer,author,blogger,animation")
        AddRule("Shop", "Rose", "fashion,boutique,clothing,clothes,wear,shoes,jewelry,jewellery,beauty,cosmetics,makeup,hair,perfumes,bags,fabrics")
        AddRule("Shop", "Midnight", "electronics,phones,phone,computers,laptops,gadgets,solar,cameras,appliances")
        AddRule("Shop", "Orange", "supermarket,mart,store,stores,shop,shops,wholesale,retail,market,groceries,grocery,hardware,furniture,traders,trading,merchants,mall,agrovet,vet")
        AddRule("Business", "Orange", "construction,builders,building,engineering,contractors,roofing,plumbing,electrical,welding,cement")
        AddRule("Business", "Ocean", "logistics,transport,courier,cargo,freight,travel,travels,tours,safari,safaris,airways,shipping,clearing,forwarding")
        AddRule("Business", "Navy", "law,advocates,attorneys,legal,accounting,accountants,audit,consultancy,consultants,consulting,insurance,bank,finance,financial,microfinance,investments,investment,capital,realtors")
        AddRule("Business", "Navy", "company,limited,ltd,enterprises,enterprise,solutions,technologies,technology,agency,services,group,holdings,industries,associates,systems,software,digital,printers,printing,security,cleaning,partners,international,global,uganda")
    End Sub

    Private Function Normalise(s As String) As String
        Dim t As String = s.ToLower()
        t = t.Replace(ChrW(233), "e").Replace("'", "").Replace(ChrW(8217), "")
        Return t
    End Function

    ' Returns Nothing when the kind of business cannot be told from the text
    Public Function Recommend(text As String) As SiteAdvice
        Build()
        If text Is Nothing OrElse text.Trim() = "" Then Return Nothing
        Dim t As String = Normalise(text)
        Dim tokens() As String = Regex.Split(t, "[^a-z0-9]+")
        Dim padded As String = " " & String.Join(" ", tokens).Trim() & " "
        For Each r As Rule In rules
            For Each w As String In r.Words
                Dim hit As Boolean = False
                If w.Contains(" ") Then
                    hit = padded.Contains(" " & w & " ")
                Else
                    For Each tok As String In tokens
                        If tok = w OrElse (w.Length >= 5 AndAlso tok.StartsWith(w)) Then
                            hit = True
                            Exit For
                        End If
                    Next
                End If
                If hit Then
                    Dim a As New SiteAdvice()
                    a.Template = r.Template
                    a.Theme = r.Theme
                    a.Matched = w
                    Return a
                End If
            Next
        Next
        Return Nothing
    End Function

End Module
