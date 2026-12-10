<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPriviligesManager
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
        Me.btnUpdatePriviliges = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.lbtnSelectAll = New System.Windows.Forms.LinkLabel()
        Me.lbtnDeselectAll = New System.Windows.Forms.LinkLabel()
        Me.XtraScrollableControl1 = New DevExpress.XtraEditors.XtraScrollableControl()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbPriviligesUserNames = New DevExpress.XtraEditors.LookUpEdit()
        Me.MembersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsAuthentication = New Authentication.dsAuthentication()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.MembersTableAdapter = New Authentication.dsAuthenticationTableAdapters.MembersTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.cmbPriviligesUserNames.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MembersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsAuthentication, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.btnUpdatePriviliges)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(372, 524)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnUpdatePriviliges
        '
        Me.btnUpdatePriviliges.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnUpdatePriviliges.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnUpdatePriviliges.Enabled = False
        Me.btnUpdatePriviliges.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdatePriviliges.Location = New System.Drawing.Point(123, 470)
        Me.btnUpdatePriviliges.Name = "btnUpdatePriviliges"
        Me.btnUpdatePriviliges.Size = New System.Drawing.Size(127, 43)
        Me.btnUpdatePriviliges.TabIndex = 2
        Me.btnUpdatePriviliges.Text = "ثبت تغییرات"
        Me.btnUpdatePriviliges.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.Controls.Add(Me.lbtnSelectAll)
        Me.GroupBox4.Controls.Add(Me.lbtnDeselectAll)
        Me.GroupBox4.Controls.Add(Me.XtraScrollableControl1)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 99)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(361, 362)
        Me.GroupBox4.TabIndex = 1
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "سطوح دسترسی"
        '
        'lbtnSelectAll
        '
        Me.lbtnSelectAll.AutoSize = True
        Me.lbtnSelectAll.Enabled = False
        Me.lbtnSelectAll.Location = New System.Drawing.Point(58, -1)
        Me.lbtnSelectAll.Name = "lbtnSelectAll"
        Me.lbtnSelectAll.Size = New System.Drawing.Size(72, 22)
        Me.lbtnSelectAll.TabIndex = 0
        Me.lbtnSelectAll.TabStop = True
        Me.lbtnSelectAll.Text = "انتخاب همه"
        '
        'lbtnDeselectAll
        '
        Me.lbtnDeselectAll.AutoSize = True
        Me.lbtnDeselectAll.Enabled = False
        Me.lbtnDeselectAll.Location = New System.Drawing.Point(6, -1)
        Me.lbtnDeselectAll.Name = "lbtnDeselectAll"
        Me.lbtnDeselectAll.Size = New System.Drawing.Size(50, 22)
        Me.lbtnDeselectAll.TabIndex = 1
        Me.lbtnDeselectAll.TabStop = True
        Me.lbtnDeselectAll.Text = "پاک کن"
        '
        'XtraScrollableControl1
        '
        Me.XtraScrollableControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraScrollableControl1.Location = New System.Drawing.Point(3, 25)
        Me.XtraScrollableControl1.Name = "XtraScrollableControl1"
        Me.XtraScrollableControl1.Size = New System.Drawing.Size(355, 334)
        Me.XtraScrollableControl1.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmbPriviligesUserNames)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 28)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(360, 65)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "انتخاب کاربر و گروه دسترسی"
        '
        'cmbPriviligesUserNames
        '
        Me.cmbPriviligesUserNames.Location = New System.Drawing.Point(58, 33)
        Me.cmbPriviligesUserNames.Name = "cmbPriviligesUserNames"
        Me.cmbPriviligesUserNames.Properties.Appearance.Options.UseTextOptions = True
        Me.cmbPriviligesUserNames.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbPriviligesUserNames.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cmbPriviligesUserNames.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbPriviligesUserNames.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.cmbPriviligesUserNames.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbPriviligesUserNames.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbPriviligesUserNames.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("UserName", "نام کاربری", 167, DevExpress.Utils.FormatType.None, "", True, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.Ascending)})
        Me.cmbPriviligesUserNames.Properties.DataSource = Me.MembersBindingSource
        Me.cmbPriviligesUserNames.Properties.DisplayMember = "UserName"
        Me.cmbPriviligesUserNames.Properties.NullText = "[نام کاربر را انتخاب کنید]"
        Me.cmbPriviligesUserNames.Properties.PopupWidth = 167
        Me.cmbPriviligesUserNames.Properties.ValueMember = "UserName"
        Me.cmbPriviligesUserNames.Size = New System.Drawing.Size(167, 20)
        Me.cmbPriviligesUserNames.TabIndex = 0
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
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(240, 32)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 22)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "نام کاربر :"
        '
        'MembersTableAdapter
        '
        Me.MembersTableAdapter.ClearBeforeFill = True
        '
        'frmPriviligesManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(391, 548)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPriviligesManager"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "تعریف کاربران و تعیین سطوح دسترسی"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.cmbPriviligesUserNames.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MembersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsAuthentication, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents DsAuthentication As Authentication.dsAuthentication
    Friend WithEvents MembersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MembersTableAdapter As Authentication.dsAuthenticationTableAdapters.MembersTableAdapter
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPriviligesUserNames As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnUpdatePriviliges As System.Windows.Forms.Button
    Friend WithEvents XtraScrollableControl1 As DevExpress.XtraEditors.XtraScrollableControl
    Friend WithEvents lbtnSelectAll As System.Windows.Forms.LinkLabel
    Friend WithEvents lbtnDeselectAll As System.Windows.Forms.LinkLabel
End Class
