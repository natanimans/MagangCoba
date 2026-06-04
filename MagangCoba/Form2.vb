Public Class Form2
    Dim finding1 As New List(Of String)
    Dim finding2 As New List(Of String)
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)
        Me.AuditDetTBTableAdapter.Fill(Me.AMADBDataSet.AuditDetTB)

        Me.MaintenanceTBTableAdapter.Fill(Me.AMADBDataSet.MaintenanceTB)
        Me.MaintenanceDetTBTableAdapter.Fill(Me.AMADBDataSet.MaintenanceDetTB)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Me.AuditTBTableAdapter.FillSeksi(Me.AMADBDataSet.AuditTB, "P4PC2")
            Me.AuditDetTBTableAdapter.FillAuditid(Me.AMADBDataSet.AuditDetTB, AuditTBDataGridView.Rows(0).Cells(0).Value)
            For i As Integer = 0 To AuditTBDataGridView.Rows.Count - 1
                Me.AuditDetTBTableAdapter.FillAuditid(Me.AMADBDataSet.AuditDetTB, AuditTBDataGridView.Rows(i).Cells(0).Value)
                For j As Integer = 0 To AuditDetTBDataGridView.Rows.Count - 1
                    Try
                        If Not finding1.Contains(AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString) And AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString.Length > 0 Then
                            finding1.Add(AuditDetTBDataGridView.Rows(j).Cells(4).Value.ToString)
                        Else
                        End If
                    Catch ex As Exception
                    End Try
                Next
            Next


            Me.MaintenanceTBTableAdapter.FillSeksi(Me.AMADBDataSet.MaintenanceTB, "P4PC2")
            Me.MaintenanceDetTBTableAdapter.FillMaintenanceid(Me.AMADBDataSet.MaintenanceDetTB, MaintenanceTBDataGridView.Rows(0).Cells(0).Value)
            For i As Integer = 0 To MaintenanceTBDataGridView.Rows.Count - 1
                Me.MaintenanceDetTBTableAdapter.FillMaintenanceid(Me.AMADBDataSet.MaintenanceDetTB, MaintenanceTBDataGridView.Rows(i).Cells(0).Value)
                For j As Integer = 0 To MaintenanceDetTBDataGridView.Rows.Count - 1
                    Try
                        If Not finding2.Contains(MaintenanceDetTBDataGridView.Rows(j).Cells(5).Value.ToString) And MaintenanceDetTBDataGridView.Rows(j).Cells(5).Value.ToString.Length > 0 Then
                            finding2.Add(MaintenanceDetTBDataGridView.Rows(j).Cells(5).Value.ToString)
                        Else
                        End If
                    Catch ex As Exception
                    End Try
                Next
            Next
        Catch ex As Exception
        End Try
        TextBox1.Text = String.Join(", ", finding1.ToArray())
        TextBox2.Text = String.Join(", ", finding2.ToArray())
    End Sub
End Class