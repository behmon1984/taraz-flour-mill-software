<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRptStock
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ToolTipSeparatorItem1 As DevExpress.Utils.ToolTipSeparatorItem = New DevExpress.Utils.ToolTipSeparatorItem()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem3 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ToolTipSeparatorItem2 As DevExpress.Utils.ToolTipSeparatorItem = New DevExpress.Utils.ToolTipSeparatorItem()
        Dim ToolTipTitleItem4 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.BarButtonItem4 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem2 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem3 = New DevExpress.XtraBars.BarButtonItem()
        Me.txtFromDate = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.txtToDate = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.btnFilter_Yesterday = New DevExpress.XtraBars.BarButtonItem()
        Me.btnFilter_LastWeek = New DevExpress.XtraBars.BarButtonItem()
        Me.btnFilter_LastMonth = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSearch = New DevExpress.XtraBars.BarButtonItem()
        Me.cmbProduct = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemCheckedComboBoxEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit()
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New pCounter.dsSAMAX()
        Me.btnPrint = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.ProductsTableAdapter = New pCounter.dsSAMAXTableAdapters.ProductsTableAdapter()
        Me.gvRptProducts = New DevExpress.XtraGrid.GridControl()
        Me.VrptProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsReports = New pCounter.dsReports()
        Me.xgvRptProducts = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colpDateTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colProductName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLadingBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colStockBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPreviousStockCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.VrptProductsTableAdapter = New pCounter.dsReportsTableAdapters.vrptProductsTableAdapter()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRptProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VrptProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvRptProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.BarButtonItem4, Me.BarButtonItem2, Me.BarButtonItem3, Me.txtFromDate, Me.txtToDate, Me.btnFilter_Yesterday, Me.btnFilter_LastWeek, Me.btnFilter_LastMonth, Me.btnSearch, Me.cmbProduct, Me.btnPrint})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 27
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemTextEdit1, Me.RepositoryItemTextEdit2, Me.RepositoryItemCheckedComboBoxEdit1})
        Me.RibbonControl.Size = New System.Drawing.Size(817, 143)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'BarButtonItem4
        '
        Me.BarButtonItem4.Caption = "BarButtonItem4"
        Me.BarButtonItem4.Id = 6
        Me.BarButtonItem4.Name = "BarButtonItem4"
        '
        'BarButtonItem2
        '
        Me.BarButtonItem2.Caption = "BarButtonItem2"
        Me.BarButtonItem2.Id = 9
        Me.BarButtonItem2.Name = "BarButtonItem2"
        '
        'BarButtonItem3
        '
        Me.BarButtonItem3.Caption = "BarButtonItem3"
        Me.BarButtonItem3.Id = 10
        Me.BarButtonItem3.Name = "BarButtonItem3"
        '
        'txtFromDate
        '
        Me.txtFromDate.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right
        Me.txtFromDate.Caption = "از تاریخ : "
        Me.txtFromDate.CaptionAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.txtFromDate.Edit = Me.RepositoryItemTextEdit1
        Me.txtFromDate.Id = 18
        Me.txtFromDate.ItemShortcut = New DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F1)
        Me.txtFromDate.Name = "txtFromDate"
        ToolTipTitleItem1.Text = "بازه زمانی گزارش"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "ابتدای بازه زمانی"
        ToolTipTitleItem2.LeftIndent = 6
        ToolTipTitleItem2.Text = "F1 : کلید میانبر"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        SuperToolTip1.Items.Add(ToolTipSeparatorItem1)
        SuperToolTip1.Items.Add(ToolTipTitleItem2)
        Me.txtFromDate.SuperTip = SuperToolTip1
        Me.txtFromDate.Width = 168
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.Appearance.Options.UseTextOptions = True
        Me.RepositoryItemTextEdit1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemTextEdit1.AppearanceFocused.Options.UseTextOptions = True
        Me.RepositoryItemTextEdit1.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.RepositoryItemTextEdit1.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.RepositoryItemTextEdit1.Mask.UseMaskAsDisplayFormat = True
        Me.RepositoryItemTextEdit1.MaxLength = 10
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
        '
        'txtToDate
        '
        Me.txtToDate.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right
        Me.txtToDate.Caption = "تا تاریخ : "
        Me.txtToDate.CaptionAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.txtToDate.Edit = Me.RepositoryItemTextEdit2
        Me.txtToDate.Id = 19
        Me.txtToDate.ItemShortcut = New DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F2)
        Me.txtToDate.Name = "txtToDate"
        ToolTipTitleItem3.Text = "بازه زمانی گزارش"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "انتهای بازه زمانی"
        ToolTipTitleItem4.LeftIndent = 6
        ToolTipTitleItem4.Text = "F2 : کلید میانبر"
        SuperToolTip2.Items.Add(ToolTipTitleItem3)
        SuperToolTip2.Items.Add(ToolTipItem2)
        SuperToolTip2.Items.Add(ToolTipSeparatorItem2)
        SuperToolTip2.Items.Add(ToolTipTitleItem4)
        Me.txtToDate.SuperTip = SuperToolTip2
        Me.txtToDate.Width = 169
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.Appearance.Options.UseTextOptions = True
        Me.RepositoryItemTextEdit2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemTextEdit2.AppearanceFocused.Options.UseTextOptions = True
        Me.RepositoryItemTextEdit2.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.RepositoryItemTextEdit2.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.RepositoryItemTextEdit2.Mask.UseMaskAsDisplayFormat = True
        Me.RepositoryItemTextEdit2.MaxLength = 10
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'btnFilter_Yesterday
        '
        Me.btnFilter_Yesterday.Caption = "دیروز"
        Me.btnFilter_Yesterday.Id = 21
        Me.btnFilter_Yesterday.LargeGlyph = Global.pCounter.My.Resources.Resources.YesterdayIcon
        Me.btnFilter_Yesterday.Name = "btnFilter_Yesterday"
        Me.btnFilter_Yesterday.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnFilter_LastWeek
        '
        Me.btnFilter_LastWeek.Caption = "هفته قبل"
        Me.btnFilter_LastWeek.Id = 22
        Me.btnFilter_LastWeek.LargeGlyph = Global.pCounter.My.Resources.Resources.LastWeekIcon
        Me.btnFilter_LastWeek.Name = "btnFilter_LastWeek"
        Me.btnFilter_LastWeek.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnFilter_LastMonth
        '
        Me.btnFilter_LastMonth.Caption = "ماه قبل"
        Me.btnFilter_LastMonth.Id = 23
        Me.btnFilter_LastMonth.LargeGlyph = Global.pCounter.My.Resources.Resources.LastMonthIcon
        Me.btnFilter_LastMonth.Name = "btnFilter_LastMonth"
        Me.btnFilter_LastMonth.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnSearch
        '
        Me.btnSearch.Caption = "ایجاد گزارش"
        Me.btnSearch.Id = 24
        Me.btnSearch.LargeGlyph = Global.pCounter.My.Resources.Resources.CreateReport
        Me.btnSearch.LargeWidth = 100
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'cmbProduct
        '
        Me.cmbProduct.Caption = "نام محصول : "
        Me.cmbProduct.CaptionAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.cmbProduct.Edit = Me.RepositoryItemCheckedComboBoxEdit1
        Me.cmbProduct.Id = 25
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Width = 150
        '
        'RepositoryItemCheckedComboBoxEdit1
        '
        Me.RepositoryItemCheckedComboBoxEdit1.Appearance.Options.UseTextOptions = True
        Me.RepositoryItemCheckedComboBoxEdit1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemCheckedComboBoxEdit1.AppearanceDropDown.Options.UseTextOptions = True
        Me.RepositoryItemCheckedComboBoxEdit1.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.RepositoryItemCheckedComboBoxEdit1.AutoHeight = False
        Me.RepositoryItemCheckedComboBoxEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemCheckedComboBoxEdit1.DataSource = Me.ProductsBindingSource
        Me.RepositoryItemCheckedComboBoxEdit1.DisplayMember = "ProductName"
        Me.RepositoryItemCheckedComboBoxEdit1.Name = "RepositoryItemCheckedComboBoxEdit1"
        Me.RepositoryItemCheckedComboBoxEdit1.NullText = "[انتخاب کنید]"
        Me.RepositoryItemCheckedComboBoxEdit1.SelectAllItemCaption = "(کل)"
        Me.RepositoryItemCheckedComboBoxEdit1.ValueMember = "ProductID"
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
        'btnPrint
        '
        Me.btnPrint.Caption = "چاپ"
        Me.btnPrint.Enabled = False
        Me.btnPrint.Id = 26
        Me.btnPrint.LargeGlyph = Global.pCounter.My.Resources.Resources.Print
        Me.btnPrint.LargeWidth = 100
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1, Me.RibbonPageGroup2})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "گزارشات"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.cmbProduct)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.txtFromDate)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.txtToDate)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnFilter_Yesterday)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnFilter_LastWeek)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnFilter_LastMonth)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.ShowCaptionButton = False
        Me.RibbonPageGroup1.Text = "فیلترها"
        '
        'RibbonPageGroup2
        '
        Me.RibbonPageGroup2.ItemLinks.Add(Me.btnSearch)
        Me.RibbonPageGroup2.ItemLinks.Add(Me.btnPrint)
        Me.RibbonPageGroup2.Name = "RibbonPageGroup2"
        Me.RibbonPageGroup2.ShowCaptionButton = False
        Me.RibbonPageGroup2.Text = "گزارش"
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.Appearance.Options.UseTextOptions = True
        Me.RepositoryItemLookUpEdit1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        Me.RepositoryItemLookUpEdit1.NullText = "[انتخاب کنید]"
        Me.RepositoryItemLookUpEdit1.ShowFooter = False
        Me.RepositoryItemLookUpEdit1.ValueMember = "idShifts"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 504)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(817, 31)
        '
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'gvRptProducts
        '
        Me.gvRptProducts.DataSource = Me.VrptProductsBindingSource
        Me.gvRptProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvRptProducts.Location = New System.Drawing.Point(0, 143)
        Me.gvRptProducts.MainView = Me.xgvRptProducts
        Me.gvRptProducts.MenuManager = Me.RibbonControl
        Me.gvRptProducts.Name = "gvRptProducts"
        Me.gvRptProducts.Size = New System.Drawing.Size(817, 361)
        Me.gvRptProducts.TabIndex = 3
        Me.gvRptProducts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvRptProducts})
        '
        'VrptProductsBindingSource
        '
        Me.VrptProductsBindingSource.DataMember = "vrptProducts"
        Me.VrptProductsBindingSource.DataSource = Me.DsReports
        '
        'DsReports
        '
        Me.DsReports.DataSetName = "dsReports"
        Me.DsReports.EnforceConstraints = False
        Me.DsReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xgvRptProducts
        '
        Me.xgvRptProducts.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvRptProducts.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvRptProducts.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvRptProducts.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvRptProducts.Appearance.Row.Options.UseTextOptions = True
        Me.xgvRptProducts.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvRptProducts.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colpDateTime, Me.colProductName, Me.colLadingBagCount, Me.colStockBagCount, Me.colBagCount, Me.colPreviousStockCount})
        Me.xgvRptProducts.GridControl = Me.gvRptProducts
        Me.xgvRptProducts.GroupCount = 1
        Me.xgvRptProducts.GroupPanelText = "جهت گروه بندی، ستون مورد نظر را بر روی این متن بکشید"
        Me.xgvRptProducts.Name = "xgvRptProducts"
        Me.xgvRptProducts.OptionsBehavior.Editable = False
        Me.xgvRptProducts.OptionsView.AllowCellMerge = True
        Me.xgvRptProducts.OptionsView.ShowDetailButtons = False
        Me.xgvRptProducts.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colpDateTime, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'colpDateTime
        '
        Me.colpDateTime.Caption = "تاریخ"
        Me.colpDateTime.FieldName = "pDateTime"
        Me.colpDateTime.Name = "colpDateTime"
        Me.colpDateTime.Visible = True
        Me.colpDateTime.VisibleIndex = 0
        '
        'colProductName
        '
        Me.colProductName.Caption = "نام محصول"
        Me.colProductName.FieldName = "ProductName"
        Me.colProductName.Name = "colProductName"
        Me.colProductName.Visible = True
        Me.colProductName.VisibleIndex = 0
        '
        'colLadingBagCount
        '
        Me.colLadingBagCount.Caption = "بارگیری"
        Me.colLadingBagCount.FieldName = "LadingBagCount"
        Me.colLadingBagCount.Name = "colLadingBagCount"
        Me.colLadingBagCount.Visible = True
        Me.colLadingBagCount.VisibleIndex = 2
        '
        'colStockBagCount
        '
        Me.colStockBagCount.Caption = "انبار"
        Me.colStockBagCount.FieldName = "StockBagCount"
        Me.colStockBagCount.Name = "colStockBagCount"
        Me.colStockBagCount.Visible = True
        Me.colStockBagCount.VisibleIndex = 3
        '
        'colBagCount
        '
        Me.colBagCount.Caption = "تعداد کیسه کل"
        Me.colBagCount.FieldName = "BagCount"
        Me.colBagCount.Name = "colBagCount"
        Me.colBagCount.Visible = True
        Me.colBagCount.VisibleIndex = 1
        '
        'colPreviousStockCount
        '
        Me.colPreviousStockCount.Caption = "باقیمانده انبار"
        Me.colPreviousStockCount.FieldName = "PreviousStockCount"
        Me.colPreviousStockCount.Name = "colPreviousStockCount"
        Me.colPreviousStockCount.Visible = True
        Me.colPreviousStockCount.VisibleIndex = 4
        '
        'VrptProductsTableAdapter
        '
        Me.VrptProductsTableAdapter.ClearBeforeFill = True
        '
        'frmRptStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(817, 535)
        Me.Controls.Add(Me.gvRptProducts)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.KeyPreview = True
        Me.Name = "frmRptStock"
        Me.Ribbon = Me.RibbonControl
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "گزارش بر اساس انبار"
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRptProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VrptProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvRptProducts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents BarButtonItem4 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem2 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem3 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents txtFromDate As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents txtToDate As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents btnFilter_Yesterday As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnFilter_LastWeek As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnFilter_LastMonth As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnSearch As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageGroup2 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents cmbProduct As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemCheckedComboBoxEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit
    Friend WithEvents DsSAMAX As pCounter.dsSAMAX
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As pCounter.dsSAMAXTableAdapters.ProductsTableAdapter
    Friend WithEvents btnPrint As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents gvRptProducts As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvRptProducts As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colpDateTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProductName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLadingBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colStockBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents DsReports As pCounter.dsReports
    Friend WithEvents VrptProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VrptProductsTableAdapter As pCounter.dsReportsTableAdapters.vrptProductsTableAdapter
    Friend WithEvents colPreviousStockCount As DevExpress.XtraGrid.Columns.GridColumn


End Class
