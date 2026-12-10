Public Interface IMainForm
    WriteOnly Property GroupVisiblePriviliges As String

    WriteOnly Property GroupEnabledPriviliges As String

    WriteOnly Property ItemVisiblePriviliges As String

    WriteOnly Property ItemEnabledPriviliges As String

    Sub OnLoad(e As EventArgs)
    Sub DisableRibbon()
    Sub ManageRoles()

End Interface
