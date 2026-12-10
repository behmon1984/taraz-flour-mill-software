Public Class frmRptShifts
    Private pCalendar As New Calendar

#Region " Common "
    Private Sub frmRptShifts_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
#End Region

#Region " Filter "
    Private Sub btnFilter_Yesterday_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnFilter_Yesterday.ItemClick
        txtFromDate.EditValue = pCalendar.GetPersianYesterday
        txtToDate.EditValue = pCalendar.CurrentDate

        btnSearch.PerformClick()
    End Sub

    Private Sub btnFilter_LastWeek_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnFilter_LastWeek.ItemClick
        txtFromDate.EditValue = pCalendar.GetLastWeek
        txtToDate.EditValue = pCalendar.CurrentDate

        btnSearch.PerformClick()
    End Sub

    Private Sub btnFilter_LastMonth_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnFilter_LastMonth.ItemClick
        txtFromDate.EditValue = pCalendar.GetLastMonth
        txtToDate.EditValue = pCalendar.CurrentDate

        btnSearch.PerformClick()
    End Sub
#End Region
#Region " DateTime Modifiers "
    Private Sub txtDate_EditValueChanged(sender As Object, e As EventArgs) Handles txtFromDate.EditValueChanged, txtToDate.EditValueChanged
        CType(sender, DevExpress.XtraBars.BarEditItem).DateFormatter()
    End Sub
#End Region
    Private Sub btnSearch_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSearch.ItemClick
        Me.VrptShiftsTableAdapter.FillShiftsReport(Me.DsReports.vrptShifts, pCalendar.ConvertToGregorian(txtFromDate.EditValue), pCalendar.ConvertToGregorian(txtToDate.EditValue), False)
        Me.Vrpt_averagetimingTableAdapter.FillAveragePackingTime(Me.DsReports.vrpt_averagetiming, pCalendar.ConvertToGregorian(txtFromDate.EditValue), pCalendar.ConvertToGregorian(txtToDate.EditValue), False)

        
        lblMaxShift.Text = Stat_MaxShift()
        lblMinShift.Text = Stat_MinShift()
        lblAverageTime.Text = Stat_AverageTiming()
    End Sub
#Region " Stats "
    Private Function Stat_MaxShift() As String
        Dim ShiftName As String = String.Empty
        Dim result As String = String.Empty

        Using dt As dsReports.vrptShiftsDataTable = VrptShiftsTableAdapter.GetStat_MaxCount(pCalendar.ConvertToGregorian(txtFromDate.EditValue), pCalendar.ConvertToGregorian(txtToDate.EditValue), 0)
            If dt.Rows.Count > 0 Then
                For Each row As Data.DataRow In dt
                    ShiftName &= String.Format("{0} و ", row("ShiftName"))
                Next
                ShiftName = Strings.Left(ShiftName, ShiftName.Length - 3)
                result = String.Format("پرکارترین شیفت از تاریخ «{0}» تا تاریخ «{1}»، شیفت «{2}» به تعداد «{3}» کیسه می باشد.", txtFromDate.EditValue, txtToDate.EditValue, ShiftName, dt(0)("TotalBagCount"))
            End If
        End Using

        Return result
    End Function
    Private Function Stat_MinShift() As String
        Dim ShiftName As String = String.Empty
        Dim result As String = String.Empty

        Using dt As dsReports.vrptShiftsDataTable = VrptShiftsTableAdapter.GetStat_MinCount(pCalendar.ConvertToGregorian(txtFromDate.EditValue), pCalendar.ConvertToGregorian(txtToDate.EditValue), 0)
            If dt.Rows.Count > 0 Then
                For Each row As Data.DataRow In dt
                    ShiftName &= String.Format("{0} و ", row("ShiftName"))
                Next
                ShiftName = Strings.Left(ShiftName, ShiftName.Length - 3)
                result = String.Format("کم کارترین شیفت از تاریخ «{0}» تا تاریخ «{1}»، شیفت «{2}» به تعداد «{3}» کیسه می باشد.", txtFromDate.EditValue, txtToDate.EditValue, ShiftName, dt(0)("TotalBagCount"))
            End If
        End Using

        Return result
    End Function
    Private Function Stat_AverageTiming() As String
        Dim result As String = String.Empty

        Using dt As dsReports.vrpt_averagetimingDataTable = Vrpt_averagetimingTableAdapter.GetAveragePackingTime(pCalendar.ConvertToGregorian(txtFromDate.EditValue), pCalendar.ConvertToGregorian(txtToDate.EditValue), 0)
            Dim Time As TimeSpan
            For Each row As Data.DataRow In dt.Rows
                Time = row("TotalTime")
                result &= String.Format("متوسط زمان صرف شده برای هر کیسه از تاریخ «{0}» تا تاریخ «{1}» در شیفت «{2}» [جمعا به مدت {3} ساعت]، «{4}» ثانیه می باشد.{5}{6}", txtFromDate.EditValue, txtToDate.EditValue, row("ShiftName"), String.Format("{0}:{1}:{2}", Math.Floor(Time.TotalHours), Time.Minutes.ToString.PadLeft(2, "0"), Time.Seconds.ToString.PadLeft(2, "0")), row("AverageSecond"), vbNewLine, vbNewLine)
            Next
        End Using

        Return result
    End Function
#End Region

End Class