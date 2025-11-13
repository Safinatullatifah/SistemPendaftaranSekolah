Imports MySql.Data.MySqlClient

Public Class LoginSiswa

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        If String.IsNullOrEmpty(txtNISN.Text) Or String.IsNullOrEmpty(txtPassword.Text) Then
            MessageBox.Show("NISN dan Password wajib diisi.", "Input Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub

            Dim query As String = "SELECT nama_lengkap FROM tb_siswa WHERE nisn = @nisn AND password = @password"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", txtNISN.Text)
                cmd.Parameters.AddWithValue("@password", txtPassword.Text)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    ' --- LOGIN BERHASIL ---
                    Dim namaSiswa As String = result.ToString()
                    MessageBox.Show($"Selamat datang kembali, {namaSiswa}!", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Buka Dashboard Siswa dan KIRIM data nama & nisn
                    Dim frmDashboard As New DashboardSiswa(namaSiswa, txtNISN.Text)
                    frmDashboard.Show()
                    Me.Hide()

                Else
                    ' --- LOGIN GAGAL ---
                    MessageBox.Show("NISN atau Password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show("Gagal login: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub lblBelumPunyaAkun_Click(sender As Object, e As EventArgs) Handles lblBelumPunyaAkun.Click
        ' Pindah ke form SignUp
        Dim frmSignUp As New SignUp()
        frmSignUp.Show()
        Me.Close()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Kembali ke LandingPage
        Dim frmLanding As New LandingPage()
        frmLanding.Show()
        Me.Close()
    End Sub

    Private Sub LoginSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class