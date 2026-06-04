Imports System.ComponentModel

Public Class InputKatKereta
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
    Dim seksi As String = ""
    Public Sub InputKatKeretaLoad()
        Me.SeksiTBTableAdapter.FillKecuali(Me.AMADBDataSet.SeksiTB)
        Me.TMotorTBTableAdapter.Fill(Me.AMADBDataSet.TMotorTB)
        Me.KatKeretaTBTableAdapter.Fill(Me.AMADBDataSet.KatKeretaTB)
        nomorurut()
        formatid()
        If Login.hak_seksi = "P4C" Then
            NamaseksiComboBox.Visible = True
            NamaSeksiLabel1.Visible = False
            seksi = ""
        Else
            NamaseksiComboBox.Visible = False
            NamaSeksiLabel1.Visible = True
            NamaSeksiLabel1.Text = Login.hak_seksi
            seksi = Login.hak_seksi

            Dim tempd As String = Label5.Text.Substring(0, 8)
            Dim tempb As String = Label5.Text.Substring(11, 7)
            SeksiTBBindingSource1.Filter = "namaseksi = '" & seksi & "'"
            Label5.Text = tempd & SeksiTBDataGridView.Rows(0).Cells(1).Value & tempb
        End If
    End Sub
    Public Function formatid()
        Label5.Text = "___________001P" & Date.Today.ToString("yy") & "0"
        Dim tempd As String = Label5.Text.Substring(0, 8)
        Dim tempb As String = Label5.Text.Substring(11, 7)
        SeksiTBBindingSource1.Filter = "namaseksi = '" & NamaseksiComboBox.Text & "'"
        Label5.Text = tempd & SeksiTBDataGridView.Rows(0).Cells(1).Value & tempb

        Dim tempd1 As String = Label5.Text.Substring(0, 5)
        Dim tempb2 As String = Label5.Text.Substring(8, 10)
        Label5.Text = tempd1 & TmotoridComboBox.Text & tempb2
    End Function
    Public Function nomorurut()
        noakhir = KatKeretaTBDataGridView.Rows(KatKeretaTBDataGridView.Rows.Count - 1).Cells(0).Value.ToString()
        nourut = Convert.ToInt32(noakhir)
        If nourut < 999 Then
            nourut = nourut + 1
            KatkeretaidTextBox.Text = nourut.ToString("D3")
        Else
            MsgBox("No urut Kategori Kereta Penuh!!", MsgBoxStyle.Critical, "Error")
        End If
    End Function
    Private Sub NamaseksiComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles NamaseksiComboBox.SelectedIndexChanged
        Try
            If Login.hak_seksi = "P4C" Then
                Dim tempd As String = Label5.Text.Substring(0, 8)
                Dim tempb As String = Label5.Text.Substring(11, 7)
                SeksiTBBindingSource1.RemoveFilter()
                SeksiTBBindingSource1.Filter = "namaseksi = '" & NamaseksiComboBox.Text & "'"
                Label5.Text = tempd & SeksiTBDataGridView.Rows(0).Cells(1).Value & tempb
            Else
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TmotoridComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TmotoridComboBox.SelectedIndexChanged
        Dim tempd As String = Label5.Text.Substring(0, 5)
        Dim tempb As String = Label5.Text.Substring(8, 10)
        Label5.Text = tempd & TmotoridComboBox.Text & tempb
    End Sub
    Private Sub Format_nokeretaMaskedTextBox_TextChanged(sender As Object, e As EventArgs) Handles Format_nokeretaMaskedTextBox.TextChanged
        Try
            Dim tempb As String = Label5.Text.Substring(5, 13)
            Label5.Text = Format_nokeretaMaskedTextBox.Text.Substring(0, 5).ToUpper & tempb
        Catch ex As Exception
        End Try
    End Sub

    Private Sub InputKatKereta_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
        If Level_stokTextBox.Text > 0 And KapasitasTextBox.Text > 0 And NamaTextBox.Text <> "" And Format_nokeretaMaskedTextBox.MaskCompleted = True Then
            'Simpen gambar Samping
            If pathawalsamping IsNot "" Then
                If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "samping" & namafoto) Then
                    System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "samping" & namafoto)
                    If pathsimpensamping = "" Then
                    Else
                        My.Computer.FileSystem.CopyFile(pathawalsamping, pathsimpensamping)
                    End If
                End If
            End If
            'Simpen gambar Depan
            If pathawaldepan IsNot "" Then
                If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "depan" & namafoto) Then
                    System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "depan" & namafoto)
                    If pathsimpendepan = "" Then
                    Else
                        My.Computer.FileSystem.CopyFile(pathawaldepan, pathsimpendepan)
                    End If
                End If
            End If
            'Simpen gambar Isometri
            If pathawalisometri IsNot "" Then
                If System.IO.File.Exists(alamat & KatkeretaidTextBox.Text & "-" & "isometri" & namafoto) Then
                    System.IO.File.Delete(alamat & KatkeretaidTextBox.Text & "-" & "isometri" & namafoto)
                    If pathsimpenisometri = "" Then
                    Else
                        My.Computer.FileSystem.CopyFile(pathawalisometri, pathsimpenisometri)
                    End If
                End If
            End If

            Dim db As New AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
            db.InputKatKeretaQuery(KatkeretaidTextBox.Text, NamaseksiComboBox.Text, NamaTextBox.Text, TmotoridComboBox.Text, Label5.Text, GambarSampingPictureBox.ImageLocation, GambarDepanPictureBox.ImageLocation, GambarIsometriPictureBox.ImageLocation, PanjangTextBox.Text, LebarTextBox.Text, TinggiTextBox.Text, Diameter_cmTextBox.Text, Diameter_inchTextBox.Text, Jenis_rodaTextBox.Text, Level_stokTextBox.Text, KapasitasTextBox.Text, KebutuhanTextBox.Text, Jumlah_aktualTextBox.Text, SelisihTextBox.Text, Seksi_asalTextBox.Text, Seksi_tujuanTextBox.Text, Drawing_numberTextBox.Text)
            KatKeretaTBRefresh(Login.hak_seksi)
            nomorurut()
            MsgBox("Data Berhasil Ditambahkan!", MsgBoxStyle.Information, "Sukses!")
        End If
    End Sub

    Private Sub TutupButton_Click(sender As Object, e As EventArgs) Handles TutupButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        KatKereta.Enabled = True
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        nomorurut()
        NamaTextBox.Text = ""
        TmotoridComboBox.SelectedIndex = 0
        GambarSampingPictureBox.ImageLocation = ""
        GambarDepanPictureBox.ImageLocation = ""
        GambarIsometriPictureBox.ImageLocation = ""
        PanjangTextBox.Text = 0
        LebarTextBox.Text = 0
        TinggiTextBox.Text = 0
        Diameter_cmTextBox.Text = 0
        Diameter_inchTextBox.Text = 0
        Jenis_rodaTextBox.Text = ""
        Level_stokTextBox.Text = 0
        KapasitasTextBox.Text = 0
        KebutuhanTextBox.Text = 0
        Jumlah_aktualTextBox.Text = 0
        SelisihTextBox.Text = 0
        Seksi_asalTextBox.Text = ""
        Seksi_tujuanTextBox.Text = ""
        Drawing_numberTextBox.Text = ""
    End Sub

    Private Sub InputKatKereta_Closing(sender As Object, e As CancelEventArgs) Handles MyBase.Closing
        Me.Controls.Clear()
        Me.InitializeComponent()
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        KatKereta.Enabled = True
    End Sub

    Private Sub KapasitasTextBox_TextChanged(sender As Object, e As EventArgs) Handles KapasitasTextBox.TextChanged
        Try
            KebutuhanTextBox.Text = Math.Ceiling(Convert.ToInt32(Level_stokTextBox.Text) / Convert.ToInt32(KapasitasTextBox.Text))
            If IsNumeric(KebutuhanTextBox.Text) = False Then
                KebutuhanTextBox.Text = "0"
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub KapasitasTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles KapasitasTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Level_stokTextBox_TextChanged(sender As Object, e As EventArgs) Handles Level_stokTextBox.TextChanged
        Try
            KebutuhanTextBox.Text = Convert.ToInt32(Level_stokTextBox.Text) / Convert.ToInt32(KapasitasTextBox.Text)
            If IsNumeric(KebutuhanTextBox.Text) = False Then
                KebutuhanTextBox.Text = "0"
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Level_stokTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Level_stokTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Jumlah_aktualTextBox_TextChanged(sender As Object, e As EventArgs) Handles Jumlah_aktualTextBox.TextChanged
        Try
            SelisihTextBox.Text = Convert.ToInt32(Jumlah_aktualTextBox.Text) - Convert.ToInt32(KebutuhanTextBox.Text)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Jumlah_aktualTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Jumlah_aktualTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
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

    Private Sub FillKecualiToolStripButton_Click(sender As Object, e As EventArgs)
        Try
            Me.SeksiTBTableAdapter.FillKecuali(Me.AMADBDataSet.SeksiTB)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub
End Class