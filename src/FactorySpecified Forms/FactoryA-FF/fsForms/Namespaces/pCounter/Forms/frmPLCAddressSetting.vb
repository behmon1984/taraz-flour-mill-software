Public Class frmPLCAddressSetting
    Implements IFactorySpecifiedForms

    Private SettingLoader As New PLCSettings
    Private _ConnectionString As String = String.Empty
#Region " Constructor "
    Public Sub New(ConnectionString As String)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)
    End Sub
    Protected Sub LoadSettings() Implements IFactorySpecifiedForms.LoadPLCSettings
        Try
            SettingLoader.GenerateSettingsCollection()
        Catch ex As DllNotFoundException
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

#Region " Common "
    Private Sub frmPLCAddressSetting_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub

    Private Sub frmPLCAddressSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSettings()
        ReadSettings()
    End Sub
#End Region

#Region " Load & Save Settings "
    Private Sub ReadSettings()
        With SettingLoader.PLCSettings
            txtMAC.Text = .StringBase("MAC")
            txtIP.Text = .StringBase("IP")

            ntxtLineCount.Value = .IntegerBase("LineCount")
            ntxtTankCount.Value = .IntegerBase("TankCount")
            ntxtSiloCount.Value = .IntegerBase("SiloCount")

            mtxtCoilsAddress.Text = .StringBase("CoilsAddress")
            ntxtCoilsCount.Value = .IntegerBase("CoilsCount")
            mtxtRegistersStartAddress.Text = .IntegerBase("RegistersAddress")
            ntxtRegistersCount.Value = .IntegerBase("RegistersCount")
            mtxtRetentiveStart.Text = .StringBase("RetentiveStart")
            mtxtRetentiveEnd.Text = .StringBase("RetentiveEnd")

            ntxtTankSilo_Offset.Value = .IntegerBase("TankSilo_Offset")
            ntxtPipe_Offset.Value = .IntegerBase("Pipe_Offset")
            ntxtTank_Offset.Value = .IntegerBase("Tank_Offset")
            ntxtTankCounter_Offset.Value = .IntegerBase("TankCounter_Offset")
            ntxtLineRTC_Offset.Value = .IntegerBase("LineRTC_Offset")
            ntxtTankRTC_Offset.Value = .IntegerBase("TankRTC_Offset")
            ntxtSiloCounter_Offset.Value = .IntegerBase("SiloCounter_Offset")
        End With
    End Sub
    Private Sub SaveSettings()
        Dim PLCSetting As PLCSettingsStructure
        With PLCSetting
            .StringBase = New Dictionary(Of String, String)
            .IntegerBase = New Dictionary(Of String, Integer)
            .BooleanBase = New Dictionary(Of String, Boolean)


            .StringBase("LineCount") = ntxtLineCount.Value
            .StringBase("TankCount") = ntxtTankCount.Value
            .StringBase("SiloCount") = ntxtSiloCount.Value

            .StringBase("CoilsAddress") = mtxtCoilsAddress.Text
            .StringBase("CoilsCount") = ntxtCoilsCount.Value
            .IntegerBase("RegistersAddress") = mtxtRegistersStartAddress.Text
            .StringBase("RegistersCount") = ntxtRegistersCount.Value
            .StringBase("RetentiveStart") = mtxtRetentiveStart.Text
            .StringBase("RetentiveEnd") = mtxtRetentiveEnd.Text

            .StringBase("TankSilo_Offset") = ntxtTankSilo_Offset.Value
            .StringBase("Pipe_Offset") = ntxtPipe_Offset.Value
            .StringBase("Tank_Offset") = ntxtTank_Offset.Value
            .StringBase("TankCounter_Offset") = ntxtTankCounter_Offset.Value
            .StringBase("LineRTC_Offset") = ntxtLineRTC_Offset.Value
            .StringBase("TankRTC_Offset") = ntxtTankRTC_Offset.Value
            .StringBase("SiloCounter_Offset") = ntxtSiloCounter_Offset.Value
        End With

        SettingLoader.CommitSettings(PLCSetting)
    End Sub
#End Region

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        SaveSettings()

        String.Format("تنظیمات ثبت شد").ShowInfoMessageBox()
    End Sub

End Class