<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AuditDetail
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
        Dim AuditidLabel As System.Windows.Forms.Label
        Dim NamaLabel As System.Windows.Forms.Label
        Dim TipeLabel As System.Windows.Forms.Label
        Dim KeretaidLabel As System.Windows.Forms.Label
        Dim TanggalauditLabel As System.Windows.Forms.Label
        Dim UseridLabel As System.Windows.Forms.Label
        Dim NamalengkapLabel As System.Windows.Forms.Label
        Dim Hasil_judgeLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.AuditTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AuditTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.AuditDetTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.AuditDetTBTableAdapter()
        Me.AuditidLabel1 = New System.Windows.Forms.Label()
        Me.NamaLabel1 = New System.Windows.Forms.Label()
        Me.TipeLabel1 = New System.Windows.Forms.Label()
        Me.KeretaidLabel1 = New System.Windows.Forms.Label()
        Me.TanggalauditLabel1 = New System.Windows.Forms.Label()
        Me.UseridLabel1 = New System.Windows.Forms.Label()
        Me.NamalengkapLabel1 = New System.Windows.Forms.Label()
        Me.Hasil_judgeLabel1 = New System.Windows.Forms.Label()
        Me.AuditDetTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AuditDetTBDataGridView = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.NamaseksiLabel1 = New System.Windows.Forms.Label()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.countermeasure = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        AuditidLabel = New System.Windows.Forms.Label()
        NamaLabel = New System.Windows.Forms.Label()
        TipeLabel = New System.Windows.Forms.Label()
        KeretaidLabel = New System.Windows.Forms.Label()
        TanggalauditLabel = New System.Windows.Forms.Label()
        UseridLabel = New System.Windows.Forms.Label()
        NamalengkapLabel = New System.Windows.Forms.Label()
        Hasil_judgeLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'AuditidLabel
        '
        AuditidLabel.AutoSize = True
        AuditidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        AuditidLabel.Location = New System.Drawing.Point(12, 9)
        AuditidLabel.Name = "AuditidLabel"
        AuditidLabel.Size = New System.Drawing.Size(85, 20)
        AuditidLabel.TabIndex = 1
        AuditidLabel.Text = "ID Audit :"
        '
        'NamaLabel
        '
        NamaLabel.AutoSize = True
        NamaLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        NamaLabel.Location = New System.Drawing.Point(12, 117)
        NamaLabel.Name = "NamaLabel"
        NamaLabel.Size = New System.Drawing.Size(97, 20)
        NamaLabel.TabIndex = 3
        NamaLabel.Text = "Nama MH :"
        '
        'TipeLabel
        '
        TipeLabel.AutoSize = True
        TipeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TipeLabel.Location = New System.Drawing.Point(12, 140)
        TipeLabel.Name = "TipeLabel"
        TipeLabel.Size = New System.Drawing.Size(85, 20)
        TipeLabel.TabIndex = 5
        TipeLabel.Text = "Tipe MH :"
        '
        'KeretaidLabel
        '
        KeretaidLabel.AutoSize = True
        KeretaidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        KeretaidLabel.Location = New System.Drawing.Point(12, 94)
        KeretaidLabel.Name = "KeretaidLabel"
        KeretaidLabel.Size = New System.Drawing.Size(183, 20)
        KeretaidLabel.TabIndex = 7
        KeretaidLabel.Text = "ID Material Handling :"
        '
        'TanggalauditLabel
        '
        TanggalauditLabel.AutoSize = True
        TanggalauditLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TanggalauditLabel.Location = New System.Drawing.Point(12, 32)
        TanggalauditLabel.Name = "TanggalauditLabel"
        TanggalauditLabel.Size = New System.Drawing.Size(130, 20)
        TanggalauditLabel.TabIndex = 9
        TanggalauditLabel.Text = "Tanggal Audit :"
        '
        'UseridLabel
        '
        UseridLabel.AutoSize = True
        UseridLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        UseridLabel.Location = New System.Drawing.Point(16, 18)
        UseridLabel.Name = "UseridLabel"
        UseridLabel.Size = New System.Drawing.Size(81, 20)
        UseridLabel.TabIndex = 11
        UseridLabel.Text = "ID User :"
        '
        'NamalengkapLabel
        '
        NamalengkapLabel.AutoSize = True
        NamalengkapLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        NamalengkapLabel.Location = New System.Drawing.Point(16, 64)
        NamalengkapLabel.Name = "NamalengkapLabel"
        NamalengkapLabel.Size = New System.Drawing.Size(139, 20)
        NamalengkapLabel.TabIndex = 13
        NamalengkapLabel.Text = "Nama Lengkap :"
        '
        'Hasil_judgeLabel
        '
        Hasil_judgeLabel.AutoSize = True
        Hasil_judgeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Hasil_judgeLabel.Location = New System.Drawing.Point(12, 166)
        Hasil_judgeLabel.Name = "Hasil_judgeLabel"
        Hasil_judgeLabel.Size = New System.Drawing.Size(113, 20)
        Hasil_judgeLabel.TabIndex = 15
        Hasil_judgeLabel.Text = "Hasil Judge :"
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        NamaseksiLabel.Location = New System.Drawing.Point(16, 41)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(63, 20)
        NamaseksiLabel.TabIndex = 14
        NamaseksiLabel.Text = "Seksi :"
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AuditTBBindingSource
        '
        Me.AuditTBBindingSource.DataMember = "AuditTB"
        Me.AuditTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AuditTBTableAdapter
        '
        Me.AuditTBTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AuditDetTBTableAdapter = Me.AuditDetTBTableAdapter
        Me.TableAdapterManager.AuditTBTableAdapter = Me.AuditTBTableAdapter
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
        Me.TableAdapterManager.UserTBTableAdapter = Nothing
        '
        'AuditDetTBTableAdapter
        '
        Me.AuditDetTBTableAdapter.ClearBeforeFill = True
        '
        'AuditidLabel1
        '
        Me.AuditidLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "auditid", True))
        Me.AuditidLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AuditidLabel1.Location = New System.Drawing.Point(201, 9)
        Me.AuditidLabel1.Name = "AuditidLabel1"
        Me.AuditidLabel1.Size = New System.Drawing.Size(289, 23)
        Me.AuditidLabel1.TabIndex = 2
        Me.AuditidLabel1.Text = "Label1"
        '
        'NamaLabel1
        '
        Me.NamaLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "nama", True))
        Me.NamaLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NamaLabel1.Location = New System.Drawing.Point(201, 117)
        Me.NamaLabel1.Name = "NamaLabel1"
        Me.NamaLabel1.Size = New System.Drawing.Size(289, 23)
        Me.NamaLabel1.TabIndex = 4
        Me.NamaLabel1.Text = "Label1"
        '
        'TipeLabel1
        '
        Me.TipeLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "tipe", True))
        Me.TipeLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TipeLabel1.Location = New System.Drawing.Point(201, 140)
        Me.TipeLabel1.Name = "TipeLabel1"
        Me.TipeLabel1.Size = New System.Drawing.Size(289, 23)
        Me.TipeLabel1.TabIndex = 6
        Me.TipeLabel1.Text = "Label1"
        '
        'KeretaidLabel1
        '
        Me.KeretaidLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "keretaid", True))
        Me.KeretaidLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KeretaidLabel1.Location = New System.Drawing.Point(201, 94)
        Me.KeretaidLabel1.Name = "KeretaidLabel1"
        Me.KeretaidLabel1.Size = New System.Drawing.Size(289, 23)
        Me.KeretaidLabel1.TabIndex = 8
        Me.KeretaidLabel1.Text = "Label1"
        '
        'TanggalauditLabel1
        '
        Me.TanggalauditLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "tanggalaudit", True))
        Me.TanggalauditLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TanggalauditLabel1.Location = New System.Drawing.Point(201, 32)
        Me.TanggalauditLabel1.Name = "TanggalauditLabel1"
        Me.TanggalauditLabel1.Size = New System.Drawing.Size(289, 23)
        Me.TanggalauditLabel1.TabIndex = 10
        Me.TanggalauditLabel1.Text = "Label1"
        '
        'UseridLabel1
        '
        Me.UseridLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "userid", True))
        Me.UseridLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UseridLabel1.Location = New System.Drawing.Point(161, 18)
        Me.UseridLabel1.Name = "UseridLabel1"
        Me.UseridLabel1.Size = New System.Drawing.Size(183, 23)
        Me.UseridLabel1.TabIndex = 12
        Me.UseridLabel1.Text = "Label1"
        '
        'NamalengkapLabel1
        '
        Me.NamalengkapLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "namalengkap", True))
        Me.NamalengkapLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NamalengkapLabel1.Location = New System.Drawing.Point(161, 64)
        Me.NamalengkapLabel1.Name = "NamalengkapLabel1"
        Me.NamalengkapLabel1.Size = New System.Drawing.Size(183, 96)
        Me.NamalengkapLabel1.TabIndex = 14
        Me.NamalengkapLabel1.Text = "Label1"
        '
        'Hasil_judgeLabel1
        '
        Me.Hasil_judgeLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "hasil_judge", True))
        Me.Hasil_judgeLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Hasil_judgeLabel1.Location = New System.Drawing.Point(201, 163)
        Me.Hasil_judgeLabel1.Name = "Hasil_judgeLabel1"
        Me.Hasil_judgeLabel1.Size = New System.Drawing.Size(289, 23)
        Me.Hasil_judgeLabel1.TabIndex = 16
        Me.Hasil_judgeLabel1.Text = "Label1"
        '
        'AuditDetTBBindingSource
        '
        Me.AuditDetTBBindingSource.DataMember = "AuditDetTB"
        Me.AuditDetTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'AuditDetTBDataGridView
        '
        Me.AuditDetTBDataGridView.AllowUserToAddRows = False
        Me.AuditDetTBDataGridView.AllowUserToDeleteRows = False
        Me.AuditDetTBDataGridView.AutoGenerateColumns = False
        Me.AuditDetTBDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.AuditDetTBDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.AuditDetTBDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.countermeasure, Me.DataGridViewTextBoxColumn6})
        Me.AuditDetTBDataGridView.DataSource = Me.AuditDetTBBindingSource
        Me.AuditDetTBDataGridView.Location = New System.Drawing.Point(12, 224)
        Me.AuditDetTBDataGridView.Name = "AuditDetTBDataGridView"
        Me.AuditDetTBDataGridView.ReadOnly = True
        Me.AuditDetTBDataGridView.Size = New System.Drawing.Size(849, 220)
        Me.AuditDetTBDataGridView.TabIndex = 16
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(498, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 20)
        Me.Label1.TabIndex = 17
        Me.Label1.Text = "Penganggungjawab :"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.NamaseksiLabel1)
        Me.Panel1.Controls.Add(NamaseksiLabel)
        Me.Panel1.Controls.Add(Me.UseridLabel1)
        Me.Panel1.Controls.Add(Me.NamalengkapLabel1)
        Me.Panel1.Controls.Add(NamalengkapLabel)
        Me.Panel1.Controls.Add(UseridLabel)
        Me.Panel1.Location = New System.Drawing.Point(496, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(365, 180)
        Me.Panel1.TabIndex = 18
        '
        'NamaseksiLabel1
        '
        Me.NamaseksiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AuditTBBindingSource, "namaseksi", True))
        Me.NamaseksiLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.NamaseksiLabel1.Location = New System.Drawing.Point(161, 41)
        Me.NamaseksiLabel1.Name = "NamaseksiLabel1"
        Me.NamaseksiLabel1.Size = New System.Drawing.Size(183, 23)
        Me.NamaseksiLabel1.TabIndex = 15
        Me.NamaseksiLabel1.Text = "Label2"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "judgementid"
        Me.DataGridViewTextBoxColumn2.HeaderText = "ID Judgement"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "grade"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Grade"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "nama"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Checkpoint"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "findings"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Findings"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'countermeasure
        '
        Me.countermeasure.DataPropertyName = "countermeasure"
        Me.countermeasure.HeaderText = "countermeasure"
        Me.countermeasure.Name = "countermeasure"
        Me.countermeasure.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "judge"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Judge"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'AuditDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(873, 458)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.AuditDetTBDataGridView)
        Me.Controls.Add(AuditidLabel)
        Me.Controls.Add(Me.AuditidLabel1)
        Me.Controls.Add(NamaLabel)
        Me.Controls.Add(Me.NamaLabel1)
        Me.Controls.Add(TipeLabel)
        Me.Controls.Add(Me.TipeLabel1)
        Me.Controls.Add(KeretaidLabel)
        Me.Controls.Add(Me.KeretaidLabel1)
        Me.Controls.Add(TanggalauditLabel)
        Me.Controls.Add(Me.TanggalauditLabel1)
        Me.Controls.Add(Hasil_judgeLabel)
        Me.Controls.Add(Me.Hasil_judgeLabel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AuditDetail"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Audit Detail"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditDetTBDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents AuditTBBindingSource As BindingSource
    Friend WithEvents AuditTBTableAdapter As AMADBDataSetTableAdapters.AuditTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents AuditDetTBTableAdapter As AMADBDataSetTableAdapters.AuditDetTBTableAdapter
    Friend WithEvents AuditidLabel1 As Label
    Friend WithEvents NamaLabel1 As Label
    Friend WithEvents TipeLabel1 As Label
    Friend WithEvents KeretaidLabel1 As Label
    Friend WithEvents TanggalauditLabel1 As Label
    Friend WithEvents UseridLabel1 As Label
    Friend WithEvents NamalengkapLabel1 As Label
    Friend WithEvents Hasil_judgeLabel1 As Label
    Friend WithEvents AuditDetTBBindingSource As BindingSource
    Friend WithEvents AuditDetTBDataGridView As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents NamaseksiLabel1 As Label
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents countermeasure As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
End Class
