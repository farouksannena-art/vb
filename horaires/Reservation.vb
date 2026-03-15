Module Reservation
    Dim nbplacesdis As Integer = 50
    Public Structure Reservation
        Dim ligne As String
        Dim villedepart As String
        Dim villearrive As String
        Dim hdepart As String
        Dim hfin As String
        Dim nbplaces As Integer
        Dim options As List(Of String)
        Dim type As String
        Public Sub initReservation()
            options = New List(Of String)
        End Sub


    End Structure
    Public listeReservation As New List(Of Reservation)
    Public Function ajoutereservation(r As Reservation)
        If r.nbplaces <= nbplacesdis Then
            listeReservation.Add(r)
            nbplacesdis = nbplacesdis - r.nbplaces
            Return True
        Else
            Return False
        End If
    End Function
End Module
