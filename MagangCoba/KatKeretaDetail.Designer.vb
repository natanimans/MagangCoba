<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class KatKeretaDetail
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
        Me.Drawing_numberLabel = New System.Windows.Forms.Label()
        Me.Seksi_tujuanLabel = New System.Windows.Forms.Label()
        Me.Seksi_asalLabel = New System.Windows.Forms.Label()
        Me.KekuranganLabel = New System.Windows.Forms.Label()
        Me.Jumlah_aktualLabel = New System.Windows.Forms.Label()
        Me.KebutuhanLabel = New System.Windows.Forms.Label()
        Me.KapasitasLabel = New System.Windows.Forms.Label()
        Me.Level_stokLabel = New System.Windows.Forms.Label()
        Me.Jenis_rodaLabel = New System.Windows.Forms.Label()
        Me.Diameter_inchLabel = New System.Windows.Forms.Label()
        Me.Diameter_cmLabel = New System.Windows.Forms.Label()
        Me.TinggiLabel = New System.Windows.Forms.Label()
        Me.LebarLabel = New System.Windows.Forms.Label()
        Me.PanjangLabel = New System.Windows.Forms.Label()
        Me.GambarsamLabel = New System.Windows.Forms.Label()
        Me.TmotoridLabel = New System.Windows.Forms.Label()
        Me.NamaLabel = New System.Windows.Forms.Label()
        Me.KatkeretaidLabel = New System.Windows.Forms.Label()
        Me.Format_nokeretaLabel = New System.Windows.Forms.Label()
        Me.NamaseksiLabel = New System.Windows.Forms.Label()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.Drawing_numberLabel1 = New System.Windows.Forms.Label()
        Me.Seksi_tujuanLabel1 = New System.Windows.Forms.Label()
        Me.Seksi_asalLabel1 = New System.Windows.Forms.Label()
        Me.SelisihLabel1 = New System.Windows.Forms.Label()
        Me.Jumlah_aktualLabel1 = New System.Windows.Forms.Label()
        Me.KebutuhanLabel1 = New System.Windows.Forms.Label()
        Me.KapasitasLabel1 = New System.Windows.Forms.Label()
        Me.Level_stokLabel1 = New System.Windows.Forms.Label()
        Me.Jenis_rodaLabel1 = New System.Windows.Forms.Label()
        Me.Diameter_inchLabel1 = New System.Windows.Forms.Label()
        Me.Diameter_cmLabel1 = New System.Windows.Forms.Label()
        Me.TinggiLabel1 = New System.Windows.Forms.Label()
        Me.LebarLabel1 = New System.Windows.Forms.Label()
        Me.PanjangLabel1 = New System.Windows.Forms.Label()
        Me.GambarisoPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambardepPictureBox = New System.Windows.Forms.PictureBox()
        Me.GambarsamPictureBox = New System.Windows.Forms.PictureBox()
        Me.TmotoridLabel1 = New System.Windows.Forms.Label()
        Me.NamaLabel1 = New System.Windows.Forms.Label()
        Me.KatkeretaidLabel1 = New System.Windows.Forms.Label()
        Me.Format_nokeretaLabel1 = New System.Windows.Forms.Label()
        Me.NamaseksiLabel1 = New System.Windows.Forms.Label()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarisoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambardepPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GambarsamPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Drawing_numberLabel
        '
        Me.Drawing_numberLabel.AutoSize = True
        Me.Drawing_numberLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Drawing_numberLabel.Location = New System.Drawing.Point(12, 388)
        Me.Drawing_numberLabel.Name = "Drawing_numberLabel"
        Me.Drawing_numberLabel.Size = New System.Drawing.Size(151, 20)
        Me.Drawing_numberLabel.TabIndex = 39
        Me.Drawing_numberLabel.Text = "Drawing Number :"
        '
        'Seksi_tujuanLabel
        '
        Me.Seksi_tujuanLabel.AutoSize = True
        Me.Seksi_tujuanLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Seksi_tujuanLabel.Location = New System.Drawing.Point(12, 365)
        Me.Seksi_tujuanLabel.Name = "Seksi_tujuanLabel"
        Me.Seksi_tujuanLabel.Size = New System.Drawing.Size(122, 20)
        Me.Seksi_tujuanLabel.TabIndex = 37
        Me.Seksi_tujuanLabel.Text = "Seksi Tujuan :"
        '
        'Seksi_asalLabel
        '
        Me.Seksi_asalLabel.AutoSize = True
        Me.Seksi_asalLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Seksi_asalLabel.Location = New System.Drawing.Point(12, 342)
        Me.Seksi_asalLabel.Name = "Seksi_asalLabel"
        Me.Seksi_asalLabel.Size = New System.Drawing.Size(103, 20)
        Me.Seksi_asalLabel.TabIndex = 35
        Me.Seksi_asalLabel.Text = "Seksi Asal :"
        '
        'KekuranganLabel
        '
        Me.KekuranganLabel.AutoSize = True
        Me.KekuranganLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KekuranganLabel.Location = New System.Drawing.Point(12, 303)
        Me.KekuranganLabel.Name = "KekuranganLabel"
        Me.KekuranganLabel.Size = New System.Drawing.Size(72, 20)
        Me.KekuranganLabel.TabIndex = 33
        Me.KekuranganLabel.Text = "Selisih :"
        '
        'Jumlah_aktualLabel
        '
        Me.Jumlah_aktualLabel.AutoSize = True
        Me.Jumlah_aktualLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Jumlah_aktualLabel.Location = New System.Drawing.Point(12, 280)
        Me.Jumlah_aktualLabel.Name = "Jumlah_aktualLabel"
        Me.Jumlah_aktualLabel.Size = New System.Drawing.Size(132, 20)
        Me.Jumlah_aktualLabel.TabIndex = 31
        Me.Jumlah_aktualLabel.Text = "Jumlah Aktual :"
        '
        'KebutuhanLabel
        '
        Me.KebutuhanLabel.AutoSize = True
        Me.KebutuhanLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KebutuhanLabel.Location = New System.Drawing.Point(12, 257)
        Me.KebutuhanLabel.Name = "KebutuhanLabel"
        Me.KebutuhanLabel.Size = New System.Drawing.Size(106, 20)
        Me.KebutuhanLabel.TabIndex = 29
        Me.KebutuhanLabel.Text = "Kebutuhan :"
        '
        'KapasitasLabel
        '
        Me.KapasitasLabel.AutoSize = True
        Me.KapasitasLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KapasitasLabel.Location = New System.Drawing.Point(12, 234)
        Me.KapasitasLabel.Name = "KapasitasLabel"
        Me.KapasitasLabel.Size = New System.Drawing.Size(98, 20)
        Me.KapasitasLabel.TabIndex = 27
        Me.KapasitasLabel.Text = "Kapasitas :"
        '
        'Level_stokLabel
        '
        Me.Level_stokLabel.AutoSize = True
        Me.Level_stokLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Level_stokLabel.Location = New System.Drawing.Point(12, 211)
        Me.Level_stokLabel.Name = "Level_stokLabel"
        Me.Level_stokLabel.Size = New System.Drawing.Size(98, 20)
        Me.Level_stokLabel.TabIndex = 25
        Me.Level_stokLabel.Text = "Level Stok:"
        '
        'Jenis_rodaLabel
        '
        Me.Jenis_rodaLabel.AutoSize = True
        Me.Jenis_rodaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Jenis_rodaLabel.Location = New System.Drawing.Point(711, 22)
        Me.Jenis_rodaLabel.Name = "Jenis_rodaLabel"
        Me.Jenis_rodaLabel.Size = New System.Drawing.Size(104, 20)
        Me.Jenis_rodaLabel.TabIndex = 23
        Me.Jenis_rodaLabel.Text = "Jenis Roda:"
        '
        'Diameter_inchLabel
        '
        Me.Diameter_inchLabel.AutoSize = True
        Me.Diameter_inchLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Diameter_inchLabel.Location = New System.Drawing.Point(711, 68)
        Me.Diameter_inchLabel.Name = "Diameter_inchLabel"
        Me.Diameter_inchLabel.Size = New System.Drawing.Size(142, 20)
        Me.Diameter_inchLabel.TabIndex = 21
        Me.Diameter_inchLabel.Text = "Diameter (inch) :"
        '
        'Diameter_cmLabel
        '
        Me.Diameter_cmLabel.AutoSize = True
        Me.Diameter_cmLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Diameter_cmLabel.Location = New System.Drawing.Point(711, 45)
        Me.Diameter_cmLabel.Name = "Diameter_cmLabel"
        Me.Diameter_cmLabel.Size = New System.Drawing.Size(132, 20)
        Me.Diameter_cmLabel.TabIndex = 19
        Me.Diameter_cmLabel.Text = "Diameter (cm) :"
        '
        'TinggiLabel
        '
        Me.TinggiLabel.AutoSize = True
        Me.TinggiLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TinggiLabel.Location = New System.Drawing.Point(421, 68)
        Me.TinggiLabel.Name = "TinggiLabel"
        Me.TinggiLabel.Size = New System.Drawing.Size(99, 20)
        Me.TinggiLabel.TabIndex = 17
        Me.TinggiLabel.Text = "Tinggi MH :"
        '
        'LebarLabel
        '
        Me.LebarLabel.AutoSize = True
        Me.LebarLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LebarLabel.Location = New System.Drawing.Point(421, 45)
        Me.LebarLabel.Name = "LebarLabel"
        Me.LebarLabel.Size = New System.Drawing.Size(97, 20)
        Me.LebarLabel.TabIndex = 15
        Me.LebarLabel.Text = "Lebar MH :"
        '
        'PanjangLabel
        '
        Me.PanjangLabel.AutoSize = True
        Me.PanjangLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanjangLabel.Location = New System.Drawing.Point(421, 22)
        Me.PanjangLabel.Name = "PanjangLabel"
        Me.PanjangLabel.Size = New System.Drawing.Size(116, 20)
        Me.PanjangLabel.TabIndex = 13
        Me.PanjangLabel.Text = "Panjang MH :"
        '
        'GambarsamLabel
        '
        Me.GambarsamLabel.AutoSize = True
        Me.GambarsamLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GambarsamLabel.Location = New System.Drawing.Point(629, 185)
        Me.GambarsamLabel.Name = "GambarsamLabel"
        Me.GambarsamLabel.Size = New System.Drawing.Size(56, 20)
        Me.GambarsamLabel.TabIndex = 7
        Me.GambarsamLabel.Text = "Foto :"
        '
        'TmotoridLabel
        '
        Me.TmotoridLabel.AutoSize = True
        Me.TmotoridLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TmotoridLabel.Location = New System.Drawing.Point(12, 127)
        Me.TmotoridLabel.Name = "TmotoridLabel"
        Me.TmotoridLabel.Size = New System.Drawing.Size(104, 20)
        Me.TmotoridLabel.TabIndex = 5
        Me.TmotoridLabel.Text = "Tipe Motor :"
        '
        'NamaLabel
        '
        Me.NamaLabel.AutoSize = True
        Me.NamaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NamaLabel.Location = New System.Drawing.Point(12, 68)
        Me.NamaLabel.Name = "NamaLabel"
        Me.NamaLabel.Size = New System.Drawing.Size(97, 20)
        Me.NamaLabel.TabIndex = 3
        Me.NamaLabel.Text = "Nama MH :"
        '
        'KatkeretaidLabel
        '
        Me.KatkeretaidLabel.AutoSize = True
        Me.KatkeretaidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KatkeretaidLabel.Location = New System.Drawing.Point(12, 22)
        Me.KatkeretaidLabel.Name = "KatkeretaidLabel"
        Me.KatkeretaidLabel.Size = New System.Drawing.Size(104, 20)
        Me.KatkeretaidLabel.TabIndex = 1
        Me.KatkeretaidLabel.Text = "ID Katalog :"
        '
        'Format_nokeretaLabel
        '
        Me.Format_nokeretaLabel.AutoSize = True
        Me.Format_nokeretaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Format_nokeretaLabel.Location = New System.Drawing.Point(12, 150)
        Me.Format_nokeretaLabel.Name = "Format_nokeretaLabel"
        Me.Format_nokeretaLabel.Size = New System.Drawing.Size(166, 20)
        Me.Format_nokeretaLabel.TabIndex = 40
        Me.Format_nokeretaLabel.Text = "Format No. Kereta :"
        '
        'NamaseksiLabel
        '
        Me.NamaseksiLabel.AutoSize = True
        Me.NamaseksiLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamaseksiLabel.Location = New System.Drawing.Point(12, 45)
        Me.NamaseksiLabel.Name = "NamaseksiLabel"
        Me.NamaseksiLabel.Size = New System.Drawing.Size(63, 20)
        Me.NamaseksiLabel.TabIndex = 41
        Me.NamaseksiLabel.Text = "Seksi :"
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
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Drawing_numberLabel1
        '
        Me.Drawing_numberLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "drawing_number", True))
        Me.Drawing_numberLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Drawing_numberLabel1.Location = New System.Drawing.Point(184, 388)
        Me.Drawing_numberLabel1.Name = "Drawing_numberLabel1"
        Me.Drawing_numberLabel1.Size = New System.Drawing.Size(173, 23)
        Me.Drawing_numberLabel1.TabIndex = 40
        Me.Drawing_numberLabel1.Text = "Label1"
        '
        'Seksi_tujuanLabel1
        '
        Me.Seksi_tujuanLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tujuan", True))
        Me.Seksi_tujuanLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Seksi_tujuanLabel1.Location = New System.Drawing.Point(184, 365)
        Me.Seksi_tujuanLabel1.Name = "Seksi_tujuanLabel1"
        Me.Seksi_tujuanLabel1.Size = New System.Drawing.Size(173, 23)
        Me.Seksi_tujuanLabel1.TabIndex = 38
        Me.Seksi_tujuanLabel1.Text = "Label1"
        '
        'Seksi_asalLabel1
        '
        Me.Seksi_asalLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "asal", True))
        Me.Seksi_asalLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Seksi_asalLabel1.Location = New System.Drawing.Point(184, 342)
        Me.Seksi_asalLabel1.Name = "Seksi_asalLabel1"
        Me.Seksi_asalLabel1.Size = New System.Drawing.Size(173, 23)
        Me.Seksi_asalLabel1.TabIndex = 36
        Me.Seksi_asalLabel1.Text = "Label1"
        '
        'SelisihLabel1
        '
        Me.SelisihLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "selisih", True))
        Me.SelisihLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SelisihLabel1.Location = New System.Drawing.Point(184, 303)
        Me.SelisihLabel1.Name = "SelisihLabel1"
        Me.SelisihLabel1.Size = New System.Drawing.Size(173, 23)
        Me.SelisihLabel1.TabIndex = 34
        Me.SelisihLabel1.Text = "Label1"
        '
        'Jumlah_aktualLabel1
        '
        Me.Jumlah_aktualLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "jumlah_aktual", True))
        Me.Jumlah_aktualLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Jumlah_aktualLabel1.Location = New System.Drawing.Point(184, 280)
        Me.Jumlah_aktualLabel1.Name = "Jumlah_aktualLabel1"
        Me.Jumlah_aktualLabel1.Size = New System.Drawing.Size(173, 23)
        Me.Jumlah_aktualLabel1.TabIndex = 32
        Me.Jumlah_aktualLabel1.Text = "Label1"
        '
        'KebutuhanLabel1
        '
        Me.KebutuhanLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "kebutuhan", True))
        Me.KebutuhanLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KebutuhanLabel1.Location = New System.Drawing.Point(184, 257)
        Me.KebutuhanLabel1.Name = "KebutuhanLabel1"
        Me.KebutuhanLabel1.Size = New System.Drawing.Size(173, 23)
        Me.KebutuhanLabel1.TabIndex = 30
        Me.KebutuhanLabel1.Text = "Label1"
        '
        'KapasitasLabel1
        '
        Me.KapasitasLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "kapasitas", True))
        Me.KapasitasLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KapasitasLabel1.Location = New System.Drawing.Point(184, 234)
        Me.KapasitasLabel1.Name = "KapasitasLabel1"
        Me.KapasitasLabel1.Size = New System.Drawing.Size(173, 23)
        Me.KapasitasLabel1.TabIndex = 28
        Me.KapasitasLabel1.Text = "Label1"
        '
        'Level_stokLabel1
        '
        Me.Level_stokLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "level_stok", True))
        Me.Level_stokLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Level_stokLabel1.Location = New System.Drawing.Point(184, 211)
        Me.Level_stokLabel1.Name = "Level_stokLabel1"
        Me.Level_stokLabel1.Size = New System.Drawing.Size(173, 23)
        Me.Level_stokLabel1.TabIndex = 26
        Me.Level_stokLabel1.Text = "Label1"
        '
        'Jenis_rodaLabel1
        '
        Me.Jenis_rodaLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "jenis_roda", True))
        Me.Jenis_rodaLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Jenis_rodaLabel1.Location = New System.Drawing.Point(854, 22)
        Me.Jenis_rodaLabel1.Name = "Jenis_rodaLabel1"
        Me.Jenis_rodaLabel1.Size = New System.Drawing.Size(100, 23)
        Me.Jenis_rodaLabel1.TabIndex = 24
        Me.Jenis_rodaLabel1.Text = "Label1"
        '
        'Diameter_inchLabel1
        '
        Me.Diameter_inchLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "diameter_inch", True))
        Me.Diameter_inchLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Diameter_inchLabel1.Location = New System.Drawing.Point(854, 68)
        Me.Diameter_inchLabel1.Name = "Diameter_inchLabel1"
        Me.Diameter_inchLabel1.Size = New System.Drawing.Size(100, 23)
        Me.Diameter_inchLabel1.TabIndex = 22
        Me.Diameter_inchLabel1.Text = "Label1"
        '
        'Diameter_cmLabel1
        '
        Me.Diameter_cmLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "diameter_cm", True))
        Me.Diameter_cmLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Diameter_cmLabel1.Location = New System.Drawing.Point(854, 45)
        Me.Diameter_cmLabel1.Name = "Diameter_cmLabel1"
        Me.Diameter_cmLabel1.Size = New System.Drawing.Size(100, 23)
        Me.Diameter_cmLabel1.TabIndex = 20
        Me.Diameter_cmLabel1.Text = "Label1"
        '
        'TinggiLabel1
        '
        Me.TinggiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tinggi", True))
        Me.TinggiLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TinggiLabel1.Location = New System.Drawing.Point(543, 68)
        Me.TinggiLabel1.Name = "TinggiLabel1"
        Me.TinggiLabel1.Size = New System.Drawing.Size(100, 23)
        Me.TinggiLabel1.TabIndex = 18
        Me.TinggiLabel1.Text = "Label1"
        '
        'LebarLabel1
        '
        Me.LebarLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "lebar", True))
        Me.LebarLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LebarLabel1.Location = New System.Drawing.Point(543, 45)
        Me.LebarLabel1.Name = "LebarLabel1"
        Me.LebarLabel1.Size = New System.Drawing.Size(100, 23)
        Me.LebarLabel1.TabIndex = 16
        Me.LebarLabel1.Text = "Label1"
        '
        'PanjangLabel1
        '
        Me.PanjangLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "panjang", True))
        Me.PanjangLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanjangLabel1.Location = New System.Drawing.Point(543, 22)
        Me.PanjangLabel1.Name = "PanjangLabel1"
        Me.PanjangLabel1.Size = New System.Drawing.Size(100, 23)
        Me.PanjangLabel1.TabIndex = 14
        Me.PanjangLabel1.Text = "Label1"
        '
        'GambarisoPictureBox
        '
        Me.GambarisoPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambariso", True))
        Me.GambarisoPictureBox.Location = New System.Drawing.Point(771, 220)
        Me.GambarisoPictureBox.Name = "GambarisoPictureBox"
        Me.GambarisoPictureBox.Size = New System.Drawing.Size(198, 191)
        Me.GambarisoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarisoPictureBox.TabIndex = 12
        Me.GambarisoPictureBox.TabStop = False
        '
        'GambardepPictureBox
        '
        Me.GambardepPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambardep", True))
        Me.GambardepPictureBox.Location = New System.Drawing.Point(567, 220)
        Me.GambardepPictureBox.Name = "GambardepPictureBox"
        Me.GambardepPictureBox.Size = New System.Drawing.Size(198, 191)
        Me.GambardepPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambardepPictureBox.TabIndex = 10
        Me.GambardepPictureBox.TabStop = False
        '
        'GambarsamPictureBox
        '
        Me.GambarsamPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("ImageLocation", Me.KatKeretaTBBindingSource, "gambarsam", True))
        Me.GambarsamPictureBox.Location = New System.Drawing.Point(363, 220)
        Me.GambarsamPictureBox.Name = "GambarsamPictureBox"
        Me.GambarsamPictureBox.Size = New System.Drawing.Size(198, 191)
        Me.GambarsamPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.GambarsamPictureBox.TabIndex = 8
        Me.GambarsamPictureBox.TabStop = False
        '
        'TmotoridLabel1
        '
        Me.TmotoridLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "tmotorid", True))
        Me.TmotoridLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TmotoridLabel1.Location = New System.Drawing.Point(184, 127)
        Me.TmotoridLabel1.Name = "TmotoridLabel1"
        Me.TmotoridLabel1.Size = New System.Drawing.Size(232, 23)
        Me.TmotoridLabel1.TabIndex = 6
        Me.TmotoridLabel1.Text = "Label1"
        '
        'NamaLabel1
        '
        Me.NamaLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "nama", True))
        Me.NamaLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NamaLabel1.Location = New System.Drawing.Point(184, 68)
        Me.NamaLabel1.Name = "NamaLabel1"
        Me.NamaLabel1.Size = New System.Drawing.Size(232, 43)
        Me.NamaLabel1.TabIndex = 4
        Me.NamaLabel1.Text = "Label1"
        '
        'KatkeretaidLabel1
        '
        Me.KatkeretaidLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "katkeretaid", True))
        Me.KatkeretaidLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KatkeretaidLabel1.Location = New System.Drawing.Point(184, 22)
        Me.KatkeretaidLabel1.Name = "KatkeretaidLabel1"
        Me.KatkeretaidLabel1.Size = New System.Drawing.Size(232, 23)
        Me.KatkeretaidLabel1.TabIndex = 2
        Me.KatkeretaidLabel1.Text = "Label1"
        '
        'Format_nokeretaLabel1
        '
        Me.Format_nokeretaLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "format_nokereta", True))
        Me.Format_nokeretaLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Format_nokeretaLabel1.Location = New System.Drawing.Point(184, 150)
        Me.Format_nokeretaLabel1.Name = "Format_nokeretaLabel1"
        Me.Format_nokeretaLabel1.Size = New System.Drawing.Size(232, 55)
        Me.Format_nokeretaLabel1.TabIndex = 41
        Me.Format_nokeretaLabel1.Text = "Label1"
        '
        'NamaseksiLabel1
        '
        Me.NamaseksiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.KatKeretaTBBindingSource, "namaseksi", True))
        Me.NamaseksiLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamaseksiLabel1.Location = New System.Drawing.Point(184, 45)
        Me.NamaseksiLabel1.Name = "NamaseksiLabel1"
        Me.NamaseksiLabel1.Size = New System.Drawing.Size(232, 23)
        Me.NamaseksiLabel1.TabIndex = 42
        Me.NamaseksiLabel1.Text = "Label1"
        '
        'KatKeretaDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(989, 426)
        Me.Controls.Add(Me.NamaseksiLabel)
        Me.Controls.Add(Me.NamaseksiLabel1)
        Me.Controls.Add(Me.Format_nokeretaLabel)
        Me.Controls.Add(Me.Format_nokeretaLabel1)
        Me.Controls.Add(Me.KatkeretaidLabel)
        Me.Controls.Add(Me.KatkeretaidLabel1)
        Me.Controls.Add(Me.NamaLabel)
        Me.Controls.Add(Me.NamaLabel1)
        Me.Controls.Add(Me.TmotoridLabel)
        Me.Controls.Add(Me.TmotoridLabel1)
        Me.Controls.Add(Me.GambarsamLabel)
        Me.Controls.Add(Me.GambarsamPictureBox)
        Me.Controls.Add(Me.GambardepPictureBox)
        Me.Controls.Add(Me.GambarisoPictureBox)
        Me.Controls.Add(Me.PanjangLabel)
        Me.Controls.Add(Me.PanjangLabel1)
        Me.Controls.Add(Me.LebarLabel)
        Me.Controls.Add(Me.LebarLabel1)
        Me.Controls.Add(Me.TinggiLabel)
        Me.Controls.Add(Me.TinggiLabel1)
        Me.Controls.Add(Me.Diameter_cmLabel)
        Me.Controls.Add(Me.Diameter_cmLabel1)
        Me.Controls.Add(Me.Diameter_inchLabel)
        Me.Controls.Add(Me.Diameter_inchLabel1)
        Me.Controls.Add(Me.Jenis_rodaLabel)
        Me.Controls.Add(Me.Jenis_rodaLabel1)
        Me.Controls.Add(Me.Level_stokLabel)
        Me.Controls.Add(Me.Level_stokLabel1)
        Me.Controls.Add(Me.KapasitasLabel)
        Me.Controls.Add(Me.KapasitasLabel1)
        Me.Controls.Add(Me.KebutuhanLabel)
        Me.Controls.Add(Me.KebutuhanLabel1)
        Me.Controls.Add(Me.Jumlah_aktualLabel)
        Me.Controls.Add(Me.Jumlah_aktualLabel1)
        Me.Controls.Add(Me.KekuranganLabel)
        Me.Controls.Add(Me.SelisihLabel1)
        Me.Controls.Add(Me.Seksi_asalLabel)
        Me.Controls.Add(Me.Seksi_asalLabel1)
        Me.Controls.Add(Me.Seksi_tujuanLabel)
        Me.Controls.Add(Me.Seksi_tujuanLabel1)
        Me.Controls.Add(Me.Drawing_numberLabel)
        Me.Controls.Add(Me.Drawing_numberLabel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "KatKeretaDetail"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Katalog Kereta Detail"
        Me.TopMost = True
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarisoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambardepPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GambarsamPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents Drawing_numberLabel1 As Label
    Friend WithEvents Seksi_tujuanLabel1 As Label
    Friend WithEvents Seksi_asalLabel1 As Label
    Friend WithEvents SelisihLabel1 As Label
    Friend WithEvents Jumlah_aktualLabel1 As Label
    Friend WithEvents KebutuhanLabel1 As Label
    Friend WithEvents KapasitasLabel1 As Label
    Friend WithEvents Level_stokLabel1 As Label
    Friend WithEvents Jenis_rodaLabel1 As Label
    Friend WithEvents Diameter_inchLabel1 As Label
    Friend WithEvents Diameter_cmLabel1 As Label
    Friend WithEvents TinggiLabel1 As Label
    Friend WithEvents LebarLabel1 As Label
    Friend WithEvents PanjangLabel1 As Label
    Friend WithEvents GambarisoPictureBox As PictureBox
    Friend WithEvents GambardepPictureBox As PictureBox
    Friend WithEvents GambarsamPictureBox As PictureBox
    Friend WithEvents TmotoridLabel1 As Label
    Friend WithEvents NamaLabel1 As Label
    Friend WithEvents KatkeretaidLabel1 As Label
    Friend WithEvents Format_nokeretaLabel1 As Label
    Friend WithEvents NamaseksiLabel1 As Label
    Friend WithEvents Drawing_numberLabel As Label
    Friend WithEvents Seksi_tujuanLabel As Label
    Friend WithEvents Seksi_asalLabel As Label
    Friend WithEvents KekuranganLabel As Label
    Friend WithEvents Jumlah_aktualLabel As Label
    Friend WithEvents KebutuhanLabel As Label
    Friend WithEvents KapasitasLabel As Label
    Friend WithEvents Level_stokLabel As Label
    Friend WithEvents Jenis_rodaLabel As Label
    Friend WithEvents Diameter_inchLabel As Label
    Friend WithEvents Diameter_cmLabel As Label
    Friend WithEvents TinggiLabel As Label
    Friend WithEvents LebarLabel As Label
    Friend WithEvents PanjangLabel As Label
    Friend WithEvents GambarsamLabel As Label
    Friend WithEvents TmotoridLabel As Label
    Friend WithEvents NamaLabel As Label
    Friend WithEvents KatkeretaidLabel As Label
    Friend WithEvents Format_nokeretaLabel As Label
    Friend WithEvents NamaseksiLabel As Label
End Class
