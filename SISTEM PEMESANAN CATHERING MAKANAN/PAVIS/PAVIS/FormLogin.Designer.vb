<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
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
		Label1 = New Label()
		Label2 = New Label()
		GroupBox1 = New GroupBox()
		txtPassword = New TextBox()
		txtUsername = New TextBox()
		Label4 = New Label()
		Label3 = New Label()
		btnLoginAdmin = New Button()
		btnLoginKasir = New Button()
		Label5 = New Label()
		Label6 = New Label()
		Label7 = New Label()
		GroupBox1.SuspendLayout()
		SuspendLayout()
		' 
		' Label1
		' 
		Label1.AutoSize = True
		Label1.BackColor = Color.Transparent
		Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		Label1.ForeColor = Color.White
		Label1.Location = New Point(85, 12)
		Label1.Name = "Label1"
		Label1.Size = New Size(298, 25)
		Label1.TabIndex = 0
		Label1.Text = "SISTEM PEMESANAN CATERING"
		' 
		' Label2
		' 
		Label2.AutoSize = True
		Label2.BackColor = Color.Transparent
		Label2.ForeColor = Color.White
		Label2.Location = New Point(144, 51)
		Label2.Name = "Label2"
		Label2.Size = New Size(174, 20)
		Label2.TabIndex = 1
		Label2.Text = "Silakan pilih akses masuk"
		' 
		' GroupBox1
		' 
		GroupBox1.BackColor = Color.Transparent
		GroupBox1.Controls.Add(txtPassword)
		GroupBox1.Controls.Add(txtUsername)
		GroupBox1.Controls.Add(Label4)
		GroupBox1.Controls.Add(Label3)
		GroupBox1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		GroupBox1.ForeColor = Color.White
		GroupBox1.Location = New Point(79, 89)
		GroupBox1.Name = "GroupBox1"
		GroupBox1.Size = New Size(286, 161)
		GroupBox1.TabIndex = 2
		GroupBox1.TabStop = False
		GroupBox1.Text = "Masuk sebagai Admin"
		GroupBox1.UseWaitCursor = True
		' 
		' txtPassword
		' 
		txtPassword.Location = New Point(112, 75)
		txtPassword.Name = "txtPassword"
		txtPassword.PasswordChar = "*"c
		txtPassword.Size = New Size(125, 27)
		txtPassword.TabIndex = 3
		txtPassword.UseWaitCursor = True
		' 
		' txtUsername
		' 
		txtUsername.Location = New Point(112, 35)
		txtUsername.Name = "txtUsername"
		txtUsername.Size = New Size(125, 27)
		txtUsername.TabIndex = 2
		txtUsername.UseWaitCursor = True
		' 
		' Label4
		' 
		Label4.AutoSize = True
		Label4.Location = New Point(6, 83)
		Label4.Name = "Label4"
		Label4.Size = New Size(84, 20)
		Label4.TabIndex = 1
		Label4.Text = "Password :"
		Label4.UseWaitCursor = True
		' 
		' Label3
		' 
		Label3.AutoSize = True
		Label3.Location = New Point(6, 37)
		Label3.Name = "Label3"
		Label3.Size = New Size(88, 20)
		Label3.TabIndex = 0
		Label3.Text = "Username :"
		Label3.UseWaitCursor = True
		' 
		' btnLoginAdmin
		' 
		btnLoginAdmin.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnLoginAdmin.FlatAppearance.BorderSize = 0
		btnLoginAdmin.FlatStyle = FlatStyle.Flat
		btnLoginAdmin.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnLoginAdmin.ForeColor = Color.White
		btnLoginAdmin.Location = New Point(79, 256)
		btnLoginAdmin.Name = "btnLoginAdmin"
		btnLoginAdmin.Size = New Size(286, 29)
		btnLoginAdmin.TabIndex = 3
		btnLoginAdmin.Text = "Masuk Admin"
		btnLoginAdmin.UseVisualStyleBackColor = False
		' 
		' btnLoginKasir
		' 
		btnLoginKasir.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(192))
		btnLoginKasir.FlatAppearance.BorderSize = 0
		btnLoginKasir.FlatStyle = FlatStyle.Flat
		btnLoginKasir.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
		btnLoginKasir.ForeColor = Color.White
		btnLoginKasir.Location = New Point(79, 336)
		btnLoginKasir.Name = "btnLoginKasir"
		btnLoginKasir.Size = New Size(286, 29)
		btnLoginKasir.TabIndex = 4
		btnLoginKasir.Text = "Masuk sebagai Kasir"
		btnLoginKasir.UseVisualStyleBackColor = False
		' 
		' Label5
		' 
		Label5.AutoSize = True
		Label5.ForeColor = Color.White
		Label5.Location = New Point(201, 301)
		Label5.Name = "Label5"
		Label5.Size = New Size(38, 20)
		Label5.TabIndex = 5
		Label5.Text = "atau"
		' 
		' Label6
		' 
		Label6.AutoSize = True
		Label6.ForeColor = Color.White
		Label6.Location = New Point(254, 301)
		Label6.Name = "Label6"
		Label6.Size = New Size(33, 20)
		Label6.TabIndex = 6
		Label6.Text = "───"
		' 
		' Label7
		' 
		Label7.AutoSize = True
		Label7.ForeColor = Color.White
		Label7.Location = New Point(155, 301)
		Label7.Name = "Label7"
		Label7.Size = New Size(33, 20)
		Label7.TabIndex = 7
		Label7.Text = "───"
		' 
		' FormLogin
		' 
		AutoScaleDimensions = New SizeF(8.0F, 20.0F)
		AutoScaleMode = AutoScaleMode.Font
		BackColor = Color.FromArgb(CByte(26), CByte(35), CByte(60))
		ClientSize = New Size(456, 368)
		Controls.Add(Label7)
		Controls.Add(Label6)
		Controls.Add(Label5)
		Controls.Add(btnLoginKasir)
		Controls.Add(btnLoginAdmin)
		Controls.Add(GroupBox1)
		Controls.Add(Label2)
		Controls.Add(Label1)
		FormBorderStyle = FormBorderStyle.FixedToolWindow
		MaximizeBox = False
		Name = "FormLogin"
		StartPosition = FormStartPosition.CenterScreen
		Text = "FormLogin"
		GroupBox1.ResumeLayout(False)
		GroupBox1.PerformLayout()
		ResumeLayout(False)
		PerformLayout()
	End Sub

	Friend WithEvents Label1 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents GroupBox1 As GroupBox
	Friend WithEvents Label4 As Label
	Friend WithEvents Label3 As Label
	Friend WithEvents txtPassword As TextBox
	Friend WithEvents txtUsername As TextBox
	Friend WithEvents btnLoginAdmin As Button
	Friend WithEvents btnLoginKasir As Button
	Friend WithEvents Label5 As Label
	Friend WithEvents Label6 As Label
	Friend WithEvents Label7 As Label
End Class
