Imports System.Data.SqlClient
Imports System.Runtime.InteropServices

Public Class frmchat

    Private Sub frmchat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try



            Timer1.Start()
            datetime.Start()
            lblUsername.Text = frmLogin.UserID.Text
            Label2.Text = frmLogin.TextBox1.Text
        Catch ex As Exception

        End Try
    End Sub
    Private Sub tbxMsg_KeyDown(sender As Object, e As KeyEventArgs) Handles tbxMsg.KeyDown

        Try

            If e.KeyCode = Keys.Enter Then

                If tbxMsg.Text = "" Then
                    MsgBox("برجاء ادخال رسالة اولا", MsgBoxStyle.Critical, "Error")
                    Exit Sub
                End If


                Dim Num As Integer = 0
                Dim a7a As String
                con = New SqlConnection(cs1)
                con.Open()
                Dim sql As String = ("SELECT MAX(id) from chat")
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
                ModClasses.con = New SqlConnection(ConnectionString.cs1)
                Dim cmdText As String = "insert into chat(id,userid,msg,date,time)  VALUES (@d1,@d2,@d3,@d4,@d5)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(a7a))
                ModClasses.cmd.Parameters.AddWithValue("@d2", frmLogin.UserID.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.tbxMsg.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d4", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
                ModClasses.cmd.Parameters.AddWithValue("@d5", DateTimePicker1.Value.ToString("hh:mm tt"))

                ModClasses.con.Open()
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                tbxMsg.Clear()
                Timer1.Start()
            End If


        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnsend.Click
        Try
            If tbxMsg.Text = "" Then
                MsgBox("برجاء ادخال رسالة اولا", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If

            Dim Num As Integer = 0
            Dim a7a As String
            con = New SqlConnection(cs1)
            con.Open()
            Dim sql As String = ("SELECT MAX(id) from chat")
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
            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            Dim cmdText As String = "insert into chat(id,userid,msg,date,time)  VALUES (@d1,@d2,@d3,@d4,@d5)"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(a7a))
            ModClasses.cmd.Parameters.AddWithValue("@d2", frmLogin.UserID.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.tbxMsg.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d4", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
            ModClasses.cmd.Parameters.AddWithValue("@d5", DateTimePicker1.Value.ToString("hh:mm tt"))

            ModClasses.con.Open()
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.con.Close()
            tbxMsg.Clear()
            Timer1.Start()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(userid),RTRIM(date),RTRIM(time),RTRIM(msg) from chat order by date + time", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.RichTextBox1.Clear()
            While ModClasses.rdr.Read()

                Me.RichTextBox1.Text = RichTextBox1.Text + vbNewLine + rdr(0) + " " + rdr(1) + " " + rdr(2) + " " + rdr(3) + vbNewLine

            End While
            ModClasses.con.Close()
            If Not RtbxChatBox.Text = RichTextBox1.Text Then
                RtbxChatBox.Text = RichTextBox1.Text
                Dim i As Integer = 0
                For Each Line As String In RtbxChatBox.Lines
                    RtbxChatBox.Select(RtbxChatBox.GetFirstCharIndexFromLine(i), Line.Length)
                    RtbxChatBox.SelectionColor = ColorForLine(Line)
                    i += 1
                Next

                RtbxChatBox.ScrollToCaret()

                'ModClasses.con = New SqlConnection(ConnectionString.cs1)
                'ModClasses.con.Open()
                'ModClasses.cmd = New SqlCommand("SELECT max(date),max(time) from chat", ModClasses.con)
                'ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                'ModClasses.rdr.Read()
                'ModClasses.con.Close()
                'RtbxChatBox.ScrollBars = RichTextBoxScrollBars.Both = Bottom

                ' RtbxChatBox.ScrollBars = RichTextBoxScrollBars.Vertical = Bottom
            ElseIf RichTextBox1.Text = RtbxChatBox.Text Then

                Exit Sub
            End If



            Timer1.Stop()
            Timer2.Start()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    Private Function ColorForLine(Line As String) As Color
        If Line.Contains(frmLogin.UserID.Text) Then
            Return Color.Blue
        Else
            Return Color.Purple
        End If
    End Function
    Private Sub datetime_Tick(sender As Object, e As EventArgs) Handles datetime.Tick
        Try


            lblTimeNow.Text = DateAndTime.Now.ToString("hh:mm tt")
            lblDateNow.Text = DateAndTime.Now.ToString("dd/MM/yyyy")

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()

    End Sub






    'Dim beso As Integer = 0
    'Dim VScrollFirst As Integer = 0
    'Dim VScrollSecond As Integer = 0
    '<DllImport("user32.dll")> _
    'Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal Msg As UInteger, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr
    'End Function

    'Dim WM_VSCROLL As UInteger = &H115

    'Private Const SB_LINEUP As UInteger = 0
    'Private Const SB_LINEDOWN As UInteger = 1
    'Private Const SB_PAGEUP As UInteger = 2
    'Private Const SB_PAGEDOWN As UInteger = 3
    'Private Const SB_TOP As UInteger = 6
    'Private Const SB_BOTTOM As UInteger = 7
    'Private Const SB_ENDSCROLL As UInteger = 8
    'Private Sub VScrollBar1_Scroll(sender As Object, e As ScrollEventArgs) Handles VScrollBar1.Scroll
    '    If RtbxChatBox.Lines.Count > 0 Then
    '        VScrollBar1.Maximum = RtbxChatBox.Lines.Count
    '        VScrollFirst = VScrollBar1.Value
    '        If VScrollFirst > VScrollSecond Then
    '            SendMessage(RtbxChatBox.Handle, WM_VSCROLL, CType(SB_LINEDOWN, IntPtr), IntPtr.Zero) ' Scrolls down
    '        ElseIf VScrollFirst < VScrollSecond Then
    '            SendMessage(RtbxChatBox.Handle, WM_VSCROLL, CType(SB_LINEUP, IntPtr), IntPtr.Zero) ' Scrolls up
    '        End If
    '        VScrollSecond = VScrollBar1.Value
    '    End If
    'End Sub

    Private Sub RtbxChatBox_TextChanged(sender As Object, e As EventArgs) Handles RtbxChatBox.TextChanged

    End Sub


    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(userid),RTRIM(date),RTRIM(time),RTRIM(msg) from chat order by date + time", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.RichTextBox1.Clear()
            While ModClasses.rdr.Read()

                Me.RichTextBox1.Text = RichTextBox1.Text + vbNewLine + rdr(0) + " " + rdr(1) + " " + rdr(2) + " " + rdr(3) + vbNewLine

            End While
            ModClasses.con.Close()
            If Not RtbxChatBox.Text = RichTextBox1.Text Then
                RtbxChatBox.Text = RichTextBox1.Text
                Dim i As Integer = 0
                For Each Line As String In RtbxChatBox.Lines
                    RtbxChatBox.Select(RtbxChatBox.GetFirstCharIndexFromLine(i), Line.Length)
                    RtbxChatBox.SelectionColor = ColorForLine(Line)
                    i += 1
                Next
                RtbxChatBox.ScrollToCaret()


                'ModClasses.con = New SqlConnection(ConnectionString.cs1)
                'ModClasses.con.Open()
                'ModClasses.cmd = New SqlCommand("SELECT max(date),max(time) from chat", ModClasses.con)
                'ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                'ModClasses.rdr.Read()
                'ModClasses.con.Close()
                'RtbxChatBox.ScrollBars = RichTextBoxScrollBars.Both = Bottom

                ' RtbxChatBox.ScrollBars = RichTextBoxScrollBars.Vertical = Bottom
            ElseIf RichTextBox1.Text = RtbxChatBox.Text Then

                Exit Sub
            End If




        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub tbxMsg_TextChanged(sender As Object, e As EventArgs) Handles tbxMsg.TextChanged

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class