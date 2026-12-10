Imports Eval3
Public Class ucMinorLevelIndicator
    Implements iEvalFunctions

    Private ev As Evaluator
    Public sH As New EvalVariable("sH", 12, "ارتفاع سیلو", GetType(Double))
    Public mh As New EvalVariable("mh", 0, "ارتفاع اندازه گیری شده", GetType(Double))
    Public r As New EvalVariable("r", 0, "چگالی", GetType(Double))
    Public h As New EvalVariable("h", 0, "رطوبت", GetType(Double))
    Private EvaluatorFunctions As EvalFunctions

    Private delta As Integer = 3
    Private Errors As ErrRef
    Private MeasuredPoint As Integer = 0

#Region " Implementations "
    Public Function InheritedFunctions() As iEvalFunctions Implements iEvalFunctions.InheritedFunctions
        Return Nothing
    End Function
#End Region

#Region " Constructor "
    Private _SiloID As Integer = -1
    Private _IsDemo As Boolean = False

    Public Sub New(ConnectionString As String, SiloID As Integer, Optional IsDemo As Boolean = False)
        InitializeComponent()

        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        EvaluatorFunctions = New EvalFunctions
        ev = New Evaluator
        ev.AddEnvironmentFunctions(Me)
        ev.AddEnvironmentFunctions(EvaluatorFunctions)

        Errors = New ErrRef("FlourSiloLM", "MeasuringProgressErrors")

        _SiloID = SiloID
        _IsDemo = IsDemo
    End Sub
#End Region

#Region " Comm "
    Private Sub ucLevelIndicator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillSilosParameters()

        tmrProgressAnimation.Start()
    End Sub
    Private Sub FillSilosParameters()
        Try
            Using adpt As New dsSAMAXTableAdapters.vSilosProductsTableAdapter
                Dim dt As dsSAMAX.vSilosProductsDataTable = adpt.GetSilosParametersByID(_SiloID)
                If dt.Rows.Count > 0 Then
                    With grp
                        .Text = String.Format("(سیلو {0}  ({1}", dt.Rows(0)("SiloNumber"), dt.Rows(0)("ProductName"))
                        .Tag = dt.Rows(0)("SiloVarsDescs")
                    End With
                    With Tank
                        .Text = dt.Rows(0)("ProductName")
                        .Tag = dt.Rows(0)("Formula")
                        lblNoFormula.Visible = String.IsNullOrEmpty(.Tag)
                    End With
                    stxtDensity.Value = dt.Rows(0)("LastDensity")
                    stxtHumidity.Value = dt.Rows(0)("LastHumidity")
                End If
            End Using
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError("0100"))
        End Try
    End Sub
#End Region

#Region " Waiting Animation "
    Private Sub tmrProgressAnimation_Tick(sender As Object, e As EventArgs) Handles tmrProgressAnimation.Tick
        Dim Position As Integer = 0
        Dim ContinueTimer As Boolean = False

        With pbc
            ContinueTimer = ContinueTimer OrElse .Tag
            If .Tag Then
                .Increment(delta)
                Position = .Position
            End If
        End With
        CheckMaxMin(Position)

        tmrProgressAnimation.Enabled = ContinueTimer
    End Sub
    Private Sub CheckMaxMin(Value As Integer)
        If Value >= 100 Then
            delta = -3
        End If
        If Value <= 0 Then
            delta = 3
        End If
    End Sub
#End Region

#Region " Calculation "
    Public Sub SetEndProgress(DemoMesauredPoint As Integer)
        MeasuredPoint = DemoMesauredPoint
        SetEndProgress()
    End Sub
    Private Sub SetEndProgress()
        With pbc
            .Properties.ShowTitle = True
            .Tag = False
            .Properties.StartColor = Color.Green
            .Properties.EndColor = Color.Green
        End With
        Evaluate()
    End Sub

    Private Sub Evaluate()
        EvaluatorFunctions.FillSiloVariables(grp.Tag.ToString.Split("@")(0))
        With pbc
            .Properties.Maximum = EvaluatorFunctions.Silo("Height") * 100
            .Position = .Properties.Maximum - MeasuredPoint
        End With

        EvaluatorFunctions.FillMaterialVariables("Density", CDbl(stxtDensity.Value))
        EvaluatorFunctions.FillMaterialVariables("Humidity", stxtHumidity.Value)
        ' Measure Point
        EvaluatorFunctions.MeasuredPoint = CDbl(MeasuredPoint / 100)

        Dim lcode As opCode = ev.Parse(Tank.Tag)
        txtWeight.Text = Math.Round(lcode.value, 3).ToString.Replace(".", "/")
    End Sub
    Private Sub stxt_EditValueChanged(sender As Object, e As EventArgs) Handles stxtDensity.EditValueChanged, stxtHumidity.EditValueChanged
        With CType(sender, DevExpress.XtraEditors.SpinEdit)
            If Not CBool(pbc.Tag) Then
                r.Value = CDbl(.Value)
                Evaluate()
            End If
        End With
    End Sub
#End Region

    Private Sub lblNoFormula_VisibleChanged(sender As Object, e As EventArgs) Handles lblNoFormula.VisibleChanged
        Dim bool As Boolean = Not lblNoFormula.Visible
        pbc.Enabled = bool
        Label1.Visible = bool
        Label2.Visible = bool
        Label4.Visible = bool
        Label5.Visible = bool
        Label3.Visible = bool
        stxtDensity.Visible = bool
        stxtHumidity.Visible = bool
        txtWeight.Visible = bool
    End Sub

    Private Sub Tank_MouseClick(sender As Object, e As MouseEventArgs) Handles Tank.MouseClick, grp.Click, pbc.Click
        pnlDetail.Visible = Not pnlDetail.Visible
    End Sub

    Private Sub PanelControl1_VisibleChanged(sender As Object, e As EventArgs) Handles pnlDetail.VisibleChanged
        If pnlDetail.Visible Then
            stxtDensity.Focus()
        End If
    End Sub
    Private Sub stxtDensity_MouseEnter(sender As Object, e As EventArgs) Handles stxtDensity.MouseEnter, stxtHumidity.MouseEnter
        With CType(sender, DevExpress.XtraEditors.SpinEdit)
            .Focus()
            .SelectAll()
        End With
    End Sub
End Class
