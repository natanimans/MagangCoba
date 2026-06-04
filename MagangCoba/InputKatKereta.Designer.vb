<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InputKatKereta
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
        Dim KatkeretaidLabel As System.Windows.Forms.Label
        Dim NamaLabel As System.Windows.Forms.Label
        Dim PanjangLabel As System.Windows.Forms.Label
        Dim LebarLabel As System.Windows.Forms.Label
        Dim TinggiLabel As System.Windows.Forms.Label
        Dim Diameter_cmLabel As System.Windows.Forms.Label
        Dim Diameter_inchLabel As System.Windows.Forms.Label
        Dim Jenis_rodaLabel As System.Windows.Forms.Label
        Dim Level_stokLabel As System.Windows.Forms.Label
        Dim KapasitasLabel As System.Windows.Forms.Label
        Dim KebutuhanLabel As System.Windows.Forms.Label
        Dim Jumlah_aktualLabel As System.Windows.Forms.Label
        Dim SelisihLabel As System.Windows.Forms.Label
        Dim Seksi_asalLabel As System.Windows.Forms.Label
        Dim Seksi_tujuanLabel As System.Windows.Forms.Label
        Dim Drawing_numberLabel As System.Windows.Forms.Label
        Dim TmotoridLabel1 As System.Windows.Forms.Label
        Dim Format_nokeretaLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.TMotorTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.TMotorTBTableAdapter()
        Me.KatkeretaidTextBox = New System.Windows.Forms.TextBox()
        Me.NamaTextBox = New System.Windows.Forms.TextBox()
        Me.PanjangTextBox = New System.Windows.Forms.TextBox()
        Me.LebarTextBox = New System.Windows.Forms.TextBox()
        Me.TinggiTextBox = New System.Windows.Forms.TextBox()
        Me.Diameter_cmTextBox = New System.Windows.Forms.TextBox()
        Me.Diameter_inchTextBox = New System.Windows.Forms.TextBox()
        Me.Jenis_rodaTextBox = New System.Windows.Forms.TextBox()
        Me.Level_stokTextBox = New System.Windows.Forms.TextBox()
        Me.KapasitasTextBox = New System.Windows.Forms.TextBox()
        Me.KebutuhanTextBox = New System.Windows.Forms.TextBox()
        Me.Jumlah_aktualTextBox = New System.Windows.Forms.TextBox()
        Me.SelisihTextBox = New System.Windows.Forms.TextBox()
        Me.Seksi_asalTextBox = New System.Windows.Forms.TextBox()
        Me.Seksi_tujuanTextBox = New System.Windows.Forms.TextBox()
        Me.Drawing_numberTextBox = New System.Windows.Forms.TextBox()
        Me.TMotorTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TmotoridComboBox = New System.Windows.Forms.ComboBox()
        Me.GambarSampingPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambarDepanPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambarIsometriPictureBox = New System.Windows.Forms.PictureBox()
        Me.PilihGambarSampingButton = New System.Windows.Forms.Button()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.KatKeretaTBDataGridView = New System.Windows.Forms.DataGridView()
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
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PilihGambarDepanButton = New System.Windows.Forms.Button()
        Me.PilihGambarIsometriButton = New System.Windows.Forms.Button()
        Me.SimpanButton = New System.Windows.Forms.Button()
        Me.TutupButton = New System.Windows.Forms.Button()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SeksiTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SeksiTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.SeksiTBTableAdapter()
        Me.NamaseksiComboBox = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SeksiTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SeksiTBBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.Format_nokeretaMaskedTextBox = New System.Windows.Forms.MaskedTextBox()
        Me.NamaSeksiLabel1 = New System.Windows.Forms.Label()
        KatkeretaidLabel = New System.Windows.Forms.Label()
        NamaLabel = New System.Windows.Forms.Label()
        PanjangLabel = New System.Windows.Forms.Label()
        LebarLabel = New System.Windows.Forms.Label()
        TinggiLabel = New System.Windows.Forms.Label()
        Diameter_cmLabel = New System.Windows.Forms.Label()
        Diameter_inchLabel = New System.Windows.Forms.Label()
        Jenis_rodaLabel = New System.Windows.Forms.Label()
        Level_stokLabel = New System.Windows.Forms.Label()
        KapasitasLabel = New System.Windows.Forms.Label()
        KebutuhanLabel = New System.Windows.Forms.Label()
        Jumlah_aktualLabel = New System.Windows.Forms.Label()
        SelisihLabel = New System.Windows.Forms.Label()
        Seksi_asalLabel = New System.Windows.Forms.Label()
        Seksi_tujuanLabel = New System.Windows.Forms.Label()
        Drawing_numberLabel = New System.Windows.Forms.Label()
        TmotoridLabel1 = New System.Windows.Forms.Label()
        Format_nokeretaLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TMotorTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarSampingPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarDepanPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarIsometriPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'KatkeretaidLabel
        '
        KatkeretaidLabel.AutoSize = True
        KatkeretaidLabel.Location = New System.Drawing.Point(23, 30)
        KatkeretaidLabel.Name = "KatkeretaidLabel"
        KatkeretaidLabel.Size = New System.Drawing.Size(66, 13)
        KatkeretaidLabel.TabIndex = 1
        KatkeretaidLabel.Text = "ID Kategori :"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Location = New System.Drawing.Point(23, 83)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(41, 13)
        NamaLabel.TabIndex = 3
        NamaLabel.Text = "Nama :"
        '
        'PanjangLabel
        '
        PanjangLabel.AutoSize = True
        PanjangLabel.Location = New System.Drawing.Point(425, 27)
        PanjangLabel.Name = "PanjangLabel"
        PanjangLabel.Size = New System.Drawing.Size(95, 13)
        PanjangLabel.TabIndex = 13
        PanjangLabel.Text = "Panjang MH (cm) :"
        '
        'LebarLabel
        '
        LebarLabel.AutoSize = True
        LebarLabel.Location = New System.Drawing.Point(425, 53)
        LebarLabel.Name = "LebarLabel"
        LebarLabel.Size = New System.Drawing.Size(83, 13)
        LebarLabel.TabIndex = 15
        LebarLabel.Text = "Lebar MH (cm) :"
        '
        'TinggiLabel
        '
        TinggiLabel.AutoSize = True
        TinggiLabel.Location = New System.Drawing.Point(425, 79)
        TinggiLabel.Name = "TinggiLabel"
        TinggiLabel.Size = New System.Drawing.Size(85, 13)
        TinggiLabel.TabIndex = 17
        TinggiLabel.Text = "Tinggi MH (cm) :"
        '
        'Diameter_cmLabel
        '
        Diameter_cmLabel.AutoSize = True
        Diameter_cmLabel.Location = New System.Drawing.Point(425, 162)
        Diameter_cmLabel.Name = "Diameter_cmLabel"
        Diameter_cmLabel.Size = New System.Drawing.Size(107, 13)
        Diameter_cmLabel.TabIndex = 19
        Diameter_cmLabel.Text = "Diameter Roda (cm) :"
        '
        'Diameter_inchLabel
        '
        Diameter_inchLabel.AutoSize = True
        Diameter_inchLabel.Location = New System.Drawing.Point(425, 188)
        Diameter_inchLabel.Name = "Diameter_inchLabel"
        Diameter_inchLabel.Size = New System.Drawing.Size(116, 13)
        Diameter_inchLabel.TabIndex = 21
        Diameter_inchLabel.Text = "Diameter Roda  (inch) :"
        '
        'Jenis_rodaLabel
        '
        Jenis_rodaLabel.AutoSize = True
        Jenis_rodaLabel.Location = New System.Drawing.Point(425, 136)
        Jenis_rodaLabel.Name = "Jenis_rodaLabel"
        Jenis_rodaLabel.Size = New System.Drawing.Size(66, 13)
        Jenis_rodaLabel.TabIndex = 23
        Jenis_rodaLabel.Text = "Jenis Roda :"
        '
        'Level_stokLabel
        '
        Level_stokLabel.AutoSize = True
        Level_stokLabel.Location = New System.Drawing.Point(23, 213)
        Level_stokLabel.Name = "Level_stokLabel"
        Level_stokLabel.Size = New System.Drawing.Size(64, 13)
        Level_stokLabel.TabIndex = 25
        Level_stokLabel.Text = "Level Stok :"
        '
        'KapasitasLabel
        '
        KapasitasLabel.AutoSize = True
        KapasitasLabel.Location = New System.Drawing.Point(23, 239)
        KapasitasLabel.Name = "KapasitasLabel"
        KapasitasLabel.Size = New System.Drawing.Size(59, 13)
        KapasitasLabel.TabIndex = 27
        KapasitasLabel.Text = "Kapasitas :"
        '
        'KebutuhanLabel
        '
        KebutuhanLabel.AutoSize = True
        KebutuhanLabel.Location = New System.Drawing.Point(23, 265)
        KebutuhanLabel.Name = "KebutuhanLabel"
        KebutuhanLabel.Size = New System.Drawing.Size(65, 13)
        KebutuhanLabel.TabIndex = 29
        KebutuhanLabel.Text = "Kebutuhan :"
        '
        'Jumlah_aktualLabel
        '
        Jumlah_aktualLabel.AutoSize = True
        Jumlah_aktualLabel.Location = New System.Drawing.Point(23, 291)
        Jumlah_aktualLabel.Name = "Jumlah_aktualLabel"
        Jumlah_aktualLabel.Size = New System.Drawing.Size(79, 13)
        Jumlah_aktualLabel.TabIndex = 31
        Jumlah_aktualLabel.Text = "Jumlah Aktual :"
        '
        'SelisihLabel
        '
        SelisihLabel.AutoSize = True
        SelisihLabel.Location = New System.Drawing.Point(23, 317)
        SelisihLabel.Name = "SelisihLabel"
        SelisihLabel.Size = New System.Drawing.Size(43, 13)
        SelisihLabel.TabIndex = 33
        SelisihLabel.Text = "Selisih :"
        '
        'Seksi_asalLabel
        '
        Seksi_asalLabel.AutoSize = True
        Seksi_asalLabel.Location = New System.Drawing.Point(16, 375)
        Seksi_asalLabel.Name = "Seksi_asalLabel"
        Seksi_asalLabel.Size = New System.Drawing.Size(62, 13)
        Seksi_asalLabel.TabIndex = 35
        Seksi_asalLabel.Text = "Seksi Asal :"
        '
        'Seksi_tujuanLabel
        '
        Seksi_tujuanLabel.AutoSize = True
        Seksi_tujuanLabel.Location = New System.Drawing.Point(16, 401)
        Seksi_tujuanLabel.Name = "Seksi_tujuanLabel"
        Seksi_tujuanLabel.Size = New System.Drawing.Size(75, 13)
        Seksi_tujuanLabel.TabIndex = 37
        Seksi_tujuanLabel.Text = "Seksi Tujuan :"
        '
        'Drawing_numberLabel
        '
        Drawing_numberLabel.AutoSize = True
        Drawing_numberLabel.Location = New System.Drawing.Point(16, 427)
        Drawing_numberLabel.Name = "Drawing_numberLabel"
        Drawing_numberLabel.Size = New System.Drawing.Size(92, 13)
        Drawing_numberLabel.TabIndex = 39
        Drawing_numberLabel.Text = "Drawing Number :"
        '
        'TmotoridLabel1
        '
        TmotoridLabel1.AutoSize = True
        TmotoridLabel1.Location = New System.Drawing.Point(23, 109)
        TmotoridLabel1.Name = "TmotoridLabel1"
        TmotoridLabel1.Size = New System.Drawing.Size(64, 13)
        TmotoridLabel1.TabIndex = 40
        TmotoridLabel1.Text = "Tipe Motor :"
        '
        'Format_nokeretaLabel
        '
        Format_nokeretaLabel.AutoSize = True
        Format_nokeretaLabel.Location = New System.Drawing.Point(23, 135)
        Format_nokeretaLabel.Name = "Format_nokeretaLabel"
        Format_nokeretaLabel.Size = New System.Drawing.Size(127, 13)
        Format_nokeretaLabel.TabIndex = 50
        Format_nokeretaLabel.Text = "Jenis MH / Part Number :"
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Location = New System.Drawing.Point(23, 57)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(39, 13)
        NamaseksiLabel.TabIndex = 51
        NamaseksiLabel.Text = "Seksi :"
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.dummyTableAdapter = Nothing
        Me.TableAdapterManager.JudgementTBTableAdapter = Nothing
        Me.TableAdapterManager.KatKeretaTBTableAdapter = Me.KatKeretaTBTableAdapter
        Me.TableAdapterManager.KeretaTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Nothing
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.SeksiTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Me.TMotorTBTableAdapter
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'TMotorTBTableAdapter
        '
        Me.TMotorTBTableAdapter.ClearBeforeFill = True
        '
        'KatkeretaidTextBox
        '
        Me.KatkeretaidTextBox.Location = New System.Drawing.Point(156, 26)
        Me.KatkeretaidTextBox.Name = "KatkeretaidTextBox"
        Me.KatkeretaidTextBox.ReadOnly = True
        Me.KatkeretaidTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KatkeretaidTextBox.TabIndex = 0
        '
        'NamaTextBox
        '
        Me.NamaTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.NamaTextBox.Location = New System.Drawing.Point(156, 79)
        Me.NamaTextBox.Name = "NamaTextBox"
        Me.NamaTextBox.Size = New System.Drawing.Size(152, 20)
        Me.NamaTextBox.TabIndex = 1
        '
        'PanjangTextBox
        '
        Me.PanjangTextBox.Location = New System.Drawing.Point(547, 24)
        Me.PanjangTextBox.Name = "PanjangTextBox"
        Me.PanjangTextBox.Size = New System.Drawing.Size(152, 20)
        Me.PanjangTextBox.TabIndex = 3
        Me.PanjangTextBox.Text = "0"
        '
        'LebarTextBox
        '
        Me.LebarTextBox.Location = New System.Drawing.Point(547, 50)
        Me.LebarTextBox.Name = "LebarTextBox"
        Me.LebarTextBox.Size = New System.Drawing.Size(152, 20)
        Me.LebarTextBox.TabIndex = 4
        Me.LebarTextBox.Text = "0"
        '
        'TinggiTextBox
        '
        Me.TinggiTextBox.Location = New System.Drawing.Point(547, 76)
        Me.TinggiTextBox.Name = "TinggiTextBox"
        Me.TinggiTextBox.Size = New System.Drawing.Size(152, 20)
        Me.TinggiTextBox.TabIndex = 5
        Me.TinggiTextBox.Text = "0"
        '
        'Diameter_cmTextBox
        '
        Me.Diameter_cmTextBox.Location = New System.Drawing.Point(547, 159)
        Me.Diameter_cmTextBox.Name = "Diameter_cmTextBox"
        Me.Diameter_cmTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Diameter_cmTextBox.TabIndex = 7
        Me.Diameter_cmTextBox.Text = "0"
        '
        'Diameter_inchTextBox
        '
        Me.Diameter_inchTextBox.Location = New System.Drawing.Point(547, 185)
        Me.Diameter_inchTextBox.Name = "Diameter_inchTextBox"
        Me.Diameter_inchTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Diameter_inchTextBox.TabIndex = 8
        Me.Diameter_inchTextBox.Text = "0"
        '
        'Jenis_rodaTextBox
        '
        Me.Jenis_rodaTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Jenis_rodaTextBox.Location = New System.Drawing.Point(547, 133)
        Me.Jenis_rodaTextBox.Name = "Jenis_rodaTextBox"
        Me.Jenis_rodaTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Jenis_rodaTextBox.TabIndex = 6
        '
        'Level_stokTextBox
        '
        Me.Level_stokTextBox.Location = New System.Drawing.Point(156, 210)
        Me.Level_stokTextBox.Name = "Level_stokTextBox"
        Me.Level_stokTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Level_stokTextBox.TabIndex = 9
        Me.Level_stokTextBox.Text = "0"
        '
        'KapasitasTextBox
        '
        Me.KapasitasTextBox.Location = New System.Drawing.Point(156, 236)
        Me.KapasitasTextBox.Name = "KapasitasTextBox"
        Me.KapasitasTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KapasitasTextBox.TabIndex = 10
        Me.KapasitasTextBox.Text = "0"
        '
        'KebutuhanTextBox
        '
        Me.KebutuhanTextBox.Location = New System.Drawing.Point(156, 262)
        Me.KebutuhanTextBox.Name = "KebutuhanTextBox"
        Me.KebutuhanTextBox.ReadOnly = True
        Me.KebutuhanTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KebutuhanTextBox.TabIndex = 11
        Me.KebutuhanTextBox.Text = "0"
        '
        'Jumlah_aktualTextBox
        '
        Me.Jumlah_aktualTextBox.Location = New System.Drawing.Point(156, 288)
        Me.Jumlah_aktualTextBox.Name = "Jumlah_aktualTextBox"
        Me.Jumlah_aktualTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Jumlah_aktualTextBox.TabIndex = 12
        Me.Jumlah_aktualTextBox.Text = "0"
        '
        'SelisihTextBox
        '
        Me.SelisihTextBox.Location = New System.Drawing.Point(156, 314)
        Me.SelisihTextBox.Name = "SelisihTextBox"
        Me.SelisihTextBox.ReadOnly = True
        Me.SelisihTextBox.Size = New System.Drawing.Size(152, 20)
        Me.SelisihTextBox.TabIndex = 13
        Me.SelisihTextBox.Text = "0"
        '
        'Seksi_asalTextBox
        '
        Me.Seksi_asalTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Seksi_asalTextBox.Location = New System.Drawing.Point(156, 372)
        Me.Seksi_asalTextBox.Name = "Seksi_asalTextBox"
        Me.Seksi_asalTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Seksi_asalTextBox.TabIndex = 14
        '
        'Seksi_tujuanTextBox
        '
        Me.Seksi_tujuanTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Seksi_tujuanTextBox.Location = New System.Drawing.Point(156, 398)
        Me.Seksi_tujuanTextBox.Name = "Seksi_tujuanTextBox"
        Me.Seksi_tujuanTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Seksi_tujuanTextBox.TabIndex = 15
        '
        'Drawing_numberTextBox
        '
        Me.Drawing_numberTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Drawing_numberTextBox.Location = New System.Drawing.Point(156, 424)
        Me.Drawing_numberTextBox.Name = "Drawing_numberTextBox"
        Me.Drawing_numberTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Drawing_numberTextBox.TabIndex = 16
        '
        'TMotorTBBindingSource
        '
        Me.TMotorTBBindingSource.DataMember = "TMotorTB"
        Me.TMotorTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'TmotoridComboBox
        '
        Me.TmotoridComboBox.DataSource = Me.TMotorTBBindingSource
        Me.TmotoridComboBox.DisplayMember = "tmotorid"
        Me.TmotoridComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TmotoridComboBox.FormattingEnabled = True
        Me.TmotoridComboBox.Location = New System.Drawing.Point(156, 105)
        Me.TmotoridComboBox.Name = "TmotoridComboBox"
        Me.TmotoridComboBox.Size = New System.Drawing.Size(152, 21)
        Me.TmotoridComboBox.TabIndex = 2
        Me.TmotoridComboBox.ValueMember = "tmotorid"
        '
        'GambarSampingPictureBox
        '
        Me.GambarSampingPictureBox.Location = New System.Drawing.Point(377, 240)
        Me.GambarSampingPictureBox.Name = "GambarSampingPictureBox"
        Me.GambarSampingPictureBox.Size = New System.Drawing.Size(100, 81)
        Me.GambarSampingPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarSampingPictureBox.TabIndex = 42
        Me.GambarSampingPictureBox.TabStop = False
        '
        'GambarDepanPictureBox
        '
        Me.GambarDepanPictureBox.Location = New System.Drawing.Point(529, 240)
        Me.GambarDepanPictureBox.Name = "GambarDepanPictureBox"
        Me.GambarDepanPictureBox.Size = New System.Drawing.Size(100, 81)
        Me.GambarDepanPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarDepanPictureBox.TabIndex = 43
        Me.GambarDepanPictureBox.TabStop = False
        '
        'GambarIsometriPictureBox
        '
        Me.GambarIsometriPictureBox.Location = New System.Drawing.Point(676, 240)
        Me.GambarIsometriPictureBox.Name = "GambarIsometriPictureBox"
        Me.GambarIsometriPictureBox.Size = New System.Drawing.Size(100, 81)
        Me.GambarIsometriPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarIsometriPictureBox.TabIndex = 44
        Me.GambarIsometriPictureBox.TabStop = False
        '
        'PilihGambarSampingButton
        '
        Me.PilihGambarSampingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarSampingButton.Location = New System.Drawing.Point(385, 341)
        Me.PilihGambarSampingButton.Name = "PilihGambarSampingButton"
        Me.PilihGambarSampingButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarSampingButton.TabIndex = 17
        Me.PilihGambarSampingButton.Text = "Pilih Gambar"
        Me.PilihGambarSampingButton.UseVisualStyleBackColor = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'KatKeretaTBDataGridView
        '
        Me.KatKeretaTBDataGridView.AllowUserToAddRows = False
        Me.KatKeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KatKeretaTBDataGridView.AutoGenerateColumns = False
        Me.KatKeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KatKeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn20})
        Me.KatKeretaTBDataGridView.DataSource = Me.KatKeretaTBBindingSource
        Me.KatKeretaTBDataGridView.Location = New System.Drawing.Point(260, 81)
        Me.KatKeretaTBDataGridView.Name = "KatKeretaTBDataGridView"
        Me.KatKeretaTBDataGridView.ReadOnly = True
        Me.KatKeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KatKeretaTBDataGridView.TabIndex = 47
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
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
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "tmotorid"
        Me.DataGridViewTextBoxColumn3.HeaderText = "tmotorid"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "gambarsam"
        Me.DataGridViewTextBoxColumn4.HeaderText = "gambarsam"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "gambardep"
        Me.DataGridViewTextBoxColumn5.HeaderText = "gambardep"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "gambariso"
        Me.DataGridViewTextBoxColumn6.HeaderText = "gambariso"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "panjang"
        Me.DataGridViewTextBoxColumn7.HeaderText = "panjang"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "lebar"
        Me.DataGridViewTextBoxColumn8.HeaderText = "lebar"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "tinggi"
        Me.DataGridViewTextBoxColumn9.HeaderText = "tinggi"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "diameter_cm"
        Me.DataGridViewTextBoxColumn10.HeaderText = "diameter_cm"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "diameter_inch"
        Me.DataGridViewTextBoxColumn11.HeaderText = "diameter_inch"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "jenis_roda"
        Me.DataGridViewTextBoxColumn12.HeaderText = "jenis_roda"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "level_stok"
        Me.DataGridViewTextBoxColumn13.HeaderText = "level_stok"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "kapasitas"
        Me.DataGridViewTextBoxColumn14.HeaderText = "kapasitas"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "kebutuhan"
        Me.DataGridViewTextBoxColumn15.HeaderText = "kebutuhan"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn16.HeaderText = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "drawing_number"
        Me.DataGridViewTextBoxColumn20.HeaderText = "drawing_number"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'PilihGambarDepanButton
        '
        Me.PilihGambarDepanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarDepanButton.Location = New System.Drawing.Point(538, 341)
        Me.PilihGambarDepanButton.Name = "PilihGambarDepanButton"
        Me.PilihGambarDepanButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarDepanButton.TabIndex = 18
        Me.PilihGambarDepanButton.Text = "Pilih Gambar"
        Me.PilihGambarDepanButton.UseVisualStyleBackColor = True
        '
        'PilihGambarIsometriButton
        '
        Me.PilihGambarIsometriButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarIsometriButton.Location = New System.Drawing.Point(685, 341)
        Me.PilihGambarIsometriButton.Name = "PilihGambarIsometriButton"
        Me.PilihGambarIsometriButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarIsometriButton.TabIndex = 19
        Me.PilihGambarIsometriButton.Text = "Pilih Gambar"
        Me.PilihGambarIsometriButton.UseVisualStyleBackColor = True
        '
        'SimpanButton
        '
        Me.SimpanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SimpanButton.Location = New System.Drawing.Point(432, 422)
        Me.SimpanButton.Name = "SimpanButton"
        Me.SimpanButton.Size = New System.Drawing.Size(75, 23)
        Me.SimpanButton.TabIndex = 20
        Me.SimpanButton.Text = "Simpan"
        Me.SimpanButton.UseVisualStyleBackColor = True
        '
        'TutupButton
        '
        Me.TutupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.TutupButton.Location = New System.Drawing.Point(645, 422)
        Me.TutupButton.Name = "TutupButton"
        Me.TutupButton.Size = New System.Drawing.Size(75, 23)
        Me.TutupButton.TabIndex = 21
        Me.TutupButton.Text = "Tutup"
        Me.TutupButton.UseVisualStyleBackColor = True
        '
        'ClearButton
        '
        Me.ClearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ClearButton.Location = New System.Drawing.Point(538, 422)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(75, 23)
        Me.ClearButton.TabIndex = 22
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(382, 324)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 13)
        Me.Label1.TabIndex = 48
        Me.Label1.Text = "Gambar Samping"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(539, 325)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 49
        Me.Label2.Text = "Gambar Depan"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(684, 324)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 13)
        Me.Label3.TabIndex = 50
        Me.Label3.Text = "Gambar Isometri"
        '
        'SeksiTBBindingSource
        '
        Me.SeksiTBBindingSource.DataMember = "SeksiTB"
        Me.SeksiTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'SeksiTBTableAdapter
        '
        Me.SeksiTBTableAdapter.ClearBeforeFill = True
        '
        'NamaseksiComboBox
        '
        Me.NamaseksiComboBox.DataSource = Me.SeksiTBBindingSource
        Me.NamaseksiComboBox.DisplayMember = "namaseksi"
        Me.NamaseksiComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NamaseksiComboBox.FormattingEnabled = True
        Me.NamaseksiComboBox.Location = New System.Drawing.Point(156, 52)
        Me.NamaseksiComboBox.Name = "NamaseksiComboBox"
        Me.NamaseksiComboBox.Size = New System.Drawing.Size(152, 21)
        Me.NamaseksiComboBox.TabIndex = 52
        Me.NamaseksiComboBox.ValueMember = "namaseksi"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(23, 160)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 15)
        Me.Label4.TabIndex = 53
        Me.Label4.Text = "Contoh ID :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(152, 159)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(225, 20)
        Me.Label5.TabIndex = 54
        Me.Label5.Text = "XXXXXXXXXXXXXXXXXX"
        '
        'SeksiTBDataGridView
        '
        Me.SeksiTBDataGridView.AllowUserToAddRows = False
        Me.SeksiTBDataGridView.AllowUserToDeleteRows = False
        Me.SeksiTBDataGridView.AutoGenerateColumns = False
        Me.SeksiTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.SeksiTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22})
        Me.SeksiTBDataGridView.DataSource = Me.SeksiTBBindingSource1
        Me.SeksiTBDataGridView.Location = New System.Drawing.Point(710, 288)
        Me.SeksiTBDataGridView.Name = "SeksiTBDataGridView"
        Me.SeksiTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.SeksiTBDataGridView.TabIndex = 54
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "namaseksi"
        Me.DataGridViewTextBoxColumn21.HeaderText = "namaseksi"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "plantid"
        Me.DataGridViewTextBoxColumn22.HeaderText = "plantid"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        '
        'SeksiTBBindingSource1
        '
        Me.SeksiTBBindingSource1.DataMember = "SeksiTB"
        Me.SeksiTBBindingSource1.DataSource = Me.AMADBDataSet
        '
        'Format_nokeretaMaskedTextBox
        '
        Me.Format_nokeretaMaskedTextBox.Location = New System.Drawing.Point(156, 132)
        Me.Format_nokeretaMaskedTextBox.Mask = "&&&&&XXXXXXXXXXXXX"
        Me.Format_nokeretaMaskedTextBox.Name = "Format_nokeretaMaskedTextBox"
        Me.Format_nokeretaMaskedTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Format_nokeretaMaskedTextBox.TabIndex = 51
        '
        'NamaSeksiLabel1
        '
        Me.NamaSeksiLabel1.AutoSize = True
        Me.NamaSeksiLabel1.Location = New System.Drawing.Point(153, 57)
        Me.NamaSeksiLabel1.Name = "NamaSeksiLabel1"
        Me.NamaSeksiLabel1.Size = New System.Drawing.Size(39, 13)
        Me.NamaSeksiLabel1.TabIndex = 55
        Me.NamaSeksiLabel1.Text = "Label6"
        '
        'InputKatKereta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(806, 472)
        Me.Controls.Add(Me.NamaSeksiLabel1)
        Me.Controls.Add(Me.GambarIsometriPictureBox)
        Me.Controls.Add(Me.SeksiTBDataGridView)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(NamaseksiLabel)
        Me.Controls.Add(Me.NamaseksiComboBox)
        Me.Controls.Add(Me.Format_nokeretaMaskedTextBox)
        Me.Controls.Add(Format_nokeretaLabel)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.TutupButton)
        Me.Controls.Add(Me.SimpanButton)
        Me.Controls.Add(Me.PilihGambarIsometriButton)
        Me.Controls.Add(Me.PilihGambarDepanButton)
        Me.Controls.Add(Me.TmotoridComboBox)
        Me.Controls.Add(Me.PilihGambarSampingButton)
        Me.Controls.Add(Me.GambarDepanPictureBox)
        Me.Controls.Add(Me.GambarSampingPictureBox)
        Me.Controls.Add(TmotoridLabel1)
        Me.Controls.Add(KatkeretaidLabel)
        Me.Controls.Add(Me.KatkeretaidTextBox)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaTextBox)
        Me.Controls.Add(PanjangLabel)
        Me.Controls.Add(Me.PanjangTextBox)
        Me.Controls.Add(LebarLabel)
        Me.Controls.Add(Me.LebarTextBox)
        Me.Controls.Add(TinggiLabel)
        Me.Controls.Add(Me.TinggiTextBox)
        Me.Controls.Add(Diameter_cmLabel)
        Me.Controls.Add(Me.Diameter_cmTextBox)
        Me.Controls.Add(Diameter_inchLabel)
        Me.Controls.Add(Me.Diameter_inchTextBox)
        Me.Controls.Add(Jenis_rodaLabel)
        Me.Controls.Add(Me.Jenis_rodaTextBox)
        Me.Controls.Add(Level_stokLabel)
        Me.Controls.Add(Me.Level_stokTextBox)
        Me.Controls.Add(KapasitasLabel)
        Me.Controls.Add(Me.KapasitasTextBox)
        Me.Controls.Add(KebutuhanLabel)
        Me.Controls.Add(Me.KebutuhanTextBox)
        Me.Controls.Add(Jumlah_aktualLabel)
        Me.Controls.Add(Me.Jumlah_aktualTextBox)
        Me.Controls.Add(SelisihLabel)
        Me.Controls.Add(Me.SelisihTextBox)
        Me.Controls.Add(Seksi_asalLabel)
        Me.Controls.Add(Me.Seksi_asalTextBox)
        Me.Controls.Add(Seksi_tujuanLabel)
        Me.Controls.Add(Me.Seksi_tujuanTextBox)
        Me.Controls.Add(Drawing_numberLabel)
        Me.Controls.Add(Me.Drawing_numberTextBox)
        Me.Controls.Add(Me.KatKeretaTBDataGridView)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputKatKereta"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input Katalog Kereta"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TMotorTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarSampingPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarDepanPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarIsometriPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents KatkeretaidTextBox As TextBox
    Friend WithEvents NamaTextBox As TextBox
    Friend WithEvents PanjangTextBox As TextBox
    Friend WithEvents LebarTextBox As TextBox
    Friend WithEvents TinggiTextBox As TextBox
    Friend WithEvents Diameter_cmTextBox As TextBox
    Friend WithEvents Diameter_inchTextBox As TextBox
    Friend WithEvents Jenis_rodaTextBox As TextBox
    Friend WithEvents Level_stokTextBox As TextBox
    Friend WithEvents KapasitasTextBox As TextBox
    Friend WithEvents KebutuhanTextBox As TextBox
    Friend WithEvents Jumlah_aktualTextBox As TextBox
    Friend WithEvents SelisihTextBox As TextBox
    Friend WithEvents Seksi_asalTextBox As TextBox
    Friend WithEvents Seksi_tujuanTextBox As TextBox
    Friend WithEvents Drawing_numberTextBox As TextBox
    Friend WithEvents TMotorTBTableAdapter As AMADBDataSetTableAdapters.TMotorTBTableAdapter
    Friend WithEvents TMotorTBBindingSource As BindingSource
    Friend WithEvents TmotoridComboBox As ComboBox
    Friend WithEvents GambarSampingPictureBox As PictureBox
    Friend WithEvents GambarDepanPictureBox As PictureBox
    Friend WithEvents GambarIsometriPictureBox As PictureBox
    Friend WithEvents PilihGambarSampingButton As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents KatKeretaTBDataGridView As DataGridView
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
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents PilihGambarDepanButton As Button
    Friend WithEvents PilihGambarIsometriButton As Button
    Friend WithEvents SimpanButton As Button
    Friend WithEvents TutupButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents SeksiTBBindingSource As BindingSource
    Friend WithEvents SeksiTBTableAdapter As AMADBDataSetTableAdapters.SeksiTBTableAdapter
    Friend WithEvents NamaseksiComboBox As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents SeksiTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents SeksiTBBindingSource1 As BindingSource
    Friend WithEvents Format_nokeretaMaskedTextBox As MaskedTextBox
    Friend WithEvents NamaSeksiLabel1 As Label
End Class
