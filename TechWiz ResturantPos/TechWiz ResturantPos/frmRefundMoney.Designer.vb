Imports System.ComponentModel

Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRefundMoney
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Button2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtSearchByMemberName = New System.Windows.Forms.TextBox()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnNew = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnGetData = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.txtMemberName = New System.Windows.Forms.TextBox()
        Me.txtMemberID = New System.Windows.Forms.TextBox()
        Me.dtpEntryDate = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Panel1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.dgw)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(4, 82)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(896, 455)
        Me.Panel1.TabIndex = 2
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox4.Controls.Add(Me.Button2)
        Me.GroupBox4.Controls.Add(Me.txtSearchByMemberName)
        Me.GroupBox4.Controls.Add(Me.Button1)
        Me.GroupBox4.ForeColor = System.Drawing.Color.White
        Me.GroupBox4.Location = New System.Drawing.Point(345, 12)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(385, 60)
        Me.GroupBox4.TabIndex = 297
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "البحث بأسم العضو"
        '
        'Button2
        '
        Me.Button2.Animated = True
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
        Me.Button2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.microsoft_excel_96px1
        Me.Button2.HoverState.Parent = Me.Button2
        Me.Button2.Image = Global.ProFy_RPOS.My.Resources.Resources.microsoft_excel_96px
        Me.Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button2.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button2.Location = New System.Drawing.Point(270, 15)
        Me.Button2.Name = "Button2"
        Me.Button2.ShadowDecoration.Parent = Me.Button2
        Me.Button2.Size = New System.Drawing.Size(106, 38)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "تصدير اكسل"
        Me.Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtSearchByMemberName
        '
        Me.txtSearchByMemberName.Location = New System.Drawing.Point(20, 24)
        Me.txtSearchByMemberName.Name = "txtSearchByMemberName"
        Me.txtSearchByMemberName.Size = New System.Drawing.Size(154, 23)
        Me.txtSearchByMemberName.TabIndex = 0
        '
        'Button1
        '
        Me.Button1.Animated = True
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.CheckedState.Parent = Me.Button1
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.CustomImages.Parent = Me.Button1
        Me.Button1.FillColor = System.Drawing.Color.White
        Me.Button1.FillColor2 = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px1
        Me.Button1.HoverState.Parent = Me.Button1
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(190, 15)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(74, 38)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "بحث"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnNew)
        Me.GroupBox1.Controls.Add(Me.btnGetData)
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.btnUpdate)
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Location = New System.Drawing.Point(757, 1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(133, 252)
        Me.GroupBox1.TabIndex = 296
        Me.GroupBox1.TabStop = False
        '
        'btnNew
        '
        Me.btnNew.Animated = True
        Me.btnNew.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew.BorderRadius = 10
        Me.btnNew.BorderThickness = 1
        Me.btnNew.CheckedState.Parent = Me.btnNew
        Me.btnNew.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNew.CustomImages.Parent = Me.btnNew
        Me.btnNew.FillColor = System.Drawing.Color.White
        Me.btnNew.FillColor2 = System.Drawing.Color.White
        Me.btnNew.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNew.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNew.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNew.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNew.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.new_96px
        Me.btnNew.HoverState.Parent = Me.btnNew
        Me.btnNew.Image = Global.ProFy_RPOS.My.Resources.Resources.new_96px1
        Me.btnNew.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNew.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNew.Location = New System.Drawing.Point(27, 15)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.ShadowDecoration.Parent = Me.btnNew
        Me.btnNew.Size = New System.Drawing.Size(90, 41)
        Me.btnNew.TabIndex = 0
        Me.btnNew.Text = "جديد"
        Me.btnNew.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnGetData
        '
        Me.btnGetData.Animated = True
        Me.btnGetData.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData.BorderRadius = 10
        Me.btnGetData.BorderThickness = 1
        Me.btnGetData.CheckedState.Parent = Me.btnGetData
        Me.btnGetData.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGetData.CustomImages.Parent = Me.btnGetData
        Me.btnGetData.FillColor = System.Drawing.Color.White
        Me.btnGetData.FillColor2 = System.Drawing.Color.White
        Me.btnGetData.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGetData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnGetData.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnGetData.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnGetData.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px1
        Me.btnGetData.HoverState.Parent = Me.btnGetData
        Me.btnGetData.Image = Global.ProFy_RPOS.My.Resources.Resources.data_recovery_96px
        Me.btnGetData.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnGetData.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnGetData.Location = New System.Drawing.Point(6, 205)
        Me.btnGetData.Name = "btnGetData"
        Me.btnGetData.ShadowDecoration.Parent = Me.btnGetData
        Me.btnGetData.Size = New System.Drawing.Size(121, 41)
        Me.btnGetData.TabIndex = 4
        Me.btnGetData.Text = "سجلات سابقة"
        Me.btnGetData.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnSave
        '
        Me.btnSave.Animated = True
        Me.btnSave.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave.BorderRadius = 10
        Me.btnSave.BorderThickness = 1
        Me.btnSave.CheckedState.Parent = Me.btnSave
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.CustomImages.Parent = Me.btnSave
        Me.btnSave.FillColor = System.Drawing.Color.White
        Me.btnSave.FillColor2 = System.Drawing.Color.White
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnSave.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnSave.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px1
        Me.btnSave.HoverState.Parent = Me.btnSave
        Me.btnSave.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px
        Me.btnSave.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSave.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnSave.Location = New System.Drawing.Point(27, 65)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.ShadowDecoration.Parent = Me.btnSave
        Me.btnSave.Size = New System.Drawing.Size(90, 41)
        Me.btnSave.TabIndex = 1
        Me.btnSave.Text = "حفظ"
        Me.btnSave.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnUpdate
        '
        Me.btnUpdate.Animated = True
        Me.btnUpdate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnUpdate.BorderRadius = 10
        Me.btnUpdate.BorderThickness = 1
        Me.btnUpdate.CheckedState.Parent = Me.btnUpdate
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.CustomImages.Parent = Me.btnUpdate
        Me.btnUpdate.Enabled = False
        Me.btnUpdate.FillColor = System.Drawing.Color.White
        Me.btnUpdate.FillColor2 = System.Drawing.Color.White
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnUpdate.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnUpdate.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnUpdate.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnUpdate.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.update_96px
        Me.btnUpdate.HoverState.Parent = Me.btnUpdate
        Me.btnUpdate.Image = Global.ProFy_RPOS.My.Resources.Resources.update_96px1
        Me.btnUpdate.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnUpdate.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnUpdate.Location = New System.Drawing.Point(27, 111)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.ShadowDecoration.Parent = Me.btnUpdate
        Me.btnUpdate.Size = New System.Drawing.Size(90, 41)
        Me.btnUpdate.TabIndex = 2
        Me.btnUpdate.Text = "تعديل"
        Me.btnUpdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDelete
        '
        Me.btnDelete.Animated = True
        Me.btnDelete.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete.BorderRadius = 10
        Me.btnDelete.BorderThickness = 1
        Me.btnDelete.CheckedState.Parent = Me.btnDelete
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.CustomImages.Parent = Me.btnDelete
        Me.btnDelete.Enabled = False
        Me.btnDelete.FillColor = System.Drawing.Color.White
        Me.btnDelete.FillColor2 = System.Drawing.Color.White
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDelete.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDelete.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDelete.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.delete_trash_96px
        Me.btnDelete.HoverState.Parent = Me.btnDelete
        Me.btnDelete.Image = Global.ProFy_RPOS.My.Resources.Resources.delete_trash_96px1
        Me.btnDelete.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDelete.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnDelete.Location = New System.Drawing.Point(27, 158)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.ShadowDecoration.Parent = Me.btnDelete
        Me.btnDelete.Size = New System.Drawing.Size(90, 41)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'dgw
        '
        Me.dgw.AllowUserToAddRows = False
        Me.dgw.AllowUserToDeleteRows = False
        Me.dgw.AllowUserToResizeColumns = False
        Me.dgw.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgw.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgw.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.dgw.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgw.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgw.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgw.ColumnHeadersHeight = 24
        Me.dgw.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column2, Me.Column3, Me.Column4})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgw.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgw.EnableHeadersVisualStyles = False
        Me.dgw.GridColor = System.Drawing.Color.White
        Me.dgw.Location = New System.Drawing.Point(345, 78)
        Me.dgw.MultiSelect = False
        Me.dgw.Name = "dgw"
        Me.dgw.ReadOnly = True
        Me.dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgw.RowHeadersVisible = False
        Me.dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgw.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgw.Size = New System.Drawing.Size(385, 371)
        Me.dgw.TabIndex = 295
        '
        'Column2
        '
        Me.Column2.HeaderText = "رقم العضو"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.HeaderText = "اسم العضو"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Column4.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column4.HeaderText = "الرصيد"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.txtAmount)
        Me.GroupBox2.Controls.Add(Me.lblUser)
        Me.GroupBox2.Controls.Add(Me.txtMemberName)
        Me.GroupBox2.Controls.Add(Me.txtMemberID)
        Me.GroupBox2.Controls.Add(Me.dtpEntryDate)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(5, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(334, 131)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "ادخال"
        '
        'txtAmount
        '
        Me.txtAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(95, 97)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(78, 21)
        Me.txtAmount.TabIndex = 3
        Me.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(274, 25)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(39, 13)
        Me.lblUser.TabIndex = 293
        Me.lblUser.Text = "Label8"
        Me.lblUser.Visible = False
        '
        'txtMemberName
        '
        Me.txtMemberName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMemberName.Location = New System.Drawing.Point(95, 70)
        Me.txtMemberName.Name = "txtMemberName"
        Me.txtMemberName.ReadOnly = True
        Me.txtMemberName.Size = New System.Drawing.Size(218, 21)
        Me.txtMemberName.TabIndex = 2
        '
        'txtMemberID
        '
        Me.txtMemberID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMemberID.Location = New System.Drawing.Point(95, 44)
        Me.txtMemberID.Name = "txtMemberID"
        Me.txtMemberID.ReadOnly = True
        Me.txtMemberID.Size = New System.Drawing.Size(115, 21)
        Me.txtMemberID.TabIndex = 1
        '
        'dtpEntryDate
        '
        Me.dtpEntryDate.CalendarFont = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEntryDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpEntryDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEntryDate.Location = New System.Drawing.Point(95, 17)
        Me.dtpEntryDate.Name = "dtpEntryDate"
        Me.dtpEntryDate.Size = New System.Drawing.Size(115, 21)
        Me.dtpEntryDate.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(13, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "اسم العضو :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 44)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "رقم العضو :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(13, 97)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "المبلغ :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "التاريخ :"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.YellowGreen
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.txtID)
        Me.Panel2.Location = New System.Drawing.Point(3, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(10, 10)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(322, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(203, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "حساب الأعضاء(اعادة شحن)"
        '
        'txtID
        '
        Me.txtID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtID.Location = New System.Drawing.Point(181, 8)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(71, 20)
        Me.txtID.TabIndex = 292
        Me.txtID.Visible = False
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(870, 3)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 355
        '
        'frmRefundMoney
        '
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(903, 535)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmRefundMoney"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "حساب الأعضاء(اعادة شحن)"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel

    ' Token: 0x1700061A RID: 1562
    ' (get) Token: 0x060012D2 RID: 4818 RVA: 0x00107636 File Offset: 0x00105836
    ' (set) Token: 0x060012D3 RID: 4819 RVA: 0x00107640 File Offset: 0x00105840
    Friend WithEvents Panel2 As System.Windows.Forms.Panel

    ' Token: 0x1700061B RID: 1563
    ' (get) Token: 0x060012D4 RID: 4820 RVA: 0x00107649 File Offset: 0x00105849
    ' (set) Token: 0x060012D5 RID: 4821 RVA: 0x00107653 File Offset: 0x00105853
    Friend WithEvents Label1 As System.Windows.Forms.Label

    ' Token: 0x1700061C RID: 1564
    ' (get) Token: 0x060012D6 RID: 4822 RVA: 0x0010765C File Offset: 0x0010585C
    ' (set) Token: 0x060012D7 RID: 4823 RVA: 0x00107668 File Offset: 0x00105868
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnNew As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

    ' Token: 0x17000622 RID: 1570
    ' (get) Token: 0x060012E2 RID: 4834 RVA: 0x001077FE File Offset: 0x001059FE
    ' (set) Token: 0x060012E3 RID: 4835 RVA: 0x00107808 File Offset: 0x00105A08
    Friend WithEvents txtID As System.Windows.Forms.TextBox

    ' Token: 0x17000623 RID: 1571
    ' (get) Token: 0x060012E4 RID: 4836 RVA: 0x00107811 File Offset: 0x00105A11
    ' (set) Token: 0x060012E5 RID: 4837 RVA: 0x0010781B File Offset: 0x00105A1B
    Friend WithEvents lblUser As System.Windows.Forms.Label

    ' Token: 0x17000624 RID: 1572
    ' (get) Token: 0x060012E6 RID: 4838 RVA: 0x00107824 File Offset: 0x00105A24
    ' (set) Token: 0x060012E7 RID: 4839 RVA: 0x0010782E File Offset: 0x00105A2E
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x17000625 RID: 1573
    ' (get) Token: 0x060012E8 RID: 4840 RVA: 0x00107837 File Offset: 0x00105A37
    ' (set) Token: 0x060012E9 RID: 4841 RVA: 0x00107844 File Offset: 0x00105A44
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents txtMemberName As System.Windows.Forms.TextBox

    ' Token: 0x17000627 RID: 1575
    ' (get) Token: 0x060012EC RID: 4844 RVA: 0x0010789A File Offset: 0x00105A9A
    ' (set) Token: 0x060012ED RID: 4845 RVA: 0x001078A4 File Offset: 0x00105AA4
    Friend WithEvents txtMemberID As System.Windows.Forms.TextBox

    ' Token: 0x17000628 RID: 1576
    ' (get) Token: 0x060012EE RID: 4846 RVA: 0x001078AD File Offset: 0x00105AAD
    ' (set) Token: 0x060012EF RID: 4847 RVA: 0x001078B7 File Offset: 0x00105AB7
    Friend WithEvents dtpEntryDate As System.Windows.Forms.DateTimePicker

    ' Token: 0x17000629 RID: 1577
    ' (get) Token: 0x060012F0 RID: 4848 RVA: 0x001078C0 File Offset: 0x00105AC0
    ' (set) Token: 0x060012F1 RID: 4849 RVA: 0x001078CA File Offset: 0x00105ACA
    Friend WithEvents Label2 As System.Windows.Forms.Label

    ' Token: 0x1700062A RID: 1578
    ' (get) Token: 0x060012F2 RID: 4850 RVA: 0x001078D3 File Offset: 0x00105AD3
    ' (set) Token: 0x060012F3 RID: 4851 RVA: 0x001078DD File Offset: 0x00105ADD
    Friend WithEvents Label5 As System.Windows.Forms.Label

    ' Token: 0x1700062B RID: 1579
    ' (get) Token: 0x060012F4 RID: 4852 RVA: 0x001078E6 File Offset: 0x00105AE6
    ' (set) Token: 0x060012F5 RID: 4853 RVA: 0x001078F0 File Offset: 0x00105AF0
    Friend WithEvents Label4 As System.Windows.Forms.Label

    ' Token: 0x1700062C RID: 1580
    ' (get) Token: 0x060012F6 RID: 4854 RVA: 0x001078F9 File Offset: 0x00105AF9
    ' (set) Token: 0x060012F7 RID: 4855 RVA: 0x00107903 File Offset: 0x00105B03
    Friend WithEvents Label3 As System.Windows.Forms.Label

    ' Token: 0x1700062D RID: 1581
    ' (get) Token: 0x060012F8 RID: 4856 RVA: 0x0010790C File Offset: 0x00105B0C
    ' (set) Token: 0x060012F9 RID: 4857 RVA: 0x00107918 File Offset: 0x00105B18
    Friend WithEvents btnGetData As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dgw As System.Windows.Forms.DataGridView

    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x17000630 RID: 1584
    ' (get) Token: 0x060012FE RID: 4862 RVA: 0x001079D9 File Offset: 0x00105BD9
    ' (set) Token: 0x060012FF RID: 4863 RVA: 0x001079E3 File Offset: 0x00105BE3
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox

    ' Token: 0x17000631 RID: 1585
    ' (get) Token: 0x06001300 RID: 4864 RVA: 0x001079EC File Offset: 0x00105BEC
    ' (set) Token: 0x06001301 RID: 4865 RVA: 0x001079F8 File Offset: 0x00105BF8
    Friend WithEvents Button2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtSearchByMemberName As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x17000635 RID: 1589
    ' (get) Token: 0x06001308 RID: 4872 RVA: 0x00107AEE File Offset: 0x00105CEE
    ' (set) Token: 0x06001309 RID: 4873 RVA: 0x00107AF8 File Offset: 0x00105CF8

    ' Token: 0x17000636 RID: 1590
    ' (get) Token: 0x0600130A RID: 4874 RVA: 0x00107B01 File Offset: 0x00105D01
    ' (set) Token: 0x0600130B RID: 4875 RVA: 0x00107B0B File Offset: 0x00105D0B
    Friend WithEvents txtSup_ID As System.Windows.Forms.TextBox

    ' Token: 0x17000D41 RID: 3393
    ' (get) Token: 0x060024BB RID: 9403 RVA: 0x00196AF1 File Offset: 0x00194CF1
    ' (set) Token: 0x060024BC RID: 9404 RVA: 0x00196AFB File Offset: 0x00194CFB
    Friend WithEvents txtST_ID As System.Windows.Forms.TextBox

    ' Token: 0x17000D42 RID: 3394
    ' (get) Token: 0x060024BD RID: 9405 RVA: 0x00196B04 File Offset: 0x00194D04
    ' (set) Token: 0x060024BE RID: 9406 RVA: 0x00196B0E File Offset: 0x00194D0E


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
    Friend WithEvents btnSelection As Guna.UI2.WinForms.Guna2GradientButton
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


    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox

    ' Token: 0x17000D57 RID: 3415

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
    Public Overridable Property btnRemove As Guna.UI2.WinForms.Guna2GradientButton
    ' Token: 0x17000D5E RID: 3422
    ' (get) Token: 0x060024F5 RID: 9461 RVA: 0x00196F4F File Offset: 0x0019514F
    ' (set) Token: 0x060024F6 RID: 9462 RVA: 0x00196F5C File Offset: 0x0019515C
    Public Overridable Property btnAdd As Guna.UI2.WinForms.Guna2GradientButton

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
		
    ' Token: 0x17000D63 RID: 3427
    ' (get) Token: 0x060024FF RID: 9471 RVA: 0x00197027 File Offset: 0x00195227
    ' (set) Token: 0x06002500 RID: 9472 RVA: 0x00197031 File Offset: 0x00195231
    Friend WithEvents lblUnit As System.Windows.Forms.Label

    ' Token: 0x17000D64 RID: 3428
    ' (get) Token: 0x06002501 RID: 9473 RVA: 0x0019703A File Offset: 0x0019523A
    ' (set) Token: 0x06002502 RID: 9474 RVA: 0x00197044 File Offset: 0x00195244
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17000D65 RID: 3429
    ' (get) Token: 0x06002503 RID: 9475 RVA: 0x0019704D File Offset: 0x0019524D
  
    ' Token: 0x17000D67 RID: 3431
    ' (get) Token: 0x06002507 RID: 9479 RVA: 0x00197073 File Offset: 0x00195273
    ' (set) Token: 0x06002508 RID: 9480 RVA: 0x0019707D File Offset: 0x0019527D

    ' Token: 0x17000D68 RID: 3432
    ' (get) Token: 0x06002509 RID: 9481 RVA: 0x00197086 File Offset: 0x00195286
    ' (set) Token: 0x0600250A RID: 9482 RVA: 0x00197090 File Offset: 0x00195290
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17000D69 RID: 3433
    ' (get) Token: 0x0600250B RID: 9483 RVA: 0x00197099 File Offset: 0x00195299
    ' (set) Token: 0x0600250C RID: 9484 RVA: 0x001970A3 File Offset: 0x001952A3
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17000D6A RID: 3434
    ' (get) Token: 0x0600250D RID: 9485 RVA: 0x001970AC File Offset: 0x001952AC
    ' (set) Token: 0x0600250E RID: 9486 RVA: 0x001970B6 File Offset: 0x001952B6
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn

    ' Token: 0x17000D6B RID: 3435
    ' (get) Token: 0x0600250F RID: 9487 RVA: 0x001970BF File Offset: 0x001952BF
    ' (set) Token: 0x06002510 RID: 9488 RVA: 0x001970C9 File Offset: 0x001952C9
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn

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
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
