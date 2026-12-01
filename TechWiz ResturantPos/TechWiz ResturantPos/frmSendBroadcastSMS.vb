
Imports System

Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmSendBroadcastSMS

    Public Sub Reset()
        Me.listView1.Items.Clear()
        Me.txtMessage.Text = ""
    End Sub

    ' Token: 0x060002DF RID: 735 RVA: 0x00018AA0 File Offset: 0x00016CA0
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x060002E0 RID: 736 RVA: 0x00018AAC File Offset: 0x00016CAC
    Public Sub GetData()
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("Select RTRIM(Customername),RTRIM(Address),RTRIM(ContactNo) from RestaurantPOS_BillingInfoHD order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.listView1.Items.Clear()
            While ModClasses.rdr.Read()
                Dim listViewItem As ListViewItem = New ListViewItem()
                listViewItem.Text = ModClasses.rdr(0).ToString().Trim()
                listViewItem.SubItems.Add(ModClasses.rdr(1).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(2).ToString().Trim())
                Me.listView1.Items.Add(listViewItem)
            End While
            Dim num As Integer = Me.listView1.Items.Count - 1
            For i As Integer = 0 To num
                Me.listView1.Items(i).Checked = True
            Next
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060002E1 RID: 737 RVA: 0x00018C1C File Offset: 0x00016E1C
    Private Sub frmSendSMS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
    End Sub

    ' Token: 0x060002E2 RID: 738 RVA: 0x00018C28 File Offset: 0x00016E28
    Private Sub btnSendSMS_Click(sender As Object, e As EventArgs) Handles btnSendSMS.Click
        ' The following expression was wrapped in a checked-statement
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtMessage.Text)) = 0
            If flag Then
                MessageBox.Show("Please enter message", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtMessage.Focus()
            Else
                Dim flag2 As Boolean = Me.listView1.Items.Count = 0
                If flag2 Then
                    MessageBox.Show("Please retrieve customers list", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Dim flag3 As Boolean = Me.listView1.CheckedItems.Count = 0
                    If flag3 Then
                        MessageBox.Show("Please select at least one customer", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Else
                        Dim flag4 As Boolean = ModFunc.CheckForInternetConnection()
                        If flag4 Then
                            Me.Cursor = Cursors.WaitCursor
                            Me.Timer2.Enabled = True
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select RTRIM(APIURL) from SMSSetting where IsDefault='Yes' and IsEnabled='Yes'"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Connection = ModClasses.con
                            Dim sqlDataReader As SqlDataReader = ModClasses.cmd.ExecuteReader()
                            Dim flag5 As Boolean = sqlDataReader.Read()
                            If flag5 Then
                                Me.st2 = Conversions.ToString(sqlDataReader.GetValue(0))
                                Me.st1 = ""
                                Dim num As Integer = Me.listView1.Items.Count - 1
                                For i As Integer = 0 To num
                                    Dim checked As Boolean = Me.listView1.Items(i).Checked
                                    If checked Then
                                        Dim ptr As String = Me.st1
                                        Me.st1 = ptr + Me.listView1.Items(i).SubItems(2).Text + ","
                                    End If
                                Next
                                Me.st1 = Me.st1.Trim().Remove(Me.st1.Length - 1)
                                ModFunc.SMSFunc(Me.st1, Me.txtMessage.Text, Me.st2)
                            End If
                        End If
                        Me.Reset()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060002E3 RID: 739 RVA: 0x00018E80 File Offset: 0x00017080
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub



    ' Token: 0x0400012B RID: 299
    Private st1 As String

    ' Token: 0x0400012C RID: 300
    Private st2 As String

    ' Token: 0x0400012D RID: 301
    Private st3 As String
End Class