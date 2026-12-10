Public Module PublicTypes
#Region " PLC Settings "
    Public Structure PLCSettingsStructure
        Dim StringBase As Dictionary(Of String, String)
        Dim IntegerBase As Dictionary(Of String, Integer)
        Dim BooleanBase As Dictionary(Of String, Boolean)
    End Structure
#End Region

#Region " PLC Shifts "
    Public Structure PLCShiftsStructure
        Dim LineNo As Integer
        Dim ShiftID As Int32
        Dim ShiftNo As Int16
        Dim StartRange As ShiftRangeStructure
        Dim EndRange As ShiftRangeStructure
    End Structure
    Public Structure ShiftRangeStructure
        Dim Hour As Integer
        Dim Minute As Integer
        Dim Second As Integer
    End Structure
#End Region

#Region " PLC Data "
    Public Structure PLCDataStructure_pCounter
        Dim ShiftID As Int32
        Dim SiloID As Int32
        Dim LastTime As DateTime
        Dim counter As UInt16
        Dim LadingOrStock As Boolean
    End Structure

    Public Structure PLCDataStructure_FlourSiloLM

    End Structure
#End Region

End Module
