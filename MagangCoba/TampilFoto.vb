Imports System.ComponentModel

Public Class TampilFoto
    Private Sub TampilFoto_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        KatKereta.Enabled = True
    End Sub
End Class