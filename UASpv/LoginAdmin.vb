Imports MySql.Data.MySqlClient

Public Class LoginAdmin

    Private Sub btnSignInAdmin_Click(sender As Object, e As EventArgs) Handles btnSignInAdmin.Click
        If String.IsNullOrEmpty(txtUsernameAdmin.Text) Or String.IsNullOrEmpty(txtPasswordAdmin.Text) Then
            MessageBox.Show("Username dan Password wajib diisi.", "Input Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub

            Dim query As String = "SELECT nama_lengkap FROM tb_admin WHERE username = @user AND password = @pass"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@user", txtUsernameAdmin.Text)
                cmd.Parameters.AddWithValue("@pass", txtPasswordAdmin.Text)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then
                    ' --- LOGIN BERHASIL ---
                    Dim namaAdmin As String = result.ToString()
                    MessageBox.Show($"Selamat datang, {namaAdmin}!", "Login Admin Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Buka Dashboard Admin
                    Dim frmDashboard As New DashboardAdmin()
                    frmDashboard.Show()
                    Me.Hide()
                Else
                    ' --- LOGIN GAGAL ---
                    MessageBox.Show("Username atau Password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal login: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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