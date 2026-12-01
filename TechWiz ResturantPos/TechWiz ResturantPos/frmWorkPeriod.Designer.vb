Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmWorkPeriod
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmWorkPeriod))
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblWPDate = New System.Windows.Forms.Label()
        Me.lblTotalWT = New System.Windows.Forms.Label()
        Me.lblWorkPeriodDate = New System.Windows.Forms.Label()
        Me.lblTotalWorkTime = New System.Windows.Forms.Label()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblUserType = New System.Windows.Forms.Label()
        Me.Dgw2 = New System.Windows.Forms.DataGridView()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnEndWP = New Guna.UI2.WinForms.Guna2Button()
        Me.btnStartWP = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dgw2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblDateTime
        '
        Me.lblDateTime.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDateTime.ForeColor = System.Drawing.Color.White
        Me.lblDateTime.Location = New System.Drawing.Point(465, 34)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.lblDateTime.Size = New System.Drawing.Size(134, 37)
        Me.lblDateTime.TabIndex = 3
        Me.lblDateTime.Text = "DateTime"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(251, 2)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(367, 32)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "أبدء شيفت جديد لتفعيل واجهة البيع "
        '
        'lblWPDate
        '
        Me.lblWPDate.AutoSize = True
        Me.lblWPDate.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWPDate.ForeColor = System.Drawing.Color.White
        Me.lblWPDate.Location = New System.Drawing.Point(358, 107)
        Me.lblWPDate.Name = "lblWPDate"
        Me.lblWPDate.Size = New System.Drawing.Size(116, 30)
        Me.lblWPDate.TabIndex = 33
        Me.lblWPDate.Text = "وقت البدء : "
        Me.lblWPDate.Visible = False
        '
        'lblTotalWT
        '
        Me.lblTotalWT.AutoSize = True
        Me.lblTotalWT.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalWT.ForeColor = System.Drawing.Color.White
        Me.lblTotalWT.Location = New System.Drawing.Point(266, 148)
        Me.lblTotalWT.Name = "lblTotalWT"
        Me.lblTotalWT.Size = New System.Drawing.Size(210, 30)
        Me.lblTotalWT.TabIndex = 35
        Me.lblTotalWT.Text = "اجمالى ساعات العمل : "
        Me.lblTotalWT.Visible = False
        '
        'lblWorkPeriodDate
        '
        Me.lblWorkPeriodDate.AutoSize = True
        Me.lblWorkPeriodDate.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWorkPeriodDate.ForeColor = System.Drawing.Color.White
        Me.lblWorkPeriodDate.Location = New System.Drawing.Point(480, 107)
        Me.lblWorkPeriodDate.Name = "lblWorkPeriodDate"
        Me.lblWorkPeriodDate.Size = New System.Drawing.Size(81, 30)
        Me.lblWorkPeriodDate.TabIndex = 36
        Me.lblWorkPeriodDate.Text = "lblDate"
        Me.lblWorkPeriodDate.Visible = False
        '
        'lblTotalWorkTime
        '
        Me.lblTotalWorkTime.AutoSize = True
        Me.lblTotalWorkTime.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalWorkTime.ForeColor = System.Drawing.Color.White
        Me.lblTotalWorkTime.Location = New System.Drawing.Point(480, 148)
        Me.lblTotalWorkTime.Name = "lblTotalWorkTime"
        Me.lblTotalWorkTime.Size = New System.Drawing.Size(181, 30)
        Me.lblTotalWorkTime.TabIndex = 38
        Me.lblTotalWorkTime.Text = "lblTotalWorkTime"
        Me.lblTotalWorkTime.Visible = False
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
        Me.dgw.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgw.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgw.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.dgw.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgw.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgw.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgw.ColumnHeadersHeight = 24
        Me.dgw.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgw.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgw.EnableHeadersVisualStyles = False
        Me.dgw.GridColor = System.Drawing.Color.White
        Me.dgw.Location = New System.Drawing.Point(15, 261)
        Me.dgw.MultiSelect = False
        Me.dgw.Name = "dgw"
        Me.dgw.ReadOnly = True
        Me.dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgw.RowHeadersVisible = False
        Me.dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgw.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgw.Size = New System.Drawing.Size(897, 314)
        Me.dgw.TabIndex = 41
        '
        'Column1
        '
        DataGridViewCellStyle3.Format = "dddd, dd MMMM yyyy hh:mm:ss tt"
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column1.HeaderText = "تاريخ البدء"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        DataGridViewCellStyle4.Format = "dddd, dd MMMM yyyy hh:mm:ss tt"
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle4
        Me.Column2.HeaderText = "تاريخ الأنتهاء"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(271, 204)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(28, 27)
        Me.txtID.TabIndex = 42
        Me.txtID.Visible = False
        '
        'Timer2
        '
        Me.Timer2.Enabled = True
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(441, 502)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(48, 22)
        Me.lblUser.TabIndex = 110
        Me.lblUser.Text = "User"
        Me.lblUser.Visible = False
        '
        'lblUserType
        '
        Me.lblUserType.AutoSize = True
        Me.lblUserType.Font = New System.Drawing.Font("Segoe UI Semibold", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserType.ForeColor = System.Drawing.Color.PaleGoldenrod
        Me.lblUserType.Location = New System.Drawing.Point(390, 490)
        Me.lblUserType.Name = "lblUserType"
        Me.lblUserType.Size = New System.Drawing.Size(130, 37)
        Me.lblUserType.TabIndex = 323
        Me.lblUserType.Text = "UserType"
        Me.lblUserType.Visible = False
        '
        'Dgw2
        '
        Me.Dgw2.AllowUserToAddRows = False
        Me.Dgw2.AllowUserToDeleteRows = False
        Me.Dgw2.AllowUserToResizeColumns = False
        Me.Dgw2.AllowUserToResizeRows = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White
        Me.Dgw2.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle8
        Me.Dgw2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Dgw2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.Dgw2.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.Dgw2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Dgw2.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.Dgw2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Dgw2.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.Dgw2.ColumnHeadersHeight = 24
        Me.Dgw2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.Dgw2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column3, Me.Column4})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Dgw2.DefaultCellStyle = DataGridViewCellStyle10
        Me.Dgw2.EnableHeadersVisualStyles = False
        Me.Dgw2.GridColor = System.Drawing.Color.White
        Me.Dgw2.Location = New System.Drawing.Point(879, 130)
        Me.Dgw2.MultiSelect = False
        Me.Dgw2.Name = "Dgw2"
        Me.Dgw2.ReadOnly = True
        Me.Dgw2.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White
        Me.Dgw2.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.Dgw2.RowHeadersVisible = False
        Me.Dgw2.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Dgw2.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.Dgw2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Dgw2.Size = New System.Drawing.Size(10, 0)
        Me.Dgw2.TabIndex = 324
        Me.Dgw2.Visible = False
        '
        'Column3
        '
        Me.Column3.HeaderText = "ID"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.HeaderText = "Name"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'btnEndWP
        '
        Me.btnEndWP.Animated = True
        Me.btnEndWP.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEndWP.BorderRadius = 10
        Me.btnEndWP.BorderThickness = 1
        Me.btnEndWP.CheckedState.Parent = Me.btnEndWP
        Me.btnEndWP.CustomBorderThickness = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.btnEndWP.CustomImages.Parent = Me.btnEndWP
        Me.btnEndWP.FillColor = System.Drawing.Color.White
        Me.btnEndWP.Font = New System.Drawing.Font("Bahnschrift", 9.0!)
        Me.btnEndWP.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEndWP.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnEndWP.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEndWP.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnEndWP.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.stop_circled_96pxw
        Me.btnEndWP.HoverState.Parent = Me.btnEndWP
        Me.btnEndWP.Image = Global.ProFy_RPOS.My.Resources.Resources.stop_circled_96px
        Me.btnEndWP.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnEndWP.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnEndWP.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnEndWP.Location = New System.Drawing.Point(15, 168)
        Me.btnEndWP.Name = "btnEndWP"
        Me.btnEndWP.ShadowDecoration.Parent = Me.btnEndWP
        Me.btnEndWP.Size = New System.Drawing.Size(212, 63)
        Me.btnEndWP.TabIndex = 327
        Me.btnEndWP.Text = "انهاء الشيفت"
        Me.btnEndWP.TextOffset = New System.Drawing.Point(8, 0)
        '
        'btnStartWP
        '
        Me.btnStartWP.Animated = True
        Me.btnStartWP.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStartWP.BorderRadius = 10
        Me.btnStartWP.BorderThickness = 1
        Me.btnStartWP.CheckedState.Parent = Me.btnStartWP
        Me.btnStartWP.CustomBorderThickness = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.btnStartWP.CustomImages.Parent = Me.btnStartWP
        Me.btnStartWP.FillColor = System.Drawing.Color.White
        Me.btnStartWP.Font = New System.Drawing.Font("Bahnschrift", 9.0!)
        Me.btnStartWP.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStartWP.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnStartWP.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnStartWP.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnStartWP.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.circled_play_96pxw
        Me.btnStartWP.HoverState.Parent = Me.btnStartWP
        Me.btnStartWP.Image = Global.ProFy_RPOS.My.Resources.Resources.circled_play_96px
        Me.btnStartWP.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnStartWP.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnStartWP.ImageSize = New System.Drawing.Size(40, 40)
        Me.btnStartWP.Location = New System.Drawing.Point(15, 98)
        Me.btnStartWP.Name = "btnStartWP"
        Me.btnStartWP.ShadowDecoration.Parent = Me.btnStartWP
        Me.btnStartWP.Size = New System.Drawing.Size(212, 63)
        Me.btnStartWP.TabIndex = 328
        Me.btnStartWP.Text = "بدء الشيفت"
        Me.btnStartWP.TextOffset = New System.Drawing.Point(8, 0)
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(882, 2)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 352
        '
        'frmWorkPeriod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(916, 590)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.btnStartWP)
        Me.Controls.Add(Me.btnEndWP)
        Me.Controls.Add(Me.Dgw2)
        Me.Controls.Add(Me.lblDateTime)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.dgw)
        Me.Controls.Add(Me.lblTotalWorkTime)
        Me.Controls.Add(Me.lblWorkPeriodDate)
        Me.Controls.Add(Me.lblTotalWT)
        Me.Controls.Add(Me.lblWPDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblUserType)
        Me.Controls.Add(Me.lblUser)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmWorkPeriod"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "الشيفت"
        Me.TextColor = System.Drawing.Color.White
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dgw2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblDateTime As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblWPDate As System.Windows.Forms.Label
    Friend WithEvents lblTotalWT As System.Windows.Forms.Label
    Friend WithEvents lblWorkPeriodDate As System.Windows.Forms.Label
    Friend WithEvents lblTotalWorkTime As System.Windows.Forms.Label
    Friend WithEvents dgw As System.Windows.Forms.DataGridView
    Friend WithEvents txtID As System.Windows.Forms.TextBox
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents lblUserType As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Dgw2 As DataGridView
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents btnEndWP As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnStartWP As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
