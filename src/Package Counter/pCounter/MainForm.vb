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
        If _IsLogout Then
            Return
        End If

        Try
            End
        Catch ex As Exception
        Finally
            End
        End Try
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
                DBOp = New DBOperations(CompanyName, ApplicationName.pCounter.ToString())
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
                .ShowButton(RibbonControl)
                .ConnectionString = My.Settings.samaxschConn
            End With
        Next
    End Sub
#End Region

#Region " Change Background "
    'Private Sub ChangeBackground()
    '    Dim img As Image '= Image.FromFile(ButtonEdit1.EditValue)
    '    Effets.Blur.BitmapFilter.GaussianBlur(img, 4)
    '    Me.BackgroundImage = img
    '    Me.BackgroundImageLayout = ImageLayout.Stretch
    'End Sub
#End Region

#Region " Schematic "
    
#End Region

#Region " Database "
    Private Sub btnSyncToDB_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSyncToDB.ItemClick
        Dim frmSyncToDB As New gForms.frmSyncToDatabase(My.Settings.samaxschConn, ApplicationName.pCounter) With {.MdiParent = Me}
        frmSyncToDB.Show()
    End Sub
#End Region

#Region " Enter Parameters "
    Private Sub btnSaleReceipts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSaleReceipts.ItemClick
        With frmSaleReceipts
            .MdiParent = Me
            .Show()
        End With
    End Sub

    Private Sub btnShiftSetting_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnShiftSetting.ItemClick
        With frmShiftSetting
            .MdiParent = Me
            .Show()
        End With
    End Sub
    Private Sub btnLostBags_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnLostBags.ItemClick
        With frmLostBags
            .MdiParent = Me
            .Show()
        End With
    End Sub

#End Region

#Region " Definistions "
    Private Sub btnProducts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnProducts.ItemClick
        Dim frmProducts As New frmProducts(My.Settings.samaxschConn, True, False) With {.MdiParent = Me}
        frmProducts.Show()
    End Sub
    Private Sub btnSilos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSilos.ItemClick
        Dim frmSilos As New frmSilos(My.Settings.samaxschConn, True, False) With {.MdiParent = Me}
        frmSilos.Show()
    End Sub
#End Region

#Region " Reports "
    Private Sub btnRptProducts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRptProducts.ItemClick
        With frmRptProducts
            .MdiParent = Me
            .Show()
        End With
    End Sub

    Private Sub btnRptStock_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRptStock.ItemClick
        With frmRptStock
            .MdiParent = Me
            .Show()
        End With
    End Sub

    Private Sub btnRptShifts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRptShifts.ItemClick
        With frmRptShifts
            .MdiParent = Me
            .Show()
        End With
    End Sub
#End Region
#Region " Charts "
    Private Sub btnChartProducts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnChartProducts.ItemClick
        With frmChartProducts
            .MdiParent = Me
            .Show()
        End With
    End Sub

    Private Sub btnChartStock_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnChartStock.ItemClick
        With frmChartStock
            .MdiParent = Me
            .Show()
        End With
    End Sub

    Private Sub btnChartShifts_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnChartShifts.ItemClick
        With frmChartShifts
            .MdiParent = Me
            .Show()
        End With
    End Sub
#End Region


    Private Sub btnChangePassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnChangePassword.ItemClick
        Dim frmChangePassword As New frmChangePassword(My.Settings.samaxschConn, ApplicationName.pCounter) With {.UserName = lblCurrentUser.Caption}
        frmChangePassword.ShowDialog()
    End Sub

    Private Sub btnLogout_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnLogout.ItemClick
        _IsLogout = True

        frmLogin.Show()
        Hide()
    End Sub

#Region " Database Operations "
    Private Sub btnBackup_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnBackup.ItemClick
        DBOp = New DBOperations(CompanyName, ApplicationName.pCounter.ToString())
        Try
            DBOp.BackupDialog()
            MessageBox.Show("فایل پشتیبان ایجاد شد")
        Catch ex As Exception
            ex.ShowExceptionMessage("خطا در ایجاد فایل پشتیبان:")
        End Try
    End Sub

    Private Sub btnRestore_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRestore.ItemClick
        DBOp = New DBOperations(CompanyName, ApplicationName.pCounter.ToString())
        DBOp.RestoreDialog()
    End Sub
#End Region

#Region " User Manager "
    Private Sub btnUserManager_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnUserManager.ItemClick
        Dim frmUserManager As New frmUserManager(My.Settings.samaxschConn, ApplicationName.pCounter) With {.MdiParent = Me}
        frmUserManager.Show()
    End Sub

    Private Sub btnPriviligesManager_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnPriviligesManager.ItemClick
        Dim frmPriviligesManager As New frmPriviligesManager(ApplicationName.pCounter, My.Settings.samaxschConn, DBName) With {.MdiParent = Me}
        frmPriviligesManager.Show()
    End Sub
#End Region


End Class