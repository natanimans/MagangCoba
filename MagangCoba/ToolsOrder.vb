Option Explicit On

Imports System.Threading
Imports System.Data.SqlClient    ' FOR SQL CONNECTION AND COMMAND.
Imports Excel = Microsoft.Office.Interop.Excel      ' EXCEL APPLICATION.
Imports System.ComponentModel

Public Class ToolsOrder
    Public xlAppToUpload As New Excel.Application
    Public xlAppToUpload1 = xlAppToUpload.Workbooks.Add()
    Public xlWorkSheetToUpload As Excel.Worksheet = xlAppToUpload.Sheets.Add()
    Dim iRowCnt As Integer = 4
    Dim iRowCnt1 As Integer = 0

    Public Sub ToolsOrderLoad()
        'TODO: This line of code loads data into the 'AMADBDataSet.UserTB' table. You can move, or remove it, as needed.
        Me.UserTBTableAdapter.Fill(Me.AMADBDataSet.UserTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        Me.ToolsTBTableAdapter.Fill(Me.AMADBDataSet.ToolsTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsOrderTB' table. You can move, or remove it, as needed.
        Me.ToolsOrderTBTableAdapter.FillTerbalik(Me.AMADBDataSet.ToolsOrderTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsOrderDetTB' table. You can move, or remove it, as needed.
        Me.ToolsOrderDetTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderDetTB)

    End Sub
    Private Sub ToolsOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ToolsOrderLoad()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim itung As Integer = 0
            If JumlahpesanTextBox.Text = "" Then
            Else
                For Each row As DataGridViewRow In DataGridView1.Rows
                    If row.Cells(0).Value = ToolsidComboBox.Text Then
                        itung += 1
                    End If
                Next
                If itung > 0 Then
                    MsgBox("Barang sudah di input!!", MsgBoxStyle.Information, "Informasi")
                Else
                    Dim maxstok As Integer = Convert.ToInt32(ToolsTBDataGridView.Rows(ToolsTBDataGridView.SelectedCells(0).RowIndex).Cells(6).Value)
                    Dim stok As Integer = Convert.ToInt32(ToolsTBDataGridView.Rows(ToolsTBDataGridView.SelectedCells(0).RowIndex).Cells(3).Value)
                    Dim order As Integer = Convert.ToInt32(JumlahpesanTextBox.Text)
                    Dim hasil As Integer = stok + order
                    If hasil > maxstok Then
                        Dim result As DialogResult = MessageBox.Show("Jumlah Order melebihi Stok Maksimal untuk Sparepart ini, Lanjutkan? ", "WARNING!!!", MessageBoxButtons.YesNo)
                        If result = DialogResult.No Then
                        ElseIf result = DialogResult.Yes Then
                            Dim row As String() = New String() {ToolsidComboBox.Text, NamaComboBox.Text, JumlahpesanTextBox.Text}
                            DataGridView1.Rows.Add(row)
                        End If
                    Else
                        Dim row As String() = New String() {ToolsidComboBox.Text, NamaComboBox.Text, JumlahpesanTextBox.Text}
                        DataGridView1.Rows.Add(row)
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Error!!", MsgBoxStyle.Critical, "ERROR!!")
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim dbtoolsorder As New AMADBDataSetTableAdapters.ToolsOrderTBTableAdapter
            Dim dbtoolsorderdet As New AMADBDataSetTableAdapters.ToolsOrderDetTBTableAdapter
            Dim dbtools As New AMADBDataSetTableAdapters.ToolsTBTableAdapter

            dbtoolsorder.InsertQuery(Date.Now, Date.Now, "ORDERING")
            Me.ToolsOrderTBTableAdapter.FillTerbalik(Me.AMADBDataSet.ToolsOrderTB)

            For Each row As DataGridViewRow In DataGridView1.Rows
                dbtoolsorderdet.InsertQuery(Convert.ToInt32(ToolsOrderTBDataGridView.Rows(0).Cells(0).Value), Login.namauser, row.Cells(0).Value, row.Cells(1).Value, Convert.ToInt32(row.Cells(2).Value), 0, 0, Date.Now, "ORDERING")
            Next
            Me.ToolsOrderDetTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderDetTB)

            DataGridView1.Rows.Clear()
            MsgBox("Berhasil ditambahkan", MsgBoxStyle.Information, "Berhasil!!")

            With xlWorkSheetToUpload
                iRowCnt1 = ToolsOrderDetTBDataGridView.Rows.Count

                .Cells(1, 1).value = "Order Tools Maintenance"
                .Range("A1:D1").MergeCells = True
                .Range("A1:D1").Font.Bold = True
                .Range("A1:D1").Font.Size = 16
                .Range("A1:D1").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A1:A3").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A1:A1").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .Range("A2:A3").HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

                .Cells(2, 1).value = "Tanggal : " & Date.Now.ToString("dd MMMM yyyy")
                .Range("A2:D2").MergeCells = True
                .Range("A2:D2").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(3, 1).value = "Penanggungjawab : " & Login.namauser
                .Range("A3:D3").MergeCells = True
                .Range("A3:D3").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(4, 1).value = "No."
                .Range("A4:A4").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(4, 2).value = "ID Tools"
                .Range("B4:B4").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(4, 3).value = "Nama Tools"
                .Range("C4:C4").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(4, 4).value = "Jumlah Pesan"
                .Range("D4:D4").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A4:D4").EntireColumn.AutoFit()

                For i As Integer = 0 To ToolsOrderDetTBDataGridView.Rows.Count - 1
                    .Cells(i + iRowCnt + 1, 1).value = i + 1
                    .Cells(i + iRowCnt + 1, 2).value = ToolsOrderDetTBDataGridView.Rows(i).Cells(1).Value
                    .Cells(i + iRowCnt + 1, 3).value = ToolsOrderDetTBDataGridView.Rows(i).Cells(2).Value
                    .Cells(i + iRowCnt + 1, 4).value = ToolsOrderDetTBDataGridView.Rows(i).Cells(3).Value
                Next
                .Range("A" & iRowCnt + 1 & ":" & "D" & iRowCnt + iRowCnt1 + 1).EntireColumn.AutoFit()
                .Range("A5", "A" & iRowCnt + iRowCnt1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("B5", "B" & iRowCnt + iRowCnt1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("C5", "C" & iRowCnt + iRowCnt1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("D5", "D" & iRowCnt + iRowCnt1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A5", "D" & iRowCnt + iRowCnt1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A5", "D" & iRowCnt + iRowCnt1).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                .Range("A5", "A" & iRowCnt + iRowCnt1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                xlAppToUpload.Visible = True
                xlAppToUpload = Nothing : xlWorkSheetToUpload = Nothing
            End With
            Me.Hide()
            MenuUtama.Enabled = True
            ToolsOrderList.ToolsOrderTBTableAdapter.Fill(ToolsOrderList.AMADBDataSet.ToolsOrderTB)
            ToolsOrderListDetail.ToolsOrderDetTBTableAdapter.Fill(ToolsOrderListDetail.AMADBDataSet.ToolsOrderDetTB)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub JumlahpesanTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles JumlahpesanTextBox.KeyPress
        Try
            If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then e.Handled = True
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Hide()
        MenuUtama.Enabled = True
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        DataGridView1.Rows.Clear()
    End Sub

    Private Sub ToolsOrder_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Enabled = True
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.ColumnIndex = 3 Then
            DataGridView1.Rows.RemoveAt(e.RowIndex)
        End If
    End Sub
End Class