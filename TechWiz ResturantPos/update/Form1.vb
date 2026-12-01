Imports System.IO
Imports System.Threading
Imports SharpCompress.Archives
Imports SharpCompress.Archives.SevenZip
Imports SharpCompress.Common

Public Class Update
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Timer1.Start()
    End Sub
    Sub InstallUpdate()
        Dim archivePath As String = System.IO.Directory.GetCurrentDirectory() & "\update.7z"
        Dim destFolder As String = System.IO.Directory.GetCurrentDirectory()

        Try

            For Each prog As Process In Process.GetProcesses
                If prog.ProcessName = "TechWiz MobileStorePos" Then
                    prog.Kill()

                End If

            Next
        Catch ex As Exception

        End Try
        ' Specify the path to the 7z archive and the destination folder
        ' ...

        ' Specify the path to the 7z archive and the destination folder
        Try

            Dim totalEntries As Integer = 0
            Dim CurrentProsses As Integer = 20

            ' Count the number of entries in the archive
            Using archive As SevenZipArchive = SevenZipArchive.Open(archivePath)
                For Each entry In archive.Entries
                    If Not entry.IsDirectory Then
                        totalEntries += 1
                    End If
                Next
            End Using

            ProgressBar1.Minimum = 0
            ProgressBar1.Maximum = totalEntries
            ProgressBar1.Value = 0
            ProgressBar1.Visible = True


            Dim thread As New Thread(Sub()
                                         ' Extract the archive
                                         Using archive As SevenZipArchive = SevenZipArchive.Open(archivePath)
                                             For Each entry In archive.Entries
                                                 If Not entry.IsDirectory Then
                                                     ' Update the progress bar

                                                     ' Extract the entry to the destination folder
                                                     Try
                                                         entry.WriteToDirectory(destFolder, New ExtractionOptions With {.ExtractFullPath = True, .Overwrite = True})
                                                     Catch ex As Exception

                                                     End Try
                                                     ProgressBar1.Invoke(Sub() ProgressBar1.Value = ProgressBar1.Value + 1)
                                                     CurrentProsses += 1
                                                     Label1.Invoke(Sub() Label1.Text = CurrentProsses & "%")
                                                 End If
                                             Next
                                         End Using

                                         ' Hide the progress bar
                                         ProgressBar1.Invoke(Sub() ProgressBar1.Visible = False)
                                         File.Delete(archivePath)

                                         MsgBox("Update complete.", MsgBoxStyle.Information, "Done")
                                         Process.Start("TechWiz MobileStorePos.exe")
                                         End
                                     End Sub)
            thread.Start()
        Catch ex As Exception

        End Try
        Try

        Catch ex As Exception

        End Try
        Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        InstallUpdate()
    End Sub
End Class