Imports Hik.Sps
Imports iAddOns
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon

<PlugIn("pCounter")>
Public Class AddPCounterReportButtons
    Inherits PlugIn(Of IApplication)
    Implements IAddon
    Implements IDisposable

    Private Page As RibbonPage
    Private PageGroup As RibbonPageGroup
    Private _ConnStr As String = String.Empty

#Region " Properties "
    Private _ParentForm As RibbonForm
    Public ReadOnly Property GroupNamespace As String Implements IAddon.GroupNamespace
        Get
            Return "RptTables"
        End Get
    End Property
    Public WriteOnly Property ParentForm As RibbonForm Implements IAddon.ParentForm
        Set(value As RibbonForm)
            _ParentForm = value
        End Set
    End Property
    Public WriteOnly Property ConnectionString As String Implements IAddon.ConnectionString
        Set(value As String)
            _ConnStr = value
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
        Page = New RibbonPage() With {.Name = "rpReports", .Text = "گزارشات"}
        PageGroup = New RibbonPageGroup() With {.Name = "pgRptTables", .Text = "جداول اطلاعاتی", .ShowCaptionButton = False, .AllowTextClipping = False}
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
        Dim result(0) As BarButtonItem
        result(0) = New BarButtonItem() With {.Caption = "گزارش کارکرد روز", .Id = 1, .LargeGlyph = My.Resources.Resources.OnlineMonitoring, .Name = "btnRptToday", .RibbonStyle = RibbonItemStyles.Large}
        AddHandler result(0).ItemClick, AddressOf ShowForm

        Return result
    End Function

    Public Sub ShowForm(sender As Object, e As ItemClickEventArgs) Implements IAddon.ShowForm
        Dim frm As New rptToday(_ConnStr) With {.MdiParent = _ParentForm}
        frm.Show()
    End Sub

End Class
