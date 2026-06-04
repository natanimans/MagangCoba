Public Class daftarmaintenance
    Public Sub daftarmaintenanceload()
        Me.Controls.Clear()
        Me.InitializeComponent()
        If Login.hak_seksi = "p4c" Then
            Me.KatKeretaTBTableAdapter.Fill(AMADBDataSet.KatKeretaTB)
        Else
            Me.KatKeretaTBTableAdapter.FillSeksi(AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        End If
        EnableDoubleBuffered(KeretaTBDataGridView)
        Me.KeretaTBTableAdapter.FillPeriodik(Me.AMADBDataSet.KeretaTB, hasilperiode, Login.hak_seksi)
    End Sub


    Dim hasilperiode As Date = periode()
    Dim kategoriid As String = ""

    Private Sub keretatbdatagridview_cellcontentclick(sender As Object, e As DataGridViewCellEventArgs) Handles KeretaTBDataGridView.CellContentClick
        If e.ColumnIndex = 3 Then
            KeretaTBBindingSource1.Filter = "keretaid = '" & KeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            QRDetail.Close()
            QRDetail.PictureBox1.ImageLocation = KeretaTBDataGridView1.Rows(0).Cells(3).Value.ToString()
            QRDetail.Show(Me)
            Me.Enabled = False
        End If
    End Sub

    Private Sub filtercombobox_selectedindexchanged(sender As Object, e As EventArgs) Handles FilterComboBox.SelectedIndexChanged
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
    Private Sub daftarmaintenance_load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub caributton_click(sender As Object, e As EventArgs) Handles CariButton.Click
        If FilterComboBox.SelectedIndex = "0" Then
            If FilterTextBox.TextLength < 1 Then
                MsgBox("parameter kosong!!", MsgBoxStyle.Information, "informasi")
            Else
                KeretaTBBindingSource.Filter = "keretaid like '%" & FilterTextBox.Text & "%' and last_maintenance < #" & hasilperiode & "#"
                KeretaTBRefresh(Login.hak_seksi)
                If KeretaTBDataGridView.RowCount < 1 Then
                    MsgBox("data tidak ditemukan!!", MsgBoxStyle.Information, "informasi")
                ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                    MsgBox("lebih dari 1000 data ditemukan, kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "informasi")
                End If
            End If
        ElseIf FilterComboBox.SelectedIndex = "1" Then
            KeretaTBBindingSource.Filter = "katkeretaid = '" & kategoriid & "' and last_maintenance < #" & hasilperiode & "#"
            KeretaTBRefresh(Login.hak_seksi)
            If KeretaTBDataGridView.RowCount < 1 Then
                MsgBox("data tidak ditemukan!!", MsgBoxStyle.Information, "informasi")
            ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                MsgBox("lebih dari 1000 data ditemukan, kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "informasi")
            End If
        End If
        Label1.Text = "jumlah data: " & periode1()
    End Sub

    Private Sub kategoricombobox_selectedindexchanged(sender As Object, e As EventArgs) Handles KategoriComboBox.SelectedIndexChanged
        KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.Text & "'"
        If KategoriComboBox.Text = "" Then
        Else
            kategoriid = KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString()
        End If
    End Sub

    Private Sub keretatbdatagridview_cellformatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles KeretaTBDataGridView.CellFormatting
        Try
            For i As Integer = 0 To KeretaTBDataGridView.Rows.Count - 1
                If KeretaTBDataGridView.Rows(i).Cells(5).Value < periode1() Then
                    KeretaTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("error", MsgBoxStyle.Critical, "error")
        End Try
    End Sub
End Class