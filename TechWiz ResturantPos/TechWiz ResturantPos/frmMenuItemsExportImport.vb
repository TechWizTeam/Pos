Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmMenuItemsExportImport

    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(DishName), RTRIM(Category), RTRIM(Rate),RTRIM(Discount) from Dish order by DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001542 RID: 5442 RVA: 0x00117CBC File Offset: 0x00115EBC
    Private Sub frmLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x06001543 RID: 5443 RVA: 0x00117CC8 File Offset: 0x00115EC8
    Public Sub Reset()
        Me.txtSearchByDish.Text = ""
        Me.txtCategory.Text = ""
        Me.DataGridView1.DataSource = Nothing
        Me.DataGridView1.Visible = False
        Me.btnUpdate.Enabled = False
        Me.Getdata()
    End Sub

    ' Token: 0x06001544 RID: 5444 RVA: 0x00117D26 File Offset: 0x00115F26
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001545 RID: 5445 RVA: 0x00117D30 File Offset: 0x00115F30
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    ' Token: 0x06001546 RID: 5446 RVA: 0x00117D40 File Offset: 0x00115F40
    Private Sub txtSearchByDish_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByDish.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(DishName), RTRIM(Category), RTRIM(Rate),RTRIM(Discount) from Dish where DishName like N'%" + Me.txtSearchByDish.Text + "%' order by DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001547 RID: 5447 RVA: 0x00117E58 File Offset: 0x00116058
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

    ' Token: 0x06001548 RID: 5448 RVA: 0x00117F40 File Offset: 0x00116140
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Try
            Dim openFileDialog As OpenFileDialog = New OpenFileDialog()
            openFileDialog.Filter = "Excel Files | *.xlsx; *.xls;| All Files (*.*)| *.*"
            Dim flag As Boolean = openFileDialog.ShowDialog() = DialogResult.OK AndAlso Operators.CompareString(openFileDialog.FileName, "", False) <> 0
            If flag Then
                Me.Cursor = Cursors.WaitCursor
                Me.Timer1.Enabled = True
                Dim fileName As String = openFileDialog.FileName
                Dim oleDbConnection As OleDbConnection = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties=Excel 8.0;")
                Dim oleDbDataAdapter As OleDbDataAdapter = New OleDbDataAdapter("select * from [Sheet1$]", oleDbConnection)
                oleDbConnection.Open()
                Dim dataSet As DataSet = New DataSet()
                oleDbDataAdapter.Fill(dataSet)
                Me.DataGridView1.Visible = True
                Me.DataGridView1.DataSource = dataSet.Tables(0)
                Me.btnUpdate.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001549 RID: 5449 RVA: 0x00118050 File Offset: 0x00116250
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub

    ' Token: 0x0600154A RID: 5450 RVA: 0x0011806C File Offset: 0x0011626C
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Me.DataGridView1.RowCount = 0
            If flag Then
                MessageBox.Show("Sorry nothing to update.." & vbCrLf & "Please retrieve data in datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            Else
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.Cursor = Cursors.WaitCursor
                        Me.Timer1.Enabled = True
                        SqlConnection.ClearAllPools()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText As String = String.Concat(New String() {"update Dish set Category=@d2,Rate=", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value))), ",Discount=", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value))), " where DishName=@d1"})
                        ModClasses.cmd = New SqlCommand(cmdText)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                        ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                MessageBox.Show("Successfully Updated", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.DataGridView1.DataSource = Nothing
                Me.Reset()
            End If
        Catch ex As SqlException
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            ModClasses.con.Close()
        End Try
    End Sub

    ' Token: 0x0600154B RID: 5451 RVA: 0x001182A8 File Offset: 0x001164A8
    Private Sub frmMenuItemsExportImport_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        frmMenuItem.Getdata()
    End Sub

    ' Token: 0x0600154C RID: 5452 RVA: 0x001182BC File Offset: 0x001164BC
    Private Sub txtCategory_TextChanged(sender As Object, e As EventArgs) Handles txtCategory.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(DishName), RTRIM(Category), RTRIM(Rate),RTRIM(Discount) from Dish where Category like N'%" + Me.txtCategory.Text + "%' order by DishName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600154D RID: 5453 RVA: 0x001183D4 File Offset: 0x001165D4
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim flag As Boolean = Me.DataGridView1.RowCount = 0
            If flag Then
                MessageBox.Show("Sorry nothing to save.." & vbCrLf & "Please retrieve data in datagridview", "", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            Else
                Try
                    For Each obj As Object In CType(Me.DataGridView1.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Dim flag2 As Boolean = Not dataGridViewRow.IsNewRow
                        If flag2 Then
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText As String = "select DishName from Dish Where DishName=@d1"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag3 As Boolean = Not ModClasses.rdr.Read()
                            If flag3 Then
                                Me.Cursor = Cursors.WaitCursor
                                Me.Timer1.Enabled = True
                                SqlConnection.ClearAllPools()
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = String.Concat(New String() {"Insert Into Dish (DishName,Category,Rate,Discount,BackColor) Values(@d1,@d2,", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value))), ",", Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value))), ",-12439982)"})
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                            End If
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
                MessageBox.Show("Successfully saved", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.DataGridView1.DataSource = Nothing
                Me.Reset()
            End If
        Catch ex As SqlException
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            ModClasses.con.Close()
        End Try
    End Sub

    Private Sub btnImportExcel_Click(sender As Object, e As EventArgs) Handles btnImportExcel.Click

    End Sub
End Class