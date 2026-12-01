Imports System.Security.Cryptography
Imports System
Imports System.IO
Imports System.Net
Imports System.Text
Imports System.Web
Imports Newtonsoft.Json
Imports System.Data.SqlClient
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Net.Mail
Imports System.Runtime.CompilerServices

Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data

Imports System.Diagnostics
Imports System.Drawing
Imports System.Linq

Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports Newtonsoft.Json.Linq

Module ModFunc
    Public Function CheckForInternetConnection() As Boolean
        Try
            Using client = New WebClient()
                Using stream = client.OpenRead("http://www.google.com")
                    Return True
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function
    Sub CheckForUpdate()
        Try

            If IsConnectionAvailable() = True Then
                Dim apiUrl As String = "https://raw.githubusercontent.com/TechWizTeam/ResturantPos/main/LastVesrion.json"

                ' Set up the WebClient with the API endpoint URL and authentication headers
                Dim client As New WebClient()

                ' Send a request to the API to check for updates
                Dim response As String = client.DownloadString(apiUrl)

                ' Parse the response to get the latest version number or download link
                Dim latestVersion As String = ParseResponseForVersion(response)
                Dim downloadLink As String = ParseResponseForDownload7zLink(response)
                Dim downloadLink1 As String = ParseResponseForDownloadExeLink(response)

                ' Check if the latest version is different from the current version
                If latestVersion > Application.ProductVersion Then
                    Dim result As DialogResult = MessageBox.Show("هناك تحديث متوفر هل تريد تثبيته",
                              "Update",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Information)

                    If result = DialogResult.No Then
                        Exit Sub
                    ElseIf result = DialogResult.Yes Then


                        frmUpdate.Update(downloadLink, downloadLink1)
                        frmUpdate.ShowDialog()


                    End If

                    ' Download the updated version from the API


                    ' Install the updated version
                    '  Process.Start("update.exe")
                End If


            End If
            ' Define the API endpoint URL
        Catch ex As Exception

        End Try
    End Sub
    Private Function ParseResponseForVersion(response As String) As String
        ' Deserialize the JSON string into a JObject
        Dim json As JObject = JObject.Parse(response)

        ' Get the version property from the JObject
        Dim version As String = json("Version").ToString()

        Return version
    End Function

    Private Function ParseResponseForDownload7zLink(response As String) As String
        ' Deserialize the JSON string into a JObject
        Dim json As JObject = JObject.Parse(response)

        ' Get the download_url property from the JObject
        Dim downloadUrl As String = json("Update7zLink").ToString()

        Return downloadUrl
    End Function
    Private Function ParseResponseForDownloadExeLink(response As String) As String
        ' Deserialize the JSON string into a JObject
        Dim json As JObject = JObject.Parse(response)

        ' Get the download_url property from the JObject
        Dim downloadUrl As String = json("UpdateExeLink").ToString()

        Return downloadUrl
    End Function
    Public Sub EmployeeLedgerSave(a As DateTime, b As String, c As String, d As String, e As Decimal, f As Decimal, g As Integer)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "insert into EmployeeLedger(Date,PartyID, LedgerNo, Label,Debit,Credit,EmployeeID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d2", b)
        ModClasses.cmd.Parameters.AddWithValue("@d3", c)
        ModClasses.cmd.Parameters.AddWithValue("@d4", d)
        ModClasses.cmd.Parameters.AddWithValue("@d5", e)
        ModClasses.cmd.Parameters.AddWithValue("@d6", f)
        ModClasses.cmd.Parameters.AddWithValue("@d7", g)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()

    End Sub
    Public Sub EmployeeLedgerUpdate(a As DateTime, b As Integer, e As Decimal, f As Decimal, g As Integer, h As String, i As String)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "Update EmployeeLedger set Date=@d1,Debit=@d3,Credit=@d4,EmployeeID=@d5,Label=@d7 where ID=@d6"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d3", e)
        ModClasses.cmd.Parameters.AddWithValue("@d4", f)
        ModClasses.cmd.Parameters.AddWithValue("@d5", g)
        ModClasses.cmd.Parameters.AddWithValue("@d6", h)
        ModClasses.cmd.Parameters.AddWithValue("@d7", i)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()
    End Sub
    Public Sub EmployeeLedgerDelete(a As String, b As String)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "delete from EmployeeLedger where LedgerNo=@d1 and Label=@d2"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d2", b)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()
    End Sub

    Public Sub MemberLedgerSave(a As DateTime, b As String, c As String, d As String, e As Decimal, f As Decimal, g As Integer)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "insert into MemberLedger(Date,PartyID, LedgerNo, Label,Debit,Credit,MemberID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d2", b)
        ModClasses.cmd.Parameters.AddWithValue("@d3", c)
        ModClasses.cmd.Parameters.AddWithValue("@d4", d)
        ModClasses.cmd.Parameters.AddWithValue("@d5", e)
        ModClasses.cmd.Parameters.AddWithValue("@d6", f)
        ModClasses.cmd.Parameters.AddWithValue("@d7", g)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()

    End Sub
    Public Sub MemberLedgerUpdate(a As DateTime, b As Integer, e As Decimal, f As Decimal, g As Integer, h As String, i As String)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "Update MemberLedger set Date=@d1,Debit=@d3,Credit=@d4,memberID=@d5,Label=@d7 where ID=@d6"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d3", e)
        ModClasses.cmd.Parameters.AddWithValue("@d4", f)
        ModClasses.cmd.Parameters.AddWithValue("@d5", g)
        ModClasses.cmd.Parameters.AddWithValue("@d6", h)
        ModClasses.cmd.Parameters.AddWithValue("@d7", i)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()
    End Sub
    Public Sub MemberLedgerDelete(a As String, b As String)
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText As String = "delete from MemberLedger where LedgerNo=@d1 and Label=@d2"
        ModClasses.cmd = New SqlCommand(cmdText)
        ModClasses.cmd.Parameters.AddWithValue("@d1", a)
        ModClasses.cmd.Parameters.AddWithValue("@d2", b)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.cmd.ExecuteReader()
        ModClasses.con.Close()
    End Sub
    Public Function IsConnectionAvailable() As Boolean
        Dim objUrl As New System.Uri("http://www.google.com")
        Dim objWebReq As System.Net.WebRequest
        objWebReq = System.Net.WebRequest.Create(objUrl)
        Dim objresp As System.Net.WebResponse

        Try
            objresp = objWebReq.GetResponse
            objresp.Close()
            objresp = Nothing
            Return True

        Catch ex As Exception
            objresp = Nothing
            objWebReq = Nothing
            Return False
        End Try
    End Function

    Sub LogFunc(ByVal st1 As String, ByVal st2 As String)

        con = New SqlConnection(cs)
        con.Open()

        Dim cb As String = "insert into Logs(UserID,Date,Operation) VALUES (@d1,@d2,@d3)"
        cmd = New SqlCommand(cb)
        cmd.Connection = con
        cmd.Parameters.AddWithValue("@d1", st1)
        cmd.Parameters.AddWithValue("@d2", System.DateTime.Now)
        cmd.Parameters.AddWithValue("@d3", st2)
        cmd.ExecuteReader()
        con.Close()
        Dim tmp As String = cmd.CommandText.ToString()

        For Each p As SqlParameter In cmd.Parameters
            tmp = tmp.Replace(p.ParameterName.ToString(), "'" & p.Value.ToString() & "'")
        Next
        'MsgBox(tmp)
    End Sub

    Private Sub auto()
        Dim Num As Integer = 0
        con = New SqlConnection(cs)
        con.Open()
        Dim sql As String = ("SELECT MAX(id) from Logs")
        cmd = New SqlCommand(sql)
        cmd.Connection = con
        If (IsDBNull(cmd.ExecuteScalar)) Then
            Num = 1
            a7a = Num.ToString
        Else
            Num = cmd.ExecuteScalar + 1
            a7a = Num.ToString

        End If
        cmd.Dispose()
        con.Close()
        con.Dispose()
    End Sub
    Dim a7a As String
    Sub SMSFunc(ByVal st1 As String, ByVal st2 As String, ByVal st3 As String)
        st3 = st3.Replace("@MobileNo", st1).Replace("@Message", st2)
        Dim request As HttpWebRequest
        Dim response As HttpWebResponse = Nothing
        Dim myUri As New Uri(st3)
        request = DirectCast(WebRequest.Create(myUri), HttpWebRequest)
        response = DirectCast(request.GetResponse(), HttpWebResponse)
    End Sub
    Public Function Encrypt(password As String) As String
        Dim strmsg As String = String.Empty
        Dim encode As Byte() = New Byte(password.Length - 1) {}
        encode = Encoding.UTF8.GetBytes(password)
        strmsg = Convert.ToBase64String(encode)
        Return strmsg
    End Function

    Public Function Decrypt(encryptpwd As String) As String
        Dim decryptpwd As String = String.Empty
        Dim encodepwd As New UTF8Encoding()
        Dim Decode As Decoder = encodepwd.GetDecoder()
        Dim todecode_byte As Byte() = Convert.FromBase64String(encryptpwd)
        Dim charCount As Integer = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length)
        Dim decoded_char As Char() = New Char(charCount - 1) {}
        Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0)
        decryptpwd = New [String](decoded_char)
        Return decryptpwd
    End Function


    Sub ExportExcel(ByVal st As Object)
        Dim rowsTotal, colsTotal As Short
        Dim I, j, iC As Short
        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Dim xlApp As New Excel.Application
        Try
            Dim excelBook As Excel.Workbook = xlApp.Workbooks.Add
            Dim excelWorksheet As Excel.Worksheet = CType(excelBook.Worksheets(1), Excel.Worksheet)
            xlApp.Visible = True

            rowsTotal = st.RowCount
            colsTotal = st.Columns.Count - 1
            With excelWorksheet
                .Cells.Select()
                .Cells.Delete()
                For iC = 0 To colsTotal
                    .Cells(1, iC + 1).Value = st.Columns(iC).HeaderText
                Next
                For I = 0 To rowsTotal - 1
                    For j = 0 To colsTotal
                        .Cells(I + 2, j + 1).value = st.Rows(I).Cells(j).Value
                    Next j
                Next I
                .Rows("1:1").Font.FontStyle = "Bold"
                .Rows("1:1").Font.Size = 12

                .Cells.Columns.AutoFit()
                .Cells.Select()
                .Cells.EntireColumn.AutoFit()
                .Cells(1, 1).Select()
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            'RELEASE ALLOACTED RESOURCES
            System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
            xlApp = Nothing
        End Try
    End Sub
    Sub SupplierLedgerSave(ByVal a As DateTime, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "insert into SupplierLedgerBook(Date, Name, LedgerNo, Label,Debit,Credit,PartyID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", c)
        cmd.Parameters.AddWithValue("@d4", d)
        cmd.Parameters.AddWithValue("@d5", e)
        cmd.Parameters.AddWithValue("@d6", f)
        cmd.Parameters.AddWithValue("@d7", g)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub

    Sub stoke(ByVal a As String, ByVal c As String, ByVal d As String)

        Dim a7a As String
        ModClasses.con = New SqlConnection(ConnectionString.cs)
        ModClasses.con.Open()
        Dim cmdText24 As String = "select Qty from temp_Stock_Store where Dish like N'%" + a + "%'"
        ModClasses.cmd = New SqlCommand(cmdText24)
        ModClasses.cmd.Connection = ModClasses.con
        ModClasses.rdr = ModClasses.cmd.ExecuteReader()
        Dim flag24 As Boolean = ModClasses.rdr.Read()
        If flag24 Then
            a7a = Conversions.ToString(ModClasses.rdr.GetValue(0))
            ModClasses.con.Close()
        End If




        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "insert into stoke_leager(item, date, note, qty,stokqty,userid) Values (@d1,@d2,@d3,@d4,@d5,@d6)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", DateAndTime.Now)
        cmd.Parameters.AddWithValue("@d3", c)
        cmd.Parameters.AddWithValue("@d4", Val(d))
        cmd.Parameters.AddWithValue("@d5", Val(a7a))
        cmd.Parameters.AddWithValue("@d6", frmLogin.UserID.Text)

        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub


    Sub SupplierLedgerSave2(ByVal a As DateTime, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs3)
        con.Open()
        Dim cb As String = "insert into SupplierLedgerBook(Date, Name, LedgerNo, Label,Debit,Credit,PartyID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", c)
        cmd.Parameters.AddWithValue("@d4", d)
        cmd.Parameters.AddWithValue("@d5", e)
        cmd.Parameters.AddWithValue("@d6", f)
        cmd.Parameters.AddWithValue("@d7", g)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub SupplierLedgerDelete(ByVal a As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cq As String = "delete from SupplierLedgerBook where LedgerNo=@d1"
        cmd = New SqlCommand(cq)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub SupplierLedgerUpdate(ByVal a As DateTime, ByVal b As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String, ByVal h As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update SupplierLedgerBook set Date=@d1, Name=@d2,Debit=@d3,Credit=@d4 where LedgerNo=@d5 and Label=@d6"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", e)
        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d5", g)
        cmd.Parameters.AddWithValue("@d6", h)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub

    Sub LedgerSave2(ByVal a As DateTime, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs3)
        con.Open()
        Dim cb As String = "insert into LedgerBook(Date, Name, LedgerNo, Label,Debit,Credit,PartyID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", c)
        cmd.Parameters.AddWithValue("@d4", d)
        cmd.Parameters.AddWithValue("@d5", e)
        cmd.Parameters.AddWithValue("@d6", f)
        cmd.Parameters.AddWithValue("@d7", g)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub LedgerSave(ByVal a As DateTime, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "insert into LedgerBook(Date, Name, LedgerNo, Label,Debit,Credit,PartyID) Values (@d1,@d2,@d3,@d4,@d5,@d6,@d7)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", c)
        cmd.Parameters.AddWithValue("@d4", d)
        cmd.Parameters.AddWithValue("@d5", e)
        cmd.Parameters.AddWithValue("@d6", f)
        cmd.Parameters.AddWithValue("@d7", g)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub


    Sub notification(ByVal a As String, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As String, ByVal f As String, ByVal g As String, ByVal h As String, ByVal i As String, ByVal j As String, ByVal k As String)



        con = New SqlConnection(cs3)
        con.Open()
        Dim cb As String = "insert into notification( note_id, from_user, to_user,text,state,read_time,send_time,send_date,read_date,respond,notes) Values (@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d2", a)
        cmd.Parameters.AddWithValue("@d3", b)
        cmd.Parameters.AddWithValue("@d4", c)
        cmd.Parameters.AddWithValue("@d5", d)
        cmd.Parameters.AddWithValue("@d6", e)
        cmd.Parameters.AddWithValue("@d7", f)
        cmd.Parameters.AddWithValue("@d8", g)
        cmd.Parameters.AddWithValue("@d9", h)
        cmd.Parameters.AddWithValue("@d10", i)
        cmd.Parameters.AddWithValue("@d11", j)
        cmd.Parameters.AddWithValue("@d12", k)


        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub notification2(ByVal a As String, ByVal b As String, ByVal c As String, ByVal d As String, ByVal e As String, ByVal f As String, ByVal g As String, ByVal h As String, ByVal i As String, ByVal j As String, ByVal k As String)



        con = New SqlConnection(qty_recive.constr.Text)
        con.Open()
        Dim cb As String = "insert into notification( note_id, from_user, to_user,text,state,read_time,send_time,send_date,read_date,respond,notes) Values (@d2,@d3,@d4,@d5,@d6,@d7,@d8,@d9,@d10,@d11,@d12)"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d2", a)
        cmd.Parameters.AddWithValue("@d3", b)
        cmd.Parameters.AddWithValue("@d4", c)
        cmd.Parameters.AddWithValue("@d5", d)
        cmd.Parameters.AddWithValue("@d6", e)
        cmd.Parameters.AddWithValue("@d7", f)
        cmd.Parameters.AddWithValue("@d8", g)
        cmd.Parameters.AddWithValue("@d9", h)
        cmd.Parameters.AddWithValue("@d10", i)
        cmd.Parameters.AddWithValue("@d11", j)
        cmd.Parameters.AddWithValue("@d12", k)


        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub LedgerDelete(ByVal a As String, ByVal b As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cq As String = "delete from LedgerBook where LedgerNo=@d1 and Label=@d2"
        cmd = New SqlCommand(cq)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
    Sub LedgerUpdate(ByVal a As DateTime, ByVal b As String, ByVal e As Decimal, ByVal f As Decimal, ByVal g As String, ByVal h As String, ByVal i As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update LedgerBook set Date=@d1, Name=@d2,Debit=@d3,Credit=@d4,PartyID=@d5 where LedgerNo=@d6 and Label=@d7"
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d1", a)
        cmd.Parameters.AddWithValue("@d2", b)
        cmd.Parameters.AddWithValue("@d3", e)
        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d5", g)
        cmd.Parameters.AddWithValue("@d6", h)
        cmd.Parameters.AddWithValue("@d7", i)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub


    Sub LedgerUpdate2(ByVal f As Decimal, ByVal h As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update LedgerBook set  Credit=@d4 where LedgerNo=@d6 "
        cmd = New SqlCommand(cb)


        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d6", h)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub

    Sub SupplierLedgerUpdate2(ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update SupplierLedgerBook set  Credit=@d4 where LedgerNo=@d5 "
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d5", g)

        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub


    Sub LedgerUpdate3(ByVal f As Decimal, ByVal h As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update LedgerBook set  Credit= Credit + @d4 where LedgerNo=@d6 "
        cmd = New SqlCommand(cb)


        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d6", h)
        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub

    Sub SupplierLedgerUpdate3(ByVal f As Decimal, ByVal g As String)
        con = New SqlConnection(cs)
        con.Open()
        Dim cb As String = "Update SupplierLedgerBook set  Credit= Credit + @d4 where LedgerNo=@d5 "
        cmd = New SqlCommand(cb)
        cmd.Parameters.AddWithValue("@d4", f)
        cmd.Parameters.AddWithValue("@d5", g)

        cmd.Connection = con
        cmd.ExecuteReader()
        con.Close()
    End Sub
End Module
