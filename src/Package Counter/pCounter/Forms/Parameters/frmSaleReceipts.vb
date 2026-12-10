Imports XMLDBManager
Public Class frmSaleReceipts

    Private pCalendar As New Calendar
    Private Errors As New ErrRef("pCounter", "SaleReceiptsErrors")

#Region " Common "
    Private Sub frmSaleReceipts_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmSaleReceipts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Clear(ClearMode.ClearAll)
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear(ClearMode.ClearAll)
    End Sub

    Private Sub Clear(ClearMode As ClearMode)
        cmbProduct.EditValue = Nothing
        stxtCount.Value = 0
        cmbProduct.Focus()

        If ClearMode = ClearMode.ClearAll Then
            txtReceiptDate.EditValue = pCalendar.CurrentDate
            txtReceiptDate.Focus()

            FillProducts()
        End If

        FillReceipts()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillProducts()
        Me.ProductsTableAdapter.FillProducts(Me.DsSAMAX.Products)
    End Sub
    Private Sub FillReceipts()
        Me.SaleReceiptsTableAdapter.FillSaleReceipts(Me.DsSAMAX.SaleReceipts)
    End Sub
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not CheckValidation() Then
            Return
        End If

        Try
            SaleReceiptsTableAdapter.InsertSaleReceipt(pCalendar.ConvertToGregorian(txtReceiptDate.EditValue), CInt(cmbProduct.EditValue), CInt(stxtCount.Value))
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3210))
        End Try

        ' Reload
        Clear(ClearMode.ClearPartialy)
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If Not pCalendar.TryParse(txtReceiptDate.EditValue) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3211)
        End If
        If Not cmbProduct.EditValue > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3212)
        End If
        If Not stxtCount.Value > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3213)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            SaleReceiptsTableAdapter.Update(DsSAMAX.SaleReceipts)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3214))
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If xgvSaleReceipts.SelectedRowsCount > 0 AndAlso MessageBox.Show("آیا مایل به حذف حواله (های) انتخاب شده هستید؟", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
            For Each index As Integer In xgvSaleReceipts.GetSelectedRows
                Try
                    SaleReceiptsTableAdapter.DeleteSaleReceipt(CInt(xgvSaleReceipts.GetRowCellValue(index, colSaleID)))
                Catch ex As Exception
                    ex.ShowExceptionMessage(Errors.GetError(3215))
                    Exit For
                End Try
            Next

            Clear(ClearMode.ClearPartialy)
        End If
    End Sub
#End Region

#Region " DateTime Modifiers "
    Private Sub txtReceiptDate_LostFocus(sender As Object, e As EventArgs) Handles txtReceiptDate.LostFocus
        CType(sender, DevExpress.XtraEditors.TextEdit).DateFormatter()
    End Sub
#End Region

#Region " SubForms "
#Region " Products "
    Private Sub cmbProduct_DoubleClick(sender As Object, e As EventArgs) Handles cmbProduct.DoubleClick
        ShowProductDialog(CType(sender, DevExpress.XtraEditors.LookUpEdit))
    End Sub
    Private Sub cmbProduct_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbProduct.KeyDown
        If e.KeyCode = Keys.F1 Then
            FillProducts()
            ShowProductDialog(CType(sender, DevExpress.XtraEditors.LookUpEdit))
        End If
    End Sub

    ''' <summary>
    ''' Create and open dialog based on ProductDialog class and set LookupEdit.EditValue to last inserted ProductID.
    ''' </summary>
    ''' <param name="Lookup">DevExpress.LookupEdit control to set after insert.</param>
    Private Sub ShowProductDialog(ByVal Lookup As DevExpress.XtraEditors.LookUpEdit)
        Dim dlgProduct As New ProductDialog(My.Settings.samaxschConn, True, False) With {.DilogMaximumControlTabindex = 3, .StartPosition = FormStartPosition.CenterParent}
        If dlgProduct.ShowDialog(MainForm) = Windows.Forms.DialogResult.OK Then
            FillProducts()
            Lookup.EditValue = dlgProduct.NewProductID
        End If
    End Sub
#End Region
#End Region

End Class