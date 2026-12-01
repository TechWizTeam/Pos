Imports System.Data.SqlClient

Public Class edit_qty_recive
    Sub reset()
        TextBox1.Text = ""
        Label2.Text = ""
        Label3.Text = ""
        Label4.Text = ""
        Label5.Text = ""
        Label6.Text = ""
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
        Label10.Text = ""
        Label11.Text = ""
        Label12.Text = ""
        Label14.Text = ""

    End Sub
    Sub calc()
        Label14.Text = Val(TextBox1.Text) - Val(Label4.Text)
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click




        Try





            con = New SqlConnection(cs)
            con.Open()
            Dim cb222 As String = "Update transfare_Join set checked='modified',diff=@d1,Qty=@d2 where SP_ID=@d3 "
            cmd = New SqlCommand(cb222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Val(0))
            cmd.Parameters.AddWithValue("@d2", Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d3", Label16.Text)

            cmd.ExecuteReader()
            con.Close()


            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where id=1"

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs5 = rdr(0)
            rdr.Close()
            con.Close()

            con = New SqlConnection(cs5)
            con.Open()
            Dim cb11 As String = "insert into trans_edit_log(trans_id,item,old_qty,new_qty,diff,edit_user,old_user,date) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8)"
            cmd = New SqlCommand(cb11)
            cmd.Connection = con
            ' Prepare command for repeated execution
            cmd.Prepare()
            ' Data to be inserted

            cmd.Parameters.AddWithValue("@d1", Label2.Text)
            cmd.Parameters.AddWithValue("@d2", Label3.Text)
            cmd.Parameters.AddWithValue("@d3", Val(Label4.Text))
            cmd.Parameters.AddWithValue("@d4", Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d5", Val(Label4.Text) - Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d6", frmLogin.UserID.Text)
            cmd.Parameters.AddWithValue("@d7", Label17.Text)
            cmd.Parameters.AddWithValue("@d8", DateAndTime.Now)


            cmd.ExecuteNonQuery()
            cmd.Parameters.Clear()


            con.Close()


            If Label14.Text > 0 Then
                con = New SqlConnection(cs5)
                con.Open()
                Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty + " & Math.Abs(Val(Label14.Text)) & " where Dish=@d1"
                cmd = New SqlCommand(cb32)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", Label3.Text)
                cmd.ExecuteReader()
                con.Close()
            ElseIf Label14.Text < 0 Then
                con = New SqlConnection(cs5)
                con.Open()
                Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty - " & Math.Abs(Val(Label14.Text)) & " where Dish=@d1"
                cmd = New SqlCommand(cb32)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", Label3.Text)
                cmd.ExecuteReader()
                con.Close()

            End If


            MsgBox("تم التعديل بنجاح", MsgBoxStyle.Information, "Done")
            Me.Close()








        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try



    End Sub
    Sub auto()
        Try
            stid.Text = GenerateID1()


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
    Private Function GenerateID1() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM Stock_Store ORDER BY ST_ID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("ST_ID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        calc()
    End Sub
End Class