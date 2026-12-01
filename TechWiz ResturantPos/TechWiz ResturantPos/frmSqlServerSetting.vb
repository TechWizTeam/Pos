Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.IO
Imports System.Text
Imports System.Data.Sql
Imports System.Data
Imports Microsoft.SqlServer.Management.Smo
Imports Microsoft.SqlServer.Management.Common
Imports System
Imports System.ComponentModel

Imports System.Diagnostics
Imports System.Drawing

Imports System.Runtime.CompilerServices
Imports System.Windows.Forms

Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmSqlServerSetting
    Dim st As String
    Dim SqlConnStr As String
    Private Sub btnSave_Click(sender As System.Object, e As System.EventArgs) Handles btnSave.Click
        Try
            If cmbServerName.Text = "" Then
                MsgBox("Please Select/Enter Server Name", MsgBoxStyle.Information)
                cmbServerName.Focus()
                Exit Sub
            End If
            If cmbAuthentication.SelectedIndex = 1 Then
                If txtUserName.Text.Length = 0 Then
                    MsgBox("please enter user name", MsgBoxStyle.Information)
                    txtUserName.Focus()
                    Exit Sub
                End If
                If txtPassword.Text.Length = 0 Then
                    MsgBox("please enter password", MsgBoxStyle.Information)
                    txtPassword.Focus()
                    Exit Sub
                End If
            End If
            Cursor = Cursors.WaitCursor
            Timer1.Enabled = True
            If cmbAuthentication.SelectedIndex = 0 Then
                con = New SqlConnection("Data source=" & cmbServerName.Text & ";Initial Catalog=master;Integrated Security=True;")
            End If
            If cmbAuthentication.SelectedIndex = 1 Then
                con = New SqlConnection("Data Source=" & cmbServerName.Text.Trim & ";Initial Catalog=master;User ID=" & txtUserName.Text.Trim & ";Password=" & txtPassword.Text & "")
            End If
            con.Open()
            If (con.State = ConnectionState.Open) Then
                If MsgBox("It will create the DB and configure the sql server, Do you want to proceed?", MsgBoxStyle.YesNo + MsgBoxStyle.Information) = MsgBoxResult.Yes Then

                    Using sw As StreamWriter = New StreamWriter(Application.StartupPath & "\SQLSettings.dat")
                        If cmbAuthentication.SelectedIndex = 0 Then
                            sw.WriteLine("Data Source=" & cmbServerName.Text.Trim & ";Initial Catalog=RPOS_DB;Integrated Security=True")
                            sw.Close()
                        End If
                        If cmbAuthentication.SelectedIndex = 1 Then
                            sw.WriteLine("Data Source=" & cmbServerName.Text.Trim & ";Initial Catalog=RPOS_DB;User ID=" & txtUserName.Text.Trim & ";Password=" & txtPassword.Text & "")
                            sw.Close()
                        End If
                        CreateDB()
                    End Using
                Else
                    End
                End If
            End If
            MessageBox.Show("DB has been created and SQL Server setting has been saved successfully..." & vbCrLf & "Application will be closed,Please start it again", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End
        Catch ex As Exception
            MessageBox.Show("Unable to connect to sql server" + vbCrLf + Err.Description, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If (con.State = ConnectionState.Open) Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs) Handles btnClose.Click
        If lblSet.Text = "Main Form" Then
            Me.Close()
        Else
            If MsgBox("Do you want to close the application....", MsgBoxStyle.YesNo + MsgBoxStyle.Information) = MsgBoxResult.Yes Then
                End
            End If
        End If
    End Sub
    Public Sub CreateDB()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.cmbServerName.Text, "", False) = 0
            If flag Then
                Interaction.MsgBox("Please Select/Enter Server Name", MsgBoxStyle.Information, Nothing)
                Me.cmbServerName.Focus()
            Else
                Dim flag2 As Boolean = Me.cmbAuthentication.SelectedIndex = 1
                If flag2 Then
                    Dim flag3 As Boolean = Me.txtUserName.Text.Length = 0
                    If flag3 Then
                        Interaction.MsgBox("please enter user name", MsgBoxStyle.Information, Nothing)
                        Me.txtUserName.Focus()
                        Return
                    End If
                    Dim flag4 As Boolean = Me.txtPassword.Text.Length = 0
                    If flag4 Then
                        Interaction.MsgBox("please enter password", MsgBoxStyle.Information, Nothing)
                        Me.txtPassword.Focus()
                        Return
                    End If
                End If
                ModClasses.con = New SqlConnection("Data source=" + Me.cmbServerName.Text + ";Initial Catalog=master;Integrated Security=True;MultipleActiveResultSets=True")
                ModClasses.con.Open()
                Dim cmdText As String = "Select * from sysdatabases where name='RPOS_DB'"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag5 As Boolean = ModClasses.rdr.Read()
                If flag5 Then
                    ModClasses.con = New SqlConnection("Data source=" + Me.cmbServerName.Text + ";Initial Catalog=master;Integrated Security=True;MultipleActiveResultSets=True")
                    ModClasses.con.Open()
                    Dim cmdText2 As String = "Drop Database RPOS_DB"
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                    Try
                        ModClasses.con = New SqlConnection("Data source=" + Me.cmbServerName.Text + ";Initial Catalog=master;Integrated Security=True;MultipleActiveResultSets=True")
                        ModClasses.con.Open()
                        Dim cmdText3 As String = "Create Database RPOS_DB"
                        ModClasses.cmd = New SqlCommand(cmdText3)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteNonQuery()
                        ModClasses.con.Close()
                        Using streamReader As StreamReader = New StreamReader(Application.StartupPath + "\DBScript.sql")
                            Me.st = streamReader.ReadToEnd()
                            Dim server As Server = New Server(New ServerConnection(ModClasses.con))
                            server.ConnectionContext.ExecuteNonQuery(Me.st)
                        End Using
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End Try
                Else
                    ModClasses.con = New SqlConnection("Data source=" + Me.cmbServerName.Text + ";Initial Catalog=master;Integrated Security=True;MultipleActiveResultSets=True")
                    ModClasses.con.Open()
                    Dim cmdText4 As String = "Create Database RPOS_DB"
                    ModClasses.cmd = New SqlCommand(cmdText4)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                    Using streamReader2 As StreamReader = New StreamReader(Application.StartupPath + "\DBScript.sql")
                        Me.st = streamReader2.ReadToEnd()
                        Dim server2 As Server = New Server(New ServerConnection(ModClasses.con))
                        server2.ConnectionContext.ExecuteNonQuery(Me.st)
                    End Using
                End If
            End If
        Catch ex2 As Exception
            MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        Finally
            Dim flag6 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag6 Then
                ModClasses.con.Close()
            End If
        End Try
    End Sub
    Private Sub LinkLabel1_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Try
            Cursor = Cursors.WaitCursor
            Timer1.Enabled = True
            Dim dataTable As DataTable = SmoApplication.EnumAvailableSqlServers(True)
            cmbServerName.ValueMember = "Name"
            cmbServerName.DataSource = dataTable
            Dim serverName As String = cmbServerName.SelectedValue.ToString()
            Dim server As New Server(serverName)
        Catch ex As Exception
            MessageBox.Show("Sorry unable to find SQL Server instance" & vbCrLf & "If you have installed SQL Server then enter name of SQL Server instance manually", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub cmbAuthentication_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbAuthentication.SelectedIndexChanged
        If cmbAuthentication.SelectedIndex = 0 Then
            txtUserName.ReadOnly = True
            txtPassword.ReadOnly = True
            txtUserName.Text = ""
            txtPassword.Text = ""
        End If
        If cmbAuthentication.SelectedIndex = 1 Then
            txtUserName.ReadOnly = False
            txtPassword.ReadOnly = False
        End If
    End Sub

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        Cursor = Cursors.Default
        Timer1.Enabled = False
    End Sub


    Private Sub cmbServerName_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbServerName.SelectedIndexChanged
        cmbAuthentication.Enabled = True
    End Sub

    Sub Reset()
        txtPassword.Text = ""
        txtUserName.Text = ""
        cmbServerName.Text = ""
        cmbAuthentication.SelectedIndex = 0
    End Sub

    Private Sub btnTestConnection_Click_1(sender As System.Object, e As System.EventArgs) Handles btnTestConnection.Click
        If cmbServerName.Text = "" Then
            MsgBox("Please select/enter Server Name", MsgBoxStyle.Information)
            cmbServerName.Focus()
            Exit Sub
        End If
        If cmbAuthentication.SelectedIndex = 1 Then
            If txtUserName.Text.Length = 0 Then
                MsgBox("please enter user name", MsgBoxStyle.Information)
                txtUserName.Focus()
                Exit Sub
            End If
            If txtPassword.Text.Length = 0 Then
                MsgBox("please enter password", MsgBoxStyle.Information)
                txtPassword.Focus()
                Exit Sub
            End If
        End If
        Cursor = Cursors.WaitCursor
        Timer1.Enabled = True
        Dim SqlConn As New SqlConnection

        If cmbAuthentication.SelectedIndex = 0 Then
            SqlConnStr = "Data Source=" & cmbServerName.Text.Trim & ";Initial Catalog=master;Integrated Security=True"
        End If
        If cmbAuthentication.SelectedIndex = 1 Then
            SqlConnStr = "Data Source=" & cmbServerName.Text.Trim & ";Initial Catalog=master;User ID=" & txtUserName.Text.Trim & ";Password=" & txtPassword.Text & ""
        End If
        If SqlConn.State = ConnectionState.Closed Then
            SqlConn.ConnectionString = SqlConnStr
            Try
                SqlConn.Open()
                MessageBox.Show("Succsessfull DB Connnection", "DB Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Invalid DB SqlConnnection" + vbCrLf + Err.Description, "DB Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub


End Class
