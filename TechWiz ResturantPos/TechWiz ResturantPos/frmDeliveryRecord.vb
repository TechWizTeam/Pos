Imports System.Data.SqlClient

Imports System.IO

Public Class frmDeliveryRecord

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub GetData()
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select ID,RTRIM(DeliveryID),RTRIM(DeliveryName),RTRIM(salary),RTRIM(Address),RTRIM(City),RTRIM(ContactNo),RTRIM(Email),DateofJoining,RTRIM(Active),DayCount,HoursCount,MonthHours from DeliveryRegistration order by DeliveryName"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub frmLogs_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        GetData()
    End Sub
    Sub Reset()
        txtDeliveryName.Text = ""
        lblSet.Text = ""
        GetData()
    End Sub
    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Reset()
    End Sub


    Private Sub btnClose_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub dgw_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgw.MouseClick
        Try

            If dgw.Rows.Count > 0 Then
                If lblSet.Text = "Delivery" Then
                    Dim dr As DataGridViewRow = dgw.SelectedRows(0)

                    ' or simply use column name instead of index
                    'dr.Cells["id"].Value.ToString();
                    frmDeliveryRegistration.txtID.Text = dr.Cells(0).Value.ToString()
                    frmDeliveryRegistration.txtDeliveryID.Text = dr.Cells(1).Value.ToString()
                    frmDeliveryRegistration.txtDeliveryName.Text = dr.Cells(2).Value.ToString()
                    frmDeliveryRegistration.salarytxtb.Text = dr.Cells(3).Value.ToString()
                    frmDeliveryRegistration.txtAddress.Text = dr.Cells(4).Value.ToString()
                    frmDeliveryRegistration.txtCity.Text = dr.Cells(5).Value.ToString()
                    frmDeliveryRegistration.txtContactNo.Text = dr.Cells(6).Value.ToString()
                    frmDeliveryRegistration.txtEmail.Text = dr.Cells(7).Value.ToString()
                    frmDeliveryRegistration.Dayes.Text = dr.Cells(10).Value.ToString()
                    frmDeliveryRegistration.Hours.Text = dr.Cells(11).Value.ToString()

                    If dr.Cells(9).Value.ToString() = "Yes" Then
                        frmDeliveryRegistration.chkActive.Checked = True
                    Else
                        frmDeliveryRegistration.chkActive.Checked = False
                    End If
                    frmDeliveryRegistration.btnUpdate.Enabled = True
                    frmDeliveryRegistration.btnDelete.Enabled = True
                    frmDeliveryRegistration.btnSave.Enabled = False
                    frmDeliveryRegistration.txtDeliveryName.Focus()
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = New SqlCommand("SELECT Photo from DeliveryRegistration where DeliveryRegistration.DeliveryID='" & dr.Cells(1).Value & "'", con)
                    rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    While (rdr.Read() = True)
                        Dim data As Byte() = DirectCast(rdr(0), Byte())
                        Dim ms As New MemoryStream(data)
                        frmDeliveryRegistration.Picture.Image = Image.FromStream(ms)
                    End While
                    con.Close()
                    Me.Hide()

                ElseIf lblSet.Text = "DeliveryVeiw" Then
                    Dim dr As DataGridViewRow = dgw.SelectedRows(0)

                    ' or simply use column name instead of index
                    'dr.Cells["id"].Value.ToString();
                    frmDeliveryRegistration.txtID.Text = dr.Cells(0).Value.ToString()
                    frmDeliveryRegistration.txtDeliveryID.Text = dr.Cells(1).Value.ToString()
                    frmDeliveryRegistration.txtDeliveryName.Text = dr.Cells(2).Value.ToString()
                    frmDeliveryRegistration.salarytxtb.Text = dr.Cells(3).Value.ToString()
                    frmDeliveryRegistration.txtAddress.Text = dr.Cells(4).Value.ToString()
                    frmDeliveryRegistration.txtCity.Text = dr.Cells(5).Value.ToString()
                    frmDeliveryRegistration.txtContactNo.Text = dr.Cells(6).Value.ToString()
                    frmDeliveryRegistration.txtEmail.Text = dr.Cells(7).Value.ToString()
                    frmDeliveryRegistration.dtpDateOfJoining.Text = dr.Cells(8).Value.ToString()
                    frmDeliveryRegistration.Dayes.Text = dr.Cells(10).Value.ToString()
                    frmDeliveryRegistration.Hours.Text = dr.Cells(11).Value.ToString()
                    If dr.Cells(9).Value.ToString() = "Yes" Then
                        frmDeliveryRegistration.chkActive.Checked = True
                    Else
                        frmDeliveryRegistration.chkActive.Checked = False
                    End If
                    frmDeliveryRegistration.btnUpdate.Enabled = True
                    frmDeliveryRegistration.btnDelete.Enabled = True
                    frmDeliveryRegistration.btnSave.Enabled = False
                    frmDeliveryRegistration.txtDeliveryName.Focus()
                    con = New SqlConnection(cs)
                    con.Open()
                    cmd = New SqlCommand("SELECT Photo from DeliveryRegistration where DeliveryRegistration.DeliveryID='" & dr.Cells(1).Value & "'", con)
                    rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
                    While (rdr.Read() = True)
                        Dim data As Byte() = DirectCast(rdr(0), Byte())
                        Dim ms As New MemoryStream(data)
                        frmDeliveryRegistration.Picture.Image = Image.FromStream(ms)
                    End While
                    con.Close()


                    frmDeliveryRegistration.ShowDialog()
                ElseIf lblSet.Text = "RPT" Then
                    Dim dr As DataGridViewRow = dgw.SelectedRows(0)
                    '       frmDeliveryLedger.txtDeliveryID.Text = dr.Cells(0).Value.ToString()
                    '        frmDeliveryLedger.txtDeliveryName.Text = dr.Cells(2).Value.ToString()
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub dgw_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles dgw.RowPostPaint
        Dim strRowNumber As String = (e.RowIndex + 1).ToString()
        Dim size As SizeF = e.Graphics.MeasureString(strRowNumber, Me.Font)
        If dgw.RowHeadersWidth < Convert.ToInt32((size.Width + 20)) Then
            dgw.RowHeadersWidth = Convert.ToInt32((size.Width + 20))
        End If
        Dim b As Brush = SystemBrushes.ControlText
        e.Graphics.DrawString(strRowNumber, Me.Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2))
    End Sub

    Private Sub txtDeliveryName_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDeliveryName.TextChanged
        Try
            con = New SqlConnection(cs)
            con.Open()
            Dim sql As String = "Select ID,RTRIM(DeliveryID),RTRIM(DeliveryName),RTRIM(salary),RTRIM(Address),RTRIM(City),RTRIM(ContactNo),RTRIM(Email),DateofJoining,RTRIM(Active),DayCount,HoursCount,MonthHours from DeliveryRegistration where Deliveryname like N'%" & txtDeliveryName.Text & "%' order by DeliveryName"
            cmd = New SqlCommand(sql, con)
            rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            dgw.Rows.Clear()
            While (rdr.Read() = True)
                dgw.Rows.Add(rdr(0), rdr(1), rdr(2), rdr(3), rdr(4), rdr(5), rdr(6), rdr(7), rdr(8), rdr(9), rdr(10), rdr(11), rdr(12))
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As System.Object, e As System.EventArgs) Handles btnExportExcel.Click
        ExportExcel(dgw)
    End Sub

    Private Sub dgw_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgw.CellContentClick

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
