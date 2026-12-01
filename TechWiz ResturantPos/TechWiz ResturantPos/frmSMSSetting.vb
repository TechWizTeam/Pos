Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmSMSSetting
    Public Sub Reset()
        Me.txtAPIURL.Text = ""
        Me.chkIsDefault.Checked = False
        Me.chkIsEnabled.Checked = True
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.btnUpdate.Enabled = False
    End Sub

    ' Token: 0x06001578 RID: 5496 RVA: 0x0011997C File Offset: 0x00117B7C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001579 RID: 5497 RVA: 0x00119988 File Offset: 0x00117B88
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtAPIURL.Text)) = 0
        If flag Then
            MessageBox.Show("Please enter API URL", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtAPIURL.Focus()
        Else
            Try
                Dim checked As Boolean = Me.chkIsDefault.Checked
                If checked Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "select IsDefault from SMSSetting where IsDefault='Yes'"
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag2 As Boolean = ModClasses.rdr.Read()
                    If flag2 Then
                        MessageBox.Show("Other HTTP API is already set as default", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag3 Then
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
                Dim cmdText2 As String = "insert into SMSSetting(APIURL,IsDefault,IsEnabled) VALUES (@d1,@d2,@d3)"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtAPIURL.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.st1)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.st2)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                MessageBox.Show("Successfully saved", "Setting", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.btnSave.Enabled = False
                Me.Getdata()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    ' Token: 0x0600157A RID: 5498 RVA: 0x00119BE4 File Offset: 0x00117DE4
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT ID,RTRIM(APIURL), RTRIM(IsEnabled), RTRIM(IsDefault) from SMSSetting", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600157B RID: 5499 RVA: 0x00119CE4 File Offset: 0x00117EE4
    Private Sub frmSMSSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x0600157C RID: 5500 RVA: 0x00119CF0 File Offset: 0x00117EF0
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

    ' Token: 0x0600157D RID: 5501 RVA: 0x00119D58 File Offset: 0x00117F58
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from SMSSetting where ID=@d1"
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

    ' Token: 0x0600157E RID: 5502 RVA: 0x00119E78 File Offset: 0x00118078
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtID.Text = Conversions.ToString(dataGridViewRow.Cells(0).Value)
                Me.txtAPIURL.Text = dataGridViewRow.Cells(1).Value.ToString()
                Dim flag2 As Boolean = Operators.CompareString(dataGridViewRow.Cells(3).Value.ToString(), "Yes", False) = 0
                If flag2 Then
                    Me.chkIsDefault.Checked = True
                Else
                    Me.chkIsDefault.Checked = False
                End If
                Dim flag3 As Boolean = Operators.CompareString(dataGridViewRow.Cells(2).Value.ToString(), "Yes", False) = 0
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

    ' Token: 0x0600157F RID: 5503 RVA: 0x00119FF4 File Offset: 0x001181F4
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

    ' Token: 0x0400067F RID: 1663
    Private st1 As String

    ' Token: 0x04000680 RID: 1664
    Private st2 As String

    ' Token: 0x04000681 RID: 1665
    Private st3 As String
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtAPIURL.Text)) = 0
        If flag Then
            MessageBox.Show("Please enter API URL", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtAPIURL.Focus()
        Else
            Try
                Dim checked As Boolean = Me.chkIsDefault.Checked
                If checked Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "Update SMSSetting set IsDefault='No'"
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
                Dim cmdText2 As String = If(("Update SMSSetting set APIURL=@d1,IsDefault=@d2,IsEnabled=@d3 where ID=" + Me.txtID.Text), "")
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtAPIURL.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.st1)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.st2)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                MessageBox.Show("Successfully updated", "Setting", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.btnUpdate.Enabled = False
                Me.Getdata()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

End Class