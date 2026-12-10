<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSyncToDatabase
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnSync = New System.Windows.Forms.Button()
        Me.txtToDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtFromDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.xgSyncHistory = New DevExpress.XtraGrid.GridControl()
        Me.SynchistoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New gForms.dsSAMAX()
        Me.xgvSyncHistory = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colSyncID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDateTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSuccessfully = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFromDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colToDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.rstxtDensity = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.SynchistoryTableAdapter = New gForms.dsSAMAXTableAdapters.synchistoryTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.txtToDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFromDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgSyncHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SynchistoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvSyncHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(455, 518)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.btnSync)
        Me.GroupBox2.Controls.Add(Me.txtToDate)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtFromDate)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 28)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(441, 79)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "همگام سازی"
        '
        'btnSync
        '
        Me.btnSync.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSync.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnSync.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSync.Location = New System.Drawing.Point(6, 25)
        Me.btnSync.Name = "btnSync"
        Me.btnSync.Size = New System.Drawing.Size(73, 43)
        Me.btnSync.TabIndex = 2
        Me.btnSync.Text = "شروع"
        Me.btnSync.UseVisualStyleBackColor = True
        '
        'txtToDate
        '
        Me.txtToDate.EditValue = ""
        Me.txtToDate.Location = New System.Drawing.Point(95, 36)
        Me.txtToDate.Name = "txtToDate"
        Me.txtToDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtToDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtToDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtToDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtToDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtToDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtToDate.Size = New System.Drawing.Size(97, 20)
        Me.txtToDate.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(198, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 22)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "تا تاریخ :"
        '
        'txtFromDate
        '
        Me.txtFromDate.EditValue = ""
        Me.txtFromDate.Location = New System.Drawing.Point(273, 36)
        Me.txtFromDate.Name = "txtFromDate"
        Me.txtFromDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtFromDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtFromDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtFromDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtFromDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtFromDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtFromDate.Size = New System.Drawing.Size(97, 20)
        Me.txtFromDate.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(376, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 22)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "از تاریخ :"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.Location = New System.Drawing.Point(14, 469)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(73, 43)
        Me.btnCancel.TabIndex = 2
        Me.btnCancel.Text = "انصراف"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.xgSyncHistory)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 126)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(441, 337)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "تاریخچه همگام سازی ها"
        '
        'xgSyncHistory
        '
        Me.xgSyncHistory.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.xgSyncHistory.DataSource = Me.SynchistoryBindingSource
        Me.xgSyncHistory.Location = New System.Drawing.Point(7, 28)
        Me.xgSyncHistory.MainView = Me.xgvSyncHistory
        Me.xgSyncHistory.Name = "xgSyncHistory"
        Me.xgSyncHistory.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxtDensity})
        Me.xgSyncHistory.Size = New System.Drawing.Size(427, 303)
        Me.xgSyncHistory.TabIndex = 0
        Me.xgSyncHistory.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvSyncHistory})
        '
        'SynchistoryBindingSource
        '
        Me.SynchistoryBindingSource.DataMember = "synchistory"
        Me.SynchistoryBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvSyncHistory
        '
        Me.xgvSyncHistory.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvSyncHistory.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvSyncHistory.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvSyncHistory.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSyncHistory.Appearance.Row.Options.UseTextOptions = True
        Me.xgvSyncHistory.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSyncHistory.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colSyncID, Me.colDateTime, Me.colSuccessfully, Me.colFromDate, Me.colToDate})
        Me.xgvSyncHistory.GridControl = Me.xgSyncHistory
        Me.xgvSyncHistory.Name = "xgvSyncHistory"
        Me.xgvSyncHistory.OptionsBehavior.Editable = False
        Me.xgvSyncHistory.OptionsView.ShowDetailButtons = False
        Me.xgvSyncHistory.OptionsView.ShowGroupPanel = False
        Me.xgvSyncHistory.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colDateTime, DevExpress.Data.ColumnSortOrder.Descending)})
        '
        'colSyncID
        '
        Me.colSyncID.Caption = "ردیف"
        Me.colSyncID.FieldName = "SyncID"
        Me.colSyncID.Name = "colSyncID"
        '
        'colDateTime
        '
        Me.colDateTime.AppearanceCell.Options.UseTextOptions = True
        Me.colDateTime.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.colDateTime.Caption = "تاریخ همگام سازی"
        Me.colDateTime.FieldName = "DateTime"
        Me.colDateTime.Name = "colDateTime"
        Me.colDateTime.Visible = True
        Me.colDateTime.VisibleIndex = 0
        Me.colDateTime.Width = 129
        '
        'colSuccessfully
        '
        Me.colSuccessfully.Caption = "موفقیت"
        Me.colSuccessfully.FieldName = "Successfully"
        Me.colSuccessfully.Name = "colSuccessfully"
        Me.colSuccessfully.Visible = True
        Me.colSuccessfully.VisibleIndex = 3
        Me.colSuccessfully.Width = 63
        '
        'colFromDate
        '
        Me.colFromDate.Caption = "از تاریخ"
        Me.colFromDate.FieldName = "FromDate"
        Me.colFromDate.Name = "colFromDate"
        Me.colFromDate.Visible = True
        Me.colFromDate.VisibleIndex = 1
        Me.colFromDate.Width = 112
        '
        'colToDate
        '
        Me.colToDate.Caption = "تا تاریخ"
        Me.colToDate.FieldName = "ToDate"
        Me.colToDate.Name = "colToDate"
        Me.colToDate.Visible = True
        Me.colToDate.VisibleIndex = 2
        Me.colToDate.Width = 105
        '
        'rcmb_Product
        '
        Me.rcmb_Product.Appearance.Options.UseTextOptions = True
        Me.rcmb_Product.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_Product.AppearanceDropDown.Options.UseTextOptions = True
        Me.rcmb_Product.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_Product.AppearanceDropDownHeader.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.rcmb_Product.AppearanceDropDownHeader.Options.UseFont = True
        Me.rcmb_Product.AppearanceDropDownHeader.Options.UseTextOptions = True
        Me.rcmb_Product.AppearanceDropDownHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_Product.AutoHeight = False
        Me.rcmb_Product.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rcmb_Product.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("ProductName", 120, "نام محصول")})
        Me.rcmb_Product.DisplayMember = "ProductName"
        Me.rcmb_Product.Name = "rcmb_Product"
        Me.rcmb_Product.NullText = "[انتخاب کنید]"
        Me.rcmb_Product.PopupWidth = 120
        Me.rcmb_Product.ValueMember = "ProductID"
        '
        'rstxtDensity
        '
        Me.rstxtDensity.AutoHeight = False
        Me.rstxtDensity.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rstxtDensity.Mask.EditMask = " \d{0,6}(\.\d{0,2})"
        Me.rstxtDensity.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.rstxtDensity.Name = "rstxtDensity"
        '
        'SynchistoryTableAdapter
        '
        Me.SynchistoryTableAdapter.ClearBeforeFill = True
        '
        'frmSyncToDatabase
        '
        Me.AcceptButton = Me.btnSync
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(479, 542)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmSyncToDatabase"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "همگام سازی با بانک اطلاعاتی"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.txtToDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFromDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgSyncHistory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SynchistoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvSyncHistory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents xgSyncHistory As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvSyncHistory As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents rstxtDensity As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents btnSync As System.Windows.Forms.Button
    Friend WithEvents colSyncID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDateTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSuccessfully As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtToDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtFromDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DsSAMAX As gForms.dsSAMAX
    Friend WithEvents SynchistoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SynchistoryTableAdapter As gForms.dsSAMAXTableAdapters.synchistoryTableAdapter
    Friend WithEvents colFromDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colToDate As DevExpress.XtraGrid.Columns.GridColumn
End Class
