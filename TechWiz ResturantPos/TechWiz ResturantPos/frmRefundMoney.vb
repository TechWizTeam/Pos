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



Public Class frmRefundMoney

    Public Sub Reset()
        Me.txtMemberID.Text = ""
        Me.txtMemberName.Text = ""
        Me.txtAmount.Text = ""
        Me.txtSearchByMemberName.Text = ""
        Me.dtpEntryDate.Text = Conversions.ToString(DateAndTime.Now)
        Me.GetData()
        Me.btnDelete.Enabled = False
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.dtpEntryDate.Enabled = True
    End Sub

    ' Token: 0x0600130D RID: 4877 RVA: 0x00107BB8 File Offset: 0x00105DB8
    Public Sub GetData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(Member.MemberID),RTRIM(Name),IsNull(sum(Credit)-sum(Debit),0) FROM Member left join MemberLedger on Member.MemberID=MemberLedger.MemberID group by name,Member.MemberID order by Name"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600130E RID: 4878 RVA: 0x00107CAC File Offset: 0x00105EAC
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtMemberID.Text)) = 0
        If flag Then
            MessageBox.Show("Please retrieve Member info", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtMemberID.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtAmount.Text)) = 0
            If flag2 Then
                MessageBox.Show("Please enter Amount", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtAmount.Focus()
            Else
                Try
                    Me.auto()
                    ModFunc.LedgerSave(Me.dtpEntryDate.Value, Me.txtMemberName.Text, Me.txtID.Text, "Added the refund in Member's Account", 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Me.txtMemberID.Text)
                    ModFunc.MemberLedgerSave(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), Me.txtID.Text, "Added the refund in Member's Account", 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Conversions.ToInteger(Me.txtMemberID.Text))
                    Dim st As String = "added the refund in Member's Account having transaction id '" + Me.txtID.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully saved", "Entry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnSave.Enabled = False
                    ModClasses.con.Close()
                    Me.GetData()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x0600130F RID: 4879 RVA: 0x00107E98 File Offset: 0x00106098
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtMemberID.Text)) = 0
        If flag Then
            MessageBox.Show("Please retrieve Member info", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtMemberID.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtAmount.Text)) = 0
            If flag2 Then
                MessageBox.Show("Please enter Amount", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtAmount.Focus()
            Else
                Try
                    ModFunc.LedgerUpdate(Me.dtpEntryDate.Value, Me.txtMemberName.Text, 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Me.txtMemberID.Text, Me.txtID.Text, "Added the refund in Member's Account")
                    ModFunc.MemberLedgerUpdate(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Conversions.ToInteger(Me.txtMemberID.Text), Me.txtID.Text, "Added the refund in Member's Account")
                    Dim st As String = "updated the Member's Account (refund Entry) having id '" + Me.txtID.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully updated", "Entry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnUpdate.Enabled = False
                    ModClasses.con.Close()
                    Me.GetData()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06001310 RID: 4880 RVA: 0x0010807C File Offset: 0x0010627C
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

    ' Token: 0x06001311 RID: 4881 RVA: 0x001080E4 File Offset: 0x001062E4
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = If(("delete from MemberLedger where id=" + Me.txtID.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                ModFunc.LedgerDelete(Me.txtID.Text, "Added the refund in Member's Account")
                ModFunc.MemberLedgerDelete(Me.txtID.Text, "Added the refund in Member's Account")
                Dim st As String = "Deleted the Member's Account (refund Entry) having id '" + Me.txtID.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.GetData()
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

    ' Token: 0x06001312 RID: 4882 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x06001313 RID: 4883 RVA: 0x0010825C File Offset: 0x0010645C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001314 RID: 4884 RVA: 0x00108266 File Offset: 0x00106466
    Private Sub frmMemberLedger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
    End Sub

    ' Token: 0x06001315 RID: 4885 RVA: 0x00108270 File Offset: 0x00106470
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtMemberID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtMemberName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtAmount.Focus()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001316 RID: 4886 RVA: 0x00108330 File Offset: 0x00106530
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

    ' Token: 0x06001317 RID: 4887 RVA: 0x00108418 File Offset: 0x00106618
    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtAmount.Text
                Dim selectionStart As Integer = Me.txtAmount.SelectionStart
                Dim selectionLength As Integer = Me.txtAmount.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim s As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(s, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim s2 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(s2, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06001318 RID: 4888 RVA: 0x00108510 File Offset: 0x00106710
    Private Sub auto()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT MAX(ID) FROM MemberLedger"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Connection = ModClasses.con
        Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
        If flag Then
            Dim num As Integer = 1
            Me.txtID.Text = num.ToString()
        Else
            Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
            Me.txtID.Text = num.ToString()
        End If
        ModClasses.cmd.Dispose()
        ModClasses.con.Close()
        ModClasses.con.Dispose()
    End Sub

    ' Token: 0x06001319 RID: 4889 RVA: 0x001085DC File Offset: 0x001067DC
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        frmRefundMoneyRecord.lblSet.Text = "Refund"
        frmRefundMoneyRecord.Reset()
        frmRefundMoneyRecord.ShowDialog()
    End Sub

    ' Token: 0x0600131A RID: 4890 RVA: 0x0010861C File Offset: 0x0010681C
    Private Sub txtSearchByMemberName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByMemberName.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(Member.MemberID),RTRIM(Name),IsNull(sum(Credit)-sum(Debit),0) FROM Member left join MemberLedger on Member.MemberID=MemberLedger.MemberID where Name like N'%" + Me.txtSearchByMemberName.Text + "%' group by name,Member.MemberID order by Name"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600131B RID: 4891 RVA: 0x00108728 File Offset: 0x00106928
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.txtSearchByMemberName.Text = ""
    End Sub

    ' Token: 0x0600131C RID: 4892 RVA: 0x0010873C File Offset: 0x0010693C
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class