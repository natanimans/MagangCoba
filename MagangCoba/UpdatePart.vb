Imports System.ComponentModel

Public Class UpdatePart
    Dim namafoto As String
    Dim alamat As String = "C:\Users\NATAN\source\repos\MagangCoba\MagangCoba\img\"
    Dim pathawalgambar As String = ""
    Dim pathsimpengambar As String = ""

    Private Sub UpdateTools_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        Me.ToolsTBTableAdapter.Fill(Me.AMADBDataSet.ToolsTB)

    End Sub

    Private Sub MaxstokTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MaxstokTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub MinstokTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MinstokTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub StokTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles StokTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub SelesaiButton_Click(sender As Object, e As EventArgs) Handles SelesaiButton.Click
        If pathawalgambar IsNot "" Then
            If System.IO.File.Exists(alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto) Then
                System.IO.File.Delete(alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto)
            End If
            If pathsimpengambar = "" Then
            Else
                My.Computer.FileSystem.CopyFile(pathawalgambar, pathsimpengambar)
            End If
        End If
        Dim db As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
        db.UpdateToolsQuery(NamaTextBox.Text, GambarPictureBox.ImageLocation, SatuanTextBox.Text, MinstokTextBox.Text, MaxstokTextBox.Text, ToolsidTextBox.Text)
        ToolsTBRefresh()
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Part.Enabled = True
    End Sub

    Private Sub UbahGambarButton_Click(sender As Object, e As EventArgs) Handles UbahGambarButton.Click
        Try
            Dim fdialog As New OpenFileDialog
            fdialog.Filter = "JPEG|*.jpg; *.jpeg|PNG|*.png"
            fdialog.FilterIndex = 1
            fdialog.ShowDialog()
            pathawalgambar = fdialog.FileName
            namafoto = System.IO.Path.GetExtension(fdialog.SafeFileName)
            pathsimpengambar = alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto
            GambarPictureBox.ImageLocation = pathawalgambar
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
    End Sub

    Private Sub TutupButton_Click(sender As Object, e As EventArgs) Handles TutupButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Part.Enabled = True
    End Sub

    Private Sub UpdatePart_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Part.Enabled = True
        MenuUtama.Enabled = True
    End Sub
End Class