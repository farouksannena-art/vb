Public Class pressing
    Dim ch As String
    Private Sub btnajout_Click(sender As Object, e As EventArgs) Handles btnajout.Click
        Dim article As Articles
        Dim test As Boolean = False
        For Each ctrl In grpc.Controls
            If ctrl.checked Then
                article.vetement = ctrl.text
                test = True
            End If
        Next

        If test = False Then
            ErrorProvider1.SetError(grpc, "il faut choisir un article")
        End If
        Dim nb As Integer
        nb = CInt(nb1.Value)
        If nb = 0 Then
            ErrorProvider1.SetError(nb1, "veulleiez donner un nombre > 0 !")
            Return
        End If
        article.nombre = nb
        initarticle(article)
        If chkdef.Checked Then
            article.supplement(0) = True


        End If
        If chkanti.Checked Then
            article.supplement(1) = True
        End If
        'init(




    End Sub

    Private Sub btnaffiche_Click(sender As Object, e As EventArgs) Handles btnaff.Click
        dgv.Rows.Add(listearticle)
    End Sub
End Class
