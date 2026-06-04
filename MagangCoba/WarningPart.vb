Imports System.ComponentModel

Public Class WarningPart
    Public Sub cekstok()
        Try
            Dim row As New DataGridViewRow()

            For i As Integer = 0 To ToolsTBDataGridView.Rows.Count - 1
                row = DirectCast(ToolsTBDataGridView.Rows(i).Clone(), DataGridViewRow)
                Dim intColIndex As Integer = 0
                For Each cell As DataGridViewCell In ToolsTBDataGridView.Rows(i).Cells
                    row.Cells(intColIndex).Value = cell.Value
                    intColIndex += 1
                Next
                If ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(6).Value Or ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    DataGridView1.Rows.Add(row)
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub
    Private Sub WarningTools_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        ToolsTBRefresh()
        cekstok()
        EnableDoubleBuffered(ToolsTBDataGridView)
    End Sub

    Private Sub WarningTools_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Show()
        MenuUtama.Enabled = True
        MenuUtama.Focus()
    End Sub

    Private Sub ToolsTBDataGridView_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles ToolsTBDataGridView.CellEnter

    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        Try
            For i As Integer = 0 To DataGridView1.Rows.Count - 1
                If DataGridView1.Rows(i).Cells(3).Value < DataGridView1.Rows(i).Cells(6).Value And DataGridView1.Rows(i).Cells(3).Value > DataGridView1.Rows(i).Cells(5).Value Then
                    DataGridView1.Rows(i).DefaultCellStyle.BackColor = Color.White
                ElseIf DataGridView1.Rows(i).Cells(3).Value >= DataGridView1.Rows(i).Cells(6).Value Then
                    DataGridView1.Rows(i).Cells(3).Style.BackColor = Color.Yellow
                ElseIf DataGridView1.Rows(i).Cells(3).Value <= DataGridView1.Rows(i).Cells(5).Value Then
                    DataGridView1.Rows(i).Cells(3).Style.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
End Class