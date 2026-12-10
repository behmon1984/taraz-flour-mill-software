Imports Authentication

Public Class frmLogin

#Region " Comm "
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub
#End Region

#Region " Login "
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim auth As New Identity(My.Settings.samaxschConn, ApplicationName.pCounter)
            If auth.Validate(txtUserName.EditValue, txtPassword.EditValue, 0) Then
                With New clsMainFormOverride
                    .UserName = txtUserName.EditValue

                    Dim priviliges As String() = auth.GetPriviliges(txtUserName.EditValue).Split(",")
                    .GroupVisiblePriviliges = priviliges(0)
                    .GroupEnabledPriviliges = priviliges(1)
                    .ItemVisiblePriviliges = priviliges(2)
                    .ItemEnabledPriviliges = priviliges(3)

                    .Show()
                End With
                Close()
            End If
        Catch ex As Exception
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

    
End Class
