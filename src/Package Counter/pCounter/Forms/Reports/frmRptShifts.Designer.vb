<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRptShifts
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
        Me.btnPrint = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RepositoryItemCheckedComboBoxEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.VrptShiftsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsReports = New pCounter.dsReports()
        Me.VrptShiftsTableAdapter = New pCounter.dsReportsTableAdapters.vrptShiftsTableAdapter()
        Me.LayoutControl1 = New DevExpress.XtraLayout.LayoutControl()
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.VrptaveragetimingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAverageSecond = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.lblAverageTime = New System.Windows.Forms.Label()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.lblMinShift = New System.Windows.Forms.Label()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.lblMaxShift = New System.Windows.Forms.Label()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gvRptProducts = New DevExpress.XtraGrid.GridControl()
        Me.xgvRptProducts = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colpDateTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colShiftName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.LayoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.SimpleSeparator1 = New DevExpress.XtraLayout.SimpleSeparator()
        Me.LayoutControlItem1 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem2 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem3 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem4 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colpDateTime1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTotalBagCount = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLineNumber = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Vrpt_averagetimingTableAdapter = New pCounter.dsReportsTableAdapters.vrpt_averagetimingTableAdapter()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VrptShiftsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl1.SuspendLayout()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VrptaveragetimingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gvRptProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgvRptProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SimpleSeparator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.BarButtonItem4, Me.BarButtonItem2, Me.BarButtonItem3, Me.txtFromDate, Me.txtToDate, Me.btnFilter_Yesterday, Me.btnFilter_LastWeek, Me.btnFilter_LastMonth, Me.btnSearch, Me.btnPrint})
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
        'RepositoryItemCheckedComboBoxEdit1
        '
        Me.RepositoryItemCheckedComboBoxEdit1.Appearance.Options.UseTextOptions = True
        Me.RepositoryItemCheckedComboBoxEdit1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.RepositoryItemCheckedComboBoxEdit1.AutoHeight = False
        Me.RepositoryItemCheckedComboBoxEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemCheckedComboBoxEdit1.Name = "RepositoryItemCheckedComboBoxEdit1"
        Me.RepositoryItemCheckedComboBoxEdit1.NullText = "[انتخاب کنید]"
        Me.RepositoryItemCheckedComboBoxEdit1.SelectAllItemCaption = "(کل)"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 495)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(817, 31)
        '
        'VrptShiftsBindingSource
        '
        Me.VrptShiftsBindingSource.DataMember = "vrptShifts"
        Me.VrptShiftsBindingSource.DataSource = Me.DsReports
        '
        'DsReports
        '
        Me.DsReports.DataSetName = "dsReports"
        Me.DsReports.EnforceConstraints = False
        Me.DsReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VrptShiftsTableAdapter
        '
        Me.VrptShiftsTableAdapter.ClearBeforeFill = True
        '
        'LayoutControl1
        '
        Me.LayoutControl1.Controls.Add(Me.GroupControl5)
        Me.LayoutControl1.Controls.Add(Me.GroupControl4)
        Me.LayoutControl1.Controls.Add(Me.GroupControl3)
        Me.LayoutControl1.Controls.Add(Me.GroupControl2)
        Me.LayoutControl1.Controls.Add(Me.GroupControl1)
        Me.LayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl1.Location = New System.Drawing.Point(0, 143)
        Me.LayoutControl1.Name = "LayoutControl1"
        Me.LayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(2383, 193, 250, 350)
        Me.LayoutControl1.OptionsView.RightToLeftMirroringApplied = True
        Me.LayoutControl1.Root = Me.LayoutControlGroup1
        Me.LayoutControl1.Size = New System.Drawing.Size(817, 352)
        Me.LayoutControl1.TabIndex = 6
        Me.LayoutControl1.Text = "LayoutControl1"
        '
        'GroupControl5
        '
        Me.GroupControl5.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl5.AppearanceCaption.Options.UseFont = True
        Me.GroupControl5.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl5.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl5.Controls.Add(Me.GridControl1)
        Me.GroupControl5.Location = New System.Drawing.Point(252, 178)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(553, 162)
        Me.GroupControl5.TabIndex = 13
        Me.GroupControl5.Text = "سرعت بسته بندی"
        '
        'GridControl1
        '
        Me.GridControl1.DataSource = Me.VrptaveragetimingBindingSource
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(2, 20)
        Me.GridControl1.MainView = Me.GridView2
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(549, 140)
        Me.GridControl1.TabIndex = 5
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'VrptaveragetimingBindingSource
        '
        Me.VrptaveragetimingBindingSource.DataMember = "vrpt_averagetiming"
        Me.VrptaveragetimingBindingSource.DataSource = Me.DsReports
        '
        'GridView2
        '
        Me.GridView2.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GridView2.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView2.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.GridView2.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GridView2.Appearance.Row.Options.UseTextOptions = True
        Me.GridView2.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GridView2.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn1, Me.GridColumn2, Me.colAverageSecond, Me.GridColumn3})
        Me.GridView2.GridControl = Me.GridControl1
        Me.GridView2.GroupPanelText = "جهت گروه بندی، ستون مورد نظر را بر روی این متن بکشید"
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsBehavior.Editable = False
        Me.GridView2.OptionsView.AllowCellMerge = True
        Me.GridView2.OptionsView.ShowDetailButtons = False
        Me.GridView2.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.GridColumn1, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'GridColumn1
        '
        Me.GridColumn1.Caption = "تاریخ"
        Me.GridColumn1.FieldName = "pDateTime"
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 0
        '
        'GridColumn2
        '
        Me.GridColumn2.Caption = "سرعت بسته بندی"
        Me.GridColumn2.FieldName = "PackingSpeed"
        Me.GridColumn2.Name = "GridColumn2"
        Me.GridColumn2.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridColumn2.Visible = True
        Me.GridColumn2.VisibleIndex = 2
        '
        'colAverageSecond
        '
        Me.colAverageSecond.Caption = "متوسط زمان هر کیسه"
        Me.colAverageSecond.FieldName = "AverageSecond"
        Me.colAverageSecond.Name = "colAverageSecond"
        Me.colAverageSecond.Visible = True
        Me.colAverageSecond.VisibleIndex = 3
        '
        'GridColumn3
        '
        Me.GridColumn3.Caption = "نام شیفت"
        Me.GridColumn3.FieldName = "ShiftName"
        Me.GridColumn3.Name = "GridColumn3"
        Me.GridColumn3.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridColumn3.Visible = True
        Me.GridColumn3.VisibleIndex = 1
        '
        'GroupControl4
        '
        Me.GroupControl4.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl4.AppearanceCaption.Options.UseFont = True
        Me.GroupControl4.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl4.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl4.Controls.Add(Me.lblAverageTime)
        Me.GroupControl4.Location = New System.Drawing.Point(12, 178)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(236, 162)
        Me.GroupControl4.TabIndex = 12
        Me.GroupControl4.Text = "متوسط زمانی"
        '
        'lblAverageTime
        '
        Me.lblAverageTime.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblAverageTime.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblAverageTime.Location = New System.Drawing.Point(2, 20)
        Me.lblAverageTime.Name = "lblAverageTime"
        Me.lblAverageTime.Size = New System.Drawing.Size(232, 140)
        Me.lblAverageTime.TabIndex = 2
        Me.lblAverageTime.Tag = ""
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl3.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl3.Controls.Add(Me.lblMinShift)
        Me.GroupControl3.Location = New System.Drawing.Point(12, 100)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(236, 74)
        Me.GroupControl3.TabIndex = 11
        Me.GroupControl3.Text = "کم کارترین شیفت"
        '
        'lblMinShift
        '
        Me.lblMinShift.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMinShift.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblMinShift.Location = New System.Drawing.Point(2, 20)
        Me.lblMinShift.Name = "lblMinShift"
        Me.lblMinShift.Size = New System.Drawing.Size(232, 52)
        Me.lblMinShift.TabIndex = 1
        Me.lblMinShift.Tag = ""
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl2.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl2.Controls.Add(Me.lblMaxShift)
        Me.GroupControl2.Location = New System.Drawing.Point(12, 14)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(236, 82)
        Me.GroupControl2.TabIndex = 10
        Me.GroupControl2.Text = "پرکار ترین شیفت"
        '
        'lblMaxShift
        '
        Me.lblMaxShift.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMaxShift.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblMaxShift.Location = New System.Drawing.Point(2, 20)
        Me.lblMaxShift.Name = "lblMaxShift"
        Me.lblMaxShift.Size = New System.Drawing.Size(232, 60)
        Me.lblMaxShift.TabIndex = 0
        Me.lblMaxShift.Tag = ""
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseTextOptions = True
        Me.GroupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.GroupControl1.Controls.Add(Me.gvRptProducts)
        Me.GroupControl1.Location = New System.Drawing.Point(252, 14)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(553, 160)
        Me.GroupControl1.TabIndex = 9
        Me.GroupControl1.Text = "بر اساس شیفت بسته بندی"
        '
        'gvRptProducts
        '
        Me.gvRptProducts.DataSource = Me.VrptShiftsBindingSource
        Me.gvRptProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvRptProducts.Location = New System.Drawing.Point(2, 20)
        Me.gvRptProducts.MainView = Me.xgvRptProducts
        Me.gvRptProducts.Name = "gvRptProducts"
        Me.gvRptProducts.Size = New System.Drawing.Size(549, 138)
        Me.gvRptProducts.TabIndex = 4
        Me.gvRptProducts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xgvRptProducts})
        '
        'xgvRptProducts
        '
        Me.xgvRptProducts.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xgvRptProducts.Appearance.HeaderPanel.Options.UseFont = True
        Me.xgvRptProducts.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.xgvRptProducts.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvRptProducts.Appearance.Row.Options.UseTextOptions = True
        Me.xgvRptProducts.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xgvRptProducts.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colpDateTime, Me.colBagCount, Me.colShiftName})
        Me.xgvRptProducts.GridControl = Me.gvRptProducts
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
        'colBagCount
        '
        Me.colBagCount.Caption = "تعداد کیسه کل"
        Me.colBagCount.FieldName = "TotalBagCount"
        Me.colBagCount.Name = "colBagCount"
        Me.colBagCount.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.colBagCount.Visible = True
        Me.colBagCount.VisibleIndex = 2
        '
        'colShiftName
        '
        Me.colShiftName.Caption = "نام شیفت"
        Me.colShiftName.FieldName = "ShiftName"
        Me.colShiftName.Name = "colShiftName"
        Me.colShiftName.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.colShiftName.Visible = True
        Me.colShiftName.VisibleIndex = 1
        '
        'LayoutControlGroup1
        '
        Me.LayoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup1.GroupBordersVisible = False
        Me.LayoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.SimpleSeparator1, Me.LayoutControlItem1, Me.LayoutControlItem2, Me.LayoutControlItem3, Me.LayoutControlItem4, Me.LayoutControlItem5})
        Me.LayoutControlGroup1.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup1.Name = "Root"
        Me.LayoutControlGroup1.Size = New System.Drawing.Size(817, 352)
        Me.LayoutControlGroup1.TextVisible = False
        '
        'SimpleSeparator1
        '
        Me.SimpleSeparator1.AllowHotTrack = False
        Me.SimpleSeparator1.Location = New System.Drawing.Point(0, 0)
        Me.SimpleSeparator1.Name = "SimpleSeparator1"
        Me.SimpleSeparator1.Size = New System.Drawing.Size(797, 2)
        '
        'LayoutControlItem1
        '
        Me.LayoutControlItem1.Control = Me.GroupControl1
        Me.LayoutControlItem1.Location = New System.Drawing.Point(240, 2)
        Me.LayoutControlItem1.Name = "LayoutControlItem1"
        Me.LayoutControlItem1.Size = New System.Drawing.Size(557, 164)
        Me.LayoutControlItem1.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem1.TextVisible = False
        '
        'LayoutControlItem2
        '
        Me.LayoutControlItem2.Control = Me.GroupControl2
        Me.LayoutControlItem2.Location = New System.Drawing.Point(0, 2)
        Me.LayoutControlItem2.Name = "LayoutControlItem2"
        Me.LayoutControlItem2.Size = New System.Drawing.Size(240, 86)
        Me.LayoutControlItem2.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem2.TextVisible = False
        '
        'LayoutControlItem3
        '
        Me.LayoutControlItem3.Control = Me.GroupControl3
        Me.LayoutControlItem3.Location = New System.Drawing.Point(0, 88)
        Me.LayoutControlItem3.Name = "LayoutControlItem3"
        Me.LayoutControlItem3.Size = New System.Drawing.Size(240, 78)
        Me.LayoutControlItem3.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem3.TextVisible = False
        '
        'LayoutControlItem4
        '
        Me.LayoutControlItem4.Control = Me.GroupControl4
        Me.LayoutControlItem4.Location = New System.Drawing.Point(0, 166)
        Me.LayoutControlItem4.Name = "LayoutControlItem4"
        Me.LayoutControlItem4.Size = New System.Drawing.Size(240, 166)
        Me.LayoutControlItem4.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem4.TextVisible = False
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.Control = Me.GroupControl5
        Me.LayoutControlItem5.Location = New System.Drawing.Point(240, 166)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Size = New System.Drawing.Size(557, 166)
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(0, 0)
        Me.LayoutControlItem5.TextVisible = False
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'colpDateTime1
        '
        Me.colpDateTime1.Caption = "تاریخ"
        Me.colpDateTime1.FieldName = "pDateTime"
        Me.colpDateTime1.Name = "colpDateTime1"
        Me.colpDateTime1.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.colpDateTime1.Visible = True
        Me.colpDateTime1.VisibleIndex = 1
        '
        'colTotalBagCount
        '
        Me.colTotalBagCount.Caption = "تعداد کل کیسه"
        Me.colTotalBagCount.FieldName = "TotalBagCount"
        Me.colTotalBagCount.Name = "colTotalBagCount"
        Me.colTotalBagCount.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.[False]
        Me.colTotalBagCount.Visible = True
        Me.colTotalBagCount.VisibleIndex = 2
        '
        'colLineNumber
        '
        Me.colLineNumber.Caption = "شماره خط"
        Me.colLineNumber.FieldName = "LineNumber"
        Me.colLineNumber.Name = "colLineNumber"
        Me.colLineNumber.Visible = True
        Me.colLineNumber.VisibleIndex = 0
        '
        'Vrpt_averagetimingTableAdapter
        '
        Me.Vrpt_averagetimingTableAdapter.ClearBeforeFill = True
        '
        'frmRptShifts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(817, 526)
        Me.Controls.Add(Me.LayoutControl1)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.KeyPreview = True
        Me.Name = "frmRptShifts"
        Me.Ribbon = Me.RibbonControl
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "گزارش راندمان شیفت های کاری"
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckedComboBoxEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VrptShiftsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl1.ResumeLayout(False)
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VrptaveragetimingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gvRptProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgvRptProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SimpleSeparator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents RepositoryItemCheckedComboBoxEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit
    Friend WithEvents btnPrint As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents DsReports As pCounter.dsReports
    Friend WithEvents VrptShiftsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VrptShiftsTableAdapter As pCounter.dsReportsTableAdapters.vrptShiftsTableAdapter
    Friend WithEvents LayoutControl1 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents LayoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gvRptProducts As DevExpress.XtraGrid.GridControl
    Friend WithEvents xgvRptProducts As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colpDateTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colShiftName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SimpleSeparator1 As DevExpress.XtraLayout.SimpleSeparator
    Friend WithEvents LayoutControlItem1 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem2 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem3 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lblMinShift As System.Windows.Forms.Label
    Friend WithEvents lblMaxShift As System.Windows.Forms.Label
    Friend WithEvents colpDateTime1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTotalBagCount As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLineNumber As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LayoutControlItem4 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents lblAverageTime As System.Windows.Forms.Label
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents VrptaveragetimingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Vrpt_averagetimingTableAdapter As pCounter.dsReportsTableAdapters.vrpt_averagetimingTableAdapter
    Friend WithEvents colAverageSecond As DevExpress.XtraGrid.Columns.GridColumn


End Class
