<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InputKereta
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
        Dim KeretaidLabel As System.Windows.Forms.Label
        Dim QrcodeLabel As System.Windows.Forms.Label
        Dim Last_judgementLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SelesaiButton = New System.Windows.Forms.Button()
        Me.TutupButton = New System.Windows.Forms.Button()
        Me.TambahBaruButton = New System.Windows.Forms.Button()
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.KeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KeretaTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.KatKeretaTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.KatKeretaTBTableAdapter()
        Me.KeretaidTextBox = New System.Windows.Forms.TextBox()
        Me.Last_judgementTextBox = New System.Windows.Forms.TextBox()
        Me.KeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.KatKeretaTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.KatKeretaTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.namaseksi = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.selisih = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.format_nokereta = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KatKeretaTBBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DetailButton = New System.Windows.Forms.Button()
        Me.NamaKeretaLabel = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.SeksiTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SeksiTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.SeksiTBTableAdapter()
        Me.NamaseksiTextBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        KeretaidLabel = New System.Windows.Forms.Label()
        QrcodeLabel = New System.Windows.Forms.Label()
        Last_judgementLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.KatKeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'KeretaidLabel
        '
        KeretaidLabel.AutoSize = True
        KeretaidLabel.Location = New System.Drawing.Point(44, 58)
        KeretaidLabel.Name = "KeretaidLabel"
        KeretaidLabel.Size = New System.Drawing.Size(109, 13)
        KeretaidLabel.TabIndex = 14
        KeretaidLabel.Text = "Material Handling ID :"
        '
        'QrcodeLabel
        '
        QrcodeLabel.AutoSize = True
        QrcodeLabel.Location = New System.Drawing.Point(44, 137)
        QrcodeLabel.Name = "QrcodeLabel"
        QrcodeLabel.Size = New System.Drawing.Size(57, 13)
        QrcodeLabel.TabIndex = 18
        QrcodeLabel.Text = "QR Code :"
        '
        'Last_judgementLabel
        '
        Last_judgementLabel.AutoSize = True
        Last_judgementLabel.Location = New System.Drawing.Point(44, 343)
        Last_judgementLabel.Name = "Last_judgementLabel"
        Last_judgementLabel.Size = New System.Drawing.Size(88, 13)
        Last_judgementLabel.TabIndex = 20
        Last_judgementLabel.Text = "Last Judgement :"
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Location = New System.Drawing.Point(44, 112)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(70, 13)
        NamaseksiLabel.TabIndex = 27
        NamaseksiLabel.Text = "Nama Seksi :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(158, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(233, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Input Material Handling"
        '
        'SelesaiButton
        '
        Me.SelesaiButton.Location = New System.Drawing.Point(47, 376)
        Me.SelesaiButton.Name = "SelesaiButton"
        Me.SelesaiButton.Size = New System.Drawing.Size(75, 23)
        Me.SelesaiButton.TabIndex = 11
        Me.SelesaiButton.Text = "Selesai"
        Me.SelesaiButton.UseVisualStyleBackColor = True
        '
        'TutupButton
        '
        Me.TutupButton.Location = New System.Drawing.Point(440, 376)
        Me.TutupButton.Name = "TutupButton"
        Me.TutupButton.Size = New System.Drawing.Size(75, 23)
        Me.TutupButton.TabIndex = 12
        Me.TutupButton.Text = "Tutup"
        Me.TutupButton.UseVisualStyleBackColor = True
        '
        'TambahBaruButton
        '
        Me.TambahBaruButton.Location = New System.Drawing.Point(128, 376)
        Me.TambahBaruButton.Name = "TambahBaruButton"
        Me.TambahBaruButton.Size = New System.Drawing.Size(105, 23)
        Me.TambahBaruButton.TabIndex = 13
        Me.TambahBaruButton.Text = "Tambah Baru"
        Me.TambahBaruButton.UseVisualStyleBackColor = True
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Nothing
        Me.TableAdapterManager.AuditTBTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.dummyTableAdapter = Nothing
        Me.TableAdapterManager.JudgementTBTableAdapter = Nothing
        Me.TableAdapterManager.KatKeretaTBTableAdapter = Me.KatKeretaTBTableAdapter
        Me.TableAdapterManager.KeretaTBTableAdapter = Me.KeretaTBTableAdapter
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
        'KeretaidTextBox
        '
        Me.KeretaidTextBox.Location = New System.Drawing.Point(176, 56)
        Me.KeretaidTextBox.Name = "KeretaidTextBox"
        Me.KeretaidTextBox.ReadOnly = True
        Me.KeretaidTextBox.Size = New System.Drawing.Size(309, 20)
        Me.KeretaidTextBox.TabIndex = 15
        '
        'Last_judgementTextBox
        '
        Me.Last_judgementTextBox.Location = New System.Drawing.Point(176, 341)
        Me.Last_judgementTextBox.Name = "Last_judgementTextBox"
        Me.Last_judgementTextBox.ReadOnly = True
        Me.Last_judgementTextBox.Size = New System.Drawing.Size(309, 20)
        Me.Last_judgementTextBox.TabIndex = 21
        Me.Last_judgementTextBox.Text = "OK"
        '
        'KeretaTBDataGridView
        '
        Me.KeretaTBDataGridView.AllowUserToAddRows = False
        Me.KeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KeretaTBDataGridView.AutoGenerateColumns = False
        Me.KeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4})
        Me.KeretaTBDataGridView.DataSource = Me.KeretaTBBindingSource
        Me.KeretaTBDataGridView.Location = New System.Drawing.Point(254, 191)
        Me.KeretaTBDataGridView.Name = "KeretaTBDataGridView"
        Me.KeretaTBDataGridView.ReadOnly = True
        Me.KeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KeretaTBDataGridView.TabIndex = 21
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "keretaid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "keretaid"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn2.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "qrcode"
        Me.DataGridViewTextBoxColumn3.HeaderText = "qrcode"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "last_judgement"
        Me.DataGridViewTextBoxColumn4.HeaderText = "last_judgement"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'ComboBox1
        '
        Me.ComboBox1.DataSource = Me.KatKeretaTBBindingSource
        Me.ComboBox1.DisplayMember = "nama"
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(176, 82)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(309, 21)
        Me.ComboBox1.TabIndex = 22
        Me.ComboBox1.ValueMember = "nama"
        '
        'KatKeretaTBBindingSource
        '
        Me.KatKeretaTBBindingSource.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'KatKeretaTBDataGridView
        '
        Me.KatKeretaTBDataGridView.AllowUserToAddRows = False
        Me.KatKeretaTBDataGridView.AllowUserToDeleteRows = False
        Me.KatKeretaTBDataGridView.AutoGenerateColumns = False
        Me.KatKeretaTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.KatKeretaTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.namaseksi, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.selisih, Me.DataGridViewTextBoxColumn24, Me.format_nokereta})
        Me.KatKeretaTBDataGridView.DataSource = Me.KatKeretaTBBindingSource1
        Me.KatKeretaTBDataGridView.Location = New System.Drawing.Point(254, 227)
        Me.KatKeretaTBDataGridView.Name = "KatKeretaTBDataGridView"
        Me.KatKeretaTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.KatKeretaTBDataGridView.TabIndex = 22
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "katkeretaid"
        Me.DataGridViewTextBoxColumn5.HeaderText = "katkeretaid"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'namaseksi
        '
        Me.namaseksi.DataPropertyName = "namaseksi"
        Me.namaseksi.HeaderText = "namaseksi"
        Me.namaseksi.Name = "namaseksi"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn6.HeaderText = "nama"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "tmotorid"
        Me.DataGridViewTextBoxColumn7.HeaderText = "tmotorid"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "gambarsam"
        Me.DataGridViewTextBoxColumn8.HeaderText = "gambarsam"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "gambardep"
        Me.DataGridViewTextBoxColumn9.HeaderText = "gambardep"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "gambariso"
        Me.DataGridViewTextBoxColumn10.HeaderText = "gambariso"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "panjang"
        Me.DataGridViewTextBoxColumn11.HeaderText = "panjang"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "lebar"
        Me.DataGridViewTextBoxColumn12.HeaderText = "lebar"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "tinggi"
        Me.DataGridViewTextBoxColumn13.HeaderText = "tinggi"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "diameter_cm"
        Me.DataGridViewTextBoxColumn14.HeaderText = "diameter_cm"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "diameter_inch"
        Me.DataGridViewTextBoxColumn15.HeaderText = "diameter_inch"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "jenis_roda"
        Me.DataGridViewTextBoxColumn16.HeaderText = "jenis_roda"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "level_stok"
        Me.DataGridViewTextBoxColumn17.HeaderText = "level_stok"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "kapasitas"
        Me.DataGridViewTextBoxColumn18.HeaderText = "kapasitas"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "kebutuhan"
        Me.DataGridViewTextBoxColumn19.HeaderText = "kebutuhan"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn20.HeaderText = "jumlah_aktual"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'selisih
        '
        Me.selisih.DataPropertyName = "selisih"
        Me.selisih.HeaderText = "selisih"
        Me.selisih.Name = "selisih"
        Me.selisih.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "drawing_number"
        Me.DataGridViewTextBoxColumn24.HeaderText = "drawing_number"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'format_nokereta
        '
        Me.format_nokereta.DataPropertyName = "format_nokereta"
        Me.format_nokereta.HeaderText = "format_nokereta"
        Me.format_nokereta.Name = "format_nokereta"
        '
        'KatKeretaTBBindingSource1
        '
        Me.KatKeretaTBBindingSource1.DataMember = "KatKeretaTB"
        Me.KatKeretaTBBindingSource1.DataSource = Me.AMADBDataSet
        '
        'DetailButton
        '
        Me.DetailButton.Location = New System.Drawing.Point(491, 82)
        Me.DetailButton.Name = "DetailButton"
        Me.DetailButton.Size = New System.Drawing.Size(24, 21)
        Me.DetailButton.TabIndex = 23
        Me.DetailButton.Text = "?"
        Me.DetailButton.UseVisualStyleBackColor = True
        '
        'NamaKeretaLabel
        '
        Me.NamaKeretaLabel.AutoSize = True
        Me.NamaKeretaLabel.Location = New System.Drawing.Point(44, 85)
        Me.NamaKeretaLabel.Name = "NamaKeretaLabel"
        Me.NamaKeretaLabel.Size = New System.Drawing.Size(126, 13)
        Me.NamaKeretaLabel.TabIndex = 25
        Me.NamaKeretaLabel.Text = "Nama Material Handling :"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(176, 135)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(200, 200)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 27
        Me.PictureBox1.TabStop = False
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
        'NamaseksiTextBox
        '
        Me.NamaseksiTextBox.AcceptsReturn = True
        Me.NamaseksiTextBox.Location = New System.Drawing.Point(176, 109)
        Me.NamaseksiTextBox.Name = "NamaseksiTextBox"
        Me.NamaseksiTextBox.ReadOnly = True
        Me.NamaseksiTextBox.Size = New System.Drawing.Size(309, 20)
        Me.NamaseksiTextBox.TabIndex = 29
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(560, 435)
        Me.Panel1.TabIndex = 30
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(536, 417)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Kategori Kereta Tidak Ditemukan!!"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'InputKereta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 435)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.NamaseksiTextBox)
        Me.Controls.Add(NamaseksiLabel)
        Me.Controls.Add(Me.NamaKeretaLabel)
        Me.Controls.Add(Me.DetailButton)
        Me.Controls.Add(Me.KatKeretaTBDataGridView)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.KeretaTBDataGridView)
        Me.Controls.Add(KeretaidLabel)
        Me.Controls.Add(Me.KeretaidTextBox)
        Me.Controls.Add(QrcodeLabel)
        Me.Controls.Add(Last_judgementLabel)
        Me.Controls.Add(Me.Last_judgementTextBox)
        Me.Controls.Add(Me.TambahBaruButton)
        Me.Controls.Add(Me.TutupButton)
        Me.Controls.Add(Me.SelesaiButton)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InputKereta"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Input Material Handling"
        Me.TopMost = True
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.KatKeretaTBBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeksiTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents SelesaiButton As Button
    Friend WithEvents TutupButton As Button
    Friend WithEvents TambahBaruButton As Button
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents KeretaTBBindingSource As BindingSource
    Friend WithEvents KeretaTBTableAdapter As AMADBDataSetTableAdapters.KeretaTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents KeretaidTextBox As TextBox
    Friend WithEvents Last_judgementTextBox As TextBox
    Friend WithEvents KeretaTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents KatKeretaTBTableAdapter As AMADBDataSetTableAdapters.KatKeretaTBTableAdapter
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents KatKeretaTBBindingSource As BindingSource
    Friend WithEvents KatKeretaTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents KatKeretaTBBindingSource1 As BindingSource
    Friend WithEvents DetailButton As Button
    Friend WithEvents NamaKeretaLabel As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As DataGridViewTextBoxColumn
    Friend WithEvents SeksiTBBindingSource As BindingSource
    Friend WithEvents SeksiTBTableAdapter As AMADBDataSetTableAdapters.SeksiTBTableAdapter
    Friend WithEvents NamaseksiTextBox As TextBox
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents namaseksi As DataGridViewTextBoxColumn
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
    Friend WithEvents selisih As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As DataGridViewTextBoxColumn
    Friend WithEvents format_nokereta As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
End Class
