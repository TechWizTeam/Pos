Imports System.Data.SqlClient

Public Class payment_search

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked = True Then
            Try


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()


                Dim table As New DataTable()
                Dim command As New SqlCommand("SELECT pay2.bill_id, Member.Name, Member.ContactNo, pay2.payed_count,pay2.date FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where pay2.date between '" & DateTimePicker1.Value.Date & "' and '" & DateTimePicker2.Value.Date & "'   and Member.Name like N'%" & TextBox1.Text & "%'and payed= 'No'", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "رقم الفاتورة"



                    .Columns(1).HeaderCell.Value = "اسم العميل"

                    .Columns(2).HeaderCell.Value = "رقم الهاتف"
                    .Columns(3).HeaderCell.Value = "قيمة القسط"
                    .Columns(4).HeaderCell.Value = "التاريخ"




                End With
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
                Dim command As New SqlCommand("SELECT pay2.bill_id, Member.Name, Member.ContactNo, pay2.payed_count,pay2.date FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where Member.Name like N'%" & TextBox1.Text & "%'and payed= 'No'", con)


                Dim adapter As New SqlDataAdapter(command)

                adapter.Fill(table)

                dgw.DataSource = table

                With dgw
                    .RowHeadersVisible = True
                    .Columns(0).HeaderCell.Value = "رقم الفاتورة"



                    .Columns(1).HeaderCell.Value = "اسم العميل"

                    .Columns(2).HeaderCell.Value = "رقم الهاتف"
                    .Columns(3).HeaderCell.Value = "قيمة القسط"
                    .Columns(4).HeaderCell.Value = "التاريخ"




                End With
            Catch ex As Exception

            End Try

        End If
    End Sub

    Sub GetData()
        Try
            DateTimePicker1.Value = DateAndTime.Today
            DateTimePicker2.Value = DateAndTime.Today

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT pay2.bill_id, Member.Name, Member.ContactNo, pay2.payed_count,pay2.date FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where pay2.date between '" & DateTimePicker1.Value.Date & "' and '" & DateTimePicker2.Value.Date & "'and payed= 'No'", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            dgw.DataSource = table

            With dgw
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "رقم الفاتورة"



                .Columns(1).HeaderCell.Value = "اسم العميل"

                .Columns(2).HeaderCell.Value = "رقم الهاتف"
                .Columns(3).HeaderCell.Value = "قيمة القسط"
                .Columns(4).HeaderCell.Value = "التاريخ"




            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT pay2.bill_id, Member.Name, Member.ContactNo, pay2.payed_count,pay2.date FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where pay2.date between '" & DateTimePicker1.Value.Date & "' and '" & DateTimePicker2.Value.Date & "'and payed= 'No'", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            dgw.DataSource = table

            With dgw
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "رقم الفاتورة"



                .Columns(1).HeaderCell.Value = "اسم العميل"

                .Columns(2).HeaderCell.Value = "رقم الهاتف"
                .Columns(3).HeaderCell.Value = "قيمة القسط"
                .Columns(4).HeaderCell.Value = "التاريخ"




            End With
        Catch ex As Exception

        End Try

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs)


    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Private Sub btnExportExcel_Click_1(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ExportExcel(dgw)

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class