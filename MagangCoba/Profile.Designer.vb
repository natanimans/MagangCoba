<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Profile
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
        Dim StatusLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.UseridTextBox = New System.Windows.Forms.TextBox()
        Me.UserTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.NamapanggilTextBox = New System.Windows.Forms.TextBox()
        Me.NamalengkapTextBox = New System.Windows.Forms.TextBox()
        Me.PosisiTextBox = New System.Windows.Forms.TextBox()
        Me.UbahButton = New System.Windows.Forms.Button()
        Me.KeluarButton = New System.Windows.Forms.Button()
        Me.UserTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.UserTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.StatusRadioButton = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.NamaseksiTextBox = New System.Windows.Forms.TextBox()
        UseridLabel = New System.Windows.Forms.Label()
        NamapanggilLabel = New System.Windows.Forms.Label()
        NamalengkapLabel = New System.Windows.Forms.Label()
        PosisiLabel = New System.Windows.Forms.Label()
        StatusLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UseridLabel
        '
        UseridLabel.AutoSize = True
        UseridLabel.Location = New System.Drawing.Point(24, 26)
        UseridLabel.Name = "UseridLabel"
        UseridLabel.Size = New System.Drawing.Size(49, 13)
        UseridLabel.TabIndex = 1
        UseridLabel.Text = "ID User :"
        '
        'NamapanggilLabel
        '
        NamapanggilLabel.AutoSize = True
        NamapanggilLabel.Location = New System.Drawing.Point(24, 52)
        NamapanggilLabel.Name = "NamapanggilLabel"
        NamapanggilLabel.Size = New System.Drawing.Size(79, 13)
        NamapanggilLabel.TabIndex = 3
        NamapanggilLabel.Text = "Nama Panggil :"
        '
        'NamalengkapLabel
        '
        NamalengkapLabel.AutoSize = True
        NamalengkapLabel.Location = New System.Drawing.Point(24, 78)
        NamalengkapLabel.Name = "NamalengkapLabel"
        NamalengkapLabel.Size = New System.Drawing.Size(86, 13)
        NamalengkapLabel.TabIndex = 5
        NamalengkapLabel.Text = "Nama Lengkap :"
        '
        'PosisiLabel
        '
        PosisiLabel.AutoSize = True
        PosisiLabel.Location = New System.Drawing.Point(24, 104)
        PosisiLabel.Name = "PosisiLabel"
        PosisiLabel.Size = New System.Drawing.Size(40, 13)
        PosisiLabel.TabIndex = 7
        PosisiLabel.Text = "Posisi :"
        '
        'UseridTextBox
        '
        Me.UseridTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "userid", True))
        Me.UseridTextBox.Location = New System.Drawing.Point(116, 23)
        Me.UseridTextBox.Name = "UseridTextBox"
        Me.UseridTextBox.ReadOnly = True
        Me.UseridTextBox.Size = New System.Drawing.Size(251, 20)
        Me.UseridTextBox.TabIndex = 2
        '
        'UserTBBindingSource
        '
        Me.UserTBBindingSource.DataMember = "UserTB"
        Me.UserTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'NamapanggilTextBox
        '
        Me.NamapanggilTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namapanggil", True))
        Me.NamapanggilTextBox.Location = New System.Drawing.Point(116, 49)
        Me.NamapanggilTextBox.Name = "NamapanggilTextBox"
        Me.NamapanggilTextBox.Size = New System.Drawing.Size(251, 20)
        Me.NamapanggilTextBox.TabIndex = 4
        '
        'NamalengkapTextBox
        '
        Me.NamalengkapTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namalengkap", True))
        Me.NamalengkapTextBox.Location = New System.Drawing.Point(116, 75)
        Me.NamalengkapTextBox.Name = "NamalengkapTextBox"
        Me.NamalengkapTextBox.Size = New System.Drawing.Size(251, 20)
        Me.NamalengkapTextBox.TabIndex = 6
        '
        'PosisiTextBox
        '
        Me.PosisiTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namaposisi", True))
        Me.PosisiTextBox.Location = New System.Drawing.Point(116, 101)
        Me.PosisiTextBox.Name = "PosisiTextBox"
        Me.PosisiTextBox.ReadOnly = True
        Me.PosisiTextBox.Size = New System.Drawing.Size(251, 20)
        Me.PosisiTextBox.TabIndex = 8
        '
        'UbahButton
        '
        Me.UbahButton.Location = New System.Drawing.Point(100, 204)
        Me.UbahButton.Name = "UbahButton"
        Me.UbahButton.Size = New System.Drawing.Size(75, 23)
        Me.UbahButton.TabIndex = 11
        Me.UbahButton.Text = "Ubah"
        Me.UbahButton.UseVisualStyleBackColor = True
        '
        'KeluarButton
        '
        Me.KeluarButton.Location = New System.Drawing.Point(215, 204)
        Me.KeluarButton.Name = "KeluarButton"
        Me.KeluarButton.Size = New System.Drawing.Size(75, 23)
        Me.KeluarButton.TabIndex = 12
        Me.KeluarButton.Text = "Keluar"
        Me.KeluarButton.UseVisualStyleBackColor = True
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
        'StatusLabel
        '
        StatusLabel.AutoSize = True
        StatusLabel.Location = New System.Drawing.Point(26, 159)
        StatusLabel.Name = "StatusLabel"
        StatusLabel.Size = New System.Drawing.Size(43, 13)
        StatusLabel.TabIndex = 12
        StatusLabel.Text = "Status :"
        '
        'StatusRadioButton
        '
        Me.StatusRadioButton.Location = New System.Drawing.Point(116, 153)
        Me.StatusRadioButton.Name = "StatusRadioButton"
        Me.StatusRadioButton.Size = New System.Drawing.Size(50, 24)
        Me.StatusRadioButton.TabIndex = 13
        Me.StatusRadioButton.TabStop = True
        Me.StatusRadioButton.Text = "Aktif"
        Me.StatusRadioButton.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.Location = New System.Drawing.Point(172, 153)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(105, 24)
        Me.RadioButton1.TabIndex = 14
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Non-Aktif"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Location = New System.Drawing.Point(24, 130)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(70, 13)
        NamaseksiLabel.TabIndex = 14
        NamaseksiLabel.Text = "Nama Seksi :"
        '
        'NamaseksiTextBox
        '
        Me.NamaseksiTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namaseksi", True))
        Me.NamaseksiTextBox.Location = New System.Drawing.Point(116, 127)
        Me.NamaseksiTextBox.Name = "NamaseksiTextBox"
        Me.NamaseksiTextBox.Size = New System.Drawing.Size(251, 20)
        Me.NamaseksiTextBox.TabIndex = 15
        '
        'Profile
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(406, 256)
        Me.Controls.Add(NamaseksiLabel)
        Me.Controls.Add(Me.NamaseksiTextBox)
        Me.Controls.Add(Me.RadioButton1)
        Me.Controls.Add(StatusLabel)
        Me.Controls.Add(Me.StatusRadioButton)
        Me.Controls.Add(Me.KeluarButton)
        Me.Controls.Add(Me.UbahButton)
        Me.Controls.Add(UseridLabel)
        Me.Controls.Add(Me.UseridTextBox)
        Me.Controls.Add(NamapanggilLabel)
        Me.Controls.Add(Me.NamapanggilTextBox)
        Me.Controls.Add(NamalengkapLabel)
        Me.Controls.Add(Me.NamalengkapTextBox)
        Me.Controls.Add(PosisiLabel)
        Me.Controls.Add(Me.PosisiTextBox)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Profile"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Profile"
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents PosisiTextBox As TextBox
    Friend WithEvents UbahButton As Button
    Friend WithEvents KeluarButton As Button
    Friend WithEvents StatusRadioButton As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents NamaseksiTextBox As TextBox
End Class
