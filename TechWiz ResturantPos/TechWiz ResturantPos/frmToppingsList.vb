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
Public Class frmToppingsList

    Public Sub FillToppings()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT RTRIM(ToppingName),BackColor from PizzaTopping where PizzaSize=@d1 order by 1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.AddWithValue("@d1", frmPizzaPos.lblPizzaSize.Text)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpTables.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button As Button = New Button()
                button.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                button.TextAlign = ContentAlignment.MiddleCenter
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(1))))))
                button.BackColor = backColor
                button.ForeColor = Color.White
                button.FlatStyle = FlatStyle.Popup
                button.Width = 130
                button.Height = 60
                button.Font = New Font("Microsoft Sans Serif", 11.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                Me.UserButtons.Add(button)
                Me.flpTables.Controls.Add(button)
                AddHandler button.Click, AddressOf Me.btnTopping_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000127 RID: 295 RVA: 0x00009444 File Offset: 0x00007644
    Private Sub frmTables_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FillToppings()
    End Sub

    ' Token: 0x06000128 RID: 296 RVA: 0x00009450 File Offset: 0x00007650
    Private Sub btnTopping_Click(sender As Object, e As EventArgs)
        Try
            Dim button As Button = CType(sender, Button)
            Dim text As String = button.Text
            Try
                For Each obj As Object In CType(frmPizzaPos.DataGridView1.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Dim flag As Boolean = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells(0).Value, text, False), Operators.CompareObjectEqual(dataGridViewRow.Cells(10).Value, "Extra Topping", False)))
                    If flag Then
                        MessageBox.Show("Selected topping is already added", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Return
                    End If
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Rate FROM PizzaTopping WHERE ToppingName=@d1 and PizzaSize=@d2"
            ModClasses.cmd.Parameters.AddWithValue("@d1", text)
            ModClasses.cmd.Parameters.AddWithValue("@d2", frmPizzaPos.lblPizzaSize.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag2 As Boolean = ModClasses.rdr.Read()
            If flag2 Then
                Me.Rate = Conversions.ToDouble(ModClasses.rdr.GetValue(0))
            End If
            Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
            If flag3 Then
                ModClasses.rdr.Close()
            End If
            Dim flag4 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag4 Then
                ModClasses.con.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Discount FROM PizzaMaster WHERE PizzaName=@d1 and PizzaSize=@d2"
            ModClasses.cmd.Parameters.AddWithValue("@d1", frmPizzaPos.lblPizzaName.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d2", frmPizzaPos.lblPizzaSize.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag5 As Boolean = ModClasses.rdr.Read()
            If flag5 Then
                Me.DiscountPer = Conversions.ToDouble(ModClasses.rdr.GetValue(0))
            End If
            Dim flag6 As Boolean = ModClasses.rdr IsNot Nothing
            If flag6 Then
                ModClasses.rdr.Close()
            End If
            Dim flag7 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag7 Then
                ModClasses.con.Close()
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT VAT FROM Category WHERE CategoryName='Pizza'"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag8 As Boolean = ModClasses.rdr.Read()
            If flag8 Then
                Me.HSTPer = Conversions.ToDouble(ModClasses.rdr.GetValue(0))
            Else
                Me.HSTPer = 0.0
            End If
            Dim flag9 As Boolean = ModClasses.rdr IsNot Nothing
            If flag9 Then
                ModClasses.rdr.Close()
            End If
            Dim flag10 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag10 Then
                ModClasses.con.Close()
            End If
            Me.Compute()
            frmPizzaPos.DataGridView1.Rows.Add(New Object() {text, frmPizzaPos.lblPizzaSize.Text, Me.Rate, 1, Me.Amount, Me.DiscountPer, Me.Discount, Me.HSTPer, Me.HST, Me.TotalAmount, "Extra Topping"})
            Dim value As Double = frmPizzaPos.GrandTotal_Food()
            value = Math.Round(value, 2)
            frmPizzaPos.lblBalance.Text = Conversions.ToString(value)
            MyBase.Hide()
            frmPizzaPos.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000129 RID: 297 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x0600012A RID: 298 RVA: 0x00009928 File Offset: 0x00007B28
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



    ' Token: 0x0400005B RID: 91
    Private UserButtons As List(Of Button)

    ' Token: 0x0400005C RID: 92
    Private Rate As Double

    ' Token: 0x0400005D RID: 93
    Private DiscountPer As Double

    ' Token: 0x0400005E RID: 94
    Private HST As Double

    ' Token: 0x0400005F RID: 95
    Private Discount As Double

    ' Token: 0x04000060 RID: 96
    Private HSTPer As Double

    ' Token: 0x04000061 RID: 97
    Private Amount As Double

    ' Token: 0x04000062 RID: 98
    Private TotalAmount As Double

    ' Token: 0x04000063 RID: 99
    Private num1 As Double

    ' Token: 0x04000064 RID: 100
    Private num2 As Double

    ' Token: 0x04000065 RID: 101
    Private num3 As Double

    ' Token: 0x04000066 RID: 102
    Private num4 As Double

    ' Token: 0x04000067 RID: 103
    Private num5 As Double

    ' Token: 0x04000068 RID: 104
    Private num6 As Double

    ' Token: 0x04000069 RID: 105
    Private num7 As Double
End Class
