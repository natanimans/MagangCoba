<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InputUser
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
        Dim UseridLabel As System.Windows.Forms.Label
        Dim NamapanggilLabel As System.Windows.Forms.Label
        Dim NamalengkapLabel As System.Windows.Forms.Label
        Dim PosisiLabel As System.Windows.Forms.Label
        Dim PasswordLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.UserTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.UserTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.UseridTextBox = New System.Windows.Forms.TextBox()
        Me.NamapanggilTextBox = New System.Windows.Forms.TextBox()
        Me.NamalengkapTextBox = New System.Windows.Forms.TextBox()
        Me.PasswordTextBox = New System.Windows.Forms.TextBox()
        Me.UserTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TambahButton = New System.Windows.Forms.Button()
        Me.BatalButton = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        UseridLabel = New System.Windows.Forms.Label()
        NamapanggilLabel = New System.Windows.Forms.Label()
        NamalengkapLabel = New System.Windows.Forms.Label()
        PosisiLabel = New System.Windows.Forms.Label()
        PasswordLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UseridLabel
        '
        UseridLabel.AutoSize = True
        UseridLabel.Location = New System.Drawing.Point(23, 24)
        UseridLabel.Name = "UseridLabel"
        UseridLabel.Size = New System.Drawing.Size(49, 13)
        UseridLabel.TabIndex = 1
        UseridLabel.Text = "ID User :"
        '
        'NamapanggilLabel
        '
        NamapanggilLabel.AutoSize = True
        NamapanggilLabel.Location = New System.Drawing.Point(23, 50)
        NamapanggilLabel.Name = "NamapanggilLabel"
        NamapanggilLabel.Size = New System.Drawing.Size(79, 13)
        NamapanggilLabel.TabIndex = 3
        NamapanggilLabel.Text = "Nama Panggil :"
        '
        'NamalengkapLabel
        '
        NamalengkapLabel.AutoSize = True
        NamalengkapLabel.Location = New System.Drawing.Point(23, 76)
        NamalengkapLabel.Name = "NamalengkapLabel"
        NamalengkapLabel.Size = New System.Drawing.Size(86, 13)
        NamalengkapLabel.TabIndex = 5
        NamalengkapLabel.Text = "Nama Lengkap :"
        '
        'PosisiLabel
        '
        PosisiLabel.AutoSize = True
        PosisiLabel.Location = New System.Drawing.Point(23, 102)
        PosisiLabel.Name = "PosisiLabel"
        PosisiLabel.Size = New System.Drawing.Size(40, 13)
        PosisiLabel.TabIndex = 7
        PosisiLabel.Text = "Posisi :"
        '
        'PasswordLabel
        '
        PasswordLabel.AutoSize = True
        PasswordLabel.Location = New System.Drawing.Point(23, 128)
        PasswordLabel.Name = "PasswordLabel"
        PasswordLabel.Size = New System.Drawing.Size(59, 13)
        PasswordLabel.TabIndex = 9
        PasswordLabel.Text = "Password :"
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UserTBBindingSource
        '
        Me.UserTBBindingSource.DataMember = "UserTB"
        Me.UserTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'UserTBTableAdapter
        '
        Me.UserTBTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Me.UserTBTableAdapter
        '
        'UseridTextBox
        '
        Me.UseridTextBox.Location = New System.Drawing.Point(115, 21)
        Me.UseridTextBox.Name = "UseridTextBox"
        Me.UseridTextBox.ReadOnly = True
        Me.UseridTextBox.Size = New System.Drawing.Size(298, 20)
        Me.UseridTextBox.TabIndex = 2
        '
        'NamapanggilTextBox
        '
        Me.NamapanggilTextBox.Location = New System.Drawing.Point(115, 47)
        Me.NamapanggilTextBox.Name = "NamapanggilTextBox"
        Me.NamapanggilTextBox.Size = New System.Drawing.Size(298, 20)
        Me.NamapanggilTextBox.TabIndex = 4
        '
        'NamalengkapTextBox
        '
        Me.NamalengkapTextBox.Location = New System.Drawing.Point(115, 73)
        Me.NamalengkapTextBox.Name = "NamalengkapTextBox"
        Me.NamalengkapTextBox.Size = New System.Drawing.Size(298, 20)
        Me.NamalengkapTextBox.TabIndex = 6
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.Location = New System.Drawing.Point(115, 125)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Size = New System.Drawing.Size(298, 20)
        Me.PasswordTextBox.TabIndex = 10
        '
        'UserTBDataGridView
        '
        Me.UserTBDataGridView.AllowUserToAddRows = False
        Me.UserTBDataGridView.AllowUserToDeleteRows = False
        Me.UserTBDataGridView.AutoGenerateColumns = False
        Me.UserTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.UserTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn5})
        Me.UserTBDataGridView.DataSource = Me.UserTBBindingSource
        Me.UserTBDataGridView.Location = New System.Drawing.Point(135, 171)
        Me.UserTBDataGridView.Name = "UserTBDataGridView"
        Me.UserTBDataGridView.ReadOnly = True
        Me.UserTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.UserTBDataGridView.TabIndex = 10
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "userid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "userid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "namapanggil"
        Me.DataGridViewTextBoxColumn2.HeaderText = "namapanggil"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "namalengkap"
        Me.DataGridViewTextBoxColumn3.HeaderText = "namalengkap"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "password"
        Me.DataGridViewTextBoxColumn5.HeaderText = "password"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'TambahButton
        '
        Me.TambahButton.Location = New System.Drawing.Point(115, 171)
        Me.TambahButton.Name = "TambahButton"
        Me.TambahButton.Size = New System.Drawing.Size(75, 23)
        Me.TambahButton.TabIndex = 11
        Me.TambahButton.Text = "Tambah"
        Me.TambahButton.UseVisualStyleBackColor = True
        '
        'BatalButton
        '
        Me.BatalButton.Location = New System.Drawing.Point(246, 171)
        Me.BatalButton.Name = "BatalButton"
        Me.BatalButton.Size = New System.Drawing.Size(75, 23)
        Me.BatalButton.TabIndex = 12
        Me.BatalButton.Text = "Batal"
        Me.BatalButton.UseVisualStyleBackColor = True
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Section Head", "Foreman", "PIC Material Handling"})
        Me.ComboBox1.Location = New System.Drawing.Point(115, 99)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(178, 21)
        Me.ComboBox1.TabIndex = 13
        '
        'ComboBox2
        '
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Items.AddRange(New Object() {"P4PC1", "P4PC2", "P4PC3", "P4PC4", "P4PC5"})
        Me.ComboBox2.Location = New System.Drawing.Point(299, 99)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(114, 21)
        Me.ComboBox2.TabIndex = 14
        '
        'InputUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(458, 212)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.BatalButton)
        Me.Controls.Add(Me.TambahButton)
        Me.Controls.Add(Me.UserTBDataGridView)
        Me.Controls.Add(UseridLabel)
        Me.Controls.Add(Me.UseridTextBox)
        Me.Controls.Add(NamapanggilLabel)
        Me.Controls.Add(Me.NamapanggilTextBox)
        Me.Controls.Add(NamalengkapLabel)
        Me.Controls.Add(Me.NamalengkapTextBox)
        Me.Controls.Add(PosisiLabel)
        Me.Controls.Add(PasswordLabel)
        Me.Controls.Add(Me.PasswordTextBox)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputUser"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tambah User"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents UserTBBindingSource As BindingSource
    Friend WithEvents UserTBTableAdapter As AMADBDataSetTableAdapters.UserTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UseridTextBox As TextBox
    Friend WithEvents NamapanggilTextBox As TextBox
    Friend WithEvents NamalengkapTextBox As TextBox
    Friend WithEvents PasswordTextBox As TextBox
    Friend WithEvents UserTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents TambahButton As Button
    Friend WithEvents BatalButton As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
End Class
