Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.IO
Public Class frmDeliveryRegistration
    Dim Photoname As String = ""
    Dim IsImageChanged As Boolean = False
    Dim st1 As String
    Sub Reset()
        txtDeliveryID.Text = ""
        txtDeliveryName.Text = ""
        txtCity.Text = ""
        txtAddress.Text = ""
        txtContactNo.Text = ""
        txtEmail.Text = ""
        salarytxtb.Text = 0
        Dayes.Text = 30
        Hours.Text = 8
        dtpDateOfJoining.Text = Today
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        chkActive.Checked = True
        btnSave.Enabled = True
        Picture.Image = My.Resources.photo
        auto()
        txtDeliveryName.Focus()
    End Sub
    Private Sub auto()
        Dim Num As Integer = 0
        con = New SqlConnection(cs)
        con.Open()
        Dim sql As String = ("SELECT MAX(ID) FROM DeliveryRegistration")
        cmd = New SqlCommand(sql)
        cmd.Connection = con
        If (IsDBNull(cmd.ExecuteScalar)) Then
            Num = 1
            txtID.Text = Num.ToString
            txtDeliveryID.Text = "D-" + Num.ToString
        Else
            Num = cmd.ExecuteScalar + 1
            txtID.Text = Num.ToString
            txtDeliveryID.Text = "D-" + Num.ToString
        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub
    Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Reset()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If Len(Trim(txtDeliveryName.Text)) = 0 Then
            MessageBox.Show("Please enter Delivery name", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDeliveryName.Focus()
            Exit Sub
        End If
        If Len(Trim(txtAddress.Text)) = 0 Then
            MessageBox.Show("Please enter address", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAddress.Focus()
            Exit Sub
        End If
        If Len(Trim(txtCity.Text)) = 0 Then
            MessageBox.Show("Please enter city", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCity.Focus()
            Exit Sub
        End If
        If Len(Trim(txtContactNo.Text)) = 0 Then
            MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContactNo.Focus()
            Exit Sub
        End If
        If Len(Trim(salarytxtb.Text)) = 0 Then
            MessageBox.Show("Please enter salary", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            salarytxtb.Focus()
            Exit Sub
        End If
        Try
            If chkActive.Checked = True Then
                st1 = "Yes"
            Else
                st1 = "No"
            End If
            Dim total As String = Val(Dayes.Text) * Val(Hours.Text)
            con = New SqlConnection(cs)
            con.Open()
            Dim cb As String = "insert into Deliveryregistration(ID,Deliveryid,Deliveryname,salary,address,City,contactno,email,dateofjoining,photo,Active,DayCount,HoursCount,MonthHours) VALUES (" & txtID.Text & ",@d1,@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,'" & st1 & "',@d10,@d11,@d12)"
            cmd = New SqlCommand(cb)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", txtDeliveryID.Text)
            cmd.Parameters.AddWithValue("@d2", txtDeliveryName.Text)
            cmd.Parameters.AddWithValue("@d3", Val(salarytxtb.Text))
            cmd.Parameters.AddWithValue("@d4", txtAddress.Text)
            cmd.Parameters.AddWithValue("@d5", txtCity.Text)
            cmd.Parameters.AddWithValue("@d6", txtContactNo.Text)
            cmd.Parameters.AddWithValue("@d7", txtEmail.Text)
            cmd.Parameters.AddWithValue("@d8", dtpDateOfJoining.Value.Date)
            cmd.Parameters.AddWithValue("@d10", Val(Dayes.Text))
            cmd.Parameters.AddWithValue("@d11", Val(Hours.Text))
            cmd.Parameters.AddWithValue("@d12", Val(total))
            Dim ms3 As New MemoryStream()
            Dim bmpImage3 As New Bitmap(Picture.Image)
            bmpImage3.Save(ms3, System.Drawing.Imaging.ImageFormat.Jpeg)
            Dim data3 As Byte() = ms3.GetBuffer()
            Dim p3 As New SqlParameter("@d9", SqlDbType.Image)
            p3.Value = data3
            cmd.Parameters.Add(p3)
            cmd.ExecuteNonQuery()
            con.Close()
            Dim st As String = "added the new delivery person '" & txtDeliveryName.Text & "' having ID='" & txtDeliveryID.Text & "'"
            LogFunc(lblUser.Text, st)
            MessageBox.Show("Successfully saved", "Delivery Profile", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnSave.Enabled = False
            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Browse_Click(sender As System.Object, e As System.EventArgs) Handles Browse.Click
        Try
            With OpenFileDialog1
                .Filter = ("Images |*.png; *.bmp; *.jpg;*.jpeg; *.gif;")
                .FilterIndex = 4
            End With
            'Clear the file name
            OpenFileDialog1.FileName = ""
            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                Picture.Image = Image.FromFile(OpenFileDialog1.FileName)
            End If
        Catch ex As Exception
            MsgBox(ex.ToString())
        End Try
    End Sub

    Private Sub BRemove_Click(sender As System.Object, e As System.EventArgs) Handles BRemove.Click
        Picture.Image = My.Resources.photo
    End Sub

    Private Sub BStartCapture_Click(sender As System.Object, e As System.EventArgs) Handles BStartCapture.Click
        frmCamera.ShowDialog()
        If TempFileNames2.Length > 0 Then
            Picture.Image = Image.FromFile(TempFileNames2)
            Photoname = TempFileNames2
            IsImageChanged = True
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            If MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                DeleteRecord()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub DeleteRecord()
        Try
            Dim RowsAffected As Integer = 0
            con = New SqlConnection(cs)
            con.Open()
            Dim cl As String = "select DeliveryRegistration.ID from DeliveryRegistration,RestaurantPOS_BillingInfoHD where DeliveryRegistration.ID=RestaurantPOS_BillingInfoHD.Delivery_ID and DeliveryRegistration.ID=@d1"
            cmd = New SqlCommand(cl)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", Val(txtID.Text))
            rdr = cmd.ExecuteReader()
            If rdr.Read Then
                MessageBox.Show("Unable to delete..Already in use in Restaurant POS", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                If Not rdr Is Nothing Then
                    rdr.Close()
                End If
                Exit Sub
            End If
            con.Close()
            con = New SqlConnection(cs)
            con.Open()
            Dim cq As String = "delete from DeliveryRegistration where ID=" & txtID.Text & ""
            cmd = New SqlCommand(cq)
            cmd.Connection = con
            RowsAffected = cmd.ExecuteNonQuery()
            If RowsAffected > 0 Then
                Dim st As String = "deleted the record of Delivery '" & txtDeliveryName.Text & "' having ID '" & txtDeliveryID.Text & "'"
                LogFunc(lblUser.Text, st)
                MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
            Else
                MessageBox.Show("No record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Reset()
            End If
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Len(Trim(txtDeliveryName.Text)) = 0 Then
            MessageBox.Show("Please enter Delivery name", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDeliveryName.Focus()
            Exit Sub
        End If
        If Len(Trim(txtAddress.Text)) = 0 Then
            MessageBox.Show("Please enter address", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAddress.Focus()
            Exit Sub
        End If
        If Len(Trim(txtCity.Text)) = 0 Then
            MessageBox.Show("Please enter city", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCity.Focus()
            Exit Sub
        End If
        If Len(Trim(txtContactNo.Text)) = 0 Then
            MessageBox.Show("Please enter contact no.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContactNo.Focus()
            Exit Sub
        End If
        If Len(Trim(salarytxtb.Text)) = 0 Then
            MessageBox.Show("Please enter salary", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            salarytxtb.Focus()
            Exit Sub
        End If
        Try
            If chkActive.Checked = True Then
                st1 = "Yes"
            Else
                st1 = "No"
            End If
            Dim total As String = Val(Dayes.Text) * Val(Hours.Text)
            con = New SqlConnection(cs)
            con.Open()
            Dim cb As String = "update Deliveryregistration set Deliveryid=@d1,Deliveryname=@d2,salary=@d3,address=@d4,City=@d5,contactno=@d6,email=@d7,dateofjoining=@d11,photo=@d14,Active='" & st1 & "',DayCount=@d15,HoursCount=@d16,MonthHours=@d17 where ID=" & txtID.Text & ""
            cmd = New SqlCommand(cb)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@d1", txtDeliveryID.Text)
            cmd.Parameters.AddWithValue("@d2", txtDeliveryName.Text)
            cmd.Parameters.AddWithValue("@d3", salarytxtb.Text)
            cmd.Parameters.AddWithValue("@d4", txtAddress.Text)
            cmd.Parameters.AddWithValue("@d5", txtCity.Text)
            cmd.Parameters.AddWithValue("@d6", txtContactNo.Text)
            cmd.Parameters.AddWithValue("@d7", txtEmail.Text)
            cmd.Parameters.AddWithValue("@d8", dtpDateOfJoining.Value.Date)
            cmd.Parameters.AddWithValue("@d11", dtpDateOfJoining.Value.Date)
            cmd.Parameters.AddWithValue("@d15", Val(Dayes.Text))
            cmd.Parameters.AddWithValue("@d16", Val(Hours.Text))
            cmd.Parameters.AddWithValue("@d16", total)
            Dim ms3 As New MemoryStream()
            Dim bmpImage3 As New Bitmap(Picture.Image)
            bmpImage3.Save(ms3, System.Drawing.Imaging.ImageFormat.Jpeg)
            Dim data3 As Byte() = ms3.GetBuffer()
            Dim p3 As New SqlParameter("@d14", SqlDbType.Image)
            p3.Value = data3
            cmd.Parameters.Add(p3)
            cmd.ExecuteNonQuery()
            con.Close()
            Dim st As String = "updated the record of Delivery '" & txtDeliveryName.Text & "' having ID '" & txtDeliveryID.Text & "'"""
            LogFunc(lblUser.Text, st)
            MessageBox.Show("Successfully updated", "Delivery Profile", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnUpdate.Enabled = False
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub btnGetData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        frmDeliveryRecord.Reset()
        frmDeliveryRecord.lblSet.Text = "Delivery"

        frmDeliveryRecord.ShowDialog()
    End Sub

    Private Sub frmDeliveryRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
