Public Class ToolsMasuk
    Dim noorderr As Integer = 0
    Dim statusorder As String = ""
    Public Sub toolsmasukload()
        Me.ToolsTBTableAdapter.Fill(Me.AMADBDataSet.ToolsTB)
        Me.ToolsOrderTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderTB)
        Me.ToolsOrderDetTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderDetTB)
    End Sub
    Public Sub isidatagrid(orderid As String)
        Try
            Me.ToolsOrderDetTBTableAdapter.Filltanggal(Me.AMADBDataSet.ToolsOrderDetTB, orderid)
            noorderr = Convert.ToInt32(orderid)
            DataGridView1.Rows.Clear()
            For Each row As DataGridViewRow In ToolsOrderDetTBDataGridView.Rows
                Dim row1 As String() = New String() {row.Cells(2).Value, row.Cells(3).Value, row.Cells(4).Value, row.Cells(5).Value, 0}
                DataGridView1.Rows.Add(row1)
                If row.Cells(4).Value <= row.Cells(5).Value Then
                    DataGridView1.Rows(DataGridView1.Rows.Count - 1).ReadOnly = True
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub
    Private Sub ToolsMasuk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        toolsmasukload()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If ComboBox1.Text = "Order ID" Then
                ToolsOrderTBBindingSource.Filter = "NoOrder = '" & TextBox1.Text & "'"
            ElseIf ComboBox1.Text = "Tanggal Order" Then
                ToolsOrderTBBindingSource.Filter = "tanggal >= #" & BeforeDateTimePicker.Value.ToString("") & "# and tanggal <= #" & AfterDateTimePicker.Value & "#"
            End If
            Me.ToolsOrderTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderTB)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim db As New AMADBDataSetTableAdapters.ToolsOrderDetTBTableAdapter
            Dim db2 As New AMADBDataSetTableAdapters.ToolsTBTableAdapter
            Dim hasil As Integer = 0
            Dim err As Integer = 0
            For Each row As DataGridViewRow In DataGridView1.Rows
                hasil = Convert.ToInt32(row.Cells(3).Value) + Convert.ToInt32(row.Cells(4).Value)
                If Convert.ToInt32(row.Cells(4).Value) > 0 Then
                    If Convert.ToInt32(row.Cells(2).Value) <= hasil Then
                        statusorder = "SELESAI"
                    Else
                        statusorder = "ORDERING"
                    End If
                    If Convert.ToInt32(row.Cells(2).Value) >= hasil Then
                        db.InsertQuery(noorderr, Login.namauser, row.Cells(0).Value, row.Cells(1).Value, Convert.ToInt32(row.Cells(2).Value), hasil, Convert.ToInt32(row.Cells(4).Value), Date.Now, statusorder)
                        db2.UpdateStokQuery(Convert.ToInt32(row.Cells(4).Value), row.Cells(0).Value)
                    Else
                        Dim result As DialogResult = MessageBox.Show("Jumlah Masuk melebihi Jumlah Pesan untuk Sparepart " & row.Cells(1).Value & ", Lanjutkan? ", "WARNING!!!", MessageBoxButtons.YesNo)
                        If result = DialogResult.No Then
                        ElseIf result = DialogResult.Yes Then
                            db.InsertQuery(noorderr, Login.namauser, row.Cells(0).Value, row.Cells(1).Value, Convert.ToInt32(row.Cells(2).Value), hasil, Convert.ToInt32(row.Cells(4).Value), Date.Now, statusorder)
                            db2.UpdateStokQuery(Convert.ToInt32(row.Cells(4).Value), row.Cells(0).Value)
                        End If
                    End If
                Else
                    err += 1
                End If
            Next
            If err > 0 Then
            Else
                MsgBox("Data berhasil ditambahkan!!", MsgBoxStyle.Information, "Berhasil!!")
                isidatagrid(noorderr)
                Dim itung As Integer = 0
                For Each row As DataGridViewRow In ToolsOrderDetTBDataGridView.Rows
                    If row.Cells(8).Value = "ORDERING" Then
                        itung += 1
                    End If
                Next
                Dim statuss As String = ""
                If itung > 0 Then
                    statuss = "ORDERING"
                Else
                    statuss = "SELESAI"
                End If
                Dim db1 As New AMADBDataSetTableAdapters.ToolsOrderTBTableAdapter
                db1.UpdateStatusOrder(Date.Now, statuss, noorderr)
                Me.ToolsOrderTBTableAdapter.Fill(Me.AMADBDataSet.ToolsOrderTB)
                ToolsTBRefresh()
                ToolsOrderList.ToolsOrderTBTableAdapter.Fill(ToolsOrderList.AMADBDataSet.ToolsOrderTB)
            End If
        Catch ex As Exception
            MsgBox("Data error!!", MsgBoxStyle.Critical, "Error!!")
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Button1.Visible = True
        If ComboBox1.SelectedIndex = 0 Then
            TextBox1.Text = ""
            TextBox1.Visible = True
            BeforeDateTimePicker.Visible = False
            AfterDateTimePicker.Visible = False
            Label2.Visible = False
            Label3.Visible = False
            Label4.Visible = True
            Button1.Location = New Point(324, 47)
        ElseIf ComboBox1.SelectedIndex = 1 Then
            TextBox1.Text = ""
            TextBox1.Visible = False
            BeforeDateTimePicker.Visible = True
            AfterDateTimePicker.Visible = True
            Label2.Visible = True
            Label3.Visible = True
            Label4.Visible = False
            Button1.Location = New Point(513, 47)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        ToolsOrderList.Enabled = True
        MenuUtama.Enabled = True
    End Sub

    Private Sub ToolsOrderTBDataGridView_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles ToolsOrderTBDataGridView.CellMouseClick
        isidatagrid(ToolsOrderTBDataGridView.Rows(e.RowIndex).Cells(0).Value)
    End Sub
End Class