Imports System.Net
Imports System.Net.NetworkInformation

Public Class Pinger
    Implements IDisposable

    Private URLtoPing As String = String.Empty
    Public Function PingServer() As Boolean
        Dim result As Boolean = False
        Dim ping As Ping = New Ping()
        Try
            Dim pingreply As PingReply = ping.Send(URLtoPing)
            result = pingreply.Status = IPStatus.Success
        Catch ex As Sockets.SocketException
        Catch ex As PingException
        End Try

        Return result
    End Function

#Region " Deconstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        GC.SuppressFinalize(Me)
    End Sub
#End Region
#Region " Constructor "
    Public Sub New(URL As String)
        URLtoPing = URL
    End Sub
#End Region

End Class
