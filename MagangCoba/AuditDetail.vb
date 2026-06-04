Imports System.ComponentModel

Public Class AuditDetail
    Private Sub AuditDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.AuditDetTB' table. You can move, or remove it, as needed.
        Me.AuditDetTBTableAdapter.Fill(Me.AMADBDataSet.AuditDetTB)
        'TODO: This line of code loads data into the 'AMADBDataSet.AuditTB' table. You can move, or remove it, as needed.
        Me.AuditTBTableAdapter.Fill(Me.AMADBDataSet.AuditTB)

    End Sub

    Private Sub AuditDetail_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Audit.Enabled = True
        MenuUtama.Enabled = True
    End Sub
End Class