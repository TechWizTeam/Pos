Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports MetroSet_UI
Public Class reportsvb

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        If ChItem.Checked = True Then

            If RdTotal.Checked = True Then
                TootalRptWithItem()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithItem()

            End If

        ElseIf ChCat.Checked = True Then

            If RdTotal.Checked = True Then
                TootalRptWithCat()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithCat()

            End If

        Else
            If RdTotal.Checked = True Then
                TootalRptWithItem()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithItem()

            End If
        End If
    End Sub

    Private Sub DatailsRptWithCat()
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then

                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                Me.Cursor = Cursors.WaitCursor
                Me.Timer1.Enabled = True
                Dim rptRestaurantPOSTA As RptSalesDatailsreport_ = New RptSalesDatailsreport_()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim dtable, dtable1, dtable2 As DataTable
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_OrderedProductBillTA.billid, RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Category, avg(RestaurantPOS_OrderedProductBillTA.Rate) as Rate, sum(RestaurantPOS_OrderedProductBillTA.Quantity) as Quantity, sum(RestaurantPOS_OrderedProductBillTA.TotalAmount) as TotalAmount FROM    RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID=RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.Category like N'%" & Category.Text & "%' group by Dish,billid,RestaurantPOS_OrderedProductBillTA.Category  ORDER BY RestaurantPOS_OrderedProductBillTA.Dish "
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)

                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
                sqlDataAdapter.Fill(dataSet, "Dish")

                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSTA.SetDataSource(dataSet)
                dtable = New DataTable()
                sqlDataAdapter.Fill(dtable)

                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSTA
                frmReport.ShowDialog()
                rptRestaurantPOSTA.Close()
                rptRestaurantPOSTA.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    Private Sub DatailsRptWithItem()
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then

                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                Me.Cursor = Cursors.WaitCursor
                Me.Timer1.Enabled = True
                Dim rptRestaurantPOSTA As RptSalesDatailsreport_ = New RptSalesDatailsreport_()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim dtable, dtable1, dtable2 As DataTable
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_OrderedProductBillTA.billid, RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Category, avg(RestaurantPOS_OrderedProductBillTA.Rate) as Rate, sum(RestaurantPOS_OrderedProductBillTA.Quantity) as Quantity, sum(RestaurantPOS_OrderedProductBillTA.TotalAmount) as TotalAmount FROM    RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID=RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.Dish like N'%" & ItemName.Text & "%' group by Dish,billid,RestaurantPOS_OrderedProductBillTA.Category  ORDER BY RestaurantPOS_OrderedProductBillTA.Dish "
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)

                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
                sqlDataAdapter.Fill(dataSet, "Dish")

                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSTA.SetDataSource(dataSet)
                dtable = New DataTable()
                sqlDataAdapter.Fill(dtable)

                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSTA
                frmReport.ShowDialog()
                rptRestaurantPOSTA.Close()
                rptRestaurantPOSTA.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub




    Private Sub TootalRptWithCat()
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then

                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                Me.Cursor = Cursors.WaitCursor
                Me.Timer1.Enabled = True
                Dim rptRestaurantPOSTA As sumreport = New sumreport()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim dtable, dtable1, dtable2 As DataTable
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT  RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Category, avg(RestaurantPOS_OrderedProductBillTA.Rate) as Rate, sum(RestaurantPOS_OrderedProductBillTA.Quantity) as Quantity, sum(RestaurantPOS_OrderedProductBillTA.TotalAmount) as TotalAmount FROM    RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID=RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.Category like N'%" & Category.Text & "%' group by Dish,RestaurantPOS_OrderedProductBillTA.Category  ORDER BY RestaurantPOS_OrderedProductBillTA.Dish "
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)

                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
                sqlDataAdapter.Fill(dataSet, "Dish")

                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSTA.SetDataSource(dataSet)
                dtable = New DataTable()
                sqlDataAdapter.Fill(dtable)

                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSTA
                frmReport.ShowDialog()
                rptRestaurantPOSTA.Close()
                rptRestaurantPOSTA.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub TootalRptWithItem()
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then

                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                Me.Cursor = Cursors.WaitCursor
                Me.Timer1.Enabled = True
                Dim rptRestaurantPOSTA As sumreport = New sumreport()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim dtable, dtable1, dtable2 As DataTable
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT  RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Category, avg(RestaurantPOS_OrderedProductBillTA.Rate) as Rate, sum(RestaurantPOS_OrderedProductBillTA.Quantity) as Quantity, sum(RestaurantPOS_OrderedProductBillTA.TotalAmount) as TotalAmount FROM    RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID=RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.Dish like N'%" & ItemName.Text & "%' group by Dish,RestaurantPOS_OrderedProductBillTA.Category  ORDER BY RestaurantPOS_OrderedProductBillTA.Dish "
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)

                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
                sqlDataAdapter.Fill(dataSet, "Dish")

                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSTA.SetDataSource(dataSet)
                dtable = New DataTable()
                sqlDataAdapter.Fill(dtable)

                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSTA
                frmReport.ShowDialog()
                rptRestaurantPOSTA.Close()
                rptRestaurantPOSTA.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Sub filldata()


        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Category) FROM Dish", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            Category.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                Category.Items.Add(drow(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct DishName FROM Dish order by 1", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            ItemName.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                ItemName.Items.Add(drow(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs)

    End Sub


    Private a As Decimal


    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Timer1_Tick_1(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        frmRPOSReport.Show()
    End Sub

    Private Sub reportsvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        filldata()
    End Sub



    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles ChCat.CheckedChanged
        If ChCat.Checked = True Then
            Category.Enabled = True
            ChItem.Checked = False
        ElseIf ChCat.Checked = False Then
            Category.Enabled = False
            Category.Text = ""
        End If
    End Sub


    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles Barcode.KeyDown

        If e.KeyCode = Keys.Enter Then


            Try
                ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                ModClasses.con2.Open()
                ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                ModClasses.cmd2.CommandText = "SELECT DishName FROM Dish where barcode=@d1 "
                ModClasses.cmd2.Parameters.AddWithValue("@d1", Barcode.Text)
                ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                Dim flag22 As Boolean = ModClasses.rdr2.Read()
                If flag22 Then
                    Me.ItemName.SelectedItem = rdr2.GetValue(0)
                Else
                    MsgBox("المنتج غير مسجل من قبل برجاء البحث عن منتج اخر")
                    Exit Sub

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

    Private Sub cmbProductName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ItemName.SelectedIndexChanged

        Try
            ModClasses.con2 = New SqlConnection(ConnectionString.cs)
            ModClasses.con2.Open()
            ModClasses.cmd2 = ModClasses.con2.CreateCommand()
            ModClasses.cmd2.CommandText = "SELECT barcode FROM Dish where DishName=@d1 "
            ModClasses.cmd2.Parameters.AddWithValue("@d1", ItemName.Text)
            ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
            Dim flag22 As Boolean = ModClasses.rdr2.Read()
            If flag22 Then
                Me.Barcode.Text = rdr2.GetValue(0)
            Else
                MsgBox("المنتج غير مسجل من قبل برجاء البحث عن منتج اخر")
                Exit Sub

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


    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ChItem.CheckedChanged
        If ChItem.Checked = True Then
            Barcode.Enabled = True
            ItemName.Enabled = True
            ChCat.Checked = False
        ElseIf ChItem.Checked = False Then
            ItemName.Enabled = False
            Barcode.Enabled = False
            ItemName.Text = ""
            Barcode.Text = ""
        End If
    End Sub

    Private Sub dtpDateFrom_ValueChanged(sender As Object, e As EventArgs) Handles dtpDateFrom.ValueChanged

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If ChItem.Checked = True Then

            If RdTotal.Checked = True Then
                TootalRptWithItem()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithItem()

            End If

        ElseIf ChCat.Checked = True Then

            If RdTotal.Checked = True Then
                TootalRptWithCat()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithCat()

            End If

        Else
            If RdTotal.Checked = True Then
                TootalRptWithItem()
            ElseIf RdDat.Checked = True Then
                DatailsRptWithItem()

            End If
        End If

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub RdTotal_CheckedChanged(sender As Object) Handles RdTotal.CheckedChanged

    End Sub

    Private Sub RdDat_CheckedChanged(sender As Object) Handles RdDat.CheckedChanged

    End Sub
End Class