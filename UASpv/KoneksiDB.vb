' Jangan lupa Imports ini di paling atas
Imports MySql.Data.MySqlClient

Public Module KoneksiDB

    ' 1. INI ADALAH KUNCI RUMAH KAMU (Connection String)
    ' Simpan di satu tempat.
    Private ReadOnly connString As String = "Server=localhost;Database=db_pendaftaran_siswa;Uid=root;Pwd=;"

    ' 2. FUNGSI UNTUK MEMBUKA KONEKSI
    ' Fungsi ini akan kita panggil dari form mana saja
    Public Function BukaKoneksi() As MySqlConnection
        Try
            ' Buat objek koneksi baru
            Dim conn As New MySqlConnection(connString)

            ' Buka gerbangnya
            conn.Open()

            ' Kembalikan koneksi yang sudah terbuka
            Return conn

        Catch ex As MySqlException
            ' Tampilkan pesan jika XAMPP mati atau databasenya salah
            MessageBox.Show("Tidak bisa terhubung ke Database!" & vbCrLf &
                            "Pastikan XAMPP (MySQL) sudah menyala." & vbCrLf &
                            "Error: " & ex.Message, "KONEKSI GAGAL",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        Catch ex As Exception
            MessageBox.Show("Terjadi error tidak terduga: " & ex.Message)
            Return Nothing
        End Try
    End Function

End Module