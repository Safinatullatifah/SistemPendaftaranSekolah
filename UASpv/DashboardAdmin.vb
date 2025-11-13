' Wajib ada di paling atas
Imports MySql.Data.MySqlClient

Public Class DashboardAdmin

    Private Sub DashboardAdmin_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Text = "Dashboard Admin - Pendaftaran Siswa"
        LoadDataSiswa()
    End Sub

    Private Sub LoadDataSiswa()
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "SELECT nisn, nama_lengkap, asal_sekolah, jalur_pendaftaran, peminatan, status_pendaftaran FROM tb_siswa"
            Try
                Dim da As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvSiswa.DataSource = dt
                AturLebarKolom()
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data siswa: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub AturLebarKolom()
        Try
            dgvSiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgvSiswa.Columns("nama_lengkap").Width = 200
            dgvSiswa.Columns("asal_sekolah").Width = 180
        Catch ex As Exception
            Console.WriteLine("Error atur kolom: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadDataSiswa()
        txtSearch.Text = ""
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim frmLogin As New LoginAdmin()
            frmLogin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Try
            Dim dt As DataTable = CType(dgvSiswa.DataSource, DataTable)
            If dt IsNot Nothing Then
                Dim filter As String = String.Format("nama_lengkap LIKE '%{0}%' OR nisn LIKE '%{0}%'", txtSearch.Text)
                dt.DefaultView.RowFilter = filter
            End If
        Catch ex As Exception
            Console.WriteLine("Error filtering data: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvSiswa_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSiswa.CellDoubleClick
        If e.RowIndex >= 0 Then
            Dim nisnSiswa As String = dgvSiswa.Rows(e.RowIndex).Cells("nisn").Value.ToString()

            ' Buka FormDetailSiswa dan kirim NISN
            Dim frmDetail As New FormDetailSiswa(nisnSiswa)
            frmDetail.ShowDialog()

            ' Setelah form detail ditutup, refresh data
            LoadDataSiswa()
        End If
    End Sub
End Class