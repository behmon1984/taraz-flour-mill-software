Public Class frmChangePassword

#Region " Constructor "
    Private _ConnectionString As String = String.Empty
    Private _ApplicationCode As Integer = -1
    Public Sub New(ConnectionString As String, AppliccationCode As Integer)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        _ApplicationCode = AppliccationCode
    End Sub
#End Region

#Region " Properties "
    Private _UserName As String = String.Empty
    Public WriteOnly Property UserName As String
        Set(value As String)
            _UserName = value
        End Set
    End Property
#End Region

#Region " Comm "
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub
#End Region

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Try
            Dim auth As New Identity(_ConnectionString, _ApplicationCode)
            auth.ChangePassword(_UserName, txtOldPassword.EditValue, txtNewPassword.EditValue, CByte(stxtPasswordLevel.Value))

            Close()
        Catch ex As Exception
            ex.ShowExceptionMessage("")
        End Try
    End Sub

End Class