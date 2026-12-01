Imports System
Imports System.IO
Imports System.Security
Imports System.Security.Cryptography

Imports System.Text
Imports System.Data.OleDb

Public Class login
    Private Sub btnTA2_Click(sender As Object, e As EventArgs) Handles btnTA2.Click

    End Sub
    '    Dim proc As New Process
    '    Dim proci As New ProcessStartInfo

    '#Region "2. Create A Key "

    '    '*************************
    '    '** Create A Key
    '    '*************************

    '    Private Function CreateKey(ByVal strPassword As String) As Byte()
    '        'Convert strPassword to an array and store in chrData.
    '        Dim chrData() As Char = strPassword.ToCharArray
    '        'Use intLength to get strPassword size.
    '        Dim intLength As Integer = chrData.GetUpperBound(0)
    '        'Declare bytDataToHash and make it the same size as chrData.
    '        Dim bytDataToHash(intLength) As Byte

    '        'Use For Next to convert and store chrData into bytDataToHash.
    '        For i As Integer = 0 To chrData.GetUpperBound(0)
    '            bytDataToHash(i) = CByte(Asc(chrData(i)))
    '        Next

    '        'Declare what hash to use.
    '        Dim SHA512 As New System.Security.Cryptography.SHA512Managed
    '        'Declare bytResult, Hash bytDataToHash and store it in bytResult.
    '        Dim bytResult As Byte() = SHA512.ComputeHash(bytDataToHash)
    '        'Declare bytKey(31).  It will hold 256 bits.
    '        Dim bytKey(31) As Byte

    '        'Use For Next to put a specific size (256 bits) of 
    '        'bytResult into bytKey. The 0 To 31 will put the first 256 bits
    '        'of 512 bits into bytKey.
    '        For i As Integer = 0 To 31
    '            bytKey(i) = bytResult(i)
    '        Next

    '        Return bytKey 'Return the key.
    '    End Function

    '#End Region


    '#Region "3. Create An IV "

    '    '*************************
    '    '** Create An IV
    '    '*************************

    '    Private Function CreateIV(ByVal strPassword As String) As Byte()
    '        'Convert strPassword to an array and store in chrData.
    '        Dim chrData() As Char = strPassword.ToCharArray
    '        'Use intLength to get strPassword size.
    '        Dim intLength As Integer = chrData.GetUpperBound(0)
    '        'Declare bytDataToHash and make it the same size as chrData.
    '        Dim bytDataToHash(intLength) As Byte

    '        'Use For Next to convert and store chrData into bytDataToHash.
    '        For i As Integer = 0 To chrData.GetUpperBound(0)
    '            bytDataToHash(i) = CByte(Asc(chrData(i)))
    '        Next

    '        'Declare what hash to use.
    '        Dim SHA512 As New System.Security.Cryptography.SHA512Managed
    '        'Declare bytResult, Hash bytDataToHash and store it in bytResult.
    '        Dim bytResult As Byte() = SHA512.ComputeHash(bytDataToHash)
    '        'Declare bytIV(15).  It will hold 128 bits.
    '        Dim bytIV(15) As Byte

    '        'Use For Next to put a specific size (128 bits) of 
    '        'bytResult into bytIV. The 0 To 30 for bytKey used the first 256 bits.
    '        'of the hashed password. The 32 To 47 will put the next 128 bits into bytIV.
    '        For i As Integer = 32 To 47
    '            bytIV(i - 32) = bytResult(i)
    '        Next

    '        Return bytIV 'return the IV
    '    End Function

    '#End Region


    '#Region "4. Encrypt / Decrypt File "

    '    '****************************
    '    '** Encrypt/Decrypt File
    '    '****************************

    '    Private Enum CryptoAction
    '        'Define the enumeration for CryptoAction.
    '        ActionEncrypt = 1
    '        ActionDecrypt = 2
    '    End Enum
    '    Dim fsInput As System.IO.FileStream
    '    Dim fsOutput As System.IO.FileStream
    '    Private Sub EncryptOrDecryptFile(ByVal strInputFile As String, _
    '                                     ByVal strOutputFile As String, _
    '                                     ByVal bytKey() As Byte, _
    '                                     ByVal bytIV() As Byte, _
    '                                     ByVal Direction As CryptoAction)
    '        Try 'In case of errors.

    '            'Setup file streams to handle input and output.
    '            fsInput = New System.IO.FileStream(strInputFile, FileMode.Open, _
    '                                               FileAccess.Read)
    '            fsOutput = New System.IO.FileStream(strOutputFile, FileMode.OpenOrCreate, _
    '                                                FileAccess.Write)
    '            fsOutput.SetLength(0) 'make sure fsOutput is empty

    '            'Declare variables for encrypt/decrypt process.
    '            Dim bytBuffer(4096) As Byte 'holds a block of bytes for processing
    '            Dim lngBytesProcessed As Long = 0 'running count of bytes processed
    '            Dim lngFileLength As Long = fsInput.Length 'the input file's length
    '            Dim intBytesInCurrentBlock As Integer 'current bytes being processed
    '            Dim csCryptoStream As CryptoStream
    '            'Declare your CryptoServiceProvider.
    '            Dim cspRijndael As New System.Security.Cryptography.RijndaelManaged
    '            'Setup Progress Bar
    '            pbStatus.Value = 0
    '            pbStatus.Maximum = 100

    '            'Determine if ecryption or decryption and setup CryptoStream.
    '            Select Case Direction
    '                Case CryptoAction.ActionEncrypt
    '                    csCryptoStream = New CryptoStream(fsOutput, _
    '                    cspRijndael.CreateEncryptor(bytKey, bytIV), _
    '                    CryptoStreamMode.Write)

    '                Case CryptoAction.ActionDecrypt
    '                    csCryptoStream = New CryptoStream(fsOutput, _
    '                    cspRijndael.CreateDecryptor(bytKey, bytIV), _
    '                    CryptoStreamMode.Write)
    '            End Select

    '            'Use While to loop until all of the file is processed.
    '            While lngBytesProcessed < lngFileLength
    '                'Read file with the input filestream.
    '                intBytesInCurrentBlock = fsInput.Read(bytBuffer, 0, 4096)
    '                'Write output file with the cryptostream.
    '                csCryptoStream.Write(bytBuffer, 0, intBytesInCurrentBlock)
    '                'Update lngBytesProcessed
    '                lngBytesProcessed = lngBytesProcessed + CLng(intBytesInCurrentBlock)
    '                'Update Progress Bar
    '                pbStatus.Value = CInt((lngBytesProcessed / lngFileLength) * 100)
    '            End While

    '            'Close FileStreams and CryptoStream.
    '            csCryptoStream.Close()
    '            fsInput.Close()
    '            fsOutput.Close()

    '            'If encrypting then delete the original unencrypted file.
    '            If Direction = CryptoAction.ActionEncrypt Then
    '                Dim fileOriginal As New FileInfo(strFileToEncrypt)
    '                fileOriginal.Delete()
    '            End If

    '            'If decrypting then delete the encrypted file.
    '            If Direction = CryptoAction.ActionDecrypt Then
    '                Dim fileEncrypted As New FileInfo(strFileToDecrypt)
    '                fileEncrypted.Delete()
    '            End If

    '            'Update the user when the file is done.
    '            Dim Wrap As String = Chr(13) + Chr(10)
    '            If Direction = CryptoAction.ActionEncrypt Then


    '                'Update the progress bar and textboxes.
    '                pbStatus.Value = 0


    '            Else



    '                'Update the progress bar and textboxes.
    '                pbStatus.Value = 0

    '            End If


    '            'Catch file not found error.
    '        Catch When Err.Number = 53 'if file not found


    '            'Catch all other errors. And delete partial files.
    '        Catch
    '            fsInput.Close()
    '            fsOutput.Close()

    '            If Direction = CryptoAction.ActionDecrypt Then

    '                pbStatus.Value = 0

    '            Else

    '                pbStatus.Value = 0




    '            End If

    '        End Try
    '    End Sub

    '#End Region


    '    Private Sub Button1_Click(sender As Object, e As EventArgs)



    '    End Sub
    '    Public user, pass, key As String

    '    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

    '    End Sub

    '    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '        'Try


    '        '    Dim mArchivos As String = My.Settings.realpath
    '        '    Dim iPosition As Integer = 0
    '        '    Dim i As Integer = 0

    '        '    'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '        '    '-1 is when the character your searching for is not there.
    '        '    'IndexOf searches from left to right.
    '        '    While mArchivos.IndexOf("\"c, i) <> -1
    '        '        iPosition = mArchivos.IndexOf("\"c, i)
    '        '        i = iPosition + 1
    '        '    End While

    '        '    strOutputEncrypt = mArchivos.Substring(iPosition + 1)
    '        '    'Assign S the entire path, ending at the last "\".
    '        '    Dim S As String = mArchivos.Substring(0, iPosition + 1)
    '        '    'Replace the "." in the file extension with "_".
    '        '    strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '        '    'The final file name.  XXXXX.dll
    '        '    TextBox4.Text = S + strOutputEncrypt + ".dll"
    '        '    'Update buttons.
    '        '    TextBox4.Text = mArchivos & ".dll"

    '        '    'Declare variables for the key and iv.
    '        '    'The key needs to hold 256 bits and the iv 128 bits.
    '        '    Dim bytKey As Byte()
    '        '    Dim bytIV As Byte()
    '        '    'Send the password to the CreateKey function.
    '        '    bytKey = CreateKey(My.Settings.realpass)
    '        '    'Send the password to the CreateIV function.
    '        '    bytIV = CreateIV(My.Settings.realpass)
    '        '    'Start the encryption.
    '        '    EncryptOrDecryptFile(mArchivos, TextBox4.Text, _
    '        '                         bytKey, bytIV, CryptoAction.ActionEncrypt)
    '        '    File.Delete(mArchivos)
    '        'Catch ex As Exception

    '        'End Try
    '        'Try
    '        '    Dim mArchivos As String = My.Settings.fakepath
    '        '    Dim iPosition As Integer = 0
    '        '    Dim i As Integer = 0

    '        '    'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '        '    '-1 is when the character your searching for is not there.
    '        '    'IndexOf searches from left to right.
    '        '    While mArchivos.IndexOf("\"c, i) <> -1
    '        '        iPosition = mArchivos.IndexOf("\"c, i)
    '        '        i = iPosition + 1
    '        '    End While

    '        '    strOutputEncrypt = mArchivos.Substring(iPosition + 1)
    '        '    'Assign S the entire path, ending at the last "\".
    '        '    Dim S As String = mArchivos.Substring(0, iPosition + 1)
    '        '    'Replace the "." in the file extension with "_".
    '        '    strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '        '    'The final file name.  XXXXX.dll
    '        '    TextBox4.Text = S + strOutputEncrypt + ".dll"
    '        '    'Update buttons.
    '        '    TextBox4.Text = mArchivos & ".dll"

    '        '    'Declare variables for the key and iv.
    '        '    'The key needs to hold 256 bits and the iv 128 bits.
    '        '    Dim bytKey As Byte()
    '        '    Dim bytIV As Byte()
    '        '    'Send the password to the CreateKey function.
    '        '    bytKey = CreateKey(My.Settings.fakepass)
    '        '    'Send the password to the CreateIV function.
    '        '    bytIV = CreateIV(My.Settings.fakepass)
    '        '    'Start the encryption.
    '        '    EncryptOrDecryptFile(mArchivos, TextBox4.Text, _
    '        '                         bytKey, bytIV, CryptoAction.ActionEncrypt)
    '        '    File.Delete(mArchivos)
    '        'Catch ex As Exception

    '        'End Try



    '        'Try


    '        '    Try
    '        '        Dim myConnection As OleDbConnection
    '        '        myConnection = New OleDbConnection(My.Settings.Database1ConnectionString)

    '        '        Dim myCommand As OleDbCommand

    '        '        myCommand = New OleDbCommand("SELECT MAX(ID) FROM files", myConnection)


    '        '        myCommand.Connection.Open()

    '        '        Dim myReader As OleDbDataReader = myCommand.ExecuteReader(CommandBehavior.CloseConnection)

    '        '        Dim item4 As Object = 0

    '        '        If myReader.HasRows Then

    '        '            myReader.Read()

    '        '            item4 = myReader(item4)

    '        '            Label6.Text = item4

    '        '            myCommand.Connection.Close()

    '        '            For i2 As Integer = 1 To Label6.Text
    '        '                Try
    '        '                    Dim con As OleDbConnection
    '        '                    Dim com As OleDbCommand
    '        '                    con = New OleDbConnection(My.Settings.Database1ConnectionString)

    '        '                    com = New OleDbCommand("SELECT * from files where ID=@sno", con)
    '        '                    com.Parameters.Add("@sno", OleDbType.Integer).Value = i2
    '        '                    con.Open()

    '        '                    com.ExecuteNonQuery()

    '        '                    Dim myReader1 As OleDbDataReader = com.ExecuteReader(CommandBehavior.CloseConnection)


    '        '                    Dim path As Object = 3
    '        '                    Dim path1 As Object = 4
    '        '                    Dim path2 As Object = 5
    '        '                    Dim user As Object = 1
    '        '                    Dim pass As Object = 2

    '        '                    If myReader1.HasRows Then

    '        '                        myReader1.Read()

    '        '                        path = myReader1(path)
    '        '                        Label1.Text = path
    '        '                        path1 = myReader1(path1)
    '        '                        Label2.Text = path1
    '        '                        path2 = myReader1(path2)
    '        '                        Label3.Text = path2
    '        '                        user = myReader1(user)
    '        '                        Label4.Text = user
    '        '                        pass = myReader1(pass)
    '        '                        key = pass

    '        '                        Dim mArchivos As String = Label1.Text
    '        '                        Dim iPosition As Integer = 0
    '        '                        Dim i As Integer = 0

    '        '                        'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '        '                        '-1 is when the character your searching for is not there.
    '        '                        'IndexOf searches from left to right.
    '        '                        While mArchivos.IndexOf("\"c, i) <> -1
    '        '                            iPosition = mArchivos.IndexOf("\"c, i)
    '        '                            i = iPosition + 1
    '        '                        End While

    '        '                        strOutputEncrypt = mArchivos.Substring(iPosition + 1)
    '        '                        'Assign S the entire path, ending at the last "\".
    '        '                        Dim S As String = mArchivos.Substring(0, iPosition + 1)
    '        '                        'Replace the "." in the file extension with "_".
    '        '                        strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '        '                        'The final file name.  XXXXX.dll
    '        '                        TextBox4.Text = S + strOutputEncrypt + ".dll"
    '        '                        'Update buttons.
    '        '                        TextBox4.Text = mArchivos & ".dll"

    '        '                        'Declare variables for the key and iv.
    '        '                        'The key needs to hold 256 bits and the iv 128 bits.

    '        '                        Dim bytKey As Byte()
    '        '                        Dim bytIV As Byte()

    '        '                        'Send the password to the CreateKey function.
    '        '                        bytKey = CreateKey(key)
    '        '                        'Send the password to the CreateIV function.
    '        '                        bytIV = CreateIV(key)
    '        '                        'Start the encryption.
    '        '                        EncryptOrDecryptFile(mArchivos, TextBox4.Text, _
    '        '                                             bytKey, bytIV, CryptoAction.ActionEncrypt)
    '        '                        File.Delete(mArchivos)


    '        '                    End If
    '        '                    con.Close()
    '        '                Catch ex As Exception

    '        '                End Try

    '        '            Next

    '        '        End If

    '        '    Catch ra As Exception
    '        '    End Try


    '        'Catch ex As Exception

    '        'End Try
    '    End Sub

    '    Private Sub Button2_Click(sender As Object, e As EventArgs)

    '    End Sub
    '    Dim strFileToEncrypt As String
    '    Dim strFileToDecrypt As String
    '    Dim strOutputEncrypt As String
    '    Dim strOutputDecrypt As String
    '    Private Sub Button3_Click(sender As Object, e As EventArgs)

    '        Dim iPosition As Integer = 0
    '        Dim i As Integer = 0
    '        strFileToEncrypt = TextBox3.Text
    '        'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '        '-1 is when the character your searching for is not there.
    '        'IndexOf searches from left to right.
    '        While strFileToEncrypt.IndexOf("\"c, i) <> -1
    '            iPosition = strFileToEncrypt.IndexOf("\"c, i)
    '            i = iPosition + 1
    '        End While

    '        'Assign strOutputFile to the position after the last "\" in the path.
    '        'This position is the beginning of the file name.
    '        strOutputEncrypt = strFileToEncrypt.Substring(iPosition + 1)
    '        'Assign S the entire path, ending at the last "\".
    '        Dim S As String = strFileToEncrypt.Substring(0, iPosition + 1)
    '        'Replace the "." in the file extension with "_".
    '        strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '        'The final file name.  XXXXX.dll
    '        TextBox3.Text = S + strOutputEncrypt + ".dll"
    '        'Update buttons.


    '        Dim bytKey As Byte()
    '        Dim bytIV As Byte()

    '        bytKey = CreateKey("admin")
    '        'Send the password to the CreateIV function.
    '        bytIV = CreateIV("admin")
    '        EncryptOrDecryptFile(strFileToEncrypt, TextBox3.Text, bytKey, bytIV, CryptoAction.ActionEncrypt)

    '    End Sub


    '    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
    '        Try
    '            If proc.HasExited = True Then
    '                Try

    '                    Dim mArchivos As String = Label1.Text
    '                    Dim iPosition As Integer = 0
    '                    Dim i As Integer = 0

    '                    'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '                    '-1 is when the character your searching for is not there.
    '                    'IndexOf searches from left to right.
    '                    While mArchivos.IndexOf("\"c, i) <> -1
    '                        iPosition = mArchivos.IndexOf("\"c, i)
    '                        i = iPosition + 1
    '                    End While

    '                    strOutputEncrypt = mArchivos.Substring(iPosition + 1)
    '                    'Assign S the entire path, ending at the last "\".
    '                    Dim S As String = mArchivos.Substring(0, iPosition + 1)
    '                    'Replace the "." in the file extension with "_".
    '                    strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '                    'The final file name.  XXXXX.dll
    '                    TextBox4.Text = S + strOutputEncrypt + ".dll"
    '                    'Update buttons.
    '                    TextBox4.Text = mArchivos & ".dll"

    '                    'Declare variables for the key and iv.
    '                    'The key needs to hold 256 bits and the iv 128 bits.

    '                    Dim bytKey As Byte()
    '                    Dim bytIV As Byte()

    '                    'Send the password to the CreateKey function.
    '                    bytKey = CreateKey(key)
    '                    'Send the password to the CreateIV function.
    '                    bytIV = CreateIV(key)
    '                    'Start the encryption.
    '                    EncryptOrDecryptFile(mArchivos, TextBox4.Text,
    '                                         bytKey, bytIV, CryptoAction.ActionEncrypt)
    '                    File.Delete(mArchivos)
    '                    Me.Show()

    '                Catch ex As Exception

    '                End Try
    '            Else
    '                Try
    '                    Me.Hide()

    '                Catch ex As Exception

    '                End Try

    '            End If
    '        Catch ex As Exception

    '        End Try
    '    End Sub

    '    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
    '        pbStatus.Value = pbStatus.Value + 3
    '    End Sub

    '    Private Sub ITalk_Button_21_Click(sender As Object, e As EventArgs) Handles Guna2GradientButton1.Click
    '        Try


    '            Try
    '                Dim hashClass As New MD5Class()
    '                Dim byt As Byte() = System.Text.Encoding.UTF8.GetBytes(Guna2TextBox2.Text)
    '                Dim hash1 As String = hashClass.GetMd5Hash(System.Convert.ToBase64String(byt))



    '                byt = System.Text.Encoding.UTF8.GetBytes(Guna2TextBox1.Text)
    '                Dim hash2 As String = hashClass.GetMd5Hash(System.Convert.ToBase64String(byt))

    '                Dim myConnection As OleDbConnection
    '                myConnection = New OleDbConnection(My.Settings.Database1ConnectionString)

    '                Dim myCommand As OleDbCommand

    '                myCommand = New OleDbCommand("SELECT * FROM login WHERE user = '" & Guna2TextBox1.Text & "'", myConnection)


    '                myCommand.Connection.Open()

    '                Dim myReader As OleDbDataReader = myCommand.ExecuteReader(CommandBehavior.CloseConnection)


    '                Dim admuser As Object = 1
    '                Dim admpass As Object = 2

    '                If myReader.HasRows Then

    '                    myReader.Read()

    '                    admuser = myReader(admuser)
    '                    Label8.Text = admuser
    '                    admpass = myReader(admpass)
    '                    Label9.Text = admpass




    '                    If Guna2TextBox1.Text = Label8.Text And hash1 = Label9.Text Then
    '                        Guna2TextBox2.Text = ""
    '                        user = Label8.Text
    '                        pass = Label9.Text
    '                        key = hash2
    '                        Home.user = Label8.Text
    '                        Home.pass = Label9.Text
    '                        Home.key = hash2

    '                        Home.Show()
    '                        Me.Hide()
    '                    Else
    '                        Guna2TextBox2.Text = ""

    '                        MsgBox("Username Or Password Are Incorrect", MsgBoxStyle.Critical, "Login Error")
    '                    End If
    '                End If
    '                myCommand.Connection.Close()
    '            Catch ex As Exception
    '                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
    '            End Try
    '            'Try
    '            '    Dim myConnection As OleDbConnection
    '            '    myConnection = New OleDbConnection(My.Settings.Database1ConnectionString)

    '            '    Dim myCommand As OleDbCommand

    '            '    myCommand = New OleDbCommand("SELECT * FROM files WHERE user = '" & TextBox1.Text & "' AND  pass = '" & TextBox2.Text & "'", myConnection)


    '            '    myCommand.Connection.Open()

    '            '    Dim myReader As OleDbDataReader = myCommand.ExecuteReader(CommandBehavior.CloseConnection)


    '            '    Dim path As Object = 3
    '            '    Dim path1 As Object = 4
    '            '    Dim path2 As Object = 5
    '            '    Dim user As Object = 1
    '            '    Dim pass As Object = 2
    '            '    Dim a7a2 As Object = 6
    '            '    If myReader.HasRows Then

    '            '        myReader.Read()

    '            '        path = myReader(path)
    '            '        Label1.Text = path
    '            '        path1 = myReader(path1)
    '            '        Label2.Text = path1
    '            '        path2 = myReader(path2)
    '            '        Label3.Text = path2
    '            '        user = myReader(user)
    '            '        Label4.Text = user
    '            '        pass = myReader(pass)
    '            '        key = pass
    '            '        a7a2 = myReader(a7a2)
    '            '        Label7.Text = a7a2
    '            '        Try


    '            '            Dim iPosition As Integer = 0
    '            '            Dim i As Integer = 0
    '            '            Dim a7a As String = Label3.Text
    '            '            'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '            '            '-1 is when the character your searching for is not there.
    '            '            'IndexOf searches from left to right.
    '            '            While a7a.IndexOf("\"c, i) <> -1
    '            '                iPosition = a7a.IndexOf("\"c, i)
    '            '                i = iPosition + 1
    '            '            End While
    '            '            strFileToDecrypt = a7a
    '            '            strOutputDecrypt = a7a.Substring(0, a7a.Length - 4)
    '            '            Dim S As String = strFileToDecrypt.Substring(0, iPosition + 1)
    '            '            strOutputDecrypt = strOutputDecrypt.Substring((iPosition + 1))
    '            '            TextBox3.Text = S + strOutputDecrypt.Replace("_"c, "."c)
    '            '            Dim bytKey As Byte()
    '            '            Dim bytIV As Byte()
    '            '            bytKey = CreateKey(key)
    '            '            bytIV = CreateIV(key)
    '            '            EncryptOrDecryptFile(a7a, TextBox3.Text, _
    '            '                                 bytKey, bytIV, CryptoAction.ActionDecrypt)
    '            '            pbStatus.Maximum = 100
    '            '            pbStatus.Value = 0
    '            '            For joo As Integer = 0 To pbStatus.Maximum
    '            '                pbStatus.Value = pbStatus.Value + 1
    '            '            Next
    '            '            Try
    '            '                Dim args As String

    '            '                args = Label1.Text

    '            '                proci.Arguments = args
    '            '                proci.FileName = Label2.Text
    '            '                proci.CreateNoWindow = True
    '            '                proci.UseShellExecute = True
    '            '                proci.WindowStyle = ProcessWindowStyle.Normal
    '            '                proc.StartInfo = proci
    '            '                proc.Start()

    '            '                Timer1.Start()
    '            '            Catch ex As Exception
    '            '                Try
    '            '                    Dim args As String

    '            '                    args = Label1.Text

    '            '                    proci.Arguments = args
    '            '                    proci.FileName = Label7.Text
    '            '                    proci.CreateNoWindow = True
    '            '                    proci.UseShellExecute = True
    '            '                    proci.WindowStyle = ProcessWindowStyle.Normal
    '            '                    proc.StartInfo = proci
    '            '                    proc.Start()

    '            '                    Timer1.Start()
    '            '                Catch ex1 As Exception





    '            '                    proci.FileName = Label1.Text
    '            '                    proci.CreateNoWindow = True
    '            '                    proci.UseShellExecute = True
    '            '                    proci.WindowStyle = ProcessWindowStyle.Normal
    '            '                    proc.StartInfo = proci
    '            '                    proc.Start()

    '            '                    Timer1.Start()
    '            '                End Try
    '            '            End Try

    '            '        Catch ra As Exception

    '            '        End Try
    '            '    ElseIf TextBox1.Text = Label8.Text And TextBox2.Text = Label9.Text Then
    '            '        MsgBox("Welcome Admin", MsgBoxStyle.Information, AcceptButton)
    '            '        form2.Show()
    '            '        Me.Hide()
    '            '    Else

    '            '        MsgBox("Username Or Password Are Incorrect", MsgBoxStyle.Critical, "Login Error")
    '            '    End If
    '            '    myCommand.Connection.Close()
    '            'Catch ra As Exception

    '            'End Try
    '        Catch ex As Exception

    '        End Try

    '    End Sub

    '    Private Sub Guna2ControlBox1_Click(sender As Object, e As EventArgs)

    '    End Sub

    '    Private Sub Guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel1.Paint

    '    End Sub
    '    Dim newFila As String
    '    Private Sub Button1_Click_1(sender As Object, e As EventArgs)

    '    End Sub

    '    Private Sub Guna2ControlBox1_Click_1(sender As Object, e As EventArgs) Handles Guna2ControlBox1.Click
    '        Try
    '            'frmPanel.Close()
    '            addfiles.Close()
    '            changpassword.Close()
    '            dbsetting.Close()
    '        Catch ex As Exception

    '        End Try
    '        Try
    '            newFila = ""
    '            Dim mArchivos As String = My.Settings.db
    '            Dim iPosition As Integer = 0
    '            Dim i As Integer = 0

    '            'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '            '-1 is when the character your searching for is not there.
    '            'IndexOf searches from left to right.
    '            While mArchivos.IndexOf("\"c, i) <> -1
    '                iPosition = mArchivos.IndexOf("\"c, i)
    '                i = iPosition + 1
    '            End While

    '            strOutputEncrypt = mArchivos.Substring(iPosition + 1)
    '            'Assign S the entire path, ending at the last "\".
    '            Dim S As String = mArchivos.Substring(0, iPosition + 1)
    '            'Replace the "." in the file extension with "_".
    '            strOutputEncrypt = strOutputEncrypt.Replace("."c, "_"c)
    '            'The final file name.  XXXXX.dll
    '            newFila = S + strOutputEncrypt + "x"
    '            'Update buttons.
    '            newFila = mArchivos & "x"

    '            'Declare variables for the key and iv.
    '            'The key needs to hold 256 bits and the iv 128 bits.
    '            Dim bytKey As Byte()
    '            Dim bytIV As Byte()
    '            'Send the password to the CreateKey function.
    '            bytKey = CreateKey("kjhfdsdghjegrugdukvbdfyvdbuvyjydfuyvjduyjdvdjvbfdyvdhvstcycdvduyvidubfrvdfvdfbfgb")
    '            'Send the password to the CreateIV function.
    '            bytIV = CreateIV("kjhfdsdghjegrugdukvbdfyvdbuvyjydfuyvjduyjdvdjvbfdyvdhvstcycdvduyvidubfrvdfvdfbfgb")
    '            'Start the encryption.
    '            FileManger.EncryptOrDecryptFile(mArchivos, newFila,
    '                                 bytKey, bytIV, CryptoAction.ActionEncrypt)
    '            File.Delete(mArchivos)
    '        Catch ex As Exception

    '        End Try
    '        Try
    '            End
    '        Catch ex As Exception

    '        End Try

    '    End Sub

    '    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox2.TextChanged

    '    End Sub


    '    'Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
    '    '    Try
    '    '        Dim myConnection As OleDbConnection
    '    '        myConnection = New OleDbConnection(My.Settings.Database1ConnectionString)

    '    '        Dim myCommand As OleDbCommand

    '    '        myCommand = New OleDbCommand("SELECT * FROM files WHERE user = '" & Guna2TextBox1.Text & "' AND  pass = '" & Guna2TextBox2.Text & "'", myConnection)


    '    '        myCommand.Connection.Open()

    '    '        Dim myReader As OleDbDataReader = myCommand.ExecuteReader(CommandBehavior.CloseConnection)


    '    '        Dim path As Object = 3
    '    '        Dim path1 As Object = 4
    '    '        Dim path2 As Object = 5
    '    '        Dim user As Object = 1
    '    '        Dim pass As Object = 2

    '    '        If myReader.HasRows Then

    '    '            myReader.Read()

    '    '            path = myReader(path)
    '    '            Label1.Text = path
    '    '            path1 = myReader(path1)
    '    '            Label2.Text = path1
    '    '            path2 = myReader(path2)
    '    '            Label3.Text = path2
    '    '            user = myReader(user)
    '    '            Label4.Text = user
    '    '            pass = myReader(pass)
    '    '            key = pass
    '    '            Try


    '    '                Dim iPosition As Integer = 0
    '    '                Dim i As Integer = 0
    '    '                Dim a7a As String = Label3.Text
    '    '                'Get the position of the last "\" in the OpenFileDialog.FileName path.
    '    '                '-1 is when the character your searching for is not there.
    '    '                'IndexOf searches from left to right.
    '    '                While a7a.IndexOf("\"c, i) <> -1
    '    '                    iPosition = a7a.IndexOf("\"c, i)
    '    '                    i = iPosition + 1
    '    '                End While
    '    '                strFileToDecrypt = a7a
    '    '                strOutputDecrypt = a7a.Substring(0, a7a.Length - 4)
    '    '                Dim S As String = strFileToDecrypt.Substring(0, iPosition + 1)
    '    '                strOutputDecrypt = strOutputDecrypt.Substring((iPosition + 1))
    '    '                TextBox3.Text = S + strOutputDecrypt.Replace("_"c, "."c)
    '    '                Dim bytKey As Byte()
    '    '                Dim bytIV As Byte()
    '    '                bytKey = CreateKey(key)
    '    '                bytIV = CreateIV(key)
    '    '                EncryptOrDecryptFile(a7a, TextBox3.Text, _
    '    '                                     bytKey, bytIV, CryptoAction.ActionDecrypt)
    '    '                pbStatus.Maximum = 100
    '    '                pbStatus.Value = 0
    '    '                For joo As Integer = 0 To pbStatus.Maximum
    '    '                    pbStatus.Value = pbStatus.Value + 1
    '    '                Next
    '    '                Dim args As String

    '    '                args = Label1.Text

    '    '                proci.Arguments = args
    '    '                proci.FileName = Label2.Text
    '    '                proci.CreateNoWindow = True
    '    '                proci.UseShellExecute = True
    '    '                proci.WindowStyle = ProcessWindowStyle.Normal
    '    '                proc.StartInfo = proci
    '    '                proc.Start()



    '    '            Catch ra As Exception
    '    '            End Try
    '    '        End If

    '    '    Catch ra As Exception
    '    '    End Try
    '    'End Sub

    '    Private Sub Button2_Click_1(sender As Object, e As EventArgs)

    '    End Sub
End Class
