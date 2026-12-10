Imports AdvancedHMIDrivers
Public Class ShiftDefinitions
    Implements IDisposable

    Private _Shifts As Dictionary(Of String, PLCShiftsStructure)
    Private ModbusTCP As ModbusTcpCom
    Private Errors As ErrRef

    Public Sub Dispose() Implements IDisposable.Dispose
        If ModbusTCP IsNot Nothing Then
            ModbusTCP.Dispose()
            ModbusTCP = Nothing
        End If
    End Sub
#Region " Constructor "
    Public Sub New(Shifts As Dictionary(Of String, PLCShiftsStructure))
        Errors = New ErrRef("gForms", "ShiftDefinitionsErrors")

        _Shifts = New Dictionary(Of String, PLCShiftsStructure)
        _Shifts = Shifts

        ModbusTCP = New ModbusTcpCom
        With ModbusTCP
            .DisableSubscriptions = False
            Using SettingLoader As New PLCSettings
                SettingLoader.GenerateSettingsCollection()
                .IPAddress = SettingLoader.PLCSettings.StringBase("IP")
            End Using
            .PollRateOverride = 0
            .TcpipPort = CType(502, UShort)
            .UnitId = CType(1, Byte)
        End With
    End Sub
#End Region

    Public Function MoveShiftsToPLC() As Boolean
        Dim result As Boolean = True
        Dim StartAddress As Integer = 404511

        Using ping As New Pinger(ModbusTCP.IPAddress)
            If Not ping.PingServer Then
                Throw New AccessViolationException(Errors.GetError(2320))
                Return False
            End If
        End Using

        Try
            For i As Integer = 0 To _Shifts.Count - 1
                With _Shifts.ElementAt(i).Value
                    StartAddress += (.LineNo - 1) * 21 + (.ShiftNo - 1) * 7
                    ModbusTCP.Write(StartAddress, .ShiftID)
                    ModbusTCP.Write(StartAddress + 1, .StartRange.Hour)
                    ModbusTCP.Write(StartAddress + 2, .StartRange.Minute)
                    ModbusTCP.Write(StartAddress + 3, .StartRange.Second)
                    ModbusTCP.Write(StartAddress + 4, .EndRange.Hour)
                    ModbusTCP.Write(StartAddress + 5, .EndRange.Minute)
                    ModbusTCP.Write(StartAddress + 6, .EndRange.Second)
                End With
            Next
        Catch ex As Exception
            Throw New InvalidProgramException(Errors.GetError(2310))
            result = False
        End Try

        Return result
    End Function
End Class
