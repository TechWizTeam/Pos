Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmPizzaSize

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x06000275 RID: 629 RVA: 0x00015A08 File Offset: 0x00013C08
    Public Sub Reset()
        Me.txtPizzaSize.Text = ""
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.btnUpdate.Enabled = False
        Me.txtPizzaSize.Focus()
    End Sub

    ' Token: 0x06000276 RID: 630 RVA: 0x00015A5A File Offset: 0x00013C5A
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06000277 RID: 631 RVA: 0x00015A64 File Offset: 0x00013C64
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtPizzaSize.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter Pizza Size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPizzaSize.Focus()
        Else
            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select Size from PizzaSize where Size=@d1"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaSize.Text)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Pizza Size Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Me.txtPizzaSize.Text = ""
                    Me.txtPizzaSize.Focus()
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = "insert into PizzaSize(Size) VALUES (@d1)"
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaSize.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim st As String = "added the new Pizza Size '" + Me.txtPizzaSize.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully Saved", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnSave.Enabled = False
                    Me.Getdata()
                    Me.Reset()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    ' Token: 0x06000278 RID: 632 RVA: 0x00015CAC File Offset: 0x00013EAC
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtPizzaSize.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter Pizza Size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPizzaSize.Focus()
        Else
            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "Update PizzaSize set Size=@d1 where Size=@d2"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaSize.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtSize.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                Dim st As String = "updated the Pizza Size '" + Me.txtPizzaSize.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully updated", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.btnUpdate.Enabled = False
                Me.Getdata()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    ' Token: 0x06000279 RID: 633 RVA: 0x00015E18 File Offset: 0x00014018
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Size from PizzaSize,PizzaTopping where PizzaSize.Size=PizzaTopping.PizzaSize and Size=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtSize.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("Unable to delete..Already in use in Pizza Toppings", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select Size from PizzaSize,PizzaMaster where PizzaSize.Size=PizzaMaster.PizzaSize and Size=@d1"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtSize.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    MessageBox.Show("Unable to delete..Already in use in Pizza Master", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag4 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText3 As String = "delete from PizzaSize where Size=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText3)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtSize.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
                    Dim flag5 As Boolean = num > 0
                    If flag5 Then
                        Dim st As String = "deleted the Pizza Size '" + Me.txtPizzaSize.Text + "'"
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                        Me.Getdata()
                        Me.Reset()
                    Else
                        MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                        Me.Reset()
                    End If
                    Dim flag6 As Boolean = ModClasses.con.State = ConnectionState.Open
                    If flag6 Then
                        ModClasses.con.Close()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600027A RID: 634 RVA: 0x000160E0 File Offset: 0x000142E0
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

    ' Token: 0x0600027B RID: 635 RVA: 0x00016148 File Offset: 0x00014348
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtSize.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtPizzaSize.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600027C RID: 636 RVA: 0x00016224 File Offset: 0x00014424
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

    ' Token: 0x0600027D RID: 637 RVA: 0x0001630C File Offset: 0x0001450C
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(Size) from PizzaSize order by Size", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600027E RID: 638 RVA: 0x000163E4 File Offset: 0x000145E4
    Private Sub frmtype_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class