Public Class MaintenanceHarian
    Private Sub MaintenanceHarian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.KeretaTB' table. You can move, or remove it, as needed.
        KeretaTBRefresh(Login.hak_seksi)
        'TODO: This line of code loads data into the 'AMADBDataSet.JudgementTB' table. You can move, or remove it, as needed.
        JudgementTBRefresh()
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceTB' table. You can move, or remove it, as needed.
        MaintenanceTBRefresh(Login.hak_seksi)
        'TODO: This line of code loads data into the 'AMADBDataSet.MaintenanceDetTB' table. You can move, or remove it, as needed.
        MaintenanceDetTBRefresh()

    End Sub
End Class