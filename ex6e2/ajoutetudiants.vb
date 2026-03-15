Public Class ajoutetudiants
    Private Sub btnajout_Click(sender As Object, e As EventArgs) Handles btnajout.Click
        Dim nom As String = txtnom.Text
        Dim prenom As String = txtprenom.Text
        Dim note As String = CDbl(txtnote.Text)
        Dim et As Etudiant
        If (nom = "") Then
            MsgBox("il faut donner un nom")
            Return
        ElseIf (prenom = "") Then
            MsgBox("il faut donner un nom")
            Return
        ElseIf (0 > note > 20) Then
            MsgBox("verifier la note")
            Return

        End If
        et.nom = nom
        et.prenom = prenom
        et.note = note
        ajouter(et)



    End Sub
End Class
