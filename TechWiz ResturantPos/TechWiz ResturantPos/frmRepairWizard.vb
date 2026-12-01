Imports System.Data.SqlClient
Imports System.Runtime.CompilerServices
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmRepairWizard


    'Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
    '    TextBox1.Text = (Val(price.Text) / Val(TextBox2.Text) * 100)
    '    TextBox3.Text = Val(price.Text) - (Val(price.Text) * Val(TextBox1.Text) / 100)
    'End Sub


    Sub resest()


        Reset2()
        Reset()
        FillCombo()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Reset()
        Me.Close()
    End Sub
    Sub FillCombo()
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(CustomerName) FROM RepairCustomer ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            CmbClint.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                CmbClint.Items.Add(drow(0).ToString())
            Next
            CmbClint.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbClint.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(ContactNo) FROM RepairCustomer ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbPhone.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                cmbPhone.Items.Add(drow(0).ToString())
            Next
            cmbPhone.AutoCompleteMode = AutoCompleteMode.Suggest
            cmbPhone.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Brand) FROM PhoneList ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            CmbBrand.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                CmbBrand.Items.Add(drow(0).ToString())
            Next
            CmbBrand.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbBrand.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(DeviceState) FROM RepairInfo ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            CmbState.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                CmbState.Items.Add(drow(0).ToString())
            Next
            CmbState.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbState.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT  Dish.barcode,Dish.DishName, Dish.BackColor,Dish.Category, Temp_Stock_Store.Qty,Dish.Rate FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where Category.CategoryName=N'صيانة' ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            ComboBox1.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                ComboBox1.Items.Add(drow(1).ToString())
            Next
            'ComboBox1.AutoCompleteMode = AutoCompleteMode.Suggest
            'ComboBox1.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(Type) FROM Issuse ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            CmbRebairType.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                CmbRebairType.Items.Add(drow(0).ToString())
            Next
            CmbRebairType.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbRebairType.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Try
            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(SpendTime) FROM RepairInfo ", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbTime.Items.Clear()
            For Each drow As DataRow In dtable.Rows
                cmbTime.Items.Add(drow(0).ToString())
            Next
            cmbTime.AutoCompleteMode = AutoCompleteMode.Suggest
            cmbTime.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText4 As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty,Dish.Rate FROM Temp_Stock_Store INNER JOIN Dish ON Temp_Stock_Store.barcode = Dish.barcode where Dish.Category=N'صيانة' ORDER BY 1;"
            ModClasses.cmd = New SqlCommand(cmdText4)
            ' ModClasses.cmd.Parameters.AddWithValue("@d1", Me.str1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button2 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                button2.Text = Conversions.ToString(ModClasses.rdr.GetValue(1)) & vbNewLine & Conversions.ToString(ModClasses.rdr.GetValue(5)) & " L.E"
                Dim backColor2 As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button2.FillColor = backColor2
                button2.FillColor2 = backColor2
                button2.Width = 130
                button2.Height = 60
                button2.Animated = True
                button2.BorderRadius = 10
                button2.BorderThickness = 1
                button2.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button2.ForeColor = Color.White
                Me.flpItemsTA.Controls.Add(button2)
                AddHandler button2.Click, AddressOf Me.ButtonTA1_Click
            End While
            ModClasses.con.Close()
        Catch ex As Exception

        End Try


    End Sub
    Dim CusID As String
    Dim ModelID As String
    Dim IssuseID As String
    Dim repairID As String
    Dim repairNo As String

    Public Sub auto()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT TOP 1 ID FROM RepairInfo ORDER BY ID DESC"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Connection = ModClasses.con
        Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
        If flag Then
            Dim num As Integer = 1
            repairID = num.ToString()
            repairNo = "Repair-" + repairID.ToString()
        Else
            Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
            repairID = num + 1
            repairNo = "Repair-" + repairID.ToString()
        End If
        ModClasses.cmd.Dispose()
        ModClasses.con.Close()
        ModClasses.con.Dispose()
    End Sub
    Function GetRisk()
        Dim value As String
        If CbRisk.Checked = True Then
            value = "Yes"
            txtRiskPer.Enabled = True
        Else
            value = "No"
            txtRiskPer.Enabled = False

        End If
        Return value
    End Function
    Sub InsertCus()
        Try
            If CusID = "" Then

                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from RepairCustomer where ContactNo=@d1"
                    cmd.Parameters.AddWithValue("@d1", cmbPhone.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        CusID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()

                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText66 As String = String.Concat(New String() {"insert into RepairCustomer(CustomerName, ContactNo) Values (@d1,@d2)"})
                        ModClasses.cmd = New SqlCommand(cmdText66)
                        ModClasses.cmd.Parameters.AddWithValue("@d1", CmbClint.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", cmbPhone.Text)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try

                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from RepairCustomer where ContactNo=@d1"
                    cmd.Parameters.AddWithValue("@d1", cmbPhone.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        CusID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try
            End If
        Catch ex As Exception

        End Try


    End Sub


    Sub InsertIssuse()
        Try
            If IssuseID = "" Then

                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from Issuse where Issuse=@d1"
                    cmd.Parameters.AddWithValue("@d1", CmbIssuse.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        IssuseID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()

                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText66 As String = String.Concat(New String() {"insert into Issuse(Type, Issuse) Values (@d1,@d2)"})
                        ModClasses.cmd = New SqlCommand(cmdText66)
                        ModClasses.cmd.Parameters.AddWithValue("@d1", CmbRebairType.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", CmbIssuse.Text)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try


                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from Issuse where Issuse=@d1"
                    cmd.Parameters.AddWithValue("@d1", CmbIssuse.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        IssuseID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try
            End If
        Catch ex As Exception

        End Try


    End Sub

    Sub InsertModel()
        Try
            If ModelID = "" Then
                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from PhoneList where Model=@d1"
                    cmd.Parameters.AddWithValue("@d1", CmbModel.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        ModelID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText66 As String = String.Concat(New String() {"insert into PhoneList(Brand, Model) Values (@d1,@d2)"})
                        ModClasses.cmd = New SqlCommand(cmdText66)
                        ModClasses.cmd.Parameters.AddWithValue("@d1", CmbBrand.Text)
                        ModClasses.cmd.Parameters.AddWithValue("@d2", CmbModel.Text)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.ExecuteReader()
                        ModClasses.con.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try




                Try
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT ID from PhoneList where Model=@d1"
                    cmd.Parameters.AddWithValue("@d1", CmbModel.Text)
                    rdr = cmd.ExecuteReader()
                    If rdr.Read() Then
                        ModelID = rdr.GetValue(0)
                    End If
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                Catch ex As Exception

                End Try
            End If
        Catch ex As Exception

        End Try


    End Sub
    Public Sub GetBaseCurrency()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT RTRIM(CurrencyCode) from Hotel"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.str = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Dim a7a As Boolean
    Private Function GenrateBarcode() As String
        con = New SqlConnection(cs)
        Dim value As String
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 barcode FROM Dish where barcode like '%292%' ORDER BY barcode DESC ", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("barcode")

            Else
                value = "292" & GenerateRandomString(6)
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            'Value is between 0 and 10

        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        End Try
        Return value
    End Function
    Public Function GenerateRandomString(ByRef iLength As Integer) As String
        Dim rdm As New Random()
        Dim allowChrs() As Char = "0123456789".ToCharArray()
        Dim sResult As String = ""

        For i As Integer = 0 To iLength - 1
            sResult += allowChrs(rdm.Next(0, allowChrs.Length))
        Next

        Return sResult
    End Function
    Private Function GenerateID() As String
        con = New SqlConnection(cs)
        Dim value As String = "0000"
        Try
            ' Fetch the latest ID from the database
            con.Open()
            cmd = New SqlCommand("SELECT TOP 1 PID FROM Product ORDER BY PID DESC", con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            If rdr.HasRows Then
                rdr.Read()
                value = rdr.Item("PID")
            End If
            rdr.Close()
            ' Increase the ID by 1
            value += 1
            ' Because incrementing a string with an integer removes 0's
            ' we need to replace them. If necessary.
            If value <= 9 Then 'Value is between 0 and 10
                value = "000" & value
            ElseIf value <= 99 Then 'Value is between 9 and 100
                value = "00" & value
            ElseIf value <= 999 Then 'Value is between 999 and 1000
                value = "0" & value
            End If
        Catch ex As Exception
            ' If an error occurs, check the connection state and close it if necessary.
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            value = "0000"
        End Try
        Return value
    End Function

    Sub auto22()
        Try
            txtID.Text = GenerateID()
            txtProductCode.Text = "P-" + GenerateID()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try

    End Sub
    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click



        Try


            If CmbClint.Text = "" Then

                MsgBox("اكتب اسم العميل اولا", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If

            If cmbPhone.Text = "" Then

                MsgBox("اكتب   رقم العميل اولا", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If
            If CmbRebairType.Text = "" Then

                MsgBox("اختر نوع الصيانة ", MsgBoxStyle.Exclamation, "Error")
                Exit Sub
            End If
            If CmbModel.Text = "" Then

                MsgBox("اختر موديل الجهاز اولا", MsgBoxStyle.Exclamation, "Error")
                Exit Sub
            End If
            If CmbBrand.Text = "" Then

                MsgBox("اختر نوع الجهاز اولا", MsgBoxStyle.Exclamation, "Error")
                Exit Sub
            End If
            If CmbState.Text = "" Then

                MsgBox("اختر حالة الجهاز اولا", MsgBoxStyle.Exclamation, "Error")
                Exit Sub
            End If

            If DataGridView3.Rows.Count = 0 Then

                MsgBox("اختر الاصناف اولا", MsgBoxStyle.Exclamation, "Error")
                Exit Sub
            End If
            InsertCus()
            InsertModel()
            InsertIssuse()
            auto()
            GenrateBarcode()
            GetBaseCurrency()


            Try
                For Each obj7 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow7 As DataGridViewRow = CType(obj7, DataGridViewRow)
                    Dim flag16 As Boolean = Not dataGridViewRow7.IsNewRow
                    If flag16 Then











                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText1 As String = "select barcode from Dish where DishName=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText1)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        a7a = ModClasses.rdr.Read()

                        If Not a7a Then
                            Dim barcode As String = GenrateBarcode()


                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText2 As String = String.Concat(New String() {"insert into Dish(DishName,Category,Rate,Discount,BackColor,barcode,size,col,material,gender,season,classificationtop,factory,Kitchen,limit,Salelimit,Imei,rate2,rate3) VALUES (@d1,@d2,", Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(1).Value)), ",", Val(0), ",@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17)"})
                            ModClasses.cmd = New SqlCommand(cmdText2)
                            ModClasses.cmd.Connection = ModClasses.con
                            ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                            ModClasses.cmd.Parameters.AddWithValue("@d2", "صيانة")
                            ModClasses.cmd.Parameters.AddWithValue("@d3", Color.Black.ToArgb())
                            ModClasses.cmd.Parameters.AddWithValue("@d4", barcode)
                            ModClasses.cmd.Parameters.AddWithValue("@d5", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d6", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d7", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d8", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d9", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d10", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d11", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d12", "Items")
                            ModClasses.cmd.Parameters.AddWithValue("@d13", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d14", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d15", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d16", "0")
                            ModClasses.cmd.Parameters.AddWithValue("@d17", "0")
                            ModClasses.cmd.ExecuteNonQuery()
                            ModClasses.con.Close()

                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb3 As String = "Insert Into Temp_Stock_Store(Dish,Qty,barcode) values (@d1,@d2,@d3)"
                            cmd = New SqlCommand(cb3)
                            cmd.Connection = con
                            cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                            cmd.Parameters.AddWithValue("@d2", Val(0))
                            cmd.Parameters.AddWithValue("@d3", barcode)
                            cmd.ExecuteNonQuery()
                            con.Close()


                            auto22()
                            con = New SqlConnection(cs)
                            con.Open()
                            Dim cb As String = "insert into Product(PID,ProductCode, Productname,Category, Description,Unit,Price,ReorderPoint,barcode) VALUES (" & txtID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,'1',@d7)"
                            cmd = New SqlCommand(cb)
                            cmd.Parameters.AddWithValue("@d1", txtProductCode.Text)
                            cmd.Parameters.AddWithValue("@d2", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                            cmd.Parameters.AddWithValue("@d3", "صيانة")
                            cmd.Parameters.AddWithValue("@d4", "")
                            cmd.Parameters.AddWithValue("@d5", "1")
                            cmd.Parameters.AddWithValue("@d6", Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value)))
                            cmd.Parameters.AddWithValue("@d7", barcode)

                            cmd.Connection = con
                            cmd.ExecuteNonQuery()
                            con.Close()
                        End If







                    End If
                Next

            Catch ex As Exception

            End Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText6 As String = String.Concat(New String() {"insert into RepairInfo(ID, RepairNo, Date, GrandTotal, Operator, CusID, ModelID, IssuseID, Sn, Pin, DeviceState, Risk, RisPer, Notes,SpendTime,RapairState,DiscountAmount,DiscountPer,SubTotal,CurrncyCode,ExchangeRate) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16,@d17,@d18,@d19,@d20,@d21)"})
            ModClasses.cmd = New SqlCommand(cmdText6)
            ModClasses.cmd.Parameters.AddWithValue("@d1", repairID)
            ModClasses.cmd.Parameters.AddWithValue("@d2", repairNo)
            ModClasses.cmd.Parameters.AddWithValue("@d3", DateTime.Now)
            ModClasses.cmd.Parameters.AddWithValue("@d4", Val(txtPrice.Text))

            ModClasses.cmd.Parameters.AddWithValue("@d5", frmLogin.UserID.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d6", CusID)
            ModClasses.cmd.Parameters.AddWithValue("@d7", ModelID)
            ModClasses.cmd.Parameters.AddWithValue("@d8", IssuseID)
            ModClasses.cmd.Parameters.AddWithValue("@d9", CmbImei.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d10", TxtPin.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d11", CmbState.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d12", GetRisk())
            ModClasses.cmd.Parameters.AddWithValue("@d13", txtRiskPer.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d14", TxtNote.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d15", cmbTime.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d16", "Pinding")
            ModClasses.cmd.Parameters.AddWithValue("@d17", Val(TextBox11.Value))
            ModClasses.cmd.Parameters.AddWithValue("@d18", Val(txtTADiscountPer.Value))
            ModClasses.cmd.Parameters.AddWithValue("@d19", Val(txtSubTotal1.Text))
            Dim flag20 As Boolean = Operators.CompareString(Me.lblCurrencyValTA.Text, "", False) <> 0
            If flag20 Then
                ModClasses.cmd.Parameters.AddWithValue("@d20", Me.lblCurrencyValTA.Text)
            Else
                ModClasses.cmd.Parameters.AddWithValue("@d20", Me.str)
            End If
            ModClasses.cmd.Parameters.AddWithValue("@d21", Val(txtExchangeRate.Text))
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText466 As String = String.Concat(New String() {"insert into OpenCase(Name, CaseNo, Status, BkColor,RepairID) Values (@d1,@d2,@d3,@d4,@d5)"})
            ModClasses.cmd = New SqlCommand(cmdText466)
            ModClasses.cmd.Parameters.AddWithValue("@d1", CmbClint.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d2", CmbModel.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d3", "Activate")
            ModClasses.cmd.Parameters.AddWithValue("@d4", "-65536")
            ModClasses.cmd.Parameters.AddWithValue("@d5", repairNo)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()




            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText46 As String = String.Concat(New String() {"insert into TempRepairInfo(Id, RepairID, BillDate, GrandTotal, CaseNum, CustName, Operator, TicketNote) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8)"})
            ModClasses.cmd = New SqlCommand(cmdText46)
            ModClasses.cmd.Parameters.AddWithValue("@d1", repairID)
            ModClasses.cmd.Parameters.AddWithValue("@d2", repairNo)
            ModClasses.cmd.Parameters.AddWithValue("@d3", DateTime.Now)
            ModClasses.cmd.Parameters.AddWithValue("@d4", Val(txtPrice.Text))
            ModClasses.cmd.Parameters.AddWithValue("@d5", CmbModel.Text)

            ModClasses.cmd.Parameters.AddWithValue("@d6", CmbClint.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d7", frmLogin.UserID.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d8", TxtNote.Text)

            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.ExecuteReader()
            ModClasses.con.Close()


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText9 As String = "insert into TempRepairOrdere(Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,RepairID,Category,price ) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            Try
                For Each obj7 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow7 As DataGridViewRow = CType(obj7, DataGridViewRow)
                    Dim flag16 As Boolean = Not dataGridViewRow7.IsNewRow
                    If flag16 Then
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(1).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(2).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(3).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(4).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(5).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(6).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(7).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(8).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(9).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(10).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(11).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(12).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d14", repairNo)
                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(16).Value))
                        If Val(dataGridViewRow7.Cells(15).Value) = 0 Then

                            ModClasses.cmd.Parameters.AddWithValue("@d16", Val(0))
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value)))

                        End If

                        ModClasses.cmd.ExecuteNonQuery()
                        ModClasses.cmd.Parameters.Clear()
                    End If
                Next
            Finally
                Dim enumerator8 As IEnumerator
                If TypeOf enumerator8 Is IDisposable Then
                    TryCast(enumerator8, IDisposable).Dispose()
                End If
            End Try
            ModClasses.con.Close()


            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText99 As String = "insert into RepairOrdere(Dish,Rate,Quantity,Amount,DiscountPer, DiscountAmount, STPer, STAmount, VATPer, VATAmount,SCPer,SCAmount,TotalAmount,RepairID,Category,price ) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12,@d13,@d14,@d15,@d16)"
            ModClasses.cmd = New SqlCommand(cmdText99)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Prepare()
            Try
                For Each obj7 As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow7 As DataGridViewRow = CType(obj7, DataGridViewRow)
                    Dim flag16 As Boolean = Not dataGridViewRow7.IsNewRow
                    If flag16 Then
                        ModClasses.cmd.Parameters.AddWithValue("@d1", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(0).Value))
                        ModClasses.cmd.Parameters.AddWithValue("@d2", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(1).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(2).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d4", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(3).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d5", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(4).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d6", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(5).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d7", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(6).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d8", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(7).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d9", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(8).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d10", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(9).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d11", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(10).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d12", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(11).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d13", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(12).Value)))
                        ModClasses.cmd.Parameters.AddWithValue("@d14", repairNo)
                        ModClasses.cmd.Parameters.AddWithValue("@d15", RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(16).Value))
                        If Val(dataGridViewRow7.Cells(15).Value) = 0 Then

                            ModClasses.cmd.Parameters.AddWithValue("@d16", Val(0))
                        Else
                            ModClasses.cmd.Parameters.AddWithValue("@d16", Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow7.Cells(15).Value)))

                        End If

                        ModClasses.cmd.ExecuteNonQuery()
                        ModClasses.cmd.Parameters.Clear()
                    End If
                Next
            Finally
                Dim enumerator8 As IEnumerator
                If TypeOf enumerator8 Is IDisposable Then
                    TryCast(enumerator8, IDisposable).Dispose()
                End If
            End Try
            ModClasses.con.Close()


            If ChkPrint.Checked = True Then
                Print1()

            End If
            MsgBox("تم الحفظ", MsgBoxStyle.Information, "Done")

            resest()
            'Dim rpt As New working
            'Dim myConnection As SqlConnection
            'Dim MyCommand1 As New SqlCommand()
            'Dim myDA, myDA1, myDA2 As New SqlDataAdapter()
            'Dim myDS As New DataSet 'The DataSet you created.
            'myConnection = New SqlConnection(cs)
            'MyCommand1.Connection = myConnection
            'MyCommand1.CommandText = "SELECT * from Hotel"
            'MyCommand1.CommandType = CommandType.Text

            'myDA1.SelectCommand = MyCommand1
            'myDA1.Fill(myDS, "Table2")
            'rpt.SetDataSource(myDS)


            'rpt.SetParameterValue("name", cmbcustname.Text)
            'rpt.SetParameterValue("phone", cmbPhone.Text)
            'rpt.SetParameterValue("carnum", car.Text)
            'rpt.SetParameterValue("model", model.Text)
            'rpt.SetParameterValue("year", Year.Text)
            'rpt.SetParameterValue("kilo", kilo.Text)

            'frmReport.CrystalReportViewer1.ReportSource = rpt
            'frmReport.ShowDialog()
            'Me.Reset2()
            'Me.Reset()
            'Reset1()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try








    End Sub

    Private Sub CmbClint_TextChanged(sender As Object, e As EventArgs) Handles CmbClint.SelectedIndexChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT ID,RTRIM(ContactNo) from RepairCustomer where CustomerName=@d1"
            cmd.Parameters.AddWithValue("@d1", CmbClint.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                CusID = rdr.GetValue(0)
                cmbPhone.Text = rdr.GetValue(1)
                DeviceData.Enabled = True
            Else
                CusID = ""
                cmbPhone.Text = ""
                DeviceData.Enabled = False
            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbPhone_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPhone.SelectedIndexChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT ID,RTRIM(CustomerName) from RepairCustomer where ContactNo=@d1"
            cmd.Parameters.AddWithValue("@d1", cmbPhone.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                CusID = rdr.GetValue(0)
                CmbClint.Text = rdr.GetValue(1)
                DeviceData.Enabled = True
            Else
                CusID = ""

                DeviceData.Enabled = True
            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub cmbPhone_TextChanged(sender As Object, e As EventArgs) Handles cmbPhone.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT ID,RTRIM(CustomerName) from RepairCustomer where ContactNo=@d1"
            cmd.Parameters.AddWithValue("@d1", cmbPhone.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                CusID = rdr.GetValue(0)
                '    CmbClint.Text = rdr.GetValue(1)
                DeviceData.Enabled = True
            Else
                CusID = ""

                DeviceData.Enabled = True
            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub

    ' Token: 0x06002CB5 RID: 11445 RVA: 0x001E1EB4 File Offset: 0x001E00B4
    Public Sub Print1()
        ' The following expression was wrapped in a checked-statement
        Try


            Dim rptRestaurantPOSFinalBillKOTInvoice As RepairRpt = New RepairRpt()
            Dim sqlCommand As SqlCommand = New SqlCommand()
            Dim sqlCommand2 As SqlCommand = New SqlCommand()
            Dim sqlDataAdapter As SqlDataAdapter = New SqlDataAdapter()
            Dim sqlDataAdapter2 As SqlDataAdapter = New SqlDataAdapter()
            Dim dataSet As DataSet = New DataSet()
            Dim connection As SqlConnection = New SqlConnection(ConnectionString.cs)
            sqlCommand.Connection = connection
            sqlCommand2.Connection = connection
            sqlCommand.CommandText = (If(("SELECT RepairOrdere.OP_ID, RepairInfo.Operator,RepairOrdere.Dish, RepairOrdere.SCPer, RepairOrdere.SCAmount, RepairOrdere.STPer, RepairOrdere.STAmount, RepairOrdere.VATPer, RepairOrdere.VATAmount, RepairOrdere.DiscountPer, RepairOrdere.DiscountAmount, RepairOrdere.Quantity, RepairOrdere.Rate as Amount, RepairOrdere.TotalAmount, RepairInfo.RepairNo, RepairInfo.Date, RepairInfo.GrandTotal, RepairInfo.Operator, RepairCustomer.CustomerName, RepairCustomer.ContactNo, PhoneList.Brand, PhoneList.Model, Issuse.Type, Issuse.Issuse, RepairInfo.Sn, RepairInfo.Pin, RepairInfo.DeviceState, RepairInfo.Risk, RepairInfo.RisPer, RepairInfo.Notes, RepairInfo.SpendTime, RepairInfo.RapairState FROM RepairOrdere INNER JOIN (((RepairInfo INNER JOIN RepairCustomer ON RepairInfo.CusID = RepairCustomer.ID) INNER JOIN PhoneList ON RepairInfo.ModelID = PhoneList.ID) INNER JOIN Issuse ON RepairInfo.IssuseID = Issuse.ID) ON RepairOrdere.RepairID = RepairInfo.RepairNo  where RepairInfo.RepairNo='" & repairNo & "'"), ""))
            sqlCommand2.CommandText = "SELECT * from Hotel"
            sqlCommand.CommandType = CommandType.Text
            sqlCommand2.CommandType = CommandType.Text
            sqlDataAdapter.SelectCommand = sqlCommand
            sqlDataAdapter2.SelectCommand = sqlCommand2
            sqlDataAdapter.Fill(dataSet, "Table2")
            sqlDataAdapter2.Fill(dataSet, "Table1")
            rptRestaurantPOSFinalBillKOTInvoice.SetDataSource(dataSet)





            con.Open()
            Dim SumOfAmount As String
            Dim ct1111 As String = "SELECT  isnull(sum(Amount),0) FROM RepairOrdere where RepairID='" & repairNo & "'"
            cmd = New SqlCommand(ct1111)
            '          cmd.Parameters.AddWithValue("@d1", Me.lblBillNo.Text)

            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                SumOfAmount = rdr.GetValue(0)
            End If

            con.Close()
            con.Open()
            Dim GranTotal As String
            Dim ct111 As String = "SELECT  isnull(GrandTotal,0) FROM RepairInfo where RepairNo='" & repairNo & "'"
            cmd = New SqlCommand(ct111)
            '   cmd.Parameters.AddWithValue("@d1", Me.lblBillNo.Text)

            cmd.Connection = con
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                GranTotal = rdr.GetValue(0)
            End If
            con.Close()

            Dim Discount As String
            Discount = Val(SumOfAmount) - Val(GranTotal)
            GetBaseCurrency()

            rptRestaurantPOSFinalBillKOTInvoice.SetParameterValue("SumOfAmount", Val(SumOfAmount))
            rptRestaurantPOSFinalBillKOTInvoice.SetParameterValue("Discount", Val(Discount))
            rptRestaurantPOSFinalBillKOTInvoice.SetParameterValue("Total", Val(GranTotal))
            rptRestaurantPOSFinalBillKOTInvoice.SetParameterValue("Currncy", Me.str)








            Me.s2 = Conversions.ToString(ConnectionString.PrinterName)
            rptRestaurantPOSFinalBillKOTInvoice.PrintOptions.PrinterName = Me.s2

            For i As Integer = 1 To Val(PrintCount.Value)
                rptRestaurantPOSFinalBillKOTInvoice.PrintToPrinter(1, False, 0, 0)
            Next
            Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
            If flag4 Then
                ModClasses.rdr.Close()
            End If
            Dim flag5 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag5 Then
                ModClasses.con.Close()
            End If
            rptRestaurantPOSFinalBillKOTInvoice.Close()
            rptRestaurantPOSFinalBillKOTInvoice.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    ' Token: 0x06002CCA RID: 11466 RVA: 0x001E3AC0 File Offset: 0x001E1CC0
    Private Sub btnPlus1_Click(sender As Object, e As EventArgs) Handles btnPlus1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows

                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)


                    Me.FillData1()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) + 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)


                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) - 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = True
                    Else
                        Me.btnMinus1.Enabled = False
                    End If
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

    ' Token: 0x06002CCB RID: 11467 RVA: 0x001E3F08 File Offset: 0x001E2108
    Private Sub btnMinus1_Click(sender As Object, e As EventArgs) Handles btnMinus1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.FillData1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = False
                        Exit For
                    End If
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) - 1.0
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) - Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) - Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) - Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) - Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) - Conversion.Val(Me.txtTotalAmt_Food.Text)

                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) + 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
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
    Private Sub btnChangeQty1_Click(sender As Object, e As EventArgs) Handles btnChangeQty1.Click
        Try
            frmChangeQty.lblSet.Text = "Repair"
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                frmChangeQty.txtNotes.Text = Conversions.ToString(dataGridViewRow.Cells(13).Value)

                frmChangeQty.txtQ.Text = Me.txtTADiscountPer.Value
            End If
            frmChangeQty.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    ' Token: 0x06002CCC RID: 11468 RVA: 0x001E4344 File Offset: 0x001E2544
    Private Sub btnCancel1_Click(sender As Object, e As EventArgs) Handles btnCancel1.Click
        Try
            Try
                For Each obj As Object In Me.DataGridView3.SelectedRows
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    Me.DataGridView3.Rows.Remove(dataGridViewRow)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Dim value As Double = Me.GrandTotal_Food2()
            value = Math.Round(value, 2)
            Me.lblBalance1.Text = Conversions.ToString(value)
            Me.txtSubTotal1.Text = Conversions.ToString(value)
            Me.Compute()
            Me.fillCurrencyTA()
            Me.Calc1()
            Me.Clear2()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Public Sub Clear2()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.btnMinus1.Enabled = False
        Me.btnPlus1.Enabled = False
        Me.btnCancel1.Enabled = False

        Me.btnChangeQty1.Enabled = False
        Button12.Enabled = False
        Me.DataGridView3.ClearSelection()
    End Sub


    Public Sub Reset2()
        PrintCount.Enabled = True
        If frmLogin.UserType.Text = "Cashier" Then
            dis.Enabled = False
            disres.Enabled = False
            dismon.Enabled = False
            btn.Visible = True
        ElseIf frmLogin.UserType.Text = "Super Admin" Then
            dis.Enabled = True
            disres.Enabled = True
            dismon.Enabled = True
            btn.Visible = False
        End If
        ChkPrint.Checked = True
        IssuseID = ""
        repairID = ""
        repairNo = ""
        CusID = ""
        ModelID = ""
        btn = Button6
        dis = txtTADiscountPer
        disres = txtTADiscountReason
        dismon = TextBox11
        Button12.Enabled = False

        Me.TextBox6.Visible = False
        Me.TextBox5.Visible = False
        Me.txtSubTotal1.Visible = True
        Me.txtGrandTotal1.Visible = True
        cmbPhone.Text = ""
        CmbClint.Text = ""
        Me.TextBox7.Visible = False
        Me.txtChange1.Visible = True
        Me.flpItemsTA.Enabled = True
        Me.txtCash1.Enabled = True

        Me.txtTADiscountPer.Value = Val(0)
        Me.txtTADiscountReason.Text = ""
        Me.txtSubTotal1.Text = ""
        Me.txtCash1.Text = ""
        Me.txtGrandTotal1.Text = ""
        Me.txtChange1.Text = ""
        Me.DataGridView3.Rows.Clear()

        Me.flpItemsTA.Enabled = True
        Me.btnPlus1.Enabled = False
        Me.btnMinus1.Enabled = False

        Me.btnChangeQty1.Enabled = False
        Me.btnCancel1.Enabled = False
        Me.lblBalance1.Text = "0.00"
        Me.lblSet.Text = ""
        Me.txtNotes.Text = ""

        Me.txtExchangeRate.Text = Conversions.ToString(1)
        Me.lblCurrencyValTA.Visible = False
        Me.lblCurrencyValTA.Text = ""
        Me.flpTA.Visible = False
        Me.flpTA.Enabled = False

        Me.lblMemberID.Text = ""
        Me.DataGridView3.Enabled = True
        Me.txtCash1.[ReadOnly] = False
        Me.TextBox4.Text = ""

        TextBox11.Value = Val(0)
        Label58.Text = 0
        ComboBox1.Focus()
        embid.Text = "0"
        ComboBox1.Text = ""

        CmbClint.SelectedIndex = -1
        cmbPhone.SelectedIndex = -1
        CmbModel.SelectedIndex = -1
        CmbModel.Text = ""
        CmbBrand.SelectedIndex = -1
        CmbRebairType.SelectedIndex = -1
        CmbIssuse.SelectedIndex = -1
        CbRisk.Checked = False
        TxtPin.Text = ""
        CmbImei.SelectedIndex = -1
        CmbState.SelectedIndex = -1
        cmbTime.SelectedIndex = -1
        TxtNote.Text = ""
        IssuseData.Enabled = False
        DeviceData.Enabled = False
        FinalStep.Enabled = False
        CmbModel.Enabled = False
        CmbIssuse.Enabled = False
        CmbImei.Text = "0"
        txtPrice.Text = "0"
        TxtNote.Text = ""
        txtRiskPer.Text = "0"
        DataGridView3.Rows.Clear()
    End Sub

    Private Sub CmbBrand_TextChanged(sender As Object, e As EventArgs) Handles CmbBrand.TextChanged, CmbBrand.SelectedIndexChanged
        Try


            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT distinct RTRIM(Model) from PhoneList where Brand=@d1"
            cmd.Parameters.AddWithValue("@d1", CmbBrand.Text)
            rdr = cmd.ExecuteReader()
            CmbModel.Items.Clear()

            While ModClasses.rdr.Read()
                CmbModel.Items.Add(rdr.GetValue(0).ToString())

            End While
            CmbModel.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbModel.AutoCompleteSource = AutoCompleteSource.ListItems
            CmbModel.Enabled = True
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmbModel_TextChanged(sender As Object, e As EventArgs) Handles CmbModel.TextChanged, CmbModel.SelectedIndexChanged
        Try















            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT ID from PhoneList where Model=@d1 and Brand=@d2"
            cmd.Parameters.AddWithValue("@d1", CmbModel.Text)
            cmd.Parameters.AddWithValue("@d2", CmbBrand.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                ModelID = rdr.GetValue(0)

            Else
                ModelID = ""

            End If
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If


            Try

                If Not CusID = "" Or ModelID = "" Then


                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = con.CreateCommand()
                    cmd.CommandText = "SELECT distinct Sn FROM RepairInfo WHERE(CusID = @d1) AND (ModelID = @d2)"
                    cmd.Parameters.AddWithValue("@d1", CusID)
                    cmd.Parameters.AddWithValue("@d2", ModelID)
                    rdr = cmd.ExecuteReader()
                    CmbImei.Items.Clear()

                    While ModClasses.rdr.Read()
                        CmbImei.Items.Add(rdr.GetValue(0).ToString())

                    End While
                    CmbImei.AutoCompleteMode = AutoCompleteMode.Suggest
                    CmbImei.AutoCompleteSource = AutoCompleteSource.ListItems
                    CmbImei.Enabled = True
                    If (rdr IsNot Nothing) Then
                        rdr.Close()
                    End If
                    If con.State = ConnectionState.Open Then
                        con.Close()
                    End If

                Else
                    Exit Sub
                End If


            Catch ex As Exception

            End Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmbRebairType_TextChanged(sender As Object, e As EventArgs) Handles CmbRebairType.TextChanged, CmbRebairType.SelectedIndexChanged
        Try


            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT distinct Issuse FROM Issuse WHERE(Type=@d1)"
            cmd.Parameters.AddWithValue("@d1", CmbRebairType.Text)
            rdr = cmd.ExecuteReader()
            CmbIssuse.Items.Clear()

            While ModClasses.rdr.Read()
                CmbIssuse.Items.Add(rdr.GetValue(0).ToString())

            End While
            CmbIssuse.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbIssuse.AutoCompleteSource = AutoCompleteSource.ListItems
            CmbIssuse.Enabled = True
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmbIssuse_TextChanged(sender As Object, e As EventArgs) Handles CmbIssuse.TextChanged
        Try

        Catch ex As Exception

        End Try

    End Sub



    Private Sub CmbState_TextChanged(sender As Object, e As EventArgs) Handles CmbState.TextChanged
        Try
            IssuseData.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbTime_TextChanged(sender As Object, e As EventArgs) Handles cmbTime.TextChanged
        Try
            FinalStep.Enabled = True
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ButtonTA1_Click(sender As Object, e As EventArgs)
        Try





            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim Fulltext As String = button.Text
            Dim text1 As String() = Split(Fulltext, vbNewLine)
            Dim text As String = text1(0)


            Try









                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select Qty,barcode from temp_Stock_Store where Dish like N'%" + text + "%'and Qty > 0"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = ModClasses.rdr.Read()
                If flag2 Then
                    TextBox12.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    barcode1 = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    ModClasses.con.Close()
                    TextBox13.Text = Conversion.Val(TextBox12.Text - 1)
                End If
                ModClasses.con.Close()





                Try

                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText222 As String = "select barcode from Dish where DishName like N'%" + text + "%'"
                    ModClasses.cmd = New SqlCommand(cmdText222)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag22 As Boolean = ModClasses.rdr.Read()
                    If flag22 Then
                        barcode1 = rdr.GetValue(0)
                    End If
                    ModClasses.con.Close()

                    ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                    ModClasses.con2.Open()
                    ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                    ModClasses.cmd2.CommandText = "SELECT Price FROM Product where barcode=@d1"
                    ModClasses.cmd2.Parameters.AddWithValue("@d1", barcode1)


                    ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                    Dim flag222 As Boolean = ModClasses.rdr2.Read()
                    If flag222 Then
                        Me.price.Text = rdr2.GetValue(0)
                    Else
                        Me.price.Text = "0"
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

                    ModClasses.con2 = New SqlConnection(ConnectionString.cs)
                    ModClasses.con2.Open()
                    ModClasses.cmd2 = ModClasses.con2.CreateCommand()
                    ModClasses.cmd2.CommandText = "SELECT RTRIM(price) FROM Product where barcode=@d1  group by price"
                    ModClasses.cmd2.Parameters.AddWithValue("@d1", barcode1)

                    ModClasses.rdr2 = ModClasses.cmd2.ExecuteReader()
                    Dim flag222 As Boolean = ModClasses.rdr2.Read()
                    If flag222 Then
                        Me.price.Text = rdr2.GetValue(0)

                    End If


                    Dim flag23 As Boolean = ModClasses.rdr2 IsNot Nothing
                    If flag23 Then
                        ModClasses.rdr2.Close()
                    End If
                    Dim flag33 As Boolean = ModClasses.con2.State = ConnectionState.Open
                    If flag33 Then
                        ModClasses.con2.Close()
                    End If
                End Try

                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT Rate,Category,Discount,isnull(Salelimit,0) FROM Dish WHERE DishName like N'%" + text + "%'"
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag6 As Boolean = ModClasses.rdr.Read()
                If flag6 Then
                    Me.txtRate_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtCategory_Food.Text = ModClasses.rdr.GetString(1)
                    Me.txtDiscountPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                    Salelimit = Conversions.ToString(ModClasses.rdr.GetValue(3))
                End If
                Dim flag7 As Boolean = ModClasses.rdr IsNot Nothing
                If flag7 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag8 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag8 Then
                    ModClasses.con.Close()
                End If
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT VAT,ST,SC FROM Category WHERE CategoryName=@d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtCategory_Food.Text)
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag9 As Boolean = ModClasses.rdr.Read()
                If flag9 Then
                    Me.txtVATPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
                    Me.txtServiceTaxPer_Food.Text = Conversions.ToString(ModClasses.rdr.GetValue(1))
                    Me.txtSCPer.Text = Conversions.ToString(ModClasses.rdr.GetValue(2))
                End If
                Dim flag10 As Boolean = ModClasses.rdr IsNot Nothing
                If flag10 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag11 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag11 Then
                    ModClasses.con.Close()
                End If

                Me.Compute()


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Category_Discount WHERE category=N'" & Me.txtCategory_Food.Text & "' and from_date <= @d1 and to_date >= @d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", DateTimePicker2.Value.Date)

                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag99 As Boolean = ModClasses.rdr.Read()
                If flag99 Then
                    Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

                End If
                Dim flag100 As Boolean = ModClasses.rdr IsNot Nothing
                If flag100 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag110 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag110 Then
                    ModClasses.con.Close()
                End If


                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = ModClasses.con.CreateCommand()
                ModClasses.cmd.CommandText = "SELECT discountper FROM Temp_Item_Discount WHERE Item=N'" & text & "' and from_date <= @d1 and to_date >= @d1"
                ModClasses.cmd.Parameters.AddWithValue("@d1", DateTimePicker2.Value.Date)

                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag999 As Boolean = ModClasses.rdr.Read()
                If flag999 Then
                    Me.txtServiceTaxPer_Food.Text += rdr.GetValue(0)

                End If
                Dim flag1000 As Boolean = ModClasses.rdr IsNot Nothing
                If flag1000 Then
                    ModClasses.rdr.Close()
                End If
                Dim flag1100 As Boolean = ModClasses.con.State = ConnectionState.Open
                If flag1100 Then
                    ModClasses.con.Close()
                End If
                Dim HasImei As Integer
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText22 As String = "select barcode,isnull(Imei,0) from Dish where DishName = '" + text + "'"
                ModClasses.cmd = New SqlCommand(cmdText22)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2222 As Boolean = ModClasses.rdr.Read()
                If flag2222 Then


                    If rdr.GetValue(1) = "1" Then
                        HasImei = 1
                        ' frmSetImei.GetData(rdr.GetValue(0))
                        ' frmSetImei.Label7.Text = text
                        ' frmSetImei.ShowDialog()

                        If ImeiStr = "Null" Then
                            Exit Sub
                        End If
                    ElseIf rdr.GetValue(1) = "0" Then
                        HasImei = 0
                        ImeiStr = ""
                    End If
                End If
                ModClasses.con.Close()
                Dim bolDuplicateWasFound As Boolean = False


                For y As Integer = 0 To DataGridView3.Rows.Count - 1
                    If text = DataGridView3.Rows(y).Cells(0).Value.ToString Then
                        If Not Val(Salelimit) = 0 Then
                            If Val(Salelimit) > Val(newqty) Then
                                MessageBox.Show("ىم تخطى حد البيع المحدد", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                                Exit Sub
                            End If
                        End If


                        bolDuplicateWasFound = True


                        If HasImei = 0 Then



                            DataGridView3.Rows(y).Cells(2).Value = DataGridView3.Rows(y).Cells(2).Value + 1
                            DataGridView3.Rows(y).Cells(3).Value = DataGridView3.Rows(y).Cells(1).Value * DataGridView3.Rows(y).Cells(2).Value

                            newqty = DataGridView3.Rows(y).Cells(2).Value
                            state.Text = "add items"

                            Dim value2 As Double = Me.GrandTotal_Food2()

                            value2 = Math.Round(value2, 2)
                            Me.lblBalance1.Text = Conversions.ToString(value2)
                            Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
                            Calc1()
                            Compute()
                            Me.fillCurrencyTA()
                            Me.Clear()

                            ComboBox1.Text = ""
                            ComboBox1.Focus()

                        ElseIf HasImei = 1 Then


                            state.Text = "add items"




                            Me.DataGridView3.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text) + Val(txtServiceTaxPer_Food.Text), Conversion.Val(Me.price.Text), Me.txtCategory_Food.Text, Val(TextBox13.Text), "", ImeiStr})



                        End If


                        Exit Sub


                    End If

                Next


                state.Text = "add items"




                Me.DataGridView3.Rows.Add(New Object() {text, Conversion.Val(Me.txtRate_Food.Text), 1, Conversion.Val(Me.txtAmt_Food.Text), Conversion.Val(Me.txtDiscountPer_Food.Text), Conversion.Val(Me.txtDiscountAmount_Food.Text), Conversion.Val(0), Conversion.Val(Me.txtServiceTaxAmount_Food.Text), Conversion.Val(Me.txtVATPer_Food.Text), Conversion.Val(Me.txtVATAmt_Food.Text), Conversion.Val(Me.txtSCPer.Text), Conversion.Val(Me.txtSCAmount.Text), Conversion.Val(Me.txtTotalAmt_Food.Text), "", Conversion.Val(Me.txtDiscountPer_Food.Text) + Val(txtServiceTaxPer_Food.Text), Conversion.Val(Me.price.Text), Me.txtCategory_Food.Text, Val(TextBox13.Text), "", ImeiStr})



                Dim value As Double = Me.GrandTotal_Food2()

                value = Math.Round(value, 2)
                Me.lblBalance1.Text = Conversions.ToString(value)
                Me.txtSubTotal1.Text = Conversions.ToString(Conversion.Val(Me.lblBalance1.Text))
                Calc1()
                Compute()
                Me.fillCurrencyTA()
                Me.Clear()


                ComboBox1.Text = ""
                ImeiStr = ""
                ComboBox1.Focus()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try

            ImeiStr = ""

            ComboBox1.Text = ""
            ComboBox1.Focus()




        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Dim ImeiStr, barcode1, Salelimit, newqty As String
    Private UserButtons As List(Of Button)
    Private Sub DataGridView3_MouseClick(sender As Object, e As MouseEventArgs) Handles DataGridView3.MouseClick
        Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
        If flag Then
            Dim flag2 As Boolean = Operators.CompareString(Me.lblSet.Text, "Not Allowed", False) = 0
            If flag2 Then
                Me.btnPlus1.Enabled = False
                Me.btnCancel1.Enabled = False
                Me.btnMinus1.Enabled = False
                Me.btnChangeQty1.Enabled = False
                Me.Button12.Enabled = False

            Else
                Try
                    For Each obj As Object In Me.DataGridView3.SelectedRows
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        Me.btnPlus1.Enabled = True
                        Me.btnCancel1.Enabled = True

                        Me.btnChangeQty1.Enabled = True
                        Me.Button12.Enabled = True
                        Dim flag3 As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                        If flag3 Then
                            Me.btnMinus1.Enabled = True
                        End If
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        End If
    End Sub


    Public Sub Clear()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        'Me.btnMinus.Enabled = False
        'Me.btnPlus.Enabled = False
        'Me.btnCancel.Enabled = False
        'Me.btnChangeRate.Enabled = False
        'Me.btnChangeQty.Enabled = False
        'Me.DataGridView1.ClearSelection()
    End Sub

    Public Sub Compute()
        Try
            Me.num1 = New Decimal(Conversion.Val(Me.txtRate_Food.Text) * Conversion.Val(Me.txtQty_Food.Text))
            Me.num1 = Math.Round(Me.num1, 2)
            Me.txtAmt_Food.Text = Conversions.ToString(Me.num1)
            Me.num2 = New Decimal(Conversion.Val(Me.txtAmt_Food.Text) * Conversion.Val(Me.txtDiscountPer_Food.Text) / 100.0)
            Me.num2 = Math.Round(Me.num2, 2)

            Me.txtDiscountAmount_Food.Text = Conversions.ToString(Me.num2)
            Me.num3 = New Decimal(Conversion.Val(Me.txtAmt_Food.Text) - Conversion.Val(Me.txtDiscountAmount_Food.Text))
            Me.num3 = Math.Round(Me.num3, 2)
            Me.txtSubTotal_Food.Text = Conversions.ToString(Me.num3)

            Me.txtServiceTaxAmount_Food.Text = Conversions.ToString(Me.num4)
            Me.num5 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) * Conversion.Val(Me.txtVATPer_Food.Text) / 100.0)
            Me.num5 = Math.Round(Me.num5, 2)
            Me.txtVATAmt_Food.Text = Conversions.ToString(Me.num5)
            Me.num7 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) * Conversion.Val(Me.txtSCPer.Text) / 100.0)
            Me.num7 = Math.Round(Me.num7, 2)
            Me.txtSCAmount.Text = Conversions.ToString(Me.num7)
            Me.num6 = New Decimal(Conversion.Val(Me.txtSubTotal_Food.Text) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text) + Conversion.Val(Me.txtVATAmt_Food.Text) + Conversion.Val(Me.txtSCAmount.Text))
            Me.num6 = Math.Round(Me.num6, 2)
            Me.txtTotalAmt_Food.Text = Conversions.ToString(Me.num6)


            Label58.Text = 0
            For Each row As DataGridViewRow In DataGridView3.Rows


                Label58.Text = Val(Label58.Text) + Val(row.Cells(2).Value)

            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Public Sub FillData1()
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                Me.txtFoodName.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtRate_Food.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtQty_Food.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.txtAmt_Food.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.txtDiscountPer_Food.Text = dataGridViewRow.Cells(4).Value.ToString()
                Me.txtDiscountAmount_Food.Text = dataGridViewRow.Cells(5).Value.ToString()
                Me.txtServiceTaxPer_Food.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtServiceTaxAmount_Food.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.txtVATPer_Food.Text = dataGridViewRow.Cells(8).Value.ToString()
                Me.txtVATAmt_Food.Text = dataGridViewRow.Cells(9).Value.ToString()
                Me.txtSCPer.Text = dataGridViewRow.Cells(10).Value.ToString()
                Me.txtSCAmount.Text = dataGridViewRow.Cells(11).Value.ToString()
                Me.txtTotalAmt_Food.Text = dataGridViewRow.Cells(12).Value.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Function IntCheck(ByVal input As String) As Boolean
        Try
            Convert.ToInt32(input)
            Return True
        Catch ex As Exception
            Return False
        End Try

        Return 0
    End Function
    Private Sub DataGridView3_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellEndEdit
        Try
            Try
                Dim a7a As DataGridViewRow = Me.DataGridView3.SelectedRows(0)

                If Not a7a.Cells(16).Value = "سايب" Then
                    If Not IntCheck(Val(a7a.Cells(2).Value)) Then
                        MsgBox("لايمكن البيع بقيمة كسرية لهذا الصنف", MsgBoxStyle.Critical, "Error")
                        a7a.Cells(2).Value = OldQty.Text
                        Exit Sub
                    End If
                End If

                For Each obj As Object In Me.DataGridView3.SelectedRows

                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)


                    Me.FillData1()
                    Me.Compute()
                    dataGridViewRow.Cells(0).Value = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(0).Value)
                    dataGridViewRow.Cells(1).Value = Me.txtRate_Food.Text
                    dataGridViewRow.Cells(2).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value))
                    dataGridViewRow.Cells(3).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(2).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value))
                    dataGridViewRow.Cells(4).Value = Conversion.Val(Me.txtDiscountPer_Food.Text)
                    dataGridViewRow.Cells(5).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(Me.txtDiscountAmount_Food.Text)
                    dataGridViewRow.Cells(6).Value = Conversion.Val(0)
                    dataGridViewRow.Cells(7).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(Me.txtServiceTaxAmount_Food.Text)
                    dataGridViewRow.Cells(8).Value = Conversion.Val(Me.txtVATPer_Food.Text)
                    dataGridViewRow.Cells(9).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(Me.txtVATAmt_Food.Text)
                    dataGridViewRow.Cells(10).Value = Conversion.Val(Me.txtSCPer.Text)
                    dataGridViewRow.Cells(11).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) + Conversion.Val(Me.txtSCAmount.Text)

                    dataGridViewRow.Cells(12).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) + Conversion.Val(Me.txtTotalAmt_Food.Text)


                    dataGridViewRow.Cells(17).Value = Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(17).Value)) - 1

                    Me.GetDiscount(Conversions.ToString(dataGridViewRow.Cells(0).Value))
                    dataGridViewRow.Cells(14).Value = Me.m
                    Dim value As Double = Me.GrandTotal_Food2()
                    value = Math.Round(value, 2)
                    Me.lblBalance1.Text = Conversions.ToString(value)
                    Me.txtSubTotal1.Text = Conversions.ToString(value)
                    Me.Calc1()
                    Me.fillCurrencyTA()
                    Me.Clear1()
                    Dim flag As Boolean = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells(2).Value, 1, False)
                    If flag Then
                        Me.btnMinus1.Enabled = True
                    Else
                        Me.btnMinus1.Enabled = False
                    End If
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
    ' Token: 0x06002C78 RID: 11384 RVA: 0x001D83E8 File Offset: 0x001D65E8
    Public Sub Clear1()
        Me.txtFoodName.Text = ""
        Me.txtRate_Food.Text = ""
        Me.txtQty_Food.Text = Conversions.ToString(1)
        Me.txtAmt_Food.Text = ""
        Me.txtServiceTaxAmount_Food.Text = ""
        Me.txtServiceTaxPer_Food.Text = ""
        Me.txtDiscountAmount_Food.Text = ""
        Me.txtDiscountPer_Food.Text = ""
        Me.txtVATAmt_Food.Text = ""
        Me.txtVATPer_Food.Text = ""
        Me.txtTotalAmt_Food.Text = ""
        Me.txtSCAmount.Text = ""
        Me.txtSCPer.Text = ""
        Me.txtTempDiscountPer.Text = ""
    End Sub


    Public Sub GetDiscount(st As String)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Discount FROM Dish WHERE DishName=@d1"
            ModClasses.cmd.Parameters.AddWithValue("@d1", st)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.m = Conversions.ToDecimal(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    ' Token: 0x04000F6E RID: 3950
    Private Const VerticalStep As Integer = 40

    ' Token: 0x04000F6F RID: 3951
    Private Filename As String



    ' Token: 0x04000F71 RID: 3953
    Private sign_Indicator As Integer

    ' Token: 0x04000F72 RID: 3954
    Private variable1 As Double

    ' Token: 0x04000F73 RID: 3955
    Private variable2 As Double

    ' Token: 0x04000F74 RID: 3956
    Private fl As Boolean

    ' Token: 0x04000F75 RID: 3957
    Private s As String

    ' Token: 0x04000F76 RID: 3958
    Private x As String

    ' Token: 0x04000F77 RID: 3959
    Private num1 As Decimal

    ' Token: 0x04000F78 RID: 3960
    Private num2 As Decimal

    ' Token: 0x04000F79 RID: 3961
    Private num3 As Decimal

    ' Token: 0x04000F7A RID: 3962
    Private num4 As Decimal

    ' Token: 0x04000F7B RID: 3963
    Private num5 As Decimal

    ' Token: 0x04000F7C RID: 3964
    Private num6 As Decimal

    ' Token: 0x04000F7D RID: 3965
    Private num7 As Decimal

    ' Token: 0x04000F7E RID: 3966
    Private s1 As String

    ' Token: 0x04000F7F RID: 3967
    Private s2 As String

    ' Token: 0x04000F80 RID: 3968
    Private s3 As String

    ' Token: 0x04000F81 RID: 3969
    Private s4 As String

    ' Token: 0x04000F82 RID: 3970
    Private str1 As String

    ' Token: 0x04000F83 RID: 3971
    Private str2 As Integer

    ' Token: 0x04000F84 RID: 3972
    Private str As String

    ' Token: 0x04000F85 RID: 3973
    Private m As Decimal

    ' Token: 0x04000F86 RID: 3974
    Private i1 As Integer

    ' Token: 0x04000F87 RID: 3975
    Private i2 As Integer

    ' Token: 0x04000F88 RID: 3976
    Private a As Decimal

    ' Token: 0x04000F89 RID: 3977
    Private CurrentTextBox As TextBox
    Public Function GrandTotal_Food2() As Double
        Dim num As Double = 0.0
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Try
                    For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                        Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                        num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow.Cells(12).Value))
                    Next
                Finally
                    Dim enumerator As IEnumerator
                    If TypeOf enumerator Is IDisposable Then
                        TryCast(enumerator, IDisposable).Dispose()
                    End If
                End Try
            End If
        Catch ex As Exception
            Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, Nothing)
        End Try
        Return num
    End Function
    Public Sub GetExchangeRate(st As String)
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT Rate from Currency where CurrencyCode=@d1"
            ModClasses.cmd.Parameters.AddWithValue("@d1", st)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.txtExchangeRate.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
            End If
            Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
            If flag2 Then
                ModClasses.rdr.Close()
            End If
            Dim flag3 As Boolean = ModClasses.con.State = ConnectionState.Open
            If flag3 Then
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub



    Private Sub btnCurrencyTA_Click(sender As Object, e As EventArgs)
        Try

            Me.lblCurrencyValTA.Text = ""
            Me.DataGridView3.Enabled = False
            Me.flpItemsTA.Enabled = False
            Dim button As Guna.UI2.WinForms.Guna2GradientButton = CType(sender, Guna.UI2.WinForms.Guna2GradientButton)
            Dim text As String = button.Text.Trim()
            Dim array As String() = text.Split(New Char() {" "c})
            Me.txtCash1.Text = ""
            Me.lblBalance1.Text = Conversions.ToString(text(0))
            Me.txtSubTotal1.Text = Conversions.ToString(text(0))
            Me.GetExchangeRate(array(1))
            Me.txtParcelCharges.Text = Conversions.ToString(Math.Round(Conversion.Val(Me.txtParcelCharges.Text) / Conversion.Val(Me.txtExchangeRate.Text), 2))
            Try
                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)
                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    dataGridViewRow.Cells(1).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(1).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(3).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(7).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(9).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(11).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(12).Value)) / Conversion.Val(Me.txtExchangeRate.Text), 2)
                Next
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.txtSubTotal1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.lblCurrencyValTA.Visible = True
            Me.lblCurrencyValTA.Text = array(1).Trim()
            Me.flpTA.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub CbRisk_CheckedChanged(sender As Object, e As EventArgs) Handles CbRisk.CheckedChanged
        Try
            GetRisk()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub txtTADiscountPer_TextChanged(sender As Object, e As EventArgs)
        Try
            state.Text = "total"
            Try
                If Not Val(txtTADiscountPer.Value) = 0 Then
                    TextBox11.Value = Val(txtTADiscountPer.Value) * Val(txtSubTotal1.Text) / 100
                End If
            Catch ex As Exception

            End Try

            Me.Calc1()
            Me.fillCurrencyTA()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs)
        Try
            If Not Val(TextBox11.Value) = 0 Then
                txtTADiscountPer.Value = Val(TextBox11.Value) / Val(txtSubTotal1.Text) * 100
            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        btn = Button6
        dis = txtTADiscountPer
        disres = txtTADiscountReason
        dismon = TextBox11
        frmadminloin.reset()
        frmadminloin.ShowDialog()
        If frmadminloin.UserType.Text = "Admin" Then
            dis.Enabled = True
            disres.Enabled = True
            dismon.Enabled = True

        ElseIf frmadminloin.UserType.Text = "Super Admin" Then
            dis.Enabled = True
            disres.Enabled = True
            dismon.Enabled = True
        End If
    End Sub
    Public btn As New Guna.UI2.WinForms.Guna2GradientButton
    Public dis As New NumericUpDown
    Public disres As New TextBox

    Public dismon As New NumericUpDown
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Try

            ModClasses.con = New SqlConnection(ConnectionString.cs1)
            ModClasses.con.Open()
            Dim cmdText As String = "select DiscountPer,Used from Promocode where   promo=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtpromo.Text)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then


                If rdr.GetValue(1) = "Yes" Then
                    MsgBox("هذا البروموكود مستخدم من قبل", MsgBoxStyle.Critical, "Error")
                ElseIf rdr.GetValue(1) = "No" Then
                    txtTADiscountPer.Value = Val(rdr.GetValue(0))
                End If


                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If

            Else
                MsgBox("هذا البروموكود خاطئ", MsgBoxStyle.Critical, "Error")

                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            End If


        Catch ex As Exception
            MsgBox("انت غير متصل بالسيرفر الرئيسي", MsgBoxStyle.Critical, "Error")
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Sub

    Private Sub txtCash1_TextChanged(sender As Object, e As EventArgs) Handles txtCash1.TextChanged
        Me.Calc1()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click


        If frmLogin.UserType.Text = "Cashier" Then
            frmadminloin.reset()
            frmadminloin.ShowDialog()
            If frmadminloin.UserType.Text = "Admin" Or frmadminloin.UserType.Text = "Super Admin" Then
                discount_item.resest()
                Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
                discount_item.name1.Text = dataGridViewRow.Cells(0).Value.ToString()
                discount_item.price.Text = dataGridViewRow.Cells(1).Value.ToString()
                discount_item.qty.Text = dataGridViewRow.Cells(2).Value.ToString()

                discount_item.ShowDialog()
                Me.Compute()
                Me.Calc1()

            End If


        ElseIf frmLogin.UserType.Text = "Admin" Or frmLogin.UserType.Text = "Super Admin" Then

            discount_item.resest()
            Dim dataGridViewRow As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
            discount_item.name1.Text = dataGridViewRow.Cells(0).Value.ToString()
            discount_item.price.Text = dataGridViewRow.Cells(1).Value.ToString()
            discount_item.qty.Text = dataGridViewRow.Cells(2).Value.ToString()

            discount_item.ShowDialog()
            Me.Compute()
            Me.Calc1()

        End If



    End Sub

    Private Sub DataGridView3_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellClick
        Try
            Dim a7a As DataGridViewRow = Me.DataGridView3.SelectedRows(0)
            OldQty.Text = a7a.Cells(2).Value
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnNewBill2_Click(sender As Object, e As EventArgs) Handles btnNewBill2.Click
        resest()
        Reset()
        Reset2()

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)


            Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)



            dataGridViewRow.Cells(4).Value = 0
            dataGridViewRow.Cells(5).Value = 0
            dataGridViewRow.Cells(18).Value = 0

        Next
        txtTADiscountPer.Value = Val(0)
        TextBox11.Value = Val(0)
        Calc1()
        Compute()
    End Sub

    Private Sub flpItemsTA_Paint(sender As Object, e As PaintEventArgs) Handles flpItemsTA.Paint

    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles txtTADiscountPer.ValueChanged
        Try
            state.Text = "total"
            Try
                If Not Val(txtTADiscountPer.Value) = 0 Then
                    TextBox11.Value = Val(txtTADiscountPer.Value) * Val(txtSubTotal1.Text) / 100
                End If
            Catch ex As Exception

            End Try

            Me.Calc1()
            Me.fillCurrencyTA()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub NumericUpDown3_ValueChanged(sender As Object, e As EventArgs) Handles TextBox11.ValueChanged
        Try
            If Not Val(TextBox11.Value) = 0 Then
                txtTADiscountPer.Value = Val(TextBox11.Value) / Val(txtSubTotal1.Text) * 100
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub CmbClint_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbClint.SelectedIndexChanged

    End Sub

    Private Sub CmbBrand_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbBrand.SelectedIndexChanged

    End Sub

    Private Sub CmbIssuse_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbIssuse.SelectedIndexChanged

    End Sub

    Private Sub ChkPrint_CheckedChanged(sender As Object)


    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Label15_Click(sender As Object, e As EventArgs) Handles Label15.Click

    End Sub

    Private Sub Label14_Click(sender As Object, e As EventArgs) Handles Label14.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub Label55_Click(sender As Object, e As EventArgs) Handles Label55.Click

    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click

    End Sub

    Private Sub MetroSetLabel4_Click(sender As Object, e As EventArgs) Handles MetroSetLabel4.Click

    End Sub

    Private Sub Label37_Click(sender As Object, e As EventArgs) Handles Label37.Click

    End Sub

    Private Sub Label75_Click(sender As Object, e As EventArgs) Handles Label75.Click

    End Sub

    Private Sub MetroSetCheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPrint.CheckedChanged
        Try
            If ChkPrint.Checked = True Then
                PrintCount.Enabled = True
            Else
                PrintCount.Enabled = False

            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub fillCurrencyTA()
        Try
            Dim flag As Boolean = Me.DataGridView3.Rows.Count > 0
            If flag Then
                Me.flpTA.Visible = True
                Me.lblCurrencyValTA.Visible = False
                Me.lblCurrencyValTA.Text = ""
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT Distinct Rate, RTRIM(CurrencyCode) from Currency order by 1"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Me.flpTA.Controls.Clear()
                While ModClasses.rdr.Read()
                    Dim button As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()
                    button.Text = Conversions.ToString(Operators.ConcatenateObject(Conversions.ToString(Math.Round(Conversion.Val(Me.txtSubTotal1.Text) / Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(0))), 2)) + " ", ModClasses.rdr.GetValue(1)))
                    Dim magenta As Color = Color.Black
                    button.FillColor2 = magenta
                    button.FillColor = magenta
                    button.Width = 100
                    button.Height = 30

                    button.Animated = True
                    button.BorderRadius = 10
                    button.BorderThickness = 1
                    button.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                    Me.flpTA.Controls.Add(button)
                    AddHandler button.Click, AddressOf Me.btnCurrencyTA_Click
                End While
                ModClasses.con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    Public Sub Calc1()
        Try
            Try
                For Each obj As Object In CType(Me.DataGridView3.Rows, IEnumerable)


                    Dim dataGridViewRow As DataGridViewRow = CType(obj, DataGridViewRow)
                    If state.Text = "total" Then
                        If Not Val(dataGridViewRow.Cells(18).Value) = 0 Then
                            dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Value) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)) + Val(dataGridViewRow.Cells(18).Value), 2)


                            dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)
                        Else

                            dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Value) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)


                            dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)

                        End If
                    ElseIf state.Text = "add items" Then

                        dataGridViewRow.Cells(4).Value = Math.Round(Conversion.Val(Me.txtTADiscountPer.Value) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(14).Value)), 2)


                        dataGridViewRow.Cells(5).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(4).Value)) / 100.0, 2)

                    End If
                    dataGridViewRow.Cells(7).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(6).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(9).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(8).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(11).Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(10).Value)) / 100.0, 2)
                    dataGridViewRow.Cells(12).Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(3).Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(5).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(7).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(9).Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells(11).Value)), 2)
                Next
                state.Text = ""
            Finally
                Dim enumerator As IEnumerator
                If TypeOf enumerator Is IDisposable Then
                    TryCast(enumerator, IDisposable).Dispose()
                End If
            End Try
            Me.lblBalance1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            Me.txtSubTotal1.Text = Conversions.ToString(Me.GrandTotal_Food2())
            'Dim aaa As Double = Math.Round(Conversion.Val(Me.lblBalance1.Text) * Conversion.Val(Me.txtTADiscountPer.Value) / 100.0, 2)
            Dim value As Double = (Conversion.Val(Me.txtParcelCharges.Text) + Conversion.Val(Me.txtSubTotal1.Text))
            'value = Math.Round(value, 2) - aaa
            Me.txtGrandTotal1.Text = Conversions.ToString(value)
            Dim num As Double = Conversion.Val(Me.txtCash1.Text) - Conversion.Val(Me.txtGrandTotal1.Text)
            num = Math.Round(num, 2)
            Dim flag As Boolean = num < 0.0
            If flag Then
                Me.txtChange1.Text = ""
            Else
                Me.txtChange1.Text = Conversions.ToString(num)
            End If
            txtPrice.Value = txtGrandTotal1.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.TextChanged, ComboBox1.SelectedIndexChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "SELECT  Dish.barcode,Dish.DishName, Dish.BackColor,Dish.Category, Temp_Stock_Store.Qty,Dish.Rate FROM (Dish INNER JOIN Temp_Stock_Store ON Dish.DishName = Temp_Stock_Store.Dish) INNER JOIN Category ON Dish.Category = Category.CategoryName where DishName like N'%" + Me.ComboBox1.Text + "%'  and CategoryName =N'صيانة' ORDER BY 1"
            '  Dim cmdText As String = "SELECT Dish.barcode, Dish.DishName, Dish.BackColor, Dish.Category, Temp_Stock_Store.Qty FROM Temp_Stock_Store INNER JOIN Dish ON Temp_Stock_Store.barcode = Dish.barcode where Dish.barcode= '" + Me.ComboBox1.Text + "' and Temp_Stock_Store.Qty > 0 ORDER BY 1"



            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.flpItemsTA.Controls.Clear()
            While ModClasses.rdr.Read()
                Dim button100 As Guna.UI2.WinForms.Guna2GradientButton = New Guna.UI2.WinForms.Guna2GradientButton()

                button100.Text = Conversions.ToString(ModClasses.rdr.GetValue(1)) & vbNewLine & Conversions.ToString(ModClasses.rdr.GetValue(5)) & " L.E"
                Dim backColor As Color = Color.FromArgb(CInt(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ModClasses.rdr.GetValue(2))))))
                button100.FillColor2 = backColor
                button100.FillColor = backColor
                button100.Width = 130
                button100.Height = 60
                button100.Animated = True
                button100.BorderRadius = 10
                button100.BorderThickness = 1
                button100.Font = New Font("Microsoft Sans Serif", 9.0F, FontStyle.Regular, GraphicsUnit.Point, 0)
                button100.ForeColor = Color.White
                Me.flpItemsTA.Controls.Add(button100)
                AddHandler button100.Click, AddressOf Me.ButtonTA1_Click

            End While

            ModClasses.con.Close()


        Catch ex As Exception

        End Try

    End Sub
End Class