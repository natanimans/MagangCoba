Imports System.ComponentModel

Public Class Part
    Public Sub partload()
        ToolsTBRefresh()
        EnableDoubleBuffered(ToolsTBDataGridView)
        Try
            For i As Integer = 0 To ToolsTBDataGridView.Rows.Count - 1
                If ToolsTBDataGridView.Rows(i).Cells(3).Value < ToolsTBDataGridView.Rows(i).Cells(6).Value And ToolsTBDataGridView.Rows(i).Cells(3).Value > ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.White
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(6).Value Then
                    ToolsTBDataGridView.Rows(i).Cells(3).Style.BackColor = Color.Yellow
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).Cells(3).Style.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Part_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        partload()
    End Sub

    Private Sub Part_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.PictureBox1.Visible = True
        MenuUtama.WarningButton.Visible = True
    End Sub

    Private Sub InputBaruButton_Click(sender As Object, e As EventArgs) Handles InputBaruButton.Click
        InputPart.Show(Me)
        InputPart.TopLevel = True
        InputPart.TopMost = True
        Me.Enabled = False
        MenuUtama.Enabled = False
        InputPart.Focus()
    End Sub

    Private Sub ToolsTBDataGridView_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles ToolsTBDataGridView.CellFormatting
        Try
            For i As Integer = 0 To ToolsTBDataGridView.Rows.Count - 1
                If ToolsTBDataGridView.Rows(i).Cells(3).Value < ToolsTBDataGridView.Rows(i).Cells(6).Value And ToolsTBDataGridView.Rows(i).Cells(3).Value > ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.White
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(6).Value Then
                    ToolsTBDataGridView.Rows(i).Cells(3).Style.BackColor = Color.Yellow
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).Cells(3).Style.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ToolsTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ToolsTBDataGridView.CellContentClick
        If e.ColumnIndex = 2 Then
            ToolsTBBindingSource1.Filter = "toolsid = '" & ToolsTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            ToolsDetail.Close()
            ToolsDetail.PictureBox1.ImageLocation = ToolsTBDataGridView1.Rows(0).Cells(2).Value.ToString()
            ToolsDetail.Show(Me)
            Me.Enabled = False
        ElseIf e.ColumnIndex = 7 Then
            UpdatePart.ToolsTBBindingSource.Filter = "toolsid = '" & ToolsTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            UpdatePart.Show(Me)
            Me.Enabled = False
            MenuUtama.Enabled = False
        ElseIf e.ColumnIndex = 8 Then
            Dim result As DialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus Sparepart " & ToolsTBDataGridView.Rows(e.RowIndex).Cells(1).Value.ToString & " ?", "WARNING!!!", MessageBoxButtons.YesNo)
            If result = DialogResult.No Then

            ElseIf result = DialogResult.Yes Then
                Dim db As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
                db.DeleteToolsQuery(ToolsTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString)
                ToolsTBRefresh()
            End If
        End If
    End Sub

    Private Sub PesanButton_Click(sender As Object, e As EventArgs) Handles PesanButton.Click
        MenuUtama.Enabled = False
        ToolsOrder.Show(Me)
    End Sub
End Class