Imports AdvancedHMIControls
Public Class rptToday
    Implements IFactorySpecifiedForms

    Private ping As Pinger
    Private pCalendar As New Calendar
    Private SettingLoader As New PLCSettings
    Private _ConnectionString As String = String.Empty
#Region " Constructor "
    Public Sub New(ConnectionString As String)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)
    End Sub
    Protected Sub LoadSettings() Implements IFactorySpecifiedForms.LoadPLCSettings
        Try
            SettingLoader.GenerateSettingsCollection()
        Catch ex As DllNotFoundException
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

#Region " Comm "
    Private Sub rptToday_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub rptToday_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSettings()
        With SettingLoader.PLCSettings
            ping = New Pinger(.StringBase("IP"))
            ModbusTcpCom1.IPAddress = .StringBase("IP")
        End With

        FillSilos()

        btnRefresh.PerformClick()
        tmrRefresh.Start()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillSilos()
        Dim Title As String = String.Empty
        Using adpt_silos As New dsSAMAXTableAdapters.vSilosProductsTableAdapter
            Dim dt_Silos As dsSAMAX.vSilosProductsDataTable = adpt_silos.GetSiloProducts(True)
            If dt_Silos.Rows.Count > 0 Then
                For Each row As DataRow In dt_Silos.Rows
                    Try
                        Title = String.Format("سیلو {0}{1}{2}", row("SiloNumber"), vbNewLine, row("ProductName"))
                        CType(Me.Controls.Find(String.Format("lblTitle_Machine{0}", row("SiloNumber")), True)(0), Label).Text = Title
                        CType(Me.Controls.Find(String.Format("lblTitle_Stock{0}", row("SiloNumber")), True)(0), Label).Text = Title
                        CType(Me.Controls.Find(String.Format("lblTitle_Sum{0}", row("SiloNumber")), True)(0), Label).Text = Title
                    Catch ex As Exception
                    End Try
                Next
            End If
        End Using
    End Sub
#End Region

