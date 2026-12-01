Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmWalletType
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x060014F0 RID: 5360 RVA: 0x00114E14 File Offset: 0x00113014
    Public Sub Reset()
        Me.txtWalletType.Text = ""
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.btnUpdate.Enabled = False
        Me.txtWalletType.Focus()
    End Sub

    ' Token: 0x060014F1 RID: 5361 RVA: 0x00114E66 File Offset: 0x00113066
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x060014F2 RID: 5362 RVA: 0x00114E70 File Offset: 0x00113070
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtWalletType.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter Wallet Type", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtWalletType.Focus()
        Else
            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select WalletType from Wallet where WalletType=@d1"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Wallet Type Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Me.txtWalletType.Text = ""
                    Me.txtWalletType.Focus()
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = "insert into Wallet(WalletType) VALUES (@d1)"
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim st As String = "added the new Wallet Type '" + Me.txtWalletType.Text + "'"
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

    ' Token: 0x060014F3 RID: 5363 RVA: 0x001150B8 File Offset: 0x001132B8
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtWalletType.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter Wallet Type", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtWalletType.Focus()
        Else
            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "Update RestaurantPOS_BillingInfoEB set PaymentMode=@d1 where PaymentMode=@d2"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtType.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "Update RestaurantPOS_BillingInfoHD set PaymentMode=@d1 where PaymentMode=@d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtType.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText3 As String = "Update RestaurantPOS_BillingInfoTA set PaymentMode=@d1 where PaymentMode=@d2"
                ModClasses.cmd = New SqlCommand(cmdText3)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtType.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText4 As String = "Update RestaurantPOS_BillingInfoKOT set PaymentMode=@d1 where PaymentMode=@d2"
                ModClasses.cmd = New SqlCommand(cmdText4)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtType.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText5 As String = "Update Wallet set WalletType=@d1 where WalletType=@d2"
                ModClasses.cmd = New SqlCommand(cmdText5)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtWalletType.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtType.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                Dim st As String = "updated the Wallet Type '" + Me.txtWalletType.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully updated", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.btnUpdate.Enabled = False
                Me.Getdata()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    ' Token: 0x060014F4 RID: 5364 RVA: 0x0011547C File Offset: 0x0011367C
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from Wallet where Wallettype=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtType.Text)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                Dim st As String = "deleted the Wallet Type '" + Me.txtWalletType.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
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

    ' Token: 0x060014F5 RID: 5365 RVA: 0x001155CC File Offset: 0x001137CC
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

    ' Token: 0x060014F6 RID: 5366 RVA: 0x00115634 File Offset: 0x00113834
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtType.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtWalletType.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060014F7 RID: 5367 RVA: 0x00115710 File Offset: 0x00113910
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

    ' Token: 0x060014F8 RID: 5368 RVA: 0x001157F8 File Offset: 0x001139F8
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(WalletType) from Wallet order by Wallettype", ModClasses.con)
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

    ' Token: 0x060014F9 RID: 5369 RVA: 0x001158D0 File Offset: 0x00113AD0
    Private Sub frmtype_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    Private Sub btnClose_Click_1(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class