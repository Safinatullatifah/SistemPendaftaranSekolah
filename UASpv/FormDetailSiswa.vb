' =========================================================================
' WAJIB ADA DI PALING ATAS
' =========================================================================
Imports MySql.Data.MySqlClient
Imports System.IO             ' Untuk mengambil file gambar & cek file
Imports System.Diagnostics    ' Untuk membuka file PDF
Imports System.Globalization  ' Untuk format tanggal

Public Class FormDetailSiswa

    ' =========================================================================
    ' Variabel Global
    ' =========================================================================
    Private _nisnTarget As String
    Private _isEditMode As Boolean = False

    ' Variabel untuk menyimpan path file dari database
    Private _pathFoto As String = ""
    Private _pathRapor As String = ""
    Private _pathKK As String = ""
    Private _pathKTPWali As String = ""
    Private _pathSertifikat As String = "" ' Ganti nama tombol 'Lihat' di desainmu

    ' =========================================================================
    ' 1. CONSTRUCTOR (Pintu Masuk)
    ' =========================================================================
    Public Sub New(nisn As String)
        InitializeComponent()
        _nisnTarget = nisn
    End Sub

    ' =========================================================================
    ' 2. SAAT FORM DIBUKA (FORM LOAD)
    ' =========================================================================
    Private Sub FormDetailSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Detail Siswa - " & _nisnTarget
        LoadSiswaData()
        SetControlsReadOnly(True) ' Kunci form saat pertama dibuka
    End Sub

#Region "Mode Tampilan (Edit/Read-Only)"
    Private Sub SetControlsReadOnly(isReadOnly As Boolean)
        txtNama.ReadOnly = isReadOnly
        txtNISN.ReadOnly = isReadOnly
        txtAsalSekolah.ReadOnly = isReadOnly
        txtJenisKelamin.ReadOnly = isReadOnly
        txtTanggalLahir.ReadOnly = isReadOnly
        txtNamaAyah.ReadOnly = isReadOnly
        txtNamaIbu.ReadOnly = isReadOnly
        txtNilaiRapor.ReadOnly = isReadOnly

        ' ComboBox diatur 'Enabled' nya
        cmbJalur.Enabled = Not isReadOnly
        cmbPeminatan.Enabled = Not isReadOnly

        If isReadOnly Then
            btnEdit.Text = "Edit Data"
            _isEditMode = False
        Else
            btnEdit.Text = "Simpan Perubahan"
            _isEditMode = True
        End If
    End Sub
#End Region

