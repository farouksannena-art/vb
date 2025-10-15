Public Class Form1
    Dim a As Integer
    Dim b As Integer
    Dim s As Integer
    Dim clicked As Boolean = False


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MsgBox("bonjour")

    End Sub

    Private Sub btnm_Click(sender As Object, e As EventArgs) Handles btnm.Click
        s = a - b
        clicked = True
    End Sub

    Private Sub btnp_Click(sender As Object, e As EventArgs) Handles btnp.Click
        s = a + b
        clicked = True
    End Sub

    Private Sub btnf_Click(sender As Object, e As EventArgs) Handles btnf.Click
        s = a * b
        clicked = True
    End Sub

    Private Sub btnd_Click(sender As Object, e As EventArgs) Handles btnd.Click
        s = a / b
        clicked = True
    End Sub

    Private Sub btne_Click(sender As Object, e As EventArgs) Handles btne.Click
        If (txta.text = "") Then
            MsgBox("a est vide", MsgBoxStyle.critical, "erreur")
        ElseIf (txtb.text = "") Then
            MsgBox("b est vide", MsgBoxStyle.critical, "erreur")
        Else
            If clicked = False Then
                MsgBox("il faut choisir lioperation", MsgBoxStyle.critical, "erreur")
            Else
                Dim ch As String
                ch = s.ToString()
                res.Text = ch


            End If
        End If
    End Sub

    Private Sub txta_TextChanged(sender As Object, e As EventArgs) Handles txta.TextChanged
        a = Val(txta.text)
        clicked = False
    End Sub

    Private Sub txtb_TextChanged(sender As Object, e As EventArgs) Handles txtb.TextChanged
        b = Val(txtb.Text)
        clicked = False
    End Sub
End Class
