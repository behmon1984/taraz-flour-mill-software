Imports AdvancedHMIDrivers

Public Class frmSyncToDatabase
    Private pCalendar As Calendar
    Private LineCount As Integer = 0
    Private Errors As ErrRef

    Private _ApplicationCode As Byte = 0
    Private _ConnectionString As String = String.Empty
#Region " Constructor "
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="ApplicationCode">Application Code.</param>
    Public Sub New(ConnectionString As String, ApplicationCode As Integer)
        InitializeComponent()

        pCalendar = New Calendar
        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        Errors = New ErrRef("gForms", "SyncToDatabaseErrors")
        _ApplicationCode = ApplicationCode
    End Sub
#End Region

#Region " Common "
    Private Sub frmSyncToDB_pCounter_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmSyncToDB_pCounter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using SettingLoader As New PLCSettings
            SettingLoader.GenerateSettingsCollection()
            LineCount = SettingLoader.PLCSettings.IntegerBase("LineCount")
        End Using

        txtFromDate.EditValue = pCalendar.CurrentDate
        txtToDate.EditValue = pCalendar.CurrentDate

        Dim dt As dsSAMAX.synchistoryDataTable = SynchistoryTableAdapter.GetLastSyncDate(CInt(_ApplicationCode))
        If dt.Rows.Count > 0 Then
            txtFromDate.EditValue = Strings.Left(dt(0)("ToDate").ToString, 10)
        End If

        FillHistory()
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillHistory()
        SynchistoryTableAdapter.FillHistory(Me.DsSAMAX.synchistory, CInt(_ApplicationCode))
    End Sub
#End Region

    Private Sub btnSync_Click(sender As Object, e As EventArgs) Handles btnSync.Click
        Dim SyncResult As Boolean = False
        Dim FromDate As Date = pCalendar.ConvertToGregorian(txtFromDate.EditValue)
        Dim ToDate As Date = pCalendar.ConvertToGregorian(txtToDate.EditValue)

        Select Case _ApplicationCode
            Case 1 ' pCounter
                SyncResult = Sync_pCounter(FromDate, ToDate)
            Case 2 ' FlourSiloLM
                SyncResult = Sync_FlourSiloLM(FromDate, ToDate)
        End Select

        ' Insert new SyncHistory row to database
        SynchistoryTableAdapter.Insert(Now, FromDate, ToDate, CInt(_ApplicationCode), SyncResult)
        FillHistory()
        If SyncResult Then
            String.Format("همگام سازی با بانک اطلاعاتی انجام شد.").ShowInfoMessageBox()
        End If
    End Sub
