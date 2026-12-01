Imports System.Data.SqlClient

Public Class frmadminloin
    Dim frm As New frmPOS

    Private Sub btnCancel_Click(sender As Object, e As EventArgs)
        Me.Close()


    End Sub
    Dim sign_Indicator As Integer = 0
    Dim variable1 As Double
    Dim variable2 As Double
    Dim fl As Boolean = False
    Dim s, x As String

    Private Sub Btn0_Click(sender As System.Object, e As System.EventArgs) Handles Btn0.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(0)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(0)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn9_Click(sender As System.Object, e As System.EventArgs) Handles Btn9.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(9)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(9)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn8_Click(sender As System.Object, e As System.EventArgs) Handles Btn8.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(8)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(8)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn7_Click(sender As System.Object, e As System.EventArgs) Handles Btn7.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(7)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(7)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn6_Click(sender As System.Object, e As System.EventArgs) Handles Btn6.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(6)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(6)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn5_Click(sender As System.Object, e As System.EventArgs) Handles Btn5.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(5)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(5)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn4_Click(sender As System.Object, e As System.EventArgs) Handles Btn4.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(4)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(4)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn3_Click(sender As System.Object, e As System.EventArgs) Handles Btn3.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(3)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(3)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn2_Click(sender As System.Object, e As System.EventArgs) Handles Btn2.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(2)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(2)
            sign_Indicator = 0
        End If
        fl = True
    End Sub
    Private Sub Btn1_Click(sender As System.Object, e As System.EventArgs) Handles Btn1.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        Password.PasswordChar = "•"
        If sign_Indicator = 0 Then
            Password.Text = Password.Text + Convert.ToString(1)
        ElseIf sign_Indicator = 1 Then
            Password.Text = Convert.ToString(1)
            sign_Indicator = 0
        End If
        fl = True
    End Sub

    Private Sub BtnC_Click(sender As Object, e As EventArgs) Handles BtnC.Click
        If Password.Text = "" Then
            Password.Text = ""
        End If
        s = Password.Text
        Dim l As Integer = s.Length
        For i As Integer = 0 To l - 2
            x += s(i)
        Next
        Password.Text = x
        x = ""
    End Sub

    Sub reset()
        lblUser.Text = ""
        UserID.Text = ""
        lblUserType.Text = ""
        UserType.Text = ""
        Password.Text = ""
        Password.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT RTRIM(UserID),RTRIM(Password) FROM Registration where Password=@d1 and Active='Yes' and UserType in('Admin','Cashier','Super Admin','Owner')"
            cmd.Parameters.AddWithValue("@d1", Encrypt(Password.Text))
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                UserID.Text = rdr.GetValue(0)
                If Encrypt(Password.Text).Trim = rdr.GetValue(1).trim Then
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT usertype FROM Registration where UserID=@d3 and Password=@d4"
                    cmd.Parameters.AddWithValue("@d3", UserID.Text)
                    cmd.Parameters.AddWithValue("@d4", Encrypt(Password.Text))
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        UserType.Text = rdr.GetValue(0).ToString.Trim
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If

                    If (UserType.Text = "Admin") Then
                        lblUser.Text = UserID.Text
                        lblUserType.Text = UserType.Text

                        Dim st As String = "Successfully logged in to make discount"
                        LogFunc(UserID.Text, st)
                        Password.Text = ""
                        Me.Hide()
                        lblUser.Text = UserID.Text


                    ElseIf (UserType.Text = "Cashier") Then
                        lblUser.Text = UserID.Text
                        lblUserType.Text = UserType.Text

                        Dim st As String = "tryed to Login As Admin "
                        LogFunc(UserID.Text, st)
                        MsgBox("انت لست مديرا", MsgBoxStyle.Critical, "Error")
                        Password.Text = ""
                    ElseIf (UserType.Text = "Super Admin") Then
                        lblUser.Text = UserID.Text
                        lblUserType.Text = UserType.Text

                        Dim st As String = "Successfully logged in to make discount"
                        LogFunc(UserID.Text, st)
                        Password.Text = ""
                        Me.Hide()
                        lblUser.Text = UserID.Text
                    ElseIf (UserType.Text = "Owner") Then
                        lblUser.Text = UserID.Text
                        lblUserType.Text = UserType.Text

                        Dim st As String = "Successfully logged in to make discount"
                        LogFunc(UserID.Text, st)
                        Password.Text = ""
                        Me.Hide()
                        lblUser.Text = UserID.Text
                    End If
                End If
            Else
                Password.PasswordChar = ""
                Password.Text = "ENTER PIN"
            End If
            cmd.Dispose()
            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click_1(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub Password_TextChanged(sender As Object, e As EventArgs) Handles Password.TextChanged
        Password.PasswordChar = "•"
        If Password.TextLength = 4 Then
            Try
                con = New SqlConnection(cs)
                con.Open()
                cmd = con.CreateCommand()
                cmd.CommandText = "SELECT RTRIM(UserID),RTRIM(Password) FROM Registration where Password=@d1 and Active='Yes' and UserType in('Admin','Cashier','Super Admin','Owner')"
                cmd.Parameters.AddWithValue("@d1", Encrypt(Password.Text))
                rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    UserID.Text = rdr.GetValue(0)
                    If Encrypt(Password.Text).Trim = rdr.GetValue(1).trim Then
                        con = New SqlConnection(cs)
                        con.Open()
                        cmd = con.CreateCommand()
                        cmd.CommandText = "SELECT usertype FROM Registration where UserID=@d3 and Password=@d4"
                        cmd.Parameters.AddWithValue("@d3", UserID.Text)
                        cmd.Parameters.AddWithValue("@d4", Encrypt(Password.Text))
                        rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            UserType.Text = rdr.GetValue(0).ToString.Trim
                        End If
                        If (rdr IsNot Nothing) Then
                            rdr.Close()
                        End If
                        If con.State = ConnectionState.Open Then
                            con.Close()
                        End If

                        If (UserType.Text = "Admin") Then
                            lblUser.Text = UserID.Text
                            lblUserType.Text = UserType.Text

                            Dim st As String = "Successfully logged in to make discount"
                            LogFunc(UserID.Text, st)
                            Password.Text = ""
                            Me.Hide()
                            lblUser.Text = UserID.Text


                        ElseIf (UserType.Text = "Cashier") Then
                            lblUser.Text = UserID.Text
                            lblUserType.Text = UserType.Text

                            Dim st As String = "tryed to Login As Admin "
                            LogFunc(UserID.Text, st)
                            MsgBox("انت لست مديرا", MsgBoxStyle.Critical, "Error")
                            Password.Text = ""
                        ElseIf (UserType.Text = "Super Admin") Then
                            lblUser.Text = UserID.Text
                            lblUserType.Text = UserType.Text

                            Dim st As String = "Successfully logged in to make discount"
                            LogFunc(UserID.Text, st)
                            Password.Text = ""
                            Me.Hide()
                            lblUser.Text = UserID.Text
                        ElseIf (UserType.Text = "Owner") Then
                            lblUser.Text = UserID.Text
                            lblUserType.Text = UserType.Text

                            Dim st As String = "Successfully logged in to make discount"
                            LogFunc(UserID.Text, st)
                            Password.Text = ""
                            Me.Hide()
                            lblUser.Text = UserID.Text
                        End If
                    End If
                Else
                    Password.PasswordChar = ""
                    Password.Text = "ENTER PIN"
                End If
                cmd.Dispose()
                con.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If
    End Sub

End Class