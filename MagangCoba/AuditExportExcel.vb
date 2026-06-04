Option Explicit On

Imports System.Threading
Imports System.Data.SqlClient    ' FOR SQL CONNECTION AND COMMAND.
Imports Excel = Microsoft.Office.Interop.Excel      ' EXCEL APPLICATION.

Public Class AuditExportExcel
    Dim iRowCnt As Integer = 11
    Dim iRowCnt1 As Integer = 0
    Dim jumlahjudge As Integer = 0
    Dim bulan As String = ""
    Dim countng As Integer = 0
    Dim asd As Integer = 0
    Dim tampil As Boolean = False
    Dim finding As New List(Of String)
    Dim countermes As New List(Of String)
    Public xlAppToUpload As New Excel.Application
    Public xlAppToUpload1 = Nothing
    Public xlWorkSheetToUpload As Excel.Worksheet = Nothing

    Public Sub AuditExportExcelLoad()
        Me.UserTBTableAdapter.Fill(Me.AMADBDataSet.UserTB)
        Me.SeksiTBTableAdapter.Fill(Me.AMADBDataSet.SeksiTB)
        Me.JudgementTBTableAdapter.Fill(Me.AMADBDataSet.JudgementTB)
        Me.AuditDetTBTableAdapter.Fill(Me.AMADBDataSet.AuditDetTB)
        Me.AuditTBTableAdapter.FillAuditBulan(Me.AMADBDataSet.AuditTB, DateTimePicker1.Value.ToString("MMMM yyyy"), Login.hak_seksi)
        EnableDoubleBuffered(AuditTBDataGridView)
    End Sub

    Private Sub AuditExportExcel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AuditExportExcelLoad()
    End Sub

    Public Sub printexcel()
        'xlAppToUpload = Nothing : xlWorkSheetToUpload = Nothing
        Me.Enabled = False
        MenuUtama.Enabled = False
        wait.Show(Me)
        jumlahjudge = JudgementTBDataGridView.Rows.Count

        Dim namafile As String = "Data Audit Kelayakan " & Login.hak_seksi & " " & DateTimePicker1.Value.ToString("yyyy") & ".xlsx"
        Dim simpan As String = "C:\Users\NATAN\Documents\"
        Dim SavePath As String = System.IO.Path.Combine(simpan, namafile)

        If System.IO.File.Exists(SavePath) Then
            xlAppToUpload1 = xlAppToUpload.Workbooks.Open("C:\Users\NATAN\Documents\Data Audit Kelayakan " & Login.hak_seksi & " " & DateTimePicker1.Value.ToString("yyyy") & ".xlsx", [ReadOnly]:=False)
        Else
            xlAppToUpload.Workbooks.Add.SaveAs(Filename:=namafile)
            xlAppToUpload1 = xlAppToUpload.Workbooks.Open("C:\Users\NATAN\Documents\Data Audit Kelayakan " & Login.hak_seksi & " " & DateTimePicker1.Value.ToString("yyyy") & ".xlsx", [ReadOnly]:=False)
        End If

        xlWorkSheetToUpload = xlAppToUpload.Sheets.Add()
        xlWorkSheetToUpload.Name = bulan


        Try
            With xlWorkSheetToUpload
                'Inisialisasi jumlah isi tabel
                iRowCnt1 = AuditTBDataGridView.Rows.Count

                'SHOW AN HEADER.
                .Cells(2, 1).value = "CHECKSHEET AUDIT KELAYAKAN"
                .Cells(3, 1).value = "MATERIAL HANDLING & STORAGE STANDARD"
                .Range("A2:P2").MergeCells = True
                .Range("A3:P3").MergeCells = True
                .Range("A2:P3").Font.Name = "Calibri"
                .Range("A2:P3").Font.Bold = True
                .Range("A2:P3").Font.Size = 16
                .Range("A2:P3").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A2:P3").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .Range("A1:P4").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(5, 1).value = "SECTION"
                .Range("A5:C5").MergeCells = True
                .Range("A5:C5").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(5, 4).value = "DEPT"
                .Range("D5:G5").MergeCells = True
                .Range("D5:G5").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(5, 8).value = "PLANT"
                .Range("H5:M5").MergeCells = True
                .Range("H5:M5").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(5, 14).value = "AUDIT DATE"
                .Range("N5:P5").MergeCells = True
                .Range("N5:P5").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A5:P5").Font.Name = "Calibri"
                .Range("A5:P5").Font.Bold = True
                .Range("A5:P5").Font.Size = 11
                .Range("A5:P5").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A5:P5").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Cells(6, 1).value = Login.hak_seksi
                .Range("A6:C8").MergeCells = True
                .Range("A6:C8").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(6, 4).value = "P4C"
                .Range("D6:G8").MergeCells = True
                .Range("D6:G8").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(6, 8).value = "KARAWANG"
                .Range("H6:M8").MergeCells = True
                .Range("H6:M8").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(6, 14).value = bulan & " " & DateTimePicker1.Value.ToString("yyyy")
                .Range("N6:P8").MergeCells = True
                .Range("N6:P8").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A6:P8").Font.Name = "Calibri"
                .Range("A6:P8").Font.Bold = True
                .Range("A6:P8").Font.Size = 16
                .Range("A6:P8").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A6:P8").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Cells(9, 1).value = "INFORMASI"
                .Range("A9:D10").MergeCells = True
                .Range("A9:D10").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(9, 5).value = "Check Point"
                .Range("E9:M9").MergeCells = True
                .Range("E9:M9").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(10, 5).value = "GRADE B"
                .Cells(10, 5).Font.Color = Color.Green
                .Range("E10:G10").MergeCells = True
                .Range("E10:G10").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(10, 8).value = "GRADE A"
                .Cells(10, 8).Font.Color = Color.Red
                .Range("H10:M10").MergeCells = True
                .Range("H10:M10").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A9:M10").Font.Name = "Calibri"
                .Range("A9:M10").Font.Bold = True
                .Range("A9:M10").Font.Size = 11
                .Range("A9:M10").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A9:M10").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Cells(11, 1).value = "No."
                .Cells(11, 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A" & iRowCnt + 1 & ":" & "A" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(11, 2).value = "Nama Sarana Handling"
                .Cells(11, 2).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("B" & iRowCnt + 1 & ":" & "B" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(11, 3).value = "Type"
                .Cells(11, 3).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("C" & iRowCnt + 1 & ":" & "C" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(11, 4).value = "ID Material Handling"
                .Cells(11, 4).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("D" & iRowCnt + 1 & ":" & "D" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                'Tampil Kolom Sesuai Checkpoint
                Dim kolom As Integer = 5
                For i As Integer = 0 To JudgementTBDataGridView.Rows.Count - 1
                    Dim judgename As String = JudgementTBDataGridView.Rows(i).Cells(2).Value.ToString()
                    .Cells(11, kolom + i).value = judgename
                    .Cells(11, kolom + i).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                Next
                .Range("E" & iRowCnt + 1 & ":" & "E" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("F" & iRowCnt + 1 & ":" & "F" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("G" & iRowCnt + 1 & ":" & "G" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("H" & iRowCnt + 1 & ":" & "H" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("I" & iRowCnt + 1 & ":" & "I" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("J" & iRowCnt + 1 & ":" & "J" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("K" & iRowCnt + 1 & ":" & "K" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("L" & iRowCnt + 1 & ":" & "L" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("M" & iRowCnt + 1 & ":" & "M" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("N" & iRowCnt + 1 & ":" & "N" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A11:M11").Font.Name = "Calibri"
                .Range("A11:M11").Font.Size = 11
                .Range("M11:M11").WrapText = True
                .Range("A11:M11").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A11:M11").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Cells(9, 14).value = "JUDGEMENT"
                .Range("N9:N11").MergeCells = True
                .Range("N9:N11").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(9, 15).value = "NOTE"
                .Range("O9:P11").MergeCells = True
                .Range("O9:P11").BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("N9:P11").Font.Name = "Calibri"
                .Range("N9:P11").Font.Bold = True
                .Range("N9:P11").Font.Size = 11
                .Range("N9:P11").VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("N9:P11").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                'Border Tabel
                .Range("A" & iRowCnt + 1 & ":" & "P" & iRowCnt + iRowCnt1 + 1).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                Timer1.Enabled = True
                Try
                    Dim thread As Thread = New Thread(Sub(t)
                                                          'Isi kolom
                                                          For i As Integer = 0 To AuditTBDataGridView.Rows.Count - 1
                                                              countng = 0
                                                              .Cells(i + iRowCnt + 1, 1).value = i + 1
                                                              .Cells(i + iRowCnt + 1, 2).value = AuditTBDataGridView.Rows(i).Cells(2).Value
                                                              .Cells(i + iRowCnt + 1, 3).value = AuditTBDataGridView.Rows(i).Cells(3).Value
                                                              .Cells(i + iRowCnt + 1, 4).value = AuditTBDataGridView.Rows(i).Cells(4).Value
                                                              Me.AuditDetTBTableAdapter.FillAuditid(Me.AMADBDataSet.AuditDetTB, AuditTBDataGridView.Rows(i).Cells(0).Value)
                                                              For j As Integer = 0 To AuditDetTBDataGridView.Rows.Count - 1
                                                                  .Cells(i + iRowCnt + 1, j + 5).value = AuditDetTBDataGridView.Rows(j).Cells(5).Value
                                                                  If AuditDetTBDataGridView.Rows(j).Cells(5).Value = "NG" Then
                                                                      .Cells(i + iRowCnt + 1, j + 5).Font.Color = Color.Red
                                                                      countng += 1
                                                                  Else
                                                                      .Cells(i + iRowCnt + 1, j + 5).Font.Color = Color.Black
                                                                  End If
                                                                  .Cells(i + iRowCnt + 1, 15).value = .Cells(i + iRowCnt + 1, 15).value & AuditDetTBDataGridView.Rows(j).Cells(4).Value
                                                                  Try
                                                                      If Not finding.Contains(AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString) And AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString.Length > 0 Then
                                                                          finding.Add(AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString)
                                                                      Else
                                                                      End If
                                                                      If Not countermes.Contains(AuditDetTBDataGridView.Rows(j).Cells(6).Value.ToString) And AuditDetTBDataGridView.Rows(j).Cells(6).Value.ToString.Length > 0 Then
                                                                          countermes.Add(AuditDetTBDataGridView.Rows(j).Cells(6).Value.ToString)
                                                                      Else
                                                                      End If
                                                                  Catch ex As Exception
                                                                  End Try
                                                              Next
                                                              If countng > 0 Then
                                                                  .Cells(i + iRowCnt + 1, 14).value = "NG"
                                                                  .Cells(i + iRowCnt + 1, 14).Font.Color = Color.Red
                                                              ElseIf countng = 0 Then
                                                                  .Cells(i + iRowCnt + 1, 14).value = "OK"
                                                                  .Cells(i + iRowCnt + 1, 14).Font.Color = Color.Black
                                                              End If
                                                              asd += 1
                                                          Next
                                                      End Sub) With {
                                                                      .IsBackground = True}
                    thread.Start()
                Catch ex As Exception

                End Try
                .Range("B" & iRowCnt + 1 & ":" & "B" & iRowCnt + iRowCnt1 + 1).EntireColumn.AutoFit()
                .Range("A12", "A" & iRowCnt + iRowCnt1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("A12", "A" & iRowCnt + iRowCnt1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .Range("C12", "N" & iRowCnt + iRowCnt1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("C12", "N" & iRowCnt + iRowCnt1).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                .Range("A11", "N11").EntireRow.RowHeight = "44.25"
                .Range("A11", "A11").EntireColumn.ColumnWidth = "4"
                .Range("D11", "D11").EntireColumn.ColumnWidth = "23.29"
                .Range("E11", "E11").EntireColumn.ColumnWidth = "9.43"
                .Range("F11", "F11").EntireColumn.ColumnWidth = "11.57"
                .Range("N11", "N11").EntireColumn.ColumnWidth = "16.71"
                .Range("O11", "P11").EntireColumn.ColumnWidth = "13.86"
                .Range("B" & iRowCnt + 1 & ":" & "B" & iRowCnt + iRowCnt1 + 1).EntireRow.RowHeight = "25"
                .Range("B" & iRowCnt + 1 & ":" & "B" & iRowCnt + iRowCnt1 + 1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("O" & iRowCnt + 1 & ":" & "P" & iRowCnt + iRowCnt1 + 1).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

                'AutoFilter
                .Range("A11: P11").AutoFilter(Field:=15)

                'Footer 1
                .Cells(iRowCnt + iRowCnt1 + 2, 7).value = "COUNTERMEASURE :"
                .Range("G" & iRowCnt + iRowCnt1 + 2 & ":" & "M" & iRowCnt + iRowCnt1 + 7).MergeCells = True
                .Range("G" & iRowCnt + iRowCnt1 + 2 & ":" & "M" & iRowCnt + iRowCnt1 + 7).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(iRowCnt + iRowCnt1 + 2, 14).value = "JUDGEMENT : " & Environment.NewLine & "OK   :   Sesuai Standar" & Environment.NewLine & "NG   :   Tidak Sesuai Standar"
                .Range("N" & iRowCnt + iRowCnt1 + 2 & ":" & "P" & iRowCnt + iRowCnt1 + 7).MergeCells = True
                .Range("N" & iRowCnt + iRowCnt1 + 2 & ":" & "P" & iRowCnt + iRowCnt1 + 7).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A" & iRowCnt + iRowCnt1 + 2 & ":" & "P" & iRowCnt + iRowCnt1 + 7).VerticalAlignment = Excel.XlVAlign.xlVAlignTop
                .Range("A" & iRowCnt + iRowCnt1 + 2 & ":" & "P" & iRowCnt + iRowCnt1 + 7).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

                'Footer 2
                .Cells(iRowCnt + iRowCnt1 + 8, 1).value = "RESULT"
                .Range("A" & iRowCnt + iRowCnt1 + 8 & ":" & "I" & iRowCnt + iRowCnt1 + 15).MergeCells = True
                .Range("A" & iRowCnt + iRowCnt1 + 8 & ":" & "I" & iRowCnt + iRowCnt1 + 15).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("A" & iRowCnt + iRowCnt1 + 8 & ":" & "I" & iRowCnt + iRowCnt1 + 15).VerticalAlignment = Excel.XlVAlign.xlVAlignTop
                .Range("A" & iRowCnt + iRowCnt1 + 8 & ":" & "I" & iRowCnt + iRowCnt1 + 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

                .Cells(iRowCnt + iRowCnt1 + 8, 10).value = "AUDITOR APPROVAL"
                .Range("J" & iRowCnt + iRowCnt1 + 8 & ":" & "P" & iRowCnt + iRowCnt1 + 8).MergeCells = True
                .Range("J" & iRowCnt + iRowCnt1 + 8 & ":" & "P" & iRowCnt + iRowCnt1 + 8).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Range("J" & iRowCnt + iRowCnt1 + 8 & ":" & "P" & iRowCnt + iRowCnt1 + 8).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("J" & iRowCnt + iRowCnt1 + 8 & ":" & "P" & iRowCnt + iRowCnt1 + 8).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Range("J" & iRowCnt + iRowCnt1 + 9 & ":" & "L" & iRowCnt + iRowCnt1 + 13).MergeCells = True
                .Range("J" & iRowCnt + iRowCnt1 + 9 & ":" & "L" & iRowCnt + iRowCnt1 + 13).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Range("M" & iRowCnt + iRowCnt1 + 9 & ":" & "N" & iRowCnt + iRowCnt1 + 13).MergeCells = True
                .Range("M" & iRowCnt + iRowCnt1 + 9 & ":" & "N" & iRowCnt + iRowCnt1 + 13).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Range("O" & iRowCnt + iRowCnt1 + 9 & ":" & "P" & iRowCnt + iRowCnt1 + 13).MergeCells = True
                .Range("O" & iRowCnt + iRowCnt1 + 9 & ":" & "P" & iRowCnt + iRowCnt1 + 13).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(iRowCnt + iRowCnt1 + 14, 10).value = "PIC MH"
                .Range("J" & iRowCnt + iRowCnt1 + 14 & ":" & "L" & iRowCnt + iRowCnt1 + 14).MergeCells = True
                .Range("J" & iRowCnt + iRowCnt1 + 14 & ":" & "L" & iRowCnt + iRowCnt1 + 14).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(iRowCnt + iRowCnt1 + 15, 10).value = UserTBDataGridView.Rows(2).Cells(2).Value
                .Range("J" & iRowCnt + iRowCnt1 + 15 & ":" & "L" & iRowCnt + iRowCnt1 + 15).MergeCells = True
                .Range("J" & iRowCnt + iRowCnt1 + 15 & ":" & "L" & iRowCnt + iRowCnt1 + 15).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(iRowCnt + iRowCnt1 + 14, 13).value = "FOREMAN"
                .Range("M" & iRowCnt + iRowCnt1 + 14 & ":" & "N" & iRowCnt + iRowCnt1 + 14).MergeCells = True
                .Range("M" & iRowCnt + iRowCnt1 + 14 & ":" & "N" & iRowCnt + iRowCnt1 + 14).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(iRowCnt + iRowCnt1 + 15, 13).value = UserTBDataGridView.Rows(1).Cells(2).Value
                .Range("M" & iRowCnt + iRowCnt1 + 15 & ":" & "N" & iRowCnt + iRowCnt1 + 15).MergeCells = True
                .Range("M" & iRowCnt + iRowCnt1 + 15 & ":" & "N" & iRowCnt + iRowCnt1 + 15).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Cells(iRowCnt + iRowCnt1 + 14, 15).value = "SECTION HEAD"
                .Range("O" & iRowCnt + iRowCnt1 + 14 & ":" & "P" & iRowCnt + iRowCnt1 + 14).MergeCells = True
                .Range("O" & iRowCnt + iRowCnt1 + 14 & ":" & "P" & iRowCnt + iRowCnt1 + 14).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(iRowCnt + iRowCnt1 + 15, 15).value = UserTBDataGridView.Rows(0).Cells(2).Value
                .Range("O" & iRowCnt + iRowCnt1 + 15 & ":" & "P" & iRowCnt + iRowCnt1 + 15).MergeCells = True
                .Range("O" & iRowCnt + iRowCnt1 + 15 & ":" & "P" & iRowCnt + iRowCnt1 + 15).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)

                .Range("J" & iRowCnt + iRowCnt1 + 14 & ":" & "P" & iRowCnt + iRowCnt1 + 15).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                .Range("J" & iRowCnt + iRowCnt1 + 14 & ":" & "P" & iRowCnt + iRowCnt1 + 15).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

                .Range("A" & iRowCnt + iRowCnt1 + 16 & ":" & "P" & iRowCnt + iRowCnt1 + 16).MergeCells = True
                .Range("A" & iRowCnt + iRowCnt1 + 16 & ":" & "P" & iRowCnt + iRowCnt1 + 16).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            'xlAppToUpload = Nothing : xlWorkSheetToUpload = Nothing
        End Try
    End Sub

    Private Sub PrintButton_Click(sender As Object, e As EventArgs) Handles PrintButton.Click
        If AuditTBDataGridView.Rows.Count < 1 Then
            MsgBox("Data tidak ditemukan!!", MsgBoxStyle.Critical, "ERROR!!")
        Else
            printexcel()
        End If
    End Sub

    Private Sub FilterButton_Click(sender As Object, e As EventArgs) Handles FilterButton.Click
        Try
            Me.AuditTBTableAdapter.FillAuditBulan(Me.AMADBDataSet.AuditTB, DateTimePicker1.Value.ToString("MMMM yyyy"), Login.hak_seksi)
            Me.AuditDetTBTableAdapter.FillAuditid(Me.AMADBDataSet.AuditDetTB, AuditTBDataGridView.Rows(0).Cells(0).Value)
            Me.UserTBTableAdapter.FillSeksi(Me.AMADBDataSet.UserTB, Login.hak_seksi)
            Label2.Text = "Jumlah Data: " & AuditTBDataGridView.Rows.Count
        Catch ex As Exception
        End Try
        If AuditTBDataGridView.Rows.Count < 1 Then
            MsgBox("Data tidak ditemukan!!", MsgBoxStyle.Critical, "Informasi")
        ElseIf AuditTBDataGridView.Rows.Count > 1000 Then
            MsgBox("Lebih dari 1000 data ditemukan, Kemungkinan akan menghambat performa komputer!!", MsgBoxStyle.Information, "Informasi")
            EnableDoubleBuffered(AuditTBDataGridView)
        Else
            MsgBox("Data ditemukan!! Jumlah data: " & AuditTBDataGridView.Rows.Count, MsgBoxStyle.Information, "Informasi")
        End If
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        If DateTimePicker1.Value.ToString("MM") = "01" Then
            bulan = "JANUARI"
        ElseIf DateTimePicker1.Value.ToString("MM") = "02" Then
            bulan = "FEBRUARI"
        ElseIf DateTimePicker1.Value.ToString("MM") = "03" Then
            bulan = "MARET"
        ElseIf DateTimePicker1.Value.ToString("MM") = "04" Then
            bulan = "APRIL"
        ElseIf DateTimePicker1.Value.ToString("MM") = "05" Then
            bulan = "MEI"
        ElseIf DateTimePicker1.Value.ToString("MM") = "06" Then
            bulan = "JUNI"
        ElseIf DateTimePicker1.Value.ToString("MM") = "07" Then
            bulan = "JULI"
        ElseIf DateTimePicker1.Value.ToString("MM") = "08" Then
            bulan = "AGUSTUS"
        ElseIf DateTimePicker1.Value.ToString("MM") = "09" Then
            bulan = "SEPTEMBER"
        ElseIf DateTimePicker1.Value.ToString("MM") = "10" Then
            bulan = "OKTOBER"
        ElseIf DateTimePicker1.Value.ToString("MM") = "11" Then
            bulan = "NOVEMBER"
        ElseIf DateTimePicker1.Value.ToString("MM") = "12" Then
            bulan = "DESEMBER"
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If asd = AuditTBDataGridView.Rows.Count - 1 Then
            With xlWorkSheetToUpload
                .Cells(iRowCnt + iRowCnt1 + 2, 1).value = "FINDINGS : " & Environment.NewLine & String.Join(", ", finding.ToArray())
                .Range("A" & iRowCnt + iRowCnt1 + 2 & ":" & "F" & iRowCnt + iRowCnt1 + 7).MergeCells = True
                .Range("A" & iRowCnt + iRowCnt1 + 2 & ":" & "F" & iRowCnt + iRowCnt1 + 7).WrapText = True
                .Range("A" & iRowCnt + iRowCnt1 + 2 & ":" & "F" & iRowCnt + iRowCnt1 + 7).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                .Cells(iRowCnt + iRowCnt1 + 2, 7).value = "COUNTERMEASURE : " & Environment.NewLine & String.Join(", ", countermes.ToArray())
                .Range("G" & iRowCnt + iRowCnt1 + 2 & ":" & "M" & iRowCnt + iRowCnt1 + 7).MergeCells = True
                .Range("G" & iRowCnt + iRowCnt1 + 2 & ":" & "M" & iRowCnt + iRowCnt1 + 7).WrapText = True
                .Range("G" & iRowCnt + iRowCnt1 + 2 & ":" & "M" & iRowCnt + iRowCnt1 + 7).BorderAround(Excel.XlLineStyle.xlContinuous, Excel.XlBorderWeight.xlThin)
                xlAppToUpload.Visible = True
                wait.Hide()
                Me.Enabled = True
                MenuUtama.Enabled = True
                xlAppToUpload = Nothing : xlWorkSheetToUpload = Nothing
            End With
            Timer1.Enabled = False
        End If
    End Sub
End Class