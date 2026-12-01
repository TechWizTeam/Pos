Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.CompilerServices
Public Class frmMemberList

    Public Sub Reset()
        Me.txtSearchByMemberName.Text = ""
    End Sub

    ' Token: 0x06001229 RID: 4649 RVA: 0x00100D80 File Offset: 0x000FEF80
    Private Sub dgw_MouseClick(sender As Object, e As MouseEventArgs) Handles dgw.MouseClick

        Try




            Dim flag As Boolean = Me.dgw.Rows.Count > 0
            If flag Then
                Dim dataGridViewRow As DataGridViewRow = Me.dgw.SelectedRows(0)
                If Me.state.Text = "RPT" Then

                    MyBase.Hide()
                    frmMemberLedger.Show()
                    frmMemberLedger.txtMemberID.Text = dataGridViewRow.Cells(0).Value.ToString()
                    frmMemberLedger.txtMemberName.Text = dataGridViewRow.Cells(1).Value.ToString()

                ElseIf state.Text = "TA" Then
                    Dim i As Integer
                    i = dgw.CurrentRow.Index
                    frmPOS.lblMemberID.Text = dataGridViewRow.Cells(0).Value.ToString()
                    frmPOS.Label53.Text = dataGridViewRow.Cells(0).Value.ToString()
                    frmPOS.cmbcustname.Text = dataGridViewRow.Cells(1).Value.ToString()
                    frmPOS.cmbphone.Text = dataGridViewRow.Cells(3).Value.ToString()

                    Me.Close()
                ElseIf state.Text = "sell" Then
                    Dim i As Integer
                    i = dgw.CurrentRow.Index
                    payes.sell_id.Text = dataGridViewRow.Cells(0).Value.ToString()
                    payes.TextBox1.Text = dataGridViewRow.Cells(1).Value.ToString()
                    payes.phone.Text = dataGridViewRow.Cells(3).Value.ToString()

                    Me.Close()

                End If



            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600122A RID: 4650 RVA: 0x00100E60 File Offset: 0x000FF060
    Public Sub Getdata()
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Memberid, RTRIM(Name), RTRIM(Address), RTRIM(ContactNo),RTRIM(Active),RegistrationDate from Member order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600122B RID: 4651 RVA: 0x00100F7C File Offset: 0x000FF17C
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

    ' Token: 0x0600122C RID: 4652 RVA: 0x00101064 File Offset: 0x000FF264
    Private Sub txtSearchByMemberName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByMemberName.TextChanged
        Try
            ModClasses.con = New SqlConnection(ConnectionString.cs)
            ModClasses.con.Open()
            ModClasses.cmd = New SqlCommand("SELECT Memberid, RTRIM(Name), RTRIM(Address), RTRIM(ContactNo),RTRIM(Active),RegistrationDate from Member where Name like N'%" + Me.txtSearchByMemberName.Text + "%' order by Name", ModClasses.con)
            ModClasses.rdr = ModClasses.cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Me.dgw.Rows.Clear()
            While ModClasses.rdr.Read()
                Me.dgw.Rows.Add(New Object() {ModClasses.rdr(0), ModClasses.rdr(1), ModClasses.rdr(2), ModClasses.rdr(3), ModClasses.rdr(4), ModClasses.rdr(5)})
            End While
            ModClasses.con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x0600122D RID: 4653 RVA: 0x00101198 File Offset: 0x000FF398
    Private Sub frmMemberList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Getdata()
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click
        frmMember.Reset()
        frmMember.ShowDialog()
        Getdata()
    End Sub
End Class