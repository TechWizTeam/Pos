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
Public Class frmEmployeeAddFunds

    Public Sub Reset()
        ChVoucher.Checked = False
        ChVoucher.Visible = False
        Me.txtEmployeeID.Text = ""
        Me.txtEmployeeName.Text = ""
        Me.txtAmount.Text = ""
        Me.txtSearchByEmployeeName.Text = ""
        Me.dtpEntryDate.Text = Conversions.ToString(DateAndTime.Now)
        Me.GetData()
        Me.btnDelete.Enabled = False
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.dtpEntryDate.Enabled = True
        TxtDisc.Text = ""

    End Sub

    ' Token: 0x0600135D RID: 4957 RVA: 0x0010A578 File Offset: 0x00108778
    Public Sub GetData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(EmployeeRegistration.EmpId),RTRIM(EmployeeName),IsNull(sum(Credit)-sum(Debit),0) FROM EmployeeRegistration left join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID group by EmployeeName,EmployeeRegistration.EmpId order by EmployeeName"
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
    Sub Voucher()
        Try
            auto2()
            con = New SqlConnection(cs)
            con.Open()
            Dim cb As String = "insert into Voucher( Id, VoucherNo, Date,Name,Details,GrandTotal,PaymentMode) Values (@d1,@d2,@d3,@d4,@d5,@d7,@d6)"
            cmd = New SqlCommand(cb)
            cmd.Parameters.AddWithValue("@d1", Val(txtVoucherID.Text))
            cmd.Parameters.AddWithValue("@d2", txtVoucherNo.Text)
            cmd.Parameters.AddWithValue("@d3", Me.dtpEntryDate.Value)
            cmd.Parameters.AddWithValue("@d4", txtEmployeeName.Text)
            cmd.Parameters.AddWithValue("@d5", Dis)
            cmd.Parameters.AddWithValue("@d7", Math.Abs(Val(txtAmount.Text)))
            cmd.Parameters.AddWithValue("@d6", "كاش")
            cmd.Connection = con
            cmd.ExecuteReader()
            con.Close()
            con = New SqlConnection(cs)
            con.Open()
            Dim cb1 As String = "insert into Voucher_OtherDetails(VoucherID,Particulars,Amount,Note) VALUES (" & txtVoucherID.Text & ",@d1,@d2,@d3)"
            cmd = New SqlCommand(cb1)
            cmd.Connection = con
            ' Prepare command for repeated execution
            cmd.Prepare()
            ' Data to be inserted

            cmd.Parameters.AddWithValue("@d1", Val(txtVoucherID.Text))
            cmd.Parameters.AddWithValue("@d2", txtID.Text)
            cmd.Parameters.AddWithValue("@d3", Math.Abs(Val(txtAmount.Text)))
            cmd.ExecuteNonQuery()
            cmd.Parameters.Clear()


            con.Close()

        Catch ex As Exception

        End Try
    End Sub
    Dim Dis As String
    ' Token: 0x0600135E RID: 4958 RVA: 0x0010A66C File Offset: 0x0010886C
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
        If flag Then
            MessageBox.Show("برجاء اختيار الموظف", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtEmployeeID.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtAmount.Text)) = 0
            If flag2 Then
                MessageBox.Show("برجاء ادخال المبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtAmount.Focus()
            Else
                Try


                    Me.auto()
                    If Val(txtAmount.Text) > 0 Then
                        If TxtDisc.Text = "" Then
                            Dis = "اضافة رصيد لحساب  " & Me.txtEmployeeName.Text
                        Else
                            Dis = TxtDisc.Text
                        End If
                        ModFunc.LedgerSave(Me.dtpEntryDate.Value, Me.txtEmployeeName.Text, Me.txtID.Text, Dis, 0D, Math.Abs(New Decimal(Conversion.Val(Me.txtAmount.Text))), Me.txtEmployeeID.Text)
                        ModFunc.EmployeeLedgerSave(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), Me.txtID.Text, Dis, 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Conversions.ToInteger(Me.txtEmployeeID.Text))
                        Dim st As String = "تم اضافة رصيد لحساب   '" + Me.txtEmployeeName.Text + "' ورقم العملية " + txtID.Text
                        ModFunc.LogFunc(Me.lblUser.Text, st)

                    Else
                        If TxtDisc.Text = "" Then
                            Dis = "سحب مصروفات من حساب " & Me.txtEmployeeName.Text
                        Else
                            Dis = TxtDisc.Text
                        End If



                        ModFunc.EmployeeLedgerSave(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), Me.txtID.Text, Dis, New Decimal(Math.Abs(Conversion.Val(Me.txtAmount.Text))), 0D, Conversions.ToInteger(Me.txtEmployeeID.Text))
                        Dim st As String = "تم سحب مصروفات من حساب '" + Me.txtEmployeeName.Text + "' ورقم العملية " + txtID.Text
                        ModFunc.LogFunc(Me.lblUser.Text, st)

                        If ChVoucher.Checked = True Then
                            Voucher()
                        End If

                    End If


                    MessageBox.Show("Successfully saved", "Entry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnSave.Enabled = False
                    ModClasses.con.Close()
                    Me.GetData()
                    Reset()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x0600135F RID: 4959 RVA: 0x0010A858 File Offset: 0x00108A58
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
        If flag Then
            MessageBox.Show("برجاء اختيار الموظف", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtEmployeeID.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.txtAmount.Text)) = 0
            If flag2 Then
                MessageBox.Show("برجاءادخال المبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtAmount.Focus()
            Else
                Dim Dis As String
                Try

                    If Val(txtAmount.Text) > 0 Then
                        If TxtDisc.Text = "" Then
                            Dis = "اضافة رصيد لحساب  " & Me.txtEmployeeName.Text
                        Else
                            Dis = TxtDisc.Text
                        End If
                        ModFunc.LedgerUpdate(Me.dtpEntryDate.Value, Me.txtEmployeeName.Text, 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Me.txtEmployeeID.Text, Me.txtID.Text, Dis)
                        ModFunc.EmployeeLedgerUpdate(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), 0D, New Decimal(Conversion.Val(Me.txtAmount.Text)), Conversions.ToInteger(Me.txtEmployeeID.Text), Me.txtID.Text, Dis)
                        Dim st As String = "تم تعديل رصيد لحساب   '" + Me.txtEmployeeName.Text + "'  لعملية رقم " + txtID.Text
                        ModFunc.LogFunc(Me.lblUser.Text, st)

                    Else
                        If TxtDisc.Text = "" Then
                            Dis = "سحب مصروفات من حساب " & Me.txtEmployeeName.Text
                        Else
                            Dis = TxtDisc.Text
                        End If
                        ModFunc.EmployeeLedgerUpdate(Me.dtpEntryDate.Value, CInt(Math.Round(Conversion.Val(Me.txtID.Text))), New Decimal(Conversion.Val(Me.txtAmount.Text)), 0D, Conversions.ToInteger(Me.txtEmployeeID.Text), Me.txtID.Text, Dis)
                        Dim st As String = "تم تعديل رصيد لحساب   '" + Me.txtEmployeeName.Text + "'  لعملية رقم " + txtID.Text
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        If ChVoucher.Checked = True Then
                            Voucher()
                        End If
                    End If



                    MessageBox.Show("Successfully updated", "Entry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnUpdate.Enabled = False
                    ModClasses.con.Close()
                    Me.GetData()
                    Reset()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06001360 RID: 4960 RVA: 0x0010AA3C File Offset: 0x00108C3C
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim flag As Boolean = MessageBox.Show("هل متاكد من الحذف?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001361 RID: 4961 RVA: 0x0010AAA4 File Offset: 0x00108CA4
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = If(("delete from EmployeeLedger where id= " + Me.txtID.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                ModFunc.LedgerDelete(Me.txtID.Text, "Added the fund in Employee's Account")
                ModFunc.EmployeeLedgerDelete(Me.txtID.Text, TxtDisc.Text)
                Dim st As String = "تم حذف سجل من حساب الموظف '" + Me.txtEmployeeName.Text + "' لعملية رقم " + txtID.Text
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

    ' Token: 0x06001362 RID: 4962 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x06001363 RID: 4963 RVA: 0x0010AC1C File Offset: 0x00108E1C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001364 RID: 4964 RVA: 0x0010AC26 File Offset: 0x00108E26
    Private Sub frmEmployeeLedger_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
    End Sub

    ' Token: 0x06001365 RID: 4965 RVA: 0x0010AC30 File Offset: 0x00108E30
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtEmployeeID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtEmployeeName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtAmount.Focus()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001366 RID: 4966 RVA: 0x0010ACF0 File Offset: 0x00108EF0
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

    ' Token: 0x06001367 RID: 4967 RVA: 0x0010ADD8 File Offset: 0x00108FD8
    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs)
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

    ' Token: 0x06001368 RID: 4968 RVA: 0x0010AED0 File Offset: 0x001090D0
    Private Sub auto()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT MAX(ID) FROM EmployeeLedger"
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

    ' Token: 0x06001369 RID: 4969 RVA: 0x0010AF9C File Offset: 0x0010919C
    Private Sub btnGetData_Click(sender As Object, e As EventArgs)
        frmEmployeeAddFundsRecord.lblSet.Text = "Add Fund"
        frmEmployeeAddFundsRecord.Reset()
        frmEmployeeAddFundsRecord.ShowDialog()
    End Sub

    ' Token: 0x0600136A RID: 4970 RVA: 0x0010AFDC File Offset: 0x001091DC
    Private Sub txtSearchByEmployeeName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByEmployeeName.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(EmployeeRegistration.EmpId),RTRIM(EmployeeName),IsNull(sum(Credit)-sum(Debit),0) FROM Employee left join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID where EmployeeName like N'%" + Me.txtSearchByEmployeeName.Text + "%' group by EmployeeName,EmployeeRegistration.EmpId order by EmployeeName"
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

    ' Token: 0x0600136B RID: 4971 RVA: 0x0010B0E8 File Offset: 0x001092E8
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.txtSearchByEmployeeName.Text = ""
    End Sub

    ' Token: 0x0600136C RID: 4972 RVA: 0x0010B0FC File Offset: 0x001092FC
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    Private Sub btnGetData_Click_1(sender As Object, e As EventArgs) Handles btnGetData.Click
        frmEmployeeAddFundsRecord.Reset()
        frmEmployeeAddFundsRecord.lblSet.Text = "Add Fund"
        frmEmployeeAddFundsRecord.GetData()
        frmEmployeeAddFundsRecord.ShowDialog()
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmEmployeeRegistration.Reset()
        frmEmployeeRegistration.ShowDialog()
        GetData()
        Reset()
    End Sub
    Private Sub auto2()
        Dim Num As Integer = 0
        con = New SqlConnection(cs)
        con.Open()
        Dim sql As String = ("SELECT MAX(ID) from Voucher")
        cmd = New SqlCommand(sql)
        cmd.Connection = con
        If (IsDBNull(cmd.ExecuteScalar)) Then
            Num = 1
            txtVoucherID.Text = Num.ToString
            txtVoucherNo.Text = "V-" + Num.ToString
        Else
            Num = cmd.ExecuteScalar + 1
            txtVoucherID.Text = Num.ToString
            txtVoucherNo.Text = "V-" + Num.ToString
        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub

    Private Sub txtAmount_TextChanged_1(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        Try
            If Val(txtAmount.Text) < 0 Then
                ChVoucher.Visible = True
                ChVoucher.Checked = True
            Else
                ChVoucher.Visible = False
                ChVoucher.Checked = False

            End If



        Catch ex As Exception
        End Try
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub ChVoucher_CheckedChanged(sender As Object)

    End Sub

    Private Sub MetroSetCheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ChVoucher.CheckedChanged

    End Sub
End Class