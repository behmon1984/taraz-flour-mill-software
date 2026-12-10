Imports XMLDBManager
Public Class Identity
    Implements System.Security.Principal.IIdentity
    Implements IDisposable

    Private Errors As ErrRef
    Private adpt_Auth As dsAuthenticationTableAdapters.MembersTableAdapter
    Private dt_Auth As dsAuthentication.MembersDataTable
    Private adpt_Priv As dsAuthenticationTableAdapters.PriviligesTableAdapter
    Private dt_Priv As dsAuthentication.PriviligesDataTable
    Private _ApplicationCode As Integer = -1

#Region " Properties "
    Private _UserName As String = String.Empty
    Private _IsAuthenticated As Boolean = False
    Private _userPriviliges As String = "0,0,1,0"
    Public ReadOnly Property AuthenticationType() As String Implements System.Security.Principal.IIdentity.AuthenticationType
        Get
            Return "SqlDatabase"
        End Get
    End Property

    Public ReadOnly Property IsAuthenticated() As Boolean Implements System.Security.Principal.IIdentity.IsAuthenticated
        Get
            Return _IsAuthenticated
        End Get
    End Property

    Public ReadOnly Property Name() As String Implements System.Security.Principal.IIdentity.Name
        Get
            Return _UserName
        End Get
    End Property

    Public ReadOnly Property Priviliges() As String
        Get
            Return _userPriviliges
        End Get
    End Property
#End Region

#Region " DeConstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        If adpt_Auth IsNot Nothing Then
            adpt_Auth.Dispose()
            adpt_Auth = Nothing
        End If
        If dt_Auth IsNot Nothing Then
            dt_Auth.Dispose()
            dt_Auth = Nothing
        End If
    End Sub
#End Region
#Region " Constructor "
    Public Sub New(ConnectionString As String, AppliccationCode As Integer)
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        adpt_Auth = New dsAuthenticationTableAdapters.MembersTableAdapter
        dt_Auth = New dsAuthentication.MembersDataTable

        adpt_Priv = New dsAuthenticationTableAdapters.PriviligesTableAdapter
        dt_Priv = New dsAuthentication.PriviligesDataTable

        Errors = New ErrRef("Authentication", "IdentityErrors")
        _ApplicationCode = AppliccationCode
    End Sub
#End Region

#Region " Fill "
    Private Sub FillLogin(UserName As String)
        Try
            dt_Auth = adpt_Auth.GetLoginData(UserName, _ApplicationCode)
        Catch ex As Exception
            Throw New DataException("")
        End Try
    End Sub
    Private Sub FillPriviliges(UserName As String)
        Try
            dt_Priv = adpt_Priv.GetPriviliges(_ApplicationCode, UserName)
        Catch ex As Exception
            Throw New DataException("")
        End Try
    End Sub
#End Region

#Region " Validate Username/Password "
    Public Function GetPriviliges(UserName As String) As String
        If String.IsNullOrEmpty(UserName) Then
            Throw New ArgumentNullException("", Errors.GetError(1010))
        End If
        FillLogin(UserName)
        If dt_Auth.Rows.Count = 0 Then
            Throw New KeyNotFoundException(Errors.GetError(1011))
        End If
        FillPriviliges(UserName)
        If dt_Priv.Rows.Count > 0 Then
            _userPriviliges = dt_Priv(0)("Priviliges")
        End If

        Return _userPriviliges
    End Function
    Public Function Validate(ByVal UserName As String, Password As String, Optional PasswordLevel As Byte = 0) As Boolean
        If String.IsNullOrEmpty(UserName) Then
            Throw New ArgumentNullException("", Errors.GetError(1010))
        End If
        If String.IsNullOrEmpty(Password) Then
            Throw New ArgumentNullException("", Errors.GetError(1020))
        End If

        ' The name is not case sensitive, but the password is.
        FillLogin(UserName)
        If dt_Auth.Rows.Count = 0 Then
            Throw New KeyNotFoundException(Errors.GetError(1030))
        End If

        _IsAuthenticated = IsValidNameAndPassword(UserName, Password, PasswordLevel)

        If Not _IsAuthenticated Then
            Throw New KeyNotFoundException(Errors.GetError(1032))
        End If

        _UserName = UserName

        Return _IsAuthenticated
    End Function
    Private Function IsValidNameAndPassword(ByVal UserName As String, ByVal Password As String, PasswordLevel As Byte) As Boolean
        Dim storedHashedPW As String() = dt_Auth(0)("Password").ToString.Split(",")
        If PasswordLevel > UBound(storedHashedPW) Then
            Throw New IndexOutOfRangeException(String.Format(Errors.GetError(1021), PasswordLevel))
        End If

        Dim hashedPw As String = CreatePassword(UserName, Password)

        ' Compare the hashed password with the stored password.
        Return storedHashedPW(PasswordLevel) = hashedPw
    End Function
