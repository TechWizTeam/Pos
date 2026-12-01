Imports System.Data.SqlClient

Public Class CategroryTempDiscount

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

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
    Sub reset()
        cmbCategory.Text = ""
        txtdiscount.Text = "0.00"
        cmbCategory.Focus()
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        from.Value = DateAndTime.Now
        date_to.Value = DateAndTime.Now
        fillCombo()
        Getdata()
    End Sub
    Private Sub CategroryTempDiscount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reset()
    End Sub
    Private Sub dgw_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Try
            If dgw.Rows.Count > 0 Then
                Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                txtCategoryName.Text = dr.Cells(0).Value.ToString()

                cmbCategory.Text = dr.Cells(1).Value.ToString()
                txtdiscount.Text = dr.Cells(2).Value.ToString()
                from.Value = dr.Cells(3).Value.ToString()
                date_to.Value = dr.Cells(4).Value.ToString()
                btnUpdate.Enabled = True
                btnDelete.Enabled = True
                btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbCategory.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCategory.Focus()
            Return
        End If


        con = New SqlConnection(cs)
        con.Open()

        Dim cb As String = "insert into Temp_Category_Discount(category,discountper,from_date,to_date) VALUES (@d1,@d2,@d3,@d4)"
        cmd = New SqlCommand(cb)
        cmd.Connection = con
        cmd.Parameters.AddWithValue("@d1", cmbCategory.Text)
        cmd.Parameters.AddWithValue("@d2", Val(txtdiscount.Text))
        cmd.Parameters.AddWithValue("@d3", from.Value.Date)
        cmd.Parameters.AddWithValue("@d4", date_to.Value.Date)

        cmd.ExecuteReader()
        con.Close()
        MessageBox.Show("Successfully saved", "Category", MessageBoxButtons.OK, MessageBoxIcon.Information)
        btnSave.Enabled = False
        Getdata()

    End Sub
    Public Sub Getdata()
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(category), (discountper), (from_date),to_date from Temp_Category_Discount order by category", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4))
            End While
            dgw.RowHeadersVisible = True
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If cmbCategory.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCategory.Focus()
            Return
        End If
        '   Dim cb As String = "insert into Temp_Category_Discount(category,discountper,from_date,to_date) VALUES (@d1,@d2,@d3,@d4)"


        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "update Temp_Category_Discount set category=@d1,discountper=@d2,from_date=@d3,to_date=@d4 where id=@d5"
        cmd = New SqlCommand(cb)
        cmd.Connection = con

        cmd.Parameters.AddWithValue("@d5", txtCategoryName.Text)



        cmd.Parameters.AddWithValue("@d1", cmbCategory.Text)
        cmd.Parameters.AddWithValue("@d2", Val(txtdiscount.Text))
        cmd.Parameters.AddWithValue("@d3", from.Value.Date)
        cmd.Parameters.AddWithValue("@d4", date_to.Value.Date)


        cmd.ExecuteReader()
        con.Close()

        MessageBox.Show("Successfully updated", "category Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        btnUpdate.Enabled = False
        Getdata()


    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DeleteRecord()

        Try

            Dim RowsAffected As Integer = 0

            con = New SqlConnection(cs)
            con.Open()
            Dim cq As String = "delete from Temp_Category_Discount where id=@d1"
            cmd = New SqlCommand(cq)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", txtCategoryName.Text)
            RowsAffected = cmd.ExecuteNonQuery()
            If RowsAffected > 0 Then

                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Getdata()
                reset()

            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                reset()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged

    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click

    End Sub

    Private Sub Guna2DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class