Imports MetroSet_UI.Forms
Imports System.ComponentModel
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMemberList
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
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgw = New System.Windows.Forms.DataGridView()
        Me.Description = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtSearchByMemberName = New System.Windows.Forms.TextBox()
        Me.state = New System.Windows.Forms.Label()
        Me.btnAddMember = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgw
        '
        Me.dgw.AllowUserToAddRows = False
        Me.dgw.AllowUserToDeleteRows = False
        Me.dgw.AllowUserToResizeColumns = False
        Me.dgw.AllowUserToResizeRows = False
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle13.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle13
        Me.dgw.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgw.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgw.BackgroundColor = System.Drawing.SystemColors.ButtonShadow
        Me.dgw.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgw.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical
        Me.dgw.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgw.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.dgw.ColumnHeadersHeight = 24
        Me.dgw.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgw.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Description, Me.Column3, Me.Column2, Me.Column4, Me.Column7, Me.Column6})
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.Gray
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgw.DefaultCellStyle = DataGridViewCellStyle16
        Me.dgw.EnableHeadersVisualStyles = False
        Me.dgw.GridColor = System.Drawing.Color.White
        Me.dgw.Location = New System.Drawing.Point(10, 147)
        Me.dgw.MultiSelect = False
        Me.dgw.Name = "dgw"
        Me.dgw.ReadOnly = True
        Me.dgw.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White
        Me.dgw.RowHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.dgw.RowHeadersVisible = False
        Me.dgw.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.ScrollBar
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgw.RowsDefaultCellStyle = DataGridViewCellStyle18
        Me.dgw.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgw.Size = New System.Drawing.Size(779, 337)
        Me.dgw.TabIndex = 2
        '
        'Description
        '
        Me.Description.FillWeight = 79.78723!
        Me.Description.HeaderText = "رقم العميل"
        Me.Description.Name = "Description"
        Me.Description.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.FillWeight = 125.0398!
        Me.Column3.HeaderText = "اسم العميل"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.FillWeight = 161.8298!
        Me.Column2.HeaderText = "العنوان"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.FillWeight = 73.57763!
        Me.Column4.HeaderText = "رقم الموبايل"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column7
        '
        Me.Column7.FillWeight = 77.97601!
        Me.Column7.HeaderText = "التفعيل"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column6
        '
        DataGridViewCellStyle15.Format = "dd/MM/yyyy hh:mm:ss tt"
        Me.Column6.DefaultCellStyle = DataGridViewCellStyle15
        Me.Column6.FillWeight = 81.78952!
        Me.Column6.HeaderText = "تاريخ التسجيل"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtSearchByMemberName)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(15, 73)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(255, 68)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "البحث عن طريق اسم العميل"
        '
        'txtSearchByMemberName
        '
        Me.txtSearchByMemberName.BackColor = System.Drawing.Color.White
        Me.txtSearchByMemberName.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchByMemberName.Location = New System.Drawing.Point(22, 29)
        Me.txtSearchByMemberName.Name = "txtSearchByMemberName"
        Me.txtSearchByMemberName.Size = New System.Drawing.Size(207, 26)
        Me.txtSearchByMemberName.TabIndex = 0
        '
        'state
        '
        Me.state.AutoSize = True
        Me.state.Location = New System.Drawing.Point(406, 91)
        Me.state.Name = "state"
        Me.state.Size = New System.Drawing.Size(51, 17)
        Me.state.TabIndex = 8
        Me.state.Text = "Label1"
        Me.state.Visible = False
        '
        'btnAddMember
        '
        Me.btnAddMember.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAddMember.Animated = True
        Me.btnAddMember.BackColor = System.Drawing.Color.Transparent
        Me.btnAddMember.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddMember.BorderRadius = 10
        Me.btnAddMember.BorderThickness = 1
        Me.btnAddMember.CheckedState.Parent = Me.btnAddMember
        Me.btnAddMember.CustomImages.Parent = Me.btnAddMember
        Me.btnAddMember.FillColor = System.Drawing.Color.White
        Me.btnAddMember.FillColor2 = System.Drawing.Color.White
        Me.btnAddMember.Font = New System.Drawing.Font("Segoe UI Semibold", 10.25!, System.Drawing.FontStyle.Bold)
        Me.btnAddMember.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddMember.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnAddMember.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddMember.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddMember.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnAddMember.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.attendance_96px1
        Me.btnAddMember.HoverState.Parent = Me.btnAddMember
        Me.btnAddMember.Image = Global.ProFy_RPOS.My.Resources.Resources.attendance_96px
        Me.btnAddMember.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnAddMember.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnAddMember.Location = New System.Drawing.Point(605, 91)
        Me.btnAddMember.Name = "btnAddMember"
        Me.btnAddMember.ShadowDecoration.Parent = Me.btnAddMember
        Me.btnAddMember.Size = New System.Drawing.Size(171, 37)
        Me.btnAddMember.TabIndex = 29
        Me.btnAddMember.Text = "تسجيل عميل جديد"
        Me.btnAddMember.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(746, 3)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 357
        '
        'frmMemberList
        '
        Me.AllowResize = False
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(783, 486)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.btnAddMember)
        Me.Controls.Add(Me.state)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.dgw)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmMemberList"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "قائمة العملاء"
        Me.TextColor = System.Drawing.Color.White
        CType(Me.dgw, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgw As System.Windows.Forms.DataGridView

    ' Token: 0x170005D4 RID: 1492
    ' (get) Token: 0x06001218 RID: 4632 RVA: 0x00100C96 File Offset: 0x000FEE96
    ' (set) Token: 0x06001219 RID: 4633 RVA: 0x00100CA0 File Offset: 0x000FEEA0

    ' Token: 0x170005D5 RID: 1493
    ' (get) Token: 0x0600121A RID: 4634 RVA: 0x00100CA9 File Offset: 0x000FEEA9
    ' (set) Token: 0x0600121B RID: 4635 RVA: 0x00100CB3 File Offset: 0x000FEEB3

    ' Token: 0x170005D6 RID: 1494
    ' (get) Token: 0x0600121C RID: 4636 RVA: 0x00100CBC File Offset: 0x000FEEBC
    ' (set) Token: 0x0600121D RID: 4637 RVA: 0x00100CC6 File Offset: 0x000FEEC6

    ' Token: 0x170005D7 RID: 1495
    ' (get) Token: 0x0600121E RID: 4638 RVA: 0x00100CCF File Offset: 0x000FEECF
    ' (set) Token: 0x0600121F RID: 4639 RVA: 0x00100CD9 File Offset: 0x000FEED9

    ' Token: 0x170005D8 RID: 1496
    ' (get) Token: 0x06001220 RID: 4640 RVA: 0x00100CE2 File Offset: 0x000FEEE2
    ' (set) Token: 0x06001221 RID: 4641 RVA: 0x00100CEC File Offset: 0x000FEEEC

    ' Token: 0x170005D9 RID: 1497
    ' (get) Token: 0x06001222 RID: 4642 RVA: 0x00100CF5 File Offset: 0x000FEEF5
    ' (set) Token: 0x06001223 RID: 4643 RVA: 0x00100CFF File Offset: 0x000FEEFF

    ' Token: 0x170005DA RID: 1498
    ' (get) Token: 0x06001224 RID: 4644 RVA: 0x00100D08 File Offset: 0x000FEF08
    ' (set) Token: 0x06001225 RID: 4645 RVA: 0x00100D12 File Offset: 0x000FEF12
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox

    ' Token: 0x170005DB RID: 1499
    ' (get) Token: 0x06001226 RID: 4646 RVA: 0x00100D1B File Offset: 0x000FEF1B
    ' (set) Token: 0x06001227 RID: 4647 RVA: 0x00100D28 File Offset: 0x000FEF28
    Friend WithEvents txtSearchByMemberName As System.Windows.Forms.TextBox
    Friend WithEvents Description As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents state As System.Windows.Forms.Label
    Friend WithEvents btnAddMember As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
