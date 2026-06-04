Imports System.ComponentModel

Public Class KatKeretaDetail
    Private Sub KatKeretaDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KatKeretaTBRefresh(Login.hak_seksi)
    End Sub

    Private Sub KatKeretaDetail_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        InputKereta.Enabled = True
        InputKereta.Focus()
    End Sub
End Class