#End Region

#Region " Register New User / Change Password "
    Public Sub RegisterUser(ByVal UserName As String, ByVal Password As String, ByVal PasswordLevel As Byte)
        Dim StoredPassword As String = String.Empty

        FillLogin(UserName)
        If dt_Auth.Rows.Count > 0 Then
            Dim storedHashedPW As String() = dt_Auth(0)("Password").ToString.Split(",")
            If PasswordLevel <= UBound(storedHashedPW) Then
                Throw New Exception(String.Format(Errors.GetError(1031), PasswordLevel))
            End If

            For Each pw As String In storedHashedPW
                StoredPassword &= pw & ","
            Next

            Try
                adpt_Auth.ChangePassword(String.Format("{0}{1}", StoredPassword, CreatePassword(UserName, Password)), UserName)
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        Else
            Try
                adpt_Auth.Insert(UserName, String.Format("{0}{1}", StoredPassword, CreatePassword(UserName, Password)))

                Dim privManager As New PriviligesManager(_ApplicationCode, DBName)
                adpt_Priv.Insert(_ApplicationCode, privManager.GenerateEmptyPriviliges(), UserName)
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        End If
    End Sub
#End Region

#Region " Change Password "
    Public Sub ChangePassword(ByVal UserName As String, ByVal OldPassword As String, ByVal NewPassword As String, ByVal PasswordLevel As Byte)
        Validate(UserName, OldPassword, PasswordLevel)

        ChangePasswords(UserName, NewPassword, PasswordLevel)
    End Sub
    Public Sub ChangePassword(ByVal UserName As String, ByVal NewPassword As String, ByVal PasswordLevel As Byte)
        ChangePasswords(UserName, NewPassword, PasswordLevel)
    End Sub
    Private Sub ChangePasswords(ByVal UserName As String, ByVal NewPassword As String, ByVal PasswordLevel As Byte)
        Try
            Dim StoredPassword As String = String.Empty
            Dim storedHashedPW As String() = {""}
            If dt_Auth.Rows.Count > 0 Then
                storedHashedPW = dt_Auth(0)("Password").ToString.Split(",")
            End If
            storedHashedPW(PasswordLevel) = CreatePassword(UserName, NewPassword)
            For Each pw As String In storedHashedPW
                StoredPassword &= pw & ","
            Next
            StoredPassword = Strings.Left(StoredPassword, StoredPassword.Length - 1)

            adpt_Auth.ChangePassword(StoredPassword, UserName)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
#End Region

#Region " Change Priviliges "
    Public Sub ChangePriviliges(ByVal UserName As String, ByVal Priviliges As String())
        FillLogin(UserName)
        If dt_Auth.Rows.Count = 0 Then
            Throw New KeyNotFoundException(Errors.GetError(1011))
        End If
        If Priviliges Is Nothing Then
            Throw New ArgumentNullException("", Errors.GetError(1040))
        End If
        Try
            Dim privilige As String = String.Empty
            For Each priv As String In Priviliges
                privilige &= priv & ","
            Next
            privilige = Strings.Left(privilige, privilige.Length - 1)
            If adpt_Priv.CheckExist(_ApplicationCode, UserName) > 0 Then
                adpt_Priv.UpdatePriviliges(privilige, _ApplicationCode, UserName)
            Else
                adpt_Priv.Insert(_ApplicationCode, privilige, UserName)
            End If
        Catch ex As Exception
            Throw New KeyNotFoundException(Errors.GetError(1012))
        End Try
    End Sub
#End Region

#Region " Delete User "
    Public Sub DeleteUser(UserName As String)
        Try
            adpt_Auth.DeleteMember(UserName)
        Catch ex As Exception
            Throw New Exception
        End Try
    End Sub
#End Region

#Region " Create Hashed Password "
    Private Function CreatePassword(ByVal UserName As String, ByVal Password As String) As String
        'Create the salted hash.
        Dim rawSalted As String = GetSalt(UserName, Password)
        Dim saltedPwBytes() As Byte = System.Text.Encoding.Unicode.GetBytes(rawSalted)
        Dim sha1 As New System.Security.Cryptography.SHA1CryptoServiceProvider
        Dim hashedPwBytes() As Byte = sha1.ComputeHash(saltedPwBytes)

        Return Convert.ToBase64String(hashedPwBytes)
    End Function
    Private Function GetSalt(ByVal UserName As String, ByVal Password As String) As String
        ' Code that gets the user's salt goes here.
        ' This example uses a hard-coded salt.
        ' In general, the salt should be stored 
        ' outside of the application.
        Dim salt As String = String.Format("SAMAx{0}{1}{2}pCounter.", UserName.Length, Mid(UserName, 1), Asc(Mid(UserName, 1)))

        Return Mid(salt, 1, 8) & Password & Mid(salt, 8)
    End Function
#End Region

End Class
