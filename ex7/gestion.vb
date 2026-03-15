Module gestion
    Public Structure Article
        Dim code As Integer
        Dim Designation As String
        Dim prix As Double
        Dim quantite As Integer
    End Structure
    Public listesarticle As New List(Of Article)
    Public Sub ajouterarticle(a As Article)

        Dim x As Integer = existe(a)
        If (x >= 0 And x < listesarticle.Count()) Then
            a.quantite = listesarticle(x).quantite + a.quantite
            listesarticle(x) = a
            a.prix = listesarticle(x).prix
        Else
            listesarticle.Add(a)
        End If

    End Sub
    Function existe(a As Article)
        Dim verif As Integer = -1
        Dim pos As Integer = 0
        Dim d As Article
        For i As Integer = 0 To listesarticle.Count()
            If d.code = a.code Then
                verif = 1
                pos = i
            End If

        Next
        Return pos

    End Function
    Function calculer()
        Dim somme As Double = 0
        Dim somme1 As Double = 0
        For Each l As Article In listesarticle
            somme1 = l.quantite * l.prix
            somme += somme1
        Next
        Return somme
    End Function
    Function Cher()
        Dim c As Article = listesarticle(0)
        If listesarticle.Count() = 0 Then
        End If

        For Each l In listesarticle
            If l.prix > c.prix Then
                c = l
                Return("le element le plus cher cest" & c.code & "de prix " & c.code)


            End If
        Next
    End Function


End Module
