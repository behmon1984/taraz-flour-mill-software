<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSchematic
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSchematic))
        Me.ModbusTcpCom1 = New AdvancedHMIDrivers.ModbusTcpCom(Me.components)
        Me.tmrPing = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.tsStock = New DevExpress.XtraEditors.ToggleSwitch()
        Me.tsMachine = New DevExpress.XtraEditors.ToggleSwitch()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.blblStockSensor = New AdvancedHMIControls.BasicLabel()
        Me.blblLadingSensor = New AdvancedHMIControls.BasicLabel()
        Me.blblSilo_Machine1 = New TLabel.TLabel()
        Me.blblSilo_Machine2 = New TLabel.TLabel()
        Me.blblSilo_Machine3 = New TLabel.TLabel()
        Me.blblSilo_Machine4 = New TLabel.TLabel()
        Me.blblSilo_Machine5 = New TLabel.TLabel()
        Me.blblSilo_Stock1 = New TLabel.TLabel()
        Me.blblSilo_Stock2 = New TLabel.TLabel()
        Me.blblSilo_Stock3 = New TLabel.TLabel()
        Me.blblSilo_Stock4 = New TLabel.TLabel()
        Me.blblSilo_Stock5 = New TLabel.TLabel()
        Me.lblSilo1 = New TLabel.TLabel()
        Me.lblSilo2 = New TLabel.TLabel()
        Me.lblSilo3 = New TLabel.TLabel()
        Me.lblSilo4 = New TLabel.TLabel()
        Me.lblSilo5 = New TLabel.TLabel()
        Me.giL1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL1Stock1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL1Stock2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL1Machine1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL1Machine2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL2Stock1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL2Stock2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giL2Stock3 = New AdvancedHMIControls.GraphicIndicator()
        Me.giTopValve1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giTopValve2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giReversePath5 = New AdvancedHMIControls.GraphicIndicator()
        Me.giReversePath4 = New AdvancedHMIControls.GraphicIndicator()
        Me.giReversePath3 = New AdvancedHMIControls.GraphicIndicator()
        Me.giReversePath2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giMachine = New AdvancedHMIControls.GraphicIndicator()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.blblSum_Machine1 = New AdvancedHMIControls.BasicLabel()
        Me.blblSum_Stock1 = New AdvancedHMIControls.BasicLabel()
        Me.blblSum_Machine2 = New AdvancedHMIControls.BasicLabel()
        Me.blblSum_Stock2 = New AdvancedHMIControls.BasicLabel()
        Me.cmbSilos1 = New System.Windows.Forms.ComboBox()
        Me.VSilosProductsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DsSAMAX = New FactoryA_FF.dsSAMAX()
        Me.cmbSilos2 = New System.Windows.Forms.ComboBox()
        Me.chkAutomaticChangeSilos = New System.Windows.Forms.CheckBox()
        Me.giOutputDoor_Line1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giOutputDoor_Line2 = New AdvancedHMIControls.GraphicIndicator()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.blblLine_Machine1 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Machine2 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock1 = New AdvancedHMIControls.BasicLabel()
        Me.blblLine_Stock2 = New AdvancedHMIControls.BasicLabel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.giBottomValve1 = New AdvancedHMIControls.GraphicIndicator()
        Me.giBottomValve2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giBottomValve3 = New AdvancedHMIControls.GraphicIndicator()
        Me.giBottomValve4 = New AdvancedHMIControls.GraphicIndicator()
        Me.giBottomValve5 = New AdvancedHMIControls.GraphicIndicator()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.giFiller2 = New AdvancedHMIControls.GraphicIndicator()
        Me.giFiller1 = New AdvancedHMIControls.GraphicIndicator()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.VSilosProductsTableAdapter = New FactoryA_FF.dsSAMAXTableAdapters.vSilosProductsTableAdapter()
        Me.blblStartPacking = New AdvancedHMIControls.BasicLabel()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.tsStock.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tsMachine.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VSilosProductsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        'tmrPing
        '
        Me.tmrPing.Interval = 5000
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.blblStartPacking)
        Me.GroupBox1.Controls.Add(Me.tsStock)
        Me.GroupBox1.Controls.Add(Me.tsMachine)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.blblStockSensor)
        Me.GroupBox1.Controls.Add(Me.blblLadingSensor)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Machine1)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Machine2)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Machine3)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Machine4)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Machine5)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Stock1)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Stock2)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Stock3)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Stock4)
        Me.GroupBox1.Controls.Add(Me.blblSilo_Stock5)
        Me.GroupBox1.Controls.Add(Me.lblSilo1)
        Me.GroupBox1.Controls.Add(Me.lblSilo2)
        Me.GroupBox1.Controls.Add(Me.lblSilo3)
        Me.GroupBox1.Controls.Add(Me.lblSilo4)
        Me.GroupBox1.Controls.Add(Me.lblSilo5)
        Me.GroupBox1.Controls.Add(Me.giL1)
        Me.GroupBox1.Controls.Add(Me.giL1Stock1)
        Me.GroupBox1.Controls.Add(Me.giL1Stock2)
        Me.GroupBox1.Controls.Add(Me.giL1Machine1)
        Me.GroupBox1.Controls.Add(Me.giL1Machine2)
        Me.GroupBox1.Controls.Add(Me.giL2Stock1)
        Me.GroupBox1.Controls.Add(Me.giL2Stock2)
        Me.GroupBox1.Controls.Add(Me.giL2Stock3)
        Me.GroupBox1.Controls.Add(Me.giTopValve1)
        Me.GroupBox1.Controls.Add(Me.giTopValve2)
        Me.GroupBox1.Controls.Add(Me.giReversePath5)
        Me.GroupBox1.Controls.Add(Me.giReversePath4)
        Me.GroupBox1.Controls.Add(Me.giReversePath3)
        Me.GroupBox1.Controls.Add(Me.giReversePath2)
        Me.GroupBox1.Controls.Add(Me.giMachine)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.blblSum_Machine1)
        Me.GroupBox1.Controls.Add(Me.blblSum_Stock1)
        Me.GroupBox1.Controls.Add(Me.blblSum_Machine2)
        Me.GroupBox1.Controls.Add(Me.blblSum_Stock2)
        Me.GroupBox1.Controls.Add(Me.cmbSilos1)
        Me.GroupBox1.Controls.Add(Me.cmbSilos2)
        Me.GroupBox1.Controls.Add(Me.chkAutomaticChangeSilos)
        Me.GroupBox1.Controls.Add(Me.giOutputDoor_Line1)
        Me.GroupBox1.Controls.Add(Me.giOutputDoor_Line2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.blblLine_Machine1)
        Me.GroupBox1.Controls.Add(Me.blblLine_Machine2)
        Me.GroupBox1.Controls.Add(Me.blblLine_Stock1)
        Me.GroupBox1.Controls.Add(Me.blblLine_Stock2)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.giBottomValve1)
        Me.GroupBox1.Controls.Add(Me.giBottomValve2)
        Me.GroupBox1.Controls.Add(Me.giBottomValve3)
        Me.GroupBox1.Controls.Add(Me.giBottomValve4)
        Me.GroupBox1.Controls.Add(Me.giBottomValve5)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.giFiller2)
        Me.GroupBox1.Controls.Add(Me.giFiller1)
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(5, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(955, 720)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'tsStock
        '
        Me.tsStock.Location = New System.Drawing.Point(311, 671)
        Me.tsStock.Name = "tsStock"
        Me.tsStock.Properties.Appearance.Options.UseTextOptions = True
        Me.tsStock.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsStock.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsStock.Properties.OffText = "مقدار واقعی"
        Me.tsStock.Properties.OnText = "مقدار بارگیری"
        Me.tsStock.Size = New System.Drawing.Size(142, 24)
        Me.tsStock.TabIndex = 5
        '
        'tsMachine
        '
        Me.tsMachine.Location = New System.Drawing.Point(551, 671)
        Me.tsMachine.Name = "tsMachine"
        Me.tsMachine.Properties.Appearance.Options.UseTextOptions = True
        Me.tsMachine.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsMachine.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.tsMachine.Properties.OffText = "مقدار واقعی"
        Me.tsMachine.Properties.OnText = "مقدار بارگیری"
        Me.tsMachine.Size = New System.Drawing.Size(142, 24)
        Me.tsMachine.TabIndex = 4
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label16.Location = New System.Drawing.Point(624, 645)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(23, 18)
        Me.Label16.TabIndex = 252
        Me.Label16.Text = "←"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label15.Location = New System.Drawing.Point(385, 645)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(23, 18)
        Me.Label15.TabIndex = 251
        Me.Label15.Text = "←"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.SystemColors.Control
        Me.Label12.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label12.Location = New System.Drawing.Point(640, 641)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(71, 26)
        Me.Label12.TabIndex = 250
        Me.Label12.Text = "سُرسُره آرد"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.SystemColors.Control
        Me.Label11.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label11.Location = New System.Drawing.Point(402, 641)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(92, 26)
        Me.Label11.TabIndex = 249
        Me.Label11.Text = "سُرسُره سبوس"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.Control
        Me.Label5.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label5.Location = New System.Drawing.Point(82, 641)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(201, 26)
        Me.Label5.TabIndex = 248
        Me.Label5.Text = "جمع کل شمارنده های نظارتی"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'blblStockSensor
        '
        Me.blblStockSensor.BackColor = System.Drawing.SystemColors.Control
        Me.blblStockSensor.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblStockSensor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblStockSensor.CommComponent = Me.ModbusTcpCom1
        Me.blblStockSensor.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblStockSensor.ForeColor = System.Drawing.Color.Black
        Me.blblStockSensor.HighlightColor = System.Drawing.Color.Red
        Me.blblStockSensor.HighlightKeyCharacter = "!"
        Me.blblStockSensor.KeypadAlpahNumeric = False
        Me.blblStockSensor.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblStockSensor.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblStockSensor.KeypadMaxValue = 0.0R
        Me.blblStockSensor.KeypadMinValue = 0.0R
        Me.blblStockSensor.KeypadScaleFactor = 1.0R
        Me.blblStockSensor.KeypadText = Nothing
        Me.blblStockSensor.KeypadWidth = 300
        Me.blblStockSensor.Location = New System.Drawing.Point(309, 639)
        Me.blblStockSensor.Name = "blblStockSensor"
        Me.blblStockSensor.NumericFormat = Nothing
        Me.blblStockSensor.PLCAddressKeypad = ""
        Me.blblStockSensor.PLCAddressValue = ""
        Me.blblStockSensor.PLCAddressVisible = ""
        Me.blblStockSensor.PollRate = 0
        Me.blblStockSensor.Size = New System.Drawing.Size(75, 31)
        Me.blblStockSensor.TabIndex = 247
        Me.blblStockSensor.Tag = ""
        Me.blblStockSensor.Text = "0"
        Me.blblStockSensor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblStockSensor.Value = "0"
        Me.blblStockSensor.ValuePrefix = Nothing
        Me.blblStockSensor.ValueScaleFactor = 1.0R
        Me.blblStockSensor.ValueSuffix = Nothing
        '
        'blblLadingSensor
        '
        Me.blblLadingSensor.BackColor = System.Drawing.SystemColors.Control
        Me.blblLadingSensor.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLadingSensor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLadingSensor.CommComponent = Me.ModbusTcpCom1
        Me.blblLadingSensor.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLadingSensor.ForeColor = System.Drawing.Color.Black
        Me.blblLadingSensor.HighlightColor = System.Drawing.Color.Red
        Me.blblLadingSensor.HighlightKeyCharacter = "!"
        Me.blblLadingSensor.KeypadAlpahNumeric = False
        Me.blblLadingSensor.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLadingSensor.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLadingSensor.KeypadMaxValue = 0.0R
        Me.blblLadingSensor.KeypadMinValue = 0.0R
        Me.blblLadingSensor.KeypadScaleFactor = 1.0R
        Me.blblLadingSensor.KeypadText = Nothing
        Me.blblLadingSensor.KeypadWidth = 300
        Me.blblLadingSensor.Location = New System.Drawing.Point(548, 639)
        Me.blblLadingSensor.Name = "blblLadingSensor"
        Me.blblLadingSensor.NumericFormat = Nothing
        Me.blblLadingSensor.PLCAddressKeypad = ""
        Me.blblLadingSensor.PLCAddressValue = ""
        Me.blblLadingSensor.PLCAddressVisible = ""
        Me.blblLadingSensor.PollRate = 0
        Me.blblLadingSensor.Size = New System.Drawing.Size(75, 31)
        Me.blblLadingSensor.TabIndex = 245
        Me.blblLadingSensor.Tag = ""
        Me.blblLadingSensor.Text = "0"
        Me.blblLadingSensor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLadingSensor.Value = "0"
        Me.blblLadingSensor.ValuePrefix = Nothing
        Me.blblLadingSensor.ValueScaleFactor = 1.0R
        Me.blblLadingSensor.ValueSuffix = Nothing
        '
        'blblSilo_Machine1
        '
        Me.blblSilo_Machine1.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Machine1.LabelText = "0"
        Me.blblSilo_Machine1.Location = New System.Drawing.Point(53, 362)
        Me.blblSilo_Machine1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Machine1.Name = "blblSilo_Machine1"
        Me.blblSilo_Machine1.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Machine1.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Machine1.TabIndex = 244
        Me.blblSilo_Machine1.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Machine2
        '
        Me.blblSilo_Machine2.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Machine2.LabelText = "0"
        Me.blblSilo_Machine2.Location = New System.Drawing.Point(101, 362)
        Me.blblSilo_Machine2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Machine2.Name = "blblSilo_Machine2"
        Me.blblSilo_Machine2.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Machine2.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Machine2.TabIndex = 243
        Me.blblSilo_Machine2.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Machine3
        '
        Me.blblSilo_Machine3.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Machine3.LabelText = "0"
        Me.blblSilo_Machine3.Location = New System.Drawing.Point(149, 362)
        Me.blblSilo_Machine3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Machine3.Name = "blblSilo_Machine3"
        Me.blblSilo_Machine3.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Machine3.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Machine3.TabIndex = 242
        Me.blblSilo_Machine3.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Machine4
        '
        Me.blblSilo_Machine4.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Machine4.LabelText = "0"
        Me.blblSilo_Machine4.Location = New System.Drawing.Point(197, 362)
        Me.blblSilo_Machine4.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Machine4.Name = "blblSilo_Machine4"
        Me.blblSilo_Machine4.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Machine4.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Machine4.TabIndex = 241
        Me.blblSilo_Machine4.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Machine5
        '
        Me.blblSilo_Machine5.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Machine5.LabelText = "0"
        Me.blblSilo_Machine5.Location = New System.Drawing.Point(245, 362)
        Me.blblSilo_Machine5.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Machine5.Name = "blblSilo_Machine5"
        Me.blblSilo_Machine5.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Machine5.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Machine5.TabIndex = 240
        Me.blblSilo_Machine5.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Stock1
        '
        Me.blblSilo_Stock1.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Stock1.LabelText = "0"
        Me.blblSilo_Stock1.Location = New System.Drawing.Point(53, 393)
        Me.blblSilo_Stock1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Stock1.Name = "blblSilo_Stock1"
        Me.blblSilo_Stock1.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Stock1.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Stock1.TabIndex = 239
        Me.blblSilo_Stock1.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Stock2
        '
        Me.blblSilo_Stock2.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Stock2.LabelText = "0"
        Me.blblSilo_Stock2.Location = New System.Drawing.Point(101, 393)
        Me.blblSilo_Stock2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Stock2.Name = "blblSilo_Stock2"
        Me.blblSilo_Stock2.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Stock2.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Stock2.TabIndex = 238
        Me.blblSilo_Stock2.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Stock3
        '
        Me.blblSilo_Stock3.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Stock3.LabelText = "0"
        Me.blblSilo_Stock3.Location = New System.Drawing.Point(149, 393)
        Me.blblSilo_Stock3.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Stock3.Name = "blblSilo_Stock3"
        Me.blblSilo_Stock3.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Stock3.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Stock3.TabIndex = 237
        Me.blblSilo_Stock3.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Stock4
        '
        Me.blblSilo_Stock4.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Stock4.LabelText = "0"
        Me.blblSilo_Stock4.Location = New System.Drawing.Point(197, 393)
        Me.blblSilo_Stock4.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.blblSilo_Stock4.Name = "blblSilo_Stock4"
        Me.blblSilo_Stock4.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Stock4.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Stock4.TabIndex = 236
        Me.blblSilo_Stock4.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'blblSilo_Stock5
        '
        Me.blblSilo_Stock5.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.blblSilo_Stock5.LabelText = "0"
        Me.blblSilo_Stock5.Location = New System.Drawing.Point(245, 393)
        Me.blblSilo_Stock5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.blblSilo_Stock5.Name = "blblSilo_Stock5"
        Me.blblSilo_Stock5.Size = New System.Drawing.Size(42, 31)
        Me.blblSilo_Stock5.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.blblSilo_Stock5.TabIndex = 235
        Me.blblSilo_Stock5.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSilo1
        '
        Me.lblSilo1.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSilo1.LabelText = "1"
        Me.lblSilo1.Location = New System.Drawing.Point(53, 235)
        Me.lblSilo1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lblSilo1.Name = "lblSilo1"
        Me.lblSilo1.Size = New System.Drawing.Size(42, 89)
        Me.lblSilo1.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.lblSilo1.TabIndex = 234
        Me.lblSilo1.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSilo2
        '
        Me.lblSilo2.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSilo2.LabelText = "2"
        Me.lblSilo2.Location = New System.Drawing.Point(101, 235)
        Me.lblSilo2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lblSilo2.Name = "lblSilo2"
        Me.lblSilo2.Size = New System.Drawing.Size(42, 89)
        Me.lblSilo2.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.lblSilo2.TabIndex = 233
        Me.lblSilo2.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSilo3
        '
        Me.lblSilo3.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSilo3.LabelText = "3"
        Me.lblSilo3.Location = New System.Drawing.Point(149, 235)
        Me.lblSilo3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lblSilo3.Name = "lblSilo3"
        Me.lblSilo3.Size = New System.Drawing.Size(42, 89)
        Me.lblSilo3.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.lblSilo3.TabIndex = 232
        Me.lblSilo3.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSilo4
        '
        Me.lblSilo4.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSilo4.LabelText = "4"
        Me.lblSilo4.Location = New System.Drawing.Point(197, 235)
        Me.lblSilo4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lblSilo4.Name = "lblSilo4"
        Me.lblSilo4.Size = New System.Drawing.Size(42, 89)
        Me.lblSilo4.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.lblSilo4.TabIndex = 231
        Me.lblSilo4.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'lblSilo5
        '
        Me.lblSilo5.Font = New System.Drawing.Font("B Titr", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSilo5.LabelText = "5"
        Me.lblSilo5.Location = New System.Drawing.Point(245, 235)
        Me.lblSilo5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lblSilo5.Name = "lblSilo5"
        Me.lblSilo5.Size = New System.Drawing.Size(42, 89)
        Me.lblSilo5.StringDirection = System.Drawing.StringFormatFlags.DirectionRightToLeft
        Me.lblSilo5.TabIndex = 0
        Me.lblSilo5.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'giL1
        '
        Me.giL1.CommComponent = Me.ModbusTcpCom1
        Me.giL1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL1.GraphicAllOff = Nothing
        Me.giL1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowDown
        Me.giL1.GraphicSelect2 = Nothing
        Me.giL1.Location = New System.Drawing.Point(561, 430)
        Me.giL1.Name = "giL1"
        Me.giL1.NumericFormat = Nothing
        Me.giL1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL1.PLCAddressClick = ""
        Me.giL1.PLCAddressText2 = ""
        Me.giL1.PLCAddressValueSelect1 = ""
        Me.giL1.PLCAddressValueSelect2 = ""
        Me.giL1.PLCAddressVisible = ""
        Me.giL1.Size = New System.Drawing.Size(7, 7)
        Me.giL1.TabIndex = 227
        Me.giL1.Tag = ""
        Me.giL1.Text2 = ""
        Me.giL1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL1.ValueSelect1 = False
        Me.giL1.ValueSelect2 = False
        '
        'giL1Stock1
        '
        Me.giL1Stock1.CommComponent = Me.ModbusTcpCom1
        Me.giL1Stock1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL1Stock1.GraphicAllOff = Nothing
        Me.giL1Stock1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowLeft
        Me.giL1Stock1.GraphicSelect2 = Nothing
        Me.giL1Stock1.Location = New System.Drawing.Point(508, 492)
        Me.giL1Stock1.Name = "giL1Stock1"
        Me.giL1Stock1.NumericFormat = Nothing
        Me.giL1Stock1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL1Stock1.PLCAddressClick = ""
        Me.giL1Stock1.PLCAddressText2 = ""
        Me.giL1Stock1.PLCAddressValueSelect1 = ""
        Me.giL1Stock1.PLCAddressValueSelect2 = ""
        Me.giL1Stock1.PLCAddressVisible = ""
        Me.giL1Stock1.Size = New System.Drawing.Size(7, 7)
        Me.giL1Stock1.TabIndex = 228
        Me.giL1Stock1.Tag = ""
        Me.giL1Stock1.Text2 = ""
        Me.giL1Stock1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL1Stock1.ValueSelect1 = False
        Me.giL1Stock1.ValueSelect2 = False
        '
        'giL1Stock2
        '
        Me.giL1Stock2.CommComponent = Me.ModbusTcpCom1
        Me.giL1Stock2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL1Stock2.GraphicAllOff = Nothing
        Me.giL1Stock2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowDown
        Me.giL1Stock2.GraphicSelect2 = Nothing
        Me.giL1Stock2.Location = New System.Drawing.Point(461, 561)
        Me.giL1Stock2.Name = "giL1Stock2"
        Me.giL1Stock2.NumericFormat = Nothing
        Me.giL1Stock2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL1Stock2.PLCAddressClick = ""
        Me.giL1Stock2.PLCAddressText2 = ""
        Me.giL1Stock2.PLCAddressValueSelect1 = ""
        Me.giL1Stock2.PLCAddressValueSelect2 = ""
        Me.giL1Stock2.PLCAddressVisible = ""
        Me.giL1Stock2.Size = New System.Drawing.Size(7, 7)
        Me.giL1Stock2.TabIndex = 229
        Me.giL1Stock2.Tag = ""
        Me.giL1Stock2.Text2 = ""
        Me.giL1Stock2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL1Stock2.ValueSelect1 = False
        Me.giL1Stock2.ValueSelect2 = False
        '
        'giL1Machine1
        '
        Me.giL1Machine1.CommComponent = Me.ModbusTcpCom1
        Me.giL1Machine1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL1Machine1.GraphicAllOff = Nothing
        Me.giL1Machine1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowRight
        Me.giL1Machine1.GraphicSelect2 = Nothing
        Me.giL1Machine1.Location = New System.Drawing.Point(614, 492)
        Me.giL1Machine1.Name = "giL1Machine1"
        Me.giL1Machine1.NumericFormat = Nothing
        Me.giL1Machine1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL1Machine1.PLCAddressClick = ""
        Me.giL1Machine1.PLCAddressText2 = ""
        Me.giL1Machine1.PLCAddressValueSelect1 = ""
        Me.giL1Machine1.PLCAddressValueSelect2 = ""
        Me.giL1Machine1.PLCAddressVisible = ""
        Me.giL1Machine1.Size = New System.Drawing.Size(7, 7)
        Me.giL1Machine1.TabIndex = 225
        Me.giL1Machine1.Tag = ""
        Me.giL1Machine1.Text2 = ""
        Me.giL1Machine1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL1Machine1.ValueSelect1 = False
        Me.giL1Machine1.ValueSelect2 = False
        '
        'giL1Machine2
        '
        Me.giL1Machine2.CommComponent = Me.ModbusTcpCom1
        Me.giL1Machine2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL1Machine2.GraphicAllOff = Nothing
        Me.giL1Machine2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowDown
        Me.giL1Machine2.GraphicSelect2 = Nothing
        Me.giL1Machine2.Location = New System.Drawing.Point(660, 561)
        Me.giL1Machine2.Name = "giL1Machine2"
        Me.giL1Machine2.NumericFormat = Nothing
        Me.giL1Machine2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL1Machine2.PLCAddressClick = ""
        Me.giL1Machine2.PLCAddressText2 = ""
        Me.giL1Machine2.PLCAddressValueSelect1 = ""
        Me.giL1Machine2.PLCAddressValueSelect2 = ""
        Me.giL1Machine2.PLCAddressVisible = ""
        Me.giL1Machine2.Size = New System.Drawing.Size(7, 7)
        Me.giL1Machine2.TabIndex = 226
        Me.giL1Machine2.Tag = ""
        Me.giL1Machine2.Text2 = ""
        Me.giL1Machine2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL1Machine2.ValueSelect1 = False
        Me.giL1Machine2.ValueSelect2 = False
        '
        'giL2Stock1
        '
        Me.giL2Stock1.CommComponent = Me.ModbusTcpCom1
        Me.giL2Stock1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL2Stock1.GraphicAllOff = Nothing
        Me.giL2Stock1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowDown
        Me.giL2Stock1.GraphicSelect2 = Nothing
        Me.giL2Stock1.Location = New System.Drawing.Point(521, 430)
        Me.giL2Stock1.Name = "giL2Stock1"
        Me.giL2Stock1.NumericFormat = Nothing
        Me.giL2Stock1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL2Stock1.PLCAddressClick = ""
        Me.giL2Stock1.PLCAddressText2 = ""
        Me.giL2Stock1.PLCAddressValueSelect1 = ""
        Me.giL2Stock1.PLCAddressValueSelect2 = ""
        Me.giL2Stock1.PLCAddressVisible = ""
        Me.giL2Stock1.Size = New System.Drawing.Size(7, 7)
        Me.giL2Stock1.TabIndex = 223
        Me.giL2Stock1.Tag = ""
        Me.giL2Stock1.Text2 = ""
        Me.giL2Stock1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL2Stock1.ValueSelect1 = False
        Me.giL2Stock1.ValueSelect2 = False
        '
        'giL2Stock2
        '
        Me.giL2Stock2.CommComponent = Me.ModbusTcpCom1
        Me.giL2Stock2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL2Stock2.GraphicAllOff = Nothing
        Me.giL2Stock2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowLeft
        Me.giL2Stock2.GraphicSelect2 = Nothing
        Me.giL2Stock2.Location = New System.Drawing.Point(468, 492)
        Me.giL2Stock2.Name = "giL2Stock2"
        Me.giL2Stock2.NumericFormat = Nothing
        Me.giL2Stock2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL2Stock2.PLCAddressClick = ""
        Me.giL2Stock2.PLCAddressText2 = ""
        Me.giL2Stock2.PLCAddressValueSelect1 = ""
        Me.giL2Stock2.PLCAddressValueSelect2 = ""
        Me.giL2Stock2.PLCAddressVisible = ""
        Me.giL2Stock2.Size = New System.Drawing.Size(7, 7)
        Me.giL2Stock2.TabIndex = 223
        Me.giL2Stock2.Tag = ""
        Me.giL2Stock2.Text2 = ""
        Me.giL2Stock2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL2Stock2.ValueSelect1 = False
        Me.giL2Stock2.ValueSelect2 = False
        '
        'giL2Stock3
        '
        Me.giL2Stock3.CommComponent = Me.ModbusTcpCom1
        Me.giL2Stock3.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giL2Stock3.GraphicAllOff = Nothing
        Me.giL2Stock3.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.ArrowDown
        Me.giL2Stock3.GraphicSelect2 = Nothing
        Me.giL2Stock3.Location = New System.Drawing.Point(421, 561)
        Me.giL2Stock3.Name = "giL2Stock3"
        Me.giL2Stock3.NumericFormat = Nothing
        Me.giL2Stock3.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giL2Stock3.PLCAddressClick = ""
        Me.giL2Stock3.PLCAddressText2 = ""
        Me.giL2Stock3.PLCAddressValueSelect1 = ""
        Me.giL2Stock3.PLCAddressValueSelect2 = ""
        Me.giL2Stock3.PLCAddressVisible = ""
        Me.giL2Stock3.Size = New System.Drawing.Size(7, 7)
        Me.giL2Stock3.TabIndex = 223
        Me.giL2Stock3.Tag = ""
        Me.giL2Stock3.Text2 = ""
        Me.giL2Stock3.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giL2Stock3.ValueSelect1 = False
        Me.giL2Stock3.ValueSelect2 = False
        '
        'giTopValve1
        '
        Me.giTopValve1.CommComponent = Me.ModbusTcpCom1
        Me.giTopValve1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giTopValve1.GraphicAllOff = Nothing
        Me.giTopValve1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giTopValve1.GraphicSelect2 = Nothing
        Me.giTopValve1.Location = New System.Drawing.Point(709, 178)
        Me.giTopValve1.Name = "giTopValve1"
        Me.giTopValve1.NumericFormat = Nothing
        Me.giTopValve1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giTopValve1.PLCAddressClick = ""
        Me.giTopValve1.PLCAddressText2 = ""
        Me.giTopValve1.PLCAddressValueSelect1 = ""
        Me.giTopValve1.PLCAddressValueSelect2 = ""
        Me.giTopValve1.PLCAddressVisible = ""
        Me.giTopValve1.Size = New System.Drawing.Size(23, 18)
        Me.giTopValve1.TabIndex = 222
        Me.giTopValve1.Tag = ""
        Me.giTopValve1.Text2 = ""
        Me.giTopValve1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giTopValve1.ValueSelect1 = False
        Me.giTopValve1.ValueSelect2 = False
        '
        'giTopValve2
        '
        Me.giTopValve2.CommComponent = Me.ModbusTcpCom1
        Me.giTopValve2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giTopValve2.GraphicAllOff = Nothing
        Me.giTopValve2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giTopValve2.GraphicSelect2 = Nothing
        Me.giTopValve2.Location = New System.Drawing.Point(383, 178)
        Me.giTopValve2.Name = "giTopValve2"
        Me.giTopValve2.NumericFormat = Nothing
        Me.giTopValve2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giTopValve2.PLCAddressClick = ""
        Me.giTopValve2.PLCAddressText2 = ""
        Me.giTopValve2.PLCAddressValueSelect1 = ""
        Me.giTopValve2.PLCAddressValueSelect2 = ""
        Me.giTopValve2.PLCAddressVisible = ""
        Me.giTopValve2.Size = New System.Drawing.Size(23, 18)
        Me.giTopValve2.TabIndex = 221
        Me.giTopValve2.Tag = ""
        Me.giTopValve2.Text2 = ""
        Me.giTopValve2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giTopValve2.ValueSelect1 = False
        Me.giTopValve2.ValueSelect2 = False
        '
        'giReversePath5
        '
        Me.giReversePath5.CommComponent = Me.ModbusTcpCom1
        Me.giReversePath5.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giReversePath5.GraphicAllOff = Nothing
        Me.giReversePath5.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giReversePath5.GraphicSelect2 = Nothing
        Me.giReversePath5.Location = New System.Drawing.Point(255, 178)
        Me.giReversePath5.Name = "giReversePath5"
        Me.giReversePath5.NumericFormat = Nothing
        Me.giReversePath5.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giReversePath5.PLCAddressClick = ""
        Me.giReversePath5.PLCAddressText2 = ""
        Me.giReversePath5.PLCAddressValueSelect1 = ""
        Me.giReversePath5.PLCAddressValueSelect2 = ""
        Me.giReversePath5.PLCAddressVisible = ""
        Me.giReversePath5.Size = New System.Drawing.Size(23, 18)
        Me.giReversePath5.TabIndex = 220
        Me.giReversePath5.Tag = ""
        Me.giReversePath5.Text2 = ""
        Me.giReversePath5.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giReversePath5.ValueSelect1 = False
        Me.giReversePath5.ValueSelect2 = False
        '
        'giReversePath4
        '
        Me.giReversePath4.CommComponent = Me.ModbusTcpCom1
        Me.giReversePath4.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giReversePath4.GraphicAllOff = Nothing
        Me.giReversePath4.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giReversePath4.GraphicSelect2 = Nothing
        Me.giReversePath4.Location = New System.Drawing.Point(207, 178)
        Me.giReversePath4.Name = "giReversePath4"
        Me.giReversePath4.NumericFormat = Nothing
        Me.giReversePath4.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giReversePath4.PLCAddressClick = ""
        Me.giReversePath4.PLCAddressText2 = ""
        Me.giReversePath4.PLCAddressValueSelect1 = ""
        Me.giReversePath4.PLCAddressValueSelect2 = ""
        Me.giReversePath4.PLCAddressVisible = ""
        Me.giReversePath4.Size = New System.Drawing.Size(23, 18)
        Me.giReversePath4.TabIndex = 219
        Me.giReversePath4.Tag = ""
        Me.giReversePath4.Text2 = ""
        Me.giReversePath4.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giReversePath4.ValueSelect1 = False
        Me.giReversePath4.ValueSelect2 = False
        '
        'giReversePath3
        '
        Me.giReversePath3.CommComponent = Me.ModbusTcpCom1
        Me.giReversePath3.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giReversePath3.GraphicAllOff = Nothing
        Me.giReversePath3.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giReversePath3.GraphicSelect2 = Nothing
        Me.giReversePath3.Location = New System.Drawing.Point(159, 178)
        Me.giReversePath3.Name = "giReversePath3"
        Me.giReversePath3.NumericFormat = Nothing
        Me.giReversePath3.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giReversePath3.PLCAddressClick = ""
        Me.giReversePath3.PLCAddressText2 = ""
        Me.giReversePath3.PLCAddressValueSelect1 = ""
        Me.giReversePath3.PLCAddressValueSelect2 = ""
        Me.giReversePath3.PLCAddressVisible = ""
        Me.giReversePath3.Size = New System.Drawing.Size(23, 18)
        Me.giReversePath3.TabIndex = 218
        Me.giReversePath3.Tag = ""
        Me.giReversePath3.Text2 = ""
        Me.giReversePath3.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giReversePath3.ValueSelect1 = False
        Me.giReversePath3.ValueSelect2 = False
        '
        'giReversePath2
        '
        Me.giReversePath2.CommComponent = Me.ModbusTcpCom1
        Me.giReversePath2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giReversePath2.GraphicAllOff = Nothing
        Me.giReversePath2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aTopValve
        Me.giReversePath2.GraphicSelect2 = Nothing
        Me.giReversePath2.Location = New System.Drawing.Point(111, 178)
        Me.giReversePath2.Name = "giReversePath2"
        Me.giReversePath2.NumericFormat = Nothing
        Me.giReversePath2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giReversePath2.PLCAddressClick = ""
        Me.giReversePath2.PLCAddressText2 = ""
        Me.giReversePath2.PLCAddressValueSelect1 = ""
        Me.giReversePath2.PLCAddressValueSelect2 = ""
        Me.giReversePath2.PLCAddressVisible = ""
        Me.giReversePath2.Size = New System.Drawing.Size(23, 18)
        Me.giReversePath2.TabIndex = 217
        Me.giReversePath2.Tag = ""
        Me.giReversePath2.Text2 = ""
        Me.giReversePath2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giReversePath2.ValueSelect1 = False
        Me.giReversePath2.ValueSelect2 = False
        '
        'giMachine
        '
        Me.giMachine.CommComponent = Me.ModbusTcpCom1
        Me.giMachine.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giMachine.GraphicAllOff = Nothing
        Me.giMachine.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aMachine
        Me.giMachine.GraphicSelect2 = Nothing
        Me.giMachine.Location = New System.Drawing.Point(630, 577)
        Me.giMachine.Name = "giMachine"
        Me.giMachine.NumericFormat = Nothing
        Me.giMachine.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giMachine.PLCAddressClick = ""
        Me.giMachine.PLCAddressText2 = ""
        Me.giMachine.PLCAddressValueSelect1 = ""
        Me.giMachine.PLCAddressValueSelect2 = ""
        Me.giMachine.PLCAddressVisible = ""
        Me.giMachine.Size = New System.Drawing.Size(138, 63)
        Me.giMachine.TabIndex = 216
        Me.giMachine.Tag = ""
        Me.giMachine.Text2 = ""
        Me.giMachine.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giMachine.ValueSelect1 = False
        Me.giMachine.ValueSelect2 = False
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label3.Location = New System.Drawing.Point(82, 600)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(201, 26)
        Me.Label3.TabIndex = 215
        Me.Label3.Text = "جمع کل کیسه گیری جدید"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label4.Location = New System.Drawing.Point(82, 570)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(201, 26)
        Me.Label4.TabIndex = 214
        Me.Label4.Text = "جمع کل کیسه گیری قدیم"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'blblSum_Machine1
        '
        Me.blblSum_Machine1.BackColor = System.Drawing.SystemColors.Control
        Me.blblSum_Machine1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSum_Machine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSum_Machine1.CommComponent = Me.ModbusTcpCom1
        Me.blblSum_Machine1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSum_Machine1.ForeColor = System.Drawing.Color.Black
        Me.blblSum_Machine1.HighlightColor = System.Drawing.Color.Red
        Me.blblSum_Machine1.HighlightKeyCharacter = "!"
        Me.blblSum_Machine1.KeypadAlpahNumeric = False
        Me.blblSum_Machine1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSum_Machine1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSum_Machine1.KeypadMaxValue = 0.0R
        Me.blblSum_Machine1.KeypadMinValue = 0.0R
        Me.blblSum_Machine1.KeypadScaleFactor = 1.0R
        Me.blblSum_Machine1.KeypadText = Nothing
        Me.blblSum_Machine1.KeypadWidth = 300
        Me.blblSum_Machine1.Location = New System.Drawing.Point(548, 568)
        Me.blblSum_Machine1.Name = "blblSum_Machine1"
        Me.blblSum_Machine1.NumericFormat = Nothing
        Me.blblSum_Machine1.PLCAddressKeypad = ""
        Me.blblSum_Machine1.PLCAddressValue = ""
        Me.blblSum_Machine1.PLCAddressVisible = ""
        Me.blblSum_Machine1.PollRate = 0
        Me.blblSum_Machine1.Size = New System.Drawing.Size(75, 31)
        Me.blblSum_Machine1.TabIndex = 213
        Me.blblSum_Machine1.Tag = ""
        Me.blblSum_Machine1.Text = "0"
        Me.blblSum_Machine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSum_Machine1.Value = "0"
        Me.blblSum_Machine1.ValuePrefix = Nothing
        Me.blblSum_Machine1.ValueScaleFactor = 1.0R
        Me.blblSum_Machine1.ValueSuffix = Nothing
        '
        'blblSum_Stock1
        '
        Me.blblSum_Stock1.BackColor = System.Drawing.SystemColors.Control
        Me.blblSum_Stock1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSum_Stock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSum_Stock1.CommComponent = Me.ModbusTcpCom1
        Me.blblSum_Stock1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSum_Stock1.ForeColor = System.Drawing.Color.Black
        Me.blblSum_Stock1.HighlightColor = System.Drawing.Color.Red
        Me.blblSum_Stock1.HighlightKeyCharacter = "!"
        Me.blblSum_Stock1.KeypadAlpahNumeric = False
        Me.blblSum_Stock1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSum_Stock1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSum_Stock1.KeypadMaxValue = 0.0R
        Me.blblSum_Stock1.KeypadMinValue = 0.0R
        Me.blblSum_Stock1.KeypadScaleFactor = 1.0R
        Me.blblSum_Stock1.KeypadText = Nothing
        Me.blblSum_Stock1.KeypadWidth = 300
        Me.blblSum_Stock1.Location = New System.Drawing.Point(309, 568)
        Me.blblSum_Stock1.Name = "blblSum_Stock1"
        Me.blblSum_Stock1.NumericFormat = Nothing
        Me.blblSum_Stock1.PLCAddressKeypad = ""
        Me.blblSum_Stock1.PLCAddressValue = ""
        Me.blblSum_Stock1.PLCAddressVisible = ""
        Me.blblSum_Stock1.PollRate = 0
        Me.blblSum_Stock1.Size = New System.Drawing.Size(75, 31)
        Me.blblSum_Stock1.TabIndex = 212
        Me.blblSum_Stock1.Tag = ""
        Me.blblSum_Stock1.Text = "0"
        Me.blblSum_Stock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSum_Stock1.Value = "0"
        Me.blblSum_Stock1.ValuePrefix = Nothing
        Me.blblSum_Stock1.ValueScaleFactor = 1.0R
        Me.blblSum_Stock1.ValueSuffix = Nothing
        '
        'blblSum_Machine2
        '
        Me.blblSum_Machine2.BackColor = System.Drawing.SystemColors.Control
        Me.blblSum_Machine2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSum_Machine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSum_Machine2.CommComponent = Me.ModbusTcpCom1
        Me.blblSum_Machine2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSum_Machine2.ForeColor = System.Drawing.Color.Black
        Me.blblSum_Machine2.HighlightColor = System.Drawing.Color.Red
        Me.blblSum_Machine2.HighlightKeyCharacter = "!"
        Me.blblSum_Machine2.KeypadAlpahNumeric = False
        Me.blblSum_Machine2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSum_Machine2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSum_Machine2.KeypadMaxValue = 0.0R
        Me.blblSum_Machine2.KeypadMinValue = 0.0R
        Me.blblSum_Machine2.KeypadScaleFactor = 1.0R
        Me.blblSum_Machine2.KeypadText = Nothing
        Me.blblSum_Machine2.KeypadWidth = 300
        Me.blblSum_Machine2.Location = New System.Drawing.Point(548, 598)
        Me.blblSum_Machine2.Name = "blblSum_Machine2"
        Me.blblSum_Machine2.NumericFormat = Nothing
        Me.blblSum_Machine2.PLCAddressKeypad = ""
        Me.blblSum_Machine2.PLCAddressValue = ""
        Me.blblSum_Machine2.PLCAddressVisible = ""
        Me.blblSum_Machine2.PollRate = 0
        Me.blblSum_Machine2.Size = New System.Drawing.Size(75, 31)
        Me.blblSum_Machine2.TabIndex = 211
        Me.blblSum_Machine2.Tag = ""
        Me.blblSum_Machine2.Text = "0"
        Me.blblSum_Machine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSum_Machine2.Value = "0"
        Me.blblSum_Machine2.ValuePrefix = Nothing
        Me.blblSum_Machine2.ValueScaleFactor = 1.0R
        Me.blblSum_Machine2.ValueSuffix = Nothing
        '
        'blblSum_Stock2
        '
        Me.blblSum_Stock2.BackColor = System.Drawing.SystemColors.Control
        Me.blblSum_Stock2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblSum_Stock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblSum_Stock2.CommComponent = Me.ModbusTcpCom1
        Me.blblSum_Stock2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblSum_Stock2.ForeColor = System.Drawing.Color.Black
        Me.blblSum_Stock2.HighlightColor = System.Drawing.Color.Red
        Me.blblSum_Stock2.HighlightKeyCharacter = "!"
        Me.blblSum_Stock2.KeypadAlpahNumeric = False
        Me.blblSum_Stock2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblSum_Stock2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblSum_Stock2.KeypadMaxValue = 0.0R
        Me.blblSum_Stock2.KeypadMinValue = 0.0R
        Me.blblSum_Stock2.KeypadScaleFactor = 1.0R
        Me.blblSum_Stock2.KeypadText = Nothing
        Me.blblSum_Stock2.KeypadWidth = 300
        Me.blblSum_Stock2.Location = New System.Drawing.Point(309, 598)
        Me.blblSum_Stock2.Name = "blblSum_Stock2"
        Me.blblSum_Stock2.NumericFormat = Nothing
        Me.blblSum_Stock2.PLCAddressKeypad = ""
        Me.blblSum_Stock2.PLCAddressValue = ""
        Me.blblSum_Stock2.PLCAddressVisible = ""
        Me.blblSum_Stock2.PollRate = 0
        Me.blblSum_Stock2.Size = New System.Drawing.Size(75, 31)
        Me.blblSum_Stock2.TabIndex = 210
        Me.blblSum_Stock2.Tag = ""
        Me.blblSum_Stock2.Text = "0"
        Me.blblSum_Stock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblSum_Stock2.Value = "0"
        Me.blblSum_Stock2.ValuePrefix = Nothing
        Me.blblSum_Stock2.ValueScaleFactor = 1.0R
        Me.blblSum_Stock2.ValueSuffix = Nothing
        '
        'cmbSilos1
        '
        Me.cmbSilos1.DataSource = Me.VSilosProductsBindingSource
        Me.cmbSilos1.DisplayMember = "SiloNumberProductName"
        Me.cmbSilos1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSilos1.Font = New System.Drawing.Font("B Nazanin", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSilos1.FormattingEnabled = True
        Me.cmbSilos1.Location = New System.Drawing.Point(591, 238)
        Me.cmbSilos1.Name = "cmbSilos1"
        Me.cmbSilos1.Size = New System.Drawing.Size(75, 25)
        Me.cmbSilos1.TabIndex = 1
        Me.cmbSilos1.ValueMember = "SiloNumber"
        '
        'VSilosProductsBindingSource
        '
        Me.VSilosProductsBindingSource.DataMember = "vSilosProducts"
        Me.VSilosProductsBindingSource.DataSource = Me.DsSAMAX
        '
        'DsSAMAX
        '
        Me.DsSAMAX.DataSetName = "dsSAMAX"
        Me.DsSAMAX.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'cmbSilos2
        '
        Me.cmbSilos2.DataSource = Me.VSilosProductsBindingSource
        Me.cmbSilos2.DisplayMember = "SiloNumberProductName"
        Me.cmbSilos2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSilos2.Font = New System.Drawing.Font("B Nazanin", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSilos2.FormattingEnabled = True
        Me.cmbSilos2.Location = New System.Drawing.Point(448, 238)
        Me.cmbSilos2.Name = "cmbSilos2"
        Me.cmbSilos2.Size = New System.Drawing.Size(75, 25)
        Me.cmbSilos2.TabIndex = 2
        Me.cmbSilos2.ValueMember = "SiloNumber"
        '
        'chkAutomaticChangeSilos
        '
        Me.chkAutomaticChangeSilos.AutoSize = True
        Me.chkAutomaticChangeSilos.Location = New System.Drawing.Point(525, 239)
        Me.chkAutomaticChangeSilos.Name = "chkAutomaticChangeSilos"
        Me.chkAutomaticChangeSilos.Size = New System.Drawing.Size(61, 22)
        Me.chkAutomaticChangeSilos.TabIndex = 3
        Me.chkAutomaticChangeSilos.Text = "اتوماتیک"
        Me.chkAutomaticChangeSilos.UseVisualStyleBackColor = True
        '
        'giOutputDoor_Line1
        '
        Me.giOutputDoor_Line1.CommComponent = Me.ModbusTcpCom1
        Me.giOutputDoor_Line1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giOutputDoor_Line1.GraphicAllOff = Nothing
        Me.giOutputDoor_Line1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aOutDor
        Me.giOutputDoor_Line1.GraphicSelect2 = Nothing
        Me.giOutputDoor_Line1.Location = New System.Drawing.Point(546, 402)
        Me.giOutputDoor_Line1.Name = "giOutputDoor_Line1"
        Me.giOutputDoor_Line1.NumericFormat = Nothing
        Me.giOutputDoor_Line1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giOutputDoor_Line1.PLCAddressClick = ""
        Me.giOutputDoor_Line1.PLCAddressText2 = ""
        Me.giOutputDoor_Line1.PLCAddressValueSelect1 = ""
        Me.giOutputDoor_Line1.PLCAddressValueSelect2 = ""
        Me.giOutputDoor_Line1.PLCAddressVisible = ""
        Me.giOutputDoor_Line1.Size = New System.Drawing.Size(37, 22)
        Me.giOutputDoor_Line1.TabIndex = 206
        Me.giOutputDoor_Line1.Tag = ""
        Me.giOutputDoor_Line1.Text2 = ""
        Me.giOutputDoor_Line1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giOutputDoor_Line1.ValueSelect1 = False
        Me.giOutputDoor_Line1.ValueSelect2 = False
        '
        'giOutputDoor_Line2
        '
        Me.giOutputDoor_Line2.CommComponent = Me.ModbusTcpCom1
        Me.giOutputDoor_Line2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giOutputDoor_Line2.GraphicAllOff = Nothing
        Me.giOutputDoor_Line2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aOutDor
        Me.giOutputDoor_Line2.GraphicSelect2 = Nothing
        Me.giOutputDoor_Line2.Location = New System.Drawing.Point(506, 402)
        Me.giOutputDoor_Line2.Name = "giOutputDoor_Line2"
        Me.giOutputDoor_Line2.NumericFormat = Nothing
        Me.giOutputDoor_Line2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giOutputDoor_Line2.PLCAddressClick = ""
        Me.giOutputDoor_Line2.PLCAddressText2 = ""
        Me.giOutputDoor_Line2.PLCAddressValueSelect1 = ""
        Me.giOutputDoor_Line2.PLCAddressValueSelect2 = ""
        Me.giOutputDoor_Line2.PLCAddressVisible = ""
        Me.giOutputDoor_Line2.Size = New System.Drawing.Size(37, 22)
        Me.giOutputDoor_Line2.TabIndex = 205
        Me.giOutputDoor_Line2.Tag = ""
        Me.giOutputDoor_Line2.Text2 = ""
        Me.giOutputDoor_Line2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giOutputDoor_Line2.ValueSelect1 = False
        Me.giOutputDoor_Line2.ValueSelect2 = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label1.Location = New System.Drawing.Point(539, 303)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 26)
        Me.Label1.TabIndex = 198
        Me.Label1.Text = "انبار"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label2.Location = New System.Drawing.Point(528, 273)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 26)
        Me.Label2.TabIndex = 197
        Me.Label2.Text = "بارگیری"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'blblLine_Machine1
        '
        Me.blblLine_Machine1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine1.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine1.HighlightKeyCharacter = "!"
        Me.blblLine_Machine1.KeypadAlpahNumeric = False
        Me.blblLine_Machine1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine1.KeypadMaxValue = 0.0R
        Me.blblLine_Machine1.KeypadMinValue = 0.0R
        Me.blblLine_Machine1.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine1.KeypadText = Nothing
        Me.blblLine_Machine1.KeypadWidth = 300
        Me.blblLine_Machine1.Location = New System.Drawing.Point(591, 273)
        Me.blblLine_Machine1.Name = "blblLine_Machine1"
        Me.blblLine_Machine1.NumericFormat = Nothing
        Me.blblLine_Machine1.PLCAddressKeypad = ""
        Me.blblLine_Machine1.PLCAddressValue = ""
        Me.blblLine_Machine1.PLCAddressVisible = ""
        Me.blblLine_Machine1.PollRate = 0
        Me.blblLine_Machine1.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine1.TabIndex = 196
        Me.blblLine_Machine1.Tag = ""
        Me.blblLine_Machine1.Text = "0"
        Me.blblLine_Machine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine1.Value = "0"
        Me.blblLine_Machine1.ValuePrefix = Nothing
        Me.blblLine_Machine1.ValueScaleFactor = 1.0R
        Me.blblLine_Machine1.ValueSuffix = Nothing
        '
        'blblLine_Machine2
        '
        Me.blblLine_Machine2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Machine2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Machine2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Machine2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Machine2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Machine2.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Machine2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Machine2.HighlightKeyCharacter = "!"
        Me.blblLine_Machine2.KeypadAlpahNumeric = False
        Me.blblLine_Machine2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Machine2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Machine2.KeypadMaxValue = 0.0R
        Me.blblLine_Machine2.KeypadMinValue = 0.0R
        Me.blblLine_Machine2.KeypadScaleFactor = 1.0R
        Me.blblLine_Machine2.KeypadText = Nothing
        Me.blblLine_Machine2.KeypadWidth = 300
        Me.blblLine_Machine2.Location = New System.Drawing.Point(448, 273)
        Me.blblLine_Machine2.Name = "blblLine_Machine2"
        Me.blblLine_Machine2.NumericFormat = Nothing
        Me.blblLine_Machine2.PLCAddressKeypad = ""
        Me.blblLine_Machine2.PLCAddressValue = ""
        Me.blblLine_Machine2.PLCAddressVisible = ""
        Me.blblLine_Machine2.PollRate = 0
        Me.blblLine_Machine2.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Machine2.TabIndex = 195
        Me.blblLine_Machine2.Tag = ""
        Me.blblLine_Machine2.Text = "0"
        Me.blblLine_Machine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Machine2.Value = "0"
        Me.blblLine_Machine2.ValuePrefix = Nothing
        Me.blblLine_Machine2.ValueScaleFactor = 1.0R
        Me.blblLine_Machine2.ValueSuffix = Nothing
        '
        'blblLine_Stock1
        '
        Me.blblLine_Stock1.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock1.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock1.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock1.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock1.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock1.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock1.HighlightKeyCharacter = "!"
        Me.blblLine_Stock1.KeypadAlpahNumeric = False
        Me.blblLine_Stock1.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock1.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock1.KeypadMaxValue = 0.0R
        Me.blblLine_Stock1.KeypadMinValue = 0.0R
        Me.blblLine_Stock1.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock1.KeypadText = Nothing
        Me.blblLine_Stock1.KeypadWidth = 300
        Me.blblLine_Stock1.Location = New System.Drawing.Point(591, 303)
        Me.blblLine_Stock1.Name = "blblLine_Stock1"
        Me.blblLine_Stock1.NumericFormat = Nothing
        Me.blblLine_Stock1.PLCAddressKeypad = ""
        Me.blblLine_Stock1.PLCAddressValue = ""
        Me.blblLine_Stock1.PLCAddressVisible = ""
        Me.blblLine_Stock1.PollRate = 0
        Me.blblLine_Stock1.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock1.TabIndex = 194
        Me.blblLine_Stock1.Tag = ""
        Me.blblLine_Stock1.Text = "0"
        Me.blblLine_Stock1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock1.Value = "0"
        Me.blblLine_Stock1.ValuePrefix = Nothing
        Me.blblLine_Stock1.ValueScaleFactor = 1.0R
        Me.blblLine_Stock1.ValueSuffix = Nothing
        '
        'blblLine_Stock2
        '
        Me.blblLine_Stock2.BackColor = System.Drawing.SystemColors.Control
        Me.blblLine_Stock2.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblLine_Stock2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblLine_Stock2.CommComponent = Me.ModbusTcpCom1
        Me.blblLine_Stock2.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblLine_Stock2.ForeColor = System.Drawing.Color.Black
        Me.blblLine_Stock2.HighlightColor = System.Drawing.Color.Red
        Me.blblLine_Stock2.HighlightKeyCharacter = "!"
        Me.blblLine_Stock2.KeypadAlpahNumeric = False
        Me.blblLine_Stock2.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblLine_Stock2.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblLine_Stock2.KeypadMaxValue = 0.0R
        Me.blblLine_Stock2.KeypadMinValue = 0.0R
        Me.blblLine_Stock2.KeypadScaleFactor = 1.0R
        Me.blblLine_Stock2.KeypadText = Nothing
        Me.blblLine_Stock2.KeypadWidth = 300
        Me.blblLine_Stock2.Location = New System.Drawing.Point(448, 303)
        Me.blblLine_Stock2.Name = "blblLine_Stock2"
        Me.blblLine_Stock2.NumericFormat = Nothing
        Me.blblLine_Stock2.PLCAddressKeypad = ""
        Me.blblLine_Stock2.PLCAddressValue = ""
        Me.blblLine_Stock2.PLCAddressVisible = ""
        Me.blblLine_Stock2.PollRate = 0
        Me.blblLine_Stock2.Size = New System.Drawing.Size(75, 31)
        Me.blblLine_Stock2.TabIndex = 193
        Me.blblLine_Stock2.Tag = ""
        Me.blblLine_Stock2.Text = "0"
        Me.blblLine_Stock2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblLine_Stock2.Value = "0"
        Me.blblLine_Stock2.ValuePrefix = Nothing
        Me.blblLine_Stock2.ValueScaleFactor = 1.0R
        Me.blblLine_Stock2.ValueSuffix = Nothing
        '
        'Label14
        '
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label14.Location = New System.Drawing.Point(293, 393)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(44, 31)
        Me.Label14.TabIndex = 182
        Me.Label14.Text = "انبار:"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label13.Location = New System.Drawing.Point(293, 362)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(63, 31)
        Me.Label13.TabIndex = 181
        Me.Label13.Text = "بارگیری:"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'giBottomValve1
        '
        Me.giBottomValve1.CommComponent = Me.ModbusTcpCom1
        Me.giBottomValve1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giBottomValve1.GraphicAllOff = Nothing
        Me.giBottomValve1.GraphicSelect1 = CType(resources.GetObject("giBottomValve1.GraphicSelect1"), System.Drawing.Bitmap)
        Me.giBottomValve1.GraphicSelect2 = Nothing
        Me.giBottomValve1.Location = New System.Drawing.Point(35, 449)
        Me.giBottomValve1.Name = "giBottomValve1"
        Me.giBottomValve1.NumericFormat = Nothing
        Me.giBottomValve1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giBottomValve1.PLCAddressClick = ""
        Me.giBottomValve1.PLCAddressText2 = ""
        Me.giBottomValve1.PLCAddressValueSelect1 = ""
        Me.giBottomValve1.PLCAddressValueSelect2 = ""
        Me.giBottomValve1.PLCAddressVisible = ""
        Me.giBottomValve1.Size = New System.Drawing.Size(81, 16)
        Me.giBottomValve1.TabIndex = 171
        Me.giBottomValve1.Tag = ""
        Me.giBottomValve1.Text2 = ""
        Me.giBottomValve1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giBottomValve1.ValueSelect1 = False
        Me.giBottomValve1.ValueSelect2 = False
        '
        'giBottomValve2
        '
        Me.giBottomValve2.CommComponent = Me.ModbusTcpCom1
        Me.giBottomValve2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giBottomValve2.GraphicAllOff = Nothing
        Me.giBottomValve2.GraphicSelect1 = CType(resources.GetObject("giBottomValve2.GraphicSelect1"), System.Drawing.Bitmap)
        Me.giBottomValve2.GraphicSelect2 = Nothing
        Me.giBottomValve2.Location = New System.Drawing.Point(83, 469)
        Me.giBottomValve2.Name = "giBottomValve2"
        Me.giBottomValve2.NumericFormat = Nothing
        Me.giBottomValve2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giBottomValve2.PLCAddressClick = ""
        Me.giBottomValve2.PLCAddressText2 = ""
        Me.giBottomValve2.PLCAddressValueSelect1 = ""
        Me.giBottomValve2.PLCAddressValueSelect2 = ""
        Me.giBottomValve2.PLCAddressVisible = ""
        Me.giBottomValve2.Size = New System.Drawing.Size(81, 16)
        Me.giBottomValve2.TabIndex = 170
        Me.giBottomValve2.Tag = ""
        Me.giBottomValve2.Text2 = ""
        Me.giBottomValve2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giBottomValve2.ValueSelect1 = False
        Me.giBottomValve2.ValueSelect2 = False
        '
        'giBottomValve3
        '
        Me.giBottomValve3.CommComponent = Me.ModbusTcpCom1
        Me.giBottomValve3.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giBottomValve3.GraphicAllOff = Nothing
        Me.giBottomValve3.GraphicSelect1 = CType(resources.GetObject("giBottomValve3.GraphicSelect1"), System.Drawing.Bitmap)
        Me.giBottomValve3.GraphicSelect2 = Nothing
        Me.giBottomValve3.Location = New System.Drawing.Point(130, 449)
        Me.giBottomValve3.Name = "giBottomValve3"
        Me.giBottomValve3.NumericFormat = Nothing
        Me.giBottomValve3.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giBottomValve3.PLCAddressClick = ""
        Me.giBottomValve3.PLCAddressText2 = ""
        Me.giBottomValve3.PLCAddressValueSelect1 = ""
        Me.giBottomValve3.PLCAddressValueSelect2 = ""
        Me.giBottomValve3.PLCAddressVisible = ""
        Me.giBottomValve3.Size = New System.Drawing.Size(81, 16)
        Me.giBottomValve3.TabIndex = 169
        Me.giBottomValve3.Tag = ""
        Me.giBottomValve3.Text2 = ""
        Me.giBottomValve3.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giBottomValve3.ValueSelect1 = False
        Me.giBottomValve3.ValueSelect2 = False
        '
        'giBottomValve4
        '
        Me.giBottomValve4.CommComponent = Me.ModbusTcpCom1
        Me.giBottomValve4.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giBottomValve4.GraphicAllOff = Nothing
        Me.giBottomValve4.GraphicSelect1 = CType(resources.GetObject("giBottomValve4.GraphicSelect1"), System.Drawing.Bitmap)
        Me.giBottomValve4.GraphicSelect2 = Nothing
        Me.giBottomValve4.Location = New System.Drawing.Point(178, 469)
        Me.giBottomValve4.Name = "giBottomValve4"
        Me.giBottomValve4.NumericFormat = Nothing
        Me.giBottomValve4.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giBottomValve4.PLCAddressClick = ""
        Me.giBottomValve4.PLCAddressText2 = ""
        Me.giBottomValve4.PLCAddressValueSelect1 = ""
        Me.giBottomValve4.PLCAddressValueSelect2 = ""
        Me.giBottomValve4.PLCAddressVisible = ""
        Me.giBottomValve4.Size = New System.Drawing.Size(81, 16)
        Me.giBottomValve4.TabIndex = 168
        Me.giBottomValve4.Tag = ""
        Me.giBottomValve4.Text2 = ""
        Me.giBottomValve4.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giBottomValve4.ValueSelect1 = False
        Me.giBottomValve4.ValueSelect2 = False
        '
        'giBottomValve5
        '
        Me.giBottomValve5.CommComponent = Me.ModbusTcpCom1
        Me.giBottomValve5.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giBottomValve5.GraphicAllOff = Nothing
        Me.giBottomValve5.GraphicSelect1 = CType(resources.GetObject("giBottomValve5.GraphicSelect1"), System.Drawing.Bitmap)
        Me.giBottomValve5.GraphicSelect2 = Nothing
        Me.giBottomValve5.Location = New System.Drawing.Point(226, 449)
        Me.giBottomValve5.Name = "giBottomValve5"
        Me.giBottomValve5.NumericFormat = Nothing
        Me.giBottomValve5.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giBottomValve5.PLCAddressClick = ""
        Me.giBottomValve5.PLCAddressText2 = ""
        Me.giBottomValve5.PLCAddressValueSelect1 = ""
        Me.giBottomValve5.PLCAddressValueSelect2 = ""
        Me.giBottomValve5.PLCAddressVisible = ""
        Me.giBottomValve5.Size = New System.Drawing.Size(81, 16)
        Me.giBottomValve5.TabIndex = 167
        Me.giBottomValve5.Tag = ""
        Me.giBottomValve5.Text2 = ""
        Me.giBottomValve5.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giBottomValve5.ValueSelect1 = False
        Me.giBottomValve5.ValueSelect2 = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label10.Location = New System.Drawing.Point(281, 645)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(23, 18)
        Me.Label10.TabIndex = 166
        Me.Label10.Text = "→"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label7.Location = New System.Drawing.Point(281, 604)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(23, 18)
        Me.Label7.TabIndex = 166
        Me.Label7.Text = "→"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label6.Location = New System.Drawing.Point(281, 574)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 18)
        Me.Label6.TabIndex = 166
        Me.Label6.Text = "→"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label9
        '
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("B Nazanin", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label9.Location = New System.Drawing.Point(322, 542)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 31)
        Me.Label9.TabIndex = 166
        Me.Label9.Text = "انبار"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("B Nazanin", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label8.Location = New System.Drawing.Point(561, 542)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 31)
        Me.Label8.TabIndex = 165
        Me.Label8.Text = "بارگیری"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'giFiller2
        '
        Me.giFiller2.CommComponent = Me.ModbusTcpCom1
        Me.giFiller2.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giFiller2.GraphicAllOff = Nothing
        Me.giFiller2.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aFillerMachineLeft
        Me.giFiller2.GraphicSelect2 = Nothing
        Me.giFiller2.Location = New System.Drawing.Point(343, 228)
        Me.giFiller2.Name = "giFiller2"
        Me.giFiller2.NumericFormat = Nothing
        Me.giFiller2.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giFiller2.PLCAddressClick = ""
        Me.giFiller2.PLCAddressText2 = ""
        Me.giFiller2.PLCAddressValueSelect1 = ""
        Me.giFiller2.PLCAddressValueSelect2 = ""
        Me.giFiller2.PLCAddressVisible = ""
        Me.giFiller2.Size = New System.Drawing.Size(182, 163)
        Me.giFiller2.TabIndex = 179
        Me.giFiller2.Tag = ""
        Me.giFiller2.Text2 = ""
        Me.giFiller2.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giFiller2.ValueSelect1 = False
        Me.giFiller2.ValueSelect2 = False
        '
        'giFiller1
        '
        Me.giFiller1.CommComponent = Me.ModbusTcpCom1
        Me.giFiller1.Font2 = New System.Drawing.Font("Arial", 10.0!)
        Me.giFiller1.GraphicAllOff = Nothing
        Me.giFiller1.GraphicSelect1 = Global.FactoryA_FF.My.Resources.Resources.aFillerMachineRight
        Me.giFiller1.GraphicSelect2 = Nothing
        Me.giFiller1.Location = New System.Drawing.Point(591, 228)
        Me.giFiller1.Name = "giFiller1"
        Me.giFiller1.NumericFormat = Nothing
        Me.giFiller1.OutputType = MfgControl.AdvancedHMI.Controls.GraphicIndicator.OutputTypes.MomentarySet
        Me.giFiller1.PLCAddressClick = ""
        Me.giFiller1.PLCAddressText2 = ""
        Me.giFiller1.PLCAddressValueSelect1 = ""
        Me.giFiller1.PLCAddressValueSelect2 = ""
        Me.giFiller1.PLCAddressVisible = ""
        Me.giFiller1.Size = New System.Drawing.Size(180, 163)
        Me.giFiller1.TabIndex = 180
        Me.giFiller1.Tag = ""
        Me.giFiller1.Text2 = ""
        Me.giFiller1.ValueScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.giFiller1.ValueSelect1 = False
        Me.giFiller1.ValueSelect2 = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FactoryA_FF.My.Resources.Resources.FactoryASchematic
        Me.PictureBox1.Location = New System.Drawing.Point(8, 14)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(938, 700)
        Me.PictureBox1.TabIndex = 155
        Me.PictureBox1.TabStop = False
        '
        'VSilosProductsTableAdapter
        '
        Me.VSilosProductsTableAdapter.ClearBeforeFill = True
        '
        'blblStartPacking
        '
        Me.blblStartPacking.BackColor = System.Drawing.SystemColors.Control
        Me.blblStartPacking.BooleanDisplay = AdvancedHMIControls.BasicLabel.BooleanDisplayOption.TrueFalse
        Me.blblStartPacking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.blblStartPacking.CommComponent = Me.ModbusTcpCom1
        Me.blblStartPacking.Font = New System.Drawing.Font("B Nazanin", 13.0!)
        Me.blblStartPacking.ForeColor = System.Drawing.Color.Black
        Me.blblStartPacking.HighlightColor = System.Drawing.Color.Red
        Me.blblStartPacking.HighlightKeyCharacter = "!"
        Me.blblStartPacking.KeypadAlpahNumeric = False
        Me.blblStartPacking.KeypadFont = New System.Drawing.Font("Arial", 10.0!)
        Me.blblStartPacking.KeypadFontColor = System.Drawing.Color.WhiteSmoke
        Me.blblStartPacking.KeypadMaxValue = 0.0R
        Me.blblStartPacking.KeypadMinValue = 0.0R
        Me.blblStartPacking.KeypadScaleFactor = 1.0R
        Me.blblStartPacking.KeypadText = Nothing
        Me.blblStartPacking.KeypadWidth = 300
        Me.blblStartPacking.Location = New System.Drawing.Point(20, 34)
        Me.blblStartPacking.Name = "blblStartPacking"
        Me.blblStartPacking.NumericFormat = Nothing
        Me.blblStartPacking.PLCAddressKeypad = ""
        Me.blblStartPacking.PLCAddressValue = ""
        Me.blblStartPacking.PLCAddressVisible = ""
        Me.blblStartPacking.PollRate = 0
        Me.blblStartPacking.Size = New System.Drawing.Size(114, 31)
        Me.blblStartPacking.TabIndex = 253
        Me.blblStartPacking.Tag = ""
        Me.blblStartPacking.Text = "0"
        Me.blblStartPacking.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.blblStartPacking.Value = "0"
        Me.blblStartPacking.ValuePrefix = Nothing
        Me.blblStartPacking.ValueScaleFactor = 1.0R
        Me.blblStartPacking.ValueSuffix = Nothing
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("B Nazanin", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Label17.Location = New System.Drawing.Point(139, 36)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(151, 26)
        Me.Label17.TabIndex = 254
        Me.Label17.Text = "ساعت شروع کیسه گیری:"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'frmSchematic
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(964, 729)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("B Nazanin", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frmSchematic"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "نمایش آنلاین"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.tsStock.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tsMachine.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VSilosProductsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsSAMAX, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tmrPing As System.Windows.Forms.Timer
    Friend WithEvents ModbusTcpCom1 As AdvancedHMIDrivers.ModbusTcpCom
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents giOutputDoor_Line1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giOutputDoor_Line2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents blblLine_Machine1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Machine2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLine_Stock2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents giBottomValve1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giBottomValve2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giBottomValve3 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giBottomValve4 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giBottomValve5 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents giFiller2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giFiller1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents cmbSilos2 As System.Windows.Forms.ComboBox
    Friend WithEvents cmbSilos1 As System.Windows.Forms.ComboBox
    Friend WithEvents DsSAMAX As FactoryA_FF.dsSAMAX
    Friend WithEvents VSilosProductsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VSilosProductsTableAdapter As FactoryA_FF.dsSAMAXTableAdapters.vSilosProductsTableAdapter
    Friend WithEvents chkAutomaticChangeSilos As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents blblSum_Machine1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSum_Stock1 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSum_Machine2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblSum_Stock2 As AdvancedHMIControls.BasicLabel
    Friend WithEvents giMachine As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL2Stock3 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giTopValve1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giTopValve2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giReversePath5 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giReversePath4 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giReversePath3 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giReversePath2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL1Machine1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL1Machine2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL2Stock1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL2Stock2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL1Stock1 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents giL1Stock2 As AdvancedHMIControls.GraphicIndicator
    Friend WithEvents blblSilo_Stock3 As TLabel.TLabel
    Friend WithEvents blblSilo_Stock4 As TLabel.TLabel
    Friend WithEvents blblSilo_Stock5 As TLabel.TLabel
    Friend WithEvents lblSilo1 As TLabel.TLabel
    Friend WithEvents lblSilo2 As TLabel.TLabel
    Friend WithEvents lblSilo3 As TLabel.TLabel
    Friend WithEvents lblSilo4 As TLabel.TLabel
    Friend WithEvents lblSilo5 As TLabel.TLabel
    Friend WithEvents blblSilo_Machine1 As TLabel.TLabel
    Friend WithEvents blblSilo_Machine2 As TLabel.TLabel
    Friend WithEvents blblSilo_Machine3 As TLabel.TLabel
    Friend WithEvents blblSilo_Machine4 As TLabel.TLabel
    Friend WithEvents blblSilo_Machine5 As TLabel.TLabel
    Friend WithEvents blblSilo_Stock1 As TLabel.TLabel
    Friend WithEvents blblSilo_Stock2 As TLabel.TLabel
    Friend WithEvents blblStockSensor As AdvancedHMIControls.BasicLabel
    Friend WithEvents blblLadingSensor As AdvancedHMIControls.BasicLabel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents tsMachine As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents tsStock As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents blblStartPacking As AdvancedHMIControls.BasicLabel

End Class
