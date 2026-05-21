Public Module SessionModule
    Public IdUser As Integer = 0
    Public Username As String = ""
    Public NamaLengkap As String = ""
    Public Role As String = ""   ' "admin" atau "kasir"

    Public Sub ClearSession()
        IdUser = 0
        Username = ""
        NamaLengkap = ""
        Role = ""
    End Sub
End Module