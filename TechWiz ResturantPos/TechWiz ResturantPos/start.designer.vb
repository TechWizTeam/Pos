<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class start
    Inherits System.Windows.Forms.Form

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
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.guna2ShadowForm1 = New Guna.UI2.WinForms.Guna2ShadowForm(Me.components)
        Me.guna2AnimateWindow1 = New Guna.UI2.WinForms.Guna2AnimateWindow(Me.components)
        Me.guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.label1 = New System.Windows.Forms.Label()
        Me.guna2CircleProgressBar1 = New Guna.UI2.WinForms.Guna2CircleProgressBar()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label4 = New System.Windows.Forms.Label()
        Me.label3 = New System.Windows.Forms.Label()
        Me.label_val = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Timer3 = New System.Windows.Forms.Timer(Me.components)
        Me.guna2PictureBox1 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.guna2CircleProgressBar1.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.guna2PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        '
        'Timer2
        '
        Me.Timer2.Interval = 1
        '
        'guna2Elipse1
        '
        Me.guna2Elipse1.BorderRadius = 22
        '
        'guna2AnimateWindow1
        '
        Me.guna2AnimateWindow1.TargetForm = Me
        '
        'guna2DragControl1
        '
        Me.guna2DragControl1.DockIndicatorTransparencyValue = 0.6R
        Me.guna2DragControl1.UseTransparentDrag = True
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.BackColor = System.Drawing.Color.Transparent
        Me.label1.Font = New System.Drawing.Font("Bahnschrift", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.Location = New System.Drawing.Point(866, 1039)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(65, 16)
        Me.label1.TabIndex = 1
        Me.label1.Text = "Loading ..."
        '
        'guna2CircleProgressBar1
        '
        Me.guna2CircleProgressBar1.BackColor = System.Drawing.Color.Transparent
        Me.guna2CircleProgressBar1.Controls.Add(Me.Label7)
        Me.guna2CircleProgressBar1.Controls.Add(Me.PictureBox3)
        Me.guna2CircleProgressBar1.Controls.Add(Me.PictureBox2)
        Me.guna2CircleProgressBar1.Controls.Add(Me.Label6)
        Me.guna2CircleProgressBar1.Controls.Add(Me.PictureBox1)
        Me.guna2CircleProgressBar1.Controls.Add(Me.label5)
        Me.guna2CircleProgressBar1.Controls.Add(Me.label4)
        Me.guna2CircleProgressBar1.Controls.Add(Me.label3)
        Me.guna2CircleProgressBar1.Controls.Add(Me.label_val)
        Me.guna2CircleProgressBar1.FillColor = System.Drawing.Color.Transparent
        Me.guna2CircleProgressBar1.FillThickness = 800
        Me.guna2CircleProgressBar1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.guna2CircleProgressBar1.ForeColor = System.Drawing.Color.White
        Me.guna2CircleProgressBar1.Location = New System.Drawing.Point(19, -495)
        Me.guna2CircleProgressBar1.Minimum = 0
        Me.guna2CircleProgressBar1.Name = "guna2CircleProgressBar1"
        Me.guna2CircleProgressBar1.ProgressColor = System.Drawing.Color.Navy
        Me.guna2CircleProgressBar1.ProgressColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.guna2CircleProgressBar1.ProgressThickness = 700
        Me.guna2CircleProgressBar1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.guna2CircleProgressBar1.Size = New System.Drawing.Size(1800, 1800)
        Me.guna2CircleProgressBar1.TabIndex = 0
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PictureBox3.Image = Global.ProFy_RPOS.My.Resources.Resources.image
        Me.PictureBox3.Location = New System.Drawing.Point(953, 1160)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(190, 58)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 8
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PictureBox2.Image = Global.ProFy_RPOS.My.Resources.Resources.site_logo
        Me.PictureBox2.Location = New System.Drawing.Point(3, 493)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(149, 130)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 7
        Me.PictureBox2.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Snap ITC", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(799, 924)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(195, 31)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "ProFy RPOS"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.ProFy_RPOS.My.Resources.Resources._45927883
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PictureBox1.Location = New System.Drawing.Point(845, 781)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(108, 137)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 4
        Me.PictureBox1.TabStop = False
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.BackColor = System.Drawing.Color.Transparent
        Me.label5.Font = New System.Drawing.Font("Arial", 45.75!, System.Drawing.FontStyle.Bold)
        Me.label5.ForeColor = System.Drawing.Color.White
        Me.label5.Location = New System.Drawing.Point(64, 823)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(522, 71)
        Me.label5.TabIndex = 5
        Me.label5.Text = "of your Business"
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.BackColor = System.Drawing.Color.Transparent
        Me.label4.Font = New System.Drawing.Font("Arial", 45.75!, System.Drawing.FontStyle.Bold)
        Me.label4.ForeColor = System.Drawing.Color.White
        Me.label4.Location = New System.Drawing.Point(64, 741)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(369, 71)
        Me.label4.TabIndex = 4
        Me.label4.Text = "to take care"
        '
        'label3
        '
        Me.label3.AutoSize = True
        Me.label3.BackColor = System.Drawing.Color.Transparent
        Me.label3.Font = New System.Drawing.Font("Arial", 45.75!, System.Drawing.FontStyle.Bold)
        Me.label3.ForeColor = System.Drawing.Color.White
        Me.label3.Location = New System.Drawing.Point(64, 670)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(243, 71)
        Me.label3.TabIndex = 3
        Me.label3.Text = "its time"
        '
        'label_val
        '
        Me.label_val.AutoSize = True
        Me.label_val.BackColor = System.Drawing.Color.Transparent
        Me.label_val.Font = New System.Drawing.Font("Bahnschrift Condensed", 90.0!)
        Me.label_val.ForeColor = System.Drawing.Color.FromArgb(CType(CType(77, Byte), Integer), CType(CType(186, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.label_val.Location = New System.Drawing.Point(276, 935)
        Me.label_val.Name = "label_val"
        Me.label_val.Size = New System.Drawing.Size(110, 144)
        Me.label_val.TabIndex = 2
        Me.label_val.Text = "0"
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(499, 901)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Label2"
        '
        'guna2PictureBox1
        '
        Me.guna2PictureBox1.ImageRotate = 0!
        Me.guna2PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.guna2PictureBox1.Name = "guna2PictureBox1"
        Me.guna2PictureBox1.Size = New System.Drawing.Size(300, 200)
        Me.guna2PictureBox1.TabIndex = 0
        Me.guna2PictureBox1.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Snap ITC", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(900, 1225)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(289, 15)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "It's Easy To Play But Hard to be MVP"
        '
        'start
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1208, 754)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.guna2CircleProgressBar1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "start"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "start"
        Me.guna2CircleProgressBar1.ResumeLayout(False)
        Me.guna2CircleProgressBar1.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.guna2PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Private WithEvents guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Private WithEvents guna2ShadowForm1 As Guna.UI2.WinForms.Guna2ShadowForm
    Private WithEvents guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Private WithEvents label1 As Label
    Private WithEvents guna2CircleProgressBar1 As Guna.UI2.WinForms.Guna2CircleProgressBar
    Private WithEvents Timer3 As Timer
    Friend WithEvents PictureBox1 As PictureBox
    Private label5 As Label
    Private label4 As Label
    Private label3 As Label
    Private label_val As Label
    Private guna2PictureBox1 As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents guna2AnimateWindow1 As Guna.UI2.WinForms.Guna2AnimateWindow
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label7 As Label
End Class
