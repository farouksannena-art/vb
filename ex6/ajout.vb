Imports System.Runtime.Intrinsics.X86

Module ajout
    Public Structure etudiant
        Dim nom As String
        Dim prenom As String
        Dim note As Double

    End Structure
    Public listet As New List(Of etudiant)
    Function ajouter(e As etudiant)
        Dim verif As Boolean = True
        If e.nom = "" Then
            verif = False
            MsgBox("il faut saise un nom")
        ElseIf e.prenom = "" Then
            verif = False
            MsgBox("il faut saise un nom")
        ElseIf (0 > e.note > 20) Then
            verif = False
            MsgBox("verifier votre note")
        ElseIf existe(e.nom) Then
            MsgBox("l'etudiant existe deja")
        End If
        Return verif
    End Function
    Function existe(nom As String)
        Dim test As Boolean = False
        For i As Integer = 0 To 4
            If listet(i).nom = nom Then
                test = True
            End If
        Next
        Return test

    End Function

End Module
