Imports System.ComponentModel

Public Class Kereta
    Dim kategoriid As String = ""
    Dim db As New AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Dim ubahjumlah As New AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Dim jumlahawal As Integer = 0
    Dim selisihawal As Integer = 0

    Private Sub Kereta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KatKeretaTBRefresh(Login.hak_seksi)
        'KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.SelectedItem & "'"
        If Login.hak_akses.Contains("PIC") Then
            InputBaruButton.Visible = False
        End If
        EnableDoubleBuffered(KeretaTBDataGridView)

        Try
            If KeretaTBDataGridView.Rows.Count > 1 Then
                KeretaTBDataGridView.Rows.Clear()
            End If
            kategoriid = KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Kereta_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        KategoriComboBox.SelectedIndex = 0
        MenuUtama.PictureBox1.Visible = True
        MenuUtama.WarningButton.Visible = True
    End Sub

    Private Sub InputBaruButton_Click(sender As Object, e As EventArgs) Handles InputBaruButton.Click
        InputKereta.Show(Me)
        InputKereta.InputKeretaLoad()
        Me.Enabled = False
        MenuUtama.Enabled = False
    End Sub

    Private Sub CariButton_Click(sender As Object, e As EventArgs) Handles CariButton.Click
        If FilterComboBox.SelectedIndex = "0" Then
            If FilterTextBox.TextLength < 1 Then
                MsgBox("Parameter Kosong!!", MsgBoxStyle.Information, "Informasi")
            Else
                KeretaTBBindingSource.Filter = "keretaid LIKE '%" & FilterTextBox.Text & "%'"
                KeretaTBRefresh(Login.hak_seksi)
                If KeretaTBDataGridView.RowCount < 1 Then
                    MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
                ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                    MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
                End If
            End If
        ElseIf FilterComboBox.SelectedIndex = "1" Then
            KeretaTBBindingSource.Filter = "katkeretaid = '" & kategoriid & "'"
            KeretaTBRefresh(Login.hak_seksi)
            If KeretaTBDataGridView.RowCount < 1 Then
                MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
            ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
            End If
        End If
        Label3.Text = "Jumlah data: " & KeretaTBDataGridView.RowCount
    End Sub

    Private Sub FilterComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles FilterComboBox.SelectedIndexChanged
        Label4.Visible = False
        KategoriComboBox.Visible = True
        If FilterComboBox.SelectedIndex = "0" Then
            Panel1.Visible = False
            FilterTextBox.Visible = True
            CariButton.Visible = True
        ElseIf FilterComboBox.SelectedIndex = "1" Then
            Panel1.Visible = True
            FilterTextBox.Visible = False
            CariButton.Visible = True
            KatKeretaTBBindingSource.RemoveFilter()
            KatKeretaTBBindingSource1.RemoveFilter()
            Me.KatKeretaTBTableAdapter.Fill(Me.AMADBDataSet.KatKeretaTB)
            If Login.hak_seksi = "P4C" Then
                KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.Text & "'"
            Else
                KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.Text & "' and namaseksi = '" & Login.hak_seksi & "'"
            End If
            If KatKeretaTBDataGridView.Rows.Count < 1 Then
                KategoriComboBox.Visible = False
                Label4.Visible = True
            Else
                kategoriid = KatKeretaTBDataGridView.Rows(0).Cells(0).Value
                Label4.Visible = False
                KategoriComboBox.Visible = True
            End If
        End If
    End Sub

    Private Sub KategoriComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles KategoriComboBox.SelectedIndexChanged
        KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.Text & "'"
        If KategoriComboBox.Text = "" Then
        Else
            kategoriid = KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString()
        End If
    End Sub

    Private Sub KeretaTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KeretaTBDataGridView.CellContentClick
        If e.ColumnIndex = 4 Then
            KeretaTBBindingSource1.Filter = "keretaid = '" & KeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            QRDetail.Close()
            QRDetail.PictureBox1.ImageLocation = KeretaTBDataGridView1.Rows(0).Cells(2).Value.ToString()
            QRDetail.Show(Me)
            Me.Enabled = False
        ElseIf e.ColumnIndex = 8 Then
            Dim result As DialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus Material Handling " & KeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & " ?", "WARNING!!!", MessageBoxButtons.YesNo)
            If result = DialogResult.No Then
            ElseIf result = DialogResult.Yes Then
                db.DeleteKeretaQuery(KeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString)

                KatKeretaTBBindingSource1.Filter = "nama = '" & KeretaTBDataGridView.Rows(e.RowIndex).Cells(3).Value.ToString & "'"
                Try
                    jumlahawal = KatKeretaTBDataGridView.Rows(0).Cells(15).Value
                    selisihawal = KatKeretaTBDataGridView.Rows(0).Cells(16).Value
                    ubahjumlah.UpdateJumlahSelisihQuery(jumlahawal - 1, selisihawal - 1, KeretaTBDataGridView.Rows(e.RowIndex).Cells(2).Value.ToString)
                    KatKeretaTBRefresh(Login.hak_seksi)
                Catch ex As Exception

                End Try
                KeretaTBRefresh(Login.hak_seksi)
                MsgBox("Data Berhasil Dihapus!", MsgBoxStyle.Information, "Sukses!")
            End If
        End If
    End Sub
End Class