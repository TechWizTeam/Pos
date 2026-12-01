Imports System.Data.SqlClient

Public Class frmInstallment_and_term_requests

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
    Sub reload()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(Member_ID),RTRIM(BillNo), RTRIM(BillDate), RTRIM(Operator), RTRIM(GrandTotal),RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(day_num),RTRIM(PayCount),RTRIM(Paydate),RTRIM(payed),RTRIM(approved) from RestaurantPOS_BillingInfoHD where RestaurantPOS_BillingInfoHD.approved='pending' order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView5.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView5.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT HDCustomer.ID, HDCustomer.CustomerName, HDCustomer.Address, HDCustomer.ContactNo, HDCustomer.IDNo FROM RestaurantPOS_BillingInfoHD INNER JOIN HDCustomer ON RestaurantPOS_BillingInfoHD.Member_ID = HDCustomer.ID where RestaurantPOS_BillingInfoHD.approved='pending' ", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView1.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView1.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
        DataGridView1.Visible = True
        DataGridView5.Visible = False
        DataGridView2.Visible = False
        Button1.Visible = False
        DataGridView3.Visible = False
        Button2.Visible = False

    End Sub
    Private Sub frmInstallment_and_term_requests_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reload()

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT HDCustomer.ID, HDCustomer.CustomerName, HDCustomer.Address, HDCustomer.ContactNo, HDCustomer.IDNo FROM RestaurantPOS_BillingInfoHD INNER JOIN HDCustomer ON RestaurantPOS_BillingInfoHD.Member_ID = HDCustomer.ID where RestaurantPOS_BillingInfoHD.approved='pending' and HDCustomer.CustomerName like N'%" & TextBox1.Text & "%'  order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView1.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView1.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
            DataGridView1.Visible = True
            DataGridView5.Visible = False
            DataGridView2.Visible = False
            DataGridView3.Visible = False
            Button2.Visible = False
            Button1.Visible = False

        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

      
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
       

            Try
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(Member_ID),RTRIM(BillNo), RTRIM(BillDate), RTRIM(Operator), RTRIM(GrandTotal),RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(day_num),RTRIM(PayCount),RTRIM(Paydate),RTRIM(payed),RTRIM(approved) from RestaurantPOS_BillingInfoHD where Member_ID = '" & dataGridViewRow.Cells(0).Value.ToString() & "'  and  RestaurantPOS_BillingInfoHD.approved='pending' order by CustomerName", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView5.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView5.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13)})
                End While
                ModClasses.con.Close()
                DataGridView1.Visible = False
                DataGridView5.Visible = True
                DataGridView2.Visible = False
                DataGridView3.Visible = False
                Button2.Visible = False

            Catch ex As Exception
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub رفضToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles رفضToolStripMenuItem.Click
        Try
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()

            Dim cmdText As String = "Update RestaurantPOS_BillingInfoHD set approved='No' where id=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con

            ModClasses.cmd.Parameters.AddWithValue("@d1", dataGridViewRow.Cells(0).Value.ToString())

            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()
            MessageBox.Show("تم رفض الطلب", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            reload()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub تعديلالطلبToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles تعديلالطلبToolStripMenuItem.Click
        Try
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RestaurantPOS_OrderedProductBillHD.Dish, sum(RestaurantPOS_OrderedProductBillHD.Quantity) as Quantity , sum(RestaurantPOS_OrderedProductBillHD.TotalAmount) as TotalAmount FROM RestaurantPOS_BillingInfoHD INNER JOIN RestaurantPOS_OrderedProductBillHD ON RestaurantPOS_BillingInfoHD.BillNo = RestaurantPOS_OrderedProductBillHD.BillID where RestaurantPOS_BillingInfoHD.BillNo = '" & dataGridViewRow.Cells(0).Value.ToString() & "' Group By  RestaurantPOS_OrderedProductBillHD.Dish ", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView2.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView2.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
            DataGridView1.Visible = False
            DataGridView5.Visible = False
            DataGridView2.Visible = True
            Button1.Visible = True
            DataGridView3.Visible = False
            Button2.Visible = False

        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DataGridView2.Visible = False
        DataGridView1.Visible = False
        DataGridView5.Visible = True
        Button1.Visible = False
        DataGridView3.Visible = False
        Button2.Visible = False

    End Sub

    Private Sub عرضالطلباتالسابقةToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles عرضالطلباتالسابقةToolStripMenuItem.Click
        Try


            Try
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(BillNo), RTRIM(BillDate), RTRIM(Operator), RTRIM(GrandTotal),RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(day_num),RTRIM(PayCount),RTRIM(Paydate),RTRIM(payed),RTRIM(approved) from RestaurantPOS_BillingInfoHD where Member_ID = '" & dataGridViewRow.Cells(0).Value.ToString() & "'   order by CustomerName", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView3.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView3.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12)})
                End While
                ModClasses.con.Close()
                DataGridView1.Visible = False
                DataGridView5.Visible = False
                DataGridView2.Visible = False
                DataGridView3.Visible = True
                Button2.Visible = True
            Catch ex As Exception
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DataGridView2.Visible = False
        DataGridView1.Visible = True
        DataGridView5.Visible = False
        Button1.Visible = False
        DataGridView3.Visible = False
        Button2.Visible = False

    End Sub

    Private Sub موافقةToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles موافقةToolStripMenuItem.Click
        Try
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)
            Dim pay_date As String
            Dim bill_id, cus_id, total, day_num, pay_count, payed, value, id As Integer
            bill_id = Conversion.Val(dataGridViewRow.Cells(2).Value.ToString())
            cus_id = Conversion.Val(dataGridViewRow.Cells(1).Value.ToString())
            total = Conversion.Val(dataGridViewRow.Cells(5).Value.ToString())
            day_num = Conversion.Val(dataGridViewRow.Cells(9).Value.ToString())
            pay_count = Conversion.Val(dataGridViewRow.Cells(10).Value.ToString())
            pay_date = dataGridViewRow.Cells(11).Value.ToString()
            payed = Conversion.Val(dataGridViewRow.Cells(12).Value.ToString())
            id = Conversion.Val(dataGridViewRow.Cells(0).Value.ToString())

            value = Conversion.Val(dataGridViewRow.Cells(5).Value.ToString()) / Conversion.Val(dataGridViewRow.Cells(10).Value.ToString())
            Dim Num As Integer = 0
            Dim a7a As String
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = ("SELECT MAX(id) from pay")
            cmd = New SqlCommand(sql)
            cmd.Connection = con
            If (IsDBNull(cmd.ExecuteScalar)) Then
                Num = 1
                a7a = Num.ToString
            Else
                Num = cmd.ExecuteScalar + 1
                a7a = Num.ToString

            End If
            cmd.Dispose()
            con.Close()
            con.Dispose()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText2 As String = String.Concat(New String() {"insert into pay(id,cust_id,bill_id,payed_mony,payed_count,payed_value,pay_num,payed_date) VALUES (@d1,@d2,", bill_id, ",", total, ",@d3,@d4,@d5,@d6)"})
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", a7a)
            ModClasses.cmd.Parameters.AddWithValue("@d2", cus_id)
            ModClasses.cmd.Parameters.AddWithValue("@d3", pay_count)
            ModClasses.cmd.Parameters.AddWithValue("@d4", value)
            ModClasses.cmd.Parameters.AddWithValue("@d5", pay_count)
            ModClasses.cmd.Parameters.AddWithValue("@d6", DateTimePicker1.Value.ToString("yyyy/MM/dd"))

            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()
            For jooker As Integer = 1 To pay_count
                Dim dat As Date = DateTimePicker1.Value.ToString("yyyy/MM/dd")
                Dim a As String
                Dim black, reming, count As Integer
                black = value * (jooker)
                reming = total - black
                a = dat.AddDays(day_num * (jooker))
                count = Conversion.Val(dataGridViewRow.Cells(10).Value.ToString()) - (jooker)
                If count = 0 Then
                    Exit For
                End If

                con.Open()
                Dim a7a1, num1 As Integer
                Dim sql1 As String = ("SELECT MAX(id) from pay2")
                cmd = New SqlCommand(sql1)
                cmd.Connection = con
                If (IsDBNull(cmd.ExecuteScalar)) Then
                    num1 = 1
                    a7a1 = num1.ToString
                Else
                    num1 = cmd.ExecuteScalar + 1
                    a7a1 = num1.ToString

                End If
                cmd.Dispose()
                con.Close()
                con.Dispose()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText3 As String = String.Concat(New String() {"insert into pay2(id,pay_id,bill_id,cus_id,payed_count,payed_total,Remaining_amount,Remaining_payes,date,payed) VALUES (@d1,@d2,", bill_id, ",", cus_id, ",@d3,@d4,@d5,@d6,@d7,@d8)"})
                ModClasses.cmd = New SqlCommand(cmdText3)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", a7a1)
                ModClasses.cmd.Parameters.AddWithValue("@d2", a7a)
                ModClasses.cmd.Parameters.AddWithValue("@d3", value)
                ModClasses.cmd.Parameters.AddWithValue("@d4", total)
                ModClasses.cmd.Parameters.AddWithValue("@d5", reming)
                ModClasses.cmd.Parameters.AddWithValue("@d6", count)
                ModClasses.cmd.Parameters.AddWithValue("@d7", a)
                ModClasses.cmd.Parameters.AddWithValue("@d8", "No")

                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()

            Next
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()

            Dim cmdText As String = "Update RestaurantPOS_BillingInfoHD set approved='Yes' where id=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con

            ModClasses.cmd.Parameters.AddWithValue("@d1", dataGridViewRow.Cells(0).Value.ToString())

            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()
            MessageBox.Show("تم قبول الطلب", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            reload()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)

        End Try
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub

    Private Sub DataGridView3_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick

    End Sub
End Class