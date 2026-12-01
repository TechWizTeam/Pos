Imports System
Imports System.IO
Imports System.Security
Imports System.Security.Cryptography

Imports System.Text
Imports System.Environment

Public Class start

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick



        If guna2CircleProgressBar1.Value = 100 Then
            Dim f As frmLogin = New frmLogin()
            f.Show()
            Me.Hide()
            Timer1.Stop()
            Timer2.Stop()

        Else
            guna2CircleProgressBar1.Value += 1
            label_val.Text = guna2CircleProgressBar1.Value.ToString()
        End If
    End Sub

#Region "2. Create A Key "

    '*************************
    '** Create A Key
    '*************************

    Private Function CreateKey(ByVal strPassword As String) As Byte()
        'Convert strPassword to an array and store in chrData.
        Dim chrData() As Char = strPassword.ToCharArray
        'Use intLength to get strPassword size.
        Dim intLength As Integer = chrData.GetUpperBound(0)
        'Declare bytDataToHash and make it the same size as chrData.
        Dim bytDataToHash(intLength) As Byte

        'Use For Next to convert and store chrData into bytDataToHash.
        For i As Integer = 0 To chrData.GetUpperBound(0)
            bytDataToHash(i) = CByte(Asc(chrData(i)))
        Next

        'Declare what hash to use.
        Dim SHA512 As New System.Security.Cryptography.SHA512Managed
        'Declare bytResult, Hash bytDataToHash and store it in bytResult.
        Dim bytResult As Byte() = SHA512.ComputeHash(bytDataToHash)
        'Declare bytKey(31).  It will hold 256 bits.
        Dim bytKey(31) As Byte

        'Use For Next to put a specific size (256 bits) of 
        'bytResult into bytKey. The 0 To 31 will put the first 256 bits
        'of 512 bits into bytKey.
        For i As Integer = 0 To 31
            bytKey(i) = bytResult(i)
        Next

        Return bytKey 'Return the key.
    End Function

#End Region


#Region "3. Create An IV "

    '*************************
    '** Create An IV
    '*************************

    Private Function CreateIV(ByVal strPassword As String) As Byte()
        'Convert strPassword to an array and store in chrData.
        Dim chrData() As Char = strPassword.ToCharArray
        'Use intLength to get strPassword size.
        Dim intLength As Integer = chrData.GetUpperBound(0)
        'Declare bytDataToHash and make it the same size as chrData.
        Dim bytDataToHash(intLength) As Byte

        'Use For Next to convert and store chrData into bytDataToHash.
        For i As Integer = 0 To chrData.GetUpperBound(0)
            bytDataToHash(i) = CByte(Asc(chrData(i)))
        Next

        'Declare what hash to use.
        Dim SHA512 As New System.Security.Cryptography.SHA512Managed
        'Declare bytResult, Hash bytDataToHash and store it in bytResult.
        Dim bytResult As Byte() = SHA512.ComputeHash(bytDataToHash)
        'Declare bytIV(15).  It will hold 128 bits.
        Dim bytIV(15) As Byte

        'Use For Next to put a specific size (128 bits) of 
        'bytResult into bytIV. The 0 To 30 for bytKey used the first 256 bits.
        'of the hashed password. The 32 To 47 will put the next 128 bits into bytIV.
        For i As Integer = 32 To 47
            bytIV(i - 32) = bytResult(i)
        Next

        Return bytIV 'return the IV
    End Function

#End Region


#Region "4. Encrypt / Decrypt File "

    '****************************
    '** Encrypt/Decrypt File
    '****************************

    Private Enum CryptoAction
        'Define the enumeration for CryptoAction.
        ActionEncrypt = 1
        ActionDecrypt = 2
    End Enum
    Dim fsInput As System.IO.FileStream
    Dim fsOutput As System.IO.FileStream
    Private Sub EncryptOrDecryptFile(ByVal strInputFile As String, _
                                     ByVal strOutputFile As String, _
                                     ByVal bytKey() As Byte, _
                                     ByVal bytIV() As Byte, _
                                     ByVal Direction As CryptoAction)
        Try 'In case of errors.

            'Setup file streams to handle input and output.
            fsInput = New System.IO.FileStream(strInputFile, FileMode.Open, _
                                               FileAccess.Read)
            fsOutput = New System.IO.FileStream(strOutputFile, FileMode.OpenOrCreate, _
                                                FileAccess.Write)
            fsOutput.SetLength(0) 'make sure fsOutput is empty

            'Declare variables for encrypt/decrypt process.
            Dim bytBuffer(4096) As Byte 'holds a block of bytes for processing
            Dim lngBytesProcessed As Long = 0 'running count of bytes processed
            Dim lngFileLength As Long = fsInput.Length 'the input file's length
            Dim intBytesInCurrentBlock As Integer 'current bytes being processed
            Dim csCryptoStream As CryptoStream
            'Declare your CryptoServiceProvider.
            Dim cspRijndael As New System.Security.Cryptography.RijndaelManaged
            'Setup Progress Bar

            'Determine if ecryption or decryption and setup CryptoStream.
            Select Case Direction
                Case CryptoAction.ActionEncrypt
                    csCryptoStream = New CryptoStream(fsOutput, _
                    cspRijndael.CreateEncryptor(bytKey, bytIV), _
                    CryptoStreamMode.Write)

                Case CryptoAction.ActionDecrypt
                    csCryptoStream = New CryptoStream(fsOutput, _
                    cspRijndael.CreateDecryptor(bytKey, bytIV), _
                    CryptoStreamMode.Write)
            End Select

            'Use While to loop until all of the file is processed.
            While lngBytesProcessed < lngFileLength
                'Read file with the input filestream.
                intBytesInCurrentBlock = fsInput.Read(bytBuffer, 0, 4096)
                'Write output file with the cryptostream.
                csCryptoStream.Write(bytBuffer, 0, intBytesInCurrentBlock)
                'Update lngBytesProcessed
                lngBytesProcessed = lngBytesProcessed + CLng(intBytesInCurrentBlock)

            End While

            'Close FileStreams and CryptoStream.
            csCryptoStream.Close()
            fsInput.Close()
            fsOutput.Close()

            'If encrypting then delete the original unencrypted file.
            If Direction = CryptoAction.ActionEncrypt Then
                Dim fileOriginal As New FileInfo(strFileToEncrypt)
                fileOriginal.Delete()
            End If

            'If decrypting then delete the encrypted file.
            If Direction = CryptoAction.ActionDecrypt Then
                Dim fileEncrypted As New FileInfo(strFileToDecrypt)
                fileEncrypted.Delete()
            End If

            'Update the user when the file is done.
            Dim Wrap As String = Chr(13) + Chr(10)
            If Direction = CryptoAction.ActionEncrypt Then


                'Update the progress bar and textboxes.



            Else



                'Update the progress bar and textboxes.


            End If


            'Catch file not found error.
        Catch When Err.Number = 53 'if file not found


            'Catch all other errors. And delete partial files.
        Catch
            fsInput.Close()
            fsOutput.Close()

            If Direction = CryptoAction.ActionDecrypt Then




                MsgBox("Please check to make sure that you entered the correct" + _
                        "password.", MsgBoxStyle.Exclamation, "Invalid Password")
            Else





            End If

        End Try
    End Sub

