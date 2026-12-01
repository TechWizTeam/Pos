Imports System.Data.SqlClient

Public Class frmcon

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try


            Dim Num As Integer = 0
            Dim a7a As String
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = ("SELECT MAX(id) from con")
            cmd = New SqlCommand(sql)
            cmd.Connection = con
            If (IsDBNull(cmd.ExecuteScalar)) Then
                Num = 1
                a7a = Num.ToString
            Else
                Num = cmd.ExecuteScalar + 1
                a7a = Num.ToString

            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
            Dim joo As String
            If ComboBox1.Text = "Windows Auth" Then
                joo = "Data Source=" & TextBox2.Text & ";Initial Catalog=" & TextBox3.Text & ";Integrated Security=True"
            ElseIf ComboBox1.Text = "Sql Server Auth" Then
                joo = "Data Source=" & TextBox2.Text & ";Initial Catalog=" & TextBox3.Text & ";User ID=" & TextBox3.Text & ";Password=" & TextBox4.Text
            ElseIf ComboBox1.Text = "" Then
                MsgBox("Please Select auth mode", MsgBoxStyle.Critical, "Error")
            End If


            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            Dim cmdText As String = "insert into chat(id,name,constring)  VALUES (@d1,@d2,@d3)"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(a7a))
            ModClasses.cmd.Parameters.AddWithValue("@d2", TextBox1.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d3", joo)


            ModClasses.con.Open()
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.con.Close()

        Catch ex As Exception

        End Try


    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class