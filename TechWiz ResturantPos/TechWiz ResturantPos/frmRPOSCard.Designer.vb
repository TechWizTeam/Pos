Imports MetroSet_UI.Forms
Imports System.ComponentModel
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRPOSCard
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
        Me.lblUser = New System.Windows.Forms.Label()
        Me.btnMemberLedger = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnRefund = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddFunds = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrintCards = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddMember = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.SuspendLayout()
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.Black
        Me.lblUser.Location = New System.Drawing.Point(12, 4)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(43, 13)
        Me.lblUser.TabIndex = 321
        Me.lblUser.Text = "lblUser"
        Me.lblUser.Visible = False
        '
        'btnMemberLedger
        '
        Me.btnMemberLedger.Animated = True
        Me.btnMemberLedger.BackColor = System.Drawing.Color.Transparent
        Me.btnMemberLedger.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMemberLedger.BorderRadius = 10
        Me.btnMemberLedger.BorderThickness = 1
        Me.btnMemberLedger.CheckedState.Parent = Me.btnMemberLedger
        Me.btnMemberLedger.CustomImages.Parent = Me.btnMemberLedger
        Me.btnMemberLedger.FillColor = System.Drawing.Color.White
        Me.btnMemberLedger.FillColor2 = System.Drawing.Color.White
        Me.btnMemberLedger.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
        Me.btnMemberLedger.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMemberLedger.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnMemberLedger.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMemberLedger.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnMemberLedger.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnMemberLedger.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.view_96px1
        Me.btnMemberLedger.HoverState.Parent = Me.btnMemberLedger
        Me.btnMemberLedger.Image = Global.ProFy_RPOS.My.Resources.Resources.view_96px
        Me.btnMemberLedger.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnMemberLedger.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnMemberLedger.Location = New System.Drawing.Point(12, 171)
        Me.btnMemberLedger.Name = "btnMemberLedger"
        Me.btnMemberLedger.ShadowDecoration.Parent = Me.btnMemberLedger
        Me.btnMemberLedger.Size = New System.Drawing.Size(171, 37)
        Me.btnMemberLedger.TabIndex = 324
        Me.btnMemberLedger.Text = "تقارير العملاء"
        Me.btnMemberLedger.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnRefund
        '
        Me.btnRefund.Animated = True
        Me.btnRefund.BackColor = System.Drawing.Color.Transparent
        Me.btnRefund.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRefund.BorderRadius = 10
        Me.btnRefund.BorderThickness = 1
        Me.btnRefund.CheckedState.Parent = Me.btnRefund
        Me.btnRefund.CustomImages.Parent = Me.btnRefund
        Me.btnRefund.FillColor = System.Drawing.Color.White
        Me.btnRefund.FillColor2 = System.Drawing.Color.White
        Me.btnRefund.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
        Me.btnRefund.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRefund.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnRefund.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRefund.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnRefund.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnRefund.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.update_96px
        Me.btnRefund.HoverState.Parent = Me.btnRefund
        Me.btnRefund.Image = Global.ProFy_RPOS.My.Resources.Resources.update_96px1
        Me.btnRefund.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnRefund.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnRefund.Location = New System.Drawing.Point(235, 171)
        Me.btnRefund.Name = "btnRefund"
        Me.btnRefund.ShadowDecoration.Parent = Me.btnRefund
        Me.btnRefund.Size = New System.Drawing.Size(171, 37)
        Me.btnRefund.TabIndex = 323
        Me.btnRefund.Text = "اعادة شحن رصيد"
        Me.btnRefund.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnRefund.Visible = False
        '
        'btnAddFunds
        '
        Me.btnAddFunds.Animated = True
        Me.btnAddFunds.BackColor = System.Drawing.Color.Transparent
        Me.btnAddFunds.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddFunds.BorderRadius = 10
        Me.btnAddFunds.BorderThickness = 1
        Me.btnAddFunds.CheckedState.Parent = Me.btnAddFunds
        Me.btnAddFunds.CustomImages.Parent = Me.btnAddFunds
        Me.btnAddFunds.FillColor = System.Drawing.Color.White
        Me.btnAddFunds.FillColor2 = System.Drawing.Color.White
        Me.btnAddFunds.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
        Me.btnAddFunds.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddFunds.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnAddFunds.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddFunds.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddFunds.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnAddFunds.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.Plus_96px
        Me.btnAddFunds.HoverState.Parent = Me.btnAddFunds
        Me.btnAddFunds.Image = Global.ProFy_RPOS.My.Resources.Resources.Plus_96px1
        Me.btnAddFunds.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnAddFunds.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnAddFunds.Location = New System.Drawing.Point(235, 85)
        Me.btnAddFunds.Name = "btnAddFunds"
        Me.btnAddFunds.ShadowDecoration.Parent = Me.btnAddFunds
        Me.btnAddFunds.Size = New System.Drawing.Size(171, 37)
        Me.btnAddFunds.TabIndex = 52
        Me.btnAddFunds.Text = "اضافة رصيد"
        Me.btnAddFunds.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPrintCards
        '
        Me.btnPrintCards.Animated = True
        Me.btnPrintCards.BackColor = System.Drawing.Color.Transparent
        Me.btnPrintCards.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrintCards.BorderRadius = 10
        Me.btnPrintCards.BorderThickness = 1
        Me.btnPrintCards.CheckedState.Parent = Me.btnPrintCards
        Me.btnPrintCards.CustomImages.Parent = Me.btnPrintCards
        Me.btnPrintCards.FillColor = System.Drawing.Color.White
        Me.btnPrintCards.FillColor2 = System.Drawing.Color.White
        Me.btnPrintCards.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
        Me.btnPrintCards.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrintCards.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPrintCards.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrintCards.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrintCards.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPrintCards.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px1
        Me.btnPrintCards.HoverState.Parent = Me.btnPrintCards
        Me.btnPrintCards.Image = Global.ProFy_RPOS.My.Resources.Resources.print_96px
        Me.btnPrintCards.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPrintCards.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPrintCards.Location = New System.Drawing.Point(235, 128)
        Me.btnPrintCards.Name = "btnPrintCards"
        Me.btnPrintCards.ShadowDecoration.Parent = Me.btnPrintCards
        Me.btnPrintCards.Size = New System.Drawing.Size(171, 37)
        Me.btnPrintCards.TabIndex = 51
        Me.btnPrintCards.Text = "طبع بطاقة"
        Me.btnPrintCards.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnAddMember
        '
        Me.btnAddMember.Animated = True
        Me.btnAddMember.BackColor = System.Drawing.Color.Transparent
        Me.btnAddMember.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnAddMember.BorderRadius = 10
        Me.btnAddMember.BorderThickness = 1
        Me.btnAddMember.CheckedState.Parent = Me.btnAddMember
        Me.btnAddMember.CustomImages.Parent = Me.btnAddMember
        Me.btnAddMember.FillColor = System.Drawing.Color.White
        Me.btnAddMember.FillColor2 = System.Drawing.Color.White
        Me.btnAddMember.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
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
        Me.btnAddMember.Location = New System.Drawing.Point(12, 85)
        Me.btnAddMember.Name = "btnAddMember"
        Me.btnAddMember.ShadowDecoration.Parent = Me.btnAddMember
        Me.btnAddMember.Size = New System.Drawing.Size(171, 37)
        Me.btnAddMember.TabIndex = 28
        Me.btnAddMember.Text = "اضافة عضو"
        Me.btnAddMember.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button1
        '
        Me.Button1.Animated = True
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.CheckedState.Parent = Me.Button1
        Me.Button1.CustomImages.Parent = Me.Button1
        Me.Button1.FillColor = System.Drawing.Color.White
        Me.Button1.FillColor2 = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 12.25!, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.bank_96px1
        Me.Button1.HoverState.Parent = Me.Button1
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.bank_96px
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(12, 128)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(171, 37)
        Me.Button1.TabIndex = 325
        Me.Button1.Text = "اقساط مستحقة"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(387, 4)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 357
        '
        'frmRPOSCard
        '
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(423, 227)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnMemberLedger)
        Me.Controls.Add(Me.btnRefund)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.btnAddFunds)
        Me.Controls.Add(Me.btnPrintCards)
        Me.Controls.Add(Me.btnAddMember)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmRPOSCard"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ادارة العملاء"
        Me.TextColor = System.Drawing.Color.White
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnAddMember As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnPrintCards As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddFunds As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents btnRefund As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnMemberLedger As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
