Public Class daftaraudit
    Dim hasilperiode As String = periode()
    Dim kategoriid As String = ""
    Public Sub DaftarAuditLoad()
        Me.Controls.Clear()
        Me.InitializeComponent()
        If Login.hak_seksi = "P4C" Then
            Me.KatKeretaTBTableAdapter.Fill(AMADBDataSet.KatKeretaTB)
        Else
            Me.KatKeretaTBTableAdapter.FillSeksi(AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        End If
        EnableDoubleBuffered(KeretaTBDataGridView)
    End Sub

    Private Sub daftaraudit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub KeretaTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KeretaTBDataGridView.CellContentClick
        If e.ColumnIndex = 3 Then
            KeretaTBBindingSource1.Filter = "keretaid = '" & KeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            QRDetail.Close()
            QRDetail.PictureBox1.ImageLocation = KeretaTBDataGridView1.Rows(0).Cells(3).Value.ToString()
            QRDetail.Show(Me)
            Me.Enabled = False
        End If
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

    Private Sub CariButton_Click(sender As Object, e As EventArgs) Handles CariButton.Click
        If Login.hak_seksi = "P4C" Then
            If FilterComboBox.SelectedIndex = "0" Then
                If FilterTextBox.TextLength < 1 Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Information, "Informasi")
                Else
                    KeretaTBBindingSource.Filter = "keretaid LIKE '%" & FilterTextBox.Text & "%' and last_audit < #" & hasilperiode & "#"
                    KeretaTBRefresh(Login.hak_seksi)
                    If KeretaTBDataGridView.RowCount < 1 Then
                        MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
                    ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                        MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = "1" Then
                KeretaTBBindingSource.Filter = "katkeretaid = '" & kategoriid & "' and last_audit < #" & hasilperiode & "#"
                KeretaTBRefresh(Login.hak_seksi)
                If KeretaTBDataGridView.RowCount < 1 Then
                    MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
                ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                    MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
                End If
            End If
        Else
            If FilterComboBox.SelectedIndex = "0" Then
                If FilterTextBox.TextLength < 1 Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Information, "Informasi")
                Else
                    KeretaTBBindingSource.Filter = "keretaid LIKE '%" & FilterTextBox.Text & "%' and last_audit < #" & hasilperiode & "# and namaseksi = '" & Login.hak_seksi & "'"
                    KeretaTBRefresh(Login.hak_seksi)
                    If KeretaTBDataGridView.RowCount < 1 Then
                        MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
                    ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                        MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = "1" Then
                KeretaTBBindingSource.Filter = "katkeretaid = '" & kategoriid & "' and last_audit < #" & hasilperiode & "# and namaseksi = '" & Login.hak_seksi & "'"
                KeretaTBRefresh(Login.hak_seksi)
                If KeretaTBDataGridView.RowCount < 1 Then
                    MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
                ElseIf KeretaTBDataGridView.RowCount > 1000 Then
                    MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
                End If
            End If
        End If
        Label1.Text = "Jumlah data: " & hasilperiode
    End Sub

    Private Sub KategoriComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles KategoriComboBox.SelectedIndexChanged
        KatKeretaTBBindingSource1.Filter = "nama = '" & KategoriComboBox.Text & "'"
        If KategoriComboBox.Text = "" Then
        Else
            kategoriid = KatKeretaTBDataGridView.Rows(0).Cells(0).Value.ToString()
        End If
    End Sub

    Private Sub KeretaTBDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles KeretaTBDataGridView.CellFormatting
        Try
            For i As Integer = 0 To KeretaTBDataGridView.Rows.Count - 1
                If KeretaTBDataGridView.Rows(i).Cells(4).Value < periode1() Then
                    KeretaTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
End Class