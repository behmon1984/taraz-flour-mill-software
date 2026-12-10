<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLostBags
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
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.xgLostBags = New DevExpress.XtraGrid.GridControl()
        Me.LostBagsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New pCounter.dsSAMAX()
        Me.xgvLostBags = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colLostID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDateTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLostCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rstxt_LostCount = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.stxtCount = New DevExpress.XtraEditors.SpinEdit()
        Me.txtLostDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LostBagsTableAdapter = New pCounter.dsSAMAXTableAdapters.LostBagsTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgLostBags, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LostBagsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvLostBags, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxt_LostCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.stxtCount.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLostDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.btnClear)
        Me.GroupBox1.Controls.Add(Me.btnInsert)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(348, 575)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgLostBags)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 153)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(333, 414)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "خطاهای ثبت شده"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Location = New System.Drawing.Point(76, 362)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(87, 43)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdate.Location = New System.Drawing.Point(169, 362)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(87, 43)
        Me.btnUpdate.TabIndex = 3
        Me.btnUpdate.Text = "ثبت تغییرات"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'xgLostBags
        '
        Me.xgLostBags.DataSource = Me.LostBagsBindingSource
        Me.xgLostBags.Location = New System.Drawing.Point(8, 28)
        Me.xgLostBags.MainView = Me.xgvLostBags
        Me.xgLostBags.Name = "xgLostBags"
        Me.xgLostBags.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxt_LostCount})
        Me.xgLostBags.Size = New System.Drawing.Size(315, 325)
        Me.xgLostBags.TabIndex = 0
        Me.xgLostBags.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvLostBags})
        '
        'LostBagsBindingSource
        '
        Me.LostBagsBindingSource.DataMember = "LostBags"
        Me.LostBagsBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvLostBags
        '
        Me.xgvLostBags.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvLostBags.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvLostBags.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvLostBags.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvLostBags.Appearance.Row.Options.UseTextOptions = True
        Me.xgvLostBags.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvLostBags.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colLostID, Me.colDateTime, Me.colLostCount})
        Me.xgvLostBags.GridControl = Me.xgLostBags
        Me.xgvLostBags.Name = "xgvLostBags"
        Me.xgvLostBags.OptionsSelection.MultiSelect = True
        Me.xgvLostBags.OptionsView.ShowGroupPanel = False
        Me.xgvLostBags.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colDateTime, DevExpress.Data.ColumnSortOrder.Descending)})
        '
        'colLostID
        '
        Me.colLostID.Caption = "ردیف خطا"
        Me.colLostID.FieldName = "LostID"
        Me.colLostID.Name = "colLostID"
        '
        'colDateTime
        '
        Me.colDateTime.Caption = "تاریخ"
        Me.colDateTime.FieldName = "DateTime"
        Me.colDateTime.Name = "colDateTime"
        Me.colDateTime.Visible = True
        Me.colDateTime.VisibleIndex = 0
        '
        'colLostCount
        '
        Me.colLostCount.Caption = "تعداد کیسه"
        Me.colLostCount.ColumnEdit = Me.rstxt_LostCount
        Me.colLostCount.FieldName = "LostCount"
        Me.colLostCount.Name = "colLostCount"
        Me.colLostCount.Visible = True
        Me.colLostCount.VisibleIndex = 1
        '
        'rstxt_LostCount
        '
        Me.rstxt_LostCount.AutoHeight = False
        Me.rstxt_LostCount.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rstxt_LostCount.Mask.EditMask = "[1-9][0-9]*"
        Me.rstxt_LostCount.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.rstxt_LostCount.Name = "rstxt_LostCount"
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
        'btnClear
        '
        Me.btnClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.Location = New System.Drawing.Point(96, 102)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 43)
        Me.btnClear.TabIndex = 2
        Me.btnClear.Text = "پاک کن"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnInsert
        '
        Me.btnInsert.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInsert.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnInsert.Location = New System.Drawing.Point(177, 102)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(75, 43)
        Me.btnInsert.TabIndex = 1
        Me.btnInsert.Text = "ثبت"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.stxtCount)
        Me.GroupBox2.Controls.Add(Me.txtLostDate)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(333, 66)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت خطا"
        '
        'stxtCount
        '
        Me.stxtCount.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.stxtCount.Location = New System.Drawing.Point(6, 31)
        Me.stxtCount.Name = "stxtCount"
        Me.stxtCount.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtCount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtCount.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtCount.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtCount.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtCount.Properties.IsFloatValue = False
        Me.stxtCount.Properties.Mask.EditMask = "[1-9][0-9]*"
        Me.stxtCount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.stxtCount.Size = New System.Drawing.Size(95, 20)
        Me.stxtCount.TabIndex = 2
        '
        'txtLostDate
        '
        Me.txtLostDate.EditValue = ""
        Me.txtLostDate.Location = New System.Drawing.Point(179, 31)
        Me.txtLostDate.Name = "txtLostDate"
        Me.txtLostDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtLostDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtLostDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtLostDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtLostDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtLostDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtLostDate.Size = New System.Drawing.Size(100, 20)
        Me.txtLostDate.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(107, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 22)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "تعداد :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(279, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 22)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "تاریخ : "
        '
        'LostBagsTableAdapter
        '
        Me.LostBagsTableAdapter.ClearBeforeFill = True
        '
        'frmLostBags
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(374, 603)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmLostBags"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "ثبت خطاهای بسته بندی"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgLostBags, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LostBagsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvLostBags, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxt_LostCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.stxtCount.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLostDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtLostDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents stxtCount As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents xgLostBags As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvLostBags As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents DsSAMAX As pCounter.dsSAMAX
    Friend WithEvents LostBagsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LostBagsTableAdapter As pCounter.dsSAMAXTableAdapters.LostBagsTableAdapter
    Friend WithEvents colLostID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDateTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLostCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rstxt_LostCount As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
End Class
