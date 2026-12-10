<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmShiftSetting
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
        Me.xgShifts = New DevExpress.XtraGrid.GridControl()
        Me.ShiftsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New pCounter.dsSAMAX()
        Me.xlvShifts = New DevExpress.XtraGrid.Views.Layout.LayoutView()
        Me.colShiftID = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colShiftID = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colChangeDate = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colChangeDate = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colShiftName = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colShiftName = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colStartTime = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colStartTime = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colEndTime = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colEndTime = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colLineNumber = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colLineNumber = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.colEnabled = New DevExpress.XtraGrid.Columns.LayoutViewColumn()
        Me.layoutViewField_colEnabled = New DevExpress.XtraGrid.Views.Layout.LayoutViewField()
        Me.LayoutViewCard1 = New DevExpress.XtraGrid.Views.Layout.LayoutViewCard()
        Me.rtsw_Enabled = New DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch()
        Me.btnMoveToPLC = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.stxtLineNumber = New DevExpress.XtraEditors.SpinEdit()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtEndTime = New DevExpress.XtraEditors.TextEdit()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnInsertShift = New System.Windows.Forms.Button()
        Me.txtStartTime = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtShiftName = New DevExpress.XtraEditors.TextEdit()
        Me.txtChangeDate = New DevExpress.XtraEditors.TextEdit()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ShiftsTableAdapter = New pCounter.dsSAMAXTableAdapters.ShiftsTableAdapter()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.xgShifts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ShiftsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xlvShifts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colShiftID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colChangeDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colShiftName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colStartTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colEndTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colLineNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.layoutViewField_colEnabled, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rtsw_Enabled, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.stxtLineNumber.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEndTime.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStartTime.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtShiftName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtChangeDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(698, 462)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.xgShifts)
        Me.GroupBox3.Controls.Add(Me.btnMoveToPLC)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 144)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(684, 310)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "شیفت های ثبت شده"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Location = New System.Drawing.Point(423, 258)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(103, 43)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdate.Location = New System.Drawing.Point(532, 258)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(103, 43)
        Me.btnUpdate.TabIndex = 1
        Me.btnUpdate.Text = "ثبت تغییرات"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'xgShifts
        '
        Me.xgShifts.DataSource = Me.ShiftsBindingSource
        Me.xgShifts.Location = New System.Drawing.Point(8, 28)
        Me.xgShifts.MainView = Me.xlvShifts
        Me.xgShifts.Name = "xgShifts"
        Me.xgShifts.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rtsw_Enabled})
        Me.xgShifts.Size = New System.Drawing.Size(670, 222)
        Me.xgShifts.TabIndex = 0
        Me.xgShifts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.xlvShifts})
        '
        'ShiftsBindingSource
        '
        Me.ShiftsBindingSource.DataMember = "Shifts"
        Me.ShiftsBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'xlvShifts
        '
        Me.xlvShifts.Appearance.CardCaption.Options.UseTextOptions = True
        Me.xlvShifts.Appearance.CardCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xlvShifts.Appearance.FieldEditingValue.Options.UseTextOptions = True
        Me.xlvShifts.Appearance.FieldEditingValue.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xlvShifts.Appearance.FieldValue.Options.UseTextOptions = True
        Me.xlvShifts.Appearance.FieldValue.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.xlvShifts.Appearance.FocusedCardCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xlvShifts.Appearance.FocusedCardCaption.Options.UseFont = True
        Me.xlvShifts.Appearance.SelectionFrame.BorderColor = System.Drawing.Color.Green
        Me.xlvShifts.Appearance.SelectionFrame.Options.UseBorderColor = True
        Me.xlvShifts.CardCaptionFormat = "رکورد {0} از {1}"
        Me.xlvShifts.Columns.AddRange(New DevExpress.XtraGrid.Columns.LayoutViewColumn() {Me.colShiftID, Me.colChangeDate, Me.colShiftName, Me.colStartTime, Me.colEndTime, Me.colLineNumber, Me.colEnabled})
        Me.xlvShifts.GridControl = Me.xgShifts
        Me.xlvShifts.Name = "xlvShifts"
        Me.xlvShifts.OptionsBehavior.AllowRuntimeCustomization = False
        Me.xlvShifts.OptionsBehavior.AutoFocusCardOnScrolling = True
        Me.xlvShifts.OptionsFind.FindNullPrompt = "جهت جستجو، عبارت مورد نظر را تایپ کنید..."
        Me.xlvShifts.OptionsHeaderPanel.ShowCarouselModeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowColumnModeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowCustomizeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowMultiColumnModeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowMultiRowModeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowPanButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowRowModeButton = False
        Me.xlvShifts.OptionsHeaderPanel.ShowSingleModeButton = False
        Me.xlvShifts.OptionsItemText.AlignMode = DevExpress.XtraGrid.Views.Layout.FieldTextAlignMode.AutoSize
        Me.xlvShifts.OptionsSelection.MultiSelect = True
        Me.xlvShifts.OptionsView.DefaultColumnCount = 3
        Me.xlvShifts.OptionsView.ViewMode = DevExpress.XtraGrid.Views.Layout.LayoutViewMode.MultiColumn
        Me.xlvShifts.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colShiftID, DevExpress.Data.ColumnSortOrder.Descending)})
        Me.xlvShifts.TemplateCard = Me.LayoutViewCard1
        '
        'colShiftID
        '
        Me.colShiftID.Caption = "ردیف شیفت"
        Me.colShiftID.FieldName = "ShiftID"
        Me.colShiftID.LayoutViewField = Me.layoutViewField_colShiftID
        Me.colShiftID.Name = "colShiftID"
        '
        'layoutViewField_colShiftID
        '
        Me.layoutViewField_colShiftID.EditorPreferredWidth = 129
        Me.layoutViewField_colShiftID.Location = New System.Drawing.Point(0, 0)
        Me.layoutViewField_colShiftID.Name = "layoutViewField_colShiftID"
        Me.layoutViewField_colShiftID.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colShiftID.TextSize = New System.Drawing.Size(60, 13)
        '
        'colChangeDate
        '
        Me.colChangeDate.Caption = "تاریخ ثبت"
        Me.colChangeDate.FieldName = "ChangeDate"
        Me.colChangeDate.LayoutViewField = Me.layoutViewField_colChangeDate
        Me.colChangeDate.Name = "colChangeDate"
        Me.colChangeDate.OptionsColumn.AllowEdit = False
        '
        'layoutViewField_colChangeDate
        '
        Me.layoutViewField_colChangeDate.EditorPreferredWidth = 129
        Me.layoutViewField_colChangeDate.Location = New System.Drawing.Point(0, 96)
        Me.layoutViewField_colChangeDate.Name = "layoutViewField_colChangeDate"
        Me.layoutViewField_colChangeDate.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colChangeDate.TextSize = New System.Drawing.Size(45, 13)
        '
        'colShiftName
        '
        Me.colShiftName.Caption = "عنوان شیفت"
        Me.colShiftName.FieldName = "ShiftName"
        Me.colShiftName.LayoutViewField = Me.layoutViewField_colShiftName
        Me.colShiftName.Name = "colShiftName"
        '
        'layoutViewField_colShiftName
        '
        Me.layoutViewField_colShiftName.EditorPreferredWidth = 129
        Me.layoutViewField_colShiftName.Location = New System.Drawing.Point(0, 24)
        Me.layoutViewField_colShiftName.Name = "layoutViewField_colShiftName"
        Me.layoutViewField_colShiftName.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colShiftName.TextSize = New System.Drawing.Size(64, 13)
        '
        'colStartTime
        '
        Me.colStartTime.Caption = "ساعت شروع"
        Me.colStartTime.FieldName = "StartTime"
        Me.colStartTime.LayoutViewField = Me.layoutViewField_colStartTime
        Me.colStartTime.Name = "colStartTime"
        Me.colStartTime.OptionsColumn.AllowEdit = False
        '
        'layoutViewField_colStartTime
        '
        Me.layoutViewField_colStartTime.EditorPreferredWidth = 129
        Me.layoutViewField_colStartTime.Location = New System.Drawing.Point(0, 48)
        Me.layoutViewField_colStartTime.Name = "layoutViewField_colStartTime"
        Me.layoutViewField_colStartTime.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colStartTime.TextSize = New System.Drawing.Size(66, 13)
        '
        'colEndTime
        '
        Me.colEndTime.Caption = "ساعت پایان"
        Me.colEndTime.FieldName = "EndTime"
        Me.colEndTime.LayoutViewField = Me.layoutViewField_colEndTime
        Me.colEndTime.Name = "colEndTime"
        Me.colEndTime.OptionsColumn.AllowEdit = False
        '
        'layoutViewField_colEndTime
        '
        Me.layoutViewField_colEndTime.EditorPreferredWidth = 129
        Me.layoutViewField_colEndTime.Location = New System.Drawing.Point(0, 72)
        Me.layoutViewField_colEndTime.Name = "layoutViewField_colEndTime"
        Me.layoutViewField_colEndTime.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colEndTime.TextSize = New System.Drawing.Size(57, 13)
        '
        'colLineNumber
        '
        Me.colLineNumber.Caption = "شماره خط"
        Me.colLineNumber.FieldName = "LineNumber"
        Me.colLineNumber.LayoutViewField = Me.layoutViewField_colLineNumber
        Me.colLineNumber.Name = "colLineNumber"
        Me.colLineNumber.OptionsColumn.AllowEdit = False
        '
        'layoutViewField_colLineNumber
        '
        Me.layoutViewField_colLineNumber.EditorPreferredWidth = 129
        Me.layoutViewField_colLineNumber.Location = New System.Drawing.Point(0, 120)
        Me.layoutViewField_colLineNumber.Name = "layoutViewField_colLineNumber"
        Me.layoutViewField_colLineNumber.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colLineNumber.TextSize = New System.Drawing.Size(52, 13)
        '
        'colEnabled
        '
        Me.colEnabled.Caption = "شیفت فعال"
        Me.colEnabled.FieldName = "Enabled"
        Me.colEnabled.LayoutViewField = Me.layoutViewField_colEnabled
        Me.colEnabled.Name = "colEnabled"
        '
        'layoutViewField_colEnabled
        '
        Me.layoutViewField_colEnabled.EditorPreferredWidth = 129
        Me.layoutViewField_colEnabled.Location = New System.Drawing.Point(0, 144)
        Me.layoutViewField_colEnabled.Name = "layoutViewField_colEnabled"
        Me.layoutViewField_colEnabled.Size = New System.Drawing.Size(202, 24)
        Me.layoutViewField_colEnabled.TextSize = New System.Drawing.Size(59, 13)
        '
        'LayoutViewCard1
        '
        Me.LayoutViewCard1.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText
        Me.LayoutViewCard1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.layoutViewField_colShiftID, Me.layoutViewField_colShiftName, Me.layoutViewField_colStartTime, Me.layoutViewField_colEndTime, Me.layoutViewField_colChangeDate, Me.layoutViewField_colLineNumber, Me.layoutViewField_colEnabled})
        Me.LayoutViewCard1.Name = "layoutViewTemplateCard"
        '
        'rtsw_Enabled
        '
        Me.rtsw_Enabled.AutoWidth = True
        Me.rtsw_Enabled.Name = "rtsw_Enabled"
        Me.rtsw_Enabled.OffText = "غیرفعال"
        Me.rtsw_Enabled.OnText = "فعال"
        Me.rtsw_Enabled.ShowText = False
        '
        'btnMoveToPLC
        '
        Me.btnMoveToPLC.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMoveToPLC.DialogResult = System.Windows.Forms.DialogResult.Retry
        Me.btnMoveToPLC.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMoveToPLC.Location = New System.Drawing.Point(49, 258)
        Me.btnMoveToPLC.Name = "btnMoveToPLC"
        Me.btnMoveToPLC.Size = New System.Drawing.Size(103, 43)
        Me.btnMoveToPLC.TabIndex = 3
        Me.btnMoveToPLC.Text = "انتقال شیفت ها"
        Me.btnMoveToPLC.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.stxtLineNumber)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtEndTime)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.btnInsertShift)
        Me.GroupBox2.Controls.Add(Me.txtStartTime)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.txtShiftName)
        Me.GroupBox2.Controls.Add(Me.txtChangeDate)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(684, 107)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ثبت شیفت جدید"
        '
        'stxtLineNumber
        '
        Me.stxtLineNumber.EditValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.stxtLineNumber.Location = New System.Drawing.Point(11, 31)
        Me.stxtLineNumber.Name = "stxtLineNumber"
        Me.stxtLineNumber.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtLineNumber.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtLineNumber.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtLineNumber.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtLineNumber.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtLineNumber.Properties.IsFloatValue = False
        Me.stxtLineNumber.Properties.Mask.EditMask = "[1-9][0-9]*"
        Me.stxtLineNumber.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.stxtLineNumber.Size = New System.Drawing.Size(60, 20)
        Me.stxtLineNumber.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(72, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(67, 22)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "شماره خط :"
        '
        'txtEndTime
        '
        Me.txtEndTime.EditValue = ""
        Me.txtEndTime.Location = New System.Drawing.Point(330, 69)
        Me.txtEndTime.Name = "txtEndTime"
        Me.txtEndTime.Properties.Appearance.Options.UseTextOptions = True
        Me.txtEndTime.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtEndTime.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtEndTime.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtEndTime.Properties.Mask.EditMask = "(0?\d|1\d|2[0-3])\:[0-5]\d"
        Me.txtEndTime.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtEndTime.Size = New System.Drawing.Size(83, 20)
        Me.txtEndTime.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(417, 68)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 22)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "ساعت پایان :"
        '
        'btnInsertShift
        '
        Me.btnInsertShift.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInsertShift.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnInsertShift.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnInsertShift.Location = New System.Drawing.Point(11, 58)
        Me.btnInsertShift.Name = "btnInsertShift"
        Me.btnInsertShift.Size = New System.Drawing.Size(103, 43)
        Me.btnInsertShift.TabIndex = 5
        Me.btnInsertShift.Text = "ثبت شیفت"
        Me.btnInsertShift.UseVisualStyleBackColor = True
        '
        'txtStartTime
        '
        Me.txtStartTime.EditValue = ""
        Me.txtStartTime.Location = New System.Drawing.Point(510, 69)
        Me.txtStartTime.Name = "txtStartTime"
        Me.txtStartTime.Properties.Appearance.Options.UseTextOptions = True
        Me.txtStartTime.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtStartTime.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtStartTime.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtStartTime.Properties.Mask.EditMask = "(0?\d|1\d|2[0-3])\:[0-5]\d"
        Me.txtStartTime.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txtStartTime.Size = New System.Drawing.Size(83, 20)
        Me.txtStartTime.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(594, 68)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 22)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "ساعت شروع :"
        '
        'txtShiftName
        '
        Me.txtShiftName.EditValue = ""
        Me.txtShiftName.Location = New System.Drawing.Point(168, 31)
        Me.txtShiftName.Name = "txtShiftName"
        Me.txtShiftName.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtShiftName.Properties.MaxLength = 50
        Me.txtShiftName.Size = New System.Drawing.Size(245, 20)
        Me.txtShiftName.TabIndex = 1
        '
        'txtChangeDate
        '
        Me.txtChangeDate.EditValue = ""
        Me.txtChangeDate.Location = New System.Drawing.Point(524, 31)
        Me.txtChangeDate.Name = "txtChangeDate"
        Me.txtChangeDate.Properties.Appearance.Options.UseTextOptions = True
        Me.txtChangeDate.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtChangeDate.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.txtChangeDate.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtChangeDate.Properties.Mask.EditMask = "([1-9][0-9])?[0-9][0-9]/(0?[1-9]|1[012])/([012]?[1-9]|[123]0|31)"
        Me.txtChangeDate.Properties.ReadOnly = True
        Me.txtChangeDate.Size = New System.Drawing.Size(100, 20)
        Me.txtChangeDate.TabIndex = 0
        Me.txtChangeDate.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(625, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 22)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "تاریخ : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(416, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 22)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "عنوان شیفت :"
        '
        'ShiftsTableAdapter
        '
        Me.ShiftsTableAdapter.ClearBeforeFill = True
        '
        'frmShiftSetting
        '
        Me.AcceptButton = Me.btnInsertShift
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(726, 489)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmShiftSetting"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "تنظیم شیفت های کاری"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.xgShifts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ShiftsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xlvShifts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colShiftID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colChangeDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colShiftName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colStartTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colEndTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colLineNumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.layoutViewField_colEnabled, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutViewCard1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rtsw_Enabled, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.stxtLineNumber.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEndTime.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStartTime.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtShiftName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtChangeDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnMoveToPLC As System.Windows.Forms.Button
    Friend WithEvents btnInsertShift As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtChangeDate As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents xgShifts As DevExpress.XtraGrid.GridControl
    Friend WithEvents DsSAMAX As pCounter.dsSAMAX
    Friend WithEvents ShiftsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ShiftsTableAdapter As pCounter.dsSAMAXTableAdapters.ShiftsTableAdapter
    Friend WithEvents xlvShifts As DevExpress.XtraGrid.Views.Layout.LayoutView
    Friend WithEvents colShiftID As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colShiftID As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents colShiftName As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colShiftName As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents colStartTime As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colStartTime As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents colEndTime As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colEndTime As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents colChangeDate As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colChangeDate As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents LayoutViewCard1 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
    Friend WithEvents txtShiftName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtEndTime As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtStartTime As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents stxtLineNumber As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents colLineNumber As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colLineNumber As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents colEnabled As DevExpress.XtraGrid.Columns.LayoutViewColumn
    Friend WithEvents layoutViewField_colEnabled As DevExpress.XtraGrid.Views.Layout.LayoutViewField
    Friend WithEvents rtsw_Enabled As DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch
End Class
