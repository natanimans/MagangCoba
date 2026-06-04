Imports System.ComponentModel

Public Class UpdateKatKereta
    Dim namafoto As String
    Dim alamat As String = "C:\Users\NATAN\source\repos\MagangCoba\MagangCoba\img\"
    Dim nourut As Integer
    Dim noakhir As Integer
    Dim pathawalsamping As String = ""
    Dim pathsimpensamping As String = ""
    Dim pathawaldepan As String = ""
    Dim pathsimpendepan As String = ""
    Dim pathawalisometri As String = ""
    Dim pathsimpenisometri As String = ""

    Private Sub UpdateKatKereta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.SeksiTB' table. You can move, or remove it, as needed.
        Me.SeksiTBTableAdapter.Fill(Me.AMADBDataSet.SeksiTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.KatKeretaTB' table. You can move, or remove it, as needed.
        KatKeretaTBRefresh(Login.hak_seksi)

    End Sub

    Private Sub PilihGambarSampingButton_Click(sender As Object, e As EventArgs) Handles PilihGambarSampingButton.Click
        Try
            Dim fdialog As New OpenFileDialog
            fdialog.Filter = "JPEG|*.jpg; *.jpeg|PNG|*.png"
            fdialog.FilterIndex = 1
            fdialog.ShowDialog()
            pathawalsamping = fdialog.FileName
            namafoto = System.IO.Path.GetExtension(fdialog.SafeFileName)
            pathsimpensamping = alamat & KatkeretaidTextBox.Text & "-" & "samping" & namafoto
            GambarSampingPictureBox.ImageLocation = pathawalsamping
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
    End Sub

    Private Sub PilihGambarDepanButton_Click(sender As Object, e As EventArgs) Handles PilihGambarDepanButton.Click
        Try
            Dim fdialog As New OpenFileDialog
            fdialog.Filter = "JPEG|*.jpg; *.jpeg|PNG|*.png"
            fdialog.FilterIndex = 1
            fdialog.ShowDialog()
            pathawaldepan = fdialog.FileName
            namafoto = System.IO.Path.GetExtension(fdialog.SafeFileName)
            pathsimpendepan = alamat & KatkeretaidTextBox.Text & "-" & "depan" & namafoto
            GambarDepanPictureBox.ImageLocation = pathawaldepan
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
    End Sub

    Private Sub PilihGambarIsometriButton_Click(sender As Object, e As EventArgs) Handles PilihGambarIsometriButton.Click
        Try
            Dim fdialog As New OpenFileDialog
            fdialog.Filter = "JPEG|*.jpg; *.jpeg|PNG|*.png"
            fdialog.FilterIndex = 1
            fdialog.ShowDialog()
            pathawalisometri = fdialog.FileName
            namafoto = System.IO.Path.GetExtension(fdialog.SafeFileName)
            pathsimpenisometri = alamat & KatkeretaidTextBox.Text & "-" & "isometri" & namafoto
            GambarIsometriPictureBox.ImageLocation = pathawalisometri
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
    End Sub

    Private Sub SimpanButton_Click(sender As Object, e As EventArgs) Handles SimpanButton.Click
        Dim db As New AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
        db.UpdateKatKeretaQuery(NamaseksiComboBox.Text, NamaTextBox.Text, TmotoridTextBox.Text, Format_nokeretaTextBox.Text, GambarSampingPictureBox.ImageLocation, GambarDepanPictureBox.ImageLocation, GambarIsometriPictureBox.ImageLocation, PanjangTextBox.Text, LebarTextBox.Text, TinggiTextBox.Text, Diameter_cmTextBox.Text, Diameter_inchTextBox.Text, Jenis_rodaTextBox.Text, Level_stokTextBox.Text, KapasitasTextBox.Text, KebutuhanTextBox.Text, Jumlah_aktualTextBox.Text, SelisihTextBox.Text, Seksi_asalTextBox.Text, Seksi_tujuanTextBox.Text, Drawing_numberTextBox.Text, KatkeretaidTextBox.Text)
        KatKeretaTBRefresh(Login.hak_seksi)
        If pathawalsamping IsNot "" Then
            If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "samping" & namafoto) Then
                System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "samping" & namafoto)
            End If
            If pathsimpensamping = "" Then
            Else
                My.Computer.FileSystem.CopyFile(pathawalsamping, pathsimpensamping)
            End If
        End If
        If pathawaldepan IsNot "" Then
            If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "depan" & namafoto) Then
                System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "depan" & namafoto)
            End If
            If pathsimpendepan = "" Then
            Else
                My.Computer.FileSystem.CopyFile(pathawaldepan, pathsimpendepan)
            End If
        End If
        If pathawalisometri IsNot "" Then
            If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "isometri" & namafoto) Then
                System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "isometri" & namafoto)
            End If
            If pathsimpenisometri = "" Then
            Else
                My.Computer.FileSystem.CopyFile(pathawalisometri, pathsimpenisometri)
            End If
        End If
        MsgBox("Data Berhasil Diperbarui!", MsgBoxStyle.Information, "Sukses!")
    End Sub

    Private Sub TutupButton_Click(sender As Object, e As EventArgs) Handles TutupButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        KatKereta.Enabled = True
    End Sub

    Private Sub UpdateKatKereta_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        KatKereta.Enabled = True
    End Sub

    Private Sub Diameter_cmTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Diameter_cmTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Diameter_inchTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Diameter_inchTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Jumlah_aktualTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Jumlah_aktualTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub KapasitasTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles KapasitasTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub KebutuhanTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles KebutuhanTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub LebarTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles LebarTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Level_stokTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Level_stokTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub PanjangTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles PanjangTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub SelisihTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles SelisihTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub TinggiTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TinggiTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
End Class