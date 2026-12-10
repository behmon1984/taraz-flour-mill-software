<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class rptToday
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
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.lblTitle_Stock1 = New System.Windows.Forms.Label()
        Me.lblTitle_Stock2 = New System.Windows.Forms.Label()
        Me.lblTitle_Stock3 = New System.Windows.Forms.Label()
        Me.lblTitle_Stock4 = New System.Windows.Forms.Label()
        Me.lblTitle_Stock5 = New System.Windows.Forms.Label()
        Me.ModbusTcpCom1 = New AdvancedHMIDrivers.ModbusTcpCom(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.blblGrandTotal = New AdvancedHMIControls.BasicLabel()
        Me.blblTotalSum1 = New AdvancedHMIControls.BasicLabel()
        Me.blblTotalSum5 = New AdvancedHMIControls.BasicLabel()
        Me.blblTotalSum2 = New AdvancedHMIControls.BasicLabel()
        Me.blblTotalSum4 = New AdvancedHMIControls.BasicLabel()
        Me.blblTotalSum3 = New AdvancedHMIControls.BasicLabel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.blblTotalMachine = New AdvancedHMIControls.BasicLabel()
        Me.blblSumMachine1 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumMachine5 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumMachine2 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumMachine4 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumMachine3 = New AdvancedHMIControls.BasicLabel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.blblTotalStock = New AdvancedHMIControls.BasicLabel()
        Me.blblSumStock1 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumStock5 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumStock2 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumStock4 = New AdvancedHMIControls.BasicLabel()
        Me.blblSumStock3 = New AdvancedHMIControls.BasicLabel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.lblTitle_Sum1 = New System.Windows.Forms.Label()
        Me.lblTitle_Sum2 = New System.Windows.Forms.Label()
        Me.lblTitle_Sum3 = New System.Windows.Forms.Label()
        Me.lblTitle_Sum4 = New System.Windows.Forms.Label()
        Me.lblTitle_Sum5 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblLine2_Machine = New System.Windows.Forms.Label()
        Me.lblLine1_Machine = New System.Windows.Forms.Label()
        Me.blblLine2_SumMachine = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_SumMachine = New AdvancedHMIControls.BasicLabel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.blblLine2_Machine1 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Machine5 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Machine2 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Machine4 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Machine3 = New AdvancedHMIControls.BasicLabel()
        Me.lblTitle_Machine1 = New System.Windows.Forms.Label()
        Me.lblTitle_Machine2 = New System.Windows.Forms.Label()
        Me.blblLine1_Machine1 = New AdvancedHMIControls.BasicLabel()
        Me.lblTitle_Machine3 = New System.Windows.Forms.Label()
        Me.blblLine1_Machine5 = New AdvancedHMIControls.BasicLabel()
        Me.lblTitle_Machine4 = New System.Windows.Forms.Label()
        Me.blblLine1_Machine2 = New AdvancedHMIControls.BasicLabel()
        Me.lblTitle_Machine5 = New System.Windows.Forms.Label()
        Me.blblLine1_Machine4 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Machine3 = New AdvancedHMIControls.BasicLabel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblLine2_Stock = New System.Windows.Forms.Label()
        Me.lblLine1_Stock = New System.Windows.Forms.Label()
        Me.blblLine2_SumStock = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_SumStock = New AdvancedHMIControls.BasicLabel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.blblLine2_Stock1 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Stock5 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Stock2 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Stock4 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine2_Stock3 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Stock1 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Stock5 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Stock2 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Stock4 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine1_Stock3 = New AdvancedHMIControls.BasicLabel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.tmrRefresh = New System.Windows.Forms.Timer(Me.components)
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.StiUserData1 = New Stimulsoft.Report.Dictionary.StiUserData()
        Me.StiReport1 = New Stimulsoft.Report.StiReport()
        Me.StiReportDataSource1 = New Stimulsoft.Report.Design.StiReportDataSource("blblGrandTotal", Me.blblGrandTotal)
        Me.StiReportDataSource2 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalSum1", Me.blblTotalSum1)
        Me.StiReportDataSource3 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalSum5", Me.blblTotalSum5)
        Me.StiReportDataSource4 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalSum2", Me.blblTotalSum2)
        Me.StiReportDataSource5 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalSum4", Me.blblTotalSum4)
        Me.StiReportDataSource6 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalSum3", Me.blblTotalSum3)
        Me.StiReportDataSource7 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalMachine", Me.blblTotalMachine)
        Me.StiReportDataSource8 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumMachine1", Me.blblSumMachine1)
        Me.StiReportDataSource9 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumMachine5", Me.blblSumMachine5)
        Me.StiReportDataSource10 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumMachine2", Me.blblSumMachine2)
        Me.StiReportDataSource11 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumMachine4", Me.blblSumMachine4)
        Me.StiReportDataSource12 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumMachine3", Me.blblSumMachine3)
        Me.StiReportDataSource13 = New Stimulsoft.Report.Design.StiReportDataSource("blblTotalStock", Me.blblTotalStock)
        Me.StiReportDataSource14 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumStock1", Me.blblSumStock1)
        Me.StiReportDataSource15 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumStock5", Me.blblSumStock5)
        Me.StiReportDataSource16 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumStock2", Me.blblSumStock2)
        Me.StiReportDataSource17 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumStock4", Me.blblSumStock4)
        Me.StiReportDataSource18 = New Stimulsoft.Report.Design.StiReportDataSource("blblSumStock3", Me.blblSumStock3)
        Me.StiReportDataSource19 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_SumMachine", Me.blblLine2_SumMachine)
        Me.StiReportDataSource20 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_SumMachine", Me.blblLine1_SumMachine)
        Me.StiReportDataSource21 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Machine1", Me.blblLine2_Machine1)
        Me.StiReportDataSource22 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Machine5", Me.blblLine2_Machine5)
        Me.StiReportDataSource23 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Machine2", Me.blblLine2_Machine2)
        Me.StiReportDataSource24 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Machine4", Me.blblLine2_Machine4)
        Me.StiReportDataSource25 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Machine3", Me.blblLine2_Machine3)
        Me.StiReportDataSource26 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Machine1", Me.blblLine1_Machine1)
        Me.StiReportDataSource27 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Machine5", Me.blblLine1_Machine5)
        Me.StiReportDataSource28 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Machine2", Me.blblLine1_Machine2)
        Me.StiReportDataSource29 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Machine4", Me.blblLine1_Machine4)
        Me.StiReportDataSource30 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Machine3", Me.blblLine1_Machine3)
        Me.StiReportDataSource31 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_SumStock", Me.blblLine2_SumStock)
        Me.StiReportDataSource32 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_SumStock", Me.blblLine1_SumStock)
        Me.StiReportDataSource33 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Stock1", Me.blblLine2_Stock1)
        Me.StiReportDataSource34 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Stock5", Me.blblLine2_Stock5)
        Me.StiReportDataSource35 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Stock2", Me.blblLine2_Stock2)
        Me.StiReportDataSource36 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Stock4", Me.blblLine2_Stock4)
        Me.StiReportDataSource37 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine2_Stock3", Me.blblLine2_Stock3)
        Me.StiReportDataSource38 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Stock1", Me.blblLine1_Stock1)
        Me.StiReportDataSource39 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Stock5", Me.blblLine1_Stock5)
        Me.StiReportDataSource40 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Stock2", Me.blblLine1_Stock2)
        Me.StiReportDataSource41 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Stock4", Me.blblLine1_Stock4)
        Me.StiReportDataSource42 = New Stimulsoft.Report.Design.StiReportDataSource("blblLine1_Stock3", Me.blblLine1_Stock3)
        Me.tsShowMode = New DevExpress.XtraEditors.ToggleSwitch()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.tsShowMode.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle_Stock1
        '
        Me.lblTitle_Stock1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Stock1.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Stock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Stock1.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Stock1.Location = New System.Drawing.Point(433, 25)
        Me.lblTitle_Stock1.Name = "lblTitle_Stock1"
        Me.lblTitle_Stock1.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Stock1.TabIndex = 135
        Me.lblTitle_Stock1.Text = "سیلو 1"
        Me.lblTitle_Stock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Stock2
        '
        Me.lblTitle_Stock2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Stock2.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Stock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Stock2.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Stock2.Location = New System.Drawing.Point(348, 25)
        Me.lblTitle_Stock2.Name = "lblTitle_Stock2"
        Me.lblTitle_Stock2.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Stock2.TabIndex = 134
        Me.lblTitle_Stock2.Text = "سیلو 2"
        Me.lblTitle_Stock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Stock3
        '
        Me.lblTitle_Stock3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Stock3.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Stock3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Stock3.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Stock3.Location = New System.Drawing.Point(263, 25)
        Me.lblTitle_Stock3.Name = "lblTitle_Stock3"
        Me.lblTitle_Stock3.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Stock3.TabIndex = 133
        Me.lblTitle_Stock3.Text = "سیلو 3"
        Me.lblTitle_Stock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Stock4
        '
        Me.lblTitle_Stock4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Stock4.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Stock4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Stock4.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Stock4.Location = New System.Drawing.Point(178, 25)
        Me.lblTitle_Stock4.Name = "lblTitle_Stock4"
        Me.lblTitle_Stock4.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Stock4.TabIndex = 132
        Me.lblTitle_Stock4.Text = "سیلو 4"
        Me.lblTitle_Stock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Stock5
        '
        Me.lblTitle_Stock5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Stock5.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Stock5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Stock5.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Stock5.Location = New System.Drawing.Point(93, 25)
        Me.lblTitle_Stock5.Name = "lblTitle_Stock5"
        Me.lblTitle_Stock5.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Stock5.TabIndex = 131
        Me.lblTitle_Stock5.Text = "سیلو 5"
        Me.lblTitle_Stock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ModbusTcpCom1
        '
        Me.ModbusTcpCom1.DisableSubscriptions = False
        Me.ModbusTcpCom1.IPAddress = "192.168.1.5"
        Me.ModbusTcpCom1.PollRateOverride = 0
        Me.ModbusTcpCom1.SynchronizingObject = Me
        Me.ModbusTcpCom1.TcpipPort = CType(502US, UShort)
        Me.ModbusTcpCom1.UnitId = CType(1, Byte)
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.tsShowMode)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupBox1.Size = New System.Drawing.Size(680, 566)
        Me.GroupBox1.TabIndex = 126
        Me.GroupBox1.TabStop = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.Controls.Add(Me.Label9)
        Me.GroupBox4.Controls.Add(Me.blblGrandTotal)
        Me.GroupBox4.Controls.Add(Me.blblTotalSum1)
        Me.GroupBox4.Controls.Add(Me.blblTotalSum5)
        Me.GroupBox4.Controls.Add(Me.blblTotalSum2)
        Me.GroupBox4.Controls.Add(Me.blblTotalSum4)
        Me.GroupBox4.Controls.Add(Me.blblTotalSum3)
        Me.GroupBox4.Controls.Add(Me.Label5)
        Me.GroupBox4.Controls.Add(Me.blblTotalMachine)
        Me.GroupBox4.Controls.Add(Me.blblSumMachine1)
        Me.GroupBox4.Controls.Add(Me.blblSumMachine5)
        Me.GroupBox4.Controls.Add(Me.blblSumMachine2)
        Me.GroupBox4.Controls.Add(Me.blblSumMachine4)
        Me.GroupBox4.Controls.Add(Me.blblSumMachine3)
        Me.GroupBox4.Controls.Add(Me.Label4)
        Me.GroupBox4.Controls.Add(Me.blblTotalStock)
        Me.GroupBox4.Controls.Add(Me.blblSumStock1)
        Me.GroupBox4.Controls.Add(Me.blblSumStock5)
        Me.GroupBox4.Controls.Add(Me.blblSumStock2)
        Me.GroupBox4.Controls.Add(Me.blblSumStock4)
        Me.GroupBox4.Controls.Add(Me.blblSumStock3)
        Me.GroupBox4.Controls.Add(Me.Label12)
        Me.GroupBox4.Controls.Add(Me.lblTitle_Sum1)
        Me.GroupBox4.Controls.Add(Me.lblTitle_Sum2)
        Me.GroupBox4.Controls.Add(Me.lblTitle_Sum3)
        Me.GroupBox4.Controls.Add(Me.lblTitle_Sum4)
        Me.GroupBox4.Controls.Add(Me.lblTitle_Sum5)
        Me.GroupBox4.Location = New System.Drawing.Point(8, 366)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(665, 191)
        Me.GroupBox4.TabIndex = 160
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "مجموع"
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label9.BackColor = System.Drawing.Color.LightGray
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.Label9.Location = New System.Drawing.Point(519, 152)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(138, 31)
        Me.Label9.TabIndex = 173
        Me.Label9.Text = "جمع کل هر سیلو"
        '
        'blblGrandTotal
        '
        Me.blblGrandTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblGrandTotal.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblGrandTotal.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblGrandTotal.CommComponent = Me.ModbusTcpCom1
        Me.blblGrandTotal.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblGrandTotal.ForeColor = System.Drawing.Color.Black
        Me.blblGrandTotal.HighlightColor = System.Drawing.Color.Red
        Me.blblGrandTotal.HighlightKeyCharacter = "!"
        Me.blblGrandTotal.KeypadAlpahNumeric = False
        Me.blblGrandTotal.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblGrandTotal.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblGrandTotal.KeypadMaxValue = 0.0R
        Me.blblGrandTotal.KeypadMinValue = 0.0R
        Me.blblGrandTotal.KeypadScaleFactor = 1.0R
        Me.blblGrandTotal.KeypadText = Nothing
        Me.blblGrandTotal.KeypadWidth = 300
        Me.blblGrandTotal.Location = New System.Drawing.Point(7, 152)
        Me.blblGrandTotal.Name = "blblGrandTotal"
        Me.blblGrandTotal.NumericFormat = Nothing
        Me.blblGrandTotal.PLCAddressKeypad = ""
        Me.blblGrandTotal.PLCAddressValue = ""
        Me.blblGrandTotal.PLCAddressVisible = ""
        Me.blblGrandTotal.PollRate = 0
        Me.blblGrandTotal.Size = New System.Drawing.Size(86, 31)
        Me.blblGrandTotal.TabIndex = 172
        Me.blblGrandTotal.Tag = ""
        Me.blblGrandTotal.Text = "0"
        Me.blblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblGrandTotal.Value = "0"
        Me.blblGrandTotal.ValuePrefix = Nothing
        Me.blblGrandTotal.ValueScaleFactor = 1.0R
        Me.blblGrandTotal.ValueSuffix = Nothing
        '
        'blblTotalSum1
        '
        Me.blblTotalSum1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalSum1.BackColor = System.Drawing.SystemColors.Control
        Me.blblTotalSum1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalSum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalSum1.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalSum1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalSum1.ForeColor = System.Drawing.Color.Black
        Me.blblTotalSum1.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalSum1.HighlightKeyCharacter = "!"
        Me.blblTotalSum1.KeypadAlpahNumeric = False
        Me.blblTotalSum1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalSum1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalSum1.KeypadMaxValue = 0.0R
        Me.blblTotalSum1.KeypadMinValue = 0.0R
        Me.blblTotalSum1.KeypadScaleFactor = 1.0R
        Me.blblTotalSum1.KeypadText = Nothing
        Me.blblTotalSum1.KeypadWidth = 300
        Me.blblTotalSum1.Location = New System.Drawing.Point(433, 152)
        Me.blblTotalSum1.Name = "blblTotalSum1"
        Me.blblTotalSum1.NumericFormat = Nothing
        Me.blblTotalSum1.PLCAddressKeypad = ""
        Me.blblTotalSum1.PLCAddressValue = ""
        Me.blblTotalSum1.PLCAddressVisible = ""
        Me.blblTotalSum1.PollRate = 0
        Me.blblTotalSum1.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalSum1.TabIndex = 167
        Me.blblTotalSum1.Tag = ""
        Me.blblTotalSum1.Text = "0"
        Me.blblTotalSum1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalSum1.Value = "0"
        Me.blblTotalSum1.ValuePrefix = Nothing
        Me.blblTotalSum1.ValueScaleFactor = 1.0R
        Me.blblTotalSum1.ValueSuffix = Nothing
        '
        'blblTotalSum5
        '
        Me.blblTotalSum5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalSum5.BackColor = System.Drawing.SystemColors.Control
        Me.blblTotalSum5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalSum5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalSum5.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalSum5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalSum5.ForeColor = System.Drawing.Color.Black
        Me.blblTotalSum5.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalSum5.HighlightKeyCharacter = "!"
        Me.blblTotalSum5.KeypadAlpahNumeric = False
        Me.blblTotalSum5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalSum5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalSum5.KeypadMaxValue = 0.0R
        Me.blblTotalSum5.KeypadMinValue = 0.0R
        Me.blblTotalSum5.KeypadScaleFactor = 1.0R
        Me.blblTotalSum5.KeypadText = Nothing
        Me.blblTotalSum5.KeypadWidth = 300
        Me.blblTotalSum5.Location = New System.Drawing.Point(93, 152)
        Me.blblTotalSum5.Name = "blblTotalSum5"
        Me.blblTotalSum5.NumericFormat = Nothing
        Me.blblTotalSum5.PLCAddressKeypad = ""
        Me.blblTotalSum5.PLCAddressValue = ""
        Me.blblTotalSum5.PLCAddressVisible = ""
        Me.blblTotalSum5.PollRate = 0
        Me.blblTotalSum5.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalSum5.TabIndex = 168
        Me.blblTotalSum5.Tag = ""
        Me.blblTotalSum5.Text = "0"
        Me.blblTotalSum5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalSum5.Value = "0"
        Me.blblTotalSum5.ValuePrefix = Nothing
        Me.blblTotalSum5.ValueScaleFactor = 1.0R
        Me.blblTotalSum5.ValueSuffix = Nothing
        '
        'blblTotalSum2
        '
        Me.blblTotalSum2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalSum2.BackColor = System.Drawing.SystemColors.Control
        Me.blblTotalSum2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalSum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalSum2.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalSum2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalSum2.ForeColor = System.Drawing.Color.Black
        Me.blblTotalSum2.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalSum2.HighlightKeyCharacter = "!"
        Me.blblTotalSum2.KeypadAlpahNumeric = False
        Me.blblTotalSum2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalSum2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalSum2.KeypadMaxValue = 0.0R
        Me.blblTotalSum2.KeypadMinValue = 0.0R
        Me.blblTotalSum2.KeypadScaleFactor = 1.0R
        Me.blblTotalSum2.KeypadText = Nothing
        Me.blblTotalSum2.KeypadWidth = 300
        Me.blblTotalSum2.Location = New System.Drawing.Point(348, 152)
        Me.blblTotalSum2.Name = "blblTotalSum2"
        Me.blblTotalSum2.NumericFormat = Nothing
        Me.blblTotalSum2.PLCAddressKeypad = ""
        Me.blblTotalSum2.PLCAddressValue = ""
        Me.blblTotalSum2.PLCAddressVisible = ""
        Me.blblTotalSum2.PollRate = 0
        Me.blblTotalSum2.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalSum2.TabIndex = 169
        Me.blblTotalSum2.Tag = ""
        Me.blblTotalSum2.Text = "0"
        Me.blblTotalSum2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalSum2.Value = "0"
        Me.blblTotalSum2.ValuePrefix = Nothing
        Me.blblTotalSum2.ValueScaleFactor = 1.0R
        Me.blblTotalSum2.ValueSuffix = Nothing
        '
        'blblTotalSum4
        '
        Me.blblTotalSum4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalSum4.BackColor = System.Drawing.SystemColors.Control
        Me.blblTotalSum4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalSum4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalSum4.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalSum4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalSum4.ForeColor = System.Drawing.Color.Black
        Me.blblTotalSum4.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalSum4.HighlightKeyCharacter = "!"
        Me.blblTotalSum4.KeypadAlpahNumeric = False
        Me.blblTotalSum4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalSum4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalSum4.KeypadMaxValue = 0.0R
        Me.blblTotalSum4.KeypadMinValue = 0.0R
        Me.blblTotalSum4.KeypadScaleFactor = 1.0R
        Me.blblTotalSum4.KeypadText = Nothing
        Me.blblTotalSum4.KeypadWidth = 300
        Me.blblTotalSum4.Location = New System.Drawing.Point(178, 152)
        Me.blblTotalSum4.Name = "blblTotalSum4"
        Me.blblTotalSum4.NumericFormat = Nothing
        Me.blblTotalSum4.PLCAddressKeypad = ""
        Me.blblTotalSum4.PLCAddressValue = ""
        Me.blblTotalSum4.PLCAddressVisible = ""
        Me.blblTotalSum4.PollRate = 0
        Me.blblTotalSum4.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalSum4.TabIndex = 170
        Me.blblTotalSum4.Tag = ""
        Me.blblTotalSum4.Text = "0"
        Me.blblTotalSum4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalSum4.Value = "0"
        Me.blblTotalSum4.ValuePrefix = Nothing
        Me.blblTotalSum4.ValueScaleFactor = 1.0R
        Me.blblTotalSum4.ValueSuffix = Nothing
        '
        'blblTotalSum3
        '
        Me.blblTotalSum3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalSum3.BackColor = System.Drawing.SystemColors.Control
        Me.blblTotalSum3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalSum3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalSum3.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalSum3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalSum3.ForeColor = System.Drawing.Color.Black
        Me.blblTotalSum3.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalSum3.HighlightKeyCharacter = "!"
        Me.blblTotalSum3.KeypadAlpahNumeric = False
        Me.blblTotalSum3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalSum3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalSum3.KeypadMaxValue = 0.0R
        Me.blblTotalSum3.KeypadMinValue = 0.0R
        Me.blblTotalSum3.KeypadScaleFactor = 1.0R
        Me.blblTotalSum3.KeypadText = Nothing
        Me.blblTotalSum3.KeypadWidth = 300
        Me.blblTotalSum3.Location = New System.Drawing.Point(263, 152)
        Me.blblTotalSum3.Name = "blblTotalSum3"
        Me.blblTotalSum3.NumericFormat = Nothing
        Me.blblTotalSum3.PLCAddressKeypad = ""
        Me.blblTotalSum3.PLCAddressValue = ""
        Me.blblTotalSum3.PLCAddressVisible = ""
        Me.blblTotalSum3.PollRate = 0
        Me.blblTotalSum3.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalSum3.TabIndex = 171
        Me.blblTotalSum3.Tag = ""
        Me.blblTotalSum3.Text = "0"
        Me.blblTotalSum3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalSum3.Value = "0"
        Me.blblTotalSum3.ValuePrefix = Nothing
        Me.blblTotalSum3.ValueScaleFactor = 1.0R
        Me.blblTotalSum3.ValueSuffix = Nothing
        '
        'Label5
        '
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.Label5.Location = New System.Drawing.Point(519, 90)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(138, 31)
        Me.Label5.TabIndex = 166
        Me.Label5.Text = "جمع بارگیری هر سیلو"
        '
        'blblTotalMachine
        '
        Me.blblTotalMachine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalMachine.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblTotalMachine.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalMachine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalMachine.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalMachine.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalMachine.ForeColor = System.Drawing.Color.Black
        Me.blblTotalMachine.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalMachine.HighlightKeyCharacter = "!"
        Me.blblTotalMachine.KeypadAlpahNumeric = False
        Me.blblTotalMachine.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalMachine.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalMachine.KeypadMaxValue = 0.0R
        Me.blblTotalMachine.KeypadMinValue = 0.0R
        Me.blblTotalMachine.KeypadScaleFactor = 1.0R
        Me.blblTotalMachine.KeypadText = Nothing
        Me.blblTotalMachine.KeypadWidth = 300
        Me.blblTotalMachine.Location = New System.Drawing.Point(7, 90)
        Me.blblTotalMachine.Name = "blblTotalMachine"
        Me.blblTotalMachine.NumericFormat = Nothing
        Me.blblTotalMachine.PLCAddressKeypad = ""
        Me.blblTotalMachine.PLCAddressValue = ""
        Me.blblTotalMachine.PLCAddressVisible = ""
        Me.blblTotalMachine.PollRate = 0
        Me.blblTotalMachine.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalMachine.TabIndex = 165
        Me.blblTotalMachine.Tag = ""
        Me.blblTotalMachine.Text = "0"
        Me.blblTotalMachine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalMachine.Value = "0"
        Me.blblTotalMachine.ValuePrefix = Nothing
        Me.blblTotalMachine.ValueScaleFactor = 1.0R
        Me.blblTotalMachine.ValueSuffix = Nothing
        '
        'blblSumMachine1
        '
        Me.blblSumMachine1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumMachine1.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumMachine1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumMachine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumMachine1.CommComponent = Me.ModbusTcpCom1
        Me.blblSumMachine1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumMachine1.ForeColor = System.Drawing.Color.Black
        Me.blblSumMachine1.HighlightColor = System.Drawing.Color.Red
        Me.blblSumMachine1.HighlightKeyCharacter = "!"
        Me.blblSumMachine1.KeypadAlpahNumeric = False
        Me.blblSumMachine1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumMachine1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumMachine1.KeypadMaxValue = 0.0R
        Me.blblSumMachine1.KeypadMinValue = 0.0R
        Me.blblSumMachine1.KeypadScaleFactor = 1.0R
        Me.blblSumMachine1.KeypadText = Nothing
        Me.blblSumMachine1.KeypadWidth = 300
        Me.blblSumMachine1.Location = New System.Drawing.Point(433, 90)
        Me.blblSumMachine1.Name = "blblSumMachine1"
        Me.blblSumMachine1.NumericFormat = Nothing
        Me.blblSumMachine1.PLCAddressKeypad = ""
        Me.blblSumMachine1.PLCAddressValue = ""
        Me.blblSumMachine1.PLCAddressVisible = ""
        Me.blblSumMachine1.PollRate = 0
        Me.blblSumMachine1.Size = New System.Drawing.Size(86, 31)
        Me.blblSumMachine1.TabIndex = 160
        Me.blblSumMachine1.Tag = ""
        Me.blblSumMachine1.Text = "0"
        Me.blblSumMachine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumMachine1.Value = "0"
        Me.blblSumMachine1.ValuePrefix = Nothing
        Me.blblSumMachine1.ValueScaleFactor = 1.0R
        Me.blblSumMachine1.ValueSuffix = Nothing
        '
        'blblSumMachine5
        '
        Me.blblSumMachine5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumMachine5.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumMachine5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumMachine5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumMachine5.CommComponent = Me.ModbusTcpCom1
        Me.blblSumMachine5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumMachine5.ForeColor = System.Drawing.Color.Black
        Me.blblSumMachine5.HighlightColor = System.Drawing.Color.Red
        Me.blblSumMachine5.HighlightKeyCharacter = "!"
        Me.blblSumMachine5.KeypadAlpahNumeric = False
        Me.blblSumMachine5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumMachine5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumMachine5.KeypadMaxValue = 0.0R
        Me.blblSumMachine5.KeypadMinValue = 0.0R
        Me.blblSumMachine5.KeypadScaleFactor = 1.0R
        Me.blblSumMachine5.KeypadText = Nothing
        Me.blblSumMachine5.KeypadWidth = 300
        Me.blblSumMachine5.Location = New System.Drawing.Point(93, 90)
        Me.blblSumMachine5.Name = "blblSumMachine5"
        Me.blblSumMachine5.NumericFormat = Nothing
        Me.blblSumMachine5.PLCAddressKeypad = ""
        Me.blblSumMachine5.PLCAddressValue = ""
        Me.blblSumMachine5.PLCAddressVisible = ""
        Me.blblSumMachine5.PollRate = 0
        Me.blblSumMachine5.Size = New System.Drawing.Size(86, 31)
        Me.blblSumMachine5.TabIndex = 161
        Me.blblSumMachine5.Tag = ""
        Me.blblSumMachine5.Text = "0"
        Me.blblSumMachine5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumMachine5.Value = "0"
        Me.blblSumMachine5.ValuePrefix = Nothing
        Me.blblSumMachine5.ValueScaleFactor = 1.0R
        Me.blblSumMachine5.ValueSuffix = Nothing
        '
        'blblSumMachine2
        '
        Me.blblSumMachine2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumMachine2.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumMachine2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumMachine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumMachine2.CommComponent = Me.ModbusTcpCom1
        Me.blblSumMachine2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumMachine2.ForeColor = System.Drawing.Color.Black
        Me.blblSumMachine2.HighlightColor = System.Drawing.Color.Red
        Me.blblSumMachine2.HighlightKeyCharacter = "!"
        Me.blblSumMachine2.KeypadAlpahNumeric = False
        Me.blblSumMachine2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumMachine2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumMachine2.KeypadMaxValue = 0.0R
        Me.blblSumMachine2.KeypadMinValue = 0.0R
        Me.blblSumMachine2.KeypadScaleFactor = 1.0R
        Me.blblSumMachine2.KeypadText = Nothing
        Me.blblSumMachine2.KeypadWidth = 300
        Me.blblSumMachine2.Location = New System.Drawing.Point(348, 90)
        Me.blblSumMachine2.Name = "blblSumMachine2"
        Me.blblSumMachine2.NumericFormat = Nothing
        Me.blblSumMachine2.PLCAddressKeypad = ""
        Me.blblSumMachine2.PLCAddressValue = ""
        Me.blblSumMachine2.PLCAddressVisible = ""
        Me.blblSumMachine2.PollRate = 0
        Me.blblSumMachine2.Size = New System.Drawing.Size(86, 31)
        Me.blblSumMachine2.TabIndex = 162
        Me.blblSumMachine2.Tag = ""
        Me.blblSumMachine2.Text = "0"
        Me.blblSumMachine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumMachine2.Value = "0"
        Me.blblSumMachine2.ValuePrefix = Nothing
        Me.blblSumMachine2.ValueScaleFactor = 1.0R
        Me.blblSumMachine2.ValueSuffix = Nothing
        '
        'blblSumMachine4
        '
        Me.blblSumMachine4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumMachine4.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumMachine4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumMachine4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumMachine4.CommComponent = Me.ModbusTcpCom1
        Me.blblSumMachine4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumMachine4.ForeColor = System.Drawing.Color.Black
        Me.blblSumMachine4.HighlightColor = System.Drawing.Color.Red
        Me.blblSumMachine4.HighlightKeyCharacter = "!"
        Me.blblSumMachine4.KeypadAlpahNumeric = False
        Me.blblSumMachine4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumMachine4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumMachine4.KeypadMaxValue = 0.0R
        Me.blblSumMachine4.KeypadMinValue = 0.0R
        Me.blblSumMachine4.KeypadScaleFactor = 1.0R
        Me.blblSumMachine4.KeypadText = Nothing
        Me.blblSumMachine4.KeypadWidth = 300
        Me.blblSumMachine4.Location = New System.Drawing.Point(178, 90)
        Me.blblSumMachine4.Name = "blblSumMachine4"
        Me.blblSumMachine4.NumericFormat = Nothing
        Me.blblSumMachine4.PLCAddressKeypad = ""
        Me.blblSumMachine4.PLCAddressValue = ""
        Me.blblSumMachine4.PLCAddressVisible = ""
        Me.blblSumMachine4.PollRate = 0
        Me.blblSumMachine4.Size = New System.Drawing.Size(86, 31)
        Me.blblSumMachine4.TabIndex = 163
        Me.blblSumMachine4.Tag = ""
        Me.blblSumMachine4.Text = "0"
        Me.blblSumMachine4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumMachine4.Value = "0"
        Me.blblSumMachine4.ValuePrefix = Nothing
        Me.blblSumMachine4.ValueScaleFactor = 1.0R
        Me.blblSumMachine4.ValueSuffix = Nothing
        '
        'blblSumMachine3
        '
        Me.blblSumMachine3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumMachine3.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumMachine3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumMachine3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumMachine3.CommComponent = Me.ModbusTcpCom1
        Me.blblSumMachine3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumMachine3.ForeColor = System.Drawing.Color.Black
        Me.blblSumMachine3.HighlightColor = System.Drawing.Color.Red
        Me.blblSumMachine3.HighlightKeyCharacter = "!"
        Me.blblSumMachine3.KeypadAlpahNumeric = False
        Me.blblSumMachine3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumMachine3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumMachine3.KeypadMaxValue = 0.0R
        Me.blblSumMachine3.KeypadMinValue = 0.0R
        Me.blblSumMachine3.KeypadScaleFactor = 1.0R
        Me.blblSumMachine3.KeypadText = Nothing
        Me.blblSumMachine3.KeypadWidth = 300
        Me.blblSumMachine3.Location = New System.Drawing.Point(263, 90)
        Me.blblSumMachine3.Name = "blblSumMachine3"
        Me.blblSumMachine3.NumericFormat = Nothing
        Me.blblSumMachine3.PLCAddressKeypad = ""
        Me.blblSumMachine3.PLCAddressValue = ""
        Me.blblSumMachine3.PLCAddressVisible = ""
        Me.blblSumMachine3.PollRate = 0
        Me.blblSumMachine3.Size = New System.Drawing.Size(86, 31)
        Me.blblSumMachine3.TabIndex = 164
        Me.blblSumMachine3.Tag = ""
        Me.blblSumMachine3.Text = "0"
        Me.blblSumMachine3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumMachine3.Value = "0"
        Me.blblSumMachine3.ValuePrefix = Nothing
        Me.blblSumMachine3.ValueScaleFactor = 1.0R
        Me.blblSumMachine3.ValueSuffix = Nothing
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.BackColor = System.Drawing.Color.LightGray
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.Label4.Location = New System.Drawing.Point(519, 121)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(138, 31)
        Me.Label4.TabIndex = 159
        Me.Label4.Text = "جمع انبار هر سیلو"
        '
        'blblTotalStock
        '
        Me.blblTotalStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblTotalStock.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblTotalStock.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblTotalStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblTotalStock.CommComponent = Me.ModbusTcpCom1
        Me.blblTotalStock.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblTotalStock.ForeColor = System.Drawing.Color.Black
        Me.blblTotalStock.HighlightColor = System.Drawing.Color.Red
        Me.blblTotalStock.HighlightKeyCharacter = "!"
        Me.blblTotalStock.KeypadAlpahNumeric = False
        Me.blblTotalStock.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblTotalStock.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblTotalStock.KeypadMaxValue = 0.0R
        Me.blblTotalStock.KeypadMinValue = 0.0R
        Me.blblTotalStock.KeypadScaleFactor = 1.0R
        Me.blblTotalStock.KeypadText = Nothing
        Me.blblTotalStock.KeypadWidth = 300
        Me.blblTotalStock.Location = New System.Drawing.Point(7, 121)
        Me.blblTotalStock.Name = "blblTotalStock"
        Me.blblTotalStock.NumericFormat = Nothing
        Me.blblTotalStock.PLCAddressKeypad = ""
        Me.blblTotalStock.PLCAddressValue = ""
        Me.blblTotalStock.PLCAddressVisible = ""
        Me.blblTotalStock.PollRate = 0
        Me.blblTotalStock.Size = New System.Drawing.Size(86, 31)
        Me.blblTotalStock.TabIndex = 158
        Me.blblTotalStock.Tag = ""
        Me.blblTotalStock.Text = "0"
        Me.blblTotalStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblTotalStock.Value = "0"
        Me.blblTotalStock.ValuePrefix = Nothing
        Me.blblTotalStock.ValueScaleFactor = 1.0R
        Me.blblTotalStock.ValueSuffix = Nothing
        '
        'blblSumStock1
        '
        Me.blblSumStock1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumStock1.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumStock1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumStock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumStock1.CommComponent = Me.ModbusTcpCom1
        Me.blblSumStock1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumStock1.ForeColor = System.Drawing.Color.Black
        Me.blblSumStock1.HighlightColor = System.Drawing.Color.Red
        Me.blblSumStock1.HighlightKeyCharacter = "!"
        Me.blblSumStock1.KeypadAlpahNumeric = False
        Me.blblSumStock1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumStock1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumStock1.KeypadMaxValue = 0.0R
        Me.blblSumStock1.KeypadMinValue = 0.0R
        Me.blblSumStock1.KeypadScaleFactor = 1.0R
        Me.blblSumStock1.KeypadText = Nothing
        Me.blblSumStock1.KeypadWidth = 300
        Me.blblSumStock1.Location = New System.Drawing.Point(433, 121)
        Me.blblSumStock1.Name = "blblSumStock1"
        Me.blblSumStock1.NumericFormat = Nothing
        Me.blblSumStock1.PLCAddressKeypad = ""
        Me.blblSumStock1.PLCAddressValue = ""
        Me.blblSumStock1.PLCAddressVisible = ""
        Me.blblSumStock1.PollRate = 0
        Me.blblSumStock1.Size = New System.Drawing.Size(86, 31)
        Me.blblSumStock1.TabIndex = 153
        Me.blblSumStock1.Tag = ""
        Me.blblSumStock1.Text = "0"
        Me.blblSumStock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumStock1.Value = "0"
        Me.blblSumStock1.ValuePrefix = Nothing
        Me.blblSumStock1.ValueScaleFactor = 1.0R
        Me.blblSumStock1.ValueSuffix = Nothing
        '
        'blblSumStock5
        '
        Me.blblSumStock5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumStock5.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumStock5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumStock5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumStock5.CommComponent = Me.ModbusTcpCom1
        Me.blblSumStock5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumStock5.ForeColor = System.Drawing.Color.Black
        Me.blblSumStock5.HighlightColor = System.Drawing.Color.Red
        Me.blblSumStock5.HighlightKeyCharacter = "!"
        Me.blblSumStock5.KeypadAlpahNumeric = False
        Me.blblSumStock5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumStock5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumStock5.KeypadMaxValue = 0.0R
        Me.blblSumStock5.KeypadMinValue = 0.0R
        Me.blblSumStock5.KeypadScaleFactor = 1.0R
        Me.blblSumStock5.KeypadText = Nothing
        Me.blblSumStock5.KeypadWidth = 300
        Me.blblSumStock5.Location = New System.Drawing.Point(93, 121)
        Me.blblSumStock5.Name = "blblSumStock5"
        Me.blblSumStock5.NumericFormat = Nothing
        Me.blblSumStock5.PLCAddressKeypad = ""
        Me.blblSumStock5.PLCAddressValue = ""
        Me.blblSumStock5.PLCAddressVisible = ""
        Me.blblSumStock5.PollRate = 0
        Me.blblSumStock5.Size = New System.Drawing.Size(86, 31)
        Me.blblSumStock5.TabIndex = 154
        Me.blblSumStock5.Tag = ""
        Me.blblSumStock5.Text = "0"
        Me.blblSumStock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumStock5.Value = "0"
        Me.blblSumStock5.ValuePrefix = Nothing
        Me.blblSumStock5.ValueScaleFactor = 1.0R
        Me.blblSumStock5.ValueSuffix = Nothing
        '
        'blblSumStock2
        '
        Me.blblSumStock2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumStock2.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumStock2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumStock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumStock2.CommComponent = Me.ModbusTcpCom1
        Me.blblSumStock2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumStock2.ForeColor = System.Drawing.Color.Black
        Me.blblSumStock2.HighlightColor = System.Drawing.Color.Red
        Me.blblSumStock2.HighlightKeyCharacter = "!"
        Me.blblSumStock2.KeypadAlpahNumeric = False
        Me.blblSumStock2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumStock2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumStock2.KeypadMaxValue = 0.0R
        Me.blblSumStock2.KeypadMinValue = 0.0R
        Me.blblSumStock2.KeypadScaleFactor = 1.0R
        Me.blblSumStock2.KeypadText = Nothing
        Me.blblSumStock2.KeypadWidth = 300
        Me.blblSumStock2.Location = New System.Drawing.Point(348, 121)
        Me.blblSumStock2.Name = "blblSumStock2"
        Me.blblSumStock2.NumericFormat = Nothing
        Me.blblSumStock2.PLCAddressKeypad = ""
        Me.blblSumStock2.PLCAddressValue = ""
        Me.blblSumStock2.PLCAddressVisible = ""
        Me.blblSumStock2.PollRate = 0
        Me.blblSumStock2.Size = New System.Drawing.Size(86, 31)
        Me.blblSumStock2.TabIndex = 155
        Me.blblSumStock2.Tag = ""
        Me.blblSumStock2.Text = "0"
        Me.blblSumStock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumStock2.Value = "0"
        Me.blblSumStock2.ValuePrefix = Nothing
        Me.blblSumStock2.ValueScaleFactor = 1.0R
        Me.blblSumStock2.ValueSuffix = Nothing
        '
        'blblSumStock4
        '
        Me.blblSumStock4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumStock4.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumStock4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumStock4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumStock4.CommComponent = Me.ModbusTcpCom1
        Me.blblSumStock4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumStock4.ForeColor = System.Drawing.Color.Black
        Me.blblSumStock4.HighlightColor = System.Drawing.Color.Red
        Me.blblSumStock4.HighlightKeyCharacter = "!"
        Me.blblSumStock4.KeypadAlpahNumeric = False
        Me.blblSumStock4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumStock4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumStock4.KeypadMaxValue = 0.0R
        Me.blblSumStock4.KeypadMinValue = 0.0R
        Me.blblSumStock4.KeypadScaleFactor = 1.0R
        Me.blblSumStock4.KeypadText = Nothing
        Me.blblSumStock4.KeypadWidth = 300
        Me.blblSumStock4.Location = New System.Drawing.Point(178, 121)
        Me.blblSumStock4.Name = "blblSumStock4"
        Me.blblSumStock4.NumericFormat = Nothing
        Me.blblSumStock4.PLCAddressKeypad = ""
        Me.blblSumStock4.PLCAddressValue = ""
        Me.blblSumStock4.PLCAddressVisible = ""
        Me.blblSumStock4.PollRate = 0
        Me.blblSumStock4.Size = New System.Drawing.Size(86, 31)
        Me.blblSumStock4.TabIndex = 156
        Me.blblSumStock4.Tag = ""
        Me.blblSumStock4.Text = "0"
        Me.blblSumStock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumStock4.Value = "0"
        Me.blblSumStock4.ValuePrefix = Nothing
        Me.blblSumStock4.ValueScaleFactor = 1.0R
        Me.blblSumStock4.ValueSuffix = Nothing
        '
        'blblSumStock3
        '
        Me.blblSumStock3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblSumStock3.BackColor = System.Drawing.SystemColors.Control
        Me.blblSumStock3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSumStock3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSumStock3.CommComponent = Me.ModbusTcpCom1
        Me.blblSumStock3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSumStock3.ForeColor = System.Drawing.Color.Black
        Me.blblSumStock3.HighlightColor = System.Drawing.Color.Red
        Me.blblSumStock3.HighlightKeyCharacter = "!"
        Me.blblSumStock3.KeypadAlpahNumeric = False
        Me.blblSumStock3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSumStock3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSumStock3.KeypadMaxValue = 0.0R
        Me.blblSumStock3.KeypadMinValue = 0.0R
        Me.blblSumStock3.KeypadScaleFactor = 1.0R
        Me.blblSumStock3.KeypadText = Nothing
        Me.blblSumStock3.KeypadWidth = 300
        Me.blblSumStock3.Location = New System.Drawing.Point(263, 121)
        Me.blblSumStock3.Name = "blblSumStock3"
        Me.blblSumStock3.NumericFormat = Nothing
        Me.blblSumStock3.PLCAddressKeypad = ""
        Me.blblSumStock3.PLCAddressValue = ""
        Me.blblSumStock3.PLCAddressVisible = ""
        Me.blblSumStock3.PollRate = 0
        Me.blblSumStock3.Size = New System.Drawing.Size(86, 31)
        Me.blblSumStock3.TabIndex = 157
        Me.blblSumStock3.Tag = ""
        Me.blblSumStock3.Text = "0"
        Me.blblSumStock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSumStock3.Value = "0"
        Me.blblSumStock3.ValuePrefix = Nothing
        Me.blblSumStock3.ValueScaleFactor = 1.0R
        Me.blblSumStock3.ValueSuffix = Nothing
        '
        'Label12
        '
        Me.Label12.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label12.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label12.Location = New System.Drawing.Point(7, 25)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(86, 65)
        Me.Label12.TabIndex = 142
        Me.Label12.Text = "مجموع"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Sum1
        '
        Me.lblTitle_Sum1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Sum1.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Sum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Sum1.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Sum1.Location = New System.Drawing.Point(433, 25)
        Me.lblTitle_Sum1.Name = "lblTitle_Sum1"
        Me.lblTitle_Sum1.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Sum1.TabIndex = 135
        Me.lblTitle_Sum1.Text = "سیلو 1"
        Me.lblTitle_Sum1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Sum2
        '
        Me.lblTitle_Sum2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Sum2.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Sum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Sum2.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Sum2.Location = New System.Drawing.Point(348, 25)
        Me.lblTitle_Sum2.Name = "lblTitle_Sum2"
        Me.lblTitle_Sum2.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Sum2.TabIndex = 134
        Me.lblTitle_Sum2.Text = "سیلو 2"
        Me.lblTitle_Sum2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Sum3
        '
        Me.lblTitle_Sum3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Sum3.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Sum3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Sum3.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Sum3.Location = New System.Drawing.Point(263, 25)
        Me.lblTitle_Sum3.Name = "lblTitle_Sum3"
        Me.lblTitle_Sum3.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Sum3.TabIndex = 133
        Me.lblTitle_Sum3.Text = "سیلو 3"
        Me.lblTitle_Sum3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Sum4
        '
        Me.lblTitle_Sum4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Sum4.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Sum4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Sum4.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Sum4.Location = New System.Drawing.Point(178, 25)
        Me.lblTitle_Sum4.Name = "lblTitle_Sum4"
        Me.lblTitle_Sum4.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Sum4.TabIndex = 132
        Me.lblTitle_Sum4.Text = "سیلو 4"
        Me.lblTitle_Sum4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Sum5
        '
        Me.lblTitle_Sum5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Sum5.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Sum5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Sum5.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Sum5.Location = New System.Drawing.Point(93, 25)
        Me.lblTitle_Sum5.Name = "lblTitle_Sum5"
        Me.lblTitle_Sum5.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Sum5.TabIndex = 131
        Me.lblTitle_Sum5.Text = "سیلو 5"
        Me.lblTitle_Sum5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.lblLine2_Machine)
        Me.GroupBox3.Controls.Add(Me.lblLine1_Machine)
        Me.GroupBox3.Controls.Add(Me.blblLine2_SumMachine)
        Me.GroupBox3.Controls.Add(Me.blblLine1_SumMachine)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.blblLine2_Machine1)
        Me.GroupBox3.Controls.Add(Me.blblLine2_Machine5)
        Me.GroupBox3.Controls.Add(Me.blblLine2_Machine2)
        Me.GroupBox3.Controls.Add(Me.blblLine2_Machine4)
        Me.GroupBox3.Controls.Add(Me.blblLine2_Machine3)
        Me.GroupBox3.Controls.Add(Me.lblTitle_Machine1)
        Me.GroupBox3.Controls.Add(Me.lblTitle_Machine2)
        Me.GroupBox3.Controls.Add(Me.blblLine1_Machine1)
        Me.GroupBox3.Controls.Add(Me.lblTitle_Machine3)
        Me.GroupBox3.Controls.Add(Me.blblLine1_Machine5)
        Me.GroupBox3.Controls.Add(Me.lblTitle_Machine4)
        Me.GroupBox3.Controls.Add(Me.blblLine1_Machine2)
        Me.GroupBox3.Controls.Add(Me.lblTitle_Machine5)
        Me.GroupBox3.Controls.Add(Me.blblLine1_Machine4)
        Me.GroupBox3.Controls.Add(Me.blblLine1_Machine3)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 30)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(665, 162)
        Me.GroupBox3.TabIndex = 146
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "بارگیری"
        '
        'lblLine2_Machine
        '
        Me.lblLine2_Machine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLine2_Machine.BackColor = System.Drawing.Color.LightGray
        Me.lblLine2_Machine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblLine2_Machine.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.lblLine2_Machine.Location = New System.Drawing.Point(519, 120)
        Me.lblLine2_Machine.Name = "lblLine2_Machine"
        Me.lblLine2_Machine.Size = New System.Drawing.Size(138, 31)
        Me.lblLine2_Machine.TabIndex = 145
        Me.lblLine2_Machine.Text = "کیسه گیری جدید"
        '
        'lblLine1_Machine
        '
        Me.lblLine1_Machine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLine1_Machine.BackColor = System.Drawing.Color.LightGray
        Me.lblLine1_Machine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblLine1_Machine.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.lblLine1_Machine.Location = New System.Drawing.Point(519, 90)
        Me.lblLine1_Machine.Name = "lblLine1_Machine"
        Me.lblLine1_Machine.Size = New System.Drawing.Size(138, 31)
        Me.lblLine1_Machine.TabIndex = 144
        Me.lblLine1_Machine.Text = "کیسه گیری قدیم"
        '
        'blblLine2_SumMachine
        '
        Me.blblLine2_SumMachine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_SumMachine.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblLine2_SumMachine.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_SumMachine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_SumMachine.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_SumMachine.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_SumMachine.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_SumMachine.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_SumMachine.HighlightKeyCharacter = "!"
        Me.blblLine2_SumMachine.KeypadAlpahNumeric = False
        Me.blblLine2_SumMachine.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_SumMachine.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_SumMachine.KeypadMaxValue = 0.0R
        Me.blblLine2_SumMachine.KeypadMinValue = 0.0R
        Me.blblLine2_SumMachine.KeypadScaleFactor = 1.0R
        Me.blblLine2_SumMachine.KeypadText = Nothing
        Me.blblLine2_SumMachine.KeypadWidth = 300
        Me.blblLine2_SumMachine.Location = New System.Drawing.Point(7, 120)
        Me.blblLine2_SumMachine.Name = "blblLine2_SumMachine"
        Me.blblLine2_SumMachine.NumericFormat = Nothing
        Me.blblLine2_SumMachine.PLCAddressKeypad = ""
        Me.blblLine2_SumMachine.PLCAddressValue = ""
        Me.blblLine2_SumMachine.PLCAddressVisible = ""
        Me.blblLine2_SumMachine.PollRate = 0
        Me.blblLine2_SumMachine.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_SumMachine.TabIndex = 143
        Me.blblLine2_SumMachine.Tag = ""
        Me.blblLine2_SumMachine.Text = "0"
        Me.blblLine2_SumMachine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_SumMachine.Value = "0"
        Me.blblLine2_SumMachine.ValuePrefix = Nothing
        Me.blblLine2_SumMachine.ValueScaleFactor = 1.0R
        Me.blblLine2_SumMachine.ValueSuffix = Nothing
        '
        'blblLine1_SumMachine
        '
        Me.blblLine1_SumMachine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_SumMachine.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblLine1_SumMachine.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_SumMachine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_SumMachine.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_SumMachine.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_SumMachine.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_SumMachine.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_SumMachine.HighlightKeyCharacter = "!"
        Me.blblLine1_SumMachine.KeypadAlpahNumeric = False
        Me.blblLine1_SumMachine.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_SumMachine.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_SumMachine.KeypadMaxValue = 0.0R
        Me.blblLine1_SumMachine.KeypadMinValue = 0.0R
        Me.blblLine1_SumMachine.KeypadScaleFactor = 1.0R
        Me.blblLine1_SumMachine.KeypadText = Nothing
        Me.blblLine1_SumMachine.KeypadWidth = 300
        Me.blblLine1_SumMachine.Location = New System.Drawing.Point(7, 90)
        Me.blblLine1_SumMachine.Name = "blblLine1_SumMachine"
        Me.blblLine1_SumMachine.NumericFormat = Nothing
        Me.blblLine1_SumMachine.PLCAddressKeypad = ""
        Me.blblLine1_SumMachine.PLCAddressValue = ""
        Me.blblLine1_SumMachine.PLCAddressVisible = ""
        Me.blblLine1_SumMachine.PollRate = 0
        Me.blblLine1_SumMachine.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_SumMachine.TabIndex = 141
        Me.blblLine1_SumMachine.Tag = ""
        Me.blblLine1_SumMachine.Text = "0"
        Me.blblLine1_SumMachine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_SumMachine.Value = "0"
        Me.blblLine1_SumMachine.ValuePrefix = Nothing
        Me.blblLine1_SumMachine.ValueScaleFactor = 1.0R
        Me.blblLine1_SumMachine.ValueSuffix = Nothing
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(7, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 65)
        Me.Label3.TabIndex = 142
        Me.Label3.Text = "جمع بارگیری"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine2_Machine1
        '
        Me.blblLine2_Machine1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Machine1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Machine1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Machine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Machine1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Machine1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Machine1.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Machine1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Machine1.HighlightKeyCharacter = "!"
        Me.blblLine2_Machine1.KeypadAlpahNumeric = False
        Me.blblLine2_Machine1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Machine1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Machine1.KeypadMaxValue = 0.0R
        Me.blblLine2_Machine1.KeypadMinValue = 0.0R
        Me.blblLine2_Machine1.KeypadScaleFactor = 1.0R
        Me.blblLine2_Machine1.KeypadText = Nothing
        Me.blblLine2_Machine1.KeypadWidth = 300
        Me.blblLine2_Machine1.Location = New System.Drawing.Point(433, 120)
        Me.blblLine2_Machine1.Name = "blblLine2_Machine1"
        Me.blblLine2_Machine1.NumericFormat = Nothing
        Me.blblLine2_Machine1.PLCAddressKeypad = ""
        Me.blblLine2_Machine1.PLCAddressValue = ""
        Me.blblLine2_Machine1.PLCAddressVisible = ""
        Me.blblLine2_Machine1.PollRate = 0
        Me.blblLine2_Machine1.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Machine1.TabIndex = 136
        Me.blblLine2_Machine1.Tag = ""
        Me.blblLine2_Machine1.Text = "0"
        Me.blblLine2_Machine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Machine1.Value = "0"
        Me.blblLine2_Machine1.ValuePrefix = Nothing
        Me.blblLine2_Machine1.ValueScaleFactor = 1.0R
        Me.blblLine2_Machine1.ValueSuffix = Nothing
        '
        'blblLine2_Machine5
        '
        Me.blblLine2_Machine5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Machine5.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Machine5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Machine5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Machine5.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Machine5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Machine5.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Machine5.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Machine5.HighlightKeyCharacter = "!"
        Me.blblLine2_Machine5.KeypadAlpahNumeric = False
        Me.blblLine2_Machine5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Machine5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Machine5.KeypadMaxValue = 0.0R
        Me.blblLine2_Machine5.KeypadMinValue = 0.0R
        Me.blblLine2_Machine5.KeypadScaleFactor = 1.0R
        Me.blblLine2_Machine5.KeypadText = Nothing
        Me.blblLine2_Machine5.KeypadWidth = 300
        Me.blblLine2_Machine5.Location = New System.Drawing.Point(93, 120)
        Me.blblLine2_Machine5.Name = "blblLine2_Machine5"
        Me.blblLine2_Machine5.NumericFormat = Nothing
        Me.blblLine2_Machine5.PLCAddressKeypad = ""
        Me.blblLine2_Machine5.PLCAddressValue = ""
        Me.blblLine2_Machine5.PLCAddressVisible = ""
        Me.blblLine2_Machine5.PollRate = 0
        Me.blblLine2_Machine5.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Machine5.TabIndex = 137
        Me.blblLine2_Machine5.Tag = ""
        Me.blblLine2_Machine5.Text = "0"
        Me.blblLine2_Machine5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Machine5.Value = "0"
        Me.blblLine2_Machine5.ValuePrefix = Nothing
        Me.blblLine2_Machine5.ValueScaleFactor = 1.0R
        Me.blblLine2_Machine5.ValueSuffix = Nothing
        '
        'blblLine2_Machine2
        '
        Me.blblLine2_Machine2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Machine2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Machine2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Machine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Machine2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Machine2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Machine2.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Machine2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Machine2.HighlightKeyCharacter = "!"
        Me.blblLine2_Machine2.KeypadAlpahNumeric = False
        Me.blblLine2_Machine2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Machine2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Machine2.KeypadMaxValue = 0.0R
        Me.blblLine2_Machine2.KeypadMinValue = 0.0R
        Me.blblLine2_Machine2.KeypadScaleFactor = 1.0R
        Me.blblLine2_Machine2.KeypadText = Nothing
        Me.blblLine2_Machine2.KeypadWidth = 300
        Me.blblLine2_Machine2.Location = New System.Drawing.Point(348, 120)
        Me.blblLine2_Machine2.Name = "blblLine2_Machine2"
        Me.blblLine2_Machine2.NumericFormat = Nothing
        Me.blblLine2_Machine2.PLCAddressKeypad = ""
        Me.blblLine2_Machine2.PLCAddressValue = ""
        Me.blblLine2_Machine2.PLCAddressVisible = ""
        Me.blblLine2_Machine2.PollRate = 0
        Me.blblLine2_Machine2.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Machine2.TabIndex = 138
        Me.blblLine2_Machine2.Tag = ""
        Me.blblLine2_Machine2.Text = "0"
        Me.blblLine2_Machine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Machine2.Value = "0"
        Me.blblLine2_Machine2.ValuePrefix = Nothing
        Me.blblLine2_Machine2.ValueScaleFactor = 1.0R
        Me.blblLine2_Machine2.ValueSuffix = Nothing
        '
        'blblLine2_Machine4
        '
        Me.blblLine2_Machine4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Machine4.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Machine4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Machine4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Machine4.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Machine4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Machine4.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Machine4.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Machine4.HighlightKeyCharacter = "!"
        Me.blblLine2_Machine4.KeypadAlpahNumeric = False
        Me.blblLine2_Machine4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Machine4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Machine4.KeypadMaxValue = 0.0R
        Me.blblLine2_Machine4.KeypadMinValue = 0.0R
        Me.blblLine2_Machine4.KeypadScaleFactor = 1.0R
        Me.blblLine2_Machine4.KeypadText = Nothing
        Me.blblLine2_Machine4.KeypadWidth = 300
        Me.blblLine2_Machine4.Location = New System.Drawing.Point(178, 120)
        Me.blblLine2_Machine4.Name = "blblLine2_Machine4"
        Me.blblLine2_Machine4.NumericFormat = Nothing
        Me.blblLine2_Machine4.PLCAddressKeypad = ""
        Me.blblLine2_Machine4.PLCAddressValue = ""
        Me.blblLine2_Machine4.PLCAddressVisible = ""
        Me.blblLine2_Machine4.PollRate = 0
        Me.blblLine2_Machine4.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Machine4.TabIndex = 139
        Me.blblLine2_Machine4.Tag = ""
        Me.blblLine2_Machine4.Text = "0"
        Me.blblLine2_Machine4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Machine4.Value = "0"
        Me.blblLine2_Machine4.ValuePrefix = Nothing
        Me.blblLine2_Machine4.ValueScaleFactor = 1.0R
        Me.blblLine2_Machine4.ValueSuffix = Nothing
        '
        'blblLine2_Machine3
        '
        Me.blblLine2_Machine3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Machine3.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Machine3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Machine3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Machine3.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Machine3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Machine3.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Machine3.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Machine3.HighlightKeyCharacter = "!"
        Me.blblLine2_Machine3.KeypadAlpahNumeric = False
        Me.blblLine2_Machine3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Machine3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Machine3.KeypadMaxValue = 0.0R
        Me.blblLine2_Machine3.KeypadMinValue = 0.0R
        Me.blblLine2_Machine3.KeypadScaleFactor = 1.0R
        Me.blblLine2_Machine3.KeypadText = Nothing
        Me.blblLine2_Machine3.KeypadWidth = 300
        Me.blblLine2_Machine3.Location = New System.Drawing.Point(263, 120)
        Me.blblLine2_Machine3.Name = "blblLine2_Machine3"
        Me.blblLine2_Machine3.NumericFormat = Nothing
        Me.blblLine2_Machine3.PLCAddressKeypad = ""
        Me.blblLine2_Machine3.PLCAddressValue = ""
        Me.blblLine2_Machine3.PLCAddressVisible = ""
        Me.blblLine2_Machine3.PollRate = 0
        Me.blblLine2_Machine3.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Machine3.TabIndex = 140
        Me.blblLine2_Machine3.Tag = ""
        Me.blblLine2_Machine3.Text = "0"
        Me.blblLine2_Machine3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Machine3.Value = "0"
        Me.blblLine2_Machine3.ValuePrefix = Nothing
        Me.blblLine2_Machine3.ValueScaleFactor = 1.0R
        Me.blblLine2_Machine3.ValueSuffix = Nothing
        '
        'lblTitle_Machine1
        '
        Me.lblTitle_Machine1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Machine1.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Machine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Machine1.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Machine1.Location = New System.Drawing.Point(433, 25)
        Me.lblTitle_Machine1.Name = "lblTitle_Machine1"
        Me.lblTitle_Machine1.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Machine1.TabIndex = 135
        Me.lblTitle_Machine1.Text = "سیلو 1"
        Me.lblTitle_Machine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTitle_Machine2
        '
        Me.lblTitle_Machine2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Machine2.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Machine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Machine2.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Machine2.Location = New System.Drawing.Point(348, 25)
        Me.lblTitle_Machine2.Name = "lblTitle_Machine2"
        Me.lblTitle_Machine2.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Machine2.TabIndex = 134
        Me.lblTitle_Machine2.Text = "سیلو 2"
        Me.lblTitle_Machine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine1_Machine1
        '
        Me.blblLine1_Machine1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Machine1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Machine1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Machine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Machine1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Machine1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Machine1.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Machine1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Machine1.HighlightKeyCharacter = "!"
        Me.blblLine1_Machine1.KeypadAlpahNumeric = False
        Me.blblLine1_Machine1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Machine1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Machine1.KeypadMaxValue = 0.0R
        Me.blblLine1_Machine1.KeypadMinValue = 0.0R
        Me.blblLine1_Machine1.KeypadScaleFactor = 1.0R
        Me.blblLine1_Machine1.KeypadText = Nothing
        Me.blblLine1_Machine1.KeypadWidth = 300
        Me.blblLine1_Machine1.Location = New System.Drawing.Point(433, 90)
        Me.blblLine1_Machine1.Name = "blblLine1_Machine1"
        Me.blblLine1_Machine1.NumericFormat = Nothing
        Me.blblLine1_Machine1.PLCAddressKeypad = ""
        Me.blblLine1_Machine1.PLCAddressValue = ""
        Me.blblLine1_Machine1.PLCAddressVisible = ""
        Me.blblLine1_Machine1.PollRate = 0
        Me.blblLine1_Machine1.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Machine1.TabIndex = 125
        Me.blblLine1_Machine1.Tag = ""
        Me.blblLine1_Machine1.Text = "0"
        Me.blblLine1_Machine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Machine1.Value = "0"
        Me.blblLine1_Machine1.ValuePrefix = Nothing
        Me.blblLine1_Machine1.ValueScaleFactor = 1.0R
        Me.blblLine1_Machine1.ValueSuffix = Nothing
        '
        'lblTitle_Machine3
        '
        Me.lblTitle_Machine3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Machine3.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Machine3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Machine3.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Machine3.Location = New System.Drawing.Point(263, 25)
        Me.lblTitle_Machine3.Name = "lblTitle_Machine3"
        Me.lblTitle_Machine3.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Machine3.TabIndex = 133
        Me.lblTitle_Machine3.Text = "سیلو 3"
        Me.lblTitle_Machine3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine1_Machine5
        '
        Me.blblLine1_Machine5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Machine5.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Machine5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Machine5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Machine5.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Machine5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Machine5.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Machine5.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Machine5.HighlightKeyCharacter = "!"
        Me.blblLine1_Machine5.KeypadAlpahNumeric = False
        Me.blblLine1_Machine5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Machine5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Machine5.KeypadMaxValue = 0.0R
        Me.blblLine1_Machine5.KeypadMinValue = 0.0R
        Me.blblLine1_Machine5.KeypadScaleFactor = 1.0R
        Me.blblLine1_Machine5.KeypadText = Nothing
        Me.blblLine1_Machine5.KeypadWidth = 300
        Me.blblLine1_Machine5.Location = New System.Drawing.Point(93, 90)
        Me.blblLine1_Machine5.Name = "blblLine1_Machine5"
        Me.blblLine1_Machine5.NumericFormat = Nothing
        Me.blblLine1_Machine5.PLCAddressKeypad = ""
        Me.blblLine1_Machine5.PLCAddressValue = ""
        Me.blblLine1_Machine5.PLCAddressVisible = ""
        Me.blblLine1_Machine5.PollRate = 0
        Me.blblLine1_Machine5.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Machine5.TabIndex = 125
        Me.blblLine1_Machine5.Tag = ""
        Me.blblLine1_Machine5.Text = "0"
        Me.blblLine1_Machine5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Machine5.Value = "0"
        Me.blblLine1_Machine5.ValuePrefix = Nothing
        Me.blblLine1_Machine5.ValueScaleFactor = 1.0R
        Me.blblLine1_Machine5.ValueSuffix = Nothing
        '
        'lblTitle_Machine4
        '
        Me.lblTitle_Machine4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Machine4.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Machine4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Machine4.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Machine4.Location = New System.Drawing.Point(178, 25)
        Me.lblTitle_Machine4.Name = "lblTitle_Machine4"
        Me.lblTitle_Machine4.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Machine4.TabIndex = 132
        Me.lblTitle_Machine4.Text = "سیلو 4"
        Me.lblTitle_Machine4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine1_Machine2
        '
        Me.blblLine1_Machine2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Machine2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Machine2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Machine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Machine2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Machine2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Machine2.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Machine2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Machine2.HighlightKeyCharacter = "!"
        Me.blblLine1_Machine2.KeypadAlpahNumeric = False
        Me.blblLine1_Machine2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Machine2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Machine2.KeypadMaxValue = 0.0R
        Me.blblLine1_Machine2.KeypadMinValue = 0.0R
        Me.blblLine1_Machine2.KeypadScaleFactor = 1.0R
        Me.blblLine1_Machine2.KeypadText = Nothing
        Me.blblLine1_Machine2.KeypadWidth = 300
        Me.blblLine1_Machine2.Location = New System.Drawing.Point(348, 90)
        Me.blblLine1_Machine2.Name = "blblLine1_Machine2"
        Me.blblLine1_Machine2.NumericFormat = Nothing
        Me.blblLine1_Machine2.PLCAddressKeypad = ""
        Me.blblLine1_Machine2.PLCAddressValue = ""
        Me.blblLine1_Machine2.PLCAddressVisible = ""
        Me.blblLine1_Machine2.PollRate = 0
        Me.blblLine1_Machine2.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Machine2.TabIndex = 125
        Me.blblLine1_Machine2.Tag = ""
        Me.blblLine1_Machine2.Text = "0"
        Me.blblLine1_Machine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Machine2.Value = "0"
        Me.blblLine1_Machine2.ValuePrefix = Nothing
        Me.blblLine1_Machine2.ValueScaleFactor = 1.0R
        Me.blblLine1_Machine2.ValueSuffix = Nothing
        '
        'lblTitle_Machine5
        '
        Me.lblTitle_Machine5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitle_Machine5.BackColor = System.Drawing.Color.LightGray
        Me.lblTitle_Machine5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTitle_Machine5.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle_Machine5.Location = New System.Drawing.Point(93, 25)
        Me.lblTitle_Machine5.Name = "lblTitle_Machine5"
        Me.lblTitle_Machine5.Size = New System.Drawing.Size(86, 65)
        Me.lblTitle_Machine5.TabIndex = 131
        Me.lblTitle_Machine5.Text = "سیلو 5"
        Me.lblTitle_Machine5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine1_Machine4
        '
        Me.blblLine1_Machine4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Machine4.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Machine4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Machine4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Machine4.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Machine4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Machine4.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Machine4.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Machine4.HighlightKeyCharacter = "!"
        Me.blblLine1_Machine4.KeypadAlpahNumeric = False
        Me.blblLine1_Machine4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Machine4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Machine4.KeypadMaxValue = 0.0R
        Me.blblLine1_Machine4.KeypadMinValue = 0.0R
        Me.blblLine1_Machine4.KeypadScaleFactor = 1.0R
        Me.blblLine1_Machine4.KeypadText = Nothing
        Me.blblLine1_Machine4.KeypadWidth = 300
        Me.blblLine1_Machine4.Location = New System.Drawing.Point(178, 90)
        Me.blblLine1_Machine4.Name = "blblLine1_Machine4"
        Me.blblLine1_Machine4.NumericFormat = Nothing
        Me.blblLine1_Machine4.PLCAddressKeypad = ""
        Me.blblLine1_Machine4.PLCAddressValue = ""
        Me.blblLine1_Machine4.PLCAddressVisible = ""
        Me.blblLine1_Machine4.PollRate = 0
        Me.blblLine1_Machine4.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Machine4.TabIndex = 125
        Me.blblLine1_Machine4.Tag = ""
        Me.blblLine1_Machine4.Text = "0"
        Me.blblLine1_Machine4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Machine4.Value = "0"
        Me.blblLine1_Machine4.ValuePrefix = Nothing
        Me.blblLine1_Machine4.ValueScaleFactor = 1.0R
        Me.blblLine1_Machine4.ValueSuffix = Nothing
        '
        'blblLine1_Machine3
        '
        Me.blblLine1_Machine3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Machine3.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Machine3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Machine3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Machine3.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Machine3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Machine3.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Machine3.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Machine3.HighlightKeyCharacter = "!"
        Me.blblLine1_Machine3.KeypadAlpahNumeric = False
        Me.blblLine1_Machine3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Machine3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Machine3.KeypadMaxValue = 0.0R
        Me.blblLine1_Machine3.KeypadMinValue = 0.0R
        Me.blblLine1_Machine3.KeypadScaleFactor = 1.0R
        Me.blblLine1_Machine3.KeypadText = Nothing
        Me.blblLine1_Machine3.KeypadWidth = 300
        Me.blblLine1_Machine3.Location = New System.Drawing.Point(263, 90)
        Me.blblLine1_Machine3.Name = "blblLine1_Machine3"
        Me.blblLine1_Machine3.NumericFormat = Nothing
        Me.blblLine1_Machine3.PLCAddressKeypad = ""
        Me.blblLine1_Machine3.PLCAddressValue = ""
        Me.blblLine1_Machine3.PLCAddressVisible = ""
        Me.blblLine1_Machine3.PollRate = 0
        Me.blblLine1_Machine3.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Machine3.TabIndex = 125
        Me.blblLine1_Machine3.Tag = ""
        Me.blblLine1_Machine3.Text = "0"
        Me.blblLine1_Machine3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Machine3.Value = "0"
        Me.blblLine1_Machine3.ValuePrefix = Nothing
        Me.blblLine1_Machine3.ValueScaleFactor = 1.0R
        Me.blblLine1_Machine3.ValueSuffix = Nothing
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.lblLine2_Stock)
        Me.GroupBox2.Controls.Add(Me.lblLine1_Stock)
        Me.GroupBox2.Controls.Add(Me.blblLine2_SumStock)
        Me.GroupBox2.Controls.Add(Me.blblLine1_SumStock)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.blblLine2_Stock1)
        Me.GroupBox2.Controls.Add(Me.blblLine2_Stock5)
        Me.GroupBox2.Controls.Add(Me.blblLine2_Stock2)
        Me.GroupBox2.Controls.Add(Me.blblLine2_Stock4)
        Me.GroupBox2.Controls.Add(Me.blblLine2_Stock3)
        Me.GroupBox2.Controls.Add(Me.lblTitle_Stock1)
        Me.GroupBox2.Controls.Add(Me.lblTitle_Stock2)
        Me.GroupBox2.Controls.Add(Me.blblLine1_Stock1)
        Me.GroupBox2.Controls.Add(Me.lblTitle_Stock3)
        Me.GroupBox2.Controls.Add(Me.blblLine1_Stock5)
        Me.GroupBox2.Controls.Add(Me.lblTitle_Stock4)
        Me.GroupBox2.Controls.Add(Me.blblLine1_Stock2)
        Me.GroupBox2.Controls.Add(Me.lblTitle_Stock5)
        Me.GroupBox2.Controls.Add(Me.blblLine1_Stock4)
        Me.GroupBox2.Controls.Add(Me.blblLine1_Stock3)
        Me.GroupBox2.Location = New System.Drawing.Point(8, 198)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(665, 162)
        Me.GroupBox2.TabIndex = 126
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "انبار"
        '
        'lblLine2_Stock
        '
        Me.lblLine2_Stock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLine2_Stock.BackColor = System.Drawing.Color.LightGray
        Me.lblLine2_Stock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblLine2_Stock.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.lblLine2_Stock.Location = New System.Drawing.Point(519, 120)
        Me.lblLine2_Stock.Name = "lblLine2_Stock"
        Me.lblLine2_Stock.Size = New System.Drawing.Size(138, 31)
        Me.lblLine2_Stock.TabIndex = 145
        Me.lblLine2_Stock.Text = "کیسه گیری جدید"
        '
        'lblLine1_Stock
        '
        Me.lblLine1_Stock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLine1_Stock.BackColor = System.Drawing.Color.LightGray
        Me.lblLine1_Stock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblLine1_Stock.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.lblLine1_Stock.Location = New System.Drawing.Point(519, 90)
        Me.lblLine1_Stock.Name = "lblLine1_Stock"
        Me.lblLine1_Stock.Size = New System.Drawing.Size(138, 31)
        Me.lblLine1_Stock.TabIndex = 144
        Me.lblLine1_Stock.Text = "کیسه گیری قدیم"
        '
        'blblLine2_SumStock
        '
        Me.blblLine2_SumStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_SumStock.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblLine2_SumStock.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_SumStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_SumStock.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_SumStock.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_SumStock.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_SumStock.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_SumStock.HighlightKeyCharacter = "!"
        Me.blblLine2_SumStock.KeypadAlpahNumeric = False
        Me.blblLine2_SumStock.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_SumStock.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_SumStock.KeypadMaxValue = 0.0R
        Me.blblLine2_SumStock.KeypadMinValue = 0.0R
        Me.blblLine2_SumStock.KeypadScaleFactor = 1.0R
        Me.blblLine2_SumStock.KeypadText = Nothing
        Me.blblLine2_SumStock.KeypadWidth = 300
        Me.blblLine2_SumStock.Location = New System.Drawing.Point(7, 120)
        Me.blblLine2_SumStock.Name = "blblLine2_SumStock"
        Me.blblLine2_SumStock.NumericFormat = Nothing
        Me.blblLine2_SumStock.PLCAddressKeypad = ""
        Me.blblLine2_SumStock.PLCAddressValue = ""
        Me.blblLine2_SumStock.PLCAddressVisible = ""
        Me.blblLine2_SumStock.PollRate = 0
        Me.blblLine2_SumStock.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_SumStock.TabIndex = 143
        Me.blblLine2_SumStock.Tag = ""
        Me.blblLine2_SumStock.Text = "0"
        Me.blblLine2_SumStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_SumStock.Value = "0"
        Me.blblLine2_SumStock.ValuePrefix = Nothing
        Me.blblLine2_SumStock.ValueScaleFactor = 1.0R
        Me.blblLine2_SumStock.ValueSuffix = Nothing
        '
        'blblLine1_SumStock
        '
        Me.blblLine1_SumStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_SumStock.BackColor = System.Drawing.SystemColors.ControlDark
        Me.blblLine1_SumStock.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_SumStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_SumStock.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_SumStock.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_SumStock.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_SumStock.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_SumStock.HighlightKeyCharacter = "!"
        Me.blblLine1_SumStock.KeypadAlpahNumeric = False
        Me.blblLine1_SumStock.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_SumStock.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_SumStock.KeypadMaxValue = 0.0R
        Me.blblLine1_SumStock.KeypadMinValue = 0.0R
        Me.blblLine1_SumStock.KeypadScaleFactor = 1.0R
        Me.blblLine1_SumStock.KeypadText = Nothing
        Me.blblLine1_SumStock.KeypadWidth = 300
        Me.blblLine1_SumStock.Location = New System.Drawing.Point(7, 90)
        Me.blblLine1_SumStock.Name = "blblLine1_SumStock"
        Me.blblLine1_SumStock.NumericFormat = Nothing
        Me.blblLine1_SumStock.PLCAddressKeypad = ""
        Me.blblLine1_SumStock.PLCAddressValue = ""
        Me.blblLine1_SumStock.PLCAddressVisible = ""
        Me.blblLine1_SumStock.PollRate = 0
        Me.blblLine1_SumStock.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_SumStock.TabIndex = 141
        Me.blblLine1_SumStock.Tag = ""
        Me.blblLine1_SumStock.Text = "0"
        Me.blblLine1_SumStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_SumStock.Value = "0"
        Me.blblLine1_SumStock.ValuePrefix = Nothing
        Me.blblLine1_SumStock.ValueScaleFactor = 1.0R
        Me.blblLine1_SumStock.ValueSuffix = Nothing
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label6.Location = New System.Drawing.Point(7, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 65)
        Me.Label6.TabIndex = 142
        Me.Label6.Text = "جمع انبار"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'blblLine2_Stock1
        '
        Me.blblLine2_Stock1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Stock1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Stock1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Stock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Stock1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Stock1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Stock1.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Stock1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Stock1.HighlightKeyCharacter = "!"
        Me.blblLine2_Stock1.KeypadAlpahNumeric = False
        Me.blblLine2_Stock1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Stock1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Stock1.KeypadMaxValue = 0.0R
        Me.blblLine2_Stock1.KeypadMinValue = 0.0R
        Me.blblLine2_Stock1.KeypadScaleFactor = 1.0R
        Me.blblLine2_Stock1.KeypadText = Nothing
        Me.blblLine2_Stock1.KeypadWidth = 300
        Me.blblLine2_Stock1.Location = New System.Drawing.Point(433, 120)
        Me.blblLine2_Stock1.Name = "blblLine2_Stock1"
        Me.blblLine2_Stock1.NumericFormat = Nothing
        Me.blblLine2_Stock1.PLCAddressKeypad = ""
        Me.blblLine2_Stock1.PLCAddressValue = ""
        Me.blblLine2_Stock1.PLCAddressVisible = ""
        Me.blblLine2_Stock1.PollRate = 0
        Me.blblLine2_Stock1.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Stock1.TabIndex = 136
        Me.blblLine2_Stock1.Tag = ""
        Me.blblLine2_Stock1.Text = "0"
        Me.blblLine2_Stock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Stock1.Value = "0"
        Me.blblLine2_Stock1.ValuePrefix = Nothing
        Me.blblLine2_Stock1.ValueScaleFactor = 1.0R
        Me.blblLine2_Stock1.ValueSuffix = Nothing
        '
        'blblLine2_Stock5
        '
        Me.blblLine2_Stock5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Stock5.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Stock5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Stock5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Stock5.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Stock5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Stock5.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Stock5.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Stock5.HighlightKeyCharacter = "!"
        Me.blblLine2_Stock5.KeypadAlpahNumeric = False
        Me.blblLine2_Stock5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Stock5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Stock5.KeypadMaxValue = 0.0R
        Me.blblLine2_Stock5.KeypadMinValue = 0.0R
        Me.blblLine2_Stock5.KeypadScaleFactor = 1.0R
        Me.blblLine2_Stock5.KeypadText = Nothing
        Me.blblLine2_Stock5.KeypadWidth = 300
        Me.blblLine2_Stock5.Location = New System.Drawing.Point(93, 120)
        Me.blblLine2_Stock5.Name = "blblLine2_Stock5"
        Me.blblLine2_Stock5.NumericFormat = Nothing
        Me.blblLine2_Stock5.PLCAddressKeypad = ""
        Me.blblLine2_Stock5.PLCAddressValue = ""
        Me.blblLine2_Stock5.PLCAddressVisible = ""
        Me.blblLine2_Stock5.PollRate = 0
        Me.blblLine2_Stock5.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Stock5.TabIndex = 137
        Me.blblLine2_Stock5.Tag = ""
        Me.blblLine2_Stock5.Text = "0"
        Me.blblLine2_Stock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Stock5.Value = "0"
        Me.blblLine2_Stock5.ValuePrefix = Nothing
        Me.blblLine2_Stock5.ValueScaleFactor = 1.0R
        Me.blblLine2_Stock5.ValueSuffix = Nothing
        '
        'blblLine2_Stock2
        '
        Me.blblLine2_Stock2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Stock2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Stock2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Stock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Stock2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Stock2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Stock2.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Stock2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Stock2.HighlightKeyCharacter = "!"
        Me.blblLine2_Stock2.KeypadAlpahNumeric = False
        Me.blblLine2_Stock2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Stock2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Stock2.KeypadMaxValue = 0.0R
        Me.blblLine2_Stock2.KeypadMinValue = 0.0R
        Me.blblLine2_Stock2.KeypadScaleFactor = 1.0R
        Me.blblLine2_Stock2.KeypadText = Nothing
        Me.blblLine2_Stock2.KeypadWidth = 300
        Me.blblLine2_Stock2.Location = New System.Drawing.Point(348, 120)
        Me.blblLine2_Stock2.Name = "blblLine2_Stock2"
        Me.blblLine2_Stock2.NumericFormat = Nothing
        Me.blblLine2_Stock2.PLCAddressKeypad = ""
        Me.blblLine2_Stock2.PLCAddressValue = ""
        Me.blblLine2_Stock2.PLCAddressVisible = ""
        Me.blblLine2_Stock2.PollRate = 0
        Me.blblLine2_Stock2.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Stock2.TabIndex = 138
        Me.blblLine2_Stock2.Tag = ""
        Me.blblLine2_Stock2.Text = "0"
        Me.blblLine2_Stock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Stock2.Value = "0"
        Me.blblLine2_Stock2.ValuePrefix = Nothing
        Me.blblLine2_Stock2.ValueScaleFactor = 1.0R
        Me.blblLine2_Stock2.ValueSuffix = Nothing
        '
        'blblLine2_Stock4
        '
        Me.blblLine2_Stock4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Stock4.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Stock4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Stock4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Stock4.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Stock4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Stock4.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Stock4.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Stock4.HighlightKeyCharacter = "!"
        Me.blblLine2_Stock4.KeypadAlpahNumeric = False
        Me.blblLine2_Stock4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Stock4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Stock4.KeypadMaxValue = 0.0R
        Me.blblLine2_Stock4.KeypadMinValue = 0.0R
        Me.blblLine2_Stock4.KeypadScaleFactor = 1.0R
        Me.blblLine2_Stock4.KeypadText = Nothing
        Me.blblLine2_Stock4.KeypadWidth = 300
        Me.blblLine2_Stock4.Location = New System.Drawing.Point(178, 120)
        Me.blblLine2_Stock4.Name = "blblLine2_Stock4"
        Me.blblLine2_Stock4.NumericFormat = Nothing
        Me.blblLine2_Stock4.PLCAddressKeypad = ""
        Me.blblLine2_Stock4.PLCAddressValue = ""
        Me.blblLine2_Stock4.PLCAddressVisible = ""
        Me.blblLine2_Stock4.PollRate = 0
        Me.blblLine2_Stock4.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Stock4.TabIndex = 139
        Me.blblLine2_Stock4.Tag = ""
        Me.blblLine2_Stock4.Text = "0"
        Me.blblLine2_Stock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Stock4.Value = "0"
        Me.blblLine2_Stock4.ValuePrefix = Nothing
        Me.blblLine2_Stock4.ValueScaleFactor = 1.0R
        Me.blblLine2_Stock4.ValueSuffix = Nothing
        '
        'blblLine2_Stock3
        '
        Me.blblLine2_Stock3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine2_Stock3.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine2_Stock3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine2_Stock3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine2_Stock3.CommComponent = Me.ModbusTcpCom1
        Me.blblLine2_Stock3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine2_Stock3.ForeColor = System.Drawing.Color.Black
        Me.blblLine2_Stock3.HighlightColor = System.Drawing.Color.Red
        Me.blblLine2_Stock3.HighlightKeyCharacter = "!"
        Me.blblLine2_Stock3.KeypadAlpahNumeric = False
        Me.blblLine2_Stock3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine2_Stock3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine2_Stock3.KeypadMaxValue = 0.0R
        Me.blblLine2_Stock3.KeypadMinValue = 0.0R
        Me.blblLine2_Stock3.KeypadScaleFactor = 1.0R
        Me.blblLine2_Stock3.KeypadText = Nothing
        Me.blblLine2_Stock3.KeypadWidth = 300
        Me.blblLine2_Stock3.Location = New System.Drawing.Point(263, 120)
        Me.blblLine2_Stock3.Name = "blblLine2_Stock3"
        Me.blblLine2_Stock3.NumericFormat = Nothing
        Me.blblLine2_Stock3.PLCAddressKeypad = ""
        Me.blblLine2_Stock3.PLCAddressValue = ""
        Me.blblLine2_Stock3.PLCAddressVisible = ""
        Me.blblLine2_Stock3.PollRate = 0
        Me.blblLine2_Stock3.Size = New System.Drawing.Size(86, 31)
        Me.blblLine2_Stock3.TabIndex = 140
        Me.blblLine2_Stock3.Tag = ""
        Me.blblLine2_Stock3.Text = "0"
        Me.blblLine2_Stock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine2_Stock3.Value = "0"
        Me.blblLine2_Stock3.ValuePrefix = Nothing
        Me.blblLine2_Stock3.ValueScaleFactor = 1.0R
        Me.blblLine2_Stock3.ValueSuffix = Nothing
        '
        'blblLine1_Stock1
        '
        Me.blblLine1_Stock1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Stock1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Stock1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Stock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Stock1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Stock1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Stock1.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Stock1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Stock1.HighlightKeyCharacter = "!"
        Me.blblLine1_Stock1.KeypadAlpahNumeric = False
        Me.blblLine1_Stock1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Stock1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Stock1.KeypadMaxValue = 0.0R
        Me.blblLine1_Stock1.KeypadMinValue = 0.0R
        Me.blblLine1_Stock1.KeypadScaleFactor = 1.0R
        Me.blblLine1_Stock1.KeypadText = Nothing
        Me.blblLine1_Stock1.KeypadWidth = 300
        Me.blblLine1_Stock1.Location = New System.Drawing.Point(433, 90)
        Me.blblLine1_Stock1.Name = "blblLine1_Stock1"
        Me.blblLine1_Stock1.NumericFormat = Nothing
        Me.blblLine1_Stock1.PLCAddressKeypad = ""
        Me.blblLine1_Stock1.PLCAddressValue = ""
        Me.blblLine1_Stock1.PLCAddressVisible = ""
        Me.blblLine1_Stock1.PollRate = 0
        Me.blblLine1_Stock1.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Stock1.TabIndex = 125
        Me.blblLine1_Stock1.Tag = ""
        Me.blblLine1_Stock1.Text = "0"
        Me.blblLine1_Stock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Stock1.Value = "0"
        Me.blblLine1_Stock1.ValuePrefix = Nothing
        Me.blblLine1_Stock1.ValueScaleFactor = 1.0R
        Me.blblLine1_Stock1.ValueSuffix = Nothing
        '
        'blblLine1_Stock5
        '
        Me.blblLine1_Stock5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Stock5.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Stock5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Stock5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Stock5.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Stock5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Stock5.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Stock5.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Stock5.HighlightKeyCharacter = "!"
        Me.blblLine1_Stock5.KeypadAlpahNumeric = False
        Me.blblLine1_Stock5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Stock5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Stock5.KeypadMaxValue = 0.0R
        Me.blblLine1_Stock5.KeypadMinValue = 0.0R
        Me.blblLine1_Stock5.KeypadScaleFactor = 1.0R
        Me.blblLine1_Stock5.KeypadText = Nothing
        Me.blblLine1_Stock5.KeypadWidth = 300
        Me.blblLine1_Stock5.Location = New System.Drawing.Point(93, 90)
        Me.blblLine1_Stock5.Name = "blblLine1_Stock5"
        Me.blblLine1_Stock5.NumericFormat = Nothing
        Me.blblLine1_Stock5.PLCAddressKeypad = ""
        Me.blblLine1_Stock5.PLCAddressValue = ""
        Me.blblLine1_Stock5.PLCAddressVisible = ""
        Me.blblLine1_Stock5.PollRate = 0
        Me.blblLine1_Stock5.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Stock5.TabIndex = 125
        Me.blblLine1_Stock5.Tag = ""
        Me.blblLine1_Stock5.Text = "0"
        Me.blblLine1_Stock5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Stock5.Value = "0"
        Me.blblLine1_Stock5.ValuePrefix = Nothing
        Me.blblLine1_Stock5.ValueScaleFactor = 1.0R
        Me.blblLine1_Stock5.ValueSuffix = Nothing
        '
        'blblLine1_Stock2
        '
        Me.blblLine1_Stock2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Stock2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Stock2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Stock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Stock2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Stock2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Stock2.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Stock2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Stock2.HighlightKeyCharacter = "!"
        Me.blblLine1_Stock2.KeypadAlpahNumeric = False
        Me.blblLine1_Stock2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Stock2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Stock2.KeypadMaxValue = 0.0R
        Me.blblLine1_Stock2.KeypadMinValue = 0.0R
        Me.blblLine1_Stock2.KeypadScaleFactor = 1.0R
        Me.blblLine1_Stock2.KeypadText = Nothing
        Me.blblLine1_Stock2.KeypadWidth = 300
        Me.blblLine1_Stock2.Location = New System.Drawing.Point(348, 90)
        Me.blblLine1_Stock2.Name = "blblLine1_Stock2"
        Me.blblLine1_Stock2.NumericFormat = Nothing
        Me.blblLine1_Stock2.PLCAddressKeypad = ""
        Me.blblLine1_Stock2.PLCAddressValue = ""
        Me.blblLine1_Stock2.PLCAddressVisible = ""
        Me.blblLine1_Stock2.PollRate = 0
        Me.blblLine1_Stock2.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Stock2.TabIndex = 125
        Me.blblLine1_Stock2.Tag = ""
        Me.blblLine1_Stock2.Text = "0"
        Me.blblLine1_Stock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Stock2.Value = "0"
        Me.blblLine1_Stock2.ValuePrefix = Nothing
        Me.blblLine1_Stock2.ValueScaleFactor = 1.0R
        Me.blblLine1_Stock2.ValueSuffix = Nothing
        '
        'blblLine1_Stock4
        '
        Me.blblLine1_Stock4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Stock4.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Stock4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Stock4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Stock4.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Stock4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Stock4.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Stock4.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Stock4.HighlightKeyCharacter = "!"
        Me.blblLine1_Stock4.KeypadAlpahNumeric = False
        Me.blblLine1_Stock4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Stock4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Stock4.KeypadMaxValue = 0.0R
        Me.blblLine1_Stock4.KeypadMinValue = 0.0R
        Me.blblLine1_Stock4.KeypadScaleFactor = 1.0R
        Me.blblLine1_Stock4.KeypadText = Nothing
        Me.blblLine1_Stock4.KeypadWidth = 300
        Me.blblLine1_Stock4.Location = New System.Drawing.Point(178, 90)
        Me.blblLine1_Stock4.Name = "blblLine1_Stock4"
        Me.blblLine1_Stock4.NumericFormat = Nothing
        Me.blblLine1_Stock4.PLCAddressKeypad = ""
        Me.blblLine1_Stock4.PLCAddressValue = ""
        Me.blblLine1_Stock4.PLCAddressVisible = ""
        Me.blblLine1_Stock4.PollRate = 0
        Me.blblLine1_Stock4.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Stock4.TabIndex = 125
        Me.blblLine1_Stock4.Tag = ""
        Me.blblLine1_Stock4.Text = "0"
        Me.blblLine1_Stock4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Stock4.Value = "0"
        Me.blblLine1_Stock4.ValuePrefix = Nothing
        Me.blblLine1_Stock4.ValueScaleFactor = 1.0R
        Me.blblLine1_Stock4.ValueSuffix = Nothing
        '
        'blblLine1_Stock3
        '
        Me.blblLine1_Stock3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine1_Stock3.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine1_Stock3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine1_Stock3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine1_Stock3.CommComponent = Me.ModbusTcpCom1
        Me.blblLine1_Stock3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine1_Stock3.ForeColor = System.Drawing.Color.Black
        Me.blblLine1_Stock3.HighlightColor = System.Drawing.Color.Red
        Me.blblLine1_Stock3.HighlightKeyCharacter = "!"
        Me.blblLine1_Stock3.KeypadAlpahNumeric = False
        Me.blblLine1_Stock3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine1_Stock3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine1_Stock3.KeypadMaxValue = 0.0R
        Me.blblLine1_Stock3.KeypadMinValue = 0.0R
        Me.blblLine1_Stock3.KeypadScaleFactor = 1.0R
        Me.blblLine1_Stock3.KeypadText = Nothing
        Me.blblLine1_Stock3.KeypadWidth = 300
        Me.blblLine1_Stock3.Location = New System.Drawing.Point(263, 90)
        Me.blblLine1_Stock3.Name = "blblLine1_Stock3"
        Me.blblLine1_Stock3.NumericFormat = Nothing
        Me.blblLine1_Stock3.PLCAddressKeypad = ""
        Me.blblLine1_Stock3.PLCAddressValue = ""
        Me.blblLine1_Stock3.PLCAddressVisible = ""
        Me.blblLine1_Stock3.PollRate = 0
        Me.blblLine1_Stock3.Size = New System.Drawing.Size(86, 31)
        Me.blblLine1_Stock3.TabIndex = 125
        Me.blblLine1_Stock3.Tag = ""
        Me.blblLine1_Stock3.Text = "0"
        Me.blblLine1_Stock3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine1_Stock3.Value = "0"
        Me.blblLine1_Stock3.ValuePrefix = Nothing
        Me.blblLine1_Stock3.ValueScaleFactor = 1.0R
        Me.blblLine1_Stock3.ValueSuffix = Nothing
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(356, 588)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 43)
        Me.btnRefresh.TabIndex = 129
        Me.btnRefresh.Text = "بازخوانی"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'tmrRefresh
        '
        Me.tmrRefresh.Interval = 5000
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnPrint.Location = New System.Drawing.Point(275, 588)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(75, 43)
        Me.btnPrint.TabIndex = 129
        Me.btnPrint.Text = "چاپ"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'StiUserData1
        '
        Me.StiUserData1.Columns.AddRange(New Stimulsoft.Report.Dictionary.StiDataColumn() {New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Machine1", "Line1_Machine1", "Line1_Machine1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Machine2", "Line1_Machine2", "Line1_Machine2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Machine3", "Line1_Machine3", "Line1_Machine3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Machine4", "Line1_Machine4", "Line1_Machine4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Machine5", "Line1_Machine5", "Line1_Machine5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Machine1", "Line2_Machine1", "Line2_Machine1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Machine2", "Line2_Machine2", "Line2_Machine2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Machine3", "Line2_Machine3", "Line2_Machine3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Machine4", "Line2_Machine4", "Line2_Machine4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Machine5", "Line2_Machine5", "Line2_Machine5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Stock1", "Line1_Stock1", "Line1_Stock1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Stock2", "Line1_Stock2", "Line1_Stock2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Stock3", "Line1_Stock3", "Line1_Stock3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Stock4", "Line1_Stock4", "Line1_Stock4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_Stock5", "Line1_Stock5", "Line1_Stock5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Stock1", "Line2_Stock1", "Line2_Stock1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Stock2", "Line2_Stock2", "Line2_Stock2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Stock3", "Line2_Stock3", "Line2_Stock3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Stock4", "Line2_Stock4", "Line2_Stock4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_Stock5", "Line2_Stock5", "Line2_Stock5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_SumMachine", "Line1_SumMachine", "Line1_SumMachine", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_SumMachine", "Line2_SumMachine", "Line2_SumMachine", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Title_Machine1", "Title_Machine1", "Title_Machine1", GetType(String)), New Stimulsoft.Report.Dictionary.StiDataColumn("Title_Machine2", "Title_Machine2", "Title_Machine2", GetType(String)), New Stimulsoft.Report.Dictionary.StiDataColumn("Title_Machine3", "Title_Machine3", "Title_Machine3", GetType(String)), New Stimulsoft.Report.Dictionary.StiDataColumn("Title_Machine4", "Title_Machine4", "Title_Machine4", GetType(String)), New Stimulsoft.Report.Dictionary.StiDataColumn("Title_Machine5", "Title_Machine5", "Title_Machine5", GetType(String)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line1_SumStock", "Line1_SumStock", "Line1_SumStock", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Line2_SumStock", "Line2_SumStock", "Line2_SumStock", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumMachine1", "SumMachine1", "SumMachine1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumMachine2", "SumMachine2", "SumMachine2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumMachine3", "SumMachine3", "SumMachine3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumMachine4", "SumMachine4", "SumMachine4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumMachine5", "SumMachine5", "SumMachine5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumStock1", "SumStock1", "SumStock1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumStock2", "SumStock2", "SumStock2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumStock3", "SumStock3", "SumStock3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumStock4", "SumStock4", "SumStock4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("SumStock5", "SumStock5", "SumStock5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalSum1", "TotalSum1", "TotalSum1", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalSum2", "TotalSum2", "TotalSum2", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalSum3", "TotalSum3", "TotalSum3", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalSum4", "TotalSum4", "TotalSum4", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalSum5", "TotalSum5", "TotalSum5", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalMachine", "TotalMachine", "TotalMachine", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("TotalStock", "TotalStock", "TotalStock", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("GrandTotal", "GrandTotal", "GrandTotal", GetType(Integer)), New Stimulsoft.Report.Dictionary.StiDataColumn("Today", "Today", "Today", GetType(String))})
        Me.StiUserData1.Count = 1
        '
        'StiReport1
        '
        Me.StiReport1.CookieContainer = Nothing
        Me.StiReport1.EngineVersion = Stimulsoft.Report.Engine.StiEngineVersion.EngineV2
        Me.StiReport1.ReferencedAssemblies = New String() {"System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll"}
        Me.StiReport1.ReportAlias = "Report"
        Me.StiReport1.ReportGuid = "fa58dfe9df7b46eb88a82d815ac35903"
        Me.StiReport1.ReportName = "Report"
        Me.StiReport1.ReportSource = Nothing
        Me.StiReport1.ReportUnit = Stimulsoft.Report.StiReportUnitType.Centimeters
        Me.StiReport1.ScriptLanguage = Stimulsoft.Report.StiReportLanguageType.CSharp
        Me.StiReport1.UseProgressInThread = False
        '
        'StiReportDataSource1
        '
        Me.StiReportDataSource1.Item = Me.blblGrandTotal
        Me.StiReportDataSource1.Name = "blblGrandTotal"
        '
        'StiReportDataSource2
        '
        Me.StiReportDataSource2.Item = Me.blblTotalSum1
        Me.StiReportDataSource2.Name = "blblTotalSum1"
        '
        'StiReportDataSource3
        '
        Me.StiReportDataSource3.Item = Me.blblTotalSum5
        Me.StiReportDataSource3.Name = "blblTotalSum5"
        '
        'StiReportDataSource4
        '
        Me.StiReportDataSource4.Item = Me.blblTotalSum2
        Me.StiReportDataSource4.Name = "blblTotalSum2"
        '
        'StiReportDataSource5
        '
        Me.StiReportDataSource5.Item = Me.blblTotalSum4
        Me.StiReportDataSource5.Name = "blblTotalSum4"
        '
        'StiReportDataSource6
        '
        Me.StiReportDataSource6.Item = Me.blblTotalSum3
        Me.StiReportDataSource6.Name = "blblTotalSum3"
        '
        'StiReportDataSource7
        '
        Me.StiReportDataSource7.Item = Me.blblTotalMachine
        Me.StiReportDataSource7.Name = "blblTotalMachine"
        '
        'StiReportDataSource8
        '
        Me.StiReportDataSource8.Item = Me.blblSumMachine1
        Me.StiReportDataSource8.Name = "blblSumMachine1"
        '
        'StiReportDataSource9
        '
        Me.StiReportDataSource9.Item = Me.blblSumMachine5
        Me.StiReportDataSource9.Name = "blblSumMachine5"
        '
        'StiReportDataSource10
        '
        Me.StiReportDataSource10.Item = Me.blblSumMachine2
        Me.StiReportDataSource10.Name = "blblSumMachine2"
        '
        'StiReportDataSource11
        '
        Me.StiReportDataSource11.Item = Me.blblSumMachine4
        Me.StiReportDataSource11.Name = "blblSumMachine4"
        '
        'StiReportDataSource12
        '
        Me.StiReportDataSource12.Item = Me.blblSumMachine3
        Me.StiReportDataSource12.Name = "blblSumMachine3"
        '
        'StiReportDataSource13
        '
        Me.StiReportDataSource13.Item = Me.blblTotalStock
        Me.StiReportDataSource13.Name = "blblTotalStock"
        '
        'StiReportDataSource14
        '
        Me.StiReportDataSource14.Item = Me.blblSumStock1
        Me.StiReportDataSource14.Name = "blblSumStock1"
        '
        'StiReportDataSource15
        '
        Me.StiReportDataSource15.Item = Me.blblSumStock5
        Me.StiReportDataSource15.Name = "blblSumStock5"
        '
        'StiReportDataSource16
        '
        Me.StiReportDataSource16.Item = Me.blblSumStock2
        Me.StiReportDataSource16.Name = "blblSumStock2"
        '
        'StiReportDataSource17
        '
        Me.StiReportDataSource17.Item = Me.blblSumStock4
        Me.StiReportDataSource17.Name = "blblSumStock4"
        '
        'StiReportDataSource18
        '
        Me.StiReportDataSource18.Item = Me.blblSumStock3
        Me.StiReportDataSource18.Name = "blblSumStock3"
        '
        'StiReportDataSource19
        '
        Me.StiReportDataSource19.Item = Me.blblLine2_SumMachine
        Me.StiReportDataSource19.Name = "blblLine2_SumMachine"
        '
        'StiReportDataSource20
        '
        Me.StiReportDataSource20.Item = Me.blblLine1_SumMachine
        Me.StiReportDataSource20.Name = "blblLine1_SumMachine"
        '
        'StiReportDataSource21
        '
        Me.StiReportDataSource21.Item = Me.blblLine2_Machine1
        Me.StiReportDataSource21.Name = "blblLine2_Machine1"
        '
        'StiReportDataSource22
        '
        Me.StiReportDataSource22.Item = Me.blblLine2_Machine5
        Me.StiReportDataSource22.Name = "blblLine2_Machine5"
        '
        'StiReportDataSource23
        '
        Me.StiReportDataSource23.Item = Me.blblLine2_Machine2
        Me.StiReportDataSource23.Name = "blblLine2_Machine2"
        '
        'StiReportDataSource24
        '
        Me.StiReportDataSource24.Item = Me.blblLine2_Machine4
        Me.StiReportDataSource24.Name = "blblLine2_Machine4"
        '
        'StiReportDataSource25
        '
        Me.StiReportDataSource25.Item = Me.blblLine2_Machine3
        Me.StiReportDataSource25.Name = "blblLine2_Machine3"
        '
        'StiReportDataSource26
        '
        Me.StiReportDataSource26.Item = Me.blblLine1_Machine1
        Me.StiReportDataSource26.Name = "blblLine1_Machine1"
        '
        'StiReportDataSource27
        '
        Me.StiReportDataSource27.Item = Me.blblLine1_Machine5
        Me.StiReportDataSource27.Name = "blblLine1_Machine5"
        '
        'StiReportDataSource28
        '
        Me.StiReportDataSource28.Item = Me.blblLine1_Machine2
        Me.StiReportDataSource28.Name = "blblLine1_Machine2"
        '
        'StiReportDataSource29
        '
        Me.StiReportDataSource29.Item = Me.blblLine1_Machine4
        Me.StiReportDataSource29.Name = "blblLine1_Machine4"
        '
        'StiReportDataSource30
        '
        Me.StiReportDataSource30.Item = Me.blblLine1_Machine3
        Me.StiReportDataSource30.Name = "blblLine1_Machine3"
        '
        'StiReportDataSource31
        '
        Me.StiReportDataSource31.Item = Me.blblLine2_SumStock
        Me.StiReportDataSource31.Name = "blblLine2_SumStock"
        '
        'StiReportDataSource32
        '
        Me.StiReportDataSource32.Item = Me.blblLine1_SumStock
        Me.StiReportDataSource32.Name = "blblLine1_SumStock"
        '
        'StiReportDataSource33
        '
        Me.StiReportDataSource33.Item = Me.blblLine2_Stock1
        Me.StiReportDataSource33.Name = "blblLine2_Stock1"
        '
        'StiReportDataSource34
        '
        Me.StiReportDataSource34.Item = Me.blblLine2_Stock5
        Me.StiReportDataSource34.Name = "blblLine2_Stock5"
        '
        'StiReportDataSource35
        '
        Me.StiReportDataSource35.Item = Me.blblLine2_Stock2
        Me.StiReportDataSource35.Name = "blblLine2_Stock2"
        '
        'StiReportDataSource36
        '
        Me.StiReportDataSource36.Item = Me.blblLine2_Stock4
        Me.StiReportDataSource36.Name = "blblLine2_Stock4"
        '
        'StiReportDataSource37
        '
        Me.StiReportDataSource37.Item = Me.blblLine2_Stock3
        Me.StiReportDataSource37.Name = "blblLine2_Stock3"
        '
        'StiReportDataSource38
        '
        Me.StiReportDataSource38.Item = Me.blblLine1_Stock1
        Me.StiReportDataSource38.Name = "blblLine1_Stock1"
        '
        'StiReportDataSource39
        '
        Me.StiReportDataSource39.Item = Me.blblLine1_Stock5
        Me.StiReportDataSource39.Name = "blblLine1_Stock5"
        '
        'StiReportDataSource40
        '
        Me.StiReportDataSource40.Item = Me.blblLine1_Stock2
        Me.StiReportDataSource40.Name = "blblLine1_Stock2"
        '
        'StiReportDataSource41
        '
        Me.StiReportDataSource41.Item = Me.blblLine1_Stock4
        Me.StiReportDataSource41.Name = "blblLine1_Stock4"
        '
        'StiReportDataSource42
        '
        Me.StiReportDataSource42.Item = Me.blblLine1_Stock3
        Me.StiReportDataSource42.Name = "blblLine1_Stock3"
        '
        'tsShowMode
        '
        Me.tsShowMode.Location = New System.Drawing.Point(13, 14)
        Me.tsShowMode.Name = "tsShowMode"
        Me.tsShowMode.Properties.Appearance.Options.UseTextOptions = True
        Me.tsShowMode.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsShowMode.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsShowMode.Properties.OffText = "نمایش تعداد کیسه ها"
        Me.tsShowMode.Properties.OnText = "نمایش ساعت آخرین کیسه"
        Me.tsShowMode.Size = New System.Drawing.Size(206, 24)
        Me.tsShowMode.TabIndex = 146
        '
        'rptToday
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(706, 636)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnRefresh)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "rptToday"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ShowIcon = False
        Me.Text = "گزارش کارکرد خطوط - امروز"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.tsShowMode.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ModbusTcpCom1 As AdvancedHMIDrivers.ModbusTcpCom
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents blblLine1_Stock1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Stock5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Stock2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Stock4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Stock3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents lblTitle_Stock1 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Stock2 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Stock3 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Stock4 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Stock5 As System.Windows.Forms.Label
    Friend WithEvents blblLine2_Stock1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Stock5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Stock2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Stock4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Stock3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents lblLine2_Stock As System.Windows.Forms.Label
    Friend WithEvents lblLine1_Stock As System.Windows.Forms.Label
    Friend WithEvents blblLine2_SumStock As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_SumStock As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lblLine2_Machine As System.Windows.Forms.Label
    Friend WithEvents lblLine1_Machine As System.Windows.Forms.Label
    Friend WithEvents blblLine2_SumMachine As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_SumMachine As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents blblLine2_Machine1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Machine5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Machine2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Machine4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine2_Machine3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents lblTitle_Machine1 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Machine2 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Machine3 As System.Windows.Forms.Label
    Friend WithEvents blblLine1_Machine5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents lblTitle_Machine4 As System.Windows.Forms.Label
    Friend WithEvents blblLine1_Machine2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents lblTitle_Machine5 As System.Windows.Forms.Label
    Friend WithEvents blblLine1_Machine4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Machine3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine1_Machine1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents blblGrandTotal As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblTotalSum1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblTotalSum5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblTotalSum2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblTotalSum4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblTotalSum3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents blblTotalMachine As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumMachine1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumMachine5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumMachine2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumMachine4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumMachine3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents blblTotalStock As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumStock1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumStock5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumStock2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumStock4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSumStock3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Sum1 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Sum2 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Sum3 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Sum4 As System.Windows.Forms.Label
    Friend WithEvents lblTitle_Sum5 As System.Windows.Forms.Label
    Friend WithEvents tmrRefresh As System.Windows.Forms.Timer
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents StiUserData1 As Stimulsoft.Report.Dictionary.StiUserData
    Friend WithEvents StiReport1 As Stimulsoft.Report.StiReport
    Friend WithEvents StiReportDataSource1 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource2 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource3 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource4 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource5 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource6 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource7 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource8 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource9 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource10 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource11 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource12 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource13 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource14 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource15 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource16 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource17 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource18 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource19 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource20 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource21 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource22 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource23 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource24 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource25 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource26 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource27 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource28 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource29 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource30 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource31 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource32 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource33 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource34 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource35 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource36 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource37 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource38 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource39 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource40 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource41 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents StiReportDataSource42 As Stimulsoft.Report.Design.StiReportDataSource
    Friend WithEvents tsShowMode As DevExpress.XtraEditors.ToggleSwitch
End Class
