Imports QRCoder
Imports System.IO
Imports System.Drawing
Imports System.ComponentModel

Public Class InputKereta
    Dim nourut As Integer
    Dim prefix1 As String
    Dim prefix2 As String
    Dim hasil As String
    Dim pathfoto As String
    Dim inputkereta As New AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Dim ubahjumlah As New AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Dim jumlahawal As Integer = 0
    Dim selisihawal As Integer = 0
    Public Sub InputKeretaLoad()
        Panel1.Visible = False
        Me.SeksiTBTableAdapter.FillKecuali(Me.AMADBDataSet.SeksiTB)
        If Login.hak_seksi = "P4C" Then
            Me.KatKeretaTBTableAdapter.Fill(Me.AMADBDataSet.KatKeretaTB)
            Me.KeretaTBTableAdapter.Fill(Me.AMADBDataSet.KeretaTB)
        Else
            Me.KatKeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KatKeretaTB, Login.hak_seksi)
            Me.KeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KeretaTB, Login.hak_seksi)
        End If
        baru()

        If KatKeretaTBDataGridView.Rows.Count < 1 Then
            Panel1.Visible = True
        Else
            Panel1.Visible = False
        End If
    End Sub
    Private Function baru()
        Try
            If Login.hak_seksi = "P4C" Then
                Me.KeretaTBTableAdapter.Fill(Me.AMADBDataSet.KeretaTB)
            Else
                Me.KeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KeretaTB, Login.hak_seksi)
            End If
            KatKeretaTBBindingSource1.RemoveFilter()
            KeretaTBBindingSource.RemoveFilter()
            KatKeretaTBBindingSource1.Filter = "nama = '" & ComboBox1.Text & "'"
            KeretaTBBindingSource.Filter = "katkeretaid = '" & KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString & "'"
            If KeretaTBDataGridView.Rows.Count < 1 Then
                KeretaidTextBox.Text = KatKeretaTBDataGridView.Rows(0).Cells(19).Value
            Else
                KeretaidTextBox.Text = NoUrutFunc(KeretaTBDataGridView.Rows(KeretaTBDataGridView.RowCount - 1).Cells(0).Value.ToString())
            End If
            Dim gen As New QRCodeGenerator
            Dim data = gen.CreateQrCode(KeretaidTextBox.Text, QRCodeGenerator.ECCLevel.Q)
            Dim code As New QRCode(data)
            PictureBox1.Image = code.GetGraphic(20)
            NamaseksiTextBox.Text = KatKeretaTBDataGridView.Rows(0).Cells(1).Value
        Catch ex As Exception

        End Try
    End Function

    Private Function addkereta()
        Try
            If Me.PictureBox1.Image IsNot Nothing Then
                Me.PictureBox1.Image.Save(IO.Path.Combine(My.Computer.FileSystem.SpecialDirectories.MyDocuments, KeretaidTextBox.Text & ".jpg"))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
        pathfoto = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & KeretaidTextBox.Text & ".jpg"
        inputkereta.InputKeretaQuery(KeretaidTextBox.Text, NamaseksiTextBox.Text, ComboBox1.Text, KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString, pathfoto, Date.Now.ToString("d"), Date.Now.ToString("d"), Last_judgementTextBox.Text)

        jumlahawal = KatKeretaTBDataGridView.Rows(0).Cells(16).Value
        selisihawal = KatKeretaTBDataGridView.Rows(0).Cells(17).Value
        ubahjumlah.UpdateJumlahSelisihQuery(jumlahawal + 1, selisihawal + 1, KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString)

        If Login.hak_seksi = "P4C" Then
            Me.KeretaTBTableAdapter.Fill(Me.AMADBDataSet.KeretaTB)
            Me.KatKeretaTBTableAdapter.Fill(Me.AMADBDataSet.KatKeretaTB)
            Kereta.KeretaTBTableAdapter.Fill(Kereta.AMADBDataSet.KeretaTB)
            Kereta.KatKeretaTBTableAdapter.Fill(Kereta.AMADBDataSet.KatKeretaTB)
        Else
            Me.KeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KeretaTB, Login.hak_seksi)
            Me.KatKeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KatKeretaTB, Login.hak_seksi)
            Kereta.KeretaTBTableAdapter.FillSeksi(Kereta.AMADBDataSet.KeretaTB, Login.hak_seksi)
            Kereta.KatKeretaTBTableAdapter.FillSeksi(Kereta.AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        End If
        baru()
        MsgBox("Data Berhasil Ditambahkan!", MsgBoxStyle.Information, "Sukses!")
    End Function

    Private Function NoUrutFunc(awal As String)
        Try
            Dim noakhir As String = awal.Substring(11, 3)
            If noakhir = "XXX" Then
                noakhir = "000"
            Else
                noakhir = noakhir
            End If
            If noakhir = "ZZ9" Then
                MsgBox("Penomoran Penuh!!", MsgBoxStyle.Critical, "ERROR!!")
            ElseIf noakhir = "Z99" Then
                noakhir = "ZA0"
            ElseIf noakhir = "999" Then
                noakhir = "A00"
            ElseIf IsNumeric(noakhir.Substring(0, 1)) = True Then
                nourut = Convert.ToInt32(noakhir)
                nourut = nourut + 1
                hasil = nourut.ToString("D3")
                Return awal.Substring(0, 11) & hasil & awal.Substring(14, 1) & Date.Now.ToString("yy") & "0"
            ElseIf IsNumeric(noakhir.Substring(0, 1)) = False And IsNumeric(noakhir.Substring(1, 1)) = True Then
                nourut = Convert.ToInt32(noakhir.Substring(1, 2))
                prefix1 = noakhir.Substring(0, 1)
                If nourut = "99" Then
                    prefix1 = Chr(Asc(prefix1) + 1)
                    nourut = "00"
                Else
                    nourut = nourut + 1
                End If
                hasil = nourut.ToString("D2")
                Return awal.Substring(0, 11) & prefix1 & hasil & awal.Substring(14, 1) & Date.Now.ToString("yy") & "0"
            ElseIf IsNumeric(noakhir.Substring(1, 1)) = False And IsNumeric(noakhir.Substring(2, 1)) = True Then
                nourut = Convert.ToInt32(noakhir.Substring(2, 1))
                prefix1 = noakhir.Substring(0, 1)
                prefix2 = noakhir.Substring(1, 1)
                If prefix2 = "Z" And nourut = 9 Then
                    prefix1 = Chr(Asc(prefix1) + 1)
                    prefix2 = "A"
                    nourut = 0
                Else
                    If nourut = 9 Then
                        prefix2 = Chr(Asc(prefix2) + 1)
                        nourut = 0
                    Else
                        nourut = nourut + 1
                    End If
                End If
                hasil = nourut.ToString("D1")
                Return awal.Substring(0, 11) & prefix1 & prefix2 & hasil & awal.Substring(14, 1) & Date.Now.ToString("yy") & "0"
            Else
                MsgBox("Error!!", MsgBoxStyle.Critical, "Error")
            End If
        Catch ex As Exception
            Return "Error!!"
        End Try
    End Function

    Private Sub BatalButton_Click(sender As Object, e As EventArgs) Handles TutupButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Kereta.Enabled = True
    End Sub

    Private Sub InputKereta_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        baru()
    End Sub

    Private Sub DetailButton_Click(sender As Object, e As EventArgs) Handles DetailButton.Click
        KatKeretaDetail.KatKeretaTBBindingSource.Filter = "nama = '" & ComboBox1.Text & "'"
        KatKeretaDetail.Show(Me)
        Me.Enabled = False
    End Sub

    Private Sub SelesaiButton_Click(sender As Object, e As EventArgs) Handles SelesaiButton.Click
        addkereta()
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Kereta.Enabled = True
    End Sub

    Private Sub TambahBaruButton_Click(sender As Object, e As EventArgs) Handles TambahBaruButton.Click
        addkereta()
    End Sub

    Private Sub InputKereta_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Kereta.Enabled = True
    End Sub
End Class