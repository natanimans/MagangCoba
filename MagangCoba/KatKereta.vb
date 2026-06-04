Imports System.ComponentModel

Public Class KatKereta
    Public Sub KatKeretaLoad()
        Me.Controls.Clear()
        Me.InitializeComponent()
        If Login.hak_seksi = "P4C" Then
            Me.KatKeretaTBTableAdapter.Fill(AMADBDataSet.KatKeretaTB)
        Else
            Me.KatKeretaTBTableAdapter.FillSeksi(AMADBDataSet.KatKeretaTB, Login.hak_seksi)
        End If
        EnableDoubleBuffered(KatKeretaTBDataGridView)
    End Sub
    Private Sub KatKereta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Controls.Clear()
        Me.InitializeComponent()
    End Sub

    Private Sub KatKeretaTBDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KatKeretaTBDataGridView.CellContentClick
        If e.ColumnIndex = 5 Then
            KatKeretaTBBindingSource1.Filter = "katkeretaid = '" & KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            TampilFoto.Close()
            TampilFoto.PictureBox1.ImageLocation = KatKeretaTBDataGridView1.Rows(0).Cells(3).Value.ToString()
            TampilFoto.Show(Me)
            Me.Enabled = False
        ElseIf e.ColumnIndex = 6 Then
            KatKeretaTBBindingSource1.Filter = "katkeretaid = '" & KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            TampilFoto.Close()
            TampilFoto.PictureBox1.ImageLocation = KatKeretaTBDataGridView1.Rows(0).Cells(4).Value.ToString()
            TampilFoto.Show(Me)
            Me.Enabled = False
        ElseIf e.ColumnIndex = 7 Then
            KatKeretaTBBindingSource1.Filter = "katkeretaid = '" & KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            TampilFoto.Close()
            TampilFoto.PictureBox1.ImageLocation = KatKeretaTBDataGridView1.Rows(0).Cells(5).Value.ToString()
            TampilFoto.Show(Me)
            Me.Enabled = False
        ElseIf e.ColumnIndex = 22 Then
            UpdateKatKereta.KatKeretaTBBindingSource.Filter = "katkeretaid = '" & KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString & "'"
            UpdateKatKereta.Show(Me)
            Me.Enabled = False
            MenuUtama.Enabled = False
        ElseIf e.ColumnIndex = 23 Then
            Dim result As DialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus kategori " & KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(1).Value.ToString & " ?", "WARNING!!!", MessageBoxButtons.YesNo)
            If result = DialogResult.No Then
            ElseIf result = DialogResult.Yes Then
                Dim db As New AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
                db.DeleteKatKeretaQuery(KatKeretaTBDataGridView.Rows(e.RowIndex).Cells(0).Value.ToString)
                KatKeretaTBRefresh(Login.hak_seksi)
                MsgBox("Data Berhasil Dihapus!", MsgBoxStyle.Information, "Sukses!")
            End If
        End If
    End Sub

    Private Sub KatKereta_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Me.Controls.Clear()
        Me.InitializeComponent()
        MenuUtama.PictureBox1.Visible = True
        MenuUtama.WarningButton.Visible = True
    End Sub

    Private Sub TambahButton_Click(sender As Object, e As EventArgs) Handles TambahButton.Click
        InputKatKereta.Show(Me)
        InputKatKereta.InputKatKeretaLoad()
        Me.Enabled = False
        MenuUtama.Enabled = False
    End Sub

    Private Sub UbahButton_Click(sender As Object, e As EventArgs)
        UpdateKatKereta.Show(Me)
        Me.Enabled = False
        MenuUtama.Enabled = False
    End Sub
End Class