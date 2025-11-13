' =========================================================================
' WAJIB ADA DI PALING ATAS
' =========================================================================
Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Globalization ' Untuk format tanggal

Public Class DashboardSiswa
    ' =========================================================================
    ' Variabel Global (berlaku di semua fungsi dalam form ini)
    ' =========================================================================
    Private _namaSiswa As String
    Private _NISN As String

    ' Variabel untuk menyimpan path file ASLI yang dipilih
    Private pathFotoAsli As String = ""
    Private pathRaporAsli As String = ""
    Private pathKKAsli As String = ""
    Private pathKTPWaliAsli As String = ""
    Private pathSertifikatAsli As String = ""

    ' =========================================================================
    ' 1. CONSTRUCTOR (Untuk menerima data dari Form Login)
    ' =========================================================================
    Public Sub New(namaSiswa As String, nisnSiswa As String)
        ' Baris ini WAJIB ada pertama
        InitializeComponent()

        ' Simpan data yang dikirim dari Form Login ke variabel
        _namaSiswa = namaSiswa
        _NISN = nisnSiswa
    End Sub

    ' =========================================================================
    ' 2. FUNGSI UNTUK MENGATUR PANEL (WAJIB)
    ' =========================================================================
    Private Sub SembunyikanSemuaPanel()
        PanelHome.Visible = False
        PanelPendaftaran.Visible = False
        PanelUpload.Visible = False
        PanelCetak.Visible = False
        PanelPengumuman.Visible = False
    End Sub

    ' =========================================================================
    ' 3. SAAT FORM DIBUKA (FORM LOAD)
    ' =========================================================================
    Private Sub DashboardSiswa_Load(sender As Object, e As EventArgs) Handles Me.Load
        SembunyikanSemuaPanel()
        PanelHome.Visible = True
        lblNamaSiswa.Text = _namaSiswa
        CekStatusPendaftaran() ' Panggil fungsi cek status
    End Sub

#Region "Navigasi Sidebar"
    ' =========================================================================
    ' 4. KODE NAVIGASI SIDEBAR
    ' =========================================================================
    Private Sub lblHome_Click(sender As Object, e As EventArgs) Handles lblHome.Click
        SembunyikanSemuaPanel()
        PanelHome.Visible = True
        CekStatusPendaftaran()
    End Sub

    Private Sub lblPendaftaran_Click(sender As Object, e As EventArgs) Handles lblPendaftaran.Click
        SembunyikanSemuaPanel()
        PanelPendaftaran.Visible = True
        ' (Opsional) Panggil fungsi untuk memuat data formulir jika sudah pernah diisi
        LoadDataFormulir()
    End Sub

    Private Sub lblUpload_Click(sender As Object, e As EventArgs) Handles lblUpload.Click
        SembunyikanSemuaPanel()
        PanelUpload.Visible = True
    End Sub

    Private Sub lblCetak_Click(sender As Object, e As EventArgs) Handles lblCetak.Click
        SembunyikanSemuaPanel()
        PanelCetak.Visible = True
        ' (Opsional) Panggil fungsi untuk mengisi data di kartu
        LoadDataKartu()
    End Sub

    Private Sub lblPengumuman_Click(sender As Object, e As EventArgs) Handles lblPengumuman.Click
        SembunyikanSemuaPanel()
        PanelPengumuman.Visible = True
        CekStatusPendaftaran() ' Untuk update panel lulus/gagal
    End Sub

    Private Sub lblLogOut_Click(sender As Object, e As EventArgs) Handles lblLogOut.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim frmLogin As New LoginSiswa()
            frmLogin.Show()
            Me.Close()
        End If
    End Sub
#End Region

