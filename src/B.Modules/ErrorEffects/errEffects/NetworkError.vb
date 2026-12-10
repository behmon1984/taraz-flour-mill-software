Imports Effets
Imports System.Windows.Forms
Public Class NetworkError

    Private _GroupBox As GroupBox
    Private _PictureBox As PictureBox

    Private Const _ErrorPictureBoxName As String = "pbNetworkError"
    Public ReadOnly Property ErrorPictureBoxName As String
        Get
            Return _ErrorPictureBoxName
        End Get
    End Property

#Region " Constructor "
    Public Sub New(Container As GroupBox, PictureBox As PictureBox)
        _GroupBox = Container
        _PictureBox = PictureBox
    End Sub
#End Region

    ''' <summary>
    ''' Show error picture (grayscaled, blured and combined with message).
    ''' </summary>
    ''' <param name="ErrorCounter">To skip error counting, send -1 to this parameter.</param>
    ''' <param name="Bitmap">Background picture to grayscale, blur and combine with error message when RaiseError.</param>
    ''' <remarks></remarks>
    Public Sub RaiseError(ByRef ErrorCounter As SByte, Optional Bitmap As Bitmap = Nothing)
        If ErrorCounter > -1 Then
            ErrorCounter += 1
            If ErrorCounter < MaxNetworkError Then
                Return
            End If

            ErrorCounter = 0
        End If

        Try
            Dim bmp As Bitmap = Bitmap
            If bmp Is Nothing Then
                bmp = Effets.Blur.Screenshot.TakeSnapshot(_PictureBox)
            End If
            BlurForm(bmp)
        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Show error picture (grayscaled, blured and combined with message).
    ''' </summary>
    ''' <param name="TimerToStop">Timer for stop before RaiseError to stop multi-send commands to PLC during show error.</param>
    ''' <param name="ErrorCounter">To skip error counting, send -1 to this parameter.</param>
    ''' <param name="Bitmap">Background picture to grayscale, blur and combine with error message when RaiseError.</param>
    ''' <remarks></remarks>
    Public Sub RaiseError(ByRef TimerToStop As Timer, ByRef ErrorCounter As SByte, Optional Bitmap As Bitmap = Nothing)
        TimerToStop.Stop()
        RaiseError(ErrorCounter, Bitmap)
        TimerToStop.Start()
    End Sub

#Region " Snapshot & Effects "
    Private Sub BlurForm(Bitmap As Bitmap)
        Dim bmpScreenShot As Bitmap = Bitmap
        Dim bmpGrayscale As Bitmap = Effets.Blur.Screenshot.ConvertToGray(bmpScreenShot)
        Effets.Blur.BitmapFilter.GaussianBlur(bmpGrayscale, 0)
        bmpGrayscale = Combine(bmpGrayscale, My.Resources.NetworkError)

        Dim pb As New PictureBox
        _GroupBox.Controls.Add(pb)
        With pb
            .Name = _ErrorPictureBoxName
            .Location = New Point(_PictureBox.Location.X, _PictureBox.Location.Y)
            .Size = New Size(bmpScreenShot.Width, bmpScreenShot.Height)

            .Image = bmpScreenShot
            .BringToFront()
        End With


        Dim windex As Integer = 0
        Dim hindex As Integer = 0
        Do
            For i As Integer = hindex To bmpScreenShot.Height - 1
                bmpScreenShot.SetPixel(windex, i, bmpGrayscale.GetPixel(windex, i))
            Next
            For j As Integer = windex To bmpScreenShot.Width - 1
                bmpScreenShot.SetPixel(j, hindex, bmpGrayscale.GetPixel(j, hindex))
            Next
            For i As Integer = hindex To bmpScreenShot.Height - 1
                bmpScreenShot.SetPixel(bmpScreenShot.Width - windex - 1, i, bmpGrayscale.GetPixel(bmpScreenShot.Width - windex - 1, i))
            Next
            For j As Integer = windex To bmpScreenShot.Width - 1
                bmpScreenShot.SetPixel(j, bmpScreenShot.Height - hindex - 1, bmpGrayscale.GetPixel(j, bmpScreenShot.Height - hindex - 1))
            Next

            windex += 1
            hindex += 1
            pb.Image = bmpScreenShot
            pb.Refresh()
            Application.DoEvents()
        Loop While hindex < bmpScreenShot.Height
    End Sub
    Private Function Combine(MainImage As Image, Overlay As Bitmap) As Image
        Dim g As Graphics = Graphics.FromImage(MainImage)
        g.DrawImage(Overlay, New Point((MainImage.Size.Width - Overlay.Width) / 2, (MainImage.Size.Height - Overlay.Height) / 2))

        Return MainImage
    End Function
#End Region

End Class
