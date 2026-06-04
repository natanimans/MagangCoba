<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MenuUtama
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
        Me.ToolsTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolsTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.WarningButton = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.NamaUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProfileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GantiPasswordToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.PengaturanUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MaterialHandlingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KatalogMaterialHandlingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KatalogMaterialHandlingListToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InputKatalogToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MaterialHandlingListToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DaftarMaterialHandlingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InputMaterialHandlingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AuditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HistoryAuditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AuditBaruToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ListMHToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MaintenenceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DaftarMaintenanceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MaintenanceBaruToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ListMHToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ExportToExcelToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.SparepartMHStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DaftarSparepartMHStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ListOrderSparepartMHToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrderSparepartMHToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SparepartMasukToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ToolsTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.ToolsTBTableAdapter()
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolsTBDataGridView
        '
        Me.ToolsTBDataGridView.AllowUserToAddRows = False
        Me.ToolsTBDataGridView.AllowUserToDeleteRows = False
        Me.ToolsTBDataGridView.AutoGenerateColumns = False
        Me.ToolsTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ToolsTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        Me.ToolsTBDataGridView.DataSource = Me.ToolsTBBindingSource
        Me.ToolsTBDataGridView.Location = New System.Drawing.Point(287, 356)
        Me.ToolsTBDataGridView.Name = "ToolsTBDataGridView"
        Me.ToolsTBDataGridView.ReadOnly = True
        Me.ToolsTBDataGridView.Size = New System.Drawing.Size(10, 10)
        Me.ToolsTBDataGridView.TabIndex = 11
        Me.ToolsTBDataGridView.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "toolsid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "toolsid"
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
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "gambar"
        Me.DataGridViewTextBoxColumn3.HeaderText = "gambar"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "stok"
        Me.DataGridViewTextBoxColumn7.HeaderText = "stok"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "satuan"
        Me.DataGridViewTextBoxColumn4.HeaderText = "satuan"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "minstok"
        Me.DataGridViewTextBoxColumn5.HeaderText = "minstok"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "maxstok"
        Me.DataGridViewTextBoxColumn6.HeaderText = "maxstok"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'ToolsTBBindingSource
        '
        Me.ToolsTBBindingSource.DataMember = "ToolsTB"
        Me.ToolsTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'WarningButton
        '
        Me.WarningButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WarningButton.BackColor = System.Drawing.Color.White
        Me.WarningButton.BackgroundImage = Global.MagangCoba.My.Resources.Resources.Seru___Check_02
        Me.WarningButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.WarningButton.Enabled = False
        Me.WarningButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.WarningButton.Location = New System.Drawing.Point(1275, 24)
        Me.WarningButton.Name = "WarningButton"
        Me.WarningButton.Size = New System.Drawing.Size(75, 75)
        Me.WarningButton.TabIndex = 8
        Me.WarningButton.UseVisualStyleBackColor = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImage = Global.MagangCoba.My.Resources.Resources.AHM_logo
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NamaUserToolStripMenuItem, Me.MaterialHandlingToolStripMenuItem, Me.AuditToolStripMenuItem, Me.MaintenenceToolStripMenuItem, Me.SparepartMHStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1350, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'NamaUserToolStripMenuItem
        '
        Me.NamaUserToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProfileToolStripMenuItem, Me.GantiPasswordToolStripMenuItem, Me.ToolStripSeparator1, Me.PengaturanUserToolStripMenuItem, Me.ToolStripSeparator2, Me.ExitToolStripMenuItem})
        Me.NamaUserToolStripMenuItem.Name = "NamaUserToolStripMenuItem"
        Me.NamaUserToolStripMenuItem.Size = New System.Drawing.Size(77, 20)
        Me.NamaUserToolStripMenuItem.Text = "Nama User"
        '
        'ProfileToolStripMenuItem
        '
        Me.ProfileToolStripMenuItem.Name = "ProfileToolStripMenuItem"
        Me.ProfileToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.ProfileToolStripMenuItem.Text = "&Profile"
        '
        'GantiPasswordToolStripMenuItem
        '
        Me.GantiPasswordToolStripMenuItem.Name = "GantiPasswordToolStripMenuItem"
        Me.GantiPasswordToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.GantiPasswordToolStripMenuItem.Text = "&Ganti Password"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(158, 6)
        '
        'PengaturanUserToolStripMenuItem
        '
        Me.PengaturanUserToolStripMenuItem.Name = "PengaturanUserToolStripMenuItem"
        Me.PengaturanUserToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.PengaturanUserToolStripMenuItem.Text = "&Pengaturan User"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(158, 6)
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.ExitToolStripMenuItem.Text = "&Exit"
        '
        'MaterialHandlingToolStripMenuItem
        '
        Me.MaterialHandlingToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.KatalogMaterialHandlingToolStripMenuItem, Me.MaterialHandlingListToolStripMenuItem})
        Me.MaterialHandlingToolStripMenuItem.Name = "MaterialHandlingToolStripMenuItem"
        Me.MaterialHandlingToolStripMenuItem.Size = New System.Drawing.Size(114, 20)
        Me.MaterialHandlingToolStripMenuItem.Text = "Material Handling"
        '
        'KatalogMaterialHandlingToolStripMenuItem
        '
        Me.KatalogMaterialHandlingToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.KatalogMaterialHandlingListToolStripMenuItem, Me.InputKatalogToolStripMenuItem})
        Me.KatalogMaterialHandlingToolStripMenuItem.Name = "KatalogMaterialHandlingToolStripMenuItem"
        Me.KatalogMaterialHandlingToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.KatalogMaterialHandlingToolStripMenuItem.Text = "Katalog Material Handling"
        '
        'KatalogMaterialHandlingListToolStripMenuItem
        '
        Me.KatalogMaterialHandlingListToolStripMenuItem.Name = "KatalogMaterialHandlingListToolStripMenuItem"
        Me.KatalogMaterialHandlingListToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.KatalogMaterialHandlingListToolStripMenuItem.Text = "Katalog Material Handling"
        '
        'InputKatalogToolStripMenuItem
        '
        Me.InputKatalogToolStripMenuItem.Name = "InputKatalogToolStripMenuItem"
        Me.InputKatalogToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.InputKatalogToolStripMenuItem.Text = "Input Katalog"
        '
        'MaterialHandlingListToolStripMenuItem
        '
        Me.MaterialHandlingListToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DaftarMaterialHandlingToolStripMenuItem, Me.InputMaterialHandlingToolStripMenuItem})
        Me.MaterialHandlingListToolStripMenuItem.Name = "MaterialHandlingListToolStripMenuItem"
        Me.MaterialHandlingListToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.MaterialHandlingListToolStripMenuItem.Text = "Material Handling"
        '
        'DaftarMaterialHandlingToolStripMenuItem
        '
        Me.DaftarMaterialHandlingToolStripMenuItem.Name = "DaftarMaterialHandlingToolStripMenuItem"
        Me.DaftarMaterialHandlingToolStripMenuItem.Size = New System.Drawing.Size(204, 22)
        Me.DaftarMaterialHandlingToolStripMenuItem.Text = "Daftar Material Handling"
        '
        'InputMaterialHandlingToolStripMenuItem
        '
        Me.InputMaterialHandlingToolStripMenuItem.Name = "InputMaterialHandlingToolStripMenuItem"
        Me.InputMaterialHandlingToolStripMenuItem.Size = New System.Drawing.Size(204, 22)
        Me.InputMaterialHandlingToolStripMenuItem.Text = "Input Material Handling"
        '
        'AuditToolStripMenuItem
        '
        Me.AuditToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HistoryAuditToolStripMenuItem, Me.AuditBaruToolStripMenuItem, Me.ListMHToolStripMenuItem, Me.ToolStripSeparator3, Me.ExportToExcelToolStripMenuItem})
        Me.AuditToolStripMenuItem.Name = "AuditToolStripMenuItem"
        Me.AuditToolStripMenuItem.Size = New System.Drawing.Size(48, 20)
        Me.AuditToolStripMenuItem.Text = "Audit"
        '
        'HistoryAuditToolStripMenuItem
        '
        Me.HistoryAuditToolStripMenuItem.Name = "HistoryAuditToolStripMenuItem"
        Me.HistoryAuditToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.HistoryAuditToolStripMenuItem.Text = "History Audit"
        '
        'AuditBaruToolStripMenuItem
        '
        Me.AuditBaruToolStripMenuItem.Name = "AuditBaruToolStripMenuItem"
        Me.AuditBaruToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.AuditBaruToolStripMenuItem.Text = "Input Audit Baru"
        '
        'ListMHToolStripMenuItem
        '
        Me.ListMHToolStripMenuItem.Name = "ListMHToolStripMenuItem"
        Me.ListMHToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.ListMHToolStripMenuItem.Text = "List MH"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(158, 6)
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "&Export To Excel"
        '
        'MaintenenceToolStripMenuItem
        '
        Me.MaintenenceToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DaftarMaintenanceToolStripMenuItem, Me.MaintenanceBaruToolStripMenuItem, Me.ListMHToolStripMenuItem1, Me.ToolStripSeparator4, Me.ExportToExcelToolStripMenuItem1})
        Me.MaintenenceToolStripMenuItem.Name = "MaintenenceToolStripMenuItem"
        Me.MaintenenceToolStripMenuItem.Size = New System.Drawing.Size(88, 20)
        Me.MaintenenceToolStripMenuItem.Text = "Maintenence"
        '
        'DaftarMaintenanceToolStripMenuItem
        '
        Me.DaftarMaintenanceToolStripMenuItem.Name = "DaftarMaintenanceToolStripMenuItem"
        Me.DaftarMaintenanceToolStripMenuItem.Size = New System.Drawing.Size(184, 22)
        Me.DaftarMaintenanceToolStripMenuItem.Text = "History Maintenance"
        '
        'MaintenanceBaruToolStripMenuItem
        '
        Me.MaintenanceBaruToolStripMenuItem.Name = "MaintenanceBaruToolStripMenuItem"
        Me.MaintenanceBaruToolStripMenuItem.Size = New System.Drawing.Size(184, 22)
        Me.MaintenanceBaruToolStripMenuItem.Text = "Maintenance Baru"
        '
        'ListMHToolStripMenuItem1
        '
        Me.ListMHToolStripMenuItem1.Name = "ListMHToolStripMenuItem1"
        Me.ListMHToolStripMenuItem1.Size = New System.Drawing.Size(184, 22)
        Me.ListMHToolStripMenuItem1.Text = "List MH"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(181, 6)
        '
        'ExportToExcelToolStripMenuItem1
        '
        Me.ExportToExcelToolStripMenuItem1.Name = "ExportToExcelToolStripMenuItem1"
        Me.ExportToExcelToolStripMenuItem1.Size = New System.Drawing.Size(184, 22)
        Me.ExportToExcelToolStripMenuItem1.Text = "Export To Excel"
        '
        'SparepartMHStripMenuItem
        '
        Me.SparepartMHStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DaftarSparepartMHStripMenuItem, Me.ListOrderSparepartMHToolStripMenuItem})
        Me.SparepartMHStripMenuItem.Name = "SparepartMHStripMenuItem"
        Me.SparepartMHStripMenuItem.Size = New System.Drawing.Size(92, 20)
        Me.SparepartMHStripMenuItem.Text = "Sparepart MH"
        '
        'DaftarSparepartMHStripMenuItem
        '
        Me.DaftarSparepartMHStripMenuItem.Name = "DaftarSparepartMHStripMenuItem"
        Me.DaftarSparepartMHStripMenuItem.Size = New System.Drawing.Size(201, 22)
        Me.DaftarSparepartMHStripMenuItem.Text = "Daftar Sparepart MH"
        '
        'ListOrderSparepartMHToolStripMenuItem
        '
        Me.ListOrderSparepartMHToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OrderSparepartMHToolStripMenuItem, Me.SparepartMasukToolStripMenuItem})
        Me.ListOrderSparepartMHToolStripMenuItem.Name = "ListOrderSparepartMHToolStripMenuItem"
        Me.ListOrderSparepartMHToolStripMenuItem.Size = New System.Drawing.Size(201, 22)
        Me.ListOrderSparepartMHToolStripMenuItem.Text = "List Order Sparepart MH"
        '
        'OrderSparepartMHToolStripMenuItem
        '
        Me.OrderSparepartMHToolStripMenuItem.Name = "OrderSparepartMHToolStripMenuItem"
        Me.OrderSparepartMHToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.OrderSparepartMHToolStripMenuItem.Text = "Order Sparepart MH"
        '
        'SparepartMasukToolStripMenuItem
        '
        Me.SparepartMasukToolStripMenuItem.Name = "SparepartMasukToolStripMenuItem"
        Me.SparepartMasukToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SparepartMasukToolStripMenuItem.Text = "Sparepart Masuk"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.White
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.MagangCoba.My.Resources.Resources.AHM_logo
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1350, 675)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'ToolsTBTableAdapter
        '
        Me.ToolsTBTableAdapter.ClearBeforeFill = True
        '
        'MenuUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.ClientSize = New System.Drawing.Size(1350, 675)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.WarningButton)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.ToolsTBDataGridView)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "MenuUtama"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Menu Utama"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.ToolsTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToolsTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents NamaUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProfileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaterialHandlingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaterialHandlingListToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SparepartMHStripMenuItem As ToolStripMenuItem
    Friend WithEvents DaftarSparepartMHStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaintenenceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DaftarMaintenanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KatalogMaterialHandlingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KatalogMaterialHandlingListToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InputKatalogToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DaftarMaterialHandlingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InputMaterialHandlingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AuditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HistoryAuditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PengaturanUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents WarningButton As Button
    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents ToolsTBBindingSource As BindingSource
    Friend WithEvents ToolsTBTableAdapter As AMADBDataSetTableAdapters.ToolsTBTableAdapter
    Friend WithEvents ToolsTBBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents ToolsTBBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents ToolsTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents MaintenanceBaruToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AuditBaruToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListOrderSparepartMHToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListMHToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListMHToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GantiPasswordToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents ExportToExcelToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents OrderSparepartMHToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SparepartMasukToolStripMenuItem As ToolStripMenuItem
End Class
