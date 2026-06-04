<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InputAudit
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
        Dim KeretaidLabel As System.Windows.Forms.Label
        Dim AuditidLabel As System.Windows.Forms.Label
        Me.AuditTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jaudit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.katkeretaid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AuditTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.AuditDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AuditDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.grade = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.findings = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.countermeasure = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JudgementTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JudgementTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TambahButton = New System.Windows.Forms.Button()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.KeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.last_audit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.last_maintenance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn45 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn32 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn33 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn34 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn35 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn36 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn37 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn38 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn39 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn40 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn41 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn44 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.NamaComboBox = New System.Windows.Forms.ComboBox()
        Me.AuditidTextBox = New System.Windows.Forms.TextBox()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.AuditTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.AuditDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditDetTBTableAdapter()
        Me.JudgementTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.JudgementTBTableAdapter()
        Me.KeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KeretaTBTableAdapter()
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.SelesaiButton = New System.Windows.Forms.Button()
        Me.BatalButton = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        KeretaidLabel = New System.Windows.Forms.Label()
        AuditidLabel = New System.Windows.Forms.Label()
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'KeretaidLabel
        '
        KeretaidLabel.AutoSize = True
        KeretaidLabel.Location = New System.Drawing.Point(24, 52)
        KeretaidLabel.Name = "KeretaidLabel"
        KeretaidLabel.Size = New System.Drawing.Size(44, 13)
        KeretaidLabel.TabIndex = 10
        KeretaidLabel.Text = "Kereta :"
        '
        'AuditidLabel
        '
        AuditidLabel.AutoSize = True
        AuditidLabel.Location = New System.Drawing.Point(24, 78)
        AuditidLabel.Name = "AuditidLabel"
        AuditidLabel.Size = New System.Drawing.Size(51, 13)
        AuditidLabel.TabIndex = 2
        AuditidLabel.Text = "ID Audit :"
        '
        'AuditTBDataGridView
        '
        Me.AuditTBDataGridView.AllowUserToAddRows = False
        Me.AuditTBDataGridView.AllowUserToDeleteRows = False
        Me.AuditTBDataGridView.AutoGenerateColumns = False
        Me.AuditTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.jaudit, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.katkeretaid})
        Me.AuditTBDataGridView.DataSource = Me.AuditTBBindingSource
        Me.AuditTBDataGridView.Location = New System.Drawing.Point(275, 232)
        Me.AuditTBDataGridView.Name = "AuditTBDataGridView"
        Me.AuditTBDataGridView.ReadOnly = True
        Me.AuditTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.AuditTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "auditid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'jaudit
        '
        Me.jaudit.DataPropertyName = "jaudit"
        Me.jaudit.HeaderText = "jaudit"
        Me.jaudit.Name = "jaudit"
        Me.jaudit.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn3.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "tipe"
        Me.DataGridViewTextBoxColumn4.HeaderText = "tipe"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn5.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "tanggalaudit"
        Me.DataGridViewTextBoxColumn6.HeaderText = "tanggalaudit"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn7.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn8.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "hasil_judge"
        Me.DataGridViewTextBoxColumn9.HeaderText = "hasil_judge"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'katkeretaid
        '
        Me.katkeretaid.DataPropertyName = "katkeretaid"
        Me.katkeretaid.HeaderText = "katkeretaid"
        Me.katkeretaid.Name = "katkeretaid"
        Me.katkeretaid.ReadOnly = True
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
        Me.AuditDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn16})
        Me.AuditDetTBDataGridView.DataSource = Me.AuditDetTBBindingSource
        Me.AuditDetTBDataGridView.Location = New System.Drawing.Point(291, 232)
        Me.AuditDetTBDataGridView.Name = "AuditDetTBDataGridView"
        Me.AuditDetTBDataGridView.ReadOnly = True
        Me.AuditDetTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.AuditDetTBDataGridView.TabIndex = 2
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn10.HeaderText = "auditid"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn11.HeaderText = "judgementid"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn12.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn13.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn14.HeaderText = "findings"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn16.HeaderText = "judge"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'AuditDetTBBindingSource
        '
        Me.AuditDetTBBindingSource.DataMember = "AuditDetTB"
        Me.AuditDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.grade, Me.Column4, Me.findings, Me.countermeasure})
        Me.DataGridView1.Enabled = False
        Me.DataGridView1.Location = New System.Drawing.Point(27, 101)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(727, 297)
        Me.DataGridView1.TabIndex = 34
        '
        'Column1
        '
        Me.Column1.HeaderText = "Checkpoint"
        Me.Column1.Name = "Column1"
        Me.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'Column2
        '
        Me.Column2.HeaderText = "OK"
        Me.Column2.Name = "Column2"
        '
        'grade
        '
        Me.grade.HeaderText = "grade"
        Me.grade.Name = "grade"
        Me.grade.Visible = False
        '
        'Column4
        '
        Me.Column4.HeaderText = "judgementid"
        Me.Column4.Name = "Column4"
        Me.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.Column4.Visible = False
        '
        'findings
        '
        Me.findings.HeaderText = "Findings"
        Me.findings.Name = "findings"
        Me.findings.ReadOnly = True
        Me.findings.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'countermeasure
        '
        Me.countermeasure.HeaderText = "Countermeasure"
        Me.countermeasure.Name = "countermeasure"
        Me.countermeasure.ReadOnly = True
        Me.countermeasure.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'JudgementTBDataGridView
        '
        Me.JudgementTBDataGridView.AllowUserToAddRows = False
        Me.JudgementTBDataGridView.AllowUserToDeleteRows = False
        Me.JudgementTBDataGridView.AutoGenerateColumns = False
        Me.JudgementTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.JudgementTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19})
        Me.JudgementTBDataGridView.DataSource = Me.JudgementTBBindingSource
        Me.JudgementTBDataGridView.Location = New System.Drawing.Point(307, 232)
        Me.JudgementTBDataGridView.Name = "JudgementTBDataGridView"
        Me.JudgementTBDataGridView.ReadOnly = True
        Me.JudgementTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.JudgementTBDataGridView.TabIndex = 35
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn17.HeaderText = "judgementid"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn18.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn19.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'JudgementTBBindingSource
        '
        Me.JudgementTBBindingSource.DataMember = "JudgementTB"
        Me.JudgementTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'TambahButton
        '
        Me.TambahButton.Location = New System.Drawing.Point(27, 425)
        Me.TambahButton.Name = "TambahButton"
        Me.TambahButton.Size = New System.Drawing.Size(75, 23)
        Me.TambahButton.TabIndex = 37
        Me.TambahButton.Text = "Tambah"
        Me.TambahButton.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Checked = True
        Me.RadioButton1.Location = New System.Drawing.Point(104, 24)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(63, 17)
        Me.RadioButton1.TabIndex = 39
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Periodik"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(173, 24)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(56, 17)
        Me.RadioButton2.TabIndex = 40
        Me.RadioButton2.Text = "Harian"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 41
        Me.Label1.Text = "Jenis Audit"
        '
        'KeretaTBDataGridView
        '
        Me.KeretaTBDataGridView.AllowUserToAddRows = False
        Me.KeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KeretaTBDataGridView.AutoGenerateColumns = False
        Me.KeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.last_audit, Me.last_maintenance, Me.DataGridViewTextBoxColumn24})
        Me.KeretaTBDataGridView.DataSource = Me.KeretaTBBindingSource
        Me.KeretaTBDataGridView.Location = New System.Drawing.Point(323, 232)
        Me.KeretaTBDataGridView.Name = "KeretaTBDataGridView"
        Me.KeretaTBDataGridView.ReadOnly = True
        Me.KeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KeretaTBDataGridView.TabIndex = 41
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn20.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn21.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn22.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "qrcode"
        Me.DataGridViewTextBoxColumn23.HeaderText = "qrcode"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        '
        'last_audit
        '
        Me.last_audit.DataPropertyName = "last_audit"
        Me.last_audit.HeaderText = "last_audit"
        Me.last_audit.Name = "last_audit"
        Me.last_audit.ReadOnly = True
        '
        'last_maintenance
        '
        Me.last_maintenance.DataPropertyName = "last_maintenance"
        Me.last_maintenance.HeaderText = "last_maintenance"
        Me.last_maintenance.Name = "last_maintenance"
        Me.last_maintenance.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "last_judgement"
        Me.DataGridViewTextBoxColumn24.HeaderText = "last_judgement"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'KeretaTBBindingSource
        '
        Me.KeretaTBBindingSource.DataMember = "KeretaTB"
        Me.KeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KatKeretaTBDataGridView
        '
        Me.KatKeretaTBDataGridView.AllowUserToAddRows = False
        Me.KatKeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KatKeretaTBDataGridView.AutoGenerateColumns = False
        Me.KatKeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KatKeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn45, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29, Me.DataGridViewTextBoxColumn30, Me.DataGridViewTextBoxColumn31, Me.DataGridViewTextBoxColumn32, Me.DataGridViewTextBoxColumn33, Me.DataGridViewTextBoxColumn34, Me.DataGridViewTextBoxColumn35, Me.DataGridViewTextBoxColumn36, Me.DataGridViewTextBoxColumn37, Me.DataGridViewTextBoxColumn38, Me.DataGridViewTextBoxColumn39, Me.DataGridViewTextBoxColumn40, Me.DataGridViewTextBoxColumn41, Me.DataGridViewTextBoxColumn44})
        Me.KatKeretaTBDataGridView.DataSource = Me.KatKeretaTBBindingSource
        Me.KatKeretaTBDataGridView.Location = New System.Drawing.Point(339, 232)
        Me.KatKeretaTBDataGridView.Name = "KatKeretaTBDataGridView"
        Me.KatKeretaTBDataGridView.ReadOnly = True
        Me.KatKeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KatKeretaTBDataGridView.TabIndex = 42
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn25.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn26.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "tmotorid"
        Me.DataGridViewTextBoxColumn27.HeaderText = "tmotorid"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn45
        '
        Me.DataGridViewTextBoxColumn45.DataPropertyName = "format_nokereta"
        Me.DataGridViewTextBoxColumn45.HeaderText = "format_nokereta"
        Me.DataGridViewTextBoxColumn45.Name = "DataGridViewTextBoxColumn45"
        Me.DataGridViewTextBoxColumn45.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "gambarsam"
        Me.DataGridViewTextBoxColumn28.HeaderText = "gambarsam"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "gambardep"
        Me.DataGridViewTextBoxColumn29.HeaderText = "gambardep"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        '
        'DataGridViewTextBoxColumn30
        '
        Me.DataGridViewTextBoxColumn30.DataPropertyName = "gambariso"
        Me.DataGridViewTextBoxColumn30.HeaderText = "gambariso"
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.ReadOnly = True
        '
        'DataGridViewTextBoxColumn31
        '
        Me.DataGridViewTextBoxColumn31.DataPropertyName = "panjang"
        Me.DataGridViewTextBoxColumn31.HeaderText = "panjang"
        Me.DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31"
        Me.DataGridViewTextBoxColumn31.ReadOnly = True
        '
        'DataGridViewTextBoxColumn32
        '
        Me.DataGridViewTextBoxColumn32.DataPropertyName = "lebar"
        Me.DataGridViewTextBoxColumn32.HeaderText = "lebar"
        Me.DataGridViewTextBoxColumn32.Name = "DataGridViewTextBoxColumn32"
        Me.DataGridViewTextBoxColumn32.ReadOnly = True
        '
        'DataGridViewTextBoxColumn33
        '
        Me.DataGridViewTextBoxColumn33.DataPropertyName = "tinggi"
        Me.DataGridViewTextBoxColumn33.HeaderText = "tinggi"
        Me.DataGridViewTextBoxColumn33.Name = "DataGridViewTextBoxColumn33"
        Me.DataGridViewTextBoxColumn33.ReadOnly = True
        '
        'DataGridViewTextBoxColumn34
        '
        Me.DataGridViewTextBoxColumn34.DataPropertyName = "diameter_cm"
        Me.DataGridViewTextBoxColumn34.HeaderText = "diameter_cm"
        Me.DataGridViewTextBoxColumn34.Name = "DataGridViewTextBoxColumn34"
        Me.DataGridViewTextBoxColumn34.ReadOnly = True
        '
        'DataGridViewTextBoxColumn35
        '
        Me.DataGridViewTextBoxColumn35.DataPropertyName = "diameter_inch"
        Me.DataGridViewTextBoxColumn35.HeaderText = "diameter_inch"
        Me.DataGridViewTextBoxColumn35.Name = "DataGridViewTextBoxColumn35"
        Me.DataGridViewTextBoxColumn35.ReadOnly = True
        '
        'DataGridViewTextBoxColumn36
        '
        Me.DataGridViewTextBoxColumn36.DataPropertyName = "jenis_roda"
        Me.DataGridViewTextBoxColumn36.HeaderText = "jenis_roda"
        Me.DataGridViewTextBoxColumn36.Name = "DataGridViewTextBoxColumn36"
        Me.DataGridViewTextBoxColumn36.ReadOnly = True
        '
        'DataGridViewTextBoxColumn37
        '
        Me.DataGridViewTextBoxColumn37.DataPropertyName = "level_stok"
        Me.DataGridViewTextBoxColumn37.HeaderText = "level_stok"
        Me.DataGridViewTextBoxColumn37.Name = "DataGridViewTextBoxColumn37"
        Me.DataGridViewTextBoxColumn37.ReadOnly = True
        '
        'DataGridViewTextBoxColumn38
        '
        Me.DataGridViewTextBoxColumn38.DataPropertyName = "kapasitas"
        Me.DataGridViewTextBoxColumn38.HeaderText = "kapasitas"
        Me.DataGridViewTextBoxColumn38.Name = "DataGridViewTextBoxColumn38"
        Me.DataGridViewTextBoxColumn38.ReadOnly = True
        '
        'DataGridViewTextBoxColumn39
        '
        Me.DataGridViewTextBoxColumn39.DataPropertyName = "kebutuhan"
        Me.DataGridViewTextBoxColumn39.HeaderText = "kebutuhan"
        Me.DataGridViewTextBoxColumn39.Name = "DataGridViewTextBoxColumn39"
        Me.DataGridViewTextBoxColumn39.ReadOnly = True
        '
        'DataGridViewTextBoxColumn40
        '
        Me.DataGridViewTextBoxColumn40.DataPropertyName = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn40.HeaderText = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn40.Name = "DataGridViewTextBoxColumn40"
        Me.DataGridViewTextBoxColumn40.ReadOnly = True
        '
        'DataGridViewTextBoxColumn41
        '
        Me.DataGridViewTextBoxColumn41.DataPropertyName = "selisih"
        Me.DataGridViewTextBoxColumn41.HeaderText = "selisih"
        Me.DataGridViewTextBoxColumn41.Name = "DataGridViewTextBoxColumn41"
        Me.DataGridViewTextBoxColumn41.ReadOnly = True
        '
        'DataGridViewTextBoxColumn44
        '
        Me.DataGridViewTextBoxColumn44.DataPropertyName = "drawing_number"
        Me.DataGridViewTextBoxColumn44.HeaderText = "drawing_number"
        Me.DataGridViewTextBoxColumn44.Name = "DataGridViewTextBoxColumn44"
        Me.DataGridViewTextBoxColumn44.ReadOnly = True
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
        Me.ComboBox1.Location = New System.Drawing.Point(533, 48)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(122, 21)
        Me.ComboBox1.TabIndex = 43
        '
        'NamaComboBox
        '
        Me.NamaComboBox.DataSource = Me.KatKeretaTBBindingSource
        Me.NamaComboBox.DisplayMember = "nama"
        Me.NamaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NamaComboBox.DropDownWidth = 676
        Me.NamaComboBox.FormattingEnabled = True
        Me.NamaComboBox.Location = New System.Drawing.Point(104, 48)
        Me.NamaComboBox.Name = "NamaComboBox"
        Me.NamaComboBox.Size = New System.Drawing.Size(423, 21)
        Me.NamaComboBox.TabIndex = 45
        Me.NamaComboBox.ValueMember = "nama"
        '
        'AuditidTextBox
        '
        Me.AuditidTextBox.Location = New System.Drawing.Point(104, 75)
        Me.AuditidTextBox.Name = "AuditidTextBox"
        Me.AuditidTextBox.ReadOnly = True
        Me.AuditidTextBox.Size = New System.Drawing.Size(650, 20)
        Me.AuditidTextBox.TabIndex = 3
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Location = New System.Drawing.Point(661, 50)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(93, 17)
        Me.CheckBox1.TabIndex = 46
        Me.CheckBox1.Text = "Tampil Semua"
        Me.CheckBox1.UseVisualStyleBackColor = True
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
        'KeretaTBTableAdapter
        '
        Me.KeretaTBTableAdapter.ClearBeforeFill = True
        '
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'SelesaiButton
        '
        Me.SelesaiButton.Location = New System.Drawing.Point(27, 454)
        Me.SelesaiButton.Name = "SelesaiButton"
        Me.SelesaiButton.Size = New System.Drawing.Size(75, 23)
        Me.SelesaiButton.TabIndex = 47
        Me.SelesaiButton.Text = "Selesai"
        Me.SelesaiButton.UseVisualStyleBackColor = True
        '
        'BatalButton
        '
        Me.BatalButton.Location = New System.Drawing.Point(679, 425)
        Me.BatalButton.Name = "BatalButton"
        Me.BatalButton.Size = New System.Drawing.Size(75, 23)
        Me.BatalButton.TabIndex = 48
        Me.BatalButton.Text = "Batal"
        Me.BatalButton.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(754, 480)
        Me.Label4.TabIndex = 49
        Me.Label4.Text = "Kereta Tidak Ditemukan!!"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(778, 498)
        Me.Panel1.TabIndex = 50
        '
        'InputAudit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(778, 498)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.BatalButton)
        Me.Controls.Add(Me.SelesaiButton)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.NamaComboBox)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.KatKeretaTBDataGridView)
        Me.Controls.Add(Me.KeretaTBDataGridView)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.RadioButton2)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(Me.TambahButton)
        Me.Controls.Add(Me.JudgementTBDataGridView)
        Me.Controls.Add(AuditidLabel)
        Me.Controls.Add(Me.AuditidTextBox)
        Me.Controls.Add(KeretaidLabel)
        Me.Controls.Add(Me.AuditDetTBDataGridView)
        Me.Controls.Add(Me.AuditTBDataGridView)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputAudit"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input Audit"
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents AuditTBBindingSource As BindingSource
    Friend WithEvents AuditTBTableAdapter As AMADBDataSetTableAdapters.AuditTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents AuditDetTBTableAdapter As AMADBDataSetTableAdapters.AuditDetTBTableAdapter
    Friend WithEvents AuditTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents AuditDetTBBindingSource As BindingSource
    Friend WithEvents AuditDetTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents JudgementTBTableAdapter As AMADBDataSetTableAdapters.JudgementTBTableAdapter
    Friend WithEvents JudgementTBBindingSource As BindingSource
    Friend WithEvents JudgementTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents TambahButton As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents KeretaTBBindingSource As BindingSource
    Friend WithEvents KeretaTBTableAdapter As AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Friend WithEvents KeretaTBDataGridView As DataGridView
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents KatKeretaTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn45 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn31 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn32 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn33 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn34 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn35 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn36 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn37 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn38 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn39 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn40 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn41 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn42 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn43 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn44 As DataGridViewTextBoxColumn
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents NamaComboBox As ComboBox
    Friend WithEvents AuditidTextBox As TextBox
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents last_audit As DataGridViewTextBoxColumn
    Friend WithEvents last_maintenance As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents SelesaiButton As Button
    Friend WithEvents BatalButton As Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents jaudit As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents katkeretaid As DataGridViewTextBoxColumn
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewCheckBoxColumn
    Friend WithEvents grade As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents findings As DataGridViewTextBoxColumn
    Friend WithEvents countermeasure As DataGridViewTextBoxColumn
End Class
