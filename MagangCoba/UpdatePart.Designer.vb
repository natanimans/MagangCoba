<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpdatePart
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
        Dim ToolsidLabel As System.Windows.Forms.Label
        Dim NamaLabel As System.Windows.Forms.Label
        Dim GambarLabel As System.Windows.Forms.Label
        Dim StokLabel As System.Windows.Forms.Label
        Dim SatuanLabel As System.Windows.Forms.Label
        Dim MinstokLabel As System.Windows.Forms.Label
        Dim MaxstokLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.ToolsidTextBox = New System.Windows.Forms.TextBox()
        Me.NamaTextBox = New System.Windows.Forms.TextBox()
        Me.GambarPictureBox = New System.Windows.Forms.PictureBox()
        Me.StokTextBox = New System.Windows.Forms.TextBox()
        Me.SatuanTextBox = New System.Windows.Forms.TextBox()
        Me.MinstokTextBox = New System.Windows.Forms.TextBox()
        Me.MaxstokTextBox = New System.Windows.Forms.TextBox()
        Me.UbahGambarButton = New System.Windows.Forms.Button()
        Me.TutupButton = New System.Windows.Forms.Button()
        Me.SelesaiButton = New System.Windows.Forms.Button()
        ToolsidLabel = New System.Windows.Forms.Label()
        NamaLabel = New System.Windows.Forms.Label()
        GambarLabel = New System.Windows.Forms.Label()
        StokLabel = New System.Windows.Forms.Label()
        SatuanLabel = New System.Windows.Forms.Label()
        MinstokLabel = New System.Windows.Forms.Label()
        MaxstokLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolsidLabel
        '
        ToolsidLabel.AutoSize = True
        ToolsidLabel.Location = New System.Drawing.Point(23, 25)
        ToolsidLabel.Name = "ToolsidLabel"
        ToolsidLabel.Size = New System.Drawing.Size(106, 13)
        ToolsidLabel.TabIndex = 1
        ToolsidLabel.Text = "Tools Equipment ID :"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Location = New System.Drawing.Point(23, 51)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(41, 13)
        NamaLabel.TabIndex = 3
        NamaLabel.Text = "Nama :"
        '
        'GambarLabel
        '
        GambarLabel.AutoSize = True
        GambarLabel.Location = New System.Drawing.Point(23, 74)
        GambarLabel.Name = "GambarLabel"
        GambarLabel.Size = New System.Drawing.Size(47, 13)
        GambarLabel.TabIndex = 5
        GambarLabel.Text = "Gambar:"
        '
        'StokLabel
        '
        StokLabel.AutoSize = True
        StokLabel.Location = New System.Drawing.Point(23, 225)
        StokLabel.Name = "StokLabel"
        StokLabel.Size = New System.Drawing.Size(35, 13)
        StokLabel.TabIndex = 7
        StokLabel.Text = "Stok :"
        '
        'SatuanLabel
        '
        SatuanLabel.AutoSize = True
        SatuanLabel.Location = New System.Drawing.Point(23, 251)
        SatuanLabel.Name = "SatuanLabel"
        SatuanLabel.Size = New System.Drawing.Size(47, 13)
        SatuanLabel.TabIndex = 9
        SatuanLabel.Text = "Satuan :"
        '
        'MinstokLabel
        '
        MinstokLabel.AutoSize = True
        MinstokLabel.Location = New System.Drawing.Point(23, 277)
        MinstokLabel.Name = "MinstokLabel"
        MinstokLabel.Size = New System.Drawing.Size(73, 13)
        MinstokLabel.TabIndex = 11
        MinstokLabel.Text = "Minimal Stok :"
        '
        'MaxstokLabel
        '
        MaxstokLabel.AutoSize = True
        MaxstokLabel.Location = New System.Drawing.Point(23, 303)
        MaxstokLabel.Name = "MaxstokLabel"
        MaxstokLabel.Size = New System.Drawing.Size(76, 13)
        MaxstokLabel.TabIndex = 13
        MaxstokLabel.Text = "Maximal Stok :"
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
        Me.TableAdapterManager.JudgementTBTableAdapter = Nothing
        Me.TableAdapterManager.KatKeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.KeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Nothing
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Me.ToolsTBTableAdapter
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'ToolsidTextBox
        '
        Me.ToolsidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "toolsid", True))
        Me.ToolsidTextBox.Location = New System.Drawing.Point(135, 22)
        Me.ToolsidTextBox.Name = "ToolsidTextBox"
        Me.ToolsidTextBox.ReadOnly = True
        Me.ToolsidTextBox.Size = New System.Drawing.Size(166, 20)
        Me.ToolsidTextBox.TabIndex = 2
        '
        'NamaTextBox
        '
        Me.NamaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "nama", True))
        Me.NamaTextBox.Location = New System.Drawing.Point(135, 48)
        Me.NamaTextBox.Name = "NamaTextBox"
        Me.NamaTextBox.Size = New System.Drawing.Size(166, 20)
        Me.NamaTextBox.TabIndex = 4
        '
        'GambarPictureBox
        '
        Me.GambarPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.ToolsTBBindingSource, "gambar", True))
        Me.GambarPictureBox.Location = New System.Drawing.Point(135, 74)
        Me.GambarPictureBox.Name = "GambarPictureBox"
        Me.GambarPictureBox.Size = New System.Drawing.Size(166, 112)
        Me.GambarPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarPictureBox.TabIndex = 6
        Me.GambarPictureBox.TabStop = False
        '
        'StokTextBox
        '
        Me.StokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "stok", True))
        Me.StokTextBox.Location = New System.Drawing.Point(135, 222)
        Me.StokTextBox.Name = "StokTextBox"
        Me.StokTextBox.ReadOnly = True
        Me.StokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.StokTextBox.TabIndex = 8
        '
        'SatuanTextBox
        '
        Me.SatuanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "satuan", True))
        Me.SatuanTextBox.Location = New System.Drawing.Point(135, 248)
        Me.SatuanTextBox.Name = "SatuanTextBox"
        Me.SatuanTextBox.Size = New System.Drawing.Size(166, 20)
        Me.SatuanTextBox.TabIndex = 10
        '
        'MinstokTextBox
        '
        Me.MinstokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "minstok", True))
        Me.MinstokTextBox.Location = New System.Drawing.Point(135, 274)
        Me.MinstokTextBox.Name = "MinstokTextBox"
        Me.MinstokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.MinstokTextBox.TabIndex = 12
        '
        'MaxstokTextBox
        '
        Me.MaxstokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ToolsTBBindingSource, "maxstok", True))
        Me.MaxstokTextBox.Location = New System.Drawing.Point(135, 300)
        Me.MaxstokTextBox.Name = "MaxstokTextBox"
        Me.MaxstokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.MaxstokTextBox.TabIndex = 14
        '
        'UbahGambarButton
        '
        Me.UbahGambarButton.Location = New System.Drawing.Point(135, 193)
        Me.UbahGambarButton.Name = "UbahGambarButton"
        Me.UbahGambarButton.Size = New System.Drawing.Size(166, 23)
        Me.UbahGambarButton.TabIndex = 15
        Me.UbahGambarButton.Text = "Ubah Gambar"
        Me.UbahGambarButton.UseVisualStyleBackColor = True
        '
        'TutupButton
        '
        Me.TutupButton.Location = New System.Drawing.Point(216, 368)
        Me.TutupButton.Name = "TutupButton"
        Me.TutupButton.Size = New System.Drawing.Size(75, 23)
        Me.TutupButton.TabIndex = 18
        Me.TutupButton.Text = "Tutup"
        Me.TutupButton.UseVisualStyleBackColor = True
        '
        'SelesaiButton
        '
        Me.SelesaiButton.Location = New System.Drawing.Point(36, 368)
        Me.SelesaiButton.Name = "SelesaiButton"
        Me.SelesaiButton.Size = New System.Drawing.Size(75, 23)
        Me.SelesaiButton.TabIndex = 16
        Me.SelesaiButton.Text = "Selesai"
        Me.SelesaiButton.UseVisualStyleBackColor = True
        '
        'UpdatePart
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 446)
        Me.Controls.Add(Me.TutupButton)
        Me.Controls.Add(Me.SelesaiButton)
        Me.Controls.Add(Me.UbahGambarButton)
        Me.Controls.Add(ToolsidLabel)
        Me.Controls.Add(Me.ToolsidTextBox)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaTextBox)
        Me.Controls.Add(GambarLabel)
        Me.Controls.Add(StokLabel)
        Me.Controls.Add(Me.StokTextBox)
        Me.Controls.Add(SatuanLabel)
        Me.Controls.Add(Me.SatuanTextBox)
        Me.Controls.Add(MinstokLabel)
        Me.Controls.Add(Me.MinstokTextBox)
        Me.Controls.Add(MaxstokLabel)
        Me.Controls.Add(Me.MaxstokTextBox)
        Me.Controls.Add(Me.GambarPictureBox)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UpdatePart"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Update Tools Equipment"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ToolsidTextBox As TextBox
    Friend WithEvents NamaTextBox As TextBox
    Friend WithEvents GambarPictureBox As PictureBox
    Friend WithEvents StokTextBox As TextBox
    Friend WithEvents SatuanTextBox As TextBox
    Friend WithEvents MinstokTextBox As TextBox
    Friend WithEvents MaxstokTextBox As TextBox
    Friend WithEvents UbahGambarButton As Button
    Friend WithEvents TutupButton As Button
    Friend WithEvents SelesaiButton As Button
End Class
