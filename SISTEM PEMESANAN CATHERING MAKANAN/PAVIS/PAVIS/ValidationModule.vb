Imports System.Windows.Forms

Module ValidationModule

    ' ==========================================================
    ' VALIDASI KEY PRESS
    ' ==========================================================

    Public Sub HanyaAngka(e As KeyPressEventArgs)
        If Char.IsDigit(e.KeyChar) OrElse Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Sub HanyaHuruf(e As KeyPressEventArgs)
        If Char.IsLetter(e.KeyChar) OrElse
           Char.IsWhiteSpace(e.KeyChar) OrElse
           Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Function IsEnterKey(e As KeyPressEventArgs) As Boolean
        Return e.KeyChar = ChrW(13)
    End Function

    ' ==========================================================
    ' VALIDASI UMUM
    ' ==========================================================

    Public Function ValidasiTextBox(ep As ErrorProvider,
                                    txt As TextBox,
                                    pesan As String) As Boolean
        If txt.Text.Trim() = "" Then
            ep.SetError(txt, pesan)
            Return False
        Else
            ep.SetError(txt, "")
            Return True
        End If
    End Function

    Public Function ValidasiComboBox(ep As ErrorProvider,
                                     cb As ComboBox,
                                     pesan As String) As Boolean
        If cb.SelectedIndex < 0 Then
            ep.SetError(cb, pesan)
            Return False
        Else
            ep.SetError(cb, "")
            Return True
        End If
    End Function

    ' ==========================================================
    ' VALIDASI FORM MENU
    ' ==========================================================

    Public Function ValidasiFormMenu(ep As ErrorProvider,
                                     txtNama As TextBox,
                                     cbKategori As ComboBox,
                                     txtHarga As TextBox) As Boolean

        Dim namaOk As Boolean =
            ValidasiTextBox(ep, txtNama, "Nama menu wajib diisi!")

        Dim kategoriOk As Boolean =
            ValidasiComboBox(ep, cbKategori, "Kategori wajib dipilih!")

        Dim hargaOk As Boolean =
            ValidasiTextBox(ep, txtHarga, "Harga wajib diisi!")

        Return namaOk And kategoriOk And hargaOk
    End Function

    ' ==========================================================
    ' VALIDASI FORM PESANAN
    ' ==========================================================

    Public Function ValidasiFormPesanan(ep As ErrorProvider,
                                        txtNoPesanan As TextBox,
                                        cbPelanggan As ComboBox) As Boolean

        Dim noOk As Boolean =
            ValidasiTextBox(ep, txtNoPesanan, "No pesanan wajib diisi!")

        Dim pelangganOk As Boolean =
            ValidasiComboBox(ep, cbPelanggan, "Pelanggan wajib dipilih!")

        Return noOk And pelangganOk
    End Function

End Module