#Region "Panel Home (Cek Status)"
    ' =========================================================================
    ' 5. FUNGSI UTAMA UNTUK CEK STATUS (PANEL HOME & PENGUMUMAN)
    ' =========================================================================
    Private Sub CekStatusPendaftaran()
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "SELECT * FROM tb_siswa WHERE nisn = @nisn"

            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", _NISN)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    ' --- 1. Ambil Status Data dari Database ---
                    Dim sudahIsiFormulir As Boolean = Not reader.IsDBNull(reader.GetOrdinal("peminatan"))
                    Dim sudahUploadBerkas As Boolean = Not reader.IsDBNull(reader.GetOrdinal("path_foto"))
                    Dim sudahCetakKartu As Boolean = reader.GetBoolean("status_cetak")
                    Dim statusAdmin As String = If(reader.IsDBNull(reader.GetOrdinal("status_pendaftaran")), "", reader.GetString("status_pendaftaran"))

                    ' --- 2. Update Checklist (Label Centang) ---
                    lblCentangFormulir.Text = If(sudahIsiFormulir, "✅", "⬜")
                    lblCentangUpload.Text = If(sudahUploadBerkas, "✅", "⬜")
                    lblCentangCetak.Text = If(sudahCetakKartu, "✅", "⬜")
                    lblCentangPengumuman.Text = "⬜"

                    ' --- 3. Update Label Status Utama (LOGIKA YANG BENAR) ---
                    If statusAdmin = "Lulus" Then
                        lblStatusBelumLengkap.Text = "SELAMAT, ANDA LULUS"
                        lblStatusBelumLengkap.ForeColor = Color.Green
                        lblCentangPengumuman.Text = "✅"
                    ElseIf statusAdmin = "Tidak Lulus" Then
                        lblStatusBelumLengkap.Text = "MAAF, ANDA TIDAK LULUS"
                        lblStatusBelumLengkap.ForeColor = Color.DarkRed
                        lblCentangPengumuman.Text = "✅"
                    ElseIf statusAdmin = "Terverifikasi" Then
                        lblStatusBelumLengkap.Text = "DATA TERVERIFIKASI"
                        lblStatusBelumLengkap.ForeColor = Color.DarkBlue
                    ElseIf sudahIsiFormulir AndAlso sudahUploadBerkas AndAlso sudahCetakKartu Then
                        lblStatusBelumLengkap.Text = "DATA LENGKAP"
                        lblStatusBelumLengkap.ForeColor = Color.Green
                    ElseIf sudahIsiFormulir AndAlso sudahUploadBerkas Then
                        lblStatusBelumLengkap.Text = "SILAKAN CETAK KARTU"
                        lblStatusBelumLengkap.ForeColor = Color.DarkOrange
                    ElseIf sudahIsiFormulir Then
                        lblStatusBelumLengkap.Text = "SILAKAN UPLOAD BERKAS"
                        lblStatusBelumLengkap.ForeColor = Color.Red
                    Else
                        lblStatusBelumLengkap.Text = "SILAKAN ISI FORMULIR"
                        lblStatusBelumLengkap.ForeColor = Color.Red
                    End If

                    ' === 4. Mengisi Panel Pengumuman ===
                    PanelLulus.Visible = (statusAdmin = "Lulus")
                    PanelGagal.Visible = (statusAdmin = "Tidak Lulus")
                    PanelTunggu.Visible = (statusAdmin <> "Lulus" AndAlso statusAdmin <> "Tidak Lulus")
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memuat status: " & ex.Message)
            End Try
        End Using
    End Sub
#End Region

#Region "Panel Pendaftaran (Formulir)"
    ' =========================================================================
    ' 6. KODE PANEL PENDAFTARAN
    ' =========================================================================
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        ' (Ini adalah kode UPDATE, bukan INSERT)
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub

            Dim query As String = "UPDATE tb_siswa SET " &
                                 "nama_lengkap = @nama, jenis_kelamin = @jk, tanggal_lahir = @tgl_lahir, " &
                                 "nisn = @nisn, asal_sekolah = @asal, jalur_pendaftaran = @jalur, " &
                                 "rata_nilai_rapor = @nilai, nama_ayah = @ayah, nama_ibu = @ibu, " &
                                 "peminatan = @minat " &
                                 "WHERE nisn = @nisn_lama"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                Dim jenisKelamin As String = If(rbLaki.Checked, "Laki-laki", "Perempuan")

                cmd.Parameters.AddWithValue("@nama", txtNamaLengkap.Text)
                cmd.Parameters.AddWithValue("@jk", jenisKelamin)
                cmd.Parameters.AddWithValue("@tgl_lahir", dtpTanggalLahir.Value)
                cmd.Parameters.AddWithValue("@nisn", txtNISN.Text)
                cmd.Parameters.AddWithValue("@asal", txtAsalSekolah.Text)
                cmd.Parameters.AddWithValue("@jalur", cmbJalur.Text)
                cmd.Parameters.AddWithValue("@nilai", CDec(txtNilaiRapor.Text))
                cmd.Parameters.AddWithValue("@ayah", txtNamaAyah.Text)
                cmd.Parameters.AddWithValue("@ibu", txtNamaIbu.Text)
                cmd.Parameters.AddWithValue("@minat", cmbPeminatan.Text)
                cmd.Parameters.AddWithValue("@nisn_lama", _NISN) ' Kunci WHERE pakai NISN saat login

                cmd.ExecuteNonQuery()
                MessageBox.Show("Data pendaftaran berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                lblHome_Click(Nothing, Nothing) ' Pindah ke menu Home

            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error")
            End Try
        End Using
    End Sub

    ' Fungsi bantu untuk mengisi data jika siswa mengedit formulir
    Private Sub LoadDataFormulir()
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "SELECT * FROM tb_siswa WHERE nisn = @nisn"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", _NISN)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    txtNamaLengkap.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_lengkap")), "", reader.GetString("nama_lengkap"))
                    txtNISN.Text = _NISN
                    txtAsalSekolah.Text = If(reader.IsDBNull(reader.GetOrdinal("asal_sekolah")), "", reader.GetString("asal_sekolah"))
                    txtNamaAyah.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_ayah")), "", reader.GetString("nama_ayah"))
                    txtNamaIbu.Text = If(reader.IsDBNull(reader.GetOrdinal("nama_ibu")), "", reader.GetString("nama_ibu"))
                    txtNilaiRapor.Text = If(reader.IsDBNull(reader.GetOrdinal("rata_nilai_rapor")), "0", reader.GetDecimal("rata_nilai_rapor").ToString())
                    cmbJalur.Text = If(reader.IsDBNull(reader.GetOrdinal("jalur_pendaftaran")), "", reader.GetString("jalur_pendaftaran"))
                    cmbPeminatan.Text = If(reader.IsDBNull(reader.GetOrdinal("peminatan")), "", reader.GetString("peminatan"))

                    If Not reader.IsDBNull(reader.GetOrdinal("tanggal_lahir")) Then
                        dtpTanggalLahir.Value = reader.GetDateTime("tanggal_lahir")
                    End If
                    If Not reader.IsDBNull(reader.GetOrdinal("jenis_kelamin")) Then
                        If reader.GetString("jenis_kelamin") = "Laki-laki" Then
                            rbLaki.Checked = True
                        Else
                            rbPerempuan.Checked = True
                        End If
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data formulir: " & ex.Message)
            End Try
        End Using
    End Sub
