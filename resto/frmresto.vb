Public Class frmresto
    Dim prix As Double
    Private Sub frmresto_Load(sender As Object, e As EventArgs) Handles Me.Load
        listb.Items.Add("Cafe")
        listb.Items.Add("Jus d'orange")
        listb.Items.Add("The")
        listb.Items.Add("Eau minerale")
        listb.Items.Add("Citronade")

    End Sub

    Private Sub btnc_Click(sender As Object, e As EventArgs) Handles btnc.Click
        Dim commande As String
        If rdp.Checked Then
            commande = "pizza"
            prix = 15

        ElseIf rdpa.Checked Then
            commande = "pates"
            prix = 12
        Else
            commande = "Burger"
            prix = 8
        End If
        For Each ct In grp.Controls

            If ct.Checked Then
                commande = commande + " " + ctrl.Text
                If ct.Text = "Fromage" Then
                    prix = prix + 2
                ElseIf ct.Text = "Dessert" Then
                    prix = prix + 5
                ElseIf ct.Text = "Frites" Then
                    prix = prix + +2
                End If
            End If
        Next
        commande = commande & " " & listb.SelectedItem.text
        prix = prix + 10
        res.Text = commande & "Total " & prix
    End Sub
End Class
