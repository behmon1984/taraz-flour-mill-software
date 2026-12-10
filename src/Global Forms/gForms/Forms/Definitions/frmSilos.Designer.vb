<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSilos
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
        Me.xgSilos = New DevExpress.XtraGrid.GridControl()
        Me.SilosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New gForms.dsSAMAX()
        Me.xgvSilos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colSiloID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSiloNumber = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rstxt_SiloNumber = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.colProductID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.colIsLast = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colChangeDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSiloTypeID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rcmb_SiloTypeID = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.SiloTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblSiloType = New System.Windows.Forms.Label()
        Me.cmbSiloType = New DevExpress.XtraEditors.LookUpEdit()
        Me.stxtSiloNumber = New DevExpress.XtraEditors.SpinEdit()
        Me.txtChangeDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbProduct = New DevExpress.XtraEditors.LookUpEdit()
        Me.ProductsTableAdapter = New gForms.dsSAMAXTableAdapters.ProductsTableAdapter()
        Me.SilosTableAdapter = New gForms.dsSAMAXTableAdapters.SilosTableAdapter()
        Me.SiloTypesTableAdapter = New gForms.dsSAMAXTableAdapters.SiloTypesTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgSilos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SilosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvSilos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxt_SiloNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_SiloTypeID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SiloTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.cmbSiloType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.stxtSiloNumber.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtChangeDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GroupBox1.Size = New System.Drawing.Size(634, 605)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgSilos)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 183)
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
        'xgSilos
        '
        Me.xgSilos.DataSource = Me.SilosBindingSource
        Me.xgSilos.Location = New System.Drawing.Point(8, 28)
        Me.xgSilos.MainView = Me.xgvSilos
        Me.xgSilos.Name = "xgSilos"
        Me.xgSilos.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxt_SiloNumber, Me.rcmb_SiloTypeID})
        Me.xgSilos.Size = New System.Drawing.Size(604, 325)
        Me.xgSilos.TabIndex = 0
        Me.xgSilos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvSilos})
        '
        'SilosBindingSource
        '
        Me.SilosBindingSource.DataMember = "Silos"
        Me.SilosBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvSilos
        '
        Me.xgvSilos.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvSilos.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvSilos.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvSilos.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSilos.Appearance.Row.Options.UseTextOptions = True
        Me.xgvSilos.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSilos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colSiloID, Me.colSiloNumber, Me.colProductID, Me.colIsLast, Me.colChangeDate, Me.colSiloTypeID})
        Me.xgvSilos.GridControl = Me.xgSilos
        Me.xgvSilos.Name = "xgvSilos"
        Me.xgvSilos.OptionsSelection.MultiSelect = True
        Me.xgvSilos.OptionsView.ShowDetailButtons = False
        Me.xgvSilos.OptionsView.ShowGroupPanel = False
        Me.xgvSilos.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colChangeDate, DevExpress.Data.ColumnSortOrder.Descending)})
        '
        'colSiloID
        '
        Me.colSiloID.Caption = "ردیف سیلو"
        Me.colSiloID.FieldName = "SiloID"
        Me.colSiloID.Name = "colSiloID"
        Me.colSiloID.OptionsColumn.AllowEdit = False
        '
        'colSiloNumber
        '
        Me.colSiloNumber.Caption = "شماره سیلو"
        Me.colSiloNumber.ColumnEdit = Me.rstxt_SiloNumber
        Me.colSiloNumber.FieldName = "SiloNumber"
        Me.colSiloNumber.Name = "colSiloNumber"
        Me.colSiloNumber.Visible = True
        Me.colSiloNumber.VisibleIndex = 2
        '
        'rstxt_SiloNumber
        '
        Me.rstxt_SiloNumber.AutoHeight = False
        Me.rstxt_SiloNumber.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rstxt_SiloNumber.IsFloatValue = False
        Me.rstxt_SiloNumber.Mask.EditMask = "[1-9][0-9]*"
        Me.rstxt_SiloNumber.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.rstxt_SiloNumber.Name = "rstxt_SiloNumber"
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
        'colIsLast
        '
        Me.colIsLast.Caption = "سیلوی جاری"
        Me.colIsLast.FieldName = "IsLast"
        Me.colIsLast.Name = "colIsLast"
        Me.colIsLast.OptionsColumn.AllowEdit = False
        Me.colIsLast.Visible = True
        Me.colIsLast.VisibleIndex = 3
        '
        'colChangeDate
        '
        Me.colChangeDate.Caption = "تاریخ آخرین تغییر"
        Me.colChangeDate.FieldName = "ChangeDate"
        Me.colChangeDate.Name = "colChangeDate"
        Me.colChangeDate.Visible = True
        Me.colChangeDate.VisibleIndex = 0
        '
        'colSiloTypeID
        '
        Me.colSiloTypeID.Caption = "نوع سیلو"
        Me.colSiloTypeID.ColumnEdit = Me.rcmb_SiloTypeID
        Me.colSiloTypeID.FieldName = "SiloTypeID"
        Me.colSiloTypeID.Name = "colSiloTypeID"
        Me.colSiloTypeID.Visible = True
        Me.colSiloTypeID.VisibleIndex = 4
        '
        'rcmb_SiloTypeID
        '
        Me.rcmb_SiloTypeID.Appearance.Options.UseTextOptions = True
        Me.rcmb_SiloTypeID.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_SiloTypeID.AppearanceDropDown.Options.UseTextOptions = True
        Me.rcmb_SiloTypeID.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_SiloTypeID.AppearanceDropDownHeader.Options.UseTextOptions = True
        Me.rcmb_SiloTypeID.AppearanceDropDownHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.rcmb_SiloTypeID.AutoHeight = False
        Me.rcmb_SiloTypeID.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.rcmb_SiloTypeID.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TypeName", 100, "عنوان"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Image", 100, "سطح مقطع")})
        Me.rcmb_SiloTypeID.DataSource = Me.SiloTypesBindingSource
        Me.rcmb_SiloTypeID.DisplayMember = "TypeName"
        Me.rcmb_SiloTypeID.Name = "rcmb_SiloTypeID"
        Me.rcmb_SiloTypeID.NullText = "[انتخاب کنید]"
        Me.rcmb_SiloTypeID.PopupWidth = 200
        Me.rcmb_SiloTypeID.ValueMember = "SiloTypeID"
        '
        'SiloTypesBindingSource
        '
        Me.SiloTypesBindingSource.DataMember = "SiloTypes"
        Me.SiloTypesBindingSource.DataSource = Me.DsSAMAX
        '
        'btnClear
        '
        Me.btnClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.Location = New System.Drawing.Point(239, 124)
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
        Me.btnInsert.Location = New System.Drawing.Point(320, 124)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(75, 43)
        Me.btnInsert.TabIndex = 1
        Me.btnInsert.Text = "ثبت"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblSiloType)
        Me.GroupBox2.Controls.Add(Me.cmbSiloType)
        Me.GroupBox2.Controls.Add(Me.stxtSiloNumber)
        Me.GroupBox2.Controls.Add(Me.txtChangeDate)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.cmbProduct)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(620, 88)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت سیلوی جدید"
        '
        'lblSiloType
        '
        Me.lblSiloType.AutoSize = True
        Me.lblSiloType.Location = New System.Drawing.Point(552, 57)
        Me.lblSiloType.Name = "lblSiloType"
        Me.lblSiloType.Size = New System.Drawing.Size(62, 22)
        Me.lblSiloType.TabIndex = 7
        Me.lblSiloType.Text = "نوع سیلو :"
        '
        'cmbSiloType
        '
        Me.cmbSiloType.Location = New System.Drawing.Point(313, 58)
        Me.cmbSiloType.Name = "cmbSiloType"
        Me.cmbSiloType.Properties.Appearance.Options.UseTextOptions = True
        Me.cmbSiloType.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbSiloType.Properties.AppearanceDropDown.Options.UseTextOptions = True
        Me.cmbSiloType.Properties.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbSiloType.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cmbSiloType.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbSiloType.Properties.AppearanceDropDownHeader.Options.UseTextOptions = True
        Me.cmbSiloType.Properties.AppearanceDropDownHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cmbSiloType.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbSiloType.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("TypeName", 100, "عنوان"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Image", 100, "سطح مقطع")})
        Me.cmbSiloType.Properties.DataSource = Me.SiloTypesBindingSource
        Me.cmbSiloType.Properties.DisplayMember = "TypeName"
        Me.cmbSiloType.Properties.NullText = "[انتخاب کنید]"
        Me.cmbSiloType.Properties.PopupWidth = 200
        Me.cmbSiloType.Properties.ValueMember = "SiloTypeID"
        Me.cmbSiloType.Size = New System.Drawing.Size(223, 20)
        Me.cmbSiloType.TabIndex = 6
        '
        'stxtSiloNumber
        '
        Me.stxtSiloNumber.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.stxtSiloNumber.Location = New System.Drawing.Point(15, 31)
        Me.stxtSiloNumber.Name = "stxtSiloNumber"
        Me.stxtSiloNumber.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtSiloNumber.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtSiloNumber.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtSiloNumber.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtSiloNumber.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtSiloNumber.Properties.IsFloatValue = False
        Me.stxtSiloNumber.Properties.Mask.EditMask = "[1-9][0-9]*"
        Me.stxtSiloNumber.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.stxtSiloNumber.Size = New System.Drawing.Size(70, 20)
        Me.stxtSiloNumber.TabIndex = 2
        '
        'txtChangeDate
        '
        Me.txtChangeDate.EditValue = ""
        Me.txtChangeDate.Location = New System.Drawing.Point(471, 31)
        Me.txtChangeDate.Name = "txtChangeDate"
        Me.txtChangeDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtChangeDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtChangeDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtChangeDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtChangeDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtChangeDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtChangeDate.Size = New System.Drawing.Size(97, 20)
        Me.txtChangeDate.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(88, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 22)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "شماره سیلو :"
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
        Me.Label2.Location = New System.Drawing.Point(375, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 22)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "نام محصول :"
        '
        'cmbProduct
        '
        Me.cmbProduct.Location = New System.Drawing.Point(198, 31)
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
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'SilosTableAdapter
        '
        Me.SilosTableAdapter.ClearBeforeFill = True
        '
        'SiloTypesTableAdapter
        '
        Me.SiloTypesTableAdapter.ClearBeforeFill = True
        '
        'frmSilos
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(660, 633)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmSilos"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "پیش تعارف - سیلوها"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgSilos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SilosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvSilos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxt_SiloNumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_SiloTypeID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SiloTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.cmbSiloType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.stxtSiloNumber.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtChangeDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbProduct.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtChangeDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbProduct As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents stxtSiloNumber As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents xgSilos As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvSilos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents DsSAMAX As gForms.dsSAMAX
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As gForms.dsSAMAXTableAdapters.ProductsTableAdapter
    Friend WithEvents SilosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SilosTableAdapter As gForms.dsSAMAXTableAdapters.SilosTableAdapter
    Friend WithEvents colSiloID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSiloNumber As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProductID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIsLast As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colChangeDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rstxt_SiloNumber As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
    Friend WithEvents colSiloTypeID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rcmb_SiloTypeID As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents SiloTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SiloTypesTableAdapter As gForms.dsSAMAXTableAdapters.SiloTypesTableAdapter
    Friend WithEvents lblSiloType As System.Windows.Forms.Label
    Friend WithEvents cmbSiloType As DevExpress.XtraEditors.LookUpEdit
End Class
