Imports System.Data.SqlClient

Public Class transfare_Form
    Sub a7a()
        Try


            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs1)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT RTRIM(name) FROM [constring] order by id", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.ComboBox1.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.ComboBox1.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try


        Try


            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs1)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT RTRIM(name) FROM [constring] order by id", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.ComboBox2.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.ComboBox2.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
    Sub GetSupplierBalance()
        Try
            num1 = 0
            num2 = 0
            num3 = 0
            con = New SqlConnection(cs3)
            con.Open()
            Dim sql As String = "SELECT isNULL(Sum(PaymentDue),0)-IsNull(Sum(PreviousDue),0) from Supplier,Purchase where Supplier.ID=Purchase.Supplier_ID and Supplier.ID=@d1 group By Supplier.ID"

            cmd = New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@d1", Val(txtSup_ID.Text))
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If (rdr.Read() = True) Then
                num1 = rdr.GetValue(0)
            End If
            con.Close()
            con = New SqlConnection(cs3)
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
                str = "EGP"
            ElseIf Val(lblBalance.Text < 0) Then
                str = "EGP"
            End If
            txtPreviousDue.Text = num3
            lblBalance.Text = Math.Abs(Val(lblBalance.Text))
            lblBalance.Text = (lblBalance.Text)
        Catch ex As Exception
        End Try
    End Sub
    Dim str As String
    Dim st As String
    Dim num1, num2, num3, num4, num5, num6, num7, num8, num9, num10, num11 As Decimal
    Sub GetSupplierInfo()
        Try
            con = New SqlConnection(cs3)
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
        End Try
    End Sub
    Private Sub transfare_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where id=1"

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs5 = rdr(0)

        Catch ex As Exception

        End Try



        a7a()
        GetSupplierInfo()
        GetSupplierBalance()
        auto11()
        reset()
    End Sub
    Private Sub ComboBox1_TextChanged(sender As Object, e As EventArgs) Handles ComboBox1.TextChanged
        Try

            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where name=@d1"
            cmdd.Parameters.AddWithValue("@d1", ComboBox1.Text)

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs2 = rdr(0)

            GetData1()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ComboBox2_TextChanged(sender As Object, e As EventArgs) Handles ComboBox2.TextChanged
        Try

            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where name=@d1"
            cmdd.Parameters.AddWithValue("@d1", ComboBox2.Text)

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs3 = rdr(0)

            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs3)
                ModClasses.con.Open()
                Dim cmdText24 As String = "select top 1 id from ver "
                ModClasses.cmd = New SqlCommand(cmdText24)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag24 As Boolean = ModClasses.rdr.Read()
                If Not flag24 Then


                    MsgBox("الفرع غير متصل بالانترنت", MsgBoxStyle.Critical, "Error")

                Else

                    Panel1.Enabled = True
                    Panel3.Enabled = True
                    GroupBox2.Enabled = True
                    pnlCalc.Enabled = True
                    reset()

                End If

            Catch ex As Exception
                MsgBox("الفرع غير متصل بالانترنت", MsgBoxStyle.Critical, "Error")

            End Try
        Catch ex As Exception

        End Try
    End Sub
    Public Sub GetData1()
        Try
            con = New SqlConnection(cs2)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),RTRIM(Temp_Stock_Store.Dish),RTRIM(Dish.Category),Qty from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 order by Dish"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub txtItemName_TextChanged(sender As Object, e As EventArgs) Handles txtItemName.TextChanged
        Try
            con = New SqlConnection(cs2)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),RTRIM(Temp_Stock_Store.Dish),RTRIM(Dish.Category),Qty from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0  and Dish like N'%" & txtItemName.Text & "%'   order by Dish"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellDoubleClick
        Try
            Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
            If Not dataGridViewRow.Cells(3).Value = 0 Then


                dataGridViewRow.Cells(3).Value = dataGridViewRow.Cells(3).Value.ToString() - 1


                Dim bolDuplicateWasFound As Boolean = False

                For y As Integer = 0 To dgw2.Rows.Count - 1
                    If dataGridViewRow.Cells(0).Value.ToString() = dgw2.Rows(y).Cells(6).Value.ToString Then
                        bolDuplicateWasFound = True




                        dgw2.Rows(y).Cells(15).Value = dgw2.Rows(y).Cells(15).Value + 1
                    End If
                Next

                If Not bolDuplicateWasFound Then
                    con = New SqlConnection(cs2)
                    con.Open()
                    Dim ctX As String = "select barcode from Dish where barcode = '" + dataGridViewRow.Cells(0).Value.ToString() & "'"
                    cmd = New SqlCommand(ctX)
                    cmd.Connection = con

                    rdr = cmd.ExecuteReader()
                    If (rdr.Read()) Then

                        con1 = New SqlConnection(cs2)
                        con1.Open()
                        Dim sql As String = "SELECT rtrim(Dish.DishName), rtrim(Dish.Category), rtrim(Dish.Rate), rtrim(Dish.Discount), rtrim(Dish.BackColor), rtrim(Dish.Kitchen), rtrim(Dish.barcode), rtrim(Dish.size), rtrim(Dish.col), rtrim(Dish.material), rtrim(Dish.gender), rtrim(Dish.season), rtrim(Dish.classificationtop), rtrim(Dish.factory), rtrim(Dish.limit), rtrim(Product.PID), rtrim(Purchase_Join.Price) FROM Dish INNER JOIN (Product INNER JOIN Purchase_Join ON Product.PID = Purchase_Join.ProductID) ON Dish.DishName = Product.ProductName where Dish.barcode = '" & dataGridViewRow.Cells(0).Value.ToString() & "'"
                        cmd = New SqlCommand(sql, con1)
                        rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)

                        If (rdr.Read() = True) Then
                            dgw2.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12), rdr(13), rdr(14), 1, rdr(15), rdr(16))
                        End If
                        con1.Close()

                    End If



                End If
            Else
                MsgBox("لقد نفذت الكمية ", MsgBoxStyle.Critical, "Error")
                Exit Sub


            End If

            txtSubTotal.Text = 0
            For Each row As DataGridViewRow In dgw2.Rows

                txtSubTotal.Text += Val(row.Cells(15).Value) * Val(row.Cells(17).Value)

            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub txtSubTotal_TextChanged(sender As Object, e As EventArgs) Handles txtSubTotal.TextChanged
        Compute()
    End Sub

    Private Sub txtDiscPer_TextChanged(sender As Object, e As EventArgs) Handles txtDiscPer.TextChanged
        Compute()
    End Sub

    Private Sub txtFreightCharges_TextChanged(sender As Object, e As EventArgs) Handles txtFreightCharges.TextChanged
        Compute()
    End Sub

    Private Sub txtOtherCharges_TextChanged(sender As Object, e As EventArgs) Handles txtOtherCharges.TextChanged
        Compute()
    End Sub
    Private Function GenerateID11() As String
        con = New SqlConnection(cs3)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM transfare ORDER BY ST_ID DESC", con)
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

    Sub auto11()
        Try
            txtST_ID.Text = GenerateID11()
            txtInvoiceNo.Text = "P-" + GenerateID11()
        Catch ex As Exception
        End Try
    End Sub
    Sub reset()
        cmbPurchaseType.SelectedIndex = 1
        txtSubTotal.Text = 0.00
        GetSupplierInfo()
        GetSupplierBalance()
        auto11()
        Compute()
    End Sub
    Private Sub cmbPurchaseType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPurchaseType.SelectedIndexChanged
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

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged




    End Sub
    Sub reset2()

        TextBox1.Text = ""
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
        txtSup_ID.Text = "1"
        txtFreightCharges.Text = "0.00"
        txtGrandTotal.Text = ""
        txtInvoiceNo.Text = ""
        txtOtherCharges.Text = "0.00"
        txtPreviousDue.Text = "0.00"
        txtRemarks.Text = ""
        txtRoundOff.Text = "0.00"
        txtTotalPaid.Text = "0.00"
        cmbPurchaseType.SelectedIndex = 1
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        dgw2.Rows.Clear()
        dtpDate.Text = Today
        pnlCalc.Enabled = True
        lblBalance.Text = "0.00"
        txtTotalPaid.ReadOnly = True
        txtTotalPaid.Enabled = False
        dgw.Rows.Clear()
        Panel1.Enabled = False

        Panel3.Enabled = False
        GroupBox2.Enabled = False
        pnlCalc.Enabled = False
        reset()
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ComboBox2.Enabled = True

    End Sub

    Private Sub dgw2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw2.CellContentClick

    End Sub

    Private Function GenerateID1() As String
        con = New SqlConnection(cs3)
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

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Function GenerateID() As String
        con = New SqlConnection(cs3)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 PID FROM Product ORDER BY PID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("PID")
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
            stid.Text = GenerateID1()

            txtID.Text = GenerateID()
            txtProductCode.Text = "P-" + GenerateID()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
    Dim pid As String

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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try






            auto11()
            con = New SqlConnection(cs3)
            con.Open()
            Dim cb2 As String = "insert into transfare(ST_ID, InvoiceNo, Date,transfareType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks,checked,done,count,from_con,sent_user) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17,'No','No',@d18,@d19,@d20)"
            cmd = New SqlCommand(cb2)
            cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
            cmd.Parameters.AddWithValue("@d2", txtInvoiceNo.Text)
            cmd.Parameters.AddWithValue("@d3", dtpDate.Value.Date)
            cmd.Parameters.AddWithValue("@d4", cmbPurchaseType.Text)
            cmd.Parameters.AddWithValue("@d5", Val(txtSup_ID.Text))
            cmd.Parameters.AddWithValue("@d6", Val(total.Text))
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
            cmd.Parameters.AddWithValue("@d18", dgw2.Rows.Count.ToString)

            cmd.Parameters.AddWithValue("@d19", cs2)
            cmd.Parameters.AddWithValue("@d20", frmLogin.UserID.Text)

            cmd.Connection = con
            cmd.ExecuteReader()
            con.Close()
            con = New SqlConnection(cs5)
            con.Open()
            Dim cb33 As String = "insert into transfare(ST_ID, InvoiceNo, Date,transfareType, Supplier_ID, SubTotal, DiscountPer, Discount, PreviousDue, FreightCharges, OtherCharges, Total, RoundOff, GrandTotal, TotalPayment, PaymentDue, Remarks,checked,done,count,from_con,from_sub,to_sub,sent_user) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17,'No','No',@d18,@d19,d20,d21,@d22)"
            cmd = New SqlCommand(cb33)
            cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
            cmd.Parameters.AddWithValue("@d2", txtInvoiceNo.Text)
            cmd.Parameters.AddWithValue("@d3", dtpDate.Value.Date)
            cmd.Parameters.AddWithValue("@d4", cmbPurchaseType.Text)
            cmd.Parameters.AddWithValue("@d5", Val(txtSup_ID.Text))
            cmd.Parameters.AddWithValue("@d6", Val(total.Text))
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
            cmd.Parameters.AddWithValue("@d18", dgw2.Rows.Count.ToString)

            cmd.Parameters.AddWithValue("@d19", cs2)
            cmd.Parameters.AddWithValue("@d20", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@d21", ComboBox2.Text)
            cmd.Parameters.AddWithValue("@d22", frmLogin.UserID.Text)

            cmd.Connection = con
            cmd.ExecuteReader()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")

        End Try

        For Each row As DataGridViewRow In dgw2.Rows





            auto()
            con = New SqlConnection(cs3)
            con.Open()
            Dim ctX As String = "select DishName from Dish where DishName like N'%" + row.Cells(0).Value & "%'"
            cmd = New SqlCommand(ctX)
            cmd.Connection = con

            rdr = cmd.ExecuteReader()
            If (rdr.Read()) Then








            Else

                con = New SqlConnection(cs3)
                con.Open()
                Dim ctXr As String = "select CategoryName from Category where CategoryName like N'%" + row.Cells(1).Value() & "%'"
                cmd = New SqlCommand(ctXr)
                cmd.Connection = con

                rdr = cmd.ExecuteReader()
                If (rdr.Read()) Then



                    ModClasses.con = New SqlConnection(ConnectionString.cs3)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,barcode,size,col,material,gender,season,classificationtop,factory,Kitchen,limit) VALUES (@d1,@d2,", row.Cells(2).Value, ",", row.Cells(3).Value(), ",@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", row.Cells(0).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", row.Cells(4).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", row.Cells(6).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", row.Cells(7).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d6", row.Cells(8).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d7", row.Cells(9).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d8", row.Cells(10).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d9", row.Cells(11).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d10", row.Cells(12).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d11", row.Cells(13).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d12", row.Cells(5).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d13", row.Cells(14).Value)
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()



                    con = New SqlConnection(cs3)
                    con.Open()
                    Dim cb As String = "insert into Product(ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (@d1,@d2,@d3,@d4,@d5,@d6," & "1" & ",@d7)"
                    cmd = New SqlCommand(cb)
                    cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                    cmd.Parameters.AddWithValue("@d2", row.Cells(0).Value)
                    cmd.Parameters.AddWithValue("@d3", row.Cells(1).Value)
                    cmd.Parameters.AddWithValue("@d4", "")
                    cmd.Parameters.AddWithValue("@d5", "قطعة")
                    cmd.Parameters.AddWithValue("@d6", Val(row.Cells(2).Value))
                    cmd.Parameters.AddWithValue("@d7", row.Cells(6).Value)

                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                    con = New SqlConnection(cs3)
                    con.Open()
                    Dim cb1 As String = "insert into Product_OpeningStock(ProductID,Warehouse,Qty,HasExpiryDate,ExpiryDate) VALUES (" & txtID.Text & " ,@d1,@d2,@d3,@d4)"
                    cmd = New SqlCommand(cb1)
                    cmd.Connection = con
                    ' Prepare command for repeated execution
                    cmd.Prepare()
                    ' Data to be inserted
                    cmd.Parameters.AddWithValue("@d1", "مخزن مبيعات")

                    cmd.Parameters.AddWithValue("@d2", "0")


                    cmd.Parameters.AddWithValue("@d3", "No")
                    cmd.Parameters.AddWithValue("@d4", "")
                    cmd.ExecuteNonQuery()
                    cmd.Parameters.Clear()

                    con.Close()










                Else


                    rdr.Close()
                    con.Close()
                    con.Open()
                    Dim cb As String = "insert into Category(CategoryName,VAT,ST,SC,BackColor) VALUES (@d1,@d3,@d4,@d5,@d2)"
                    cmd = New SqlCommand(cb)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    cmd.Parameters.AddWithValue("@d2", row.Cells(4).Value)
                    cmd.Parameters.AddWithValue("@d3", "0")
                    cmd.Parameters.AddWithValue("@d4", "0")
                    cmd.Parameters.AddWithValue("@d5", "0")

                    cmd.ExecuteReader()
                    con.Close()


                    ModClasses.con = New SqlConnection(ConnectionString.cs3)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,barcode,size,col,material,gender,season,classificationtop,factory,Kitchen,limit) VALUES (@d1,@d2,", row.Cells(2).Value, ",", row.Cells(3).Value(), ",@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", row.Cells(0).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", row.Cells(4).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", row.Cells(6).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", row.Cells(7).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d6", row.Cells(8).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d7", row.Cells(9).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d8", row.Cells(10).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d9", row.Cells(11).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d10", row.Cells(12).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d11", row.Cells(13).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d12", row.Cells(5).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d13", row.Cells(14).Value)
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()



                    con = New SqlConnection(cs3)
                    con.Open()
                    Dim cb44 As String = "insert into Product(PID,ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (" & txtID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6," & "1" & ",@d7)"
                    cmd = New SqlCommand(cb44)
                    cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                    cmd.Parameters.AddWithValue("@d2", row.Cells(0).Value)
                    cmd.Parameters.AddWithValue("@d3", row.Cells(1).Value)
                    cmd.Parameters.AddWithValue("@d4", "")
                    cmd.Parameters.AddWithValue("@d5", "قطعة")
                    cmd.Parameters.AddWithValue("@d6", Val(row.Cells(2).Value))
                    cmd.Parameters.AddWithValue("@d7", row.Cells(6).Value)

                    cmd.Connection = con
                    cmd.ExecuteNonQuery()
                    con.Close()
                    con = New SqlConnection(cs3)
                    con.Open()
                    Dim cb1 As String = "insert into Product_OpeningStock(ProductID,Warehouse,Qty,HasExpiryDate,ExpiryDate) VALUES (" & txtID.Text & " ,@d1,@d2,@d3,@d4)"
                    cmd = New SqlCommand(cb1)
                    cmd.Connection = con
                    ' Prepare command for repeated execution
                    cmd.Prepare()
                    ' Data to be inserted
                    cmd.Parameters.AddWithValue("@d1", "مخزن مبيعات")

                    cmd.Parameters.AddWithValue("@d2", "0")


                    cmd.Parameters.AddWithValue("@d3", "No")
                    cmd.Parameters.AddWithValue("@d4", "")
                    cmd.ExecuteNonQuery()
                    cmd.Parameters.Clear()

                    con.Close()





                    For Each row2 As DataGridViewRow In dgw2.Rows

                        If Not row2.IsNewRow Then
                            stoke((row2.Cells(0).Value), ComboBox2.Text & "منصرف تحويل منتجات الى ", (row2.Cells(15).Value))

                        End If
                    Next



                End If

            End If



        Next

        Try


            For Each row2 As DataGridViewRow In dgw2.Rows





                con = New SqlConnection(cs3)
                con.Open()
                Dim cb11 As String = "insert into transfare_Join(transfareID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate,checked,recived_qty,diff,done) VALUES (" & txtST_ID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,'No','0','0','No')"
                cmd = New SqlCommand(cb11)
                cmd.Connection = con
                ' Prepare command for repeated execution
                cmd.Prepare()
                ' Data to be inserted

                If Not row2.IsNewRow Then
                    cmd.Parameters.AddWithValue("@d1", Val(row2.Cells(16).Value))
                    cmd.Parameters.AddWithValue("@d2", "مخزن مبيعات")
                    cmd.Parameters.AddWithValue("@d3", Val(row2.Cells(15).Value))
                    cmd.Parameters.AddWithValue("@d4", Val(row2.Cells(17).Value))
                    cmd.Parameters.AddWithValue("@d5", Val(row2.Cells(15).Value) * Val(row2.Cells(17).Value))
                    cmd.Parameters.AddWithValue("@d6", "No")
                    cmd.Parameters.AddWithValue("@d7", "")
                    cmd.ExecuteNonQuery()
                    cmd.Parameters.Clear()
                End If





                con = New SqlConnection(cs5)
                con.Open()
                Dim cb111 As String = "insert into transfare_Join(transfareID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate,checked,recived_qty,diff,done) VALUES (" & txtST_ID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,'No','0','0','No')"
                cmd = New SqlCommand(cb111)
                cmd.Connection = con
                ' Prepare command for repeated execution
                cmd.Prepare()
                ' Data to be inserted

                If Not row2.IsNewRow Then
                    cmd.Parameters.AddWithValue("@d1", Val(row2.Cells(16).Value))
                    cmd.Parameters.AddWithValue("@d2", "مخزن مبيعات")
                    cmd.Parameters.AddWithValue("@d3", Val(row2.Cells(15).Value))
                    cmd.Parameters.AddWithValue("@d4", Val(row2.Cells(17).Value))
                    cmd.Parameters.AddWithValue("@d5", Val(row2.Cells(15).Value) * Val(row2.Cells(17).Value))
                    cmd.Parameters.AddWithValue("@d6", "No")
                    cmd.Parameters.AddWithValue("@d7", "")
                    cmd.ExecuteNonQuery()
                    cmd.Parameters.Clear()
                End If


                con = New SqlConnection(cs2)
                con.Open()
                Dim cb222 As String = "Update Temp_Stock set Qty=Qty - " & row2.Cells(15).Value & " where Warehouse=@d1 and ProductID=@d2"
                cmd = New SqlCommand(cb222)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", "مخزن مبيعات")
                cmd.Parameters.AddWithValue("@d2", Val(pid))
                cmd.ExecuteReader()
                con.Close()


                con = New SqlConnection(cs2)
                con.Open()
                Dim cb322 As String = "Update Temp_Stock_store set Qty=Qty - " & Val(row2.Cells(15).Value) & " where Dish=@d1"
                cmd = New SqlCommand(cb322)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", row2.Cells(0).Value)
                cmd.ExecuteReader()
                con.Close()

            Next


            notification(txtInvoiceNo.Text, frmLogin.UserID.Text, "", "تم ارسال فاتورة جديدة ", "False", "", DateAndTime.Now.ToString("hh:mm tt"), DateAndTime.Now.ToString("dd/MM/yyyy"), "", "", "")


            'total.Text = Val(txtGrandTotal.Text) - Val(txtPreviousDue.Text)
            If cmbPurchaseType.SelectedIndex = 1 Then
                SupplierLedgerSave2(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, 0, txtSupplierID.Text)
            End If

            If cmbPurchaseType.SelectedIndex = 1 Then
                LedgerSave2(dtpDate.Value.Date, txtSupplierName.Text, txtInvoiceNo.Text, "Purchase", 0, 0, txtSupplierID.Text)
            End If

            'LogFunc(frmLogin.UserID.Text, "added the new Purchase having Invoice No. '" & txtInvoiceNo.Text & "'")
            MessageBox.Show("Successfully saved", "+", MessageBoxButtons.OK, MessageBoxIcon.Information)

            con.Close()
            reset()
            reset2()
            con.Close()
            dgw2.Rows.Clear()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)

            Dim bolDuplicateWasFound As Boolean = False

            For y As Integer = 0 To dgw.Rows.Count - 1
                If DataGridViewRow.Cells(6).Value.ToString() = dgw.Rows(y).Cells(0).Value.ToString Then
                    bolDuplicateWasFound = True



                    dgw.Rows(y).Cells(3).Value = dgw.Rows(y).Cells(3).Value + dataGridViewRow.Cells(15).Value.ToString()

                    End If
            Next

            For Each obj As Object In Me.dgw2.SelectedRows
                Dim dataGridViewRow32 As DataGridViewRow = CType(obj, DataGridViewRow)
                Me.dgw2.Rows.Remove(dataGridViewRow32)
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        txtSubTotal.Text = 0
        For Each row As DataGridViewRow In dgw2.Rows

            txtSubTotal.Text += Val(row.Cells(15).Value) * Val(row.Cells(17).Value)

        Next
    End Sub

    Private Sub btnPlus1_Click(sender As Object, e As EventArgs) Handles btnPlus1.Click
        Try




            Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)


            Dim bolDuplicateWasFound As Boolean = False

            For y As Integer = 0 To dgw.Rows.Count - 1
                If dataGridViewRow.Cells(6).Value.ToString() = dgw.Rows(y).Cells(0).Value.ToString Then
                    bolDuplicateWasFound = True


                    If Not dgw.Rows(y).Cells(3).Value = 0 Then

                        dgw.Rows(y).Cells(3).Value = dgw.Rows(y).Cells(3).Value - 1
                    Else

                        MsgBox("لقد نفذت الكمية ", MsgBoxStyle.Critical, "Error")

                        Exit Sub
                    End If
                End If
            Next


            dataGridViewRow.Cells(15).Value = dataGridViewRow.Cells(15).Value.ToString() + 1
            btnMinus1.Enabled = True
            txtSubTotal.Text = 0
            For Each row As DataGridViewRow In dgw2.Rows

                txtSubTotal.Text += Val(row.Cells(15).Value) * Val(row.Cells(17).Value)

            Next


            dataGridViewRow.Cells(3).Value = dataGridViewRow.Cells(3).Value.ToString() - 1



        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnMinus1_Click(sender As Object, e As EventArgs) Handles btnMinus1.Click
        Try

            Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)


            Dim bolDuplicateWasFound As Boolean = False

            For y As Integer = 0 To dgw.Rows.Count - 1
                If dataGridViewRow.Cells(6).Value.ToString() = dgw.Rows(y).Cells(0).Value.ToString Then
                    bolDuplicateWasFound = True



                    dgw.Rows(y).Cells(3).Value = dgw.Rows(y).Cells(3).Value + 1

                End If
            Next

            dataGridViewRow.Cells(15).Value = dataGridViewRow.Cells(15).Value.ToString() - 1
            If dataGridViewRow.Cells(15).Value = 1 Then
                btnMinus1.Enabled = False

            End If
            txtSubTotal.Text = 0
            For Each row As DataGridViewRow In dgw2.Rows

                txtSubTotal.Text += Val(row.Cells(15).Value) * Val(row.Cells(17).Value)

            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtItemName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemName.KeyDown
        Dim flag As Boolean = e.KeyCode = Keys.[Return]
        If flag Then
            Try
                con = New SqlConnection(cs2)
                con.Open()
                Dim sql As String = "Select RTRIM(barcode), RTRIM(Dish),RTRIM(Category),Qty from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 and   barcode = N'" & txtItemName.Text & "'  order by Dish"
                cmd = New SqlCommand(sql, con)
                rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
                dgw.Rows.Clear()
                While (rdr.Read() = True)
                    dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3))
                End While
                con.Close()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub dgw2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw2.CellClick

        Dim dataGridViewRow As DataGridViewRow = Me.dgw2.SelectedRows(0)
        If dataGridViewRow.Cells(15).Value = 1 Then
            btnMinus1.Enabled = False
        Else

            btnMinus1.Enabled = True
        End If


    End Sub
End Class