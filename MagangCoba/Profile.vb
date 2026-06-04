Imports System.ComponentModel

Public Class Profile
    Private Sub Profile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.UserTB' table. You can move, or remove it, as needed.
        UserTBRefresh()

    End Sub

    Private Sub Profile_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Show()
        MenuUtama.Enabled = True
        MenuUtama.Focus()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles UbahButton.Click
        Dim ubah As New AMADBDataSetTableAdapters.UserTBTableAdapter
        ubah.UbahUserQuery(NamapanggilTextBox.Text, NamalengkapTextBox.Text, PosisiTextBox.Text, "", True, UseridTextBox.Text)
        UserTBRefresh()
        MenuUtama.NamaUserToolStripMenuItem.Text = NamapanggilTextBox.Text
        MsgBox("Data berhasi disimpan!!", MsgBoxStyle.Information, "Berhasil!!")
    End Sub

    Private Sub KeluarButton_Click(sender As Object, e As EventArgs) Handles KeluarButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        MenuUtama.Focus()
    End Sub
End Class