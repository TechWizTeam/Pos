
Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmEmailSetting
    ' Token: 0x06001621 RID: 5665 RVA: 0x0011FB14 File Offset: 0x0011DD14
    Public Sub Reset()
        Me.txtSMTPAddress.Text = ""
        Me.cmbServerName.SelectedIndex = -1
        Me.txtEmailID.Text = ""
        Me.txtPassword.Text = ""
        Me.txtPort.Text = ""
        Me.cmbTSRequired.SelectedIndex = 0
        Me.chkIsDefault.Checked = False
        Me.chkIsEnabled.Checked = True
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.btnUpdate.Enabled = False
        Me.cmbServerName.Focus()
    End Sub

    ' Token: 0x06001622 RID: 5666 RVA: 0x0011FBCD File Offset: 0x0011DDCD
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001623 RID: 5667 RVA: 0x0011FBD8 File Offset: 0x0011DDD8
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.cmbServerName.Text)) = 0
        If flag Then
            MessageBox.Show("Please select server name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cmbServerName.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtSMTPAddress.Text)) = 0
            If flag2 Then
                MessageBox.Show("Please enter SMTP Address", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtSMTPAddress.Focus()
            Else
                Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtEmailID.Text)) = 0
                If flag3 Then
                    MessageBox.Show("Please enter email id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtEmailID.Focus()
                Else
                    Dim flag4 As Boolean = Strings.Len(Strings.Trim(Me.txtPassword.Text)) = 0
                    If flag4 Then
                        MessageBox.Show("Please enter password", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtPassword.Focus()
                    Else
                        Dim flag5 As Boolean = Strings.Len(Strings.Trim(Me.txtPort.Text)) = 0
                        If flag5 Then
                            MessageBox.Show("Please enter port", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtPort.Focus()
                        Else
                            Try
                                Dim checked As Boolean = Me.chkIsDefault.Checked
                                If checked Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText As String = "select IsDefault from EmailSetting where IsDefault='Yes'"
                                    ModClasses.cmd = New SqlCommand(cmdText)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                    Dim flag6 As Boolean = ModClasses.rdr.Read()
                                    If flag6 Then
                                        MessageBox.Show("Other Email ID is already set as default", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                        Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
                                        If flag7 Then
                                            ModClasses.rdr.Close()
                                        End If
                                        Return
                                    End If
                                End If
                                Dim checked2 As Boolean = Me.chkIsDefault.Checked
                                If checked2 Then
                                    Me.st1 = "Yes"
                                Else
                                    Me.st1 = "No"
                                End If
                                Dim checked3 As Boolean = Me.chkIsEnabled.Checked
                                If checked3 Then
                                    Me.st2 = "Yes"
                                Else
                                    Me.st2 = "No"
                                End If
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = "insert into EmailSetting(ServerName, SMTPAddress, Username, Password, Port, TLS_SSL_Required, IsDefault, IsActive) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8)"
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.cmbServerName.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtSMTPAddress.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtEmailID.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d4", ModFunc.Encrypt(Me.txtPassword.Text))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtPort.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Me.cmbTSRequired.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Me.st1)
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Me.st2)
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                                MessageBox.Show("Successfully saved", "Email Setting", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                Me.btnSave.Enabled = False
                                Me.Getdata()
                            Catch ex As Exception
                                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            End Try
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Token: 0x06001624 RID: 5668 RVA: 0x0011FFE8 File Offset: 0x0011E1E8
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT ID,RTRIM(ServerName), RTRIM(SMTPAddress), RTRIM(Username), RTRIM(Password), Port, RTRIM(TLS_SSL_Required), RTRIM(IsDefault), RTRIM(IsActive) from EmailSetting order by ServerName,SMTPAddress", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001625 RID: 5669 RVA: 0x00120144 File Offset: 0x0011E344
    Private Sub frmSMSSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x06001626 RID: 5670 RVA: 0x00120150 File Offset: 0x0011E350
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001627 RID: 5671 RVA: 0x001201B8 File Offset: 0x0011E3B8
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from EmailSetting where ID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtID.Text))
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                MessageBox.Show("Successfully deleted", "Setting", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Getdata()
                Me.Reset()
            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset()
            End If
            Dim flag2 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag2 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001628 RID: 5672 RVA: 0x001202D8 File Offset: 0x0011E4D8
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.cmbServerName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtSMTPAddress.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.txtEmailID.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtPassword.Text = ModFunc.Decrypt(dataGridViewRow.Cells(4).Value.ToString())
                Me.txtPort.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.cmbTSRequired.Text = dataGridViewRow.Cells(6).Value.ToString()
                Dim flag2 As Boolean = Operators.CompareString(dataGridViewRow.Cells(7).Value.ToString(), "Yes", False) = 0
                If flag2 Then
                    Me.chkIsDefault.Checked = True
                Else
                    Me.chkIsDefault.Checked = False
                End If
                Dim flag3 As Boolean = Operators.CompareString(dataGridViewRow.Cells(8).Value.ToString(), "Yes", False) = 0
                If flag3 Then
                    Me.chkIsEnabled.Checked = True
                Else
                    Me.chkIsEnabled.Checked = False
                End If
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001629 RID: 5673 RVA: 0x00120504 File Offset: 0x0011E704
    Private Sub dgw_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles dgw.RowPostPaint
        ' The following expression was wrapped in a checked-expression
        Dim text As String = (e.RowIndex + 1).ToString()
        Dim sizeF As SizeF = e.Graphics.MeasureString(text, Me.Font)
        Dim flag As Boolean = Me.dgw.RowHeadersWidth < Convert.ToInt32(sizeF.Width + 20.0F)
        If flag Then
            Me.dgw.RowHeadersWidth = Convert.ToInt32(sizeF.Width + 20.0F)
        End If
        Dim controlText As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(text, Me.Font, controlText, CSng((e.RowBounds.Location.X + 15)), CSng(e.RowBounds.Location.Y) + (CSng(e.RowBounds.Height) - sizeF.Height) / 2.0F)
    End Sub

    ' Token: 0x0600162A RID: 5674 RVA: 0x001205EC File Offset: 0x0011E7EC
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.cmbServerName.Text)) = 0
        If flag Then
            MessageBox.Show("Please select server name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.cmbServerName.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtSMTPAddress.Text)) = 0
            If flag2 Then
                MessageBox.Show("Please enter SMTP Address", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtSMTPAddress.Focus()
            Else
                Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtEmailID.Text)) = 0
                If flag3 Then
                    MessageBox.Show("Please enter email id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtEmailID.Focus()
                Else
                    Dim flag4 As Boolean = Strings.Len(Strings.Trim(Me.txtPassword.Text)) = 0
                    If flag4 Then
                        MessageBox.Show("Please enter password", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtPassword.Focus()
                    Else
                        Dim flag5 As Boolean = Strings.Len(Strings.Trim(Me.txtPort.Text)) = 0
                        If flag5 Then
                            MessageBox.Show("Please enter port", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtPort.Focus()
                        Else
                            Try
                                Dim checked As Boolean = Me.chkIsDefault.Checked
                                If checked Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText As String = "Update EmailSetting set IsDefault='No'"
                                    ModClasses.cmd = New SqlCommand(cmdText)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.ExecuteReader()
                                End If
                                Dim checked2 As Boolean = Me.chkIsDefault.Checked
                                If checked2 Then
                                    Me.st1 = "Yes"
                                Else
                                    Me.st1 = "No"
                                End If
                                Dim checked3 As Boolean = Me.chkIsEnabled.Checked
                                If checked3 Then
                                    Me.st2 = "Yes"
                                Else
                                    Me.st2 = "No"
                                End If
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = If(("Update EmailSetting set ServerName=@d1, SMTPAddress=@d2, Username=@d3, Password=@d4, Port=@d5, TLS_SSL_Required=@d6, IsDefault=@d7, IsActive=@d8 where ID=" + Me.txtID.Text), "")
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.cmbServerName.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtSMTPAddress.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtEmailID.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d4", ModFunc.Encrypt(Me.txtPassword.Text))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtPort.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Me.cmbTSRequired.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Me.st1)
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Me.st2)
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                                MessageBox.Show("Successfully updated", "Email Setting", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                Me.btnUpdate.Enabled = False
                                Me.Getdata()
                            Catch ex As Exception
                                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            End Try
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Token: 0x0600162B RID: 5675 RVA: 0x001209C8 File Offset: 0x0011EBC8
    Private Sub cmbServerName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbServerName.SelectedIndexChanged
        Dim flag As Boolean = Me.cmbServerName.SelectedIndex = 0
        If flag Then
            Me.txtSMTPAddress.Text = "smtp.mail.yahoo.com"
            Me.txtPort.Text = Conversions.ToString(465)
        End If
        Dim flag2 As Boolean = Me.cmbServerName.SelectedIndex = 1
        If flag2 Then
            Me.txtSMTPAddress.Text = "smtp.gmail.com"
            Me.txtPort.Text = Conversions.ToString(587)
        End If
        Dim flag3 As Boolean = Me.cmbServerName.SelectedIndex = 2
        If flag3 Then
            Me.txtSMTPAddress.Text = "smtp.live.com"
            Me.txtPort.Text = Conversions.ToString(587)
        End If
        Dim flag4 As Boolean = Me.cmbServerName.SelectedIndex = 3
        If flag4 Then
            Me.txtSMTPAddress.Text = "smtp.office365.com"
            Me.txtPort.Text = Conversions.ToString(587)
        End If
        Dim flag5 As Boolean = Me.cmbServerName.SelectedIndex = 4
        If flag5 Then
            Me.txtSMTPAddress.Text = "smtp.aol.com"
            Me.txtPort.Text = Conversions.ToString(587)
        End If
    End Sub

    ' Token: 0x0600162C RID: 5676 RVA: 0x00120B00 File Offset: 0x0011ED00
    Private Sub txtPort_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPort.KeyPress
        Dim flag As Boolean = (e.KeyChar < "0"c Or e.KeyChar > "9"c) And e.KeyChar <> vbBack
        If flag Then
            e.Handled = True
        End If
    End Sub

    ' Token: 0x0600162D RID: 5677 RVA: 0x00120B40 File Offset: 0x0011ED40
    Private Sub dgw_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgw.CellFormatting
        Dim flag As Boolean = e.ColumnIndex = 4 AndAlso e.Value IsNot Nothing
        If flag Then
            Me.dgw.Rows(e.RowIndex).Tag = RuntimeHelpers.GetObjectValue(e.Value)
            e.Value = New String("●"c, e.Value.ToString().Length)
        End If
    End Sub

    ' Token: 0x0600162E RID: 5678 RVA: 0x00120BB4 File Offset: 0x0011EDB4
    Private Sub dgw_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles dgw.EditingControlShowing
        Dim flag As Boolean = Me.dgw.CurrentCell.ColumnIndex = 4
        If flag Then
            Dim textBox As TextBox = TryCast(e.Control, TextBox)
            Dim flag2 As Boolean = textBox IsNot Nothing
            If flag2 Then
                textBox.UseSystemPasswordChar = True
            End If
        Else
            Dim textBox2 As TextBox = TryCast(e.Control, TextBox)
            Dim flag3 As Boolean = textBox2 IsNot Nothing
            If flag3 Then
                textBox2.UseSystemPasswordChar = False
            End If
        End If
    End Sub

    ' Token: 0x0600162F RID: 5679 RVA: 0x00120C1C File Offset: 0x0011EE1C
    Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim text As String = "@"
        Dim flag As Boolean = e.KeyChar <> vbBack
        If flag Then
            Dim flag2 As Boolean = Strings.Asc(e.KeyChar) < 97 Or Strings.Asc(e.KeyChar) > 122
            If flag2 Then
                Dim flag3 As Boolean = Strings.Asc(e.KeyChar) <> 46 And Strings.Asc(e.KeyChar) <> 95
                If flag3 Then
                    Dim flag4 As Boolean = Strings.Asc(e.KeyChar) < 48 Or Strings.Asc(e.KeyChar) > 57
                    If flag4 Then
                        Dim flag5 As Boolean = text.IndexOf(e.KeyChar) = -1
                        If flag5 Then
                            e.Handled = True
                        Else
                            Dim flag6 As Boolean = Me.txtEmailID.Text.Contains("@") And Operators.CompareString(Conversions.ToString(e.KeyChar), "@", False) = 0
                            If flag6 Then
                                e.Handled = True
                            End If
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Token: 0x06001630 RID: 5680 RVA: 0x00120D24 File Offset: 0x0011EF24
    Private Sub txtEmailID_Validating(sender As Object, e As CancelEventArgs) Handles txtEmailID.Validating
        Dim pattern As String = "^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z][a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$"
        Dim match As Match = Regex.Match(Me.txtEmailID.Text.Trim(), pattern, RegexOptions.IgnoreCase)
        Dim success As Boolean = match.Success
        If Not success Then
            MessageBox.Show("Please enter a valid email id", "Checking")
            Me.txtEmailID.Clear()
        End If
    End Sub
    Private st1 As String

    ' Token: 0x040006C8 RID: 1736
    Private st2 As String

    ' Token: 0x040006C9 RID: 1737
    Private st3 As String
End Class