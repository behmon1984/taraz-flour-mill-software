Public Class ErrRef
    Implements IDisposable

    Private dsERef As New dsERef
    Private dba As DBA
    Private _Group As String = String.Empty
    Private _Subtitle As String = String.Empty

#Region " Properties "
    Private _Error As Dictionary(Of String, String)
    Public ReadOnly Property GetError As Dictionary(Of String, String)
        Get
            Return _Error
        End Get
    End Property
#End Region

#Region " DeConstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        If dsERef IsNot Nothing Then
            dsERef.Dispose()
            dsERef = Nothing
        End If
    End Sub
#End Region
#Region " Constructor "
    Public Sub New(Group As String, Subtitle As String)
        _Error = New Dictionary(Of String, String)

        dba = New DBA
        If Not dba.LoadDB("ERef.xml", dsERef) Then
            Throw New DllNotFoundException("پایگاه اطلاعات تنظیمات PLC یافت نشد.")
        End If

        _Group = Group
        _Subtitle = Subtitle

        GenerateSettingsCollection()
    End Sub
#End Region

    Public Sub GenerateSettingsCollection()
        For Each sets As DataRow In dsERef.Errors
            If Not sets("errGroup") = _Group Then
                Continue For
            End If
            If Not sets("Subtitle") = _Subtitle Then
                Continue For
            End If

            _Error.Add(sets("Code"), String.Format("کد خطا: {0}{1}{2}", sets("Code"), vbNewLine, sets("Description")))
        Next
    End Sub



End Class
