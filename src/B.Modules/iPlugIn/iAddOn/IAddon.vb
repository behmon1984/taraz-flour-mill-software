Imports DevExpress.XtraBars
Public Interface IAddon
    Inherits IPlugIn

    ReadOnly Property GroupNamespace As String
    WriteOnly Property ParentForm As Ribbon.RibbonForm
    WriteOnly Property ConnectionString As String
    Sub ShowButton(ByRef Ribbon As Ribbon.RibbonControl)
    Sub ShowForm(sender As Object, e As ItemClickEventArgs)

End Interface
