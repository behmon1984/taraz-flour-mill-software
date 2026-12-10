<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain_PEC
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain_PEC))
        Me.btnExit = New System.Windows.Forms.Button()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tpSettings = New System.Windows.Forms.TabPage()
        Me.rbEthernet = New System.Windows.Forms.RadioButton()
        Me.rbSerial = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSocketPort = New System.Windows.Forms.TextBox()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtNetID = New System.Windows.Forms.TextBox()
        Me.cmbSerialPorts = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.tpMeasuring = New System.Windows.Forms.TabPage()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtMeasured = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.biMeasuring = New AdvancedHMIControls.BasicIndicator()
        Me.EthernetIPforPLCSLCMicroCom1 = New AdvancedHMIDrivers.EthernetIPforPLCSLCMicroCom(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnSocket = New System.Windows.Forms.Button()
        Me.btnSerial = New System.Windows.Forms.Button()
        Me.tmrPing = New System.Windows.Forms.Timer(Me.components)
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TabControl1.SuspendLayout()
        Me.tpSettings.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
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
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.tpSettings)
        Me.TabControl1.Controls.Add(Me.tpMeasuring)
        Me.TabControl1.Location = New System.Drawing.Point(1, 1)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(257, 223)
        Me.TabControl1.TabIndex = 0
        '
        'tpSettings
        '
        Me.tpSettings.Controls.Add(Me.rbEthernet)
        Me.tpSettings.Controls.Add(Me.rbSerial)
        Me.tpSettings.Controls.Add(Me.GroupBox2)
        Me.tpSettings.Controls.Add(Me.GroupBox1)
        Me.tpSettings.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.tpSettings.Location = New System.Drawing.Point(4, 27)
        Me.tpSettings.Name = "tpSettings"
        Me.tpSettings.Padding = New System.Windows.Forms.Padding(3)
        Me.tpSettings.Size = New System.Drawing.Size(249, 192)
        Me.tpSettings.TabIndex = 0
        Me.tpSettings.Text = "تنظیمات"
        Me.tpSettings.UseVisualStyleBackColor = True
        '
        'rbEthernet
        '
        Me.rbEthernet.AutoSize = True
        Me.rbEthernet.Location = New System.Drawing.Point(7, 5)
        Me.rbEthernet.Name = "rbEthernet"
        Me.rbEthernet.Size = New System.Drawing.Size(14, 13)
        Me.rbEthernet.TabIndex = 3
        Me.rbEthernet.UseVisualStyleBackColor = True
        '
        'rbSerial
        '
        Me.rbSerial.AutoSize = True
        Me.rbSerial.Checked = True
        Me.rbSerial.Location = New System.Drawing.Point(7, 104)
        Me.rbSerial.Name = "rbSerial"
        Me.rbSerial.Size = New System.Drawing.Size(14, 13)
        Me.rbSerial.TabIndex = 8
        Me.rbSerial.TabStop = True
        Me.rbSerial.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtSocketPort)
        Me.GroupBox2.Controls.Add(Me.txtIP)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Enabled = False
        Me.GroupBox2.Location = New System.Drawing.Point(3, -1)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(243, 92)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ارتباط اترنت"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(208, 30)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(29, 17)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "IP :"
        '
        'txtSocketPort
        '
        Me.txtSocketPort.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtSocketPort.Location = New System.Drawing.Point(100, 57)
        Me.txtSocketPort.Name = "txtSocketPort"
        Me.txtSocketPort.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtSocketPort.Size = New System.Drawing.Size(63, 25)
        Me.txtSocketPort.TabIndex = 0
        Me.txtSocketPort.Text = "9761"
        Me.txtSocketPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtSocketPort, "On PLC: SoftStart (M100)")
        '
        'txtIP
        '
        Me.txtIP.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtIP.Location = New System.Drawing.Point(5, 23)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtIP.Size = New System.Drawing.Size(196, 25)
        Me.txtIP.TabIndex = 0
        Me.txtIP.Text = "192.168.0.2"
        Me.txtIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(162, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 24)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "شماره پورت :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtNetID)
        Me.GroupBox1.Controls.Add(Me.cmbSerialPorts)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 97)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(243, 89)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "ارتباط سریال"
        '
        'txtNetID
        '
        Me.txtNetID.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtNetID.Location = New System.Drawing.Point(100, 63)
        Me.txtNetID.Name = "txtNetID"
        Me.txtNetID.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtNetID.Size = New System.Drawing.Size(63, 25)
        Me.txtNetID.TabIndex = 3
        Me.txtNetID.Text = "1"
        Me.txtNetID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.txtNetID, "On PLC: SoftStart (M100)")
        '
        'cmbSerialPorts
        '
        Me.cmbSerialPorts.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSerialPorts.FormattingEnabled = True
        Me.cmbSerialPorts.Location = New System.Drawing.Point(6, 28)
        Me.cmbSerialPorts.Name = "cmbSerialPorts"
        Me.cmbSerialPorts.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.cmbSerialPorts.Size = New System.Drawing.Size(121, 27)
        Me.cmbSerialPorts.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(162, 63)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 24)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "شماره یونیت :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(129, 29)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(111, 24)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "شماره پورت سریال :"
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
        Me.Panel1.Controls.Add(Me.txtMeasured)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.biMeasuring)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.lblStatus)
        Me.Panel1.Controls.Add(Me.btnSocket)
        Me.Panel1.Controls.Add(Me.btnSerial)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(243, 186)
        Me.Panel1.TabIndex = 33
        '
        'txtMeasured
        '
        Me.txtMeasured.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtMeasured.Location = New System.Drawing.Point(45, 118)
        Me.txtMeasured.Name = "txtMeasured"
        Me.txtMeasured.ReadOnly = True
        Me.txtMeasured.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtMeasured.Size = New System.Drawing.Size(87, 25)
        Me.txtMeasured.TabIndex = 3
        Me.txtMeasured.Text = "0"
        Me.txtMeasured.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("B Nazanin", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label6.Location = New System.Drawing.Point(1, 116)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(31, 28)
        Me.Label6.TabIndex = 32
        Me.Label6.Text = "متر"
        '
        'biMeasuring
        '
        Me.biMeasuring.BackColor = System.Drawing.Color.White
        Me.biMeasuring.Color1 = System.Drawing.Color.LimeGreen
        Me.biMeasuring.Color2 = System.Drawing.Color.Gold
        Me.biMeasuring.Color3 = System.Drawing.Color.Red
        Me.biMeasuring.CommComponent = Me.EthernetIPforPLCSLCMicroCom1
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
        'EthernetIPforPLCSLCMicroCom1
        '
        Me.EthernetIPforPLCSLCMicroCom1.DisableSubscriptions = False
        Me.EthernetIPforPLCSLCMicroCom1.IPAddress = "192.168.0.10"
        Me.EthernetIPforPLCSLCMicroCom1.MyNode = 0
        Me.EthernetIPforPLCSLCMicroCom1.PollRateOverride = 0
        Me.EthernetIPforPLCSLCMicroCom1.Port = 44818
        Me.EthernetIPforPLCSLCMicroCom1.SynchronizingObject = Me
        Me.EthernetIPforPLCSLCMicroCom1.TargetNode = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("B Nazanin", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(151, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 28)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "ارتفاع گندم :"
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
        'btnSocket
        '
        Me.btnSocket.BackColor = System.Drawing.Color.Salmon
        Me.btnSocket.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnSocket.Location = New System.Drawing.Point(144, 6)
        Me.btnSocket.Name = "btnSocket"
        Me.btnSocket.Size = New System.Drawing.Size(94, 29)
        Me.btnSocket.TabIndex = 1
        Me.btnSocket.Text = "خواندن از سوکت"
        Me.btnSocket.UseVisualStyleBackColor = False
        Me.btnSocket.Visible = False
        '
        'btnSerial
        '
        Me.btnSerial.BackColor = System.Drawing.Color.LightGreen
        Me.btnSerial.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnSerial.Location = New System.Drawing.Point(144, 6)
        Me.btnSerial.Name = "btnSerial"
        Me.btnSerial.Size = New System.Drawing.Size(94, 29)
        Me.btnSerial.TabIndex = 0
        Me.btnSerial.Text = "خواندن از پورت"
        Me.btnSerial.UseVisualStyleBackColor = False
        '
        'tmrPing
        '
        Me.tmrPing.Interval = 500
        '
        'btnConnect
        '
        Me.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnConnect.Enabled = False
        Me.btnConnect.Font = New System.Drawing.Font("B Nazanin", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnConnect.Location = New System.Drawing.Point(132, 230)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(75, 38)
        Me.btnConnect.TabIndex = 1
        Me.btnConnect.Text = "اتصال"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'SerialPort1
        '
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'frmMain_PEC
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
        Me.Name = "frmMain_PEC"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Text = "دموی سطح سنج میزان"
        Me.TabControl1.ResumeLayout(False)
        Me.tpSettings.ResumeLayout(False)
        Me.tpSettings.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.tpMeasuring.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents tpSettings As System.Windows.Forms.TabPage
    Friend WithEvents tpMeasuring As System.Windows.Forms.TabPage
    Friend WithEvents txtIP As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents tmrPing As System.Windows.Forms.Timer
    Friend WithEvents btnConnect As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents biMeasuring As AdvancedHMIControls.BasicIndicator
    Friend WithEvents btnSerial As System.Windows.Forms.Button
    Friend WithEvents btnSocket As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents txtMeasured As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSocketPort As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmbSerialPorts As ComboBox
    Friend WithEvents txtNetID As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents rbEthernet As RadioButton
    Friend WithEvents rbSerial As RadioButton
    Friend WithEvents SerialPort1 As IO.Ports.SerialPort
    Friend WithEvents Label6 As Label
    Friend WithEvents EthernetIPforPLCSLCMicroCom1 As AdvancedHMIDrivers.EthernetIPforPLCSLCMicroCom
    Friend WithEvents Timer1 As Timer
End Class
