Public Class User
    Private Sub User_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.UserTB' table. You can move, or remove it, as needed.
        Me.UserTBTableAdapter.Fill(Me.AMADBDataSet.UserTB)

    End Sub

    Private Sub UserTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles UserTBDataGridView.CellContentClick
        If e.ColumnIndex = 6 Then

        End If
    End Sub
End Class