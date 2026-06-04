<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ToolsMasuk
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
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.ToolsOrderDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsOrderDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsOrderDetTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.ToolsOrderTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsOrderTBTableAdapter()
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        Me.ToolsOrderDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.totalmasuk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolsOrderTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsOrderTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.toolsid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.toolsnama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jumlahpesankolom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tootalmasuk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jumlahmasuk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.BeforeDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AfterDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsOrderDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsOrderDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsOrderTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsOrderTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ToolsOrderDetTBBindingSource
        '
        Me.ToolsOrderDetTBBindingSource.DataMember = "ToolsOrderDetTB"
        Me.ToolsOrderDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ToolsOrderDetTBTableAdapter
        '
        Me.ToolsOrderDetTBTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Me.ToolsOrderDetTBTableAdapter
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Me.ToolsOrderTBTableAdapter
        Me.TableAdapterManager.ToolsTBTableAdapter = Me.ToolsTBTableAdapter
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'ToolsOrderTBTableAdapter
        '
        Me.ToolsOrderTBTableAdapter.ClearBeforeFill = True
        '
        'ToolsTBTableAdapter
        '
        Me.ToolsTBTableAdapter.ClearBeforeFill = True
        '
        'ToolsOrderDetTBDataGridView
        '
        Me.ToolsOrderDetTBDataGridView.AllowUserToAddRows = False
        Me.ToolsOrderDetTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsOrderDetTBDataGridView.AutoGenerateColumns = False
        Me.ToolsOrderDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsOrderDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.totalmasuk, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        Me.ToolsOrderDetTBDataGridView.DataSource = Me.ToolsOrderDetTBBindingSource
        Me.ToolsOrderDetTBDataGridView.Location = New System.Drawing.Point(684, 186)
        Me.ToolsOrderDetTBDataGridView.Name = "ToolsOrderDetTBDataGridView"
        Me.ToolsOrderDetTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.ToolsOrderDetTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "noorder"
        Me.DataGridViewTextBoxColumn7.HeaderText = "noorder"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "penganggungjawab"
        Me.DataGridViewTextBoxColumn9.HeaderText = "penganggungjawab"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "toolsid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn2.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "jumlahpesan"
        Me.DataGridViewTextBoxColumn3.HeaderText = "jumlahpesan"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'totalmasuk
        '
        Me.totalmasuk.DataPropertyName = "totalmasuk"
        Me.totalmasuk.HeaderText = "totalmasuk"
        Me.totalmasuk.Name = "totalmasuk"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "masuk"
        Me.DataGridViewTextBoxColumn4.HeaderText = "masuk"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "tanggalmasuk"
        Me.DataGridViewTextBoxColumn5.HeaderText = "tanggalmasuk"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "status"
        Me.DataGridViewTextBoxColumn6.HeaderText = "status"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'ToolsOrderTBBindingSource
        '
        Me.ToolsOrderTBBindingSource.DataMember = "ToolsOrderTB"
        Me.ToolsOrderTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ToolsOrderTBDataGridView
        '
        Me.ToolsOrderTBDataGridView.AllowUserToAddRows = False
        Me.ToolsOrderTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsOrderTBDataGridView.AutoGenerateColumns = False
        Me.ToolsOrderTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.ToolsOrderTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsOrderTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12})
        Me.ToolsOrderTBDataGridView.DataSource = Me.ToolsOrderTBBindingSource
        Me.ToolsOrderTBDataGridView.Location = New System.Drawing.Point(16, 96)
        Me.ToolsOrderTBDataGridView.Name = "ToolsOrderTBDataGridView"
        Me.ToolsOrderTBDataGridView.ReadOnly = True
        Me.ToolsOrderTBDataGridView.Size = New System.Drawing.Size(768, 132)
        Me.ToolsOrderTBDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "NoOrder"
        Me.DataGridViewTextBoxColumn13.HeaderText = "NoOrder"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "tanggal"
        Me.DataGridViewTextBoxColumn10.HeaderText = "tanggal"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "UpdateTerakhir"
        Me.DataGridViewTextBoxColumn11.HeaderText = "UpdateTerakhir"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Status"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Status"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'ToolsTBBindingSource
        '
        Me.ToolsTBBindingSource.DataMember = "ToolsTB"
        Me.ToolsTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ToolsTBDataGridView
        '
        Me.ToolsTBDataGridView.AllowUserToAddRows = False
        Me.ToolsTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsTBDataGridView.AutoGenerateColumns = False
        Me.ToolsTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20})
        Me.ToolsTBDataGridView.DataSource = Me.ToolsTBBindingSource
        Me.ToolsTBDataGridView.Location = New System.Drawing.Point(668, 186)
        Me.ToolsTBDataGridView.Name = "ToolsTBDataGridView"
        Me.ToolsTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.ToolsTBDataGridView.TabIndex = 3
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn14.HeaderText = "toolsid"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn15.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "gambar"
        Me.DataGridViewTextBoxColumn16.HeaderText = "gambar"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "stok"
        Me.DataGridViewTextBoxColumn17.HeaderText = "stok"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "satuan"
        Me.DataGridViewTextBoxColumn18.HeaderText = "satuan"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "minstok"
        Me.DataGridViewTextBoxColumn19.HeaderText = "minstok"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "maxstok"
        Me.DataGridViewTextBoxColumn20.HeaderText = "maxstok"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.toolsid, Me.toolsnama, Me.jumlahpesankolom, Me.tootalmasuk, Me.jumlahmasuk})
        Me.DataGridView1.Location = New System.Drawing.Point(16, 267)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(768, 235)
        Me.DataGridView1.TabIndex = 27
        '
        'toolsid
        '
        Me.toolsid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.toolsid.HeaderText = "ID Sparepart"
        Me.toolsid.Name = "toolsid"
        Me.toolsid.ReadOnly = True
        '
        'toolsnama
        '
        Me.toolsnama.HeaderText = "Nama Sparepart"
        Me.toolsnama.Name = "toolsnama"
        Me.toolsnama.ReadOnly = True
        '
        'jumlahpesankolom
        '
        Me.jumlahpesankolom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.jumlahpesankolom.HeaderText = "Jumlah Pesan"
        Me.jumlahpesankolom.Name = "jumlahpesankolom"
        Me.jumlahpesankolom.ReadOnly = True
        '
        'tootalmasuk
        '
        Me.tootalmasuk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.tootalmasuk.HeaderText = "Total Masuk"
        Me.tootalmasuk.Name = "tootalmasuk"
        Me.tootalmasuk.ReadOnly = True
        '
        'jumlahmasuk
        '
        Me.jumlahmasuk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.jumlahmasuk.HeaderText = "Jumlah Masuk"
        Me.jumlahmasuk.Name = "jumlahmasuk"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(324, 47)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 28
        Me.Button1.Text = "Cari"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.TextBox1.Location = New System.Drawing.Point(97, 48)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(221, 22)
        Me.TextBox1.TabIndex = 29
        Me.TextBox1.Visible = False
        '
        'BeforeDateTimePicker
        '
        Me.BeforeDateTimePicker.CustomFormat = "dd MMMM yyyy"
        Me.BeforeDateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BeforeDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.BeforeDateTimePicker.Location = New System.Drawing.Point(106, 48)
        Me.BeforeDateTimePicker.MinDate = New Date(2000, 1, 1, 0, 0, 0, 0)
        Me.BeforeDateTimePicker.Name = "BeforeDateTimePicker"
        Me.BeforeDateTimePicker.Size = New System.Drawing.Size(164, 22)
        Me.BeforeDateTimePicker.TabIndex = 30
        Me.BeforeDateTimePicker.Visible = False
        '
        'AfterDateTimePicker
        '
        Me.AfterDateTimePicker.CustomFormat = "dd MMMM yyyy"
        Me.AfterDateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AfterDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.AfterDateTimePicker.Location = New System.Drawing.Point(343, 48)
        Me.AfterDateTimePicker.MinDate = New Date(2000, 1, 1, 0, 0, 0, 0)
        Me.AfterDateTimePicker.Name = "AfterDateTimePicker"
        Me.AfterDateTimePicker.Size = New System.Drawing.Size(164, 22)
        Me.AfterDateTimePicker.TabIndex = 31
        Me.AfterDateTimePicker.Visible = False
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Order ID", "Tanggal Order"})
        Me.ComboBox1.Location = New System.Drawing.Point(137, 12)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(164, 21)
        Me.ComboBox1.TabIndex = 32
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(709, 520)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 29)
        Me.Button2.TabIndex = 33
        Me.Button2.Text = "Simpan"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 24)
        Me.Label1.TabIndex = 34
        Me.Label1.Text = "Cari Order :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(13, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 16)
        Me.Label2.TabIndex = 35
        Me.Label2.Text = "Dari tanggal :"
        Me.Label2.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(276, 51)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 16)
        Me.Label3.TabIndex = 36
        Me.Label3.Text = "Sampai :"
        Me.Label3.Visible = False
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(12, 520)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 29)
        Me.Button3.TabIndex = 37
        Me.Button3.Text = "Tutup"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(13, 51)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 16)
        Me.Label4.TabIndex = 38
        Me.Label4.Text = "No Order :"
        Me.Label4.Visible = False
        '
        'ToolsMasuk
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(798, 559)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.ToolsOrderTBDataGridView)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.ToolsTBDataGridView)
        Me.Controls.Add(Me.ToolsOrderDetTBDataGridView)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AfterDateTimePicker)
        Me.Controls.Add(Me.BeforeDateTimePicker)
        Me.Name = "ToolsMasuk"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sparepart Masuk"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsOrderDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsOrderDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsOrderTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsOrderTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents ToolsOrderDetTBBindingSource As BindingSource
    Friend WithEvents ToolsOrderDetTBTableAdapter As AMADBDataSetTableAdapters.ToolsOrderDetTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ToolsOrderTBTableAdapter As AMADBDataSetTableAdapters.ToolsOrderTBTableAdapter
    Friend WithEvents ToolsOrderDetTBDataGridView As DataGridView
    Friend WithEvents ToolsOrderTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents ToolsOrderTBDataGridView As DataGridView
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents BeforeDateTimePicker As DateTimePicker
    Friend WithEvents AfterDateTimePicker As DateTimePicker
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Button2 As Button
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents totalmasuk As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents toolsid As DataGridViewTextBoxColumn
    Friend WithEvents toolsnama As DataGridViewTextBoxColumn
    Friend WithEvents jumlahpesankolom As DataGridViewTextBoxColumn
    Friend WithEvents tootalmasuk As DataGridViewTextBoxColumn
    Friend WithEvents jumlahmasuk As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Label4 As Label
End Class
