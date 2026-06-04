Public Class Form1
    Dim db As New AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
    Dim isi As String = ""
    Dim asd As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceDetTB' table. You can move, or remove it, as needed.
        MaintenanceDetTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.AuditDetTB' table. You can move, or remove it, as needed.
        Me.AuditDetTBTableAdapter.Fill(Me.AMADBDataSet.AuditDetTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.JudgementTB' table. You can move, or remove it, as needed.
        JudgementTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.dummy' table. You can move, or remove it, as needed.
        Me.DummyTableAdapter.Fill(Me.AMADBDataSet.dummy)



    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i As Integer = 0 To DummyDataGridView.Rows.Count - 1
            For j As Integer = 0 To JudgementTBDataGridView.Rows.Count - 1
                If IsDBNull(DummyDataGridView.Rows(i).Cells(11).Value) Then
                    isi = ""
                ElseIf Not IsDBNull(DummyDataGridView.Rows(i).Cells(11).Value) Then
                    isi = DummyDataGridView.Rows(i).Cells(11).Value
                End If
                'db.InsertMainAuditQuery(DummyDataGridView.Rows(i).Cells(0).Value, JudgementTBDataGridView.Rows(j).Cells(0).Value, JudgementTBDataGridView.Rows(j).Cells(1).Value, JudgementTBDataGridView.Rows(j).Cells(2).Value, isi, DummyDataGridView.Rows(i).Cells(j + 1).Value)
                asd += 1
                Label1.Text = asd
            Next
        Next
        MaintenanceDetTBRefresh()
    End Sub
End Class