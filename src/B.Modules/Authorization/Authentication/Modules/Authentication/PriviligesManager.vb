Imports XMLDBManager
Imports XMLDBManager.DBA
Public Class PriviligesManager
    Implements IDisposable

    Private _ApplicationCode As Integer
    Private dsPriviligesDef As New dsRoleDefinition
    Private Errors As ErrRef

#Region " Properties "
    Private _groupVisiblePriviliges As Dictionary(Of String, Boolean)
    Private _groupEnabledPriviliges As Dictionary(Of String, Boolean)
    Private _itemVisiblePriviliges As Dictionary(Of String, Integer)
    Private _itemEnabledPriviliges As Dictionary(Of String, Boolean)
    Public ReadOnly Property GroupVisiblePriviliges As Dictionary(Of String, Boolean)
        Get
            Return _groupVisiblePriviliges
        End Get
    End Property
    Public ReadOnly Property GroupEnabledPriviliges As Dictionary(Of String, Boolean)
        Get
            Return _groupEnabledPriviliges
        End Get
    End Property
    Public ReadOnly Property ItemVisiblePriviliges As Dictionary(Of String, Integer)
        Get
            Return _itemVisiblePriviliges
        End Get
    End Property
    Public ReadOnly Property ItemEnabledPriviliges As Dictionary(Of String, Boolean)
        Get
            Return _itemEnabledPriviliges
        End Get
    End Property
#End Region

#Region " DeConstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        If dsPriviligesDef IsNot Nothing Then
            dsPriviligesDef.Dispose()
            dsPriviligesDef = Nothing
        End If
    End Sub
#End Region
#Region " Constructor "
    Public Sub New(ApplicationCode As Integer, PriviligesDatabasePath As String)
        _groupVisiblePriviliges = New Dictionary(Of String, Boolean)
        _groupEnabledPriviliges = New Dictionary(Of String, Boolean)
        _itemVisiblePriviliges = New Dictionary(Of String, Integer)
        _itemEnabledPriviliges = New Dictionary(Of String, Boolean)
        _ApplicationCode = ApplicationCode

        Errors = New ErrRef("Authentication", "PriviligesErrors")

        If Not DBA.LoadDB(PriviligesDatabasePath, dsPriviligesDef) Then
            Throw New DllNotFoundException(Errors.GetError(1110))
        End If
    End Sub
#End Region

    Public Function GetPriviligesGroups() As DataRow()
        Return dsPriviligesDef.GroupPriviliges.Select(String.Format("ApplicationCode = {0}", _ApplicationCode))
    End Function
    Public Function GetPriviligesItems(GroupID As Integer) As DataRow()
        Return dsPriviligesDef.ItemPriviliges.Select(String.Format("GroupID = {0}", GroupID))
    End Function

    Public Function GenerateEmptyPriviliges() As String
        Dim EmptyPriviliges As String = String.Empty
        Dim index As Integer = -1
        Dim GroupIDs(dsPriviligesDef.GroupPriviliges.Rows.Count - 1) As Integer

        Dim rows As DataRow() = dsPriviligesDef.GroupPriviliges.Select(String.Format("ApplicationCode = {0}", CInt(_ApplicationCode)))
        ReDim GroupIDs(UBound(rows))
        For Each def As DataRow In rows
            index += 1
            GroupIDs(index) = CInt(def("GroupID"))
        Next
        EmptyPriviliges = String.Format("{0},{1},", Strings.StrDup(rows.Count, "0"), Strings.StrDup(rows.Count, "0"))

        Dim count As Integer = dsPriviligesDef.ItemPriviliges.Select(String.Format("GroupID IN {0}", CollectGroupIDs_ForQuery(GroupIDs))).Count
        EmptyPriviliges &= String.Format("{0},{1}", Strings.StrDup(count, "1"), Strings.StrDup(count, "0"))

        Return EmptyPriviliges
    End Function
    Public Sub GeneratePriviligesCollection(GroupVisibleValues As String, GroupEnableValues As String, ItemVisibleValues As String, ItemEnableValues As String)
        Dim index As Integer
        Dim GroupIDs(dsPriviligesDef.GroupPriviliges.Rows.Count - 1) As Integer
        Dim GroupID As String = String.Empty

        If GroupVisibleValues IsNot Nothing Then
            index = -1
            Dim VisVals As Boolean() = ParseBooleanValues(GroupVisibleValues)
            Dim VisVal As Boolean
            For Each def As DataRow In dsPriviligesDef.GroupPriviliges.Select(String.Format("ApplicationCode = {0}", CInt(_ApplicationCode)))
                index += 1
                If index <= UBound(VisVals) Then
                    VisVal = VisVals(index)
                Else
                    VisVal = False
                End If
                _groupVisiblePriviliges.Add(def("GroupName"), VisVal)
                GroupIDs(index) = CInt(def("GroupID"))
            Next
        End If
        If GroupEnableValues IsNot Nothing Then
            index = -1
            Dim EnVals As Boolean() = ParseBooleanValues(GroupEnableValues)
            Dim EnVal As Boolean
            For Each def As DataRow In dsPriviligesDef.GroupPriviliges.Select(String.Format("ApplicationCode = {0}", CInt(_ApplicationCode)))
                index += 1
                If index <= UBound(EnVals) Then
                    EnVal = EnVals(index)
                Else
                    EnVal = False
                End If
                _groupEnabledPriviliges.Add(def("GroupName"), EnVal)
            Next
        End If
        GroupID = CollectGroupIDs_ForQuery(GroupIDs)


        If ItemVisibleValues IsNot Nothing Then
            index = -1
            Dim VisVals As Integer() = ParseIntegerValues(ItemVisibleValues)
            Dim visVal As Integer
            For Each def As DataRow In dsPriviligesDef.ItemPriviliges.Select(String.Format("GroupID IN {0}", GroupID))
                index += 1
                If index <= UBound(VisVals) Then
                    visVal = VisVals(index)
                Else
                    visVal = DevExpress.XtraBars.BarItemVisibility.Never
                End If
                _itemVisiblePriviliges.Add(def("ItemName"), visVal)
            Next
        End If
        If ItemEnableValues IsNot Nothing Then
            index = -1
            Dim EnVals As Boolean() = ParseBooleanValues(ItemEnableValues)
            Dim EnVal As Boolean
            For Each def As DataRow In dsPriviligesDef.ItemPriviliges.Select(String.Format("GroupID IN {0}", GroupID))
                index += 1
                If index <= UBound(EnVals) Then
                    EnVal = EnVals(index)
                Else
                    EnVal = False
                End If
                _itemEnabledPriviliges.Add(def("ItemName"), EnVal)
            Next
        End If
    End Sub
    Private Function CollectGroupIDs_ForQuery(ByVal GroupIDs As Integer()) As String
        Dim GroupID As String = String.Empty

        For Each itm As Integer In GroupIDs
            GroupID &= String.Format("{0},", itm)
        Next

        Return String.Format("({0})", Strings.Left(GroupID, GroupID.Length - 1))
    End Function

End Class
