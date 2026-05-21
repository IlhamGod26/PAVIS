Public Class FormLogin

	Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		Me.Text = "Sistem Catering - Login"
		Me.StartPosition = FormStartPosition.CenterScreen
		Me.FormBorderStyle = FormBorderStyle.FixedSingle
		Me.MaximizeBox = False
		Me.Size = New Size(800, 600)

		' Cek koneksi database
		If Not ConnectionModule.TestConnection() Then
			Me.Close()
		End If
	End Sub

	Private Sub btnLoginAdmin_Click(sender As Object, e As EventArgs) Handles btnLoginAdmin.Click
		Dim user As String = txtUsername.Text.Trim()
		Dim pass As String = txtPassword.Text.Trim()

		If user = "" OrElse pass = "" Then
			MessageBox.Show("Username dan password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			txtUsername.Focus()
			Return
		End If

		If DataModule.Login(user, pass) Then
			MessageBox.Show("Selamat datang, " & SessionModule.NamaLengkap & vbCrLf & "Role: " & SessionModule.Role.ToUpper(), "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

			' Pindah ke FormMenu dan sembunyikan FormLogin
			FormMenu.Show()
			Me.Hide()
		Else
			MessageBox.Show("Username atau password salah. Silakan coba lagi.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
			txtPassword.Clear()
			txtUsername.Focus()
		End If
	End Sub

	Private Sub btnLoginKasir_Click(sender As Object, e As EventArgs) Handles btnLoginKasir.Click
		SessionModule.IdUser = 0
		SessionModule.Username = "kasir"
		SessionModule.NamaLengkap = "Kasir"
		SessionModule.Role = "kasir"

		MessageBox.Show("Login sebagai Kasir berhasil.", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

		' Pindah ke FormPemesanan dan sembunyikan FormLogin
		FormPemesanan.Show()
		Me.Hide()
	End Sub

	Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress
		If ValidationModule.IsEnterKey(e) Then
			e.Handled = True
			btnLoginAdmin.PerformClick()
		End If
	End Sub

	Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress
		If ValidationModule.IsEnterKey(e) Then
			e.Handled = True
			txtPassword.Focus()
		End If
	End Sub

	' ==========================================================
	' MEMATIKAN APLIKASI SAAT DISILANG MERAH (X)
	' ==========================================================
	Private Sub FormLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
		Application.Exit()
	End Sub

	Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

	End Sub
End Class