Public Class EvalFunctions

#Region " Operators "
    Public Function Exp(ByVal power As Double) As Double
        Return Math.Exp(power)
    End Function
    Public Function Sqrt(ByVal value As Double) As Double
        Return Math.Sqrt(value)
    End Function
    Public Function Power(ByVal v As Double, ByVal e As Double) As Double
        Return Math.Pow(v, e)
    End Function
    Public Function [Mod](ByVal x As Double, ByVal y As Double) As Double
        Return x Mod y
    End Function
#End Region

#Region " Math "
    Public Function Sin(ByVal value As Double) As Double
        Return Math.Sin(value)
    End Function
    Public Function Cos(ByVal value As Double) As Double
        Return Math.Cos(value)
    End Function
    Public Function Abs(ByVal value As Double) As Double
        Return Math.Abs(value)
    End Function
    Public Function Round(ByVal value As Double) As Double
        Return Math.Round(value)
    End Function
    Public Function Min(values As Double()) As Double
        Dim minimum As Double = values(0)
        For Each Val As Double In values
            minimum = Math.Min(minimum, Val)
        Next
        Return minimum
    End Function
    Public Function Max(values As Double()) As Double
        Dim maximum As Double = values(0)
        For Each Val As Double In values
            maximum = Math.Max(maximum, Val)
        Next
        Return maximum
    End Function
#End Region

#Region " Number Convertion "
    Public Function Int(ByVal value As Object) As Integer
        Return Convert.ToInt32(value)
    End Function
    Public Function Dec(ByVal value As Object) As Double
        Return Convert.ToDecimal(value)
    End Function
#End Region

#Region " Constants "
    Public ReadOnly Pi As Double = Math.PI

#End Region

#Region " Silo's Dynamic Variables"
#Region " Silo "
    Public SiloVariables As New Dictionary(Of String, Double)
    Public Function FillSiloVariables(VariableName As String, Value As Double) As Boolean
        If SiloVariables.ContainsKey(VariableName) Then
            SiloVariables(VariableName) = Value
        Else
            SiloVariables.Add(VariableName, Value)
        End If

        Return True
    End Function
    Public Function FillSiloVariables(VariablesDescription As String) As Boolean
        Dim variables As String() = VariablesDescription.Split(",")
        Dim var As String()
        For Each vars As String In variables
            var = vars.Split(":")
            FillSiloVariables(var(0), CDbl(var(1)))
        Next

        Return True
    End Function
    Public Function Silo(VariableName As String) As Double
        If SiloVariables.ContainsKey(VariableName) Then
            Return SiloVariables(VariableName)
        Else
            Return 0
        End If
    End Function
#End Region
#Region " Material "
    Public MaterialVariables As New Dictionary(Of String, Double)
    Public Function FillMaterialVariables(VariableName As String, Value As Double) As Boolean
        If MaterialVariables.ContainsKey(VariableName) Then
            MaterialVariables(VariableName) = Value
        Else
            MaterialVariables.Add(VariableName, Value)
        End If

        Return True
    End Function
    Public Function FillMaterialVariables(VariablesDescription As String) As Boolean
        Dim variables As String() = VariablesDescription.Split(",")
        Dim var As String()
        For Each vars As String In variables
            var = vars.Split(":")
            FillMaterialVariables(var(0), 0)
        Next

        Return True
    End Function
    Public Function Material(VariableName As String) As Double
        If MaterialVariables.ContainsKey(VariableName) Then
            Return MaterialVariables(VariableName)
        Else
            Return 0
        End If
    End Function
#End Region

    Public _MeasuredPoint As Double = 0
    Public Property MeasuredPoint As Double
        Get
            Return _MeasuredPoint
        End Get
        Set(value As Double)
            _MeasuredPoint = value
        End Set
    End Property
#End Region

End Class