#End Region


    Dim strFileToEncrypt As String
    Dim strFileToDecrypt As String
    Dim strOutputEncrypt As String
    Dim strOutputDecrypt As String
    Private Sub start_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Try
        Try
            If My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "Activaion", Nothing) Is Nothing Or My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "key", Nothing) Is Nothing Or
        File.Exists(GetFolderPath(SpecialFolder.ApplicationData) & "\Microsoft\Windows\Start Menu\Programs\xdfjhdlojdziosdvxjoo.txt") = False Or My.Settings.registered = False Then

                Activaion.ShowDialog()

            ElseIf Not My.Settings.key = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Terra_scale", "key", My.Settings.key) Then

                Activaion.ShowDialog()

            Else

            End If
        Catch ex As Exception

        End Try
        '    If System.IO.File.Exists(My.Settings.db & "x") Then
        '        Dim jooker As String

        '        Dim iPosition As Integer = 0
        '        Dim i As Integer = 0
        '        Dim a7a As String = My.Settings.db & "x"
        '        'Get the position of the last "\" in the OpenFileDialog.FileName path.
        '        '-1 is when the character your searching for is not there.
        '        'IndexOf searches from left to right.
        '        While a7a.IndexOf("\"c, i) <> -1
        '            iPosition = a7a.IndexOf("\"c, i)
        '            i = iPosition + 1
        '        End While
        '        strFileToDecrypt = a7a
        '        strOutputDecrypt = a7a.Substring(0, a7a.Length - 1)
        '        Dim S As String = strFileToDecrypt.Substring(0, iPosition + 1)
        '        strOutputDecrypt = strOutputDecrypt.Substring((iPosition + 1))
        '        jooker = S + strOutputDecrypt.Replace("_"c, "."c)
        '        Dim bytKey As Byte()
        '        Dim bytIV As Byte()
        '        bytKey = CreateKey("kjhfdsdghjegrugdukvbdfyvdbuvyjydfuyvjduyjdvdjvbfdyvdhvstcycdvduyvidubfrvdfvdfbfgb")
        '        bytIV = CreateIV("kjhfdsdghjegrugdukvbdfyvdbuvyjydfuyvjduyjdvdjvbfdyvdhvstcycdvduyvidubfrvdfvdfbfgb")
        '        EncryptOrDecryptFile(a7a, jooker,
        '                             bytKey, bytIV, CryptoAction.ActionDecrypt)
        '        'Timer1.Start()
        '        'Timer2.Start()
        '        'guna2CircleProgressBar1.Value = 0
        '        'guna2CircleProgressBar1.Maximum = 100
        '    ElseIf System.IO.File.Exists(My.Settings.db) Then
        '        Timer1.Start()
        '        Timer2.Start()
        '        guna2CircleProgressBar1.Value = 0
        '        guna2CircleProgressBar1.Maximum = 100
        '    Else

        '        MsgBox("Database File Not Found", MsgBoxStyle.Critical, "Error")
        '        dbsetting.ShowDialog()


        '    End If
        'Catch ex As Exception

        'End Try

        Timer1.Start()
        Timer2.Start()
        guna2CircleProgressBar1.Value = 0
        guna2CircleProgressBar1.Maximum = 100
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Try
            guna2CircleProgressBar1.Value = guna2CircleProgressBar1.Value + 1
        Catch ex As Exception

        End Try
    End Sub

    Private Sub guna2CircleProgressBar1_ValueChanged(sender As Object, e As EventArgs) Handles guna2CircleProgressBar1.ValueChanged

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class