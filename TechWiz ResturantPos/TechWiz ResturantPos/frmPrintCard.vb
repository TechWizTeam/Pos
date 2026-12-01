Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices

Public Class frmPrintCard

    Private Sub btnGenerateBarcode_Click(sender As Object, e As EventArgs) Handles btnViewReport.Click
        Dim flag As Boolean = Me.listView1.Items.Count = 0
        If flag Then
            MessageBox.Show("There is no member's record in listview to generate barcode ", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Try
                Dim flag2 As Boolean = Me.listView1.CheckedItems.Count > 0
                If flag2 Then
                    Dim text As String = ""
                    Dim num As Integer = Me.listView1.CheckedItems.Count - 1
                    For i As Integer = 0 To num
                        text += String.Format("{0},", Me.listView1.CheckedItems(i).Text)
                    Next
                    text = text.Substring(0, text.Length - 1)
                    Me.Cursor = Cursors.WaitCursor
                    Me.Timer1.Enabled = True
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "Select MemberID,RTRIM(Name),RTRIM(Address),RTRIM(ContactNo) from Member where MemberID in (" + text + ") order by Name"
                    ModClasses.cmd = New SqlCommand(cmdText, ModClasses.con)
                    ModClasses.adp = New SqlDataAdapter(ModClasses.cmd)
                    ModClasses.dtable = New DataTable()
                    ModClasses.adp.Fill(ModClasses.dtable)
                    ModClasses.con.Close()
                    ModClasses.ds = New DataSet()
                    ModClasses.ds.Tables.Add(ModClasses.dtable)
                    ModClasses.ds.WriteXmlSchema("LoyaltyCard.xml")
                    Dim rptRPOSCard As rptRPOSCard = New rptRPOSCard()
                    rptRPOSCard.SetDataSource(ModClasses.ds)
                    rptRPOSCard.SetParameterValue("p1", Me.txtHotelName.Text)
                    frmReport.CrystalReportViewer1.ReportSource = rptRPOSCard
                    frmReport.ShowDialog()
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    ' Token: 0x0600128B RID: 4747 RVA: 0x00103B24 File Offset: 0x00101D24
    Public Sub Reset()
        Me.txtMemberID.Text = ""
        Me.txtMemberName.Text = ""
        Me.GetData()
    End Sub

    ' Token: 0x0600128C RID: 4748 RVA: 0x00103B50 File Offset: 0x00101D50
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Reset()
    End Sub

    ' Token: 0x0600128D RID: 4749 RVA: 0x00103B5A File Offset: 0x00101D5A
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.Cursor = Cursors.[Default]
        Me.Timer1.Enabled = False
    End Sub

    ' Token: 0x0600128E RID: 4750 RVA: 0x00103B78 File Offset: 0x00101D78
    Private Sub txtMemberName_TextChanged(sender As Object, e As EventArgs) Handles txtMemberName.TextChanged
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("Select RTRIM(MemberID),RTRIM(Name),RTRIM(Address),RTRIM(ContactNo) from Member where Name like N'%" + Me.txtMemberName.Text + "%' order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.listView1.Items.Clear()
            While ModClasses.rdr.Read()
                Dim listViewItem As ListViewItem = New ListViewItem()
                listViewItem.Text = ModClasses.rdr(0).ToString().Trim()
                listViewItem.SubItems.Add(ModClasses.rdr(1).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(2).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(3).ToString().Trim())
                Me.listView1.Items.Add(listViewItem)
            End While
            Dim num As Integer = Me.listView1.Items.Count - 1
            For i As Integer = 0 To num
                Me.listView1.Items(i).Checked = True
            Next
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600128F RID: 4751 RVA: 0x00103D20 File Offset: 0x00101F20
    Private Sub txtMemberID_TextChanged(sender As Object, e As EventArgs) Handles txtMemberID.TextChanged
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("Select RTRIM(MemberID),RTRIM(Name),RTRIM(Address),RTRIM(ContactNo) from Member where MemberID like N'" + Me.txtMemberID.Text + "%'  order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.listView1.Items.Clear()
            While ModClasses.rdr.Read()
                Dim listViewItem As ListViewItem = New ListViewItem()
                listViewItem.Text = ModClasses.rdr(0).ToString().Trim()
                listViewItem.SubItems.Add(ModClasses.rdr(1).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(2).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(3).ToString().Trim())
                Me.listView1.Items.Add(listViewItem)
            End While
            Dim num As Integer = Me.listView1.Items.Count - 1
            For i As Integer = 0 To num
                Me.listView1.Items(i).Checked = True
            Next
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001290 RID: 4752 RVA: 0x00103EC8 File Offset: 0x001020C8
    Public Sub GetData()
        ' The following expression was wrapped in a checked-statement
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("Select RTRIM(MemberID),RTRIM(Name),RTRIM(Address),RTRIM(ContactNo) from Member order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Me.listView1.Items.Clear()
            While ModClasses.rdr.Read()
                Dim listViewItem As ListViewItem = New ListViewItem()
                listViewItem.Text = ModClasses.rdr(0).ToString().Trim()
                listViewItem.SubItems.Add(ModClasses.rdr(1).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(2).ToString().Trim())
                listViewItem.SubItems.Add(ModClasses.rdr(3).ToString().Trim())
                Me.listView1.Items.Add(listViewItem)
            End While
            Dim num As Integer = Me.listView1.Items.Count - 1
            For i As Integer = 0 To num
                Me.listView1.Items(i).Checked = True
            Next
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x06001291 RID: 4753 RVA: 0x0010405C File Offset: 0x0010225C
    Public Sub GetHotelInfo()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = ModClasses.con.CreateCommand()
            ModClasses.cmd.CommandText = "SELECT RTRIM(HotelName) from Hotel"
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                Me.txtHotelName.Text = Conversions.ToString(ModClasses.rdr.GetValue(0))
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

    ' Token: 0x06001292 RID: 4754 RVA: 0x0010414C File Offset: 0x0010234C
    Private Sub frmPrintCard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.GetData()
        Me.GetHotelInfo()
    End Sub


    Private st As String

    Private Sub btnViewReport_Click(sender As Object, e As EventArgs) Handles btnViewReport.Click

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub
End Class