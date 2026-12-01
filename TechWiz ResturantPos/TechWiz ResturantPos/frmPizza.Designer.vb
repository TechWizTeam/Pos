
Imports System.ComponentModel

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPizza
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
        Me.lblUser = New System.Windows.Forms.Label()
        Me.btnPizzaMaster = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnPizzaToppings = New System.Windows.Forms.Button()
        Me.btnPizzaSize = New System.Windows.Forms.Button()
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
        'btnPizzaMaster
        '
        Me.btnPizzaMaster.AutoSize = True
        Me.btnPizzaMaster.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnPizzaMaster.FlatAppearance.BorderSize = 0
        Me.btnPizzaMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPizzaMaster.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizzaMaster.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizzaMaster.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPizzaMaster
        Me.btnPizzaMaster.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPizzaMaster.Location = New System.Drawing.Point(12, 103)
        Me.btnPizzaMaster.Name = "btnPizzaMaster"
        Me.btnPizzaMaster.Size = New System.Drawing.Size(217, 65)
        Me.btnPizzaMaster.TabIndex = 323
        Me.btnPizzaMaster.Text = "بيتزا ماستر"
        Me.btnPizzaMaster.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPizzaMaster.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Transparent
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.ProFy_RPOS.My.Resources.Resources.btnClose
        Me.btnClose.Location = New System.Drawing.Point(428, -5)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(37, 36)
        Me.btnClose.TabIndex = 322
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnPizzaToppings
        '
        Me.btnPizzaToppings.AutoSize = True
        Me.btnPizzaToppings.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnPizzaToppings.FlatAppearance.BorderSize = 0
        Me.btnPizzaToppings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPizzaToppings.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizzaToppings.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizzaToppings.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPizzaToppings
        Me.btnPizzaToppings.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPizzaToppings.Location = New System.Drawing.Point(235, 32)
        Me.btnPizzaToppings.Name = "btnPizzaToppings"
        Me.btnPizzaToppings.Size = New System.Drawing.Size(217, 65)
        Me.btnPizzaToppings.TabIndex = 52
        Me.btnPizzaToppings.Text = "اضافات البيتزا"
        Me.btnPizzaToppings.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPizzaToppings.UseVisualStyleBackColor = False
        '
        'btnPizzaSize
        '
        Me.btnPizzaSize.AutoSize = True
        Me.btnPizzaSize.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnPizzaSize.FlatAppearance.BorderSize = 0
        Me.btnPizzaSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPizzaSize.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPizzaSize.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnPizzaSize.Image = Global.ProFy_RPOS.My.Resources.Resources.btnPizzaSize
        Me.btnPizzaSize.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPizzaSize.Location = New System.Drawing.Point(12, 32)
        Me.btnPizzaSize.Name = "btnPizzaSize"
        Me.btnPizzaSize.Size = New System.Drawing.Size(217, 65)
        Me.btnPizzaSize.TabIndex = 28
        Me.btnPizzaSize.Text = "حجم البيتزا"
        Me.btnPizzaSize.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnPizzaSize.UseVisualStyleBackColor = False
        '
        'frmPizza
        '
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(462, 178)
        Me.Controls.Add(Me.btnPizzaMaster)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.btnPizzaToppings)
        Me.Controls.Add(Me.btnPizzaSize)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPizza"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmSettings"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnPizzaSize As System.Windows.Forms.Button

    ' Token: 0x1700011B RID: 283
    ' (get) Token: 0x06000247 RID: 583 RVA: 0x00014703 File Offset: 0x00012903
    ' (set) Token: 0x06000248 RID: 584 RVA: 0x00014710 File Offset: 0x00012910
    Friend WithEvents btnPizzaToppings As System.Windows.Forms.Button

    ' Token: 0x1700011C RID: 284
    ' (get) Token: 0x06000249 RID: 585 RVA: 0x00014753 File Offset: 0x00012953
    ' (set) Token: 0x0600024A RID: 586 RVA: 0x0001475D File Offset: 0x0001295D
    Friend WithEvents lblUser As System.Windows.Forms.Label

    ' Token: 0x1700011D RID: 285
    ' (get) Token: 0x0600024B RID: 587 RVA: 0x00014766 File Offset: 0x00012966
    ' (set) Token: 0x0600024C RID: 588 RVA: 0x00014770 File Offset: 0x00012970
    Friend WithEvents btnClose As System.Windows.Forms.Button

    ' Token: 0x1700011E RID: 286
    ' (get) Token: 0x0600024D RID: 589 RVA: 0x000147B3 File Offset: 0x000129B3
    ' (set) Token: 0x0600024E RID: 590 RVA: 0x000147C0 File Offset: 0x000129C0
    Friend WithEvents btnPizzaMaster As System.Windows.Forms.Button
End Class
