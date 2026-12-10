Imports XMLDBManager
Public Class frmUserManager
    Private auth As Identity
    Private Errors As ErrRef

#Region " Constructor "
    Private _ConnectionString As String = String.Empty
    Private _ApplicationCode As Integer = -1
    Public Sub New(ConnectionString As String, AppliccationCode As Integer)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        _ApplicationCode = AppliccationCode

        Errors = New ErrRef("Authentication", "UserManagerErrors")
    End Sub
#End Region

#Region " Comm "
    Private Sub frmUserManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        auth = New Identity(_ConnectionString, _ApplicationCode)
        FillMembers()
    End Sub
    Private Sub FillMembers()
        Me.MembersTableAdapter.Fill(Me.DsAuthentication.Members)
    End Sub
#End Region

#Region " Register New User "
    Private Sub btnRegisterNewUser_Click(sender As Object, e As EventArgs) Handles btnRegisterNewUser.Click
        Try
            If Not CheckValidation_RegisterNewUser() Then
                Return
            End If
            auth.RegisterUser(txtNewUserName.EditValue, txtNewPassword.EditValue, 0)
            FillMembers()
            btnClearNewUser.PerformClick()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(1310))
        End Try
    End Sub
    Private Function CheckValidation_RegisterNewUser() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If txtNewUserName.EditValue.ToString.Length = 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(1311)
        End If
        If txtNewPassword.EditValue.ToString.Length = 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(1312)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnClearNewUser_Click(sender As Object, e As EventArgs) Handles btnClearNewUser.Click
        txtNewUserName.EditValue = String.Empty
        txtNewPassword.EditValue = String.Empty
        txtNewUserName.Focus()
    End Sub
#End Region

#Region " Change Password "
    Private Sub btnChangePassword_Click(sender As Object, e As EventArgs) Handles btnChangePassword.Click
        Try
            If Not CheckValidation_ChangePassword() Then
                Return
            End If
            auth.ChangePassword(cmbChangePasswordUsers.EditValue, txtPassword.EditValue, CByte(stxtPasswordLevel.Value))
            btnClearChangePassword.PerformClick()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(1320))
        End Try
    End Sub
    Private Function CheckValidation_ChangePassword() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If cmbChangePasswordUsers.EditValue.ToString.Length = 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(1321)
        End If
        If txtPassword.EditValue.ToString.Length = 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(1322)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnClearChangePassword_Click(sender As Object, e As EventArgs) Handles btnClearChangePassword.Click
        cmbChangePasswordUsers.EditValue = Nothing
        txtPassword.EditValue = String.Empty
        stxtPasswordLevel.Value = 0
        cmbChangePasswordUsers.Focus()
    End Sub
#End Region
#Region " Delete User "
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim msg As String() = {"آیا مایل به حذف کاربر انتخاب شده هستید؟"}

        If msg.Show2BQuestionBox() = Windows.Forms.DialogResult.Yes Then
            Try
                auth.DeleteUser(cmbChangePasswordUsers.EditValue)

                btnClearChangePassword.PerformClick()
            Catch ex As Exception
                ex.ShowExceptionMessage(Errors.GetError(1330))
            End Try
        End If
    End Sub
#End Region

End Class