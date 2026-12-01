Imports MetroSet_UI.Forms
Imports System.ComponentModel
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRPOSReport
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRPOSReport))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpDateTo = New System.Windows.Forms.DateTimePicker()
        Me.dtpDateFrom = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Guna2GradientButton3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2GradientButton1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnReset = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Location = New System.Drawing.Point(4, 82)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(367, 418)
        Me.Panel1.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.dtpDateTo)
        Me.GroupBox1.Controls.Add(Me.dtpDateFrom)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(5, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(355, 102)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "البحث حسب تاريخ الفاتورة :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(185, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(39, 20)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "الى :"
        '
        'dtpDateTo
        '
        Me.dtpDateTo.CalendarFont = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateTo.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateTo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateTo.Location = New System.Drawing.Point(189, 60)
        Me.dtpDateTo.Name = "dtpDateTo"
        Me.dtpDateTo.Size = New System.Drawing.Size(156, 29)
        Me.dtpDateTo.TabIndex = 107
        '
        'dtpDateFrom
        '
        Me.dtpDateFrom.CalendarFont = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.CustomFormat = "dd/MM/yyyy"
        Me.dtpDateFrom.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateFrom.Location = New System.Drawing.Point(22, 60)
        Me.dtpDateFrom.Name = "dtpDateFrom"
        Me.dtpDateFrom.Size = New System.Drawing.Size(152, 29)
        Me.dtpDateFrom.TabIndex = 106
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(18, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(36, 20)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "من :"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.Guna2GradientButton3)
        Me.Panel5.Controls.Add(Me.Guna2GradientButton2)
        Me.Panel5.Controls.Add(Me.Guna2GradientButton1)
        Me.Panel5.Controls.Add(Me.Button9)
        Me.Panel5.Controls.Add(Me.Button8)
        Me.Panel5.Controls.Add(Me.Button7)
        Me.Panel5.Controls.Add(Me.Button6)
        Me.Panel5.Controls.Add(Me.Button5)
        Me.Panel5.Controls.Add(Me.Button4)
        Me.Panel5.Controls.Add(Me.Button3)
        Me.Panel5.Controls.Add(Me.Button2)
        Me.Panel5.Controls.Add(Me.Button1)
        Me.Panel5.Location = New System.Drawing.Point(6, 111)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(354, 299)
        Me.Panel5.TabIndex = 42
        '
        'Guna2GradientButton3
        '
        Me.Guna2GradientButton3.Animated = True
        Me.Guna2GradientButton3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.BorderRadius = 10
        Me.Guna2GradientButton3.BorderThickness = 1
        Me.Guna2GradientButton3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2GradientButton3.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton3.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Guna2GradientButton3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton3.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton3.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px11
        Me.Guna2GradientButton3.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px3
        Me.Guna2GradientButton3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton3.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2GradientButton3.Location = New System.Drawing.Point(7, 16)
        Me.Guna2GradientButton3.Name = "Guna2GradientButton3"
        Me.Guna2GradientButton3.Size = New System.Drawing.Size(148, 50)
        Me.Guna2GradientButton3.TabIndex = 17
        Me.Guna2GradientButton3.Text = "فواتير الدليفري"
        Me.Guna2GradientButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2GradientButton2
        '
        Me.Guna2GradientButton2.Animated = True
        Me.Guna2GradientButton2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.BorderRadius = 10
        Me.Guna2GradientButton2.BorderThickness = 1
        Me.Guna2GradientButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2GradientButton2.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton2.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Guna2GradientButton2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton2.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px11
        Me.Guna2GradientButton2.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px3
        Me.Guna2GradientButton2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton2.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2GradientButton2.Location = New System.Drawing.Point(195, 16)
        Me.Guna2GradientButton2.Name = "Guna2GradientButton2"
        Me.Guna2GradientButton2.Size = New System.Drawing.Size(148, 50)
        Me.Guna2GradientButton2.TabIndex = 16
        Me.Guna2GradientButton2.Text = "فواتير الصالة والتيك اواى "
        Me.Guna2GradientButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2GradientButton1
        '
        Me.Guna2GradientButton1.Animated = True
        Me.Guna2GradientButton1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientButton1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.BorderRadius = 10
        Me.Guna2GradientButton1.BorderThickness = 1
        Me.Guna2GradientButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2GradientButton1.FillColor = System.Drawing.Color.White
        Me.Guna2GradientButton1.FillColor2 = System.Drawing.Color.White
        Me.Guna2GradientButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Guna2GradientButton1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Guna2GradientButton1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Guna2GradientButton1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2GradientButton1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px11
        Me.Guna2GradientButton1.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px3
        Me.Guna2GradientButton1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2GradientButton1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2GradientButton1.Location = New System.Drawing.Point(195, 184)
        Me.Guna2GradientButton1.Name = "Guna2GradientButton1"
        Me.Guna2GradientButton1.Size = New System.Drawing.Size(148, 50)
        Me.Guna2GradientButton1.TabIndex = 15
        Me.Guna2GradientButton1.Text = "فواتير الصالة"
        Me.Guna2GradientButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Guna2GradientButton1.Visible = False
        '
        'Button9
        '
        Me.Button9.Animated = True
        Me.Button9.BackColor = System.Drawing.Color.Transparent
        Me.Button9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.BorderRadius = 10
        Me.Button9.BorderThickness = 1
        Me.Button9.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button9.FillColor = System.Drawing.Color.White
        Me.Button9.FillColor2 = System.Drawing.Color.White
        Me.Button9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button9.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button9.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button9.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px1
        Me.Button9.Image = Global.ProFy_RPOS.My.Resources.Resources.discount_96px
        Me.Button9.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button9.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button9.Location = New System.Drawing.Point(7, 240)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(148, 50)
        Me.Button9.TabIndex = 14
        Me.Button9.Text = "تقرير الخصومات"
        Me.Button9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button8
        '
        Me.Button8.Animated = True
        Me.Button8.BackColor = System.Drawing.Color.Transparent
        Me.Button8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.BorderRadius = 10
        Me.Button8.BorderThickness = 1
        Me.Button8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button8.FillColor = System.Drawing.Color.Transparent
        Me.Button8.FillColor2 = System.Drawing.Color.Transparent
        Me.Button8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button8.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button8.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button8.HoverState.Image = CType(resources.GetObject("resource.Image"), System.Drawing.Image)
        Me.Button8.Image = CType(resources.GetObject("Button8.Image"), System.Drawing.Image)
        Me.Button8.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button8.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button8.Location = New System.Drawing.Point(7, 240)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(132, 50)
        Me.Button8.TabIndex = 13
        Me.Button8.Text = "عرض تقرير الاقساط المستحقة عن فترة"
        Me.Button8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button8.Visible = False
        '
        'Button7
        '
        Me.Button7.Animated = True
        Me.Button7.BackColor = System.Drawing.Color.Transparent
        Me.Button7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.BorderRadius = 10
        Me.Button7.BorderThickness = 1
        Me.Button7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button7.FillColor = System.Drawing.Color.White
        Me.Button7.FillColor2 = System.Drawing.Color.White
        Me.Button7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button7.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button7.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button7.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.Move_up_row_96px1
        Me.Button7.Image = Global.ProFy_RPOS.My.Resources.Resources.Move_up_row_96px
        Me.Button7.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button7.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button7.Location = New System.Drawing.Point(7, 184)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(148, 50)
        Me.Button7.TabIndex = 12
        Me.Button7.Text = "تقرير المرتجعات"
        Me.Button7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button6
        '
        Me.Button6.Animated = True
        Me.Button6.BackColor = System.Drawing.Color.Transparent
        Me.Button6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.BorderRadius = 10
        Me.Button6.BorderThickness = 1
        Me.Button6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button6.FillColor = System.Drawing.Color.White
        Me.Button6.FillColor2 = System.Drawing.Color.White
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button6.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button6.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px1
        Me.Button6.Image = Global.ProFy_RPOS.My.Resources.Resources.search_96px
        Me.Button6.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button6.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button6.Location = New System.Drawing.Point(7, 128)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(148, 50)
        Me.Button6.TabIndex = 11
        Me.Button6.Text = "عرض شاشة البحث"
        Me.Button6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button5
        '
        Me.Button5.Animated = True
        Me.Button5.BackColor = System.Drawing.Color.Transparent
        Me.Button5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.BorderRadius = 10
        Me.Button5.BorderThickness = 1
        Me.Button5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button5.FillColor = System.Drawing.Color.White
        Me.Button5.FillColor2 = System.Drawing.Color.White
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Button5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button5.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button5.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button5.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.increase_profits_96px1
        Me.Button5.Image = Global.ProFy_RPOS.My.Resources.Resources.increase_profits_96px
        Me.Button5.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button5.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button5.Location = New System.Drawing.Point(7, 72)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(148, 50)
        Me.Button5.TabIndex = 10
        Me.Button5.Text = "تقارير حركة المبيعات"
        Me.Button5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button4
        '
        Me.Button4.Animated = True
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.BorderRadius = 10
        Me.Button4.BorderThickness = 1
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FillColor = System.Drawing.Color.Transparent
        Me.Button4.FillColor2 = System.Drawing.Color.Transparent
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button4.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button4.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button4.HoverState.Image = CType(resources.GetObject("resource.Image1"), System.Drawing.Image)
        Me.Button4.Image = CType(resources.GetObject("Button4.Image"), System.Drawing.Image)
        Me.Button4.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button4.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button4.Location = New System.Drawing.Point(7, 128)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(110, 50)
        Me.Button4.TabIndex = 9
        Me.Button4.Text = "عرض تقرير الفواتير السريعة"
        Me.Button4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button4.Visible = False
        '
        'Button3
        '
        Me.Button3.Animated = True
        Me.Button3.BackColor = System.Drawing.Color.Transparent
        Me.Button3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.BorderRadius = 10
        Me.Button3.BorderThickness = 1
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.FillColor = System.Drawing.Color.Transparent
        Me.Button3.FillColor2 = System.Drawing.Color.Transparent
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button3.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button3.HoverState.Image = CType(resources.GetObject("resource.Image2"), System.Drawing.Image)
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button3.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button3.Location = New System.Drawing.Point(7, 184)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(132, 50)
        Me.Button3.TabIndex = 8
        Me.Button3.Text = "عرض تقرير فواتير توصيل الطلبات للمنازل"
        Me.Button3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button3.Visible = False
        '
        'Button2
        '
        Me.Button2.Animated = True
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.BorderRadius = 10
        Me.Button2.BorderThickness = 1
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FillColor = System.Drawing.Color.White
        Me.Button2.FillColor2 = System.Drawing.Color.White
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button2.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button2.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px11
        Me.Button2.Image = Global.ProFy_RPOS.My.Resources.Resources.total_sales_96px3
        Me.Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button2.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button2.Location = New System.Drawing.Point(195, 240)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(148, 50)
        Me.Button2.TabIndex = 7
        Me.Button2.Text = "تقرير فواتير البيع "
        Me.Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button2.Visible = False
        '
        'Button1
        '
        Me.Button1.Animated = True
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FillColor = System.Drawing.Color.Transparent
        Me.Button1.FillColor2 = System.Drawing.Color.Transparent
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = CType(resources.GetObject("resource.Image3"), System.Drawing.Image)
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(195, 16)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(148, 50)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "عرض تقارير فواتير الطاولات"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Button1.Visible = False
        '
        'btnReset
        '
        Me.btnReset.Animated = True
        Me.btnReset.BackColor = System.Drawing.Color.Transparent
        Me.btnReset.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.BorderRadius = 10
        Me.btnReset.BorderThickness = 1
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FillColor = System.Drawing.Color.White
        Me.btnReset.FillColor2 = System.Drawing.Color.White
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnReset.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnReset.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnReset.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px1
        Me.btnReset.Image = Global.ProFy_RPOS.My.Resources.Resources.refresh_96px
        Me.btnReset.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnReset.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnReset.Location = New System.Drawing.Point(227, 26)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(108, 50)
        Me.btnReset.TabIndex = 0
        Me.btnReset.Text = "تحديث"
        Me.btnReset.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Timer1
        '
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(341, 4)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 354
        '
        'frmRPOSReport
        '
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(377, 504)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnReset)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmRPOSReport"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تقارير المبيعات"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub


    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btnReset As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dtpDateTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDateFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button7 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button8 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button9 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Guna2GradientButton3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2GradientButton1 As Guna.UI2.WinForms.Guna2GradientButton
End Class
