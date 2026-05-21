<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenu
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
		components = New ComponentModel.Container()
		Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
		Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
		Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
		MenuStrip1 = New MenuStrip()
		MenuToolStripMenuItem = New ToolStripMenuItem()
		PemesananToolStripMenuItem = New ToolStripMenuItem()
		LogoutToolStripMenuItem = New ToolStripMenuItem()
		GroupBox1 = New GroupBox()
		cbKategori = New ComboBox()
		txtHarga = New TextBox()
		txtNama = New TextBox()
		Label3 = New Label()
		Label2 = New Label()
		Label1 = New Label()
		btnSimpan = New Button()
		btnUbah = New Button()
		btnHapus = New Button()
		btnBatal = New Button()
		Label4 = New Label()
		txtSearch = New TextBox()
		GroupBox2 = New GroupBox()
		dgvMenu = New DataGridView()
		ErrorProvider1 = New ErrorProvider(components)
		GroupBox3 = New GroupBox()
		dgvRiwayat = New DataGridView()
		MenuStrip1.SuspendLayout()
		GroupBox1.SuspendLayout()
		GroupBox2.SuspendLayout()
		CType(dgvMenu, ComponentModel.ISupportInitialize).BeginInit()
		CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
		GroupBox3.SuspendLayout()
		CType(dgvRiwayat, ComponentModel.ISupportInitialize).BeginInit()
		SuspendLayout()
		' 
		' MenuStrip1
		' 
		MenuStrip1.ImageScalingSize = New Size(20, 20)
		MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, PemesananToolStripMenuItem, LogoutToolStripMenuItem})
		MenuStrip1.Location = New Point(0, 0)
		MenuStrip1.Name = "MenuStrip1"
		MenuStrip1.Padding = New Padding(6, 3, 0, 3)
		MenuStrip1.Size = New Size(883, 30)
		MenuStrip1.TabIndex = 0
		MenuStrip1.Text = "MenuStrip1"
		' 
		' MenuToolStripMenuItem
		' 
		MenuToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		MenuToolStripMenuItem.ForeColor = Color.White
		MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
		MenuToolStripMenuItem.Size = New Size(60, 24)
		MenuToolStripMenuItem.Text = "Menu"
		' 
		' PemesananToolStripMenuItem
		' 
		PemesananToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		PemesananToolStripMenuItem.ForeColor = Color.White
		PemesananToolStripMenuItem.Name = "PemesananToolStripMenuItem"
		PemesananToolStripMenuItem.Size = New Size(97, 24)
		PemesananToolStripMenuItem.Text = "Pemesanan"
		' 
		' LogoutToolStripMenuItem
		' 
		LogoutToolStripMenuItem.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(45))
		LogoutToolStripMenuItem.ForeColor = Color.White
		LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
		LogoutToolStripMenuItem.Size = New Size(70, 24)
		LogoutToolStripMenuItem.Text = "Logout"
		' 
		' GroupBox1
		' 
		GroupBox1.BackColor = Color.Transparent
		GroupBox1.Controls.Add(cbKategori)
		GroupBox1.Controls.Add(txtHarga)
		GroupBox1.Controls.Add(txtNama)
		GroupBox1.Controls.Add(Label3)
		GroupBox1.Controls.Add(Label2)
		GroupBox1.Controls.Add(Label1)
		GroupBox1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox1.ForeColor = Color.White
		GroupBox1.Location = New Point(11, 53)
		GroupBox1.Name = "GroupBox1"
		GroupBox1.Size = New Size(441, 165)
		GroupBox1.TabIndex = 1
		GroupBox1.TabStop = False
		GroupBox1.Text = "Input Data Menu"
		GroupBox1.UseWaitCursor = True
		' 
		' cbKategori
		' 
		cbKategori.DropDownStyle = ComboBoxStyle.DropDownList
		cbKategori.FormattingEnabled = True
		cbKategori.Location = New Point(133, 79)
		cbKategori.Name = "cbKategori"
		cbKategori.Size = New Size(251, 28)
		cbKategori.TabIndex = 5
		cbKategori.UseWaitCursor = True
		' 
		' txtHarga
		' 
		txtHarga.Location = New Point(133, 125)
		txtHarga.Name = "txtHarga"
		txtHarga.Size = New Size(251, 27)
		txtHarga.TabIndex = 4
		txtHarga.Text = " "
		txtHarga.TextAlign = HorizontalAlignment.Right
		txtHarga.UseWaitCursor = True
		' 
		' txtNama
		' 
		txtNama.Location = New Point(133, 37)
		txtNama.Name = "txtNama"
		txtNama.Size = New Size(251, 27)
		txtNama.TabIndex = 3
		txtNama.UseWaitCursor = True
		' 
		' Label3
		' 
		Label3.AutoSize = True
		Label3.Location = New Point(6, 132)
		Label3.Name = "Label3"
		Label3.Size = New Size(75, 20)
		Label3.TabIndex = 2
		Label3.Text = "Harga     :"
		Label3.UseWaitCursor = True
		' 
		' Label2
		' 
		Label2.AutoSize = True
		Label2.Location = New Point(6, 87)
		Label2.Name = "Label2"
		Label2.Size = New Size(81, 20)
		Label2.TabIndex = 1
		Label2.Text = "Kategori  :"
		Label2.UseWaitCursor = True
		' 
		' Label1
		' 
		Label1.AutoSize = True
		Label1.Location = New Point(6, 40)
		Label1.Name = "Label1"
		Label1.Size = New Size(103, 20)
		Label1.TabIndex = 0
		Label1.Text = "Nama Menu :"
		Label1.UseWaitCursor = True
		' 
		' btnSimpan
		' 
		btnSimpan.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnSimpan.BackgroundImageLayout = ImageLayout.None
		btnSimpan.FlatAppearance.BorderSize = 0
		btnSimpan.FlatStyle = FlatStyle.Flat
		btnSimpan.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnSimpan.ForeColor = Color.White
		btnSimpan.Location = New Point(11, 243)
		btnSimpan.Name = "btnSimpan"
		btnSimpan.Size = New Size(94, 29)
		btnSimpan.TabIndex = 2
		btnSimpan.Text = "Simpan "
		btnSimpan.UseVisualStyleBackColor = False
		' 
		' btnUbah
		' 
		btnUbah.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnUbah.FlatAppearance.BorderSize = 0
		btnUbah.FlatStyle = FlatStyle.Flat
		btnUbah.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnUbah.ForeColor = Color.White
		btnUbah.Location = New Point(129, 243)
		btnUbah.Name = "btnUbah"
		btnUbah.Size = New Size(94, 29)
		btnUbah.TabIndex = 3
		btnUbah.Text = "Ubah"
		btnUbah.UseVisualStyleBackColor = False
		' 
		' btnHapus
		' 
		btnHapus.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnHapus.FlatAppearance.BorderSize = 0
		btnHapus.FlatStyle = FlatStyle.Flat
		btnHapus.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnHapus.ForeColor = Color.White
		btnHapus.Location = New Point(246, 243)
		btnHapus.Name = "btnHapus"
		btnHapus.Size = New Size(94, 29)
		btnHapus.TabIndex = 4
		btnHapus.Text = "Hapus"
		btnHapus.UseVisualStyleBackColor = False
		' 
		' btnBatal
		' 
		btnBatal.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnBatal.FlatAppearance.BorderSize = 0
		btnBatal.FlatStyle = FlatStyle.Flat
		btnBatal.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnBatal.ForeColor = Color.White
		btnBatal.Location = New Point(359, 243)
		btnBatal.Name = "btnBatal"
		btnBatal.Size = New Size(94, 29)
		btnBatal.TabIndex = 5
		btnBatal.Text = "Batal"
		btnBatal.UseVisualStyleBackColor = False
		' 
		' Label4
		' 
		Label4.AutoSize = True
		Label4.BackColor = Color.Transparent
		Label4.ForeColor = Color.White
		Label4.Location = New Point(17, 307)
		Label4.Name = "Label4"
		Label4.Size = New Size(78, 20)
		Label4.TabIndex = 6
		Label4.Text = "Cari Data :"
		' 
		' txtSearch
		' 
		txtSearch.Location = New Point(145, 303)
		txtSearch.Name = "txtSearch"
		txtSearch.Size = New Size(251, 27)
		txtSearch.TabIndex = 7
		' 
		' GroupBox2
		' 
		GroupBox2.BackColor = Color.Transparent
		GroupBox2.Controls.Add(dgvMenu)
		GroupBox2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox2.ForeColor = Color.White
		GroupBox2.Location = New Point(18, 379)
		GroupBox2.Name = "GroupBox2"
		GroupBox2.Size = New Size(531, 179)
		GroupBox2.TabIndex = 8
		GroupBox2.TabStop = False
		GroupBox2.Text = "Data Menu"
		' 
		' dgvMenu
		' 
		dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
		dgvMenu.BackgroundColor = Color.MidnightBlue
		dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle1.BackColor = Color.Lavender
		DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle1.ForeColor = Color.Black
		DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
		DataGridViewCellStyle1.SelectionForeColor = Color.Black
		DataGridViewCellStyle1.WrapMode = DataGridViewTriState.False
		dgvMenu.DefaultCellStyle = DataGridViewCellStyle1
		dgvMenu.GridColor = Color.White
		dgvMenu.Location = New Point(6, 27)
		dgvMenu.Name = "dgvMenu"
		dgvMenu.RowHeadersWidth = 51
		dgvMenu.Size = New Size(519, 147)
		dgvMenu.TabIndex = 0
		' 
		' ErrorProvider1
		' 
		ErrorProvider1.ContainerControl = Me
		' 
		' GroupBox3
		' 
		GroupBox3.BackColor = Color.Transparent
		GroupBox3.Controls.Add(dgvRiwayat)
		GroupBox3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox3.ForeColor = Color.White
		GroupBox3.Location = New Point(480, 53)
		GroupBox3.Name = "GroupBox3"
		GroupBox3.Size = New Size(321, 227)
		GroupBox3.TabIndex = 9
		GroupBox3.TabStop = False
		GroupBox3.Text = "RIWAYAT "
		' 
		' dgvRiwayat
		' 
		dgvRiwayat.BackgroundColor = Color.MidnightBlue
		DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle2.BackColor = Color.Lavender
		DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
		DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
		DataGridViewCellStyle2.SelectionForeColor = Color.Black
		DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
		dgvRiwayat.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
		dgvRiwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
		DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
		DataGridViewCellStyle3.BackColor = Color.Moccasin
		DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		DataGridViewCellStyle3.ForeColor = Color.White
		DataGridViewCellStyle3.SelectionBackColor = SystemColors.MenuHighlight
		DataGridViewCellStyle3.SelectionForeColor = Color.Black
		DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
		dgvRiwayat.DefaultCellStyle = DataGridViewCellStyle3
		dgvRiwayat.GridColor = Color.White
		dgvRiwayat.Location = New Point(6, 27)
		dgvRiwayat.Name = "dgvRiwayat"
		dgvRiwayat.RowHeadersWidth = 51
		dgvRiwayat.Size = New Size(309, 195)
		dgvRiwayat.TabIndex = 0
		' 
		' FormMenu
		' 
		AutoScaleDimensions = New SizeF(8F, 20F)
		AutoScaleMode = AutoScaleMode.Font
		BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(60))
		ClientSize = New Size(883, 607)
		Controls.Add(GroupBox3)
		Controls.Add(GroupBox2)
		Controls.Add(txtSearch)
		Controls.Add(Label4)
		Controls.Add(btnBatal)
		Controls.Add(btnHapus)
		Controls.Add(btnUbah)
		Controls.Add(btnSimpan)
		Controls.Add(GroupBox1)
		Controls.Add(MenuStrip1)
		MainMenuStrip = MenuStrip1
		Name = "FormMenu"
		Text = "FormMenu"
		MenuStrip1.ResumeLayout(False)
		MenuStrip1.PerformLayout()
		GroupBox1.ResumeLayout(False)
		GroupBox1.PerformLayout()
		GroupBox2.ResumeLayout(False)
		CType(dgvMenu, ComponentModel.ISupportInitialize).EndInit()
		CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
		GroupBox3.ResumeLayout(False)
		CType(dgvRiwayat, ComponentModel.ISupportInitialize).EndInit()
		ResumeLayout(False)
		PerformLayout()
	End Sub

	Friend WithEvents MenuStrip1 As MenuStrip
	Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents PemesananToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
	Friend WithEvents GroupBox1 As GroupBox
	Friend WithEvents cbKategori As ComboBox
	Friend WithEvents txtHarga As TextBox
	Friend WithEvents txtNama As TextBox
	Friend WithEvents Label3 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents Label1 As Label
	Friend WithEvents btnSimpan As Button
	Friend WithEvents btnUbah As Button
	Friend WithEvents btnHapus As Button
	Friend WithEvents btnBatal As Button
	Friend WithEvents Label4 As Label
	Friend WithEvents txtSearch As TextBox
	Friend WithEvents GroupBox2 As GroupBox
	Friend WithEvents dgvMenu As DataGridView
	Friend WithEvents ErrorProvider1 As ErrorProvider
	Friend WithEvents GroupBox3 As GroupBox
	Friend WithEvents dgvRiwayat As DataGridView
End Class
