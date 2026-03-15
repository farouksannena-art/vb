Public Class Form1
    Dim x As String = InputBox("donner le nom")
    Dim y As String = InputBox("donner le prenom")




    Private Sub txtp_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtn_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MessageBox.Show("le nom" & x)
        MessageBox.Show("le nom" & y)
    End Sub
End Class
