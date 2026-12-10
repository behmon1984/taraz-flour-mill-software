<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoadBackup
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
        Me.lblSiloStatTotal = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ModbusTcpCom1 = New AdvancedHMIDrivers.ModbusTcpCom(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.blblLine_Total7 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total6 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total5 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total4 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total3 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total2 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Total1 = New AdvancedHMIControls.BasicLabel()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.blblLine_Stock71 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock75 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock72 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock74 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock73 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock61 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock65 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock62 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock64 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock63 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock51 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock55 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock52 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock54 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock53 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock41 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock45 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock42 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock44 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock43 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock31 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock35 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock32 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock34 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock33 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock21 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock25 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock22 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock24 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock23 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock11 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock15 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock12 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock14 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock13 = New AdvancedHMIControls.BasicLabel()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.blblLine_Machine71 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine75 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine72 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine74 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine73 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine61 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine65 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine62 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine64 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine63 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine51 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine55 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine52 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine54 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine53 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine41 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine45 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine42 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine44 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine43 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine31 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine35 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine32 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine34 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine33 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine21 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine25 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine22 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine24 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine23 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine11 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine15 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine12 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine14 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine13 = New AdvancedHMIControls.BasicLabel()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblSiloStatTotal
        '
        Me.lblSiloStatTotal.BackColor = System.Drawing.Color.LightGray
        Me.lblSiloStatTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblSiloStatTotal.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSiloStatTotal.Location = New System.Drawing.Point(10, 25)
        Me.lblSiloStatTotal.Name = "lblSiloStatTotal"
        Me.lblSiloStatTotal.Size = New System.Drawing.Size(112, 40)
        Me.lblSiloStatTotal.TabIndex = 126
        Me.lblSiloStatTotal.Text = "مجموع"
        Me.lblSiloStatTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.lblSiloStatTotal, "ساعت ثبت آخرین کیسه")
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.LightGray
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 40)
        Me.Label1.TabIndex = 126
        Me.Label1.Text = "سیلو 5"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label1, "ساعت ثبت آخرین کیسه")
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(82, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 40)
        Me.Label2.TabIndex = 127
        Me.Label2.Text = "سیلو 4"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label2, "ساعت ثبت آخرین کیسه")
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.LightGray
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(230, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 40)
        Me.Label3.TabIndex = 129
        Me.Label3.Text = "سیلو 2"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label3, "ساعت ثبت آخرین کیسه")
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.LightGray
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(156, 25)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 40)
        Me.Label4.TabIndex = 128
        Me.Label4.Text = "سیلو 3"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label4, "ساعت ثبت آخرین کیسه")
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label5.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label5.Location = New System.Drawing.Point(304, 25)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 40)
        Me.Label5.TabIndex = 130
        Me.Label5.Text = "سیلو 1"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label5, "ساعت ثبت آخرین کیسه")
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.BackColor = System.Drawing.Color.LightGray
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label6.Location = New System.Drawing.Point(304, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(75, 40)
        Me.Label6.TabIndex = 135
        Me.Label6.Text = "سیلو 1"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label6, "ساعت ثبت آخرین کیسه")
        '
        'Label7
        '
        Me.Label7.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.BackColor = System.Drawing.Color.LightGray
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label7.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label7.Location = New System.Drawing.Point(230, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(75, 40)
        Me.Label7.TabIndex = 134
        Me.Label7.Text = "سیلو 2"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label7, "ساعت ثبت آخرین کیسه")
        '
        'Label8
        '
        Me.Label8.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.BackColor = System.Drawing.Color.LightGray
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label8.Location = New System.Drawing.Point(156, 25)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(75, 40)
        Me.Label8.TabIndex = 133
        Me.Label8.Text = "سیلو 3"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label8, "ساعت ثبت آخرین کیسه")
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label9.BackColor = System.Drawing.Color.LightGray
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label9.Location = New System.Drawing.Point(82, 25)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(75, 40)
        Me.Label9.TabIndex = 132
        Me.Label9.Text = "سیلو 4"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label9, "ساعت ثبت آخرین کیسه")
        '
        'Label10
        '
        Me.Label10.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label10.BackColor = System.Drawing.Color.LightGray
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label10.Font = New System.Drawing.Font("B Homa", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label10.Location = New System.Drawing.Point(8, 25)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(75, 40)
        Me.Label10.TabIndex = 131
        Me.Label10.Text = "سیلو 5"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.Label10, "ساعت ثبت آخرین کیسه")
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
        Me.GroupBox1.Controls.Add(Me.btnRefresh)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.btnNext)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.btnPrevious)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 14)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupBox1.Size = New System.Drawing.Size(935, 392)
        Me.GroupBox1.TabIndex = 126
        Me.GroupBox1.TabStop = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(430, 334)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 43)
        Me.btnRefresh.TabIndex = 129
        Me.btnRefresh.Text = "بازخوانی"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total7)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total6)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total5)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total4)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total3)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total2)
        Me.GroupBox4.Controls.Add(Me.lblSiloStatTotal)
        Me.GroupBox4.Controls.Add(Me.blblLine_Total1)
        Me.GroupBox4.Location = New System.Drawing.Point(8, 30)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(132, 288)
        Me.GroupBox4.TabIndex = 128
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "مجموع"
        '
        'blblLine_Total7
        '
        Me.blblLine_Total7.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total7.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total7.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total7.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total7.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total7.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total7.HighlightKeyCharacter = "!"
        Me.blblLine_Total7.KeypadAlpahNumeric = False
        Me.blblLine_Total7.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total7.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total7.KeypadMaxValue = 0.0R
        Me.blblLine_Total7.KeypadMinValue = 0.0R
        Me.blblLine_Total7.KeypadScaleFactor = 1.0R
        Me.blblLine_Total7.KeypadText = Nothing
        Me.blblLine_Total7.KeypadWidth = 300
        Me.blblLine_Total7.Location = New System.Drawing.Point(10, 245)
        Me.blblLine_Total7.Name = "blblLine_Total7"
        Me.blblLine_Total7.NumericFormat = Nothing
        Me.blblLine_Total7.PLCAddressKeypad = ""
        Me.blblLine_Total7.PLCAddressValue = ""
        Me.blblLine_Total7.PLCAddressVisible = ""
        Me.blblLine_Total7.PollRate = 0
        Me.blblLine_Total7.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total7.TabIndex = 132
        Me.blblLine_Total7.Tag = ""
        Me.blblLine_Total7.Text = "0"
        Me.blblLine_Total7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total7.Value = "0"
        Me.blblLine_Total7.ValuePrefix = Nothing
        Me.blblLine_Total7.ValueScaleFactor = 1.0R
        Me.blblLine_Total7.ValueSuffix = Nothing
        '
        'blblLine_Total6
        '
        Me.blblLine_Total6.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total6.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total6.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total6.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total6.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total6.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total6.HighlightKeyCharacter = "!"
        Me.blblLine_Total6.KeypadAlpahNumeric = False
        Me.blblLine_Total6.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total6.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total6.KeypadMaxValue = 0.0R
        Me.blblLine_Total6.KeypadMinValue = 0.0R
        Me.blblLine_Total6.KeypadScaleFactor = 1.0R
        Me.blblLine_Total6.KeypadText = Nothing
        Me.blblLine_Total6.KeypadWidth = 300
        Me.blblLine_Total6.Location = New System.Drawing.Point(10, 215)
        Me.blblLine_Total6.Name = "blblLine_Total6"
        Me.blblLine_Total6.NumericFormat = Nothing
        Me.blblLine_Total6.PLCAddressKeypad = ""
        Me.blblLine_Total6.PLCAddressValue = ""
        Me.blblLine_Total6.PLCAddressVisible = ""
        Me.blblLine_Total6.PollRate = 0
        Me.blblLine_Total6.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total6.TabIndex = 131
        Me.blblLine_Total6.Tag = ""
        Me.blblLine_Total6.Text = "0"
        Me.blblLine_Total6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total6.Value = "0"
        Me.blblLine_Total6.ValuePrefix = Nothing
        Me.blblLine_Total6.ValueScaleFactor = 1.0R
        Me.blblLine_Total6.ValueSuffix = Nothing
        '
        'blblLine_Total5
        '
        Me.blblLine_Total5.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total5.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total5.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total5.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total5.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total5.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total5.HighlightKeyCharacter = "!"
        Me.blblLine_Total5.KeypadAlpahNumeric = False
        Me.blblLine_Total5.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total5.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total5.KeypadMaxValue = 0.0R
        Me.blblLine_Total5.KeypadMinValue = 0.0R
        Me.blblLine_Total5.KeypadScaleFactor = 1.0R
        Me.blblLine_Total5.KeypadText = Nothing
        Me.blblLine_Total5.KeypadWidth = 300
        Me.blblLine_Total5.Location = New System.Drawing.Point(10, 185)
        Me.blblLine_Total5.Name = "blblLine_Total5"
        Me.blblLine_Total5.NumericFormat = Nothing
        Me.blblLine_Total5.PLCAddressKeypad = ""
        Me.blblLine_Total5.PLCAddressValue = ""
        Me.blblLine_Total5.PLCAddressVisible = ""
        Me.blblLine_Total5.PollRate = 0
        Me.blblLine_Total5.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total5.TabIndex = 130
        Me.blblLine_Total5.Tag = ""
        Me.blblLine_Total5.Text = "0"
        Me.blblLine_Total5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total5.Value = "0"
        Me.blblLine_Total5.ValuePrefix = Nothing
        Me.blblLine_Total5.ValueScaleFactor = 1.0R
        Me.blblLine_Total5.ValueSuffix = Nothing
        '
        'blblLine_Total4
        '
        Me.blblLine_Total4.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total4.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total4.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total4.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total4.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total4.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total4.HighlightKeyCharacter = "!"
        Me.blblLine_Total4.KeypadAlpahNumeric = False
        Me.blblLine_Total4.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total4.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total4.KeypadMaxValue = 0.0R
        Me.blblLine_Total4.KeypadMinValue = 0.0R
        Me.blblLine_Total4.KeypadScaleFactor = 1.0R
        Me.blblLine_Total4.KeypadText = Nothing
        Me.blblLine_Total4.KeypadWidth = 300
        Me.blblLine_Total4.Location = New System.Drawing.Point(10, 155)
        Me.blblLine_Total4.Name = "blblLine_Total4"
        Me.blblLine_Total4.NumericFormat = Nothing
        Me.blblLine_Total4.PLCAddressKeypad = ""
        Me.blblLine_Total4.PLCAddressValue = ""
        Me.blblLine_Total4.PLCAddressVisible = ""
        Me.blblLine_Total4.PollRate = 0
        Me.blblLine_Total4.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total4.TabIndex = 129
        Me.blblLine_Total4.Tag = ""
        Me.blblLine_Total4.Text = "0"
        Me.blblLine_Total4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total4.Value = "0"
        Me.blblLine_Total4.ValuePrefix = Nothing
        Me.blblLine_Total4.ValueScaleFactor = 1.0R
        Me.blblLine_Total4.ValueSuffix = Nothing
        '
        'blblLine_Total3
        '
        Me.blblLine_Total3.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total3.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total3.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total3.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total3.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total3.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total3.HighlightKeyCharacter = "!"
        Me.blblLine_Total3.KeypadAlpahNumeric = False
        Me.blblLine_Total3.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total3.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total3.KeypadMaxValue = 0.0R
        Me.blblLine_Total3.KeypadMinValue = 0.0R
        Me.blblLine_Total3.KeypadScaleFactor = 1.0R
        Me.blblLine_Total3.KeypadText = Nothing
        Me.blblLine_Total3.KeypadWidth = 300
        Me.blblLine_Total3.Location = New System.Drawing.Point(10, 125)
        Me.blblLine_Total3.Name = "blblLine_Total3"
        Me.blblLine_Total3.NumericFormat = Nothing
        Me.blblLine_Total3.PLCAddressKeypad = ""
        Me.blblLine_Total3.PLCAddressValue = ""
        Me.blblLine_Total3.PLCAddressVisible = ""
        Me.blblLine_Total3.PollRate = 0
        Me.blblLine_Total3.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total3.TabIndex = 128
        Me.blblLine_Total3.Tag = ""
        Me.blblLine_Total3.Text = "0"
        Me.blblLine_Total3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total3.Value = "0"
        Me.blblLine_Total3.ValuePrefix = Nothing
        Me.blblLine_Total3.ValueScaleFactor = 1.0R
        Me.blblLine_Total3.ValueSuffix = Nothing
        '
        'blblLine_Total2
        '
        Me.blblLine_Total2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total2.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total2.HighlightKeyCharacter = "!"
        Me.blblLine_Total2.KeypadAlpahNumeric = False
        Me.blblLine_Total2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total2.KeypadMaxValue = 0.0R
        Me.blblLine_Total2.KeypadMinValue = 0.0R
        Me.blblLine_Total2.KeypadScaleFactor = 1.0R
        Me.blblLine_Total2.KeypadText = Nothing
        Me.blblLine_Total2.KeypadWidth = 300
        Me.blblLine_Total2.Location = New System.Drawing.Point(10, 95)
        Me.blblLine_Total2.Name = "blblLine_Total2"
        Me.blblLine_Total2.NumericFormat = Nothing
        Me.blblLine_Total2.PLCAddressKeypad = ""
        Me.blblLine_Total2.PLCAddressValue = ""
        Me.blblLine_Total2.PLCAddressVisible = ""
        Me.blblLine_Total2.PollRate = 0
        Me.blblLine_Total2.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total2.TabIndex = 127
        Me.blblLine_Total2.Tag = ""
        Me.blblLine_Total2.Text = "0"
        Me.blblLine_Total2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total2.Value = "0"
        Me.blblLine_Total2.ValuePrefix = Nothing
        Me.blblLine_Total2.ValueScaleFactor = 1.0R
        Me.blblLine_Total2.ValueSuffix = Nothing
        '
        'blblLine_Total1
        '
        Me.blblLine_Total1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Total1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Total1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Total1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Total1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Total1.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Total1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Total1.HighlightKeyCharacter = "!"
        Me.blblLine_Total1.KeypadAlpahNumeric = False
        Me.blblLine_Total1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Total1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Total1.KeypadMaxValue = 0.0R
        Me.blblLine_Total1.KeypadMinValue = 0.0R
        Me.blblLine_Total1.KeypadScaleFactor = 1.0R
        Me.blblLine_Total1.KeypadText = Nothing
        Me.blblLine_Total1.KeypadWidth = 300
        Me.blblLine_Total1.Location = New System.Drawing.Point(10, 65)
        Me.blblLine_Total1.Name = "blblLine_Total1"
        Me.blblLine_Total1.NumericFormat = Nothing
        Me.blblLine_Total1.PLCAddressKeypad = ""
        Me.blblLine_Total1.PLCAddressValue = ""
        Me.blblLine_Total1.PLCAddressVisible = ""
        Me.blblLine_Total1.PollRate = 0
        Me.blblLine_Total1.Size = New System.Drawing.Size(112, 31)
        Me.blblLine_Total1.TabIndex = 126
        Me.blblLine_Total1.Tag = ""
        Me.blblLine_Total1.Text = "0"
        Me.blblLine_Total1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Total1.Value = "0"
        Me.blblLine_Total1.ValuePrefix = Nothing
        Me.blblLine_Total1.ValueScaleFactor = 1.0R
        Me.blblLine_Total1.ValueSuffix = Nothing
        '
        'btnNext
        '
        Me.btnNext.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNext.Enabled = False
        Me.btnNext.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnNext.Location = New System.Drawing.Point(512, 334)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(75, 43)
        Me.btnNext.TabIndex = 127
        Me.btnNext.Text = "هفته بعد"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock71)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock75)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock72)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock74)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock73)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock61)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock65)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock62)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock64)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock63)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock51)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock55)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock52)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock54)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock53)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock41)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock45)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock42)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock44)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock43)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock31)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock35)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock32)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock34)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock33)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock21)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock25)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock22)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock24)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock23)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock11)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock15)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock12)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock14)
        Me.GroupBox3.Controls.Add(Me.blblLine_Stock13)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Location = New System.Drawing.Point(148, 30)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(386, 288)
        Me.GroupBox3.TabIndex = 127
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "انبار"
        '
        'blblLine_Stock71
        '
        Me.blblLine_Stock71.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock71.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock71.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock71.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock71.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock71.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock71.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock71.HighlightKeyCharacter = "!"
        Me.blblLine_Stock71.KeypadAlpahNumeric = False
        Me.blblLine_Stock71.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock71.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock71.KeypadMaxValue = 0.0R
        Me.blblLine_Stock71.KeypadMinValue = 0.0R
        Me.blblLine_Stock71.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock71.KeypadText = Nothing
        Me.blblLine_Stock71.KeypadWidth = 300
        Me.blblLine_Stock71.Location = New System.Drawing.Point(304, 245)
        Me.blblLine_Stock71.Name = "blblLine_Stock71"
        Me.blblLine_Stock71.NumericFormat = Nothing
        Me.blblLine_Stock71.PLCAddressKeypad = ""
        Me.blblLine_Stock71.PLCAddressValue = ""
        Me.blblLine_Stock71.PLCAddressVisible = ""
        Me.blblLine_Stock71.PollRate = 0
        Me.blblLine_Stock71.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock71.TabIndex = 196
        Me.blblLine_Stock71.Tag = ""
        Me.blblLine_Stock71.Text = "0"
        Me.blblLine_Stock71.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock71.Value = "0"
        Me.blblLine_Stock71.ValuePrefix = Nothing
        Me.blblLine_Stock71.ValueScaleFactor = 1.0R
        Me.blblLine_Stock71.ValueSuffix = Nothing
        '
        'blblLine_Stock75
        '
        Me.blblLine_Stock75.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock75.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock75.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock75.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock75.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock75.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock75.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock75.HighlightKeyCharacter = "!"
        Me.blblLine_Stock75.KeypadAlpahNumeric = False
        Me.blblLine_Stock75.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock75.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock75.KeypadMaxValue = 0.0R
        Me.blblLine_Stock75.KeypadMinValue = 0.0R
        Me.blblLine_Stock75.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock75.KeypadText = Nothing
        Me.blblLine_Stock75.KeypadWidth = 300
        Me.blblLine_Stock75.Location = New System.Drawing.Point(8, 245)
        Me.blblLine_Stock75.Name = "blblLine_Stock75"
        Me.blblLine_Stock75.NumericFormat = Nothing
        Me.blblLine_Stock75.PLCAddressKeypad = ""
        Me.blblLine_Stock75.PLCAddressValue = ""
        Me.blblLine_Stock75.PLCAddressVisible = ""
        Me.blblLine_Stock75.PollRate = 0
        Me.blblLine_Stock75.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock75.TabIndex = 197
        Me.blblLine_Stock75.Tag = ""
        Me.blblLine_Stock75.Text = "0"
        Me.blblLine_Stock75.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock75.Value = "0"
        Me.blblLine_Stock75.ValuePrefix = Nothing
        Me.blblLine_Stock75.ValueScaleFactor = 1.0R
        Me.blblLine_Stock75.ValueSuffix = Nothing
        '
        'blblLine_Stock72
        '
        Me.blblLine_Stock72.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock72.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock72.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock72.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock72.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock72.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock72.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock72.HighlightKeyCharacter = "!"
        Me.blblLine_Stock72.KeypadAlpahNumeric = False
        Me.blblLine_Stock72.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock72.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock72.KeypadMaxValue = 0.0R
        Me.blblLine_Stock72.KeypadMinValue = 0.0R
        Me.blblLine_Stock72.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock72.KeypadText = Nothing
        Me.blblLine_Stock72.KeypadWidth = 300
        Me.blblLine_Stock72.Location = New System.Drawing.Point(230, 245)
        Me.blblLine_Stock72.Name = "blblLine_Stock72"
        Me.blblLine_Stock72.NumericFormat = Nothing
        Me.blblLine_Stock72.PLCAddressKeypad = ""
        Me.blblLine_Stock72.PLCAddressValue = ""
        Me.blblLine_Stock72.PLCAddressVisible = ""
        Me.blblLine_Stock72.PollRate = 0
        Me.blblLine_Stock72.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock72.TabIndex = 198
        Me.blblLine_Stock72.Tag = ""
        Me.blblLine_Stock72.Text = "0"
        Me.blblLine_Stock72.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock72.Value = "0"
        Me.blblLine_Stock72.ValuePrefix = Nothing
        Me.blblLine_Stock72.ValueScaleFactor = 1.0R
        Me.blblLine_Stock72.ValueSuffix = Nothing
        '
        'blblLine_Stock74
        '
        Me.blblLine_Stock74.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock74.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock74.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock74.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock74.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock74.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock74.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock74.HighlightKeyCharacter = "!"
        Me.blblLine_Stock74.KeypadAlpahNumeric = False
        Me.blblLine_Stock74.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock74.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock74.KeypadMaxValue = 0.0R
        Me.blblLine_Stock74.KeypadMinValue = 0.0R
        Me.blblLine_Stock74.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock74.KeypadText = Nothing
        Me.blblLine_Stock74.KeypadWidth = 300
        Me.blblLine_Stock74.Location = New System.Drawing.Point(82, 245)
        Me.blblLine_Stock74.Name = "blblLine_Stock74"
        Me.blblLine_Stock74.NumericFormat = Nothing
        Me.blblLine_Stock74.PLCAddressKeypad = ""
        Me.blblLine_Stock74.PLCAddressValue = ""
        Me.blblLine_Stock74.PLCAddressVisible = ""
        Me.blblLine_Stock74.PollRate = 0
        Me.blblLine_Stock74.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock74.TabIndex = 199
        Me.blblLine_Stock74.Tag = ""
        Me.blblLine_Stock74.Text = "0"
        Me.blblLine_Stock74.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock74.Value = "0"
        Me.blblLine_Stock74.ValuePrefix = Nothing
        Me.blblLine_Stock74.ValueScaleFactor = 1.0R
        Me.blblLine_Stock74.ValueSuffix = Nothing
        '
        'blblLine_Stock73
        '
        Me.blblLine_Stock73.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock73.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock73.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock73.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock73.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock73.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock73.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock73.HighlightKeyCharacter = "!"
        Me.blblLine_Stock73.KeypadAlpahNumeric = False
        Me.blblLine_Stock73.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock73.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock73.KeypadMaxValue = 0.0R
        Me.blblLine_Stock73.KeypadMinValue = 0.0R
        Me.blblLine_Stock73.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock73.KeypadText = Nothing
        Me.blblLine_Stock73.KeypadWidth = 300
        Me.blblLine_Stock73.Location = New System.Drawing.Point(156, 245)
        Me.blblLine_Stock73.Name = "blblLine_Stock73"
        Me.blblLine_Stock73.NumericFormat = Nothing
        Me.blblLine_Stock73.PLCAddressKeypad = ""
        Me.blblLine_Stock73.PLCAddressValue = ""
        Me.blblLine_Stock73.PLCAddressVisible = ""
        Me.blblLine_Stock73.PollRate = 0
        Me.blblLine_Stock73.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock73.TabIndex = 200
        Me.blblLine_Stock73.Tag = ""
        Me.blblLine_Stock73.Text = "0"
        Me.blblLine_Stock73.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock73.Value = "0"
        Me.blblLine_Stock73.ValuePrefix = Nothing
        Me.blblLine_Stock73.ValueScaleFactor = 1.0R
        Me.blblLine_Stock73.ValueSuffix = Nothing
        '
        'blblLine_Stock61
        '
        Me.blblLine_Stock61.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock61.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock61.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock61.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock61.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock61.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock61.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock61.HighlightKeyCharacter = "!"
        Me.blblLine_Stock61.KeypadAlpahNumeric = False
        Me.blblLine_Stock61.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock61.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock61.KeypadMaxValue = 0.0R
        Me.blblLine_Stock61.KeypadMinValue = 0.0R
        Me.blblLine_Stock61.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock61.KeypadText = Nothing
        Me.blblLine_Stock61.KeypadWidth = 300
        Me.blblLine_Stock61.Location = New System.Drawing.Point(304, 215)
        Me.blblLine_Stock61.Name = "blblLine_Stock61"
        Me.blblLine_Stock61.NumericFormat = Nothing
        Me.blblLine_Stock61.PLCAddressKeypad = ""
        Me.blblLine_Stock61.PLCAddressValue = ""
        Me.blblLine_Stock61.PLCAddressVisible = ""
        Me.blblLine_Stock61.PollRate = 0
        Me.blblLine_Stock61.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock61.TabIndex = 191
        Me.blblLine_Stock61.Tag = ""
        Me.blblLine_Stock61.Text = "0"
        Me.blblLine_Stock61.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock61.Value = "0"
        Me.blblLine_Stock61.ValuePrefix = Nothing
        Me.blblLine_Stock61.ValueScaleFactor = 1.0R
        Me.blblLine_Stock61.ValueSuffix = Nothing
        '
        'blblLine_Stock65
        '
        Me.blblLine_Stock65.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock65.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock65.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock65.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock65.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock65.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock65.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock65.HighlightKeyCharacter = "!"
        Me.blblLine_Stock65.KeypadAlpahNumeric = False
        Me.blblLine_Stock65.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock65.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock65.KeypadMaxValue = 0.0R
        Me.blblLine_Stock65.KeypadMinValue = 0.0R
        Me.blblLine_Stock65.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock65.KeypadText = Nothing
        Me.blblLine_Stock65.KeypadWidth = 300
        Me.blblLine_Stock65.Location = New System.Drawing.Point(8, 215)
        Me.blblLine_Stock65.Name = "blblLine_Stock65"
        Me.blblLine_Stock65.NumericFormat = Nothing
        Me.blblLine_Stock65.PLCAddressKeypad = ""
        Me.blblLine_Stock65.PLCAddressValue = ""
        Me.blblLine_Stock65.PLCAddressVisible = ""
        Me.blblLine_Stock65.PollRate = 0
        Me.blblLine_Stock65.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock65.TabIndex = 192
        Me.blblLine_Stock65.Tag = ""
        Me.blblLine_Stock65.Text = "0"
        Me.blblLine_Stock65.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock65.Value = "0"
        Me.blblLine_Stock65.ValuePrefix = Nothing
        Me.blblLine_Stock65.ValueScaleFactor = 1.0R
        Me.blblLine_Stock65.ValueSuffix = Nothing
        '
        'blblLine_Stock62
        '
        Me.blblLine_Stock62.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock62.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock62.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock62.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock62.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock62.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock62.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock62.HighlightKeyCharacter = "!"
        Me.blblLine_Stock62.KeypadAlpahNumeric = False
        Me.blblLine_Stock62.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock62.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock62.KeypadMaxValue = 0.0R
        Me.blblLine_Stock62.KeypadMinValue = 0.0R
        Me.blblLine_Stock62.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock62.KeypadText = Nothing
        Me.blblLine_Stock62.KeypadWidth = 300
        Me.blblLine_Stock62.Location = New System.Drawing.Point(230, 215)
        Me.blblLine_Stock62.Name = "blblLine_Stock62"
        Me.blblLine_Stock62.NumericFormat = Nothing
        Me.blblLine_Stock62.PLCAddressKeypad = ""
        Me.blblLine_Stock62.PLCAddressValue = ""
        Me.blblLine_Stock62.PLCAddressVisible = ""
        Me.blblLine_Stock62.PollRate = 0
        Me.blblLine_Stock62.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock62.TabIndex = 193
        Me.blblLine_Stock62.Tag = ""
        Me.blblLine_Stock62.Text = "0"
        Me.blblLine_Stock62.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock62.Value = "0"
        Me.blblLine_Stock62.ValuePrefix = Nothing
        Me.blblLine_Stock62.ValueScaleFactor = 1.0R
        Me.blblLine_Stock62.ValueSuffix = Nothing
        '
        'blblLine_Stock64
        '
        Me.blblLine_Stock64.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock64.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock64.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock64.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock64.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock64.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock64.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock64.HighlightKeyCharacter = "!"
        Me.blblLine_Stock64.KeypadAlpahNumeric = False
        Me.blblLine_Stock64.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock64.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock64.KeypadMaxValue = 0.0R
        Me.blblLine_Stock64.KeypadMinValue = 0.0R
        Me.blblLine_Stock64.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock64.KeypadText = Nothing
        Me.blblLine_Stock64.KeypadWidth = 300
        Me.blblLine_Stock64.Location = New System.Drawing.Point(82, 215)
        Me.blblLine_Stock64.Name = "blblLine_Stock64"
        Me.blblLine_Stock64.NumericFormat = Nothing
        Me.blblLine_Stock64.PLCAddressKeypad = ""
        Me.blblLine_Stock64.PLCAddressValue = ""
        Me.blblLine_Stock64.PLCAddressVisible = ""
        Me.blblLine_Stock64.PollRate = 0
        Me.blblLine_Stock64.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock64.TabIndex = 194
        Me.blblLine_Stock64.Tag = ""
        Me.blblLine_Stock64.Text = "0"
        Me.blblLine_Stock64.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock64.Value = "0"
        Me.blblLine_Stock64.ValuePrefix = Nothing
        Me.blblLine_Stock64.ValueScaleFactor = 1.0R
        Me.blblLine_Stock64.ValueSuffix = Nothing
        '
        'blblLine_Stock63
        '
        Me.blblLine_Stock63.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock63.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock63.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock63.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock63.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock63.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock63.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock63.HighlightKeyCharacter = "!"
        Me.blblLine_Stock63.KeypadAlpahNumeric = False
        Me.blblLine_Stock63.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock63.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock63.KeypadMaxValue = 0.0R
        Me.blblLine_Stock63.KeypadMinValue = 0.0R
        Me.blblLine_Stock63.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock63.KeypadText = Nothing
        Me.blblLine_Stock63.KeypadWidth = 300
        Me.blblLine_Stock63.Location = New System.Drawing.Point(156, 215)
        Me.blblLine_Stock63.Name = "blblLine_Stock63"
        Me.blblLine_Stock63.NumericFormat = Nothing
        Me.blblLine_Stock63.PLCAddressKeypad = ""
        Me.blblLine_Stock63.PLCAddressValue = ""
        Me.blblLine_Stock63.PLCAddressVisible = ""
        Me.blblLine_Stock63.PollRate = 0
        Me.blblLine_Stock63.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock63.TabIndex = 195
        Me.blblLine_Stock63.Tag = ""
        Me.blblLine_Stock63.Text = "0"
        Me.blblLine_Stock63.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock63.Value = "0"
        Me.blblLine_Stock63.ValuePrefix = Nothing
        Me.blblLine_Stock63.ValueScaleFactor = 1.0R
        Me.blblLine_Stock63.ValueSuffix = Nothing
        '
        'blblLine_Stock51
        '
        Me.blblLine_Stock51.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock51.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock51.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock51.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock51.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock51.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock51.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock51.HighlightKeyCharacter = "!"
        Me.blblLine_Stock51.KeypadAlpahNumeric = False
        Me.blblLine_Stock51.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock51.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock51.KeypadMaxValue = 0.0R
        Me.blblLine_Stock51.KeypadMinValue = 0.0R
        Me.blblLine_Stock51.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock51.KeypadText = Nothing
        Me.blblLine_Stock51.KeypadWidth = 300
        Me.blblLine_Stock51.Location = New System.Drawing.Point(304, 185)
        Me.blblLine_Stock51.Name = "blblLine_Stock51"
        Me.blblLine_Stock51.NumericFormat = Nothing
        Me.blblLine_Stock51.PLCAddressKeypad = ""
        Me.blblLine_Stock51.PLCAddressValue = ""
        Me.blblLine_Stock51.PLCAddressVisible = ""
        Me.blblLine_Stock51.PollRate = 0
        Me.blblLine_Stock51.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock51.TabIndex = 186
        Me.blblLine_Stock51.Tag = ""
        Me.blblLine_Stock51.Text = "0"
        Me.blblLine_Stock51.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock51.Value = "0"
        Me.blblLine_Stock51.ValuePrefix = Nothing
        Me.blblLine_Stock51.ValueScaleFactor = 1.0R
        Me.blblLine_Stock51.ValueSuffix = Nothing
        '
        'blblLine_Stock55
        '
        Me.blblLine_Stock55.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock55.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock55.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock55.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock55.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock55.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock55.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock55.HighlightKeyCharacter = "!"
        Me.blblLine_Stock55.KeypadAlpahNumeric = False
        Me.blblLine_Stock55.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock55.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock55.KeypadMaxValue = 0.0R
        Me.blblLine_Stock55.KeypadMinValue = 0.0R
        Me.blblLine_Stock55.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock55.KeypadText = Nothing
        Me.blblLine_Stock55.KeypadWidth = 300
        Me.blblLine_Stock55.Location = New System.Drawing.Point(8, 185)
        Me.blblLine_Stock55.Name = "blblLine_Stock55"
        Me.blblLine_Stock55.NumericFormat = Nothing
        Me.blblLine_Stock55.PLCAddressKeypad = ""
        Me.blblLine_Stock55.PLCAddressValue = ""
        Me.blblLine_Stock55.PLCAddressVisible = ""
        Me.blblLine_Stock55.PollRate = 0
        Me.blblLine_Stock55.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock55.TabIndex = 187
        Me.blblLine_Stock55.Tag = ""
        Me.blblLine_Stock55.Text = "0"
        Me.blblLine_Stock55.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock55.Value = "0"
        Me.blblLine_Stock55.ValuePrefix = Nothing
        Me.blblLine_Stock55.ValueScaleFactor = 1.0R
        Me.blblLine_Stock55.ValueSuffix = Nothing
        '
        'blblLine_Stock52
        '
        Me.blblLine_Stock52.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock52.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock52.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock52.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock52.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock52.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock52.HighlightKeyCharacter = "!"
        Me.blblLine_Stock52.KeypadAlpahNumeric = False
        Me.blblLine_Stock52.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock52.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock52.KeypadMaxValue = 0.0R
        Me.blblLine_Stock52.KeypadMinValue = 0.0R
        Me.blblLine_Stock52.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock52.KeypadText = Nothing
        Me.blblLine_Stock52.KeypadWidth = 300
        Me.blblLine_Stock52.Location = New System.Drawing.Point(230, 185)
        Me.blblLine_Stock52.Name = "blblLine_Stock52"
        Me.blblLine_Stock52.NumericFormat = Nothing
        Me.blblLine_Stock52.PLCAddressKeypad = ""
        Me.blblLine_Stock52.PLCAddressValue = ""
        Me.blblLine_Stock52.PLCAddressVisible = ""
        Me.blblLine_Stock52.PollRate = 0
        Me.blblLine_Stock52.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock52.TabIndex = 188
        Me.blblLine_Stock52.Tag = ""
        Me.blblLine_Stock52.Text = "0"
        Me.blblLine_Stock52.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock52.Value = "0"
        Me.blblLine_Stock52.ValuePrefix = Nothing
        Me.blblLine_Stock52.ValueScaleFactor = 1.0R
        Me.blblLine_Stock52.ValueSuffix = Nothing
        '
        'blblLine_Stock54
        '
        Me.blblLine_Stock54.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock54.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock54.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock54.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock54.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock54.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock54.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock54.HighlightKeyCharacter = "!"
        Me.blblLine_Stock54.KeypadAlpahNumeric = False
        Me.blblLine_Stock54.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock54.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock54.KeypadMaxValue = 0.0R
        Me.blblLine_Stock54.KeypadMinValue = 0.0R
        Me.blblLine_Stock54.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock54.KeypadText = Nothing
        Me.blblLine_Stock54.KeypadWidth = 300
        Me.blblLine_Stock54.Location = New System.Drawing.Point(82, 185)
        Me.blblLine_Stock54.Name = "blblLine_Stock54"
        Me.blblLine_Stock54.NumericFormat = Nothing
        Me.blblLine_Stock54.PLCAddressKeypad = ""
        Me.blblLine_Stock54.PLCAddressValue = ""
        Me.blblLine_Stock54.PLCAddressVisible = ""
        Me.blblLine_Stock54.PollRate = 0
        Me.blblLine_Stock54.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock54.TabIndex = 189
        Me.blblLine_Stock54.Tag = ""
        Me.blblLine_Stock54.Text = "0"
        Me.blblLine_Stock54.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock54.Value = "0"
        Me.blblLine_Stock54.ValuePrefix = Nothing
        Me.blblLine_Stock54.ValueScaleFactor = 1.0R
        Me.blblLine_Stock54.ValueSuffix = Nothing
        '
        'blblLine_Stock53
        '
        Me.blblLine_Stock53.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock53.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock53.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock53.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock53.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock53.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock53.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock53.HighlightKeyCharacter = "!"
        Me.blblLine_Stock53.KeypadAlpahNumeric = False
        Me.blblLine_Stock53.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock53.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock53.KeypadMaxValue = 0.0R
        Me.blblLine_Stock53.KeypadMinValue = 0.0R
        Me.blblLine_Stock53.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock53.KeypadText = Nothing
        Me.blblLine_Stock53.KeypadWidth = 300
        Me.blblLine_Stock53.Location = New System.Drawing.Point(156, 185)
        Me.blblLine_Stock53.Name = "blblLine_Stock53"
        Me.blblLine_Stock53.NumericFormat = Nothing
        Me.blblLine_Stock53.PLCAddressKeypad = ""
        Me.blblLine_Stock53.PLCAddressValue = ""
        Me.blblLine_Stock53.PLCAddressVisible = ""
        Me.blblLine_Stock53.PollRate = 0
        Me.blblLine_Stock53.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock53.TabIndex = 190
        Me.blblLine_Stock53.Tag = ""
        Me.blblLine_Stock53.Text = "0"
        Me.blblLine_Stock53.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock53.Value = "0"
        Me.blblLine_Stock53.ValuePrefix = Nothing
        Me.blblLine_Stock53.ValueScaleFactor = 1.0R
        Me.blblLine_Stock53.ValueSuffix = Nothing
        '
        'blblLine_Stock41
        '
        Me.blblLine_Stock41.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock41.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock41.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock41.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock41.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock41.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock41.HighlightKeyCharacter = "!"
        Me.blblLine_Stock41.KeypadAlpahNumeric = False
        Me.blblLine_Stock41.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock41.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock41.KeypadMaxValue = 0.0R
        Me.blblLine_Stock41.KeypadMinValue = 0.0R
        Me.blblLine_Stock41.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock41.KeypadText = Nothing
        Me.blblLine_Stock41.KeypadWidth = 300
        Me.blblLine_Stock41.Location = New System.Drawing.Point(304, 155)
        Me.blblLine_Stock41.Name = "blblLine_Stock41"
        Me.blblLine_Stock41.NumericFormat = Nothing
        Me.blblLine_Stock41.PLCAddressKeypad = ""
        Me.blblLine_Stock41.PLCAddressValue = ""
        Me.blblLine_Stock41.PLCAddressVisible = ""
        Me.blblLine_Stock41.PollRate = 0
        Me.blblLine_Stock41.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock41.TabIndex = 181
        Me.blblLine_Stock41.Tag = ""
        Me.blblLine_Stock41.Text = "0"
        Me.blblLine_Stock41.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock41.Value = "0"
        Me.blblLine_Stock41.ValuePrefix = Nothing
        Me.blblLine_Stock41.ValueScaleFactor = 1.0R
        Me.blblLine_Stock41.ValueSuffix = Nothing
        '
        'blblLine_Stock45
        '
        Me.blblLine_Stock45.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock45.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock45.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock45.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock45.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock45.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock45.HighlightKeyCharacter = "!"
        Me.blblLine_Stock45.KeypadAlpahNumeric = False
        Me.blblLine_Stock45.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock45.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock45.KeypadMaxValue = 0.0R
        Me.blblLine_Stock45.KeypadMinValue = 0.0R
        Me.blblLine_Stock45.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock45.KeypadText = Nothing
        Me.blblLine_Stock45.KeypadWidth = 300
        Me.blblLine_Stock45.Location = New System.Drawing.Point(8, 155)
        Me.blblLine_Stock45.Name = "blblLine_Stock45"
        Me.blblLine_Stock45.NumericFormat = Nothing
        Me.blblLine_Stock45.PLCAddressKeypad = ""
        Me.blblLine_Stock45.PLCAddressValue = ""
        Me.blblLine_Stock45.PLCAddressVisible = ""
        Me.blblLine_Stock45.PollRate = 0
        Me.blblLine_Stock45.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock45.TabIndex = 182
        Me.blblLine_Stock45.Tag = ""
        Me.blblLine_Stock45.Text = "0"
        Me.blblLine_Stock45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock45.Value = "0"
        Me.blblLine_Stock45.ValuePrefix = Nothing
        Me.blblLine_Stock45.ValueScaleFactor = 1.0R
        Me.blblLine_Stock45.ValueSuffix = Nothing
        '
        'blblLine_Stock42
        '
        Me.blblLine_Stock42.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock42.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock42.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock42.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock42.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock42.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock42.HighlightKeyCharacter = "!"
        Me.blblLine_Stock42.KeypadAlpahNumeric = False
        Me.blblLine_Stock42.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock42.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock42.KeypadMaxValue = 0.0R
        Me.blblLine_Stock42.KeypadMinValue = 0.0R
        Me.blblLine_Stock42.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock42.KeypadText = Nothing
        Me.blblLine_Stock42.KeypadWidth = 300
        Me.blblLine_Stock42.Location = New System.Drawing.Point(230, 155)
        Me.blblLine_Stock42.Name = "blblLine_Stock42"
        Me.blblLine_Stock42.NumericFormat = Nothing
        Me.blblLine_Stock42.PLCAddressKeypad = ""
        Me.blblLine_Stock42.PLCAddressValue = ""
        Me.blblLine_Stock42.PLCAddressVisible = ""
        Me.blblLine_Stock42.PollRate = 0
        Me.blblLine_Stock42.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock42.TabIndex = 183
        Me.blblLine_Stock42.Tag = ""
        Me.blblLine_Stock42.Text = "0"
        Me.blblLine_Stock42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock42.Value = "0"
        Me.blblLine_Stock42.ValuePrefix = Nothing
        Me.blblLine_Stock42.ValueScaleFactor = 1.0R
        Me.blblLine_Stock42.ValueSuffix = Nothing
        '
        'blblLine_Stock44
        '
        Me.blblLine_Stock44.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock44.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock44.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock44.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock44.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock44.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock44.HighlightKeyCharacter = "!"
        Me.blblLine_Stock44.KeypadAlpahNumeric = False
        Me.blblLine_Stock44.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock44.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock44.KeypadMaxValue = 0.0R
        Me.blblLine_Stock44.KeypadMinValue = 0.0R
        Me.blblLine_Stock44.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock44.KeypadText = Nothing
        Me.blblLine_Stock44.KeypadWidth = 300
        Me.blblLine_Stock44.Location = New System.Drawing.Point(82, 155)
        Me.blblLine_Stock44.Name = "blblLine_Stock44"
        Me.blblLine_Stock44.NumericFormat = Nothing
        Me.blblLine_Stock44.PLCAddressKeypad = ""
        Me.blblLine_Stock44.PLCAddressValue = ""
        Me.blblLine_Stock44.PLCAddressVisible = ""
        Me.blblLine_Stock44.PollRate = 0
        Me.blblLine_Stock44.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock44.TabIndex = 184
        Me.blblLine_Stock44.Tag = ""
        Me.blblLine_Stock44.Text = "0"
        Me.blblLine_Stock44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock44.Value = "0"
        Me.blblLine_Stock44.ValuePrefix = Nothing
        Me.blblLine_Stock44.ValueScaleFactor = 1.0R
        Me.blblLine_Stock44.ValueSuffix = Nothing
        '
        'blblLine_Stock43
        '
        Me.blblLine_Stock43.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock43.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock43.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock43.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock43.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock43.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock43.HighlightKeyCharacter = "!"
        Me.blblLine_Stock43.KeypadAlpahNumeric = False
        Me.blblLine_Stock43.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock43.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock43.KeypadMaxValue = 0.0R
        Me.blblLine_Stock43.KeypadMinValue = 0.0R
        Me.blblLine_Stock43.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock43.KeypadText = Nothing
        Me.blblLine_Stock43.KeypadWidth = 300
        Me.blblLine_Stock43.Location = New System.Drawing.Point(156, 155)
        Me.blblLine_Stock43.Name = "blblLine_Stock43"
        Me.blblLine_Stock43.NumericFormat = Nothing
        Me.blblLine_Stock43.PLCAddressKeypad = ""
        Me.blblLine_Stock43.PLCAddressValue = ""
        Me.blblLine_Stock43.PLCAddressVisible = ""
        Me.blblLine_Stock43.PollRate = 0
        Me.blblLine_Stock43.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock43.TabIndex = 185
        Me.blblLine_Stock43.Tag = ""
        Me.blblLine_Stock43.Text = "0"
        Me.blblLine_Stock43.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock43.Value = "0"
        Me.blblLine_Stock43.ValuePrefix = Nothing
        Me.blblLine_Stock43.ValueScaleFactor = 1.0R
        Me.blblLine_Stock43.ValueSuffix = Nothing
        '
        'blblLine_Stock31
        '
        Me.blblLine_Stock31.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock31.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock31.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock31.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock31.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock31.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock31.HighlightKeyCharacter = "!"
        Me.blblLine_Stock31.KeypadAlpahNumeric = False
        Me.blblLine_Stock31.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock31.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock31.KeypadMaxValue = 0.0R
        Me.blblLine_Stock31.KeypadMinValue = 0.0R
        Me.blblLine_Stock31.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock31.KeypadText = Nothing
        Me.blblLine_Stock31.KeypadWidth = 300
        Me.blblLine_Stock31.Location = New System.Drawing.Point(304, 125)
        Me.blblLine_Stock31.Name = "blblLine_Stock31"
        Me.blblLine_Stock31.NumericFormat = Nothing
        Me.blblLine_Stock31.PLCAddressKeypad = ""
        Me.blblLine_Stock31.PLCAddressValue = ""
        Me.blblLine_Stock31.PLCAddressVisible = ""
        Me.blblLine_Stock31.PollRate = 0
        Me.blblLine_Stock31.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock31.TabIndex = 176
        Me.blblLine_Stock31.Tag = ""
        Me.blblLine_Stock31.Text = "0"
        Me.blblLine_Stock31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock31.Value = "0"
        Me.blblLine_Stock31.ValuePrefix = Nothing
        Me.blblLine_Stock31.ValueScaleFactor = 1.0R
        Me.blblLine_Stock31.ValueSuffix = Nothing
        '
        'blblLine_Stock35
        '
        Me.blblLine_Stock35.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock35.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock35.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock35.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock35.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock35.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock35.HighlightKeyCharacter = "!"
        Me.blblLine_Stock35.KeypadAlpahNumeric = False
        Me.blblLine_Stock35.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock35.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock35.KeypadMaxValue = 0.0R
        Me.blblLine_Stock35.KeypadMinValue = 0.0R
        Me.blblLine_Stock35.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock35.KeypadText = Nothing
        Me.blblLine_Stock35.KeypadWidth = 300
        Me.blblLine_Stock35.Location = New System.Drawing.Point(8, 125)
        Me.blblLine_Stock35.Name = "blblLine_Stock35"
        Me.blblLine_Stock35.NumericFormat = Nothing
        Me.blblLine_Stock35.PLCAddressKeypad = ""
        Me.blblLine_Stock35.PLCAddressValue = ""
        Me.blblLine_Stock35.PLCAddressVisible = ""
        Me.blblLine_Stock35.PollRate = 0
        Me.blblLine_Stock35.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock35.TabIndex = 177
        Me.blblLine_Stock35.Tag = ""
        Me.blblLine_Stock35.Text = "0"
        Me.blblLine_Stock35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock35.Value = "0"
        Me.blblLine_Stock35.ValuePrefix = Nothing
        Me.blblLine_Stock35.ValueScaleFactor = 1.0R
        Me.blblLine_Stock35.ValueSuffix = Nothing
        '
        'blblLine_Stock32
        '
        Me.blblLine_Stock32.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock32.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock32.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock32.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock32.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock32.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock32.HighlightKeyCharacter = "!"
        Me.blblLine_Stock32.KeypadAlpahNumeric = False
        Me.blblLine_Stock32.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock32.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock32.KeypadMaxValue = 0.0R
        Me.blblLine_Stock32.KeypadMinValue = 0.0R
        Me.blblLine_Stock32.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock32.KeypadText = Nothing
        Me.blblLine_Stock32.KeypadWidth = 300
        Me.blblLine_Stock32.Location = New System.Drawing.Point(230, 125)
        Me.blblLine_Stock32.Name = "blblLine_Stock32"
        Me.blblLine_Stock32.NumericFormat = Nothing
        Me.blblLine_Stock32.PLCAddressKeypad = ""
        Me.blblLine_Stock32.PLCAddressValue = ""
        Me.blblLine_Stock32.PLCAddressVisible = ""
        Me.blblLine_Stock32.PollRate = 0
        Me.blblLine_Stock32.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock32.TabIndex = 178
        Me.blblLine_Stock32.Tag = ""
        Me.blblLine_Stock32.Text = "0"
        Me.blblLine_Stock32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock32.Value = "0"
        Me.blblLine_Stock32.ValuePrefix = Nothing
        Me.blblLine_Stock32.ValueScaleFactor = 1.0R
        Me.blblLine_Stock32.ValueSuffix = Nothing
        '
        'blblLine_Stock34
        '
        Me.blblLine_Stock34.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock34.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock34.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock34.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock34.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock34.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock34.HighlightKeyCharacter = "!"
        Me.blblLine_Stock34.KeypadAlpahNumeric = False
        Me.blblLine_Stock34.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock34.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock34.KeypadMaxValue = 0.0R
        Me.blblLine_Stock34.KeypadMinValue = 0.0R
        Me.blblLine_Stock34.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock34.KeypadText = Nothing
        Me.blblLine_Stock34.KeypadWidth = 300
        Me.blblLine_Stock34.Location = New System.Drawing.Point(82, 125)
        Me.blblLine_Stock34.Name = "blblLine_Stock34"
        Me.blblLine_Stock34.NumericFormat = Nothing
        Me.blblLine_Stock34.PLCAddressKeypad = ""
        Me.blblLine_Stock34.PLCAddressValue = ""
        Me.blblLine_Stock34.PLCAddressVisible = ""
        Me.blblLine_Stock34.PollRate = 0
        Me.blblLine_Stock34.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock34.TabIndex = 179
        Me.blblLine_Stock34.Tag = ""
        Me.blblLine_Stock34.Text = "0"
        Me.blblLine_Stock34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock34.Value = "0"
        Me.blblLine_Stock34.ValuePrefix = Nothing
        Me.blblLine_Stock34.ValueScaleFactor = 1.0R
        Me.blblLine_Stock34.ValueSuffix = Nothing
        '
        'blblLine_Stock33
        '
        Me.blblLine_Stock33.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock33.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock33.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock33.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock33.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock33.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock33.HighlightKeyCharacter = "!"
        Me.blblLine_Stock33.KeypadAlpahNumeric = False
        Me.blblLine_Stock33.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock33.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock33.KeypadMaxValue = 0.0R
        Me.blblLine_Stock33.KeypadMinValue = 0.0R
        Me.blblLine_Stock33.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock33.KeypadText = Nothing
        Me.blblLine_Stock33.KeypadWidth = 300
        Me.blblLine_Stock33.Location = New System.Drawing.Point(156, 125)
        Me.blblLine_Stock33.Name = "blblLine_Stock33"
        Me.blblLine_Stock33.NumericFormat = Nothing
        Me.blblLine_Stock33.PLCAddressKeypad = ""
        Me.blblLine_Stock33.PLCAddressValue = ""
        Me.blblLine_Stock33.PLCAddressVisible = ""
        Me.blblLine_Stock33.PollRate = 0
        Me.blblLine_Stock33.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock33.TabIndex = 180
        Me.blblLine_Stock33.Tag = ""
        Me.blblLine_Stock33.Text = "0"
        Me.blblLine_Stock33.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock33.Value = "0"
        Me.blblLine_Stock33.ValuePrefix = Nothing
        Me.blblLine_Stock33.ValueScaleFactor = 1.0R
        Me.blblLine_Stock33.ValueSuffix = Nothing
        '
        'blblLine_Stock21
        '
        Me.blblLine_Stock21.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock21.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock21.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock21.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock21.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock21.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock21.HighlightKeyCharacter = "!"
        Me.blblLine_Stock21.KeypadAlpahNumeric = False
        Me.blblLine_Stock21.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock21.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock21.KeypadMaxValue = 0.0R
        Me.blblLine_Stock21.KeypadMinValue = 0.0R
        Me.blblLine_Stock21.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock21.KeypadText = Nothing
        Me.blblLine_Stock21.KeypadWidth = 300
        Me.blblLine_Stock21.Location = New System.Drawing.Point(304, 95)
        Me.blblLine_Stock21.Name = "blblLine_Stock21"
        Me.blblLine_Stock21.NumericFormat = Nothing
        Me.blblLine_Stock21.PLCAddressKeypad = ""
        Me.blblLine_Stock21.PLCAddressValue = ""
        Me.blblLine_Stock21.PLCAddressVisible = ""
        Me.blblLine_Stock21.PollRate = 0
        Me.blblLine_Stock21.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock21.TabIndex = 171
        Me.blblLine_Stock21.Tag = ""
        Me.blblLine_Stock21.Text = "0"
        Me.blblLine_Stock21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock21.Value = "0"
        Me.blblLine_Stock21.ValuePrefix = Nothing
        Me.blblLine_Stock21.ValueScaleFactor = 1.0R
        Me.blblLine_Stock21.ValueSuffix = Nothing
        '
        'blblLine_Stock25
        '
        Me.blblLine_Stock25.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock25.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock25.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock25.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock25.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock25.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock25.HighlightKeyCharacter = "!"
        Me.blblLine_Stock25.KeypadAlpahNumeric = False
        Me.blblLine_Stock25.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock25.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock25.KeypadMaxValue = 0.0R
        Me.blblLine_Stock25.KeypadMinValue = 0.0R
        Me.blblLine_Stock25.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock25.KeypadText = Nothing
        Me.blblLine_Stock25.KeypadWidth = 300
        Me.blblLine_Stock25.Location = New System.Drawing.Point(8, 95)
        Me.blblLine_Stock25.Name = "blblLine_Stock25"
        Me.blblLine_Stock25.NumericFormat = Nothing
        Me.blblLine_Stock25.PLCAddressKeypad = ""
        Me.blblLine_Stock25.PLCAddressValue = ""
        Me.blblLine_Stock25.PLCAddressVisible = ""
        Me.blblLine_Stock25.PollRate = 0
        Me.blblLine_Stock25.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock25.TabIndex = 172
        Me.blblLine_Stock25.Tag = ""
        Me.blblLine_Stock25.Text = "0"
        Me.blblLine_Stock25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock25.Value = "0"
        Me.blblLine_Stock25.ValuePrefix = Nothing
        Me.blblLine_Stock25.ValueScaleFactor = 1.0R
        Me.blblLine_Stock25.ValueSuffix = Nothing
        '
        'blblLine_Stock22
        '
        Me.blblLine_Stock22.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock22.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock22.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock22.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock22.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock22.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock22.HighlightKeyCharacter = "!"
        Me.blblLine_Stock22.KeypadAlpahNumeric = False
        Me.blblLine_Stock22.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock22.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock22.KeypadMaxValue = 0.0R
        Me.blblLine_Stock22.KeypadMinValue = 0.0R
        Me.blblLine_Stock22.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock22.KeypadText = Nothing
        Me.blblLine_Stock22.KeypadWidth = 300
        Me.blblLine_Stock22.Location = New System.Drawing.Point(230, 95)
        Me.blblLine_Stock22.Name = "blblLine_Stock22"
        Me.blblLine_Stock22.NumericFormat = Nothing
        Me.blblLine_Stock22.PLCAddressKeypad = ""
        Me.blblLine_Stock22.PLCAddressValue = ""
        Me.blblLine_Stock22.PLCAddressVisible = ""
        Me.blblLine_Stock22.PollRate = 0
        Me.blblLine_Stock22.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock22.TabIndex = 173
        Me.blblLine_Stock22.Tag = ""
        Me.blblLine_Stock22.Text = "0"
        Me.blblLine_Stock22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock22.Value = "0"
        Me.blblLine_Stock22.ValuePrefix = Nothing
        Me.blblLine_Stock22.ValueScaleFactor = 1.0R
        Me.blblLine_Stock22.ValueSuffix = Nothing
        '
        'blblLine_Stock24
        '
        Me.blblLine_Stock24.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock24.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock24.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock24.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock24.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock24.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock24.HighlightKeyCharacter = "!"
        Me.blblLine_Stock24.KeypadAlpahNumeric = False
        Me.blblLine_Stock24.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock24.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock24.KeypadMaxValue = 0.0R
        Me.blblLine_Stock24.KeypadMinValue = 0.0R
        Me.blblLine_Stock24.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock24.KeypadText = Nothing
        Me.blblLine_Stock24.KeypadWidth = 300
        Me.blblLine_Stock24.Location = New System.Drawing.Point(82, 95)
        Me.blblLine_Stock24.Name = "blblLine_Stock24"
        Me.blblLine_Stock24.NumericFormat = Nothing
        Me.blblLine_Stock24.PLCAddressKeypad = ""
        Me.blblLine_Stock24.PLCAddressValue = ""
        Me.blblLine_Stock24.PLCAddressVisible = ""
        Me.blblLine_Stock24.PollRate = 0
        Me.blblLine_Stock24.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock24.TabIndex = 174
        Me.blblLine_Stock24.Tag = ""
        Me.blblLine_Stock24.Text = "0"
        Me.blblLine_Stock24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock24.Value = "0"
        Me.blblLine_Stock24.ValuePrefix = Nothing
        Me.blblLine_Stock24.ValueScaleFactor = 1.0R
        Me.blblLine_Stock24.ValueSuffix = Nothing
        '
        'blblLine_Stock23
        '
        Me.blblLine_Stock23.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock23.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock23.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock23.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock23.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock23.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock23.HighlightKeyCharacter = "!"
        Me.blblLine_Stock23.KeypadAlpahNumeric = False
        Me.blblLine_Stock23.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock23.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock23.KeypadMaxValue = 0.0R
        Me.blblLine_Stock23.KeypadMinValue = 0.0R
        Me.blblLine_Stock23.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock23.KeypadText = Nothing
        Me.blblLine_Stock23.KeypadWidth = 300
        Me.blblLine_Stock23.Location = New System.Drawing.Point(156, 95)
        Me.blblLine_Stock23.Name = "blblLine_Stock23"
        Me.blblLine_Stock23.NumericFormat = Nothing
        Me.blblLine_Stock23.PLCAddressKeypad = ""
        Me.blblLine_Stock23.PLCAddressValue = ""
        Me.blblLine_Stock23.PLCAddressVisible = ""
        Me.blblLine_Stock23.PollRate = 0
        Me.blblLine_Stock23.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock23.TabIndex = 175
        Me.blblLine_Stock23.Tag = ""
        Me.blblLine_Stock23.Text = "0"
        Me.blblLine_Stock23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock23.Value = "0"
        Me.blblLine_Stock23.ValuePrefix = Nothing
        Me.blblLine_Stock23.ValueScaleFactor = 1.0R
        Me.blblLine_Stock23.ValueSuffix = Nothing
        '
        'blblLine_Stock11
        '
        Me.blblLine_Stock11.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock11.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock11.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock11.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock11.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock11.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock11.HighlightKeyCharacter = "!"
        Me.blblLine_Stock11.KeypadAlpahNumeric = False
        Me.blblLine_Stock11.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock11.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock11.KeypadMaxValue = 0.0R
        Me.blblLine_Stock11.KeypadMinValue = 0.0R
        Me.blblLine_Stock11.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock11.KeypadText = Nothing
        Me.blblLine_Stock11.KeypadWidth = 300
        Me.blblLine_Stock11.Location = New System.Drawing.Point(304, 65)
        Me.blblLine_Stock11.Name = "blblLine_Stock11"
        Me.blblLine_Stock11.NumericFormat = Nothing
        Me.blblLine_Stock11.PLCAddressKeypad = ""
        Me.blblLine_Stock11.PLCAddressValue = ""
        Me.blblLine_Stock11.PLCAddressVisible = ""
        Me.blblLine_Stock11.PollRate = 0
        Me.blblLine_Stock11.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock11.TabIndex = 169
        Me.blblLine_Stock11.Tag = ""
        Me.blblLine_Stock11.Text = "0"
        Me.blblLine_Stock11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock11.Value = "0"
        Me.blblLine_Stock11.ValuePrefix = Nothing
        Me.blblLine_Stock11.ValueScaleFactor = 1.0R
        Me.blblLine_Stock11.ValueSuffix = Nothing
        '
        'blblLine_Stock15
        '
        Me.blblLine_Stock15.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock15.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock15.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock15.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock15.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock15.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock15.HighlightKeyCharacter = "!"
        Me.blblLine_Stock15.KeypadAlpahNumeric = False
        Me.blblLine_Stock15.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock15.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock15.KeypadMaxValue = 0.0R
        Me.blblLine_Stock15.KeypadMinValue = 0.0R
        Me.blblLine_Stock15.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock15.KeypadText = Nothing
        Me.blblLine_Stock15.KeypadWidth = 300
        Me.blblLine_Stock15.Location = New System.Drawing.Point(8, 65)
        Me.blblLine_Stock15.Name = "blblLine_Stock15"
        Me.blblLine_Stock15.NumericFormat = Nothing
        Me.blblLine_Stock15.PLCAddressKeypad = ""
        Me.blblLine_Stock15.PLCAddressValue = ""
        Me.blblLine_Stock15.PLCAddressVisible = ""
        Me.blblLine_Stock15.PollRate = 0
        Me.blblLine_Stock15.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock15.TabIndex = 168
        Me.blblLine_Stock15.Tag = ""
        Me.blblLine_Stock15.Text = "0"
        Me.blblLine_Stock15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock15.Value = "0"
        Me.blblLine_Stock15.ValuePrefix = Nothing
        Me.blblLine_Stock15.ValueScaleFactor = 1.0R
        Me.blblLine_Stock15.ValueSuffix = Nothing
        '
        'blblLine_Stock12
        '
        Me.blblLine_Stock12.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock12.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock12.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock12.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock12.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock12.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock12.HighlightKeyCharacter = "!"
        Me.blblLine_Stock12.KeypadAlpahNumeric = False
        Me.blblLine_Stock12.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock12.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock12.KeypadMaxValue = 0.0R
        Me.blblLine_Stock12.KeypadMinValue = 0.0R
        Me.blblLine_Stock12.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock12.KeypadText = Nothing
        Me.blblLine_Stock12.KeypadWidth = 300
        Me.blblLine_Stock12.Location = New System.Drawing.Point(230, 65)
        Me.blblLine_Stock12.Name = "blblLine_Stock12"
        Me.blblLine_Stock12.NumericFormat = Nothing
        Me.blblLine_Stock12.PLCAddressKeypad = ""
        Me.blblLine_Stock12.PLCAddressValue = ""
        Me.blblLine_Stock12.PLCAddressVisible = ""
        Me.blblLine_Stock12.PollRate = 0
        Me.blblLine_Stock12.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock12.TabIndex = 167
        Me.blblLine_Stock12.Tag = ""
        Me.blblLine_Stock12.Text = "0"
        Me.blblLine_Stock12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock12.Value = "0"
        Me.blblLine_Stock12.ValuePrefix = Nothing
        Me.blblLine_Stock12.ValueScaleFactor = 1.0R
        Me.blblLine_Stock12.ValueSuffix = Nothing
        '
        'blblLine_Stock14
        '
        Me.blblLine_Stock14.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock14.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock14.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock14.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock14.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock14.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock14.HighlightKeyCharacter = "!"
        Me.blblLine_Stock14.KeypadAlpahNumeric = False
        Me.blblLine_Stock14.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock14.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock14.KeypadMaxValue = 0.0R
        Me.blblLine_Stock14.KeypadMinValue = 0.0R
        Me.blblLine_Stock14.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock14.KeypadText = Nothing
        Me.blblLine_Stock14.KeypadWidth = 300
        Me.blblLine_Stock14.Location = New System.Drawing.Point(82, 65)
        Me.blblLine_Stock14.Name = "blblLine_Stock14"
        Me.blblLine_Stock14.NumericFormat = Nothing
        Me.blblLine_Stock14.PLCAddressKeypad = ""
        Me.blblLine_Stock14.PLCAddressValue = ""
        Me.blblLine_Stock14.PLCAddressVisible = ""
        Me.blblLine_Stock14.PollRate = 0
        Me.blblLine_Stock14.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock14.TabIndex = 170
        Me.blblLine_Stock14.Tag = ""
        Me.blblLine_Stock14.Text = "0"
        Me.blblLine_Stock14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock14.Value = "0"
        Me.blblLine_Stock14.ValuePrefix = Nothing
        Me.blblLine_Stock14.ValueScaleFactor = 1.0R
        Me.blblLine_Stock14.ValueSuffix = Nothing
        '
        'blblLine_Stock13
        '
        Me.blblLine_Stock13.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock13.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock13.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock13.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock13.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock13.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock13.HighlightKeyCharacter = "!"
        Me.blblLine_Stock13.KeypadAlpahNumeric = False
        Me.blblLine_Stock13.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock13.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock13.KeypadMaxValue = 0.0R
        Me.blblLine_Stock13.KeypadMinValue = 0.0R
        Me.blblLine_Stock13.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock13.KeypadText = Nothing
        Me.blblLine_Stock13.KeypadWidth = 300
        Me.blblLine_Stock13.Location = New System.Drawing.Point(156, 65)
        Me.blblLine_Stock13.Name = "blblLine_Stock13"
        Me.blblLine_Stock13.NumericFormat = Nothing
        Me.blblLine_Stock13.PLCAddressKeypad = ""
        Me.blblLine_Stock13.PLCAddressValue = ""
        Me.blblLine_Stock13.PLCAddressVisible = ""
        Me.blblLine_Stock13.PollRate = 0
        Me.blblLine_Stock13.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock13.TabIndex = 166
        Me.blblLine_Stock13.Tag = ""
        Me.blblLine_Stock13.Text = "0"
        Me.blblLine_Stock13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock13.Value = "0"
        Me.blblLine_Stock13.ValuePrefix = Nothing
        Me.blblLine_Stock13.ValueScaleFactor = 1.0R
        Me.blblLine_Stock13.ValueSuffix = Nothing
        '
        'btnPrevious
        '
        Me.btnPrevious.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrevious.Enabled = False
        Me.btnPrevious.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnPrevious.Location = New System.Drawing.Point(348, 334)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(75, 43)
        Me.btnPrevious.TabIndex = 128
        Me.btnPrevious.Text = "هفته قبل"
        Me.btnPrevious.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine71)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine75)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine72)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine74)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine73)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine61)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine65)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine62)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine64)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine63)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine51)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine55)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine52)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine54)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine53)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine41)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine45)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine42)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine44)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine43)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine31)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine35)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine32)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine34)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine33)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine21)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine25)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine22)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine24)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine23)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine11)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine15)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine12)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine14)
        Me.GroupBox2.Controls.Add(Me.blblLine_Machine13)
        Me.GroupBox2.Location = New System.Drawing.Point(542, 30)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(386, 288)
        Me.GroupBox2.TabIndex = 126
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "بارگیری"
        '
        'blblLine_Machine71
        '
        Me.blblLine_Machine71.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine71.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine71.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine71.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine71.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine71.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine71.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine71.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine71.HighlightKeyCharacter = "!"
        Me.blblLine_Machine71.KeypadAlpahNumeric = False
        Me.blblLine_Machine71.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine71.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine71.KeypadMaxValue = 0.0R
        Me.blblLine_Machine71.KeypadMinValue = 0.0R
        Me.blblLine_Machine71.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine71.KeypadText = Nothing
        Me.blblLine_Machine71.KeypadWidth = 300
        Me.blblLine_Machine71.Location = New System.Drawing.Point(304, 245)
        Me.blblLine_Machine71.Name = "blblLine_Machine71"
        Me.blblLine_Machine71.NumericFormat = Nothing
        Me.blblLine_Machine71.PLCAddressKeypad = ""
        Me.blblLine_Machine71.PLCAddressValue = ""
        Me.blblLine_Machine71.PLCAddressVisible = ""
        Me.blblLine_Machine71.PollRate = 0
        Me.blblLine_Machine71.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine71.TabIndex = 161
        Me.blblLine_Machine71.Tag = ""
        Me.blblLine_Machine71.Text = "0"
        Me.blblLine_Machine71.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine71.Value = "0"
        Me.blblLine_Machine71.ValuePrefix = Nothing
        Me.blblLine_Machine71.ValueScaleFactor = 1.0R
        Me.blblLine_Machine71.ValueSuffix = Nothing
        '
        'blblLine_Machine75
        '
        Me.blblLine_Machine75.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine75.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine75.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine75.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine75.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine75.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine75.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine75.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine75.HighlightKeyCharacter = "!"
        Me.blblLine_Machine75.KeypadAlpahNumeric = False
        Me.blblLine_Machine75.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine75.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine75.KeypadMaxValue = 0.0R
        Me.blblLine_Machine75.KeypadMinValue = 0.0R
        Me.blblLine_Machine75.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine75.KeypadText = Nothing
        Me.blblLine_Machine75.KeypadWidth = 300
        Me.blblLine_Machine75.Location = New System.Drawing.Point(8, 245)
        Me.blblLine_Machine75.Name = "blblLine_Machine75"
        Me.blblLine_Machine75.NumericFormat = Nothing
        Me.blblLine_Machine75.PLCAddressKeypad = ""
        Me.blblLine_Machine75.PLCAddressValue = ""
        Me.blblLine_Machine75.PLCAddressVisible = ""
        Me.blblLine_Machine75.PollRate = 0
        Me.blblLine_Machine75.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine75.TabIndex = 162
        Me.blblLine_Machine75.Tag = ""
        Me.blblLine_Machine75.Text = "0"
        Me.blblLine_Machine75.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine75.Value = "0"
        Me.blblLine_Machine75.ValuePrefix = Nothing
        Me.blblLine_Machine75.ValueScaleFactor = 1.0R
        Me.blblLine_Machine75.ValueSuffix = Nothing
        '
        'blblLine_Machine72
        '
        Me.blblLine_Machine72.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine72.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine72.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine72.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine72.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine72.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine72.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine72.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine72.HighlightKeyCharacter = "!"
        Me.blblLine_Machine72.KeypadAlpahNumeric = False
        Me.blblLine_Machine72.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine72.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine72.KeypadMaxValue = 0.0R
        Me.blblLine_Machine72.KeypadMinValue = 0.0R
        Me.blblLine_Machine72.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine72.KeypadText = Nothing
        Me.blblLine_Machine72.KeypadWidth = 300
        Me.blblLine_Machine72.Location = New System.Drawing.Point(230, 245)
        Me.blblLine_Machine72.Name = "blblLine_Machine72"
        Me.blblLine_Machine72.NumericFormat = Nothing
        Me.blblLine_Machine72.PLCAddressKeypad = ""
        Me.blblLine_Machine72.PLCAddressValue = ""
        Me.blblLine_Machine72.PLCAddressVisible = ""
        Me.blblLine_Machine72.PollRate = 0
        Me.blblLine_Machine72.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine72.TabIndex = 163
        Me.blblLine_Machine72.Tag = ""
        Me.blblLine_Machine72.Text = "0"
        Me.blblLine_Machine72.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine72.Value = "0"
        Me.blblLine_Machine72.ValuePrefix = Nothing
        Me.blblLine_Machine72.ValueScaleFactor = 1.0R
        Me.blblLine_Machine72.ValueSuffix = Nothing
        '
        'blblLine_Machine74
        '
        Me.blblLine_Machine74.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine74.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine74.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine74.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine74.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine74.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine74.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine74.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine74.HighlightKeyCharacter = "!"
        Me.blblLine_Machine74.KeypadAlpahNumeric = False
        Me.blblLine_Machine74.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine74.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine74.KeypadMaxValue = 0.0R
        Me.blblLine_Machine74.KeypadMinValue = 0.0R
        Me.blblLine_Machine74.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine74.KeypadText = Nothing
        Me.blblLine_Machine74.KeypadWidth = 300
        Me.blblLine_Machine74.Location = New System.Drawing.Point(82, 245)
        Me.blblLine_Machine74.Name = "blblLine_Machine74"
        Me.blblLine_Machine74.NumericFormat = Nothing
        Me.blblLine_Machine74.PLCAddressKeypad = ""
        Me.blblLine_Machine74.PLCAddressValue = ""
        Me.blblLine_Machine74.PLCAddressVisible = ""
        Me.blblLine_Machine74.PollRate = 0
        Me.blblLine_Machine74.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine74.TabIndex = 164
        Me.blblLine_Machine74.Tag = ""
        Me.blblLine_Machine74.Text = "0"
        Me.blblLine_Machine74.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine74.Value = "0"
        Me.blblLine_Machine74.ValuePrefix = Nothing
        Me.blblLine_Machine74.ValueScaleFactor = 1.0R
        Me.blblLine_Machine74.ValueSuffix = Nothing
        '
        'blblLine_Machine73
        '
        Me.blblLine_Machine73.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine73.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine73.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine73.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine73.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine73.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine73.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine73.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine73.HighlightKeyCharacter = "!"
        Me.blblLine_Machine73.KeypadAlpahNumeric = False
        Me.blblLine_Machine73.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine73.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine73.KeypadMaxValue = 0.0R
        Me.blblLine_Machine73.KeypadMinValue = 0.0R
        Me.blblLine_Machine73.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine73.KeypadText = Nothing
        Me.blblLine_Machine73.KeypadWidth = 300
        Me.blblLine_Machine73.Location = New System.Drawing.Point(156, 245)
        Me.blblLine_Machine73.Name = "blblLine_Machine73"
        Me.blblLine_Machine73.NumericFormat = Nothing
        Me.blblLine_Machine73.PLCAddressKeypad = ""
        Me.blblLine_Machine73.PLCAddressValue = ""
        Me.blblLine_Machine73.PLCAddressVisible = ""
        Me.blblLine_Machine73.PollRate = 0
        Me.blblLine_Machine73.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine73.TabIndex = 165
        Me.blblLine_Machine73.Tag = ""
        Me.blblLine_Machine73.Text = "0"
        Me.blblLine_Machine73.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine73.Value = "0"
        Me.blblLine_Machine73.ValuePrefix = Nothing
        Me.blblLine_Machine73.ValueScaleFactor = 1.0R
        Me.blblLine_Machine73.ValueSuffix = Nothing
        '
        'blblLine_Machine61
        '
        Me.blblLine_Machine61.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine61.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine61.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine61.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine61.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine61.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine61.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine61.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine61.HighlightKeyCharacter = "!"
        Me.blblLine_Machine61.KeypadAlpahNumeric = False
        Me.blblLine_Machine61.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine61.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine61.KeypadMaxValue = 0.0R
        Me.blblLine_Machine61.KeypadMinValue = 0.0R
        Me.blblLine_Machine61.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine61.KeypadText = Nothing
        Me.blblLine_Machine61.KeypadWidth = 300
        Me.blblLine_Machine61.Location = New System.Drawing.Point(304, 215)
        Me.blblLine_Machine61.Name = "blblLine_Machine61"
        Me.blblLine_Machine61.NumericFormat = Nothing
        Me.blblLine_Machine61.PLCAddressKeypad = ""
        Me.blblLine_Machine61.PLCAddressValue = ""
        Me.blblLine_Machine61.PLCAddressVisible = ""
        Me.blblLine_Machine61.PollRate = 0
        Me.blblLine_Machine61.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine61.TabIndex = 156
        Me.blblLine_Machine61.Tag = ""
        Me.blblLine_Machine61.Text = "0"
        Me.blblLine_Machine61.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine61.Value = "0"
        Me.blblLine_Machine61.ValuePrefix = Nothing
        Me.blblLine_Machine61.ValueScaleFactor = 1.0R
        Me.blblLine_Machine61.ValueSuffix = Nothing
        '
        'blblLine_Machine65
        '
        Me.blblLine_Machine65.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine65.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine65.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine65.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine65.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine65.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine65.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine65.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine65.HighlightKeyCharacter = "!"
        Me.blblLine_Machine65.KeypadAlpahNumeric = False
        Me.blblLine_Machine65.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine65.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine65.KeypadMaxValue = 0.0R
        Me.blblLine_Machine65.KeypadMinValue = 0.0R
        Me.blblLine_Machine65.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine65.KeypadText = Nothing
        Me.blblLine_Machine65.KeypadWidth = 300
        Me.blblLine_Machine65.Location = New System.Drawing.Point(8, 215)
        Me.blblLine_Machine65.Name = "blblLine_Machine65"
        Me.blblLine_Machine65.NumericFormat = Nothing
        Me.blblLine_Machine65.PLCAddressKeypad = ""
        Me.blblLine_Machine65.PLCAddressValue = ""
        Me.blblLine_Machine65.PLCAddressVisible = ""
        Me.blblLine_Machine65.PollRate = 0
        Me.blblLine_Machine65.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine65.TabIndex = 157
        Me.blblLine_Machine65.Tag = ""
        Me.blblLine_Machine65.Text = "0"
        Me.blblLine_Machine65.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine65.Value = "0"
        Me.blblLine_Machine65.ValuePrefix = Nothing
        Me.blblLine_Machine65.ValueScaleFactor = 1.0R
        Me.blblLine_Machine65.ValueSuffix = Nothing
        '
        'blblLine_Machine62
        '
        Me.blblLine_Machine62.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine62.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine62.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine62.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine62.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine62.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine62.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine62.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine62.HighlightKeyCharacter = "!"
        Me.blblLine_Machine62.KeypadAlpahNumeric = False
        Me.blblLine_Machine62.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine62.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine62.KeypadMaxValue = 0.0R
        Me.blblLine_Machine62.KeypadMinValue = 0.0R
        Me.blblLine_Machine62.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine62.KeypadText = Nothing
        Me.blblLine_Machine62.KeypadWidth = 300
        Me.blblLine_Machine62.Location = New System.Drawing.Point(230, 215)
        Me.blblLine_Machine62.Name = "blblLine_Machine62"
        Me.blblLine_Machine62.NumericFormat = Nothing
        Me.blblLine_Machine62.PLCAddressKeypad = ""
        Me.blblLine_Machine62.PLCAddressValue = ""
        Me.blblLine_Machine62.PLCAddressVisible = ""
        Me.blblLine_Machine62.PollRate = 0
        Me.blblLine_Machine62.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine62.TabIndex = 158
        Me.blblLine_Machine62.Tag = ""
        Me.blblLine_Machine62.Text = "0"
        Me.blblLine_Machine62.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine62.Value = "0"
        Me.blblLine_Machine62.ValuePrefix = Nothing
        Me.blblLine_Machine62.ValueScaleFactor = 1.0R
        Me.blblLine_Machine62.ValueSuffix = Nothing
        '
        'blblLine_Machine64
        '
        Me.blblLine_Machine64.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine64.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine64.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine64.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine64.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine64.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine64.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine64.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine64.HighlightKeyCharacter = "!"
        Me.blblLine_Machine64.KeypadAlpahNumeric = False
        Me.blblLine_Machine64.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine64.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine64.KeypadMaxValue = 0.0R
        Me.blblLine_Machine64.KeypadMinValue = 0.0R
        Me.blblLine_Machine64.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine64.KeypadText = Nothing
        Me.blblLine_Machine64.KeypadWidth = 300
        Me.blblLine_Machine64.Location = New System.Drawing.Point(82, 215)
        Me.blblLine_Machine64.Name = "blblLine_Machine64"
        Me.blblLine_Machine64.NumericFormat = Nothing
        Me.blblLine_Machine64.PLCAddressKeypad = ""
        Me.blblLine_Machine64.PLCAddressValue = ""
        Me.blblLine_Machine64.PLCAddressVisible = ""
        Me.blblLine_Machine64.PollRate = 0
        Me.blblLine_Machine64.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine64.TabIndex = 159
        Me.blblLine_Machine64.Tag = ""
        Me.blblLine_Machine64.Text = "0"
        Me.blblLine_Machine64.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine64.Value = "0"
        Me.blblLine_Machine64.ValuePrefix = Nothing
        Me.blblLine_Machine64.ValueScaleFactor = 1.0R
        Me.blblLine_Machine64.ValueSuffix = Nothing
        '
        'blblLine_Machine63
        '
        Me.blblLine_Machine63.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine63.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine63.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine63.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine63.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine63.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine63.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine63.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine63.HighlightKeyCharacter = "!"
        Me.blblLine_Machine63.KeypadAlpahNumeric = False
        Me.blblLine_Machine63.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine63.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine63.KeypadMaxValue = 0.0R
        Me.blblLine_Machine63.KeypadMinValue = 0.0R
        Me.blblLine_Machine63.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine63.KeypadText = Nothing
        Me.blblLine_Machine63.KeypadWidth = 300
        Me.blblLine_Machine63.Location = New System.Drawing.Point(156, 215)
        Me.blblLine_Machine63.Name = "blblLine_Machine63"
        Me.blblLine_Machine63.NumericFormat = Nothing
        Me.blblLine_Machine63.PLCAddressKeypad = ""
        Me.blblLine_Machine63.PLCAddressValue = ""
        Me.blblLine_Machine63.PLCAddressVisible = ""
        Me.blblLine_Machine63.PollRate = 0
        Me.blblLine_Machine63.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine63.TabIndex = 160
        Me.blblLine_Machine63.Tag = ""
        Me.blblLine_Machine63.Text = "0"
        Me.blblLine_Machine63.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine63.Value = "0"
        Me.blblLine_Machine63.ValuePrefix = Nothing
        Me.blblLine_Machine63.ValueScaleFactor = 1.0R
        Me.blblLine_Machine63.ValueSuffix = Nothing
        '
        'blblLine_Machine51
        '
        Me.blblLine_Machine51.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine51.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine51.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine51.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine51.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine51.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine51.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine51.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine51.HighlightKeyCharacter = "!"
        Me.blblLine_Machine51.KeypadAlpahNumeric = False
        Me.blblLine_Machine51.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine51.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine51.KeypadMaxValue = 0.0R
        Me.blblLine_Machine51.KeypadMinValue = 0.0R
        Me.blblLine_Machine51.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine51.KeypadText = Nothing
        Me.blblLine_Machine51.KeypadWidth = 300
        Me.blblLine_Machine51.Location = New System.Drawing.Point(304, 185)
        Me.blblLine_Machine51.Name = "blblLine_Machine51"
        Me.blblLine_Machine51.NumericFormat = Nothing
        Me.blblLine_Machine51.PLCAddressKeypad = ""
        Me.blblLine_Machine51.PLCAddressValue = ""
        Me.blblLine_Machine51.PLCAddressVisible = ""
        Me.blblLine_Machine51.PollRate = 0
        Me.blblLine_Machine51.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine51.TabIndex = 151
        Me.blblLine_Machine51.Tag = ""
        Me.blblLine_Machine51.Text = "0"
        Me.blblLine_Machine51.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine51.Value = "0"
        Me.blblLine_Machine51.ValuePrefix = Nothing
        Me.blblLine_Machine51.ValueScaleFactor = 1.0R
        Me.blblLine_Machine51.ValueSuffix = Nothing
        '
        'blblLine_Machine55
        '
        Me.blblLine_Machine55.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine55.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine55.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine55.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine55.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine55.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine55.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine55.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine55.HighlightKeyCharacter = "!"
        Me.blblLine_Machine55.KeypadAlpahNumeric = False
        Me.blblLine_Machine55.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine55.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine55.KeypadMaxValue = 0.0R
        Me.blblLine_Machine55.KeypadMinValue = 0.0R
        Me.blblLine_Machine55.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine55.KeypadText = Nothing
        Me.blblLine_Machine55.KeypadWidth = 300
        Me.blblLine_Machine55.Location = New System.Drawing.Point(8, 185)
        Me.blblLine_Machine55.Name = "blblLine_Machine55"
        Me.blblLine_Machine55.NumericFormat = Nothing
        Me.blblLine_Machine55.PLCAddressKeypad = ""
        Me.blblLine_Machine55.PLCAddressValue = ""
        Me.blblLine_Machine55.PLCAddressVisible = ""
        Me.blblLine_Machine55.PollRate = 0
        Me.blblLine_Machine55.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine55.TabIndex = 152
        Me.blblLine_Machine55.Tag = ""
        Me.blblLine_Machine55.Text = "0"
        Me.blblLine_Machine55.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine55.Value = "0"
        Me.blblLine_Machine55.ValuePrefix = Nothing
        Me.blblLine_Machine55.ValueScaleFactor = 1.0R
        Me.blblLine_Machine55.ValueSuffix = Nothing
        '
        'blblLine_Machine52
        '
        Me.blblLine_Machine52.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine52.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine52.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine52.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine52.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine52.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine52.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine52.HighlightKeyCharacter = "!"
        Me.blblLine_Machine52.KeypadAlpahNumeric = False
        Me.blblLine_Machine52.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine52.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine52.KeypadMaxValue = 0.0R
        Me.blblLine_Machine52.KeypadMinValue = 0.0R
        Me.blblLine_Machine52.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine52.KeypadText = Nothing
        Me.blblLine_Machine52.KeypadWidth = 300
        Me.blblLine_Machine52.Location = New System.Drawing.Point(230, 185)
        Me.blblLine_Machine52.Name = "blblLine_Machine52"
        Me.blblLine_Machine52.NumericFormat = Nothing
        Me.blblLine_Machine52.PLCAddressKeypad = ""
        Me.blblLine_Machine52.PLCAddressValue = ""
        Me.blblLine_Machine52.PLCAddressVisible = ""
        Me.blblLine_Machine52.PollRate = 0
        Me.blblLine_Machine52.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine52.TabIndex = 153
        Me.blblLine_Machine52.Tag = ""
        Me.blblLine_Machine52.Text = "0"
        Me.blblLine_Machine52.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine52.Value = "0"
        Me.blblLine_Machine52.ValuePrefix = Nothing
        Me.blblLine_Machine52.ValueScaleFactor = 1.0R
        Me.blblLine_Machine52.ValueSuffix = Nothing
        '
        'blblLine_Machine54
        '
        Me.blblLine_Machine54.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine54.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine54.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine54.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine54.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine54.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine54.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine54.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine54.HighlightKeyCharacter = "!"
        Me.blblLine_Machine54.KeypadAlpahNumeric = False
        Me.blblLine_Machine54.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine54.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine54.KeypadMaxValue = 0.0R
        Me.blblLine_Machine54.KeypadMinValue = 0.0R
        Me.blblLine_Machine54.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine54.KeypadText = Nothing
        Me.blblLine_Machine54.KeypadWidth = 300
        Me.blblLine_Machine54.Location = New System.Drawing.Point(82, 185)
        Me.blblLine_Machine54.Name = "blblLine_Machine54"
        Me.blblLine_Machine54.NumericFormat = Nothing
        Me.blblLine_Machine54.PLCAddressKeypad = ""
        Me.blblLine_Machine54.PLCAddressValue = ""
        Me.blblLine_Machine54.PLCAddressVisible = ""
        Me.blblLine_Machine54.PollRate = 0
        Me.blblLine_Machine54.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine54.TabIndex = 154
        Me.blblLine_Machine54.Tag = ""
        Me.blblLine_Machine54.Text = "0"
        Me.blblLine_Machine54.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine54.Value = "0"
        Me.blblLine_Machine54.ValuePrefix = Nothing
        Me.blblLine_Machine54.ValueScaleFactor = 1.0R
        Me.blblLine_Machine54.ValueSuffix = Nothing
        '
        'blblLine_Machine53
        '
        Me.blblLine_Machine53.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine53.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine53.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine53.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine53.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine53.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine53.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine53.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine53.HighlightKeyCharacter = "!"
        Me.blblLine_Machine53.KeypadAlpahNumeric = False
        Me.blblLine_Machine53.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine53.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine53.KeypadMaxValue = 0.0R
        Me.blblLine_Machine53.KeypadMinValue = 0.0R
        Me.blblLine_Machine53.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine53.KeypadText = Nothing
        Me.blblLine_Machine53.KeypadWidth = 300
        Me.blblLine_Machine53.Location = New System.Drawing.Point(156, 185)
        Me.blblLine_Machine53.Name = "blblLine_Machine53"
        Me.blblLine_Machine53.NumericFormat = Nothing
        Me.blblLine_Machine53.PLCAddressKeypad = ""
        Me.blblLine_Machine53.PLCAddressValue = ""
        Me.blblLine_Machine53.PLCAddressVisible = ""
        Me.blblLine_Machine53.PollRate = 0
        Me.blblLine_Machine53.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine53.TabIndex = 155
        Me.blblLine_Machine53.Tag = ""
        Me.blblLine_Machine53.Text = "0"
        Me.blblLine_Machine53.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine53.Value = "0"
        Me.blblLine_Machine53.ValuePrefix = Nothing
        Me.blblLine_Machine53.ValueScaleFactor = 1.0R
        Me.blblLine_Machine53.ValueSuffix = Nothing
        '
        'blblLine_Machine41
        '
        Me.blblLine_Machine41.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine41.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine41.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine41.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine41.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine41.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine41.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine41.HighlightKeyCharacter = "!"
        Me.blblLine_Machine41.KeypadAlpahNumeric = False
        Me.blblLine_Machine41.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine41.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine41.KeypadMaxValue = 0.0R
        Me.blblLine_Machine41.KeypadMinValue = 0.0R
        Me.blblLine_Machine41.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine41.KeypadText = Nothing
        Me.blblLine_Machine41.KeypadWidth = 300
        Me.blblLine_Machine41.Location = New System.Drawing.Point(304, 155)
        Me.blblLine_Machine41.Name = "blblLine_Machine41"
        Me.blblLine_Machine41.NumericFormat = Nothing
        Me.blblLine_Machine41.PLCAddressKeypad = ""
        Me.blblLine_Machine41.PLCAddressValue = ""
        Me.blblLine_Machine41.PLCAddressVisible = ""
        Me.blblLine_Machine41.PollRate = 0
        Me.blblLine_Machine41.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine41.TabIndex = 146
        Me.blblLine_Machine41.Tag = ""
        Me.blblLine_Machine41.Text = "0"
        Me.blblLine_Machine41.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine41.Value = "0"
        Me.blblLine_Machine41.ValuePrefix = Nothing
        Me.blblLine_Machine41.ValueScaleFactor = 1.0R
        Me.blblLine_Machine41.ValueSuffix = Nothing
        '
        'blblLine_Machine45
        '
        Me.blblLine_Machine45.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine45.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine45.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine45.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine45.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine45.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine45.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine45.HighlightKeyCharacter = "!"
        Me.blblLine_Machine45.KeypadAlpahNumeric = False
        Me.blblLine_Machine45.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine45.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine45.KeypadMaxValue = 0.0R
        Me.blblLine_Machine45.KeypadMinValue = 0.0R
        Me.blblLine_Machine45.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine45.KeypadText = Nothing
        Me.blblLine_Machine45.KeypadWidth = 300
        Me.blblLine_Machine45.Location = New System.Drawing.Point(8, 155)
        Me.blblLine_Machine45.Name = "blblLine_Machine45"
        Me.blblLine_Machine45.NumericFormat = Nothing
        Me.blblLine_Machine45.PLCAddressKeypad = ""
        Me.blblLine_Machine45.PLCAddressValue = ""
        Me.blblLine_Machine45.PLCAddressVisible = ""
        Me.blblLine_Machine45.PollRate = 0
        Me.blblLine_Machine45.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine45.TabIndex = 147
        Me.blblLine_Machine45.Tag = ""
        Me.blblLine_Machine45.Text = "0"
        Me.blblLine_Machine45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine45.Value = "0"
        Me.blblLine_Machine45.ValuePrefix = Nothing
        Me.blblLine_Machine45.ValueScaleFactor = 1.0R
        Me.blblLine_Machine45.ValueSuffix = Nothing
        '
        'blblLine_Machine42
        '
        Me.blblLine_Machine42.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine42.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine42.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine42.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine42.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine42.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine42.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine42.HighlightKeyCharacter = "!"
        Me.blblLine_Machine42.KeypadAlpahNumeric = False
        Me.blblLine_Machine42.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine42.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine42.KeypadMaxValue = 0.0R
        Me.blblLine_Machine42.KeypadMinValue = 0.0R
        Me.blblLine_Machine42.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine42.KeypadText = Nothing
        Me.blblLine_Machine42.KeypadWidth = 300
        Me.blblLine_Machine42.Location = New System.Drawing.Point(230, 155)
        Me.blblLine_Machine42.Name = "blblLine_Machine42"
        Me.blblLine_Machine42.NumericFormat = Nothing
        Me.blblLine_Machine42.PLCAddressKeypad = ""
        Me.blblLine_Machine42.PLCAddressValue = ""
        Me.blblLine_Machine42.PLCAddressVisible = ""
        Me.blblLine_Machine42.PollRate = 0
        Me.blblLine_Machine42.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine42.TabIndex = 148
        Me.blblLine_Machine42.Tag = ""
        Me.blblLine_Machine42.Text = "0"
        Me.blblLine_Machine42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine42.Value = "0"
        Me.blblLine_Machine42.ValuePrefix = Nothing
        Me.blblLine_Machine42.ValueScaleFactor = 1.0R
        Me.blblLine_Machine42.ValueSuffix = Nothing
        '
        'blblLine_Machine44
        '
        Me.blblLine_Machine44.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine44.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine44.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine44.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine44.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine44.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine44.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine44.HighlightKeyCharacter = "!"
        Me.blblLine_Machine44.KeypadAlpahNumeric = False
        Me.blblLine_Machine44.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine44.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine44.KeypadMaxValue = 0.0R
        Me.blblLine_Machine44.KeypadMinValue = 0.0R
        Me.blblLine_Machine44.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine44.KeypadText = Nothing
        Me.blblLine_Machine44.KeypadWidth = 300
        Me.blblLine_Machine44.Location = New System.Drawing.Point(82, 155)
        Me.blblLine_Machine44.Name = "blblLine_Machine44"
        Me.blblLine_Machine44.NumericFormat = Nothing
        Me.blblLine_Machine44.PLCAddressKeypad = ""
        Me.blblLine_Machine44.PLCAddressValue = ""
        Me.blblLine_Machine44.PLCAddressVisible = ""
        Me.blblLine_Machine44.PollRate = 0
        Me.blblLine_Machine44.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine44.TabIndex = 149
        Me.blblLine_Machine44.Tag = ""
        Me.blblLine_Machine44.Text = "0"
        Me.blblLine_Machine44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine44.Value = "0"
        Me.blblLine_Machine44.ValuePrefix = Nothing
        Me.blblLine_Machine44.ValueScaleFactor = 1.0R
        Me.blblLine_Machine44.ValueSuffix = Nothing
        '
        'blblLine_Machine43
        '
        Me.blblLine_Machine43.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine43.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine43.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine43.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine43.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine43.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine43.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine43.HighlightKeyCharacter = "!"
        Me.blblLine_Machine43.KeypadAlpahNumeric = False
        Me.blblLine_Machine43.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine43.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine43.KeypadMaxValue = 0.0R
        Me.blblLine_Machine43.KeypadMinValue = 0.0R
        Me.blblLine_Machine43.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine43.KeypadText = Nothing
        Me.blblLine_Machine43.KeypadWidth = 300
        Me.blblLine_Machine43.Location = New System.Drawing.Point(156, 155)
        Me.blblLine_Machine43.Name = "blblLine_Machine43"
        Me.blblLine_Machine43.NumericFormat = Nothing
        Me.blblLine_Machine43.PLCAddressKeypad = ""
        Me.blblLine_Machine43.PLCAddressValue = ""
        Me.blblLine_Machine43.PLCAddressVisible = ""
        Me.blblLine_Machine43.PollRate = 0
        Me.blblLine_Machine43.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine43.TabIndex = 150
        Me.blblLine_Machine43.Tag = ""
        Me.blblLine_Machine43.Text = "0"
        Me.blblLine_Machine43.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine43.Value = "0"
        Me.blblLine_Machine43.ValuePrefix = Nothing
        Me.blblLine_Machine43.ValueScaleFactor = 1.0R
        Me.blblLine_Machine43.ValueSuffix = Nothing
        '
        'blblLine_Machine31
        '
        Me.blblLine_Machine31.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine31.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine31.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine31.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine31.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine31.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine31.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine31.HighlightKeyCharacter = "!"
        Me.blblLine_Machine31.KeypadAlpahNumeric = False
        Me.blblLine_Machine31.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine31.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine31.KeypadMaxValue = 0.0R
        Me.blblLine_Machine31.KeypadMinValue = 0.0R
        Me.blblLine_Machine31.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine31.KeypadText = Nothing
        Me.blblLine_Machine31.KeypadWidth = 300
        Me.blblLine_Machine31.Location = New System.Drawing.Point(304, 125)
        Me.blblLine_Machine31.Name = "blblLine_Machine31"
        Me.blblLine_Machine31.NumericFormat = Nothing
        Me.blblLine_Machine31.PLCAddressKeypad = ""
        Me.blblLine_Machine31.PLCAddressValue = ""
        Me.blblLine_Machine31.PLCAddressVisible = ""
        Me.blblLine_Machine31.PollRate = 0
        Me.blblLine_Machine31.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine31.TabIndex = 141
        Me.blblLine_Machine31.Tag = ""
        Me.blblLine_Machine31.Text = "0"
        Me.blblLine_Machine31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine31.Value = "0"
        Me.blblLine_Machine31.ValuePrefix = Nothing
        Me.blblLine_Machine31.ValueScaleFactor = 1.0R
        Me.blblLine_Machine31.ValueSuffix = Nothing
        '
        'blblLine_Machine35
        '
        Me.blblLine_Machine35.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine35.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine35.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine35.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine35.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine35.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine35.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine35.HighlightKeyCharacter = "!"
        Me.blblLine_Machine35.KeypadAlpahNumeric = False
        Me.blblLine_Machine35.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine35.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine35.KeypadMaxValue = 0.0R
        Me.blblLine_Machine35.KeypadMinValue = 0.0R
        Me.blblLine_Machine35.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine35.KeypadText = Nothing
        Me.blblLine_Machine35.KeypadWidth = 300
        Me.blblLine_Machine35.Location = New System.Drawing.Point(8, 125)
        Me.blblLine_Machine35.Name = "blblLine_Machine35"
        Me.blblLine_Machine35.NumericFormat = Nothing
        Me.blblLine_Machine35.PLCAddressKeypad = ""
        Me.blblLine_Machine35.PLCAddressValue = ""
        Me.blblLine_Machine35.PLCAddressVisible = ""
        Me.blblLine_Machine35.PollRate = 0
        Me.blblLine_Machine35.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine35.TabIndex = 142
        Me.blblLine_Machine35.Tag = ""
        Me.blblLine_Machine35.Text = "0"
        Me.blblLine_Machine35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine35.Value = "0"
        Me.blblLine_Machine35.ValuePrefix = Nothing
        Me.blblLine_Machine35.ValueScaleFactor = 1.0R
        Me.blblLine_Machine35.ValueSuffix = Nothing
        '
        'blblLine_Machine32
        '
        Me.blblLine_Machine32.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine32.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine32.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine32.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine32.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine32.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine32.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine32.HighlightKeyCharacter = "!"
        Me.blblLine_Machine32.KeypadAlpahNumeric = False
        Me.blblLine_Machine32.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine32.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine32.KeypadMaxValue = 0.0R
        Me.blblLine_Machine32.KeypadMinValue = 0.0R
        Me.blblLine_Machine32.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine32.KeypadText = Nothing
        Me.blblLine_Machine32.KeypadWidth = 300
        Me.blblLine_Machine32.Location = New System.Drawing.Point(230, 125)
        Me.blblLine_Machine32.Name = "blblLine_Machine32"
        Me.blblLine_Machine32.NumericFormat = Nothing
        Me.blblLine_Machine32.PLCAddressKeypad = ""
        Me.blblLine_Machine32.PLCAddressValue = ""
        Me.blblLine_Machine32.PLCAddressVisible = ""
        Me.blblLine_Machine32.PollRate = 0
        Me.blblLine_Machine32.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine32.TabIndex = 143
        Me.blblLine_Machine32.Tag = ""
        Me.blblLine_Machine32.Text = "0"
        Me.blblLine_Machine32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine32.Value = "0"
        Me.blblLine_Machine32.ValuePrefix = Nothing
        Me.blblLine_Machine32.ValueScaleFactor = 1.0R
        Me.blblLine_Machine32.ValueSuffix = Nothing
        '
        'blblLine_Machine34
        '
        Me.blblLine_Machine34.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine34.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine34.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine34.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine34.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine34.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine34.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine34.HighlightKeyCharacter = "!"
        Me.blblLine_Machine34.KeypadAlpahNumeric = False
        Me.blblLine_Machine34.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine34.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine34.KeypadMaxValue = 0.0R
        Me.blblLine_Machine34.KeypadMinValue = 0.0R
        Me.blblLine_Machine34.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine34.KeypadText = Nothing
        Me.blblLine_Machine34.KeypadWidth = 300
        Me.blblLine_Machine34.Location = New System.Drawing.Point(82, 125)
        Me.blblLine_Machine34.Name = "blblLine_Machine34"
        Me.blblLine_Machine34.NumericFormat = Nothing
        Me.blblLine_Machine34.PLCAddressKeypad = ""
        Me.blblLine_Machine34.PLCAddressValue = ""
        Me.blblLine_Machine34.PLCAddressVisible = ""
        Me.blblLine_Machine34.PollRate = 0
        Me.blblLine_Machine34.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine34.TabIndex = 144
        Me.blblLine_Machine34.Tag = ""
        Me.blblLine_Machine34.Text = "0"
        Me.blblLine_Machine34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine34.Value = "0"
        Me.blblLine_Machine34.ValuePrefix = Nothing
        Me.blblLine_Machine34.ValueScaleFactor = 1.0R
        Me.blblLine_Machine34.ValueSuffix = Nothing
        '
        'blblLine_Machine33
        '
        Me.blblLine_Machine33.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine33.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine33.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine33.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine33.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine33.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine33.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine33.HighlightKeyCharacter = "!"
        Me.blblLine_Machine33.KeypadAlpahNumeric = False
        Me.blblLine_Machine33.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine33.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine33.KeypadMaxValue = 0.0R
        Me.blblLine_Machine33.KeypadMinValue = 0.0R
        Me.blblLine_Machine33.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine33.KeypadText = Nothing
        Me.blblLine_Machine33.KeypadWidth = 300
        Me.blblLine_Machine33.Location = New System.Drawing.Point(156, 125)
        Me.blblLine_Machine33.Name = "blblLine_Machine33"
        Me.blblLine_Machine33.NumericFormat = Nothing
        Me.blblLine_Machine33.PLCAddressKeypad = ""
        Me.blblLine_Machine33.PLCAddressValue = ""
        Me.blblLine_Machine33.PLCAddressVisible = ""
        Me.blblLine_Machine33.PollRate = 0
        Me.blblLine_Machine33.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine33.TabIndex = 145
        Me.blblLine_Machine33.Tag = ""
        Me.blblLine_Machine33.Text = "0"
        Me.blblLine_Machine33.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine33.Value = "0"
        Me.blblLine_Machine33.ValuePrefix = Nothing
        Me.blblLine_Machine33.ValueScaleFactor = 1.0R
        Me.blblLine_Machine33.ValueSuffix = Nothing
        '
        'blblLine_Machine21
        '
        Me.blblLine_Machine21.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine21.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine21.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine21.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine21.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine21.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine21.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine21.HighlightKeyCharacter = "!"
        Me.blblLine_Machine21.KeypadAlpahNumeric = False
        Me.blblLine_Machine21.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine21.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine21.KeypadMaxValue = 0.0R
        Me.blblLine_Machine21.KeypadMinValue = 0.0R
        Me.blblLine_Machine21.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine21.KeypadText = Nothing
        Me.blblLine_Machine21.KeypadWidth = 300
        Me.blblLine_Machine21.Location = New System.Drawing.Point(304, 95)
        Me.blblLine_Machine21.Name = "blblLine_Machine21"
        Me.blblLine_Machine21.NumericFormat = Nothing
        Me.blblLine_Machine21.PLCAddressKeypad = ""
        Me.blblLine_Machine21.PLCAddressValue = ""
        Me.blblLine_Machine21.PLCAddressVisible = ""
        Me.blblLine_Machine21.PollRate = 0
        Me.blblLine_Machine21.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine21.TabIndex = 136
        Me.blblLine_Machine21.Tag = ""
        Me.blblLine_Machine21.Text = "0"
        Me.blblLine_Machine21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine21.Value = "0"
        Me.blblLine_Machine21.ValuePrefix = Nothing
        Me.blblLine_Machine21.ValueScaleFactor = 1.0R
        Me.blblLine_Machine21.ValueSuffix = Nothing
        '
        'blblLine_Machine25
        '
        Me.blblLine_Machine25.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine25.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine25.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine25.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine25.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine25.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine25.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine25.HighlightKeyCharacter = "!"
        Me.blblLine_Machine25.KeypadAlpahNumeric = False
        Me.blblLine_Machine25.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine25.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine25.KeypadMaxValue = 0.0R
        Me.blblLine_Machine25.KeypadMinValue = 0.0R
        Me.blblLine_Machine25.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine25.KeypadText = Nothing
        Me.blblLine_Machine25.KeypadWidth = 300
        Me.blblLine_Machine25.Location = New System.Drawing.Point(8, 95)
        Me.blblLine_Machine25.Name = "blblLine_Machine25"
        Me.blblLine_Machine25.NumericFormat = Nothing
        Me.blblLine_Machine25.PLCAddressKeypad = ""
        Me.blblLine_Machine25.PLCAddressValue = ""
        Me.blblLine_Machine25.PLCAddressVisible = ""
        Me.blblLine_Machine25.PollRate = 0
        Me.blblLine_Machine25.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine25.TabIndex = 137
        Me.blblLine_Machine25.Tag = ""
        Me.blblLine_Machine25.Text = "0"
        Me.blblLine_Machine25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine25.Value = "0"
        Me.blblLine_Machine25.ValuePrefix = Nothing
        Me.blblLine_Machine25.ValueScaleFactor = 1.0R
        Me.blblLine_Machine25.ValueSuffix = Nothing
        '
        'blblLine_Machine22
        '
        Me.blblLine_Machine22.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine22.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine22.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine22.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine22.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine22.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine22.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine22.HighlightKeyCharacter = "!"
        Me.blblLine_Machine22.KeypadAlpahNumeric = False
        Me.blblLine_Machine22.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine22.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine22.KeypadMaxValue = 0.0R
        Me.blblLine_Machine22.KeypadMinValue = 0.0R
        Me.blblLine_Machine22.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine22.KeypadText = Nothing
        Me.blblLine_Machine22.KeypadWidth = 300
        Me.blblLine_Machine22.Location = New System.Drawing.Point(230, 95)
        Me.blblLine_Machine22.Name = "blblLine_Machine22"
        Me.blblLine_Machine22.NumericFormat = Nothing
        Me.blblLine_Machine22.PLCAddressKeypad = ""
        Me.blblLine_Machine22.PLCAddressValue = ""
        Me.blblLine_Machine22.PLCAddressVisible = ""
        Me.blblLine_Machine22.PollRate = 0
        Me.blblLine_Machine22.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine22.TabIndex = 138
        Me.blblLine_Machine22.Tag = ""
        Me.blblLine_Machine22.Text = "0"
        Me.blblLine_Machine22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine22.Value = "0"
        Me.blblLine_Machine22.ValuePrefix = Nothing
        Me.blblLine_Machine22.ValueScaleFactor = 1.0R
        Me.blblLine_Machine22.ValueSuffix = Nothing
        '
        'blblLine_Machine24
        '
        Me.blblLine_Machine24.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine24.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine24.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine24.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine24.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine24.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine24.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine24.HighlightKeyCharacter = "!"
        Me.blblLine_Machine24.KeypadAlpahNumeric = False
        Me.blblLine_Machine24.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine24.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine24.KeypadMaxValue = 0.0R
        Me.blblLine_Machine24.KeypadMinValue = 0.0R
        Me.blblLine_Machine24.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine24.KeypadText = Nothing
        Me.blblLine_Machine24.KeypadWidth = 300
        Me.blblLine_Machine24.Location = New System.Drawing.Point(82, 95)
        Me.blblLine_Machine24.Name = "blblLine_Machine24"
        Me.blblLine_Machine24.NumericFormat = Nothing
        Me.blblLine_Machine24.PLCAddressKeypad = ""
        Me.blblLine_Machine24.PLCAddressValue = ""
        Me.blblLine_Machine24.PLCAddressVisible = ""
        Me.blblLine_Machine24.PollRate = 0
        Me.blblLine_Machine24.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine24.TabIndex = 139
        Me.blblLine_Machine24.Tag = ""
        Me.blblLine_Machine24.Text = "0"
        Me.blblLine_Machine24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine24.Value = "0"
        Me.blblLine_Machine24.ValuePrefix = Nothing
        Me.blblLine_Machine24.ValueScaleFactor = 1.0R
        Me.blblLine_Machine24.ValueSuffix = Nothing
        '
        'blblLine_Machine23
        '
        Me.blblLine_Machine23.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine23.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine23.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine23.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine23.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine23.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine23.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine23.HighlightKeyCharacter = "!"
        Me.blblLine_Machine23.KeypadAlpahNumeric = False
        Me.blblLine_Machine23.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine23.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine23.KeypadMaxValue = 0.0R
        Me.blblLine_Machine23.KeypadMinValue = 0.0R
        Me.blblLine_Machine23.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine23.KeypadText = Nothing
        Me.blblLine_Machine23.KeypadWidth = 300
        Me.blblLine_Machine23.Location = New System.Drawing.Point(156, 95)
        Me.blblLine_Machine23.Name = "blblLine_Machine23"
        Me.blblLine_Machine23.NumericFormat = Nothing
        Me.blblLine_Machine23.PLCAddressKeypad = ""
        Me.blblLine_Machine23.PLCAddressValue = ""
        Me.blblLine_Machine23.PLCAddressVisible = ""
        Me.blblLine_Machine23.PollRate = 0
        Me.blblLine_Machine23.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine23.TabIndex = 140
        Me.blblLine_Machine23.Tag = ""
        Me.blblLine_Machine23.Text = "0"
        Me.blblLine_Machine23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine23.Value = "0"
        Me.blblLine_Machine23.ValuePrefix = Nothing
        Me.blblLine_Machine23.ValueScaleFactor = 1.0R
        Me.blblLine_Machine23.ValueSuffix = Nothing
        '
        'blblLine_Machine11
        '
        Me.blblLine_Machine11.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine11.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine11.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine11.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine11.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine11.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine11.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine11.HighlightKeyCharacter = "!"
        Me.blblLine_Machine11.KeypadAlpahNumeric = False
        Me.blblLine_Machine11.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine11.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine11.KeypadMaxValue = 0.0R
        Me.blblLine_Machine11.KeypadMinValue = 0.0R
        Me.blblLine_Machine11.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine11.KeypadText = Nothing
        Me.blblLine_Machine11.KeypadWidth = 300
        Me.blblLine_Machine11.Location = New System.Drawing.Point(304, 65)
        Me.blblLine_Machine11.Name = "blblLine_Machine11"
        Me.blblLine_Machine11.NumericFormat = Nothing
        Me.blblLine_Machine11.PLCAddressKeypad = ""
        Me.blblLine_Machine11.PLCAddressValue = ""
        Me.blblLine_Machine11.PLCAddressVisible = ""
        Me.blblLine_Machine11.PollRate = 0
        Me.blblLine_Machine11.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine11.TabIndex = 125
        Me.blblLine_Machine11.Tag = ""
        Me.blblLine_Machine11.Text = "0"
        Me.blblLine_Machine11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine11.Value = "0"
        Me.blblLine_Machine11.ValuePrefix = Nothing
        Me.blblLine_Machine11.ValueScaleFactor = 1.0R
        Me.blblLine_Machine11.ValueSuffix = Nothing
        '
        'blblLine_Machine15
        '
        Me.blblLine_Machine15.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine15.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine15.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine15.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine15.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine15.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine15.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine15.HighlightKeyCharacter = "!"
        Me.blblLine_Machine15.KeypadAlpahNumeric = False
        Me.blblLine_Machine15.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine15.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine15.KeypadMaxValue = 0.0R
        Me.blblLine_Machine15.KeypadMinValue = 0.0R
        Me.blblLine_Machine15.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine15.KeypadText = Nothing
        Me.blblLine_Machine15.KeypadWidth = 300
        Me.blblLine_Machine15.Location = New System.Drawing.Point(8, 65)
        Me.blblLine_Machine15.Name = "blblLine_Machine15"
        Me.blblLine_Machine15.NumericFormat = Nothing
        Me.blblLine_Machine15.PLCAddressKeypad = ""
        Me.blblLine_Machine15.PLCAddressValue = ""
        Me.blblLine_Machine15.PLCAddressVisible = ""
        Me.blblLine_Machine15.PollRate = 0
        Me.blblLine_Machine15.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine15.TabIndex = 125
        Me.blblLine_Machine15.Tag = ""
        Me.blblLine_Machine15.Text = "0"
        Me.blblLine_Machine15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine15.Value = "0"
        Me.blblLine_Machine15.ValuePrefix = Nothing
        Me.blblLine_Machine15.ValueScaleFactor = 1.0R
        Me.blblLine_Machine15.ValueSuffix = Nothing
        '
        'blblLine_Machine12
        '
        Me.blblLine_Machine12.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine12.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine12.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine12.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine12.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine12.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine12.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine12.HighlightKeyCharacter = "!"
        Me.blblLine_Machine12.KeypadAlpahNumeric = False
        Me.blblLine_Machine12.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine12.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine12.KeypadMaxValue = 0.0R
        Me.blblLine_Machine12.KeypadMinValue = 0.0R
        Me.blblLine_Machine12.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine12.KeypadText = Nothing
        Me.blblLine_Machine12.KeypadWidth = 300
        Me.blblLine_Machine12.Location = New System.Drawing.Point(230, 65)
        Me.blblLine_Machine12.Name = "blblLine_Machine12"
        Me.blblLine_Machine12.NumericFormat = Nothing
        Me.blblLine_Machine12.PLCAddressKeypad = ""
        Me.blblLine_Machine12.PLCAddressValue = ""
        Me.blblLine_Machine12.PLCAddressVisible = ""
        Me.blblLine_Machine12.PollRate = 0
        Me.blblLine_Machine12.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine12.TabIndex = 125
        Me.blblLine_Machine12.Tag = ""
        Me.blblLine_Machine12.Text = "0"
        Me.blblLine_Machine12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine12.Value = "0"
        Me.blblLine_Machine12.ValuePrefix = Nothing
        Me.blblLine_Machine12.ValueScaleFactor = 1.0R
        Me.blblLine_Machine12.ValueSuffix = Nothing
        '
        'blblLine_Machine14
        '
        Me.blblLine_Machine14.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine14.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine14.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine14.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine14.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine14.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine14.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine14.HighlightKeyCharacter = "!"
        Me.blblLine_Machine14.KeypadAlpahNumeric = False
        Me.blblLine_Machine14.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine14.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine14.KeypadMaxValue = 0.0R
        Me.blblLine_Machine14.KeypadMinValue = 0.0R
        Me.blblLine_Machine14.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine14.KeypadText = Nothing
        Me.blblLine_Machine14.KeypadWidth = 300
        Me.blblLine_Machine14.Location = New System.Drawing.Point(82, 65)
        Me.blblLine_Machine14.Name = "blblLine_Machine14"
        Me.blblLine_Machine14.NumericFormat = Nothing
        Me.blblLine_Machine14.PLCAddressKeypad = ""
        Me.blblLine_Machine14.PLCAddressValue = ""
        Me.blblLine_Machine14.PLCAddressVisible = ""
        Me.blblLine_Machine14.PollRate = 0
        Me.blblLine_Machine14.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine14.TabIndex = 125
        Me.blblLine_Machine14.Tag = ""
        Me.blblLine_Machine14.Text = "0"
        Me.blblLine_Machine14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine14.Value = "0"
        Me.blblLine_Machine14.ValuePrefix = Nothing
        Me.blblLine_Machine14.ValueScaleFactor = 1.0R
        Me.blblLine_Machine14.ValueSuffix = Nothing
        '
        'blblLine_Machine13
        '
        Me.blblLine_Machine13.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.blblLine_Machine13.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine13.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine13.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine13.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine13.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine13.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine13.HighlightKeyCharacter = "!"
        Me.blblLine_Machine13.KeypadAlpahNumeric = False
        Me.blblLine_Machine13.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine13.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine13.KeypadMaxValue = 0.0R
        Me.blblLine_Machine13.KeypadMinValue = 0.0R
        Me.blblLine_Machine13.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine13.KeypadText = Nothing
        Me.blblLine_Machine13.KeypadWidth = 300
        Me.blblLine_Machine13.Location = New System.Drawing.Point(156, 65)
        Me.blblLine_Machine13.Name = "blblLine_Machine13"
        Me.blblLine_Machine13.NumericFormat = Nothing
        Me.blblLine_Machine13.PLCAddressKeypad = ""
        Me.blblLine_Machine13.PLCAddressValue = ""
        Me.blblLine_Machine13.PLCAddressVisible = ""
        Me.blblLine_Machine13.PollRate = 0
        Me.blblLine_Machine13.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine13.TabIndex = 125
        Me.blblLine_Machine13.Tag = ""
        Me.blblLine_Machine13.Text = "0"
        Me.blblLine_Machine13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine13.Value = "0"
        Me.blblLine_Machine13.ValuePrefix = Nothing
        Me.blblLine_Machine13.ValueScaleFactor = 1.0R
        Me.blblLine_Machine13.ValueSuffix = Nothing
        '
        'frmLoadBackup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(961, 416)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmLoadBackup"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ShowIcon = False
        Me.Text = "PLC نمایش اطلاعات ذخیره شده در"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ModbusTcpCom1 As AdvancedHMIDrivers.ModbusTcpCom
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnNext As System.Windows.Forms.Button
    Friend WithEvents btnPrevious As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents blblLine_Machine11 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine15 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine12 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine14 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine13 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents lblSiloStatTotal As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents blblLine_Total7 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total6 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total5 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total4 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total3 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Total2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock71 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock75 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock72 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock74 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock73 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock61 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock65 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock62 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock64 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock63 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock51 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock55 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock52 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock54 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock53 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock41 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock45 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock42 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock44 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock43 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock31 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock35 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock32 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock34 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock33 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock21 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock25 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock22 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock24 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock23 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock11 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock15 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock12 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock14 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock13 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine71 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine75 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine72 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine74 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine73 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine61 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine65 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine62 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine64 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine63 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine51 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine55 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine52 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine54 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine53 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine41 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine45 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine42 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine44 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine43 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine31 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine35 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine32 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine34 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine33 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine21 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine25 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine22 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine24 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine23 As AdvancedHMIControls.BasicLabel
End Class
