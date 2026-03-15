Public Class ajoute


    Dim etd As etudiant



    Private Sub ajoute_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btna_Click(sender As Object, e As EventArgs) Handles btna.Click
        Dim nom As String = txtn.Text
        Dim prenom As String = txtp.Text
        Dim note As Integer = CDbl(txtno.Text)
        Dim test As Boolean = True
        If existe(nom) Then
            ErrorProvider1.SetError(txtn, "veulliez")
            test = False
            Return
        End If
        If nom = "" Then
            ErrorProvider1.SetError(txtn, "indiquer le nom")
            test = False
            Return
        End If
        If prenom = "" Then
            ErrorProvider1.SetError(txtp, "indiquer le prenom")
            test = False
            Return
        End If
        'If Not Double.TryParse(txtno.Text, note) Then
        'ErrorProvider1.SetError(txtno, "indiquer le note")
        'test = False

        'End If
        If note < 0 OrElse note > 20 Then
            ErrorProvider1.SetError(txtno, "verifier la note")
            test = False
        End If
        If test = True Then
            etd.nom = nom
            etd.prenom = prenom
            etd.note = note
            ajouter(etd)

        End If
    End Sub

    Private Sub txtno_TextChanged(sender As Object, e As EventArgs) Handles txtno.TextChanged

    End Sub

    Private Sub txtno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtno.KeyPress
        MessageBox.Show("vous avez cliquez " & e.KeyChar)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "." Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnaf_Click(sender As Object, e As EventArgs) Handles btnaf.Click
        dgvlistetudiant.Rows.Clear()
        If listet.Count = 0 Then
            MessageBox.Show("acucun etudiant engrgister", "Information")
            Exit Sub
        End If
        For Each et As etudiant In listet
            dgvlistetudiant.Rows.Add(etd.nom, etd.prenom, etd.note)




        Next
    End Sub
End Class
