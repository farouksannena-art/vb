Public Class Form1
    Dim s As Double
    Dim veri As Boolean = False
    Dim ch As String
    Private Sub chkburger_CheckedChanged(sender As Object, e As EventArgs) Handles chkburger.CheckedChanged
        If chkburger.Checked Then
            veri = True


        End If
    End Sub

    Private Sub chkfrites_CheckedChanged(sender As Object, e As EventArgs) Handles chkfrites.CheckedChanged
        If chkfrites.Checked Then
            veri = True
        End If
    End Sub

    Private Sub chkboisson_CheckedChanged(sender As Object, e As EventArgs) Handles chkboisson.CheckedChanged
        If chkboisson.Checked Then
            veri = True
        End If
    End Sub

    Private Sub chkdessert_CheckedChanged(sender As Object, e As EventArgs) Handles chkdessert.CheckedChanged
        If chkdessert.Checked Then
            veri = True
        End If
    End Sub

    Private Sub btnc_Click(sender As Object, e As EventArgs) Handles btnc.Click
        If veri = False Then
            MsgBox("il faut cauche les box", MsgBoxStyle.Critical, "erreur")
        ElseIf chkboisson.Checked Then
            s = s + 1.5
        ElseIf chkdessert.Checked Then
            s = s + 3
        ElseIf chkburger.Checked Then
            s = s + 5
        ElseIf chkfrites.Checked Then
            s = s + 2

        End If
        s = s.ToString
        ch = s
        res.Text = ch + "dt"


    End Sub

    Private Sub btne_Click(sender As Object, e As EventArgs) Handles btne.Click
        chkfrites.Checked = False
        chkburger.Checked = False
        chkboisson.Checked = False
        chkdessert.Checked = False
        res.Text = ""

    End Sub
End Class