#Region "Memuat & Menyimpan Data (CRUD)"
    ' =========================================================================
    ' 4. FUNGSI UTAMA: MENGAMBIL SEMUA DATA SISWA DARI DB
    ' =========================================================================
    Private Sub LoadSiswaData()
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "SELECT * FROM tb_siswa WHERE nisn = @nisn"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", _nisnTarget)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    ' === 1. ISI SEMUA TEXTBOX ===
                    txtNama.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_lengkap")), "", reader.GetString("nama_lengkap"))
                    txtNISN.Text = reader.GetString("nisn")
                    txtAsalSekolah.Text = If(reader.IsDBNull(reader.GetOrdinal("asal_sekolah")), "", reader.GetString("asal_sekolah"))
                    txtJenisKelamin.Text = If(reader.IsDBNull(reader.GetOrdinal("jenis_kelamin")), "", reader.GetString("jenis_kelamin"))
                    txtTanggalLahir.Text = If(reader.IsDBNull(reader.GetOrdinal("tanggal_lahir")), "", reader.GetDateTime("tanggal_lahir").ToString("dd MMMM yyyy"))
                    txtNamaAyah.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_ayah")), "", reader.GetString("nama_ayah"))
                    txtNamaIbu.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_ibu")), "", reader.GetString("nama_ibu"))
                    txtNilaiRapor.Text = If(reader.IsDBNull(reader.GetOrdinal("rata_nilai_rapor")), "", reader.GetString("rata_nilai_rapor"))

                    ' === 2. ISI COMBOBOX ===
                    cmbJalur.Text = If(reader.IsDBNull(reader.GetOrdinal("jalur_pendaftaran")), "", reader.GetString("jalur_pendaftaran"))
                    cmbPeminatan.Text = If(reader.IsDBNull(reader.GetOrdinal("peminatan")), "", reader.GetString("peminatan"))

                    ' === 3. ISI STATUS ===
                    lblCurrentStatus.Text = If(reader.IsDBNull(reader.GetOrdinal("status_pendaftaran")), "Belum Diverifikasi", reader.GetString("status_pendaftaran").ToUpper)

                    ' === 4. PROSES 5 BERKAS (FOTO & 4 PDF) ===
                    btnLihatRapor.Enabled = False
                    btnLihatKK.Enabled = False
                    btnLihatKTPWali.Enabled = False
                    btnLihatSertifikat.Enabled = False ' Ganti nama tombol 'Lihat'

                    ' -- FOTO (JPG) --
                    If Not reader.IsDBNull(reader.GetOrdinal("path_foto")) Then
                        _pathFoto = reader.GetString("path_foto")
                    End If

                    ' -- RAPOR (PDF) --
                    If Not reader.IsDBNull(reader.GetOrdinal("path_rapor")) Then
                        _pathRapor = reader.GetString("path_rapor")
                        lblStatusRapor.Text = "Sudah Diupload"
                        btnLihatRapor.Enabled = File.Exists(_pathRapor)
                        If Not btnLihatRapor.Enabled Then lblStatusRapor.Text = "File Hilang!"
                    End If

                    ' -- KK (PDF) --
                    If Not reader.IsDBNull(reader.GetOrdinal("path_kk")) Then
                        _pathKK = reader.GetString("path_kk")
                        lblStatusKK.Text = "Sudah Diupload"
                        btnLihatKK.Enabled = File.Exists(_pathKK)
                        If Not btnLihatKK.Enabled Then lblStatusKK.Text = "File Hilang!"
                    End If

                    ' -- KTP WALI (PDF) --
                    If Not reader.IsDBNull(reader.GetOrdinal("path_ktp_wali")) Then
                        _pathKTPWali = reader.GetString("path_ktp_wali")
                        lblStatusKTP.Text = "Sudah Diupload"
                        btnLihatKTPWali.Enabled = File.Exists(_pathKTPWali)
                        If Not btnLihatKTPWali.Enabled Then lblStatusKTP.Text = "File Hilang!"
                    End If

                    ' -- SERTIFIKAT (PDF) --
                    If Not reader.IsDBNull(reader.GetOrdinal("path_sertifikat")) Then
                        _pathSertifikat = reader.GetString("path_sertifikat")
                        lblStatusSertifikat.Text = "Sudah Diupload"
                        btnLihatSertifikat.Enabled = File.Exists(_pathSertifikat)
                        If Not btnLihatSertifikat.Enabled Then lblStatusSertifikat.Text = "File Hilang!"
                    End If
                Else
                    MessageBox.Show("Data siswa tidak ditemukan.", "Error")
                    Me.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data siswa: " & ex.Message)
            End Try
        End Using
    End Sub

    ' =========================================================================
    ' 5. FUNGSI UNTUK MENYIMPAN PERUBAHAN (EDIT)
    ' =========================================================================
    Private Sub SimpanPerubahan()
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "UPDATE tb_siswa SET " &
                                 "nama_lengkap = @nama, nisn = @nisn, asal_sekolah = @asal, " &
                                 "jenis_kelamin = @jk, tanggal_lahir = @tgl, nama_ayah = @ayah, " &
                                 "nama_ibu = @ibu, rata_nilai_rapor = @nilai, jalur_pendaftaran = @jalur, " &
                                 "peminatan = @minat " &
                                 "WHERE nisn = @nisn_lama"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nama", txtNama.Text)
                cmd.Parameters.AddWithValue("@nisn", txtNISN.Text)
                cmd.Parameters.AddWithValue("@asal", txtAsalSekolah.Text)
                cmd.Parameters.AddWithValue("@jk", txtJenisKelamin.Text)
                cmd.Parameters.AddWithValue("@tgl", DateTime.ParseExact(txtTanggalLahir.Text, "dd MMMM yyyy", CultureInfo.InvariantCulture))
                cmd.Parameters.AddWithValue("@ayah", txtNamaAyah.Text)
                cmd.Parameters.AddWithValue("@ibu", txtNamaIbu.Text)
                cmd.Parameters.AddWithValue("@nilai", CDec(txtNilaiRapor.Text))
                cmd.Parameters.AddWithValue("@jalur", cmbJalur.Text)
                cmd.Parameters.AddWithValue("@minat", cmbPeminatan.Text)
                cmd.Parameters.AddWithValue("@nisn_lama", _nisnTarget)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Data siswa berhasil diperbarui!", "Sukses")
                _nisnTarget = txtNISN.Text
                Me.Text = "Detail Siswa - " & _nisnTarget
            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan perubahan: " & ex.Message)
            End Try
        End Using
    End Sub

    ' =========================================================================
    ' 6. FUNGSI BANTU UNTUK UPDATE STATUS (TERIMA / TOLAK)
    ' =========================================================================
    Private Sub UpdateStatusSiswa(newStatus As String)
        Dim aksi As String = If(newStatus = "Lulus", "menerima", "menolak")
        If MessageBox.Show($"Apakah Anda yakin ingin {aksi} pendaftaran siswa ini?", "Konfirmasi Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "UPDATE tb_siswa SET status_pendaftaran = @status WHERE nisn = @nisn"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@status", newStatus)
                cmd.Parameters.AddWithValue("@nisn", _nisnTarget)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Status pendaftaran siswa berhasil diubah menjadi " & newStatus, "Sukses")
                lblCurrentStatus.Text = newStatus.ToUpper()
            Catch ex As Exception
                MessageBox.Show("Gagal update status: " & ex.Message)
            End Try
        End Using
    End Sub