#Region " Sync from pCounter "
    Private Function Sync_pCounter(FromDate As Date, ToDate As Date) As Boolean
        Dim SyncResult As Boolean = False
        Dim PLCData As New Dictionary(Of String, PLCDataStructure_pCounter)

        Try
            ' Load data from PLC and save to Database
            PLCData = GetPLCBackup_pCounter(FromDate, ToDate)
        Catch ex As Exception
            ex.ShowExceptionMessage("")
        End Try
        ' Load data from PLC and save to Database
        Try
            Using adpt_counter As New dsSAMAXTableAdapters.CountersTableAdapter
                Dim dt_counter As dsSAMAX.CountersDataTable = adpt_counter.GetDataBy
                Dim CounterRow As dsSAMAX.CountersRow

                Dim adpt_silos As New dsSAMAXTableAdapters.SilosTableAdapter

                Dim adpt_supervisorycontrol As New dsSAMAXTableAdapters.supervisoritycontrolTableAdapter
                Dim dt_supervisory As dsSAMAX.supervisoritycontrolDataTable = adpt_supervisorycontrol.GetDataBy
                Dim SupervisoryControlRow As dsSAMAX.supervisoritycontrolRow

                Dim SiloID As Integer
                If PLCData.Count = 0 Then
                    Return False
                End If
                For Each data As KeyValuePair(Of String, PLCDataStructure_pCounter) In PLCData
                    With data.Value
                        ' Summary with supervisory data
                        If .counter = 0 Then
                            SupervisoryControlRow = dt_supervisory.NewsupervisoritycontrolRow
                            SupervisoryControlRow.DateTime = .LastTime.ToString("yyyy-MM-dd hh:mm:ss")
                            SupervisoryControlRow.MachineCounter = .ShiftID
                            SupervisoryControlRow.StockCounter = .SiloID
                            If dt_supervisory.Select(String.Format("(DateTime = '{0}') AND (MachineCounter = {1}) AND (StockCounter = {2})", Convert.ToDateTime(.LastTime.ToString("yyyy-MM-dd")), .ShiftID, .SiloID), "", DataViewRowState.OriginalRows).Length > 0 Then
                                Continue For
                            End If
                            dt_supervisory.AddsupervisoritycontrolRow(SupervisoryControlRow)

                        Else
                            SiloID = adpt_silos.GetSiloID(.SiloID)
                            CounterRow = dt_counter.NewCountersRow
                            CounterRow.SiloID = SiloID
                            CounterRow.DateTime = .LastTime.ToString("yyyy-MM-dd hh:mm:ss")
                            CounterRow.BagCount = .counter
                            CounterRow.ShiftID = .ShiftID
                            CounterRow.LadingOrStock = .LadingOrStock
                            If dt_counter.Select(String.Format("(SiloID = {0}) AND (DateTime = '{1}') AND (BagCount = {2}) AND (ShiftID = {3}) AND (LadingOrStock = {4})", SiloID, Convert.ToDateTime(.LastTime.ToString("yyyy-MM-dd")), .counter, .ShiftID, Convert.ToByte(.LadingOrStock)), "", DataViewRowState.OriginalRows).Length > 0 Then
                                Continue For
                            End If
                            dt_counter.AddCountersRow(CounterRow)
                        End If
                    End With
                Next
                adpt_counter.Update(dt_counter)
                adpt_supervisorycontrol.Update(dt_supervisory)
                SyncResult = True
            End Using
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2430))
        End Try

        Return SyncResult
    End Function
    Private Function GetPLCBackup_pCounter(FromDate As DateTime, ToDate As DateTime) As Dictionary(Of String, PLCDataStructure_pCounter)
        Dim result As New Dictionary(Of String, PLCDataStructure_pCounter)
        Dim key As String = String.Empty
        Dim StartAddress As Integer = 0
        Dim EndAddress As Integer = 0
        Dim RecordSize As Integer = 10

        Dim ModbusTCP As New ModbusTcpCom
        With ModbusTCP
            .DisableSubscriptions = False
            Using SettingLoader As New PLCSettings
                SettingLoader.GenerateSettingsCollection()
                .IPAddress = SettingLoader.PLCSettings.StringBase("IP")
                'RecordSize = SettingLoader.PLCSettings.StringBase("RegistersCount")
                StartAddress = ModbusAddress_Data + SettingLoader.PLCSettings.StringBase("RetentiveStart")
                EndAddress = ModbusAddress_Data + SettingLoader.PLCSettings.StringBase("RetentiveEnd")
            End Using
            .PollRateOverride = 0
            .SynchronizingObject = Me
            .TcpipPort = CType(502, UShort)
            .UnitId = CType(1, Byte)
        End With

        Using ping As New Pinger(ModbusTCP.IPAddress)
            If Not ping.PingServer Then
                Throw New AccessViolationException(Errors.GetError(2420))
            End If
        End Using

        Try
            Do
                Dim PLCDatas As String() = ModbusTCP.Read(StartAddress, RecordSize)
                StartAddress += RecordSize

                Dim Data As New PLCDataStructure_pCounter
                If PLCDatas(2) = 0 OrElse PLCDatas(4) = 0 OrElse PLCDatas(5) = 0 Then
                    Continue Do
                End If
                With Data
                    .ShiftID = PLCDatas(0)
                    .SiloID = PLCDatas(1)
                    Dim strDate As String = String.Format("{1}/{2}/{0} {3}:{4}:{5}", 2000 + PLCDatas(2), PLCDatas(4), PLCDatas(5), PLCDatas(6), PLCDatas(7), PLCDatas(8))
                    .LastTime = Convert.ToDateTime(strDate)
                    .counter = CType(PLCDatas(9), Int16) And (UInt16.MaxValue - (1 << 15))
                    .LadingOrStock = Convert.ToBoolean(CType(PLCDatas(9), Int16) And (1 << 15))


                    If .LastTime.ToString("MM/dd/yyyy") >= FromDate.ToString("MM/dd/yyyy") AndAlso .LastTime.ToString("MM/dd/yyyy") <= ToDate.ToString("MM/dd/yyyy") Then
                        key = String.Format("SH{0}S{1}D{2}C{3}", .ShiftID, .SiloID, .LastTime, .counter)
                        If result.ContainsKey(key) Then
                            result.Remove(key)
                        End If
                        result.Add(key, Data)
                    End If
                End With
            Loop While StartAddress <= EndAddress
        Catch ex As Exception
            Throw New InvalidProgramException(Errors.GetError(2410))
        Finally
            ModbusTCP.Dispose()
        End Try

        Return result
    End Function
