Imports MetroSet_UI.Forms
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmChangeRate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangeRate))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtRate = New System.Windows.Forms.TextBox()
        Me.btnOkay = New Guna.UI2.WinForms.Guna2Button()
        Me.lblSet = New System.Windows.Forms.Label()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnTAx = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA0 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTAComma = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA9 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA8 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA4 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA6 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA5 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA7 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA3 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA1 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTA2 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.txtNotes = New System.Windows.Forms.RichTextBox()
        Me.txtR = New System.Windows.Forms.TextBox()
        Me.Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(16, 85)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(123, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "أدخل السعر :"
        '
        'txtRate
        '
        Me.txtRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRate.Location = New System.Drawing.Point(21, 118)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(217, 35)
        Me.txtRate.TabIndex = 0
        Me.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnOkay
        '
        Me.btnOkay.Animated = True
        Me.btnOkay.BackColor = System.Drawing.Color.Transparent
        Me.btnOkay.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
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
        Me.btnOkay.HoverState.Parent = Me.btnOkay
        Me.btnOkay.Location = New System.Drawing.Point(307, 118)
        Me.btnOkay.Name = "btnOkay"
        Me.btnOkay.ShadowDecoration.Parent = Me.btnOkay
        Me.btnOkay.Size = New System.Drawing.Size(106, 35)
        Me.btnOkay.TabIndex = 1
        Me.btnOkay.Text = "تأكيد"
        '
        'lblSet
        '
        Me.lblSet.AutoSize = True
        Me.lblSet.Location = New System.Drawing.Point(21, 78)
        Me.lblSet.Name = "lblSet"
        Me.lblSet.Size = New System.Drawing.Size(37, 22)
        Me.lblSet.TabIndex = 2
        Me.lblSet.Text = "Set"
        Me.lblSet.Visible = False
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 3
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.TableLayoutPanel3.Controls.Add(Me.btnTAx, 2, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA0, 1, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTAComma, 0, 3)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA9, 2, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA8, 1, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA4, 0, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA6, 2, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA5, 1, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA7, 0, 2)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA3, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA1, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnTA2, 1, 0)
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(21, 175)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 4
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(383, 230)
        Me.TableLayoutPanel3.TabIndex = 384
        '
        'btnTAx
        '
        Me.btnTAx.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTAx.Animated = True
        Me.btnTAx.BackColor = System.Drawing.Color.Transparent
        Me.btnTAx.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.BorderRadius = 10
        Me.btnTAx.BorderThickness = 1
        Me.btnTAx.CheckedState.Parent = Me.btnTAx
        Me.btnTAx.CustomImages.Parent = Me.btnTAx
        Me.btnTAx.FillColor = System.Drawing.Color.White
        Me.btnTAx.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTAx.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTAx.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAx.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTAx.HoverState.Parent = Me.btnTAx
        Me.btnTAx.Location = New System.Drawing.Point(257, 174)
        Me.btnTAx.Name = "btnTAx"
        Me.btnTAx.ShadowDecoration.Parent = Me.btnTAx
        Me.btnTAx.Size = New System.Drawing.Size(123, 53)
        Me.btnTAx.TabIndex = 18
        Me.btnTAx.Text = "X"
        '
        'btnTA0
        '
        Me.btnTA0.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA0.Animated = True
        Me.btnTA0.BackColor = System.Drawing.Color.Transparent
        Me.btnTA0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.BorderRadius = 10
        Me.btnTA0.BorderThickness = 1
        Me.btnTA0.CheckedState.Parent = Me.btnTA0
        Me.btnTA0.CustomImages.Parent = Me.btnTA0
        Me.btnTA0.FillColor = System.Drawing.Color.White
        Me.btnTA0.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA0.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA0.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA0.HoverState.Parent = Me.btnTA0
        Me.btnTA0.Location = New System.Drawing.Point(130, 174)
        Me.btnTA0.Name = "btnTA0"
        Me.btnTA0.ShadowDecoration.Parent = Me.btnTA0
        Me.btnTA0.Size = New System.Drawing.Size(121, 53)
        Me.btnTA0.TabIndex = 17
        Me.btnTA0.Text = "0"
        '
        'btnTAComma
        '
        Me.btnTAComma.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTAComma.Animated = True
        Me.btnTAComma.BackColor = System.Drawing.Color.Transparent
        Me.btnTAComma.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.BorderRadius = 10
        Me.btnTAComma.BorderThickness = 1
        Me.btnTAComma.CheckedState.Parent = Me.btnTAComma
        Me.btnTAComma.CustomImages.Parent = Me.btnTAComma
        Me.btnTAComma.FillColor = System.Drawing.Color.White
        Me.btnTAComma.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTAComma.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTAComma.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTAComma.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTAComma.HoverState.Parent = Me.btnTAComma
        Me.btnTAComma.Location = New System.Drawing.Point(3, 174)
        Me.btnTAComma.Name = "btnTAComma"
        Me.btnTAComma.ShadowDecoration.Parent = Me.btnTAComma
        Me.btnTAComma.Size = New System.Drawing.Size(121, 53)
        Me.btnTAComma.TabIndex = 16
        Me.btnTAComma.Text = "."
        '
        'btnTA9
        '
        Me.btnTA9.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA9.Animated = True
        Me.btnTA9.BackColor = System.Drawing.Color.Transparent
        Me.btnTA9.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.BorderRadius = 10
        Me.btnTA9.BorderThickness = 1
        Me.btnTA9.CheckedState.Parent = Me.btnTA9
        Me.btnTA9.CustomImages.Parent = Me.btnTA9
        Me.btnTA9.FillColor = System.Drawing.Color.White
        Me.btnTA9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA9.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA9.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA9.HoverState.Parent = Me.btnTA9
        Me.btnTA9.Location = New System.Drawing.Point(257, 117)
        Me.btnTA9.Name = "btnTA9"
        Me.btnTA9.ShadowDecoration.Parent = Me.btnTA9
        Me.btnTA9.Size = New System.Drawing.Size(123, 51)
        Me.btnTA9.TabIndex = 15
        Me.btnTA9.Text = "9"
        '
        'btnTA8
        '
        Me.btnTA8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA8.Animated = True
        Me.btnTA8.BackColor = System.Drawing.Color.Transparent
        Me.btnTA8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.BorderRadius = 10
        Me.btnTA8.BorderThickness = 1
        Me.btnTA8.CheckedState.Parent = Me.btnTA8
        Me.btnTA8.CustomImages.Parent = Me.btnTA8
        Me.btnTA8.FillColor = System.Drawing.Color.White
        Me.btnTA8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA8.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA8.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA8.HoverState.Parent = Me.btnTA8
        Me.btnTA8.Location = New System.Drawing.Point(130, 117)
        Me.btnTA8.Name = "btnTA8"
        Me.btnTA8.ShadowDecoration.Parent = Me.btnTA8
        Me.btnTA8.Size = New System.Drawing.Size(121, 51)
        Me.btnTA8.TabIndex = 14
        Me.btnTA8.Text = "8"
        '
        'btnTA4
        '
        Me.btnTA4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA4.Animated = True
        Me.btnTA4.BackColor = System.Drawing.Color.Transparent
        Me.btnTA4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.BorderRadius = 10
        Me.btnTA4.BorderThickness = 1
        Me.btnTA4.CheckedState.Parent = Me.btnTA4
        Me.btnTA4.CustomImages.Parent = Me.btnTA4
        Me.btnTA4.FillColor = System.Drawing.Color.White
        Me.btnTA4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA4.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA4.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA4.HoverState.Parent = Me.btnTA4
        Me.btnTA4.Location = New System.Drawing.Point(3, 60)
        Me.btnTA4.Name = "btnTA4"
        Me.btnTA4.ShadowDecoration.Parent = Me.btnTA4
        Me.btnTA4.Size = New System.Drawing.Size(121, 51)
        Me.btnTA4.TabIndex = 30
        Me.btnTA4.Text = "4"
        '
        'btnTA6
        '
        Me.btnTA6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA6.Animated = True
        Me.btnTA6.BackColor = System.Drawing.Color.Transparent
        Me.btnTA6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.BorderRadius = 10
        Me.btnTA6.BorderThickness = 1
        Me.btnTA6.CheckedState.Parent = Me.btnTA6
        Me.btnTA6.CustomImages.Parent = Me.btnTA6
        Me.btnTA6.FillColor = System.Drawing.Color.White
        Me.btnTA6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA6.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA6.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA6.HoverState.Parent = Me.btnTA6
        Me.btnTA6.Location = New System.Drawing.Point(257, 60)
        Me.btnTA6.Name = "btnTA6"
        Me.btnTA6.ShadowDecoration.Parent = Me.btnTA6
        Me.btnTA6.Size = New System.Drawing.Size(123, 51)
        Me.btnTA6.TabIndex = 12
        Me.btnTA6.Text = "6"
        '
        'btnTA5
        '
        Me.btnTA5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA5.Animated = True
        Me.btnTA5.BackColor = System.Drawing.Color.Transparent
        Me.btnTA5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.BorderRadius = 10
        Me.btnTA5.BorderThickness = 1
        Me.btnTA5.CheckedState.Parent = Me.btnTA5
        Me.btnTA5.CustomImages.Parent = Me.btnTA5
        Me.btnTA5.FillColor = System.Drawing.Color.White
        Me.btnTA5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA5.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA5.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA5.HoverState.Parent = Me.btnTA5
        Me.btnTA5.Location = New System.Drawing.Point(130, 60)
        Me.btnTA5.Name = "btnTA5"
        Me.btnTA5.ShadowDecoration.Parent = Me.btnTA5
        Me.btnTA5.Size = New System.Drawing.Size(121, 51)
        Me.btnTA5.TabIndex = 11
        Me.btnTA5.Text = "5"
        '
        'btnTA7
        '
        Me.btnTA7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA7.Animated = True
        Me.btnTA7.BackColor = System.Drawing.Color.Transparent
        Me.btnTA7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.BorderRadius = 10
        Me.btnTA7.BorderThickness = 1
        Me.btnTA7.CheckedState.Parent = Me.btnTA7
        Me.btnTA7.CustomImages.Parent = Me.btnTA7
        Me.btnTA7.FillColor = System.Drawing.Color.White
        Me.btnTA7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA7.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA7.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA7.HoverState.Parent = Me.btnTA7
        Me.btnTA7.Location = New System.Drawing.Point(3, 117)
        Me.btnTA7.Name = "btnTA7"
        Me.btnTA7.ShadowDecoration.Parent = Me.btnTA7
        Me.btnTA7.Size = New System.Drawing.Size(121, 51)
        Me.btnTA7.TabIndex = 13
        Me.btnTA7.Text = "7"
        '
        'btnTA3
        '
        Me.btnTA3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA3.Animated = True
        Me.btnTA3.BackColor = System.Drawing.Color.Transparent
        Me.btnTA3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.BorderRadius = 10
        Me.btnTA3.BorderThickness = 1
        Me.btnTA3.CheckedState.Parent = Me.btnTA3
        Me.btnTA3.CustomImages.Parent = Me.btnTA3
        Me.btnTA3.FillColor = System.Drawing.Color.White
        Me.btnTA3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA3.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA3.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA3.HoverState.Parent = Me.btnTA3
        Me.btnTA3.Location = New System.Drawing.Point(257, 3)
        Me.btnTA3.Name = "btnTA3"
        Me.btnTA3.ShadowDecoration.Parent = Me.btnTA3
        Me.btnTA3.Size = New System.Drawing.Size(123, 51)
        Me.btnTA3.TabIndex = 9
        Me.btnTA3.Text = "3"
        '
        'btnTA1
        '
        Me.btnTA1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA1.Animated = True
        Me.btnTA1.BackColor = System.Drawing.Color.Transparent
        Me.btnTA1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.BorderRadius = 10
        Me.btnTA1.BorderThickness = 1
        Me.btnTA1.CheckedState.Parent = Me.btnTA1
        Me.btnTA1.CustomImages.Parent = Me.btnTA1
        Me.btnTA1.FillColor = System.Drawing.Color.White
        Me.btnTA1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA1.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA1.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA1.HoverState.Parent = Me.btnTA1
        Me.btnTA1.Location = New System.Drawing.Point(3, 3)
        Me.btnTA1.Name = "btnTA1"
        Me.btnTA1.ShadowDecoration.Parent = Me.btnTA1
        Me.btnTA1.Size = New System.Drawing.Size(121, 51)
        Me.btnTA1.TabIndex = 7
        Me.btnTA1.Text = "1"
        '
        'btnTA2
        '
        Me.btnTA2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTA2.Animated = True
        Me.btnTA2.BackColor = System.Drawing.Color.Transparent
        Me.btnTA2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.BorderRadius = 10
        Me.btnTA2.BorderThickness = 1
        Me.btnTA2.CheckedState.Parent = Me.btnTA2
        Me.btnTA2.CustomImages.Parent = Me.btnTA2
        Me.btnTA2.FillColor = System.Drawing.Color.White
        Me.btnTA2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTA2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnTA2.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnTA2.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnTA2.HoverState.Parent = Me.btnTA2
        Me.btnTA2.Location = New System.Drawing.Point(130, 3)
        Me.btnTA2.Name = "btnTA2"
        Me.btnTA2.ShadowDecoration.Parent = Me.btnTA2
        Me.btnTA2.Size = New System.Drawing.Size(121, 51)
        Me.btnTA2.TabIndex = 8
        Me.btnTA2.Text = "2"
        '
        'btnClear
        '
        Me.btnClear.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClear.Animated = True
        Me.btnClear.BackColor = System.Drawing.Color.Transparent
        Me.btnClear.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnClear.BorderRadius = 10
        Me.btnClear.BorderThickness = 1
        Me.btnClear.CheckedState.Parent = Me.btnClear
        Me.btnClear.CustomImages.Parent = Me.btnClear
        Me.btnClear.FillColor = System.Drawing.Color.White
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnClear.HoverState.BorderColor = System.Drawing.Color.Navy
        Me.btnClear.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.btnClear.HoverState.ForeColor = System.Drawing.Color.White
        Me.btnClear.HoverState.Parent = Me.btnClear
        Me.btnClear.Location = New System.Drawing.Point(239, 118)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.ShadowDecoration.Parent = Me.btnClear
        Me.btnClear.Size = New System.Drawing.Size(62, 35)
        Me.btnClear.TabIndex = 385
        Me.btnClear.Text = "مسح"
        '
        'txtNotes
        '
        Me.txtNotes.Location = New System.Drawing.Point(343, 78)
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(61, 30)
        Me.txtNotes.TabIndex = 386
        Me.txtNotes.Text = ""
        Me.txtNotes.Visible = False
        '
        'txtR
        '
        Me.txtR.Location = New System.Drawing.Point(249, 85)
        Me.txtR.Name = "txtR"
        Me.txtR.Size = New System.Drawing.Size(53, 27)
        Me.txtR.TabIndex = 389
        Me.txtR.Visible = False
        '
        'Guna2ControlBox1
        '
        Me.Guna2ControlBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2ControlBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2ControlBox1.HoverState.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.IconColor = System.Drawing.Color.White
        Me.Guna2ControlBox1.Location = New System.Drawing.Point(383, 3)
        Me.Guna2ControlBox1.Name = "Guna2ControlBox1"
        Me.Guna2ControlBox1.ShadowDecoration.Parent = Me.Guna2ControlBox1
        Me.Guna2ControlBox1.Size = New System.Drawing.Size(30, 28)
        Me.Guna2ControlBox1.TabIndex = 397
        '
        'frmChangeRate
        '
        Me.AcceptButton = Me.btnOkay
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BorderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(419, 412)
        Me.Controls.Add(Me.Guna2ControlBox1)
        Me.Controls.Add(Me.txtR)
        Me.Controls.Add(Me.txtNotes)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Controls.Add(Me.lblSet)
        Me.Controls.Add(Me.btnOkay)
        Me.Controls.Add(Me.txtRate)
        Me.Controls.Add(Me.Label1)
        Me.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmChangeRate"
        Me.SmallLineColor1 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.SmallLineColor2 = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تغيير السعر"
        Me.TextColor = System.Drawing.Color.White
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents btnOkay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblSet As System.Windows.Forms.Label
    Friend WithEvents TableLayoutPanel3 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnTAx As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA0 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTAComma As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA9 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA8 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA4 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA6 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA5 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA7 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA3 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTA2 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtNotes As System.Windows.Forms.RichTextBox
    Friend WithEvents txtR As System.Windows.Forms.TextBox
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
End Class
