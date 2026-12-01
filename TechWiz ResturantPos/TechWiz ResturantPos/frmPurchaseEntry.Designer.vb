Imports System.ComponentModel

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPurchaseEntry
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlCalc = New System.Windows.Forms.Panel()
        Me.txtHSTAmt = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtHSTPer = New System.Windows.Forms.TextBox()
        Me.txtDisc = New System.Windows.Forms.TextBox()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.txtDiscPer = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtPreviousDue = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtBalance = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtRoundOff = New System.Windows.Forms.TextBox()
        Me.txtTotalPaid = New System.Windows.Forms.TextBox()
        Me.txtGrandTotal = New System.Windows.Forms.TextBox()
        Me.txtOtherCharges = New System.Windows.Forms.TextBox()
        Me.txtFreightCharges = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtSubTotal = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.btnGetData = New System.Windows.Forms.Button()
        Me.gbPartyInfo = New System.Windows.Forms.GroupBox()
        Me.btnSelection = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtSupplierID = New System.Windows.Forms.TextBox()
        Me.lblBalance = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtContactNo = New System.Windows.Forms.TextBox()
        Me.txtSupplierName = New System.Windows.Forms.TextBox()
        Me.txtCity = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.RichTextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.dtpExpiryDate = New System.Windows.Forms.DateTimePicker()
        Me.label = New System.Windows.Forms.Label()
        Me.chkHasExpiryDate = New System.Windows.Forms.CheckBox()
        Me.cmbWarehouse = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.cmbProductName = New System.Windows.Forms.ComboBox()
        Me.txtTotalAmount = New System.Windows.Forms.TextBox()
        Me.txtPricePerQty = New System.Windows.Forms.TextBox()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmbPurchaseType = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtInvoiceNo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtProductID = New System.Windows.Forms.TextBox()
        Me.lblUserType = New System.Windows.Forms.Label()
        Me.lblSet = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.txtSup_ID = New System.Windows.Forms.TextBox()
        Me.txtST_ID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1.SuspendLayout()
        Me.pnlCalc.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.gbPartyInfo.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.pnlCalc)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Controls.Add(Me.gbPartyInfo)
        Me.Panel1.Controls.Add(Me.txtRemarks)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.DataGridView1)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(8, 7)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(803, 647)
        Me.Panel1.TabIndex = 2
        '
        'pnlCalc
        '
        Me.pnlCalc.BackColor = System.Drawing.Color.Transparent
        Me.pnlCalc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCalc.Controls.Add(Me.txtHSTAmt)
        Me.pnlCalc.Controls.Add(Me.Label14)
        Me.pnlCalc.Controls.Add(Me.Label15)
        Me.pnlCalc.Controls.Add(Me.txtHSTPer)
        Me.pnlCalc.Controls.Add(Me.txtDisc)
        Me.pnlCalc.Controls.Add(Me.Label45)
        Me.pnlCalc.Controls.Add(Me.Label46)
        Me.pnlCalc.Controls.Add(Me.txtDiscPer)
        Me.pnlCalc.Controls.Add(Me.Label32)
        Me.pnlCalc.Controls.Add(Me.txtTotal)
        Me.pnlCalc.Controls.Add(Me.Label24)
        Me.pnlCalc.Controls.Add(Me.txtPreviousDue)
        Me.pnlCalc.Controls.Add(Me.Label20)
        Me.pnlCalc.Controls.Add(Me.txtBalance)
        Me.pnlCalc.Controls.Add(Me.Label19)
        Me.pnlCalc.Controls.Add(Me.Label18)
        Me.pnlCalc.Controls.Add(Me.Label17)
        Me.pnlCalc.Controls.Add(Me.Label16)
        Me.pnlCalc.Controls.Add(Me.txtRoundOff)
        Me.pnlCalc.Controls.Add(Me.txtTotalPaid)
        Me.pnlCalc.Controls.Add(Me.txtGrandTotal)
        Me.pnlCalc.Controls.Add(Me.txtOtherCharges)
        Me.pnlCalc.Controls.Add(Me.txtFreightCharges)
        Me.pnlCalc.Controls.Add(Me.Label21)
        Me.pnlCalc.Controls.Add(Me.txtSubTotal)
        Me.pnlCalc.Controls.Add(Me.Label31)
        Me.pnlCalc.Location = New System.Drawing.Point(594, 304)
        Me.pnlCalc.Name = "pnlCalc"
        Me.pnlCalc.Size = New System.Drawing.Size(202, 335)
        Me.pnlCalc.TabIndex = 315
        '
        'txtHSTAmt
        '
        Me.txtHSTAmt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHSTAmt.Location = New System.Drawing.Point(103, 90)
        Me.txtHSTAmt.Name = "txtHSTAmt"
        Me.txtHSTAmt.ReadOnly = True
        Me.txtHSTAmt.Size = New System.Drawing.Size(88, 20)
        Me.txtHSTAmt.TabIndex = 4
        Me.txtHSTAmt.Text = "0.00"
        Me.txtHSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(78, 92)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(20, 16)
        Me.Label14.TabIndex = 334
        Me.Label14.Text = "%"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(10, 74)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(35, 13)
        Me.Label15.TabIndex = 333
        Me.Label15.Text = "HST :"
        '
        'txtHSTPer
        '
        Me.txtHSTPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHSTPer.Location = New System.Drawing.Point(13, 90)
        Me.txtHSTPer.Name = "txtHSTPer"
        Me.txtHSTPer.Size = New System.Drawing.Size(62, 20)
        Me.txtHSTPer.TabIndex = 3
        Me.txtHSTPer.Text = "0.00"
        Me.txtHSTPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDisc
        '
        Me.txtDisc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDisc.Location = New System.Drawing.Point(103, 46)
        Me.txtDisc.Name = "txtDisc"
        Me.txtDisc.ReadOnly = True
        Me.txtDisc.Size = New System.Drawing.Size(88, 20)
        Me.txtDisc.TabIndex = 2
        Me.txtDisc.Text = "0.00"
        Me.txtDisc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(78, 48)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(20, 16)
        Me.Label45.TabIndex = 330
        Me.Label45.Text = "%"
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label46.Location = New System.Drawing.Point(10, 30)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(43, 13)
        Me.Label46.TabIndex = 329
        Me.Label46.Text = "الخصم : "
        '
        'txtDiscPer
        '
        Me.txtDiscPer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscPer.Location = New System.Drawing.Point(13, 46)
        Me.txtDiscPer.Name = "txtDiscPer"
        Me.txtDiscPer.Size = New System.Drawing.Size(62, 20)
        Me.txtDiscPer.TabIndex = 0
        Me.txtDiscPer.Text = "0.00"
        Me.txtDiscPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.Location = New System.Drawing.Point(10, 200)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(52, 13)
        Me.Label32.TabIndex = 112
        Me.Label32.Text = "المجموع : "
        '
        'txtTotal
        '
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(103, 200)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(88, 20)
        Me.txtTotal.TabIndex = 8
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(-1, 174)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(96, 13)
        Me.Label24.TabIndex = 104
        Me.Label24.Text = "الاستحقاق السابق : "
        '
        'txtPreviousDue
        '
        Me.txtPreviousDue.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPreviousDue.Location = New System.Drawing.Point(103, 174)
        Me.txtPreviousDue.Name = "txtPreviousDue"
        Me.txtPreviousDue.ReadOnly = True
        Me.txtPreviousDue.Size = New System.Drawing.Size(88, 20)
        Me.txtPreviousDue.TabIndex = 7
        Me.txtPreviousDue.Text = "0.00"
        Me.txtPreviousDue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(10, 305)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(45, 13)
        Me.Label20.TabIndex = 98
        Me.Label20.Text = "الرصيد : "
        '
        'txtBalance
        '
        Me.txtBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBalance.Location = New System.Drawing.Point(103, 305)
        Me.txtBalance.Name = "txtBalance"
        Me.txtBalance.ReadOnly = True
        Me.txtBalance.Size = New System.Drawing.Size(88, 20)
        Me.txtBalance.TabIndex = 12
        Me.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(10, 279)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(83, 13)
        Me.Label19.TabIndex = 96
        Me.Label19.Text = "اجمالى المدفوع :"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(10, 149)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(66, 13)
        Me.Label18.TabIndex = 95
        Me.Label18.Text = "رسوم اخري :"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(10, 227)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(56, 13)
        Me.Label17.TabIndex = 94
        Me.Label17.Text = "اخر دفعة : "
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(10, 253)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(67, 13)
        Me.Label16.TabIndex = 93
        Me.Label16.Text = "المبلغ الكلى :"
        '
        'txtRoundOff
        '
        Me.txtRoundOff.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRoundOff.Location = New System.Drawing.Point(103, 227)
        Me.txtRoundOff.Name = "txtRoundOff"
        Me.txtRoundOff.Size = New System.Drawing.Size(62, 20)
        Me.txtRoundOff.TabIndex = 9
        Me.txtRoundOff.Text = "0.00"
        Me.txtRoundOff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtTotalPaid
        '
        Me.txtTotalPaid.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalPaid.Location = New System.Drawing.Point(103, 279)
        Me.txtTotalPaid.Name = "txtTotalPaid"
        Me.txtTotalPaid.Size = New System.Drawing.Size(88, 20)
        Me.txtTotalPaid.TabIndex = 11
        Me.txtTotalPaid.Text = "0.00"
        Me.txtTotalPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtGrandTotal
        '
        Me.txtGrandTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGrandTotal.Location = New System.Drawing.Point(103, 253)
        Me.txtGrandTotal.Name = "txtGrandTotal"
        Me.txtGrandTotal.ReadOnly = True
        Me.txtGrandTotal.Size = New System.Drawing.Size(88, 20)
        Me.txtGrandTotal.TabIndex = 10
        Me.txtGrandTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtOtherCharges
        '
        Me.txtOtherCharges.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOtherCharges.Location = New System.Drawing.Point(103, 147)
        Me.txtOtherCharges.Name = "txtOtherCharges"
        Me.txtOtherCharges.Size = New System.Drawing.Size(88, 20)
        Me.txtOtherCharges.TabIndex = 6
        Me.txtOtherCharges.Text = "0.00"
        Me.txtOtherCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtFreightCharges
        '
        Me.txtFreightCharges.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFreightCharges.Location = New System.Drawing.Point(103, 121)
        Me.txtFreightCharges.Name = "txtFreightCharges"
        Me.txtFreightCharges.Size = New System.Drawing.Size(88, 20)
        Me.txtFreightCharges.TabIndex = 5
        Me.txtFreightCharges.Text = "0.00"
        Me.txtFreightCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(10, 123)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(63, 13)
        Me.Label21.TabIndex = 86
        Me.Label21.Text = "رسوم النقل :"
        '
        'txtSubTotal
        '
        Me.txtSubTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSubTotal.Location = New System.Drawing.Point(103, 9)
        Me.txtSubTotal.Name = "txtSubTotal"
        Me.txtSubTotal.ReadOnly = True
        Me.txtSubTotal.Size = New System.Drawing.Size(88, 20)
        Me.txtSubTotal.TabIndex = 0
        Me.txtSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(10, 9)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(90, 13)
        Me.Label31.TabIndex = 84
        Me.Label31.Text = "اجمالي المشتريات "
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnNew)
        Me.GroupBox3.Controls.Add(Me.btnGetData)
        Me.GroupBox3.Controls.Add(Me.btnSave)
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Location = New System.Drawing.Point(688, 50)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(108, 213)
        Me.GroupBox3.TabIndex = 314
        Me.GroupBox3.TabStop = False
        '
        'btnGetData
        '
        Me.btnGetData.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGetData.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData.Image = Global.ProFy_RPOS.My.Resources.Resources.btnGetData
        Me.btnGetData.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnGetData.Location = New System.Drawing.Point(10, 148)
        Me.btnGetData.Name = "btnGetData"
        Me.btnGetData.Size = New System.Drawing.Size(92, 57)
        Me.btnGetData.TabIndex = 5
        Me.btnGetData.Text = "عرض البيانات"
        Me.btnGetData.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnGetData.UseVisualStyleBackColor = True
        '
        'gbPartyInfo
        '
        Me.gbPartyInfo.Controls.Add(Me.btnSelection)
        Me.gbPartyInfo.Controls.Add(Me.Label10)
        Me.gbPartyInfo.Controls.Add(Me.txtSupplierID)
        Me.gbPartyInfo.Controls.Add(Me.lblBalance)
        Me.gbPartyInfo.Controls.Add(Me.Label11)
        Me.gbPartyInfo.Controls.Add(Me.txtContactNo)
        Me.gbPartyInfo.Controls.Add(Me.txtSupplierName)
        Me.gbPartyInfo.Controls.Add(Me.txtCity)
        Me.gbPartyInfo.Controls.Add(Me.txtAddress)
        Me.gbPartyInfo.Controls.Add(Me.Label26)
        Me.gbPartyInfo.Controls.Add(Me.Label29)
        Me.gbPartyInfo.Controls.Add(Me.Label30)
        Me.gbPartyInfo.Controls.Add(Me.Label36)
        Me.gbPartyInfo.Location = New System.Drawing.Point(259, 50)
        Me.gbPartyInfo.Name = "gbPartyInfo"
        Me.gbPartyInfo.Size = New System.Drawing.Size(423, 196)
        Me.gbPartyInfo.TabIndex = 1
        Me.gbPartyInfo.TabStop = False
        Me.gbPartyInfo.Text = "بيانات المورد"
        '
        'btnSelection
        '
        Me.btnSelection.Location = New System.Drawing.Point(199, 25)
        Me.btnSelection.Name = "btnSelection"
        Me.btnSelection.Size = New System.Drawing.Size(29, 21)
        Me.btnSelection.TabIndex = 6
        Me.btnSelection.Text = "..."
        Me.btnSelection.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(11, 53)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(63, 13)
        Me.Label10.TabIndex = 36
        Me.Label10.Text = "اسم المورد : "
        '
        'txtSupplierID
        '
        Me.txtSupplierID.BackColor = System.Drawing.SystemColors.Control
        Me.txtSupplierID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplierID.Location = New System.Drawing.Point(95, 25)
        Me.txtSupplierID.Name = "txtSupplierID"
        Me.txtSupplierID.ReadOnly = True
        Me.txtSupplierID.Size = New System.Drawing.Size(98, 21)
        Me.txtSupplierID.TabIndex = 0
        '
        'lblBalance
        '
        Me.lblBalance.AutoSize = True
        Me.lblBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalance.ForeColor = System.Drawing.Color.Maroon
        Me.lblBalance.Location = New System.Drawing.Point(91, 166)
        Me.lblBalance.Name = "lblBalance"
        Me.lblBalance.Size = New System.Drawing.Size(44, 20)
        Me.lblBalance.TabIndex = 5
        Me.lblBalance.Text = "0.00"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(10, 166)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(68, 20)
        Me.Label11.TabIndex = 34
        Me.Label11.Text = "الرصيد : "
        '
        'txtContactNo
        '
        Me.txtContactNo.BackColor = System.Drawing.SystemColors.Control
        Me.txtContactNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContactNo.Location = New System.Drawing.Point(95, 133)
        Me.txtContactNo.Name = "txtContactNo"
        Me.txtContactNo.ReadOnly = True
        Me.txtContactNo.Size = New System.Drawing.Size(315, 21)
        Me.txtContactNo.TabIndex = 4
        '
        'txtSupplierName
        '
        Me.txtSupplierName.BackColor = System.Drawing.SystemColors.Control
        Me.txtSupplierName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSupplierName.Location = New System.Drawing.Point(95, 52)
        Me.txtSupplierName.Name = "txtSupplierName"
        Me.txtSupplierName.ReadOnly = True
        Me.txtSupplierName.Size = New System.Drawing.Size(315, 21)
        Me.txtSupplierName.TabIndex = 1
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.SystemColors.Control
        Me.txtCity.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCity.Location = New System.Drawing.Point(95, 106)
        Me.txtCity.Name = "txtCity"
        Me.txtCity.ReadOnly = True
        Me.txtCity.Size = New System.Drawing.Size(315, 21)
        Me.txtCity.TabIndex = 3
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.SystemColors.Control
        Me.txtAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(95, 79)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ReadOnly = True
        Me.txtAddress.Size = New System.Drawing.Size(315, 21)
        Me.txtAddress.TabIndex = 2
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(11, 133)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(64, 13)
        Me.Label26.TabIndex = 29
        Me.Label26.Text = "رقم الهاتف : "
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(11, 106)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(45, 13)
        Me.Label29.TabIndex = 27
        Me.Label29.Text = "المدينة : "
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(11, 77)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(48, 13)
        Me.Label30.TabIndex = 26
        Me.Label30.Text = "العنوان : "
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(11, 25)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(64, 13)
        Me.Label36.TabIndex = 23
        Me.Label36.Text = "كود المورد : "
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(9, 183)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(242, 63)
        Me.txtRemarks.TabIndex = 310
        Me.txtRemarks.Text = ""
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(8, 164)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(54, 13)
        Me.Label12.TabIndex = 309
        Me.Label12.Text = "ملاحظات : "
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FloralWhite
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.CadetBlue
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.LightSteelBlue
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridView1.ColumnHeadersHeight = 24
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column3, Me.Column2, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8})
        Me.DataGridView1.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle14
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.GridColor = System.Drawing.Color.White
        Me.DataGridView1.Location = New System.Drawing.Point(9, 443)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.CadetBlue
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.DarkSlateGray
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle15
        Me.DataGridView1.RowHeadersWidth = 25
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.DarkSlateGray
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle16
        Me.DataGridView1.RowTemplate.Height = 18
        Me.DataGridView1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(579, 197)
        Me.DataGridView1.TabIndex = 5
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblUnit)
        Me.GroupBox2.Controls.Add(Me.dtpExpiryDate)
        Me.GroupBox2.Controls.Add(Me.label)
        Me.GroupBox2.Controls.Add(Me.chkHasExpiryDate)
        Me.GroupBox2.Controls.Add(Me.cmbWarehouse)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.btnRemove)
        Me.GroupBox2.Controls.Add(Me.btnAdd)
        Me.GroupBox2.Controls.Add(Me.cmbProductName)
        Me.GroupBox2.Controls.Add(Me.txtTotalAmount)
        Me.GroupBox2.Controls.Add(Me.txtPricePerQty)
        Me.GroupBox2.Controls.Add(Me.txtQty)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Location = New System.Drawing.Point(11, 252)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(511, 185)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "بيانات المنتج"
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.Location = New System.Drawing.Point(187, 93)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(26, 13)
        Me.lblUnit.TabIndex = 322
        Me.lblUnit.Text = "Unit"
        Me.lblUnit.Visible = False
        '
        'dtpExpiryDate
        '
        Me.dtpExpiryDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpExpiryDate.Enabled = False
        Me.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExpiryDate.Location = New System.Drawing.Point(271, 143)
        Me.dtpExpiryDate.Name = "dtpExpiryDate"
        Me.dtpExpiryDate.Size = New System.Drawing.Size(117, 20)
        Me.dtpExpiryDate.TabIndex = 6
        '
        'label
        '
        Me.label.AutoSize = True
        Me.label.ForeColor = System.Drawing.Color.Black
        Me.label.Location = New System.Drawing.Point(195, 146)
        Me.label.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label.Name = "label"
        Me.label.Size = New System.Drawing.Size(77, 13)
        Me.label.TabIndex = 321
        Me.label.Text = "تاريخ الانتهاء : "
        '
        'chkHasExpiryDate
        '
        Me.chkHasExpiryDate.AutoSize = True
        Me.chkHasExpiryDate.Location = New System.Drawing.Point(271, 120)
        Me.chkHasExpiryDate.Name = "chkHasExpiryDate"
        Me.chkHasExpiryDate.Size = New System.Drawing.Size(148, 17)
        Me.chkHasExpiryDate.TabIndex = 5
        Me.chkHasExpiryDate.Text = "تفعيل تاريخ انتهاء صلاحية "
        Me.chkHasExpiryDate.UseVisualStyleBackColor = True
        '
        'cmbWarehouse
        '
        Me.cmbWarehouse.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbWarehouse.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbWarehouse.FormattingEnabled = True
        Me.cmbWarehouse.Location = New System.Drawing.Point(111, 61)
        Me.cmbWarehouse.Name = "cmbWarehouse"
        Me.cmbWarehouse.Size = New System.Drawing.Size(164, 21)
        Me.cmbWarehouse.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(24, 61)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(46, 13)
        Me.Label7.TabIndex = 317
        Me.Label7.Text = "المخزن : "
        '
        'btnRemove
        '
        Me.btnRemove.Enabled = False
        Me.btnRemove.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRemove.Location = New System.Drawing.Point(409, 74)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(90, 34)
        Me.btnRemove.TabIndex = 7
        Me.btnRemove.Text = "&حذف "
        Me.btnRemove.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRemove.UseVisualStyleBackColor = True
        '
        'cmbProductName
        '
        Me.cmbProductName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbProductName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbProductName.FormattingEnabled = True
        Me.cmbProductName.Location = New System.Drawing.Point(111, 34)
        Me.cmbProductName.Name = "cmbProductName"
        Me.cmbProductName.Size = New System.Drawing.Size(277, 21)
        Me.cmbProductName.TabIndex = 0
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.BackColor = System.Drawing.SystemColors.Control
        Me.txtTotalAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalAmount.Location = New System.Drawing.Point(111, 144)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.ReadOnly = True
        Me.txtTotalAmount.Size = New System.Drawing.Size(70, 21)
        Me.txtTotalAmount.TabIndex = 4
        Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtPricePerQty
        '
        Me.txtPricePerQty.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtPricePerQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPricePerQty.Location = New System.Drawing.Point(111, 115)
        Me.txtPricePerQty.Name = "txtPricePerQty"
        Me.txtPricePerQty.Size = New System.Drawing.Size(70, 21)
        Me.txtPricePerQty.TabIndex = 3
        Me.txtPricePerQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtQty
        '
        Me.txtQty.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtQty.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(111, 88)
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New System.Drawing.Size(70, 21)
        Me.txtQty.TabIndex = 2
        Me.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(24, 144)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(70, 13)
        Me.Label9.TabIndex = 29
        Me.Label9.Text = "المبلغ الكلي : "
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(20, 120)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "السعر للوحدة :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 88)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 13)
        Me.Label4.TabIndex = 27
        Me.Label4.Text = "الكمية :"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(24, 34)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(60, 13)
        Me.Label8.TabIndex = 22
        Me.Label8.Text = "اسم المنتج :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmbPurchaseType)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.dtpDate)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtInvoiceNo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 50)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(242, 112)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "بيانات الفاتورة"
        '
        'cmbPurchaseType
        '
        Me.cmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPurchaseType.FormattingEnabled = True
        Me.cmbPurchaseType.Items.AddRange(New Object() {"Cash", "Credit"})
        Me.cmbPurchaseType.Location = New System.Drawing.Point(109, 76)
        Me.cmbPurchaseType.Name = "cmbPurchaseType"
        Me.cmbPurchaseType.Size = New System.Drawing.Size(124, 21)
        Me.cmbPurchaseType.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(11, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(69, 13)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "طريقة الدفع : "
        '
        'dtpDate
        '
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(109, 52)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(124, 20)
        Me.dtpDate.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(11, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "رقم الفاتورة : "
        '
        'txtInvoiceNo
        '
        Me.txtInvoiceNo.BackColor = System.Drawing.SystemColors.Control
        Me.txtInvoiceNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInvoiceNo.Location = New System.Drawing.Point(109, 26)
        Me.txtInvoiceNo.Name = "txtInvoiceNo"
        Me.txtInvoiceNo.ReadOnly = True
        Me.txtInvoiceNo.Size = New System.Drawing.Size(124, 21)
        Me.txtInvoiceNo.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "تاريخ الفاتورة : "
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.DarkSlateGray
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.txtProductID)
        Me.Panel2.Controls.Add(Me.lblUserType)
        Me.Panel2.Controls.Add(Me.lblSet)
        Me.Panel2.Controls.Add(Me.lblUser)
        Me.Panel2.Controls.Add(Me.txtSup_ID)
        Me.Panel2.Controls.Add(Me.txtST_ID)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(9, 7)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(705, 37)
        Me.Panel2.TabIndex = 0
        '
        'txtProductID
        '
        Me.txtProductID.Location = New System.Drawing.Point(101, 6)
        Me.txtProductID.Name = "txtProductID"
        Me.txtProductID.Size = New System.Drawing.Size(35, 20)
        Me.txtProductID.TabIndex = 37
        Me.txtProductID.Visible = False
        '
        'lblUserType
        '
        Me.lblUserType.AutoSize = True
        Me.lblUserType.Location = New System.Drawing.Point(142, 16)
        Me.lblUserType.Name = "lblUserType"
        Me.lblUserType.Size = New System.Drawing.Size(56, 13)
        Me.lblUserType.TabIndex = 312
        Me.lblUserType.Text = "User Type"
        Me.lblUserType.Visible = False
        '
        'lblSet
        '
        Me.lblSet.AutoSize = True
        Me.lblSet.Location = New System.Drawing.Point(187, 30)
        Me.lblSet.Name = "lblSet"
        Me.lblSet.Size = New System.Drawing.Size(23, 13)
        Me.lblSet.TabIndex = 311
        Me.lblSet.Text = "Set"
        Me.lblSet.Visible = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(142, 29)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(29, 13)
        Me.lblUser.TabIndex = 6
        Me.lblUser.Text = "User"
        Me.lblUser.Visible = False
        '
        'txtSup_ID
        '
        Me.txtSup_ID.Location = New System.Drawing.Point(60, 6)
        Me.txtSup_ID.Name = "txtSup_ID"
        Me.txtSup_ID.Size = New System.Drawing.Size(35, 20)
        Me.txtSup_ID.TabIndex = 2
        Me.txtSup_ID.Visible = False
        '
        'txtST_ID
        '
        Me.txtST_ID.Location = New System.Drawing.Point(14, 6)
        Me.txtST_ID.Name = "txtST_ID"
        Me.txtST_ID.Size = New System.Drawing.Size(35, 20)
        Me.txtST_ID.TabIndex = 1
        Me.txtST_ID.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(290, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(126, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ادخال المشتريات"
        '
        'btnNew
        '
        Me.btnNew.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.Image = Global.ProFy_RPOS.My.Resources.Resources.btnNew
        Me.btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNew.Location = New System.Drawing.Point(8, 14)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(92, 40)
        Me.btnNew.TabIndex = 1
        Me.btnNew.Text = "جديد"
        Me.btnNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.ProFy_RPOS.My.Resources.Resources.btnSave
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(9, 58)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(92, 40)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "حفظ "
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.Enabled = False
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.ProFy_RPOS.My.Resources.Resources.btnDelete
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(10, 104)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(92, 40)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.ProFy_RPOS.My.Resources.Resources.Close_32x32
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnClose.Location = New System.Drawing.Point(720, 6)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(76, 38)
        Me.btnClose.TabIndex = 313
        Me.btnClose.Text = "اغلاق "
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Image = Global.ProFy_RPOS.My.Resources.Resources.btnNew
        Me.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAdd.Location = New System.Drawing.Point(409, 34)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(67, 34)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "&اضافة"
        Me.btnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'Column1
        '
        Me.Column1.HeaderText = "PID"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Visible = False
        '
        'Column3
        '
        Me.Column3.HeaderText = "اسم المنتج "
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 150
        '
        'Column2
        '
        Me.Column2.HeaderText = "المخزن "
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column4
        '
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle11
        Me.Column4.HeaderText = "الكمية"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 70
        '
        'Column5
        '
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column5.DefaultCellStyle = DataGridViewCellStyle12
        Me.Column5.HeaderText = "السعرة بالنسبة للوحدة "
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column6.DefaultCellStyle = DataGridViewCellStyle13
        Me.Column6.HeaderText = "المبلغ الكلى "
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column7
        '
        Me.Column7.HeaderText = "حالة تاريخ الانتهاء "
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column8
        '
        Me.Column8.HeaderText = "تاريخ الانتهاء"
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        '
        'frmPurchaseEntry
        '
        Me.BackColor = System.Drawing.Color.DarkSlateGray
        Me.ClientSize = New System.Drawing.Size(817, 660)
        Me.Controls.Add(Me.Panel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPurchaseEntry"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlCalc.ResumeLayout(False)
        Me.pnlCalc.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.gbPartyInfo.ResumeLayout(False)
        Me.gbPartyInfo.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel

    ' Token: 0x17000D2E RID: 3374
    ' (get) Token: 0x06002495 RID: 9365 RVA: 0x00196886 File Offset: 0x00194A86
    ' (set) Token: 0x06002496 RID: 9366 RVA: 0x00196890 File Offset: 0x00194A90
    Friend WithEvents Label3 As System.Windows.Forms.Label

    ' Token: 0x17000D2F RID: 3375
    ' (get) Token: 0x06002497 RID: 9367 RVA: 0x00196899 File Offset: 0x00194A99
    ' (set) Token: 0x06002498 RID: 9368 RVA: 0x001968A3 File Offset: 0x00194AA3
    Friend WithEvents txtInvoiceNo As System.Windows.Forms.TextBox

    ' Token: 0x17000D30 RID: 3376
    ' (get) Token: 0x06002499 RID: 9369 RVA: 0x001968AC File Offset: 0x00194AAC
    ' (set) Token: 0x0600249A RID: 9370 RVA: 0x001968B6 File Offset: 0x00194AB6
    Friend WithEvents Panel2 As System.Windows.Forms.Panel

    ' Token: 0x17000D31 RID: 3377
    ' (get) Token: 0x0600249B RID: 9371 RVA: 0x001968BF File Offset: 0x00194ABF
    ' (set) Token: 0x0600249C RID: 9372 RVA: 0x001968C9 File Offset: 0x00194AC9
    Friend WithEvents Label1 As System.Windows.Forms.Label

    ' Token: 0x17000D32 RID: 3378
    ' (get) Token: 0x0600249D RID: 9373 RVA: 0x001968D2 File Offset: 0x00194AD2
    ' (set) Token: 0x0600249E RID: 9374 RVA: 0x001968DC File Offset: 0x00194ADC
    Friend WithEvents Label2 As System.Windows.Forms.Label

    ' Token: 0x17000D33 RID: 3379
    ' (get) Token: 0x0600249F RID: 9375 RVA: 0x001968E5 File Offset: 0x00194AE5
    ' (set) Token: 0x060024A0 RID: 9376 RVA: 0x001968F0 File Offset: 0x00194AF0
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x17000D35 RID: 3381
    ' (get) Token: 0x060024A3 RID: 9379 RVA: 0x00196961 File Offset: 0x00194B61
    ' (set) Token: 0x060024A4 RID: 9380 RVA: 0x0019696B File Offset: 0x00194B6B
    Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox

    ' Token: 0x17000D36 RID: 3382
    ' (get) Token: 0x060024A5 RID: 9381 RVA: 0x00196974 File Offset: 0x00194B74
    ' (set) Token: 0x060024A6 RID: 9382 RVA: 0x00196980 File Offset: 0x00194B80
    Friend WithEvents txtPricePerQty As System.Windows.Forms.TextBox
    Friend WithEvents txtQty As System.Windows.Forms.TextBox
    ' (get) Token: 0x060024A9 RID: 9385 RVA: 0x00196A46 File Offset: 0x00194C46
    ' (set) Token: 0x060024AA RID: 9386 RVA: 0x00196A50 File Offset: 0x00194C50
    Friend WithEvents Label9 As System.Windows.Forms.Label

    ' Token: 0x17000D39 RID: 3385
    ' (get) Token: 0x060024AB RID: 9387 RVA: 0x00196A59 File Offset: 0x00194C59
    ' (set) Token: 0x060024AC RID: 9388 RVA: 0x00196A63 File Offset: 0x00194C63
    Friend WithEvents Label6 As System.Windows.Forms.Label

    ' Token: 0x17000D3A RID: 3386
    ' (get) Token: 0x060024AD RID: 9389 RVA: 0x00196A6C File Offset: 0x00194C6C
    ' (set) Token: 0x060024AE RID: 9390 RVA: 0x00196A76 File Offset: 0x00194C76
    Friend WithEvents Label4 As System.Windows.Forms.Label

    ' Token: 0x17000D3B RID: 3387
    ' (get) Token: 0x060024AF RID: 9391 RVA: 0x00196A7F File Offset: 0x00194C7F
    ' (set) Token: 0x060024B0 RID: 9392 RVA: 0x00196A89 File Offset: 0x00194C89
    Friend WithEvents Label8 As System.Windows.Forms.Label

    ' Token: 0x17000D3C RID: 3388
    ' (get) Token: 0x060024B1 RID: 9393 RVA: 0x00196A92 File Offset: 0x00194C92
    ' (set) Token: 0x060024B2 RID: 9394 RVA: 0x00196A9C File Offset: 0x00194C9C
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x17000D3D RID: 3389
    ' (get) Token: 0x060024B3 RID: 9395 RVA: 0x00196AA5 File Offset: 0x00194CA5
    ' (set) Token: 0x060024B4 RID: 9396 RVA: 0x00196AAF File Offset: 0x00194CAF
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker

    ' Token: 0x17000D3E RID: 3390
    ' (get) Token: 0x060024B5 RID: 9397 RVA: 0x00196AB8 File Offset: 0x00194CB8
    ' (set) Token: 0x060024B6 RID: 9398 RVA: 0x00196AC2 File Offset: 0x00194CC2
    Friend WithEvents txtRemarks As System.Windows.Forms.RichTextBox

    ' Token: 0x17000D3F RID: 3391
    ' (get) Token: 0x060024B7 RID: 9399 RVA: 0x00196ACB File Offset: 0x00194CCB
    ' (set) Token: 0x060024B8 RID: 9400 RVA: 0x00196AD5 File Offset: 0x00194CD5
    Friend WithEvents Label12 As System.Windows.Forms.Label

    ' Token: 0x17000D40 RID: 3392
    ' (get) Token: 0x060024B9 RID: 9401 RVA: 0x00196ADE File Offset: 0x00194CDE
    ' (set) Token: 0x060024BA RID: 9402 RVA: 0x00196AE8 File Offset: 0x00194CE8
    Friend WithEvents txtSup_ID As System.Windows.Forms.TextBox

    ' Token: 0x17000D41 RID: 3393
    ' (get) Token: 0x060024BB RID: 9403 RVA: 0x00196AF1 File Offset: 0x00194CF1
    ' (set) Token: 0x060024BC RID: 9404 RVA: 0x00196AFB File Offset: 0x00194CFB
    Friend WithEvents txtST_ID As System.Windows.Forms.TextBox

    ' Token: 0x17000D42 RID: 3394
    ' (get) Token: 0x060024BD RID: 9405 RVA: 0x00196B04 File Offset: 0x00194D04
    ' (set) Token: 0x060024BE RID: 9406 RVA: 0x00196B0E File Offset: 0x00194D0E
    Friend WithEvents lblUser As System.Windows.Forms.Label

    ' Token: 0x17000D43 RID: 3395
    ' (get) Token: 0x060024BF RID: 9407 RVA: 0x00196B17 File Offset: 0x00194D17
    ' (set) Token: 0x060024C0 RID: 9408 RVA: 0x00196B21 File Offset: 0x00194D21
    Friend WithEvents lblSet As System.Windows.Forms.Label

    ' Token: 0x17000D44 RID: 3396
    ' (get) Token: 0x060024C1 RID: 9409 RVA: 0x00196B2A File Offset: 0x00194D2A
    ' (set) Token: 0x060024C2 RID: 9410 RVA: 0x00196B34 File Offset: 0x00194D34
    Friend WithEvents lblUserType As System.Windows.Forms.Label

    ' Token: 0x17000D45 RID: 3397
    ' (get) Token: 0x060024C3 RID: 9411 RVA: 0x00196B3D File Offset: 0x00194D3D
    ' (set) Token: 0x060024C4 RID: 9412 RVA: 0x00196B47 File Offset: 0x00194D47
    Friend WithEvents gbPartyInfo As System.Windows.Forms.GroupBox

    ' Token: 0x17000D46 RID: 3398
    ' (get) Token: 0x060024C5 RID: 9413 RVA: 0x00196B50 File Offset: 0x00194D50
    ' (set) Token: 0x060024C6 RID: 9414 RVA: 0x00196B5C File Offset: 0x00194D5C
    Friend WithEvents btnSelection As System.Windows.Forms.Button
    ' Token: 0x17000D47 RID: 3399
    ' (get) Token: 0x060024C7 RID: 9415 RVA: 0x00196B9F File Offset: 0x00194D9F
    ' (set) Token: 0x060024C8 RID: 9416 RVA: 0x00196BA9 File Offset: 0x00194DA9
    Friend WithEvents Label10 As System.Windows.Forms.Label

    ' Token: 0x17000D48 RID: 3400
    ' (get) Token: 0x060024C9 RID: 9417 RVA: 0x00196BB2 File Offset: 0x00194DB2
    ' (set) Token: 0x060024CA RID: 9418 RVA: 0x00196BBC File Offset: 0x00194DBC
    Friend WithEvents txtSupplierID As System.Windows.Forms.TextBox

    ' Token: 0x17000D49 RID: 3401
    ' (get) Token: 0x060024CB RID: 9419 RVA: 0x00196BC5 File Offset: 0x00194DC5
    ' (set) Token: 0x060024CC RID: 9420 RVA: 0x00196BCF File Offset: 0x00194DCF
    Friend WithEvents lblBalance As System.Windows.Forms.Label

    ' Token: 0x17000D4A RID: 3402
    ' (get) Token: 0x060024CD RID: 9421 RVA: 0x00196BD8 File Offset: 0x00194DD8
    ' (set) Token: 0x060024CE RID: 9422 RVA: 0x00196BE2 File Offset: 0x00194DE2
    Friend WithEvents Label11 As System.Windows.Forms.Label

    ' Token: 0x17000D4B RID: 3403
    ' (get) Token: 0x060024CF RID: 9423 RVA: 0x00196BEB File Offset: 0x00194DEB
    ' (set) Token: 0x060024D0 RID: 9424 RVA: 0x00196BF5 File Offset: 0x00194DF5
    Friend WithEvents txtContactNo As System.Windows.Forms.TextBox

    ' Token: 0x17000D4C RID: 3404
    ' (get) Token: 0x060024D1 RID: 9425 RVA: 0x00196BFE File Offset: 0x00194DFE
    ' (set) Token: 0x060024D2 RID: 9426 RVA: 0x00196C08 File Offset: 0x00194E08
    Friend WithEvents txtSupplierName As System.Windows.Forms.TextBox

    ' Token: 0x17000D4D RID: 3405
    ' (get) Token: 0x060024D3 RID: 9427 RVA: 0x00196C11 File Offset: 0x00194E11
    ' (set) Token: 0x060024D4 RID: 9428 RVA: 0x00196C1B File Offset: 0x00194E1B
    Friend WithEvents txtCity As System.Windows.Forms.TextBox

    ' Token: 0x17000D4E RID: 3406
    ' (get) Token: 0x060024D5 RID: 9429 RVA: 0x00196C24 File Offset: 0x00194E24
    ' (set) Token: 0x060024D6 RID: 9430 RVA: 0x00196C2E File Offset: 0x00194E2E
    Friend WithEvents txtAddress As System.Windows.Forms.TextBox

    ' Token: 0x17000D4F RID: 3407
    ' (get) Token: 0x060024D7 RID: 9431 RVA: 0x00196C37 File Offset: 0x00194E37
    ' (set) Token: 0x060024D8 RID: 9432 RVA: 0x00196C41 File Offset: 0x00194E41
    Friend WithEvents Label26 As System.Windows.Forms.Label

    ' Token: 0x17000D50 RID: 3408
    ' (get) Token: 0x060024D9 RID: 9433 RVA: 0x00196C4A File Offset: 0x00194E4A
    ' (set) Token: 0x060024DA RID: 9434 RVA: 0x00196C54 File Offset: 0x00194E54
    Friend WithEvents Label29 As System.Windows.Forms.Label

    ' Token: 0x17000D51 RID: 3409
    ' (get) Token: 0x060024DB RID: 9435 RVA: 0x00196C5D File Offset: 0x00194E5D
    ' (set) Token: 0x060024DC RID: 9436 RVA: 0x00196C67 File Offset: 0x00194E67
    Friend WithEvents Label30 As System.Windows.Forms.Label

    ' Token: 0x17000D52 RID: 3410
    ' (get) Token: 0x060024DD RID: 9437 RVA: 0x00196C70 File Offset: 0x00194E70
    ' (set) Token: 0x060024DE RID: 9438 RVA: 0x00196C7A File Offset: 0x00194E7A
    Friend WithEvents Label36 As System.Windows.Forms.Label

    ' Token: 0x17000D53 RID: 3411
    ' (get) Token: 0x060024DF RID: 9439 RVA: 0x00196C83 File Offset: 0x00194E83
    ' (set) Token: 0x060024E0 RID: 9440 RVA: 0x00196C90 File Offset: 0x00194E90
    Friend WithEvents cmbPurchaseType As System.Windows.Forms.ComboBox

    ' Token: 0x17000D54 RID: 3412
    ' (get) Token: 0x060024E1 RID: 9441 RVA: 0x00196CD3 File Offset: 0x00194ED3
    ' (set) Token: 0x060024E2 RID: 9442 RVA: 0x00196CDD File Offset: 0x00194EDD
    Friend WithEvents Label5 As System.Windows.Forms.Label

    ' Token: 0x17000D55 RID: 3413
    ' (get) Token: 0x060024E3 RID: 9443 RVA: 0x00196CE6 File Offset: 0x00194EE6
    ' (set) Token: 0x060024E4 RID: 9444 RVA: 0x00196CF0 File Offset: 0x00194EF0
    Friend WithEvents btnClose As System.Windows.Forms.Button
    ' (get) Token: 0x060024E5 RID: 9445 RVA: 0x00196D33 File Offset: 0x00194F33
    ' (set) Token: 0x060024E6 RID: 9446 RVA: 0x00196D3D File Offset: 0x00194F3D
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox

    ' Token: 0x17000D57 RID: 3415
    ' (get) Token: 0x060024E7 RID: 9447 RVA: 0x00196D46 File Offset: 0x00194F46
    ' (set) Token: 0x060024E8 RID: 9448 RVA: 0x00196D50 File Offset: 0x00194F50
    Friend WithEvents btnNew As System.Windows.Forms.Button
    ' (get) Token: 0x060024E9 RID: 9449 RVA: 0x00196D93 File Offset: 0x00194F93
    ' (set) Token: 0x060024EA RID: 9450 RVA: 0x00196DA0 File Offset: 0x00194FA0
    Friend WithEvents btnGetData As System.Windows.Forms.Button
    ' Token: 0x17000D59 RID: 3417
    ' (get) Token: 0x060024EB RID: 9451 RVA: 0x00196DE3 File Offset: 0x00194FE3
    ' (set) Token: 0x060024EC RID: 9452 RVA: 0x00196DF0 File Offset: 0x00194FF0
    Friend WithEvents btnSave As System.Windows.Forms.Button
    ' Token: 0x17000D5A RID: 3418
    ' (get) Token: 0x060024ED RID: 9453 RVA: 0x00196E33 File Offset: 0x00195033
    ' (set) Token: 0x060024EE RID: 9454 RVA: 0x00196E40 File Offset: 0x00195040
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    ' Token: 0x17000D5B RID: 3419
    ' (get) Token: 0x060024EF RID: 9455 RVA: 0x00196E83 File Offset: 0x00195083
    ' (set) Token: 0x060024F0 RID: 9456 RVA: 0x00196E90 File Offset: 0x00195090
    Friend WithEvents cmbProductName As System.Windows.Forms.ComboBox
    ' Token: 0x17000D5C RID: 3420
    ' (get) Token: 0x060024F1 RID: 9457 RVA: 0x00196EEE File Offset: 0x001950EE
    ' (set) Token: 0x060024F2 RID: 9458 RVA: 0x00196EF8 File Offset: 0x001950F8
    Friend WithEvents txtProductID As System.Windows.Forms.TextBox

    ' Token: 0x17000D5D RID: 3421
    ' (get) Token: 0x060024F3 RID: 9459 RVA: 0x00196F01 File Offset: 0x00195101
    ' (set) Token: 0x060024F4 RID: 9460 RVA: 0x00196F0C File Offset: 0x0019510C
    Friend WithEvents btnRemove As System.Windows.Forms.Button
    ' Token: 0x17000D5E RID: 3422
    ' (get) Token: 0x060024F5 RID: 9461 RVA: 0x00196F4F File Offset: 0x0019514F
    ' (set) Token: 0x060024F6 RID: 9462 RVA: 0x00196F5C File Offset: 0x0019515C
    Friend WithEvents btnAdd As System.Windows.Forms.Button

    ' Token: 0x17000D5F RID: 3423
    ' (get) Token: 0x060024F7 RID: 9463 RVA: 0x00196F9F File Offset: 0x0019519F
    ' (set) Token: 0x060024F8 RID: 9464 RVA: 0x00196FA9 File Offset: 0x001951A9
    Friend WithEvents cmbWarehouse As System.Windows.Forms.ComboBox

    ' Token: 0x17000D60 RID: 3424
    ' (get) Token: 0x060024F9 RID: 9465 RVA: 0x00196FB2 File Offset: 0x001951B2
    ' (set) Token: 0x060024FA RID: 9466 RVA: 0x00196FBC File Offset: 0x001951BC
    Friend WithEvents Label7 As System.Windows.Forms.Label

    ' Token: 0x17000D61 RID: 3425
    ' (get) Token: 0x060024FB RID: 9467 RVA: 0x00196FC5 File Offset: 0x001951C5
    ' (set) Token: 0x060024FC RID: 9468 RVA: 0x00196FCF File Offset: 0x001951CF
    Friend WithEvents dtpExpiryDate As System.Windows.Forms.DateTimePicker

    ' Token: 0x17000D62 RID: 3426
    ' (get) Token: 0x060024FD RID: 9469 RVA: 0x00196FD8 File Offset: 0x001951D8
    ' (set) Token: 0x060024FE RID: 9470 RVA: 0x00196FE4 File Offset: 0x001951E4
    Friend WithEvents chkHasExpiryDate As System.Windows.Forms.CheckBox

    ' Token: 0x17000D63 RID: 3427
    ' (get) Token: 0x060024FF RID: 9471 RVA: 0x00197027 File Offset: 0x00195227
    ' (set) Token: 0x06002500 RID: 9472 RVA: 0x00197031 File Offset: 0x00195231
    Friend WithEvents lblUnit As System.Windows.Forms.Label

    ' Token: 0x17000D64 RID: 3428
    ' (get) Token: 0x06002501 RID: 9473 RVA: 0x0019703A File Offset: 0x0019523A
    ' (set) Token: 0x06002502 RID: 9474 RVA: 0x00197044 File Offset: 0x00195244

    ' Token: 0x17000D65 RID: 3429
    ' (get) Token: 0x06002503 RID: 9475 RVA: 0x0019704D File Offset: 0x0019524D
    ' (set) Token: 0x06002504 RID: 9476 RVA: 0x00197057 File Offset: 0x00195257

    ' Token: 0x17000D66 RID: 3430
    ' (get) Token: 0x06002505 RID: 9477 RVA: 0x00197060 File Offset: 0x00195260
    ' (set) Token: 0x06002506 RID: 9478 RVA: 0x0019706A File Offset: 0x0019526A

    ' Token: 0x17000D67 RID: 3431
    ' (get) Token: 0x06002507 RID: 9479 RVA: 0x00197073 File Offset: 0x00195273
    ' (set) Token: 0x06002508 RID: 9480 RVA: 0x0019707D File Offset: 0x0019527D

    ' Token: 0x17000D68 RID: 3432
    ' (get) Token: 0x06002509 RID: 9481 RVA: 0x00197086 File Offset: 0x00195286
    ' (set) Token: 0x0600250A RID: 9482 RVA: 0x00197090 File Offset: 0x00195290

    ' Token: 0x17000D69 RID: 3433
    ' (get) Token: 0x0600250B RID: 9483 RVA: 0x00197099 File Offset: 0x00195299
    ' (set) Token: 0x0600250C RID: 9484 RVA: 0x001970A3 File Offset: 0x001952A3

    ' Token: 0x17000D6A RID: 3434
    ' (get) Token: 0x0600250D RID: 9485 RVA: 0x001970AC File Offset: 0x001952AC
    ' (set) Token: 0x0600250E RID: 9486 RVA: 0x001970B6 File Offset: 0x001952B6

    ' Token: 0x17000D6B RID: 3435
    ' (get) Token: 0x0600250F RID: 9487 RVA: 0x001970BF File Offset: 0x001952BF
    ' (set) Token: 0x06002510 RID: 9488 RVA: 0x001970C9 File Offset: 0x001952C9

    ' Token: 0x17000D6C RID: 3436
    ' (get) Token: 0x06002511 RID: 9489 RVA: 0x001970D2 File Offset: 0x001952D2
    ' (set) Token: 0x06002512 RID: 9490 RVA: 0x001970DC File Offset: 0x001952DC
    Friend WithEvents pnlCalc As System.Windows.Forms.Panel

    ' Token: 0x17000D6D RID: 3437
    ' (get) Token: 0x06002513 RID: 9491 RVA: 0x001970E5 File Offset: 0x001952E5
    ' (set) Token: 0x06002514 RID: 9492 RVA: 0x001970EF File Offset: 0x001952EF
    Friend WithEvents txtHSTAmt As System.Windows.Forms.TextBox

    ' Token: 0x17000D6E RID: 3438
    ' (get) Token: 0x06002515 RID: 9493 RVA: 0x001970F8 File Offset: 0x001952F8
    ' (set) Token: 0x06002516 RID: 9494 RVA: 0x00197102 File Offset: 0x00195302
    Friend WithEvents Label14 As System.Windows.Forms.Label

    ' Token: 0x17000D6F RID: 3439
    ' (get) Token: 0x06002517 RID: 9495 RVA: 0x0019710B File Offset: 0x0019530B
    ' (set) Token: 0x06002518 RID: 9496 RVA: 0x00197115 File Offset: 0x00195315
    Friend WithEvents Label15 As System.Windows.Forms.Label

    ' Token: 0x17000D70 RID: 3440
    ' (get) Token: 0x06002519 RID: 9497 RVA: 0x0019711E File Offset: 0x0019531E
    ' (set) Token: 0x0600251A RID: 9498 RVA: 0x00197128 File Offset: 0x00195328
    Friend WithEvents txtHSTPer As System.Windows.Forms.TextBox
    ' Token: 0x17000D71 RID: 3441
    ' (get) Token: 0x0600251B RID: 9499 RVA: 0x0019716B File Offset: 0x0019536B
    ' (set) Token: 0x0600251C RID: 9500 RVA: 0x00197175 File Offset: 0x00195375
    Friend WithEvents txtDisc As System.Windows.Forms.TextBox

    ' Token: 0x17000D72 RID: 3442
    ' (get) Token: 0x0600251D RID: 9501 RVA: 0x0019717E File Offset: 0x0019537E
    ' (set) Token: 0x0600251E RID: 9502 RVA: 0x00197188 File Offset: 0x00195388
    Friend WithEvents Label45 As System.Windows.Forms.Label

    ' Token: 0x17000D73 RID: 3443
    ' (get) Token: 0x0600251F RID: 9503 RVA: 0x00197191 File Offset: 0x00195391
    ' (set) Token: 0x06002520 RID: 9504 RVA: 0x0019719B File Offset: 0x0019539B
    Friend WithEvents Label46 As System.Windows.Forms.Label

    ' Token: 0x17000D74 RID: 3444
    ' (get) Token: 0x06002521 RID: 9505 RVA: 0x001971A4 File Offset: 0x001953A4
    ' (set) Token: 0x06002522 RID: 9506 RVA: 0x001971B0 File Offset: 0x001953B0
    Friend WithEvents txtDiscPer As System.Windows.Forms.TextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label

    ' Token: 0x17000D76 RID: 3446
    ' (get) Token: 0x06002525 RID: 9509 RVA: 0x00197206 File Offset: 0x00195406
    ' (set) Token: 0x06002526 RID: 9510 RVA: 0x00197210 File Offset: 0x00195410
    Friend WithEvents txtTotal As System.Windows.Forms.TextBox

    ' Token: 0x17000D77 RID: 3447
    ' (get) Token: 0x06002527 RID: 9511 RVA: 0x00197219 File Offset: 0x00195419
    ' (set) Token: 0x06002528 RID: 9512 RVA: 0x00197223 File Offset: 0x00195423
    Friend WithEvents Label24 As System.Windows.Forms.Label

    ' Token: 0x17000D78 RID: 3448
    ' (get) Token: 0x06002529 RID: 9513 RVA: 0x0019722C File Offset: 0x0019542C
    ' (set) Token: 0x0600252A RID: 9514 RVA: 0x00197236 File Offset: 0x00195436
    Friend WithEvents txtPreviousDue As System.Windows.Forms.TextBox

    ' Token: 0x17000D79 RID: 3449
    ' (get) Token: 0x0600252B RID: 9515 RVA: 0x0019723F File Offset: 0x0019543F
    ' (set) Token: 0x0600252C RID: 9516 RVA: 0x00197249 File Offset: 0x00195449
    Friend WithEvents Label20 As System.Windows.Forms.Label

    ' Token: 0x17000D7A RID: 3450
    ' (get) Token: 0x0600252D RID: 9517 RVA: 0x00197252 File Offset: 0x00195452
    ' (set) Token: 0x0600252E RID: 9518 RVA: 0x0019725C File Offset: 0x0019545C
    Friend WithEvents txtBalance As System.Windows.Forms.TextBox

    ' Token: 0x17000D7B RID: 3451
    ' (get) Token: 0x0600252F RID: 9519 RVA: 0x00197265 File Offset: 0x00195465
    ' (set) Token: 0x06002530 RID: 9520 RVA: 0x0019726F File Offset: 0x0019546F
    Friend WithEvents Label19 As System.Windows.Forms.Label

    ' Token: 0x17000D7C RID: 3452
    ' (get) Token: 0x06002531 RID: 9521 RVA: 0x00197278 File Offset: 0x00195478
    ' (set) Token: 0x06002532 RID: 9522 RVA: 0x00197282 File Offset: 0x00195482
    Friend WithEvents Label18 As System.Windows.Forms.Label

    ' Token: 0x17000D7D RID: 3453
    ' (get) Token: 0x06002533 RID: 9523 RVA: 0x0019728B File Offset: 0x0019548B
    ' (set) Token: 0x06002534 RID: 9524 RVA: 0x00197295 File Offset: 0x00195495
    Friend WithEvents Label17 As System.Windows.Forms.Label

    ' Token: 0x17000D7E RID: 3454
    ' (get) Token: 0x06002535 RID: 9525 RVA: 0x0019729E File Offset: 0x0019549E
    ' (set) Token: 0x06002536 RID: 9526 RVA: 0x001972A8 File Offset: 0x001954A8
    Friend WithEvents Label16 As System.Windows.Forms.Label

    ' Token: 0x17000D7F RID: 3455
    ' (get) Token: 0x06002537 RID: 9527 RVA: 0x001972B1 File Offset: 0x001954B1
    ' (set) Token: 0x06002538 RID: 9528 RVA: 0x001972BC File Offset: 0x001954BC
    Friend WithEvents txtRoundOff As System.Windows.Forms.TextBox

    ' Token: 0x17000D80 RID: 3456
    ' (get) Token: 0x06002539 RID: 9529 RVA: 0x001972FF File Offset: 0x001954FF
    ' (set) Token: 0x0600253A RID: 9530 RVA: 0x0019730C File Offset: 0x0019550C
    Friend WithEvents txtTotalPaid As System.Windows.Forms.TextBox
    ' Token: 0x17000D81 RID: 3457
    ' (get) Token: 0x0600253B RID: 9531 RVA: 0x0019734F File Offset: 0x0019554F
    ' (set) Token: 0x0600253C RID: 9532 RVA: 0x00197359 File Offset: 0x00195559
    Friend WithEvents txtGrandTotal As System.Windows.Forms.TextBox

    ' Token: 0x17000D82 RID: 3458
    ' (get) Token: 0x0600253D RID: 9533 RVA: 0x00197362 File Offset: 0x00195562
    ' (set) Token: 0x0600253E RID: 9534 RVA: 0x0019736C File Offset: 0x0019556C
    Friend WithEvents txtOtherCharges As System.Windows.Forms.TextBox
    ' Token: 0x17000D83 RID: 3459
    ' (get) Token: 0x0600253F RID: 9535 RVA: 0x001973AF File Offset: 0x001955AF
    ' (set) Token: 0x06002540 RID: 9536 RVA: 0x001973BC File Offset: 0x001955BC
    Friend WithEvents txtFreightCharges As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label

    ' Token: 0x17000D85 RID: 3461
    ' (get) Token: 0x06002543 RID: 9539 RVA: 0x00197412 File Offset: 0x00195612
    ' (set) Token: 0x06002544 RID: 9540 RVA: 0x0019741C File Offset: 0x0019561C
    Friend WithEvents txtSubTotal As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents label As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
