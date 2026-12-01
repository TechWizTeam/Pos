Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmPizzaPos
    Public Sub FillPizzaSize()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(Size) from PizzaSize order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpPizzaSize.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Button = New Button()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                button.TextAlign = ContentAlignment.MiddleCenter
                Dim purple As Color = Color.Purple
                button.BackColor = purple
                button.ForeColor = Color.White
                button.FlatStyle = FlatStyle.Popup
                button.Width = 130
                button.Height = 60
                button.Font = New Font("Microsoft Sans Serif", 12.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpPizzaSize.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.btnSize_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001DD RID: 477 RVA: 0x0000F05C File Offset: 0x0000D25C
    Public Sub FillPizza()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT distinct RTRIM(PizzaName) from PizzaMaster order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpPizza.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Button = New Button()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                button.TextAlign = ContentAlignment.MiddleCenter
                Dim darkViolet As Color = Color.DarkViolet
                button.BackColor = darkViolet
                button.ForeColor = Color.White
                button.FlatStyle = FlatStyle.Popup
                button.Width = 130
                button.Height = 60
                button.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpPizza.Controls.Add(button)
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001DE RID: 478 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
    Private Sub frmPizzaPOS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FillPizzaSize()
        Me.FillPizza()
        Me.DisableHSBar()
    End Sub

    ' Token: 0x060001DF RID: 479 RVA: 0x0000F1DC File Offset: 0x0000D3DC
    Public Sub DisableHSBar()
        Me.flpPizza.HorizontalScroll.Maximum = 0
        Me.flpPizza.AutoScroll = False
        Me.flpPizza.VerticalScroll.Visible = False
        Me.flpPizza.AutoScroll = True
        Me.flpPizzaSize.HorizontalScroll.Maximum = 0
        Me.flpPizzaSize.AutoScroll = False
        Me.flpPizzaSize.VerticalScroll.Visible = False
        Me.flpPizzaSize.AutoScroll = True
    End Sub

    ' Token: 0x060001E0 RID: 480 RVA: 0x0000F268 File Offset: 0x0000D468
    Private Sub btnSize_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Button = CType(sender, Button)
            Dim text As String = button.Text.Trim()
            Me.lblPizzaSize.Text = text
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT distinct RTRIM(PizzaName),BackColor from PizzaMaster where PizzaSize=@d1 order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpPizza.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Button = New Button()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                button2.TextAlign = ContentAlignment.MiddleCenter
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button2.BackColor = backColor
                button2.ForeColor = Color.White
                button2.FlatStyle = FlatStyle.Popup
                button2.Width = 130
                button2.Height = 60
                button2.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button2)
                Me.flpPizza.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.btnPizza_Click
                AddHandler button2.Click, AddressOf Me.btnPizza_MouseHover
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001E1 RID: 481 RVA: 0x0000F448 File Offset: 0x0000D648
    Private Sub btnPizza_Click(sender As Object, e As EventArgs)
        Try
            Dim flag As Boolean = Operators.CompareString(Me.lblPizzaSize.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please select pizza size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(10).Value, "Pizza", False)
                        If flag2 Then
                            MessageBox.Show("Pizza is already added", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            Return
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Dim button As Button = CType(sender, Button)
                Dim text As String = button.Text
                Me.lblPizzaName.Text = text
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT Rate,Discount FROM PizzaMaster WHERE PizzaName=@d1 and PizzaSize=@d2"
                ModClasses.cmd.Parameters.AddWithValue("@d1", text)
                ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblPizzaSize.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    Me.Rate = Conversions.ToDouble(ModClasses.rdr.GetValue(0))
                    Me.DiscountPer = Conversions.ToDouble(ModClasses.rdr.GetValue(1))
                End If
                Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
                If flag4 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag5 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag5 Then
                    ModClasses.con.Close()
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT VAT FROM Category WHERE CategoryName= N'Pizza'"
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag6 As Boolean = ModClasses.rdr.Read()
                If flag6 Then
                    Me.HSTPer = Conversions.ToDouble(ModClasses.rdr.GetValue(0))
                Else
                    Me.HSTPer = 0.0
                End If
                Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
                If flag7 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag8 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag8 Then
                    ModClasses.con.Close()
                End If
                Me.Compute()
                Me.DataGridView1.Rows.Add(New Object() {text, Me.lblPizzaSize.Text, Me.Rate, 1, Me.Amount, Me.DiscountPer, Me.Discount, Me.HSTPer, Me.HST, Me.TotalAmount, "Pizza"})
                Dim value As Double = Me.GrandTotal_Food()
                value = Math.Round(value, 2)
                Me.lblBalance.Text = Conversions.ToString(value)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001E2 RID: 482 RVA: 0x0000F810 File Offset: 0x0000DA10
    Public Function GrandTotal_Food() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(9).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x060001E3 RID: 483 RVA: 0x0000F8F0 File Offset: 0x0000DAF0
    Public Function FinalGrandTotal() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView2.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(9).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x060001E4 RID: 484 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
    Public Sub Compute()
        Try
            Me.num1 = Me.Rate
            Me.num1 = Math.Round(Me.num1, 2)
            Me.Amount = Me.num1
            Me.num2 = Me.num1 * Me.DiscountPer / 100.0
            Me.num2 = Math.Round(Me.num2, 2)
            Me.Discount = Me.num2
            Me.num3 = Me.Amount - Me.Discount
            Me.num3 = Math.Round(Me.num3, 2)
            Me.num4 = Me.num3 * Me.HSTPer / 100.0
            Me.num4 = Math.Round(Me.num4, 2)
            Me.HST = Me.num4
            Me.num6 = Me.num3 + Me.num4
            Me.num6 = Math.Round(Me.num6, 2)
            Me.TotalAmount = Me.num6
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001E5 RID: 485 RVA: 0x0000FB0C File Offset: 0x0000DD0C
    Private Sub btnToppings_Click(sender As Object, e As EventArgs) Handles btnToppings.Click
        Dim flag As Boolean = Me.DataGridView1.Rows.Count = 0
        If flag Then
            MessageBox.Show("Add pizza first", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Dim flag2 As Boolean = Operators.CompareString(Me.lblPizzaSize.Text, "", False) = 0
            If flag2 Then
                MessageBox.Show("Please select pizza size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                frmToppingsList.FillToppings()
                frmToppingsList.ShowDialog()
            End If
        End If
    End Sub

    ' Token: 0x060001E6 RID: 486 RVA: 0x0000FB9C File Offset: 0x0000DD9C
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView1.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(10).Value, "Pizza", False)
                    If flag Then
                        Dim flag2 As Boolean = MessageBox.Show("Do you really want to remove the pizza?" & vbCrLf & "It will also remove all added toppings.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
                        If flag2 Then
                            Me.DataGridView1.Rows.Clear()
                            Me.lblBalance.Text = "0.00"
                            Me.lblPizzaSize.Text = ""
                            Me.lblPizzaName.Text = ""
                        End If
                        Return
                    End If
                    Me.DataGridView1.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food()
            value = Math.Round(value, 2)
            Me.lblBalance.Text = Conversions.ToString(value)
            Me.btnRemove.Enabled = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001E7 RID: 487 RVA: 0x0000FD24 File Offset: 0x0000DF24
    Private Sub DataGridView1_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView1.MouseClick
        Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
        If flag Then
            Me.btnRemove.Enabled = True
        End If
    End Sub

    ' Token: 0x060001E8 RID: 488 RVA: 0x0000FD58 File Offset: 0x0000DF58
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count = 0
            If flag Then
                MessageBox.Show("Sorry,No pizza added to grid", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(10).Value, "Topping", False)
                        If flag2 Then
                            Me.Topping = Conversions.ToString(Operators.ConcatenateObject(Me.Topping + vbCrLf, dataGridViewRow.Cells(0).Value))
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Try
                    For Each obj2 As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells(10).Value, "Extra Topping", False)
                        If flag3 Then
                            Me.ExtraTopping = Conversions.ToString(Operators.ConcatenateObject(Me.ExtraTopping + vbCrLf, dataGridViewRow2.Cells(0).Value))
                        End If
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                Dim flag4 As Boolean = Operators.CompareString(Me.Topping, "", False) <> 0
                Dim obj3 As Object
                If flag4 Then
                    obj3 = "Toppings :"
                Else
                    obj3 = ""
                End If
                Dim flag5 As Boolean = Operators.CompareString(Me.ExtraTopping, "", False) <> 0
                Dim right As Object
                If flag5 Then
                    right = "Extra Toppings :"
                Else
                    right = ""
                End If
                Me.Pizza = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Me.DataGridView1.Rows(0).Cells(0).Value, " "), "("), Me.DataGridView1.Rows(0).Cells(1).Value), ")"))
                Dim flag6 As Boolean = Operators.ConditionalCompareObjectEqual(obj3, "", False)
                If flag6 Then
                    Me.ItemName = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Me.Pizza + vbCrLf, right), Me.ExtraTopping))
                Else
                    Me.ItemName = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Me.Pizza + vbCrLf, obj3), Me.Topping), vbCrLf), right), Me.ExtraTopping))
                End If
                Me.PizzaSize = Conversions.ToString(Me.DataGridView1.Rows(0).Cells(1).Value)
                Me.num1 = Me.PizzaRate()
                Me.num1 = Math.Round(Me.num1, 2)
                Me.Rate = Me.num1
                Me.Amount = Me.num1
                Me.DiscountPer = Conversions.ToDouble(Me.DataGridView1.Rows(0).Cells(5).Value)
                Me.num2 = Me.PizzaDiscount()
                Me.num2 = Math.Round(Me.num2, 2)
                Me.Discount = Me.num2
                Me.HSTPer = Conversions.ToDouble(Me.DataGridView1.Rows(0).Cells(7).Value)
                Me.num3 = Me.PizzaHST()
                Me.num3 = Math.Round(Me.num3, 2)
                Me.HST = Me.num3
                Me.TotalAmount = Conversions.ToDouble(Me.lblBalance.Text)
                Me.DataGridView2.Rows.Add(New Object() {Me.ItemName, Me.PizzaSize, Me.Rate, 1, Me.Amount, Me.DiscountPer, Me.Discount, Me.HSTPer, Me.HST, Me.TotalAmount})
                Dim value As Double = Me.FinalGrandTotal()
                value = Math.Round(value, 2)
                Me.lblFinalBalance.Text = Conversions.ToString(value)
                Me.DataGridView1.Rows.Clear()
                Me.lblBalance.Text = "0.00"
                Me.lblPizzaSize.Text = ""
                Me.lblPizzaName.Text = ""
                Me.Topping = ""
                Me.ExtraTopping = ""
                Me.ItemName = ""
                Me.Pizza = ""
                Me.PizzaSize = ""
                Me.btnRemove.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001E9 RID: 489 RVA: 0x00010318 File Offset: 0x0000E518
    Public Function PizzaRate() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(2).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x060001EA RID: 490 RVA: 0x000103F4 File Offset: 0x0000E5F4
    Public Function PizzaDiscount() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(6).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x060001EB RID: 491 RVA: 0x000104D0 File Offset: 0x0000E6D0
    Public Function PizzaHST() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView1.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(8).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function

    ' Token: 0x060001EC RID: 492 RVA: 0x000105AC File Offset: 0x0000E7AC
    Public Sub Reset()
        Me.DataGridView1.Rows.Clear()
        Me.lblBalance.Text = "0.00"
        Me.lblPizzaSize.Text = ""
        Me.lblPizzaName.Text = ""
        Me.Topping = ""
        Me.ItemName = ""
        Me.Pizza = ""
        Me.PizzaSize = ""
        Me.DataGridView2.Rows.Clear()
        Me.lblFinalBalance.Text = "0.00"
        Me.btnRemove.Enabled = False
        Me.btnRemove1.Enabled = False
        Me.FillPizzaSize()
        Me.FillPizza()
    End Sub

    ' Token: 0x060001ED RID: 493 RVA: 0x00010674 File Offset: 0x0000E874
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x060001EE RID: 494 RVA: 0x00010680 File Offset: 0x0000E880
    Private Sub btnRemove1_Click(sender As Object, e As EventArgs) Handles btnRemove1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView2.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView2.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.FinalGrandTotal()
            value = Math.Round(value, 2)
            Me.lblFinalBalance.Text = Conversions.ToString(value)
            Me.btnRemove1.Enabled = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060001EF RID: 495 RVA: 0x00010760 File Offset: 0x0000E960
    Private Sub DataGridView2_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView2.MouseClick
        Dim flag As Boolean = Me.DataGridView2.Rows.Count > 0
        If flag Then
            Me.btnRemove1.Enabled = True
        End If
    End Sub

    ' Token: 0x060001F0 RID: 496 RVA: 0x00010794 File Offset: 0x0000E994
    Private Sub btnDone_Click(sender As Object, e As EventArgs) Handles btnDone.Click
        Dim flag As Boolean = Me.DataGridView2.Rows.Count = 0
        If flag Then
            MessageBox.Show("Add pizza first", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "KOT", False) = 0
            If flag2 Then
                Try
                    For Each obj As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        frmPOS.DataGridView1.Rows.Add(New Object() {dataGridViewRow.Cells(0).Value, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)), 1, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)), "", 0, "Pizza"})
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                Dim value As Double = frmPOS.GrandTotal_Food()
                value = Math.Round(value, 2)
                frmPOS.lblBalance.Text = Conversions.ToString(value)
                MyBase.Hide()
                frmPOS.Show()
                Me.lblSet.Text = ""
            End If
            Dim flag3 As Boolean = Operators.CompareString(Me.lblSet.Text, "HD", False) = 0
            If flag3 Then
                Try
                    For Each obj2 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow2 As DataGridViewRow = CType(obj2, DataGridViewRow)
                        frmPOS.DataGridView4.Rows.Add(New Object() {dataGridViewRow2.Cells(0).Value, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(2).Value)), 1, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(4).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(5).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(6).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(7).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(8).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow2.Cells(9).Value)), "", 0, "Pizza"})
                    Next
                Finally
                    Dim enumerator2 As IEnumerator
                    If TypeOf enumerator2 Is IDisposable Then
                        TryCast(enumerator2, IDisposable).Dispose()
                    End If
                End Try
                Dim value2 As Double = frmPOS.GrandTotal_Food3()
                value2 = Math.Round(value2, 2)
                frmPOS.lblBalance2.Text = Conversions.ToString(value2)
                frmPOS.txtSubTotal.Text = Conversions.ToString(Conversion.Val(frmPOS.lblBalance2.Text))
                frmPOS.Calc2()
                MyBase.Hide()
                frmPOS.Show()
                Me.lblSet.Text = ""
            End If
            Dim flag4 As Boolean = Operators.CompareString(Me.lblSet.Text, "TA", False) = 0
            If flag4 Then
                Try
                    For Each obj3 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow3 As DataGridViewRow = CType(obj3, DataGridViewRow)
                        frmPOS.DataGridView3.Rows.Add(New Object() {dataGridViewRow3.Cells(0).Value, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(2).Value)), 1, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(4).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(5).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(6).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(7).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(8).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow3.Cells(9).Value)), "", 0, "Pizza"})
                    Next
                Finally
                    Dim enumerator3 As IEnumerator
                    If TypeOf enumerator3 Is IDisposable Then
                        TryCast(enumerator3, IDisposable).Dispose()
                    End If
                End Try
                Dim value3 As Double = frmPOS.GrandTotal_Food2()
                value3 = Math.Round(value3, 2)
                frmPOS.lblBalance1.Text = Conversions.ToString(value3)
                frmPOS.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(frmPOS.lblBalance1.Text))
                frmPOS.Calc1()
                frmPOS.fillCurrencyTA()
                MyBase.Hide()
                frmPOS.Show()
                Me.lblSet.Text = ""
            End If
            Dim flag5 As Boolean = Operators.CompareString(Me.lblSet.Text, "EB", False) = 0
            If flag5 Then
                Try
                    For Each obj4 As Object In CType(Me.DataGridView2.Rows, IEnumerable)
                        Dim dataGridViewRow4 As DataGridViewRow = CType(obj4, DataGridViewRow)
                        frmPOS.DataGridView5.Rows.Add(New Object() {dataGridViewRow4.Cells(0).Value, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(2).Value)), 1, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(4).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(5).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(6).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(7).Value)), Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(8).Value)), 0, 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow4.Cells(9).Value)), "", 0, "Pizza"})
                    Next
                Finally
                    Dim enumerator4 As IEnumerator
                    If TypeOf enumerator4 Is IDisposable Then
                        TryCast(enumerator4, IDisposable).Dispose()
                    End If
                End Try
                Dim value4 As Double = frmPOS.GrandTotal_Food4()
                value4 = Math.Round(value4, 2)
                frmPOS.lblBalance3.Text = Conversions.ToString(value4)
                frmPOS.txtGrandTotal3.Text = Conversions.ToString(Conversion.Val(frmPOS.lblBalance3.Text))
                frmPOS.Calc3()
                frmPOS.fillCurrencyEB()
                MyBase.Hide()
                frmPOS.Show()
                Me.lblSet.Text = ""
            End If
        End If
    End Sub

    ' Token: 0x060001F1 RID: 497 RVA: 0x00011288 File Offset: 0x0000F488
    Private Sub btnPizza_MouseHover(sender As Object, e As EventArgs)
        Dim button As Button = CType(sender, Button)
        Dim text As String = button.Text
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT RTRIM(Description) from PizzaMaster where PizzaName=@d1 and PizzaSize=@d2 order by 1"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", text)
        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.lblPizzaSize.Text)
        ModClasses.cmd.Connection = ModClasses.con
        Me.Description = ""
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag As Boolean = ModClasses.rdr.Read()
        If flag Then
            Me.Description = Conversions.ToString(ModClasses.rdr.GetValue(0))
        Else
            Me.Description = ""
        End If
        ModClasses.con.Close()
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.UseAnimation = True
        Me.ToolTip1.ToolTipTitle = ""
        Me.ToolTip1.SetToolTip(button, Me.Description)
    End Sub

    ' Token: 0x060001F2 RID: 498 RVA: 0x000113AC File Offset: 0x0000F5AC
    Private Sub btnFreeToppings_Click(sender As Object, e As EventArgs) Handles btnFreeToppings.Click
        Dim flag As Boolean = Me.DataGridView1.Rows.Count = 0
        If flag Then
            MessageBox.Show("Add pizza first", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Dim flag2 As Boolean = Operators.CompareString(Me.lblPizzaSize.Text, "", False) = 0
            If flag2 Then
                MessageBox.Show("Please select pizza size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                frmFreeToppingsList.FillToppings()
                frmFreeToppingsList.ShowDialog()
            End If
        End If
    End Sub


    ' Token: 0x040000B8 RID: 184
    Private UserButtons As List(Of Button)

    ' Token: 0x040000B9 RID: 185
    Private Rate As Double

    ' Token: 0x040000BA RID: 186
    Private DiscountPer As Double

    ' Token: 0x040000BB RID: 187
    Private HST As Double

    ' Token: 0x040000BC RID: 188
    Private Discount As Double

    ' Token: 0x040000BD RID: 189
    Private HSTPer As Double

    ' Token: 0x040000BE RID: 190
    Private Amount As Double

    ' Token: 0x040000BF RID: 191
    Private TotalAmount As Double

    ' Token: 0x040000C0 RID: 192
    Private num1 As Double

    ' Token: 0x040000C1 RID: 193
    Private num2 As Double

    ' Token: 0x040000C2 RID: 194
    Private num3 As Double

    ' Token: 0x040000C3 RID: 195
    Private num4 As Double

    ' Token: 0x040000C4 RID: 196
    Private num5 As Double

    ' Token: 0x040000C5 RID: 197
    Private num6 As Double

    ' Token: 0x040000C6 RID: 198
    Private num7 As Double

    ' Token: 0x040000C7 RID: 199
    Private ItemName As String

    ' Token: 0x040000C8 RID: 200
    Private Topping As String

    ' Token: 0x040000C9 RID: 201
    Private Pizza As String

    ' Token: 0x040000CA RID: 202
    Private PizzaSize As String

    ' Token: 0x040000CB RID: 203
    Private Description As String

    ' Token: 0x040000CC RID: 204
    Private ExtraTopping As String

    Private Sub flpPizzaSize_Paint(sender As Object, e As PaintEventArgs) Handles flpPizzaSize.Paint

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmPOS.Show()
        Me.Close()
    End Sub

    Private Sub lblFinalBalance_Click(sender As Object, e As EventArgs) Handles lblFinalBalance.Click

    End Sub
End Class