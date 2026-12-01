Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO

Public Class frmPurchase
    Dim str As String
    Dim st As String
    Dim num1, num2, num3, num4, num5, num6, num7, num8, num9, num10, num11 As Decimal
    Private Function GenerateID1() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM Purchase ORDER BY ST_ID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("ST_ID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function
    Sub auto1()
        Try
            txtST_ID.Text = GenerateID1()
            txtInvoiceNo.Text = "PO-" + GenerateID1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Sub Reset()
        txtAddress.Text = ""
        txtBalance.Text = ""
        txtCity.Text = ""
        txtContactNo.Text = ""
        txtDiscPer.Text = "0.00"
        txtDisc.Text = "0.00"
        txtSubTotal.Text = ""
        txtTotal.Text = ""
        txtSupplierID.Text = ""
        txtSupplierName.Text = ""
        txtSup_ID.Text = ""
        txtFreightCharges.Text = "0.00"
        txtGrandTotal.Text = ""
        txtInvoiceNo.Text = ""
        txtOtherCharges.Text = "0.00"
        txtPreviousDue.Text = "0.00"
        txtRemarks.Text = ""
        txtRoundOff.Text = "0.00"
        txtTotalPaid.Text = "0.00"
        cmbPurchaseType.SelectedIndex = 0
        dtpDate.Text = Today
        btnSave.Enabled = True
        btnDelete.Enabled = False
        DataGridView1.Enabled = True
        btnAdd.Enabled = True
        pnlCalc.Enabled = True
        btnRemove.Enabled = False
        lblBalance.Text = "0.00"
        txtTotalPaid.ReadOnly = True
        txtTotalPaid.Enabled = False
        DataGridView1.Rows.Clear()
        btnSelection.Enabled = True
        lblSet.Text = ""
        Clear()
        auto()
    End Sub

    Public Function SubTotal() As Double
        Dim sum As Double = 0
        Try
            For Each r As DataGridViewRow In Me.DataGridView1.Rows
                sum = sum + r.Cells(5).Value
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return sum
    End Function
    Sub Clear()
        FillWarehouse()
        cmbProductName.Text = ""
        cmbWarehouse.SelectedIndex = 0
        lblUnit.Visible = False
        chkHasExpiryDate.Checked = False
        dtpExpiryDate.Enabled = False
        txtQty.Text = ""
        txtPricePerQty.Text = ""
        txtTotalAmount.Text = ""
        dtpExpiryDate.Value = Today


    End Sub

    Sub Compute()
        num6 = (Val(txtSubTotal.Text) * Val(txtDiscPer.Text)) / 100
        num6 = Math.Round(num6, 2)
        txtDisc.Text = num6
        num7 = Val(txtSubTotal.Text) - num6
        num1 = num7 + Val(txtFreightCharges.Text) + Val(txtOtherCharges.Text) + Val(txtPreviousDue.Text)
        num1 = Math.Round(num1, 2)
        txtTotal.Text = num1
        num2 = Math.Round(num1, 1)
        num3 = num2 - num1
        num3 = Math.Round(num3, 2)
        txtRoundOff.Text = num3
        num4 = Val(txtTotal.Text) + Val(txtRoundOff.Text)
        num4 = Math.Round(num4, 2)
        txtGrandTotal.Text = num4
        num5 = Val(txtGrandTotal.Text) - Val(txtTotalPaid.Text)
        num5 = Math.Round(num5, 2)
        txtBalance.Text = num5
    End Sub
    Private Function GenerateID() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM Stock_Store ORDER BY ST_ID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("ST_ID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function
    Sub auto()
        Try
            stid.Text = GenerateID()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Private Sub DataGridView1_MouseClick(sender As System.Object, e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
        If DataGridView1.Rows.Count > 0 Then
            If lblSet.Text = "Not allowed" Then
                btnRemove.Enabled = False
            Else
                btnRemove.Enabled = True
            End If
        End If
    End Sub

    Private Sub DataGridView1_RowPostPaint(sender As Object, e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles DataGridView1.RowPostPaint
        Dim strRowNumber As String = (e.RowIndex + 1).ToString()
        Dim size As SizeF = e.Graphics.MeasureString(strRowNumber, Me.Font)
        If DataGridView1.RowHeadersWidth < Convert.ToInt32((size.Width + 20)) Then
            DataGridView1.RowHeadersWidth = Convert.ToInt32((size.Width + 20))
        End If
        Dim b As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(strRowNumber, Me.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2))

    End Sub

    Private Sub frmPurchase_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        fillCombo()
        FillWarehouse()
        auto()
        auto1()
    End Sub

    Private Sub txtPricePerQty_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtPricePerQty.TextChanged
        Dim i As Double = 0
        i = CDbl(Val(txtQty.Text) * Val(txtPricePerQty.Text))
        i = Math.Round(i, 2)
        txtTotalAmount.Text = i
    End Sub


    Private Sub txtQty_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtQty.TextChanged
        Dim i As Double = 0
        i = CDbl(Val(txtQty.Text) * Val(txtPricePerQty.Text))
        i = Math.Round(i, 2)
        txtTotalAmount.Text = i
    End Sub

    Private Sub txtQty_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtQty.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtQty.Text
            Dim selectionStart = Me.txtQty.SelectionStart
            Dim selectionLength = Me.txtQty.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub txtPricePerQty_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtPricePerQty.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtPricePerQty.Text
            Dim selectionStart = Me.txtPricePerQty.SelectionStart
            Dim selectionLength = Me.txtPricePerQty.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub txtTotalPayment_TextChanged(sender As System.Object, e As System.EventArgs)
        Compute()
    End Sub

    Private Sub txtTotalPayment_Validating(sender As System.Object, e As System.ComponentModel.CancelEventArgs)
        If Val(txtTotalPaid.Text) > Val(txtGrandTotal.Text) Then
            MessageBox.Show("Total paid can not be more than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        Exit Sub
    End Sub


    Sub GetSupplierBalance()
        Try
            num1 = 0
            num2 = 0
            num3 = 0
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "SELECT isNULL(Sum(PaymentDue),0)-IsNull(Sum(PreviousDue),0) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID and Supplier.ID=@d1 group By Supplier.ID"
            cmd = New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                num1 = rdr.GetValue(0)
            End If
            con.Close()
            con = New SqlConnection(cs)
            con.Open()
            Dim sql1 As String = "SELECT isNULL(Sum(Amount),0) from Supplier,Payment where Supplier.ID=Payment.SupplierID and Supplier.ID=@d1 group By Supplier.ID"
            cmd = New SqlCommand(sql1, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                num2 = rdr.GetValue(0)
            End If
            con.Close()
            num3 = num1 - num2
            num3 = Math.Round(num3, 2)
            lblBalance.Text = num3
            If Val(lblBalance.Text) >= 0 Then
                str = "CR"
            ElseIf Val(lblBalance.Text < 0) Then
                str = "DR"
            End If
            txtPreviousDue.Text = num3
            lblBalance.Text = Math.Abs(Val(lblBalance.Text))
            lblBalance.Text = (lblBalance.Text & " " & str).ToString()
            Compute()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
    Sub GetSupplierInfo()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "SELECT SupplierID,Name,Address,City,ContactNo from Supplier Where ID=@d1"
            cmd = New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                txtSupplierID.Text = rdr.GetValue(0)
                txtSupplierName.Text = rdr.GetValue(1)
                txtAddress.Text = rdr.GetValue(2)
                txtCity.Text = rdr.GetValue(3)
                txtContactNo.Text = rdr.GetValue(4)
            End If
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
    Sub GetSupplierBalance1()
        Try
            num1 = 0
            num2 = 0
            num3 = 0
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "SELECT isNULL(Sum(PaymentDue),0)-IsNull(Sum(PreviousDue),0) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID and Supplier.ID=@d1 group By Supplier.ID"
            cmd = New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                num1 = rdr.GetValue(0)
            End If
            con.Close()
            con = New SqlConnection(cs)
            con.Open()
            Dim sql1 As String = "SELECT isNULL(Sum(Amount),0) from Supplier,Payment where Supplier.ID=Payment.SupplierID and Supplier.ID=@d1 group By Supplier.ID"
            cmd = New SqlCommand(sql1, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                num2 = rdr.GetValue(0)
            End If
            con.Close()
            num3 = num1 - num2
            num3 = Math.Round(num3, 2)
            lblBalance.Text = num3
            If Val(lblBalance.Text) >= 0 Then
                str = "L.E"
            ElseIf Val(lblBalance.Text < 0) Then
                str = "L.E"
            End If
            lblBalance.Text = Math.Abs(Val(lblBalance.Text))
            lblBalance.Text = (lblBalance.Text) & " " & str
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DeleteRecord()
        Try

            Dim RowsAffected As Integer = 0
            For Each row As DataGridViewRow In DataGridView1.Rows
                con = New SqlConnection(cs)
                con.Open()
                Dim ct As String = "select WareHouse,ProductID,ExpiryDate from temp_Stock where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                cmd = New SqlCommand(ct)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                rdr = cmd.ExecuteReader()
                If (rdr.Read()) Then
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb2 As String = "Update Temp_Stock set Qty=Qty - " & Val(row.Cells(3).Value) & " where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                    cmd = New SqlCommand(cb2)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                    cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                    cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                    cmd.ExecuteReader()
                    con.Close()
                End If
            Next
            Try
                For Each row As DataGridViewRow In DataGridView1.Rows
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim ctX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                    cmd = New SqlCommand(ctX)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    rdr = cmd.ExecuteReader()
                    If (rdr.Read()) Then
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty - " & Val(row.Cells(3).Value) & " where Dish=@d1"
                        cmd = New SqlCommand(cb32)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                        cmd.ExecuteReader()
                        con.Close()

                    End If
                Next
            Catch ex As Exception
            End Try
            con = New SqlConnection(cs)
            con.Open()
            Dim cq As String = "delete from Purchase where ST_ID=@d1"
            cmd = New SqlCommand(cq)
            cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
            cmd.Connection = con
            RowsAffected = cmd.ExecuteNonQuery()
            If RowsAffected > 0 Then
                LedgerDelete(txtInvoiceNo.Text, "Payment to " & txtSupplierName.Text & "")
                LedgerDelete(txtInvoiceNo.Text, "Purchase")
                SupplierLedgerDelete(txtInvoiceNo.Text)
                LogFunc(lblUser.Text, "deleted the purchase record having Invoice No. '" & txtInvoiceNo.Text & "'")
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub



    Private Sub txtDiscPer_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDiscPer.TextChanged
        Compute()
    End Sub

    Private Sub txtSubTotal_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtSubTotal.TextChanged
        Compute()
    End Sub

    Private Sub txtFreightCharges_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtFreightCharges.TextChanged
        Compute()
    End Sub

    Private Sub txtOtherCharges_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtOtherCharges.TextChanged
        Compute()
    End Sub

    Private Sub txtPreviousDue_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtPreviousDue.TextChanged
        Compute()
    End Sub

    Private Sub txtRoundOff_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtRoundOff.TextChanged
        Compute()
    End Sub

    Private Sub txtTotalPaid_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtTotalPaid.TextChanged
        Compute()
    End Sub

    Private Sub cmbPurchaseType_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbPurchaseType.SelectedIndexChanged
        If cmbPurchaseType.SelectedIndex = 1 Then
            txtTotalPaid.Text = "0.00"
            txtTotalPaid.ReadOnly = True
            txtTotalPaid.Enabled = False
        Else
            txtTotalPaid.Text = "0.00"
            txtTotalPaid.ReadOnly = False
            txtTotalPaid.Enabled = True
        End If
    End Sub



    Private Sub btnNew_Click(sender As System.Object, e As System.EventArgs) Handles btnNew.Click
        Reset()
    End Sub

    Private Sub btnSave_Click(sender As System.Object, e As System.EventArgs) Handles btnSave.Click
        If Len(Trim(txtSupplierID.Text)) = 0 Then
            MessageBox.Show("Please retrieve supplier id", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSupplierID.Focus()
            Exit Sub
        End If
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("Sorry no product info added to grid", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Len(Trim(txtDiscPer.Text)) = 0 Then
            MessageBox.Show("Please enter discount %", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDiscPer.Focus()
            Exit Sub
        End If
        If Len(Trim(txtFreightCharges.Text)) = 0 Then
            MessageBox.Show("Please enter freight charges", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFreightCharges.Focus()
            Exit Sub
        End If
        If Len(Trim(txtOtherCharges.Text)) = 0 Then
            MessageBox.Show("Please enter other charges", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOtherCharges.Focus()
            Exit Sub
        End If
        If Len(Trim(txtRoundOff.Text)) = 0 Then
            MessageBox.Show("Please enter round off", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRoundOff.Focus()
            Exit Sub
        End If
        If cmbPurchaseType.SelectedIndex = 0 Then
            If Len(Trim(txtTotalPaid.Text)) = 0 Then
                MessageBox.Show("Please enter total paid", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTotalPaid.Focus()
                Exit Sub
            End If
            If Val(txtTotalPaid.Text) = 0 Then
                MessageBox.Show("Total paid must be greater than zero", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTotalPaid.Focus()
                Exit Sub
            End If
        End If
        If Val(txtTotalPaid.Text) > Val(txtGrandTotal.Text) Then
            MessageBox.Show("Total paid can not be more than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtTotalPaid.Focus()
            Exit Sub
        End If
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim ct As String = "select InvoiceNo from Purchase where InvoiceNo=@d1"
            cmd = New SqlCommand(ct)
            cmd.Parameters.AddWithValue("@d1", txtInvoiceNo.Text)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                MessageBox.Show("Invoice No. Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                txtInvoiceNo.Text = ""
                txtInvoiceNo.Focus()
                If (rdr IsNot Nothing) Then
                    rdr.Close()
                End If
                Return
            End If
            con.Close()


            Try
                For Each row As DataGridViewRow In DataGridView1.Rows
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim ctX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                    cmd = New SqlCommand(ctX)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    rdr = cmd.ExecuteReader()
                    If (rdr.Read()) Then
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty + " & Val(row.Cells(3).Value) & " where Dish=@d1"
                        cmd = New SqlCommand(cb32)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                        cmd.ExecuteReader()
                        con.Close()
                    Else
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty) values (@d1,@d2)"
                        cmd = New SqlCommand(cb3)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                        cmd.Parameters.AddWithValue("@d2", Val(row.Cells(3).Value))

                        cmd.ExecuteReader()
                        con.Close()
                    End If
                Next
                con = New SqlConnection(cs)
                con.Open()
                Dim cb As String = "insert into Stock_Store(ST_ID,Date,Remarks) VALUES (@d1,@d2,@d3)"
                cmd = New SqlCommand(cb)
                cmd.Parameters.AddWithValue("@d1", Val(stid.Text))
                cmd.Parameters.AddWithValue("@d2", dtpDate.Value.Date)
                cmd.Parameters.AddWithValue("@d3", txtRemarks.Text)
                cmd.Connection = con
                cmd.ExecuteNonQuery()
                con.Close()
                con = New SqlConnection(cs)
                con.Open()

                Dim cb1 As String = "insert into Stock_Store_Join(StockID,Dish,Qty) VALUES (" & stid.Text & ",@d1,@d2)"
                cmd = New SqlCommand(cb1)
                cmd.Connection = con
                ' Prepare Command for repeated execution
                cmd.Prepare()
                ' Data to be inserted
                For Each row As DataGridViewRow In DataGridView1.Rows
                    If Not row.IsNewRow Then
                        cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                        cmd.Parameters.AddWithValue("@d2", Val(row.Cells(3).Value))
                        cmd.ExecuteNonQuery()
                        cmd.Parameters.Clear()
                    End If
                Next
                con.Close()
                LogFunc(lblUser.Text, "added the new Item Stock having Stock ID '" & stid.Text & "'")


                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim a7a As Integer
                    If CheckBox1.Checked = True Then
                        a7a = 0
                    ElseIf CheckBox1.Checked = False Then
                        a7a = Val(row.Cells(3).Value)
                    End If
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim ctX As String = "select WareHouse,ProductID,ExpiryDate from temp_Stock where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                    cmd = New SqlCommand(ctX)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                    cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                    cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                    rdr = cmd.ExecuteReader()
                    If (rdr.Read()) Then
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cb22 As String = "Update Temp_Stock set Qty=Qty + " & a7a & " where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                        cmd = New SqlCommand(cb22)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                        cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                        cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                        cmd.ExecuteReader()
                        con.Close()
                    Else
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cb3 As String = "Insert Into Temp_Stock(Warehouse,ProductID,Qty,HasExpiryDate,ExpiryDate) values (@d1,@d2,@d3,@d4,@d5)"
                        cmd = New SqlCommand(cb3)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                        cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                        cmd.Parameters.AddWithValue("@d3", a7a)
                        cmd.Parameters.AddWithValue("@d4", row.Cells(6).Value)
                        cmd.Parameters.AddWithValue("@d5", row.Cells(7).Value)
                        cmd.ExecuteReader()
                        con.Close()
                    End If
                Next
                con = New SqlConnection(cs)
                con.Open()
                Dim cb2 As String = "insert into Purchase(ST_ID, InvoiceNo, Date,PurchaseType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
                cmd = New SqlCommand(cb2)
                cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
                cmd.Parameters.AddWithValue("@d2", txtInvoiceNo.Text)
                cmd.Parameters.AddWithValue("@d3", dtpDate.Value.Date)
                cmd.Parameters.AddWithValue("@d4", cmbPurchaseType.Text)
                cmd.Parameters.AddWithValue("@d5", Val(txtSup_ID.Text))
                cmd.Parameters.AddWithValue("@d6", Val(txtSubTotal.Text))
                cmd.Parameters.AddWithValue("@d7", Val(txtDiscPer.Text))
                cmd.Parameters.AddWithValue("@d8", Val(txtDisc.Text))
                cmd.Parameters.AddWithValue("@d9", Val(txtPreviousDue.Text))
                cmd.Parameters.AddWithValue("@d10", Val(txtFreightCharges.Text))
                cmd.Parameters.AddWithValue("@d11", Val(txtOtherCharges.Text))
                cmd.Parameters.AddWithValue("@d12", Val(txtTotal.Text))
                cmd.Parameters.AddWithValue("@d13", Val(txtRoundOff.Text))
                cmd.Parameters.AddWithValue("@d14", Val(txtGrandTotal.Text))
                cmd.Parameters.AddWithValue("@d15", Val(txtTotalPaid.Text))
                cmd.Parameters.AddWithValue("@d16", Val(txtBalance.Text))
                cmd.Parameters.AddWithValue("@d17", txtRemarks.Text)
                cmd.Connection = con
                cmd.ExecuteNonQuery()
                con.Close()
                con = New SqlConnection(cs)
                con.Open()
                Dim cb11 As String = "insert into Purchase_Join(PurchaseID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate) VALUES (" & txtST_ID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
                cmd = New SqlCommand(cb11)
                cmd.Connection = con
                ' Prepare command for repeated execution
                cmd.Prepare()
                ' Data to be inserted
                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim a7a As Integer
                    If CheckBox1.Checked = True Then
                        a7a = 0
                    ElseIf CheckBox1.Checked = False Then
                        a7a = Val(row.Cells(3).Value)
                    End If
                    If Not row.IsNewRow Then
                        cmd.Parameters.AddWithValue("@d1", Val(row.Cells(0).Value))
                        cmd.Parameters.AddWithValue("@d2", row.Cells(2).Value)
                        cmd.Parameters.AddWithValue("@d3", Val(row.Cells(3).Value))
                        cmd.Parameters.AddWithValue("@d4", Val(row.Cells(4).Value))
                        cmd.Parameters.AddWithValue("@d5", Val(row.Cells(5).Value))
                        cmd.Parameters.AddWithValue("@d6", (row.Cells(6).Value))
                        cmd.Parameters.AddWithValue("@d7", (row.Cells(7).Value))
                        cmd.ExecuteNonQuery()
                        cmd.Parameters.Clear()
                    End If
                Next
                con.Close()
                If cmbPurchaseType.SelectedIndex = 1 Then
                    SupplierLedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                End If
                If cmbPurchaseType.SelectedIndex = 0 Then
                    SupplierLedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                    SupplierLedgerSave(dtpDate.Value.Date, "Cash Account", txtInvoiceNo.Text, "Payment", Val(txtTotalPaid.Text), 0, txtSupplierID.Text)
                End If
                If cmbPurchaseType.SelectedIndex = 1 Then
                    LedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                End If
                If cmbPurchaseType.SelectedIndex = 0 Then
                    LedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), 0, txtSupplierID.Text)
                    LedgerSave(dtpDate.Value.Date, "Cash Account", txtInvoiceNo.Text, "Payment to " & txtSupplierName.Text & "", 0, Val(txtTotalPaid.Text), txtSupplierID.Text)
                End If
                LogFunc(frmLogin.UserID.Text, "added the new Purchase having Invoice No. '" & txtInvoiceNo.Text & "'")

                MessageBox.Show("Successfully saved", "Purchase", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
                btnSave.Enabled = False
                con.Close()
            Catch ex2 As Exception
                MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Sub fillCombo()
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct ProductName FROM Product order by 1", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbProductName.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                cmbProductName.Items.Add(drow(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnDelete_Click(sender As System.Object, e As System.EventArgs) Handles btnDelete.Click
        Try
            If MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGetData_Click(sender As System.Object, e As System.EventArgs) Handles btnGetData.Click
        If DataGridView1.Rows.Count > 0 Then

            Dim result As DialogResult = MessageBox.Show("هل متاكد من الغاء الفاتورة",
                              "Warning",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                Exit Sub
            ElseIf result = DialogResult.Yes Then
                Me.Reset()
                frmPurchaseRecord.lblSet.Text = "Purchase"
                frmPurchaseRecord.Reset()
                frmPurchaseRecord.ShowDialog()
            End If

        ElseIf DataGridView1.Rows.Count = 0 Then
            Me.Reset()
            frmPurchaseRecord.lblSet.Text = "Purchase"
            frmPurchaseRecord.Reset()
            frmPurchaseRecord.ShowDialog()
        End If




    End Sub

    Private Sub cmbProductName_Format(sender As System.Object, e As System.Windows.Forms.ListControlConvertEventArgs) Handles cmbProductName.Format
        If (e.DesiredType Is GetType(String)) Then
            e.Value = e.Value.ToString.Trim
        End If
    End Sub

    Private Sub cmbProductName_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbProductName.SelectedIndexChanged
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "SELECT rtrim(PID),RTRIM(Unit),RTRIM(Price) from Product where ProductName like N'%" + cmbProductName.Text + "%'"
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            lblUnit.Visible = True
            txtProductID.Text = rdr.GetValue(0)
            lblUnit.Text = rdr.GetValue(1)
            txtPricePerQty.Text = rdr.GetValue(2)
        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If


        ModClasses.con2 = New SqlConnection(ConnectionString.cs)
        ModClasses.con2.Open()
        ModClasses.cmd2 = ModClasses.con2.CreateCommand()
        ModClasses.cmd2.CommandText = "SELECT RTRIM(price),  max(PurchaseID) FROM Purchase_Join where ProductID=@d1 group by price"
        ModClasses.cmd2.Parameters.AddWithValue("@d1", txtProductID.Text)
        ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
        Dim flag22 As Boolean = ModClasses.rdr2.Read()
        If flag22 Then
            Me.txtPricePerQty.Text = rdr2.GetValue(0)

        End If


        Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
        If flag23 Then
            ModClasses.rdr2.Close()
        End If
        Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
        If flag33 Then
            ModClasses.con2.Close()
        End If






    End Sub

    Private Sub btnAdd_Click(sender As System.Object, e As System.EventArgs) Handles btnAdd.Click
        Try
            If cmbProductName.Text = "" Then
                MessageBox.Show("اختر اسم المنتج اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbProductName.Focus()
                Exit Sub
            End If
            If cmbWarehouse.Text = "" Then
                MessageBox.Show("اختر المخزن اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbWarehouse.Focus()
                Exit Sub
            End If
            If txtQty.Text = "" Then
                MessageBox.Show("ادخل الكمية من فضلك", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtQty.Focus()
                Exit Sub
            End If
            If Val(txtQty.Text = 0) Then
                MessageBox.Show("الكمية يجب ان تكون اكبر من 0", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtQty.Focus()
                Exit Sub
            End If
            If txtPricePerQty.Text = "" Then
                MessageBox.Show("ادخل سعر القطعة اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPricePerQty.Focus()
                Exit Sub
            End If
            If Val(txtPricePerQty.Text = 0) Then
                MessageBox.Show("سعر القطعة يجب ان يكون اكبر من 0", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPricePerQty.Focus()
                Exit Sub
            End If





            Try






                If chkHasExpiryDate.Checked = True Then
                    st = "Yes"
                Else
                    st = "No"
                End If










                If DataGridView1.Rows.Count = 0 And chkHasExpiryDate.Checked = True Then
                    DataGridView1.Rows.Add(Val(txtProductID.Text), cmbProductName.Text, cmbWarehouse.Text, Val(txtQty.Text), Val(txtPricePerQty.Text), Val(txtTotalAmount.Text), st, dtpExpiryDate.Text)
                    Dim k As Double = 0
                    k = SubTotal()
                    k = Math.Round(k, 2)
                    txtSubTotal.Text = k
                    Clear()
                    Exit Sub
                End If
                If DataGridView1.Rows.Count = 0 And chkHasExpiryDate.Checked = False Then
                    DataGridView1.Rows.Add(Val(txtProductID.Text), cmbProductName.Text, cmbWarehouse.Text, Val(txtQty.Text), Val(txtPricePerQty.Text), Val(txtTotalAmount.Text), st, "")
                    Dim k As Double = 0
                    k = SubTotal()
                    k = Math.Round(k, 2)
                    txtSubTotal.Text = k
                    Clear()
                    Exit Sub
                End If
                For Each r As DataGridViewRow In Me.DataGridView1.Rows
                    If r.Cells(0).Value = Val(txtProductID.Text) And r.Cells(2).Value = cmbWarehouse.Text And r.Cells(7).Value = dtpExpiryDate.Text And r.Cells(4).Value = Val(txtPricePerQty.Text) Then
                        r.Cells(0).Value = txtProductID.Text
                        r.Cells(1).Value = cmbProductName.Text
                        r.Cells(2).Value = cmbWarehouse.Text
                        r.Cells(4).Value = Val(txtPricePerQty.Text)
                        r.Cells(3).Value = Val(r.Cells(3).Value) + Val(txtQty.Text)
                        r.Cells(5).Value = Val(r.Cells(5).Value) + Val(txtTotalAmount.Text)
                        r.Cells(6).Value = st
                        r.Cells(7).Value = dtpExpiryDate.Text
                        Dim i As Double = 0
                        i = SubTotal()
                        i = Math.Round(i, 2)
                        txtSubTotal.Text = i
                        Clear()
                        Exit Sub
                    End If
                Next
                For Each r As DataGridViewRow In Me.DataGridView1.Rows
                    If r.Cells(0).Value = Val(txtProductID.Text) And r.Cells(2).Value = cmbWarehouse.Text And r.Cells(7).Value = "" And r.Cells(4).Value = Val(txtPricePerQty.Text) Then
                        r.Cells(0).Value = txtProductID.Text
                        r.Cells(1).Value = cmbProductName.Text
                        r.Cells(2).Value = cmbWarehouse.Text
                        r.Cells(4).Value = Val(txtPricePerQty.Text)
                        r.Cells(3).Value = Val(r.Cells(3).Value) + Val(txtQty.Text)
                        r.Cells(5).Value = Val(r.Cells(5).Value) + Val(txtTotalAmount.Text)
                        r.Cells(6).Value = st
                        r.Cells(7).Value = ""
                        Dim i As Double = 0
                        i = SubTotal()
                        i = Math.Round(i, 2)
                        txtSubTotal.Text = i
                        Clear()
                        Exit Sub
                    End If
                Next
                If chkHasExpiryDate.Checked = True Then
                    DataGridView1.Rows.Add(Val(txtProductID.Text), cmbProductName.Text, cmbWarehouse.Text, Val(txtQty.Text), Val(txtPricePerQty.Text), Val(txtTotalAmount.Text), st, dtpExpiryDate.Text)
                    Dim k As Double = 0
                    k = SubTotal()
                    k = Math.Round(k, 2)
                    txtSubTotal.Text = k
                    Clear()
                    Exit Sub
                End If
                If chkHasExpiryDate.Checked = False Then
                    DataGridView1.Rows.Add(Val(txtProductID.Text), cmbProductName.Text, cmbWarehouse.Text, Val(txtQty.Text), Val(txtPricePerQty.Text), Val(txtTotalAmount.Text), st, "")
                    Dim k As Double = 0
                    k = SubTotal()
                    k = Math.Round(k, 2)
                    txtSubTotal.Text = k
                    Clear()
                    Exit Sub
                End If








            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            End Try

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")

        End Try
    End Sub
    Sub FillWarehouse()
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(WarehouseName) FROM Warehouse", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbWarehouse.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                cmbWarehouse.Items.Add(drow(0).ToString())
            Next
            cmbWarehouse.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnRemove_Click(sender As System.Object, e As System.EventArgs) Handles btnRemove.Click
        Try
            For Each row As DataGridViewRow In DataGridView1.SelectedRows
                DataGridView1.Rows.Remove(row)
            Next
            Dim k As Double = 0
            k = SubTotal()
            k = Math.Round(k, 2)
            txtSubTotal.Text = k
            Compute()
            btnRemove.Enabled = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub chkHasExpiryDate_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkHasExpiryDate.CheckedChanged
        If chkHasExpiryDate.Checked = True Then
            dtpExpiryDate.Enabled = True
        Else
            dtpExpiryDate.Enabled = False
        End If
    End Sub

    Private Sub txtDiscPer_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtDiscPer.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtDiscPer.Text
            Dim selectionStart = Me.txtDiscPer.SelectionStart
            Dim selectionLength = Me.txtDiscPer.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub txtInvoiceNo_TextChanged(sender As Object, e As EventArgs) Handles txtInvoiceNo.TextChanged

    End Sub

    Private Sub txtFreightCharges_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtFreightCharges.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtFreightCharges.Text
            Dim selectionStart = Me.txtFreightCharges.SelectionStart
            Dim selectionLength = Me.txtFreightCharges.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If Len(Trim(txtSupplierID.Text)) = 0 Then
                MessageBox.Show("Please retrieve supplier id", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtSupplierID.Focus()
                Exit Sub
            End If
            If DataGridView1.Rows.Count = 0 Then
                MessageBox.Show("Sorry no product info added to grid", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If Len(Trim(txtDiscPer.Text)) = 0 Then
                MessageBox.Show("Please enter discount %", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDiscPer.Focus()
                Exit Sub
            End If
            If Len(Trim(txtFreightCharges.Text)) = 0 Then
                MessageBox.Show("Please enter freight charges", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtFreightCharges.Focus()
                Exit Sub
            End If
            If Len(Trim(txtOtherCharges.Text)) = 0 Then
                MessageBox.Show("Please enter other charges", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtOtherCharges.Focus()
                Exit Sub
            End If
            If Len(Trim(txtRoundOff.Text)) = 0 Then
                MessageBox.Show("Please enter round off", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtRoundOff.Focus()
                Exit Sub
            End If
            If cmbPurchaseType.SelectedIndex = 0 Then
                If Len(Trim(txtTotalPaid.Text)) = 0 Then
                    MessageBox.Show("Please enter total paid", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtTotalPaid.Focus()
                    Exit Sub
                End If
                If Val(txtTotalPaid.Text) = 0 Then
                    MessageBox.Show("Total paid must be greater than zero", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtTotalPaid.Focus()
                    Exit Sub
                End If
            End If
            If Val(txtTotalPaid.Text) > Val(txtGrandTotal.Text) Then
                MessageBox.Show("Total paid can not be more than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTotalPaid.Focus()
                Exit Sub
            End If
            Try
                Edit()
            Catch ex As Exception

            End Try
            Try
                con = New SqlConnection(cs)
                con.Open()
                Dim ct As String = "select InvoiceNo from Purchase where InvoiceNo=@d1"
                cmd = New SqlCommand(ct)
                cmd.Parameters.AddWithValue("@d1", txtInvoiceNo.Text)
                cmd.Connection = con
                rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    MessageBox.Show("Invoice No. Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    txtInvoiceNo.Text = ""
                    txtInvoiceNo.Focus()
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    Return
                End If
                con.Close()


                Try
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim ctX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                        cmd = New SqlCommand(ctX)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                        rdr = cmd.ExecuteReader()
                        If (rdr.Read()) Then
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty + " & Val(row.Cells(3).Value) & " where Dish=@d1"
                            cmd = New SqlCommand(cb32)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                            cmd.ExecuteReader()
                            con.Close()
                        Else
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty) values (@d1,@d2)"
                            cmd = New SqlCommand(cb3)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                            cmd.Parameters.AddWithValue("@d2", Val(row.Cells(3).Value))

                            cmd.ExecuteReader()
                            con.Close()
                        End If
                    Next
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb As String = "insert into Stock_Store(ST_ID,Date,Remarks) VALUES (@d1,@d2,@d3)"
                    cmd = New SqlCommand(cb)
                    cmd.Parameters.AddWithValue("@d1", Val(stid.Text))
                    cmd.Parameters.AddWithValue("@d2", dtpDate.Value.Date)
                    cmd.Parameters.AddWithValue("@d3", txtRemarks.Text)
                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                    con = New SqlConnection(cs)
                    con.Open()

                    Dim cb1 As String = "insert into Stock_Store_Join(StockID,Dish,Qty) VALUES (" & stid.Text & ",@d1,@d2)"
                    cmd = New SqlCommand(cb1)
                    cmd.Connection = con
                    ' Prepare Command for repeated execution
                    cmd.Prepare()
                    ' Data to be inserted
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If Not row.IsNewRow Then
                            cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                            cmd.Parameters.AddWithValue("@d2", Val(row.Cells(3).Value))
                            cmd.ExecuteNonQuery()
                            cmd.Parameters.Clear()
                        End If
                    Next
                    con.Close()
                    LogFunc(lblUser.Text, "added the new Item Stock having Stock ID '" & stid.Text & "'")


                    For Each row As DataGridViewRow In DataGridView1.Rows
                        Dim a7a As Integer
                        If CheckBox1.Checked = True Then
                            a7a = 0
                        ElseIf CheckBox1.Checked = False Then
                            a7a = Val(row.Cells(3).Value)
                        End If
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim ctX As String = "select WareHouse,ProductID,ExpiryDate from temp_Stock where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                        cmd = New SqlCommand(ctX)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                        cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                        cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                        rdr = cmd.ExecuteReader()
                        If (rdr.Read()) Then
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb22 As String = "Update Temp_Stock set Qty=Qty + " & a7a & " where Warehouse=@d1 and ProductID=@d2 and ExpiryDate=@d3"
                            cmd = New SqlCommand(cb22)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                            cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                            cmd.Parameters.AddWithValue("@d3", row.Cells(7).Value)
                            cmd.ExecuteReader()
                            con.Close()
                        Else
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb3 As String = "Insert Into Temp_Stock(Warehouse,ProductID,Qty,HasExpiryDate,ExpiryDate) values (@d1,@d2,@d3,@d4,@d5)"
                            cmd = New SqlCommand(cb3)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                            cmd.Parameters.AddWithValue("@d2", Val(row.Cells(0).Value))
                            cmd.Parameters.AddWithValue("@d3", a7a)
                            cmd.Parameters.AddWithValue("@d4", row.Cells(6).Value)
                            cmd.Parameters.AddWithValue("@d5", row.Cells(7).Value)
                            cmd.ExecuteReader()
                            con.Close()
                        End If
                    Next
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb2 As String = "insert into Purchase(ST_ID, InvoiceNo, Date,PurchaseType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
                    cmd = New SqlCommand(cb2)
                    cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
                    cmd.Parameters.AddWithValue("@d2", txtInvoiceNo.Text)
                    cmd.Parameters.AddWithValue("@d3", dtpDate.Value.Date)
                    cmd.Parameters.AddWithValue("@d4", cmbPurchaseType.Text)
                    cmd.Parameters.AddWithValue("@d5", Val(txtSup_ID.Text))
                    cmd.Parameters.AddWithValue("@d6", Val(txtSubTotal.Text))
                    cmd.Parameters.AddWithValue("@d7", Val(txtDiscPer.Text))
                    cmd.Parameters.AddWithValue("@d8", Val(txtDisc.Text))
                    cmd.Parameters.AddWithValue("@d9", Val(txtPreviousDue.Text))
                    cmd.Parameters.AddWithValue("@d10", Val(txtFreightCharges.Text))
                    cmd.Parameters.AddWithValue("@d11", Val(txtOtherCharges.Text))
                    cmd.Parameters.AddWithValue("@d12", Val(txtTotal.Text))
                    cmd.Parameters.AddWithValue("@d13", Val(txtRoundOff.Text))
                    cmd.Parameters.AddWithValue("@d14", Val(txtGrandTotal.Text))
                    cmd.Parameters.AddWithValue("@d15", Val(txtTotalPaid.Text))
                    cmd.Parameters.AddWithValue("@d16", Val(txtBalance.Text))
                    cmd.Parameters.AddWithValue("@d17", txtRemarks.Text)
                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb11 As String = "insert into Purchase_Join(PurchaseID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate) VALUES (" & txtST_ID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
                    cmd = New SqlCommand(cb11)
                    cmd.Connection = con
                    ' Prepare command for repeated execution
                    cmd.Prepare()
                    ' Data to be inserted
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        Dim a7a As Integer
                        If CheckBox1.Checked = True Then
                            a7a = 0
                        ElseIf CheckBox1.Checked = False Then
                            a7a = Val(row.Cells(3).Value)
                        End If
                        If Not row.IsNewRow Then
                            cmd.Parameters.AddWithValue("@d1", Val(row.Cells(0).Value))
                            cmd.Parameters.AddWithValue("@d2", row.Cells(2).Value)
                            cmd.Parameters.AddWithValue("@d3", Val(row.Cells(3).Value))
                            cmd.Parameters.AddWithValue("@d4", Val(row.Cells(4).Value))
                            cmd.Parameters.AddWithValue("@d5", Val(row.Cells(5).Value))
                            cmd.Parameters.AddWithValue("@d6", (row.Cells(6).Value))
                            cmd.Parameters.AddWithValue("@d7", (row.Cells(7).Value))
                            cmd.ExecuteNonQuery()
                            cmd.Parameters.Clear()
                        End If
                    Next
                    con.Close()
                    If cmbPurchaseType.SelectedIndex = 1 Then
                        SupplierLedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                    End If
                    If cmbPurchaseType.SelectedIndex = 0 Then
                        SupplierLedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                        SupplierLedgerSave(dtpDate.Value.Date, "Cash Account", txtInvoiceNo.Text, "Payment", Val(txtTotalPaid.Text), 0, txtSupplierID.Text)
                    End If
                    If cmbPurchaseType.SelectedIndex = 1 Then
                        LedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), txtSupplierID.Text)
                    End If
                    If cmbPurchaseType.SelectedIndex = 0 Then
                        LedgerSave(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text), 0, txtSupplierID.Text)
                        LedgerSave(dtpDate.Value.Date, "Cash Account", txtInvoiceNo.Text, "Payment to " & txtSupplierName.Text & "", 0, Val(txtTotalPaid.Text), txtSupplierID.Text)
                    End If
                    LogFunc(frmLogin.UserID.Text, "added the new Purchase having Invoice No. '" & txtInvoiceNo.Text & "'")

                    MessageBox.Show("Successfully saved", "Purchase", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Reset()
                    btnSave.Enabled = False
                    con.Close()
                Catch ex2 As Exception
                    MessageBox.Show(ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit()
        Try

            Dim RowsAffected As Integer = 0

            Try
                For Each row As DataGridViewRow In DataGridView1.Rows
                    Try
                        con = New SqlConnection(cs)
                        con.Open()
                        Dim ctX As String = "select barcode from temp_Stock_Store where barcode=@d1"
                        cmd = New SqlCommand(ctX)
                        cmd.Connection = con
                        cmd.Parameters.AddWithValue("@d1", row.Cells(8).Value)
                        rdr = cmd.ExecuteReader()
                        If (rdr.Read()) Then
                            rdr.Close()
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty - " & Val(row.Cells(3).Value) & " where barcode=@d1"
                            cmd = New SqlCommand(cb32)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", row.Cells(8).Value)
                            cmd.ExecuteNonQuery()


                        End If


                    Catch ex As Exception
                        ' Handle the exception here
                    Finally
                        If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                            con.Close()
                        End If
                    End Try
                Next
                For Each row As DataGridViewRow In DataGridView1.Rows
                    If Not row.Cells(9).Value = 0 Then


                        con = New SqlConnection(cs)
                        con.Open()
                        Dim cq1 As String = "delete from  ImeiSN where Imei =@d1"
                        cmd = New SqlCommand(cq1)
                        cmd.Parameters.AddWithValue("@d1", row.Cells(9).Value)
                        cmd.Connection = con
                        cmd.ExecuteNonQuery()
                        con.Close()
                    End If

                Next
            Catch ex As Exception
            End Try
            Try
                con = New SqlConnection(cs)
                con.Open()
                Dim ctX As String = "select ID from Voucher where Details=@d1"
                cmd = New SqlCommand(ctX)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", txtInvoiceNo.Text)
                rdr = cmd.ExecuteReader()
                If (rdr.Read()) Then
                    rdr.Close()
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cq1 As String = "delete from  Voucher where ID =@d1"
                    cmd = New SqlCommand(cq1)
                    cmd.Parameters.AddWithValue("@d1", rdr.GetValue(0))
                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cq11 As String = "delete from  Voucher_OtherDetails where VoucherID =@d1"
                    cmd = New SqlCommand(cq11)
                    cmd.Parameters.AddWithValue("@d1", rdr.GetValue(0))
                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                End If








            Catch ex As Exception

            End Try

            Try
                con = New SqlConnection(cs)
                con.Open()
                Dim cq1 As String = "delete from  Purchase_Join where PurchaseID =@d1"
                cmd = New SqlCommand(cq1)
                cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
                cmd.Connection = con
                cmd.ExecuteNonQuery()
                con.Close()
            Catch ex As Exception

            End Try


            con = New SqlConnection(cs)
            con.Open()
            Dim cq As String = "delete from Purchase where ST_ID=@d1"
            cmd = New SqlCommand(cq)
            cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
            cmd.Connection = con
            RowsAffected = cmd.ExecuteNonQuery()
            If RowsAffected > 0 Then
                con.Close()
                LedgerDelete(txtInvoiceNo.Text, "Payment to " & txtSupplierName.Text & "")
                LedgerDelete(txtInvoiceNo.Text, "Purchase")
                SupplierLedgerDelete(txtInvoiceNo.Text)
                LogFunc(lblUser.Text, "deleted the purchase record having Invoice No. '" & txtInvoiceNo.Text & "'")
            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub


    Private Sub txtOtherCharges_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtOtherCharges.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtOtherCharges.Text
            Dim selectionStart = Me.txtOtherCharges.SelectionStart
            Dim selectionLength = Me.txtOtherCharges.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub txtTotalPaid_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtTotalPaid.KeyPress
        Dim keyChar = e.KeyChar

        If Char.IsControl(keyChar) Then
            'Allow all control characters.
        ElseIf Char.IsDigit(keyChar) OrElse keyChar = "."c Then
            Dim text = Me.txtTotalPaid.Text
            Dim selectionStart = Me.txtTotalPaid.SelectionStart
            Dim selectionLength = Me.txtTotalPaid.SelectionLength

            text = text.Substring(0, selectionStart) & keyChar & text.Substring(selectionStart + selectionLength)

            If Integer.TryParse(text, New Integer) AndAlso text.Length > 16 Then
                'Reject an integer that is longer than 16 digits.
                e.Handled = True
            ElseIf Double.TryParse(text, New Double) AndAlso text.IndexOf("."c) < text.Length - 3 Then
                'Reject a real number with two many decimal places.
                e.Handled = False
            End If
        Else
            'Reject all other characters.
            e.Handled = True
        End If
    End Sub

    Private Sub txtSupplierID_TextChanged(sender As Object, e As EventArgs) Handles txtSupplierID.TextChanged

    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Dim frm As New frmSupplierRecord
        frm.lblSet.Text = "Purchase"
        frm.Reset()
        frm.ShowDialog()
    End Sub

    Private Sub btnSelection_Click(sender As Object, e As EventArgs) Handles btnSelection.Click
        Dim frm As New frmSupplierRecord
        frm.lblSet.Text = "Purchase"
        frm.Reset()
        frm.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown

        If e.KeyCode = Keys.Enter Then


            Try
                ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                ModClasses.con2.Open()
                ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                ModClasses.cmd2.CommandText = "SELECT ProductName FROM Product where ProductName=@d1 "
                ModClasses.cmd2.Parameters.AddWithValue("@d1", cmbProductName.Text)
                ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                Dim flag22 As Boolean = ModClasses.rdr2.Read()
                If flag22 Then
                    Me.cmbProductName.SelectedItem = rdr2.GetValue(0)
                Else
                    Dim result As DialogResult = MessageBox.Show("المنتج غير مسجل من قبل",
                              "Error",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Error)

                    If result = DialogResult.No Then
                        Exit Sub
                    ElseIf result = DialogResult.Yes Then

                        frmMenuItem.Reset()



                        frmMenuItem.txtItemName.Text = cmbProductName.Text

                        frmMenuItem.ShowDialog()
                    End If
                End If


                Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
                If flag23 Then
                    ModClasses.rdr2.Close()
                End If
                Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
                If flag33 Then
                    ModClasses.con2.Close()
                End If

            Catch ex As Exception

            End Try

        End If



    End Sub

    Private Sub TextBox1_Resize(sender As Object, e As EventArgs)

    End Sub

    Private Sub frmPurchase_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        If DataGridView1.Rows.Count > 0 Then


            Dim result As DialogResult = MessageBox.Show("هل متاكد من الغاء الفاتورة",
                              "Warning",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                e.Cancel = True
            ElseIf result = DialogResult.Yes Then
                e.Cancel = False
            End If

        ElseIf DataGridView1.Rows.Count = 0 Then
            e.Cancel = False
        End If



    End Sub
End Class
