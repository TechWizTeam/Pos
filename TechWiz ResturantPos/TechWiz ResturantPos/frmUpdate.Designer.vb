Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUpdate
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
        Me.MetroSetProgressBar1 = New MetroSet_UI.Controls.MetroSetProgressBar()
        Me.MetroSetControlBox1 = New MetroSet_UI.Controls.MetroSetControlBox()
        Me.MetroSetLabel1 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.MetroSetLabel2 = New MetroSet_UI.Controls.MetroSetLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MetroSetProgressBar2 = New MetroSet_UI.Controls.MetroSetProgressBar()
        Me.SuspendLayout()
        '
        'MetroSetProgressBar1
        '
        Me.MetroSetProgressBar1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar1.DisabledBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar1.DisabledBorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar1.DisabledProgressColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetProgressBar1.IsDerivedStyle = True
        Me.MetroSetProgressBar1.Location = New System.Drawing.Point(15, 119)
        Me.MetroSetProgressBar1.Maximum = 100
        Me.MetroSetProgressBar1.Minimum = 0
        Me.MetroSetProgressBar1.Name = "MetroSetProgressBar1"
        Me.MetroSetProgressBar1.Orientation = MetroSet_UI.Enums.ProgressOrientation.Horizontal
        Me.MetroSetProgressBar1.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetProgressBar1.Size = New System.Drawing.Size(296, 27)
        Me.MetroSetProgressBar1.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetProgressBar1.StyleManager = Nothing
        Me.MetroSetProgressBar1.TabIndex = 1
        Me.MetroSetProgressBar1.Text = "MetroSetProgressBar1"
        Me.MetroSetProgressBar1.ThemeAuthor = "Narwin"
        Me.MetroSetProgressBar1.ThemeName = "MetroLite"
        Me.MetroSetProgressBar1.Value = 0
        '
        'MetroSetControlBox1
        '
        Me.MetroSetControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MetroSetControlBox1.CloseHoverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.MetroSetControlBox1.CloseHoverForeColor = System.Drawing.Color.White
        Me.MetroSetControlBox1.CloseNormalForeColor = System.Drawing.Color.Gray
        Me.MetroSetControlBox1.DisabledForeColor = System.Drawing.Color.DimGray
        Me.MetroSetControlBox1.IsDerivedStyle = True
        Me.MetroSetControlBox1.Location = New System.Drawing.Point(221, 2)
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
        Me.MetroSetControlBox1.TabIndex = 2
        Me.MetroSetControlBox1.Text = "MetroSetControlBox1"
        Me.MetroSetControlBox1.ThemeAuthor = "Narwin"
        Me.MetroSetControlBox1.ThemeName = "MetroLite"
        '
        'MetroSetLabel1
        '
        Me.MetroSetLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.MetroSetLabel1.IsDerivedStyle = True
        Me.MetroSetLabel1.Location = New System.Drawing.Point(108, 149)
        Me.MetroSetLabel1.Name = "MetroSetLabel1"
        Me.MetroSetLabel1.Size = New System.Drawing.Size(100, 23)
        Me.MetroSetLabel1.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetLabel1.StyleManager = Nothing
        Me.MetroSetLabel1.TabIndex = 3
        Me.MetroSetLabel1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.MetroSetLabel1.ThemeAuthor = "Narwin"
        Me.MetroSetLabel1.ThemeName = "MetroLite"
        '
        'MetroSetLabel2
        '
        Me.MetroSetLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.MetroSetLabel2.IsDerivedStyle = True
        Me.MetroSetLabel2.Location = New System.Drawing.Point(87, 93)
        Me.MetroSetLabel2.Name = "MetroSetLabel2"
        Me.MetroSetLabel2.Size = New System.Drawing.Size(145, 23)
        Me.MetroSetLabel2.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetLabel2.StyleManager = Nothing
        Me.MetroSetLabel2.TabIndex = 4
        Me.MetroSetLabel2.Text = "جاري التحديث برجاء الانتظار"
        Me.MetroSetLabel2.ThemeAuthor = "Narwin"
        Me.MetroSetLabel2.ThemeName = "MetroLite"
        '
        'Timer1
        '
        '
        'MetroSetProgressBar2
        '
        Me.MetroSetProgressBar2.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar2.DisabledBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar2.DisabledBorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.MetroSetProgressBar2.DisabledProgressColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetProgressBar2.IsDerivedStyle = True
        Me.MetroSetProgressBar2.Location = New System.Drawing.Point(42, 119)
        Me.MetroSetProgressBar2.Maximum = 100
        Me.MetroSetProgressBar2.Minimum = 0
        Me.MetroSetProgressBar2.Name = "MetroSetProgressBar2"
        Me.MetroSetProgressBar2.Orientation = MetroSet_UI.Enums.ProgressOrientation.Horizontal
        Me.MetroSetProgressBar2.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(65, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.MetroSetProgressBar2.Size = New System.Drawing.Size(10, 27)
        Me.MetroSetProgressBar2.Style = MetroSet_UI.Enums.Style.Light
        Me.MetroSetProgressBar2.StyleManager = Nothing
        Me.MetroSetProgressBar2.TabIndex = 5
        Me.MetroSetProgressBar2.Text = "MetroSetProgressBar2"
        Me.MetroSetProgressBar2.ThemeAuthor = "Narwin"
        Me.MetroSetProgressBar2.ThemeName = "MetroLite"
        Me.MetroSetProgressBar2.Value = 0
        Me.MetroSetProgressBar2.Visible = False
        '
        'frmUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(323, 179)
        Me.Controls.Add(Me.MetroSetProgressBar2)
        Me.Controls.Add(Me.MetroSetLabel2)
        Me.Controls.Add(Me.MetroSetLabel1)
        Me.Controls.Add(Me.MetroSetControlBox1)
        Me.Controls.Add(Me.MetroSetProgressBar1)
        Me.Name = "frmUpdate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "جاري التحديث "
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MetroSetProgressBar1 As MetroSet_UI.Controls.MetroSetProgressBar
    Friend WithEvents MetroSetControlBox1 As MetroSet_UI.Controls.MetroSetControlBox
    Friend WithEvents MetroSetLabel1 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents MetroSetLabel2 As MetroSet_UI.Controls.MetroSetLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents MetroSetProgressBar2 As MetroSet_UI.Controls.MetroSetProgressBar
End Class
