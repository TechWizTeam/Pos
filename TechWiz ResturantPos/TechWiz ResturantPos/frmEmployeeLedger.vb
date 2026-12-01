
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
Public Class frmEmployeeLedger
    Public Sub Reset()
        Me.dtpDateFrom.Value = DateAndTime.Today
        Me.dtpDateTo.Value = DateAndTime.Today
        Me.DateTimePicker1.Value = DateAndTime.Today
        Me.DateTimePicker2.Value = DateAndTime.Today
        Me.txtEmployeeID.Text = ""
        Me.txtEmployeeName.Text = ""
    End Sub

    ' Token: 0x06001266 RID: 4710 RVA: 0x00102774 File Offset: 0x00100974
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x06001267 RID: 4711 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click_1(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x06001268 RID: 4712 RVA: 0x00102780 File Offset: 0x00100980
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select EmployeeID from EmployeeLedger where EmployeeID=@d1 and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("Select Date, LedgerNo, Label, Credit, Debit from EmployeeLedger where Date >=@d1 and Date < @d2 and EmployeeID=@d3 order by Date,LedgerNo", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(Me.txtEmployeeID.Text))
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeLedger = New rptEmployeeLedger()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p3", Me.txtEmployeeID.Text)
                    rptEmployeeLedger.SetParameterValue("p4", Me.txtEmployeeName.Text)
                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001269 RID: 4713 RVA: 0x00102B5C File Offset: 0x00100D5C
    Private Sub btnNavigation_Click(sender As Object, e As EventArgs) Handles btnNavigation.Click

        frmEmployeesRecord.Reset()
        frmEmployeesRecord.lblSet.Text = "RPT"
        frmEmployeesRecord.ShowDialog()
    End Sub

    ' Token: 0x0600126A RID: 4714 RVA: 0x00102B7F File Offset: 0x00100D7F
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer2.Enabled = False
    End Sub

    ' Token: 0x0600126B RID: 4715 RVA: 0x00102B9C File Offset: 0x00100D9C
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select EmployeeID from EmployeeLedger where Date >=@d2 and Date < @d3"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
            ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = Not ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                Me.Cursor = Cursors.WaitCursor
                Me.Timer2.Enabled = True
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                ModClasses.cmd = New SqlCommand("Select Date, LedgerNo, Label, Credit, Debit,EmployeeName As Name from EmployeeLedger,EmployeeRegistration where EmployeeLedger.EmployeeID=EmployeeRegistration.EmpId and Date >=@d1 and Date < @d2 order by Date,LedgerNo", ModClasses.con)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                ModClasses.dtable = New DataTable()
                ModClasses.adp.Fill(ModClasses.dtable)
                ModClasses.con.Close()
                ModClasses.ds = New DataSet()
                ModClasses.ds.Tables.Add(ModClasses.dtable)
                ModClasses.ds.WriteXmlSchema("EmployeeLedger1.xml")
                Dim rptEmployeeLedger As rptEmployeeLedger1 = New rptEmployeeLedger1()
                rptEmployeeLedger.SetDataSource(ModClasses.ds)
                rptEmployeeLedger.SetParameterValue("p1", Me.DateTimePicker2.Value.[Date])
                rptEmployeeLedger.SetParameterValue("p2", Me.DateTimePicker1.Value.[Date])
                frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                frmReport.ShowDialog()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600126C RID: 4716 RVA: 0x00102EB4 File Offset: 0x001010B4
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            Me.Cursor = Cursors.WaitCursor
            Me.Timer2.Enabled = True
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT EmployeeRegistration.EmpId,EmployeeName,ContactNo,IsNull(sum(Credit)-sum(Debit),0) as Balance FROM EmployeeRegistration Inner join EmployeeLedger on EmployeeRegistration.EmpId=EmployeeLedger.EmployeeID group by EmployeeRegistration.EmpId,EmployeeName,ContactNo having (sum(Credit)-sum(Debit))> 0 order by EmployeeName", ModClasses.con)
            ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
            ModClasses.dtable = New DataTable()
            ModClasses.adp.Fill(ModClasses.dtable)
            ModClasses.con.Close()
            ModClasses.ds = New DataSet()
            ModClasses.ds.Tables.Add(ModClasses.dtable)
            ModClasses.ds.WriteXmlSchema("EmployeeBalance.xml")
            Dim rptEmployeeBalance As rptEmployeeBalance = New rptEmployeeBalance()
            rptEmployeeBalance.SetDataSource(ModClasses.ds)
            frmReport.CrystalReportViewer1.ReportSource = rptEmployeeBalance
            frmReport.ShowDialog()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub


    ' Token: 0x0400055F RID: 1375
    Private a As String

    ' Token: 0x04000560 RID: 1376
    Private b As String

    ' Token: 0x04000561 RID: 1377
    Private c As String

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='No' and EmpId=@d1 and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='No' and EmpId=@d1 and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and EmpId=@d1 and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No'  and EmpId=@d1 and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='Yes' and EmpId=@d1 and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='Yes' and EmpId=@d1 and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtEmployeeID.Text))
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No'   and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.DateTimePicker2.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.DateTimePicker1.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='No' and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='No'  and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.DateTimePicker2.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.DateTimePicker1.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Try
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtEmployeeID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve Employee id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtEmployeeID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='Yes' and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag2 As Boolean = Not ModClasses.rdr.Read()
                If flag2 Then
                    MessageBox.Show("Sorry...No record found", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Dim flag3 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag3 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer2.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    ModClasses.cmd = New SqlCommand("SELECT  id,EmpId,EmployeeName,date,CASE WHEN (Attend) = 'Yes' THEN InDateTime ELSE (date)  END AS InDateTime,CASE WHEN (Attend) = 'Yes' THEN OutDateTime ELSE (date)  END AS OutDateTime,CASE WHEN (Attend) = 'Yes' THEN N'حضور' ELSE N'غياب'  END AS Attend FROM attend where Active='No' and attend='Yes'  and Date >=@d2 and Date < @d3", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d3", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("EmployeeLedger.xml")
                    Dim rptEmployeeLedger As rptEmployeeAttend = New rptEmployeeAttend()
                    rptEmployeeLedger.SetDataSource(ModClasses.ds)
                    rptEmployeeLedger.SetParameterValue("p1", Me.DateTimePicker2.Value.[Date])
                    rptEmployeeLedger.SetParameterValue("p2", Me.DateTimePicker1.Value.[Date])

                    frmReport.CrystalReportViewer1.ReportSource = rptEmployeeLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try


    End Sub
End Class