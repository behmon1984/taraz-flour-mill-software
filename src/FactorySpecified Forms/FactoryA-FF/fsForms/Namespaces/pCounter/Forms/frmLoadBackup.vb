Public Class frmLoadBackup
    Implements IFactorySpecifiedForms

    Private ping As Pinger
    Private pCalendar As New Calendar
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

#Region " Comm "
    Private Sub frmLoadBackup_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmLoadBackup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSettings()
        With SettingLoader.PLCSettings
            StartAdrs = .StringBase("RetentiveStart")
            WeeklyCount = Math.Abs(.IntegerBase("SiloCounter_Offset") - .IntegerBase("RegistersCount")) * 7
            EndAdrs = StartAdrs + WeeklyCount - 1
            ping = New Pinger(.StringBase("IP"))
        End With

        btnWeeklyEnabler()
    End Sub
#End Region

#Region " Read Backup "
    Private StartAdrs, EndAdrs, WeeklyCount As Integer

    ' Fetching Data
    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If Not ping.PingServer Then
            Return
        End If
        StartAdrs = EndAdrs + 1
        EndAdrs = StartAdrs + WeeklyCount - 1
        btnWeeklyEnabler()

        FetchData()
    End Sub
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If Not ping.PingServer Then
            Return
        End If
        EndAdrs = StartAdrs - 1
        StartAdrs = EndAdrs - WeeklyCount + 1
        btnWeeklyEnabler()

        FetchData()
    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If Not ping.PingServer Then
            Return
        End If
        btnWeeklyEnabler()
        FetchData()
    End Sub
    Private Sub FetchData()
        Dim _EndAdrs As Integer = EndAdrs
        If _EndAdrs > SettingLoader.PLCSettings.StringBase("RetentiveEnd") Then
            _EndAdrs = (_EndAdrs - StartAdrs) \ (WeeklyCount / 7) * (WeeklyCount / 7) + StartAdrs - 1
        End If
        For index As Byte = 0 To 6
            ShowBackupRegisters(index + 1, ModbusTcpCom1.Read(404097 + StartAdrs + (index * (WeeklyCount / 7)), WeeklyCount / 7))
        Next
    End Sub


    Private Sub btnWeeklyEnabler()
        btnPrevious.Enabled = EndAdrs < SettingLoader.PLCSettings.StringBase("RetentiveEnd")
        btnNext.Enabled = StartAdrs > SettingLoader.PLCSettings.StringBase("RetentiveStart")
    End Sub
#End Region

#Region " Show Data "
    Private Function ConcatDate(words As String(), firstStartIndex As Integer, secondStartIndex As Integer) As String
        Dim result As String = String.Empty

        If words(firstStartIndex + 3) = 0 Then
            Return ""
        End If
        Dim d1 As New DateTime(words(firstStartIndex), words(firstStartIndex + 2), words(firstStartIndex + 3))
        If words(secondStartIndex + 3) = 0 Then
            Return ""
        End If
        Dim d2 As New DateTime(words(secondStartIndex), words(secondStartIndex + 2), words(secondStartIndex + 3))
        If d1 > d2 Then
            result = String.Format("{0} {1}", pCalendar.Weekday(words(firstStartIndex + 1) - 1), pCalendar.ConvertToPesian(d1.Year, d1.Month, d1.Day))
        Else
            result = String.Format("{0} {1}", pCalendar.Weekday(words(secondStartIndex + 1) - 1), pCalendar.ConvertToPesian(d2.Year, d2.Month, d2.Day))
        End If

        Return result
    End Function
    Private Function ConcatTime(words As String(), firstStartIndex As Integer, secondStartIndex As Integer) As String
        Dim result As String = String.Empty

        If words(firstStartIndex + 2) = 0 Then
            Return ""
        End If
        Dim t1 As New DateTime(0, 0, 0, words(firstStartIndex), words(firstStartIndex + 1), words(firstStartIndex + 2))
        If words(secondStartIndex + 2) = 0 Then
            Return ""
        End If
        Dim t2 As New DateTime(0, 0, 0, words(secondStartIndex), words(secondStartIndex + 1), words(secondStartIndex + 2))
        If t1 > t2 Then
            result = String.Format("{0}:{1}:{2}", t1.Hour, t1.Minute, t1.Second)
        Else
            result = String.Format("{0}:{1}:{2}", t2.Hour, t2.Minute, t2.Second)
        End If

        Return result
    End Function
    Private Sub ShowBackupRegisters(ByVal unit As Integer, ByVal words As String())
        Dim total As Integer
        Dim ctrl As AdvancedHMIControls.BasicLabel
        Dim tt As String = String.Empty

        For i = 0 To SettingLoader.PLCSettings.IntegerBase("SiloCount") - 1
            total += words(i) + words(i + SettingLoader.PLCSettings.IntegerBase("SiloCount"))
            ctrl = CType(Me.Controls.Find(String.Format("blblLine_Machine{0}{1}", unit, i + 1), True)(0), AdvancedHMIControls.BasicLabel)
            tt = ConcatDate(words, 10, 19)

            ' ===============================
            ' Counter value
            ctrl.Value = words(i)
            ' Line Date
            ToolTip1.SetToolTip(ctrl, tt)
            ' ===============================


            ctrl = CType(Me.Controls.Find(String.Format("blblLine_Stock{0}{1}", unit, i + 1), True)(0), AdvancedHMIControls.BasicLabel)
            ctrl.Value = words(i + SettingLoader.PLCSettings.IntegerBase("SiloCount"))
            ToolTip1.SetToolTip(ctrl, tt)
        Next
        ctrl = CType(Me.Controls.Find(String.Format("blblLine_Total{0}", unit), True)(0), AdvancedHMIControls.BasicLabel)
        tt = ConcatTime(words, 14, 23)

        ' ===============================
        ' Line total value
        ctrl.Value = total
        ' Last Bag Time
        ToolTip1.SetToolTip(ctrl, tt)
        ' ===============================
    End Sub
#End Region

End Class