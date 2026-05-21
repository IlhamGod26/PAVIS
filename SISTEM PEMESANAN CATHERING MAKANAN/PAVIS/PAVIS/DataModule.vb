Imports MySqlConnector
Imports System.Data

Module DataModule

    ' ==========================================================
    ' LOGIN
    ' ==========================================================

    Public Function Login(username As String, password As String) As Boolean
        Try
            Dim sql As String =
                "SELECT * FROM tbuser " &
                "WHERE username=@username AND password=@password"

            Using conn = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@password", password)

                    Using dr = cmd.ExecuteReader()
                        If dr.Read() Then
                            SessionModule.IdUser = Convert.ToInt32(dr("id_user"))
                            SessionModule.Username = dr("username").ToString()
                            SessionModule.NamaLengkap = dr("nama_lengkap").ToString()
                            SessionModule.Role = dr("role").ToString()
                            Return True
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error login: " & ex.Message)
        End Try

        Return False
    End Function

    ' ==========================================================
    ' MENU
    ' ==========================================================

    Public Function GetAllMenu() As DataTable
        Dim dt As New DataTable()

        Try
            Dim sql As String =
                "SELECT id_menu, nama_menu, kategori, harga " &
                "FROM tbmenu ORDER BY id_menu"

            Using conn = GetConnection()
                Using da As New MySqlDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data menu: " & ex.Message)
        End Try

        Return dt
    End Function

    Public Function SearchMenu(keyword As String) As DataTable
        Dim dt As New DataTable()

        Try
            Dim sql As String =
                "SELECT id_menu, nama_menu, kategori, harga " &
                "FROM tbmenu " &
                "WHERE nama_menu LIKE @keyword " &
                "OR kategori LIKE @keyword " &
                "ORDER BY id_menu"

            Using conn = GetConnection()
                Using da As New MySqlDataAdapter(sql, conn)
                    da.SelectCommand.Parameters.AddWithValue(
                        "@keyword", "%" & keyword & "%")
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal mencari data menu: " & ex.Message)
        End Try

        Return dt
    End Function

    Public Function InsertDataMenu(nama As String,
                                   kategori As String,
                                   harga As Decimal) As Boolean
        Try
            Dim sql As String =
                "INSERT INTO tbmenu(nama_menu, kategori, harga) " &
                "VALUES(@nama, @kategori, @harga)"

            Using conn = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nama", nama)
                    cmd.Parameters.AddWithValue("@kategori", kategori)
                    cmd.Parameters.AddWithValue("@harga", harga)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return True

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data menu: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function UpdateDataMenu(id As Integer,
                                   nama As String,
                                   kategori As String,
                                   harga As Decimal) As Boolean
        Try
            Dim sql As String =
                "UPDATE tbmenu " &
                "SET nama_menu=@nama, kategori=@kategori, harga=@harga " &
                "WHERE id_menu=@id"

            Using conn = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.Parameters.AddWithValue("@nama", nama)
                    cmd.Parameters.AddWithValue("@kategori", kategori)
                    cmd.Parameters.AddWithValue("@harga", harga)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data menu: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function DeleteDataMenu(id As Integer) As Boolean
        Try
            Dim sql As String =
                "DELETE FROM tbmenu WHERE id_menu=@id"

            Using conn = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menghapus data menu: " & ex.Message)
            Return False
        End Try
    End Function

    ' ==========================================================
    ' PELANGGAN
    ' ==========================================================

    Public Function GetAllPelanggan() As DataTable
        Dim dt As New DataTable()

        Try
            Dim sql As String =
                "SELECT id_pelanggan, nama_pelanggan " &
                "FROM tbpelanggan ORDER BY nama_pelanggan"

            Using conn = GetConnection()
                Using da As New MySqlDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan: " & ex.Message)
        End Try

        Return dt
    End Function

    ' ==========================================================
    ' PESANAN
    ' ==========================================================

    ' Simpan data ke tbpesanan
    ' ==========================================================
    ' DETAIL PESANAN
    ' ==========================================================

    ' ==========================================================
    ' PESANAN
    ' ==========================================================

    ' Simpan data ke tbpesanan
    Public Function InsertPesanan(idPesanan As String,
                              namaPelanggan As String,
                              tanggal As Date,
                              total As Decimal) As Boolean
        Try
            Dim sqlCari As String =
            "SELECT id_pelanggan FROM tbpelanggan " &
            "WHERE nama_pelanggan=@nama LIMIT 1"

            Dim sqlInsertPelanggan As String =
            "INSERT INTO tbpelanggan(nama_pelanggan) " &
            "VALUES(@nama)"

            Dim sqlInsertPesanan As String =
            "INSERT INTO tbpesanan " &
            "(id_pesanan, id_pelanggan, tanggal_pesan, total, id_user) " &
            "VALUES(@id_pesanan, @id_pelanggan, @tanggal, @total, @id_user)"

            Using conn = GetConnection()
                conn.Open()

                Dim idPelanggan As Integer = 0

                ' Cari pelanggan
                Using cmdCari As New MySqlCommand(sqlCari, conn)
                    cmdCari.Parameters.AddWithValue("@nama", namaPelanggan)

                    Dim result = cmdCari.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        idPelanggan = Convert.ToInt32(result)
                    End If
                End Using

                ' Jika belum ada, tambahkan pelanggan baru
                If idPelanggan = 0 Then
                    Using cmdInsertPelanggan As New MySqlCommand(sqlInsertPelanggan, conn)
                        cmdInsertPelanggan.Parameters.AddWithValue("@nama", namaPelanggan)
                        cmdInsertPelanggan.ExecuteNonQuery()
                        idPelanggan = Convert.ToInt32(cmdInsertPelanggan.LastInsertedId)
                    End Using
                End If

                ' Ambil id_user dari session
                Dim idUser As Integer = SessionModule.IdUser
                If idUser <= 0 Then idUser = 1

                ' Simpan ke tbpesanan
                Using cmd As New MySqlCommand(sqlInsertPesanan, conn)
                    cmd.Parameters.AddWithValue("@id_pesanan", idPesanan)
                    cmd.Parameters.AddWithValue("@id_pelanggan", idPelanggan)
                    cmd.Parameters.AddWithValue("@tanggal", tanggal)
                    cmd.Parameters.AddWithValue("@total", total)
                    cmd.Parameters.AddWithValue("@id_user", idUser)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return True

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan pesanan: " & ex.Message)
            Return False
        End Try
    End Function

    ' ==========================================================
    ' DETAIL PESANAN
    ' ==========================================================

    Public Function InsertDetailPesanan(idPesanan As String,
                                    idMenu As Integer,
                                    qty As Integer,
                                    harga As Decimal,
                                    subtotal As Decimal) As Boolean
        Try
            Dim sql As String =
            "INSERT INTO tbdetailpesanan " &
            "(id_pesanan, id_menu, jumlah, harga, subtotal) " &
            "VALUES(@id_pesanan, @id_menu, @jumlah, @harga, @subtotal)"

            Using conn = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id_pesanan", idPesanan)
                    cmd.Parameters.AddWithValue("@id_menu", idMenu)
                    cmd.Parameters.AddWithValue("@jumlah", qty)
                    cmd.Parameters.AddWithValue("@harga", harga)
                    cmd.Parameters.AddWithValue("@subtotal", subtotal)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return True

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan detail pesanan: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function GetAllPesanan() As DataTable
        Dim dt As New DataTable()

        Try
            Dim sql As String =
            "SELECT " &
            "p.id_pesanan, " &
            "pl.nama_pelanggan AS pelanggan, " &
            "p.tanggal_pesan, " &
            "p.total " &
            "FROM tbpesanan p " &
            "INNER JOIN tbpelanggan pl " &
            "ON p.id_pelanggan = pl.id_pelanggan " &
            "ORDER BY p.tanggal_pesan DESC"

            Using conn = GetConnection()
                Using da As New MySqlDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pesanan: " & ex.Message)
        End Try

        Return dt
    End Function

End Module