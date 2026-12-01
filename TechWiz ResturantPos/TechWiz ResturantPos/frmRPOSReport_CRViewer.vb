
Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports CrystalDecisions.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmRPOSReport_CRViewer

    Private Sub txtEmailID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtEmailID.KeyPress
        Dim text As String = "@"
        Dim flag As Boolean = e.KeyChar <> vbBack
        If flag Then
            Dim flag2 As Boolean = Strings.Asc(e.KeyChar) < 97 Or Strings.Asc(e.KeyChar) > 122
            If flag2 Then
                Dim flag3 As Boolean = Strings.Asc(e.KeyChar) <> 46 And Strings.Asc(e.KeyChar) <> 95
                If flag3 Then
                    Dim flag4 As Boolean = Strings.Asc(e.KeyChar) < 48 Or Strings.Asc(e.KeyChar) > 57
                    If flag4 Then
                        Dim flag5 As Boolean = text.IndexOf(e.KeyChar) = -1
                        If flag5 Then
                            e.Handled = True
                        Else
                            Dim flag6 As Boolean = Me.txtEmailID.Text.Contains("@") And Operators.CompareString(Conversions.ToString(e.KeyChar), "@", False) = 0
                            If flag6 Then
                                e.Handled = True
                            End If
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    ' Token: 0x060015A8 RID: 5544 RVA: 0x0011BC54 File Offset: 0x00119E54
    Private Sub txtEmailID_Validating(sender As Object, e As CancelEventArgs) Handles txtEmailID.Validating
        Dim pattern As String = "^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z][a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$"
        Dim match As Match = Regex.Match(Me.txtEmailID.Text.Trim(), pattern, RegexOptions.IgnoreCase)
        Dim success As Boolean = match.Success
        If Not success Then
            MessageBox.Show("Please enter a valid email id", "Checking", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Me.txtEmailID.Clear()
        End If
    End Sub

    ' Token: 0x060015A9 RID: 5545 RVA: 0x0011BCB0 File Offset: 0x00119EB0
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Try
            Dim flag As Boolean = Operators.CompareString(Me.txtEmailID.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please enter Email ID", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmailID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select count(*) from EmailSetting Having count(*) <=0"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    frmCustomDialog15.ShowDialog()
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con.Close()
                    Dim flag4 As Boolean = ModFunc.CheckForInternetConnection()
                    If flag4 Then
                        Me.Cursor = Cursors.WaitCursor
                        Me.Timer1.Enabled = True
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "select RTRIM(Username),RTRIM(Password),RTRIM(SMTPAddress),(Port) from EmailSetting where IsDefault='Yes' and IsActive='Yes'"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        Dim sqlDataReader As SqlDataReader = ModClasses.cmd.ExecuteReader()
                        Dim flag5 As Boolean = sqlDataReader.Read()
                        If flag5 Then
                            Dim flag6 As Boolean = Not Directory.Exists(Application.StartupPath + "\PDF Reports")
                            If flag6 Then
                                Directory.CreateDirectory(Application.StartupPath + "\PDF Reports")
                            End If
                            Dim text As String = Application.StartupPath + "\PDF Reports\POSReport " + DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss") + ".Pdf"
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText3 As String = "select Operator from RestaurantPOS_BillingInfoKOT where BillDate >=@d1 and BillDate < @d2 union select Operator from RestaurantPOS_BillingInfoTA where BillDate >=@d1 and BillDate < @d2 union select Operator from RestaurantPOS_BillingInfoHD where BillDate >=@d1 and BillDate < @d2 Union select Operator from RestaurantPOS_BillingInfoEB where BillDate >=@d1 and BillDate < @d2"
                            Dim sqlCommand As SqlCommand = New SqlCommand(cmdText3)
                            sqlCommand.Parameters.Add("@d1", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                            sqlCommand.Parameters.Add("@d2", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                            sqlCommand.Connection = ModClasses.con
                            ModClasses.rdr = sqlCommand.ExecuteReader()
                            Dim flag7 As Boolean = Not ModClasses.rdr.Read()
                            If flag7 Then
                                MessageBox.Show("Sorry..No record found between selected dates", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                Dim flag8 As Boolean = ModClasses.rdr IsNot Nothing
                                If flag8 Then
                                    ModClasses.rdr.Close()
                                End If
                            Else
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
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
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText4 As String = "select IsNull(Sum(HomeDeliveryCharges),0) from RestaurantPOS_BillingInfoHD where BillDate >=@d9 and BillDate < @d10"
                                sqlCommand2 = New SqlCommand(cmdText4)
                                sqlCommand2.Parameters.Add("@d9", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                                sqlCommand2.Parameters.Add("@d10", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                                sqlCommand2.Connection = ModClasses.con
                                ModClasses.rdr = sqlCommand2.ExecuteReader()
                                Dim flag9 As Boolean = ModClasses.rdr.Read()
                                If flag9 Then
                                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                                End If
                                ModClasses.con.Close()
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText5 As String = "select IsNull(Sum(ParcelCharges*ExchangeRate),0) from RestaurantPOS_BillingInfoTA where BillDate >=@d11 and BillDate < @d12"
                                sqlCommand2 = New SqlCommand(cmdText5)
                                sqlCommand2.Parameters.Add("@d11", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateFrom.Value.[Date]
                                sqlCommand2.Parameters.Add("@d12", SqlDbType.DateTime, 30, "DateIN").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                                sqlCommand2.Connection = ModClasses.con
                                ModClasses.rdr = sqlCommand2.ExecuteReader()
                                Dim flag10 As Boolean = ModClasses.rdr.Read()
                                If flag10 Then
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
                                dataSet.WriteXmlSchema("RPOS.xml")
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
                                rptRPOS.ExportToDisk(5, text)

                                Dim flag11 As Boolean = sqlDataReader IsNot Nothing
                                If flag11 Then
                                    sqlDataReader.Close()
                                End If
                                rptRPOS.Close()
                                rptRPOS.Dispose()
                                MessageBox.Show("Successfully send", "Mail", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060015AA RID: 5546 RVA: 0x0011C794 File Offset: 0x0011A994
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub


    ' Token: 0x04000694 RID: 1684
    Private a As Decimal

    ' Token: 0x04000695 RID: 1685
    Private b As Decimal


End Class