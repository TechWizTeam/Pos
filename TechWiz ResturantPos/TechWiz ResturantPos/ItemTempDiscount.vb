Imports System.Data.SqlClient

Public Class ItemTempDiscount

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
    Public Sub fillCombo()
        Try
            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(DishName) FROM Dish order by 1", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.CmbItemName.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.CmbItemName.Items.Add(dataRow(0).ToString())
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
        CmbItemName.Text = ""
        txtdiscount.Text = "0.00"
        CmbItemName.Focus()
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        from.Value = DateAndTime.Now
        date_to.Value = DateAndTime.Now
        fillCombo()
        Getdata()

    End Sub
    Private Sub ItemTempDiscount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reset()
    End Sub
    Private Sub dgw_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgw.MouseClick
        Try
            If dgw.Rows.Count > 0 Then
                Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                txtCategoryName.Text = dr.Cells(0).Value.ToString()

                CmbItemName.Text = dr.Cells(1).Value.ToString()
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


    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown

        If e.KeyCode = Keys.Enter Then


            Try
                ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                ModClasses.con2.Open()
                ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                ModClasses.cmd2.CommandText = "SELECT DishName FROM Dish where barcode=@d1 "
                ModClasses.cmd2.Parameters.AddWithValue("@d1", txtBarcode.Text)
                ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                Dim flag22 As Boolean = ModClasses.rdr2.Read()
                If flag22 Then
                    Me.CmbItemName.SelectedItem = rdr2.GetValue(0)
                Else
                    Dim result As DialogResult = MessageBox.Show("المنتج غير مسجل من قبل",
                              "Error",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Error)

                    If result = DialogResult.No Then
                        Exit Sub
                    ElseIf result = DialogResult.Yes Then

                        frmMenuItem.Reset()



                        '       frmMenuItem.txtbarcode.Text = txtBarcode.Text
                        frmMenuItem.txtItemName.Text = CmbItemName.Text

                        frmMenuItem.ShowDialog()
                    End If
                End If


                Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
                If flag23 Then
                    ModClasses.rdr2.Close()
                End If
                Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
                If flag33 Then
                    ModClasses.con2.Close()
                End If

            Catch ex As Exception

            End Try

        End If



    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If CmbItemName.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CmbItemName.Focus()
            Return
        End If


        con = New SqlConnection(cs)
        con.Open()

        Dim cb As String = "insert into Temp_Item_Discount(Item,discountper,from_date,to_date) VALUES (@d1,@d2,@d3,@d4)"
        cmd = New SqlCommand(cb)
        cmd.Connection = con
        cmd.Parameters.AddWithValue("@d1", CmbItemName.Text)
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
            cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(Item), (discountper), (from_date),to_date from Temp_Item_Discount order by Item", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If CmbItemName.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CmbItemName.Focus()
            Return
        End If
        '   Dim cb As String = "insert into Temp_Category_Discount(category,discountper,from_date,to_date) VALUES (@d1,@d2,@d3,@d4)"


        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "update Temp_Item_Discount set Item=@d1,discountper=@d2,from_date=@d3,to_date=@d4 where id=@d5"
        cmd = New SqlCommand(cb)
        cmd.Connection = con

        cmd.Parameters.AddWithValue("@d5", txtCategoryName.Text)



        cmd.Parameters.AddWithValue("@d1", CmbItemName.Text)
        cmd.Parameters.AddWithValue("@d2", Val(txtdiscount.Text))
        cmd.Parameters.AddWithValue("@d3", from.Value.Date)
        cmd.Parameters.AddWithValue("@d4", date_to.Value.Date)


        cmd.ExecuteReader()
        con.Close()

        MessageBox.Show("Successfully updated", "Items Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
            Dim cq As String = "delete from Temp_Item_Discount where id=@d1"
            cmd = New SqlCommand(cq)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", txtCategoryName.Text)
            RowsAffected = cmd.ExecuteNonQuery()
            If RowsAffected > 0 Then

                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Getdata()
                Reset()

            Else
                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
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
End Class