#End Region

#Region "Panel Upload Berkas"
    ' =========================================================================
    ' 7. KODE PANEL UPLOAD
    ' =========================================================================

    ' Fungsi bantu untuk memilih file
    Private Function PilihFile(filter As String) As String
        Using ofd As New OpenFileDialog()
            ofd.Filter = filter
            If ofd.ShowDialog() = DialogResult.OK Then
                Return ofd.FileName
            Else
                Return ""
            End If
        End Using
    End Function

    ' (Buat 5 tombol "Pilih File" di desainmu: btnPilihFoto, btnPilihRapor, btnPilihKK, btnPilihKTP, btnPilihSertifikat)
    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        pathFotoAsli = PilihFile("Image Files|*.jpg;*.jpeg;*.png")
        If Not String.IsNullOrEmpty(pathFotoAsli) Then
            ' (Opsional) Tampilkan nama file di label
            ' lblNamaFileFoto.Text = Path.GetFileName(pathFotoAsli)
            MessageBox.Show("File foto dipilih.")
        End If
    End Sub

    Private Sub btnPilihRapor_Click(sender As Object, e As EventArgs) Handles btnPilihRapor.Click
        pathRaporAsli = PilihFile("PDF Files|*.pdf")
        If Not String.IsNullOrEmpty(pathRaporAsli) Then MessageBox.Show("File rapor dipilih.")
    End Sub

    Private Sub btnPilihKK_Click(sender As Object, e As EventArgs) Handles btnPilihKK.Click
        pathKKAsli = PilihFile("PDF Files|*.pdf")
        If Not String.IsNullOrEmpty(pathKKAsli) Then MessageBox.Show("File KK dipilih.")
    End Sub

    Private Sub btnPilihKTP_Click(sender As Object, e As EventArgs) Handles btnPilihKTP.Click
        pathKTPWaliAsli = PilihFile("PDF Files|*.pdf")
        If Not String.IsNullOrEmpty(pathKTPWaliAsli) Then MessageBox.Show("File KTP Wali dipilih.")
    End Sub

    Private Sub btnPilihSertifikat_Click(sender As Object, e As EventArgs) Handles btnPilihSertifikat.Click
        pathSertifikatAsli = PilihFile("PDF Files|*.pdf")
        If Not String.IsNullOrEmpty(pathSertifikatAsli) Then MessageBox.Show("File Sertifikat dipilih.")
    End Sub

    ' Tombol SUBMIT ALL
    Private Sub btnSubmitAll_Click(sender As Object, e As EventArgs) Handles btnSubmitAll.Click
        ' Buat folder "Uploads" di drive D:\ atau ganti path ini
        Dim folderTujuan As String = "D:\UploadsPendaftaran\"
        If Not Directory.Exists(folderTujuan) Then Directory.CreateDirectory(folderTujuan)

        Try
            ' Proses 5 file
            If Not String.IsNullOrEmpty(pathFotoAsli) Then
                Dim namaFileBaru = _NISN & "_foto" & Path.GetExtension(pathFotoAsli)
                Dim pathTujuan = Path.Combine(folderTujuan, namaFileBaru)
                File.Copy(pathFotoAsli, pathTujuan, True)
                UpdatePathDiDatabase("path_foto", pathTujuan)
            End If

            If Not String.IsNullOrEmpty(pathRaporAsli) Then
                Dim namaFileBaru = _NISN & "_rapor" & Path.GetExtension(pathRaporAsli)
                Dim pathTujuan = Path.Combine(folderTujuan, namaFileBaru)
                File.Copy(pathRaporAsli, pathTujuan, True)
                UpdatePathDiDatabase("path_rapor", pathTujuan)
            End If

            If Not String.IsNullOrEmpty(pathKKAsli) Then
                Dim namaFileBaru = _NISN & "_kk" & Path.GetExtension(pathKKAsli)
                Dim pathTujuan = Path.Combine(folderTujuan, namaFileBaru)
                File.Copy(pathKKAsli, pathTujuan, True)
                UpdatePathDiDatabase("path_kk", pathTujuan)
            End If

            If Not String.IsNullOrEmpty(pathKTPWaliAsli) Then
                Dim namaFileBaru = _NISN & "_ktp" & Path.GetExtension(pathKTPWaliAsli)
                Dim pathTujuan = Path.Combine(folderTujuan, namaFileBaru)
                File.Copy(pathKTPWaliAsli, pathTujuan, True)
                UpdatePathDiDatabase("path_ktp_wali", pathTujuan)
            End If

            If Not String.IsNullOrEmpty(pathSertifikatAsli) Then
                Dim namaFileBaru = _NISN & "_sertifikat" & Path.GetExtension(pathSertifikatAsli)
                Dim pathTujuan = Path.Combine(folderTujuan, namaFileBaru)
                File.Copy(pathSertifikatAsli, pathTujuan, True)
                UpdatePathDiDatabase("path_sertifikat", pathTujuan)
            End If

            MessageBox.Show("Semua berkas berhasil di-upload!", "Sukses")
            lblHome_Click(Nothing, Nothing)

        Catch ex As Exception
            MessageBox.Show("Gagal meng-upload file: " & ex.Message)
        End Try
    End Sub

    ' Fungsi bantu untuk update path di DB
    Private Sub UpdatePathDiDatabase(kolom As String, pathTujuan As String)
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = $"UPDATE tb_siswa SET {kolom} = @path WHERE nisn = @nisn"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@path", pathTujuan.Replace("\", "\\")) ' Escape backslash untuk MySQL
            cmd.Parameters.AddWithValue("@nisn", _NISN)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
