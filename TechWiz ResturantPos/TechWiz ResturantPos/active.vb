Imports System.Management
Imports System.Security.Cryptography
Imports System.Text
Imports System.IO
Imports System.Net
Imports System.Environment


Public Class Activaion


    Public Function AES_Encrypt(ByVal input As String, ByVal pass As String) As String
        Dim AES As New System.Security.Cryptography.RijndaelManaged
        Dim Hash_AES As New System.Security.Cryptography.MD5CryptoServiceProvider
        Dim encrypted As String = ""
        Try
            Dim hash(31) As Byte
            Dim temp As Byte() = Hash_AES.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(pass))
            Array.Copy(temp, 0, hash, 0, 16)
            Array.Copy(temp, 0, hash, 15, 16)
            AES.Key = hash
            AES.Mode = System.Security.Cryptography.CipherMode.ECB
            Dim DESEncrypter As System.Security.Cryptography.ICryptoTransform = AES.CreateEncryptor
            Dim Buffer As Byte() = System.Text.ASCIIEncoding.ASCII.GetBytes(input)
            encrypted = Convert.ToBase64String(DESEncrypter.TransformFinalBlock(Buffer, 0, Buffer.Length))
            Return encrypted
        Catch ex As Exception
        End Try
    End Function

    Public Function AES_Decrypt(ByVal input As String, ByVal pass As String) As String
        Dim AES As New System.Security.Cryptography.RijndaelManaged
        Dim Hash_AES As New System.Security.Cryptography.MD5CryptoServiceProvider
        Dim decrypted As String = ""
        Try
            Dim hash(31) As Byte
            Dim temp As Byte() = Hash_AES.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(pass))
            Array.Copy(temp, 0, hash, 0, 16)
            Array.Copy(temp, 0, hash, 15, 16)
            AES.Key = hash
            AES.Mode = System.Security.Cryptography.CipherMode.ECB
            Dim DESDecrypter As System.Security.Cryptography.ICryptoTransform = AES.CreateDecryptor
            Dim Buffer As Byte() = Convert.FromBase64String(input)
            decrypted = System.Text.ASCIIEncoding.ASCII.GetString(DESDecrypter.TransformFinalBlock(Buffer, 0, Buffer.Length))
            Return decrypted
        Catch ex As Exception
        End Try
    End Function



    Function GetCPUID() As String
        Dim sReturn As String = ""
        Try
            Dim objMOS As ManagementObjectSearcher
            Dim objMOC As Management.ManagementObjectCollection
            Dim objMO As Management.ManagementObject

            objMOS = New ManagementObjectSearcher("Select * From Win32_Processor")
            objMOC = objMOS.Get
            For Each objMO In objMOC
                sReturn = objMO("ProcessorID")
                Exit For
            Next
            objMOS = Nothing
            objMOC = Nothing
            objMO = Nothing
        Catch ex As Exception
            '# error getting cpu id
        End Try
        Return sReturn

    End Function
    'Private Sub a7a2()

    'End Sub
    Public Function GetDriveSerialNumber() As String
        Dim DriveSerial As Long
        Dim fso As Object, Drv As Object
        'Create a FileSystemObject object
        fso = CreateObject("Scripting.FileSystemObject")
        Drv = fso.GetDrive(fso.GetDriveName(AppDomain.CurrentDomain.BaseDirectory))
        With Drv
            If .IsReady Then
                DriveSerial = .SerialNumber
            Else    '"Drive Not Ready!"
                DriveSerial = -1
            End If
        End With
        'Clean up
        Drv = Nothing
        fso = Nothing
        GetDriveSerialNumber = Hex(DriveSerial)
    End Function

    Public Function data() As String
        Dim Serial As String
        Dim p As String = "3336cb8c80edfebf0c2b602bb5539f633336cb8c80edfebf0c2b602bb5539f633336cb8c80edfebf0c2b602bb5539f633336cb8c80edfebf0c2b602bb5539f633336cb8c80edfebf0c2b602bb5539f63"
        Serial = AES_Encrypt(GetCPUID() + "-" + GetDriveSerialNumber() + "-" + "7E78707160757306737277107A757860710F796B720F7C0E74016200767A737177627B747C62757F7E6C70797A0F7477" + "-" + GetCPUID() + "-" + GetDriveSerialNumber(), p)


        data = Serial
    End Function
    Dim a As String = "03700400040904070508030404020303030104000305050404700301040D0503040753240F5A0E725256562355250026055606010450520502050E2701000304040F050B0474040C037205030400037404770271030404080375037304070401"

    Dim b As String = data()

    Private Sub Activaion_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        End

    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        'a7a2()
        Try

            TextBox2.Text = AES_Encrypt(b, a)
            Try
                If File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") Then
                    File.Delete(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt")
                End If
                My.Computer.Registry.CurrentUser.DeleteSubKey("Terra_scale")
            Catch ex1 As Exception
                MsgBox("Error: " & ex1.Message, MsgBoxStyle.Critical, "Error")
            End Try
            If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "Activaion", Nothing) Is Nothing Or
                File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") = False Then

                Dim d As String = AES_Encrypt(b, a)
                File.WriteAllText(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt", d)
                My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Terra_scale", "Activaion", d)

                My.Settings.Save()
                My.Settings.Reload()

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End


    End Sub

    Private Sub ITalk_Button_21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ITalk_Button_21.Click
        If Not (My.Computer.FileSystem.DirectoryExists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\")) Then
            System.IO.Directory.CreateDirectory(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\")
        End If
        Try ' Let's do some error checking an check if the key or file has been tampered with
            Dim c As String = File.ReadAllText(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt")
            Dim d As String = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "Activaion", My.Settings.key)
            If Not c = d Then
                MsgBox("An error has occurred. Please restart the program, as it will now now close.", MsgBoxStyle.Critical, "Error")
                Try
                    If Not (My.Computer.FileSystem.DirectoryExists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\")) Then
                        System.IO.Directory.CreateDirectory(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\")
                    End If
                    If File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") Then
                        File.Delete(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt")
                    End If
                    My.Computer.Registry.CurrentUser.DeleteSubKey("Terra_scale")
                Catch ex As Exception
                    MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
                End
                Exit Sub
            End If

            Dim f As String = AES_Decrypt(c, a)
            Dim g As String = AES_Decrypt(d, a)

            If TextBox1.Text = f And TextBox1.Text = g Then
                MsgBox("You have entered the correct registration key!", MsgBoxStyle.Information, "Registration Accepted")
                My.Settings.registered = True
                My.Settings.key = TextBox1.Text
                My.Settings.Save()
                My.Computer.Registry.SetValue("HKEY_CURRENT_USER\Terra_scale", "key", TextBox1.Text)


                Me.Close()
                Exit Sub
            Else
                MsgBox("The key you have entered is not valid. Please Try Again.", MsgBoxStyle.Critical, "Registration Invalid")
            End If
        Catch ex As Exception
            MsgBox(ex.ToString)
            Try
                If File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") Then
                    File.Delete(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt")
                End If
                My.Computer.Registry.CurrentUser.DeleteSubKey("Terra_scale")
            Catch ex1 As Exception
                MsgBox("Error: " & ex1.Message, MsgBoxStyle.Critical, "Error")
            End Try

            End
        End Try

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("http://www.fb.com/smsm200947")

    End Sub


    Private Sub ITalk_Button_11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ITalk_Button_11.Click


        'If Form2.IsConnectionAvailable() = True Then
        '    Form2.Label9.Text = Form2.GetNetworkTime()
        '    Dim gg As String = "https://pastebin.com/raw/fmEp6cW4"
        '    Dim client As WebClient = New WebClient()
        '    Dim reply As String = client.DownloadString(gg)
        '    Form2.Label10.Text = reply
        '    Dim D1 As Date
        '    Dim D2 As Date
        '    Dim TS As New TimeSpan()
        '    D1 = Form2.Label9.Text
        '    D2 = Form2.Label10.Text
        '    TS = D2 - D1
        '    Label5.Text = TS.TotalDays.ToString
        '    If Label5.Text < 1 Then
        '        If Not My.Settings.key = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "key", Me.Label4.Text) Then

        '            Select Case MsgBox("عذرا لقد اتهت فترتك التجريبية يرجي تفعيل البرنامج لاستكمال العمل بالبرنامج لشراء السيريال اضغط " & vbNewLine & "Yes" & vbNewLine & "اذا كان لديك السيريال اضغط " & vbNewLine & "No " & vbNewLine & "لاغلاق البرنامج اضغط " & vbNewLine & "Cancel", MsgBoxStyle.YesNoCancel, "انتهت فترتك التجريبية")
        '                Case MsgBoxResult.Yes
        '                    Process.Start("http://www.fb.com/smsm200947")
        '                    End
        '                Case MsgBoxResult.Cancel
        '                    End
        '                Case MsgBoxResult.No

        '            End Select
        '        Else
        '            Exit Sub
        '        End If


        '    End If

        'ElseIf Form2.IsConnectionAvailable() = False Then
        '    If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "Activaion", Nothing) Is Nothing Or My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "key", Nothing) Is Nothing Or
        '          File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") = False Or My.Settings.key = Nothing Or My.Settings.registered = False Then



        '        MsgBox("لايوجد اتصال بالانترنت", MsgBoxStyle.Exclamation, "يرجى الاتصال بالانترنت")
        '        End
        '    End If
        'End If


    End Sub


    Private Sub Guna2ControlBox1_Click(sender As Object, e As EventArgs) Handles Guna2ControlBox1.Click
        End
    End Sub
End Class
