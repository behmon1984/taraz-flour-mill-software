Public Class frmSilosType
    Private Errors As ErrRef

#Region " Constructor "
    Public Sub New(ConnectionString As String)
        InitializeComponent()

        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        Errors = New ErrRef("gForms", "SilosTypeErrors")
    End Sub
#End Region

#Region " Properties "
    Private _SiloTypeID As Integer = Nothing
    ''' <summary>
    ''' Return ID of last inserted SiloType.
    ''' </summary>
    ''' <value></value>
    ''' <returns>Last inserted SiloTypeID.</returns>
    Public ReadOnly Property NewSiloTypeID As Integer
        Get
            Return _SiloTypeID
        End Get
    End Property
#End Region

#Region " Common "
    Private Sub frmSilosType_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmSilosType_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillSiloTypes()
        Clear()
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear()
    End Sub

    Private Sub Clear()
        txtTypeName.EditValue = String.Empty
        imgImage.Image = Nothing

        txtVariableTitle.EditValue = String.Empty
        txtVariableName.EditValue = String.Empty
        lbcVariables.Items.Clear()

        mtxtFormula.EditValue = String.Empty

        txtTypeName.Focus()
    End Sub
#End Region
#Region " Fill "
    ''' <summary>
    ''' Fill SiloTypeDataTable and return last inserted ID (Maximum SiloTypeID).
    ''' </summary>
    ''' <returns>Last inserted SiloTypeID.</returns>
    Private Function FillSiloTypes() As Integer
        Dim MaxSiloTypeID As Integer = -1

        Me.SiloTypesTableAdapter.Fill(Me.DsSAMAX.SiloTypes)
        If DsSAMAX.SiloTypes.Rows.Count > 0 Then
            MaxSiloTypeID = DsSAMAX.SiloTypes.Compute("MAX(SiloTypeID)", Nothing)
        End If
        Return MaxSiloTypeID
    End Function
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not CheckValidation() Then
            Return
        End If

        Try
            'SiloTypesTableAdapter.Insert()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2210))
        End Try

        ' Reload
        _SiloTypeID = FillSiloTypes()
        Clear()
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If txtTypeName.EditValue.ToString.Length = 0 Then
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2211)
            result = False
        End If
        If lbcVariables.ItemCount = 0 Then
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2212)
            result = False
        End If
        If mtxtFormula.EditValue.ToString.Length = 0 Then
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2213)
            result = False
        End If

        Dim UsedVariables As Boolean = True
        For i As Integer = 0 To lbcVariables.ItemCount - 1
            UsedVariables = UsedVariables AndAlso mtxtFormula.EditValue.ToString.Contains(lbcVariables.GetItemValue(i))
        Next
        If Not UsedVariables Then
            ReDim Preserve messages(messages.Length + 1)
            messages(UBound(messages) - 1) = Errors.GetError(22140)
            messages(UBound(messages)) = Errors.GetError(22141)
            result = False
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            SiloTypesTableAdapter.Update(DsSAMAX.SiloTypes)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2220))
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim Message As String() = {"با حذف نوع سیلو تمام اطلاعات مربوط به آن نوع سیلو حذف شده و قابل بازیابی نخواهد بود.", "جهت حذف تمام اطلاعات کلید Yes و جهت نگهداری اطلاعات کلید No را بفشارید."}
        Dim QuestionResult As DialogResult
        If xgvSiloTypes.SelectedRowsCount > 0 Then
            QuestionResult = Message.Show3BQuestionBox()
            If QuestionResult = Windows.Forms.DialogResult.Cancel Then
                Return
            End If

            Dim SiloTypeID As Integer = -1
            For Each index As Integer In xgvSiloTypes.GetSelectedRows
                Try
                    SiloTypeID = CInt(xgvSiloTypes.GetRowCellValue(index, colSiloTypeID))
                    Select Case QuestionResult
                        Case Windows.Forms.DialogResult.Yes
                            'SiloTypesTableAdapter.DeleteRestrict(ProductID)
                        Case Windows.Forms.DialogResult.No
                            'SiloTypesTableAdapter.DeletePermanent(ProductID)
                    End Select
                Catch ex As Exception
                    ex.ShowExceptionMessage(Errors.GetError(2230))
                    Exit For
                End Try
            Next

            FillSiloTypes()
        End If
    End Sub
#End Region

End Class