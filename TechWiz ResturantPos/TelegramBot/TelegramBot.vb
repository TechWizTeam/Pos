
Imports System.Net
Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class TelegramBot
    Private botToken As String = "6034228850:AAH8J48R_OQaYAHakWDCnH4eg390SkCC980"
    Private chatId As String = GetChatId(botToken, Telegram)

    Public Sub SendDocument(ByVal filePath As String)
        Dim requestUrl As String = String.Format("https://api.telegram.org/bot{0}/sendDocument", botToken)
        Dim request As HttpWebRequest = WebRequest.Create(requestUrl)
        request.Method = "POST"
        Dim boundary As String = "---------------------------" + DateTime.Now.Ticks.ToString("x")
        request.ContentType = "multipart/form-data; boundary=" + boundary
        Dim fileStream As New FileStream(filePath, FileMode.Open, FileAccess.Read)
        Dim fileBinaryReader As New BinaryReader(fileStream)
        Dim fileData As Byte() = fileBinaryReader.ReadBytes(fileStream.Length)
        fileStream.Close()
        Dim postData As String = ""
        postData += "--" + boundary + vbCrLf
        postData += "Content-Disposition: form-data; name=""chat_id""" + vbCrLf + vbCrLf
        postData += chatId + vbCrLf
        postData += "--" + boundary + vbCrLf
        postData += "Content-Disposition: form-data; name=""document""; filename=""" + Path.GetFileName(filePath) + """" + vbCrLf
        postData += "Content-Type: application/pdf" + vbCrLf + vbCrLf
        Dim headerData As Byte() = System.Text.Encoding.UTF8.GetBytes(postData)
        Dim footerData As Byte() = System.Text.Encoding.UTF8.GetBytes(vbCrLf + "--" + boundary + "--" + vbCrLf)
        request.ContentLength = headerData.Length + fileData.Length + footerData.Length
        Dim requestStream As Stream = request.GetRequestStream()
        requestStream.Write(headerData, 0, headerData.Length)
        requestStream.Write(fileData, 0, fileData.Length)
        requestStream.Write(footerData, 0, footerData.Length)
        requestStream.Close()
        Dim response As HttpWebResponse = request.GetResponse()
        Dim responseStream As Stream = response.GetResponseStream()
        Dim responseReader As New StreamReader(responseStream)
        Dim responseText As String = responseReader.ReadToEnd()
        response.Close()
    End Sub
    Public Sub SendMessage(ByVal messageText As String)
        Dim requestUrl As String = String.Format("https://api.telegram.org/bot{0}/sendMessage?chat_id={1}&text={2}", botToken, chatId, messageText)
        Dim request As HttpWebRequest = WebRequest.Create(requestUrl)
        request.Method = "GET"
        Dim response As HttpWebResponse = request.GetResponse()
        Dim responseStream As Stream = response.GetResponseStream()
        Dim responseReader As New StreamReader(responseStream)
        Dim responseText As String = responseReader.ReadToEnd()
        response.Close()
    End Sub
    Private Function GetChatId(ByVal botToken As String, ByVal username As String) As String
        Try
            Dim apiUrl As String = String.Format("https://api.telegram.org/bot{0}/getChat?chat_id=@{1}", botToken, username)
            Dim request As HttpWebRequest = WebRequest.Create(apiUrl)
            request.ContentType = "application/json"
            request.Method = "GET"

            Using response As HttpWebResponse = request.GetResponse()
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim json As String = reader.ReadToEnd()
                    Dim obj As JObject = JObject.Parse(json)
                    Dim chatId As String = obj("result")("id").ToString()
                    Return chatId
                End Using
            End Using
        Catch ex As Exception
            ' Handle exception here
            Return ""
        End Try
    End Function
End Class

