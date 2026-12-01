Imports System.Data.SqlClient

Public Class frmStockIn_StoreRecord

    Public Sub GetData()
        Try
            con = New SqlConnection(cs5)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),Temp_Stock_Store.Dish,RTRIM(Dish.Category),Qty,RTRIM(Dish.Rate) from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 order by Dish"
            cmd = New SqlCommand(sql, con)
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
    Private Sub frmLogs_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        GetData()
        a7a()

    End Sub
    Sub Reset()
        txtItemName.Text = ""
        GetData()
    End Sub
    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Reset()
    End Sub

    Private Sub btnExportExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportExcel.Click
        ExportExcel(dgw)
    End Sub

    Private Sub dgw_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs)
        Dim strRowNumber As String = (e.RowIndex + 1).ToString()
        Dim size As SizeF = e.Graphics.MeasureString(strRowNumber, Me.Font)
        If dgw.RowHeadersWidth < Convert.ToInt32((size.Width + 20)) Then
            dgw.RowHeadersWidth = Convert.ToInt32((size.Width + 20))
        End If
        Dim b As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(strRowNumber, Me.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2))
    End Sub

    Private Sub txtItemName_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtItemName.TextChanged
        Try
            con = New SqlConnection(cs5)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),Temp_Stock_Store.Dish,RTRIM(Dish.Category),Qty,RTRIM(Dish.Rate) from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 and Temp_Stock_Store.Dish like N'%" & txtItemName.Text & "%'  or Temp_Stock_Store.barcode='" & txtItemName.Text & "'  order by Dish"
            cmd = New SqlCommand(sql, con)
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim myDA, myDA1 As New SqlDataAdapter()
            Dim myDS As New DataSet 'The DataSet you created.

            con = New SqlConnection(cs5)
            con.Open()
            Dim ct As String = "Select Dish,Category,Qty from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 order by Category"
            cmd = New SqlCommand(ct)
            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If Not rdr.Read() Then
                MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
                If (rdr IsNot Nothing) Then
                    rdr.Close()
                End If
                Return
            End If
            Cursor = Cursors.WaitCursor
            con = New SqlConnection(cs5)
            con.Open()
            cmd = New SqlCommand("Select Dish,Category,Qty from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 order by Category", con)

            adp = New SqlDataAdapter(cmd)
            dtable = New DataTable()
            adp.Fill(dtable)
            con.Close()
            ds = New DataSet()
            ds.Tables.Add(dtable)
            ds.WriteXmlSchema("a7a.xml")

            con.Open()
            'cmd = New SqlCommand("SELECT  HotelName ,Address ,ContactNo  FROM Hotel", con)

            'adp = New SqlDataAdapter(cmd)
            'dtable = New DataTable()
            'adp.Fill(dtable)
            'con.Close()
            'ds = New DataSet()
            'ds.Tables.Add(dtable)
            'ds.WriteXmlSchema("a7a2.xml")
            'myDA1.Fill(myDS, "Hotel")
            Dim rpt As New rptstoke
            rpt.SetDataSource(ds)
            frmReport.CrystalReportViewer1.ReportSource = rpt
            frmReport.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub txtItemName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemName.KeyDown
        If e.KeyCode = Keys.Enter Then

            con = New SqlConnection(cs5)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),Temp_Stock_Store.Dish,RTRIM(Dish.Category),Qty,RTRIM(Dish.Rate) from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 and Temp_Stock_Store.barcode = '" & txtItemName.Text & "'  order by Dish"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4))
            End While
            con.Close()
        End If

    End Sub
    Sub a7a()
        Try


            Dim sqlConnection As SqlConnection = New SqlConnection(ConnectionString.cs1)
            sqlConnection.Open()
            ModClasses.adp = New SqlDataAdapter()
            ModClasses.adp.SelectCommand = New SqlCommand("SELECT RTRIM(name) FROM [constring] order by id", sqlConnection)
            ModClasses.ds = New DataSet("ds")
            ModClasses.adp.Fill(ModClasses.ds)
            Dim dataTable As DataTable = ModClasses.ds.Tables(0)
            Me.ComboBox1.Items.Clear()
            Try
                For Each obj As Object In dataTable.Rows
                    Dim dataRow As DataRow = CType(obj, DataRow)
                    Me.ComboBox1.Items.Add(dataRow(0).ToString())
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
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
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Try

            Dim conn As New SqlConnection(cs1)
            conn.Open()
            Dim cmdd As New SqlCommand
            cmdd = conn.CreateCommand()
            cmdd.CommandText = "SELECT RTRIM(constring) from constring where name=@d1"
            cmdd.Parameters.AddWithValue("@d1", ComboBox1.Text)

            rdr = cmdd.ExecuteReader()
            rdr.Read()
            cs5 = rdr(0)
            GetData()

        Catch ex As Exception

        End Try
    End Sub


    Private Sub dgw_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        Try
            Dim blackjoo As New barcode
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)




                blackjoo.txtbarcode.Text = dataGridViewRow.Cells(0).Value.ToString()
                blackjoo.item.Text = dataGridViewRow.Cells(1).Value.ToString()
                blackjoo.price.Text = dataGridViewRow.Cells(4).Value.ToString()
                blackjoo.price.Text = dataGridViewRow.Cells(4).Value.ToString()
                blackjoo.nud_Count.Value = dataGridViewRow.Cells(3).Value.ToString()


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText1 As String = "select barcode from items where barcode=@d1"
                ModClasses.cmd = New SqlCommand(cmdText1)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", blackjoo.txtbarcode.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim a7a As Boolean = ModClasses.rdr.Read()

                If a7a Then

                    rdr.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = String.Concat(New String() {"select barcode,item,price,text_left,text_up,barcode_left,bacrode_up,font_size,barcode_w,barcode_h,price_up,price_left,qty,cost from items where barcode = @d1"})

                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", blackjoo.txtbarcode.Text)
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    ModClasses.rdr.Read()

                    blackjoo.txtbarcode.Text = rdr.GetValue(0)

                    blackjoo.item.Text = rdr.GetValue(1)

                    blackjoo.price.Text = rdr.GetValue(2)

                    blackjoo.NumericUpDown1.Text = rdr.GetValue(3)

                    blackjoo.NumericUpDown2.Text = rdr.GetValue(4)

                    blackjoo.nud_MarginH.Text = rdr.GetValue(5)

                    blackjoo.nud_MarginW.Text = rdr.GetValue(6)

                    blackjoo.NumericUpDown3.Text = rdr.GetValue(7)

                    blackjoo.nud_MarginWBrcode.Text = rdr.GetValue(8)

                    blackjoo.nud_MarginHBrcode.Text = rdr.GetValue(9)

                    blackjoo.NumericUpDown6.Text = rdr.GetValue(10)

                    blackjoo.NumericUpDown5.Text = rdr.GetValue(11)
                    blackjoo.nud_Count.Value = rdr.GetValue(12)
                    blackjoo.cost.Text = rdr.GetValue(13)

                    rdr.Close()

                Else
                    rdr.Close()
                End If



            End If
            blackjoo.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged
        Try
            con = New SqlConnection(cs5)
            con.Open()
            Dim sql As String = "Select RTRIM(Temp_Stock_Store.barcode),Temp_Stock_Store.Dish,RTRIM(Dish.Category),Qty,RTRIM(Dish.Rate) from temp_stock_Store,Dish where Temp_Stock_Store.Dish=Dish.DishName and Qty > 0 and Dish.Category = N'" & cmbCategory.Text & "'  order by Dish"
            cmd = New SqlCommand(sql, con)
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
End Class

