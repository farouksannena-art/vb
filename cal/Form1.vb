Public Class Form1
    Dim x As Double = InputBox("donner le moyen")
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If x >= 10 Then
            MsgBox("admis")
        ElseIf x > 20 Then
            x = InputBox("verifier le moyen")
        ElseIf x <= 8 And x > 10 Then
            MsgBox("rattrappage")
        Else
            MsgBox("refuse")

        End If
    End Sub
End Class
