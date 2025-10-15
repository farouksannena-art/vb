Public Class Form1
    Dim a As int = Val(TextBox1.Text)
    Dim b As int = Val(TextBox2.Text)
    Dim s As int

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MsgBox("bonjour")
    End Sub

    Private Sub btn+(sender As Object, e As EventArgs) Handles Button1.Click
        s = a + b
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        a = TextBox

    End Sub

    Private Sub btn-(sender As Object, e As EventArgs) Handles Button2.Click
        s = a - b
    End Sub

    Private Sub btn*(sender As Object, e As EventArgs) Handles Button4.Click
        s = a * b
    End Sub
End Class
