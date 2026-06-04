<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MaintenanceDetail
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
        Dim MaintenanceidLabel As System.Windows.Forms.Label
        Dim NamaLabel As System.Windows.Forms.Label
        Dim TipeLabel As System.Windows.Forms.Label
        Dim KeretaidLabel As System.Windows.Forms.Label
        Dim TanggalmaintenenceLabel As System.Windows.Forms.Label
        Dim UseridLabel As System.Windows.Forms.Label
        Dim NamalengkapLabel As System.Windows.Forms.Label
        Dim Hasil_judgeLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.MaintenanceTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MaintenanceTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.MaintenanceDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter()
        Me.MaintenanceidLabel1 = New System.Windows.Forms.Label()
        Me.NamaLabel1 = New System.Windows.Forms.Label()
        Me.TipeLabel1 = New System.Windows.Forms.Label()
        Me.KeretaidLabel1 = New System.Windows.Forms.Label()
        Me.TanggalmaintenenceLabel1 = New System.Windows.Forms.Label()
        Me.UseridLabel1 = New System.Windows.Forms.Label()
        Me.NamalengkapLabel1 = New System.Windows.Forms.Label()
        Me.Hasil_judgeLabel1 = New System.Windows.Forms.Label()
        Me.MaintenanceDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MaintenanceDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.NamaseksiLabel1 = New System.Windows.Forms.Label()
        MaintenanceidLabel = New System.Windows.Forms.Label()
        NamaLabel = New System.Windows.Forms.Label()
        TipeLabel = New System.Windows.Forms.Label()
        KeretaidLabel = New System.Windows.Forms.Label()
        TanggalmaintenenceLabel = New System.Windows.Forms.Label()
        UseridLabel = New System.Windows.Forms.Label()
        NamalengkapLabel = New System.Windows.Forms.Label()
        Hasil_judgeLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MaintenanceidLabel
        '
        MaintenanceidLabel.AutoSize = True
        MaintenanceidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        MaintenanceidLabel.Location = New System.Drawing.Point(12, 9)
        MaintenanceidLabel.Name = "MaintenanceidLabel"
        MaintenanceidLabel.Size = New System.Drawing.Size(146, 20)
        MaintenanceidLabel.TabIndex = 1
        MaintenanceidLabel.Text = "ID Maintenance :"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        NamaLabel.Location = New System.Drawing.Point(12, 117)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(97, 20)
        NamaLabel.TabIndex = 3
        NamaLabel.Text = "Nama MH :"
        '
        'TipeLabel
        '
        TipeLabel.AutoSize = True
        TipeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        TipeLabel.Location = New System.Drawing.Point(12, 140)
        TipeLabel.Name = "TipeLabel"
        TipeLabel.Size = New System.Drawing.Size(85, 20)
        TipeLabel.TabIndex = 5
        TipeLabel.Text = "Tipe MH :"
        '
        'KeretaidLabel
        '
        KeretaidLabel.AutoSize = True
        KeretaidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        KeretaidLabel.Location = New System.Drawing.Point(12, 94)
        KeretaidLabel.Name = "KeretaidLabel"
        KeretaidLabel.Size = New System.Drawing.Size(183, 20)
        KeretaidLabel.TabIndex = 7
        KeretaidLabel.Text = "ID Material Handling :"
        '
        'TanggalmaintenenceLabel
        '
        TanggalmaintenenceLabel.AutoSize = True
        TanggalmaintenenceLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        TanggalmaintenenceLabel.Location = New System.Drawing.Point(12, 32)
        TanggalmaintenenceLabel.Name = "TanggalmaintenenceLabel"
        TanggalmaintenenceLabel.Size = New System.Drawing.Size(191, 20)
        TanggalmaintenenceLabel.TabIndex = 9
        TanggalmaintenenceLabel.Text = "Tanggal Maintenance :"
        '
        'UseridLabel
        '
        UseridLabel.AutoSize = True
        UseridLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        UseridLabel.Location = New System.Drawing.Point(16, 18)
        UseridLabel.Name = "UseridLabel"
        UseridLabel.Size = New System.Drawing.Size(81, 20)
        UseridLabel.TabIndex = 11
        UseridLabel.Text = "ID User :"
        '
        'NamalengkapLabel
        '
        NamalengkapLabel.AutoSize = True
        NamalengkapLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        NamalengkapLabel.Location = New System.Drawing.Point(16, 64)
        NamalengkapLabel.Name = "NamalengkapLabel"
        NamalengkapLabel.Size = New System.Drawing.Size(139, 20)
        NamalengkapLabel.TabIndex = 13
        NamalengkapLabel.Text = "Nama Lengkap :"
        '
        'Hasil_judgeLabel
        '
        Hasil_judgeLabel.AutoSize = True
        Hasil_judgeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Hasil_judgeLabel.Location = New System.Drawing.Point(12, 166)
        Hasil_judgeLabel.Name = "Hasil_judgeLabel"
        Hasil_judgeLabel.Size = New System.Drawing.Size(113, 20)
        Hasil_judgeLabel.TabIndex = 15
        Hasil_judgeLabel.Text = "Hasil Judge :"
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MaintenanceTBBindingSource
        '
        Me.MaintenanceTBBindingSource.DataMember = "MaintenanceTB"
        Me.MaintenanceTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'MaintenanceTBTableAdapter
        '
        Me.MaintenanceTBTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Me.MaintenanceDetTBTableAdapter
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Me.MaintenanceTBTableAdapter
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.SeksiTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'MaintenanceDetTBTableAdapter
        '
        Me.MaintenanceDetTBTableAdapter.ClearBeforeFill = True
        '
        'MaintenanceidLabel1
        '
        Me.MaintenanceidLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "maintenanceid", True))
        Me.MaintenanceidLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.MaintenanceidLabel1.Location = New System.Drawing.Point(209, 9)
        Me.MaintenanceidLabel1.Name = "MaintenanceidLabel1"
        Me.MaintenanceidLabel1.Size = New System.Drawing.Size(281, 23)
        Me.MaintenanceidLabel1.TabIndex = 2
        Me.MaintenanceidLabel1.Text = "Label1"
        '
        'NamaLabel1
        '
        Me.NamaLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "nama", True))
        Me.NamaLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamaLabel1.Location = New System.Drawing.Point(209, 117)
        Me.NamaLabel1.Name = "NamaLabel1"
        Me.NamaLabel1.Size = New System.Drawing.Size(281, 23)
        Me.NamaLabel1.TabIndex = 4
        Me.NamaLabel1.Text = "Label1"
        '
        'TipeLabel1
        '
        Me.TipeLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "tipe", True))
        Me.TipeLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.TipeLabel1.Location = New System.Drawing.Point(209, 140)
        Me.TipeLabel1.Name = "TipeLabel1"
        Me.TipeLabel1.Size = New System.Drawing.Size(281, 23)
        Me.TipeLabel1.TabIndex = 6
        Me.TipeLabel1.Text = "Label1"
        '
        'KeretaidLabel1
        '
        Me.KeretaidLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "keretaid", True))
        Me.KeretaidLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.KeretaidLabel1.Location = New System.Drawing.Point(209, 94)
        Me.KeretaidLabel1.Name = "KeretaidLabel1"
        Me.KeretaidLabel1.Size = New System.Drawing.Size(281, 23)
        Me.KeretaidLabel1.TabIndex = 8
        Me.KeretaidLabel1.Text = "Label1"
        '
        'TanggalmaintenenceLabel1
        '
        Me.TanggalmaintenenceLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "tanggalmaintenence", True))
        Me.TanggalmaintenenceLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.TanggalmaintenenceLabel1.Location = New System.Drawing.Point(209, 32)
        Me.TanggalmaintenenceLabel1.Name = "TanggalmaintenenceLabel1"
        Me.TanggalmaintenenceLabel1.Size = New System.Drawing.Size(281, 23)
        Me.TanggalmaintenenceLabel1.TabIndex = 10
        Me.TanggalmaintenenceLabel1.Text = "Label1"
        '
        'UseridLabel1
        '
        Me.UseridLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "userid", True))
        Me.UseridLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.UseridLabel1.Location = New System.Drawing.Point(161, 18)
        Me.UseridLabel1.Name = "UseridLabel1"
        Me.UseridLabel1.Size = New System.Drawing.Size(183, 23)
        Me.UseridLabel1.TabIndex = 12
        Me.UseridLabel1.Text = "Label1"
        '
        'NamalengkapLabel1
        '
        Me.NamalengkapLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "namalengkap", True))
        Me.NamalengkapLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamalengkapLabel1.Location = New System.Drawing.Point(161, 64)
        Me.NamalengkapLabel1.Name = "NamalengkapLabel1"
        Me.NamalengkapLabel1.Size = New System.Drawing.Size(183, 96)
        Me.NamalengkapLabel1.TabIndex = 14
        Me.NamalengkapLabel1.Text = "Label1"
        '
        'Hasil_judgeLabel1
        '
        Me.Hasil_judgeLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "hasil_judge", True))
        Me.Hasil_judgeLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Hasil_judgeLabel1.Location = New System.Drawing.Point(209, 163)
        Me.Hasil_judgeLabel1.Name = "Hasil_judgeLabel1"
        Me.Hasil_judgeLabel1.Size = New System.Drawing.Size(281, 23)
        Me.Hasil_judgeLabel1.TabIndex = 16
        Me.Hasil_judgeLabel1.Text = "Label1"
        '
        'MaintenanceDetTBBindingSource
        '
        Me.MaintenanceDetTBBindingSource.DataMember = "MaintenanceDetTB"
        Me.MaintenanceDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'MaintenanceDetTBDataGridView
        '
        Me.MaintenanceDetTBDataGridView.AllowUserToAddRows = False
        Me.MaintenanceDetTBDataGridView.AllowUserToDeleteRows = False
        Me.MaintenanceDetTBDataGridView.AutoGenerateColumns = False
        Me.MaintenanceDetTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.MaintenanceDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.MaintenanceDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7})
        Me.MaintenanceDetTBDataGridView.DataSource = Me.MaintenanceDetTBBindingSource
        Me.MaintenanceDetTBDataGridView.Location = New System.Drawing.Point(12, 224)
        Me.MaintenanceDetTBDataGridView.Name = "MaintenanceDetTBDataGridView"
        Me.MaintenanceDetTBDataGridView.Size = New System.Drawing.Size(849, 220)
        Me.MaintenanceDetTBDataGridView.TabIndex = 16
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "maintenanceid"
        Me.DataGridViewTextBoxColumn1.HeaderText = "ID Maintenance"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Grade"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Checkpoint"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Findings"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "countermeasure"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Countermeasure"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Judge"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(498, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 20)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Penganggungjawab :"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(NamaseksiLabel)
        Me.Panel1.Controls.Add(Me.NamaseksiLabel1)
        Me.Panel1.Controls.Add(UseridLabel)
        Me.Panel1.Controls.Add(NamalengkapLabel)
        Me.Panel1.Controls.Add(Me.NamalengkapLabel1)
        Me.Panel1.Controls.Add(Me.UseridLabel1)
        Me.Panel1.Location = New System.Drawing.Point(496, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(365, 174)
        Me.Panel1.TabIndex = 20
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        NamaseksiLabel.Location = New System.Drawing.Point(16, 41)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(63, 20)
        NamaseksiLabel.TabIndex = 20
        NamaseksiLabel.Text = "Seksi :"
        '
        'NamaseksiLabel1
        '
        Me.NamaseksiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MaintenanceTBBindingSource, "namaseksi", True))
        Me.NamaseksiLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamaseksiLabel1.Location = New System.Drawing.Point(161, 41)
        Me.NamaseksiLabel1.Name = "NamaseksiLabel1"
        Me.NamaseksiLabel1.Size = New System.Drawing.Size(100, 23)
        Me.NamaseksiLabel1.TabIndex = 21
        Me.NamaseksiLabel1.Text = "Label2"
        '
        'MaintenanceDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(881, 464)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MaintenanceDetTBDataGridView)
        Me.Controls.Add(MaintenanceidLabel)
        Me.Controls.Add(Me.MaintenanceidLabel1)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaLabel1)
        Me.Controls.Add(TipeLabel)
        Me.Controls.Add(Me.TipeLabel1)
        Me.Controls.Add(KeretaidLabel)
        Me.Controls.Add(Me.KeretaidLabel1)
        Me.Controls.Add(TanggalmaintenenceLabel)
        Me.Controls.Add(Me.TanggalmaintenenceLabel1)
        Me.Controls.Add(Hasil_judgeLabel)
        Me.Controls.Add(Me.Hasil_judgeLabel1)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "MaintenanceDetail"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Maintenance Detail"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaintenanceDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents MaintenanceTBBindingSource As BindingSource
    Friend WithEvents MaintenanceTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents MaintenanceidLabel1 As Label
    Friend WithEvents NamaLabel1 As Label
    Friend WithEvents TipeLabel1 As Label
    Friend WithEvents KeretaidLabel1 As Label
    Friend WithEvents TanggalmaintenenceLabel1 As Label
    Friend WithEvents UseridLabel1 As Label
    Friend WithEvents NamalengkapLabel1 As Label
    Friend WithEvents Hasil_judgeLabel1 As Label
    Friend WithEvents MaintenanceDetTBTableAdapter As AMADBDataSetTableAdapters.MaintenanceDetTBTableAdapter
    Friend WithEvents MaintenanceDetTBBindingSource As BindingSource
    Friend WithEvents MaintenanceDetTBDataGridView As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents NamaseksiLabel1 As Label
End Class
