Imports System.Data.SqlClient

Public Class search

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked = True Then
            Try


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()


                Dim table As New DataTable()
                Dim command As New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate,RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 , RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_BillingInfoTA.TADiscountPer, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_OrderedProductBillTA.Quantity*(RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 ), RestaurantPOS_BillingInfoTA.BillDate,RestaurantPOS_OrderedProductBillTA.OP_ID FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id WHERE (((RestaurantPOS_OrderedProductBillTA.Dish) like N'%" & TextBox1.Text & "%' ))  and RestaurantPOS_BillingInfoTA.BillDate >=   '" & DateTimePicker1.Value.[Date] & "' and RestaurantPOS_BillingInfoTA.BillDate < '" & DateTimePicker2.Value.[Date] & "'  ", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "اسم المنتج"



                    .Columns(1).HeaderCell.Value = "السعر قبل الخصم"
                    .Columns(2).HeaderCell.Value = "السعر بعد الخصم"




                    .Columns(3).HeaderCell.Value = "الكمية"

                    .Columns(4).HeaderCell.Value = "نسبة الخصم"


                    .Columns(5).HeaderCell.Value = "الاجمالى قبل الخصم"

                    .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                    .Columns(7).HeaderCell.Value = "التاريخ"
                    .Columns(8).Visible = False

                End With
                sum()
            Catch ex As Exception

            End Try


        ElseIf RadioButton2.Checked = True Then


            Try


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()


                Dim table As New DataTable()
                Dim command As New SqlCommand("SELECT ReverseData.Dish, ReverseData.Rate, ReverseData.Quantity, ReverseData.subtotal, RestaurantPOS_BillingInfoTA.TADiscountPer, ReverseData.Rate-(ReverseData.Rate*RestaurantPOS_BillingInfoTA.TADiscountPer/100) AS Expr6, ReverseData.TotalAmount,ReverseData.date,ReverseData.time FROM ReverseData INNER JOIN RestaurantPOS_BillingInfoTA ON ReverseData.BillID = RestaurantPOS_BillingInfoTA.Id WHERE (((ReverseData.Dish) like N'%" & TextBox1.Text & "%' ))  and ReverseData.date between   '" & DateTimePicker1.Value.ToString("dd/MM/yyyy") & "' and '" & DateTimePicker2.Value.ToString("dd/MM/yyyy") & "'  ", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "اسم المنتج"



                    .Columns(1).HeaderCell.Value = "السعر قبل الخصم"

                    .Columns(2).HeaderCell.Value = "الكمية"
                    .Columns(3).HeaderCell.Value = "الاجمالى قبل الخصم"






                    .Columns(4).HeaderCell.Value = "نسبة الخصم"


                    .Columns(5).HeaderCell.Value = "السعر بعد الخصم"

                    .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                    .Columns(7).HeaderCell.Value = "التاريخ"
                    .Columns(8).HeaderCell.Value = "الوقت"

                End With
                sum()
            Catch ex As Exception

            End Try



        End If
    End Sub


    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If RadioButton1.Checked = True Then
            Try


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()


                Dim table As New DataTable()
                Dim command As New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate,RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 , RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_BillingInfoTA.TADiscountPer, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_OrderedProductBillTA.Quantity*(RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 ), RestaurantPOS_BillingInfoTA.BillDate,RestaurantPOS_OrderedProductBillTA.OP_ID FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id WHERE (((RestaurantPOS_OrderedProductBillTA.Dish) like N'%" & TextBox1.Text & "%' )) ", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "اسم المنتج"



                    .Columns(1).HeaderCell.Value = "السعر قبل الخصم"
                    .Columns(2).HeaderCell.Value = "السعر بعد الخصم"




                    .Columns(3).HeaderCell.Value = "الكمية"

                    .Columns(4).HeaderCell.Value = "نسبة الخصم"


                    .Columns(5).HeaderCell.Value = "الاجمالى قبل الخصم"

                    .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                    .Columns(7).HeaderCell.Value = "التاريخ"
                    .Columns(8).Visible = False

                End With
                sum()
            Catch ex As Exception

            End Try


        ElseIf RadioButton2.Checked = True Then


            Try


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()


                Dim table As New DataTable()
                Dim command As New SqlCommand("SELECT ReverseData.Dish, ReverseData.Rate, ReverseData.Quantity, ReverseData.subtotal, RestaurantPOS_BillingInfoTA.TADiscountPer, ReverseData.Rate-(ReverseData.Rate*RestaurantPOS_BillingInfoTA.TADiscountPer/100) AS Expr6, ReverseData.TotalAmount,ReverseData.date,ReverseData.time FROM ReverseData INNER JOIN RestaurantPOS_BillingInfoTA ON ReverseData.BillID = RestaurantPOS_BillingInfoTA.Id WHERE (((ReverseData.Dish) like N'%" & TextBox1.Text & "%' ))   ", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "اسم المنتج"



                    .Columns(1).HeaderCell.Value = "السعر قبل الخصم"

                    .Columns(2).HeaderCell.Value = "الكمية"
                    .Columns(3).HeaderCell.Value = "الاجمالى قبل الخصم"






                    .Columns(4).HeaderCell.Value = "نسبة الخصم"


                    .Columns(5).HeaderCell.Value = "السعر بعد الخصم"

                    .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                    .Columns(7).HeaderCell.Value = "التاريخ"
                    .Columns(8).HeaderCell.Value = "الوقت"

                End With
                sum()
            Catch ex As Exception

            End Try




        End If
    End Sub

    Private Sub search_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate,RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 , RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_BillingInfoTA.TADiscountPer, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_OrderedProductBillTA.Quantity*(RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 ), RestaurantPOS_BillingInfoTA.BillDate,RestaurantPOS_OrderedProductBillTA.OP_ID FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id ", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            dgw.DataSource = table

            With dgw
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "اسم المنتج"
                .Columns(1).HeaderCell.Value = "السعر قبل الخصم"
                .Columns(2).HeaderCell.Value = "السعر بعد الخصم"




                .Columns(3).HeaderCell.Value = "الكمية"

                .Columns(4).HeaderCell.Value = "نسبة الخصم"


                .Columns(5).HeaderCell.Value = "الاجمالى قبل الخصم"

                .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                .Columns(7).HeaderCell.Value = "التاريخ"
                .Columns(8).Visible = False

            End With
            sum()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate,RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 , RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_BillingInfoTA.TADiscountPer, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_OrderedProductBillTA.Quantity*(RestaurantPOS_OrderedProductBillTA.Rate -(RestaurantPOS_OrderedProductBillTA.Rate * RestaurantPOS_BillingInfoTA.TADiscountPer) /100 ), RestaurantPOS_BillingInfoTA.BillDate,RestaurantPOS_OrderedProductBillTA.OP_ID FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id ", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            dgw.DataSource = table

            With dgw
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "اسم المنتج"
                .Columns(1).HeaderCell.Value = "السعر قبل الخصم"
                .Columns(2).HeaderCell.Value = "السعر بعد الخصم"




                .Columns(3).HeaderCell.Value = "الكمية"

                .Columns(4).HeaderCell.Value = "نسبة الخصم"


                .Columns(5).HeaderCell.Value = "الاجمالى قبل الخصم"

                .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                .Columns(7).HeaderCell.Value = "التاريخ"
                .Columns(8).Visible = False

            End With
            sum()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged

        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT ReverseData.Dish, ReverseData.Rate, ReverseData.Quantity, ReverseData.subtotal, RestaurantPOS_BillingInfoTA.TADiscountPer, ReverseData.Rate-(ReverseData.Rate*RestaurantPOS_BillingInfoTA.TADiscountPer/100) AS Expr6, ReverseData.TotalAmount,ReverseData.date,ReverseData.time FROM ReverseData INNER JOIN RestaurantPOS_BillingInfoTA ON ReverseData.BillID = RestaurantPOS_BillingInfoTA.Id   ", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            dgw.DataSource = table

            With dgw
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "اسم المنتج"



                .Columns(1).HeaderCell.Value = "السعر قبل الخصم"

                .Columns(2).HeaderCell.Value = "الكمية"
                .Columns(3).HeaderCell.Value = "الاجمالى قبل الخصم"






                .Columns(4).HeaderCell.Value = "نسبة الخصم"


                .Columns(5).HeaderCell.Value = "السعر بعد الخصم"

                .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                .Columns(7).HeaderCell.Value = "التاريخ"
                .Columns(8).HeaderCell.Value = "الوقت"

            End With
            sum()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub
    Sub sum()
        Label5.Text = 0
        Label6.Text = 0
        Label7.Text = 0
        Label8.Text = 0
        Label9.Text = 0
        Label10.Text = 0
        For Each row As DataGridViewRow In dgw.Rows


            Label5.Text = Val(Label5.Text) + Val(row.Cells(1).Value)
            Label6.Text = Val(Label6.Text) + Val(row.Cells(2).Value)
            Label7.Text = Val(Label7.Text) + Val(row.Cells(3).Value)
            Label8.Text = Val(Label8.Text) + Val(row.Cells(4).Value)
            Label9.Text = Val(Label9.Text) + Val(row.Cells(5).Value)
            Label10.Text = Val(Label10.Text) + Val(row.Cells(6).Value)
        Next
    End Sub
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub btnExportExcel_Click_1(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ExportExcel(dgw)

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub
End Class