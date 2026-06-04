<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Part
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.PesanButton = New System.Windows.Forms.Button()
        Me.InputBaruButton = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.ToolsTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ubah = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.hapus = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.ToolsTBDataGridView1 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolsTBBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PesanButton
        '
        Me.PesanButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PesanButton.Location = New System.Drawing.Point(93, 77)
        Me.PesanButton.Name = "PesanButton"
        Me.PesanButton.Size = New System.Drawing.Size(75, 62)
        Me.PesanButton.TabIndex = 1
        Me.PesanButton.Text = "Pesan"
        Me.PesanButton.UseVisualStyleBackColor = True
        '
        'InputBaruButton
        '
        Me.InputBaruButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InputBaruButton.Location = New System.Drawing.Point(12, 77)
        Me.InputBaruButton.Name = "InputBaruButton"
        Me.InputBaruButton.Size = New System.Drawing.Size(75, 62)
        Me.InputBaruButton.TabIndex = 3
        Me.InputBaruButton.Text = "Input Baru"
        Me.InputBaruButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1296, 51)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Daftar Sparepart MH"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ToolsTBBindingSource
        '
        Me.ToolsTBBindingSource.DataMember = "ToolsTB"
        Me.ToolsTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ToolsTBTableAdapter
        '
        Me.ToolsTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.dummyTableAdapter = Nothing
        Me.TableAdapterManager.JudgementTBTableAdapter = Nothing
        Me.TableAdapterManager.KatKeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.KeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Nothing
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.SeksiTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Me.ToolsTBTableAdapter
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'ToolsTBDataGridView
        '
        Me.ToolsTBDataGridView.AllowUserToAddRows = False
        Me.ToolsTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsTBDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolsTBDataGridView.AutoGenerateColumns = False
        Me.ToolsTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ToolsTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.ubah, Me.hapus})
        Me.ToolsTBDataGridView.DataSource = Me.ToolsTBBindingSource
        Me.ToolsTBDataGridView.Location = New System.Drawing.Point(1, 145)
        Me.ToolsTBDataGridView.Name = "ToolsTBDataGridView"
        Me.ToolsTBDataGridView.ReadOnly = True
        Me.ToolsTBDataGridView.Size = New System.Drawing.Size(1295, 543)
        Me.ToolsTBDataGridView.TabIndex = 5
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Sparepart ID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Nama"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "gambar"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Gambar"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn3.Text = "Gambar"
        Me.DataGridViewTextBoxColumn3.UseColumnTextForButtonValue = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "stok"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Stok"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "satuan"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Satuan"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "minstok"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Minimal Stok"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "maxstok"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Maximal Stok"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'ubah
        '
        Me.ubah.HeaderText = "Ubah"
        Me.ubah.Name = "ubah"
        Me.ubah.ReadOnly = True
        Me.ubah.Text = "Ubah"
        Me.ubah.UseColumnTextForButtonValue = True
        '
        'hapus
        '
        Me.hapus.HeaderText = "Hapus"
        Me.hapus.Name = "hapus"
        Me.hapus.ReadOnly = True
        Me.hapus.Text = "Hapus"
        Me.hapus.UseColumnTextForButtonValue = True
        '
        'ToolsTBDataGridView1
        '
        Me.ToolsTBDataGridView1.AllowUserToAddRows = False
        Me.ToolsTBDataGridView1.AllowUserToDeleteRows = False
        Me.ToolsTBDataGridView1.AutoGenerateColumns = False
        Me.ToolsTBDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsTBDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14})
        Me.ToolsTBDataGridView1.DataSource = Me.ToolsTBBindingSource1
        Me.ToolsTBDataGridView1.Location = New System.Drawing.Point(710, 553)
        Me.ToolsTBDataGridView1.Name = "ToolsTBDataGridView1"
        Me.ToolsTBDataGridView1.ReadOnly = True
        Me.ToolsTBDataGridView1.Size = New System.Drawing.Size(10, 10)
        Me.ToolsTBDataGridView1.TabIndex = 5
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn8.HeaderText = "toolsid"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn9.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "gambar"
        Me.DataGridViewTextBoxColumn10.HeaderText = "gambar"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "stok"
        Me.DataGridViewTextBoxColumn11.HeaderText = "stok"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "satuan"
        Me.DataGridViewTextBoxColumn12.HeaderText = "satuan"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "minstok"
        Me.DataGridViewTextBoxColumn13.HeaderText = "minstok"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "maxstok"
        Me.DataGridViewTextBoxColumn14.HeaderText = "maxstok"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'ToolsTBBindingSource1
        '
        Me.ToolsTBBindingSource1.DataMember = "ToolsTB"
        Me.ToolsTBBindingSource1.DataSource = Me.AMADBDataSet
        '
        'Part
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1296, 688)
        Me.Controls.Add(Me.ToolsTBDataGridView)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.InputBaruButton)
        Me.Controls.Add(Me.PesanButton)
        Me.Controls.Add(Me.ToolsTBDataGridView1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Part"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sparepart MH"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PesanButton As Button
    Friend WithEvents InputBaruButton As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ToolsTBDataGridView As DataGridView
    Friend WithEvents ToolsTBDataGridView1 As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents ToolsTBBindingSource1 As BindingSource
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewButtonColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents ubah As DataGridViewButtonColumn
    Friend WithEvents hapus As DataGridViewButtonColumn
End Class
