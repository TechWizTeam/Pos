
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
Public Class frmMember
    Public Sub Reset()
        Me.txtContactNo.Text = ""
        txtLimit.Text = "0"
        CmbType.SelectedIndex = 0
        Me.txtMemberName.Text = ""
        Me.txtAddress.Text = ""
        Me.txtSearchByMemberName.Text = ""
        ID_num.Text = ""
        Me.chkActive.Checked = True
        Me.txtMemberName.Focus()
        Me.btnSave.Enabled = True
        Me.btnUpdate.Enabled = False
        Me.btnDelete.Enabled = False
        Me.auto()
        Me.Getdata()
    End Sub

    ' Token: 0x060013E9 RID: 5097 RVA: 0x0010E8D8 File Offset: 0x0010CAD8
    Private Sub DeleteRecord()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            Dim cmdText As String = "select MemberID from RestaurantPOS_BillingInfoEB,Member where RestaurantPOS_BillingInfoEB.Member_ID=Member.MemberID and MemberID=@d1"
            ModClasses.cmd = New SqlCommand(cmdText)
            ModClasses.cmd.Connection = ModClasses.con
            ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
            ModClasses.rdr = ModClasses.cmd.ExecuteReader()
            Dim flag As Boolean = ModClasses.rdr.Read()
            If flag Then
                MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                Dim flag2 As Boolean = ModClasses.rdr IsNot Nothing
                If flag2 Then
                    ModClasses.rdr.Close()
                End If
            Else
                ModClasses.con.Close()
                ModClasses.con = New SqlConnection(ConnectionString.cs)
                ModClasses.con.Open()
                Dim cmdText2 As String = "select MemberID from RestaurantPOS_BillingInfoTA,Member where RestaurantPOS_BillingInfoTA.Member_ID=Member.MemberID and MemberID=@d1"
                ModClasses.cmd = New SqlCommand(cmdText2)
                ModClasses.cmd.Connection = ModClasses.con
                ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
                ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                Dim flag3 As Boolean = ModClasses.rdr.Read()
                If flag3 Then
                    MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    Dim flag4 As Boolean = ModClasses.rdr IsNot Nothing
                    If flag4 Then
                        ModClasses.rdr.Close()
                    End If
                Else
                    ModClasses.con.Close()
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText3 As String = "select MemberID from RestaurantPOS_BillingInfoHD,Member where RestaurantPOS_BillingInfoHD.Member_ID=Member.MemberID and MemberID=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText3)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
                    ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                    Dim flag5 As Boolean = ModClasses.rdr.Read()
                    If flag5 Then
                        MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                        Dim flag6 As Boolean = ModClasses.rdr IsNot Nothing
                        If flag6 Then
                            ModClasses.rdr.Close()
                        End If
                    Else
                        ModClasses.con.Close()
                        ModClasses.con = New SqlConnection(ConnectionString.cs)
                        ModClasses.con.Open()
                        Dim cmdText4 As String = "select MemberID from RestaurantPOS_BillingInfoKOT,Member where RestaurantPOS_BillingInfoKOT.Member_ID=Member.MemberID and MemberID=@d1"
                        ModClasses.cmd = New SqlCommand(cmdText4)
                        ModClasses.cmd.Connection = ModClasses.con
                        ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
                        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
                        Dim flag7 As Boolean = ModClasses.rdr.Read()
                        If flag7 Then
                            MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                            Dim flag8 As Boolean = ModClasses.rdr IsNot Nothing
                            If flag8 Then
                                ModClasses.rdr.Close()
                            End If
                        Else
                            ModClasses.con.Close()
                            ModClasses.con = New SqlConnection(ConnectionString.cs)
                            ModClasses.con.Open()
                            Dim cmdText5 As String = "delete from Member where Memberid='" + Conversions.ToString(Conversion.Val(Me.txtMemberID.Text)) + "'"
                            ModClasses.cmd = New SqlCommand(cmdText5)
                            ModClasses.cmd.Connection = ModClasses.con
                            Dim num As Integer = ModClasses.cmd.ExecuteNonQuery()
                            Dim flag9 As Boolean = num > 0
                            If flag9 Then
                                Dim st As String = String.Concat(New String() {"Deleted the Member '", Me.txtMemberID.Text, "' having Member ID '", Me.txtMemberID.Text, "'"})
                                ModFunc.LogFunc(Me.lblUser.Text, st)
                                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                Me.Getdata()
                                Me.Reset()
                            Else
                                MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                                Me.Reset()
                            End If
                            Dim flag10 As Boolean = ModClasses.con.State = ConnectionState.Open
                            If flag10 Then
                                ModClasses.con.Close()
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060013EA RID: 5098 RVA: 0x0010ED60 File Offset: 0x0010CF60
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Memberid, RTRIM(Name), RTRIM(Address), RTRIM(ContactNo),RTRIM(Active),RegistrationDate,rtrim(ID_Num),Limit,MemberType from Member order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub dgw_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentDoubleClick

    End Sub

    ' Token: 0x060013EB RID: 5099 RVA: 0x0010EE7C File Offset: 0x0010D07C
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

    ' Token: 0x060013EC RID: 5100 RVA: 0x0010EF61 File Offset: 0x0010D161
    Private Sub frmMember_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    ' Token: 0x060013ED RID: 5101 RVA: 0x0010EF6C File Offset: 0x0010D16C
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick
        Try
            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                Me.txtMemberID.Text = dataGridViewRow.Cells(0).Value.ToString()
                Me.txtMemberName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtMemName.Text = dataGridViewRow.Cells(1).Value.ToString()
                Me.txtAddress.Text = dataGridViewRow.Cells(2).Value.ToString()
                Me.txtContactNo.Text = dataGridViewRow.Cells(3).Value.ToString()
                Me.ID_num.Text = dataGridViewRow.Cells(6).Value.ToString()
                Me.txtLimit.Text = dataGridViewRow.Cells(7).Value.ToString()
                Me.CmbType.Text = dataGridViewRow.Cells(8).Value.ToString()
                Dim flag2 As Boolean = Operators.CompareString(dataGridViewRow.Cells(4).Value.ToString(), "Yes", False) = 0
                If flag2 Then
                    Me.chkActive.Checked = True
                Else
                    Me.chkActive.Checked = False
                End If
                Me.btnUpdate.Enabled = True
                Me.btnDelete.Enabled = True
                Me.btnSave.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060013EE RID: 5102 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnClose_Click_1(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x060013EF RID: 5103 RVA: 0x0010F104 File Offset: 0x0010D304
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtMemberName.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter member name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtMemberName.Focus()
        Else
            Dim flag2 As Boolean = Operators.CompareString(Me.txtContactNo.Text, "", False) = 0
            If flag2 Then
                MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtContactNo.Focus()
            Else
                Try
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "update LedgerBook set Name=@d3 where PartyID=@d1 and Name=@d2"
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Me.txtMemberID.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtMemName.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtMemberName.Text)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.ExecuteNonQuery()
                    ModClasses.con.Close()
                    Dim checked As Boolean = Me.chkActive.Checked
                    If checked Then
                        Me.st1 = "Yes"
                    Else
                        Me.st1 = "No"
                    End If
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText2 As String = "Update Member set Name=@d2, ContactNo=@d3, Address=@d4, Active=@d5,ID_Num=@d6,Limit=@d7,MemberType=@d8 where MemberID=@d1"
                    ModClasses.cmd = New SqlCommand(cmdText2)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtMemberName.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtContactNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtAddress.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", Me.st1)
                    ModClasses.cmd.Parameters.AddWithValue("@d6", Me.ID_num.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d7", Val(txtLimit.Text))
                    ModClasses.cmd.Parameters.AddWithValue("@d8", CmbType.Text)

                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    Dim st As String = String.Concat(New String() {"Updated the Member '", Me.txtMemberID.Text, "' having Member ID '", Me.txtMemberID.Text, "'"})
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully updated", "Member Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnUpdate.Enabled = False
                    Me.Reset()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x060013F0 RID: 5104 RVA: 0x0010F42C File Offset: 0x0010D62C
    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Try
            Dim flag As Boolean = MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes
            If flag Then
                Me.DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060013F1 RID: 5105 RVA: 0x0010F494 File Offset: 0x0010D694
    Private Sub auto()
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "SELECT MAX(MemberID) FROM Member"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Connection = ModClasses.con
        Dim flag As Boolean = Information.IsDBNull(RuntimeHelpers.GetObjectValue(ModClasses.cmd.ExecuteScalar()))
        If flag Then
            Dim num As Integer = 1
            Me.txtMemberID.Text = Conversions.ToString(100000.0 + Conversions.ToDouble(num.ToString()))
        Else
            Dim num As Integer = Conversions.ToInteger(Operators.AddObject(ModClasses.cmd.ExecuteScalar(), 1))
            Me.txtMemberID.Text = num.ToString()
        End If
        ModClasses.cmd.Dispose()
        ModClasses.con.Close()
        ModClasses.con.Dispose()
    End Sub

    ' Token: 0x060013F2 RID: 5106 RVA: 0x0010F574 File Offset: 0x0010D774
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim flag As Boolean = Operators.CompareString(Me.txtMemberName.Text, "", False) = 0
        If flag Then
            MessageBox.Show("Please enter member name", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtMemberName.Focus()
        Else
            Dim flag2 As Boolean = Operators.CompareString(Me.txtContactNo.Text, "", False) = 0
            If flag2 Then
                MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Me.txtContactNo.Focus()
            Else
                Try
                    Me.auto()
                    Dim checked As Boolean = Me.chkActive.Checked
                    If checked Then
                        Me.st1 = "Yes"
                    Else
                        Me.st1 = "No"
                    End If
                    ModClasses.con = New SqlConnection(ConnectionString.cs)
                    ModClasses.con.Open()
                    Dim cmdText As String = "insert into Member(MemberID, Name, ContactNo, Address, RegistrationDate, Active,ID_Num,Limit,MemberType) VALUES (@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9)"
                    ModClasses.cmd = New SqlCommand(cmdText)
                    ModClasses.cmd.Connection = ModClasses.con
                    ModClasses.cmd.Parameters.AddWithValue("@d1", Conversion.Val(Me.txtMemberID.Text))
                    ModClasses.cmd.Parameters.AddWithValue("@d2", Me.txtMemberName.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d3", Me.txtContactNo.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d4", Me.txtAddress.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d5", DateAndTime.Now)
                    ModClasses.cmd.Parameters.AddWithValue("@d6", Me.st1)
                    ModClasses.cmd.Parameters.AddWithValue("@d7", Me.ID_num.Text)
                    ModClasses.cmd.Parameters.AddWithValue("@d8", Val(txtLimit.Text))
                    ModClasses.cmd.Parameters.AddWithValue("@d9", CmbType.Text)

                    ModClasses.cmd.ExecuteReader()
                    ModClasses.con.Close()
                    Dim st As String = String.Concat(New String() {"added the new Member '", Me.txtMemberID.Text, "' having Member ID '", Me.txtMemberID.Text, "'"})
                    ModFunc.LogFunc(Me.lblUser.Text, st)
                    MessageBox.Show("Successfully Registered", "Member", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                    Me.btnSave.Enabled = False
                    Me.Reset()
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If
        End If
    End Sub

    ' Token: 0x060013F3 RID: 5107 RVA: 0x0010F80C File Offset: 0x0010DA0C
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Me.Reset()
    End Sub

    ' Token: 0x060013F4 RID: 5108 RVA: 0x0010F818 File Offset: 0x0010DA18
    Private Sub txtSearchByMemberName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByMemberName.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Memberid, RTRIM(Name), RTRIM(Address), RTRIM(ContactNo),RTRIM(Active),RegistrationDate,rtrim(ID_Num),Limit,MemberType  from Member where Name like N'%" + Me.txtSearchByMemberName.Text + "%' order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5), ModClasses.rdr(6), ModClasses.rdr(7), ModClasses.rdr(8)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub



    ' Token: 0x040005FD RID: 1533
    Private st1 As String

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub txtMemberID_TextChanged(sender As Object, e As EventArgs) Handles txtMemberID.TextChanged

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

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub
End Class