Imports System.ComponentModel
Imports MetroSet_UI.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPOS
    Inherits MetroSetForm

    'Form overrides dispose to clean up the component list.

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public Sub New()
        AddHandler MyBase.Resize, AddressOf Me.frmRestaurantPOS_Resize
        AddHandler MyBase.Load, AddressOf Me.frmRestaurantPOS_Load
        Me.UserButtons = New List(Of Guna.UI2.WinForms.Guna2GradientButton)()
        Me.sign_Indicator = 0
        Me.fl = False
        Me.str2 = 0
        Me.InitializeComponent()
    End Sub


    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            Dim flag As Boolean = disposing AndAlso Me.components IsNot Nothing
            If flag Then
                Me.components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle37 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle38 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle39 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle40 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle53 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle54 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle41 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle42 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle43 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle44 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle45 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle46 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle47 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle48 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle49 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle50 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle51 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle52 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle55 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle56 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle69 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle70 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle57 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle58 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle59 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle60 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle61 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle62 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle63 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle64 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle65 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle66 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle67 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle68 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle71 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle72 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle85 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle86 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle73 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle74 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle75 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle76 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle77 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle78 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle79 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle80 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle81 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle82 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle83 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle84 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle87 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle88 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle89 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle90 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle91 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle92 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle93 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle94 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.flpItemsKOT = New System.Windows.Forms.FlowLayoutPanel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.btnSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnChangeTable = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMinus = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPlus = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnChangeRate = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TabControl1 = New MetroSet_UI.Controls.MetroSetTabControl()
        Me.TabPage3 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Panel9 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.btnPizza2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.MetroSetLabel1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.StyleManager1 = New MetroSet_UI.Components.StyleManager()
        Me.txtAddress2 = New System.Windows.Forms.TextBox()
        Me.Label55 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label37 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label15 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCash1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCreditCard1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDebitCard1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnWallet1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCreditCustomer1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtDeliveryCharges = New System.Windows.Forms.TextBox()
        Me.Button16 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtpromo = New System.Windows.Forms.TextBox()
        Me.Label75 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label61 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.txtSubTotal1 = New System.Windows.Forms.TextBox()
        Me.txtGrandTotal1 = New System.Windows.Forms.TextBox()
        Me.TextBox11 = New System.Windows.Forms.TextBox()
        Me.Button6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtTADiscountPer = New System.Windows.Forms.TextBox()
        Me.Label41 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label26 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtChange1 = New System.Windows.Forms.TextBox()
        Me.txtCash1 = New System.Windows.Forms.TextBox()
        Me.Label13 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label14 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.tlpTA = New System.Windows.Forms.TableLayoutPanel()
        Me.btnTAx = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA0 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTAComma = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTA2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Panel3 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Panel2 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.Label50 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label23 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button13 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label58 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label63 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label51 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label52 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label59 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label53 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button12 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.cmbcustname = New System.Windows.Forms.ComboBox()
        Me.TextBox12 = New System.Windows.Forms.TextBox()
        Me.cmbphone = New System.Windows.Forms.ComboBox()
        Me.Label57 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox13 = New System.Windows.Forms.TextBox()
        Me.Label56 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtItemsTA = New System.Windows.Forms.TextBox()
        Me.lblCurrencyValTA = New MetroSet_UI.Controls.MetroSetLabel()
        Me.flpTA = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblPaymentMode1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label25 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.flpItemsTA = New System.Windows.Forms.FlowLayoutPanel()
        Me.flpCategoriesTA = New System.Windows.Forms.FlowLayoutPanel()
        Me.state = New MetroSet_UI.Controls.MetroSetLabel()
        Me.max = New MetroSet_UI.Controls.MetroSetLabel()
        Me.OldQty = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnNotes1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCancel1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNewBill2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSave2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPlus1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMinus1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblBalance1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label12 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DataGridView3 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column33 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.avlqty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column42 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label10 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblBillNo1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn46 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn53 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label27 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtParcelCharges = New System.Windows.Forms.TextBox()
        Me.btnChangeQty1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnChangeRate1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrint2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button15 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnRevert1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGetData2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtTADiscountReason = New System.Windows.Forms.TextBox()
        Me.embid = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.TabPage4 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Panel10 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.txtItemsHD = New System.Windows.Forms.TextBox()
        Me.Button8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCreditCustomer2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnWallet2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCash2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCreditCard2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDebitCard2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblPaymentMode2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label28 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnChangeQty2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnHDx = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD0 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHDComma = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnHD2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Panel5 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Label54 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.Panel12 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Label49 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label48 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Button5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtHDDiscountPer = New System.Windows.Forms.TextBox()
        Me.Label43 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label44 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.txtGrandTotal2 = New System.Windows.Forms.TextBox()
        Me.Label19 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label21 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label22 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DataGridView4 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn31 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn32 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn33 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column34 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblBalance2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label20 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Panel4 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label38 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnSelection = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.txtContactNo = New System.Windows.Forms.TextBox()
        Me.Label16 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label17 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label18 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label42 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.flpCategoriesHD = New System.Windows.Forms.FlowLayoutPanel()
        Me.flpItemsHD = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnNotes2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrint3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGetData3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNewBill3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSave3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCancel2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnChangeRate2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPlus2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMinus2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label11 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblBillNo2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnPizza3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TabPage1 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Button2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSearch = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtItemsKOT = New System.Windows.Forms.TextBox()
        Me.btnTables = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnKOTUpdate = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnOpenTickets = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblUserType = New MetroSet_UI.Controls.MetroSetLabel()
        Me.cmbGroup = New System.Windows.Forms.ComboBox()
        Me.btnChangeQty = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNotes = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGetData = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblTableNo = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label5 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblTicketNo = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblBalance = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label3 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnCancel = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.flpCategoriesKOT = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnNewTicket = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPizza1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrint = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TabPage2 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Panel8 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Guna2GradientButton5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSwitch = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label73 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox14 = New System.Windows.Forms.TextBox()
        Me.Label71 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label9 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label72 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label64 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.empname = New System.Windows.Forms.ComboBox()
        Me.Label74 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label62 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label65 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button14 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Panel6 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.TextBox15 = New System.Windows.Forms.TextBox()
        Me.Label66 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.subtotal = New System.Windows.Forms.TextBox()
        Me.Label67 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label70 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label68 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label69 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btn1f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn2f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn3f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn4f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn5f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn6f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn7f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn8f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn9f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDotf = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btn0f = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnXf = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.custname1 = New System.Windows.Forms.ComboBox()
        Me.custphone1 = New System.Windows.Forms.ComboBox()
        Me.lblCurrencyValKOT = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label33 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblCurrencyKOT = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtKOTDiscPer = New System.Windows.Forms.TextBox()
        Me.flpKOT = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtKOTDiscountReason = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnCreditCustomer = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnWallet = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDebitCard = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCreditCard = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCash = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtChange = New System.Windows.Forms.TextBox()
        Me.lblPaymentMode = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label8 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label24 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label6 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.Column12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column36 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column32 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column41 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column51 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label7 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnPrint1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.btnDelete1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNew1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSave1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.pnlKOT = New MetroSet_UI.Controls.MetroSetPanel()
        Me.btnGetData1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lvTable = New System.Windows.Forms.ListView()
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ContextMenuStrip3 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label4 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblBillNo = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtGrandTotal = New System.Windows.Forms.TextBox()
        Me.Label34 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblPrintMode = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TabPage5 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Panel11 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Panel7 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Label36 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtEBContactNo = New System.Windows.Forms.TextBox()
        Me.txtItemsEB = New System.Windows.Forms.TextBox()
        Me.Panel1 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.Button4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label39 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label40 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtEBDiscountPer = New System.Windows.Forms.TextBox()
        Me.txtEBDiscountReason = New System.Windows.Forms.TextBox()
        Me.txtGrandTotal3 = New System.Windows.Forms.TextBox()
        Me.txtChange3 = New System.Windows.Forms.TextBox()
        Me.Label45 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label46 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label47 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtCash3 = New System.Windows.Forms.TextBox()
        Me.Button3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnCreditCustomer3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnWallet3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDebitCard3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCash3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCreditCard3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnRevert2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnUnpaidBills = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblPaymentMode3 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.tlpEB = New System.Windows.Forms.TableLayoutPanel()
        Me.btnEBx = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB0 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEBDot = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEB2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblCurrencyValEB = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblCurrencyEB = New MetroSet_UI.Controls.MetroSetLabel()
        Me.flpItemsEB = New System.Windows.Forms.FlowLayoutPanel()
        Me.flpCategoriesEB = New System.Windows.Forms.FlowLayoutPanel()
        Me.flpEB = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnChangeQty3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNotes3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrint4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGetData4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCancel3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNewBill4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSave4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnChangeRate3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPlus3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMinus3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblBalance3 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label35 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DataGridView5 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn34 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn35 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn36 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn37 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn38 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn39 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn40 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn41 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn42 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn43 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn44 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn45 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column35 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label31 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label32 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.lblBillNo3 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.btnPizza4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TabPage6 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Button10 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label60 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.DataGridView6 = New System.Windows.Forms.DataGridView()
        Me.Column37 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column43 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column44 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column45 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column46 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column47 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column48 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column49 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column50 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label76 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.DataGridView8 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn64 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn65 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn66 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn67 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabPage7 = New MetroSet_UI.Child.MetroSetSetTabPage()
        Me.Label77 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.dis1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Button11 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label29 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.TextBox10 = New System.Windows.Forms.TextBox()
        Me.DataGridView9 = New System.Windows.Forms.DataGridView()
        Me.custname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column38 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.billid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.billdate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.discount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column39 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column40 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.aaaaaa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.total = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.paymode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.user = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridView10 = New System.Windows.Forms.DataGridView()
        Me.btnUpdateFinalBill = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.txtDiscountPer_Food = New System.Windows.Forms.TextBox()
        Me.txtAmt_Food = New System.Windows.Forms.TextBox()
        Me.txtServiceTaxAmount_Food = New System.Windows.Forms.TextBox()
        Me.txtQty_Food = New System.Windows.Forms.TextBox()
        Me.txtVATPer_Food = New System.Windows.Forms.TextBox()
        Me.txtRate_Food = New System.Windows.Forms.TextBox()
        Me.txtVATAmt_Food = New System.Windows.Forms.TextBox()
        Me.Label1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtServiceTaxPer_Food = New System.Windows.Forms.TextBox()
        Me.btnSettle = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblDateTime = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtDiscountAmount_Food = New System.Windows.Forms.TextBox()
        Me.btnSettle1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtTotalAmt_Food = New System.Windows.Forms.TextBox()
        Me.lblUser = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Label30 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtSubTotal_Food = New System.Windows.Forms.TextBox()
        Me.txtCategory_Food = New System.Windows.Forms.TextBox()
        Me.txtTicketID = New System.Windows.Forms.TextBox()
        Me.txtFoodName = New System.Windows.Forms.TextBox()
        Me.btnSettle2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblSet = New MetroSet_UI.Controls.MetroSetLabel()
        Me.txtBillID = New System.Windows.Forms.TextBox()
        Me.txtNotes = New System.Windows.Forms.RichTextBox()
        Me.txtBillID1 = New System.Windows.Forms.TextBox()
        Me.txtBillID2 = New System.Windows.Forms.TextBox()
        Me.CBox = New System.Windows.Forms.ComboBox()
        Me.txtDeliveryPersonID = New System.Windows.Forms.TextBox()
        Me.txtCashDrawer = New System.Windows.Forms.TextBox()
        Me.txtExchangeRate = New System.Windows.Forms.TextBox()
        Me.pnlHeader = New MetroSet_UI.Controls.MetroSetPanel()
        Me.MetroSetSwitch1 = New MetroSet_UI.Controls.MetroSetSwitch()
        Me.price = New System.Windows.Forms.TextBox()
        Me.pid = New System.Windows.Forms.TextBox()
        Me.Panel13 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.txtCustID = New System.Windows.Forms.TextBox()
        Me.txtTransID = New System.Windows.Forms.TextBox()
        Me.K1 = New System.Windows.Forms.TextBox()
        Me.txtTempQty = New System.Windows.Forms.TextBox()
        Me.txtTempDiscountPer = New System.Windows.Forms.TextBox()
        Me.K4 = New System.Windows.Forms.TextBox()
        Me.K3 = New System.Windows.Forms.TextBox()
        Me.K2 = New System.Windows.Forms.TextBox()
        Me.txtSCPer = New System.Windows.Forms.TextBox()
        Me.txtSCAmount = New System.Windows.Forms.TextBox()
        Me.txtBillID3 = New System.Windows.Forms.TextBox()
        Me.lblMemberID = New MetroSet_UI.Controls.MetroSetLabel()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.تسجيلمرتجعToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.txtSubTotal55 = New System.Windows.Forms.TextBox()
        Me.Guna2GradientButton6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Column52 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabControl1.SuspendLayout
        Me.TabPage3.SuspendLayout
        Me.Panel9.SuspendLayout
        Me.TableLayoutPanel2.SuspendLayout
        Me.tlpTA.SuspendLayout
        Me.Panel2.SuspendLayout
        Me.flpCategoriesTA.SuspendLayout
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage4.SuspendLayout
        Me.Panel10.SuspendLayout
        Me.TableLayoutPanel5.SuspendLayout
        Me.TableLayoutPanel4.SuspendLayout
        Me.Panel5.SuspendLayout
        Me.Panel12.SuspendLayout
        CType(Me.DataGridView4, System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel4.SuspendLayout
        Me.TabPage1.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.TabPage2.SuspendLayout
        Me.Panel8.SuspendLayout
        Me.Panel6.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit
        Me.ContextMenuStrip2.SuspendLayout
        Me.ContextMenuStrip3.SuspendLayout
        Me.TabPage5.SuspendLayout
        Me.Panel11.SuspendLayout
        Me.Panel7.SuspendLayout
        Me.Panel1.SuspendLayout
        Me.TableLayoutPanel6.SuspendLayout
        Me.tlpEB.SuspendLayout
        CType(Me.DataGridView5, System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage6.SuspendLayout
        CType(Me.DataGridView6, System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DataGridView8, System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage7.SuspendLayout
        CType(Me.DataGridView9, System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DataGridView10, System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlHeader.SuspendLayout
        Me.Panel13.SuspendLayout
        Me.ContextMenuStrip1.SuspendLayout
        Me.SuspendLayout
        '
        'flpItemsKOT
        '
        Me.flpItemsKOT.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpItemsKOT.Location = New System.Drawing.Point(649, 43)
        Me.flpItemsKOT.Name = "flpItemsKOT"
        Me.flpItemsKOT.Size = New System.Drawing.Size(346, 620)
        Me.flpItemsKOT.TabIndex = 1
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.SpringGreen
        Me.btnSave.Enabled = False
        Me.btnSave.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSave.Location = New System.Drawing.Point(133, 535)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(116, 47)
        Me.btnSave.TabIndex = 24
        Me.btnSave.Text = "حفظ"
        '
        'btnChangeTable
        '
        Me.btnChangeTable.BackColor = System.Drawing.Color.SpringGreen
        Me.btnChangeTable.Enabled = False
        Me.btnChangeTable.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnChangeTable.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeTable.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeTable.Location = New System.Drawing.Point(10, 325)
        Me.btnChangeTable.Name = "btnChangeTable"
        Me.btnChangeTable.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeTable.TabIndex = 23
        Me.btnChangeTable.Text = "تغيير الطاولة"
        '
        'btnMinus
        '
        Me.btnMinus.BackColor = System.Drawing.Color.SpringGreen
        Me.btnMinus.Enabled = False
        Me.btnMinus.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnMinus.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinus.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnMinus.Location = New System.Drawing.Point(11, 220)
        Me.btnMinus.Name = "btnMinus"
        Me.btnMinus.Size = New System.Drawing.Size(116, 47)
        Me.btnMinus.TabIndex = 32
        Me.btnMinus.Text = "الغاء"
        '
        'btnPlus
        '
        Me.btnPlus.BackColor = System.Drawing.Color.SpringGreen
        Me.btnPlus.Enabled = False
        Me.btnPlus.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnPlus.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlus.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPlus.Location = New System.Drawing.Point(11, 111)
        Me.btnPlus.Name = "btnPlus"
        Me.btnPlus.Size = New System.Drawing.Size(116, 49)
        Me.btnPlus.TabIndex = 21
        Me.btnPlus.Text = "+"
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.SpringGreen
        Me.btnDelete.Enabled = False
        Me.btnDelete.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDelete.Location = New System.Drawing.Point(376, 535)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(116, 47)
        Me.btnDelete.TabIndex = 25
        Me.btnDelete.Text = "مسح"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FloralWhite
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.ColumnHeadersHeight = 24
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Column9, Me.Column10, Me.Column17, Me.Column18, Me.Column11, Me.Column13, Me.Column30, Me.Column31})
        Me.DataGridView1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.GridColor = System.Drawing.Color.White
        Me.DataGridView1.Location = New System.Drawing.Point(133, 117)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.LightSeaGreen
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle15
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 25
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.MediumTurquoise
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle16
        Me.DataGridView1.RowTemplate.Height = 60
        Me.DataGridView1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(359, 424)
        Me.DataGridView1.TabIndex = 27
        '
        'Column1
        '
        Me.Column1.HeaderText = "اسم المنتج"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 150
        '
        'Column2
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column2.HeaderText = "السعر"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle4
        Me.Column3.HeaderText = "الكمية"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle5
        Me.Column4.HeaderText = "Amount"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle6
        Me.Column5.HeaderText = "Discount %"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column6.DefaultCellStyle = DataGridViewCellStyle7
        Me.Column6.HeaderText = "Discount"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column7
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column7.DefaultCellStyle = DataGridViewCellStyle8
        Me.Column7.HeaderText = "ST %"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        Me.Column7.Visible = False
        '
        'Column8
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column8.DefaultCellStyle = DataGridViewCellStyle9
        Me.Column8.HeaderText = "ST Amount"
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        Me.Column8.Visible = False
        '
        'Column9
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column9.DefaultCellStyle = DataGridViewCellStyle10
        Me.Column9.HeaderText = "HST %"
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        '
        'Column10
        '
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column10.DefaultCellStyle = DataGridViewCellStyle11
        Me.Column10.HeaderText = "HST Amt"
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        '
        'Column17
        '
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column17.DefaultCellStyle = DataGridViewCellStyle12
        Me.Column17.HeaderText = "SC %"
        Me.Column17.Name = "Column17"
        Me.Column17.ReadOnly = True
        Me.Column17.Visible = False
        '
        'Column18
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column18.DefaultCellStyle = DataGridViewCellStyle13
        Me.Column18.HeaderText = "SC Amount"
        Me.Column18.Name = "Column18"
        Me.Column18.ReadOnly = True
        Me.Column18.Visible = False
        '
        'Column11
        '
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column11.DefaultCellStyle = DataGridViewCellStyle14
        Me.Column11.HeaderText = "Total Amt."
        Me.Column11.Name = "Column11"
        Me.Column11.ReadOnly = True
        '
        'Column13
        '
        Me.Column13.HeaderText = "Notes"
        Me.Column13.Name = "Column13"
        Me.Column13.ReadOnly = True
        '
        'Column30
        '
        Me.Column30.HeaderText = "TempQty"
        Me.Column30.Name = "Column30"
        Me.Column30.ReadOnly = True
        Me.Column30.Visible = False
        '
        'Column31
        '
        Me.Column31.HeaderText = "Category"
        Me.Column31.Name = "Column31"
        Me.Column31.ReadOnly = True
        '
        'btnChangeRate
        '
        Me.btnChangeRate.BackColor = System.Drawing.Color.BlueViolet
        Me.btnChangeRate.Enabled = False
        Me.btnChangeRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeRate.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeRate.Location = New System.Drawing.Point(8, 272)
        Me.btnChangeRate.Name = "btnChangeRate"
        Me.btnChangeRate.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeRate.TabIndex = 28
        Me.btnChangeRate.Text = "تغيير السعر"
        Me.btnChangeRate.Visible = False
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.AnimateEasingType = MetroSet_UI.Enums.EasingType.CubeOut
        Me.TabControl1.AnimateTime = 200
        Me.TabControl1.BackgroundColor = System.Drawing.Color.White
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage5)
        Me.TabControl1.Controls.Add(Me.TabPage6)
        Me.TabControl1.Controls.Add(Me.TabPage7)
        Me.TabControl1.Cursor = System.Windows.Forms.Cursors.Default
        Me.TabControl1.IsDerivedStyle = True
        Me.TabControl1.ItemSize = New System.Drawing.Size(150, 35)
        Me.TabControl1.Location = New System.Drawing.Point(2, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 3
        Me.TabControl1.SelectedTextColor = System.Drawing.Color.White
        Me.TabControl1.Size = New System.Drawing.Size(1011, 714)
        Me.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.TabControl1.Speed = 100
        Me.TabControl1.Style = MetroSet_UI.Enums.Style.Light
        Me.TabControl1.StyleManager = Me.StyleManager1
        Me.TabControl1.TabIndex = 30
        Me.TabControl1.ThemeAuthor = "Narwin"
        Me.TabControl1.ThemeName = "MetroLight"
        Me.TabControl1.UnselectedTextColor = System.Drawing.Color.Gray
        Me.TabControl1.UseAnimation = False
        '
        'TabPage3
        '
        Me.TabPage3.BaseColor = System.Drawing.Color.White
        Me.TabPage3.Controls.Add(Me.Panel9)
        Me.TabPage3.Font = Nothing
        Me.TabPage3.ImageIndex = 0
        Me.TabPage3.ImageKey = Nothing
        Me.TabPage3.IsDerivedStyle = True
        Me.TabPage3.Location = New System.Drawing.Point(4, 39)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage3.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage3.StyleManager = Me.StyleManager1
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "فاتورة بيع"
        Me.TabPage3.ThemeAuthor = "Narwin"
        Me.TabPage3.ThemeName = "MetroLite"
        Me.TabPage3.ToolTipText = Nothing
        '
        'Panel9
        '
        Me.Panel9.BackColor = System.Drawing.Color.Transparent
        Me.Panel9.BackgroundColor = System.Drawing.Color.White
        Me.Panel9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel9.BorderThickness = 1
        Me.Panel9.Controls.Add(Me.btnPizza2)
        Me.Panel9.Controls.Add(Me.Guna2GradientButton1)
        Me.Panel9.Controls.Add(Me.MetroSetLabel1)
        Me.Panel9.Controls.Add(Me.txtAddress2)
        Me.Panel9.Controls.Add(Me.Label55)
        Me.Panel9.Controls.Add(Me.Label37)
        Me.Panel9.Controls.Add(Me.Label15)
        Me.Panel9.Controls.Add(Me.TableLayoutPanel2)
        Me.Panel9.Controls.Add(Me.txtDeliveryCharges)
        Me.Panel9.Controls.Add(Me.Button16)
        Me.Panel9.Controls.Add(Me.txtpromo)
        Me.Panel9.Controls.Add(Me.Label75)
        Me.Panel9.Controls.Add(Me.Label61)
        Me.Panel9.Controls.Add(Me.ComboBox1)
        Me.Panel9.Controls.Add(Me.TextBox7)
        Me.Panel9.Controls.Add(Me.txtSubTotal1)
        Me.Panel9.Controls.Add(Me.txtGrandTotal1)
        Me.Panel9.Controls.Add(Me.TextBox11)
        Me.Panel9.Controls.Add(Me.Button6)
        Me.Panel9.Controls.Add(Me.txtTADiscountPer)
        Me.Panel9.Controls.Add(Me.Label41)
        Me.Panel9.Controls.Add(Me.Label26)
        Me.Panel9.Controls.Add(Me.txtChange1)
        Me.Panel9.Controls.Add(Me.txtCash1)
        Me.Panel9.Controls.Add(Me.Label13)
        Me.Panel9.Controls.Add(Me.Label14)
        Me.Panel9.Controls.Add(Me.TextBox5)
        Me.Panel9.Controls.Add(Me.tlpTA)
        Me.Panel9.Controls.Add(Me.Panel3)
        Me.Panel9.Controls.Add(Me.Panel2)
        Me.Panel9.Controls.Add(Me.DateTimePicker2)
        Me.Panel9.Controls.Add(Me.Label23)
        Me.Panel9.Controls.Add(Me.Button9)
        Me.Panel9.Controls.Add(Me.Button13)
        Me.Panel9.Controls.Add(Me.Label58)
        Me.Panel9.Controls.Add(Me.Label63)
        Me.Panel9.Controls.Add(Me.Label51)
        Me.Panel9.Controls.Add(Me.Label52)
        Me.Panel9.Controls.Add(Me.Label59)
        Me.Panel9.Controls.Add(Me.Label53)
        Me.Panel9.Controls.Add(Me.Button12)
        Me.Panel9.Controls.Add(Me.cmbcustname)
        Me.Panel9.Controls.Add(Me.TextBox12)
        Me.Panel9.Controls.Add(Me.cmbphone)
        Me.Panel9.Controls.Add(Me.Label57)
        Me.Panel9.Controls.Add(Me.TextBox13)
        Me.Panel9.Controls.Add(Me.Label56)
        Me.Panel9.Controls.Add(Me.Button1)
        Me.Panel9.Controls.Add(Me.txtItemsTA)
        Me.Panel9.Controls.Add(Me.lblCurrencyValTA)
        Me.Panel9.Controls.Add(Me.flpTA)
        Me.Panel9.Controls.Add(Me.lblPaymentMode1)
        Me.Panel9.Controls.Add(Me.Label25)
        Me.Panel9.Controls.Add(Me.flpItemsTA)
        Me.Panel9.Controls.Add(Me.flpCategoriesTA)
        Me.Panel9.Controls.Add(Me.btnNotes1)
        Me.Panel9.Controls.Add(Me.btnCancel1)
        Me.Panel9.Controls.Add(Me.btnNewBill2)
        Me.Panel9.Controls.Add(Me.btnSave2)
        Me.Panel9.Controls.Add(Me.btnPlus1)
        Me.Panel9.Controls.Add(Me.btnMinus1)
        Me.Panel9.Controls.Add(Me.lblBalance1)
        Me.Panel9.Controls.Add(Me.Label12)
        Me.Panel9.Controls.Add(Me.DataGridView3)
        Me.Panel9.Controls.Add(Me.Label10)
        Me.Panel9.Controls.Add(Me.lblBillNo1)
        Me.Panel9.Controls.Add(Me.dgw)
        Me.Panel9.Controls.Add(Me.Label27)
        Me.Panel9.Controls.Add(Me.txtParcelCharges)
        Me.Panel9.Controls.Add(Me.btnChangeQty1)
        Me.Panel9.Controls.Add(Me.btnChangeRate1)
        Me.Panel9.Controls.Add(Me.btnPrint2)
        Me.Panel9.Controls.Add(Me.btnDelete2)
        Me.Panel9.Controls.Add(Me.Button15)
        Me.Panel9.Controls.Add(Me.btnRevert1)
        Me.Panel9.Controls.Add(Me.btnGetData2)
        Me.Panel9.Controls.Add(Me.txtTADiscountReason)
        Me.Panel9.Controls.Add(Me.embid)
        Me.Panel9.Controls.Add(Me.TextBox6)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel9.IsDerivedStyle = True
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(1003, 671)
        Me.Panel9.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel9.StyleManager = Me.StyleManager1
        Me.Panel9.TabIndex = 443
        Me.Panel9.ThemeAuthor = "Narwin"
        Me.Panel9.ThemeName = "MetroLight"
        '
        'btnPizza2
        '
        Me.btnPizza2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPizza2.BackColor = System.Drawing.Color.SpringGreen
        Me.btnPizza2.Enabled = False
        Me.btnPizza2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizza2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizza2.Location = New System.Drawing.Point(6, 526)
        Me.btnPizza2.Name = "btnPizza2"
        Me.btnPizza2.Size = New System.Drawing.Size(10, 10)
        Me.btnPizza2.TabIndex = 441
        Me.btnPizza2.Text = "بيتزا"
        Me.btnPizza2.Visible = False
        '
        'Guna2GradientButton1
        '
        Me.Guna2GradientButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton1.Animated = True
        Me.Guna2GradientButton1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.BorderRadius = 10
        Me.Guna2GradientButton1.BorderThickness = 1
        Me.Guna2GradientButton1.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton1.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.delivery_scooter_96px1
        Me.Guna2GradientButton1.Image = Global.ProFy_RPOS.My.Resources.Resources.delivery_scooter_96px
        Me.Guna2GradientButton1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2GradientButton1.Location = New System.Drawing.Point(359, 615)
        Me.Guna2GradientButton1.Name = "Guna2GradientButton1"
        Me.Guna2GradientButton1.Size = New System.Drawing.Size(113, 47)
        Me.Guna2GradientButton1.TabIndex = 477
        Me.Guna2GradientButton1.Text = "دليفرى"
        Me.Guna2GradientButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'MetroSetLabel1
        '
        Me.MetroSetLabel1.AutoSize = True
        Me.MetroSetLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroSetLabel1.IsDerivedStyle = True
        Me.MetroSetLabel1.Location = New System.Drawing.Point(168, 99)
        Me.MetroSetLabel1.Name = "MetroSetLabel1"
        Me.MetroSetLabel1.Size = New System.Drawing.Size(65, 18)
        Me.MetroSetLabel1.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetLabel1.StyleManager = Me.StyleManager1
        Me.MetroSetLabel1.TabIndex = 476
        Me.MetroSetLabel1.Text = "العنوان : "
        Me.MetroSetLabel1.ThemeAuthor = "Narwin"
        Me.MetroSetLabel1.ThemeName = "MetroLight"
        '
        'StyleManager1
        '
        Me.StyleManager1.CustomTheme = "C:\Users\beso2\AppData\Roaming\Microsoft\Windows\Templates\ThemeFile.xml"
        Me.StyleManager1.MetroForm = Me
        Me.StyleManager1.Style = MetroSet_UI.Enums.Style.Light
        Me.StyleManager1.ThemeAuthor = "Narwin"
        Me.StyleManager1.ThemeName = "MetroLight"
        '
        'txtAddress2
        '
        Me.txtAddress2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress2.Location = New System.Drawing.Point(260, 102)
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Size = New System.Drawing.Size(214, 26)
        Me.txtAddress2.TabIndex = 352
        '
        'Label55
        '
        Me.Label55.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label55.AutoSize = True
        Me.Label55.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label55.IsDerivedStyle = True
        Me.Label55.Location = New System.Drawing.Point(646, 357)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(105, 17)
        Me.Label55.Style = MetroSet_UI.Enums.Style.Light
        Me.Label55.StyleManager = Me.StyleManager1
        Me.Label55.TabIndex = 473
        Me.Label55.Text = "خصم نقدي : [F11]"
        Me.Label55.ThemeAuthor = "Narwin"
        Me.Label55.ThemeName = "MetroLight"
        '
        'Label37
        '
        Me.Label37.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.IsDerivedStyle = True
        Me.Label37.Location = New System.Drawing.Point(648, 323)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(100, 34)
        Me.Label37.Style = MetroSet_UI.Enums.Style.Light
        Me.Label37.StyleManager = Me.StyleManager1
        Me.Label37.TabIndex = 472
        Me.Label37.Text = "نسبة الخصم % : " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F10]"
        Me.Label37.ThemeAuthor = "Narwin"
        Me.Label37.ThemeName = "MetroLight"
        '
        'Label15
        '
        Me.Label15.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.IsDerivedStyle = True
        Me.Label15.Location = New System.Drawing.Point(654, 472)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(93, 17)
        Me.Label15.Style = MetroSet_UI.Enums.Style.Light
        Me.Label15.StyleManager = Me.StyleManager1
        Me.Label15.TabIndex = 471
        Me.Label15.Text = " المدفوع  [F3] :"
        Me.Label15.ThemeAuthor = "Narwin"
        Me.Label15.ThemeName = "MetroLight"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.btnCash1, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.btnCreditCard1, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.btnDebitCard1, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.btnWallet1, 0, 4)
        Me.TableLayoutPanel2.Controls.Add(Me.btnCreditCustomer1, 0, 3)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(643, 503)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 5
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(127, 159)
        Me.TableLayoutPanel2.TabIndex = 474
        '
        'btnCash1
        '
        Me.btnCash1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCash1.Animated = True
        Me.btnCash1.BackColor = System.Drawing.Color.Transparent
        Me.btnCash1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash1.BorderRadius = 10
        Me.btnCash1.BorderThickness = 1
        Me.btnCash1.FillColor = System.Drawing.Color.White
        Me.btnCash1.FillColor2 = System.Drawing.Color.White
        Me.btnCash1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCash1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCash1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.cash_96px1
        Me.btnCash1.Image = Global.ProFy_RPOS.My.Resources.Resources.cash_96px
        Me.btnCash1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCash1.Location = New System.Drawing.Point(3, 3)
        Me.btnCash1.Name = "btnCash1"
        Me.btnCash1.Size = New System.Drawing.Size(121, 25)
        Me.btnCash1.TabIndex = 364
        Me.btnCash1.Text = "كاش"
        Me.btnCash1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnCreditCard1
        '
        Me.btnCreditCard1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCard1.Animated = True
        Me.btnCreditCard1.BackColor = System.Drawing.Color.Transparent
        Me.btnCreditCard1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard1.BorderRadius = 10
        Me.btnCreditCard1.BorderThickness = 1
        Me.btnCreditCard1.FillColor = System.Drawing.Color.White
        Me.btnCreditCard1.FillColor2 = System.Drawing.Color.White
        Me.btnCreditCard1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCard1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCreditCard1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCreditCard1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.visa_96px1
        Me.btnCreditCard1.Image = Global.ProFy_RPOS.My.Resources.Resources.visa_96px
        Me.btnCreditCard1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCreditCard1.Location = New System.Drawing.Point(3, 34)
        Me.btnCreditCard1.Name = "btnCreditCard1"
        Me.btnCreditCard1.Size = New System.Drawing.Size(121, 25)
        Me.btnCreditCard1.TabIndex = 365
        Me.btnCreditCard1.Text = "فيزا"
        Me.btnCreditCard1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDebitCard1
        '
        Me.btnDebitCard1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDebitCard1.Animated = True
        Me.btnDebitCard1.BackColor = System.Drawing.Color.Transparent
        Me.btnDebitCard1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard1.BorderRadius = 10
        Me.btnDebitCard1.BorderThickness = 1
        Me.btnDebitCard1.FillColor = System.Drawing.Color.White
        Me.btnDebitCard1.FillColor2 = System.Drawing.Color.White
        Me.btnDebitCard1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitCard1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDebitCard1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDebitCard1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.debit_card_96px1
        Me.btnDebitCard1.Image = Global.ProFy_RPOS.My.Resources.Resources.debit_card_96px
        Me.btnDebitCard1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDebitCard1.Location = New System.Drawing.Point(3, 65)
        Me.btnDebitCard1.Name = "btnDebitCard1"
        Me.btnDebitCard1.Size = New System.Drawing.Size(121, 25)
        Me.btnDebitCard1.TabIndex = 366
        Me.btnDebitCard1.Text = "اجل"
        Me.btnDebitCard1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnDebitCard1.Visible = False
        '
        'btnWallet1
        '
        Me.btnWallet1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWallet1.Animated = True
        Me.btnWallet1.BackColor = System.Drawing.Color.Transparent
        Me.btnWallet1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet1.BorderRadius = 10
        Me.btnWallet1.BorderThickness = 1
        Me.btnWallet1.FillColor = System.Drawing.Color.White
        Me.btnWallet1.FillColor2 = System.Drawing.Color.White
        Me.btnWallet1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnWallet1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnWallet1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnWallet1.Location = New System.Drawing.Point(3, 127)
        Me.btnWallet1.Name = "btnWallet1"
        Me.btnWallet1.Size = New System.Drawing.Size(121, 29)
        Me.btnWallet1.TabIndex = 369
        Me.btnWallet1.Text = "محفظة"
        Me.btnWallet1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnWallet1.Visible = False
        '
        'btnCreditCustomer1
        '
        Me.btnCreditCustomer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCustomer1.Animated = True
        Me.btnCreditCustomer1.BackColor = System.Drawing.Color.Transparent
        Me.btnCreditCustomer1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer1.BorderRadius = 10
        Me.btnCreditCustomer1.BorderThickness = 1
        Me.btnCreditCustomer1.FillColor = System.Drawing.Color.White
        Me.btnCreditCustomer1.FillColor2 = System.Drawing.Color.White
        Me.btnCreditCustomer1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCreditCustomer1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCreditCustomer1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.bank_96px1
        Me.btnCreditCustomer1.Image = Global.ProFy_RPOS.My.Resources.Resources.bank_96px
        Me.btnCreditCustomer1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCreditCustomer1.Location = New System.Drawing.Point(3, 96)
        Me.btnCreditCustomer1.Name = "btnCreditCustomer1"
        Me.btnCreditCustomer1.Size = New System.Drawing.Size(121, 25)
        Me.btnCreditCustomer1.TabIndex = 370
        Me.btnCreditCustomer1.Text = "تقسيط"
        Me.btnCreditCustomer1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCreditCustomer1.Visible = False
        '
        'txtDeliveryCharges
        '
        Me.txtDeliveryCharges.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDeliveryCharges.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDeliveryCharges.Location = New System.Drawing.Point(758, 408)
        Me.txtDeliveryCharges.Name = "txtDeliveryCharges"
        Me.txtDeliveryCharges.Size = New System.Drawing.Size(100, 26)
        Me.txtDeliveryCharges.TabIndex = 3
        Me.txtDeliveryCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button16
        '
        Me.Button16.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button16.Animated = True
        Me.Button16.BackColor = System.Drawing.Color.Transparent
        Me.Button16.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.BorderRadius = 10
        Me.Button16.BorderThickness = 1
        Me.Button16.FillColor = System.Drawing.Color.White
        Me.Button16.FillColor2 = System.Drawing.Color.White
        Me.Button16.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button16.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button16.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px1
        Me.Button16.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px
        Me.Button16.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button16.Location = New System.Drawing.Point(870, 295)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(130, 25)
        Me.Button16.TabIndex = 470
        Me.Button16.Text = "تطبيق البروموكود"
        Me.Button16.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtpromo
        '
        Me.txtpromo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtpromo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpromo.Location = New System.Drawing.Point(758, 294)
        Me.txtpromo.Name = "txtpromo"
        Me.txtpromo.Size = New System.Drawing.Size(110, 26)
        Me.txtpromo.TabIndex = 468
        Me.txtpromo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label75
        '
        Me.Label75.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label75.AutoSize = True
        Me.Label75.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label75.IsDerivedStyle = True
        Me.Label75.Location = New System.Drawing.Point(648, 294)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(77, 17)
        Me.Label75.Style = MetroSet_UI.Enums.Style.Light
        Me.Label75.StyleManager = Me.StyleManager1
        Me.Label75.TabIndex = 469
        Me.Label75.Text = "البروموكود : "
        Me.Label75.ThemeAuthor = "Narwin"
        Me.Label75.ThemeName = "MetroLight"
        '
        'Label61
        '
        Me.Label61.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label61.AutoSize = True
        Me.Label61.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label61.IsDerivedStyle = True
        Me.Label61.Location = New System.Drawing.Point(657, 382)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(88, 17)
        Me.Label61.Style = MetroSet_UI.Enums.Style.Light
        Me.Label61.StyleManager = Me.StyleManager1
        Me.Label61.TabIndex = 466
        Me.Label61.Text = "اسم الدليفري : "
        Me.Label61.ThemeAuthor = "Narwin"
        Me.Label61.ThemeName = "MetroLight"
        '
        'ComboBox1
        '
        Me.ComboBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(758, 380)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(117, 24)
        Me.ComboBox1.TabIndex = 465
        '
        'TextBox7
        '
        Me.TextBox7.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox7.Enabled = False
        Me.TextBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.Location = New System.Drawing.Point(874, 472)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(108, 26)
        Me.TextBox7.TabIndex = 463
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox7.Visible = False
        '
        'txtSubTotal1
        '
        Me.txtSubTotal1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSubTotal1.Enabled = False
        Me.txtSubTotal1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal1.Location = New System.Drawing.Point(875, 408)
        Me.txtSubTotal1.Name = "txtSubTotal1"
        Me.txtSubTotal1.Size = New System.Drawing.Size(107, 26)
        Me.txtSubTotal1.TabIndex = 460
        Me.txtSubTotal1.Text = "0.00"
        Me.txtSubTotal1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtGrandTotal1
        '
        Me.txtGrandTotal1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtGrandTotal1.Enabled = False
        Me.txtGrandTotal1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal1.Location = New System.Drawing.Point(758, 440)
        Me.txtGrandTotal1.Name = "txtGrandTotal1"
        Me.txtGrandTotal1.Size = New System.Drawing.Size(100, 26)
        Me.txtGrandTotal1.TabIndex = 459
        Me.txtGrandTotal1.Text = "0.00"
        Me.txtGrandTotal1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox11
        '
        Me.TextBox11.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox11.Enabled = False
        Me.TextBox11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox11.Location = New System.Drawing.Point(758, 352)
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(117, 26)
        Me.TextBox11.TabIndex = 458
        Me.TextBox11.Text = "0.00"
        Me.TextBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button6
        '
        Me.Button6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button6.Animated = True
        Me.Button6.BackColor = System.Drawing.Color.Transparent
        Me.Button6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.BorderRadius = 10
        Me.Button6.BorderThickness = 1
        Me.Button6.FillColor = System.Drawing.Color.White
        Me.Button6.FillColor2 = System.Drawing.Color.White
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button6.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button6.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px
        Me.Button6.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button6.Location = New System.Drawing.Point(881, 323)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(115, 56)
        Me.Button6.TabIndex = 457
        Me.Button6.Text = "خصم [F12]"
        Me.Button6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTADiscountPer
        '
        Me.txtTADiscountPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTADiscountPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTADiscountPer.Location = New System.Drawing.Point(758, 323)
        Me.txtTADiscountPer.Name = "txtTADiscountPer"
        Me.txtTADiscountPer.Size = New System.Drawing.Size(117, 26)
        Me.txtTADiscountPer.TabIndex = 450
        Me.txtTADiscountPer.Text = "0.00"
        Me.txtTADiscountPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label41
        '
        Me.Label41.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.IsDerivedStyle = True
        Me.Label41.Location = New System.Drawing.Point(655, 411)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(92, 17)
        Me.Label41.Style = MetroSet_UI.Enums.Style.Light
        Me.Label41.StyleManager = Me.StyleManager1
        Me.Label41.TabIndex = 456
        Me.Label41.Text = "رسوم الدليفري :"
        Me.Label41.ThemeAuthor = "Narwin"
        Me.Label41.ThemeName = "MetroLight"
        '
        'Label26
        '
        Me.Label26.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.IsDerivedStyle = True
        Me.Label26.Location = New System.Drawing.Point(878, 382)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(99, 17)
        Me.Label26.Style = MetroSet_UI.Enums.Style.Light
        Me.Label26.StyleManager = Me.StyleManager1
        Me.Label26.TabIndex = 449
        Me.Label26.Text = "مجموع الطلبات :"
        Me.Label26.ThemeAuthor = "Narwin"
        Me.Label26.ThemeName = "MetroLight"
        '
        'txtChange1
        '
        Me.txtChange1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtChange1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange1.Location = New System.Drawing.Point(874, 472)
        Me.txtChange1.Name = "txtChange1"
        Me.txtChange1.ReadOnly = True
        Me.txtChange1.Size = New System.Drawing.Size(108, 26)
        Me.txtChange1.TabIndex = 453
        Me.txtChange1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCash1
        '
        Me.txtCash1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCash1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash1.Location = New System.Drawing.Point(758, 472)
        Me.txtCash1.Name = "txtCash1"
        Me.txtCash1.Size = New System.Drawing.Size(100, 26)
        Me.txtCash1.TabIndex = 452
        Me.txtCash1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.IsDerivedStyle = True
        Me.Label13.Location = New System.Drawing.Point(872, 446)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(51, 17)
        Me.Label13.Style = MetroSet_UI.Enums.Style.Light
        Me.Label13.StyleManager = Me.StyleManager1
        Me.Label13.TabIndex = 455
        Me.Label13.Text = "الباقى : "
        Me.Label13.ThemeAuthor = "Narwin"
        Me.Label13.ThemeName = "MetroLight"
        '
        'Label14
        '
        Me.Label14.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.IsDerivedStyle = True
        Me.Label14.Location = New System.Drawing.Point(649, 440)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(103, 17)
        Me.Label14.Style = MetroSet_UI.Enums.Style.Light
        Me.Label14.StyleManager = Me.StyleManager1
        Me.Label14.TabIndex = 454
        Me.Label14.Text = "المبلغ المطلوب : "
        Me.Label14.ThemeAuthor = "Narwin"
        Me.Label14.ThemeName = "MetroLight"
        '
        'TextBox5
        '
        Me.TextBox5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox5.Enabled = False
        Me.TextBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.Location = New System.Drawing.Point(760, 440)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(98, 26)
        Me.TextBox5.TabIndex = 461
        Me.TextBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox5.Visible = False
        '
        'tlpTA
        '
        Me.tlpTA.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tlpTA.ColumnCount = 3
        Me.tlpTA.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpTA.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpTA.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpTA.Controls.Add(Me.btnTAx, 2, 3)
        Me.tlpTA.Controls.Add(Me.btnTA0, 1, 3)
        Me.tlpTA.Controls.Add(Me.btnTAComma, 0, 3)
        Me.tlpTA.Controls.Add(Me.btnTA9, 2, 2)
        Me.tlpTA.Controls.Add(Me.btnTA8, 1, 2)
        Me.tlpTA.Controls.Add(Me.btnTA4, 0, 1)
        Me.tlpTA.Controls.Add(Me.btnTA6, 2, 1)
        Me.tlpTA.Controls.Add(Me.btnTA5, 1, 1)
        Me.tlpTA.Controls.Add(Me.btnTA7, 0, 2)
        Me.tlpTA.Controls.Add(Me.btnTA3, 2, 0)
        Me.tlpTA.Controls.Add(Me.btnTA1, 0, 0)
        Me.tlpTA.Controls.Add(Me.btnTA2, 1, 0)
        Me.tlpTA.Location = New System.Drawing.Point(774, 504)
        Me.tlpTA.Name = "tlpTA"
        Me.tlpTA.RowCount = 4
        Me.tlpTA.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpTA.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpTA.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpTA.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpTA.Size = New System.Drawing.Size(222, 157)
        Me.tlpTA.TabIndex = 464
        '
        'btnTAx
        '
        Me.btnTAx.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTAx.Animated = True
        Me.btnTAx.BackColor = System.Drawing.Color.Transparent
        Me.btnTAx.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.BorderRadius = 10
        Me.btnTAx.BorderThickness = 1
        Me.btnTAx.FillColor = System.Drawing.Color.White
        Me.btnTAx.FillColor2 = System.Drawing.Color.White
        Me.btnTAx.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTAx.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTAx.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTAx.Location = New System.Drawing.Point(150, 120)
        Me.btnTAx.Name = "btnTAx"
        Me.btnTAx.Size = New System.Drawing.Size(69, 34)
        Me.btnTAx.TabIndex = 18
        Me.btnTAx.Text = "x"
        '
        'btnTA0
        '
        Me.btnTA0.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA0.Animated = True
        Me.btnTA0.BackColor = System.Drawing.Color.Transparent
        Me.btnTA0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.BorderRadius = 10
        Me.btnTA0.BorderThickness = 1
        Me.btnTA0.FillColor = System.Drawing.Color.White
        Me.btnTA0.FillColor2 = System.Drawing.Color.White
        Me.btnTA0.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA0.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA0.Location = New System.Drawing.Point(76, 120)
        Me.btnTA0.Name = "btnTA0"
        Me.btnTA0.Size = New System.Drawing.Size(68, 34)
        Me.btnTA0.TabIndex = 17
        Me.btnTA0.Text = "0"
        '
        'btnTAComma
        '
        Me.btnTAComma.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTAComma.Animated = True
        Me.btnTAComma.BackColor = System.Drawing.Color.Transparent
        Me.btnTAComma.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.BorderRadius = 10
        Me.btnTAComma.BorderThickness = 1
        Me.btnTAComma.FillColor = System.Drawing.Color.White
        Me.btnTAComma.FillColor2 = System.Drawing.Color.White
        Me.btnTAComma.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTAComma.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTAComma.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTAComma.Location = New System.Drawing.Point(3, 120)
        Me.btnTAComma.Name = "btnTAComma"
        Me.btnTAComma.Size = New System.Drawing.Size(67, 34)
        Me.btnTAComma.TabIndex = 16
        Me.btnTAComma.Text = "."
        '
        'btnTA9
        '
        Me.btnTA9.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA9.Animated = True
        Me.btnTA9.BackColor = System.Drawing.Color.Transparent
        Me.btnTA9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.BorderRadius = 10
        Me.btnTA9.BorderThickness = 1
        Me.btnTA9.FillColor = System.Drawing.Color.White
        Me.btnTA9.FillColor2 = System.Drawing.Color.White
        Me.btnTA9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA9.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA9.Location = New System.Drawing.Point(150, 81)
        Me.btnTA9.Name = "btnTA9"
        Me.btnTA9.Size = New System.Drawing.Size(69, 33)
        Me.btnTA9.TabIndex = 15
        Me.btnTA9.Text = "9"
        '
        'btnTA8
        '
        Me.btnTA8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA8.Animated = True
        Me.btnTA8.BackColor = System.Drawing.Color.Transparent
        Me.btnTA8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.BorderRadius = 10
        Me.btnTA8.BorderThickness = 1
        Me.btnTA8.FillColor = System.Drawing.Color.White
        Me.btnTA8.FillColor2 = System.Drawing.Color.White
        Me.btnTA8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA8.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA8.Location = New System.Drawing.Point(76, 81)
        Me.btnTA8.Name = "btnTA8"
        Me.btnTA8.Size = New System.Drawing.Size(68, 33)
        Me.btnTA8.TabIndex = 14
        Me.btnTA8.Text = "8"
        '
        'btnTA4
        '
        Me.btnTA4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA4.Animated = True
        Me.btnTA4.BackColor = System.Drawing.Color.Transparent
        Me.btnTA4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.BorderRadius = 10
        Me.btnTA4.BorderThickness = 1
        Me.btnTA4.FillColor = System.Drawing.Color.White
        Me.btnTA4.FillColor2 = System.Drawing.Color.White
        Me.btnTA4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA4.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA4.Location = New System.Drawing.Point(3, 42)
        Me.btnTA4.Name = "btnTA4"
        Me.btnTA4.Size = New System.Drawing.Size(67, 33)
        Me.btnTA4.TabIndex = 30
        Me.btnTA4.Text = "4"
        '
        'btnTA6
        '
        Me.btnTA6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA6.Animated = True
        Me.btnTA6.BackColor = System.Drawing.Color.Transparent
        Me.btnTA6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.BorderRadius = 10
        Me.btnTA6.BorderThickness = 1
        Me.btnTA6.FillColor = System.Drawing.Color.White
        Me.btnTA6.FillColor2 = System.Drawing.Color.White
        Me.btnTA6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA6.Location = New System.Drawing.Point(150, 42)
        Me.btnTA6.Name = "btnTA6"
        Me.btnTA6.Size = New System.Drawing.Size(69, 33)
        Me.btnTA6.TabIndex = 12
        Me.btnTA6.Text = "6"
        '
        'btnTA5
        '
        Me.btnTA5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA5.Animated = True
        Me.btnTA5.BackColor = System.Drawing.Color.Transparent
        Me.btnTA5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.BorderRadius = 10
        Me.btnTA5.BorderThickness = 1
        Me.btnTA5.FillColor = System.Drawing.Color.White
        Me.btnTA5.FillColor2 = System.Drawing.Color.White
        Me.btnTA5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA5.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA5.Location = New System.Drawing.Point(76, 42)
        Me.btnTA5.Name = "btnTA5"
        Me.btnTA5.Size = New System.Drawing.Size(68, 33)
        Me.btnTA5.TabIndex = 11
        Me.btnTA5.Text = "5"
        '
        'btnTA7
        '
        Me.btnTA7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA7.Animated = True
        Me.btnTA7.BackColor = System.Drawing.Color.Transparent
        Me.btnTA7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.BorderRadius = 10
        Me.btnTA7.BorderThickness = 1
        Me.btnTA7.FillColor = System.Drawing.Color.White
        Me.btnTA7.FillColor2 = System.Drawing.Color.White
        Me.btnTA7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA7.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA7.Location = New System.Drawing.Point(3, 81)
        Me.btnTA7.Name = "btnTA7"
        Me.btnTA7.Size = New System.Drawing.Size(67, 33)
        Me.btnTA7.TabIndex = 13
        Me.btnTA7.Text = "7"
        '
        'btnTA3
        '
        Me.btnTA3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA3.Animated = True
        Me.btnTA3.BackColor = System.Drawing.Color.Transparent
        Me.btnTA3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.BorderRadius = 10
        Me.btnTA3.BorderThickness = 1
        Me.btnTA3.FillColor = System.Drawing.Color.White
        Me.btnTA3.FillColor2 = System.Drawing.Color.White
        Me.btnTA3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA3.Location = New System.Drawing.Point(150, 3)
        Me.btnTA3.Name = "btnTA3"
        Me.btnTA3.Size = New System.Drawing.Size(69, 33)
        Me.btnTA3.TabIndex = 9
        Me.btnTA3.Text = "3"
        '
        'btnTA1
        '
        Me.btnTA1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA1.Animated = True
        Me.btnTA1.BackColor = System.Drawing.Color.Transparent
        Me.btnTA1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.BorderRadius = 10
        Me.btnTA1.BorderThickness = 1
        Me.btnTA1.FillColor = System.Drawing.Color.White
        Me.btnTA1.FillColor2 = System.Drawing.Color.White
        Me.btnTA1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA1.Location = New System.Drawing.Point(3, 3)
        Me.btnTA1.Name = "btnTA1"
        Me.btnTA1.Size = New System.Drawing.Size(67, 33)
        Me.btnTA1.TabIndex = 7
        Me.btnTA1.Text = "1"
        '
        'btnTA2
        '
        Me.btnTA2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA2.Animated = True
        Me.btnTA2.BackColor = System.Drawing.Color.Transparent
        Me.btnTA2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.BorderRadius = 10
        Me.btnTA2.BorderThickness = 1
        Me.btnTA2.FillColor = System.Drawing.Color.White
        Me.btnTA2.FillColor2 = System.Drawing.Color.White
        Me.btnTA2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA2.Location = New System.Drawing.Point(76, 3)
        Me.btnTA2.Name = "btnTA2"
        Me.btnTA2.Size = New System.Drawing.Size(68, 33)
        Me.btnTA2.TabIndex = 8
        Me.btnTA2.Text = "2"
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.Transparent
        Me.Panel3.BackgroundColor = System.Drawing.Color.White
        Me.Panel3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel3.BorderThickness = 1
        Me.Panel3.IsDerivedStyle = True
        Me.Panel3.Location = New System.Drawing.Point(111, 55)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(10, 10)
        Me.Panel3.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel3.StyleManager = Me.StyleManager1
        Me.Panel3.TabIndex = 382
        Me.Panel3.ThemeAuthor = "Narwin"
        Me.Panel3.ThemeName = "MetroLight"
        Me.Panel3.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BackgroundColor = System.Drawing.Color.White
        Me.Panel2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel2.BorderThickness = 1
        Me.Panel2.Controls.Add(Me.TextBox4)
        Me.Panel2.Controls.Add(Me.Label50)
        Me.Panel2.IsDerivedStyle = True
        Me.Panel2.Location = New System.Drawing.Point(115, 30)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 10)
        Me.Panel2.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel2.StyleManager = Me.StyleManager1
        Me.Panel2.TabIndex = 442
        Me.Panel2.ThemeAuthor = "Narwin"
        Me.Panel2.ThemeName = "MetroLight"
        Me.Panel2.Visible = False
        '
        'TextBox4
        '
        Me.TextBox4.Enabled = False
        Me.TextBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox4.Location = New System.Drawing.Point(179, 101)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(151, 26)
        Me.TextBox4.TabIndex = 347
        Me.TextBox4.Visible = False
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label50.IsDerivedStyle = True
        Me.Label50.Location = New System.Drawing.Point(16, 101)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(94, 18)
        Me.Label50.Style = MetroSet_UI.Enums.Style.Light
        Me.Label50.StyleManager = Nothing
        Me.Label50.TabIndex = 346
        Me.Label50.Text = "الرقم القومى : "
        Me.Label50.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label50.ThemeAuthor = "Narwin"
        Me.Label50.ThemeName = "MetroLite"
        Me.Label50.Visible = False
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Location = New System.Drawing.Point(95, 67)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(10, 23)
        Me.DateTimePicker2.TabIndex = 352
        Me.DateTimePicker2.Visible = False
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.IsDerivedStyle = True
        Me.Label23.Location = New System.Drawing.Point(159, 74)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(85, 18)
        Me.Label23.Style = MetroSet_UI.Enums.Style.Light
        Me.Label23.StyleManager = Me.StyleManager1
        Me.Label23.TabIndex = 348
        Me.Label23.Text = "رقم موبايل : "
        Me.Label23.ThemeAuthor = "Narwin"
        Me.Label23.ThemeName = "MetroLight"
        '
        'Button9
        '
        Me.Button9.Animated = True
        Me.Button9.BackColor = System.Drawing.Color.Transparent
        Me.Button9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.BorderRadius = 10
        Me.Button9.BorderThickness = 1
        Me.Button9.FillColor = System.Drawing.Color.White
        Me.Button9.FillColor2 = System.Drawing.Color.White
        Me.Button9.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Button9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button9.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button9.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px1
        Me.Button9.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.Button9.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button9.Location = New System.Drawing.Point(432, 43)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(56, 28)
        Me.Button9.TabIndex = 3
        Me.Button9.Text = "..."
        Me.Button9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button13
        '
        Me.Button13.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Button13.Animated = True
        Me.Button13.BackColor = System.Drawing.Color.Transparent
        Me.Button13.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button13.BorderRadius = 10
        Me.Button13.BorderThickness = 1
        Me.Button13.FillColor = System.Drawing.Color.White
        Me.Button13.FillColor2 = System.Drawing.Color.White
        Me.Button13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button13.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button13.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button13.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button13.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button13.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.restaurant_96px
        Me.Button13.Image = Global.ProFy_RPOS.My.Resources.Resources.restaurant_96px1
        Me.Button13.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button13.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button13.Location = New System.Drawing.Point(243, 615)
        Me.Button13.Name = "Button13"
        Me.Button13.Size = New System.Drawing.Size(113, 47)
        Me.Button13.TabIndex = 447
        Me.Button13.Text = " صاله" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F8]"
        Me.Button13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label58
        '
        Me.Label58.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label58.AutoSize = True
        Me.Label58.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label58.IsDerivedStyle = True
        Me.Label58.Location = New System.Drawing.Point(394, 544)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(19, 20)
        Me.Label58.Style = MetroSet_UI.Enums.Style.Light
        Me.Label58.StyleManager = Me.StyleManager1
        Me.Label58.TabIndex = 446
        Me.Label58.Text = "0"
        Me.Label58.ThemeAuthor = "Narwin"
        Me.Label58.ThemeName = "MetroLight"
        '
        'Label63
        '
        Me.Label63.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label63.AutoSize = True
        Me.Label63.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label63.IsDerivedStyle = True
        Me.Label63.Location = New System.Drawing.Point(261, 238)
        Me.Label63.Name = "Label63"
        Me.Label63.Size = New System.Drawing.Size(0, 18)
        Me.Label63.Style = MetroSet_UI.Enums.Style.Light
        Me.Label63.StyleManager = Me.StyleManager1
        Me.Label63.TabIndex = 412
        Me.Label63.ThemeAuthor = "Narwin"
        Me.Label63.ThemeName = "MetroLight"
        Me.Label63.Visible = False
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label51.IsDerivedStyle = True
        Me.Label51.Location = New System.Drawing.Point(160, 42)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(86, 18)
        Me.Label51.Style = MetroSet_UI.Enums.Style.Light
        Me.Label51.StyleManager = Me.StyleManager1
        Me.Label51.TabIndex = 344
        Me.Label51.Text = "اسم العميل : "
        Me.Label51.ThemeAuthor = "Narwin"
        Me.Label51.ThemeName = "MetroLight"
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label52.IsDerivedStyle = True
        Me.Label52.Location = New System.Drawing.Point(160, 74)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(65, 18)
        Me.Label52.Style = MetroSet_UI.Enums.Style.Light
        Me.Label52.StyleManager = Me.StyleManager1
        Me.Label52.TabIndex = 345
        Me.Label52.Text = "العنوان : "
        Me.Label52.ThemeAuthor = "Narwin"
        Me.Label52.ThemeName = "MetroLight"
        Me.Label52.Visible = False
        '
        'Label59
        '
        Me.Label59.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label59.AutoSize = True
        Me.Label59.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label59.IsDerivedStyle = True
        Me.Label59.Location = New System.Drawing.Point(290, 545)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(98, 20)
        Me.Label59.Style = MetroSet_UI.Enums.Style.Light
        Me.Label59.StyleManager = Me.StyleManager1
        Me.Label59.TabIndex = 445
        Me.Label59.Text = "اجمالى الكمية :"
        Me.Label59.ThemeAuthor = "Narwin"
        Me.Label59.ThemeName = "MetroLight"
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label53.IsDerivedStyle = True
        Me.Label53.Location = New System.Drawing.Point(246, 87)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(0, 18)
        Me.Label53.Style = MetroSet_UI.Enums.Style.Light
        Me.Label53.StyleManager = Me.StyleManager1
        Me.Label53.TabIndex = 349
        Me.Label53.ThemeAuthor = "Narwin"
        Me.Label53.ThemeName = "MetroLight"
        Me.Label53.Visible = False
        '
        'Button12
        '
        Me.Button12.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Button12.Animated = True
        Me.Button12.BackColor = System.Drawing.Color.Transparent
        Me.Button12.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.BorderRadius = 10
        Me.Button12.BorderThickness = 1
        Me.Button12.Enabled = False
        Me.Button12.FillColor = System.Drawing.Color.White
        Me.Button12.FillColor2 = System.Drawing.Color.White
        Me.Button12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button12.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button12.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button12.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px
        Me.Button12.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button12.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.Button12.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button12.Location = New System.Drawing.Point(9, 323)
        Me.Button12.Name = "Button12"
        Me.Button12.Size = New System.Drawing.Size(113, 47)
        Me.Button12.TabIndex = 444
        Me.Button12.Text = "خصم علي الصنف"
        Me.Button12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button12.TextOffset = New System.Drawing.Point(6, 0)
        '
        'cmbcustname
        '
        Me.cmbcustname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbcustname.FormattingEnabled = True
        Me.cmbcustname.Location = New System.Drawing.Point(261, 43)
        Me.cmbcustname.Name = "cmbcustname"
        Me.cmbcustname.Size = New System.Drawing.Size(163, 24)
        Me.cmbcustname.TabIndex = 350
        '
        'TextBox12
        '
        Me.TextBox12.Enabled = False
        Me.TextBox12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox12.Location = New System.Drawing.Point(156, 122)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(98, 26)
        Me.TextBox12.TabIndex = 377
        Me.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox12.Visible = False
        '
        'cmbphone
        '
        Me.cmbphone.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbphone.FormattingEnabled = True
        Me.cmbphone.Location = New System.Drawing.Point(261, 74)
        Me.cmbphone.Name = "cmbphone"
        Me.cmbphone.Size = New System.Drawing.Size(163, 24)
        Me.cmbphone.TabIndex = 351
        '
        'Label57
        '
        Me.Label57.AutoSize = True
        Me.Label57.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label57.IsDerivedStyle = True
        Me.Label57.Location = New System.Drawing.Point(254, 124)
        Me.Label57.Name = "Label57"
        Me.Label57.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label57.Size = New System.Drawing.Size(225, 17)
        Me.Label57.Style = MetroSet_UI.Enums.Style.Light
        Me.Label57.StyleManager = Me.StyleManager1
        Me.Label57.TabIndex = 378
        Me.Label57.Text = "الكمية المتاحة من اخر صنف تم اضافته : "
        Me.Label57.ThemeAuthor = "Narwin"
        Me.Label57.ThemeName = "MetroLight"
        Me.Label57.Visible = False
        '
        'TextBox13
        '
        Me.TextBox13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox13.Enabled = False
        Me.TextBox13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox13.Location = New System.Drawing.Point(168, 124)
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.Size = New System.Drawing.Size(98, 26)
        Me.TextBox13.TabIndex = 378
        Me.TextBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox13.Visible = False
        '
        'Label56
        '
        Me.Label56.AutoSize = True
        Me.Label56.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label56.IsDerivedStyle = True
        Me.Label56.Location = New System.Drawing.Point(32, 40)
        Me.Label56.Name = "Label56"
        Me.Label56.Size = New System.Drawing.Size(0, 20)
        Me.Label56.Style = MetroSet_UI.Enums.Style.Light
        Me.Label56.StyleManager = Me.StyleManager1
        Me.Label56.TabIndex = 443
        Me.Label56.ThemeAuthor = "Narwin"
        Me.Label56.ThemeName = "MetroLight"
        '
        'Button1
        '
        Me.Button1.Animated = True
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.FillColor = System.Drawing.Color.White
        Me.Button1.FillColor2 = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px1
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.Location = New System.Drawing.Point(893, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 26)
        Me.Button1.TabIndex = 440
        Me.Button1.Text = "بحث [F1]"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtItemsTA
        '
        Me.txtItemsTA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemsTA.Location = New System.Drawing.Point(646, 4)
        Me.txtItemsTA.Name = "txtItemsTA"
        Me.txtItemsTA.Size = New System.Drawing.Size(241, 26)
        Me.txtItemsTA.TabIndex = 438
        '
        'lblCurrencyValTA
        '
        Me.lblCurrencyValTA.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCurrencyValTA.AutoSize = True
        Me.lblCurrencyValTA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyValTA.IsDerivedStyle = True
        Me.lblCurrencyValTA.Location = New System.Drawing.Point(231, 544)
        Me.lblCurrencyValTA.Name = "lblCurrencyValTA"
        Me.lblCurrencyValTA.Size = New System.Drawing.Size(53, 20)
        Me.lblCurrencyValTA.Style = MetroSet_UI.Enums.Style.Light
        Me.lblCurrencyValTA.StyleManager = Me.StyleManager1
        Me.lblCurrencyValTA.TabIndex = 394
        Me.lblCurrencyValTA.Text = "lblVal"
        Me.lblCurrencyValTA.ThemeAuthor = "Narwin"
        Me.lblCurrencyValTA.ThemeName = "MetroLight"
        Me.lblCurrencyValTA.Visible = False
        '
        'flpTA
        '
        Me.flpTA.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpTA.Location = New System.Drawing.Point(7, 566)
        Me.flpTA.Name = "flpTA"
        Me.flpTA.Size = New System.Drawing.Size(116, 98)
        Me.flpTA.TabIndex = 392
        '
        'lblPaymentMode1
        '
        Me.lblPaymentMode1.AutoSize = True
        Me.lblPaymentMode1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode1.IsDerivedStyle = True
        Me.lblPaymentMode1.Location = New System.Drawing.Point(304, 7)
        Me.lblPaymentMode1.Name = "lblPaymentMode1"
        Me.lblPaymentMode1.Size = New System.Drawing.Size(0, 20)
        Me.lblPaymentMode1.Style = MetroSet_UI.Enums.Style.Light
        Me.lblPaymentMode1.StyleManager = Me.StyleManager1
        Me.lblPaymentMode1.TabIndex = 386
        Me.lblPaymentMode1.ThemeAuthor = "Narwin"
        Me.lblPaymentMode1.ThemeName = "MetroLight"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.IsDerivedStyle = True
        Me.Label25.Location = New System.Drawing.Point(160, 7)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(100, 20)
        Me.Label25.Style = MetroSet_UI.Enums.Style.Light
        Me.Label25.StyleManager = Me.StyleManager1
        Me.Label25.TabIndex = 385
        Me.Label25.Text = "طريقة  الدفع : "
        Me.Label25.ThemeAuthor = "Narwin"
        Me.Label25.ThemeName = "MetroLight"
        '
        'flpItemsTA
        '
        Me.flpItemsTA.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpItemsTA.Location = New System.Drawing.Point(646, 34)
        Me.flpItemsTA.Name = "flpItemsTA"
        Me.flpItemsTA.Size = New System.Drawing.Size(346, 247)
        Me.flpItemsTA.TabIndex = 381
        '
        'flpCategoriesTA
        '
        Me.flpCategoriesTA.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpCategoriesTA.Controls.Add(Me.state)
        Me.flpCategoriesTA.Controls.Add(Me.max)
        Me.flpCategoriesTA.Controls.Add(Me.OldQty)
        Me.flpCategoriesTA.Location = New System.Drawing.Point(494, 7)
        Me.flpCategoriesTA.Name = "flpCategoriesTA"
        Me.flpCategoriesTA.Size = New System.Drawing.Size(149, 655)
        Me.flpCategoriesTA.TabIndex = 380
        '
        'state
        '
        Me.state.AutoSize = True
        Me.state.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.state.IsDerivedStyle = True
        Me.state.Location = New System.Drawing.Point(3, 0)
        Me.state.Name = "state"
        Me.state.Size = New System.Drawing.Size(59, 17)
        Me.state.Style = MetroSet_UI.Enums.Style.Light
        Me.state.StyleManager = Nothing
        Me.state.TabIndex = 0
        Me.state.Text = "Label75"
        Me.state.ThemeAuthor = "Narwin"
        Me.state.ThemeName = "MetroLite"
        Me.state.Visible = False
        '
        'max
        '
        Me.max.AutoSize = True
        Me.max.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.max.IsDerivedStyle = True
        Me.max.Location = New System.Drawing.Point(68, 0)
        Me.max.Name = "max"
        Me.max.Size = New System.Drawing.Size(59, 17)
        Me.max.Style = MetroSet_UI.Enums.Style.Light
        Me.max.StyleManager = Nothing
        Me.max.TabIndex = 1
        Me.max.Text = "Label76"
        Me.max.ThemeAuthor = "Narwin"
        Me.max.ThemeName = "MetroLite"
        Me.max.Visible = False
        '
        'OldQty
        '
        Me.OldQty.AutoSize = True
        Me.OldQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.OldQty.IsDerivedStyle = True
        Me.OldQty.Location = New System.Drawing.Point(3, 17)
        Me.OldQty.Name = "OldQty"
        Me.OldQty.Size = New System.Drawing.Size(59, 17)
        Me.OldQty.Style = MetroSet_UI.Enums.Style.Light
        Me.OldQty.StyleManager = Nothing
        Me.OldQty.TabIndex = 2
        Me.OldQty.Text = "Label75"
        Me.OldQty.ThemeAuthor = "Narwin"
        Me.OldQty.ThemeName = "MetroLite"
        Me.OldQty.Visible = False
        '
        'btnNotes1
        '
        Me.btnNotes1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnNotes1.Animated = True
        Me.btnNotes1.BackColor = System.Drawing.Color.Transparent
        Me.btnNotes1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNotes1.BorderRadius = 10
        Me.btnNotes1.BorderThickness = 1
        Me.btnNotes1.FillColor = System.Drawing.Color.White
        Me.btnNotes1.FillColor2 = System.Drawing.Color.White
        Me.btnNotes1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNotes1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNotes1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNotes1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNotes1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNotes1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNotes1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.notepad_96px1
        Me.btnNotes1.Image = Global.ProFy_RPOS.My.Resources.Resources.notepad_96px
        Me.btnNotes1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNotes1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNotes1.Location = New System.Drawing.Point(243, 566)
        Me.btnNotes1.Name = "btnNotes1"
        Me.btnNotes1.Size = New System.Drawing.Size(113, 47)
        Me.btnNotes1.TabIndex = 378
        Me.btnNotes1.Text = "ملاحظات" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F5]"
        Me.btnNotes1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnCancel1
        '
        Me.btnCancel1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnCancel1.Animated = True
        Me.btnCancel1.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.BorderRadius = 10
        Me.btnCancel1.BorderThickness = 1
        Me.btnCancel1.Enabled = False
        Me.btnCancel1.FillColor = System.Drawing.Color.White
        Me.btnCancel1.FillColor2 = System.Drawing.Color.White
        Me.btnCancel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCancel1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCancel1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_book_96px1
        Me.btnCancel1.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_book_96px
        Me.btnCancel1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCancel1.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnCancel1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnCancel1.Location = New System.Drawing.Point(9, 219)
        Me.btnCancel1.Name = "btnCancel1"
        Me.btnCancel1.Size = New System.Drawing.Size(113, 47)
        Me.btnCancel1.TabIndex = 375
        Me.btnCancel1.Text = "ازالة الصنف"
        Me.btnCancel1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCancel1.TextOffset = New System.Drawing.Point(6, 0)
        '
        'btnNewBill2
        '
        Me.btnNewBill2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnNewBill2.Animated = True
        Me.btnNewBill2.BackColor = System.Drawing.Color.Transparent
        Me.btnNewBill2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.BorderRadius = 10
        Me.btnNewBill2.BorderThickness = 1
        Me.btnNewBill2.FillColor = System.Drawing.Color.White
        Me.btnNewBill2.FillColor2 = System.Drawing.Color.White
        Me.btnNewBill2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.51!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewBill2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNewBill2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNewBill2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.new_ticket_96px1
        Me.btnNewBill2.Image = Global.ProFy_RPOS.My.Resources.Resources.new_ticket_96px
        Me.btnNewBill2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNewBill2.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnNewBill2.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNewBill2.Location = New System.Drawing.Point(8, 382)
        Me.btnNewBill2.Name = "btnNewBill2"
        Me.btnNewBill2.Size = New System.Drawing.Size(113, 49)
        Me.btnNewBill2.TabIndex = 374
        Me.btnNewBill2.Text = "فاتورة جديدة [F2]"
        Me.btnNewBill2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnNewBill2.TextOffset = New System.Drawing.Point(6, 0)
        '
        'btnSave2
        '
        Me.btnSave2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave2.Animated = True
        Me.btnSave2.BackColor = System.Drawing.Color.Transparent
        Me.btnSave2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave2.BorderRadius = 10
        Me.btnSave2.BorderThickness = 1
        Me.btnSave2.FillColor = System.Drawing.Color.White
        Me.btnSave2.FillColor2 = System.Drawing.Color.White
        Me.btnSave2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnSave2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSave2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.fast_food_drive_thru_96px
        Me.btnSave2.Image = Global.ProFy_RPOS.My.Resources.Resources.fast_food_drive_thru_961px
        Me.btnSave2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSave2.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSave2.Location = New System.Drawing.Point(125, 566)
        Me.btnSave2.Name = "btnSave2"
        Me.btnSave2.Size = New System.Drawing.Size(113, 47)
        Me.btnSave2.TabIndex = 370
        Me.btnSave2.Text = "تيك اواى" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F4]"
        Me.btnSave2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPlus1
        '
        Me.btnPlus1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnPlus1.Animated = True
        Me.btnPlus1.BackColor = System.Drawing.Color.Transparent
        Me.btnPlus1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.BorderRadius = 10
        Me.btnPlus1.BorderThickness = 1
        Me.btnPlus1.Enabled = False
        Me.btnPlus1.FillColor = System.Drawing.Color.White
        Me.btnPlus1.FillColor2 = System.Drawing.Color.White
        Me.btnPlus1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlus1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPlus1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPlus1.Location = New System.Drawing.Point(9, 113)
        Me.btnPlus1.Name = "btnPlus1"
        Me.btnPlus1.Size = New System.Drawing.Size(113, 49)
        Me.btnPlus1.TabIndex = 368
        Me.btnPlus1.Text = "+"
        '
        'btnMinus1
        '
        Me.btnMinus1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnMinus1.Animated = True
        Me.btnMinus1.BackColor = System.Drawing.Color.Transparent
        Me.btnMinus1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.BorderRadius = 10
        Me.btnMinus1.BorderThickness = 1
        Me.btnMinus1.Enabled = False
        Me.btnMinus1.FillColor = System.Drawing.Color.White
        Me.btnMinus1.FillColor2 = System.Drawing.Color.White
        Me.btnMinus1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinus1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnMinus1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnMinus1.Location = New System.Drawing.Point(9, 166)
        Me.btnMinus1.Name = "btnMinus1"
        Me.btnMinus1.Size = New System.Drawing.Size(113, 47)
        Me.btnMinus1.TabIndex = 369
        Me.btnMinus1.Text = "-"
        '
        'lblBalance1
        '
        Me.lblBalance1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblBalance1.AutoSize = True
        Me.lblBalance1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance1.IsDerivedStyle = True
        Me.lblBalance1.Location = New System.Drawing.Point(180, 545)
        Me.lblBalance1.Name = "lblBalance1"
        Me.lblBalance1.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance1.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBalance1.StyleManager = Me.StyleManager1
        Me.lblBalance1.TabIndex = 41
        Me.lblBalance1.Text = "0.00"
        Me.lblBalance1.ThemeAuthor = "Narwin"
        Me.lblBalance1.ThemeName = "MetroLight"
        '
        'Label12
        '
        Me.Label12.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.IsDerivedStyle = True
        Me.Label12.Location = New System.Drawing.Point(125, 545)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(56, 20)
        Me.Label12.Style = MetroSet_UI.Enums.Style.Light
        Me.Label12.StyleManager = Me.StyleManager1
        Me.Label12.TabIndex = 40
        Me.Label12.Text = "المبلغ : "
        Me.Label12.ThemeAuthor = "Narwin"
        Me.Label12.ThemeName = "MetroLight"
        '
        'DataGridView3
        '
        Me.DataGridView3.AllowUserToAddRows = False
        Me.DataGridView3.AllowUserToDeleteRows = False
        Me.DataGridView3.AllowUserToResizeColumns = False
        Me.DataGridView3.AllowUserToResizeRows = False
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView3.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle17
        Me.DataGridView3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView3.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView3.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView3.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle18
        Me.DataGridView3.ColumnHeadersHeight = 30
        Me.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView3.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.Column21, Me.Column22, Me.DataGridViewTextBoxColumn22, Me.Column14, Me.Column16, Me.cost, Me.Column33, Me.avlqty, Me.Column42})
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle31.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle31.ForeColor = System.Drawing.Color.Transparent
        DataGridViewCellStyle31.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle31.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView3.DefaultCellStyle = DataGridViewCellStyle31
        Me.DataGridView3.EnableHeadersVisualStyles = False
        Me.DataGridView3.GridColor = System.Drawing.Color.White
        Me.DataGridView3.Location = New System.Drawing.Point(130, 157)
        Me.DataGridView3.MultiSelect = False
        Me.DataGridView3.Name = "DataGridView3"
        Me.DataGridView3.ReadOnly = True
        Me.DataGridView3.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle32.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView3.RowHeadersDefaultCellStyle = DataGridViewCellStyle32
        Me.DataGridView3.RowHeadersVisible = False
        Me.DataGridView3.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle33.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle33.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.DataGridView3.RowsDefaultCellStyle = DataGridViewCellStyle33
        Me.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView3.Size = New System.Drawing.Size(349, 356)
        Me.DataGridView3.TabIndex = 1
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.HeaderText = "اسم المنتج"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn13.DefaultCellStyle = DataGridViewCellStyle19
        Me.DataGridViewTextBoxColumn13.HeaderText = "السعر"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn14.DefaultCellStyle = DataGridViewCellStyle20
        Me.DataGridViewTextBoxColumn14.HeaderText = "الكمية"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn15.DefaultCellStyle = DataGridViewCellStyle21
        Me.DataGridViewTextBoxColumn15.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        Me.DataGridViewTextBoxColumn15.Visible = False
        '
        'DataGridViewTextBoxColumn16
        '
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn16.DefaultCellStyle = DataGridViewCellStyle22
        Me.DataGridViewTextBoxColumn16.HeaderText = "نسبة الخصم"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        Me.DataGridViewTextBoxColumn16.Visible = False
        '
        'DataGridViewTextBoxColumn17
        '
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn17.DefaultCellStyle = DataGridViewCellStyle23
        Me.DataGridViewTextBoxColumn17.HeaderText = "قيمة الخصم"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        Me.DataGridViewTextBoxColumn17.Visible = False
        '
        'DataGridViewTextBoxColumn18
        '
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn18.DefaultCellStyle = DataGridViewCellStyle24
        Me.DataGridViewTextBoxColumn18.HeaderText = "ST %"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        Me.DataGridViewTextBoxColumn18.Visible = False
        '
        'DataGridViewTextBoxColumn19
        '
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn19.DefaultCellStyle = DataGridViewCellStyle25
        Me.DataGridViewTextBoxColumn19.HeaderText = "ST Amount"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        Me.DataGridViewTextBoxColumn19.Visible = False
        '
        'DataGridViewTextBoxColumn20
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn20.DefaultCellStyle = DataGridViewCellStyle26
        Me.DataGridViewTextBoxColumn20.HeaderText = "HST %"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        Me.DataGridViewTextBoxColumn20.Visible = False
        '
        'DataGridViewTextBoxColumn21
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn21.DefaultCellStyle = DataGridViewCellStyle27
        Me.DataGridViewTextBoxColumn21.HeaderText = "HST Amt"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        Me.DataGridViewTextBoxColumn21.Visible = False
        '
        'Column21
        '
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column21.DefaultCellStyle = DataGridViewCellStyle28
        Me.Column21.HeaderText = "SC %"
        Me.Column21.Name = "Column21"
        Me.Column21.ReadOnly = True
        Me.Column21.Visible = False
        '
        'Column22
        '
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column22.DefaultCellStyle = DataGridViewCellStyle29
        Me.Column22.HeaderText = "SC Amount"
        Me.Column22.Name = "Column22"
        Me.Column22.ReadOnly = True
        Me.Column22.Visible = False
        '
        'DataGridViewTextBoxColumn22
        '
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn22.DefaultCellStyle = DataGridViewCellStyle30
        Me.DataGridViewTextBoxColumn22.HeaderText = "Total Amt."
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        Me.DataGridViewTextBoxColumn22.Visible = False
        '
        'Column14
        '
        Me.Column14.HeaderText = "Notes"
        Me.Column14.Name = "Column14"
        Me.Column14.ReadOnly = True
        Me.Column14.Visible = False
        '
        'Column16
        '
        Me.Column16.HeaderText = "TempDesc"
        Me.Column16.Name = "Column16"
        Me.Column16.ReadOnly = True
        Me.Column16.Visible = False
        '
        'cost
        '
        Me.cost.HeaderText = "price"
        Me.cost.Name = "cost"
        Me.cost.ReadOnly = True
        Me.cost.Visible = False
        '
        'Column33
        '
        Me.Column33.HeaderText = "Category"
        Me.Column33.Name = "Column33"
        Me.Column33.ReadOnly = True
        Me.Column33.Visible = False
        '
        'avlqty
        '
        Me.avlqty.HeaderText = "الكمية المتاحة"
        Me.avlqty.Name = "avlqty"
        Me.avlqty.ReadOnly = True
        Me.avlqty.Visible = False
        '
        'Column42
        '
        Me.Column42.HeaderText = "item"
        Me.Column42.Name = "Column42"
        Me.Column42.ReadOnly = True
        Me.Column42.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.IsDerivedStyle = True
        Me.Label10.Location = New System.Drawing.Point(3, 7)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(102, 20)
        Me.Label10.Style = MetroSet_UI.Enums.Style.Light
        Me.Label10.StyleManager = Me.StyleManager1
        Me.Label10.TabIndex = 37
        Me.Label10.Text = "رقم الفاتورة. : "
        Me.Label10.ThemeAuthor = "Narwin"
        Me.Label10.ThemeName = "MetroLight"
        '
        'lblBillNo1
        '
        Me.lblBillNo1.AutoSize = True
        Me.lblBillNo1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillNo1.IsDerivedStyle = True
        Me.lblBillNo1.Location = New System.Drawing.Point(81, 7)
        Me.lblBillNo1.Name = "lblBillNo1"
        Me.lblBillNo1.Size = New System.Drawing.Size(73, 20)
        Me.lblBillNo1.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBillNo1.StyleManager = Me.StyleManager1
        Me.lblBillNo1.TabIndex = 38
        Me.lblBillNo1.Text = "lblBillNo"
        Me.lblBillNo1.ThemeAuthor = "Narwin"
        Me.lblBillNo1.ThemeName = "MetroLight"
        '
        'dgw
        '
        Me.dgw.AllowUserToAddRows = False
        Me.dgw.AllowUserToDeleteRows = False
        DataGridViewCellStyle34.BackColor = System.Drawing.Color.FloralWhite
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.dgw.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle34
        Me.dgw.BackgroundColor = System.Drawing.Color.White
        Me.dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle35.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle35.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgw.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle35
        Me.dgw.ColumnHeadersHeight = 30
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn46, Me.DataGridViewTextBoxColumn53})
        Me.dgw.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dgw.EnableHeadersVisualStyles = False
        Me.dgw.GridColor = System.Drawing.Color.White
        Me.dgw.Location = New System.Drawing.Point(484, 10)
        Me.dgw.MultiSelect = False
        Me.dgw.Name = "dgw"
        Me.dgw.ReadOnly = True
        Me.dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle37.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle37.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle37.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle37.SelectionBackColor = System.Drawing.Color.DarkSlateGray
        DataGridViewCellStyle37.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle37.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgw.RowHeadersDefaultCellStyle = DataGridViewCellStyle37
        Me.dgw.RowHeadersWidth = 25
        Me.dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle38.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle38.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle38.SelectionBackColor = System.Drawing.Color.DarkSlateGray
        DataGridViewCellStyle38.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.RowsDefaultCellStyle = DataGridViewCellStyle38
        Me.dgw.RowTemplate.Height = 35
        Me.dgw.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgw.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgw.Size = New System.Drawing.Size(10, 10)
        Me.dgw.TabIndex = 395
        Me.dgw.Visible = False
        '
        'DataGridViewTextBoxColumn46
        '
        Me.DataGridViewTextBoxColumn46.HeaderText = "PID"
        Me.DataGridViewTextBoxColumn46.Name = "DataGridViewTextBoxColumn46"
        Me.DataGridViewTextBoxColumn46.ReadOnly = True
        '
        'DataGridViewTextBoxColumn53
        '
        DataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn53.DefaultCellStyle = DataGridViewCellStyle36
        Me.DataGridViewTextBoxColumn53.HeaderText = "Qty"
        Me.DataGridViewTextBoxColumn53.Name = "DataGridViewTextBoxColumn53"
        Me.DataGridViewTextBoxColumn53.ReadOnly = True
        '
        'Label27
        '
        Me.Label27.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.IsDerivedStyle = True
        Me.Label27.Location = New System.Drawing.Point(137, 274)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(106, 21)
        Me.Label27.Style = MetroSet_UI.Enums.Style.Light
        Me.Label27.StyleManager = Me.StyleManager1
        Me.Label27.TabIndex = 350
        Me.Label27.Text = "رسمو التيك واى : "
        Me.Label27.ThemeAuthor = "Narwin"
        Me.Label27.ThemeName = "MetroLight"
        Me.Label27.Visible = False
        '
        'txtParcelCharges
        '
        Me.txtParcelCharges.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtParcelCharges.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtParcelCharges.Location = New System.Drawing.Point(247, 274)
        Me.txtParcelCharges.Name = "txtParcelCharges"
        Me.txtParcelCharges.Size = New System.Drawing.Size(98, 29)
        Me.txtParcelCharges.TabIndex = 3
        Me.txtParcelCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtParcelCharges.Visible = False
        '
        'btnChangeQty1
        '
        Me.btnChangeQty1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnChangeQty1.Animated = True
        Me.btnChangeQty1.BackColor = System.Drawing.Color.Transparent
        Me.btnChangeQty1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.BorderRadius = 10
        Me.btnChangeQty1.BorderThickness = 1
        Me.btnChangeQty1.Enabled = False
        Me.btnChangeQty1.FillColor = System.Drawing.Color.White
        Me.btnChangeQty1.FillColor2 = System.Drawing.Color.White
        Me.btnChangeQty1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnChangeQty1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnChangeQty1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.map_editing_96px1
        Me.btnChangeQty1.Image = Global.ProFy_RPOS.My.Resources.Resources.map_editing_96px
        Me.btnChangeQty1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnChangeQty1.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.btnChangeQty1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnChangeQty1.Location = New System.Drawing.Point(9, 270)
        Me.btnChangeQty1.Name = "btnChangeQty1"
        Me.btnChangeQty1.Size = New System.Drawing.Size(113, 47)
        Me.btnChangeQty1.TabIndex = 384
        Me.btnChangeQty1.Text = "تغير الكمية"
        Me.btnChangeQty1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnChangeQty1.TextOffset = New System.Drawing.Point(6, 0)
        '
        'btnChangeRate1
        '
        Me.btnChangeRate1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnChangeRate1.Animated = True
        Me.btnChangeRate1.BackColor = System.Drawing.Color.Transparent
        Me.btnChangeRate1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeRate1.Enabled = False
        Me.btnChangeRate1.FillColor = System.Drawing.Color.White
        Me.btnChangeRate1.FillColor2 = System.Drawing.Color.White
        Me.btnChangeRate1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeRate1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeRate1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnChangeRate1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeRate1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeRate1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnChangeRate1.Location = New System.Drawing.Point(9, 271)
        Me.btnChangeRate1.Name = "btnChangeRate1"
        Me.btnChangeRate1.Size = New System.Drawing.Size(113, 47)
        Me.btnChangeRate1.TabIndex = 373
        Me.btnChangeRate1.Text = "تغير السعر"
        Me.btnChangeRate1.Visible = False
        '
        'btnPrint2
        '
        Me.btnPrint2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPrint2.Animated = True
        Me.btnPrint2.BackColor = System.Drawing.Color.Transparent
        Me.btnPrint2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint2.BorderRadius = 10
        Me.btnPrint2.BorderThickness = 1
        Me.btnPrint2.Enabled = False
        Me.btnPrint2.FillColor = System.Drawing.Color.White
        Me.btnPrint2.FillColor2 = System.Drawing.Color.White
        Me.btnPrint2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPrint2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPrint2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px1
        Me.btnPrint2.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px
        Me.btnPrint2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPrint2.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPrint2.Location = New System.Drawing.Point(125, 615)
        Me.btnPrint2.Name = "btnPrint2"
        Me.btnPrint2.Size = New System.Drawing.Size(113, 47)
        Me.btnPrint2.TabIndex = 377
        Me.btnPrint2.Text = "اعادة طباعة" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F7]" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnPrint2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDelete2
        '
        Me.btnDelete2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete2.BackColor = System.Drawing.Color.SpringGreen
        Me.btnDelete2.Enabled = False
        Me.btnDelete2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDelete2.Location = New System.Drawing.Point(125, 615)
        Me.btnDelete2.Name = "btnDelete2"
        Me.btnDelete2.Size = New System.Drawing.Size(113, 47)
        Me.btnDelete2.TabIndex = 371
        Me.btnDelete2.Text = "حذف"
        Me.btnDelete2.Visible = False
        '
        'Button15
        '
        Me.Button15.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Button15.Animated = True
        Me.Button15.BackColor = System.Drawing.Color.Transparent
        Me.Button15.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.BorderRadius = 10
        Me.Button15.BorderThickness = 1
        Me.Button15.FillColor = System.Drawing.Color.White
        Me.Button15.FillColor2 = System.Drawing.Color.White
        Me.Button15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button15.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button15.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_tag_96px1
        Me.Button15.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_tag_96px
        Me.Button15.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button15.ImageOffset = New System.Drawing.Point(-6, 0)
        Me.Button15.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button15.Location = New System.Drawing.Point(8, 438)
        Me.Button15.Name = "Button15"
        Me.Button15.Size = New System.Drawing.Size(113, 49)
        Me.Button15.TabIndex = 448
        Me.Button15.Text = "ازالة الخصومات" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F9]"
        Me.Button15.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button15.TextOffset = New System.Drawing.Point(6, 0)
        '
        'btnRevert1
        '
        Me.btnRevert1.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnRevert1.Animated = True
        Me.btnRevert1.BackColor = System.Drawing.Color.Transparent
        Me.btnRevert1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRevert1.FillColor = System.Drawing.Color.White
        Me.btnRevert1.FillColor2 = System.Drawing.Color.White
        Me.btnRevert1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRevert1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRevert1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnRevert1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRevert1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRevert1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnRevert1.Location = New System.Drawing.Point(12, 440)
        Me.btnRevert1.Name = "btnRevert1"
        Me.btnRevert1.Size = New System.Drawing.Size(113, 47)
        Me.btnRevert1.TabIndex = 391
        Me.btnRevert1.Text = "تحويل العملة "
        '
        'btnGetData2
        '
        Me.btnGetData2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnGetData2.Animated = True
        Me.btnGetData2.BackColor = System.Drawing.Color.Transparent
        Me.btnGetData2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData2.BorderRadius = 10
        Me.btnGetData2.BorderThickness = 1
        Me.btnGetData2.FillColor = System.Drawing.Color.White
        Me.btnGetData2.FillColor2 = System.Drawing.Color.White
        Me.btnGetData2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnGetData2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnGetData2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px1
        Me.btnGetData2.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px
        Me.btnGetData2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnGetData2.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnGetData2.Location = New System.Drawing.Point(359, 566)
        Me.btnGetData2.Name = "btnGetData2"
        Me.btnGetData2.Size = New System.Drawing.Size(113, 47)
        Me.btnGetData2.TabIndex = 376
        Me.btnGetData2.Text = "فواتير سابقة" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F6]"
        Me.btnGetData2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTADiscountReason
        '
        Me.txtTADiscountReason.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTADiscountReason.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTADiscountReason.Location = New System.Drawing.Point(231, 429)
        Me.txtTADiscountReason.Name = "txtTADiscountReason"
        Me.txtTADiscountReason.Size = New System.Drawing.Size(231, 26)
        Me.txtTADiscountReason.TabIndex = 451
        Me.txtTADiscountReason.Visible = False
        '
        'embid
        '
        Me.embid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.embid.AutoSize = True
        Me.embid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.embid.IsDerivedStyle = True
        Me.embid.Location = New System.Drawing.Point(415, 459)
        Me.embid.Name = "embid"
        Me.embid.Size = New System.Drawing.Size(59, 17)
        Me.embid.Style = MetroSet_UI.Enums.Style.Light
        Me.embid.StyleManager = Me.StyleManager1
        Me.embid.TabIndex = 467
        Me.embid.Text = "Label62"
        Me.embid.ThemeAuthor = "Narwin"
        Me.embid.ThemeName = "MetroLight"
        Me.embid.Visible = False
        '
        'TextBox6
        '
        Me.TextBox6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox6.Enabled = False
        Me.TextBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.Location = New System.Drawing.Point(316, 373)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(108, 26)
        Me.TextBox6.TabIndex = 462
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox6.Visible = False
        '
        'TabPage4
        '
        Me.TabPage4.BaseColor = System.Drawing.Color.White
        Me.TabPage4.Controls.Add(Me.Panel10)
        Me.TabPage4.Font = Nothing
        Me.TabPage4.ImageIndex = 0
        Me.TabPage4.ImageKey = Nothing
        Me.TabPage4.IsDerivedStyle = True
        Me.TabPage4.Location = New System.Drawing.Point(4, 39)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage4.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage4.StyleManager = Me.StyleManager1
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "تقسيط"
        Me.TabPage4.ThemeAuthor = "Narwin"
        Me.TabPage4.ThemeName = "MetroLite"
        Me.TabPage4.ToolTipText = Nothing
        '
        'Panel10
        '
        Me.Panel10.BackgroundColor = System.Drawing.Color.White
        Me.Panel10.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel10.BorderThickness = 1
        Me.Panel10.Controls.Add(Me.txtItemsHD)
        Me.Panel10.Controls.Add(Me.Button8)
        Me.Panel10.Controls.Add(Me.TableLayoutPanel5)
        Me.Panel10.Controls.Add(Me.lblPaymentMode2)
        Me.Panel10.Controls.Add(Me.Label28)
        Me.Panel10.Controls.Add(Me.btnChangeQty2)
        Me.Panel10.Controls.Add(Me.TableLayoutPanel4)
        Me.Panel10.Controls.Add(Me.Panel5)
        Me.Panel10.Controls.Add(Me.DataGridView4)
        Me.Panel10.Controls.Add(Me.lblBalance2)
        Me.Panel10.Controls.Add(Me.Label20)
        Me.Panel10.Controls.Add(Me.Panel4)
        Me.Panel10.Controls.Add(Me.flpCategoriesHD)
        Me.Panel10.Controls.Add(Me.flpItemsHD)
        Me.Panel10.Controls.Add(Me.btnNotes2)
        Me.Panel10.Controls.Add(Me.btnPrint3)
        Me.Panel10.Controls.Add(Me.btnGetData3)
        Me.Panel10.Controls.Add(Me.btnDelete3)
        Me.Panel10.Controls.Add(Me.btnNewBill3)
        Me.Panel10.Controls.Add(Me.btnSave3)
        Me.Panel10.Controls.Add(Me.btnCancel2)
        Me.Panel10.Controls.Add(Me.btnChangeRate2)
        Me.Panel10.Controls.Add(Me.btnPlus2)
        Me.Panel10.Controls.Add(Me.btnMinus2)
        Me.Panel10.Controls.Add(Me.Label11)
        Me.Panel10.Controls.Add(Me.lblBillNo2)
        Me.Panel10.Controls.Add(Me.btnPizza3)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel10.IsDerivedStyle = True
        Me.Panel10.Location = New System.Drawing.Point(0, 0)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(1003, 671)
        Me.Panel10.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel10.StyleManager = Me.StyleManager1
        Me.Panel10.TabIndex = 443
        Me.Panel10.ThemeAuthor = "Narwin"
        Me.Panel10.ThemeName = "MetroLight"
        '
        'txtItemsHD
        '
        Me.txtItemsHD.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemsHD.Location = New System.Drawing.Point(644, 8)
        Me.txtItemsHD.Name = "txtItemsHD"
        Me.txtItemsHD.Size = New System.Drawing.Size(247, 26)
        Me.txtItemsHD.TabIndex = 436
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.DarkViolet
        Me.Button8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button8.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button8.Location = New System.Drawing.Point(897, 8)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(99, 26)
        Me.Button8.TabIndex = 442
        Me.Button8.Text = "بحث"
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel5.ColumnCount = 1
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel5.Controls.Add(Me.btnCreditCustomer2, 0, 4)
        Me.TableLayoutPanel5.Controls.Add(Me.btnWallet2, 0, 3)
        Me.TableLayoutPanel5.Controls.Add(Me.btnCash2, 0, 0)
        Me.TableLayoutPanel5.Controls.Add(Me.btnCreditCard2, 0, 1)
        Me.TableLayoutPanel5.Controls.Add(Me.btnDebitCard2, 0, 2)
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(646, 516)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 5
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(121, 148)
        Me.TableLayoutPanel5.TabIndex = 395
        '
        'btnCreditCustomer2
        '
        Me.btnCreditCustomer2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCustomer2.BackColor = System.Drawing.Color.BlueViolet
        Me.btnCreditCustomer2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCreditCustomer2.Location = New System.Drawing.Point(3, 119)
        Me.btnCreditCustomer2.Name = "btnCreditCustomer2"
        Me.btnCreditCustomer2.Size = New System.Drawing.Size(115, 26)
        Me.btnCreditCustomer2.TabIndex = 371
        Me.btnCreditCustomer2.Text = "RPOS Card"
        Me.btnCreditCustomer2.Visible = False
        '
        'btnWallet2
        '
        Me.btnWallet2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWallet2.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnWallet2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWallet2.Location = New System.Drawing.Point(3, 90)
        Me.btnWallet2.Name = "btnWallet2"
        Me.btnWallet2.Size = New System.Drawing.Size(115, 23)
        Me.btnWallet2.TabIndex = 368
        Me.btnWallet2.Text = "محفظه"
        Me.btnWallet2.Visible = False
        '
        'btnCash2
        '
        Me.btnCash2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCash2.BackColor = System.Drawing.Color.MediumVioletRed
        Me.btnCash2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCash2.Location = New System.Drawing.Point(3, 3)
        Me.btnCash2.Name = "btnCash2"
        Me.btnCash2.Size = New System.Drawing.Size(115, 23)
        Me.btnCash2.TabIndex = 364
        Me.btnCash2.Text = "كاش"
        '
        'btnCreditCard2
        '
        Me.btnCreditCard2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCard2.BackColor = System.Drawing.Color.DarkMagenta
        Me.btnCreditCard2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCard2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCreditCard2.Location = New System.Drawing.Point(3, 32)
        Me.btnCreditCard2.Name = "btnCreditCard2"
        Me.btnCreditCard2.Size = New System.Drawing.Size(115, 23)
        Me.btnCreditCard2.TabIndex = 365
        Me.btnCreditCard2.Text = "بطاقة رصيد"
        '
        'btnDebitCard2
        '
        Me.btnDebitCard2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDebitCard2.BackColor = System.Drawing.Color.Indigo
        Me.btnDebitCard2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitCard2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDebitCard2.Location = New System.Drawing.Point(3, 61)
        Me.btnDebitCard2.Name = "btnDebitCard2"
        Me.btnDebitCard2.Size = New System.Drawing.Size(115, 23)
        Me.btnDebitCard2.TabIndex = 366
        Me.btnDebitCard2.Text = "بطاقة ائتمان"
        '
        'lblPaymentMode2
        '
        Me.lblPaymentMode2.AutoSize = True
        Me.lblPaymentMode2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode2.IsDerivedStyle = True
        Me.lblPaymentMode2.Location = New System.Drawing.Point(307, 7)
        Me.lblPaymentMode2.Name = "lblPaymentMode2"
        Me.lblPaymentMode2.Size = New System.Drawing.Size(0, 20)
        Me.lblPaymentMode2.Style = MetroSet_UI.Enums.Style.Light
        Me.lblPaymentMode2.StyleManager = Me.StyleManager1
        Me.lblPaymentMode2.TabIndex = 393
        Me.lblPaymentMode2.ThemeAuthor = "Narwin"
        Me.lblPaymentMode2.ThemeName = "MetroLight"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.IsDerivedStyle = True
        Me.Label28.Location = New System.Drawing.Point(168, 7)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(95, 20)
        Me.Label28.Style = MetroSet_UI.Enums.Style.Light
        Me.Label28.StyleManager = Me.StyleManager1
        Me.Label28.TabIndex = 392
        Me.Label28.Text = "طريقة الدفع : "
        Me.Label28.ThemeAuthor = "Narwin"
        Me.Label28.ThemeName = "MetroLight"
        '
        'btnChangeQty2
        '
        Me.btnChangeQty2.BackColor = System.Drawing.Color.SteelBlue
        Me.btnChangeQty2.Enabled = False
        Me.btnChangeQty2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeQty2.Location = New System.Drawing.Point(10, 334)
        Me.btnChangeQty2.Name = "btnChangeQty2"
        Me.btnChangeQty2.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeQty2.TabIndex = 389
        Me.btnChangeQty2.Text = "تغيير الكمية"
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel4.ColumnCount = 3
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel4.Controls.Add(Me.btnHDx, 2, 3)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD0, 1, 3)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHDComma, 0, 3)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD9, 2, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD8, 1, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD4, 0, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD6, 2, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD5, 1, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD7, 0, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD3, 2, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD1, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.btnHD2, 1, 0)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(771, 515)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 4
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(225, 148)
        Me.TableLayoutPanel4.TabIndex = 388
        '
        'btnHDx
        '
        Me.btnHDx.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHDx.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHDx.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHDx.ForeColor = System.Drawing.Color.White
        Me.btnHDx.Location = New System.Drawing.Point(152, 114)
        Me.btnHDx.Name = "btnHDx"
        Me.btnHDx.Size = New System.Drawing.Size(70, 31)
        Me.btnHDx.TabIndex = 18
        Me.btnHDx.Text = "x"
        '
        'btnHD0
        '
        Me.btnHD0.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD0.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD0.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD0.ForeColor = System.Drawing.Color.White
        Me.btnHD0.Location = New System.Drawing.Point(77, 114)
        Me.btnHD0.Name = "btnHD0"
        Me.btnHD0.Size = New System.Drawing.Size(69, 31)
        Me.btnHD0.TabIndex = 17
        Me.btnHD0.Text = "0"
        '
        'btnHDComma
        '
        Me.btnHDComma.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHDComma.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHDComma.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHDComma.ForeColor = System.Drawing.Color.White
        Me.btnHDComma.Location = New System.Drawing.Point(3, 114)
        Me.btnHDComma.Name = "btnHDComma"
        Me.btnHDComma.Size = New System.Drawing.Size(68, 31)
        Me.btnHDComma.TabIndex = 16
        Me.btnHDComma.Text = "."
        '
        'btnHD9
        '
        Me.btnHD9.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD9.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD9.ForeColor = System.Drawing.Color.White
        Me.btnHD9.Location = New System.Drawing.Point(152, 77)
        Me.btnHD9.Name = "btnHD9"
        Me.btnHD9.Size = New System.Drawing.Size(70, 31)
        Me.btnHD9.TabIndex = 15
        Me.btnHD9.Text = "9"
        '
        'btnHD8
        '
        Me.btnHD8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD8.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD8.ForeColor = System.Drawing.Color.White
        Me.btnHD8.Location = New System.Drawing.Point(77, 77)
        Me.btnHD8.Name = "btnHD8"
        Me.btnHD8.Size = New System.Drawing.Size(69, 31)
        Me.btnHD8.TabIndex = 14
        Me.btnHD8.Text = "8"
        '
        'btnHD4
        '
        Me.btnHD4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD4.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD4.ForeColor = System.Drawing.Color.White
        Me.btnHD4.Location = New System.Drawing.Point(3, 40)
        Me.btnHD4.Name = "btnHD4"
        Me.btnHD4.Size = New System.Drawing.Size(68, 31)
        Me.btnHD4.TabIndex = 30
        Me.btnHD4.Text = "4"
        '
        'btnHD6
        '
        Me.btnHD6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD6.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD6.ForeColor = System.Drawing.Color.White
        Me.btnHD6.Location = New System.Drawing.Point(152, 40)
        Me.btnHD6.Name = "btnHD6"
        Me.btnHD6.Size = New System.Drawing.Size(70, 31)
        Me.btnHD6.TabIndex = 12
        Me.btnHD6.Text = "6"
        '
        'btnHD5
        '
        Me.btnHD5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD5.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD5.ForeColor = System.Drawing.Color.White
        Me.btnHD5.Location = New System.Drawing.Point(77, 40)
        Me.btnHD5.Name = "btnHD5"
        Me.btnHD5.Size = New System.Drawing.Size(69, 31)
        Me.btnHD5.TabIndex = 11
        Me.btnHD5.Text = "5"
        '
        'btnHD7
        '
        Me.btnHD7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD7.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD7.ForeColor = System.Drawing.Color.White
        Me.btnHD7.Location = New System.Drawing.Point(3, 77)
        Me.btnHD7.Name = "btnHD7"
        Me.btnHD7.Size = New System.Drawing.Size(68, 31)
        Me.btnHD7.TabIndex = 13
        Me.btnHD7.Text = "7"
        '
        'btnHD3
        '
        Me.btnHD3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD3.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD3.ForeColor = System.Drawing.Color.White
        Me.btnHD3.Location = New System.Drawing.Point(152, 3)
        Me.btnHD3.Name = "btnHD3"
        Me.btnHD3.Size = New System.Drawing.Size(70, 31)
        Me.btnHD3.TabIndex = 9
        Me.btnHD3.Text = "3"
        '
        'btnHD1
        '
        Me.btnHD1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD1.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD1.ForeColor = System.Drawing.Color.White
        Me.btnHD1.Location = New System.Drawing.Point(3, 3)
        Me.btnHD1.Name = "btnHD1"
        Me.btnHD1.Size = New System.Drawing.Size(68, 31)
        Me.btnHD1.TabIndex = 7
        Me.btnHD1.Text = "1"
        '
        'btnHD2
        '
        Me.btnHD2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHD2.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHD2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD2.ForeColor = System.Drawing.Color.White
        Me.btnHD2.Location = New System.Drawing.Point(77, 3)
        Me.btnHD2.Name = "btnHD2"
        Me.btnHD2.Size = New System.Drawing.Size(69, 31)
        Me.btnHD2.TabIndex = 8
        Me.btnHD2.Text = "2"
        '
        'Panel5
        '
        Me.Panel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel5.BackColor = System.Drawing.Color.Transparent
        Me.Panel5.BackgroundColor = System.Drawing.Color.White
        Me.Panel5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel5.BorderThickness = 1
        Me.Panel5.Controls.Add(Me.Label54)
        Me.Panel5.Controls.Add(Me.TextBox8)
        Me.Panel5.Controls.Add(Me.Panel12)
        Me.Panel5.Controls.Add(Me.DateTimePicker1)
        Me.Panel5.Controls.Add(Me.Label48)
        Me.Panel5.Controls.Add(Me.TextBox2)
        Me.Panel5.Controls.Add(Me.Button5)
        Me.Panel5.Controls.Add(Me.txtHDDiscountPer)
        Me.Panel5.Controls.Add(Me.Label43)
        Me.Panel5.Controls.Add(Me.Label44)
        Me.Panel5.Controls.Add(Me.txtSubTotal)
        Me.Panel5.Controls.Add(Me.txtGrandTotal2)
        Me.Panel5.Controls.Add(Me.Label19)
        Me.Panel5.Controls.Add(Me.Label21)
        Me.Panel5.Controls.Add(Me.Label22)
        Me.Panel5.IsDerivedStyle = True
        Me.Panel5.Location = New System.Drawing.Point(644, 295)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(352, 201)
        Me.Panel5.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel5.StyleManager = Me.StyleManager1
        Me.Panel5.TabIndex = 387
        Me.Panel5.ThemeAuthor = "Narwin"
        Me.Panel5.ThemeName = "MetroLight"
        '
        'Label54
        '
        Me.Label54.AutoSize = True
        Me.Label54.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label54.IsDerivedStyle = True
        Me.Label54.Location = New System.Drawing.Point(256, 144)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(92, 17)
        Me.Label54.Style = MetroSet_UI.Enums.Style.Light
        Me.Label54.StyleManager = Nothing
        Me.Label54.TabIndex = 449
        Me.Label54.Text = "الدفعة المقدمة"
        Me.Label54.ThemeAuthor = "Narwin"
        Me.Label54.ThemeName = "MetroLite"
        '
        'TextBox8
        '
        Me.TextBox8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox8.Location = New System.Drawing.Point(249, 164)
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Size = New System.Drawing.Size(97, 26)
        Me.TextBox8.TabIndex = 448
        Me.TextBox8.Text = "0"
        Me.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel12
        '
        Me.Panel12.BackgroundColor = System.Drawing.Color.White
        Me.Panel12.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel12.BorderThickness = 1
        Me.Panel12.Controls.Add(Me.Label49)
        Me.Panel12.Controls.Add(Me.TextBox3)
        Me.Panel12.IsDerivedStyle = True
        Me.Panel12.Location = New System.Drawing.Point(3, 161)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(243, 33)
        Me.Panel12.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel12.StyleManager = Nothing
        Me.Panel12.TabIndex = 447
        Me.Panel12.ThemeAuthor = "Narwin"
        Me.Panel12.ThemeName = "MetroLite"
        Me.Panel12.Visible = False
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label49.IsDerivedStyle = True
        Me.Label49.Location = New System.Drawing.Point(3, 8)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(134, 17)
        Me.Label49.Style = MetroSet_UI.Enums.Style.Light
        Me.Label49.StyleManager = Nothing
        Me.Label49.TabIndex = 446
        Me.Label49.Text = "فرق مرات الدفع بالايام :"
        Me.Label49.ThemeAuthor = "Narwin"
        Me.Label49.ThemeName = "MetroLite"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(143, 3)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(97, 23)
        Me.TextBox3.TabIndex = 0
        Me.TextBox3.Text = "0"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(126, 34)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(221, 23)
        Me.DateTimePicker1.TabIndex = 446
        '
        'Label48
        '
        Me.Label48.AutoSize = True
        Me.Label48.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label48.IsDerivedStyle = True
        Me.Label48.Location = New System.Drawing.Point(3, 128)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(89, 17)
        Me.Label48.Style = MetroSet_UI.Enums.Style.Light
        Me.Label48.StyleManager = Nothing
        Me.Label48.TabIndex = 445
        Me.Label48.Text = "عدد الدفعات : "
        Me.Label48.ThemeAuthor = "Narwin"
        Me.Label48.ThemeName = "MetroLite"
        '
        'TextBox2
        '
        Me.TextBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(126, 123)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(97, 26)
        Me.TextBox2.TabIndex = 444
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button5
        '
        Me.Button5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.BackColor = System.Drawing.Color.MediumVioletRed
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button5.Location = New System.Drawing.Point(251, 5)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(96, 23)
        Me.Button5.TabIndex = 443
        Me.Button5.Text = "خصم"
        '
        'txtHDDiscountPer
        '
        Me.txtHDDiscountPer.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtHDDiscountPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHDDiscountPer.Location = New System.Drawing.Point(126, 5)
        Me.txtHDDiscountPer.Name = "txtHDDiscountPer"
        Me.txtHDDiscountPer.Size = New System.Drawing.Size(97, 26)
        Me.txtHDDiscountPer.TabIndex = 0
        Me.txtHDDiscountPer.Text = "0.00"
        Me.txtHDDiscountPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label43.IsDerivedStyle = True
        Me.Label43.Location = New System.Drawing.Point(4, 34)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(96, 17)
        Me.Label43.Style = MetroSet_UI.Enums.Style.Light
        Me.Label43.StyleManager = Nothing
        Me.Label43.TabIndex = 356
        Me.Label43.Text = "تاريخ اول دفعه: "
        Me.Label43.ThemeAuthor = "Narwin"
        Me.Label43.ThemeName = "MetroLite"
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.IsDerivedStyle = True
        Me.Label44.Location = New System.Drawing.Point(4, 5)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(63, 17)
        Me.Label44.Style = MetroSet_UI.Enums.Style.Light
        Me.Label44.StyleManager = Nothing
        Me.Label44.TabIndex = 355
        Me.Label44.Text = "خصم % : "
        Me.Label44.ThemeAuthor = "Narwin"
        Me.Label44.ThemeName = "MetroLite"
        '
        'txtSubTotal
        '
        Me.txtSubTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(126, 63)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.ReadOnly = True
        Me.txtSubTotal.Size = New System.Drawing.Size(97, 26)
        Me.txtSubTotal.TabIndex = 2
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtGrandTotal2
        '
        Me.txtGrandTotal2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal2.Location = New System.Drawing.Point(229, 90)
        Me.txtGrandTotal2.Name = "txtGrandTotal2"
        Me.txtGrandTotal2.ReadOnly = True
        Me.txtGrandTotal2.Size = New System.Drawing.Size(118, 26)
        Me.txtGrandTotal2.TabIndex = 4
        Me.txtGrandTotal2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.IsDerivedStyle = True
        Me.Label19.Location = New System.Drawing.Point(229, 68)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(98, 17)
        Me.Label19.Style = MetroSet_UI.Enums.Style.Light
        Me.Label19.StyleManager = Nothing
        Me.Label19.TabIndex = 346
        Me.Label19.Text = "المجموع الكلى : "
        Me.Label19.ThemeAuthor = "Narwin"
        Me.Label19.ThemeName = "MetroLite"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.IsDerivedStyle = True
        Me.Label21.Location = New System.Drawing.Point(1, 63)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(106, 17)
        Me.Label21.Style = MetroSet_UI.Enums.Style.Light
        Me.Label21.StyleManager = Nothing
        Me.Label21.TabIndex = 344
        Me.Label21.Text = "المجموع الفرعى : "
        Me.Label21.ThemeAuthor = "Narwin"
        Me.Label21.ThemeName = "MetroLite"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.IsDerivedStyle = True
        Me.Label22.Location = New System.Drawing.Point(4, 90)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(97, 17)
        Me.Label22.Style = MetroSet_UI.Enums.Style.Light
        Me.Label22.StyleManager = Nothing
        Me.Label22.TabIndex = 345
        Me.Label22.Text = "رسوم التقسيط : "
        Me.Label22.ThemeAuthor = "Narwin"
        Me.Label22.ThemeName = "MetroLite"
        '
        'DataGridView4
        '
        Me.DataGridView4.AllowUserToAddRows = False
        Me.DataGridView4.AllowUserToDeleteRows = False
        DataGridViewCellStyle39.BackColor = System.Drawing.Color.FloralWhite
        Me.DataGridView4.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle39
        Me.DataGridView4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DataGridView4.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView4.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle40.BackColor = System.Drawing.Color.DeepSkyBlue
        DataGridViewCellStyle40.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle40.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle40.SelectionBackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle40.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle40.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView4.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle40
        Me.DataGridView4.ColumnHeadersHeight = 24
        Me.DataGridView4.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn29, Me.DataGridViewTextBoxColumn30, Me.DataGridViewTextBoxColumn31, Me.DataGridViewTextBoxColumn32, Me.Column23, Me.Column24, Me.DataGridViewTextBoxColumn33, Me.Column15, Me.Column28, Me.Column34})
        Me.DataGridView4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DataGridView4.EnableHeadersVisualStyles = False
        Me.DataGridView4.GridColor = System.Drawing.Color.White
        Me.DataGridView4.Location = New System.Drawing.Point(129, 173)
        Me.DataGridView4.MultiSelect = False
        Me.DataGridView4.Name = "DataGridView4"
        Me.DataGridView4.ReadOnly = True
        Me.DataGridView4.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle53.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle53.BackColor = System.Drawing.Color.LightSeaGreen
        DataGridViewCellStyle53.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle53.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle53.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle53.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle53.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView4.RowHeadersDefaultCellStyle = DataGridViewCellStyle53
        Me.DataGridView4.RowHeadersVisible = False
        Me.DataGridView4.RowHeadersWidth = 25
        Me.DataGridView4.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle54.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle54.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle54.SelectionBackColor = System.Drawing.Color.MediumTurquoise
        DataGridViewCellStyle54.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView4.RowsDefaultCellStyle = DataGridViewCellStyle54
        Me.DataGridView4.RowTemplate.Height = 60
        Me.DataGridView4.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridView4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView4.Size = New System.Drawing.Size(359, 368)
        Me.DataGridView4.TabIndex = 386
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.HeaderText = "اسم المنتج"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        Me.DataGridViewTextBoxColumn23.Width = 150
        '
        'DataGridViewTextBoxColumn24
        '
        DataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn24.DefaultCellStyle = DataGridViewCellStyle41
        Me.DataGridViewTextBoxColumn24.HeaderText = "السعر"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'DataGridViewTextBoxColumn25
        '
        DataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn25.DefaultCellStyle = DataGridViewCellStyle42
        Me.DataGridViewTextBoxColumn25.HeaderText = "الكمية"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        DataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn26.DefaultCellStyle = DataGridViewCellStyle43
        Me.DataGridViewTextBoxColumn26.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        DataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn27.DefaultCellStyle = DataGridViewCellStyle44
        Me.DataGridViewTextBoxColumn27.HeaderText = "Discount %"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        DataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn28.DefaultCellStyle = DataGridViewCellStyle45
        Me.DataGridViewTextBoxColumn28.HeaderText = "Discount"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewTextBoxColumn29
        '
        DataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn29.DefaultCellStyle = DataGridViewCellStyle46
        Me.DataGridViewTextBoxColumn29.HeaderText = "ST %"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        Me.DataGridViewTextBoxColumn29.Visible = False
        '
        'DataGridViewTextBoxColumn30
        '
        DataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn30.DefaultCellStyle = DataGridViewCellStyle47
        Me.DataGridViewTextBoxColumn30.HeaderText = "ST Amount"
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.ReadOnly = True
        Me.DataGridViewTextBoxColumn30.Visible = False
        '
        'DataGridViewTextBoxColumn31
        '
        DataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn31.DefaultCellStyle = DataGridViewCellStyle48
        Me.DataGridViewTextBoxColumn31.HeaderText = "HST %"
        Me.DataGridViewTextBoxColumn31.Name = "DataGridViewTextBoxColumn31"
        Me.DataGridViewTextBoxColumn31.ReadOnly = True
        '
        'DataGridViewTextBoxColumn32
        '
        DataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn32.DefaultCellStyle = DataGridViewCellStyle49
        Me.DataGridViewTextBoxColumn32.HeaderText = "HST Amt"
        Me.DataGridViewTextBoxColumn32.Name = "DataGridViewTextBoxColumn32"
        Me.DataGridViewTextBoxColumn32.ReadOnly = True
        '
        'Column23
        '
        DataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column23.DefaultCellStyle = DataGridViewCellStyle50
        Me.Column23.HeaderText = "SC %"
        Me.Column23.Name = "Column23"
        Me.Column23.ReadOnly = True
        Me.Column23.Visible = False
        '
        'Column24
        '
        DataGridViewCellStyle51.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column24.DefaultCellStyle = DataGridViewCellStyle51
        Me.Column24.HeaderText = "SC Amount"
        Me.Column24.Name = "Column24"
        Me.Column24.ReadOnly = True
        Me.Column24.Visible = False
        '
        'DataGridViewTextBoxColumn33
        '
        DataGridViewCellStyle52.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn33.DefaultCellStyle = DataGridViewCellStyle52
        Me.DataGridViewTextBoxColumn33.HeaderText = "Total Amt."
        Me.DataGridViewTextBoxColumn33.Name = "DataGridViewTextBoxColumn33"
        Me.DataGridViewTextBoxColumn33.ReadOnly = True
        '
        'Column15
        '
        Me.Column15.HeaderText = "Notes"
        Me.Column15.Name = "Column15"
        Me.Column15.ReadOnly = True
        '
        'Column28
        '
        Me.Column28.HeaderText = "TempDesc"
        Me.Column28.Name = "Column28"
        Me.Column28.ReadOnly = True
        Me.Column28.Visible = False
        '
        'Column34
        '
        Me.Column34.HeaderText = "Category"
        Me.Column34.Name = "Column34"
        Me.Column34.ReadOnly = True
        Me.Column34.Visible = False
        '
        'lblBalance2
        '
        Me.lblBalance2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblBalance2.AutoSize = True
        Me.lblBalance2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance2.IsDerivedStyle = True
        Me.lblBalance2.Location = New System.Drawing.Point(214, 544)
        Me.lblBalance2.Name = "lblBalance2"
        Me.lblBalance2.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance2.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBalance2.StyleManager = Me.StyleManager1
        Me.lblBalance2.TabIndex = 385
        Me.lblBalance2.Text = "0.00"
        Me.lblBalance2.ThemeAuthor = "Narwin"
        Me.lblBalance2.ThemeName = "MetroLight"
        '
        'Label20
        '
        Me.Label20.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.IsDerivedStyle = True
        Me.Label20.Location = New System.Drawing.Point(129, 543)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(68, 20)
        Me.Label20.Style = MetroSet_UI.Enums.Style.Light
        Me.Label20.StyleManager = Me.StyleManager1
        Me.Label20.TabIndex = 384
        Me.Label20.Text = "الرصيد : "
        Me.Label20.ThemeAuthor = "Narwin"
        Me.Label20.ThemeName = "MetroLight"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Transparent
        Me.Panel4.BackgroundColor = System.Drawing.Color.White
        Me.Panel4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel4.BorderThickness = 1
        Me.Panel4.Controls.Add(Me.TextBox1)
        Me.Panel4.Controls.Add(Me.Label38)
        Me.Panel4.Controls.Add(Me.btnSelection)
        Me.Panel4.Controls.Add(Me.txtCustomerName)
        Me.Panel4.Controls.Add(Me.txtContactNo)
        Me.Panel4.Controls.Add(Me.Label16)
        Me.Panel4.Controls.Add(Me.Label17)
        Me.Panel4.Controls.Add(Me.Label18)
        Me.Panel4.Controls.Add(Me.txtAddress)
        Me.Panel4.Controls.Add(Me.Label42)
        Me.Panel4.IsDerivedStyle = True
        Me.Panel4.Location = New System.Drawing.Point(10, 34)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(481, 132)
        Me.Panel4.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel4.StyleManager = Me.StyleManager1
        Me.Panel4.TabIndex = 1
        Me.Panel4.ThemeAuthor = "Narwin"
        Me.Panel4.ThemeName = "MetroLight"
        '
        'TextBox1
        '
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(179, 101)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(297, 26)
        Me.TextBox1.TabIndex = 347
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.IsDerivedStyle = True
        Me.Label38.Location = New System.Drawing.Point(16, 61)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(85, 18)
        Me.Label38.Style = MetroSet_UI.Enums.Style.Light
        Me.Label38.StyleManager = Nothing
        Me.Label38.TabIndex = 348
        Me.Label38.Text = "رقم موبايل : "
        Me.Label38.ThemeAuthor = "Narwin"
        Me.Label38.ThemeName = "MetroLite"
        '
        'btnSelection
        '
        Me.btnSelection.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnSelection.ForeColor = System.Drawing.Color.White
        Me.btnSelection.Location = New System.Drawing.Point(434, 5)
        Me.btnSelection.Name = "btnSelection"
        Me.btnSelection.Size = New System.Drawing.Size(42, 32)
        Me.btnSelection.TabIndex = 3
        Me.btnSelection.Text = "..."
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Enabled = False
        Me.txtCustomerName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomerName.Location = New System.Drawing.Point(179, 8)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(247, 26)
        Me.txtCustomerName.TabIndex = 0
        '
        'txtContactNo
        '
        Me.txtContactNo.Enabled = False
        Me.txtContactNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContactNo.Location = New System.Drawing.Point(179, 70)
        Me.txtContactNo.Name = "txtContactNo"
        Me.txtContactNo.Size = New System.Drawing.Size(297, 26)
        Me.txtContactNo.TabIndex = 2
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.IsDerivedStyle = True
        Me.Label16.Location = New System.Drawing.Point(16, 101)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(94, 18)
        Me.Label16.Style = MetroSet_UI.Enums.Style.Light
        Me.Label16.StyleManager = Nothing
        Me.Label16.TabIndex = 346
        Me.Label16.Text = "الرقم القومى : "
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label16.ThemeAuthor = "Narwin"
        Me.Label16.ThemeName = "MetroLite"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.IsDerivedStyle = True
        Me.Label17.Location = New System.Drawing.Point(16, 8)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(86, 18)
        Me.Label17.Style = MetroSet_UI.Enums.Style.Light
        Me.Label17.StyleManager = Nothing
        Me.Label17.TabIndex = 344
        Me.Label17.Text = "اسم العميل : "
        Me.Label17.ThemeAuthor = "Narwin"
        Me.Label17.ThemeName = "MetroLite"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.IsDerivedStyle = True
        Me.Label18.Location = New System.Drawing.Point(36, 40)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(65, 18)
        Me.Label18.Style = MetroSet_UI.Enums.Style.Light
        Me.Label18.StyleManager = Nothing
        Me.Label18.TabIndex = 345
        Me.Label18.Text = "العنوان : "
        Me.Label18.ThemeAuthor = "Narwin"
        Me.Label18.ThemeName = "MetroLite"
        '
        'txtAddress
        '
        Me.txtAddress.Enabled = False
        Me.txtAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(179, 40)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(297, 26)
        Me.txtAddress.TabIndex = 1
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.IsDerivedStyle = True
        Me.Label42.Location = New System.Drawing.Point(28, 83)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(65, 18)
        Me.Label42.Style = MetroSet_UI.Enums.Style.Light
        Me.Label42.StyleManager = Nothing
        Me.Label42.TabIndex = 349
        Me.Label42.Text = "العنوان : "
        Me.Label42.ThemeAuthor = "Narwin"
        Me.Label42.ThemeName = "MetroLite"
        Me.Label42.Visible = False
        '
        'flpCategoriesHD
        '
        Me.flpCategoriesHD.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpCategoriesHD.Location = New System.Drawing.Point(497, 7)
        Me.flpCategoriesHD.Name = "flpCategoriesHD"
        Me.flpCategoriesHD.Size = New System.Drawing.Size(142, 657)
        Me.flpCategoriesHD.TabIndex = 377
        '
        'flpItemsHD
        '
        Me.flpItemsHD.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpItemsHD.Location = New System.Drawing.Point(644, 39)
        Me.flpItemsHD.Name = "flpItemsHD"
        Me.flpItemsHD.Size = New System.Drawing.Size(352, 250)
        Me.flpItemsHD.TabIndex = 376
        '
        'btnNotes2
        '
        Me.btnNotes2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnNotes2.BackColor = System.Drawing.Color.Teal
        Me.btnNotes2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNotes2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNotes2.Location = New System.Drawing.Point(253, 565)
        Me.btnNotes2.Name = "btnNotes2"
        Me.btnNotes2.Size = New System.Drawing.Size(116, 47)
        Me.btnNotes2.TabIndex = 374
        Me.btnNotes2.Text = "ملاحظات الفاتورة"
        '
        'btnPrint3
        '
        Me.btnPrint3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPrint3.BackColor = System.Drawing.Color.Crimson
        Me.btnPrint3.Enabled = False
        Me.btnPrint3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPrint3.Location = New System.Drawing.Point(372, 565)
        Me.btnPrint3.Name = "btnPrint3"
        Me.btnPrint3.Size = New System.Drawing.Size(116, 47)
        Me.btnPrint3.TabIndex = 373
        Me.btnPrint3.Text = "طباعه"
        '
        'btnGetData3
        '
        Me.btnGetData3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnGetData3.BackColor = System.Drawing.Color.SeaGreen
        Me.btnGetData3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnGetData3.Location = New System.Drawing.Point(253, 616)
        Me.btnGetData3.Name = "btnGetData3"
        Me.btnGetData3.Size = New System.Drawing.Size(116, 47)
        Me.btnGetData3.TabIndex = 372
        Me.btnGetData3.Text = "&الحصول على معلومات"
        '
        'btnDelete3
        '
        Me.btnDelete3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete3.BackColor = System.Drawing.Color.SlateBlue
        Me.btnDelete3.Enabled = False
        Me.btnDelete3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDelete3.Location = New System.Drawing.Point(132, 616)
        Me.btnDelete3.Name = "btnDelete3"
        Me.btnDelete3.Size = New System.Drawing.Size(116, 47)
        Me.btnDelete3.TabIndex = 369
        Me.btnDelete3.Text = "مسح"
        '
        'btnNewBill3
        '
        Me.btnNewBill3.BackColor = System.Drawing.Color.DeepPink
        Me.btnNewBill3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewBill3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNewBill3.Location = New System.Drawing.Point(10, 387)
        Me.btnNewBill3.Name = "btnNewBill3"
        Me.btnNewBill3.Size = New System.Drawing.Size(116, 47)
        Me.btnNewBill3.TabIndex = 371
        Me.btnNewBill3.Text = "فاتورة جديده"
        '
        'btnSave3
        '
        Me.btnSave3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave3.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnSave3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSave3.Location = New System.Drawing.Point(133, 565)
        Me.btnSave3.Name = "btnSave3"
        Me.btnSave3.Size = New System.Drawing.Size(116, 47)
        Me.btnSave3.TabIndex = 368
        Me.btnSave3.Text = "حفظ + طباعه"
        '
        'btnCancel2
        '
        Me.btnCancel2.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnCancel2.Enabled = False
        Me.btnCancel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCancel2.Location = New System.Drawing.Point(10, 280)
        Me.btnCancel2.Name = "btnCancel2"
        Me.btnCancel2.Size = New System.Drawing.Size(116, 47)
        Me.btnCancel2.TabIndex = 45
        Me.btnCancel2.Text = "الغاء"
        '
        'btnChangeRate2
        '
        Me.btnChangeRate2.BackColor = System.Drawing.Color.BlueViolet
        Me.btnChangeRate2.Enabled = False
        Me.btnChangeRate2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeRate2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeRate2.Location = New System.Drawing.Point(10, 333)
        Me.btnChangeRate2.Name = "btnChangeRate2"
        Me.btnChangeRate2.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeRate2.TabIndex = 44
        Me.btnChangeRate2.Text = "تغيير السعر"
        Me.btnChangeRate2.Visible = False
        '
        'btnPlus2
        '
        Me.btnPlus2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlus2.Enabled = False
        Me.btnPlus2.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlus2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPlus2.Location = New System.Drawing.Point(10, 174)
        Me.btnPlus2.Name = "btnPlus2"
        Me.btnPlus2.Size = New System.Drawing.Size(40, 50)
        Me.btnPlus2.TabIndex = 41
        Me.btnPlus2.Text = "+"
        '
        'btnMinus2
        '
        Me.btnMinus2.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnMinus2.Enabled = False
        Me.btnMinus2.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinus2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnMinus2.Location = New System.Drawing.Point(10, 227)
        Me.btnMinus2.Name = "btnMinus2"
        Me.btnMinus2.Size = New System.Drawing.Size(116, 47)
        Me.btnMinus2.TabIndex = 42
        Me.btnMinus2.Text = "-"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.IsDerivedStyle = True
        Me.Label11.Location = New System.Drawing.Point(6, 7)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 20)
        Me.Label11.Style = MetroSet_UI.Enums.Style.Light
        Me.Label11.StyleManager = Me.StyleManager1
        Me.Label11.TabIndex = 39
        Me.Label11.Text = "رقم الفاتورة. : "
        Me.Label11.ThemeAuthor = "Narwin"
        Me.Label11.ThemeName = "MetroLight"
        '
        'lblBillNo2
        '
        Me.lblBillNo2.AutoSize = True
        Me.lblBillNo2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillNo2.IsDerivedStyle = True
        Me.lblBillNo2.Location = New System.Drawing.Point(84, 7)
        Me.lblBillNo2.Name = "lblBillNo2"
        Me.lblBillNo2.Size = New System.Drawing.Size(73, 20)
        Me.lblBillNo2.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBillNo2.StyleManager = Me.StyleManager1
        Me.lblBillNo2.TabIndex = 40
        Me.lblBillNo2.Text = "lblBillNo"
        Me.lblBillNo2.ThemeAuthor = "Narwin"
        Me.lblBillNo2.ThemeName = "MetroLight"
        '
        'btnPizza3
        '
        Me.btnPizza3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPizza3.BackColor = System.Drawing.Color.SaddleBrown
        Me.btnPizza3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizza3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizza3.Location = New System.Drawing.Point(373, 565)
        Me.btnPizza3.Name = "btnPizza3"
        Me.btnPizza3.Size = New System.Drawing.Size(115, 47)
        Me.btnPizza3.TabIndex = 442
        Me.btnPizza3.Text = "بيتزا"
        Me.btnPizza3.Visible = False
        '
        'TabPage1
        '
        Me.TabPage1.BaseColor = System.Drawing.Color.White
        Me.TabPage1.Controls.Add(Me.btnDelete)
        Me.TabPage1.Controls.Add(Me.Button2)
        Me.TabPage1.Controls.Add(Me.btnSearch)
        Me.TabPage1.Controls.Add(Me.txtItemsKOT)
        Me.TabPage1.Controls.Add(Me.btnTables)
        Me.TabPage1.Controls.Add(Me.btnKOTUpdate)
        Me.TabPage1.Controls.Add(Me.btnOpenTickets)
        Me.TabPage1.Controls.Add(Me.GroupBox1)
        Me.TabPage1.Controls.Add(Me.btnChangeQty)
        Me.TabPage1.Controls.Add(Me.btnNotes)
        Me.TabPage1.Controls.Add(Me.btnGetData)
        Me.TabPage1.Controls.Add(Me.lblTableNo)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.lblTicketNo)
        Me.TabPage1.Controls.Add(Me.lblBalance)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.btnCancel)
        Me.TabPage1.Controls.Add(Me.flpItemsKOT)
        Me.TabPage1.Controls.Add(Me.flpCategoriesKOT)
        Me.TabPage1.Controls.Add(Me.DataGridView1)
        Me.TabPage1.Controls.Add(Me.btnNewTicket)
        Me.TabPage1.Controls.Add(Me.btnSave)
        Me.TabPage1.Controls.Add(Me.btnChangeTable)
        Me.TabPage1.Controls.Add(Me.btnChangeRate)
        Me.TabPage1.Controls.Add(Me.btnPlus)
        Me.TabPage1.Controls.Add(Me.btnMinus)
        Me.TabPage1.Controls.Add(Me.btnPizza1)
        Me.TabPage1.Controls.Add(Me.btnPrint)
        Me.TabPage1.Font = Nothing
        Me.TabPage1.ImageIndex = 0
        Me.TabPage1.ImageKey = Nothing
        Me.TabPage1.IsDerivedStyle = True
        Me.TabPage1.Location = New System.Drawing.Point(4, 39)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage1.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage1.StyleManager = Me.StyleManager1
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "اوردر طاولات"
        Me.TabPage1.ThemeAuthor = "Narwin"
        Me.TabPage1.ThemeName = "MetroLite"
        Me.TabPage1.ToolTipText = Nothing
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button2.Location = New System.Drawing.Point(368, 11)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(99, 26)
        Me.Button2.TabIndex = 441
        Me.Button2.Text = "Search"
        Me.Button2.Visible = False
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.DarkViolet
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSearch.Location = New System.Drawing.Point(900, 11)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(99, 26)
        Me.btnSearch.TabIndex = 396
        Me.btnSearch.Text = "بحث"
        '
        'txtItemsKOT
        '
        Me.txtItemsKOT.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemsKOT.Location = New System.Drawing.Point(649, 11)
        Me.txtItemsKOT.Name = "txtItemsKOT"
        Me.txtItemsKOT.Size = New System.Drawing.Size(247, 26)
        Me.txtItemsKOT.TabIndex = 393
        '
        'btnTables
        '
        Me.btnTables.BackColor = System.Drawing.Color.SpringGreen
        Me.btnTables.Enabled = False
        Me.btnTables.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnTables.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTables.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnTables.Location = New System.Drawing.Point(11, 482)
        Me.btnTables.Name = "btnTables"
        Me.btnTables.Size = New System.Drawing.Size(116, 47)
        Me.btnTables.TabIndex = 392
        Me.btnTables.Text = "الطاولة"
        '
        'btnKOTUpdate
        '
        Me.btnKOTUpdate.BackColor = System.Drawing.Color.SpringGreen
        Me.btnKOTUpdate.Enabled = False
        Me.btnKOTUpdate.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnKOTUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKOTUpdate.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnKOTUpdate.Location = New System.Drawing.Point(255, 535)
        Me.btnKOTUpdate.Name = "btnKOTUpdate"
        Me.btnKOTUpdate.Size = New System.Drawing.Size(116, 47)
        Me.btnKOTUpdate.TabIndex = 391
        Me.btnKOTUpdate.Text = "تعديل + طباعه"
        '
        'btnOpenTickets
        '
        Me.btnOpenTickets.BackColor = System.Drawing.Color.SpringGreen
        Me.btnOpenTickets.Enabled = False
        Me.btnOpenTickets.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnOpenTickets.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpenTickets.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnOpenTickets.Location = New System.Drawing.Point(10, 430)
        Me.btnOpenTickets.Name = "btnOpenTickets"
        Me.btnOpenTickets.Size = New System.Drawing.Size(116, 47)
        Me.btnOpenTickets.TabIndex = 390
        Me.btnOpenTickets.Text = "فتح اوردر"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblUserType)
        Me.GroupBox1.Controls.Add(Me.cmbGroup)
        Me.GroupBox1.Location = New System.Drawing.Point(14, 33)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(478, 77)
        Me.GroupBox1.TabIndex = 388
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "اسم العميل \اسم المجموعه"
        '
        'lblUserType
        '
        Me.lblUserType.AutoSize = True
        Me.lblUserType.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserType.IsDerivedStyle = True
        Me.lblUserType.Location = New System.Drawing.Point(191, -14)
        Me.lblUserType.Name = "lblUserType"
        Me.lblUserType.Size = New System.Drawing.Size(130, 37)
        Me.lblUserType.Style = MetroSet_UI.Enums.Style.Light
        Me.lblUserType.StyleManager = Me.StyleManager1
        Me.lblUserType.TabIndex = 324
        Me.lblUserType.Text = "UserType"
        Me.lblUserType.ThemeAuthor = "Narwin"
        Me.lblUserType.ThemeName = "MetroLight"
        Me.lblUserType.Visible = False
        '
        'cmbGroup
        '
        Me.cmbGroup.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGroup.FormattingEnabled = True
        Me.cmbGroup.Location = New System.Drawing.Point(12, 26)
        Me.cmbGroup.Name = "cmbGroup"
        Me.cmbGroup.Size = New System.Drawing.Size(449, 37)
        Me.cmbGroup.TabIndex = 387
        '
        'btnChangeQty
        '
        Me.btnChangeQty.BackColor = System.Drawing.Color.SpringGreen
        Me.btnChangeQty.Enabled = False
        Me.btnChangeQty.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnChangeQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeQty.Location = New System.Drawing.Point(11, 165)
        Me.btnChangeQty.Name = "btnChangeQty"
        Me.btnChangeQty.Size = New System.Drawing.Size(116, 49)
        Me.btnChangeQty.TabIndex = 385
        Me.btnChangeQty.Text = "تغيير الكميه"
        '
        'btnNotes
        '
        Me.btnNotes.BackColor = System.Drawing.Color.SpringGreen
        Me.btnNotes.Enabled = False
        Me.btnNotes.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnNotes.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNotes.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNotes.Location = New System.Drawing.Point(255, 588)
        Me.btnNotes.Name = "btnNotes"
        Me.btnNotes.Size = New System.Drawing.Size(116, 47)
        Me.btnNotes.TabIndex = 366
        Me.btnNotes.Text = "ملاحظات الأوردر"
        '
        'btnGetData
        '
        Me.btnGetData.BackColor = System.Drawing.Color.SpringGreen
        Me.btnGetData.Enabled = False
        Me.btnGetData.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnGetData.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnGetData.Location = New System.Drawing.Point(10, 535)
        Me.btnGetData.Name = "btnGetData"
        Me.btnGetData.Size = New System.Drawing.Size(116, 47)
        Me.btnGetData.TabIndex = 340
        Me.btnGetData.Text = "الحصول على بيانات"
        '
        'lblTableNo
        '
        Me.lblTableNo.AutoSize = True
        Me.lblTableNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTableNo.IsDerivedStyle = True
        Me.lblTableNo.Location = New System.Drawing.Point(305, 3)
        Me.lblTableNo.Name = "lblTableNo"
        Me.lblTableNo.Size = New System.Drawing.Size(0, 20)
        Me.lblTableNo.Style = MetroSet_UI.Enums.Style.Light
        Me.lblTableNo.StyleManager = Me.StyleManager1
        Me.lblTableNo.TabIndex = 38
        Me.lblTableNo.ThemeAuthor = "Narwin"
        Me.lblTableNo.ThemeName = "MetroLight"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.IsDerivedStyle = True
        Me.Label2.Location = New System.Drawing.Point(210, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(98, 20)
        Me.Label2.Style = MetroSet_UI.Enums.Style.Light
        Me.Label2.StyleManager = Me.StyleManager1
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "رقم الطاولة. : "
        Me.Label2.ThemeAuthor = "Narwin"
        Me.Label2.ThemeName = "MetroLight"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.IsDerivedStyle = True
        Me.Label5.Location = New System.Drawing.Point(8, 3)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 20)
        Me.Label5.Style = MetroSet_UI.Enums.Style.Light
        Me.Label5.StyleManager = Me.StyleManager1
        Me.Label5.TabIndex = 35
        Me.Label5.Text = "رقم الأوردر : "
        Me.Label5.ThemeAuthor = "Narwin"
        Me.Label5.ThemeName = "MetroLight"
        '
        'lblTicketNo
        '
        Me.lblTicketNo.AutoSize = True
        Me.lblTicketNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTicketNo.IsDerivedStyle = True
        Me.lblTicketNo.Location = New System.Drawing.Point(107, 3)
        Me.lblTicketNo.Name = "lblTicketNo"
        Me.lblTicketNo.Size = New System.Drawing.Size(97, 20)
        Me.lblTicketNo.Style = MetroSet_UI.Enums.Style.Light
        Me.lblTicketNo.StyleManager = Me.StyleManager1
        Me.lblTicketNo.TabIndex = 36
        Me.lblTicketNo.Text = "lblTicketNo"
        Me.lblTicketNo.ThemeAuthor = "Narwin"
        Me.lblTicketNo.ThemeName = "MetroLight"
        '
        'lblBalance
        '
        Me.lblBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblBalance.AutoSize = True
        Me.lblBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance.IsDerivedStyle = True
        Me.lblBalance.Location = New System.Drawing.Point(214, 544)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBalance.StyleManager = Me.StyleManager1
        Me.lblBalance.TabIndex = 34
        Me.lblBalance.Text = "0.00"
        Me.lblBalance.ThemeAuthor = "Narwin"
        Me.lblBalance.ThemeName = "MetroLight"
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.IsDerivedStyle = True
        Me.Label3.Location = New System.Drawing.Point(129, 543)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 20)
        Me.Label3.Style = MetroSet_UI.Enums.Style.Light
        Me.Label3.StyleManager = Me.StyleManager1
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Balance : "
        Me.Label3.ThemeAuthor = "Narwin"
        Me.Label3.ThemeName = "MetroLight"
        '
        'btnCancel
        '
        Me.btnCancel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(0, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(180, 45)
        Me.btnCancel.TabIndex = 442
        '
        'flpCategoriesKOT
        '
        Me.flpCategoriesKOT.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpCategoriesKOT.Location = New System.Drawing.Point(498, 10)
        Me.flpCategoriesKOT.Name = "flpCategoriesKOT"
        Me.flpCategoriesKOT.Size = New System.Drawing.Size(145, 652)
        Me.flpCategoriesKOT.TabIndex = 31
        '
        'btnNewTicket
        '
        Me.btnNewTicket.BackColor = System.Drawing.Color.SpringGreen
        Me.btnNewTicket.Enabled = False
        Me.btnNewTicket.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnNewTicket.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewTicket.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNewTicket.Location = New System.Drawing.Point(10, 377)
        Me.btnNewTicket.Name = "btnNewTicket"
        Me.btnNewTicket.Size = New System.Drawing.Size(116, 47)
        Me.btnNewTicket.TabIndex = 29
        Me.btnNewTicket.Text = "اوردر جديد"
        '
        'btnPizza1
        '
        Me.btnPizza1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPizza1.BackColor = System.Drawing.Color.SaddleBrown
        Me.btnPizza1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizza1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizza1.Location = New System.Drawing.Point(238, 337)
        Me.btnPizza1.Name = "btnPizza1"
        Me.btnPizza1.Size = New System.Drawing.Size(116, 47)
        Me.btnPizza1.TabIndex = 397
        Me.btnPizza1.Text = "بيتزا"
        Me.btnPizza1.Visible = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.BackColor = System.Drawing.Color.Crimson
        Me.btnPrint.Enabled = False
        Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPrint.Location = New System.Drawing.Point(271, 318)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(116, 47)
        Me.btnPrint.TabIndex = 365
        Me.btnPrint.Text = "طباعه"
        Me.btnPrint.Visible = False
        '
        'TabPage2
        '
        Me.TabPage2.BaseColor = System.Drawing.Color.White
        Me.TabPage2.Controls.Add(Me.Panel8)
        Me.TabPage2.Controls.Add(Me.lblPrintMode)
        Me.TabPage2.Font = Nothing
        Me.TabPage2.ImageIndex = 0
        Me.TabPage2.ImageKey = Nothing
        Me.TabPage2.IsDerivedStyle = True
        Me.TabPage2.Location = New System.Drawing.Point(4, 39)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage2.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage2.StyleManager = Me.StyleManager1
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "فواتير مفتوحة"
        Me.TabPage2.ThemeAuthor = "Narwin"
        Me.TabPage2.ThemeName = "MetroLite"
        Me.TabPage2.ToolTipText = Nothing
        '
        'Panel8
        '
        Me.Panel8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel8.BackgroundColor = System.Drawing.Color.White
        Me.Panel8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel8.BorderThickness = 1
        Me.Panel8.Controls.Add(Me.Guna2GradientButton5)
        Me.Panel8.Controls.Add(Me.Guna2GradientButton4)
        Me.Panel8.Controls.Add(Me.Guna2GradientButton3)
        Me.Panel8.Controls.Add(Me.Guna2GradientButton2)
        Me.Panel8.Controls.Add(Me.btnSwitch)
        Me.Panel8.Controls.Add(Me.Label73)
        Me.Panel8.Controls.Add(Me.TextBox14)
        Me.Panel8.Controls.Add(Me.Label71)
        Me.Panel8.Controls.Add(Me.Label9)
        Me.Panel8.Controls.Add(Me.Label72)
        Me.Panel8.Controls.Add(Me.Label64)
        Me.Panel8.Controls.Add(Me.empname)
        Me.Panel8.Controls.Add(Me.Label74)
        Me.Panel8.Controls.Add(Me.Label62)
        Me.Panel8.Controls.Add(Me.Label65)
        Me.Panel8.Controls.Add(Me.Button14)
        Me.Panel8.Controls.Add(Me.Panel6)
        Me.Panel8.Controls.Add(Me.Label67)
        Me.Panel8.Controls.Add(Me.Label70)
        Me.Panel8.Controls.Add(Me.Label68)
        Me.Panel8.Controls.Add(Me.Button7)
        Me.Panel8.Controls.Add(Me.Label69)
        Me.Panel8.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel8.Controls.Add(Me.custname1)
        Me.Panel8.Controls.Add(Me.custphone1)
        Me.Panel8.Controls.Add(Me.lblCurrencyValKOT)
        Me.Panel8.Controls.Add(Me.Label33)
        Me.Panel8.Controls.Add(Me.lblCurrencyKOT)
        Me.Panel8.Controls.Add(Me.txtKOTDiscPer)
        Me.Panel8.Controls.Add(Me.flpKOT)
        Me.Panel8.Controls.Add(Me.txtKOTDiscountReason)
        Me.Panel8.Controls.Add(Me.GroupBox2)
        Me.Panel8.Controls.Add(Me.txtChange)
        Me.Panel8.Controls.Add(Me.lblPaymentMode)
        Me.Panel8.Controls.Add(Me.Label8)
        Me.Panel8.Controls.Add(Me.Label24)
        Me.Panel8.Controls.Add(Me.Label6)
        Me.Panel8.Controls.Add(Me.DataGridView2)
        Me.Panel8.Controls.Add(Me.Label7)
        Me.Panel8.Controls.Add(Me.btnPrint1)
        Me.Panel8.Controls.Add(Me.txtCash)
        Me.Panel8.Controls.Add(Me.btnDelete1)
        Me.Panel8.Controls.Add(Me.btnNew1)
        Me.Panel8.Controls.Add(Me.btnSave1)
        Me.Panel8.Controls.Add(Me.pnlKOT)
        Me.Panel8.Controls.Add(Me.btnGetData1)
        Me.Panel8.Controls.Add(Me.lvTable)
        Me.Panel8.Controls.Add(Me.Label4)
        Me.Panel8.Controls.Add(Me.lblBillNo)
        Me.Panel8.Controls.Add(Me.txtGrandTotal)
        Me.Panel8.Controls.Add(Me.Label34)
        Me.Panel8.Controls.Add(Me.subtotal)
        Me.Panel8.IsDerivedStyle = True
        Me.Panel8.Location = New System.Drawing.Point(0, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(1003, 671)
        Me.Panel8.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel8.StyleManager = Me.StyleManager1
        Me.Panel8.TabIndex = 376
        Me.Panel8.ThemeAuthor = "Narwin"
        Me.Panel8.ThemeName = "MetroLight"
        '
        'Guna2GradientButton5
        '
        Me.Guna2GradientButton5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton5.Animated = True
        Me.Guna2GradientButton5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton5.BorderRadius = 10
        Me.Guna2GradientButton5.BorderThickness = 1
        Me.Guna2GradientButton5.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton5.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton5.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton5.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton5.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton5.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton5.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Guna2GradientButton5.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px2
        Me.Guna2GradientButton5.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton5.Location = New System.Drawing.Point(922, 54)
        Me.Guna2GradientButton5.Name = "Guna2GradientButton5"
        Me.Guna2GradientButton5.Size = New System.Drawing.Size(70, 24)
        Me.Guna2GradientButton5.TabIndex = 453
        Me.Guna2GradientButton5.Text = "0"
        Me.Guna2GradientButton5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2GradientButton4
        '
        Me.Guna2GradientButton4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton4.Animated = True
        Me.Guna2GradientButton4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton4.BorderRadius = 10
        Me.Guna2GradientButton4.BorderThickness = 1
        Me.Guna2GradientButton4.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton4.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton4.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton4.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton4.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton4.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton4.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Guna2GradientButton4.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px2
        Me.Guna2GradientButton4.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton4.Location = New System.Drawing.Point(896, 5)
        Me.Guna2GradientButton4.Name = "Guna2GradientButton4"
        Me.Guna2GradientButton4.Size = New System.Drawing.Size(70, 24)
        Me.Guna2GradientButton4.TabIndex = 452
        Me.Guna2GradientButton4.Text = "25"
        Me.Guna2GradientButton4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2GradientButton3
        '
        Me.Guna2GradientButton3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton3.Animated = True
        Me.Guna2GradientButton3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.BorderRadius = 10
        Me.Guna2GradientButton3.BorderThickness = 1
        Me.Guna2GradientButton3.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton3.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton3.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Guna2GradientButton3.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px2
        Me.Guna2GradientButton3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton3.Location = New System.Drawing.Point(823, 6)
        Me.Guna2GradientButton3.Name = "Guna2GradientButton3"
        Me.Guna2GradientButton3.Size = New System.Drawing.Size(70, 24)
        Me.Guna2GradientButton3.TabIndex = 451
        Me.Guna2GradientButton3.Text = "15"
        Me.Guna2GradientButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2GradientButton2
        '
        Me.Guna2GradientButton2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton2.Animated = True
        Me.Guna2GradientButton2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.BorderRadius = 10
        Me.Guna2GradientButton2.BorderThickness = 1
        Me.Guna2GradientButton2.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton2.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Guna2GradientButton2.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px2
        Me.Guna2GradientButton2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton2.Location = New System.Drawing.Point(749, 6)
        Me.Guna2GradientButton2.Name = "Guna2GradientButton2"
        Me.Guna2GradientButton2.Size = New System.Drawing.Size(70, 24)
        Me.Guna2GradientButton2.TabIndex = 450
        Me.Guna2GradientButton2.Text = "10"
        Me.Guna2GradientButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnSwitch
        '
        Me.btnSwitch.Animated = True
        Me.btnSwitch.BackColor = System.Drawing.Color.Transparent
        Me.btnSwitch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSwitch.BorderRadius = 10
        Me.btnSwitch.BorderThickness = 1
        Me.btnSwitch.Enabled = False
        Me.btnSwitch.FillColor = System.Drawing.Color.White
        Me.btnSwitch.FillColor2 = System.Drawing.Color.White
        Me.btnSwitch.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSwitch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSwitch.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnSwitch.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSwitch.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSwitch.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSwitch.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.change_96px
        Me.btnSwitch.Image = Global.ProFy_RPOS.My.Resources.Resources.change_96px1
        Me.btnSwitch.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSwitch.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSwitch.Location = New System.Drawing.Point(10, 410)
        Me.btnSwitch.Name = "btnSwitch"
        Me.btnSwitch.Size = New System.Drawing.Size(116, 47)
        Me.btnSwitch.TabIndex = 449
        Me.btnSwitch.Text = "تبديل الطاولة"
        Me.btnSwitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label73
        '
        Me.Label73.AutoSize = True
        Me.Label73.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label73.IsDerivedStyle = True
        Me.Label73.Location = New System.Drawing.Point(151, 107)
        Me.Label73.Name = "Label73"
        Me.Label73.Size = New System.Drawing.Size(81, 18)
        Me.Label73.Style = MetroSet_UI.Enums.Style.Light
        Me.Label73.StyleManager = Me.StyleManager1
        Me.Label73.TabIndex = 393
        Me.Label73.Text = "اسم البائع : "
        Me.Label73.ThemeAuthor = "Narwin"
        Me.Label73.ThemeName = "MetroLight"
        '
        'TextBox14
        '
        Me.TextBox14.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox14.Enabled = False
        Me.TextBox14.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox14.Location = New System.Drawing.Point(777, 86)
        Me.TextBox14.Name = "TextBox14"
        Me.TextBox14.Size = New System.Drawing.Size(134, 35)
        Me.TextBox14.TabIndex = 377
        Me.TextBox14.Text = "0.00"
        Me.TextBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label71
        '
        Me.Label71.AutoSize = True
        Me.Label71.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label71.IsDerivedStyle = True
        Me.Label71.Location = New System.Drawing.Point(157, 107)
        Me.Label71.Name = "Label71"
        Me.Label71.Size = New System.Drawing.Size(67, 17)
        Me.Label71.Style = MetroSet_UI.Enums.Style.Light
        Me.Label71.StyleManager = Me.StyleManager1
        Me.Label71.TabIndex = 391
        Me.Label71.Text = "اسم البائع: "
        Me.Label71.ThemeAuthor = "Narwin"
        Me.Label71.ThemeName = "MetroLight"
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.IsDerivedStyle = True
        Me.Label9.Location = New System.Drawing.Point(337, 462)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(19, 20)
        Me.Label9.Style = MetroSet_UI.Enums.Style.Light
        Me.Label9.StyleManager = Me.StyleManager1
        Me.Label9.TabIndex = 448
        Me.Label9.Text = "0"
        Me.Label9.ThemeAuthor = "Narwin"
        Me.Label9.ThemeName = "MetroLight"
        Me.Label9.Visible = False
        '
        'Label72
        '
        Me.Label72.AutoSize = True
        Me.Label72.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label72.IsDerivedStyle = True
        Me.Label72.Location = New System.Drawing.Point(287, 112)
        Me.Label72.Name = "Label72"
        Me.Label72.Size = New System.Drawing.Size(0, 18)
        Me.Label72.Style = MetroSet_UI.Enums.Style.Light
        Me.Label72.StyleManager = Me.StyleManager1
        Me.Label72.TabIndex = 389
        Me.Label72.ThemeAuthor = "Narwin"
        Me.Label72.ThemeName = "MetroLight"
        Me.Label72.Visible = False
        '
        'Label64
        '
        Me.Label64.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label64.AutoSize = True
        Me.Label64.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label64.IsDerivedStyle = True
        Me.Label64.Location = New System.Drawing.Point(656, 86)
        Me.Label64.Name = "Label64"
        Me.Label64.Size = New System.Drawing.Size(105, 20)
        Me.Label64.Style = MetroSet_UI.Enums.Style.Light
        Me.Label64.StyleManager = Me.StyleManager1
        Me.Label64.TabIndex = 378
        Me.Label64.Text = "الخصم النقدى : "
        Me.Label64.ThemeAuthor = "Narwin"
        Me.Label64.ThemeName = "MetroLight"
        '
        'empname
        '
        Me.empname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.empname.FormattingEnabled = True
        Me.empname.Location = New System.Drawing.Point(300, 102)
        Me.empname.Name = "empname"
        Me.empname.Size = New System.Drawing.Size(121, 24)
        Me.empname.TabIndex = 390
        '
        'Label74
        '
        Me.Label74.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label74.AutoSize = True
        Me.Label74.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label74.IsDerivedStyle = True
        Me.Label74.Location = New System.Drawing.Point(211, 462)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(98, 20)
        Me.Label74.Style = MetroSet_UI.Enums.Style.Light
        Me.Label74.StyleManager = Me.StyleManager1
        Me.Label74.TabIndex = 447
        Me.Label74.Text = "اجمالى الكمية :"
        Me.Label74.ThemeAuthor = "Narwin"
        Me.Label74.ThemeName = "MetroLight"
        Me.Label74.Visible = False
        '
        'Label62
        '
        Me.Label62.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label62.AutoSize = True
        Me.Label62.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label62.IsDerivedStyle = True
        Me.Label62.Location = New System.Drawing.Point(627, 213)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(134, 20)
        Me.Label62.Style = MetroSet_UI.Enums.Style.Light
        Me.Label62.StyleManager = Me.StyleManager1
        Me.Label62.TabIndex = 376
        Me.Label62.Text = "المبلغ قبل الخصم  :  "
        Me.Label62.ThemeAuthor = "Narwin"
        Me.Label62.ThemeName = "MetroLight"
        Me.Label62.Visible = False
        '
        'Label65
        '
        Me.Label65.AutoSize = True
        Me.Label65.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label65.IsDerivedStyle = True
        Me.Label65.Location = New System.Drawing.Point(156, 71)
        Me.Label65.Name = "Label65"
        Me.Label65.Size = New System.Drawing.Size(85, 18)
        Me.Label65.Style = MetroSet_UI.Enums.Style.Light
        Me.Label65.StyleManager = Me.StyleManager1
        Me.Label65.TabIndex = 348
        Me.Label65.Text = "رقم موبايل : "
        Me.Label65.ThemeAuthor = "Narwin"
        Me.Label65.ThemeName = "MetroLight"
        '
        'Button14
        '
        Me.Button14.Animated = True
        Me.Button14.BackColor = System.Drawing.Color.Transparent
        Me.Button14.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button14.BorderRadius = 10
        Me.Button14.BorderThickness = 1
        Me.Button14.FillColor = System.Drawing.Color.White
        Me.Button14.FillColor2 = System.Drawing.Color.White
        Me.Button14.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Button14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button14.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button14.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button14.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button14.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button14.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px1
        Me.Button14.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.Button14.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button14.Location = New System.Drawing.Point(429, 36)
        Me.Button14.Name = "Button14"
        Me.Button14.Size = New System.Drawing.Size(65, 32)
        Me.Button14.TabIndex = 3
        Me.Button14.Text = "..."
        Me.Button14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel6
        '
        Me.Panel6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel6.BackColor = System.Drawing.Color.Transparent
        Me.Panel6.BackgroundColor = System.Drawing.Color.White
        Me.Panel6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel6.BorderThickness = 1
        Me.Panel6.Controls.Add(Me.TextBox15)
        Me.Panel6.Controls.Add(Me.Label66)
        Me.Panel6.IsDerivedStyle = True
        Me.Panel6.Location = New System.Drawing.Point(750, 40)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(10, 39)
        Me.Panel6.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel6.StyleManager = Me.StyleManager1
        Me.Panel6.TabIndex = 443
        Me.Panel6.ThemeAuthor = "Narwin"
        Me.Panel6.ThemeName = "MetroLight"
        Me.Panel6.Visible = False
        '
        'TextBox15
        '
        Me.TextBox15.Enabled = False
        Me.TextBox15.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox15.Location = New System.Drawing.Point(179, 101)
        Me.TextBox15.Name = "TextBox15"
        Me.TextBox15.Size = New System.Drawing.Size(151, 26)
        Me.TextBox15.TabIndex = 347
        Me.TextBox15.Visible = False
        '
        'Label66
        '
        Me.Label66.AutoSize = True
        Me.Label66.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label66.IsDerivedStyle = True
        Me.Label66.Location = New System.Drawing.Point(16, 101)
        Me.Label66.Name = "Label66"
        Me.Label66.Size = New System.Drawing.Size(94, 18)
        Me.Label66.Style = MetroSet_UI.Enums.Style.Light
        Me.Label66.StyleManager = Nothing
        Me.Label66.TabIndex = 346
        Me.Label66.Text = "الرقم القومى : "
        Me.Label66.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label66.ThemeAuthor = "Narwin"
        Me.Label66.ThemeName = "MetroLite"
        Me.Label66.Visible = False
        '
        'subtotal
        '
        Me.subtotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.subtotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.subtotal.Location = New System.Drawing.Point(778, 213)
        Me.subtotal.Name = "subtotal"
        Me.subtotal.ReadOnly = True
        Me.subtotal.Size = New System.Drawing.Size(134, 35)
        Me.subtotal.TabIndex = 375
        Me.subtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.subtotal.Visible = False
        '
        'Label67
        '
        Me.Label67.AutoSize = True
        Me.Label67.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label67.IsDerivedStyle = True
        Me.Label67.Location = New System.Drawing.Point(157, 39)
        Me.Label67.Name = "Label67"
        Me.Label67.Size = New System.Drawing.Size(86, 18)
        Me.Label67.Style = MetroSet_UI.Enums.Style.Light
        Me.Label67.StyleManager = Me.StyleManager1
        Me.Label67.TabIndex = 344
        Me.Label67.Text = "اسم العميل : "
        Me.Label67.ThemeAuthor = "Narwin"
        Me.Label67.ThemeName = "MetroLight"
        '
        'Label70
        '
        Me.Label70.AutoSize = True
        Me.Label70.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label70.IsDerivedStyle = True
        Me.Label70.Location = New System.Drawing.Point(50, 125)
        Me.Label70.Name = "Label70"
        Me.Label70.Size = New System.Drawing.Size(59, 17)
        Me.Label70.Style = MetroSet_UI.Enums.Style.Light
        Me.Label70.StyleManager = Me.StyleManager1
        Me.Label70.TabIndex = 392
        Me.Label70.Text = "Label62"
        Me.Label70.ThemeAuthor = "Narwin"
        Me.Label70.ThemeName = "MetroLight"
        Me.Label70.Visible = False
        '
        'Label68
        '
        Me.Label68.AutoSize = True
        Me.Label68.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label68.IsDerivedStyle = True
        Me.Label68.Location = New System.Drawing.Point(157, 71)
        Me.Label68.Name = "Label68"
        Me.Label68.Size = New System.Drawing.Size(65, 18)
        Me.Label68.Style = MetroSet_UI.Enums.Style.Light
        Me.Label68.StyleManager = Me.StyleManager1
        Me.Label68.TabIndex = 345
        Me.Label68.Text = "العنوان : "
        Me.Label68.ThemeAuthor = "Narwin"
        Me.Label68.ThemeName = "MetroLight"
        Me.Label68.Visible = False
        '
        'Button7
        '
        Me.Button7.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button7.Animated = True
        Me.Button7.BackColor = System.Drawing.Color.Transparent
        Me.Button7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.BorderRadius = 10
        Me.Button7.BorderThickness = 1
        Me.Button7.FillColor = System.Drawing.Color.White
        Me.Button7.FillColor2 = System.Drawing.Color.White
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button7.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button7.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button7.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px2
        Me.Button7.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button7.Location = New System.Drawing.Point(673, 6)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(70, 24)
        Me.Button7.TabIndex = 374
        Me.Button7.Text = "5"
        Me.Button7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label69
        '
        Me.Label69.AutoSize = True
        Me.Label69.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label69.IsDerivedStyle = True
        Me.Label69.Location = New System.Drawing.Point(243, 84)
        Me.Label69.Name = "Label69"
        Me.Label69.Size = New System.Drawing.Size(0, 18)
        Me.Label69.Style = MetroSet_UI.Enums.Style.Light
        Me.Label69.StyleManager = Me.StyleManager1
        Me.Label69.TabIndex = 349
        Me.Label69.ThemeAuthor = "Narwin"
        Me.Label69.ThemeName = "MetroLight"
        Me.Label69.Visible = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel1.Controls.Add(Me.btn1f, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btn2f, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btn3f, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btn4f, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btn5f, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btn6f, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btn7f, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btn8f, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btn9f, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnDotf, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btn0f, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnXf, 2, 3)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(692, 332)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(311, 162)
        Me.TableLayoutPanel1.TabIndex = 374
        '
        'btn1f
        '
        Me.btn1f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn1f.Animated = True
        Me.btn1f.BackColor = System.Drawing.Color.Transparent
        Me.btn1f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn1f.BorderRadius = 10
        Me.btn1f.BorderThickness = 1
        Me.btn1f.FillColor = System.Drawing.Color.White
        Me.btn1f.FillColor2 = System.Drawing.Color.White
        Me.btn1f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn1f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn1f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn1f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn1f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn1f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn1f.Location = New System.Drawing.Point(4, 3)
        Me.btn1f.Name = "btn1f"
        Me.btn1f.Size = New System.Drawing.Size(96, 34)
        Me.btn1f.TabIndex = 348
        Me.btn1f.Text = "1"
        '
        'btn2f
        '
        Me.btn2f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn2f.Animated = True
        Me.btn2f.BackColor = System.Drawing.Color.Transparent
        Me.btn2f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn2f.BorderRadius = 10
        Me.btn2f.BorderThickness = 1
        Me.btn2f.FillColor = System.Drawing.Color.White
        Me.btn2f.FillColor2 = System.Drawing.Color.White
        Me.btn2f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn2f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn2f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn2f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn2f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn2f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn2f.Location = New System.Drawing.Point(107, 3)
        Me.btn2f.Name = "btn2f"
        Me.btn2f.Size = New System.Drawing.Size(96, 34)
        Me.btn2f.TabIndex = 349
        Me.btn2f.Text = "2"
        '
        'btn3f
        '
        Me.btn3f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn3f.Animated = True
        Me.btn3f.BackColor = System.Drawing.Color.Transparent
        Me.btn3f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn3f.BorderRadius = 10
        Me.btn3f.BorderThickness = 1
        Me.btn3f.FillColor = System.Drawing.Color.White
        Me.btn3f.FillColor2 = System.Drawing.Color.White
        Me.btn3f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn3f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn3f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn3f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn3f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn3f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn3f.Location = New System.Drawing.Point(212, 3)
        Me.btn3f.Name = "btn3f"
        Me.btn3f.Size = New System.Drawing.Size(96, 34)
        Me.btn3f.TabIndex = 350
        Me.btn3f.Text = "3"
        '
        'btn4f
        '
        Me.btn4f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn4f.Animated = True
        Me.btn4f.BackColor = System.Drawing.Color.Transparent
        Me.btn4f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn4f.BorderRadius = 10
        Me.btn4f.BorderThickness = 1
        Me.btn4f.FillColor = System.Drawing.Color.White
        Me.btn4f.FillColor2 = System.Drawing.Color.White
        Me.btn4f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn4f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn4f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn4f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn4f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn4f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn4f.Location = New System.Drawing.Point(4, 43)
        Me.btn4f.Name = "btn4f"
        Me.btn4f.Size = New System.Drawing.Size(96, 34)
        Me.btn4f.TabIndex = 359
        Me.btn4f.Text = "4"
        '
        'btn5f
        '
        Me.btn5f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn5f.Animated = True
        Me.btn5f.BackColor = System.Drawing.Color.Transparent
        Me.btn5f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn5f.BorderRadius = 10
        Me.btn5f.BorderThickness = 1
        Me.btn5f.FillColor = System.Drawing.Color.White
        Me.btn5f.FillColor2 = System.Drawing.Color.White
        Me.btn5f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn5f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn5f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn5f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn5f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn5f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn5f.Location = New System.Drawing.Point(107, 43)
        Me.btn5f.Name = "btn5f"
        Me.btn5f.Size = New System.Drawing.Size(96, 34)
        Me.btn5f.TabIndex = 351
        Me.btn5f.Text = "5"
        '
        'btn6f
        '
        Me.btn6f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn6f.Animated = True
        Me.btn6f.BackColor = System.Drawing.Color.Transparent
        Me.btn6f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn6f.BorderRadius = 10
        Me.btn6f.BorderThickness = 1
        Me.btn6f.FillColor = System.Drawing.Color.White
        Me.btn6f.FillColor2 = System.Drawing.Color.White
        Me.btn6f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn6f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn6f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn6f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn6f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn6f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn6f.Location = New System.Drawing.Point(212, 43)
        Me.btn6f.Name = "btn6f"
        Me.btn6f.Size = New System.Drawing.Size(96, 34)
        Me.btn6f.TabIndex = 352
        Me.btn6f.Text = "6"
        '
        'btn7f
        '
        Me.btn7f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn7f.Animated = True
        Me.btn7f.BackColor = System.Drawing.Color.Transparent
        Me.btn7f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn7f.BorderRadius = 10
        Me.btn7f.BorderThickness = 1
        Me.btn7f.FillColor = System.Drawing.Color.White
        Me.btn7f.FillColor2 = System.Drawing.Color.White
        Me.btn7f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn7f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn7f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn7f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn7f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn7f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn7f.Location = New System.Drawing.Point(4, 83)
        Me.btn7f.Name = "btn7f"
        Me.btn7f.Size = New System.Drawing.Size(96, 34)
        Me.btn7f.TabIndex = 353
        Me.btn7f.Text = "7"
        '
        'btn8f
        '
        Me.btn8f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn8f.Animated = True
        Me.btn8f.BackColor = System.Drawing.Color.Transparent
        Me.btn8f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn8f.BorderRadius = 10
        Me.btn8f.BorderThickness = 1
        Me.btn8f.FillColor = System.Drawing.Color.White
        Me.btn8f.FillColor2 = System.Drawing.Color.White
        Me.btn8f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn8f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn8f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn8f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn8f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn8f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn8f.Location = New System.Drawing.Point(107, 83)
        Me.btn8f.Name = "btn8f"
        Me.btn8f.Size = New System.Drawing.Size(96, 34)
        Me.btn8f.TabIndex = 354
        Me.btn8f.Text = "8"
        '
        'btn9f
        '
        Me.btn9f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn9f.Animated = True
        Me.btn9f.BackColor = System.Drawing.Color.Transparent
        Me.btn9f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn9f.BorderRadius = 10
        Me.btn9f.BorderThickness = 1
        Me.btn9f.FillColor = System.Drawing.Color.White
        Me.btn9f.FillColor2 = System.Drawing.Color.White
        Me.btn9f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn9f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn9f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn9f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn9f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn9f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn9f.Location = New System.Drawing.Point(212, 83)
        Me.btn9f.Name = "btn9f"
        Me.btn9f.Size = New System.Drawing.Size(96, 34)
        Me.btn9f.TabIndex = 355
        Me.btn9f.Text = "9"
        '
        'btnDotf
        '
        Me.btnDotf.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDotf.Animated = True
        Me.btnDotf.BackColor = System.Drawing.Color.Transparent
        Me.btnDotf.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDotf.BorderRadius = 10
        Me.btnDotf.BorderThickness = 1
        Me.btnDotf.FillColor = System.Drawing.Color.White
        Me.btnDotf.FillColor2 = System.Drawing.Color.White
        Me.btnDotf.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDotf.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDotf.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDotf.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDotf.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDotf.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDotf.Location = New System.Drawing.Point(4, 123)
        Me.btnDotf.Name = "btnDotf"
        Me.btnDotf.Size = New System.Drawing.Size(96, 36)
        Me.btnDotf.TabIndex = 356
        Me.btnDotf.Text = "."
        '
        'btn0f
        '
        Me.btn0f.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn0f.Animated = True
        Me.btn0f.BackColor = System.Drawing.Color.Transparent
        Me.btn0f.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn0f.BorderRadius = 10
        Me.btn0f.BorderThickness = 1
        Me.btn0f.FillColor = System.Drawing.Color.White
        Me.btn0f.FillColor2 = System.Drawing.Color.White
        Me.btn0f.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn0f.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn0f.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btn0f.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn0f.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btn0f.HoverState.ForeColor = System.Drawing.Color.White
        Me.btn0f.Location = New System.Drawing.Point(107, 123)
        Me.btn0f.Name = "btn0f"
        Me.btn0f.Size = New System.Drawing.Size(96, 36)
        Me.btn0f.TabIndex = 357
        Me.btn0f.Text = "0"
        '
        'btnXf
        '
        Me.btnXf.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnXf.Animated = True
        Me.btnXf.BackColor = System.Drawing.Color.Transparent
        Me.btnXf.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnXf.BorderRadius = 10
        Me.btnXf.BorderThickness = 1
        Me.btnXf.FillColor = System.Drawing.Color.White
        Me.btnXf.FillColor2 = System.Drawing.Color.White
        Me.btnXf.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXf.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnXf.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnXf.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnXf.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnXf.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnXf.Location = New System.Drawing.Point(212, 123)
        Me.btnXf.Name = "btnXf"
        Me.btnXf.Size = New System.Drawing.Size(96, 36)
        Me.btnXf.TabIndex = 358
        Me.btnXf.Text = "x"
        '
        'custname1
        '
        Me.custname1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.custname1.FormattingEnabled = True
        Me.custname1.Location = New System.Drawing.Point(300, 40)
        Me.custname1.Name = "custname1"
        Me.custname1.Size = New System.Drawing.Size(121, 24)
        Me.custname1.TabIndex = 350
        '
        'custphone1
        '
        Me.custphone1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.custphone1.FormattingEnabled = True
        Me.custphone1.Location = New System.Drawing.Point(300, 71)
        Me.custphone1.Name = "custphone1"
        Me.custphone1.Size = New System.Drawing.Size(121, 24)
        Me.custphone1.TabIndex = 351
        '
        'lblCurrencyValKOT
        '
        Me.lblCurrencyValKOT.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCurrencyValKOT.AutoSize = True
        Me.lblCurrencyValKOT.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyValKOT.IsDerivedStyle = True
        Me.lblCurrencyValKOT.Location = New System.Drawing.Point(922, 306)
        Me.lblCurrencyValKOT.Name = "lblCurrencyValKOT"
        Me.lblCurrencyValKOT.Size = New System.Drawing.Size(62, 24)
        Me.lblCurrencyValKOT.Style = MetroSet_UI.Enums.Style.Light
        Me.lblCurrencyValKOT.StyleManager = Me.StyleManager1
        Me.lblCurrencyValKOT.TabIndex = 374
        Me.lblCurrencyValKOT.Text = "lblVal"
        Me.lblCurrencyValKOT.ThemeAuthor = "Narwin"
        Me.lblCurrencyValKOT.ThemeName = "MetroLight"
        Me.lblCurrencyValKOT.Visible = False
        '
        'Label33
        '
        Me.Label33.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.IsDerivedStyle = True
        Me.Label33.Location = New System.Drawing.Point(580, 282)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(95, 20)
        Me.Label33.Style = MetroSet_UI.Enums.Style.Light
        Me.Label33.StyleManager = Me.StyleManager1
        Me.Label33.TabIndex = 350
        Me.Label33.Text = "سبب الخصم : "
        Me.Label33.ThemeAuthor = "Narwin"
        Me.Label33.ThemeName = "MetroLight"
        Me.Label33.Visible = False
        '
        'lblCurrencyKOT
        '
        Me.lblCurrencyKOT.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCurrencyKOT.AutoSize = True
        Me.lblCurrencyKOT.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyKOT.IsDerivedStyle = True
        Me.lblCurrencyKOT.Location = New System.Drawing.Point(814, 305)
        Me.lblCurrencyKOT.Name = "lblCurrencyKOT"
        Me.lblCurrencyKOT.Size = New System.Drawing.Size(61, 24)
        Me.lblCurrencyKOT.Style = MetroSet_UI.Enums.Style.Light
        Me.lblCurrencyKOT.StyleManager = Me.StyleManager1
        Me.lblCurrencyKOT.TabIndex = 373
        Me.lblCurrencyKOT.Text = "العملة :"
        Me.lblCurrencyKOT.ThemeAuthor = "Narwin"
        Me.lblCurrencyKOT.ThemeName = "MetroLight"
        Me.lblCurrencyKOT.Visible = False
        '
        'txtKOTDiscPer
        '
        Me.txtKOTDiscPer.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtKOTDiscPer.Enabled = False
        Me.txtKOTDiscPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKOTDiscPer.Location = New System.Drawing.Point(777, 47)
        Me.txtKOTDiscPer.Name = "txtKOTDiscPer"
        Me.txtKOTDiscPer.Size = New System.Drawing.Size(134, 35)
        Me.txtKOTDiscPer.TabIndex = 0
        Me.txtKOTDiscPer.Text = "0.00"
        Me.txtKOTDiscPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'flpKOT
        '
        Me.flpKOT.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpKOT.Location = New System.Drawing.Point(531, 5)
        Me.flpKOT.Name = "flpKOT"
        Me.flpKOT.Size = New System.Drawing.Size(121, 189)
        Me.flpKOT.TabIndex = 372
        Me.flpKOT.Visible = False
        '
        'txtKOTDiscountReason
        '
        Me.txtKOTDiscountReason.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtKOTDiscountReason.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKOTDiscountReason.Location = New System.Drawing.Point(590, 241)
        Me.txtKOTDiscountReason.Name = "txtKOTDiscountReason"
        Me.txtKOTDiscountReason.Size = New System.Drawing.Size(25, 35)
        Me.txtKOTDiscountReason.TabIndex = 2
        Me.txtKOTDiscountReason.Visible = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.Guna2GradientButton6)
        Me.GroupBox2.Controls.Add(Me.btnCreditCustomer)
        Me.GroupBox2.Controls.Add(Me.btnWallet)
        Me.GroupBox2.Controls.Add(Me.btnDebitCard)
        Me.GroupBox2.Controls.Add(Me.btnCreditCard)
        Me.GroupBox2.Controls.Add(Me.btnCash)
        Me.GroupBox2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.GroupBox2.Location = New System.Drawing.Point(531, 305)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(150, 186)
        Me.GroupBox2.TabIndex = 371
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "طريقة الدفع"
        '
        'btnCreditCustomer
        '
        Me.btnCreditCustomer.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCustomer.Animated = True
        Me.btnCreditCustomer.BackColor = System.Drawing.Color.Transparent
        Me.btnCreditCustomer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer.BorderRadius = 10
        Me.btnCreditCustomer.BorderThickness = 1
        Me.btnCreditCustomer.FillColor = System.Drawing.Color.White
        Me.btnCreditCustomer.FillColor2 = System.Drawing.Color.White
        Me.btnCreditCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCreditCustomer.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCustomer.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCreditCustomer.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCreditCustomer.Location = New System.Drawing.Point(15, 151)
        Me.btnCreditCustomer.Name = "btnCreditCustomer"
        Me.btnCreditCustomer.Size = New System.Drawing.Size(129, 26)
        Me.btnCreditCustomer.TabIndex = 373
        Me.btnCreditCustomer.Text = "RPOS Card"
        Me.btnCreditCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCreditCustomer.Visible = False
        '
        'btnWallet
        '
        Me.btnWallet.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWallet.Animated = True
        Me.btnWallet.BackColor = System.Drawing.Color.Transparent
        Me.btnWallet.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet.BorderRadius = 10
        Me.btnWallet.BorderThickness = 1
        Me.btnWallet.FillColor = System.Drawing.Color.White
        Me.btnWallet.FillColor2 = System.Drawing.Color.White
        Me.btnWallet.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnWallet.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnWallet.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnWallet.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnWallet.Location = New System.Drawing.Point(15, 54)
        Me.btnWallet.Name = "btnWallet"
        Me.btnWallet.Size = New System.Drawing.Size(129, 26)
        Me.btnWallet.TabIndex = 370
        Me.btnWallet.Text = "محفظه كاش"
        Me.btnWallet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnWallet.Visible = False
        '
        'btnDebitCard
        '
        Me.btnDebitCard.Animated = True
        Me.btnDebitCard.BackColor = System.Drawing.Color.Transparent
        Me.btnDebitCard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard.BorderRadius = 10
        Me.btnDebitCard.BorderThickness = 1
        Me.btnDebitCard.FillColor = System.Drawing.Color.White
        Me.btnDebitCard.FillColor2 = System.Drawing.Color.White
        Me.btnDebitCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitCard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDebitCard.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDebitCard.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDebitCard.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.debit_card_96px1
        Me.btnDebitCard.Image = Global.ProFy_RPOS.My.Resources.Resources.debit_card_96px
        Me.btnDebitCard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDebitCard.Location = New System.Drawing.Point(15, 118)
        Me.btnDebitCard.Name = "btnDebitCard"
        Me.btnDebitCard.Size = New System.Drawing.Size(129, 26)
        Me.btnDebitCard.TabIndex = 366
        Me.btnDebitCard.Text = "بطاقة ائتمان"
        Me.btnDebitCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnDebitCard.Visible = False
        '
        'btnCreditCard
        '
        Me.btnCreditCard.Animated = True
        Me.btnCreditCard.BackColor = System.Drawing.Color.Transparent
        Me.btnCreditCard.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard.BorderRadius = 10
        Me.btnCreditCard.BorderThickness = 1
        Me.btnCreditCard.FillColor = System.Drawing.Color.White
        Me.btnCreditCard.FillColor2 = System.Drawing.Color.White
        Me.btnCreditCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCreditCard.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditCard.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCreditCard.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.visa_96px1
        Me.btnCreditCard.Image = Global.ProFy_RPOS.My.Resources.Resources.visa_96px
        Me.btnCreditCard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCreditCard.Location = New System.Drawing.Point(15, 86)
        Me.btnCreditCard.Name = "btnCreditCard"
        Me.btnCreditCard.Size = New System.Drawing.Size(129, 26)
        Me.btnCreditCard.TabIndex = 365
        Me.btnCreditCard.Text = "فيزا"
        Me.btnCreditCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnCreditCard.Visible = False
        '
        'btnCash
        '
        Me.btnCash.Animated = True
        Me.btnCash.BackColor = System.Drawing.Color.Transparent
        Me.btnCash.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash.BorderRadius = 10
        Me.btnCash.BorderThickness = 1
        Me.btnCash.FillColor = System.Drawing.Color.White
        Me.btnCash.FillColor2 = System.Drawing.Color.White
        Me.btnCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCash.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCash.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCash.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.cash_96px1
        Me.btnCash.Image = Global.ProFy_RPOS.My.Resources.Resources.cash_96px
        Me.btnCash.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCash.Location = New System.Drawing.Point(15, 22)
        Me.btnCash.Name = "btnCash"
        Me.btnCash.Size = New System.Drawing.Size(129, 26)
        Me.btnCash.TabIndex = 364
        Me.btnCash.Text = "كاش"
        Me.btnCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtChange
        '
        Me.txtChange.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtChange.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange.Location = New System.Drawing.Point(778, 168)
        Me.txtChange.Name = "txtChange"
        Me.txtChange.ReadOnly = True
        Me.txtChange.Size = New System.Drawing.Size(134, 35)
        Me.txtChange.TabIndex = 5
        Me.txtChange.Text = "0.00"
        Me.txtChange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPaymentMode
        '
        Me.lblPaymentMode.AutoSize = True
        Me.lblPaymentMode.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode.IsDerivedStyle = True
        Me.lblPaymentMode.Location = New System.Drawing.Point(348, 6)
        Me.lblPaymentMode.Name = "lblPaymentMode"
        Me.lblPaymentMode.Size = New System.Drawing.Size(0, 24)
        Me.lblPaymentMode.Style = MetroSet_UI.Enums.Style.Light
        Me.lblPaymentMode.StyleManager = Me.StyleManager1
        Me.lblPaymentMode.TabIndex = 370
        Me.lblPaymentMode.ThemeAuthor = "Narwin"
        Me.lblPaymentMode.ThemeName = "MetroLight"
        '
        'Label8
        '
        Me.Label8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.IsDerivedStyle = True
        Me.Label8.Location = New System.Drawing.Point(653, 174)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(97, 20)
        Me.Label8.Style = MetroSet_UI.Enums.Style.Light
        Me.Label8.StyleManager = Me.StyleManager1
        Me.Label8.TabIndex = 346
        Me.Label8.Text = "المبلغ المتبقي :"
        Me.Label8.ThemeAuthor = "Narwin"
        Me.Label8.ThemeName = "MetroLight"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.IsDerivedStyle = True
        Me.Label24.Location = New System.Drawing.Point(188, 6)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(109, 24)
        Me.Label24.Style = MetroSet_UI.Enums.Style.Light
        Me.Label24.StyleManager = Me.StyleManager1
        Me.Label24.TabIndex = 369
        Me.Label24.Text = "طريقة الدفع : "
        Me.Label24.ThemeAuthor = "Narwin"
        Me.Label24.ThemeName = "MetroLight"
        '
        'Label6
        '
        Me.Label6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.IsDerivedStyle = True
        Me.Label6.Location = New System.Drawing.Point(686, 48)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 20)
        Me.Label6.Style = MetroSet_UI.Enums.Style.Light
        Me.Label6.StyleManager = Me.StyleManager1
        Me.Label6.TabIndex = 344
        Me.Label6.Text = "خصم % : "
        Me.Label6.ThemeAuthor = "Narwin"
        Me.Label6.ThemeName = "MetroLight"
        '
        'DataGridView2
        '
        Me.DataGridView2.AllowUserToAddRows = False
        Me.DataGridView2.AllowUserToDeleteRows = False
        Me.DataGridView2.AllowUserToResizeColumns = False
        Me.DataGridView2.AllowUserToResizeRows = False
        DataGridViewCellStyle55.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle55.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle55.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle55.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle55.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView2.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle55
        Me.DataGridView2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView2.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView2.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle56.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle56.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle56.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle56.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle56.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle56.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle56.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle56
        Me.DataGridView2.ColumnHeadersHeight = 30
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column12, Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.Column19, Me.Column20, Me.DataGridViewTextBoxColumn11, Me.Column36, Me.Column27, Me.Column32, Me.Column41, Me.Column51, Me.Column52})
        Me.DataGridView2.ContextMenuStrip = Me.ContextMenuStrip2
        DataGridViewCellStyle69.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle69.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle69.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle69.ForeColor = System.Drawing.Color.Transparent
        DataGridViewCellStyle69.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle69.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle69.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView2.DefaultCellStyle = DataGridViewCellStyle69
        Me.DataGridView2.EnableHeadersVisualStyles = False
        Me.DataGridView2.GridColor = System.Drawing.Color.White
        Me.DataGridView2.Location = New System.Drawing.Point(6, 500)
        Me.DataGridView2.MultiSelect = False
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView2.RowHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView2.RowHeadersVisible = False
        Me.DataGridView2.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle70.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle70.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle70.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle70.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle70.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle70.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle70.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView2.RowsDefaultCellStyle = DataGridViewCellStyle70
        Me.DataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView2.Size = New System.Drawing.Size(992, 169)
        Me.DataGridView2.TabIndex = 368
        '
        'Column12
        '
        Me.Column12.FillWeight = 115.2738!
        Me.Column12.HeaderText = "رقم الطاولة"
        Me.Column12.Name = "Column12"
        Me.Column12.ReadOnly = True
        Me.Column12.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.FillWeight = 167.1456!
        Me.DataGridViewTextBoxColumn1.HeaderText = "اسم المنتج"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        DataGridViewCellStyle57.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle57
        Me.DataGridViewTextBoxColumn2.FillWeight = 101.3975!
        Me.DataGridViewTextBoxColumn2.HeaderText = "السعر"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        DataGridViewCellStyle58.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle58
        Me.DataGridViewTextBoxColumn3.FillWeight = 99.14185!
        Me.DataGridViewTextBoxColumn3.HeaderText = "الكمية"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        DataGridViewCellStyle59.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle59
        Me.DataGridViewTextBoxColumn4.FillWeight = 96.83242!
        Me.DataGridViewTextBoxColumn4.HeaderText = "الاجمالى"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        DataGridViewCellStyle60.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn5.DefaultCellStyle = DataGridViewCellStyle60
        Me.DataGridViewTextBoxColumn5.FillWeight = 93.34656!
        Me.DataGridViewTextBoxColumn5.HeaderText = "الخصم %"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle61.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle61
        Me.DataGridViewTextBoxColumn6.FillWeight = 92.25301!
        Me.DataGridViewTextBoxColumn6.HeaderText = "قيمة الخصم"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Visible = False
        '
        'DataGridViewTextBoxColumn7
        '
        DataGridViewCellStyle62.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle62
        Me.DataGridViewTextBoxColumn7.FillWeight = 89.92587!
        Me.DataGridViewTextBoxColumn7.HeaderText = "ST %"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Visible = False
        '
        'DataGridViewTextBoxColumn8
        '
        DataGridViewCellStyle63.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle63
        Me.DataGridViewTextBoxColumn8.FillWeight = 88.78162!
        Me.DataGridViewTextBoxColumn8.HeaderText = "ST Amount"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.Visible = False
        '
        'DataGridViewTextBoxColumn9
        '
        DataGridViewCellStyle64.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn9.DefaultCellStyle = DataGridViewCellStyle64
        Me.DataGridViewTextBoxColumn9.FillWeight = 86.44057!
        Me.DataGridViewTextBoxColumn9.HeaderText = "HST %"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Visible = False
        '
        'DataGridViewTextBoxColumn10
        '
        DataGridViewCellStyle65.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn10.DefaultCellStyle = DataGridViewCellStyle65
        Me.DataGridViewTextBoxColumn10.FillWeight = 85.30766!
        Me.DataGridViewTextBoxColumn10.HeaderText = "HST Amount"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.Visible = False
        '
        'Column19
        '
        DataGridViewCellStyle66.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column19.DefaultCellStyle = DataGridViewCellStyle66
        Me.Column19.HeaderText = "SC %"
        Me.Column19.Name = "Column19"
        Me.Column19.Visible = False
        '
        'Column20
        '
        DataGridViewCellStyle67.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column20.DefaultCellStyle = DataGridViewCellStyle67
        Me.Column20.HeaderText = "SC Amount"
        Me.Column20.Name = "Column20"
        Me.Column20.Visible = False
        '
        'DataGridViewTextBoxColumn11
        '
        DataGridViewCellStyle68.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn11.DefaultCellStyle = DataGridViewCellStyle68
        Me.DataGridViewTextBoxColumn11.FillWeight = 84.15354!
        Me.DataGridViewTextBoxColumn11.HeaderText = "Total Amount"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.Visible = False
        '
        'Column36
        '
        Me.Column36.HeaderText = "Group Name"
        Me.Column36.Name = "Column36"
        Me.Column36.Visible = False
        '
        'Column27
        '
        Me.Column27.HeaderText = "TempDesc"
        Me.Column27.Name = "Column27"
        Me.Column27.Visible = False
        '
        'Column32
        '
        Me.Column32.HeaderText = "Category"
        Me.Column32.Name = "Column32"
        Me.Column32.Visible = False
        '
        'Column41
        '
        Me.Column41.HeaderText = "price"
        Me.Column41.Name = "Column41"
        Me.Column41.Visible = False
        '
        'Column51
        '
        Me.Column51.HeaderText = "Column51"
        Me.Column51.Name = "Column51"
        Me.Column51.Visible = False
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem1})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(100, 26)
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(99, 22)
        Me.ToolStripMenuItem1.Text = "حذف"
        '
        'Label7
        '
        Me.Label7.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.IsDerivedStyle = True
        Me.Label7.Location = New System.Drawing.Point(649, 127)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(110, 20)
        Me.Label7.Style = MetroSet_UI.Enums.Style.Light
        Me.Label7.StyleManager = Me.StyleManager1
        Me.Label7.TabIndex = 345
        Me.Label7.Text = "المبلغ المدفوع  : "
        Me.Label7.ThemeAuthor = "Narwin"
        Me.Label7.ThemeName = "MetroLight"
        '
        'btnPrint1
        '
        Me.btnPrint1.Animated = True
        Me.btnPrint1.BackColor = System.Drawing.Color.Transparent
        Me.btnPrint1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint1.BorderRadius = 10
        Me.btnPrint1.BorderThickness = 1
        Me.btnPrint1.FillColor = System.Drawing.Color.White
        Me.btnPrint1.FillColor2 = System.Drawing.Color.White
        Me.btnPrint1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPrint1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrint1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPrint1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px1
        Me.btnPrint1.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px
        Me.btnPrint1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPrint1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPrint1.Location = New System.Drawing.Point(10, 357)
        Me.btnPrint1.Name = "btnPrint1"
        Me.btnPrint1.Size = New System.Drawing.Size(116, 47)
        Me.btnPrint1.TabIndex = 364
        Me.btnPrint1.Text = "طباعه"
        Me.btnPrint1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCash
        '
        Me.txtCash.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(778, 127)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(134, 35)
        Me.txtCash.TabIndex = 4
        Me.txtCash.Text = "0.00"
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDelete1
        '
        Me.btnDelete1.Animated = True
        Me.btnDelete1.BackColor = System.Drawing.Color.Transparent
        Me.btnDelete1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete1.BorderRadius = 10
        Me.btnDelete1.BorderThickness = 1
        Me.btnDelete1.Enabled = False
        Me.btnDelete1.FillColor = System.Drawing.Color.White
        Me.btnDelete1.FillColor2 = System.Drawing.Color.White
        Me.btnDelete1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDelete1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDelete1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.delete_trash_96px
        Me.btnDelete1.Image = Global.ProFy_RPOS.My.Resources.Resources.delete_trash_96px1
        Me.btnDelete1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDelete1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnDelete1.Location = New System.Drawing.Point(10, 256)
        Me.btnDelete1.Name = "btnDelete1"
        Me.btnDelete1.Size = New System.Drawing.Size(116, 47)
        Me.btnDelete1.TabIndex = 362
        Me.btnDelete1.Text = "مسح الفاتورة"
        Me.btnDelete1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnNew1
        '
        Me.btnNew1.Animated = True
        Me.btnNew1.BackColor = System.Drawing.Color.Transparent
        Me.btnNew1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew1.BorderRadius = 10
        Me.btnNew1.BorderThickness = 1
        Me.btnNew1.FillColor = System.Drawing.Color.White
        Me.btnNew1.FillColor2 = System.Drawing.Color.White
        Me.btnNew1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNew1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNew1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px1
        Me.btnNew1.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px
        Me.btnNew1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNew1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNew1.Location = New System.Drawing.Point(10, 148)
        Me.btnNew1.Name = "btnNew1"
        Me.btnNew1.Size = New System.Drawing.Size(116, 47)
        Me.btnNew1.TabIndex = 363
        Me.btnNew1.Text = "تحديث"
        Me.btnNew1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnSave1
        '
        Me.btnSave1.Animated = True
        Me.btnSave1.BackColor = System.Drawing.Color.Transparent
        Me.btnSave1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave1.BorderRadius = 10
        Me.btnSave1.BorderThickness = 1
        Me.btnSave1.FillColor = System.Drawing.Color.White
        Me.btnSave1.FillColor2 = System.Drawing.Color.White
        Me.btnSave1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnSave1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSave1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px1
        Me.btnSave1.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px
        Me.btnSave1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSave1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSave1.Location = New System.Drawing.Point(10, 201)
        Me.btnSave1.Name = "btnSave1"
        Me.btnSave1.Size = New System.Drawing.Size(116, 47)
        Me.btnSave1.TabIndex = 361
        Me.btnSave1.Text = "حفظ + طباعه"
        Me.btnSave1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'pnlKOT
        '
        Me.pnlKOT.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlKOT.BackColor = System.Drawing.Color.Transparent
        Me.pnlKOT.BackgroundColor = System.Drawing.Color.White
        Me.pnlKOT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.pnlKOT.BorderThickness = 1
        Me.pnlKOT.IsDerivedStyle = True
        Me.pnlKOT.Location = New System.Drawing.Point(623, 219)
        Me.pnlKOT.Name = "pnlKOT"
        Me.pnlKOT.Size = New System.Drawing.Size(10, 10)
        Me.pnlKOT.Style = MetroSet_UI.Enums.Style.Light
        Me.pnlKOT.StyleManager = Me.StyleManager1
        Me.pnlKOT.TabIndex = 347
        Me.pnlKOT.ThemeAuthor = "Narwin"
        Me.pnlKOT.ThemeName = "MetroLight"
        Me.pnlKOT.Visible = False
        '
        'btnGetData1
        '
        Me.btnGetData1.Animated = True
        Me.btnGetData1.BackColor = System.Drawing.Color.Transparent
        Me.btnGetData1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData1.BorderRadius = 10
        Me.btnGetData1.BorderThickness = 1
        Me.btnGetData1.FillColor = System.Drawing.Color.White
        Me.btnGetData1.FillColor2 = System.Drawing.Color.White
        Me.btnGetData1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnGetData1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnGetData1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px1
        Me.btnGetData1.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px
        Me.btnGetData1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnGetData1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnGetData1.Location = New System.Drawing.Point(10, 306)
        Me.btnGetData1.Name = "btnGetData1"
        Me.btnGetData1.Size = New System.Drawing.Size(116, 47)
        Me.btnGetData1.TabIndex = 339
        Me.btnGetData1.Text = "فواتير سابقة"
        Me.btnGetData1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lvTable
        '
        Me.lvTable.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvTable.AutoArrange = False
        Me.lvTable.CheckBoxes = True
        Me.lvTable.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader4, Me.ColumnHeader1})
        Me.lvTable.ContextMenuStrip = Me.ContextMenuStrip3
        Me.lvTable.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvTable.ForeColor = System.Drawing.Color.DarkOliveGreen
        Me.lvTable.HideSelection = False
        Me.lvTable.Location = New System.Drawing.Point(138, 148)
        Me.lvTable.Name = "lvTable"
        Me.lvTable.Size = New System.Drawing.Size(386, 301)
        Me.lvTable.TabIndex = 338
        Me.lvTable.UseCompatibleStateImageBehavior = False
        Me.lvTable.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "رقم الفاتورة"
        Me.ColumnHeader4.Width = 120
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "العميل/المجموعه"
        Me.ColumnHeader1.Width = 274
        '
        'ContextMenuStrip3
        '
        Me.ContextMenuStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem2})
        Me.ContextMenuStrip3.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip3.Size = New System.Drawing.Size(140, 26)
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(139, 22)
        Me.ToolStripMenuItem2.Text = "تبديل الطاولة"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.IsDerivedStyle = True
        Me.Label4.Location = New System.Drawing.Point(3, 6)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(115, 24)
        Me.Label4.Style = MetroSet_UI.Enums.Style.Light
        Me.Label4.StyleManager = Me.StyleManager1
        Me.Label4.TabIndex = 37
        Me.Label4.Text = "رقم الفاتورة. : "
        Me.Label4.ThemeAuthor = "Narwin"
        Me.Label4.ThemeName = "MetroLight"
        '
        'lblBillNo
        '
        Me.lblBillNo.AutoSize = True
        Me.lblBillNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillNo.IsDerivedStyle = True
        Me.lblBillNo.Location = New System.Drawing.Point(95, 6)
        Me.lblBillNo.Name = "lblBillNo"
        Me.lblBillNo.Size = New System.Drawing.Size(87, 24)
        Me.lblBillNo.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBillNo.StyleManager = Me.StyleManager1
        Me.lblBillNo.TabIndex = 38
        Me.lblBillNo.Text = "lblBillNo"
        Me.lblBillNo.ThemeAuthor = "Narwin"
        Me.lblBillNo.ThemeName = "MetroLight"
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtGrandTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal.Location = New System.Drawing.Point(778, 213)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.ReadOnly = True
        Me.txtGrandTotal.Size = New System.Drawing.Size(134, 35)
        Me.txtGrandTotal.TabIndex = 3
        Me.txtGrandTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label34
        '
        Me.Label34.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.IsDerivedStyle = True
        Me.Label34.Location = New System.Drawing.Point(626, 213)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(123, 20)
        Me.Label34.Style = MetroSet_UI.Enums.Style.Light
        Me.Label34.StyleManager = Me.StyleManager1
        Me.Label34.TabIndex = 351
        Me.Label34.Text = "المبلغ بعد الخصم : "
        Me.Label34.ThemeAuthor = "Narwin"
        Me.Label34.ThemeName = "MetroLight"
        '
        'lblPrintMode
        '
        Me.lblPrintMode.AutoSize = True
        Me.lblPrintMode.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblPrintMode.IsDerivedStyle = True
        Me.lblPrintMode.Location = New System.Drawing.Point(6, 350)
        Me.lblPrintMode.Name = "lblPrintMode"
        Me.lblPrintMode.Size = New System.Drawing.Size(76, 17)
        Me.lblPrintMode.Style = MetroSet_UI.Enums.Style.Light
        Me.lblPrintMode.StyleManager = Me.StyleManager1
        Me.lblPrintMode.TabIndex = 375
        Me.lblPrintMode.Text = "Print Mode"
        Me.lblPrintMode.ThemeAuthor = "Narwin"
        Me.lblPrintMode.ThemeName = "MetroLight"
        Me.lblPrintMode.Visible = False
        '
        'TabPage5
        '
        Me.TabPage5.BaseColor = System.Drawing.Color.White
        Me.TabPage5.Controls.Add(Me.Panel11)
        Me.TabPage5.Font = Nothing
        Me.TabPage5.ImageIndex = 0
        Me.TabPage5.ImageKey = Nothing
        Me.TabPage5.IsDerivedStyle = True
        Me.TabPage5.Location = New System.Drawing.Point(4, 39)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage5.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage5.StyleManager = Me.StyleManager1
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "دفع سريع"
        Me.TabPage5.ThemeAuthor = "Narwin"
        Me.TabPage5.ThemeName = "MetroLite"
        Me.TabPage5.ToolTipText = Nothing
        '
        'Panel11
        '
        Me.Panel11.BackgroundColor = System.Drawing.Color.White
        Me.Panel11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel11.BorderThickness = 1
        Me.Panel11.Controls.Add(Me.Panel7)
        Me.Panel11.Controls.Add(Me.txtItemsEB)
        Me.Panel11.Controls.Add(Me.Panel1)
        Me.Panel11.Controls.Add(Me.Button3)
        Me.Panel11.Controls.Add(Me.TableLayoutPanel6)
        Me.Panel11.Controls.Add(Me.btnRevert2)
        Me.Panel11.Controls.Add(Me.btnUnpaidBills)
        Me.Panel11.Controls.Add(Me.lblPaymentMode3)
        Me.Panel11.Controls.Add(Me.tlpEB)
        Me.Panel11.Controls.Add(Me.lblCurrencyValEB)
        Me.Panel11.Controls.Add(Me.lblCurrencyEB)
        Me.Panel11.Controls.Add(Me.flpItemsEB)
        Me.Panel11.Controls.Add(Me.flpCategoriesEB)
        Me.Panel11.Controls.Add(Me.flpEB)
        Me.Panel11.Controls.Add(Me.btnChangeQty3)
        Me.Panel11.Controls.Add(Me.btnUpdate)
        Me.Panel11.Controls.Add(Me.btnNotes3)
        Me.Panel11.Controls.Add(Me.btnPrint4)
        Me.Panel11.Controls.Add(Me.btnGetData4)
        Me.Panel11.Controls.Add(Me.btnCancel3)
        Me.Panel11.Controls.Add(Me.btnDelete4)
        Me.Panel11.Controls.Add(Me.btnNewBill4)
        Me.Panel11.Controls.Add(Me.btnSave4)
        Me.Panel11.Controls.Add(Me.btnChangeRate3)
        Me.Panel11.Controls.Add(Me.btnPlus3)
        Me.Panel11.Controls.Add(Me.btnMinus3)
        Me.Panel11.Controls.Add(Me.lblBalance3)
        Me.Panel11.Controls.Add(Me.Label35)
        Me.Panel11.Controls.Add(Me.DataGridView5)
        Me.Panel11.Controls.Add(Me.Label31)
        Me.Panel11.Controls.Add(Me.Label32)
        Me.Panel11.Controls.Add(Me.lblBillNo3)
        Me.Panel11.Controls.Add(Me.btnPizza4)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel11.IsDerivedStyle = True
        Me.Panel11.Location = New System.Drawing.Point(0, 0)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(1003, 671)
        Me.Panel11.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel11.StyleManager = Me.StyleManager1
        Me.Panel11.TabIndex = 445
        Me.Panel11.ThemeAuthor = "Narwin"
        Me.Panel11.ThemeName = "MetroLight"
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.Transparent
        Me.Panel7.BackgroundColor = System.Drawing.Color.White
        Me.Panel7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel7.BorderThickness = 1
        Me.Panel7.Controls.Add(Me.Label36)
        Me.Panel7.Controls.Add(Me.txtEBContactNo)
        Me.Panel7.IsDerivedStyle = True
        Me.Panel7.Location = New System.Drawing.Point(132, 35)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(359, 45)
        Me.Panel7.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel7.StyleManager = Me.StyleManager1
        Me.Panel7.TabIndex = 444
        Me.Panel7.ThemeAuthor = "Narwin"
        Me.Panel7.ThemeName = "MetroLight"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.IsDerivedStyle = True
        Me.Label36.Location = New System.Drawing.Point(17, 13)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(67, 20)
        Me.Label36.Style = MetroSet_UI.Enums.Style.Light
        Me.Label36.StyleManager = Nothing
        Me.Label36.TabIndex = 347
        Me.Label36.Text = "موبايل. : "
        Me.Label36.ThemeAuthor = "Narwin"
        Me.Label36.ThemeName = "MetroLite"
        '
        'txtEBContactNo
        '
        Me.txtEBContactNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEBContactNo.Location = New System.Drawing.Point(141, 11)
        Me.txtEBContactNo.Name = "txtEBContactNo"
        Me.txtEBContactNo.Size = New System.Drawing.Size(211, 26)
        Me.txtEBContactNo.TabIndex = 0
        '
        'txtItemsEB
        '
        Me.txtItemsEB.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemsEB.Location = New System.Drawing.Point(645, 6)
        Me.txtItemsEB.Name = "txtItemsEB"
        Me.txtItemsEB.Size = New System.Drawing.Size(247, 26)
        Me.txtItemsEB.TabIndex = 434
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BackgroundColor = System.Drawing.Color.White
        Me.Panel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel1.BorderThickness = 1
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Controls.Add(Me.Label39)
        Me.Panel1.Controls.Add(Me.Label40)
        Me.Panel1.Controls.Add(Me.txtEBDiscountPer)
        Me.Panel1.Controls.Add(Me.txtEBDiscountReason)
        Me.Panel1.Controls.Add(Me.txtGrandTotal3)
        Me.Panel1.Controls.Add(Me.txtChange3)
        Me.Panel1.Controls.Add(Me.Label45)
        Me.Panel1.Controls.Add(Me.Label46)
        Me.Panel1.Controls.Add(Me.Label47)
        Me.Panel1.Controls.Add(Me.txtCash3)
        Me.Panel1.IsDerivedStyle = True
        Me.Panel1.Location = New System.Drawing.Point(642, 370)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(354, 125)
        Me.Panel1.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel1.StyleManager = Me.StyleManager1
        Me.Panel1.TabIndex = 433
        Me.Panel1.ThemeAuthor = "Narwin"
        Me.Panel1.ThemeName = "MetroLight"
        '
        'Button4
        '
        Me.Button4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.BackColor = System.Drawing.Color.MediumVioletRed
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button4.Location = New System.Drawing.Point(252, 3)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(96, 26)
        Me.Button4.TabIndex = 373
        Me.Button4.Text = "خصم"
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.IsDerivedStyle = True
        Me.Label39.Location = New System.Drawing.Point(3, 61)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(98, 17)
        Me.Label39.Style = MetroSet_UI.Enums.Style.Light
        Me.Label39.StyleManager = Nothing
        Me.Label39.TabIndex = 351
        Me.Label39.Text = "المجموع الكلى : "
        Me.Label39.ThemeAuthor = "Narwin"
        Me.Label39.ThemeName = "MetroLite"
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label40.IsDerivedStyle = True
        Me.Label40.Location = New System.Drawing.Point(3, 32)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(86, 17)
        Me.Label40.Style = MetroSet_UI.Enums.Style.Light
        Me.Label40.StyleManager = Nothing
        Me.Label40.TabIndex = 350
        Me.Label40.Text = "سبب الخصم : "
        Me.Label40.ThemeAuthor = "Narwin"
        Me.Label40.ThemeName = "MetroLite"
        '
        'txtEBDiscountPer
        '
        Me.txtEBDiscountPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEBDiscountPer.Location = New System.Drawing.Point(127, 3)
        Me.txtEBDiscountPer.Name = "txtEBDiscountPer"
        Me.txtEBDiscountPer.Size = New System.Drawing.Size(119, 26)
        Me.txtEBDiscountPer.TabIndex = 0
        Me.txtEBDiscountPer.Text = "0.00"
        Me.txtEBDiscountPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtEBDiscountReason
        '
        Me.txtEBDiscountReason.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEBDiscountReason.Location = New System.Drawing.Point(127, 32)
        Me.txtEBDiscountReason.Name = "txtEBDiscountReason"
        Me.txtEBDiscountReason.Size = New System.Drawing.Size(224, 26)
        Me.txtEBDiscountReason.TabIndex = 1
        '
        'txtGrandTotal3
        '
        Me.txtGrandTotal3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal3.Location = New System.Drawing.Point(127, 61)
        Me.txtGrandTotal3.Name = "txtGrandTotal3"
        Me.txtGrandTotal3.ReadOnly = True
        Me.txtGrandTotal3.Size = New System.Drawing.Size(124, 26)
        Me.txtGrandTotal3.TabIndex = 2
        Me.txtGrandTotal3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtChange3
        '
        Me.txtChange3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange3.Location = New System.Drawing.Point(260, 92)
        Me.txtChange3.Name = "txtChange3"
        Me.txtChange3.ReadOnly = True
        Me.txtChange3.Size = New System.Drawing.Size(91, 26)
        Me.txtChange3.TabIndex = 4
        Me.txtChange3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.IsDerivedStyle = True
        Me.Label45.Location = New System.Drawing.Point(257, 72)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(44, 17)
        Me.Label45.Style = MetroSet_UI.Enums.Style.Light
        Me.Label45.StyleManager = Nothing
        Me.Label45.TabIndex = 346
        Me.Label45.Text = "تغيير : "
        Me.Label45.ThemeAuthor = "Narwin"
        Me.Label45.ThemeName = "MetroLite"
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label46.IsDerivedStyle = True
        Me.Label46.Location = New System.Drawing.Point(3, 3)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(63, 17)
        Me.Label46.Style = MetroSet_UI.Enums.Style.Light
        Me.Label46.StyleManager = Nothing
        Me.Label46.TabIndex = 344
        Me.Label46.Text = "خصم % : "
        Me.Label46.ThemeAuthor = "Narwin"
        Me.Label46.ThemeName = "MetroLite"
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label47.IsDerivedStyle = True
        Me.Label47.Location = New System.Drawing.Point(3, 93)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(44, 17)
        Me.Label47.Style = MetroSet_UI.Enums.Style.Light
        Me.Label47.StyleManager = Nothing
        Me.Label47.TabIndex = 345
        Me.Label47.Text = "كاش : "
        Me.Label47.ThemeAuthor = "Narwin"
        Me.Label47.ThemeName = "MetroLite"
        '
        'txtCash3
        '
        Me.txtCash3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash3.Location = New System.Drawing.Point(127, 92)
        Me.txtCash3.Name = "txtCash3"
        Me.txtCash3.Size = New System.Drawing.Size(124, 26)
        Me.txtCash3.TabIndex = 3
        Me.txtCash3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.DarkViolet
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button3.Location = New System.Drawing.Point(895, 6)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(99, 26)
        Me.Button3.TabIndex = 442
        Me.Button3.Text = "بحث"
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel6.ColumnCount = 1
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel6.Controls.Add(Me.btnCreditCustomer3, 0, 4)
        Me.TableLayoutPanel6.Controls.Add(Me.btnWallet3, 0, 3)
        Me.TableLayoutPanel6.Controls.Add(Me.btnDebitCard3, 0, 2)
        Me.TableLayoutPanel6.Controls.Add(Me.btnCash3, 0, 0)
        Me.TableLayoutPanel6.Controls.Add(Me.btnCreditCard3, 0, 1)
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(641, 498)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 6
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(122, 165)
        Me.TableLayoutPanel6.TabIndex = 432
        '
        'btnCreditCustomer3
        '
        Me.btnCreditCustomer3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCustomer3.BackColor = System.Drawing.Color.BlueViolet
        Me.btnCreditCustomer3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCreditCustomer3.Location = New System.Drawing.Point(3, 119)
        Me.btnCreditCustomer3.Name = "btnCreditCustomer3"
        Me.btnCreditCustomer3.Size = New System.Drawing.Size(116, 23)
        Me.btnCreditCustomer3.TabIndex = 372
        Me.btnCreditCustomer3.Text = "RPOS Card"
        Me.btnCreditCustomer3.Visible = False
        '
        'btnWallet3
        '
        Me.btnWallet3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWallet3.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnWallet3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWallet3.Location = New System.Drawing.Point(3, 90)
        Me.btnWallet3.Name = "btnWallet3"
        Me.btnWallet3.Size = New System.Drawing.Size(116, 23)
        Me.btnWallet3.TabIndex = 367
        Me.btnWallet3.Text = "محفظة"
        Me.btnWallet3.Visible = False
        '
        'btnDebitCard3
        '
        Me.btnDebitCard3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDebitCard3.BackColor = System.Drawing.Color.Indigo
        Me.btnDebitCard3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitCard3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDebitCard3.Location = New System.Drawing.Point(3, 61)
        Me.btnDebitCard3.Name = "btnDebitCard3"
        Me.btnDebitCard3.Size = New System.Drawing.Size(116, 23)
        Me.btnDebitCard3.TabIndex = 366
        Me.btnDebitCard3.Text = "بطاقة ائتمان"
        '
        'btnCash3
        '
        Me.btnCash3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCash3.BackColor = System.Drawing.Color.MediumVioletRed
        Me.btnCash3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCash3.Location = New System.Drawing.Point(3, 3)
        Me.btnCash3.Name = "btnCash3"
        Me.btnCash3.Size = New System.Drawing.Size(116, 23)
        Me.btnCash3.TabIndex = 364
        Me.btnCash3.Text = "كاش"
        '
        'btnCreditCard3
        '
        Me.btnCreditCard3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreditCard3.BackColor = System.Drawing.Color.DarkMagenta
        Me.btnCreditCard3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCard3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCreditCard3.Location = New System.Drawing.Point(3, 32)
        Me.btnCreditCard3.Name = "btnCreditCard3"
        Me.btnCreditCard3.Size = New System.Drawing.Size(116, 23)
        Me.btnCreditCard3.TabIndex = 365
        Me.btnCreditCard3.Text = "بطاقة رصيد"
        '
        'btnRevert2
        '
        Me.btnRevert2.BackColor = System.Drawing.Color.Maroon
        Me.btnRevert2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRevert2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnRevert2.Location = New System.Drawing.Point(9, 307)
        Me.btnRevert2.Name = "btnRevert2"
        Me.btnRevert2.Size = New System.Drawing.Size(115, 47)
        Me.btnRevert2.TabIndex = 431
        Me.btnRevert2.Text = "العودة إلى العملة الأساسية"
        Me.btnRevert2.Visible = False
        '
        'btnUnpaidBills
        '
        Me.btnUnpaidBills.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUnpaidBills.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnUnpaidBills.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUnpaidBills.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUnpaidBills.Location = New System.Drawing.Point(132, 613)
        Me.btnUnpaidBills.Name = "btnUnpaidBills"
        Me.btnUnpaidBills.Size = New System.Drawing.Size(116, 47)
        Me.btnUnpaidBills.TabIndex = 429
        Me.btnUnpaidBills.Text = "فاتورة غير مدفوعه"
        '
        'lblPaymentMode3
        '
        Me.lblPaymentMode3.AutoSize = True
        Me.lblPaymentMode3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPaymentMode3.IsDerivedStyle = True
        Me.lblPaymentMode3.Location = New System.Drawing.Point(300, 9)
        Me.lblPaymentMode3.Name = "lblPaymentMode3"
        Me.lblPaymentMode3.Size = New System.Drawing.Size(0, 20)
        Me.lblPaymentMode3.Style = MetroSet_UI.Enums.Style.Light
        Me.lblPaymentMode3.StyleManager = Me.StyleManager1
        Me.lblPaymentMode3.TabIndex = 428
        Me.lblPaymentMode3.ThemeAuthor = "Narwin"
        Me.lblPaymentMode3.ThemeName = "MetroLight"
        '
        'tlpEB
        '
        Me.tlpEB.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.tlpEB.ColumnCount = 3
        Me.tlpEB.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpEB.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpEB.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpEB.Controls.Add(Me.btnEBx, 2, 3)
        Me.tlpEB.Controls.Add(Me.btnEB0, 1, 3)
        Me.tlpEB.Controls.Add(Me.btnEBDot, 0, 3)
        Me.tlpEB.Controls.Add(Me.btnEB9, 2, 2)
        Me.tlpEB.Controls.Add(Me.btnEB8, 1, 2)
        Me.tlpEB.Controls.Add(Me.btnEB4, 0, 1)
        Me.tlpEB.Controls.Add(Me.btnEB6, 2, 1)
        Me.tlpEB.Controls.Add(Me.btnEB5, 1, 1)
        Me.tlpEB.Controls.Add(Me.btnEB7, 0, 2)
        Me.tlpEB.Controls.Add(Me.btnEB3, 2, 0)
        Me.tlpEB.Controls.Add(Me.btnEB1, 0, 0)
        Me.tlpEB.Controls.Add(Me.btnEB2, 1, 0)
        Me.tlpEB.Location = New System.Drawing.Point(763, 501)
        Me.tlpEB.Name = "tlpEB"
        Me.tlpEB.RowCount = 4
        Me.tlpEB.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpEB.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 23.9521!))
        Me.tlpEB.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.1497!))
        Me.tlpEB.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpEB.Size = New System.Drawing.Size(231, 162)
        Me.tlpEB.TabIndex = 427
        '
        'btnEBx
        '
        Me.btnEBx.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEBx.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEBx.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEBx.ForeColor = System.Drawing.Color.White
        Me.btnEBx.Location = New System.Drawing.Point(156, 123)
        Me.btnEBx.Name = "btnEBx"
        Me.btnEBx.Size = New System.Drawing.Size(72, 36)
        Me.btnEBx.TabIndex = 18
        Me.btnEBx.Text = "x"
        '
        'btnEB0
        '
        Me.btnEB0.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB0.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB0.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB0.ForeColor = System.Drawing.Color.White
        Me.btnEB0.Location = New System.Drawing.Point(79, 123)
        Me.btnEB0.Name = "btnEB0"
        Me.btnEB0.Size = New System.Drawing.Size(71, 36)
        Me.btnEB0.TabIndex = 17
        Me.btnEB0.Text = "0"
        '
        'btnEBDot
        '
        Me.btnEBDot.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEBDot.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEBDot.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEBDot.ForeColor = System.Drawing.Color.White
        Me.btnEBDot.Location = New System.Drawing.Point(3, 123)
        Me.btnEBDot.Name = "btnEBDot"
        Me.btnEBDot.Size = New System.Drawing.Size(70, 36)
        Me.btnEBDot.TabIndex = 16
        Me.btnEBDot.Text = "."
        '
        'btnEB9
        '
        Me.btnEB9.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB9.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB9.ForeColor = System.Drawing.Color.White
        Me.btnEB9.Location = New System.Drawing.Point(156, 82)
        Me.btnEB9.Name = "btnEB9"
        Me.btnEB9.Size = New System.Drawing.Size(72, 35)
        Me.btnEB9.TabIndex = 15
        Me.btnEB9.Text = "9"
        '
        'btnEB8
        '
        Me.btnEB8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB8.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB8.ForeColor = System.Drawing.Color.White
        Me.btnEB8.Location = New System.Drawing.Point(79, 82)
        Me.btnEB8.Name = "btnEB8"
        Me.btnEB8.Size = New System.Drawing.Size(71, 35)
        Me.btnEB8.TabIndex = 14
        Me.btnEB8.Text = "8"
        '
        'btnEB4
        '
        Me.btnEB4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB4.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB4.ForeColor = System.Drawing.Color.White
        Me.btnEB4.Location = New System.Drawing.Point(3, 43)
        Me.btnEB4.Name = "btnEB4"
        Me.btnEB4.Size = New System.Drawing.Size(70, 33)
        Me.btnEB4.TabIndex = 30
        Me.btnEB4.Text = "4"
        '
        'btnEB6
        '
        Me.btnEB6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB6.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB6.ForeColor = System.Drawing.Color.White
        Me.btnEB6.Location = New System.Drawing.Point(156, 43)
        Me.btnEB6.Name = "btnEB6"
        Me.btnEB6.Size = New System.Drawing.Size(72, 33)
        Me.btnEB6.TabIndex = 12
        Me.btnEB6.Text = "6"
        '
        'btnEB5
        '
        Me.btnEB5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB5.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB5.ForeColor = System.Drawing.Color.White
        Me.btnEB5.Location = New System.Drawing.Point(79, 43)
        Me.btnEB5.Name = "btnEB5"
        Me.btnEB5.Size = New System.Drawing.Size(71, 33)
        Me.btnEB5.TabIndex = 11
        Me.btnEB5.Text = "5"
        '
        'btnEB7
        '
        Me.btnEB7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB7.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB7.ForeColor = System.Drawing.Color.White
        Me.btnEB7.Location = New System.Drawing.Point(3, 82)
        Me.btnEB7.Name = "btnEB7"
        Me.btnEB7.Size = New System.Drawing.Size(70, 35)
        Me.btnEB7.TabIndex = 13
        Me.btnEB7.Text = "7"
        '
        'btnEB3
        '
        Me.btnEB3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB3.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB3.ForeColor = System.Drawing.Color.White
        Me.btnEB3.Location = New System.Drawing.Point(156, 3)
        Me.btnEB3.Name = "btnEB3"
        Me.btnEB3.Size = New System.Drawing.Size(72, 34)
        Me.btnEB3.TabIndex = 9
        Me.btnEB3.Text = "3"
        '
        'btnEB1
        '
        Me.btnEB1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB1.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB1.ForeColor = System.Drawing.Color.White
        Me.btnEB1.Location = New System.Drawing.Point(3, 3)
        Me.btnEB1.Name = "btnEB1"
        Me.btnEB1.Size = New System.Drawing.Size(70, 34)
        Me.btnEB1.TabIndex = 7
        Me.btnEB1.Text = "1"
        '
        'btnEB2
        '
        Me.btnEB2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEB2.BackColor = System.Drawing.Color.DarkKhaki
        Me.btnEB2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEB2.ForeColor = System.Drawing.Color.White
        Me.btnEB2.Location = New System.Drawing.Point(79, 3)
        Me.btnEB2.Name = "btnEB2"
        Me.btnEB2.Size = New System.Drawing.Size(71, 34)
        Me.btnEB2.TabIndex = 8
        Me.btnEB2.Text = "2"
        '
        'lblCurrencyValEB
        '
        Me.lblCurrencyValEB.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCurrencyValEB.AutoSize = True
        Me.lblCurrencyValEB.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyValEB.IsDerivedStyle = True
        Me.lblCurrencyValEB.Location = New System.Drawing.Point(435, 487)
        Me.lblCurrencyValEB.Name = "lblCurrencyValEB"
        Me.lblCurrencyValEB.Size = New System.Drawing.Size(53, 20)
        Me.lblCurrencyValEB.Style = MetroSet_UI.Enums.Style.Light
        Me.lblCurrencyValEB.StyleManager = Me.StyleManager1
        Me.lblCurrencyValEB.TabIndex = 426
        Me.lblCurrencyValEB.Text = "lblVal"
        Me.lblCurrencyValEB.ThemeAuthor = "Narwin"
        Me.lblCurrencyValEB.ThemeName = "MetroLight"
        Me.lblCurrencyValEB.Visible = False
        '
        'lblCurrencyEB
        '
        Me.lblCurrencyEB.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCurrencyEB.AutoSize = True
        Me.lblCurrencyEB.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyEB.IsDerivedStyle = True
        Me.lblCurrencyEB.Location = New System.Drawing.Point(339, 486)
        Me.lblCurrencyEB.Name = "lblCurrencyEB"
        Me.lblCurrencyEB.Size = New System.Drawing.Size(53, 20)
        Me.lblCurrencyEB.Style = MetroSet_UI.Enums.Style.Light
        Me.lblCurrencyEB.StyleManager = Me.StyleManager1
        Me.lblCurrencyEB.TabIndex = 425
        Me.lblCurrencyEB.Text = "العملة :"
        Me.lblCurrencyEB.ThemeAuthor = "Narwin"
        Me.lblCurrencyEB.ThemeName = "MetroLight"
        Me.lblCurrencyEB.Visible = False
        '
        'flpItemsEB
        '
        Me.flpItemsEB.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpItemsEB.Location = New System.Drawing.Point(644, 33)
        Me.flpItemsEB.Name = "flpItemsEB"
        Me.flpItemsEB.Size = New System.Drawing.Size(356, 334)
        Me.flpItemsEB.TabIndex = 422
        '
        'flpCategoriesEB
        '
        Me.flpCategoriesEB.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpCategoriesEB.Location = New System.Drawing.Point(495, 7)
        Me.flpCategoriesEB.Name = "flpCategoriesEB"
        Me.flpCategoriesEB.Size = New System.Drawing.Size(141, 656)
        Me.flpCategoriesEB.TabIndex = 421
        '
        'flpEB
        '
        Me.flpEB.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpEB.Location = New System.Drawing.Point(9, 458)
        Me.flpEB.Name = "flpEB"
        Me.flpEB.Size = New System.Drawing.Size(116, 197)
        Me.flpEB.TabIndex = 409
        Me.flpEB.Visible = False
        '
        'btnChangeQty3
        '
        Me.btnChangeQty3.BackColor = System.Drawing.Color.SteelBlue
        Me.btnChangeQty3.Enabled = False
        Me.btnChangeQty3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeQty3.Location = New System.Drawing.Point(9, 201)
        Me.btnChangeQty3.Name = "btnChangeQty3"
        Me.btnChangeQty3.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeQty3.TabIndex = 407
        Me.btnChangeQty3.Text = "تغيير الكمية"
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.btnUpdate.Enabled = False
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUpdate.Location = New System.Drawing.Point(253, 561)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(116, 47)
        Me.btnUpdate.TabIndex = 406
        Me.btnUpdate.Text = "تحديث"
        '
        'btnNotes3
        '
        Me.btnNotes3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnNotes3.BackColor = System.Drawing.Color.Teal
        Me.btnNotes3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNotes3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNotes3.Location = New System.Drawing.Point(253, 511)
        Me.btnNotes3.Name = "btnNotes3"
        Me.btnNotes3.Size = New System.Drawing.Size(116, 47)
        Me.btnNotes3.TabIndex = 405
        Me.btnNotes3.Text = "ملاحظات الفاتورة"
        '
        'btnPrint4
        '
        Me.btnPrint4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPrint4.BackColor = System.Drawing.Color.Crimson
        Me.btnPrint4.Enabled = False
        Me.btnPrint4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPrint4.Location = New System.Drawing.Point(375, 512)
        Me.btnPrint4.Name = "btnPrint4"
        Me.btnPrint4.Size = New System.Drawing.Size(116, 47)
        Me.btnPrint4.TabIndex = 404
        Me.btnPrint4.Text = "طباعه"
        '
        'btnGetData4
        '
        Me.btnGetData4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnGetData4.BackColor = System.Drawing.Color.SeaGreen
        Me.btnGetData4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnGetData4.Location = New System.Drawing.Point(375, 562)
        Me.btnGetData4.Name = "btnGetData4"
        Me.btnGetData4.Size = New System.Drawing.Size(116, 47)
        Me.btnGetData4.TabIndex = 403
        Me.btnGetData4.Text = "&الحصول على معلومات"
        '
        'btnCancel3
        '
        Me.btnCancel3.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnCancel3.Enabled = False
        Me.btnCancel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCancel3.Location = New System.Drawing.Point(10, 148)
        Me.btnCancel3.Name = "btnCancel3"
        Me.btnCancel3.Size = New System.Drawing.Size(116, 47)
        Me.btnCancel3.TabIndex = 402
        Me.btnCancel3.Text = "الغاء"
        '
        'btnDelete4
        '
        Me.btnDelete4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete4.BackColor = System.Drawing.Color.SlateBlue
        Me.btnDelete4.Enabled = False
        Me.btnDelete4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDelete4.Location = New System.Drawing.Point(132, 562)
        Me.btnDelete4.Name = "btnDelete4"
        Me.btnDelete4.Size = New System.Drawing.Size(116, 47)
        Me.btnDelete4.TabIndex = 399
        Me.btnDelete4.Text = "مسح"
        '
        'btnNewBill4
        '
        Me.btnNewBill4.BackColor = System.Drawing.Color.DeepPink
        Me.btnNewBill4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewBill4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNewBill4.Location = New System.Drawing.Point(9, 254)
        Me.btnNewBill4.Name = "btnNewBill4"
        Me.btnNewBill4.Size = New System.Drawing.Size(116, 47)
        Me.btnNewBill4.TabIndex = 401
        Me.btnNewBill4.Text = "فاتورة جديدة"
        '
        'btnSave4
        '
        Me.btnSave4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave4.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnSave4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSave4.Location = New System.Drawing.Point(132, 512)
        Me.btnSave4.Name = "btnSave4"
        Me.btnSave4.Size = New System.Drawing.Size(116, 47)
        Me.btnSave4.TabIndex = 398
        Me.btnSave4.Text = "طباعه + حفظ"
        '
        'btnChangeRate3
        '
        Me.btnChangeRate3.BackColor = System.Drawing.Color.BlueViolet
        Me.btnChangeRate3.Enabled = False
        Me.btnChangeRate3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeRate3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnChangeRate3.Location = New System.Drawing.Point(10, 200)
        Me.btnChangeRate3.Name = "btnChangeRate3"
        Me.btnChangeRate3.Size = New System.Drawing.Size(116, 47)
        Me.btnChangeRate3.TabIndex = 400
        Me.btnChangeRate3.Text = "تغيير السعر"
        Me.btnChangeRate3.Visible = False
        '
        'btnPlus3
        '
        Me.btnPlus3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPlus3.Enabled = False
        Me.btnPlus3.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlus3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPlus3.Location = New System.Drawing.Point(10, 42)
        Me.btnPlus3.Name = "btnPlus3"
        Me.btnPlus3.Size = New System.Drawing.Size(40, 50)
        Me.btnPlus3.TabIndex = 396
        Me.btnPlus3.Text = "+"
        '
        'btnMinus3
        '
        Me.btnMinus3.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnMinus3.Enabled = False
        Me.btnMinus3.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinus3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnMinus3.Location = New System.Drawing.Point(10, 95)
        Me.btnMinus3.Name = "btnMinus3"
        Me.btnMinus3.Size = New System.Drawing.Size(116, 47)
        Me.btnMinus3.TabIndex = 397
        Me.btnMinus3.Text = "-"
        '
        'lblBalance3
        '
        Me.lblBalance3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblBalance3.AutoSize = True
        Me.lblBalance3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance3.IsDerivedStyle = True
        Me.lblBalance3.Location = New System.Drawing.Point(213, 488)
        Me.lblBalance3.Name = "lblBalance3"
        Me.lblBalance3.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance3.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBalance3.StyleManager = Me.StyleManager1
        Me.lblBalance3.TabIndex = 395
        Me.lblBalance3.Text = "0.00"
        Me.lblBalance3.ThemeAuthor = "Narwin"
        Me.lblBalance3.ThemeName = "MetroLight"
        '
        'Label35
        '
        Me.Label35.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.IsDerivedStyle = True
        Me.Label35.Location = New System.Drawing.Point(128, 488)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(73, 20)
        Me.Label35.Style = MetroSet_UI.Enums.Style.Light
        Me.Label35.StyleManager = Me.StyleManager1
        Me.Label35.TabIndex = 394
        Me.Label35.Text = "المطلوب : "
        Me.Label35.ThemeAuthor = "Narwin"
        Me.Label35.ThemeName = "MetroLight"
        '
        'DataGridView5
        '
        Me.DataGridView5.AllowUserToAddRows = False
        Me.DataGridView5.AllowUserToDeleteRows = False
        DataGridViewCellStyle71.BackColor = System.Drawing.Color.FloralWhite
        Me.DataGridView5.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle71
        Me.DataGridView5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DataGridView5.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView5.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle72.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle72.BackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle72.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle72.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle72.SelectionBackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle72.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle72.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView5.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle72
        Me.DataGridView5.ColumnHeadersHeight = 24
        Me.DataGridView5.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn34, Me.DataGridViewTextBoxColumn35, Me.DataGridViewTextBoxColumn36, Me.DataGridViewTextBoxColumn37, Me.DataGridViewTextBoxColumn38, Me.DataGridViewTextBoxColumn39, Me.DataGridViewTextBoxColumn40, Me.DataGridViewTextBoxColumn41, Me.DataGridViewTextBoxColumn42, Me.DataGridViewTextBoxColumn43, Me.Column25, Me.Column26, Me.DataGridViewTextBoxColumn44, Me.DataGridViewTextBoxColumn45, Me.Column29, Me.Column35})
        Me.DataGridView5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DataGridView5.EnableHeadersVisualStyles = False
        Me.DataGridView5.GridColor = System.Drawing.Color.White
        Me.DataGridView5.Location = New System.Drawing.Point(132, 83)
        Me.DataGridView5.MultiSelect = False
        Me.DataGridView5.Name = "DataGridView5"
        Me.DataGridView5.ReadOnly = True
        Me.DataGridView5.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle85.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle85.BackColor = System.Drawing.Color.LightSeaGreen
        DataGridViewCellStyle85.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle85.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle85.SelectionBackColor = System.Drawing.Color.Orange
        DataGridViewCellStyle85.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle85.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView5.RowHeadersDefaultCellStyle = DataGridViewCellStyle85
        Me.DataGridView5.RowHeadersVisible = False
        Me.DataGridView5.RowHeadersWidth = 25
        Me.DataGridView5.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle86.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle86.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle86.SelectionBackColor = System.Drawing.Color.MediumTurquoise
        DataGridViewCellStyle86.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView5.RowsDefaultCellStyle = DataGridViewCellStyle86
        Me.DataGridView5.RowTemplate.Height = 60
        Me.DataGridView5.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridView5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView5.Size = New System.Drawing.Size(359, 399)
        Me.DataGridView5.TabIndex = 393
        '
        'DataGridViewTextBoxColumn34
        '
        Me.DataGridViewTextBoxColumn34.HeaderText = "اسم العنصر"
        Me.DataGridViewTextBoxColumn34.Name = "DataGridViewTextBoxColumn34"
        Me.DataGridViewTextBoxColumn34.ReadOnly = True
        Me.DataGridViewTextBoxColumn34.Width = 150
        '
        'DataGridViewTextBoxColumn35
        '
        DataGridViewCellStyle73.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn35.DefaultCellStyle = DataGridViewCellStyle73
        Me.DataGridViewTextBoxColumn35.HeaderText = "السعر"
        Me.DataGridViewTextBoxColumn35.Name = "DataGridViewTextBoxColumn35"
        Me.DataGridViewTextBoxColumn35.ReadOnly = True
        '
        'DataGridViewTextBoxColumn36
        '
        DataGridViewCellStyle74.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn36.DefaultCellStyle = DataGridViewCellStyle74
        Me.DataGridViewTextBoxColumn36.HeaderText = "الكمية."
        Me.DataGridViewTextBoxColumn36.Name = "DataGridViewTextBoxColumn36"
        Me.DataGridViewTextBoxColumn36.ReadOnly = True
        '
        'DataGridViewTextBoxColumn37
        '
        DataGridViewCellStyle75.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn37.DefaultCellStyle = DataGridViewCellStyle75
        Me.DataGridViewTextBoxColumn37.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn37.Name = "DataGridViewTextBoxColumn37"
        Me.DataGridViewTextBoxColumn37.ReadOnly = True
        '
        'DataGridViewTextBoxColumn38
        '
        DataGridViewCellStyle76.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn38.DefaultCellStyle = DataGridViewCellStyle76
        Me.DataGridViewTextBoxColumn38.HeaderText = "Discount %"
        Me.DataGridViewTextBoxColumn38.Name = "DataGridViewTextBoxColumn38"
        Me.DataGridViewTextBoxColumn38.ReadOnly = True
        '
        'DataGridViewTextBoxColumn39
        '
        DataGridViewCellStyle77.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn39.DefaultCellStyle = DataGridViewCellStyle77
        Me.DataGridViewTextBoxColumn39.HeaderText = "Discount"
        Me.DataGridViewTextBoxColumn39.Name = "DataGridViewTextBoxColumn39"
        Me.DataGridViewTextBoxColumn39.ReadOnly = True
        '
        'DataGridViewTextBoxColumn40
        '
        DataGridViewCellStyle78.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn40.DefaultCellStyle = DataGridViewCellStyle78
        Me.DataGridViewTextBoxColumn40.HeaderText = "ST %"
        Me.DataGridViewTextBoxColumn40.Name = "DataGridViewTextBoxColumn40"
        Me.DataGridViewTextBoxColumn40.ReadOnly = True
        Me.DataGridViewTextBoxColumn40.Visible = False
        '
        'DataGridViewTextBoxColumn41
        '
        DataGridViewCellStyle79.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn41.DefaultCellStyle = DataGridViewCellStyle79
        Me.DataGridViewTextBoxColumn41.HeaderText = "ST Amount"
        Me.DataGridViewTextBoxColumn41.Name = "DataGridViewTextBoxColumn41"
        Me.DataGridViewTextBoxColumn41.ReadOnly = True
        Me.DataGridViewTextBoxColumn41.Visible = False
        '
        'DataGridViewTextBoxColumn42
        '
        DataGridViewCellStyle80.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn42.DefaultCellStyle = DataGridViewCellStyle80
        Me.DataGridViewTextBoxColumn42.HeaderText = "HST %"
        Me.DataGridViewTextBoxColumn42.Name = "DataGridViewTextBoxColumn42"
        Me.DataGridViewTextBoxColumn42.ReadOnly = True
        '
        'DataGridViewTextBoxColumn43
        '
        DataGridViewCellStyle81.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn43.DefaultCellStyle = DataGridViewCellStyle81
        Me.DataGridViewTextBoxColumn43.HeaderText = "HST Amt"
        Me.DataGridViewTextBoxColumn43.Name = "DataGridViewTextBoxColumn43"
        Me.DataGridViewTextBoxColumn43.ReadOnly = True
        '
        'Column25
        '
        DataGridViewCellStyle82.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column25.DefaultCellStyle = DataGridViewCellStyle82
        Me.Column25.HeaderText = "SC %"
        Me.Column25.Name = "Column25"
        Me.Column25.ReadOnly = True
        Me.Column25.Visible = False
        '
        'Column26
        '
        DataGridViewCellStyle83.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column26.DefaultCellStyle = DataGridViewCellStyle83
        Me.Column26.HeaderText = "SC Amount"
        Me.Column26.Name = "Column26"
        Me.Column26.ReadOnly = True
        Me.Column26.Visible = False
        '
        'DataGridViewTextBoxColumn44
        '
        DataGridViewCellStyle84.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn44.DefaultCellStyle = DataGridViewCellStyle84
        Me.DataGridViewTextBoxColumn44.HeaderText = "Total Amt."
        Me.DataGridViewTextBoxColumn44.Name = "DataGridViewTextBoxColumn44"
        Me.DataGridViewTextBoxColumn44.ReadOnly = True
        '
        'DataGridViewTextBoxColumn45
        '
        Me.DataGridViewTextBoxColumn45.HeaderText = "Notes"
        Me.DataGridViewTextBoxColumn45.Name = "DataGridViewTextBoxColumn45"
        Me.DataGridViewTextBoxColumn45.ReadOnly = True
        '
        'Column29
        '
        Me.Column29.HeaderText = "TempDesc"
        Me.Column29.Name = "Column29"
        Me.Column29.ReadOnly = True
        Me.Column29.Visible = False
        '
        'Column35
        '
        Me.Column35.HeaderText = "Category"
        Me.Column35.Name = "Column35"
        Me.Column35.ReadOnly = True
        Me.Column35.Visible = False
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.IsDerivedStyle = True
        Me.Label31.Location = New System.Drawing.Point(163, 9)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(95, 20)
        Me.Label31.Style = MetroSet_UI.Enums.Style.Light
        Me.Label31.StyleManager = Me.StyleManager1
        Me.Label31.TabIndex = 388
        Me.Label31.Text = "طريقة الدفع : "
        Me.Label31.ThemeAuthor = "Narwin"
        Me.Label31.ThemeName = "MetroLight"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.IsDerivedStyle = True
        Me.Label32.Location = New System.Drawing.Point(6, 9)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(102, 20)
        Me.Label32.Style = MetroSet_UI.Enums.Style.Light
        Me.Label32.StyleManager = Me.StyleManager1
        Me.Label32.TabIndex = 386
        Me.Label32.Text = "رقم الفاتورة. : "
        Me.Label32.ThemeAuthor = "Narwin"
        Me.Label32.ThemeName = "MetroLight"
        '
        'lblBillNo3
        '
        Me.lblBillNo3.AutoSize = True
        Me.lblBillNo3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillNo3.IsDerivedStyle = True
        Me.lblBillNo3.Location = New System.Drawing.Point(84, 9)
        Me.lblBillNo3.Name = "lblBillNo3"
        Me.lblBillNo3.Size = New System.Drawing.Size(73, 20)
        Me.lblBillNo3.Style = MetroSet_UI.Enums.Style.Light
        Me.lblBillNo3.StyleManager = Me.StyleManager1
        Me.lblBillNo3.TabIndex = 387
        Me.lblBillNo3.Text = "lblBillNo"
        Me.lblBillNo3.ThemeAuthor = "Narwin"
        Me.lblBillNo3.ThemeName = "MetroLight"
        '
        'btnPizza4
        '
        Me.btnPizza4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPizza4.BackColor = System.Drawing.Color.SaddleBrown
        Me.btnPizza4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizza4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizza4.Location = New System.Drawing.Point(375, 511)
        Me.btnPizza4.Name = "btnPizza4"
        Me.btnPizza4.Size = New System.Drawing.Size(116, 47)
        Me.btnPizza4.TabIndex = 443
        Me.btnPizza4.Text = "بيتزا"
        Me.btnPizza4.Visible = False
        '
        'TabPage6
        '
        Me.TabPage6.BaseColor = System.Drawing.Color.White
        Me.TabPage6.Controls.Add(Me.Button10)
        Me.TabPage6.Controls.Add(Me.Label60)
        Me.TabPage6.Controls.Add(Me.TextBox9)
        Me.TabPage6.Controls.Add(Me.DataGridView6)
        Me.TabPage6.Controls.Add(Me.Label76)
        Me.TabPage6.Controls.Add(Me.DataGridView8)
        Me.TabPage6.Font = Nothing
        Me.TabPage6.ImageIndex = 0
        Me.TabPage6.ImageKey = Nothing
        Me.TabPage6.IsDerivedStyle = True
        Me.TabPage6.Location = New System.Drawing.Point(4, 39)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage6.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage6.StyleManager = Me.StyleManager1
        Me.TabPage6.TabIndex = 0
        Me.TabPage6.Text = "تسديد اقساط"
        Me.TabPage6.ThemeAuthor = "Narwin"
        Me.TabPage6.ThemeName = "MetroLite"
        Me.TabPage6.ToolTipText = Nothing
        '
        'Button10
        '
        Me.Button10.BackColor = System.Drawing.Color.SpringGreen
        Me.Button10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button10.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button10.Location = New System.Drawing.Point(5, 78)
        Me.Button10.Name = "Button10"
        Me.Button10.Size = New System.Drawing.Size(113, 47)
        Me.Button10.TabIndex = 402
        Me.Button10.Text = "رجوع"
        Me.Button10.Visible = False
        '
        'Label60
        '
        Me.Label60.AutoSize = True
        Me.Label60.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label60.IsDerivedStyle = True
        Me.Label60.Location = New System.Drawing.Point(329, 47)
        Me.Label60.Name = "Label60"
        Me.Label60.Size = New System.Drawing.Size(86, 17)
        Me.Label60.Style = MetroSet_UI.Enums.Style.Light
        Me.Label60.StyleManager = Me.StyleManager1
        Me.Label60.TabIndex = 393
        Me.Label60.Text = "بحث بأسم العميل:"
        Me.Label60.ThemeAuthor = "Narwin"
        Me.Label60.ThemeName = "MetroLight"
        '
        'TextBox9
        '
        Me.TextBox9.Location = New System.Drawing.Point(440, 44)
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New System.Drawing.Size(255, 23)
        Me.TextBox9.TabIndex = 392
        '
        'DataGridView6
        '
        Me.DataGridView6.AllowUserToAddRows = False
        Me.DataGridView6.AllowUserToDeleteRows = False
        Me.DataGridView6.AllowUserToResizeColumns = False
        Me.DataGridView6.AllowUserToResizeRows = False
        Me.DataGridView6.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle55
        Me.DataGridView6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView6.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView6.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView6.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView6.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView6.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        Me.DataGridView6.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView6.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle56
        Me.DataGridView6.ColumnHeadersHeight = 30
        Me.DataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView6.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column37, Me.Column43, Me.Column44, Me.Column45, Me.Column46, Me.Column47, Me.Column48, Me.Column49, Me.Column50})
        DataGridViewCellStyle87.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle87.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle87.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle87.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle87.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle87.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle87.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView6.DefaultCellStyle = DataGridViewCellStyle87
        Me.DataGridView6.EnableHeadersVisualStyles = False
        Me.DataGridView6.GridColor = System.Drawing.Color.White
        Me.DataGridView6.Location = New System.Drawing.Point(5, 131)
        Me.DataGridView6.MultiSelect = False
        Me.DataGridView6.Name = "DataGridView6"
        Me.DataGridView6.ReadOnly = True
        Me.DataGridView6.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView6.RowHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView6.RowHeadersVisible = False
        Me.DataGridView6.RowHeadersWidth = 40
        Me.DataGridView6.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle88.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle88.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle88.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle88.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle88.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle88.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle88.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView6.RowsDefaultCellStyle = DataGridViewCellStyle88
        Me.DataGridView6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView6.Size = New System.Drawing.Size(998, 462)
        Me.DataGridView6.TabIndex = 1
        Me.DataGridView6.Visible = False
        '
        'Column37
        '
        Me.Column37.HeaderText = "اسم العميل"
        Me.Column37.Name = "Column37"
        Me.Column37.ReadOnly = True
        '
        'Column43
        '
        Me.Column43.HeaderText = "رقم الفاتورة"
        Me.Column43.Name = "Column43"
        Me.Column43.ReadOnly = True
        '
        'Column44
        '
        Me.Column44.HeaderText = "قيمة القسط"
        Me.Column44.Name = "Column44"
        Me.Column44.ReadOnly = True
        '
        'Column45
        '
        Me.Column45.HeaderText = "تاريخ الاستحقاق"
        Me.Column45.Name = "Column45"
        Me.Column45.ReadOnly = True
        '
        'Column46
        '
        Me.Column46.HeaderText = "id"
        Me.Column46.Name = "Column46"
        Me.Column46.ReadOnly = True
        Me.Column46.Visible = False
        '
        'Column47
        '
        Me.Column47.HeaderText = "bill_id"
        Me.Column47.Name = "Column47"
        Me.Column47.ReadOnly = True
        Me.Column47.Visible = False
        '
        'Column48
        '
        Me.Column48.HeaderText = "cust_id"
        Me.Column48.Name = "Column48"
        Me.Column48.ReadOnly = True
        Me.Column48.Visible = False
        '
        'Column49
        '
        Me.Column49.HeaderText = "reming"
        Me.Column49.Name = "Column49"
        Me.Column49.ReadOnly = True
        Me.Column49.Visible = False
        '
        'Column50
        '
        Me.Column50.HeaderText = "remingc"
        Me.Column50.Name = "Column50"
        Me.Column50.ReadOnly = True
        Me.Column50.Visible = False
        '
        'Label76
        '
        Me.Label76.AutoSize = True
        Me.Label76.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label76.IsDerivedStyle = True
        Me.Label76.Location = New System.Drawing.Point(453, 311)
        Me.Label76.Name = "Label76"
        Me.Label76.Size = New System.Drawing.Size(86, 17)
        Me.Label76.Style = MetroSet_UI.Enums.Style.Light
        Me.Label76.StyleManager = Me.StyleManager1
        Me.Label76.TabIndex = 399
        Me.Label76.Text = "بحث بأسم العميل:"
        Me.Label76.ThemeAuthor = "Narwin"
        Me.Label76.ThemeName = "MetroLight"
        Me.Label76.Visible = False
        '
        'DataGridView8
        '
        Me.DataGridView8.AllowUserToAddRows = False
        Me.DataGridView8.AllowUserToDeleteRows = False
        Me.DataGridView8.AllowUserToResizeColumns = False
        Me.DataGridView8.AllowUserToResizeRows = False
        Me.DataGridView8.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle55
        Me.DataGridView8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView8.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView8.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView8.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView8.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView8.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        Me.DataGridView8.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView8.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle56
        Me.DataGridView8.ColumnHeadersHeight = 30
        Me.DataGridView8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView8.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn64, Me.DataGridViewTextBoxColumn65, Me.DataGridViewTextBoxColumn66, Me.DataGridViewTextBoxColumn67})
        DataGridViewCellStyle89.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle89.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle89.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle89.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle89.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle89.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle89.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView8.DefaultCellStyle = DataGridViewCellStyle89
        Me.DataGridView8.EnableHeadersVisualStyles = False
        Me.DataGridView8.GridColor = System.Drawing.Color.White
        Me.DataGridView8.Location = New System.Drawing.Point(5, 131)
        Me.DataGridView8.MultiSelect = False
        Me.DataGridView8.Name = "DataGridView8"
        Me.DataGridView8.ReadOnly = True
        Me.DataGridView8.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView8.RowHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView8.RowHeadersVisible = False
        Me.DataGridView8.RowHeadersWidth = 40
        Me.DataGridView8.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle90.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle90.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle90.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle90.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle90.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle90.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle90.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView8.RowsDefaultCellStyle = DataGridViewCellStyle90
        Me.DataGridView8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView8.Size = New System.Drawing.Size(998, 473)
        Me.DataGridView8.TabIndex = 1
        '
        'DataGridViewTextBoxColumn64
        '
        Me.DataGridViewTextBoxColumn64.HeaderText = "id"
        Me.DataGridViewTextBoxColumn64.Name = "DataGridViewTextBoxColumn64"
        Me.DataGridViewTextBoxColumn64.ReadOnly = True
        Me.DataGridViewTextBoxColumn64.Visible = False
        '
        'DataGridViewTextBoxColumn65
        '
        Me.DataGridViewTextBoxColumn65.HeaderText = "اسم العميل"
        Me.DataGridViewTextBoxColumn65.Name = "DataGridViewTextBoxColumn65"
        Me.DataGridViewTextBoxColumn65.ReadOnly = True
        '
        'DataGridViewTextBoxColumn66
        '
        Me.DataGridViewTextBoxColumn66.HeaderText = "العنوان"
        Me.DataGridViewTextBoxColumn66.Name = "DataGridViewTextBoxColumn66"
        Me.DataGridViewTextBoxColumn66.ReadOnly = True
        '
        'DataGridViewTextBoxColumn67
        '
        Me.DataGridViewTextBoxColumn67.HeaderText = "رقم العميل"
        Me.DataGridViewTextBoxColumn67.Name = "DataGridViewTextBoxColumn67"
        Me.DataGridViewTextBoxColumn67.ReadOnly = True
        '
        'TabPage7
        '
        Me.TabPage7.BaseColor = System.Drawing.Color.White
        Me.TabPage7.Controls.Add(Me.Label77)
        Me.TabPage7.Controls.Add(Me.dis1)
        Me.TabPage7.Controls.Add(Me.Button11)
        Me.TabPage7.Controls.Add(Me.Label29)
        Me.TabPage7.Controls.Add(Me.TextBox10)
        Me.TabPage7.Controls.Add(Me.DataGridView9)
        Me.TabPage7.Controls.Add(Me.DataGridView10)
        Me.TabPage7.Font = Nothing
        Me.TabPage7.ImageIndex = 0
        Me.TabPage7.ImageKey = Nothing
        Me.TabPage7.IsDerivedStyle = True
        Me.TabPage7.Location = New System.Drawing.Point(4, 39)
        Me.TabPage7.Name = "TabPage7"
        Me.TabPage7.Size = New System.Drawing.Size(1003, 671)
        Me.TabPage7.Style = MetroSet_UI.Enums.Style.Light
        Me.TabPage7.StyleManager = Me.StyleManager1
        Me.TabPage7.TabIndex = 5
        Me.TabPage7.Text = "تسجيل فاتورة مرتجع"
        Me.TabPage7.ThemeAuthor = "Narwin"
        Me.TabPage7.ThemeName = "MetroLite"
        Me.TabPage7.ToolTipText = Nothing
        '
        'Label77
        '
        Me.Label77.AutoSize = True
        Me.Label77.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label77.IsDerivedStyle = True
        Me.Label77.Location = New System.Drawing.Point(601, 28)
        Me.Label77.Name = "Label77"
        Me.Label77.Size = New System.Drawing.Size(59, 17)
        Me.Label77.Style = MetroSet_UI.Enums.Style.Light
        Me.Label77.StyleManager = Me.StyleManager1
        Me.Label77.TabIndex = 403
        Me.Label77.Text = "Label77"
        Me.Label77.ThemeAuthor = "Narwin"
        Me.Label77.ThemeName = "MetroLight"
        Me.Label77.Visible = False
        '
        'dis1
        '
        Me.dis1.AutoSize = True
        Me.dis1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.dis1.IsDerivedStyle = True
        Me.dis1.Location = New System.Drawing.Point(574, 96)
        Me.dis1.Name = "dis1"
        Me.dis1.Size = New System.Drawing.Size(59, 17)
        Me.dis1.Style = MetroSet_UI.Enums.Style.Light
        Me.dis1.StyleManager = Me.StyleManager1
        Me.dis1.TabIndex = 402
        Me.dis1.Text = "Label75"
        Me.dis1.ThemeAuthor = "Narwin"
        Me.dis1.ThemeName = "MetroLight"
        Me.dis1.Visible = False
        '
        'Button11
        '
        Me.Button11.BackColor = System.Drawing.Color.SpringGreen
        Me.Button11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button11.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button11.Location = New System.Drawing.Point(4, 83)
        Me.Button11.Name = "Button11"
        Me.Button11.Size = New System.Drawing.Size(113, 47)
        Me.Button11.TabIndex = 401
        Me.Button11.Text = "رجوع"
        Me.Button11.Visible = False
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Label29.IsDerivedStyle = True
        Me.Label29.Location = New System.Drawing.Point(327, 50)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(86, 17)
        Me.Label29.Style = MetroSet_UI.Enums.Style.Light
        Me.Label29.StyleManager = Me.StyleManager1
        Me.Label29.TabIndex = 398
        Me.Label29.Text = "بحث بأسم العميل:"
        Me.Label29.ThemeAuthor = "Narwin"
        Me.Label29.ThemeName = "MetroLight"
        '
        'TextBox10
        '
        Me.TextBox10.Location = New System.Drawing.Point(438, 47)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New System.Drawing.Size(255, 23)
        Me.TextBox10.TabIndex = 397
        '
        'DataGridView9
        '
        Me.DataGridView9.AllowUserToAddRows = False
        Me.DataGridView9.AllowUserToDeleteRows = False
        Me.DataGridView9.AllowUserToResizeColumns = False
        Me.DataGridView9.AllowUserToResizeRows = False
        Me.DataGridView9.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle55
        Me.DataGridView9.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView9.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView9.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView9.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView9.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView9.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView9.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle56
        Me.DataGridView9.ColumnHeadersHeight = 30
        Me.DataGridView9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView9.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.custname, Me.Column38, Me.billid, Me.billdate, Me.discount, Me.Column39, Me.Column40, Me.aaaaaa, Me.total, Me.paymode, Me.user, Me.id})
        Me.DataGridView9.ContextMenuStrip = Me.ContextMenuStrip2
        DataGridViewCellStyle91.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle91.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle91.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle91.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle91.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle91.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle91.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView9.DefaultCellStyle = DataGridViewCellStyle91
        Me.DataGridView9.EnableHeadersVisualStyles = False
        Me.DataGridView9.GridColor = System.Drawing.Color.White
        Me.DataGridView9.Location = New System.Drawing.Point(2, 134)
        Me.DataGridView9.MultiSelect = False
        Me.DataGridView9.Name = "DataGridView9"
        Me.DataGridView9.ReadOnly = True
        Me.DataGridView9.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView9.RowHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView9.RowHeadersVisible = False
        Me.DataGridView9.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle92.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle92.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle92.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle92.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle92.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle92.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle92.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView9.RowsDefaultCellStyle = DataGridViewCellStyle92
        Me.DataGridView9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView9.Size = New System.Drawing.Size(998, 462)
        Me.DataGridView9.TabIndex = 1
        '
        'custname
        '
        Me.custname.HeaderText = "اسم العميل"
        Me.custname.Name = "custname"
        Me.custname.ReadOnly = True
        '
        'Column38
        '
        Me.Column38.HeaderText = "رقم الهاتف "
        Me.Column38.Name = "Column38"
        Me.Column38.ReadOnly = True
        '
        'billid
        '
        Me.billid.HeaderText = "رقم الفاتورة"
        Me.billid.Name = "billid"
        Me.billid.ReadOnly = True
        '
        'billdate
        '
        Me.billdate.HeaderText = "تاريخ الفاتورة"
        Me.billdate.Name = "billdate"
        Me.billdate.ReadOnly = True
        '
        'discount
        '
        Me.discount.HeaderText = "نسبة الخصم"
        Me.discount.Name = "discount"
        Me.discount.ReadOnly = True
        '
        'Column39
        '
        Me.Column39.HeaderText = "الخصم النقدى"
        Me.Column39.Name = "Column39"
        Me.Column39.ReadOnly = True
        '
        'Column40
        '
        Me.Column40.HeaderText = "اجمالى الخصم"
        Me.Column40.Name = "Column40"
        Me.Column40.ReadOnly = True
        '
        'aaaaaa
        '
        Me.aaaaaa.HeaderText = "قيمة الفاتورة قبل الخصم"
        Me.aaaaaa.Name = "aaaaaa"
        Me.aaaaaa.ReadOnly = True
        '
        'total
        '
        Me.total.HeaderText = "قيمة الفاتورة بعد الخصم"
        Me.total.Name = "total"
        Me.total.ReadOnly = True
        '
        'paymode
        '
        Me.paymode.HeaderText = "طريقة الدفع"
        Me.paymode.Name = "paymode"
        Me.paymode.ReadOnly = True
        '
        'user
        '
        Me.user.HeaderText = "الموظف المسئول"
        Me.user.Name = "user"
        Me.user.ReadOnly = True
        '
        'id
        '
        Me.id.HeaderText = "id"
        Me.id.Name = "id"
        Me.id.ReadOnly = True
        Me.id.Visible = False
        '
        'DataGridView10
        '
        Me.DataGridView10.AllowUserToAddRows = False
        Me.DataGridView10.AllowUserToDeleteRows = False
        Me.DataGridView10.AllowUserToResizeColumns = False
        Me.DataGridView10.AllowUserToResizeRows = False
        Me.DataGridView10.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle55
        Me.DataGridView10.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView10.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView10.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView10.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView10.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView10.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView10.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle56
        Me.DataGridView10.ColumnHeadersHeight = 30
        Me.DataGridView10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle93.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle93.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle93.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle93.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle93.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle93.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle93.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView10.DefaultCellStyle = DataGridViewCellStyle93
        Me.DataGridView10.EnableHeadersVisualStyles = False
        Me.DataGridView10.GridColor = System.Drawing.Color.White
        Me.DataGridView10.Location = New System.Drawing.Point(2, 134)
        Me.DataGridView10.MultiSelect = False
        Me.DataGridView10.Name = "DataGridView10"
        Me.DataGridView10.ReadOnly = True
        Me.DataGridView10.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView10.RowHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView10.RowHeadersVisible = False
        Me.DataGridView10.RowHeadersWidth = 4
        Me.DataGridView10.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle94.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle94.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle94.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle94.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle94.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle94.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle94.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView10.RowsDefaultCellStyle = DataGridViewCellStyle94
        Me.DataGridView10.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView10.Size = New System.Drawing.Size(998, 462)
        Me.DataGridView10.TabIndex = 1
        Me.DataGridView10.Visible = False
        '
        'btnUpdateFinalBill
        '
        Me.btnUpdateFinalBill.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnUpdateFinalBill.Enabled = False
        Me.btnUpdateFinalBill.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateFinalBill.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUpdateFinalBill.Location = New System.Drawing.Point(27, 2)
        Me.btnUpdateFinalBill.Name = "btnUpdateFinalBill"
        Me.btnUpdateFinalBill.Size = New System.Drawing.Size(37, 33)
        Me.btnUpdateFinalBill.TabIndex = 392
        Me.btnUpdateFinalBill.Text = "Update"
        Me.btnUpdateFinalBill.Visible = False
        '
        'Timer2
        '
        '
        'txtDiscountPer_Food
        '
        Me.txtDiscountPer_Food.Location = New System.Drawing.Point(67, 2)
        Me.txtDiscountPer_Food.Name = "txtDiscountPer_Food"
        Me.txtDiscountPer_Food.ReadOnly = True
        Me.txtDiscountPer_Food.Size = New System.Drawing.Size(12, 27)
        Me.txtDiscountPer_Food.TabIndex = 15
        Me.txtDiscountPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountPer_Food.Visible = False
        '
        'txtAmt_Food
        '
        Me.txtAmt_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmt_Food.Location = New System.Drawing.Point(61, 5)
        Me.txtAmt_Food.Name = "txtAmt_Food"
        Me.txtAmt_Food.ReadOnly = True
        Me.txtAmt_Food.Size = New System.Drawing.Size(17, 20)
        Me.txtAmt_Food.TabIndex = 14
        Me.txtAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmt_Food.Visible = False
        '
        'txtServiceTaxAmount_Food
        '
        Me.txtServiceTaxAmount_Food.Location = New System.Drawing.Point(136, 5)
        Me.txtServiceTaxAmount_Food.Name = "txtServiceTaxAmount_Food"
        Me.txtServiceTaxAmount_Food.ReadOnly = True
        Me.txtServiceTaxAmount_Food.Size = New System.Drawing.Size(12, 27)
        Me.txtServiceTaxAmount_Food.TabIndex = 20
        Me.txtServiceTaxAmount_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxAmount_Food.Visible = False
        '
        'txtQty_Food
        '
        Me.txtQty_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty_Food.Location = New System.Drawing.Point(45, -1)
        Me.txtQty_Food.Name = "txtQty_Food"
        Me.txtQty_Food.Size = New System.Drawing.Size(20, 20)
        Me.txtQty_Food.TabIndex = 13
        Me.txtQty_Food.Text = "1"
        Me.txtQty_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQty_Food.Visible = False
        '
        'txtVATPer_Food
        '
        Me.txtVATPer_Food.Location = New System.Drawing.Point(33, 3)
        Me.txtVATPer_Food.Name = "txtVATPer_Food"
        Me.txtVATPer_Food.ReadOnly = True
        Me.txtVATPer_Food.Size = New System.Drawing.Size(14, 27)
        Me.txtVATPer_Food.TabIndex = 17
        Me.txtVATPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATPer_Food.Visible = False
        '
        'txtRate_Food
        '
        Me.txtRate_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate_Food.Location = New System.Drawing.Point(37, 6)
        Me.txtRate_Food.Name = "txtRate_Food"
        Me.txtRate_Food.Size = New System.Drawing.Size(12, 20)
        Me.txtRate_Food.TabIndex = 12
        Me.txtRate_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRate_Food.Visible = False
        '
        'txtVATAmt_Food
        '
        Me.txtVATAmt_Food.Location = New System.Drawing.Point(97, 5)
        Me.txtVATAmt_Food.Name = "txtVATAmt_Food"
        Me.txtVATAmt_Food.ReadOnly = True
        Me.txtVATAmt_Food.Size = New System.Drawing.Size(13, 27)
        Me.txtVATAmt_Food.TabIndex = 21
        Me.txtVATAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATAmt_Food.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.IsDerivedStyle = True
        Me.Label1.Location = New System.Drawing.Point(7, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(192, 32)
        Me.Label1.Style = MetroSet_UI.Enums.Style.Light
        Me.Label1.StyleManager = Me.StyleManager1
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Restaurant POS "
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label1.ThemeAuthor = "Narwin"
        Me.Label1.ThemeName = "MetroLight"
        '
        'txtServiceTaxPer_Food
        '
        Me.txtServiceTaxPer_Food.Location = New System.Drawing.Point(80, 5)
        Me.txtServiceTaxPer_Food.Name = "txtServiceTaxPer_Food"
        Me.txtServiceTaxPer_Food.ReadOnly = True
        Me.txtServiceTaxPer_Food.Size = New System.Drawing.Size(11, 27)
        Me.txtServiceTaxPer_Food.TabIndex = 16
        Me.txtServiceTaxPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxPer_Food.Visible = False
        '
        'btnSettle
        '
        Me.btnSettle.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle.BackColor = System.Drawing.Color.Brown
        Me.btnSettle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle.Location = New System.Drawing.Point(49, -21)
        Me.btnSettle.Name = "btnSettle"
        Me.btnSettle.Size = New System.Drawing.Size(30, 20)
        Me.btnSettle.TabIndex = 26
        Me.btnSettle.Text = "Settle"
        Me.btnSettle.Visible = False
        '
        'lblDateTime
        '
        Me.lblDateTime.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateTime.IsDerivedStyle = True
        Me.lblDateTime.Location = New System.Drawing.Point(519, 0)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(120, 32)
        Me.lblDateTime.Style = MetroSet_UI.Enums.Style.Light
        Me.lblDateTime.StyleManager = Me.StyleManager1
        Me.lblDateTime.TabIndex = 3
        Me.lblDateTime.Text = "DateTime"
        Me.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblDateTime.ThemeAuthor = "Narwin"
        Me.lblDateTime.ThemeName = "MetroLight"
        '
        'txtDiscountAmount_Food
        '
        Me.txtDiscountAmount_Food.Location = New System.Drawing.Point(14, 9)
        Me.txtDiscountAmount_Food.Name = "txtDiscountAmount_Food"
        Me.txtDiscountAmount_Food.ReadOnly = True
        Me.txtDiscountAmount_Food.Size = New System.Drawing.Size(10, 27)
        Me.txtDiscountAmount_Food.TabIndex = 19
        Me.txtDiscountAmount_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountAmount_Food.Visible = False
        '
        'btnSettle1
        '
        Me.btnSettle1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle1.BackColor = System.Drawing.Color.Brown
        Me.btnSettle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle1.Location = New System.Drawing.Point(41, -25)
        Me.btnSettle1.Name = "btnSettle1"
        Me.btnSettle1.Size = New System.Drawing.Size(26, 47)
        Me.btnSettle1.TabIndex = 372
        Me.btnSettle1.Text = "Settle"
        Me.btnSettle1.Visible = False
        '
        'txtTotalAmt_Food
        '
        Me.txtTotalAmt_Food.Location = New System.Drawing.Point(30, 13)
        Me.txtTotalAmt_Food.Name = "txtTotalAmt_Food"
        Me.txtTotalAmt_Food.ReadOnly = True
        Me.txtTotalAmt_Food.Size = New System.Drawing.Size(15, 27)
        Me.txtTotalAmt_Food.TabIndex = 18
        Me.txtTotalAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalAmt_Food.Visible = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.IsDerivedStyle = True
        Me.lblUser.Location = New System.Drawing.Point(354, -1)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(90, 32)
        Me.lblUser.Style = MetroSet_UI.Enums.Style.Light
        Me.lblUser.StyleManager = Me.StyleManager1
        Me.lblUser.TabIndex = 320
        Me.lblUser.Text = "lblUser"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblUser.ThemeAuthor = "Narwin"
        Me.lblUser.ThemeName = "MetroLight"
        '
        'Label30
        '
        Me.Label30.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.IsDerivedStyle = True
        Me.Label30.Location = New System.Drawing.Point(194, -2)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(162, 37)
        Me.Label30.Style = MetroSet_UI.Enums.Style.Light
        Me.Label30.StyleManager = Me.StyleManager1
        Me.Label30.TabIndex = 321
        Me.Label30.Text = "Operator ID :"
        Me.Label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label30.ThemeAuthor = "Narwin"
        Me.Label30.ThemeName = "MetroLight"
        '
        'txtSubTotal_Food
        '
        Me.txtSubTotal_Food.Location = New System.Drawing.Point(23, 2)
        Me.txtSubTotal_Food.Name = "txtSubTotal_Food"
        Me.txtSubTotal_Food.ReadOnly = True
        Me.txtSubTotal_Food.Size = New System.Drawing.Size(15, 27)
        Me.txtSubTotal_Food.TabIndex = 322
        Me.txtSubTotal_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSubTotal_Food.Visible = False
        '
        'txtCategory_Food
        '
        Me.txtCategory_Food.Location = New System.Drawing.Point(52, -1)
        Me.txtCategory_Food.Name = "txtCategory_Food"
        Me.txtCategory_Food.ReadOnly = True
        Me.txtCategory_Food.Size = New System.Drawing.Size(19, 27)
        Me.txtCategory_Food.TabIndex = 323
        Me.txtCategory_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCategory_Food.Visible = False
        '
        'txtTicketID
        '
        Me.txtTicketID.Location = New System.Drawing.Point(41, -1)
        Me.txtTicketID.Name = "txtTicketID"
        Me.txtTicketID.ReadOnly = True
        Me.txtTicketID.Size = New System.Drawing.Size(19, 27)
        Me.txtTicketID.TabIndex = 324
        Me.txtTicketID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTicketID.Visible = False
        '
        'txtFoodName
        '
        Me.txtFoodName.Location = New System.Drawing.Point(28, 5)
        Me.txtFoodName.Name = "txtFoodName"
        Me.txtFoodName.ReadOnly = True
        Me.txtFoodName.Size = New System.Drawing.Size(15, 27)
        Me.txtFoodName.TabIndex = 325
        Me.txtFoodName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFoodName.Visible = False
        '
        'btnSettle2
        '
        Me.btnSettle2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle2.BackColor = System.Drawing.Color.Brown
        Me.btnSettle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle2.Location = New System.Drawing.Point(58, -33)
        Me.btnSettle2.Name = "btnSettle2"
        Me.btnSettle2.Size = New System.Drawing.Size(23, 47)
        Me.btnSettle2.TabIndex = 370
        Me.btnSettle2.Text = "Settle"
        Me.btnSettle2.Visible = False
        '
        'lblSet
        '
        Me.lblSet.AutoSize = True
        Me.lblSet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblSet.IsDerivedStyle = True
        Me.lblSet.Location = New System.Drawing.Point(26, 2)
        Me.lblSet.Name = "lblSet"
        Me.lblSet.Size = New System.Drawing.Size(29, 17)
        Me.lblSet.Style = MetroSet_UI.Enums.Style.Light
        Me.lblSet.StyleManager = Nothing
        Me.lblSet.TabIndex = 326
        Me.lblSet.Text = "Set"
        Me.lblSet.ThemeAuthor = "Narwin"
        Me.lblSet.ThemeName = "MetroLite"
        Me.lblSet.Visible = False
        '
        'txtBillID
        '
        Me.txtBillID.Location = New System.Drawing.Point(49, 11)
        Me.txtBillID.Name = "txtBillID"
        Me.txtBillID.ReadOnly = True
        Me.txtBillID.Size = New System.Drawing.Size(15, 27)
        Me.txtBillID.TabIndex = 327
        Me.txtBillID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID.Visible = False
        '
        'txtNotes
        '
        Me.txtNotes.Location = New System.Drawing.Point(55, 2)
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(38, 32)
        Me.txtNotes.TabIndex = 0
        Me.txtNotes.Text = ""
        Me.txtNotes.Visible = False
        '
        'txtBillID1
        '
        Me.txtBillID1.Location = New System.Drawing.Point(60, -1)
        Me.txtBillID1.Name = "txtBillID1"
        Me.txtBillID1.ReadOnly = True
        Me.txtBillID1.Size = New System.Drawing.Size(19, 27)
        Me.txtBillID1.TabIndex = 328
        Me.txtBillID1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID1.Visible = False
        '
        'txtBillID2
        '
        Me.txtBillID2.Location = New System.Drawing.Point(81, -1)
        Me.txtBillID2.Name = "txtBillID2"
        Me.txtBillID2.ReadOnly = True
        Me.txtBillID2.Size = New System.Drawing.Size(19, 27)
        Me.txtBillID2.TabIndex = 329
        Me.txtBillID2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID2.Visible = False
        '
        'CBox
        '
        Me.CBox.FormattingEnabled = True
        Me.CBox.Location = New System.Drawing.Point(14, 6)
        Me.CBox.Name = "CBox"
        Me.CBox.Size = New System.Drawing.Size(10, 28)
        Me.CBox.TabIndex = 330
        Me.CBox.Visible = False
        '
        'txtDeliveryPersonID
        '
        Me.txtDeliveryPersonID.Location = New System.Drawing.Point(81, 7)
        Me.txtDeliveryPersonID.Name = "txtDeliveryPersonID"
        Me.txtDeliveryPersonID.Size = New System.Drawing.Size(10, 27)
        Me.txtDeliveryPersonID.TabIndex = 390
        Me.txtDeliveryPersonID.Visible = False
        '
        'txtCashDrawer
        '
        Me.txtCashDrawer.Location = New System.Drawing.Point(49, 7)
        Me.txtCashDrawer.Name = "txtCashDrawer"
        Me.txtCashDrawer.Size = New System.Drawing.Size(10, 27)
        Me.txtCashDrawer.TabIndex = 391
        Me.txtCashDrawer.Visible = False
        '
        'txtExchangeRate
        '
        Me.txtExchangeRate.Location = New System.Drawing.Point(33, 7)
        Me.txtExchangeRate.Name = "txtExchangeRate"
        Me.txtExchangeRate.Size = New System.Drawing.Size(10, 27)
        Me.txtExchangeRate.TabIndex = 392
        Me.txtExchangeRate.Visible = False
        '
        'pnlHeader
        '
        Me.pnlHeader.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHeader.BackColor = System.Drawing.Color.Transparent
        Me.pnlHeader.BackgroundColor = System.Drawing.Color.White
        Me.pnlHeader.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.pnlHeader.BorderThickness = 1
        Me.pnlHeader.Controls.Add(Me.MetroSetSwitch1)
        Me.pnlHeader.Controls.Add(Me.price)
        Me.pnlHeader.Controls.Add(Me.pid)
        Me.pnlHeader.Controls.Add(Me.Panel13)
        Me.pnlHeader.Controls.Add(Me.lblDateTime)
        Me.pnlHeader.Controls.Add(Me.lblUser)
        Me.pnlHeader.Controls.Add(Me.Label30)
        Me.pnlHeader.Controls.Add(Me.Label1)
        Me.pnlHeader.IsDerivedStyle = True
        Me.pnlHeader.Location = New System.Drawing.Point(4, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(902, 37)
        Me.pnlHeader.Style = MetroSet_UI.Enums.Style.Light
        Me.pnlHeader.StyleManager = Me.StyleManager1
        Me.pnlHeader.TabIndex = 2
        Me.pnlHeader.ThemeAuthor = "Narwin"
        Me.pnlHeader.ThemeName = "MetroLight"
        Me.pnlHeader.Visible = False
        '
        'MetroSetSwitch1
        '
        Me.MetroSetSwitch1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MetroSetSwitch1.BackColor = System.Drawing.Color.Transparent
        Me.MetroSetSwitch1.BackgroundColor = System.Drawing.Color.Empty
        Me.MetroSetSwitch1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(165, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(147, Byte), Integer))
        Me.MetroSetSwitch1.CheckColor = System.Drawing.Color.FromArgb(CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetSwitch1.CheckState = MetroSet_UI.Enums.CheckState.Unchecked
        Me.MetroSetSwitch1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.MetroSetSwitch1.DisabledBorderColor = System.Drawing.Color.FromArgb(CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.MetroSetSwitch1.DisabledCheckColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetSwitch1.DisabledUnCheckColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.MetroSetSwitch1.IsDerivedStyle = True
        Me.MetroSetSwitch1.Location = New System.Drawing.Point(837, 4)
        Me.MetroSetSwitch1.Name = "MetroSetSwitch1"
        Me.MetroSetSwitch1.Size = New System.Drawing.Size(58, 22)
        Me.MetroSetSwitch1.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetSwitch1.StyleManager = Me.StyleManager1
        Me.MetroSetSwitch1.Switched = False
        Me.MetroSetSwitch1.SymbolColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.MetroSetSwitch1.TabIndex = 448
        Me.MetroSetSwitch1.Text = "MetroSetSwitch1"
        Me.MetroSetSwitch1.ThemeAuthor = "Narwin"
        Me.MetroSetSwitch1.ThemeName = "MetroLight"
        Me.MetroSetSwitch1.UnCheckColor = System.Drawing.Color.FromArgb(CType(CType(155, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(155, Byte), Integer))
        '
        'price
        '
        Me.price.Location = New System.Drawing.Point(651, 11)
        Me.price.Name = "price"
        Me.price.Size = New System.Drawing.Size(100, 27)
        Me.price.TabIndex = 447
        Me.price.Visible = False
        '
        'pid
        '
        Me.pid.Location = New System.Drawing.Point(651, 3)
        Me.pid.Name = "pid"
        Me.pid.Size = New System.Drawing.Size(100, 27)
        Me.pid.TabIndex = 447
        Me.pid.Visible = False
        '
        'Panel13
        '
        Me.Panel13.BackgroundColor = System.Drawing.Color.White
        Me.Panel13.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel13.BorderThickness = 1
        Me.Panel13.Controls.Add(Me.txtNotes)
        Me.Panel13.Controls.Add(Me.txtCustID)
        Me.Panel13.Controls.Add(Me.btnUpdateFinalBill)
        Me.Panel13.Controls.Add(Me.txtTransID)
        Me.Panel13.Controls.Add(Me.K1)
        Me.Panel13.Controls.Add(Me.txtTempQty)
        Me.Panel13.Controls.Add(Me.txtBillID2)
        Me.Panel13.Controls.Add(Me.txtTempDiscountPer)
        Me.Panel13.Controls.Add(Me.txtBillID1)
        Me.Panel13.Controls.Add(Me.K4)
        Me.Panel13.Controls.Add(Me.btnSettle2)
        Me.Panel13.Controls.Add(Me.K3)
        Me.Panel13.Controls.Add(Me.txtTicketID)
        Me.Panel13.Controls.Add(Me.K2)
        Me.Panel13.Controls.Add(Me.txtCategory_Food)
        Me.Panel13.Controls.Add(Me.txtSCPer)
        Me.Panel13.Controls.Add(Me.btnSettle1)
        Me.Panel13.Controls.Add(Me.txtSCAmount)
        Me.Panel13.Controls.Add(Me.txtQty_Food)
        Me.Panel13.Controls.Add(Me.txtBillID3)
        Me.Panel13.Controls.Add(Me.lblMemberID)
        Me.Panel13.Controls.Add(Me.txtExchangeRate)
        Me.Panel13.Controls.Add(Me.txtCashDrawer)
        Me.Panel13.Controls.Add(Me.txtDeliveryPersonID)
        Me.Panel13.Controls.Add(Me.CBox)
        Me.Panel13.Controls.Add(Me.txtBillID)
        Me.Panel13.Controls.Add(Me.lblSet)
        Me.Panel13.Controls.Add(Me.txtFoodName)
        Me.Panel13.Controls.Add(Me.txtSubTotal_Food)
        Me.Panel13.Controls.Add(Me.txtTotalAmt_Food)
        Me.Panel13.Controls.Add(Me.txtDiscountAmount_Food)
        Me.Panel13.Controls.Add(Me.btnSettle)
        Me.Panel13.Controls.Add(Me.txtServiceTaxPer_Food)
        Me.Panel13.Controls.Add(Me.txtVATAmt_Food)
        Me.Panel13.Controls.Add(Me.txtRate_Food)
        Me.Panel13.Controls.Add(Me.txtVATPer_Food)
        Me.Panel13.Controls.Add(Me.txtServiceTaxAmount_Food)
        Me.Panel13.Controls.Add(Me.txtAmt_Food)
        Me.Panel13.Controls.Add(Me.txtDiscountPer_Food)
        Me.Panel13.IsDerivedStyle = True
        Me.Panel13.Location = New System.Drawing.Point(854, 12)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(10, 10)
        Me.Panel13.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel13.StyleManager = Me.StyleManager1
        Me.Panel13.TabIndex = 446
        Me.Panel13.ThemeAuthor = "Narwin"
        Me.Panel13.ThemeName = "MetroLight"
        Me.Panel13.Visible = False
        '
        'txtCustID
        '
        Me.txtCustID.Location = New System.Drawing.Point(30, 7)
        Me.txtCustID.Name = "txtCustID"
        Me.txtCustID.Size = New System.Drawing.Size(38, 27)
        Me.txtCustID.TabIndex = 445
        Me.txtCustID.Visible = False
        '
        'txtTransID
        '
        Me.txtTransID.Location = New System.Drawing.Point(37, 7)
        Me.txtTransID.Name = "txtTransID"
        Me.txtTransID.Size = New System.Drawing.Size(38, 27)
        Me.txtTransID.TabIndex = 444
        Me.txtTransID.Visible = False
        '
        'K1
        '
        Me.K1.Location = New System.Drawing.Point(111, -1)
        Me.K1.Name = "K1"
        Me.K1.ReadOnly = True
        Me.K1.Size = New System.Drawing.Size(19, 27)
        Me.K1.TabIndex = 396
        Me.K1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K1.Visible = False
        '
        'txtTempQty
        '
        Me.txtTempQty.Location = New System.Drawing.Point(14, 7)
        Me.txtTempQty.Name = "txtTempQty"
        Me.txtTempQty.Size = New System.Drawing.Size(10, 27)
        Me.txtTempQty.TabIndex = 401
        Me.txtTempQty.Visible = False
        '
        'txtTempDiscountPer
        '
        Me.txtTempDiscountPer.Location = New System.Drawing.Point(47, 9)
        Me.txtTempDiscountPer.Name = "txtTempDiscountPer"
        Me.txtTempDiscountPer.Size = New System.Drawing.Size(36, 27)
        Me.txtTempDiscountPer.TabIndex = 400
        Me.txtTempDiscountPer.Visible = False
        '
        'K4
        '
        Me.K4.Location = New System.Drawing.Point(49, 11)
        Me.K4.Name = "K4"
        Me.K4.ReadOnly = True
        Me.K4.Size = New System.Drawing.Size(15, 27)
        Me.K4.TabIndex = 399
        Me.K4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K4.Visible = False
        '
        'K3
        '
        Me.K3.Location = New System.Drawing.Point(48, 5)
        Me.K3.Name = "K3"
        Me.K3.ReadOnly = True
        Me.K3.Size = New System.Drawing.Size(15, 27)
        Me.K3.TabIndex = 398
        Me.K3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K3.Visible = False
        '
        'K2
        '
        Me.K2.Location = New System.Drawing.Point(44, 6)
        Me.K2.Name = "K2"
        Me.K2.ReadOnly = True
        Me.K2.Size = New System.Drawing.Size(15, 27)
        Me.K2.TabIndex = 397
        Me.K2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K2.Visible = False
        '
        'txtSCPer
        '
        Me.txtSCPer.Location = New System.Drawing.Point(46, 8)
        Me.txtSCPer.Name = "txtSCPer"
        Me.txtSCPer.ReadOnly = True
        Me.txtSCPer.Size = New System.Drawing.Size(11, 27)
        Me.txtSCPer.TabIndex = 395
        Me.txtSCPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSCPer.Visible = False
        '
        'txtSCAmount
        '
        Me.txtSCAmount.Location = New System.Drawing.Point(46, 8)
        Me.txtSCAmount.Name = "txtSCAmount"
        Me.txtSCAmount.ReadOnly = True
        Me.txtSCAmount.Size = New System.Drawing.Size(11, 27)
        Me.txtSCAmount.TabIndex = 394
        Me.txtSCAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSCAmount.Visible = False
        '
        'txtBillID3
        '
        Me.txtBillID3.Location = New System.Drawing.Point(12, 7)
        Me.txtBillID3.Name = "txtBillID3"
        Me.txtBillID3.ReadOnly = True
        Me.txtBillID3.Size = New System.Drawing.Size(15, 27)
        Me.txtBillID3.TabIndex = 393
        Me.txtBillID3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID3.Visible = False
        '
        'lblMemberID
        '
        Me.lblMemberID.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblMemberID.AutoSize = True
        Me.lblMemberID.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMemberID.IsDerivedStyle = True
        Me.lblMemberID.Location = New System.Drawing.Point(18, -16)
        Me.lblMemberID.Name = "lblMemberID"
        Me.lblMemberID.Size = New System.Drawing.Size(112, 20)
        Me.lblMemberID.Style = MetroSet_UI.Enums.Style.Light
        Me.lblMemberID.StyleManager = Nothing
        Me.lblMemberID.TabIndex = 443
        Me.lblMemberID.Text = "Member ID : "
        Me.lblMemberID.ThemeAuthor = "Narwin"
        Me.lblMemberID.ThemeName = "MetroLite"
        Me.lblMemberID.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.تسجيلمرتجعToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(140, 26)
        '
        'تسجيلمرتجعToolStripMenuItem
        '
        Me.تسجيلمرتجعToolStripMenuItem.Name = "تسجيلمرتجعToolStripMenuItem"
        Me.تسجيلمرتجعToolStripMenuItem.Size = New System.Drawing.Size(139, 22)
        Me.تسجيلمرتجعToolStripMenuItem.Text = "تسجيل مرتجع"
        '
        'txtSubTotal55
        '
        Me.txtSubTotal55.Location = New System.Drawing.Point(0, 0)
        Me.txtSubTotal55.Name = "txtSubTotal55"
        Me.txtSubTotal55.Size = New System.Drawing.Size(100, 20)
        Me.txtSubTotal55.TabIndex = 0
        '
        'Guna2GradientButton6
        '
        Me.Guna2GradientButton6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientButton6.Animated = True
        Me.Guna2GradientButton6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton6.BorderRadius = 10
        Me.Guna2GradientButton6.BorderThickness = 1
        Me.Guna2GradientButton6.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton6.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton6.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton6.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton6.Location = New System.Drawing.Point(15, 54)
        Me.Guna2GradientButton6.Name = "Guna2GradientButton6"
        Me.Guna2GradientButton6.Size = New System.Drawing.Size(129, 26)
        Me.Guna2GradientButton6.TabIndex = 374
        Me.Guna2GradientButton6.Text = "محفظه كاش"
        Me.Guna2GradientButton6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Column52
        '
        Me.Column52.HeaderText = "وقت الدخول"
        Me.Column52.Name = "Column52"
        '
        'frmPOS
        '
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(1018, 720)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.pnlHeader)
        Me.KeyPreview = True
        Me.Name = "frmPOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StyleManager = Me.StyleManager1
        Me.Text = "POS"
        Me.ThemeName = "MetroLight"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage3.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.tlpTA.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout
        Me.flpCategoriesTA.ResumeLayout(False)
        Me.flpCategoriesTA.PerformLayout
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage4.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        Me.Panel10.PerformLayout
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout
        Me.Panel12.ResumeLayout(False)
        Me.Panel12.PerformLayout
        CType(Me.DataGridView4, System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.ContextMenuStrip3.ResumeLayout(False)
        Me.TabPage5.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.Panel11.PerformLayout
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.tlpEB.ResumeLayout(False)
        CType(Me.DataGridView5, System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage6.ResumeLayout(False)
        Me.TabPage6.PerformLayout
        CType(Me.DataGridView6, System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DataGridView8, System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage7.ResumeLayout(False)
        Me.TabPage7.PerformLayout
        CType(Me.DataGridView9, System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DataGridView10, System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout
        Me.Panel13.ResumeLayout(False)
        Me.Panel13.PerformLayout
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    ' Token: 0x17000EE1 RID: 3809
    ' (get) Token: 0x06002926 RID: 10534 RVA: 0x001CE1F0 File Offset: 0x001CC3F0
    ' (set) Token: 0x06002927 RID: 10535 RVA: 0x001CE1FA File Offset: 0x001CC3FA
    Friend WithEvents flpItemsKOT As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000EE2 RID: 3810
    ' (get) Token: 0x06002928 RID: 10536 RVA: 0x001CE203 File Offset: 0x001CC403
    ' (set) Token: 0x06002929 RID: 10537 RVA: 0x001CE210 File Offset: 0x001CC410
    Friend WithEvents Timer1 As System.Windows.Forms.Timer


    ' Token: 0x17000EE3 RID: 3811
    ' (get) Token: 0x0600292A RID: 10538 RVA: 0x001CE253 File Offset: 0x001CC453
    ' (set) Token: 0x0600292B RID: 10539 RVA: 0x001CE260 File Offset: 0x001CC460
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000EE4 RID: 3812
    ' (get) Token: 0x0600292C RID: 10540 RVA: 0x001CE2A3 File Offset: 0x001CC4A3
    ' (set) Token: 0x0600292D RID: 10541 RVA: 0x001CE2B0 File Offset: 0x001CC4B0
    Friend WithEvents btnChangeTable As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000EE5 RID: 3813
    ' (get) Token: 0x0600292E RID: 10542 RVA: 0x001CE2F3 File Offset: 0x001CC4F3
    ' (set) Token: 0x0600292F RID: 10543 RVA: 0x001CE300 File Offset: 0x001CC500
    Friend WithEvents btnMinus As Guna.UI2.WinForms.Guna2GradientButton



    ' Token: 0x17000EE6 RID: 3814
    ' (get) Token: 0x06002930 RID: 10544 RVA: 0x001CE343 File Offset: 0x001CC543
    ' (set) Token: 0x06002931 RID: 10545 RVA: 0x001CE350 File Offset: 0x001CC550
    Friend WithEvents btnPlus As Guna.UI2.WinForms.Guna2GradientButton



    ' Token: 0x17000EE7 RID: 3815
    ' (get) Token: 0x06002932 RID: 10546 RVA: 0x001CE393 File Offset: 0x001CC593
    ' (set) Token: 0x06002933 RID: 10547 RVA: 0x001CE3A0 File Offset: 0x001CC5A0
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2GradientButton



    ' Token: 0x17000EE8 RID: 3816
    ' (get) Token: 0x06002934 RID: 10548 RVA: 0x001CE3E3 File Offset: 0x001CC5E3
    ' (set) Token: 0x06002935 RID: 10549 RVA: 0x001CE3F0 File Offset: 0x001CC5F0
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView


    ' Token: 0x17000EE9 RID: 3817
    ' (get) Token: 0x06002936 RID: 10550 RVA: 0x001CE44E File Offset: 0x001CC64E
    ' (set) Token: 0x06002937 RID: 10551 RVA: 0x001CE458 File Offset: 0x001CC658
    Friend WithEvents btnChangeRate As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000EEA RID: 3818
    ' (get) Token: 0x06002938 RID: 10552 RVA: 0x001CE49B File Offset: 0x001CC69B
    ' (set) Token: 0x06002939 RID: 10553 RVA: 0x001CE4A8 File Offset: 0x001CC6A8
    Friend WithEvents TabControl1 As MetroSet_UI.Controls.MetroSetTabControl

    ' Token: 0x17000EEB RID: 3819
    ' (get) Token: 0x0600293A RID: 10554 RVA: 0x001CE506 File Offset: 0x001CC706
    ' (set) Token: 0x0600293B RID: 10555 RVA: 0x001CE510 File Offset: 0x001CC710
    Friend WithEvents TabPage1 As MetroSet_UI.Child.MetroSetSetTabPage

    ' Token: 0x17000EEC RID: 3820
    ' (get) Token: 0x0600293C RID: 10556 RVA: 0x001CE519 File Offset: 0x001CC719
    ' (set) Token: 0x0600293D RID: 10557 RVA: 0x001CE523 File Offset: 0x001CC723
    Friend WithEvents TabPage2 As MetroSet_UI.Child.MetroSetSetTabPage

    ' Token: 0x17000EED RID: 3821
    ' (get) Token: 0x0600293E RID: 10558 RVA: 0x001CE52C File Offset: 0x001CC72C
    ' (set) Token: 0x0600293F RID: 10559 RVA: 0x001CE538 File Offset: 0x001CC738
    Friend WithEvents btnNewTicket As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000EEE RID: 3822
    ' (get) Token: 0x06002940 RID: 10560 RVA: 0x001CE57B File Offset: 0x001CC77B
    ' (set) Token: 0x06002941 RID: 10561 RVA: 0x001CE585 File Offset: 0x001CC785
    Friend WithEvents flpCategoriesKOT As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000EEF RID: 3823
    ' (get) Token: 0x06002942 RID: 10562 RVA: 0x001CE58E File Offset: 0x001CC78E
    ' (set) Token: 0x06002943 RID: 10563 RVA: 0x001CE598 File Offset: 0x001CC798
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000EF0 RID: 3824
    ' (get) Token: 0x06002944 RID: 10564 RVA: 0x001CE5DB File Offset: 0x001CC7DB
    ' (set) Token: 0x06002945 RID: 10565 RVA: 0x001CE5E5 File Offset: 0x001CC7E5
    Friend WithEvents lblBalance As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF1 RID: 3825
    ' (get) Token: 0x06002946 RID: 10566 RVA: 0x001CE5EE File Offset: 0x001CC7EE
    ' (set) Token: 0x06002947 RID: 10567 RVA: 0x001CE5F8 File Offset: 0x001CC7F8
    Friend WithEvents Label3 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF2 RID: 3826
    ' (get) Token: 0x06002948 RID: 10568 RVA: 0x001CE601 File Offset: 0x001CC801
    ' (set) Token: 0x06002949 RID: 10569 RVA: 0x001CE60B File Offset: 0x001CC80B
    Friend WithEvents Label5 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF3 RID: 3827
    ' (get) Token: 0x0600294A RID: 10570 RVA: 0x001CE614 File Offset: 0x001CC814
    ' (set) Token: 0x0600294B RID: 10571 RVA: 0x001CE61E File Offset: 0x001CC81E
    Friend WithEvents lblTicketNo As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF4 RID: 3828
    ' (get) Token: 0x0600294C RID: 10572 RVA: 0x001CE627 File Offset: 0x001CC827
    ' (set) Token: 0x0600294D RID: 10573 RVA: 0x001CE631 File Offset: 0x001CC831
    Friend WithEvents lblTableNo As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF5 RID: 3829
    ' (get) Token: 0x0600294E RID: 10574 RVA: 0x001CE63A File Offset: 0x001CC83A
    ' (set) Token: 0x0600294F RID: 10575 RVA: 0x001CE644 File Offset: 0x001CC844
    Friend WithEvents Label2 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EF6 RID: 3830
    ' (get) Token: 0x06002950 RID: 10576 RVA: 0x001CE64D File Offset: 0x001CC84D
    ' (set) Token: 0x06002951 RID: 10577 RVA: 0x001CE658 File Offset: 0x001CC858
    Friend WithEvents Timer2 As System.Windows.Forms.Timer


    ' Token: 0x17000EF7 RID: 3831
    ' (get) Token: 0x06002952 RID: 10578 RVA: 0x001CE69B File Offset: 0x001CC89B
    ' (set) Token: 0x06002953 RID: 10579 RVA: 0x001CE6A8 File Offset: 0x001CC8A8
    Friend WithEvents btnGetData1 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000EF8 RID: 3832
    ' (get) Token: 0x06002954 RID: 10580 RVA: 0x001CE6EB File Offset: 0x001CC8EB
    ' (set) Token: 0x06002955 RID: 10581 RVA: 0x001CE6F8 File Offset: 0x001CC8F8
    Friend WithEvents lvTable As System.Windows.Forms.ListView

    ' Token: 0x17000EF9 RID: 3833
    ' (get) Token: 0x06002956 RID: 10582 RVA: 0x001CE73B File Offset: 0x001CC93B
    ' (set) Token: 0x06002957 RID: 10583 RVA: 0x001CE745 File Offset: 0x001CC945
    Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader

    ' Token: 0x17000EFA RID: 3834
    ' (get) Token: 0x06002958 RID: 10584 RVA: 0x001CE74E File Offset: 0x001CC94E
    ' (set) Token: 0x06002959 RID: 10585 RVA: 0x001CE758 File Offset: 0x001CC958
    Friend WithEvents Label4 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EFB RID: 3835
    ' (get) Token: 0x0600295A RID: 10586 RVA: 0x001CE761 File Offset: 0x001CC961
    ' (set) Token: 0x0600295B RID: 10587 RVA: 0x001CE76B File Offset: 0x001CC96B
    Friend WithEvents lblBillNo As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EFC RID: 3836
    ' (get) Token: 0x0600295C RID: 10588 RVA: 0x001CE774 File Offset: 0x001CC974
    ' (set) Token: 0x0600295D RID: 10589 RVA: 0x001CE780 File Offset: 0x001CC980
    Friend WithEvents txtCash As System.Windows.Forms.TextBox


    ' Token: 0x17000EFD RID: 3837
    ' (get) Token: 0x0600295E RID: 10590 RVA: 0x001CE7DE File Offset: 0x001CC9DE
    ' (set) Token: 0x0600295F RID: 10591 RVA: 0x001CE7E8 File Offset: 0x001CC9E8
    Friend WithEvents txtGrandTotal As System.Windows.Forms.TextBox

    ' Token: 0x17000EFE RID: 3838
    ' (get) Token: 0x06002960 RID: 10592 RVA: 0x001CE82B File Offset: 0x001CCA2B
    ' (set) Token: 0x06002961 RID: 10593 RVA: 0x001CE835 File Offset: 0x001CCA35
    Friend WithEvents Label8 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000EFF RID: 3839
    ' (get) Token: 0x06002962 RID: 10594 RVA: 0x001CE83E File Offset: 0x001CCA3E
    ' (set) Token: 0x06002963 RID: 10595 RVA: 0x001CE848 File Offset: 0x001CCA48
    Friend WithEvents Label7 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F00 RID: 3840
    ' (get) Token: 0x06002964 RID: 10596 RVA: 0x001CE851 File Offset: 0x001CCA51
    ' (set) Token: 0x06002965 RID: 10597 RVA: 0x001CE85B File Offset: 0x001CCA5B
    Friend WithEvents Label6 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F01 RID: 3841
    ' (get) Token: 0x06002966 RID: 10598 RVA: 0x001CE864 File Offset: 0x001CCA64
    ' (set) Token: 0x06002967 RID: 10599 RVA: 0x001CE86E File Offset: 0x001CCA6E
    Friend WithEvents pnlKOT As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000F02 RID: 3842
    ' (get) Token: 0x06002968 RID: 10600 RVA: 0x001CE877 File Offset: 0x001CCA77
    ' (set) Token: 0x06002969 RID: 10601 RVA: 0x001CE884 File Offset: 0x001CCA84
    Friend WithEvents btn4f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F03 RID: 3843
    ' (get) Token: 0x0600296A RID: 10602 RVA: 0x001CE8C7 File Offset: 0x001CCAC7
    ' (set) Token: 0x0600296B RID: 10603 RVA: 0x001CE8D4 File Offset: 0x001CCAD4
    Friend WithEvents btnXf As Guna.UI2.WinForms.Guna2GradientButton

    ' (get) Token: 0x0600296C RID: 10604 RVA: 0x001CE917 File Offset: 0x001CCB17
    ' (set) Token: 0x0600296D RID: 10605 RVA: 0x001CE924 File Offset: 0x001CCB24
    Friend WithEvents btn0f As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F05 RID: 3845
    ' (get) Token: 0x0600296E RID: 10606 RVA: 0x001CE967 File Offset: 0x001CCB67
    ' (set) Token: 0x0600296F RID: 10607 RVA: 0x001CE974 File Offset: 0x001CCB74
    Friend WithEvents btnDotf As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F06 RID: 3846
    ' (get) Token: 0x06002970 RID: 10608 RVA: 0x001CE9B7 File Offset: 0x001CCBB7
    ' (set) Token: 0x06002971 RID: 10609 RVA: 0x001CE9C4 File Offset: 0x001CCBC4
    Friend WithEvents btn9f As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F07 RID: 3847
    ' (get) Token: 0x06002972 RID: 10610 RVA: 0x001CEA07 File Offset: 0x001CCC07
    ' (set) Token: 0x06002973 RID: 10611 RVA: 0x001CEA14 File Offset: 0x001CCC14
    Friend WithEvents btn8f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F08 RID: 3848
    ' (get) Token: 0x06002974 RID: 10612 RVA: 0x001CEA57 File Offset: 0x001CCC57
    ' (set) Token: 0x06002975 RID: 10613 RVA: 0x001CEA64 File Offset: 0x001CCC64
    Friend WithEvents btn7f As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F09 RID: 3849
    ' (get) Token: 0x06002976 RID: 10614 RVA: 0x001CEAA7 File Offset: 0x001CCCA7
    ' (set) Token: 0x06002977 RID: 10615 RVA: 0x001CEAB4 File Offset: 0x001CCCB4
    Friend WithEvents btn6f As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F0A RID: 3850
    ' (get) Token: 0x06002978 RID: 10616 RVA: 0x001CEAF7 File Offset: 0x001CCCF7
    ' (set) Token: 0x06002979 RID: 10617 RVA: 0x001CEB04 File Offset: 0x001CCD04
    Friend WithEvents btn5f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F0B RID: 3851
    ' (get) Token: 0x0600297A RID: 10618 RVA: 0x001CEB47 File Offset: 0x001CCD47
    ' (set) Token: 0x0600297B RID: 10619 RVA: 0x001CEB54 File Offset: 0x001CCD54
    Friend WithEvents btn3f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F0C RID: 3852
    ' (get) Token: 0x0600297C RID: 10620 RVA: 0x001CEB97 File Offset: 0x001CCD97
    ' (set) Token: 0x0600297D RID: 10621 RVA: 0x001CEBA4 File Offset: 0x001CCDA4
    Friend WithEvents btn2f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F0D RID: 3853
    ' (get) Token: 0x0600297E RID: 10622 RVA: 0x001CEBE7 File Offset: 0x001CCDE7
    ' (set) Token: 0x0600297F RID: 10623 RVA: 0x001CEBF4 File Offset: 0x001CCDF4
    Friend WithEvents btn1f As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F0E RID: 3854
    ' (get) Token: 0x06002980 RID: 10624 RVA: 0x001CEC37 File Offset: 0x001CCE37
    ' (set) Token: 0x06002981 RID: 10625 RVA: 0x001CEC44 File Offset: 0x001CCE44
    Friend WithEvents btnDelete1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F0F RID: 3855
    ' (get) Token: 0x06002982 RID: 10626 RVA: 0x001CEC87 File Offset: 0x001CCE87
    ' (set) Token: 0x06002983 RID: 10627 RVA: 0x001CEC94 File Offset: 0x001CCE94
    Friend WithEvents btnNew1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F10 RID: 3856
    ' (get) Token: 0x06002984 RID: 10628 RVA: 0x001CECD7 File Offset: 0x001CCED7
    ' (set) Token: 0x06002985 RID: 10629 RVA: 0x001CECE4 File Offset: 0x001CCEE4
    Friend WithEvents btnSave1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F12 RID: 3858
    ' (get) Token: 0x06002988 RID: 10632 RVA: 0x001CED3A File Offset: 0x001CCF3A
    ' (set) Token: 0x06002989 RID: 10633 RVA: 0x001CED44 File Offset: 0x001CCF44
    Friend WithEvents btnPrint1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F13 RID: 3859
    ' (get) Token: 0x0600298A RID: 10634 RVA: 0x001CED87 File Offset: 0x001CCF87
    ' (set) Token: 0x0600298B RID: 10635 RVA: 0x001CED91 File Offset: 0x001CCF91
    Friend WithEvents DataGridView2 As System.Windows.Forms.DataGridView

    ' Token: 0x17000F14 RID: 3860
    ' (get) Token: 0x0600298C RID: 10636 RVA: 0x001CED9A File Offset: 0x001CCF9A
    ' (set) Token: 0x0600298D RID: 10637 RVA: 0x001CEDA4 File Offset: 0x001CCFA4
    Friend WithEvents btnGetData As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F15 RID: 3861
    ' (get) Token: 0x0600298E RID: 10638 RVA: 0x001CEDE7 File Offset: 0x001CCFE7
    ' (set) Token: 0x0600298F RID: 10639 RVA: 0x001CEDF4 File Offset: 0x001CCFF4
    Friend WithEvents btnNotes As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F16 RID: 3862
    ' (get) Token: 0x06002990 RID: 10640 RVA: 0x001CEE37 File Offset: 0x001CD037
    ' (set) Token: 0x06002991 RID: 10641 RVA: 0x001CEE44 File Offset: 0x001CD044
    Friend WithEvents btnPrint As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F17 RID: 3863
    ' (get) Token: 0x06002992 RID: 10642 RVA: 0x001CEE87 File Offset: 0x001CD087
    ' (set) Token: 0x06002993 RID: 10643 RVA: 0x001CEE91 File Offset: 0x001CD091
    Friend WithEvents TabPage3 As MetroSet_UI.Child.MetroSetSetTabPage

    ' Token: 0x17000F18 RID: 3864
    ' (get) Token: 0x06002994 RID: 10644 RVA: 0x001CEE9A File Offset: 0x001CD09A
    ' (set) Token: 0x06002995 RID: 10645 RVA: 0x001CEEA4 File Offset: 0x001CD0A4
    Friend WithEvents TabPage4 As MetroSet_UI.Child.MetroSetSetTabPage

    ' Token: 0x17000F19 RID: 3865
    ' (get) Token: 0x06002996 RID: 10646 RVA: 0x001CEEAD File Offset: 0x001CD0AD
    ' (set) Token: 0x06002997 RID: 10647 RVA: 0x001CEEB7 File Offset: 0x001CD0B7
    Friend WithEvents flpItemsTA As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F1A RID: 3866
    ' (get) Token: 0x06002998 RID: 10648 RVA: 0x001CEEC0 File Offset: 0x001CD0C0
    ' (set) Token: 0x06002999 RID: 10649 RVA: 0x001CEECA File Offset: 0x001CD0CA
    Friend WithEvents flpCategoriesTA As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F1B RID: 3867
    ' (get) Token: 0x0600299A RID: 10650 RVA: 0x001CEED3 File Offset: 0x001CD0D3
    ' (set) Token: 0x0600299B RID: 10651 RVA: 0x001CEEE0 File Offset: 0x001CD0E0
    Friend WithEvents btnNotes1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F1C RID: 3868
    ' (get) Token: 0x0600299C RID: 10652 RVA: 0x001CEF23 File Offset: 0x001CD123
    ' (set) Token: 0x0600299D RID: 10653 RVA: 0x001CEF30 File Offset: 0x001CD130
    Friend WithEvents btnPrint2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F1D RID: 3869
    ' (get) Token: 0x0600299E RID: 10654 RVA: 0x001CEF73 File Offset: 0x001CD173
    ' (set) Token: 0x0600299F RID: 10655 RVA: 0x001CEF80 File Offset: 0x001CD180
    Friend WithEvents btnGetData2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F1E RID: 3870
    ' (get) Token: 0x060029A0 RID: 10656 RVA: 0x001CEFC3 File Offset: 0x001CD1C3
    ' (set) Token: 0x060029A1 RID: 10657 RVA: 0x001CEFD0 File Offset: 0x001CD1D0
    Friend WithEvents btnCancel1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F1F RID: 3871
    ' (get) Token: 0x060029A2 RID: 10658 RVA: 0x001CF013 File Offset: 0x001CD213
    ' (set) Token: 0x060029A3 RID: 10659 RVA: 0x001CF020 File Offset: 0x001CD220
    Friend WithEvents btnDelete2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F20 RID: 3872
    ' (get) Token: 0x060029A4 RID: 10660 RVA: 0x001CF063 File Offset: 0x001CD263
    ' (set) Token: 0x060029A5 RID: 10661 RVA: 0x001CF070 File Offset: 0x001CD270
    Friend WithEvents btnNewBill2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F21 RID: 3873
    ' (get) Token: 0x060029A6 RID: 10662 RVA: 0x001CF0B3 File Offset: 0x001CD2B3
    ' (set) Token: 0x060029A7 RID: 10663 RVA: 0x001CF0C0 File Offset: 0x001CD2C0
    Friend WithEvents btnSave2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F22 RID: 3874
    ' (get) Token: 0x060029A8 RID: 10664 RVA: 0x001CF103 File Offset: 0x001CD303
    ' (set) Token: 0x060029A9 RID: 10665 RVA: 0x001CF110 File Offset: 0x001CD310
    Friend WithEvents btnChangeRate1 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F23 RID: 3875
    ' (get) Token: 0x060029AA RID: 10666 RVA: 0x001CF153 File Offset: 0x001CD353
    ' (set) Token: 0x060029AB RID: 10667 RVA: 0x001CF160 File Offset: 0x001CD360
    Friend WithEvents btnPlus1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F24 RID: 3876
    ' (get) Token: 0x060029AC RID: 10668 RVA: 0x001CF1A3 File Offset: 0x001CD3A3
    ' (set) Token: 0x060029AD RID: 10669 RVA: 0x001CF1B0 File Offset: 0x001CD3B0
    Friend WithEvents btnMinus1 As Guna.UI2.WinForms.Guna2GradientButton

    ' (get) Token: 0x060029AE RID: 10670 RVA: 0x001CF1F3 File Offset: 0x001CD3F3
    ' (set) Token: 0x060029AF RID: 10671 RVA: 0x001CF200 File Offset: 0x001CD400
    Friend WithEvents lblBalance1 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F26 RID: 3878
    ' (get) Token: 0x060029B0 RID: 10672 RVA: 0x001CF243 File Offset: 0x001CD443
    ' (set) Token: 0x060029B1 RID: 10673 RVA: 0x001CF24D File Offset: 0x001CD44D
    Friend WithEvents Label12 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F27 RID: 3879
    ' (get) Token: 0x060029B2 RID: 10674 RVA: 0x001CF256 File Offset: 0x001CD456
    ' (set) Token: 0x060029B3 RID: 10675 RVA: 0x001CF260 File Offset: 0x001CD460
    Friend WithEvents DataGridView3 As System.Windows.Forms.DataGridView


    ' Token: 0x17000F28 RID: 3880
    ' (get) Token: 0x060029B4 RID: 10676 RVA: 0x001CF2BE File Offset: 0x001CD4BE
    ' (set) Token: 0x060029B5 RID: 10677 RVA: 0x001CF2C8 File Offset: 0x001CD4C8
    Friend WithEvents Label10 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F29 RID: 3881
    ' (get) Token: 0x060029B6 RID: 10678 RVA: 0x001CF2D1 File Offset: 0x001CD4D1
    ' (set) Token: 0x060029B7 RID: 10679 RVA: 0x001CF2DB File Offset: 0x001CD4DB
    Friend WithEvents lblBillNo1 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F2A RID: 3882
    ' (get) Token: 0x060029B8 RID: 10680 RVA: 0x001CF2E4 File Offset: 0x001CD4E4
    ' (set) Token: 0x060029B9 RID: 10681 RVA: 0x001CF2EE File Offset: 0x001CD4EE
    Friend WithEvents Panel3 As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000F2B RID: 3883
    ' (get) Token: 0x060029BA RID: 10682 RVA: 0x001CF2F7 File Offset: 0x001CD4F7
    ' (set) Token: 0x060029BB RID: 10683 RVA: 0x001CF304 File Offset: 0x001CD504


    ' Token: 0x17000F2C RID: 3884
    ' (get) Token: 0x060029BC RID: 10684 RVA: 0x001CF347 File Offset: 0x001CD547
    ' (set) Token: 0x060029BD RID: 10685 RVA: 0x001CF354 File Offset: 0x001CD554


    ' Token: 0x17000F2F RID: 3887
    ' (get) Token: 0x060029C2 RID: 10690 RVA: 0x001CF3BD File Offset: 0x001CD5BD
    ' (set) Token: 0x060029C3 RID: 10691 RVA: 0x001CF3C7 File Offset: 0x001CD5C7

    ' Token: 0x17000F30 RID: 3888
    ' (get) Token: 0x060029C4 RID: 10692 RVA: 0x001CF3D0 File Offset: 0x001CD5D0
    ' (set) Token: 0x060029C5 RID: 10693 RVA: 0x001CF3DC File Offset: 0x001CD5DC
    Friend WithEvents txtParcelCharges As System.Windows.Forms.TextBox







    ' Token: 0x17000F3E RID: 3902
    ' (get) Token: 0x060029E0 RID: 10720 RVA: 0x001CF84F File Offset: 0x001CDA4F
    ' (set) Token: 0x060029E1 RID: 10721 RVA: 0x001CF859 File Offset: 0x001CDA59
    Friend WithEvents Label11 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F3F RID: 3903
    ' (get) Token: 0x060029E2 RID: 10722 RVA: 0x001CF862 File Offset: 0x001CDA62
    ' (set) Token: 0x060029E3 RID: 10723 RVA: 0x001CF86C File Offset: 0x001CDA6C
    Friend WithEvents lblBillNo2 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F40 RID: 3904
    ' (get) Token: 0x060029E4 RID: 10724 RVA: 0x001CF875 File Offset: 0x001CDA75
    ' (set) Token: 0x060029E5 RID: 10725 RVA: 0x001CF880 File Offset: 0x001CDA80
    Friend WithEvents btnCancel2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F41 RID: 3905
    ' (get) Token: 0x060029E6 RID: 10726 RVA: 0x001CF8C3 File Offset: 0x001CDAC3
    ' (set) Token: 0x060029E7 RID: 10727 RVA: 0x001CF8D0 File Offset: 0x001CDAD0
    Friend WithEvents btnChangeRate2 As Guna.UI2.WinForms.Guna2GradientButton

    ' (get) Token: 0x060029E8 RID: 10728 RVA: 0x001CF913 File Offset: 0x001CDB13
    ' (set) Token: 0x060029E9 RID: 10729 RVA: 0x001CF920 File Offset: 0x001CDB20
    Friend WithEvents btnPlus2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F43 RID: 3907
    ' (get) Token: 0x060029EA RID: 10730 RVA: 0x001CF963 File Offset: 0x001CDB63
    ' (set) Token: 0x060029EB RID: 10731 RVA: 0x001CF970 File Offset: 0x001CDB70
    Friend WithEvents btnMinus2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F44 RID: 3908
    ' (get) Token: 0x060029EC RID: 10732 RVA: 0x001CF9B3 File Offset: 0x001CDBB3
    ' (set) Token: 0x060029ED RID: 10733 RVA: 0x001CF9BD File Offset: 0x001CDBBD
    Friend WithEvents flpCategoriesHD As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F45 RID: 3909
    ' (get) Token: 0x060029EE RID: 10734 RVA: 0x001CF9C6 File Offset: 0x001CDBC6
    ' (set) Token: 0x060029EF RID: 10735 RVA: 0x001CF9D0 File Offset: 0x001CDBD0
    Friend WithEvents flpItemsHD As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F46 RID: 3910
    ' (get) Token: 0x060029F0 RID: 10736 RVA: 0x001CF9D9 File Offset: 0x001CDBD9
    ' (set) Token: 0x060029F1 RID: 10737 RVA: 0x001CF9E4 File Offset: 0x001CDBE4
    Friend WithEvents btnNotes2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F47 RID: 3911
    ' (get) Token: 0x060029F2 RID: 10738 RVA: 0x001CFA27 File Offset: 0x001CDC27
    ' (set) Token: 0x060029F3 RID: 10739 RVA: 0x001CFA34 File Offset: 0x001CDC34
    Friend WithEvents btnPrint3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F48 RID: 3912
    ' (get) Token: 0x060029F4 RID: 10740 RVA: 0x001CFA77 File Offset: 0x001CDC77
    ' (set) Token: 0x060029F5 RID: 10741 RVA: 0x001CFA84 File Offset: 0x001CDC84
    Friend WithEvents btnGetData3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F49 RID: 3913
    ' (get) Token: 0x060029F6 RID: 10742 RVA: 0x001CFAC7 File Offset: 0x001CDCC7
    ' (set) Token: 0x060029F7 RID: 10743 RVA: 0x001CFAD4 File Offset: 0x001CDCD4
    Friend WithEvents btnDelete3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F4A RID: 3914
    ' (get) Token: 0x060029F8 RID: 10744 RVA: 0x001CFB17 File Offset: 0x001CDD17
    ' (set) Token: 0x060029F9 RID: 10745 RVA: 0x001CFB24 File Offset: 0x001CDD24
    Friend WithEvents btnNewBill3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F4B RID: 3915
    ' (get) Token: 0x060029FA RID: 10746 RVA: 0x001CFB67 File Offset: 0x001CDD67
    ' (set) Token: 0x060029FB RID: 10747 RVA: 0x001CFB74 File Offset: 0x001CDD74
    Friend WithEvents btnSave3 As Guna.UI2.WinForms.Guna2GradientButton

    ' (get) Token: 0x060029FC RID: 10748 RVA: 0x001CFBB7 File Offset: 0x001CDDB7
    ' (set) Token: 0x060029FD RID: 10749 RVA: 0x001CFBC1 File Offset: 0x001CDDC1
    Friend WithEvents lblBalance2 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F4D RID: 3917
    ' (get) Token: 0x060029FE RID: 10750 RVA: 0x001CFBCA File Offset: 0x001CDDCA
    ' (set) Token: 0x060029FF RID: 10751 RVA: 0x001CFBD4 File Offset: 0x001CDDD4
    Friend WithEvents Label20 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F4E RID: 3918
    ' (get) Token: 0x06002A00 RID: 10752 RVA: 0x001CFBDD File Offset: 0x001CDDDD
    ' (set) Token: 0x06002A01 RID: 10753 RVA: 0x001CFBE7 File Offset: 0x001CDDE7
    Friend WithEvents Panel4 As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000F4F RID: 3919
    ' (get) Token: 0x06002A02 RID: 10754 RVA: 0x001CFBF0 File Offset: 0x001CDDF0
    ' (set) Token: 0x06002A03 RID: 10755 RVA: 0x001CFBFA File Offset: 0x001CDDFA
    Friend WithEvents txtCustomerName As System.Windows.Forms.TextBox

    ' Token: 0x17000F50 RID: 3920
    ' (get) Token: 0x06002A04 RID: 10756 RVA: 0x001CFC03 File Offset: 0x001CDE03
    ' (set) Token: 0x06002A05 RID: 10757 RVA: 0x001CFC0D File Offset: 0x001CDE0D
    Friend WithEvents txtContactNo As System.Windows.Forms.TextBox

    ' Token: 0x17000F51 RID: 3921
    ' (get) Token: 0x06002A06 RID: 10758 RVA: 0x001CFC16 File Offset: 0x001CDE16
    ' (set) Token: 0x06002A07 RID: 10759 RVA: 0x001CFC20 File Offset: 0x001CDE20
    Friend WithEvents Label16 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F52 RID: 3922
    ' (get) Token: 0x06002A08 RID: 10760 RVA: 0x001CFC29 File Offset: 0x001CDE29
    ' (set) Token: 0x06002A09 RID: 10761 RVA: 0x001CFC33 File Offset: 0x001CDE33
    Friend WithEvents Label17 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F53 RID: 3923
    ' (get) Token: 0x06002A0A RID: 10762 RVA: 0x001CFC3C File Offset: 0x001CDE3C
    ' (set) Token: 0x06002A0B RID: 10763 RVA: 0x001CFC46 File Offset: 0x001CDE46
    Friend WithEvents Label18 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F54 RID: 3924
    ' (get) Token: 0x06002A0C RID: 10764 RVA: 0x001CFC4F File Offset: 0x001CDE4F
    ' (set) Token: 0x06002A0D RID: 10765 RVA: 0x001CFC59 File Offset: 0x001CDE59
    Friend WithEvents txtAddress As System.Windows.Forms.TextBox

    ' Token: 0x17000F55 RID: 3925
    ' (get) Token: 0x06002A0E RID: 10766 RVA: 0x001CFC62 File Offset: 0x001CDE62
    ' (set) Token: 0x06002A0F RID: 10767 RVA: 0x001CFC6C File Offset: 0x001CDE6C
    Friend WithEvents DataGridView4 As System.Windows.Forms.DataGridView


    ' Token: 0x17000F56 RID: 3926
    ' (get) Token: 0x06002A10 RID: 10768 RVA: 0x001CFCCA File Offset: 0x001CDECA
    ' (set) Token: 0x06002A11 RID: 10769 RVA: 0x001CFCD4 File Offset: 0x001CDED4
    Friend WithEvents TableLayoutPanel4 As System.Windows.Forms.TableLayoutPanel

    ' Token: 0x17000F57 RID: 3927
    ' (get) Token: 0x06002A12 RID: 10770 RVA: 0x001CFCDD File Offset: 0x001CDEDD
    ' (set) Token: 0x06002A13 RID: 10771 RVA: 0x001CFCE8 File Offset: 0x001CDEE8
    Friend WithEvents btnHDx As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F58 RID: 3928
    ' (get) Token: 0x06002A14 RID: 10772 RVA: 0x001CFD2B File Offset: 0x001CDF2B
    ' (set) Token: 0x06002A15 RID: 10773 RVA: 0x001CFD38 File Offset: 0x001CDF38
    Friend WithEvents btnHD0 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F59 RID: 3929
    ' (get) Token: 0x06002A16 RID: 10774 RVA: 0x001CFD7B File Offset: 0x001CDF7B
    ' (set) Token: 0x06002A17 RID: 10775 RVA: 0x001CFD88 File Offset: 0x001CDF88
    Friend WithEvents btnHDComma As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F5A RID: 3930
    ' (get) Token: 0x06002A18 RID: 10776 RVA: 0x001CFDCB File Offset: 0x001CDFCB
    ' (set) Token: 0x06002A19 RID: 10777 RVA: 0x001CFDD8 File Offset: 0x001CDFD8
    Friend WithEvents btnHD9 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F5B RID: 3931
    ' (get) Token: 0x06002A1A RID: 10778 RVA: 0x001CFE1B File Offset: 0x001CE01B
    ' (set) Token: 0x06002A1B RID: 10779 RVA: 0x001CFE28 File Offset: 0x001CE028
    Friend WithEvents btnHD8 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F5C RID: 3932
    ' (get) Token: 0x06002A1C RID: 10780 RVA: 0x001CFE6B File Offset: 0x001CE06B
    ' (set) Token: 0x06002A1D RID: 10781 RVA: 0x001CFE78 File Offset: 0x001CE078
    Friend WithEvents btnHD4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F5D RID: 3933
    ' (get) Token: 0x06002A1E RID: 10782 RVA: 0x001CFEBB File Offset: 0x001CE0BB
    ' (set) Token: 0x06002A1F RID: 10783 RVA: 0x001CFEC8 File Offset: 0x001CE0C8
    Friend WithEvents btnHD6 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F5E RID: 3934
    ' (get) Token: 0x06002A20 RID: 10784 RVA: 0x001CFF0B File Offset: 0x001CE10B
    ' (set) Token: 0x06002A21 RID: 10785 RVA: 0x001CFF18 File Offset: 0x001CE118
    Friend WithEvents btnHD5 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F5F RID: 3935
    ' (get) Token: 0x06002A22 RID: 10786 RVA: 0x001CFF5B File Offset: 0x001CE15B
    ' (set) Token: 0x06002A23 RID: 10787 RVA: 0x001CFF68 File Offset: 0x001CE168
    Friend WithEvents btnHD7 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F60 RID: 3936
    ' (get) Token: 0x06002A24 RID: 10788 RVA: 0x001CFFAB File Offset: 0x001CE1AB
    ' (set) Token: 0x06002A25 RID: 10789 RVA: 0x001CFFB8 File Offset: 0x001CE1B8
    Friend WithEvents btnHD3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F61 RID: 3937
    ' (get) Token: 0x06002A26 RID: 10790 RVA: 0x001CFFFB File Offset: 0x001CE1FB
    ' (set) Token: 0x06002A27 RID: 10791 RVA: 0x001D0008 File Offset: 0x001CE208
    Friend WithEvents btnHD1 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F62 RID: 3938
    ' (get) Token: 0x06002A28 RID: 10792 RVA: 0x001D004B File Offset: 0x001CE24B
    ' (set) Token: 0x06002A29 RID: 10793 RVA: 0x001D0058 File Offset: 0x001CE258
    Friend WithEvents btnHD2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F63 RID: 3939
    ' (get) Token: 0x06002A2A RID: 10794 RVA: 0x001D009B File Offset: 0x001CE29B
    ' (set) Token: 0x06002A2B RID: 10795 RVA: 0x001D00A5 File Offset: 0x001CE2A5
    Friend WithEvents Panel5 As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000F64 RID: 3940
    ' (get) Token: 0x06002A2C RID: 10796 RVA: 0x001D00AE File Offset: 0x001CE2AE
    ' (set) Token: 0x06002A2D RID: 10797 RVA: 0x001D00B8 File Offset: 0x001CE2B8
    Friend WithEvents txtSubTotal As System.Windows.Forms.TextBox

    ' Token: 0x17000F65 RID: 3941
    ' (get) Token: 0x06002A2E RID: 10798 RVA: 0x001D00FB File Offset: 0x001CE2FB
    ' (set) Token: 0x06002A2F RID: 10799 RVA: 0x001D0108 File Offset: 0x001CE308
    Friend WithEvents txtGrandTotal2 As System.Windows.Forms.TextBox


    ' Token: 0x17000F66 RID: 3942
    ' (get) Token: 0x06002A30 RID: 10800 RVA: 0x001D014B File Offset: 0x001CE34B
    ' (set) Token: 0x06002A31 RID: 10801 RVA: 0x001D0155 File Offset: 0x001CE355
    Friend WithEvents Label19 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F67 RID: 3943
    ' (get) Token: 0x06002A32 RID: 10802 RVA: 0x001D015E File Offset: 0x001CE35E
    ' (set) Token: 0x06002A33 RID: 10803 RVA: 0x001D0168 File Offset: 0x001CE368
    Friend WithEvents Label21 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F68 RID: 3944
    ' (get) Token: 0x06002A34 RID: 10804 RVA: 0x001D0171 File Offset: 0x001CE371
    ' (set) Token: 0x06002A35 RID: 10805 RVA: 0x001D017B File Offset: 0x001CE37B
    Friend WithEvents Label22 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F69 RID: 3945
    ' (get) Token: 0x06002A36 RID: 10806 RVA: 0x001D0184 File Offset: 0x001CE384
    ' (set) Token: 0x06002A37 RID: 10807 RVA: 0x001D0190 File Offset: 0x001CE390
    Friend WithEvents txtDeliveryCharges As System.Windows.Forms.TextBox

    ' Token: 0x17000F6A RID: 3946
    ' (get) Token: 0x06002A38 RID: 10808 RVA: 0x001D01EE File Offset: 0x001CE3EE
    ' (set) Token: 0x06002A39 RID: 10809 RVA: 0x001D01F8 File Offset: 0x001CE3F8
    Friend WithEvents btnSelection As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F6B RID: 3947
    ' (get) Token: 0x06002A3A RID: 10810 RVA: 0x001D023B File Offset: 0x001CE43B
    ' (set) Token: 0x06002A3B RID: 10811 RVA: 0x001D0248 File Offset: 0x001CE448
    Friend WithEvents btnChangeQty1 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F6C RID: 3948
    ' (get) Token: 0x06002A3C RID: 10812 RVA: 0x001D028B File Offset: 0x001CE48B
    ' (set) Token: 0x06002A3D RID: 10813 RVA: 0x001D0298 File Offset: 0x001CE498
    Friend WithEvents btnChangeQty2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F6D RID: 3949
    ' (get) Token: 0x06002A3E RID: 10814 RVA: 0x001D02DB File Offset: 0x001CE4DB
    ' (set) Token: 0x06002A3F RID: 10815 RVA: 0x001D02E8 File Offset: 0x001CE4E8
    Friend WithEvents btnChangeQty As Guna.UI2.WinForms.Guna2GradientButton



    ' Token: 0x17000F6E RID: 3950
    ' (get) Token: 0x06002A40 RID: 10816 RVA: 0x001D032B File Offset: 0x001CE52B
    ' (set) Token: 0x06002A41 RID: 10817 RVA: 0x001D0335 File Offset: 0x001CE535
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x17000F6F RID: 3951
    ' (get) Token: 0x06002A42 RID: 10818 RVA: 0x001D033E File Offset: 0x001CE53E
    ' (set) Token: 0x06002A43 RID: 10819 RVA: 0x001D0348 File Offset: 0x001CE548
    Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox

    ' Token: 0x17000F70 RID: 3952
    ' (get) Token: 0x06002A44 RID: 10820 RVA: 0x001D0351 File Offset: 0x001CE551
    ' (set) Token: 0x06002A45 RID: 10821 RVA: 0x001D035B File Offset: 0x001CE55B
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader

    ' Token: 0x17000F71 RID: 3953
    ' (get) Token: 0x06002A46 RID: 10822 RVA: 0x001D0364 File Offset: 0x001CE564
    ' (set) Token: 0x06002A47 RID: 10823 RVA: 0x001D036E File Offset: 0x001CE56E
    Friend WithEvents lblPaymentMode As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F72 RID: 3954
    ' (get) Token: 0x06002A48 RID: 10824 RVA: 0x001D0377 File Offset: 0x001CE577
    ' (set) Token: 0x06002A49 RID: 10825 RVA: 0x001D0381 File Offset: 0x001CE581
    Friend WithEvents Label24 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F73 RID: 3955
    ' (get) Token: 0x06002A4A RID: 10826 RVA: 0x001D038A File Offset: 0x001CE58A
    ' (set) Token: 0x06002A4B RID: 10827 RVA: 0x001D0394 File Offset: 0x001CE594
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x17000F74 RID: 3956
    ' (get) Token: 0x06002A4C RID: 10828 RVA: 0x001D039D File Offset: 0x001CE59D
    ' (set) Token: 0x06002A4D RID: 10829 RVA: 0x001D03A8 File Offset: 0x001CE5A8
    Friend WithEvents btnDebitCard As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F75 RID: 3957
    ' (get) Token: 0x06002A4E RID: 10830 RVA: 0x001D03EB File Offset: 0x001CE5EB
    ' (set) Token: 0x06002A4F RID: 10831 RVA: 0x001D03F8 File Offset: 0x001CE5F8
    Friend WithEvents btnCreditCard As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F76 RID: 3958
    ' (get) Token: 0x06002A50 RID: 10832 RVA: 0x001D043B File Offset: 0x001CE63B
    ' (set) Token: 0x06002A51 RID: 10833 RVA: 0x001D0448 File Offset: 0x001CE648
    Friend WithEvents btnCash As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F77 RID: 3959
    ' (get) Token: 0x06002A52 RID: 10834 RVA: 0x001D048B File Offset: 0x001CE68B
    ' (set) Token: 0x06002A53 RID: 10835 RVA: 0x001D0495 File Offset: 0x001CE695
    Friend WithEvents lblPaymentMode1 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F78 RID: 3960
    ' (get) Token: 0x06002A54 RID: 10836 RVA: 0x001D049E File Offset: 0x001CE69E
    ' (set) Token: 0x06002A55 RID: 10837 RVA: 0x001D04A8 File Offset: 0x001CE6A8
    Friend WithEvents Label25 As MetroSet_UI.Controls.MetroSetLabel


    ' Token: 0x17000F7E RID: 3966
    ' (get) Token: 0x06002A60 RID: 10848 RVA: 0x001D065A File Offset: 0x001CE85A
    ' (set) Token: 0x06002A61 RID: 10849 RVA: 0x001D0664 File Offset: 0x001CE864
    Friend WithEvents Label27 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F80 RID: 3968
    ' (get) Token: 0x06002A64 RID: 10852 RVA: 0x001D0680 File Offset: 0x001CE880
    ' (set) Token: 0x06002A65 RID: 10853 RVA: 0x001D068C File Offset: 0x001CE88C

    ' Token: 0x17000F81 RID: 3969
    ' (get) Token: 0x06002A66 RID: 10854 RVA: 0x001D06CF File Offset: 0x001CE8CF
    ' (set) Token: 0x06002A67 RID: 10855 RVA: 0x001D06D9 File Offset: 0x001CE8D9

    ' Token: 0x17000F82 RID: 3970
    ' (get) Token: 0x06002A68 RID: 10856 RVA: 0x001D06E2 File Offset: 0x001CE8E2
    ' (set) Token: 0x06002A69 RID: 10857 RVA: 0x001D06EC File Offset: 0x001CE8EC
    Friend WithEvents btnDebitCard2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F83 RID: 3971
    ' (get) Token: 0x06002A6A RID: 10858 RVA: 0x001D072F File Offset: 0x001CE92F
    ' (set) Token: 0x06002A6B RID: 10859 RVA: 0x001D073C File Offset: 0x001CE93C
    Friend WithEvents btnCreditCard2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F84 RID: 3972
    ' (get) Token: 0x06002A6C RID: 10860 RVA: 0x001D077F File Offset: 0x001CE97F
    ' (set) Token: 0x06002A6D RID: 10861 RVA: 0x001D078C File Offset: 0x001CE98C
    Friend WithEvents btnCash2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F85 RID: 3973
    ' (get) Token: 0x06002A6E RID: 10862 RVA: 0x001D07CF File Offset: 0x001CE9CF
    ' (set) Token: 0x06002A6F RID: 10863 RVA: 0x001D07D9 File Offset: 0x001CE9D9
    Friend WithEvents lblPaymentMode2 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F86 RID: 3974
    ' (get) Token: 0x06002A70 RID: 10864 RVA: 0x001D07E2 File Offset: 0x001CE9E2
    ' (set) Token: 0x06002A71 RID: 10865 RVA: 0x001D07EC File Offset: 0x001CE9EC
    Friend WithEvents Label28 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F87 RID: 3975
    ' (get) Token: 0x06002A72 RID: 10866 RVA: 0x001D07F5 File Offset: 0x001CE9F5
    ' (set) Token: 0x06002A73 RID: 10867 RVA: 0x001D07FF File Offset: 0x001CE9FF

    ' Token: 0x17000F88 RID: 3976
    ' (get) Token: 0x06002A74 RID: 10868 RVA: 0x001D0808 File Offset: 0x001CEA08
    ' (set) Token: 0x06002A75 RID: 10869 RVA: 0x001D0812 File Offset: 0x001CEA12

    ' Token: 0x17000F89 RID: 3977
    ' (get) Token: 0x06002A76 RID: 10870 RVA: 0x001D081B File Offset: 0x001CEA1B
    ' (set) Token: 0x06002A77 RID: 10871 RVA: 0x001D0828 File Offset: 0x001CEA28
    Friend WithEvents btnRevert1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F8A RID: 3978
    ' (get) Token: 0x06002A78 RID: 10872 RVA: 0x001D086B File Offset: 0x001CEA6B
    ' (set) Token: 0x06002A79 RID: 10873 RVA: 0x001D0878 File Offset: 0x001CEA78
    Friend WithEvents btnOpenTickets As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F8B RID: 3979
    ' (get) Token: 0x06002A7A RID: 10874 RVA: 0x001D08BB File Offset: 0x001CEABB
    ' (set) Token: 0x06002A7B RID: 10875 RVA: 0x001D08C5 File Offset: 0x001CEAC5
    Friend WithEvents flpKOT As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F8C RID: 3980
    ' (get) Token: 0x06002A7C RID: 10876 RVA: 0x001D08CE File Offset: 0x001CEACE
    ' (set) Token: 0x06002A7D RID: 10877 RVA: 0x001D08D8 File Offset: 0x001CEAD8
    Friend WithEvents lblCurrencyValKOT As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F8D RID: 3981
    ' (get) Token: 0x06002A7E RID: 10878 RVA: 0x001D08E1 File Offset: 0x001CEAE1
    ' (set) Token: 0x06002A7F RID: 10879 RVA: 0x001D08EB File Offset: 0x001CEAEB
    Friend WithEvents lblCurrencyKOT As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F8E RID: 3982
    ' (get) Token: 0x06002A80 RID: 10880 RVA: 0x001D08F4 File Offset: 0x001CEAF4
    ' (set) Token: 0x06002A81 RID: 10881 RVA: 0x001D08FE File Offset: 0x001CEAFE
    Friend WithEvents flpTA As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F8F RID: 3983
    ' (get) Token: 0x06002A82 RID: 10882 RVA: 0x001D0907 File Offset: 0x001CEB07
    ' (set) Token: 0x06002A83 RID: 10883 RVA: 0x001D0911 File Offset: 0x001CEB11
    Friend WithEvents lblCurrencyValTA As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F91 RID: 3985
    ' (get) Token: 0x06002A86 RID: 10886 RVA: 0x001D092D File Offset: 0x001CEB2D
    ' (set) Token: 0x06002A87 RID: 10887 RVA: 0x001D0937 File Offset: 0x001CEB37
    Friend WithEvents TabPage5 As MetroSet_UI.Child.MetroSetSetTabPage

    ' Token: 0x17000F92 RID: 3986
    ' (get) Token: 0x06002A88 RID: 10888 RVA: 0x001D0940 File Offset: 0x001CEB40
    ' (set) Token: 0x06002A89 RID: 10889 RVA: 0x001D094A File Offset: 0x001CEB4A
    Friend WithEvents lblCurrencyValEB As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F93 RID: 3987
    ' (get) Token: 0x06002A8A RID: 10890 RVA: 0x001D0953 File Offset: 0x001CEB53
    ' (set) Token: 0x06002A8B RID: 10891 RVA: 0x001D095D File Offset: 0x001CEB5D
    Friend WithEvents lblCurrencyEB As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000F94 RID: 3988
    ' (get) Token: 0x06002A8C RID: 10892 RVA: 0x001D0966 File Offset: 0x001CEB66
    ' (set) Token: 0x06002A8D RID: 10893 RVA: 0x001D0970 File Offset: 0x001CEB70
    Friend WithEvents btnDebitCard3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F95 RID: 3989
    ' (get) Token: 0x06002A8E RID: 10894 RVA: 0x001D09B3 File Offset: 0x001CEBB3
    ' (set) Token: 0x06002A8F RID: 10895 RVA: 0x001D09C0 File Offset: 0x001CEBC0
    Friend WithEvents btnCreditCard3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F96 RID: 3990
    ' (get) Token: 0x06002A90 RID: 10896 RVA: 0x001D0A03 File Offset: 0x001CEC03
    ' (set) Token: 0x06002A91 RID: 10897 RVA: 0x001D0A10 File Offset: 0x001CEC10
    Friend WithEvents btnCash3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F97 RID: 3991
    ' (get) Token: 0x06002A92 RID: 10898 RVA: 0x001D0A53 File Offset: 0x001CEC53
    ' (set) Token: 0x06002A93 RID: 10899 RVA: 0x001D0A5D File Offset: 0x001CEC5D
    Friend WithEvents flpItemsEB As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F98 RID: 3992
    ' (get) Token: 0x06002A94 RID: 10900 RVA: 0x001D0A66 File Offset: 0x001CEC66
    ' (set) Token: 0x06002A95 RID: 10901 RVA: 0x001D0A70 File Offset: 0x001CEC70
    Friend WithEvents flpCategoriesEB As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F99 RID: 3993
    ' (get) Token: 0x06002A96 RID: 10902 RVA: 0x001D0A79 File Offset: 0x001CEC79
    ' (set) Token: 0x06002A97 RID: 10903 RVA: 0x001D0A83 File Offset: 0x001CEC83
    Friend WithEvents flpEB As System.Windows.Forms.FlowLayoutPanel

    ' Token: 0x17000F9A RID: 3994
    ' (get) Token: 0x06002A98 RID: 10904 RVA: 0x001D0A8C File Offset: 0x001CEC8C
    ' (set) Token: 0x06002A99 RID: 10905 RVA: 0x001D0A98 File Offset: 0x001CEC98
    Friend WithEvents btnChangeQty3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F9B RID: 3995
    ' (get) Token: 0x06002A9A RID: 10906 RVA: 0x001D0ADB File Offset: 0x001CECDB
    ' (set) Token: 0x06002A9B RID: 10907 RVA: 0x001D0AE8 File Offset: 0x001CECE8
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F9C RID: 3996
    ' (get) Token: 0x06002A9C RID: 10908 RVA: 0x001D0B2B File Offset: 0x001CED2B
    ' (set) Token: 0x06002A9D RID: 10909 RVA: 0x001D0B38 File Offset: 0x001CED38
    Friend WithEvents btnNotes3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F9D RID: 3997
    ' (get) Token: 0x06002A9E RID: 10910 RVA: 0x001D0B7B File Offset: 0x001CED7B
    ' (set) Token: 0x06002A9F RID: 10911 RVA: 0x001D0B88 File Offset: 0x001CED88
    Friend WithEvents btnPrint4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000F9E RID: 3998
    ' (get) Token: 0x06002AA0 RID: 10912 RVA: 0x001D0BCB File Offset: 0x001CEDCB
    ' (set) Token: 0x06002AA1 RID: 10913 RVA: 0x001D0BD8 File Offset: 0x001CEDD8
    Friend WithEvents btnGetData4 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000F9F RID: 3999
    ' (get) Token: 0x06002AA2 RID: 10914 RVA: 0x001D0C1B File Offset: 0x001CEE1B
    ' (set) Token: 0x06002AA3 RID: 10915 RVA: 0x001D0C28 File Offset: 0x001CEE28
    Friend WithEvents btnCancel3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA0 RID: 4000
    ' (get) Token: 0x06002AA4 RID: 10916 RVA: 0x001D0C6B File Offset: 0x001CEE6B
    ' (set) Token: 0x06002AA5 RID: 10917 RVA: 0x001D0C78 File Offset: 0x001CEE78
    Friend WithEvents btnDelete4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA1 RID: 4001
    ' (get) Token: 0x06002AA6 RID: 10918 RVA: 0x001D0CBB File Offset: 0x001CEEBB
    ' (set) Token: 0x06002AA7 RID: 10919 RVA: 0x001D0CC8 File Offset: 0x001CEEC8
    Friend WithEvents btnNewBill4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA2 RID: 4002
    ' (get) Token: 0x06002AA8 RID: 10920 RVA: 0x001D0D0B File Offset: 0x001CEF0B
    ' (set) Token: 0x06002AA9 RID: 10921 RVA: 0x001D0D18 File Offset: 0x001CEF18
    Friend WithEvents btnSave4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA3 RID: 4003
    ' (get) Token: 0x06002AAA RID: 10922 RVA: 0x001D0D5B File Offset: 0x001CEF5B
    ' (set) Token: 0x06002AAB RID: 10923 RVA: 0x001D0D68 File Offset: 0x001CEF68
    Friend WithEvents btnChangeRate3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA4 RID: 4004
    ' (get) Token: 0x06002AAC RID: 10924 RVA: 0x001D0DAB File Offset: 0x001CEFAB
    ' (set) Token: 0x06002AAD RID: 10925 RVA: 0x001D0DB8 File Offset: 0x001CEFB8
    Friend WithEvents btnPlus3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA5 RID: 4005
    ' (get) Token: 0x06002AAE RID: 10926 RVA: 0x001D0DFB File Offset: 0x001CEFFB
    ' (set) Token: 0x06002AAF RID: 10927 RVA: 0x001D0E08 File Offset: 0x001CF008
    Friend WithEvents btnMinus3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FA6 RID: 4006
    ' (get) Token: 0x06002AB0 RID: 10928 RVA: 0x001D0E4B File Offset: 0x001CF04B
    ' (set) Token: 0x06002AB1 RID: 10929 RVA: 0x001D0E58 File Offset: 0x001CF058
    Friend WithEvents lblBalance3 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FA7 RID: 4007
    ' (get) Token: 0x06002AB2 RID: 10930 RVA: 0x001D0E9B File Offset: 0x001CF09B
    ' (set) Token: 0x06002AB3 RID: 10931 RVA: 0x001D0EA5 File Offset: 0x001CF0A5
    Friend WithEvents Label35 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FA8 RID: 4008
    ' (get) Token: 0x06002AB4 RID: 10932 RVA: 0x001D0EAE File Offset: 0x001CF0AE
    ' (set) Token: 0x06002AB5 RID: 10933 RVA: 0x001D0EB8 File Offset: 0x001CF0B8
    Friend WithEvents DataGridView5 As System.Windows.Forms.DataGridView


    ' Token: 0x17000FA9 RID: 4009
    ' (get) Token: 0x06002AB6 RID: 10934 RVA: 0x001D0F16 File Offset: 0x001CF116
    ' (set) Token: 0x06002AB7 RID: 10935 RVA: 0x001D0F20 File Offset: 0x001CF120
    Friend WithEvents Label31 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FAA RID: 4010
    ' (get) Token: 0x06002AB8 RID: 10936 RVA: 0x001D0F29 File Offset: 0x001CF129
    ' (set) Token: 0x06002AB9 RID: 10937 RVA: 0x001D0F33 File Offset: 0x001CF133
    Friend WithEvents Label32 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FAB RID: 4011
    ' (get) Token: 0x06002ABA RID: 10938 RVA: 0x001D0F3C File Offset: 0x001CF13C
    ' (set) Token: 0x06002ABB RID: 10939 RVA: 0x001D0F46 File Offset: 0x001CF146
    Friend WithEvents lblBillNo3 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FAC RID: 4012
    ' (get) Token: 0x06002ABC RID: 10940 RVA: 0x001D0F4F File Offset: 0x001CF14F
    ' (set) Token: 0x06002ABD RID: 10941 RVA: 0x001D0F59 File Offset: 0x001CF159
    Friend WithEvents tlpEB As System.Windows.Forms.TableLayoutPanel

    ' Token: 0x17000FAD RID: 4013
    ' (get) Token: 0x06002ABE RID: 10942 RVA: 0x001D0F62 File Offset: 0x001CF162
    ' (set) Token: 0x06002ABF RID: 10943 RVA: 0x001D0F6C File Offset: 0x001CF16C
    Friend WithEvents btnEBx As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FAE RID: 4014
    ' (get) Token: 0x06002AC0 RID: 10944 RVA: 0x001D0FAF File Offset: 0x001CF1AF
    ' (set) Token: 0x06002AC1 RID: 10945 RVA: 0x001D0FBC File Offset: 0x001CF1BC
    Friend WithEvents btnEB0 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FAF RID: 4015
    ' (get) Token: 0x06002AC2 RID: 10946 RVA: 0x001D0FFF File Offset: 0x001CF1FF
    ' (set) Token: 0x06002AC3 RID: 10947 RVA: 0x001D100C File Offset: 0x001CF20C
    Friend WithEvents btnEBDot As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB0 RID: 4016
    ' (get) Token: 0x06002AC4 RID: 10948 RVA: 0x001D104F File Offset: 0x001CF24F
    ' (set) Token: 0x06002AC5 RID: 10949 RVA: 0x001D105C File Offset: 0x001CF25C
    Friend WithEvents btnEB9 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FB1 RID: 4017
    ' (get) Token: 0x06002AC6 RID: 10950 RVA: 0x001D109F File Offset: 0x001CF29F
    ' (set) Token: 0x06002AC7 RID: 10951 RVA: 0x001D10AC File Offset: 0x001CF2AC
    Friend WithEvents btnEB8 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB2 RID: 4018
    ' (get) Token: 0x06002AC8 RID: 10952 RVA: 0x001D10EF File Offset: 0x001CF2EF
    ' (set) Token: 0x06002AC9 RID: 10953 RVA: 0x001D10FC File Offset: 0x001CF2FC
    Friend WithEvents btnEB4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FB3 RID: 4019
    ' (get) Token: 0x06002ACA RID: 10954 RVA: 0x001D113F File Offset: 0x001CF33F
    ' (set) Token: 0x06002ACB RID: 10955 RVA: 0x001D114C File Offset: 0x001CF34C
    Friend WithEvents btnEB6 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB4 RID: 4020
    ' (get) Token: 0x06002ACC RID: 10956 RVA: 0x001D118F File Offset: 0x001CF38F
    ' (set) Token: 0x06002ACD RID: 10957 RVA: 0x001D119C File Offset: 0x001CF39C
    Friend WithEvents btnEB5 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB5 RID: 4021
    ' (get) Token: 0x06002ACE RID: 10958 RVA: 0x001D11DF File Offset: 0x001CF3DF
    ' (set) Token: 0x06002ACF RID: 10959 RVA: 0x001D11EC File Offset: 0x001CF3EC
    Friend WithEvents btnEB7 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB6 RID: 4022
    ' (get) Token: 0x06002AD0 RID: 10960 RVA: 0x001D122F File Offset: 0x001CF42F
    ' (set) Token: 0x06002AD1 RID: 10961 RVA: 0x001D123C File Offset: 0x001CF43C
    Friend WithEvents btnEB3 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB7 RID: 4023
    ' (get) Token: 0x06002AD2 RID: 10962 RVA: 0x001D127F File Offset: 0x001CF47F
    ' (set) Token: 0x06002AD3 RID: 10963 RVA: 0x001D128C File Offset: 0x001CF48C
    Friend WithEvents btnEB1 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17000FB8 RID: 4024
    ' (get) Token: 0x06002AD4 RID: 10964 RVA: 0x001D12CF File Offset: 0x001CF4CF
    ' (set) Token: 0x06002AD5 RID: 10965 RVA: 0x001D12DC File Offset: 0x001CF4DC
    Friend WithEvents btnEB2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FB9 RID: 4025
    ' (get) Token: 0x06002AD6 RID: 10966 RVA: 0x001D131F File Offset: 0x001CF51F
    ' (set) Token: 0x06002AD7 RID: 10967 RVA: 0x001D132C File Offset: 0x001CF52C
    Friend WithEvents txtDiscountPer_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FBA RID: 4026
    ' (get) Token: 0x06002AD8 RID: 10968 RVA: 0x001D136F File Offset: 0x001CF56F
    ' (set) Token: 0x06002AD9 RID: 10969 RVA: 0x001D137C File Offset: 0x001CF57C
    Friend WithEvents txtAmt_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FBB RID: 4027
    ' (get) Token: 0x06002ADA RID: 10970 RVA: 0x001D13BF File Offset: 0x001CF5BF
    ' (set) Token: 0x06002ADB RID: 10971 RVA: 0x001D13CC File Offset: 0x001CF5CC
    Friend WithEvents txtServiceTaxAmount_Food As System.Windows.Forms.TextBox

    ' Token: 0x17000FBC RID: 4028
    ' (get) Token: 0x06002ADC RID: 10972 RVA: 0x001D140F File Offset: 0x001CF60F
    ' (set) Token: 0x06002ADD RID: 10973 RVA: 0x001D141C File Offset: 0x001CF61C
    Friend WithEvents txtQty_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FBD RID: 4029
    ' (get) Token: 0x06002ADE RID: 10974 RVA: 0x001D145F File Offset: 0x001CF65F
    ' (set) Token: 0x06002ADF RID: 10975 RVA: 0x001D146C File Offset: 0x001CF66C
    Friend WithEvents txtVATPer_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FBE RID: 4030
    ' (get) Token: 0x06002AE0 RID: 10976 RVA: 0x001D14AF File Offset: 0x001CF6AF
    ' (set) Token: 0x06002AE1 RID: 10977 RVA: 0x001D14BC File Offset: 0x001CF6BC
    Friend WithEvents txtRate_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FBF RID: 4031
    ' (get) Token: 0x06002AE2 RID: 10978 RVA: 0x001D14FF File Offset: 0x001CF6FF
    ' (set) Token: 0x06002AE3 RID: 10979 RVA: 0x001D150C File Offset: 0x001CF70C
    Friend WithEvents txtVATAmt_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FC0 RID: 4032
    ' (get) Token: 0x06002AE4 RID: 10980 RVA: 0x001D154F File Offset: 0x001CF74F
    ' (set) Token: 0x06002AE5 RID: 10981 RVA: 0x001D1559 File Offset: 0x001CF759
    Friend WithEvents Label1 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FC1 RID: 4033
    ' (get) Token: 0x06002AE6 RID: 10982 RVA: 0x001D1562 File Offset: 0x001CF762
    ' (set) Token: 0x06002AE7 RID: 10983 RVA: 0x001D156C File Offset: 0x001CF76C
    Friend WithEvents txtServiceTaxPer_Food As System.Windows.Forms.TextBox

    ' Token: 0x17000FC2 RID: 4034
    ' (get) Token: 0x06002AE8 RID: 10984 RVA: 0x001D15AF File Offset: 0x001CF7AF
    ' (set) Token: 0x06002AE9 RID: 10985 RVA: 0x001D15BC File Offset: 0x001CF7BC
    Friend WithEvents btnSettle As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FC3 RID: 4035
    ' (get) Token: 0x06002AEA RID: 10986 RVA: 0x001D15FF File Offset: 0x001CF7FF
    ' (set) Token: 0x06002AEB RID: 10987 RVA: 0x001D1609 File Offset: 0x001CF809
    Friend WithEvents lblDateTime As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FC4 RID: 4036
    ' (get) Token: 0x06002AEC RID: 10988 RVA: 0x001D1612 File Offset: 0x001CF812
    ' (set) Token: 0x06002AED RID: 10989 RVA: 0x001D161C File Offset: 0x001CF81C
    Friend WithEvents txtDiscountAmount_Food As System.Windows.Forms.TextBox


    ' Token: 0x17000FC5 RID: 4037
    ' (get) Token: 0x06002AEE RID: 10990 RVA: 0x001D165F File Offset: 0x001CF85F
    ' (set) Token: 0x06002AEF RID: 10991 RVA: 0x001D166C File Offset: 0x001CF86C
    Friend WithEvents btnSettle1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FC6 RID: 4038
    ' (get) Token: 0x06002AF0 RID: 10992 RVA: 0x001D16AF File Offset: 0x001CF8AF
    ' (set) Token: 0x06002AF1 RID: 10993 RVA: 0x001D16BC File Offset: 0x001CF8BC
    Friend WithEvents txtTotalAmt_Food As System.Windows.Forms.TextBox

    ' Token: 0x17000FC7 RID: 4039
    ' (get) Token: 0x06002AF2 RID: 10994 RVA: 0x001D16FF File Offset: 0x001CF8FF
    ' (set) Token: 0x06002AF3 RID: 10995 RVA: 0x001D1709 File Offset: 0x001CF909
    Friend WithEvents lblUser As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FC8 RID: 4040
    ' (get) Token: 0x06002AF4 RID: 10996 RVA: 0x001D1712 File Offset: 0x001CF912
    ' (set) Token: 0x06002AF5 RID: 10997 RVA: 0x001D171C File Offset: 0x001CF91C
    Friend WithEvents Label30 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FC9 RID: 4041
    ' (get) Token: 0x06002AF6 RID: 10998 RVA: 0x001D1725 File Offset: 0x001CF925
    ' (set) Token: 0x06002AF7 RID: 10999 RVA: 0x001D172F File Offset: 0x001CF92F
    Friend WithEvents txtSubTotal_Food As System.Windows.Forms.TextBox

    ' Token: 0x17000FCA RID: 4042
    ' (get) Token: 0x06002AF8 RID: 11000 RVA: 0x001D1738 File Offset: 0x001CF938
    ' (set) Token: 0x06002AF9 RID: 11001 RVA: 0x001D1742 File Offset: 0x001CF942
    Friend WithEvents txtCategory_Food As System.Windows.Forms.TextBox

    ' Token: 0x17000FCB RID: 4043
    ' (get) Token: 0x06002AFA RID: 11002 RVA: 0x001D174B File Offset: 0x001CF94B
    ' (set) Token: 0x06002AFB RID: 11003 RVA: 0x001D1755 File Offset: 0x001CF955
    Friend WithEvents txtTicketID As System.Windows.Forms.TextBox

    ' Token: 0x17000FCC RID: 4044
    ' (get) Token: 0x06002AFC RID: 11004 RVA: 0x001D175E File Offset: 0x001CF95E
    ' (set) Token: 0x06002AFD RID: 11005 RVA: 0x001D1768 File Offset: 0x001CF968
    Friend WithEvents txtFoodName As System.Windows.Forms.TextBox

    ' Token: 0x17000FCD RID: 4045
    ' (get) Token: 0x06002AFE RID: 11006 RVA: 0x001D1771 File Offset: 0x001CF971
    ' (set) Token: 0x06002AFF RID: 11007 RVA: 0x001D177C File Offset: 0x001CF97C
    Friend WithEvents btnSettle2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FCE RID: 4046
    ' (get) Token: 0x06002B00 RID: 11008 RVA: 0x001D17BF File Offset: 0x001CF9BF
    ' (set) Token: 0x06002B01 RID: 11009 RVA: 0x001D17C9 File Offset: 0x001CF9C9
    Friend WithEvents lblSet As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FCF RID: 4047
    ' (get) Token: 0x06002B02 RID: 11010 RVA: 0x001D17D2 File Offset: 0x001CF9D2
    ' (set) Token: 0x06002B03 RID: 11011 RVA: 0x001D17DC File Offset: 0x001CF9DC
    Friend WithEvents txtBillID As System.Windows.Forms.TextBox

    ' Token: 0x17000FD0 RID: 4048
    ' (get) Token: 0x06002B04 RID: 11012 RVA: 0x001D17E5 File Offset: 0x001CF9E5
    ' (set) Token: 0x06002B05 RID: 11013 RVA: 0x001D17EF File Offset: 0x001CF9EF
    Friend WithEvents txtNotes As System.Windows.Forms.RichTextBox

    ' Token: 0x17000FD1 RID: 4049
    ' (get) Token: 0x06002B06 RID: 11014 RVA: 0x001D17F8 File Offset: 0x001CF9F8
    ' (set) Token: 0x06002B07 RID: 11015 RVA: 0x001D1802 File Offset: 0x001CFA02
    Friend WithEvents txtBillID1 As System.Windows.Forms.TextBox

    ' Token: 0x17000FD2 RID: 4050
    ' (get) Token: 0x06002B08 RID: 11016 RVA: 0x001D180B File Offset: 0x001CFA0B
    ' (set) Token: 0x06002B09 RID: 11017 RVA: 0x001D1815 File Offset: 0x001CFA15
    Friend WithEvents txtBillID2 As System.Windows.Forms.TextBox

    ' Token: 0x17000FD3 RID: 4051
    ' (get) Token: 0x06002B0A RID: 11018 RVA: 0x001D181E File Offset: 0x001CFA1E
    ' (set) Token: 0x06002B0B RID: 11019 RVA: 0x001D1828 File Offset: 0x001CFA28
    Friend WithEvents CBox As System.Windows.Forms.ComboBox

    ' Token: 0x17000FD4 RID: 4052
    ' (get) Token: 0x06002B0C RID: 11020 RVA: 0x001D1831 File Offset: 0x001CFA31
    ' (set) Token: 0x06002B0D RID: 11021 RVA: 0x001D183B File Offset: 0x001CFA3B
    Friend WithEvents txtDeliveryPersonID As System.Windows.Forms.TextBox

    ' Token: 0x17000FD5 RID: 4053
    ' (get) Token: 0x06002B0E RID: 11022 RVA: 0x001D1844 File Offset: 0x001CFA44
    ' (set) Token: 0x06002B0F RID: 11023 RVA: 0x001D184E File Offset: 0x001CFA4E
    Friend WithEvents txtCashDrawer As System.Windows.Forms.TextBox

    ' Token: 0x17000FD6 RID: 4054
    ' (get) Token: 0x06002B10 RID: 11024 RVA: 0x001D1857 File Offset: 0x001CFA57
    ' (set) Token: 0x06002B11 RID: 11025 RVA: 0x001D1861 File Offset: 0x001CFA61
    Friend WithEvents txtExchangeRate As System.Windows.Forms.TextBox

    ' Token: 0x17000FD7 RID: 4055
    ' (get) Token: 0x06002B12 RID: 11026 RVA: 0x001D186A File Offset: 0x001CFA6A
    ' (set) Token: 0x06002B13 RID: 11027 RVA: 0x001D1874 File Offset: 0x001CFA74
    Friend WithEvents pnlHeader As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000FD8 RID: 4056
    ' (get) Token: 0x06002B14 RID: 11028 RVA: 0x001D187D File Offset: 0x001CFA7D
    ' (set) Token: 0x06002B15 RID: 11029 RVA: 0x001D1887 File Offset: 0x001CFA87
    Friend WithEvents txtBillID3 As System.Windows.Forms.TextBox

    ' Token: 0x17000FD9 RID: 4057
    ' (get) Token: 0x06002B16 RID: 11030 RVA: 0x001D1890 File Offset: 0x001CFA90
    ' (set) Token: 0x06002B17 RID: 11031 RVA: 0x001D189A File Offset: 0x001CFA9A
    Friend WithEvents lblPaymentMode3 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FDA RID: 4058
    ' (get) Token: 0x06002B18 RID: 11032 RVA: 0x001D18A3 File Offset: 0x001CFAA3
    ' (set) Token: 0x06002B19 RID: 11033 RVA: 0x001D18B0 File Offset: 0x001CFAB0
    Friend WithEvents btnUnpaidBills As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FDB RID: 4059
    ' (get) Token: 0x06002B1A RID: 11034 RVA: 0x001D18F3 File Offset: 0x001CFAF3
    ' (set) Token: 0x06002B1B RID: 11035 RVA: 0x001D1900 File Offset: 0x001CFB00
    Friend WithEvents btnRevert2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FDF RID: 4063
    ' (get) Token: 0x06002B22 RID: 11042 RVA: 0x001D1A33 File Offset: 0x001CFC33
    ' (set) Token: 0x06002B23 RID: 11043 RVA: 0x001D1A3D File Offset: 0x001CFC3D
    Friend WithEvents txtSCPer As System.Windows.Forms.TextBox

    ' Token: 0x17000FE0 RID: 4064
    ' (get) Token: 0x06002B24 RID: 11044 RVA: 0x001D1A46 File Offset: 0x001CFC46
    ' (set) Token: 0x06002B25 RID: 11045 RVA: 0x001D1A50 File Offset: 0x001CFC50
    Friend WithEvents txtSCAmount As System.Windows.Forms.TextBox

    ' Token: 0x17000FE1 RID: 4065
    ' (get) Token: 0x06002B26 RID: 11046 RVA: 0x001D1A59 File Offset: 0x001CFC59
    ' (set) Token: 0x06002B27 RID: 11047 RVA: 0x001D1A64 File Offset: 0x001CFC64
    Friend WithEvents btnKOTUpdate As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000FE2 RID: 4066
    ' (get) Token: 0x06002B28 RID: 11048 RVA: 0x001D1AA7 File Offset: 0x001CFCA7
    ' (set) Token: 0x06002B29 RID: 11049 RVA: 0x001D1AB1 File Offset: 0x001CFCB1
    Friend WithEvents Label34 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FE3 RID: 4067
    ' (get) Token: 0x06002B2A RID: 11050 RVA: 0x001D1ABA File Offset: 0x001CFCBA
    ' (set) Token: 0x06002B2B RID: 11051 RVA: 0x001D1AC4 File Offset: 0x001CFCC4
    Friend WithEvents Label33 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FE4 RID: 4068
    ' (get) Token: 0x06002B2C RID: 11052 RVA: 0x001D1ACD File Offset: 0x001CFCCD
    ' (set) Token: 0x06002B2D RID: 11053 RVA: 0x001D1AD8 File Offset: 0x001CFCD8
    Friend WithEvents txtKOTDiscPer As System.Windows.Forms.TextBox


    ' Token: 0x17000FE5 RID: 4069
    ' (get) Token: 0x06002B2E RID: 11054 RVA: 0x001D1B78 File Offset: 0x001CFD78
    ' (set) Token: 0x06002B2F RID: 11055 RVA: 0x001D1B84 File Offset: 0x001CFD84
    Friend WithEvents txtKOTDiscountReason As System.Windows.Forms.TextBox

    ' Token: 0x17000FE7 RID: 4071
    ' (get) Token: 0x06002B32 RID: 11058 RVA: 0x001D1BF5 File Offset: 0x001CFDF5
    ' (set) Token: 0x06002B33 RID: 11059 RVA: 0x001D1BFF File Offset: 0x001CFDFF
    Friend WithEvents TableLayoutPanel5 As System.Windows.Forms.TableLayoutPanel

    ' Token: 0x17000FE8 RID: 4072
    ' (get) Token: 0x06002B34 RID: 11060 RVA: 0x001D1C08 File Offset: 0x001CFE08
    ' (set) Token: 0x06002B35 RID: 11061 RVA: 0x001D1C12 File Offset: 0x001CFE12
    Friend WithEvents TableLayoutPanel6 As System.Windows.Forms.TableLayoutPanel


    ' Token: 0x17000FEC RID: 4076
    ' (get) Token: 0x06002B3C RID: 11068 RVA: 0x001D1D43 File Offset: 0x001CFF43
    ' (set) Token: 0x06002B3D RID: 11069 RVA: 0x001D1D4D File Offset: 0x001CFF4D

    ' Token: 0x17000FED RID: 4077
    ' (get) Token: 0x06002B3E RID: 11070 RVA: 0x001D1D56 File Offset: 0x001CFF56
    ' (set) Token: 0x06002B3F RID: 11071 RVA: 0x001D1D60 File Offset: 0x001CFF60


    ' Token: 0x17000FEE RID: 4078
    ' (get) Token: 0x06002B40 RID: 11072 RVA: 0x001D1DBE File Offset: 0x001CFFBE
    ' (set) Token: 0x06002B41 RID: 11073 RVA: 0x001D1DC8 File Offset: 0x001CFFC8
    Friend WithEvents txtHDDiscountPer As System.Windows.Forms.TextBox

    ' Token: 0x17000FEF RID: 4079
    ' (get) Token: 0x06002B42 RID: 11074 RVA: 0x001D1E68 File Offset: 0x001D0068
    ' (set) Token: 0x06002B43 RID: 11075 RVA: 0x001D1E72 File Offset: 0x001D0072
    Friend WithEvents Label43 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FF0 RID: 4080
    ' (get) Token: 0x06002B44 RID: 11076 RVA: 0x001D1E7B File Offset: 0x001D007B
    ' (set) Token: 0x06002B45 RID: 11077 RVA: 0x001D1E85 File Offset: 0x001D0085
    Friend WithEvents Label44 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FF1 RID: 4081
    ' (get) Token: 0x06002B46 RID: 11078 RVA: 0x001D1E8E File Offset: 0x001D008E
    ' (set) Token: 0x06002B47 RID: 11079 RVA: 0x001D1E98 File Offset: 0x001D0098
    Friend WithEvents Panel1 As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17000FF2 RID: 4082
    ' (get) Token: 0x06002B48 RID: 11080 RVA: 0x001D1EA1 File Offset: 0x001D00A1
    ' (set) Token: 0x06002B49 RID: 11081 RVA: 0x001D1EAB File Offset: 0x001D00AB
    Friend WithEvents Label39 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FF3 RID: 4083
    ' (get) Token: 0x06002B4A RID: 11082 RVA: 0x001D1EB4 File Offset: 0x001D00B4
    ' (set) Token: 0x06002B4B RID: 11083 RVA: 0x001D1EBE File Offset: 0x001D00BE
    Friend WithEvents Label40 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FF4 RID: 4084
    ' (get) Token: 0x06002B4C RID: 11084 RVA: 0x001D1EC7 File Offset: 0x001D00C7
    ' (set) Token: 0x06002B4D RID: 11085 RVA: 0x001D1ED4 File Offset: 0x001D00D4
    Friend WithEvents txtEBDiscountPer As System.Windows.Forms.TextBox


    ' Token: 0x17000FF5 RID: 4085
    ' (get) Token: 0x06002B4E RID: 11086 RVA: 0x001D1F74 File Offset: 0x001D0174
    ' (set) Token: 0x06002B4F RID: 11087 RVA: 0x001D1F80 File Offset: 0x001D0180
    Friend WithEvents txtEBDiscountReason As System.Windows.Forms.TextBox

    Friend WithEvents txtChange As System.Windows.Forms.TextBox
    ' Token: 0x17000FF6 RID: 4086
    ' (get) Token: 0x06002B50 RID: 11088 RVA: 0x001D1FDE File Offset: 0x001D01DE
    ' (set) Token: 0x06002B51 RID: 11089 RVA: 0x001D1FE8 File Offset: 0x001D01E8
    Friend WithEvents txtGrandTotal3 As System.Windows.Forms.TextBox

    ' Token: 0x17000FF7 RID: 4087
    ' (get) Token: 0x06002B52 RID: 11090 RVA: 0x001D1FF1 File Offset: 0x001D01F1
    ' (set) Token: 0x06002B53 RID: 11091 RVA: 0x001D1FFB File Offset: 0x001D01FB
    Friend WithEvents txtChange3 As System.Windows.Forms.TextBox

    ' Token: 0x17000FF8 RID: 4088
    ' (get) Token: 0x06002B54 RID: 11092 RVA: 0x001D2004 File Offset: 0x001D0204
    ' (set) Token: 0x06002B55 RID: 11093 RVA: 0x001D200E File Offset: 0x001D020E
    Friend WithEvents Label45 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FF9 RID: 4089
    ' (get) Token: 0x06002B56 RID: 11094 RVA: 0x001D2017 File Offset: 0x001D0217
    ' (set) Token: 0x06002B57 RID: 11095 RVA: 0x001D2021 File Offset: 0x001D0221
    Friend WithEvents Label46 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FFA RID: 4090
    ' (get) Token: 0x06002B58 RID: 11096 RVA: 0x001D202A File Offset: 0x001D022A
    ' (set) Token: 0x06002B59 RID: 11097 RVA: 0x001D2034 File Offset: 0x001D0234
    Friend WithEvents Label47 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17000FFB RID: 4091
    ' (get) Token: 0x06002B5A RID: 11098 RVA: 0x001D203D File Offset: 0x001D023D
    ' (set) Token: 0x06002B5B RID: 11099 RVA: 0x001D2048 File Offset: 0x001D0248
    Friend WithEvents txtCash3 As System.Windows.Forms.TextBox


    ' Token: 0x17000FFC RID: 4092
    ' (get) Token: 0x06002B5C RID: 11100 RVA: 0x001D20A6 File Offset: 0x001D02A6
    ' (set) Token: 0x06002B5D RID: 11101 RVA: 0x001D20B0 File Offset: 0x001D02B0
    Friend WithEvents K4 As System.Windows.Forms.TextBox

    ' Token: 0x17000FFD RID: 4093
    ' (get) Token: 0x06002B5E RID: 11102 RVA: 0x001D20B9 File Offset: 0x001D02B9
    ' (set) Token: 0x06002B5F RID: 11103 RVA: 0x001D20C3 File Offset: 0x001D02C3
    Friend WithEvents K3 As System.Windows.Forms.TextBox

    ' Token: 0x17000FFE RID: 4094
    ' (get) Token: 0x06002B60 RID: 11104 RVA: 0x001D20CC File Offset: 0x001D02CC
    ' (set) Token: 0x06002B61 RID: 11105 RVA: 0x001D20D6 File Offset: 0x001D02D6
    Friend WithEvents K2 As System.Windows.Forms.TextBox

    ' Token: 0x17000FFF RID: 4095
    ' (get) Token: 0x06002B62 RID: 11106 RVA: 0x001D20DF File Offset: 0x001D02DF
    ' (set) Token: 0x06002B63 RID: 11107 RVA: 0x001D20E9 File Offset: 0x001D02E9
    Friend WithEvents K1 As System.Windows.Forms.TextBox

    ' Token: 0x17001000 RID: 4096
    ' (get) Token: 0x06002B64 RID: 11108 RVA: 0x001D20F2 File Offset: 0x001D02F2
    ' (set) Token: 0x06002B65 RID: 11109 RVA: 0x001D20FC File Offset: 0x001D02FC
    Friend WithEvents txtTempDiscountPer As System.Windows.Forms.TextBox

    ' Token: 0x17001001 RID: 4097
    ' (get) Token: 0x06002B66 RID: 11110 RVA: 0x001D2105 File Offset: 0x001D0305
    ' (set) Token: 0x06002B67 RID: 11111 RVA: 0x001D210F File Offset: 0x001D030F
    Friend WithEvents txtTempQty As System.Windows.Forms.TextBox

    ' Token: 0x17001002 RID: 4098
    ' (get) Token: 0x06002B68 RID: 11112 RVA: 0x001D2118 File Offset: 0x001D0318
    ' (set) Token: 0x06002B69 RID: 11113 RVA: 0x001D2124 File Offset: 0x001D0324
    Friend WithEvents btnTables As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001003 RID: 4099
    ' (get) Token: 0x06002B6A RID: 11114 RVA: 0x001D2167 File Offset: 0x001D0367
    ' (set) Token: 0x06002B6B RID: 11115 RVA: 0x001D2174 File Offset: 0x001D0374
    Friend WithEvents txtItemsKOT As System.Windows.Forms.TextBox

    ' Token: 0x17001004 RID: 4100
    ' (get) Token: 0x06002B6C RID: 11116 RVA: 0x001D21ED File Offset: 0x001D03ED
    ' (set) Token: 0x06002B6D RID: 11117 RVA: 0x001D21F8 File Offset: 0x001D03F8
    Friend WithEvents txtItemsEB As System.Windows.Forms.TextBox


    ' Token: 0x17001005 RID: 4101
    ' (get) Token: 0x06002B6E RID: 11118 RVA: 0x001D2271 File Offset: 0x001D0471
    ' (set) Token: 0x06002B6F RID: 11119 RVA: 0x001D227C File Offset: 0x001D047C
    Friend WithEvents txtItemsHD As System.Windows.Forms.TextBox


    ' Token: 0x17001006 RID: 4102
    ' (get) Token: 0x06002B70 RID: 11120 RVA: 0x001D22F5 File Offset: 0x001D04F5
    ' (set) Token: 0x06002B71 RID: 11121 RVA: 0x001D2300 File Offset: 0x001D0500
    Friend WithEvents txtItemsTA As System.Windows.Forms.TextBox


    ' Token: 0x17001007 RID: 4103
    ' (get) Token: 0x06002B72 RID: 11122 RVA: 0x001D2379 File Offset: 0x001D0579
    ' (set) Token: 0x06002B73 RID: 11123 RVA: 0x001D2383 File Offset: 0x001D0583
    Friend WithEvents dgw As System.Windows.Forms.DataGridView

    ' Token: 0x17001008 RID: 4104
    ' (get) Token: 0x06002B74 RID: 11124 RVA: 0x001D238C File Offset: 0x001D058C
    ' (set) Token: 0x06002B75 RID: 11125 RVA: 0x001D2396 File Offset: 0x001D0596
    Friend WithEvents DataGridViewTextBoxColumn46 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17001009 RID: 4105
    ' (get) Token: 0x06002B76 RID: 11126 RVA: 0x001D239F File Offset: 0x001D059F
    ' (set) Token: 0x06002B77 RID: 11127 RVA: 0x001D23A9 File Offset: 0x001D05A9
    Friend WithEvents DataGridViewTextBoxColumn53 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x1700100A RID: 4106
    ' (get) Token: 0x06002B78 RID: 11128 RVA: 0x001D23B2 File Offset: 0x001D05B2
    ' (set) Token: 0x06002B79 RID: 11129 RVA: 0x001D23BC File Offset: 0x001D05BC
    Friend WithEvents btnSearch As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x1700100B RID: 4107
    ' (get) Token: 0x06002B7A RID: 11130 RVA: 0x001D23FF File Offset: 0x001D05FF
    ' (set) Token: 0x06002B7B RID: 11131 RVA: 0x001D240C File Offset: 0x001D060C
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x1700100C RID: 4108
    ' (get) Token: 0x06002B7C RID: 11132 RVA: 0x001D244F File Offset: 0x001D064F
    ' (set) Token: 0x06002B7D RID: 11133 RVA: 0x001D245C File Offset: 0x001D065C
    Friend WithEvents Button2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x1700100D RID: 4109
    ' (get) Token: 0x06002B7E RID: 11134 RVA: 0x001D249F File Offset: 0x001D069F
    ' (set) Token: 0x06002B7F RID: 11135 RVA: 0x001D24AC File Offset: 0x001D06AC
    Friend WithEvents Button3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x1700100E RID: 4110
    ' (get) Token: 0x06002B80 RID: 11136 RVA: 0x001D24EF File Offset: 0x001D06EF
    ' (set) Token: 0x06002B81 RID: 11137 RVA: 0x001D24FC File Offset: 0x001D06FC
    Friend WithEvents btnWallet2 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x1700100F RID: 4111
    ' (get) Token: 0x06002B82 RID: 11138 RVA: 0x001D253F File Offset: 0x001D073F
    ' (set) Token: 0x06002B83 RID: 11139 RVA: 0x001D254C File Offset: 0x001D074C
    Friend WithEvents btnWallet3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001010 RID: 4112
    ' (get) Token: 0x06002B84 RID: 11140 RVA: 0x001D258F File Offset: 0x001D078F
    ' (set) Token: 0x06002B85 RID: 11141 RVA: 0x001D259C File Offset: 0x001D079C
    Friend WithEvents btnWallet As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001012 RID: 4114
    ' (get) Token: 0x06002B88 RID: 11144 RVA: 0x001D262F File Offset: 0x001D082F
    ' (set) Token: 0x06002B89 RID: 11145 RVA: 0x001D263C File Offset: 0x001D083C
    Friend WithEvents btnUpdateFinalBill As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001013 RID: 4115
    ' (get) Token: 0x06002B8A RID: 11146 RVA: 0x001D267F File Offset: 0x001D087F
    ' (set) Token: 0x06002B8B RID: 11147 RVA: 0x001D2689 File Offset: 0x001D0889
    Friend WithEvents lblUserType As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17001014 RID: 4116
    ' (get) Token: 0x06002B8C RID: 11148 RVA: 0x001D2692 File Offset: 0x001D0892
    ' (set) Token: 0x06002B8D RID: 11149 RVA: 0x001D269C File Offset: 0x001D089C
    Friend WithEvents lblPrintMode As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17001015 RID: 4117
    ' (get) Token: 0x06002B8E RID: 11150 RVA: 0x001D26A5 File Offset: 0x001D08A5
    ' (set) Token: 0x06002B8F RID: 11151 RVA: 0x001D26B0 File Offset: 0x001D08B0
    Friend WithEvents btnCreditCustomer As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17001017 RID: 4119
    ' (get) Token: 0x06002B92 RID: 11154 RVA: 0x001D2743 File Offset: 0x001D0943
    ' (set) Token: 0x06002B93 RID: 11155 RVA: 0x001D2750 File Offset: 0x001D0950
    Friend WithEvents btnCreditCustomer2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17001018 RID: 4120
    ' (get) Token: 0x06002B94 RID: 11156 RVA: 0x001D2793 File Offset: 0x001D0993
    ' (set) Token: 0x06002B95 RID: 11157 RVA: 0x001D27A0 File Offset: 0x001D09A0
    Friend WithEvents btnCreditCustomer3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001019 RID: 4121
    ' (get) Token: 0x06002B96 RID: 11158 RVA: 0x001D27E3 File Offset: 0x001D09E3
    ' (set) Token: 0x06002B97 RID: 11159 RVA: 0x001D27ED File Offset: 0x001D09ED
    Friend WithEvents lblMemberID As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x1700101A RID: 4122
    ' (get) Token: 0x06002B98 RID: 11160 RVA: 0x001D27F6 File Offset: 0x001D09F6
    ' (set) Token: 0x06002B99 RID: 11161 RVA: 0x001D2800 File Offset: 0x001D0A00
    Friend WithEvents txtTransID As System.Windows.Forms.TextBox

    ' Token: 0x1700101B RID: 4123
    ' (get) Token: 0x06002B9A RID: 11162 RVA: 0x001D2809 File Offset: 0x001D0A09
    ' (set) Token: 0x06002B9B RID: 11163 RVA: 0x001D2814 File Offset: 0x001D0A14

    ' Token: 0x1700101C RID: 4124
    ' (get) Token: 0x06002B9C RID: 11164 RVA: 0x001D2857 File Offset: 0x001D0A57
    ' (set) Token: 0x06002B9D RID: 11165 RVA: 0x001D2861 File Offset: 0x001D0A61
    Friend WithEvents txtCustID As System.Windows.Forms.TextBox

    ' Token: 0x1700101D RID: 4125
    ' (get) Token: 0x06002B9E RID: 11166 RVA: 0x001D286A File Offset: 0x001D0A6A
    ' (set) Token: 0x06002B9F RID: 11167 RVA: 0x001D2874 File Offset: 0x001D0A74
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel

    ' Token: 0x1700101E RID: 4126
    ' (get) Token: 0x06002BA0 RID: 11168 RVA: 0x001D287D File Offset: 0x001D0A7D
    ' (set) Token: 0x06002BA1 RID: 11169 RVA: 0x001D2887 File Offset: 0x001D0A87

    ' Token: 0x1700101F RID: 4127
    ' (get) Token: 0x06002BA2 RID: 11170 RVA: 0x001D2890 File Offset: 0x001D0A90
    ' (set) Token: 0x06002BA3 RID: 11171 RVA: 0x001D289A File Offset: 0x001D0A9A

    ' Token: 0x17001020 RID: 4128
    ' (get) Token: 0x06002BA4 RID: 11172 RVA: 0x001D28A3 File Offset: 0x001D0AA3
    ' (set) Token: 0x06002BA5 RID: 11173 RVA: 0x001D28AD File Offset: 0x001D0AAD

    ' Token: 0x17001021 RID: 4129
    ' (get) Token: 0x06002BA6 RID: 11174 RVA: 0x001D28B6 File Offset: 0x001D0AB6
    ' (set) Token: 0x06002BA7 RID: 11175 RVA: 0x001D28C0 File Offset: 0x001D0AC0

    ' Token: 0x17001022 RID: 4130
    ' (get) Token: 0x06002BA8 RID: 11176 RVA: 0x001D28C9 File Offset: 0x001D0AC9
    ' (set) Token: 0x06002BA9 RID: 11177 RVA: 0x001D28D3 File Offset: 0x001D0AD3

    ' Token: 0x17001023 RID: 4131
    ' (get) Token: 0x06002BAA RID: 11178 RVA: 0x001D28DC File Offset: 0x001D0ADC
    ' (set) Token: 0x06002BAB RID: 11179 RVA: 0x001D28E6 File Offset: 0x001D0AE6

    ' Token: 0x17001024 RID: 4132
    ' (get) Token: 0x06002BAC RID: 11180 RVA: 0x001D28EF File Offset: 0x001D0AEF
    ' (set) Token: 0x06002BAD RID: 11181 RVA: 0x001D28F9 File Offset: 0x001D0AF9

    ' Token: 0x17001025 RID: 4133
    ' (get) Token: 0x06002BAE RID: 11182 RVA: 0x001D2902 File Offset: 0x001D0B02
    ' (set) Token: 0x06002BAF RID: 11183 RVA: 0x001D290C File Offset: 0x001D0B0C

    ' Token: 0x17001026 RID: 4134
    ' (get) Token: 0x06002BB0 RID: 11184 RVA: 0x001D2915 File Offset: 0x001D0B15
    ' (set) Token: 0x06002BB1 RID: 11185 RVA: 0x001D291F File Offset: 0x001D0B1F

    ' Token: 0x17001027 RID: 4135
    ' (get) Token: 0x06002BB2 RID: 11186 RVA: 0x001D2928 File Offset: 0x001D0B28
    ' (set) Token: 0x06002BB3 RID: 11187 RVA: 0x001D2932 File Offset: 0x001D0B32

    ' Token: 0x17001028 RID: 4136
    ' (get) Token: 0x06002BB4 RID: 11188 RVA: 0x001D293B File Offset: 0x001D0B3B
    ' (set) Token: 0x06002BB5 RID: 11189 RVA: 0x001D2945 File Offset: 0x001D0B45

    ' Token: 0x17001029 RID: 4137
    ' (get) Token: 0x06002BB6 RID: 11190 RVA: 0x001D294E File Offset: 0x001D0B4E
    ' (set) Token: 0x06002BB7 RID: 11191 RVA: 0x001D2958 File Offset: 0x001D0B58

    ' Token: 0x1700102A RID: 4138
    ' (get) Token: 0x06002BB8 RID: 11192 RVA: 0x001D2961 File Offset: 0x001D0B61
    ' (set) Token: 0x06002BB9 RID: 11193 RVA: 0x001D296B File Offset: 0x001D0B6B

    ' Token: 0x1700102B RID: 4139
    ' (get) Token: 0x06002BBA RID: 11194 RVA: 0x001D2974 File Offset: 0x001D0B74
    ' (set) Token: 0x06002BBB RID: 11195 RVA: 0x001D297E File Offset: 0x001D0B7E

    ' Token: 0x1700102C RID: 4140
    ' (get) Token: 0x06002BBC RID: 11196 RVA: 0x001D2987 File Offset: 0x001D0B87
    ' (set) Token: 0x06002BBD RID: 11197 RVA: 0x001D2991 File Offset: 0x001D0B91

    ' Token: 0x1700102D RID: 4141
    ' (get) Token: 0x06002BBE RID: 11198 RVA: 0x001D299A File Offset: 0x001D0B9A
    ' (set) Token: 0x06002BBF RID: 11199 RVA: 0x001D29A4 File Offset: 0x001D0BA4

    ' Token: 0x1700102E RID: 4142
    ' (get) Token: 0x06002BC0 RID: 11200 RVA: 0x001D29AD File Offset: 0x001D0BAD
    ' (set) Token: 0x06002BC1 RID: 11201 RVA: 0x001D29B7 File Offset: 0x001D0BB7

    ' Token: 0x1700102F RID: 4143
    ' (get) Token: 0x06002BC2 RID: 11202 RVA: 0x001D29C0 File Offset: 0x001D0BC0
    ' (set) Token: 0x06002BC3 RID: 11203 RVA: 0x001D29CA File Offset: 0x001D0BCA

    ' Token: 0x17001030 RID: 4144
    ' (get) Token: 0x06002BC4 RID: 11204 RVA: 0x001D29D3 File Offset: 0x001D0BD3
    ' (set) Token: 0x06002BC5 RID: 11205 RVA: 0x001D29DD File Offset: 0x001D0BDD

    ' Token: 0x17001031 RID: 4145
    ' (get) Token: 0x06002BC6 RID: 11206 RVA: 0x001D29E6 File Offset: 0x001D0BE6
    ' (set) Token: 0x06002BC7 RID: 11207 RVA: 0x001D29F0 File Offset: 0x001D0BF0

    ' Token: 0x17001032 RID: 4146
    ' (get) Token: 0x06002BC8 RID: 11208 RVA: 0x001D29F9 File Offset: 0x001D0BF9
    ' (set) Token: 0x06002BC9 RID: 11209 RVA: 0x001D2A03 File Offset: 0x001D0C03

    ' Token: 0x17001033 RID: 4147
    ' (get) Token: 0x06002BCA RID: 11210 RVA: 0x001D2A0C File Offset: 0x001D0C0C
    ' (set) Token: 0x06002BCB RID: 11211 RVA: 0x001D2A16 File Offset: 0x001D0C16

    ' Token: 0x17001034 RID: 4148
    ' (get) Token: 0x06002BCC RID: 11212 RVA: 0x001D2A1F File Offset: 0x001D0C1F
    ' (set) Token: 0x06002BCD RID: 11213 RVA: 0x001D2A29 File Offset: 0x001D0C29

    ' Token: 0x17001035 RID: 4149
    ' (get) Token: 0x06002BCE RID: 11214 RVA: 0x001D2A32 File Offset: 0x001D0C32
    ' (set) Token: 0x06002BCF RID: 11215 RVA: 0x001D2A3C File Offset: 0x001D0C3C

    ' Token: 0x17001036 RID: 4150
    ' (get) Token: 0x06002BD0 RID: 11216 RVA: 0x001D2A45 File Offset: 0x001D0C45
    ' (set) Token: 0x06002BD1 RID: 11217 RVA: 0x001D2A4F File Offset: 0x001D0C4F

    ' Token: 0x17001037 RID: 4151
    ' (get) Token: 0x06002BD2 RID: 11218 RVA: 0x001D2A58 File Offset: 0x001D0C58
    ' (set) Token: 0x06002BD3 RID: 11219 RVA: 0x001D2A62 File Offset: 0x001D0C62

    ' Token: 0x17001038 RID: 4152
    ' (get) Token: 0x06002BD4 RID: 11220 RVA: 0x001D2A6B File Offset: 0x001D0C6B
    ' (set) Token: 0x06002BD5 RID: 11221 RVA: 0x001D2A75 File Offset: 0x001D0C75

    ' Token: 0x17001039 RID: 4153
    ' (get) Token: 0x06002BD6 RID: 11222 RVA: 0x001D2A7E File Offset: 0x001D0C7E
    ' (set) Token: 0x06002BD7 RID: 11223 RVA: 0x001D2A88 File Offset: 0x001D0C88

    ' Token: 0x1700103A RID: 4154
    ' (get) Token: 0x06002BD8 RID: 11224 RVA: 0x001D2A91 File Offset: 0x001D0C91
    ' (set) Token: 0x06002BD9 RID: 11225 RVA: 0x001D2A9B File Offset: 0x001D0C9B

    ' Token: 0x1700103B RID: 4155
    ' (get) Token: 0x06002BDA RID: 11226 RVA: 0x001D2AA4 File Offset: 0x001D0CA4
    ' (set) Token: 0x06002BDB RID: 11227 RVA: 0x001D2AAE File Offset: 0x001D0CAE

    ' Token: 0x1700103C RID: 4156
    ' (get) Token: 0x06002BDC RID: 11228 RVA: 0x001D2AB7 File Offset: 0x001D0CB7
    ' (set) Token: 0x06002BDD RID: 11229 RVA: 0x001D2AC1 File Offset: 0x001D0CC1

    ' Token: 0x1700103D RID: 4157
    ' (get) Token: 0x06002BDE RID: 11230 RVA: 0x001D2ACA File Offset: 0x001D0CCA
    ' (set) Token: 0x06002BDF RID: 11231 RVA: 0x001D2AD4 File Offset: 0x001D0CD4

    ' Token: 0x1700103E RID: 4158
    ' (get) Token: 0x06002BE0 RID: 11232 RVA: 0x001D2ADD File Offset: 0x001D0CDD
    ' (set) Token: 0x06002BE1 RID: 11233 RVA: 0x001D2AE7 File Offset: 0x001D0CE7

    ' Token: 0x1700103F RID: 4159
    ' (get) Token: 0x06002BE2 RID: 11234 RVA: 0x001D2AF0 File Offset: 0x001D0CF0
    ' (set) Token: 0x06002BE3 RID: 11235 RVA: 0x001D2AFA File Offset: 0x001D0CFA

    ' Token: 0x17001040 RID: 4160
    ' (get) Token: 0x06002BE4 RID: 11236 RVA: 0x001D2B03 File Offset: 0x001D0D03
    ' (set) Token: 0x06002BE5 RID: 11237 RVA: 0x001D2B0D File Offset: 0x001D0D0D

    ' Token: 0x17001041 RID: 4161
    ' (get) Token: 0x06002BE6 RID: 11238 RVA: 0x001D2B16 File Offset: 0x001D0D16
    ' (set) Token: 0x06002BE7 RID: 11239 RVA: 0x001D2B20 File Offset: 0x001D0D20

    ' Token: 0x17001042 RID: 4162
    ' (get) Token: 0x06002BE8 RID: 11240 RVA: 0x001D2B29 File Offset: 0x001D0D29
    ' (set) Token: 0x06002BE9 RID: 11241 RVA: 0x001D2B33 File Offset: 0x001D0D33

    ' Token: 0x17001043 RID: 4163
    ' (get) Token: 0x06002BEA RID: 11242 RVA: 0x001D2B3C File Offset: 0x001D0D3C
    ' (set) Token: 0x06002BEB RID: 11243 RVA: 0x001D2B46 File Offset: 0x001D0D46

    ' Token: 0x17001044 RID: 4164
    ' (get) Token: 0x06002BEC RID: 11244 RVA: 0x001D2B4F File Offset: 0x001D0D4F
    ' (set) Token: 0x06002BED RID: 11245 RVA: 0x001D2B59 File Offset: 0x001D0D59

    ' Token: 0x17001045 RID: 4165
    ' (get) Token: 0x06002BEE RID: 11246 RVA: 0x001D2B62 File Offset: 0x001D0D62
    ' (set) Token: 0x06002BEF RID: 11247 RVA: 0x001D2B6C File Offset: 0x001D0D6C

    ' Token: 0x17001046 RID: 4166
    ' (get) Token: 0x06002BF0 RID: 11248 RVA: 0x001D2B75 File Offset: 0x001D0D75
    ' (set) Token: 0x06002BF1 RID: 11249 RVA: 0x001D2B7F File Offset: 0x001D0D7F

    ' Token: 0x17001047 RID: 4167
    ' (get) Token: 0x06002BF2 RID: 11250 RVA: 0x001D2B88 File Offset: 0x001D0D88
    ' (set) Token: 0x06002BF3 RID: 11251 RVA: 0x001D2B92 File Offset: 0x001D0D92

    ' Token: 0x17001048 RID: 4168
    ' (get) Token: 0x06002BF4 RID: 11252 RVA: 0x001D2B9B File Offset: 0x001D0D9B
    ' (set) Token: 0x06002BF5 RID: 11253 RVA: 0x001D2BA5 File Offset: 0x001D0DA5

    ' Token: 0x17001049 RID: 4169
    ' (get) Token: 0x06002BF6 RID: 11254 RVA: 0x001D2BAE File Offset: 0x001D0DAE
    ' (set) Token: 0x06002BF7 RID: 11255 RVA: 0x001D2BB8 File Offset: 0x001D0DB8

    ' Token: 0x1700104A RID: 4170
    ' (get) Token: 0x06002BF8 RID: 11256 RVA: 0x001D2BC1 File Offset: 0x001D0DC1
    ' (set) Token: 0x06002BF9 RID: 11257 RVA: 0x001D2BCB File Offset: 0x001D0DCB

    ' Token: 0x1700104B RID: 4171
    ' (get) Token: 0x06002BFA RID: 11258 RVA: 0x001D2BD4 File Offset: 0x001D0DD4
    ' (set) Token: 0x06002BFB RID: 11259 RVA: 0x001D2BDE File Offset: 0x001D0DDE

    ' Token: 0x1700104C RID: 4172
    ' (get) Token: 0x06002BFC RID: 11260 RVA: 0x001D2BE7 File Offset: 0x001D0DE7
    ' (set) Token: 0x06002BFD RID: 11261 RVA: 0x001D2BF1 File Offset: 0x001D0DF1

    ' Token: 0x1700104D RID: 4173
    ' (get) Token: 0x06002BFE RID: 11262 RVA: 0x001D2BFA File Offset: 0x001D0DFA
    ' (set) Token: 0x06002BFF RID: 11263 RVA: 0x001D2C04 File Offset: 0x001D0E04

    ' Token: 0x1700104E RID: 4174
    ' (get) Token: 0x06002C00 RID: 11264 RVA: 0x001D2C0D File Offset: 0x001D0E0D
    ' (set) Token: 0x06002C01 RID: 11265 RVA: 0x001D2C17 File Offset: 0x001D0E17

    ' Token: 0x1700104F RID: 4175
    ' (get) Token: 0x06002C02 RID: 11266 RVA: 0x001D2C20 File Offset: 0x001D0E20
    ' (set) Token: 0x06002C03 RID: 11267 RVA: 0x001D2C2A File Offset: 0x001D0E2A

    ' Token: 0x17001050 RID: 4176
    ' (get) Token: 0x06002C04 RID: 11268 RVA: 0x001D2C33 File Offset: 0x001D0E33
    ' (set) Token: 0x06002C05 RID: 11269 RVA: 0x001D2C3D File Offset: 0x001D0E3D

    ' Token: 0x17001051 RID: 4177
    ' (get) Token: 0x06002C06 RID: 11270 RVA: 0x001D2C46 File Offset: 0x001D0E46
    ' (set) Token: 0x06002C07 RID: 11271 RVA: 0x001D2C50 File Offset: 0x001D0E50

    ' Token: 0x17001052 RID: 4178
    ' (get) Token: 0x06002C08 RID: 11272 RVA: 0x001D2C59 File Offset: 0x001D0E59
    ' (set) Token: 0x06002C09 RID: 11273 RVA: 0x001D2C63 File Offset: 0x001D0E63

    ' Token: 0x17001053 RID: 4179
    ' (get) Token: 0x06002C0A RID: 11274 RVA: 0x001D2C6C File Offset: 0x001D0E6C
    ' (set) Token: 0x06002C0B RID: 11275 RVA: 0x001D2C76 File Offset: 0x001D0E76

    ' Token: 0x17001054 RID: 4180
    ' (get) Token: 0x06002C0C RID: 11276 RVA: 0x001D2C7F File Offset: 0x001D0E7F
    ' (set) Token: 0x06002C0D RID: 11277 RVA: 0x001D2C89 File Offset: 0x001D0E89

    ' Token: 0x17001055 RID: 4181
    ' (get) Token: 0x06002C0E RID: 11278 RVA: 0x001D2C92 File Offset: 0x001D0E92
    ' (set) Token: 0x06002C0F RID: 11279 RVA: 0x001D2C9C File Offset: 0x001D0E9C

    ' Token: 0x17001056 RID: 4182
    ' (get) Token: 0x06002C10 RID: 11280 RVA: 0x001D2CA5 File Offset: 0x001D0EA5
    ' (set) Token: 0x06002C11 RID: 11281 RVA: 0x001D2CAF File Offset: 0x001D0EAF

    ' Token: 0x17001057 RID: 4183
    ' (get) Token: 0x06002C12 RID: 11282 RVA: 0x001D2CB8 File Offset: 0x001D0EB8
    ' (set) Token: 0x06002C13 RID: 11283 RVA: 0x001D2CC2 File Offset: 0x001D0EC2

    ' Token: 0x17001058 RID: 4184
    ' (get) Token: 0x06002C14 RID: 11284 RVA: 0x001D2CCB File Offset: 0x001D0ECB
    ' (set) Token: 0x06002C15 RID: 11285 RVA: 0x001D2CD5 File Offset: 0x001D0ED5

    ' Token: 0x17001059 RID: 4185
    ' (get) Token: 0x06002C16 RID: 11286 RVA: 0x001D2CDE File Offset: 0x001D0EDE
    ' (set) Token: 0x06002C17 RID: 11287 RVA: 0x001D2CE8 File Offset: 0x001D0EE8

    ' Token: 0x1700105A RID: 4186
    ' (get) Token: 0x06002C18 RID: 11288 RVA: 0x001D2CF1 File Offset: 0x001D0EF1
    ' (set) Token: 0x06002C19 RID: 11289 RVA: 0x001D2CFB File Offset: 0x001D0EFB

    ' Token: 0x1700105B RID: 4187
    ' (get) Token: 0x06002C1A RID: 11290 RVA: 0x001D2D04 File Offset: 0x001D0F04
    ' (set) Token: 0x06002C1B RID: 11291 RVA: 0x001D2D0E File Offset: 0x001D0F0E

    ' Token: 0x1700105C RID: 4188
    ' (get) Token: 0x06002C1C RID: 11292 RVA: 0x001D2D17 File Offset: 0x001D0F17
    ' (set) Token: 0x06002C1D RID: 11293 RVA: 0x001D2D21 File Offset: 0x001D0F21

    ' Token: 0x1700105D RID: 4189
    ' (get) Token: 0x06002C1E RID: 11294 RVA: 0x001D2D2A File Offset: 0x001D0F2A
    ' (set) Token: 0x06002C1F RID: 11295 RVA: 0x001D2D34 File Offset: 0x001D0F34

    ' Token: 0x1700105E RID: 4190
    ' (get) Token: 0x06002C20 RID: 11296 RVA: 0x001D2D3D File Offset: 0x001D0F3D
    ' (set) Token: 0x06002C21 RID: 11297 RVA: 0x001D2D47 File Offset: 0x001D0F47

    ' Token: 0x1700105F RID: 4191
    ' (get) Token: 0x06002C22 RID: 11298 RVA: 0x001D2D50 File Offset: 0x001D0F50
    ' (set) Token: 0x06002C23 RID: 11299 RVA: 0x001D2D5C File Offset: 0x001D0F5C
    Friend WithEvents btnPizza1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001060 RID: 4192
    ' (get) Token: 0x06002C24 RID: 11300 RVA: 0x001D2D9F File Offset: 0x001D0F9F
    ' (set) Token: 0x06002C25 RID: 11301 RVA: 0x001D2DAC File Offset: 0x001D0FAC
    Friend WithEvents btnPizza2 As Guna.UI2.WinForms.Guna2GradientButton


    ' Token: 0x17001061 RID: 4193
    ' (get) Token: 0x06002C26 RID: 11302 RVA: 0x001D2DEF File Offset: 0x001D0FEF
    ' (set) Token: 0x06002C27 RID: 11303 RVA: 0x001D2DFC File Offset: 0x001D0FFC
    Friend WithEvents btnPizza3 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001062 RID: 4194
    ' (get) Token: 0x06002C28 RID: 11304 RVA: 0x001D2E3F File Offset: 0x001D103F
    ' (set) Token: 0x06002C29 RID: 11305 RVA: 0x001D2E4C File Offset: 0x001D104C
    Friend WithEvents btnPizza4 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17001063 RID: 4195
    ' (get) Token: 0x06002C2A RID: 11306 RVA: 0x001D2E8F File Offset: 0x001D108F
    ' (set) Token: 0x06002C2B RID: 11307 RVA: 0x001D2E99 File Offset: 0x001D1099

    ' Token: 0x17001064 RID: 4196
    ' (get) Token: 0x06002C2C RID: 11308 RVA: 0x001D2EA2 File Offset: 0x001D10A2
    ' (set) Token: 0x06002C2D RID: 11309 RVA: 0x001D2EAC File Offset: 0x001D10AC

    ' Token: 0x17001065 RID: 4197
    ' (get) Token: 0x06002C2E RID: 11310 RVA: 0x001D2EB5 File Offset: 0x001D10B5
    ' (set) Token: 0x06002C2F RID: 11311 RVA: 0x001D2EBF File Offset: 0x001D10BF

    ' Token: 0x17001066 RID: 4198
    ' (get) Token: 0x06002C30 RID: 11312 RVA: 0x001D2EC8 File Offset: 0x001D10C8
    ' (set) Token: 0x06002C31 RID: 11313 RVA: 0x001D2ED2 File Offset: 0x001D10D2
    Friend WithEvents Panel7 As MetroSet_UI.Controls.MetroSetPanel

    ' Token: 0x17001067 RID: 4199
    ' (get) Token: 0x06002C32 RID: 11314 RVA: 0x001D2EDB File Offset: 0x001D10DB
    ' (set) Token: 0x06002C33 RID: 11315 RVA: 0x001D2EE5 File Offset: 0x001D10E5
    Friend WithEvents Label36 As MetroSet_UI.Controls.MetroSetLabel

    ' Token: 0x17001068 RID: 4200
    ' (get) Token: 0x06002C34 RID: 11316 RVA: 0x001D2EEE File Offset: 0x001D10EE
    ' (set) Token: 0x06002C35 RID: 11317 RVA: 0x001D2EF8 File Offset: 0x001D10F8
    Friend WithEvents txtEBContactNo As System.Windows.Forms.TextBox

    ' Token: 0x17001069 RID: 4201
    ' (get) Token: 0x06002C36 RID: 11318 RVA: 0x001D2F01 File Offset: 0x001D1101
    ' (set) Token: 0x06002C37 RID: 11319 RVA: 0x001D2F0B File Offset: 0x001D110B

    ' Token: 0x1700106A RID: 4202
    ' (get) Token: 0x06002C38 RID: 11320 RVA: 0x001D2F14 File Offset: 0x001D1114
    ' (set) Token: 0x06002C39 RID: 11321 RVA: 0x001D2F1E File Offset: 0x001D111E

    ' Token: 0x1700106B RID: 4203
    ' (get) Token: 0x06002C3A RID: 11322 RVA: 0x001D2F27 File Offset: 0x001D1127
    ' (set) Token: 0x06002C3B RID: 11323 RVA: 0x001D2F31 File Offset: 0x001D1131

    ' Token: 0x1700106C RID: 4204
    ' (get) Token: 0x06002C3C RID: 11324 RVA: 0x001D2F3A File Offset: 0x001D113A
    ' (set) Token: 0x06002C3D RID: 11325 RVA: 0x001D2F44 File Offset: 0x001D1144

    ' Token: 0x1700106D RID: 4205
    ' (get) Token: 0x06002C3E RID: 11326 RVA: 0x001D2F4D File Offset: 0x001D114D
    ' (set) Token: 0x06002C3F RID: 11327 RVA: 0x001D2F57 File Offset: 0x001D1157

    ' Token: 0x1700106E RID: 4206
    ' (get) Token: 0x06002C40 RID: 11328 RVA: 0x001D2F60 File Offset: 0x001D1160
    ' (set) Token: 0x06002C41 RID: 11329 RVA: 0x001D2F6A File Offset: 0x001D116A

    ' Token: 0x1700106F RID: 4207
    ' (get) Token: 0x06002C42 RID: 11330 RVA: 0x001D2F73 File Offset: 0x001D1173
    ' (set) Token: 0x06002C43 RID: 11331 RVA: 0x001D2F7D File Offset: 0x001D117D

    ' Token: 0x17001070 RID: 4208
    ' (get) Token: 0x06002C44 RID: 11332 RVA: 0x001D2F86 File Offset: 0x001D1186
    ' (set) Token: 0x06002C45 RID: 11333 RVA: 0x001D2F90 File Offset: 0x001D1190

    ' Token: 0x17001071 RID: 4209
    ' (get) Token: 0x06002C46 RID: 11334 RVA: 0x001D2F99 File Offset: 0x001D1199
    ' (set) Token: 0x06002C47 RID: 11335 RVA: 0x001D2FA3 File Offset: 0x001D11A3

    ' Token: 0x17001072 RID: 4210
    ' (get) Token: 0x06002C48 RID: 11336 RVA: 0x001D2FAC File Offset: 0x001D11AC
    ' (set) Token: 0x06002C49 RID: 11337 RVA: 0x001D2FB6 File Offset: 0x001D11B6

    ' Token: 0x17001073 RID: 4211
    ' (get) Token: 0x06002C4A RID: 11338 RVA: 0x001D2FBF File Offset: 0x001D11BF
    ' (set) Token: 0x06002C4B RID: 11339 RVA: 0x001D2FC9 File Offset: 0x001D11C9

    ' Token: 0x17001074 RID: 4212
    ' (get) Token: 0x06002C4C RID: 11340 RVA: 0x001D2FD2 File Offset: 0x001D11D2
    ' (set) Token: 0x06002C4D RID: 11341 RVA: 0x001D2FDC File Offset: 0x001D11DC

    ' Token: 0x17001075 RID: 4213
    ' (get) Token: 0x06002C4E RID: 11342 RVA: 0x001D2FE5 File Offset: 0x001D11E5
    ' (set) Token: 0x06002C4F RID: 11343 RVA: 0x001D2FEF File Offset: 0x001D11EF

    ' Token: 0x17001076 RID: 4214
    ' (get) Token: 0x06002C50 RID: 11344 RVA: 0x001D2FF8 File Offset: 0x001D11F8
    ' (set) Token: 0x06002C51 RID: 11345 RVA: 0x001D3002 File Offset: 0x001D1202

    ' Token: 0x17001077 RID: 4215
    ' (get) Token: 0x06002C52 RID: 11346 RVA: 0x001D300B File Offset: 0x001D120B
    ' (set) Token: 0x06002C53 RID: 11347 RVA: 0x001D3015 File Offset: 0x001D1215

    ' Token: 0x17001078 RID: 4216
    ' (get) Token: 0x06002C54 RID: 11348 RVA: 0x001D301E File Offset: 0x001D121E
    ' (set) Token: 0x06002C55 RID: 11349 RVA: 0x001D3028 File Offset: 0x001D1228
    Friend WithEvents Panel8 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents Panel9 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents Panel10 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents Panel11 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents Button4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button7 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button8 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents DataGridViewTextBoxColumn34 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn35 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn36 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn37 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn38 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn39 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn40 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn41 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn42 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn43 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column25 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column26 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn44 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn45 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column29 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column35 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn31 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn32 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column24 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn33 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column34 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column30 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column31 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label38 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label42 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label48 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel12 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents Label49 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Panel2 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Button9 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label50 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label51 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label52 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label53 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label54 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox8 As System.Windows.Forms.TextBox
    Friend WithEvents TabPage6 As MetroSet_UI.Child.MetroSetSetTabPage
    Friend WithEvents Label60 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox9 As System.Windows.Forms.TextBox
    Friend WithEvents DataGridView6 As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridView8 As System.Windows.Forms.DataGridView
    Friend WithEvents TabPage7 As MetroSet_UI.Child.MetroSetSetTabPage
    Friend WithEvents DataGridView9 As System.Windows.Forms.DataGridView
    Friend WithEvents Label29 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox10 As System.Windows.Forms.TextBox
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents تسجيلمرتجعToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DataGridView10 As System.Windows.Forms.DataGridView
    Friend WithEvents Label56 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox12 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox13 As System.Windows.Forms.TextBox
    Friend WithEvents Label57 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents cmbcustname As System.Windows.Forms.ComboBox
    Friend WithEvents cmbphone As System.Windows.Forms.ComboBox
    Friend WithEvents txtSubTotal55 As System.Windows.Forms.TextBox
    Friend WithEvents custname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column38 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents billid As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents billdate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents discount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column39 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column40 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents aaaaaa As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents total As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents paymode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents user As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Button12 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button13 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents subtotal As System.Windows.Forms.TextBox
    Friend WithEvents TextBox14 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox15 As System.Windows.Forms.TextBox
    Friend WithEvents Button14 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents custname1 As ComboBox
    Friend WithEvents custphone1 As ComboBox
    Friend WithEvents empname As ComboBox
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents price As System.Windows.Forms.TextBox
    Friend WithEvents pid As System.Windows.Forms.TextBox
    Friend WithEvents Button15 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents max As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents DataGridViewTextBoxColumn64 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn65 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn66 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn67 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label76 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Column37 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column43 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column44 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column45 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column46 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column47 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column48 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column49 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column50 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label77 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents OldQty As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents MetroSetSwitch1 As MetroSet_UI.Controls.MetroSetSwitch
    Friend WithEvents Label58 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label59 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label62 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label64 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Panel6 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents Label65 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label66 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label67 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label68 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label69 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label73 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label70 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label71 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label72 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label9 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label74 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Panel13 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents dis1 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents state As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents StyleManager1 As MetroSet_UI.Components.StyleManager
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column33 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents avlqty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column42 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Button10 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button11 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label63 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label55 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label37 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label15 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents btnCash1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnCreditCard1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnDebitCard1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnWallet1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnCreditCustomer1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button16 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtpromo As TextBox
    Friend WithEvents Label75 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents embid As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label61 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents txtSubTotal1 As TextBox
    Friend WithEvents txtGrandTotal1 As TextBox
    Friend WithEvents TextBox11 As TextBox
    Friend WithEvents Button6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtTADiscountReason As TextBox
    Friend WithEvents txtTADiscountPer As TextBox
    Friend WithEvents Label41 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label26 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents txtChange1 As TextBox
    Friend WithEvents txtCash1 As TextBox
    Friend WithEvents Label13 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Label14 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents tlpTA As TableLayoutPanel
    Friend WithEvents btnTAx As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA0 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTAComma As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA9 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA8 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA7 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTA2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents MetroSetLabel1 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents txtAddress2 As TextBox
    Friend WithEvents ContextMenuStrip3 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents btnSwitch As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents Column19 As DataGridViewTextBoxColumn
    Friend WithEvents Column20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents Column36 As DataGridViewTextBoxColumn
    Friend WithEvents Column27 As DataGridViewTextBoxColumn
    Friend WithEvents Column32 As DataGridViewTextBoxColumn
    Friend WithEvents Column41 As DataGridViewTextBoxColumn
    Friend WithEvents Column51 As DataGridViewTextBoxColumn
    Friend WithEvents Guna2GradientButton6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Column52 As DataGridViewTextBoxColumn

    ' Token: 0x06002C56 RID: 11350
    Public Declare Ansi Function Wow64DisableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean

    ' Token: 0x06002C57 RID: 11351
    Public Declare Ansi Function Wow64EnableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean

    ' Token: 0x06002C58 RID: 11352 RVA: 0x001D3034 File Offset: 0x001D1234

End Class
