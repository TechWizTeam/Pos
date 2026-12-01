Imports System.Data.SqlClient
Public Class frmLogin

    Dim sign_Indicator As Integer = 0
    Dim variable1 As Double
    Dim variable2 As Double
    Dim fl As Boolean = False
    Dim s, x As String
    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        Try
            Home.closest = "No"
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT RTRIM(UserID),RTRIM(Password),RTRIM(Name) FROM Registration where Password=@d1 and Active='Yes' and UserType in('Admin','Cashier','Super Admin','Waiter','Owner')"
            cmd.Parameters.AddWithValue("@d1", Encrypt(Password.Text))
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                UserID.Text = rdr.GetValue(0)
                TextBox1.Text = rdr.GetValue(2)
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
                        Home.lblUser.Text = UserID.Text
                        Home.lblUserType.Text = UserType.Text
                        ' home.btnBackOffice.Visible = True
                        Dim st As String = "Successfully logged in"
                        LogFunc(UserID.Text, st)
                        Me.Hide()

                        Home.lblUser.Text = UserID.Text
                        Home.Show()
                    ElseIf (UserType.Text = "Cashier") Then
                        Home.lblUser.Text = UserID.Text
                        Home.lblUserType.Text = UserType.Text
                        '  home.btnBackOffice.Visible = False
                        Dim st As String = "Successfully logged in"
                        LogFunc(UserID.Text, st)
                        Me.Hide()
                        Home.lblUser.Text = UserID.Text
                        Home.Show()
                    ElseIf (UserType.Text = "Super Admin") Then
                        Home.lblUser.Text = UserID.Text
                        Home.lblUserType.Text = UserType.Text
                        ' home.btnBackOffice.Visible = True
                        Dim st As String = "Successfully logged in"
                        LogFunc(UserID.Text, st)
                        Me.Hide()
                        Home.lblUser.Text = UserID.Text
                        Home.Show()
                    ElseIf (UserType.Text = "Waiter") Then
                        Home.lblUser.Text = UserID.Text
                        Home.lblUserType.Text = UserType.Text
                        ' home.btnBackOffice.Visible = False
                        Dim st As String = "Successfully logged in"
                        LogFunc(UserID.Text, st)
                        Me.Hide()
                        Home.lblUser.Text = UserID.Text
                        Home.Show()
                    End If
                End If
            Else
                Password.PasswordChar = ""
                Password.Text = ""
            End If
            cmd.Dispose()
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        End
    End Sub
    Sub a7a()
        Try


            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs1)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT RTRIM(name) FROM [constring] order by id", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.ComboBox1.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.ComboBox1.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
    'Private Sub Form1_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
    '    'NOTE: set form's KeyPreview property to True
    '    Select Case e.KeyCode
    '        Case Keys.NumPad0
    '            Call Btn0_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad1
    '            Call Btn1_Click(sender, e)


    '            e.SuppressKeyPress = True


    '        Case Keys.NumPad2
    '            Call Btn2_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad3
    '            Call Btn3_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad4
    '            Call Btn4_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad5
    '            Call Btn5_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad6
    '            Call Btn6_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad7
    '            Call Btn7_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad8
    '            Call Btn8_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.NumPad9
    '            Call Btn9_Click(sender, e)


    '            e.SuppressKeyPress = True







    '        Case Keys.D0

    '            Call Btn0_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D1
    '            Call Btn1_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D2
    '            Call Btn2_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D3
    '            Call Btn3_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D4
    '            Call Btn4_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D5
    '            Call Btn5_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D6
    '            Call Btn6_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D7
    '            Call Btn7_Click(sender, e)


    '            e.SuppressKeyPress = True
    '        Case Keys.D8
    '            Call Btn8_Click(sender, e)


    '            e.SuppressKeyPress = True

    '        Case Keys.D9
    '            Call Btn9_Click(sender, e)


    '            e.SuppressKeyPress = True

    '        Case e.KeyCode.Equals(Keys.Enter)
    '            Call OK_Click(sender, e)


    '            e.SuppressKeyPress = True


    '        Case Keys.Back
    '            Call BtnC_Click(sender, e)


    '            e.SuppressKeyPress = True

    '    End Select

    'End Sub

    Private Sub LoginForm1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load


        Panel1.Location = New Point(Me.ClientSize.Width / 2 - Panel1.Size.Width / 2, Me.ClientSize.Height / 2 - Panel1.Size.Height / 2)
        Panel1.Anchor = AnchorStyles.None
        Panel2.Width = Me.Width
        Password.Focus()
        a7a()
        CheckForUpdate()
        Timer1.Start()

        Try
            IO.File.Delete("update.exe")
            IO.File.Delete("update.7z")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub frmLogin_FormClosing(sender As System.Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        End
    End Sub


    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        lblDateTime.Text = Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")
    End Sub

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


    Private Sub ComboBox1_DropDown(sender As Object, e As EventArgs) Handles ComboBox1.DropDown
        a7a()
    End Sub

    Private Sub ComboBox1_TextChanged(sender As Object, e As EventArgs) Handles ComboBox1.TextChanged
        Try

            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where name=@d1"
            cmdd.Parameters.AddWithValue("@d1", ComboBox1.Text)

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs = rdr(0)


        Catch ex As Exception

        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Password_TextChanged(sender As Object, e As EventArgs) Handles Password.TextChanged
        Password.PasswordChar = "•"
        If Password.TextLength = 4 Then
            Try
                Home.closest = "No"
                con = New SqlConnection(cs)
                con.Open()
                cmd = con.CreateCommand()
                cmd.CommandText = "SELECT RTRIM(UserID),RTRIM(Password),RTRIM(Name) FROM Registration where Password=@d1 and Active='Yes' and UserType in('Admin','Cashier','Super Admin','Waiter','Owner')"
                cmd.Parameters.AddWithValue("@d1", Encrypt(Password.Text))
                rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    UserID.Text = rdr.GetValue(0)
                    TextBox1.Text = rdr.GetValue(2)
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
                            Home.lblUser.Text = UserID.Text
                            Home.lblUserType.Text = UserType.Text
                            ' home.btnBackOffice.Visible = False
                            Dim st As String = "Successfully logged in"
                            LogFunc(UserID.Text, st)
                            Me.Hide()
                            Home.lblUser.Text = UserID.Text
                            Home.Show()
                        ElseIf (UserType.Text = "Cashier") Then
                            Home.lblUser.Text = UserID.Text
                            Home.lblUserType.Text = UserType.Text
                            'home.btnBackOffice.Visible = False
                            Dim st As String = "Successfully logged in"
                            LogFunc(UserID.Text, st)
                            Me.Hide()
                            Home.lblUser.Text = UserID.Text
                            Home.Show()
                        ElseIf (UserType.Text = "Super Admin") Then
                            Home.lblUser.Text = UserID.Text
                            Home.lblUserType.Text = UserType.Text
                            '  home.btnBackOffice.Visible = True
                            Dim st As String = "Successfully logged in"
                            LogFunc(UserID.Text, st)
                            Me.Hide()
                            Home.lblUser.Text = UserID.Text
                            Home.Show()
                        ElseIf (UserType.Text = "Owner") Then
                            Home.lblUser.Text = UserID.Text
                            Home.lblUserType.Text = UserType.Text
                            '  home.btnBackOffice.Visible = True
                            Dim st As String = "Successfully logged in"
                            LogFunc(UserID.Text, st)
                            Me.Hide()
                            Home.lblUser.Text = UserID.Text
                            Home.Show()
                        ElseIf (UserType.Text = "Waiter") Then
                            Home.lblUser.Text = UserID.Text
                            Home.lblUserType.Text = UserType.Text
                            '   home.btnBackOffice.Visible = False
                            Dim st As String = "Successfully logged in"
                            LogFunc(UserID.Text, st)
                            Me.Hide()
                            Home.lblUser.Text = UserID.Text
                            Home.Show()
                        End If
                    End If
                Else
                    Password.PasswordChar = ""
                    Password.Text = ""
                End If
                cmd.Dispose()
                con.Close()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub Guna2Button7_Click(sender As Object, e As EventArgs) Handles Btn7.Click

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

    Private Sub Guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel1.Paint

    End Sub

    Private Sub Guna2ShadowPanel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2ShadowPanel1.Paint

    End Sub

    Private Sub frmLogin_Shown(sender As Object, e As EventArgs) Handles Me.Shown

    End Sub
End Class
