Public Class Form1
    Dim phrase As String
    Dim phrase_rem1 As String
    Dim phrase_rem2 As String
    Private Sub btnr_Click(sender As Object, e As EventArgs) Handles btnr.Click
        phrase = txtph.Text
        phrase_rem1 = InputBox("donner le mot a remplacer")
        phrase_rem2 = InputBox("donner le mot remplacente")
        txtres.Text = phrase.Replace(phrase_rem1, phrase_rem2)

    End Sub

    Private Sub btnd_Click(sender As Object, e As EventArgs) Handles btnd.Click
        phrase = txtph.Text
        txtres.Text = phrase.Split()

    End Sub

    Private Sub btnl_Click(sender As Object, e As EventArgs) Handles btnl.Click
        phrase = txtph.Text
        txtres.Text = phrase.Length()
    End Sub

    Private Sub btnmin_Click(sender As Object, e As EventArgs) Handles btnmin.Click
        phrase = txtph.Text
        txtres.Text = phrase.ToLower()
    End Sub

    Private Sub btnmaj_Click(sender As Object, e As EventArgs) Handles btnmaj.Click
        phrase = txtph.Text
        txtres.Text = phrase.ToUpper()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
