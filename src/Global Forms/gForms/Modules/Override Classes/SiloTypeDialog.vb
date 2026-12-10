Public Class SiloTypeDialog
    Inherits frmSilosType

    Public Sub New(ConnectionString As String)
        MyBase.New(ConnectionString)
    End Sub

    ''' <summary>
    ''' Minimum TabIndex of controls thats NotVisible OnLoadDialog.
    ''' </summary>
    ''' <value>Minimum control TabIndex.</value>
    Public WriteOnly Property DilogMaximumControlTabindex As Integer
        Set(value As Integer)
            MyBase.Tag = value
        End Set
    End Property

    ''' <summary>
    ''' Override Show event of SiloTypeForm and resize it to MinimumSize that sets in DesignTime and UnVisible not shown controls.
    ''' </summary>
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.Size = MyBase.MinimumSize
        For Each ctrl As Control In MyBase.Controls
            With ctrl
                If .MinimumSize.Width > 0 Then
                    .Size = .MinimumSize
                End If
                .Visible = .TabIndex <= MyBase.Tag
            End With
        Next

        MyBase.OnLoad(e)
    End Sub

End Class
