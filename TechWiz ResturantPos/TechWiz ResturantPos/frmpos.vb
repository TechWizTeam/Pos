Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Linq
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Imports MetroSet_UI.Forms
' Token: 0x02000139 RID: 313
Public Class frmPOS
    Inherits MetroSetForm

    ' Token: 0x06002923 RID: 10531 RVA: 0x001BA7D4 File Offset: 0x001B89D4

    ' Token: 0x06002925 RID: 10533 RVA: 0x001BA888 File Offset: 0x001B8A88


    Private Sub btnCurrencyKOT_Click(sender As Object, e As EventArgs)
        Try
            Me.lblCurrencyKOT.Visible = True
            Me.lblCurrencyValKOT.Visible = True
            Me.lblCurrencyValKOT.Text = ""
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text.Trim()
            Dim array As String() = text.Split(New Char() {" "c})
            Me.lblCurrencyValKOT.Text = array(1).Trim()
            Me.txtCash.Text = ""
            Me.txtGrandTotal.Text = array(0)
            Me.GetExchangeRate(array(1))
            Try
                For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(2).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(6).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(8).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(10).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(13).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.txtGrandTotal.Text = Conversions.ToString(Me.GrandTotal_Food1())
            Me.flpKOT.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C59 RID: 11353 RVA: 0x001D33B0 File Offset: 0x001D15B0
    Public Sub OpenCashdrawer()
        Try
            Dim origString As String = ChrW(27) & "p0@@"
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.s4 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
            Dim printerName As String = Me.s4
            ModCashDrawer.RawPrinter.PrintRaw(printerName, origString)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5A RID: 11354 RVA: 0x001D34B4 File Offset: 0x001D16B4
    Private Sub auto1()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(ID) FROM RestaurantPOS_BillingInfoKOT"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txtBillID.Text = num.ToString()
                Me.lblBillNo1.Text = "#" + num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txtBillID.Text = num.ToString()
                Me.lblBillNo1.Text = "#" + num.ToString()
            End If
            ModClasses.cmd.Dispose()
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5B RID: 11355 RVA: 0x001D35F4 File Offset: 0x001D17F4
    Private Sub auto2()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(ID) FROM RestaurantPOS_BillingInfoTA"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txtBillID1.Text = num.ToString()
                Me.lblBillNo1.Text = "#" + num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txtBillID1.Text = num.ToString()
                Me.lblBillNo1.Text = "#" + num.ToString()
            End If
            ModClasses.cmd.Dispose()
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5C RID: 11356 RVA: 0x001D3734 File Offset: 0x001D1934
    Private Sub auto3()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(ID) FROM RestaurantPOS_BillingInfoHD"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txtBillID2.Text = num.ToString()
                Me.lblBillNo2.Text = num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txtBillID2.Text = num.ToString()
                Me.lblBillNo2.Text = num.ToString()
            End If
            ModClasses.cmd.Dispose()
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5D RID: 11357 RVA: 0x001D3874 File Offset: 0x001D1A74
    Private Sub auto4()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(ID) FROM RestaurantPOS_BillingInfoEB"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txtBillID3.Text = num.ToString()
                Me.lblBillNo3.Text = "#" + num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txtBillID3.Text = num.ToString()
                Me.lblBillNo3.Text = "#" + num.ToString()
            End If
            ModClasses.cmd.Dispose()
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5E RID: 11358 RVA: 0x001D39B4 File Offset: 0x001D1BB4
    Public Sub fillTableNo()
        Try
            Dim lvTable As ListView = Me.lvTable
            lvTable.Clear()
            lvTable.Columns.Add("رقم العميل", 120, HorizontalAlignment.Left)
            lvTable.Columns.Add("اسم العميل\المجموعه", -2, HorizontalAlignment.Left)
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT TempRestaurantPOS_OrderInfoKOT.TableNo, TempRestaurantPOS_OrderInfoKOT.GroupName
FROM TempRestaurantPOS_OrderInfoKOT left JOIN R_Table ON TempRestaurantPOS_OrderInfoKOT.TableNo = R_Table.TableNo
GROUP BY TempRestaurantPOS_OrderInfoKOT.TableNo, TempRestaurantPOS_OrderInfoKOT.GroupName;

", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            While ModClasses.rdr.Read()
                Dim listViewItem As ListViewItem = New ListViewItem()
                listViewItem.Text = ModClasses.rdr(0).ToString().Trim()
                listViewItem.SubItems.Add(ModClasses.rdr(1).ToString().Trim())
                Me.lvTable.Items.Add(listViewItem)
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C5F RID: 11359 RVA: 0x001D3AE0 File Offset: 0x001D1CE0
    Public Sub Reset1()

        btnDelete1.Enabled = False
        btnSwitch.Enabled = False
        Me.lblBillNo1.Text = ""
        Me.txtKOTDiscPer.Text = "0.00"
        Me.txtKOTDiscountReason.Text = ""
        Me.txtCash.Text = ""
        Me.txtChange.Text = ""
        Me.DataGridView2.Rows.Clear()
        Me.btnSave1.Enabled = True
        Me.btnDelete1.Enabled = False
        Me.lvTable.Enabled = True
        Me.lblPaymentMode.Text = "كاش"
        Me.flpKOT.Visible = False
        Me.lblCurrencyKOT.Visible = False
        Me.lblCurrencyValKOT.Visible = False
        Me.lblCurrencyValKOT.Text = ""
        Me.flpKOT.Enabled = True
        Me.txtExchangeRate.Text = Conversions.ToString(1)
        Me.btnUpdateFinalBill.Enabled = False
        Me.pnlKOT.Enabled = True
        Me.auto1()
        Me.fillTableNo()
        Me.GetOtherSetting()
        Me.txtGrandTotal.Text = ""
        Me.lvTable.Enabled = True
        Me.lblPrintMode.Text = ""
        Me.lblMemberID.Text = ""
        Me.txtCash.[ReadOnly] = False
        Button13.Enabled = True
        reload_data()
    End Sub

    ' Token: 0x06002C60 RID: 11360 RVA: 0x001D3C60 File Offset: 0x001D1E60
    Public Sub GetOtherSetting()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT IsNull(ParcelCharges,0),Isnull(HomeDeliveryCharges,0),RTRIM(CashDrawer),RTRIM(TA),RTRIM(HD),RTRIM(EB),RTRIM(KG) from OtherSetting"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.txtParcelCharges.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Me.txtDeliveryCharges.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Me.txtCashDrawer.Text = ModClasses.rdr.GetString(2)
                Me.K1.Text = ModClasses.rdr.GetString(3)
                Me.K2.Text = ModClasses.rdr.GetString(4)
                Me.K3.Text = ModClasses.rdr.GetString(5)
                Me.K4.Text = ModClasses.rdr.GetString(6)
            Else
                Me.txtParcelCharges.Text = Conversions.ToString(0)
                Me.txtDeliveryCharges.Text = Conversions.ToString(0)
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C61 RID: 11361 RVA: 0x001D3E18 File Offset: 0x001D2018
    Public Sub GetBaseCurrency()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT RTRIM(CurrencyCode) from Hotel"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.str = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C62 RID: 11362 RVA: 0x001D3F04 File Offset: 0x001D2104
    Public Sub GetExchangeRate(st As String)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Rate from Currency where CurrencyCode=@d1"
            ModClasses.cmd.Parameters.AddWithValue("@d1", st)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.txtExchangeRate.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C63 RID: 11363 RVA: 0x001D400C File Offset: 0x001D220C
    Public Sub Reset2()
        If frmLogin.UserType.Text = "Cashier" Then
            dis.Enabled = False
            disres.Enabled = False
            dismon.Enabled = False
        End If
        Type = ""
        FillWarehouse()
        Button12.Enabled = False
        btnSave2.Enabled = True
        btnPrint2.Enabled = False
        Me.TextBox6.Visible = False
        Me.TextBox5.Visible = False
        Me.txtSubTotal1.Visible = True
        Me.txtGrandTotal1.Visible = True

        Me.TextBox7.Visible = False
        Me.txtChange1.Visible = True
        Me.flpItemsTA.Enabled = True
        Me.txtCash1.Enabled = True
        Me.btnRevert1.Visible = False
        Me.lblBillNo1.Text = ""
        Me.txtTADiscountPer.Text = "0.00"
        Me.txtTADiscountReason.Text = ""
        Me.txtSubTotal1.Text = ""
        Me.txtCash1.Text = ""
        Me.txtGrandTotal1.Text = ""
        Me.txtChange1.Text = ""
        Me.DataGridView3.Rows.Clear()
        Me.btnPrint2.Enabled = False
        Me.btnSave2.Enabled = True
        Me.btnDelete2.Enabled = False
        Me.flpCategoriesTA.Enabled = True
        Me.flpItemsTA.Enabled = True
        Me.btnPlus1.Enabled = False
        Me.btnMinus1.Enabled = False
        Me.btnChangeRate1.Enabled = False
        Me.btnChangeQty1.Enabled = False
        Me.btnCancel1.Enabled = False
        Me.lblBalance1.Text = "0.00"
        Me.lblSet.Text = ""
        Me.txtNotes.Text = ""
        Me.auto2()
        Me.Clear2()
        Me.lblPaymentMode1.Text = "كاش"
        Me.txtExchangeRate.Text = Conversions.ToString(1)
        Me.lblCurrencyValTA.Visible = False
        Me.lblCurrencyValTA.Text = ""
        Me.flpTA.Visible = False
        Me.flpTA.Enabled = True
        Me.txtItemsTA.Text = ""
        Me.lblMemberID.Text = ""
        Me.GetOtherSetting()
        Me.DataGridView3.Enabled = True
        Me.txtCash1.[ReadOnly] = False
        Me.TextBox4.Text = ""
        Me.cmbcustname.Text = ""
        Me.cmbphone.Text = ""
        TextBox11.Text = "0.00"
        Label58.Text = 0
        txtItemsTA.Focus()
        embid.Text = "0"
        ComboBox1.Text = ""
        Button13.Enabled = True
        reload_data()
    End Sub

    ' Token: 0x06002C64 RID: 11364 RVA: 0x001D4230 File Offset: 0x001D2430
    Public Sub Reset3()
        TextBox8.Text = 0
        Me.lblBillNo2.Text = ""
        Me.lblMemberID.Text = ""
        Me.TextBox2.Text = ""
        Me.txtHDDiscountPer.Text = "0.00"
        Me.txtSubTotal.Text = ""
        Me.txtGrandTotal2.Text = ""
        Me.DataGridView4.Rows.Clear()
        Me.btnPrint3.Enabled = False
        Me.btnSave3.Enabled = True
        Me.btnDelete3.Enabled = False
        Me.cmbcustname.Text = ""
        Me.txtAddress.Text = ""
        Me.cmbphone.Text = ""
        Me.flpCategoriesHD.Enabled = True
        Me.flpItemsHD.Enabled = True
        Me.btnPlus2.Enabled = False
        Me.btnMinus2.Enabled = False
        Me.btnChangeRate2.Enabled = False
        Me.btnChangeQty2.Enabled = False
        Me.btnCancel2.Enabled = False
        Me.lblBalance2.Text = "0.00"
        Me.lblSet.Text = ""
        Me.txtNotes.Text = ""
        Me.txtItemsHD.Text = ""
        Me.auto3()
        Me.Clear3()
        Me.lblPaymentMode2.Text = "كاش"
        Me.lblMemberID.Text = ""
        Me.GetOtherSetting()
        Button13.Enabled = True
        reload_data()
    End Sub

    ' Token: 0x06002C65 RID: 11365 RVA: 0x001D43E8 File Offset: 0x001D25E8
    Public Sub Reset4()
        Me.lblBillNo3.Text = ""
        Me.txtEBDiscountPer.Text = "0.00"
        Me.txtEBDiscountReason.Text = ""
        Me.txtGrandTotal3.Text = ""
        Me.DataGridView5.Rows.Clear()
        Me.btnPrint4.Enabled = False
        Me.btnSave4.Enabled = True
        Me.btnDelete4.Enabled = False
        Me.flpCategoriesEB.Enabled = True
        Me.flpItemsEB.Enabled = True
        Me.btnPlus3.Enabled = False
        Me.btnMinus3.Enabled = False
        Me.btnChangeRate3.Enabled = False
        Me.btnChangeQty3.Enabled = False
        Me.btnCancel3.Enabled = False
        Me.lblBalance3.Text = "0.00"
        Me.lblSet.Text = ""
        Me.txtNotes.Text = ""
        Me.auto4()
        Me.Clear4()
        Me.txtExchangeRate.Text = Conversions.ToString(1)
        Me.lblCurrencyEB.Visible = False
        Me.lblCurrencyValEB.Visible = False
        Me.lblCurrencyValEB.Text = ""
        Me.DataGridView5.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.flpEB.Visible = False
        Me.flpEB.Enabled = True
        Me.lblPaymentMode3.Text = "كاش"
        Me.txtCash3.Text = "0.00"
        Me.txtChange3.Text = "0.00"
        Me.txtItemsEB.Text = ""
        Me.btnRevert2.Visible = False
        Me.GetOtherSetting()
        Me.lblMemberID.Text = ""
        Me.DataGridView5.Enabled = True
        Me.txtCash3.[ReadOnly] = False
        Me.txtEBContactNo.Text = ""
        Button13.Enabled = True
        reload_data()
    End Sub

    ' Token: 0x06002C66 RID: 11366 RVA: 0x001D4614 File Offset: 0x001D2814
    Public Sub LoadData()
        ' The following expression was wrapped in a checked-statement
        Try
            Me.GetBaseCurrency()
            Me.txtExchangeRate.Text = Conversions.ToString(1)
            Me.flpEB.Visible = False
            Me.flpTA.Visible = False
            Me.flpKOT.Visible = False
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT Distinct RTRIM(CategoryName),Category.BackColor from Category,Dish where Category.Categoryname=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpCategoriesKOT.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpCategoriesKOT.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.Button_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText2 As String = "SELECT Distinct RTRIM(CategoryName),Category.BackColor from Category,Dish where Category.Categoryname=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpCategoriesTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Dim backColor2 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button2.FillColor = backColor2
                button2.FillColor2 = backColor2
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button2)
                Me.flpCategoriesTA.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonTA_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText3 As String = "SELECT Distinct RTRIM(CategoryName),Category.BackColor from Category,Dish where Category.Categoryname=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText3)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpCategoriesHD.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button3 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button3.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))

                Dim backColor3 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button3.FillColor = BackColor
                button3.FillColor2 = BackColor
                button3.Width = 130
                button3.Height = 60
                button3.BorderRadius = 10
                button3.BorderThickness = 1
                button3.Animated = True
                button3.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button3)
                Me.flpCategoriesHD.Controls.Add(button3)
                AddHandler button3.Click, AddressOf Me.ButtonHD_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText4 As String = "SELECT Distinct RTRIM(CategoryName),Category.BackColor from Category,Dish where Category.Categoryname=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText4)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpCategoriesEB.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button4 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button4.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Dim backColor4 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button4.FillColor = BackColor
                button4.FillColor2 = BackColor
                button4.Width = 130
                button4.Height = 60
                button4.BorderRadius = 10
                button4.BorderThickness = 1
                button4.Animated = True
                button4.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button4)
                Me.flpCategoriesEB.Controls.Add(button4)
                AddHandler button4.Click, AddressOf Me.ButtonEB_Click
            End While
            ModClasses.con.Close()
            Me.fillTableNo()
            Me.Fill()
            Me.auto()
            Me.auto1()
            Me.auto2()
            Me.auto3()
            Me.auto4()
            Me.lblPaymentMode.Text = "كاش"
            Me.lblPaymentMode1.Text = "كاش"
            Me.lblPaymentMode2.Text = "كاش"
            Me.lblPaymentMode3.Text = "كاش"
            Me.GetOtherSetting()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C67 RID: 11367 RVA: 0x001D4C98 File Offset: 0x001D2E98
    Private Sub Button_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsKOT.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor
                button2.FillColor2 = backColor
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.UserButtons.Add(button2)
                Me.flpItemsKOT.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.Button1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C68 RID: 11368 RVA: 0x001D4E60 File Offset: 0x001D3060
    Private Sub ButtonTA_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()


            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName, Dish.BackColor,Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName  where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor
                button2.FillColor2 = backColor
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.UserButtons.Add(button2)
                Me.flpItemsTA.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonTA1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C69 RID: 11369 RVA: 0x001D5028 File Offset: 0x001D3228
    Private Sub ButtonEB_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsEB.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor
                button2.FillColor2 = backColor
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.UserButtons.Add(button2)
                Me.flpItemsEB.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonEB1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C6A RID: 11370 RVA: 0x001D51F0 File Offset: 0x001D33F0
    Private Sub ButtonHD_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsHD.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor
                button2.FillColor2 = backColor
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.UserButtons.Add(button2)
                Me.flpItemsHD.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonHD1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C6B RID: 11371 RVA: 0x001D53B8 File Offset: 0x001D35B8
    Public Sub Fill()
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT Top 1 RTRIM(categoryname) from Category,Dish where Category.CategoryName=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.str1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText2 As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.str1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsKOT.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsKOT.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.Button1_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText3 As String = "SELECT Top 1 RTRIM(categoryname) from Category,Dish where Category.CategoryName=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText3)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag2 As Boolean = ModClasses.rdr.Read()
            If flag2 Then
                Me.str1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText4 As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM Temp_Stock_Store INNER JOIN Dish ON Temp_Stock_Store.barcode = Dish.barcode where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText4)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.str1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor2 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor2
                button2.FillColor2 = backColor2
                button2.Width = 130
                button2.Height = 60
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Animated = True
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.UserButtons.Add(button2)
                Me.flpItemsTA.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonTA1_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText5 As String = "SELECT Top 1 RTRIM(categoryname) from Category,Dish where Category.CategoryName=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText5)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag3 As Boolean = ModClasses.rdr.Read()
            If flag3 Then
                Me.str1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText6 As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText6)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.str1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsHD.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button3 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button3.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor3 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button3.FillColor = BackColor
                button3.FillColor2 = BackColor
                button3.Width = 130
                button3.Height = 60
                button3.BorderRadius = 10
                button3.BorderThickness = 1
                button3.Animated = True
                button3.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button3.ForeColor = Color.White
                Me.UserButtons.Add(button3)
                Me.flpItemsHD.Controls.Add(button3)
                AddHandler button3.Click, AddressOf Me.ButtonHD1_Click
            End While
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText7 As String = "SELECT Top 1 RTRIM(categoryname) from Category,Dish where Category.CategoryName=Dish.Category order by 1"
            ModClasses.cmd = New SqlCommand(cmdText7)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag4 As Boolean = ModClasses.rdr.Read()
            If flag4 Then
                Me.str1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText8 As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Dish.Category = @d1 and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText8)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.str1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsEB.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button4 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button4.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor4 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button4.FillColor = BackColor
                button4.FillColor2 = BackColor
                button4.Width = 130
                button4.Height = 60
                button4.BorderRadius = 10
                button4.BorderThickness = 1
                button4.Animated = True
                button4.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button4.ForeColor = Color.White
                Me.UserButtons.Add(button4)
                Me.flpItemsEB.Controls.Add(button4)
                AddHandler button4.Click, AddressOf Me.ButtonEB1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C6C RID: 11372 RVA: 0x001D5BE8 File Offset: 0x001D3DE8


    ' Token: 0x06002C6D RID: 11373 RVA: 0x001D5C14 File Offset: 0x001D3E14
    Public Sub Compute()
        Try
            Me.num1 = New Decimal(Conversion.Val(Me.txtRate_Food.Text) * Conversion.Val(Me.txtQty_Food.Text))
            Me.num1 = Math.Round(Me.num1, 2)
            Me.txtAmt_Food.Text = Conversions.ToString(Me.num1)
            Me.num2 = New Decimal(Conversion.Val(Me.txtAmt_Food.Text) * Conversion.Val(Me.txtDiscountPer_Food.Text) / 100.0)
            Me.num2 = Math.Round(Me.num2, 2)
            Me.txtDiscountAmount_Food.Text = Conversions.ToString(Me.num2)
            Me.num3 = New Decimal(Conversion.Val(Me.txtAmt_Food.Text) - Conversion.Val(Me.txtDiscountAmount_Food.Text))
            Me.num3 = Math.Round(Me.num3, 2)
            Me.txtSubTotal_Food.Text = Conversions.ToString(Me.num3)

            Me.txtServiceTaxAmount_Food.Text = Conversions.ToString(Me.num4)
            Me.num5 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) * Conversion.Val(Me.txtVATPer_Food.Text) / 100.0)
            Me.num5 = Math.Round(Me.num5, 2)
            Me.txtVATAmt_Food.Text = Conversions.ToString(Me.num5)
            Me.num7 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) * Conversion.Val(Me.txtSCPer.Text) / 100.0)
            Me.num7 = Math.Round(Me.num7, 2)
            Me.txtSCAmount.Text = Conversions.ToString(Me.num7)
            Me.num6 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text) + Conversion.Val(Me.txtVATAmt_Food.Text) + Conversion.Val(Me.txtSCAmount.Text))
            Me.num6 = Math.Round(Me.num6, 2)
            Me.txtTotalAmt_Food.Text = Conversions.ToString(Me.num6)


            Label58.Text = 0
            For Each row As DataGridViewRow In DataGridView3.Rows


                Label58.Text = Val(Label58.Text) + Val(row.Cells(2).Value)

            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C6E RID: 11374 RVA: 0x001D5F04 File Offset: 0x001D4104
    Public Sub GetDiscount(st As String)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Discount FROM Dish WHERE DishName=@d1"
            ModClasses.cmd.Parameters.AddWithValue("@d1", st)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.m = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C6F RID: 11375 RVA: 0x001D6004 File Offset: 0x001D4204
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM Temp_Stock_Store INNER JOIN Dish ON Temp_Stock_Store.barcode = Dish.barcode where DishName like N'%" + Me.txtItemsTA.Text + "%' or barcode = '" + Me.txtItemsTA.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button100 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()

                button100.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button100.FillColor = backColor
                button100.FillColor2 = backColor
                button100.Width = 130
                button100.Height = 60
                button100.BorderRadius = 10
                button100.BorderThickness = 1
                button100.Animated = True
                button100.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button100.ForeColor = Color.White
                Me.UserButtons.Add(button100)
                Me.flpItemsTA.Controls.Add(button100)
                AddHandler button100.Click, AddressOf Me.ButtonTA1_Click

            End While

            ModClasses.con.Close()


        Catch ex As Exception

        End Try
    End Sub

    ' Token: 0x06002C70 RID: 11376 RVA: 0x001D67B4 File Offset: 0x001D49B4
    Private Sub ButtonTA1_Click(sender As Object, e As EventArgs)
        Try





            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text



            ModClasses.con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish like N'%" + text + "%'and Qty < 10"
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag2 As Boolean = ModClasses.rdr.Read()
            If flag2 Then
                '	 frmCustomDialog16.ShowDialog()
            End If
            ModClasses.con.Close()



            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT rtrim(PID) from Product where ProductName like N'%" + text + "%'"
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then

                pid.Text = rdr.GetValue(0)

            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If


            ModClasses.con2 = New SqlConnection(ConnectionString.cs)
            ModClasses.con2.Open()
            ModClasses.cmd2 = ModClasses.con2.CreateCommand()
            ModClasses.cmd2.CommandText = " SELECT max(PurchaseID) FROM Purchase_Join where ProductID=@d1 "
            ModClasses.cmd2.Parameters.AddWithValue("@d1", pid.Text)
            ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
            Dim flag222 As Boolean = ModClasses.rdr2.Read()
            If flag222 Then

                Try


                    Me.max.Text = rdr2.GetValue(0)

                Catch ex As Exception
                    Me.max.Text = 0

                End Try

            Else
                Me.max.Text = 0

            End If


            Dim flag223 As Boolean = ModClasses.rdr2 IsNot Nothing
            If flag223 Then
                ModClasses.rdr2.Close()
            End If
            Dim flag233 As Boolean = ModClasses.con2.State = ConnectionState.Open
            If flag233 Then
                ModClasses.con2.Close()
            End If


            ModClasses.con2 = New SqlConnection(ConnectionString.cs)
            ModClasses.con2.Open()
            ModClasses.cmd2 = ModClasses.con2.CreateCommand()
            ModClasses.cmd2.CommandText = "SELECT RTRIM(price) FROM Purchase_Join where ProductID=@d1 and PurchaseID=@d2 group by price"
            ModClasses.cmd2.Parameters.AddWithValue("@d1", pid.Text)
            ModClasses.cmd2.Parameters.AddWithValue("@d2", max.Text)

            ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
            Dim flag22 As Boolean = ModClasses.rdr2.Read()
            If flag22 Then
                Me.price.Text = rdr2.GetValue(0)

            End If


            Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
            If flag23 Then
                ModClasses.rdr2.Close()
            End If
            Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
            If flag33 Then
                ModClasses.con2.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText3 As String = "select Dish from Recipe where Dish=@d1"
            ModClasses.cmd = New SqlCommand(cmdText3)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag3 As Boolean = ModClasses.rdr.Read()
            If flag3 Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.dgw.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                End While
                ModClasses.con.Close()
                Try
                    For Each obj As Object In CType(Me.dgw.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                        sqlConnection.Open()
                        Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection)
                        sqlCommand.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                        Dim dataSet As DataSet = New DataSet()
                        sqlDataAdapter.Fill(dataSet)
                        Dim flag4 As Boolean = dataSet.Tables(0).Rows.Count > 0
                        If flag4 Then
                            Dim num As Decimal = Conversions.ToDecimal(dataSet.Tables(0).Rows(0)("Qty"))
                            Dim flag5 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) > Conversion.Val(num)
                            If flag5 Then
                                '		 frmCustomDialog13.ShowDialog()
                                Return
                            End If
                        End If
                        sqlConnection.Close()
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Rate,Category,Discount FROM Dish WHERE DishName = N'" + text + "'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag6 As Boolean = ModClasses.rdr.Read()
            If flag6 Then
                Me.txtRate_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Me.txtCategory_Food.Text = ModClasses.rdr.GetString(1)
                Me.txtDiscountPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
            End If
            Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
            If flag7 Then
                ModClasses.rdr.Close()
            End If
            Dim flag8 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag8 Then
                ModClasses.con.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT VAT,ST,SC FROM Category WHERE CategoryName=@d1"
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategory_Food.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag9 As Boolean = ModClasses.rdr.Read()
            If flag9 Then
                Me.txtVATPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                Me.txtServiceTaxPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Me.txtSCPer.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
            End If
            Dim flag10 As Boolean = ModClasses.rdr IsNot Nothing
            If flag10 Then
                ModClasses.rdr.Close()
            End If
            Dim flag11 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag11 Then
                ModClasses.con.Close()
            End If

            Me.Compute()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText24 As String = "select Qty from temp_Stock_Store where Dish like N'%" + text + "%'"
            ModClasses.cmd = New SqlCommand(cmdText24)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag24 As Boolean = ModClasses.rdr.Read()
            If flag24 Then
                TextBox12.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                ModClasses.con.Close()
                TextBox13.Text = Conversion.Val(TextBox12.Text - 1)
            End If

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Category_Discount WHERE category=N'" & Me.txtCategory_Food.Text & "' and from_date <='" & DateTimePicker2.Value.Date & "' and to_date >= '" & DateTimePicker2.Value.Date & "'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag99 As Boolean = ModClasses.rdr.Read()
            If flag99 Then
                Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

            End If
            Dim flag100 As Boolean = ModClasses.rdr IsNot Nothing
            If flag100 Then
                ModClasses.rdr.Close()
            End If
            Dim flag110 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag110 Then
                ModClasses.con.Close()
            End If


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Item_Discount WHERE Item=N'" & text & "' and from_date <='" & DateTimePicker2.Value.Date & "' and to_date >= '" & DateTimePicker2.Value.Date & "'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag999 As Boolean = ModClasses.rdr.Read()
            If flag999 Then
                Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

            End If
            Dim flag1000 As Boolean = ModClasses.rdr IsNot Nothing
            If flag1000 Then
                ModClasses.rdr.Close()
            End If
            Dim flag1100 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag1100 Then
                ModClasses.con.Close()
            End If


            Dim bolDuplicateWasFound As Boolean = False


            For y As Integer = 0 To DataGridView3.Rows.Count - 1
                If text = DataGridView3.Rows(y).Cells(0).Value.ToString Then



                    bolDuplicateWasFound = True




                    DataGridView3.Rows(y).Cells(2).Value = DataGridView3.Rows(y).Cells(2).Value + 1
                    DataGridView3.Rows(y).Cells(3).Value = DataGridView3.Rows(y).Cells(1).Value * DataGridView3.Rows(y).Cells(2).Value


                    state.Text = "add items"

                    Dim value2 As Double = Me.GrandTotal_Food2()

                    value2 = Math.Round(value2, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value2)
                    Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear()

                    txtItemsTA.Text = ""
                    txtItemsTA.Focus()


                    Exit Sub


                End If

            Next


            state.Text = "add items"




            Me.DataGridView3.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text) + Val(txtServiceTaxPer_Food.Text), Conversion.Val(Me.price.Text), Me.txtCategory_Food.Text, Val(TextBox13.Text)})



            Dim value As Double = Me.GrandTotal_Food2()

            value = Math.Round(value, 2)
            Me.lblBalance1.Text = Conversions.ToString(value)
            Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
            Me.Calc1()
            Me.fillCurrencyTA()
            Me.Clear()


            txtItemsTA.Text = ""
            txtItemsTA.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C71 RID: 11377 RVA: 0x001D6FA4 File Offset: 0x001D51A4
    Private Sub ButtonHD1_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Dish from temp_Stock_Store where Dish=@d1 and Qty <=0"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                frmCustomDialog9.ShowDialog()
            Else
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish=@d1 and Qty < 10"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    '		 frmCustomDialog16.ShowDialog()
                End If
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText3 As String = "select Dish from Recipe where Dish=@d1"
                ModClasses.cmd = New SqlCommand(cmdText3)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    Me.dgw.Rows.Clear()
                    While ModClasses.rdr.Read()
                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                    End While
                    ModClasses.con.Close()
                    Try
                        For Each obj As Object In CType(Me.dgw.Rows, IEnumerable)
                            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                            sqlConnection.Open()
                            Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection)
                            sqlCommand.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                            Dim dataSet As DataSet = New DataSet()
                            sqlDataAdapter.Fill(dataSet)
                            Dim flag4 As Boolean = dataSet.Tables(0).Rows.Count > 0
                            If flag4 Then
                                Dim num As Decimal = Conversions.ToDecimal(dataSet.Tables(0).Rows(0)("Qty"))
                                Dim flag5 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) > Conversion.Val(num)
                                If flag5 Then
                                    '	 frmCustomDialog13.ShowDialog()
                                    Return
                                End If
                            End If
                            sqlConnection.Close()
                        Next
                    Finally
                        Dim enumerator As IEnumerator
                        If TypeOf enumerator Is IDisposable Then
                            TryCast(enumerator, IDisposable).Dispose()
                        End If
                    End Try
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT Rate,Category,Discount FROM Dish WHERE DishName=@d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag6 As Boolean = ModClasses.rdr.Read()
                If flag6 Then
                    Me.txtRate_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtCategory_Food.Text = ModClasses.rdr.GetString(1)
                    Me.txtDiscountPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                End If
                Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
                If flag7 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag8 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag8 Then
                    ModClasses.con.Close()
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT VAT,ST,SC FROM Category WHERE CategoryName=@d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategory_Food.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag9 As Boolean = ModClasses.rdr.Read()
                If flag9 Then
                    Me.txtVATPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtServiceTaxPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Me.txtSCPer.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                End If
                Dim flag10 As Boolean = ModClasses.rdr IsNot Nothing
                If flag10 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag11 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag11 Then
                    ModClasses.con.Close()
                End If
                Me.Compute()
                Me.DataGridView4.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text) + Val(txtServiceTaxPer_Food.Text), Me.txtCategory_Food.Text})
                Dim value As Double = Me.GrandTotal_Food3()
                value = Math.Round(value, 2)
                Me.lblBalance2.Text = Conversions.ToString(value)
                Me.txtSubTotal.Text = Conversions.ToString(Conversion.Val(Me.lblBalance2.Text))
                Me.Calc2()
                Me.Clear()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C72 RID: 11378 RVA: 0x001D778C File Offset: 0x001D598C
    Private Sub ButtonEB1_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Dish from temp_Stock_Store where Dish=@d1 and Qty <=0"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                frmCustomDialog9.ShowDialog()
            Else
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select Dish from Recipe where Dish=@d1"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    Me.dgw.Rows.Clear()
                    While ModClasses.rdr.Read()
                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                    End While
                    ModClasses.con.Close()
                    Try
                        For Each obj As Object In CType(Me.dgw.Rows, IEnumerable)
                            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                            sqlConnection.Open()
                            Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection)
                            sqlCommand.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                            Dim dataSet As DataSet = New DataSet()
                            sqlDataAdapter.Fill(dataSet)
                            Dim flag3 As Boolean = dataSet.Tables(0).Rows.Count > 0
                            If flag3 Then
                                Dim num As Decimal = Conversions.ToDecimal(dataSet.Tables(0).Rows(0)("Qty"))
                                Dim flag4 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) > Conversion.Val(num)
                                If flag4 Then
                                    frmCustomDialog13.ShowDialog()
                                    Return
                                End If
                            End If
                            sqlConnection.Close()
                        Next
                    Finally
                        Dim enumerator As IEnumerator
                        If TypeOf enumerator Is IDisposable Then
                            TryCast(enumerator, IDisposable).Dispose()
                        End If
                    End Try
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT Rate,Category,Discount FROM Dish WHERE DishName=@d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag5 As Boolean = ModClasses.rdr.Read()
                If flag5 Then
                    Me.txtRate_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtCategory_Food.Text = ModClasses.rdr.GetString(1)
                    Me.txtDiscountPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                End If
                Dim flag6 As Boolean = ModClasses.rdr IsNot Nothing
                If flag6 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag7 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag7 Then
                    ModClasses.con.Close()
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT VAT,ST,SC FROM Category WHERE CategoryName=@d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategory_Food.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag8 As Boolean = ModClasses.rdr.Read()
                If flag8 Then
                    Me.txtVATPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtServiceTaxPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Me.txtSCPer.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                End If
                Dim flag9 As Boolean = ModClasses.rdr IsNot Nothing
                If flag9 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag10 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag10 Then
                    ModClasses.con.Close()
                End If
                Me.Compute()
                Me.DataGridView5.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text), Me.txtCategory_Food.Text})
                Dim value As Double = Me.GrandTotal_Food4()
                value = Math.Round(value, 2)
                Me.lblBalance3.Text = Conversions.ToString(value)
                Me.txtGrandTotal3.Text = Conversions.ToString(Conversion.Val(Me.lblBalance3.Text))
                Me.Calc3()
                Me.fillCurrencyEB()
                Me.Clear()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C73 RID: 11379 RVA: 0x001D7EEC File Offset: 0x001D60EC
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Me.lblTableNo.Text = ""
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim expression As String = button.Text.Trim()
            Dim array As String() = Strings.Split(expression, vbCrLf, -1, CompareMethod.Binary)
            Me.lblTableNo.Text = array(0)
            Me.cmbGroup.Enabled = True
            Me.FillGroup()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C74 RID: 11380 RVA: 0x001D7F88 File Offset: 0x001D6188
    Public Sub Clear()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.btnMinus.Enabled = False
        Me.btnPlus.Enabled = False
        Me.btnCancel.Enabled = False
        Me.btnChangeRate.Enabled = False
        Me.btnChangeQty.Enabled = False
        Me.DataGridView1.ClearSelection()
    End Sub

    ' Token: 0x06002C75 RID: 11381 RVA: 0x001D80A0 File Offset: 0x001D62A0
    Public Sub Clear2()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.btnMinus1.Enabled = False
        Me.btnPlus1.Enabled = False
        Me.btnCancel1.Enabled = False
        Me.btnChangeRate1.Enabled = False
        Me.btnChangeQty1.Enabled = False
        Button12.Enabled = False
        Me.DataGridView3.ClearSelection()
    End Sub

    ' Token: 0x06002C76 RID: 11382 RVA: 0x001D81B8 File Offset: 0x001D63B8
    Public Sub Clear3()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.btnMinus2.Enabled = False
        Me.btnPlus2.Enabled = False
        Me.btnCancel2.Enabled = False
        Me.btnChangeRate2.Enabled = False
        Me.btnChangeQty2.Enabled = False
        Me.DataGridView4.ClearSelection()
    End Sub

    ' Token: 0x06002C77 RID: 11383 RVA: 0x001D82D0 File Offset: 0x001D64D0
    Public Sub Clear4()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.btnMinus3.Enabled = False
        Me.btnPlus3.Enabled = False
        Me.btnCancel3.Enabled = False
        Me.btnChangeRate3.Enabled = False
        Me.btnChangeQty3.Enabled = False
        Me.DataGridView5.ClearSelection()
    End Sub

    ' Token: 0x06002C78 RID: 11384 RVA: 0x001D83E8 File Offset: 0x001D65E8
    Public Sub Clear1()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.txtSCAmount.Text = ""
        Me.txtSCPer.Text = ""
        Me.txtTempDiscountPer.Text = ""
    End Sub

    ' Token: 0x06002C79 RID: 11385 RVA: 0x001D84E8 File Offset: 0x001D66E8
    Public Function GrandTotal_Food() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(12).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x06002C7A RID: 11386 RVA: 0x001D85C8 File Offset: 0x001D67C8
    Public Function GrandTotal_Food2() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(12).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x06002C7B RID: 11387 RVA: 0x001D86A8 File Offset: 0x001D68A8
    Public Function GrandTotal_Food3() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(12).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x06002C7C RID: 11388 RVA: 0x001D8788 File Offset: 0x001D6988
    Public Function GrandTotal_Food4() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(12).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x06002C7D RID: 11389 RVA: 0x001D8868 File Offset: 0x001D6A68
    Private Sub DataGridView1_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView1.MouseClick
        Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not Allowed", False) = 0
            If flag2 Then
                Me.btnPlus.Enabled = False
                Me.btnCancel.Enabled = False
                Me.btnChangeRate.Enabled = False
                Me.btnChangeQty.Enabled = False
                Me.btnMinus.Enabled = False
            Else
                Try
                    For Each obj As Object In Me.DataGridView1.SelectedRows
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.btnPlus.Enabled = True
                        Me.btnCancel.Enabled = True
                        Me.btnNotes.Enabled = True
                        Me.btnChangeRate.Enabled = True
                        Me.btnChangeQty.Enabled = True
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                        If flag3 Then
                            Me.btnMinus.Enabled = True
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06002C7E RID: 11390 RVA: 0x001D89C4 File Offset: 0x001D6BC4
    Private Sub btnPlus_Click(sender As Object, e As EventArgs) Handles btnPlus.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView1.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) + 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) + Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Dim value As Double = Me.GrandTotal_Food()
                    value = Math.Round(value, 2)
                    Me.lblBalance.Text = Conversions.ToString(value)
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus.Enabled = True
                    Else
                        Me.btnMinus.Enabled = False
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C7F RID: 11391 RVA: 0x001D8DB0 File Offset: 0x001D6FB0
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView1.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView1.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food()
            value = Math.Round(value, 2)
            Me.lblBalance.Text = Conversions.ToString(value)
            Me.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C80 RID: 11392 RVA: 0x001D8E88 File Offset: 0x001D7088
    Private Sub btnMinus_Click(sender As Object, e As EventArgs) Handles btnMinus.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView1.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus.Enabled = False
                        Exit For
                    End If
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) - 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) - Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) - Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) - Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) - Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) - Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Dim value As Double = Me.GrandTotal_Food()
                    value = Math.Round(value, 2)
                    Me.lblBalance.Text = Conversions.ToString(value)
                    Me.Clear1()
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Private Function GenerateMemberID() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 MemberID FROM Member ORDER BY MemberID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("MemberID")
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
    ' Token: 0x06002C81 RID: 11393 RVA: 0x001D9268 File Offset: 0x001D7468
    Private Sub auto()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT MAX(ID) FROM RestaurantPOS_OrderInfoKOT"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Connection = ModClasses.con
        Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
        If flag Then
            Dim num As Integer = 1
            Me.txtTicketID.Text = num.ToString()
            Me.lblTicketNo.Text = "KOT-" + num.ToString()
        Else
            Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
            Me.txtTicketID.Text = num.ToString()
            Me.lblTicketNo.Text = "KOT-" + num.ToString()
        End If
        ModClasses.cmd.Dispose()
        ModClasses.con.Close()
        ModClasses.con.Dispose()
    End Sub

    ' Token: 0x06002C82 RID: 11394 RVA: 0x001D9370 File Offset: 0x001D7570
    Private Sub btnChangeRate_Click(sender As Object, e As EventArgs) Handles btnChangeRate.Click
        Try
            frmChangeRate.lblSet.Text = "KOT"
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)
                frmChangeRate.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeRate.txtR.Text = Conversions.ToString(dataGridViewRow.Cells(14).Value)
            End If
            frmChangeRate.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C83 RID: 11395 RVA: 0x001D9464 File Offset: 0x001D7664
    Public Sub FillData()
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)
                Me.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtQty_Food.Text = Conversions.ToString(1)
                Me.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                Me.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                Me.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                Me.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                Me.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C84 RID: 11396 RVA: 0x001D9694 File Offset: 0x001D7894
    Public Sub FillData1()
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                Me.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtQty_Food.Text = Conversions.ToString(1)
                Me.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                Me.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                Me.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                Me.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                Me.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C85 RID: 11397 RVA: 0x001D98C4 File Offset: 0x001D7AC4
    Public Sub FillData2()
        Try
            Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView4.SelectedRows(0)
                Me.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtQty_Food.Text = Conversions.ToString(1)
                Me.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                Me.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                Me.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                Me.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                Me.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C86 RID: 11398 RVA: 0x001D9AF4 File Offset: 0x001D7CF4
    Public Sub FillData3()
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)
                Me.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtQty_Food.Text = Conversions.ToString(1)
                Me.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                Me.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                Me.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                Me.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                Me.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C87 RID: 11399 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtTotalAmt_Food_TextChanged(sender As Object, e As EventArgs) Handles txtTotalAmt_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C88 RID: 11400 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtDiscountAmount_Food_TextChanged(sender As Object, e As EventArgs) Handles txtDiscountAmount_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C89 RID: 11401 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtServiceTaxPer_Food_TextChanged(sender As Object, e As EventArgs) Handles txtServiceTaxPer_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8A RID: 11402 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtVATAmt_Food_TextChanged(sender As Object, e As EventArgs) Handles txtVATAmt_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8B RID: 11403 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtVATPer_Food_TextChanged(sender As Object, e As EventArgs) Handles txtVATPer_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8C RID: 11404 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtServiceTaxAmount_Food_TextChanged(sender As Object, e As EventArgs) Handles txtServiceTaxAmount_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8D RID: 11405 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtDiscountPer_Food_TextChanged(sender As Object, e As EventArgs) Handles txtDiscountPer_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8E RID: 11406 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtAmt_Food_TextChanged(sender As Object, e As EventArgs) Handles txtAmt_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C8F RID: 11407 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtQty_Food_TextChanged(sender As Object, e As EventArgs) Handles txtQty_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C90 RID: 11408 RVA: 0x001D9D24 File Offset: 0x001D7F24
    Private Sub txtRate_Food_TextChanged(sender As Object, e As EventArgs) Handles txtRate_Food.TextChanged
        Me.Compute()
    End Sub

    ' Token: 0x06002C91 RID: 11409 RVA: 0x001D9D30 File Offset: 0x001D7F30
    Public Sub Settle()
        Try

            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "insert into PosGrouping1 VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Not dataGridViewRow.IsNewRow
                        If flag2 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                            Dim flag3 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(13).Value, "", False)
                            If flag3 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d15", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)))
                            Dim flag4 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(15).Value, "", False)
                            If flag4 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d16", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(15).Value))
                            End If
                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(Col1),Col2,Sum(Col3),SUM(Col4),(Col5),Sum(Col6),(Col7),Sum(Col8),(Col9),Sum(Col10),Col11,sum(Col12),Sum(Col13),Col14,Col15,Col16 from PosGrouping1 group by Col1,Col2,Col5,Col7,Col9,Col11,col14,Col15,Col16 order by Col1", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView1.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView1.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13), ModClasses.rdr(14), ModClasses.rdr(15)})
                End While
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "delete from PosGrouping1"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                Me.DataGridView1.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C92 RID: 11410 RVA: 0x001DA428 File Offset: 0x001D8628
    Public Sub Settle1()
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "insert into PosGrouping VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Not dataGridViewRow.IsNewRow
                        If flag2 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                            Dim flag3 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(13).Value, "", False)
                            If flag3 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d14", Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value)))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d15", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)))
                            Dim flag4 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(16).Value, "", False)
                            If flag4 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d16", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(16).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d17", Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(15).Value)))

                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(Col1),Col2,Sum(Col3),SUM(Col4),(Col5),Sum(Col6),(Col7),Sum(Col8),(Col9),Sum(Col10),Col11,sum(Col12),Sum(Col13),Col14,Col15,RTRIM(col17),Col16 from PosGrouping group by Col1,Col2,Col5,Col7,Col9,Col11,col14,Col15,col17,Col16 order by Col1", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView3.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView3.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13), ModClasses.rdr(14), ModClasses.rdr(15), ModClasses.rdr(16)})
                End While
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "delete from PosGrouping"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                Me.DataGridView3.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C93 RID: 11411 RVA: 0x001DAB20 File Offset: 0x001D8D20
    Public Sub Settle2()
        Try
            Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "insert into PosGrouping VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Not dataGridViewRow.IsNewRow
                        If flag2 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                            Dim flag3 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(13).Value, "", False)
                            If flag3 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d15", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)))
                            Dim flag4 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(15).Value, "", False)
                            If flag4 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d16", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(15).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d17", Val(0))

                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(Col1),Col2,Sum(Col3),SUM(Col4),(Col5),Sum(Col6),(Col7),Sum(Col8),(Col9),Sum(Col10),Col11,sum(Col12),Sum(Col13),Col14,Col15,Col16,col17 from PosGrouping group by Col1,Col2,Col5,Col7,Col9,Col11,col14,Col15,Col16,col17 order by Col1", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView4.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView4.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13), ModClasses.rdr(14), ModClasses.rdr(15)})
                End While
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "delete from PosGrouping"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                Me.DataGridView4.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C94 RID: 11412 RVA: 0x001DB218 File Offset: 0x001D9418
    Public Sub Settle3()
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "insert into PosGrouping VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Not dataGridViewRow.IsNewRow
                        If flag2 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                            Dim flag3 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(13).Value, "", False)
                            If flag3 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d15", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)))
                            Dim flag4 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(15).Value, "", False)
                            If flag4 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d16", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(15).Value))
                            End If
                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT RTRIM(Col1),Col2,Sum(Col3),SUM(Col4),(Col5),Sum(Col6),(Col7),Sum(Col8),(Col9),Sum(Col10),Col11,sum(Col12),Sum(Col13),Col14,Col15,Col16 from PosGrouping group by Col1,Col2,Col5,Col7,Col9,Col11,col14,col15,col16 order by Col1", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView5.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView5.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13), ModClasses.rdr(14), ModClasses.rdr(15)})
                End While
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "delete from PosGrouping"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteNonQuery()
                ModClasses.con.Close()
                Me.DataGridView5.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C95 RID: 11413 RVA: 0x001DB910 File Offset: 0x001D9B10
    Private Sub btnSettle_Click(sender As Object, e As EventArgs) Handles btnSettle.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblTableNo.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please select table", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Me.DataGridView1.Rows.Count = 0
                If flag2 Then
                    MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Me.Settle()
                    Me.flpCategoriesKOT.Enabled = False
                    Me.flpItemsKOT.Enabled = False
                    Me.lblSet.Text = "Not Allowed"
                    Me.DataGridView1.ClearSelection()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C96 RID: 11414 RVA: 0x001DB9F8 File Offset: 0x001D9BF8
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblTableNo.Text, "", False) = 0
            If flag Then
                frmCustomDialog6.ShowDialog()
            Else
                Dim flag2 As Boolean = Me.DataGridView1.Rows.Count = 0
                If flag2 Then
                    MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                    Dim num As Integer = Me.DataGridView1.Rows.Count - 1
                    For i As Integer = 0 To num
                        Dim text As String = Conversions.ToString(Me.DataGridView1.Rows(i).Cells(0).Value)
                        Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView1.Rows(i).Cells(2).Value))
                        Dim flag3 As Boolean = Not dictionary.ContainsKey(text)
                        If flag3 Then
                            dictionary.Add(text, num2)
                        Else
                            Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                            Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                            Dim text2 As String = text
                            Dim key As String = text2
                            dictionary2(text2) = dictionary3(key) + num2
                        End If
                    Next
                    Try
                        For Each text3 As String In dictionary.Keys
                            Me.i2 = dictionary(text3)
                            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                            sqlConnection.Open()
                            Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_Store where Dish=@d1", sqlConnection)
                            sqlCommand.Parameters.AddWithValue("@d1", text3)
                            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                            Dim dataSet As DataSet = New DataSet()
                            sqlDataAdapter.Fill(dataSet)
                            sqlConnection.Close()
                            Dim flag4 As Boolean = dataSet.Tables(0).Rows.Count > 0
                            If flag4 Then
                                Me.i1 = Conversions.ToInteger(dataSet.Tables(0).Rows(0)("Qty"))
                                Dim flag5 As Boolean = Conversion.Val(Me.i2) > Conversion.Val(Me.i1)
                                If flag5 Then
                                    MessageBox.Show(String.Concat(New String() {"added qty. to grid are more than" & vbCrLf & "available qty. ", Conversions.ToString(Me.i1), " of item name '", text3, "'"}), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    Me.DataGridView1.ClearSelection()
                                    Me.Clear()
                                    Return
                                End If
                            End If
                        Next
                    Finally
                        Dim enumerator As Dictionary(Of String, Integer).KeyCollection.Enumerator
                        CType(enumerator, IDisposable).Dispose()
                    End Try
                    Try
                        For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select Dish from Recipe where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag6 As Boolean = ModClasses.rdr.Read()
                            If flag6 Then
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                Me.dgw.Rows.Clear()
                                While ModClasses.rdr.Read()
                                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                End While
                                ModClasses.con.Close()
                                Try
                                    For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                        Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                        sqlConnection2.Open()
                                        Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection2)
                                        sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                        Dim dataSet2 As DataSet = New DataSet()
                                        sqlDataAdapter2.Fill(dataSet2)
                                        Dim flag7 As Boolean = Me.DataGridView1.Rows.Count > 1
                                        Dim num6 As Integer
                                        If flag7 Then
                                            Dim num3 As Integer = Me.DataGridView1.RowCount - 2
                                            For j As Integer = 0 To num3
                                                Dim num4 As Integer = j + 1
                                                Dim num5 As Integer = Me.DataGridView1.RowCount - 1
                                                For k As Integer = num4 To num5
                                                    Dim flag8 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView1.Rows(j).Cells(0).Value, Me.DataGridView1.Rows(k).Cells(0).Value, False)
                                                    If flag8 Then
                                                        num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                    End If
                                                Next
                                            Next
                                        Else
                                            num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                        End If
                                        Dim flag9 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                        If flag9 Then
                                            Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                            Dim flag10 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                            If flag10 Then
                                                MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                Me.DataGridView1.ClearSelection()
                                                Me.Clear()
                                                Return
                                            End If
                                        End If
                                        sqlConnection2.Close()
                                    Next
                                Finally
                                    Dim enumerator3 As IEnumerator
                                    If TypeOf enumerator3 Is IDisposable Then
                                        TryCast(enumerator3, IDisposable).Dispose()
                                    End If
                                End Try
                            End If
                        Next
                    Finally
                        Dim enumerator2 As IEnumerator
                        If TypeOf enumerator2 Is IDisposable Then
                            TryCast(enumerator2, IDisposable).Dispose()
                        End If
                    End Try
                    Me.Settle()
                    Try
                        For Each obj3 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag11 As Boolean = ModClasses.rdr.Read()
                            If flag11 Then
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText3 As String = "Update Temp_Stock_store set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(2).Value))) + " where Dish=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText3)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                            End If
                        Next
                    Finally
                        Dim enumerator4 As IEnumerator
                        If TypeOf enumerator4 Is IDisposable Then
                            TryCast(enumerator4, IDisposable).Dispose()
                        End If
                    End Try
                    Try
                        For Each obj4 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText4 As String = "select Dish from Recipe where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText4)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag12 As Boolean = ModClasses.rdr.Read()
                            If flag12 Then
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                Me.dgw.Rows.Clear()
                                While ModClasses.rdr.Read()
                                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                End While
                                ModClasses.con.Close()
                                Try
                                    For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                        Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText5 As String = "Update Temp_Stock_RM set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                        ModClasses.cmd = New SqlCommand(cmdText5)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                        ModClasses.cmd.ExecuteReader()
                                        ModClasses.con.Close()
                                    Next
                                Finally
                                    Dim enumerator6 As IEnumerator
                                    If TypeOf enumerator6 Is IDisposable Then
                                        TryCast(enumerator6, IDisposable).Dispose()
                                    End If
                                End Try
                            End If
                        Next
                    Finally
                        Dim enumerator5 As IEnumerator
                        If TypeOf enumerator5 Is IDisposable Then
                            TryCast(enumerator5, IDisposable).Dispose()
                        End If
                    End Try
                    Me.auto()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText6 As String = String.Concat(New String() {"insert into RestaurantPOS_OrderInfoKOT( Id,TicketNo, BillDate, GrandTotal,tableNo,Operator,GroupName,TicketNote) Values (", Me.txtTicketID.Text, ",'", Me.lblTicketNo.Text, "',@d2,", Me.lblBalance.Text, ",@d1,@d3,@d4,@d5)"})
                    ModClasses.cmd = New SqlCommand(cmdText6)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblUser.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.cmbGroup.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText7 As String = String.Concat(New String() {"insert into TempRestaurantPOS_OrderInfoKOT( Id, TicketNo, BillDate, GrandTotal,tableNo,GroupName,Operator,TicketNote) Values (", Me.txtTicketID.Text, ",'", Me.lblTicketNo.Text, "',@d2,", Me.lblBalance.Text, ",@d1,@d3,@d4,@d5)"})
                    ModClasses.cmd = New SqlCommand(cmdText7)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbGroup.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.lblUser.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                    ModClasses.cmd = New SqlCommand(cmdText8)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Prepare()
                    Try
                        For Each obj6 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                            Dim flag13 As Boolean = Not dataGridViewRow6.IsNewRow
                            If flag13 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                                Dim flag14 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                If flag14 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                End If
                                Dim flag15 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                                If flag15 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value))
                                End If
                                ModClasses.cmd.ExecuteNonQuery()
                                ModClasses.cmd.Parameters.Clear()
                            End If
                        Next
                    Finally
                        Dim enumerator7 As IEnumerator
                        If TypeOf enumerator7 Is IDisposable Then
                            TryCast(enumerator7, IDisposable).Dispose()
                        End If
                    End Try
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText9 As String = "insert into TempRestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,T_Number,Category ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                    ModClasses.cmd = New SqlCommand(cmdText9)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Prepare()
                    Try
                        For Each obj7 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow7 As DataGridViewRow = CType(obj7, DataGridViewRow)
                            Dim flag16 As Boolean = Not dataGridViewRow7.IsNewRow
                            If flag16 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(1).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(2).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(3).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(4).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(5).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(6).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(7).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(8).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(9).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(10).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(11).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(12).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d14", Me.lblTableNo.Text)
                                Dim flag17 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow7.Cells(15).Value, "", False)
                                If flag17 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value))
                                End If
                                ModClasses.cmd.ExecuteNonQuery()
                                ModClasses.cmd.Parameters.Clear()
                            End If
                        Next
                    Finally
                        Dim enumerator8 As IEnumerator
                        If TypeOf enumerator8 Is IDisposable Then
                            TryCast(enumerator8, IDisposable).Dispose()
                        End If
                    End Try
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText10 As String = "Update R_Table set BkColor=@d2 where TableNo=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText10)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Color.Red.ToArgb())
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    Dim st As String = "added the new restaurant pos record having ticket no. '" + Me.lblTicketNo.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    Me.btnSave.Enabled = False
                    Me.Print()
                    Me.fillTableNo()
                    Me.FillGroup()
                    Me.Reset()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C97 RID: 11415 RVA: 0x001DD27C File Offset: 0x001DB47C
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C98 RID: 11416 RVA: 0x001DD2E4 File Offset: 0x001DB4E4
    Public Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "Select Count(TicketNo) from TempRestaurantPOS_OrderInfoKOT where TableNo=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.str2 = Conversions.ToInteger(ModClasses.rdr.GetValue(0))
                Dim flag2 As Boolean = Conversion.Val(Me.str2) = 1.0
                If flag2 Then
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = "Update R_Table set BkColor=@d2 where TableNo=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Color.LightGreen.ToArgb())
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                End If
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText3 As String = "delete from TempRestaurantPOS_OrderInfoKOT where TicketNo=@d1"
            ModClasses.cmd = New SqlCommand(cmdText3)
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTicketNo.Text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            Dim flag4 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag4 Then
                ModClasses.con.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText4 As String = If(("delete from RestaurantPOS_OrderInfoKOT where ID=" + Me.txtTicketID.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText4)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag5 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag5 Then
                ModClasses.con.Close()
            End If
            Dim flag6 As Boolean = num > 0
            If flag6 Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText5 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText5)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag7 As Boolean = ModClasses.rdr.Read()
                        If flag7 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText6 As String = "Update Temp_Stock_store set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))) + " where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText6)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Try
                    For Each obj2 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText7 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText7)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag8 As Boolean = ModClasses.rdr.Read()
                        If flag8 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj3 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText8 As String = "Update Temp_Stock_RM set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value))) + " where ProductID=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText8)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value)))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                Next
                            Finally
                                Dim enumerator3 As IEnumerator
                                If TypeOf enumerator3 Is IDisposable Then
                                    TryCast(enumerator3, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                Dim st As String = "deleted the restaurant pos record having ticket no. '" + Me.lblTicketNo.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.fillTableNo()
                Me.FillGroup()
                Me.Reset()
            Else
                MessageBox.Show("No record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset()
            End If
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C99 RID: 11417 RVA: 0x001DDADC File Offset: 0x001DBCDC
    Public Sub DeleteRecord1()
        Try
            Dim num As Integer = Me.lvTable.CheckedItems.Count - 1
            Dim text As String = ""
            Dim text2 As String = ""

            For i As Integer = 0 To num
                Label70.Text = Me.lvTable.CheckedItems(i).Text
                text2 += String.Format("'{0}',", Me.lvTable.CheckedItems(i).SubItems(1).Text)
            Next
            ModClasses.con.Open()
            Dim cmdText As String = "delete from TempRestaurantPOS_OrderInfoKOT where TableNo=" + Label70.Text
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()
            ModClasses.con.Open()
            Dim cmdText1 As String = "delete from TempRestaurantPOS_OrderedProductKOT where T_Number=" + Label70.Text
            ModClasses.cmd = New SqlCommand(cmdText1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()






            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText6 As String = "Update R_Table set BkColor=@d1 where TableNo=@d2"
            ModClasses.cmd = New SqlCommand(cmdText6)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            ModClasses.cmd.Parameters.AddWithValue("@d1", "-7278960")
            ModClasses.cmd.Parameters.AddWithValue("@d2", Label70.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()

            MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Me.fillTableNo()
            Me.Reset1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    Public NewTable As String

    Public Sub SwitchTable()
        Try



            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText6 As String = "Update TempRestaurantPOS_OrderedProductKOT set T_Number=@d1 where T_Number=@d2"
            ModClasses.cmd = New SqlCommand(cmdText6)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            ModClasses.cmd.Parameters.AddWithValue("@d1", NewTable)
            ModClasses.cmd.Parameters.AddWithValue("@d2", Label70.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()
            con.Close()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText61 As String = "Update TempRestaurantPOS_OrderInfoKOT set TableNo=@d1 where TableNo=@d2"
            ModClasses.cmd = New SqlCommand(cmdText61)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            ModClasses.cmd.Parameters.AddWithValue("@d1", NewTable)
            ModClasses.cmd.Parameters.AddWithValue("@d2", Label70.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText66 As String = "Update R_Table set BkColor=@d1 where TableNo=@d2"
            ModClasses.cmd = New SqlCommand(cmdText66)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            ModClasses.cmd.Parameters.AddWithValue("@d1", "-7278960")
            ModClasses.cmd.Parameters.AddWithValue("@d2", Label70.Text)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()

            con.Close()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText661 As String = "Update R_Table set BkColor=@d1 where TableNo=@d2"
            ModClasses.cmd = New SqlCommand(cmdText661)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            ModClasses.cmd.Parameters.AddWithValue("@d1", "-65536")
            ModClasses.cmd.Parameters.AddWithValue("@d2", NewTable)
            ModClasses.cmd.ExecuteNonQuery()
            ModClasses.cmd.Parameters.Clear()

            MessageBox.Show("تم النقل", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Me.fillTableNo()
            Me.Reset1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C9A RID: 11418 RVA: 0x001DDC50 File Offset: 0x001DBE50
    Public Sub DeleteRecord2()
        Try
            ModClasses.con.Open()
            Dim cmdText As String = If(("delete from RestaurantPOS_BillingInfoTA where ID=" + Me.txtBillID1.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag Then
                ModClasses.con.Close()
            End If
            Dim flag2 As Boolean = num > 0
            If flag2 Then
                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag3 As Boolean = ModClasses.rdr.Read()
                        If flag3 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText3 As String = "Update Temp_Stock_store set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))) + " where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText3)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Try
                    For Each obj2 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag4 As Boolean = ModClasses.rdr.Read()
                        If flag4 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj3 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText5 As String = "Update Temp_Stock_RM set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value))) + " where ProductID=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText5)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value)))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                Next
                            Finally
                                Dim enumerator3 As IEnumerator
                                If TypeOf enumerator3 Is IDisposable Then
                                    TryCast(enumerator3, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                ModFunc.LedgerDelete(Me.lblBillNo1.Text, "Restaurant POS(Takeaway)")
                '	 ' ModFunc.MemberLedgerDelete(Me.lblBillNo1.Text, "Paid for takeaway bill")
                Dim st As String = "deleted the restaurant pos(takeaway) record having bill no. '" + Me.lblBillNo1.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset2()
                Me.Reset2()
            Else
                MessageBox.Show("No record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset2()
            End If
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C9B RID: 11419 RVA: 0x001DE25C File Offset: 0x001DC45C
    Public Sub DeleteRecord3()
        Try
            ModClasses.con.Open()
            Dim cmdText As String = If(("delete from RestaurantPOS_BillingInfoHD where ID=" + Me.txtBillID2.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag Then
                ModClasses.con.Close()
            End If
            Dim flag2 As Boolean = num > 0
            If flag2 Then
                Try
                    For Each obj As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag3 As Boolean = ModClasses.rdr.Read()
                        If flag3 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText3 As String = "Update Temp_Stock_store set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))) + " where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText3)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Try
                    For Each obj2 As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag4 As Boolean = ModClasses.rdr.Read()
                        If flag4 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj3 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText5 As String = "Update Temp_Stock_RM set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value))) + " where ProductID=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText5)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value)))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                Next
                            Finally
                                Dim enumerator3 As IEnumerator
                                If TypeOf enumerator3 Is IDisposable Then
                                    TryCast(enumerator3, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                ModFunc.LedgerDelete(Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)")
                '	 ' ModFunc.MemberLedgerDelete(Me.lblBillNo2.Text, "Paid for home delivery bill")
                Dim st As String = "deleted the restaurant pos(takeaway) record having bill no. '" + Me.lblBillNo2.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset3()
                Me.Reset3()
            Else
                MessageBox.Show("No record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset3()
            End If
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C9C RID: 11420 RVA: 0x001DE868 File Offset: 0x001DCA68
    Public Sub DeleteRecord4()
        Try
            ModClasses.con.Open()
            Dim cmdText As String = If(("delete from RestaurantPOS_BillingInfoEB where ID=" + Me.txtBillID3.Text), "")
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag Then
                ModClasses.con.Close()
            End If
            Dim flag2 As Boolean = num > 0
            If flag2 Then
                Try
                    For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag3 As Boolean = ModClasses.rdr.Read()
                        If flag3 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText3 As String = "Update Temp_Stock_store set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))) + " where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText3)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Try
                    For Each obj2 As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag4 As Boolean = ModClasses.rdr.Read()
                        If flag4 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj3 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText5 As String = "Update Temp_Stock_RM set Qty=Qty + " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value))) + " where ProductID=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText5)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value)))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                Next
                            Finally
                                Dim enumerator3 As IEnumerator
                                If TypeOf enumerator3 Is IDisposable Then
                                    TryCast(enumerator3, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                ModFunc.LedgerDelete(Me.lblBillNo3.Text, "Restaurant POS(Express Billing)")
                ' ModFunc.MemberLedgerDelete(Me.lblBillNo3.Text, "Paid for express billing")
                Dim st As String = "deleted the restaurant pos(express billing) record having bill no. '" + Me.lblBillNo3.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset4()
                Me.Reset4()
            Else
                MessageBox.Show("No record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset4()
            End If
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002C9D RID: 11421 RVA: 0x001DEE74 File Offset: 0x001DD074
    Public Sub PrintFunc1()
        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlConnection.Open()
        ModClasses.adp = New SqlDataAdapter()
        ModClasses.adp.SelectCommand = New SqlCommand("SELECT DISTINCT RTRIM(Kitchen.Kitchenname) FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductKOT ON Category.CategoryName = RestaurantPOS_OrderedProductKOT.Category INNER JOIN RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where TicketNo='" + Me.lblTicketNo.Text + "'", sqlConnection)
        ModClasses.ds = New DataSet("ds")
        ModClasses.adp.Fill(ModClasses.ds)
        Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        Me.CBox.Items.Clear()
        Try
            For Each obj As Object In dataTable.Rows
                Dim dataRow As DataRow = CType(obj, DataRow)
                Me.CBox.Items.Add(dataRow(0).ToString())
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        Try
            For Each value As Object In Me.CBox.Items
                Dim value2 As String = Conversions.ToString(value)
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                Dim rptRestaurantPOSKOTInvoice_Kitchen As rptRestaurantPOSKOTInvoice_Kitchen = New rptRestaurantPOSKOTInvoice_Kitchen()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT distinct TicketNote,SCper,SCAmount, RestaurantPOS_OrderedProductKOT.OP_ID,RestaurantPOS_OrderedProductKOT.Notes,Operator,GroupName, RestaurantPOS_OrderedProductKOT.TicketID, RestaurantPOS_OrderedProductKOT.Dish, RestaurantPOS_OrderedProductKOT.VATPer,RestaurantPOS_OrderedProductKOT.VATAmount, RestaurantPOS_OrderedProductKOT.STPer, RestaurantPOS_OrderedProductKOT.STAmount, RestaurantPOS_OrderedProductKOT.DiscountPer, RestaurantPOS_OrderedProductKOT.DiscountAmount,RestaurantPOS_OrderedProductKOT.Rate, RestaurantPOS_OrderedProductKOT.Quantity, RestaurantPOS_OrderedProductKOT.Amount, RestaurantPOS_OrderedProductKOT.TotalAmount,RestaurantPOS_OrderInfoKOT.ID, RestaurantPOS_OrderInfoKOT.TicketNo,RestaurantPOS_OrderInfoKOT.TableNo, RestaurantPOS_OrderInfoKOT.BillDate, RestaurantPOS_OrderInfoKOT.GrandTotal FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductKOT ON Category.CategoryName = RestaurantPOS_OrderedProductKOT.Category INNER JOIN RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where TicketNo='" + Me.lblTicketNo.Text + "' and KitchenName=@d1"
                sqlCommand.Parameters.AddWithValue("@d1", value2)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderInfoKOT")
                sqlDataAdapter.Fill(dataSet, "Category")
                sqlDataAdapter.Fill(dataSet, "Kitchen")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductKOT")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                rptRestaurantPOSKOTInvoice_Kitchen.SetDataSource(dataSet)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(Printer) from Kitchen where KitchenName=@d1 and IsEnabled='Yes'"
                ModClasses.cmd.Parameters.AddWithValue("@d1", value2)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.s1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    rptRestaurantPOSKOTInvoice_Kitchen.PrintOptions.PrinterName = Me.s1
                    rptRestaurantPOSKOTInvoice_Kitchen.PrintToPrinter(1, False, 0, 0)
                End If
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
                rptRestaurantPOSKOTInvoice_Kitchen.Close()
                rptRestaurantPOSKOTInvoice_Kitchen.Dispose()
            Next
        Finally
            Dim enumerator2 As IEnumerator
            If TypeOf enumerator2 Is IDisposable Then
                TryCast(enumerator2, IDisposable).Dispose()
            End If
        End Try
    End Sub

    ' Token: 0x06002C9E RID: 11422 RVA: 0x001DF1FC File Offset: 0x001DD3FC
    Public Sub PrintFunc2()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSKOTInvoice As rptRestaurantPOSKOTInvoice = New rptRestaurantPOSKOTInvoice()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = "SELECT TicketNote,SCPer,SCAmount,RestaurantPOS_OrderedProductKOT.OP_ID,RestaurantPOS_OrderedProductKOT.Notes,Operator,GroupName, RestaurantPOS_OrderedProductKOT.TicketID, RestaurantPOS_OrderedProductKOT.Dish, RestaurantPOS_OrderedProductKOT.VATPer,RestaurantPOS_OrderedProductKOT.VATAmount, RestaurantPOS_OrderedProductKOT.STPer, RestaurantPOS_OrderedProductKOT.STAmount, RestaurantPOS_OrderedProductKOT.DiscountPer, RestaurantPOS_OrderedProductKOT.DiscountAmount,RestaurantPOS_OrderedProductKOT.Rate, RestaurantPOS_OrderedProductKOT.Quantity, RestaurantPOS_OrderedProductKOT.Amount, RestaurantPOS_OrderedProductKOT.TotalAmount,RestaurantPOS_OrderInfoKOT.ID, RestaurantPOS_OrderInfoKOT.TicketNo,RestaurantPOS_OrderInfoKOT.TableNo, RestaurantPOS_OrderInfoKOT.BillDate, RestaurantPOS_OrderInfoKOT.GrandTotal FROM RestaurantPOS_OrderedProductKOT INNER JOIN  RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where RestaurantPOS_OrderInfoKOT.TicketNo='" + Me.lblTicketNo.Text + "'"
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderInfoKOT")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductKOT")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSKOTInvoice.SetDataSource(dataSet)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType='Ticket Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSKOTInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSKOTInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSKOTInvoice.Close()
        rptRestaurantPOSKOTInvoice.Dispose()

    End Sub

    ' Token: 0x06002C9F RID: 11423 RVA: 0x001DF3C0 File Offset: 0x001DD5C0
    Public Sub Print()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K4.Text, "Yes", False) = 0
            If flag Then
                Me.PrintFunc2()
            End If
            Me.PrintFunc1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CA0 RID: 11424 RVA: 0x001DF434 File Offset: 0x001DD634
    Public Sub FillGroup()
        Me.cmbGroup.Text = ""
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = New SqlCommand("Select distinct RTRIM(GroupName) from TempRestaurantPOS_OrderInfoKOT where TableNo=@d1 order by 1", ModClasses.con)
        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Me.cmbGroup.Items.Clear()
        While ModClasses.rdr.Read()
            Me.cmbGroup.Items.Add(RuntimeHelpers.GetObjectValue(ModClasses.rdr(0)))
        End While
        ModClasses.con.Close()
    End Sub

    ' Token: 0x06002CA1 RID: 11425 RVA: 0x001DF500 File Offset: 0x001DD700
    Public Sub Reset()
        Me.DataGridView1.Rows.Clear()
        Me.Clear()
        Me.btnSave.Enabled = True
        Me.btnDelete.Enabled = False
        Me.lblTableNo.Text = ""
        Me.flpCategoriesKOT.Enabled = True
        Me.flpItemsKOT.Enabled = True
        Me.btnPrint.Enabled = False
        Me.lblSet.Text = ""
        Me.lblBalance.Text = "0.00"
        Me.lblTicketNo.Text = ""
        Me.btnSettle.Enabled = True
        Me.btnNotes.Enabled = True
        Me.btnPlus.Enabled = False
        Me.btnMinus.Enabled = False
        Me.btnCancel.Enabled = False
        Me.btnChangeQty.Enabled = False
        Me.btnChangeRate.Enabled = False
        Me.cmbGroup.Text = ""
        Me.cmbGroup.Enabled = True
        Me.btnKOTUpdate.Enabled = False
        Me.lblMemberID.Text = ""
        Me.s1 = ""
        Me.s2 = ""
        Me.s3 = ""
        Me.txtNotes.Text = ""
        Me.txtItemsKOT.Text = ""
        Me.auto()
        Me.fillTableNo()
        Button13.Enabled = True
        reload_data()
    End Sub

    ' Token: 0x06002CA2 RID: 11426 RVA: 0x001DF693 File Offset: 0x001DD893
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub

    ' Token: 0x06002CA3 RID: 11427 RVA: 0x001DF6AF File Offset: 0x001DD8AF
    Private Sub btnNewTicket_Click(sender As Object, e As EventArgs) Handles btnNewTicket.Click
        Me.Reset()
    End Sub

    ' Token: 0x06002CA4 RID: 11428 RVA: 0x001DF6BC File Offset: 0x001DD8BC
    Private Sub btn1f_Click(sender As Object, e As EventArgs) Handles btn1f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(1)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(1)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CA5 RID: 11429 RVA: 0x001DF774 File Offset: 0x001DD974
    Private Sub btn2f_Click(sender As Object, e As EventArgs) Handles btn2f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(2)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(2)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CA6 RID: 11430 RVA: 0x001DF82C File Offset: 0x001DDA2C
    Private Sub btn3f_Click(sender As Object, e As EventArgs) Handles btn3f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(3)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(3)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CA7 RID: 11431 RVA: 0x001DF8E4 File Offset: 0x001DDAE4
    Private Sub btn4f_Click(sender As Object, e As EventArgs) Handles btn4f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(4)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(4)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CA8 RID: 11432 RVA: 0x001DF99C File Offset: 0x001DDB9C
    Private Sub btn5f_Click(sender As Object, e As EventArgs) Handles btn5f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(5)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(5)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CA9 RID: 11433 RVA: 0x001DFA54 File Offset: 0x001DDC54
    Private Sub btn6f_Click(sender As Object, e As EventArgs) Handles btn6f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(6)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(6)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CAA RID: 11434 RVA: 0x001DFB0C File Offset: 0x001DDD0C
    Private Sub btn7f_Click(sender As Object, e As EventArgs) Handles btn7f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(7)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(7)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CAB RID: 11435 RVA: 0x001DFBC4 File Offset: 0x001DDDC4
    Private Sub btn8f_Click(sender As Object, e As EventArgs) Handles btn8f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(8)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(8)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CAC RID: 11436 RVA: 0x001DFC7C File Offset: 0x001DDE7C
    Private Sub btn9f_Click(sender As Object, e As EventArgs) Handles btn9f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash.Text) = 0.0
            If flag2 Then
                Me.txtCash.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(9)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash.Text = Convert.ToString(9)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CAD RID: 11437 RVA: 0x001DFD38 File Offset: 0x001DDF38
    Private Sub btnDotf_Click(sender As Object, e As EventArgs) Handles btnDotf.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim num As Integer = 0
            Dim num2 As Integer = Me.txtCash.Text.Length - 1
            Dim flag2 As Boolean = Me.sign_Indicator <> 1
            If flag2 Then
                Dim num3 As Integer = num2
                For i As Integer = 0 To num3
                    Dim c As Char = Me.txtCash.Text(i)
                    Dim flag3 As Boolean = c = "."c
                    If flag3 Then
                        num = 1
                    End If
                Next
                Dim flag4 As Boolean = num <> 1
                If flag4 Then
                    Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(".")
                End If
            End If
        End If
    End Sub

    ' Token: 0x06002CAE RID: 11438 RVA: 0x001DFDF4 File Offset: 0x001DDFF4
    Public Sub Calc()
        Dim joo, joo2 As Double
        joo = 0
        joo2 = 0
        Dim flag As Boolean = Me.DataGridView2.Rows.Count > 0
        If flag Then
            Try
                For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(Me.txtKOTDiscPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)
                    dataGridViewRow.Cells(6).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) / 100.0, 2)
                    joo = joo + dataGridViewRow.Cells(2).Value
                    dataGridViewRow.Cells(8).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(10).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(12).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(13).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.subtotal.Text = Conversions.ToString(joo)
            joo2 = Me.GrandTotal_Food1()

            Me.txtGrandTotal.Text = Val(joo2) - Val(TextBox14.Text)
            Dim num As Double = Conversion.Val(Me.txtCash.Text) - Conversion.Val(Me.txtGrandTotal.Text)
            num = Math.Round(num, 2)
            Dim flag2 As Boolean = num < 0.0
            If flag2 Then
                Me.txtChange.Text = ""
            Else
                Me.txtChange.Text = Conversions.ToString(num)
            End If
        End If
    End Sub


    ' Token: 0x06002CAF RID: 11439 RVA: 0x001E01C4 File Offset: 0x001DE3C4
    Public Sub Calc10()
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)



                    dataGridViewRow.Cells(4).Value += Math.Round(Conversion.Val(Me.txtTADiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)


                    dataGridViewRow.Cells(5).Value += Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)



                    dataGridViewRow.Cells(7).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(9).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(11).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.txtSubTotal1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Dim value As Double = Conversion.Val(Me.txtParcelCharges.Text) + Conversion.Val(Me.txtSubTotal1.Text)
            value = Math.Round(value, 2)
            Me.txtGrandTotal1.Text = Conversions.ToString(value)
            Dim num As Double = Conversion.Val(Me.txtCash1.Text) - Conversion.Val(Me.txtGrandTotal1.Text)
            num = Math.Round(num, 2)
            Dim flag As Boolean = num < 0.0
            If flag Then
                Me.txtChange1.Text = ""
            Else
                Me.txtChange1.Text = Conversions.ToString(num)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub






    ' Token: 0x06002CAF RID: 11439 RVA: 0x001E01C4 File Offset: 0x001DE3C4
    Public Sub Calc1()
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)


                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    If state.Text = "total" Then
                        If Not Val(dataGridViewRow.Cells(18).Value) = 0 Then
                            dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)) + Val(dataGridViewRow.Cells(18).Value), 2)


                            dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)
                        Else

                            dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)


                            dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)

                        End If
                    ElseIf state.Text = "add items" Then

                        dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)


                        dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)

                    End If
                    dataGridViewRow.Cells(7).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(9).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(11).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)), 2)
                Next
                state.Text = ""
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.txtSubTotal1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            'Dim aaa As Double = Math.Round(Conversion.Val(Me.lblBalance1.Text) * Conversion.Val(Me.txtTADiscountPer.Text) / 100.0, 2)
            Dim value As Double = (Conversion.Val(Me.txtDeliveryCharges.Text) + Conversion.Val(Me.txtSubTotal1.Text))
            'value = Math.Round(value, 2) - aaa
            Me.txtGrandTotal1.Text = Conversions.ToString(value)
            Dim num As Double = Conversion.Val(Me.txtCash1.Text) - Conversion.Val(Me.txtGrandTotal1.Text)
            num = Math.Round(num, 2)
            Dim flag As Boolean = num < 0.0
            If flag Then
                Me.txtChange1.Text = ""
            Else
                Me.txtChange1.Text = Conversions.ToString(num)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CB0 RID: 11440 RVA: 0x001E060C File Offset: 0x001DE80C
    Public Sub Calc2()
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtHDDiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)
                    dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(7).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(9).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(11).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance2.Text = Conversions.ToString(Me.GrandTotal_Food3())
            Me.txtSubTotal.Text = Conversions.ToString(Me.GrandTotal_Food3())
            Dim value As Double = Conversion.Val(Me.txtSubTotal.Text) + Conversion.Val(Me.txtDeliveryCharges.Text) - Conversion.Val(Me.TextBox8.Text)
            value = Math.Round(value, 2)
            Me.txtGrandTotal2.Text = Conversions.ToString(value)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CB1 RID: 11441 RVA: 0x001E09EC File Offset: 0x001DEBEC
    Public Sub Calc3()
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtEBDiscountPer.Text) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)
                        dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)
                        dataGridViewRow.Cells(7).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / 100.0, 2)
                        dataGridViewRow.Cells(9).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / 100.0, 2)
                        dataGridViewRow.Cells(11).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / 100.0, 2)
                        dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)), 2)
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Me.txtGrandTotal3.Text = Conversions.ToString(Me.GrandTotal_Food4())
                Me.lblBalance3.Text = Conversions.ToString(Me.GrandTotal_Food4())
                Dim num As Double = Conversion.Val(Me.txtCash3.Text) - Conversion.Val(Me.txtGrandTotal3.Text)
                num = Math.Round(num, 2)
                Dim flag2 As Boolean = num < 0.0
                If flag2 Then
                    Me.txtChange3.Text = "0.00"
                Else
                    Me.txtChange3.Text = Conversions.ToString(num)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CB2 RID: 11442 RVA: 0x001E0E14 File Offset: 0x001DF014
    Private Sub btn0f_Click(sender As Object, e As EventArgs) Handles btn0f.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash.Text = Me.txtCash.Text + Convert.ToString(0)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash.Text = Convert.ToString(0)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CB3 RID: 11443 RVA: 0x001E0E98 File Offset: 0x001DF098
    Private Sub btnXf_Click(sender As Object, e As EventArgs) Handles btnXf.Click
        Dim flag As Boolean = Not Me.txtCash.[ReadOnly]
        If flag Then
            Me.s = Me.txtCash.Text
            Dim length As Integer = Me.s.Length
            Dim num As Integer = length - 2
            For i As Integer = 0 To num
                Dim ptr As String = Me.x
                Me.x = ptr + Conversions.ToString(Me.s(i))
            Next
            Me.txtCash.Text = Me.x
            Me.x = ""
        End If
    End Sub

    ' Token: 0x06002CB4 RID: 11444 RVA: 0x001E0F28 File Offset: 0x001DF128
    Private Sub btnSave1_Click(sender As Object, e As EventArgs) Handles btnSave1.Click
        Try
            If frmLogin.UserType.Text = "Cashier" Then
                dis.Enabled = False
                disres.Enabled = False
            End If
        Catch ex As Exception

        End Try

        Try
            Dim flag As Boolean = Me.DataGridView2.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.lblPaymentMode.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtCash.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter cash", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtCash.Focus()
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "Credit Customer", False) <> 0
                        If flag4 Then
                            Dim flag5 As Boolean = Conversion.Val(Me.txtGrandTotal.Text) > Conversion.Val(Me.txtCash.Text)
                            If flag5 Then
                                MessageBox.Show("cash can not be less than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Return
                            End If
                        End If
                        Dim flag6 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "RPOS Card", False) = 0
                        If flag6 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag7 As Boolean = ModClasses.rdr.Read()
                            If flag7 Then
                                Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                            Else
                                Me.a = 0D
                            End If
                            ModClasses.con.Close()
                            Dim flag8 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)
                            If flag8 Then
                                MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Return
                            End If
                        End If

                        Try
                            For Each obj3 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                                Dim dataGridViewRow2 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText22 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText22)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag11 As Boolean = ModClasses.rdr.Read()
                                If flag11 Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText33 As String = "Update Temp_Stock_store set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(3).Value))) + " where Dish=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText33)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                End If
                            Next
                        Finally
                            Dim enumerator4 As IEnumerator
                            If TypeOf enumerator4 Is IDisposable Then
                                TryCast(enumerator4, IDisposable).Dispose()
                            End If
                        End Try

                        Me.auto2()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoTA( Id,BillNo, BillDate,SubTotal, GrandTotal,Cash,Change,Operator,PaymentMode,ExchangeRate,CurrencyCode,TADiscountPer,DiscountReason,Member_ID,PhoneNo,dismon,empid,empname) Values (", Me.txtBillID1.Text, ",@d0,@d1,", Me.subtotal.Text, ",", Me.txtGrandTotal.Text, ",", Conversions.ToString(Conversion.Val(Me.txtCash.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtChange.Text)), ",@d2,@d3,", Conversions.ToString(Conversion.Val(Me.txtExchangeRate.Text)), ",@d4,", Conversions.ToString(Conversion.Val(Me.txtKOTDiscPer.Text)), ",@d5,@d6,@d7,@d8,@d9,@d10)"})
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Parameters.AddWithValue("@d0", "KOT-" &txtBillID1.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblPaymentMode.Text)
                        Dim flag9 As Boolean = Operators.CompareString(Me.lblCurrencyValKOT.Text, "", False) <> 0
                        If flag9 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.lblCurrencyValKOT.Text)
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.str)
                        End If
                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtKOTDiscountReason.Text)
                        Dim flag10 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                        If flag10 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d6", "0")
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Me.lblMemberID.Text)
                        End If
                        ModClasses.cmd.Parameters.AddWithValue("@d7", Me.custphone1.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d8", Me.TextBox14.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d9", Me.embid.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d10", Me.empname.Text)

                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText3 As String = "insert into RestaurantPOS_OrderedProductBillTA(BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Category,paycost) VALUES (" + Me.txtBillID1.Text + ",@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                        ModClasses.cmd = New SqlCommand(cmdText3)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Prepare()
                        Try
                            For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                                Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                Dim flag11 As Boolean = Not dataGridViewRow.IsNewRow
                                If flag11 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value)))
                                    Dim flag12 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(16).Value, "", False)
                                    If flag12 Then
                                        ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                    Else
                                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(16).Value))
                                    End If
                                    ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value))

                                    ModClasses.cmd.ExecuteNonQuery()
                                    ModClasses.cmd.Parameters.Clear()
                                End If
                            Next
                        Finally
                            Dim enumerator As IEnumerator
                            If TypeOf enumerator Is IDisposable Then
                                TryCast(enumerator, IDisposable).Dispose()
                            End If
                        End Try
                        ModClasses.con.Close()
                        Dim st As String = "added the new restaurant pos record having bill no. '" + Me.lblBillNo1.Text + "'"
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "Delete from TempRestaurantPOS_OrderInfoKOT where TableNo=@d1 and GroupName=@d2"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Prepare()
                        Try
                            For Each obj2 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                                Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                Dim flag13 As Boolean = Not dataGridViewRow2.IsNewRow
                                If flag13 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                                    ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(14).Value))
                                    ModClasses.cmd.ExecuteNonQuery()
                                    ModClasses.cmd.Parameters.Clear()
                                End If
                            Next
                        Finally
                            Dim enumerator2 As IEnumerator
                            If TypeOf enumerator2 Is IDisposable Then
                                TryCast(enumerator2, IDisposable).Dispose()
                            End If
                        End Try
                        ModClasses.con.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Try
                            For Each obj3 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                                Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                Dim cmdText5 As String = "Select Count(TableNo) from TempRestaurantPOS_OrderInfoKOT where TableNo=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText5)
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag14 As Boolean = ModClasses.rdr.Read()
                                If flag14 Then
                                    Me.str2 = Conversions.ToInteger(ModClasses.rdr.GetValue(0))
                                    Dim flag15 As Boolean = Conversion.Val(Me.str2) <= 0.0
                                    If flag15 Then
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText6 As String = "Update R_Table set BkColor=@d1 where TableNo=@d2"
                                        ModClasses.cmd = New SqlCommand(cmdText6)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Prepare()
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", "-7278960")
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                        ModClasses.cmd.ExecuteNonQuery()
                                        ModClasses.cmd.Parameters.Clear()
                                    End If
                                End If
                            Next
                        Finally
                            Dim enumerator3 As IEnumerator
                            If TypeOf enumerator3 Is IDisposable Then
                                TryCast(enumerator3, IDisposable).Dispose()
                            End If
                        End Try
                        ModClasses.con.Close()
                        Me.GetTransID()
                        Dim flag16 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "كاش", False) = 0
                        If flag16 Then
                            ModFunc.LedgerSave(DateTime.Today, "Cash Account", Me.lblBillNo1.Text, "Restaurant POS", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                        Else
                            Dim flag17 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode.Text, "Debit Card", False) = 0
                            If flag17 Then
                                ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo1.Text, "Restaurant POS", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                            Else
                                Dim flag18 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "RPOS Card", False) = 0
                                If flag18 Then
                                    ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo1.Text, "Restaurant POS", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                    ModFunc.MemberLedgerSave(DateTime.Today, CInt(Math.Round(Conversion.Val(Me.txtTransID.Text))), Me.lblBillNo1.Text, "Paid for dine in billing", New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                Else
                                    ModFunc.LedgerSave(DateTime.Today, "Wallet Account", Me.lblBillNo1.Text, "Restaurant POS", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                End If
                            End If
                        End If
                        Me.btnSave1.Enabled = False
                        Dim flag19 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "كاش", False) = 0 And Operators.CompareString(Me.txtCashDrawer.Text, "Enabled", False) = 0 And Conversion.Val(Me.txtCash.Text) > 0.0
                        If flag19 Then
                            Me.OpenCashdrawer()
                        End If
                        Me.lblPrintMode.Text = "Final Bill"
                        Type = "Table"
                        Me.Print2()

                        Me.fillTableNo()
                        Me.Reset1()
                        Reset2()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CB5 RID: 11445 RVA: 0x001E1EB4 File Offset: 0x001E00B4
    Public Sub Print1()
        ' The following expression was wrapped in a checked-statement
        Try
            Dim rptRestaurantPOSTemp_FinalBillKOTInvoice As rptRestaurantPOSTemp_FinalBillKOTInvoice = New rptRestaurantPOSTemp_FinalBillKOTInvoice()

            Dim flag As Boolean = Me.DataGridView2.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPrintMode.Text, "Final Bill", False) = 0
                If flag2 Then
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    Dim rptRestaurantPOSFinalBillKOTInvoice As rptRestaurantPOSFinalBillKOTInvoice = New rptRestaurantPOSFinalBillKOTInvoice()
                    Dim sqlCommand As SqlCommand = New SqlCommand()
                    Dim sqlCommand2 As SqlCommand = New SqlCommand()
                    Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                    Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                    Dim dataSet As DataSet = New DataSet()
                    Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                    sqlCommand.Connection = connection
                    sqlCommand2.Connection = connection
                    sqlCommand.CommandText = (If(("SELECT RestaurantPOS_OrderedProductBillKOT.OP_ID,Operator,SCPer,SCAmount,PaymentMode,CurrencyCode, RestaurantPOS_OrderedProductBillKOT.BillID, RestaurantPOS_OrderedProductBillKOT.Dish, RestaurantPOS_OrderedProductBillKOT.VATPer,RestaurantPOS_OrderedProductBillKOT.VATAmount, RestaurantPOS_OrderedProductBillKOT.STPer, RestaurantPOS_OrderedProductBillKOT.STAmount, RestaurantPOS_OrderedProductBillKOT.DiscountPer, RestaurantPOS_OrderedProductBillKOT.DiscountAmount,RestaurantPOS_OrderedProductBillKOT.Rate, RestaurantPOS_OrderedProductBillKOT.Quantity, RestaurantPOS_OrderedProductBillKOT.Amount, RestaurantPOS_OrderedProductBillKOT.TotalAmount,RestaurantPOS_BillingInfoKOT.ID, RestaurantPOS_BillingInfoKOT.BillNo,RestaurantPOS_OrderedProductBillKOT.TableNo, RestaurantPOS_BillingInfoKOT.BillDate, RestaurantPOS_BillingInfoKOT.GrandTotal,RestaurantPOS_BillingInfoKOT.Cash,RestaurantPOS_BillingInfoKOT.Change FROM RestaurantPOS_OrderedProductBillKOT INNER JOIN  RestaurantPOS_BillingInfoKOT ON RestaurantPOS_OrderedProductBillKOT.BillID = RestaurantPOS_BillingInfoKOT.ID where RestaurantPOS_BillingInfoKOT.ID=" + Me.txtBillID.Text), ""))
                    sqlCommand2.CommandText = "SELECT * from Hotel"
                    sqlCommand.CommandType = CommandType.Text
                    sqlCommand2.CommandType = CommandType.Text
                    sqlDataAdapter.SelectCommand = sqlCommand
                    sqlDataAdapter2.SelectCommand = sqlCommand2
                    sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoKOT")
                    sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillKOT")
                    sqlDataAdapter2.Fill(dataSet, "Hotel")
                    rptRestaurantPOSFinalBillKOTInvoice.SetDataSource(dataSet)
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = ModClasses.con.CreateCommand()
                    ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag3 As Boolean = ModClasses.rdr.Read()
                    If flag3 Then
                        Me.s3 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                        rptRestaurantPOSFinalBillKOTInvoice.PrintOptions.PrinterName = Me.s3
                        rptRestaurantPOSFinalBillKOTInvoice.PrintToPrinter(1, False, 0, 0)
                    End If
                    Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag4 Then
                        ModClasses.rdr.Close()
                    End If
                    Dim flag5 As Boolean = ModClasses.con.State = ConnectionState.Open
                    If flag5 Then
                        ModClasses.con.Close()
                    End If
                    rptRestaurantPOSFinalBillKOTInvoice.Close()
                    rptRestaurantPOSFinalBillKOTInvoice.Dispose()
                Else
                    Dim flag6 As Boolean = Me.lvTable.CheckedItems.Count > 0
                    If flag6 Then
                        Dim text As String = ""
                        Dim text2 As String = ""
                        Dim num As Integer = Me.lvTable.CheckedItems.Count - 1
                        For i As Integer = 0 To num
                            text += String.Format("'{0}',", Me.lvTable.CheckedItems(i).Text)
                            text2 += String.Format("'{0}',", Me.lvTable.CheckedItems(i).SubItems(1).Text)
                        Next
                        text = text.Substring(0, text.Length - 1)
                        text2 = text2.Substring(0, text2.Length - 1)
                        Me.Cursor = Cursors.WaitCursor
                        Me.Timer2.Enabled = True
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim sqlCommand3 As SqlCommand = New SqlCommand("SELECT * from Hotel", ModClasses.con)
                        Dim sqlDataAdapter3 As SqlDataAdapter = New SqlDataAdapter(sqlCommand3)
                        Dim selectCommand As SqlCommand = New SqlCommand(String.Concat(New String() {"SELECT TempRestaurantPOS_OrderedProductKOT.T_Number,TempRestaurantPOS_OrderedProductKOT.Dish, TempRestaurantPOS_OrderedProductKOT.Rate,Sum(TempRestaurantPOS_OrderedProductKOT.Quantity) as Qty, Sum(TempRestaurantPOS_OrderedProductKOT.Amount) as Amount,Sum(STAmount) as STAmount,Sum(SCAmount) as SCAmount,Sum(VATAmount) as VATAmount,Sum(DiscountAmount) as DiscountAmount,Sum(TotalAmount) as TotalAmount FROM TempRestaurantPOS_OrderInfoKOT INNER JOIN TempRestaurantPOS_OrderedProductKOT ON TempRestaurantPOS_OrderInfoKOT.Id = TempRestaurantPOS_OrderedProductKOT.TicketID where T_Number in (", text, ") and GroupName in (", text2, ") group by T_Number,Dish,Rate  order by T_Number"}), ModClasses.con)
                        Dim sqlDataAdapter4 As SqlDataAdapter = New SqlDataAdapter(selectCommand)
                        Dim dataTable As DataTable = New DataTable()
                        Dim dataTable2 As DataTable = New DataTable()
                        sqlDataAdapter3.Fill(dataTable)
                        sqlDataAdapter4.Fill(dataTable2)
                        Dim dataSet2 As DataSet = New DataSet()
                        dataSet2.Tables.Add(dataTable)
                        dataSet2.Tables.Add(dataTable2)
                        dataSet2.WriteXmlSchema("DineInFinalBillBeforePayment2.xml")
                        rptRestaurantPOSTemp_FinalBillKOTInvoice.SetDataSource(dataSet2)
                        rptRestaurantPOSTemp_FinalBillKOTInvoice.SetParameterValue("p1", Me.lblUser.Text)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        sqlCommand3 = ModClasses.con.CreateCommand()
                        sqlCommand3.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
                        ModClasses.rdr = sqlCommand3.ExecuteReader()
                        Dim flag7 As Boolean = ModClasses.rdr.Read()
                        If flag7 Then
                            Me.s3 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                            rptRestaurantPOSTemp_FinalBillKOTInvoice.PrintOptions.PrinterName = Me.s3
                            rptRestaurantPOSTemp_FinalBillKOTInvoice.PrintToPrinter(1, False, 0, 0)
                        End If
                        Dim flag8 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag8 Then
                            ModClasses.rdr.Close()
                        End If
                        Dim flag9 As Boolean = ModClasses.con.State = ConnectionState.Open
                        If flag9 Then
                            ModClasses.con.Close()
                        End If
                        rptRestaurantPOSTemp_FinalBillKOTInvoice.Close()
                        rptRestaurantPOSTemp_FinalBillKOTInvoice.Dispose()
                        Me.Reset()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CB6 RID: 11446 RVA: 0x001E23EC File Offset: 0x001E05EC
    Public Sub Print2Func1()
        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlConnection.Open()
        ModClasses.adp = New SqlDataAdapter()
        ModClasses.adp.SelectCommand = New SqlCommand("SELECT DISTINCT RTRIM(Kitchen.Kitchenname) FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductBillTA ON Category.CategoryName = RestaurantPOS_OrderedProductBillTA.Category INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.ID where BillNo='" + Me.lblBillNo1.Text + "'", sqlConnection)
        ModClasses.ds = New DataSet("ds")
        ModClasses.adp.Fill(ModClasses.ds)
        Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        Me.CBox.Items.Clear()
        Try
            For Each obj As Object In dataTable.Rows
                Dim dataRow As DataRow = CType(obj, DataRow)
                Me.CBox.Items.Add(dataRow(0).ToString())
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        Try
            For Each value As Object In Me.CBox.Items
                Dim value2 As String = Conversions.ToString(value)
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                Dim rptRestaurantPOSTAInvoice_Kitchen As rptRestaurantPOSTAInvoice_Kitchen = New rptRestaurantPOSTAInvoice_Kitchen()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT distinct BillNote,SCPer,SCAmount,RestaurantPOS_OrderedProductBillTA.OP_ID,RestaurantPOS_OrderedProductBillTA.Notes,Operator,PaymentMode,CurrencyCode,ParcelCharges,SubTotal, RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.VATPer,RestaurantPOS_OrderedProductBillTA.VATAmount, RestaurantPOS_OrderedProductBillTA.STPer, RestaurantPOS_OrderedProductBillTA.STAmount, RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount,RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_BillingInfoTA.ID, RestaurantPOS_BillingInfoTA.BillNo, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.GrandTotal,Cash,Change FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductBillTA ON Category.CategoryName = RestaurantPOS_OrderedProductBillTA.Category INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.ID where BillNo='" + Me.lblBillNo1.Text + "' and KitchenName=@d1"
                sqlCommand.Parameters.AddWithValue("@d1", value2)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
                sqlDataAdapter.Fill(dataSet, "Category")
                sqlDataAdapter.Fill(dataSet, "Kitchen")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                dataSet.WriteXmlSchema("RestaurantPOS_OrderedProductBillHD.xml")
                rptRestaurantPOSTAInvoice_Kitchen.SetDataSource(dataSet)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(Printer) from Kitchen where KitchenName=@d1 and IsEnabled='Yes'"
                ModClasses.cmd.Parameters.AddWithValue("@d1", value2)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.s1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    rptRestaurantPOSTAInvoice_Kitchen.PrintOptions.PrinterName = Me.s1

                    rptRestaurantPOSTAInvoice_Kitchen.PrintToPrinter(1, False, 0, 0)
                End If
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
                rptRestaurantPOSTAInvoice_Kitchen.Close()
                rptRestaurantPOSTAInvoice_Kitchen.Dispose()
            Next
        Finally
            Dim enumerator2 As IEnumerator
            If TypeOf enumerator2 Is IDisposable Then
                TryCast(enumerator2, IDisposable).Dispose()
            End If
        End Try
    End Sub
    Public Sub PrintxFunc2()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSTAInvoice As rptRestaurantPOSTAInvoicepay = New rptRestaurantPOSTAInvoicepay()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = (If(("SELECT PhoneNo,BillNote,RestaurantPOS_OrderedProductBillTA.OP_ID,SCPer,SCAmount,Operator,Notes,PaymentMode,ParcelCharges,SubTotal,CurrencyCode, RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.VATPer,RestaurantPOS_OrderedProductBillTA.VATAmount, RestaurantPOS_OrderedProductBillTA.STPer, RestaurantPOS_OrderedProductBillTA.STAmount, RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount,RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_BillingInfoTA.ID, RestaurantPOS_BillingInfoTA.BillNo, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.GrandTotal,RestaurantPOS_BillingInfoTA.Cash,RestaurantPOS_BillingInfoTA.Change,RestaurantPOS_BillingInfoTA.empname FROM RestaurantPOS_OrderedProductBillTA INNER JOIN  RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.ID where RestaurantPOS_BillingInfoTA.ID=" + Me.txtBillID1.Text), ""))
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSTAInvoice.SetDataSource(dataSet)
        rptRestaurantPOSTAInvoice.SetParameterValue("P1", cmbcustname.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("P2", cmbphone.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("P3", payes.TextBox1.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("P4", payes.phone.Text)

        rptRestaurantPOSTAInvoice.SetParameterValue("first", payes.FirstPay.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("reming", payes.remAmt.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("ChargesAmt", payes.txtChargesAmt.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("paysCount", payes.PayCount.Text)
        rptRestaurantPOSTAInvoice.SetParameterValue("payAmt", payes.PayAmt.Text)




        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSTAInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSTAInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSTAInvoice.Close()
        rptRestaurantPOSTAInvoice.Dispose()
    End Sub

    ' Token: 0x06002CB7 RID: 11447 RVA: 0x001E2774 File Offset: 0x001E0974
    Dim Type, table As String
    Public Sub Print2Func2()
        If Type = "Table" Then
            Dim num As Integer = Me.lvTable.CheckedItems.Count - 1
            Dim text As String = ""
            Dim text2 As String = ""

            For i As Integer = 0 To num
                Label70.Text = Me.lvTable.CheckedItems(i).Text
                text2 += String.Format("'{0}',", Me.lvTable.CheckedItems(i).SubItems(1).Text)
            Next
            table = "رقم الطاولة : " & Label70.Text
        ElseIf Type = "TA" Then
            table = "فاتورة تيك اواي"
        End If

        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSTAInvoice As rptRestaurantPOSTAInvoice = New rptRestaurantPOSTAInvoice()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = (If(("SELECT PhoneNo,BillNote,RestaurantPOS_OrderedProductBillTA.OP_ID,SCPer,SCAmount,Operator,Notes,PaymentMode,ParcelCharges,SubTotal,CurrencyCode, RestaurantPOS_OrderedProductBillTA.BillID, RestaurantPOS_OrderedProductBillTA.Dish, RestaurantPOS_OrderedProductBillTA.VATPer,RestaurantPOS_OrderedProductBillTA.VATAmount, RestaurantPOS_OrderedProductBillTA.STPer, RestaurantPOS_OrderedProductBillTA.STAmount, RestaurantPOS_OrderedProductBillTA.DiscountPer, RestaurantPOS_OrderedProductBillTA.DiscountAmount,RestaurantPOS_OrderedProductBillTA.Rate, RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.Amount, RestaurantPOS_OrderedProductBillTA.TotalAmount,RestaurantPOS_BillingInfoTA.ID, RestaurantPOS_BillingInfoTA.BillNo, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.GrandTotal,RestaurantPOS_BillingInfoTA.Cash,RestaurantPOS_BillingInfoTA.Change,RestaurantPOS_BillingInfoTA.empname FROM RestaurantPOS_OrderedProductBillTA INNER JOIN  RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.ID where RestaurantPOS_BillingInfoTA.ID=" + Me.txtBillID1.Text), ""))
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoTA")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillTA")
        sqlDataAdapter2.Fill(dataSet, "Hotel")


        rptRestaurantPOSTAInvoice.SetDataSource(dataSet)
        rptRestaurantPOSTAInvoice.SetParameterValue("table", table)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSTAInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSTAInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSTAInvoice.Close()
        rptRestaurantPOSTAInvoice.Dispose()
    End Sub

    ' Token: 0x06002CB8 RID: 11448 RVA: 0x001E293C File Offset: 0x001E0B3C
    Public Sub Print2()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K1.Text, "Yes", False) = 0
            If flag Then
                Me.Print2Func1()
            End If
            Me.Print2Func2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub



    Public Sub Printx()
        Try

            Me.PrintxFunc2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    ' Token: 0x06002CB9 RID: 11449 RVA: 0x001E29B0 File Offset: 0x001E0BB0
    Public Sub Print3Func1()
        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlConnection.Open()
        ModClasses.adp = New SqlDataAdapter()
        ModClasses.adp.SelectCommand = New SqlCommand("SELECT DISTINCT RTRIM(Kitchen.Kitchenname) FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductBillHD ON Category.CategoryName = RestaurantPOS_OrderedProductBillHD.Category INNER JOIN RestaurantPOS_BillingInfoHD ON RestaurantPOS_OrderedProductBillHD.BillID = RestaurantPOS_BillingInfoHD.ID where RestaurantPOS_BillingInfoHD.ID='" + Me.txtBillID2.Text + "'", sqlConnection)
        ModClasses.ds = New DataSet("ds")
        ModClasses.adp.Fill(ModClasses.ds)
        Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        Me.CBox.Items.Clear()
        Try
            For Each obj As Object In dataTable.Rows
                Dim dataRow As DataRow = CType(obj, DataRow)
                Me.CBox.Items.Add(dataRow(0).ToString())
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        Try
            For Each value As Object In Me.CBox.Items
                Dim value2 As String = Conversions.ToString(value)
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                Dim rptRestaurantPOSHDInvoice_Kitchen As rptRestaurantPOSHDInvoice_Kitchen = New rptRestaurantPOSHDInvoice_Kitchen()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT RestaurantPOS_BillingInfoHD.Id,SCPer,SCAmount, RestaurantPOS_BillingInfoHD.BillNo, RestaurantPOS_BillingInfoHD.BillDate, RestaurantPOS_BillingInfoHD.Operator, RestaurantPOS_BillingInfoHD.SubTotal,RestaurantPOS_BillingInfoHD.HomeDeliveryCharges, RestaurantPOS_BillingInfoHD.GrandTotal, RestaurantPOS_BillingInfoHD.CustomerName, RestaurantPOS_BillingInfoHD.Address,RestaurantPOS_BillingInfoHD.ContactNo, RestaurantPOS_BillingInfoHD.PaymentMode, RestaurantPOS_OrderedProductBillHD.OP_ID,RestaurantPOS_OrderedProductBillHD.BillID, RestaurantPOS_OrderedProductBillHD.Dish, RestaurantPOS_OrderedProductBillHD.Rate, RestaurantPOS_OrderedProductBillHD.Quantity, RestaurantPOS_OrderedProductBillHD.Amount, RestaurantPOS_OrderedProductBillHD.VATPer, RestaurantPOS_OrderedProductBillHD.VATAmount, RestaurantPOS_OrderedProductBillHD.STPer, RestaurantPOS_OrderedProductBillHD.STAmount, RestaurantPOS_OrderedProductBillHD.DiscountPer, RestaurantPOS_OrderedProductBillHD.DiscountAmount, RestaurantPOS_OrderedProductBillHD.TotalAmount, RestaurantPOS_OrderedProductBillHD.Notes, deliveryRegistration.deliveryName as EmployeeName ,deliveryRegistration.Address AS Expr1, deliveryRegistration.City, deliveryRegistration.ContactNo AS Expr2, deliveryRegistration.Email, deliveryRegistration.DateOfJoining, deliveryRegistration.Photo,deliveryRegistration.Active, Category.CategoryName,Kitchen.Kitchenname, Kitchen.Printer, Kitchen.IsEnabled,RestaurantPOS_BillingInfoHD.BILLNOTE FROM RestaurantPOS_BillingInfoHD INNER JOIN RestaurantPOS_OrderedProductBillHD ON RestaurantPOS_BillingInfoHD.Id = RestaurantPOS_OrderedProductBillHD.BillID  INNER JOIN Category ON RestaurantPOS_OrderedProductBillHD.Category = Category.CategoryName INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN deliveryRegistration ON RestaurantPOS_BillingInfoHD.Employee_ID = deliveryRegistration.ID where RestaurantPOS_BillingInfoHD.id='" + Me.txtBillID2.Text + "' and KitchenName=@d1"
                sqlCommand.Parameters.AddWithValue("@d1", value2)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoHD")
                sqlDataAdapter.Fill(dataSet, "Category")
                sqlDataAdapter.Fill(dataSet, "Kitchen")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillHD")
                sqlDataAdapter.Fill(dataSet, "EmployeeRegistration")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                dataSet.WriteXmlSchema("RestaurantPOS_OrderedProductBillHD.xml")

                rptRestaurantPOSHDInvoice_Kitchen.SetDataSource(dataSet)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(Printer) from Kitchen where KitchenName=@d1 and IsEnabled='Yes'"
                ModClasses.cmd.Parameters.AddWithValue("@d1", value2)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.s1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    rptRestaurantPOSHDInvoice_Kitchen.PrintOptions.PrinterName = Me.s1
                    rptRestaurantPOSHDInvoice_Kitchen.PrintToPrinter(1, False, 0, 0)

                End If
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
                rptRestaurantPOSHDInvoice_Kitchen.Close()
                rptRestaurantPOSHDInvoice_Kitchen.Dispose()
            Next
        Catch ex As Exception
        Finally
            Dim enumerator2 As IEnumerator
            If TypeOf enumerator2 Is IDisposable Then
                TryCast(enumerator2, IDisposable).Dispose()
            End If
        End Try
    End Sub

    ' Token: 0x06002CBA RID: 11450 RVA: 0x001E2D48 File Offset: 0x001E0F48
    Public Sub Print3Func2()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSHDInvoice As rptRestaurantPOSHDInvoice = New rptRestaurantPOSHDInvoice()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = (If(("SELECT BillNote,RestaurantPOS_BillingInfoHD.Id,SCPer,SCAmount, RestaurantPOS_BillingInfoHD.BillNo, RestaurantPOS_BillingInfoHD.BillDate, RestaurantPOS_BillingInfoHD.Operator, RestaurantPOS_BillingInfoHD.SubTotal,RestaurantPOS_BillingInfoHD.HomeDeliveryCharges, RestaurantPOS_BillingInfoHD.GrandTotal, RestaurantPOS_BillingInfoHD.CustomerName, RestaurantPOS_BillingInfoHD.Address,RestaurantPOS_BillingInfoHD.ContactNo, RestaurantPOS_BillingInfoHD.Employee_ID, RestaurantPOS_BillingInfoHD.PaymentMode, RestaurantPOS_OrderedProductBillHD.OP_ID,RestaurantPOS_OrderedProductBillHD.BillID, RestaurantPOS_OrderedProductBillHD.Dish, RestaurantPOS_OrderedProductBillHD.Rate, RestaurantPOS_OrderedProductBillHD.Quantity, RestaurantPOS_OrderedProductBillHD.Amount, RestaurantPOS_OrderedProductBillHD.VATPer, RestaurantPOS_OrderedProductBillHD.VATAmount, RestaurantPOS_OrderedProductBillHD.STPer, RestaurantPOS_OrderedProductBillHD.STAmount, RestaurantPOS_OrderedProductBillHD.DiscountPer, RestaurantPOS_OrderedProductBillHD.DiscountAmount, RestaurantPOS_OrderedProductBillHD.TotalAmount, RestaurantPOS_OrderedProductBillHD.Notes, deliveryRegistration.ID, deliveryRegistration.deliveryID, deliveryRegistration.deliveryName AS EmployeeName,deliveryRegistration.Address AS Expr1, deliveryRegistration.City, deliveryRegistration.ContactNo AS Expr2, deliveryRegistration.Email, deliveryRegistration.DateOfJoining, deliveryRegistration.Photo,deliveryRegistration.Active FROM RestaurantPOS_BillingInfoHD INNER JOIN RestaurantPOS_OrderedProductBillHD ON RestaurantPOS_BillingInfoHD.Id = RestaurantPOS_OrderedProductBillHD.BillID INNER JOIN deliveryRegistration ON RestaurantPOS_BillingInfoHD.Employee_ID = deliveryRegistration.ID where RestaurantPOS_BillingInfoHD.ID='" + Me.txtBillID2.Text + "'"), ""))
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoHD")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillHD")
        sqlDataAdapter.Fill(dataSet, "EmployeeRegistration")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSHDInvoice.SetDataSource(dataSet)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSHDInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSHDInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSHDInvoice.Close()
        rptRestaurantPOSHDInvoice.Dispose()
    End Sub

    ' Token: 0x06002CBB RID: 11451 RVA: 0x001E2F20 File Offset: 0x001E1120
    Public Sub Print3()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K2.Text, "Yes", False) = 0
            If flag Then
                Me.Print3Func1()
            End If
            Me.Print3Func2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CBC RID: 11452 RVA: 0x001E2F94 File Offset: 0x001E1194
    Private Sub btnNew1_Click(sender As Object, e As EventArgs) Handles btnNew1.Click
        Me.Reset1()
    End Sub

    ' Token: 0x06002CBD RID: 11453 RVA: 0x001E2FA0 File Offset: 0x001E11A0
    Public Function GrandTotal_Food1() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView2.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(13).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function
    Public Function subTotal_Food1() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView2.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(13).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function


    Private Sub UpdateQuantityInDatabase(ticketID As String, dishName As String, newQuantity As Integer, TotalAmount As String, text As String)
        Try
            'نفتح اتصال جديد علشان الـ Reader مازال مفتوح
            Using con As New SqlConnection(ConnectionString.cs)
                con.Open()
                Dim query As String = "UPDATE TempRestaurantPOS_OrderedProductKOT SET Quantity = @Quantity , TotalAmount = @TotalAmount  WHERE TicketID = @TicketID AND Dish = @DishName"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount)

                    cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    cmd.Parameters.AddWithValue("@TicketID", ticketID)
                    cmd.Parameters.AddWithValue("@DishName", dishName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using




            Using con As New SqlConnection(ConnectionString.cs)
                con.Open()
                Dim query As String = "UPDATE RestaurantPOS_OrderedProductKOT SET Quantity = @Quantity , TotalAmount = @TotalAmount  WHERE TicketID = @TicketID AND Dish = @DishName"
                Using cmd As New SqlCommand(query, con)

                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount)
                    cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    cmd.Parameters.AddWithValue("@TicketID", ticketID)
                    cmd.Parameters.AddWithValue("@DishName", dishName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Using con As New SqlConnection(ConnectionString.cs)
                con.Open()
                Dim query As String = "select sum(TotalAmount) from TempRestaurantPOS_OrderedProductKOT WHERE TicketID = @TicketID "
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount)

                    cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    cmd.Parameters.AddWithValue("@TicketID", ticketID)
                    cmd.Parameters.AddWithValue("@DishName", dishName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Dim total As Decimal

            Using con As New SqlConnection(ConnectionString.cs)
                con.Open()
                Dim query As String = "SELECT SUM(TotalAmount) FROM TempRestaurantPOS_OrderedProductKOT WHERE TicketID = @TicketID"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@TicketID", ticketID)

                    'استخدام ExecuteScalar علشان يرجع القيمة الأولى من النتيجة
                    Dim result As Object = cmd.ExecuteScalar()

                    'نتأكد إن النتيجة مش Nothing أو DBNull
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        total = Convert.ToDecimal(result)
                        'هنا تقدر تستخدم totalAmount في أي حاجة تبقي عايزها

                    Else
                        'لو مفيش بيانات يرجع صفر
                        total = 0

                    End If
                End Using
            End Using


            Using con As New SqlConnection(ConnectionString.cs)
                con.Open()
                Dim query As String = "UPDATE TempRestaurantPOS_OrderInfoKOT SET GrandTotal = @GrandTotal  WHERE id = @TicketID "
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@TicketID", ticketID)
                    cmd.Parameters.AddWithValue("@GrandTotal", Val(total))

                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating quantity: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    ' Token: 0x06002CBE RID: 11454 RVA: 0x001E3080 File Offset: 0x001E1280
    Private Sub lvTable_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles lvTable.ItemChecked
        ' The following expression was wrapped in a checked-statement
        Try
            Dim flag As Boolean = Me.lvTable.CheckedItems.Count > 0
            If flag Then
                Dim text As String = ""
                Dim text2 As String = ""
                Dim num As Integer = Me.lvTable.CheckedItems.Count - 1
                For i As Integer = 0 To num
                    text += String.Format("'{0}',", Me.lvTable.CheckedItems(i).Text)
                    text2 += String.Format("'{0}',", Me.lvTable.CheckedItems(i).SubItems(1).Text)
                Next
                text = text.Substring(0, text.Length - 1)
                text2 = text2.Substring(0, text2.Length - 1)
                Dim tbNum As String = text
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "Select " &
    "RTRIM(TableNo), " &
    "Dish, " &
    "(Dish.Rate), " &
    "Sum(Quantity), " &
    "Sum(Amount), " &
    "(DiscountPer), " &
    "Sum(DiscountAmount), " &
    "RTRIM(STPer), " &
    "Sum(STAmount), " &
    "RTRIM(VATPer), " &
    "Sum(VATAmount), " &
    "SCPer, " &
    "Sum(SCAmount), " &
    "Sum(TotalAmount), " &
    "RTRIM(GroupName), " &
    "(DiscountPer), " &
    "RTRIM(Dish.Category), " &
    "RTRIM(price), " &
    "RTRIM(TempRestaurantPOS_OrderedProductKOT.TicketID), " &
    "RTRIM(TempRestaurantPOS_OrderedProductKOT.time), " &
    "RTRIM(Dish.Kitchen) " &
    "from TempRestaurantPOS_OrderedProductKOT " &
    "INNER JOIN TempRestaurantPOS_OrderInfoKOT ON TempRestaurantPOS_OrderedProductKOT.TicketID = TempRestaurantPOS_OrderInfoKOT.ID " &
    "LEFT JOIN Dish ON TempRestaurantPOS_OrderedProductKOT.Dish = Dish.DishName " &
    "where TableNo in (" & text & ") and GroupName in (" & text2 & ") " &
    "group by " &
    "TableNo, Dish, Dish.Rate, DiscountPer, STPer, VATPer, SCPer, GroupName, Dish.Category, price, " &
    "TempRestaurantPOS_OrderedProductKOT.TicketID, TempRestaurantPOS_OrderedProductKOT.time, Dish.Kitchen " &
    "order by TableNo"
                ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView2.Rows.Clear()
                While ModClasses.rdr.Read()
                    Dim newQuantity As Decimal = CInt(ModClasses.rdr(3)) ' الكمية الأصلية
                    Dim total As Integer
                    If ModClasses.rdr(20) = "timer" Then
                        'الحصول على وقت الطلب من العمود 19 (الوقت)
                        Dim orderTimeStr As String = ModClasses.rdr(19).ToString()
                        Dim orderTime As DateTime

                        'تحويل الوقت من string إلى DateTime
                        If DateTime.TryParse(orderTimeStr, orderTime) Then
                            'حساب الفرق بين الوقت الحالي ووقت الطلب
                            Dim timeDifference As TimeSpan = DateTime.Now - orderTime
                            Dim differenceInMinutes As Integer = CInt(timeDifference.TotalMinutes) ' غيرت لـ TotalMinutes
                            Dim difrantInhours As Decimal = differenceInMinutes / 60
                            'الحصول على الكمية الحالية من العمود 3
                            Dim currentQuantity As Integer = 0
                            If Integer.TryParse(ModClasses.rdr(3).ToString(), currentQuantity) Then

                                'إذا كان الفرق أكبر من الكمية الحالية، نحدث الكمية
                                If differenceInMinutes > 0 Then

                                    newQuantity = difrantInhours  ' تحديث الكمية الجديدة
                                    total = newQuantity * ModClasses.rdr(2)

                                    'تحديث الكمية في قاعدة البيانات
                                    UpdateQuantityInDatabase(ModClasses.rdr(18).ToString(), ModClasses.rdr(1).ToString(), newQuantity, total, tbNum)
                                End If
                            End If
                        End If
                    Else
                        newQuantity = ModClasses.rdr(3)
                    End If
                    total = newQuantity * ModClasses.rdr(2)
                    Me.DataGridView2.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), newQuantity, total, ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13), ModClasses.rdr(14), ModClasses.rdr(15), ModClasses.rdr(16), ModClasses.rdr(17), ModClasses.rdr(18), ModClasses.rdr(19)})
                End While
                ModClasses.con.Close()
                Me.txtCash.Text = ""
                Me.txtGrandTotal.Text = Conversions.ToString(Me.GrandTotal_Food1())
                Me.Calc()

                Me.flpKOT.Visible = True
                Me.lblCurrencyKOT.Visible = False
                Me.lblCurrencyValKOT.Visible = False
                Me.lblCurrencyValKOT.Text = ""
                Me.flpKOT.Enabled = True

                Me.FillCurrencyKOT()
                btnSwitch.Enabled = True
                btnDelete1.Enabled = True
            Else
                btnDelete1.Enabled = False
                btnSwitch.Enabled = False
                Me.flpKOT.Visible = False
                Me.DataGridView2.Rows.Clear()
                Me.lblCurrencyKOT.Visible = False
                Me.lblCurrencyValKOT.Visible = False
                Me.lblCurrencyValKOT.Text = ""
                Me.flpKOT.Enabled = True
                Me.txtKOTDiscPer.Text = "0.00"
                Me.txtKOTDiscountReason.Text = ""
                Me.txtGrandTotal.Text = ""
                Me.txtExchangeRate.Text = Conversions.ToString(1)
                Dim flag2 As Boolean = Operators.CompareString(Me.lblCurrencyValKOT.Text, "", False) = 0
                If flag2 Then
                    Me.txtExchangeRate.Text = Conversions.ToString(1)
                End If
            End If
            Label9.Text = 0
            For Each row As DataGridViewRow In DataGridView2.Rows


                Label9.Text = Val(Label9.Text) + Val(row.Cells(3).Value)

            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CBF RID: 11455 RVA: 0x001E349C File Offset: 0x001E169C
    Public Sub FillCurrencyKOT()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT Distinct Rate, RTRIM(CurrencyCode) from Currency order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpKOT.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(Operators.ConcatenateObject(Conversions.ToString(Math.Round(Conversion.Val(Me.txtGrandTotal.Text) / Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(0))), 2)) + " ", ModClasses.rdr.GetValue(1)))
                Dim magenta As Color = Color.Black
                button.FillColor = magenta
                button.FillColor2 = magenta
                button.Width = 100
                button.Height = 30
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpKOT.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.btnCurrencyKOT_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CC0 RID: 11456 RVA: 0x001E363C File Offset: 0x001E183C
    Private Sub TabControl1_Click(sender As Object, e As EventArgs) Handles TabControl1.Click
        Me.auto()
        Me.auto1()
        Me.auto2()
        Me.auto3()
        Me.auto4()
        Me.lblPaymentMode.Text = "كاش"
        Me.lblPaymentMode1.Text = "كاش"
        Me.lblPaymentMode2.Text = "كاش"
        Me.lblPaymentMode3.Text = "كاش"
        Me.GetOtherSetting()
    End Sub

    ' Token: 0x06002CC1 RID: 11457 RVA: 0x001E36B8 File Offset: 0x001E18B8
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        Me.Calc()
    End Sub

    ' Token: 0x06002CC2 RID: 11458 RVA: 0x001E36C2 File Offset: 0x001E18C2
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Print1()
    End Sub

    ' Token: 0x06002CC3 RID: 11459 RVA: 0x001E36CC File Offset: 0x001E18CC
    Private Sub btnDelete1_Click(sender As Object, e As EventArgs) Handles btnDelete1.Click



        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
                    If flag Then
                        Me.DeleteRecord1()
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
                If flag Then
                    Me.DeleteRecord1()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If





    End Sub

    ' Token: 0x06002CC4 RID: 11460 RVA: 0x001E3734 File Offset: 0x001E1934
    Private Sub btnGetData1_Click(sender As Object, e As EventArgs) Handles btnGetData1.Click
        Me.DataGridView2.Rows.Clear()
        frmRestaurantPOSKOTFinalBillRecord.Reset()
        frmRestaurantPOSKOTFinalBillRecord.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSKOTFinalBillRecord.ShowDialog()
    End Sub

    ' Token: 0x06002CC5 RID: 11461 RVA: 0x001E3794 File Offset: 0x001E1994
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        frmRestaurantPOSKOTRecord.Reset()
        frmRestaurantPOSKOTRecord.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSKOTRecord.ShowDialog()
    End Sub

    ' Token: 0x06002CC6 RID: 11462 RVA: 0x001E37E2 File Offset: 0x001E19E2
    Private Sub btnNotes_Click(sender As Object, e As EventArgs) Handles btnNotes.Click
        frmNotes1.lblSet.Text = "KOT"
        frmNotes1.Reset()
        frmNotes1.ShowDialog()
    End Sub

    ' Token: 0x06002CC7 RID: 11463 RVA: 0x001E381F File Offset: 0x001E1A1F
    Private Sub btnPrint_Click_1(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Print()
    End Sub

    ' Token: 0x06002CC8 RID: 11464 RVA: 0x001E382C File Offset: 0x001E1A2C
    Private Sub btnChangeTable_Click(sender As Object, e As EventArgs) Handles btnChangeTable.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblTableNo.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please select table", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select TableNo from R_Table where TableNo=@d1 and BkColor=@d2"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Color.LightGreen.ToArgb())
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    frmCustomDialog10.ShowDialog()
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                    Me.lblTableNo.Text = ""
                Else
                    frmAvailableTables.lblTable.Text = Me.lblTableNo.Text.Trim()
                    frmAvailableTables.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CC9 RID: 11465 RVA: 0x001E39C8 File Offset: 0x001E1BC8
    Private Sub txtCash_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCash.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtCash.Text
                Dim selectionStart As Integer = Me.txtCash.SelectionStart
                Dim selectionLength As Integer = Me.txtCash.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002CCA RID: 11466 RVA: 0x001E3AC0 File Offset: 0x001E1CC0
    Private Sub btnPlus1_Click(sender As Object, e As EventArgs) Handles btnPlus1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows

                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)


                    Me.FillData1()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) + 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)


                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) - 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = True
                    Else
                        Me.btnMinus1.Enabled = False
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CCB RID: 11467 RVA: 0x001E3F08 File Offset: 0x001E2108
    Private Sub btnMinus1_Click(sender As Object, e As EventArgs) Handles btnMinus1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = False
                        Exit For
                    End If
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) - 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) - Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) - Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) - Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) - Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) - Conversion.Val(Me.txtTotalAmt_Food.Text)

                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) + 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CCC RID: 11468 RVA: 0x001E4344 File Offset: 0x001E2544
    Private Sub btnCancel1_Click(sender As Object, e As EventArgs) Handles btnCancel1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView3.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food2()
            value = Math.Round(value, 2)
            Me.lblBalance1.Text = Conversions.ToString(value)
            Me.txtSubTotal1.Text = Conversions.ToString(value)
            Me.Compute()
            Me.fillCurrencyTA()
            Me.Calc1()
            Me.Clear2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CCD RID: 11469 RVA: 0x001E4444 File Offset: 0x001E2644
    Public Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click
        Try
            'If frmLogin.UserType.Text = "Cashier" Then
            '    dis.Enabled = False
            '    disres.Enabled = False
            '    dismon.Enabled = False
            'End If
        Catch ex As Exception

        End Try

        If Conversion.Val(txtTADiscountPer.Text) > 10 Then
            MsgBox("%لايمكن عمل نسبة خصم اكبر من 10", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.lblPaymentMode1.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtParcelCharges.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter parcel charges", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtParcelCharges.Focus()
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.txtCash1.Text, "", False) = 0
                        If flag4 Then
                            MessageBox.Show("Please enter cash", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtCash1.Focus()
                        Else
                            Dim flag5 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "Credit Customer", False) <> 0
                            If flag5 Then
                                Dim flag6 As Boolean = Conversion.Val(Me.txtGrandTotal1.Text) > Conversion.Val(Me.txtCash1.Text)
                                If flag6 Then
                                    MessageBox.Show("cash can not be less than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    Return
                                End If
                            End If
                            'Dim flag7 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "اجل", False) = 0
                            'If flag7 Then
                            '    ModClasses.con = New SqlConnection(ConnectionString.cs)
                            '    ModClasses.con.Open()
                            '    Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                            '    ModClasses.cmd = New SqlCommand(cmdText)
                            '    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                            '    ModClasses.cmd.Connection = ModClasses.con
                            '    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            '    Dim flag8 As Boolean = ModClasses.rdr.Read()
                            '    If flag8 Then
                            '        Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                            '    Else
                            '        Me.a = 0D
                            '    End If
                            '    ModClasses.con.Close()
                            '    Dim flag9 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)
                            '    If flag9 Then
                            '        MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            '        Return
                            '    End If
                            'End If
                            Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                            Dim num As Integer = Me.DataGridView3.Rows.Count - 1
                            For i As Integer = 0 To num
                                Dim text As String = Conversions.ToString(Me.DataGridView3.Rows(i).Cells(0).Value)
                                Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView3.Rows(i).Cells(2).Value))
                                Dim flag10 As Boolean = Not dictionary.ContainsKey(text)
                                If flag10 Then
                                    dictionary.Add(text, num2)
                                Else
                                    Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                                    Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                                    Dim text2 As String = text
                                    Dim key As String = text2
                                    dictionary2(text2) = dictionary3(key) + num2
                                End If
                            Next
                            Try
                                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText2 As String = "select Dish from Recipe where Dish=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText2)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                    Dim flag13 As Boolean = ModClasses.rdr.Read()
                                    If flag13 Then
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                        Me.dgw.Rows.Clear()
                                        While ModClasses.rdr.Read()
                                            Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                        End While
                                        ModClasses.con.Close()
                                        Try
                                            For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                                Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                                sqlConnection2.Open()
                                                Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock where ProductID=@d1", sqlConnection2)
                                                sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                                Dim dataSet2 As DataSet = New DataSet()
                                                sqlDataAdapter2.Fill(dataSet2)
                                                Dim flag14 As Boolean = Me.DataGridView3.Rows.Count > 1
                                                Dim num6 As Integer
                                                If flag14 Then
                                                    Dim num3 As Integer = Me.DataGridView3.RowCount - 2
                                                    For j As Integer = 0 To num3
                                                        Dim num4 As Integer = j + 1
                                                        Dim num5 As Integer = Me.DataGridView3.RowCount - 1
                                                        For k As Integer = num4 To num5
                                                            Dim flag15 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView3.Rows(j).Cells(0).Value, Me.DataGridView3.Rows(k).Cells(0).Value, False)
                                                            If flag15 Then
                                                                num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                            End If
                                                        Next
                                                    Next
                                                Else
                                                    num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                                End If
                                                Dim flag16 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                                If flag16 Then
                                                    Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                                    Dim flag17 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                                    If flag17 Then
                                                        MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                        Me.DataGridView3.ClearSelection()
                                                        Me.Clear()
                                                        Return
                                                    End If
                                                End If
                                                sqlConnection2.Close()
                                            Next
                                        Finally
                                            Dim enumerator3 As IEnumerator
                                            If TypeOf enumerator3 Is IDisposable Then
                                                TryCast(enumerator3, IDisposable).Dispose()
                                            End If
                                        End Try
                                    End If
                                Next
                            Finally
                                Dim enumerator2 As IEnumerator
                                If TypeOf enumerator2 Is IDisposable Then
                                    TryCast(enumerator2, IDisposable).Dispose()
                                End If
                            End Try
                            Me.Settle1()
                            Try
                                For Each obj4 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                    Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText5 As String = "select Dish from Recipe where Dish=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText5)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                    Dim flag19 As Boolean = ModClasses.rdr.Read()
                                    If flag19 Then
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                        Me.dgw.Rows.Clear()
                                        While ModClasses.rdr.Read()
                                            Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                        End While
                                        ModClasses.con.Close()
                                        Try
                                            For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                Dim cmdText6 As String = "Update Temp_Stock set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                                ModClasses.cmd = New SqlCommand(cmdText6)
                                                ModClasses.cmd.Connection = ModClasses.con
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                                ModClasses.cmd.ExecuteReader()
                                                ModClasses.con.Close()
                                            Next
                                        Finally
                                            Dim enumerator6 As IEnumerator
                                            If TypeOf enumerator6 Is IDisposable Then
                                                TryCast(enumerator6, IDisposable).Dispose()
                                            End If
                                        End Try
                                    End If
                                Next
                            Finally
                                Dim enumerator5 As IEnumerator
                                If TypeOf enumerator5 Is IDisposable Then
                                    TryCast(enumerator5, IDisposable).Dispose()
                                End If
                            End Try
                            Me.auto2()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText7 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoTA( Id,BillNo, BillDate, GrandTotal,Cash,Change,Operator,SubTotal,ParcelCharges,PaymentMode,BillNote,ExchangeRate,CurrencyCode,TADiscountPer,DiscountReason,Member_ID,PhoneNo,dismon,empid,empname) Values (", Me.txtBillID1.Text, ",'", Me.lblBillNo1.Text, "',@d1,", Conversions.ToString(Conversion.Val(Me.txtGrandTotal1.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtCash1.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtChange1.Text)), ",@d2,", Me.txtSubTotal1.Text, ",", Me.txtParcelCharges.Text, ",@d3,@d4,", Me.txtExchangeRate.Text, ",@d5,", Me.txtTADiscountPer.Text, ",@d6,@d7,@d8,@d9,@d10,@d11)"})
                            ModClasses.cmd = New SqlCommand(cmdText7)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblPaymentMode1.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtNotes.Text)
                            Dim flag20 As Boolean = Operators.CompareString(Me.lblCurrencyValTA.Text, "", False) <> 0
                            If flag20 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.lblCurrencyValTA.Text)
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.str)
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Me.txtTADiscountReason.Text)
                            Dim flag21 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                            If flag21 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d7", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Me.lblMemberID.Text)
                            End If
                            Dim flag22 As Boolean = Operators.CompareString(Me.cmbphone.Text, "", False) = 0
                            If flag22 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d8", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Me.cmbphone.Text)
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d9", 0)
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Me.embid.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Me.ComboBox1.Text)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()


                            If lblPaymentMode1.Text = "تقسيط" Then

                                Dim pay_date As Date
                                Dim bill_id, cus_id, total, day_num, pay_count, payed, value, id As Integer
                                bill_id = Conversion.Val(txtBillID1.Text)
                                cus_id = Conversion.Val(lblMemberID.Text)
                                total = Conversion.Val(payes.remAmt.Text)
                                day_num = Conversion.Val(payes.days.Text)
                                pay_count = Conversion.Val(payes.PayCount.Text)
                                pay_date = DateTimePicker1.Value.Date
                                payed = Conversion.Val(payes.FirstPay.Text)
                                id = Conversion.Val(Me.txtBillID1.Text)
                                value = Val(payes.PayAmt.Text)



                                con.Dispose()
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText20 As String = String.Concat(New String() {"insert into pay(id,cust_id,bill_id,payed_mony,payed_count,payed_value,pay_num,payed_date,sel_id) VALUES (@d1,@d2,", bill_id, ",", total, ",@d3,@d4,@d5,@d6,@d7)"})
                                ModClasses.cmd = New SqlCommand(cmdText20)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", txtBillID1.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d2", cus_id)
                                ModClasses.cmd.Parameters.AddWithValue("@d3", pay_count)
                                ModClasses.cmd.Parameters.AddWithValue("@d4", value)
                                ModClasses.cmd.Parameters.AddWithValue("@d5", pay_count)
                                ModClasses.cmd.Parameters.AddWithValue("@d6", DateTimePicker1.Value.Date)
                                ModClasses.cmd.Parameters.AddWithValue("@d7", payes.sell_id.Text)

                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                                For jooker As Integer = 1 To pay_count
                                    Dim dat As Date = DateTimePicker1.Value.Date
                                    Dim a As String
                                    Dim black, reming, count As Integer
                                    black = value * (jooker)
                                    reming = total - black
                                    a = dat.AddDays(day_num * (jooker))
                                    count = Conversion.Val(payes.PayCount.Text) - (jooker)



                                    con.Dispose()
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText3 As String = String.Concat(New String() {"insert into pay2(pay_id,bill_id,cus_id,payed_count,payed_total,Remaining_amount,Remaining_payes,date,payed) VALUES (@d2,", bill_id, ",", cus_id, ",@d3,@d4,@d5,@d6,@d7,@d8)"})
                                    ModClasses.cmd = New SqlCommand(cmdText3)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d2", txtBillID1.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d3", value)
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", total)
                                    ModClasses.cmd.Parameters.AddWithValue("@d5", reming)
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", count)
                                    ModClasses.cmd.Parameters.AddWithValue("@d7", a)
                                    ModClasses.cmd.Parameters.AddWithValue("@d8", "No")

                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()


                                    If count = 0 Then
                                        Exit For
                                    End If
                                Next



                            End If


















                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()

                            Dim a7a As String
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim sql As String = ("SELECT MAX(OP_ID) from RestaurantPOS_OrderedProductBillTA")
                            cmd = New SqlCommand(sql)
                            cmd.Connection = con
                            If (IsDBNull(cmd.ExecuteScalar)) Then
                                num = 1
                                a7a = num.ToString
                            Else
                                num = cmd.ExecuteScalar + 1
                                a7a = num.ToString

                            End If




                            cmd.Dispose()
                            con.Close()
                            con.Dispose()
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductBillTA(BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category,paycost) VALUES (" + Me.txtBillID1.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                            ModClasses.cmd = New SqlCommand(cmdText8)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Prepare()
                            Try
                                For Each obj6 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                    Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                                    Dim flag23 As Boolean = Not dataGridViewRow6.IsNewRow
                                    If flag23 Then

                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))

                                        Dim flag24 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                        If flag24 Then
                                            ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                        Else
                                            ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                        End If

                                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(16).Value))

                                        ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value)))

                                        ModClasses.cmd.ExecuteNonQuery()
                                        ModClasses.cmd.Parameters.Clear()
                                    End If

                                Next
                            Finally
                                Dim enumerator7 As IEnumerator
                                If TypeOf enumerator7 Is IDisposable Then
                                    TryCast(enumerator7, IDisposable).Dispose()
                                End If
                            End Try
                            ModClasses.con.Close()
                            Me.GetTransID()
                            Dim st As String = "added the new restaurant pos(Takeaway) record having bill no. '" + Me.lblBillNo1.Text + "'"
                            ModFunc.LogFunc(Me.lblUser.Text, st)
                            ModClasses.con.Close()
                            Dim flag26 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "كاش", False) = 0
                            If flag26 Then
                                ModFunc.LedgerSave(DateTime.Today, "Cash Account", Me.lblBillNo1.Text, "تسجيل فاتورة بيع كاش", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                            Else
                                Dim flag27 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "فيزا", False) = 0 Or Operators.CompareString(Me.lblPaymentMode1.Text, "Debit Card", False) = 0
                                If flag27 Then
                                    ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo1.Text, "تسجيل فاتورة بيع بالفيزا", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                Else
                                    Dim flag28 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "اجل", False) = 0
                                    If flag28 Then
                                        'ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo1.Text, "Restaurant POS(Takeaway)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                        ModFunc.MemberLedgerSave(DateTime.Today, Me.lblBillNo1.Text, Me.lblBillNo1.Text, Me.lblBillNo1.Text + "بيع فاتورة بالاجل برقم", New Decimal(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                    ElseIf Me.lblPaymentMode1.Text = "تقسيط" Then
                                        ModFunc.MemberLedgerSave(DateTime.Today, Me.lblBillNo1.Text, Me.lblBillNo1.Text, Me.cmbcustname.Text + "بيع فاتورة بالتقسيط للعميل ", New Decimal(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                        ModFunc.LedgerSave(DateTime.Today, "كاش", Me.lblBillNo1.Text, cmbcustname.Text & "تسديد مقدم قسط للعميل ", 0D, Val(payes.FirstPay.Text), "")


                                    End If
                                End If
                            End If
                            Me.btnSave2.Enabled = False
                            Dim flag29 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "كاش", False) = 0 And Operators.CompareString(Me.txtCashDrawer.Text, "Enabled", False) = 0
                            If flag29 Then
                                Me.OpenCashdrawer()
                            End If
                            If Not txtpromo.Text = "" Then



                                ModClasses.con = New SqlConnection(ConnectionString.cs1)
                                ModClasses.con.Open()
                                Dim cmdText3 As String = "select DiscountPer,Used from Promocode where   promo=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText3)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", txtpromo.Text)
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag18 As Boolean = ModClasses.rdr.Read()
                                If flag18 Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs1)
                                    ModClasses.con.Open()
                                    Dim cmdText4 As String = "Update Promocode set Used='Yes',UsedDate=@d2,UsedUser=@d3 where promo=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText4)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", txtpromo.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d2", DateTimePicker1.Value.Date)
                                    ModClasses.cmd.Parameters.AddWithValue("@d3", frmLogin.UserID.Text)

                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                End If

                            End If
                            For Each obj64 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                Dim dataGridViewRow6 As DataGridViewRow = CType(obj64, DataGridViewRow)
                                stoke((dataGridViewRow6.Cells(0).Value), "منصرف مبيعات", (dataGridViewRow6.Cells(2).Value))
                            Next

                            If Not lblPaymentMode1.Text = "تقسيط" Then
                                Type = "TA"
                                Me.Print2()

                            Else
                                Me.Printx()

                            End If

                            Me.Reset2()
                            Me.Reset2()
                            Reset1()
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CCE RID: 11470 RVA: 0x001E5CF4 File Offset: 0x001E3EF4
    Private Sub btnNotes1_Click(sender As Object, e As EventArgs) Handles btnNotes1.Click
        frmNotes1.lblSet.Text = "TA"
        frmNotes1.Reset()
        frmNotes1.ShowDialog()
    End Sub

    ' Token: 0x06002CCF RID: 11471 RVA: 0x001E5D34 File Offset: 0x001E3F34
    Private Sub btnSettle1_Click(sender As Object, e As EventArgs) Handles btnSettle1.Click
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.Settle1()
                Me.flpCategoriesTA.Enabled = False
                Me.flpItemsTA.Enabled = False
                Me.lblSet.Text = "Not Allowed"
                Me.DataGridView3.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub DataGridView3_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellClick
        Try
            Dim a7a As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
            OldQty.Text = a7a.Cells(2).Value
        Catch ex As Exception

        End Try
    End Sub

    ' Token: 0x06002CD0 RID: 11472 RVA: 0x001E5DE4 File Offset: 0x001E3FE4
    Private Sub DataGridView3_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView3.MouseClick
        Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not Allowed", False) = 0
            If flag2 Then
                Me.btnPlus1.Enabled = False
                Me.btnCancel1.Enabled = False
                Me.btnChangeRate1.Enabled = False
                Me.btnMinus1.Enabled = False
                Me.btnChangeQty1.Enabled = False
                Me.Button12.Enabled = False

            Else
                Try
                    For Each obj As Object In Me.DataGridView3.SelectedRows
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.btnPlus1.Enabled = True
                        Me.btnCancel1.Enabled = True
                        Me.btnChangeRate1.Enabled = True
                        Me.btnNotes1.Enabled = True
                        Me.btnChangeQty1.Enabled = True
                        Me.Button12.Enabled = True
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                        If flag3 Then
                            Me.btnMinus1.Enabled = True
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06002CD1 RID: 11473 RVA: 0x001E5F40 File Offset: 0x001E4140
    Private Sub btnNewBill2_Click(sender As Object, e As EventArgs) Handles btnNewBill2.Click
        Me.Reset2()
        Me.Reset2()
    End Sub

    ' Token: 0x06002CD2 RID: 11474 RVA: 0x001E5F54 File Offset: 0x001E4154
    Private Sub btnDelete2_Click(sender As Object, e As EventArgs) Handles btnDelete2.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord2()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CD3 RID: 11475 RVA: 0x001E5FBC File Offset: 0x001E41BC
    Private Sub btnGetData2_Click(sender As Object, e As EventArgs) Handles btnGetData2.Click
        frmRestaurantPOSTARecord.Reset()
        frmRestaurantPOSTARecord.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSTARecord.ShowDialog()
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "select rtrim(subtotal),rtrim(GrandTotal),rtrim(TADiscountPer),rtrim(dismon) from RestaurantPOS_BillingInfoTA where id =@d1"
        cmd.Parameters.AddWithValue("@d1", Label56.Text)
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            txtSubTotal1.Text = rdr.GetValue(0).ToString
            txtGrandTotal1.Text = rdr.GetValue(1).ToString
            txtTADiscountPer.Text = rdr.GetValue(2).ToString
            'TextBox11.Text = rdr.GetValue(3).ToString

        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Sub

    ' Token: 0x06002CD4 RID: 11476 RVA: 0x001E600C File Offset: 0x001E420C
    Private Sub btnTA1_Click(sender As Object, e As EventArgs) Handles btnTA1.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(1)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(1)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CD5 RID: 11477 RVA: 0x001E60C4 File Offset: 0x001E42C4
    Private Sub btnTA2_Click(sender As Object, e As EventArgs) Handles btnTA2.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(2)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(2)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CD6 RID: 11478 RVA: 0x001E617C File Offset: 0x001E437C
    Private Sub btnTA3_Click(sender As Object, e As EventArgs) Handles btnTA3.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(3)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(3)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CD7 RID: 11479 RVA: 0x001E6234 File Offset: 0x001E4434
    Private Sub btnTA4_Click(sender As Object, e As EventArgs) Handles btnTA4.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(4)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(4)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CD8 RID: 11480 RVA: 0x001E62EC File Offset: 0x001E44EC
    Private Sub btnTA5_Click(sender As Object, e As EventArgs) Handles btnTA5.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(5)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(5)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CD9 RID: 11481 RVA: 0x001E63A4 File Offset: 0x001E45A4
    Private Sub btnTA6_Click(sender As Object, e As EventArgs) Handles btnTA6.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(6)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(6)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CDA RID: 11482 RVA: 0x001E645C File Offset: 0x001E465C
    Private Sub btnTA7_Click(sender As Object, e As EventArgs) Handles btnTA7.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(7)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(7)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CDB RID: 11483 RVA: 0x001E6514 File Offset: 0x001E4714
    Private Sub btnTA8_Click(sender As Object, e As EventArgs) Handles btnTA8.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(8)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(8)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CDC RID: 11484 RVA: 0x001E65CC File Offset: 0x001E47CC
    Private Sub btnTA9_Click(sender As Object, e As EventArgs) Handles btnTA9.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Conversion.Val(Me.txtCash1.Text) = 0.0
            If flag2 Then
                Me.txtCash1.Text = ""
            End If
            Dim flag3 As Boolean = Me.sign_Indicator = 0
            If flag3 Then
                Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(9)
            Else
                Dim flag4 As Boolean = Me.sign_Indicator = 1
                If flag4 Then
                    Me.txtCash1.Text = Convert.ToString(9)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002CDD RID: 11485 RVA: 0x001E6688 File Offset: 0x001E4888
    Private Sub btnTAComma_Click(sender As Object, e As EventArgs) Handles btnTAComma.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim num As Integer = 0
            Dim num2 As Integer = Me.txtCash1.Text.Length - 1
            Dim flag2 As Boolean = Me.sign_Indicator <> 1
            If flag2 Then
                Dim num3 As Integer = num2
                For i As Integer = 0 To num3
                    Dim c As Char = Me.txtCash1.Text(i)
                    Dim flag3 As Boolean = c = "."c
                    If flag3 Then
                        num = 1
                    End If
                Next
                Dim flag4 As Boolean = num <> 1
                If flag4 Then
                    Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(".")
                End If
            End If
        End If
    End Sub

    ' Token: 0x06002CDE RID: 11486 RVA: 0x001E6744 File Offset: 0x001E4944
    Private Sub btnTA0_Click(sender As Object, e As EventArgs) Handles btnTA0.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Not Me.txtCash1.[ReadOnly]
            If flag2 Then
                Dim flag3 As Boolean = Me.sign_Indicator = 0
                If flag3 Then
                    Me.txtCash1.Text = Me.txtCash1.Text + Convert.ToString(0)
                Else
                    Dim flag4 As Boolean = Me.sign_Indicator = 1
                    If flag4 Then
                        Me.txtCash1.Text = Convert.ToString(0)
                        Me.sign_Indicator = 0
                    End If
                End If
                Me.fl = True
            End If
        End If
    End Sub

    ' Token: 0x06002CDF RID: 11487 RVA: 0x001E67DC File Offset: 0x001E49DC
    Private Sub btnTAx_Click(sender As Object, e As EventArgs) Handles btnTAx.Click
        Dim flag As Boolean = Not Me.txtCash1.[ReadOnly]
        If flag Then
            Me.s = Me.txtCash1.Text
            Dim length As Integer = Me.s.Length
            Dim num As Integer = length - 2
            For i As Integer = 0 To num
                Dim ptr As String = Me.x
                Me.x = ptr + Conversions.ToString(Me.s(i))
            Next
            Me.txtCash1.Text = Me.x
            Me.x = ""
        End If
    End Sub

    ' Token: 0x06002CE0 RID: 11488 RVA: 0x001E686C File Offset: 0x001E4A6C
    Private Sub btnHD1_Click(sender As Object, e As EventArgs) Handles btnHD1.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(1)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(1)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE1 RID: 11489 RVA: 0x001E690C File Offset: 0x001E4B0C
    Private Sub btnHD2_Click(sender As Object, e As EventArgs) Handles btnHD2.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(2)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(2)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE2 RID: 11490 RVA: 0x001E69AC File Offset: 0x001E4BAC
    Private Sub btnHD3_Click(sender As Object, e As EventArgs) Handles btnHD3.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(3)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(3)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE3 RID: 11491 RVA: 0x001E6A4C File Offset: 0x001E4C4C
    Private Sub btnHD4_Click(sender As Object, e As EventArgs) Handles btnHD4.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(4)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(4)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE4 RID: 11492 RVA: 0x001E6AEC File Offset: 0x001E4CEC
    Private Sub btnHD5_Click(sender As Object, e As EventArgs) Handles btnHD5.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(5)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(5)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE5 RID: 11493 RVA: 0x001E6B8C File Offset: 0x001E4D8C
    Private Sub btnHD6_Click(sender As Object, e As EventArgs) Handles btnHD6.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(6)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(6)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE6 RID: 11494 RVA: 0x001E6C2C File Offset: 0x001E4E2C
    Private Sub btnHD7_Click(sender As Object, e As EventArgs) Handles btnHD7.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(7)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(7)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE7 RID: 11495 RVA: 0x001E6CCC File Offset: 0x001E4ECC
    Private Sub btnHD8_Click(sender As Object, e As EventArgs) Handles btnHD8.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(8)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(8)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE8 RID: 11496 RVA: 0x001E6D6C File Offset: 0x001E4F6C
    Private Sub btnHD9_Click(sender As Object, e As EventArgs) Handles btnHD9.Click
        Dim flag As Boolean = Conversion.Val(Me.txtDeliveryCharges.Text) = 0.0
        If flag Then
            Me.txtDeliveryCharges.Text = ""
        End If
        Dim flag2 As Boolean = Me.sign_Indicator = 0
        If flag2 Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(9)
        Else
            Dim flag3 As Boolean = Me.sign_Indicator = 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(9)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CE9 RID: 11497 RVA: 0x001E6E10 File Offset: 0x001E5010
    Private Sub btnHDComma_Click(sender As Object, e As EventArgs) Handles btnHDComma.Click
        Dim num As Integer = 0
        Dim num2 As Integer = Me.txtDeliveryCharges.Text.Length - 1
        Dim flag As Boolean = Me.sign_Indicator <> 1
        If flag Then
            Dim num3 As Integer = num2
            For i As Integer = 0 To num3
                Dim c As Char = Me.txtDeliveryCharges.Text(i)
                Dim flag2 As Boolean = c = "."c
                If flag2 Then
                    num = 1
                End If
            Next
            Dim flag3 As Boolean = num <> 1
            If flag3 Then
                Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(".")
            End If
        End If
    End Sub

    ' Token: 0x06002CEA RID: 11498 RVA: 0x001E6EB4 File Offset: 0x001E50B4
    Private Sub btnHD0_Click(sender As Object, e As EventArgs) Handles btnHD0.Click
        Dim flag As Boolean = Me.sign_Indicator = 0
        If flag Then
            Me.txtDeliveryCharges.Text = Me.txtDeliveryCharges.Text + Convert.ToString(0)
        Else
            Dim flag2 As Boolean = Me.sign_Indicator = 1
            If flag2 Then
                Me.txtDeliveryCharges.Text = Convert.ToString(0)
                Me.sign_Indicator = 0
            End If
        End If
        Me.fl = True
    End Sub

    ' Token: 0x06002CEB RID: 11499 RVA: 0x001E6F24 File Offset: 0x001E5124
    Private Sub btnHDx_Click(sender As Object, e As EventArgs) Handles btnHDx.Click
        Me.s = Me.txtDeliveryCharges.Text
        Dim length As Integer = Me.s.Length
        Dim num As Integer = length - 2
        For i As Integer = 0 To num
            Dim ptr As String = Me.x
            Me.x = ptr + Conversions.ToString(Me.s(i))
        Next
        Me.txtDeliveryCharges.Text = Me.x
        Me.x = ""
    End Sub

    ' Token: 0x06002CEC RID: 11500 RVA: 0x001E6F9D File Offset: 0x001E519D
    Private Sub btnNotes2_Click(sender As Object, e As EventArgs) Handles btnNotes2.Click
        frmNotes1.lblSet.Text = "HD"
        frmNotes1.Reset()
        frmNotes1.ShowDialog()
    End Sub

    ' Token: 0x06002CED RID: 11501 RVA: 0x001E6FDC File Offset: 0x001E51DC
    Private Sub btnDelete3_Click(sender As Object, e As EventArgs) Handles btnDelete3.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord3()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CEE RID: 11502 RVA: 0x001E7044 File Offset: 0x001E5244
    Private Sub btnGetData3_Click(sender As Object, e As EventArgs) Handles btnGetData3.Click
        frmRestaurantPOSHDRecord.Reset()
        frmRestaurantPOSHDRecord.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSHDRecord.ShowDialog()
    End Sub

    ' Token: 0x06002CEF RID: 11503 RVA: 0x001E7092 File Offset: 0x001E5292
    Private Sub btnNewBill3_Click(sender As Object, e As EventArgs) Handles btnNewBill3.Click
        Me.Reset3()
        Me.Reset3()
    End Sub

    ' Token: 0x06002CF0 RID: 11504 RVA: 0x001E70A4 File Offset: 0x001E52A4
    Private Sub btnSave3_Click(sender As Object, e As EventArgs) Handles btnSave3.Click
        Try
            If frmLogin.UserType.Text = "Cashier" Then
                dis.Enabled = False
                disres.Enabled = False

            End If
        Catch ex As Exception

        End Try
        ' The following expression was wrapped in a checked-statement
        Try
            Dim flag As Boolean = Me.DataGridView4.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.cmbcustname.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please enter customer name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbcustname.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtAddress.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter address", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtAddress.Focus()
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.cmbphone.Text, "", False) = 0
                        If flag4 Then
                            MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.cmbphone.Focus()
                        Else
                            Dim flag5 As Boolean = Operators.CompareString(Me.lblPaymentMode2.Text, "", False) = 0
                            If flag5 Then
                                MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.lblPaymentMode2.Focus()
                            Else

                                Dim flag7 As Boolean = Operators.CompareString(Me.txtDeliveryCharges.Text, "", False) = 0
                                If flag7 Then
                                    MessageBox.Show("Please enter delivery charges", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Me.txtDeliveryCharges.Focus()
                                Else

                                    If frmLogin.UserType.Text = "Super Admin" Or frmLogin.UserType.Text = "Admin" Then
                                        Dim flag8 As Boolean = Operators.CompareString(Me.lblPaymentMode2.Text, "RPOS Card", False) = 0
                                        If flag8 Then
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                                            ModClasses.cmd = New SqlCommand(cmdText)
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                            Dim flag9 As Boolean = ModClasses.rdr.Read()
                                            If flag9 Then
                                                Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                                            Else
                                                Me.a = 0D
                                            End If
                                            ModClasses.con.Close()
                                            Dim flag10 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal2.Text)
                                            If flag10 Then
                                                MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                Return
                                            End If
                                        End If
                                        Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                                        Dim num As Integer = Me.DataGridView4.Rows.Count - 1
                                        For i As Integer = 0 To num
                                            Dim text As String = Conversions.ToString(Me.DataGridView4.Rows(i).Cells(0).Value)
                                            Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView4.Rows(i).Cells(2).Value))
                                            Dim flag11 As Boolean = Not dictionary.ContainsKey(text)
                                            If flag11 Then
                                                dictionary.Add(text, num2)
                                            Else
                                                Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                                                Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                                                Dim text2 As String = text
                                                Dim key As String = text2
                                                dictionary2(text2) = dictionary3(key) + num2
                                            End If
                                        Next
                                        Try
                                            For Each text3 As String In dictionary.Keys
                                                Me.i2 = dictionary(text3)
                                                Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                                                sqlConnection.Open()
                                                Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_Store where Dish=@d1", sqlConnection)
                                                sqlCommand.Parameters.AddWithValue("@d1", text3)
                                                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                                                Dim dataSet As DataSet = New DataSet()
                                                sqlDataAdapter.Fill(dataSet)
                                                sqlConnection.Close()
                                                Dim flag12 As Boolean = dataSet.Tables(0).Rows.Count > 0
                                                If flag12 Then
                                                    Me.i1 = Conversions.ToInteger(dataSet.Tables(0).Rows(0)("Qty"))
                                                    Dim flag13 As Boolean = Conversion.Val(Me.i2) > Conversion.Val(Me.i1)
                                                    If flag13 Then
                                                        MessageBox.Show("added qty. to grid are more than" & vbCrLf & "available qty. of item name '" + text3 + "'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                        Me.DataGridView4.ClearSelection()
                                                        Me.Clear()
                                                        Return
                                                    End If
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator As Dictionary(Of String, Integer).KeyCollection.Enumerator
                                            CType(enumerator, IDisposable).Dispose()
                                        End Try
                                        Try
                                            For Each obj As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                                                Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                Dim cmdText2 As String = "select Dish from Recipe where Dish=@d1"
                                                ModClasses.cmd = New SqlCommand(cmdText2)
                                                ModClasses.cmd.Connection = ModClasses.con
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                                Dim flag14 As Boolean = ModClasses.rdr.Read()
                                                If flag14 Then
                                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                    ModClasses.con.Open()
                                                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                                    Me.dgw.Rows.Clear()
                                                    While ModClasses.rdr.Read()
                                                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                                    End While
                                                    ModClasses.con.Close()
                                                    Try
                                                        For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                            Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                                            Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                                            sqlConnection2.Open()
                                                            Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection2)
                                                            sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                                            Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                                            Dim dataSet2 As DataSet = New DataSet()
                                                            sqlDataAdapter2.Fill(dataSet2)
                                                            Dim flag15 As Boolean = Me.DataGridView4.Rows.Count > 1
                                                            Dim num6 As Integer
                                                            If flag15 Then
                                                                Dim num3 As Integer = Me.DataGridView4.RowCount - 2
                                                                For j As Integer = 0 To num3
                                                                    Dim num4 As Integer = j + 1
                                                                    Dim num5 As Integer = Me.DataGridView4.RowCount - 1
                                                                    For k As Integer = num4 To num5
                                                                        Dim flag16 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView4.Rows(j).Cells(0).Value, Me.DataGridView4.Rows(k).Cells(0).Value, False)
                                                                        If flag16 Then
                                                                            num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                                        End If
                                                                    Next
                                                                Next
                                                            Else
                                                                num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                                            End If
                                                            Dim flag17 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                                            If flag17 Then
                                                                Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                                                Dim flag18 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                                                If flag18 Then
                                                                    MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                                    Me.DataGridView4.ClearSelection()
                                                                    Me.Clear()
                                                                    Return
                                                                End If
                                                            End If
                                                            sqlConnection2.Close()
                                                        Next
                                                    Finally
                                                        Dim enumerator3 As IEnumerator
                                                        If TypeOf enumerator3 Is IDisposable Then
                                                            TryCast(enumerator3, IDisposable).Dispose()
                                                        End If
                                                    End Try
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator2 As IEnumerator
                                            If TypeOf enumerator2 Is IDisposable Then
                                                TryCast(enumerator2, IDisposable).Dispose()
                                            End If
                                        End Try
                                        Me.Settle2()
                                        Try
                                            For Each obj3 As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                                                Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                Dim cmdText3 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                                                ModClasses.cmd = New SqlCommand(cmdText3)
                                                ModClasses.cmd.Connection = ModClasses.con
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                                Dim flag19 As Boolean = ModClasses.rdr.Read()
                                                If flag19 Then
                                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                    ModClasses.con.Open()
                                                    Dim cmdText4 As String = "Update Temp_Stock_store set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(2).Value))) + " where Dish=@d1"
                                                    ModClasses.cmd = New SqlCommand(cmdText4)
                                                    ModClasses.cmd.Connection = ModClasses.con
                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                                    ModClasses.cmd.ExecuteReader()
                                                    ModClasses.con.Close()
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator4 As IEnumerator
                                            If TypeOf enumerator4 Is IDisposable Then
                                                TryCast(enumerator4, IDisposable).Dispose()
                                            End If
                                        End Try
                                        Try
                                            For Each obj4 As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                                                Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                Dim cmdText5 As String = "select Dish from Recipe where Dish=@d1"
                                                ModClasses.cmd = New SqlCommand(cmdText5)
                                                ModClasses.cmd.Connection = ModClasses.con
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                                Dim flag20 As Boolean = ModClasses.rdr.Read()
                                                If flag20 Then
                                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                    ModClasses.con.Open()
                                                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                                    Me.dgw.Rows.Clear()
                                                    While ModClasses.rdr.Read()
                                                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                                    End While
                                                    ModClasses.con.Close()
                                                    Try
                                                        For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                            Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                            ModClasses.con.Open()
                                                            Dim cmdText6 As String = "Update Temp_Stock_RM set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                                            ModClasses.cmd = New SqlCommand(cmdText6)
                                                            ModClasses.cmd.Connection = ModClasses.con
                                                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                                            ModClasses.cmd.ExecuteReader()
                                                            ModClasses.con.Close()
                                                        Next
                                                    Finally
                                                        Dim enumerator6 As IEnumerator
                                                        If TypeOf enumerator6 Is IDisposable Then
                                                            TryCast(enumerator6, IDisposable).Dispose()
                                                        End If
                                                    End Try
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator5 As IEnumerator
                                            If TypeOf enumerator5 Is IDisposable Then
                                                TryCast(enumerator5, IDisposable).Dispose()
                                            End If
                                        End Try
                                        Me.auto3()



                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText7 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoHD( Id,BillNo, BillDate,SubTotal,HomeDeliveryCharges, GrandTotal,Operator,CustomerName,Address,ContactNo,PaymentMode,day_num,PayCount,HDDiscountPer,Paydate,Member_ID,approved,payed) Values (" + Me.txtBillID2.Text + "," + Me.lblBillNo2.Text + ",@d1," + Me.txtSubTotal.Text + "," + Me.txtDeliveryCharges.Text + "," + Me.txtGrandTotal2.Text + ",@d2,@d3,@d4,@d5,@d6," + Me.TextBox3.Text + ",@d7," + Me.txtHDDiscountPer.Text + ",@d8,@d9,@d10,@d11)"})
                                        ModClasses.cmd = New SqlCommand(cmdText7)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbcustname.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtAddress.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.cmbphone.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d6", Me.lblPaymentMode2.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d7", Me.TextBox2.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d8", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
                                        Dim flag21 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                                        If flag21 Then
                                            ModClasses.cmd.Parameters.AddWithValue("@d9", "")
                                        Else
                                            ModClasses.cmd.Parameters.AddWithValue("@d9", Me.lblMemberID.Text)
                                        End If
                                        ModClasses.cmd.Parameters.AddWithValue("@d10", "Yes")
                                        ModClasses.cmd.Parameters.AddWithValue("@d11", TextBox8.Text)

                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.ExecuteReader()
                                        ModClasses.con.Close()
                                        Dim pay_date As String
                                        Dim bill_id, cus_id, total, day_num, pay_count, payed, value, id As Integer
                                        bill_id = Conversion.Val(lblBillNo2.Text)
                                        cus_id = Conversion.Val(lblMemberID.Text)
                                        total = Conversion.Val(txtGrandTotal2.Text)
                                        day_num = Conversion.Val(TextBox3.Text)
                                        pay_count = Conversion.Val(TextBox2.Text)
                                        pay_date = DateTimePicker1.Value.ToString("dd/MM/yyyy")
                                        payed = Conversion.Val(TextBox8.Text)
                                        id = Conversion.Val(Me.txtBillID2.Text)
                                        value = Conversion.Val(txtGrandTotal2.Text) / Conversion.Val(TextBox2.Text)


                                        Dim Num20 As Integer = 0
                                        Dim a7a3 As String
                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim sql3 As String = ("SELECT MAX(id) from pay")
                                        cmd = New SqlCommand(sql3)
                                        cmd.Connection = con
                                        If (IsDBNull(cmd.ExecuteScalar)) Then
                                            Num20 = 1
                                            a7a3 = Num20.ToString
                                        Else
                                            Num20 = cmd.ExecuteScalar + 1
                                            a7a3 = Num20.ToString

                                        End If
                                        cmd.Dispose()
                                        con.Close()
                                        con.Dispose()
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText20 As String = String.Concat(New String() {"insert into pay(id,cust_id,bill_id,payed_mony,payed_count,payed_value,pay_num,payed_date) VALUES (@d1,@d2,", bill_id, ",", total, ",@d3,@d4,@d5,@d6)"})
                                        ModClasses.cmd = New SqlCommand(cmdText20)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", a7a3)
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
                                            count = Conversion.Val(TextBox2.Text) - (jooker)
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
                                            ModClasses.cmd.Parameters.AddWithValue("@d2", a7a3)
                                            ModClasses.cmd.Parameters.AddWithValue("@d3", value)
                                            ModClasses.cmd.Parameters.AddWithValue("@d4", total)
                                            ModClasses.cmd.Parameters.AddWithValue("@d5", reming)
                                            ModClasses.cmd.Parameters.AddWithValue("@d6", count)
                                            ModClasses.cmd.Parameters.AddWithValue("@d7", a)
                                            ModClasses.cmd.Parameters.AddWithValue("@d8", "No")

                                            ModClasses.cmd.ExecuteReader()
                                            ModClasses.con.Close()

                                        Next
                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim a7a As Integer
                                        Dim sql As String = ("SELECT MAX(OP_ID) from RestaurantPOS_OrderedProductBillHD")
                                        cmd = New SqlCommand(sql)
                                        cmd.Connection = con
                                        If (IsDBNull(cmd.ExecuteScalar)) Then
                                            num = 1
                                            a7a = num.ToString
                                        Else
                                            num = cmd.ExecuteScalar + 1
                                            a7a = num.ToString

                                        End If
                                        cmd.Dispose()
                                        con.Close()
                                        con.Dispose()
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductBillHD(OP_ID,BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category) VALUES (@d0," + Me.txtBillID2.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                                        ModClasses.cmd = New SqlCommand(cmdText8)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Prepare()
                                        Try
                                            For Each obj6 As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                                                Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                                                Dim flag22 As Boolean = Not dataGridViewRow6.IsNewRow
                                                If flag22 Then
                                                    ModClasses.cmd.Parameters.AddWithValue("@d0", a7a + 1)

                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                                                    Dim flag23 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                                    If flag23 Then
                                                        ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                                    Else
                                                        ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                                    End If
                                                    Dim flag24 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                                                    If flag24 Then
                                                        ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                                    Else
                                                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value))
                                                    End If
                                                    ModClasses.cmd.ExecuteNonQuery()
                                                    ModClasses.cmd.Parameters.Clear()
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator7 As IEnumerator
                                            If TypeOf enumerator7 Is IDisposable Then
                                                TryCast(enumerator7, IDisposable).Dispose()
                                            End If
                                        End Try
                                        ModClasses.con.Close()









                                        Dim st As String = "added the new restaurant pos(home delivery) record having bill no. '" + Me.lblBillNo2.Text + "'"
                                        ModFunc.LogFunc(Me.lblUser.Text, st)
                                        ModClasses.con.Close()
                                        Me.GetTransID()
                                        Dim flag25 As Boolean = Operators.CompareString(Me.lblPaymentMode2.Text, "كاش", False) = 0
                                        If flag25 Then
                                            ModFunc.LedgerSave(DateTime.Today, "Cash Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal2.Text)), "")
                                        Else
                                            Dim flag26 As Boolean = Operators.CompareString(Me.lblPaymentMode2.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode2.Text, "Debit Card", False) = 0
                                            If flag26 Then
                                                ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal2.Text)), "")
                                            Else
                                                Dim flag27 As Boolean = Operators.CompareString(Me.lblPaymentMode2.Text, "RPOS Card", False) = 0
                                                If flag27 Then
                                                    ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal2.Text)), "")
                                                    ' ModFunc.MemberLedgerSave(DateTime.Today, CInt(Math.Round(Conversion.Val(Me.txtTransID.Text))), Me.lblBillNo2.Text, "Paid for home delivery bill", New Decimal(Conversion.Val(Me.txtGrandTotal2.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                                Else
                                                    ModFunc.LedgerSave(DateTime.Today, "Wallet Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal2.Text)), "")
                                                End If
                                            End If
                                        End If
                                        Me.btnSave3.Enabled = False
                                        'Me.Print3()
                                        Dim flag28 As Boolean = ModFunc.CheckForInternetConnection()
                                        If flag28 Then
                                            Me.Cursor = Cursors.WaitCursor
                                            Me.Timer2.Enabled = True
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText9 As String = "select RTRIM(APIURL) from SMSSetting where IsDefault='Yes' and IsEnabled='Yes'"
                                            ModClasses.cmd = New SqlCommand(cmdText9)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                            Dim flag29 As Boolean = ModClasses.rdr.Read()
                                            If flag29 Then
                                                Dim st2 As String = Conversions.ToString(ModClasses.rdr.GetValue(0))
                                                Dim text4 As String = Me.lblBillNo2.Text
                                                text4 = text4.Remove(0, 1)
                                                Dim st3 As String = "Hello, " + Me.cmbcustname.Text + " you have successfully placed your order having bill no. " + text4 + vbCrLf & "Thank you for choosing us"
                                                ModFunc.SMSFunc(Me.cmbphone.Text.Trim(), st3, st2)
                                                Dim flag30 As Boolean = ModClasses.rdr IsNot Nothing
                                                If flag30 Then
                                                    ModClasses.rdr.Close()
                                                End If
                                            End If
                                        End If
                                        Me.Reset3()
                                    Else



                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText7 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoHD( Id,BillNo, BillDate,SubTotal,HomeDeliveryCharges, GrandTotal,Operator,CustomerName,Address,ContactNo,PaymentMode,day_num,PayCount,HDDiscountPer,Paydate,Member_ID,approved,payed) Values (" + Me.txtBillID2.Text + "," + Me.lblBillNo2.Text + ",@d1," + Me.txtSubTotal.Text + "," + Me.txtDeliveryCharges.Text + "," + Me.txtGrandTotal2.Text + ",@d2,@d3,@d4,@d5,@d6," + Me.TextBox3.Text + ",@d7," + Me.txtHDDiscountPer.Text + ",@d8,@d9,@d10,@d11)"})
                                        ModClasses.cmd = New SqlCommand(cmdText7)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbcustname.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtAddress.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.cmbphone.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d6", Me.lblPaymentMode2.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d7", Me.TextBox2.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d8", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
                                        Dim flag21 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                                        If flag21 Then
                                            ModClasses.cmd.Parameters.AddWithValue("@d9", "")
                                        Else
                                            ModClasses.cmd.Parameters.AddWithValue("@d9", Me.lblMemberID.Text)
                                        End If
                                        ModClasses.cmd.Parameters.AddWithValue("@d10", "pending")
                                        ModClasses.cmd.Parameters.AddWithValue("@d11", TextBox8.Text)

                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.ExecuteReader()
                                        ModClasses.con.Close()

                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim sql As String = ("SELECT MAX(OP_ID) from RestaurantPOS_OrderedProductBillHD")
                                        cmd = New SqlCommand(sql)
                                        cmd.Connection = con
                                        Dim num, a7a As Integer
                                        If (IsDBNull(cmd.ExecuteScalar)) Then
                                            num = 1
                                            a7a = num.ToString
                                        Else
                                            num = cmd.ExecuteScalar + 1
                                            a7a = num.ToString

                                        End If
                                        cmd.Dispose()
                                        con.Close()
                                        con.Dispose()
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductBillHD(OP_ID,BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category) VALUES (@d0," + Me.txtBillID2.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                                        ModClasses.cmd = New SqlCommand(cmdText8)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Prepare()
                                        Try
                                            For Each obj6 As Object In CType(Me.DataGridView4.Rows, IEnumerable)
                                                Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                                                Dim flag22 As Boolean = Not dataGridViewRow6.IsNewRow
                                                If flag22 Then
                                                    ModClasses.cmd.Parameters.AddWithValue("@d0", a7a + 1)

                                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                                    ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                                                    Dim flag23 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                                    If flag23 Then
                                                        ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                                    Else
                                                        ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                                    End If
                                                    Dim flag24 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                                                    If flag24 Then
                                                        ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                                    Else
                                                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value))
                                                    End If
                                                    ModClasses.cmd.ExecuteNonQuery()
                                                    ModClasses.cmd.Parameters.Clear()
                                                End If
                                            Next
                                        Finally
                                            Dim enumerator7 As IEnumerator
                                            If TypeOf enumerator7 Is IDisposable Then
                                                TryCast(enumerator7, IDisposable).Dispose()
                                            End If
                                        End Try
                                        ModClasses.con.Close()
                                        Me.Reset3()

                                    End If

                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF1 RID: 11505 RVA: 0x001E897C File Offset: 0x001E6B7C
    Private Sub GetTransID()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT MAX(ID) FROM MemberLedger"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Connection = ModClasses.con
        Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
        If flag Then
            Dim num As Integer = 1
            Me.txtTransID.Text = num.ToString()
        Else
            Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
            Me.txtTransID.Text = num.ToString()
        End If
        ModClasses.cmd.Dispose()
        ModClasses.con.Close()
        ModClasses.con.Dispose()
    End Sub

    ' Token: 0x06002CF2 RID: 11506 RVA: 0x001E8A48 File Offset: 0x001E6C48
    Private Sub btnSettle2_Click(sender As Object, e As EventArgs) Handles btnSettle2.Click
        Try
            Dim flag As Boolean = Me.DataGridView4.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Me.Settle2()
                Me.flpCategoriesHD.Enabled = False
                Me.flpItemsHD.Enabled = False
                Me.lblSet.Text = "Not Allowed"
                Me.DataGridView4.ClearSelection()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF3 RID: 11507 RVA: 0x001E8AF8 File Offset: 0x001E6CF8
    Private Sub frmRestaurantPOS_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        Dim flag As Boolean = MyBase.WindowState = FormWindowState.Maximized
        If flag Then
            Me.txtParcelCharges.TextAlign = HorizontalAlignment.Right
            Me.txtSubTotal.TextAlign = HorizontalAlignment.Right
            Me.txtSubTotal1.TextAlign = HorizontalAlignment.Right
            Me.txtGrandTotal1.TextAlign = HorizontalAlignment.Right
            Me.txtDeliveryCharges.TextAlign = HorizontalAlignment.Right
            Me.txtGrandTotal2.TextAlign = HorizontalAlignment.Right
        End If
    End Sub

    ' Token: 0x06002CF4 RID: 11508 RVA: 0x001E8B64 File Offset: 0x001E6D64
    Private Sub btnPlus2_Click(sender As Object, e As EventArgs) Handles btnPlus2.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView4.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData2()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) + 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) + Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food3()
                    value = Math.Round(value, 2)
                    Me.lblBalance2.Text = Conversions.ToString(value)
                    Me.txtSubTotal.Text = Conversions.ToString(value)
                    Me.Calc2()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus2.Enabled = True
                    Else
                        Me.btnMinus2.Enabled = False
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF5 RID: 11509 RVA: 0x001E8FA4 File Offset: 0x001E71A4
    Private Sub btnMinus2_Click(sender As Object, e As EventArgs) Handles btnMinus2.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView4.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData2()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus2.Enabled = False
                        Exit For
                    End If
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) - 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) - Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) - Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) - Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) - Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) - Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food3()
                    value = Math.Round(value, 2)
                    Me.lblBalance2.Text = Conversions.ToString(value)
                    Me.txtSubTotal.Text = Conversions.ToString(value)
                    Me.Calc2()
                    Me.Clear1()
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF6 RID: 11510 RVA: 0x001E93D8 File Offset: 0x001E75D8
    Private Sub btnCancel2_Click(sender As Object, e As EventArgs) Handles btnCancel2.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView4.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView4.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food3()
            value = Math.Round(value, 2)
            Me.lblBalance2.Text = Conversions.ToString(value)
            Me.txtSubTotal.Text = Conversions.ToString(value)
            Me.Compute()
            Me.Calc2()
            Me.Clear3()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF7 RID: 11511 RVA: 0x001E94D0 File Offset: 0x001E76D0
    Private Sub btnChangeRate1_Click(sender As Object, e As EventArgs) Handles btnChangeRate1.Click
        Try
            frmChangeRate.lblSet.Text = "Takeaway"
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                frmChangeRate.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeRate.txtR.Text = Me.txtTADiscountPer.Text
            End If
            frmChangeRate.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002CF8 RID: 11512 RVA: 0x001E95B8 File Offset: 0x001E77B8
    Private Sub DataGridView4_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView4.MouseClick
        Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not Allowed", False) = 0
            If flag2 Then
                Me.btnPlus2.Enabled = False
                Me.btnCancel2.Enabled = False
                Me.btnChangeRate2.Enabled = False
                Me.btnMinus2.Enabled = False
                Me.btnChangeQty2.Enabled = False
            Else
                Try
                    For Each obj As Object In Me.DataGridView4.SelectedRows
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.btnPlus2.Enabled = True
                        Me.btnCancel2.Enabled = True
                        Me.btnChangeRate2.Enabled = True
                        Me.btnNotes2.Enabled = True
                        Me.btnChangeQty2.Enabled = True
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                        If flag3 Then
                            Me.btnMinus2.Enabled = True
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06002CF9 RID: 11513 RVA: 0x001E36B8 File Offset: 0x001E18B8
    Private Sub txtGrandTotal_TextChanged(sender As Object, e As EventArgs) Handles txtGrandTotal.TextChanged
        Me.Calc()
    End Sub

    ' Token: 0x06002CFA RID: 11514 RVA: 0x001E36B8 File Offset: 0x001E18B8
    Private Sub txtChange_TextChanged(sender As Object, e As EventArgs) Handles txtChange.TextChanged
        Me.Calc()
    End Sub

    ' Token: 0x06002CFB RID: 11515 RVA: 0x001E9714 File Offset: 0x001E7914
    Private Sub txtCash1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCash1.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtParcelCharges.Text
                Dim selectionStart As Integer = Me.txtParcelCharges.SelectionStart
                Dim selectionLength As Integer = Me.txtParcelCharges.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002CFC RID: 11516 RVA: 0x001E980C File Offset: 0x001E7A0C
    Private Sub txtDeliveryCharges_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDeliveryCharges.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtDeliveryCharges.Text
                Dim selectionStart As Integer = Me.txtDeliveryCharges.SelectionStart
                Dim selectionLength As Integer = Me.txtDeliveryCharges.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002CFD RID: 11517 RVA: 0x001E9901 File Offset: 0x001E7B01
    Private Sub txtSubTotal_TextChanged(sender As Object, e As EventArgs) Handles txtSubTotal.TextChanged
        Me.Calc2()
    End Sub

    ' Token: 0x06002CFE RID: 11518 RVA: 0x001E9901 File Offset: 0x001E7B01
    Private Sub txtDeliveryCharges_TextChanged(sender As Object, e As EventArgs) Handles txtDeliveryCharges.TextChanged
        Me.Calc1()
    End Sub

    ' Token: 0x06002CFF RID: 11519 RVA: 0x001E9901 File Offset: 0x001E7B01
    Private Sub txtGrandTotal2_TextChanged(sender As Object, e As EventArgs) Handles txtGrandTotal2.TextChanged
        Me.Calc2()
    End Sub

    ' Token: 0x06002D00 RID: 11520 RVA: 0x001E990B File Offset: 0x001E7B0B
    Private Sub btnPrint2_Click(sender As Object, e As EventArgs) Handles btnPrint2.Click
        Me.Print2()
        Reset2()
    End Sub

    ' Token: 0x06002D01 RID: 11521 RVA: 0x001E9915 File Offset: 0x001E7B15
    Private Sub btnPrint3_Click(sender As Object, e As EventArgs) Handles btnPrint3.Click
        Me.Print3()
    End Sub

    ' Token: 0x06002D02 RID: 11522 RVA: 0x001E9920 File Offset: 0x001E7B20
    Private Sub btnChangeRate2_Click(sender As Object, e As EventArgs) Handles btnChangeRate2.Click
        Try
            frmChangeRate.lblSet.Text = "Home Delivery"
            Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView4.SelectedRows(0)
                frmChangeRate.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeRate.txtR.Text = Me.txtHDDiscountPer.Text
            End If
            frmChangeRate.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D03 RID: 11523 RVA: 0x001E9A08 File Offset: 0x001E7C08
    Private Sub btnSelection_Click(sender As Object, e As EventArgs)

        frmCustomer.Reset()
        frmCustomer.Label2.Text = "DV"
        frmCustomer.ShowDialog()
    End Sub

    ' Token: 0x06002D04 RID: 11524 RVA: 0x001E9A2C File Offset: 0x001E7C2C
    Private Sub DataGridView3_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles DataGridView3.MouseDoubleClick
        'Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
        'If flag Then
        '    Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
        '    frmNotes.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
        '    frmNotes.lblSet.Text = "TA"
        '    frmNotes.ShowDialog()
        'End If
    End Sub

    ' Token: 0x06002D05 RID: 11525 RVA: 0x001E9ABC File Offset: 0x001E7CBC
    Private Sub DataGridView4_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles DataGridView4.MouseDoubleClick
        Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
        If flag Then
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView4.SelectedRows(0)
            frmNotes.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
            frmNotes.lblSet.Text = "HD"
            frmNotes.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D06 RID: 11526 RVA: 0x001E9B4C File Offset: 0x001E7D4C
    Private Sub btnChangeQty1_Click(sender As Object, e As EventArgs) Handles btnChangeQty1.Click
        Try
            frmChangeQty.lblSet.Text = "Takeaway"
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                frmChangeQty.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)

                frmChangeQty.txtQ.Text = Me.txtTADiscountPer.Text
            End If
            frmChangeQty.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D07 RID: 11527 RVA: 0x001E9C34 File Offset: 0x001E7E34
    Private Sub btnChangeQty2_Click(sender As Object, e As EventArgs) Handles btnChangeQty2.Click
        Try
            frmChangeQty.lblSet.Text = "Home Delivery"
            Dim flag As Boolean = Me.DataGridView4.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView4.SelectedRows(0)
                frmChangeQty.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeQty.txtQ.Text = Me.txtHDDiscountPer.Text
            End If
            frmChangeQty.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D08 RID: 11528 RVA: 0x001E9D1C File Offset: 0x001E7F1C
    Public Sub OSKeyboard()
        Dim is64BitOperatingSystem As Boolean = Environment.Is64BitOperatingSystem
        If is64BitOperatingSystem Then
            Dim num As Long
            Dim flag As Boolean = frmPOS.Wow64DisableWow64FsRedirection(num)
            If flag Then
                Process.Start("osk.exe")
                frmPOS.Wow64EnableWow64FsRedirection(num)
            End If
        Else
            Process.Start("osk.exe")
        End If
    End Sub

    ' Token: 0x06002D09 RID: 11529 RVA: 0x001E9D64 File Offset: 0x001E7F64
    Private Sub btnChangeQty_Click(sender As Object, e As EventArgs) Handles btnChangeQty.Click
        Try
            frmChangeQty.lblSet.Text = "KOT"
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)
                frmChangeQty.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeQty.txtQ.Text = Conversions.ToString(dataGridViewRow.Cells(14).Value)
                frmChangeQty.ShowDialog()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D0A RID: 11530 RVA: 0x001E9E58 File Offset: 0x001E8058
    Private Sub btnCash_Click(sender As Object, e As EventArgs) Handles btnCash.Click
        Me.txtCash.[ReadOnly] = False
        Me.lblPaymentMode.Text = Me.btnCash.Text
    End Sub

    ' Token: 0x06002D0B RID: 11531 RVA: 0x001E9E80 File Offset: 0x001E8080
    Private Sub btnCreditCard_Click(sender As Object, e As EventArgs) Handles btnCreditCard.Click
        Me.txtCash.[ReadOnly] = False
        Me.lblPaymentMode.Text = Me.btnCreditCard.Text
        Me.txtCash.Text = Me.txtGrandTotal.Text
        Me.txtChange.Text = "0.00"
    End Sub

    ' Token: 0x06002D0C RID: 11532 RVA: 0x001E9EDC File Offset: 0x001E80DC
    Private Sub btnDebitCard_Click(sender As Object, e As EventArgs) Handles btnDebitCard.Click
        Me.txtCash.[ReadOnly] = False
        Me.lblPaymentMode.Text = Me.btnDebitCard.Text
        Me.txtCash.Text = Me.txtGrandTotal.Text
        Me.txtChange.Text = "0.00"
    End Sub

    ' Token: 0x06002D0D RID: 11533 RVA: 0x001E9F36 File Offset: 0x001E8136
    Private Sub txtCash1_TextChanged_1(sender As Object, e As EventArgs) Handles txtCash1.TextChanged
        Me.Calc1()
    End Sub

    ' Token: 0x06002D0E RID: 11534 RVA: 0x001E9F36 File Offset: 0x001E8136
    Private Sub txtChange1_TextChanged_1(sender As Object, e As EventArgs) Handles txtChange1.TextChanged
        Me.Calc1()
    End Sub

    ' Token: 0x06002D0F RID: 11535 RVA: 0x001E9F40 File Offset: 0x001E8140
    Private Sub btnCash1_Click(sender As Object, e As EventArgs) Handles btnCash1.Click
        Me.txtCash1.[ReadOnly] = False
        Me.lblPaymentMode1.Text = Me.btnCash1.Text
    End Sub

    ' Token: 0x06002D10 RID: 11536 RVA: 0x001E9F68 File Offset: 0x001E8168
    Private Sub btnCreditCard1_Click(sender As Object, e As EventArgs) Handles btnCreditCard1.Click
        Me.txtCash1.[ReadOnly] = False
        Me.lblPaymentMode1.Text = Me.btnCreditCard1.Text
        Me.txtCash1.Text = Me.txtGrandTotal1.Text
        Me.txtChange1.Text = "0.00"
    End Sub

    ' Token: 0x06002D11 RID: 11537 RVA: 0x001E9FC4 File Offset: 0x001E81C4
    Private Sub btnDebitCard1_Click(sender As Object, e As EventArgs) Handles btnDebitCard1.Click
        If Val(lblMemberID.Text) = 0 Then
            MsgBox("برجاء اختيار العميل اولا", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Me.txtCash1.[ReadOnly] = False
        Me.lblPaymentMode1.Text = Me.btnDebitCard1.Text
        Me.txtCash1.Text = Me.txtGrandTotal1.Text
        Me.txtChange1.Text = "0.00"
    End Sub

    ' Token: 0x06002D12 RID: 11538 RVA: 0x001EA020 File Offset: 0x001E8220
    Private Sub txtCash1_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txtCash1.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtCash1.Text
                Dim selectionStart As Integer = Me.txtCash1.SelectionStart
                Dim selectionLength As Integer = Me.txtCash1.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D13 RID: 11539 RVA: 0x001EA115 File Offset: 0x001E8315
    Private Sub btnCash2_Click(sender As Object, e As EventArgs) Handles btnCash2.Click
        Me.lblPaymentMode2.Text = Me.btnCash2.Text
    End Sub

    ' Token: 0x06002D14 RID: 11540 RVA: 0x001EA12F File Offset: 0x001E832F
    Private Sub btnCreditCard2_Click(sender As Object, e As EventArgs) Handles btnCreditCard2.Click
        Me.lblPaymentMode2.Text = Me.btnCreditCard2.Text
    End Sub

    ' Token: 0x06002D15 RID: 11541 RVA: 0x001EA149 File Offset: 0x001E8349
    Private Sub btnDebitCard2_Click(sender As Object, e As EventArgs) Handles btnDebitCard2.Click
        Me.lblPaymentMode2.Text = Me.btnDebitCard2.Text
    End Sub

    ' Token: 0x06002D16 RID: 11542 RVA: 0x001EA163 File Offset: 0x001E8363
    Private Sub btnSelection1_Click(sender As Object, e As EventArgs)

        frmDeliveryPersonRecord.Reset()
        frmDeliveryPersonRecord.Label2.Text = "DV"
        frmDeliveryPersonRecord.ShowDialog()
    End Sub

    ' Token: 0x06002D17 RID: 11543 RVA: 0x001EA188 File Offset: 0x001E8388
    Private Sub btnOpenTickets_Click(sender As Object, e As EventArgs) Handles btnOpenTickets.Click
        frmOpenTicketsRecord.Reset()
        frmOpenTicketsRecord.lblUserType.Text = Me.lblUserType.Text
        frmOpenTicketsRecord.ShowDialog()
    End Sub

    ' Token: 0x06002D18 RID: 11544 RVA: 0x001EA1D8 File Offset: 0x001E83D8
    Private Sub DataGridView1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles DataGridView1.MouseDoubleClick
        Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
        If flag Then
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView1.SelectedRows(0)
            frmNotes.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
            frmNotes.lblSet.Text = "KOT"
            frmNotes.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D19 RID: 11545 RVA: 0x001EA268 File Offset: 0x001E8468
    Public Sub fillCurrencyTA()
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Me.flpTA.Visible = True
                Me.lblCurrencyValTA.Visible = False
                Me.lblCurrencyValTA.Text = ""
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT Distinct Rate, RTRIM(CurrencyCode) from Currency order by 1"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpTA.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton
                    button.BackColor = System.Drawing.Color.SpringGreen
                    button.CheckedState.Parent = Me.btnNewBill2
                    button.CustomImages.Parent = Me.btnNewBill2
                    button.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button.ForeColor = System.Drawing.SystemColors.ButtonHighlight
                    button.HoverState.Parent = Me.btnNewBill2
                    button.ShadowDecoration.Parent = Me.btnNewBill2






                    button.Text = Conversions.ToString(Operators.ConcatenateObject(Conversions.ToString(Math.Round(Conversion.Val(Me.txtSubTotal1.Text) / Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(0))), 2)) + " ", ModClasses.rdr.GetValue(1)))

                    button.Width = 100
                    button.Height = 30
                    Me.flpTA.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.btnCurrencyTA_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D1A RID: 11546 RVA: 0x001EA460 File Offset: 0x001E8660
    Public Sub fillCurrencyEB()
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Me.flpEB.Visible = True
                Me.lblCurrencyEB.Visible = False
                Me.lblCurrencyValEB.Visible = False
                Me.lblCurrencyValEB.Text = ""
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT Distinct Rate, RTRIM(CurrencyCode) from Currency order by 1"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpEB.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                    button.Text = Conversions.ToString(Operators.ConcatenateObject(Conversions.ToString(Math.Round(Conversion.Val(Me.txtGrandTotal3.Text) / Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(0))), 2)) + " ", ModClasses.rdr.GetValue(1)))
                    Dim magenta As Color = Color.Black
                    button.FillColor = magenta
                    button.FillColor2 = magenta
                    button.Width = 100
                    button.Height = 30
                    button.BorderRadius = 10
                    button.BorderThickness = 1
                    button.Animated = True
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    Me.UserButtons.Add(button)
                    Me.flpEB.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.btnCurrencyEB_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D1B RID: 11547 RVA: 0x001EA658 File Offset: 0x001E8858
    Private Sub lblBalance1_TextChanged(sender As Object, e As EventArgs) Handles lblBalance1.TextChanged
        Me.fillCurrencyTA()
    End Sub

    ' Token: 0x06002D1C RID: 11548 RVA: 0x001EA664 File Offset: 0x001E8864
    Private Sub btnCurrencyTA_Click(sender As Object, e As EventArgs)
        Try
            Me.btnRevert1.Visible = True
            Me.lblCurrencyValTA.Text = ""
            Me.DataGridView3.Enabled = False
            Me.flpItemsTA.Enabled = False
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text.Trim()
            Dim array As String() = text.Split(New Char() {" "c})
            Me.txtCash1.Text = ""
            Me.lblBalance1.Text = Conversions.ToString(text(0))
            Me.txtSubTotal1.Text = Conversions.ToString(text(0))
            Me.GetExchangeRate(array(1))
            Me.txtParcelCharges.Text = Conversions.ToString(Math.Round(Conversion.Val(Me.txtParcelCharges.Text) / Conversion.Val(Me.txtExchangeRate.Text), 2))
            Try
                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(1).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(3).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(7).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(9).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(11).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.txtSubTotal1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.lblCurrencyValTA.Visible = True
            Me.lblCurrencyValTA.Text = array(1).Trim()
            Me.flpTA.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D1D RID: 11549 RVA: 0x001EAA78 File Offset: 0x001E8C78
    Private Sub btnCurrencyEB_Click(sender As Object, e As EventArgs)
        Try
            Me.flpEB.Enabled = False
            Me.btnRevert2.Visible = True
            Me.lblCurrencyValEB.Text = ""
            Me.DataGridView5.Enabled = False
            Me.flpItemsEB.Enabled = False
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text.Trim()
            Dim array As String() = text.Split(New Char() {" "c})
            Me.txtCash3.Text = "0.00"
            Me.lblBalance3.Text = array(0)
            Me.txtGrandTotal3.Text = array(0)
            Me.GetExchangeRate(array(1))
            Try
                For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(1).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(3).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(7).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(9).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(11).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblCurrencyEB.Visible = True
            Me.lblCurrencyValEB.Visible = True
            Me.lblCurrencyValEB.Text = array(1).Trim()
            Me.flpEB.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D1E RID: 11550 RVA: 0x001EAE20 File Offset: 0x001E9020
    Public Sub ClearCash()
        Dim flag As Boolean = Conversion.Val(Me.txtCash3.Text) = 0.0
        If flag Then
            Me.txtCash3.Text = ""
        End If
    End Sub

    ' Token: 0x06002D1F RID: 11551 RVA: 0x001EAE60 File Offset: 0x001E9060
    Private Sub btnEB1_Click(sender As Object, e As EventArgs) Handles btnEB1.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(1)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(1)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D20 RID: 11552 RVA: 0x001EAEEC File Offset: 0x001E90EC
    Private Sub btnEB2_Click(sender As Object, e As EventArgs) Handles btnEB2.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(2)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(2)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D21 RID: 11553 RVA: 0x001EAF78 File Offset: 0x001E9178
    Private Sub btnEB3_Click(sender As Object, e As EventArgs) Handles btnEB3.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(3)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(3)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D22 RID: 11554 RVA: 0x001EB004 File Offset: 0x001E9204
    Private Sub btnEB4_Click(sender As Object, e As EventArgs) Handles btnEB4.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(4)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(4)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D23 RID: 11555 RVA: 0x001EB090 File Offset: 0x001E9290
    Private Sub btnEB5_Click(sender As Object, e As EventArgs) Handles btnEB5.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(5)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(5)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D24 RID: 11556 RVA: 0x001EB11C File Offset: 0x001E931C
    Private Sub btnEB6_Click(sender As Object, e As EventArgs) Handles btnEB6.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(6)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(6)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D25 RID: 11557 RVA: 0x001EB1A8 File Offset: 0x001E93A8
    Private Sub btnEB7_Click(sender As Object, e As EventArgs) Handles btnEB7.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(7)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(7)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D26 RID: 11558 RVA: 0x001EB234 File Offset: 0x001E9434
    Private Sub btnEB8_Click(sender As Object, e As EventArgs) Handles btnEB8.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(8)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(8)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D27 RID: 11559 RVA: 0x001EB2B8 File Offset: 0x001E94B8
    Private Sub btnEB9_Click(sender As Object, e As EventArgs) Handles btnEB9.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(9)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(9)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D28 RID: 11560 RVA: 0x001EB344 File Offset: 0x001E9544
    Private Sub btnEBDot_Click(sender As Object, e As EventArgs) Handles btnEBDot.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim num As Integer = 0
            Dim num2 As Integer = Me.txtCash3.Text.Length - 1
            Dim flag2 As Boolean = Me.sign_Indicator <> 1
            If flag2 Then
                Dim num3 As Integer = num2
                For i As Integer = 0 To num3
                    Dim c As Char = Me.txtCash3.Text(i)
                    Dim flag3 As Boolean = c = "."c
                    If flag3 Then
                        num = 1
                    End If
                Next
                Dim flag4 As Boolean = num <> 1
                If flag4 Then
                    Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(".")
                End If
            End If
        End If
    End Sub

    ' Token: 0x06002D29 RID: 11561 RVA: 0x001EB408 File Offset: 0x001E9608
    Private Sub btnEB0_Click(sender As Object, e As EventArgs) Handles btnEB0.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.ClearCash()
            Dim flag2 As Boolean = Me.sign_Indicator = 0
            If flag2 Then
                Me.txtCash3.Text = Me.txtCash3.Text + Convert.ToString(0)
            Else
                Dim flag3 As Boolean = Me.sign_Indicator = 1
                If flag3 Then
                    Me.txtCash3.Text = Convert.ToString(0)
                    Me.sign_Indicator = 0
                End If
            End If
            Me.fl = True
        End If
    End Sub

    ' Token: 0x06002D2A RID: 11562 RVA: 0x001EB494 File Offset: 0x001E9694
    Private Sub btnEBx_Click(sender As Object, e As EventArgs) Handles btnEBx.Click
        Dim flag As Boolean = Not Me.txtCash3.[ReadOnly]
        If flag Then
            Me.s = Me.txtCash3.Text
            Dim length As Integer = Me.s.Length
            Dim num As Integer = length - 2
            For i As Integer = 0 To num
                Dim ptr As String = Me.x
                Me.x = ptr + Conversions.ToString(Me.s(i))
            Next
            Me.txtCash3.Text = Me.x
            Me.x = ""
        End If
    End Sub

    ' Token: 0x06002D2B RID: 11563 RVA: 0x001EB524 File Offset: 0x001E9724
    Private Sub btnDelete4_Click(sender As Object, e As EventArgs) Handles btnDelete4.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord4()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D2C RID: 11564 RVA: 0x001EB58C File Offset: 0x001E978C
    Private Sub btnNewBill4_Click(sender As Object, e As EventArgs) Handles btnNewBill4.Click
        Me.Reset4()
        Me.Reset4()
    End Sub

    ' Token: 0x06002D2D RID: 11565 RVA: 0x001EB5A0 File Offset: 0x001E97A0
    Private Sub DataGridView5_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView5.MouseClick
        Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not Allowed", False) = 0
            If flag2 Then
                Me.btnPlus3.Enabled = False
                Me.btnCancel3.Enabled = False
                Me.btnChangeRate3.Enabled = False
                Me.btnMinus3.Enabled = False
                Me.btnChangeQty3.Enabled = False
            Else
                Try
                    For Each obj As Object In Me.DataGridView5.SelectedRows
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.btnPlus3.Enabled = True
                        Me.btnCancel3.Enabled = True
                        Me.btnChangeRate3.Enabled = True
                        Me.btnNotes3.Enabled = True
                        Me.btnChangeQty3.Enabled = True
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                        If flag3 Then
                            Me.btnMinus3.Enabled = True
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06002D2E RID: 11566 RVA: 0x001EB6FC File Offset: 0x001E98FC
    Private Sub DataGridView5_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles DataGridView5.MouseDoubleClick
        Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
        If flag Then
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)
            frmNotes.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
            frmNotes.lblSet.Text = "EB"
            frmNotes.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D2F RID: 11567 RVA: 0x001EB78B File Offset: 0x001E998B
    Private Sub btnNotes3_Click(sender As Object, e As EventArgs) Handles btnNotes3.Click
        frmNotes1.lblSet.Text = "EB"
        frmNotes1.Reset()
        frmNotes1.ShowDialog()
    End Sub

    ' Token: 0x06002D30 RID: 11568 RVA: 0x001EB7C8 File Offset: 0x001E99C8
    Private Sub lblBalance3_TextChanged(sender As Object, e As EventArgs) Handles lblBalance3.TextChanged
        Me.fillCurrencyEB()
    End Sub

    ' Token: 0x06002D31 RID: 11569 RVA: 0x001EB7D4 File Offset: 0x001E99D4
    Private Sub btnPlus3_Click(sender As Object, e As EventArgs) Handles btnPlus3.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView5.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData3()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) + 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) + Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food4()
                    value = Math.Round(value, 2)
                    Me.lblBalance3.Text = Conversions.ToString(value)
                    Me.txtGrandTotal3.Text = Conversions.ToString(value)
                    Me.Calc3()
                    Me.fillCurrencyEB()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus3.Enabled = True
                    Else
                        Me.btnMinus3.Enabled = False
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D32 RID: 11570 RVA: 0x001EBC1C File Offset: 0x001E9E1C
    Private Sub btnMinus3_Click(sender As Object, e As EventArgs) Handles btnMinus3.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView5.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData3()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus3.Enabled = False
                        Exit For
                    End If
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) - 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(Me.txtAmt_Food.Text)
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) - Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) - Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) - Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) - Conversion.Val(Me.txtSCAmount.Text)
                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) - Conversion.Val(Me.txtTotalAmt_Food.Text)
                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food4()
                    value = Math.Round(value, 2)
                    Me.lblBalance3.Text = Conversions.ToString(value)
                    Me.txtGrandTotal3.Text = Conversions.ToString(value)
                    Me.Calc3()
                    Me.fillCurrencyEB()
                    Me.Clear1()
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D33 RID: 11571 RVA: 0x001EC058 File Offset: 0x001EA258
    Private Sub btnCancel3_Click(sender As Object, e As EventArgs) Handles btnCancel3.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView5.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView5.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food4()
            value = Math.Round(value, 2)
            Me.lblBalance3.Text = Conversions.ToString(value)
            Me.txtGrandTotal3.Text = Conversions.ToString(value)
            Me.fillCurrencyEB()
            Me.Compute()
            Me.Calc3()
            Me.Clear4()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D34 RID: 11572 RVA: 0x001EC158 File Offset: 0x001EA358
    Private Sub btnChangeRate3_Click(sender As Object, e As EventArgs) Handles btnChangeRate3.Click
        Try
            frmChangeRate.lblSet.Text = "Express Billing"
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)
                frmChangeRate.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeRate.txtR.Text = Me.txtEBDiscountPer.Text
            End If
            frmChangeRate.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D35 RID: 11573 RVA: 0x001EC240 File Offset: 0x001EA440
    Private Sub btnChangeQty3_Click(sender As Object, e As EventArgs) Handles btnChangeQty3.Click
        Try
            frmChangeQty.lblSet.Text = "Express Billing"
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView5.SelectedRows(0)
                frmChangeQty.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)
                frmChangeQty.txtQ.Text = Me.txtEBDiscountPer.Text
            End If
            frmChangeQty.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D36 RID: 11574 RVA: 0x001EC328 File Offset: 0x001EA528
    Private Sub txtCash3_TextChanged(sender As Object, e As EventArgs) Handles txtCash3.TextChanged
        Me.Calc3()
    End Sub

    ' Token: 0x06002D37 RID: 11575 RVA: 0x001EC334 File Offset: 0x001EA534
    Private Sub txtCash3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCash3.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtCash3.Text
                Dim selectionStart As Integer = Me.txtCash3.SelectionStart
                Dim selectionLength As Integer = Me.txtCash3.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D38 RID: 11576 RVA: 0x001EC42C File Offset: 0x001EA62C
    Public Sub Print4Func1()
        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlConnection.Open()
        ModClasses.adp = New SqlDataAdapter()
        ModClasses.adp.SelectCommand = New SqlCommand("SELECT DISTINCT RTRIM(Kitchen.Kitchenname) FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductBillEB ON Category.CategoryName = RestaurantPOS_OrderedProductBillEB.Category INNER JOIN RestaurantPOS_BillingInfoEB ON RestaurantPOS_OrderedProductBillEB.BillID = RestaurantPOS_BillingInfoEB.ID where BillNo='" + Me.lblBillNo3.Text + "'", sqlConnection)
        ModClasses.ds = New DataSet("ds")
        ModClasses.adp.Fill(ModClasses.ds)
        Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        Me.CBox.Items.Clear()
        Try
            For Each obj As Object In dataTable.Rows
                Dim dataRow As DataRow = CType(obj, DataRow)
                Me.CBox.Items.Add(dataRow(0).ToString())
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        Try
            For Each value As Object In Me.CBox.Items
                Dim value2 As String = Conversions.ToString(value)
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                Dim rptRestaurantPOSEBInvoice_Kitchen As rptRestaurantPOSEBInvoice_Kitchen = New rptRestaurantPOSEBInvoice_Kitchen()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT distinct BillNote,RestaurantPOS_OrderedProductBillEB.OP_ID,SCPer,SCAmount,RestaurantPOS_OrderedProductBillEB.Notes,Operator,PaymentMode,CurrencyCode, RestaurantPOS_OrderedProductBillEB.BillID, RestaurantPOS_OrderedProductBillEB.Dish, RestaurantPOS_OrderedProductBillEB.VATPer,RestaurantPOS_OrderedProductBillEB.VATAmount, RestaurantPOS_OrderedProductBillEB.STPer, RestaurantPOS_OrderedProductBillEB.STAmount, RestaurantPOS_OrderedProductBillEB.DiscountPer, RestaurantPOS_OrderedProductBillEB.DiscountAmount,RestaurantPOS_OrderedProductBillEB.Rate, RestaurantPOS_OrderedProductBillEB.Quantity, RestaurantPOS_OrderedProductBillEB.Amount, RestaurantPOS_OrderedProductBillEB.TotalAmount,RestaurantPOS_BillingInfoEB.ID, RestaurantPOS_BillingInfoEB.BillNo, RestaurantPOS_BillingInfoEB.BillDate, RestaurantPOS_BillingInfoEB.GrandTotal,Cash,Change FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductBillEB ON Category.CategoryName = RestaurantPOS_OrderedProductBillEB.Category INNER JOIN RestaurantPOS_BillingInfoEB ON RestaurantPOS_OrderedProductBillEB.BillID = RestaurantPOS_BillingInfoEB.ID where BillNo='" + Me.lblBillNo3.Text + "' and KitchenName=@d1"
                sqlCommand.Parameters.AddWithValue("@d1", value2)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoEB")
                sqlDataAdapter.Fill(dataSet, "Category")
                sqlDataAdapter.Fill(dataSet, "Kitchen")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillEB")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                rptRestaurantPOSEBInvoice_Kitchen.SetDataSource(dataSet)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(Printer) from Kitchen where KitchenName=@d1 and IsEnabled='Yes'"
                ModClasses.cmd.Parameters.AddWithValue("@d1", value2)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.s1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    rptRestaurantPOSEBInvoice_Kitchen.PrintOptions.PrinterName = Me.s1
                    rptRestaurantPOSEBInvoice_Kitchen.PrintToPrinter(1, False, 0, 0)
                End If
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
                rptRestaurantPOSEBInvoice_Kitchen.Close()
                rptRestaurantPOSEBInvoice_Kitchen.Dispose()
            Next
        Finally
            Dim enumerator2 As IEnumerator
            If TypeOf enumerator2 Is IDisposable Then
                TryCast(enumerator2, IDisposable).Dispose()
            End If
        End Try
    End Sub

    ' Token: 0x06002D39 RID: 11577 RVA: 0x001EC7B4 File Offset: 0x001EA9B4
    Public Sub Print4Func2()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSEBInvoice As rptRestaurantPOSEBInvoice = New rptRestaurantPOSEBInvoice()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = (If(("SELECT EB_PhoneNo, BillNote,RestaurantPOS_OrderedProductBillEB.OP_ID,Operator,Notes,SCPer,SCAmount,PaymentMode,CurrencyCode,EB_Status, RestaurantPOS_OrderedProductBillEB.BillID, RestaurantPOS_OrderedProductBillEB.Dish, RestaurantPOS_OrderedProductBillEB.VATPer,RestaurantPOS_OrderedProductBillEB.VATAmount, RestaurantPOS_OrderedProductBillEB.STPer, RestaurantPOS_OrderedProductBillEB.STAmount, RestaurantPOS_OrderedProductBillEB.DiscountPer, RestaurantPOS_OrderedProductBillEB.DiscountAmount,RestaurantPOS_OrderedProductBillEB.Rate, RestaurantPOS_OrderedProductBillEB.Quantity, RestaurantPOS_OrderedProductBillEB.Amount, RestaurantPOS_OrderedProductBillEB.TotalAmount,RestaurantPOS_BillingInfoEB.ID, RestaurantPOS_BillingInfoEB.BillNo, RestaurantPOS_BillingInfoEB.BillDate, RestaurantPOS_BillingInfoEB.GrandTotal,RestaurantPOS_BillingInfoEB.Cash,RestaurantPOS_BillingInfoEB.Change FROM RestaurantPOS_OrderedProductBillEB INNER JOIN  RestaurantPOS_BillingInfoEB ON RestaurantPOS_OrderedProductBillEB.BillID = RestaurantPOS_BillingInfoEB.ID where RestaurantPOS_BillingInfoEB.ID=" + Me.txtBillID3.Text), ""))
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoEB")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillEB")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSEBInvoice.SetDataSource(dataSet)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType='Invoice Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSEBInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSEBInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSEBInvoice.Close()
        rptRestaurantPOSEBInvoice.Dispose()
    End Sub

    ' Token: 0x06002D3A RID: 11578 RVA: 0x001EC97C File Offset: 0x001EAB7C
    Public Sub Print4Func3()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSEBInvoice As rptRestaurantPOSEBInvoice1 = New rptRestaurantPOSEBInvoice1()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = (If(("SELECT EB_PhoneNo, BillNote,RestaurantPOS_OrderedProductBillEB.OP_ID,Operator,Notes,SCPer,SCAmount,PaymentMode,CurrencyCode,EB_Status, RestaurantPOS_OrderedProductBillEB.BillID, RestaurantPOS_OrderedProductBillEB.Dish, RestaurantPOS_OrderedProductBillEB.VATPer,RestaurantPOS_OrderedProductBillEB.VATAmount, RestaurantPOS_OrderedProductBillEB.STPer, RestaurantPOS_OrderedProductBillEB.STAmount, RestaurantPOS_OrderedProductBillEB.DiscountPer, RestaurantPOS_OrderedProductBillEB.DiscountAmount,RestaurantPOS_OrderedProductBillEB.Rate, RestaurantPOS_OrderedProductBillEB.Quantity, RestaurantPOS_OrderedProductBillEB.Amount, RestaurantPOS_OrderedProductBillEB.TotalAmount,RestaurantPOS_BillingInfoEB.ID, RestaurantPOS_BillingInfoEB.BillNo, RestaurantPOS_BillingInfoEB.BillDate, RestaurantPOS_BillingInfoEB.GrandTotal,RestaurantPOS_BillingInfoEB.Cash,RestaurantPOS_BillingInfoEB.Change FROM RestaurantPOS_OrderedProductBillEB INNER JOIN  RestaurantPOS_BillingInfoEB ON RestaurantPOS_OrderedProductBillEB.BillID = RestaurantPOS_BillingInfoEB.ID where RestaurantPOS_BillingInfoEB.ID=" + Me.txtBillID3.Text), ""))
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_BillingInfoEB")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductBillEB")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSEBInvoice.SetDataSource(dataSet)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSEBInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSEBInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
        rptRestaurantPOSEBInvoice.Close()
        rptRestaurantPOSEBInvoice.Dispose()
    End Sub

    ' Token: 0x06002D3B RID: 11579 RVA: 0x001ECB44 File Offset: 0x001EAD44
    Public Sub Print4()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K3.Text, "Yes", False) = 0
            If flag Then
                Me.Print4Func1()
            End If
            Me.Print4Func2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D3C RID: 11580 RVA: 0x001ECBB8 File Offset: 0x001EADB8
    Public Sub Print5()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K3.Text, "Yes", False) = 0
            If flag Then
                Me.Print4Func1()
            End If
            Me.Print4Func3()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D3D RID: 11581 RVA: 0x001ECC2C File Offset: 0x001EAE2C
    Private Sub btnSave4_Click(sender As Object, e As EventArgs) Handles btnSave4.Click
        Try
            If frmLogin.UserType.Text = "Cashier" Then
                dis.Enabled = False
                disres.Enabled = False
            End If
        Catch ex As Exception

        End Try
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.lblPaymentMode3.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtCash3.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter cash", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtCash3.Focus()
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "Credit Customer", False) <> 0
                        If flag4 Then
                            Dim flag5 As Boolean = Conversion.Val(Me.txtGrandTotal3.Text) > Conversion.Val(Me.txtCash3.Text) And Conversion.Val(Me.txtCash3.Text) <> 0.0
                            If flag5 Then
                                MessageBox.Show("cash can not be less than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Return
                            End If
                        End If
                        Dim flag6 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "RPOS Card", False) = 0
                        If flag6 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag7 As Boolean = ModClasses.rdr.Read()
                            If flag7 Then
                                Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                            Else
                                Me.a = 0D
                            End If
                            ModClasses.con.Close()
                            Dim flag8 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)
                            If flag8 Then
                                MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Return
                            End If
                        End If
                        Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                        Dim num As Integer = Me.DataGridView5.Rows.Count - 1
                        For i As Integer = 0 To num
                            Dim text As String = Conversions.ToString(Me.DataGridView5.Rows(i).Cells(0).Value)
                            Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView5.Rows(i).Cells(2).Value))
                            Dim flag9 As Boolean = Not dictionary.ContainsKey(text)
                            If flag9 Then
                                dictionary.Add(text, num2)
                            Else
                                Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                                Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                                Dim text2 As String = text
                                Dim key As String = text2
                                dictionary2(text2) = dictionary3(key) + num2
                            End If
                        Next
                        Try
                            For Each text3 As String In dictionary.Keys
                                Me.i2 = dictionary(text3)
                                Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                                sqlConnection.Open()
                                Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_Store where Dish=@d1", sqlConnection)
                                sqlCommand.Parameters.AddWithValue("@d1", text3)
                                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                                Dim dataSet As DataSet = New DataSet()
                                sqlDataAdapter.Fill(dataSet)
                                sqlConnection.Close()
                                Dim flag10 As Boolean = dataSet.Tables(0).Rows.Count > 0
                                If flag10 Then
                                    Me.i1 = Conversions.ToInteger(dataSet.Tables(0).Rows(0)("Qty"))
                                    Dim flag11 As Boolean = Conversion.Val(Me.i2) > Conversion.Val(Me.i1)
                                    If flag11 Then
                                        MessageBox.Show("added qty. to grid are more than" & vbCrLf & "available qty. of item name '" + text3 + "'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                        Me.DataGridView5.ClearSelection()
                                        Me.Clear()
                                        Return
                                    End If
                                End If
                            Next
                        Finally
                            Dim enumerator As Dictionary(Of String, Integer).KeyCollection.Enumerator
                            CType(enumerator, IDisposable).Dispose()
                        End Try
                        Try
                            For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                                Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = "select Dish from Recipe where Dish=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag12 As Boolean = ModClasses.rdr.Read()
                                If flag12 Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                    Me.dgw.Rows.Clear()
                                    While ModClasses.rdr.Read()
                                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                    End While
                                    ModClasses.con.Close()
                                    Try
                                        For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                            Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                            Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                            sqlConnection2.Open()
                                            Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection2)
                                            sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                            Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                            Dim dataSet2 As DataSet = New DataSet()
                                            sqlDataAdapter2.Fill(dataSet2)
                                            Dim flag13 As Boolean = Me.DataGridView5.Rows.Count > 1
                                            Dim num6 As Integer
                                            If flag13 Then
                                                Dim num3 As Integer = Me.DataGridView5.RowCount - 2
                                                For j As Integer = 0 To num3
                                                    Dim num4 As Integer = j + 1
                                                    Dim num5 As Integer = Me.DataGridView5.RowCount - 1
                                                    For k As Integer = num4 To num5
                                                        Dim flag14 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView5.Rows(j).Cells(0).Value, Me.DataGridView5.Rows(k).Cells(0).Value, False)
                                                        If flag14 Then
                                                            num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                        End If
                                                    Next
                                                Next
                                            Else
                                                num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                            End If
                                            Dim flag15 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                            If flag15 Then
                                                Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                                Dim flag16 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                                If flag16 Then
                                                    MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                    Me.DataGridView5.ClearSelection()
                                                    Me.Clear()
                                                    Return
                                                End If
                                            End If
                                            sqlConnection2.Close()
                                        Next
                                    Finally
                                        Dim enumerator3 As IEnumerator
                                        If TypeOf enumerator3 Is IDisposable Then
                                            TryCast(enumerator3, IDisposable).Dispose()
                                        End If
                                    End Try
                                End If
                            Next
                        Finally
                            Dim enumerator2 As IEnumerator
                            If TypeOf enumerator2 Is IDisposable Then
                                TryCast(enumerator2, IDisposable).Dispose()
                            End If
                        End Try
                        Me.Settle3()
                        Try
                            For Each obj3 As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                                Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText3 As String = "select Dish from temp_Stock_Store where Dish=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText3)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag17 As Boolean = ModClasses.rdr.Read()
                                If flag17 Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText4 As String = "Update Temp_Stock_store set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(2).Value))) + " where Dish=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText4)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                End If
                            Next
                        Finally
                            Dim enumerator4 As IEnumerator
                            If TypeOf enumerator4 Is IDisposable Then
                                TryCast(enumerator4, IDisposable).Dispose()
                            End If
                        End Try
                        Try
                            For Each obj4 As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                                Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText5 As String = "select Dish from Recipe where Dish=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText5)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag18 As Boolean = ModClasses.rdr.Read()
                                If flag18 Then
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                    Me.dgw.Rows.Clear()
                                    While ModClasses.rdr.Read()
                                        Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                    End While
                                    ModClasses.con.Close()
                                    Try
                                        For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                            Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText6 As String = "Update Temp_Stock_RM set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                            ModClasses.cmd = New SqlCommand(cmdText6)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                            ModClasses.cmd.ExecuteReader()
                                            ModClasses.con.Close()
                                        Next
                                    Finally
                                        Dim enumerator6 As IEnumerator
                                        If TypeOf enumerator6 Is IDisposable Then
                                            TryCast(enumerator6, IDisposable).Dispose()
                                        End If
                                    End Try
                                End If
                            Next
                        Finally
                            Dim enumerator5 As IEnumerator
                            If TypeOf enumerator5 Is IDisposable Then
                                TryCast(enumerator5, IDisposable).Dispose()
                            End If
                        End Try
                        Me.auto4()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText7 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoEB( Id,BillNo, BillDate, GrandTotal,Cash,Change,Operator,PaymentMode,ExchangeRate,CurrencyCode,BillNote,EB_Status,EBDiscountPer,DiscountReason,Member_ID,EB_PhoneNo) Values (", Me.txtBillID3.Text, ",'", Me.lblBillNo3.Text, "',@d1,", Conversions.ToString(Conversion.Val(Me.txtGrandTotal3.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtCash3.Text)), ",", Conversions.ToString(Conversion.Val(Me.txtChange3.Text)), ",@d2,@d3,", Conversions.ToString(Conversion.Val(Me.txtExchangeRate.Text)), ",@d4,@d5,@d6,", Conversions.ToString(Conversion.Val(Me.txtEBDiscountPer.Text)), ",@d7,@d8,@d9)"})
                        ModClasses.cmd = New SqlCommand(cmdText7)
                        ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblPaymentMode3.Text)
                        Dim flag19 As Boolean = Operators.CompareString(Me.lblCurrencyValEB.Text, "", False) <> 0
                        If flag19 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.lblCurrencyValEB.Text)
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.str)
                        End If
                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                        Dim flag20 As Boolean = Conversion.Val(Me.txtCash3.Text) >= Conversion.Val(Me.txtGrandTotal3.Text)
                        If flag20 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d6", "Paid")
                        Else
                            Dim flag21 As Boolean = Conversion.Val(Me.txtCash3.Text) = 0.0 And Operators.CompareString(Me.lblPaymentMode3.Text, "Credit Customer", False) = 0
                            If flag21 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d6", "Paid")
                            Else
                                Dim flag22 As Boolean = Conversion.Val(Me.txtCash3.Text) = 0.0 And Operators.CompareString(Me.lblPaymentMode3.Text, "Credit Customer", False) <> 0
                                If flag22 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", "Unpaid")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", "Partially Paid")
                                End If
                            End If
                        End If
                        ModClasses.cmd.Parameters.AddWithValue("@d7", Me.txtEBDiscountReason.Text)
                        Dim flag23 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                        If flag23 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d8", "")
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Me.lblMemberID.Text)
                        End If
                        ModClasses.cmd.Parameters.AddWithValue("@d9", Me.txtEBContactNo.Text)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductBillEB(BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category) VALUES (" + Me.txtBillID3.Text + ",@d1,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                        ModClasses.cmd = New SqlCommand(cmdText8)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Prepare()
                        Try
                            For Each obj6 As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                                Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                                Dim flag24 As Boolean = Not dataGridViewRow6.IsNewRow
                                If flag24 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                                    Dim flag25 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                    If flag25 Then
                                        ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                    Else
                                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                    End If
                                    Dim flag26 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                                    If flag26 Then
                                        ModClasses.cmd.Parameters.AddWithValue("@d16", "")
                                    Else
                                        ModClasses.cmd.Parameters.AddWithValue("@d16", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value))
                                    End If
                                    ModClasses.cmd.ExecuteNonQuery()
                                    ModClasses.cmd.Parameters.Clear()
                                End If
                            Next
                        Finally
                            Dim enumerator7 As IEnumerator
                            If TypeOf enumerator7 Is IDisposable Then
                                TryCast(enumerator7, IDisposable).Dispose()
                            End If
                        End Try
                        ModClasses.con.Close()
                        Me.GetTransID()
                        Dim st As String = "added the new restaurant pos(express billing) record having bill no. '" + Me.lblBillNo3.Text + "'"
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        Dim flag27 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "كاش", False) = 0
                        If flag27 Then
                            ModFunc.LedgerSave(DateTime.Today, "Cash Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                        Else
                            Dim flag28 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode3.Text, "Debit Card", False) = 0
                            If flag28 Then
                                ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                            Else
                                Dim flag29 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "RPOS Card", False) = 0
                                If flag29 Then
                                    ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                    ' ModFunc.MemberLedgerSave(DateTime.Today, CInt(Math.Round(Conversion.Val(Me.txtTransID.Text))), Me.lblBillNo3.Text, "Paid for express billing", New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                Else
                                    ModFunc.LedgerSave(DateTime.Today, "Wallet Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                End If
                            End If
                        End If
                        Me.btnSave4.Enabled = False
                        Dim flag30 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "كاش", False) = 0 And Operators.CompareString(Me.txtCashDrawer.Text, "Enabled", False) = 0 And Conversion.Val(Me.txtCash3.Text) > 0.0
                        If flag30 Then
                            Me.OpenCashdrawer()
                        End If
                        Dim flag31 As Boolean = Conversion.Val(Me.txtCash3.Text) > 0.0
                        If flag31 Then
                            Me.Print4()
                        Else
                            Me.Print5()
                        End If
                        Me.Reset4()
                        Me.Reset4()
                    End If
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D3E RID: 11582 RVA: 0x001EE5B4 File Offset: 0x001EC7B4
    Private Sub btnCash3_Click(sender As Object, e As EventArgs) Handles btnCash3.Click
        Me.txtCash3.[ReadOnly] = False
        Me.lblPaymentMode3.Text = Me.btnCash3.Text
    End Sub

    ' Token: 0x06002D3F RID: 11583 RVA: 0x001EE5DC File Offset: 0x001EC7DC
    Private Sub btnCreditCard3_Click(sender As Object, e As EventArgs) Handles btnCreditCard3.Click
        Me.txtCash3.[ReadOnly] = False
        Me.lblPaymentMode3.Text = Me.btnCreditCard3.Text
        Me.txtCash3.Text = Me.txtGrandTotal3.Text
        Me.txtChange3.Text = "0.00"
    End Sub

    ' Token: 0x06002D40 RID: 11584 RVA: 0x001EE638 File Offset: 0x001EC838
    Private Sub btnDebitCard3_Click(sender As Object, e As EventArgs) Handles btnDebitCard3.Click
        Me.txtCash3.[ReadOnly] = False
        Me.lblPaymentMode3.Text = Me.btnDebitCard3.Text
        Me.txtCash3.Text = Me.txtGrandTotal3.Text
        Me.txtChange3.Text = "0.00"
    End Sub

    ' Token: 0x06002D41 RID: 11585 RVA: 0x001EE694 File Offset: 0x001EC894
    Private Sub btnGetData4_Click(sender As Object, e As EventArgs) Handles btnGetData4.Click
        frmRestaurantPOSEBRecord.Reset()
        frmRestaurantPOSEBRecord.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSEBRecord.ShowDialog()
    End Sub

    ' Token: 0x06002D42 RID: 11586 RVA: 0x001EE6E4 File Offset: 0x001EC8E4
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.lblPaymentMode3.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtCash3.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter cash", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtCash3.Focus()
                    Else
                        Dim flag4 As Boolean = Conversion.Val(Me.txtGrandTotal3.Text) > Conversion.Val(Me.txtCash3.Text)
                        If flag4 Then
                            MessageBox.Show("cash can not be less than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Else
                            Dim flag5 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "RPOS Card", False) = 0
                            If flag5 Then
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText)
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag6 As Boolean = ModClasses.rdr.Read()
                                If flag6 Then
                                    Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                                Else
                                    Me.a = 0D
                                End If
                                ModClasses.con.Close()
                                Dim flag7 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)
                                If flag7 Then
                                    MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    Return
                                End If
                            End If
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = If(String.Concat(New String() {"Update RestaurantPOS_BillingInfoEB set BillNo='", Me.lblBillNo3.Text, "', GrandTotal=", Me.txtGrandTotal3.Text, ",Cash=", Me.txtCash3.Text, ",Change=", Me.txtChange3.Text, ",PaymentMode=@d1,ExchangeRate=", Me.txtExchangeRate.Text, ",CurrencyCode=@d2,BillNote=@d3,EB_Status=@d4,EBDiscountPer=", Me.txtEBDiscountPer.Text, ",DiscountReason=@d5,EB_PhoneNo=@d6 where ID=", Me.txtBillID3.Text}), "")
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblPaymentMode3.Text)
                            Dim flag8 As Boolean = Operators.CompareString(Me.lblCurrencyValEB.Text, "", False) <> 0
                            If flag8 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblCurrencyValEB.Text)
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.str)
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtNotes.Text)
                            Dim flag9 As Boolean = Conversion.Val(Me.txtCash3.Text) >= Conversion.Val(Me.txtGrandTotal3.Text)
                            If flag9 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d4", "Paid")
                            Else
                                Dim flag10 As Boolean = Conversion.Val(Me.txtCash3.Text) = 0.0
                                If flag10 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", "Unpaid")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", "Partially Paid")
                                End If
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtEBDiscountReason.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Me.txtEBContactNo.Text)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                            Dim st As String = "Updated the restaurant pos(express billing) record having bill no. '" + Me.lblBillNo3.Text + "'"
                            ModFunc.LogFunc(Me.lblUser.Text, st)
                            MessageBox.Show("Successfully updated", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                            Me.GetTransID()
                            Dim flag11 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "كاش", False) = 0
                            If flag11 Then
                                ModFunc.LedgerUpdate(DateTime.Today, "Cash Account", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)")
                            Else
                                Dim flag12 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode3.Text, "Debit Card", False) = 0
                                If flag12 Then
                                    ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                Else
                                    Dim flag13 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "RPOS Card", False) = 0
                                    If flag13 Then
                                        ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                        ' ModFunc.MemberLedgerSave(DateTime.Today, CInt(Math.Round(Conversion.Val(Me.txtTransID.Text))), Me.lblBillNo3.Text, "Paid for express billing", New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                    Else
                                        ModFunc.LedgerSave(DateTime.Today, "Wallet Account", Me.lblBillNo3.Text, "Restaurant POS(Express Billing)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "")
                                    End If
                                End If
                            End If
                            Me.btnUpdate.Enabled = False
                            Dim flag14 As Boolean = Operators.CompareString(Me.lblPaymentMode3.Text, "كاش", False) = 0 And Operators.CompareString(Me.txtCashDrawer.Text, "Enabled", False) = 0
                            If flag14 Then
                                Me.OpenCashdrawer()
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D43 RID: 11587 RVA: 0x001EEEAC File Offset: 0x001ED0AC
    Private Sub btnPrint4_Click(sender As Object, e As EventArgs) Handles btnPrint4.Click
        Dim flag As Boolean = Conversion.Val(Me.txtCash3.Text) > 0.0
        If flag Then
            Me.Print4Func2()
        Else
            Me.Print4Func3()
        End If
    End Sub

    ' Token: 0x06002D44 RID: 11588 RVA: 0x001EEEEC File Offset: 0x001ED0EC
    Private Sub btnUnpaidBills_Click(sender As Object, e As EventArgs) Handles btnUnpaidBills.Click
        frmRestaurantPOSEBRecord_Unpaid.Reset()
        frmRestaurantPOSEBRecord_Unpaid.lblUserType.Text = Me.lblUserType.Text
        frmRestaurantPOSEBRecord_Unpaid.ShowDialog()
    End Sub

    ' Token: 0x06002D45 RID: 11589 RVA: 0x001EEF3C File Offset: 0x001ED13C
    Private Sub btnRevert1_Click(sender As Object, e As EventArgs) Handles btnRevert1.Click
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Me.txtCash1.Text = ""
                Me.lblBalance1.Text = Conversions.ToString(Math.Round(Conversion.Val(Me.lblBalance1.Text) * Conversion.Val(Me.txtExchangeRate.Text), 2))
                Me.txtSubTotal1.Text = Me.lblBalance1.Text
                Me.txtParcelCharges.Text = Conversions.ToString(Math.Round(Conversion.Val(Me.txtParcelCharges.Text) * Conversion.Val(Me.txtExchangeRate.Text), 2))
                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        dataGridViewRow.Cells(1).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) * Conversion.Val(Me.txtExchangeRate.Text), MidpointRounding.ToEven)
                        dataGridViewRow.Cells(3).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(7).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(9).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(11).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Me.btnRevert1.Visible = False
                Me.Calc1()
                Me.fillCurrencyTA()
                Me.lblCurrencyValTA.Visible = False
                Me.lblCurrencyValTA.Text = ""
                Me.txtExchangeRate.Text = Conversions.ToString(1)
                Me.DataGridView3.Enabled = False
                Me.flpItemsTA.Enabled = False
                Me.flpTA.Visible = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D46 RID: 11590 RVA: 0x001EF328 File Offset: 0x001ED528
    Private Sub btnRevert2_Click(sender As Object, e As EventArgs) Handles btnRevert2.Click
        Try
            Dim flag As Boolean = Me.DataGridView5.Rows.Count > 0
            If flag Then
                Me.txtCash3.Text = "0.00"
                Me.lblBalance3.Text = Conversions.ToString(Math.Round(Conversion.Val(Me.lblBalance3.Text) * Conversion.Val(Me.txtExchangeRate.Text), 2))
                Me.txtGrandTotal3.Text = Me.lblBalance3.Text
                Try
                    For Each obj As Object In CType(Me.DataGridView5.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        dataGridViewRow.Cells(1).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) * Conversion.Val(Me.txtExchangeRate.Text), MidpointRounding.ToEven)
                        dataGridViewRow.Cells(3).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(7).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(9).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(11).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                        dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) * Conversion.Val(Me.txtExchangeRate.Text), 2)
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Me.btnRevert2.Visible = False
                Me.Calc3()
                Me.fillCurrencyEB()
                Me.lblCurrencyEB.Visible = False
                Me.lblCurrencyValEB.Visible = False
                Me.lblCurrencyValEB.Text = ""
                Me.DataGridView5.Enabled = False
                Me.flpItemsEB.Enabled = False
                Me.txtExchangeRate.Text = Conversions.ToString(1)
                Me.flpEB.Visible = True
                Me.flpEB.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D47 RID: 11591 RVA: 0x001380BA File Offset: 0x001362BA
    Private Sub btnMinimize_Click(sender As Object, e As EventArgs)
        MyBase.WindowState = FormWindowState.Minimized
    End Sub

    ' Token: 0x06002D48 RID: 11592 RVA: 0x001EF6E8 File Offset: 0x001ED8E8
    Private Sub btnClose_Click(sender As Object, e As EventArgs)



        If DataGridView3.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("هل متاكد من الغاء الفاتورة",
                              "Warning",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result = DialogResult.No Then
                Exit Sub
            ElseIf result = DialogResult.Yes Then
                MyBase.Hide()
                frmFrontOffice.lblUser.Text = Me.lblUser.Text
                frmFrontOffice.lblUserType.Text = Me.lblUserType.Text
                frmFrontOffice.Show()
            End If

        ElseIf DataGridView3.Rows.Count = 0 Then
            MyBase.Hide()
            frmFrontOffice.lblUser.Text = Me.lblUser.Text
            frmFrontOffice.lblUserType.Text = Me.lblUserType.Text
            frmFrontOffice.Show()
        End If


    End Sub

    ' Token: 0x06002D49 RID: 11593 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub btnKeyboard_Click(sender As Object, e As EventArgs)
        Me.OSKeyboard()
    End Sub

    ' Token: 0x06002D4A RID: 11594 RVA: 0x001EF758 File Offset: 0x001ED958
    Private Sub TabControl1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TabControl1.DrawItem
        Dim tabPage As TabPage = Me.TabControl1.TabPages(e.Index)
        Dim tabRect As Rectangle = Me.TabControl1.GetTabRect(e.Index)
        Dim solidBrush As SolidBrush = New SolidBrush(Color.NavajoWhite)
        Dim solidBrush2 As SolidBrush = New SolidBrush(Color.Black)
        Dim stringFormat As StringFormat = New StringFormat()
        stringFormat.Alignment = StringAlignment.Center
        stringFormat.LineAlignment = StringAlignment.Center
        Dim flag As Boolean = (e.State And DrawItemState.Selected) > DrawItemState.None
        If flag Then
            solidBrush.Color = Color.NavajoWhite
            solidBrush2.Color = Color.Black
            tabRect.Inflate(2, 2)
        End If
        Dim flag2 As Boolean = Me.TabControl1.Alignment = TabAlignment.Left Or Me.TabControl1.Alignment = TabAlignment.Right
        If flag2 Then
            Dim angle As Single = 90.0F
            Dim flag3 As Boolean = Me.TabControl1.Alignment = TabAlignment.Left
            If flag3 Then
                angle = 270.0F
            End If
            Dim pointF As PointF = New PointF(CSng((tabRect.Left + tabRect.Width / 2)), CSng((tabRect.Top + tabRect.Height / 2)))
            e.Graphics.TranslateTransform(pointF.X, pointF.Y)
            e.Graphics.RotateTransform(angle)
            tabRect = New Rectangle(0 - tabRect.Height / 2, 0 - tabRect.Width / 2, tabRect.Height, tabRect.Width)
        End If
        e.Graphics.FillRectangle(solidBrush, tabRect)
        e.Graphics.DrawString(tabPage.Text, e.Font, solidBrush2, tabRect, stringFormat)
        e.Graphics.ResetTransform()
        solidBrush.Dispose()
        solidBrush2.Dispose()
    End Sub

    ' Token: 0x06002D4B RID: 11595 RVA: 0x001EF904 File Offset: 0x001EDB04
    Private Sub btnKOTUpdate_Click(sender As Object, e As EventArgs) Handles btnKOTUpdate.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblTableNo.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please select table", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Me.DataGridView1.Rows.Count = 0
                If flag2 Then
                    MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Me.Settle()
                    Try
                        For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select Dish from temp_Stock_Store where Dish=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag3 As Boolean = ModClasses.rdr.Read()
                            If flag3 Then
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = String.Concat(New String() {"Update Temp_Stock_store set Qty=Qty - ", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))), "+", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value))), " where Dish=@d1"})
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                            End If
                        Next
                    Finally
                        Dim enumerator As IEnumerator
                        If TypeOf enumerator Is IDisposable Then
                            TryCast(enumerator, IDisposable).Dispose()
                        End If
                    End Try
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText3 As String = If(String.Concat(New String() {"Update RestaurantPOS_OrderInfoKOT set TicketNo='", Me.lblTicketNo.Text, "', BillDate=@d2, GrandTotal=", Me.lblBalance.Text, ",tableNo=@d1,Operator=@d3,GroupName=@d4,TicketNote=@d5 where ID=", Me.txtTicketID.Text}), "")
                    ModClasses.cmd = New SqlCommand(cmdText3)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblUser.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.cmbGroup.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText4 As String = If(String.Concat(New String() {"Update TempRestaurantPOS_OrderInfoKOT set TicketNo='", Me.lblTicketNo.Text, "', BillDate=@d2, GrandTotal=", Me.lblBalance.Text, ",tableNo=@d1,GroupName=@d3,Operator=@d4,TicketNote=@d5 where ID=", Me.txtTicketID.Text}), "")
                    ModClasses.cmd = New SqlCommand(cmdText4)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbGroup.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.lblUser.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText5 As String = "delete from RestaurantPOS_OrderedProductKOT where TicketID=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText5)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtTicketID.Text))
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteNonQuery()
                    Dim flag4 As Boolean = ModClasses.con.State = ConnectionState.Open
                    If flag4 Then
                        ModClasses.con.Close()
                    End If
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText6 As String = "insert into RestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                    ModClasses.cmd = New SqlCommand(cmdText6)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Prepare()
                    Try
                        For Each obj2 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                            Dim flag5 As Boolean = Not dataGridViewRow2.IsNewRow
                            If flag5 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(3).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(4).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(5).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(6).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(7).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(8).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(9).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(10).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(11).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(12).Value)))
                                Dim flag6 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells(13).Value, "", False)
                                If flag6 Then
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                Else
                                    ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(13).Value))
                                End If
                                ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(15).Value))
                                ModClasses.cmd.ExecuteNonQuery()
                                ModClasses.cmd.Parameters.Clear()
                            End If
                        Next
                    Finally
                        Dim enumerator2 As IEnumerator
                        If TypeOf enumerator2 Is IDisposable Then
                            TryCast(enumerator2, IDisposable).Dispose()
                        End If
                    End Try
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText7 As String = "delete from TempRestaurantPOS_OrderedProductKOT where TicketID=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText7)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtTicketID.Text))
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteNonQuery()
                    Dim flag7 As Boolean = ModClasses.con.State = ConnectionState.Open
                    If flag7 Then
                        ModClasses.con.Close()
                    End If
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText8 As String = "insert into TempRestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,T_Number,Category ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                    ModClasses.cmd = New SqlCommand(cmdText8)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Prepare()
                    Try
                        For Each obj3 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                            Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                            Dim flag8 As Boolean = Not dataGridViewRow3.IsNewRow
                            If flag8 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(1).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(2).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(3).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(4).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(5).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(6).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(7).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(8).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(9).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(10).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(11).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(12).Value)))
                                ModClasses.cmd.Parameters.AddWithValue("@d14", Me.lblTableNo.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(15).Value))
                                ModClasses.cmd.ExecuteNonQuery()
                                ModClasses.cmd.Parameters.Clear()
                            End If
                        Next
                    Finally
                        Dim enumerator3 As IEnumerator
                        If TypeOf enumerator3 Is IDisposable Then
                            TryCast(enumerator3, IDisposable).Dispose()
                        End If
                    End Try
                    ModClasses.con.Close()
                    Dim st As String = "updated the restaurant pos record having ticket no. '" + Me.lblTicketNo.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    Me.btnSave.Enabled = False
                    Me.PrintUpdate()
                    Me.fillTableNo()
                    Me.FillGroup()
                    Me.Reset()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D4C RID: 11596 RVA: 0x001F07F4 File Offset: 0x001EE9F4
    Public Sub PrintUpdateFunc1()
        Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlConnection.Open()
        ModClasses.adp = New SqlDataAdapter()
        ModClasses.adp.SelectCommand = New SqlCommand("SELECT DISTINCT RTRIM(Kitchen.Kitchenname) FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductKOT ON Category.CategoryName = RestaurantPOS_OrderedProductKOT.Category INNER JOIN RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where TicketNo='" + Me.lblTicketNo.Text + "'", sqlConnection)
        ModClasses.ds = New DataSet("ds")
        ModClasses.adp.Fill(ModClasses.ds)
        Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        Me.CBox.Items.Clear()
        Try
            For Each obj As Object In dataTable.Rows
                Dim dataRow As DataRow = CType(obj, DataRow)
                Me.CBox.Items.Add(dataRow(0).ToString())
            Next
        Finally
            Dim enumerator As IEnumerator
            If TypeOf enumerator Is IDisposable Then
                TryCast(enumerator, IDisposable).Dispose()
            End If
        End Try
        Try
            For Each value As Object In Me.CBox.Items
                Dim value2 As String = Conversions.ToString(value)
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                Dim rptRestaurantPOSKOTUpdatedInvoice_Kitchen As rptRestaurantPOSKOTUpdatedInvoice_Kitchen = New rptRestaurantPOSKOTUpdatedInvoice_Kitchen()
                Dim sqlCommand As SqlCommand = New SqlCommand()
                Dim sqlCommand2 As SqlCommand = New SqlCommand()
                Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
                Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
                Dim dataSet As DataSet = New DataSet()
                Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
                sqlCommand.Connection = connection
                sqlCommand2.Connection = connection
                sqlCommand.CommandText = "SELECT distinct TicketNote,SCper,SCAmount, RestaurantPOS_OrderedProductKOT.OP_ID,RestaurantPOS_OrderedProductKOT.Notes,Operator,GroupName, RestaurantPOS_OrderedProductKOT.TicketID, RestaurantPOS_OrderedProductKOT.Dish, RestaurantPOS_OrderedProductKOT.VATPer,RestaurantPOS_OrderedProductKOT.VATAmount, RestaurantPOS_OrderedProductKOT.STPer, RestaurantPOS_OrderedProductKOT.STAmount, RestaurantPOS_OrderedProductKOT.DiscountPer, RestaurantPOS_OrderedProductKOT.DiscountAmount,RestaurantPOS_OrderedProductKOT.Rate, RestaurantPOS_OrderedProductKOT.Quantity, RestaurantPOS_OrderedProductKOT.Amount, RestaurantPOS_OrderedProductKOT.TotalAmount,RestaurantPOS_OrderInfoKOT.ID, RestaurantPOS_OrderInfoKOT.TicketNo,RestaurantPOS_OrderInfoKOT.TableNo, RestaurantPOS_OrderInfoKOT.BillDate, RestaurantPOS_OrderInfoKOT.GrandTotal FROM Category INNER JOIN Kitchen ON Category.Kitchen = Kitchen.Kitchenname INNER JOIN RestaurantPOS_OrderedProductKOT ON Category.CategoryName = RestaurantPOS_OrderedProductKOT.Category INNER JOIN RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where TicketNo='" + Me.lblTicketNo.Text + "' and KitchenName=@d1"
                sqlCommand.Parameters.AddWithValue("@d1", value2)
                sqlCommand2.CommandText = "SELECT * from Hotel"
                sqlCommand.CommandType = CommandType.Text
                sqlCommand2.CommandType = CommandType.Text
                sqlDataAdapter.SelectCommand = sqlCommand
                sqlDataAdapter2.SelectCommand = sqlCommand2
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderInfoKOT")
                sqlDataAdapter.Fill(dataSet, "Category")
                sqlDataAdapter.Fill(dataSet, "Kitchen")
                sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductKOT")
                sqlDataAdapter2.Fill(dataSet, "Hotel")
                rptRestaurantPOSKOTUpdatedInvoice_Kitchen.SetDataSource(dataSet)
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(Printer) from Kitchen where KitchenName=@d1 and IsEnabled='Yes'"
                ModClasses.cmd.Parameters.AddWithValue("@d1", value2)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag As Boolean = ModClasses.rdr.Read()
                If flag Then
                    Me.s1 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    rptRestaurantPOSKOTUpdatedInvoice_Kitchen.PrintOptions.PrinterName = Me.s1
                    rptRestaurantPOSKOTUpdatedInvoice_Kitchen.PrintToPrinter(1, False, 0, 0)
                End If
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
            Next
        Finally
            Dim enumerator2 As IEnumerator
            If TypeOf enumerator2 Is IDisposable Then
                TryCast(enumerator2, IDisposable).Dispose()
            End If
        End Try
    End Sub

    ' Token: 0x06002D4D RID: 11597 RVA: 0x001F0B6C File Offset: 0x001EED6C
    Public Sub PrintUpdateFunc2()
        Me.Cursor = Cursors.WaitCursor
        Me.Timer2.Enabled = True
        Dim rptRestaurantPOSKOTUpdatedInvoice As rptRestaurantPOSKOTUpdatedInvoice = New rptRestaurantPOSKOTUpdatedInvoice()
        Dim sqlCommand As SqlCommand = New SqlCommand()
        Dim sqlCommand2 As SqlCommand = New SqlCommand()
        Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
        Dim dataSet As DataSet = New DataSet()
        Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
        sqlCommand.Connection = connection
        sqlCommand2.Connection = connection
        sqlCommand.CommandText = "SELECT TicketNote,SCPer,SCAmount,RestaurantPOS_OrderedProductKOT.OP_ID,RestaurantPOS_OrderedProductKOT.Notes,Operator,GroupName, RestaurantPOS_OrderedProductKOT.TicketID, RestaurantPOS_OrderedProductKOT.Dish, RestaurantPOS_OrderedProductKOT.VATPer,RestaurantPOS_OrderedProductKOT.VATAmount, RestaurantPOS_OrderedProductKOT.STPer, RestaurantPOS_OrderedProductKOT.STAmount, RestaurantPOS_OrderedProductKOT.DiscountPer, RestaurantPOS_OrderedProductKOT.DiscountAmount,RestaurantPOS_OrderedProductKOT.Rate, RestaurantPOS_OrderedProductKOT.Quantity, RestaurantPOS_OrderedProductKOT.Amount, RestaurantPOS_OrderedProductKOT.TotalAmount,RestaurantPOS_OrderInfoKOT.ID, RestaurantPOS_OrderInfoKOT.TicketNo,RestaurantPOS_OrderInfoKOT.TableNo, RestaurantPOS_OrderInfoKOT.BillDate, RestaurantPOS_OrderInfoKOT.GrandTotal FROM RestaurantPOS_OrderedProductKOT INNER JOIN  RestaurantPOS_OrderInfoKOT ON RestaurantPOS_OrderedProductKOT.TicketID = RestaurantPOS_OrderInfoKOT.ID where RestaurantPOS_OrderInfoKOT.TicketNo='" + Me.lblTicketNo.Text + "'"
        sqlCommand2.CommandText = "SELECT * from Hotel"
        sqlCommand.CommandType = CommandType.Text
        sqlCommand2.CommandType = CommandType.Text
        sqlDataAdapter.SelectCommand = sqlCommand
        sqlDataAdapter2.SelectCommand = sqlCommand2
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderInfoKOT")
        sqlDataAdapter.Fill(dataSet, "RestaurantPOS_OrderedProductKOT")
        sqlDataAdapter2.Fill(dataSet, "Hotel")
        rptRestaurantPOSKOTUpdatedInvoice.SetDataSource(dataSet)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        ModClasses.cmd = ModClasses.con.CreateCommand()
        ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Ticket Printer' and IsEnabled='Yes'"
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.s2 = Conversions.ToString(ModClasses.rdr.GetValue(0))
            rptRestaurantPOSKOTUpdatedInvoice.PrintOptions.PrinterName = Me.s2
            rptRestaurantPOSKOTUpdatedInvoice.PrintToPrinter(1, False, 0, 0)
        End If
        Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
        If flag2 Then
            ModClasses.rdr.Close()
        End If
        Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
        If flag3 Then
            ModClasses.con.Close()
        End If
    End Sub

    ' Token: 0x06002D4E RID: 11598 RVA: 0x001F0D24 File Offset: 0x001EEF24
    Public Sub PrintUpdate()
        Try
            Dim flag As Boolean = Operators.CompareString(Me.K4.Text, "Yes", False) = 0
            If flag Then
                Me.PrintUpdateFunc2()
            End If
            Me.PrintUpdateFunc1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D4F RID: 11599 RVA: 0x001F0D98 File Offset: 0x001EEF98
    Private Sub txtKOTDiscPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtKOTDiscPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtKOTDiscPer.Text
                Dim selectionStart As Integer = Me.txtKOTDiscPer.SelectionStart
                Dim selectionLength As Integer = Me.txtKOTDiscPer.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D50 RID: 11600 RVA: 0x001F0E8D File Offset: 0x001EF08D
    Private Sub txtKOTDiscPer_TextChanged(sender As Object, e As EventArgs) Handles txtKOTDiscPer.TextChanged
        Me.Calc()
        Me.FillCurrencyKOT()
    End Sub

    ' Token: 0x06002D51 RID: 11601 RVA: 0x001F0EA0 File Offset: 0x001EF0A0
    Public Sub DisableHSBar()
        Me.flpCategoriesKOT.HorizontalScroll.Maximum = 0
        Me.flpCategoriesKOT.AutoScroll = False
        Me.flpCategoriesKOT.VerticalScroll.Visible = False
        Me.flpCategoriesKOT.AutoScroll = True
        Me.flpCategoriesHD.HorizontalScroll.Maximum = 0
        Me.flpCategoriesHD.AutoScroll = False
        Me.flpCategoriesHD.VerticalScroll.Visible = False
        Me.flpCategoriesHD.AutoScroll = True
        Me.flpCategoriesEB.HorizontalScroll.Maximum = 0
        Me.flpCategoriesEB.AutoScroll = False
        Me.flpCategoriesEB.VerticalScroll.Visible = False
        Me.flpCategoriesEB.AutoScroll = True
        Me.flpCategoriesTA.HorizontalScroll.Maximum = 0
        Me.flpCategoriesTA.AutoScroll = False
        Me.flpCategoriesTA.VerticalScroll.Visible = False
        Me.flpCategoriesTA.AutoScroll = True
        Me.flpEB.HorizontalScroll.Maximum = 0
        Me.flpEB.AutoScroll = False
        Me.flpEB.VerticalScroll.Visible = False
        Me.flpEB.AutoScroll = True
        Me.flpTA.HorizontalScroll.Maximum = 0
        Me.flpTA.AutoScroll = False
        Me.flpTA.VerticalScroll.Visible = False
        Me.flpTA.AutoScroll = True
        Me.flpKOT.HorizontalScroll.Maximum = 0
        Me.flpKOT.AutoScroll = False
        Me.flpKOT.VerticalScroll.Visible = False
        Me.flpKOT.AutoScroll = True
        Me.flpItemsKOT.HorizontalScroll.Maximum = 0
        Me.flpItemsKOT.AutoScroll = False
        Me.flpItemsKOT.VerticalScroll.Visible = False
        Me.flpItemsKOT.AutoScroll = True
        Me.flpItemsEB.HorizontalScroll.Maximum = 0
        Me.flpItemsEB.AutoScroll = False
        Me.flpItemsEB.VerticalScroll.Visible = False
        Me.flpItemsEB.AutoScroll = True
        Me.flpItemsHD.HorizontalScroll.Maximum = 0
        Me.flpItemsHD.AutoScroll = False
        Me.flpItemsHD.VerticalScroll.Visible = False
        Me.flpItemsHD.AutoScroll = True
        Me.flpItemsTA.HorizontalScroll.Maximum = 0
        Me.flpItemsTA.AutoScroll = False
        Me.flpItemsTA.VerticalScroll.Visible = False
        Me.flpItemsTA.AutoScroll = True
    End Sub

    ' Token: 0x06002D52 RID: 11602 RVA: 0x001F1158 File Offset: 0x001EF358
    Private Sub frmRestaurantPOS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgv_styleRow()
        Timer1.Start()
        Me.LoadData()
        Me.DisableHSBar()

        TabControl1.TabPages.Remove(TabPage1)
        ' TabControl1.TabPages.Remove(TabPage2)

        TabControl1.TabPages.Remove(TabPage5)
        TabControl1.TabPages.Remove(TabPage4)
        TabControl1.TabPages.Remove(TabPage6)
        FillWarehouse()
        reload_data()
    End Sub
    Sub reload_data()
        Try



            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.Name,Member.ContactNo, RestaurantPOS_BillingInfoTA.id, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.TADiscountPer,RestaurantPOS_BillingInfoTA.dismon, RestaurantPOS_BillingInfoTA.subtotal-RestaurantPOS_BillingInfoTA.GrandTotal,RestaurantPOS_BillingInfoTA.subtotal, RestaurantPOS_BillingInfoTA.GrandTotal, RestaurantPOS_BillingInfoTA.PaymentMode, Registration.UserID,Member.MemberID FROM (Member INNER JOIN RestaurantPOS_BillingInfoTA ON Member.MemberID = RestaurantPOS_BillingInfoTA.Member_ID) INNER JOIN Registration ON RestaurantPOS_BillingInfoTA.Operator = Registration.UserID ", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView9.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView9.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11)})
            End While

        Catch ex As Exception

        End Try


        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID, Member.Name, Member.Address, Member.ContactNo FROM pay2 INNER JOIN (RestaurantPOS_BillingInfoTA INNER JOIN Member ON RestaurantPOS_BillingInfoTA.Member_ID = Member.MemberID) ON pay2.bill_id = RestaurantPOS_BillingInfoTA.Id  WHERE (((pay2.payed)='No')) group by Member.MemberID,Member.Name,Member.Address,Member.ContactNo order by Member.Name ", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView8.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView8.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
        DataGridView8.Visible = True
        DataGridView6.Visible = False


        Button10.Visible = False

    End Sub
    Private Sub frmPOS_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If DataGridView3.Rows.Count > 0 Then
            Dim result As DialogResult = MetroSetMessageBox.Show(Me, "هل متاكد من الغاء الفاتورة", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)






            If result = DialogResult.No Then

                e.Cancel = True
            ElseIf result = DialogResult.Yes Then

            End If

        ElseIf DataGridView3.Rows.Count = 0 Then
            'frmFrontOffice.lblUser.Text = Me.lblUser.Text
            'frmFrontOffice.lblUserType.Text = Me.lblUserType.Text
            'frmFrontOffice.Show()
        End If

    End Sub
    ' Token: 0x06002D53 RID: 11603 RVA: 0x001F116C File Offset: 0x001EF36C
    Private Sub txtTADiscountPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTADiscountPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtTADiscountPer.Text
                Dim selectionStart As Integer = Me.txtTADiscountPer.SelectionStart
                Dim selectionLength As Integer = Me.txtTADiscountPer.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D54 RID: 11604 RVA: 0x001F1261 File Offset: 0x001EF461
    Private Sub txtTADiscountPer_TextChanged(sender As Object, e As EventArgs) Handles txtTADiscountPer.TextChanged
        state.Text = "total"
        Try
            If Not Val(txtTADiscountPer.Text) = 0 Then
                TextBox11.Text = Val(txtTADiscountPer.Text) * Val(txtSubTotal1.Text) / 100
            End If
        Catch ex As Exception

        End Try

        Me.Calc1()
        Me.fillCurrencyTA()
    End Sub

    ' Token: 0x06002D55 RID: 11605 RVA: 0x001F1274 File Offset: 0x001EF474
    Private Sub txtHDDiscountPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHDDiscountPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtHDDiscountPer.Text
                Dim selectionStart As Integer = Me.txtHDDiscountPer.SelectionStart
                Dim selectionLength As Integer = Me.txtHDDiscountPer.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D56 RID: 11606 RVA: 0x001F136C File Offset: 0x001EF56C
    Private Sub txtEBDiscountPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtEBDiscountPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtEBDiscountPer.Text
                Dim selectionStart As Integer = Me.txtEBDiscountPer.SelectionStart
                Dim selectionLength As Integer = Me.txtEBDiscountPer.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D57 RID: 11607 RVA: 0x001F1464 File Offset: 0x001EF664
    Private Sub txtCash3_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txtCash3.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtCash3.Text
                Dim selectionStart As Integer = Me.txtCash3.SelectionStart
                Dim selectionLength As Integer = Me.txtCash3.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim text2 As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(text2, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim text3 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(text3, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x06002D58 RID: 11608 RVA: 0x001E9F36 File Offset: 0x001E8136
    Private Sub txtSubTotal1_TextChanged(sender As Object, e As EventArgs) Handles txtSubTotal1.TextChanged
        Me.Calc1()
    End Sub

    ' Token: 0x06002D59 RID: 11609 RVA: 0x001F1261 File Offset: 0x001EF461
    Private Sub txtParcelCharges_TextChanged(sender As Object, e As EventArgs) Handles txtParcelCharges.TextChanged
        Me.Calc1()
        Me.fillCurrencyTA()
    End Sub

    ' Token: 0x06002D5A RID: 11610 RVA: 0x001E9901 File Offset: 0x001E7B01
    Private Sub txtHDDiscountPer_TextChanged(sender As Object, e As EventArgs) Handles txtHDDiscountPer.TextChanged
        Me.Calc2()
    End Sub

    ' Token: 0x06002D5B RID: 11611 RVA: 0x001F1559 File Offset: 0x001EF759
    Private Sub txtEBDiscountPer_TextChanged(sender As Object, e As EventArgs) Handles txtEBDiscountPer.TextChanged
        Me.Calc3()
        Me.fillCurrencyEB()
    End Sub

    ' Token: 0x06002D5C RID: 11612 RVA: 0x001F1559 File Offset: 0x001EF759
    Private Sub txtCash3_TextChanged_1(sender As Object, e As EventArgs) Handles txtCash3.TextChanged
        Me.Calc3()
        Me.fillCurrencyEB()
    End Sub

    ' Token: 0x06002D5D RID: 11613 RVA: 0x001F156A File Offset: 0x001EF76A
    Private Sub btnTables_Click(sender As Object, e As EventArgs) Handles btnTables.Click
        frmTablesList.FillAvailableTables()
        frmTablesList.ShowDialog()
    End Sub

    ' Token: 0x06002D5E RID: 11614 RVA: 0x001F1590 File Offset: 0x001EF790
    Private Sub txtItemsKOT_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemsKOT.KeyDown
        Try
            Dim flag As Boolean = e.KeyCode = Keys.[Return]
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsKOT.Text + "%' or barcode = '" + Me.txtItemsKOT.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpItemsKOT.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                    button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                    button.FillColor = backColor
                    button.FillColor2 = backColor
                    button.Width = 130
                    button.Height = 60
                    button.BorderRadius = 10
                    button.BorderThickness = 1
                    button.Animated = True
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button.ForeColor = Color.White
                    Me.UserButtons.Add(button)
                    Me.flpItemsKOT.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.Button1_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D5F RID: 11615 RVA: 0x001F175C File Offset: 0x001EF95C
    Private Sub txtItemsTA_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemsTA.KeyDown
        Try
            Dim button100 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()

            Dim flag As Boolean = e.KeyCode = Keys.[Return]
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish where Dish.barcode= '" + Me.txtItemsTA.Text + "' and Temp_Stock_Store.Qty > 0"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpItemsTA.Controls.Clear()
                While ModClasses.rdr.Read()

                    button100.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                    button100.FillColor = backColor
                    button100.FillColor2 = backColor
                    button100.Width = 130
                    button100.Height = 60
                    button100.BorderRadius = 10
                    button100.BorderThickness = 1
                    button100.Animated = True
                    button100.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button100.ForeColor = Color.White
                    Me.UserButtons.Add(button100)
                    Me.flpItemsTA.Controls.Add(button100)
                    AddHandler button100.Click, AddressOf Me.ButtonTA1_Click

                End While

                ModClasses.con.Close()
                Try
                    If flpItemsTA.Controls.Count = 1 Then







                        Dim text As String = button100.Text


                        ModClasses.con.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText2 As String = "select Dish from temp_Stock_Store where Dish like N'%" + text + "%'and Qty < 10"
                        ModClasses.cmd = New SqlCommand(cmdText2)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag2 As Boolean = ModClasses.rdr.Read()
                        If flag2 Then
                            '	 frmCustomDialog16.ShowDialog()
                        End If
                        ModClasses.con.Close()



                        con = New SqlConnection(cs)
                        con.Open()
                        cmd = con.CreateCommand()
                        cmd.CommandText = "SELECT rtrim(PID) from Product where ProductName like N'%" + text + "%'"
                        rdr = cmd.ExecuteReader()
                        If rdr.Read() Then

                            pid.Text = rdr.GetValue(0)

                        End If
                        If (rdr IsNot Nothing) Then
                            rdr.Close()
                        End If
                        If con.State = ConnectionState.Open Then
                            con.Close()
                        End If


                        ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                        ModClasses.con2.Open()
                        ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                        ModClasses.cmd2.CommandText = " SELECT max(PurchaseID) FROM Purchase_Join where ProductID=@d1 "
                        ModClasses.cmd2.Parameters.AddWithValue("@d1", pid.Text)
                        ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                        Dim flag222 As Boolean = ModClasses.rdr2.Read()
                        If flag222 Then
                            Me.max.Text = rdr2.GetValue(0)

                        End If


                        Dim flag223 As Boolean = ModClasses.rdr2 IsNot Nothing
                        If flag223 Then
                            ModClasses.rdr2.Close()
                        End If
                        Dim flag233 As Boolean = ModClasses.con2.State = ConnectionState.Open
                        If flag233 Then
                            ModClasses.con2.Close()
                        End If


                        ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                        ModClasses.con2.Open()
                        ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                        ModClasses.cmd2.CommandText = "SELECT RTRIM(price) FROM Purchase_Join where ProductID=@d1 and PurchaseID=@d2 group by price"
                        ModClasses.cmd2.Parameters.AddWithValue("@d1", pid.Text)
                        ModClasses.cmd2.Parameters.AddWithValue("@d2", max.Text)

                        ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                        Dim flag22 As Boolean = ModClasses.rdr2.Read()
                        If flag22 Then
                            Me.price.Text = rdr2.GetValue(0)

                        End If


                        Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
                        If flag23 Then
                            ModClasses.rdr2.Close()
                        End If
                        Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
                        If flag33 Then
                            ModClasses.con2.Close()
                        End If
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText3 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText3)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag3 As Boolean = ModClasses.rdr.Read()
                        If flag3 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                    Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
                                    sqlConnection.Open()
                                    Dim sqlCommand As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock_RM where ProductID=@d1", sqlConnection)
                                    sqlCommand.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)))
                                    Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter(sqlCommand)
                                    Dim dataSet As DataSet = New DataSet()
                                    sqlDataAdapter.Fill(dataSet)
                                    Dim flag4 As Boolean = dataSet.Tables(0).Rows.Count > 0
                                    If flag4 Then
                                        Dim num As Decimal = Conversions.ToDecimal(dataSet.Tables(0).Rows(0)("Qty"))
                                        Dim flag5 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) > Conversion.Val(num)
                                        If flag5 Then
                                            '		 frmCustomDialog13.ShowDialog()
                                            Return
                                        End If
                                    End If
                                    sqlConnection.Close()
                                Next
                            Finally
                                Dim enumerator As IEnumerator
                                If TypeOf enumerator Is IDisposable Then
                                    TryCast(enumerator, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        ModClasses.cmd = ModClasses.con.CreateCommand()
                        ModClasses.cmd.CommandText = "SELECT Rate,Category,Discount FROM Dish WHERE DishName like N'%" + text + "%'"
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag6 As Boolean = ModClasses.rdr.Read()
                        If flag6 Then
                            Me.txtRate_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                            Me.txtCategory_Food.Text = ModClasses.rdr.GetString(1)
                            Me.txtDiscountPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                        End If
                        Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag7 Then
                            ModClasses.rdr.Close()
                        End If
                        Dim flag8 As Boolean = ModClasses.con.State = ConnectionState.Open
                        If flag8 Then
                            ModClasses.con.Close()
                        End If
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        ModClasses.cmd = ModClasses.con.CreateCommand()
                        ModClasses.cmd.CommandText = "SELECT VAT,ST,SC FROM Category WHERE CategoryName=@d1"
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategory_Food.Text)
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag9 As Boolean = ModClasses.rdr.Read()
                        If flag9 Then
                            Me.txtVATPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                            Me.txtServiceTaxPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                            Me.txtSCPer.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                        End If
                        Dim flag10 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag10 Then
                            ModClasses.rdr.Close()
                        End If
                        Dim flag11 As Boolean = ModClasses.con.State = ConnectionState.Open
                        If flag11 Then
                            ModClasses.con.Close()
                        End If

                        Me.Compute()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText24 As String = "select Qty from temp_Stock_Store where Dish like N'%" + text + "%'"
                        ModClasses.cmd = New SqlCommand(cmdText24)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag24 As Boolean = ModClasses.rdr.Read()
                        If flag24 Then
                            TextBox12.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                            ModClasses.con.Close()
                            TextBox13.Text = Conversion.Val(TextBox12.Text - 1)
                        End If

                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        ModClasses.cmd = ModClasses.con.CreateCommand()
                        ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Category_Discount WHERE category=N'" & Me.txtCategory_Food.Text & "' and from_date <='" & DateTimePicker2.Value.Date & "' and to_date >= '" & DateTimePicker2.Value.Date & "'"
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag99 As Boolean = ModClasses.rdr.Read()
                        If flag99 Then
                            Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

                        End If
                        Dim flag1010 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag1010 Then
                            ModClasses.rdr.Close()
                        End If
                        Dim flag110 As Boolean = ModClasses.con.State = ConnectionState.Open
                        If flag110 Then
                            ModClasses.con.Close()
                        End If


                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        ModClasses.cmd = ModClasses.con.CreateCommand()
                        ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Item_Discount WHERE Item=N'" & text & "' and from_date <='" & DateTimePicker2.Value.Date & "' and to_date >= '" & DateTimePicker2.Value.Date & "'"
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag999 As Boolean = ModClasses.rdr.Read()
                        If flag999 Then
                            Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

                        End If
                        Dim flag1000 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag1000 Then
                            ModClasses.rdr.Close()
                        End If
                        Dim flag1100 As Boolean = ModClasses.con.State = ConnectionState.Open
                        If flag1100 Then
                            ModClasses.con.Close()
                        End If


                        Dim bolDuplicateWasFound As Boolean = False


                        For y As Integer = 0 To DataGridView3.Rows.Count - 1
                            If text = DataGridView3.Rows(y).Cells(0).Value.ToString Then



                                bolDuplicateWasFound = True




                                DataGridView3.Rows(y).Cells(2).Value = DataGridView3.Rows(y).Cells(2).Value + 1
                                DataGridView3.Rows(y).Cells(3).Value = DataGridView3.Rows(y).Cells(1).Value * DataGridView3.Rows(y).Cells(2).Value


                                state.Text = "add items"

                                Dim value2 As Double = Me.GrandTotal_Food2()

                                value2 = Math.Round(value2, 2)
                                Me.lblBalance1.Text = Conversions.ToString(value2)
                                Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
                                Me.Calc1()
                                Me.fillCurrencyTA()
                                Me.Clear()

                                txtItemsTA.Text = ""
                                txtItemsTA.Focus()


                                Exit Sub


                            End If

                        Next


                        state.Text = "add items"




                        Me.DataGridView3.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text) + Val(txtServiceTaxPer_Food.Text), Conversion.Val(Me.price.Text), Me.txtCategory_Food.Text, Val(TextBox13.Text)})



                        Dim value As Double = Me.GrandTotal_Food2()

                        value = Math.Round(value, 2)
                        Me.lblBalance1.Text = Conversions.ToString(value)
                        Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
                        Me.Calc1()
                        Me.fillCurrencyTA()
                        Me.Clear()


                        txtItemsTA.Text = ""
                        txtItemsTA.Focus()





                    ElseIf flpItemsTA.Controls.Count > 1 Then
                        Exit Try

                    End If

                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
                txtItemsTA.Text = ""
                txtItemsTA.Focus()

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D60 RID: 11616 RVA: 0x001F1928 File Offset: 0x001EFB28
    Private Sub txtItemsHD_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemsHD.KeyDown
        Try
            Dim flag As Boolean = e.KeyCode = Keys.[Return]
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsHD.Text + "%' or barcode = '" + Me.txtItemsHD.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpItemsHD.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                    button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                    button.FillColor = backColor
                    button.FillColor2 = backColor
                    button.Width = 130
                    button.Height = 60
                    button.BorderRadius = 10
                    button.BorderThickness = 1
                    button.Animated = True
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button.ForeColor = Color.White
                    Me.UserButtons.Add(button)
                    Me.flpItemsHD.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.ButtonHD1_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D61 RID: 11617 RVA: 0x001F1AF4 File Offset: 0x001EFCF4
    Private Sub txtItemsEB_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemsEB.KeyDown
        Try
            Dim flag As Boolean = e.KeyCode = Keys.[Return]
            If flag Then
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsEB.Text + "%' or barcode = '" + Me.txtItemsEB.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpItemsEB.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                    button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                    button.FillColor = backColor
                    button.FillColor2 = backColor
                    button.Width = 130
                    button.Height = 60
                    button.BorderRadius = 10
                    button.BorderThickness = 1
                    button.Animated = True
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button.ForeColor = Color.White
                    Me.UserButtons.Add(button)
                    Me.flpItemsEB.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.ButtonEB1_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D62 RID: 11618 RVA: 0x001F1CC0 File Offset: 0x001EFEC0
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsKOT.Text + "%' or barcode = '" + Me.txtItemsKOT.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsKOT.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsKOT.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.Button1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D63 RID: 11619 RVA: 0x001F1E74 File Offset: 0x001F0074
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsTA.Text + "%' or barcode = '" + Me.txtItemsTA.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsTA.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.ButtonTA1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D64 RID: 11620 RVA: 0x001F2028 File Offset: 0x001F0228
    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsHD.Text + "%' or barcode = '" + Me.txtItemsHD.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsHD.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsHD.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.ButtonHD1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D65 RID: 11621 RVA: 0x001F21DC File Offset: 0x001F03DC
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsEB.Text + "%' or barcode = '" + Me.txtItemsEB.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsEB.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsEB.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.ButtonEB1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D66 RID: 11622 RVA: 0x001F2390 File Offset: 0x001F0590
    Private Sub btnWallet_Click(sender As Object, e As EventArgs) Handles btnWallet.Click
        frmWalletList.lblSet.Text = "KOT"
        frmWalletList.ShowDialog()
    End Sub

    ' Token: 0x06002D67 RID: 11623 RVA: 0x001F23BD File Offset: 0x001F05BD
    Private Sub btnWallet1_Click(sender As Object, e As EventArgs) Handles btnWallet1.Click
        frmWalletList.lblSet.Text = "Takeaway"
        frmWalletList.ShowDialog()
    End Sub

    ' Token: 0x06002D68 RID: 11624 RVA: 0x001F23EA File Offset: 0x001F05EA
    Private Sub btnWallet2_Click(sender As Object, e As EventArgs) Handles btnWallet2.Click
        frmWalletList.lblSet.Text = "Home Delivery"
        frmWalletList.ShowDialog()
    End Sub

    ' Token: 0x06002D69 RID: 11625 RVA: 0x001F2417 File Offset: 0x001F0617
    Private Sub btnWallet3_Click(sender As Object, e As EventArgs) Handles btnWallet3.Click
        frmWalletList.lblSet.Text = "Express Billing"
        frmWalletList.ShowDialog()
    End Sub

    ' Token: 0x06002D6A RID: 11626 RVA: 0x001F2444 File Offset: 0x001F0644
    Private Sub btnUpdateFinalBill_Click(sender As Object, e As EventArgs) Handles btnUpdateFinalBill.Click
        Try
            Dim flag As Boolean = Me.DataGridView2.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.lblPaymentMode.Focus()
                Else
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtCash.Text, "", False) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter cash", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtCash.Focus()
                    Else
                        Dim flag4 As Boolean = Conversion.Val(Me.txtGrandTotal.Text) > Conversion.Val(Me.txtCash.Text)
                        If flag4 Then
                            MessageBox.Show("cash can not be less than grand total", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Else
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = String.Concat(New String() {"Update RestaurantPOS_BillingInfoKOT set GrandTotal=", Me.txtGrandTotal.Text, ",Cash=", Me.txtCash.Text, ",Change=", Me.txtChange.Text, ",PaymentMode=@d1,ExchangeRate=", Me.txtExchangeRate.Text, ",CurrencyCode=@d2,KOTDiscountPer=", Me.txtKOTDiscPer.Text, ",DiscountReason=@d3 where BillNo= '", Me.lblBillNo1.Text, "'"})
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblPaymentMode.Text)
                            Dim flag5 As Boolean = Operators.CompareString(Me.lblCurrencyValKOT.Text, "", False) <> 0
                            If flag5 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblCurrencyValKOT.Text)
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.str)
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtKOTDiscountReason.Text)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = "delete from RestaurantPOS_OrderedProductBillKOT where BillID=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtBillID.Text))
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.con.Close()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText3 As String = "insert into RestaurantPOS_OrderedProductBillKOT(BillID,TableNo,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount) VALUES (" + Me.txtBillID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14)"
                            ModClasses.cmd = New SqlCommand(cmdText3)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Prepare()
                            Try
                                For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                    Dim flag6 As Boolean = Not dataGridViewRow.IsNewRow
                                    If flag6 Then
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)))
                                        ModClasses.cmd.Parameters.AddWithValue("@d14", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(13).Value)))
                                        ModClasses.cmd.ExecuteNonQuery()
                                        ModClasses.cmd.Parameters.Clear()
                                    End If
                                Next
                            Finally
                                Dim enumerator As IEnumerator
                                If TypeOf enumerator Is IDisposable Then
                                    TryCast(enumerator, IDisposable).Dispose()
                                End If
                            End Try
                            ModClasses.con.Close()
                            Dim flag7 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "كاش", False) = 0
                            If flag7 Then
                                ModFunc.LedgerUpdate(DateTime.Today, "Cash Account", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "", Me.lblBillNo1.Text, "Restaurant POS")
                            Else
                                Dim flag8 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode.Text, "Debit Card", False) = 0
                                If flag8 Then
                                    ModFunc.LedgerUpdate(DateTime.Today, "Bank Account", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "", Me.lblBillNo1.Text, "Restaurant POS")
                                Else
                                    ModFunc.LedgerUpdate(DateTime.Today, "Wallet Account", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text)), "", Me.lblBillNo1.Text, "Restaurant POS")
                                End If
                            End If
                            Dim flag9 As Boolean = Operators.CompareString(Me.lblPaymentMode.Text, "كاش", False) = 0 And Operators.CompareString(Me.txtCashDrawer.Text, "Enabled", False) = 0 And Conversion.Val(Me.txtCash.Text) > 0.0
                            If flag9 Then
                                Me.OpenCashdrawer()
                            End If
                            Me.fillTableNo()
                            Me.btnUpdate.Enabled = False
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06002D6B RID: 11627 RVA: 0x001F2D3C File Offset: 0x001F0F3C
    Private Sub btnLoyaltyCard2_Click(sender As Object, e As EventArgs)
        Dim flag As Boolean = Me.DataGridView4.Rows.Count = 0
        If flag Then
            MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            frmMemberBalance.lblSet.Text = "HD"
            frmMemberBalance.Reset()
            frmMemberBalance.lblAmount.Text = Me.txtGrandTotal2.Text
            frmMemberBalance.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D6C RID: 11628 RVA: 0x001F2DD4 File Offset: 0x001F0FD4
    Private Sub btnLoyaltyCard_Click(sender As Object, e As EventArgs)
        Dim flag As Boolean = Me.DataGridView2.Rows.Count = 0
        If flag Then
            MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            frmMemberBalance.lblSet.Text = "Dine In Billing"
            frmMemberBalance.Reset()
            Dim flag2 As Boolean = Operators.CompareString(Me.lblCurrencyValKOT.Text, "", False) <> 0
            If flag2 Then
                Me.GetExchangeRate(Me.lblCurrencyValKOT.Text)
                frmMemberBalance.lblTempAmount.Text = Me.txtGrandTotal.Text
            Else
                frmMemberBalance.lblTempAmount.Text = ""
            End If
            frmMemberBalance.lblAmount.Text = Conversions.ToString(Conversion.Val(Me.txtGrandTotal.Text) * Conversion.Val(Me.txtExchangeRate.Text))
            frmMemberBalance.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D6D RID: 11629 RVA: 0x001F2EF8 File Offset: 0x001F10F8
    Private Sub btnLoyaltyCard1_Click(sender As Object, e As EventArgs)
        Dim flag As Boolean = Me.DataGridView3.Rows.Count = 0
        If flag Then
            MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            frmMemberBalance.lblSet.Text = "TA"
            frmMemberBalance.Reset()
            Dim flag2 As Boolean = Operators.CompareString(Me.lblCurrencyValTA.Text, "", False) <> 0
            If flag2 Then
                Me.GetExchangeRate(Me.lblCurrencyValTA.Text)
                frmMemberBalance.lblTempAmount.Text = Me.txtGrandTotal1.Text
            Else
                frmMemberBalance.lblTempAmount.Text = ""
            End If
            frmMemberBalance.lblAmount.Text = Conversions.ToString(Conversion.Val(Me.txtGrandTotal1.Text) * Conversion.Val(Me.txtExchangeRate.Text))
            frmMemberBalance.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D6E RID: 11630 RVA: 0x001F301C File Offset: 0x001F121C
    Private Sub btnLoyaltyCard3_Click(sender As Object, e As EventArgs)
        Dim flag As Boolean = Me.DataGridView5.Rows.Count = 0
        If flag Then
            MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            frmMemberBalance.lblSet.Text = "EB"
            frmMemberBalance.Reset()
            Dim flag2 As Boolean = Operators.CompareString(Me.lblCurrencyValEB.Text, "", False) <> 0
            If flag2 Then
                Me.GetExchangeRate(Me.lblCurrencyValEB.Text)
                frmMemberBalance.lblTempAmount.Text = Me.txtGrandTotal3.Text
            Else
                frmMemberBalance.lblTempAmount.Text = ""
            End If
            frmMemberBalance.lblAmount.Text = Conversions.ToString(Conversion.Val(Me.txtGrandTotal3.Text) * Conversion.Val(Me.txtExchangeRate.Text))
            frmMemberBalance.ShowDialog()
        End If
    End Sub

    ' Token: 0x06002D6F RID: 11631 RVA: 0x001E9F36 File Offset: 0x001E8136
    Private Sub txtGrandTotal1_TextChanged(sender As Object, e As EventArgs) Handles txtGrandTotal1.TextChanged
        Me.Calc1()
    End Sub

    ' Token: 0x06002D70 RID: 11632 RVA: 0x001EF74D File Offset: 0x001ED94D 
    Private Sub txtKOTDiscPer_Enter(sender As Object, e As EventArgs) Handles txtKOTDiscPer.Enter
    End Sub

    ' Token: 0x06002D71 RID: 11633 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtTADiscountPer_Enter(sender As Object, e As EventArgs) Handles txtTADiscountPer.Enter
    End Sub

    ' Token: 0x06002D72 RID: 11634 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtHDDiscountPer_Enter(sender As Object, e As EventArgs) Handles txtHDDiscountPer.Enter
    End Sub

    ' Token: 0x06002D73 RID: 11635 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtEBDiscountPer_Enter(sender As Object, e As EventArgs) Handles txtEBDiscountPer.Enter
    End Sub

    ' Token: 0x06002D74 RID: 11636 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtHDDiscountReason_Enter(sender As Object, e As EventArgs)
    End Sub

    ' Token: 0x06002D75 RID: 11637 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtTADiscountReason_Enter(sender As Object, e As EventArgs) Handles txtTADiscountReason.Enter
    End Sub

    ' Token: 0x06002D76 RID: 11638 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtKOTDiscountReason_Enter(sender As Object, e As EventArgs) Handles txtKOTDiscountReason.Enter
    End Sub

    ' Token: 0x06002D77 RID: 11639 RVA: 0x001F3140 File Offset: 0x001F1340
    Public Sub OSKeyboardClose()
        Dim is64BitOperatingSystem As Boolean = Environment.Is64BitOperatingSystem
        If is64BitOperatingSystem Then
            Dim num As Long
            Dim flag As Boolean = frmPOS.Wow64DisableWow64FsRedirection(num)
            If flag Then
                Dim processesByName As Process() = Process.GetProcessesByName("osk")
                Dim num2 As Integer = processesByName.Count() - 1
                For i As Integer = 0 To num2
                    processesByName(i).Kill()
                Next
                frmPOS.Wow64EnableWow64FsRedirection(num)
            End If
        Else
            Dim processesByName2 As Process() = Process.GetProcessesByName("osk")
            Dim num3 As Integer = processesByName2.Count() - 1
            For j As Integer = 0 To num3
                processesByName2(j).Kill()
            Next
        End If
    End Sub

    ' Token: 0x06002D78 RID: 11640 RVA: 0x001F31D4 File Offset: 0x001F13D4
    Private Sub txtKOTDiscPer_Leave(sender As Object, e As EventArgs) Handles txtKOTDiscPer.Leave
        Me.OSKeyboardClose()
    End Sub

    ' Token: 0x06002D79 RID: 11641 RVA: 0x001F31D4 File Offset: 0x001F13D4
    Private Sub txtTADiscountPer_Leave(sender As Object, e As EventArgs) Handles txtTADiscountPer.Leave
        Me.OSKeyboardClose()
    End Sub

    ' Token: 0x06002D7A RID: 11642 RVA: 0x001F31D4 File Offset: 0x001F13D4
    Private Sub txtHDDiscountPer_Leave(sender As Object, e As EventArgs) Handles txtHDDiscountPer.Leave
        Me.OSKeyboardClose()
    End Sub

    ' Token: 0x06002D7B RID: 11643 RVA: 0x001F31D4 File Offset: 0x001F13D4
    Private Sub txtEBDiscountPer_Leave(sender As Object, e As EventArgs) Handles txtEBDiscountPer.Leave
        Me.OSKeyboardClose()
    End Sub

    ' Token: 0x06002D7C RID: 11644 RVA: 0x001EF74D File Offset: 0x001ED94D
    Private Sub txtItemsKOT_Enter(sender As Object, e As EventArgs) Handles txtItemsKOT.Enter
        Me.OSKeyboard()
    End Sub

    ' Token: 0x06002D7D RID: 11645 RVA: 0x001F31D4 File Offset: 0x001F13D4
    Private Sub txtItemsKOT_Leave(sender As Object, e As EventArgs) Handles txtItemsKOT.Leave
        Me.OSKeyboardClose()
    End Sub

    ' Token: 0x06002D7E RID: 11646 RVA: 0x001F31DE File Offset: 0x001F13DE
    Private Sub btnPizza1_Click(sender As Object, e As EventArgs) Handles btnPizza1.Click
        frmPizzaPOS.Reset()
        frmPizzaPOS.lblSet.Text = "KOT"
        frmPizzaPOS.ShowDialog()
    End Sub

    ' Token: 0x06002D7F RID: 11647 RVA: 0x001F321B File Offset: 0x001F141B
    Private Sub btnPizza3_Click(sender As Object, e As EventArgs) Handles btnPizza3.Click
        frmPizzaPOS.Reset()
        frmPizzaPOS.lblSet.Text = "HD"
        frmPizzaPOS.ShowDialog()
    End Sub

    ' Token: 0x06002D80 RID: 11648 RVA: 0x001F3258 File Offset: 0x001F1458
    Private Sub btnPizza2_Click(sender As Object, e As EventArgs) Handles btnPizza2.Click
        frmPizzaPOS.Reset()
        frmPizzaPOS.lblSet.Text = "TA"
        frmPizzaPOS.ShowDialog()
    End Sub

    ' Token: 0x06002D81 RID: 11649 RVA: 0x001F3295 File Offset: 0x001F1495
    Private Sub btnPizza4_Click(sender As Object, e As EventArgs) Handles btnPizza4.Click
        frmPizzaPOS.Reset()
        frmPizzaPOS.lblSet.Text = "EB"
        frmPizzaPOS.ShowDialog()
    End Sub

    ' Token: 0x04000DD5 RID: 3541


    ' Token: 0x04000F6E RID: 3950
    Private Const VerticalStep As Integer = 40

    ' Token: 0x04000F6F RID: 3951
    Private Filename As String

    ' Token: 0x04000F70 RID: 3952
    Private UserButtons As List(Of Guna.UI2.WinForms.Guna2GradientButton)

    ' Token: 0x04000F71 RID: 3953
    Private sign_Indicator As Integer

    ' Token: 0x04000F72 RID: 3954
    Private variable1 As Double

    ' Token: 0x04000F73 RID: 3955
    Private variable2 As Double

    ' Token: 0x04000F74 RID: 3956
    Private fl As Boolean

    ' Token: 0x04000F75 RID: 3957
    Private s As String

    ' Token: 0x04000F76 RID: 3958
    Private x As String

    ' Token: 0x04000F77 RID: 3959
    Private num1 As Decimal

    ' Token: 0x04000F78 RID: 3960
    Private num2 As Decimal

    ' Token: 0x04000F79 RID: 3961
    Private num3 As Decimal

    ' Token: 0x04000F7A RID: 3962
    Private num4 As Decimal

    ' Token: 0x04000F7B RID: 3963
    Private num5 As Decimal

    ' Token: 0x04000F7C RID: 3964
    Private num6 As Decimal

    ' Token: 0x04000F7D RID: 3965
    Private num7 As Decimal

    ' Token: 0x04000F7E RID: 3966
    Private s1 As String

    ' Token: 0x04000F7F RID: 3967
    Private s2 As String

    ' Token: 0x04000F80 RID: 3968
    Private s3 As String

    ' Token: 0x04000F81 RID: 3969
    Private s4 As String

    ' Token: 0x04000F82 RID: 3970
    Private str1 As String

    ' Token: 0x04000F83 RID: 3971
    Private str2 As Integer

    ' Token: 0x04000F84 RID: 3972
    Private str As String

    ' Token: 0x04000F85 RID: 3973
    Private m As Decimal

    ' Token: 0x04000F86 RID: 3974
    Private i1 As Integer

    ' Token: 0x04000F87 RID: 3975
    Private i2 As Integer

    ' Token: 0x04000F88 RID: 3976
    Private a As Decimal

    ' Token: 0x04000F89 RID: 3977
    Private CurrentTextBox As TextBox
    Private Sub btnCreditCustomer_Click(sender As Object, e As EventArgs) Handles btnCreditCustomer.Click
        frmRPOSCard.ShowDialog()
    End Sub

    Private Sub btnPrint1_Click(sender As Object, e As EventArgs) Handles btnPrint1.Click
        Print1()
    End Sub

    Private Sub lvTable_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvTable.SelectedIndexChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
    Public btn As New Guna.UI2.WinForms.Guna2GradientButton
    Public dis As New TextBox
    Public disres As New TextBox

    Public dismon As New TextBox

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        btn = Button4
        dis = txtEBDiscountPer
        disres = txtEBDiscountReason
        frmadminloin.reset()
        frmadminloin.ShowDialog()
        If frmadminloin.UserType.Text = "Admin" Then
            dis.Enabled = True
            disres.Enabled = True
        ElseIf frmadminloin.UserType.Text = "Super Admin" Then
            dis.Enabled = True
            disres.Enabled = True
        End If
    End Sub


    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    txtKOTDiscPer.Text = Val(5)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                txtKOTDiscPer.Text = Val(5)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If




    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        btn = Button6
        dis = txtTADiscountPer
        disres = txtTADiscountReason
        dismon = TextBox11
        frmadminloin.reset()
        frmadminloin.ShowDialog()
        If frmadminloin.UserType.Text = "Admin" Then
            dis.Enabled = True
            disres.Enabled = True
            dismon.Enabled = True

        ElseIf frmadminloin.UserType.Text = "Super Admin" Then
            dis.Enabled = True
            disres.Enabled = True
            dismon.Enabled = True
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        btn = Button5
        dis = txtHDDiscountPer
        frmadminloin.reset()
        frmadminloin.ShowDialog()
        If frmadminloin.UserType.Text = "Admin" Then
            dis.Enabled = True
            disres.Enabled = True
        ElseIf frmadminloin.UserType.Text = "Super Admin" Then
            dis.Enabled = True
            disres.Enabled = True
        End If
    End Sub

    Private Sub cmbGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbGroup.SelectedIndexChanged

    End Sub

    Private Sub txtItemsEB_TextChanged(sender As Object, e As EventArgs) Handles txtItemsEB.TextChanged

    End Sub

    Private Sub txtItemsKOT_TextChanged(sender As Object, e As EventArgs) Handles txtItemsKOT.TextChanged

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName,Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsHD.Text + "%' or barcode = '" + Me.txtItemsHD.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsHD.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button.FillColor = backColor
                button.FillColor2 = backColor
                button.Width = 130
                button.Height = 60
                button.BorderRadius = 10
                button.BorderThickness = 1
                button.Animated = True
                button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button.ForeColor = Color.White
                Me.UserButtons.Add(button)
                Me.flpItemsHD.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.Button1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.lblDateTime.Text = DateAndTime.Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")

    End Sub

    Private Sub flpItemsTA_Paint(sender As Object, e As PaintEventArgs) Handles flpItemsTA.Paint

    End Sub

    Private Sub btnCreditCustomer1_Click(sender As Object, e As EventArgs) Handles btnCreditCustomer1.Click

        If Val(lblMemberID.Text) = 0 Then
            MsgBox("برجاء اختيار العميل اولا", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If
        payes.txtSubtotal.Text = txtGrandTotal1.Text
        payes.reset()
        payes.ShowDialog()
    End Sub

    Private Sub txtNotes_TextChanged(sender As Object, e As EventArgs) Handles txtNotes.TextChanged

    End Sub

    Private Sub Panel12_Paint(sender As Object, e As PaintEventArgs) Handles Panel12.Paint

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        If Conversion.Val(TextBox2.Text) > 1 Then
            Panel12.Visible = True
        ElseIf Conversion.Val(TextBox2.Text) = 1 Then
            Panel12.Visible = False
        End If
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub DataGridView4_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView4.CellContentClick

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        frmMemberList.Reset()
        'frmMemberList.state.Text = "TA"
        frmMemberList.ShowDialog()

    End Sub

    Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles TextBox8.TextChanged


        Calc2()

    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs)
        Me.Reset()
    End Sub



    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs) Handles TextBox9.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID, Member.Name, Member.Address, Member.ContactNo FROM pay2 INNER JOIN (RestaurantPOS_BillingInfoTA INNER JOIN Member ON RestaurantPOS_BillingInfoTA.Member_ID = Member.MemberID) ON pay2.bill_id = RestaurantPOS_BillingInfoTA.Id  WHERE (((pay2.payed)='No')) and ( Member.Name like '%" & TextBox9.Text & "%' or Member.ContactNo like '%" & TextBox9.Text & "%' )group by Member.MemberID,Member.Name,Member.Address,Member.ContactNo order by Member.Name ", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView8.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView8.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
            DataGridView8.Visible = True
            DataGridView6.Visible = False
            Button10.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub TextBox12_TextChanged(sender As Object, e As EventArgs)
        Dim a7a, a7a2, a7a3 As Double
        a7a = TextBox8.Text
        a7a2 = txtGrandTotal2.Text
        a7a3 = a7a2 - a7a
    End Sub

    Private Sub Label60_Click(sender As Object, e As EventArgs) Handles Label60.Click

    End Sub

    Private Sub DataGridView8_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView8.CellDoubleClick
        Try


            Try
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView8.SelectedRows(0)
                Label76.Text = dataGridViewRow.Cells(0).Value.ToString
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT Member.Name, pay2.bill_id, pay2.payed_count, pay2.date, pay2.id ,pay2.bill_id,pay2.cus_id,pay2.Remaining_amount,Remaining_payes FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where Member.MemberID = '" & dataGridViewRow.Cells(0).Value.ToString() & "' and pay2.payed='No'", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView6.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView6.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8)})
                End While
                DataGridView8.Visible = False
                DataGridView6.Visible = True

                Button10.Visible = True
            Catch ex As Exception
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub DataGridView7_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    'Private Sub DataGridView6_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView6.CellDoubleClick
    '    Try
    '        Dim dataGridViewRow As DataGridViewRow = Me.DataGridView6.SelectedRows(0)

    '        ModClasses.con = New SqlConnection(ConnectionString.cs)
    '        ModClasses.con.Open()
    '        ModClasses.cmd = New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish, sum(RestaurantPOS_OrderedProductBillTA.Quantity) as Quantity , sum(RestaurantPOS_OrderedProductBillTA.TotalAmount) as TotalAmount FROM RestaurantPOS_BillingInfoTA INNER JOIN RestaurantPOS_OrderedProductBillTA ON RestaurantPOS_BillingInfoTA.BillNo = RestaurantPOS_OrderedProductBillTA.BillID where RestaurantPOS_BillingInfoTA.BillNo = '" & dataGridViewRow.Cells(0).Value.ToString() & "' Group By  RestaurantPOS_OrderedProductBillTA.Dish ", ModClasses.con)
    '        ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
    '        Me.DataGridView7.Rows.Clear()
    '        While ModClasses.rdr.Read()
    '            Me.DataGridView7.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
    '        End While
    '        ModClasses.con.Close()
    '        DataGridView8.Visible = False
    '        DataGridView7.Visible = True
    '        DataGridView6.Visible = False

    '        Button10.Visible = True

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
    '    End Try
    'End Sub





    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        DataGridView8.Visible = True
        DataGridView6.Visible = False
        Button10.Visible = False
    End Sub

    Private Sub TextBox10_TextChanged(sender As Object, e As EventArgs) Handles TextBox10.TextChanged

        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Member.Name,Member.ContactNo, RestaurantPOS_BillingInfoTA.id, RestaurantPOS_BillingInfoTA.BillDate, RestaurantPOS_BillingInfoTA.TADiscountPer,RestaurantPOS_BillingInfoTA.dismon, RestaurantPOS_BillingInfoTA.subtotal-RestaurantPOS_BillingInfoTA.GrandTotal,RestaurantPOS_BillingInfoTA.subtotal, RestaurantPOS_BillingInfoTA.GrandTotal, RestaurantPOS_BillingInfoTA.PaymentMode, Registration.UserID,Member.MemberID FROM (Member INNER JOIN RestaurantPOS_BillingInfoTA ON Member.MemberID = RestaurantPOS_BillingInfoTA.Member_ID) INNER JOIN Registration ON RestaurantPOS_BillingInfoTA.Operator = Registration.UserID where Member.Name like N'%" & TextBox10.Text & "%' or Member.ContactNo like N'%" & TextBox10.Text & "%' or RestaurantPOS_BillingInfoTA.BillNo like N'%" & TextBox10.Text & "%'", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.DataGridView9.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.DataGridView9.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11)})
            End While
            DataGridView10.Visible = False
            DataGridView9.Visible = True
            Button11.Visible = False






        Catch ex As Exception

        End Try


    End Sub

    Private Sub DataGridView9_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView9.CellDoubleClick
        Try

            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView9.SelectedRows(0)
            Label77.Text = dataGridViewRow.Cells(2).Value.ToString()
            frmrevers.custid.Text = dataGridViewRow.Cells(11).Value.ToString()

            dis1.Text = dataGridViewRow.Cells(5).Value.ToString()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            '            Try


            '                ModClasses.con = New SqlConnection(ConnectionString.cs)
            '                ModClasses.con.Open()
            '                ModClasses.cmd = New SqlCommand("SELECT (RestaurantPOS_BillingInfoTA.dismon/Sum(RestaurantPOS_OrderedProductBillTA.Quantity)) AS SumOfQuantity
            'FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id
            'where RestaurantPOS_BillingInfoTA.id = '" & dataGridViewRow.Cells(2).Value.ToString() & "'  GROUP BY RestaurantPOS_BillingInfoTA.dismon, RestaurantPOS_OrderedProductBillTA.BillID ", ModClasses.con)
            '                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            '                While ModClasses.rdr.Read()

            '                    dis.Text = rdr.GetValue(0)




            '                End While






            '            Catch ex As Exception

            '            End Try


            Dim table As New DataTable()
            Dim command As New SqlCommand("SELECT RestaurantPOS_OrderedProductBillTA.Dish,RestaurantPOS_OrderedProductBillTA.Rate, ((RestaurantPOS_OrderedProductBillTA.Amount/RestaurantPOS_OrderedProductBillTA.Quantity) -((RestaurantPOS_OrderedProductBillTA.Amount/RestaurantPOS_OrderedProductBillTA.Quantity * ( RestaurantPOS_OrderedProductBillTA.DiscountPer)) /100)) , RestaurantPOS_OrderedProductBillTA.Quantity, RestaurantPOS_OrderedProductBillTA.DiscountPer , RestaurantPOS_OrderedProductBillTA.TotalAmount+ RestaurantPOS_OrderedProductBillTA.DiscountAmount,RestaurantPOS_OrderedProductBillTA.Quantity*(RestaurantPOS_OrderedProductBillTA.Rate -((RestaurantPOS_OrderedProductBillTA.Rate * ( RestaurantPOS_OrderedProductBillTA.DiscountPer)) /100)) ,RestaurantPOS_BillingInfoTA.BillDate,RestaurantPOS_OrderedProductBillTA.OP_ID FROM RestaurantPOS_OrderedProductBillTA INNER JOIN RestaurantPOS_BillingInfoTA ON RestaurantPOS_OrderedProductBillTA.BillID = RestaurantPOS_BillingInfoTA.Id WHERE (((RestaurantPOS_OrderedProductBillTA.BillID)='" & dataGridViewRow.Cells(2).Value.ToString() & "'))", con)


            Dim adapter As New SqlDataAdapter(command)

            adapter.Fill(table)

            DataGridView10.DataSource = table
            DataGridView10.Visible = True
            DataGridView9.Visible = False
            Button11.Visible = True
            With DataGridView10
                .RowHeadersVisible = True
                .Columns(0).HeaderCell.Value = "اسم المنتج"
                .Columns(1).HeaderCell.Value = "السعر قبل الخصم"
                .Columns(2).HeaderCell.Value = "السعر بعد الخصم"
                .Columns(3).HeaderCell.Value = "الكمية"
                .Columns(4).HeaderCell.Value = "نسبة الخصم"
                .Columns(5).HeaderCell.Value = "الاجمالى قبل الخصم"
                .Columns(6).HeaderCell.Value = "الاجمالى بعد الخصم"

                .Columns(7).Visible = False
                .Columns(8).Visible = False
                .ContextMenuStrip = ContextMenuStrip1

            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub تسجيلمرتجعToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles تسجيلمرتجعToolStripMenuItem.Click

        Dim dataGridViewRow As DataGridViewRow = Me.DataGridView10.SelectedRows(0)

        frmrevers.item.Text = dataGridViewRow.Cells(0).Value.ToString()
        frmrevers.TextBox3.Text = dataGridViewRow.Cells(2).Value.ToString()
        frmrevers.price.Text = dataGridViewRow.Cells(1).Value.ToString()
        frmrevers.billid.Text = Label77.Text
        frmrevers.billqty.Text = dataGridViewRow.Cells(3).Value.ToString()
        frmrevers.OP_ID.Text = dataGridViewRow.Cells(8).Value.ToString()
        Try
            frmrevers.TextBox4.Text = Val(frmrevers.TextBox2.Text) * Val(frmrevers.TextBox3.Text)
        Catch ex As Exception

        End Try
        frmrevers.ShowDialog()
    End Sub

    Private Sub DataGridView10_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView10.CellContentClick

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        DataGridView10.Visible = False
        DataGridView9.Visible = True
        Button11.Visible = False
    End Sub

    Private Sub Panel10_Paint(sender As Object, e As PaintEventArgs) Handles Panel10.Paint

    End Sub

    Private Sub txtItemsTA_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtItemsTA.KeyPress

    End Sub

    Private Sub txtItemsTA_TextChanged(sender As Object, e As EventArgs) Handles txtItemsTA.TextChanged
        If txtItemsTA.Text = "" Then

            Exit Sub

        Else
            Try
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName, Dish.BackColor,Dish.Category, Temp_Stock_Store.Qty FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.txtItemsTA.Text + "%'  and Temp_Stock_Store.Qty > 0 ORDER BY 1"
                '  Dim cmdText As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM Temp_Stock_Store INNER JOIN Dish ON Temp_Stock_Store.barcode = Dish.barcode where Dish.barcode= '" + Me.txtItemsTA.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1"



                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpItemsTA.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button100 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()

                    button100.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                    button100.FillColor = backColor
                    button100.FillColor2 = backColor
                    button100.Width = 130
                    button100.Height = 60
                    button100.BorderRadius = 10
                    button100.BorderThickness = 1
                    button100.Animated = True
                    button100.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    button100.ForeColor = Color.White
                    Me.UserButtons.Add(button100)
                    Me.flpItemsTA.Controls.Add(button100)
                    AddHandler button100.Click, AddressOf Me.ButtonTA1_Click

                End While

                ModClasses.con.Close()


            Catch ex As Exception

            End Try

        End If

    End Sub

    Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs) Handles TextBox11.TextChanged
        Try
            If Not Val(TextBox11.Text) = 0 Then
                txtTADiscountPer.Text = Val(TextBox11.Text) / Val(txtSubTotal1.Text) * 100
            End If
        Catch ex As Exception

        End Try



    End Sub

    Private Sub Label56_Click(sender As Object, e As EventArgs) Handles Label56.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select RTRIM(RestaurantPOS_OrderedProductBillTA.Dish), RTRIM(RestaurantPOS_OrderedProductBillTA.Rate), RTRIM(RestaurantPOS_OrderedProductBillTA.Quantity) from RestaurantPOS_OrderedProductBillTA  where BillID = '" & Label56.Text & "'"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            DataGridView3.Rows.Clear()
            While (rdr.Read() = True)
                DataGridView3.Rows.Add(rdr(0), rdr(1), rdr(2))
            End While
            con.Close()
            txtBillID1.Text = Label56.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView6_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView6.CellContentClick

    End Sub
    Private Sub DataGridView9_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView9.CellContentClick

    End Sub
    Sub FillWarehouse()
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Name) FROM Member", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbcustname.Items.Clear()
            custname1.Items.Clear()

            For Each drow As DataRow In dtable.Rows
                cmbcustname.Items.Add(drow(0).ToString())
                custname1.Items.Add(drow(0).ToString())

            Next
            cmbcustname.AutoCompleteMode = AutoCompleteMode.Suggest
            cmbcustname.AutoCompleteSource = AutoCompleteSource.ListItems
            custname1.AutoCompleteMode = AutoCompleteMode.Suggest
            custname1.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(ContactNo) FROM Member", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbphone.Items.Clear()
            custphone1.Items.Clear()

            For Each drow As DataRow In dtable.Rows
                cmbphone.Items.Add(drow(0).ToString())
                custphone1.Items.Add(drow(0).ToString())

            Next
            custphone1.AutoCompleteMode = AutoCompleteMode.Suggest
            custphone1.AutoCompleteSource = AutoCompleteSource.ListItems
            cmbphone.AutoCompleteMode = AutoCompleteMode.Suggest
            cmbphone.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(deliveryName) FROM deliveryRegistration", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            ComboBox1.Items.Clear()
            empname.Items.Clear()

            For Each drow As DataRow In dtable.Rows
                ComboBox1.Items.Add(drow(0).ToString())
                empname.Items.Add(drow(0).ToString())

            Next
            empname.AutoCompleteMode = AutoCompleteMode.Suggest
            empname.AutoCompleteSource = AutoCompleteSource.ListItems
            ComboBox1.AutoCompleteMode = AutoCompleteMode.Suggest
            ComboBox1.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub ComboBox1211_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbcustname.SelectedIndexChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT MemberID,RTRIM(ContactNo),RTRIM(Address) from Member where Name=@d1"
            cmd.Parameters.AddWithValue("@d1", cmbcustname.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                lblMemberID.Text = rdr.GetValue(0)
                cmbphone.Text = rdr.GetValue(1)
                txtAddress2.Text = rdr.GetValue(2)
            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles custname1.SelectedIndexChanged, cmbcustname.SelectedIndexChanged
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "SELECT MemberID,RTRIM(ContactNo) from Member where Name=@d1"
        cmd.Parameters.AddWithValue("@d1", custname1.Text)
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            lblMemberID.Text = rdr.GetValue(0)
            custphone1.Text = rdr.GetValue(1)

        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Sub




    Private Sub ComboBox12452_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles cmbphone.SelectedIndexChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT MemberID,RTRIM(Name),rtrim(Address) from Member where ContactNo=@d1"
            cmd.Parameters.AddWithValue("@d1", cmbphone.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                lblMemberID.Text = rdr.GetValue(0)
                cmbcustname.Text = rdr.GetValue(1)
                txtAddress2.Text = rdr.GetValue(2)
            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles custphone1.SelectedIndexChanged, cmbphone.SelectedIndexChanged
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "SELECT MemberID,RTRIM(Name) from Member where ContactNo=@d1"
        cmd.Parameters.AddWithValue("@d1", custphone1.Text)
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            lblMemberID.Text = rdr.GetValue(0)
            custname1.Text = rdr.GetValue(1)

        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Sub
    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs)

    End Sub



    Private Sub Button12_Click(sender As Object, e As EventArgs)
        Me.Compute()
        Me.Calc1()
    End Sub

    Private Sub DataGridView3_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick

    End Sub

    Private Sub Button12_Click_1(sender As Object, e As EventArgs) Handles Button12.Click


        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                discount_item.resest()
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                discount_item.name1.Text = dataGridViewRow.Cells(0).Value.ToString()
                discount_item.price.Text = dataGridViewRow.Cells(1).Value.ToString()
                discount_item.qty.Text = dataGridViewRow.Cells(2).Value.ToString()

                discount_item.ShowDialog()
                Me.Compute()
                Me.Calc1()

            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            discount_item.resest()
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
            discount_item.name1.Text = dataGridViewRow.Cells(0).Value.ToString()
            discount_item.price.Text = dataGridViewRow.Cells(1).Value.ToString()
            discount_item.qty.Text = dataGridViewRow.Cells(2).Value.ToString()

            discount_item.ShowDialog()
            Me.Compute()
            Me.Calc1()

        End If








    End Sub

    Private Sub flpCategoriesTA_Paint(sender As Object, e As PaintEventArgs) Handles flpCategoriesTA.Paint

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged_2(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "SELECT Id from deliveryRegistration where deliveryName=@d1"
        cmd.Parameters.AddWithValue("@d1", ComboBox1.Text)
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            embid.Text = rdr.GetValue(0)

        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Try


            Dim flag2 As Boolean = Me.DataGridView3.Rows.Count = 0
            If flag2 Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                frmTablesList.State.Text = ""

                frmTablesList.FillAvailableTables()

                frmTablesList.ShowDialog()


                If lblTableNo.Text = "" Then
                    Exit Sub
                End If
                Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                Dim num As Integer = Me.DataGridView3.Rows.Count - 1
                For i As Integer = 0 To num
                    Dim text As String = Conversions.ToString(Me.DataGridView3.Rows(i).Cells(0).Value)
                    Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView3.Rows(i).Cells(2).Value))
                    Dim flag3 As Boolean = Not dictionary.ContainsKey(text)
                    If flag3 Then
                        dictionary.Add(text, num2)
                    Else
                        Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                        Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                        Dim text2 As String = text
                        Dim key As String = text2
                        dictionary2(text2) = dictionary3(key) + num2
                    End If
                Next

                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag6 As Boolean = ModClasses.rdr.Read()
                        If flag6 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                    Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                    sqlConnection2.Open()
                                    Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock where ProductID=@d1", sqlConnection2)
                                    sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                    Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                    Dim dataSet2 As DataSet = New DataSet()
                                    sqlDataAdapter2.Fill(dataSet2)
                                    Dim flag7 As Boolean = Me.DataGridView3.Rows.Count > 1
                                    Dim num6 As Integer
                                    If flag7 Then
                                        Dim num3 As Integer = Me.DataGridView3.RowCount - 2
                                        For j As Integer = 0 To num3
                                            Dim num4 As Integer = j + 1
                                            Dim num5 As Integer = Me.DataGridView3.RowCount - 1
                                            For k As Integer = num4 To num5
                                                Dim flag8 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView3.Rows(j).Cells(0).Value, Me.DataGridView3.Rows(k).Cells(0).Value, False)
                                                If flag8 Then
                                                    num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                End If
                                            Next
                                        Next
                                    Else
                                        num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                    End If
                                    Dim flag9 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                    If flag9 Then
                                        Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                        Dim flag10 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                        If flag10 Then
                                            MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                            Me.DataGridView3.ClearSelection()
                                            Me.Clear()
                                            Return
                                        End If
                                    End If
                                    sqlConnection2.Close()
                                Next
                            Finally
                                Dim enumerator3 As IEnumerator
                                If TypeOf enumerator3 Is IDisposable Then
                                    TryCast(enumerator3, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                Me.Settle1()

                Try
                    For Each obj4 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select Dish from Recipe where Dish=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag12 As Boolean = ModClasses.rdr.Read()
                        If flag12 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                            Me.dgw.Rows.Clear()
                            While ModClasses.rdr.Read()
                                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                            End While
                            ModClasses.con.Close()
                            Try
                                For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                    Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText5 As String = "Update Temp_Stock set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText5)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()
                                Next
                            Finally
                                Dim enumerator6 As IEnumerator
                                If TypeOf enumerator6 Is IDisposable Then
                                    TryCast(enumerator6, IDisposable).Dispose()
                                End If
                            End Try
                        End If
                    Next
                Finally
                    Dim enumerator5 As IEnumerator
                    If TypeOf enumerator5 Is IDisposable Then
                        TryCast(enumerator5, IDisposable).Dispose()
                    End If
                End Try
                Me.auto()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText6 As String = String.Concat(New String() {"insert into RestaurantPOS_OrderInfoKOT( Id,TicketNo, BillDate, GrandTotal,tableNo,Operator,GroupName,TicketNote) Values (", Me.txtTicketID.Text, ",'", Me.lblTicketNo.Text, "',@d2,", Me.lblBalance1.Text, ",@d1,@d3,@d4,@d5)"})
                ModClasses.cmd = New SqlCommand(cmdText6)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.lblUser.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d4", Me.cmbGroup.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText7 As String = String.Concat(New String() {"insert into TempRestaurantPOS_OrderInfoKOT( Id, TicketNo, BillDate, GrandTotal,tableNo,GroupName,Operator,TicketNote) Values (", Me.txtTicketID.Text, ",'", Me.lblTicketNo.Text, "',@d2,", Me.lblBalance1.Text, ",@d1,@d3,@d4,@d5)"})
                ModClasses.cmd = New SqlCommand(cmdText7)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", DateTime.Now)
                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbGroup.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d4", Me.lblUser.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtNotes.Text)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category,price ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
                ModClasses.cmd = New SqlCommand(cmdText8)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj6 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                        Dim flag13 As Boolean = Not dataGridViewRow6.IsNewRow
                        If flag13 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                            Dim flag14 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                            If flag14 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                            End If
                            Dim flag15 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                            If flag15 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(16).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(15).Value)))

                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator7 As IEnumerator
                    If TypeOf enumerator7 Is IDisposable Then
                        TryCast(enumerator7, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText9 As String = "insert into TempRestaurantPOS_OrderedProductKOT(TicketID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,T_Number,Category,price,time ) VALUES (" + Me.txtTicketID.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"
                ModClasses.cmd = New SqlCommand(cmdText9)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Prepare()
                Try
                    For Each obj7 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow7 As DataGridViewRow = CType(obj7, DataGridViewRow)
                        Dim flag16 As Boolean = Not dataGridViewRow7.IsNewRow
                        If flag16 Then
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(1).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(2).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(3).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(4).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(5).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(6).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(7).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(8).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(9).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(10).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(11).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(12).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d14", Me.lblTableNo.Text)
                            Dim flag17 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow7.Cells(15).Value, "", False)
                            If flag17 Then
                                ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                            Else
                                ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value))
                            End If
                            ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value)))
                            ModClasses.cmd.Parameters.AddWithValue("@d17", DateAndTime.Now.ToString)

                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.cmd.Parameters.Clear()
                        End If
                    Next
                Finally
                    Dim enumerator8 As IEnumerator
                    If TypeOf enumerator8 Is IDisposable Then
                        TryCast(enumerator8, IDisposable).Dispose()
                    End If
                End Try
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText10 As String = "Update R_Table set BkColor=@d2 where TableNo=@d1"
                ModClasses.cmd = New SqlCommand(cmdText10)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.lblTableNo.Text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", "-65536")
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                Dim st As String = "added the new restaurant pos record having ticket no. '" + Me.lblTicketNo.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                Me.btnSave.Enabled = False
                Me.PrintFunc1()
                Me.fillTableNo()
                Me.FillGroup()
                Me.Reset2()
                Me.Reset()

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub empname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles empname.SelectedIndexChanged
        con = New SqlConnection(cs)
        con.Open()
        cmd = con.CreateCommand()
        cmd.CommandText = "SELECT EmpId from EmployeeRegistration where EmployeeName=@d1"
        cmd.Parameters.AddWithValue("@d1", empname.Text)
        rdr = cmd.ExecuteReader()
        If rdr.Read() Then
            embid.Text = rdr.GetValue(0)

        End If
        If (rdr IsNot Nothing) Then
            rdr.Close()
        End If
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
    End Sub

    Private Sub TextBox14_TextChanged(sender As Object, e As EventArgs) Handles TextBox14.TextChanged
        Calc()
    End Sub

    Private Sub lvTable_SizeChanged(sender As Object, e As EventArgs) Handles lvTable.SizeChanged

    End Sub

    Private Sub lvTable_ImeModeChanged(sender As Object, e As EventArgs) Handles lvTable.ImeModeChanged

    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click


        If lblUserType.Text = "Super Admin" Then
            DeleteItem()
        Else

            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Super Admin" Then
                DeleteItem()


            End If

        End If
    End Sub

    Private Sub DeleteItem()
        Try

            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView2.SelectedRows(0)
            ModClasses.con.Open()
            Dim cmdText1 As String = "delete from TempRestaurantPOS_OrderedProductKOT where T_Number='" & dataGridViewRow.Cells(0).Value.ToString() & "' and Dish=N'" & dataGridViewRow.Cells(1).Value.ToString() & "' "
            ModClasses.cmd = New SqlCommand(cmdText1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()
            Reset1()
            Reset2()
            Reset3()

            MsgBox("Done", MsgBoxStyle.Information, "Done")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub


    Private Sub UpdateItem()
        Try

            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView2.SelectedRows(0)
            Dim total As Decimal = Val(dataGridViewRow.Cells(2).Value) * Val(dataGridViewRow.Cells(3).Value)
            ModClasses.con.Open()
            Dim cmdText1 As String = "update TempRestaurantPOS_OrderedProductKOT set Quantity = '" & dataGridViewRow.Cells(3).Value.ToString() & "' , TotalAmount='" & total & "', Amount='" & total & "' where T_Number='" & dataGridViewRow.Cells(0).Value.ToString() & "' and Dish=N'" & dataGridViewRow.Cells(1).Value.ToString() & "' "
            ModClasses.cmd = New SqlCommand(cmdText1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()
            ModClasses.con.Open()
            Dim cmdText2 As String = "update RestaurantPOS_OrderedProductKOT set Quantity = '" & dataGridViewRow.Cells(3).Value.ToString() & "' , TotalAmount='" & total & "', Amount='" & total & "' where TicketID='" & dataGridViewRow.Cells(18).Value.ToString() & "' and Dish=N'" & dataGridViewRow.Cells(1).Value.ToString() & "' "
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()
            Calc()
            ModClasses.con.Open()
            Dim cmdText22 As String = "update RestaurantPOS_OrderInfoKOT set  GrandTotal='" & Val(txtGrandTotal.Text) & "' where TicketNo='" & dataGridViewRow.Cells(18).Value.ToString() & "'  "
            ModClasses.cmd = New SqlCommand(cmdText22)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()
            ModClasses.con.Open()
            Dim cmdText3 As String = "update TempRestaurantPOS_OrderInfoKOT set  GrandTotal='" & Val(txtGrandTotal.Text) & "' where TicketNo='" & dataGridViewRow.Cells(18).Value.ToString() & "'  "
            ModClasses.cmd = New SqlCommand(cmdText3)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()

            ModClasses.con.Close()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub


    Function IntCheck(ByVal input As String) As Boolean
        Try
            Convert.ToInt32(input)
            Return True
        Catch ex As Exception
            Return False
        End Try

        Return 0
    End Function
    Private Sub DataGridView3_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellEndEdit
        Try
            Try
                Dim a7a As DataGridViewRow = Me.DataGridView3.SelectedRows(0)

                If Not a7a.Cells(16).Value = "سايب" Then
                    If Not IntCheck(Val(a7a.Cells(2).Value)) Then
                        MsgBox("لايمكن البيع بقيمة كسرية لهذا الصنف", MsgBoxStyle.Critical, "Error")
                        a7a.Cells(2).Value = OldQty.Text
                        Exit Sub
                    End If
                End If

                For Each obj As Object In Me.DataGridView3.SelectedRows

                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)


                    Me.FillData1()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)


                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) - 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = True
                    Else
                        Me.btnMinus1.Enabled = False
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)


            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)



            dataGridViewRow.Cells(4).Value = 0
            dataGridViewRow.Cells(5).Value = 0
            dataGridViewRow.Cells(18).Value = 0

        Next
        txtTADiscountPer.Text = "0.00"
        TextBox11.Text = "0.00"
        Calc1()
        Compute()
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Try

            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            Dim cmdText As String = "select DiscountPer,Used from Promocode where   promo=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtpromo.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then


                If rdr.GetValue(1) = "Yes" Then
                    MsgBox("هذا البروموكود مستخدم من قبل", MsgBoxStyle.Critical, "Error")
                ElseIf rdr.GetValue(1) = "No" Then
                    txtTADiscountPer.Text = rdr.GetValue(0)
                End If


                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If

            Else
                MsgBox("هذا البروموكود خاطئ", MsgBoxStyle.Critical, "Error")

                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            End If


        Catch ex As Exception
            MsgBox("انت غير متصل بالسيرفر الرئيسي", MsgBoxStyle.Critical, "Error")
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub DataGridView8_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs)

    End Sub



    Private Sub DataGridView6_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView6.CellDoubleClick
        payment.reset()
        Dim dataGridViewRow As DataGridViewRow = Me.DataGridView6.SelectedRows(0)
        payment.id.Text = dataGridViewRow.Cells(4).Value.ToString()
        payment.req.Text = dataGridViewRow.Cells(2).Value.ToString()

        payment.req_date.Value = dataGridViewRow.Cells(3).Value.ToString()

        payment.bill_id.Text = dataGridViewRow.Cells(5).Value.ToString()
        payment.cus_id.Text = dataGridViewRow.Cells(6).Value.ToString()
        payment.Name1.Text = dataGridViewRow.Cells(0).Value.ToString()
        payment.reming.Text = dataGridViewRow.Cells(7).Value.ToString()
        payment.remingc.Text = dataGridViewRow.Cells(8).Value.ToString()
        payment.ShowDialog()


        Try


            Try

                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("SELECT Member.Name, pay2.bill_id, pay2.payed_count, pay2.date, pay2.id ,pay2.bill_id,pay2.cus_id,pay2.Remaining_amount FROM pay2 INNER JOIN Member ON pay2.cus_id = Member.MemberID where Member.MemberID = '" & Label76.Text & "' and pay2.payed='No'", ModClasses.con)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                Me.DataGridView6.Rows.Clear()
                While ModClasses.rdr.Read()
                    Me.DataGridView6.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7)})
                End While
                DataGridView8.Visible = False
                DataGridView6.Visible = True

                Button10.Visible = True
            Catch ex As Exception
                ' MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try



    End Sub
    Sub dgv_styleRow()
        'For i As Integer = 0 To DataGridView3.RowCount - 1
        '    If i Mod 2 = 0 Then
        '        DataGridView3.Rows(i).DefaultCellStyle.BackColor = Color.White
        '    Else
        '        DataGridView3.Rows(i).DefaultCellStyle.BackColor = Color.Red
        '    End If
        'Next
    End Sub

    Private Sub Form1_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'NOTE: set form's KeyPreview property to True
        Select Case e.KeyCode
            Case Keys.F1
                txtItemsTA.Text = ""
                txtItemsTA.Focus()
                e.SuppressKeyPress = True
            Case Keys.F2
                Reset1()
                Reset2()
                e.SuppressKeyPress = True

            Case Keys.F3
                txtCash1.Focus()
                e.SuppressKeyPress = True
            Case Keys.F4
                Call btnSave2_Click(sender, e)
                e.SuppressKeyPress = True
            Case Keys.F5
                Call btnNotes1_Click(sender, e)
                e.SuppressKeyPress = True

            Case Keys.F6
                Call btnGetData2_Click(sender, e)
                e.SuppressKeyPress = True
            Case Keys.F7
                Call btnPrint2_Click(sender, e)
                e.SuppressKeyPress = True
            Case Keys.F8
                'Call Button13_Click(sender, e)
                'e.SuppressKeyPress = True
            Case Keys.F9
                Call Button15_Click(sender, e)
                e.SuppressKeyPress = True

            Case Keys.F10
                txtTADiscountPer.Focus()
                e.SuppressKeyPress = True
            Case Keys.F11
                TextBox11.Focus()
                e.SuppressKeyPress = True




            Case Keys.F12


                Call Button6_Click(sender, e)
                e.SuppressKeyPress = True
        End Select

    End Sub



    Private Sub MetroSetSwitch1_SwitchedChanged(sender As Object) Handles MetroSetSwitch1.SwitchedChanged
        Try
            If MetroSetSwitch1.Switched = True Then
                StyleManager1.Style = MetroSet_UI.Enums.Style.Light
                DataGridView9.BackgroundColor = Color.White
                DataGridView10.BackgroundColor = Color.White
                DataGridView3.BackgroundColor = Color.White
                DataGridView3.GridColor = Color.White
                DataGridView9.GridColor = Color.White
                DataGridView10.GridColor = Color.White
                DataGridView6.GridColor = Color.White
                DataGridView8.GridColor = Color.White
                DataGridView2.GridColor = Color.White
                DataGridView6.BackgroundColor = Color.White
                DataGridView8.BackgroundColor = Color.White
                DataGridView2.BackgroundColor = Color.White

                Label18.ForeColor = Color.White

                lvTable.BackColor = Color.White
            ElseIf MetroSetSwitch1.Switched = False Then
                StyleManager1.Style = MetroSet_UI.Enums.Style.Dark
                DataGridView9.BackgroundColor = Color.FromArgb(30, 30, 30)
                DataGridView10.BackgroundColor = Color.FromArgb(30, 30, 30)
                DataGridView3.BackgroundColor = Color.FromArgb(30, 30, 30)
                DataGridView3.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView9.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView10.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView6.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView8.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView2.GridColor = Color.FromArgb(30, 30, 30)
                DataGridView6.BackgroundColor = Color.FromArgb(30, 30, 30)
                DataGridView8.BackgroundColor = Color.FromArgb(30, 30, 30)
                DataGridView2.BackgroundColor = Color.FromArgb(30, 30, 30)
                lvTable.BackColor = Color.FromArgb(30, 30, 30)

                Label18.ForeColor = Color.Black
            End If

        Catch ex As Exception

        End Try


    End Sub

    Private Sub MetroSetControlBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub flpTA_Paint(sender As Object, e As PaintEventArgs) Handles flpTA.Paint

    End Sub

    Private Sub Panel9_Paint(sender As Object, e As PaintEventArgs) Handles Panel9.Paint

    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged

    End Sub

    Private Sub Guna2GradientButton1_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton1.Click
        Try
            If frmLogin.UserType.Text = "Cashier" Then
                dis.Enabled = False
                disres.Enabled = False

            End If
        Catch ex As Exception

        End Try
        ' The following expression was wrapped in a checked-statement
        Try


            Dim flag As Boolean = Me.DataGridView3.Rows.Count = 0
            If flag Then
                MessageBox.Show("sorry no item added to datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim flag2 As Boolean = Operators.CompareString(Me.cmbcustname.Text, "", False) = 0
                If flag2 Then
                    MessageBox.Show("Please enter customer name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbcustname.Focus()
                Else


                    Dim flag2222 As Boolean = Operators.CompareString(Me.ComboBox1.Text, "", False) = 0
                    If flag2222 Then
                        MessageBox.Show("اختار الدليفري اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.ComboBox1.Focus()
                        Exit Sub
                    End If
                    Dim flag3 As Boolean = Operators.CompareString(Me.txtAddress2.Text, "", False) = 0
                    If flag3 Then
                            MessageBox.Show("ادخل عنوان العميل", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtAddress.Focus()
                        Exit Sub
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.cmbphone.Text, "", False) = 0
                        If flag4 Then
                                MessageBox.Show("ادخل رقم هاتف العميل", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.cmbphone.Focus()
                            Exit Sub
                        Else
                            Dim flag5 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "", False) = 0
                            If flag5 Then
                                MessageBox.Show("Please select payment mode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.lblPaymentMode1.Focus()
                            Else

                                Dim flag7 As Boolean = Operators.CompareString(Me.txtDeliveryCharges.Text, "", False) = 0
                                If flag7 Then
                                    MessageBox.Show("Please enter delivery charges", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Me.txtDeliveryCharges.Focus()
                                Else

                                    Dim flag8 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "RPOS Card", False) = 0
                                    If flag8 Then
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText As String = "select ISNULL(sum(Credit)-Sum(Debit),0) from MemberLedger,Member where Member.MemberID=MemberLedger.MemberID and Member.MemberID=@d1"
                                        ModClasses.cmd = New SqlCommand(cmdText)
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.lblMemberID.Text))
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                        Dim flag9 As Boolean = ModClasses.rdr.Read()
                                        If flag9 Then
                                            Me.a = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
                                        Else
                                            Me.a = 0D
                                        End If
                                        ModClasses.con.Close()
                                        Dim flag10 As Boolean = Convert.ToDouble(Me.a) < Conversion.Val(Me.txtGrandTotal1.Text)
                                        If flag10 Then
                                            MessageBox.Show("Insufficient fund available in member's account...try other payment mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                            Return
                                        End If
                                    End If
                                    Dim dictionary As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
                                    Dim num As Integer = Me.DataGridView3.Rows.Count - 1
                                    For i As Integer = 0 To num
                                        Dim text As String = Conversions.ToString(Me.DataGridView3.Rows(i).Cells(0).Value)
                                        Dim num2 As Integer = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Me.DataGridView3.Rows(i).Cells(2).Value))
                                        Dim flag11 As Boolean = Not dictionary.ContainsKey(text)
                                        If flag11 Then
                                            dictionary.Add(text, num2)
                                        Else
                                            Dim dictionary2 As Dictionary(Of String, Integer) = dictionary
                                            Dim dictionary3 As Dictionary(Of String, Integer) = dictionary2
                                            Dim text2 As String = text
                                            Dim key As String = text2
                                            dictionary2(text2) = dictionary3(key) + num2
                                        End If
                                    Next
                                    Try
                                        For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText2 As String = "select Dish from Recipe where Dish=@d1"
                                            ModClasses.cmd = New SqlCommand(cmdText2)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                            Dim flag14 As Boolean = ModClasses.rdr.Read()
                                            If flag14 Then
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                                Me.dgw.Rows.Clear()
                                                While ModClasses.rdr.Read()
                                                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                                End While
                                                ModClasses.con.Close()
                                                Try
                                                    For Each obj2 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                                                        Dim sqlConnection2 As SqlConnection = New SqlConnection(ConnectionString.cs)
                                                        sqlConnection2.Open()
                                                        Dim sqlCommand2 As SqlCommand = New SqlCommand("SELECT Qty from Temp_Stock where ProductID=@d1", sqlConnection2)
                                                        sqlCommand2.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(0).Value)))
                                                        Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter(sqlCommand2)
                                                        Dim dataSet2 As DataSet = New DataSet()
                                                        sqlDataAdapter2.Fill(dataSet2)
                                                        Dim flag15 As Boolean = Me.DataGridView3.Rows.Count > 1
                                                        Dim num6 As Integer
                                                        If flag15 Then
                                                            Dim num3 As Integer = Me.DataGridView3.RowCount - 2
                                                            For j As Integer = 0 To num3
                                                                Dim num4 As Integer = j + 1
                                                                Dim num5 As Integer = Me.DataGridView3.RowCount - 1
                                                                For k As Integer = num4 To num5
                                                                    Dim flag16 As Boolean = Operators.ConditionalCompareObjectEqual(Me.DataGridView3.Rows(j).Cells(0).Value, Me.DataGridView3.Rows(k).Cells(0).Value, False)
                                                                    If flag16 Then
                                                                        num6 = Conversions.ToInteger(Operators.AddObject(num6, dataGridViewRow.Cells(2).Value))
                                                                    End If
                                                                Next
                                                            Next
                                                        Else
                                                            num6 = Conversions.ToInteger(dataGridViewRow.Cells(2).Value)
                                                        End If
                                                        Dim flag17 As Boolean = dataSet2.Tables(0).Rows.Count > 0
                                                        If flag17 Then
                                                            Dim num7 As Decimal = Conversions.ToDecimal(dataSet2.Tables(0).Rows(0)("Qty"))
                                                            Dim flag18 As Boolean = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(1).Value)) * Conversion.Val(num6) > Conversion.Val(num7)
                                                            If flag18 Then
                                                                MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Raw Materials are not available to prepare recipe in the kitchen/section for added quantities of item name '", dataGridViewRow.Cells(0).Value), "' in the grid")), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                                                Me.DataGridView3.ClearSelection()
                                                                Me.Clear()
                                                                Return
                                                            End If
                                                        End If
                                                        sqlConnection2.Close()
                                                    Next
                                                Finally
                                                    Dim enumerator3 As IEnumerator
                                                    If TypeOf enumerator3 Is IDisposable Then
                                                        TryCast(enumerator3, IDisposable).Dispose()
                                                    End If
                                                End Try
                                            End If
                                        Next
                                    Finally
                                        Dim enumerator2 As IEnumerator
                                        If TypeOf enumerator2 Is IDisposable Then
                                            TryCast(enumerator2, IDisposable).Dispose()
                                        End If
                                    End Try
                                    Me.Settle1()


                                    Try
                                        For Each obj4 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                            Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText5 As String = "select Dish from Recipe where Dish=@d1"
                                            ModClasses.cmd = New SqlCommand(cmdText5)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                            Dim flag19 As Boolean = ModClasses.rdr.Read()
                                            If flag19 Then
                                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                ModClasses.con.Open()
                                                ModClasses.cmd = New SqlCommand("select ProductID,Quantity from Recipe,Recipe_Join where Recipe.R_ID=Recipe_Join.RecipeID and Dish=@d1 order by ProductID", ModClasses.con)
                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(0).Value))
                                                ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
                                                Me.dgw.Rows.Clear()
                                                While ModClasses.rdr.Read()
                                                    Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1)})
                                                End While
                                                ModClasses.con.Close()
                                                Try
                                                    For Each obj5 As Object In CType(Me.dgw.Rows, IEnumerable)
                                                        Dim dataGridViewRow5 As DataGridViewRow = CType(obj5, DataGridViewRow)
                                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                                        ModClasses.con.Open()
                                                        Dim cmdText6 As String = "Update Temp_Stock set Qty=Qty - " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(1).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value))) + " where ProductID=@d1"
                                                        ModClasses.cmd = New SqlCommand(cmdText6)
                                                        ModClasses.cmd.Connection = ModClasses.con
                                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow5.Cells(0).Value)))
                                                        ModClasses.cmd.ExecuteReader()
                                                        ModClasses.con.Close()
                                                    Next
                                                Finally
                                                    Dim enumerator6 As IEnumerator
                                                    If TypeOf enumerator6 Is IDisposable Then
                                                        TryCast(enumerator6, IDisposable).Dispose()
                                                    End If
                                                End Try
                                            End If
                                        Next
                                    Finally
                                        Dim enumerator5 As IEnumerator
                                        If TypeOf enumerator5 Is IDisposable Then
                                            TryCast(enumerator5, IDisposable).Dispose()
                                        End If
                                    End Try




                                    Me.auto3()

                                    Try





                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim ctX As String = "select MemberID from Member where Name=@d1"
                                        cmd = New SqlCommand(ctX)
                                        cmd.Connection = con
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(cmbcustname.Text))
                                        rdr = cmd.ExecuteReader()
                                        If (rdr.Read()) Then
                                            lblMemberID = rdr.GetValue(0)

                                        Else
                                            con2 = New SqlConnection(cs)

                                            Dim cb3 As String = "insert into Member(MemberID,Name, contactNo,Address,RegistrationDate, Active) Values (@d6,@d1,@d2,@d3,@d4,@d5)"
                                            cmd2 = New SqlCommand(cb3)
                                            cmd2.Connection = con2
                                            cmd2.Parameters.AddWithValue("@d1", cmbcustname.Text)
                                            cmd2.Parameters.AddWithValue("@d2", Me.cmbphone.Text)
                                            cmd2.Parameters.AddWithValue("@d3", Me.txtAddress2.Text)
                                            cmd2.Parameters.AddWithValue("@d4", DateAndTime.Now)
                                            cmd2.Parameters.AddWithValue("@d5", "Yes")
                                            cmd2.Parameters.AddWithValue("@d6", Val(GenerateMemberID()))
                                            lblMemberID.Text = Val(GenerateMemberID())
                                            con2.Open()
                                            cmd2.ExecuteReader()
                                            con2.Close()

                                        End If

                                    Catch ex As Exception

                                    End Try


                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText7 As String = String.Concat(New String() {"insert into RestaurantPOS_BillingInfoHD( Id,BillNo, BillDate,SubTotal,HomeDeliveryCharges, GrandTotal,Operator,CustomerName,Address,ContactNo,PaymentMode,day_num,PayCount,HDDiscountPer,Paydate,Member_ID,approved,payed,Employee_ID) Values (" + Me.txtBillID2.Text + "," + Me.lblBillNo2.Text + ",@d1," + Me.txtSubTotal.Text + "," + Me.txtDeliveryCharges.Text + "," + Me.txtGrandTotal1.Text + ",@d2,@d3,@d4,@d5,@d6," + Me.TextBox3.Text + ",@d7," + Me.txtHDDiscountPer.Text + ",@d8,@d9,@d10,@d11,@d12)"})
                                    ModClasses.cmd = New SqlCommand(cmdText7)
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", DateTime.Now)
                                    ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblUser.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.cmbcustname.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtAddress2.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.cmbphone.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d6", Me.lblPaymentMode1.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d7", Me.TextBox2.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d8", DateTimePicker1.Value.ToString("dd/MM/yyyy"))
                                    Dim flag21 As Boolean = Operators.CompareString(Me.lblMemberID.Text, "", False) = 0
                                    If flag21 Then
                                        ModClasses.cmd.Parameters.AddWithValue("@d9", "")
                                    Else
                                        ModClasses.cmd.Parameters.AddWithValue("@d9", Me.lblMemberID.Text)
                                    End If
                                    ModClasses.cmd.Parameters.AddWithValue("@d10", "Yes")
                                    ModClasses.cmd.Parameters.AddWithValue("@d11", TextBox8.Text)
                                    ModClasses.cmd.Parameters.AddWithValue("@d12", embid.Text)

                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.ExecuteReader()
                                    ModClasses.con.Close()

                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim a7a As Integer
                                    Dim sql As String = ("SELECT MAX(OP_ID) from RestaurantPOS_OrderedProductBillHD")
                                    cmd = New SqlCommand(sql)
                                    cmd.Connection = con
                                    If (IsDBNull(cmd.ExecuteScalar)) Then
                                        num = 1
                                        a7a = num.ToString
                                    Else
                                        num = cmd.ExecuteScalar + 1
                                        a7a = num.ToString

                                    End If
                                    cmd.Dispose()
                                    con.Close()
                                    con.Dispose()
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText8 As String = "insert into RestaurantPOS_OrderedProductBillHD(BillID,Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,Notes,Category) VALUES (" + Me.txtBillID2.Text + ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15)"
                                    ModClasses.cmd = New SqlCommand(cmdText8)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Prepare()
                                    Try
                                        For Each obj6 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                                            Dim dataGridViewRow6 As DataGridViewRow = CType(obj6, DataGridViewRow)
                                            Dim flag22 As Boolean = Not dataGridViewRow6.IsNewRow
                                            If flag22 Then

                                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(0).Value))
                                                ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(1).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(2).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(3).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(4).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(5).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(6).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(7).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(8).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(9).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(10).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(11).Value)))
                                                ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(12).Value)))
                                                Dim flag23 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(13).Value, "", False)
                                                If flag23 Then
                                                    ModClasses.cmd.Parameters.AddWithValue("@d14", "")
                                                Else
                                                    ModClasses.cmd.Parameters.AddWithValue("@d14", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(13).Value))
                                                End If
                                                Dim flag24 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells(15).Value, "", False)
                                                If flag24 Then
                                                    ModClasses.cmd.Parameters.AddWithValue("@d15", "")
                                                Else
                                                    ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow6.Cells(16).Value))
                                                End If
                                                ModClasses.cmd.ExecuteNonQuery()
                                                ModClasses.cmd.Parameters.Clear()
                                            End If
                                        Next
                                    Finally
                                        Dim enumerator7 As IEnumerator
                                        If TypeOf enumerator7 Is IDisposable Then
                                            TryCast(enumerator7, IDisposable).Dispose()
                                        End If
                                    End Try
                                    ModClasses.con.Close()









                                    Dim st As String = "added the new restaurant pos(home delivery) record having bill no. '" + Me.lblBillNo2.Text + "'"
                                    ModFunc.LogFunc(Me.lblUser.Text, st)
                                    ModClasses.con.Close()
                                    Me.GetTransID()
                                    Dim flag25 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "كاش", False) = 0
                                    If flag25 Then
                                        ModFunc.LedgerSave(DateTime.Today, "Cash Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text)), "")
                                    Else
                                        Dim flag26 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "Credit Card", False) = 0 Or Operators.CompareString(Me.lblPaymentMode1.Text, "Debit Card", False) = 0
                                        If flag26 Then
                                            ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text)), "")
                                        Else
                                            Dim flag27 As Boolean = Operators.CompareString(Me.lblPaymentMode1.Text, "RPOS Card", False) = 0
                                            If flag27 Then
                                                ModFunc.LedgerSave(DateTime.Today, "Bank Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text)), "")
                                                ' ModFunc.MemberLedgerSave(DateTime.Today, CInt(Math.Round(Conversion.Val(Me.txtTransID.Text))), Me.lblBillNo2.Text, "Paid for home delivery bill", New Decimal(Conversion.Val(Me.txtGrandTotal1.Text)), 0D, CInt(Math.Round(Conversion.Val(Me.lblMemberID.Text))))
                                            Else
                                                ModFunc.LedgerSave(DateTime.Today, "Wallet Account", Me.lblBillNo2.Text, "Restaurant POS(Home Delivery)", 0D, New Decimal(Conversion.Val(Me.txtGrandTotal1.Text)), "")
                                            End If
                                        End If
                                    End If
                                    Me.btnSave3.Enabled = False
                                    Print3Func1()
                                    Print3Func2()
                                    Dim flag28 As Boolean = ModFunc.CheckForInternetConnection()
                                    If flag28 Then
                                        Me.Cursor = Cursors.WaitCursor
                                        Me.Timer2.Enabled = True
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText9 As String = "select RTRIM(APIURL) from SMSSetting where IsDefault='Yes' and IsEnabled='Yes'"
                                        ModClasses.cmd = New SqlCommand(cmdText9)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                        Dim flag29 As Boolean = ModClasses.rdr.Read()
                                        If flag29 Then
                                            Dim st2 As String = Conversions.ToString(ModClasses.rdr.GetValue(0))
                                            Dim text4 As String = Me.lblBillNo2.Text
                                            text4 = text4.Remove(0, 1)
                                            Dim st3 As String = "Hello, " + Me.cmbcustname.Text + " you have successfully placed your order having bill no. " + text4 + vbCrLf & "Thank you for choosing us"
                                            ModFunc.SMSFunc(Me.cmbphone.Text.Trim(), st3, st2)
                                            Dim flag30 As Boolean = ModClasses.rdr IsNot Nothing
                                            If flag30 Then
                                                ModClasses.rdr.Close()
                                            End If
                                        End If
                                    End If
                                    Reset1()
                                    Reset2()
                                    Me.Reset3()

                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub btnSelection_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub ContextMenuStrip2_Opening(sender As Object, e As CancelEventArgs) Handles ContextMenuStrip2.Opening

    End Sub

    Private Sub ContextMenuStrip3_Opening(sender As Object, e As CancelEventArgs) Handles ContextMenuStrip3.Opening

    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click

    End Sub
    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub

    Private Sub Guna2GradientButton2_Click(sender As Object, e As EventArgs) Handles btnSwitch.Click
        Try
            Dim num As Integer = Me.lvTable.CheckedItems.Count - 1
            Dim text As String = ""
            Dim text2 As String = ""

            For i As Integer = 0 To num
                Label70.Text = Me.lvTable.CheckedItems(i).Text
                text2 += String.Format("'{0}',", Me.lvTable.CheckedItems(i).SubItems(1).Text)
            Next

            If Label70.Text = "" Then
                Exit Sub
            End If
            Try
                Dim flag As Boolean = MessageBox.Show("هل متاكد من تغير الطاولة", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
                If flag Then


                    frmTablesList.State.Text = "ChangeTbl"
                    frmTablesList.FillAvailableTables()

                    frmTablesList.ShowDialog()



                    If NewTable = "" Then
                        Exit Sub

                    End If
                    Me.SwitchTable()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Guna2GradientButton2_Click_1(sender As Object, e As EventArgs) Handles Guna2GradientButton2.Click

        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    txtKOTDiscPer.Text = Val(10)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                txtKOTDiscPer.Text = Val(10)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If
    End Sub

    Private Sub Guna2GradientButton3_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton3.Click

        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    txtKOTDiscPer.Text = Val(15)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                txtKOTDiscPer.Text = Val(15)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If
    End Sub

    Private Sub Guna2GradientButton4_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton4.Click

        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    txtKOTDiscPer.Text = Val(25)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                txtKOTDiscPer.Text = Val(25)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If
    End Sub

    Private Sub Guna2GradientButton5_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton5.Click

        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                Try
                    txtKOTDiscPer.Text = Val(0)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

            Try
                txtKOTDiscPer.Text = Val(0)
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

        End If
    End Sub

    Private Sub Guna2GradientButton6_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton6.Click
        Me.txtCash.[ReadOnly] = False
        Me.lblPaymentMode.Text = Me.btnCreditCard.Text
        Me.txtCash.Text = Me.txtGrandTotal.Text
        Me.txtChange.Text = "0.00"
    End Sub

    Private Sub DataGridView2_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellEndEdit
        Try



            If frmLogin.UserType.Text = "Cashier" Then
                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                    Try
                        Dim dataGridViewRow As DataGridViewRow = Me.DataGridView2.SelectedRows(0)
                        dataGridViewRow.Cells(4).Value = Val(dataGridViewRow.Cells(2).Value) * Val(dataGridViewRow.Cells(3).Value)
                        Calc()
                        UpdateItem()
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End Try
                End If


            ElseIf Home.lblUserType.Text = "Admin" Or Home.lblUserType.Text = "Super Admin" Then

                Try
                    Dim dataGridViewRow As DataGridViewRow = Me.DataGridView2.SelectedRows(0)
                    dataGridViewRow.Cells(4).Value = Val(dataGridViewRow.Cells(2).Value) * Val(dataGridViewRow.Cells(3).Value)

                    Calc()
                    UpdateItem()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try

            End If



        Catch ex As Exception

        End Try
    End Sub
End Class


