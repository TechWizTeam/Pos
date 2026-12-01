Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class barcode



    Dim PrintDoc As Printing.PrintDocument = New Printing.PrintDocument()
    Dim pd_PrintDialog As New PrintDialog
    ' Dim MyImage As System.Drawing.Image = PicBarCode.BackgroundImage


    Private Sub TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtbarcode.KeyPress

    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtbarcode.TextChanged

        PicBarCode.Image = Code128(txtbarcode.Text, "A")


        nud_MarginHBrcode.Value = PicBarCode.Image.Height
        nud_MarginWBrcode.Value = PicBarCode.Image.Width
        If txtbarcode.TextLength > 8 Then
            nud_MarginHBrcode.Value = 80
            nud_MarginWBrcode.Value = 133
            nud_MarginH.Value = 0
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try


            'Save the barcode image
            If txtbarcode.Text = "" Then 'Barcode is empty
                MsgBox("Please make sure you type the text to be converted to a barcode")
                Exit Sub
            Else
                Dim SaveFileDialog1 As New SaveFileDialog()
                SaveFileDialog1.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) ' "c:\" 
                SaveFileDialog1.Filter = "All files (*.*)|*.*|Bitmap files (*.bmp)|*.bmp"
                SaveFileDialog1.FilterIndex = 2
                SaveFileDialog1.RestoreDirectory = True
                SaveFileDialog1.ShowDialog()
                If SaveFileDialog1.FileName <> "" Then
                    'PicBarCode.BackgroundImage.Save(SaveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Bmp)
                    PicBarCode.Image.Save(SaveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Bmp)
                End If
            End If
        Catch ex As Exception
            MsgBox(Err.Description)
        End Try
    End Sub


    '******************************************************
    '******************************************************
    '******************************************************
    '******************************************************



    '' تم ايقاف هذا الاجراء و لم يعد يستخدم و ترك مؤقتا 
    'Public Sub PrintBarCodeV()

    '    pd_PrintDialog.UseEXDialog = True
    '    pd_PrintDialog.AllowPrintToFile = False

    '    'تحديد عدد النسخ المراد طباعتها
    '    pd_PrintDialog.PrinterSettings.Copies = nud_Count.Value

    '    'عرض صندوق حوار اختيار الطابعة
    '    If pd_PrintDialog.ShowDialog = Windows.Forms.DialogResult.OK Then
    '        PrintDoc.PrinterSettings = pd_PrintDialog.PrinterSettings
    '        AddHandler PrintDoc.PrintPage, AddressOf PrintDocHandler

    '    End If

    'End Sub

    Dim a7a As Boolean
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        Try


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText1 As String = "select barcode from items where barcode=@d1"
            ModClasses.cmd = New SqlCommand(cmdText1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtbarcode.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            a7a = ModClasses.rdr.Read()

            If a7a Then
                ModClasses.con = New SqlConnection(cs)
                ModClasses.con.Open()
                Dim cmdText As String = String.Concat(New String() {"update items set item=@d2,price=@d3,text_left=@d4,text_up=@d5,barcode_left=@d6,bacrode_up=@d7,font_size=@d8,barcode_w=@d9,barcode_h=@d10,price_up=@d11,price_left=@d12,qty=@d13,cost=@d14 where barcode=@d1"})
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                cmd.Parameters.AddWithValue("@d1", txtbarcode.Text)

                cmd.Parameters.AddWithValue("@d2", item.Text)

                cmd.Parameters.AddWithValue("@d3", price.Text)

                cmd.Parameters.AddWithValue("@d4", NumericUpDown1.Text)

                cmd.Parameters.AddWithValue("@d5", NumericUpDown2.Text)

                cmd.Parameters.AddWithValue("@d6", nud_MarginH.Text)

                cmd.Parameters.AddWithValue("@d7", nud_MarginW.Text)

                cmd.Parameters.AddWithValue("@d8", NumericUpDown3.Text)

                cmd.Parameters.AddWithValue("@d9", nud_MarginWBrcode.Text)

                cmd.Parameters.AddWithValue("@d10", nud_MarginHBrcode.Text)

                cmd.Parameters.AddWithValue("@d11", NumericUpDown6.Text)

                cmd.Parameters.AddWithValue("@d12", NumericUpDown5.Text)
                cmd.Parameters.AddWithValue("@d13", nud_Count.Value)
                cmd.Parameters.AddWithValue("@d14", cost.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()
                Dim flag60 As Boolean = ModClasses.rdr IsNot Nothing
                If flag60 Then
                    ModClasses.rdr.Close()
                End If

            Else

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = String.Concat(New String() {"insert into items(barcode,item,price,text_left,text_up,barcode_left,bacrode_up,font_size,barcode_w,barcode_h,price_up,price_left,qty,cost) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14)"})
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                cmd.Parameters.AddWithValue("@d1", txtbarcode.Text)

                cmd.Parameters.AddWithValue("@d2", item.Text)

                cmd.Parameters.AddWithValue("@d3", price.Text)

                cmd.Parameters.AddWithValue("@d4", NumericUpDown1.Text)

                cmd.Parameters.AddWithValue("@d5", NumericUpDown2.Text)

                cmd.Parameters.AddWithValue("@d6", nud_MarginH.Text)

                cmd.Parameters.AddWithValue("@d7", nud_MarginW.Text)

                cmd.Parameters.AddWithValue("@d8", NumericUpDown3.Text)

                cmd.Parameters.AddWithValue("@d9", nud_MarginWBrcode.Text)

                cmd.Parameters.AddWithValue("@d10", nud_MarginHBrcode.Text)

                cmd.Parameters.AddWithValue("@d11", NumericUpDown6.Text)

                cmd.Parameters.AddWithValue("@d12", NumericUpDown5.Text)
                cmd.Parameters.AddWithValue("@d13", nud_Count.Value)
                cmd.Parameters.AddWithValue("@d14", cost.Text)
                ModClasses.cmd.ExecuteReader()
                ModClasses.con.Close()


            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")

        End Try

        'Barcode printing
        'If TextBox3.Text = "" Then 'Barcode is empty
        '    MsgBox("Please make sure you type the text to be converted to a barcode")
        '    Exit Sub
        'Else

        pd_PrintDialog.UseEXDialog = True
        pd_PrintDialog.AllowPrintToFile = False
        'Specifies the number of copies to print.
        pd_PrintDialog.PrinterSettings.Copies = nud_Count.Value


        If pd_PrintDialog.ShowDialog = Windows.Forms.DialogResult.OK Then

            PrintDoc.PrinterSettings = pd_PrintDialog.PrinterSettings



            AddHandler PrintDoc.PrintPage, AddressOf PrintDocHandler
            'Print
            PrintDoc.Print()

        ElseIf pd_PrintDialog.ShowDialog = Windows.Forms.DialogResult.Cancel Then
            Exit Sub

        End If

    End Sub
    'This is the event handler for printing bar codes
    Private Sub PrintDocHandler(ByVal sender As Object, ByVal ev As Printing.PrintPageEventArgs)
        Dim printFont10_Normal As New Font("Calibri", 14, FontStyle.Bold, GraphicsUnit.Point)
        ev.Graphics.DrawString(item.Text, New Font("times new roman", NumericUpDown3.Value, FontStyle.Bold), New SolidBrush(Color.DarkBlue), NumericUpDown1.Value, NumericUpDown2.Value)
        ev.Graphics.DrawString(price.Text + " L.E", New Font("times new roman", 10, FontStyle.Bold), New SolidBrush(Color.DarkBlue), NumericUpDown5.Value, NumericUpDown6.Value)

        ev.Graphics.DrawImage(PicBarCode.Image, nud_MarginH.Value, nud_MarginW.Value, nud_MarginWBrcode.Value, nud_MarginHBrcode.Value)


    End Sub

    Private Sub butPageSetup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'PageSetup

        PageSetupDialog1.Document = PrintDoc
        PageSetupDialog1.ShowDialog()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Print preview
        'If TextBox3.Text = "" Then 'Barcode is empty
        '    MsgBox("Please make sure you type the text to be converted to a barcode")
        '    Exit Sub
        'Else
        AddHandler PrintDoc.PrintPage, AddressOf PrintDocHandler

        'Specifies the number of copies to print
        pd_PrintDialog.PrinterSettings.Copies = nud_Count.Value



        PrintPreviewDialog1.Document = PrintDoc
        PrintPreviewDialog1.ShowDialog()

        'End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Write the product name on the barcode label
        Dim a As Graphics = PicBarCode.CreateGraphics
        a.DrawString(item.Text, Me.Font, Brushes.Black, 100, 5)

        'Me.PicBarCode.Image = PicBarCode.BackgroundImage



        ' Dim Bmp As New Bitmap(PicBarCode.Image)
        ' Dim Graphics1 As Graphics = Graphics.FromImage(Bmp)
        ' Dim Font1 As Font = New Font("Comic Sans MS", 20, FontStyle.Bold, GraphicsUnit.Pixel)
        ' Dim Brush1 As New SolidBrush(Color.FromArgb(92, 230, 80, 120))
        'Graphics1.DrawString(TextBox1.Text, Me.Font, Brushes.Black, 100, 5)
        'PicBarCode.Image = Bmp

    End Sub





    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'BarcodeDataSet.items' table. You can move, or remove it, as needed.

    End Sub

    Private Sub prnt_doc_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles prnt_doc.PrintPage

    End Sub

    Private Sub ItemsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles ItemsBindingNavigatorSaveItem.Click

    End Sub


    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
    Public Function GenerateRandomString(ByRef iLength As Integer) As String
        Dim rdm As New Random()
        Dim allowChrs() As Char = "0123456789".ToCharArray()
        Dim sResult As String = ""

        For i As Integer = 0 To iLength - 1
            sResult += allowChrs(rdm.Next(0, allowChrs.Length))
        Next

        Return sResult
    End Function

    Private Sub barcode_FontChanged(sender As Object, e As EventArgs) Handles Me.FontChanged

    End Sub
End Class
