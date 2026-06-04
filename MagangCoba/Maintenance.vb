Imports System.ComponentModel

Public Class Maintenance
    Private Sub Maintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceTB' table. You can move, or remove it, as needed.
        MaintenanceTBRefresh(Login.hak_seksi)
        EnableDoubleBuffered(MaintenanceTBDataGridView)
    End Sub

    Private Sub Maintenance_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.PictureBox1.Visible = True
        MenuUtama.WarningButton.Visible = True
    End Sub

    Private Sub InputMaintenanceButton_Click(sender As Object, e As EventArgs) Handles InputMaintenanceButton.Click
        InputMaintenance.Show(Me)
        InputMaintenance.MaintenanceTBTableAdapter.FillInput(InputMaintenance.AMADBDataSet.MaintenanceTB, "Periodik")
        Me.Enabled = False
        MenuUtama.Enabled = False
        InputMaintenance.Focus()
    End Sub

    Private Sub MaintenanceTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles MaintenanceTBDataGridView.CellContentClick
        If e.ColumnIndex = 9 Then
            MaintenanceDetail.MaintenanceDetTBBindingSource.Filter = "maintenanceid = '" & MaintenanceTBDataGridView.Rows(e.RowIndex).Cells(0).Value & "'"
            MaintenanceDetail.MaintenanceTBBindingSource.Filter = "maintenanceid = '" & MaintenanceTBDataGridView.Rows(e.RowIndex).Cells(0).Value & "'"
            MaintenanceDetail.Show(Me)
            Me.Enabled = False
            MenuUtama.Enabled = False
        End If
    End Sub
End Class