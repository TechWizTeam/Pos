Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        For i As Integer = 4 To 1 Step -1


            TextBox2.Text += TextBox1.Text(TextBox1.Text.Length - i)



        Next

        For i2 As Integer = 7 To 5 Step -1

            TextBox3.Text += TextBox1.Text(TextBox1.Text.Length - i2)
        Next
        For i3 As Integer = 9 To 8 Step -1

            TextBox4.Text += TextBox1.Text(TextBox1.Text.Length - i3)
        Next


        For i4 As Integer = 9 To 8 Step -1

            Label1.Text = Val(TextBox2.Text) / 1000
        Next
        'Dim MyString As String
        'Dim str As String

        'MyString = TextBox1.Text
        'If MyString.Length < 5 Then
        '    TextBox3.Text = MyString.Substring(5, str.Length - 5)
        'End If
    End Sub
End Class