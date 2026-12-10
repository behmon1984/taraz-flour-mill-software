<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.btnExit = New System.Windows.Forms.Button()
        Me.ModbusTcpCom1 = New AdvancedHMIDrivers.ModbusTcpCom(Me.components)
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tpSettings = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtDownCounter = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtInZeroPoint = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtMotor = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtEmergStop = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtStopButton = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtStartButton = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.tpParameters = New System.Windows.Forms.TabPage()
        Me.txtOffsetSubset = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtOffsetAdd = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtLinearP2 = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtLinearP1 = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtDiameter = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.tpMeasuring = New System.Windows.Forms.TabPage()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.biMeasuring = New AdvancedHMIControls.BasicIndicator()
        Me.txtMeasured = New System.Windows.Forms.TextBox()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.txtCounter = New System.Windows.Forms.TextBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tmrPing = New System.Windows.Forms.Timer(Me.components)
        Me.tmrLatch = New System.Windows.Forms.Timer(Me.components)
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.TabControl1.SuspendLayout()
        Me.tpSettings.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.tpParameters.SuspendLayout()
        Me.tpMeasuring.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnExit.Font = New System.Drawing.Font("B Nazanin", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnExit.Location = New System.Drawing.Point(51, 230)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 38)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "خروج"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'ModbusTcpCom1
        '
        Me.ModbusTcpCom1.DisableSubscriptions = False
        Me.ModbusTcpCom1.IPAddress = "192.168.1.6"
        Me.ModbusTcpCom1.PollRateOverride = 0
        Me.ModbusTcpCom1.SynchronizingObject = Me
        Me.ModbusTcpCom1.TcpipPort = CType(502US, UShort)
        Me.ModbusTcpCom1.UnitId = CType(1, Byte)
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.tpSettings)
        Me.TabControl1.Controls.Add(Me.tpParameters)
        Me.TabControl1.Controls.Add(Me.tpMeasuring)
        Me.TabControl1.Location = New System.Drawing.Point(1, 1)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(257, 223)
        Me.TabControl1.TabIndex = 0
        '
        'tpSettings
        '
        Me.tpSettings.Controls.Add(Me.GroupBox1)
        Me.tpSettings.Controls.Add(Me.txtIP)
        Me.tpSettings.Controls.Add(Me.Label4)
        Me.tpSettings.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.tpSettings.Location = New System.Drawing.Point(4, 27)
        Me.tpSettings.Name = "tpSettings"
        Me.tpSettings.Padding = New System.Windows.Forms.Padding(3)
        Me.tpSettings.Size = New System.Drawing.Size(249, 192)
        Me.tpSettings.TabIndex = 0
        Me.tpSettings.Text = "تنظیمات"
        Me.tpSettings.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtDownCounter)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtInZeroPoint)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtMotor)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtEmergStop)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtStopButton)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtStartButton)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Enabled = False
        Me.GroupBox1.Location = New System.Drawing.Point(3, 48)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(243, 138)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "آدرس ها"
        '
        'txtDownCounter
        '
        Me.txtDownCounter.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtDownCounter.Location = New System.Drawing.Point(66, 107)
        Me.txtDownCounter.Name = "txtDownCounter"
        Me.txtDownCounter.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtDownCounter.Size = New System.Drawing.Size(63, 25)
        Me.txtDownCounter.TabIndex = 5
        Me.txtDownCounter.Text = "408800"
        Me.txtDownCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtDownCounter, "On PLC: DownCount (D7008, D7007)")
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(142, 107)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(99, 24)
        Me.Label9.TabIndex = 12
        Me.Label9.Text = "رجیستر شمارنده :"
        '
        'txtInZeroPoint
        '
        Me.txtInZeroPoint.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtInZeroPoint.Location = New System.Drawing.Point(66, 80)
        Me.txtInZeroPoint.Name = "txtInZeroPoint"
        Me.txtInZeroPoint.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtInZeroPoint.Size = New System.Drawing.Size(63, 25)
        Me.txtInZeroPoint.TabIndex = 4
        Me.txtInZeroPoint.Text = "002049"
        Me.txtInZeroPoint.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtInZeroPoint, "On PLC: InZeroPoint (M0)")
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(135, 80)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(106, 24)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "موقعیت نقطه صفر :"
        '
        'txtMotor
        '
        Me.txtMotor.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtMotor.Location = New System.Drawing.Point(2, 53)
        Me.txtMotor.Name = "txtMotor"
        Me.txtMotor.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtMotor.Size = New System.Drawing.Size(63, 25)
        Me.txtMotor.TabIndex = 3
        Me.txtMotor.Text = "001281"
        Me.txtMotor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtMotor, "On PLC: Motor (Y0)")
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(65, 53)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 24)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "موتور :"
        '
        'txtEmergStop
        '
        Me.txtEmergStop.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtEmergStop.Location = New System.Drawing.Point(2, 26)
        Me.txtEmergStop.Name = "txtEmergStop"
        Me.txtEmergStop.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtEmergStop.Size = New System.Drawing.Size(63, 25)
        Me.txtEmergStop.TabIndex = 2
        Me.txtEmergStop.Text = "002062"
        Me.txtEmergStop.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtEmergStop, "On PLC: EmergStop (M13)")
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(65, 26)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 24)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "خطا :"
        '
        'txtStopButton
        '
        Me.txtStopButton.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtStopButton.Location = New System.Drawing.Point(109, 53)
        Me.txtStopButton.Name = "txtStopButton"
        Me.txtStopButton.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtStopButton.Size = New System.Drawing.Size(63, 25)
        Me.txtStopButton.TabIndex = 1
        Me.txtStopButton.Text = "002150"
        Me.txtStopButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtStopButton, "On PLC: SoftStop (M101)")
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(172, 53)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(69, 24)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "کلید توقف :"
        '
        'txtStartButton
        '
        Me.txtStartButton.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtStartButton.Location = New System.Drawing.Point(109, 26)
        Me.txtStartButton.Name = "txtStartButton"
        Me.txtStartButton.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtStartButton.Size = New System.Drawing.Size(63, 25)
        Me.txtStartButton.TabIndex = 0
        Me.txtStartButton.Text = "002149"
        Me.txtStartButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtStartButton, "On PLC: SoftStart (M100)")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(171, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 24)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "کلید شروع :"
        '
        'txtIP
        '
        Me.txtIP.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtIP.Location = New System.Drawing.Point(8, 13)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtIP.Size = New System.Drawing.Size(196, 25)
        Me.txtIP.TabIndex = 0
        Me.txtIP.Text = "192.168.0.2"
        Me.txtIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(211, 20)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(29, 17)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "IP :"
        '
        'tpParameters
        '
        Me.tpParameters.Controls.Add(Me.txtOffsetSubset)
        Me.tpParameters.Controls.Add(Me.Label14)
        Me.tpParameters.Controls.Add(Me.txtOffsetAdd)
        Me.tpParameters.Controls.Add(Me.Label13)
        Me.tpParameters.Controls.Add(Me.txtLinearP2)
        Me.tpParameters.Controls.Add(Me.Label12)
        Me.tpParameters.Controls.Add(Me.txtLinearP1)
        Me.tpParameters.Controls.Add(Me.Label11)
        Me.tpParameters.Controls.Add(Me.txtDiameter)
        Me.tpParameters.Controls.Add(Me.Label10)
        Me.tpParameters.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.tpParameters.Location = New System.Drawing.Point(4, 27)
        Me.tpParameters.Name = "tpParameters"
        Me.tpParameters.Size = New System.Drawing.Size(249, 192)
        Me.tpParameters.TabIndex = 2
        Me.tpParameters.Text = "پارامترها"
        Me.tpParameters.UseVisualStyleBackColor = True
        '
        'txtOffsetSubset
        '
        Me.txtOffsetSubset.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtOffsetSubset.Location = New System.Drawing.Point(12, 161)
        Me.txtOffsetSubset.Name = "txtOffsetSubset"
        Me.txtOffsetSubset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtOffsetSubset.Size = New System.Drawing.Size(98, 25)
        Me.txtOffsetSubset.TabIndex = 4
        Me.txtOffsetSubset.Text = "0"
        Me.txtOffsetSubset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtOffsetSubset, "On PLC: SoftStart (M100)")
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(156, 161)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(85, 24)
        Me.Label14.TabIndex = 12
        Me.Label14.Text = "آفست کاهشی :"
        '
        'txtOffsetAdd
        '
        Me.txtOffsetAdd.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtOffsetAdd.Location = New System.Drawing.Point(12, 123)
        Me.txtOffsetAdd.Name = "txtOffsetAdd"
        Me.txtOffsetAdd.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtOffsetAdd.Size = New System.Drawing.Size(98, 25)
        Me.txtOffsetAdd.TabIndex = 3
        Me.txtOffsetAdd.Text = "0"
        Me.txtOffsetAdd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtOffsetAdd, "On PLC: SoftStart (M100)")
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(154, 123)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 24)
        Me.Label13.TabIndex = 10
        Me.Label13.Text = "آفست افزایشی :"
        '
        'txtLinearP2
        '
        Me.txtLinearP2.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtLinearP2.Location = New System.Drawing.Point(12, 85)
        Me.txtLinearP2.Name = "txtLinearP2"
        Me.txtLinearP2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtLinearP2.Size = New System.Drawing.Size(98, 25)
        Me.txtLinearP2.TabIndex = 2
        Me.txtLinearP2.Text = "27.266"
        Me.txtLinearP2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtLinearP2, "On PLC: SoftStart (M100)")
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(146, 85)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(95, 24)
        Me.Label12.TabIndex = 8
        Me.Label12.Text = "آفست رگرسیون :"
        '
        'txtLinearP1
        '
        Me.txtLinearP1.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtLinearP1.Location = New System.Drawing.Point(12, 47)
        Me.txtLinearP1.Name = "txtLinearP1"
        Me.txtLinearP1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtLinearP1.Size = New System.Drawing.Size(98, 25)
        Me.txtLinearP1.TabIndex = 1
        Me.txtLinearP1.Text = "1.0232"
        Me.txtLinearP1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtLinearP1, "On PLC: SoftStart (M100)")
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(143, 47)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(98, 24)
        Me.Label11.TabIndex = 6
        Me.Label11.Text = "مضرب رگرسیون :"
        '
        'txtDiameter
        '
        Me.txtDiameter.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtDiameter.Location = New System.Drawing.Point(12, 9)
        Me.txtDiameter.Name = "txtDiameter"
        Me.txtDiameter.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtDiameter.Size = New System.Drawing.Size(98, 25)
        Me.txtDiameter.TabIndex = 0
        Me.txtDiameter.Text = "28.65"
        Me.txtDiameter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtDiameter, "On PLC: SoftStart (M100)")
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(179, 9)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(62, 24)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "قطر فولی :"
        '
        'tpMeasuring
        '
        Me.tpMeasuring.Controls.Add(Me.Panel1)
        Me.tpMeasuring.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.tpMeasuring.Location = New System.Drawing.Point(4, 27)
        Me.tpMeasuring.Name = "tpMeasuring"
        Me.tpMeasuring.Padding = New System.Windows.Forms.Padding(3)
        Me.tpMeasuring.Size = New System.Drawing.Size(249, 192)
        Me.tpMeasuring.TabIndex = 1
        Me.tpMeasuring.Text = "اندازه گیری"
        Me.tpMeasuring.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.biMeasuring)
        Me.Panel1.Controls.Add(Me.txtMeasured)
        Me.Panel1.Controls.Add(Me.btnStart)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.btnStop)
        Me.Panel1.Controls.Add(Me.txtCounter)
        Me.Panel1.Controls.Add(Me.lblStatus)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Enabled = False
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(243, 186)
        Me.Panel1.TabIndex = 33
        '
        'biMeasuring
        '
        Me.biMeasuring.BackColor = System.Drawing.Color.White
        Me.biMeasuring.Color1 = System.Drawing.Color.DarkGoldenrod
        Me.biMeasuring.Color2 = System.Drawing.Color.Gold
        Me.biMeasuring.Color3 = System.Drawing.Color.Red
        Me.biMeasuring.CommComponent = Me.ModbusTcpCom1
        Me.biMeasuring.Location = New System.Drawing.Point(45, 41)
        Me.biMeasuring.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.biMeasuring.Name = "biMeasuring"
        Me.biMeasuring.OutlineColor = System.Drawing.Color.Transparent
        Me.biMeasuring.OutlineWidth = 1
        Me.biMeasuring.OutputType = MfgControl.AdvancedHMI.Controls.OutputType.MomentarySet
        Me.biMeasuring.PLCAddressClick = ""
        Me.biMeasuring.PLCAddressSelectColor2 = ""
        Me.biMeasuring.PLCAddressSelectColor3 = ""
        Me.biMeasuring.PLCAddressText = ""
        Me.biMeasuring.PLCAddressVisible = ""
        Me.biMeasuring.SelectColor2 = False
        Me.biMeasuring.SelectColor3 = False
        Me.biMeasuring.Shape = MfgControl.AdvancedHMI.Controls.Indicator.ShapeTypes.Round
        Me.biMeasuring.Size = New System.Drawing.Size(30, 29)
        Me.biMeasuring.TabIndex = 29
        '
        'txtMeasured
        '
        Me.txtMeasured.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtMeasured.Location = New System.Drawing.Point(8, 147)
        Me.txtMeasured.Name = "txtMeasured"
        Me.txtMeasured.ReadOnly = True
        Me.txtMeasured.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtMeasured.Size = New System.Drawing.Size(78, 25)
        Me.txtMeasured.TabIndex = 3
        Me.txtMeasured.Text = "0"
        Me.txtMeasured.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnStart
        '
        Me.btnStart.BackColor = System.Drawing.Color.LightGreen
        Me.btnStart.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnStart.Location = New System.Drawing.Point(144, 6)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(94, 29)
        Me.btnStart.TabIndex = 0
        Me.btnStart.Text = "شروع"
        Me.btnStart.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("B Nazanin", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(88, 145)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(154, 28)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "ارتفاع اندازه گیری شده :"
        '
        'btnStop
        '
        Me.btnStop.BackColor = System.Drawing.Color.Salmon
        Me.btnStop.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnStop.Location = New System.Drawing.Point(144, 41)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(94, 29)
        Me.btnStop.TabIndex = 1
        Me.btnStop.Text = "توقف / بازگشت"
        Me.btnStop.UseVisualStyleBackColor = False
        '
        'txtCounter
        '
        Me.txtCounter.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtCounter.Location = New System.Drawing.Point(8, 114)
        Me.txtCounter.Name = "txtCounter"
        Me.txtCounter.ReadOnly = True
        Me.txtCounter.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtCounter.Size = New System.Drawing.Size(78, 25)
        Me.txtCounter.TabIndex = 2
        Me.txtCounter.Text = "0"
        Me.txtCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblStatus
        '
        Me.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblStatus.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(3, 8)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(114, 24)
        Me.lblStatus.TabIndex = 26
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("B Nazanin", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(141, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(101, 28)
        Me.Label2.TabIndex = 29
        Me.Label2.Text = "مقدار شمارنده :"
        '
        'tmrPing
        '
        Me.tmrPing.Interval = 500
        '
        'tmrLatch
        '
        Me.tmrLatch.Interval = 500
        '
        'btnConnect
        '
        Me.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnConnect.Font = New System.Drawing.Font("B Nazanin", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnConnect.Location = New System.Drawing.Point(132, 230)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(75, 38)
        Me.btnConnect.TabIndex = 1
        Me.btnConnect.Text = "اتصال"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(258, 274)
        Me.Controls.Add(Me.btnConnect)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.btnExit)
        Me.Font = New System.Drawing.Font("B Nazanin", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmMain"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "دموی سطح سنج میزان"
        Me.TabControl1.ResumeLayout(False)
        Me.tpSettings.ResumeLayout(False)
        Me.tpSettings.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.tpParameters.ResumeLayout(False)
        Me.tpParameters.PerformLayout()
        Me.tpMeasuring.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents ModbusTcpCom1 As AdvancedHMIDrivers.ModbusTcpCom
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents tpSettings As System.Windows.Forms.TabPage
    Friend WithEvents tpMeasuring As System.Windows.Forms.TabPage
    Friend WithEvents txtIP As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents tmrPing As System.Windows.Forms.Timer
    Friend WithEvents tmrLatch As System.Windows.Forms.Timer
    Friend WithEvents btnConnect As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents biMeasuring As AdvancedHMIControls.BasicIndicator
    Friend WithEvents btnStart As System.Windows.Forms.Button
    Friend WithEvents btnStop As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents txtMeasured As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCounter As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtStartButton As System.Windows.Forms.TextBox
    Friend WithEvents txtStopButton As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtMotor As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtEmergStop As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtDownCounter As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtInZeroPoint As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents tpParameters As System.Windows.Forms.TabPage
    Friend WithEvents txtOffsetSubset As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtOffsetAdd As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtLinearP2 As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtLinearP1 As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtDiameter As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
End Class
