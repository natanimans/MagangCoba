Public Class InputPart
    Dim namafoto As String
    Dim alamat As String = "C:\Users\NATAN\source\repos\MagangCoba\MagangCoba\img\"
    Dim pathawalgambar As String = ""
    Dim pathsimpengambar As String = ""

    Private Sub BatalButton_Click(sender As Object, e As EventArgs) Handles BatalButton.Click
        ToolsidTextBox.Text = ""
        NamaTextBox.Text = ""
        GambarPictureBox.ImageLocation = ""
        StokTextBox.Text = "0"
        SatuanTextBox.Text = ""
        MinstokTextBox.Text = "0"
        MaxstokTextBox.Text = "0"
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Part.Enabled = True
    End Sub

    Private Sub SelesaiButton_Click(sender As Object, e As EventArgs) Handles SelesaiButton.Click
        Dim db As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
        db.InsertToolsQuery(ToolsidTextBox.Text, NamaTextBox.Text, GambarPictureBox.ImageLocation, StokTextBox.Text, SatuanTextBox.Text, MinstokTextBox.Text, MaxstokTextBox.Text)
        ToolsTBRefresh()
        ToolsidTextBox.Text = ""
        NamaTextBox.Text = ""
        GambarPictureBox.ImageLocation = ""
        StokTextBox.Text = "0"
        SatuanTextBox.Text = ""
        MinstokTextBox.Text = "0"
        MaxstokTextBox.Text = "0"
        MsgBox("Data Berhasil Ditambahkan!", MsgBoxStyle.Information, "Sukses!")
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Part.Enabled = True
    End Sub

    Private Sub TambahBaruButton_Click(sender As Object, e As EventArgs) Handles TambahBaruButton.Click
        Dim db As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
        db.InsertToolsQuery(ToolsidTextBox.Text, NamaTextBox.Text, GambarPictureBox.ImageLocation, StokTextBox.Text, SatuanTextBox.Text, MinstokTextBox.Text, MaxstokTextBox.Text)
        ToolsTBRefresh()
        ToolsidTextBox.Text = ""
        NamaTextBox.Text = ""
        GambarPictureBox.ImageLocation = ""
        StokTextBox.Text = "0"
        SatuanTextBox.Text = ""
        MinstokTextBox.Text = "0"
        MaxstokTextBox.Text = "0"
        MsgBox("Data Berhasil Ditambahkan!", MsgBoxStyle.Information, "Sukses!")
    End Sub

    Private Sub InputPart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        Me.ToolsTBTableAdapter.Fill(Me.AMADBDataSet.ToolsTB)

    End Sub

    Private Sub CariGambarButton_Click(sender As Object, e As EventArgs) Handles CariGambarButton.Click
        Try
            Dim fdialog As New OpenFileDialog
            fdialog.Filter = "JPEG|*.jpg; *.jpeg|PNG|*.png"
            fdialog.FilterIndex = 1
            fdialog.ShowDialog()
            pathawalgambar = fdialog.FileName
            namafoto = System.IO.Path.GetExtension(fdialog.SafeFileName)
            pathsimpengambar = alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto
            If pathawalgambar IsNot "" Then
                If System.IO.File.Exists(alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto) Then
                    System.IO.File.Delete(alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto)
                End If
                If pathsimpengambar = "" Then
                Else
                    My.Computer.FileSystem.CopyFile(pathawalgambar, pathsimpengambar)
                End If
            End If
            GambarPictureBox.ImageLocation = alamat & ToolsidTextBox.Text & "-" & "gambar" & namafoto
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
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
End Class