#End Region

#Region "Event Handler Tombol Aksi (CRUD)"
    ' (Pastikan nama tombol di desain: btnEdit, btnHapus, btnTerima, btnTolak)
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If _isEditMode Then
            SimpanPerubahan()
            SetControlsReadOnly(True)
        Else
            SetControlsReadOnly(False)
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Apakah Anda yakin ingin MENGHAPUS data siswa ini secara permanen?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
                If conn Is Nothing Then Exit Sub
                Dim query As String = "DELETE FROM tb_siswa WHERE nisn = @nisn"
                Try
                    Dim cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nisn", _nisnTarget)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Data siswa berhasil dihapus.", "Sukses")
                    Me.Close()
                Catch ex As Exception
                    MessageBox.Show("Gagal menghapus data: " & ex.Message)
                End Try
            End Using
        End If
    End Sub

    Private Sub btnTerima_Click(sender As Object, e As EventArgs) Handles btnTerima.Click
        UpdateStatusSiswa("Lulus")
    End Sub

    Private Sub btnTolak_Click(sender As Object, e As EventArgs) Handles btnTolak.Click
        UpdateStatusSiswa("Tidak Lulus")
    End Sub
#End Region

#Region "Event Handler Tombol Berkas & Tutup"
    ' (Pastikan nama tombol di desain: btnLihatRapor, btnLihatKK, btnLihatKTPWali, btnLihatSertifikat)
    Private Sub BukaFile(path As String)
        If String.IsNullOrEmpty(path) OrElse Not File.Exists(path) Then
            MessageBox.Show("File tidak ditemukan atau belum diupload.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Try
            Process.Start(path) ' Ini akan membuka file PDF dengan program default
        Catch ex As Exception
            MessageBox.Show("Gagal membuka file: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub btnLihatRapor_Click(sender As Object, e As EventArgs) Handles btnLihatRapor.Click
        BukaFile(_pathRapor)
    End Sub

    Private Sub btnLihatKK_Click(sender As Object, e As EventArgs) Handles btnLihatKK.Click
        BukaFile(_pathKK)
    End Sub

    Private Sub btnLihatKTPWali_Click(sender As Object, e As EventArgs) Handles btnLihatKTPWali.Click
        BukaFile(_pathKTPWali)
    End Sub

    Private Sub btnLihatSertifikat_Click(sender As Object, e As EventArgs) Handles btnLihatSertifikat.Click
        BukaFile(_pathSertifikat)
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub
#End Region

End Class