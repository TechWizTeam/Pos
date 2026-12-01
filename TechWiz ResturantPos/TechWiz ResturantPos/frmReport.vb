Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmReport
    Private s2 As String
    Private Sub MetroSetButton1_Click(sender As Object, e As EventArgs) Handles MetroSetButton1.Click
        Try
            Dim rpt As New ReportDocument()
            rpt = Me.CrystalReportViewer1.ReportSource
            'Dim exportOptions As New ExportOptions()
            'exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
            'exportOptions.ExportDestinationType = ExportDestinationType.DiskFile


            '' Set the file name and path
            'Dim fileName As String = System.IO.Directory.GetCurrentDirectory() & "\pdf\" & DateAndTime.Now.ToString("dd-MM-yyyy hh-mm-ss tt") & ".pdf"
            'exportOptions.DestinationOptions = New DiskFileDestinationOptions() With {.DiskFileName = fileName}

            '' Export the report to PDF
            'rpt.Export(exportOptions)
            Me.s2 = Conversions.ToString(ConnectionString.PrinterName)
            rpt.PrintOptions.PrinterName = Me.s2
            rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception

        End Try

    End Sub
End Class
