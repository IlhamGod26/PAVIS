<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPemesanan
	Inherits System.Windows.Forms.Form

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> _
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing AndAlso components IsNot Nothing Then
				components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.  
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
		Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
		Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPemesanan))
		MenuStrip1 = New MenuStrip()
		MenuToolStripMenuItem = New ToolStripMenuItem()
		PemesananToolStripMenuItem = New ToolStripMenuItem()
		LogoutToolStripMenuItem = New ToolStripMenuItem()
		Label1 = New Label()
		Label2 = New Label()
		Label3 = New Label()
		Label4 = New Label()
		Label5 = New Label()
		Label6 = New Label()
		txtNoPesanan = New TextBox()
		dtpTanggal = New DateTimePicker()
		cbMenu = New ComboBox()
		GroupBox1 = New GroupBox()
		txtPelanggan = New TextBox()
		lblHarga = New Label()
		btnSimpan = New Button()
		Label8 = New Label()
		btnHapusItem = New Button()
		dgvKeranjang = New DataGridView()
		btnTambah = New Button()
		txtJumlah = New TextBox()
		GroupBox2 = New GroupBox()
		dgvRiwayat = New DataGridView()
		GroupBox3 = New GroupBox()
		btnCetak = New Button()
		dgvDetail = New DataGridView()
		PrintDocument1 = New Printing.PrintDocument()
		PrintPreviewDialog1 = New PrintPreviewDialog()
		MenuStrip1.SuspendLayout()
		GroupBox1.SuspendLayout()
		CType(dgvKeranjang, ComponentModel.ISupportInitialize).BeginInit()
		GroupBox2.SuspendLayout()
		CType(dgvRiwayat, ComponentModel.ISupportInitialize).BeginInit()
		GroupBox3.SuspendLayout()
		CType(dgvDetail, ComponentModel.ISupportInitialize).BeginInit()
		SuspendLayout()
		' 
		' MenuStrip1
		' 
		MenuStrip1.ImageScalingSize = New Size(20, 20)
		MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, PemesananToolStripMenuItem, LogoutToolStripMenuItem})
		MenuStrip1.Location = New Point(0, 0)
		MenuStrip1.Name = "MenuStrip1"
		MenuStrip1.Padding = New Padding(6, 3, 0, 3)
		MenuStrip1.Size = New Size(901, 30)
		MenuStrip1.TabIndex = 0
		MenuStrip1.Text = "MenuStrip1"
		' 
		' MenuToolStripMenuItem
		' 
		MenuToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		MenuToolStripMenuItem.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		MenuToolStripMenuItem.ForeColor = Color.White
		MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
		MenuToolStripMenuItem.Size = New Size(63, 24)
		MenuToolStripMenuItem.Text = "Menu"
		' 
		' PemesananToolStripMenuItem
		' 
		PemesananToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		PemesananToolStripMenuItem.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		PemesananToolStripMenuItem.ForeColor = Color.White
		PemesananToolStripMenuItem.Name = "PemesananToolStripMenuItem"
		PemesananToolStripMenuItem.Size = New Size(103, 24)
		PemesananToolStripMenuItem.Text = "Pemesanan"
		' 
		' LogoutToolStripMenuItem
		' 
		LogoutToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		LogoutToolStripMenuItem.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		LogoutToolStripMenuItem.ForeColor = Color.White
		LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
		LogoutToolStripMenuItem.Size = New Size(73, 24)
		LogoutToolStripMenuItem.Text = "Logout"
		' 
		' Label1
		' 
		Label1.AutoSize = True
		Label1.Location = New Point(6, 40)
		Label1.Name = "Label1"
		Label1.Size = New Size(100, 20)
		Label1.TabIndex = 0
		Label1.Text = "No Pesanan :"
		' 
		' Label2
		' 
		Label2.AutoSize = True
		Label2.Location = New Point(6, 85)
		Label2.Name = "Label2"
		Label2.Size = New Size(140, 20)
		Label2.TabIndex = 1
		Label2.Text = "Nama Pelanggan  :"
		' 
		' Label3
		' 
		Label3.AutoSize = True
		Label3.Location = New Point(6, 129)
		Label3.Name = "Label3"
		Label3.Size = New Size(122, 20)
		Label3.TabIndex = 2
		Label3.Text = "Tanggal Kirim  : "
		' 
		' Label4
		' 
		Label4.AutoSize = True
		Label4.Location = New Point(6, 173)
		Label4.Name = "Label4"
		Label4.Size = New Size(91, 20)
		Label4.TabIndex = 3
		Label4.Text = "Pilih Menu :"
		' 
		' Label5
		' 
		Label5.AutoSize = True
		Label5.Location = New Point(6, 219)
		Label5.Name = "Label5"
		Label5.Size = New Size(79, 20)
		Label5.TabIndex = 4
		Label5.Text = "Harga      :"
		' 
		' Label6
		' 
		Label6.Location = New Point(0, 0)
		Label6.Name = "Label6"
		Label6.Size = New Size(100, 23)
		Label6.TabIndex = 0
		' 
		' txtNoPesanan
		' 
		txtNoPesanan.Location = New Point(137, 33)
		txtNoPesanan.Name = "txtNoPesanan"
		txtNoPesanan.Size = New Size(255, 27)
		txtNoPesanan.TabIndex = 6
		' 
		' dtpTanggal
		' 
		dtpTanggal.Location = New Point(137, 123)
		dtpTanggal.Name = "dtpTanggal"
		dtpTanggal.Size = New Size(255, 27)
		dtpTanggal.TabIndex = 8
		' 
		' cbMenu
		' 
		cbMenu.FormattingEnabled = True
		cbMenu.Location = New Point(137, 171)
		cbMenu.Name = "cbMenu"
		cbMenu.Size = New Size(255, 28)
		cbMenu.TabIndex = 9
		' 
		' GroupBox1
		' 
		GroupBox1.BackColor = Color.Transparent
		GroupBox1.Controls.Add(txtPelanggan)
		GroupBox1.Controls.Add(lblHarga)
		GroupBox1.Controls.Add(btnSimpan)
		GroupBox1.Controls.Add(Label8)
		GroupBox1.Controls.Add(btnHapusItem)
		GroupBox1.Controls.Add(dgvKeranjang)
		GroupBox1.Controls.Add(btnTambah)
		GroupBox1.Controls.Add(txtJumlah)
		GroupBox1.Controls.Add(cbMenu)
		GroupBox1.Controls.Add(dtpTanggal)
		GroupBox1.Controls.Add(txtNoPesanan)
		GroupBox1.Controls.Add(Label5)
		GroupBox1.Controls.Add(Label4)
		GroupBox1.Controls.Add(Label3)
		GroupBox1.Controls.Add(Label2)
		GroupBox1.Controls.Add(Label1)
		GroupBox1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox1.ForeColor = Color.White
		GroupBox1.Location = New Point(11, 48)
		GroupBox1.Name = "GroupBox1"
		GroupBox1.Size = New Size(453, 673)
		GroupBox1.TabIndex = 1
		GroupBox1.TabStop = False
		GroupBox1.Text = "INPUT TRANSAKSI  DAN PESANAN"
		' 
		' txtPelanggan
		' 
		txtPelanggan.Location = New Point(137, 77)
		txtPelanggan.Name = "txtPelanggan"
		txtPelanggan.Size = New Size(255, 27)
		txtPelanggan.TabIndex = 18
		' 
		' lblHarga
		' 
		lblHarga.AutoSize = True
		lblHarga.Location = New Point(137, 219)
		lblHarga.Name = "lblHarga"
		lblHarga.Size = New Size(28, 20)
		lblHarga.TabIndex = 17
		lblHarga.Text = "Rp"
		' 
		' btnSimpan
		' 
		btnSimpan.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnSimpan.FlatAppearance.BorderSize = 0
		btnSimpan.FlatStyle = FlatStyle.Flat
		btnSimpan.Location = New Point(290, 637)
		btnSimpan.Name = "btnSimpan"
		btnSimpan.Size = New Size(155, 29)
		btnSimpan.TabIndex = 16
		btnSimpan.Text = "Simpan Pesanan"
		btnSimpan.UseVisualStyleBackColor = False
		' 
		' Label8
		' 
		Label8.AutoSize = True
		Label8.Location = New Point(6, 605)
		Label8.Name = "Label8"
		Label8.Size = New Size(102, 20)
		Label8.TabIndex = 15
		Label8.Text = "TOTAL : Rp 0 "
		' 
		' btnHapusItem
		' 
		btnHapusItem.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnHapusItem.FlatAppearance.BorderSize = 0
		btnHapusItem.FlatStyle = FlatStyle.Flat
		btnHapusItem.Location = New Point(6, 547)
		btnHapusItem.Name = "btnHapusItem"
		btnHapusItem.Size = New Size(94, 29)
		btnHapusItem.TabIndex = 14
		btnHapusItem.Text = "Hapus Item"
		btnHapusItem.UseVisualStyleBackColor = False
		' 
		' dgvKeranjang
		' 
		dgvKeranjang.BackgroundColor = Color.MidnightBlue
		dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle1.BackColor = Color.Lavender
		DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle1.ForeColor = Color.Black
		DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
		DataGridViewCellStyle1.SelectionForeColor = Color.Black
		DataGridViewCellStyle1.WrapMode = DataGridViewTriState.False
		dgvKeranjang.DefaultCellStyle = DataGridViewCellStyle1
		dgvKeranjang.GridColor = Color.White
		dgvKeranjang.Location = New Point(6, 368)
		dgvKeranjang.Name = "dgvKeranjang"
		dgvKeranjang.RowHeadersWidth = 51
		dgvKeranjang.Size = New Size(386, 157)
		dgvKeranjang.TabIndex = 13
		' 
		' btnTambah
		' 
		btnTambah.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnTambah.FlatAppearance.BorderSize = 0
		btnTambah.FlatStyle = FlatStyle.Flat
		btnTambah.Location = New Point(157, 333)
		btnTambah.Name = "btnTambah"
		btnTambah.Size = New Size(94, 29)
		btnTambah.TabIndex = 12
		btnTambah.Text = "Tambah"
		btnTambah.UseVisualStyleBackColor = False
		' 
		' txtJumlah
		' 
		txtJumlah.Location = New Point(71, 277)
		txtJumlah.Name = "txtJumlah"
		txtJumlah.PlaceholderText = "Jumlah"
		txtJumlah.Size = New Size(255, 27)
		txtJumlah.TabIndex = 11
		txtJumlah.TextAlign = HorizontalAlignment.Center
		' 
		' GroupBox2
		' 
		GroupBox2.BackColor = Color.Transparent
		GroupBox2.Controls.Add(dgvRiwayat)
		GroupBox2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox2.ForeColor = Color.White
		GroupBox2.Location = New Point(517, 48)
		GroupBox2.Name = "GroupBox2"
		GroupBox2.Size = New Size(321, 227)
		GroupBox2.TabIndex = 2
		GroupBox2.TabStop = False
		GroupBox2.Text = "RIWAYAT "
		' 
		' dgvRiwayat
		' 
		dgvRiwayat.BackgroundColor = Color.MidnightBlue
		dgvRiwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle2.BackColor = Color.Lavender
		DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle2.ForeColor = Color.Black
		DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
		DataGridViewCellStyle2.SelectionForeColor = Color.Black
		DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
		dgvRiwayat.DefaultCellStyle = DataGridViewCellStyle2
		dgvRiwayat.GridColor = Color.White
		dgvRiwayat.Location = New Point(6, 27)
		dgvRiwayat.Name = "dgvRiwayat"
		dgvRiwayat.RowHeadersWidth = 51
		dgvRiwayat.Size = New Size(309, 195)
		dgvRiwayat.TabIndex = 0
		' 
		' GroupBox3
		' 
		GroupBox3.BackColor = Color.Transparent
		GroupBox3.Controls.Add(btnCetak)
		GroupBox3.Controls.Add(dgvDetail)
		GroupBox3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox3.ForeColor = Color.White
		GroupBox3.Location = New Point(517, 312)
		GroupBox3.Name = "GroupBox3"
		GroupBox3.Size = New Size(321, 403)
		GroupBox3.TabIndex = 3
		GroupBox3.TabStop = False
		GroupBox3.Text = "DETAIL "
		' 
		' btnCetak
		' 
		btnCetak.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnCetak.FlatAppearance.BorderSize = 0
		btnCetak.FlatStyle = FlatStyle.Flat
		btnCetak.Location = New Point(50, 344)
		btnCetak.Name = "btnCetak"
		btnCetak.Size = New Size(194, 29)
		btnCetak.TabIndex = 1
		btnCetak.Text = "Cetak Struk"
		btnCetak.UseVisualStyleBackColor = False
		' 
		' dgvDetail
		' 
		dgvDetail.BackgroundColor = Color.MidnightBlue
		dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle3.BackColor = Color.Lavender
		DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle3.ForeColor = Color.Black
		DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
		DataGridViewCellStyle3.SelectionForeColor = Color.Black
		DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
		dgvDetail.DefaultCellStyle = DataGridViewCellStyle3
		dgvDetail.GridColor = Color.White
		dgvDetail.Location = New Point(6, 27)
		dgvDetail.Name = "dgvDetail"
		dgvDetail.RowHeadersWidth = 51
		dgvDetail.Size = New Size(309, 307)
		dgvDetail.TabIndex = 0
		' 
		' PrintDocument1
		' 
		' 
		' PrintPreviewDialog1
		' 
		PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
		PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
		PrintPreviewDialog1.ClientSize = New Size(400, 300)
		PrintPreviewDialog1.Enabled = True
		PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
		PrintPreviewDialog1.Name = "PrintPreviewDialog1"
		PrintPreviewDialog1.Visible = False
		' 
		' FormPemesanan
		' 
		AutoScaleDimensions = New SizeF(8F, 20F)
		AutoScaleMode = AutoScaleMode.Font
		BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(60))
		ClientSize = New Size(901, 793)
		Controls.Add(GroupBox3)
		Controls.Add(GroupBox2)
		Controls.Add(GroupBox1)
		Controls.Add(MenuStrip1)
		MainMenuStrip = MenuStrip1
		Name = "FormPemesanan"
		Text = "FormPemesanan"
		MenuStrip1.ResumeLayout(False)
		MenuStrip1.PerformLayout()
		GroupBox1.ResumeLayout(False)
		GroupBox1.PerformLayout()
		CType(dgvKeranjang, ComponentModel.ISupportInitialize).EndInit()
		GroupBox2.ResumeLayout(False)
		CType(dgvRiwayat, ComponentModel.ISupportInitialize).EndInit()
		GroupBox3.ResumeLayout(False)
		CType(dgvDetail, ComponentModel.ISupportInitialize).EndInit()
		ResumeLayout(False)
		PerformLayout()
	End Sub

	Friend WithEvents MenuStrip1 As MenuStrip
	Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents PemesananToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents Label1 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents Label3 As Label
	Friend WithEvents Label4 As Label
	Friend WithEvents Label5 As Label
	Friend WithEvents Label6 As Label
	Friend WithEvents lblHarga As Label
	Friend WithEvents Label8 As Label
	Friend WithEvents txtNoPesanan As TextBox
	Friend WithEvents dtpTanggal As DateTimePicker
	Friend WithEvents cbMenu As ComboBox
	Friend WithEvents txtJumlah As TextBox
	Friend WithEvents GroupBox1 As GroupBox
	Friend WithEvents GroupBox2 As GroupBox
	Friend WithEvents GroupBox3 As GroupBox
	Friend WithEvents btnTambah As Button
	Friend WithEvents btnHapusItem As Button
	Friend WithEvents btnSimpan As Button
	Friend WithEvents btnCetak As Button
	Friend WithEvents dgvKeranjang As DataGridView
	Friend WithEvents dgvRiwayat As DataGridView
	Friend WithEvents dgvDetail As DataGridView
	Friend WithEvents PrintDocument1 As Printing.PrintDocument
	Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
	Friend WithEvents txtPelanggan As TextBox
End Class
