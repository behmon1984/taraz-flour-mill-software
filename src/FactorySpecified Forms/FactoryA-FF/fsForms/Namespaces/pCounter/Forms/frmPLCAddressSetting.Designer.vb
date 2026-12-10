<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPLCAddressSetting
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
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ntxtSiloCounter_Offset = New System.Windows.Forms.NumericUpDown()
        Me.ntxtTankRTC_Offset = New System.Windows.Forms.NumericUpDown()
        Me.ntxtTankCounter_Offset = New System.Windows.Forms.NumericUpDown()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.ntxtLineRTC_Offset = New System.Windows.Forms.NumericUpDown()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.ntxtPipe_Offset = New System.Windows.Forms.NumericUpDown()
        Me.ntxtTankSilo_Offset = New System.Windows.Forms.NumericUpDown()
        Me.ntxtTank_Offset = New System.Windows.Forms.NumericUpDown()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.mtxtRetentiveEnd = New System.Windows.Forms.MaskedTextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.mtxtRetentiveStart = New System.Windows.Forms.MaskedTextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.ntxtRegistersCount = New System.Windows.Forms.NumericUpDown()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.mtxtRegistersStartAddress = New System.Windows.Forms.MaskedTextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ntxtCoilsCount = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.mtxtCoilsAddress = New System.Windows.Forms.MaskedTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ntxtSiloCount = New System.Windows.Forms.NumericUpDown()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ntxtTankCount = New System.Windows.Forms.NumericUpDown()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ntxtLineCount = New System.Windows.Forms.NumericUpDown()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtMAC = New System.Windows.Forms.TextBox()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.ntxtSiloCounter_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtTankRTC_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtTankCounter_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtLineRTC_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtPipe_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtTankSilo_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtTank_Offset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.ntxtRegistersCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtCoilsCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.ntxtSiloCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtTankCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ntxtLineCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox6
        '
        Me.GroupBox6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox6.Controls.Add(Me.btnOK)
        Me.GroupBox6.Controls.Add(Me.GroupBox2)
        Me.GroupBox6.Controls.Add(Me.GroupBox1)
        Me.GroupBox6.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(575, 474)
        Me.GroupBox6.TabIndex = 4
        Me.GroupBox6.TabStop = False
        '
        'btnOK
        '
        Me.btnOK.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOK.Font = New System.Drawing.Font("B Homa", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnOK.Location = New System.Drawing.Point(250, 422)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(75, 43)
        Me.btnOK.TabIndex = 6
        Me.btnOK.Text = "ثبت"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.GroupBox5)
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(6, 86)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(563, 330)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "تنظیمات "
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ntxtSiloCounter_Offset)
        Me.GroupBox5.Controls.Add(Me.ntxtTankRTC_Offset)
        Me.GroupBox5.Controls.Add(Me.ntxtTankCounter_Offset)
        Me.GroupBox5.Controls.Add(Me.Label15)
        Me.GroupBox5.Controls.Add(Me.ntxtLineRTC_Offset)
        Me.GroupBox5.Controls.Add(Me.Label16)
        Me.GroupBox5.Controls.Add(Me.Label17)
        Me.GroupBox5.Controls.Add(Me.ntxtPipe_Offset)
        Me.GroupBox5.Controls.Add(Me.ntxtTankSilo_Offset)
        Me.GroupBox5.Controls.Add(Me.ntxtTank_Offset)
        Me.GroupBox5.Controls.Add(Me.Label10)
        Me.GroupBox5.Controls.Add(Me.Label11)
        Me.GroupBox5.Controls.Add(Me.Label12)
        Me.GroupBox5.Controls.Add(Me.Label13)
        Me.GroupBox5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(9, 30)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(259, 294)
        Me.GroupBox5.TabIndex = 2
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = " آفست ها "
        '
        'ntxtSiloCounter_Offset
        '
        Me.ntxtSiloCounter_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtSiloCounter_Offset.Location = New System.Drawing.Point(6, 263)
        Me.ntxtSiloCounter_Offset.Name = "ntxtSiloCounter_Offset"
        Me.ntxtSiloCounter_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtSiloCounter_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtSiloCounter_Offset.TabIndex = 6
        Me.ntxtSiloCounter_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ntxtTankRTC_Offset
        '
        Me.ntxtTankRTC_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtTankRTC_Offset.Location = New System.Drawing.Point(6, 223)
        Me.ntxtTankRTC_Offset.Name = "ntxtTankRTC_Offset"
        Me.ntxtTankRTC_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtTankRTC_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtTankRTC_Offset.TabIndex = 5
        Me.ntxtTankRTC_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ntxtTankCounter_Offset
        '
        Me.ntxtTankCounter_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtTankCounter_Offset.Location = New System.Drawing.Point(6, 143)
        Me.ntxtTankCounter_Offset.Name = "ntxtTankCounter_Offset"
        Me.ntxtTankCounter_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtTankCounter_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtTankCounter_Offset.TabIndex = 3
        Me.ntxtTankCounter_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label15.Location = New System.Drawing.Point(121, 267)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(127, 13)
        Me.Label15.TabIndex = 16
        Me.Label15.Text = "آفست شمارنده سیلو ها :"
        '
        'ntxtLineRTC_Offset
        '
        Me.ntxtLineRTC_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtLineRTC_Offset.Location = New System.Drawing.Point(6, 183)
        Me.ntxtLineRTC_Offset.Name = "ntxtLineRTC_Offset"
        Me.ntxtLineRTC_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtLineRTC_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtLineRTC_Offset.TabIndex = 4
        Me.ntxtLineRTC_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label16.Location = New System.Drawing.Point(83, 227)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(165, 13)
        Me.Label16.TabIndex = 14
        Me.Label16.Text = "آفست ساعت مخازن کیسه گیری :"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label17.Location = New System.Drawing.Point(140, 187)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(108, 13)
        Me.Label17.TabIndex = 13
        Me.Label17.Text = "آفست ساعت خطوط :"
        '
        'ntxtPipe_Offset
        '
        Me.ntxtPipe_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtPipe_Offset.Location = New System.Drawing.Point(6, 63)
        Me.ntxtPipe_Offset.Name = "ntxtPipe_Offset"
        Me.ntxtPipe_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtPipe_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtPipe_Offset.TabIndex = 1
        Me.ntxtPipe_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ntxtTankSilo_Offset
        '
        Me.ntxtTankSilo_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtTankSilo_Offset.Location = New System.Drawing.Point(6, 23)
        Me.ntxtTankSilo_Offset.Name = "ntxtTankSilo_Offset"
        Me.ntxtTankSilo_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtTankSilo_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtTankSilo_Offset.TabIndex = 0
        Me.ntxtTankSilo_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ntxtTank_Offset
        '
        Me.ntxtTank_Offset.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtTank_Offset.Location = New System.Drawing.Point(6, 103)
        Me.ntxtTank_Offset.Name = "ntxtTank_Offset"
        Me.ntxtTank_Offset.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtTank_Offset.Size = New System.Drawing.Size(44, 21)
        Me.ntxtTank_Offset.TabIndex = 2
        Me.ntxtTank_Offset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label10.Location = New System.Drawing.Point(75, 147)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(173, 13)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "آفست شمارنده مخازن کیسه گیری :"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label11.Location = New System.Drawing.Point(117, 107)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(131, 13)
        Me.Label11.TabIndex = 7
        Me.Label11.Text = "آفست مخازن کیسه گیری :"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label12.Location = New System.Drawing.Point(87, 67)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(161, 13)
        Me.Label12.TabIndex = 2
        Me.Label12.Text = "آفست انتخاب مخزن کیسه گیری :"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label13.Location = New System.Drawing.Point(69, 27)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(179, 13)
        Me.Label13.TabIndex = 0
        Me.Label13.Text = "آفست سیلوهای مخازن کیسه گیری :"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.mtxtRetentiveEnd)
        Me.GroupBox4.Controls.Add(Me.Label18)
        Me.GroupBox4.Controls.Add(Me.mtxtRetentiveStart)
        Me.GroupBox4.Controls.Add(Me.Label19)
        Me.GroupBox4.Controls.Add(Me.ntxtRegistersCount)
        Me.GroupBox4.Controls.Add(Me.Label8)
        Me.GroupBox4.Controls.Add(Me.mtxtRegistersStartAddress)
        Me.GroupBox4.Controls.Add(Me.Label9)
        Me.GroupBox4.Controls.Add(Me.ntxtCoilsCount)
        Me.GroupBox4.Controls.Add(Me.Label7)
        Me.GroupBox4.Controls.Add(Me.mtxtCoilsAddress)
        Me.GroupBox4.Controls.Add(Me.Label6)
        Me.GroupBox4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(293, 141)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(259, 183)
        Me.GroupBox4.TabIndex = 1
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = " آدرس رجیسترها "
        '
        'mtxtRetentiveEnd
        '
        Me.mtxtRetentiveEnd.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.mtxtRetentiveEnd.Location = New System.Drawing.Point(6, 156)
        Me.mtxtRetentiveEnd.Mask = "00000"
        Me.mtxtRetentiveEnd.Name = "mtxtRetentiveEnd"
        Me.mtxtRetentiveEnd.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.mtxtRetentiveEnd.Size = New System.Drawing.Size(73, 21)
        Me.mtxtRetentiveEnd.TabIndex = 5
        Me.mtxtRetentiveEnd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label18.Location = New System.Drawing.Point(123, 160)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(123, 13)
        Me.Label18.TabIndex = 13
        Me.Label18.Text = "آدرس پایان حافظه اصلی :"
        '
        'mtxtRetentiveStart
        '
        Me.mtxtRetentiveStart.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.mtxtRetentiveStart.Location = New System.Drawing.Point(6, 131)
        Me.mtxtRetentiveStart.Mask = "00000"
        Me.mtxtRetentiveStart.Name = "mtxtRetentiveStart"
        Me.mtxtRetentiveStart.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.mtxtRetentiveStart.Size = New System.Drawing.Size(73, 21)
        Me.mtxtRetentiveStart.TabIndex = 4
        Me.mtxtRetentiveStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label19.Location = New System.Drawing.Point(114, 135)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(132, 13)
        Me.Label19.TabIndex = 11
        Me.Label19.Text = "آدرس شروع حافظه اصلی :"
        '
        'ntxtRegistersCount
        '
        Me.ntxtRegistersCount.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtRegistersCount.Location = New System.Drawing.Point(6, 101)
        Me.ntxtRegistersCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ntxtRegistersCount.Name = "ntxtRegistersCount"
        Me.ntxtRegistersCount.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtRegistersCount.Size = New System.Drawing.Size(44, 21)
        Me.ntxtRegistersCount.TabIndex = 3
        Me.ntxtRegistersCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ntxtRegistersCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label8.Location = New System.Drawing.Point(159, 105)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 13)
        Me.Label8.TabIndex = 9
        Me.Label8.Text = "تعداد رجیسترها :"
        '
        'mtxtRegistersStartAddress
        '
        Me.mtxtRegistersStartAddress.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.mtxtRegistersStartAddress.Location = New System.Drawing.Point(6, 76)
        Me.mtxtRegistersStartAddress.Mask = "00000"
        Me.mtxtRegistersStartAddress.Name = "mtxtRegistersStartAddress"
        Me.mtxtRegistersStartAddress.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.mtxtRegistersStartAddress.Size = New System.Drawing.Size(73, 21)
        Me.mtxtRegistersStartAddress.TabIndex = 2
        Me.mtxtRegistersStartAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label9.Location = New System.Drawing.Point(126, 80)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(120, 13)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "آدرس شروع رجیسترها :"
        '
        'ntxtCoilsCount
        '
        Me.ntxtCoilsCount.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtCoilsCount.Location = New System.Drawing.Point(6, 44)
        Me.ntxtCoilsCount.Name = "ntxtCoilsCount"
        Me.ntxtCoilsCount.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtCoilsCount.Size = New System.Drawing.Size(44, 21)
        Me.ntxtCoilsCount.TabIndex = 1
        Me.ntxtCoilsCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label7.Location = New System.Drawing.Point(161, 48)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(85, 13)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "تعداد کنتاکت ها :"
        '
        'mtxtCoilsAddress
        '
        Me.mtxtCoilsAddress.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.mtxtCoilsAddress.Location = New System.Drawing.Point(6, 19)
        Me.mtxtCoilsAddress.Mask = "00000"
        Me.mtxtCoilsAddress.Name = "mtxtCoilsAddress"
        Me.mtxtCoilsAddress.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.mtxtCoilsAddress.Size = New System.Drawing.Size(73, 21)
        Me.mtxtCoilsAddress.TabIndex = 0
        Me.mtxtCoilsAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label6.Location = New System.Drawing.Point(159, 23)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 13)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "آدرس کنتاکت ها :"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.ntxtSiloCount)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.ntxtTankCount)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.ntxtLineCount)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(293, 30)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(259, 105)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = " تعداد تجهیزات "
        '
        'ntxtSiloCount
        '
        Me.ntxtSiloCount.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtSiloCount.Location = New System.Drawing.Point(6, 72)
        Me.ntxtSiloCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ntxtSiloCount.Name = "ntxtSiloCount"
        Me.ntxtSiloCount.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtSiloCount.Size = New System.Drawing.Size(44, 21)
        Me.ntxtSiloCount.TabIndex = 2
        Me.ntxtSiloCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ntxtSiloCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label5.Location = New System.Drawing.Point(171, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "تعداد سیلوها :"
        '
        'ntxtTankCount
        '
        Me.ntxtTankCount.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtTankCount.Location = New System.Drawing.Point(6, 47)
        Me.ntxtTankCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ntxtTankCount.Name = "ntxtTankCount"
        Me.ntxtTankCount.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtTankCount.Size = New System.Drawing.Size(44, 21)
        Me.ntxtTankCount.TabIndex = 1
        Me.ntxtTankCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ntxtTankCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(147, 51)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 13)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "تعداد مخزن هر خط :"
        '
        'ntxtLineCount
        '
        Me.ntxtLineCount.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.ntxtLineCount.Location = New System.Drawing.Point(6, 22)
        Me.ntxtLineCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ntxtLineCount.Name = "ntxtLineCount"
        Me.ntxtLineCount.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ntxtLineCount.Size = New System.Drawing.Size(44, 21)
        Me.ntxtLineCount.TabIndex = 0
        Me.ntxtLineCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ntxtLineCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(122, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(124, 13)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "تعداد خطوط کیسه گیری :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtMAC)
        Me.GroupBox1.Controls.Add(Me.txtIP)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(6, 20)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(563, 60)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = " اطلاعات شبکه "
        '
        'txtMAC
        '
        Me.txtMAC.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtMAC.Location = New System.Drawing.Point(286, 24)
        Me.txtMAC.Name = "txtMAC"
        Me.txtMAC.ReadOnly = True
        Me.txtMAC.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtMAC.Size = New System.Drawing.Size(130, 21)
        Me.txtMAC.TabIndex = 0
        Me.txtMAC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtIP
        '
        Me.txtIP.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtIP.Location = New System.Drawing.Point(11, 24)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.ReadOnly = True
        Me.txtIP.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtIP.Size = New System.Drawing.Size(130, 21)
        Me.txtIP.TabIndex = 1
        Me.txtIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(147, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "آدرس شبکه (IP) :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label1.Location = New System.Drawing.Point(422, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(126, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "آدرس سخت افزار (MAC) :"
        '
        'frmPLCAddressSetting
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(599, 498)
        Me.Controls.Add(Me.GroupBox6)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "frmPLCAddressSetting"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ShowIcon = False
        Me.Text = "PLC تنظیمات"
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.ntxtSiloCounter_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtTankRTC_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtTankCounter_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtLineRTC_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtPipe_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtTankSilo_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtTank_Offset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.ntxtRegistersCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtCoilsCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.ntxtSiloCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtTankCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ntxtLineCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents btnOK As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents ntxtSiloCounter_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents ntxtTankRTC_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents ntxtTankCounter_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents ntxtLineRTC_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents ntxtPipe_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents ntxtTankSilo_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents ntxtTank_Offset As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents mtxtRetentiveEnd As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents mtxtRetentiveStart As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents ntxtRegistersCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents mtxtRegistersStartAddress As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ntxtCoilsCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents mtxtCoilsAddress As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents ntxtSiloCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ntxtTankCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ntxtLineCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtMAC As System.Windows.Forms.TextBox
    Friend WithEvents txtIP As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
