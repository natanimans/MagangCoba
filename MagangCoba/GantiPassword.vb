Public Class GantiPassword
    Private Sub log(id As String, pass As String)
        Dim db As New AMADBDataSetTableAdapters.UserTBTableAdapter
        Dim cekpassword = UserTBTableAdapter.LoginQuery(id, EncryptText(pass))
        If cekpassword IsNot Nothing Then
            If PasswordTextBox1.Text <> PasswordTextBox.Text Then
                If PasswordTextBox2.Text = PasswordTextBox1.Text Then
                    db.UbahPasswordQuery(EncryptText(PasswordTextBox1.Text), id)
                    UserTBRefresh()
                    MsgBox("Password Berhasil Diubah!!", MsgBoxStyle.Information, "Berhasil!!")
                Else
                    MsgBox("Konfirmasi password salah!!", MsgBoxStyle.Critical, "Error!!")
                End If
            Else
                MsgBox("Tidak bisa menggunakan Password lama!!", MsgBoxStyle.Critical, "Error!!")
            End If
        Else
            MsgBox("Password lama salah!!", MsgBoxStyle.Critical, "Error!!")
        End If
    End Sub

    Private Sub GantiPassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UserTBRefresh()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles UbahPasswordButton.Click
        log(Login.iduser, PasswordTextBox.Text)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles TutupButton.Click
        Me.Hide()
        MenuUtama.Enabled = True
    End Sub

    Private Sub PasswordTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles PasswordTextBox.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Call log(Login.iduser, PasswordTextBox.Text)
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub PasswordTextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles PasswordTextBox1.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Call log(Login.iduser, PasswordTextBox.Text)
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub PasswordTextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles PasswordTextBox2.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Call log(Login.iduser, PasswordTextBox.Text)
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
End Class