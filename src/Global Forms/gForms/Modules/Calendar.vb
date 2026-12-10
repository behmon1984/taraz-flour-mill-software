Imports System.Globalization

Public Class Calendar

    Private pcal As PersianCalendar
    Public MonthName() As String = {"فروردین", "ارديبهشت", "خرداد", "تير", "مرداد", "شهريور", "مهر", "آبان", "آذر", "دي", "بهمن", "اسفند"}
    Public Weekday() As String = {"دوشنبه", "سه شنبه", "چهارشنبه", "پنج شنبه", "جمعه", "شنبه", "یکشنبه"}

#Region " Properties "
    Public ReadOnly Property CurrentYear As String
        Get
            Return pcal.GetYear(Now)
        End Get
    End Property
    Public ReadOnly Property CurrentMonth As String
        Get
            Return pcal.GetMonth(Now)
        End Get
    End Property
    Public ReadOnly Property CurrentDay As String
        Get
            Return pcal.GetDayOfMonth(Now)
        End Get
    End Property
    Public ReadOnly Property CurrentDate As String
        Get
            Return String.Format("{0}/{1}/{2}", CurrentYear, CurrentMonth.PadLeft(2, "0"), CurrentDay.PadLeft(2, "0"))
        End Get
    End Property

    Public ReadOnly Property CurrentTime As String
        Get
            Return String.Format("{0}:{1}:{2}", Now.TimeOfDay.Hours.ToString.PadLeft(2, "0"), Now.TimeOfDay.Minutes.ToString.PadLeft(2, "0"), Now.TimeOfDay.Seconds.ToString.PadLeft(2, "0"))
        End Get
    End Property

    Public ReadOnly Property GetPersianYesterday As String
        Get
            Return ConvertToPesian(DateAdd(DateInterval.Day, -1, Now))
        End Get
    End Property

    Public ReadOnly Property GetLastWeek As String
        Get
            Return ConvertToPesian(Now.AddDays(-7))
        End Get
    End Property
    Public ReadOnly Property GetLastMonth As String
        Get
            Return ConvertToPesian(Now.AddDays(-30))
        End Get
    End Property
#End Region

    Public Sub New()
        pcal = New PersianCalendar
    End Sub

#Region " Convertion "
    Public Function ConvertToPesian(GregorianDate As DateTime) As String
        Dim result As String = String.Empty

        Try
            result = String.Format("{0}/{1}/{2}", pcal.GetYear(GregorianDate).ToString, pcal.GetMonth(GregorianDate).ToString.PadLeft(2, "0"), pcal.GetDayOfMonth(GregorianDate).ToString.PadLeft(2, "0"))
        Catch ex As Exception
        End Try

        Return result
    End Function
    Public Function ConvertToPesian(Year As Integer, Month As Integer, Day As Integer) As String
        Dim result As String = String.Empty

        If Not (Year = 0 OrElse Month = 0 OrElse Day = 0) Then
            Dim gdate As New Date(IIf(Year > 2000, Year, Year + 2000), Month, Day)
            result = ConvertToPesian(gdate)
        End If

        Return result
    End Function
    Public Function ConvertToGregorian(PersianDate As String) As DateTime
        Dim result As DateTime = Nothing
        If PersianDate = "" Then
            Return result
        End If
        Dim pdate As String() = PersianDate.Split("/")
        If pdate.Length < 3 Then
            Return result
        End If

        result = pcal.ToDateTime(pdate(0), pdate(1), pdate(2), 0, 0, 0, 0)

        Return result
    End Function
#End Region

#Region " Parse "
    Public Function TryParse(PersianDate As String) As Boolean
        Return Not ConvertToGregorian(PersianDate) = Nothing
    End Function

#End Region

End Class
