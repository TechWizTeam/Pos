Imports System.Data.SqlClient

Public Class frmReport2

    Private Sub frmReport2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try




            Dim rpt As New itemsmove 'The report you created.
            Dim myConnection As SqlConnection
            Dim MyCommand, MyCommand1 As New SqlCommand()
            Dim myDA, myDA1 As New SqlDataAdapter()
            Dim myDS As New DataSet 'The DataSet you created.
            myConnection = New SqlConnection(cs)
            MyCommand.Connection = myConnection
            MyCommand1.Connection = myConnection
            MyCommand.CommandText = "SELECT item,date,note,qty,stokqty,userid  FROM stoke_leager where item like '%" + TextBox1.Text + "%'  order by item"

            MyCommand1.CommandText = "SELECT * from Hotel"
            MyCommand.CommandType = CommandType.Text
            MyCommand1.CommandType = CommandType.Text
            myDA.SelectCommand = MyCommand
            myDA1.SelectCommand = MyCommand1
            myDA.Fill(myDS, "Table1")
            myDA1.Fill(myDS, "Table2")
            rpt.SetDataSource(myDS)
            rpt.SetParameterValue("P1", from.Text)
            rpt.SetParameterValue("P2", todate.Text)
            Me.CrystalReportViewer1.ReportSource = rpt
            Me.CrystalReportViewer1.Refresh()



        Catch ex As Exception

        End Try
    End Sub
End Class