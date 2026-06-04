<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GantiPassword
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
        Dim UseridLabel As System.Windows.Forms.Label
        Dim NamapanggilLabel As System.Windows.Forms.Label
        Dim NamalengkapLabel As System.Windows.Forms.Label
        Dim NamaposisiLabel As System.Windows.Forms.Label
        Dim NamaseksiLabel As System.Windows.Forms.Label
        Dim PasswordLabel As System.Windows.Forms.Label
        Dim PasswordLabel1 As System.Windows.Forms.Label
        Dim PasswordLabel2 As System.Windows.Forms.Label
        Me.AMADBDataSet = New MagangCoba.AMADBDataSet()
        Me.UserTBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserTBTableAdapter = New MagangCoba.AMADBDataSetTableAdapters.UserTBTableAdapter()
        Me.TableAdapterManager = New MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager()
        Me.UseridLabel1 = New System.Windows.Forms.Label()
        Me.NamapanggilLabel1 = New System.Windows.Forms.Label()
        Me.NamalengkapLabel1 = New System.Windows.Forms.Label()
        Me.NamaposisiLabel1 = New System.Windows.Forms.Label()
        Me.NamaseksiLabel1 = New System.Windows.Forms.Label()
        Me.PasswordTextBox = New System.Windows.Forms.TextBox()
        Me.PasswordTextBox1 = New System.Windows.Forms.TextBox()
        Me.UbahPasswordButton = New System.Windows.Forms.Button()
        Me.TutupButton = New System.Windows.Forms.Button()
        Me.PasswordTextBox2 = New System.Windows.Forms.TextBox()
        UseridLabel = New System.Windows.Forms.Label()
        NamapanggilLabel = New System.Windows.Forms.Label()
        NamalengkapLabel = New System.Windows.Forms.Label()
        NamaposisiLabel = New System.Windows.Forms.Label()
        NamaseksiLabel = New System.Windows.Forms.Label()
        PasswordLabel = New System.Windows.Forms.Label()
        PasswordLabel1 = New System.Windows.Forms.Label()
        PasswordLabel2 = New System.Windows.Forms.Label()
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UseridLabel
        '
        UseridLabel.AutoSize = True
        UseridLabel.Location = New System.Drawing.Point(50, 46)
        UseridLabel.Name = "UseridLabel"
        UseridLabel.Size = New System.Drawing.Size(49, 13)
        UseridLabel.TabIndex = 1
        UseridLabel.Text = "ID User :"
        '
        'NamapanggilLabel
        '
        NamapanggilLabel.AutoSize = True
        NamapanggilLabel.Location = New System.Drawing.Point(50, 84)
        NamapanggilLabel.Name = "NamapanggilLabel"
        NamapanggilLabel.Size = New System.Drawing.Size(79, 13)
        NamapanggilLabel.TabIndex = 3
        NamapanggilLabel.Text = "Nama Panggil :"
        '
        'NamalengkapLabel
        '
        NamalengkapLabel.AutoSize = True
        NamalengkapLabel.Location = New System.Drawing.Point(50, 123)
        NamalengkapLabel.Name = "NamalengkapLabel"
        NamalengkapLabel.Size = New System.Drawing.Size(86, 13)
        NamalengkapLabel.TabIndex = 5
        NamalengkapLabel.Text = "Nama Lengkap :"
        '
        'NamaposisiLabel
        '
        NamaposisiLabel.AutoSize = True
        NamaposisiLabel.Location = New System.Drawing.Point(50, 163)
        NamaposisiLabel.Name = "NamaposisiLabel"
        NamaposisiLabel.Size = New System.Drawing.Size(71, 13)
        NamaposisiLabel.TabIndex = 7
        NamaposisiLabel.Text = "Nama Posisi :"
        '
        'NamaseksiLabel
        '
        NamaseksiLabel.AutoSize = True
        NamaseksiLabel.Location = New System.Drawing.Point(50, 202)
        NamaseksiLabel.Name = "NamaseksiLabel"
        NamaseksiLabel.Size = New System.Drawing.Size(70, 13)
        NamaseksiLabel.TabIndex = 9
        NamaseksiLabel.Text = "Nama Seksi :"
        '
        'PasswordLabel
        '
        PasswordLabel.AutoSize = True
        PasswordLabel.Location = New System.Drawing.Point(53, 248)
        PasswordLabel.Name = "PasswordLabel"
        PasswordLabel.Size = New System.Drawing.Size(85, 13)
        PasswordLabel.TabIndex = 11
        PasswordLabel.Text = "Password Lama:"
        '
        'PasswordLabel1
        '
        PasswordLabel1.AutoSize = True
        PasswordLabel1.Location = New System.Drawing.Point(53, 274)
        PasswordLabel1.Name = "PasswordLabel1"
        PasswordLabel1.Size = New System.Drawing.Size(84, 13)
        PasswordLabel1.TabIndex = 14
        PasswordLabel1.Text = "Password Baru :"
        '
        'PasswordLabel2
        '
        PasswordLabel2.AutoSize = True
        PasswordLabel2.Location = New System.Drawing.Point(53, 300)
        PasswordLabel2.Name = "PasswordLabel2"
        PasswordLabel2.Size = New System.Drawing.Size(110, 13)
        PasswordLabel2.TabIndex = 17
        PasswordLabel2.Text = "Konfirmasi Password :"
        '
        'AMADBDataSet
        '
        Me.AMADBDataSet.DataSetName = "AMADBDataSet"
        Me.AMADBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UserTBBindingSource
        '
        Me.UserTBBindingSource.DataMember = "UserTB"
        Me.UserTBBindingSource.DataSource = Me.AMADBDataSet
        '
        'UserTBTableAdapter
        '
        Me.UserTBTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.MaintenanceDetTBTableAdapter = Nothing
        Me.TableAdapterManager.MaintenanceTBTableAdapter = Nothing
        Me.TableAdapterManager.PlantTBTableAdapter = Nothing
        Me.TableAdapterManager.SeksiTBTableAdapter = Nothing
        Me.TableAdapterManager.TMotorTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderDetTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsOrderTBTableAdapter = Nothing
        Me.TableAdapterManager.ToolsTBTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MagangCoba.AMADBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserTBTableAdapter = Me.UserTBTableAdapter
        '
        'UseridLabel1
        '
        Me.UseridLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "userid", True))
        Me.UseridLabel1.Location = New System.Drawing.Point(166, 46)
        Me.UseridLabel1.Name = "UseridLabel1"
        Me.UseridLabel1.Size = New System.Drawing.Size(143, 29)
        Me.UseridLabel1.TabIndex = 2
        Me.UseridLabel1.Text = "Label1" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'NamapanggilLabel1
        '
        Me.NamapanggilLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namapanggil", True))
        Me.NamapanggilLabel1.Location = New System.Drawing.Point(166, 84)
        Me.NamapanggilLabel1.Name = "NamapanggilLabel1"
        Me.NamapanggilLabel1.Size = New System.Drawing.Size(143, 29)
        Me.NamapanggilLabel1.TabIndex = 4
        Me.NamapanggilLabel1.Text = "Label1"
        '
        'NamalengkapLabel1
        '
        Me.NamalengkapLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namalengkap", True))
        Me.NamalengkapLabel1.Location = New System.Drawing.Point(166, 123)
        Me.NamalengkapLabel1.Name = "NamalengkapLabel1"
        Me.NamalengkapLabel1.Size = New System.Drawing.Size(143, 29)
        Me.NamalengkapLabel1.TabIndex = 6
        Me.NamalengkapLabel1.Text = "Label1"
        '
        'NamaposisiLabel1
        '
        Me.NamaposisiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namaposisi", True))
        Me.NamaposisiLabel1.Location = New System.Drawing.Point(166, 163)
        Me.NamaposisiLabel1.Name = "NamaposisiLabel1"
        Me.NamaposisiLabel1.Size = New System.Drawing.Size(143, 29)
        Me.NamaposisiLabel1.TabIndex = 8
        Me.NamaposisiLabel1.Text = "Label1"
        '
        'NamaseksiLabel1
        '
        Me.NamaseksiLabel1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UserTBBindingSource, "namaseksi", True))
        Me.NamaseksiLabel1.Location = New System.Drawing.Point(166, 202)
        Me.NamaseksiLabel1.Name = "NamaseksiLabel1"
        Me.NamaseksiLabel1.Size = New System.Drawing.Size(143, 29)
        Me.NamaseksiLabel1.TabIndex = 10
        Me.NamaseksiLabel1.Text = "Label1"
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.Location = New System.Drawing.Point(169, 245)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Size = New System.Drawing.Size(143, 20)
        Me.PasswordTextBox.TabIndex = 0
        '
        'PasswordTextBox1
        '
        Me.PasswordTextBox1.Location = New System.Drawing.Point(169, 271)
        Me.PasswordTextBox1.Name = "PasswordTextBox1"
        Me.PasswordTextBox1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox1.Size = New System.Drawing.Size(143, 20)
        Me.PasswordTextBox1.TabIndex = 1
        '
        'UbahPasswordButton
        '
        Me.UbahPasswordButton.Location = New System.Drawing.Point(56, 338)
        Me.UbahPasswordButton.Name = "UbahPasswordButton"
        Me.UbahPasswordButton.Size = New System.Drawing.Size(93, 23)
        Me.UbahPasswordButton.TabIndex = 3
        Me.UbahPasswordButton.Text = "Ubah Password"
        Me.UbahPasswordButton.UseVisualStyleBackColor = True
        '
        'TutupButton
        '
        Me.TutupButton.Location = New System.Drawing.Point(219, 338)
        Me.TutupButton.Name = "TutupButton"
        Me.TutupButton.Size = New System.Drawing.Size(93, 23)
        Me.TutupButton.TabIndex = 4
        Me.TutupButton.Text = "Tutup"
        Me.TutupButton.UseVisualStyleBackColor = True
        '
        'PasswordTextBox2
        '
        Me.PasswordTextBox2.Location = New System.Drawing.Point(169, 297)
        Me.PasswordTextBox2.Name = "PasswordTextBox2"
        Me.PasswordTextBox2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox2.Size = New System.Drawing.Size(143, 20)
        Me.PasswordTextBox2.TabIndex = 2
        '
        'GantiPassword
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(373, 420)
        Me.ControlBox = False
        Me.Controls.Add(PasswordLabel2)
        Me.Controls.Add(Me.PasswordTextBox2)
        Me.Controls.Add(Me.TutupButton)
        Me.Controls.Add(Me.UbahPasswordButton)
        Me.Controls.Add(PasswordLabel1)
        Me.Controls.Add(Me.PasswordTextBox1)
        Me.Controls.Add(UseridLabel)
        Me.Controls.Add(Me.UseridLabel1)
        Me.Controls.Add(NamapanggilLabel)
        Me.Controls.Add(Me.NamapanggilLabel1)
        Me.Controls.Add(NamalengkapLabel)
        Me.Controls.Add(Me.NamalengkapLabel1)
        Me.Controls.Add(NamaposisiLabel)
        Me.Controls.Add(Me.NamaposisiLabel1)
        Me.Controls.Add(NamaseksiLabel)
        Me.Controls.Add(Me.NamaseksiLabel1)
        Me.Controls.Add(PasswordLabel)
        Me.Controls.Add(Me.PasswordTextBox)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "GantiPassword"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ganti Password"
        CType(Me.AMADBDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserTBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AMADBDataSet As AMADBDataSet
    Friend WithEvents UserTBBindingSource As BindingSource
    Friend WithEvents UserTBTableAdapter As AMADBDataSetTableAdapters.UserTBTableAdapter
    Friend WithEvents TableAdapterManager As AMADBDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UseridLabel1 As Label
    Friend WithEvents NamapanggilLabel1 As Label
    Friend WithEvents NamalengkapLabel1 As Label
    Friend WithEvents NamaposisiLabel1 As Label
    Friend WithEvents NamaseksiLabel1 As Label
    Friend WithEvents PasswordTextBox As TextBox
    Friend WithEvents PasswordTextBox1 As TextBox
    Friend WithEvents UbahPasswordButton As Button
    Friend WithEvents TutupButton As Button
    Friend WithEvents PasswordTextBox2 As TextBox
End Class
