Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Update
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
        Me.MetroSetLabel2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.MetroSetControlBox1 = New MetroSet_UI.Controls.MetroSetControlBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New MetroSet_UI.Controls.MetroSetProgressBar()
        Me.SuspendLayout()
        '
        'MetroSetLabel2
        '
        Me.MetroSetLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.MetroSetLabel2.IsDerivedStyle = True
        Me.MetroSetLabel2.Location = New System.Drawing.Point(67, 95)
        Me.MetroSetLabel2.Name = "MetroSetLabel2"
        Me.MetroSetLabel2.Size = New System.Drawing.Size(179, 23)
        Me.MetroSetLabel2.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetLabel2.StyleManager = Nothing
        Me.MetroSetLabel2.TabIndex = 8
        Me.MetroSetLabel2.Text = "جاري تثبيت التحديث برجاء الانتظار"
        Me.MetroSetLabel2.ThemeAuthor = "Narwin"
        Me.MetroSetLabel2.ThemeName = "MetroLite"
        '
        'MetroSetControlBox1
        '
        Me.MetroSetControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MetroSetControlBox1.CloseHoverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.MetroSetControlBox1.CloseHoverForeColor = System.Drawing.Color.White
        Me.MetroSetControlBox1.CloseNormalForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.DisabledForeColor = System.Drawing.Color.DimGray
        Me.MetroSetControlBox1.IsDerivedStyle = True
        Me.MetroSetControlBox1.Location = New System.Drawing.Point(200, 2)
        Me.MetroSetControlBox1.MaximizeBox = False
        Me.MetroSetControlBox1.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetControlBox1.MaximizeHoverForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.MaximizeNormalForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.MinimizeBox = False
        Me.MetroSetControlBox1.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetControlBox1.MinimizeHoverForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.MinimizeNormalForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.Name = "MetroSetControlBox1"
        Me.MetroSetControlBox1.Size = New System.Drawing.Size(100, 25)
        Me.MetroSetControlBox1.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetControlBox1.StyleManager = Nothing
        Me.MetroSetControlBox1.TabIndex = 6
        Me.MetroSetControlBox1.Text = "MetroSetControlBox1"
        Me.MetroSetControlBox1.ThemeAuthor = "Narwin"
        Me.MetroSetControlBox1.ThemeName = "MetroLite"
        '
        'Timer1
        '
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(140, 152)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 22)
        Me.Label1.TabIndex = 10
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ProgressBar1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ProgressBar1.DisabledBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ProgressBar1.DisabledBorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ProgressBar1.DisabledProgressColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.ProgressBar1.IsDerivedStyle = True
        Me.ProgressBar1.Location = New System.Drawing.Point(3, 127)
        Me.ProgressBar1.Maximum = 100
        Me.ProgressBar1.Minimum = 0
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Orientation = MetroSet_UI.Enums.ProgressOrientation.Horizontal
        Me.ProgressBar1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.ProgressBar1.Size = New System.Drawing.Size(297, 23)
        Me.ProgressBar1.Style = MetroSet_UI.Enums.Style.Light
        Me.ProgressBar1.StyleManager = Nothing
        Me.ProgressBar1.TabIndex = 11
        Me.ProgressBar1.Text = "MetroSetProgressBar1"
        Me.ProgressBar1.ThemeAuthor = "Narwin"
        Me.ProgressBar1.ThemeName = "MetroLite"
        Me.ProgressBar1.Value = 0
        '
        'Update
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(303, 184)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MetroSetLabel2)
        Me.Controls.Add(Me.MetroSetControlBox1)
        Me.Name = "Update"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Installing Update"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MetroSetLabel2 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents MetroSetControlBox1 As MetroSet_UI.Controls.MetroSetControlBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label1 As Label
    Friend WithEvents ProgressBar1 As MetroSet_UI.Controls.MetroSetProgressBar
End Class
