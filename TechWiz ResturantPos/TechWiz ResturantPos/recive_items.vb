Imports System.Data.SqlClient

Public Class recive_items
    Private Sub recive_items_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reset()
    End Sub
    Sub reset()
        getdata()
    End Sub


    Sub getdata()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(ST_ID),RTRIM(InvoiceNo),RTRIM(Date),RTRIM(transfareType),RTRIM(Supplier_ID),RTRIM(SubTotal),RTRIM(DiscountPer),RTRIM(Discount),RTRIM(PreviousDue),RTRIM(FreightCharges),RTRIM(OtherCharges),RTRIM(Total),RTRIM(RoundOff),RTRIM(GrandTotal),RTRIM(TotalPayment),RTRIM(PaymentDue),RTRIM(Remarks),RTRIM(checked),RTRIM(done),RTRIM(count),rtrim(from_con) from transfare where done='No' order by Date"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13), rdr(14), rdr(15), rdr(16), rdr(17), rdr(18), rdr(19), rdr(20))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub getdata2(a As String)
        Try
            con = New SqlConnection(cs)
            con.Open()

            Dim sql As String = "SELECT RTRIM(transfare_Join.SP_ID), RTRIM(transfare_Join.transfareID), RTRIM(Product.ProductName), RTRIM(transfare_Join.Qty), RTRIM(transfare_Join.Price), RTRIM(transfare_Join.TotalAmount), RTRIM(transfare_Join.Warehouse), RTRIM(transfare_Join.HasExpirydate), RTRIM(transfare_Join.ExpiryDate), RTRIM(transfare_Join.recived_qty), RTRIM(transfare_Join.diff), RTRIM(transfare_Join.checked),RTRIM(transfare_Join.ProductID),RTRIM(transfare_Join.ProductID) FROM transfare_Join INNER JOIN Product ON transfare_Join.ProductID = Product.PID where transfare_Join.transfareID='" & a & "' and transfare_Join.done='No' "
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw2.Rows.Clear()
            While (rdr.Read() = True)
                dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13))
            End While
            dgw2.Visible = True
            dgw.Visible = False
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellDoubleClick

        Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)

        Dim s As String = dataGridViewRow.Cells(1).Value.ToString()


        con = New SqlConnection(cs)
        con.Open()
        Dim ctX As String = "select ST_ID from Purchase where ST_ID = '" & Val(s.Remove(0, 2)) & "'"
        cmd = New SqlCommand(ctX)
        cmd.Connection = con

        rdr = cmd.ExecuteReader()
        If (rdr.Read()) Then



            getdata2(Val(s.Remove(0, 2)))

            Label1.Text = dataGridViewRow.Cells(19).Value.ToString()
            qty_recive.constr.Text = dataGridViewRow.Cells(20).Value.ToString()

        Else



            Label1.Text = dataGridViewRow.Cells(19).Value.ToString()
            qty_recive.constr.Text = dataGridViewRow.Cells(20).Value.ToString()



            getdata2(Val(s.Remove(0, 2)))
        End If
    End Sub

    Sub insert()
        Try



            Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
            Dim s As String = dataGridViewRow.Cells(1).Value.ToString()
            Label3.Text = (Val(Label2.Text) - Val(dataGridViewRow.Cells(7).Value.ToString())) + (Val(dataGridViewRow.Cells(9).Value.ToString()) + Val(dataGridViewRow.Cells(10).Value.ToString()))
            con = New SqlConnection(cs)
            con.Open()
            Dim cb2 As String = "insert into Purchase(ST_ID, InvoiceNo, Date,PurchaseType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
            cmd = New SqlCommand(cb2)
            cmd.Parameters.AddWithValue("@d1", Val(s.Remove(0, 2)))
            cmd.Parameters.AddWithValue("@d2", DataGridViewRow.Cells(1).Value.ToString())
            cmd.Parameters.AddWithValue("@d3", DataGridViewRow.Cells(2).Value.ToString())
            cmd.Parameters.AddWithValue("@d4", DataGridViewRow.Cells(3).Value.ToString())
            cmd.Parameters.AddWithValue("@d5", Val(DataGridViewRow.Cells(4).Value.ToString()))
            cmd.Parameters.AddWithValue("@d6", Val(Label2.Text))
            cmd.Parameters.AddWithValue("@d7", Val(DataGridViewRow.Cells(6).Value.ToString()))
            cmd.Parameters.AddWithValue("@d8", Val(DataGridViewRow.Cells(7).Value.ToString()))
            cmd.Parameters.AddWithValue("@d9", Val(DataGridViewRow.Cells(8).Value.ToString()))
            cmd.Parameters.AddWithValue("@d10", Val(DataGridViewRow.Cells(9).Value.ToString()))
            cmd.Parameters.AddWithValue("@d11", Val(DataGridViewRow.Cells(10).Value.ToString()))
            cmd.Parameters.AddWithValue("@d12", Val(Label3.Text))
            cmd.Parameters.AddWithValue("@d13", Val(0))
            cmd.Parameters.AddWithValue("@d14", Val(Label3.Text))
            cmd.Parameters.AddWithValue("@d15", Val(0))
            cmd.Parameters.AddWithValue("@d16", Val(Label3.Text))
            cmd.Parameters.AddWithValue("@d17", DataGridViewRow.Cells(16).Value.ToString())
            cmd.Connection = con
            cmd.ExecuteNonQuery()
            con.Close()
            LedgerUpdate2(Val(Label3.Text), dataGridViewRow.Cells(1).Value.ToString())
            SupplierLedgerUpdate2(Val(Label3.Text), dataGridViewRow.Cells(1).Value.ToString())
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub dgw2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw2.CellDoubleClick
        Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)
        qty_recive.reset()
        qty_recive.Label2.Text = dataGridViewRow.Cells(1).Value.ToString()
        qty_recive.Label3.Text = dataGridViewRow.Cells(2).Value.ToString()
        qty_recive.Label4.Text = dataGridViewRow.Cells(3).Value.ToString()
        qty_recive.Label5.Text = dataGridViewRow.Cells(4).Value.ToString()
        qty_recive.Label6.Text = dataGridViewRow.Cells(5).Value.ToString()
        qty_recive.Label7.Text = dataGridViewRow.Cells(6).Value.ToString()
        qty_recive.Label8.Text = dataGridViewRow.Cells(7).Value.ToString()
        qty_recive.Label9.Text = dataGridViewRow.Cells(8).Value.ToString()
        qty_recive.Label10.Text = dataGridViewRow.Cells(9).Value.ToString()
        qty_recive.Label11.Text = dataGridViewRow.Cells(10).Value.ToString()
        qty_recive.Label12.Text = dataGridViewRow.Cells(11).Value.ToString()
        qty_recive.Label15.Text = dataGridViewRow.Cells(12).Value.ToString()
        qty_recive.Label16.Text = dataGridViewRow.Cells(0).Value.ToString()



        qty_recive.ShowDialog()
        getdata2(dataGridViewRow.Cells(1).Value.ToString())
        If Val(Label1.Text) - 1 = dgw2.Rows.Count Then
            insert()
            MsgBox("done")

        Else
            LedgerUpdate3(Val(Label2.Text), dataGridViewRow.Cells(1).Value.ToString())
            SupplierLedgerUpdate3(Val(Label2.Text), dataGridViewRow.Cells(1).Value.ToString())
        End If
        If dgw2.RowCount = 0 Then
            con = New SqlConnection(cs)
            con.Open()
            Dim cb222 As String = "Update transfare set done='Yes',checked='Yes' where ST_ID=@d1 "
            cmd = New SqlCommand(cb222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", dataGridViewRow.Cells(1).Value.ToString())
            cmd.ExecuteReader()
            con.Close()
            getdata()
            dgw2.Visible = False
            dgw.Visible = True
        Else
            con = New SqlConnection(cs)
            con.Open()
            Dim cb222 As String = "Update transfare set checked='Yes' where ST_ID=@d1 "
            cmd = New SqlCommand(cb222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", dataGridViewRow.Cells(1).Value.ToString())
            cmd.ExecuteReader()
            con.Close()
            getdata()
            dgw.Visible = False
            dgw2.Visible = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dgw2.Visible = False
        dgw.Visible = True
        getdata()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        transfare_Form.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmPurchase.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Edit_transfare.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        notification_data.Show()
    End Sub

    Private Sub dgw2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw2.CellContentClick

    End Sub
End Class