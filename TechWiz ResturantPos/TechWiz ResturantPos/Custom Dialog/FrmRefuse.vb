Imports System.Data.SqlClient

Public Class FrmRefuse
    Sub FillReson()
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(RefusedReson) FROM RepairInfo ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            Refused.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                Refused.Items.Add(drow(0).ToString())
            Next
            Refused.AutoCompleteMode = AutoCompleteMode.Suggest
            Refused.AutoCompleteSource = AutoCompleteSource.ListItems
            Refused.Text = ""
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnRefuse_Click(sender As Object, e As EventArgs) Handles btnRefuse.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText44 As String = "Delete from TempRepairOrdere where RepairID=@d1 "
            ModClasses.cmd = New SqlCommand(cmdText44)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()

            ModClasses.cmd.Parameters.AddWithValue("@d1", Label1.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()

            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText4 As String = "Delete from TempRepairInfo where RepairID=@d1 "
            ModClasses.cmd = New SqlCommand(cmdText4)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()

            ModClasses.cmd.Parameters.AddWithValue("@d1", Label1.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()



            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText42 As String = "Delete from OpenCase where RepairID=@d1 "
            ModClasses.cmd = New SqlCommand(cmdText42)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()


            ModClasses.cmd.Parameters.AddWithValue("@d1", Label1.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()

            ModClasses.con.Close()




            con = New SqlConnection(cs)
            con.Open()
            Dim cb22 As String = "Update RepairInfo set RefusedReson=@d2,RapairState='Refused' where RepairNo=@d1"
            cmd = New SqlCommand(cb22)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Label1.Text)
            cmd.Parameters.AddWithValue("@d2", Refused.Text)
            cmd.ExecuteReader()
            con.Close()




            con.Open()
            Dim cb2 As String = "insert into RepairRefuse(RepairID,Resone,Opratore,RefuseDate) VALUES (@d1,@d2,@d3,@d4)"
            cmd = New SqlCommand(cb2)
            cmd.Connection = con
            ' Prepare command for repeated execution
            cmd.Prepare()
            ' Data to be inserted
            cmd.Parameters.AddWithValue("@d1", Label1.Text)

            cmd.Parameters.AddWithValue("@d2", Refused.Text)

            cmd.Parameters.AddWithValue("@d3", lblUser.Text)
            cmd.Parameters.AddWithValue("@d4", DateAndTime.Now)
            cmd.ExecuteNonQuery()
            cmd.Parameters.Clear()
            con.Close()





            MsgBox("تم رفض الجهاز ", MsgBoxStyle.Information, "Done")
            FillReson()
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub
End Class