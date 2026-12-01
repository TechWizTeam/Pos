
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
Public Class frmMemberBalance

    Public Sub Reset()
        Me.txtMemberID.Text = ""
        Me.txtMemberName.Text = ""
        Me.GetData()
    End Sub

    ' Token: 0x060011EE RID: 4590 RVA: 0x000FF5F8 File Offset: 0x000FD7F8
    Public Sub GetData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID,RTRIM(Name),RTRIM(ContactNo),IsNull(sum(Credit)-sum(Debit),0) FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID group by Member.MemberID,name,ContactNo order by Name", ModClasses.con)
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

    ' Token: 0x060011EF RID: 4591 RVA: 0x000FD877 File Offset: 0x000FBA77
    Private Sub frmMemberBalance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    ' Token: 0x060011F0 RID: 4592 RVA: 0x000FF6F8 File Offset: 0x000FD8F8
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID,RTRIM(Name),RTRIM(ContactNo),IsNull(sum(Credit)-sum(Debit),0) FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Name like N'%" + Me.txtMemberName.Text + "%' group by Member.MemberID,name,ContactNo order by Name", ModClasses.con)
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

    ' Token: 0x060011F1 RID: 4593 RVA: 0x000FF810 File Offset: 0x000FDA10
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID,RTRIM(Name),RTRIM(ContactNo),IsNull(sum(Credit)-sum(Debit),0) FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Member.MemberID like N'%" + Me.txtMemberID.Text + "%' group by Member.MemberID,name,ContactNo order by Name", ModClasses.con)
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

    ' Token: 0x060011F2 RID: 4594 RVA: 0x000FF928 File Offset: 0x000FDB28
    Private Sub txtMemberID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMemberID.KeyDown
        Try
            Dim flag As Boolean = e.KeyCode = Keys.[Return]
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT Member.MemberID,RTRIM(Name),RTRIM(ContactNo),IsNull(sum(Credit)-sum(Debit),0) FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID where Member.MemberID like '%" + Me.txtMemberID.Text + "%' group by Member.MemberID,name,ContactNo order by Name", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.dgw.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060011F3 RID: 4595 RVA: 0x000FFA50 File Offset: 0x000FDC50
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.txtMemberID.Focus()
    End Sub

    ' Token: 0x060011F4 RID: 4596 RVA: 0x000FFA5F File Offset: 0x000FDC5F
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellDoubleClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "HD", False) = 0
                If flag2 Then
                    Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                    Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreaterEqual(dataGridViewRow.Cells(3).Value, Conversion.Val(Me.lblAmount.Text), False)
                    If flag3 Then
                        MyBase.Hide()
                        frmPOS.Show()
                        frmPOS.lblPaymentMode2.Text = "RPOS Card"
                        frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow.Cells(0).Value)
                    Else
                        MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End If
                End If
                Dim flag4 As Boolean = Operators.CompareString(Me.lblSet.Text, "Dine In Billing", False) = 0
                If flag4 Then
                    Dim dataGridViewRow2 As DataGridViewRow = Me.dgw.SelectedRows(0)
                    Dim flag5 As Boolean = Operators.ConditionalCompareObjectGreaterEqual(dataGridViewRow2.Cells(3).Value, Conversion.Val(Me.lblAmount.Text), False)
                    If flag5 Then
                        Dim flag6 As Boolean = Operators.CompareString(Me.lblTempAmount.Text, "", False) = 0
                        If flag6 Then
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow2.Cells(0).Value)
                            frmPOS.txtCash.Text = Me.lblAmount.Text
                        Else
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow2.Cells(0).Value)
                            frmPOS.txtCash.Text = Me.lblTempAmount.Text
                        End If
                    Else
                        MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End If
                End If
                Dim flag7 As Boolean = Operators.CompareString(Me.lblSet.Text, "TA", False) = 0
                If flag7 Then
                    Dim dataGridViewRow3 As DataGridViewRow = Me.dgw.SelectedRows(0)
                    Dim flag8 As Boolean = Operators.ConditionalCompareObjectGreaterEqual(dataGridViewRow3.Cells(3).Value, Conversion.Val(Me.lblAmount.Text), False)
                    If flag8 Then
                        Dim flag9 As Boolean = Operators.CompareString(Me.lblTempAmount.Text, "", False) = 0
                        If flag9 Then
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode1.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow3.Cells(0).Value)
                            frmPOS.txtCash1.Text = Me.lblAmount.Text
                        Else
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode1.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow3.Cells(0).Value)
                            frmPOS.txtCash1.Text = Me.lblTempAmount.Text
                        End If
                    Else
                        MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End If
                End If
                Dim flag10 As Boolean = Operators.CompareString(Me.lblSet.Text, "EB", False) = 0
                If flag10 Then
                    Dim dataGridViewRow4 As DataGridViewRow = Me.dgw.SelectedRows(0)
                    Dim flag11 As Boolean = Operators.ConditionalCompareObjectGreaterEqual(dataGridViewRow4.Cells(3).Value, Conversion.Val(Me.lblAmount.Text), False)
                    If flag11 Then
                        Dim flag12 As Boolean = Operators.CompareString(Me.lblTempAmount.Text, "", False) = 0
                        If flag12 Then
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode3.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow4.Cells(0).Value)
                            frmPOS.txtCash3.Text = Me.lblAmount.Text
                        Else
                            MyBase.Hide()
                            frmPOS.Show()
                            frmPOS.lblPaymentMode3.Text = "RPOS Card"
                            frmPOS.lblMemberID.Text = Conversions.ToString(dataGridViewRow4.Cells(0).Value)
                            frmPOS.txtCash3.Text = Me.lblTempAmount.Text
                        End If
                    Else
                        MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End If
                End If
                Me.lblTempAmount.Text = ""
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060011F5 RID: 4597 RVA: 0x000FFA6C File Offset: 0x000FDC6C
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
     
    End Sub

    ' Token: 0x060011F6 RID: 4598 RVA: 0x001000B8 File Offset: 0x000FE2B8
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

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class