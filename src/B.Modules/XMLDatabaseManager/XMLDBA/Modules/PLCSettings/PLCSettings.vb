Public Class PLCSettings
    Implements IDisposable

    Private dsPLCSettings As New dsPLCSettings
    Private dba As DBA

#Region " Properties "
    Private _PLCSettings As New PLCSettingsStructure
    Public ReadOnly Property PLCSettings As PLCSettingsStructure
        Get
            Return _PLCSettings
        End Get
    End Property
#End Region

#Region " DeConstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        If dsPLCSettings IsNot Nothing Then
            dsPLCSettings.Dispose()
            dsPLCSettings = Nothing
        End If
    End Sub
#End Region
#Region " Constructor "
    Public Sub New()
        With _PLCSettings
            .StringBase = New Dictionary(Of String, String)
            .IntegerBase = New Dictionary(Of String, Integer)
            .BooleanBase = New Dictionary(Of String, Boolean)
        End With

        dba = New DBA
        If Not dba.LoadDB(DBName, dsPLCSettings) Then
            Throw New DllNotFoundException("پایگاه اطلاعات تنظیمات PLC یافت نشد.")
        End If
    End Sub

#End Region
    Public Sub GenerateSettingsCollection()
        For Each sets As DataRow In dsPLCSettings.PLCSetting
            Select Case sets("ValueType")
                Case "String"
                    _PLCSettings.StringBase.Add(sets("SettingName"), sets("SettingValue"))
                Case "Int32"
                    _PLCSettings.IntegerBase.Add(sets("SettingName"), CInt(sets("SettingValue")))
                Case "Boolean"
                    _PLCSettings.BooleanBase.Add(sets("SettingName"), Convert.ToBoolean(sets("SettingValue")))
            End Select
        Next
    End Sub

    Public Sub CommitSettings(PLCSetting As PLCSettingsStructure)
        For Each keyval As KeyValuePair(Of String, String) In PLCSetting.StringBase
            With dsPLCSettings.PLCSetting
                For Each sets As DataRow In .Select(String.Format("SettingName = '{0}'", keyval.Key))
                    sets("SettingValue") = keyval.Value
                Next
            End With
        Next
        For Each keyval As KeyValuePair(Of String, Integer) In PLCSetting.IntegerBase
            With dsPLCSettings.PLCSetting
                For Each sets As DataRow In .Select(String.Format("SettingName = '{0}'", keyval.Key))
                    sets("SettingValue") = keyval.Value
                Next
            End With
        Next
        For Each keyval As KeyValuePair(Of String, Boolean) In PLCSetting.BooleanBase
            With dsPLCSettings.PLCSetting
                For Each sets As DataRow In .Select(String.Format("SettingName = '{0}'", keyval.Key))
                    sets("SettingValue") = keyval.Value
                Next
            End With
        Next
        dba.WriteDB(DBName, dsPLCSettings)
    End Sub
End Class