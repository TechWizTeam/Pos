Imports System.Data.SqlClient

Public Class backupsetting

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FolderBrowserDialog1.ShowDialog()
        TextBox6.Text = FolderBrowserDialog1.SelectedPath

    End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Try


    '        Dim Num As Integer = 0
    '        Dim a7a As String
    '        con = New SqlConnection(cs)
    '        con.Open()
    '        Dim sql As String = ("SELECT MAX(id) from Autobackup")
    '        cmd = New SqlCommand(sql)
    '        cmd.Connection = con
    '        If (IsDBNull(cmd.ExecuteScalar)) Then
    '            Num = 1
    '            a7a = Num.ToString
    '        Else
    '            Num = cmd.ExecuteScalar + 1
    '            a7a = Num.ToString

    '        End If
    '        cmd.Dispose()
    '        con.Close()
    '        con.Dispose()
    '        Dim joo As String
    '        If ComboBox1.Text = "Windows Auth" Then
    '            joo = "Data Source=" & TextBox2.Text & ";Initial Catalog=" & TextBox3.Text & ";Integrated Security=True"
    '        ElseIf ComboBox1.Text = "Sql Server Auth" Then
    '            joo = "Data Source=" & TextBox2.Text & ";Initial Catalog=" & TextBox3.Text & ";User ID=" & TextBox3.Text & ";Password=" & TextBox4.Text
    '        ElseIf ComboBox1.Text = "" Then
    '            MsgBox("Please Select auth mode", MsgBoxStyle.Critical, "Error")
    '        End If


    '        ModClasses.con = New SqlConnection(ConnectionString.cs1)
    '        Dim cmdText As String = "insert into Autobackup(id,mail,con,pass,dbname,path,timer,smtp,port,ssl)  VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10)"
    '        ModClasses.cmd = New SqlCommand(cmdText)
    '        ModClasses.cmd.Connection = ModClasses.con
    '        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(a7a))
    '        ModClasses.cmd.Parameters.AddWithValue("@d2", TextBox8.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d3", joo)
    '        ModClasses.cmd.Parameters.AddWithValue("@d4", TextBox7.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d5", TextBox3.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d6", TextBox6.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d7", NumericUpDown1.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d8", TextBox9.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d9", TextBox1.Text)
    '        ModClasses.cmd.Parameters.AddWithValue("@d10", ComboBox2.Text)

    '        ModClasses.con.Open()
    '        ModClasses.cmd.ExecuteNonQuery()
    '        ModClasses.con.Close()

    '        MsgBox("تم الحفظ", MsgBoxStyle.Information, "Done")

    '    Catch ex As Exception

    '    End Try
    'End Sub
    Sub loaddata()
        Dim conn As New SqlConnection(cs)
        conn.Open()
        Dim cmdd As New SqlCommand
        cmdd = conn.CreateCommand()
        cmdd.CommandText = "SELECT RTRIM(mail),RTRIM(pass),RTRIM(dbname),RTRIM(con),RTRIM(path),RTRIM(timer),RTRIM(smtp),RTRIM(port),RTRIM(ssl) from Autobackup where id=1"

        rdr = cmdd.ExecuteReader()
        rdr.Read()
        TextBox8.Text = rdr(0)
        TextBox7.Text = rdr(1)
        TextBox3.Text = rdr(2)
        TextBox2.Text = rdr(3)
        TextBox6.Text = rdr(4)
        NumericUpDown1.Text = rdr(5)
        TextBox9.Text = rdr(6)
        TextBox1.Text = rdr(7)
        ComboBox2.Text = rdr(8)
    End Sub
    Private Sub backup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            loaddata()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim cb As String = "Update Autobackup set mail=@d2, pass=@d3, dbname=@d4,con=@d5,path=@d6,timer=@d7 ,smtp=@d1,port=@d8,ssl=@d9 where id=1"
            cmd = New SqlCommand(cb)
            cmd.Parameters.AddWithValue("@d2", TextBox8.Text)
            cmd.Parameters.AddWithValue("@d3", TextBox7.Text)
            cmd.Parameters.AddWithValue("@d4", TextBox3.Text)
            cmd.Parameters.AddWithValue("@d5", TextBox2.Text)
            cmd.Parameters.AddWithValue("@d6", TextBox6.Text)
            cmd.Parameters.AddWithValue("@d7", NumericUpDown1.Text)
            cmd.Parameters.AddWithValue("@d1", TextBox9.Text)
            cmd.Parameters.AddWithValue("@d8", TextBox1.Text)
            cmd.Parameters.AddWithValue("@d9", ComboBox2.Text)

            cmd.Connection = con
            cmd.ExecuteNonQuery()
            con.Close()
            LogFunc(frmBackOffice.lblUser.Text, "updated the Backup Setting '")
            MessageBox.Show("تم التعديل بنجاح", "Backup Setting", MessageBoxButtons.OK, MessageBoxIcon.Information)
            con.Close()
            loaddata()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class