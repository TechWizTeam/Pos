Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmMenuItem
    Sub fillKitchen()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct rtrim(Kitchenname) FROM Kitchen", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.CmbKitchen1.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.CmbKitchen1.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub
    Public Sub fillCombo()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(CategoryName) FROM Category order by 1", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.cmbCategory.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.cmbCategory.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    ' Token: 0x060026AA RID: 9898 RVA: 0x001A4D28 File Offset: 0x001A2F28
    Public Sub Reset()
        CmbKitchen1.SelectedIndex = -1
        getcon()
        Label7.Text = ""
        Me.cmbCategory.SelectedIndex = -1
        Me.txtDiscount.Text = "0.00"
        Me.txtRate.Text = ""
        Me.txtSearchByDish.Text = ""
        Me.txtItemName.Text = ""
        Me.txtItemName.Focus()
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.btnDelete.Enabled = False
        Me.btnUIColor.BackColor = Color.Black
        Me.Textclassificationtop.Text = ""
        Me.Textcolor1.Text = ""
        Me.Textfactory.Text = ""
        Me.Textgender.Text = ""
        Me.Textmaterial.Text = ""
        Me.Textseason.Text = ""
        Me.Textsize.Text = ""
        txtqty.Text = ""
    End Sub

    ' Token: 0x060026AB RID: 9899 RVA: 0x000042FC File Offset: 0x000024FC

    Dim a7a As Boolean


    Sub getcon()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT rtrim(id), rtrim(name), rtrim(constring) from constring", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw2.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw2.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    ' Token: 0x060026AC RID: 9900 RVA: 0x001A4DCC File Offset: 0x001A2FCC
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try


            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtItemName.Text)) = 0
            If flag Then
                MessageBox.Show("ادخل اسم الصنف", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtItemName.Focus()
            Else
                Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.cmbCategory.Text)) = 0
                If flag2 Then
                    MessageBox.Show("برجاء اختيار القسم", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbCategory.Focus()
                Else
                    Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtRate.Text)) = 0
                    If flag3 Then
                        MessageBox.Show("برجاء ادخال السعر", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtRate.Focus()
                    Else
                        Dim flag4 As Boolean = Operators.CompareString(Me.txtDiscount.Text, "", False) = 0
                        If flag4 Then
                            MessageBox.Show("Please enter discount %", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Me.txtDiscount.Focus()
                        Else





                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText1 As String = "select DishName from Dish where DishName=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText1)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            a7a = ModClasses.rdr.Read()

                            If a7a Then
                                MessageBox.Show("المنتج مسجل من قبل", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Me.txtItemName.Text = ""
                                Me.txtItemName.Focus()
                                Exit Sub
                                Dim flag60 As Boolean = ModClasses.rdr IsNot Nothing
                                If flag60 Then
                                    ModClasses.rdr.Close()
                                End If

                            Else
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,Kitchen) VALUES (@d1,@d2,", Me.txtRate.Text, ",", Me.txtDiscount.Text, ",@d3,@d12)"})
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbCategory.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.btnUIColor.FillColor.ToArgb())

                                ModClasses.cmd.Parameters.AddWithValue("@d12", CmbKitchen1.Text)
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                                Dim st As String = "added the new item '" + Me.txtItemName.Text + "'"
                                ModFunc.LogFunc(Me.lblUser.Text, st)

                                Me.Getdata()
                                Me.fillCombo()

                            End If
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim ctX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                            cmd = New SqlCommand(ctX)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                            rdr = cmd.ExecuteReader()
                            If (rdr.Read()) Then
                                con = New SqlConnection(cs)
                                con.Open()
                                Dim cb2 As String = "Update Temp_Stock_store set Qty=999999  where Dish=@d1"
                                cmd = New SqlCommand(cb2)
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
                                cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                cmd.Parameters.AddWithValue("@d2", 9999999)

                                cmd.ExecuteReader()
                                con.Close()
                            End If


                            MessageBox.Show("Successfully saved", "Product Record", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            con.Close()
                            Reset()

                            Me.txtItemName.Text = ""
                            Me.txtDish.Text = ""



                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
                Me.fillCombo()

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026AE RID: 9902 RVA: 0x001A51C0 File Offset: 0x001A33C0
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select Dish.Dishname from Stock_Store_Join,Dish where Stock_Store_Join.Dish=Dish.DishName and Dish.DishName=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("Unable to delete..Already in use in Store Stock Entry", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select Dish.Dishname from Recipe,Dish where Recipe.Dish=Dish.DishName and Dish.DishName=@d1"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    MessageBox.Show("Unable to delete..Already in use in Recipe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag4 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText3 As String = "select Dish.Dishname from RestaurantPOS_OrderedProductBillEB,Dish where RestaurantPOS_OrderedProductBillEB.Dish=Dish.DishName and Dish.DishName=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText3)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag5 As Boolean = ModClasses.rdr.Read()
                    If flag5 Then
                        MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Dim flag6 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag6 Then
                            ModClasses.rdr.Close()
                        End If
                    Else
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select Dish.Dishname from RestaurantPOS_OrderedProductBillHD,Dish where RestaurantPOS_OrderedProductBillHD.Dish=Dish.DishName and Dish.DishName=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag7 As Boolean = ModClasses.rdr.Read()
                        If flag7 Then
                            MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            Dim flag8 As Boolean = ModClasses.rdr IsNot Nothing
                            If flag8 Then
                                ModClasses.rdr.Close()
                            End If
                        Else
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText5 As String = "select Dish.Dishname from RestaurantPOS_OrderedProductBillTA,Dish where RestaurantPOS_OrderedProductBillTA.Dish=Dish.DishName and Dish.DishName=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText5)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag9 As Boolean = ModClasses.rdr.Read()
                            If flag9 Then
                                MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Dim flag10 As Boolean = ModClasses.rdr IsNot Nothing
                                If flag10 Then
                                    ModClasses.rdr.Close()
                                End If
                            Else
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText6 As String = "select Dish.Dishname from RestaurantPOS_OrderedProductBillKOT,Dish where RestaurantPOS_OrderedProductBillKOT.Dish=Dish.DishName and Dish.DishName=@d1"
                                ModClasses.cmd = New SqlCommand(cmdText6)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                Dim flag11 As Boolean = ModClasses.rdr.Read()
                                If flag11 Then
                                    MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                    Dim flag12 As Boolean = ModClasses.rdr IsNot Nothing
                                    If flag12 Then
                                        ModClasses.rdr.Close()
                                    End If
                                Else
                                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                                    ModClasses.con.Open()
                                    Dim cmdText7 As String = "select Dish.DishName from RestaurantPOS_OrderedProductKOT,Dish where RestaurantPOS_OrderedProductKOT.Dish=Dish.DishName and Dish.DishName=@d1"
                                    ModClasses.cmd = New SqlCommand(cmdText7)
                                    ModClasses.cmd.Connection = ModClasses.con
                                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                    Dim flag13 As Boolean = ModClasses.rdr.Read()
                                    If flag13 Then
                                        MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                        Dim flag14 As Boolean = ModClasses.rdr IsNot Nothing
                                        If flag14 Then
                                            ModClasses.rdr.Close()
                                        End If
                                    Else
                                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                                        ModClasses.con.Open()
                                        Dim cmdText8 As String = "select Dish.DishName from TempRestaurantPOS_OrderedProductKOT,Dish where TempRestaurantPOS_OrderedProductKOT.Dish=Dish.DishName and Dish.DishName=@d1"
                                        ModClasses.cmd = New SqlCommand(cmdText8)
                                        ModClasses.cmd.Connection = ModClasses.con
                                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                                        Dim flag15 As Boolean = ModClasses.rdr.Read()
                                        If flag15 Then
                                            MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                            Dim flag16 As Boolean = ModClasses.rdr IsNot Nothing
                                            If flag16 Then
                                                ModClasses.rdr.Close()
                                            End If
                                        Else
                                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                                            ModClasses.con.Open()
                                            Dim cmdText9 As String = "delete from Dish where DishName=@d1"
                                            ModClasses.cmd = New SqlCommand(cmdText9)
                                            ModClasses.cmd.Connection = ModClasses.con
                                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
                                            Dim flag17 As Boolean = num > 0
                                            If flag17 Then
                                                Dim st As String = "deleted the item '" + Me.txtItemName.Text + "'"
                                                ModFunc.LogFunc(Me.lblUser.Text, st)
                                                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                                Me.Getdata()
                                                Me.Reset()
                                            Else
                                                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                                Me.Reset()
                                            End If
                                            Dim flag18 As Boolean = ModClasses.con.State = ConnectionState.Open
                                            If flag18 Then
                                                ModClasses.con.Close()
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026AF RID: 9903 RVA: 0x001A5890 File Offset: 0x001A3A90
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtItemName.Text)) = 0
            If flag Then
                MessageBox.Show("Please enter item name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtItemName.Focus()
            Else
                Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.cmbCategory.Text)) = 0
                If flag2 Then
                    MessageBox.Show("Please select category", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbCategory.Focus()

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
                            ModClasses.con = New SqlConnection(cs)





                            Dim ctX As String = "select rtrim(DishName) from Dish where DishName =@d1"
                            cmd = New SqlCommand(ctX)
                            cmd.Parameters.AddWithValue("@d1", txtDish.Text)
                            cmd.Connection = con
                            con.Open()
                            rdr = cmd.ExecuteReader()
                            If (rdr.Read()) Then
                                ModClasses.con = New SqlConnection(cs)

                                ModClasses.con.Open()
                                Dim cmdText As String = String.Concat(New String() {"update Dish set DishName=@d1,Category=@d2,Rate=@d5,Discount=@d6,BackColor=@d4,Kitchen=@d7 where DishName=@d3"})
                                ModClasses.cmd = New SqlCommand(cmdText)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbCategory.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtDish.Text)
                                ModClasses.cmd.Parameters.AddWithValue("@d4", Me.btnUIColor.FillColor.ToArgb())
                                ModClasses.cmd.Parameters.AddWithValue("@d5", Val(txtRate.Text))
                                ModClasses.cmd.Parameters.AddWithValue("@d6", Val(txtDiscount.Text))
                                ModClasses.cmd.Parameters.AddWithValue("@d7", CmbKitchen1.Text)


                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()




                                con.Open()
                                Dim ctxX As String = "select Dish from temp_Stock_Store where Dish=@d1"
                                cmd = New SqlCommand(ctxX)
                                cmd.Connection = con
                                cmd.Parameters.AddWithValue("@d1", Me.txtDish.Text)
                                rdr = cmd.ExecuteReader()
                                If (rdr.Read()) Then
                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim cb2 As String = "Update Temp_Stock_store set Dish=@d2  where Dish=@d1"
                                    cmd = New SqlCommand(cb2)
                                    cmd.Connection = con
                                    cmd.Parameters.AddWithValue("@d1", txtDish.Text)
                                    cmd.Parameters.AddWithValue("@d2", txtItemName.Text)
                                    cmd.ExecuteReader()
                                    con.Close()
                                Else
                                    con = New SqlConnection(cs)
                                    con.Open()
                                    Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty) values (@d1,@d2)"
                                    cmd = New SqlCommand(cb3)
                                    cmd.Connection = con
                                    cmd.Parameters.AddWithValue("@d1", Me.txtItemName.Text)
                                    cmd.Parameters.AddWithValue("@d2", 9999999)

                                    cmd.ExecuteReader()
                                    con.Close()
                                End If


                                Dim st As String = "updated the item '" + Me.txtItemName.Text + "' details"
                                ModFunc.LogFunc(Me.lblUser.Text, st)
                                Me.btnUpdate.Enabled = False


                            End If




                            Me.Getdata()
                            Me.fillCombo()
                            MessageBox.Show("Successfully updated", "Item Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B0 RID: 9904 RVA: 0x001A5B5C File Offset: 0x001A3D5C
    Public Sub Getdata()


        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT rtrim(Dish.DishName),  rtrim(Dish.Category), rtrim(Dish.Rate), rtrim(Dish.Discount), rtrim(Dish.BackColor), rtrim(Dish.Kitchen) FROM Dish ORDER BY Dish.DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B1 RID: 9905 RVA: 0x001A5C6C File Offset: 0x001A3E6C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

        Me.Reset()
        Me.fillCombo()

    End Sub

    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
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
    Private Sub dgw_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs)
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
    End Sub

    ' Token: 0x060026B4 RID: 9908 RVA: 0x001A5D70 File Offset: 0x001A3F70
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtItemName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtDish.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.cmbCategory.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtRate.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.txtDiscount.Text = dataGridViewRow.Cells(3).Value.ToString()

                Dim backColor As Color = Color.FromArgb(Conversions.ToInteger(dataGridViewRow.Cells(4).Value))
                Me.CmbKitchen1.Text = dataGridViewRow.Cells(5).Value.ToString()


                Me.btnUIColor.FillColor = backColor
                Me.btnUIColor.FillColor2 = backColor

                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B5 RID: 9909 RVA: 0x001A5EEC File Offset: 0x001A40EC
    Private Sub txtServiceTax_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtRate.Text
                Dim selectionStart As Integer = Me.txtRate.SelectionStart
                Dim selectionLength As Integer = Me.txtRate.SelectionLength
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

    ' Token: 0x060026B6 RID: 9910 RVA: 0x001A5FE4 File Offset: 0x001A41E4
    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByDish.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT rtrim(Dish.DishName), rtrim(Dish.Category), rtrim(Dish.Rate), rtrim(Dish.Discount), rtrim(Dish.BackColor), rtrim(Dish.Kitchen) FROM Dish where Dish.DishName like N'%" + Me.txtSearchByDish.Text + "%' or Dish.barcode = '" + Me.txtSearchByDish.Text + "' order by Dish.DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5)})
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
                Me.btnUIColor.FillColor = Me.ColorDialog1.Color
                Me.btnUIColor.FillColor2 = Me.ColorDialog1.Color
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060026B9 RID: 9913 RVA: 0x001A6274 File Offset: 0x001A4474
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        frmMenuItemsExportImport.Reset()
        frmMenuItemsExportImport.ShowDialog()
    End Sub



    Private Sub Textcolor_TextChanged(sender As Object, e As EventArgs) Handles Textcolor1.TextChanged, Textsize.TextChanged, Textseason.TextChanged, Textmaterial.TextChanged, Textfactory.TextChanged, Textclassificationtop.TextChanged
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

    Private Sub Textcolor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Textcolor1.SelectedIndexChanged

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub txtItemName_TextChanged(sender As Object, e As EventArgs) Handles txtItemName.TextChanged

    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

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



    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            frmCategory.Reset()
            frmCategory.ShowDialog()
            fillCombo()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged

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
    Sub auto()
        Try
            txtID.Text = GenerateID()
            txtProductCode.Text = "P-" + GenerateID()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
        Try
            txtST_ID.Text = GenerateID1()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub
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

    Private Sub btnUIColor_Click(sender As Object, e As EventArgs)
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

    End Sub

    Private Sub Guna2GradientButton1_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton1.Click
        Try
            frmKitchen_Section.Reset()
            frmKitchen_Section.ShowDialog()
            fillKitchen()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnUIColor_Click_1(sender As Object, e As EventArgs) Handles btnUIColor.Click
        Try
            Dim dialogResult As DialogResult = Me.ColorDialog1.ShowDialog()
            Dim flag As Boolean = dialogResult = DialogResult.OK
            If flag Then
                Me.btnUIColor.FillColor = Me.ColorDialog1.Color
                Me.btnUIColor.FillColor2 = Me.ColorDialog1.Color
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
End Class