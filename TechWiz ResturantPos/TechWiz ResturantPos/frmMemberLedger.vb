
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
Public Class frmMemberLedger
    Public Sub Reset()
        Me.dtpDateFrom.Value = DateAndTime.Today
        Me.dtpDateTo.Value = DateAndTime.Today
        Me.DateTimePicker1.Value = DateAndTime.Today
        Me.DateTimePicker2.Value = DateAndTime.Today
        Me.txtMemberID.Text = ""
        Me.txtMemberName.Text = ""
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
            Dim flag As Boolean = Strings.Len(Strings.Trim(Me.txtMemberID.Text)) = 0
            If flag Then
                MessageBox.Show("Please retrieve member id", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtMemberID.Focus()
            Else
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText As String = "select MemberID from MemberLedger where MemberID=@d1 and Date >=@d2 and Date < @d3"
                ModClasses.cmd = New SqlCommand(cmdText)
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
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
                    ModClasses.cmd = New SqlCommand("Select Date, LedgerNo, Label, Credit, Debit from MemberLedger where Date >=@d1 and Date < @d2 and MemberID=@d3 order by Date,LedgerNo", ModClasses.con)
                    ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateFrom.Value.[Date]
                    ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.dtpDateTo.Value.[Date].AddDays(1.0)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Conversion.Val(Me.txtMemberID.Text))
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("MemberLedger.xml")
                    Dim rptMemberLedger As rptMemberLedger = New rptMemberLedger()
                    rptMemberLedger.SetDataSource(ModClasses.ds)
                    rptMemberLedger.SetParameterValue("p1", Me.dtpDateFrom.Value.[Date])
                    rptMemberLedger.SetParameterValue("p2", Me.dtpDateTo.Value.[Date])
                    rptMemberLedger.SetParameterValue("p3", Me.txtMemberID.Text)
                    rptMemberLedger.SetParameterValue("p4", Me.txtMemberName.Text)
                    frmReport.CrystalReportViewer1.ReportSource = rptMemberLedger
                    frmReport.ShowDialog()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001269 RID: 4713 RVA: 0x00102B5C File Offset: 0x00100D5C
    Private Sub btnNavigation_Click(sender As Object, e As EventArgs) Handles btnNavigation.Click
        frmMemberList.state.Text = "RPT"
        frmMemberList.Reset()
        frmMemberList.ShowDialog()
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
            Dim cmdText As String = "select MemberID from MemberLedger where Date >=@d2 and Date < @d3"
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
                ModClasses.cmd = New SqlCommand("Select Date, LedgerNo, Label, Credit, Debit,Name from MemberLedger,Member where MemberLedger.MemberID=Member.MemberID and Date >=@d1 and Date < @d2 order by Date,LedgerNo", ModClasses.con)
                ModClasses.cmd.Parameters.Add("@d1", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker2.Value.[Date]
                ModClasses.cmd.Parameters.Add("@d2", SqlDbType.DateTime, 30, "Date").Value = Me.DateTimePicker1.Value.[Date].AddDays(1.0)
                ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                ModClasses.dtable = New DataTable()
                ModClasses.adp.Fill(ModClasses.dtable)
                ModClasses.con.Close()
                ModClasses.ds = New DataSet()
                ModClasses.ds.Tables.Add(ModClasses.dtable)
                ModClasses.ds.WriteXmlSchema("MemberLedger1.xml")
                Dim rptMemberLedger As rptMemberLedger1 = New rptMemberLedger1()
                rptMemberLedger.SetDataSource(ModClasses.ds)
                rptMemberLedger.SetParameterValue("p1", Me.DateTimePicker2.Value.[Date])
                rptMemberLedger.SetParameterValue("p2", Me.DateTimePicker1.Value.[Date])
                frmReport.CrystalReportViewer1.ReportSource = rptMemberLedger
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
            ModClasses.cmd = New SqlCommand("SELECT Member.MemberID,Name,ContactNo,IsNull(sum(Credit)-sum(Debit),0) as Balance FROM Member Inner join MemberLedger on Member.MemberID=MemberLedger.MemberID group by Member.MemberID,name,ContactNo having (sum(Credit)-sum(Debit))> 0 order by Name", ModClasses.con)
            ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
            ModClasses.dtable = New DataTable()
            ModClasses.adp.Fill(ModClasses.dtable)
            ModClasses.con.Close()
            ModClasses.ds = New DataSet()
            ModClasses.ds.Tables.Add(ModClasses.dtable)
            ModClasses.ds.WriteXmlSchema("MemberBalance.xml")
            Dim rptMemberBalance As rptMemberBalance = New rptMemberBalance()
            rptMemberBalance.SetDataSource(ModClasses.ds)
            frmReport.CrystalReportViewer1.ReportSource = rptMemberBalance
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
End Class