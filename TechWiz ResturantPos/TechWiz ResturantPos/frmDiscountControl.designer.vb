Imports System.ComponentModel
Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDiscountControl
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
        Me.lblUser = New System.Windows.Forms.Label()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDBRestore = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDBBackup = New Guna.UI2.WinForms.Guna2GradientButton()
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
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Timer2
        '
        '
        'Button1
        '
        Me.Button1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.Animated = True
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.BorderRadius = 10
        Me.Button1.BorderThickness = 1
        Me.Button1.CheckedState.Parent = Me.Button1
        Me.Button1.CustomImages.Parent = Me.Button1
        Me.Button1.FillColor = System.Drawing.Color.White
        Me.Button1.FillColor2 = System.Drawing.Color.White
        Me.Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold)
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px1
        Me.Button1.HoverState.Parent = Me.Button1
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.voucher_96px
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(119, 157)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(190, 41)
        Me.Button1.TabIndex = 325
        Me.Button1.Text = "التحكم بالبرومو كود"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDBRestore
        '
        Me.btnDBRestore.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDBRestore.Animated = True
        Me.btnDBRestore.BackColor = System.Drawing.Color.Transparent
        Me.btnDBRestore.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBRestore.BorderRadius = 10
        Me.btnDBRestore.BorderThickness = 1
        Me.btnDBRestore.CheckedState.Parent = Me.btnDBRestore
        Me.btnDBRestore.CustomImages.Parent = Me.btnDBRestore
        Me.btnDBRestore.FillColor = System.Drawing.Color.White
        Me.btnDBRestore.FillColor2 = System.Drawing.Color.White
        Me.btnDBRestore.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnDBRestore.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBRestore.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDBRestore.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBRestore.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBRestore.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDBRestore.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.sorting_96px1
        Me.btnDBRestore.HoverState.Parent = Me.btnDBRestore
        Me.btnDBRestore.Image = Global.ProFy_RPOS.My.Resources.Resources.sorting_96px
        Me.btnDBRestore.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDBRestore.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnDBRestore.Location = New System.Drawing.Point(242, 110)
        Me.btnDBRestore.Name = "btnDBRestore"
        Me.btnDBRestore.ShadowDecoration.Parent = Me.btnDBRestore
        Me.btnDBRestore.Size = New System.Drawing.Size(190, 41)
        Me.btnDBRestore.TabIndex = 324
        Me.btnDBRestore.Text = "خصم علي الاقسام"
        Me.btnDBRestore.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnDBBackup
        '
        Me.btnDBBackup.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDBBackup.Animated = True
        Me.btnDBBackup.BackColor = System.Drawing.Color.Transparent
        Me.btnDBBackup.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBBackup.BorderRadius = 10
        Me.btnDBBackup.BorderThickness = 1
        Me.btnDBBackup.CheckedState.Parent = Me.btnDBBackup
        Me.btnDBBackup.CustomImages.Parent = Me.btnDBBackup
        Me.btnDBBackup.FillColor = System.Drawing.Color.White
        Me.btnDBBackup.FillColor2 = System.Drawing.Color.White
        Me.btnDBBackup.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnDBBackup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBBackup.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnDBBackup.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBBackup.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnDBBackup.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnDBBackup.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.tasklist_96px
        Me.btnDBBackup.HoverState.Parent = Me.btnDBBackup
        Me.btnDBBackup.Image = Global.ProFy_RPOS.My.Resources.Resources.tasklist_96px1
        Me.btnDBBackup.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDBBackup.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnDBBackup.Location = New System.Drawing.Point(8, 110)
        Me.btnDBBackup.Name = "btnDBBackup"
        Me.btnDBBackup.ShadowDecoration.Parent = Me.btnDBBackup
        Me.btnDBBackup.Size = New System.Drawing.Size(190, 41)
        Me.btnDBBackup.TabIndex = 323
        Me.btnDBBackup.Text = "خصم علي الاصناف"
        Me.btnDBBackup.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(409, 4)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 360
        '
        'frmDiscountControl
        '
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(442, 224)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnDBRestore)
        Me.Controls.Add(Me.btnDBBackup)
        Me.Controls.Add(Me.lblUser)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Name = "frmDiscountControl"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ادارة العروض والخصومات"
        Me.TextColor = System.Drawing.Color.White
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents btnDBBackup As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnDBRestore As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
