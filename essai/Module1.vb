Module Module1
    Public Structure st1
        Dim ch As String
        Dim nb As Integer
        Dim g As Char

    End Structure
    Public liste As New List(Of st1)
    Sub ajouter(st As st1)
        liste.Add(st)
        MsgBox("ajoutee")
    End Sub
End Module
