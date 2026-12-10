Public Class frmProducts
    Private _IsProduct As Boolean = True
    Private _ProductMessage As String() = {"محصول", "محصول(ات)", "محصولات"}
    Private Errors As ErrRef

#Region " Constructor "
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="ConnectionString"></param>
    ''' <param name="IsProduct">Products = True. RawMaterials = False</param>
    ''' <param name="ShowDensity"></param>
    Public Sub New(ConnectionString As String, IsProduct As Boolean, ShowDensity As Boolean)
        InitializeComponent()

        My.Settings.SetUserOverride(DefaultConnectionStringName, ConnectionString)

        _IsProduct = IsProduct
        If Not _IsProduct Then
            _ProductMessage = {"ماده اولیه", "ماده(مواد) اولیه", "مواد اولیه"}
        End If
        Me.Text = String.Format(Me.Text, _ProductMessage(2))
        GroupBox2.Text = String.Format(GroupBox2.Text, _ProductMessage(0))
        Label1.Text = String.Format(Label1.Text, _ProductMessage(0))
        GroupBox3.Text = String.Format(GroupBox3.Text, _ProductMessage(2))
        colProductName.Caption = String.Format(colProductName.Caption, _ProductMessage(0))

        lblDensity.Visible = ShowDensity
        stxtDensity.Visible = ShowDensity
        colDensity.Visible = ShowDensity

        Errors = New ErrRef("gForms", "ProductsErrors")
    End Sub
#End Region

#Region " Properties "
    Private _ProductID As Integer = Nothing
    ''' <summary>
    ''' Return ID of last inserted Product.
    ''' </summary>
    ''' <value></value>
    ''' <returns>Last inserted ProductID.</returns>
    Public ReadOnly Property NewProductID As Integer
        Get
            Return _ProductID
        End Get
    End Property
#End Region

#Region " Common "
    Private Sub frmProducts_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Close()
        End If
    End Sub
    Private Sub frmProducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillProducts()
        Clear()
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear()
    End Sub

    Private Sub Clear()
        txtProductName.EditValue = String.Empty
        stxtDensity.Value = 0

        txtProductName.Focus()
    End Sub
#End Region
#Region " Fill "
    ''' <summary>
    ''' Fill ProductDataTable and return last inserted ID (Maximum ProductID).
    ''' </summary>
    ''' <returns>Last inserted ProductID.</returns>
    Private Function FillProducts() As Integer
        Dim MaxProductID As Integer = -1

        Me.ProductsTableAdapter.FillProducts(Me.DsSAMAX.Products, _IsProduct)
        If DsSAMAX.Products.Rows.Count > 0 Then
            MaxProductID = DsSAMAX.Products.Compute("MAX(ProductID)", Nothing)
        End If
        Return MaxProductID
    End Function
#End Region

#Region " Insert, Update, Delete "
    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not CheckValidation() Then
            Return
        End If

        Try
            ProductsTableAdapter.Insert(txtProductName.EditValue, CDec(stxtDensity.Value), _IsProduct)
        Catch ex As Exception
            ex.ShowExceptionMessage(String.Format(Errors.GetError(2010), _ProductMessage(0)))
        End Try

        ' Reload
        _ProductID = FillProducts()
        Clear()
    End Sub
    Private Function CheckValidation() As Boolean
        Dim result As Boolean = True
        Dim messages As String() = {"لطفا خطاهای زیر را تصحیح کنید:", vbNewLine}

        If txtProductName.EditValue.ToString.Length = 0 Then
            ReDim Preserve messages(messages.Length)
            messages(UBound(messages)) = String.Format(Errors.GetError(2011), _ProductMessage(0))
            result = False
        End If

        If Not result Then
            messages.ShowWarningMessageBox("تصحیح خطاها")
        End If

        Return result
    End Function
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            ProductsTableAdapter.Update(DsSAMAX.Products)
            String.Format("{0}", "تغییرات ثبت شد.").ShowInfoMessageBox()
        Catch ex As Exception
            ex.ShowExceptionMessage(String.Format(Errors.GetError(2020), _ProductMessage(1)))
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim Message As String() = {String.Format("با حذف {0} تمام اطلاعات مربوط به آن {0} حذف شده و قابل بازیابی نخواهد بود.", _ProductMessage(0)), "جهت حذف تمام اطلاعات کلید Yes و جهت نگهداری اطلاعات کلید No را بفشارید."}
        Dim QuestionResult As DialogResult
        If xgvProducts.SelectedRowsCount > 0 Then
            QuestionResult = Message.Show3BQuestionBox()
            If QuestionResult = Windows.Forms.DialogResult.Cancel Then
                Return
            End If

            Dim ProductID As Integer = -1
            For Each index As Integer In xgvProducts.GetSelectedRows
                Try
                    ProductID = CInt(xgvProducts.GetRowCellValue(index, colProductID))
                    Select Case QuestionResult
                        Case Windows.Forms.DialogResult.Yes
                            ProductsTableAdapter.DeleteRestrict(ProductID)
                        Case Windows.Forms.DialogResult.No
                            ProductsTableAdapter.DeletePermanent(ProductID)
                    End Select
                Catch ex As Exception
                    ex.ShowExceptionMessage(String.Format(Errors.GetError(2030), _ProductMessage(2)))
                    Exit For
                End Try
            Next

            FillProducts()
        End If
    End Sub
#End Region

End Class