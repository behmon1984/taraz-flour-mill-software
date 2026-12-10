Public Class frmMain
    Private _ping As Pinger

#Region " Common "
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles Me.Load

        txtIP.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "IP", "192.168.1.6")
        txtStartButton.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "StartButton", "002149")
        txtStopButton.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "StopButton", "002150")
        txtEmergStop.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "EmergStop", "002062")
        txtMotor.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "Motor", "001281")
        txtInZeroPoint.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "InZeroPoint", "002049")
        txtDownCounter.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "DownCounter", "408800")
        txtDiameter.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "Diameter", "28.65")
        txtLinearP1.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "LinearP1", "1.0232")
        txtLinearP2.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "LinearP2", "27.266")
        txtOffsetAdd.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "OffsetAdd", "0")
        txtOffsetSubset.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "OffsetSubset", "0")

        TabControl1.SelectedTab = tpMeasuring
        _ping = New Pinger(txtIP.Text)
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "IP", txtIP.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "StartButton", txtStartButton.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "StopButton", txtStopButton.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "EmergStop", txtEmergStop.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "Motor", txtMotor.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "InZeroPoint", txtInZeroPoint.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "DownCounter", txtDownCounter.Text)

        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "Diameter", txtDiameter.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "LinearP1", txtLinearP1.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "LinearP2", txtLinearP2.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "OffsetAdd", txtOffsetAdd.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "OffsetSubset", txtOffsetSubset.Text)

        End
    End Sub
#End Region

#Region " Settings "
    Private Sub txtIP_LostFocus(sender As Object, e As EventArgs) Handles txtIP.LostFocus
        ModbusTcpCom1.IPAddress = txtIP.Text
    End Sub
#End Region

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        If _ping.PingServer Then
            tmrPing.Start()
            btnConnect.Enabled = False
            Panel1.Enabled = True
        Else
            MessageBox.Show("خطا در برقراری ارتباط با دستگاه")
            btnConnect.Enabled = True
            Panel1.Enabled = False
        End If
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        ModbusTcpCom1.Write(txtStartButton.Text.PadLeft(6, "0"), 1)
        ModbusTcpCom1.Write(txtStopButton.Text.PadLeft(6, "0"), 0)
        tmrLatch.Start()
    End Sub
    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        ModbusTcpCom1.Write(txtStartButton.Text.PadLeft(6, "0"), 0)
        ModbusTcpCom1.Write(txtStopButton.Text.PadLeft(6, "0"), 1)
        tmrLatch.Start()
    End Sub

    Private Sub tmrPing_Tick(sender As Object, e As EventArgs) Handles tmrPing.Tick
        If CBool(ModbusTcpCom1.Read(txtEmergStop.Text.PadLeft(6, "0"))) Then
            biMeasuring.SelectColor3 = True
            lblStatus.Text = "خطا!"
        Else
            biMeasuring.SelectColor3 = False
            If CBool(ModbusTcpCom1.Read(txtMotor.Text.PadLeft(6, "0"))) Then
                biMeasuring.SelectColor2 = True
                lblStatus.Text = "در حال اندازه گیری"
            Else
                biMeasuring.SelectColor2 = False
                lblStatus.Text = String.Empty
            End If
        End If

        Dim Counter As Integer
        If CBool(ModbusTcpCom1.Read(txtInZeroPoint.Text.PadLeft(6, "0"))) Then
            ' In zero point
            Dim strCounter As String() = ModbusTcpCom1.Read(txtDownCounter.Text.PadLeft(6, "0"), 2)
            Counter = 65536 * strCounter(1) + strCounter(0)

            txtCounter.Text = Counter
            txtMeasured.Text = Counter * (CSng(txtDiameter.Text) * Math.PI / 3600) * CSng(txtLinearP1.Text) + CSng(txtLinearP2.Text) + CSng(txtOffsetAdd.Text) - CSng(txtOffsetSubset.Text)

            tmrPing.Stop()
            btnConnect.Enabled = True
            Panel1.Enabled = False
        End If
    End Sub

    Private Sub tmrLatch_Tick(sender As Object, e As EventArgs) Handles tmrLatch.Tick
        ModbusTcpCom1.Write(txtStartButton.Text.PadLeft(6, "0"), 0)
        ModbusTcpCom1.Write(txtStopButton.Text.PadLeft(6, "0"), 0)
        tmrLatch.Stop()
    End Sub


End Class