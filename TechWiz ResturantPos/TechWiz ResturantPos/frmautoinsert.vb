Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.Office.Interop
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmautoinsert
    Public Sub fillCombo()




        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT distinct RTRIM(category) FROM auto_insert order by 1", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw2.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw2.Rows.Add(New Object() {ModClasses.rdr(0)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026AA RID: 9898 RVA: 0x001A4D28 File Offset: 0x001A2F28

    ' Token: 0x060026AB RID: 9899 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub
    Dim a7a As Boolean
    ' Token: 0x060026AC RID: 9900 RVA: 0x001A4DCC File Offset: 0x001A2FCC
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            For Each row As DataGridViewRow In dgw2.Rows



                Try
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Category(CategoryName,VAT,ST,SC,BackColor,Kitchen) VALUES (@d1,@d2,@d3,@d4,@d5,@d6)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", row.Cells(0).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Val(0))
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Val(0))
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Val(0))
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.btnUIColor.BackColor.ToArgb())
                    ModClasses.cmd.Parameters.AddWithValue("@d6", "Items")


                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()

                Catch ex As Exception

                End Try

            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try



        Try

            For Each row As DataGridViewRow In dgw.Rows

                Try


                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,barcode) VALUES (@d1,@d2,@d3,@d4,@d5,@d6)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", row.Cells(6).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", row.Cells(3).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Val(0))
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.btnUIColor.BackColor.ToArgb())
                    ModClasses.cmd.Parameters.AddWithValue("@d6", row.Cells(0).Value)


                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                Catch ex As Exception

                End Try

                Try
                    auto()
                Catch ex As Exception

                End Try


                Try




                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Product(PID,ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (@d0,@d1,@d2,@d3,@d4,@d5,@d6,@d8,@d7)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d0", txtID.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", row.Cells(6).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", "")
                    ModClasses.cmd.Parameters.AddWithValue("@d5", "1")
                    ModClasses.cmd.Parameters.AddWithValue("@d6", Val(row.Cells(4).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d7", row.Cells(0).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d8", "1")

                    ModClasses.cmd.ExecuteNonQuery()




                    ModClasses.con.Close()
                Catch ex As Exception

                End Try




                Try




                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into auto_pay(PID,ProductName, hous,qty, cost,total,barcode) VALUES (@d0,@d1,@d2,@d3,@d4,@d5,@d6)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d0", txtID.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", "مخزن مبيعات")
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Val(row.Cells(2).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Val(row.Cells(4).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Val(row.Cells(7).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d6", row.Cells(1).Value)


                    ModClasses.cmd.ExecuteNonQuery()




                    ModClasses.con.Close()
                Catch ex As Exception

                End Try



                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty,barcode) values (@d1,@d2,@d3)"
                    cmd = New SqlCommand(cb3)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(1).Value)
                    cmd.Parameters.AddWithValue("@d2", Val(row.Cells(2).Value))
                    cmd.Parameters.AddWithValue("@d3", row.Cells(0).Value)

                    cmd.ExecuteNonQuery()
                    con.Close()
                Catch ex As Exception

                End Try


                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim cb3 As String = "Insert Into Temp_Stock(Warehouse,ProductID,Qty,HasExpiryDate,ExpiryDate) values (@d1,@d2,@d3,@d4,@d5)"
                    cmd = New SqlCommand(cb3)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", "مخزن مبيعات")
                    cmd.Parameters.AddWithValue("@d2", txtID.Text)
                    cmd.Parameters.AddWithValue("@d3", Val(row.Cells(2).Value))
                    cmd.Parameters.AddWithValue("@d4", "No")
                    cmd.Parameters.AddWithValue("@d5", "")
                    cmd.ExecuteNonQuery()
                    con.Close()
                Catch ex As Exception

                End Try







            Next
            MsgBox("تم الحفظ برجاء اكمال الفاتورة بالمشتريات", MsgBoxStyle.Information, "Erorr")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Sub fillUnit()
        Try
            con = New SqlConnection(cs)
            con.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Unit) FROM Product order by 1", con)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            Unit.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                Unit.Items.Add(drow(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(WarehouseName) FROM Warehouse", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            Warehouse.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                Warehouse.Items.Add(drow(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GenerateID() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 PID FROM Product ORDER BY PID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("PID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function
    Private Function GenerateID1() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 ST_ID FROM Stock_Store ORDER BY ST_ID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("ST_ID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function
    Sub auto()
        Try
            If txtID.Text = "" Then
                txtID.Text = GenerateID()
                txtProductCode.Text = "P-" + GenerateID()
            Else
                txtID.Text = Val(txtID.Text) + 1
                txtProductCode.Text = "P-" + txtID.Text
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
        Try
            '  txtST_ID.Text = GenerateID1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Public Sub Getdata()


        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  rtrim(barcode), rtrim(item), rtrim(Qty), rtrim(price), rtrim(Cost), rtrim(suplier), rtrim(category), rtrim(TotalCost) from auto_insert", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B1 RID: 9905 RVA: 0x001A5C6C File Offset: 0x001A3E6C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        For Each row As DataGridViewRow In dgw.Rows

            Try
                con = New SqlConnection(cs)
                con.Open()
                Dim ct As String = "select CategoryName from Category where CategoryName=@d1"
                cmd = New SqlCommand(ct)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                rdr = cmd.ExecuteReader()

                If rdr.Read() Then

                Else
                    con = New SqlConnection(cs)
                    con.Open()

                    Dim cb As String = "insert into Category(CategoryName,VAT,ST,SC,BackColor) VALUES (@d1," & "0.00" & "," & "0.00" & "," & "0.00" & ",@d2)"
                    cmd = New SqlCommand(cb)
                    cmd.Connection = con
                    cmd.Parameters.AddWithValue("@d1", row.Cells(2).Value)
                    cmd.Parameters.AddWithValue("@d2", btnUIColor.BackColor.ToArgb())
                    cmd.ExecuteReader()
                    con.Close()
                End If




            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            End Try

        Next
        MsgBox("All Done", MsgBoxStyle.Information, "Done")
    End Sub

    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellDoubleClick
        If Label7.Text = "items" Then
            Dim i As Integer
            i = dgw.CurrentRow.Index

            frmStockTransfer.Label10.Text = dgw.Item(0, i).Value
            frmStockTransfer.Label11.Text = dgw.Item(1, i).Value
            frmStockTransfer.Label12.Text = dgw.Item(2, i).Value
            frmStockTransfer.Label13.Text = dgw.Item(3, i).Value
            frmStockTransfer.Label14.Text = dgw.Item(4, i).Value
            frmStockTransfer.Label15.Text = dgw.Item(5, i).Value
            Me.Hide()
        End If


    End Sub

    ' Token: 0x060026B2 RID: 9906 RVA: 0x001A5C78 File Offset: 0x001A3E78
    Private Sub dgw_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles dgw.RowPostPaint
        ' The following expression was wrapped in a checked-expression
        Dim text As String = (e.RowIndex + 1).ToString()
        Dim sizeF As SizeF = e.Graphics.MeasureString(text, Me.Font)
        Dim flag As Boolean = Me.dgw.RowHeadersWidth < Convert.ToInt32(sizeF.Width + 20.0F)
        If flag Then
            Me.dgw.RowHeadersWidth = Convert.ToInt32(sizeF.Width + 20.0F)
        End If
        Dim controlText As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(text, Me.Font, controlText, CSng((e.RowBounds.Location.X + 15)), CSng(e.RowBounds.Location.Y) + (CSng(e.RowBounds.Height) - sizeF.Height) / 2.0F)
    End Sub

    ' Token: 0x060026B3 RID: 9907 RVA: 0x001A5D5D File Offset: 0x001A3F5D
    Private Sub frmDish_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
        Me.fillCombo()
        auto()
        fillUnit()
    End Sub

    ' Token: 0x060026B4 RID: 9908 RVA: 0x001A5D70 File Offset: 0x001A3F70

    ' Token: 0x060026B5 RID: 9909 RVA: 0x001A5EEC File Offset: 0x001A40EC

    ' Token: 0x060026B6 RID: 9910 RVA: 0x001A5FE4 File Offset: 0x001A41E4
    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByDish.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT rtrim(Dish.DishName), rtrim(Dish.barcode), rtrim(Dish.Category), rtrim(Dish.Rate), rtrim(Dish.Discount), rtrim(Dish.BackColor), rtrim(Dish.size), rtrim(Dish.col), rtrim(Dish.material), rtrim(Dish.gender), rtrim(Dish.season), rtrim(Dish.classificationtop), rtrim(Dish.factory), rtrim(Product.Unit) FROM Product INNER JOIN Dish ON Product.ProductName = Dish.DishName where Dish.DishName like N'%" + Me.txtSearchByDish.Text + "%' or Dish.barcode = '" + Me.txtSearchByDish.Text + "' order by Dish.DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8), ModClasses.rdr(9), ModClasses.rdr(10), ModClasses.rdr(11), ModClasses.rdr(12), ModClasses.rdr(13)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B7 RID: 9911 RVA: 0x001A6108 File Offset: 0x001A4308
    Private Sub txtDiscount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscount.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtDiscount.Text
                Dim selectionStart As Integer = Me.txtDiscount.SelectionStart
                Dim selectionLength As Integer = Me.txtDiscount.SelectionLength
                text = text.Substring(0, selectionStart) + Conversions.ToString(keyChar) + text.Substring(selectionStart + selectionLength)
                Dim s As String = text
                Dim num As Integer = 0
                Dim flag3 As Boolean = Integer.TryParse(s, num) AndAlso text.Length > 16
                If flag3 Then
                    e.Handled = True
                Else
                    Dim s2 As String = text
                    Dim num2 As Double = 0.0
                    Dim flag4 As Boolean = Double.TryParse(s2, num2) AndAlso text.IndexOf("."c) < text.Length - 3
                    If flag4 Then
                        e.Handled = False
                    End If
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub

    ' Token: 0x060026B8 RID: 9912 RVA: 0x001A6200 File Offset: 0x001A4400
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Try
            Dim dialogResult As DialogResult = Me.ColorDialog1.ShowDialog()
            Dim flag As Boolean = dialogResult = DialogResult.OK
            If flag Then
                Me.btnUIColor.BackColor = Me.ColorDialog1.Color
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B9 RID: 9913 RVA: 0x001A6274 File Offset: 0x001A4474
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click

        frmauto_pay.Reset()

        frmauto_pay.Getdata()

        frmauto_pay.fillCombo()
        frmauto_pay.FillWarehouse()
        frmauto_pay.auto()
        frmauto_pay.auto1()
        frmauto_pay.CALC()
        frmauto_pay.ShowDialog()

        'Try
        '    ' OpenExcel.Filter = "*."
        '    OpenExcel.Title = "Open Excel File"
        '    OpenExcel.ShowDialog()
        '    If OpenExcel.FileName = "" Then
        '        Exit Sub
        '    End If
        'Catch ex As Exception

        'End Try



        'Try

        '    Dim excelApp As New Excel.Application
        '    Dim excelWorkbook As Excel.Workbook = excelApp.Workbooks.Open(OpenExcel.FileName)
        '    Dim excelWorksheet As Excel.Worksheet = excelWorkbook.Sheets("Sheet1")

        '    ' Create a DataTable object and add columns to it
        '    Dim dataTable As New DataTable

        '    dataTable.Columns.Add("Barcode", GetType(String))
        '    dataTable.Columns.Add("Item", GetType(String))
        '    dataTable.Columns.Add("qty", GetType(String))
        '    dataTable.Columns.Add("price", GetType(String))
        '    dataTable.Columns.Add("cost", GetType(String))
        '    dataTable.Columns.Add("suplier", GetType(String))
        '    dataTable.Columns.Add("category", GetType(String))
        '    dataTable.Columns.Add("Imei", GetType(String))
        '    dataTable.Columns.Add("Total Cost", GetType(String))
        '    'dataTable.Columns.Add("Column1", GetType(String))
        '    'dataTable.Columns.Add("Column12", GetType(String))
        '    'dataTable.Columns.Add("Column13", GetType(String))

        '    ' Loop through the rows in the Excel worksheet and add each row to the DataTable
        '    Dim rowCount As Integer = excelWorksheet.UsedRange.Rows.Count
        '    Dim colCount As Integer = excelWorksheet.UsedRange.Columns.Count

        '    For row As Integer = 2 To rowCount


        '        Dim dataRow As DataRow = dataTable.NewRow()
        '        For col As Integer = 1 To colCount
        '            dataRow(col - 1) = excelWorksheet.Cells(row, col).Value
        '        Next
        '        dataTable.Rows.Add(dataRow)
        '    Next

        '    ' Set the DataSource property of the DataGridView to the DataTable
        '    dgw.DataSource = dataTable

        '    ' Close the Excel file and release the resources
        '    excelWorkbook.Close()
        '    excelApp.Quit()
        '    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelWorksheet)
        '    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelWorkbook)
        '    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp)

        'Catch ex As Exception

        'End Try

    End Sub



    Private Sub Textcolor_TextChanged(sender As Object, e As EventArgs) Handles Textcolor.TextChanged, Textsize.TextChanged, Textseason.TextChanged, Textmaterial.TextChanged, Textfactory.TextChanged, Textclassificationtop.TextChanged
        'Try
        '    Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
        '    sqlConnection.Open()
        '    ModClasses.adp = New SqlDataAdapter()
        '    ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(col) FROM '" & Textcolor.Text & "' Dish order by 1", sqlConnection)
        '    ModClasses.ds = New DataSet("ds")
        '    ModClasses.adp.Fill(ModClasses.ds)
        '    Dim dataTable As DataTable = ModClasses.ds.Tables(0)
        '    Me.Textcolor.Items.Clear()
        '    Try
        '        For Each obj As Object In dataTable.Rows
        '            Dim dataRow As DataRow = CType(obj, DataRow)
        '            Me.Textcolor.Items.Add(dataRow(0).ToString())


        '        Next
        '    Finally
        '        Dim enumerator As IEnumerator
        '        If TypeOf enumerator Is IDisposable Then
        '            TryCast(enumerator, IDisposable).Dispose()
        '        End If
        '    End Try
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        'End Try
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Textcolor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Textcolor.SelectedIndexChanged

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub



    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = False Then
            Panel4.Visible = False
        ElseIf CheckBox1.Checked = True Then
            Panel4.Visible = True
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = False Then
            Panel5.Visible = False
        ElseIf CheckBox2.Checked = True Then
            Panel5.Visible = True
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Try

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText9 As String = "delete from auto_pay"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText99 As String = "delete from WorkPeriodStart"
            ModClasses.cmd = New SqlCommand(cmdText99)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from WorkPeriodEnd"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Voucher"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()







            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Voucher_OtherDetails"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from TempRestaurantPOS_OrderInfoKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from TempRestaurantPOS_OrderedProductKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()








            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Temp_Stock_Store"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Temp_Stock_RM"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Temp_Stock"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Temp_Item_Discount"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Temp_Category_Discount"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Payment"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Purchase_return_Join"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Purchase_return"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Purchase_Join"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Purchase"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()



            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from SupplierLedgerBook"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Supplier"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from stoke_leager"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from StockTransfer_Join"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from StockTransfer"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Stock_Store_Join"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Stock_Store"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()







            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Revese"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from ReverseData"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderInfoKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderedProductKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderedProductBillTA"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderedProductBillKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderedProductBillHD"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_OrderedProductBillEB"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_BillingInfoTA"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_BillingInfoKOT"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_BillingInfoHD"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from RestaurantPOS_BillingInfoEB"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Recipe_Join"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Recipe"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()






            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Promocode"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Product_OpeningStock"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Product"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()













            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from payes3"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from pay2"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from pay"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()














            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from notification"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from NotesMaster"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from MemberLedger"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()








            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Member"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Logs"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from LedgerBook"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()













            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from HDCustomer"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from ExpenseType"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from EmployeeRegistration"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Dish"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()





            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from chat"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            cmdText9 = "delete from Category"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteNonQuery()
            con.Close()




            MsgBox("Done", MsgBoxStyle.Information, "Done")


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        frmauto_pay.Reset()

        frmauto_pay.Getdata()

        frmauto_pay.fillCombo()
        frmauto_pay.FillWarehouse()
        frmauto_pay.auto()
        frmauto_pay.auto1()
        frmauto_pay.CALC()
        frmauto_pay.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try

            For Each row As DataGridViewRow In dgw.Rows


                Try
                    auto()
                Catch ex As Exception

                End Try


                Try




                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"insert into Product(PID,ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (@d0,@d1,@d2,@d3,@d4,@d5,@d6,@d8,@d7)"})
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d0", txtID.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", row.Cells(1).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", row.Cells(6).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", "")
                    ModClasses.cmd.Parameters.AddWithValue("@d5", "1")
                    ModClasses.cmd.Parameters.AddWithValue("@d6", Val(row.Cells(4).Value))
                    ModClasses.cmd.Parameters.AddWithValue("@d7", row.Cells(0).Value)
                    ModClasses.cmd.Parameters.AddWithValue("@d8", "1")

                    ModClasses.cmd.ExecuteNonQuery()




                    ModClasses.con.Close()
                Catch ex As Exception

                End Try


            Next
            MsgBox("Done")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        For row As Integer = 0 To dgw.Rows.Count - 1
            Try
                auto()




                Dim maxRowIndex As Integer = _
(Me.dgw.Rows.Count - 1 - 1)

                ' Compute the index of the current row
                Dim curDataGridViewRow As DataGridViewRow = _
                    dgw.CurrentRow
                Dim curRowIndex As Integer = curDataGridViewRow.Index

                ' See if the last row has been passed
                'If (curRowIndex >= maxRowIndex) Then
                '    ' The last row has been passed, display an error 
                '    MsgBox("No More Rows Left")
                'Else
                ' There is another row after the current row, retreive that 
                ' next row and store it for later use
                Dim nextRow As DataGridViewRow = _
                    dgw.Rows(curRowIndex + 1)

                ' Move the Glyph arrow to the next row
                dgw.CurrentCell = nextRow.Cells(0)

                ' Select the next row
                nextRow.Selected = True
            Catch ex As Exception

            End Try

        Next
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        For i As Integer = 0 To dgw.Rows.Count - 1

            '    Dim currentRow As Integer = dgw.SelectedRows(0).Index

            '    If currentRow < dgw.RowCount Then
            '        dgw.Rows(System.Threading.Interlocked.Increment(currentRow)).Selected = True
            '    End If

            'Next

            Try
                Try


                    Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtItemName.Text)) = 0
                    If flag Then
                        MessageBox.Show("Please enter item name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtItemName.Focus()
                    Else
                        Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtRate.Text)) = 0
                        If flag3 Then
                            MessageBox.Show("Please enter rate", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtRate.Focus()
                        Else
                            Dim flag4 As Boolean = Operators.CompareString(Me.txtDiscount.Text, "", False) = 0
                            If flag4 Then
                                MessageBox.Show("Please enter discount %", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                Me.txtDiscount.Focus()
                            Else
                                Dim jooker As Boolean = Operators.CompareString(Me.txtbarcode.Text, "", False) = 0
                                If jooker Then
                                    MessageBox.Show("Please enter Barcode", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                    Me.txtbarcode.Focus()
                                Else
                                    Dim wh As Boolean = Strings.Len(Strings.Trim(Me.Warehouse.Text)) = 0
                                    If wh Then
                                        MessageBox.Show("Please select Warehouse", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Me.Warehouse.Focus()
                                    End If

                                    Dim un As Boolean = Strings.Len(Strings.Trim(Me.Unit.Text)) = 0
                                    If flag3 Then
                                        MessageBox.Show("Please select Unit", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                        Me.Unit.Focus()
                                    End If




                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText1 As String = "select barcode from Dish where barcode=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText1)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtbarcode.Text)
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                    a7a = ModClasses.rdr.Read()

                                    If a7a Then
                                        MessageBox.Show("Barcode Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                        Me.txtItemName.Text = ""
                                        Me.txtItemName.Focus()
                                        Dim flag60 As Boolean = ModClasses.rdr IsNot Nothing
                                        If flag60 Then
                                            ModClasses.rdr.Close()
                                        End If

                                    Else
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,barcode,size,col,material,gender,season,classificationtop,factory,Kitchen) VALUES (@d1,@d2,", Me.txtRate.Text, ",", Me.txtDiscount.Text, ",@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12)"})
                                        ModClasses.cmd = New SqlCommand(cmdText2)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbCategory.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d3", Me.btnUIColor.BackColor.ToArgb())
                                        ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtbarcode.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.Textsize.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d6", Me.Textcolor.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d7", Me.Textmaterial.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d8", Me.Textgender.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d9", Me.Textseason.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d10", Me.Textclassificationtop.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d11", Me.Textfactory.Text)
                                        ModClasses.cmd.Parameters.AddWithValue("@d12", "Items")
                                        ModClasses.cmd.ExecuteReader()
                                        ModClasses.con.Close()


                                        Me.Getdata()
                                        Me.fillCombo()

                                    End If


                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim cb As String = "insert into Product(PID,ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (" & txtID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6," & "1" & ",@d7)"
                                    cmd = New SqlCommand(cb)
                                    cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                                    cmd.Parameters.AddWithValue("@d2", txtItemName.Text)
                                    cmd.Parameters.AddWithValue("@d3", cmbCategory.Text)
                                    cmd.Parameters.AddWithValue("@d4", "")
                                    cmd.Parameters.AddWithValue("@d5", Unit.Text)
                                    cmd.Parameters.AddWithValue("@d6", Val(txtRate.Text))
                                    cmd.Parameters.AddWithValue("@d7", txtbarcode.Text)

                                    cmd.Connection = con
                                    cmd.ExecuteNonQuery()
                                    con.Close()
                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim cb1 As String = "insert into Product_OpeningStock(ProductID,Warehouse,Qty,HasExpiryDate,ExpiryDate) VALUES (" & txtID.Text & " ,@d1,@d2,@d3,@d4)"
                                    cmd = New SqlCommand(cb1)
                                    cmd.Connection = con
                                    ' Prepare command for repeated execution
                                    cmd.Prepare()
                                    ' Data to be inserted
                                    cmd.Parameters.AddWithValue("@d1", Warehouse.Text)
                                    If CheckBox2.Checked = True Then
                                        cmd.Parameters.AddWithValue("@d2", TextBox1.Text)
                                    ElseIf CheckBox2.Checked = False Then
                                        cmd.Parameters.AddWithValue("@d2", "0")

                                    End If
                                    cmd.Parameters.AddWithValue("@d3", "No")
                                    cmd.Parameters.AddWithValue("@d4", "")
                                    cmd.ExecuteNonQuery()
                                    cmd.Parameters.Clear()
                                End If

                                con.Close()
                                con.Open()
                                Dim cb2 As String = "insert into Temp_Stock(ProductID,Warehouse,Qty,HasExpiryDate,ExpiryDate) VALUES (" & txtID.Text & " ,@d1,@d2,@d3,@d4)"
                                cmd = New SqlCommand(cb2)
                                cmd.Connection = con
                                ' Prepare command for repeated execution
                                cmd.Prepare()
                                ' Data to be inserted
                                cmd.Parameters.AddWithValue("@d1", Warehouse.Text)
                                If CheckBox2.Checked = True Then
                                    cmd.Parameters.AddWithValue("@d2", TextBox1.Text)
                                ElseIf CheckBox2.Checked = False Then
                                    cmd.Parameters.AddWithValue("@d2", "0")

                                End If
                                cmd.Parameters.AddWithValue("@d3", "No")
                                cmd.Parameters.AddWithValue("@d4", "")
                                cmd.ExecuteNonQuery()
                                cmd.Parameters.Clear()
                                con.Close()

                                auto()
                                fillUnit()
                                con.Close()
                                If CheckBox1.Checked = True Then
                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim ctX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                                    cmd = New SqlCommand(ctX)
                                    cmd.Connection = con
                                    cmd.Parameters.AddWithValue("@d1", txtItemName.Text)
                                    rdr = cmd.ExecuteReader()
                                    If (rdr.Read()) Then
                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim cb22 As String = "Update Temp_Stock_store set Qty=Qty + " & Conversion.Val(txtqty.Text) & " where Dish=@d1"
                                        cmd = New SqlCommand(cb22)
                                        cmd.Connection = con
                                        cmd.Parameters.AddWithValue("@d1", txtItemName.Text)
                                        cmd.ExecuteReader()
                                        con.Close()
                                    Else
                                        con = New SqlConnection(cs)
                                        con.Open()
                                        Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty) values (@d1,@d2)"
                                        cmd = New SqlCommand(cb3)
                                        cmd.Connection = con
                                        cmd.Parameters.AddWithValue("@d1", txtItemName.Text)
                                        cmd.Parameters.AddWithValue("@d2", txtqty.Text)
                                        cmd.ExecuteReader()
                                        con.Close()
                                    End If

                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim cb As String = "insert into Stock_Store(ST_ID,Date,Remarks) VALUES (@d1,@d2,@d3)"
                                    cmd = New SqlCommand(cb)
                                    cmd.Parameters.AddWithValue("@d1", Val(txtST_ID.Text))
                                    cmd.Parameters.AddWithValue("@d2", dtpDate.Value.Date)
                                    cmd.Parameters.AddWithValue("@d3", "")
                                    cmd.Connection = con
                                    cmd.ExecuteNonQuery()
                                    con.Close()
                                    con = New SqlConnection(cs)
                                    con.Open()

                                    Dim cb1 As String = "insert into Stock_Store_Join(StockID,Dish,Qty) VALUES (" & txtST_ID.Text & ",@d1,@d2)"
                                    cmd = New SqlCommand(cb1)
                                    cmd.Connection = con
                                    ' Prepare command for repeated execution
                                    cmd.Prepare()
                                    ' Data to be inserted
                                    cmd.Parameters.AddWithValue("@d1", txtItemName.Text)
                                    cmd.Parameters.AddWithValue("@d2", txtqty.Text)
                                    cmd.ExecuteNonQuery()
                                    cmd.Parameters.Clear()

                                    con.Close()
                                End If

                            End If
                        End If
                    End If

                Catch ex As Exception

                End Try




                Dim maxRowIndex As Integer = _
                (Me.dgw.Rows.Count - 1 - 1)

                ' Compute the index of the current row
                Dim curDataGridViewRow As DataGridViewRow = _
                    dgw.CurrentRow
                Dim curRowIndex As Integer = curDataGridViewRow.Index

                ' See if the last row has been passed
                'If (curRowIndex >= maxRowIndex) Then
                '    ' The last row has been passed, display an error 
                '    MsgBox("No More Rows Left")
                'Else
                ' There is another row after the current row, retreive that 
                ' next row and store it for later use
                Dim nextRow As DataGridViewRow = _
                    dgw.Rows(curRowIndex + 1)

                ' Move the Glyph arrow to the next row
                dgw.CurrentCell = nextRow.Cells(0)

                ' Select the next row
                nextRow.Selected = True



            Catch ex As Exception

            End Try

            'End If
        Next
    End Sub

    Private Sub dgw_RowLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.RowLeave



    End Sub

    Private Sub dgw_SelectionChanged(sender As Object, e As EventArgs) Handles dgw.SelectionChanged
        Dim flag As Boolean = Me.dgw.Rows.Count > 0
        If flag Then
            Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
            Me.txtItemName.Text = dataGridViewRow.Cells(0).Value.ToString()
            Me.cmbCategory.Text = dataGridViewRow.Cells(2).Value.ToString()
            txtbarcode.Text = dataGridViewRow.Cells(1).Value.ToString()
            Me.txtRate.Text = dataGridViewRow.Cells(3).Value.ToString()


        End If

    End Sub

    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick

    End Sub
End Class