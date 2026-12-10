<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProducts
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
        Me.xgProducts = New DevExpress.XtraGrid.GridControl()
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New gForms.dsSAMAX()
        Me.xgvProducts = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colProductID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colProductName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDensity = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rstxtDensity = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.stxtDensity = New DevExpress.XtraEditors.SpinEdit()
        Me.lblDensity = New System.Windows.Forms.Label()
        Me.txtProductName = New DevExpress.XtraEditors.TextEdit()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProductsTableAdapter = New gForms.dsSAMAXTableAdapters.ProductsTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.stxtDensity.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GroupBox1.MinimumSize = New System.Drawing.Size(381, 154)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(381, 575)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgProducts)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 153)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(367, 414)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "{0} ثبت شده"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Location = New System.Drawing.Point(93, 362)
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
        Me.btnUpdate.Location = New System.Drawing.Point(186, 362)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(87, 43)
        Me.btnUpdate.TabIndex = 3
        Me.btnUpdate.Text = "ثبت تغییرات"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'xgProducts
        '
        Me.xgProducts.DataSource = Me.ProductsBindingSource
        Me.xgProducts.Location = New System.Drawing.Point(7, 28)
        Me.xgProducts.MainView = Me.xgvProducts
        Me.xgProducts.Name = "xgProducts"
        Me.xgProducts.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxtDensity})
        Me.xgProducts.Size = New System.Drawing.Size(353, 325)
        Me.xgProducts.TabIndex = 0
        Me.xgProducts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvProducts})
        '
        'ProductsBindingSource
        '
        Me.ProductsBindingSource.DataMember = "Products"
        Me.ProductsBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvProducts
        '
        Me.xgvProducts.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvProducts.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvProducts.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvProducts.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvProducts.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colProductID, Me.colProductName, Me.colDensity})
        Me.xgvProducts.GridControl = Me.xgProducts
        Me.xgvProducts.Name = "xgvProducts"
        Me.xgvProducts.OptionsSelection.MultiSelect = True
        Me.xgvProducts.OptionsView.ShowDetailButtons = False
        Me.xgvProducts.OptionsView.ShowGroupPanel = False
        '
        'colProductID
        '
        Me.colProductID.Caption = "ردیف محصول"
        Me.colProductID.FieldName = "ProductID"
        Me.colProductID.Name = "colProductID"
        '
        'colProductName
        '
        Me.colProductName.Caption = "نام {0}"
        Me.colProductName.FieldName = "ProductName"
        Me.colProductName.Name = "colProductName"
        Me.colProductName.Visible = True
        Me.colProductName.VisibleIndex = 0
        '
        'colDensity
        '
        Me.colDensity.AppearanceCell.Options.UseTextOptions = True
        Me.colDensity.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.colDensity.Caption = "چگالی"
        Me.colDensity.ColumnEdit = Me.rstxtDensity
        Me.colDensity.FieldName = "LastDensity"
        Me.colDensity.Name = "colDensity"
        Me.colDensity.Visible = True
        Me.colDensity.VisibleIndex = 1
        '
        'rstxtDensity
        '
        Me.rstxtDensity.AutoHeight = False
        Me.rstxtDensity.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rstxtDensity.Mask.EditMask = " \d{0,6}(\.\d{0,2})"
        Me.rstxtDensity.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.rstxtDensity.Name = "rstxtDensity"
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
        Me.btnClear.Location = New System.Drawing.Point(112, 102)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 43)
        Me.btnClear.TabIndex = 2
        Me.btnClear.Tag = "انصراف"
        Me.btnClear.Text = "پاک کن"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnInsert
        '
        Me.btnInsert.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInsert.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnInsert.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnInsert.Location = New System.Drawing.Point(193, 102)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(75, 43)
        Me.btnInsert.TabIndex = 1
        Me.btnInsert.Text = "ثبت"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.stxtDensity)
        Me.GroupBox2.Controls.Add(Me.lblDensity)
        Me.GroupBox2.Controls.Add(Me.txtProductName)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(367, 66)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت {0}"
        '
        'stxtDensity
        '
        Me.stxtDensity.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.stxtDensity.Location = New System.Drawing.Point(6, 31)
        Me.stxtDensity.Name = "stxtDensity"
        Me.stxtDensity.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtDensity.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtDensity.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtDensity.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtDensity.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtDensity.Properties.Mask.EditMask = " \d{0,6}(\.\d{0,2})"
        Me.stxtDensity.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.stxtDensity.Size = New System.Drawing.Size(63, 20)
        Me.stxtDensity.TabIndex = 1
        '
        'lblDensity
        '
        Me.lblDensity.AutoSize = True
        Me.lblDensity.Location = New System.Drawing.Point(69, 30)
        Me.lblDensity.Name = "lblDensity"
        Me.lblDensity.Size = New System.Drawing.Size(47, 22)
        Me.lblDensity.TabIndex = 1
        Me.lblDensity.Text = "چگالی :"
        '
        'txtProductName
        '
        Me.txtProductName.EditValue = ""
        Me.txtProductName.Location = New System.Drawing.Point(136, 31)
        Me.txtProductName.Name = "txtProductName"
        Me.txtProductName.Properties.Appearance.Options.UseTextOptions = True
        Me.txtProductName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtProductName.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtProductName.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtProductName.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtProductName.Properties.MaxLength = 50
        Me.txtProductName.Size = New System.Drawing.Size(144, 20)
        Me.txtProductName.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(279, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 22)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "نام {0} :"
        '
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'frmProducts
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(407, 603)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MinimumSize = New System.Drawing.Size(423, 220)
        Me.Name = "frmProducts"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Tag = ""
        Me.Text = "پیش تعاریف - {0}"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.stxtDensity.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtProductName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents xgProducts As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvProducts As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DsSAMAX As gForms.dsSAMAX
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As gForms.dsSAMAXTableAdapters.ProductsTableAdapter
    Friend WithEvents colProductID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProductName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lblDensity As System.Windows.Forms.Label
    Friend WithEvents stxtDensity As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents colDensity As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rstxtDensity As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
End Class
