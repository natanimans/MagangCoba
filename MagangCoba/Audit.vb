Imports System.ComponentModel

Public Class Audit
    Public Sub AuditLoad()
        Me.Controls.Clear()
        Me.InitializeComponent()
        EnableDoubleBuffered(AuditTBDataGridView)

        Me.UserTBTableAdapter.Fill(Me.AMADBDataSet.UserTB)
        Me.KatKeretaTBTableAdapter.FillSeksi(Me.AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        UserTBDataGridView.Sort(UserTBDataGridView.Columns(0), ListSortDirection.Ascending)
        PeriodeNumericUpDown.Value = Date.Now.Year
    End Sub
    Private Sub Audit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AuditLoad()
    End Sub

    Private Sub Audit_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.PictureBox1.Visible = True
        MenuUtama.WarningButton.Visible = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        InputAudit.Show(Me)
        InputAudit.InputAuditLoad()
    End Sub

    Private Sub AuditTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles AuditTBDataGridView.CellContentClick
        If e.ColumnIndex = 10 Then
            AuditDetail.AuditDetTBBindingSource.Filter = "auditid = '" & AuditTBDataGridView.Rows(e.RowIndex).Cells(0).Value & "'"
            AuditDetail.AuditTBBindingSource.Filter = "auditid = '" & AuditTBDataGridView.Rows(e.RowIndex).Cells(0).Value & "'"
            AuditDetail.Show(Me)
            Me.Enabled = False
            MenuUtama.Enabled = False
        End If
    End Sub

    Private Sub FilterComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles FilterComboBox.SelectedIndexChanged
        ListComboBox.Text = ""
        If FilterComboBox.SelectedIndex = 0 Or FilterComboBox.SelectedIndex = 2 Then
            FilterTextBox.Visible = True
            ListComboBox.Visible = False
            Filter1DateTimePicker.Visible = False
            Filter2DateTimePicker.Visible = False
            PeriodeNumericUpDown.Visible = False
            PeriodeComboBox.Visible = False
        ElseIf FilterComboBox.SelectedIndex = 1 Or FilterComboBox.SelectedIndex = 3 Or FilterComboBox.SelectedIndex = 6 Then
            FilterTextBox.Visible = False
            ListComboBox.Visible = True
            ListComboBox.Enabled = True
            Filter1DateTimePicker.Visible = False
            Filter2DateTimePicker.Visible = False
            PeriodeNumericUpDown.Visible = False
            PeriodeComboBox.Visible = False

            If FilterComboBox.SelectedIndex = 1 Then
                ListComboBox.Items.Clear()
                ListComboBox.Items.Add("Periodik")
                ListComboBox.Items.Add("Harian")
            ElseIf FilterComboBox.SelectedIndex = 3 Then
                ListComboBox.Items.Clear()
                If KatKeretaTBDataGridView.Rows.Count < 1 Then
                    ListComboBox.Enabled = False
                    ListComboBox.Text = "Kategori Tidak Ditemukan!!"
                Else
                    For i As Integer = 0 To KatKeretaTBDataGridView.Rows.Count - 1
                        Dim item As String = KatKeretaTBDataGridView.Rows(i).Cells(0).Value.ToString()
                        ListComboBox.Items.Add(item)
                    Next
                End If
            ElseIf FilterComboBox.SelectedIndex = 6 Then
                ListComboBox.Items.Clear()
                For i As Integer = 0 To UserTBDataGridView.Rows.Count - 1
                    Dim item As String = UserTBDataGridView.Rows(i).Cells(0).Value.ToString()
                    ListComboBox.Items.Add(item)
                Next
            End If
        ElseIf FilterComboBox.SelectedIndex = 4 Then
            FilterTextBox.Visible = False
            ListComboBox.Visible = False
            PeriodeNumericUpDown.Visible = True
            PeriodeComboBox.Visible = True
            Filter1DateTimePicker.Visible = False
            Filter2DateTimePicker.Visible = False
        ElseIf FilterComboBox.SelectedIndex = 5 Then
            FilterTextBox.Visible = False
            ListComboBox.Visible = False
            PeriodeNumericUpDown.Visible = False
            PeriodeComboBox.Visible = False
            Filter1DateTimePicker.Visible = True
            Filter2DateTimePicker.Visible = True
        End If
    End Sub

    Private Sub CariButton_Click(sender As Object, e As EventArgs) Handles CariButton.Click
        Dim counterror As Integer = 0
        If Login.hak_seksi <> "P4C" Then
            If FilterComboBox.SelectedIndex = 0 Or FilterComboBox.SelectedIndex = 2 Then
                If FilterTextBox.TextLength < 1 Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    If FilterComboBox.SelectedIndex = 0 Then
                        AuditTBBindingSource.Filter = "auditid LIKE '%" & FilterTextBox.Text & "%' and namaseksi = '" & Login.hak_seksi & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 2 Then
                        AuditTBBindingSource.Filter = "keretaid LIKE '%" & FilterTextBox.Text & "%' and namaseksi = '" & Login.hak_seksi & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = 1 Or FilterComboBox.SelectedIndex = 3 Or FilterComboBox.SelectedIndex = 6 Then
                If ListComboBox.Text = "" Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    If FilterComboBox.SelectedIndex = 1 Then
                        AuditTBBindingSource.Filter = "jaudit LIKE '%" & ListComboBox.SelectedItem & "%' and namaseksi = '" & Login.hak_seksi & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 3 Then
                        AuditTBBindingSource.Filter = "nama = '" & ListComboBox.SelectedItem & "' and namaseksi = '" & Login.hak_seksi & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 6 Then
                        AuditTBBindingSource.Filter = "namalengkap = '" & ListComboBox.SelectedItem & "' and namaseksi = '" & Login.hak_seksi & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = 4 Then
                If PeriodeComboBox.Text = "" Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    Dim periodeawal As String = ""
                    Dim periodeakhir As String = ""
                    Dim bulanawal As String = ""
                    Dim bulanakhir As String = ""

                    If PeriodeComboBox.SelectedIndex = 0 Then
                        bulanawal = "01/01"
                        bulanakhir = "30/04"
                    ElseIf PeriodeComboBox.SelectedIndex = 1 Then
                        bulanawal = "01/05"
                        bulanakhir = "31/08"
                    ElseIf PeriodeComboBox.SelectedIndex = 2 Then
                        bulanawal = "01/09"
                        bulanakhir = "31/12"
                    End If

                    periodeawal = bulanawal & "/" & PeriodeNumericUpDown.Value
                    periodeakhir = bulanakhir & "/" & PeriodeNumericUpDown.Value

                    AuditTBBindingSource.Filter = "jaudit = 'Periodik' and tanggalaudit >= #" & Convert.ToDateTime(periodeawal) & "#  and tanggalaudit <= #" & Convert.ToDateTime(periodeakhir) & "# and namaseksi = '" & Login.hak_seksi & "'"
                    Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                End If
            ElseIf FilterComboBox.SelectedIndex = 5 Then
                If Filter1DateTimePicker.Value > Filter2DateTimePicker.Value Then
                    MsgBox("Input Tanggal Salah!!", MsgBoxStyle.Critical, "ERROR!!")
                    counterror += 1
                Else
                    AuditTBBindingSource.Filter = "tanggalaudit >= #" & Filter1DateTimePicker.Value.Date & "#  and tanggalaudit <= #" & Filter2DateTimePicker.Value.Date & "# and namaseksi = '" & Login.hak_seksi & "'"
                    Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                End If
            End If
        Else
            If FilterComboBox.SelectedIndex = 0 Or FilterComboBox.SelectedIndex = 2 Then
                If FilterTextBox.TextLength < 1 Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    If FilterComboBox.SelectedIndex = 0 Then
                        AuditTBBindingSource.Filter = "auditid LIKE '%" & FilterTextBox.Text & "%'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 2 Then
                        AuditTBBindingSource.Filter = "keretaid LIKE '%" & FilterTextBox.Text & "%'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = 1 Or FilterComboBox.SelectedIndex = 3 Or FilterComboBox.SelectedIndex = 6 Then
                If ListComboBox.Text = "" Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    If FilterComboBox.SelectedIndex = 1 Then
                        AuditTBBindingSource.Filter = "jaudit LIKE '%" & ListComboBox.SelectedItem & "%'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 3 Then
                        AuditTBBindingSource.Filter = "nama = '" & ListComboBox.SelectedItem & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    ElseIf FilterComboBox.SelectedIndex = 6 Then
                        AuditTBBindingSource.Filter = "namalengkap = '" & ListComboBox.SelectedItem & "'"
                        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                    End If
                End If
            ElseIf FilterComboBox.SelectedIndex = 4 Then
                If PeriodeComboBox.Text = "" Then
                    MsgBox("Parameter Kosong!!", MsgBoxStyle.Critical, "Error!!")
                    counterror += 1
                Else
                    Dim periodeawal As String = ""
                    Dim periodeakhir As String = ""
                    Dim bulanawal As String = ""
                    Dim bulanakhir As String = ""

                    If PeriodeComboBox.SelectedIndex = 0 Then
                        bulanawal = "01/01"
                        bulanakhir = "30/04"
                    ElseIf PeriodeComboBox.SelectedIndex = 1 Then
                        bulanawal = "01/05"
                        bulanakhir = "31/08"
                    ElseIf PeriodeComboBox.SelectedIndex = 2 Then
                        bulanawal = "01/09"
                        bulanakhir = "31/12"
                    End If

                    periodeawal = bulanawal & "/" & PeriodeNumericUpDown.Value
                    periodeakhir = bulanakhir & "/" & PeriodeNumericUpDown.Value

                    AuditTBBindingSource.Filter = "jaudit = 'Periodik' and tanggalaudit >= #" & Convert.ToDateTime(periodeawal) & "#  and tanggalaudit <= #" & Convert.ToDateTime(periodeakhir) & "#"
                    Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                End If
            ElseIf FilterComboBox.SelectedIndex = 5 Then
                If Filter1DateTimePicker.Value > Filter2DateTimePicker.Value Then
                    MsgBox("Input Tanggal Salah!!", MsgBoxStyle.Critical, "ERROR!!")
                    counterror += 1
                Else
                    AuditTBBindingSource.Filter = "tanggalaudit >= #" & Filter1DateTimePicker.Value.Date & "#  and tanggalaudit <= #" & Filter2DateTimePicker.Value.Date & "#"
                    Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
                End If
            End If
        End If
        If counterror > 0 Then
        Else
            Label4.Text = "Jumlah Data: " & AuditTBDataGridView.RowCount
            If AuditTBDataGridView.RowCount < 1 Then
                MsgBox("Data Tidak Ditemukan!!", MsgBoxStyle.Information, "Informasi")
            ElseIf AuditTBDataGridView.RowCount > 1000 Then
                MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
            End If
        End If
    End Sub
End Class