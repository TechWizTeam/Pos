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
Public Class frmEmployeeAddFundsRecord

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x0600139D RID: 5021 RVA: 0x0010C62C File Offset: 0x0010A82C
    Public Sub GetData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID, RTRIM(EmployeeRegistration.EmpId),RTRIM(EmployeeName),(Debit),(Credit),Date,Label FROM EmployeeRegistration Inner join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600139E RID: 5022 RVA: 0x0010C73C File Offset: 0x0010A93C
    Private Sub frmLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
    End Sub

    ' Token: 0x0600139F RID: 5023 RVA: 0x0010C746 File Offset: 0x0010A946
    Public Sub Reset()
        Me.txtEmployeeName.Text = ""
        Me.dtpDateFrom.Value = DateAndTime.Today
        Me.dtpDateTo.Value = DateAndTime.Today
        Me.GetData()
    End Sub

    ' Token: 0x060013A0 RID: 5024 RVA: 0x0010C783 File Offset: 0x0010A983
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x060013A1 RID: 5025 RVA: 0x000042FC File Offset: 0x000024FC


    ' Token: 0x060013A2 RID: 5026 RVA: 0x0010C78D File Offset: 0x0010A98D
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    ' Token: 0x060013A3 RID: 5027 RVA: 0x0010C79C File Offset: 0x0010A99C
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Add Fund", False) = 0
                If flag2 Then
                    Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                    MyBase.Hide()
                    frmEmployeeAddFunds.Show()
                    frmEmployeeAddFunds.txtID.Text = dataGridViewRow.Cells(0).Value.ToString()
                    frmEmployeeAddFunds.dtpEntryDate.Text = dataGridViewRow.Cells(5).Value.ToString()
                    frmEmployeeAddFunds.txtEmployeeID.Text = dataGridViewRow.Cells(1).Value.ToString()
                    frmEmployeeAddFunds.txtEmployeeName.Text = dataGridViewRow.Cells(2).Value.ToString()



                    If Val(dataGridViewRow.Cells(4).Value.ToString()) = 0 Then

                        frmEmployeeAddFunds.txtAmount.Text = Val(dataGridViewRow.Cells(3).Value.ToString()) * Val(-1)
                    Else
                        frmEmployeeAddFunds.txtAmount.Text = dataGridViewRow.Cells(4).Value.ToString()

                    End If




                    frmEmployeeAddFunds.TxtDisc.Text = dataGridViewRow.Cells(6).Value.ToString()
                    frmEmployeeAddFunds.btnSave.Enabled = False


                    If frmLogin.UserType.Text = "Owner" Then
                        frmEmployeeAddFunds.btnUpdate.Enabled = True
                        frmEmployeeAddFunds.btnDelete.Enabled = True
                    Else
                        frmEmployeeAddFunds.btnDelete.Enabled = False
                        frmEmployeeAddFunds.btnUpdate.Enabled = False
                    End If
                    frmEmployeeAddFunds.dtpEntryDate.Enabled = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060013A4 RID: 5028 RVA: 0x0010C984 File Offset: 0x0010AB84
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

    ' Token: 0x060013A5 RID: 5029 RVA: 0x0010CA6C File Offset: 0x0010AC6C
    Private Sub txtGuestName_TextChanged(sender As Object, e As EventArgs) Handles txtEmployeeName.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID, RTRIM(EmployeeRegistration.EmpId),RTRIM(EmployeeName),(Debit),(Credit),Date,Label FROM EmployeeRegistration Inner join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID where EmployeeName like N'%" + Me.txtEmployeeName.Text + "%' order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060013A6 RID: 5030 RVA: 0x0010CB94 File Offset: 0x0010AD94
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT ID,RTRIM(EmployeeRegistration.EmpId),RTRIM(EmployeeName),(Debit),(Credit),Date,Label FROM EmployeeRegistration Inner join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID where Date >=@d1 and Date < @d2 order by Date"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(5)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub groupBox3_Enter(sender As Object, e As EventArgs) Handles groupBox3.Enter

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub
End Class