<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSyncToDB = New DevExpress.XtraBars.BarButtonItem()
        Me.btnDBSettings = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRptProducts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRptStock = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRptShifts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSaleReceipts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnShiftSetting = New DevExpress.XtraBars.BarButtonItem()
        Me.btnChartProducts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnChartStock = New DevExpress.XtraBars.BarButtonItem()
        Me.btnChartShifts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnLostBags = New DevExpress.XtraBars.BarButtonItem()
        Me.btnProducts = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSilos = New DevExpress.XtraBars.BarButtonItem()
        Me.lblCurrentUser = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem1 = New DevExpress.XtraBars.BarStaticItem()
        Me.btnChangePassword = New DevExpress.XtraBars.BarButtonItem()
        Me.BarStaticItem2 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarHeaderItem1 = New DevExpress.XtraBars.BarHeaderItem()
        Me.BarStaticItem3 = New DevExpress.XtraBars.BarStaticItem()
        Me.btnLogout = New DevExpress.XtraBars.BarButtonItem()
        Me.btnBackup = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRestore = New DevExpress.XtraBars.BarButtonItem()
        Me.btnUserManager = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPriviligesManager = New DevExpress.XtraBars.BarButtonItem()
        Me.rpSchematic = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.pgSchematic = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.pgDatabase = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.pgDataEntry = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.pgDefinitions = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpReports = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.pgRptTables = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.pgRptChart = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpSettings = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.pgDatabaseOperations = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.pgUserManager = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RepositoryItemPictureEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.BackstageViewTabItem1 = New DevExpress.XtraBars.Ribbon.BackstageViewTabItem()
        Me.BackstageViewTabItem2 = New DevExpress.XtraBars.Ribbon.BackstageViewTabItem()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.RibbonPage2 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.BarButtonItem2 = New DevExpress.XtraBars.BarButtonItem()
        Me.XtraTabbedMdiManager1 = New DevExpress.XtraTabbedMdi.XtraTabbedMdiManager()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemPictureEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ApplicationIcon = Global.pCounter.My.Resources.Resources.pCounter
        Me.RibbonControl.AutoSaveLayoutToXmlPath = "MainformSettings.xml"
        Me.RibbonControl.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.BarButtonItem1, Me.btnSyncToDB, Me.btnDBSettings, Me.btnRptProducts, Me.btnRptStock, Me.btnRptShifts, Me.btnSaleReceipts, Me.btnShiftSetting, Me.btnChartProducts, Me.btnChartStock, Me.btnChartShifts, Me.btnLostBags, Me.btnProducts, Me.btnSilos, Me.lblCurrentUser, Me.BarStaticItem1, Me.btnChangePassword, Me.BarStaticItem2, Me.BarHeaderItem1, Me.BarStaticItem3, Me.btnLogout, Me.btnBackup, Me.btnRestore, Me.btnUserManager, Me.btnPriviligesManager})
        Me.RibbonControl.ItemsVertAlign = DevExpress.Utils.VertAlignment.Center
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 36
        Me.RibbonControl.MdiMergeStyle = DevExpress.XtraBars.Ribbon.RibbonMdiMergeStyle.Always
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.rpSchematic, Me.rpReports, Me.rpSettings})
        Me.RibbonControl.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemPictureEdit1})
        Me.RibbonControl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013
        Me.RibbonControl.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RibbonControl.Size = New System.Drawing.Size(980, 143)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        Me.RibbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "تصویر پس زمینه"
        Me.BarButtonItem1.CategoryGuid = New System.Guid("6ffddb2b-9015-4d97-a4c1-91613e0ef537")
        Me.BarButtonItem1.Id = 1
        Me.BarButtonItem1.Name = "BarButtonItem1"
        '
        'btnSyncToDB
        '
        Me.btnSyncToDB.Caption = "همگام سازی با بانک اطلاعاتی"
        Me.btnSyncToDB.Id = 6
        Me.btnSyncToDB.LargeGlyph = CType(resources.GetObject("btnSyncToDB.LargeGlyph"), System.Drawing.Image)
        Me.btnSyncToDB.Name = "btnSyncToDB"
        Me.btnSyncToDB.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnDBSettings
        '
        Me.btnDBSettings.Caption = "تنظیمات بانک اطلاعاتی"
        Me.btnDBSettings.Enabled = False
        Me.btnDBSettings.Id = 7
        Me.btnDBSettings.LargeGlyph = Global.pCounter.My.Resources.Resources.DatabaseSetting
        Me.btnDBSettings.Name = "btnDBSettings"
        Me.btnDBSettings.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnRptProducts
        '
        Me.btnRptProducts.Caption = "گزارش محصولات"
        Me.btnRptProducts.Id = 9
        Me.btnRptProducts.LargeGlyph = Global.pCounter.My.Resources.Resources.Product
        Me.btnRptProducts.Name = "btnRptProducts"
        Me.btnRptProducts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnRptStock
        '
        Me.btnRptStock.Caption = "گزارش انبار"
        Me.btnRptStock.Id = 10
        Me.btnRptStock.LargeGlyph = Global.pCounter.My.Resources.Resources.Stock
        Me.btnRptStock.Name = "btnRptStock"
        Me.btnRptStock.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnRptShifts
        '
        Me.btnRptShifts.Caption = "گزارش راندمان شیفت کاری"
        Me.btnRptShifts.Id = 11
        Me.btnRptShifts.LargeGlyph = Global.pCounter.My.Resources.Resources.Efficiency
        Me.btnRptShifts.Name = "btnRptShifts"
        Me.btnRptShifts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnSaleReceipts
        '
        Me.btnSaleReceipts.Caption = "ثبت حوالجات فروش"
        Me.btnSaleReceipts.Id = 12
        Me.btnSaleReceipts.LargeGlyph = Global.pCounter.My.Resources.Resources.SaleReceipt
        Me.btnSaleReceipts.Name = "btnSaleReceipts"
        Me.btnSaleReceipts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnShiftSetting
        '
        Me.btnShiftSetting.Caption = "تنظیم شیفت های کاری"
        Me.btnShiftSetting.Id = 13
        Me.btnShiftSetting.LargeGlyph = Global.pCounter.My.Resources.Resources.ShiftSetting
        Me.btnShiftSetting.Name = "btnShiftSetting"
        Me.btnShiftSetting.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnChartProducts
        '
        Me.btnChartProducts.Caption = "نمودار محصولات"
        Me.btnChartProducts.Id = 14
        Me.btnChartProducts.LargeGlyph = Global.pCounter.My.Resources.Resources.ProductChart
        Me.btnChartProducts.Name = "btnChartProducts"
        Me.btnChartProducts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnChartStock
        '
        Me.btnChartStock.Caption = "نمودار انبار"
        Me.btnChartStock.Id = 15
        Me.btnChartStock.LargeGlyph = Global.pCounter.My.Resources.Resources.StockChart
        Me.btnChartStock.Name = "btnChartStock"
        Me.btnChartStock.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnChartShifts
        '
        Me.btnChartShifts.Caption = "نمودار راندمان شیفت های کاری"
        Me.btnChartShifts.Id = 16
        Me.btnChartShifts.LargeGlyph = Global.pCounter.My.Resources.Resources.EfficiencyChart
        Me.btnChartShifts.Name = "btnChartShifts"
        Me.btnChartShifts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnLostBags
        '
        Me.btnLostBags.Caption = "خطاهای بسته بندی"
        Me.btnLostBags.Id = 17
        Me.btnLostBags.LargeGlyph = CType(resources.GetObject("btnLostBags.LargeGlyph"), System.Drawing.Image)
        Me.btnLostBags.Name = "btnLostBags"
        Me.btnLostBags.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnProducts
        '
        Me.btnProducts.Caption = "محصولات"
        Me.btnProducts.Id = 18
        Me.btnProducts.LargeGlyph = Global.pCounter.My.Resources.Resources.Products
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnSilos
        '
        Me.btnSilos.Caption = "سیلوها"
        Me.btnSilos.Id = 19
        Me.btnSilos.LargeGlyph = Global.pCounter.My.Resources.Resources.Silos
        Me.btnSilos.Name = "btnSilos"
        Me.btnSilos.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'lblCurrentUser
        '
        Me.lblCurrentUser.Caption = "[ ]"
        Me.lblCurrentUser.Id = 20
        Me.lblCurrentUser.Name = "lblCurrentUser"
        Me.lblCurrentUser.Tag = True
        Me.lblCurrentUser.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'BarStaticItem1
        '
        Me.BarStaticItem1.Caption = " | "
        Me.BarStaticItem1.Id = 23
        Me.BarStaticItem1.Name = "BarStaticItem1"
        Me.BarStaticItem1.Tag = True
        Me.BarStaticItem1.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'btnChangePassword
        '
        Me.btnChangePassword.Caption = "تغییر کلمه عبور"
        Me.btnChangePassword.Glyph = CType(resources.GetObject("btnChangePassword.Glyph"), System.Drawing.Image)
        Me.btnChangePassword.Id = 24
        Me.btnChangePassword.Name = "btnChangePassword"
        Me.btnChangePassword.Tag = True
        '
        'BarStaticItem2
        '
        Me.BarStaticItem2.Glyph = CType(resources.GetObject("BarStaticItem2.Glyph"), System.Drawing.Image)
        Me.BarStaticItem2.Id = 26
        Me.BarStaticItem2.Name = "BarStaticItem2"
        Me.BarStaticItem2.Tag = True
        Me.BarStaticItem2.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'BarHeaderItem1
        '
        Me.BarHeaderItem1.Caption = "کاربر فعلی : "
        Me.BarHeaderItem1.Id = 27
        Me.BarHeaderItem1.Name = "BarHeaderItem1"
        Me.BarHeaderItem1.Tag = True
        '
        'BarStaticItem3
        '
        Me.BarStaticItem3.Caption = " | "
        Me.BarStaticItem3.Id = 28
        Me.BarStaticItem3.Name = "BarStaticItem3"
        Me.BarStaticItem3.Tag = True
        Me.BarStaticItem3.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'btnLogout
        '
        Me.btnLogout.Caption = "خروج از حساب کاربری"
        Me.btnLogout.Glyph = CType(resources.GetObject("btnLogout.Glyph"), System.Drawing.Image)
        Me.btnLogout.Id = 29
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Tag = True
        '
        'btnBackup
        '
        Me.btnBackup.Caption = "تهیه پشتیبان"
        Me.btnBackup.Id = 30
        Me.btnBackup.LargeGlyph = Global.pCounter.My.Resources.Resources.DBBackup
        Me.btnBackup.Name = "btnBackup"
        Me.btnBackup.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnRestore
        '
        Me.btnRestore.Caption = "بازگردانی پشتیبان"
        Me.btnRestore.Id = 31
        Me.btnRestore.LargeGlyph = Global.pCounter.My.Resources.Resources.DBRestore
        Me.btnRestore.Name = "btnRestore"
        Me.btnRestore.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnUserManager
        '
        Me.btnUserManager.Caption = "عملیات کاربران"
        Me.btnUserManager.Id = 32
        Me.btnUserManager.LargeGlyph = Global.pCounter.My.Resources.Resources.UserManager
        Me.btnUserManager.Name = "btnUserManager"
        Me.btnUserManager.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'btnPriviligesManager
        '
        Me.btnPriviligesManager.Caption = "سطوح دسترسی"
        Me.btnPriviligesManager.Id = 33
        Me.btnPriviligesManager.LargeGlyph = Global.pCounter.My.Resources.Resources.UserPriviliges
        Me.btnPriviligesManager.Name = "btnPriviligesManager"
        Me.btnPriviligesManager.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large
        '
        'rpSchematic
        '
        Me.rpSchematic.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.pgSchematic, Me.pgDatabase, Me.pgDataEntry, Me.pgDefinitions})
        Me.rpSchematic.Name = "rpSchematic"
        Me.rpSchematic.Text = "نمایش شماتیک"
        '
        'pgSchematic
        '
        Me.pgSchematic.AllowTextClipping = False
        Me.pgSchematic.Name = "pgSchematic"
        Me.pgSchematic.ShowCaptionButton = False
        Me.pgSchematic.Text = "شماتیک"
        '
        'pgDatabase
        '
        Me.pgDatabase.AllowTextClipping = False
        Me.pgDatabase.ItemLinks.Add(Me.btnSyncToDB)
        Me.pgDatabase.ItemLinks.Add(Me.btnDBSettings)
        Me.pgDatabase.Name = "pgDatabase"
        Me.pgDatabase.ShowCaptionButton = False
        Me.pgDatabase.Text = "بانک اطلاعاتی"
        '
        'pgDataEntry
        '
        Me.pgDataEntry.AllowTextClipping = False
        Me.pgDataEntry.ItemLinks.Add(Me.btnSaleReceipts)
        Me.pgDataEntry.ItemLinks.Add(Me.btnLostBags)
        Me.pgDataEntry.Name = "pgDataEntry"
        Me.pgDataEntry.ShowCaptionButton = False
        Me.pgDataEntry.Text = "ورود اطلاعات"
        '
        'pgDefinitions
        '
        Me.pgDefinitions.AllowTextClipping = False
        Me.pgDefinitions.ItemLinks.Add(Me.btnSilos)
        Me.pgDefinitions.ItemLinks.Add(Me.btnShiftSetting)
        Me.pgDefinitions.ItemLinks.Add(Me.btnProducts)
        Me.pgDefinitions.Name = "pgDefinitions"
        Me.pgDefinitions.ShowCaptionButton = False
        Me.pgDefinitions.Text = "ثبت و ویرایش پیش تعاریف"
        '
        'rpReports
        '
        Me.rpReports.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.pgRptTables, Me.pgRptChart})
        Me.rpReports.Name = "rpReports"
        Me.rpReports.Text = "گزارشات"
        '
        'pgRptTables
        '
        Me.pgRptTables.AllowTextClipping = False
        Me.pgRptTables.ItemLinks.Add(Me.btnRptProducts)
        Me.pgRptTables.ItemLinks.Add(Me.btnRptStock)
        Me.pgRptTables.ItemLinks.Add(Me.btnRptShifts)
        Me.pgRptTables.Name = "pgRptTables"
        Me.pgRptTables.ShowCaptionButton = False
        Me.pgRptTables.Text = "جداول اطلاعاتی"
        '
        'pgRptChart
        '
        Me.pgRptChart.AllowTextClipping = False
        Me.pgRptChart.ItemLinks.Add(Me.btnChartProducts)
        Me.pgRptChart.ItemLinks.Add(Me.btnChartStock)
        Me.pgRptChart.ItemLinks.Add(Me.btnChartShifts)
        Me.pgRptChart.Name = "pgRptChart"
        Me.pgRptChart.ShowCaptionButton = False
        Me.pgRptChart.Text = "نمودارهای مدیریتی"
        '
        'rpSettings
        '
        Me.rpSettings.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.pgDatabaseOperations, Me.pgUserManager})
        Me.rpSettings.Name = "rpSettings"
        Me.rpSettings.Text = "تنظیمات مدیریتی"
        '
        'pgDatabaseOperations
        '
        Me.pgDatabaseOperations.ItemLinks.Add(Me.btnBackup)
        Me.pgDatabaseOperations.ItemLinks.Add(Me.btnRestore)
        Me.pgDatabaseOperations.Name = "pgDatabaseOperations"
        Me.pgDatabaseOperations.ShowCaptionButton = False
        Me.pgDatabaseOperations.Text = "عملیات بانک اطلاعاتی"
        '
        'pgUserManager
        '
        Me.pgUserManager.ItemLinks.Add(Me.btnUserManager)
        Me.pgUserManager.ItemLinks.Add(Me.btnPriviligesManager)
        Me.pgUserManager.Name = "pgUserManager"
        Me.pgUserManager.ShowCaptionButton = False
        Me.pgUserManager.Text = "کاربران و سطوح دسترسی"
        '
        'RepositoryItemPictureEdit1
        '
        Me.RepositoryItemPictureEdit1.Name = "RepositoryItemPictureEdit1"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.ItemLinks.Add(Me.btnLogout)
        Me.RibbonStatusBar.ItemLinks.Add(Me.BarStaticItem3)
        Me.RibbonStatusBar.ItemLinks.Add(Me.btnChangePassword)
        Me.RibbonStatusBar.ItemLinks.Add(Me.BarStaticItem1)
        Me.RibbonStatusBar.ItemLinks.Add(Me.lblCurrentUser)
        Me.RibbonStatusBar.ItemLinks.Add(Me.BarHeaderItem1)
        Me.RibbonStatusBar.ItemLinks.Add(Me.BarStaticItem2)
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 537)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(980, 31)
        '
        'BackstageViewTabItem1
        '
        Me.BackstageViewTabItem1.Caption = "BackstageViewTabItem1"
        Me.BackstageViewTabItem1.Name = "BackstageViewTabItem1"
        Me.BackstageViewTabItem1.Selected = False
        '
        'BackstageViewTabItem2
        '
        Me.BackstageViewTabItem2.Caption = "BackstageViewTabItem2"
        Me.BackstageViewTabItem2.Name = "BackstageViewTabItem2"
        Me.BackstageViewTabItem2.Selected = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'RibbonPage2
        '
        Me.RibbonPage2.Name = "RibbonPage2"
        Me.RibbonPage2.Text = "RibbonPage2"
        '
        'RibbonPageGroup2
        '
        Me.RibbonPageGroup2.Name = "RibbonPageGroup2"
        Me.RibbonPageGroup2.Text = "RibbonPageGroup2"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "RibbonPageGroup1"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1, Me.RibbonPageGroup2})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "ریبون اصلی"
        '
        'BarButtonItem2
        '
        Me.BarButtonItem2.Caption = "BarButtonItem2"
        Me.BarButtonItem2.Id = 2
        Me.BarButtonItem2.Name = "BarButtonItem2"
        '
        'XtraTabbedMdiManager1
        '
        Me.XtraTabbedMdiManager1.AppearancePage.HeaderActive.BackColor = System.Drawing.Color.Green
        Me.XtraTabbedMdiManager1.AppearancePage.HeaderActive.FontStyleDelta = System.Drawing.FontStyle.Bold
        Me.XtraTabbedMdiManager1.AppearancePage.HeaderActive.Options.UseBackColor = True
        Me.XtraTabbedMdiManager1.AppearancePage.HeaderActive.Options.UseFont = True
        Me.XtraTabbedMdiManager1.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders
        Me.XtraTabbedMdiManager1.MdiParent = Me
        Me.XtraTabbedMdiManager1.PageImagePosition = DevExpress.XtraTab.TabPageImagePosition.Far
        Me.XtraTabbedMdiManager1.RightToLeftLayout = DevExpress.Utils.DefaultBoolean.[True]
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 568)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.Name = "MainForm"
        Me.Ribbon = Me.RibbonControl
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "سامانه جامع مانیتورینگ میزان - نرم افزار شمارگر"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemPictureEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabbedMdiManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BackstageViewTabItem1 As DevExpress.XtraBars.Ribbon.BackstageViewTabItem
    Friend WithEvents BackstageViewTabItem2 As DevExpress.XtraBars.Ribbon.BackstageViewTabItem
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents RibbonPage2 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup2 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents BarButtonItem2 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpSchematic As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents pgSchematic As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnSyncToDB As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnDBSettings As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pgDatabase As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents rpReports As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents pgRptTables As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents pgRptChart As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnRptProducts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRptStock As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRptShifts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnSaleReceipts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnShiftSetting As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnChartProducts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnChartStock As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnChartShifts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pgDataEntry As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents XtraTabbedMdiManager1 As DevExpress.XtraTabbedMdi.XtraTabbedMdiManager
    Friend WithEvents btnLostBags As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnProducts As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pgDefinitions As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnSilos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lblCurrentUser As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem1 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents btnChangePassword As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarStaticItem2 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarHeaderItem1 As DevExpress.XtraBars.BarHeaderItem
    Friend WithEvents RepositoryItemPictureEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit
    Friend WithEvents BarStaticItem3 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents btnLogout As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpSettings As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents pgDatabaseOperations As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnBackup As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRestore As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnUserManager As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnPriviligesManager As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pgUserManager As DevExpress.XtraBars.Ribbon.RibbonPageGroup


End Class
