Imports System.ComponentModel
Imports System.Linq

Public Class MenuUtama
    Dim warning As Boolean = False
    Private Sub MenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AMADBDataSet.ToolsTB' table. You can move, or remove it, as needed.
        ToolsTBRefresh()
        Try
            For i As Integer = 0 To ToolsTBDataGridView.Rows.Count - 1
                If ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(6).Value And ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.White
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(6).Value Then
                    ToolsTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Yellow
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    ToolsTBDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Red
                End If
            Next
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
        Try
            For i As Integer = 0 To ToolsTBDataGridView.Rows.Count - 1
                If ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(6).Value And ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    warning = False
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value >= ToolsTBDataGridView.Rows(i).Cells(6).Value Then
                    warning = True
                ElseIf ToolsTBDataGridView.Rows(i).Cells(3).Value <= ToolsTBDataGridView.Rows(i).Cells(5).Value Then
                    warning = True
                Else
                    warning = False
                End If
            Next
            If warning = True Then
                WarningButton.BackgroundImage = My.Resources.Seru___Check_01
                WarningButton.Enabled = True
            ElseIf warning = False Then
                WarningButton.BackgroundImage = My.Resources.Seru___Check_02
                WarningButton.Enabled = False
                End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub WarningButton_Click(sender As Object, e As EventArgs) Handles WarningButton.Click
        WarningPart.Show(Me)
        Me.Enabled = False
    End Sub

    Private Sub DaftarSparepartMHStripMenuItem_Click(sender As Object, e As EventArgs) Handles DaftarSparepartMHStripMenuItem.Click
        Try
            If Part.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Part.Show()
                Part.partload()
                Part.MdiParent = Me
                Part.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub DaftarMaintenenceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DaftarMaintenanceToolStripMenuItem.Click
        Try
            If Maintenance.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Maintenance.Show()
                Maintenance.MdiParent = Me
                Maintenance.WindowState = FormWindowState.Maximized
            End If

        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Try
            For Each ChildForm As Form In Me.MdiChildren
                ChildForm.Hide()
            Next
            PictureBox1.Show()
            WarningButton.Visible = False
            Me.Hide()
            Login.Show()
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub MenuUtama_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Try
            For Each ChildForm As Form In Me.MdiChildren
                ChildForm.Hide()
            Next
            PictureBox1.Show()
            WarningButton.Visible = False
            Me.Hide()
            Login.Show()
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub KatalogMaterialHandlingListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KatalogMaterialHandlingListToolStripMenuItem.Click
        Try
            If KatKereta.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                KatKereta.Show()
                KatKereta.KatKeretaLoad()
                KatKereta.MdiParent = Me
                KatKereta.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub InputKatalogToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputKatalogToolStripMenuItem.Click
        InputKatKereta.Show(Me)
    End Sub

    Private Sub DaftarMaterialHandlingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DaftarMaterialHandlingToolStripMenuItem.Click
        Try
            If Kereta.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Kereta.Show()
                Kereta.MdiParent = Me
                Kereta.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HistoryAuditToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HistoryAuditToolStripMenuItem.Click
        Try
            If Audit.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Audit.Show()
                Audit.AuditLoad()
                Audit.MdiParent = Me
                Audit.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub TambahUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PengaturanUserToolStripMenuItem.Click
        Try
            If User.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                User.Show()
                User.MdiParent = Me
                User.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub InputMaterialHandlingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputMaterialHandlingToolStripMenuItem.Click
        InputKereta.Show(Me)
        Me.Enabled = False
    End Sub

    Private Sub ProfileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProfileToolStripMenuItem.Click
        Profile.UserTBBindingSource.Filter = "userid = '" & Login.iduser & "'"
        Profile.Show(Me)
        Me.Enabled = False
    End Sub

    Private Sub AuditBaruToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AuditBaruToolStripMenuItem.Click
        Try
            If Audit.Visible = True Then
                InputAudit.Show(Audit)
                InputAudit.Focus()
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Audit.Show()
                Audit.AuditLoad()
                Audit.MdiParent = Me
                Audit.WindowState = FormWindowState.Maximized
                InputAudit.Show(Audit)
                InputAudit.Focus()
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub OrderSparepartMHToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListOrderSparepartMHToolStripMenuItem.Click
        Try
            If daftaraudit.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                ToolsOrderList.Show()
                ToolsOrderList.toolsorderlistload()
                ToolsOrderList.MdiParent = Me
                ToolsOrderList.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ListMHToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListMHToolStripMenuItem.Click
        Try
            If daftaraudit.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                daftaraudit.Show()
                daftaraudit.MdiParent = Me
                daftaraudit.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ListMHToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ListMHToolStripMenuItem1.Click
        Try
            If daftarmaintenance.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                daftarmaintenance.Show()
                daftarmaintenance.daftarmaintenanceload()
                daftarmaintenance.MdiParent = Me
                daftarmaintenance.WindowState = FormWindowState.Maximized
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub MaintenanceBaruToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MaintenanceBaruToolStripMenuItem.Click
        Try
            If Maintenance.Visible = True Then
                InputMaintenance.Show(Maintenance)
                InputMaintenance.Focus()
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                Maintenance.Show()
                Maintenance.MdiParent = Me
                Maintenance.WindowState = FormWindowState.Maximized
                InputMaintenance.Show(Maintenance)
                InputMaintenance.Focus()
            End If

        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub GantiPasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GantiPasswordToolStripMenuItem.Click
        GantiPassword.UserTBBindingSource.Filter = "userid = '" & Login.iduser & "'"
        GantiPassword.Show(Me)
        Me.Enabled = False
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Try
            If AuditExportExcel.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                AuditExportExcel.Show()
                AuditExportExcel.AuditExportExcelLoad()
                AuditExportExcel.MdiParent = Me
                AuditExportExcel.WindowState = FormWindowState.Maximized
            End If

        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ExportToExcelToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem1.Click
        Try
            If MaintenanceExportExcel.Visible = True Then
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                MaintenanceExportExcel.Show()
                MaintenanceExportExcel.MaintenanceExportExcelLoad()
                MaintenanceExportExcel.MdiParent = Me
                MaintenanceExportExcel.WindowState = FormWindowState.Maximized
            End If

        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub OrderSparepartMHToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles OrderSparepartMHToolStripMenuItem.Click
        Try
            If ToolsOrderList.Visible = True Then
                ToolsOrder.Show(ToolsOrderList)
                ToolsOrder.Focus()
                ToolsOrder.ToolsOrderLoad()
                Me.Enabled = False
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                ToolsOrderList.Show()
                ToolsOrderList.MdiParent = Me
                ToolsOrderList.WindowState = FormWindowState.Maximized
                ToolsOrder.Show(ToolsOrderList)
                ToolsOrder.Focus()
                ToolsOrder.ToolsOrderLoad()
                Me.Enabled = False
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub SparepartMasukToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SparepartMasukToolStripMenuItem.Click
        Try
            If ToolsOrderList.Visible = True Then
                ToolsMasuk.Show(ToolsOrderList)
                ToolsMasuk.Focus()
                ToolsMasuk.toolsmasukload()
                Me.Enabled = False
            Else
                For Each ChildForm As Form In Me.MdiChildren
                    ChildForm.Hide()
                Next
                PictureBox1.Hide()
                WarningButton.Visible = False
                ToolsOrderList.Show()
                ToolsOrderList.MdiParent = Me
                ToolsOrderList.WindowState = FormWindowState.Maximized
                ToolsMasuk.Show(ToolsOrderList)
                ToolsMasuk.Focus()
                ToolsMasuk.toolsmasukload()
                Me.Enabled = False
            End If
        Catch ex As Exception
            MsgBox("Error", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
End Class