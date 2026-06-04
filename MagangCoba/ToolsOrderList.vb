Public Class ToolsOrderList
    Public Sub toolsorderlistload()
        Me.ToolsOrderTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderTB)
        ToolsOrderListDetail.ToolsOrderDetTBTableAdapter.Fill(ToolsOrderListDetail.AMADBDataSet.ToolsOrderDetTB)
    End Sub
    Private Sub ToolsOrderList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        toolsorderlistload()
    End Sub

    Private Sub ToolsOrderTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles ToolsOrderTBDataGridView.CellContentClick
        If e.ColumnIndex = 4 Then
            ToolsOrderListDetail.ToolsOrderDetTBTableAdapter.Filltanggal(ToolsOrderListDetail.AMADBDataSet.ToolsOrderDetTB, ToolsOrderTBDataGridView.Rows(e.RowIndex).Cells(0).Value)
            ToolsOrderListDetail.Show()
        ElseIf e.ColumnIndex = 5 Then
            ToolsOrderListDetail.ToolsOrderDetTBTableAdapter.Fill(ToolsOrderListDetail.AMADBDataSet.ToolsOrderDetTB)
            ToolsOrderListDetail.ToolsOrderDetTBBindingSource.Filter = "noorder = '" & ToolsOrderTBDataGridView.Rows(e.RowIndex).Cells(0).Value & "'"
            ToolsOrderListDetail.Show()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ToolsOrder.Show(Me)
        ToolsOrder.ToolsOrderLoad()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ToolsMasuk.Show(Me)
        ToolsMasuk.toolsmasukload()
    End Sub
End Class