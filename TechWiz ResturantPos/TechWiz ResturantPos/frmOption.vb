Imports Microsoft.VisualBasic.CompilerServices
Public Class frmOption
  
    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs) Handles btnClose.Click
        End
    End Sub

    Private Sub frmOption_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        BackColor = Color.Coral
        TransparencyKey = BackColor
        
    End Sub

    Private Sub btnBackOffice_Click(sender As Object, e As EventArgs) Handles btnBackOffice.Click
        Dim flag As Boolean = Operators.CompareString(Me.lblUserType.Text, "Super Admin", False) = 0
        If flag Then
            frmBackOffice.lblUser.Text = Me.lblUser.Text
            frmBackOffice.btnRegistration.Enabled = True
            frmBackOffice.btnLogs.Enabled = True
            frmBackOffice.btnItemStock.Enabled = True

            MyBase.Hide()
            frmBackOffice.Show()
        End If
        Dim flag3 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Owner", False) = 0
        If flag3 Then
            frmBackOffice.lblUser.Text = Me.lblUser.Text
            frmBackOffice.btnRegistration.Enabled = True
            frmBackOffice.btnLogs.Enabled = True
            frmBackOffice.btnItemStock.Enabled = True

            MyBase.Hide()
            frmBackOffice.Show()
        End If
        Dim flag2 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Admin", False) = 0
        If flag2 Then
            frmBackOffice.lblUser.Text = Me.lblUser.Text
            frmBackOffice.btnRegistration.Enabled = False
            frmBackOffice.btnLogs.Enabled = False
            frmBackOffice.btnItemStock.Enabled = False

            MyBase.Hide()
            frmBackOffice.Show()
        End If
    End Sub

    Private Sub btnFrontOffice_Click(sender As Object, e As EventArgs) Handles btnFrontOffice.Click
        Dim flag2 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Cashier", False) = 0
        If flag2 Then
            Home.lblUserType.Text = Me.lblUserType.Text
            Home.lblUser.Text = Me.lblUser.Text

            frmPOS.Panel8.Visible = True
            frmPOS.TabPage2.Text = "فواتير الصيانة"
            frmPOS.Panel9.Visible = True
            frmPOS.TabPage3.Text = "فاتورة مبيعات"
            frmPOS.Panel10.Visible = True
            frmPOS.TabPage4.Text = "تقسيط"
            frmPOS.Panel11.Visible = True
            frmPOS.TabPage5.Text = "دفع سريع"
            frmPOS.Button4.Visible = False
            frmPOS.Button5.Visible = False
            frmPOS.Button6.Visible = False
            frmPOS.Button7.Visible = False
            frmPOS.txtEBDiscountPer.Enabled = False
            frmPOS.txtEBDiscountReason.Enabled = False

            frmPOS.txtHDDiscountPer.Enabled = False
            frmPOS.DateTimePicker1.Enabled = False
            frmPOS.txtKOTDiscPer.Enabled = False
            frmPOS.txtKOTDiscountReason.Enabled = False
            frmPOS.txtTADiscountPer.Enabled = True
            frmPOS.txtTADiscountReason.Enabled = True
            frmPOS.TextBox11.Enabled = False

            MyBase.Hide()
            Home.Show()
        End If
        Dim flag As Boolean = Operators.CompareString(Me.lblUserType.Text, "Waiter", False) = 0
        If flag Then
            Home.lblUserType.Text = Me.lblUserType.Text
            Home.lblUser.Text = Me.lblUser.Text

            frmPOS.Panel8.Visible = False
            frmPOS.TabPage2.Text = ""
            frmPOS.Panel9.Visible = False
            frmPOS.TabPage3.Text = ""
            frmPOS.Panel10.Visible = False
            frmPOS.TabPage4.Text = ""
            frmPOS.Panel11.Visible = False
            frmPOS.TabPage5.Text = ""




            MyBase.Hide()
            Home.Show()
        End If
        Dim flag1 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Admin", False) = 0
        If flag1 Then
            Home.lblUserType.Text = Me.lblUserType.Text
            Home.lblUser.Text = Me.lblUser.Text

            frmPOS.Panel8.Visible = True
            frmPOS.TabPage2.Text = "فواتير الصيانة"
            frmPOS.Panel9.Visible = True
            frmPOS.TabPage3.Text = "فاتورة مبيعات"
            frmPOS.Panel10.Visible = True
            frmPOS.TabPage4.Text = "تقسيط"
            frmPOS.Panel11.Visible = True
            frmPOS.TabPage5.Text = "دفع سريع"
            frmPOS.Button4.Visible = False
            frmPOS.Button5.Visible = False
            frmPOS.Button6.Visible = False
            frmPOS.Button7.Visible = False
            frmPOS.txtEBDiscountPer.Enabled = True
            frmPOS.txtEBDiscountReason.Enabled = True

            frmPOS.txtHDDiscountPer.Enabled = True
            frmPOS.DateTimePicker1.Enabled = True
            frmPOS.txtKOTDiscPer.Enabled = True
            frmPOS.txtKOTDiscountReason.Enabled = True
            frmPOS.txtTADiscountPer.Enabled = True
            frmPOS.txtTADiscountReason.Enabled = True
            frmPOS.TextBox11.Enabled = True

            MyBase.Hide()
            Home.Show()
        End If
        Dim flag3 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Super Admin", False) = 0
        If flag3 Then
            Home.lblUserType.Text = Me.lblUserType.Text
            Home.lblUser.Text = Me.lblUser.Text

            frmPOS.Panel8.Visible = True
            frmPOS.TabPage2.Text = "فواتير الصيانة"
            frmPOS.Panel9.Visible = True
            frmPOS.TabPage3.Text = "فاتورة مبيعات"
            frmPOS.Panel10.Visible = True
            frmPOS.TabPage4.Text = "تقسيط"
            frmPOS.Panel11.Visible = True
            frmPOS.TabPage5.Text = "دفع سريع"
            frmPOS.Button4.Visible = False
            frmPOS.Button5.Visible = False
            frmPOS.Button6.Visible = False
            frmPOS.Button7.Visible = False
            frmPOS.txtEBDiscountPer.Enabled = True
            frmPOS.txtEBDiscountReason.Enabled = True
            frmPOS.txtHDDiscountPer.Enabled = True
            frmPOS.DateTimePicker1.Enabled = True
            frmPOS.txtKOTDiscPer.Enabled = True
            frmPOS.txtKOTDiscountReason.Enabled = True
            frmPOS.txtTADiscountPer.Enabled = True
            frmPOS.txtTADiscountReason.Enabled = True
            frmPOS.TextBox11.Enabled = True

            MyBase.Hide()
            Home.Show()
        End If

        Dim flag33 As Boolean = Operators.CompareString(Me.lblUserType.Text, "Owner", False) = 0
        If flag33 Then
            Home.lblUserType.Text = Me.lblUserType.Text
            Home.lblUser.Text = Me.lblUser.Text
            frmPOS.Panel8.Visible = True
            frmPOS.TabPage2.Text = "فواتير الصيانة"
            frmPOS.Panel9.Visible = True
            frmPOS.TabPage3.Text = "فاتورة مبيعات"
            frmPOS.Panel10.Visible = True
            frmPOS.TabPage4.Text = "تقسيط"
            frmPOS.Panel11.Visible = True
            frmPOS.TabPage5.Text = "دفع سريع"
            frmPOS.Button4.Visible = False
            frmPOS.Button5.Visible = False
            frmPOS.Button6.Visible = False
            frmPOS.Button7.Visible = False
            frmPOS.txtEBDiscountPer.Enabled = True
            frmPOS.txtEBDiscountReason.Enabled = True
            frmPOS.txtHDDiscountPer.Enabled = True
            frmPOS.DateTimePicker1.Enabled = True
            frmPOS.txtKOTDiscPer.Enabled = True
            frmPOS.txtKOTDiscountReason.Enabled = True
            frmPOS.txtTADiscountPer.Enabled = True
            frmPOS.txtTADiscountReason.Enabled = True
            frmPOS.TextBox11.Enabled = True

            MyBase.Hide()
            Home.Show()
        End If

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class