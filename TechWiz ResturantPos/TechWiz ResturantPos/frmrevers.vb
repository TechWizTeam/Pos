Imports System.Data.SqlClient

Public Class frmrevers

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Sub reset()
        Label10.Text = ""
        Label7.Text = ""
        Label9.Text = ""
        billid.Text = ""
        TextBox2.Text = ""
        TextBox1.Text = ""
        billqty.Text = ""
        OP_ID.Text = ""
        price.Text = ""
        item.Text = ""
        custid.Text = ""
        revesedqty.Text = ""
        TextBox3.Text = ""
        Try
            TextBox4.Text = Val(TextBox2.Text) * Val(TextBox3.Text)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try



            'If Not Integer.TryParse(TextBox2.Text, Nothing) Then
            '    MsgBox("لايمكن ارجاع الكسور والسايب", MsgBoxStyle.Critical, "Error")
            '    Exit Sub
            'End If

            'If Not Integer.TryParse(Val(billqty.Text), Nothing) Then
            '    MsgBox("لايمكن ارجاع الكسور والسايب", MsgBoxStyle.Critical, "Error")
            '    Exit Sub
            'End If

            If Conversion.Val(billqty.Text) - Conversion.Val(TextBox2.Text) < 0 Then
                MsgBox("الكمية المدخلة اكبر من الكمية الفعلية", MsgBoxStyle.Critical, "Error")
                Exit Sub
            Else
                Label7.Text = Conversion.Val(billqty.Text) - Conversion.Val(TextBox2.Text)
            End If
            If Conversion.Val(TextBox3.Text) > Conversion.Val(price.Text) Then
                MsgBox("السعر المدخل اكبر من سعر الصنف ", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = ("SELECT OP_ID from ReverseData where OP_ID = '" & OP_ID.Text & "' ")
            cmd = New SqlCommand(sql)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()

            rdr.Read()
            Dim subtotal As Integer

            subtotal = Conversion.Val(TextBox2.Text) * Conversion.Val(price.Text)
            Dim TotalAmount As Integer
            TotalAmount = Conversion.Val(TextBox2.Text) * Conversion.Val(TextBox3.Text)
            If rdr.HasRows = False Then
                cmd.Dispose()
                con.Close()
                con.Dispose()



                ModClasses.con = New SqlConnection(ConnectionString.cs)
                Dim cmdText As String = "insert into ReverseData(OP_ID,BillID,Dish,Rate,Quantity,TotalAmount,Notes,cus_id,userid,date,time,approved,subtotal)  VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(OP_ID.Text))
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.billid.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.item.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d4", Me.price.Text)


                ModClasses.cmd.Parameters.AddWithValue("@d5", TextBox2.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d6", TotalAmount)
                ModClasses.cmd.Parameters.AddWithValue("@d7", TextBox1.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d8", custid.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d9", frmLogin.UserID.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d10", DateTime.Now)
                ModClasses.cmd.Parameters.AddWithValue("@d11", DateTimePicker1.Value.ToString("hh:mm tt"))


                ModClasses.cmd.Parameters.AddWithValue("@d12", "Yes")
                ModClasses.cmd.Parameters.AddWithValue("@d13", subtotal)

                ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                ModClasses.con2.Open()
                Dim cmdText4 As String = "Update Temp_Stock_store set Qty=Qty + @d2 where Dish=@d1"
                ModClasses.cmd2 = New SqlCommand(cmdText4)
                ModClasses.cmd2.Connection = ModClasses.con2
                ModClasses.cmd2.Parameters.AddWithValue("@d1", item.Text)
                ModClasses.cmd2.Parameters.AddWithValue("@d2", Conversion.Val(TextBox2.Text))

                ModClasses.cmd2.ExecuteReader()
                ModClasses.con2.Close()


                ModClasses.con.Open()
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()

                LogFunc(frmLogin.UserType.Text, Conversion.Val(OP_ID.Text) & "تم تسجيل فاتورة مرتجع برقم ")

            ElseIf rdr.HasRows = True Then



                'Num = cmd.ExecuteScalar + 1
                'a7a = Num.ToString
                cmd.Dispose()
                con.Close()
                con.Dispose()



                Dim conn As New SqlConnection(cs)
                conn.Open()
                Dim cmdd As New SqlCommand
                cmdd = conn.CreateCommand()
                cmdd.CommandText = "SELECT RTRIM(Quantity) from ReverseData where OP_ID=@d1"
                cmdd.Parameters.AddWithValue("@d1", OP_ID.Text)

                rdr = cmdd.ExecuteReader()
                If rdr.Read() = True Then
                    revesedqty.Text = rdr(0)


                    Dim qty, qty2 As Integer
                    qty = Conversion.Val(revesedqty.Text) + Conversion.Val(TextBox2.Text)
                    qty2 = Conversion.Val(billqty.Text) - qty
                    If qty2 < 0 Then
                        MsgBox("لايمكن تسجيل مرتجع اكبر من كمية فاتورة البيع", MsgBoxStyle.Critical, "Error")
                        Exit Sub

                    Else


                        Dim jooo As Integer
                        jooo = qty * Conversion.Val(TextBox3.Text)
                        Dim jooo2 As Integer
                        jooo2 = qty * Conversion.Val(price.Text)


                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText5 As String = "Update ReverseData set Quantity=Quantity + @d2 , TotalAmount=TotalAmount + @d3 ,subtotal=subtotal + @d5 where OP_ID=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText5)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", OP_ID.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(TextBox2.Text))
                        ModClasses.cmd.Parameters.AddWithValue("@d3", TotalAmount)
                        ModClasses.cmd.Parameters.AddWithValue("@d5", subtotal)

                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()


                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "Update Temp_Stock_store set Qty=Qty + @d2 where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", item.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(TextBox2.Text))

                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()



                    End If


                    ModClasses.con.Open()
                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()







                End If

            End If



            MsgBox("تم تسجيل المرتجع بنجاح", MsgBoxStyle.Information, "Done")

            LedgerSave(DateTimePicker1.Value.Date, "فاتورة مرتجع مبيعات", billid.Text, "فاتورة مرتجع مبيعات", TotalAmount, 0, "")

            LogFunc(frmLogin.UserType.Text, Conversion.Val(OP_ID.Text) & "تم تسجيل فاتورة مرتجع  مبيعات برقم ")

            stoke(item.Text, "وارد مرتجعات مبيعات", TextBox2.Text)

            reset()
            Me.Close()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        Try
            TextBox4.Text = Val(TextBox2.Text) * Val(TextBox3.Text)
        Catch ex As Exception

        End Try

    End Sub
End Class