#Region " Refresh "
    Private Sub tmrRefresh_Tick(sender As Object, e As EventArgs) Handles tmrRefresh.Tick
        btnRefresh.PerformClick()
    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If Not ping.PingServer Then
            Return
        End If

        Dim Count(2) As Object

        Dim ActiveSilo As String = ModbusTcpCom1.Read("404098")
        For i As Integer = 1 To 5
            CType(Me.Controls.Find(String.Format("lblTitle_Machine{0}", i), True)(0), Label).BackColor = IIf(i = CInt(ActiveSilo), Color.LightGreen, Color.LightGray)
            CType(Me.Controls.Find(String.Format("lblTitle_Stock{0}", i), True)(0), Label).BackColor = IIf(i = CInt(ActiveSilo), Color.LightGreen, Color.LightGray)
        Next
        Dim TopValves As String() = ModbusTcpCom1.Read("002099", 2)
        For i As Integer = 0 To 1
            CType(Me.Controls.Find(String.Format("lblLine{0}_Machine", i + 1), True)(0), Label).BackColor = IIf(CBool(TopValves(i)), Color.LightGreen, Color.LightGray)
            CType(Me.Controls.Find(String.Format("lblLine{0}_Stock", i + 1), True)(0), Label).BackColor = IIf(CBool(TopValves(i)), Color.LightGreen, Color.LightGray)
        Next


        Dim StockValves As String() = ModbusTcpCom1.Read("101055", 2)
        ' Load Line1 Machine-Counters & Stock-Counters
        Dim line As String() = ModbusTcpCom1.Read("404109", 51)
        For i As Integer = 1 To 5
            If tsShowMode.IsOn Then
                ' Show Mode = LastTime
                Count = {String.Format("{0}:{1}:{2}", line(6 + (i - 1) * 10), line(7 + (i - 1) * 10), line(8 + (i - 1) * 10)), String.Format("{0}:{1}:{2}", line(6 + (i - 1) * 10), line(7 + (i - 1) * 10), line(8 + (i - 1) * 10))}
            Else
                ' Show Mode = Count
                Count = {CInt(line(9 + (i - 1) * 10)), CInt(line(10 + (i - 1) * 10))}
            End If
            CType(Me.Controls.Find(String.Format("blblLine1_Machine{0}", i), True)(0), BasicLabel).Value = Count(0)
            CType(Me.Controls.Find(String.Format("blblLine1_Stock{0}", i), True)(0), BasicLabel).Value = Count(1)

            CType(Me.Controls.Find(String.Format("blblLine1_Machine{0}", i), True)(0), BasicLabel).BackColor = IIf(CBool(StockValves(0)) AndAlso i = CInt(ActiveSilo), Color.LightGreen, SystemColors.Control)
            CType(Me.Controls.Find(String.Format("blblLine1_Stock{0}", i), True)(0), BasicLabel).BackColor = IIf(Not CBool(StockValves(0)) AndAlso i = CInt(ActiveSilo), Color.LightGreen, SystemColors.Control)
        Next
        ' Load Line2 Machine-Counters & Stock-Counters
        line = ModbusTcpCom1.Read("404160", 51)
        For i As Integer = 1 To 5
            If tsShowMode.IsOn Then
                ' Show Mode = LastTime
                Count = {String.Format("{0}:{1}:{2}", line(6 + (i - 1) * 10), line(7 + (i - 1) * 10), line(8 + (i - 1) * 10)), String.Format("{0}:{1}:{2}", line(6 + (i - 1) * 10), line(7 + (i - 1) * 10), line(8 + (i - 1) * 10))}
            Else
                ' Show Mode = Count
                Count = {CInt(line(9 + (i - 1) * 10)), CInt(line(10 + (i - 1) * 10))}
            End If
            CType(Me.Controls.Find(String.Format("blblLine2_Machine{0}", i), True)(0), BasicLabel).Value = Count(0)
            CType(Me.Controls.Find(String.Format("blblLine2_Stock{0}", i), True)(0), BasicLabel).Value = Count(1)

            CType(Me.Controls.Find(String.Format("blblLine2_Machine{0}", i), True)(0), BasicLabel).BackColor = IIf(CBool(StockValves(1)) AndAlso CBool(StockValves(0)) AndAlso i = CInt(ActiveSilo), Color.LightGreen, SystemColors.Control)
            CType(Me.Controls.Find(String.Format("blblLine2_Stock{0}", i), True)(0), BasicLabel).BackColor = IIf((Not CBool(StockValves(1)) OrElse Not CBool(StockValves(0))) AndAlso i = CInt(ActiveSilo), Color.LightGreen, SystemColors.Control)
        Next

        ' Calculate sum of Machine-Counters
        Count = {0, 0}
        If Not tsShowMode.IsOn Then
            For i As Integer = 1 To 5
                Count(0) += CInt(CType(Me.Controls.Find(String.Format("blblLine1_Machine{0}", i), True)(0), BasicLabel).Value)
                Count(1) += CInt(CType(Me.Controls.Find(String.Format("blblLine2_Machine{0}", i), True)(0), BasicLabel).Value)
            Next
        End If
        CType(Me.Controls.Find("blblLine1_SumMachine", True)(0), BasicLabel).Value = Count(0)
        CType(Me.Controls.Find("blblLine2_SumMachine", True)(0), BasicLabel).Value = Count(1)
        ' Calculate sum of Stock-Counters
        Count = {0, 0}
        If Not tsShowMode.IsOn Then
            For i As Integer = 1 To 5
                Count(0) += CInt(CType(Me.Controls.Find(String.Format("blblLine1_Stock{0}", i), True)(0), BasicLabel).Value)
                Count(1) += CInt(CType(Me.Controls.Find(String.Format("blblLine2_Stock{0}", i), True)(0), BasicLabel).Value)
            Next
        End If
        CType(Me.Controls.Find("blblLine1_SumStock", True)(0), BasicLabel).Value = Count(0)
        CType(Me.Controls.Find("blblLine2_SumStock", True)(0), BasicLabel).Value = Count(1)


        ' Calculate sum of Machine-Counters for each Silos
        For i As Integer = 1 To 5
            If Not tsShowMode.IsOn Then
                Count(0) = CInt(CType(Me.Controls.Find(String.Format("blblLine1_Machine{0}", i), True)(0), BasicLabel).Value)
                Count(1) = CInt(CType(Me.Controls.Find(String.Format("blblLine2_Machine{0}", i), True)(0), BasicLabel).Value)
                CType(Me.Controls.Find(String.Format("blblSumMachine{0}", i), True)(0), BasicLabel).Value = Count(0) + Count(1)
            Else
                CType(Me.Controls.Find(String.Format("blblSumMachine{0}", i), True)(0), BasicLabel).Value = 0
            End If
        Next
        ' Calculate sum of Stock-Counters for each Silos
        For i As Integer = 1 To 5
            If Not tsShowMode.IsOn Then
                Count(0) = CInt(CType(Me.Controls.Find(String.Format("blblLine1_Stock{0}", i), True)(0), BasicLabel).Value)
                Count(1) = CInt(CType(Me.Controls.Find(String.Format("blblLine2_Stock{0}", i), True)(0), BasicLabel).Value)
                CType(Me.Controls.Find(String.Format("blblSumStock{0}", i), True)(0), BasicLabel).Value = Count(0) + Count(1)
            Else
                CType(Me.Controls.Find(String.Format("blblSumStock{0}", i), True)(0), BasicLabel).Value = 0
            End If
        Next
        ' Calculate sum of Silos-Counters
        For i As Integer = 1 To 5
            If Not tsShowMode.IsOn Then
                Count(0) = CInt(CType(Me.Controls.Find(String.Format("blblSumMachine{0}", i), True)(0), BasicLabel).Value)
                Count(1) = CInt(CType(Me.Controls.Find(String.Format("blblSumStock{0}", i), True)(0), BasicLabel).Value)
                CType(Me.Controls.Find(String.Format("blblTotalSum{0}", i), True)(0), BasicLabel).Value = Count(0) + Count(1)
            Else
                CType(Me.Controls.Find(String.Format("blblTotalSum{0}", i), True)(0), BasicLabel).Value = 0
            End If
        Next
        Count = {0, 0}
        For i As Integer = 1 To 5
            Count(0) += CInt(CType(Me.Controls.Find(String.Format("blblSumMachine{0}", i), True)(0), BasicLabel).Value)
            Count(1) += CInt(CType(Me.Controls.Find(String.Format("blblSumStock{0}", i), True)(0), BasicLabel).Value)
        Next
        CType(Me.Controls.Find("blblTotalMachine", True)(0), BasicLabel).Value = Count(0)
        CType(Me.Controls.Find("blblTotalStock", True)(0), BasicLabel).Value = Count(1)
        CType(Me.Controls.Find("blblGrandTotal", True)(0), BasicLabel).Value = Count(0) + Count(1)
    End Sub
#End Region


    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        StiReport1.RegData("UserData", StiUserData1)
        StiReport1.Load("Reports\Today.mrt")
        StiReport1.Show()
    End Sub

    Private Sub StiUserData1_GetData(sender As Object, e As Stimulsoft.Report.Dictionary.StiUserGetDataEventArgs) Handles StiUserData1.GetData
        If e.ColumnName.StartsWith("Title") Then
            e.Data = CType(Me.Controls.Find(String.Format("lbl{0}", e.ColumnName), True)(0), Label).Text
        ElseIf e.ColumnName = "Today" Then
            e.Data = pCalendar.CurrentDate
        Else
            e.Data = CType(Me.Controls.Find(String.Format("blbl{0}", e.ColumnName), True)(0), BasicLabel).Value
        End If
    End Sub
End Class