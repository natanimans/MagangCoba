<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InputMaintenance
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
        Dim NamaLabel As System.Windows.Forms.Label
        Me.MaintenanceTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jmaintenance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MaintenanceTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.MaintenanceDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.judgementid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MaintenanceDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AuditTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AuditTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NamaComboBox = New System.Windows.Forms.ComboBox()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.MaintenanceIdTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.MaintenanceTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceTBTableAdapter()
        Me.AuditTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditTBTableAdapter()
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.KeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KeretaTBTableAdapter()
        Me.MaintenanceDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.KeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        Me.ToolsTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.grade = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.checkpoint = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.findings = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.countermeasure = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.namasparepart = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.jumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.judge = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        NamaLabel = New System.Windows.Forms.Label()
        CType(Me.MaintenanceTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Location = New System.Drawing.Point(23, 54)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(44, 13)
        NamaLabel.TabIndex = 3
        NamaLabel.Text = "Kereta :"
        '
        'MaintenanceTBDataGridView
        '
        Me.MaintenanceTBDataGridView.AllowUserToAddRows = False
        Me.MaintenanceTBDataGridView.AllowUserToDeleteRows = False
        Me.MaintenanceTBDataGridView.AutoGenerateColumns = False
        Me.MaintenanceTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MaintenanceTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.jmaintenance, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8})
        Me.MaintenanceTBDataGridView.DataSource = Me.MaintenanceTBBindingSource
        Me.MaintenanceTBDataGridView.Location = New System.Drawing.Point(1004, 481)
        Me.MaintenanceTBDataGridView.Name = "MaintenanceTBDataGridView"
        Me.MaintenanceTBDataGridView.ReadOnly = True
        Me.MaintenanceTBDataGridView.Size = New System.Drawing.Size(345, 158)
        Me.MaintenanceTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "maintenanceid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "maintenanceid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'jmaintenance
        '
        Me.jmaintenance.DataPropertyName = "jmaintenance"
        Me.jmaintenance.HeaderText = "jmaintenance"
        Me.jmaintenance.Name = "jmaintenance"
        Me.jmaintenance.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn2.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "tipe"
        Me.DataGridViewTextBoxColumn3.HeaderText = "tipe"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn4.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "tanggalmaintenence"
        Me.DataGridViewTextBoxColumn5.HeaderText = "tanggalmaintenence"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn6.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn7.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "hasil_judge"
        Me.DataGridViewTextBoxColumn8.HeaderText = "hasil_judge"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'MaintenanceTBBindingSource
        '
        Me.MaintenanceTBBindingSource.DataMember = "MaintenanceTB"
        Me.MaintenanceTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MaintenanceDetTBDataGridView
        '
        Me.MaintenanceDetTBDataGridView.AllowUserToAddRows = False
        Me.MaintenanceDetTBDataGridView.AllowUserToDeleteRows = False
        Me.MaintenanceDetTBDataGridView.AutoGenerateColumns = False
        Me.MaintenanceDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MaintenanceDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.judgementid, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18})
        Me.MaintenanceDetTBDataGridView.DataSource = Me.MaintenanceDetTBBindingSource
        Me.MaintenanceDetTBDataGridView.Location = New System.Drawing.Point(1004, 317)
        Me.MaintenanceDetTBDataGridView.Name = "MaintenanceDetTBDataGridView"
        Me.MaintenanceDetTBDataGridView.Size = New System.Drawing.Size(345, 158)
        Me.MaintenanceDetTBDataGridView.TabIndex = 2
        '
        'judgementid
        '
        Me.judgementid.DataPropertyName = "judgementid"
        Me.judgementid.HeaderText = "judgementid"
        Me.judgementid.Name = "judgementid"
        Me.judgementid.Visible = False
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn11.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn12.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn13.HeaderText = "findings"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "countermeasure"
        Me.DataGridViewTextBoxColumn14.HeaderText = "countermeasure"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn15.HeaderText = "judge"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "namatools"
        Me.DataGridViewTextBoxColumn17.DataSource = Me.ToolsTBBindingSource
        Me.DataGridViewTextBoxColumn17.DisplayMember = "nama"
        Me.DataGridViewTextBoxColumn17.HeaderText = "namatools"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        Me.DataGridViewTextBoxColumn17.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.DataGridViewTextBoxColumn17.ValueMember = "nama"
        '
        'ToolsTBBindingSource
        '
        Me.ToolsTBBindingSource.DataMember = "ToolsTB"
        Me.ToolsTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "total"
        Me.DataGridViewTextBoxColumn18.HeaderText = "total"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'MaintenanceDetTBBindingSource
        '
        Me.MaintenanceDetTBBindingSource.DataMember = "MaintenanceDetTB"
        Me.MaintenanceDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AuditTBDataGridView
        '
        Me.AuditTBDataGridView.AllowUserToAddRows = False
        Me.AuditTBDataGridView.AllowUserToDeleteRows = False
        Me.AuditTBDataGridView.AutoGenerateColumns = False
        Me.AuditTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27})
        Me.AuditTBDataGridView.DataSource = Me.AuditTBBindingSource
        Me.AuditTBDataGridView.Location = New System.Drawing.Point(1004, 12)
        Me.AuditTBDataGridView.Name = "AuditTBDataGridView"
        Me.AuditTBDataGridView.ReadOnly = True
        Me.AuditTBDataGridView.Size = New System.Drawing.Size(345, 135)
        Me.AuditTBDataGridView.TabIndex = 3
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn19.HeaderText = "auditid"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn20.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "tipe"
        Me.DataGridViewTextBoxColumn21.HeaderText = "tipe"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn22.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "tanggalaudit"
        Me.DataGridViewTextBoxColumn23.HeaderText = "tanggalaudit"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn24.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn25.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "hasil_judge"
        Me.DataGridViewTextBoxColumn26.HeaderText = "hasil_judge"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "jaudit"
        Me.DataGridViewTextBoxColumn27.HeaderText = "jaudit"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'AuditTBBindingSource
        '
        Me.AuditTBBindingSource.DataMember = "AuditTB"
        Me.AuditTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'NamaComboBox
        '
        Me.NamaComboBox.DataSource = Me.KatKeretaTBBindingSource
        Me.NamaComboBox.DisplayMember = "nama"
        Me.NamaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NamaComboBox.FormattingEnabled = True
        Me.NamaComboBox.Location = New System.Drawing.Point(131, 51)
        Me.NamaComboBox.Name = "NamaComboBox"
        Me.NamaComboBox.Size = New System.Drawing.Size(234, 21)
        Me.NamaComboBox.TabIndex = 4
        Me.NamaComboBox.ValueMember = "nama"
        '
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(371, 51)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(68, 21)
        Me.ComboBox1.TabIndex = 5
        '
        'MaintenanceIdTextBox
        '
        Me.MaintenanceIdTextBox.Location = New System.Drawing.Point(131, 78)
        Me.MaintenanceIdTextBox.Name = "MaintenanceIdTextBox"
        Me.MaintenanceIdTextBox.Size = New System.Drawing.Size(308, 20)
        Me.MaintenanceIdTextBox.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(23, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Jenis Maintenance :"
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Checked = True
        Me.RadioButton1.Location = New System.Drawing.Point(131, 23)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(63, 17)
        Me.RadioButton1.TabIndex = 8
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Periodik"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(200, 23)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(56, 17)
        Me.RadioButton2.TabIndex = 9
        Me.RadioButton2.Text = "Harian"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(23, 81)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "ID Maintenance :"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(445, 53)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(93, 17)
        Me.CheckBox1.TabIndex = 11
        Me.CheckBox1.Text = "Tampil Semua"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'MaintenanceTBTableAdapter
        '
        Me.MaintenanceTBTableAdapter.ClearBeforeFill = True
        '
        'AuditTBTableAdapter
        '
        Me.AuditTBTableAdapter.ClearBeforeFill = True
        '
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'KeretaTBTableAdapter
        '
        Me.KeretaTBTableAdapter.ClearBeforeFill = True
        '
        'MaintenanceDetTBTableAdapter
        '
        Me.MaintenanceDetTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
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
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'KeretaTBBindingSource
        '
        Me.KeretaTBBindingSource.DataMember = "KeretaTB"
        Me.KeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'ComboBox2
        '
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(494, 81)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(138, 21)
        Me.ComboBox2.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(562, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 13)
        Me.Label3.TabIndex = 13
        '
        'ToolsTBTableAdapter
        '
        Me.ToolsTBTableAdapter.ClearBeforeFill = True
        '
        'ToolsTBDataGridView
        '
        Me.ToolsTBDataGridView.AllowUserToAddRows = False
        Me.ToolsTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsTBDataGridView.AutoGenerateColumns = False
        Me.ToolsTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn31})
        Me.ToolsTBDataGridView.DataSource = Me.ToolsTBBindingSource
        Me.ToolsTBDataGridView.Location = New System.Drawing.Point(1004, 153)
        Me.ToolsTBDataGridView.Name = "ToolsTBDataGridView"
        Me.ToolsTBDataGridView.ReadOnly = True
        Me.ToolsTBDataGridView.Size = New System.Drawing.Size(345, 158)
        Me.ToolsTBDataGridView.TabIndex = 14
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn28.HeaderText = "toolsid"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewTextBoxColumn31
        '
        Me.DataGridViewTextBoxColumn31.DataPropertyName = "stok"
        Me.DataGridViewTextBoxColumn31.HeaderText = "stok"
        Me.DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31"
        Me.DataGridViewTextBoxColumn31.ReadOnly = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.grade, Me.checkpoint, Me.findings, Me.countermeasure, Me.namasparepart, Me.jumlah, Me.judge})
        Me.DataGridView1.Location = New System.Drawing.Point(26, 123)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(952, 465)
        Me.DataGridView1.TabIndex = 15
        '
        'grade
        '
        Me.grade.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.grade.FillWeight = 177.665!
        Me.grade.HeaderText = "Grade"
        Me.grade.Name = "grade"
        Me.grade.ReadOnly = True
        Me.grade.Width = 50
        '
        'checkpoint
        '
        Me.checkpoint.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.checkpoint.FillWeight = 105.5222!
        Me.checkpoint.HeaderText = "Checkpoint"
        Me.checkpoint.Name = "checkpoint"
        Me.checkpoint.ReadOnly = True
        Me.checkpoint.Width = 80
        '
        'findings
        '
        Me.findings.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.findings.FillWeight = 154.7659!
        Me.findings.HeaderText = "Findings"
        Me.findings.Name = "findings"
        Me.findings.ReadOnly = True
        Me.findings.Width = 130
        '
        'countermeasure
        '
        Me.countermeasure.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.countermeasure.FillWeight = 43.9676!
        Me.countermeasure.HeaderText = "Countermeasure"
        Me.countermeasure.Name = "countermeasure"
        Me.countermeasure.Width = 130
        '
        'namasparepart
        '
        Me.namasparepart.DataSource = Me.ToolsTBBindingSource
        Me.namasparepart.DisplayMember = "nama"
        Me.namasparepart.DisplayStyleForCurrentCellOnly = True
        Me.namasparepart.FillWeight = 43.9676!
        Me.namasparepart.HeaderText = "Nama Sparepart"
        Me.namasparepart.Name = "namasparepart"
        Me.namasparepart.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.namasparepart.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.namasparepart.ValueMember = "nama"
        '
        'jumlah
        '
        Me.jumlah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.jumlah.FillWeight = 87.05584!
        Me.jumlah.HeaderText = "Jumlah"
        Me.jumlah.Name = "jumlah"
        Me.jumlah.Width = 70
        '
        'judge
        '
        Me.judge.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.judge.FillWeight = 87.05584!
        Me.judge.HeaderText = "Judge"
        Me.judge.Name = "judge"
        Me.judge.Width = 60
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(26, 594)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 45)
        Me.Button1.TabIndex = 16
        Me.Button1.Text = "Tambah baru"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'InputMaintenance
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1376, 651)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.MaintenanceDetTBDataGridView)
        Me.Controls.Add(Me.ToolsTBDataGridView)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MaintenanceIdTextBox)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaComboBox)
        Me.Controls.Add(Me.AuditTBDataGridView)
        Me.Controls.Add(Me.MaintenanceTBDataGridView)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputMaintenance"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input Maintenance"
        CType(Me.MaintenanceTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents MaintenanceTBBindingSource As BindingSource
    Friend WithEvents MaintenanceTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents MaintenanceDetTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
    Friend WithEvents MaintenanceTBDataGridView As DataGridView
    Friend WithEvents MaintenanceDetTBBindingSource As BindingSource
    Friend WithEvents AuditTBTableAdapter As AMADBDataSetTableAdapters.AuditTBTableAdapter
    Friend WithEvents MaintenanceDetTBDataGridView As DataGridView
    Friend WithEvents AuditTBBindingSource As BindingSource
    Friend WithEvents AuditTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents KeretaTBTableAdapter As AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Friend WithEvents KeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents NamaComboBox As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents MaintenanceIdTextBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents jmaintenance As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents ToolsTBDataGridView As DataGridView
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents judgementid As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn31 As DataGridViewTextBoxColumn
    Friend WithEvents grade As DataGridViewTextBoxColumn
    Friend WithEvents checkpoint As DataGridViewTextBoxColumn
    Friend WithEvents findings As DataGridViewTextBoxColumn
    Friend WithEvents countermeasure As DataGridViewTextBoxColumn
    Friend WithEvents namasparepart As DataGridViewComboBoxColumn
    Friend WithEvents jumlah As DataGridViewTextBoxColumn
    Friend WithEvents judge As DataGridViewTextBoxColumn
End Class
