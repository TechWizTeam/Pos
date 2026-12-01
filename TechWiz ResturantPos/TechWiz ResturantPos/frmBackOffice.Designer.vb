Imports System.ComponentModel

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBackOffice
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBackOffice))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnRestaurantInfo = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnCategories = New System.Windows.Forms.Button()
        Me.btnDatabase = New System.Windows.Forms.Button()
        Me.btnItems = New System.Windows.Forms.Button()
        Me.btnTables = New System.Windows.Forms.Button()
        Me.btnNotes = New System.Windows.Forms.Button()
        Me.btnSupplier = New System.Windows.Forms.Button()
        Me.btnPurchase = New System.Windows.Forms.Button()
        Me.btnPayment = New System.Windows.Forms.Button()
        Me.btnCurrency = New System.Windows.Forms.Button()
        Me.chatbtn = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.btnSendSMS = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnItemStock = New System.Windows.Forms.Button()
        Me.btnWarehouseType = New System.Windows.Forms.Button()
        Me.btnWorkPeriod = New System.Windows.Forms.Button()
        Me.btnWorkPeriodReport = New System.Windows.Forms.Button()
        Me.btnPOSReport = New System.Windows.Forms.Button()
        Me.btnLoyaltyCard = New System.Windows.Forms.Button()
        Me.btnProduct = New System.Windows.Forms.Button()
        Me.btnExpenseType = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.btnWarehouse = New System.Windows.Forms.Button()
        Me.btnHomeDelivery = New System.Windows.Forms.Button()
        Me.termrequestsbtn = New System.Windows.Forms.Button()
        Me.btnRegistration = New System.Windows.Forms.Button()
        Me.btnStockTransfer_Issue = New System.Windows.Forms.Button()
        Me.btnWallet = New System.Windows.Forms.Button()
        Me.btnAccountingReports = New System.Windows.Forms.Button()
        Me.btnExpense = New System.Windows.Forms.Button()
        Me.btnLogs = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.btnKeyboard = New System.Windows.Forms.Button()
        Me.btnMinimize = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.SkyBlue
        Me.Panel1.Controls.Add(Me.Label30)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.lblUser)
        Me.Panel1.Location = New System.Drawing.Point(1, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(759, 49)
        Me.Panel1.TabIndex = 3
        '
        'Label30
        '
        Me.Label30.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.White
        Me.Label30.Location = New System.Drawing.Point(339, 5)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(178, 37)
        Me.Label30.TabIndex = 321
        Me.Label30.Text = "Operator ID :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(3, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(148, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "لوحة التحكم"
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.White
        Me.lblUser.Location = New System.Drawing.Point(512, 5)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(102, 37)
        Me.lblUser.TabIndex = 320
        Me.lblUser.Text = "lblUser"
        '
        'lblDateTime
        '
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateTime.ForeColor = System.Drawing.Color.RoyalBlue
        Me.lblDateTime.Location = New System.Drawing.Point(5, 53)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(134, 37)
        Me.lblDateTime.TabIndex = 3
        Me.lblDateTime.Text = "DateTime"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'Timer2
        '
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.White
        Me.TableLayoutPanel1.ColumnCount = 5
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.97282!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.97282!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.97282!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.04076!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.04076!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnRestaurantInfo, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnSettings, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCategories, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnDatabase, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnItems, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnTables, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnNotes, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnSupplier, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.btnPurchase, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.btnPayment, 2, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.btnCurrency, 3, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.chatbtn, 4, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Button5, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnSendSMS, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Button1, 2, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.btnItemStock, 3, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnWarehouseType, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.btnWorkPeriod, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnWorkPeriodReport, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnPOSReport, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnLoyaltyCard, 4, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.btnProduct, 2, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.btnExpenseType, 3, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Button2, 4, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Button4, 3, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnWarehouse, 4, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.btnHomeDelivery, 4, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.termrequestsbtn, 3, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.btnRegistration, 3, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnStockTransfer_Issue, 4, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.btnWallet, 0, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.btnAccountingReports, 4, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.btnExpense, 3, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.btnLogs, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Button3, 0, 5)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(12, 93)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 7
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.32851!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.97753!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.37993!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.32851!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.32851!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.32851!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.32851!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(882, 574)
        Me.TableLayoutPanel1.TabIndex = 56
        '
        'btnRestaurantInfo
        '
        Me.btnRestaurantInfo.AutoSize = True
        Me.btnRestaurantInfo.BackColor = System.Drawing.Color.SkyBlue
        Me.btnRestaurantInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnRestaurantInfo.FlatAppearance.BorderSize = 0
        Me.btnRestaurantInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRestaurantInfo.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRestaurantInfo.ForeColor = System.Drawing.Color.White
        Me.btnRestaurantInfo.Image = Global.ProFy_RPOS.My.Resources.Resources.info
        Me.btnRestaurantInfo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRestaurantInfo.Location = New System.Drawing.Point(3, 3)
        Me.btnRestaurantInfo.Name = "btnRestaurantInfo"
        Me.btnRestaurantInfo.Size = New System.Drawing.Size(170, 76)
        Me.btnRestaurantInfo.TabIndex = 30
        Me.btnRestaurantInfo.Text = "معلومات المكان"
        Me.btnRestaurantInfo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRestaurantInfo.UseVisualStyleBackColor = False
        '
        'btnSettings
        '
        Me.btnSettings.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSettings.AutoSize = True
        Me.btnSettings.BackColor = System.Drawing.Color.SkyBlue
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettings.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSettings.Image = Global.ProFy_RPOS.My.Resources.Resources.btnSettings
        Me.btnSettings.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSettings.Location = New System.Drawing.Point(179, 3)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(170, 76)
        Me.btnSettings.TabIndex = 50
        Me.btnSettings.Text = "اعدادات"
        Me.btnSettings.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'btnCategories
        '
        Me.btnCategories.AutoSize = True
        Me.btnCategories.BackColor = System.Drawing.Color.SkyBlue
        Me.btnCategories.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnCategories.FlatAppearance.BorderSize = 0
        Me.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCategories.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategories.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCategories.Image = Global.ProFy_RPOS.My.Resources.Resources.btnCategories
        Me.btnCategories.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnCategories.Location = New System.Drawing.Point(179, 85)
        Me.btnCategories.Name = "btnCategories"
        Me.btnCategories.Size = New System.Drawing.Size(170, 79)
        Me.btnCategories.TabIndex = 22
        Me.btnCategories.Text = "الاقسام"
        Me.btnCategories.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnCategories.UseVisualStyleBackColor = False
        '
        'btnDatabase
        '
        Me.btnDatabase.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDatabase.AutoSize = True
        Me.btnDatabase.BackColor = System.Drawing.Color.SkyBlue
        Me.btnDatabase.FlatAppearance.BorderSize = 0
        Me.btnDatabase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDatabase.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDatabase.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnDatabase.Image = Global.ProFy_RPOS.My.Resources.Resources.btnDatabase
        Me.btnDatabase.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnDatabase.Location = New System.Drawing.Point(355, 3)
        Me.btnDatabase.Name = "btnDatabase"
        Me.btnDatabase.Size = New System.Drawing.Size(170, 76)
        Me.btnDatabase.TabIndex = 58
        Me.btnDatabase.Text = "قاعدة البيانات"
        Me.btnDatabase.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnDatabase.UseVisualStyleBackColor = False
        '
        'btnItems
        '
        Me.btnItems.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnItems.AutoSize = True
        Me.btnItems.BackColor = System.Drawing.Color.SkyBlue
        Me.btnItems.FlatAppearance.BorderSize = 0
        Me.btnItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnItems.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItems.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnItems.Image = Global.ProFy_RPOS.My.Resources.Resources.bbbbbbbbbbbbbbbbbbb
        Me.btnItems.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnItems.Location = New System.Drawing.Point(355, 85)
        Me.btnItems.Name = "btnItems"
        Me.btnItems.Size = New System.Drawing.Size(170, 79)
        Me.btnItems.TabIndex = 23
        Me.btnItems.Text = "المنتجات"
        Me.btnItems.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnItems.UseVisualStyleBackColor = False
        '
        'btnTables
        '
        Me.btnTables.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTables.AutoSize = True
        Me.btnTables.BackColor = System.Drawing.Color.SkyBlue
        Me.btnTables.FlatAppearance.BorderSize = 0
        Me.btnTables.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTables.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTables.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnTables.Image = Global.ProFy_RPOS.My.Resources.Resources._in
        Me.btnTables.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnTables.Location = New System.Drawing.Point(179, 170)
        Me.btnTables.Name = "btnTables"
        Me.btnTables.Size = New System.Drawing.Size(170, 70)
        Me.btnTables.TabIndex = 24
        Me.btnTables.Text = "عدد الفواتير المؤقتة"
        Me.btnTables.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnTables.UseVisualStyleBackColor = False
        '
        'btnNotes
        '
        Me.btnNotes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNotes.AutoSize = True
        Me.btnNotes.BackColor = System.Drawing.Color.SkyBlue
        Me.btnNotes.FlatAppearance.BorderSize = 0
        Me.btnNotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNotes.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNotes.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnNotes.Image = Global.ProFy_RPOS.My.Resources.Resources.btnNotes
        Me.btnNotes.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNotes.Location = New System.Drawing.Point(355, 170)
        Me.btnNotes.Name = "btnNotes"
        Me.btnNotes.Size = New System.Drawing.Size(170, 70)
        Me.btnNotes.TabIndex = 49
        Me.btnNotes.Text = "ملاحظات"
        Me.btnNotes.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNotes.UseVisualStyleBackColor = False
        '
        'btnSupplier
        '
        Me.btnSupplier.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSupplier.AutoSize = True
        Me.btnSupplier.BackColor = System.Drawing.Color.SkyBlue
        Me.btnSupplier.FlatAppearance.BorderSize = 0
        Me.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSupplier.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSupplier.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSupplier.Image = Global.ProFy_RPOS.My.Resources.Resources.btnSupplier
        Me.btnSupplier.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSupplier.Location = New System.Drawing.Point(3, 328)
        Me.btnSupplier.Name = "btnSupplier"
        Me.btnSupplier.Size = New System.Drawing.Size(170, 76)
        Me.btnSupplier.TabIndex = 40
        Me.btnSupplier.Text = "الموردين"
        Me.btnSupplier.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSupplier.UseVisualStyleBackColor = False
        '
        'btnPurchase
        '
        Me.btnPurchase.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPurchase.AutoSize = True
        Me.btnPurchase.BackColor = System.Drawing.Color.SkyBlue
        Me.btnPurchase.FlatAppearance.BorderSize = 0
        Me.btnPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPurchase.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchase.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPurchase.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPurchase
        Me.btnPurchase.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPurchase.Location = New System.Drawing.Point(179, 328)
        Me.btnPurchase.Name = "btnPurchase"
        Me.btnPurchase.Size = New System.Drawing.Size(170, 76)
        Me.btnPurchase.TabIndex = 41
        Me.btnPurchase.Text = "المشتريات"
        Me.btnPurchase.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPurchase.UseVisualStyleBackColor = False
        '
        'btnPayment
        '
        Me.btnPayment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPayment.AutoSize = True
        Me.btnPayment.BackColor = System.Drawing.Color.SkyBlue
        Me.btnPayment.FlatAppearance.BorderSize = 0
        Me.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPayment.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPayment.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPayment.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPayment
        Me.btnPayment.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPayment.Location = New System.Drawing.Point(355, 328)
        Me.btnPayment.Name = "btnPayment"
        Me.btnPayment.Size = New System.Drawing.Size(170, 76)
        Me.btnPayment.TabIndex = 42
        Me.btnPayment.Text = "الدفع"
        Me.btnPayment.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPayment.UseVisualStyleBackColor = False
        '
        'btnCurrency
        '
        Me.btnCurrency.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCurrency.AutoSize = True
        Me.btnCurrency.BackColor = System.Drawing.Color.SkyBlue
        Me.btnCurrency.FlatAppearance.BorderSize = 0
        Me.btnCurrency.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCurrency.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCurrency.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnCurrency.Image = Global.ProFy_RPOS.My.Resources.Resources.btnCurrency
        Me.btnCurrency.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnCurrency.Location = New System.Drawing.Point(531, 3)
        Me.btnCurrency.Name = "btnCurrency"
        Me.btnCurrency.Size = New System.Drawing.Size(170, 76)
        Me.btnCurrency.TabIndex = 51
        Me.btnCurrency.Text = "أسعار العملات"
        Me.btnCurrency.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnCurrency.UseVisualStyleBackColor = False
        '
        'chatbtn
        '
        Me.chatbtn.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chatbtn.AutoSize = True
        Me.chatbtn.BackColor = System.Drawing.Color.SkyBlue
        Me.chatbtn.FlatAppearance.BorderSize = 0
        Me.chatbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chatbtn.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chatbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.chatbtn.Image = Global.ProFy_RPOS.My.Resources.Resources.qqqqqqqqqqqqqqqqqqq
        Me.chatbtn.Location = New System.Drawing.Point(707, 3)
        Me.chatbtn.Name = "chatbtn"
        Me.chatbtn.Size = New System.Drawing.Size(172, 76)
        Me.chatbtn.TabIndex = 51
        Me.chatbtn.Text = "دردشة"
        Me.chatbtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.chatbtn.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.AutoSize = True
        Me.Button5.BackColor = System.Drawing.Color.SkyBlue
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button5.Image = Global.ProFy_RPOS.My.Resources.Resources.di
        Me.Button5.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button5.Location = New System.Drawing.Point(3, 85)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(170, 79)
        Me.Button5.TabIndex = 67
        Me.Button5.Text = "خصومات وعروض"
        Me.Button5.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button5.UseVisualStyleBackColor = False
        '
        'btnSendSMS
        '
        Me.btnSendSMS.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSendSMS.AutoSize = True
        Me.btnSendSMS.BackColor = System.Drawing.Color.SkyBlue
        Me.btnSendSMS.FlatAppearance.BorderSize = 0
        Me.btnSendSMS.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSendSMS.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSendSMS.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSendSMS.Image = Global.ProFy_RPOS.My.Resources.Resources.btnSendSMS
        Me.btnSendSMS.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSendSMS.Location = New System.Drawing.Point(3, 170)
        Me.btnSendSMS.Name = "btnSendSMS"
        Me.btnSendSMS.Size = New System.Drawing.Size(170, 70)
        Me.btnSendSMS.TabIndex = 61
        Me.btnSendSMS.Text = "ارسال رسالة نصية"
        Me.btnSendSMS.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSendSMS.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.AutoSize = True
        Me.Button1.BackColor = System.Drawing.Color.SkyBlue
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.link_open_flat
        Me.Button1.Location = New System.Drawing.Point(355, 492)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(170, 79)
        Me.Button1.TabIndex = 63
        Me.Button1.Text = "اضافة فروع"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button1.UseVisualStyleBackColor = False
        Me.Button1.Visible = False
        '
        'btnItemStock
        '
        Me.btnItemStock.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnItemStock.AutoSize = True
        Me.btnItemStock.BackColor = System.Drawing.Color.SkyBlue
        Me.btnItemStock.BackgroundImage = Global.ProFy_RPOS.My.Resources.Resources.btnAddFunds
        Me.btnItemStock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnItemStock.FlatAppearance.BorderSize = 0
        Me.btnItemStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnItemStock.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemStock.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnItemStock.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnItemStock.Location = New System.Drawing.Point(531, 85)
        Me.btnItemStock.Name = "btnItemStock"
        Me.btnItemStock.Size = New System.Drawing.Size(170, 79)
        Me.btnItemStock.TabIndex = 37
        Me.btnItemStock.Text = "تسجيل كمية المنتج"
        Me.btnItemStock.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnItemStock.UseVisualStyleBackColor = False
        '
        'btnWarehouseType
        '
        Me.btnWarehouseType.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWarehouseType.AutoSize = True
        Me.btnWarehouseType.BackColor = System.Drawing.Color.SkyBlue
        Me.btnWarehouseType.FlatAppearance.BorderSize = 0
        Me.btnWarehouseType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWarehouseType.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWarehouseType.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWarehouseType.Image = Global.ProFy_RPOS.My.Resources.Resources.btnWarehouseType
        Me.btnWarehouseType.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnWarehouseType.Location = New System.Drawing.Point(179, 492)
        Me.btnWarehouseType.Name = "btnWarehouseType"
        Me.btnWarehouseType.Size = New System.Drawing.Size(170, 79)
        Me.btnWarehouseType.TabIndex = 53
        Me.btnWarehouseType.Text = "نوع المخزن"
        Me.btnWarehouseType.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnWarehouseType.UseVisualStyleBackColor = False
        Me.btnWarehouseType.Visible = False
        '
        'btnWorkPeriod
        '
        Me.btnWorkPeriod.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWorkPeriod.AutoSize = True
        Me.btnWorkPeriod.BackColor = System.Drawing.Color.SkyBlue
        Me.btnWorkPeriod.FlatAppearance.BorderSize = 0
        Me.btnWorkPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWorkPeriod.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWorkPeriod.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWorkPeriod.Image = Global.ProFy_RPOS.My.Resources.Resources.btnWorkPeriod
        Me.btnWorkPeriod.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnWorkPeriod.Location = New System.Drawing.Point(3, 246)
        Me.btnWorkPeriod.Name = "btnWorkPeriod"
        Me.btnWorkPeriod.Size = New System.Drawing.Size(170, 76)
        Me.btnWorkPeriod.TabIndex = 38
        Me.btnWorkPeriod.Text = "فترة العمل"
        Me.btnWorkPeriod.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnWorkPeriod.UseVisualStyleBackColor = False
        '
        'btnWorkPeriodReport
        '
        Me.btnWorkPeriodReport.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWorkPeriodReport.BackColor = System.Drawing.Color.SkyBlue
        Me.btnWorkPeriodReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWorkPeriodReport.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWorkPeriodReport.ForeColor = System.Drawing.Color.White
        Me.btnWorkPeriodReport.Image = Global.ProFy_RPOS.My.Resources.Resources.btnWorkPeriodReport
        Me.btnWorkPeriodReport.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnWorkPeriodReport.Location = New System.Drawing.Point(179, 246)
        Me.btnWorkPeriodReport.Name = "btnWorkPeriodReport"
        Me.btnWorkPeriodReport.Size = New System.Drawing.Size(170, 76)
        Me.btnWorkPeriodReport.TabIndex = 57
        Me.btnWorkPeriodReport.Text = "تقارير فترة العمل"
        Me.btnWorkPeriodReport.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnWorkPeriodReport.UseVisualStyleBackColor = False
        '
        'btnPOSReport
        '
        Me.btnPOSReport.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPOSReport.AutoSize = True
        Me.btnPOSReport.BackColor = System.Drawing.Color.SkyBlue
        Me.btnPOSReport.FlatAppearance.BorderSize = 0
        Me.btnPOSReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPOSReport.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPOSReport.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPOSReport.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPOSReport
        Me.btnPOSReport.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPOSReport.Location = New System.Drawing.Point(355, 246)
        Me.btnPOSReport.Name = "btnPOSReport"
        Me.btnPOSReport.Size = New System.Drawing.Size(170, 76)
        Me.btnPOSReport.TabIndex = 33
        Me.btnPOSReport.Text = "تقارير البيع"
        Me.btnPOSReport.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPOSReport.UseVisualStyleBackColor = False
        '
        'btnLoyaltyCard
        '
        Me.btnLoyaltyCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLoyaltyCard.AutoSize = True
        Me.btnLoyaltyCard.BackColor = System.Drawing.Color.SkyBlue
        Me.btnLoyaltyCard.BackgroundImage = Global.ProFy_RPOS.My.Resources.Resources.Person_Male_Light_icon
        Me.btnLoyaltyCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnLoyaltyCard.FlatAppearance.BorderSize = 0
        Me.btnLoyaltyCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoyaltyCard.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoyaltyCard.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnLoyaltyCard.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLoyaltyCard.Location = New System.Drawing.Point(707, 85)
        Me.btnLoyaltyCard.Name = "btnLoyaltyCard"
        Me.btnLoyaltyCard.Size = New System.Drawing.Size(172, 79)
        Me.btnLoyaltyCard.TabIndex = 60
        Me.btnLoyaltyCard.Text = "تسجيل بيانات العملاء"
        Me.btnLoyaltyCard.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLoyaltyCard.UseVisualStyleBackColor = False
        '
        'btnProduct
        '
        Me.btnProduct.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnProduct.AutoSize = True
        Me.btnProduct.BackColor = System.Drawing.Color.SkyBlue
        Me.btnProduct.FlatAppearance.BorderSize = 0
        Me.btnProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProduct.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProduct.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnProduct.Image = Global.ProFy_RPOS.My.Resources.Resources.btnProduct
        Me.btnProduct.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnProduct.Location = New System.Drawing.Point(355, 410)
        Me.btnProduct.Name = "btnProduct"
        Me.btnProduct.Size = New System.Drawing.Size(170, 76)
        Me.btnProduct.TabIndex = 39
        Me.btnProduct.Text = "تسجيل منتجات"
        Me.btnProduct.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnProduct.UseVisualStyleBackColor = False
        Me.btnProduct.Visible = False
        '
        'btnExpenseType
        '
        Me.btnExpenseType.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExpenseType.AutoSize = True
        Me.btnExpenseType.BackColor = System.Drawing.Color.SkyBlue
        Me.btnExpenseType.FlatAppearance.BorderSize = 0
        Me.btnExpenseType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExpenseType.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExpenseType.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnExpenseType.Image = Global.ProFy_RPOS.My.Resources.Resources.btnExpenseType
        Me.btnExpenseType.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnExpenseType.Location = New System.Drawing.Point(531, 328)
        Me.btnExpenseType.Name = "btnExpenseType"
        Me.btnExpenseType.Size = New System.Drawing.Size(170, 76)
        Me.btnExpenseType.TabIndex = 44
        Me.btnExpenseType.Text = "انواع المصروفات"
        Me.btnExpenseType.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExpenseType.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.AutoSize = True
        Me.Button2.BackColor = System.Drawing.Color.SkyBlue
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button2.Image = Global.ProFy_RPOS.My.Resources.Resources.Currency_Exchange_50_1_1
        Me.Button2.Location = New System.Drawing.Point(707, 328)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(172, 76)
        Me.Button2.TabIndex = 64
        Me.Button2.Text = "تسجيل المصروفات"
        Me.Button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.AutoSize = True
        Me.Button4.BackColor = System.Drawing.Color.SkyBlue
        Me.Button4.FlatAppearance.BorderSize = 0
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button4.Image = Global.ProFy_RPOS.My.Resources.Resources.btnHomeDelivery
        Me.Button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button4.Location = New System.Drawing.Point(531, 170)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(170, 70)
        Me.Button4.TabIndex = 66
        Me.Button4.Text = "عرض قائمة البائعين"
        Me.Button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button4.UseVisualStyleBackColor = False
        '
        'btnWarehouse
        '
        Me.btnWarehouse.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWarehouse.AutoSize = True
        Me.btnWarehouse.BackColor = System.Drawing.Color.SkyBlue
        Me.btnWarehouse.FlatAppearance.BorderSize = 0
        Me.btnWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWarehouse.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWarehouse.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWarehouse.Image = Global.ProFy_RPOS.My.Resources.Resources.btnWarehouse
        Me.btnWarehouse.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnWarehouse.Location = New System.Drawing.Point(707, 410)
        Me.btnWarehouse.Name = "btnWarehouse"
        Me.btnWarehouse.Size = New System.Drawing.Size(172, 76)
        Me.btnWarehouse.TabIndex = 52
        Me.btnWarehouse.Text = "المخزن"
        Me.btnWarehouse.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnWarehouse.UseVisualStyleBackColor = False
        Me.btnWarehouse.Visible = False
        '
        'btnHomeDelivery
        '
        Me.btnHomeDelivery.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHomeDelivery.AutoSize = True
        Me.btnHomeDelivery.BackColor = System.Drawing.Color.SkyBlue
        Me.btnHomeDelivery.FlatAppearance.BorderSize = 0
        Me.btnHomeDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHomeDelivery.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHomeDelivery.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnHomeDelivery.Image = Global.ProFy_RPOS.My.Resources.Resources.btnHomeDelivery
        Me.btnHomeDelivery.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHomeDelivery.Location = New System.Drawing.Point(707, 170)
        Me.btnHomeDelivery.Name = "btnHomeDelivery"
        Me.btnHomeDelivery.Size = New System.Drawing.Size(172, 70)
        Me.btnHomeDelivery.TabIndex = 48
        Me.btnHomeDelivery.Text = "تسجيل بائع جديد"
        Me.btnHomeDelivery.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHomeDelivery.UseVisualStyleBackColor = False
        '
        'termrequestsbtn
        '
        Me.termrequestsbtn.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.termrequestsbtn.AutoSize = True
        Me.termrequestsbtn.BackColor = System.Drawing.Color.SkyBlue
        Me.termrequestsbtn.FlatAppearance.BorderSize = 0
        Me.termrequestsbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.termrequestsbtn.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.termrequestsbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.termrequestsbtn.Image = Global.ProFy_RPOS.My.Resources.Resources.diploma_flat_icon_certificate_congratulations_contract_achievement_paper_vector_style_cartoon_illustration_rounded_96374225
        Me.termrequestsbtn.Location = New System.Drawing.Point(531, 492)
        Me.termrequestsbtn.Name = "termrequestsbtn"
        Me.termrequestsbtn.Size = New System.Drawing.Size(170, 79)
        Me.termrequestsbtn.TabIndex = 64
        Me.termrequestsbtn.Text = "طلبات تقسيط ودفع اجل"
        Me.termrequestsbtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.termrequestsbtn.UseVisualStyleBackColor = False
        Me.termrequestsbtn.Visible = False
        '
        'btnRegistration
        '
        Me.btnRegistration.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRegistration.AutoSize = True
        Me.btnRegistration.BackColor = System.Drawing.Color.SkyBlue
        Me.btnRegistration.FlatAppearance.BorderSize = 0
        Me.btnRegistration.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegistration.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegistration.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnRegistration.Image = Global.ProFy_RPOS.My.Resources.Resources.btnRegistration
        Me.btnRegistration.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRegistration.Location = New System.Drawing.Point(531, 246)
        Me.btnRegistration.Name = "btnRegistration"
        Me.btnRegistration.Size = New System.Drawing.Size(170, 76)
        Me.btnRegistration.TabIndex = 25
        Me.btnRegistration.Text = "تسجيل المستخدمين"
        Me.btnRegistration.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRegistration.UseVisualStyleBackColor = False
        '
        'btnStockTransfer_Issue
        '
        Me.btnStockTransfer_Issue.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnStockTransfer_Issue.AutoSize = True
        Me.btnStockTransfer_Issue.BackColor = System.Drawing.Color.SkyBlue
        Me.btnStockTransfer_Issue.FlatAppearance.BorderSize = 0
        Me.btnStockTransfer_Issue.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStockTransfer_Issue.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStockTransfer_Issue.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnStockTransfer_Issue.Image = Global.ProFy_RPOS.My.Resources.Resources.btnStockTransfer_Issue
        Me.btnStockTransfer_Issue.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnStockTransfer_Issue.Location = New System.Drawing.Point(707, 492)
        Me.btnStockTransfer_Issue.Name = "btnStockTransfer_Issue"
        Me.btnStockTransfer_Issue.Size = New System.Drawing.Size(172, 79)
        Me.btnStockTransfer_Issue.TabIndex = 55
        Me.btnStockTransfer_Issue.Text = "تحويل / إصدار المخزون"
        Me.btnStockTransfer_Issue.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnStockTransfer_Issue.UseVisualStyleBackColor = False
        Me.btnStockTransfer_Issue.Visible = False
        '
        'btnWallet
        '
        Me.btnWallet.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnWallet.AutoSize = True
        Me.btnWallet.BackColor = System.Drawing.Color.SkyBlue
        Me.btnWallet.FlatAppearance.BorderSize = 0
        Me.btnWallet.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWallet.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnWallet.Image = Global.ProFy_RPOS.My.Resources.Resources.btnWallet
        Me.btnWallet.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnWallet.Location = New System.Drawing.Point(3, 492)
        Me.btnWallet.Name = "btnWallet"
        Me.btnWallet.Size = New System.Drawing.Size(170, 79)
        Me.btnWallet.TabIndex = 59
        Me.btnWallet.Text = "محفظة"
        Me.btnWallet.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnWallet.UseVisualStyleBackColor = False
        Me.btnWallet.Visible = False
        '
        'btnAccountingReports
        '
        Me.btnAccountingReports.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccountingReports.AutoSize = True
        Me.btnAccountingReports.BackColor = System.Drawing.Color.SkyBlue
        Me.btnAccountingReports.FlatAppearance.BorderSize = 0
        Me.btnAccountingReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAccountingReports.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAccountingReports.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnAccountingReports.Image = Global.ProFy_RPOS.My.Resources.Resources.btnAccountingReports
        Me.btnAccountingReports.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnAccountingReports.Location = New System.Drawing.Point(707, 246)
        Me.btnAccountingReports.Name = "btnAccountingReports"
        Me.btnAccountingReports.Size = New System.Drawing.Size(172, 76)
        Me.btnAccountingReports.TabIndex = 43
        Me.btnAccountingReports.Text = "التقارير"
        Me.btnAccountingReports.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAccountingReports.UseVisualStyleBackColor = False
        '
        'btnExpense
        '
        Me.btnExpense.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExpense.AutoSize = True
        Me.btnExpense.BackColor = System.Drawing.Color.SkyBlue
        Me.btnExpense.FlatAppearance.BorderSize = 0
        Me.btnExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExpense.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExpense.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnExpense.Image = Global.ProFy_RPOS.My.Resources.Resources.btnExpense
        Me.btnExpense.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnExpense.Location = New System.Drawing.Point(531, 410)
        Me.btnExpense.Name = "btnExpense"
        Me.btnExpense.Size = New System.Drawing.Size(170, 76)
        Me.btnExpense.TabIndex = 45
        Me.btnExpense.Text = "المصاريف"
        Me.btnExpense.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnExpense.UseVisualStyleBackColor = False
        Me.btnExpense.Visible = False
        '
        'btnLogs
        '
        Me.btnLogs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLogs.AutoSize = True
        Me.btnLogs.BackColor = System.Drawing.Color.SkyBlue
        Me.btnLogs.FlatAppearance.BorderSize = 0
        Me.btnLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogs.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogs.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnLogs.Image = Global.ProFy_RPOS.My.Resources.Resources.btnLogs
        Me.btnLogs.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLogs.Location = New System.Drawing.Point(179, 410)
        Me.btnLogs.Name = "btnLogs"
        Me.btnLogs.Size = New System.Drawing.Size(170, 76)
        Me.btnLogs.TabIndex = 26
        Me.btnLogs.Text = "السجلات"
        Me.btnLogs.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnLogs.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button3.AutoSize = True
        Me.Button3.BackColor = System.Drawing.Color.SkyBlue
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button3.Image = Global.ProFy_RPOS.My.Resources.Resources.Currency_Exchange_50_1_1
        Me.Button3.Location = New System.Drawing.Point(3, 410)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(170, 76)
        Me.Button3.TabIndex = 65
        Me.Button3.Text = "تسجيل مرتجع مشتريات"
        Me.Button3.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(848, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 13)
        Me.Label2.TabIndex = 389
        Me.Label2.Text = "اسم الفرع"
        '
        'ComboBox1
        '
        Me.ComboBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(539, 66)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(296, 21)
        Me.ComboBox1.TabIndex = 388
        '
        'btnKeyboard
        '
        Me.btnKeyboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnKeyboard.BackColor = System.Drawing.Color.Transparent
        Me.btnKeyboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnKeyboard.FlatAppearance.BorderSize = 0
        Me.btnKeyboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeyboard.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKeyboard.Image = Global.ProFy_RPOS.My.Resources.Resources.ModernXP_09_Keyboard_icon__1_1
        Me.btnKeyboard.Location = New System.Drawing.Point(755, 1)
        Me.btnKeyboard.Name = "btnKeyboard"
        Me.btnKeyboard.Size = New System.Drawing.Size(52, 49)
        Me.btnKeyboard.TabIndex = 58
        Me.btnKeyboard.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnKeyboard.UseVisualStyleBackColor = False
        '
        'btnMinimize
        '
        Me.btnMinimize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMinimize.BackColor = System.Drawing.Color.Transparent
        Me.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnMinimize.FlatAppearance.BorderSize = 0
        Me.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMinimize.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMinimize.Image = Global.ProFy_RPOS.My.Resources.Resources.Programming_Minimize_Window_icon1
        Me.btnMinimize.Location = New System.Drawing.Point(804, 1)
        Me.btnMinimize.Name = "btnMinimize"
        Me.btnMinimize.Size = New System.Drawing.Size(52, 49)
        Me.btnMinimize.TabIndex = 35
        Me.btnMinimize.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnMinimize.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel.FlatAppearance.BorderSize = 0
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.ProFy_RPOS.My.Resources.Resources.Button_Delete_icon1
        Me.btnCancel.Location = New System.Drawing.Point(853, 1)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(52, 49)
        Me.btnCancel.TabIndex = 29
        Me.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'frmBackOffice
        '
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(906, 678)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnKeyboard)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.btnMinimize)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.lblDateTime)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmBackOffice"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "لوحة التحكم"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents lblDateTime As System.Windows.Forms.Label
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnRestaurantInfo As System.Windows.Forms.Button
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents btnMinimize As System.Windows.Forms.Button
    Friend WithEvents btnSettings As System.Windows.Forms.Button
    Friend WithEvents btnCurrency As System.Windows.Forms.Button
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnKeyboard As System.Windows.Forms.Button
    Friend WithEvents btnDatabase As System.Windows.Forms.Button
    Friend WithEvents chatbtn As System.Windows.Forms.Button
    Friend WithEvents btnExpense As System.Windows.Forms.Button
    Friend WithEvents btnCategories As System.Windows.Forms.Button
    Friend WithEvents btnItems As System.Windows.Forms.Button
    Friend WithEvents btnTables As System.Windows.Forms.Button
    Friend WithEvents btnItemStock As System.Windows.Forms.Button
    Friend WithEvents btnNotes As System.Windows.Forms.Button
    Friend WithEvents btnWallet As System.Windows.Forms.Button
    Friend WithEvents btnLoyaltyCard As System.Windows.Forms.Button
    Friend WithEvents btnWarehouseType As System.Windows.Forms.Button
    Friend WithEvents btnWarehouse As System.Windows.Forms.Button
    Friend WithEvents btnProduct As System.Windows.Forms.Button
    Friend WithEvents btnSupplier As System.Windows.Forms.Button
    Friend WithEvents btnPurchase As System.Windows.Forms.Button
    Friend WithEvents btnPayment As System.Windows.Forms.Button
    Friend WithEvents btnExpenseType As System.Windows.Forms.Button
    Friend WithEvents btnStockTransfer_Issue As System.Windows.Forms.Button
    Friend WithEvents btnHomeDelivery As System.Windows.Forms.Button
    Friend WithEvents btnWorkPeriod As System.Windows.Forms.Button
    Friend WithEvents btnPOSReport As System.Windows.Forms.Button
    Friend WithEvents btnWorkPeriodReport As System.Windows.Forms.Button
    Friend WithEvents btnAccountingReports As System.Windows.Forms.Button
    Friend WithEvents btnSendSMS As System.Windows.Forms.Button
    Friend WithEvents btnLogs As System.Windows.Forms.Button
    Friend WithEvents btnRegistration As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents termrequestsbtn As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As System.Windows.Forms.Button


End Class
