Module etud
    Public Structure Etudiant
        Dim nom As String
        Dim prenom As String
        Dim note As String
    End Structure
    Public listetud As List(Of Etudiant)
    Function exist(e As Etudiant)
        Dim verif As Boolean = False
        For i = 0 To listetud.Count()
            If (listetud(i).nom = e.nom) Then
                verif = True
            End If
        Next
        Return verif
    End Function
    Sub ajouter(e As Etudiant)
        listetud.Add(e)
        MsgBox("etudiant ajouter")
        MsgBox("il ya " & listetud.Count())
    End Sub
    Sub calcul()
        m
    End Sub




End Module
