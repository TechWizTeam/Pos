Imports System.ComponentModel
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPizzaToppings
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.btnUIColor = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtToppingName = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtRate = New System.Windows.Forms.TextBox()
        Me.cmbPizzaSize = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtSearchByTopping = New System.Windows.Forms.TextBox()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtToppingID = New System.Windows.Forms.TextBox()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.Panel1.Controls.Add(Me.txtToppingID)
        Me.Panel1.Controls.Add(Me.lblUser)
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(549, 653)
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
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.LinkLabel1)
        Me.GroupBox2.Controls.Add(Me.btnUIColor)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtToppingName)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtRate)
        Me.GroupBox2.Controls.Add(Me.cmbPizzaSize)
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(4, 38)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(432, 165)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "بيانات الاضافة"
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(124, 130)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(64, 15)
        Me.LinkLabel1.TabIndex = 4
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "اختيار اللون "
        '
        'btnUIColor
        '
        Me.btnUIColor.BackColor = System.Drawing.Color.Gainsboro
        Me.btnUIColor.Location = New System.Drawing.Point(9, 122)
        Me.btnUIColor.Name = "btnUIColor"
        Me.btnUIColor.Size = New System.Drawing.Size(106, 31)
        Me.btnUIColor.TabIndex = 3
        Me.btnUIColor.Text = "لون الزر"
        Me.btnUIColor.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 15)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "اسم الاضافة : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(66, 15)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "حجم البيتزا : "
        '
        'txtToppingName
        '
        Me.txtToppingName.BackColor = System.Drawing.Color.White
        Me.txtToppingName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToppingName.Location = New System.Drawing.Point(125, 23)
        Me.txtToppingName.Name = "txtToppingName"
        Me.txtToppingName.Size = New System.Drawing.Size(285, 23)
        Me.txtToppingName.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 83)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "السعر : "
        '
        'txtRate
        '
        Me.txtRate.BackColor = System.Drawing.Color.White
        Me.txtRate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate.Location = New System.Drawing.Point(125, 83)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(98, 23)
        Me.txtRate.TabIndex = 2
        Me.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbPizzaSize
        '
        Me.cmbPizzaSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPizzaSize.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPizzaSize.FormattingEnabled = True
        Me.cmbPizzaSize.Location = New System.Drawing.Point(125, 51)
        Me.cmbPizzaSize.Name = "cmbPizzaSize"
        Me.cmbPizzaSize.Size = New System.Drawing.Size(165, 23)
        Me.cmbPizzaSize.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtSearchByTopping)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 209)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(202, 68)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "بحث بحسب اسم الاضافة :"
        '
        'txtSearchByTopping
        '
        Me.txtSearchByTopping.BackColor = System.Drawing.Color.White
        Me.txtSearchByTopping.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchByTopping.Location = New System.Drawing.Point(22, 29)
        Me.txtSearchByTopping.Name = "txtSearchByTopping"
        Me.txtSearchByTopping.Size = New System.Drawing.Size(172, 23)
        Me.txtSearchByTopping.TabIndex = 0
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
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column4, Me.Column1, Me.Column2, Me.Column3, Me.Column5})
        Me.dgw.Location = New System.Drawing.Point(4, 283)
        Me.dgw.Size = New System.Drawing.Size(538, 361)
        Me.dgw.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightSeaGreen
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(4, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(449, 28)
        Me.Panel2.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(167, 2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "إضافات البيتزا"
        '
        'txtToppingID
        '
        Me.txtToppingID.Location = New System.Drawing.Point(212, 238)
        Me.txtToppingID.Name = "txtToppingID"
        Me.txtToppingID.Size = New System.Drawing.Size(40, 20)
        Me.txtToppingID.TabIndex = 4
        Me.txtToppingID.Visible = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(267, 241)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(39, 13)
        Me.lblUser.TabIndex = 5
        Me.lblUser.Text = "Label8"
        Me.lblUser.Visible = False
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
        Me.btnUpdate.Image = Global.ProFy_RPOS.My.Resources.Resources.btnUpdate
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
        'btnClose
        '
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.ProFy_RPOS.My.Resources.Resources.btnClose
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(459, 3)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(82, 37)
        Me.btnClose.TabIndex = 4
        Me.btnClose.Text = "اغلاق"
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'Column4
        '
        Me.Column4.HeaderText = "كود الاضافة"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Visible = False
        '
        'Column1
        '
        Me.Column1.HeaderText = "اسم الاضافة"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 290
        '
        'Column2
        '
        Me.Column2.HeaderText = "حجم البيتزا"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 120
        '
        'Column3
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column3.HeaderText = "السعر"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "لون الزر"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Visible = False
        '
        'frmPizzaToppings
        '
        Me.AcceptButton = Me.btnSave
        Me.BackColor = System.Drawing.Color.Orange
        Me.ClientSize = New System.Drawing.Size(557, 660)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPizzaToppings"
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

    ' Token: 0x170000FE RID: 254
    ' (get) Token: 0x060001F8 RID: 504 RVA: 0x0001299C File Offset: 0x00010B9C
    ' (set) Token: 0x060001F9 RID: 505 RVA: 0x000129A6 File Offset: 0x00010BA6
    Friend WithEvents Label3 As System.Windows.Forms.Label

    ' Token: 0x170000FF RID: 255
    ' (get) Token: 0x060001FA RID: 506 RVA: 0x000129AF File Offset: 0x00010BAF
    ' (set) Token: 0x060001FB RID: 507 RVA: 0x000129BC File Offset: 0x00010BBC
    Friend WithEvents txtToppingName As System.Windows.Forms.TextBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnNew As System.Windows.Forms.Button
    Friend WithEvents dgw As System.Windows.Forms.DataGridView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel

    ' Token: 0x17000107 RID: 263
    ' (get) Token: 0x0600020A RID: 522 RVA: 0x00012C0D File Offset: 0x00010E0D
    ' (set) Token: 0x0600020B RID: 523 RVA: 0x00012C17 File Offset: 0x00010E17
    Friend WithEvents Label1 As System.Windows.Forms.Label

    ' Token: 0x17000108 RID: 264
    ' (get) Token: 0x0600020C RID: 524 RVA: 0x00012C20 File Offset: 0x00010E20
    ' (set) Token: 0x0600020D RID: 525 RVA: 0x00012C2C File Offset: 0x00010E2C
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label

    ' Token: 0x1700010A RID: 266
    ' (get) Token: 0x06000210 RID: 528 RVA: 0x00012C82 File Offset: 0x00010E82
    ' (set) Token: 0x06000211 RID: 529 RVA: 0x00012C8C File Offset: 0x00010E8C
    Friend WithEvents Label2 As System.Windows.Forms.Label

    ' Token: 0x1700010B RID: 267
    ' (get) Token: 0x06000212 RID: 530 RVA: 0x00012C95 File Offset: 0x00010E95
    ' (set) Token: 0x06000213 RID: 531 RVA: 0x00012C9F File Offset: 0x00010E9F
    Friend WithEvents txtToppingID As System.Windows.Forms.TextBox

    ' Token: 0x1700010C RID: 268
    ' (get) Token: 0x06000214 RID: 532 RVA: 0x00012CA8 File Offset: 0x00010EA8
    ' (set) Token: 0x06000215 RID: 533 RVA: 0x00012CB2 File Offset: 0x00010EB2
    Friend WithEvents lblUser As System.Windows.Forms.Label

    ' Token: 0x1700010D RID: 269
    ' (get) Token: 0x06000216 RID: 534 RVA: 0x00012CBB File Offset: 0x00010EBB
    ' (set) Token: 0x06000217 RID: 535 RVA: 0x00012CC8 File Offset: 0x00010EC8
    Friend WithEvents txtSearchByTopping As System.Windows.Forms.TextBox
    Friend WithEvents cmbPizzaSize As System.Windows.Forms.ComboBox

    ' Token: 0x1700010F RID: 271
    ' (get) Token: 0x0600021A RID: 538 RVA: 0x00012D1E File Offset: 0x00010F1E
    ' (set) Token: 0x0600021B RID: 539 RVA: 0x00012D28 File Offset: 0x00010F28
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x17000110 RID: 272
    ' (get) Token: 0x0600021C RID: 540 RVA: 0x00012D31 File Offset: 0x00010F31
    ' (set) Token: 0x0600021D RID: 541 RVA: 0x00012D3B File Offset: 0x00010F3B
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox

    ' Token: 0x17000111 RID: 273
    ' (get) Token: 0x0600021E RID: 542 RVA: 0x00012D44 File Offset: 0x00010F44
    ' (set) Token: 0x0600021F RID: 543 RVA: 0x00012D4E File Offset: 0x00010F4E
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x17000112 RID: 274
    ' (get) Token: 0x06000220 RID: 544 RVA: 0x00012D57 File Offset: 0x00010F57
    ' (set) Token: 0x06000221 RID: 545 RVA: 0x00012D64 File Offset: 0x00010F64
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents btnUIColor As System.Windows.Forms.Button

    ' Token: 0x17000114 RID: 276
    ' (get) Token: 0x06000224 RID: 548 RVA: 0x00012DBA File Offset: 0x00010FBA
    ' (set) Token: 0x06000225 RID: 549 RVA: 0x00012DC4 File Offset: 0x00010FC4
    Friend WithEvents ColorDialog1 As System.Windows.Forms.ColorDialog
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17000115 RID: 277
    ' (get) Token: 0x06000226 RID: 550 RVA: 0x00012DCD File Offset: 0x00010FCD
    ' (set) Token: 0x06000227 RID: 551 RVA: 0x00012DD7 File Offset: 0x00010FD7

    ' Token: 0x17000116 RID: 278
    ' (get) Token: 0x06000228 RID: 552 RVA: 0x00012DE0 File Offset: 0x00010FE0
    ' (set) Token: 0x06000229 RID: 553 RVA: 0x00012DEA File Offset: 0x00010FEA

    ' Token: 0x17000117 RID: 279
    ' (get) Token: 0x0600022A RID: 554 RVA: 0x00012DF3 File Offset: 0x00010FF3
    ' (set) Token: 0x0600022B RID: 555 RVA: 0x00012DFD File Offset: 0x00010FFD

    ' Token: 0x17000118 RID: 280
    ' (get) Token: 0x0600022C RID: 556 RVA: 0x00012E06 File Offset: 0x00011006
    ' (set) Token: 0x0600022D RID: 557 RVA: 0x00012E10 File Offset: 0x00011010

    ' Token: 0x17000119 RID: 281
    ' (get) Token: 0x0600022E RID: 558 RVA: 0x00012E19 File Offset: 0x00011019
    ' (set) Token: 0x0600022F RID: 559 RVA: 0x00012E23 File Offset: 0x00011023
End Class
