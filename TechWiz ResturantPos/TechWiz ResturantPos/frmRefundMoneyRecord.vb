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


Public Class frmRefundMoneyRecord
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x060012C3 RID: 4803 RVA: 0x00105680 File Offset: 0x00103880
    Public Sub GetData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID,Date, RTRIM(Member.MemberID),RTRIM(Name),Credit FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Label like N'Added the refund%' order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060012C4 RID: 4804 RVA: 0x00105790 File Offset: 0x00103990
    Private Sub frmLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
    End Sub

    ' Token: 0x060012C5 RID: 4805 RVA: 0x0010579A File Offset: 0x0010399A
    Public Sub Reset()
        Me.txtMemberName.Text = ""
        Me.dtpDateFrom.Value = DateAndTime.Today
        Me.dtpDateTo.Value = DateAndTime.Today
        Me.GetData()
    End Sub

    ' Token: 0x060012C6 RID: 4806 RVA: 0x001057D7 File Offset: 0x001039D7
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x060012C7 RID: 4807 RVA: 0x000042FC File Offset: 0x000024FC


    ' Token: 0x060012C8 RID: 4808 RVA: 0x001057E1 File Offset: 0x001039E1
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    ' Token: 0x060012C9 RID: 4809 RVA: 0x001057F0 File Offset: 0x001039F0
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Refund", False) = 0
                If flag2 Then
                    Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                    MyBase.Hide()
                    frmRefundMoney.Show()
                    frmRefundMoney.txtID.Text = dataGridViewRow.Cells(0).Value.ToString()
                    frmRefundMoney.dtpEntryDate.Text = dataGridViewRow.Cells(1).Value.ToString()
                    frmRefundMoney.txtMemberID.Text = dataGridViewRow.Cells(2).Value.ToString()
                    frmRefundMoney.txtMemberName.Text = dataGridViewRow.Cells(3).Value.ToString()
                    frmRefundMoney.txtAmount.Text = dataGridViewRow.Cells(4).Value.ToString()
                    frmRefundMoney.btnSave.Enabled = False
                    frmRefundMoney.btnUpdate.Enabled = True
                    frmRefundMoney.btnDelete.Enabled = True
                    frmRefundMoney.dtpEntryDate.Enabled = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060012CA RID: 4810 RVA: 0x001059D8 File Offset: 0x00103BD8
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

    ' Token: 0x060012CB RID: 4811 RVA: 0x00105AC0 File Offset: 0x00103CC0
    Private Sub txtGuestName_TextChanged(sender As Object, e As EventArgs)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID,Date, RTRIM(Member.MemberID),RTRIM(Name),Credit FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Label like N'Added the refund%' and Name like '%" + Me.txtMemberName.Text + "%' order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060012CC RID: 4812 RVA: 0x00105BE8 File Offset: 0x00103DE8
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID,Date, RTRIM(Member.MemberID),RTRIM(Name),Credit FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Label like N'Added the refund%' and Date >=@d1 and Date < @d2 order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


End Class