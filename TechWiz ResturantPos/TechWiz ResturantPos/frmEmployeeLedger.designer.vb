
Imports System.ComponentModel
Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmployeeLedger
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEmployeeLedger))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Button3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Button7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnReset = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNavigation = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtEmployeeName = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dtpDateTo = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(5, 84)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(896, 237)
        Me.Panel1.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.Button3)
        Me.GroupBox1.Controls.Add(Me.Button9)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Button8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Button7)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker2)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(9, 143)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(873, 90)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "البحث بالتاريخ"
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
        Me.Button2.Location = New System.Drawing.Point(754, 35)
        Me.Button2.Name = "Button2"
        Me.Button2.ShadowDecoration.Parent = Me.Button2
        Me.Button2.Size = New System.Drawing.Size(113, 40)
        Me.Button2.TabIndex = 3
        Me.Button2.Text = "اظهار التقرير"
        Me.Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button2.Visible = False
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(157, 39)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(119, 26)
        Me.DateTimePicker1.TabIndex = 2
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
        Me.Button3.ImageOffset = New System.Drawing.Point(-9, 0)
        Me.Button3.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button3.Location = New System.Drawing.Point(283, 35)
        Me.Button3.Name = "Button3"
        Me.Button3.ShadowDecoration.Parent = Me.Button3
        Me.Button3.Size = New System.Drawing.Size(113, 40)
        Me.Button3.TabIndex = 4
        Me.Button3.Text = "تقرير رصيد الموظفين"
        Me.Button3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button3.TextOffset = New System.Drawing.Point(8, 0)
        '
        'Button9
        '
        Me.Button9.Animated = True
        Me.Button9.BackColor = System.Drawing.Color.Transparent
        Me.Button9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.BorderRadius = 10
        Me.Button9.BorderThickness = 1
        Me.Button9.CheckedState.Parent = Me.Button9
        Me.Button9.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button9.CustomImages.Parent = Me.Button9
        Me.Button9.FillColor = System.Drawing.Color.White
        Me.Button9.FillColor2 = System.Drawing.Color.White
        Me.Button9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button9.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button9.HoverState.Image = CType(resources.GetObject("Button9.HoverState.Image"), System.Drawing.Image)
        Me.Button9.HoverState.Parent = Me.Button9
        Me.Button9.Image = CType(resources.GetObject("Button9.Image"), System.Drawing.Image)
        Me.Button9.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button9.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button9.Location = New System.Drawing.Point(402, 35)
        Me.Button9.Name = "Button9"
        Me.Button9.ShadowDecoration.Parent = Me.Button9
        Me.Button9.Size = New System.Drawing.Size(113, 40)
        Me.Button9.TabIndex = 25
        Me.Button9.Text = "حضور وانصراف"
        Me.Button9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button9.TextOffset = New System.Drawing.Point(8, 0)
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(154, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 16)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "الى :"
        '
        'Button8
        '
        Me.Button8.Animated = True
        Me.Button8.BackColor = System.Drawing.Color.Transparent
        Me.Button8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.BorderRadius = 10
        Me.Button8.BorderThickness = 1
        Me.Button8.CheckedState.Parent = Me.Button8
        Me.Button8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button8.CustomImages.Parent = Me.Button8
        Me.Button8.FillColor = System.Drawing.Color.White
        Me.Button8.FillColor2 = System.Drawing.Color.White
        Me.Button8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button8.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button8.HoverState.Image = CType(resources.GetObject("Button8.HoverState.Image"), System.Drawing.Image)
        Me.Button8.HoverState.Parent = Me.Button8
        Me.Button8.Image = CType(resources.GetObject("Button8.Image"), System.Drawing.Image)
        Me.Button8.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button8.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button8.Location = New System.Drawing.Point(516, 35)
        Me.Button8.Name = "Button8"
        Me.Button8.ShadowDecoration.Parent = Me.Button8
        Me.Button8.Size = New System.Drawing.Size(113, 40)
        Me.Button8.TabIndex = 24
        Me.Button8.Text = "غياب"
        Me.Button8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(14, 20)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(27, 16)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "من :"
        '
        'Button7
        '
        Me.Button7.Animated = True
        Me.Button7.BackColor = System.Drawing.Color.Transparent
        Me.Button7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.BorderRadius = 10
        Me.Button7.BorderThickness = 1
        Me.Button7.CheckedState.Parent = Me.Button7
        Me.Button7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button7.CustomImages.Parent = Me.Button7
        Me.Button7.FillColor = System.Drawing.Color.White
        Me.Button7.FillColor2 = System.Drawing.Color.White
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button7.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button7.HoverState.Image = CType(resources.GetObject("Button7.HoverState.Image"), System.Drawing.Image)
        Me.Button7.HoverState.Parent = Me.Button7
        Me.Button7.Image = CType(resources.GetObject("Button7.Image"), System.Drawing.Image)
        Me.Button7.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button7.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button7.Location = New System.Drawing.Point(635, 35)
        Me.Button7.Name = "Button7"
        Me.Button7.ShadowDecoration.Parent = Me.Button7
        Me.Button7.Size = New System.Drawing.Size(113, 40)
        Me.Button7.TabIndex = 24
        Me.Button7.Text = "حضور وغياب"
        Me.Button7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.CustomFormat = "dd/MM/yyyy"
        Me.DateTimePicker2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker2.Location = New System.Drawing.Point(17, 39)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(119, 26)
        Me.DateTimePicker2.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnReset)
        Me.GroupBox2.Controls.Add(Me.Button6)
        Me.GroupBox2.Controls.Add(Me.Button5)
        Me.GroupBox2.Controls.Add(Me.Button4)
        Me.GroupBox2.Controls.Add(Me.btnNavigation)
        Me.GroupBox2.Controls.Add(Me.txtEmployeeName)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtEmployeeID)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Button1)
        Me.GroupBox2.Controls.Add(Me.dtpDateTo)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.dtpDateFrom)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(9, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(873, 133)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "البحث عن طريق اسم الموظف والتاريخ"
        '
        'btnReset
        '
        Me.btnReset.Animated = True
        Me.btnReset.BackColor = System.Drawing.Color.Transparent
        Me.btnReset.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.BorderRadius = 10
        Me.btnReset.BorderThickness = 1
        Me.btnReset.CheckedState.Parent = Me.btnReset
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.CustomImages.Parent = Me.btnReset
        Me.btnReset.FillColor = System.Drawing.Color.White
        Me.btnReset.FillColor2 = System.Drawing.Color.White
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnReset.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnReset.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px1
        Me.btnReset.HoverState.Parent = Me.btnReset
        Me.btnReset.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px
        Me.btnReset.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnReset.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnReset.Location = New System.Drawing.Point(780, 19)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.ShadowDecoration.Parent = Me.btnReset
        Me.btnReset.Size = New System.Drawing.Size(87, 32)
        Me.btnReset.TabIndex = 0
        Me.btnReset.Text = "تحديث"
        Me.btnReset.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button6
        '
        Me.Button6.Animated = True
        Me.Button6.BackColor = System.Drawing.Color.Transparent
        Me.Button6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.BorderRadius = 10
        Me.Button6.BorderThickness = 1
        Me.Button6.CheckedState.Parent = Me.Button6
        Me.Button6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button6.CustomImages.Parent = Me.Button6
        Me.Button6.FillColor = System.Drawing.Color.White
        Me.Button6.FillColor2 = System.Drawing.Color.White
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button6.HoverState.Image = CType(resources.GetObject("Button6.HoverState.Image"), System.Drawing.Image)
        Me.Button6.HoverState.Parent = Me.Button6
        Me.Button6.Image = CType(resources.GetObject("Button6.Image"), System.Drawing.Image)
        Me.Button6.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button6.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button6.Location = New System.Drawing.Point(640, 70)
        Me.Button6.Name = "Button6"
        Me.Button6.ShadowDecoration.Parent = Me.Button6
        Me.Button6.Size = New System.Drawing.Size(113, 40)
        Me.Button6.TabIndex = 23
        Me.Button6.Text = "حضور وغياب"
        Me.Button6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button5
        '
        Me.Button5.Animated = True
        Me.Button5.BackColor = System.Drawing.Color.Transparent
        Me.Button5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.BorderRadius = 10
        Me.Button5.BorderThickness = 1
        Me.Button5.CheckedState.Parent = Me.Button5
        Me.Button5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button5.CustomImages.Parent = Me.Button5
        Me.Button5.FillColor = System.Drawing.Color.White
        Me.Button5.FillColor2 = System.Drawing.Color.White
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button5.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button5.HoverState.Image = CType(resources.GetObject("Button5.HoverState.Image"), System.Drawing.Image)
        Me.Button5.HoverState.Parent = Me.Button5
        Me.Button5.Image = CType(resources.GetObject("Button5.Image"), System.Drawing.Image)
        Me.Button5.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button5.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button5.Location = New System.Drawing.Point(521, 70)
        Me.Button5.Name = "Button5"
        Me.Button5.ShadowDecoration.Parent = Me.Button5
        Me.Button5.Size = New System.Drawing.Size(113, 40)
        Me.Button5.TabIndex = 22
        Me.Button5.Text = "غياب"
        Me.Button5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Button4.Location = New System.Drawing.Point(402, 70)
        Me.Button4.Name = "Button4"
        Me.Button4.ShadowDecoration.Parent = Me.Button4
        Me.Button4.Size = New System.Drawing.Size(113, 40)
        Me.Button4.TabIndex = 21
        Me.Button4.Text = "حضور وانصراف"
        Me.Button4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button4.TextOffset = New System.Drawing.Point(8, 0)
        '
        'btnNavigation
        '
        Me.btnNavigation.BackColor = System.Drawing.Color.Transparent
        Me.btnNavigation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNavigation.BorderRadius = 10
        Me.btnNavigation.BorderThickness = 1
        Me.btnNavigation.CheckedState.Parent = Me.btnNavigation
        Me.btnNavigation.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavigation.CustomImages.Parent = Me.btnNavigation
        Me.btnNavigation.FillColor = System.Drawing.Color.White
        Me.btnNavigation.FillColor2 = System.Drawing.Color.White
        Me.btnNavigation.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavigation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNavigation.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnNavigation.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNavigation.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnNavigation.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnNavigation.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px1
        Me.btnNavigation.HoverState.Parent = Me.btnNavigation
        Me.btnNavigation.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.btnNavigation.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnNavigation.Location = New System.Drawing.Point(514, 31)
        Me.btnNavigation.Name = "btnNavigation"
        Me.btnNavigation.ShadowDecoration.Parent = Me.btnNavigation
        Me.btnNavigation.Size = New System.Drawing.Size(61, 29)
        Me.btnNavigation.TabIndex = 20
        Me.btnNavigation.Text = "..."
        Me.btnNavigation.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtEmployeeName
        '
        Me.txtEmployeeName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeName.Location = New System.Drawing.Point(188, 36)
        Me.txtEmployeeName.Name = "txtEmployeeName"
        Me.txtEmployeeName.ReadOnly = True
        Me.txtEmployeeName.Size = New System.Drawing.Size(320, 22)
        Me.txtEmployeeName.TabIndex = 19
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(185, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(69, 16)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "اسم الموظف :"
        '
        'txtEmployeeID
        '
        Me.txtEmployeeID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeID.Location = New System.Drawing.Point(19, 36)
        Me.txtEmployeeID.Name = "txtEmployeeID"
        Me.txtEmployeeID.ReadOnly = True
        Me.txtEmployeeID.Size = New System.Drawing.Size(163, 22)
        Me.txtEmployeeID.TabIndex = 17
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(16, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 16)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "رقم الموظف :"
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
        Me.Button1.Location = New System.Drawing.Point(283, 70)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(113, 40)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "كشف حساب"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'dtpDateTo
        '
        Me.dtpDateTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateTo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateTo.Location = New System.Drawing.Point(159, 89)
        Me.dtpDateTo.Name = "dtpDateTo"
        Me.dtpDateTo.Size = New System.Drawing.Size(119, 26)
        Me.dtpDateTo.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(156, 70)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(30, 16)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "الى :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 70)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(27, 16)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "من :"
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateFrom.Location = New System.Drawing.Point(19, 89)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(119, 26)
        Me.dtpDateFrom.TabIndex = 1
        '
        'Timer2
        '
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(871, 4)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 356
        '
        'frmEmployeeLedger
        '
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(905, 322)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmEmployeeLedger"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تقارير الموظفين"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub


    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnReset As Guna.UI2.WinForms.Guna2GradientButton

    ' Token: 0x170005E2 RID: 1506
    ' (get) Token: 0x0600123D RID: 4669 RVA: 0x00102456 File Offset: 0x00100656
    ' (set) Token: 0x0600123E RID: 4670 RVA: 0x00102460 File Offset: 0x00100660
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

    ' Token: 0x170005E3 RID: 1507
    ' (get) Token: 0x0600123F RID: 4671 RVA: 0x00102469 File Offset: 0x00100669
    ' (set) Token: 0x06001240 RID: 4672 RVA: 0x00102473 File Offset: 0x00100673
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox

    ' Token: 0x170005E4 RID: 1508
    ' (get) Token: 0x06001241 RID: 4673 RVA: 0x0010247C File Offset: 0x0010067C
    ' (set) Token: 0x06001242 RID: 4674 RVA: 0x00102486 File Offset: 0x00100686
    Friend WithEvents dtpDateTo As System.Windows.Forms.DateTimePicker

    ' Token: 0x170005E5 RID: 1509
    ' (get) Token: 0x06001243 RID: 4675 RVA: 0x0010248F File Offset: 0x0010068F
    ' (set) Token: 0x06001244 RID: 4676 RVA: 0x00102499 File Offset: 0x00100699
    Friend WithEvents Label2 As System.Windows.Forms.Label

    ' Token: 0x170005E6 RID: 1510
    ' (get) Token: 0x06001245 RID: 4677 RVA: 0x001024A2 File Offset: 0x001006A2
    ' (set) Token: 0x06001246 RID: 4678 RVA: 0x001024AC File Offset: 0x001006AC
    Friend WithEvents Label4 As System.Windows.Forms.Label

    ' Token: 0x170005E7 RID: 1511
    ' (get) Token: 0x06001247 RID: 4679 RVA: 0x001024B5 File Offset: 0x001006B5
    ' (set) Token: 0x06001248 RID: 4680 RVA: 0x001024BF File Offset: 0x001006BF
    Friend WithEvents dtpDateFrom As System.Windows.Forms.DateTimePicker

    ' Token: 0x170005E8 RID: 1512
    ' (get) Token: 0x06001249 RID: 4681 RVA: 0x001024C8 File Offset: 0x001006C8
    ' (set) Token: 0x0600124A RID: 4682 RVA: 0x001024D4 File Offset: 0x001006D4
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label3 As System.Windows.Forms.Label

    ' Token: 0x170005EA RID: 1514
    ' (get) Token: 0x0600124D RID: 4685 RVA: 0x0010252A File Offset: 0x0010072A
    ' (set) Token: 0x0600124E RID: 4686 RVA: 0x00102534 File Offset: 0x00100734
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x170005EB RID: 1515
    ' (get) Token: 0x0600124F RID: 4687 RVA: 0x0010253D File Offset: 0x0010073D
    ' (set) Token: 0x06001250 RID: 4688 RVA: 0x00102548 File Offset: 0x00100748
    Friend WithEvents Button2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker

    ' Token: 0x170005ED RID: 1517
    ' (get) Token: 0x06001253 RID: 4691 RVA: 0x0010259E File Offset: 0x0010079E
    ' (set) Token: 0x06001254 RID: 4692 RVA: 0x001025A8 File Offset: 0x001007A8
    Friend WithEvents Label6 As System.Windows.Forms.Label

    ' Token: 0x170005EE RID: 1518
    ' (get) Token: 0x06001255 RID: 4693 RVA: 0x001025B1 File Offset: 0x001007B1
    ' (set) Token: 0x06001256 RID: 4694 RVA: 0x001025BB File Offset: 0x001007BB
    Friend WithEvents Label7 As System.Windows.Forms.Label

    ' Token: 0x170005EF RID: 1519
    ' (get) Token: 0x06001257 RID: 4695 RVA: 0x001025C4 File Offset: 0x001007C4
    ' (set) Token: 0x06001258 RID: 4696 RVA: 0x001025CE File Offset: 0x001007CE
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker

    ' Token: 0x170005F0 RID: 1520
    ' (get) Token: 0x06001259 RID: 4697 RVA: 0x001025D7 File Offset: 0x001007D7
    ' (set) Token: 0x0600125A RID: 4698 RVA: 0x001025E4 File Offset: 0x001007E4
    Friend WithEvents btnNavigation As Guna.UI2.WinForms.Guna2GradientButton
    ' Token: 0x170005F1 RID: 1521
    ' (get) Token: 0x0600125B RID: 4699 RVA: 0x00102627 File Offset: 0x00100827
    ' (set) Token: 0x0600125C RID: 4700 RVA: 0x00102631 File Offset: 0x00100831
    Friend WithEvents txtEmployeeName As System.Windows.Forms.TextBox

    ' Token: 0x170005F2 RID: 1522
    ' (get) Token: 0x0600125D RID: 4701 RVA: 0x0010263A File Offset: 0x0010083A
    ' (set) Token: 0x0600125E RID: 4702 RVA: 0x00102644 File Offset: 0x00100844
    Friend WithEvents Label5 As System.Windows.Forms.Label

    ' Token: 0x170005F3 RID: 1523
    ' (get) Token: 0x0600125F RID: 4703 RVA: 0x0010264D File Offset: 0x0010084D
    ' (set) Token: 0x06001260 RID: 4704 RVA: 0x00102657 File Offset: 0x00100857
    Friend WithEvents txtEmployeeID As System.Windows.Forms.TextBox

    ' Token: 0x170005F4 RID: 1524
    ' (get) Token: 0x06001261 RID: 4705 RVA: 0x00102660 File Offset: 0x00100860
    ' (set) Token: 0x06001262 RID: 4706 RVA: 0x0010266C File Offset: 0x0010086C
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents Button3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button7 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button8 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button9 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
