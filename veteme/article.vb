Module article
    Public Structure Articles
        Dim code As String
        Dim vetement As String
        Dim typenet As String
        Dim nombre As Integer
        Public supplement As List(Of Boolean)

        Public Sub initarticle()
            supplement = New List(Of Boolean) From {False, False}
        End Sub
    End Structure
    Public listearticle As List(Of Articles)
    Public Sub ajoutarticle(a As Articles)
        a.code = a.vetement.Substring(1, 2) & "_" & listearticle.Count
        listearticle.Add(a)

    End Sub
    Sub mal_dgv()
    End Sub

End Module
