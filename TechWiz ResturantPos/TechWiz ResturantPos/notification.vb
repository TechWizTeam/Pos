Imports System.Data.SqlClient

Public Class notification_data
    Private Sub notification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reset()
    End Sub
    Sub reset()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""

        GetData()
        GetData2()
    End Sub

    Public Sub GetData()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where state='False' order by read_date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub GetData2()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where state='True' order by read_date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw2.Rows.Clear()
            While (rdr.Read() = True)
                dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub dgw_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellClick

    End Sub

    Private Sub dgw_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgw.CellMouseClick
        For Each obj As Object In Me.dgw.SelectedRows

            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)

            If dataGridViewRow.Cells(11).Value = True Then
                MsgBox("Yes")

            End If


        Next
    End Sub

    Private Sub تحديدكمقروءةToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles تحديدكمقروءةToolStripMenuItem.Click
        Dim result As DialogResult = MessageBox.Show("هل تريد تحديد هذا الاشعار ك مقروء",
                              "Warning",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.No Then
            Exit Sub
        ElseIf result = DialogResult.Yes Then
            Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = String.Concat(New String() {"update notification set to_user=@d1,state=@d2,read_time=@d4,read_date=@d5 where id=@d3"})
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", frmLogin.UserID.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d2", "True")
            ModClasses.cmd.Parameters.AddWithValue("@d3", dataGridViewRow.Cells(0).Value.ToString())
            ModClasses.cmd.Parameters.AddWithValue("@d4", DateAndTime.Now.ToString("hh:mm tt"))
            ModClasses.cmd.Parameters.AddWithValue("@d5", DateAndTime.Now.ToString("dd/MM/yyyy"))

            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()



            MessageBox.Show("Successfully saved", "+", MessageBoxButtons.OK, MessageBoxIcon.Information)

            GetData()
            GetData2()



        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where send_date between @d1 and @d2 and state='False' order by read_date"
            cmd = New SqlCommand(sql, con)
            ModClasses.cmd.Parameters.AddWithValue("@d1", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
            ModClasses.cmd.Parameters.AddWithValue("@d2", DateTimePicker2.Value.ToString("dd/MM/yyyy"))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where from_user like '%" & TextBox1.Text & "%'  and state='False' order by read_date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()

        Catch ex As Exception

        End Try
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where read_date between @d1 and @d2 and state='True' order by read_date"
            cmd = New SqlCommand(sql, con)
            ModClasses.cmd.Parameters.AddWithValue("@d1", DateTimePicker3.Value.ToString("dd/MM/yyyy"))
            ModClasses.cmd.Parameters.AddWithValue("@d2", DateTimePicker4.Value.ToString("dd/MM/yyyy"))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw2.Rows.Clear()
            While (rdr.Read() = True)
                dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where from_user like '%" & TextBox2.Text & "%'  and state='True' order by read_date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw2.Rows.Clear()
            While (rdr.Read() = True)
                dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(id),RTRIM(note_id),RTRIM(from_user),RTRIM(to_user),RTRIM(text),RTRIM(respond),RTRIM(notes),RTRIM(send_date),RTRIM(send_time),RTRIM(read_date),RTRIM(read_time),RTRIM(state) from notification where to_user like '%" & TextBox3.Text & "%'  and state='True' order by read_date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw2.Rows.Clear()
            While (rdr.Read() = True)
                dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11))
            End While
            con.Close()

        Catch ex As Exception

        End Try
    End Sub
End Class