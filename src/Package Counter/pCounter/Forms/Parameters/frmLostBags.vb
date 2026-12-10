Imports XMLDBManager
Public Class frmLostBags
    Private pCalendar As New Calendar
    Private Errors As New ErrRef("pCounter", "LostBagsErrors")

#Region " Common "
    Private Sub frmLostBags_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmLostBags_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillLoastBags()
        Clear(ClearMode.ClearAll)
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear(ClearMode.ClearAll)
    End Sub

    Private Sub Clear(ClearMode As ClearMode)
        stxtCount.Value = 0
        stxtCount.Focus()

        If ClearMode = ClearMode.ClearAll Then
            txtLostDate.EditValue = pCalendar.CurrentDate
            txtLostDate.Focus()
        End If
    End Sub
#End Region
#Region " Fill "
    Private Sub FillLoastBags()
        Me.LostBagsTableAdapter.Fill(Me.DsSAMAX.LostBags)
    End Sub
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not CheckValidation() Then
            Return
        End If

        Try
            LostBagsTableAdapter.InsertLostBag(pCalendar.ConvertToGregorian(txtLostDate.EditValue), CInt(stxtCount.Value))
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3110))
        End Try

        ' Reload
        FillLoastBags()
        Clear(ClearMode.ClearPartialy)
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If Not pCalendar.TryParse(txtLostDate.EditValue) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3111)
        End If
        If Not stxtCount.Value > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3112)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            LostBagsTableAdapter.Update(DsSAMAX.LostBags)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3113))
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If xgvLostBags.SelectedRowsCount > 0 AndAlso MessageBox.Show("آیا مایل به حذف خطا(های) انتخاب شده هستید؟", "", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
            For Each index As Integer In xgvLostBags.GetSelectedRows
                Try
                    LostBagsTableAdapter.DeleteLostBag(Int(xgvLostBags.GetRowCellValue(index, colLostID)))
                Catch ex As Exception
                    ex.ShowExceptionMessage(Errors.GetError(3114))
                    Exit For
                End Try
            Next

            FillLoastBags()
        End If
    End Sub
#End Region

#Region " DateTime Modifiers "
    Private Sub txtReceiptDate_LostFocus(sender As Object, e As EventArgs) Handles txtLostDate.LostFocus
        CType(sender, DevExpress.XtraEditors.TextEdit).DateFormatter()
    End Sub
#End Region

End Class