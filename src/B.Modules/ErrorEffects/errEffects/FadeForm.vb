Imports System.Windows.Forms
Public Class FadeForm

    Public Sub FadeIn(FormToFade As Form)
        For _FadeIn = 0.0 To 1.1 Step 0.1
            FormToFade.Opacity = _FadeIn
            FormToFade.Refresh()
            Threading.Thread.Sleep(50)
        Next
    End Sub
    Public Sub FadeOut(FormToFade As Form)
        For _FadeOut = 90 To 10 Step 10
            FormToFade.Opacity = _FadeOut / 100
            FormToFade.Refresh()
            Threading.Thread.Sleep(50)
        Next
    End Sub
End Class
