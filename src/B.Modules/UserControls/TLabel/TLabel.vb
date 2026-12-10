Imports System.Windows.Forms
Imports System.Drawing
Imports System.ComponentModel

Public Class TLabel
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ' Add any initialization after the InitializeComponent() call.
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.Opaque, True)
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor, True)
        Me.components = New System.ComponentModel.Container()
        RF = New RectangleF(0, 0, MyBase.Width, MyBase.Height)
        LabelForeColorBrush = New SolidBrush(MyBase.ForeColor)
    End Sub
#Region "Private"
    Private sFormat As StringFormat
    Private RF As RectangleF
    Dim LabelForeColorBrush As SolidBrush = Nothing
#End Region
#Region "Subroutines"
    Private Sub UpdateText()
        Try
            sFormat = New StringFormat
            Dim x As Integer = 0
            Dim y As Integer = 0
            With sFormat
                Select Case TextAlignment
                    Case ContentAlignment.BottomCenter
                        sFormat.Alignment = StringAlignment.Center
                        sFormat.LineAlignment = StringAlignment.Far
                    Case ContentAlignment.BottomLeft
                        sFormat.Alignment = StringAlignment.Near
                        sFormat.LineAlignment = StringAlignment.Far
                    Case ContentAlignment.BottomRight
                        sFormat.Alignment = StringAlignment.Far
                        sFormat.LineAlignment = StringAlignment.Far
                    Case ContentAlignment.MiddleLeft
                        sFormat.Alignment = StringAlignment.Near
                        sFormat.LineAlignment = StringAlignment.Center
                    Case ContentAlignment.MiddleCenter
                        sFormat.Alignment = StringAlignment.Center
                        sFormat.LineAlignment = StringAlignment.Center
                    Case ContentAlignment.MiddleRight
                        sFormat.Alignment = StringAlignment.Far
                        sFormat.LineAlignment = StringAlignment.Center
                    Case ContentAlignment.TopCenter
                        sFormat.Alignment = StringAlignment.Center
                        sFormat.LineAlignment = StringAlignment.Near
                    Case ContentAlignment.TopLeft
                        sFormat.Alignment = StringAlignment.Near
                        sFormat.LineAlignment = StringAlignment.Near
                    Case ContentAlignment.TopRight
                        sFormat.Alignment = StringAlignment.Far
                        sFormat.LineAlignment = StringAlignment.Near
                End Select
                .FormatFlags = StringDirection
            End With
            ResizeControl()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ResizeControl()
        RF.Size = New Size(MyBase.Size)
        Invalidate()
    End Sub
#End Region
#Region "Properties"
    Dim _StringDirection As StringFormatFlags = StringFormatFlags.NoClip
    <Description("The Direction of the Text."), DefaultValue(StringFormatFlags.NoClip)>
    Public Property StringDirection As StringFormatFlags
        Get
            Return _StringDirection
        End Get
        Set(ByVal value As StringFormatFlags)
            _StringDirection = value
            UpdateText()
        End Set
    End Property

    Private _TextAlignment As System.Drawing.ContentAlignment = ContentAlignment.MiddleCenter
    <Description("The Text Alignment that will appear on this control."), DefaultValue(ContentAlignment.MiddleCenter)>
    Public Property TextAlignment() As System.Drawing.ContentAlignment
        Get
            Return _TextAlignment
        End Get
        Set(ByVal value As System.Drawing.ContentAlignment)
            _TextAlignment = value
            UpdateText()
        End Set
    End Property

#End Region
#Region "Overrides"
    Public Overrides Property ForeColor As System.Drawing.Color
        Get
            Return MyBase.ForeColor
        End Get
        Set(ByVal value As System.Drawing.Color)
            MyBase.ForeColor = value
            LabelForeColorBrush = New SolidBrush(value)
        End Set
    End Property
    ''' <summary>
    ''' The text to be displayed in supports with real transparency.
    ''' </summary> 
    ''' <remarks></remarks>
    Dim _Labeltext As String = "TransparentLabel"
    <Description("The text to be displayed in supports with real transparency."), Category("Text"), DefaultValue("TransparentLabel")>
    Public Property LabelText As String
        Get
            Return _Labeltext
        End Get
        Set(ByVal value As String)
            _Labeltext = value
            Invalidate()
        End Set
    End Property

    <Browsable(False), EditorBrowsable(False)>
    Public Overrides Property BackColor As System.Drawing.Color
        Get
            Return MyBase.BackColor
        End Get
        Set(ByVal value As System.Drawing.Color)
            MyBase.BackColor = value
        End Set
    End Property
    Protected Overrides ReadOnly Property CreateParams() As System.Windows.Forms.CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H20
            Return cp
        End Get
    End Property
    Protected Overrides Sub OnPaint(ByVal e As System.Windows.Forms.PaintEventArgs)
        Try
            MyBase.OnPaint(e)
            ' draw the text on the control
            e.Graphics.DrawString(LabelText, MyBase.Font, LabelForeColorBrush, RF, sFormat)
            ' MyBase.OnPaint(e)
        Catch ex As Exception

        End Try

    End Sub
#End Region
    Private Sub TransparentLabel_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        ResizeControl()
    End Sub
End Class