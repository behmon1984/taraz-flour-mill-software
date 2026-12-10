<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucMajorLevelIndicator
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.grp = New DevExpress.XtraEditors.GroupControl()
        Me.lblNoFormula = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtWeight = New DevExpress.XtraEditors.TextEdit()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.stxtHumidity = New DevExpress.XtraEditors.SpinEdit()
        Me.stxtDensity = New DevExpress.XtraEditors.SpinEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pbc = New DevExpress.XtraEditors.ProgressBarControl()
        Me.Tank = New AdvancedHMIControls.Tank()
        Me.ModbusTcpCom1 = New AdvancedHMIDrivers.ModbusTcpCom(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tmrProgressAnimation = New System.Windows.Forms.Timer(Me.components)
        CType(Me.grp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grp.SuspendLayout()
        CType(Me.txtWeight.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.stxtHumidity.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.stxtDensity.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grp
        '
        Me.grp.Appearance.Font = New System.Drawing.Font("B Homa", 9.0!)
        Me.grp.Appearance.Options.UseFont = True
        Me.grp.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.grp.AppearanceCaption.Options.UseFont = True
        Me.grp.AppearanceCaption.Options.UseTextOptions = True
        Me.grp.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.grp.Controls.Add(Me.lblNoFormula)
        Me.grp.Controls.Add(Me.Label5)
        Me.grp.Controls.Add(Me.txtWeight)
        Me.grp.Controls.Add(Me.Label4)
        Me.grp.Controls.Add(Me.stxtHumidity)
        Me.grp.Controls.Add(Me.stxtDensity)
        Me.grp.Controls.Add(Me.Label2)
        Me.grp.Controls.Add(Me.Label1)
        Me.grp.Controls.Add(Me.pbc)
        Me.grp.Controls.Add(Me.Tank)
        Me.grp.Controls.Add(Me.Label3)
        Me.grp.Location = New System.Drawing.Point(0, 0)
        Me.grp.Name = "grp"
        Me.grp.Size = New System.Drawing.Size(178, 409)
        Me.grp.TabIndex = 1
        Me.grp.Text = "سیلو #"
        '
        'lblNoFormula
        '
        Me.lblNoFormula.AutoSize = True
        Me.lblNoFormula.Font = New System.Drawing.Font("B Homa", 18.0!)
        Me.lblNoFormula.ForeColor = System.Drawing.Color.Red
        Me.lblNoFormula.Location = New System.Drawing.Point(29, 330)
        Me.lblNoFormula.Name = "lblNoFormula"
        Me.lblNoFormula.Size = New System.Drawing.Size(121, 44)
        Me.lblNoFormula.TabIndex = 12
        Me.lblNoFormula.Text = "بدون فرمول"
        Me.lblNoFormula.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("B Jadid", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.Location = New System.Drawing.Point(6, 379)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(19, 17)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "تن"
        '
        'txtWeight
        '
        Me.txtWeight.EditValue = ""
        Me.txtWeight.Location = New System.Drawing.Point(26, 371)
        Me.txtWeight.Name = "txtWeight"
        Me.txtWeight.Properties.AllowFocused = False
        Me.txtWeight.Properties.Appearance.Font = New System.Drawing.Font("B Nazanin", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtWeight.Properties.Appearance.Options.UseFont = True
        Me.txtWeight.Properties.Appearance.Options.UseTextOptions = True
        Me.txtWeight.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.txtWeight.Properties.ReadOnly = True
        Me.txtWeight.Size = New System.Drawing.Size(104, 32)
        Me.txtWeight.TabIndex = 9
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("B Jadid", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(141, 379)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(32, 17)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "وزن :"
        '
        'stxtHumidity
        '
        Me.stxtHumidity.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.stxtHumidity.Location = New System.Drawing.Point(26, 337)
        Me.stxtHumidity.Name = "stxtHumidity"
        Me.stxtHumidity.Properties.Appearance.Font = New System.Drawing.Font("B Nazanin", 11.5!)
        Me.stxtHumidity.Properties.Appearance.Options.UseFont = True
        Me.stxtHumidity.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtHumidity.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtHumidity.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtHumidity.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtHumidity.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtHumidity.Properties.Mask.EditMask = "f"
        Me.stxtHumidity.Properties.MaxValue = New Decimal(New Integer() {100, 0, 0, 0})
        Me.stxtHumidity.Size = New System.Drawing.Size(104, 30)
        Me.stxtHumidity.TabIndex = 1
        '
        'stxtDensity
        '
        Me.stxtDensity.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.stxtDensity.Location = New System.Drawing.Point(26, 302)
        Me.stxtDensity.Name = "stxtDensity"
        Me.stxtDensity.Properties.Appearance.Font = New System.Drawing.Font("B Nazanin", 11.5!)
        Me.stxtDensity.Properties.Appearance.Options.UseFont = True
        Me.stxtDensity.Properties.Appearance.Options.UseTextOptions = True
        Me.stxtDensity.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtDensity.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.stxtDensity.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.stxtDensity.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.stxtDensity.Properties.Mask.EditMask = "f"
        Me.stxtDensity.Size = New System.Drawing.Size(104, 30)
        Me.stxtDensity.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(129, 341)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 22)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "رطوبت :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(133, 306)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 22)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "چگالی :"
        '
        'pbc
        '
        Me.pbc.Location = New System.Drawing.Point(100, 66)
        Me.pbc.Name = "pbc"
        Me.pbc.Properties.AllowFocused = False
        Me.pbc.Properties.Appearance.ForeColor2 = System.Drawing.Color.Black
        Me.pbc.Properties.EndColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.pbc.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.pbc.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.pbc.Properties.PercentView = False
        Me.pbc.Properties.ProgressKind = DevExpress.XtraEditors.Controls.ProgressKind.Vertical
        Me.pbc.Properties.ProgressViewStyle = DevExpress.XtraEditors.Controls.ProgressViewStyle.Solid
        Me.pbc.Properties.ReadOnly = True
        Me.pbc.Properties.StartColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.pbc.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.pbc.Size = New System.Drawing.Size(21, 147)
        Me.pbc.TabIndex = 1
        Me.pbc.Tag = "1"
        '
        'Tank
        '
        Me.Tank.CommComponent = Me.ModbusTcpCom1
        Me.Tank.ForeColor = System.Drawing.Color.White
        Me.Tank.HighlightColor = System.Drawing.Color.Red
        Me.Tank.HighlightKeyCharacter = "!"
        Me.Tank.KeypadText = Nothing
        Me.Tank.Location = New System.Drawing.Point(8, 27)
        Me.Tank.MaxValue = 100
        Me.Tank.MinValue = 0
        Me.Tank.Name = "Tank"
        Me.Tank.NumericFormat = Nothing
        Me.Tank.PLCAddressKeypad = ""
        Me.Tank.PLCAddressText = ""
        Me.Tank.PLCAddressValue = ""
        Me.Tank.PLCAddressVisible = ""
        Me.Tank.ScaleFactor = New Decimal(New Integer() {1, 0, 0, 0})
        Me.Tank.Size = New System.Drawing.Size(165, 272)
        Me.Tank.TabIndex = 0
        Me.Tank.TankContentColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Tank.TextPrefix = Nothing
        Me.Tank.TextSuffix = Nothing
        Me.Tank.Value = 0.0!
        Me.Tank.ValueScaleFactor = New Decimal(New Integer() {959307074, 50570, 0, 917504})
        '
        'ModbusTcpCom1
        '
        Me.ModbusTcpCom1.DisableSubscriptions = False
        Me.ModbusTcpCom1.IPAddress = "0.0.0.0"
        Me.ModbusTcpCom1.PollRateOverride = 0
        Me.ModbusTcpCom1.SynchronizingObject = Me
        Me.ModbusTcpCom1.TcpipPort = CType(502US, UShort)
        Me.ModbusTcpCom1.UnitId = CType(1, Byte)
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 341)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(16, 22)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "%"
        '
        'tmrProgressAnimation
        '
        '
        'ucLevelIndicator
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Controls.Add(Me.grp)
        Me.DoubleBuffered = True
        Me.MinimumSize = New System.Drawing.Size(178, 409)
        Me.Name = "ucLevelIndicator"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Size = New System.Drawing.Size(178, 409)
        CType(Me.grp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grp.ResumeLayout(False)
        Me.grp.PerformLayout()
        CType(Me.txtWeight.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.stxtHumidity.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.stxtDensity.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grp As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtWeight As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents stxtHumidity As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents stxtDensity As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pbc As DevExpress.XtraEditors.ProgressBarControl
    Friend WithEvents Tank As AdvancedHMIControls.Tank
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ModbusTcpCom1 As AdvancedHMIDrivers.ModbusTcpCom
    Friend WithEvents tmrProgressAnimation As System.Windows.Forms.Timer
    Friend WithEvents lblNoFormula As System.Windows.Forms.Label

End Class
