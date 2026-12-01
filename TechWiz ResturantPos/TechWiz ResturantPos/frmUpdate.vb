Imports System.Net

Public Class frmUpdate
    Private Sub frmUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub client_DownloadProgressChanged(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs)
        ' Calculate the progress percentage and update the progress bar
        Dim progressPercentage As Integer = CInt(Math.Round((CDbl(e.BytesReceived) / CDbl(e.TotalBytesToReceive)) * 100))
        MetroSetProgressBar1.Value = progressPercentage
        MetroSetProgressBar2.Value = progressPercentage
        MetroSetLabel1.Text = progressPercentage & "%"

    End Sub
    Private Sub client1_DownloadProgressChanged(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs)
        ' Calculate the progress percentage and update the progress bar
        Dim progressPercentage As Integer = CInt(Math.Round((CDbl(e.BytesReceived) / CDbl(e.TotalBytesToReceive)) * 100))
        MetroSetProgressBar1.Value = progressPercentage
        MetroSetLabel1.Text = progressPercentage & "%"

    End Sub
    Function Update(downloadLink As String, downloadLink1 As String)

        Try
            MetroSetLabel1.Text = ""

            Dim client As New WebClient()
            Dim client1 As New WebClient()
            AddHandler client1.DownloadProgressChanged, AddressOf client1_DownloadProgressChanged
            AddHandler client.DownloadProgressChanged, AddressOf client_DownloadProgressChanged

            client1.DownloadFileAsync(New Uri(downloadLink1), "update.exe")
            client.DownloadFileAsync(New Uri(downloadLink), "update.7z")
            Timer1.Start()

        Catch ex As Exception

        End Try
    End Function

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If MetroSetProgressBar2.Value = 100 Then
            Process.Start("update.exe")
            Timer1.Stop()
        End If
    End Sub
End Class