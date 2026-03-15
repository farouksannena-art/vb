Imports System.Security.Cryptography.X509Certificates

Public Class Form1
    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles grp1.Enter

    End Sub

    Private Sub btna_Click(sender As Object, e As EventArgs) Handles btna.Click
        Dim st As New st1
        Dim ch As String
        Dim nb As Integer
        Dim g As Char
        Dim verif As Boolean = True
        Dim gext As Boolean = False
        ch = txtc.Text

        If ch = "" Then
            ErrorProvider1.SetError(txtc, "chaine vide")
            res.Text = "unvalide"
            verif = False

        End If
        If txtn.Text = "" Then
            ErrorProvider1.SetError(txtn, "nb vide")
            res.Text = "unvalide"
            verif = False
        Else
            nb = CInt(txtn.Text)
        End If
        For Each x In grp2.Controls
            If x.checked Then
                g = x.text
                gext = True
            End If
        Next
        If gext = False Then
            ErrorProvider1.SetError(grp1, "genre vide")
            res.Text = "unvalide"
            verif = False
        End If
        If verif Then
            st.ch = ch
            st.nb = nb
            st.g = g
            ajouter(st)
            res.Text = "ajoutee"
        End If




    End Sub

    Private Sub btnaff_Click(sender As Object, e As EventArgs) Handles btnaff.Click
        DataGridView.Rows.Add(liste)
    End Sub

    Private Sub DataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView.CellContentClick

    End Sub
End Class
