Public Class frmChartProducts
    Private pCalendar As New Calendar

#Region " Common "
    Private Sub frmChartProducts_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmChartProducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillProducts()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillProducts()
        Me.ProductsTableAdapter.FillProducts(Me.DsSAMAX.Products)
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
        Dim FromDate As DateTime = pCalendar.ConvertToGregorian(txtFromDate.EditValue)
        Dim ToDate As DateTime = pCalendar.ConvertToGregorian(txtToDate.EditValue)

        Me.VrptProductsTableAdapter.FillProductsReport(Me.DsReports.vrptProducts, CInt(cmbProduct.EditValue), FromDate, ToDate)
        ChartControl4.Refresh()
    End Sub


End Class