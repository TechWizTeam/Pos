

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
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmCustomersExportImport

    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(CustomerName), RTRIM(Address), RTRIM(ContactNo) from HDCustomer order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060000B7 RID: 183 RVA: 0x00005988 File Offset: 0x00003B88
    Private Sub frmLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x060000B8 RID: 184 RVA: 0x00005994 File Offset: 0x00003B94
    Public Sub Reset()
        Me.txtSearchByCustomer.Text = ""
        Me.txtSearchByContactNo.Text = ""
        Me.DataGridView1.DataSource = Nothing
        Me.DataGridView1.Visible = False
        Me.Getdata()
    End Sub

    ' Token: 0x060000B9 RID: 185 RVA: 0x000059E5 File Offset: 0x00003BE5
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x060000BA RID: 186 RVA: 0x000059EF File Offset: 0x00003BEF
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub

    ' Token: 0x060000BB RID: 187 RVA: 0x00005A00 File Offset: 0x00003C00
    Private Sub txtSearchByCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByCustomer.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(CustomerName), RTRIM(Address), RTRIM(ContactNo) from HDCustomer where CustomerName like N'%" + Me.txtSearchByCustomer.Text + "%' order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060000BC RID: 188 RVA: 0x00005B08 File Offset: 0x00003D08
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

    ' Token: 0x060000BD RID: 189 RVA: 0x00005BF0 File Offset: 0x00003DF0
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
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060000BE RID: 190 RVA: 0x00005CF4 File Offset: 0x00003EF4
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub

    ' Token: 0x060000BF RID: 191 RVA: 0x00005D10 File Offset: 0x00003F10
    Private Sub frmMenuItemsExportImport_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        frmCustomer.Getdata()
    End Sub

    ' Token: 0x060000C0 RID: 192 RVA: 0x00005D24 File Offset: 0x00003F24
    Private Sub txtCategory_TextChanged(sender As Object, e As EventArgs)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT RTRIM(CustomerName), RTRIM(Address), RTRIM(ContactNo) from HDCustomer where ContactNo like N'%" + Me.txtSearchByContactNo.Text + "%' order by CustomerName", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060000C1 RID: 193 RVA: 0x00005E2C File Offset: 0x0000402C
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
                            Dim cmdText As String = "select CustomerName,Address,ContactNo from HDCustomer Where CustomerName=@d1 and Address=@d2 and ContactNo=@d3"
                            ModClasses.cmd = New SqlCommand(cmdText)
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d3", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                            Dim flag3 As Boolean = Not ModClasses.rdr.Read()
                            If flag3 Then
                                Me.Cursor = Cursors.WaitCursor
                                Me.Timer1.Enabled = True
                                SqlConnection.ClearAllPools()
                                ModClasses.con = New SqlConnection(ConnectionString.cs)
                                ModClasses.con.Open()
                                Dim cmdText2 As String = "Insert Into HDCustomer(CustomerName,Address,ContactNo) Values(@d1,@d2,@d3)"
                                ModClasses.cmd = New SqlCommand(cmdText2)
                                ModClasses.cmd.Connection = ModClasses.con
                                ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                                ModClasses.cmd.Parameters.AddWithValue("@d3", dataGridViewRow.Cells(2).Value.ToString())
                                ModClasses.cmd.ExecuteReader()
                                ModClasses.con.Close()
                                ModClasses.con.Dispose()
                            End If
                            ModClasses.con.Close()
                            ModClasses.con.Dispose()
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