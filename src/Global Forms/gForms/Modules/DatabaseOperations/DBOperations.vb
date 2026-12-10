Imports System.IO
Imports SharpAESCrypt.SharpAESCrypt

Public Class DBOperations
    Private Const EncryptionKey As String = "behrangmz"
    Private BackupFolder As String = String.Empty
    Private MySQLPath As String = String.Empty
    Private gzipPath As String = String.Empty
    Private _ApplicationName As String = String.Empty

#Region " Constructor "
    Public Sub New(CompanyName As String, ProductName As String)
        _ApplicationName = ProductName

        MySQLPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) & "\MySQL\MySQL Server 5.6\bin\"
        gzipPath = Application.StartupPath & "\"

        Dim RegKey As String = String.Format("HKEY_CURRENT_USER\Software\{0}\{1}\Paths", CompanyName, ProductName)
        BackupFolder = My.Computer.Registry.GetValue(RegKey, "DefaultBackupPath", Nothing)
        If BackupFolder Is Nothing Then
            My.Computer.Registry.CurrentUser.CreateSubKey(RegKey.Replace("HKEY_CURRENT_USER\", ""))
            BackupFolder = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) & "Backup"
            My.Computer.Registry.SetValue(RegKey, "DefaultBackupPath", BackupFolder)
        End If
        If BackupFolder IsNot Nothing AndAlso Not Directory.Exists(BackupFolder) Then
            Directory.CreateDirectory(BackupFolder)
        End If
    End Sub
#End Region

#Region " Backup "
    Public Sub Backup(Optional BackupName As String = "")
        Dim defaultBackupName As String = GenerateBackupName()
        Dim TempFileName As String = GenerateTemporaryFile(defaultBackupName, ".bak")
        Dim BackupFileName As String = BackupName
        If String.IsNullOrEmpty(BackupName) Then
            BackupFileName = String.Format("{0}\{1}", BackupFolder, AddFileExtension(defaultBackupName, ".ebk"))
        End If

        Dim s As ProcessStartInfo
        Dim Command As String = String.Format("""{0}mysqldump.exe""", MySQLPath)
        Dim Argument As String = String.Format(" -uroot -pmypas TarazDB -r ""{0}""", TempFileName)

        s = New ProcessStartInfo() With {.FileName = Command, .Arguments = Argument, .WindowStyle = ProcessWindowStyle.Hidden, .UseShellExecute = True}
        Process.Start(s).WaitForExit()

        Command = String.Format("""{0}gzip.exe""", gzipPath)
        Argument = String.Format("""{0}""", TempFileName)
        s = New ProcessStartInfo() With {.FileName = Command, .Arguments = Argument, .WindowStyle = ProcessWindowStyle.Hidden, .UseShellExecute = True}
        Process.Start(s).WaitForExit()

        TempFileName = AddFileExtension(TempFileName, ".gz")
        Encrypt(EncryptionKey, TempFileName, BackupFileName)

        My.Computer.FileSystem.DeleteFile(TempFileName, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
    End Sub
    Public Sub BackupDialog()
        Dim defaultBackupName As String = GenerateBackupName()
        Dim dlgSave As New SaveFileDialog() With {.Title = "تهیه نسخه پشتیبان", .FileName = defaultBackupName, .DefaultExt = "ebk", .Filter = "Backup Files|*.ebk", .RestoreDirectory = True}
        If dlgSave.ShowDialog() = DialogResult.OK Then
            Backup(dlgSave.FileName)
        End If
    End Sub

    Private Function GenerateBackupName() As String
        Dim pCalendar As New Calendar
        Return String.Format("MIZAN_{0}_{1}_{2}", _ApplicationName, pCalendar.CurrentDate.Replace("/", "-"), Strings.Left(pCalendar.CurrentTime.Replace(":", "-"), 5))
    End Function
#End Region
#Region " Restore "
    Public Sub Restore(Optional BackupName As String = "")
        Dim TempFileName As String = GenerateTemporaryFile("MIZAN.bak", ".gz")
        Dim BackupFileName As String = BackupName
        If String.IsNullOrEmpty(BackupName) Then
            BackupFileName = LastBackupFile() ' String.Format("{0}\{1}", BackupFolder, AddFileExtension(defaultBackupName, ".ebk"))
        End If

        Dim s As ProcessStartInfo

        Decrypt(EncryptionKey, BackupFileName, TempFileName)

        Dim Command As String = String.Format("""{0}gzip.exe""", gzipPath)
        Dim Argument As String = String.Format("-d ""{0}""", TempFileName)
        s = New ProcessStartInfo() With {.FileName = Command, .Arguments = Argument, .WindowStyle = ProcessWindowStyle.Hidden, .UseShellExecute = True}
        Process.Start(s).WaitForExit()

        TempFileName = TempFileName.Replace(".gz", "")
        Using proc As New Process
            With proc.StartInfo
                .FileName = "cmd.exe"
                .UseShellExecute = False
                .WorkingDirectory = MySQLPath
                .RedirectStandardInput = True
                .RedirectStandardOutput = True
                .CreateNoWindow = True
                .WindowStyle = ProcessWindowStyle.Hidden
            End With
            proc.Start()
            Dim myStreamWriter As StreamWriter = proc.StandardInput
            myStreamWriter.WriteLine(String.Format("mysql -uroot -pmypas TarazDB < ""{0}""", TempFileName))
            myStreamWriter.Close()
            proc.WaitForExit()
            proc.Close()
        End Using

        My.Computer.FileSystem.DeleteFile(TempFileName, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
    End Sub
    Public Sub RestoreDialog()
        Dim lastBackupName As String = LastBackupFile()
        Dim dlgOpen As New OpenFileDialog() With {.Title = "بازگردانی نسخه پشتیبان", .FileName = lastBackupName, .DefaultExt = "ebk", .Filter = "Backup Files|*.ebk", .RestoreDirectory = True}
        If dlgOpen.ShowDialog() = DialogResult.OK Then
            Restore(dlgOpen.FileName)
        End If
    End Sub

    Private Function LastBackupFile() As String
        Dim dir As New DirectoryInfo(BackupFolder)
        Dim files As FileInfo() = dir.GetFiles(String.Format("MIZAN_{0}*.ebk", _ApplicationName))
        Dim lastupdatefile As New List(Of FileInfo)
        Dim lastupdate As DateTime = DateTime.MinValue
        For Each File As FileInfo In files
            If File.LastAccessTime > lastupdate Then
                lastupdatefile.Add(File)
                lastupdate = File.LastAccessTime
            End If
        Next

        If lastupdatefile.Count = 0 Then
            Return Nothing
        End If
        Return lastupdatefile.Last().FullName
    End Function
#End Region

#Region " File Utilities "
    Private Function GenerateTemporaryFile(FileName As String, Extension As String) As String
        Dim Temp As String = AddFileExtension(FileName, Extension)

        Dim TempFileName As String = My.Computer.FileSystem.GetTempFileName()
        My.Computer.FileSystem.RenameFile(TempFileName, Temp)

        Return TempFileName.Replace(Path.GetFileName(TempFileName), Temp)
    End Function
    Private Function AddFileExtension(FileName As String, NewExtension As String) As String
        Dim extension As String = NewExtension
        If extension.StartsWith(".") Then
            extension = Strings.Right(extension, extension.Length - 1)
        End If
        Return String.Format("{0}.{1}", FileName, extension)
    End Function
#End Region

End Class
