Imports System.ComponentModel

Public Class InputUser
    Private Sub AddUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.UserTB' table. You can move, or remove it, as needed.
        UserTBRefresh()
        Dim id As Integer = Convert.ToInt32(UserTBDataGridView.Rows(UserTBDataGridView.RowCount - 1).Cells(0).Value.ToString) + 1
        UseridTextBox.Text = id
    End Sub

    Private Sub TambahButton_Click(sender As Object, e As EventArgs) Handles TambahButton.Click
        Dim tambah As New AMADBDataSetTableAdapters.UserTBTableAdapter
        tambah.TambahUserQuery(UseridTextBox.Text, NamapanggilTextBox.Text, NamalengkapTextBox.Text, "", "", EncryptText(PasswordTextBox.Text))
        UserTBRefresh()
    End Sub

    Private Sub BatalButton_Click(sender As Object, e As EventArgs) Handles BatalButton.Click
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        MenuUtama.Focus()
    End Sub

    Private Sub AddUser_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Me.Hide()
        MenuUtama.Show()
        MenuUtama.Enabled = True
        MenuUtama.Focus()
    End Sub
End Class