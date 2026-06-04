Imports System.ComponentModel

Public Class ToolsDetail
    Private Sub ToolsDetail_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        MenuUtama.Show()
        MenuUtama.Enabled = True
        Part.Enabled = True
    End Sub
End Class