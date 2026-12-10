Imports System.IO.Ports
Imports System.Net.Sockets

Public Class frmMain_PEC
    Private _ping As Pinger
    Private Ports As String()
    Dim recivedBuffer(18) As Byte

#Region " Common "
    Sub GetSerialPortNames()
        Dim i As Integer = 0
        ReDim Ports(My.Computer.Ports.SerialPortNames.Count - 1)
        For Each sp As String In My.Computer.Ports.SerialPortNames
            Ports(i) = sp
            cmbSerialPorts.Items.Add(sp)
            i += 1
        Next
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles Me.Load
        GetSerialPortNames()

        txtIP.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "IP", "192.168.0.2")
        txtSocketPort.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "SocketPort", "9761")
        cmbSerialPorts.SelectedItem = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "SerialPort", "COM4")
        txtNetID.Text = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "NetID", "1")

        SerialPort1.PortName = cmbSerialPorts.SelectedItem

        TabControl1.SelectedTab = tpMeasuring
        _ping = New Pinger(txtIP.Text)
    End Sub
    Private Sub frmMain_PEC_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "IP", txtIP.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "SocketPort", txtSocketPort.Text)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "SerialPort", cmbSerialPorts.SelectedItem)
        My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Software\SPFCo.\Taraz", "NetID", txtNetID.Text)

        If SerialPort1.IsOpen Then SerialPort1.Close()
        clientSocket.Close()
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
#End Region

#Region " Settings "
    Private Sub rbEthernet_CheckedChanged(sender As Object, e As EventArgs) Handles rbEthernet.CheckedChanged
        GroupBox2.Enabled = rbEthernet.Checked
        btnConnect.Enabled = rbEthernet.Checked
        Panel1.Enabled = Not rbEthernet.Checked
        btnSocket.Visible = rbEthernet.Checked
        btnSerial.Visible = Not rbEthernet.Checked
    End Sub
    Private Sub rbSerial_CheckedChanged(sender As Object, e As EventArgs) Handles rbSerial.CheckedChanged
        GroupBox1.Enabled = rbSerial.Checked
    End Sub

    Private Sub cmbSerialPorts_LostFocus(sender As Object, e As EventArgs) Handles cmbSerialPorts.LostFocus
        SerialPort1.PortName = cmbSerialPorts.SelectedItem
    End Sub
#End Region

    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        If _ping.PingServer Then
            tmrPing.Start()
            btnConnect.Enabled = False
            Panel1.Enabled = True

            clientSocket.Connect(txtIP.Text, CInt(txtSocketPort.Text))
        Else
            MessageBox.Show("خطا در برقراری ارتباط با دستگاه")
            btnConnect.Enabled = True
            Panel1.Enabled = False
        End If
    End Sub

    Private Sub tmrPing_Tick(sender As Object, e As EventArgs) Handles tmrPing.Tick
        If Not _ping.PingServer Then
            biMeasuring.SelectColor3 = True
            lblStatus.Text = "خطا در ارتباط!"
        Else
            biMeasuring.SelectColor3 = False
        End If
    End Sub

#Region " read from Serial "
    Private Sub btnSerial_Click(sender As Object, e As EventArgs) Handles btnSerial.Click
        'btnStart.Enabled = False
        'btnStop.Enabled = True

        Dim sendBuffer As Byte() = {1, 0, 1}
        Try
            If Not SerialPort1.IsOpen Then
                SerialPort1.Open()
            End If
            SerialPort1.Write(sendBuffer, 0, 3)
            biMeasuring.SelectColor2 = True
            biMeasuring.SelectColor3 = False
            lblStatus.Text = "در حال اندازه گیری"

            ClearReceivedBuffer()
        Catch ex As Exception
            biMeasuring.SelectColor3 = True
            lblStatus.Text = "خطا در ارسال فرامین!"
        End Try
    End Sub

    Dim readCounter As Byte = 0
    Delegate Sub SetFromSerialCallback(DataOK As Boolean, bytes As Byte())
    Private Sub SerialPort1_DataReceived(sender As Object, e As SerialDataReceivedEventArgs) Handles SerialPort1.DataReceived
        Try
            Dim BytesToRead As Integer = SerialPort1.BytesToRead
            SerialPort1.Read(recivedBuffer, readCounter, BytesToRead)
            If readCounter = 0 AndAlso BytesToRead < 19 Then
                readCounter = BytesToRead
            Else
                readCounter = 0
                SetMeasurements(CRC(recivedBuffer), recivedBuffer)
            End If
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region " Read from Socket "
    Private clientSocket As New Socket(SocketType.Stream, ProtocolType.Tcp)
    Private Sub btnSocket_Click(sender As Object, e As EventArgs) Handles btnSocket.Click
        ClearReceivedBuffer()

        SendReceiveTest1(clientSocket)

    End Sub
    Public Shared Function SendReceiveTest1(ByVal server As Socket) As Integer
        Dim msg As Byte() = {49, 48, 49} ' System.Text.Encoding.UTF8.GetBytes("This is a test")
        Dim bytes(255) As Byte
        Try
            ' Blocks until send returns.
            Dim i As Integer = server.Send(msg)
            'Console.WriteLine("Sent {0} bytes.", i)

            '' Get reply from the server.
            'i = server.Receive(bytes)
            Return i
            'Console.WriteLine(Encoding.UTF8.GetString(bytes))
        Catch e As SocketException
            'Console.WriteLine("{0} Error code: {1}.", e.Message, e.ErrorCode)
            Return e.ErrorCode
        End Try

    End Function 'SendReceiveTest1
#End Region

    Private Function CRC(Bytes As Byte()) As Boolean
        Dim _crc As Integer = 0
        For i As Byte = 0 To UBound(Bytes) - 1
            _crc += Bytes(i)
        Next
        Return (_crc And 255) = Bytes(UBound(Bytes))
    End Function
    Private Sub SetMeasurements(DataOK As Boolean, bytes As Byte())
        If lblStatus.InvokeRequired Then
            Dim d As New SetFromSerialCallback(AddressOf SetMeasurements)
            Me.Invoke(d, New Object() {DataOK, bytes})
        Else
            If DataOK Then
                txtMeasured.Text = (bytes(2) * 256 + bytes(3)) / 1000

                biMeasuring.SelectColor2 = False
                lblStatus.Text = String.Empty
            Else
                biMeasuring.SelectColor3 = True
                lblStatus.Text = "خطا در خواندن پورت!"
            End If
        End If
    End Sub
    Private Sub ClearReceivedBuffer()
        For i As Byte = 0 To UBound(recivedBuffer)
            recivedBuffer(i) = 0
        Next
    End Sub


End Class