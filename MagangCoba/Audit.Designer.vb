<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Audit
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.AuditTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.AuditTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PeriodeNumericUpDown = New System.Windows.Forms.NumericUpDown()
        Me.FilterComboBox = New System.Windows.Forms.ComboBox()
        Me.CariButton = New System.Windows.Forms.Button()
        Me.PeriodeComboBox = New System.Windows.Forms.ComboBox()
        Me.FilterTextBox = New System.Windows.Forms.TextBox()
        Me.ListComboBox = New System.Windows.Forms.ComboBox()
        Me.Filter1DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Filter2DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.UserTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UserTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label4 = New System.Windows.Forms.Label()
        Me.AuditTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.UserTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.UserTBTableAdapter()
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.namaseksi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jaudit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.detail = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.katkeretaid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PeriodeNumericUpDown, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1373, 53)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Audit"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(12, 66)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 57)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Tambah"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'AuditTBDataGridView
        '
        Me.AuditTBDataGridView.AllowUserToAddRows = False
        Me.AuditTBDataGridView.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.AuditTBDataGridView.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.AuditTBDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AuditTBDataGridView.AutoGenerateColumns = False
        Me.AuditTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.AuditTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.namaseksi, Me.jaudit, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.detail, Me.katkeretaid})
        Me.AuditTBDataGridView.DataSource = Me.AuditTBBindingSource
        Me.AuditTBDataGridView.Location = New System.Drawing.Point(-1, 129)
        Me.AuditTBDataGridView.Name = "AuditTBDataGridView"
        Me.AuditTBDataGridView.ReadOnly = True
        Me.AuditTBDataGridView.Size = New System.Drawing.Size(1375, 591)
        Me.AuditTBDataGridView.TabIndex = 3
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
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(815, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 20)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Filter"
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.DimGray
        Me.Panel2.Controls.Add(Me.PeriodeNumericUpDown)
        Me.Panel2.Controls.Add(Me.FilterComboBox)
        Me.Panel2.Controls.Add(Me.CariButton)
        Me.Panel2.Controls.Add(Me.PeriodeComboBox)
        Me.Panel2.Controls.Add(Me.FilterTextBox)
        Me.Panel2.Controls.Add(Me.ListComboBox)
        Me.Panel2.Controls.Add(Me.Filter1DateTimePicker)
        Me.Panel2.Controls.Add(Me.Filter2DateTimePicker)
        Me.Panel2.Location = New System.Drawing.Point(803, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(558, 58)
        Me.Panel2.TabIndex = 11
        '
        'PeriodeNumericUpDown
        '
        Me.PeriodeNumericUpDown.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PeriodeNumericUpDown.Location = New System.Drawing.Point(387, 16)
        Me.PeriodeNumericUpDown.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        Me.PeriodeNumericUpDown.Minimum = New Decimal(New Integer() {1970, 0, 0, 0})
        Me.PeriodeNumericUpDown.Name = "PeriodeNumericUpDown"
        Me.PeriodeNumericUpDown.Size = New System.Drawing.Size(70, 26)
        Me.PeriodeNumericUpDown.TabIndex = 19
        Me.PeriodeNumericUpDown.Value = New Decimal(New Integer() {1970, 0, 0, 0})
        Me.PeriodeNumericUpDown.Visible = False
        '
        'FilterComboBox
        '
        Me.FilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.FilterComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FilterComboBox.FormattingEnabled = True
        Me.FilterComboBox.Items.AddRange(New Object() {"ID Audit", "Jenis Audit", "ID Material Handling", "Nama Material Handling", "Periode Audit", "Tanggal Audit", "Penanggungjawab"})
        Me.FilterComboBox.Location = New System.Drawing.Point(10, 15)
        Me.FilterComboBox.Name = "FilterComboBox"
        Me.FilterComboBox.Size = New System.Drawing.Size(207, 28)
        Me.FilterComboBox.TabIndex = 6
        '
        'CariButton
        '
        Me.CariButton.BackColor = System.Drawing.SystemColors.Control
        Me.CariButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CariButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CariButton.Location = New System.Drawing.Point(463, 15)
        Me.CariButton.Name = "CariButton"
        Me.CariButton.Size = New System.Drawing.Size(86, 28)
        Me.CariButton.TabIndex = 4
        Me.CariButton.Text = "Tampilkan"
        Me.CariButton.UseVisualStyleBackColor = False
        '
        'PeriodeComboBox
        '
        Me.PeriodeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.PeriodeComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PeriodeComboBox.FormattingEnabled = True
        Me.PeriodeComboBox.Items.AddRange(New Object() {"Periode 1", "Periode 2", "Periode 3"})
        Me.PeriodeComboBox.Location = New System.Drawing.Point(223, 15)
        Me.PeriodeComboBox.Name = "PeriodeComboBox"
        Me.PeriodeComboBox.Size = New System.Drawing.Size(158, 28)
        Me.PeriodeComboBox.TabIndex = 17
        Me.PeriodeComboBox.Visible = False
        '
        'FilterTextBox
        '
        Me.FilterTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.FilterTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FilterTextBox.Location = New System.Drawing.Point(223, 15)
        Me.FilterTextBox.Name = "FilterTextBox"
        Me.FilterTextBox.Size = New System.Drawing.Size(234, 26)
        Me.FilterTextBox.TabIndex = 5
        Me.FilterTextBox.Visible = False
        '
        'ListComboBox
        '
        Me.ListComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ListComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ListComboBox.DropDownWidth = 400
        Me.ListComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ListComboBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListComboBox.FormattingEnabled = True
        Me.ListComboBox.Location = New System.Drawing.Point(223, 15)
        Me.ListComboBox.Name = "ListComboBox"
        Me.ListComboBox.Size = New System.Drawing.Size(234, 28)
        Me.ListComboBox.TabIndex = 7
        Me.ListComboBox.Visible = False
        '
        'Filter1DateTimePicker
        '
        Me.Filter1DateTimePicker.CustomFormat = "dd MMM yy"
        Me.Filter1DateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Filter1DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Filter1DateTimePicker.Location = New System.Drawing.Point(223, 17)
        Me.Filter1DateTimePicker.Name = "Filter1DateTimePicker"
        Me.Filter1DateTimePicker.Size = New System.Drawing.Size(114, 26)
        Me.Filter1DateTimePicker.TabIndex = 13
        Me.Filter1DateTimePicker.Visible = False
        '
        'Filter2DateTimePicker
        '
        Me.Filter2DateTimePicker.CustomFormat = "dd MMM yy"
        Me.Filter2DateTimePicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Filter2DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Filter2DateTimePicker.Location = New System.Drawing.Point(343, 17)
        Me.Filter2DateTimePicker.Name = "Filter2DateTimePicker"
        Me.Filter2DateTimePicker.Size = New System.Drawing.Size(114, 26)
        Me.Filter2DateTimePicker.TabIndex = 14
        Me.Filter2DateTimePicker.Visible = False
        '
        'UserTBDataGridView
        '
        Me.UserTBDataGridView.AllowUserToAddRows = False
        Me.UserTBDataGridView.AllowUserToDeleteRows = False
        Me.UserTBDataGridView.AutoGenerateColumns = False
        Me.UserTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.UserTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.UserTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn13})
        Me.UserTBDataGridView.DataSource = Me.UserTBBindingSource
        Me.UserTBDataGridView.Location = New System.Drawing.Point(686, 414)
        Me.UserTBDataGridView.Name = "UserTBDataGridView"
        Me.UserTBDataGridView.ReadOnly = True
        Me.UserTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.UserTBDataGridView.TabIndex = 16
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn13.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'UserTBBindingSource
        '
        Me.UserTBBindingSource.DataMember = "UserTB"
        Me.UserTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KatKeretaTBDataGridView
        '
        Me.KatKeretaTBDataGridView.AllowUserToAddRows = False
        Me.KatKeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KatKeretaTBDataGridView.AutoGenerateColumns = False
        Me.KatKeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KatKeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn11})
        Me.KatKeretaTBDataGridView.DataSource = Me.KatKeretaTBBindingSource
        Me.KatKeretaTBDataGridView.Location = New System.Drawing.Point(702, 414)
        Me.KatKeretaTBDataGridView.Name = "KatKeretaTBDataGridView"
        Me.KatKeretaTBDataGridView.ReadOnly = True
        Me.KatKeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KatKeretaTBDataGridView.TabIndex = 18
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn11.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        '
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(1024, 106)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(337, 20)
        Me.Label4.TabIndex = 20
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'AuditTBTableAdapter
        '
        Me.AuditTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Me.AuditTBTableAdapter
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
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'UserTBTableAdapter
        '
        Me.UserTBTableAdapter.ClearBeforeFill = True
        '
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "auditid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "Audit ID"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'namaseksi
        '
        Me.namaseksi.DataPropertyName = "namaseksi"
        Me.namaseksi.HeaderText = "Seksi"
        Me.namaseksi.Name = "namaseksi"
        Me.namaseksi.ReadOnly = True
        '
        'jaudit
        '
        Me.jaudit.DataPropertyName = "jaudit"
        Me.jaudit.HeaderText = "Jenis Audit"
        Me.jaudit.Name = "jaudit"
        Me.jaudit.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Kereta ID"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Nama Kereta"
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
        Me.DataGridViewTextBoxColumn7.HeaderText = "User ID"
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
        'detail
        '
        Me.detail.HeaderText = "Detail"
        Me.detail.Name = "detail"
        Me.detail.ReadOnly = True
        Me.detail.Text = "Detail"
        Me.detail.UseColumnTextForButtonValue = True
        '
        'katkeretaid
        '
        Me.katkeretaid.DataPropertyName = "katkeretaid"
        Me.katkeretaid.HeaderText = "katkeretaid"
        Me.katkeretaid.Name = "katkeretaid"
        Me.katkeretaid.ReadOnly = True
        Me.katkeretaid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.katkeretaid.Visible = False
        '
        'Audit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1373, 720)
        Me.Controls.Add(Me.AuditTBDataGridView)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.KatKeretaTBDataGridView)
        Me.Controls.Add(Me.UserTBDataGridView)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Audit"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Audit"
        CType(Me.AuditTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PeriodeNumericUpDown, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents AuditTBBindingSource As BindingSource
    Friend WithEvents AuditTBTableAdapter As AMADBDataSetTableAdapters.AuditTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents AuditTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents FilterTextBox As TextBox
    Friend WithEvents FilterComboBox As ComboBox
    Friend WithEvents CariButton As Button
    Friend WithEvents ListComboBox As ComboBox
    Friend WithEvents Filter1DateTimePicker As DateTimePicker
    Friend WithEvents Filter2DateTimePicker As DateTimePicker
    Friend WithEvents UserTBBindingSource As BindingSource
    Friend WithEvents UserTBTableAdapter As AMADBDataSetTableAdapters.UserTBTableAdapter
    Friend WithEvents UserTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents PeriodeComboBox As ComboBox
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents KatKeretaTBDataGridView As DataGridView
    Friend WithEvents PeriodeNumericUpDown As NumericUpDown
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents Label4 As Label
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents namaseksi As DataGridViewTextBoxColumn
    Friend WithEvents jaudit As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents detail As DataGridViewButtonColumn
    Friend WithEvents katkeretaid As DataGridViewTextBoxColumn
End Class
