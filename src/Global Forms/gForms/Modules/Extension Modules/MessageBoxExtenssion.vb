Imports System.Runtime.CompilerServices

Public Module MessageBoxExtenssion
    ''' <summary>
    ''' Show Warning MessageBox with OK-Button and Warning-Icon.
    ''' </summary>
    ''' <param name="Messages">Message array to describe main warning cause. Every array items parsed to new line.</param>
    ''' <param name="Caption">The text to display in the title bar of the message box.</param>
    ''' <returns>Standard DiaogResult.</returns>
    ''' <remarks>Call this function from String array variable.</remarks>
    <Extension()>
    Public Function ShowWarningMessageBox(ByVal Messages As String(), Optional Caption As String = Nothing) As DialogResult
        Dim message As String = String.Empty
        For Each msg As String In Messages
            message &= String.Format("{0}{1}", msg, vbNewLine)
        Next

        Return Show(message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Function
    ''' <summary>
    ''' Show Information MessageBox with OK-Button and Information-Icon.
    ''' </summary>
    ''' <param name="Message">Message to describe main error cause.</param>
    ''' <param name="Caption">The text to display in the title bar of the message box.</param>
    ''' <returns>Standard DiaogResult.</returns>
    ''' <remarks>Call this function from String variable.</remarks>
    <Extension()>
    Public Function ShowInfoMessageBox(ByVal Message As String, Optional Caption As String = "") As DialogResult
        Return Show(Message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Function
    ''' <summary>
    ''' Show 2Button Question MessageBox with YeasNo-Button and Question-Icon.
    ''' </summary>
    ''' <param name="Messages">Message array to describe main warning cause. Every array items parsed to new line.</param>
    ''' <param name="Caption">The text to display in the title bar of the message box.</param>
    ''' <returns>Standard DiaogResult.</returns>
    ''' <remarks>Call this function from String array variable.</remarks>
    <Extension()>
    Public Function Show2BQuestionBox(ByVal Messages As String(), Optional Caption As String = "", Optional DefaultButton As MessageBoxDefaultButton = MessageBoxDefaultButton.Button3) As DialogResult
        Dim message As String = String.Empty
        For Each msg As String In Messages
            message &= String.Format("{0}{1}", msg, vbNewLine)
        Next

        Return Show(message, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question, DefaultButton)
    End Function
    ''' <summary>
    ''' Show 3Button Question MessageBox with YeasNoCancel-Button and Question-Icon.
    ''' </summary>
    ''' <param name="Messages">Message array to describe main warning cause. Every array items parsed to new line.</param>
    ''' <param name="Caption">The text to display in the title bar of the message box.</param>
    ''' <returns>Standard DiaogResult.</returns>
    ''' <remarks>Call this function from String array variable.</remarks>
    <Extension()>
    Public Function Show3BQuestionBox(ByVal Messages As String(), Optional Caption As String = "", Optional DefaultButton As MessageBoxDefaultButton = MessageBoxDefaultButton.Button3) As DialogResult
        Dim message As String = String.Empty
        For Each msg As String In Messages
            message &= String.Format("{0}{1}", msg, vbNewLine)
        Next

        Return Show(message, Caption, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, DefaultButton)
    End Function

    ''' <summary>
    ''' Show RightToLeft MessageBox with Caption, Buttons, Icons, DefaultButtons.
    ''' </summary>
    ''' <param name="Message"></param>
    ''' <param name="Caption"></param>
    ''' <param name="Buttons"></param>
    ''' <param name="Icon"></param>
    ''' <param name="DefaultButton"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function Show(ByVal Message As String, Optional Caption As String = "", Optional Buttons As MessageBoxButtons = MessageBoxButtons.OK, Optional Icon As MessageBoxIcon = MessageBoxIcon.None, Optional DefaultButton As MessageBoxDefaultButton = MessageBoxDefaultButton.Button1) As DialogResult
        If Message.Length = 0 Then
            Return DialogResult.None
        End If

        Return MessageBox.Show(Message, Caption, Buttons, Icon, DefaultButton, MessageBoxOptions.RightAlign Or MessageBoxOptions.RtlReading)
    End Function
End Module
