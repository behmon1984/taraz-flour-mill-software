Public Class frmSchematic
    Implements IFactorySpecifiedForms

    Private ping As Pinger
    Private SettingLoader As New PLCSettings
    Private RaiseNetError As errEffects.NetworkError
    Private NetworkErrorCount As SByte = 0
    Private adpt_SuperReset As dsSAMAXTableAdapters.supervisorityresetTableAdapter
    Private SupervisorCounters As String()
    Private SupervisoryZeroCount As Integer()

    Private _ConnectionString As String = String.Empty
#Region " Constructor "
    Public Sub New(ConnectionString As String)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        adpt_SuperReset = New dsSAMAXTableAdapters.supervisorityresetTableAdapter
        adpt_SuperReset.ResetZeroCounter()
        SupervisorCounters = {0, 0}
        SupervisoryZeroCount = {0, 0}
    End Sub
    Sub LoadSettings() Implements IFactorySpecifiedForms.LoadPLCSettings
        Try
            SettingLoader.GenerateSettingsCollection()
        Catch ex As DllNotFoundException
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

#Region " Comm "
    Private Sub frmSchematic_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmSchematic_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadSettings()
        With SettingLoader.PLCSettings
            ping = New Pinger(.StringBase("IP"))
            ModbusTcpCom1.IPAddress = .StringBase("IP")
        End With

        FillSilos()
        cmbSilos1.SelectedIndex = -1
        cmbSilos2.SelectedIndex = -1
        chkAutomaticChangeSilos.Checked = True

        RaiseNetError = New errEffects.NetworkError(GroupBox1, PictureBox1)

        tmrPing.Start()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillSilos()
        Me.VSilosProductsTableAdapter.FillSiloProducts(Me.DsSAMAX.vSilosProducts, True)
        If DsSAMAX.vSilosProducts.Rows.Count > 0 Then
            For Each row As DataRow In DsSAMAX.vSilosProducts.Rows
                Try
                    CType(Me.Controls.Find(String.Format("lblSilo{0}", row("SiloNumber")), True)(0), TLabel.TLabel).LabelText = row("ProductName")
                Catch ex As Exception
                End Try
            Next
        End If
    End Sub
#End Region

#Region " GetData Hanldes "
    Private Sub tmrPing_Tick(sender As Object, e As EventArgs) Handles tmrPing.Tick
        If Not ping.PingServer Then
            RaiseNetError.RaiseError(tmrPing, NetworkErrorCount, PictureBox1.Image)
            Return
        End If

        Try
            Dim StartPckingRTC As String() = ModbusTcpCom1.Read("404228", 7)
            blblStartPacking.Value = String.Format("{0}:{1}:{2}", StartPckingRTC(4), StartPckingRTC(5), StartPckingRTC(6))

            Dim SiloCounter_Machine As String() = ModbusTcpCom1.Read("404099", 5)
            For i As Integer = 1 To 5
                CType(Me.Controls.Find("blblSilo_Machine" & i, True)(0), TLabel.TLabel).LabelText = SiloCounter_Machine(i - 1)
            Next
            Dim SiloCounter_Stock As String() = ModbusTcpCom1.Read("404104", 5)
            For i As Integer = 1 To 5
                CType(Me.Controls.Find("blblSilo_Stock" & i, True)(0), TLabel.TLabel).LabelText = SiloCounter_Stock(i - 1)
            Next

            Dim gTopValve As String() = ModbusTcpCom1.Read("002106", 5)
            For i As Integer = 2 To 5
                CType(Me.Controls.Find("giReversePath" & i, True)(0), AdvancedHMIControls.GraphicIndicator).ValueSelect1 = CBool(gTopValve(i - 1)) ' CBool(ModbusTcpCom1.Read((2105 + i).ToString.PadLeft(6, "00")))
            Next
            Dim gBotValve As String() = ModbusTcpCom1.Read("002101", 5)
            For i As Integer = 1 To 5
                CType(Me.Controls.Find("giBottomValve" & i, True)(0), AdvancedHMIControls.GraphicIndicator).ValueSelect1 = CBool(gBotValve(i - 1)) ' CBool(ModbusTcpCom1.Read((2100 + i).ToString.PadLeft(6, "00")))
            Next

            Dim Line1 As String() = ModbusTcpCom1.Read("404109", 51)
            blblSum_Machine1.Value = 0
            blblSum_Stock1.Value = 0
            For i As Integer = 0 To (UBound(Line1) / 10) - 1
                blblSum_Machine1.Value += CInt(Line1(9 + i * 10))
                blblSum_Stock1.Value += CInt(Line1(10 + i * 10))
            Next
            Dim Line2 As String() = ModbusTcpCom1.Read("404160", 51)
            blblSum_Machine2.Value = 0
            blblSum_Stock2.Value = 0
            For i As Integer = 0 To (UBound(Line2) / 10) - 1
                blblSum_Machine2.Value += CInt(Line2(9 + i * 10))
                blblSum_Stock2.Value += CInt(Line2(10 + i * 10))
            Next
            If chkAutomaticChangeSilos.Checked Then
                cmbSilos1.SelectedIndex = CInt(ModbusTcpCom1.Read("404098", 1)(0)) - 1
                cmbSilos2.SelectedIndex = cmbSilos1.SelectedIndex
                chkAutomaticChangeSilos.Checked = True
            End If

            If cmbSilos1.SelectedIndex >= 0 Then
                blblLine_Machine1.Value = Line1(9 + cmbSilos1.SelectedIndex * 10)
                blblLine_Stock1.Value = Line1(10 + cmbSilos1.SelectedIndex * 10)
            End If
            If cmbSilos2.SelectedIndex >= 0 Then
                blblLine_Machine2.Value = Line2(9 + cmbSilos1.SelectedIndex * 10)
                blblLine_Stock2.Value = Line2(10 + cmbSilos1.SelectedIndex * 10)
            End If

            giTopValve1.ValueSelect1 = CBool(ModbusTcpCom1.Read("002099"))
            giFiller1.ValueSelect1 = giTopValve1.ValueSelect1
            giTopValve2.ValueSelect1 = CBool(ModbusTcpCom1.Read("002100"))
            giFiller2.ValueSelect1 = giTopValve2.ValueSelect1

            giOutputDoor_Line1.ValueSelect1 = True
            giL1.ValueSelect1 = True

            giL1Stock1.ValueSelect1 = Not CBool(ModbusTcpCom1.Read("101055"))
            giL1Stock2.ValueSelect1 = giL1Stock1.ValueSelect1
            giL2Stock1.ValueSelect1 = Not CBool(ModbusTcpCom1.Read("101056"))
            giL2Stock2.ValueSelect1 = giL2Stock1.ValueSelect1
            giL2Stock3.ValueSelect1 = giL2Stock1.ValueSelect1
            giOutputDoor_Line2.ValueSelect1 = giL2Stock1.ValueSelect1
            giL1Machine1.ValueSelect1 = Not giL1Stock1.ValueSelect1
            giL1Machine2.ValueSelect1 = giL1Machine1.ValueSelect1
            giMachine.ValueSelect1 = giL1Machine1.ValueSelect1

            SupervisorCounters = ModbusTcpCom1.Read("404212", 2)
            blblLadingSensor.Value = SupervisorCounters(0) - SupervisoryZeroCount(0)
            blblStockSensor.Value = SupervisorCounters(1) - SupervisoryZeroCount(1)

            ' reset ErrorCounter every successful communication.
            ' Raise Error consecutive n-times.
            NetworkErrorCount = 0
            Try
                Dim errpb As PictureBox = CType(Me.Controls.Find(RaiseNetError.ErrorPictureBoxName, True)(0), PictureBox)
                With errpb
                    .Image = Nothing
                    .Dispose()
                    .SendToBack()
                End With
                GroupBox1.Controls.Remove(errpb)
                PictureBox1.Image = My.Resources.FactoryASchematic
            Catch ex As Exception
            End Try

            Me.Refresh()
        Catch ex As Exception
            RaiseNetError.RaiseError(tmrPing, NetworkErrorCount, PictureBox1.Image)
        End Try
    End Sub
