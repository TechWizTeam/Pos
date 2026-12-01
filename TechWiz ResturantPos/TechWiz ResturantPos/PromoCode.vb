Imports System.Data.SqlClient

Public Class PromoCode

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
     Sub reset()
        txtPromo.Text = ""
        txtdiscount.Text = "0.00"
        txtPromo.Focus()
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        txtPromo.Enabled = True

        Getdata()
    End Sub
    Private Sub PromoCode_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        reset()
    End Sub
    Private Sub dgw_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgw.MouseClick
        Try
            If dgw.Rows.Count > 0 Then
                Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                txtCategoryName.Text = dr.Cells(0).Value.ToString()

                txtPromo.Text = dr.Cells(1).Value.ToString()
                txtdiscount.Text = dr.Cells(2).Value.ToString()
                txtPromo.Enabled = False
                btnUpdate.Enabled = True
                btnDelete.Enabled = True
                btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtPromo.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPromo.Focus()
            Return
        End If


        con = New SqlConnection(cs1)
        con.Open()

        Dim cb As String = "insert into Promocode(promo,DiscountPer,CreateDate,CreatedUser) VALUES (@d1,@d2,@d3,@d4)"
        cmd = New SqlCommand(cb)
        cmd.Connection = con
        cmd.Parameters.AddWithValue("@d1", txtPromo.Text)
        cmd.Parameters.AddWithValue("@d2", Val(txtdiscount.Text))
        cmd.Parameters.AddWithValue("@d3", from.Value.Date)
        cmd.Parameters.AddWithValue("@d4", frmLogin.UserID.Text)

        cmd.ExecuteReader()
        con.Close()
        MessageBox.Show("Successfully saved", "Category", MessageBoxButtons.OK, MessageBoxIcon.Information)
        btnSave.Enabled = False
        Getdata()


        reset()
    End Sub
    Public Sub Getdata()
        Try
            con = New SqlConnection(cs1)
            con.Open()
            cmd = New SqlCommand("SELECT RTRIM(id),RTRIM(promo), (DiscountPer), (CreateDate),CreatedUser,UsedDate,UsedUser,Used from Promocode order by id", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtPromo.Text = "" Then
            MessageBox.Show("اختر اسم القسم اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPromo.Focus()
            Return
        End If
        '   Dim cb As String = "insert into Temp_Category_Discount(category,discountper,from_date,to_date) VALUES (@d1,@d2,@d3,@d4)"


        con = New SqlConnection(cs1)
        con.Open()
        Dim cb As String = "update Promocode set DiscountPer=@d1 where id=@d5"
        cmd = New SqlCommand(cb)
        cmd.Connection = con

        cmd.Parameters.AddWithValue("@d5", txtCategoryName.Text)



        cmd.Parameters.AddWithValue("@d1", Val(txtPromo.Text))



        cmd.ExecuteReader()
        con.Close()

        MessageBox.Show("Successfully updated", "category Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        btnUpdate.Enabled = False
        Getdata()

        reset()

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

            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            Dim cmdText As String = "select promo from Promocode where used='Yes' and id=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategoryName.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("لا يمكن مسح بروموكود تم استخدامه بالفعل", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else


                Dim RowsAffected As Integer = 0

                con = New SqlConnection(cs1)
                con.Open()
                Dim cq As String = "delete from Promocode where id=@d1"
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

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Public Function GenerateRandomString(ByRef iLength As Integer) As String
        Dim rdm As New Random()
        Dim allowChrs() As Char = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray()
        Dim sResult As String = ""

        For i As Integer = 0 To iLength - 1
            sResult += allowChrs(rdm.Next(0, allowChrs.Length))
        Next

        Return sResult
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtPromo.Text = GenerateRandomString(6)
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        reset()
    End Sub
End Class