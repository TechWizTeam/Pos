Imports System.Data.SqlClient

Public Class qty_recive
    Sub reset()
        TextBox1.Text = ""
        Label2.Text = ""
        Label3.Text = ""
        Label4.Text = ""
        Label5.Text = ""
        Label6.Text = ""
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
        Label10.Text = ""
        Label11.Text = ""
        Label12.Text = ""
        Label14.Text = ""

    End Sub
    Sub calc()
        Label14.Text = Val(TextBox1.Text) - Val(Label4.Text)
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not Val(Label14.Text) = 0 Then



            notification2("R- " + Label2.Text, frmLogin.UserID.Text, "", "هناك فرق فى كمية الفاتورة المستلمة برقم " & Label2.Text & " ", "False", "", DateAndTime.Now.ToString("hh:mm tt"), DateAndTime.Now.ToString("dd/MM/yyyy"), "", "", "")


            con = New SqlConnection(cs)
            con.Open()
            Dim cb2222 As String = "Update transfare_Join set checked='Yes',done='No',diff=@d1,recived_qty=@d2 where SP_ID=@d3 "
            cmd = New SqlCommand(cb2222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Val(Label14.Text))
            cmd.Parameters.AddWithValue("@d2", Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d3", Label16.Text)

            cmd.ExecuteReader()
            con.Close()





            MsgBox("هناك فرق فى كمية الصنف المستلم وتم ارسالها لادارة الفرع الرئيسي للمراجعة", MsgBoxStyle.Critical, "Error")
            Me.Close()

        Else


            auto()

            con = New SqlConnection(cs)
            con.Open()
            Dim ctxXx As String = "select barcode from Dish where DishName=@d1"
            cmd = New SqlCommand(ctxXx)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Label3.Text)
            rdr = cmd.ExecuteReader()
            If (rdr.Read()) Then
                barc.Text = rdr.GetString(0)
            End If
            con = New SqlConnection(cs)
                con.Open()
                Dim ctxX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                cmd = New SqlCommand(ctxX)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", Label3.Text)
                rdr = cmd.ExecuteReader()
                If (rdr.Read()) Then
                    con = New SqlConnection(cs)
                    con.Open()
                Dim cb32 As String = "Update Temp_Stock_store set Qty=Qty + " & Val(TextBox1.Text) & " where barcode=@d1"
                cmd = New SqlCommand(cb32)
                    cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", barc.Text)
                cmd.ExecuteReader()
                    con.Close()


                Else
                    con = New SqlConnection(cs)
                    con.Open()
                Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty,barcode) values (@d1,@d2,@d3)"
                cmd = New SqlCommand(cb3)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", Label3.Text)
                cmd.Parameters.AddWithValue("@d2", Val(TextBox1.Text))
                cmd.Parameters.AddWithValue("@d3", barc.Text)

                cmd.ExecuteReader()
                    con.Close()
                End If





                con = New SqlConnection(cs)
                con.Open()
                Dim cb As String = "insert into Stock_Store(ST_ID,Date,Remarks) VALUES (@d1,@d2,@d3)"
                cmd = New SqlCommand(cb)
                cmd.Parameters.AddWithValue("@d1", Val(stid.Text))
                cmd.Parameters.AddWithValue("@d2", dtpDate.Value.Date)
                cmd.Parameters.AddWithValue("@d3", "")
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

                cmd.Parameters.AddWithValue("@d1", Label3.Text)
                cmd.Parameters.AddWithValue("@d2", Val(TextBox1.Text))
                cmd.ExecuteNonQuery()
                cmd.Parameters.Clear()


            con.Close()


            con = New SqlConnection(cs)
            con.Open()
            Dim cb11 As String = "insert into Purchase_Join(PurchaseID,ProductID,Warehouse,Qty,Price,TotalAmount,HasExpiryDate,ExpiryDate) VALUES (" & Label2.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
            cmd = New SqlCommand(cb11)
            cmd.Connection = con
            ' Prepare command for repeated execution
            cmd.Prepare()
            ' Data to be inserted

            cmd.Parameters.AddWithValue("@d1", Label12.Text)
            cmd.Parameters.AddWithValue("@d2", Label7.Text)
            cmd.Parameters.AddWithValue("@d3", Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d4", Val(Label5.Text))
            cmd.Parameters.AddWithValue("@d5", Val(Label5.Text) * Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d6", "No")
            cmd.Parameters.AddWithValue("@d7", "")
            cmd.ExecuteNonQuery()
            cmd.Parameters.Clear()


            con.Close()







            LogFunc(frmLogin.UserID.Text, "added the new Item Stock having Stock ID '" & stid.Text & "'")



            recive_items.Label2.Text = Val(TextBox1.Text) * Val(Label5.Text)



            stoke(Label3.Text, "وارد تحويل منتجات من الفرع الرئيسي", TextBox1.Text)



            con = New SqlConnection(cs)
            con.Open()
            Dim cb222 As String = "Update transfare_Join set checked='Yes',done='Yes',diff=@d1,recived_qty=@d2 where SP_ID=@d3 "
            cmd = New SqlCommand(cb222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Val(Label14.Text))
            cmd.Parameters.AddWithValue("@d2", Val(TextBox1.Text))
            cmd.Parameters.AddWithValue("@d3", Label16.Text)

            cmd.ExecuteReader()
            con.Close()


            MsgBox("تم الاستلام بنجاح ", MsgBoxStyle.Information, "Done")
            Me.Close()




        End If





    End Sub
    Sub auto()
        Try
            stid.Text = GenerateID1()


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
    Private Function GenerateID1() As String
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
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        calc()
    End Sub
End Class