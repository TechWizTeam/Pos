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
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Public Class frmRPOSReport
    Public Sub Reset()
        Me.dtpDateFrom.Value = DateAndTime.Today
        Me.dtpDateTo.Value = DateAndTime.Today
    End Sub

    ' Token: 0x06002E0E RID: 11790 RVA: 0x001F7810 File Offset: 0x001F5A10
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x06002E0F RID: 11791 RVA: 0x001F781C File Offset: 0x001F5A1C
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs)
        Try
            Me.Cursor = Cursors.WaitCursor
            Me.Timer1.Enabled = True
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoKOT where BillDate >=@d1 and BillDate < @d2 union select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2 union select Operator from RestaurantPOS_BillingInfoHD where BillDate >=@d1 and BillDate < @d2 Union select Operator from RestaurantPOS_BillingInfoEB where BillDate >=@d1 and BillDate < @d2"
            Dim sqlCommand As SqlCommand = New SqlCommand(cmdText)
            sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            sqlCommand.Connection = ModClasses.con
            ModClasses.rdr = sqlCommand.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT * from Hotel", ModClasses.con)
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                Dim sqlCommand3 As SqlCommand = New SqlCommand("SELECT Operator,Sum(GrandTotal) as [GrandTotal] from(Select Operator,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoKOT where BillDate >=@d1 and BillDate < @d2  Union all Select Operator,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2 Union all Select Operator,GrandTotal as [GrandTotal] from RestaurantPOS_BillingInfoHD where BillDate >=@d1 and BillDate < @d2 Union all Select Operator,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoEB where BillDate >=@d1 and BillDate < @d2)G  group by Operator order by 1", ModClasses.con)
                sqlCommand3.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand3.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand3)
                Dim sqlCommand4 As SqlCommand = New SqlCommand("SELECT Category,Sum(TotalAmount) as Total from (Select category,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillKOT, RestaurantPOS_BillingInfoKOT where RestaurantPOS_BillingInfoKOT.ID=RestaurantPOS_OrderedProductBillKOT.BillID and BillDate >=@d3 and BillDate < @d4 UNION ALL Select category,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillTA, RestaurantPOS_BillingInfoTA where RestaurantPOS_BillingInfoTA.ID=RestaurantPOS_OrderedProductBillTA.BillID and BillDate >=@d3 and BillDate < @d4 UNION ALL Select category,(TotalAmount) as [TotalAmount] from RestaurantPOS_OrderedProductBillHD, RestaurantPOS_BillingInfoHD where RestaurantPOS_BillingInfoHD.ID=RestaurantPOS_OrderedProductBillHD.BillID and BillDate >=@d3 and BillDate < @d4 Union all Select category,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillEB, RestaurantPOS_BillingInfoEB where RestaurantPOS_BillingInfoEB.ID=RestaurantPOS_OrderedProductBillEB.BillID and BillDate >=@d3 and BillDate < @d4)C group by Category order by 1", ModClasses.con)
                sqlCommand4.Parameters.Add("@d3", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand4.Parameters.Add("@d4", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                Dim sqlDataAdapter3 As SqlDataAdapter = New SqlDataAdapter(sqlCommand4)
                Dim sqlCommand5 As SqlCommand = New SqlCommand("SELECT Category,Sum(Quantity) as TotalQuantity from (Select category,Quantity from RestaurantPOS_OrderedProductBillKOT, RestaurantPOS_BillingInfoKOT where RestaurantPOS_BillingInfoKOT.ID=RestaurantPOS_OrderedProductBillKOT.BillID and BillDate >=@d5 and BillDate < @d6 UNION ALL Select category,Quantity from RestaurantPOS_OrderedProductBillTA, RestaurantPOS_BillingInfoTA where RestaurantPOS_BillingInfoTA.ID=RestaurantPOS_OrderedProductBillTA.BillID and BillDate >=@d5 and BillDate < @d6 UNION ALL Select category,Quantity from RestaurantPOS_OrderedProductBillHD, RestaurantPOS_BillingInfoHD where RestaurantPOS_BillingInfoHD.ID=RestaurantPOS_OrderedProductBillHD.BillID and BillDate >=@d5 and BillDate < @d6 Union all Select category,Quantity from RestaurantPOS_OrderedProductBillEB, RestaurantPOS_BillingInfoEB where RestaurantPOS_BillingInfoEB.ID=RestaurantPOS_OrderedProductBillEB.BillID and BillDate >=@d5 and BillDate < @d6)C group by Category order by 1", ModClasses.con)
                sqlCommand5.Parameters.Add("@d5", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand5.Parameters.Add("@d6", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                Dim sqlDataAdapter4 As SqlDataAdapter = New SqlDataAdapter(sqlCommand5)
                Dim sqlCommand6 As SqlCommand = New SqlCommand("SELECT Dish,Sum(Quantity) as [Quantity],Sum(TotalAmount) as [Amount] from (Select Dish,Quantity,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillKOT,RestaurantPOS_BillingInfoKOT where BillDate >=@d7 and BillDate < @d8 and RestaurantPOS_BillingInfoKOT.ID=RestaurantPOS_OrderedProductBillKOT.BillID Union All Select Dish,Quantity,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillTA,RestaurantPOS_BillingInfoTA where BillDate >=@d7 and BillDate < @d8 and RestaurantPOS_BillingInfoTA.ID=RestaurantPOS_OrderedProductBillTA.BillID Union All Select Dish,Quantity,TotalAmount as [TotalAmount] from RestaurantPOS_OrderedProductBillHD,RestaurantPOS_BillingInfoHD where BillDate >=@d7 and BillDate < @d8 and RestaurantPOS_BillingInfoHD.ID=RestaurantPOS_OrderedProductBillHD.BillID Union all Select Dish,Quantity,(TotalAmount*ExchangeRate) as [TotalAmount] from RestaurantPOS_OrderedProductBillEB,RestaurantPOS_BillingInfoEB where BillDate >=@d7 and BillDate < @d8 and RestaurantPOS_BillingInfoEB.ID=RestaurantPOS_OrderedProductBillEB.BillID)G  group by Dish order by 1", ModClasses.con)
                sqlCommand6.Parameters.Add("@d7", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand6.Parameters.Add("@d8", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                Dim sqlDataAdapter5 As SqlDataAdapter = New SqlDataAdapter(sqlCommand6)
                Dim sqlCommand7 As SqlCommand = New SqlCommand("SELECT PaymentMode,Sum(GrandTotal) as [GrandTotal] from (Select PaymentMode,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoKOT where BillDate >=@d11 and BillDate < @d12 Union All Select  PaymentMode,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoTA where BillDate >=@d11 and BillDate < @d12 Union All Select  PaymentMode,GrandTotal as [GrandTotal] from RestaurantPOS_BillingInfoHD where BillDate >=@d11 and BillDate < @d12 Union all Select PaymentMode,(GrandTotal*ExchangeRate) as [GrandTotal] from RestaurantPOS_BillingInfoEB where BillDate >=@d11 and BillDate < @d12)G  group by PaymentMode order by 1", ModClasses.con)
                sqlCommand7.Parameters.Add("@d11", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand7.Parameters.Add("@d12", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                Dim sqlDataAdapter6 As SqlDataAdapter = New SqlDataAdapter(sqlCommand7)
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(HomeDeliveryCharges),0) from RestaurantPOS_BillingInfoHD where BillDate >=@d9 and BillDate < @d10"
                sqlCommand2 = New SqlCommand(cmdText2)
                sqlCommand2.Parameters.Add("@d9", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand2.Parameters.Add("@d10", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.Connection = ModClasses.con
                ModClasses.rdr = sqlCommand2.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End If
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText3 As String = "select IsNull(Sum(ParcelCharges*ExchangeRate),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d11 and BillDate < @d12"
                sqlCommand2 = New SqlCommand(cmdText3)
                sqlCommand2.Parameters.Add("@d11", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand2.Parameters.Add("@d12", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.Connection = ModClasses.con
                ModClasses.rdr = sqlCommand2.ExecuteReader()
                Dim flag4 As Boolean = ModClasses.rdr.Read()
                If flag4 Then
                    Me.b = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End If
                ModClasses.con.Close()
                Dim dataTable As DataTable = New DataTable()
                Dim dataTable2 As DataTable = New DataTable()
                Dim dataTable3 As DataTable = New DataTable()
                Dim dataTable4 As DataTable = New DataTable()
                Dim dataTable5 As DataTable = New DataTable()
                Dim dataTable6 As DataTable = New DataTable()
                sqlDataAdapter.Fill(dataTable)
                sqlDataAdapter2.Fill(dataTable2)
                sqlDataAdapter3.Fill(dataTable3)
                sqlDataAdapter4.Fill(dataTable4)
                sqlDataAdapter5.Fill(dataTable5)
                sqlDataAdapter6.Fill(dataTable6)
                Dim dataSet As DataSet = New DataSet()
                dataSet.Tables.Add(dataTable)
                dataSet.Tables.Add(dataTable2)
                dataSet.Tables.Add(dataTable3)
                dataSet.Tables.Add(dataTable4)
                dataSet.Tables.Add(dataTable5)
                dataSet.Tables.Add(dataTable6)
                dataSet.WriteXmlSchema("RPOSNew.xml")
                Dim rptRPOS As rptRPOS = New rptRPOS()
                rptRPOS.Subreports(0).SetDataSource(dataSet)
                rptRPOS.Subreports(1).SetDataSource(dataSet)
                rptRPOS.Subreports(2).SetDataSource(dataSet)
                rptRPOS.Subreports(3).SetDataSource(dataSet)
                rptRPOS.Subreports(4).SetDataSource(dataSet)
                rptRPOS.SetDataSource(dataSet)
                rptRPOS.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                rptRPOS.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                rptRPOS.SetParameterValue("p3", Me.a)
                rptRPOS.SetParameterValue("p4", Me.b)
                rptRPOS.SetParameterValue("p5", Me.a)
                rptRPOS.SetParameterValue("p6", Me.b)
                frmRPOSReport_CRViewer.CrystalReportViewer1.ReportSource = rptRPOS
                frmRPOSReport_CRViewer.dtpDateFrom.Value = Me.dtpDateFrom.Value
                frmRPOSReport_CRViewer.dtpDateTo.Value = Me.dtpDateTo.Value
                frmRPOSReport_CRViewer.txtEmailID.Text = ""
                frmRPOSReport_CRViewer.ShowDialog()
                rptRPOS.Close()
                rptRPOS.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002E10 RID: 11792 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x06002E11 RID: 11793 RVA: 0x001F8138 File Offset: 0x001F6338
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub

    ' Token: 0x06002E12 RID: 11794 RVA: 0x001F8154 File Offset: 0x001F6354
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoKOT where BillDate >=@d1 and BillDate < @d2"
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
                Dim rptRestaurantPOS As rptRestaurantPOS = New rptRestaurantPOS()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_BillingInfoKOT.Id,PaymentMode,Operator,CurrencyCode, RestaurantPOS_BillingInfoKOT.BillNo, RestaurantPOS_BillingInfoKOT.BillDate, RestaurantPOS_BillingInfoKOT.GrandTotal, RestaurantPOS_BillingInfoKOT.Cash, RestaurantPOS_BillingInfoKOT.Change,RestaurantPOS_OrderedProductBillKOT.OP_ID, RestaurantPOS_OrderedProductBillKOT.BillID, RestaurantPOS_OrderedProductBillKOT.Dish,RestaurantPOS_OrderedProductBillKOT.Rate, RestaurantPOS_OrderedProductBillKOT.Quantity,SCPer,SCAmount, RestaurantPOS_OrderedProductBillKOT.Amount,RestaurantPOS_OrderedProductBillKOT.VATPer, RestaurantPOS_OrderedProductBillKOT.VATAmount, RestaurantPOS_OrderedProductBillKOT.STPer, RestaurantPOS_OrderedProductBillKOT.STAmount,RestaurantPOS_OrderedProductBillKOT.DiscountPer, RestaurantPOS_OrderedProductBillKOT.DiscountAmount, RestaurantPOS_OrderedProductBillKOT.TotalAmount, RestaurantPOS_OrderedProductBillKOT.TableNo FROM RestaurantPOS_BillingInfoKOT INNER JOIN RestaurantPOS_OrderedProductBillKOT ON RestaurantPOS_BillingInfoKOT.Id = RestaurantPOS_OrderedProductBillKOT.BillID where BillDate >=@d1 and BillDate < @d2 order by BillDate"
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoKOT")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillKOT")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoKOT where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOS.SetDataSource(dataSet)
                rptRestaurantPOS.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                rptRestaurantPOS.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                rptRestaurantPOS.SetParameterValue("p3", Me.a)
                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOS
                frmReport.ShowDialog()
                rptRestaurantPOS.Close()
                rptRestaurantPOS.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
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
                Dim rptRestaurantPOSTA As rptRestaurantPOSTA = New rptRestaurantPOSTA()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection

                ' sqlCommand.CommandText = "Select Restaurant_BillingInfoKOT.BillNo, Restaurant_BillingInfoKOT.BillDate, Restaurant_OrderedProductBillKOT.OP_ID, Restaurant_OrderedProductBillKOT.Dish, Restaurant_OrderedProductBillKOT.Rate, Restaurant_OrderedProductBillKOT.Quantity, Restaurant_OrderedProductBillKOT.TotalAmount, Restaurant_BillingInfoKOT.Operator, Restaurant_BillingInfoKOT.CurrencyCode, Restaurant_OrderedProductBillKOT.Amount FROM   RestaurantPOS_OrderedProductBillTA Restaurant_OrderedProductBillKOT INNER JOIN RestaurantPOS_BillingInfoTA Restaurant_BillingInfoKOT ON Restaurant_OrderedProductBillKOT.BillID=Restaurant_BillingInfoKOT.Id where BillDate >=@d1 and BillDate < @d2  ORDER BY Restaurant_BillingInfoKOT.BillNo, Restaurant_OrderedProductBillKOT.OP_ID"
                sqlCommand.CommandText = "SELECT RestaurantPOS_BillingInfoTA.Id,Operator,SCPer,SCAmount,PaymentMode,ParcelCharges,SubTotal,CurrencyCode, RestaurantPOS_BillingInfoTA.BillNo, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.GrandTotal, RestaurantPOS_BillingInfoTA.Cash, RestaurantPOS_BillingInfoTA.Change,RestaurantPOS_OrderedProductBillTA.OP_ID, RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount,RestaurantPOS_OrderedProductBillTA.VATPer, RestaurantPOS_OrderedProductBillTA.VATAmount, RestaurantPOS_OrderedProductBillTA.STPer, RestaurantPOS_OrderedProductBillTA.STAmount,RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount, RestaurantPOS_OrderedProductBillTA.TotalAmount FROM RestaurantPOS_BillingInfoTA INNER JOIN RestaurantPOS_OrderedProductBillTA ON RestaurantPOS_BillingInfoTA.Id = RestaurantPOS_OrderedProductBillTA.BillID where BillDate >=@d1 and BillDate < @d2 order by RestaurantPOS_BillingInfoTA.Id"
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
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
                rptRestaurantPOSTA.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                rptRestaurantPOSTA.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                rptRestaurantPOSTA.SetParameterValue("p3", Me.a)


                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSTA
                frmReport.ShowDialog()
                rptRestaurantPOSTA.Close()
                rptRestaurantPOSTA.Dispose()

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoHD where BillDate >=@d1 and BillDate < @d2"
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
                Dim rptRestaurantPOSHD As rptRestaurantPOSHD = New rptRestaurantPOSHD()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_BillingInfoHD.Id, RestaurantPOS_BillingInfoHD.BillNo,SCPer,SCAmount, RestaurantPOS_BillingInfoHD.BillDate, RestaurantPOS_BillingInfoHD.Operator, RestaurantPOS_BillingInfoHD.SubTotal,RestaurantPOS_BillingInfoHD.HomeDeliveryCharges, RestaurantPOS_BillingInfoHD.GrandTotal, RestaurantPOS_BillingInfoHD.CustomerName, RestaurantPOS_BillingInfoHD.Address,RestaurantPOS_BillingInfoHD.ContactNo, RestaurantPOS_BillingInfoHD.Employee_ID, RestaurantPOS_BillingInfoHD.PaymentMode, RestaurantPOS_OrderedProductBillHD.OP_ID, RestaurantPOS_OrderedProductBillHD.BillID, RestaurantPOS_OrderedProductBillHD.Dish, RestaurantPOS_OrderedProductBillHD.Rate, RestaurantPOS_OrderedProductBillHD.Quantity,RestaurantPOS_OrderedProductBillHD.Amount, RestaurantPOS_OrderedProductBillHD.VATPer, RestaurantPOS_OrderedProductBillHD.VATAmount, RestaurantPOS_OrderedProductBillHD.STPer,RestaurantPOS_OrderedProductBillHD.STAmount, RestaurantPOS_OrderedProductBillHD.DiscountPer, RestaurantPOS_OrderedProductBillHD.DiscountAmount,RestaurantPOS_OrderedProductBillHD.TotalAmount, RestaurantPOS_OrderedProductBillHD.Notes, EmployeeRegistration.EmpId, EmployeeRegistration.EmployeeID, EmployeeRegistration.EmployeeName,EmployeeRegistration.Address AS Expr1, EmployeeRegistration.City, EmployeeRegistration.ContactNo AS Expr2, EmployeeRegistration.Email, EmployeeRegistration.DateOfJoining, EmployeeRegistration.Photo,EmployeeRegistration.Active FROM RestaurantPOS_BillingInfoHD INNER JOIN RestaurantPOS_OrderedProductBillHD ON RestaurantPOS_BillingInfoHD.Id = RestaurantPOS_OrderedProductBillHD.BillID INNER JOIN EmployeeRegistration ON RestaurantPOS_BillingInfoHD.Employee_ID = EmployeeRegistration.EmpId where BillDate >=@d1 and BillDate < @d2 order by BillDate"
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoHD")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillHD")
                sqlDataAdapter.Fill(dataSet, "EmployeeRegistration")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoHD where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSHD.SetDataSource(dataSet)
                rptRestaurantPOSHD.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                rptRestaurantPOSHD.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                rptRestaurantPOSHD.SetParameterValue("p3", Me.a)
                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSHD
                frmReport.ShowDialog()
                rptRestaurantPOSHD.Close()
                rptRestaurantPOSHD.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002E15 RID: 11797 RVA: 0x001F8E74 File Offset: 0x001F7074
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Operator from RestaurantPOS_BillingInfoEB where BillDate >=@d1 and BillDate < @d2"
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
                Dim rptRestaurantPOSEB As rptRestaurantPOSEB = New rptRestaurantPOSEB()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_BillingInfoEB.Id,PaymentMode,Operator,SCPer,SCAmount,CurrencyCode, RestaurantPOS_BillingInfoEB.BillNo, RestaurantPOS_BillingInfoEB.BillDate, RestaurantPOS_BillingInfoEB.GrandTotal, RestaurantPOS_BillingInfoEB.Cash, RestaurantPOS_BillingInfoEB.Change,RestaurantPOS_OrderedProductBillEB.OP_ID, RestaurantPOS_OrderedProductBillEB.BillID, RestaurantPOS_OrderedProductBillEB.Dish,RestaurantPOS_OrderedProductBillEB.Rate, RestaurantPOS_OrderedProductBillEB.Quantity, RestaurantPOS_OrderedProductBillEB.Amount,RestaurantPOS_OrderedProductBillEB.VATPer, RestaurantPOS_OrderedProductBillEB.VATAmount, RestaurantPOS_OrderedProductBillEB.STPer, RestaurantPOS_OrderedProductBillEB.STAmount,RestaurantPOS_OrderedProductBillEB.DiscountPer, RestaurantPOS_OrderedProductBillEB.DiscountAmount, RestaurantPOS_OrderedProductBillEB.TotalAmount FROM RestaurantPOS_BillingInfoEB INNER JOIN RestaurantPOS_OrderedProductBillEB ON RestaurantPOS_BillingInfoEB.Id = RestaurantPOS_OrderedProductBillEB.BillID where BillDate >=@d1 and BillDate < @d2 order by BillDate"
                sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoEB")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillEB")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select IsNull(Sum(GrandTotal),0) from RestaurantPOS_BillingInfoEB where BillDate >=@d1 and BillDate < @d2"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                While ModClasses.rdr.Read()
                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                End While
                ModClasses.con.Close()
                rptRestaurantPOSEB.SetDataSource(dataSet)
                rptRestaurantPOSEB.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                rptRestaurantPOSEB.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                rptRestaurantPOSEB.SetParameterValue("p3", Me.a)
                frmReport.CrystalReportViewer1.ReportSource = rptRestaurantPOSEB
                frmReport.ShowDialog()
                rptRestaurantPOSEB.Close()
                rptRestaurantPOSEB.Dispose()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub



    Private a As Decimal


    Private b As Decimal

    Private Sub btnViewReport_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        reportsvb.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        search.ShowDialog()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim ct As String = "select * from ReverseData where Date >=@d1 and Date < @d2"
            cmd = New SqlCommand(ct)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If Not rdr.Read() Then
                MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                If (rdr IsNot Nothing) Then
                    rdr.Close()
                End If
                Return
            End If
            Cursor = Cursors.WaitCursor
            Timer1.Enabled = True
            Dim Reversereport As rptReversed = New rptReversed()
            Dim sqlCommand As SqlCommand = New SqlCommand()
            Dim sqlCommand2 As SqlCommand = New SqlCommand()
            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
            Dim dataSet As DataSet = New DataSet()
            Dim connection As SqlConnection = New SqlConnection(cs)
            sqlCommand.Connection = connection
            sqlCommand2.Connection = connection
            sqlCommand.CommandText = " SELECT ReverseData.Dish, ReverseData.Rate, ReverseData.Quantity, ReverseData.TotalAmount, ReverseData.subtotal, ReverseData.userid, ReverseData.date, ReverseData.time, ReverseData.BillID ,ReverseData.OP_ID FROM  ReverseData where ReverseData.Date >=@d1 and Date < @d2 "
            sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            Dim tmp As String = sqlCommand.CommandText.ToString()

            For Each p As SqlParameter In sqlCommand.Parameters
                tmp = tmp.Replace(p.ParameterName.ToString(), "'" & p.Value.ToString() & "'")
            Next
            Clipboard.SetText(tmp)
            sqlCommand2.CommandText = "SELECT * from Hotel"
            sqlCommand.CommandType = CommandType.Text
            sqlCommand2.CommandType = CommandType.Text
            sqlDataAdapter.SelectCommand = sqlCommand
            sqlDataAdapter2.SelectCommand = sqlCommand2
            sqlDataAdapter.Fill(dataSet, "ReverseData")
            sqlDataAdapter2.Fill(dataSet, "Hotel")
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()
   
            Reversereport.SetDataSource(dataSet)

            frmReport.CrystalReportViewer1.ReportSource = Reversereport
            frmReport.ShowDialog()
            Reversereport.Close()
            Reversereport.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)


        End Try
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        payment_search.ShowDialog()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click


        Dim myDA, myDA1 As New SqlDataAdapter()
        Dim myDS As New DataSet 'The DataSet you created.






        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim ct As String = "SELECT RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount, RestaurantPOS_OrderedProductBillTA.TotalAmount FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.DiscountPer > 0"
            cmd = New SqlCommand(ct)
            ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If Not rdr.Read() Then
                MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                If (rdr IsNot Nothing) Then
                    rdr.Close()
                End If
                Return
            End If
            Cursor = Cursors.WaitCursor
            Timer1.Enabled = True
            Dim rptdiscount As rptdiscount = New rptdiscount()
            Dim sqlCommand As SqlCommand = New SqlCommand()
            Dim sqlCommand2 As SqlCommand = New SqlCommand()
            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
            Dim dataSet As DataSet = New DataSet()
            Dim connection As SqlConnection = New SqlConnection(cs)
            sqlCommand.Connection = connection
            sqlCommand2.Connection = connection
            sqlCommand.CommandText = "SELECT RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount, RestaurantPOS_OrderedProductBillTA.TotalAmount FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id where RestaurantPOS_BillingInfoTA.BillDate >=@d1 and RestaurantPOS_BillingInfoTA.BillDate < @d2 and RestaurantPOS_OrderedProductBillTA.DiscountPer > 0 "
            sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
            sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
            Dim tmp As String = sqlCommand.CommandText.ToString()

            For Each p As SqlParameter In sqlCommand.Parameters
                tmp = tmp.Replace(p.ParameterName.ToString(), "'" & p.Value.ToString() & "'")
            Next
            Clipboard.SetText(tmp)
            sqlCommand2.CommandText = "SELECT * from Hotel"
            sqlCommand.CommandType = CommandType.Text
            sqlCommand2.CommandType = CommandType.Text
            sqlDataAdapter.SelectCommand = sqlCommand
            sqlDataAdapter2.SelectCommand = sqlCommand2
            sqlDataAdapter.Fill(dataSet, "Table1")
            sqlDataAdapter2.Fill(dataSet, "Table2")
            ModClasses.con = New SqlConnection(cs)
            ModClasses.con.Open()

            rptdiscount.SetDataSource(dataSet)
            rptdiscount.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
            rptdiscount.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
            frmReport.CrystalReportViewer1.ReportSource = rptdiscount
            frmReport.ShowDialog()
            rptdiscount.Close()
            rptdiscount.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)


        End Try




    End Sub

    Private Sub frmRPOSReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Guna2GradientButton3_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton3.Click
        frmRestaurantPOSHDRecord.ShowDialog()

    End Sub

    Private Sub Guna2GradientButton2_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton2.Click
        frmRestaurantPOSTARecord.ShowDialog()
    End Sub

    Private Sub Guna2GradientButton1_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton1.Click
        frmRestaurantPOSKOTRecord.ShowDialog()
    End Sub
End Class