Imports System.ComponentModel

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPizzaMaster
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtDiscountPer = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.RichTextBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.btnUIColor = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPizzaName = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtRate = New System.Windows.Forms.TextBox()
        Me.cmbPizzaSize = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtSearchByPizza = New System.Windows.Forms.TextBox()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txPizzaID = New System.Windows.Forms.TextBox()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.Panel1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Controls.Add(Me.dgw)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.txPizzaID)
        Me.Panel1.Controls.Add(Me.lblUser)
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(652, 653)
        Me.Panel1.TabIndex = 2
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnDelete)
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.btnNew)
        Me.GroupBox3.Controls.Add(Me.btnSave)
        Me.GroupBox3.Location = New System.Drawing.Point(442, 46)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(99, 186)
        Me.GroupBox3.TabIndex = 4
        Me.GroupBox3.TabStop = False
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.ProFy_RPOS.My.Resources.Resources.btnDelete
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(8, 141)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(82, 37)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.ProFy_RPOS.My.Resources.Resources.report_edit_icon
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(8, 99)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(82, 37)
        Me.btnUpdate.TabIndex = 2
        Me.btnUpdate.Text = "تعديل"
        Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnNew
        '
        Me.btnNew.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.Image = Global.ProFy_RPOS.My.Resources.Resources.btnNew
        Me.btnNew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNew.Location = New System.Drawing.Point(8, 15)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(82, 37)
        Me.btnNew.TabIndex = 0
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
        Me.btnSave.Location = New System.Drawing.Point(8, 57)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(82, 37)
        Me.btnSave.TabIndex = 1
        Me.btnSave.Text = "حفظ"
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.txtDiscountPer)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtDescription)
        Me.GroupBox2.Controls.Add(Me.LinkLabel1)
        Me.GroupBox2.Controls.Add(Me.btnUIColor)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtPizzaName)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtRate)
        Me.GroupBox2.Controls.Add(Me.cmbPizzaSize)
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(4, 38)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(432, 273)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "بيانات البيتزا"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 197)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(105, 15)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "خصم بنسب مئوية : "
        '
        'txtDiscountPer
        '
        Me.txtDiscountPer.BackColor = System.Drawing.Color.White
        Me.txtDiscountPer.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscountPer.Location = New System.Drawing.Point(125, 197)
        Me.txtDiscountPer.Name = "txtDiscountPer"
        Me.txtDiscountPer.Size = New System.Drawing.Size(98, 23)
        Me.txtDiscountPer.TabIndex = 4
        Me.txtDiscountPer.Text = "0.00"
        Me.txtDiscountPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 87)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 15)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "الوصف : "
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(125, 53)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedBoth
        Me.txtDescription.Size = New System.Drawing.Size(285, 77)
        Me.txtDescription.TabIndex = 1
        Me.txtDescription.Text = ""
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(124, 236)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(57, 15)
        Me.LinkLabel1.TabIndex = 5
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "اختار اللون"
        '
        'btnUIColor
        '
        Me.btnUIColor.BackColor = System.Drawing.Color.Gainsboro
        Me.btnUIColor.Location = New System.Drawing.Point(9, 228)
        Me.btnUIColor.Name = "btnUIColor"
        Me.btnUIColor.Size = New System.Drawing.Size(106, 31)
        Me.btnUIColor.TabIndex = 6
        Me.btnUIColor.Text = "لون الزر"
        Me.btnUIColor.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 15)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "اسم البيتزا :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 140)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 15)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "حجم البيتزا :"
        '
        'txtPizzaName
        '
        Me.txtPizzaName.BackColor = System.Drawing.Color.White
        Me.txtPizzaName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPizzaName.Location = New System.Drawing.Point(125, 23)
        Me.txtPizzaName.Name = "txtPizzaName"
        Me.txtPizzaName.Size = New System.Drawing.Size(285, 23)
        Me.txtPizzaName.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 168)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "السعر : "
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate.Location = New System.Drawing.Point(125, 168)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(98, 23)
        Me.txtRate.TabIndex = 3
        Me.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbPizzaSize
        '
        Me.cmbPizzaSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPizzaSize.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPizzaSize.FormattingEnabled = True
        Me.cmbPizzaSize.Location = New System.Drawing.Point(125, 137)
        Me.cmbPizzaSize.Name = "cmbPizzaSize"
        Me.cmbPizzaSize.Size = New System.Drawing.Size(165, 23)
        Me.cmbPizzaSize.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtSearchByPizza)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 317)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(202, 68)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "بحث بحسب اسم البيتزا"
        '
        'txtSearchByPizza
        '
        Me.txtSearchByPizza.BackColor = System.Drawing.Color.White
        Me.txtSearchByPizza.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchByPizza.Location = New System.Drawing.Point(22, 29)
        Me.txtSearchByPizza.Name = "txtSearchByPizza"
        Me.txtSearchByPizza.Size = New System.Drawing.Size(172, 23)
        Me.txtSearchByPizza.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.ProFy_RPOS.My.Resources.Resources.btnClose
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(561, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(82, 37)
        Me.btnClose.TabIndex = 4
        Me.btnClose.Text = "اغلاق"
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'dgw
        '
        Dim a7a1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim a7a2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim a7a3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim a7a4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim a7a5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        a7a1.BackColor = System.Drawing.Color.Black
        a7a1.Font = New System.Drawing.Font("Segoe WP Light", 10.0!)
        a7a1.ForeColor = System.Drawing.Color.White
        a7a1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        a7a1.SelectionForeColor = System.Drawing.Color.White
        a7a2.BackColor = System.Drawing.Color.Black
        a7a2.Font = New System.Drawing.Font("Segoe WP Light", 10.0!)
        a7a2.ForeColor = System.Drawing.Color.White
        a7a2.SelectionBackColor = System.Drawing.Color.Black
        a7a2.SelectionForeColor = System.Drawing.Color.White
        a7a2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        a7a3.Font = New System.Drawing.Font("Segoe WP Light", 10.0!)
        a7a3.ForeColor = System.Drawing.Color.Gray
        a7a3.SelectionBackColor = System.Drawing.Color.Black
        a7a3.SelectionForeColor = System.Drawing.Color.White
        a7a3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        a7a2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        a7a4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        a7a4.BackColor = System.Drawing.Color.Black
        a7a4.Font = New System.Drawing.Font("Segoe WP Light", 10.0!)
        a7a4.ForeColor = System.Drawing.Color.White
        a7a4.SelectionBackColor = System.Drawing.Color.Black
        a7a4.SelectionForeColor = System.Drawing.Color.White
        a7a5.BackColor = System.Drawing.Color.White
        a7a5.ForeColor = System.Drawing.Color.Black
        a7a5.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        a7a5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgw.AllowUserToAddRows = False
        Me.dgw.AllowUserToDeleteRows = False
        Me.dgw.AllowUserToResizeColumns = False
        Me.dgw.AllowUserToResizeRows = False
        Me.dgw.AlternatingRowsDefaultCellStyle = a7a1
        Me.dgw.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgw.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.dgw.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgw.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgw.ColumnHeadersDefaultCellStyle = a7a2
        Me.dgw.ColumnHeadersHeight = 24
        Me.dgw.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgw.DefaultCellStyle = a7a3
        Me.dgw.EnableHeadersVisualStyles = False
        Me.dgw.GridColor = System.Drawing.Color.White
        Me.dgw.MultiSelect = False
        Me.dgw.Name = "dgw"
        Me.dgw.ReadOnly = True
        Me.dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgw.RowHeadersDefaultCellStyle = a7a4
        Me.dgw.RowHeadersVisible = False
        Me.dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.dgw.RowsDefaultCellStyle = a7a5
        Me.dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column4, Me.Column1, Me.Column6, Me.Column2, Me.Column3, Me.Column7, Me.Column5})
        Me.dgw.Location = New System.Drawing.Point(4, 391)
        Me.dgw.Size = New System.Drawing.Size(639, 253)
        Me.dgw.TabIndex = 1
        '
        'Column4
        '
        Me.Column4.HeaderText = "Pizza ID"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Visible = False
        '
        'Column1
        '
        Me.Column1.HeaderText = "اسم البيتزا"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 190
        '
        'Column6
        '
        Me.Column6.HeaderText = "الوصف"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.HeaderText = "الحجم"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 120
        '
        'Column3
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column3.HeaderText = "السعر"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column7
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Column7.DefaultCellStyle = DataGridViewCellStyle4
        Me.Column7.HeaderText = "الخصم"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "BackColor"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightSeaGreen
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(4, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(551, 28)
        Me.Panel2.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(236, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "بيتزا ماستر"
        '
        'txPizzaID
        '
        Me.txPizzaID.Location = New System.Drawing.Point(212, 349)
        Me.txPizzaID.Name = "txPizzaID"
        Me.txPizzaID.Size = New System.Drawing.Size(40, 20)
        Me.txPizzaID.TabIndex = 4
        Me.txPizzaID.Visible = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(255, 352)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(39, 13)
        Me.lblUser.TabIndex = 5
        Me.lblUser.Text = "Label8"
        Me.lblUser.Visible = False
        '
        'frmPizzaMaster
        '
        Me.AcceptButton = Me.btnSave
        Me.BackColor = System.Drawing.Color.Orange
        Me.ClientSize = New System.Drawing.Size(659, 660)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPizzaMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel

    ' Token: 0x170000B2 RID: 178
    ' (get) Token: 0x06000130 RID: 304 RVA: 0x0000B2D2 File Offset: 0x000094D2
    ' (set) Token: 0x06000131 RID: 305 RVA: 0x0000B2DC File Offset: 0x000094DC
    Friend WithEvents Label3 As System.Windows.Forms.Label

    ' Token: 0x170000B3 RID: 179
    ' (get) Token: 0x06000132 RID: 306 RVA: 0x0000B2E5 File Offset: 0x000094E5
    ' (set) Token: 0x06000133 RID: 307 RVA: 0x0000B2F0 File Offset: 0x000094F0
    Friend WithEvents txtPizzaName As System.Windows.Forms.TextBox
    ' (get) Token: 0x06000134 RID: 308 RVA: 0x0000B333 File Offset: 0x00009533
    ' (set) Token: 0x06000135 RID: 309 RVA: 0x0000B340 File Offset: 0x00009540
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    ' Token: 0x170000B5 RID: 181
    ' (get) Token: 0x06000136 RID: 310 RVA: 0x0000B383 File Offset: 0x00009583
    ' (set) Token: 0x06000137 RID: 311 RVA: 0x0000B390 File Offset: 0x00009590
    Friend WithEvents btnClose As System.Windows.Forms.Button
    ' (get) Token: 0x06000138 RID: 312 RVA: 0x0000B3D3 File Offset: 0x000095D3
    ' (set) Token: 0x06000139 RID: 313 RVA: 0x0000B3E0 File Offset: 0x000095E0
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    ' Token: 0x170000B7 RID: 183
    ' (get) Token: 0x0600013A RID: 314 RVA: 0x0000B423 File Offset: 0x00009623
    ' (set) Token: 0x0600013B RID: 315 RVA: 0x0000B430 File Offset: 0x00009630
    Friend WithEvents btnSave As System.Windows.Forms.Button
    ' Token: 0x170000B8 RID: 184
    ' (get) Token: 0x0600013C RID: 316 RVA: 0x0000B473 File Offset: 0x00009673
    ' (set) Token: 0x0600013D RID: 317 RVA: 0x0000B480 File Offset: 0x00009680
    Friend WithEvents btnNew As System.Windows.Forms.Button
    ' (get) Token: 0x0600013E RID: 318 RVA: 0x0000B4C3 File Offset: 0x000096C3
    ' (set) Token: 0x0600013F RID: 319 RVA: 0x0000B4D0 File Offset: 0x000096D0
    Friend WithEvents dgw As System.Windows.Forms.DataGridView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel

    ' Token: 0x170000BB RID: 187
    ' (get) Token: 0x06000142 RID: 322 RVA: 0x0000B541 File Offset: 0x00009741
    ' (set) Token: 0x06000143 RID: 323 RVA: 0x0000B54B File Offset: 0x0000974B
    Friend WithEvents Label1 As System.Windows.Forms.Label

    ' Token: 0x170000BC RID: 188
    ' (get) Token: 0x06000144 RID: 324 RVA: 0x0000B554 File Offset: 0x00009754
    ' (set) Token: 0x06000145 RID: 325 RVA: 0x0000B560 File Offset: 0x00009760
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label

    ' Token: 0x170000BE RID: 190
    ' (get) Token: 0x06000148 RID: 328 RVA: 0x0000B5B6 File Offset: 0x000097B6
    ' (set) Token: 0x06000149 RID: 329 RVA: 0x0000B5C0 File Offset: 0x000097C0
    Friend WithEvents Label2 As System.Windows.Forms.Label

    ' Token: 0x170000BF RID: 191
    ' (get) Token: 0x0600014A RID: 330 RVA: 0x0000B5C9 File Offset: 0x000097C9
    ' (set) Token: 0x0600014B RID: 331 RVA: 0x0000B5D3 File Offset: 0x000097D3
    Friend WithEvents txPizzaID As System.Windows.Forms.TextBox

    ' Token: 0x170000C0 RID: 192
    ' (get) Token: 0x0600014C RID: 332 RVA: 0x0000B5DC File Offset: 0x000097DC
    ' (set) Token: 0x0600014D RID: 333 RVA: 0x0000B5E6 File Offset: 0x000097E6
    Friend WithEvents lblUser As System.Windows.Forms.Label

    ' Token: 0x170000C1 RID: 193
    ' (get) Token: 0x0600014E RID: 334 RVA: 0x0000B5EF File Offset: 0x000097EF
    ' (set) Token: 0x0600014F RID: 335 RVA: 0x0000B5FC File Offset: 0x000097FC
    Friend WithEvents txtSearchByPizza As System.Windows.Forms.TextBox
    Friend WithEvents cmbPizzaSize As System.Windows.Forms.ComboBox

    ' Token: 0x170000C3 RID: 195
    ' (get) Token: 0x06000152 RID: 338 RVA: 0x0000B652 File Offset: 0x00009852
    ' (set) Token: 0x06000153 RID: 339 RVA: 0x0000B65C File Offset: 0x0000985C
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x170000C4 RID: 196
    ' (get) Token: 0x06000154 RID: 340 RVA: 0x0000B665 File Offset: 0x00009865
    ' (set) Token: 0x06000155 RID: 341 RVA: 0x0000B66F File Offset: 0x0000986F
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox

    ' Token: 0x170000C5 RID: 197
    ' (get) Token: 0x06000156 RID: 342 RVA: 0x0000B678 File Offset: 0x00009878
    ' (set) Token: 0x06000157 RID: 343 RVA: 0x0000B682 File Offset: 0x00009882
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x170000C6 RID: 198
    ' (get) Token: 0x06000158 RID: 344 RVA: 0x0000B68B File Offset: 0x0000988B
    ' (set) Token: 0x06000159 RID: 345 RVA: 0x0000B698 File Offset: 0x00009898
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents btnUIColor As System.Windows.Forms.Button

    ' Token: 0x170000C8 RID: 200
    ' (get) Token: 0x0600015C RID: 348 RVA: 0x0000B6EE File Offset: 0x000098EE
    ' (set) Token: 0x0600015D RID: 349 RVA: 0x0000B6F8 File Offset: 0x000098F8
    Friend WithEvents ColorDialog1 As System.Windows.Forms.ColorDialog

    ' Token: 0x170000C9 RID: 201
    ' (get) Token: 0x0600015E RID: 350 RVA: 0x0000B701 File Offset: 0x00009901
    ' (set) Token: 0x0600015F RID: 351 RVA: 0x0000B70B File Offset: 0x0000990B
    Friend WithEvents Label5 As System.Windows.Forms.Label

    ' Token: 0x170000CA RID: 202
    ' (get) Token: 0x06000160 RID: 352 RVA: 0x0000B714 File Offset: 0x00009914
    ' (set) Token: 0x06000161 RID: 353 RVA: 0x0000B71E File Offset: 0x0000991E
    Friend WithEvents txtDescription As System.Windows.Forms.RichTextBox

    ' Token: 0x170000CB RID: 203
    ' (get) Token: 0x06000162 RID: 354 RVA: 0x0000B727 File Offset: 0x00009927
    ' (set) Token: 0x06000163 RID: 355 RVA: 0x0000B731 File Offset: 0x00009931
    Friend WithEvents Label6 As System.Windows.Forms.Label

    ' Token: 0x170000CC RID: 204
    ' (get) Token: 0x06000164 RID: 356 RVA: 0x0000B73A File Offset: 0x0000993A
    ' (set) Token: 0x06000165 RID: 357 RVA: 0x0000B744 File Offset: 0x00009944
    Friend WithEvents txtDiscountPer As System.Windows.Forms.TextBox
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x170000CE RID: 206
    ' (get) Token: 0x06000168 RID: 360 RVA: 0x0000B79A File Offset: 0x0000999A
    ' (set) Token: 0x06000169 RID: 361 RVA: 0x0000B7A4 File Offset: 0x000099A4

    ' Token: 0x170000CF RID: 207
    ' (get) Token: 0x0600016A RID: 362 RVA: 0x0000B7AD File Offset: 0x000099AD
    ' (set) Token: 0x0600016B RID: 363 RVA: 0x0000B7B7 File Offset: 0x000099B7

    ' Token: 0x170000D0 RID: 208
    ' (get) Token: 0x0600016C RID: 364 RVA: 0x0000B7C0 File Offset: 0x000099C0
    ' (set) Token: 0x0600016D RID: 365 RVA: 0x0000B7CA File Offset: 0x000099CA

    ' Token: 0x170000D1 RID: 209
    ' (get) Token: 0x0600016E RID: 366 RVA: 0x0000B7D3 File Offset: 0x000099D3
    ' (set) Token: 0x0600016F RID: 367 RVA: 0x0000B7DD File Offset: 0x000099DD

    ' Token: 0x170000D2 RID: 210
    ' (get) Token: 0x06000170 RID: 368 RVA: 0x0000B7E6 File Offset: 0x000099E6
    ' (set) Token: 0x06000171 RID: 369 RVA: 0x0000B7F0 File Offset: 0x000099F0

    ' Token: 0x170000D3 RID: 211
    ' (get) Token: 0x06000172 RID: 370 RVA: 0x0000B7F9 File Offset: 0x000099F9
    ' (set) Token: 0x06000173 RID: 371 RVA: 0x0000B803 File Offset: 0x00009A03
End Class
