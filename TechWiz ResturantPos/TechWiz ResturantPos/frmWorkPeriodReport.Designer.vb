Imports MetroSet_UI.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmWorkPeriodReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmWorkPeriodReport))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.MetroSetCheckBox1 = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.cmbWorkPeriodEndTime = New System.Windows.Forms.ComboBox()
        Me.btnViewReport = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.cmbWorkPeriodStartTime = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.MetroSetCheckBox1)
        Me.GroupBox1.Controls.Add(Me.cmbWorkPeriodEndTime)
        Me.GroupBox1.Controls.Add(Me.btnViewReport)
        Me.GroupBox1.Controls.Add(Me.cmbWorkPeriodStartTime)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(9, 92)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(670, 122)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "البحث حسب وقت بدء العمل وانتهائه:"
        '
        'MetroSetCheckBox1
        '
        Me.MetroSetCheckBox1.AutoSize = True
        Me.MetroSetCheckBox1.BackColor = System.Drawing.Color.Transparent
        Me.MetroSetCheckBox1.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.CheckedState.BorderRadius = 0
        Me.MetroSetCheckBox1.CheckedState.BorderThickness = 0
        Me.MetroSetCheckBox1.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MetroSetCheckBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.MetroSetCheckBox1.Location = New System.Drawing.Point(517, 27)
        Me.MetroSetCheckBox1.Name = "MetroSetCheckBox1"
        Me.MetroSetCheckBox1.Size = New System.Drawing.Size(124, 23)
        Me.MetroSetCheckBox1.TabIndex = 14
        Me.MetroSetCheckBox1.Text = "عرض تقرير اليوم"
        Me.MetroSetCheckBox1.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.MetroSetCheckBox1.UncheckedState.BorderRadius = 0
        Me.MetroSetCheckBox1.UncheckedState.BorderThickness = 0
        Me.MetroSetCheckBox1.UncheckedState.FillColor = System.Drawing.Color.White
        Me.MetroSetCheckBox1.UseVisualStyleBackColor = False
        '
        'cmbWorkPeriodEndTime
        '
        Me.cmbWorkPeriodEndTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbWorkPeriodEndTime.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbWorkPeriodEndTime.BackColor = System.Drawing.SystemColors.Control
        Me.cmbWorkPeriodEndTime.Enabled = False
        Me.cmbWorkPeriodEndTime.FormattingEnabled = True
        Me.cmbWorkPeriodEndTime.Location = New System.Drawing.Point(272, 67)
        Me.cmbWorkPeriodEndTime.Name = "cmbWorkPeriodEndTime"
        Me.cmbWorkPeriodEndTime.Size = New System.Drawing.Size(236, 33)
        Me.cmbWorkPeriodEndTime.TabIndex = 12
        '
        'btnViewReport
        '
        Me.btnViewReport.Animated = True
        Me.btnViewReport.BackColor = System.Drawing.Color.Transparent
        Me.btnViewReport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnViewReport.BorderRadius = 10
        Me.btnViewReport.BorderThickness = 1
        Me.btnViewReport.CheckedState.Parent = Me.btnViewReport
        Me.btnViewReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnViewReport.CustomImages.Parent = Me.btnViewReport
        Me.btnViewReport.Enabled = False
        Me.btnViewReport.FillColor = System.Drawing.Color.White
        Me.btnViewReport.FillColor2 = System.Drawing.Color.White
        Me.btnViewReport.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnViewReport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnViewReport.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnViewReport.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnViewReport.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnViewReport.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnViewReport.HoverState.Image = Global.ProFy_RPOS.My.Resources.Resources.filtered_file_96px2
        Me.btnViewReport.HoverState.Parent = Me.btnViewReport
        Me.btnViewReport.Image = Global.ProFy_RPOS.My.Resources.Resources.filtered_file_96px1
        Me.btnViewReport.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnViewReport.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnViewReport.Location = New System.Drawing.Point(517, 56)
        Me.btnViewReport.Name = "btnViewReport"
        Me.btnViewReport.ShadowDecoration.Parent = Me.btnViewReport
        Me.btnViewReport.Size = New System.Drawing.Size(141, 50)
        Me.btnViewReport.TabIndex = 5
        Me.btnViewReport.Text = "عرض التقرير"
        Me.btnViewReport.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbWorkPeriodStartTime
        '
        Me.cmbWorkPeriodStartTime.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbWorkPeriodStartTime.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbWorkPeriodStartTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbWorkPeriodStartTime.FormattingEnabled = True
        Me.cmbWorkPeriodStartTime.Location = New System.Drawing.Point(22, 67)
        Me.cmbWorkPeriodStartTime.Name = "cmbWorkPeriodStartTime"
        Me.cmbWorkPeriodStartTime.Size = New System.Drawing.Size(235, 33)
        Me.cmbWorkPeriodStartTime.TabIndex = 11
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(268, 34)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(106, 21)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "نهاية الشيفت : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(18, 34)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(98, 21)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "بداية الشيفت:"
        '
        'Timer1
        '
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(663, 1)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 353
        '
        'frmWorkPeriodReport
        '
        Me.AllowResize = False
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(694, 225)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmWorkPeriodReport"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تقارير الشيفت"
        Me.TextColor = System.Drawing.Color.White
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnViewReport As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbWorkPeriodEndTime As System.Windows.Forms.ComboBox
    Friend WithEvents cmbWorkPeriodStartTime As System.Windows.Forms.ComboBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents MetroSetCheckBox1 As Guna.UI2.WinForms.Guna2CheckBox
End Class
