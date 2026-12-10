Imports XMLDBManager
Public Class frmShiftSetting
    Private pCalendar As New Calendar
    Private Errors As New ErrRef("pCounter", "ShiftSettingErrors")

#Region " Common "
    Private Sub frmShiftSetting_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmShiftSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using SettingLoader As New XMLDBManager.PLCSettings
            SettingLoader.GenerateSettingsCollection()
            stxtLineNumber.Properties.MaxValue = SettingLoader.PLCSettings.IntegerBase("LineCount")
        End Using

        Clear(ClearMode.ClearAll)
    End Sub
    Private Sub Clear(ClearMode As ClearMode)
        txtShiftName.EditValue = String.Empty
        txtShiftName.Focus()

        If ClearMode = ClearMode.ClearAll Then
            txtChangeDate.EditValue = pCalendar.CurrentDate
            txtStartTime.EditValue = "00:00"
        End If

        FillShifts()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillShifts()
        Me.ShiftsTableAdapter.FillShifts(Me.DsSAMAX.Shifts)
    End Sub
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsertShift_Click(sender As Object, e As EventArgs) Handles btnInsertShift.Click
        If Not CheckValidation() Then
            Return
        End If

        ' Insert
        Try
            Dim StartTime As New TimeSpan(Strings.Left(txtStartTime.EditValue, 2), Strings.Right(txtStartTime.EditValue, 2), 0)
            Dim EndTime As New TimeSpan(Strings.Left(txtEndTime.EditValue, 2), Strings.Right(txtEndTime.EditValue, 2), 59)
            ShiftsTableAdapter.InsertShift(txtShiftName.EditValue, StartTime, EndTime, pCalendar.ConvertToGregorian(txtChangeDate.EditValue), CInt(stxtLineNumber.Value))

            ShiftsTableAdapter.DisableAllShifts()
            String.Format("{0}{1}{2}", "تمامی شیفت ها بطور پیش فرض غیرفعال شدند.", vbNewLine, "شیفت های مورد نظر را فعال کرده و دکمه ثبت تغییرات را بفشارید.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3010))
            Return
        End Try
        ' Reload 
        txtStartTime.EditValue = txtEndTime.EditValue
        Clear(ClearMode.ClearPartialy)
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        Dim parse_time As TimeSpan = Nothing

        If Not pCalendar.TryParse(txtChangeDate.EditValue) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3011)
        End If
        If Not txtShiftName.EditValue.ToString.Length > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3012)
        End If
        If Not TimeSpan.TryParse(txtStartTime.EditValue, parse_time) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3013)
        End If
        If Not TimeSpan.TryParse(txtEndTime.EditValue, parse_time) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3014)
        End If
        If stxtLineNumber.Value < 1 OrElse stxtLineNumber.Value > My.Settings.LineCount Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(3015)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            ShiftsTableAdapter.Update(DsSAMAX.Shifts)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(3020))
        End Try

        Clear(ClearMode.ClearAll)
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim Message As String() = {"با حذف شیفت کاری تمام اطلاعات مربوط به آن شیفت کاری حذف شده و قابل بازیابی نخواهد بود.", "جهت حذف تمام اطلاعات کلید Yes و جهت نگهداری اطلاعات کلید No را بفشارید."}
        Dim QuestionResult As DialogResult
        If xlvShifts.SelectedRowsCount > 0 Then
            QuestionResult = Message.Show3BQuestionBox()
            If QuestionResult = Windows.Forms.DialogResult.Cancel Then
                Return
            End If

            Dim ShiftId As Integer = -1
            For Each index As Integer In xlvShifts.GetSelectedRows
                Try
                    ShiftId = CInt(xlvShifts.GetRowCellValue(index, colShiftID))
                    Select Case QuestionResult
                        Case Windows.Forms.DialogResult.Yes
                            ShiftsTableAdapter.DeleteRestrict(ShiftId)
                        Case Windows.Forms.DialogResult.No
                            ShiftsTableAdapter.DeletePermanent(ShiftId)
                    End Select
                Catch ex As Exception
                    ex.ShowExceptionMessage(Errors.GetError(3030))
                    Exit For
                End Try
            Next

            Clear(ClearMode.ClearAll)
        End If
    End Sub
#End Region

#Region " Update PLC "
    Private Sub btnMoveToPLC_Click(sender As Object, e As EventArgs) Handles btnMoveToPLC.Click
        If Not IsAnyActiveShift() Then
            Errors.GetError(3040).ShowInfoMessageBox()
            Return
        End If

        Dim ShiftNo As Integer = 0
        Dim LineNo As Integer = 0
        Dim Shifts As New Dictionary(Of String, XMLDBManager.PLCShiftsStructure)

        Dim dt_shifts As dsSAMAX.ShiftsDataTable = ShiftsTableAdapter.GetShiftsToMovePLC()
        For i As Integer = 0 To dt_shifts.Rows.Count - 1
            Dim shiftDefs As XMLDBManager.PLCShiftsStructure
            If LineNo = dt_shifts(i)("LineNumber") Then
                ShiftNo += 1
            Else
                LineNo = dt_shifts(i)("LineNumber")
                ShiftNo = 1
            End If
            With shiftDefs
                .LineNo = LineNo
                .ShiftID = dt_shifts(i)("ShiftID")
                .ShiftNo = ShiftNo
                .StartRange.Hour = dt_shifts(i)("StartTime").ToString.Split(":")(0)
                .StartRange.Minute = dt_shifts(i)("StartTime").ToString.Split(":")(1)
                .StartRange.Second = 0
                .EndRange.Hour = dt_shifts(i)("EndTime").ToString.Split(":")(0)
                .EndRange.Minute = dt_shifts(i)("EndTime").ToString.Split(":")(1)
                .EndRange.Second = dt_shifts(i)("EndTime").ToString.Split(":")(2)
            End With
            Shifts.Add(shiftDefs.LineNo.ToString & shiftDefs.ShiftNo.ToString, shiftDefs)
        Next
        Dim ShiftDef As New ShiftDefinitions(Shifts)
        Try
            If ShiftDef.MoveShiftsToPLC Then
                String.Format("انتقال با موفقیت انجام شد.").ShowInfoMessageBox()
            End If
        Catch ex As Exception
            ex.ShowExceptionMessage("")
        End Try
    End Sub
#End Region

#Region " DateTime Modifiers "
    Private Sub txtStartTime_EditValueChanged(sender As Object, e As EventArgs) Handles txtStartTime.EditValueChanged
        If txtStartTime.EditValue = "" OrElse Not txtStartTime.EditValue.ToString.Contains(":") Then
            Return
        End If
        Dim time As String() = txtStartTime.EditValue.ToString.Split(":")
        If time.Length < 2 OrElse time(UBound(time)) = "" Then
            Return
        End If
        txtEndTime.EditValue = Strings.Left(DateAdd(DateInterval.Hour, 8, New DateTime(1, 1, 1, time(0), time(1), 0)).TimeOfDay.ToString, 5)
    End Sub
#End Region

    Private Function IsAnyActiveShift() As Boolean
        Dim IsAnyEnabledShift As Boolean = False

        FillShifts()
        For i As Integer = 0 To xlvShifts.RowCount - 1
            IsAnyEnabledShift = IsAnyEnabledShift OrElse xlvShifts.GetRowCellValue(i, colEnabled)
        Next
        Return IsAnyEnabledShift
    End Function

End Class