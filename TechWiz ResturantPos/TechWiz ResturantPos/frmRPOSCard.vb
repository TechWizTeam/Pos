Public Class frmRPOSCard

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        MyBase.Close()
    End Sub

    ' Token: 0x0600144E RID: 5198 RVA: 0x00110978 File Offset: 0x0010EB78
    Private Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click
        frmMember.Reset()
        frmMember.lblUser.Text = Me.lblUser.Text
        frmMember.ShowDialog()
    End Sub

    ' Token: 0x0600144F RID: 5199 RVA: 0x001109C8 File Offset: 0x0010EBC8
    Private Sub btnAddFunds_Click(sender As Object, e As EventArgs) Handles btnAddFunds.Click
        frmAddFunds.Reset()
        frmAddFunds.lblUser.Text = Me.lblUser.Text
        frmAddFunds.ShowDialog()
    End Sub

    ' Token: 0x06001450 RID: 5200 RVA: 0x00110A18 File Offset: 0x0010EC18
    Private Sub btnRefund_Click(sender As Object, e As EventArgs) Handles btnRefund.Click
        frmRefundMoney.Reset()
        frmRefundMoney.lblUser.Text = Me.lblUser.Text
        frmRefundMoney.ShowDialog()
    End Sub

    ' Token: 0x06001451 RID: 5201 RVA: 0x00110A66 File Offset: 0x0010EC66
    Private Sub btnPrintCards_Click(sender As Object, e As EventArgs) Handles btnPrintCards.Click
        frmPrintCard.Reset()
        frmPrintCard.ShowDialog()
    End Sub

    ' Token: 0x06001452 RID: 5202 RVA: 0x00110A89 File Offset: 0x0010EC89
    Private Sub btnMemberLedger_Click(sender As Object, e As EventArgs) Handles btnMemberLedger.Click
        frmMemberLedger.Reset()
        frmMemberLedger.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        payment_search.GetData()
        payment_search.ShowDialog()

    End Sub
End Class