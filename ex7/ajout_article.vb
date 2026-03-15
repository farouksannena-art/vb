Public Class ajout_article
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btna_Click(sender As Object, e As EventArgs) Handles btna.Click
        Dim code As Integer
        Dim Designation As String
        Dim prix As Double
        Dim quantite As Integer
        Dim a As Article
        Dim test As Boolean = True
        If Integer.TryParse(txtc.Text, code) Then
            a.code = code
        Else
            MsgBox("code article eronne ", "erreur")
            test = False
        End If
        If txtd.Text = a.Designation Then


        End If
        If Double.TryParse(txtp.Text, prix) Then
            a.prix = prix
        Else
            test = False
            MsgBox("code article eronne ", "erreur")
        End If
        If Integer.TryParse(txtq.Text, quantite) Then
            a.quantite = quantite
        Else
            test = False
            MsgBox("code article eronne ", "erreur")
        End If
        ajouterarticle(a)
        MsgBox("ajout avec successs")

    End Sub

    Private Sub af_Click(sender As Object, e As EventArgs) Handles af.Click
        MsgBox(calculer())
        MsgBox(Cher())

    End Sub
End Class
