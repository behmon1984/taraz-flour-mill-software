Imports XMLDBManager
Public Class frmMeasuringProgress
    Implements IFactorySpecifiedForms

    Private ucCollection As New Dictionary(Of String, ucMinorLevelIndicator)
    Private Errors As ErrRef
    Private SettingLoader As New PLCSettings
    Private _ConnectionString As String = String.Empty
#Region " Constructor "
    Public Sub New(ConnectionString As String)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)
        Errors = New ErrRef("FlourSiloLM", "MeasuringProgressErrors")
    End Sub
    Sub LoadSettings() Implements IFactorySpecifiedForms.LoadPLCSettings
        Try
            SettingLoader.GenerateSettingsCollection()
        Catch ex As DllNotFoundException
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

#Region " Comm "
    Private Sub frmMeasuringProgress_Load(sender As Object, e As EventArgs) Handles Me.Load
        FillSilosParameters()

        Timer1.Start()
    End Sub
    Private Sub FillSilosParameters()
        Dim index As Integer = 0
        Try
            Using adpt As New dsSAMAXTableAdapters.SilosTableAdapter
                Dim dt As dsSAMAX.SilosDataTable = adpt.GetSilos
                If dt.Rows.Count > 0 Then
                    For Each row As DataRow In dt.Rows
                        Dim uc As New ucMinorLevelIndicator(My.Settings.ConnStr, row("SiloID"), True) With {.Name = String.Format("uc{0}", row("SiloID")), .Size = New Size(178, 297), .Location = New Point(0, 0)}
                        GroupBox1.Controls.Find(String.Format("Panel{0}", row("SiloNumber")), True)(0).Controls.Add(uc)
                        index += 1

                        ucCollection.Add(uc.Name, uc)
                        rndPosition.Add(rnd.Next(150, 500))
                    Next
                End If
            End Using
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError("0100"))
        End Try
    End Sub
#End Region

#Region " Random Numbers "
    Dim rnd As New Random
    Dim RememberSet As New HashSet(Of Integer)
    Dim rndPosition As New HashSet(Of Integer)
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim randomnumber As Integer
        With ucCollection
            randomnumber = rnd.Next(0, .Count)
            If RememberSet.Add(randomnumber) Then
                .ElementAt(randomnumber).Value.SetEndProgress(rndPosition(randomnumber))
            End If
        End With
    End Sub
#End Region

    
End Class