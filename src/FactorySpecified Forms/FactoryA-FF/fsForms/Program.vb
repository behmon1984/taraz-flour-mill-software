Public Class Program
    <STAThread()> _
    Public Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New frmMeasuringProgress(My.Settings.ConnStr))
    End Sub
End Class
