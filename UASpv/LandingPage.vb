Public Class LandingPage

    Private Sub btnPendaftaranSiswa_Click(sender As Object, e As EventArgs) Handles btnPendaftaranSiswa.Click
        ' Buka form SignUp
        Dim frmSignUp As New SignUp()
        frmSignUp.Show()
        Me.Hide()
    End Sub

    Private Sub btnLoginSiswa_Click(sender As Object, e As EventArgs) Handles btnLoginSiswa.Click
        ' Buka form LoginSiswa
        Dim frmLoginSiswa As New LoginSiswa()
        frmLoginSiswa.Show()
        Me.Hide()
    End Sub

    Private Sub btnLoginAdmin_Click(sender As Object, e As EventArgs) Handles btnLoginAdmin.Click
        ' Buka form LoginAdmin
        Dim frmLoginAdmin As New LoginAdmin()
        frmLoginAdmin.Show()
        Me.Hide()
    End Sub

    Private Sub LandingPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class