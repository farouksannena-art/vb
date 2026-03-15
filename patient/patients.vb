Module patients
    Public Structure Patientss
        Dim code As Integer
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
    End Structure
    Public listepatients As New List(Of Patientss)
    Public Sub ajouterpatient(p As Patientss)
        p.code = listepatients.Count
        listepatients.Add(p)


    End Sub


End Module
