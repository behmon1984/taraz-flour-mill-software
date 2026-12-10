Imports System.Runtime.CompilerServices
Imports System.ComponentModel
Public Module CalendarExtenssion
    <System.Obsolete("Use DateFormatter instead.")> _
    <EditorBrowsable(EditorBrowsableState.Never)> _
    <Extension> _
    Public Sub DateModifyer(ByVal TextEdit As DevExpress.XtraBars.BarEditItem)
        DateFormatter(TextEdit)
    End Sub
    ''' <summary>
    ''' Extend DevExpress.BarEditItems. Format user entry PersianDate to xxxx/xx/xx format.
    ''' </summary>
    ''' <remarks>Call this procedure  from OnLostFocus.</remarks>
    <Extension()>
    Public Sub DateFormatter(ByVal TextEdit As DevExpress.XtraBars.BarEditItem)
        FormatDate(TextEdit.EditValue)
    End Sub
    <System.Obsolete("Use DateFormatter instead.")> _
    <EditorBrowsable(EditorBrowsableState.Never)> _
    <Extension> _
    Public Sub DateModifyer(ByVal TextEdit As DevExpress.XtraEditors.TextEdit)
        DateFormatter(TextEdit)
    End Sub
    ''' <summary>
    ''' Extend DevExpress.TextEdit. Format user entry PersianDate to xxxx/xx/xx format.
    ''' </summary>
    ''' <remarks>Call this procedure from OnLostFocus.</remarks>
    <Extension()>
    Public Sub DateFormatter(ByVal TextEdit As DevExpress.XtraEditors.TextEdit)
        FormatDate(TextEdit.EditValue)
    End Sub

    ''' <summary>
    ''' Format user entry PersianDate to xxxx/xx/xx format.
    ''' </summary>
    ''' <param name="OriginalText">Entered date by user.</param>
    ''' <returns>Formatted PersianDate</returns>
    Private Function FormatDate(OriginalText As String) As String
        If OriginalText = "" Then
            Return String.Empty
        End If

        Dim dateparts As String() = OriginalText.Split("/")
        If dateparts.Length <> 3 Then
            Return String.Empty
        End If

        If dateparts(0).Length = 2 Then
            dateparts(0) = "13" + dateparts(0)
        End If
        Return String.Format("{0}/{1}/{2}", dateparts(0), dateparts(1).PadLeft(2, "0"), dateparts(2).PadLeft(2, "0"))
    End Function
End Module
