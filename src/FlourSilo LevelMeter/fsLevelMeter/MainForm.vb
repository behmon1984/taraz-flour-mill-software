Imports Authentication
Imports System.Reflection

Public Class MainForm

    Private DBOp As DBOperations
    Private _IsLogout As Boolean = False
    Private _PluginManager As PlugInManager

#Region " Properties "
    Public WriteOnly Property UserName As String
        Set(value As String)
            lblCurrentUser.Caption = value
        End Set
    End Property
#End Region

#Region " Comm "
    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        End
    End Sub
    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If _IsLogout Then
            Return
        End If

        Dim msg As String() = {"آیا مایل به خروج از نرم افزار هستید؟", "جهت تهیه نسخه پشتیبان و خروج از نرم افزار دکمه Yes را بفشارید.", "جهت خروج از نرم افزار بدون تهیه نسخه پشتیبان دکمه No را بفشارید."}
        Select Case msg.Show3BQuestionBox("", MessageBoxDefaultButton.Button1)
            Case Windows.Forms.DialogResult.Cancel
                e.Cancel = True
                Return
            Case Windows.Forms.DialogResult.Yes
                ' Create Backup
                DBOp = New DBOperations(CompanyName, ApplicationName.FlourSiloLM.ToString)
                DBOp.Backup()
        End Select
    End Sub
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        _PluginManager = New PlugInManager() With {.PlugInFolder = IO.Path.Combine(Application.StartupPath, "AddOns")}
        _PluginManager.LoadPlugIns()

        For Each plugin In _PluginManager.PlugIns
            With plugin.PlugInProxy
                If Not .Name = Application.ProductName Then
                    Continue For
                End If
                .ParentForm = Me
                .ConnectionString = My.Settings.ConnStr
                .ShowButton(RibbonControl)
            End With
        Next
    End Sub
#End Region

#Region " Schematic "

#End Region

#Region " Database "
    Private Sub btnSyncToDB_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSyncToDB.ItemClick
        Dim frmSyncToDB As New gForms.frmSyncToDatabase(My.Settings.ConnStr, ApplicationName.FlourSiloLM) With {.MdiParent = Me}
        frmSyncToDB.Show()
    End Sub
#End Region

#Region " Definistions "
    Private Sub btnSilos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSilos.ItemClick
        Dim frmSilos As New frmSilos(My.Settings.ConnStr, True, True) With {.MdiParent = Me}
        frmSilos.Show()
    End Sub
    Private Sub btnSilosType_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSilosType.ItemClick
        Dim frmsilotype As New frmSilosType(My.Settings.ConnStr) With {.MdiParent = Me}
        frmsilotype.Show()
    End Sub
    Private Sub btnProducts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnProducts.ItemClick
        Dim frmProducts As New frmProducts(My.Settings.ConnStr, True, True) With {.MdiParent = Me}
        frmProducts.Show()
    End Sub
#End Region

#Region " Reports "

#End Region
#Region " Charts "

#End Region


    Private Sub btnChangePassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnChangePassword.ItemClick
        Dim frmChangePassword As New frmChangePassword(My.Settings.ConnStr, ApplicationName.FlourSiloLM) With {.UserName = lblCurrentUser.Caption}
        frmChangePassword.ShowDialog()
    End Sub

    Private Sub btnLogout_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnLogout.ItemClick
        _IsLogout = True

        frmLogin.Show()
        Close()
    End Sub

#Region " Database Operations "
    Private Sub btnBackup_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnBackup.ItemClick
        DBOp = New DBOperations(CompanyName, ApplicationName.FlourSiloLM.ToString)
        DBOp.BackupDialog()
    End Sub

    Private Sub btnRestore_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRestore.ItemClick
        DBOp = New DBOperations(CompanyName, ApplicationName.FlourSiloLM.ToString)
        DBOp.RestoreDialog()
    End Sub
#End Region

#Region " User Manager "
    Private Sub btnUserManager_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnUserManager.ItemClick
        Dim frmUserManager As New frmUserManager(My.Settings.ConnStr, ApplicationName.FlourSiloLM) With {.MdiParent = Me}
        frmUserManager.Show()
    End Sub

    Private Sub btnPriviligesManager_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnPriviligesManager.ItemClick
        Dim frmPriviligesManager As New frmPriviligesManager(ApplicationName.FlourSiloLM, My.Settings.ConnStr, DBName) With {.MdiParent = Me}
        frmPriviligesManager.Show()
    End Sub
#End Region

End Class