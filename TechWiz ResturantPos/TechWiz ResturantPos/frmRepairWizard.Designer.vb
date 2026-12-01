Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRepairWizard
    Inherits MetroSetForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
    Public Sub New()
        Me.UserButtons = New List(Of Button)()
        Me.sign_Indicator = 0
        Me.fl = False
        Me.str2 = 0
        Me.InitializeComponent()
    End Sub


    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button12 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtProductCode = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.MetroSetLabel2 = New System.Windows.Forms.Label()
        Me.embid = New System.Windows.Forms.Label()
        Me.Label61 = New System.Windows.Forms.Label()
        Me.NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        Me.Label63 = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.txtSubTotal1 = New System.Windows.Forms.TextBox()
        Me.txtTADiscountReason = New System.Windows.Forms.TextBox()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtChange1 = New System.Windows.Forms.TextBox()
        Me.txtCash1 = New System.Windows.Forms.TextBox()
        Me.MetroSetLabel3 = New System.Windows.Forms.Label()
        Me.Panel13 = New MetroSet_UI.Controls.MetroSetPanel()
        Me.txtParcelCharges = New System.Windows.Forms.TextBox()
        Me.price = New System.Windows.Forms.Label()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label57 = New System.Windows.Forms.Label()
        Me.TextBox12 = New System.Windows.Forms.TextBox()
        Me.txtNotes = New System.Windows.Forms.RichTextBox()
        Me.TextBox13 = New System.Windows.Forms.TextBox()
        Me.txtCustID = New System.Windows.Forms.TextBox()
        Me.btnUpdateFinalBill = New System.Windows.Forms.Button()
        Me.txtTransID = New System.Windows.Forms.TextBox()
        Me.K1 = New System.Windows.Forms.TextBox()
        Me.txtTempQty = New System.Windows.Forms.TextBox()
        Me.txtBillID2 = New System.Windows.Forms.TextBox()
        Me.txtTempDiscountPer = New System.Windows.Forms.TextBox()
        Me.txtBillID1 = New System.Windows.Forms.TextBox()
        Me.K4 = New System.Windows.Forms.TextBox()
        Me.btnSettle2 = New System.Windows.Forms.Button()
        Me.K3 = New System.Windows.Forms.TextBox()
        Me.txtTicketID = New System.Windows.Forms.TextBox()
        Me.K2 = New System.Windows.Forms.TextBox()
        Me.txtCategory_Food = New System.Windows.Forms.TextBox()
        Me.txtSCPer = New System.Windows.Forms.TextBox()
        Me.btnSettle1 = New System.Windows.Forms.Button()
        Me.txtSCAmount = New System.Windows.Forms.TextBox()
        Me.txtQty_Food = New System.Windows.Forms.TextBox()
        Me.txtBillID3 = New System.Windows.Forms.TextBox()
        Me.lblMemberID = New System.Windows.Forms.Label()
        Me.txtExchangeRate = New System.Windows.Forms.TextBox()
        Me.txtCashDrawer = New System.Windows.Forms.TextBox()
        Me.txtDeliveryPersonID = New System.Windows.Forms.TextBox()
        Me.CBox = New System.Windows.Forms.ComboBox()
        Me.txtBillID = New System.Windows.Forms.TextBox()
        Me.lblSet = New System.Windows.Forms.Label()
        Me.txtFoodName = New System.Windows.Forms.TextBox()
        Me.txtSubTotal_Food = New System.Windows.Forms.TextBox()
        Me.txtTotalAmt_Food = New System.Windows.Forms.TextBox()
        Me.txtDiscountAmount_Food = New System.Windows.Forms.TextBox()
        Me.btnSettle = New System.Windows.Forms.Button()
        Me.txtServiceTaxPer_Food = New System.Windows.Forms.TextBox()
        Me.txtVATAmt_Food = New System.Windows.Forms.TextBox()
        Me.txtRate_Food = New System.Windows.Forms.TextBox()
        Me.txtVATPer_Food = New System.Windows.Forms.TextBox()
        Me.txtServiceTaxAmount_Food = New System.Windows.Forms.TextBox()
        Me.txtAmt_Food = New System.Windows.Forms.TextBox()
        Me.txtDiscountPer_Food = New System.Windows.Forms.TextBox()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.btnNewBill2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button15 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnChangeQty1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCancel1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPlus1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMinus1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.OldQty = New System.Windows.Forms.Label()
        Me.state = New System.Windows.Forms.Label()
        Me.flpTA = New System.Windows.Forms.FlowLayoutPanel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TextBox11 = New System.Windows.Forms.NumericUpDown()
        Me.txtTADiscountPer = New System.Windows.Forms.NumericUpDown()
        Me.Label55 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Button16 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtpromo = New System.Windows.Forms.TextBox()
        Me.Label75 = New System.Windows.Forms.Label()
        Me.txtGrandTotal1 = New System.Windows.Forms.TextBox()
        Me.Button6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.MetroSetLabel4 = New System.Windows.Forms.Label()
        Me.Label58 = New System.Windows.Forms.Label()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.lblCurrencyValTA = New System.Windows.Forms.Label()
        Me.lblBalance1 = New System.Windows.Forms.Label()
        Me.MetroSetLabel1 = New System.Windows.Forms.Label()
        Me.flpItemsTA = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label16 = New System.Windows.Forms.Label()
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
        Me.IMEI = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.CusData = New System.Windows.Forms.GroupBox()
        Me.cmbPhone = New System.Windows.Forms.ComboBox()
        Me.CmbClint = New System.Windows.Forms.ComboBox()
        Me.FinalStep = New System.Windows.Forms.GroupBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.PrintCount = New System.Windows.Forms.NumericUpDown()
        Me.BtnSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtNote = New System.Windows.Forms.TextBox()
        Me.qty = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.IssuseData = New System.Windows.Forms.GroupBox()
        Me.txtPrice = New System.Windows.Forms.NumericUpDown()
        Me.txtRiskPer = New System.Windows.Forms.NumericUpDown()
        Me.cmbTime = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TxtPin = New System.Windows.Forms.TextBox()
        Me.CbRisk = New System.Windows.Forms.CheckBox()
        Me.CmbIssuse = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.CmbRebairType = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DeviceData = New System.Windows.Forms.GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.CmbImei = New System.Windows.Forms.ComboBox()
        Me.CmbState = New System.Windows.Forms.ComboBox()
        Me.CmbBrand = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.CmbModel = New System.Windows.Forms.ComboBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.ChkPrint = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel13.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTADiscountPer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CusData.SuspendLayout()
        Me.FinalStep.SuspendLayout()
        CType(Me.PrintCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.IssuseData.SuspendLayout()
        CType(Me.txtPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRiskPer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DeviceData.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(224, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 17)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "رقم الهاتف : "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(9, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 17)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "اسم العميل : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(22, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 17)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "نوع الصيانة : "
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(249, 22)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 17)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "العطل : "
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Button12)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.btnNewBill2)
        Me.Panel1.Controls.Add(Me.Button15)
        Me.Panel1.Controls.Add(Me.btnChangeQty1)
        Me.Panel1.Controls.Add(Me.btnCancel1)
        Me.Panel1.Controls.Add(Me.TextBox4)
        Me.Panel1.Controls.Add(Me.TextBox5)
        Me.Panel1.Controls.Add(Me.qty)
        Me.Panel1.Controls.Add(Me.btnPlus1)
        Me.Panel1.Controls.Add(Me.btnMinus1)
        Me.Panel1.Controls.Add(Me.OldQty)
        Me.Panel1.Controls.Add(Me.state)
        Me.Panel1.Controls.Add(Me.flpTA)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.Label58)
        Me.Panel1.Controls.Add(Me.Label59)
        Me.Panel1.Controls.Add(Me.lblCurrencyValTA)
        Me.Panel1.Controls.Add(Me.lblBalance1)
        Me.Panel1.Controls.Add(Me.MetroSetLabel1)
        Me.Panel1.Controls.Add(Me.flpItemsTA)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.DataGridView3)
        Me.Panel1.Controls.Add(Me.ComboBox1)
        Me.Panel1.Controls.Add(Me.CusData)
        Me.Panel1.Controls.Add(Me.FinalStep)
        Me.Panel1.Controls.Add(Me.IssuseData)
        Me.Panel1.Controls.Add(Me.DeviceData)
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(6, 91)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1222, 589)
        Me.Panel1.TabIndex = 11
        '
        'Button12
        '
        Me.Button12.Animated = True
        Me.Button12.BackColor = System.Drawing.Color.Transparent
        Me.Button12.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.BorderRadius = 10
        Me.Button12.BorderThickness = 1
        Me.Button12.CheckedState.Parent = Me.Button12
        Me.Button12.CustomImages.Parent = Me.Button12
        Me.Button12.Enabled = False
        Me.Button12.FillColor = System.Drawing.Color.White
        Me.Button12.FillColor2 = System.Drawing.Color.White
        Me.Button12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button12.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button12.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button12.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button12.HoverState.Parent = Me.Button12
        Me.Button12.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px
        Me.Button12.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button12.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button12.Location = New System.Drawing.Point(296, 480)
        Me.Button12.Name = "Button12"
        Me.Button12.ShadowDecoration.Parent = Me.Button12
        Me.Button12.Size = New System.Drawing.Size(139, 49)
        Me.Button12.TabIndex = 486
        Me.Button12.Text = "خصم علي الصنف"
        Me.Button12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtProductCode)
        Me.Panel2.Controls.Add(Me.txtID)
        Me.Panel2.Controls.Add(Me.MetroSetLabel2)
        Me.Panel2.Controls.Add(Me.embid)
        Me.Panel2.Controls.Add(Me.Label61)
        Me.Panel2.Controls.Add(Me.NumericUpDown1)
        Me.Panel2.Controls.Add(Me.Label63)
        Me.Panel2.Controls.Add(Me.ComboBox2)
        Me.Panel2.Controls.Add(Me.TextBox7)
        Me.Panel2.Controls.Add(Me.txtSubTotal1)
        Me.Panel2.Controls.Add(Me.txtTADiscountReason)
        Me.Panel2.Controls.Add(Me.Label41)
        Me.Panel2.Controls.Add(Me.Label26)
        Me.Panel2.Controls.Add(Me.txtChange1)
        Me.Panel2.Controls.Add(Me.txtCash1)
        Me.Panel2.Controls.Add(Me.MetroSetLabel3)
        Me.Panel2.Controls.Add(Me.Panel13)
        Me.Panel2.Controls.Add(Me.TextBox6)
        Me.Panel2.Controls.Add(Me.TextBox1)
        Me.Panel2.Location = New System.Drawing.Point(843, 316)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 10)
        Me.Panel2.TabIndex = 490
        Me.Panel2.Visible = False
        '
        'txtProductCode
        '
        Me.txtProductCode.Location = New System.Drawing.Point(55, 22)
        Me.txtProductCode.Name = "txtProductCode"
        Me.txtProductCode.Size = New System.Drawing.Size(100, 23)
        Me.txtProductCode.TabIndex = 492
        Me.txtProductCode.Visible = False
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(138, 17)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(100, 23)
        Me.txtID.TabIndex = 491
        Me.txtID.Visible = False
        '
        'MetroSetLabel2
        '
        Me.MetroSetLabel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.MetroSetLabel2.AutoSize = True
        Me.MetroSetLabel2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroSetLabel2.Location = New System.Drawing.Point(33, -36)
        Me.MetroSetLabel2.Name = "MetroSetLabel2"
        Me.MetroSetLabel2.Size = New System.Drawing.Size(97, 17)
        Me.MetroSetLabel2.TabIndex = 475
        Me.MetroSetLabel2.Text = " المدفوع  [F3] : "
        Me.MetroSetLabel2.Visible = False
        '
        'embid
        '
        Me.embid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.embid.AutoSize = True
        Me.embid.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.embid.Location = New System.Drawing.Point(150, -26)
        Me.embid.Name = "embid"
        Me.embid.Size = New System.Drawing.Size(59, 17)
        Me.embid.TabIndex = 471
        Me.embid.Text = "Label62"
        Me.embid.Visible = False
        '
        'Label61
        '
        Me.Label61.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label61.AutoSize = True
        Me.Label61.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label61.Location = New System.Drawing.Point(43, -28)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(67, 17)
        Me.Label61.TabIndex = 470
        Me.Label61.Text = "اسم البائع: "
        Me.Label61.Visible = False
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Location = New System.Drawing.Point(7, 11)
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(50, 23)
        Me.NumericUpDown1.TabIndex = 488
        Me.NumericUpDown1.Visible = False
        '
        'Label63
        '
        Me.Label63.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label63.AutoSize = True
        Me.Label63.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label63.Location = New System.Drawing.Point(117, -30)
        Me.Label63.Name = "Label63"
        Me.Label63.Size = New System.Drawing.Size(0, 18)
        Me.Label63.TabIndex = 468
        Me.Label63.Visible = False
        '
        'ComboBox2
        '
        Me.ComboBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ComboBox2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(142, -34)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(121, 24)
        Me.ComboBox2.TabIndex = 469
        Me.ComboBox2.Visible = False
        '
        'TextBox7
        '
        Me.TextBox7.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextBox7.Enabled = False
        Me.TextBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.Location = New System.Drawing.Point(85, -45)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(124, 26)
        Me.TextBox7.TabIndex = 467
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox7.Visible = False
        '
        'txtSubTotal1
        '
        Me.txtSubTotal1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtSubTotal1.Enabled = False
        Me.txtSubTotal1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal1.Location = New System.Drawing.Point(161, -39)
        Me.txtSubTotal1.Name = "txtSubTotal1"
        Me.txtSubTotal1.Size = New System.Drawing.Size(98, 26)
        Me.txtSubTotal1.TabIndex = 464
        Me.txtSubTotal1.Text = "0.00"
        Me.txtSubTotal1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSubTotal1.Visible = False
        '
        'txtTADiscountReason
        '
        Me.txtTADiscountReason.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtTADiscountReason.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTADiscountReason.Location = New System.Drawing.Point(111, -42)
        Me.txtTADiscountReason.Name = "txtTADiscountReason"
        Me.txtTADiscountReason.Size = New System.Drawing.Size(231, 26)
        Me.txtTADiscountReason.TabIndex = 455
        Me.txtTADiscountReason.Visible = False
        '
        'Label41
        '
        Me.Label41.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.Location = New System.Drawing.Point(33, -31)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(75, 17)
        Me.Label41.TabIndex = 460
        Me.Label41.Text = "سبب الخصم"
        Me.Label41.Visible = False
        '
        'Label26
        '
        Me.Label26.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(51, -40)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(103, 17)
        Me.Label26.TabIndex = 453
        Me.Label26.Text = "مجموع الطلبات : "
        Me.Label26.Visible = False
        '
        'txtChange1
        '
        Me.txtChange1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtChange1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChange1.Location = New System.Drawing.Point(153, -45)
        Me.txtChange1.Name = "txtChange1"
        Me.txtChange1.ReadOnly = True
        Me.txtChange1.Size = New System.Drawing.Size(124, 26)
        Me.txtChange1.TabIndex = 457
        Me.txtChange1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtChange1.Visible = False
        '
        'txtCash1
        '
        Me.txtCash1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtCash1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash1.Location = New System.Drawing.Point(150, -36)
        Me.txtCash1.Name = "txtCash1"
        Me.txtCash1.Size = New System.Drawing.Size(98, 26)
        Me.txtCash1.TabIndex = 456
        Me.txtCash1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCash1.Visible = False
        '
        'MetroSetLabel3
        '
        Me.MetroSetLabel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.MetroSetLabel3.AutoSize = True
        Me.MetroSetLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroSetLabel3.Location = New System.Drawing.Point(268, -30)
        Me.MetroSetLabel3.Name = "MetroSetLabel3"
        Me.MetroSetLabel3.Size = New System.Drawing.Size(51, 17)
        Me.MetroSetLabel3.TabIndex = 459
        Me.MetroSetLabel3.Text = "الباقى : "
        Me.MetroSetLabel3.Visible = False
        '
        'Panel13
        '
        Me.Panel13.BackgroundColor = System.Drawing.Color.White
        Me.Panel13.BorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.Panel13.BorderThickness = 1
        Me.Panel13.Controls.Add(Me.txtParcelCharges)
        Me.Panel13.Controls.Add(Me.price)
        Me.Panel13.Controls.Add(Me.DateTimePicker2)
        Me.Panel13.Controls.Add(Me.Label57)
        Me.Panel13.Controls.Add(Me.TextBox12)
        Me.Panel13.Controls.Add(Me.txtNotes)
        Me.Panel13.Controls.Add(Me.TextBox13)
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
        Me.Panel13.Location = New System.Drawing.Point(69, 27)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(10, 10)
        Me.Panel13.Style = MetroSet_UI.Enums.Style.Light
        Me.Panel13.StyleManager = Nothing
        Me.Panel13.TabIndex = 447
        Me.Panel13.ThemeAuthor = "Narwin"
        Me.Panel13.ThemeName = "MetroLight"
        Me.Panel13.Visible = False
        '
        'txtParcelCharges
        '
        Me.txtParcelCharges.Location = New System.Drawing.Point(66, 13)
        Me.txtParcelCharges.Name = "txtParcelCharges"
        Me.txtParcelCharges.Size = New System.Drawing.Size(100, 23)
        Me.txtParcelCharges.TabIndex = 481
        Me.txtParcelCharges.WordWrap = False
        '
        'price
        '
        Me.price.AutoSize = True
        Me.price.Location = New System.Drawing.Point(67, 42)
        Me.price.Name = "price"
        Me.price.Size = New System.Drawing.Size(59, 17)
        Me.price.TabIndex = 449
        Me.price.Text = "Label17"
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Location = New System.Drawing.Point(75, 13)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(10, 23)
        Me.DateTimePicker2.TabIndex = 480
        Me.DateTimePicker2.Visible = False
        '
        'Label57
        '
        Me.Label57.AutoSize = True
        Me.Label57.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label57.Location = New System.Drawing.Point(122, 160)
        Me.Label57.Name = "Label57"
        Me.Label57.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label57.Size = New System.Drawing.Size(225, 17)
        Me.Label57.TabIndex = 447
        Me.Label57.Text = "الكمية المتاحة من اخر صنف تم اضافته : "
        '
        'TextBox12
        '
        Me.TextBox12.Enabled = False
        Me.TextBox12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox12.Location = New System.Drawing.Point(196, 168)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(98, 26)
        Me.TextBox12.TabIndex = 446
        Me.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtNotes
        '
        Me.txtNotes.Location = New System.Drawing.Point(122, 116)
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(38, 32)
        Me.txtNotes.TabIndex = 0
        Me.txtNotes.Text = ""
        Me.txtNotes.Visible = False
        '
        'TextBox13
        '
        Me.TextBox13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox13.Enabled = False
        Me.TextBox13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox13.Location = New System.Drawing.Point(151, 154)
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.Size = New System.Drawing.Size(0, 26)
        Me.TextBox13.TabIndex = 448
        Me.TextBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox13.Visible = False
        Me.TextBox13.WordWrap = False
        '
        'txtCustID
        '
        Me.txtCustID.Location = New System.Drawing.Point(174, 170)
        Me.txtCustID.Name = "txtCustID"
        Me.txtCustID.Size = New System.Drawing.Size(102, 23)
        Me.txtCustID.TabIndex = 445
        Me.txtCustID.Visible = False
        '
        'btnUpdateFinalBill
        '
        Me.btnUpdateFinalBill.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnUpdateFinalBill.Enabled = False
        Me.btnUpdateFinalBill.FlatAppearance.BorderSize = 0
        Me.btnUpdateFinalBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdateFinalBill.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateFinalBill.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnUpdateFinalBill.Location = New System.Drawing.Point(171, 165)
        Me.btnUpdateFinalBill.Name = "btnUpdateFinalBill"
        Me.btnUpdateFinalBill.Size = New System.Drawing.Size(101, 33)
        Me.btnUpdateFinalBill.TabIndex = 392
        Me.btnUpdateFinalBill.Text = "Update"
        Me.btnUpdateFinalBill.UseVisualStyleBackColor = False
        Me.btnUpdateFinalBill.Visible = False
        '
        'txtTransID
        '
        Me.txtTransID.Location = New System.Drawing.Point(181, 170)
        Me.txtTransID.Name = "txtTransID"
        Me.txtTransID.Size = New System.Drawing.Size(102, 23)
        Me.txtTransID.TabIndex = 444
        Me.txtTransID.Visible = False
        '
        'K1
        '
        Me.K1.Location = New System.Drawing.Point(255, 162)
        Me.K1.Name = "K1"
        Me.K1.ReadOnly = True
        Me.K1.Size = New System.Drawing.Size(83, 23)
        Me.K1.TabIndex = 396
        Me.K1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K1.Visible = False
        '
        'txtTempQty
        '
        Me.txtTempQty.Location = New System.Drawing.Point(158, 170)
        Me.txtTempQty.Name = "txtTempQty"
        Me.txtTempQty.Size = New System.Drawing.Size(74, 23)
        Me.txtTempQty.TabIndex = 401
        Me.txtTempQty.Visible = False
        '
        'txtBillID2
        '
        Me.txtBillID2.Location = New System.Drawing.Point(225, 162)
        Me.txtBillID2.Name = "txtBillID2"
        Me.txtBillID2.ReadOnly = True
        Me.txtBillID2.Size = New System.Drawing.Size(83, 23)
        Me.txtBillID2.TabIndex = 329
        Me.txtBillID2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID2.Visible = False
        '
        'txtTempDiscountPer
        '
        Me.txtTempDiscountPer.Location = New System.Drawing.Point(191, 172)
        Me.txtTempDiscountPer.Name = "txtTempDiscountPer"
        Me.txtTempDiscountPer.Size = New System.Drawing.Size(100, 23)
        Me.txtTempDiscountPer.TabIndex = 400
        Me.txtTempDiscountPer.Visible = False
        '
        'txtBillID1
        '
        Me.txtBillID1.Location = New System.Drawing.Point(204, 162)
        Me.txtBillID1.Name = "txtBillID1"
        Me.txtBillID1.ReadOnly = True
        Me.txtBillID1.Size = New System.Drawing.Size(83, 23)
        Me.txtBillID1.TabIndex = 328
        Me.txtBillID1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID1.Visible = False
        '
        'K4
        '
        Me.K4.Location = New System.Drawing.Point(193, 174)
        Me.K4.Name = "K4"
        Me.K4.ReadOnly = True
        Me.K4.Size = New System.Drawing.Size(79, 23)
        Me.K4.TabIndex = 399
        Me.K4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K4.Visible = False
        '
        'btnSettle2
        '
        Me.btnSettle2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle2.BackColor = System.Drawing.Color.Brown
        Me.btnSettle2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSettle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle2.Location = New System.Drawing.Point(201, -234)
        Me.btnSettle2.Name = "btnSettle2"
        Me.btnSettle2.Size = New System.Drawing.Size(23, 47)
        Me.btnSettle2.TabIndex = 370
        Me.btnSettle2.Text = "Settle"
        Me.btnSettle2.UseVisualStyleBackColor = False
        Me.btnSettle2.Visible = False
        '
        'K3
        '
        Me.K3.Location = New System.Drawing.Point(192, 168)
        Me.K3.Name = "K3"
        Me.K3.ReadOnly = True
        Me.K3.Size = New System.Drawing.Size(79, 23)
        Me.K3.TabIndex = 398
        Me.K3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K3.Visible = False
        '
        'txtTicketID
        '
        Me.txtTicketID.Location = New System.Drawing.Point(185, 162)
        Me.txtTicketID.Name = "txtTicketID"
        Me.txtTicketID.ReadOnly = True
        Me.txtTicketID.Size = New System.Drawing.Size(83, 23)
        Me.txtTicketID.TabIndex = 324
        Me.txtTicketID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTicketID.Visible = False
        '
        'K2
        '
        Me.K2.Location = New System.Drawing.Point(188, 169)
        Me.K2.Name = "K2"
        Me.K2.ReadOnly = True
        Me.K2.Size = New System.Drawing.Size(79, 23)
        Me.K2.TabIndex = 397
        Me.K2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.K2.Visible = False
        '
        'txtCategory_Food
        '
        Me.txtCategory_Food.Location = New System.Drawing.Point(196, 162)
        Me.txtCategory_Food.Name = "txtCategory_Food"
        Me.txtCategory_Food.ReadOnly = True
        Me.txtCategory_Food.Size = New System.Drawing.Size(83, 23)
        Me.txtCategory_Food.TabIndex = 323
        Me.txtCategory_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCategory_Food.Visible = False
        '
        'txtSCPer
        '
        Me.txtSCPer.Location = New System.Drawing.Point(190, 171)
        Me.txtSCPer.Name = "txtSCPer"
        Me.txtSCPer.ReadOnly = True
        Me.txtSCPer.Size = New System.Drawing.Size(75, 23)
        Me.txtSCPer.TabIndex = 395
        Me.txtSCPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSCPer.Visible = False
        '
        'btnSettle1
        '
        Me.btnSettle1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle1.BackColor = System.Drawing.Color.Brown
        Me.btnSettle1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSettle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle1.Location = New System.Drawing.Point(166, -232)
        Me.btnSettle1.Name = "btnSettle1"
        Me.btnSettle1.Size = New System.Drawing.Size(26, 47)
        Me.btnSettle1.TabIndex = 372
        Me.btnSettle1.Text = "Settle"
        Me.btnSettle1.UseVisualStyleBackColor = False
        Me.btnSettle1.Visible = False
        '
        'txtSCAmount
        '
        Me.txtSCAmount.Location = New System.Drawing.Point(190, 171)
        Me.txtSCAmount.Name = "txtSCAmount"
        Me.txtSCAmount.ReadOnly = True
        Me.txtSCAmount.Size = New System.Drawing.Size(75, 23)
        Me.txtSCAmount.TabIndex = 394
        Me.txtSCAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSCAmount.Visible = False
        '
        'txtQty_Food
        '
        Me.txtQty_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty_Food.Location = New System.Drawing.Point(189, 162)
        Me.txtQty_Food.Name = "txtQty_Food"
        Me.txtQty_Food.Size = New System.Drawing.Size(84, 20)
        Me.txtQty_Food.TabIndex = 13
        Me.txtQty_Food.Text = "1"
        Me.txtQty_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtQty_Food.Visible = False
        '
        'txtBillID3
        '
        Me.txtBillID3.Location = New System.Drawing.Point(156, 170)
        Me.txtBillID3.Name = "txtBillID3"
        Me.txtBillID3.ReadOnly = True
        Me.txtBillID3.Size = New System.Drawing.Size(79, 23)
        Me.txtBillID3.TabIndex = 393
        Me.txtBillID3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID3.Visible = False
        '
        'lblMemberID
        '
        Me.lblMemberID.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblMemberID.AutoSize = True
        Me.lblMemberID.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMemberID.Location = New System.Drawing.Point(23, -186)
        Me.lblMemberID.Name = "lblMemberID"
        Me.lblMemberID.Size = New System.Drawing.Size(112, 20)
        Me.lblMemberID.TabIndex = 443
        Me.lblMemberID.Text = "Member ID : "
        Me.lblMemberID.Visible = False
        '
        'txtExchangeRate
        '
        Me.txtExchangeRate.Location = New System.Drawing.Point(177, 170)
        Me.txtExchangeRate.Name = "txtExchangeRate"
        Me.txtExchangeRate.Size = New System.Drawing.Size(74, 23)
        Me.txtExchangeRate.TabIndex = 392
        Me.txtExchangeRate.Visible = False
        '
        'txtCashDrawer
        '
        Me.txtCashDrawer.Location = New System.Drawing.Point(193, 170)
        Me.txtCashDrawer.Name = "txtCashDrawer"
        Me.txtCashDrawer.Size = New System.Drawing.Size(74, 23)
        Me.txtCashDrawer.TabIndex = 391
        Me.txtCashDrawer.Visible = False
        '
        'txtDeliveryPersonID
        '
        Me.txtDeliveryPersonID.Location = New System.Drawing.Point(225, 170)
        Me.txtDeliveryPersonID.Name = "txtDeliveryPersonID"
        Me.txtDeliveryPersonID.Size = New System.Drawing.Size(74, 23)
        Me.txtDeliveryPersonID.TabIndex = 390
        Me.txtDeliveryPersonID.Visible = False
        '
        'CBox
        '
        Me.CBox.FormattingEnabled = True
        Me.CBox.Location = New System.Drawing.Point(158, 169)
        Me.CBox.Name = "CBox"
        Me.CBox.Size = New System.Drawing.Size(74, 24)
        Me.CBox.TabIndex = 330
        Me.CBox.Visible = False
        '
        'txtBillID
        '
        Me.txtBillID.Location = New System.Drawing.Point(193, 174)
        Me.txtBillID.Name = "txtBillID"
        Me.txtBillID.ReadOnly = True
        Me.txtBillID.Size = New System.Drawing.Size(79, 23)
        Me.txtBillID.TabIndex = 327
        Me.txtBillID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillID.Visible = False
        '
        'lblSet
        '
        Me.lblSet.AutoSize = True
        Me.lblSet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.lblSet.Location = New System.Drawing.Point(170, 165)
        Me.lblSet.Name = "lblSet"
        Me.lblSet.Size = New System.Drawing.Size(29, 17)
        Me.lblSet.TabIndex = 326
        Me.lblSet.Text = "Set"
        Me.lblSet.Visible = False
        '
        'txtFoodName
        '
        Me.txtFoodName.Location = New System.Drawing.Point(172, 168)
        Me.txtFoodName.Name = "txtFoodName"
        Me.txtFoodName.ReadOnly = True
        Me.txtFoodName.Size = New System.Drawing.Size(79, 23)
        Me.txtFoodName.TabIndex = 325
        Me.txtFoodName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtFoodName.Visible = False
        '
        'txtSubTotal_Food
        '
        Me.txtSubTotal_Food.Location = New System.Drawing.Point(167, 165)
        Me.txtSubTotal_Food.Name = "txtSubTotal_Food"
        Me.txtSubTotal_Food.ReadOnly = True
        Me.txtSubTotal_Food.Size = New System.Drawing.Size(79, 23)
        Me.txtSubTotal_Food.TabIndex = 322
        Me.txtSubTotal_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSubTotal_Food.Visible = False
        '
        'txtTotalAmt_Food
        '
        Me.txtTotalAmt_Food.Location = New System.Drawing.Point(174, 176)
        Me.txtTotalAmt_Food.Name = "txtTotalAmt_Food"
        Me.txtTotalAmt_Food.ReadOnly = True
        Me.txtTotalAmt_Food.Size = New System.Drawing.Size(79, 23)
        Me.txtTotalAmt_Food.TabIndex = 18
        Me.txtTotalAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalAmt_Food.Visible = False
        '
        'txtDiscountAmount_Food
        '
        Me.txtDiscountAmount_Food.Location = New System.Drawing.Point(158, 172)
        Me.txtDiscountAmount_Food.Name = "txtDiscountAmount_Food"
        Me.txtDiscountAmount_Food.ReadOnly = True
        Me.txtDiscountAmount_Food.Size = New System.Drawing.Size(74, 23)
        Me.txtDiscountAmount_Food.TabIndex = 19
        Me.txtDiscountAmount_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountAmount_Food.Visible = False
        '
        'btnSettle
        '
        Me.btnSettle.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSettle.BackColor = System.Drawing.Color.Brown
        Me.btnSettle.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSettle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettle.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettle.Location = New System.Drawing.Point(112, -163)
        Me.btnSettle.Name = "btnSettle"
        Me.btnSettle.Size = New System.Drawing.Size(30, 20)
        Me.btnSettle.TabIndex = 26
        Me.btnSettle.Text = "Settle"
        Me.btnSettle.UseVisualStyleBackColor = False
        Me.btnSettle.Visible = False
        '
        'txtServiceTaxPer_Food
        '
        Me.txtServiceTaxPer_Food.Location = New System.Drawing.Point(224, 168)
        Me.txtServiceTaxPer_Food.Name = "txtServiceTaxPer_Food"
        Me.txtServiceTaxPer_Food.ReadOnly = True
        Me.txtServiceTaxPer_Food.Size = New System.Drawing.Size(75, 23)
        Me.txtServiceTaxPer_Food.TabIndex = 16
        Me.txtServiceTaxPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxPer_Food.Visible = False
        '
        'txtVATAmt_Food
        '
        Me.txtVATAmt_Food.Location = New System.Drawing.Point(241, 168)
        Me.txtVATAmt_Food.Name = "txtVATAmt_Food"
        Me.txtVATAmt_Food.ReadOnly = True
        Me.txtVATAmt_Food.Size = New System.Drawing.Size(77, 23)
        Me.txtVATAmt_Food.TabIndex = 21
        Me.txtVATAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATAmt_Food.Visible = False
        '
        'txtRate_Food
        '
        Me.txtRate_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate_Food.Location = New System.Drawing.Point(181, 169)
        Me.txtRate_Food.Name = "txtRate_Food"
        Me.txtRate_Food.Size = New System.Drawing.Size(76, 20)
        Me.txtRate_Food.TabIndex = 12
        Me.txtRate_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRate_Food.Visible = False
        '
        'txtVATPer_Food
        '
        Me.txtVATPer_Food.Location = New System.Drawing.Point(177, 166)
        Me.txtVATPer_Food.Name = "txtVATPer_Food"
        Me.txtVATPer_Food.ReadOnly = True
        Me.txtVATPer_Food.Size = New System.Drawing.Size(78, 23)
        Me.txtVATPer_Food.TabIndex = 17
        Me.txtVATPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATPer_Food.Visible = False
        '
        'txtServiceTaxAmount_Food
        '
        Me.txtServiceTaxAmount_Food.Location = New System.Drawing.Point(280, 168)
        Me.txtServiceTaxAmount_Food.Name = "txtServiceTaxAmount_Food"
        Me.txtServiceTaxAmount_Food.ReadOnly = True
        Me.txtServiceTaxAmount_Food.Size = New System.Drawing.Size(76, 23)
        Me.txtServiceTaxAmount_Food.TabIndex = 20
        Me.txtServiceTaxAmount_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtServiceTaxAmount_Food.Visible = False
        '
        'txtAmt_Food
        '
        Me.txtAmt_Food.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmt_Food.Location = New System.Drawing.Point(205, 168)
        Me.txtAmt_Food.Name = "txtAmt_Food"
        Me.txtAmt_Food.ReadOnly = True
        Me.txtAmt_Food.Size = New System.Drawing.Size(81, 20)
        Me.txtAmt_Food.TabIndex = 14
        Me.txtAmt_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAmt_Food.Visible = False
        '
        'txtDiscountPer_Food
        '
        Me.txtDiscountPer_Food.Location = New System.Drawing.Point(211, 165)
        Me.txtDiscountPer_Food.Name = "txtDiscountPer_Food"
        Me.txtDiscountPer_Food.ReadOnly = True
        Me.txtDiscountPer_Food.Size = New System.Drawing.Size(76, 23)
        Me.txtDiscountPer_Food.TabIndex = 15
        Me.txtDiscountPer_Food.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountPer_Food.Visible = False
        '
        'TextBox6
        '
        Me.TextBox6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextBox6.Enabled = False
        Me.TextBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.Location = New System.Drawing.Point(160, -39)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(108, 26)
        Me.TextBox6.TabIndex = 466
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox6.Visible = False
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(161, -39)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(98, 26)
        Me.TextBox1.TabIndex = 465
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TextBox1.Visible = False
        '
        'btnNewBill2
        '
        Me.btnNewBill2.Animated = True
        Me.btnNewBill2.BackColor = System.Drawing.Color.Transparent
        Me.btnNewBill2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.BorderRadius = 10
        Me.btnNewBill2.BorderThickness = 1
        Me.btnNewBill2.CheckedState.Parent = Me.btnNewBill2
        Me.btnNewBill2.CustomImages.Parent = Me.btnNewBill2
        Me.btnNewBill2.FillColor = System.Drawing.Color.White
        Me.btnNewBill2.FillColor2 = System.Drawing.Color.White
        Me.btnNewBill2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewBill2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNewBill2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNewBill2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNewBill2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.new_ticket_96px1
        Me.btnNewBill2.HoverState.Parent = Me.btnNewBill2
        Me.btnNewBill2.Image = Global.ProFy_RPOS.My.Resources.Resources.new_ticket_96px
        Me.btnNewBill2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNewBill2.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNewBill2.Location = New System.Drawing.Point(9, 480)
        Me.btnNewBill2.Name = "btnNewBill2"
        Me.btnNewBill2.ShadowDecoration.Parent = Me.btnNewBill2
        Me.btnNewBill2.Size = New System.Drawing.Size(147, 49)
        Me.btnNewBill2.TabIndex = 484
        Me.btnNewBill2.Text = "فاتورة جديدة [F2]"
        Me.btnNewBill2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button15
        '
        Me.Button15.Animated = True
        Me.Button15.BackColor = System.Drawing.Color.Transparent
        Me.Button15.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.BorderRadius = 10
        Me.Button15.BorderThickness = 1
        Me.Button15.CheckedState.Parent = Me.Button15
        Me.Button15.CustomImages.Parent = Me.Button15
        Me.Button15.FillColor = System.Drawing.Color.White
        Me.Button15.FillColor2 = System.Drawing.Color.White
        Me.Button15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button15.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button15.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button15.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_tag_96px1
        Me.Button15.HoverState.Parent = Me.Button15
        Me.Button15.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_tag_96px
        Me.Button15.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button15.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button15.Location = New System.Drawing.Point(162, 480)
        Me.Button15.Name = "Button15"
        Me.Button15.ShadowDecoration.Parent = Me.Button15
        Me.Button15.Size = New System.Drawing.Size(128, 49)
        Me.Button15.TabIndex = 487
        Me.Button15.Text = "ازالة الخصومات" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F9]"
        Me.Button15.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnChangeQty1
        '
        Me.btnChangeQty1.Animated = True
        Me.btnChangeQty1.BackColor = System.Drawing.Color.Transparent
        Me.btnChangeQty1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.BorderRadius = 10
        Me.btnChangeQty1.BorderThickness = 1
        Me.btnChangeQty1.CheckedState.Parent = Me.btnChangeQty1
        Me.btnChangeQty1.CustomImages.Parent = Me.btnChangeQty1
        Me.btnChangeQty1.Enabled = False
        Me.btnChangeQty1.FillColor = System.Drawing.Color.White
        Me.btnChangeQty1.FillColor2 = System.Drawing.Color.White
        Me.btnChangeQty1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnChangeQty1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnChangeQty1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnChangeQty1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.map_editing_96px1
        Me.btnChangeQty1.HoverState.Parent = Me.btnChangeQty1
        Me.btnChangeQty1.Image = Global.ProFy_RPOS.My.Resources.Resources.map_editing_96px
        Me.btnChangeQty1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnChangeQty1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnChangeQty1.Location = New System.Drawing.Point(441, 480)
        Me.btnChangeQty1.Name = "btnChangeQty1"
        Me.btnChangeQty1.ShadowDecoration.Parent = Me.btnChangeQty1
        Me.btnChangeQty1.Size = New System.Drawing.Size(118, 49)
        Me.btnChangeQty1.TabIndex = 485
        Me.btnChangeQty1.Text = "تغير الكمية"
        Me.btnChangeQty1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnCancel1
        '
        Me.btnCancel1.Animated = True
        Me.btnCancel1.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.BorderRadius = 10
        Me.btnCancel1.BorderThickness = 1
        Me.btnCancel1.CheckedState.Parent = Me.btnCancel1
        Me.btnCancel1.CustomImages.Parent = Me.btnCancel1
        Me.btnCancel1.Enabled = False
        Me.btnCancel1.FillColor = System.Drawing.Color.White
        Me.btnCancel1.FillColor2 = System.Drawing.Color.White
        Me.btnCancel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCancel1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCancel1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCancel1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_book_96px1
        Me.btnCancel1.HoverState.Parent = Me.btnCancel1
        Me.btnCancel1.Image = Global.ProFy_RPOS.My.Resources.Resources.remove_book_96px
        Me.btnCancel1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCancel1.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnCancel1.Location = New System.Drawing.Point(765, 480)
        Me.btnCancel1.Name = "btnCancel1"
        Me.btnCancel1.ShadowDecoration.Parent = Me.btnCancel1
        Me.btnCancel1.Size = New System.Drawing.Size(118, 49)
        Me.btnCancel1.TabIndex = 483
        Me.btnCancel1.Text = "ازالة الصنف"
        Me.btnCancel1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPlus1
        '
        Me.btnPlus1.Animated = True
        Me.btnPlus1.BackColor = System.Drawing.Color.Transparent
        Me.btnPlus1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.BorderRadius = 10
        Me.btnPlus1.BorderThickness = 1
        Me.btnPlus1.CheckedState.Parent = Me.btnPlus1
        Me.btnPlus1.CustomImages.Parent = Me.btnPlus1
        Me.btnPlus1.Enabled = False
        Me.btnPlus1.FillColor = System.Drawing.Color.White
        Me.btnPlus1.FillColor2 = System.Drawing.Color.White
        Me.btnPlus1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPlus1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPlus1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPlus1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPlus1.HoverState.Parent = Me.btnPlus1
        Me.btnPlus1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPlus1.Location = New System.Drawing.Point(565, 480)
        Me.btnPlus1.Name = "btnPlus1"
        Me.btnPlus1.ShadowDecoration.Parent = Me.btnPlus1
        Me.btnPlus1.Size = New System.Drawing.Size(94, 49)
        Me.btnPlus1.TabIndex = 481
        Me.btnPlus1.Text = "+"
        '
        'btnMinus1
        '
        Me.btnMinus1.Animated = True
        Me.btnMinus1.BackColor = System.Drawing.Color.Transparent
        Me.btnMinus1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.BorderRadius = 10
        Me.btnMinus1.BorderThickness = 1
        Me.btnMinus1.CheckedState.Parent = Me.btnMinus1
        Me.btnMinus1.CustomImages.Parent = Me.btnMinus1
        Me.btnMinus1.Enabled = False
        Me.btnMinus1.FillColor = System.Drawing.Color.White
        Me.btnMinus1.FillColor2 = System.Drawing.Color.White
        Me.btnMinus1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinus1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnMinus1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMinus1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnMinus1.HoverState.Parent = Me.btnMinus1
        Me.btnMinus1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnMinus1.Location = New System.Drawing.Point(665, 480)
        Me.btnMinus1.Name = "btnMinus1"
        Me.btnMinus1.ShadowDecoration.Parent = Me.btnMinus1
        Me.btnMinus1.Size = New System.Drawing.Size(94, 49)
        Me.btnMinus1.TabIndex = 482
        Me.btnMinus1.Text = "-"
        '
        'OldQty
        '
        Me.OldQty.AutoSize = True
        Me.OldQty.Location = New System.Drawing.Point(142, -17)
        Me.OldQty.Name = "OldQty"
        Me.OldQty.Size = New System.Drawing.Size(0, 17)
        Me.OldQty.TabIndex = 480
        '
        'state
        '
        Me.state.AutoSize = True
        Me.state.Location = New System.Drawing.Point(645, 528)
        Me.state.Name = "state"
        Me.state.Size = New System.Drawing.Size(59, 17)
        Me.state.TabIndex = 479
        Me.state.Text = "Label17"
        Me.state.Visible = False
        '
        'flpTA
        '
        Me.flpTA.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.flpTA.Enabled = False
        Me.flpTA.Location = New System.Drawing.Point(912, 480)
        Me.flpTA.Name = "flpTA"
        Me.flpTA.Size = New System.Drawing.Size(303, 51)
        Me.flpTA.TabIndex = 478
        Me.flpTA.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TextBox11)
        Me.GroupBox1.Controls.Add(Me.txtTADiscountPer)
        Me.GroupBox1.Controls.Add(Me.Label55)
        Me.GroupBox1.Controls.Add(Me.Label37)
        Me.GroupBox1.Controls.Add(Me.Button16)
        Me.GroupBox1.Controls.Add(Me.txtpromo)
        Me.GroupBox1.Controls.Add(Me.Label75)
        Me.GroupBox1.Controls.Add(Me.txtGrandTotal1)
        Me.GroupBox1.Controls.Add(Me.Button6)
        Me.GroupBox1.Controls.Add(Me.MetroSetLabel4)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(455, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(383, 216)
        Me.GroupBox1.TabIndex = 478
        Me.GroupBox1.TabStop = False
        '
        'TextBox11
        '
        Me.TextBox11.DecimalPlaces = 2
        Me.TextBox11.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox11.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.TextBox11.Location = New System.Drawing.Point(120, 76)
        Me.TextBox11.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(110, 27)
        Me.TextBox11.TabIndex = 489
        '
        'txtTADiscountPer
        '
        Me.txtTADiscountPer.DecimalPlaces = 2
        Me.txtTADiscountPer.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTADiscountPer.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        Me.txtTADiscountPer.Location = New System.Drawing.Point(121, 45)
        Me.txtTADiscountPer.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        Me.txtTADiscountPer.Name = "txtTADiscountPer"
        Me.txtTADiscountPer.Size = New System.Drawing.Size(110, 27)
        Me.txtTADiscountPer.TabIndex = 488
        '
        'Label55
        '
        Me.Label55.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label55.AutoSize = True
        Me.Label55.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label55.Location = New System.Drawing.Point(9, 87)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(105, 17)
        Me.Label55.TabIndex = 477
        Me.Label55.Text = "خصم نقدي : [F11]"
        '
        'Label37
        '
        Me.Label37.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.Location = New System.Drawing.Point(11, 49)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(100, 34)
        Me.Label37.TabIndex = 476
        Me.Label37.Text = "نسبة الخصم % : " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F10]"
        '
        'Button16
        '
        Me.Button16.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Button16.Animated = True
        Me.Button16.BackColor = System.Drawing.Color.Transparent
        Me.Button16.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.BorderRadius = 10
        Me.Button16.BorderThickness = 1
        Me.Button16.CheckedState.Parent = Me.Button16
        Me.Button16.CustomImages.Parent = Me.Button16
        Me.Button16.FillColor = System.Drawing.Color.White
        Me.Button16.FillColor2 = System.Drawing.Color.White
        Me.Button16.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button16.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button16.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button16.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px1
        Me.Button16.HoverState.Parent = Me.Button16
        Me.Button16.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px
        Me.Button16.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button16.Location = New System.Drawing.Point(244, 16)
        Me.Button16.Name = "Button16"
        Me.Button16.ShadowDecoration.Parent = Me.Button16
        Me.Button16.Size = New System.Drawing.Size(133, 25)
        Me.Button16.TabIndex = 474
        Me.Button16.Text = "تطبيق البروموكود"
        Me.Button16.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtpromo
        '
        Me.txtpromo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtpromo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpromo.Location = New System.Drawing.Point(121, 16)
        Me.txtpromo.Name = "txtpromo"
        Me.txtpromo.Size = New System.Drawing.Size(110, 26)
        Me.txtpromo.TabIndex = 472
        Me.txtpromo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label75
        '
        Me.Label75.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label75.AutoSize = True
        Me.Label75.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label75.Location = New System.Drawing.Point(11, 16)
        Me.Label75.Name = "Label75"
        Me.Label75.Size = New System.Drawing.Size(77, 17)
        Me.Label75.TabIndex = 473
        Me.Label75.Text = "البروموكود : "
        '
        'txtGrandTotal1
        '
        Me.txtGrandTotal1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtGrandTotal1.Enabled = False
        Me.txtGrandTotal1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal1.Location = New System.Drawing.Point(120, 109)
        Me.txtGrandTotal1.Name = "txtGrandTotal1"
        Me.txtGrandTotal1.Size = New System.Drawing.Size(108, 26)
        Me.txtGrandTotal1.TabIndex = 463
        Me.txtGrandTotal1.Text = "0.00"
        Me.txtGrandTotal1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button6
        '
        Me.Button6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Button6.Animated = True
        Me.Button6.BackColor = System.Drawing.Color.Transparent
        Me.Button6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.BorderRadius = 10
        Me.Button6.BorderThickness = 1
        Me.Button6.CheckedState.Parent = Me.Button6
        Me.Button6.CustomImages.Parent = Me.Button6
        Me.Button6.FillColor = System.Drawing.Color.White
        Me.Button6.FillColor2 = System.Drawing.Color.White
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button6.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button6.HoverState.Parent = Me.Button6
        Me.Button6.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px
        Me.Button6.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button6.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button6.Location = New System.Drawing.Point(244, 45)
        Me.Button6.Name = "Button6"
        Me.Button6.ShadowDecoration.Parent = Me.Button6
        Me.Button6.Size = New System.Drawing.Size(133, 52)
        Me.Button6.TabIndex = 461
        Me.Button6.Text = "خصم [F12]"
        Me.Button6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'MetroSetLabel4
        '
        Me.MetroSetLabel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.MetroSetLabel4.AutoSize = True
        Me.MetroSetLabel4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroSetLabel4.Location = New System.Drawing.Point(4, 113)
        Me.MetroSetLabel4.Name = "MetroSetLabel4"
        Me.MetroSetLabel4.Size = New System.Drawing.Size(103, 17)
        Me.MetroSetLabel4.TabIndex = 458
        Me.MetroSetLabel4.Text = "المبلغ المطلوب : "
        '
        'Label58
        '
        Me.Label58.AutoSize = True
        Me.Label58.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label58.Location = New System.Drawing.Point(355, 453)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(19, 20)
        Me.Label58.TabIndex = 452
        Me.Label58.Text = "0"
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label59.Location = New System.Drawing.Point(251, 454)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(98, 20)
        Me.Label59.TabIndex = 451
        Me.Label59.Text = "اجمالى الكمية :"
        '
        'lblCurrencyValTA
        '
        Me.lblCurrencyValTA.AutoSize = True
        Me.lblCurrencyValTA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCurrencyValTA.Location = New System.Drawing.Point(192, 453)
        Me.lblCurrencyValTA.Name = "lblCurrencyValTA"
        Me.lblCurrencyValTA.Size = New System.Drawing.Size(53, 20)
        Me.lblCurrencyValTA.TabIndex = 450
        Me.lblCurrencyValTA.Text = "lblVal"
        Me.lblCurrencyValTA.Visible = False
        '
        'lblBalance1
        '
        Me.lblBalance1.AutoSize = True
        Me.lblBalance1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance1.Location = New System.Drawing.Point(141, 454)
        Me.lblBalance1.Name = "lblBalance1"
        Me.lblBalance1.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance1.TabIndex = 449
        Me.lblBalance1.Text = "0.00"
        '
        'MetroSetLabel1
        '
        Me.MetroSetLabel1.AutoSize = True
        Me.MetroSetLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetroSetLabel1.Location = New System.Drawing.Point(86, 454)
        Me.MetroSetLabel1.Name = "MetroSetLabel1"
        Me.MetroSetLabel1.Size = New System.Drawing.Size(56, 20)
        Me.MetroSetLabel1.TabIndex = 448
        Me.MetroSetLabel1.Text = "المبلغ : "
        '
        'flpItemsTA
        '
        Me.flpItemsTA.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpItemsTA.Location = New System.Drawing.Point(853, 33)
        Me.flpItemsTA.Name = "flpItemsTA"
        Me.flpItemsTA.Size = New System.Drawing.Size(362, 189)
        Me.flpItemsTA.TabIndex = 382
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(858, 9)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(70, 17)
        Me.Label16.TabIndex = 44
        Me.Label16.Text = "قطعة الغيار : "
        '
        'DataGridView3
        '
        Me.DataGridView3.AllowUserToAddRows = False
        Me.DataGridView3.AllowUserToDeleteRows = False
        Me.DataGridView3.AllowUserToResizeColumns = False
        Me.DataGridView3.AllowUserToResizeRows = False
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView3.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle18
        Me.DataGridView3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView3.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.DataGridView3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView3.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.DataGridView3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle19.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView3.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle19
        Me.DataGridView3.ColumnHeadersHeight = 30
        Me.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView3.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.Column21, Me.Column22, Me.DataGridViewTextBoxColumn22, Me.Column14, Me.Column16, Me.cost, Me.Column33, Me.avlqty, Me.Column42, Me.IMEI})
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle32.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView3.DefaultCellStyle = DataGridViewCellStyle32
        Me.DataGridView3.EnableHeadersVisualStyles = False
        Me.DataGridView3.GridColor = System.Drawing.Color.White
        Me.DataGridView3.Location = New System.Drawing.Point(458, 228)
        Me.DataGridView3.MultiSelect = False
        Me.DataGridView3.Name = "DataGridView3"
        Me.DataGridView3.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle33.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle33.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle33.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView3.RowHeadersDefaultCellStyle = DataGridViewCellStyle33
        Me.DataGridView3.RowHeadersVisible = False
        Me.DataGridView3.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle34.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle34.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.DataGridView3.RowsDefaultCellStyle = DataGridViewCellStyle34
        Me.DataGridView3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView3.Size = New System.Drawing.Size(757, 214)
        Me.DataGridView3.TabIndex = 359
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.HeaderText = "اسم المنتج"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn13.DefaultCellStyle = DataGridViewCellStyle20
        Me.DataGridViewTextBoxColumn13.HeaderText = "السعر"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn14.DefaultCellStyle = DataGridViewCellStyle21
        Me.DataGridViewTextBoxColumn14.HeaderText = "الكمية"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'DataGridViewTextBoxColumn15
        '
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn15.DefaultCellStyle = DataGridViewCellStyle22
        Me.DataGridViewTextBoxColumn15.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Visible = False
        '
        'DataGridViewTextBoxColumn16
        '
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn16.DefaultCellStyle = DataGridViewCellStyle23
        Me.DataGridViewTextBoxColumn16.HeaderText = "نسبة الخصم"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn17.DefaultCellStyle = DataGridViewCellStyle24
        Me.DataGridViewTextBoxColumn17.HeaderText = "قيمة الخصم"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn18.DefaultCellStyle = DataGridViewCellStyle25
        Me.DataGridViewTextBoxColumn18.HeaderText = "ST %"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.Visible = False
        '
        'DataGridViewTextBoxColumn19
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn19.DefaultCellStyle = DataGridViewCellStyle26
        Me.DataGridViewTextBoxColumn19.HeaderText = "ST Amount"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.Visible = False
        '
        'DataGridViewTextBoxColumn20
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn20.DefaultCellStyle = DataGridViewCellStyle27
        Me.DataGridViewTextBoxColumn20.HeaderText = "HST %"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.Visible = False
        '
        'DataGridViewTextBoxColumn21
        '
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn21.DefaultCellStyle = DataGridViewCellStyle28
        Me.DataGridViewTextBoxColumn21.HeaderText = "HST Amt"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.Visible = False
        '
        'Column21
        '
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column21.DefaultCellStyle = DataGridViewCellStyle29
        Me.Column21.HeaderText = "SC %"
        Me.Column21.Name = "Column21"
        Me.Column21.Visible = False
        '
        'Column22
        '
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column22.DefaultCellStyle = DataGridViewCellStyle30
        Me.Column22.HeaderText = "SC Amount"
        Me.Column22.Name = "Column22"
        Me.Column22.Visible = False
        '
        'DataGridViewTextBoxColumn22
        '
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn22.DefaultCellStyle = DataGridViewCellStyle31
        Me.DataGridViewTextBoxColumn22.HeaderText = "Total Amt."
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.Visible = False
        '
        'Column14
        '
        Me.Column14.HeaderText = "Notes"
        Me.Column14.Name = "Column14"
        Me.Column14.Visible = False
        '
        'Column16
        '
        Me.Column16.HeaderText = "TempDesc"
        Me.Column16.Name = "Column16"
        Me.Column16.Visible = False
        '
        'cost
        '
        Me.cost.HeaderText = "التكلفة"
        Me.cost.Name = "cost"
        '
        'Column33
        '
        Me.Column33.HeaderText = "Category"
        Me.Column33.Name = "Column33"
        Me.Column33.Visible = False
        '
        'avlqty
        '
        Me.avlqty.HeaderText = "الكمية المتاحة"
        Me.avlqty.Name = "avlqty"
        '
        'Column42
        '
        Me.Column42.HeaderText = "item"
        Me.Column42.Name = "Column42"
        Me.Column42.Visible = False
        '
        'IMEI
        '
        Me.IMEI.HeaderText = "IMEI"
        Me.IMEI.Name = "IMEI"
        Me.IMEI.Visible = False
        '
        'ComboBox1
        '
        Me.ComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(955, 6)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(243, 24)
        Me.ComboBox1.TabIndex = 15
        '
        'CusData
        '
        Me.CusData.Controls.Add(Me.Label3)
        Me.CusData.Controls.Add(Me.cmbPhone)
        Me.CusData.Controls.Add(Me.CmbClint)
        Me.CusData.Controls.Add(Me.Label2)
        Me.CusData.ForeColor = System.Drawing.Color.White
        Me.CusData.Location = New System.Drawing.Point(18, 6)
        Me.CusData.Name = "CusData"
        Me.CusData.Size = New System.Drawing.Size(437, 52)
        Me.CusData.TabIndex = 0
        Me.CusData.TabStop = False
        Me.CusData.Text = "بيانات الجهاز"
        '
        'cmbPhone
        '
        Me.cmbPhone.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbPhone.FormattingEnabled = True
        Me.cmbPhone.Location = New System.Drawing.Point(300, 20)
        Me.cmbPhone.Name = "cmbPhone"
        Me.cmbPhone.Size = New System.Drawing.Size(121, 24)
        Me.cmbPhone.TabIndex = 2
        '
        'CmbClint
        '
        Me.CmbClint.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbClint.FormattingEnabled = True
        Me.CmbClint.Location = New System.Drawing.Point(91, 20)
        Me.CmbClint.Name = "CmbClint"
        Me.CmbClint.Size = New System.Drawing.Size(121, 24)
        Me.CmbClint.TabIndex = 1
        '
        'FinalStep
        '
        Me.FinalStep.Controls.Add(Me.ChkPrint)
        Me.FinalStep.Controls.Add(Me.Label17)
        Me.FinalStep.Controls.Add(Me.PrintCount)
        Me.FinalStep.Controls.Add(Me.BtnSave)
        Me.FinalStep.Controls.Add(Me.Label6)
        Me.FinalStep.Controls.Add(Me.TxtNote)
        Me.FinalStep.Enabled = False
        Me.FinalStep.ForeColor = System.Drawing.Color.White
        Me.FinalStep.Location = New System.Drawing.Point(18, 282)
        Me.FinalStep.Name = "FinalStep"
        Me.FinalStep.Size = New System.Drawing.Size(437, 170)
        Me.FinalStep.TabIndex = 16
        Me.FinalStep.TabStop = False
        Me.FinalStep.Text = "ملاحظات"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(240, 118)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(67, 17)
        Me.Label17.TabIndex = 6
        Me.Label17.Text = "عدد النسخ : "
        '
        'PrintCount
        '
        Me.PrintCount.Location = New System.Drawing.Point(309, 116)
        Me.PrintCount.Name = "PrintCount"
        Me.PrintCount.Size = New System.Drawing.Size(77, 23)
        Me.PrintCount.TabIndex = 19
        Me.PrintCount.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'BtnSave
        '
        Me.BtnSave.Animated = True
        Me.BtnSave.BackColor = System.Drawing.Color.Transparent
        Me.BtnSave.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.BtnSave.BorderRadius = 10
        Me.BtnSave.BorderThickness = 1
        Me.BtnSave.CheckedState.Parent = Me.BtnSave
        Me.BtnSave.CustomImages.Parent = Me.BtnSave
        Me.BtnSave.FillColor = System.Drawing.Color.White
        Me.BtnSave.FillColor2 = System.Drawing.Color.White
        Me.BtnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.BtnSave.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.BtnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.BtnSave.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.BtnSave.HoverState.ForeColor = System.Drawing.Color.White
        Me.BtnSave.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px1
        Me.BtnSave.HoverState.Parent = Me.BtnSave
        Me.BtnSave.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px
        Me.BtnSave.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.BtnSave.ImageSize = New System.Drawing.Size(30, 30)
        Me.BtnSave.Location = New System.Drawing.Point(91, 116)
        Me.BtnSave.Name = "BtnSave"
        Me.BtnSave.ShadowDecoration.Parent = Me.BtnSave
        Me.BtnSave.Size = New System.Drawing.Size(113, 40)
        Me.BtnSave.TabIndex = 20
        Me.BtnSave.Text = "حفظ [F4]"
        Me.BtnSave.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(27, 22)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(62, 17)
        Me.Label6.TabIndex = 358
        Me.Label6.Text = "ملاحظات : "
        '
        'TxtNote
        '
        Me.TxtNote.Location = New System.Drawing.Point(91, 19)
        Me.TxtNote.Multiline = True
        Me.TxtNote.Name = "TxtNote"
        Me.TxtNote.Size = New System.Drawing.Size(337, 95)
        Me.TxtNote.TabIndex = 17
        '
        'qty
        '
        Me.qty.AutoSize = True
        Me.qty.Location = New System.Drawing.Point(645, 532)
        Me.qty.Name = "qty"
        Me.qty.Size = New System.Drawing.Size(51, 17)
        Me.qty.TabIndex = 28
        Me.qty.Text = "Label4"
        Me.qty.Visible = False
        '
        'TextBox5
        '
        Me.TextBox5.Location = New System.Drawing.Point(665, 532)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(10, 23)
        Me.TextBox5.TabIndex = 30
        Me.TextBox5.Visible = False
        '
        'TextBox4
        '
        Me.TextBox4.Location = New System.Drawing.Point(665, 535)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(10, 23)
        Me.TextBox4.TabIndex = 29
        '
        'IssuseData
        '
        Me.IssuseData.Controls.Add(Me.txtPrice)
        Me.IssuseData.Controls.Add(Me.txtRiskPer)
        Me.IssuseData.Controls.Add(Me.cmbTime)
        Me.IssuseData.Controls.Add(Me.Label15)
        Me.IssuseData.Controls.Add(Me.Label14)
        Me.IssuseData.Controls.Add(Me.Label13)
        Me.IssuseData.Controls.Add(Me.TxtPin)
        Me.IssuseData.Controls.Add(Me.CbRisk)
        Me.IssuseData.Controls.Add(Me.CmbIssuse)
        Me.IssuseData.Controls.Add(Me.Label10)
        Me.IssuseData.Controls.Add(Me.CmbRebairType)
        Me.IssuseData.Controls.Add(Me.Label7)
        Me.IssuseData.Controls.Add(Me.Label5)
        Me.IssuseData.Controls.Add(Me.Label4)
        Me.IssuseData.Enabled = False
        Me.IssuseData.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.IssuseData.Location = New System.Drawing.Point(18, 150)
        Me.IssuseData.Name = "IssuseData"
        Me.IssuseData.Size = New System.Drawing.Size(437, 130)
        Me.IssuseData.TabIndex = 8
        Me.IssuseData.TabStop = False
        Me.IssuseData.Text = "تفاصيل العطل"
        '
        'txtPrice
        '
        Me.txtPrice.Enabled = False
        Me.txtPrice.Location = New System.Drawing.Point(300, 78)
        Me.txtPrice.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(121, 23)
        Me.txtPrice.TabIndex = 41
        '
        'txtRiskPer
        '
        Me.txtRiskPer.Enabled = False
        Me.txtRiskPer.Location = New System.Drawing.Point(92, 72)
        Me.txtRiskPer.Name = "txtRiskPer"
        Me.txtRiskPer.Size = New System.Drawing.Size(120, 23)
        Me.txtRiskPer.TabIndex = 13
        '
        'cmbTime
        '
        Me.cmbTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbTime.FormattingEnabled = True
        Me.cmbTime.Location = New System.Drawing.Point(91, 99)
        Me.cmbTime.Name = "cmbTime"
        Me.cmbTime.Size = New System.Drawing.Size(121, 24)
        Me.cmbTime.TabIndex = 14
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(22, 105)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(70, 17)
        Me.Label15.TabIndex = 39
        Me.Label15.Text = "مدة الصيانة : "
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(18, 78)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(75, 17)
        Me.Label14.TabIndex = 37
        Me.Label14.Text = "نسبة الريسك : "
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(209, 78)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(81, 17)
        Me.Label13.TabIndex = 35
        Me.Label13.Text = "التكلفة المبدئية : "
        '
        'TxtPin
        '
        Me.TxtPin.Location = New System.Drawing.Point(300, 47)
        Me.TxtPin.Name = "TxtPin"
        Me.TxtPin.Size = New System.Drawing.Size(121, 23)
        Me.TxtPin.TabIndex = 12
        '
        'CbRisk
        '
        Me.CbRisk.AutoSize = True
        Me.CbRisk.ForeColor = System.Drawing.Color.White
        Me.CbRisk.Location = New System.Drawing.Point(110, 49)
        Me.CbRisk.Name = "CbRisk"
        Me.CbRisk.Size = New System.Drawing.Size(40, 21)
        Me.CbRisk.TabIndex = 11
        Me.CbRisk.Text = "نعم"
        Me.CbRisk.UseVisualStyleBackColor = True
        '
        'CmbIssuse
        '
        Me.CmbIssuse.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbIssuse.Enabled = False
        Me.CmbIssuse.FormattingEnabled = True
        Me.CmbIssuse.Location = New System.Drawing.Point(300, 19)
        Me.CmbIssuse.Name = "CmbIssuse"
        Me.CmbIssuse.Size = New System.Drawing.Size(121, 24)
        Me.CmbIssuse.TabIndex = 10
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(254, 50)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 17)
        Me.Label10.TabIndex = 33
        Me.Label10.Text = "الرمز : "
        '
        'CmbRebairType
        '
        Me.CmbRebairType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbRebairType.FormattingEnabled = True
        Me.CmbRebairType.Location = New System.Drawing.Point(91, 22)
        Me.CmbRebairType.Name = "CmbRebairType"
        Me.CmbRebairType.Size = New System.Drawing.Size(121, 24)
        Me.CmbRebairType.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(6, 53)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(90, 17)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "استلام ع القاطع : "
        '
        'DeviceData
        '
        Me.DeviceData.Controls.Add(Me.Label11)
        Me.DeviceData.Controls.Add(Me.CmbImei)
        Me.DeviceData.Controls.Add(Me.CmbState)
        Me.DeviceData.Controls.Add(Me.CmbBrand)
        Me.DeviceData.Controls.Add(Me.Label12)
        Me.DeviceData.Controls.Add(Me.Label8)
        Me.DeviceData.Controls.Add(Me.Label9)
        Me.DeviceData.Controls.Add(Me.CmbModel)
        Me.DeviceData.Enabled = False
        Me.DeviceData.ForeColor = System.Drawing.Color.White
        Me.DeviceData.Location = New System.Drawing.Point(18, 64)
        Me.DeviceData.Name = "DeviceData"
        Me.DeviceData.Size = New System.Drawing.Size(437, 80)
        Me.DeviceData.TabIndex = 3
        Me.DeviceData.TabStop = False
        Me.DeviceData.Text = "نوع الجهاز"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(14, 49)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(57, 17)
        Me.Label11.TabIndex = 34
        Me.Label11.Text = " السيريال: "
        '
        'CmbImei
        '
        Me.CmbImei.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbImei.FormattingEnabled = True
        Me.CmbImei.Location = New System.Drawing.Point(91, 49)
        Me.CmbImei.Name = "CmbImei"
        Me.CmbImei.Size = New System.Drawing.Size(121, 24)
        Me.CmbImei.TabIndex = 6
        '
        'CmbState
        '
        Me.CmbState.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbState.FormattingEnabled = True
        Me.CmbState.Location = New System.Drawing.Point(300, 55)
        Me.CmbState.Name = "CmbState"
        Me.CmbState.Size = New System.Drawing.Size(121, 24)
        Me.CmbState.TabIndex = 7
        '
        'CmbBrand
        '
        Me.CmbBrand.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbBrand.FormattingEnabled = True
        Me.CmbBrand.Location = New System.Drawing.Point(91, 22)
        Me.CmbBrand.Name = "CmbBrand"
        Me.CmbBrand.Size = New System.Drawing.Size(121, 24)
        Me.CmbBrand.TabIndex = 4
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(222, 57)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(72, 17)
        Me.Label12.TabIndex = 35
        Me.Label12.Text = "حالة الجهاز : "
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(9, 22)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(74, 17)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "نوع الموبايل : "
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(239, 27)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 17)
        Me.Label9.TabIndex = 32
        Me.Label9.Text = "الموديل : "
        '
        'CmbModel
        '
        Me.CmbModel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.CmbModel.Enabled = False
        Me.CmbModel.FormattingEnabled = True
        Me.CmbModel.Location = New System.Drawing.Point(300, 24)
        Me.CmbModel.Name = "CmbModel"
        Me.CmbModel.Size = New System.Drawing.Size(121, 24)
        Me.CmbModel.TabIndex = 5
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(1206, 5)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 373
        '
        'ChkPrint
        '
        Me.ChkPrint.AutoSize = True
        Me.ChkPrint.BackColor = System.Drawing.Color.Transparent
        Me.ChkPrint.Checked = True
        Me.ChkPrint.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.CheckedState.BorderRadius = 0
        Me.ChkPrint.CheckedState.BorderThickness = 0
        Me.ChkPrint.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkPrint.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ChkPrint.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.ChkPrint.Location = New System.Drawing.Point(309, 147)
        Me.ChkPrint.Name = "ChkPrint"
        Me.ChkPrint.Size = New System.Drawing.Size(100, 23)
        Me.ChkPrint.TabIndex = 359
        Me.ChkPrint.Text = "طباعة فاتورة"
        Me.ChkPrint.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ChkPrint.UncheckedState.BorderRadius = 0
        Me.ChkPrint.UncheckedState.BorderThickness = 0
        Me.ChkPrint.UncheckedState.FillColor = System.Drawing.Color.White
        Me.ChkPrint.UseVisualStyleBackColor = False
        '
        'frmRepairWizard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1243, 695)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmRepairWizard"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "استلام الصيانة"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel13.ResumeLayout(False)
        Me.Panel13.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.TextBox11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTADiscountPer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CusData.ResumeLayout(False)
        Me.CusData.PerformLayout()
        Me.FinalStep.ResumeLayout(False)
        Me.FinalStep.PerformLayout()
        CType(Me.PrintCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.IssuseData.ResumeLayout(False)
        Me.IssuseData.PerformLayout()
        CType(Me.txtPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRiskPer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DeviceData.ResumeLayout(False)
        Me.DeviceData.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents qty As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtNote As TextBox
    Friend WithEvents TxtPin As TextBox
    Friend WithEvents CbRisk As CheckBox
    Friend WithEvents CmbIssuse As ComboBox
    Friend WithEvents CmbRebairType As ComboBox
    Friend WithEvents CmbModel As ComboBox
    Friend WithEvents CmbBrand As ComboBox
    Friend WithEvents cmbPhone As ComboBox
    Friend WithEvents CmbClint As ComboBox
    Friend WithEvents CmbImei As ComboBox
    Friend WithEvents CmbState As ComboBox
    Friend WithEvents CusData As GroupBox
    Friend WithEvents FinalStep As GroupBox
    Friend WithEvents IssuseData As GroupBox
    Friend WithEvents DeviceData As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents cmbTime As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtPrice As NumericUpDown
    Friend WithEvents txtRiskPer As NumericUpDown
    Friend WithEvents DataGridView3 As DataGridView
    Friend WithEvents Label16 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents flpItemsTA As FlowLayoutPanel
    Friend WithEvents Panel13 As MetroSet_UI.Controls.MetroSetPanel
    Friend WithEvents txtNotes As RichTextBox
    Friend WithEvents txtCustID As TextBox
    Friend WithEvents btnUpdateFinalBill As Button
    Friend WithEvents txtTransID As TextBox
    Friend WithEvents K1 As TextBox
    Friend WithEvents txtTempQty As TextBox
    Friend WithEvents txtBillID2 As TextBox
    Friend WithEvents txtTempDiscountPer As TextBox
    Friend WithEvents txtBillID1 As TextBox
    Friend WithEvents K4 As TextBox
    Friend WithEvents btnSettle2 As Button
    Friend WithEvents K3 As TextBox
    Friend WithEvents txtTicketID As TextBox
    Friend WithEvents K2 As TextBox
    Friend WithEvents txtCategory_Food As TextBox
    Friend WithEvents txtSCPer As TextBox
    Friend WithEvents btnSettle1 As Button
    Friend WithEvents txtSCAmount As TextBox
    Friend WithEvents txtQty_Food As TextBox
    Friend WithEvents txtBillID3 As TextBox
    Friend WithEvents lblMemberID As System.Windows.Forms.Label
    Friend WithEvents txtExchangeRate As TextBox
    Friend WithEvents txtCashDrawer As TextBox
    Friend WithEvents txtDeliveryPersonID As TextBox
    Friend WithEvents CBox As ComboBox
    Friend WithEvents txtBillID As TextBox
    Friend WithEvents lblSet As System.Windows.Forms.Label
    Friend WithEvents txtFoodName As TextBox
    Friend WithEvents txtSubTotal_Food As TextBox
    Friend WithEvents txtTotalAmt_Food As TextBox
    Friend WithEvents txtDiscountAmount_Food As TextBox
    Friend WithEvents btnSettle As Button
    Friend WithEvents txtServiceTaxPer_Food As TextBox
    Friend WithEvents txtVATAmt_Food As TextBox
    Friend WithEvents txtRate_Food As TextBox
    Friend WithEvents txtVATPer_Food As TextBox
    Friend WithEvents txtServiceTaxAmount_Food As TextBox
    Friend WithEvents txtAmt_Food As TextBox
    Friend WithEvents txtDiscountPer_Food As TextBox
    Friend WithEvents Label57 As System.Windows.Forms.Label
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents TextBox13 As TextBox
    Friend WithEvents price As Label
    Friend WithEvents Label58 As System.Windows.Forms.Label
    Friend WithEvents Label59 As System.Windows.Forms.Label
    Friend WithEvents lblCurrencyValTA As System.Windows.Forms.Label
    Friend WithEvents lblBalance1 As System.Windows.Forms.Label
    Friend WithEvents MetroSetLabel1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label55 As System.Windows.Forms.Label
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents MetroSetLabel2 As System.Windows.Forms.Label
    Friend WithEvents Button16 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtpromo As TextBox
    Friend WithEvents Label75 As System.Windows.Forms.Label
    Friend WithEvents embid As System.Windows.Forms.Label
    Friend WithEvents Label61 As System.Windows.Forms.Label
    Friend WithEvents Label63 As System.Windows.Forms.Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents txtSubTotal1 As TextBox
    Friend WithEvents txtGrandTotal1 As TextBox
    Friend WithEvents Button6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtTADiscountReason As TextBox
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents txtChange1 As TextBox
    Friend WithEvents txtCash1 As TextBox
    Friend WithEvents MetroSetLabel3 As System.Windows.Forms.Label
    Friend WithEvents MetroSetLabel4 As System.Windows.Forms.Label
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents flpTA As FlowLayoutPanel
    Friend WithEvents state As Label
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents txtParcelCharges As TextBox
    Friend WithEvents OldQty As Label
    Friend WithEvents btnCancel1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnPlus1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnMinus1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button12 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnNewBill2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button15 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnChangeQty1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents TextBox11 As NumericUpDown
    Friend WithEvents txtTADiscountPer As NumericUpDown
    Friend WithEvents BtnSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtProductCode As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As DataGridViewTextBoxColumn
    Friend WithEvents Column21 As DataGridViewTextBoxColumn
    Friend WithEvents Column22 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As DataGridViewTextBoxColumn
    Friend WithEvents Column14 As DataGridViewTextBoxColumn
    Friend WithEvents Column16 As DataGridViewTextBoxColumn
    Friend WithEvents cost As DataGridViewTextBoxColumn
    Friend WithEvents Column33 As DataGridViewTextBoxColumn
    Friend WithEvents avlqty As DataGridViewTextBoxColumn
    Friend WithEvents Column42 As DataGridViewTextBoxColumn
    Friend WithEvents IMEI As DataGridViewTextBoxColumn
    Friend WithEvents Label17 As Label
    Friend WithEvents PrintCount As NumericUpDown
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents ChkPrint As Guna.UI2.WinForms.Guna2CheckBox
End Class
