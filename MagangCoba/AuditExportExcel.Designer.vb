<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AuditExportExcel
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
        Me.AuditTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.katkeretaid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AuditTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.AuditDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.AuditDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JudgementTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JudgementTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SeksiTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SeksiTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.UserTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.PrintButton = New System.Windows.Forms.Button()
        Me.FilterButton = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.AuditTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.AuditDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditDetTBTableAdapter()
        Me.JudgementTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.JudgementTBTableAdapter()
        Me.SeksiTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.SeksiTBTableAdapter()
        Me.UserTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.UserTBTableAdapter()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.countermeasure = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AuditTBDataGridView
        '
        Me.AuditTBDataGridView.AllowUserToAddRows = False
        Me.AuditTBDataGridView.AllowUserToDeleteRows = False
        Me.AuditTBDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AuditTBDataGridView.AutoGenerateColumns = False
        Me.AuditTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.AuditTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.katkeretaid})
        Me.AuditTBDataGridView.DataSource = Me.AuditTBBindingSource
        Me.AuditTBDataGridView.Location = New System.Drawing.Point(0, 99)
        Me.AuditTBDataGridView.Name = "AuditTBDataGridView"
        Me.AuditTBDataGridView.ReadOnly = True
        Me.AuditTBDataGridView.Size = New System.Drawing.Size(1141, 461)
        Me.AuditTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID Audit"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "jaudit"
        Me.DataGridViewTextBoxColumn2.HeaderText = "Jenis Audit"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Nama MH"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "tipe"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Tipe Motor"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn5.HeaderText = "ID Kereta"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "tanggalaudit"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Tanggal Audit"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn7.HeaderText = "ID User"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Nama Lengkap"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "hasil_judge"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Hasil Judge"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "namaseksi"
        Me.DataGridViewTextBoxColumn10.HeaderText = "Nama Seksi"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'katkeretaid
        '
        Me.katkeretaid.DataPropertyName = "katkeretaid"
        Me.katkeretaid.HeaderText = "katkeretaid"
        Me.katkeretaid.Name = "katkeretaid"
        Me.katkeretaid.ReadOnly = True
        Me.katkeretaid.Visible = False
        '
        'AuditTBBindingSource
        '
        Me.AuditTBBindingSource.DataMember = "AuditTB"
        Me.AuditTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AuditDetTBDataGridView
        '
        Me.AuditDetTBDataGridView.AllowUserToAddRows = False
        Me.AuditDetTBDataGridView.AllowUserToDeleteRows = False
        Me.AuditDetTBDataGridView.AutoGenerateColumns = False
        Me.AuditDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.countermeasure})
        Me.AuditDetTBDataGridView.DataSource = Me.AuditDetTBBindingSource
        Me.AuditDetTBDataGridView.Location = New System.Drawing.Point(212, 140)
        Me.AuditDetTBDataGridView.Name = "AuditDetTBDataGridView"
        Me.AuditDetTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.AuditDetTBDataGridView.TabIndex = 1
        '
        'AuditDetTBBindingSource
        '
        Me.AuditDetTBBindingSource.DataMember = "AuditDetTB"
        Me.AuditDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'JudgementTBDataGridView
        '
        Me.JudgementTBDataGridView.AllowUserToAddRows = False
        Me.JudgementTBDataGridView.AllowUserToDeleteRows = False
        Me.JudgementTBDataGridView.AutoGenerateColumns = False
        Me.JudgementTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.JudgementTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19})
        Me.JudgementTBDataGridView.DataSource = Me.JudgementTBBindingSource
        Me.JudgementTBDataGridView.Location = New System.Drawing.Point(263, 140)
        Me.JudgementTBDataGridView.Name = "JudgementTBDataGridView"
        Me.JudgementTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.JudgementTBDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn17.HeaderText = "judgementid"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn18.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn19.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'JudgementTBBindingSource
        '
        Me.JudgementTBBindingSource.DataMember = "JudgementTB"
        Me.JudgementTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'SeksiTBDataGridView
        '
        Me.SeksiTBDataGridView.AllowUserToAddRows = False
        Me.SeksiTBDataGridView.AllowUserToDeleteRows = False
        Me.SeksiTBDataGridView.AutoGenerateColumns = False
        Me.SeksiTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.SeksiTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21})
        Me.SeksiTBDataGridView.DataSource = Me.SeksiTBBindingSource
        Me.SeksiTBDataGridView.Location = New System.Drawing.Point(168, 140)
        Me.SeksiTBDataGridView.Name = "SeksiTBDataGridView"
        Me.SeksiTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.SeksiTBDataGridView.TabIndex = 3
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "namaseksi"
        Me.DataGridViewTextBoxColumn20.HeaderText = "namaseksi"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "plantid"
        Me.DataGridViewTextBoxColumn21.HeaderText = "plantid"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        '
        'SeksiTBBindingSource
        '
        Me.SeksiTBBindingSource.DataMember = "SeksiTB"
        Me.SeksiTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'UserTBDataGridView
        '
        Me.UserTBDataGridView.AllowUserToAddRows = False
        Me.UserTBDataGridView.AllowUserToDeleteRows = False
        Me.UserTBDataGridView.AutoGenerateColumns = False
        Me.UserTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.UserTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewCheckBoxColumn1})
        Me.UserTBDataGridView.DataSource = Me.UserTBBindingSource
        Me.UserTBDataGridView.Location = New System.Drawing.Point(115, 140)
        Me.UserTBDataGridView.Name = "UserTBDataGridView"
        Me.UserTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.UserTBDataGridView.TabIndex = 4
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn22.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "namapanggil"
        Me.DataGridViewTextBoxColumn23.HeaderText = "namapanggil"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn24.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "namaposisi"
        Me.DataGridViewTextBoxColumn25.HeaderText = "namaposisi"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "namaseksi"
        Me.DataGridViewTextBoxColumn26.HeaderText = "namaseksi"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "password"
        Me.DataGridViewTextBoxColumn27.HeaderText = "password"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        '
        'DataGridViewCheckBoxColumn1
        '
        Me.DataGridViewCheckBoxColumn1.DataPropertyName = "status"
        Me.DataGridViewCheckBoxColumn1.HeaderText = "status"
        Me.DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        '
        'UserTBBindingSource
        '
        Me.UserTBBindingSource.DataMember = "UserTB"
        Me.UserTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "MMMM yyyy"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(12, 67)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.ShowUpDown = True
        Me.DateTimePicker1.Size = New System.Drawing.Size(180, 26)
        Me.DateTimePicker1.TabIndex = 5
        '
        'PrintButton
        '
        Me.PrintButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrintButton.Location = New System.Drawing.Point(279, 67)
        Me.PrintButton.Name = "PrintButton"
        Me.PrintButton.Size = New System.Drawing.Size(75, 26)
        Me.PrintButton.TabIndex = 6
        Me.PrintButton.Text = "Print"
        Me.PrintButton.UseVisualStyleBackColor = True
        '
        'FilterButton
        '
        Me.FilterButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FilterButton.Location = New System.Drawing.Point(198, 67)
        Me.FilterButton.Name = "FilterButton"
        Me.FilterButton.Size = New System.Drawing.Size(75, 26)
        Me.FilterButton.TabIndex = 7
        Me.FilterButton.Text = "Filter"
        Me.FilterButton.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Interval = 10
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1141, 64)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Audit - Export To Excel"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(885, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(244, 23)
        Me.Label2.TabIndex = 9
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'AuditTBTableAdapter
        '
        Me.AuditTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Me.AuditDetTBTableAdapter
        Me.TableAdapterManager.AuditTBTableAdapter = Me.AuditTBTableAdapter
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.dummyTableAdapter = Nothing
        Me.TableAdapterManager.JudgementTBTableAdapter = Me.JudgementTBTableAdapter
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
        'AuditDetTBTableAdapter
        '
        Me.AuditDetTBTableAdapter.ClearBeforeFill = True
        '
        'JudgementTBTableAdapter
        '
        Me.JudgementTBTableAdapter.ClearBeforeFill = True
        '
        'SeksiTBTableAdapter
        '
        Me.SeksiTBTableAdapter.ClearBeforeFill = True
        '
        'UserTBTableAdapter
        '
        Me.UserTBTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn11.HeaderText = "auditid"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn12.HeaderText = "judgementid"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn13.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn14.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn15.HeaderText = "findings"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn16.HeaderText = "judge"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'countermeasure
        '
        Me.countermeasure.DataPropertyName = "countermeasure"
        Me.countermeasure.HeaderText = "countermeasure"
        Me.countermeasure.Name = "countermeasure"
        '
        'AuditExportExcel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1141, 560)
        Me.Controls.Add(Me.AuditTBDataGridView)
        Me.Controls.Add(Me.UserTBDataGridView)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.FilterButton)
        Me.Controls.Add(Me.PrintButton)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.SeksiTBDataGridView)
        Me.Controls.Add(Me.JudgementTBDataGridView)
        Me.Controls.Add(Me.AuditDetTBDataGridView)
        Me.Name = "AuditExportExcel"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Export"
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents AuditTBBindingSource As BindingSource
    Friend WithEvents AuditTBTableAdapter As AMADBDataSetTableAdapters.AuditTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents AuditDetTBTableAdapter As AMADBDataSetTableAdapters.AuditDetTBTableAdapter
    Friend WithEvents AuditTBDataGridView As DataGridView
    Friend WithEvents AuditDetTBBindingSource As BindingSource
    Friend WithEvents JudgementTBTableAdapter As AMADBDataSetTableAdapters.JudgementTBTableAdapter
    Friend WithEvents AuditDetTBDataGridView As DataGridView
    Friend WithEvents JudgementTBBindingSource As BindingSource
    Friend WithEvents JudgementTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents SeksiTBBindingSource As BindingSource
    Friend WithEvents SeksiTBTableAdapter As AMADBDataSetTableAdapters.SeksiTBTableAdapter
    Friend WithEvents SeksiTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents UserTBBindingSource As BindingSource
    Friend WithEvents UserTBTableAdapter As AMADBDataSetTableAdapters.UserTBTableAdapter
    Friend WithEvents UserTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As DataGridViewCheckBoxColumn
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents PrintButton As Button
    Friend WithEvents FilterButton As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents katkeretaid As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents countermeasure As DataGridViewTextBoxColumn
End Class
