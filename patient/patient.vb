Public Class patient
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub frmajoutpatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lbldate.Text = Date.Today.ToLongDateString()

    End Sub

    Public Sub btna_Click(sender As Object, e As EventArgs) Handles btna.Click

        Dim p As Patientss

        If String.IsNullOrWhiteSpace(txtp.Text) Then
            ErrorProvider1.SetError(txtn, "nom invalide")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtp.Text) Then
            ErrorProvider1.SetError(txtp, "prenom invalide")
            Return
        End If

        p.nom = txtn.Text
        p.prenom = txtp.Text
        p.age = CInt(nage.Text)
        init()
        ajouterpatient(p)
        maj_dgv()
    End Sub
    Private Sub init()
        txtn.Clear()
        txtp.Clear()
        nage.Value = 0
        Dim listepatients As New List(Of patient)

    End Sub
    Private Sub maj_dgv()
        dgvp.Rows.Clear()
        For Each p As Patientss In listepatients
            dgvp.Rows.Add(p.code, p.nom, p.prenom, p.age)
        Next
    End Sub

    Private Sub txtn_TextChanged(sender As Object, e As EventArgs) Handles txtn.TextChanged

    End Sub

    Private Sub txtn_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtn.KeyPress

        If Not Char.IsLetter(e.KeyChar) AndAlso Not e.KeyChar <> " " Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtp_TextChanged(sender As Object, e As EventArgs) Handles txtp.TextChanged

    End Sub

    Private Sub txtp_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtp.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not e.KeyChar <> " " Then
            e.Handled = True
        End If
    End Sub
End Class
