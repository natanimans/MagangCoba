<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InputPart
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
        Me.SelesaiButton = New System.Windows.Forms.Button()
        Me.TambahBaruButton = New System.Windows.Forms.Button()
        Me.BatalButton = New System.Windows.Forms.Button()
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.ToolsidTextBox = New System.Windows.Forms.TextBox()
        Me.NamaTextBox = New System.Windows.Forms.TextBox()
        Me.StokTextBox = New System.Windows.Forms.TextBox()
        Me.SatuanTextBox = New System.Windows.Forms.TextBox()
        Me.MinstokTextBox = New System.Windows.Forms.TextBox()
        Me.MaxstokTextBox = New System.Windows.Forms.TextBox()
        Me.CariGambarButton = New System.Windows.Forms.Button()
        Me.GambarPictureBox = New System.Windows.Forms.PictureBox()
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
        ToolsidLabel.Size = New System.Drawing.Size(73, 13)
        ToolsidLabel.TabIndex = 5
        ToolsidLabel.Text = "Sparepart ID :"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Location = New System.Drawing.Point(23, 51)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(41, 13)
        NamaLabel.TabIndex = 7
        NamaLabel.Text = "Nama :"
        '
        'GambarLabel
        '
        GambarLabel.AutoSize = True
        GambarLabel.Location = New System.Drawing.Point(23, 77)
        GambarLabel.Name = "GambarLabel"
        GambarLabel.Size = New System.Drawing.Size(50, 13)
        GambarLabel.TabIndex = 9
        GambarLabel.Text = "Gambar :"
        '
        'StokLabel
        '
        StokLabel.AutoSize = True
        StokLabel.Location = New System.Drawing.Point(23, 224)
        StokLabel.Name = "StokLabel"
        StokLabel.Size = New System.Drawing.Size(35, 13)
        StokLabel.TabIndex = 11
        StokLabel.Text = "Stok :"
        '
        'SatuanLabel
        '
        SatuanLabel.AutoSize = True
        SatuanLabel.Location = New System.Drawing.Point(23, 250)
        SatuanLabel.Name = "SatuanLabel"
        SatuanLabel.Size = New System.Drawing.Size(47, 13)
        SatuanLabel.TabIndex = 13
        SatuanLabel.Text = "Satuan :"
        '
        'MinstokLabel
        '
        MinstokLabel.AutoSize = True
        MinstokLabel.Location = New System.Drawing.Point(23, 276)
        MinstokLabel.Name = "MinstokLabel"
        MinstokLabel.Size = New System.Drawing.Size(73, 13)
        MinstokLabel.TabIndex = 15
        MinstokLabel.Text = "Minimal Stok :"
        '
        'MaxstokLabel
        '
        MaxstokLabel.AutoSize = True
        MaxstokLabel.Location = New System.Drawing.Point(23, 302)
        MaxstokLabel.Name = "MaxstokLabel"
        MaxstokLabel.Size = New System.Drawing.Size(76, 13)
        MaxstokLabel.TabIndex = 17
        MaxstokLabel.Text = "Maximal Stok :"
        '
        'SelesaiButton
        '
        Me.SelesaiButton.Location = New System.Drawing.Point(38, 355)
        Me.SelesaiButton.Name = "SelesaiButton"
        Me.SelesaiButton.Size = New System.Drawing.Size(75, 23)
        Me.SelesaiButton.TabIndex = 1
        Me.SelesaiButton.Text = "Selesai"
        Me.SelesaiButton.UseVisualStyleBackColor = True
        '
        'TambahBaruButton
        '
        Me.TambahBaruButton.Location = New System.Drawing.Point(38, 384)
        Me.TambahBaruButton.Name = "TambahBaruButton"
        Me.TambahBaruButton.Size = New System.Drawing.Size(105, 23)
        Me.TambahBaruButton.TabIndex = 2
        Me.TambahBaruButton.Text = "Tambah Baru"
        Me.TambahBaruButton.UseVisualStyleBackColor = True
        '
        'BatalButton
        '
        Me.BatalButton.Location = New System.Drawing.Point(215, 365)
        Me.BatalButton.Name = "BatalButton"
        Me.BatalButton.Size = New System.Drawing.Size(75, 23)
        Me.BatalButton.TabIndex = 3
        Me.BatalButton.Text = "Tutup"
        Me.BatalButton.UseVisualStyleBackColor = True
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
        Me.ToolsidTextBox.Location = New System.Drawing.Point(135, 22)
        Me.ToolsidTextBox.Name = "ToolsidTextBox"
        Me.ToolsidTextBox.Size = New System.Drawing.Size(166, 20)
        Me.ToolsidTextBox.TabIndex = 6
        '
        'NamaTextBox
        '
        Me.NamaTextBox.Location = New System.Drawing.Point(135, 48)
        Me.NamaTextBox.Name = "NamaTextBox"
        Me.NamaTextBox.Size = New System.Drawing.Size(166, 20)
        Me.NamaTextBox.TabIndex = 8
        '
        'StokTextBox
        '
        Me.StokTextBox.Location = New System.Drawing.Point(135, 221)
        Me.StokTextBox.Name = "StokTextBox"
        Me.StokTextBox.ReadOnly = True
        Me.StokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.StokTextBox.TabIndex = 12
        Me.StokTextBox.Text = "0"
        '
        'SatuanTextBox
        '
        Me.SatuanTextBox.Location = New System.Drawing.Point(135, 247)
        Me.SatuanTextBox.Name = "SatuanTextBox"
        Me.SatuanTextBox.Size = New System.Drawing.Size(166, 20)
        Me.SatuanTextBox.TabIndex = 14
        '
        'MinstokTextBox
        '
        Me.MinstokTextBox.Location = New System.Drawing.Point(135, 273)
        Me.MinstokTextBox.Name = "MinstokTextBox"
        Me.MinstokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.MinstokTextBox.TabIndex = 16
        Me.MinstokTextBox.Text = "0"
        '
        'MaxstokTextBox
        '
        Me.MaxstokTextBox.Location = New System.Drawing.Point(135, 299)
        Me.MaxstokTextBox.Name = "MaxstokTextBox"
        Me.MaxstokTextBox.Size = New System.Drawing.Size(166, 20)
        Me.MaxstokTextBox.TabIndex = 18
        Me.MaxstokTextBox.Text = "0"
        '
        'CariGambarButton
        '
        Me.CariGambarButton.Location = New System.Drawing.Point(135, 192)
        Me.CariGambarButton.Name = "CariGambarButton"
        Me.CariGambarButton.Size = New System.Drawing.Size(166, 23)
        Me.CariGambarButton.TabIndex = 20
        Me.CariGambarButton.Text = "Cari Gambar"
        Me.CariGambarButton.UseVisualStyleBackColor = True
        '
        'GambarPictureBox
        '
        Me.GambarPictureBox.Location = New System.Drawing.Point(135, 74)
        Me.GambarPictureBox.Name = "GambarPictureBox"
        Me.GambarPictureBox.Size = New System.Drawing.Size(166, 112)
        Me.GambarPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarPictureBox.TabIndex = 19
        Me.GambarPictureBox.TabStop = False
        '
        'InputPart
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 446)
        Me.ControlBox = False
        Me.Controls.Add(Me.CariGambarButton)
        Me.Controls.Add(Me.GambarPictureBox)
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
        Me.Controls.Add(Me.BatalButton)
        Me.Controls.Add(Me.TambahBaruButton)
        Me.Controls.Add(Me.SelesaiButton)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputPart"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input Sparepart MH"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SelesaiButton As Button
    Friend WithEvents TambahBaruButton As Button
    Friend WithEvents BatalButton As Button
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ToolsidTextBox As TextBox
    Friend WithEvents NamaTextBox As TextBox
    Friend WithEvents StokTextBox As TextBox
    Friend WithEvents SatuanTextBox As TextBox
    Friend WithEvents MinstokTextBox As TextBox
    Friend WithEvents MaxstokTextBox As TextBox
    Friend WithEvents GambarPictureBox As PictureBox
    Friend WithEvents CariGambarButton As Button
End Class
