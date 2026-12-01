Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAccountingReport
    Inherits MetroSetForm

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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountingReport))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.Button4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnStoreStockOUT = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnStoreStockIN = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.btnExpiredProducts = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnStockIN = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnLowStock = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnStockOut = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnCreditors = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMenuItems = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.btnGeneralDaybook = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDateTo = New System.Windows.Forms.DateTimePicker()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Button3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnStockTransfer = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnVouchers = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPurchase = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnTrialBalance = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGeneralLedger = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPurchaseDaybook = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbSupplierName = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnSupplierLedger = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DateTimePicker3 = New System.Windows.Forms.DateTimePicker()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtSupplierID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Panel1.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox6)
        Me.Panel1.Controls.Add(Me.GroupBox5)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(6, 86)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(811, 499)
        Me.Panel1.TabIndex = 2
        '
        'GroupBox6
        '
        Me.GroupBox6.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox6.Controls.Add(Me.Button4)
        Me.GroupBox6.Controls.Add(Me.Button1)
        Me.GroupBox6.Controls.Add(Me.btnStoreStockOUT)
        Me.GroupBox6.Controls.Add(Me.btnStoreStockIN)
        Me.GroupBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox6.ForeColor = System.Drawing.Color.White
        Me.GroupBox6.Location = New System.Drawing.Point(6, 391)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(703, 97)
        Me.GroupBox6.TabIndex = 115
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "المخزن"
        '
        'Button4
        '
        Me.Button4.Animated = True
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.BorderRadius = 10
        Me.Button4.BorderThickness = 1
        Me.Button4.CheckedState.Parent = Me.Button4
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.CustomImages.Parent = Me.Button4
        Me.Button4.FillColor = System.Drawing.Color.White
        Me.Button4.FillColor2 = System.Drawing.Color.White
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button4.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button4.HoverState.Image = CType(resources.GetObject("Button4.HoverState.Image"), System.Drawing.Image)
        Me.Button4.HoverState.Parent = Me.Button4
        Me.Button4.Image = CType(resources.GetObject("Button4.Image"), System.Drawing.Image)
        Me.Button4.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button4.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button4.Location = New System.Drawing.Point(59, 21)
        Me.Button4.Name = "Button4"
        Me.Button4.ShadowDecoration.Parent = Me.Button4
        Me.Button4.Size = New System.Drawing.Size(139, 50)
        Me.Button4.TabIndex = 115
        Me.Button4.Text = "رصيد الخامات"
        Me.Button4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button1
        '
        Me.Button1.Animated = True
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.CheckedState.Parent = Me.Button1
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.CustomImages.Parent = Me.Button1
        Me.Button1.FillColor = System.Drawing.Color.White
        Me.Button1.FillColor2 = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = CType(resources.GetObject("Button1.HoverState.Image"), System.Drawing.Image)
        Me.Button1.HoverState.Parent = Me.Button1
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(379, 21)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(148, 50)
        Me.Button1.TabIndex = 114
        Me.Button1.Text = "رصيد المخزن بالتكلفة"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnStoreStockOUT
        '
        Me.btnStoreStockOUT.Animated = True
        Me.btnStoreStockOUT.BackColor = System.Drawing.Color.Transparent
        Me.btnStoreStockOUT.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockOUT.BorderRadius = 10
        Me.btnStoreStockOUT.BorderThickness = 1
        Me.btnStoreStockOUT.CheckedState.Parent = Me.btnStoreStockOUT
        Me.btnStoreStockOUT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStoreStockOUT.CustomImages.Parent = Me.btnStoreStockOUT
        Me.btnStoreStockOUT.FillColor = System.Drawing.Color.White
        Me.btnStoreStockOUT.FillColor2 = System.Drawing.Color.White
        Me.btnStoreStockOUT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStoreStockOUT.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockOUT.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnStoreStockOUT.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockOUT.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockOUT.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnStoreStockOUT.HoverState.Image = CType(resources.GetObject("btnStoreStockOUT.HoverState.Image"), System.Drawing.Image)
        Me.btnStoreStockOUT.HoverState.Parent = Me.btnStoreStockOUT
        Me.btnStoreStockOUT.Image = CType(resources.GetObject("btnStoreStockOUT.Image"), System.Drawing.Image)
        Me.btnStoreStockOUT.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnStoreStockOUT.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnStoreStockOUT.Location = New System.Drawing.Point(552, 21)
        Me.btnStoreStockOUT.Name = "btnStoreStockOUT"
        Me.btnStoreStockOUT.ShadowDecoration.Parent = Me.btnStoreStockOUT
        Me.btnStoreStockOUT.Size = New System.Drawing.Size(139, 50)
        Me.btnStoreStockOUT.TabIndex = 113
        Me.btnStoreStockOUT.Text = "النواقص"
        Me.btnStoreStockOUT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnStoreStockIN
        '
        Me.btnStoreStockIN.Animated = True
        Me.btnStoreStockIN.BackColor = System.Drawing.Color.Transparent
        Me.btnStoreStockIN.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockIN.BorderRadius = 10
        Me.btnStoreStockIN.BorderThickness = 1
        Me.btnStoreStockIN.CheckedState.Parent = Me.btnStoreStockIN
        Me.btnStoreStockIN.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStoreStockIN.CustomImages.Parent = Me.btnStoreStockIN
        Me.btnStoreStockIN.FillColor = System.Drawing.Color.White
        Me.btnStoreStockIN.FillColor2 = System.Drawing.Color.White
        Me.btnStoreStockIN.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStoreStockIN.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockIN.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnStoreStockIN.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockIN.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStoreStockIN.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnStoreStockIN.HoverState.Image = CType(resources.GetObject("btnStoreStockIN.HoverState.Image"), System.Drawing.Image)
        Me.btnStoreStockIN.HoverState.Parent = Me.btnStoreStockIN
        Me.btnStoreStockIN.Image = CType(resources.GetObject("btnStoreStockIN.Image"), System.Drawing.Image)
        Me.btnStoreStockIN.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnStoreStockIN.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnStoreStockIN.Location = New System.Drawing.Point(213, 21)
        Me.btnStoreStockIN.Name = "btnStoreStockIN"
        Me.btnStoreStockIN.ShadowDecoration.Parent = Me.btnStoreStockIN
        Me.btnStoreStockIN.Size = New System.Drawing.Size(139, 50)
        Me.btnStoreStockIN.TabIndex = 112
        Me.btnStoreStockIN.Text = "رصيد المخزن"
        Me.btnStoreStockIN.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.btnExpiredProducts)
        Me.GroupBox5.Controls.Add(Me.btnStockIN)
        Me.GroupBox5.Controls.Add(Me.btnLowStock)
        Me.GroupBox5.Controls.Add(Me.btnStockOut)
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(655, 344)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(10, 10)
        Me.GroupBox5.TabIndex = 114
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "جرد المخازن"
        Me.GroupBox5.Visible = False
        '
        'btnExpiredProducts
        '
        Me.btnExpiredProducts.CheckedState.Parent = Me.btnExpiredProducts
        Me.btnExpiredProducts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExpiredProducts.CustomImages.Parent = Me.btnExpiredProducts
        Me.btnExpiredProducts.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExpiredProducts.ForeColor = System.Drawing.Color.White
        Me.btnExpiredProducts.HoverState.Parent = Me.btnExpiredProducts
        Me.btnExpiredProducts.Image = CType(resources.GetObject("btnExpiredProducts.Image"), System.Drawing.Image)
        Me.btnExpiredProducts.Location = New System.Drawing.Point(151, 87)
        Me.btnExpiredProducts.Name = "btnExpiredProducts"
        Me.btnExpiredProducts.ShadowDecoration.Parent = Me.btnExpiredProducts
        Me.btnExpiredProducts.Size = New System.Drawing.Size(139, 50)
        Me.btnExpiredProducts.TabIndex = 114
        Me.btnExpiredProducts.Text = "المنتجات منتهية الصلاحية"
        '
        'btnStockIN
        '
        Me.btnStockIN.CheckedState.Parent = Me.btnStockIN
        Me.btnStockIN.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStockIN.CustomImages.Parent = Me.btnStockIN
        Me.btnStockIN.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStockIN.ForeColor = System.Drawing.Color.White
        Me.btnStockIN.HoverState.Parent = Me.btnStockIN
        Me.btnStockIN.Image = CType(resources.GetObject("btnStockIN.Image"), System.Drawing.Image)
        Me.btnStockIN.Location = New System.Drawing.Point(6, 31)
        Me.btnStockIN.Name = "btnStockIN"
        Me.btnStockIN.ShadowDecoration.Parent = Me.btnStockIN
        Me.btnStockIN.Size = New System.Drawing.Size(139, 50)
        Me.btnStockIN.TabIndex = 111
        Me.btnStockIN.Text = "المخزون الوارد"
        '
        'btnLowStock
        '
        Me.btnLowStock.CheckedState.Parent = Me.btnLowStock
        Me.btnLowStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLowStock.CustomImages.Parent = Me.btnLowStock
        Me.btnLowStock.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLowStock.ForeColor = System.Drawing.Color.White
        Me.btnLowStock.HoverState.Parent = Me.btnLowStock
        Me.btnLowStock.Image = CType(resources.GetObject("btnLowStock.Image"), System.Drawing.Image)
        Me.btnLowStock.Location = New System.Drawing.Point(6, 87)
        Me.btnLowStock.Name = "btnLowStock"
        Me.btnLowStock.ShadowDecoration.Parent = Me.btnLowStock
        Me.btnLowStock.Size = New System.Drawing.Size(139, 50)
        Me.btnLowStock.TabIndex = 113
        Me.btnLowStock.Text = "نواقص المخزون"
        '
        'btnStockOut
        '
        Me.btnStockOut.CheckedState.Parent = Me.btnStockOut
        Me.btnStockOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStockOut.CustomImages.Parent = Me.btnStockOut
        Me.btnStockOut.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStockOut.ForeColor = System.Drawing.Color.White
        Me.btnStockOut.HoverState.Parent = Me.btnStockOut
        Me.btnStockOut.Image = CType(resources.GetObject("btnStockOut.Image"), System.Drawing.Image)
        Me.btnStockOut.Location = New System.Drawing.Point(151, 31)
        Me.btnStockOut.Name = "btnStockOut"
        Me.btnStockOut.ShadowDecoration.Parent = Me.btnStockOut
        Me.btnStockOut.Size = New System.Drawing.Size(139, 50)
        Me.btnStockOut.TabIndex = 112
        Me.btnStockOut.Text = "المخزون الخارج"
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.btnCreditors)
        Me.Panel3.Controls.Add(Me.btnMenuItems)
        Me.Panel3.Location = New System.Drawing.Point(345, 304)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(304, 83)
        Me.Panel3.TabIndex = 113
        '
        'btnCreditors
        '
        Me.btnCreditors.Animated = True
        Me.btnCreditors.BackColor = System.Drawing.Color.Transparent
        Me.btnCreditors.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditors.BorderRadius = 10
        Me.btnCreditors.BorderThickness = 1
        Me.btnCreditors.CheckedState.Parent = Me.btnCreditors
        Me.btnCreditors.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreditors.CustomImages.Parent = Me.btnCreditors
        Me.btnCreditors.FillColor = System.Drawing.Color.White
        Me.btnCreditors.FillColor2 = System.Drawing.Color.White
        Me.btnCreditors.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditors.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditors.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnCreditors.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditors.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnCreditors.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnCreditors.HoverState.Image = CType(resources.GetObject("btnCreditors.HoverState.Image"), System.Drawing.Image)
        Me.btnCreditors.HoverState.Parent = Me.btnCreditors
        Me.btnCreditors.Image = CType(resources.GetObject("btnCreditors.Image"), System.Drawing.Image)
        Me.btnCreditors.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCreditors.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnCreditors.Location = New System.Drawing.Point(154, 17)
        Me.btnCreditors.Name = "btnCreditors"
        Me.btnCreditors.ShadowDecoration.Parent = Me.btnCreditors
        Me.btnCreditors.Size = New System.Drawing.Size(139, 50)
        Me.btnCreditors.TabIndex = 110
        Me.btnCreditors.Text = "قائمة الديون"
        Me.btnCreditors.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnMenuItems
        '
        Me.btnMenuItems.Animated = True
        Me.btnMenuItems.BackColor = System.Drawing.Color.Transparent
        Me.btnMenuItems.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMenuItems.BorderRadius = 10
        Me.btnMenuItems.BorderThickness = 1
        Me.btnMenuItems.CheckedState.Parent = Me.btnMenuItems
        Me.btnMenuItems.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuItems.CustomImages.Parent = Me.btnMenuItems
        Me.btnMenuItems.FillColor = System.Drawing.Color.White
        Me.btnMenuItems.FillColor2 = System.Drawing.Color.White
        Me.btnMenuItems.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenuItems.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMenuItems.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnMenuItems.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMenuItems.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMenuItems.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnMenuItems.HoverState.Image = CType(resources.GetObject("btnMenuItems.HoverState.Image"), System.Drawing.Image)
        Me.btnMenuItems.HoverState.Parent = Me.btnMenuItems
        Me.btnMenuItems.Image = CType(resources.GetObject("btnMenuItems.Image"), System.Drawing.Image)
        Me.btnMenuItems.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnMenuItems.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnMenuItems.Location = New System.Drawing.Point(9, 17)
        Me.btnMenuItems.Name = "btnMenuItems"
        Me.btnMenuItems.ShadowDecoration.Parent = Me.btnMenuItems
        Me.btnMenuItems.Size = New System.Drawing.Size(139, 50)
        Me.btnMenuItems.TabIndex = 109
        Me.btnMenuItems.Text = "قائمة المنتجات"
        Me.btnMenuItems.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox4.Controls.Add(Me.btnGeneralDaybook)
        Me.GroupBox4.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.ForeColor = System.Drawing.Color.White
        Me.GroupBox4.Location = New System.Drawing.Point(7, 292)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(332, 95)
        Me.GroupBox4.TabIndex = 112
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "البحث بالتاريخ"
        '
        'btnGeneralDaybook
        '
        Me.btnGeneralDaybook.Animated = True
        Me.btnGeneralDaybook.BackColor = System.Drawing.Color.Transparent
        Me.btnGeneralDaybook.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralDaybook.BorderRadius = 10
        Me.btnGeneralDaybook.BorderThickness = 1
        Me.btnGeneralDaybook.CheckedState.Parent = Me.btnGeneralDaybook
        Me.btnGeneralDaybook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGeneralDaybook.CustomImages.Parent = Me.btnGeneralDaybook
        Me.btnGeneralDaybook.FillColor = System.Drawing.Color.White
        Me.btnGeneralDaybook.FillColor2 = System.Drawing.Color.White
        Me.btnGeneralDaybook.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGeneralDaybook.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralDaybook.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnGeneralDaybook.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralDaybook.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralDaybook.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnGeneralDaybook.HoverState.Image = CType(resources.GetObject("btnGeneralDaybook.HoverState.Image"), System.Drawing.Image)
        Me.btnGeneralDaybook.HoverState.Parent = Me.btnGeneralDaybook
        Me.btnGeneralDaybook.Image = CType(resources.GetObject("btnGeneralDaybook.Image"), System.Drawing.Image)
        Me.btnGeneralDaybook.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnGeneralDaybook.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnGeneralDaybook.Location = New System.Drawing.Point(185, 30)
        Me.btnGeneralDaybook.Name = "btnGeneralDaybook"
        Me.btnGeneralDaybook.ShadowDecoration.Parent = Me.btnGeneralDaybook
        Me.btnGeneralDaybook.Size = New System.Drawing.Size(139, 50)
        Me.btnGeneralDaybook.TabIndex = 108
        Me.btnGeneralDaybook.Text = "حركة الخزنة اليومية"
        Me.btnGeneralDaybook.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(27, 41)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(152, 29)
        Me.DateTimePicker1.TabIndex = 107
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.GroupBox1)
        Me.GroupBox3.Controls.Add(Me.Panel5)
        Me.GroupBox3.Location = New System.Drawing.Point(5, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(799, 157)
        Me.GroupBox3.TabIndex = 111
        Me.GroupBox3.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.dtpDateTo)
        Me.GroupBox1.Controls.Add(Me.dtpDateFrom)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(6, 19)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(228, 109)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "بحث بالتاريخ :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(15, 63)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(33, 20)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "الى :"
        '
        'dtpDateTo
        '
        Me.dtpDateTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateTo.Location = New System.Drawing.Point(54, 63)
        Me.dtpDateTo.Name = "dtpDateTo"
        Me.dtpDateTo.Size = New System.Drawing.Size(152, 29)
        Me.dtpDateTo.TabIndex = 107
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateFrom.Location = New System.Drawing.Point(54, 28)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(152, 29)
        Me.dtpDateFrom.TabIndex = 106
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(18, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(30, 20)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "من :"
        '
        'Panel5
        '
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.Button3)
        Me.Panel5.Controls.Add(Me.Button2)
        Me.Panel5.Controls.Add(Me.btnStockTransfer)
        Me.Panel5.Controls.Add(Me.btnVouchers)
        Me.Panel5.Controls.Add(Me.btnPurchase)
        Me.Panel5.Controls.Add(Me.btnTrialBalance)
        Me.Panel5.Controls.Add(Me.btnGeneralLedger)
        Me.Panel5.Controls.Add(Me.btnPurchaseDaybook)
        Me.Panel5.Location = New System.Drawing.Point(240, 19)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(553, 126)
        Me.Panel5.TabIndex = 42
        '
        'Button3
        '
        Me.Button3.Animated = True
        Me.Button3.BackColor = System.Drawing.Color.Transparent
        Me.Button3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.BorderRadius = 10
        Me.Button3.BorderThickness = 1
        Me.Button3.CheckedState.Parent = Me.Button3
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.CustomImages.Parent = Me.Button3
        Me.Button3.FillColor = System.Drawing.Color.White
        Me.Button3.FillColor2 = System.Drawing.Color.White
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button3.HoverState.Image = CType(resources.GetObject("Button3.HoverState.Image"), System.Drawing.Image)
        Me.Button3.HoverState.Parent = Me.Button3
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button3.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button3.Location = New System.Drawing.Point(420, 13)
        Me.Button3.Name = "Button3"
        Me.Button3.ShadowDecoration.Parent = Me.Button3
        Me.Button3.Size = New System.Drawing.Size(122, 50)
        Me.Button3.TabIndex = 15
        Me.Button3.Text = "تقرير حركة المخزن"
        Me.Button3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button2
        '
        Me.Button2.Animated = True
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.BorderRadius = 10
        Me.Button2.BorderThickness = 1
        Me.Button2.CheckedState.Parent = Me.Button2
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.CustomImages.Parent = Me.Button2
        Me.Button2.FillColor = System.Drawing.Color.White
        Me.Button2.FillColor2 = System.Drawing.Color.White
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button2.HoverState.Image = CType(resources.GetObject("Button2.HoverState.Image"), System.Drawing.Image)
        Me.Button2.HoverState.Parent = Me.Button2
        Me.Button2.Image = CType(resources.GetObject("Button2.Image"), System.Drawing.Image)
        Me.Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button2.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button2.Location = New System.Drawing.Point(420, 69)
        Me.Button2.Name = "Button2"
        Me.Button2.ShadowDecoration.Parent = Me.Button2
        Me.Button2.Size = New System.Drawing.Size(122, 50)
        Me.Button2.TabIndex = 14
        Me.Button2.Text = "الارباح"
        Me.Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnStockTransfer
        '
        Me.btnStockTransfer.Animated = True
        Me.btnStockTransfer.BackColor = System.Drawing.Color.Transparent
        Me.btnStockTransfer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStockTransfer.BorderRadius = 10
        Me.btnStockTransfer.BorderThickness = 1
        Me.btnStockTransfer.CheckedState.Parent = Me.btnStockTransfer
        Me.btnStockTransfer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStockTransfer.CustomImages.Parent = Me.btnStockTransfer
        Me.btnStockTransfer.FillColor = System.Drawing.Color.White
        Me.btnStockTransfer.FillColor2 = System.Drawing.Color.White
        Me.btnStockTransfer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStockTransfer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStockTransfer.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnStockTransfer.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStockTransfer.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStockTransfer.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnStockTransfer.HoverState.Image = CType(resources.GetObject("btnStockTransfer.HoverState.Image"), System.Drawing.Image)
        Me.btnStockTransfer.HoverState.Parent = Me.btnStockTransfer
        Me.btnStockTransfer.Image = CType(resources.GetObject("btnStockTransfer.Image"), System.Drawing.Image)
        Me.btnStockTransfer.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnStockTransfer.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnStockTransfer.Location = New System.Drawing.Point(152, 69)
        Me.btnStockTransfer.Name = "btnStockTransfer"
        Me.btnStockTransfer.ShadowDecoration.Parent = Me.btnStockTransfer
        Me.btnStockTransfer.Size = New System.Drawing.Size(124, 50)
        Me.btnStockTransfer.TabIndex = 12
        Me.btnStockTransfer.Text = "تحويل المخزن"
        Me.btnStockTransfer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnVouchers
        '
        Me.btnVouchers.Animated = True
        Me.btnVouchers.BackColor = System.Drawing.Color.Transparent
        Me.btnVouchers.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnVouchers.BorderRadius = 10
        Me.btnVouchers.BorderThickness = 1
        Me.btnVouchers.CheckedState.Parent = Me.btnVouchers
        Me.btnVouchers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVouchers.CustomImages.Parent = Me.btnVouchers
        Me.btnVouchers.FillColor = System.Drawing.Color.White
        Me.btnVouchers.FillColor2 = System.Drawing.Color.White
        Me.btnVouchers.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVouchers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnVouchers.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnVouchers.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnVouchers.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnVouchers.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnVouchers.HoverState.Image = CType(resources.GetObject("btnVouchers.HoverState.Image"), System.Drawing.Image)
        Me.btnVouchers.HoverState.Parent = Me.btnVouchers
        Me.btnVouchers.Image = CType(resources.GetObject("btnVouchers.Image"), System.Drawing.Image)
        Me.btnVouchers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnVouchers.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnVouchers.Location = New System.Drawing.Point(282, 69)
        Me.btnVouchers.Name = "btnVouchers"
        Me.btnVouchers.ShadowDecoration.Parent = Me.btnVouchers
        Me.btnVouchers.Size = New System.Drawing.Size(132, 50)
        Me.btnVouchers.TabIndex = 11
        Me.btnVouchers.Text = "المصروفات"
        Me.btnVouchers.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPurchase
        '
        Me.btnPurchase.Animated = True
        Me.btnPurchase.BackColor = System.Drawing.Color.Transparent
        Me.btnPurchase.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchase.BorderRadius = 10
        Me.btnPurchase.BorderThickness = 1
        Me.btnPurchase.CheckedState.Parent = Me.btnPurchase
        Me.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchase.CustomImages.Parent = Me.btnPurchase
        Me.btnPurchase.FillColor = System.Drawing.Color.White
        Me.btnPurchase.FillColor2 = System.Drawing.Color.White
        Me.btnPurchase.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchase.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchase.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPurchase.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchase.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchase.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPurchase.HoverState.Image = CType(resources.GetObject("btnPurchase.HoverState.Image"), System.Drawing.Image)
        Me.btnPurchase.HoverState.Parent = Me.btnPurchase
        Me.btnPurchase.Image = CType(resources.GetObject("btnPurchase.Image"), System.Drawing.Image)
        Me.btnPurchase.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPurchase.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPurchase.Location = New System.Drawing.Point(7, 69)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.ShadowDecoration.Parent = Me.btnPurchase
        Me.btnPurchase.Size = New System.Drawing.Size(139, 50)
        Me.btnPurchase.TabIndex = 9
        Me.btnPurchase.Text = "المشتريات"
        Me.btnPurchase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnTrialBalance
        '
        Me.btnTrialBalance.Animated = True
        Me.btnTrialBalance.BackColor = System.Drawing.Color.Transparent
        Me.btnTrialBalance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTrialBalance.BorderRadius = 10
        Me.btnTrialBalance.BorderThickness = 1
        Me.btnTrialBalance.CheckedState.Parent = Me.btnTrialBalance
        Me.btnTrialBalance.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTrialBalance.CustomImages.Parent = Me.btnTrialBalance
        Me.btnTrialBalance.FillColor = System.Drawing.Color.White
        Me.btnTrialBalance.FillColor2 = System.Drawing.Color.White
        Me.btnTrialBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTrialBalance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTrialBalance.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTrialBalance.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTrialBalance.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTrialBalance.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTrialBalance.HoverState.Image = CType(resources.GetObject("btnTrialBalance.HoverState.Image"), System.Drawing.Image)
        Me.btnTrialBalance.HoverState.Parent = Me.btnTrialBalance
        Me.btnTrialBalance.Image = CType(resources.GetObject("btnTrialBalance.Image"), System.Drawing.Image)
        Me.btnTrialBalance.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnTrialBalance.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnTrialBalance.Location = New System.Drawing.Point(279, 13)
        Me.btnTrialBalance.Name = "btnTrialBalance"
        Me.btnTrialBalance.ShadowDecoration.Parent = Me.btnTrialBalance
        Me.btnTrialBalance.Size = New System.Drawing.Size(135, 50)
        Me.btnTrialBalance.TabIndex = 8
        Me.btnTrialBalance.Text = "الرصيد التجريبى"
        Me.btnTrialBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnGeneralLedger
        '
        Me.btnGeneralLedger.Animated = True
        Me.btnGeneralLedger.BackColor = System.Drawing.Color.Transparent
        Me.btnGeneralLedger.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralLedger.BorderRadius = 10
        Me.btnGeneralLedger.BorderThickness = 1
        Me.btnGeneralLedger.CheckedState.Parent = Me.btnGeneralLedger
        Me.btnGeneralLedger.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGeneralLedger.CustomImages.Parent = Me.btnGeneralLedger
        Me.btnGeneralLedger.FillColor = System.Drawing.Color.White
        Me.btnGeneralLedger.FillColor2 = System.Drawing.Color.White
        Me.btnGeneralLedger.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGeneralLedger.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralLedger.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnGeneralLedger.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralLedger.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGeneralLedger.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnGeneralLedger.HoverState.Image = CType(resources.GetObject("btnGeneralLedger.HoverState.Image"), System.Drawing.Image)
        Me.btnGeneralLedger.HoverState.Parent = Me.btnGeneralLedger
        Me.btnGeneralLedger.Image = CType(resources.GetObject("btnGeneralLedger.Image"), System.Drawing.Image)
        Me.btnGeneralLedger.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnGeneralLedger.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnGeneralLedger.Location = New System.Drawing.Point(152, 13)
        Me.btnGeneralLedger.Name = "btnGeneralLedger"
        Me.btnGeneralLedger.ShadowDecoration.Parent = Me.btnGeneralLedger
        Me.btnGeneralLedger.Size = New System.Drawing.Size(124, 50)
        Me.btnGeneralLedger.TabIndex = 6
        Me.btnGeneralLedger.Text = "دفتر الأستاذ"
        Me.btnGeneralLedger.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPurchaseDaybook
        '
        Me.btnPurchaseDaybook.Animated = True
        Me.btnPurchaseDaybook.BackColor = System.Drawing.Color.Transparent
        Me.btnPurchaseDaybook.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchaseDaybook.BorderRadius = 10
        Me.btnPurchaseDaybook.BorderThickness = 1
        Me.btnPurchaseDaybook.CheckedState.Parent = Me.btnPurchaseDaybook
        Me.btnPurchaseDaybook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPurchaseDaybook.CustomImages.Parent = Me.btnPurchaseDaybook
        Me.btnPurchaseDaybook.FillColor = System.Drawing.Color.White
        Me.btnPurchaseDaybook.FillColor2 = System.Drawing.Color.White
        Me.btnPurchaseDaybook.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseDaybook.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchaseDaybook.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPurchaseDaybook.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchaseDaybook.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPurchaseDaybook.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPurchaseDaybook.HoverState.Image = CType(resources.GetObject("btnPurchaseDaybook.HoverState.Image"), System.Drawing.Image)
        Me.btnPurchaseDaybook.HoverState.Parent = Me.btnPurchaseDaybook
        Me.btnPurchaseDaybook.Image = CType(resources.GetObject("btnPurchaseDaybook.Image"), System.Drawing.Image)
        Me.btnPurchaseDaybook.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPurchaseDaybook.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPurchaseDaybook.Location = New System.Drawing.Point(7, 13)
        Me.btnPurchaseDaybook.Name = "btnPurchaseDaybook"
        Me.btnPurchaseDaybook.ShadowDecoration.Parent = Me.btnPurchaseDaybook
        Me.btnPurchaseDaybook.Size = New System.Drawing.Size(139, 50)
        Me.btnPurchaseDaybook.TabIndex = 5
        Me.btnPurchaseDaybook.Text = "دفتر مشتريات اليوم"
        Me.btnPurchaseDaybook.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.cmbSupplierName)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.DateTimePicker2)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.btnSupplierLedger)
        Me.GroupBox2.Controls.Add(Me.DateTimePicker3)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(6, 184)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(758, 106)
        Me.GroupBox2.TabIndex = 110
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "البحث عن طريق اسم المورد والتاريخ"
        '
        'cmbSupplierName
        '
        Me.cmbSupplierName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbSupplierName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbSupplierName.FormattingEnabled = True
        Me.cmbSupplierName.Location = New System.Drawing.Point(20, 65)
        Me.cmbSupplierName.Name = "cmbSupplierName"
        Me.cmbSupplierName.Size = New System.Drawing.Size(234, 32)
        Me.cmbSupplierName.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 38)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 24)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "اسم المورد :"
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker2.Location = New System.Drawing.Point(449, 64)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(170, 29)
        Me.DateTimePicker2.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(445, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(39, 24)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "الى :"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(262, 38)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(37, 24)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "من :"
        '
        'btnSupplierLedger
        '
        Me.btnSupplierLedger.Animated = True
        Me.btnSupplierLedger.BackColor = System.Drawing.Color.Transparent
        Me.btnSupplierLedger.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSupplierLedger.BorderRadius = 10
        Me.btnSupplierLedger.BorderThickness = 1
        Me.btnSupplierLedger.CheckedState.Parent = Me.btnSupplierLedger
        Me.btnSupplierLedger.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSupplierLedger.CustomImages.Parent = Me.btnSupplierLedger
        Me.btnSupplierLedger.FillColor = System.Drawing.Color.White
        Me.btnSupplierLedger.FillColor2 = System.Drawing.Color.White
        Me.btnSupplierLedger.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSupplierLedger.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSupplierLedger.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnSupplierLedger.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSupplierLedger.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSupplierLedger.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSupplierLedger.HoverState.Image = CType(resources.GetObject("btnSupplierLedger.HoverState.Image"), System.Drawing.Image)
        Me.btnSupplierLedger.HoverState.Parent = Me.btnSupplierLedger
        Me.btnSupplierLedger.Image = CType(resources.GetObject("btnSupplierLedger.Image"), System.Drawing.Image)
        Me.btnSupplierLedger.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSupplierLedger.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSupplierLedger.Location = New System.Drawing.Point(625, 54)
        Me.btnSupplierLedger.Name = "btnSupplierLedger"
        Me.btnSupplierLedger.ShadowDecoration.Parent = Me.btnSupplierLedger
        Me.btnSupplierLedger.Size = New System.Drawing.Size(124, 50)
        Me.btnSupplierLedger.TabIndex = 7
        Me.btnSupplierLedger.Text = "كشف حساب المورد"
        Me.btnSupplierLedger.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DateTimePicker3
        '
        Me.DateTimePicker3.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker3.Location = New System.Drawing.Point(260, 64)
        Me.DateTimePicker3.Name = "DateTimePicker3"
        Me.DateTimePicker3.Size = New System.Drawing.Size(183, 29)
        Me.DateTimePicker3.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.BlueViolet
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.txtSupplierID)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(5, 5)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 10)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Visible = False
        '
        'txtSupplierID
        '
        Me.txtSupplierID.Location = New System.Drawing.Point(47, 12)
        Me.txtSupplierID.Name = "txtSupplierID"
        Me.txtSupplierID.Size = New System.Drawing.Size(16, 23)
        Me.txtSupplierID.TabIndex = 2
        Me.txtSupplierID.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(306, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "تقارير المحاسبة"
        '
        'Timer1
        '
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(787, 5)
        Me.Guna2ControlBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 365
        '
        'frmAccountingReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(822, 600)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmAccountingReport"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "التقارير الحسابية"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btnPurchaseDaybook As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dtpDateTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDateFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnGeneralLedger As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnSupplierLedger As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnPurchase As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnTrialBalance As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnGeneralDaybook As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnVouchers As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbSupplierName As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker3 As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtSupplierID As System.Windows.Forms.TextBox
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnCreditors As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnMenuItems As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnStockTransfer As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnStockIN As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnStockOut As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnLowStock As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnExpiredProducts As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents btnStoreStockOUT As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnStoreStockIN As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents Button2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
