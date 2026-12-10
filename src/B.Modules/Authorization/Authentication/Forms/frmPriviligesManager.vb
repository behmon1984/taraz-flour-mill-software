Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars
Imports XMLDBManager
Public Class frmPriviligesManager
    Private priv As PriviligesManager
    Private auth As Identity
    Private priviliges As String()
    Private Errors As ErrRef

#Region " Constructor "
    Private _ApplicationCode As Integer
    Private _ConnectionString As String = String.Empty
    Public Sub New(ApplicationCode As Integer, ConnectionString As String, RoleDefinistionDB As String)
        InitializeComponent()

        _ApplicationCode = ApplicationCode
        _ConnectionString = ConnectionString
        DBName = RoleDefinistionDB
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        Errors = New ErrRef("Authentication", "PriviligesManagerErrors")
    End Sub
#End Region

#Region " Comm "
    Private Sub frmPriviligesManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        priv = New PriviligesManager(_ApplicationCode, DBName)

        Me.MembersTableAdapter.FillMembersByApplication(Me.DsAuthentication.Members, _ApplicationCode)
    End Sub
#End Region

#Region " Select UserName "
    Private Sub cmbPriviligesUserNames_EditValueChanged(sender As Object, e As EventArgs) Handles cmbPriviligesUserNames.EditValueChanged
        If cmbPriviligesUserNames.EditValue Is Nothing Then
            RemovePriviligesControls(ClearMode.ClearPartialy)
            Return
        End If

        auth = New Identity(_ConnectionString, _ApplicationCode)
        priviliges = auth.GetPriviliges(cmbPriviligesUserNames.EditValue).Split(",")
        If String.IsNullOrEmpty(priviliges(0)) Then
            ReDim priviliges(4)
            priviliges = {"0", "0", "1", "0"}
        End If
        priv = New PriviligesManager(_ApplicationCode, DBName)
        priv.GeneratePriviligesCollection(priviliges(0), priviliges(1), priviliges(2), priviliges(3))

        CreatePriviligesControls()
    End Sub
#End Region

#Region " Fill Priviliges Controls "
    Private Sub RemovePriviligesControls(Clear As ClearMode)
        For i As Integer = 0 To XtraScrollableControl1.Controls.Count - 1
            XtraScrollableControl1.Controls.RemoveAt(0)
        Next

        btnUpdatePriviliges.Enabled = Clear = ClearMode.ClearAll
        lbtnSelectAll.Enabled = btnUpdatePriviliges.Enabled
        lbtnDeselectAll.Enabled = btnUpdatePriviliges.Enabled
    End Sub
    Private Sub CreatePriviligesControls()
        Dim chkCount As Integer = -1
        Dim LastGroupboxHeight As Integer = 0
        Dim CheckEditName As String = String.Empty

        RemovePriviligesControls(ClearMode.ClearAll)

        Dim grp As GroupBox
        Dim chk As CheckEdit
        For Each GroupRow As DataRow In priv.GetPriviligesGroups
            chkCount = -1
            grp = New GroupBox With {.Location = New Point(6, LastGroupboxHeight), .Text = GroupRow("GroupTitle"), .Name = GroupRow("GroupName")}

            chkCount += 1
            chk = New CheckEdit
            With chk
                .Name = String.Format("chkGroupVisible{0}", GroupRow("GroupID"))
                .Location = New Point(170, 19)
                .Size = New Size(152, 19)
                .Text = "مخفی کردن گروه دسترسی"
                .ToolTip = .Text
                .Checked = priv.GroupVisiblePriviliges(grp.Name)
            End With
            grp.Controls.Add(chk)
            chk = New CheckEdit
            With chk
                .Name = String.Format("chkGroupEnable{0}", GroupRow("GroupID"))
                .Location = New Point(6, 19)
                .Size = New Size(152, 19)
                .Text = "فعال کردن گروه دسترسی"
                .ToolTip = .Text
                .Checked = priv.GroupEnabledPriviliges(grp.Name)
            End With
            grp.Controls.Add(chk)

            Dim rows As DataRow() = priv.GetPriviligesItems(CInt(GroupRow("GroupID")))
            For Each ItemRow As DataRow In rows
                chk = New CheckEdit
                With chk
                    CheckEditName = ItemRow("ItemName")
                    .Name = String.Format("chkVis{0}", CheckEditName)
                    .Location = New Point(170, 53 + chkCount * 22)
                    .Size = New Size(152, 19)
                    .Text = ItemRow("ItemTitle")
                    .ToolTip = .Text
                    .Checked = IIf(priv.ItemVisiblePriviliges(CheckEditName) = BarItemVisibility.Always, True, False)
                End With
                grp.Controls.Add(chk)
                chk = New CheckEdit
                With chk
                    CheckEditName = ItemRow("ItemName")
                    .Name = String.Format("chkEn{0}", CheckEditName)
                    .Location = New Point(6, 53 + chkCount * 22)
                    .Size = New Size(152, 19)
                    .Text = ItemRow("ItemTitle")
                    .ToolTip = .Text
                    .Checked = priv.ItemEnabledPriviliges(CheckEditName)
                End With
                grp.Controls.Add(chk)
                chkCount += 1
            Next

            LastGroupboxHeight = chkCount * 22 + 59
            grp.Size = New Size(328, LastGroupboxHeight)
            XtraScrollableControl1.Controls.Add(grp)

            LastGroupboxHeight += 6 + grp.Location.Y
        Next
    End Sub
#End Region

#Region " Update Priviliges "
    Private Sub btnUpdatePriviliges_Click(sender As Object, e As EventArgs) Handles btnUpdatePriviliges.Click
        Dim Priviliges(3) As String

        For Each grp As Control In XtraScrollableControl1.Controls
            For Each chk As CheckEdit In grp.Controls
                With chk
                    Select Case True
                        Case .Name.StartsWith("chkGroupVisible")
                            Priviliges(0) &= Convert.ToInt32(.Checked)
                        Case .Name.StartsWith("chkGroupEnable")
                            Priviliges(1) &= Convert.ToInt32(.Checked)
                        Case .Name.StartsWith("chkVis")
                            Priviliges(2) &= IIf(.Checked, BarItemVisibility.Always, BarItemVisibility.Never)
                        Case .Name.StartsWith("chkEn")
                            Priviliges(3) &= Convert.ToInt32(.Checked)
                    End Select
                End With
            Next
        Next

        Try
            auth.ChangePriviliges(cmbPriviligesUserNames.EditValue, Priviliges)
            cmbPriviligesUserNames.EditValue = Nothing
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(1210))
        End Try
    End Sub
#End Region

#Region " Select/Deselect All "
    Private Sub lbtnSelectAll_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbtnSelectAll.LinkClicked
        For Each grp As Control In XtraScrollableControl1.Controls
            For Each chk As CheckEdit In grp.Controls
                chk.Checked = True
            Next
        Next
    End Sub

    Private Sub lbtnDeselectAll_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbtnDeselectAll.LinkClicked
        For Each grp As Control In XtraScrollableControl1.Controls
            For Each chk As CheckEdit In grp.Controls
                chk.Checked = False
            Next
        Next
    End Sub
#End Region

End Class