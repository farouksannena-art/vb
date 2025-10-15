Public Class Form1
    Dim d As Double
    Dim e As Double

    Private Sub btnr_Click(sender As Object, e As EventArgs) Handles btnr.Click
        res.Text() = ""
        txt.Text() = ""
    End Sub

    Private Sub btnc_Click(sender As Object, e As EventArgs) Handles btnc.Click
        If (txt.Text = "") Then
            MsgBox("il faut donner un montant", MsgBoxStyle.Critical, "erreur")
        Else
            e = Val(txt.Text)
            d = e * 3.4

        End If
        res.Text() = d.ToString()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
