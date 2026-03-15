Public Class gestionhoraire
    Private Sub btnajout_Click(sender As Object, e As EventArgs) Handles btnajout.Click
        Dim r As Reservation
        If cbligne.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cbligne, "veulliez selectionner une ligne")



        End If
        r.ligne = cbligne.Text
        If cbdepart.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cbligne, "veulliez selectionner un depart")

        End If
        r.depart = cbdepart.Text
        If cbarrive.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cbligne, "veulliez selectionner un arrive")
        End If
        r.arrive = cbarrive.Text
        If cbarrive.Text = cbdepart.Text Then
            ErrorProvider1.SetError(cbdepart, "il fna")

        End If
    End Sub
End Class
