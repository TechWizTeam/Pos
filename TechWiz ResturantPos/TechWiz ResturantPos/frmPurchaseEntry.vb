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
Public Class frmPurchaseEntry
    Private Function GenerateID() As String
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        Dim text As String = "0000"
        Try
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM Purchase ORDER BY ST_ID DESC", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim hasRows As Boolean = ModClasses.rdr.HasRows
            If hasRows Then
                ModClasses.rdr.Read()
                text = Conversions.ToString(ModClasses.rdr("ST_ID"))
            End If
            ModClasses.rdr.Close()
            text = Conversions.ToString(Conversions.ToDouble(text) + 1.0)
            Dim flag As Boolean = Conversions.ToDouble(text) <= 9.0
            If flag Then
                text = "000" + text
            Else
                Dim flag2 As Boolean = Conversions.ToDouble(text) <= 99.0
                If flag2 Then
                    text = "00" + text
                Else
                    Dim flag3 As Boolean = Conversions.ToDouble(text) <= 999.0
                    If flag3 Then
                        text = "0" + text
                    End If
                End If
            End If
        Catch ex As Exception
            Dim flag4 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag4 Then
                ModClasses.con.Close()
            End If
            text = "0000"
        End Try
        Return text
    End Function

    ' Token: 0x06002548 RID: 9544 RVA: 0x001975E0 File Offset: 0x001957E0
    Public Sub auto()
        Try
            Me.txtST_ID.Text = Me.GenerateID()
            Me.txtInvoiceNo.Text = "PO-" + Me.GenerateID()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002549 RID: 9545 RVA: 0x00197654 File Offset: 0x00195854
    Public Sub Reset()
        Me.txtAddress.Text = ""
        Me.txtBalance.Text = ""
        Me.txtCity.Text = ""
        Me.txtContactNo.Text = ""
        Me.txtDiscPer.Text = "0.00"
        Me.txtDisc.Text = "0.00"
        Me.txtSubTotal.Text = ""
        Me.txtTotal.Text = ""
        Me.txtSupplierID.Text = ""
        Me.txtSupplierName.Text = ""
        Me.txtSup_ID.Text = ""
        Me.txtHSTPer.Text = "0.00"
        Me.txtHSTAmt.Text = "0.00"
        Me.txtFreightCharges.Text = "0.00"
        Me.txtGrandTotal.Text = ""
        Me.txtInvoiceNo.Text = ""
        Me.txtOtherCharges.Text = "0.00"
        Me.txtPreviousDue.Text = "0.00"
        Me.txtRemarks.Text = ""
        Me.txtRoundOff.Text = "0.00"
        Me.txtTotalPaid.Text = "0.00"
        Me.cmbPurchaseType.SelectedIndex = 1
        Me.dtpDate.Value = DateAndTime.Today
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.DataGridView1.Enabled = True
        Me.btnAdd.Enabled = True
        Me.pnlCalc.Enabled = True
        Me.btnRemove.Enabled = False
        Me.lblBalance.Text = "0.00"
        Me.txtTotalPaid.[ReadOnly] = True
        Me.txtTotalPaid.Enabled = False
        Me.DataGridView1.Rows.Clear()
        Me.btnSelection.Enabled = True
        Me.lblSet.Text = ""
        Me.Clear()
        Me.auto()
    End Sub

    ' Token: 0x0600254A RID: 9546 RVA: 0x0019789C File Offset: 0x00195A9C
    Public Function SubTotal() As Double
        Dim num As Double = 0.0
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(5).Value))
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x0600254B RID: 9547 RVA: 0x00197960 File Offset: 0x00195B60
    Public Sub Clear()
        Me.cmbProductName.Text = ""
        Me.cmbWarehouse.SelectedIndex = -1
        Me.lblUnit.Visible = False
        Me.chkHasExpiryDate.Checked = False
        Me.dtpExpiryDate.Enabled = False
        Me.txtQty.Text = ""
        Me.txtPricePerQty.Text = ""
        Me.txtTotalAmount.Text = ""
        Me.dtpExpiryDate.Value = DateAndTime.Today
    End Sub

    ' Token: 0x0600254C RID: 9548 RVA: 0x001979F8 File Offset: 0x00195BF8
    Public Sub Compute()
        Me.num6 = New Decimal(Conversion.Val(Me.txtSubTotal.Text) * Conversion.Val(Me.txtDiscPer.Text) / 100.0)
        Me.num6 = Math.Round(Me.num6, 2)
        Me.txtDisc.Text = Conversions.ToString(Me.num6)
        Me.num7 = New Decimal(Conversion.Val(Me.txtSubTotal.Text) - Convert.ToDouble(Me.num6))
        Me.num8 = New Decimal(Convert.ToDouble(Me.num7) * Conversion.Val(Me.txtHSTPer.Text) / 100.0)
        Me.num8 = Math.Round(Me.num8, 2)
        Me.txtHSTAmt.Text = Conversions.ToString(Me.num8)
        Me.num1 = New Decimal(Convert.ToDouble(Me.num7) + Conversion.Val(Me.txtFreightCharges.Text) + Conversion.Val(Me.txtOtherCharges.Text) + Conversion.Val(Me.txtPreviousDue.Text) + Conversion.Val(Me.txtHSTAmt.Text))
        Me.num1 = Math.Round(Me.num1, 2)
        Me.txtTotal.Text = Conversions.ToString(Me.num1)
        Me.num2 = Math.Round(Me.num1, 1)
        Me.num3 = Decimal.Subtract(Me.num2, Me.num1)
        Me.num3 = Math.Round(Me.num3, 2)
        Me.txtRoundOff.Text = Conversions.ToString(Me.num3)
        Me.num4 = New Decimal(Conversion.Val(Me.txtTotal.Text) + Conversion.Val(Me.txtRoundOff.Text))
        Me.num4 = Math.Round(Me.num4, 2)
        Me.txtGrandTotal.Text = Conversions.ToString(Me.num4)
        Me.num5 = New Decimal(Conversion.Val(Me.txtGrandTotal.Text) - Conversion.Val(Me.txtTotalPaid.Text))
        Me.num5 = Math.Round(Me.num5, 2)
        Me.txtBalance.Text = Conversions.ToString(Me.num5)
    End Sub

    ' Token: 0x0600254D RID: 9549 RVA: 0x00197C68 File Offset: 0x00195E68
    Private Sub DataGridView1_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView1.MouseClick
        Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not allowed", False) = 0
            If flag2 Then
                Me.btnRemove.Enabled = False
            Else
                Me.btnRemove.Enabled = True
            End If
        End If
    End Sub

    ' Token: 0x0600254E RID: 9550 RVA: 0x00197CCC File Offset: 0x00195ECC
    Private Sub DataGridView1_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView1.RowPostPaint
        ' The following expression was wrapped in a checked-expression
        Dim text As String = (e.RowIndex + 1).ToString()
        Dim sizeF As SizeF = e.Graphics.MeasureString(text, Me.Font)
        Dim flag As Boolean = Me.DataGridView1.RowHeadersWidth < Convert.ToInt32(sizeF.Width + 20.0F)
        If flag Then
            Me.DataGridView1.RowHeadersWidth = Convert.ToInt32(sizeF.Width + 20.0F)
        End If
        Dim controlText As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(text, Me.Font, controlText, CSng((e.RowBounds.Location.X + 15)), CSng(e.RowBounds.Location.Y) + (CSng(e.RowBounds.Height) - sizeF.Height) / 2.0F)
    End Sub

    ' Token: 0x0600254F RID: 9551 RVA: 0x00197DB1 File Offset: 0x00195FB1
    Private Sub frmPurchase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.fillCombo()
        Me.FillWarehouse()
    End Sub

    ' Token: 0x06002550 RID: 9552 RVA: 0x00197DC4 File Offset: 0x00195FC4
    Private Sub txtPricePerQty_TextChanged(sender As Object, e As EventArgs) Handles txtPricePerQty.TextChanged
        Dim value As Double = Conversion.Val(Me.txtQty.Text) * Conversion.Val(Me.txtPricePerQty.Text)
        value = Math.Round(value, 2)
        Me.txtTotalAmount.Text = Conversions.ToString(value)
    End Sub

    ' Token: 0x06002551 RID: 9553 RVA: 0x00197E18 File Offset: 0x00196018
    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        Dim value As Double = Conversion.Val(Me.txtQty.Text) * Conversion.Val(Me.txtPricePerQty.Text)
        value = Math.Round(value, 2)
        Me.txtTotalAmount.Text = Conversions.ToString(value)
    End Sub

    ' Token: 0x06002552 RID: 9554 RVA: 0x00197E6C File Offset: 0x0019606C
    Private Sub txtQty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQty.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtQty.Text
                Dim selectionStart As Integer = Me.txtQty.SelectionStart
                Dim selectionLength As Integer = Me.txtQty.SelectionLength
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

    ' Token: 0x06002553 RID: 9555 RVA: 0x00197F64 File Offset: 0x00196164
    Private Sub txtPricePerQty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPricePerQty.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtPricePerQty.Text
                Dim selectionStart As Integer = Me.txtPricePerQty.SelectionStart
                Dim selectionLength As Integer = Me.txtPricePerQty.SelectionLength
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

    ' Token: 0x06002554 RID: 9556 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtTotalPayment_TextChanged(sender As Object, e As EventArgs)
        Me.Compute()
    End Sub

    ' Token: 0x06002555 RID: 9557 RVA: 0x00198064 File Offset: 0x00196264
    Private Sub txtTotalPayment_Validating(sender As Object, e As CancelEventArgs)
        Dim flag As Boolean = Conversion.Val(Me.txtTotalPaid.Text) > Conversion.Val(Me.txtGrandTotal.Text)
        If flag Then
            MessageBox.Show("Total paid can not be more than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If
    End Sub

    ' Token: 0x06002556 RID: 9558 RVA: 0x001980B0 File Offset: 0x001962B0
    Public Sub GetSupplierBalance()
        Try
            Me.num1 = 0D
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT isNULL(Sum(Credit),0)-IsNull(Sum(Debit),0) from SupplierLedgerBook where PartyID=@d1 group By PartyID"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtSupplierID.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.num1 = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
            End If
            ModClasses.con.Close()
            Me.lblBalance.Text = Conversions.ToString(Me.num1)
            Dim flag2 As Boolean = Conversion.Val(Me.lblBalance.Text) >= 0.0
            If flag2 Then
                Me.str = "CR"
            Else
                Dim flag3 As Boolean = Conversion.Val(Conversions.ToDouble(Me.lblBalance.Text) < 0.0) <> 0.0
                If flag3 Then
                    Me.str = "DR"
                End If
            End If
            Me.txtPreviousDue.Text = Conversions.ToString(Me.num1)
            Me.lblBalance.Text = Conversions.ToString(Math.Abs(Conversion.Val(Me.lblBalance.Text)))
            Me.lblBalance.Text = (Me.lblBalance.Text + " " + Me.str).ToString()
            Me.Compute()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002557 RID: 9559 RVA: 0x0019829C File Offset: 0x0019649C
    Public Sub GetSupplierInfo()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT SupplierID,Name,Address,City,ContactNo from Supplier Where ID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtSup_ID.Text))
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.txtSupplierID.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Me.txtSupplierName.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Me.txtAddress.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                Me.txtCity.Text = Conversions.ToString(ModClasses.rdr.GetValue(3))
                Me.txtContactNo.Text = Conversions.ToString(ModClasses.rdr.GetValue(4))
            End If
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002558 RID: 9560 RVA: 0x00198404 File Offset: 0x00196604
    Public Sub GetSupplierBalance1()
        Try
            Try
                Me.num1 = 0D
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT isNULL(Sum(Credit),0)-IsNull(Sum(Debit),0) from SupplierLedgerBook where PartyID=@d1 group By PartyID"
                ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtSupplierID.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.num1 = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End If
                ModClasses.con.Close()
                Me.lblBalance.Text = Conversions.ToString(Me.num1)
                Dim flag2 As Boolean = Conversion.Val(Me.lblBalance.Text) >= 0.0
                If flag2 Then
                    Me.str = "CR"
                Else
                    Dim flag3 As Boolean = Conversion.Val(Conversions.ToDouble(Me.lblBalance.Text) < 0.0) <> 0.0
                    If flag3 Then
                        Me.str = "DR"
                    End If
                End If
                Me.lblBalance.Text = Conversions.ToString(Math.Abs(Conversion.Val(Me.lblBalance.Text)))
                Me.lblBalance.Text = (Me.lblBalance.Text + " " + Me.str).ToString()
                Me.Compute()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex2 As Exception
            MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002559 RID: 9561 RVA: 0x0019861C File Offset: 0x0019681C
    Private Sub DeleteRecord()
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "select WareHouse,ProductID,ExpiryDate from temp_Stock where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                    ModClasses.cmd.Parameters.AddWithValue("@d3", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value))
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag As Boolean = ModClasses.rdr.Read()
                    If flag Then
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "Update Temp_Stock set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value))) + " where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d3", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value))
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag2 As Boolean = num > 0
            If flag2 Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText3 As String = "delete from Purchase where ST_ID=@d1"
                ModClasses.cmd = New SqlCommand(cmdText3)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtST_ID.Text))
                ModClasses.cmd.Connection = ModClasses.con
                ModFunc.LedgerDelete(Me.txtInvoiceNo.Text, If(("Payment to " + Me.txtSupplierName.Text), ""))
                ModFunc.LedgerDelete(Me.txtInvoiceNo.Text, "Purchase")
                ModFunc.SupplierLedgerDelete(Me.txtInvoiceNo.Text)
                ModFunc.LogFunc(Me.lblUser.Text, "deleted the purchase record having Invoice No. '" + Me.txtInvoiceNo.Text + "'")
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset()
            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600255A RID: 9562 RVA: 0x00198A20 File Offset: 0x00196C20
    Private Sub Button2_Click(sender As Object, e As EventArgs)
        frmSupplierRecord.lblSet.Text = "Purchase"
        frmSupplierRecord.Reset()
        frmSupplierRecord.ShowDialog()
    End Sub

    ' Token: 0x0600255B RID: 9563 RVA: 0x00198A60 File Offset: 0x00196C60
    Private Sub cmbPurchaseType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPurchaseType.SelectedIndexChanged
        Dim flag As Boolean = Me.cmbPurchaseType.SelectedIndex = 1
        If flag Then
            Me.txtTotalPaid.Text = "0.00"
            Me.txtTotalPaid.[ReadOnly] = True
            Me.txtTotalPaid.Enabled = False
        Else
            Me.txtTotalPaid.Text = "0.00"
            Me.txtTotalPaid.[ReadOnly] = False
            Me.txtTotalPaid.Enabled = True
        End If
    End Sub

    ' Token: 0x0600255C RID: 9564 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x0600255D RID: 9565 RVA: 0x00198ADB File Offset: 0x00196CDB
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x0600255E RID: 9566 RVA: 0x00198AE8 File Offset: 0x00196CE8
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtSupplierID.Text)) = 0
        If flag Then
            MessageBox.Show("Please retrieve supplier id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtSupplierID.Focus()
        Else
            Dim flag2 As Boolean = Me.DataGridView1.Rows.Count = 0
            If flag2 Then
                MessageBox.Show("Sorry no product info added to grid", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtDiscPer.Text)) = 0
                If flag3 Then
                    MessageBox.Show("Please enter discount %", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtDiscPer.Focus()
                Else
                    Dim flag4 As Boolean = Strings.Len(Strings.Trim(Me.txtFreightCharges.Text)) = 0
                    If flag4 Then
                        MessageBox.Show("Please enter freight charges", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtFreightCharges.Focus()
                    Else
                        Dim flag5 As Boolean = Strings.Len(Strings.Trim(Me.txtOtherCharges.Text)) = 0
                        If flag5 Then
                            MessageBox.Show("Please enter other charges", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtOtherCharges.Focus()
                        Else
                            Dim flag6 As Boolean = Strings.Len(Strings.Trim(Me.txtRoundOff.Text)) = 0
                            If flag6 Then
                                MessageBox.Show("Please enter round off", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.txtRoundOff.Focus()
                            Else
                                Dim flag7 As Boolean = Me.cmbPurchaseType.SelectedIndex = 0
                                If flag7 Then
                                    Dim flag8 As Boolean = Strings.Len(Strings.Trim(Me.txtTotalPaid.Text)) = 0
                                    If flag8 Then
                                        MessageBox.Show("Please enter total paid", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Me.txtTotalPaid.Focus()
                                        Return
                                    End If
                                    Dim flag9 As Boolean = Conversion.Val(Me.txtTotalPaid.Text) = 0.0
                                    If flag9 Then
                                        MessageBox.Show("Total paid must be greater than zero", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Me.txtTotalPaid.Focus()
                                        Return
                                    End If
                                End If
                                Dim flag10 As Boolean = Conversion.Val(Me.txtTotalPaid.Text) > Conversion.Val(Me.txtGrandTotal.Text)
                                If flag10 Then
                                    MessageBox.Show("Total paid can not be more than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    Me.txtTotalPaid.Focus()
                                Else
                                    Try
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText As String = "select InvoiceNo from Purchase where InvoiceNo=@d1"
                                        ModClasses.cmd = New SqlCommand(cmdText)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtInvoiceNo.Text)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                        Dim flag11 As Boolean = ModClasses.rdr.Read()
                                        If flag11 Then
                                            MessageBox.Show("Invoice No. Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                            Me.txtInvoiceNo.Text = ""
                                            Me.txtInvoiceNo.Focus()
                                            Dim flag12 As Boolean = ModClasses.rdr IsNot Nothing
                                            If flag12 Then
                                                ModClasses.rdr.Close()
                                            End If
                                        Else
                                            ModClasses.con.Close()
                                            Try
                                                For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                                                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                    ModClasses.con.Open()
                                                    Dim cmdText2 As String = "select WareHouse,ProductID,ExpiryDate from temp_Stock where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                                                    ModClasses.cmd = New SqlCommand(cmdText2)
                                                    ModClasses.cmd.Connection = ModClasses.con
                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d3", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value))
                                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                                    Dim flag13 As Boolean = ModClasses.rdr.Read()
                                                    If flag13 Then
                                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                        ModClasses.con.Open()
                                                        Dim cmdText3 As String = "Update Temp_Stock set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value))) + " where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                                                        ModClasses.cmd = New SqlCommand(cmdText3)
                                                        ModClasses.cmd.Connection = ModClasses.con
                                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d3", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value))
                                                        ModClasses.cmd.ExecuteReader()
                                                        ModClasses.con.Close()
                                                    Else
                                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                        ModClasses.con.Open()
                                                        Dim cmdText4 As String = "Insert Into Temp_Stock(Warehouse,ProductID,Qty,HasExpiryDate,ExpiryDate) values (@d1,@d2,@d3,@d4,@d5)"
                                                        ModClasses.cmd = New SqlCommand(cmdText4)
                                                        ModClasses.cmd.Connection = ModClasses.con
                                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d4", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d5", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value))
                                                        ModClasses.cmd.ExecuteReader()
                                                        ModClasses.con.Close()
                                                    End If
                                                Next
                                            Finally
                                                Dim enumerator As IEnumerator
                                                If TypeOf enumerator Is IDisposable Then
                                                    TryCast(enumerator, IDisposable).Dispose()
                                                End If
                                            End Try
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText5 As String = String.Concat(New String() {"insert into Purchase(ST_ID, InvoiceNo, Date,PurchaseType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks,HSTPer,HST) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17,", Conversions.ToString(Conversion.Val(Me.txtHSTPer.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtHSTAmt.Text)), ")"})
                                            ModClasses.cmd = New SqlCommand(cmdText5)
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtST_ID.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtInvoiceNo.Text)
                                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.dtpDate.Value.[Date])
                                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.cmbPurchaseType.Text)
                                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(Me.txtSup_ID.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(Me.txtSubTotal.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(Me.txtDiscPer.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(Me.txtDisc.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(Me.txtPreviousDue.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(Me.txtFreightCharges.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(Me.txtOtherCharges.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(Me.txtTotal.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(Me.txtRoundOff.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d14", Conversion.Val(Me.txtGrandTotal.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d15", Conversion.Val(Me.txtTotalPaid.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(Me.txtBalance.Text))
                                            ModClasses.cmd.Parameters.AddWithValue("@d17", Me.txtRemarks.Text)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.ExecuteNonQuery()
                                            ModClasses.con.Close()
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText6 As String = "insert into Purchase_Join(PurchaseID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate) VALUES (" + Me.txtST_ID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
                                            ModClasses.cmd = New SqlCommand(cmdText6)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.Prepare()
                                            Try
                                                For Each obj2 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                                                    Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                                    Dim flag14 As Boolean = Not dataGridViewRow2.IsNewRow
                                                    If flag14 Then
                                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(3).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(4).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(5).Value)))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d6", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(6).Value))
                                                        ModClasses.cmd.Parameters.AddWithValue("@d7", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(7).Value))
                                                        ModClasses.cmd.ExecuteNonQuery()
                                                        ModClasses.cmd.Parameters.Clear()
                                                    End If
                                                Next
                                            Finally
                                                Dim enumerator2 As IEnumerator
                                                If TypeOf enumerator2 Is IDisposable Then
                                                    TryCast(enumerator2, IDisposable).Dispose()
                                                End If
                                            End Try
                                            ModClasses.con.Close()
                                            Dim flag15 As Boolean = Me.cmbPurchaseType.SelectedIndex = 1
                                            If flag15 Then
                                                ModFunc.SupplierLedgerSave(Me.dtpDate.Value.[Date], Me.txtSupplierName.Text, Me.txtInvoiceNo.Text, "Purchase", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) - Conversion.Val(Me.txtPreviousDue.Text)), Me.txtSupplierID.Text)
                                            End If
                                            Dim flag16 As Boolean = Me.cmbPurchaseType.SelectedIndex = 0
                                            If flag16 Then
                                                ModFunc.SupplierLedgerSave(Me.dtpDate.Value.[Date], Me.txtSupplierName.Text, Me.txtInvoiceNo.Text, "Purchase", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) - Conversion.Val(Me.txtPreviousDue.Text)), Me.txtSupplierID.Text)
                                                ModFunc.SupplierLedgerSave(Me.dtpDate.Value.[Date], "Cash Account", Me.txtInvoiceNo.Text, "Payment", New Decimal(Conversion.Val(Me.txtTotalPaid.Text)), 0D, Me.txtSupplierID.Text)
                                            End If
                                            Dim flag17 As Boolean = Me.cmbPurchaseType.SelectedIndex = 1
                                            If flag17 Then
                                                ModFunc.LedgerSave(Me.dtpDate.Value.[Date], Me.txtSupplierName.Text, Me.txtInvoiceNo.Text, "Purchase", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) - Conversion.Val(Me.txtPreviousDue.Text)), Me.txtSupplierID.Text)
                                            End If
                                            Dim flag18 As Boolean = Me.cmbPurchaseType.SelectedIndex = 0
                                            If flag18 Then
                                                ModFunc.LedgerSave(Me.dtpDate.Value.[Date], Me.txtSupplierName.Text, Me.txtInvoiceNo.Text, "Purchase", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) - Conversion.Val(Me.txtPreviousDue.Text)), Me.txtSupplierID.Text)
                                                ModFunc.LedgerSave(Me.dtpDate.Value.[Date], "Cash Account", Me.txtInvoiceNo.Text, If(("Payment to " + Me.txtSupplierName.Text), ""), New Decimal(Conversion.Val(Me.txtTotalPaid.Text)), 0D, Me.txtSupplierID.Text)
                                            End If
                                            ModFunc.LogFunc(Me.lblUser.Text, "added the new Purchase having Invoice No. '" + Me.txtInvoiceNo.Text + "'")
                                            MessageBox.Show("Successfully saved", "Purchase", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                            Me.btnSave.Enabled = False
                                            ModClasses.con.Close()
                                        End If
                                    Catch ex As Exception
                                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    End Try
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Token: 0x0600255F RID: 9567 RVA: 0x00199AF4 File Offset: 0x00197CF4
    Public Sub fillCombo()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT ProductName FROM Product order by 1", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            ModClasses.dtable = ModClasses.ds.Tables(0)
            Me.cmbProductName.Items.Clear()
            Try
                For Each obj As Object In ModClasses.dtable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.cmbProductName.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002560 RID: 9568 RVA: 0x00199C1C File Offset: 0x00197E1C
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

    ' Token: 0x06002561 RID: 9569 RVA: 0x00199C84 File Offset: 0x00197E84
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Me.Reset()
        frmPurchaseRecord.lblSet.Text = "Purchase"
        frmPurchaseRecord.Reset()
        frmPurchaseRecord.ShowDialog()
    End Sub

    ' Token: 0x06002562 RID: 9570 RVA: 0x00199CD4 File Offset: 0x00197ED4
    Private Sub cmbProductName_Format(sender As Object, e As ListControlConvertEventArgs) Handles cmbProductName.Format
        Dim flag As Boolean = e.DesiredType Is GetType(String)
        If flag Then
            e.Value = e.Value.ToString().Trim()
        End If
    End Sub

    ' Token: 0x06002563 RID: 9571 RVA: 0x00199D14 File Offset: 0x00197F14
    Private Sub cmbProductName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProductName.SelectedIndexChanged
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT PID,RTRIM(Unit),RTRIM(Price) from Product where ProductName=@d1"
        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.cmbProductName.Text)
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.lblUnit.Visible = True
            Me.txtProductID.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
            Me.lblUnit.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
            Me.txtPricePerQty.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
    End Sub

    ' Token: 0x06002564 RID: 9572 RVA: 0x00199E34 File Offset: 0x00198034
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.cmbProductName.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please select product name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cmbProductName.Focus()
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.cmbWarehouse.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select warehouse", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbWarehouse.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtQty.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter quantity", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtQty.Focus()
                    Else
                        Dim flag4 As Boolean = Conversion.Val(Conversions.ToDouble(Me.txtQty.Text) = 0.0) <> 0.0
                        If flag4 Then
                            MessageBox.Show("Quantity can not be zero", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtQty.Focus()
                        Else
                            Dim flag5 As Boolean = Operators.CompareString(Me.txtPricePerQty.Text, "", False) = 0
                            If flag5 Then
                                MessageBox.Show("Please enter price per unit", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.txtPricePerQty.Focus()
                            Else
                                Dim flag6 As Boolean = Conversion.Val(Conversions.ToDouble(Me.txtPricePerQty.Text) = 0.0) <> 0.0
                                If flag6 Then
                                    MessageBox.Show("Price per unit can not be zero", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Me.txtPricePerQty.Focus()
                                Else
                                    Dim checked As Boolean = Me.chkHasExpiryDate.Checked
                                    If checked Then
                                        Me.st = "Yes"
                                    Else
                                        Me.st = "No"
                                    End If
                                    Dim flag7 As Boolean = Me.DataGridView1.Rows.Count = 0 And Me.chkHasExpiryDate.Checked
                                    If flag7 Then
                                        Me.DataGridView1.Rows.Add(New Object() {Conversion.Val(Me.txtProductID.Text), Me.cmbProductName.Text, Me.cmbWarehouse.Text, Conversion.Val(Me.txtQty.Text), Conversion.Val(Me.txtPricePerQty.Text), Conversion.Val(Me.txtTotalAmount.Text), Me.st, Me.dtpExpiryDate.Text})
                                        Dim value As Double = Me.SubTotal()
                                        value = Math.Round(value, 2)
                                        Me.txtSubTotal.Text = Conversions.ToString(value)
                                        Me.Clear()
                                    Else
                                        Dim flag8 As Boolean = Me.DataGridView1.Rows.Count = 0 And Not Me.chkHasExpiryDate.Checked
                                        If flag8 Then
                                            Me.DataGridView1.Rows.Add(New Object() {Conversion.Val(Me.txtProductID.Text), Me.cmbProductName.Text, Me.cmbWarehouse.Text, Conversion.Val(Me.txtQty.Text), Conversion.Val(Me.txtPricePerQty.Text), Conversion.Val(Me.txtTotalAmount.Text), Me.st, ""})
                                            Dim value2 As Double = Me.SubTotal()
                                            value2 = Math.Round(value2, 2)
                                            Me.txtSubTotal.Text = Conversions.ToString(value2)
                                            Me.Clear()
                                        Else
                                            Try
                                                For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                                                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                                    Dim flag9 As Boolean = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells(0).Value, Conversion.Val(Me.txtProductID.Text), False), Operators.CompareObjectEqual(dataGridViewRow.Cells(2).Value, Me.cmbWarehouse.Text, False)), Operators.CompareObjectEqual(dataGridViewRow.Cells(7).Value, Me.dtpExpiryDate.Text, False)), Operators.CompareObjectEqual(dataGridViewRow.Cells(4).Value, Conversion.Val(Me.txtPricePerQty.Text), False)))
                                                    If flag9 Then
                                                        dataGridViewRow.Cells(0).Value = Me.txtProductID.Text
                                                        dataGridViewRow.Cells(1).Value = Me.cmbProductName.Text
                                                        dataGridViewRow.Cells(2).Value = Me.cmbWarehouse.Text
                                                        dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtPricePerQty.Text)
                                                        dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) + Conversion.Val(Me.txtQty.Text)
                                                        dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtTotalAmount.Text)
                                                        dataGridViewRow.Cells(6).Value = Me.st
                                                        dataGridViewRow.Cells(7).Value = Me.dtpExpiryDate.Text
                                                        Dim value3 As Double = Me.SubTotal()
                                                        value3 = Math.Round(value3, 2)
                                                        Me.txtSubTotal.Text = Conversions.ToString(value3)
                                                        Me.Clear()
                                                        Return
                                                    End If
                                                Next
                                            Finally
                                                Dim enumerator As IEnumerator
                                                If TypeOf enumerator Is IDisposable Then
                                                    TryCast(enumerator, IDisposable).Dispose()
                                                End If
                                            End Try
                                            Try
                                                For Each obj2 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                                                    Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                                    Dim flag10 As Boolean = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells(0).Value, Conversion.Val(Me.txtProductID.Text), False), Operators.CompareObjectEqual(dataGridViewRow2.Cells(2).Value, Me.cmbWarehouse.Text, False)), Operators.CompareObjectEqual(dataGridViewRow2.Cells(7).Value, "", False)), Operators.CompareObjectEqual(dataGridViewRow2.Cells(4).Value, Conversion.Val(Me.txtPricePerQty.Text), False)))
                                                    If flag10 Then
                                                        dataGridViewRow2.Cells(0).Value = Me.txtProductID.Text
                                                        dataGridViewRow2.Cells(1).Value = Me.cmbProductName.Text
                                                        dataGridViewRow2.Cells(2).Value = Me.cmbWarehouse.Text
                                                        dataGridViewRow2.Cells(4).Value = Conversion.Val(Me.txtPricePerQty.Text)
                                                        dataGridViewRow2.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(3).Value)) + Conversion.Val(Me.txtQty.Text)
                                                        dataGridViewRow2.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(5).Value)) + Conversion.Val(Me.txtTotalAmount.Text)
                                                        dataGridViewRow2.Cells(6).Value = Me.st
                                                        dataGridViewRow2.Cells(7).Value = ""
                                                        Dim value4 As Double = Me.SubTotal()
                                                        value4 = Math.Round(value4, 2)
                                                        Me.txtSubTotal.Text = Conversions.ToString(value4)
                                                        Me.Clear()
                                                        Return
                                                    End If
                                                Next
                                            Finally
                                                Dim enumerator2 As IEnumerator
                                                If TypeOf enumerator2 Is IDisposable Then
                                                    TryCast(enumerator2, IDisposable).Dispose()
                                                End If
                                            End Try
                                            Dim checked2 As Boolean = Me.chkHasExpiryDate.Checked
                                            If checked2 Then
                                                Me.DataGridView1.Rows.Add(New Object() {Conversion.Val(Me.txtProductID.Text), Me.cmbProductName.Text, Me.cmbWarehouse.Text, Conversion.Val(Me.txtQty.Text), Conversion.Val(Me.txtPricePerQty.Text), Conversion.Val(Me.txtTotalAmount.Text), Me.st, Me.dtpExpiryDate.Text})
                                                Dim value5 As Double = Me.SubTotal()
                                                value5 = Math.Round(value5, 2)
                                                Me.txtSubTotal.Text = Conversions.ToString(value5)
                                                Me.Clear()
                                            Else
                                                Dim flag11 As Boolean = Not Me.chkHasExpiryDate.Checked
                                                If flag11 Then
                                                    Me.DataGridView1.Rows.Add(New Object() {Conversion.Val(Me.txtProductID.Text), Me.cmbProductName.Text, Me.cmbWarehouse.Text, Conversion.Val(Me.txtQty.Text), Conversion.Val(Me.txtPricePerQty.Text), Conversion.Val(Me.txtTotalAmount.Text), Me.st, ""})
                                                    Dim value6 As Double = Me.SubTotal()
                                                    value6 = Math.Round(value6, 2)
                                                    Me.txtSubTotal.Text = Conversions.ToString(value6)
                                                    Me.Clear()
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
    End Sub

    ' Token: 0x06002565 RID: 9573 RVA: 0x0019A9BC File Offset: 0x00198BBC
    Public Sub FillWarehouse()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(WarehouseName) FROM Warehouse", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            ModClasses.dtable = ModClasses.ds.Tables(0)
            Me.cmbWarehouse.Items.Clear()
            Try
                For Each obj As Object In ModClasses.dtable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.cmbWarehouse.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002566 RID: 9574 RVA: 0x0019AAE4 File Offset: 0x00198CE4
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView1.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView1.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.SubTotal()
            value = Math.Round(value, 2)
            Me.txtSubTotal.Text = Conversions.ToString(value)
            Me.Compute()
            Me.btnRemove.Enabled = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002567 RID: 9575 RVA: 0x0019ABCC File Offset: 0x00198DCC
    Private Sub chkHasExpiryDate_CheckedChanged(sender As Object, e As EventArgs) Handles chkHasExpiryDate.CheckedChanged
        Dim checked As Boolean = Me.chkHasExpiryDate.Checked
        If checked Then
            Me.dtpExpiryDate.Enabled = True
        Else
            Me.dtpExpiryDate.Enabled = False
        End If
    End Sub

    ' Token: 0x06002568 RID: 9576 RVA: 0x0019AC08 File Offset: 0x00198E08
    Private Sub txtDiscPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtDiscPer.Text
                Dim selectionStart As Integer = Me.txtDiscPer.SelectionStart
                Dim selectionLength As Integer = Me.txtDiscPer.SelectionLength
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

    ' Token: 0x06002569 RID: 9577 RVA: 0x0019AD00 File Offset: 0x00198F00
    Private Sub txtFreightCharges_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtFreightCharges.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtFreightCharges.Text
                Dim selectionStart As Integer = Me.txtFreightCharges.SelectionStart
                Dim selectionLength As Integer = Me.txtFreightCharges.SelectionLength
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

    ' Token: 0x0600256A RID: 9578 RVA: 0x0019ADF8 File Offset: 0x00198FF8
    Private Sub txtOtherCharges_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOtherCharges.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtOtherCharges.Text
                Dim selectionStart As Integer = Me.txtOtherCharges.SelectionStart
                Dim selectionLength As Integer = Me.txtOtherCharges.SelectionLength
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

    ' Token: 0x0600256B RID: 9579 RVA: 0x0019AEF0 File Offset: 0x001990F0
    Private Sub txtTotalPaid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalPaid.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtTotalPaid.Text
                Dim selectionStart As Integer = Me.txtTotalPaid.SelectionStart
                Dim selectionLength As Integer = Me.txtTotalPaid.SelectionLength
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

    ' Token: 0x0600256C RID: 9580 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtSubTotal_TextChanged_1(sender As Object, e As EventArgs) Handles txtSubTotal.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x0600256D RID: 9581 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtDiscPer_TextChanged_1(sender As Object, e As EventArgs) Handles txtDiscPer.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x0600256E RID: 9582 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txHSTPer_TextChanged(sender As Object, e As EventArgs)
        Me.Compute()
    End Sub

    ' Token: 0x0600256F RID: 9583 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtFreightCharges_TextChanged_1(sender As Object, e As EventArgs) Handles txtFreightCharges.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002570 RID: 9584 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtOtherCharges_TextChanged_1(sender As Object, e As EventArgs) Handles txtOtherCharges.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002571 RID: 9585 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtRoundOff_TextChanged_1(sender As Object, e As EventArgs) Handles txtRoundOff.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002572 RID: 9586 RVA: 0x00198059 File Offset: 0x00196259
    Private Sub txtTotalPaid_TextChanged_1(sender As Object, e As EventArgs) Handles txtTotalPaid.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x04000C55 RID: 3157
    Private str As String

    ' Token: 0x04000C56 RID: 3158
    Private st As String

    ' Token: 0x04000C57 RID: 3159
    Private OBtype As String

    ' Token: 0x04000C58 RID: 3160
    Private num1 As Decimal

    ' Token: 0x04000C59 RID: 3161
    Private num2 As Decimal

    ' Token: 0x04000C5A RID: 3162
    Private num3 As Decimal

    ' Token: 0x04000C5B RID: 3163
    Private num4 As Decimal

    ' Token: 0x04000C5C RID: 3164
    Private num5 As Decimal

    ' Token: 0x04000C5D RID: 3165
    Private num6 As Decimal

    ' Token: 0x04000C5E RID: 3166
    Private num7 As Decimal

    ' Token: 0x04000C5F RID: 3167
    Private num8 As Decimal

    ' Token: 0x04000C60 RID: 3168
    Private num9 As Decimal

    ' Token: 0x04000C61 RID: 3169
    Private num10 As Decimal

    ' Token: 0x04000C62 RID: 3170
    Private num11 As Decimal

    Private Sub btnSelection_Click(sender As Object, e As EventArgs) Handles btnSelection.Click
        Dim frm As New frmSupplierRecord
        frm.lblSet.Text = "Purchase"
        frm.Reset()
        frm.ShowDialog()
    End Sub
End Class