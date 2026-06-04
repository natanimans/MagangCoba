<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpdateKatKereta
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
        Dim NamaLabel As System.Windows.Forms.Label
        Dim TmotoridLabel As System.Windows.Forms.Label
        Dim GambarsamLabel As System.Windows.Forms.Label
        Dim GambardepLabel As System.Windows.Forms.Label
        Dim GambarisoLabel As System.Windows.Forms.Label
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
        Dim KatkeretaidLabel As System.Windows.Forms.Label
        Dim Format_nokeretaLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.NamaTextBox = New System.Windows.Forms.TextBox()
        Me.TmotoridTextBox = New System.Windows.Forms.TextBox()
        Me.GambarSampingPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambarDepanPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambarIsometriPictureBox = New System.Windows.Forms.PictureBox()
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
        Me.PilihGambarIsometriButton = New System.Windows.Forms.Button()
        Me.PilihGambarDepanButton = New System.Windows.Forms.Button()
        Me.PilihGambarSampingButton = New System.Windows.Forms.Button()
        Me.TutupButton = New System.Windows.Forms.Button()
        Me.SimpanButton = New System.Windows.Forms.Button()
        Me.KatkeretaidTextBox = New System.Windows.Forms.TextBox()
        Me.Format_nokeretaTextBox = New System.Windows.Forms.TextBox()
        Me.SeksiTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SeksiTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.SeksiTBTableAdapter()
        Me.NamaseksiComboBox = New System.Windows.Forms.ComboBox()
        NamaLabel = New System.Windows.Forms.Label()
        TmotoridLabel = New System.Windows.Forms.Label()
        GambarsamLabel = New System.Windows.Forms.Label()
        GambardepLabel = New System.Windows.Forms.Label()
        GambarisoLabel = New System.Windows.Forms.Label()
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
        KatkeretaidLabel = New System.Windows.Forms.Label()
        Format_nokeretaLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarSampingPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarDepanPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarIsometriPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'TmotoridLabel
        '
        TmotoridLabel.AutoSize = True
        TmotoridLabel.Location = New System.Drawing.Point(23, 109)
        TmotoridLabel.Name = "TmotoridLabel"
        TmotoridLabel.Size = New System.Drawing.Size(64, 13)
        TmotoridLabel.TabIndex = 5
        TmotoridLabel.Text = "Tipe Motor :"
        '
        'GambarsamLabel
        '
        GambarsamLabel.AutoSize = True
        GambarsamLabel.Location = New System.Drawing.Point(382, 293)
        GambarsamLabel.Name = "GambarsamLabel"
        GambarsamLabel.Size = New System.Drawing.Size(88, 13)
        GambarsamLabel.TabIndex = 7
        GambarsamLabel.Text = "Gambar Samping"
        '
        'GambardepLabel
        '
        GambardepLabel.AutoSize = True
        GambardepLabel.Location = New System.Drawing.Point(539, 294)
        GambardepLabel.Name = "GambardepLabel"
        GambardepLabel.Size = New System.Drawing.Size(85, 13)
        GambardepLabel.TabIndex = 9
        GambardepLabel.Text = "Gambar Depan :"
        '
        'GambarisoLabel
        '
        GambarisoLabel.AutoSize = True
        GambarisoLabel.Location = New System.Drawing.Point(684, 293)
        GambarisoLabel.Name = "GambarisoLabel"
        GambarisoLabel.Size = New System.Drawing.Size(89, 13)
        GambarisoLabel.TabIndex = 11
        GambarisoLabel.Text = "Gambar Isometri :"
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
        Diameter_inchLabel.Size = New System.Drawing.Size(108, 13)
        Diameter_inchLabel.TabIndex = 21
        Diameter_inchLabel.Text = "Diameter Roda Inch :"
        '
        'Jenis_rodaLabel
        '
        Jenis_rodaLabel.AutoSize = True
        Jenis_rodaLabel.Location = New System.Drawing.Point(425, 136)
        Jenis_rodaLabel.Name = "Jenis_rodaLabel"
        Jenis_rodaLabel.Size = New System.Drawing.Size(63, 13)
        Jenis_rodaLabel.TabIndex = 23
        Jenis_rodaLabel.Text = "Jenis Roda:"
        '
        'Level_stokLabel
        '
        Level_stokLabel.AutoSize = True
        Level_stokLabel.Location = New System.Drawing.Point(23, 190)
        Level_stokLabel.Name = "Level_stokLabel"
        Level_stokLabel.Size = New System.Drawing.Size(64, 13)
        Level_stokLabel.TabIndex = 25
        Level_stokLabel.Text = "Level Stok :"
        '
        'KapasitasLabel
        '
        KapasitasLabel.AutoSize = True
        KapasitasLabel.Location = New System.Drawing.Point(23, 216)
        KapasitasLabel.Name = "KapasitasLabel"
        KapasitasLabel.Size = New System.Drawing.Size(59, 13)
        KapasitasLabel.TabIndex = 27
        KapasitasLabel.Text = "Kapasitas :"
        '
        'KebutuhanLabel
        '
        KebutuhanLabel.AutoSize = True
        KebutuhanLabel.Location = New System.Drawing.Point(23, 242)
        KebutuhanLabel.Name = "KebutuhanLabel"
        KebutuhanLabel.Size = New System.Drawing.Size(65, 13)
        KebutuhanLabel.TabIndex = 29
        KebutuhanLabel.Text = "Kebutuhan :"
        '
        'Jumlah_aktualLabel
        '
        Jumlah_aktualLabel.AutoSize = True
        Jumlah_aktualLabel.Location = New System.Drawing.Point(23, 268)
        Jumlah_aktualLabel.Name = "Jumlah_aktualLabel"
        Jumlah_aktualLabel.Size = New System.Drawing.Size(79, 13)
        Jumlah_aktualLabel.TabIndex = 31
        Jumlah_aktualLabel.Text = "Jumlah Aktual :"
        '
        'SelisihLabel
        '
        SelisihLabel.AutoSize = True
        SelisihLabel.Location = New System.Drawing.Point(23, 294)
        SelisihLabel.Name = "SelisihLabel"
        SelisihLabel.Size = New System.Drawing.Size(43, 13)
        SelisihLabel.TabIndex = 33
        SelisihLabel.Text = "Selisih :"
        '
        'Seksi_asalLabel
        '
        Seksi_asalLabel.AutoSize = True
        Seksi_asalLabel.Location = New System.Drawing.Point(16, 344)
        Seksi_asalLabel.Name = "Seksi_asalLabel"
        Seksi_asalLabel.Size = New System.Drawing.Size(62, 13)
        Seksi_asalLabel.TabIndex = 35
        Seksi_asalLabel.Text = "Seksi Asal :"
        '
        'Seksi_tujuanLabel
        '
        Seksi_tujuanLabel.AutoSize = True
        Seksi_tujuanLabel.Location = New System.Drawing.Point(16, 370)
        Seksi_tujuanLabel.Name = "Seksi_tujuanLabel"
        Seksi_tujuanLabel.Size = New System.Drawing.Size(75, 13)
        Seksi_tujuanLabel.TabIndex = 37
        Seksi_tujuanLabel.Text = "Seksi Tujuan :"
        '
        'Drawing_numberLabel
        '
        Drawing_numberLabel.AutoSize = True
        Drawing_numberLabel.Location = New System.Drawing.Point(16, 396)
        Drawing_numberLabel.Name = "Drawing_numberLabel"
        Drawing_numberLabel.Size = New System.Drawing.Size(92, 13)
        Drawing_numberLabel.TabIndex = 39
        Drawing_numberLabel.Text = "Drawing Number :"
        '
        'KatkeretaidLabel
        '
        KatkeretaidLabel.AutoSize = True
        KatkeretaidLabel.Location = New System.Drawing.Point(23, 30)
        KatkeretaidLabel.Name = "KatkeretaidLabel"
        KatkeretaidLabel.Size = New System.Drawing.Size(66, 13)
        KatkeretaidLabel.TabIndex = 40
        KatkeretaidLabel.Text = "ID Kategori :"
        '
        'Format_nokeretaLabel
        '
        Format_nokeretaLabel.AutoSize = True
        Format_nokeretaLabel.Location = New System.Drawing.Point(23, 135)
        Format_nokeretaLabel.Name = "Format_nokeretaLabel"
        Format_nokeretaLabel.Size = New System.Drawing.Size(99, 13)
        Format_nokeretaLabel.TabIndex = 52
        Format_nokeretaLabel.Text = "Format No. Kereta :"
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Location = New System.Drawing.Point(23, 57)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(39, 13)
        NamaseksiLabel.TabIndex = 54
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
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'NamaTextBox
        '
        Me.NamaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "nama", True))
        Me.NamaTextBox.Location = New System.Drawing.Point(128, 80)
        Me.NamaTextBox.Name = "NamaTextBox"
        Me.NamaTextBox.Size = New System.Drawing.Size(152, 20)
        Me.NamaTextBox.TabIndex = 4
        '
        'TmotoridTextBox
        '
        Me.TmotoridTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tmotorid", True))
        Me.TmotoridTextBox.Location = New System.Drawing.Point(128, 106)
        Me.TmotoridTextBox.Name = "TmotoridTextBox"
        Me.TmotoridTextBox.Size = New System.Drawing.Size(152, 20)
        Me.TmotoridTextBox.TabIndex = 6
        '
        'GambarSampingPictureBox
        '
        Me.GambarSampingPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambarsam", True))
        Me.GambarSampingPictureBox.Location = New System.Drawing.Point(377, 240)
        Me.GambarSampingPictureBox.Name = "GambarSampingPictureBox"
        Me.GambarSampingPictureBox.Size = New System.Drawing.Size(100, 50)
        Me.GambarSampingPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarSampingPictureBox.TabIndex = 8
        Me.GambarSampingPictureBox.TabStop = False
        '
        'GambarDepanPictureBox
        '
        Me.GambarDepanPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambardep", True))
        Me.GambarDepanPictureBox.Location = New System.Drawing.Point(529, 240)
        Me.GambarDepanPictureBox.Name = "GambarDepanPictureBox"
        Me.GambarDepanPictureBox.Size = New System.Drawing.Size(100, 50)
        Me.GambarDepanPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarDepanPictureBox.TabIndex = 10
        Me.GambarDepanPictureBox.TabStop = False
        '
        'GambarIsometriPictureBox
        '
        Me.GambarIsometriPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambariso", True))
        Me.GambarIsometriPictureBox.Location = New System.Drawing.Point(676, 240)
        Me.GambarIsometriPictureBox.Name = "GambarIsometriPictureBox"
        Me.GambarIsometriPictureBox.Size = New System.Drawing.Size(100, 50)
        Me.GambarIsometriPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarIsometriPictureBox.TabIndex = 12
        Me.GambarIsometriPictureBox.TabStop = False
        '
        'PanjangTextBox
        '
        Me.PanjangTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "panjang", True))
        Me.PanjangTextBox.Location = New System.Drawing.Point(547, 24)
        Me.PanjangTextBox.Name = "PanjangTextBox"
        Me.PanjangTextBox.Size = New System.Drawing.Size(152, 20)
        Me.PanjangTextBox.TabIndex = 14
        '
        'LebarTextBox
        '
        Me.LebarTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "lebar", True))
        Me.LebarTextBox.Location = New System.Drawing.Point(547, 50)
        Me.LebarTextBox.Name = "LebarTextBox"
        Me.LebarTextBox.Size = New System.Drawing.Size(152, 20)
        Me.LebarTextBox.TabIndex = 16
        '
        'TinggiTextBox
        '
        Me.TinggiTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tinggi", True))
        Me.TinggiTextBox.Location = New System.Drawing.Point(547, 76)
        Me.TinggiTextBox.Name = "TinggiTextBox"
        Me.TinggiTextBox.Size = New System.Drawing.Size(152, 20)
        Me.TinggiTextBox.TabIndex = 18
        '
        'Diameter_cmTextBox
        '
        Me.Diameter_cmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "diameter_cm", True))
        Me.Diameter_cmTextBox.Location = New System.Drawing.Point(547, 159)
        Me.Diameter_cmTextBox.Name = "Diameter_cmTextBox"
        Me.Diameter_cmTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Diameter_cmTextBox.TabIndex = 20
        '
        'Diameter_inchTextBox
        '
        Me.Diameter_inchTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "diameter_inch", True))
        Me.Diameter_inchTextBox.Location = New System.Drawing.Point(547, 185)
        Me.Diameter_inchTextBox.Name = "Diameter_inchTextBox"
        Me.Diameter_inchTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Diameter_inchTextBox.TabIndex = 22
        '
        'Jenis_rodaTextBox
        '
        Me.Jenis_rodaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "jenis_roda", True))
        Me.Jenis_rodaTextBox.Location = New System.Drawing.Point(547, 133)
        Me.Jenis_rodaTextBox.Name = "Jenis_rodaTextBox"
        Me.Jenis_rodaTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Jenis_rodaTextBox.TabIndex = 24
        '
        'Level_stokTextBox
        '
        Me.Level_stokTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "level_stok", True))
        Me.Level_stokTextBox.Location = New System.Drawing.Point(128, 187)
        Me.Level_stokTextBox.Name = "Level_stokTextBox"
        Me.Level_stokTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Level_stokTextBox.TabIndex = 26
        '
        'KapasitasTextBox
        '
        Me.KapasitasTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "kapasitas", True))
        Me.KapasitasTextBox.Location = New System.Drawing.Point(128, 213)
        Me.KapasitasTextBox.Name = "KapasitasTextBox"
        Me.KapasitasTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KapasitasTextBox.TabIndex = 28
        '
        'KebutuhanTextBox
        '
        Me.KebutuhanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "kebutuhan", True))
        Me.KebutuhanTextBox.Location = New System.Drawing.Point(128, 239)
        Me.KebutuhanTextBox.Name = "KebutuhanTextBox"
        Me.KebutuhanTextBox.ReadOnly = True
        Me.KebutuhanTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KebutuhanTextBox.TabIndex = 30
        '
        'Jumlah_aktualTextBox
        '
        Me.Jumlah_aktualTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "jumlah_aktual", True))
        Me.Jumlah_aktualTextBox.Location = New System.Drawing.Point(128, 265)
        Me.Jumlah_aktualTextBox.Name = "Jumlah_aktualTextBox"
        Me.Jumlah_aktualTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Jumlah_aktualTextBox.TabIndex = 32
        '
        'SelisihTextBox
        '
        Me.SelisihTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "selisih", True))
        Me.SelisihTextBox.Location = New System.Drawing.Point(128, 291)
        Me.SelisihTextBox.Name = "SelisihTextBox"
        Me.SelisihTextBox.ReadOnly = True
        Me.SelisihTextBox.Size = New System.Drawing.Size(152, 20)
        Me.SelisihTextBox.TabIndex = 34
        '
        'Seksi_asalTextBox
        '
        Me.Seksi_asalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "asal", True))
        Me.Seksi_asalTextBox.Location = New System.Drawing.Point(128, 341)
        Me.Seksi_asalTextBox.Name = "Seksi_asalTextBox"
        Me.Seksi_asalTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Seksi_asalTextBox.TabIndex = 36
        '
        'Seksi_tujuanTextBox
        '
        Me.Seksi_tujuanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tujuan", True))
        Me.Seksi_tujuanTextBox.Location = New System.Drawing.Point(128, 367)
        Me.Seksi_tujuanTextBox.Name = "Seksi_tujuanTextBox"
        Me.Seksi_tujuanTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Seksi_tujuanTextBox.TabIndex = 38
        '
        'Drawing_numberTextBox
        '
        Me.Drawing_numberTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "drawing_number", True))
        Me.Drawing_numberTextBox.Location = New System.Drawing.Point(128, 393)
        Me.Drawing_numberTextBox.Name = "Drawing_numberTextBox"
        Me.Drawing_numberTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Drawing_numberTextBox.TabIndex = 40
        '
        'PilihGambarIsometriButton
        '
        Me.PilihGambarIsometriButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarIsometriButton.Location = New System.Drawing.Point(685, 310)
        Me.PilihGambarIsometriButton.Name = "PilihGambarIsometriButton"
        Me.PilihGambarIsometriButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarIsometriButton.TabIndex = 44
        Me.PilihGambarIsometriButton.Text = "Pilih Gambar"
        Me.PilihGambarIsometriButton.UseVisualStyleBackColor = True
        '
        'PilihGambarDepanButton
        '
        Me.PilihGambarDepanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarDepanButton.Location = New System.Drawing.Point(538, 310)
        Me.PilihGambarDepanButton.Name = "PilihGambarDepanButton"
        Me.PilihGambarDepanButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarDepanButton.TabIndex = 43
        Me.PilihGambarDepanButton.Text = "Pilih Gambar"
        Me.PilihGambarDepanButton.UseVisualStyleBackColor = True
        '
        'PilihGambarSampingButton
        '
        Me.PilihGambarSampingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.PilihGambarSampingButton.Location = New System.Drawing.Point(385, 310)
        Me.PilihGambarSampingButton.Name = "PilihGambarSampingButton"
        Me.PilihGambarSampingButton.Size = New System.Drawing.Size(82, 27)
        Me.PilihGambarSampingButton.TabIndex = 42
        Me.PilihGambarSampingButton.Text = "Pilih Gambar"
        Me.PilihGambarSampingButton.UseVisualStyleBackColor = True
        '
        'TutupButton
        '
        Me.TutupButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.TutupButton.Location = New System.Drawing.Point(597, 391)
        Me.TutupButton.Name = "TutupButton"
        Me.TutupButton.Size = New System.Drawing.Size(75, 23)
        Me.TutupButton.TabIndex = 46
        Me.TutupButton.Text = "Tutup"
        Me.TutupButton.UseVisualStyleBackColor = True
        '
        'SimpanButton
        '
        Me.SimpanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SimpanButton.Location = New System.Drawing.Point(479, 391)
        Me.SimpanButton.Name = "SimpanButton"
        Me.SimpanButton.Size = New System.Drawing.Size(75, 23)
        Me.SimpanButton.TabIndex = 45
        Me.SimpanButton.Text = "Simpan"
        Me.SimpanButton.UseVisualStyleBackColor = True
        '
        'KatkeretaidTextBox
        '
        Me.KatkeretaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "katkeretaid", True))
        Me.KatkeretaidTextBox.Location = New System.Drawing.Point(128, 27)
        Me.KatkeretaidTextBox.Name = "KatkeretaidTextBox"
        Me.KatkeretaidTextBox.ReadOnly = True
        Me.KatkeretaidTextBox.Size = New System.Drawing.Size(152, 20)
        Me.KatkeretaidTextBox.TabIndex = 48
        '
        'Format_nokeretaTextBox
        '
        Me.Format_nokeretaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "format_nokereta", True))
        Me.Format_nokeretaTextBox.Location = New System.Drawing.Point(128, 132)
        Me.Format_nokeretaTextBox.Name = "Format_nokeretaTextBox"
        Me.Format_nokeretaTextBox.ReadOnly = True
        Me.Format_nokeretaTextBox.Size = New System.Drawing.Size(152, 20)
        Me.Format_nokeretaTextBox.TabIndex = 54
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
        Me.NamaseksiComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.KatKeretaTBBindingSource, "namaseksi", True))
        Me.NamaseksiComboBox.DataSource = Me.SeksiTBBindingSource
        Me.NamaseksiComboBox.DisplayMember = "namaseksi"
        Me.NamaseksiComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NamaseksiComboBox.FormattingEnabled = True
        Me.NamaseksiComboBox.Location = New System.Drawing.Point(128, 53)
        Me.NamaseksiComboBox.Name = "NamaseksiComboBox"
        Me.NamaseksiComboBox.Size = New System.Drawing.Size(152, 21)
        Me.NamaseksiComboBox.TabIndex = 55
        Me.NamaseksiComboBox.ValueMember = "namaseksi"
        '
        'UpdateKatKereta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(814, 440)
        Me.Controls.Add(NamaseksiLabel)
        Me.Controls.Add(Me.NamaseksiComboBox)
        Me.Controls.Add(Me.Format_nokeretaTextBox)
        Me.Controls.Add(Format_nokeretaLabel)
        Me.Controls.Add(Me.KatkeretaidTextBox)
        Me.Controls.Add(Me.SimpanButton)
        Me.Controls.Add(Me.PilihGambarIsometriButton)
        Me.Controls.Add(Me.PilihGambarDepanButton)
        Me.Controls.Add(Me.PilihGambarSampingButton)
        Me.Controls.Add(KatkeretaidLabel)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaTextBox)
        Me.Controls.Add(TmotoridLabel)
        Me.Controls.Add(Me.TmotoridTextBox)
        Me.Controls.Add(GambarsamLabel)
        Me.Controls.Add(GambardepLabel)
        Me.Controls.Add(Me.GambarDepanPictureBox)
        Me.Controls.Add(GambarisoLabel)
        Me.Controls.Add(Me.GambarIsometriPictureBox)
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
        Me.Controls.Add(Me.GambarSampingPictureBox)
        Me.Controls.Add(Me.TutupButton)
        Me.Name = "UpdateKatKereta"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ubah Katalog Kereta"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarSampingPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarDepanPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarIsometriPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents NamaTextBox As TextBox
    Friend WithEvents TmotoridTextBox As TextBox
    Friend WithEvents GambarSampingPictureBox As PictureBox
    Friend WithEvents GambarDepanPictureBox As PictureBox
    Friend WithEvents GambarIsometriPictureBox As PictureBox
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
    Friend WithEvents PilihGambarIsometriButton As Button
    Friend WithEvents PilihGambarDepanButton As Button
    Friend WithEvents PilihGambarSampingButton As Button
    Friend WithEvents TutupButton As Button
    Friend WithEvents SimpanButton As Button
    Friend WithEvents KatkeretaidTextBox As TextBox
    Friend WithEvents Format_nokeretaTextBox As TextBox
    Friend WithEvents SeksiTBBindingSource As BindingSource
    Friend WithEvents SeksiTBTableAdapter As AMADBDataSetTableAdapters.SeksiTBTableAdapter
    Friend WithEvents NamaseksiComboBox As ComboBox
End Class
