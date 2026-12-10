Public Class frmSilos
    Private pCalendar As New Calendar
    Private Errors As ErrRef

#Region " Constructor "
    Private _ConnectionString As String = String.Empty
    Private _IsProduct As Boolean = True
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="ConnectionString"></param>
    ''' <param name="ShowSioType">Products = True. RawMaterials = False</param>
    ''' <remarks></remarks>
    Public Sub New(ConnectionString As String, IsProduct As Boolean, ShowSioType As Boolean)
        InitializeComponent()

        _ConnectionString = ConnectionString
        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        _IsProduct = IsProduct

        lblSiloType.Visible = ShowSioType
        cmbSiloType.Visible = ShowSioType
        colSiloTypeID.Visible = ShowSioType

        Errors = New ErrRef("gForms", "SilosErrors")
    End Sub
#End Region

#Region " Common "
    Private Sub frmSilos_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmSilos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillSiloTypes()
        Clear(ClearMode.ClearAll)
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear(ClearMode.ClearAll)
    End Sub

    Private Sub Clear(ClearMode As ClearMode)
        cmbProduct.EditValue = Nothing
        stxtSiloNumber.Value = 0
        cmbProduct.Focus()

        If ClearMode = ClearMode.ClearAll Then
            txtChangeDate.EditValue = pCalendar.CurrentDate
            txtChangeDate.Focus()

            FillProducts()
        End If

        FillSilos()
    End Sub
#End Region
#Region " Fill "
    Private Sub FillProducts()
        Me.ProductsTableAdapter.FillProducts(Me.DsSAMAX.Products, _IsProduct)
    End Sub
    Private Sub FillSilos()
        Me.SilosTableAdapter.FillSilos(Me.DsSAMAX.Silos, _IsProduct)
    End Sub
    Private Sub FillSiloTypes()
        Me.SiloTypesTableAdapter.Fill(Me.DsSAMAX.SiloTypes)
    End Sub
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not CheckValidation() Then
            Return
        End If

        Try
            SilosTableAdapter.InsertSilo(CInt(stxtSiloNumber.Value), pCalendar.ConvertToGregorian(txtChangeDate.EditValue), CInt(cmbProduct.EditValue), CInt(cmbSiloType.EditValue))
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2110))
        End Try

        ' Reload
        Clear(ClearMode.ClearPartialy)
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If Not pCalendar.TryParse(txtChangeDate.EditValue) Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2111)
        End If
        If Not cmbProduct.EditValue > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2112)
        End If
        If Not stxtSiloNumber.Value > 0 Then
            result = False
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = Errors.GetError(2113)
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            SilosTableAdapter.Update(DsSAMAX.Silos)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(Errors.GetError(2120))
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim Message As String() = {"با حذف سیلو تمام اطلاعات مربوط به آن سیلو حذف شده و قابل بازیابی نخواهد بود.", "جهت حذف تمام اطلاعات کلید Yes و جهت نگهداری اطلاعات کلید No را بفشارید."}
        Dim QuestionResult As DialogResult
        If xgvSilos.SelectedRowsCount > 0 Then
            QuestionResult = Message.Show3BQuestionBox()
            If QuestionResult = Windows.Forms.DialogResult.Cancel Then
                Return
            End If

            Dim SiloID As Integer = -1
            For Each index As Integer In xgvSilos.GetSelectedRows
                Try
                    SiloID = CInt(xgvSilos.GetRowCellValue(index, colSiloID))
                    Select Case QuestionResult
                        Case Windows.Forms.DialogResult.Yes
                            SilosTableAdapter.DeleteRestrict(SiloID)
                        Case Windows.Forms.DialogResult.No
                            SilosTableAdapter.DeletePermanent(SiloID)
                    End Select
                Catch ex As Exception
                    ex.ShowExceptionMessage(Errors.GetError(2130))
                    Exit For
                End Try
            Next

            Clear(ClearMode.ClearPartialy)
        End If
    End Sub
#End Region

#Region " DateTime Modifiers "
    Private Sub txtReceiptDate_LostFocus(sender As Object, e As EventArgs) Handles txtChangeDate.LostFocus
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
            ShowProductDialog(CType(sender, DevExpress.XtraEditors.LookUpEdit))
        End If
    End Sub

    ''' <summary>
    ''' Create and open dialog based on ProductDialog class and set LookupEdit.EditValue to last inserted ProductID.
    ''' </summary>
    ''' <param name="Lookup">DevExpress.LookupEdit control to set after insert.</param>
    Private Sub ShowProductDialog(ByVal Lookup As DevExpress.XtraEditors.LookUpEdit)
        Dim dlgProduct As New ProductDialog(_ConnectionString, _IsProduct, False) With {.DilogMaximumControlTabindex = 3, .StartPosition = FormStartPosition.CenterParent}
        If dlgProduct.ShowDialog() = Windows.Forms.DialogResult.OK Then
            FillProducts()
            Lookup.EditValue = dlgProduct.NewProductID
        End If
    End Sub
#End Region
#Region " SiloTypes "
    Private Sub cmbSiloType_DoubleClick(sender As Object, e As EventArgs) Handles cmbSiloType.DoubleClick
        ShowSiloTypeDialog(CType(sender, DevExpress.XtraEditors.LookUpEdit))
    End Sub
    Private Sub cmbSiloType_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbSiloType.KeyDown
        If e.KeyCode = Keys.F1 Then
            ShowSiloTypeDialog(CType(sender, DevExpress.XtraEditors.LookUpEdit))
        End If
    End Sub
    ''' <summary>
    ''' Create and open dialog based on SiloTypeDialog class and set LookupEdit.EditValue to last inserted SiloTypeID.
    ''' </summary>
    ''' <param name="Lookup">DevExpress.LookupEdit control to set after insert.</param>
    Private Sub ShowSiloTypeDialog(ByVal Lookup As DevExpress.XtraEditors.LookUpEdit)
        Dim dlgSiloType As New SiloTypeDialog(_ConnectionString) With {.DilogMaximumControlTabindex = 3, .StartPosition = FormStartPosition.CenterParent}
        If dlgSiloType.ShowDialog() = Windows.Forms.DialogResult.OK Then
            FillSiloTypes()
            Lookup.EditValue = dlgSiloType.NewSiloTypeID
        End If
    End Sub
#End Region
#End Region


End Class