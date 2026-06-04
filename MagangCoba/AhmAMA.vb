Imports System.IO
Imports System.Security.Cryptography
Imports System.Reflection
Module AhmAMA
    Dim MyKey As String = "Isi teks apa saja disini"
    Public Function EncryptText(ByVal SourceText As System.String) As System.String
        Dim IV() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}
        Dim strResult As System.String = ""

        Try
            Dim bykey() As Byte = System.Text.Encoding.UTF8.GetBytes(Strings.Left(MyKey, 8))
            Dim InputByteArray() As Byte = System.Text.Encoding.UTF8.GetBytes(SourceText)
            Dim des As New DESCryptoServiceProvider
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateEncryptor(bykey, IV), CryptoStreamMode.Write)
            cs.Write(InputByteArray, 0, InputByteArray.Length)
            cs.FlushFinalBlock()
            strResult = Convert.ToBase64String(ms.ToArray())
        Catch ex As Exception
            Throw New Exception
        End Try
        Return strResult
    End Function

    Public Function EnableDoubleBuffered(ByVal dgv As DataGridView)
        Dim dgvType As Type = dgv.[GetType]()
        Dim pi As PropertyInfo = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        pi.SetValue(dgv, True, Nothing)
    End Function

    Public Function DecryptText(ByVal Chippedtexta As System.String) As System.String
        Dim iv() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}
        Dim inputbytearray(Chippedtexta.Length) As Byte
        Dim strresult As System.String
        Try
            Dim bykey() As Byte = System.Text.Encoding.UTF8.GetBytes(Strings.Left(MyKey, 8))
            Dim des As New DESCryptoServiceProvider
            inputbytearray = Convert.FromBase64String(Chippedtexta)
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateDecryptor(bykey, iv), CryptoStreamMode.Write)
            cs.Write(inputbytearray, 0, inputbytearray.Length)
            cs.FlushFinalBlock()
            Dim encoding As System.Text.Encoding = System.Text.Encoding.UTF8
            strresult = encoding.GetString(ms.ToArray())
            Return strresult
        Catch ex As Exception
            Throw New Exception
        End Try
    End Function

    Public Function periode()
        Dim tahun As String = Date.Now.Year.ToString()
        Dim bulan As Integer = Convert.ToInt32(Date.Now.Month())
        Dim hasilperiode As String = ""

        If bulan >= 1 And bulan <= 4 Then
            hasilperiode = "01-01-" & tahun
        ElseIf bulan >= 5 And bulan <= 8 Then
            hasilperiode = "01-05-" & tahun
        ElseIf bulan >= 9 And bulan <= 12 Then
            hasilperiode = "01-09-" & tahun
        End If

        Return hasilperiode
    End Function

    Public Function periode1()
        Dim tahun As String = Date.Now.Year.ToString()
        Dim bulan As Integer = Convert.ToInt32(Date.Now.Month())
        Dim hasilperiode As Date

        If bulan >= 1 And bulan <= 4 Then
            hasilperiode = "01-09-" & tahun - 1
        ElseIf bulan >= 5 And bulan <= 8 Then
            hasilperiode = "01-01-" & tahun
        ElseIf bulan >= 9 And bulan <= 12 Then
            hasilperiode = "01-05-" & tahun
        End If

        Return hasilperiode
    End Function

    Public Function UserTBRefresh()
        InputUser.UserTBTableAdapter.Fill(InputUser.AMADBDataSet.UserTB)
        Login.UserTBTableAdapter.Fill(Login.AMADBDataSet.UserTB)
        User.UserTBTableAdapter.Fill(User.AMADBDataSet.UserTB)
        Profile.UserTBTableAdapter.Fill(Profile.AMADBDataSet.UserTB)
        Audit.UserTBTableAdapter.Fill(Audit.AMADBDataSet.UserTB)
        GantiPassword.UserTBTableAdapter.Fill(GantiPassword.AMADBDataSet.UserTB)
    End Function

    Public Function AuditTBRefresh(seksi As String)
        If seksi = "P4C" Then
            Audit.AuditTBTableAdapter.Fill(Audit.AMADBDataSet.AuditTB)
            AuditDetail.AuditTBTableAdapter.Fill(AuditDetail.AMADBDataSet.AuditTB)
            InputAudit.AuditTBTableAdapter.Fill(InputAudit.AMADBDataSet.AuditTB)
            InputMaintenance.AuditTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.AuditTB)
        Else
            Audit.AuditTBTableAdapter.FillSeksi(Audit.AMADBDataSet.AuditTB, seksi)
            AuditDetail.AuditTBTableAdapter.FillSeksi(AuditDetail.AMADBDataSet.AuditTB, seksi)
            InputAudit.AuditTBTableAdapter.FillSeksi(InputAudit.AMADBDataSet.AuditTB, seksi)
            InputMaintenance.AuditTBTableAdapter.FillSeksi(InputMaintenance.AMADBDataSet.AuditTB, seksi)
        End If
    End Function

    Public Function KeretaTBRefresh(seksi As String)
        If seksi = "P4C" Then
            daftaraudit.KeretaTBTableAdapter.Fill(daftaraudit.AMADBDataSet.KeretaTB)
            InputKereta.KeretaTBTableAdapter.Fill(InputKereta.AMADBDataSet.KeretaTB)
            InputAudit.KeretaTBTableAdapter.Fill(InputAudit.AMADBDataSet.KeretaTB)
            InputAudit.KeretaTBTableAdapter.Fill(InputAudit.AMADBDataSet.KeretaTB)
            Kereta.KeretaTBTableAdapter.Fill(Kereta.AMADBDataSet.KeretaTB)
            InputMaintenance.KeretaTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.KeretaTB)
            daftarmaintenance.KeretaTBTableAdapter.Fill(daftarmaintenance.AMADBDataSet.KeretaTB)
        Else
            daftaraudit.KeretaTBTableAdapter.FillSeksi(daftaraudit.AMADBDataSet.KeretaTB, seksi)
            InputKereta.KeretaTBTableAdapter.FillSeksi(InputKereta.AMADBDataSet.KeretaTB, seksi)
            InputAudit.KeretaTBTableAdapter.FillSeksi(InputAudit.AMADBDataSet.KeretaTB, seksi)
            InputAudit.KeretaTBTableAdapter.FillSeksi(InputAudit.AMADBDataSet.KeretaTB, seksi)
            Kereta.KeretaTBTableAdapter.FillSeksi(Kereta.AMADBDataSet.KeretaTB, seksi)
            InputMaintenance.KeretaTBTableAdapter.FillSeksi(InputMaintenance.AMADBDataSet.KeretaTB, seksi)
            daftarmaintenance.KeretaTBTableAdapter.FillSeksi(daftarmaintenance.AMADBDataSet.KeretaTB, seksi)
        End If
    End Function

    Public Function KatKeretaTBRefresh(seksi As String)
        If seksi = "P4C" Then
            InputAudit.KatKeretaTBTableAdapter.Fill(InputAudit.AMADBDataSet.KatKeretaTB)
            InputKereta.KatKeretaTBTableAdapter.Fill(InputKereta.AMADBDataSet.KatKeretaTB)
            KatKereta.KatKeretaTBTableAdapter.Fill(KatKereta.AMADBDataSet.KatKeretaTB)
            InputKatKereta.KatKeretaTBTableAdapter.Fill(InputKatKereta.AMADBDataSet.KatKeretaTB)
            UpdateKatKereta.KatKeretaTBTableAdapter.Fill(UpdateKatKereta.AMADBDataSet.KatKeretaTB)
            KatKeretaDetail.KatKeretaTBTableAdapter.Fill(KatKeretaDetail.AMADBDataSet.KatKeretaTB)
            Kereta.KatKeretaTBTableAdapter.Fill(Kereta.AMADBDataSet.KatKeretaTB)
            Audit.KatKeretaTBTableAdapter.Fill(KatKereta.AMADBDataSet.KatKeretaTB)
            InputMaintenance.KatKeretaTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.KatKeretaTB)
        Else
            InputAudit.KatKeretaTBTableAdapter.FillSeksi(InputAudit.AMADBDataSet.KatKeretaTB, seksi)
            InputKereta.KatKeretaTBTableAdapter.FillSeksi(InputKereta.AMADBDataSet.KatKeretaTB, seksi)
            KatKereta.KatKeretaTBTableAdapter.FillSeksi(KatKereta.AMADBDataSet.KatKeretaTB, seksi)
            InputKatKereta.KatKeretaTBTableAdapter.FillSeksi(InputKatKereta.AMADBDataSet.KatKeretaTB, seksi)
            UpdateKatKereta.KatKeretaTBTableAdapter.FillSeksi(UpdateKatKereta.AMADBDataSet.KatKeretaTB, seksi)
            KatKeretaDetail.KatKeretaTBTableAdapter.FillSeksi(KatKeretaDetail.AMADBDataSet.KatKeretaTB, seksi)
            Kereta.KatKeretaTBTableAdapter.FillSeksi(Kereta.AMADBDataSet.KatKeretaTB, seksi)
            Audit.KatKeretaTBTableAdapter.FillSeksi(KatKereta.AMADBDataSet.KatKeretaTB, seksi)
            InputMaintenance.KatKeretaTBTableAdapter.FillSeksi(InputMaintenance.AMADBDataSet.KatKeretaTB, seksi)
        End If
    End Function

    Public Function MaintenanceTBRefresh(seksi As String)
        If seksi = "P4C" Then
            Maintenance.MaintenanceTBTableAdapter.Fill(Maintenance.AMADBDataSet.MaintenanceTB)
            InputMaintenance.MaintenanceTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.MaintenanceTB)
        Else
            Maintenance.MaintenanceTBTableAdapter.FillSeksi(Maintenance.AMADBDataSet.MaintenanceTB, seksi)
            InputMaintenance.MaintenanceTBTableAdapter.FillSeksi(InputMaintenance.AMADBDataSet.MaintenanceTB, seksi)
        End If
    End Function

    Public Function MaintenanceDetTBRefresh()
        InputMaintenance.MaintenanceDetTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.MaintenanceDetTB)
    End Function

    Public Function ToolsTBRefresh()
        ToolsOrder.ToolsTBTableAdapter.Fill(ToolsOrder.AMADBDataSet.ToolsTB)
        ToolsMasuk.ToolsTBTableAdapter.Fill(ToolsMasuk.AMADBDataSet.ToolsTB)
        MenuUtama.ToolsTBTableAdapter.Fill(MenuUtama.AMADBDataSet.ToolsTB)
        Part.ToolsTBTableAdapter.Fill(Part.AMADBDataSet.ToolsTB)
        WarningPart.ToolsTBTableAdapter.Fill(WarningPart.AMADBDataSet.ToolsTB)
        InputPart.ToolsTBTableAdapter.Fill(InputPart.AMADBDataSet.ToolsTB)
        UpdatePart.ToolsTBTableAdapter.Fill(UpdatePart.AMADBDataSet.ToolsTB)
        InputMaintenance.ToolsTBTableAdapter.Fill(InputMaintenance.AMADBDataSet.ToolsTB)
    End Function

    Public Function JudgementTBRefresh()
        InputAudit.JudgementTBTableAdapter.Fill(InputAudit.AMADBDataSet.JudgementTB)
    End Function

    Public Function AuditDetTBRefresh()
        InputAudit.AuditDetTBTableAdapter.Fill(InputAudit.AMADBDataSet.AuditDetTB)
    End Function
End Module
