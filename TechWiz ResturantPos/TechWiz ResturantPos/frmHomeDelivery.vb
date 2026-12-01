Public Class frmHomeDelivery

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        MyBase.Close()
    End Sub

    ' Token: 0x060000D2 RID: 210 RVA: 0x000067EC File Offset: 0x000049EC
    Private Sub btnDeliveryPerson_Click(sender As Object, e As EventArgs) Handles btnDeliveryPerson.Click
        frmEmployeeRegistration.lblUser.Text = Me.lblUser.Text
        frmEmployeeRegistration.Reset()
        frmEmployeeRegistration.ShowDialog()
    End Sub

    ' Token: 0x060000D3 RID: 211 RVA: 0x0000683C File Offset: 0x00004A3C
    Private Sub btnCustomerEntry_Click(sender As Object, e As EventArgs) Handles btnCustomerEntry.Click
        frmCustomer.lblUser.Text = Me.lblUser.Text
        frmCustomer.Reset()
        frmCustomer.ShowDialog()
    End Sub



    ' Token: 0x04000039 RID: 57
    Private Filename As String
End Class