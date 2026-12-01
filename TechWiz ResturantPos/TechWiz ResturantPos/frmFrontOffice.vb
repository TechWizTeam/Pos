Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmFrontOffice

    Private Sub frmFrontOffice_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        frmLogin.Show()
    End Sub

    Private Sub frmFrontOffice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub
    Public Declare Ansi Function Wow64EnableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean
    Public Declare Ansi Function Wow64DisableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean
    Private Sub btnKeyboard_Click(sender As Object, e As EventArgs) Handles btnKeyboard.Click
        Dim is64BitOperatingSystem As Boolean = Environment.Is64BitOperatingSystem
        If is64BitOperatingSystem Then
            Dim num As Long
            Dim flag As Boolean = frmFrontOffice.Wow64DisableWow64FsRedirection(num)
            If flag Then
                Process.Start("osk.exe")
                frmFrontOffice.Wow64EnableWow64FsRedirection(num)
            End If
        Else
            Process.Start("osk.exe")
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        frmCustomDialog8.lblUser.Text = Me.lblUser.Text
        frmCustomDialog8.ShowDialog()
    End Sub

    Private Sub btnMaximise_Click(sender As Object, e As EventArgs) Handles btnMaximise.Click
        Dim flag As Boolean = MyBase.WindowState = FormWindowState.Maximized
        If flag Then
            MyBase.WindowState = FormWindowState.Normal
            Me.btnMaximise.Image = My.Resources.Normal_48X48
            MyBase.StartPosition = FormStartPosition.CenterScreen
        Else
            MyBase.WindowState = FormWindowState.Maximized
            Me.btnMaximise.Image = My.Resources.Maximise_48X48
        End If
    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        MyBase.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub btnOpenCashDrawer_Click(sender As Object, e As EventArgs) Handles btnOpenCashDrawer.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT RTRIM(CashDrawer) from OtherSetting where CashDrawer='Enabled'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then
                frmCustomDialog11.ShowDialog()
            Else
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag3 Then
                    ModClasses.con.Close()
                End If
                Dim origString As String = ChrW(27) & "p0@@"
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT RTRIM(PrinterName) from POSPrinterSetting where PrinterType= N'Invoice Printer' and IsEnabled='Yes'"
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag4 As Boolean = ModClasses.rdr.Read()
                If flag4 Then
                    Me.s4 = Conversions.ToString(ModClasses.rdr.GetValue(0))
                End If
                Dim flag5 As Boolean = ModClasses.rdr IsNot Nothing
                If flag5 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag6 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag6 Then
                    ModClasses.con.Close()
                End If
                Dim printerName As String = Me.s4
                ModCashDrawer.RawPrinter.PrintRaw(printerName, origString)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub btnPOS_Click(sender As Object, e As EventArgs) Handles btnPOS.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT * from Hotel"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then
                frmCustomDialog18.ShowDialog()
            Else
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "SELECT * from Dish"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    frmCustomDialog12.ShowDialog()
                Else
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText3 As String = "SELECT * from WorkPeriodStart where Status='Active'"
                    ModClasses.cmd = New SqlCommand(cmdText3)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag3 As Boolean = Not ModClasses.rdr.Read()
                    If flag3 Then
                        frmCustomDialog3.ShowDialog()
                    Else
                        ModClasses.con.Close()
                        MyBase.Hide()
                        frmPOS.LoadData()
                        frmPOS.lblUserType.Text = Me.lblUserType.Text
                        frmPOS.lblUser.Text = Me.lblUser.Text
                        frmPOS.Reset()
                        frmPOS.Reset1()
                        frmPOS.Reset2()
                        frmPOS.Reset3()
                        frmPOS.Reset4()
                        frmPOS.Show()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub btnTickets_Click(sender As Object, e As EventArgs) Handles btnTickets.Click
        frmVoucher.Reset()
        frmVoucher.lblUser.Text = Me.lblUser.Text
        frmVoucher.ShowDialog()
    End Sub

    Private Sub btnWPReport_Click(sender As Object, e As EventArgs) Handles btnWPReport.Click
        frmWorkPeriodReport.Reset()
        frmWorkPeriodReport.ShowDialog()
    End Sub

    Private Sub btnWorkPeriod_Click(sender As Object, e As EventArgs) Handles btnWorkPeriod.Click
        MyBase.Hide()
        frmWorkPeriod.lblUserType.Text = Me.lblUserType.Text
        frmWorkPeriod.lblUser.Text = Me.lblUser.Text
        frmWorkPeriod.GetUnAttended()

        frmWorkPeriod.Show()
    End Sub

    Private s4 As String
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.lblDateTime.Text = DateAndTime.Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")
    End Sub

    Private Sub btnPOSReport_Click(sender As Object, e As EventArgs) Handles btnPOSReport.Click
        frmRPOSReport.Reset()
        frmRPOSReport.ShowDialog()

    End Sub

    Private Sub TableLayoutPanel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            frmStockOUT_StoreRecord.Reset()
            frmStockOUT_StoreRecord.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmPurchase.lblUser.Text = Me.lblUser.Text

        frmPurchase.Reset()
        frmPurchase.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmStockIn_StoreRecord.Reset()
        frmStockIn_StoreRecord.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frmPurchase_Return.lblUser.Text = Me.lblUser.Text
        frmPurchase_Return.Reset()
        frmPurchase_Return.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        frmchat.Show()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        frmChangePassword.reset()
        frmChangePassword.UserID.Text = Me.lblUser.Text
        frmChangePassword.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frmPayment.Reset()
        frmPayment.ShowDialog()

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        frmAttend.Reset()
        frmAttend.Filldata()
        frmAttend.Getdata()
        frmAttend.ShowDialog()

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click

        'If Not frmLogin.UserType.Text = "Super Admin" Then

        '    MsgBox("ليس لديك الصلاحية بالدخول", MsgBoxStyle.Critical, "Error")
        '    Exit Sub

        'Else

        '    transfare_Form.reset()
        '    transfare_Form.Show()
        'End If
        frmEmployeeAddFunds.Reset()
        frmEmployeeAddFunds.ShowDialog()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click


        frmRPOSCard.lblUser.Text = Me.lblUser.Text
        frmRPOSCard.ShowDialog()


    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click

        'If Not frmLogin.UserType.Text = "Super Admin" Then

        '    MsgBox("ليس لديك الصلاحية بالتعديل", MsgBoxStyle.Critical, "Error")
        '    Exit Sub
        'Else
        '    Edit_transfare.reset()
        '    Edit_transfare.ShowDialog()

        'End If
        frmEmployeeLedger.Reset()
        frmEmployeeLedger.ShowDialog()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs)
        frmRPOSCard.ShowDialog()
    End Sub
End Class