#End Region

#Region "Panel Cetak Kartu"
    ' =========================================================================
    ' 8. KODE PANEL CETAK KARTU
    ' =========================================================================
    Private Sub LoadDataKartu()
        ' (Pastikan nama label di kartu kamu: lblKartuNama, lblKartuNISN, dll)
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "SELECT nama_lengkap, tanggal_lahir, jalur_pendaftaran, peminatan, path_foto FROM tb_siswa WHERE nisn = @nisn"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", _NISN)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    lblKartuNama.Text = ": " & reader.GetString("nama_lengkap")
                    lblKartuNISN.Text = ": " & _NISN
                    lblKartuTglLahir.Text = ": " & reader.GetDateTime("tanggal_lahir").ToString("dd MMMM yyyy")
                    lblKartuJalur.Text = ": " & reader.GetString("jalur_pendaftaran")
                    lblKartuPeminatan.Text = ": " & reader.GetString("peminatan")

                    ' Tampilkan foto di kartu
                    If Not reader.IsDBNull(reader.GetOrdinal("path_foto")) Then
                        Dim pathFoto = reader.GetString("path_foto")
                        If File.Exists(pathFoto) Then
                            picKartuFoto.Image = Image.FromFile(pathFoto)
                        End If
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal memuat data kartu: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnCetakKartu_Click(sender As Object, e As EventArgs) Handles btnCetakKartu.Click
        ' 1. Update status_cetak di database
        Using conn As MySqlConnection = KoneksiDB.BukaKoneksi()
            If conn Is Nothing Then Exit Sub
            Dim query As String = "UPDATE tb_siswa SET status_cetak = TRUE WHERE nisn = @nisn"
            Try
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@nisn", _NISN)
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MessageBox.Show("Gagal update status cetak: " & ex.Message)
                Return
            End Try
        End Using

        ' 2. (LOGIKA CETAK)
        ' Ini adalah placeholder. Untuk cetak asli perlu Crystal Reports atau PrintDocument
        MessageBox.Show("Mencetak kartu... (Fitur print sedang disimulasikan)")

        ' 3. Pindah ke Home (status akan jadi "DATA LENGKAP")
        lblHome_Click(Nothing, Nothing)
    End Sub

    Private Sub Label21_Click(sender As Object, e As EventArgs) Handles Label21.Click

    End Sub

    Private Sub LabelGagal_Click(sender As Object, e As EventArgs) Handles LabelGagal.Click

    End Sub
#End Region

End Class