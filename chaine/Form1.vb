Public Class Form1
    Dim d As Double
    Dim e As Double
    Private Sub btnr_Click(sender As Object, e As EventArgs) Handles btnr.Click

    End Sub

    Private Sub btnc_Click(sender As Object, e As EventArgs) Handles btnc.Click
        e = txtd.text
        If (e = "") Then
            msgbox("il faut donner un montant")
        Else
            d = e * 3.4
        End If
    End Sub

    Private Sub txtd_TextChanged(sender As Object, e As EventArgs) Handles txtd.TextChanged

    End Sub
End Class
