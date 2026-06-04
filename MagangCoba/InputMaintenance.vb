Imports System.ComponentModel

Public Class InputMaintenance
    Dim stokbarang As Integer = 0
    Private Sub BatalButton_Click(sender As Object, e As EventArgs)
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Maintenance.Enabled = True
    End Sub

    Private Sub InputMaintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        Me.ToolsTBTableAdapter.Fill(Me.AMADBDataSet.ToolsTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.KatKeretaTB' table. You can move, or remove it, as needed.
        KatKeretaTBRefresh(Login.hak_seksi)
        'TODO: This line of code loads data into the 'AMADBDataSet.KeretaTB' table. You can move, or remove it, as needed.
        KeretaTBRefresh(Login.hak_seksi)
        'TODO: This line of code loads data into the 'AMADBDataSet.AuditTB' table. You can move, or remove it, as needed.
        AuditTBRefresh(Login.hak_seksi)
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceDetTB' table. You can move, or remove it, as needed.
        MaintenanceDetTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceTB' table. You can move, or remove it, as needed.
        Me.MaintenanceTBTableAdapter.FillInput(Me.AMADBDataSet.MaintenanceTB, "Periodik")

        MaintenanceTBBindingSource.Filter = "nama = '" & NamaComboBox.Text & "'"
        ComboBox1.Items.Clear()
        If MaintenanceTBDataGridView.Rows.Count < 1 Then
            ComboBox1.Enabled = False
        ElseIf MaintenanceTBDataGridView.Rows.Count >= 1 Then
            ComboBox1.Enabled = True
            isicombobox()
        End If
    End Sub

    Public Sub isicombobox()
        ComboBox1.Items.Clear()
        For i As Integer = 0 To MaintenanceTBDataGridView.Rows.Count - 1
            Dim item As String = MaintenanceTBDataGridView.Rows(i).Cells(4).Value.ToString().Substring(11, 3)
            ComboBox1.Items.Add(item)
            ComboBox1.Sorted = True
        Next
    End Sub

    Private Sub NamaComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles NamaComboBox.SelectedIndexChanged
        MaintenanceTBBindingSource.Filter = "nama = '" & NamaComboBox.Text & "'"
        ComboBox1.Items.Clear()
        If MaintenanceTBDataGridView.Rows.Count < 1 Then
            ComboBox1.Enabled = False
        ElseIf MaintenanceTBDataGridView.Rows.Count >= 1 Then
            ComboBox1.Enabled = True
            isicombobox()
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        MaintenanceIdTextBox.Text = "MP"
        Me.MaintenanceTBTableAdapter.FillInput(Me.AMADBDataSet.MaintenanceTB, "Periodik")
        If MaintenanceTBDataGridView.Rows.Count < 1 Then
            ComboBox1.Enabled = False
        ElseIf MaintenanceTBDataGridView.Rows.Count >= 1 Then
            isicombobox()
            ComboBox1.Enabled = True
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        MaintenanceIdTextBox.Text = "MH"
        Me.MaintenanceTBTableAdapter.FillInput(Me.AMADBDataSet.MaintenanceTB, "Harian")
        If MaintenanceTBDataGridView.Rows.Count < 1 Then
            ComboBox1.Enabled = False
        ElseIf MaintenanceTBDataGridView.Rows.Count >= 1 Then
            isicombobox()
            ComboBox1.Enabled = True
        End If
    End Sub

    Private Sub InputMaintenance_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Maintenance.Enabled = True
        Maintenance.Focus()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        AuditTBBindingSource.Filter = "nama = '" & NamaComboBox.Text & "'"
        Dim iddepan As String = AuditTBDataGridView.Rows(0).Cells(3).Value.ToString.Substring(0, 11)
        Dim idbelakang As String = AuditTBDataGridView.Rows(0).Cells(3).Value.ToString.Substring(14, 4)
        MaintenanceTBBindingSource.Filter = "keretaid = '" & iddepan & ComboBox1.Text & idbelakang & "'"
        Dim mainid As String = MaintenanceTBDataGridView.Rows(0).Cells(0).Value.ToString
        MaintenanceIdTextBox.Text = mainid
        MaintenanceDetTBBindingSource.Filter = "maintenanceid = '" & mainid & "' and judge = 'NG'"
        DataGridView1.Rows.Clear()
        For i As Integer = 0 To MaintenanceDetTBDataGridView.Rows.Count - 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(i).Cells(0).Value = MaintenanceDetTBDataGridView.Rows(i).Cells(1).Value
            DataGridView1.Rows(i).Cells(1).Value = MaintenanceDetTBDataGridView.Rows(i).Cells(2).Value
            DataGridView1.Rows(i).Cells(2).Value = MaintenanceDetTBDataGridView.Rows(i).Cells(3).Value
            DataGridView1.Rows(i).Cells(3).Value = MaintenanceDetTBDataGridView.Rows(i).Cells(4).Value
            DataGridView1.Rows(i).Cells(6).Value = MaintenanceDetTBDataGridView.Rows(i).Cells(5).Value
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'check NG
        Dim hasiljudge As String = "OK"
        Dim errorcount As Integer = 0
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If DataGridView1.Rows(i).Cells(6).Value = "NG" Then
                hasiljudge = "NG"
            End If
        Next

        'update Maintenance Detail
        Dim db As New AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
        Dim dbtools As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            ToolsTBBindingSource.Filter = "nama = '" & DataGridView1.Rows(i).Cells(4).Value & "'"
            If ToolsTBDataGridView.Rows(0).Cells(1).Value <> "Sapu" Then
                If ToolsTBDataGridView.Rows(0).Cells(1).Value < 1 Then
                    MsgBox("Stok " & DataGridView1.Rows(i).Cells(4).Value & " kosong!!", MsgBoxStyle.Critical, "Error!!")
                    errorcount += 1
                ElseIf ToolsTBDataGridView.Rows(0).Cells(1).Value < DataGridView1.Rows(i).Cells(5).Value Then
                    MsgBox("Stok " & DataGridView1.Rows(i).Cells(4).Value & " Kurang!!", MsgBoxStyle.Critical, "Error!!")
                    errorcount += 1
                End If
            Else
                'bikin buat bbarang yang gak abis
            End If
        Next

        If errorcount > 0 Then
        Else
            'update maintenance
            Dim db1 As New AMADBDataSetTableAdapters.MaintenanceTBTableAdapter
            db1.UpdateMaintenanceQuery(Date.Now.ToShortDateString, Login.iduser, Login.namauser, hasiljudge, MaintenanceIdTextBox.Text)

            'update last judgement & last maintenance
            Dim db2 As New AMADBDataSetTableAdapters.KeretaTBTableAdapter
            db2.UpdateLastMainjudgeQuery(Date.Now.ToShortDateString, hasiljudge, MaintenanceIdTextBox.Text.Substring(8, 18))

            MsgBox("Data Berhasil Ditambahkan!!", MsgBoxStyle.Information, "Berhasil!!")
            ToolsTBRefresh()
            KatKeretaTBRefresh(Login.hak_seksi)
            KeretaTBRefresh(Login.hak_seksi)
            AuditTBRefresh(Login.hak_seksi)
            MaintenanceDetTBRefresh()
            MaintenanceTBRefresh(Login.hak_seksi)
            Me.MaintenanceTBTableAdapter.FillInput(Me.AMADBDataSet.MaintenanceTB, "Periodik")
            ToolsTBBindingSource.RemoveFilter()
            isicombobox()
        End If

    End Sub

End Class