Imports System.Data.SqlClient

Public Class Edit_transfare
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
            Dim sql As String = "Select RTRIM(ST_ID),RTRIM(InvoiceNo),RTRIM(Date),RTRIM(transfareType),RTRIM(Supplier_ID),RTRIM(SubTotal),RTRIM(DiscountPer),RTRIM(Discount),RTRIM(PreviousDue),RTRIM(FreightCharges),RTRIM(OtherCharges),RTRIM(Total),RTRIM(RoundOff),RTRIM(GrandTotal),RTRIM(TotalPayment),RTRIM(PaymentDue),RTRIM(Remarks),RTRIM(checked),RTRIM(done),RTRIM(count),RTRIM(sent_user) from transfare where done='No'  and checked ='Yes' order by Date"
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

            Dim sql As String = "SELECT RTRIM(transfare_Join.SP_ID), RTRIM(transfare_Join.transfareID), RTRIM(Product.ProductName), RTRIM(transfare_Join.Qty), RTRIM(transfare_Join.Price), RTRIM(transfare_Join.TotalAmount), RTRIM(transfare_Join.Warehouse), RTRIM(transfare_Join.HasExpirydate), RTRIM(transfare_Join.ExpiryDate), RTRIM(transfare_Join.recived_qty), RTRIM(transfare_Join.diff), RTRIM(transfare_Join.checked),RTRIM(transfare_Join.ProductID),RTRIM(transfare_Join.ProductID) FROM transfare_Join INNER JOIN Product ON transfare_Join.ProductID = Product.PID where transfare_Join.transfareID='" & a & "' and transfare_Join.done='No' and transfare_Join.checked='Yes' and  transfare_Join.checked not like 0  "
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


        Else



            Label1.Text = dataGridViewRow.Cells(19).Value.ToString()


            Label4.Text = dataGridViewRow.Cells(20).Value.ToString()
            getdata2(Val(s.Remove(0, 2)))
        End If
    End Sub


    Private Sub dgw3_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)


    End Sub

    Private Sub dgw2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw2.CellDoubleClick
        Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)
        edit_qty_recive.reset()
        edit_qty_recive.Label2.Text = dataGridViewRow.Cells(1).Value.ToString()
        edit_qty_recive.Label3.Text = dataGridViewRow.Cells(2).Value.ToString()
        edit_qty_recive.Label4.Text = dataGridViewRow.Cells(3).Value.ToString()
        edit_qty_recive.Label5.Text = dataGridViewRow.Cells(4).Value.ToString()
        edit_qty_recive.Label6.Text = dataGridViewRow.Cells(5).Value.ToString()
        edit_qty_recive.Label7.Text = dataGridViewRow.Cells(6).Value.ToString()
        edit_qty_recive.Label8.Text = dataGridViewRow.Cells(7).Value.ToString()
        edit_qty_recive.Label9.Text = dataGridViewRow.Cells(8).Value.ToString()
        edit_qty_recive.Label10.Text = dataGridViewRow.Cells(9).Value.ToString()
        edit_qty_recive.Label11.Text = dataGridViewRow.Cells(10).Value.ToString()
        edit_qty_recive.Label12.Text = dataGridViewRow.Cells(11).Value.ToString()
        edit_qty_recive.Label15.Text = dataGridViewRow.Cells(12).Value.ToString()
        edit_qty_recive.Label16.Text = dataGridViewRow.Cells(0).Value.ToString()
        edit_qty_recive.Label17.Text = Me.Label4.Text



        edit_qty_recive.ShowDialog()
        getdata2(dataGridViewRow.Cells(1).Value.ToString())
        If dgw2.Rows.Count = 0 Then
            getdata()
        End If
    End Sub


    Private Sub تحديدكمقروءةToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles تحديدكمقروءةToolStripMenuItem.Click
        Try


            Dim result As DialogResult = MessageBox.Show("هل تريد تحديد هذا الاشعار ك مقروء",
                           "Warning",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                Exit Sub
            ElseIf result = DialogResult.Yes Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = String.Concat(New String() {"update notification set to_user=@d1,state=@d2,read_time=@d4,read_date=@d5 where id=@d3"})
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", frmLogin.UserID.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", "True")
                ModClasses.cmd.Parameters.AddWithValue("@d3", dataGridViewRow.Cells(0).Value.ToString())
                ModClasses.cmd.Parameters.AddWithValue("@d4", DateAndTime.Now.ToString("hh:mm tt"))
                ModClasses.cmd.Parameters.AddWithValue("@d5", DateAndTime.Now.ToString("dd/MM/yyyy"))

                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()



                MessageBox.Show("Successfully saved", "+", MessageBoxButtons.OK, MessageBoxIcon.Information)

                getdata()



            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class