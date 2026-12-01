Imports System.Data.SqlClient

Imports System.IO

Public Class frmPurchaseRecord

    Public Sub Getdata()
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = New SqlCommand("SELECT ST_ID, RTRIM(InvoiceNo), Date,RTRIM(PurchaseType),Supplier.ID, RTRIM(Supplier.SupplierID),RTRIM(Name), SubTotal, DiscountPer, Discount, FreightCharges, OtherCharges,PreviousDue, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, RTRIM(Purchase.Remarks) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID order by [Date]", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13), rdr(14), rdr(15), rdr(16), rdr(17), rdr(18))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub frmLogs_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Getdata()
    End Sub

    Private Sub dgw_MouseClick(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles dgw.MouseClick
        Try
            If dgw.Rows.Count > 0 Then
                If lblSet.Text = "Purchase" Then
                    Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                    frmPurchase.Reset()
                    frmPurchase.Show()
                    Me.Hide()
                    frmPurchase.txtST_ID.Text = dr.Cells(0).Value.ToString()
                    frmPurchase.txtInvoiceNo.Text = dr.Cells(1).Value.ToString()
                    frmPurchase.dtpDate.Text = dr.Cells(2).Value.ToString()
                    frmPurchase.cmbPurchaseType.Text = dr.Cells(3).Value.ToString()
                    frmPurchase.txtSup_ID.Text = dr.Cells(4).Value.ToString()
                    frmPurchase.txtSupplierID.Text = dr.Cells(5).Value.ToString()
                    frmPurchase.txtSupplierName.Text = dr.Cells(6).Value.ToString()
                    frmPurchase.txtSubTotal.Text = dr.Cells(7).Value.ToString()
                    frmPurchase.txtDiscPer.Text = dr.Cells(8).Value.ToString()
                    frmPurchase.txtDisc.Text = dr.Cells(9).Value.ToString()
                    frmPurchase.txtFreightCharges.Text = dr.Cells(10).Value.ToString()
                    frmPurchase.txtOtherCharges.Text = dr.Cells(11).Value.ToString()
                    frmPurchase.txtPreviousDue.Text = dr.Cells(12).Value.ToString()
                    frmPurchase.txtTotal.Text = dr.Cells(13).Value.ToString()
                    frmPurchase.txtRoundOff.Text = dr.Cells(14).Value.ToString()
                    frmPurchase.txtGrandTotal.Text = dr.Cells(15).Value.ToString()
                    frmPurchase.txtTotalPaid.Text = dr.Cells(16).Value.ToString()
                    frmPurchase.txtBalance.Text = dr.Cells(17).Value.ToString()
                    frmPurchase.txtRemarks.Text = dr.Cells(18).Value.ToString()
                    frmPurchase.btnSave.Enabled = False
                    frmPurchase.DataGridView1.Enabled = True
                    frmPurchase.btnAdd.Enabled = True

                    frmPurchase.btnRemove.Enabled = False

                    If frmLogin.UserType.Text = "Owner" Then
                        '  frmPurchase.btnUpdate.Enabled = True
                        frmPurchase.btnDelete.Enabled = True
                    Else
                        frmPurchase.btnDelete.Enabled = False
                        ' frmPurchase.btnUpdate.Enabled = False
                    End If
                    frmPurchase.lblSet.Text = "Not Allowed"
                    frmPurchase.pnlCalc.Enabled = True
                    frmPurchase.GetSupplierBalance1()

                    frmPurchase.GetSupplierInfo()
                    frmPurchase.btnSelection.Enabled = False
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim sql As String = "SELECT PID, RTRIM(Productname),RTRIM(Warehouse),Qty,Purchase_Join.Price,TotalAmount,RTRIM(HasExpiryDate),RTRIM(ExpiryDate),rtrim(Product.barcode) from Purchase,Purchase_Join,Product where Purchase.ST_ID=Purchase_Join.PurchaseID and Purchase_Join.ProductID=Product.PID and ST_ID=" & dr.Cells(0).Value & ""
                    cmd = New SqlCommand(sql, con)
                    rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    frmPurchase.DataGridView1.Rows.Clear()
                    While (rdr.Read() = True)
                        frmPurchase.DataGridView1.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8))
                    End While

                    con.Close()

                    ' GetUSed()


                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            If dgw.Rows.Count > 0 Then
                If lblSet.Text = "Purchase_Return" Then
                    Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                    frmPurchase_Return.Reset()
                    frmPurchase_Return.Show()
                    Me.Hide()
                    frmPurchase_Return.txtST_ID.Text = dr.Cells(0).Value.ToString()
                    frmPurchase_Return.txtInvoiceNo.Text = dr.Cells(1).Value.ToString()
                    frmPurchase_Return.dtpDate.Text = dr.Cells(2).Value.ToString()
                    frmPurchase_Return.cmbPurchase_ReturnType.Text = dr.Cells(3).Value.ToString()
                    frmPurchase_Return.txtSup_ID.Text = dr.Cells(4).Value.ToString()
                    frmPurchase_Return.txtSupplierID.Text = dr.Cells(5).Value.ToString()
                    frmPurchase_Return.txtSupplierName.Text = dr.Cells(6).Value.ToString()
                    frmPurchase_Return.txtSubTotal.Text = dr.Cells(7).Value.ToString()
                    frmPurchase_Return.txtDiscPer.Text = dr.Cells(8).Value.ToString()
                    frmPurchase_Return.txtDisc.Text = dr.Cells(9).Value.ToString()
                    frmPurchase_Return.txtFreightCharges.Text = dr.Cells(10).Value.ToString()
                    frmPurchase_Return.txtOtherCharges.Text = dr.Cells(11).Value.ToString()
                    frmPurchase_Return.txtPreviousDue.Text = dr.Cells(12).Value.ToString()
                    frmPurchase_Return.txtTotal.Text = dr.Cells(13).Value.ToString()
                    frmPurchase_Return.txtRoundOff.Text = dr.Cells(14).Value.ToString()
                    frmPurchase_Return.txtGrandTotal.Text = dr.Cells(15).Value.ToString()
                    frmPurchase_Return.txtTotalPaid.Text = dr.Cells(16).Value.ToString()
                    frmPurchase_Return.txtBalance.Text = dr.Cells(17).Value.ToString()
                    frmPurchase_Return.txtRemarks.Text = dr.Cells(18).Value.ToString()
                    frmPurchase_Return.btnSave.Enabled = False
                    frmPurchase_Return.DataGridView1.Enabled = True
                    frmPurchase_Return.btnAdd.Enabled = False
                    frmPurchase_Return.btnRemove.Enabled = False
                    frmPurchase_Return.lblSet.Text = "Not Allowed"
                    frmPurchase_Return.pnlCalc.Enabled = False
                    frmPurchase_Return.GetSupplierBalance1()
                    frmPurchase_Return.btnDelete.Enabled = True
                    frmPurchase_Return.GetSupplierInfo()
                    frmPurchase_Return.btnSelection.Enabled = False
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim sql As String = "SELECT PID, RTRIM(Productname),RTRIM(Warehouse),Qty,Purchase_Join.Price,TotalAmount,RTRIM(HasExpiryDate),RTRIM(ExpiryDate) from Purchase,Purchase_Join,Product where Purchase.ST_ID=Purchase_Join.PurchaseID and Purchase_Join.ProductID=Product.PID and ST_ID=" & dr.Cells(0).Value & ""
                    cmd = New SqlCommand(sql, con)
                    rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    frmPurchase_Return.DataGridView1.Rows.Clear()
                    While (rdr.Read() = True)
                        frmPurchase_Return.DataGridView1.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7))
                    End While
                    con.Close()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Sub GetUSed()
        Try
            For Each row As DataGridViewRow In frmPurchase.DataGridView1.Rows
                If Not row.Cells(9).Value = 0 Then


                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cq1 As String = "select Type from  ImeiSN where Imei =@d1"
                    cmd = New SqlCommand(cq1)
                    cmd.Parameters.AddWithValue("@d1", row.Cells(9).Value)
                    cmd.Connection = con
                    ModClasses.rdr2 = ModClasses.cmd.ExecuteReader()
                    Dim flag2222 As Boolean = ModClasses.rdr2.Read()
                    If flag2222 Then
                        row.Cells(9).Value = rdr2.GetValue(0)
                    End If
                    con.Close()
                End If

            Next
        Catch ex As Exception

        End Try
    End Sub
    Private Sub dgw_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles dgw.RowPostPaint
        Dim strRowNumber As String = (e.RowIndex + 1).ToString()
        Dim size As SizeF = e.Graphics.MeasureString(strRowNumber, Me.Font)
        If dgw.RowHeadersWidth < Convert.ToInt32((size.Width + 20)) Then
            dgw.RowHeadersWidth = Convert.ToInt32((size.Width + 20))
        End If
        Dim b As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(strRowNumber, Me.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2))

    End Sub
    Sub Reset()
        txtSupplierName.Text = ""
        dtpDateFrom.Text = Today
        dtpDateTo.Text = Today
        Getdata()
    End Sub



    Private Sub txtSupplierName_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtSupplierName.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = New SqlCommand("SELECT ST_ID, RTRIM(InvoiceNo), Date,RTRIM(PurchaseType),Supplier.ID, RTRIM(Supplier.SupplierID),RTRIM(Name), SubTotal, DiscountPer, Discount, FreightCharges, OtherCharges,PreviousDue, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, RTRIM(Purchase.Remarks) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID  and [Name] like N'%" & txtSupplierName.Text & "%' order by [Date]", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13), rdr(14), rdr(15), rdr(16), rdr(17), rdr(18))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btnGetData_Click(sender As System.Object, e As System.EventArgs) Handles btnGetData.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = New SqlCommand("SELECT ST_ID, RTRIM(InvoiceNo), Date,RTRIM(PurchaseType),Supplier.ID, RTRIM(Supplier.SupplierID),RTRIM(Name), SubTotal, DiscountPer, Discount, FreightCharges, OtherCharges,PreviousDue, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, RTRIM(Purchase.Remarks) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID  and [Date] between @d1 and @d2 order by [Date]", con)
            cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = dtpDateFrom.Value.Date
            cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = dtpDateTo.Value
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13), rdr(14), rdr(15), rdr(16), rdr(17), rdr(18))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnReset_Click(sender As System.Object, e As System.EventArgs) Handles btnReset.Click
        Reset()
    End Sub

    Private Sub btnExportExcel_Click(sender As System.Object, e As System.EventArgs) Handles btnExportExcel.Click
        ExportExcel(dgw)
    End Sub

    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class
