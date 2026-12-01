Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.IO
Imports System.Text
Public Class frmActivation

    Private Sub frmActivation_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Try
            Dim i As System.Management.ManagementObject
            Dim searchInfo_Processor As New System.Management.ManagementObjectSearcher("Select * from Win32_Processor")
            For Each i In searchInfo_Processor.Get()
                txtHardwareID.Text = i("ProcessorID").ToString
            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error!")
            End
        End Try
    End Sub
    Dim a As Integer = 0
    Private Sub btnSave_Click(sender As System.Object, e As System.EventArgs) Handles btnSave.Click
        Try
            If txtActivationID.Text = "" Then
                MessageBox.Show("Please enter activation id", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtActivationID.Focus()
                Exit Sub
            End If
            Dim joo As Integer
            If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\ProFy_RPOS", "count", Nothing) Is Nothing Then
                joo = 0
            Else
                joo = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\ProFy_RPOS", "count", Nothing)
            End If
            If joo = 5 Then

                MsgBox("لقد انتهت محاولاتك", MsgBoxStyle.Critical, "Error")

                'ransom hear

                End
   
            End If
            Dim st As String = (txtHardwareID.Text)
            Dim a7a As String = Encryption.MakePassword(st, 659)
            If txtActivationID.Text = a7a Then
                con = New SqlConnection(cs)
                con.Open()
                Dim cb1 As String = "insert into Activation(HardwareID,ActivationID) VALUES (@d1,@d3)"
                cmd = New SqlCommand(cb1)
                cmd.Connection = con
                cmd.Parameters.AddWithValue("@d1", Encrypt(txtHardwareID.Text.Trim))
                cmd.Parameters.AddWithValue("@d3", Encrypt(txtActivationID.Text.Trim()))
                cmd.ExecuteReader()
                con.Close()
                MessageBox.Show("Successfully activated", "Software", MessageBoxButtons.OK, MessageBoxIcon.Information)
                frmLogin.Show()
                Me.Hide()
            Else
                MessageBox.Show("خطاء فى كود التفعيل برجاء الاتصال بنا للحصول على كود التفعيل " & vbCrLf & "اتصل بنا علي" & vbCrLf & "Terra " & vbCrLf & "info@terra-eg.com" & vbCrLf & "Mobile No. +201010043958", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                a = +a
                If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\ProFy_RPOS", "count", Nothing) Is Nothing Then
                    joo = 0
                Else
                    joo = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\ProFy_RPOS", "count", Nothing)
                End If
                If joo = 5 Then

                    MsgBox("لقد انتهت محاولاتك", MsgBoxStyle.Critical, "Error")

                    'ransom hear

                    End
                Else
                    MsgBox(" محاولات " & 5 - joo & " تحذير متبقي لديك ", MsgBoxStyle.Exclamation, "Error")
                    joo = joo + 1
                    My.Computer.Registry.SetValue("HKEY_CURRENT_USER\ProFy_RPOS", "count", joo)
                End If

               
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs) Handles btnClose.Click
        End
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub


End Class
