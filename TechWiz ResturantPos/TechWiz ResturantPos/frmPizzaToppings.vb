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

Public Class frmPizzaToppings

    Private Sub auto()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(T_ID) FROM PizzaTopping"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txtToppingID.Text = num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txtToppingID.Text = num.ToString()
            End If
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000231 RID: 561 RVA: 0x00012F24 File Offset: 0x00011124
    Public Sub fillCombo()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Size) FROM PizzaSize order by 1", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.cmbPizzaSize.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.cmbPizzaSize.Items.Add(dataRow(0).ToString())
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

    ' Token: 0x06000232 RID: 562 RVA: 0x00013048 File Offset: 0x00011248
    Public Sub Reset()
        Me.cmbPizzaSize.SelectedIndex = -1
        Me.txtRate.Text = ""
        Me.txtSearchByTopping.Text = ""
        Me.txtToppingName.Text = ""
        Me.txtToppingName.Focus()
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.btnDelete.Enabled = False
        Me.btnUIColor.BackColor = Color.Gainsboro
        Me.auto()
    End Sub

    ' Token: 0x06000233 RID: 563 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x06000234 RID: 564 RVA: 0x000130E4 File Offset: 0x000112E4
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim a7a As String
        Dim Num As Integer = 0
        con = New SqlConnection(cs)
        con.Open()
        Dim sql As String = ("SELECT MAX(id) from PizzaTopping")
        cmd = New SqlCommand(sql)
        cmd.Connection = con
        If (IsDBNull(cmd.ExecuteScalar)) Then
            Num = 1
            a7a = Num.ToString
        Else
            Num = cmd.ExecuteScalar + 1
            a7a = Num.ToString

        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()

        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtToppingName.Text)) = 0
        If flag Then
            MessageBox.Show("Please enter topping name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtToppingName.Focus()
        Else
            Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.cmbPizzaSize.Text)) = 0
            If flag2 Then
                MessageBox.Show("Please select pizza size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.cmbPizzaSize.Focus()
            Else
                Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtRate.Text)) = 0
                If flag3 Then
                    MessageBox.Show("Please enter rate", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtRate.Focus()
                Else
                    Try
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText As String = "select ToppingName,PizzaSize from PizzaTopping where ToppingName=@d1 and PizzaSize=@d2"
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtToppingName.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag4 As Boolean = ModClasses.rdr.Read()
                        If flag4 Then
                            MessageBox.Show("Record Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            Me.txtToppingName.Text = ""
                            Me.txtToppingName.Focus()
                            Dim flag5 As Boolean = ModClasses.rdr IsNot Nothing
                            If flag5 Then
                                ModClasses.rdr.Close()
                            End If
                        Else
                            Me.auto()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = String.Concat(New String() {"insert into PizzaTopping(id,T_ID,ToppingName,PizzaSize,Rate,BackColor) VALUES (@d0,", Conversions.ToString(Conversion.Val(Me.txtToppingID.Text)), ",@d1,@d2,", Conversions.ToString(Conversion.Val(Me.txtRate.Text)), ",@d3)"})
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtToppingName.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d0", a7a)

                            ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.btnUIColor.BackColor.ToArgb())
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                            Dim st As String = String.Concat(New String() {"added the new topping '", Me.txtToppingName.Text, "' having topping id='", Me.txtToppingID.Text, "'"})
                            ModFunc.LogFunc(Me.lblUser.Text, st)
                            MessageBox.Show("Successfully saved", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                            Me.Getdata()
                            Me.AutoComplete()
                            Me.auto()
                        End If
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End Try
                End If
            End If
        End If
    End Sub

    ' Token: 0x06000235 RID: 565 RVA: 0x00013478 File Offset: 0x00011678
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000236 RID: 566 RVA: 0x000134E0 File Offset: 0x000116E0
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from PizzaTopping where T_ID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtToppingID.Text))
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                Dim st As String = String.Concat(New String() {"deleted the topping '", Me.txtToppingName.Text, "' having topping id='", Me.txtToppingID.Text, "'"})
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Getdata()
                Me.AutoComplete()
                Me.Reset()
            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Reset()
            End If
            Dim flag2 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag2 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000237 RID: 567 RVA: 0x00013668 File Offset: 0x00011868
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtToppingName.Text)) = 0
            If flag Then
                MessageBox.Show("Please enter topping name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtToppingName.Focus()
            Else
                Dim flag2 As Boolean = Strings.Len(Strings.Trim(Me.cmbPizzaSize.Text)) = 0
                If flag2 Then
                    MessageBox.Show("Please select pizza size", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.cmbPizzaSize.Focus()
                Else
                    Dim flag3 As Boolean = Strings.Len(Strings.Trim(Me.txtRate.Text)) = 0
                    If flag3 Then
                        MessageBox.Show("Please enter rate", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Me.txtRate.Focus()
                    Else
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText As String = "update PizzaTopping set ToppingName=@d1,PizzaSize=@d2,Rate=" + Conversions.ToString(Conversion.Val(Me.txtRate.Text)) + ",BackColor=@d4 where T_ID=@d3"
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtToppingName.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(Me.txtToppingID.Text))
                        ModClasses.cmd.Parameters.AddWithValue("@d4", Me.btnUIColor.BackColor.ToArgb())
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                        Dim st As String = String.Concat(New String() {"Updated the topping '", Me.txtToppingName.Text, "' having topping id='", Me.txtToppingID.Text, "'"})
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        MessageBox.Show("Successfully updated", "topping Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                        Me.btnUpdate.Enabled = False
                        Me.Getdata()
                        Me.AutoComplete()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000238 RID: 568 RVA: 0x00013908 File Offset: 0x00011B08
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT T_ID, RTRIM(ToppingName), RTRIM(PizzaSize), RTRIM(Rate),BackColor from PizzaTopping order by ToppingName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000239 RID: 569 RVA: 0x00013A18 File Offset: 0x00011C18
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x0600023A RID: 570 RVA: 0x00013A24 File Offset: 0x00011C24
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

    ' Token: 0x0600023B RID: 571 RVA: 0x00013B0C File Offset: 0x00011D0C
    Public Sub AutoComplete()
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Distinct (ToppingName) FROM PizzaTopping order by 1", ModClasses.con)
            ModClasses.ds = New DataSet()
            ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
            ModClasses.adp.Fill(ModClasses.ds, "PizzaTopping")
            Dim autoCompleteStringCollection As AutoCompleteStringCollection = New AutoCompleteStringCollection()
            Dim num As Integer = ModClasses.ds.Tables(0).Rows.Count - 1
            For i As Integer = 0 To num
                autoCompleteStringCollection.Add(ModClasses.ds.Tables(0).Rows(i)("ToppingName").ToString())
            Next
            Me.txtToppingName.AutoCompleteSource = AutoCompleteSource.CustomSource
            Me.txtToppingName.AutoCompleteCustomSource = autoCompleteStringCollection
            Me.txtToppingName.AutoCompleteMode = AutoCompleteMode.Suggest
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600023C RID: 572 RVA: 0x00013C44 File Offset: 0x00011E44
    Private Sub frmDish_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
        Me.fillCombo()
        Me.AutoComplete()
    End Sub

    ' Token: 0x0600023D RID: 573 RVA: 0x00013C5C File Offset: 0x00011E5C
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtToppingName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtToppingID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.cmbPizzaSize.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.txtRate.Text = dataGridViewRow.Cells(3).Value.ToString()
                Dim backColor As Color = Color.FromArgb(Conversions.ToInteger(dataGridViewRow.Cells(4).Value))
                Me.btnUIColor.BackColor = backColor
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600023E RID: 574 RVA: 0x00013DB4 File Offset: 0x00011FB4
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

    ' Token: 0x0600023F RID: 575 RVA: 0x00013EAC File Offset: 0x000120AC
    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT T_ID, RTRIM(ToppingName), RTRIM(PizzaSize), RTRIM(Rate),BackColor from PizzaTopping where ToppingName like N'%" + Me.txtSearchByTopping.Text + "%' order by ToppingName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000240 RID: 576 RVA: 0x00013FD0 File Offset: 0x000121D0
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Try
            Dim dialogResult As DialogResult = Me.ColorDialog1.ShowDialog()
            Dim flag As Boolean = dialogResult = dialogResult.OK
            If flag Then
                Me.btnUIColor.BackColor = Me.ColorDialog1.Color
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000241 RID: 577 RVA: 0x00014044 File Offset: 0x00012244
    Private Sub txtToppingName_LostFocus(sender As Object, e As EventArgs) Handles txtToppingName.LostFocus
        Me.txtToppingName.Text = Me.txtToppingName.Text.Trim()
    End Sub

End Class