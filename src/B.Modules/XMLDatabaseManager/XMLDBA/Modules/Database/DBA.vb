Imports System.IO
Imports System.ComponentModel
Public Class DBA

#Region " Database "
    <System.Obsolete("Use LoadDB instead.")> _
    <EditorBrowsable(EditorBrowsableState.Never)> _
    Public Shared Function LoadPriviligesDefinitions(ByVal DatabasePath As String, ByRef ds As DataSet) As Boolean
        Return LoadDB(DatabasePath, ds)
    End Function
    Public Shared Function LoadDB(DatabasePath As String, ByRef ds As DataSet) As Boolean
        Dim result As Boolean = True
        Dim fsReadXml As FileStream

        Try
            fsReadXml = New FileStream(DatabasePath, FileMode.Open)
            ds.Clear()
            ds.ReadXml(fsReadXml)
        Catch ex As DirectoryNotFoundException
            result = False
        Catch ex As FileNotFoundException
            result = False
        Catch ex As IOException
            result = False
        Catch ex As Exception
            result = False
        Finally
            Try
                If fsReadXml IsNot Nothing Then
                    fsReadXml.Close()
                End If
            Catch ex As Exception
                Throw New FileLoadException
            End Try
        End Try

        Return result
    End Function
    Public Shared Sub WriteDB(DatabasePath As String, ByRef ds As DataSet)
        Dim stream As New FileStream(DatabasePath, FileMode.Create)
        Try
            ds.WriteXml(stream)
        Catch ex As Exception
            Throw New FieldAccessException
        Finally
            stream.Close()
        End Try
    End Sub
#End Region

#Region " Parser "
    Public Shared Function ParseBooleanValues(Values As String) As Boolean()
        Dim splited As Char() = Values.ToArray
        Dim result(UBound(splited)) As Boolean
        For i As Integer = 0 To UBound(splited)
            result(i) = CBool(Val(splited(i)))
        Next
        Return result
    End Function
    Public Shared Function ParseIntegerValues(Values As String) As Integer()
        Dim splited As Char() = Values.ToArray
        Dim result(UBound(splited)) As Integer
        For i As Integer = 0 To UBound(splited)
            result(i) = CInt(Val(splited(i)))
        Next
        Return result
    End Function
#End Region

End Class
