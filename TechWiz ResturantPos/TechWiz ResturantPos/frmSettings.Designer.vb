Imports System.ComponentModel
Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSettings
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
        Me.Button1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnEmailSetting = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnOtherCharges = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnPrinterSetting = New Guna.UI2.WinForms.Guna2GradientButton()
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
        Me.Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Button1.HoverState.ForeColor = System.Drawing.Color.White
        Me.Button1.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.sms_96px
        Me.Button1.HoverState.Parent = Me.Button1
        Me.Button1.Image = Global.ProFy_RPOS.My.Resources.Resources.sms_96px1
        Me.Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Button1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Button1.Location = New System.Drawing.Point(15, 117)
        Me.Button1.Name = "Button1"
        Me.Button1.ShadowDecoration.Parent = Me.Button1
        Me.Button1.Size = New System.Drawing.Size(210, 37)
        Me.Button1.TabIndex = 323
        Me.Button1.Text = "إعداد الرسائل القصيرة"
        Me.Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnEmailSetting
        '
        Me.btnEmailSetting.Animated = True
        Me.btnEmailSetting.BackColor = System.Drawing.Color.Transparent
        Me.btnEmailSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEmailSetting.BorderRadius = 10
        Me.btnEmailSetting.BorderThickness = 1
        Me.btnEmailSetting.CheckedState.Parent = Me.btnEmailSetting
        Me.btnEmailSetting.CustomImages.Parent = Me.btnEmailSetting
        Me.btnEmailSetting.FillColor = System.Drawing.Color.White
        Me.btnEmailSetting.FillColor2 = System.Drawing.Color.White
        Me.btnEmailSetting.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEmailSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEmailSetting.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnEmailSetting.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEmailSetting.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnEmailSetting.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnEmailSetting.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.message_settings_96px1
        Me.btnEmailSetting.HoverState.Parent = Me.btnEmailSetting
        Me.btnEmailSetting.Image = Global.ProFy_RPOS.My.Resources.Resources.message_settings_96px
        Me.btnEmailSetting.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnEmailSetting.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnEmailSetting.Location = New System.Drawing.Point(235, 73)
        Me.btnEmailSetting.Name = "btnEmailSetting"
        Me.btnEmailSetting.ShadowDecoration.Parent = Me.btnEmailSetting
        Me.btnEmailSetting.Size = New System.Drawing.Size(210, 37)
        Me.btnEmailSetting.TabIndex = 52
        Me.btnEmailSetting.Text = "إعداد البريد الإلكتروني"
        Me.btnEmailSetting.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnOtherCharges
        '
        Me.btnOtherCharges.Animated = True
        Me.btnOtherCharges.BackColor = System.Drawing.Color.Transparent
        Me.btnOtherCharges.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOtherCharges.BorderRadius = 10
        Me.btnOtherCharges.BorderThickness = 1
        Me.btnOtherCharges.CheckedState.Parent = Me.btnOtherCharges
        Me.btnOtherCharges.CustomImages.Parent = Me.btnOtherCharges
        Me.btnOtherCharges.FillColor = System.Drawing.Color.White
        Me.btnOtherCharges.FillColor2 = System.Drawing.Color.White
        Me.btnOtherCharges.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOtherCharges.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOtherCharges.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnOtherCharges.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOtherCharges.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOtherCharges.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnOtherCharges.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.settings_96px1
        Me.btnOtherCharges.HoverState.Parent = Me.btnOtherCharges
        Me.btnOtherCharges.Image = Global.ProFy_RPOS.My.Resources.Resources.settings_96px
        Me.btnOtherCharges.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnOtherCharges.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnOtherCharges.Location = New System.Drawing.Point(235, 117)
        Me.btnOtherCharges.Name = "btnOtherCharges"
        Me.btnOtherCharges.ShadowDecoration.Parent = Me.btnOtherCharges
        Me.btnOtherCharges.Size = New System.Drawing.Size(210, 37)
        Me.btnOtherCharges.TabIndex = 51
        Me.btnOtherCharges.Text = "اعدادات اخرى"
        Me.btnOtherCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnPrinterSetting
        '
        Me.btnPrinterSetting.Animated = True
        Me.btnPrinterSetting.BackColor = System.Drawing.Color.Transparent
        Me.btnPrinterSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrinterSetting.BorderRadius = 10
        Me.btnPrinterSetting.BorderThickness = 1
        Me.btnPrinterSetting.CheckedState.Parent = Me.btnPrinterSetting
        Me.btnPrinterSetting.CustomImages.Parent = Me.btnPrinterSetting
        Me.btnPrinterSetting.FillColor = System.Drawing.Color.White
        Me.btnPrinterSetting.FillColor2 = System.Drawing.Color.White
        Me.btnPrinterSetting.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrinterSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrinterSetting.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnPrinterSetting.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrinterSetting.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnPrinterSetting.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnPrinterSetting.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.printer_maintenance_96px
        Me.btnPrinterSetting.HoverState.Parent = Me.btnPrinterSetting
        Me.btnPrinterSetting.Image = Global.ProFy_RPOS.My.Resources.Resources.printer_maintenance_96px1
        Me.btnPrinterSetting.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPrinterSetting.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnPrinterSetting.Location = New System.Drawing.Point(15, 73)
        Me.btnPrinterSetting.Name = "btnPrinterSetting"
        Me.btnPrinterSetting.ShadowDecoration.Parent = Me.btnPrinterSetting
        Me.btnPrinterSetting.Size = New System.Drawing.Size(210, 37)
        Me.btnPrinterSetting.TabIndex = 28
        Me.btnPrinterSetting.Text = "إعداد الطابعة"
        Me.btnPrinterSetting.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(431, 1)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 360
        '
        'frmSettings
        '
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(462, 180)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.btnEmailSetting)
        Me.Controls.Add(Me.btnOtherCharges)
        Me.Controls.Add(Me.btnPrinterSetting)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "frmSettings"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "الاعدادات"
        Me.TextColor = System.Drawing.Color.White
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnPrinterSetting As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnOtherCharges As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnEmailSetting As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents Button1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
