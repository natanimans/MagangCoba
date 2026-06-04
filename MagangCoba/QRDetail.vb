Imports System.ComponentModel

Public Class QRDetail
    Private Sub QRDetail_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Kereta.Enabled = True
        daftaraudit.Enabled = True
        daftaraudit.Focus()
        Kereta.Focus()
    End Sub
End Class