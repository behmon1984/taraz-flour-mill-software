Imports Hik.Sps
Imports iAddOns
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon

<PlugIn("pCounter")>
Public Class AddPCounterSchematicButtons
    Inherits PlugIn(Of IApplication)
    Implements IAddon
    Implements IDisposable

    Private Page As RibbonPage
    Private PageGroup As RibbonPageGroup

#Region " Properties "
    Private _ParentForm As RibbonForm
    Private _ConnectionString As String = String.Empty
    Public ReadOnly Property GroupNamespace As String Implements IAddon.GroupNamespace
        Get
            Return "Schematic"
        End Get
    End Property
    Public WriteOnly Property ParentForm As RibbonForm Implements IAddon.ParentForm
        Set(value As RibbonForm)
            _ParentForm = value
        End Set
    End Property
    Public WriteOnly Property ConnectionString As String Implements IAddon.ConnectionString
        Set(value As String)
            _ConnectionString = value
        End Set
    End Property
#End Region

#Region " DeConstructor "
    Public Sub Dispose() Implements IDisposable.Dispose
        If _ParentForm IsNot Nothing Then
            _ParentForm.Dispose()
            _ParentForm = Nothing
        End If
    End Sub
#End Region

    Public Sub New()
        Page = New RibbonPage() With {.Name = "rpSchematic", .Text = "نمایش شماتیک"}
        PageGroup = New RibbonPageGroup() With {.Name = "pgSchematic", .Text = "شماتیک", .ShowCaptionButton = False, .AllowTextClipping = False}
    End Sub
    Public Sub ShowButton(ByRef Ribbon As RibbonControl) Implements IAddon.ShowButton
        If Ribbon.Pages.GetPageByName(Page.Name) Is Nothing Then
            Ribbon.Pages.Add(Page)
        End If
        If Ribbon.Pages(Page.Text).GetGroupByName(PageGroup.Name) Is Nothing Then
            Ribbon.Pages(Page.Text).Groups.Add(PageGroup)
        End If
        Ribbon.Pages(Page.Text).GetGroupByName(PageGroup.Name).ItemLinks.AddRange(CreateButtons)
    End Sub
    Private Function CreateButtons() As BarButtonItem()
        Dim result(2) As BarButtonItem
        result(0) = New BarButtonItem() With {.Caption = "نمایش آنلاین", .Id = 1, .LargeGlyph = My.Resources.Resources.OnlineMonitoring, .Name = "btnSchematic", .RibbonStyle = RibbonItemStyles.Large}
        AddHandler result(0).ItemClick, AddressOf ShowForm

        result(1) = New BarButtonItem() With {.Caption = "نمایش اطلاعات ذخیره شده", .Id = 2, .LargeGlyph = My.Resources.Resources.PLCBackup, .Name = "btnLoadPLCBackup", .RibbonStyle = RibbonItemStyles.Large}
        AddHandler result(1).ItemClick, AddressOf ShowForm

        result(2) = New BarButtonItem() With {.Caption = "تنظیمات PLC", .Id = 3, .LargeGlyph = My.Resources.Resources.Setting, .Name = "btnPLCAddressSettings", .RibbonStyle = RibbonItemStyles.Large}
        AddHandler result(2).ItemClick, AddressOf ShowForm

        Return result
    End Function

    Public Sub ShowForm(sender As Object, e As ItemClickEventArgs) Implements IAddon.ShowForm
        Dim frm As Form
        Select Case e.Item.Name
            Case "btnSchematic"
                frm = New frmSchematic(_ConnectionString)
            Case "btnLoadPLCBackup"
                frm = New frmLoadBackup(_ConnectionString)
            Case "btnPLCAddressSettings"
                frm = New frmPLCAddressSetting(_ConnectionString)
        End Select
        frm.MdiParent = _ParentForm
        frm.Show()
    End Sub

End Class
