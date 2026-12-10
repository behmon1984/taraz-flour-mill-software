<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUserManager
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.stxtPasswordLevel = New DevExpress.XtraEditors.SpinEdit()
        Me.cmbChangePasswordUsers = New DevExpress.XtraEditors.LookUpEdit()
        Me.MembersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsAuthentication = New Authentication.dsAuthentication()
        Me.btnClearChangePassword = New DevExpress.XtraEditors.SimpleButton()
        Me.btnChangePassword = New DevExpress.XtraEditors.SimpleButton()
        Me.txtPassword = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnClearNewUser = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRegisterNewUser = New DevExpress.XtraEditors.SimpleButton()
        Me.txtNewPassword = New DevExpress.XtraEditors.TextEdit()
        Me.txtNewUserName = New DevExpress.XtraEditors.TextEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MembersTableAdapter = New Authentication.dsAuthenticationTableAdapters.MembersTableAdapter()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.stxtPasswordLevel.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbChangePasswordUsers.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MembersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsAuthentication, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassword.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.txtNewPassword.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNewUserName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(276, 357)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.stxtPasswordLevel)
        Me.GroupBox3.Controls.Add(Me.cmbChangePasswordUsers)
        Me.GroupBox3.Controls.Add(Me.btnClearChangePassword)
        Me.GroupBox3.Controls.Add(Me.btnChangePassword)
        Me.GroupBox3.Controls.Add(Me.txtPassword)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 182)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(263, 169)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "تغییر کلمه عبور"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(152, 94)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 22)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "مرتبه کلمه عبور :"
        '
        'stxtPasswordLevel
        '
        Me.stxtPasswordLevel.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.stxtPasswordLevel.Location = New System.Drawing.Point(11, 95)
        Me.stxtPasswordLevel.Name = "stxtPasswordLevel"
        Me.stxtPasswordLevel.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtPasswordLevel.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtPasswordLevel.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtPasswordLevel.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtPasswordLevel.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtPasswordLevel.Properties.IsFloatValue = False
        Me.stxtPasswordLevel.Properties.Mask.EditMask = "N00"
        Me.stxtPasswordLevel.Properties.MaxValue = New Decimal(New Integer() {9, 0, 0, 0})
        Me.stxtPasswordLevel.Size = New System.Drawing.Size(134, 20)
        Me.stxtPasswordLevel.TabIndex = 2
        '
        'cmbChangePasswordUsers
        '
        Me.cmbChangePasswordUsers.Location = New System.Drawing.Point(11, 35)
        Me.cmbChangePasswordUsers.Name = "cmbChangePasswordUsers"
        Me.cmbChangePasswordUsers.Properties.Appearance.Options.UseTextOptions = True
        Me.cmbChangePasswordUsers.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbChangePasswordUsers.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cmbChangePasswordUsers.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbChangePasswordUsers.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.cmbChangePasswordUsers.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbChangePasswordUsers.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbChangePasswordUsers.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("UserName", "نام کاربری", 167, DevExpress.Utils.FormatType.None, "", True, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.Ascending)})
        Me.cmbChangePasswordUsers.Properties.DataSource = Me.MembersBindingSource
        Me.cmbChangePasswordUsers.Properties.DisplayMember = "UserName"
        Me.cmbChangePasswordUsers.Properties.NullText = "[نام کاربر را انتخاب کنید]"
        Me.cmbChangePasswordUsers.Properties.PopupWidth = 167
        Me.cmbChangePasswordUsers.Properties.ValueMember = "UserName"
        Me.cmbChangePasswordUsers.Size = New System.Drawing.Size(167, 20)
        Me.cmbChangePasswordUsers.TabIndex = 0
        '
        'MembersBindingSource
        '
        Me.MembersBindingSource.DataMember = "Members"
        Me.MembersBindingSource.DataSource = Me.DsAuthentication
        '
        'DsAuthentication
        '
        Me.DsAuthentication.DataSetName = "dsAuthentication"
        Me.DsAuthentication.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'btnClearChangePassword
        '
        Me.btnClearChangePassword.Location = New System.Drawing.Point(17, 140)
        Me.btnClearChangePassword.Name = "btnClearChangePassword"
        Me.btnClearChangePassword.Size = New System.Drawing.Size(59, 23)
        Me.btnClearChangePassword.TabIndex = 5
        Me.btnClearChangePassword.Text = "پاک کن"
        '
        'btnChangePassword
        '
        Me.btnChangePassword.DialogResult = System.Windows.Forms.DialogResult.Retry
        Me.btnChangePassword.Location = New System.Drawing.Point(153, 140)
        Me.btnChangePassword.Name = "btnChangePassword"
        Me.btnChangePassword.Size = New System.Drawing.Size(93, 23)
        Me.btnChangePassword.TabIndex = 3
        Me.btnChangePassword.Text = "تغییر کلمه عبور"
        '
        'txtPassword
        '
        Me.txtPassword.EditValue = ""
        Me.txtPassword.Location = New System.Drawing.Point(11, 65)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Properties.Appearance.Options.UseTextOptions = True
        Me.txtPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtPassword.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtPassword.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtPassword.Properties.MaxLength = 20
        Me.txtPassword.Size = New System.Drawing.Size(167, 20)
        Me.txtPassword.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(184, 64)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 22)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "کلمه عبور :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(188, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 22)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "نام کاربر :"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnClearNewUser)
        Me.GroupBox2.Controls.Add(Me.btnRegisterNewUser)
        Me.GroupBox2.Controls.Add(Me.txtNewPassword)
        Me.GroupBox2.Controls.Add(Me.txtNewUserName)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 28)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(263, 140)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت کاربر جدید"
        '
        'btnClearNewUser
        '
        Me.btnClearNewUser.Location = New System.Drawing.Point(17, 103)
        Me.btnClearNewUser.Name = "btnClearNewUser"
        Me.btnClearNewUser.Size = New System.Drawing.Size(93, 23)
        Me.btnClearNewUser.TabIndex = 3
        Me.btnClearNewUser.Text = "پاک کن"
        '
        'btnRegisterNewUser
        '
        Me.btnRegisterNewUser.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnRegisterNewUser.Location = New System.Drawing.Point(153, 103)
        Me.btnRegisterNewUser.Name = "btnRegisterNewUser"
        Me.btnRegisterNewUser.Size = New System.Drawing.Size(93, 23)
        Me.btnRegisterNewUser.TabIndex = 2
        Me.btnRegisterNewUser.Text = "ثبت"
        '
        'txtNewPassword
        '
        Me.txtNewPassword.EditValue = ""
        Me.txtNewPassword.Location = New System.Drawing.Point(11, 63)
        Me.txtNewPassword.Name = "txtNewPassword"
        Me.txtNewPassword.Properties.Appearance.Options.UseTextOptions = True
        Me.txtNewPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtNewPassword.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtNewPassword.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtNewPassword.Properties.MaxLength = 20
        Me.txtNewPassword.Size = New System.Drawing.Size(167, 20)
        Me.txtNewPassword.TabIndex = 1
        '
        'txtNewUserName
        '
        Me.txtNewUserName.EditValue = ""
        Me.txtNewUserName.Location = New System.Drawing.Point(11, 35)
        Me.txtNewUserName.Name = "txtNewUserName"
        Me.txtNewUserName.Properties.Appearance.Options.UseTextOptions = True
        Me.txtNewUserName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtNewUserName.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtNewUserName.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtNewUserName.Properties.MaxLength = 30
        Me.txtNewUserName.Size = New System.Drawing.Size(167, 20)
        Me.txtNewUserName.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(184, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 22)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "کلمه عبور :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(188, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "نام کاربر :"
        '
        'MembersTableAdapter
        '
        Me.MembersTableAdapter.ClearBeforeFill = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(85, 140)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(59, 23)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "حذف"
        '
        'frmUserManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(295, 381)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUserManager"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "عملیات کاربران"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.stxtPasswordLevel.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbChangePasswordUsers.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MembersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsAuthentication, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassword.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.txtNewPassword.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNewUserName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtNewPassword As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtNewUserName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnClearNewUser As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRegisterNewUser As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DsAuthentication As Authentication.dsAuthentication
    Friend WithEvents MembersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MembersTableAdapter As Authentication.dsAuthenticationTableAdapters.MembersTableAdapter
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbChangePasswordUsers As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents btnClearChangePassword As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnChangePassword As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtPassword As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents stxtPasswordLevel As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
End Class
