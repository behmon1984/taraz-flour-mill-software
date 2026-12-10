Imports System.Runtime.CompilerServices
Public Module CatchMessageExtenssion
    ''' <summary>
    ''' Extend MessageBox dialog. Show MessageBox that formatted for Exception with RegularMessage and ExceptionMessage.
    ''' </summary>
    ''' <param name="ExceptionMessage">Exception message from Ex.Message of Try-Catch block.</param>
    ''' <param name="Message">Regular message to describe main error cause.</param>
    ''' <param name="Caption">The text to display in the title bar of the message box.</param>
    ''' <returns>Standard DiaogResult.</returns>
    ''' <remarks>Call this function from Try-Cath block.</remarks>
    <Extension()>
    Public Function ShowExceptionMessage(ExceptionMessage As Exception, Message As String, Optional Caption As String = "خطا") As DialogResult
        Return MessageBox.Show(String.Format("{0}{1}{2}", Message, vbNewLine, ExceptionMessage.Message), Caption, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
    End Function

End Module
