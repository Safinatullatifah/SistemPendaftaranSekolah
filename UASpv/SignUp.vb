Imports MySql.Data.MySqlClient

Public Class SignUp

    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        ' 1. Validasi Input
        If String.IsNullOrEmpty(txtNISN.Text) Or
           String.IsNullOrEmpty(txtNama.Text) Or
           String.IsNullOrEmpty(txtAsalSekolah.Text) Or
           String.IsNullOrEmpty(txtPassword.Text) Then

            MessageBox.Show("Semua kolom (NISN, Nama, Asal Sekolah, Password) wajib diisi.", "Data Tidak Lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 2. Proses Insert ke Database
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub

            ' Query ini HANYA insert data untuk akun baru
            Dim query As String = "INSERT INTO tb_siswa (nisn, password, nama_lengkap, asal_sekolah) " &
                                 "VALUES (@nisn, @password, @nama, @asal)"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", txtNISN.Text)
                cmd.Parameters.AddWithValue("@password", txtPassword.Text) ' Nanti kita bisa perbaiki dengan Hashing
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@asal", txtAsalSekolah.Text)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Akun berhasil dibuat! Silakan login.", "Registrasi Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Pindah ke form LoginSiswa
                Dim frmLoginSiswa As New LoginSiswa()
                frmLoginSiswa.Show()
                Me.Close()

            Catch ex As MySqlException
                If ex.Number = 1062 Then ' Error Duplikat Primary Key (NISN sudah ada)
                    MessageBox.Show("NISN ini sudah terdaftar. Silakan login.", "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    MessageBox.Show("Gagal mendaftar: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ' Kembali ke LandingPage
        Dim frmLanding As New LandingPage()
        frmLanding.Show()
        Me.Close()
    End Sub
End Class