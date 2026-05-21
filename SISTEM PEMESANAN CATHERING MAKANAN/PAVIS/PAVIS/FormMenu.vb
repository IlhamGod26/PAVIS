Imports System.Data

Public Class FormMenu

    Private selectedId As Integer = 0

    ' ==========================================================
    ' FORM LOAD & PROTEKSI
    ' ==========================================================
    Private Sub FormMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Dashboard Manajemen - " & SessionModule.Role.ToUpper()
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Proteksi: Hanya Admin yang boleh membuka form ini
        If SessionModule.Role <> "admin" Then
            MessageBox.Show("Area ini khusus untuk Admin.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Hide()
            FormPemesanan.Show()
            Return
        End If

        ' Isi ComboBox kategori
        cbKategori.Items.Clear()
        cbKategori.Items.Add("Paket Nasi Box")
        cbKategori.Items.Add("Paket Snack Box")
        cbKategori.Items.Add("Paket Prasmanan")
        cbKategori.DropDownStyle = ComboBoxStyle.DropDownList

        ' Atur tampilan DataGridView Menu
        dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMenu.ReadOnly = True
        dgvMenu.MultiSelect = False

        LoadDataMenu()
        LoadRiwayatPesanan() ' Load riwayat transaksi kasir untuk admin
        ClearForm()
    End Sub

    ' ==========================================================
    ' LOAD DATA & RIWAYAT
    ' ==========================================================
    Private Sub LoadDataMenu()
        Try
            dgvMenu.DataSource = DataModule.GetAllMenu()
        Catch ex As Exception
            ' Abaikan jika database belum siap
        End Try
    End Sub

    Private Sub LoadRiwayatPesanan()
        Try
            ' Cek apakah dgvRiwayat sudah ditambahkan di Designer oleh pengguna
            If Me.Controls.Find("dgvRiwayat", True).Length > 0 Then
                Dim dgv As DataGridView = CType(Me.Controls.Find("dgvRiwayat", True)(0), DataGridView)
                dgv.DataSource = DataModule.GetAllPesanan()
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
                dgv.ReadOnly = True
                dgv.AllowUserToAddRows = False
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat transaksi: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtNama.Clear()
        cbKategori.SelectedIndex = -1
        txtHarga.Clear()
        txtSearch.Clear()

        btnSimpan.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False

        txtNama.Focus()
    End Sub

    ' ==========================================================
    ' CRUD MENU
    ' ==========================================================
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidationModule.ValidasiFormMenu(ErrorProvider1, txtNama, cbKategori, txtHarga) Then Return

        If DataModule.InsertDataMenu(txtNama.Text.Trim(), cbKategori.Text, Convert.ToDecimal(txtHarga.Text)) Then
            MessageBox.Show("Data menu berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataMenu()
            ClearForm()
        End If
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If selectedId = 0 Then
            MessageBox.Show("Pilih data yang akan diubah.")
            Return
        End If

        If Not ValidationModule.ValidasiFormMenu(ErrorProvider1, txtNama, cbKategori, txtHarga) Then Return

        If DataModule.UpdateDataMenu(selectedId, txtNama.Text.Trim(), cbKategori.Text, Convert.ToDecimal(txtHarga.Text)) Then
            MessageBox.Show("Data menu berhasil diubah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataMenu()
            ClearForm()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedId = 0 Then
            MessageBox.Show("Pilih data yang akan dihapus.")
            Return
        End If

        If MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If DataModule.DeleteDataMenu(selectedId) Then
                MessageBox.Show("Data menu berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataMenu()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    Private Sub dgvMenu_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMenu.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvMenu.Rows(e.RowIndex)
        If row.IsNewRow Then Return
        If IsDBNull(row.Cells("id_menu").Value) OrElse row.Cells("id_menu").Value Is Nothing OrElse row.Cells("id_menu").Value.ToString().Trim() = "" Then Return

        selectedId = Convert.ToInt32(row.Cells("id_menu").Value)
        txtNama.Text = If(IsDBNull(row.Cells("nama_menu").Value), "", row.Cells("nama_menu").Value.ToString())
        cbKategori.Text = If(IsDBNull(row.Cells("kategori").Value), "", row.Cells("kategori").Value.ToString())
        txtHarga.Text = If(IsDBNull(row.Cells("harga").Value), "", row.Cells("harga").Value.ToString())

        btnSimpan.Enabled = False
        btnUbah.Enabled = True
        btnHapus.Enabled = True
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        dgvMenu.DataSource = DataModule.SearchMenu(txtSearch.Text.Trim())
    End Sub

    Private Sub txtHarga_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHarga.KeyPress
        ValidationModule.HanyaAngka(e)
    End Sub

    ' ==========================================================
    ' MENU NAVIGASI
    ' ==========================================================
    Private Sub MenuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuToolStripMenuItem.Click
        LoadDataMenu()
        LoadRiwayatPesanan() ' Refresh riwayat terbaru
        ClearForm()
    End Sub

    Private Sub PemesananToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PemesananToolStripMenuItem.Click
        If SessionModule.Role = "admin" Then
            MessageBox.Show("Admin tidak bisa masuk ke Form Pemesanan. Silakan pantau riwayat di halaman ini.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            FormPemesanan.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            SessionModule.ClearSession()
            FormLogin.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub FormMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

End Class