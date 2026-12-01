Public Class frmCustomDialog17

    ' Token: 0x060014CB RID: 5323 RVA: 0x00113C0C File Offset: 0x00111E0C
    Public Sub LogOut()
        Try
            Dim st As String = "Successfully logged out"
            ModFunc.LogFunc(Me.lblUser.Text, st)
            MyBase.Hide()
            frmLogin.Show()
            frmLogin.UserID.Text = ""
            frmLogin.Password.PasswordChar = vbNullChar
            frmLogin.Password.Text = "ENTER PIN"
            frmLogin.UserID.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    ' Token: 0x060014CC RID: 5324 RVA: 0x00113CF0 File Offset: 0x00111EF0
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Label1.Text = "Ok"
        MyBase.Close()
    End Sub

    ' Token: 0x060014CD RID: 5325 RVA: 0x000042FC File Offset: 0x000024FC
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Label1.Text = "No"
        MyBase.Close()
    End Sub
End Class