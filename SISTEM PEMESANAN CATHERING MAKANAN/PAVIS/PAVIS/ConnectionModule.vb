Imports MySqlConnector

Module ConnectionModule


    Public ReadOnly ConnectionString As String =
        "Server=localhost;Port=3307;Database=dbcatering;User ID=root;Password=;"


    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function


    Public Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal terhubung ke database!" & vbCrLf &
                            "Pastikan XAMPP (Apache & MySQL) sudah berjalan." & vbCrLf & vbCrLf &
                            "Detail: " & ex.Message,
                            "Koneksi Gagal",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Return False
        End Try
    End Function

End Module
