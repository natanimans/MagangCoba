<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MaintenanceHarian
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
        Dim KeretaidLabel As System.Windows.Forms.Label
        Dim NamaLabel As System.Windows.Forms.Label
        Dim NamaLabel1 As System.Windows.Forms.Label
        Dim FindingsLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.MaintenanceDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MaintenanceDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.MaintenanceDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MaintenanceTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MaintenanceTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceTBTableAdapter()
        Me.MaintenanceTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JudgementTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JudgementTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.JudgementTBTableAdapter()
        Me.JudgementTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KeretaTBTableAdapter()
        Me.KeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KeretaidComboBox = New System.Windows.Forms.ComboBox()
        Me.NamaTextBox = New System.Windows.Forms.TextBox()
        Me.NamaTextBox1 = New System.Windows.Forms.TextBox()
        Me.FindingsTextBox = New System.Windows.Forms.TextBox()
        KeretaidLabel = New System.Windows.Forms.Label()
        NamaLabel = New System.Windows.Forms.Label()
        NamaLabel1 = New System.Windows.Forms.Label()
        FindingsLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MaintenanceDetTBBindingSource
        '
        Me.MaintenanceDetTBBindingSource.DataMember = "MaintenanceDetTB"
        Me.MaintenanceDetTBBindingSource.DataSource = Me.AMADBDataSet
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
        Me.TableAdapterManager.JudgementTBTableAdapter = Me.JudgementTBTableAdapter
        Me.TableAdapterManager.KatKeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.KeretaTBTableAdapter = Me.KeretaTBTableAdapter
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Me.MaintenanceDetTBTableAdapter
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Me.MaintenanceTBTableAdapter
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'MaintenanceDetTBDataGridView
        '
        Me.MaintenanceDetTBDataGridView.AutoGenerateColumns = False
        Me.MaintenanceDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MaintenanceDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7})
        Me.MaintenanceDetTBDataGridView.DataSource = Me.MaintenanceDetTBBindingSource
        Me.MaintenanceDetTBDataGridView.Location = New System.Drawing.Point(722, 12)
        Me.MaintenanceDetTBDataGridView.Name = "MaintenanceDetTBDataGridView"
        Me.MaintenanceDetTBDataGridView.Size = New System.Drawing.Size(300, 220)
        Me.MaintenanceDetTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "maintenanceid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "maintenanceid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn2.HeaderText = "judgementid"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn3.HeaderText = "grade"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn4.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn5.HeaderText = "findings"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "countermeasure"
        Me.DataGridViewTextBoxColumn6.HeaderText = "countermeasure"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn7.HeaderText = "judge"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'MaintenanceTBBindingSource
        '
        Me.MaintenanceTBBindingSource.DataMember = "MaintenanceTB"
        Me.MaintenanceTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'MaintenanceTBTableAdapter
        '
        Me.MaintenanceTBTableAdapter.ClearBeforeFill = True
        '
        'MaintenanceTBDataGridView
        '
        Me.MaintenanceTBDataGridView.AutoGenerateColumns = False
        Me.MaintenanceTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MaintenanceTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16})
        Me.MaintenanceTBDataGridView.DataSource = Me.MaintenanceTBBindingSource
        Me.MaintenanceTBDataGridView.Location = New System.Drawing.Point(1028, 12)
        Me.MaintenanceTBDataGridView.Name = "MaintenanceTBDataGridView"
        Me.MaintenanceTBDataGridView.Size = New System.Drawing.Size(300, 220)
        Me.MaintenanceTBDataGridView.TabIndex = 1
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "maintenanceid"
        Me.DataGridViewTextBoxColumn8.HeaderText = "maintenanceid"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "periode"
        Me.DataGridViewTextBoxColumn9.HeaderText = "periode"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn10.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "tipe"
        Me.DataGridViewTextBoxColumn11.HeaderText = "tipe"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn12.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "tanggalmaintenence"
        Me.DataGridViewTextBoxColumn13.HeaderText = "tanggalmaintenence"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn14.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn15.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "hasil_judge"
        Me.DataGridViewTextBoxColumn16.HeaderText = "hasil_judge"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'JudgementTBBindingSource
        '
        Me.JudgementTBBindingSource.DataMember = "JudgementTB"
        Me.JudgementTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'JudgementTBTableAdapter
        '
        Me.JudgementTBTableAdapter.ClearBeforeFill = True
        '
        'JudgementTBDataGridView
        '
        Me.JudgementTBDataGridView.AutoGenerateColumns = False
        Me.JudgementTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.JudgementTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19})
        Me.JudgementTBDataGridView.DataSource = Me.JudgementTBBindingSource
        Me.JudgementTBDataGridView.Location = New System.Drawing.Point(1028, 464)
        Me.JudgementTBDataGridView.Name = "JudgementTBDataGridView"
        Me.JudgementTBDataGridView.Size = New System.Drawing.Size(300, 220)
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
        'KeretaTBBindingSource
        '
        Me.KeretaTBBindingSource.DataMember = "KeretaTB"
        Me.KeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KeretaTBTableAdapter
        '
        Me.KeretaTBTableAdapter.ClearBeforeFill = True
        '
        'KeretaTBDataGridView
        '
        Me.KeretaTBDataGridView.AutoGenerateColumns = False
        Me.KeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24})
        Me.KeretaTBDataGridView.DataSource = Me.KeretaTBBindingSource
        Me.KeretaTBDataGridView.Location = New System.Drawing.Point(1028, 238)
        Me.KeretaTBDataGridView.Name = "KeretaTBDataGridView"
        Me.KeretaTBDataGridView.Size = New System.Drawing.Size(300, 220)
        Me.KeretaTBDataGridView.TabIndex = 3
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn20.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn21.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn22.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "qrcode"
        Me.DataGridViewTextBoxColumn23.HeaderText = "qrcode"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "last_judgement"
        Me.DataGridViewTextBoxColumn24.HeaderText = "last_judgement"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        '
        'KeretaidLabel
        '
        KeretaidLabel.AutoSize = True
        KeretaidLabel.Location = New System.Drawing.Point(128, 114)
        KeretaidLabel.Name = "KeretaidLabel"
        KeretaidLabel.Size = New System.Drawing.Size(48, 13)
        KeretaidLabel.TabIndex = 4
        KeretaidLabel.Text = "keretaid:"
        '
        'KeretaidComboBox
        '
        Me.KeretaidComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.KeretaidComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.KeretaidComboBox.DataSource = Me.KeretaTBBindingSource
        Me.KeretaidComboBox.DisplayMember = "keretaid"
        Me.KeretaidComboBox.FormattingEnabled = True
        Me.KeretaidComboBox.Location = New System.Drawing.Point(182, 111)
        Me.KeretaidComboBox.Name = "KeretaidComboBox"
        Me.KeretaidComboBox.Size = New System.Drawing.Size(240, 21)
        Me.KeretaidComboBox.TabIndex = 5
        Me.KeretaidComboBox.ValueMember = "keretaid"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Location = New System.Drawing.Point(140, 76)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(36, 13)
        NamaLabel.TabIndex = 6
        NamaLabel.Text = "nama:"
        '
        'NamaTextBox
        '
        Me.NamaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KeretaTBBindingSource, "nama", True))
        Me.NamaTextBox.Location = New System.Drawing.Point(182, 73)
        Me.NamaTextBox.Name = "NamaTextBox"
        Me.NamaTextBox.Size = New System.Drawing.Size(100, 20)
        Me.NamaTextBox.TabIndex = 7
        '
        'NamaLabel1
        '
        NamaLabel1.AutoSize = True
        NamaLabel1.Location = New System.Drawing.Point(140, 156)
        NamaLabel1.Name = "NamaLabel1"
        NamaLabel1.Size = New System.Drawing.Size(36, 13)
        NamaLabel1.TabIndex = 8
        NamaLabel1.Text = "nama:"
        '
        'NamaTextBox1
        '
        Me.NamaTextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.JudgementTBBindingSource, "nama", True))
        Me.NamaTextBox1.Location = New System.Drawing.Point(182, 153)
        Me.NamaTextBox1.Name = "NamaTextBox1"
        Me.NamaTextBox1.Size = New System.Drawing.Size(100, 20)
        Me.NamaTextBox1.TabIndex = 9
        '
        'FindingsLabel
        '
        FindingsLabel.AutoSize = True
        FindingsLabel.Location = New System.Drawing.Point(130, 194)
        FindingsLabel.Name = "FindingsLabel"
        FindingsLabel.Size = New System.Drawing.Size(46, 13)
        FindingsLabel.TabIndex = 10
        FindingsLabel.Text = "findings:"
        '
        'FindingsTextBox
        '
        Me.FindingsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceDetTBBindingSource, "findings", True))
        Me.FindingsTextBox.Location = New System.Drawing.Point(182, 191)
        Me.FindingsTextBox.Name = "FindingsTextBox"
        Me.FindingsTextBox.Size = New System.Drawing.Size(100, 20)
        Me.FindingsTextBox.TabIndex = 11
        '
        'MaintenanceHarian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1348, 704)
        Me.Controls.Add(FindingsLabel)
        Me.Controls.Add(Me.FindingsTextBox)
        Me.Controls.Add(NamaLabel1)
        Me.Controls.Add(Me.NamaTextBox1)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaTextBox)
        Me.Controls.Add(KeretaidLabel)
        Me.Controls.Add(Me.KeretaidComboBox)
        Me.Controls.Add(Me.KeretaTBDataGridView)
        Me.Controls.Add(Me.JudgementTBDataGridView)
        Me.Controls.Add(Me.MaintenanceTBDataGridView)
        Me.Controls.Add(Me.MaintenanceDetTBDataGridView)
        Me.Name = "MaintenanceHarian"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Maintenance Harian"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JudgementTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents MaintenanceDetTBBindingSource As BindingSource
    Friend WithEvents MaintenanceDetTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents MaintenanceTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceTBTableAdapter
    Friend WithEvents MaintenanceDetTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceTBBindingSource As BindingSource
    Friend WithEvents JudgementTBTableAdapter As AMADBDataSetTableAdapters.JudgementTBTableAdapter
    Friend WithEvents MaintenanceTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents JudgementTBBindingSource As BindingSource
    Friend WithEvents KeretaTBTableAdapter As AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Friend WithEvents JudgementTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents KeretaTBBindingSource As BindingSource
    Friend WithEvents KeretaTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents KeretaidComboBox As ComboBox
    Friend WithEvents NamaTextBox As TextBox
    Friend WithEvents NamaTextBox1 As TextBox
    Friend WithEvents FindingsTextBox As TextBox
End Class
