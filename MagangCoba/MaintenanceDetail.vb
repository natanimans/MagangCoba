Imports System.ComponentModel

Public Class MaintenanceDetail
    Private Sub MaintenanceDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceDetTB' table. You can move, or remove it, as needed.
        MaintenanceDetTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceDetTB' table. You can move, or remove it, as needed.
        MaintenanceDetTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceTB' table. You can move, or remove it, as needed.
        MaintenanceTBRefresh(Login.hak_seksi)

    End Sub

    Private Sub MaintenanceDetail_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Enabled = True
        Maintenance.Enabled = True
        Maintenance.Focus()
    End Sub
End Class