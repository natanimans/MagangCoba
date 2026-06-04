<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Kereta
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.InputBaruButton = New System.Windows.Forms.Button()
        Me.KeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.KeretaidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.namaseksi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KatkeretaidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NamaDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QrcodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.last_audit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.last_maintenance = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.last_judgement = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Hapus = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.history = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.KeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.KatKeretaTBBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.KeretaTBDataGridView1 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KeretaTBBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.KeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KeretaTBTableAdapter()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.selisih = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KatKeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.CariButton = New System.Windows.Forms.Button()
        Me.FilterComboBox = New System.Windows.Forms.ComboBox()
        Me.FilterTextBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.KategoriComboBox = New System.Windows.Forms.ComboBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1387, 53)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Daftar Material Handling"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'InputBaruButton
        '
        Me.InputBaruButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InputBaruButton.Location = New System.Drawing.Point(12, 91)
        Me.InputBaruButton.Name = "InputBaruButton"
        Me.InputBaruButton.Size = New System.Drawing.Size(85, 58)
        Me.InputBaruButton.TabIndex = 2
        Me.InputBaruButton.Text = "Tambah"
        Me.InputBaruButton.UseVisualStyleBackColor = True
        '
        'KeretaTBDataGridView
        '
        Me.KeretaTBDataGridView.AllowUserToAddRows = False
        Me.KeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KeretaTBDataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KeretaTBDataGridView.AutoGenerateColumns = False
        Me.KeretaTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.KeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.KeretaidDataGridViewTextBoxColumn, Me.namaseksi, Me.KatkeretaidDataGridViewTextBoxColumn, Me.NamaDataGridViewTextBoxColumn, Me.QrcodeDataGridViewTextBoxColumn, Me.last_audit, Me.last_maintenance, Me.last_judgement, Me.Hapus, Me.history})
        Me.KeretaTBDataGridView.DataSource = Me.KeretaTBBindingSource
        Me.KeretaTBDataGridView.Location = New System.Drawing.Point(-2, 155)
        Me.KeretaTBDataGridView.Name = "KeretaTBDataGridView"
        Me.KeretaTBDataGridView.ReadOnly = True
        Me.KeretaTBDataGridView.Size = New System.Drawing.Size(1389, 657)
        Me.KeretaTBDataGridView.TabIndex = 3
        '
        'KeretaidDataGridViewTextBoxColumn
        '
        Me.KeretaidDataGridViewTextBoxColumn.DataPropertyName = "keretaid"
        Me.KeretaidDataGridViewTextBoxColumn.HeaderText = "Material Handling ID"
        Me.KeretaidDataGridViewTextBoxColumn.Name = "KeretaidDataGridViewTextBoxColumn"
        Me.KeretaidDataGridViewTextBoxColumn.ReadOnly = True
        '
        'namaseksi
        '
        Me.namaseksi.DataPropertyName = "namaseksi"
        Me.namaseksi.HeaderText = "Seksi"
        Me.namaseksi.Name = "namaseksi"
        Me.namaseksi.ReadOnly = True
        '
        'KatkeretaidDataGridViewTextBoxColumn
        '
        Me.KatkeretaidDataGridViewTextBoxColumn.DataPropertyName = "katkeretaid"
        Me.KatkeretaidDataGridViewTextBoxColumn.HeaderText = "Kategori ID"
        Me.KatkeretaidDataGridViewTextBoxColumn.Name = "KatkeretaidDataGridViewTextBoxColumn"
        Me.KatkeretaidDataGridViewTextBoxColumn.ReadOnly = True
        '
        'NamaDataGridViewTextBoxColumn
        '
        Me.NamaDataGridViewTextBoxColumn.DataPropertyName = "nama"
        Me.NamaDataGridViewTextBoxColumn.HeaderText = "Nama"
        Me.NamaDataGridViewTextBoxColumn.Name = "NamaDataGridViewTextBoxColumn"
        Me.NamaDataGridViewTextBoxColumn.ReadOnly = True
        '
        'QrcodeDataGridViewTextBoxColumn
        '
        Me.QrcodeDataGridViewTextBoxColumn.DataPropertyName = "qrcode"
        Me.QrcodeDataGridViewTextBoxColumn.HeaderText = "QR Code"
        Me.QrcodeDataGridViewTextBoxColumn.Name = "QrcodeDataGridViewTextBoxColumn"
        Me.QrcodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.QrcodeDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QrcodeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.QrcodeDataGridViewTextBoxColumn.Text = "QR Code"
        Me.QrcodeDataGridViewTextBoxColumn.UseColumnTextForButtonValue = True
        '
        'last_audit
        '
        Me.last_audit.DataPropertyName = "last_audit"
        Me.last_audit.HeaderText = "Last Audit"
        Me.last_audit.Name = "last_audit"
        Me.last_audit.ReadOnly = True
        '
        'last_maintenance
        '
        Me.last_maintenance.DataPropertyName = "last_maintenance"
        Me.last_maintenance.HeaderText = "Last Maintenance"
        Me.last_maintenance.Name = "last_maintenance"
        Me.last_maintenance.ReadOnly = True
        '
        'last_judgement
        '
        Me.last_judgement.DataPropertyName = "last_judgement"
        Me.last_judgement.HeaderText = "Last Judgement"
        Me.last_judgement.Name = "last_judgement"
        Me.last_judgement.ReadOnly = True
        '
        'Hapus
        '
        Me.Hapus.HeaderText = "Hapus"
        Me.Hapus.Name = "Hapus"
        Me.Hapus.ReadOnly = True
        Me.Hapus.Text = "Hapus"
        Me.Hapus.UseColumnTextForButtonValue = True
        '
        'history
        '
        Me.history.HeaderText = "History"
        Me.history.Name = "history"
        Me.history.ReadOnly = True
        Me.history.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.history.Text = "History"
        Me.history.UseColumnTextForButtonValue = True
        '
        'KeretaTBBindingSource
        '
        Me.KeretaTBBindingSource.DataMember = "KeretaTB"
        Me.KeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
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
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KatKeretaTBTableAdapter
        '
        Me.KatKeretaTBTableAdapter.ClearBeforeFill = True
        '
        'KatKeretaTBBindingSource1
        '
        Me.KatKeretaTBBindingSource1.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource1.DataSource = Me.AMADBDataSet
        '
        'KeretaTBDataGridView1
        '
        Me.KeretaTBDataGridView1.AllowUserToAddRows = False
        Me.KeretaTBDataGridView1.AllowUserToDeleteRows = False
        Me.KeretaTBDataGridView1.AutoGenerateColumns = False
        Me.KeretaTBDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KeretaTBDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28})
        Me.KeretaTBDataGridView1.DataSource = Me.KeretaTBBindingSource1
        Me.KeretaTBDataGridView1.Location = New System.Drawing.Point(389, 376)
        Me.KeretaTBDataGridView1.Name = "KeretaTBDataGridView1"
        Me.KeretaTBDataGridView1.ReadOnly = True
        Me.KeretaTBDataGridView1.Size = New System.Drawing.Size(10, 10)
        Me.KeretaTBDataGridView1.TabIndex = 8
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn25.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn26.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "qrcode"
        Me.DataGridViewTextBoxColumn27.HeaderText = "qrcode"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "last_judgement"
        Me.DataGridViewTextBoxColumn28.HeaderText = "last_judgement"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'KeretaTBBindingSource1
        '
        Me.KeretaTBBindingSource1.DataMember = "KeretaTB"
        Me.KeretaTBBindingSource1.DataSource = Me.AMADBDataSet
        '
        'KeretaTBTableAdapter
        '
        Me.KeretaTBTableAdapter.ClearBeforeFill = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "drawing_number"
        Me.DataGridViewTextBoxColumn24.HeaderText = "drawing_number"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        '
        'selisih
        '
        Me.selisih.DataPropertyName = "selisih"
        Me.selisih.HeaderText = "selisih"
        Me.selisih.Name = "selisih"
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn20.HeaderText = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "kebutuhan"
        Me.DataGridViewTextBoxColumn19.HeaderText = "kebutuhan"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "kapasitas"
        Me.DataGridViewTextBoxColumn18.HeaderText = "kapasitas"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "level_stok"
        Me.DataGridViewTextBoxColumn17.HeaderText = "level_stok"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "jenis_roda"
        Me.DataGridViewTextBoxColumn16.HeaderText = "jenis_roda"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "diameter_inch"
        Me.DataGridViewTextBoxColumn15.HeaderText = "diameter_inch"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "diameter_cm"
        Me.DataGridViewTextBoxColumn14.HeaderText = "diameter_cm"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "tinggi"
        Me.DataGridViewTextBoxColumn13.HeaderText = "tinggi"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "lebar"
        Me.DataGridViewTextBoxColumn12.HeaderText = "lebar"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "panjang"
        Me.DataGridViewTextBoxColumn11.HeaderText = "panjang"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "gambariso"
        Me.DataGridViewTextBoxColumn10.HeaderText = "gambariso"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "gambardep"
        Me.DataGridViewTextBoxColumn9.HeaderText = "gambardep"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "gambarsam"
        Me.DataGridViewTextBoxColumn8.HeaderText = "gambarsam"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "tmotorid"
        Me.DataGridViewTextBoxColumn7.HeaderText = "tmotorid"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn6.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn5.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'KatKeretaTBDataGridView
        '
        Me.KatKeretaTBDataGridView.AllowUserToAddRows = False
        Me.KatKeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KatKeretaTBDataGridView.AutoGenerateColumns = False
        Me.KatKeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KatKeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.selisih, Me.DataGridViewTextBoxColumn24})
        Me.KatKeretaTBDataGridView.DataSource = Me.KatKeretaTBBindingSource1
        Me.KatKeretaTBDataGridView.Location = New System.Drawing.Point(116, 549)
        Me.KatKeretaTBDataGridView.Name = "KatKeretaTBDataGridView"
        Me.KatKeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KatKeretaTBDataGridView.TabIndex = 8
        '
        'CariButton
        '
        Me.CariButton.BackColor = System.Drawing.SystemColors.Control
        Me.CariButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CariButton.Location = New System.Drawing.Point(437, 15)
        Me.CariButton.Name = "CariButton"
        Me.CariButton.Size = New System.Drawing.Size(75, 23)
        Me.CariButton.TabIndex = 4
        Me.CariButton.Text = "Cari"
        Me.CariButton.UseVisualStyleBackColor = False
        Me.CariButton.Visible = False
        '
        'FilterComboBox
        '
        Me.FilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.FilterComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FilterComboBox.FormattingEnabled = True
        Me.FilterComboBox.Items.AddRange(New Object() {"ID Material Handling", "Katalog"})
        Me.FilterComboBox.Location = New System.Drawing.Point(10, 17)
        Me.FilterComboBox.Name = "FilterComboBox"
        Me.FilterComboBox.Size = New System.Drawing.Size(121, 21)
        Me.FilterComboBox.TabIndex = 6
        '
        'FilterTextBox
        '
        Me.FilterTextBox.Location = New System.Drawing.Point(137, 17)
        Me.FilterTextBox.Name = "FilterTextBox"
        Me.FilterTextBox.Size = New System.Drawing.Size(175, 20)
        Me.FilterTextBox.TabIndex = 5
        Me.FilterTextBox.Visible = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.KategoriComboBox)
        Me.Panel1.Location = New System.Drawing.Point(137, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(276, 48)
        Me.Panel1.TabIndex = 8
        Me.Panel1.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(3, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(260, 24)
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "Kategori Tidak Ditemukan!!"
        Me.Label4.Visible = False
        '
        'KategoriComboBox
        '
        Me.KategoriComboBox.DataSource = Me.KatKeretaTBBindingSource
        Me.KategoriComboBox.DisplayMember = "nama"
        Me.KategoriComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.KategoriComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.KategoriComboBox.FormattingEnabled = True
        Me.KategoriComboBox.Location = New System.Drawing.Point(3, 14)
        Me.KategoriComboBox.Name = "KategoriComboBox"
        Me.KategoriComboBox.Size = New System.Drawing.Size(267, 21)
        Me.KategoriComboBox.TabIndex = 7
        Me.KategoriComboBox.ValueMember = "nama"
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.DimGray
        Me.Panel2.Controls.Add(Me.Panel1)
        Me.Panel2.Controls.Add(Me.FilterTextBox)
        Me.Panel2.Controls.Add(Me.FilterComboBox)
        Me.Panel2.Controls.Add(Me.CariButton)
        Me.Panel2.Location = New System.Drawing.Point(849, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(526, 56)
        Me.Panel2.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(861, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 20)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Filter"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(995, 130)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(380, 22)
        Me.Label3.TabIndex = 22
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Kereta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1387, 812)
        Me.Controls.Add(Me.KeretaTBDataGridView)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.InputBaruButton)
        Me.Controls.Add(Me.KatKeretaTBDataGridView)
        Me.Controls.Add(Me.KeretaTBDataGridView1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Kereta"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Material Handling"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents InputBaruButton As Button
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents KeretaTBDataGridView As DataGridView
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents KatKeretaTBBindingSource1 As BindingSource
    Friend WithEvents KeretaTBDataGridView1 As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn25 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As DataGridViewTextBoxColumn
    Friend WithEvents KeretaTBBindingSource1 As BindingSource
    Friend WithEvents KeretaTBBindingSource As BindingSource
    Friend WithEvents KeretaTBTableAdapter As AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents selisih As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents KatKeretaTBDataGridView As DataGridView
    Friend WithEvents CariButton As Button
    Friend WithEvents FilterComboBox As ComboBox
    Friend WithEvents FilterTextBox As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents KategoriComboBox As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents KeretaidDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents namaseksi As DataGridViewTextBoxColumn
    Friend WithEvents KatkeretaidDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NamaDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents QrcodeDataGridViewTextBoxColumn As DataGridViewButtonColumn
    Friend WithEvents last_audit As DataGridViewTextBoxColumn
    Friend WithEvents last_maintenance As DataGridViewTextBoxColumn
    Friend WithEvents last_judgement As DataGridViewTextBoxColumn
    Friend WithEvents Hapus As DataGridViewButtonColumn
    Friend WithEvents history As DataGridViewButtonColumn
    Friend WithEvents Label4 As Label
End Class
