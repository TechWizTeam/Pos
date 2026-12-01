Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Linq
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports MetroSet_UI.Forms
Public Class frmAttend
    Dim cellid As String
    Dim EmpId As String
    Dim a7a As Boolean

    Private Sub cmbemname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbemname.SelectedIndexChanged

        Try

            con = New SqlConnection(cs)
            con.Open()
            cmd = con.CreateCommand()
            cmd.CommandText = "SELECT RTRIM(EmpId) from EmployeeRegistration where EmployeeName=@d1"
            cmd.Parameters.AddWithValue("@d1", cmbemname.Text)
            rdr = cmd.ExecuteReader()
            If rdr.Read() Then
                EmpId = rdr.GetValue(0)

            End If
            attendcheck.Visible = True
            attendcheck.Checked = True
            If (rdr IsNot Nothing) Then
                rdr.Close()
            End If
            If con.State = ConnectionState.Open Then
                con.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub



    Sub Filldata()
        Try

            Dim CN As New SqlConnection(cs)
            CN.Open()
            adp = New SqlDataAdapter()
            adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(EmployeeName) FROM EmployeeRegistration", CN)
            ds = New DataSet("ds")
            adp.Fill(ds)
            dtable = ds.Tables(0)
            cmbemname.Items.Clear()
            CmbEmb.Items.Clear()

            For Each drow As DataRow In dtable.Rows
                cmbemname.Items.Add(drow(0).ToString())
                CmbEmb.Items.Add(drow(0).ToString())


            Next

            cmbemname.AutoCompleteMode = AutoCompleteMode.Suggest
            CmbEmb.AutoCompleteMode = AutoCompleteMode.Suggest
            cmbemname.AutoCompleteSource = AutoCompleteSource.ListItems
            CmbEmb.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    Sub Reset()
        cmbemname.Text = ""
        EmpId = ""
        Filldata()
        Getdata()
        btnDelete.Enabled = False
        CheckOut.Visible = False
        CheckOut.Checked = False
        dgw.Visible = True
        Dgw2.Visible = False
        attendcheck.Visible = False
        attendcheck.Checked = False
        btnSave.Enabled = True
        CmbEmb.Text = ""
    End Sub
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Reload()

    End Sub

    Private Sub Reload()
        Reset()
        Getdata()
        Filldata()
    End Sub

    Private Sub cmbemname_TextChanged(sender As Object, e As EventArgs) Handles cmbemname.TextChanged
        Try

            '    Dim CN As New SqlConnection(cs)
            '    CN.Open()
            '    adp = New SqlDataAdapter()
            '    adp.SelectCommand = New SqlCommand("SELECT distinct RTRIM(EmployeeName) FROM EmployeeRegistration where EmployeeName like N'%" & cmbemname.Text & "%'", CN)
            '    ds = New DataSet("ds")
            '    adp.Fill(ds)
            '    dtable = ds.Tables(0)
            '    cmbemname.Items.Clear()


            '    For Each drow As DataRow In dtable.Rows
            '        cmbemname.Items.Add(drow(0).ToString())


            '    Next

            '    cmbemname.AutoCompleteMode = AutoCompleteMode.Suggest
            '    cmbemname.AutoCompleteSource = AutoCompleteSource.ListItems
        Catch ex As Exception
            '  MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Public Sub Getdata()


        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  EmpId, EmployeeName, InDateTime , id FROM attend where date='" & DateAndTime.Now.Date & "' and Attend='Yes' and Active ='Yes'", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            'MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Function CheckAttend()
        Dim value As String
        If attendcheck.Checked = True Then
            value = "Yes"
        ElseIf attendcheck.Checked = False Then
            value = "No"
        End If
        Return value
    End Function
    Function CheckOutFunc()
        Dim value As String
        If CheckOut.Checked = True Then
            value = "Yes"
        ElseIf CheckOut.Checked = False Then
            value = "No"
        End If
        Return value
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If cmbemname.Text = "" Then
                MsgBox("برجاء اختيار اسم الموظف", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText1 As String = "select id from attend where EmployeeName=@d1 and date = @d2"
            ModClasses.cmd = New SqlCommand(cmdText1)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", cmbemname.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d2", dtpDateFrom.Value.Date)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            a7a = ModClasses.rdr.Read()
            If a7a Then
                If CheckOutFunc() = "Yes" Then
                    CheckoutSub()
                ElseIf CheckOutFunc() = "No" Then
                    MessageBox.Show("تم تسجيل الحضور بالفعل", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Exit Sub


                End If
            Else
                If CheckAttend() = "Yes" Then

                    Checkin()


                Else
                    NotCome()

                End If

            End If
            Reload()


        Catch ex As Exception

        End Try
    End Sub


    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        ModFunc.ExportExcel(Me.dgw)
    End Sub
    Sub Checkin()
        Try

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText2 As String = String.Concat(New String() {"insert into attend (EmpId, EmployeeName, date, InDateTime,Attend,Active) VALUES(@d1,@d2,@d3,@d4,@d5,@d6)"})
            ModClasses.cmd = New SqlCommand(cmdText2)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Val(EmpId))
            ModClasses.cmd.Parameters.AddWithValue("@d2", cmbemname.Text)
            ModClasses.cmd.Parameters.AddWithValue("@d3", DateAndTime.Now.Date)
            ModClasses.cmd.Parameters.AddWithValue("@d4", DateAndTime.Now)
            ModClasses.cmd.Parameters.AddWithValue("@d5", CheckAttend)
            ModClasses.cmd.Parameters.AddWithValue("@d6", "Yes")


            ModClasses.cmd.ExecuteReader()

            MessageBox.Show("تم التسجيل", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ModClasses.con.Close()
            Me.Getdata()

        Catch ex As Exception

        End Try
    End Sub



    Sub NotCome()

        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText2 As String = String.Concat(New String() {"insert into attend (EmpId, EmployeeName, date, InDateTime,Attend,Active,OutDateTime) VALUES(@d1,@d2,@d3,@d4,@d5,@d6,@d7)"})
        ModClasses.cmd = New SqlCommand(cmdText2)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.Parameters.AddWithValue("@d1", Val(EmpId))
        ModClasses.cmd.Parameters.AddWithValue("@d2", cmbemname.Text)
        ModClasses.cmd.Parameters.AddWithValue("@d3", DateAndTime.Now.Date)
        ModClasses.cmd.Parameters.AddWithValue("@d4", DateAndTime.Now)
        ModClasses.cmd.Parameters.AddWithValue("@d5", CheckAttend)
        ModClasses.cmd.Parameters.AddWithValue("@d6", "No")
        ModClasses.cmd.Parameters.AddWithValue("@d7", DateAndTime.Now)


        ModClasses.cmd.ExecuteReader()

        MessageBox.Show("تم التسجيل", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ModClasses.con.Close()
        Me.Getdata()

    End Sub


    Sub CheckoutSub()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim cb222 As String = "Update attend set OutDateTime=@d1,Active=@d2 where id=@d3 "
            cmd = New SqlCommand(cb222)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", DateAndTime.Now)
            cmd.Parameters.AddWithValue("@d2", "No")
            cmd.Parameters.AddWithValue("@d3", Val(cellid))

            cmd.ExecuteReader()
            con.Close()
            MessageBox.Show("تم الحفظ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception

        End Try
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles CmbEmb.SelectedIndexChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  EmpId, EmployeeName, InDateTime, id FROM attend where (EmployeeName like N'%" + CmbEmb.Text + "%') and Attend ='Yes' and Active='Yes'", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dgw2.Visible = False
            dgw.Visible = True
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            'MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Private Sub deletrecord()
        Try

            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText9 As String = "delete from attend where id=@d1"
            ModClasses.cmd = New SqlCommand(cmdText9)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", cellid)
            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
            Dim flag17 As Boolean = num > 0
            If flag17 Then
                MessageBox.Show("تم المسح", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SearchByNeameAndData()
    End Sub

    Private Sub SearchByNeameAndData()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT  EmpId, EmployeeName, InDateTime, OutDateTime,Attend, id FROM attend where (((  (EmployeeName like N'%" + CmbEmb.Text + "%')) and ( (date >= '" & dtpDateFrom.Value.Date & "' ) and (date <= '" & dtpDateTo.Value.Date.AddDays(1) & "') ) ) )", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Visible = False
            Dgw2.Visible = True
            attendcheck.Visible = False
            CheckOut.Visible = False
            Me.Dgw2.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.Dgw2.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            'MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                cellid = dataGridViewRow.Cells(3).Value.ToString()
                CheckOut.Visible = True

                btnDelete.Enabled = True
                attendcheck.Visible = True
                attendcheck.Enabled = False
                CheckOut.Checked = True
                attendcheck.Checked = True
            Else
                btnDelete.Enabled = False
                cellid = ""
                CheckOut.Visible = False
                CheckOut.Checked = False
                attendcheck.Visible = False
                attendcheck.Checked = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub
    Private Sub dgw2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Dgw2.CellClick
        Try
            Dim flag As Boolean = Me.Dgw2.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.Dgw2.SelectedRows(0)
                cellid = dataGridViewRow.Cells(5).Value.ToString()

                btnDelete.Enabled = True
                attendcheck.Visible = False
                CheckOut.Visible = False
                CheckOut.Checked = False

                btnSave.Enabled = False

            Else
                btnDelete.Enabled = False
                cellid = ""
                btnSave.Enabled = False
                attendcheck.Visible = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub dgw_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frmEmployeeRegistration.Reset()
        frmEmployeeRegistration.ShowDialog()
        Reload()


    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                deletrecord()
                Reload()

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Dgw2_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles Dgw2.CellContentClick

    End Sub

    Private Sub GroupBox3_Enter(sender As Object, e As EventArgs) Handles GroupBox3.Enter

    End Sub

    Private Sub GroupBox4_Enter(sender As Object, e As EventArgs) Handles GroupBox4.Enter

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class
