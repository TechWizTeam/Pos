Imports System
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmBackOffice

    Public Declare Ansi Function Wow64DisableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean

    ' Token: 0x06002848 RID: 10312
    Public Declare Ansi Function Wow64EnableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean

    ' Token: 0x06002849 RID: 10313 RVA: 0x001B3538 File Offset: 0x001B1738
    Private Sub btnCategories_Click(sender As Object, e As EventArgs) Handles btnCategories.Click
        frmCategory.lblUser.Text = Me.lblUser.Text
        frmCategory.Reset()
        frmCategory.ShowDialog()
    End Sub

    ' Token: 0x0600284A RID: 10314 RVA: 0x001B3588 File Offset: 0x001B1788
    Private Sub btnItems_Click(sender As Object, e As EventArgs) Handles btnItems.Click

        frmMenuItem.lblUser.Text = Me.lblUser.Text
        frmMenuItem.Reset()
        frmMenuItem.Getdata()
        frmMenuItem.fillCombo()
        ' frmMenuItem.fillUnit()
        ' frmMenuItem.fillWarehouse()

        frmMenuItem.ShowDialog()
    End Sub

    ' Token: 0x0600284B RID: 10315 RVA: 0x001B35D8 File Offset: 0x001B17D8
    Private Sub btnTables_Click(sender As Object, e As EventArgs) Handles btnTables.Click
        frmTable.lblUser.Text = Me.lblUser.Text
        frmTable.Reset()
        frmTable.ShowDialog()
    End Sub

    ' Token: 0x0600284C RID: 10316 RVA: 0x001B3628 File Offset: 0x001B1828
    Private Sub btnRegistration_Click(sender As Object, e As EventArgs) Handles btnRegistration.Click
        frmRegistration.lblUser.Text = Me.lblUser.Text
        frmRegistration.Reset()
        frmRegistration.ShowDialog()
    End Sub

    ' Token: 0x0600284D RID: 10317 RVA: 0x001B3678 File Offset: 0x001B1878
    Private Sub btnLogs_Click(sender As Object, e As EventArgs) Handles btnLogs.Click
        frmLogs.Reset()
        frmLogs.lblUser.Text = Me.lblUser.Text
        frmLogs.ShowDialog()
    End Sub

    ' Token: 0x0600284E RID: 10318 RVA: 0x001B36C8 File Offset: 0x001B18C8
    Private Sub btnRestaurantInfo_Click(sender As Object, e As EventArgs) Handles btnRestaurantInfo.Click
        frmRestaurantMaster.lblUser.Text = Me.lblUser.Text
        frmRestaurantMaster.Reset()
        frmRestaurantMaster.ShowDialog()
    End Sub

    ' Token: 0x0600284F RID: 10319 RVA: 0x001384C5 File Offset: 0x001366C5
    Private Sub btnPOSReport_Click(sender As Object, e As EventArgs) Handles btnPOSReport.Click
        frmRPOSReport.Reset()
        frmRPOSReport.ShowDialog()
    End Sub

    ' Token: 0x06002850 RID: 10320 RVA: 0x001B3716 File Offset: 0x001B1916
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub

    ' Token: 0x06002851 RID: 10321 RVA: 0x001B3734 File Offset: 0x001B1934
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.lblDateTime.Text = DateAndTime.Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")
    End Sub

    ' Token: 0x06002852 RID: 10322 RVA: 0x001B3760 File Offset: 0x001B1960
    Private Sub Cancel_Click(sender As Object, e As EventArgs)
        frmCustomDialog17.lblUser.Text = Me.lblUser.Text
        frmCustomDialog17.ShowDialog()
    End Sub

    ' Token: 0x06002853 RID: 10323 RVA: 0x001380BA File Offset: 0x001362BA
    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        MyBase.WindowState = FormWindowState.Minimized
    End Sub

    ' Token: 0x06002854 RID: 10324 RVA: 0x001B3794 File Offset: 0x001B1994
    Private Sub btnProduct_Click(sender As Object, e As EventArgs) Handles btnProduct.Click
        frmProduct.lblUser.Text = Me.lblUser.Text
        frmProduct.Reset()
        frmProduct.ShowDialog()
    End Sub

    ' Token: 0x06002855 RID: 10325 RVA: 0x001B37E4 File Offset: 0x001B19E4
    Private Sub btnSupplier_Click(sender As Object, e As EventArgs) Handles btnSupplier.Click
        frmSupplier.lblUser.Text = Me.lblUser.Text
        frmSupplier.Reset()
        frmSupplier.ShowDialog()
    End Sub

    ' Token: 0x06002856 RID: 10326 RVA: 0x001B3834 File Offset: 0x001B1A34
    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        frmPurchase.lblUser.Text = Me.lblUser.Text
        frmPurchase.Reset()
        frmPurchase.ShowDialog()
    End Sub

    ' Token: 0x06002857 RID: 10327 RVA: 0x001B3884 File Offset: 0x001B1A84
    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        frmPayment.lblUser.Text = Me.lblUser.Text
        frmPayment.Reset()
        frmPayment.ShowDialog()
    End Sub

    ' Token: 0x06002858 RID: 10328 RVA: 0x001B38D4 File Offset: 0x001B1AD4
    Private Sub btnExpenseType_Click(sender As Object, e As EventArgs) Handles btnExpenseType.Click
        frmExpenseType.lblUser.Text = Me.lblUser.Text
        frmExpenseType.Reset()
        frmExpenseType.ShowDialog()
    End Sub

    ' Token: 0x06002859 RID: 10329 RVA: 0x001B3924 File Offset: 0x001B1B24
    Private Sub btnExpense_Click(sender As Object, e As EventArgs) Handles btnExpense.Click
        frmExpense.lblUser.Text = Me.lblUser.Text
        frmExpense.Reset()
        frmExpense.ShowDialog()
    End Sub

    ' Token: 0x0600285A RID: 10330 RVA: 0x001B3974 File Offset: 0x001B1B74
    Private Sub BtnVoucher_Click(sender As Object, e As EventArgs)
        frmVoucher.lblUser.Text = Me.lblUser.Text
        frmVoucher.Reset()
        frmVoucher.ShowDialog()
    End Sub

    ' Token: 0x0600285B RID: 10331 RVA: 0x001B39C2 File Offset: 0x001B1BC2
    Private Sub btnAccountingReports_Click(sender As Object, e As EventArgs) Handles btnAccountingReports.Click
        frmAccountingReport.Reset()
        frmAccountingReport.ShowDialog()
    End Sub

    ' Token: 0x0600285C RID: 10332 RVA: 0x001B39E8 File Offset: 0x001B1BE8
    Private Sub btnKitchen_Click(sender As Object, e As EventArgs) 
        frmKitchen_Section.lblUser.Text = Me.lblUser.Text
        frmKitchen_Section.Reset()
        frmKitchen_Section.ShowDialog()
    End Sub

    ' Token: 0x0600285D RID: 10333 RVA: 0x001B3A36 File Offset: 0x001B1C36
    Private Sub btnDeliveryPerson_Click(sender As Object, e As EventArgs)
        frmHomeDelivery.lblUser.Text = Me.lblUser.Text
        frmHomeDelivery.ShowDialog()
    End Sub

    ' Token: 0x0600285E RID: 10334 RVA: 0x001B3A6C File Offset: 0x001B1C6C
    Private Sub btnNotes_Click(sender As Object, e As EventArgs) Handles btnNotes.Click
        frmNotesMaster.lblUser.Text = Me.lblUser.Text
        frmNotesMaster.Reset()
        frmNotesMaster.ShowDialog()
    End Sub

    ' Token: 0x0600285F RID: 10335 RVA: 0x001B3ABA File Offset: 0x001B1CBA
    Private Sub btnOtherCharges_Click(sender As Object, e As EventArgs)
        frmSettings.lblUser.Text = Me.lblUser.Text
        frmSettings.ShowDialog()
    End Sub

    ' Token: 0x06002860 RID: 10336 RVA: 0x001B3AF0 File Offset: 0x001B1CF0
    Private Sub btnCurrency_Click(sender As Object, e As EventArgs) Handles btnCurrency.Click, chatbtn.Click
        frmCurrency.Getdata()
        frmCurrency.ShowDialog()



    End Sub

    ' Token: 0x06002861 RID: 10337 RVA: 0x001B3B40 File Offset: 0x001B1D40
    Private Sub btnWarehouseType_Click(sender As Object, e As EventArgs) Handles btnWarehouseType.Click
        frmWarehouseType.lblUser.Text = Me.lblUser.Text
        frmWarehouseType.Reset()
        frmWarehouseType.ShowDialog()
    End Sub

    ' Token: 0x06002862 RID: 10338 RVA: 0x001B3B90 File Offset: 0x001B1D90
    Private Sub btnWarehouse_Click(sender As Object, e As EventArgs) Handles btnWarehouse.Click
        frmWarehouse.lblUser.Text = Me.lblUser.Text
        frmWarehouse.Reset()
        frmWarehouse.ShowDialog()
    End Sub

    ' Token: 0x06002863 RID: 10339 RVA: 0x001B3BE0 File Offset: 0x001B1DE0
    Private Sub btnStockTransfer_Issue_Click(sender As Object, e As EventArgs) Handles btnStockTransfer_Issue.Click
        frmStockTransfer.lblUser.Text = Me.lblUser.Text
        frmStockTransfer.Reset()
        frmStockTransfer.ShowDialog()
    End Sub

    ' Token: 0x06002864 RID: 10340 RVA: 0x001B3C30 File Offset: 0x001B1E30
    Private Sub btnKeyboard_Click(sender As Object, e As EventArgs) Handles btnKeyboard.Click
        Dim is64BitOperatingSystem As Boolean = Environment.Is64BitOperatingSystem
        If is64BitOperatingSystem Then
            Dim num As Long
            Dim flag As Boolean = frmBackOffice.Wow64DisableWow64FsRedirection(num)
            If flag Then
                Process.Start("osk.exe")
                frmBackOffice.Wow64EnableWow64FsRedirection(num)
            End If
        Else
            Process.Start("osk.exe")
        End If
    End Sub

    ' Token: 0x06002865 RID: 10341 RVA: 0x001B3C78 File Offset: 0x001B1E78
    Private Sub btnRecipe_Click(sender As Object, e As EventArgs) 
        frmRecipe.lblUser.Text = Me.lblUser.Text
        frmRecipe.Reset()
        frmRecipe.ShowDialog()
    End Sub

    ' Token: 0x06002866 RID: 10342 RVA: 0x001B3CC6 File Offset: 0x001B1EC6
    Private Sub btnWorkPeriod_Click(sender As Object, e As EventArgs) Handles btnWorkPeriod.Click
        frmWorkPeriod_Del.lblUser.Text = Me.lblUser.Text
        frmWorkPeriod_Del.ShowDialog()
    End Sub

    ' Token: 0x06002867 RID: 10343 RVA: 0x001B3CFC File Offset: 0x001B1EFC
    Private Sub btnItemStock_Click(sender As Object, e As EventArgs) Handles btnItemStock.Click
        frmStock_Store.lblUser.Text = Me.lblUser.Text
        frmStock_Store.Reset()
        frmStock_Store.ShowDialog()
    End Sub

    ' Token: 0x06002868 RID: 10344 RVA: 0x001AD068 File Offset: 0x001AB268
    Private Sub btnAbout_Click(sender As Object, e As EventArgs)
        'frmAbout.ShowDialog()
    End Sub

    ' Token: 0x06002869 RID: 10345 RVA: 0x0013854D File Offset: 0x0013674D
    Private Sub btnWorkPeriodReport_Click(sender As Object, e As EventArgs) Handles btnWorkPeriodReport.Click
        frmWorkPeriodReport.Reset()
        frmWorkPeriodReport.ShowDialog()
    End Sub

    ' Token: 0x0600286A RID: 10346 RVA: 0x001B3D4A File Offset: 0x001B1F4A
    Private Sub btnDatabase_Click(sender As Object, e As EventArgs) Handles btnDatabase.Click
        frmDatabase.lblUser.Text = Me.lblUser.Text
        frmDatabase.ShowDialog()
    End Sub

    ' Token: 0x0600286B RID: 10347 RVA: 0x001B3D80 File Offset: 0x001B1F80
    Private Sub btnWallet_Click(sender As Object, e As EventArgs) Handles btnWallet.Click
        frmWalletType.lblUser.Text = Me.lblUser.Text
        frmWalletType.Reset()
        frmWalletType.ShowDialog()
    End Sub

    ' Token: 0x0600286C RID: 10348 RVA: 0x001B3DCE File Offset: 0x001B1FCE
    Private Sub btnLoyaltyCard_Click(sender As Object, e As EventArgs) Handles btnLoyaltyCard.Click
        frmRPOSCard.lblUser.Text = Me.lblUser.Text
        frmRPOSCard.ShowDialog()
    End Sub

    ' Token: 0x0600286D RID: 10349 RVA: 0x001B3E01 File Offset: 0x001B2001
    Private Sub btnSendSMS_Click(sender As Object, e As EventArgs) Handles btnSendSMS.Click
        frmSendBroadcastSMS.Reset()
        frmSendBroadcastSMS.ShowDialog()
    End Sub

    ' Token: 0x0600286E RID: 10350 RVA: 0x001B3E24 File Offset: 0x001B2024
    Private Sub btnPizza_Click(sender As Object, e As EventArgs)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT * from Category where CategoryName= N'Pizza'"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then
                frmCustomDialog19.ShowDialog()
            Else
                ModClasses.con.Close()
                frmPizza.lblUser.Text = Me.lblUser.Text
                frmPizza.ShowDialog()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        frmSettings.ShowDialog()
    End Sub

    Private Sub btnHomeDelivery_Click(sender As Object, e As EventArgs) Handles btnHomeDelivery.Click
        frmEmployeeRegistration.Reset()
        frmEmployeeRegistration.ShowDialog()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        frmCustomDialog8.ShowDialog()
        Me.Hide()

        If Label1.Text = "Ok" Then
            Try

                Dim st As String = "Successfully logged out"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MyBase.Close()
                frmLogin.Show()
                frmLogin.UserID.Text = ""
                frmLogin.Password.PasswordChar = vbNullChar
                frmLogin.Password.Text = "ENTER PIN"
                frmLogin.UserID.Focus()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

            If Label1.Text = "No" Then
                Me.Show()

            End If
        End If

    End Sub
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
    End Sub

    Private Sub ComboBox1_DropDown(sender As Object, e As EventArgs) Handles ComboBox1.DropDown
        a7a()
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
            cs = rdr(0)


        Catch ex As Exception

        End Try
    End Sub

    Private Sub frmBackOffice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        a7a()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmcon.ShowDialog()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles termrequestsbtn.Click
        frmInstallment_and_term_requests.Show()
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        frmVoucher.Reset()
        frmVoucher.lblUser.Text = Me.lblUser.Text
        frmVoucher.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmPurchase_Return.lblUser.Text = Me.lblUser.Text
        frmPurchase_Return.Reset()
        frmPurchase_Return.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        frmEmployeesRecord.Reset()
        frmEmployeesRecord.lblSet.Text = "EmployeeVeiw"
        frmEmployeesRecord.ShowDialog()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frmDiscountControl.lblUser.Text = Me.lblUser.Text
        frmDiscountControl.ShowDialog()
    End Sub
End Class