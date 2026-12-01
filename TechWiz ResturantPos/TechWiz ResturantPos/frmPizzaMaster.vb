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



Public Class frmPizzaMaster
    Private Sub auto()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT MAX(Pizza_ID) FROM PizzaMaster"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
            If flag Then
                Dim num As Integer = 1
                Me.txPizzaID.Text = num.ToString()
            Else
                Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
                Me.txPizzaID.Text = num.ToString()
            End If
            ModClasses.con.Close()
            ModClasses.con.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000175 RID: 373 RVA: 0x0000B904 File Offset: 0x00009B04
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

    ' Token: 0x06000176 RID: 374 RVA: 0x0000BA28 File Offset: 0x00009C28
    Public Sub Reset()
        Me.cmbPizzaSize.SelectedIndex = -1
        Me.txtRate.Text = ""
        Me.txtSearchByPizza.Text = ""
        Me.txtDescription.Text = ""
        Me.txtPizzaName.Text = ""
        Me.txtDiscountPer.Text = "0.00"
        Me.txtPizzaName.Focus()
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.btnDelete.Enabled = False
        Me.btnUIColor.BackColor = Color.Gainsboro
        Me.auto()
    End Sub

    ' Token: 0x06000177 RID: 375 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x06000178 RID: 376 RVA: 0x0000BAE4 File Offset: 0x00009CE4
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtPizzaName.Text)) = 0
        If flag Then
            MessageBox.Show("Please enter Pizza name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtPizzaName.Focus()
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
                        Dim cmdText As String = "select PizzaName,PizzaSize from PizzaMaster where PizzaName=@d1 and PizzaSize=@d2"
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaName.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag4 As Boolean = ModClasses.rdr.Read()
                        If flag4 Then
                            MessageBox.Show("Record Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            Me.txtPizzaName.Text = ""
                            Me.txtPizzaName.Focus()
                            Dim flag5 As Boolean = ModClasses.rdr IsNot Nothing
                            If flag5 Then
                                ModClasses.rdr.Close()
                            End If
                        Else
                            Me.auto()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = String.Concat(New String() {"insert into PizzaMaster(Pizza_ID,PizzaName,PizzaSize,Rate,BackColor,Description,Discount) VALUES (", Conversions.ToString(Conversion.Val(Me.txPizzaID.Text)), ",@d1,@d2,", Conversions.ToString(Conversion.Val(Me.txtRate.Text)), ",@d3,@d4,@d5)"})
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaName.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Me.btnUIColor.BackColor.ToArgb())
                            ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtDescription.Text)
                            ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(Me.txtDiscountPer.Text))
                            ModClasses.cmd.ExecuteReader()
                            ModClasses.con.Close()
                            Dim st As String = String.Concat(New String() {"added the new Pizza '", Me.txtPizzaName.Text, "' having Pizza id='", Me.txPizzaID.Text, "'"})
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

    ' Token: 0x06000179 RID: 377 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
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

    ' Token: 0x0600017A RID: 378 RVA: 0x0000BF2C File Offset: 0x0000A12C
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from PizzaMaster where Pizza_ID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txPizzaID.Text))
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                Dim st As String = String.Concat(New String() {"deleted the Pizza '", Me.txtPizzaName.Text, "' having Pizza id='", Me.txPizzaID.Text, "'"})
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

    ' Token: 0x0600017B RID: 379 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtPizzaName.Text)) = 0
            If flag Then
                MessageBox.Show("Please enter Pizza name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtPizzaName.Focus()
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
                        Dim cmdText As String = String.Concat(New String() {"update PizzaMaster set PizzaName=@d1,PizzaSize=@d2,Rate=", Conversions.ToString(Conversion.Val(Me.txtRate.Text)), ",BackColor=@d4,Description=@d5,Discount= ", Conversions.ToString(Conversion.Val(Me.txtDiscountPer.Text)), " where Pizza_ID=@d3"})
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtPizzaName.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Me.cmbPizzaSize.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(Me.txPizzaID.Text))
                        ModClasses.cmd.Parameters.AddWithValue("@d4", Me.btnUIColor.BackColor.ToArgb())
                        ModClasses.cmd.Parameters.AddWithValue("@d5", Me.txtDescription.Text)
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                        Dim st As String = String.Concat(New String() {"Updated the Pizza '", Me.txtPizzaName.Text, "' having Pizza id='", Me.txPizzaID.Text, "'"})
                        ModFunc.LogFunc(Me.lblUser.Text, st)
                        MessageBox.Show("Successfully updated", "Pizza Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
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

    ' Token: 0x0600017C RID: 380 RVA: 0x0000C3A4 File Offset: 0x0000A5A4
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Pizza_ID, RTRIM(PizzaName),RTRIM(Description), RTRIM(PizzaSize), RTRIM(Rate),Discount,BackColor from PizzaMaster order by PizzaName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600017D RID: 381 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x0600017E RID: 382 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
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

    ' Token: 0x0600017F RID: 383 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
    Public Sub AutoComplete()
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Distinct (PizzaName) FROM PizzaMaster order by 1", ModClasses.con)
            ModClasses.ds = New DataSet()
            ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
            ModClasses.adp.Fill(ModClasses.ds, "PizzaMaster")
            Dim autoCompleteStringCollection As AutoCompleteStringCollection = New AutoCompleteStringCollection()
            Dim num As Integer = ModClasses.ds.Tables(0).Rows.Count - 1
            For i As Integer = 0 To num
                autoCompleteStringCollection.Add(ModClasses.ds.Tables(0).Rows(i)("PizzaName").ToString())
            Next
            Me.txtPizzaName.AutoCompleteSource = AutoCompleteSource.CustomSource
            Me.txtPizzaName.AutoCompleteCustomSource = autoCompleteStringCollection
            Me.txtPizzaName.AutoCompleteMode = AutoCompleteMode.Suggest
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000180 RID: 384 RVA: 0x0000C700 File Offset: 0x0000A900
    Private Sub frmDish_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
        Me.fillCombo()
        Me.AutoComplete()
    End Sub

    ' Token: 0x06000181 RID: 385 RVA: 0x0000C718 File Offset: 0x0000A918
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtPizzaName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txPizzaID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtDescription.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.cmbPizzaSize.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtRate.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountPer.Text = dataGridViewRow.Cells(5).Value.ToString()
                Dim backColor As Color = Color.FromArgb(Conversions.ToInteger(dataGridViewRow.Cells(6).Value))
                Me.btnUIColor.BackColor = backColor
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000182 RID: 386 RVA: 0x0000C8B4 File Offset: 0x0000AAB4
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

    ' Token: 0x06000183 RID: 387 RVA: 0x0000C9AC File Offset: 0x0000ABAC
    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Pizza_ID, RTRIM(PizzaName),RTRIM(Description), RTRIM(PizzaSize), Rate,Discount,BackColor from PizzaMaster where PizzaName like N'%" + Me.txtSearchByPizza.Text + "%' order by PizzaName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06000184 RID: 388 RVA: 0x0000CAFC File Offset: 0x0000ACFC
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

    ' Token: 0x06000185 RID: 389 RVA: 0x0000CB70 File Offset: 0x0000AD70
    Private Sub txtPizzaName_LostFocus(sender As Object, e As EventArgs) Handles txtPizzaName.LostFocus
        Me.txtPizzaName.Text = Me.txtPizzaName.Text.Trim()
    End Sub

    ' Token: 0x06000186 RID: 390 RVA: 0x0000CB90 File Offset: 0x0000AD90
    Private Sub txtDiscountPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscountPer.KeyPress
        Dim keyChar As Char = e.KeyChar
        Dim flag As Boolean = Char.IsControl(keyChar)
        If Not flag Then
            Dim flag2 As Boolean = Char.IsDigit(keyChar) OrElse keyChar = "."c
            If flag2 Then
                Dim text As String = Me.txtDiscountPer.Text
                Dim selectionStart As Integer = Me.txtDiscountPer.SelectionStart
                Dim selectionLength As Integer = Me.txtDiscountPer.SelectionLength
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
End Class