Imports Authentication
Imports XMLDBManager
Public Class clsMainFormOverride
    Inherits MainForm
    Implements IMainForm

    Private PriviligesManager As PriviligesManager
    Private Errors As New ErrRef("FlourSiloLM", "MainFormOverrideErrors")

#Region " Properties "
    Private _ItemVisiblePriviliges, _ItemEnabledPriviliges As String
    Private _GroupVisiblePriviliges, _GroupEnabledPriviliges As String
    Public WriteOnly Property GroupVisiblePriviliges As String Implements IMainForm.GroupVisiblePriviliges
        Set(value As String)
            _GroupVisiblePriviliges = value
        End Set
    End Property
    Public WriteOnly Property GroupEnabledPriviliges As String Implements IMainForm.GroupEnabledPriviliges
        Set(value As String)
            _GroupEnabledPriviliges = value
        End Set
    End Property
    Public WriteOnly Property ItemVisiblePriviliges As String Implements IMainForm.ItemVisiblePriviliges
        Set(value As String)
            _ItemVisiblePriviliges = value
        End Set
    End Property
    Public WriteOnly Property ItemEnabledPriviliges As String Implements IMainForm.ItemEnabledPriviliges
        Set(value As String)
            _ItemEnabledPriviliges = value
        End Set
    End Property
#End Region

    Protected Overrides Sub OnLoad(e As EventArgs) Implements IMainForm.OnLoad
        MyBase.OnLoad(e)

        DisableRibbon()
        ManageRoles()
    End Sub
    Private Sub DisableRibbon() Implements IMainForm.DisableRibbon
        For Each ctrl As DevExpress.XtraBars.Ribbon.RibbonPage In RibbonControl.Pages
            For Each pg As DevExpress.XtraBars.Ribbon.RibbonPageGroup In ctrl.Groups
                pg.Visible = False
                pg.Enabled = False
            Next
        Next
        For Each ctrl As DevExpress.XtraBars.BarItem In RibbonControl.Items
            ' Tag of StatusBar controls is set to TRUE to exclude from Disable & Hide
            If ctrl.Tag Then
                Continue For
            End If
            ctrl.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            ctrl.Enabled = False
        Next
    End Sub

    Private Sub ManageRoles() Implements IMainForm.ManageRoles
        Dim key As String = String.Empty

        PriviligesManager = New PriviligesManager(ApplicationName.FlourSiloLM, DBName)
        Try
            PriviligesManager.GeneratePriviligesCollection(_GroupVisiblePriviliges, _GroupEnabledPriviliges, _ItemVisiblePriviliges, _ItemEnabledPriviliges)

            ' Ribbon PageGroup Visibility
            With PriviligesManager.GroupVisiblePriviliges
                If .Count > 0 Then
                    Try
                        For Each ctrl As DevExpress.XtraBars.Ribbon.RibbonPage In RibbonControl.Pages
                            For Each pg As DevExpress.XtraBars.Ribbon.RibbonPageGroup In ctrl.Groups
                                If String.IsNullOrEmpty(pg.Name) OrElse Not pg.Name.StartsWith("pg") OrElse pg.Tag Then
                                    Continue For
                                End If
                                key = pg.Name.Replace("pg", "")
                                If Not .ContainsKey(key) Then
                                    Continue For
                                End If
                                pg.Visible = .Item(key)
                            Next
                        Next
                    Catch ex As Exception
                        ex.ShowExceptionMessage(Errors.GetError(4010))
                    End Try
                End If
            End With
            ' Ribbon PageGroup Enabled
            With PriviligesManager.GroupEnabledPriviliges
                If .Count > 0 Then
                    Try
                        For Each ctrl As DevExpress.XtraBars.Ribbon.RibbonPage In RibbonControl.Pages
                            For Each pg As DevExpress.XtraBars.Ribbon.RibbonPageGroup In ctrl.Groups
                                If String.IsNullOrEmpty(pg.Name) OrElse Not pg.Name.StartsWith("pg") OrElse pg.Tag Then
                                    Continue For
                                End If
                                key = pg.Name.Replace("pg", "")
                                If Not .ContainsKey(key) Then
                                    Continue For
                                End If
                                pg.Enabled = .Item(key)
                            Next
                        Next
                    Catch ex As Exception
                        ex.ShowExceptionMessage(Errors.GetError(4010))
                    End Try
                End If
            End With
            ' Ribbon BarItem Visibility
            With PriviligesManager.ItemVisiblePriviliges
                If .Count > 0 Then
                    Try
                        For Each ctrl As DevExpress.XtraBars.BarItem In RibbonControl.Items
                            If String.IsNullOrEmpty(ctrl.Name) OrElse Not ctrl.Name.StartsWith("btn") OrElse ctrl.Tag Then
                                Continue For
                            End If
                            key = ctrl.Name.Replace("btn", "")
                            If Not .ContainsKey(key) Then
                                Continue For
                            End If
                            ctrl.Visibility = .Item(key)
                        Next
                    Catch ex As KeyNotFoundException
                        ex.ShowExceptionMessage(Errors.GetError(4010))
                    End Try
                End If
            End With
            ' Ribbon BarItem Enabled
            With PriviligesManager.ItemEnabledPriviliges
                If .Count > 0 Then
                    Try
                        For Each ctrl As DevExpress.XtraBars.BarItem In RibbonControl.Items
                            If String.IsNullOrEmpty(ctrl.Name) OrElse Not ctrl.Name.StartsWith("btn") OrElse ctrl.Tag Then
                                Continue For
                            End If
                            key = ctrl.Name.Replace("btn", "")
                            If Not .ContainsKey(key) Then
                                Continue For
                            End If
                            ctrl.Enabled = .Item(key)
                        Next
                    Catch ex As Exception
                        ex.ShowExceptionMessage(Errors.GetError(4010))
                    End Try
                End If
            End With
        Catch ex As DllNotFoundException
            ex.ShowExceptionMessage("")
            End
        End Try
    End Sub

End Class
