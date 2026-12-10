<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSaleReceipts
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
        Me.xgSaleReceipts = New DevExpress.XtraGrid.GridControl()
        Me.SaleReceiptsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New pCounter.dsSAMAX()
        Me.xgvSaleReceipts = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colSaleID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDateTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colProductID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.colBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rstxt_BagCount = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.stxtCount = New DevExpress.XtraEditors.SpinEdit()
        Me.txtReceiptDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbProduct = New DevExpress.XtraEditors.LookUpEdit()
        Me.SaleReceiptsTableAdapter = New pCounter.dsSAMAXTableAdapters.SaleReceiptsTableAdapter()
        Me.ProductsTableAdapter = New pCounter.dsSAMAXTableAdapters.ProductsTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgSaleReceipts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SaleReceiptsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvSaleReceipts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxt_BagCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.stxtCount.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReceiptDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbProduct.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GroupBox1.Size = New System.Drawing.Size(634, 575)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgSaleReceipts)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 153)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(620, 414)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "حواله های ثبت شده"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Location = New System.Drawing.Point(220, 362)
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
        Me.btnUpdate.Location = New System.Drawing.Point(313, 362)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(87, 43)
        Me.btnUpdate.TabIndex = 3
        Me.btnUpdate.Text = "ثبت تغییرات"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'xgSaleReceipts
        '
        Me.xgSaleReceipts.DataSource = Me.SaleReceiptsBindingSource
        Me.xgSaleReceipts.Location = New System.Drawing.Point(8, 28)
        Me.xgSaleReceipts.MainView = Me.xgvSaleReceipts
        Me.xgSaleReceipts.Name = "xgSaleReceipts"
        Me.xgSaleReceipts.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxt_BagCount})
        Me.xgSaleReceipts.Size = New System.Drawing.Size(604, 325)
        Me.xgSaleReceipts.TabIndex = 0
        Me.xgSaleReceipts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvSaleReceipts})
        '
        'SaleReceiptsBindingSource
        '
        Me.SaleReceiptsBindingSource.DataMember = "SaleReceipts"
        Me.SaleReceiptsBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvSaleReceipts
        '
        Me.xgvSaleReceipts.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvSaleReceipts.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvSaleReceipts.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvSaleReceipts.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSaleReceipts.Appearance.Row.Options.UseTextOptions = True
        Me.xgvSaleReceipts.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSaleReceipts.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colSaleID, Me.colDateTime, Me.colProductID, Me.colBagCount})
        Me.xgvSaleReceipts.GridControl = Me.xgSaleReceipts
        Me.xgvSaleReceipts.Name = "xgvSaleReceipts"
        Me.xgvSaleReceipts.OptionsSelection.MultiSelect = True
        Me.xgvSaleReceipts.OptionsView.ShowGroupPanel = False
        Me.xgvSaleReceipts.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colDateTime, DevExpress.Data.ColumnSortOrder.Descending)})
        '
        'colSaleID
        '
        Me.colSaleID.Caption = "ردیف حواله"
        Me.colSaleID.FieldName = "SaleID"
        Me.colSaleID.Name = "colSaleID"
        '
        'colDateTime
        '
        Me.colDateTime.Caption = "تاریخ"
        Me.colDateTime.FieldName = "DateTime"
        Me.colDateTime.Name = "colDateTime"
        Me.colDateTime.Visible = True
        Me.colDateTime.VisibleIndex = 0
        '
        'colProductID
        '
        Me.colProductID.Caption = "نام محصول"
        Me.colProductID.ColumnEdit = Me.rcmb_Product
        Me.colProductID.FieldName = "ProductID"
        Me.colProductID.Name = "colProductID"
        Me.colProductID.Visible = True
        Me.colProductID.VisibleIndex = 1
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
        Me.rcmb_Product.DataSource = Me.ProductsBindingSource
        Me.rcmb_Product.DisplayMember = "ProductName"
        Me.rcmb_Product.Name = "rcmb_Product"
        Me.rcmb_Product.NullText = "[انتخاب کنید]"
        Me.rcmb_Product.PopupWidth = 120
        Me.rcmb_Product.ValueMember = "ProductID"
        '
        'ProductsBindingSource
        '
        Me.ProductsBindingSource.DataMember = "Products"
        Me.ProductsBindingSource.DataSource = Me.DsSAMAX
        '
        'colBagCount
        '
        Me.colBagCount.Caption = "تعداد کیسه"
        Me.colBagCount.ColumnEdit = Me.rstxt_BagCount
        Me.colBagCount.FieldName = "BagCount"
        Me.colBagCount.Name = "colBagCount"
        Me.colBagCount.Visible = True
        Me.colBagCount.VisibleIndex = 2
        '
        'rstxt_BagCount
        '
        Me.rstxt_BagCount.AutoHeight = False
        Me.rstxt_BagCount.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rstxt_BagCount.Mask.EditMask = "[1-9][0-9]*"
        Me.rstxt_BagCount.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.rstxt_BagCount.Name = "rstxt_BagCount"
        '
        'btnClear
        '
        Me.btnClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.Location = New System.Drawing.Point(239, 102)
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
        Me.btnInsert.Location = New System.Drawing.Point(320, 102)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(75, 43)
        Me.btnInsert.TabIndex = 1
        Me.btnInsert.Text = "ثبت"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.stxtCount)
        Me.GroupBox2.Controls.Add(Me.txtReceiptDate)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.cmbProduct)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(620, 66)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت حواله فروش"
        '
        'stxtCount
        '
        Me.stxtCount.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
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
        'txtReceiptDate
        '
        Me.txtReceiptDate.EditValue = ""
        Me.txtReceiptDate.Location = New System.Drawing.Point(466, 31)
        Me.txtReceiptDate.Name = "txtReceiptDate"
        Me.txtReceiptDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtReceiptDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtReceiptDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtReceiptDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtReceiptDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtReceiptDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtReceiptDate.Size = New System.Drawing.Size(100, 20)
        Me.txtReceiptDate.TabIndex = 0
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
        Me.Label1.Location = New System.Drawing.Point(566, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 22)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "تاریخ : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(363, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 22)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "نام محصول :"
        '
        'cmbProduct
        '
        Me.cmbProduct.Location = New System.Drawing.Point(182, 31)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Properties.Appearance.Options.UseTextOptions = True
        Me.cmbProduct.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbProduct.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cmbProduct.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbProduct.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cmbProduct.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbProduct.Properties.AppearanceDropDownHeader.Options.UseTextOptions = True
        Me.cmbProduct.Properties.AppearanceDropDownHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbProduct.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbProduct.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("ProductName", 120, "نام محصول")})
        Me.cmbProduct.Properties.DataSource = Me.ProductsBindingSource
        Me.cmbProduct.Properties.DisplayMember = "ProductName"
        Me.cmbProduct.Properties.NullText = "[انتخاب کنید]"
        Me.cmbProduct.Properties.PopupWidth = 120
        Me.cmbProduct.Properties.ValueMember = "ProductID"
        Me.cmbProduct.Size = New System.Drawing.Size(175, 20)
        Me.cmbProduct.TabIndex = 1
        '
        'SaleReceiptsTableAdapter
        '
        Me.SaleReceiptsTableAdapter.ClearBeforeFill = True
        '
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'frmSaleReceipts
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(660, 603)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmSaleReceipts"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "ثبت حوالجات فروش"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgSaleReceipts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SaleReceiptsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvSaleReceipts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxt_BagCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.stxtCount.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReceiptDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbProduct.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtReceiptDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbProduct As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents stxtCount As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents xgSaleReceipts As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvSaleReceipts As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents DsSAMAX As pCounter.dsSAMAX
    Friend WithEvents SaleReceiptsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SaleReceiptsTableAdapter As pCounter.dsSAMAXTableAdapters.SaleReceiptsTableAdapter
    Friend WithEvents colSaleID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDateTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProductID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents colBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As pCounter.dsSAMAXTableAdapters.ProductsTableAdapter
    Friend WithEvents rstxt_BagCount As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
End Class