#End Region
#Region " Sync from FlourSiloLM "
    Private Function Sync_FlourSiloLM(FromDate As Date, ToDate As Date) As Boolean
        Dim SyncResult As Boolean = False
        Dim PLCData As New Dictionary(Of String, PLCDataStructure_FlourSiloLM)

        Try
            ' Load data from PLC and save to Database
            PLCData = GetPLCBackup_FlourSiloLM(FromDate, ToDate)
        Catch ex As Exception
            ex.ShowExceptionMessage("")
        End Try
        ' Load data from PLC and save to Database
        Try
            Using adpt_counter As New dsSAMAXTableAdapters.CountersTableAdapter
                Dim dt As dsSAMAX.CountersDataTable = adpt_counter.GetData
                Dim CounterRow As dsSAMAX.CountersRow
                For Each data As KeyValuePair(Of String, PLCDataStructure_FlourSiloLM) In PLCData
                    With data.Value
                        'CounterRow = dt.NewCountersRow
                        'CounterRow.SiloID = .SiloID
                        'CounterRow.DateTime = .LastTime
                        'CounterRow.BagCount = .counter
                        'CounterRow.ShiftID = .ShiftID
                        'CounterRow.LadingOrStock = .LadingOrStock
                        'If dt.Select(String.Format("(SiloID = {0}) AND (DateTime = {1}) AND (BagCount = {2}) AND (ShiftID = {3}) AND (LadingOrStock = {4})", .SiloID, .LastTime, .counter, .ShiftID, .LadingOrStock), "", DataViewRowState.OriginalRows).Length > 0 Then
                        '    Continue For
                        'End If
                        dt.AddCountersRow(CounterRow)
                    End With
                Next
                adpt_counter.Update(dt)
                SyncResult = True
            End Using
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2430))
        End Try

        Return SyncResult
    End Function
    Private Function GetPLCBackup_FlourSiloLM(FromDate As DateTime, ToDate As DateTime) As Dictionary(Of String, PLCDataStructure_FlourSiloLM)
        Dim result As New Dictionary(Of String, PLCDataStructure_FlourSiloLM)
        Dim StartAddress As Integer = 0
        Dim EndAddress As Integer = 0
        Dim RecordSize As Integer = 0

        Dim ModbusTCP As New ModbusTcpCom
        With ModbusTCP
            .DisableSubscriptions = False
            Using SettingLoader As New PLCSettings
                SettingLoader.GenerateSettingsCollection()
                .IPAddress = SettingLoader.PLCSettings.StringBase("IP")
                RecordSize = SettingLoader.PLCSettings.StringBase("RegistersCount")
                StartAddress = ModbusAddress_Data + SettingLoader.PLCSettings.StringBase("RetentiveStart")
                EndAddress = ModbusAddress_Data + SettingLoader.PLCSettings.StringBase("RetentiveEnd")
            End Using
            .PollRateOverride = 0
            .SynchronizingObject = Me
            .TcpipPort = CType(502, UShort)
            .UnitId = CType(1, Byte)
        End With

        Using ping As New Pinger(ModbusTCP.IPAddress)
            If Not ping.PingServer Then
                Throw New AccessViolationException(Errors.GetError(2420))
            End If
        End Using

        Try
            Do
                Dim PLCDatas As String() = ModbusTCP.Read(StartAddress, RecordSize)
                Dim Data As New PLCDataStructure_FlourSiloLM
                With Data
                    '.ShiftID = PLCDatas(0)
                    '.SiloID = PLCDatas(1)
                    '.LastTime = Date.Parse(String.Format("{0}-{1}-{2} {3}:{4}:{5}", PLCDatas(2), PLCDatas(4), PLCDatas(5), PLCDatas(6), PLCDatas(7), PLCDatas(8)))
                    '.counter = CType(PLCDatas(9), UInt16) And (UInt16.MaxValue - (1 << 15))
                    '.LadingOrStock = CType(PLCDatas(9), UInt16) And (1 << 15) <> 0

                    'If .LastTime >= FromDate AndAlso .LastTime <= ToDate Then
                    '    If result.ContainsKey(.LastTime) Then
                    '        result.Remove(.LastTime)
                    '    End If
                    '    result.Add(.LastTime, Data)
                    'End If
                End With

                StartAddress += RecordSize
            Loop While StartAddress <= EndAddress
        Catch ex As Exception
            Throw New InvalidProgramException(Errors.GetError(2410))
        End Try

        Return result
    End Function
#End Region

End Class
