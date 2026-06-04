Public Class Login
    Public Shared hak_akses As String = ""
    Public Shared hak_seksi As String = ""
    Public Shared namauser As String = ""
    Public Shared iduser As String = ""
    Private Sub login()
        Try
            Dim log = UserTBTableAdapter.LoginQuery(UsernameTextBox.Text, EncryptText(PasswordTextBox.Text))
            If log IsNot Nothing Then
                Dim cekstatus = UserTBTableAdapter.CekStatusQuery(UsernameTextBox.Text)
                If cekstatus = 0 Then
                    UserTBBindingSource.Filter = "userid = '" & UsernameTextBox.Text & "' and password = '" & EncryptText(PasswordTextBox.Text) & "'"
                    hak_akses = UserTBDataGridView.Rows(0).Cells(3).Value.ToString
                    hak_seksi = UserTBDataGridView.Rows(0).Cells(4).Value.ToString
                    namauser = UserTBDataGridView.Rows(0).Cells(1).Value.ToString
                    iduser = UserTBDataGridView.Rows(0).Cells(0).Value.ToString
                    UsernameTextBox.Text = ""
                    PasswordTextBox.Text = ""
                    UsernameTextBox.Select()
                    If hak_akses.Contains("Dept Head") = False Then
                        MenuUtama.PengaturanUserToolStripMenuItem.Visible = False
                        MenuUtama.ToolStripSeparator1.Visible = False
                    ElseIf hak_akses.Contains("PIC") = True Then
                        MenuUtama.InputKatalogToolStripMenuItem.Visible = False
                        MenuUtama.InputMaterialHandlingToolStripMenuItem.Visible = False
                    End If
                    MsgBox("Selamat datang, " & UserTBDataGridView.Rows(0).Cells(1).Value.ToString & "!", MsgBoxStyle.Information, "Welcome")
                    MenuUtama.Show()
                    MenuUtama.NamaUserToolStripMenuItem.Text = namauser & " (" & hak_seksi & ")"
                    Me.Hide()
                    UserTBBindingSource.RemoveFilter()
                Else
                    MsgBox("Akun Ini Tidak aktif!!", MsgBoxStyle.Critical, "Error!!")
                End If
            Else
                MsgBox("Username atau Password Salah!!", MsgBoxStyle.Critical, "Error!!")
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Try
            Call login()
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        End
    End Sub

    Private Sub UsernameTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles UsernameTextBox.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Call login()
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub PasswordTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles PasswordTextBox.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Call login()
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.UserTB' table. You can move, or remove it, as needed.
        UserTBRefresh()

    End Sub
End Class
