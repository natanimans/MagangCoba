Imports System.ComponentModel

Public Class InputAudit
    Dim idkereta As String = ""
    Dim katidkereta As String = ""
    Dim tipe As String = ""
    Dim judge As String = ""
    Dim jenisaudit As String = ""
    Dim countjudge As Integer = 0
    Dim counterror As Integer = 0
    Dim audittb As New AMADBDataSetTableAdapters.AuditTBTableAdapter
    Dim auditdettb As New AMADBDataSetTableAdapters.AuditDetTBTableAdapter
    Dim keretatb As New AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Dim maintenancetb As New AMADBDataSetTableAdapters.MaintenanceTBTableAdapter
    Dim maintenancedettb As New AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
    Dim hasilperiode As String = periode()

    Public Sub InputAuditLoad()
        NamaComboBox.Visible = True
        Panel1.Visible = False
        Me.KeretaTBTableAdapter.FillPeriodik(Me.AMADBDataSet.KeretaTB, hasilperiode, Login.hak_seksi)
        Me.KatKeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        Me.JudgementTBTableAdapter.Fill(Me.AMADBDataSet.JudgementTB)
        Me.AuditTBTableAdapter.FillSeksi(Me.AMADBDataSet.AuditTB, Login.hak_seksi)
        Me.AuditDetTBTableAdapter.Fill(Me.AMADBDataSet.AuditDetTB)

        If KatKeretaTBDataGridView.Rows.Count < 1 Then
            Panel1.Visible = True
        Else
            Panel1.Visible = False
        End If

        isinocombo()

        For i As Integer = 0 To JudgementTBDataGridView.Rows.Count - 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(i).Cells(0).Value = JudgementTBDataGridView.Rows(i).Cells(2).Value
            DataGridView1.Rows(i).Cells(1).Value = True
            DataGridView1.Rows(i).Cells(2).Value = JudgementTBDataGridView.Rows(i).Cells(1).Value
            DataGridView1.Rows(i).Cells(3).Value = JudgementTBDataGridView.Rows(i).Cells(0).Value
            DataGridView1.Rows(i).Cells(4).Value = ""
            DataGridView1.Rows(i).Cells(4).ReadOnly = True
            DataGridView1.Rows(i).Cells(5).Value = ""
            DataGridView1.Rows(i).Cells(5).ReadOnly = True
        Next
    End Sub

    Public Sub nourutaudit()
        AuditidTextBox.Text = AuditidTextBox.Text & "" & Date.Today.ToString("yyMMdd")
    End Sub

    Public Sub tambahbaru()
        counterror = 0
        countjudge = 0
        If RadioButton1.Checked = True Then
            jenisaudit = "Periodik"
        ElseIf RadioButton2.Checked = True Then
            jenisaudit = "Harian"
        End If

        'Hitung NG
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If DataGridView1.Rows(i).Cells(1).Value = True Then
            ElseIf DataGridView1.Rows(i).Cells(1).Value = False Then
                countjudge += 1
            End If
        Next

        'Check apakah Saat audit harian ada Checkpoint yang NG, jika tidak tampilkan error
        If RadioButton2.Checked = True And countjudge < 1 Then
            MsgBox("Audit Harian Error!!", MsgBoxStyle.Critical, "Error!!")
        Else
            'Check apakah sudah input nomor kereta
            If AuditidTextBox.TextLength > 2 Then
                'countererror, untuk menghitung apakah ada checkpoint yang NG tapi tidak ada keterangan
                For i As Integer = 0 To DataGridView1.Rows.Count - 1
                    If DataGridView1.Rows(i).Cells(1).Value = True Then
                    ElseIf DataGridView1.Rows(i).Cells(1).Value = False And DataGridView1.Rows(i).Cells(4).Value.ToString <> "" And DataGridView1.Rows(i).Cells(5).Value.ToString <> "" Then
                    ElseIf DataGridView1.Rows(i).Cells(1).Value = False And DataGridView1.Rows(i).Cells(4).Value.ToString = "" And DataGridView1.Rows(i).Cells(5).Value.ToString = "" Then
                        counterror += 1
                    End If
                Next

                'Check countererror, jika ada checkpoint yang NG tapi tidak ada keterangan tampilkan Error
                If counterror = 0 Then
                    'Input Data Audit dengan Judge OK
                    audittb.InsertAuditQuery(AuditidTextBox.Text, Login.hak_seksi, jenisaudit, NamaComboBox.Text, tipe, idkereta, Date.Now.ToShortDateString, Login.iduser, Login.namauser, "OK", katidkereta)
                    AuditTBRefresh(Login.hak_seksi)

                    'Input Data AuditDet
                    For i As Integer = 0 To DataGridView1.Rows.Count - 1
                        If DataGridView1.Rows(i).Cells(1).Value = True Then
                            judge = "OK"
                        ElseIf DataGridView1.Rows(i).Cells(1).Value = False Then
                            judge = "NG"
                        End If
                        auditdettb.InsertAuditDetQuery(AuditidTextBox.Text, DataGridView1.Rows(i).Cells(3).Value.ToString, DataGridView1.Rows(i).Cells(2).Value.ToString, DataGridView1.Rows(i).Cells(0).Value.ToString, DataGridView1.Rows(i).Cells(4).Value.ToString, DataGridView1.Rows(i).Cells(5).Value.ToString, judge)
                    Next
                    AuditDetTBRefresh()

                    'Check Apakah ada checkpoint NG, jika ada Update data Judge Audit NG & Update Last Audit dan Last Judgement Kereta
                    If countjudge < 1 Then
                        keretatb.UpdateLastAuditJudgeQuery(Date.Now.ToShortDateString, "OK", idkereta)
                    Else
                        audittb.UpdateHasilJudgeQuery("NG", AuditidTextBox.Text)
                        keretatb.UpdateLastAuditJudgeQuery(Date.Now.ToShortDateString, "NG", idkereta)

                        'Input Data Maintenance
                        maintenancetb.InsertMainAuditQuery("M" & AuditidTextBox.Text.Substring(1, 25), Login.hak_seksi, jenisaudit, NamaComboBox.Text, tipe, idkereta, "NG", katidkereta)
                        MaintenanceTBRefresh(Login.hak_seksi)

                        'Input Data Maintenance Detail
                        For i As Integer = 0 To DataGridView1.Rows.Count - 1
                            If DataGridView1.Rows(i).Cells(1).Value = True Then
                                judge = "OK"
                            ElseIf DataGridView1.Rows(i).Cells(1).Value = False Then
                                judge = "NG"
                            End If
                            maintenancedettb.InsertMainAuditQuery("M" & AuditidTextBox.Text.Substring(1, 25), DataGridView1.Rows(i).Cells(3).Value.ToString, DataGridView1.Rows(i).Cells(2).Value.ToString, DataGridView1.Rows(i).Cells(0).Value.ToString, DataGridView1.Rows(i).Cells(4).Value.ToString, DataGridView1.Rows(i).Cells(5).Value.ToString, judge)
                        Next
                        MaintenanceDetTBRefresh()
                    End If
                    KeretaTBRefresh(Login.hak_seksi)
                    Me.KeretaTBTableAdapter.FillPeriodik(Me.AMADBDataSet.KeretaTB, hasilperiode, Login.hak_seksi)
                    AuditTBRefresh(Login.hak_seksi)
                    MsgBox("Data Berhasil Ditambahkan", MsgBoxStyle.Information, "Sukses!!")
                    isinocombo()
                    DataGridView1.Columns(4).ReadOnly = True
                    RadioButton1.Checked = True
                ElseIf counterror <> 0 Then
                    MsgBox("Findings Tidak Sesuai!!", MsgBoxStyle.Critical, "ERROR!!")
                End If
            Else
                MsgBox("Nomor Kereta Kosong!!", MsgBoxStyle.Critical, "ERROR!!")
            End If
        End If
    End Sub

    Public Sub isinocombo()
        Try
            AuditidTextBox.Text = AuditidTextBox.Text.Substring(0, 2)
            KeretaTBBindingSource.Filter = "nama = '" & NamaComboBox.Text & "'"
            katidkereta = KeretaTBDataGridView.Rows(0).Cells(3).Value
            tipe = KeretaTBDataGridView.Rows(0).Cells(2).Value
            ComboBox1.Items.Clear()
            If KeretaTBDataGridView.Rows.Count < 1 Then
                ComboBox1.Enabled = False
            ElseIf KeretaTBDataGridView.Rows.Count >= 1 Then
                ComboBox1.Enabled = True
            End If
            For i As Integer = 0 To KeretaTBDataGridView.Rows.Count - 1
                Dim item As String = KeretaTBDataGridView.Rows(i).Cells(0).Value.ToString().Substring(11, 3)
                ComboBox1.Items.Add(item)
                ComboBox1.Sorted = True
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub InputAudit_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TambahButton_Click(sender As Object, e As EventArgs) Handles TambahButton.Click
        tambahbaru()
        isinocombo()
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        AuditidTextBox.Text = "AP"
        CheckBox1.Enabled = True
        Me.KeretaTBTableAdapter.FillPeriodik(Me.AMADBDataSet.KeretaTB, hasilperiode, Login.hak_seksi)
        isinocombo()
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        AuditidTextBox.Text = "AH"
        CheckBox1.Enabled = False
        CheckBox1.Checked = False
        Me.KeretaTBTableAdapter.FillHarian(Me.AMADBDataSet.KeretaTB, Date.Now.ToShortDateString, Login.hak_seksi)
        isinocombo()
        DataGridView1.Enabled = True
    End Sub

    Private Sub NamaComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles NamaComboBox.SelectedIndexChanged
        isinocombo()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        nourutaudit()
        idkereta = KeretaTBDataGridView.Rows(ComboBox1.SelectedIndex).Cells(0).Value.ToString()
        AuditidTextBox.Text = AuditidTextBox.Text.Substring(0, 8) & "" & KeretaTBDataGridView.Rows(ComboBox1.SelectedIndex).Cells(0).Value.ToString()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Try
            If e.ColumnIndex = 1 Then
                If DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = True Then
                    DataGridView1.Rows(e.RowIndex).Cells(4).ReadOnly = False
                    DataGridView1.Rows(e.RowIndex).Cells(5).ReadOnly = False
                ElseIf DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = False Then
                    DataGridView1.Rows(e.RowIndex).Cells(4).ReadOnly = True
                    DataGridView1.Rows(e.RowIndex).Cells(4).Value = ""
                    DataGridView1.Rows(e.RowIndex).Cells(5).ReadOnly = True
                    DataGridView1.Rows(e.RowIndex).Cells(5).Value = ""
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            KeretaTBRefresh(Login.hak_seksi)
            isinocombo()
            TambahButton.Enabled = False
            SelesaiButton.Enabled = False
            DataGridView1.Enabled = False
        ElseIf CheckBox1.Checked = False Then
            DataGridView1.Enabled = True
            Me.KeretaTBTableAdapter.FillPeriodik(Me.AMADBDataSet.KeretaTB, hasilperiode, Login.hak_seksi)
            isinocombo()
            TambahButton.Enabled = True
            SelesaiButton.Enabled = True
        End If
    End Sub

    Private Sub SelesaiButton_Click(sender As Object, e As EventArgs) Handles SelesaiButton.Click
        tambahbaru()
        isinocombo()
        Me.Hide()
        MenuUtama.Enabled = True
        Audit.Enabled = True
    End Sub

    Private Sub BatalButton_Click(sender As Object, e As EventArgs) Handles BatalButton.Click
        Me.Hide()
        MenuUtama.Enabled = True
        Audit.Enabled = True
    End Sub

    Private Sub InputAudit_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Enabled = True
        Audit.Enabled = True
    End Sub

    Private Sub AuditidTextBox_TextChanged(sender As Object, e As EventArgs) Handles AuditidTextBox.TextChanged
        DataGridView1.Rows.Clear()
        For i As Integer = 0 To JudgementTBDataGridView.Rows.Count - 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(i).Cells(0).Value = JudgementTBDataGridView.Rows(i).Cells(2).Value
            DataGridView1.Rows(i).Cells(1).Value = True
            DataGridView1.Rows(i).Cells(2).Value = JudgementTBDataGridView.Rows(i).Cells(1).Value
            DataGridView1.Rows(i).Cells(3).Value = JudgementTBDataGridView.Rows(i).Cells(0).Value
            DataGridView1.Rows(i).Cells(4).Value = ""
            DataGridView1.Rows(i).Cells(5).Value = ""
        Next
        If AuditidTextBox.TextLength > 3 Then
            DataGridView1.Enabled = True
        Else
            DataGridView1.Enabled = False
        End If
    End Sub
End Class