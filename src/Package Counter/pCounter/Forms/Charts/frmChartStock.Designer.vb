<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChartStock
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
        Dim XyDiagram1 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram()
        Dim Series1 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim Series2 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim XyDiagram2 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram()
        Dim Series3 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim Series4 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim XyDiagram3 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram()
        Dim XyDiagram4 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram()
        Me.VrptProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsReports = New pCounter.dsReports()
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
        Me.btnPrint = New DevExpress.XtraBars.BarButtonItem()
        Me.cmbProduct = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemCheckedComboBoxEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit()
        Me.ProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New pCounter.dsSAMAX()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.ProductsTableAdapter = New pCounter.dsSAMAXTableAdapters.ProductsTableAdapter()
        Me.LayoutControl1 = New DevExpress.XtraLayout.LayoutControl()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.ChartControl2 = New DevExpress.XtraCharts.ChartControl()
        Me.VrptProductsTableAdapter = New pCounter.dsReportsTableAdapters.vrptProductsTableAdapter()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.ChartControl3 = New DevExpress.XtraCharts.ChartControl()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.ChartControl4 = New DevExpress.XtraCharts.ChartControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.ChartControl1 = New DevExpress.XtraCharts.ChartControl()
        Me.LayoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.BarEditItem1 = New DevExpress.XtraBars.BarEditItem()
        CType(Me.VrptProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl1.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.ChartControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.ChartControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.ChartControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.BarButtonItem4, Me.BarButtonItem2, Me.BarButtonItem3, Me.txtFromDate, Me.txtToDate, Me.btnFilter_Yesterday, Me.btnFilter_LastWeek, Me.btnFilter_LastMonth, Me.btnSearch, Me.btnPrint, Me.cmbProduct})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 27
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemTextEdit1, Me.RepositoryItemTextEdit2, Me.RepositoryItemCheckedComboBoxEdit1})
        Me.RibbonControl.Size = New System.Drawing.Size(672, 143)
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
        'btnPrint
        '
        Me.btnPrint.Caption = "چاپ"
        Me.btnPrint.Enabled = False
        Me.btnPrint.Id = 25
        Me.btnPrint.LargeGlyph = Global.pCounter.My.Resources.Resources.Print
        Me.btnPrint.LargeWidth = 100
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'cmbProduct
        '
        Me.cmbProduct.Caption = "نام محصول : "
        Me.cmbProduct.CaptionAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.cmbProduct.Edit = Me.RepositoryItemCheckedComboBoxEdit1
        Me.cmbProduct.Id = 26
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
        Me.RepositoryItemLookUpEdit1.DataSource = Me.ProductsBindingSource
        Me.RepositoryItemLookUpEdit1.DisplayMember = "ProductName"
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        Me.RepositoryItemLookUpEdit1.NullText = "[انتخاب کنید]"
        Me.RepositoryItemLookUpEdit1.ShowFooter = False
        Me.RepositoryItemLookUpEdit1.ValueMember = "ProductID"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 504)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(672, 31)
        '
        'ProductsTableAdapter
        '
        Me.ProductsTableAdapter.ClearBeforeFill = True
        '
        'LayoutControl1
        '
        Me.LayoutControl1.Controls.Add(Me.GroupControl3)
        Me.LayoutControl1.Controls.Add(Me.GroupControl2)
        Me.LayoutControl1.Controls.Add(Me.GroupControl4)
        Me.LayoutControl1.Controls.Add(Me.GroupControl1)
        Me.LayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl1.Location = New System.Drawing.Point(0, 143)
        Me.LayoutControl1.Name = "LayoutControl1"
        Me.LayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(928, 280, 250, 350)
        Me.LayoutControl1.OptionsView.RightToLeftMirroringApplied = True
        Me.LayoutControl1.Root = Me.LayoutControlGroup1
        Me.LayoutControl1.Size = New System.Drawing.Size(672, 361)
        Me.LayoutControl1.TabIndex = 8
        Me.LayoutControl1.Text = "LayoutControl1"
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl3.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl3.Controls.Add(Me.ChartControl2)
        Me.GroupControl3.Location = New System.Drawing.Point(12, 186)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(322, 163)
        Me.GroupControl3.TabIndex = 11
        Me.GroupControl3.Text = "نمودار بارگیری - انبار بر اساس تاریخ"
        '
        'ChartControl2
        '
        Me.ChartControl2.DataAdapter = Me.VrptProductsTableAdapter
        Me.ChartControl2.DataSource = Me.DsReports.vrptProducts
        XyDiagram1.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram1.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl2.Diagram = XyDiagram1
        Me.ChartControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl2.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center
        Me.ChartControl2.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.BottomOutside
        Me.ChartControl2.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight
        Me.ChartControl2.Location = New System.Drawing.Point(2, 20)
        Me.ChartControl2.Name = "ChartControl2"
        Me.ChartControl2.PaletteBaseColorNumber = 1
        Series1.ArgumentDataMember = "pDateTime"
        Series1.DataSource = Me.VrptProductsBindingSource
        Series1.Name = "بارگیری"
        Series1.SummaryFunction = "SUM([LadingBagCount])"
        Series2.ArgumentDataMember = "pDateTime"
        Series2.DataSource = Me.VrptProductsBindingSource
        Series2.Name = "انبار"
        Series2.SummaryFunction = "SUM([StockBagCount])"
        Me.ChartControl2.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series1, Series2}
        Me.ChartControl2.Size = New System.Drawing.Size(318, 141)
        Me.ChartControl2.TabIndex = 10
        '
        'VrptProductsTableAdapter
        '
        Me.VrptProductsTableAdapter.ClearBeforeFill = True
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.ChartControl3)
        Me.GroupControl2.Location = New System.Drawing.Point(338, 186)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(322, 163)
        Me.GroupControl2.TabIndex = 10
        Me.GroupControl2.Text = "نمودار بارگیری - انبار بر اساس محصول"
        '
        'ChartControl3
        '
        Me.ChartControl3.DataSource = Me.VrptProductsBindingSource
        XyDiagram2.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram2.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl3.Diagram = XyDiagram2
        Me.ChartControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl3.Legend.Direction = DevExpress.XtraCharts.LegendDirection.BottomToTop
        Me.ChartControl3.Location = New System.Drawing.Point(2, 20)
        Me.ChartControl3.Name = "ChartControl3"
        Series3.ArgumentDataMember = "ProductName"
        Series3.Name = "بارگیری"
        Series3.SummaryFunction = "SUM([LadingBagCount])"
        Series4.ArgumentDataMember = "ProductName"
        Series4.Name = "انبار"
        Series4.SummaryFunction = "SUM([StockBagCount])"
        Me.ChartControl3.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series3, Series4}
        Me.ChartControl3.Size = New System.Drawing.Size(318, 141)
        Me.ChartControl3.TabIndex = 0
        '
        'GroupControl4
        '
        Me.GroupControl4.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl4.AppearanceCaption.Options.UseFont = True
        Me.GroupControl4.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl4.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl4.Controls.Add(Me.ChartControl4)
        Me.GroupControl4.Location = New System.Drawing.Point(12, 12)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(322, 170)
        Me.GroupControl4.TabIndex = 9
        Me.GroupControl4.Text = "نمودار موجودی انبار"
        '
        'ChartControl4
        '
        Me.ChartControl4.AppearanceNameSerializable = "Light"
        Me.ChartControl4.DataAdapter = Me.VrptProductsTableAdapter
        Me.ChartControl4.DataSource = Me.VrptProductsBindingSource
        XyDiagram3.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram3.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl4.Diagram = XyDiagram3
        Me.ChartControl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl4.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center
        Me.ChartControl4.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.BottomOutside
        Me.ChartControl4.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight
        Me.ChartControl4.Legend.Visibility = DevExpress.Utils.DefaultBoolean.[True]
        Me.ChartControl4.Location = New System.Drawing.Point(2, 20)
        Me.ChartControl4.Name = "ChartControl4"
        Me.ChartControl4.PaletteBaseColorNumber = 6
        Me.ChartControl4.PaletteName = "Civic"
        Me.ChartControl4.SeriesDataMember = "ProductName"
        Me.ChartControl4.SeriesSerializable = New DevExpress.XtraCharts.Series(-1) {}
        Me.ChartControl4.SeriesTemplate.ArgumentDataMember = "pDateTime"
        Me.ChartControl4.SeriesTemplate.SummaryFunction = "SUM([PreviousStockCount])"
        Me.ChartControl4.Size = New System.Drawing.Size(318, 148)
        Me.ChartControl4.TabIndex = 10
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.ChartControl1)
        Me.GroupControl1.Location = New System.Drawing.Point(338, 12)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(322, 170)
        Me.GroupControl1.TabIndex = 8
        Me.GroupControl1.Text = "نمودار تعداد کل"
        '
        'ChartControl1
        '
        Me.ChartControl1.AppearanceNameSerializable = "Light"
        Me.ChartControl1.DataAdapter = Me.VrptProductsTableAdapter
        Me.ChartControl1.DataSource = Me.VrptProductsBindingSource
        XyDiagram4.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram4.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl1.Diagram = XyDiagram4
        Me.ChartControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl1.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center
        Me.ChartControl1.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.BottomOutside
        Me.ChartControl1.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight
        Me.ChartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.[True]
        Me.ChartControl1.Location = New System.Drawing.Point(2, 20)
        Me.ChartControl1.Name = "ChartControl1"
        Me.ChartControl1.PaletteBaseColorNumber = 6
        Me.ChartControl1.PaletteName = "Blue"
        Me.ChartControl1.SeriesDataMember = "ProductName"
        Me.ChartControl1.SeriesSerializable = New DevExpress.XtraCharts.Series(-1) {}
        Me.ChartControl1.SeriesTemplate.ArgumentDataMember = "pDateTime"
        Me.ChartControl1.SeriesTemplate.SummaryFunction = "SUM([BagCount])"
        Me.ChartControl1.Size = New System.Drawing.Size(318, 148)
        Me.ChartControl1.TabIndex = 9
        '
        'LayoutControlGroup1
        '
        Me.LayoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup1.GroupBordersVisible = False
        Me.LayoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlItem1, Me.LayoutControlItem4, Me.LayoutControlItem2, Me.LayoutControlItem3})
        Me.LayoutControlGroup1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup1.Name = "Root"
        Me.LayoutControlGroup1.Size = New System.Drawing.Size(672, 361)
        Me.LayoutControlGroup1.TextVisible = False
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.GroupControl1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(326, 0)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(326, 174)
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.Control = Me.GroupControl4
        Me.LayoutControlItem4.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Size = New System.Drawing.Size(326, 174)
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem4.TextVisible = False
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.GroupControl2
        Me.LayoutControlItem2.Location = New System.Drawing.Point(326, 174)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(326, 167)
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem2.TextVisible = False
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.GroupControl3
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 174)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Size = New System.Drawing.Size(326, 167)
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem3.TextVisible = False
        '
        'BarEditItem1
        '
        Me.BarEditItem1.Caption = "نام محصول : "
        Me.BarEditItem1.CaptionAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.BarEditItem1.Edit = Nothing
        Me.BarEditItem1.Id = 25
        Me.BarEditItem1.Name = "BarEditItem1"
        Me.BarEditItem1.Width = 150
        '
        'frmChartStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(672, 535)
        Me.Controls.Add(Me.LayoutControl1)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.KeyPreview = True
        Me.Name = "frmChartStock"
        Me.Ribbon = Me.RibbonControl
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "نمودار بر اساس انبار"
        CType(Me.VrptProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl1.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(XyDiagram2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        CType(XyDiagram3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(XyDiagram4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DsSAMAX As pCounter.dsSAMAX
    Friend WithEvents ProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductsTableAdapter As pCounter.dsSAMAXTableAdapters.ProductsTableAdapter
    Friend WithEvents btnPrint As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents LayoutControl1 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LayoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ChartControl1 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents VrptProductsTableAdapter As pCounter.dsReportsTableAdapters.vrptProductsTableAdapter
    Friend WithEvents DsReports As pCounter.dsReports
    Friend WithEvents VrptProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents cmbProduct As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemCheckedComboBoxEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit
    Friend WithEvents BarEditItem1 As DevExpress.XtraBars.BarEditItem
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents ChartControl3 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents ChartControl2 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents ChartControl4 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem


End Class
