Imports System.Data
Imports System.Drawing.Printing

Public Class FormPemesanan

	Private totalTransaksi As Decimal = 0D
	Private strukText As String = ""

	' ==========================================================
	' FORM LOAD & PROTEKSI
	' ==========================================================
	Private Sub FormPemesanan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		Me.Text = "Form Pemesanan Catering - KASIR"
		Me.StartPosition = FormStartPosition.CenterScreen

		' Proteksi: Admin tidak boleh masuk ke sini
		If SessionModule.Role = "admin" Then
			MessageBox.Show("Area ini khusus untuk Kasir. Admin hanya memantau riwayat di Menu Utama.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Me.Hide()
			FormMenu.Show()
			Exit Sub
		End If

		' Jalankan setup form kasir
		SetupKeranjang()
		SetupRiwayat()
		SetupDetail()
		LoadMenu()
		GenerateNoPesanan()
		LoadRiwayat() ' Memuat riwayat agar kasir bisa cetak struk

		totalTransaksi = 0
		lblHarga.Text = "Rp 0"
		Label8.Text = "TOTAL : Rp 0"
		dtpTanggal.Value = Date.Today
	End Sub

	' ==========================================================
	' FUNGSI SETUP & LOAD DATA
	' ==========================================================
	Private Sub GenerateNoPesanan()
		txtNoPesanan.Text = "PSN" & DateTime.Now.ToString("yyyyMMddHHmmss")
	End Sub

	Private Sub LoadMenu()
		Try
			Dim dt As DataTable = DataModule.GetAllMenu()
			cbMenu.DataSource = dt
			cbMenu.DisplayMember = "nama_menu"
			cbMenu.ValueMember = "id_menu"
			cbMenu.SelectedIndex = -1
		Catch ex As Exception
			MessageBox.Show("Gagal memuat menu: " & ex.Message)
		End Try
	End Sub

	Private Sub SetupKeranjang()
		dgvKeranjang.Columns.Clear()
		dgvKeranjang.Columns.Add("id_menu", "ID Menu")
		dgvKeranjang.Columns.Add("menu", "Menu")
		dgvKeranjang.Columns.Add("harga", "Harga")
		dgvKeranjang.Columns.Add("qty", "Qty")
		dgvKeranjang.Columns.Add("subtotal", "Subtotal")
		dgvKeranjang.Columns("id_menu").Visible = False

		dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
		dgvKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
		dgvKeranjang.AllowUserToAddRows = False
		dgvKeranjang.ReadOnly = True
	End Sub

	Private Sub SetupRiwayat()
		dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
		dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
		dgvRiwayat.AllowUserToAddRows = False
		dgvRiwayat.ReadOnly = True
	End Sub

	Private Sub SetupDetail()
		dgvDetail.Columns.Clear()
		dgvDetail.Columns.Add("field", "Field")
		dgvDetail.Columns.Add("value", "Value")

		dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
		dgvDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect
		dgvDetail.AllowUserToAddRows = False
		dgvDetail.ReadOnly = True
	End Sub

	Private Sub LoadRiwayat()
		Try
			dgvRiwayat.DataSource = DataModule.GetAllPesanan()
		Catch ex As Exception
			' Abaikan error jika data kosong di awal
		End Try
	End Sub

	' ==========================================================
	' INPUT TRANSAKSI (KERANJANG)
	' ==========================================================
	Private Sub cbMenu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbMenu.SelectedIndexChanged
		Try
			If cbMenu.SelectedIndex >= 0 AndAlso cbMenu.SelectedValue IsNot Nothing Then
				Dim dt As DataTable = DataModule.GetAllMenu()
				For Each row As DataRow In dt.Rows
					If row("id_menu").ToString() = cbMenu.SelectedValue.ToString() Then
						Dim harga As Decimal = Convert.ToDecimal(row("harga"))
						lblHarga.Text = "Rp " & harga.ToString("N0")
						Exit For
					End If
				Next
			Else
				lblHarga.Text = "Rp 0"
			End If
		Catch
			lblHarga.Text = "Rp 0"
		End Try
	End Sub

	Private Sub txtJumlah_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJumlah.KeyPress
		ValidationModule.HanyaAngka(e)
	End Sub

	Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
		If cbMenu.SelectedIndex < 0 Then
			MessageBox.Show("Pilih menu terlebih dahulu.")
			Exit Sub
		End If
		If txtJumlah.Text.Trim() = "" Then
			MessageBox.Show("Jumlah harus diisi.")
			txtJumlah.Focus()
			Exit Sub
		End If

		Dim qty As Integer = Convert.ToInt32(txtJumlah.Text)
		If qty <= 0 Then
			MessageBox.Show("Jumlah harus lebih dari 0.")
			Exit Sub
		End If

		Dim idMenu As Integer = Convert.ToInt32(cbMenu.SelectedValue)
		Dim namaMenu As String = cbMenu.Text
		Dim harga As Decimal = Convert.ToDecimal(lblHarga.Text.Replace("Rp", "").Replace(".", "").Replace(",", "").Trim())

		Dim subtotal As Decimal = harga * qty
		dgvKeranjang.Rows.Add(idMenu, namaMenu, harga, qty, subtotal)
		HitungTotal()

		cbMenu.SelectedIndex = -1
		txtJumlah.Clear()
		lblHarga.Text = "Rp 0"
	End Sub

	Private Sub HitungTotal()
		totalTransaksi = 0
		For Each row As DataGridViewRow In dgvKeranjang.Rows
			If row.IsNewRow Then Continue For
			totalTransaksi += Convert.ToDecimal(row.Cells("subtotal").Value)
		Next
		Label8.Text = "TOTAL : Rp " & totalTransaksi.ToString("N0")
	End Sub

	Private Sub btnHapusItem_Click(sender As Object, e As EventArgs) Handles btnHapusItem.Click
		If dgvKeranjang.SelectedRows.Count = 0 Then
			MessageBox.Show("Pilih item yang akan dihapus.")
			Exit Sub
		End If

		dgvKeranjang.Rows.RemoveAt(dgvKeranjang.SelectedRows(0).Index)
		HitungTotal()
	End Sub

	' ==========================================================
	' PROSES SIMPAN KE DATABASE
	' ==========================================================
	Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
		If dgvKeranjang.Rows.Count = 0 Then
			MessageBox.Show("Belum ada item pesanan.")
			Exit Sub
		End If

		If SimpanPesanan() Then
			MessageBox.Show("Pesanan berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

			' PENTING: Refresh riwayat agar pesanan baru langsung muncul di tabel bawah!
			LoadRiwayat()
			ClearForm()
		End If
	End Sub

	Private Function SimpanPesanan() As Boolean
		Try
			If txtPelanggan.Text.Trim() = "" Then
				MessageBox.Show("Nama pelanggan harus diisi.")
				txtPelanggan.Focus()
				Return False
			End If

			Dim berhasil As Boolean = DataModule.InsertPesanan(txtNoPesanan.Text.Trim(), txtPelanggan.Text.Trim(), dtpTanggal.Value, totalTransaksi)
			If Not berhasil Then Return False

			For Each row As DataGridViewRow In dgvKeranjang.Rows
				If row.IsNewRow Then Continue For

				Dim idMenu As Integer = Convert.ToInt32(row.Cells("id_menu").Value)
				Dim qty As Integer = Convert.ToInt32(row.Cells("qty").Value)
				Dim harga As Decimal = Convert.ToDecimal(row.Cells("harga").Value)
				Dim subtotal As Decimal = Convert.ToDecimal(row.Cells("subtotal").Value)

				Dim berhasilDetail As Boolean = DataModule.InsertDetailPesanan(txtNoPesanan.Text.Trim(), idMenu, qty, harga, subtotal)
				If Not berhasilDetail Then Return False
			Next
			Return True

		Catch ex As Exception
			MessageBox.Show("Gagal menyimpan pesanan: " & ex.Message)
			Return False
		End Try
	End Function

	Private Sub ClearForm()
		txtPelanggan.Clear()
		cbMenu.SelectedIndex = -1
		txtJumlah.Clear()
		dgvKeranjang.Rows.Clear()
		dgvDetail.Rows.Clear()

		totalTransaksi = 0
		lblHarga.Text = "Rp 0"
		Label8.Text = "TOTAL : Rp 0"
		strukText = ""

		GenerateNoPesanan()
		txtPelanggan.Focus()
	End Sub

	' ==========================================================
	' FITUR RIWAYAT & CETAK STRUK (DIKEMBALIKAN)
	' ==========================================================
	Private Sub dgvRiwayat_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRiwayat.CellClick
		If e.RowIndex < 0 Then Exit Sub
		If dgvRiwayat.CurrentRow Is Nothing Then Exit Sub

		dgvDetail.Rows.Clear()
		Dim row As DataGridViewRow = dgvRiwayat.CurrentRow

		dgvDetail.Rows.Add("No Pesanan", row.Cells("id_pesanan").Value.ToString())
		dgvDetail.Rows.Add("Pelanggan", row.Cells("pelanggan").Value.ToString())
		dgvDetail.Rows.Add("Tanggal", Convert.ToDateTime(row.Cells("tanggal_pesan").Value).ToString("dd/MM/yyyy"))
		dgvDetail.Rows.Add("Total", "Rp " & Convert.ToDecimal(row.Cells("total").Value).ToString("N0"))
	End Sub

	Private Sub BuatStrukDariRiwayat()
		If dgvRiwayat.CurrentRow Is Nothing Then Exit Sub
		Dim row As DataGridViewRow = dgvRiwayat.CurrentRow

		Dim noPesanan As String = row.Cells("id_pesanan").Value.ToString()
		Dim pelanggan As String = row.Cells("pelanggan").Value.ToString()
		Dim tanggal As String = Convert.ToDateTime(row.Cells("tanggal_pesan").Value).ToString("dd/MM/yyyy")
		Dim total As String = Convert.ToDecimal(row.Cells("total").Value).ToString("N0")

		strukText = ""
		strukText &= "================================" & vbCrLf
		strukText &= "        STRUK PEMESANAN" & vbCrLf
		strukText &= "================================" & vbCrLf
		strukText &= "No Pesanan : " & noPesanan & vbCrLf
		strukText &= "Pelanggan  : " & pelanggan & vbCrLf
		strukText &= "Tanggal    : " & tanggal & vbCrLf
		strukText &= "--------------------------------" & vbCrLf
		strukText &= "TOTAL      : Rp " & total & vbCrLf
		strukText &= "================================" & vbCrLf
		strukText &= "        Terima Kasih" & vbCrLf
		strukText &= "================================"
	End Sub

	Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
		If dgvRiwayat.CurrentRow Is Nothing Then
			MessageBox.Show("Pilih data riwayat terlebih dahulu di tabel riwayat bawah.")
			Exit Sub
		End If

		BuatStrukDariRiwayat()
		PrintPreviewDialog1.Document = PrintDocument1
		PrintPreviewDialog1.ShowDialog()
	End Sub

	Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
		Dim font As New Font("Consolas", 10)
		e.Graphics.DrawString(strukText, font, Brushes.Black, 50, 50)
	End Sub

	' ==========================================================
	' NAVIGASI MENU STRIP
	' ==========================================================
	Private Sub MenuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuToolStripMenuItem.Click
		If SessionModule.Role <> "admin" Then
			MessageBox.Show("Anda tidak memiliki akses ke Menu Admin.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			Return
		End If
		FormMenu.Show()
		Me.Hide()
	End Sub

	Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
		If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
			SessionModule.ClearSession()
			FormLogin.Show()
			Me.Hide()
		End If
	End Sub

	Private Sub FormPemesanan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
		Application.Exit()
	End Sub

	Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

	End Sub

	Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked, MenuStrip1.ItemClicked

	End Sub
End Class