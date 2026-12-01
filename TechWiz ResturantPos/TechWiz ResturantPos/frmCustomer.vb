Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmCustomer

    Public Sub Reset()
        Me.txtCustomerName.Text = ""
        Me.txtContactNo.Text = ""
        Me.txtAddress.Text = ""
        Me.txtSearchByContactNo.Text = ""
        Me.txtSearchByCustomer.Text = ""
        Me.txtCustomerName.Focus()
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.btnDelete.Enabled = False
        Me.Getdata()
    End Sub

    ' Token: 0x06000110 RID: 272 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x06000111 RID: 273 RVA: 0x00008418 File Offset: 0x00006618
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtCustomerName.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter customer name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtCustomerName.Focus()
        Else

            Dim flag3 As Boolean = Operators.CompareString(Me.txtContactNo.Text, "", False) = 0
            If flag3 Then
                MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtContactNo.Focus()
            Else
                Try
                    Dim a7a As String
                    Dim Num As Integer = 0
                    con = New SqlConnection(cs)
                    con.Open()
                    Dim sql As String = ("SELECT MAX(ID) from HDCustomer")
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
                    con = New SqlConnection(cs)
                    con.Open()


                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "insert into HDCustomer(ID,CustomerName,Address,ContactNo,IDNo) VALUES (@d0,@d1,@d2,@d3,@d4)"
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d0", a7a + 1)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCustomerName.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtAddress.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtContactNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.TextBox1.Text)

                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    Dim st As String = "added the new Customer '" + Me.txtCustomerName.Text + "'"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully saved", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnSave.Enabled = False
                    Me.Getdata()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x06000112 RID: 274 RVA: 0x00008638 File Offset: 0x00006838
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

    ' Token: 0x06000113 RID: 275 RVA: 0x000086A0 File Offset: 0x000068A0
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "delete from HDCustomer where ID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtID.Text))
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag As Boolean = num > 0
            If flag Then
                Dim st As String = "deleted the Customer '" + Me.txtCustomerName.Text + "'"
                ModFunc.LogFunc(Me.lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Me.Getdata()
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

    ' Token: 0x06000114 RID: 276 RVA: 0x000087FC File Offset: 0x000069FC
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim flag As Boolean = Operators.CompareString(Me.txtCustomerName.Text, "", False) = 0
            If flag Then
                MessageBox.Show("Please enter customer name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtCustomerName.Focus()
            Else

                Dim flag3 As Boolean = Operators.CompareString(Me.txtContactNo.Text, "", False) = 0
                If flag3 Then
                    MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Me.txtContactNo.Focus()
                Else
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = If(("update HDCustomer set CustomerName=@d1,Address=@d2,ContactNo=@d3,IDNo=@d4 where ID=" + Conversions.ToString(Conversion.Val(Me.txtID.Text))), "")
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCustomerName.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", "")
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtContactNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", "")

                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    Dim st As String = "updated the Customer '" + Me.txtCustomerName.Text + "' details"
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully updated", "Customer Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnUpdate.Enabled = False
                    Me.Getdata()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellDoubleClick
        If Label2.Text = "DV" Then
            Dim i As Integer
            i = dgw.CurrentRow.Index
            frmPOS.lblMemberID.Text = dgw.Item(0, i).Value

            frmPOS.txtCustomerName.Text = dgw.Item(1, i).Value
            frmPOS.txtAddress.Text = dgw.Item(2, i).Value
            frmPOS.txtContactNo.Text = dgw.Item(3, i).Value
            frmPOS.TextBox1.Text = dgw.Item(4, i).Value

            Me.Close()
        ElseIf Label2.Text = "TA" Then
            Dim i As Integer
            i = dgw.CurrentRow.Index
            frmPOS.lblMemberID.Text = dgw.Item(0, i).Value
            frmPOS.Label53.Text = dgw.Item(0, i).Value
            frmPOS.cmbcustname.Text = dgw.Item(1, i).Value
            frmPOS.cmbphone.Text = dgw.Item(3, i).Value

            Me.Close()

        End If

    End Sub
    ' Token: 0x06000115 RID: 277 RVA: 0x00008A40 File Offset: 0x00006C40
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  ID, RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(IDNo) from HDCustomer order by ID", ModClasses.con)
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

    ' Token: 0x06000116 RID: 278 RVA: 0x00008B40 File Offset: 0x00006D40
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x06000117 RID: 279 RVA: 0x00008B4C File Offset: 0x00006D4C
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

    ' Token: 0x06000118 RID: 280 RVA: 0x00008C31 File Offset: 0x00006E31
    Private Sub frmCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x06000119 RID: 281 RVA: 0x00008C3C File Offset: 0x00006E3C
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtCustomerName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtContactNo.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.TextBox1.Text = dataGridViewRow.Cells(4).Value.ToString()

                Me.txtAddress.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600011A RID: 282 RVA: 0x00008D60 File Offset: 0x00006F60
    Private Sub txtSearchByCustomer_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByCustomer.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  ID, RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(IDNo) from HDCustomer Where CustomerName like N'%" + Me.txtSearchByCustomer.Text + "%' order by CustomerName", ModClasses.con)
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

    ' Token: 0x0600011B RID: 283 RVA: 0x00008E78 File Offset: 0x00007078
    Private Sub txtSearchByContactNo_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByContactNo.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  ID, RTRIM(CustomerName),RTRIM(Address),RTRIM(ContactNo),RTRIM(IDNo) from HDCustomer Where ContactNo like N'%" + Me.txtSearchByContactNo.Text + "%' order by CustomerName", ModClasses.con)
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

    ' Token: 0x0600011C RID: 284 RVA: 0x00008F90 File Offset: 0x00007190
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        frmCustomersExportImport.Reset()
        frmCustomersExportImport.ShowDialog()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class