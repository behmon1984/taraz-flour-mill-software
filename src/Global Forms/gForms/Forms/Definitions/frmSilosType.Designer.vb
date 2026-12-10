<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSilosType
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
        Me.xgSiloTypes = New DevExpress.XtraGrid.GridControl()
        Me.SiloTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New gForms.dsSAMAX()
        Me.xgvSiloTypes = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.rstxtDensity = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.rcmb_Product = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnInsert = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.txtTypeName = New DevExpress.XtraEditors.TextEdit()
        Me.imgImage = New DevExpress.XtraEditors.PictureEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.mtxtFormula = New DevExpress.XtraEditors.MemoEdit()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.btnDeleteUnused = New DevExpress.XtraEditors.SimpleButton()
        Me.btnVariableDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.lbcVariables = New DevExpress.XtraEditors.ListBoxControl()
        Me.btnVariableAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtVariableName = New DevExpress.XtraEditors.TextEdit()
        Me.txtVariableTitle = New DevExpress.XtraEditors.TextEdit()
        Me.SiloTypesTableAdapter = New gForms.dsSAMAXTableAdapters.SiloTypesTableAdapter()
        Me.colSiloTypeID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTypeName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colImage = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVariablesDescription = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFormula = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgSiloTypes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SiloTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvSiloTypes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.txtTypeName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgImage.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.mtxtFormula.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.lbcVariables, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtVariableName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtVariableTitle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GroupBox1.MinimumSize = New System.Drawing.Size(487, 337)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(487, 620)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgSiloTypes)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 337)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(472, 276)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "انواع سیلوهای ثبت شده"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Location = New System.Drawing.Point(146, 225)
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
        Me.btnUpdate.Location = New System.Drawing.Point(239, 225)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(87, 43)
        Me.btnUpdate.TabIndex = 3
        Me.btnUpdate.Text = "ثبت تغییرات"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'xgSiloTypes
        '
        Me.xgSiloTypes.DataSource = Me.SiloTypesBindingSource
        Me.xgSiloTypes.Location = New System.Drawing.Point(7, 28)
        Me.xgSiloTypes.MainView = Me.xgvSiloTypes
        Me.xgSiloTypes.Name = "xgSiloTypes"
        Me.xgSiloTypes.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rcmb_Product, Me.rstxtDensity})
        Me.xgSiloTypes.Size = New System.Drawing.Size(459, 190)
        Me.xgSiloTypes.TabIndex = 0
        Me.xgSiloTypes.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvSiloTypes})
        '
        'SiloTypesBindingSource
        '
        Me.SiloTypesBindingSource.DataMember = "SiloTypes"
        Me.SiloTypesBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvSiloTypes
        '
        Me.xgvSiloTypes.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvSiloTypes.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvSiloTypes.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvSiloTypes.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvSiloTypes.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colSiloTypeID, Me.colTypeName, Me.colImage, Me.colVariablesDescription, Me.colFormula})
        Me.xgvSiloTypes.GridControl = Me.xgSiloTypes
        Me.xgvSiloTypes.Name = "xgvSiloTypes"
        Me.xgvSiloTypes.OptionsSelection.MultiSelect = True
        Me.xgvSiloTypes.OptionsView.ShowDetailButtons = False
        Me.xgvSiloTypes.OptionsView.ShowGroupPanel = False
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
        Me.btnClear.Location = New System.Drawing.Point(165, 288)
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
        Me.btnInsert.Location = New System.Drawing.Point(246, 288)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(75, 43)
        Me.btnInsert.TabIndex = 1
        Me.btnInsert.Text = "ثبت"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupControl3)
        Me.GroupBox2.Controls.Add(Me.GroupControl2)
        Me.GroupBox2.Controls.Add(Me.GroupControl1)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(472, 252)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت نوع سیلو"
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl3.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl3.Controls.Add(Me.txtTypeName)
        Me.GroupControl3.Controls.Add(Me.imgImage)
        Me.GroupControl3.Controls.Add(Me.Label3)
        Me.GroupControl3.Location = New System.Drawing.Point(297, 28)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(168, 145)
        Me.GroupControl3.TabIndex = 0
        Me.GroupControl3.Text = "مشخصات"
        '
        'txtTypeName
        '
        Me.txtTypeName.EditValue = ""
        Me.txtTypeName.Location = New System.Drawing.Point(5, 23)
        Me.txtTypeName.Name = "txtTypeName"
        Me.txtTypeName.Size = New System.Drawing.Size(116, 20)
        Me.txtTypeName.TabIndex = 0
        '
        'imgImage
        '
        Me.imgImage.Location = New System.Drawing.Point(5, 49)
        Me.imgImage.Name = "imgImage"
        Me.imgImage.Properties.NullText = "تصویر سطح مقطع"
        Me.imgImage.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.imgImage.Size = New System.Drawing.Size(158, 91)
        Me.imgImage.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(124, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "عنوان :"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.Label2)
        Me.GroupControl2.Controls.Add(Me.mtxtFormula)
        Me.GroupControl2.Location = New System.Drawing.Point(7, 179)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(458, 66)
        Me.GroupControl2.TabIndex = 2
        Me.GroupControl2.Text = "فرمول محاسبه حجم سیلو"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "= حجم"
        '
        'mtxtFormula
        '
        Me.mtxtFormula.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.mtxtFormula.Location = New System.Drawing.Point(58, 23)
        Me.mtxtFormula.Name = "mtxtFormula"
        Me.mtxtFormula.Size = New System.Drawing.Size(395, 38)
        Me.mtxtFormula.TabIndex = 0
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.btnDeleteUnused)
        Me.GroupControl1.Controls.Add(Me.btnVariableDelete)
        Me.GroupControl1.Controls.Add(Me.lbcVariables)
        Me.GroupControl1.Controls.Add(Me.btnVariableAdd)
        Me.GroupControl1.Controls.Add(Me.Label1)
        Me.GroupControl1.Controls.Add(Me.txtVariableName)
        Me.GroupControl1.Controls.Add(Me.txtVariableTitle)
        Me.GroupControl1.Location = New System.Drawing.Point(7, 28)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(284, 145)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "تعریف متغیر جدید"
        '
        'btnDeleteUnused
        '
        Me.btnDeleteUnused.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDeleteUnused.Location = New System.Drawing.Point(6, 106)
        Me.btnDeleteUnused.Name = "btnDeleteUnused"
        Me.btnDeleteUnused.Size = New System.Drawing.Size(61, 33)
        Me.btnDeleteUnused.TabIndex = 5
        Me.btnDeleteUnused.Text = "حذف متغیر" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "بلااستفاده"
        '
        'btnVariableDelete
        '
        Me.btnVariableDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnVariableDelete.Location = New System.Drawing.Point(6, 56)
        Me.btnVariableDelete.Name = "btnVariableDelete"
        Me.btnVariableDelete.Size = New System.Drawing.Size(61, 33)
        Me.btnVariableDelete.TabIndex = 4
        Me.btnVariableDelete.Text = "حذف"
        '
        'lbcVariables
        '
        Me.lbcVariables.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbcVariables.DisplayMember = "title"
        Me.lbcVariables.Location = New System.Drawing.Point(73, 56)
        Me.lbcVariables.Name = "lbcVariables"
        Me.lbcVariables.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.lbcVariables.Size = New System.Drawing.Size(206, 83)
        Me.lbcVariables.TabIndex = 3
        Me.lbcVariables.ValueMember = "name"
        '
        'btnVariableAdd
        '
        Me.btnVariableAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnVariableAdd.Location = New System.Drawing.Point(6, 27)
        Me.btnVariableAdd.Name = "btnVariableAdd"
        Me.btnVariableAdd.Size = New System.Drawing.Size(61, 23)
        Me.btnVariableAdd.TabIndex = 2
        Me.btnVariableAdd.Text = "اضافه"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(121, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(17, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = " : "
        '
        'txtVariableName
        '
        Me.txtVariableName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtVariableName.Location = New System.Drawing.Point(73, 28)
        Me.txtVariableName.Name = "txtVariableName"
        Me.txtVariableName.Properties.Appearance.Options.UseTextOptions = True
        Me.txtVariableName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtVariableName.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtVariableName.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtVariableName.Properties.Mask.EditMask = "[a-zA-Z]+"
        Me.txtVariableName.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtVariableName.Properties.NullText = "نام لاتین"
        Me.txtVariableName.Size = New System.Drawing.Size(46, 20)
        Me.txtVariableName.TabIndex = 1
        '
        'txtVariableTitle
        '
        Me.txtVariableTitle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtVariableTitle.Location = New System.Drawing.Point(139, 28)
        Me.txtVariableTitle.Name = "txtVariableTitle"
        Me.txtVariableTitle.Properties.NullText = "عنوان یا توضیح"
        Me.txtVariableTitle.Size = New System.Drawing.Size(140, 20)
        Me.txtVariableTitle.TabIndex = 0
        '
        'SiloTypesTableAdapter
        '
        Me.SiloTypesTableAdapter.ClearBeforeFill = True
        '
        'colSiloTypeID
        '
        Me.colSiloTypeID.Caption = "ردیف"
        Me.colSiloTypeID.FieldName = "SiloTypeID"
        Me.colSiloTypeID.Name = "colSiloTypeID"
        '
        'colTypeName
        '
        Me.colTypeName.Caption = "عنوان"
        Me.colTypeName.FieldName = "TypeName"
        Me.colTypeName.Name = "colTypeName"
        Me.colTypeName.Visible = True
        Me.colTypeName.VisibleIndex = 0
        '
        'colImage
        '
        Me.colImage.Caption = "تصویر سطح مقطع"
        Me.colImage.FieldName = "Image"
        Me.colImage.Name = "colImage"
        Me.colImage.Visible = True
        Me.colImage.VisibleIndex = 1
        '
        'colVariablesDescription
        '
        Me.colVariablesDescription.Caption = "متغیرها"
        Me.colVariablesDescription.FieldName = "VariablesDescription"
        Me.colVariablesDescription.Name = "colVariablesDescription"
        Me.colVariablesDescription.Visible = True
        Me.colVariablesDescription.VisibleIndex = 2
        '
        'colFormula
        '
        Me.colFormula.Caption = "فرمول محاسبه حجم"
        Me.colFormula.FieldName = "Formula"
        Me.colFormula.Name = "colFormula"
        Me.colFormula.Visible = True
        Me.colFormula.VisibleIndex = 3
        '
        'frmSilosType
        '
        Me.AcceptButton = Me.btnInsert
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(513, 644)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MinimumSize = New System.Drawing.Size(529, 395)
        Me.Name = "frmSilosType"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Tag = ""
        Me.Text = "پیش تعاریف - انواع سیلوها"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgSiloTypes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SiloTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvSiloTypes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rstxtDensity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rcmb_Product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.txtTypeName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgImage.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.mtxtFormula.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.lbcVariables, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtVariableName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtVariableTitle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents xgSiloTypes As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvSiloTypes As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents rcmb_Product As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents rstxtDensity As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtVariableName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtVariableTitle As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbcVariables As DevExpress.XtraEditors.ListBoxControl
    Friend WithEvents btnVariableAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnVariableDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents mtxtFormula As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents imgImage As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents txtTypeName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents DsSAMAX As gForms.dsSAMAX
    Friend WithEvents SiloTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SiloTypesTableAdapter As gForms.dsSAMAXTableAdapters.SiloTypesTableAdapter
    Friend WithEvents btnDeleteUnused As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colSiloTypeID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTypeName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colImage As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVariablesDescription As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFormula As DevExpress.XtraGrid.Columns.GridColumn
End Class
