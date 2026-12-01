Imports System.Data.SqlClient
Imports MetroSet_UI.Forms
Imports Microsoft.VisualBasic.CompilerServices

Public Class Home


    Private Sub guna2PictureBox2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Guna2PictureBox2.Click
        guna2Panel1.Size = New Size(55, 754)
        Guna2PictureBox2.Visible = False
        Guna2PictureBox3.Visible = True
        start()
    End Sub

    Private Sub guna2PictureBox3_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Guna2PictureBox3.Click
        guna2Panel1.Size = New Size(206, 754)
        Guna2PictureBox2.Visible = True
        Guna2PictureBox3.Visible = False
    End Sub
    Private Sub container(ByVal _form As Object)
        If guna2Panel_container.Controls.Count > 0 Then guna2Panel_container.Controls.Clear()
        Dim fm As Form = TryCast(_form, Form)
        fm.TopLevel = False
        fm.FormBorderStyle = FormBorderStyle.None
        fm.Dock = DockStyle.Fill
        guna2Panel_container.Controls.Add(fm)
        guna2Panel_container.Tag = fm
        fm.Show()
    End Sub

    Private Sub containerClose(ByVal _form As Object)
        If guna2Panel_container.Controls.Count > 0 Then guna2Panel_container.Controls.Clear()
        Dim fm As Form = TryCast(_form, Form)
        fm.TopLevel = False
        fm.FormBorderStyle = FormBorderStyle.None
        fm.Dock = DockStyle.Fill
        guna2Panel_container.Controls.Add(fm)
        guna2Panel_container.Tag = fm
        fm.Close()
    End Sub
    Public user, pass, key As String

    'Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click

    '    label_val.Text = "Panel Form"
    '    guna2PictureBox_val.Image = My.Resources.guna2Button1
    '    '  frmPanel.run()
    '    Me.container(New frmPanel())


    '    frmPanel.user = user
    '    frmPanel.pass = pass
    '    FileManger.key = key
    'End Sub
    Sub start()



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
                        Me.container(frmWorkPeriod)
                    Else
                        ModClasses.con.Close()
                        StyleMode()

                        frmPOS.Reset1()
                        frmPOS.Reset2()
                        frmPOS.Reset3()
                        frmPOS.Reset4()
                        Me.container(frmPOS)



                        frmPOS.lblUserType.Text = Me.lblUserType.Text
                        frmPOS.lblUser.Text = Me.lblUser.Text

                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

        guna2PictureBox_val.Image = My.Resources.pos_terminal_96px



        'frmPOS.Reset()
        'frmPOS.Reset1()
        'frmPOS.Reset2()
        'frmPOS.lblUser.Text = frmLogin.UserID.Text

        label_val.Text = "واجهة البيع"
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmWorkPeriod.lblUserType.Text = Me.lblUserType.Text
                frmWorkPeriod.lblUser.Text = Me.lblUser.Text
                frmWorkPeriod.GetUnAttended()

                frmWorkPeriod.ShowDialog()
                start()

            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmWorkPeriod.lblUserType.Text = Me.lblUserType.Text
                    frmWorkPeriod.lblUser.Text = Me.lblUser.Text
                    frmWorkPeriod.GetUnAttended()

                    frmWorkPeriod.ShowDialog()
                    start()
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub guna2Button3_Click(sender As Object, e As EventArgs) Handles guna2Button3.Click


        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                'frmWorkPeriodReport.Reset()
                frmWorkPeriodReport.ShowDialog()

            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    'frmWorkPeriodReport.Reset()
                    frmWorkPeriodReport.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try



    End Sub

    Private Sub guna2Button5_Click(sender As Object, e As EventArgs) Handles guna2Button5.Click



        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmVoucher.Reset()
                frmVoucher.lblUser.Text = Me.lblUser.Text
                frmVoucher.ShowDialog()

            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmVoucher.Reset()
                    frmVoucher.lblUser.Text = Me.lblUser.Text
                    frmVoucher.ShowDialog()

                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub guna2Button4_Click(sender As Object, e As EventArgs) Handles guna2Button4.Click


        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmRPOSReport.Reset()
                frmRPOSReport.ShowDialog()

            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmRPOSReport.Reset()
                    frmRPOSReport.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub guna2Button6_Click(sender As Object, e As EventArgs) Handles guna2Button6.Click



        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmStockIn_StoreRecord.Reset()
                frmStockIn_StoreRecord.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmStockIn_StoreRecord.Reset()
                    frmStockIn_StoreRecord.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Guna2Button8_Click(sender As Object, e As EventArgs) Handles Guna2Button8.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmStockOUT_StoreRecord.Reset()
                frmStockOUT_StoreRecord.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmStockOUT_StoreRecord.Reset()
                    frmStockOUT_StoreRecord.ShowDialog()

                End If

            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub Guna2Button9_Click(sender As Object, e As EventArgs) Handles Guna2Button9.Click


        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmPurchase.lblUser.Text = Me.lblUser.Text

                '  frmPurchase.Reset()
                frmPurchase.ShowDialog()

            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmPurchase.lblUser.Text = Me.lblUser.Text

                    '  frmPurchase.Reset()
                    frmPurchase.ShowDialog()

                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub Guna2Button10_Click(sender As Object, e As EventArgs) Handles Guna2Button10.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmPurchase_Return.lblUser.Text = Me.lblUser.Text
                frmPurchase_Return.Reset()
                frmPurchase_Return.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmPurchase_Return.lblUser.Text = Me.lblUser.Text
                    frmPurchase_Return.Reset()
                    frmPurchase_Return.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Guna2Button11_Click(sender As Object, e As EventArgs) Handles Guna2Button11.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmPayment.Reset()
                frmPayment.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmPayment.Reset()
                    frmPayment.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Guna2Button12_Click(sender As Object, e As EventArgs) Handles Guna2Button12.Click



        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmAttend.Reset()
                frmAttend.Filldata()
                frmAttend.Getdata()
                frmAttend.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmAttend.Reset()
                    frmAttend.Filldata()
                    frmAttend.Getdata()
                    frmAttend.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub guna2Button7_Click(sender As Object, e As EventArgs) Handles guna2Button7.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmRPOSCard.lblUser.Text = Me.lblUser.Text
                frmRPOSCard.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmRPOSCard.lblUser.Text = Me.lblUser.Text
                    frmRPOSCard.ShowDialog()

                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Guna2Button13_Click(sender As Object, e As EventArgs) Handles Guna2Button13.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmEmployeeAddFunds.Reset()
                frmEmployeeAddFunds.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmEmployeeAddFunds.Reset()
                    frmEmployeeAddFunds.ShowDialog()
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Guna2Button14_Click(sender As Object, e As EventArgs) Handles Guna2Button14.Click

        Try
            If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                frmEmployeeLedger.Reset()
                frmEmployeeLedger.ShowDialog()
            Else

                frmadminloin.reset()
                frmadminloin.ShowDialog()
                If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                    frmEmployeeLedger.Reset()
                    frmEmployeeLedger.ShowDialog()

                End If

            End If
        Catch ex As Exception

        End Try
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
    Private s4 As String

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.lblDateTime.Text = DateAndTime.Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")

    End Sub

    Private Sub guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles guna2Panel1.Paint

    End Sub

    Private Sub Guna2Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel2.Paint

    End Sub
    Public closest As String
    Private Sub frmPOS_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Not closest = "Yes" Then
            Dim result As DialogResult = MetroSetMessageBox.Show(frmPOS, "هل متاكد من تسجيل الخروج", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)






            If result = DialogResult.No Then
                closest = "No"
                e.Cancel = True
            ElseIf result = DialogResult.Yes Then
                Dim st As String = "تم تسجيل الخروج"
                ModFunc.LogFunc(Me.lblUser.Text, st)

                frmLogin.Show()
                frmLogin.UserID.Text = ""
                frmLogin.Password.PasswordChar = vbNullChar
                frmLogin.Password.Text = ""
                frmLogin.Password.Focus()
                closest = "Yes"
                MyBase.Close()
            End If
        End If



    End Sub

    Private Sub Guna2PictureBox7_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub Guna2Button15_Click(sender As Object, e As EventArgs) Handles Guna2Button15.Click
        Try

            If Guna2Panel2.Visible = True Then
                Guna2Panel2.Visible = False
                start()

            Else



                If lblUserType.Text = "Admin" Or lblUserType.Text = "Super Admin" Or lblUserType.Text = "Owner" Then
                    ShowPanel()
                Else

                    frmadminloin.reset()
                    frmadminloin.ShowDialog()
                    If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Or frmadminloin.UserType.Text = "Owner" Then
                        ShowPanel()


                    End If

                End If
            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub ShowPanel()
        If Guna2Panel2.Visible = False Then

            containerClose(frmPOS)
            Guna2Panel2.Visible = True

            Guna2Panel2.Dock = DockStyle.Fill
            guna2Panel_container.Controls.Add(Guna2Panel2)
            guna2Panel_container.Tag = Guna2Panel2

        End If
    End Sub

    Private Sub Guna2Button27_Click(sender As Object, e As EventArgs) Handles Guna2Button27.Click
        frmSupplier.lblUser.Text = Me.lblUser.Text
        frmSupplier.Reset()
        frmSupplier.ShowDialog()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Guna2Button25_Click(sender As Object, e As EventArgs) Handles Guna2Button25.Click
        frmRestaurantMaster.lblUser.Text = Me.lblUser.Text
        frmRestaurantMaster.Reset()
        frmRestaurantMaster.ShowDialog()
    End Sub

    Private Sub Guna2Button24_Click(sender As Object, e As EventArgs) Handles Guna2Button24.Click
        frmCategory.lblUser.Text = Me.lblUser.Text
        frmCategory.Reset()
        frmCategory.ShowDialog()
    End Sub

    Private Sub Guna2Button30_Click(sender As Object, e As EventArgs) Handles Guna2Button30.Click
        frmMenuItem.lblUser.Text = Me.lblUser.Text
        frmMenuItem.Reset()
        frmMenuItem.Getdata()
        frmMenuItem.fillCombo()
        'frmMenuItem.fillUnit()
        'frmMenuItem.fillWarehouse()

        frmMenuItem.ShowDialog()
    End Sub

    Private Sub Guna2Button29_Click(sender As Object, e As EventArgs) Handles Guna2Button29.Click
        frmDiscountControl.lblUser.Text = Me.lblUser.Text
        frmDiscountControl.ShowDialog()
    End Sub

    Private Sub Guna2Button28_Click(sender As Object, e As EventArgs) Handles Guna2Button28.Click
        frmCurrency.Getdata()
        frmCurrency.ShowDialog()


    End Sub

    Private Sub Guna2Button23_Click(sender As Object, e As EventArgs) Handles Guna2Button23.Click
        frmExpenseType.lblUser.Text = Me.lblUser.Text
        frmExpenseType.Reset()
        frmExpenseType.ShowDialog()
    End Sub

    Private Sub Guna2Button22_Click(sender As Object, e As EventArgs) Handles Guna2Button22.Click
        frmRegistration.lblUser.Text = Me.lblUser.Text
        frmRegistration.Reset()
        frmRegistration.ShowDialog()
    End Sub

    Private Sub Guna2Button21_Click(sender As Object, e As EventArgs) Handles Guna2Button21.Click
        frmLogs.Reset()
        frmLogs.lblUser.Text = Me.lblUser.Text
        frmLogs.ShowDialog()
    End Sub

    Private Sub Guna2Button20_Click(sender As Object, e As EventArgs) Handles Guna2Button20.Click
        frmNotesMaster.lblUser.Text = Me.lblUser.Text
        frmNotesMaster.Reset()
        frmNotesMaster.ShowDialog()
    End Sub

    Private Sub Guna2Button19_Click(sender As Object, e As EventArgs) Handles Guna2Button19.Click
        frmSettings.ShowDialog()
    End Sub

    Private Sub Guna2Button18_Click(sender As Object, e As EventArgs) Handles Guna2Button18.Click
        frmDatabase.lblUser.Text = Me.lblUser.Text
        frmDatabase.ShowDialog()
    End Sub

    Private Sub Guna2Button16_Click(sender As Object, e As EventArgs) Handles Guna2Button16.Click
        frmAccountingReport.Reset()
        frmAccountingReport.ShowDialog()
    End Sub

    Private Sub MetroSetSwitch1_SwitchedChanged(sender As Object) Handles MetroSetSwitch1.SwitchedChanged
        StyleMode()

    End Sub

    Private Sub StyleMode()
        Try
            If MetroSetSwitch1.Switched = True Then
                frmPOS.StyleManager1.Style = MetroSet_UI.Enums.Style.Light
                frmPOS.DataGridView9.BackgroundColor = Color.White
                frmPOS.DataGridView10.BackgroundColor = Color.White
                frmPOS.DataGridView3.BackgroundColor = Color.White
                frmPOS.DataGridView3.GridColor = Color.White
                frmPOS.DataGridView9.GridColor = Color.White
                frmPOS.DataGridView10.GridColor = Color.White
                frmPOS.DataGridView6.GridColor = Color.White
                frmPOS.DataGridView8.GridColor = Color.White
                frmPOS.DataGridView2.GridColor = Color.White
                frmPOS.DataGridView6.BackgroundColor = Color.White
                frmPOS.DataGridView8.BackgroundColor = Color.White
                frmPOS.DataGridView2.BackgroundColor = Color.White
                frmPOS.lvTable.ForeColor = Color.Black
                frmPOS.lvTable.BackColor = Color.White
                Me.BackColor = Color.White
                Me.guna2Panel1.FillColor = Color.White
                Me.Guna2Panel2.FillColor = Color.White
                Me.guna2Panel_container.FillColor = Color.White
                lblUserType.ForeColor = Color.Black
                lblUser.ForeColor = Color.Black
                lblDateTime.ForeColor = Color.Black
                Label30.ForeColor = Color.Black
                label_val.ForeColor = Color.Black

            ElseIf MetroSetSwitch1.Switched = False Then
                Label30.ForeColor = Color.White
                label_val.ForeColor = Color.White
                frmPOS.StyleManager1.Style = MetroSet_UI.Enums.Style.Dark
                frmPOS.DataGridView9.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView10.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView3.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView3.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView9.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView10.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView6.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView8.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView2.GridColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView6.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView8.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.DataGridView2.BackgroundColor = Color.FromArgb(30, 30, 30)
                frmPOS.lvTable.BackColor = Color.FromArgb(30, 30, 30)
                frmPOS.lvTable.ForeColor = Color.White
                Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
                Me.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
                Me.Guna2Panel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
                Me.guna2Panel_container.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
                lblUserType.ForeColor = Color.White
                lblUser.ForeColor = Color.White
                lblDateTime.ForeColor = Color.White
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub lblUser_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub guna2Panel_container_Paint(sender As Object, e As PaintEventArgs) Handles guna2Panel_container.Paint

    End Sub

    Private Sub Guna2Button17_Click(sender As Object, e As EventArgs) Handles Guna2Button17.Click
        frmDeliveryRegistration.Reset()
        frmDeliveryRegistration.lblUser.Text = Me.lblUser.Text
        frmDeliveryRegistration.ShowDialog()
    End Sub

    Private Sub Guna2Button26_Click(sender As Object, e As EventArgs) Handles Guna2Button26.Click
        frmTable.Reset()
        frmTable.lblUser.Text = Me.lblUser.Text

        frmTable.ShowDialog()

    End Sub

    Private Sub Guna2Button31_Click(sender As Object, e As EventArgs) Handles Guna2Button31.Click

        frmProduct.Reset()
        frmProduct.lblUser.Text = Me.lblUser.Text
        frmProduct.ShowDialog()

    End Sub

    Private Sub Guna2Button32_Click(sender As Object, e As EventArgs) Handles Guna2Button32.Click

        frmWarehouseType.Reset()
        frmWarehouseType.lblUser.Text = Me.lblUser.Text
        frmWarehouseType.ShowDialog()
    End Sub

    Private Sub Guna2Button33_Click(sender As Object, e As EventArgs) Handles Guna2Button33.Click

        frmWarehouse.Reset()
        frmWarehouse.lblUser.Text = Me.lblUser.Text
        frmWarehouse.ShowDialog()
    End Sub

    Private Sub Guna2Button34_Click(sender As Object, e As EventArgs) Handles Guna2Button34.Click

        frmStockTransfer.Reset()
        frmStockTransfer.lblUser.Text = Me.lblUser.Text
        frmStockTransfer.ShowDialog()
    End Sub

    Private Sub Guna2Button35_Click(sender As Object, e As EventArgs) Handles Guna2Button35.Click
        frmKitchen_Section.Reset()
        frmKitchen_Section.lblUser.Text = Me.lblUser.Text
        frmKitchen_Section.ShowDialog()

    End Sub

    Private Sub Guna2Button36_Click(sender As Object, e As EventArgs) Handles Guna2Button36.Click
        frmStock_Store.Reset()
        frmStock_Store.lblUser.Text = Me.lblUser.Text
        frmStock_Store.ShowDialog()

    End Sub

    Private Sub Guna2Button37_Click(sender As Object, e As EventArgs) Handles Guna2Button37.Click
        frmRecipe.Reset()
        frmRecipe.ShowDialog()
    End Sub

    Private Sub guna2Button1_Click_1(sender As Object, e As EventArgs) Handles guna2Button1.Click
        start()
    End Sub

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles Me.Load
        Timer1.Start()

        start()
    End Sub
End Class