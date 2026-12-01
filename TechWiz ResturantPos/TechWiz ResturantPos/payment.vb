Imports System.Data.SqlClient

Public Class payment



    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Sub reset()
        req.Text = "0"
        peyed.Text = "0"
        id.Text = "0"
        diff.Text = "0"
    End Sub
    Private Sub peyed_TextChanged(sender As Object, e As EventArgs) Handles peyed.TextChanged
        diff.Text = Val(req.Text) - Val(peyed.Text)
    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click
        Try
            If Val(peyed.Text) > Val(req.Text) * 2 Then


                MsgBox("لايمكن تسديد اكثر من قسطين معا", MsgBoxStyle.Critical, "Error")
                Exit Sub

            End If
            If Val(peyed.Text) = 0 Then
                MsgBox("لايمكن تسديد قسط بقيمة صفر ", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If
            If Val(diff.Text) = 0 Then
                con = New SqlConnection(cs)
                con.Open()

                Dim cb As String = "insert into payes3(bill_id,cust_id,payid,paydate,req_date,payed,min,pluse,reming) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9)"
                cmd = New SqlCommand(cb)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", bill_id.Text)
                cmd.Parameters.AddWithValue("@d2", cus_id.Text)
                cmd.Parameters.AddWithValue("@d3", id.Text)
                cmd.Parameters.AddWithValue("@d4", DateAndTime.Now)
                cmd.Parameters.AddWithValue("@d5", req_date.Value.Date)
                cmd.Parameters.AddWithValue("@d6", Val(peyed.Text))
                cmd.Parameters.AddWithValue("@d7", Val(0))
                cmd.Parameters.AddWithValue("@d8", Val(0))
                cmd.Parameters.AddWithValue("@d9", Val(reming.Text))
                cmd.ExecuteNonQuery()
                con.Close()

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText4 As String = "Update pay2 set payed='Yes' where id=@d1"
                ModClasses.cmd = New SqlCommand(cmdText4)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", id.Text)
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                ModFunc.LedgerSave(DateTime.Today, "كاش", Me.bill_id.Text, Name1.Text & "تسديد قيمة قسط للعميل ", 0D, Val(peyed.Text), "")


                Dim rpt As New paymentRPTMini
                Dim myConnection As SqlConnection
                Dim MyCommand1 As New SqlCommand()
                Dim myDA, myDA1, myDA2 As New SqlDataAdapter()
                Dim myDS As New DataSet 'The DataSet you created.
                myConnection = New SqlConnection(cs)
                MyCommand1.Connection = myConnection
                MyCommand1.CommandText = "SELECT * from Hotel"
                MyCommand1.CommandType = CommandType.Text

                myDA1.SelectCommand = MyCommand1
                myDA1.Fill(myDS, "Table2")
                rpt.SetDataSource(myDS)






                rpt.SetParameterValue("name", Name1.Text)
                rpt.SetParameterValue("req_date", req_date.Value.Date)
                rpt.SetParameterValue("pay_date", DateAndTime.Now.Date)
                rpt.SetParameterValue("req_amt", req.Text)
                rpt.SetParameterValue("payed_amt", peyed.Text)
                rpt.SetParameterValue("rem_amt", reming.Text)
                rpt.SetParameterValue("rem_count", (Val(remingc.Text)))


                frmReport.CrystalReportViewer1.ReportSource = rpt
                frmReport.ShowDialog()




            ElseIf Val(diff.Text) > 0 Then

                con = New SqlConnection(cs)
                con.Open()

                Dim cb As String = "insert into payes3(bill_id,cust_id,payid,paydate,req_date,payed,min,pluse,reming) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9)"
                cmd = New SqlCommand(cb)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", bill_id.Text)
                cmd.Parameters.AddWithValue("@d2", cus_id.Text)
                cmd.Parameters.AddWithValue("@d3", id.Text)
                cmd.Parameters.AddWithValue("@d4", DateAndTime.Now.Date)
                cmd.Parameters.AddWithValue("@d5", req_date.Value.Date)
                cmd.Parameters.AddWithValue("@d6", Val(peyed.Text))
                cmd.Parameters.AddWithValue("@d7", Math.Abs(Val(diff.Text)))
                cmd.Parameters.AddWithValue("@d8", Val(0))
                cmd.Parameters.AddWithValue("@d9", Val(reming.Text) + Val(diff.Text))
                cmd.ExecuteNonQuery()
                con.Close()

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText4 As String = "Update pay2 set payed='Yes' where id=@d1"
                ModClasses.cmd = New SqlCommand(cmdText4)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", id.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select id from pay2 where  id=@d1 and bill_id=@d2 "
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag11 As Boolean = ModClasses.rdr.Read()
                If flag11 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText44 As String = "Update pay2 set payed_count=payed_count + '" & Math.Abs(Val(diff.Text)) & "' where id=@d1 and bill_id=@d2 "
                    ModClasses.cmd = New SqlCommand(cmdText44)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)

                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                End If
                ModFunc.LedgerSave(DateTime.Today, "كاش", Me.bill_id.Text, Name1.Text & "تسديد قيمة قسط للعميل ", 0D, Val(peyed.Text), "")

                Dim rpt As New paymentRPT
                Dim myConnection As SqlConnection
                Dim MyCommand1 As New SqlCommand()
                Dim myDA, myDA1, myDA2 As New SqlDataAdapter()
                Dim myDS As New DataSet 'The DataSet you created.
                myConnection = New SqlConnection(cs)
                MyCommand1.Connection = myConnection
                MyCommand1.CommandText = "SELECT * from Hotel"
                MyCommand1.CommandType = CommandType.Text

                myDA1.SelectCommand = MyCommand1
                myDA1.Fill(myDS, "Table2")
                rpt.SetDataSource(myDS)






                rpt.SetParameterValue("name", Name1.Text)
                rpt.SetParameterValue("req_date", req_date.Value.Date)
                rpt.SetParameterValue("pay_date", DateAndTime.Now.Date)
                rpt.SetParameterValue("req_amt", req.Text)
                rpt.SetParameterValue("payed_amt", peyed.Text)
                rpt.SetParameterValue("rem_amt", Val(reming.Text) + Val(diff.Text))
                rpt.SetParameterValue("rem_count", (Val(remingc.Text)))


                frmReport.CrystalReportViewer1.ReportSource = rpt
                frmReport.ShowDialog()




            ElseIf Val(diff.Text) < 0 Then
                con = New SqlConnection(cs)
                con.Open()

                Dim cb As String = "insert into payes3(bill_id,cust_id,payid,paydate,req_date,payed,min,pluse,reming) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9)"
                cmd = New SqlCommand(cb)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", bill_id.Text)
                cmd.Parameters.AddWithValue("@d2", cus_id.Text)
                cmd.Parameters.AddWithValue("@d3", id.Text)
                cmd.Parameters.AddWithValue("@d4", DateAndTime.Now.Date)
                cmd.Parameters.AddWithValue("@d5", req_date.Value.Date)
                cmd.Parameters.AddWithValue("@d6", Val(peyed.Text))
                cmd.Parameters.AddWithValue("@d7", Val(0))
                cmd.Parameters.AddWithValue("@d8", Math.Abs(Val(diff.Text)))
                cmd.Parameters.AddWithValue("@d9", Val(reming.Text) - Val(diff.Text))

                cmd.ExecuteNonQuery()
                con.Close()


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText4 As String = "Update pay2 set payed='Yes' where id=@d1"
                ModClasses.cmd = New SqlCommand(cmdText4)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", id.Text)
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()





                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select id from pay2 where  id=@d1 and bill_id=@d2 "
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag11 As Boolean = ModClasses.rdr.Read()
                If flag11 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText44 As String = "Update pay2 set payed_count=payed_count - '" & Math.Abs(Val(diff.Text)) & "' where id=@d1 and bill_id=@d2 "
                    ModClasses.cmd = New SqlCommand(cmdText44)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)

                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                End If


                ModFunc.LedgerSave(DateTime.Today, "كاش", Me.bill_id.Text, Name1.Text & "تسديد قيمة قسط للعميل ", 0D, Val(peyed.Text), "")

                Dim rpt As New paymentRPT
                Dim myConnection As SqlConnection
                Dim MyCommand1 As New SqlCommand()
                Dim myDA, myDA1, myDA2 As New SqlDataAdapter()
                Dim myDS As New DataSet 'The DataSet you created.
                myConnection = New SqlConnection(cs)
                MyCommand1.Connection = myConnection
                MyCommand1.CommandText = "SELECT * from Hotel"
                MyCommand1.CommandType = CommandType.Text

                myDA1.SelectCommand = MyCommand1
                myDA1.Fill(myDS, "Table2")
                rpt.SetDataSource(myDS)






                rpt.SetParameterValue("name", Name1.Text)
                rpt.SetParameterValue("req_date", req_date.Value.Date)
                rpt.SetParameterValue("pay_date", DateAndTime.Now.Date)
                rpt.SetParameterValue("req_amt", req.Text)
                rpt.SetParameterValue("payed_amt", peyed.Text)
                rpt.SetParameterValue("rem_amt", Val(reming.Text) - Val(diff.Text))
                rpt.SetParameterValue("rem_count", (Val(remingc.Text)))


                frmReport.CrystalReportViewer1.ReportSource = rpt
                frmReport.ShowDialog()

            End If
            If Val(peyed.Text) = Val(req.Text) * 2 Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select id from pay2 where  id=@d1 and bill_id=@d2 "
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag11 As Boolean = ModClasses.rdr.Read()
                If flag11 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText44 As String = "Update pay2 set payed='Yes' where id=@d1 and bill_id=@d2 "
                    ModClasses.cmd = New SqlCommand(cmdText44)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Val(id.Text) + 1)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", bill_id.Text)

                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                End If
            End If

            MsgBox("تم الدفع بنجاح", MsgBoxStyle.Information, "Done")
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub
End Class