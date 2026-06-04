Public Class GraphForm
    Dim tgl As Date
    Dim jmlaudit
    Dim jmlkereta
    Dim jmlsisa
    Private Sub GraphForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Tampilkan Chart TOTAL Kereta yang udah teraudit vs belum
        tgl = periode()
        jmlaudit = KeretaTBTableAdapter.hitungaudit(tgl)
        jmlkereta = KeretaTBTableAdapter.hitungkereta("P4PC2")
        jmlsisa = jmlkereta - jmlaudit

        Chart1.Series("Series1").ChartType = DataVisualization.Charting.SeriesChartType.Pie

        Dim nama As String = jmlaudit / jmlkereta
        Dim nama1 As String = jmlsisa / jmlkereta

        Chart1.Series("Series1").Points.AddXY(nama, jmlaudit / jmlkereta)
        Chart1.Series("Series1").Points.AddXY(nama1, jmlsisa / jmlkereta)
        Chart1.Series("Series1").Points(0).AxisLabel = "BELUM teraudit"
        Chart1.Series("Series1").Points(1).AxisLabel = "SUDAH teraudit"


    End Sub
End Class