#End Region

    Private Sub cmbSilos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSilos1.SelectedIndexChanged, cmbSilos2.SelectedIndexChanged
        chkAutomaticChangeSilos.Checked = False
    End Sub

#Region " Supervisority Counter Reset "
    Private Sub tsMachine_Toggled(sender As Object, e As EventArgs) Handles tsMachine.Toggled
        SupervisoryZeroCount(0) = 0

        If tsMachine.IsOn Then
            Dim dlgResult As DialogResult = Show3BQuestionBox({"آیا مایل به صفر کردن مقدار شمارنده نظارتی سرسره آرد هستید؟"}, "", MessageBoxDefaultButton.Button2)
            Select Case dlgResult
                Case Windows.Forms.DialogResult.Yes
                    ' Show Lading Counter
                    adpt_SuperReset.ResetMachineCounter(CInt(blblLadingSensor.Value))
                    SupervisoryZeroCount(0) = CInt(blblLadingSensor.Value)
                Case Windows.Forms.DialogResult.No
                    ' Show TotalCounter
                    SupervisoryZeroCount(0) = adpt_SuperReset.GetMachineZeroCountr
                Case Windows.Forms.DialogResult.Cancel
                    tsMachine.IsOn = False
                    SupervisoryZeroCount(0) = 0
            End Select
        End If
        blblLadingSensor.Value = SupervisorCounters(0) - SupervisoryZeroCount(0)
    End Sub
    Private Sub tsStock_Toggled(sender As Object, e As EventArgs) Handles tsStock.Toggled
        SupervisoryZeroCount(1) = 0

        If tsStock.IsOn Then
            Dim dlgResult As DialogResult = Show3BQuestionBox({"آیا مایل به صفر کردن مقدار شمارنده نظارتی سرسره سبوس هستید؟"}, "", MessageBoxDefaultButton.Button2)
            Select Case dlgResult
                Case Windows.Forms.DialogResult.Yes
                    ' Show Lading Counter
                    adpt_SuperReset.ResetStockCounter(CInt(blblStockSensor.Value))
                    SupervisoryZeroCount(1) = CInt(blblStockSensor.Value)
                Case Windows.Forms.DialogResult.No
                    ' Show TotalCounter
                    SupervisoryZeroCount(1) = adpt_SuperReset.GetStockZeroCounter
                Case Windows.Forms.DialogResult.Cancel
                    tsStock.IsOn = False
                    SupervisoryZeroCount(1) = 0
            End Select
        End If
        blblStockSensor.Value = SupervisorCounters(1) - SupervisoryZeroCount(1)
    End Sub
#End Region

End Class
