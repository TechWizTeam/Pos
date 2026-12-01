Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class payment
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnOkay = New Guna.UI2.WinForms.Guna2Button()
        Me.remingc = New System.Windows.Forms.Label()
        Me.reming = New System.Windows.Forms.Label()
        Me.Name1 = New System.Windows.Forms.Label()
        Me.bill_id = New System.Windows.Forms.Label()
        Me.cus_id = New System.Windows.Forms.Label()
        Me.req_date = New System.Windows.Forms.DateTimePicker()
        Me.id = New System.Windows.Forms.Label()
        Me.diff = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.req = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.peyed = New System.Windows.Forms.TextBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btnOkay)
        Me.Panel1.Controls.Add(Me.remingc)
        Me.Panel1.Controls.Add(Me.reming)
        Me.Panel1.Controls.Add(Me.Name1)
        Me.Panel1.Controls.Add(Me.bill_id)
        Me.Panel1.Controls.Add(Me.cus_id)
        Me.Panel1.Controls.Add(Me.req_date)
        Me.Panel1.Controls.Add(Me.id)
        Me.Panel1.Controls.Add(Me.diff)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.req)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.peyed)
        Me.Panel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(6, 82)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(442, 170)
        Me.Panel1.TabIndex = 0
        '
        'btnOkay
        '
        Me.btnOkay.Animated = True
        Me.btnOkay.BackColor = System.Drawing.Color.Transparent
        Me.btnOkay.BorderRadius = 10
        Me.btnOkay.BorderThickness = 1
        Me.btnOkay.CheckedState.Parent = Me.btnOkay
        Me.btnOkay.CustomImages.Parent = Me.btnOkay
        Me.btnOkay.FillColor = System.Drawing.Color.White
        Me.btnOkay.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOkay.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOkay.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnOkay.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnOkay.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnOkay.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px1
        Me.btnOkay.HoverState.Parent = Me.btnOkay
        Me.btnOkay.Image = Global.ProFy_RPOS.My.Resources.Resources.save_96px
        Me.btnOkay.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnOkay.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnOkay.Location = New System.Drawing.Point(160, 119)
        Me.btnOkay.Name = "btnOkay"
        Me.btnOkay.ShadowDecoration.Parent = Me.btnOkay
        Me.btnOkay.Size = New System.Drawing.Size(116, 47)
        Me.btnOkay.TabIndex = 33
        Me.btnOkay.Text = "حفظ"
        Me.btnOkay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'remingc
        '
        Me.remingc.AutoSize = True
        Me.remingc.Location = New System.Drawing.Point(352, 132)
        Me.remingc.Name = "remingc"
        Me.remingc.Size = New System.Drawing.Size(51, 17)
        Me.remingc.TabIndex = 32
        Me.remingc.Text = "Label6"
        Me.remingc.Visible = False
        '
        'reming
        '
        Me.reming.AutoSize = True
        Me.reming.Location = New System.Drawing.Point(366, 132)
        Me.reming.Name = "reming"
        Me.reming.Size = New System.Drawing.Size(51, 17)
        Me.reming.TabIndex = 31
        Me.reming.Text = "Label6"
        Me.reming.Visible = False
        '
        'Name1
        '
        Me.Name1.AutoSize = True
        Me.Name1.Location = New System.Drawing.Point(366, 132)
        Me.Name1.Name = "Name1"
        Me.Name1.Size = New System.Drawing.Size(51, 17)
        Me.Name1.TabIndex = 30
        Me.Name1.Text = "Label6"
        Me.Name1.Visible = False
        '
        'bill_id
        '
        Me.bill_id.AutoSize = True
        Me.bill_id.Location = New System.Drawing.Point(352, 132)
        Me.bill_id.Name = "bill_id"
        Me.bill_id.Size = New System.Drawing.Size(51, 17)
        Me.bill_id.TabIndex = 29
        Me.bill_id.Text = "Label6"
        Me.bill_id.Visible = False
        '
        'cus_id
        '
        Me.cus_id.AutoSize = True
        Me.cus_id.Location = New System.Drawing.Point(352, 93)
        Me.cus_id.Name = "cus_id"
        Me.cus_id.Size = New System.Drawing.Size(51, 17)
        Me.cus_id.TabIndex = 28
        Me.cus_id.Text = "Label6"
        Me.cus_id.Visible = False
        '
        'req_date
        '
        Me.req_date.Location = New System.Drawing.Point(333, 109)
        Me.req_date.Name = "req_date"
        Me.req_date.Size = New System.Drawing.Size(72, 23)
        Me.req_date.TabIndex = 27
        Me.req_date.Visible = False
        '
        'id
        '
        Me.id.AutoSize = True
        Me.id.Location = New System.Drawing.Point(366, 132)
        Me.id.Name = "id"
        Me.id.Size = New System.Drawing.Size(51, 17)
        Me.id.TabIndex = 6
        Me.id.Text = "Label6"
        Me.id.Visible = False
        '
        'diff
        '
        Me.diff.AutoSize = True
        Me.diff.Location = New System.Drawing.Point(243, 82)
        Me.diff.Name = "diff"
        Me.diff.Size = New System.Drawing.Size(51, 17)
        Me.diff.TabIndex = 5
        Me.diff.Text = "Label5"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(55, 82)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 17)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "الفرق : "
        '
        'req
        '
        Me.req.AutoSize = True
        Me.req.Location = New System.Drawing.Point(243, 58)
        Me.req.Name = "req"
        Me.req.Size = New System.Drawing.Size(51, 17)
        Me.req.TabIndex = 3
        Me.req.Text = "Label3"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "المبلغ المطلوب : "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Window
        Me.Label1.Location = New System.Drawing.Point(16, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 17)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "المبلغ المدفوع : "
        '
        'peyed
        '
        Me.peyed.Location = New System.Drawing.Point(169, 24)
        Me.peyed.Name = "peyed"
        Me.peyed.Size = New System.Drawing.Size(198, 23)
        Me.peyed.TabIndex = 0
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(418, 5)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 372
        '
        'payment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(454, 255)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.Panel1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Name = "payment"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تسديد قسط"
        Me.TextColor = System.Drawing.Color.White
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents id As System.Windows.Forms.Label
    Friend WithEvents diff As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents req As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents peyed As System.Windows.Forms.TextBox
    Friend WithEvents req_date As System.Windows.Forms.DateTimePicker
    Friend WithEvents bill_id As System.Windows.Forms.Label
    Friend WithEvents cus_id As System.Windows.Forms.Label
    Friend WithEvents Name1 As System.Windows.Forms.Label
    Friend WithEvents reming As System.Windows.Forms.Label
    Friend WithEvents remingc As System.Windows.Forms.Label
    Friend WithEvents btnOkay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
